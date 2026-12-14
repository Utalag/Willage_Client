using Willage.Organism.Decision;

namespace Willage.Organism.Tests;

/// <summary>
/// Testovací stub světa pro řez 2 M06 a řez 5: entity, zdroje, mrtvoly a zápis úlovku.
/// </summary>
internal sealed class WorldQueryStub : IWorldQuery, IWorldCarcassAccess
{
    sealed class EntityRow
    {
        public required WorldEntityInfo Info;
        public double CarcassMassKg = 60;
        public double CarcassEnergyKJPer100g = 502;
    }

    sealed class ResourceRow
    {
        public required ResourceKind Kind;
        public WorldResourceInfo Info;
        public long CreatedTick = -1;
        public double SmellStartM = 10;
        public double SmellGrowthMPerGameHour = 5;
        public double SmellMaxM = 150;
    }

    readonly List<EntityRow> _entities = new();
    readonly List<ResourceRow> _resources = new();
    readonly Dictionary<string, int> _killCountByPrey = new(StringComparer.Ordinal);

    long _currentTick;

    /// <summary>Počet dotazů na entitu.</summary>
    public int EntityQueries;
    /// <summary>Počet dotazů na zdroj.</summary>
    public int ResourceQueries;
    /// <summary>Počet volání <see cref="TryReportKill"/>.</summary>
    public int KillReports;
    /// <summary>Počet volání <see cref="ConsumeCarcass"/>.</summary>
    public int ConsumeCalls;

    /// <summary>Doba trvání mrtvoly v tikách (pracovně 48 h herních).</summary>
    public long CarcassLifetimeTicks { get; set; } = 28_800;

    /// <summary>Nastaví tik stubu pro stáří pachu a expiraci.</summary>
    public void SetTick(long tick)
    {
        if (tick < _currentTick)
            throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tik nesmí běžet zpět v čase.");
        _currentTick = tick;
    }

    /// <summary>
    /// Přidá entitu; volitelně parametry mrtvoly po <see cref="TryReportKill"/>.
    /// </summary>
    public void AddEntity(string id, double x, double z, WorldEntityKind kind, double speedMS = 0,
        double carcassMassKg = 60, double carcassEnergyKJPer100g = 502)
        => _entities.Add(new EntityRow
        {
            Info = new WorldEntityInfo(id, x, z, kind) { SpeedMS = speedMS },
            CarcassMassKg = carcassMassKg,
            CarcassEnergyKJPer100g = carcassEnergyKJPer100g,
        });

    public void MoveEntity(string id, double x, double z, double speedMS = 0)
    {
        for (var i = 0; i < _entities.Count; i++)
            if (_entities[i].Info.EntityId == id)
                _entities[i].Info = _entities[i].Info with { X = x, Z = z, SpeedMS = speedMS };
    }

    public void SetEntitySpeed(string id, double speedMS)
    {
        for (var i = 0; i < _entities.Count; i++)
            if (_entities[i].Info.EntityId == id)
                _entities[i].Info = _entities[i].Info with { SpeedMS = speedMS };
    }

    public void RemoveEntity(string id) => _entities.RemoveAll(e => e.Info.EntityId == id);

    public void RemoveResource(string id) => _resources.RemoveAll(r => r.Info.ResourceId == id);

    public void AddResource(ResourceKind kind, string id, double x, double z, bool available = true,
        double energyKJPer100g = 0)
    {
        if (kind == ResourceKind.Carcass)
            throw new ArgumentException("Mrtvolu přidej přes AddCarcass nebo TryReportKill.", nameof(kind));
        _resources.Add(new ResourceRow
        {
            Kind = kind,
            Info = new WorldResourceInfo(id, x, z, available) { EnergyKJPer100g = energyKJPer100g },
        });
    }

    public void AddCarcass(string id, double x, double z, double massKg, double energyKJPer100g,
        bool available = true, long createdTick = 0,
        double smellStartM = 10, double smellGrowthMPerGameHour = 5, double smellMaxM = 150)
    {
        if (_resources.Any(r => r.Info.ResourceId == id))
            throw new ArgumentException($"Duplicitní id mrtvoly „{id}“.", nameof(id));
        _resources.Add(new ResourceRow
        {
            Kind = ResourceKind.Carcass,
            CreatedTick = createdTick,
            SmellStartM = smellStartM,
            SmellGrowthMPerGameHour = smellGrowthMPerGameHour,
            SmellMaxM = smellMaxM,
            Info = new WorldResourceInfo(id, x, z, available)
            {
                RemainingMassKg = massKg,
                EnergyKJPer100g = energyKJPer100g,
                SmellOutputRadiusM = smellStartM,
            },
        });
    }

    void TouchTick(long tick)
    {
        if (tick < _currentTick)
            throw new ArgumentOutOfRangeException(nameof(tick), tick, "Tik nesmí běžet zpět v čase.");
        _currentTick = tick;
    }

