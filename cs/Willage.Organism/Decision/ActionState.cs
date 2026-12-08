namespace Willage.Organism.Decision;

/// <summary>
/// <c>BehaviorState</c> / <c>Action</c> z docs M06: zvolená činnost, cíl, skóre při zvolení a plánovaná délka.
/// Postup (<c>Progress</c>) a výsledek (<c>Outcome</c>) vede modul <c>cinnosti</c>, ne tento záznam.
/// </summary>
/// <param name="ActivityId">Id zvolené činnosti.</param>
/// <param name="Target">Cíl akce.</param>
/// <param name="ScoreAtSelection">Skóre uložené při zvolení (závazek a hystereze).</param>
/// <param name="StartedTick">Tik zvolení.</param>
/// <param name="PlannedTicks">Plánovaná délka v ticích; 0 = bez plánovaného konce.</param>
/// <param name="Interruptible">Lze záměr přerušit?</param>
public sealed record ActionState(
    string ActivityId,
    ActivityTarget Target,
    double ScoreAtSelection,
    long StartedTick,
    int PlannedTicks,
    bool Interruptible)
{
    /// <summary>Nemá záměr plánovaný konec?</summary>
    public bool IsOpenEnded => PlannedTicks <= 0;

    /// <summary>Uplynul plánovaný čas záměru?</summary>
    /// <param name="tick">Aktuální tik.</param>
    public bool IsPlannedEndReached(long tick) => PlannedTicks > 0 && tick - StartedTick >= PlannedTicks;
}
