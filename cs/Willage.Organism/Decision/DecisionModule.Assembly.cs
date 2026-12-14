using Willage.Organism.Needs;
using Willage.Organism.Nutrition;
using Willage.Organism.Perception;

namespace Willage.Organism.Decision;

/// <summary>
/// Sestavování kandidátů, přípustnost a skóre utility (řez 2): M06 sestavuje
/// kandidáty z katalogu činností konfigurace organismu, potřeb, spouštěčů
/// a vnímání, svět odpovídá přes WorldQuery (OPEN.64, OPEN.66). Přípustnost je
/// tvrdá kontrola před skóre; skóre je priorita minus cena odečtená jako
/// samostatný člen s převodními vahami (OPEN.15), práh proti Idle, závazek
/// a hystereze podle K6. Vše bez alokací: fixní limity, indexovaný for,
/// žádné IEnumerable, List ani LINQ.
/// </summary>
public sealed partial class DecisionModule
{
    /// <summary>
    /// <inheritdoc />
    public int EvaluateCandidates(long tick, Span<IntentOption> destination)
        => AssembleCandidates(tick, destination, out _);

    /// <summary>
    /// Sestaví kandidáty vrstvy L3, zkontroluje přípustnost, spočítá skóre
    /// a označí vítěze podle prahu proti Idle, závazku a hystereze do předaného
    /// bufferu; nemění stav rozhodnutí. Běžných kandidátů je nejvýše 15, poslední
    /// slot bufferu je vyhrazený pro fallback Idle, který se přidá, když žádný
    /// přípustný kandidát nemá skóre větší než 0 a aktuální záměr nedrží závazek.
    /// Kandidáti nad limit se počítají jako zahození. Pořadí je deterministické:
    /// pořadí činností v konfiguraci, pak cíle podle id; aktuální a odložený
    /// záměr, které se znovu nesestavily, jdou na konec.
    /// </summary>
    /// <param name="tick">Aktuální tik (pauza po honu a závazek).</param>
    /// <param name="destination">Buffer voleb; kapacita 16 dává 15 běžných kandidátů plus Idle.</param>
    /// <param name="droppedCandidates">Počet sestavitelných kandidátů nad limit bufferu.</param>
    /// <param name="includeIdleFallback">Přidat fallback Idle; ve vrstvách L1 a L2 ne, vítěz je vynucený.</param>
    /// <returns>Počet zapsaných voleb včetně případného Idle.</returns>
    internal int AssembleCandidates(long tick, Span<IntentOption> destination, out int droppedCandidates,
        bool includeIdleFallback = true)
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
            // Spouštěče parent/event/command/threshold kandidáta
            // samostatného záměru netvoří a fallback řeší konec sestavování.
            if (definition.Trigger != TriggerKind.Need
                || definition.ActivityId == ActivityIds.Escape)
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

