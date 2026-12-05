using System.Text.Json;
using Willage.Sim.Entity.Komponenty;

namespace Willage.Sim.Profily;

/// <summary>Načtení profilu z JSON a kontrola vstupu (<see cref="System.Text.Json"/>).</summary>
internal static class NacitaniProfilu
{
    static readonly HashSet<string> Koren = new(StringComparer.Ordinal)
    {
        "druh", "polomerHledaniM", "polovicniVzdalenostM", "hystereze", "prahSpechu", "prahPrilezitosti",
        "prahZahozeni", "kratkaVecMaxS", "reakceOhrozeni", "vahaOhrozeni", "whitelist", "blacklist", "cinnosti", "zajmy"
    };

    static readonly HashSet<string> Cinnost = new(StringComparer.Ordinal)
        { "cinnost", "potreba", "zaklad", "vaha", "kratka" };

    static readonly HashSet<string> Zajem = new(StringComparer.Ordinal)
        { "cinnost", "potreba", "cil", "hodnota", "kratka" };

    public static ProfilDruhu CtiProfil(JsonElement obj)
    {
        string druh = "";
        try
        {
            druh = CtiRetezec(obj, "druh", druh, povinny: true) ?? "";
            if (string.IsNullOrWhiteSpace(druh))
                throw Chyba(druh, "druh", "druh nesmí být prázdný");

            OverNezname(obj, Koren, druh);

            var profil = new ProfilDruhu
            {
                Druh = druh,
                PolomerHledaniM = CtiCislo(obj, "polomerHledaniM", 0, druh),
                PolovicniVzdalenostM = CtiCislo(obj, "polovicniVzdalenostM", 0, druh),
                Hystereze = CtiCislo(obj, "hystereze", 0, druh),
                PrahSpechu = CtiCislo(obj, "prahSpechu", 0, druh),
                PrahPrilezitosti = CtiCislo(obj, "prahPrilezitosti", 0, druh),
                PrahZahozeni = CtiCislo(obj, "prahZahozeni", 0, druh),
                KratkaVecMaxS = CtiCislo(obj, "kratkaVecMaxS", 0, druh),
                ReakceOhrozeni = CtiRetezec(obj, "reakceOhrozeni", "utikat", false) ?? "utikat",
                VahaOhrozeni = CtiCislo(obj, "vahaOhrozeni", 0, druh),
                Whitelist = CtiRetezcovySeznam(obj, "whitelist"),
                Blacklist = CtiRetezcovySeznam(obj, "blacklist"),
                Cinnosti = CtiCinnosti(obj, druh),
                Zajmy = CtiZajmy(obj, druh),
            };

            if (!(profil.PolovicniVzdalenostM > 0) || double.IsInfinity(profil.PolovicniVzdalenostM))
                throw Chyba(druh, "polovicniVzdalenostM", "musí být kladné konečné číslo");

            return profil;
        }
        catch (InvalidDataException) { throw; }
        catch (JsonException ex) { throw new InvalidDataException(string.IsNullOrEmpty(druh) ? ex.Message : $"{druh}: {ex.Message}", ex); }
    }

    static IReadOnlyList<PravidloCinnosti> CtiCinnosti(JsonElement obj, string druh)
    {
        if (!obj.TryGetProperty("cinnosti", out var pole) || pole.ValueKind == JsonValueKind.Null)
            return Array.Empty<PravidloCinnosti>();
        if (pole.ValueKind != JsonValueKind.Array) throw Chyba(druh, "cinnosti", "očekáváno pole");
        var list = new List<PravidloCinnosti>();
        foreach (var el in pole.EnumerateArray())
        {
            OverNezname(el, Cinnost, druh);
            var cinnost = CtiRetezec(el, "cinnost", "", true);
            if (string.IsNullOrWhiteSpace(cinnost)) throw Chyba(druh, "cinnost", "činnost nesmí být prázdná");
            DruhPotreby? potreba = el.TryGetProperty("potreba", out var p) && p.ValueKind != JsonValueKind.Null
                ? CtiPotrebu(p, druh, "potreba") : null;
            double zaklad = CtiCislo(el, "zaklad", 0, druh);
            double vaha = CtiCislo(el, "vaha", 0, druh);
            bool kratka = CtiBool(el, "kratka", false);
            list.Add(new PravidloCinnosti(cinnost!, potreba, zaklad, vaha, kratka));
        }
        return list;
    }

