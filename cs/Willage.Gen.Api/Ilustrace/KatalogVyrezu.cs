namespace Willage.Gen.Api.Ilustrace;

/// <summary>Gen-UI 9: jeden řádek katalogu = skupina parametrů (modul + název skupiny ze schématu) → recept výřezu a popisek pod obrázkem.</summary>
public sealed record ZaznamVyrezu(string Modul, string Skupina, string Recept, string Popisek);

/// <summary>
/// Gen-UI 9: katalog referenčních výřezů – DATA (tabulka skupina → recept), okno ji jen čte. Skupina bez záznamu nemá výřez a zůstává na zástupném
/// obrázku (podle cesty <c>ilustrace/&lt;modul&gt;/&lt;skupina&gt;.png</c>). Přidání výřezu = nový řádek + recept, žádná změna okna.
/// </summary>
public static class KatalogVyrezu
{
    public static readonly IReadOnlyDictionary<string, Func<HodnotyVyrezu, Vyrez>> Recepty = new Dictionary<string, Func<HodnotyVyrezu, Vyrez>>
    {
        ["rozmery"] = RecepryOblasti.Rozmery, ["klima-oblasti"] = RecepryOblasti.MapaKlimatu, ["biom-oblasti"] = RecepryOblasti.Biomy, ["horniny-oblasti"] = RecepryOblasti.Horniny,
        ["masiv"] = RecepryTvar.Masiv, ["sopky"] = RecepryTvar.Sopky,
        ["kontinenty"] = RecepryTvar.Kontinenty, ["more"] = RecepryTvar.More, ["sev"] = RecepryTvar.Sev, ["ostrovy"] = RecepryTvar.Ostrovy, ["panve"] = RecepryTvar.Panve,
        ["vrstvy"] = RecepryHorniny.Vrstvy,
        ["odtok"] = RecepryEroze.Odtok, ["eroze"] = RecepryEroze.Eroze, ["toky"] = RecepryEroze.Toky,
        ["teplota"] = RecepryKlima.Teplota, ["srazky"] = RecepryKlima.Srazky, ["oazy"] = RecepryKlima.Oazy, ["biomy"] = RecepryKlima.Biomy,
    };

    public static readonly IReadOnlyList<ZaznamVyrezu> Zaznamy = new ZaznamVyrezu[]
    {
        new("M0", "Rozměry", "rozmery", "mřížka bloků světa a začáteční blok (žlutě)"),
        new("M1", "Mapa klimatu", "klima-oblasti", "oblasti klimatu: rozteč zdrojů a rozpití hranic"),
        new("M1", "Biomy", "biom-oblasti", "oblasti biomů: rozteč zdrojů a rozpití hranic"),
        new("M1", "Mapa hornin", "horniny-oblasti", "oblasti hornin: rozteč zdrojů a rozpití hranic"),
        new("M1", "Masiv E87", "masiv", "výška terénu: vlnění masivu, zdvih a detail"),
        new("M1", "Sopky", "sopky", "kužely sopek: počet, výška, sklon a kráter"),
        new("M2", "Kontinenty", "kontinenty", "pevniny: počet, velikost a členitost pobřeží"),
        new("M2", "Moře", "more", "hladina moře, hloubka pánve a podíl moře"),
        new("M2", "Šev torusu", "sev", "šev, kde se okraje mapy potkávají: měkký pás a zvlnění"),
        new("M2", "Ostrovy a start", "ostrovy", "ostrovy a začáteční oblast (oranžově)"),
        new("M2", "Pánve", "panve", "prohlubně: počet, poloměr a hloubka"),
        new("M3", "Vrstvy a mince E82", "vrstvy", "svislý řez: pásma hornin a vložka vápence"),
        new("M4", "Odtok a srážky", "odtok", "průtok (modře): srážky a podíl odtoku"),
        new("M4", "Stream power", "eroze", "eroze (oranžově): K, m, počet kroků a strop eroze"),
        new("M4", "Toky a vodníci", "toky", "koryta tam, kde povodí přesáhne práh"),
        new("M5", "Zeměpis a teplota", "teplota", "teplota: výškový gradient a hladina moře"),
        new("M5", "Vítr a vlhkost", "srazky", "srážky při větru zleva: návětrná strana a srážkový stín"),
        new("M5", "Oázy", "oazy", "oázy v poušti: rozteč, pravděpodobnost a poloměr"),
        new("M5", "Biomy", "biomy", "biomy podle prahů teploty"),
    };


