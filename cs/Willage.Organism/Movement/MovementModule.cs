using Willage.Organism.Anatomy;
using Willage.Organism.Attributes;
using Willage.Organism.Identity;
using Willage.Organism.Needs;

namespace Willage.Organism.Movement;

/// <summary>Modul <c>pohyb</c> (M05): poloha, směr, způsob, cíl a krok každý tik.</summary>
public sealed class MovementModule : IMovement
{
    public const string PositionXKey = "position_x";
    public const string PositionZKey = "position_z";
    public const string HeadingKey = "heading";
    public const string MovementModeKey = "movement_mode";
    public const string MoveTargetXKey = "move_target_x";
    public const string MoveTargetZKey = "move_target_z";

    static readonly string[] Owned = { PositionXKey, PositionZKey, HeadingKey, MovementModeKey, MoveTargetXKey, MoveTargetZKey };
    static readonly string[] RequiredDeps = { ModuleIds.Identity, ModuleIds.Anatomy };
    static readonly string[] OptionalDeps = { ModuleIds.Needs, ModuleIds.Attributes, "zdravi", "inventar" };

    static readonly MovementMode[] SpeedOrder =
    {
        MovementMode.Crawl, MovementMode.Sneak, MovementMode.Walk, MovementMode.Trot, MovementMode.Run, MovementMode.Sprint,
    };

    bool _fleeing;
    bool _sprintSessionActive;
    MoveTarget? _fleeFrom;
    MoveTarget? _moveTarget;
    MovementMode _mode;
    long _lastStepTick;

    /// <summary>Kadence <c>pohyb</c>: každý tik.</summary>
    public static ModuleCadence DefaultCadence => ModuleCadence.EveryTick;

    /// <summary>Deklarace modulu pro definici druhu.</summary>
    public static ModuleDescriptor Descriptor { get; } = new(ModuleIds.Movement, DefaultCadence, RequiredDeps, OptionalDeps, Owned);

    /// <summary>Vytvoří modul pohybu jedince.</summary>
    public MovementModule(
        SpeciesMovement species,
        IIdentity identity,
        IAnatomy anatomy,
        IPotreby? needs = null,
        IAttributes? attributes = null,
        double positionX = 0,
        double positionZ = 0,
        Heading8 heading = Heading8.North,
        MovementMode initialMode = MovementMode.Walk,
        long initialTick = 0)
    {
        ArgumentNullException.ThrowIfNull(species);
        ArgumentNullException.ThrowIfNull(identity);
        ArgumentNullException.ThrowIfNull(anatomy);
        Species = species;
        Identity = identity;
        Anatomy = anatomy;
        Needs = needs;
        Attributes = attributes;
        ValidatePosition(positionX, nameof(positionX));
        ValidatePosition(positionZ, nameof(positionZ));
        if (!Enum.IsDefined(heading)) throw new ArgumentOutOfRangeException(nameof(heading), heading, "Neplatný směr.");
        PositionX = positionX;
        PositionZ = positionZ;
        Heading = heading;
        _lastStepTick = initialTick;
        _mode = Species.Offers(initialMode) ? initialMode : NearestSlowerOffered(species, initialMode);
        _mode = ClampModeToAllowed(_mode, AllowedModesMask());
    }

    /// <inheritdoc />
    public string Id => ModuleIds.Movement;
    /// <inheritdoc />
    public IReadOnlyCollection<string> RequiredDependencies => RequiredDeps;
    /// <inheritdoc />
    public IReadOnlyCollection<string> OptionalDependencies => OptionalDeps;
    /// <inheritdoc />
    public IReadOnlyCollection<string> OwnedValues => Owned;
    /// <inheritdoc />
    public ModuleCadence Cadence => DefaultCadence;
    /// <inheritdoc />
    public SpeciesMovement Species { get; }
    /// <inheritdoc />
    public IIdentity Identity { get; }
    /// <inheritdoc />
    public IAnatomy Anatomy { get; }
    /// <inheritdoc />
    public IPotreby? Needs { get; }
    /// <inheritdoc />
    public IAttributes? Attributes { get; }
    /// <inheritdoc />
    public double PositionX { get; private set; }
    /// <inheritdoc />
    public double PositionZ { get; private set; }
    /// <inheritdoc />
    public Heading8 Heading { get; private set; }
    /// <inheritdoc />
    public MovementMode MovementMode => _mode;
    /// <inheritdoc />
    public bool HasMoveTarget => _moveTarget is not null || _fleeing;
    /// <inheritdoc />
    public MoveTarget MoveTarget => _moveTarget ?? throw new InvalidOperationException("Entita nemá aktivní cíl pohybu.");
    /// <inheritdoc />
    public double HeadingDegrees => (int)Heading * 45.0;

