using Willage.Organism.Needs;
using Willage.Organism.Schedule;

namespace Willage.Organism.Preferences;

/// <summary>
/// Kontext, ve kterém preference platí (docs M07: „kdy platí — denní doba, sezóna, hlad“).
/// Sezóna zatím není (chybějící parametr <c>SeasonalActivityShift</c>).
/// </summary>
/// <param name="DayPart">Část dne; null = libovolná.</param>
/// <param name="Hunger">Pásmo hladu; null = libovolné.</param>
public readonly record struct PreferenceContext(DayPart? DayPart = null, HungerLevel? Hunger = null)
{
    /// <summary>Kontext bez omezení.</summary>
    public static PreferenceContext None => default;

    /// <summary>Platí položka v tomto kontextu? Položka bez kontextu platí vždy; jinak musí sedět všechna uvedená pole.</summary>
    /// <param name="query">Kontext dotazu.</param>
    public bool Matches(PreferenceContext query)
    {
        if (DayPart is { } part && query.DayPart is { } queryPart && part != queryPart) return false;
        if (Hunger is { } hunger && query.Hunger is { } queryHunger && hunger != queryHunger) return false;
        return true;
    }
}