    /// <summary>Ukázkové změny hodnot (pro galerii a testy): po použití se výřez receptu viditelně liší od výchozího.</summary>
    public static readonly IReadOnlyDictionary<string, (string id, double hodnota)[]> Ukazky = new Dictionary<string, (string, double)[]>
    {
        ["rozmery"] = new[] { ("BlokM", 256.0), ("StartBlok.0", 4), ("StartBlok.1", 9) },
        ["klima-oblasti"] = new[] { ("KlimaMapaRoztecM", 1024.0), ("KlimaMapaPrechodM", 1500) },
        ["biom-oblasti"] = new[] { ("BiomRoztecM", 512.0), ("BiomPrechodM", 640) },
        ["horniny-oblasti"] = new[] { ("HorninyRoztecM", 384.0), ("HorninyPrechodM", 320) },
        ["masiv"] = new[] { ("P87AmpM", 22.0), ("P87Freq", 0.014), ("MasivZdvihM", 15) },
        ["sopky"] = new[] { ("Sopek", 4.0), ("SopkaVyskaMaxM", 70), ("SopkaSklonDeg", 28) },
        ["kontinenty"] = new[] { ("KontinentuMax", 2.0), ("KontinentVelikost", 1.4), ("ClenitostSila", 0.4) },
        ["more"] = new[] { ("HladinaMoreM", 75.0), ("PodilMore", 0.45) },
        ["sev"] = new[] { ("SevMekkyPasM", 0.0), ("SevZvlneniM", 900) },
        ["ostrovy"] = new[] { ("OstrovuPocet", 9.0), ("OstrovPolomerM", 1100), ("StartPolomerM", 900) },
        ["panve"] = new[] { ("PanviPocet", 7.0), ("PanevPolomerM", 900), ("PanevHloubkaM", 40) },
        ["vrstvy"] = new[] { ("PasmoSedimenty", 0.6), ("PasmoSvrchni", 0.15), ("P82Podil", 0.9) },
        ["odtok"] = new[] { ("Srazky", 5.0), ("OdtokPodil", 0.3) },
        ["eroze"] = new[] { ("K", 4e-5), ("KrokuCasu", 60.0), ("MaxEroseM", 60) },
        ["toky"] = new[] { ("AKritM2", 40000.0) },
        ["teplota"] = new[] { ("VyskovyGradientCNaM", 0.15), ("HladinaMoreM", 110) },
        ["srazky"] = new[] { ("OrografieZesileni", 150.0), ("VlhkostMin", 0.5) },
        ["oazy"] = new[] { ("OazaPravdepodobnost", 0.9), ("OazaPolomerM", 200) },
        ["biomy"] = new[] { ("TTundraC", 6.0), ("TTajgaC", 14), ("TTropyC", 26) },
    };

    /// <summary>Výchozí hodnoty = prázdná sada (recepty mají vestavěné výchozí hodnoty schématu); s ukázkovou změnou = <see cref="Ukazky"/>.</summary>
    public static HodnotyVyrezu UkazkovaZmena(string recept)
    {
        var h = new HodnotyVyrezu(); foreach (var (id, v) in Ukazky[recept]) h.S(id, v); return h;
    }

    public static ZaznamVyrezu? Najdi(string modul, string skupina) => Zaznamy.FirstOrDefault(z => z.Modul == modul && z.Skupina == skupina);

    public static Vyrez Vytvor(string recept, HodnotyVyrezu h) => Recepty[recept](h);
}
