using Willage.Organism.Needs;
using Willage.Organism.Perception;

namespace Willage.Organism.Decision;

/// <summary>
/// Sestavování kandidátů a přípustnost (větev 2A řezu 2): M06 sestavuje kandidáty
/// z katalogu činností konfigurace organismu, potřeb, spouštěčů a vnímání, svět
/// odpovídá přes WorldQuery (OPEN.64, OPEN.66). Sestavování zatím není zapojené
/// do SelectIntent, dokud existuje testovací šev řezu 1; zapojení a odstranění
/// ševu patří větvi 2B. Skóre utility počítá větev 2B, proto mají ohodnocení
/// v 2A skóre 0 a přípustnost je tvrdá kontrola před skóre. Vše bez alokací:
/// fixní limity, indexovaný for, žádné IEnumerable, List ani LINQ.
/// </summary>
public sealed partial class DecisionModule
{
    /// <summary>
    /// Sestaví kandidáty vrstvy L3 a zkontroluje jejich přípustnost do předaného
    /// bufferu; nemění stav rozhodnutí. Běžných kandidátů je nejvýše 15, poslední
    /// slot bufferu je vyhrazený pro fallback Idle, který se přidá, když není žádný
    /// přípustný kandidát. Kandidáti nad limit se počítají jako zahození.
    /// Pořadí je deterministické: pořadí činností v konfiguraci, pak cíle podle id;
    /// aktuální a odložený záměr, které se znovu nesestavily, jdou na konec.
    /// </summary>
    /// <param name="tick">Aktuální tik (pauza po honu).</param>
    /// <param name="destination">Buffer voleb; kapacita 16 dává 15 běžných kandidátů plus Idle.</param>
    /// <param name="droppedCandidates">Počet sestavitelných kandidátů nad limit bufferu.</param>
    /// <returns>Počet zapsaných voleb včetně případného Idle.</returns>
    internal int AssembleCandidates(long tick, Span<IntentOption> destination, out int droppedCandidates)
    {
        var regularCap = destination.Length == 0 ? 0
            : Math.Min(MaxRegularCandidates, destination.Length - 1);
        var count = 0;
        var dropped = 0;

        var activities = _configuration.ActivitySpan;
        for (var a = 0; a < activities.Length; a++)
        {
            var definition = activities[a];
            // Činnosti, které řez 2 nesestavuje: Escape jen vynuceně vrstvou L1,
            // Feed patří řezu 5, spouštěče parent/event/command/threshold kandidáta
            // samostatného záměru netvoří a fallback řeší konec sestavování.
            if (definition.Trigger != TriggerKind.Need
                || definition.ActivityId == ActivityIds.Escape
                || definition.ActivityId == ActivityIds.Feed)
                continue;
            AssembleActivity(tick, definition, destination, regularCap,
                ref count, ref dropped);
        }

        // Aktuální a odložený záměr jsou kandidáti také (K6, odložený záměr po L2).
        // Vynucená činnost vrstvy L1 (Escape) do L3 nepatří: nevzniká z ní běžný
        // kandidát ani UnknownActivity; její držení řeší vrstvy a provádění.
        if (_currentAction.Length > 0 && _currentAction != ActivityIds.Idle
            && !IsForcedOnly(_currentAction)
            && !AlreadyAssembled(destination, count, _currentAction, _currentTarget))
        {
            var option = ExistingIntentOption(tick, _currentAction, _currentTarget, CandidateOrigin.Current);
            AddRegular(destination, regularCap, count, option, ref count, ref dropped);
        }
        if (_deferredAction.Length > 0 && !IsForcedOnly(_deferredAction)
            && !AlreadyAssembled(destination, count, _deferredAction, _deferredTarget))
        {
            var option = ExistingIntentOption(tick, _deferredAction, _deferredTarget, CandidateOrigin.Deferred);
            AddRegular(destination, regularCap, count, option, ref count, ref dropped);
        }

        // Přípustnost se počítá až ze skutečného obsahu bufferu (nejvýše 15 prvků,
        // bez alokací): zahozený nebo vytlačený přípustný kandidát Idle nenahradí.
        var anyAdmissible = false;
        for (var i = 0; i < count; i++)
        {
            if (destination[i].Admissible)
            {
                anyAdmissible = true;
                break;
            }
        }
        if (!anyAdmissible)
        {
            var idle = IdleOption();
            if (count < destination.Length) destination[count++] = idle;
            else dropped++;
        }
        droppedCandidates = dropped;
        return count;
    }

