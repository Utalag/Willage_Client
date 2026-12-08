namespace Willage.Organism.Schedule;

/// <summary>
/// Hrubý druhový rytmus aktivity (<c>ActivityPeriod</c> z docs M07). <see cref="CircadianProfile"/> ho zpřesňuje
/// na okna bdělosti a odpočinku; <see cref="Cathemeral"/> v Resources zatím není.
/// </summary>
public enum ActivityPeriod
{
    /// <summary>Denní druh.</summary>
    Diurnal,
    /// <summary>Noční druh.</summary>
    Nocturnal,
    /// <summary>Soumračný druh (aktivní za svítání a za soumraku).</summary>
    Crepuscular,
    /// <summary>Aktivní během celého dne.</summary>
    Cathemeral,
}