    /// <inheritdoc />
    public IReadOnlyList<MovementMode> GetAllowedModes()
    {
        // Veřejný dotaz mimo hot-path smí seznam vytvořit; pořadí je podle rychlosti
        // vzestupně jako dřív, zdrojem je stejná maska jako v kroku pohybu.
        var mask = AllowedModesMask();
        var list = new List<MovementMode>(SpeedOrder.Length);
        for (var i = 0; i < SpeedOrder.Length; i++)
            if ((mask & ModeBit(SpeedOrder[i])) != 0) list.Add(SpeedOrder[i]);
        return list;
    }

    /// <inheritdoc />
    public double GetEffectiveSpeed(MovementMode mode)
    {
        var k = MobilityRules.ComputeMultiplier(Attributes, Species);
        var table = mode switch
        {
            MovementMode.Sneak => Species.SneakSpeedMS,
            MovementMode.Walk => Species.WalkSpeedMS,
            MovementMode.Trot => Species.WalkSpeedMS * Species.TrotSpeedMult,
            MovementMode.Crawl => Species.SneakSpeedMS * Species.CrawlSpeedMult,
            MovementMode.Run => Species.RunSpeedMS,
            MovementMode.Sprint => Species.RunSpeedMS * Species.SprintSpeedMult,
            _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Neznámý způsob pohybu."),
        };
        return table * k;
    }

    /// <inheritdoc />
    public void SetMode(long tick, MovementMode mode)
    {
        if (!Enum.IsDefined(mode)) throw new ArgumentOutOfRangeException(nameof(mode), mode, "Neznámý způsob pohybu.");
        SyncSprintWithNeeds(tick);
        var targetMode = Species.Offers(mode) ? mode : NearestSlowerOffered(Species, mode);
        targetMode = ClampModeToAllowed(targetMode, AllowedModesMask());
        ApplyModeChange(tick, targetMode);
    }

    /// <inheritdoc />
    public void MoveToward(MoveTarget target)
    {
        ValidateTarget(target);
        _moveTarget = target;
        _fleeFrom = null;
        _fleeing = false;
    }

    /// <inheritdoc />
    public void MoveAway(MoveTarget from)
    {
        ValidateTarget(from);
        _fleeFrom = from;
        _moveTarget = null;
        _fleeing = true;
    }

    /// <inheritdoc />
    public void Stop()
    {
        _moveTarget = null;
        _fleeFrom = null;
        _fleeing = false;
    }

    /// <inheritdoc />
    public void SetPosition(double x, double z)
    {
        ValidatePosition(x, nameof(x));
        ValidatePosition(z, nameof(z));
        PositionX = x;
        PositionZ = z;
    }

    /// <inheritdoc />
    public void Step(long tick, ITerrainSurface terrain)
    {
        ArgumentNullException.ThrowIfNull(terrain);
        if (tick < _lastStepTick) throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tik nesmí běžet zpět v čase.");
        if (tick == _lastStepTick) return;
        for (var t = _lastStepTick + 1; t <= tick; t++)
            StepOneTick(t, terrain);
        _lastStepTick = tick;
    }