    void ExpireCarcasses()
    {
        if (CarcassLifetimeTicks <= 0) return;
        for (var i = _resources.Count - 1; i >= 0; i--)
        {
            var row = _resources[i];
            if (row.Kind != ResourceKind.Carcass || row.CreatedTick < 0) continue;
            if (_currentTick - row.CreatedTick >= CarcassLifetimeTicks)
                _resources.RemoveAt(i);
        }
    }

    /// <inheritdoc />
    public bool TryGetEntity(string entityId, out WorldEntityInfo entity)
    {
        EntityQueries++;
        for (var i = 0; i < _entities.Count; i++)
        {
            if (_entities[i].Info.EntityId == entityId)
            {
                entity = _entities[i].Info;
                return true;
            }
        }
        entity = default;
        return false;
    }

    /// <inheritdoc />
    public bool TryGetNearestResource(ResourceKind kind, double x, double z, out WorldResourceInfo resource)
    {
        ResourceQueries++;
        ExpireCarcasses();
        var found = false;
        var bestAvailable = false;
        var bestDistance = double.MaxValue;
        resource = default;
        for (var i = 0; i < _resources.Count; i++)
        {
            var row = _resources[i];
            if (row.Kind != kind) continue;
            var info = PresentResource(row);
            var dx = info.X - x;
            var dz = info.Z - z;
            var distance = dx * dx + dz * dz;
            if (!found || (info.Available && !bestAvailable)
                || (info.Available == bestAvailable && distance < bestDistance))
            {
                found = true;
                bestAvailable = info.Available;
                bestDistance = distance;
                resource = info;
            }
        }
        return found;
    }

    /// <inheritdoc />
    public bool TryGetCarcass(string carcassId, out WorldResourceInfo carcass)
    {
        ExpireCarcasses();
        for (var i = 0; i < _resources.Count; i++)
        {
            var row = _resources[i];
            if (row.Kind != ResourceKind.Carcass || row.Info.ResourceId != carcassId) continue;
            carcass = PresentResource(row);
            return true;
        }
        carcass = default;
        return false;
    }

    WorldResourceInfo PresentResource(ResourceRow row)
    {
        var info = row.Info;
        if (row.Kind == ResourceKind.Carcass && info.EnergyKJPer100g <= 0)
            info = info with { Available = false };
        if (row.Kind != ResourceKind.Carcass || row.CreatedTick < 0)
            return info;
        var ageTicks = _currentTick - row.CreatedTick;
        if (ageTicks < 0) ageTicks = 0;
        var ageHours = ageTicks / (double)Willage.Organism.ModuleCadence.TicksPerGameHour;
        var smell = row.SmellStartM + row.SmellGrowthMPerGameHour * ageHours;
        if (smell > row.SmellMaxM) smell = row.SmellMaxM;
        return info with { SmellOutputRadiusM = smell };
    }

    /// <inheritdoc />
    public bool TryReportKill(long tick, string preyEntityId, out WorldResourceInfo carcass)
    {
        KillReports++;
        TouchTick(tick);
        ExpireCarcasses();
        for (var i = 0; i < _entities.Count; i++)
        {
            var row = _entities[i];
            if (row.Info.EntityId != preyEntityId || row.Info.Kind != WorldEntityKind.Prey)
                continue;
            _killCountByPrey.TryGetValue(preyEntityId, out var kills);
            kills++;
            _killCountByPrey[preyEntityId] = kills;
            var id = $"carcass:{preyEntityId}:{kills}";
            if (_resources.Any(r => r.Info.ResourceId == id))
            {
                carcass = default;
                return false;
            }
            _entities.RemoveAt(i);
            carcass = new WorldResourceInfo(id, row.Info.X, row.Info.Z, true)
            {
                RemainingMassKg = row.CarcassMassKg,
                EnergyKJPer100g = row.CarcassEnergyKJPer100g,
                SmellOutputRadiusM = 10,
            };
            _resources.Add(new ResourceRow
            {
                Kind = ResourceKind.Carcass,
                CreatedTick = tick,
                Info = carcass,
            });
            return true;
        }
        carcass = default;
        return false;
    }

    /// <inheritdoc />
    public double ConsumeCarcass(long tick, string carcassId, double requestedKg)
    {
        ConsumeCalls++;
        TouchTick(tick);
        if (!double.IsFinite(requestedKg) || requestedKg <= 0) return 0;
        ExpireCarcasses();
        for (var i = 0; i < _resources.Count; i++)
        {
            var row = _resources[i];
            if (row.Kind != ResourceKind.Carcass || row.Info.ResourceId != carcassId) continue;
            var remaining = row.Info.RemainingMassKg;
            var taken = requestedKg < remaining ? requestedKg : remaining;
            remaining -= taken;
            var available = remaining > 0;
            row.Info = row.Info with { RemainingMassKg = remaining, Available = available };
            return taken;
        }
        return 0;
    }
}