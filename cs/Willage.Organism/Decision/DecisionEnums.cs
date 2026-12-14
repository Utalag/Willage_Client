namespace Willage.Organism.Decision;

/// <summary>Vrstva rozhodování M06 (RULE.M06.ThreeLayers): L1 přebíjí L2, L2 přebíjí L3.</summary>
public enum DecisionLayer
{
    /// <summary>Žádná vrstva (nesestavená hodnota).</summary>
    None = 0,
    /// <summary>L1: Escape při fázi Detected a hrozbě mimo whitelist; neplatí při kolapsu (Collapsed), kdy přednost má L2.</summary>
    Layer1Escape = 1,
    /// <summary>L2: vynucený Rest při stupni únavy FullyExhausted a výše (OPEN.02); při Collapsed i před L1 (X6).</summary>
    Layer2ForcedRest = 2,
    /// <summary>L3: utilita kandidátů.</summary>
    Layer3Utility = 3,
}

/// <summary>Důvod přepočtu rozhodnutí (OPEN.17): kadence, nebo okamžitý přepočet při události.</summary>
public enum RecalculationReason
{
    /// <summary>Pravidelné rozhodnutí podle kadence.</summary>
    Cadence,
    /// <summary>Okamžitý přepočet: vnímání přešlo na Detected.</summary>
    Detected,
    /// <summary>Okamžitý přepočet: začal boj (M11.EV.CombatStarted); vlastní přerušení bojem je řez 6.</summary>
    CombatStarted,
    /// <summary>Okamžitý přepočet: cíl záměru se ztratil (M06.EV.TargetLost).</summary>
    TargetLost,
    /// <summary>Okamžitý přepočet: workflow doběhlo do konce.</summary>
    WorkflowCompleted,
    /// <summary>Okamžitý přepočet: workflow selhalo.</summary>
    WorkflowFailed,
}

/// <summary>Události, na které M06 reaguje okamžitým přepočtem v témže tiku (OPEN.17).</summary>
public enum DecisionEventKind
{
    /// <summary>Vnímání přešlo na Detected.</summary>
    Detected,
    /// <summary>Začal boj (M11.EV.CombatStarted).</summary>
    CombatStarted,
    /// <summary>Cíl záměru se ztratil (M06.EV.TargetLost).</summary>
    TargetLost,
    /// <summary>Workflow doběhlo do konce.</summary>
    WorkflowCompleted,
    /// <summary>Workflow selhalo.</summary>
    WorkflowFailed,
}

/// <summary>Původ kandidáta v záznamu rozhodnutí (TRACEFIELD.candidate_origin).</summary>
public enum CandidateOrigin
{
    /// <summary>Ze světa přes dotaz prostředí (řez 2).</summary>
    World,
    /// <summary>Z naléhavosti potřeby.</summary>
    Need,
    /// <summary>Z události.</summary>
    Event,
    /// <summary>Odložený záměr po přerušení.</summary>
    Deferred,
    /// <summary>Vynucený záměr vrstvy L1 nebo L2.</summary>
    Forced,
    /// <summary>Fallback Idle, když není žádný přípustný kandidát.</summary>
    Fallback,
    /// <summary>Aktuální záměr jako kandidát pro závazek a hysterezi (K6).</summary>
    Current,
}

/// <summary>Spouštěč kandidáta (TERM.Trigger, OPEN.66); právě jedna hodnota u každé činnosti katalogu.</summary>
public enum TriggerKind
{
    /// <summary>Kandidát vzniká z naléhavosti potřeby.</summary>
    Need,
    /// <summary>Kandidát vzniká událostí uvedenou ve zdroji spouštěče.</summary>
    Event,
    /// <summary>Kandidát vzniká, když platí podmínka nad stavem uvedená ve zdroji spouštěče.</summary>
    Threshold,
    /// <summary>Kandidát vzniká příkazem zvenku.</summary>
    Command,
    /// <summary>Činnost není samostatný záměr, vzniká jen jako krok workflow nadřazené činnosti.</summary>
    Parent,
    /// <summary>Idle, jen když není žádný přípustný kandidát.</summary>
    Fallback,
}