        MarkExistingOrigins(destination, count);
        ScoreOptions(destination, count);
        // Fallback Idle se řídí skutečným obsahem bufferu (nejvýše 15 prvků, bez
        // alokací): zahozený nebo vytlačený přípustný kandidát Idle nenahradí.
        // Idle se přidá, když žádný přípustný kandidát nemá skóre větší než 0
        // a aktuální záměr nedrží závazek (práh proti Idle, rozhodnutí Jana).
        if (includeIdleFallback && !AnyPositiveScore(destination, count)
            && !CommitmentHolds(tick, destination, count))
        {
            var idle = IdleOption();
            if (count < destination.Length) destination[count++] = idle;
            else dropped++;
        }
        MarkWinner(tick, destination, count);
        droppedCandidates = dropped;
        return count;
    }

    /// <summary>
    /// Sestavený kandidát totožný s aktuálním nebo odloženým záměrem nese jeho
    /// původ, aby závazek, hystereze a trace poznaly tentýž záměr (K6).
    /// </summary>
    void MarkExistingOrigins(Span<IntentOption> destination, int count)
    {
        for (var i = 0; i < count; i++)
        {
            var candidate = destination[i].Candidate;
            if (candidate.Origin is CandidateOrigin.Current or CandidateOrigin.Deferred) continue;
            if (_currentAction.Length > 0 && candidate.ActivityId == _currentAction
                && SameTarget(candidate.Target, _currentTarget))
                destination[i] = destination[i] with { Candidate = candidate with { Origin = CandidateOrigin.Current } };
            else if (_deferredAction.Length > 0 && candidate.ActivityId == _deferredAction
                && SameTarget(candidate.Target, _deferredTarget))
            {
                var marked = destination[i] with { Candidate = candidate with { Origin = CandidateOrigin.Deferred } };
                if (!marked.Admissible && marked.Rejection == RejectionReason.TriggerNotMet
                    && (candidate.Need is not { } need || !Needs.HasNeed(need)))
                {
                    // Odložený záměr bez známé potřeby: spouštěč drží uložené
                    // deferred_score, katalogový kandidát se nesmí vyřadit.
                    marked = marked with
                    {
                        Admissible = true,
                        Rejection = RejectionReason.None,
                        Candidate = marked.Candidate with { NeedStrength = Math.Clamp(_deferredScore, 0, 1) },
                    };
                }
                destination[i] = marked;
            }
        }
    }

    /// <summary>
    /// M06.OP.ComputeScore jako vnitřní krok hodnocení: priorita podle
    /// RULE.M06.Priority minus cena odečtená jako samostatný člen (OPEN.15).
    /// Cena je vážený průměr složek času, únavy a materiálu s převodními vahami
    /// konfigurace (součet vah v čitateli dělený součtem vah), takže při složkách
    /// 0 až 1 leží v rozsahu 0 až 1 a nepřeteče přes 1,0 (rozhodnutí Jana 12. 12. 2026). Nepřípustný kandidát má skóre pevně 0,0,
    /// fallback Idle má skóre 0. Odložený záměr bez známé potřeby nese uložené
    /// deferred_score přímo jako výsledné skóre, cena se neodečítá podruhé.
    /// </summary>
    void ScoreOptions(Span<IntentOption> destination, int count)
    {
        for (var i = 0; i < count; i++)
        {
            var option = destination[i];
            if (!option.Admissible)
            {
                destination[i] = option with { Score = 0 };
                continue;
            }
            destination[i] = option with { Score = ComputeScore(option.Candidate) };
        }
    }

    double ComputeScore(in IntentCandidate candidate)
    {
        if (candidate.Origin == CandidateOrigin.Fallback) return 0;
        if (candidate.Origin == CandidateOrigin.Deferred
            && (candidate.Need is not { } need || !Needs.HasNeed(need)))
            return _deferredScore;
        var priority = candidate.NeedStrength * candidate.TargetValue * candidate.DistanceFactor
            * candidate.Weight * candidate.Multiplier;
        var costTime = candidate.CostTime;
        var costFatigue = candidate.CostFatigue;
        var costMaterial = candidate.CostMaterial;
        if (candidate.Origin == CandidateOrigin.Current)
        {
            var factor = ContinuationCostFactorFor(candidate.ActivityId);
            costTime *= factor;
            costFatigue *= factor;
            costMaterial *= factor;
        }
        var cost = _configuration.WeightedCost(costTime, costFatigue, costMaterial);
        return priority - cost;
    }

    /// <summary>Faktor ceny pokračování; výchozí definice a neznámá činnost mají faktor 1 (5.6).</summary>
    double ContinuationCostFactorFor(string activityId)
    {
        if (_configuration.TryGetActivity(activityId, out var definition))
            return definition.ContinuationCostFactor;
        if (ActivityCatalog.TryGetDefinition(activityId, out definition))
            return definition.ContinuationCostFactor;
        return 1;
    }

    static bool AnyPositiveScore(Span<IntentOption> destination, int count)
    {
        for (var i = 0; i < count; i++)
            if (destination[i].Admissible && destination[i].Score > 0) return true;
        return false;
    }

    int CurrentIndex(Span<IntentOption> destination, int count)
    {
        for (var i = 0; i < count; i++)
            if (destination[i].Candidate.Origin == CandidateOrigin.Current) return i;
        return -1;
    }

    /// <summary>
    /// Drží aktuální záměr závazek: minimální doba závazku neuplynula, nebo
    /// nepřerušitelný záměr nedoběhl do plánovaného konce. Vynucené činnosti
    /// Escape a Rest a fallback Idle závazek nedrží, jejich držení řeší vrstvy.
    /// </summary>
    bool CommitmentHolds(long tick, Span<IntentOption> destination, int count)
    {
        var current = CurrentIndex(destination, count);
        if (current < 0 || !destination[current].Admissible) return false;
        if (_currentAction is ActivityIds.Escape or ActivityIds.Rest or ActivityIds.Idle) return false;
        if (tick - _actionStartedTick < Parameters.CommitmentTicks) return true;
        return !_actionInterruptible && _plannedTicks > 0
            && tick < _actionStartedTick + _plannedTicks;
    }

    /// <summary>
    /// Označí vítěze hodnocení a důvody vyřazení přípustných poražených: práh
    /// proti Idle (NonPositiveScore), závazek a hystereze (CommitmentHeld),
    /// jinak nižší skóre (LowerScore). Při remíze vyhrává aktuální záměr,
    /// mezi ostatními dřívější v deterministickém pořadí. Nemění stav.
    /// </summary>
    void MarkWinner(long tick, Span<IntentOption> destination, int count)
    {
        var current = CurrentIndex(destination, count);
        var best = -1;
        for (var i = 0; i < count; i++)
        {
            var option = destination[i];
            if (!option.Admissible || option.Score <= 0
                || option.Candidate.Origin == CandidateOrigin.Fallback) continue;
            if (best < 0 || option.Score > destination[best].Score
                || (option.Score == destination[best].Score && i == current))
                best = i;
        }
        var winner = -1;
        if (CommitmentHolds(tick, destination, count))
        {
            winner = current;
        }
        else if (best >= 0)
        {
            // Hystereze: nový záměr musí překonat score_at_selection aktuálního
            // záměru; aktuální záměr se skóre menším nebo rovným 0 práh proti
            // Idle ani kladnému konkurentovi nedrží.
            winner = current >= 0 && best != current && destination[current].Admissible
                && destination[current].Score > 0 && destination[best].Score <= _scoreAtSelection
                ? current
                : best;
        }
        else
        {
            for (var i = 0; i < count; i++)
                if (destination[i].Candidate.Origin == CandidateOrigin.Fallback
                    && destination[i].Admissible)
                    winner = i;
        }
        for (var i = 0; i < count; i++)
        {
            var option = destination[i];
            if (!option.Admissible) continue;
            if (i == winner)
            {
                destination[i] = option with { Selected = true, Rejection = RejectionReason.None };
                continue;
            }
            var rejection = winner >= 0
                    && destination[winner].Candidate.Origin == CandidateOrigin.Fallback
                    && option.Score <= 0
                ? RejectionReason.NonPositiveScore
                : winner == current && current >= 0 && option.Score >= destination[winner].Score
                    ? RejectionReason.CommitmentHeld
                    : RejectionReason.LowerScore;
            destination[i] = option with { Selected = false, Rejection = rejection };
        }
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
                        out var source) && source.Available
                    && (resource != ResourceKind.Carcass || source.EnergyKJPer100g > 0))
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
    /// únava lovce na hranici vzdání honu (řez 4), chybějící prostředek, neplatný
    /// cíl, cíl v nebezpečné zóně hrozby při Detected
    /// (rozhodnutí Jana 13. 12. 2026). Dieta a podmínka dravce se v řezu 2
    /// nekontrolují (výslovný odklad, rozhodnutí Jana 12. 12. 2026).
    /// </summary>
    RejectionReason CheckAdmissibility(long tick, in ActivityDefinition definition, bool inConfiguration,
        bool triggerMet, bool meansAvailable, in IntentTarget target, bool validateTarget,
        CandidateOrigin origin = CandidateOrigin.Need)
    {
        if (!inConfiguration) return RejectionReason.UnknownActivity;
        if (!triggerMet) return RejectionReason.TriggerNotMet;
        if (definition.ActivityId == ActivityIds.Hunt && IsHuntPaused(tick))
            return RejectionReason.HuntPaused;
        // Unavený lovec lov nezačíná (rozhodnutí Jana 13. 12. 2026): ve stupni
        // HuntGiveUpFatigueStage a horším je Hunt nepřípustný, lovec si zvolí
        // například Rest a loví odpočatý, místo aby hon hned vzdal.
        if (definition.ActivityId == ActivityIds.Hunt
            && Needs.FatigueStage >= _configuration.HuntGiveUpFatigueStage)
            return RejectionReason.Fatigued;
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
        if (IsTargetInDanger(target)) return RejectionReason.TargetInDanger;
        if (definition.RequiresStomachSpace && _vyziva is not null
            && IsStomachBlocked(tick, definition, target, origin))
            return RejectionReason.StomachFull;
        return RejectionReason.None;
    }

    /// <summary>
    /// Brzda plného žaludku (5.7, 6.3). Běžící záměr se posuzuje podle shody
    /// s aktuálním záměrem, ne podle původu při sestavení: čerstvý kandidát
    /// shodný s běžícím záměrem se na Current přeznačí až v MarkExistingOrigins
    /// (N-04), jinak by práh obnovy přerušil rozjedené jídlo.
    /// </summary>
    bool IsStomachBlocked(long tick, in ActivityDefinition definition, in IntentTarget target,
        CandidateOrigin origin)
    {
        var free = _vyziva!.StomachFreePoints(tick);
        var running = origin == CandidateOrigin.Current
            || (origin != CandidateOrigin.Deferred && _currentAction.Length > 0
                && definition.ActivityId == _currentAction && SameTarget(target, _currentTarget));
        if (running)
            return free <= 0;
        return free < StomachResumeThreshold(definition.ActivityId) * 50;
    }

    /// <summary>
    /// Práh obnovy pro nový kandidát: odvozený práh R5-49 A
    /// <c>max(StomachResumeFraction, MinMealHours · (v − r) / C)</c> oříznutý na 1
    /// jen pro Eat a Feed (S-04); ostatní činnosti s příznakem (Hunt) mají
    /// <c>StomachResumeFraction</c>.
    /// </summary>
    internal double StomachResumeThreshold(string activityId)
    {
        var fraction = _configuration.StomachResumeFraction;
        if (activityId is not (ActivityIds.Eat or ActivityIds.Feed)) return fraction;
        var species = _vyziva!.Species;
        var derived = 0.0;
        if (species.IntakeRateKJPerHour is { } rate)
        {
            var r = species.DigestionFlowKJPerHour;
            var c = species.StomachCapacityKJ;
            derived = _configuration.MinMealHours * (rate - r) / c;
        }
        return Math.Min(1, derived > fraction ? derived : fraction);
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
        // Síla kandidáta je naléhavost po křivce odezvy upravená důležitostí potřeby z profilu druhu.
        var shaped = definition.NeedCurve.Evaluate(urgency);
        strength = Math.Clamp(shaped * Needs.GetImportance(need), 0, 1);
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
            triggerMet, meansAvailable, target, validateTarget: false, origin);
        return new IntentOption
        {
            Candidate = candidate,
            Admissible = rejection == RejectionReason.None,
            Rejection = rejection,
            // Skóre spočítá ScoreOptions; nepřípustný kandidát má skóre pevně 0,0, nikdy NaN.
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
            // Bez známé potřeby nese odložený záměr uložené deferred_score;
            // ComputeScore ho použije přímo, cena se neodečítá podruhé.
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
            triggerMet, meansAvailable: true, target, validateTarget: true, origin);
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
