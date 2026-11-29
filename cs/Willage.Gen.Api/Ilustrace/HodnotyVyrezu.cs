using System.Globalization;
using System.Text.Json;

namespace Willage.Gen.Api.Ilustrace;

/// <summary>
/// Gen-UI 9: hodnoty parametrů pro recepty výřezů, klíč = krátké id (část za poslední tečkou, např. „HladinaMoreM“). Čísla, logické hodnoty (1/0)
/// a dvojice [x,y] (klíče „Id.0“, „Id.1“) z JSON textu parametru; chybějící klíč = výchozí hodnota receptu.
/// </summary>
public sealed class HodnotyVyrezu
{
    readonly Dictionary<string, double> _d = new();
    public static string Kratke(string id) { int i = id.LastIndexOf('.'); return i < 0 ? id : id[(i + 1)..]; }

    public double V(string id, double vychozi) => _d.TryGetValue(id, out var v) ? v : vychozi;
    public bool Ano(string id, bool vychozi) => V(id, vychozi ? 1 : 0) >= 0.5;
    public bool Ma(string id) => _d.ContainsKey(id);
    public HodnotyVyrezu S(string id, double v) { _d[id] = v; return this; }
    public HodnotyVyrezu Kopie() { var k = new HodnotyVyrezu(); foreach (var p in _d) k._d[p.Key] = p.Value; return k; }

    /// <summary>Přidá hodnotu z JSON textu parametru: číslo, true/false, pole čísel (klíče „Id.0“), objekty rozvine do „Id.klíč.klíč“ (např. Planety.mirne.Pasma.tropy.Podil); text ignoruje.</summary>
    public HodnotyVyrezu Pridej(string id, string json)
    {
        try { using var doc = JsonDocument.Parse(json); Rozvin(Kratke(id), doc.RootElement, 0); }
        catch (JsonException) { }
        return this;
    }

    void Rozvin(string k, JsonElement r, int hloubka)
    {
        switch (r.ValueKind)
        {
            case JsonValueKind.Number: _d[k] = r.GetDouble(); break;
            case JsonValueKind.True: _d[k] = 1; break;
            case JsonValueKind.False: _d[k] = 0; break;
            case JsonValueKind.Array when hloubka < 6: { int i = 0; foreach (var e in r.EnumerateArray()) Rozvin($"{k}.{i++}", e, hloubka + 1); break; }
            case JsonValueKind.Object when hloubka < 6: foreach (var p in r.EnumerateObject()) Rozvin($"{k}.{p.Name}", p.Value, hloubka + 1); break;
        }
    }

    public static HodnotyVyrezu Z(IEnumerable<KeyValuePair<string, string>> idJson) { var h = new HodnotyVyrezu(); foreach (var p in idJson) h.Pridej(p.Key, p.Value); return h; }
}