    static IReadOnlyList<PravidloZajmu> CtiZajmy(JsonElement obj, string druh)
    {
        if (!obj.TryGetProperty("zajmy", out var pole) || pole.ValueKind == JsonValueKind.Null)
            return Array.Empty<PravidloZajmu>();
        if (pole.ValueKind != JsonValueKind.Array) throw Chyba(druh, "zajmy", "očekáváno pole");
        var list = new List<PravidloZajmu>();
        foreach (var el in pole.EnumerateArray())
        {
            OverNezname(el, Zajem, druh);
            var cinnost = CtiRetezec(el, "cinnost", "", true);
            if (string.IsNullOrWhiteSpace(cinnost)) throw Chyba(druh, "cinnost", "činnost nesmí být prázdná");
            if (!el.TryGetProperty("potreba", out var pEl)) throw Chyba(druh, "potreba", "chybí potřeba u zájmu");
            var potreba = CtiPotrebu(pEl, druh, "potreba");
            var cil = CtiRetezec(el, "cil", "", true);
            if (string.IsNullOrWhiteSpace(cil)) throw Chyba(druh, "cil", "cíl nesmí být prázdný");
            double hodnota = CtiCislo(el, "hodnota", 0, druh);
            bool kratka = CtiBool(el, "kratka", false);
            list.Add(new PravidloZajmu(cinnost!, potreba, cil!, hodnota, kratka));
        }
        return list;
    }

    static DruhPotreby CtiPotrebu(JsonElement el, string druh, string pole)
    {
        if (el.ValueKind != JsonValueKind.String) throw Chyba(druh, pole, "potřeba musí být text");
        var text = el.GetString()!;
        return text.ToLowerInvariant() switch
        {
            "hlad" => DruhPotreby.Hlad,
            "zizen" => DruhPotreby.Zizen,
            "unava" => DruhPotreby.Unava,
            "stres" => DruhPotreby.Stres,
            _ => throw Chyba(druh, pole, $"neznámá potřeba „{text}“"),
        };
    }

    static IReadOnlyList<string> CtiRetezcovySeznam(JsonElement obj, string vlastnost)
    {
        if (!obj.TryGetProperty(vlastnost, out var pole) || pole.ValueKind == JsonValueKind.Null)
            return Array.Empty<string>();
        if (pole.ValueKind != JsonValueKind.Array) return Array.Empty<string>();
        var list = new List<string>();
        foreach (var el in pole.EnumerateArray())
        {
            if (el.ValueKind != JsonValueKind.String) continue;
            list.Add(el.GetString()!);
        }
        return list;
    }

    static double CtiCislo(JsonElement obj, string vlastnost, double vychozi, string druh)
    {
        if (!obj.TryGetProperty(vlastnost, out var el) || el.ValueKind == JsonValueKind.Null) return vychozi;
        if (el.ValueKind != JsonValueKind.Number) throw Chyba(druh, vlastnost, "očekáváno číslo");
        double hodnota = el.GetDouble();
        if (!(hodnota >= 0) || double.IsNaN(hodnota) || double.IsInfinity(hodnota))
            throw Chyba(druh, vlastnost, "číslo musí být nezáporné a konečné");
        return hodnota;
    }

    static bool CtiBool(JsonElement obj, string vlastnost, bool vychozi)
    {
        if (!obj.TryGetProperty(vlastnost, out var el) || el.ValueKind == JsonValueKind.Null) return vychozi;
        return el.ValueKind == JsonValueKind.True || (el.ValueKind == JsonValueKind.False ? false : vychozi);
    }

    static string? CtiRetezec(JsonElement obj, string vlastnost, string vychozi, bool povinny)
    {
        if (!obj.TryGetProperty(vlastnost, out var el) || el.ValueKind == JsonValueKind.Null)
        {
            if (povinny) return null;
            return vychozi;
        }
        if (el.ValueKind != JsonValueKind.String) return vychozi;
        return el.GetString();
    }

    static void OverNezname(JsonElement obj, HashSet<string> povolene, string druh)
    {
        foreach (var p in obj.EnumerateObject())
        {
            if (!povolene.Contains(p.Name))
                throw Chyba(druh, p.Name, "neznámá vlastnost");
        }
    }

    static InvalidDataException Chyba(string druh, string pole, string zprava)
    {
        var prefix = string.IsNullOrEmpty(druh) ? "" : $"{druh}: ";
        return new InvalidDataException($"{prefix}{pole}: {zprava}");
    }
}