    void AssembleActivity(long tick, in ActivityDefinition definition, Span<IntentOption> destination,
        int regularCap, ref int count, ref int dropped)
    {
        var triggerMet = TriggerMet(definition, out var strength);
        if (definition.TargetKind == TargetKind.Entity)
        {
            // Cíl Entita vzniká z vnímaných entit a odpovědi světa; bez vnímání
            // nebo bez WorldQuery kandidát nevzniká.
            if (Perception is null || _worldQuery is null) return;
            var blockStart = count;
            var perceived = Perception.GetPerceived();
            for (var i = 0; i < perceived.Count; i++)
            {
                var entity = perceived[i];
                // Filtrování před vytvořením kandidáta: nerelevantní vnímané entity
                // neubírají místo v limitu a nepočítají se jako zahození.
                if (entity.Relation == RelationKind.Safety || entity.Strength <= 0) continue;
                if (!_worldQuery.TryGetEntity(entity.EntityId, out var info)) continue;
                if (definition.TargetEntityKind != WorldEntityKind.None
                    && info.Kind != definition.TargetEntityKind) continue;
                var target = IntentTarget.Entity(entity.EntityId, info.X, info.Z);
                var option = BuildOption(tick, definition, target, CandidateOrigin.Need,
                    strength, triggerMet, meansAvailable: true);
                AddRegular(destination, regularCap, blockStart, option,
                    ref count, ref dropped);
            }
            return;
        }
        if (definition.TargetKind == TargetKind.Group) return; // Sociální osa je po v1.

        var candidateTarget = IntentTarget.None;
        var meansAvailable = true;
        if (definition.Resource is { } resource)
        {
            // Dotaz na svět jen pro činnost s aktivní potřebou (pracovní chování
            // podle doporučené varianty C z OPEN.16); jinak kandidáta vyřadí
            // nesplněný spouštěč a svět se neptá. Nejbližší zdroj se hledá od
            // vlastní polohy; bez modulu pohybu poloha není známá, proto se svět
            // neptá a kandidáta vyřadí MissingMeans (definované chování volitelné
            // závislosti, oprava auditu 2A).
            meansAvailable = false;
            if (triggerMet && _worldQuery is not null && Movement is { } movement)
            {
                if (_worldQuery.TryGetNearestResource(resource, movement.PositionX, movement.PositionZ,
                        out var source) && source.Available)
                {
                    candidateTarget = IntentTarget.Point(source.X, source.Z, source.ResourceId);
                    meansAvailable = true;
                }
            }
        }
        else if (definition.TargetKind == TargetKind.Point && Movement is not null)
        {
            candidateTarget = IntentTarget.Point(Movement.PositionX, Movement.PositionZ);
        }
        var single = BuildOption(tick, definition, candidateTarget, CandidateOrigin.Need,
            strength, triggerMet, meansAvailable);
        AddRegular(destination, regularCap, count, single, ref count, ref dropped);
    }

    /// <summary>
    /// M06.OP.CheckAdmissibility jako vnitřní krok sestavování: tvrdá kontrola před
    /// skóre. Pořadí důvodů: neznámá činnost, nesplněný spouštěč, pauza po honu,
    /// chybějící prostředek, neplatný cíl. Dieta a podmínka dravce se v řezu 2
    /// nekontrolují (výslovný odklad, rozhodnutí Jana 12. 12. 2026).
    /// </summary>
    RejectionReason CheckAdmissibility(long tick, in ActivityDefinition definition, bool inConfiguration,
        bool triggerMet, bool meansAvailable, in IntentTarget target, bool validateTarget)
    {
        if (!inConfiguration) return RejectionReason.UnknownActivity;
        if (!triggerMet) return RejectionReason.TriggerNotMet;
        if (definition.ActivityId == ActivityIds.Hunt && IsHuntPaused(tick))
            return RejectionReason.HuntPaused;
        if (!meansAvailable) return RejectionReason.MissingMeans;
        if (validateTarget && target.Kind == TargetKind.Entity && _worldQuery is not null)
        {
            if (!_worldQuery.TryGetEntity(target.Id, out var info)) return RejectionReason.TargetInvalid;
            if (definition.TargetEntityKind != WorldEntityKind.None
                && info.Kind != definition.TargetEntityKind) return RejectionReason.TargetInvalid;
        }
        if (definition.TargetKind != TargetKind.None && target.Kind != TargetKind.None
            && target.Kind != definition.TargetKind)
            return RejectionReason.TargetInvalid;
        return RejectionReason.None;
    }

