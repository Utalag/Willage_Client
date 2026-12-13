using Willage.Organism.Decision;

namespace Willage.Organism.Tests;

/// <summary>
/// Sdílený testovací stub světa pro řez 2 M06: entity a zdroje se nastavují přímo,
/// dotazy počítají volání, aby šlo ověřit dotazování jen podle aktivních potřeb.
/// Nejbližší zdroj je nejbližší dostupný; když žádný dostupný není, vrátí nejbližší
/// nedostupný s Available=false, aby šel otestovat důvod chybějícího prostředku.
/// </summary>
internal sealed class WorldQueryStub : IWorldQuery
{
    readonly List<WorldEntityInfo> _entities = new();
    readonly List<(ResourceKind Kind, WorldResourceInfo Info)> _resources = new();

    /// <summary>Počet dotazů na entitu.</summary>
    public int EntityQueries;
    /// <summary>Počet dotazů na zdroj.</summary>
    public int ResourceQueries;

    /// <summary>Přidá entitu do světa, volitelně s rychlostí pohybu v m/s (řez 4).</summary>
    public void AddEntity(string id, double x, double z, WorldEntityKind kind, double speedMS = 0)
        => _entities.Add(new WorldEntityInfo(id, x, z, kind) { SpeedMS = speedMS });

    /// <summary>Přesune existující entitu na novou polohu a nastaví její rychlost (pohybující se cíl).</summary>
    public void MoveEntity(string id, double x, double z, double speedMS = 0)
    {
        for (var i = 0; i < _entities.Count; i++)
            if (_entities[i].EntityId == id)
                _entities[i] = _entities[i] with { X = x, Z = z, SpeedMS = speedMS };
    }

    /// <summary>Nastaví rychlost pohybu existující entity bez přesunu (kořist začne utíkat).</summary>
    public void SetEntitySpeed(string id, double speedMS)
    {
        for (var i = 0; i < _entities.Count; i++)
            if (_entities[i].EntityId == id) _entities[i] = _entities[i] with { SpeedMS = speedMS };
    }

    /// <summary>Odebere entitu ze světa (ztráta cíle).</summary>
    public void RemoveEntity(string id) => _entities.RemoveAll(e => e.EntityId == id);

    /// <summary>Odebere zdroj prostředku ze světa.</summary>
    public void RemoveResource(string id) => _resources.RemoveAll(r => r.Info.ResourceId == id);

    /// <summary>Přidá zdroj prostředku do světa.</summary>
    public void AddResource(ResourceKind kind, string id, double x, double z, bool available = true)
        => _resources.Add((kind, new WorldResourceInfo(id, x, z, available)));

    /// <inheritdoc />
    public bool TryGetEntity(string entityId, out WorldEntityInfo entity)
    {
        EntityQueries++;
        for (var i = 0; i < _entities.Count; i++)
        {
            if (_entities[i].EntityId == entityId)
            {
                entity = _entities[i];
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
        var found = false;
        var bestAvailable = false;
        var bestDistance = double.MaxValue;
        resource = default;
        for (var i = 0; i < _resources.Count; i++)
        {
            var (resourceKind, info) = _resources[i];
            if (resourceKind != kind) continue;
            var dx = info.X - x;
            var dz = info.Z - z;
            var distance = dx * dx + dz * dz;
            // Dostupný zdroj má přednost před nedostupným, uvnitř skupiny rozhoduje vzdálenost.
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
}
