using Willage.Gen.Api.Ilustrace;
using Willage.Gen.Api.Konfigurator;

namespace Willage.Gen.Testy;

/// <summary>Gen-UI 9: referenční výřezy mapy u skupin parametrů – čistá logika (Willage.Gen.Api/Ilustrace). Volá se z TestyGenUi (--jen=GENUI).</summary>
public static class TestyVyrezy
{
    static Vyrez V(string recept, HodnotyVyrezu? h = null) => KatalogVyrezu.Vytvor(recept, h ?? new HodnotyVyrezu());
    static int Pocet(Vyrez v, Func<int, bool> p) { int c = 0; for (int i = 0; i < v.H.Length; i++) if (p(i)) c++; return c; }

    public static void Spust(IReadOnlyDictionary<string, PopisKonfiguratoru> vse)
    {
        T.Sekce("Gen-UI 9: referenční výřezy – hodnoty, šum, vykreslení");
        var hv = HodnotyVyrezu.Z(new Dictionary<string, string> { ["ParametrySveta.PodilMore"] = "0.5", ["ParametrySveta.More"] = "true", ["ParametrySveta.StartBlok"] = "[3,7]", ["ParametrySveta.Klima"] = "\"mirne\"", ["x.Tab"] = "{\"a\":1}", ["x.Zly"] = "nesmysl{" });
        T.Je(hv.V("PodilMore", 0) == 0.5 && hv.Ano("More", false) && hv.V("StartBlok.0", 0) == 3 && hv.V("StartBlok.1", 0) == 7 && !hv.Ma("Klima") && !hv.Ma("Tab") && hv.V("Chybi", 9) == 9, "HodnotyVyrezu: číslo, logická hodnota, dvojice; text a tabulka se ignorují");
        T.Je(HodnotyVyrezu.Kratke("ParametryEroze.K") == "K" && HodnotyVyrezu.Kratke("prusak_v1.json.Tabulka") == "Tabulka" && HodnotyVyrezu.Kratke("Id") == "Id", "krátké id parametru");
        T.Je(ReferencniTeren.Hash(3, 4, 5) == ReferencniTeren.Hash(3, 4, 5) && ReferencniTeren.Hash(3, 4, 5) != ReferencniTeren.Hash(4, 3, 5) && ReferencniTeren.Fbm(1.3f, 2.1f, 1) is >= 0 and <= 1, "šum je deterministický a v 0..1");
        var z = ReferencniTeren.Zaklad(16, 16, 3); T.Je(Math.Abs(z.Min()) < 1e-6 && Math.Abs(z.Max() - 1) < 1e-6, "základní terén normalizovaný 0..1");

        int celkem = 0;
        foreach (var (recept, f) in KatalogVyrezu.Recepty)
        {
            var a = V(recept); var a2 = V(recept); var b = V(recept, KatalogVyrezu.UkazkovaZmena(recept));
            var ra = VyrezRender.Rgba(a);
            bool ok = a.N >= 4 && a.M >= 4 && a.N <= 64 && a.M <= 64 && ra.Length == a.N * a.M * 4 && Enumerable.Range(0, a.N * a.M).All(i => ra[i * 4 + 3] == 255)
                && ra.SequenceEqual(VyrezRender.Rgba(a2)) && !ra.SequenceEqual(VyrezRender.Rgba(b)) && a.H.All(float.IsFinite) && b.H.All(float.IsFinite);
            T.Je(ok, $"recept „{recept}“: {a.N}×{a.M}, deterministický, ukázková změna výřez změní");
            celkem += ok ? 1 : 0;
        }
        T.Je(celkem == KatalogVyrezu.Recepty.Count && KatalogVyrezu.Ukazky.Keys.ToHashSet().SetEquals(KatalogVyrezu.Recepty.Keys), $"všech {celkem} receptů má ukázku změny");

        T.Sekce("Gen-UI 9: výřezy reagují na hodnoty parametrů (živě)");
        var more0 = V("more", new HodnotyVyrezu().S("HladinaMoreM", 0)); var more1 = V("more"); var more2 = V("more", new HodnotyVyrezu().S("HladinaMoreM", 90));
        T.Je(more0.PocetMore() == 0 && more1.PocetMore() > 0 && more2.PocetMore() > more1.PocetMore(), $"Moře: vyšší hladina = víc moře ({more0.PocetMore()} < {more1.PocetMore()} < {more2.PocetMore()})");
        var e0 = V("eroze", new HodnotyVyrezu().S("K", 0)); var e1 = V("eroze"); var e2 = V("eroze", new HodnotyVyrezu().S("K", 5e-5)); var e3 = V("eroze", new HodnotyVyrezu().S("MaxEroseM", 0));
        T.Je(e0.Q.All(q => q == 0) && e3.Q.All(q => q == 0) && e1.PrumerVysky() < e0.PrumerVysky() && e2.PrumerVysky() < e1.PrumerVysky(), $"Stream power: K = 0 nebo strop 0 nic, vyšší K víc eroze (průměr {e0.PrumerVysky():0.00} > {e1.PrumerVysky():0.00} > {e2.PrumerVysky():0.00} m)");
        int Rek(Vyrez v) => Pocet(v, i => v.Q[i] > 0);
        T.Je(Rek(V("toky", new HodnotyVyrezu().S("AKritM2", 1e12))) == 0 && Rek(V("toky", new HodnotyVyrezu().S("AKritM2", 40000))) > Rek(V("toky")) && Rek(V("toky")) > 0, $"Toky: nižší práh = víc koryt ({Rek(V("toky", new HodnotyVyrezu().S("AKritM2", 40000)))} > {Rek(V("toky"))})");
        double Soucet(Vyrez v) => v.Q.Sum(q => (double)q);
        T.Je(Soucet(V("odtok", new HodnotyVyrezu().S("Srazky", 5))) > Soucet(V("odtok")) && Soucet(V("odtok", new HodnotyVyrezu().S("OdtokPodil", 0))) < Soucet(V("odtok")), "Odtok: víc srážek / vyšší podíl odtoku = víc vody");
        var bi = V("biomy"); var bi2 = V("biomy", new HodnotyVyrezu().S("TLedC", 5).S("TTundraC", 8));
        T.Je(Pocet(bi2, i => bi2.T[i] == 0) > Pocet(bi, i => bi.T[i] == 0) && Pocet(bi, i => bi.T[i] == 5) == Pocet(bi2, i => bi2.T[i] == 5) && bi.T.All(t => t <= 5), "Biomy: vyšší práh ledu = víc ledu, moře se nemění");
        var oz = V("oazy"); var oz1 = V("oazy", new HodnotyVyrezu().S("OazaPravdepodobnost", 1)); var oz0 = V("oazy", new HodnotyVyrezu().S("OazaZapnuta", 0));
        T.Je(oz0.T.All(t => t == 0) && Pocet(oz1, i => oz1.T[i] > 0) > Pocet(oz, i => oz.T[i] > 0) && Pocet(oz, i => oz.T[i] > 0) > 0, "Oázy: vypnuto = poušť, vyšší pravděpodobnost = víc oáz");
        var r0 = V("rozmery"); var r1 = V("rozmery", new HodnotyVyrezu().S("BlokM", 256));
        T.Je(r0.N == 32 && r1.N == 16 && Pocet(r0, i => r0.T[i] == 2) == 1 && r0.T[r0.Index(14, 14)] == 2 && V("rozmery", new HodnotyVyrezu().S("StartBlok.0", 3).S("StartBlok.1", 5)).T[r0.Index(3, 5)] == 2, "Rozměry: SvetMaxM/BlokM bloků na stranu, jeden začáteční blok");
        var vr = V("vrstvy"); var vr2 = V("vrstvy", new HodnotyVyrezu().S("PasmoSedimenty", 0.9)); var vr3 = V("vrstvy", new HodnotyVyrezu().S("P82Vapenec", 0));
        T.Je(Pocet(vr2, i => vr2.T[i] is 2 or 4) > Pocet(vr, i => vr.T[i] is 2 or 4) && Pocet(vr, i => vr.T[i] == 4) > 0 && Pocet(vr3, i => vr3.T[i] == 4) == 0 && vr.M == 48, "Vrstvy: víc sedimentů = tlustší pásmo, vápenec se dá vypnout");
        var so0 = V("sopky", new HodnotyVyrezu().S("Sopek", 0)); var so = V("sopky");
        T.Je(so0.H.Max() < 62 && so.H.Max() > so0.H.Max() + 20 && V("sopky", new HodnotyVyrezu().S("SopkaVyskaMaxM", 80)).H.Max() > so.H.Max(), "Sopky: bez sopek plocha, výška kužele roste s parametrem");
        var pa0 = V("panve", new HodnotyVyrezu().S("PanviPocet", 0)); var pa = V("panve", new HodnotyVyrezu().S("PanevHloubkaM", 50));
        T.Je(pa0.H.Min() > 60 && pa.H.Min() < pa0.H.Min() - 15, "Pánve: bez pánví rovina, hloubka klesá s parametrem");
        var sv = V("sev", new HodnotyVyrezu().S("SevMekkyPasM", 0)); var sv2 = V("sev");
        float Skok(Vyrez v) { float m = 0; for (int y = 0; y < v.M; y++) for (int x = 1; x < v.N; x++) m = Math.Max(m, Math.Abs(v.H[v.Index(x, y)] - v.H[v.Index(x - 1, y)])); return m; }
        T.Je(Skok(sv) > Skok(sv2) + 5, $"Šev: bez měkkého pásu je skok ostřejší ({Skok(sv):0.0} > {Skok(sv2):0.0} m)");
        var os0 = V("ostrovy", new HodnotyVyrezu().S("OstrovuPocet", 0)); var os = V("ostrovy");
        T.Je(Pocet(os, i => !os.JeMore(i)) > Pocet(os0, i => !os0.JeMore(i)) && Pocet(os0, i => os0.Q[i] > 0.9f) > 0, "Ostrovy: víc pevniny s ostrovy, začáteční oblast je vždy");
        var kn = V("kontinenty", new HodnotyVyrezu().S("KontinentuMax", 1).S("KontinentVelikost", 2)); var kn2 = V("kontinenty", new HodnotyVyrezu().S("KontinentVelikost", 0.3));
        T.Je(Pocet(kn, i => !kn.JeMore(i)) > Pocet(kn2, i => !kn2.JeMore(i)), "Kontinenty: větší kontinent = víc pevniny");
        T.Je(Soucet(V("srazky", new HodnotyVyrezu().S("OrografieZesileni", 200))) != Soucet(V("srazky")) && V("teplota", new HodnotyVyrezu().S("VyskovyGradientCNaM", 0.2)).Q.Min() < V("teplota").Q.Min(), "Vítr a vlhkost / Teplota reagují na parametry");
        T.Je(new[] { "masiv", "klima-oblasti", "biom-oblasti", "horniny-oblasti" }.All(r => V(r, KatalogVyrezu.UkazkovaZmena(r)).H.Zip(V(r).H).Any(p => p.First != p.Second) || V(r, KatalogVyrezu.UkazkovaZmena(r)).T.Zip(V(r).T).Any(p => p.First != p.Second)), "Masiv a oblasti reagují na parametry");

        T.Sekce("Gen-UI 9: katalog skupin → výřezy (data)");
        var skup = vse.Values.SelectMany(k => k.Skupiny.Select(s => (k.Modul, s.Nazev))).ToHashSet();
        var zaz = KatalogVyrezu.Zaznamy;
        T.Je(zaz.All(zz => skup.Contains((zz.Modul, zz.Skupina)) && KatalogVyrezu.Recepty.ContainsKey(zz.Recept) && zz.Popisek.Length > 10), $"každý záznam katalogu odpovídá skutečné skupině schématu ({zaz.Count} ze {skup.Count} skupin)");
        T.Je(zaz.Select(zz => (zz.Modul, zz.Skupina)).Distinct().Count() == zaz.Count && zaz.Select(zz => zz.Recept).Distinct().Count() <= KatalogVyrezu.Recepty.Count && KatalogVyrezu.Recepty.Keys.All(r => zaz.Any(zz => zz.Recept == r)), "skupiny se neopakují, každý recept je použit");
        var bez = skup.Where(s => KatalogVyrezu.Najdi(s.Modul, s.Nazev) is null).OrderBy(s => s.Modul).ToList();
        T.Je(bez.Count == skup.Count - zaz.Count && bez.Count > 0, $"skupiny bez výřezu (zástupný obrázek): {bez.Count}: {string.Join(", ", bez.Select(s => s.Modul + "/" + s.Nazev))}");
        // parametry použité recepty musí existovat ve schématu příslušné skupiny (jinak by ukázka lhala)
        var ids = vse.Values.SelectMany(k => k.Skupiny.SelectMany(s => s.Editory.Select(e => (k.Modul, s.Nazev, Id: HodnotyVyrezu.Kratke(e.Parametr.Id))))).ToList();
        var chybi = zaz.SelectMany(zz => KatalogVyrezu.Ukazky[zz.Recept].Select(u => (zz, id: u.id.Split('.')[0]))).Where(x => !ids.Any(e => e.Modul == x.zz.Modul && e.Nazev == x.zz.Skupina && e.Id == x.id)).Select(x => x.zz.Modul + "/" + x.zz.Skupina + ":" + x.id).ToList();
        T.Je(chybi.Count == 0, "ukázkové parametry receptů existují ve své skupině schématu" + (chybi.Count > 0 ? ": chybí " + string.Join(", ", chybi) : ""));
    }
}