    /// <summary>
    /// Spouštěč potřeby a síla kandidáta. Síla je naléhavost (0 až 1) krát důležitost
    /// potřeby z profilu druhu (≥ 0), oříznutá na rozsah 0 až 1, aby seděla
    /// s IntentCandidate.NeedStrength a byla porovnatelná napříč druhy (rozhodnutí
    /// Jana 12. 12. 2026). Důležitost nad 1 tak zesiluje slabou potřebu, ale silná
    /// potřeba se zastaví na 1.
    /// </summary>
    bool TriggerMet(in ActivityDefinition definition, out double strength)
    {
        if (definition.Need is not { } need)
        {
            strength = Parameters.NoNeedStrength;
            return true;
        }
        var urgency = Needs.GetUrgency(need);
        // Síla kandidáta je naléhavost upravená důležitostí potřeby z profilu druhu.
        strength = Math.Clamp(urgency * Needs.GetImportance(need), 0, 1);
        return Needs.HasNeed(need) && urgency > 0;
    }

    IntentOption BuildOption(long tick, in ActivityDefinition definition, IntentTarget target,
        CandidateOrigin origin, double strength, bool triggerMet, bool meansAvailable)
    {
        var candidate = new IntentCandidate(definition.ActivityId, target, origin,
            definition.Trigger, definition.TriggerSource, definition.Need, strength)
        {
            TargetValue = definition.TargetValue,
            DistanceFactor = DistanceFactorFor(target),
            CostTime = definition.CostTime,
            CostFatigue = definition.CostFatigue,
            CostMaterial = definition.CostMaterial,
            Weight = 1,
            Multiplier = 1,
            PlannedTicks = definition.PlannedTicks,
            Interruptible = definition.Interruptible,
        };
        var rejection = CheckAdmissibility(tick, definition, inConfiguration: true,
            triggerMet, meansAvailable, target, validateTarget: false);
        return new IntentOption
        {
            Candidate = candidate,
            Admissible = rejection == RejectionReason.None,
            Rejection = rejection,
            // Skóre počítá větev 2B; nepřípustný kandidát má skóre pevně 0,0, nikdy NaN.
            Score = 0,
            Selected = false,
        };
    }

    IntentOption ExistingIntentOption(long tick, string activityId, IntentTarget target, CandidateOrigin origin)
    {
        // Cíl Entita se mezi rozhodnutími pohybuje: poloha cíle i faktor vzdálenosti
        // se berou z aktuální odpovědi světa, ne z uložených souřadnic záměru.
        if (target.Kind == TargetKind.Entity && _worldQuery is not null
            && _worldQuery.TryGetEntity(target.Id, out var current))
            target = IntentTarget.Entity(target.Id, current.X, current.Z);
        var inConfiguration = _configuration.TryGetActivity(activityId, out var definition);
        if (!inConfiguration && !ActivityCatalog.TryGetDefinition(activityId, out definition))
        {
            var unknown = new IntentCandidate(activityId, target, origin,
                TriggerKind.Need, "", null, 0);
            return new IntentOption
            {
                Candidate = unknown,
                Admissible = false,
                Rejection = RejectionReason.UnknownActivity,
                Score = 0,
                Selected = false,
            };
        }
        var triggerMet = TriggerMet(definition, out var strength);
        if (origin == CandidateOrigin.Deferred
            && (definition.Need is not { } need || !Needs.HasNeed(need)))
        {
            // Bez známé potřeby nese odložený záměr uložené skóre; oprava dvojího
            // odečtu ceny při hodnocení patří větvi 2B.
            strength = Math.Clamp(_deferredScore, 0, 1);
            triggerMet = true;
        }
        var candidate = new IntentCandidate(activityId, target, origin,
            definition.Trigger, definition.TriggerSource, definition.Need, strength)
        {
            TargetValue = definition.TargetValue,
            DistanceFactor = DistanceFactorFor(target),
            CostTime = definition.CostTime,
            CostFatigue = definition.CostFatigue,
            CostMaterial = definition.CostMaterial,
            Weight = 1,
            Multiplier = 1,
            PlannedTicks = definition.PlannedTicks,
            Interruptible = definition.Interruptible,
        };
        var rejection = CheckAdmissibility(tick, definition, inConfiguration,
            triggerMet, meansAvailable: true, target, validateTarget: true);
        return new IntentOption
        {
            Candidate = candidate,
            Admissible = rejection == RejectionReason.None,
            Rejection = rejection,
            Score = 0,
            Selected = false,
        };
    }