    void StepOneTick(long tick, ITerrainSurface terrain)
    {
        if (_sprintSessionActive && Needs is { IsSprinting: false })
        {
            _sprintSessionActive = false;
            if (_mode == MovementMode.Sprint) _mode = MovementMode.Run;
        }

        SyncSprintWithNeeds(tick);
        if (!HasMoveTarget) return;
        if (Needs?.FatigueStage == FatigueStage.Collapsed) return;

        var allowedMask = AllowedModesMask();
        if (allowedMask == 0) return;
        if ((allowedMask & ModeBit(_mode)) == 0) _mode = FastestAllowed(allowedMask);

        var speed = GetEffectiveSpeed(_mode);
        var maxStep = speed / ModuleCadence.TickHz;
        if (maxStep <= 0) return;

        var (goalX, goalZ) = ResolveGoal();
        var dx = goalX - PositionX;
        var dz = goalZ - PositionZ;
        var dist = Math.Sqrt(dx * dx + dz * dz);
        if (dist <= 1e-12)
        {
            if (!_fleeing) Stop();
            return;
        }

        var step = Math.Min(maxStep, dist);
        var dirX = dx / dist;
        var dirZ = dz / dist;
        if (!TryStepAlong(terrain, dirX, dirZ, step, out var newX, out var newZ, out var usedDirX, out var usedDirZ))
            return;

        PositionX = newX;
        PositionZ = newZ;
        Heading = SnapHeading(usedDirX, usedDirZ);

        if (!_fleeing)
        {
            var remaining = Math.Sqrt(Math.Pow(goalX - PositionX, 2) + Math.Pow(goalZ - PositionZ, 2));
            if (remaining <= 1e-9) Stop();
        }
    }

    (double x, double z) ResolveGoal()
    {
        if (_fleeing && _fleeFrom is { } from)
        {
            var dx = PositionX - from.X;
            var dz = PositionZ - from.Z;
            var len = Math.Sqrt(dx * dx + dz * dz);
            if (len <= 1e-12)
            {
                dx = 1;
                dz = 0;
                len = 1;
            }

            const double fleeHorizon = 1000;
            return (PositionX + dx / len * fleeHorizon, PositionZ + dz / len * fleeHorizon);
        }

        var t = _moveTarget ?? throw new InvalidOperationException("Chybí cíl pohybu.");
        return (t.X, t.Z);
    }

    bool TryStepAlong(ITerrainSurface terrain, double dirX, double dirZ, double step, out double newX, out double newZ, out double usedDirX, out double usedDirZ)
    {
        var baseAngle = Math.Atan2(dirX, dirZ);
        Span<double> offsets = stackalloc double[] { 0, Math.PI / 4, -Math.PI / 4, Math.PI / 2, -Math.PI / 2 };
        foreach (var offset in offsets)
        {
            var angle = baseAngle + offset;
            var ux = Math.Sin(angle);
            var uz = Math.Cos(angle);
            var tx = PositionX + ux * step;
            var tz = PositionZ + uz * step;
            if (terrain.IsPassable(tx, tz))
            {
                newX = tx;
                newZ = tz;
                usedDirX = ux;
                usedDirZ = uz;
                return true;
            }
        }

        newX = PositionX;
        newZ = PositionZ;
        usedDirX = dirX;
        usedDirZ = dirZ;
        return false;
    }

    /// <summary>
    /// Přichytí směr na osm výsečí. Při přesně polovičním úhlu platí <see cref="MidpointRounding.ToEven"/> (např. 112,5° → výseč 2, ne 3).
    /// </summary>
    internal static Heading8 SnapHeading(double dirX, double dirZ)
    {
        var angle = Math.Atan2(dirX, dirZ);
        if (angle < 0) angle += 2 * Math.PI;
        var sector = angle / (Math.PI / 4);
        var index = (int)Math.Round(sector, MidpointRounding.ToEven) % 8;
        if (index < 0) index += 8;
        return (Heading8)index;
    }

