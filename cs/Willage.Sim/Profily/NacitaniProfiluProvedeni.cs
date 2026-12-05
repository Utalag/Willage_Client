using System.Text.Json;
using Willage.Sim.Entity.Komponenty;

namespace Willage.Sim.Profily;

static partial class NacitaniProfilu
{
    static readonly HashSet<string> ProvedeniPole = new(StringComparer.Ordinal)
    {
        "cinnost", "potreba", "obnovaZaHodinu", "jednorazova", "davkaBodu", "dosahM", "hotovoKdyzPod",
        "trvaniS", "polomerM", "bezpecnaVzdalenostM", "pravdepodobnostUlovu", "pauzaPoNeuspechuS", "stresKoristiPoUniku"
    };

    internal static IReadOnlyList<PravidloProvedeni> CtiProvedeni(JsonElement obj, string druh)
    {
        if (!obj.TryGetProperty("provedeni", out var pole) || pole.ValueKind == JsonValueKind.Null)
            return Array.Empty<PravidloProvedeni>();
        if (pole.ValueKind != JsonValueKind.Array) throw Chyba(druh, "provedeni", "očekáváno pole");
        var list = new List<PravidloProvedeni>();
        foreach (var el in pole.EnumerateArray())
        {
            OverNezname(el, ProvedeniPole, druh);
            var cinnost = CtiRetezec(el, "cinnost", "", true, druh);
            if (string.IsNullOrWhiteSpace(cinnost)) throw Chyba(druh, "cinnost", "činnost nesmí být prázdná");
            DruhPotreby? potreba = el.TryGetProperty("potreba", out var p) && p.ValueKind != JsonValueKind.Null
                ? CtiPotrebu(p, druh, "potreba") : null;
            double davka = CtiCislo(el, "davkaBodu", 1, druh);
            if (!(davka > 0)) throw Chyba(druh, "davkaBodu", "musí být kladné");
            double pravd = CtiCislo(el, "pravdepodobnostUlovu", 0, druh);
            if (pravd > 1) throw Chyba(druh, "pravdepodobnostUlovu", "musí být v rozsahu 0–1");
            list.Add(new PravidloProvedeni
            {
                Cinnost = cinnost!,
                Potreba = potreba,
                ObnovaZaHodinu = CtiCislo(el, "obnovaZaHodinu", 0, druh),
                Jednorazova = CtiCislo(el, "jednorazova", 0, druh),
                DavkaBodu = davka,
                DosahM = CtiCislo(el, "dosahM", 0, druh),
                HotovoKdyzPod = CtiCislo(el, "hotovoKdyzPod", 0, druh),
                TrvaniS = CtiCislo(el, "trvaniS", 0, druh),
                PolomerM = CtiCislo(el, "polomerM", 0, druh),
                BezpecnaVzdalenostM = CtiCislo(el, "bezpecnaVzdalenostM", 0, druh),
                PravdepodobnostUlovu = pravd,
                PauzaPoNeuspechuS = CtiCislo(el, "pauzaPoNeuspechuS", 0, druh),
                StresKoristiPoUniku = CtiCislo(el, "stresKoristiPoUniku", 0, druh),
            });
        }
        return list;
    }
}