    /// <summary>Činnost, která vzniká jen vynuceně vrstvou L1 a mezi kandidáty L3 nepatří.</summary>
    static bool IsForcedOnly(string activityId) => activityId == ActivityIds.Escape;

    IntentOption IdleOption()
    {
        if (!_configuration.TryGetActivity(ActivityIds.Idle, out var definition))
            definition = ActivityCatalog.DefinitionFor(ActivityIds.Idle);
        var candidate = new IntentCandidate(ActivityIds.Idle, IntentTarget.None,
            CandidateOrigin.Fallback, TriggerKind.Fallback, definition.TriggerSource, null,
            Parameters.NoNeedStrength)
        {
            TargetValue = definition.TargetValue,
            DistanceFactor = 1,
            CostTime = definition.CostTime,
            CostFatigue = definition.CostFatigue,
            CostMaterial = definition.CostMaterial,
            Weight = 1,
            Multiplier = 1,
            PlannedTicks = definition.PlannedTicks,
            Interruptible = definition.Interruptible,
        };
        return new IntentOption
        {
            Candidate = candidate,
            Admissible = true,
            Rejection = RejectionReason.None,
            Score = 0,
            Selected = false,
        };
    }

    /// <summary>
    /// Zda už buffer obsahuje tentýž záměr: stejná činnost a tentýž cíl. Cíl Entita
    /// a Skupina se porovnává podle druhu a id (poloha se mezi rozhodnutími mění),
    /// cíl Bod podle id zdroje, když ho oba cíle nesou, jinak podle souřadnic.
    /// </summary>
    static bool AlreadyAssembled(Span<IntentOption> destination, int count, string activityId, in IntentTarget target)
    {
        for (var i = 0; i < count; i++)
        {
            var candidate = destination[i].Candidate;
            if (candidate.ActivityId == activityId && SameTarget(candidate.Target, target)) return true;
        }
        return false;
    }

    static bool SameTarget(in IntentTarget a, in IntentTarget b)
    {
        if (a.Kind != b.Kind) return false;
        return a.Kind switch
        {
            TargetKind.Entity or TargetKind.Group => string.Equals(a.Id, b.Id, StringComparison.Ordinal),
            TargetKind.Point => a.ResourceId is { Length: > 0 } && b.ResourceId is { Length: > 0 }
                ? string.Equals(a.ResourceId, b.ResourceId, StringComparison.Ordinal)
                : a.X == b.X && a.Z == b.Z,
            _ => true,
        };
    }

    /// <summary>
    /// Zapíše běžného kandidáta do bufferu v deterministickém pořadí: uvnitř bloku
    /// činnosti podle id cíle, jinak na konec. Nad limit se kandidát počítá jako
    /// zahození; dřívější kandidát v pořadí vytlačí poslední zapsaný, který se
    /// počítá jako zahozený. Přípustnost bufferu tady nesleduje: rozhoduje o ní
    /// až průchod hotovým bufferem v AssembleCandidates.
    /// </summary>
    static void AddRegular(Span<IntentOption> destination, int regularCap, int blockStart,
        in IntentOption option, ref int count, ref int dropped)
    {
        var insertAt = count;
        for (var i = blockStart; i < count; i++)
        {
            if (string.CompareOrdinal(option.Candidate.Target.Id, destination[i].Candidate.Target.Id) < 0)
            {
                insertAt = i;
                break;
            }
        }
        if (count < regularCap)
        {
            for (var i = count; i > insertAt; i--) destination[i] = destination[i - 1];
            destination[insertAt] = option;
            count++;
        }
        else if (insertAt < count)
        {
            for (var i = count - 1; i > insertAt; i--) destination[i] = destination[i - 1];
            destination[insertAt] = option;
            dropped++;
        }
        else
        {
            dropped++;
        }
    }

    double DistanceFactorFor(IntentTarget target)
    {
        if (Movement is null || target.Kind == TargetKind.None)
            return Parameters.NoMovementDistanceFactor;
        var dx = target.X - Movement.PositionX;
        var dz = target.Z - Movement.PositionZ;
        var distance = Math.Sqrt(dx * dx + dz * dz);
        return 1 / (1 + distance / _configuration.HalfDistanceM);
    }
}