    void ApplyModeChange(long tick, MovementMode targetMode)
    {
        if (_mode == MovementMode.Sprint && targetMode != MovementMode.Sprint)
        {
            Needs?.EndSprint(tick);
            _sprintSessionActive = false;
        }

        if (targetMode == MovementMode.Sprint && _mode != MovementMode.Sprint)
        {
            if (Needs is not null)
            {
                if (Needs.BeginSprint(tick)) _sprintSessionActive = true;
                else targetMode = MovementMode.Run;
            }
            else _sprintSessionActive = false;
        }

        _mode = ClampModeToAllowed(targetMode, AllowedModesMask());
    }

    void SyncSprintWithNeeds(long needsTick)
    {
        if (Needs is null) return;
        if (_mode == MovementMode.Sprint && Needs.FastestAllowedMovement != AllowedMovement.Sprint)
        {
            Needs.EndSprint(needsTick);
            _sprintSessionActive = false;
            _mode = MovementMode.Run;
        }
    }

    /// <summary>
    /// Povolené způsoby jako bitová maska nad hodnotami <see cref="MovementMode"/>
    /// (průnik nabídky druhu a stropu únavy z M03). Bezalokační: indexovaný průchod
    /// nabídkou druhu, žádný seznam, enumerátor ani řazení; krok pohybu v ustáleném
    /// tiku proto nealokuje (řez 3A M06, rozhodnutí Jana 12. 12. 2026).
    /// </summary>
    int AllowedModesMask()
    {
        var cap = Needs?.FastestAllowedMovement ?? AllowedMovement.Sprint;
        var mask = 0;
        var available = Species.AvailableModes;
        for (var i = 0; i < available.Count; i++)
        {
            var mode = available[i];
            if (ModeAllowedByFatigue(mode, cap)) mask |= ModeBit(mode);
        }
        return mask;
    }

    static int ModeBit(MovementMode mode) => 1 << (int)mode;

    /// <summary>Nejrychlejší povolený způsob z masky; maska nesmí být prázdná.</summary>
    static MovementMode FastestAllowed(int mask)
    {
        for (var r = SpeedOrder.Length - 1; r >= 0; r--)
            if ((mask & ModeBit(SpeedOrder[r])) != 0) return SpeedOrder[r];
        throw new InvalidOperationException("Prázdná maska povolených způsobů pohybu.");
    }

    static bool ModeAllowedByFatigue(MovementMode mode, AllowedMovement cap) => cap switch
    {
        AllowedMovement.None => false,
        AllowedMovement.Crawl => mode == MovementMode.Crawl,
        AllowedMovement.Trot => mode is MovementMode.Crawl or MovementMode.Sneak or MovementMode.Walk or MovementMode.Trot,
        AllowedMovement.Run => mode != MovementMode.Sprint,
        AllowedMovement.Sprint => true,
        _ => false,
    };

    static int ModeRank(MovementMode mode) => Array.IndexOf(SpeedOrder, mode);

    static MovementMode ClampModeToAllowed(MovementMode mode, int allowedMask)
    {
        if (allowedMask == 0) return mode;
        if ((allowedMask & ModeBit(mode)) != 0) return mode;
        // Nejrychlejší povolený způsob, který není rychlejší než požadovaný;
        // když takový není, nejrychlejší povolený vůbec (chování před refaktorem).
        for (var r = ModeRank(mode); r >= 0; r--)
            if ((allowedMask & ModeBit(SpeedOrder[r])) != 0) return SpeedOrder[r];
        return FastestAllowed(allowedMask);
    }

    static MovementMode NearestSlowerOffered(SpeciesMovement species, MovementMode desired)
    {
        var rank = ModeRank(desired);
        MovementMode? pick = null;
        for (var r = rank; r >= 0; r--)
        {
            var mode = SpeedOrder[r];
            if (species.Offers(mode))
            {
                pick = mode;
                break;
            }
        }

        return pick ?? species.AvailableModes.OrderBy(ModeRank).First();
    }

    static void ValidateTarget(MoveTarget target)
    {
        ValidatePosition(target.X, nameof(target));
        ValidatePosition(target.Z, nameof(target));
    }

    static void ValidatePosition(double value, string name)
    {
        if (!double.IsFinite(value)) throw new ArgumentOutOfRangeException(name, value, "Souřadnice musí být konečné číslo.");
    }
}