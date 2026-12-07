using Willage.Organism.Anatomy;
using Willage.Organism.Attributes;
using Willage.Organism.Identity;
using Willage.Organism.Needs;

namespace Willage.Organism.Movement;

/// <summary>Veřejné rozhraní modulu <c>pohyb</c> (M05): poloha, směr, způsob, cíl a krok po terénu.</summary>
public interface IMovement : IOrganismModule
{
    /// <summary>Definice pohybu druhu.</summary>
    SpeciesMovement Species { get; }
    /// <summary>Identita téhož jedince.</summary>
    IIdentity Identity { get; }
    /// <summary>Anatomie téhož jedince.</summary>
    IAnatomy Anatomy { get; }
    /// <summary>Potřeby jedince, pokud jsou v sadě (únava, sprint).</summary>
    IPotreby? Needs { get; }
    /// <summary>Atributy jedince pro násobič pohyblivosti; bez propojení je <c>k</c> = 1.</summary>
    IAttributes? Attributes { get; }
    /// <summary>Poloha X (m).</summary>
    double PositionX { get; }
    /// <summary>Poloha Z (m).</summary>
    double PositionZ { get; }
    /// <summary>Směr těla v osmi výsečích.</summary>
    Heading8 Heading { get; }
    /// <summary>Aktuální způsob pohybu.</summary>
    MovementMode MovementMode { get; }
    /// <summary>Má entita aktivní cíl pohybu?</summary>
    bool HasMoveTarget { get; }
    /// <summary>Aktivní cíl; bez cíle výjimka.</summary>
    MoveTarget MoveTarget { get; }
    /// <summary>Úhel směru ve stupních (0 = +Z, po směru hodin).</summary>
    double HeadingDegrees { get; }
    /// <summary>Způsoby povolené průnikem dat druhu a únavy z M03.</summary>
    IReadOnlyList<MovementMode> GetAllowedModes();
    /// <summary>Efektivní rychlost způsobu v m/s (reálná sekunda).</summary>
    double GetEffectiveSpeed(MovementMode mode);
    /// <summary>Nastaví způsob; zakázaný rychlejší se sníží na nejrychlejší dovolený.</summary>
    void SetMode(long tick, MovementMode mode);
    /// <summary>Jdi k bodu.</summary>
    void MoveToward(MoveTarget target);
    /// <summary>Vzdaluj se od bodu stejnou rychlostí jako k cíli.</summary>
    void MoveAway(MoveTarget from);
    /// <summary>Zastaví přesun (cíl se zruší).</summary>
    void Stop();
    /// <summary>Přemístí entitu bez simulovaného kroku (svět / test).</summary>
    void SetPosition(double x, double z);
    /// <summary>Jeden krok po terénu do tiku <paramref name="tick"/>.</summary>
    void Step(long tick, ITerrainSurface terrain);
}