/// <summary>Důvod vyřazení kandidáta v záznamu rozhodnutí (TRACEFIELD.rejection_reason).</summary>
public enum RejectionReason
{
    /// <summary>Kandidát nebyl vyřazen.</summary>
    None,
    /// <summary>Neznámá činnost mimo katalog řezu.</summary>
    UnknownActivity,
    /// <summary>Kandidáta přebila vyšší vrstva L1 nebo L2.</summary>
    LayerOverride,
    /// <summary>Kandidát prohrál na skóre utility.</summary>
    LowerScore,
    /// <summary>Nesplněný spouštěč: potřeba není v profilu organismu, nebo je její naléhavost 0.</summary>
    TriggerNotMet,
    /// <summary>Chybějící prostředek nebo zdroj: svět zdroj nepotvrdil, není dostupný, nebo WorldQuery chybí.</summary>
    MissingMeans,
    /// <summary>Neplatný cíl existujícího kandidáta: cíl už ve světě není, nebo neodpovídá typu činnosti.</summary>
    TargetInvalid,
    /// <summary>Pauza po honu platí, kandidát ACT.Hunt je nepřípustný.</summary>
    HuntPaused,
    /// <summary>Konkurent prohrál jen kvůli závazku a hysterezi aktuálního záměru (K6).</summary>
    CommitmentHeld,
    /// <summary>Přípustný kandidát se skóre menším nebo rovným 0 prohrál s fallbackem Idle.</summary>
    NonPositiveScore,
    /// <summary>
    /// Cíl leží při Detected blíž k vnímané hrozbě než bezpečná vzdálenost útěku
    /// (rozhodnutí Jana 13. 12. 2026, varianta A proti kmitání na hranici útěku).
    /// </summary>
    TargetInDanger,
    /// <summary>
    /// Lovec je ve stupni únavy na hranici vzdání honu nebo horším, kandidát
    /// ACT.Hunt je nepřípustný (rozhodnutí Jana 13. 12. 2026, řez 4).
    /// </summary>
    Fatigued,
    /// <summary>Žaludek je plný podle prahu obnovy (řez 5B).</summary>
    StomachFull,
}

/// <summary>Důvod přerušení záměru (payload M06.EV.IntentInterrupted).</summary>
public enum InterruptReason
{
    /// <summary>Bez přerušení.</summary>
    None,
    /// <summary>Přerušení vrstvou L1 (Escape).</summary>
    Layer1Escape,
    /// <summary>Přerušení vrstvou L2 (vynucený Rest).</summary>
    Layer2ForcedRest,
    /// <summary>Přerušení začátkem boje (řez 6).</summary>
    CombatStarted,
    /// <summary>Záměr zrušen ztrátou cíle.</summary>
    TargetLost,
    /// <summary>Záměr zrušen voláním CancelIntent.</summary>
    Cancelled,
}

/// <summary>
/// Důvod ukončení záměru (payload události IntentCompleted). Vyplňuje ho provádění
/// u WF.Escape podle podmínky SafeReached (plán řezu 3 sekce 5.4, rozhodnutí Jana
/// 13. 12. 2026) a u WF.Hunt podle výsledku lovu (plán řezu 4, R4-08); ostatní
/// dokončení mají <see cref="None"/>. Důvody neúspěchu lovu
/// (<see cref="HuntGivenUpPerceptionLost"/> až <see cref="SearchTimeout"/>) nese
/// událost IntentCompleted i při selhání workflow, úspěch a neúspěch rozliší
/// důvod a výsledek provádění.
/// </summary>
public enum CompletionReason
{
    /// <summary>Bez upřesnění důvodu (běžné dokončení workflow).</summary>
    None,
    /// <summary>Útěk dosáhl bezpečné vzdálenosti od aktuální polohy hrozby.</summary>
    SafeDistanceReached,
    /// <summary>Hrozba ve světě není (dotaz na svět ji nenašel).</summary>
    ThreatGone,
    /// <summary>Hrozba je za dosahem vidění, který je menší než bezpečná vzdálenost, a není vnímaná.</summary>
    ThreatOutOfSight,
    /// <summary>Kořist ulovena (WF.Hunt, krok ulovek); hlad klesá až krmením v řezu 5.</summary>
    Caught,
    /// <summary>Hon vzdán: kořist zmizela z vnímání nebo ze světa.</summary>
    HuntGivenUpPerceptionLost,
    /// <summary>Hon vzdán: únava lovce na hranici vzdání nebo prázdný sprint.</summary>
    HuntGivenUpFatigue,
    /// <summary>Hon vzdán: uplynul časový strop výpadu a stíhání.</summary>
    HuntGivenUpTimeout,
    /// <summary>Hon vzdán: uplynul časový strop plížení v pásmu Sneak.</summary>
    HuntGivenUpStalkTimeout,
    /// <summary>Hledání kořisti skončilo limitem bez vnímání kořisti, bez pauzy lovu.</summary>
    SearchTimeout,
    /// <summary>Krmení ukončeno sycím tvorem (hlad ≤ 0).</summary>
    Sated,
    /// <summary>Mrtvola je vyčerpaná.</summary>
    CarcassDepleted,
    /// <summary>Žaludek je plný; u Feed před hladem 0 (řez 5B).</summary>
    StomachFull,
}

/// <summary>Typ cíle záměru (RULE.M06.TargetTypes); Idle má <see cref="None"/>.</summary>
public enum TargetKind
{
    /// <summary>Bez cíle (Idle).</summary>
    None,
    /// <summary>Cíl je entita.</summary>
    Entity,
    /// <summary>Cíl je bod v prostoru.</summary>
    Point,
    /// <summary>Cíl je skupina.</summary>
    Group,
}
