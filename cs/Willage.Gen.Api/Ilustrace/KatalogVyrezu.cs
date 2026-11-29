namespace Willage.Gen.Api.Ilustrace;

/// <summary>
/// Gen-UI 9: registr receptů živých referenčních výřezů (pevný malý kus mapy / řezu / izometrického bloku definovaný v kódu, nezávislý na generátoru světa).
/// Které skupině patří který recept, říká tabulka <see cref="KatalogIlustraci"/> (ilustrace-skupin.csv), ne okno.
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
        ["koryto"] = RecepryVoda.Koryto, ["regionalni"] = RecepryVoda.Regionalni, ["pasma"] = RecepryKlima.Pasma, ["teplota"] = RecepryKlima.Teplota, ["srazky"] = RecepryKlima.Srazky, ["oazy"] = RecepryKlima.Oazy, ["biomy"] = RecepryKlima.Biomy,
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
        ["koryto"] = new[] { ("KorytoA", 6.0), ("KorytoC", 1.2), ("KorytoMinSirkaM", 3), ("KorytoMaxHloubkaM", 5) },
        ["pasma"] = new[] { ("Planety.mirne.Pasma.tropy.Zapnuto", 1.0), ("Planety.mirne.Pasma.tropy.Podil", 0.3), ("Planety.mirne.Pasma.mirne.Podil", 0.2) },
        ["regionalni"] = new[] { ("PolomerHladinyM", 120.0), ("HloubkaD0M", 4), ("ZesileniUdoliBeta", 3) },
    };

    /// <summary>Výchozí hodnoty = prázdná sada (recepty mají vestavěné výchozí hodnoty schématu); s ukázkovou změnou = <see cref="Ukazky"/>.</summary>
    public static HodnotyVyrezu UkazkovaZmena(string recept)
    {
        var h = new HodnotyVyrezu(); foreach (var (id, v) in Ukazky[recept]) h.S(id, v); return h;
    }

    public static Vyrez Vytvor(string recept, HodnotyVyrezu h) => Recepty[recept](h);
}
