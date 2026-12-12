using Willage.Organism.Needs;

namespace Willage.Organism.Decision;

/// <summary>
/// Kandidát záměru: činnost s cílem nabídnutá k rozhodnutí (TERM.Candidate).
/// Tvar odpovídá řezu 2 (činnost, cíl, původ, spouštěč, složky skóre a ceny),
/// aby se kontrakt při sestavování kandidátů v M06 neměnil. Hodnoty složek
/// v řezu 1 dodává vynucená vrstva, odložený záměr nebo testovací šev.
/// </summary>
public readonly record struct IntentCandidate
{
    /// <summary>Id činnosti katalogu, např. ACT.Eat.</summary>
    public string ActivityId { get; init; }
    /// <summary>Cíl kandidáta.</summary>
    public IntentTarget Target { get; init; }
    /// <summary>Původ kandidáta.</summary>
    public CandidateOrigin Origin { get; init; }
    /// <summary>Spouštěč kandidáta (OPEN.66).</summary>
    public TriggerKind Trigger { get; init; }
    /// <summary>Zdroj spouštěče, např. NEED.Hunger nebo id události.</summary>
    public string TriggerSource { get; init; }
    /// <summary>Potřeba kandidáta; null u činnosti bez potřeby.</summary>
    public NeedId? Need { get; init; }
    /// <summary>Síla potřeby 0 až 1: naléhavost krát důležitost z profilu druhu, oříznutá na 0 až 1.</summary>
    public double NeedStrength { get; init; }
    /// <summary>Hodnota cíle.</summary>
    public double TargetValue { get; init; }
    /// <summary>Faktor vzdálenosti 1/(1+d/d½); bez pohybu pracovní hodnota 1.</summary>
    public double DistanceFactor { get; init; }
    /// <summary>Cena v čase (složka ceny, řez 2).</summary>
    public double CostTime { get; init; }
    /// <summary>Cena v únavě (složka ceny, řez 2).</summary>
    public double CostFatigue { get; init; }
    /// <summary>Cena v materiálu (složka ceny, řez 2).</summary>
    public double CostMaterial { get; init; }
    /// <summary>Váha z M07 podle činnosti a cíle; bez preferencí 1.</summary>
    public double Weight { get; init; }
    /// <summary>Násobiče: instinkt, bdělost, emoce; bez zdrojů 1.</summary>
    public double Multiplier { get; init; }
    /// <summary>Plánovaná délka záměru v ticích; 0 je bez plánovaného konce.</summary>
    public int PlannedTicks { get; init; }
    /// <summary>Lze záměr přerušit?</summary>
    public bool Interruptible { get; init; }

    /// <summary>Vytvoří kandidáta s výchozími složkami skóre (hodnota cíle, faktor, váha a násobič 1, cena 0).</summary>
    /// <param name="activityId">Id činnosti katalogu.</param>
    /// <param name="target">Cíl kandidáta.</param>
    /// <param name="origin">Původ kandidáta.</param>
    /// <param name="trigger">Spouštěč kandidáta.</param>
    /// <param name="triggerSource">Zdroj spouštěče.</param>
    /// <param name="need">Potřeba kandidáta; null u činnosti bez potřeby.</param>
    /// <param name="needStrength">Síla potřeby 0 až 1.</param>
    public IntentCandidate(string activityId, IntentTarget target, CandidateOrigin origin,
        TriggerKind trigger, string triggerSource, NeedId? need, double needStrength)
    {
        ActivityId = activityId;
        Target = target;
        Origin = origin;
        Trigger = trigger;
        TriggerSource = triggerSource;
        Need = need;
        NeedStrength = needStrength;
        TargetValue = 1;
        DistanceFactor = 1;
        CostTime = 0;
        CostFatigue = 0;
        CostMaterial = 0;
        Weight = 1;
        Multiplier = 1;
        PlannedTicks = 0;
        Interruptible = true;
    }
}

/// <summary>Ohodnocený kandidát: přípustnost, důvod vyřazení a výsledné skóre utility.</summary>
public readonly record struct IntentOption
{
    /// <summary>Kandidát.</summary>
    public IntentCandidate Candidate { get; init; }
    /// <summary>Prošel kandidát kontrolou přípustnosti?</summary>
    public bool Admissible { get; init; }
    /// <summary>Důvod vyřazení; <see cref="RejectionReason.None"/>, když je přípustný a zvítězil.</summary>
    public RejectionReason Rejection { get; init; }
    /// <summary>Výsledné skóre: priorita upravená odečtem ceny (OPEN.15).</summary>
    public double Score { get; init; }
    /// <summary>Zvítězil kandidát v rozhodnutí?</summary>
    public bool Selected { get; init; }
}

/// <summary>Běžící záměr jedince (výsledek M06.OP.GetCurrentIntent).</summary>
public readonly record struct IntentState
{
    /// <summary>Id činnosti katalogu, např. ACT.Eat.</summary>
    public string ActivityId { get; init; }
    /// <summary>Cíl záměru.</summary>
    public IntentTarget Target { get; init; }
    /// <summary>Skóre uložené při zvolení (KEY.rozhodovani.score_at_selection).</summary>
    public double ScoreAtSelection { get; init; }
    /// <summary>Tik zvolení záměru (KEY.rozhodovani.action_started_tick).</summary>
    public long StartedTick { get; init; }
    /// <summary>Plánovaná délka v ticích; 0 je bez plánovaného konce.</summary>
    public int PlannedTicks { get; init; }
    /// <summary>Lze záměr přerušit?</summary>
    public bool Interruptible { get; init; }
    /// <summary>Id běžícího workflow, např. WF.Escape.</summary>
    public string WorkflowId { get; init; }
    /// <summary>Id aktuálního kroku workflow, např. ST.Escape.Start.</summary>
    public string WorkflowStep { get; init; }
    /// <summary>
    /// Monotónní pořadové číslo záměru jedince; roste o 1 při každém zápisu události
    /// IntentSelected (včetně obnovy odloženého záměru), nikdy se nevrací. Rozlišuje
    /// opětovné zvolení téže činnosti v témže tiku (řez 3A). Vnitřní účetnictví,
    /// ne klíč specifikace.
    /// </summary>
    public long Sequence { get; init; }
}

/// <summary>Výsledek kontroly vrstev (M06.OP.CheckLayers); operace nemění stav.</summary>
public readonly record struct LayerCheck
{
    /// <summary>Platná vrstva rozhodnutí.</summary>
    public DecisionLayer Layer { get; init; }
    /// <summary>Vynucená činnost vrstvy L1 nebo L2; prázdné u L3.</summary>
    public string ForcedActivityId { get; init; }
    /// <summary>Hrozba pro vrstvu L1; bez hrozby <see cref="IntentTarget.None"/>.</summary>
    public IntentTarget Threat { get; init; }
    /// <summary>Stupeň únavy při kontrole.</summary>
    public FatigueStage FatigueStage { get; init; }
}
