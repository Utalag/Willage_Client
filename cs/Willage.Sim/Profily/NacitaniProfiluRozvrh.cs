using System.Text.Json;
using Willage.Sim.Entity.Komponenty;

namespace Willage.Sim.Profily;

static partial class NacitaniProfilu
{
    static readonly HashSet<string> RozvrhPole = new(StringComparer.Ordinal)
        { "cinnost", "odHodina", "doHodina", "bonus", "potreba", "minPotreba" };

    static IReadOnlyList<PravidloRozvrhu> CtiRozvrh(JsonElement obj, string druh)
    {
        if (!obj.TryGetProperty("rozvrh", out var pole) || pole.ValueKind == JsonValueKind.Null)
            return Array.Empty<PravidloRozvrhu>();
        if (pole.ValueKind != JsonValueKind.Array) throw Chyba(druh, "rozvrh", "očekáváno pole");
        var list = new List<PravidloRozvrhu>();
        foreach (var el in pole.EnumerateArray())
        {
            OverNezname(el, RozvrhPole, druh);
            var cinnost = CtiRetezec(el, "cinnost", "", true, druh);
            if (string.IsNullOrWhiteSpace(cinnost)) throw Chyba(druh, "cinnost", "činnost nesmí být prázdná");
            double od = CtiHodinu(el, "odHodina", druh, false);
            double doH = CtiHodinu(el, "doHodina", druh, true);
            if (Math.Abs(od - doH) < 1e-12) throw Chyba(druh, "odHodina", "odHodina se nesmí rovnat doHodina");
            double bonus = CtiCislo(el, "bonus", 0, druh);
            DruhPotreby? potreba = el.TryGetProperty("potreba", out var p) && p.ValueKind != JsonValueKind.Null
                ? CtiPotrebu(p, druh, "potreba") : null;
            bool maMin = el.TryGetProperty("minPotreba", out var mEl) && mEl.ValueKind != JsonValueKind.Null;
            double minPotreba = maMin ? CtiCislo(el, "minPotreba", 0, druh) : 0;
            if (maMin && potreba is null) throw Chyba(druh, "minPotreba", "minPotreba jen spolu s potrebou");
            if (maMin && (minPotreba < 0 || minPotreba > 100))
                throw Chyba(druh, "minPotreba", "musí být v rozsahu 0–100");
            list.Add(new PravidloRozvrhu(cinnost!, od, doH, bonus, potreba, minPotreba));
        }
        return list;
    }

    /// <summary>Hodina 0–24: <c>odHodina</c> je v &lt;0, 24), <c>doHodina</c> smí být i 24 (konec dne).</summary>
    static double CtiHodinu(JsonElement obj, string vlastnost, string druh, bool smi24)
    {
        if (!obj.TryGetProperty(vlastnost, out var el) || el.ValueKind == JsonValueKind.Null)
            throw Chyba(druh, vlastnost, "chybí hodina");
        if (el.ValueKind != JsonValueKind.Number) throw Chyba(druh, vlastnost, "očekáváno číslo");
        double hodnota = el.GetDouble();
        if (double.IsNaN(hodnota) || double.IsInfinity(hodnota) || hodnota < 0 || hodnota > 24 || (!smi24 && hodnota >= 24))
            throw Chyba(druh, vlastnost, smi24 ? "hodina musí být v rozsahu 0–24" : "hodina musí být v rozsahu 0–24 (bez 24)");
        return hodnota;
    }
}