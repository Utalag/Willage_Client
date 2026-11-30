using System.Globalization;
using Willage.Gen.Data;
using Willage.Gen.Geologie;
using Willage.Gen.Svet;
using Willage.Koncepty;

namespace Willage.Gen.Testy;

/// <summary>Tabulka barev vrstev, doplnění vody, culled + greedy síť (bez Godotu).</summary>
public static class TestyKonceptIsoBarvy
{
    public static void Spust(string? dataSlozka = null)
    {
        T.Sekce("koncept iso-barvy-vrstev: tabulka a síť");

        T.Je(BarvyVrstev.Vsechny.Count == 78, $"tabulka má 78 záznamů ({BarvyVrstev.Vsechny.Count})");
        T.Je(BarvyVrstev.Ma(0) && BarvyVrstev.Barva(0).A == 0, "vzduch je v tabulce a je průhledný");
        T.Je(BarvyVrstev.Ma(BarvyVrstev.Voda) && BarvyVrstev.Barva(BarvyVrstev.Voda).A == 255, "voda 250 je neprůhledná");
        T.Je(BarvyVrstev.BarvyJsouJedinecne(), "neprůhledné barvy tabulky jsou navzájem jedinečné");
        T.Je(BarvyVrstev.Vsechny.Select(z => z.Id).SequenceEqual(BarvyVrstev.Vsechny.Select(z => z.Id).OrderBy(x => x)),
            "záznamy jsou seřazené podle id");
        T.Je(!BarvyVrstev.Ma(999) && BarvyVrstev.Barva(999) == BarvyVrstev.Fallback(999),
            "neznámé id má jen fallback, není v tabulce");

        // katalog CSV — všechna id musí být v tabulce
        string? csv = null;
        if (dataSlozka is not null)
            csv = Path.Combine(dataSlozka, "materialy_v1.csv");
        else
        {
            try { csv = DataSveta.Najdi(AppContext.BaseDirectory).MaterialyV1; }
            catch (DirectoryNotFoundException) { /* bez dat jen přeskočíme CSV kontrolu níže */ }
        }
        if (csv is null || !File.Exists(csv))
        {
            try { csv = DataSveta.Najdi(Directory.GetCurrentDirectory()).MaterialyV1; }
            catch (DirectoryNotFoundException) { csv = null; }
        }
        T.Je(csv is not null && File.Exists(csv), $"nalezen materialy_v1.csv ({csv})");
        if (csv is not null && File.Exists(csv))
        {
            var idCsv = new List<int>();
            using var rd = new StreamReader(csv);
            rd.ReadLine();
            string? radek;
            while ((radek = rd.ReadLine()) is not null)
            {
                if (radek.Length == 0) continue;
                int carka = radek.IndexOf(',');
                if (carka > 0 && int.TryParse(radek[..carka], NumberStyles.Integer, CultureInfo.InvariantCulture, out int id))
                    idCsv.Add(id);
            }
            var chybi = BarvyVrstev.ChybejiciVCsv(idCsv);
            T.Je(chybi.Count == 0, chybi.Count == 0 ? $"CSV {idCsv.Count} id je v tabulce" : $"v tabulce chybí {string.Join(",", chybi)}");
            T.Je(idCsv.Contains(0) && idCsv.Contains(2) && idCsv.Contains(4) && idCsv.Contains(5)
                 && idCsv.Contains(49) && idCsv.Contains(52) && idCsv.Contains(250),
                "CSV obsahuje půdu, jíl, vápenec, dolomit, pískovec a vodu");
        }

        // voda: skála zůstává, vzduch pod hladinou → 250, nad hladinou 0
        var sl = new byte[IsoSvetMrizka.VyskaBunek];
        sl[0] = 52; // pískovec u dna
        sl[200] = 0; // 200·0,25+0,125 = 50,125 m < 60
        sl[250] = 0; // 62,625 m > 60
        var vod = IsoSvetMrizka.DoplnVodu(sl, 60);
        T.Je(vod[0] == 52 && vod[200] == 250 && vod[250] == 0, "DoplnVodu: skála / voda / vzduch nad hladinou");
        T.Je(sl[200] == 0, "DoplnVodu nemění vstupní pole");

        // jedna buňka: jen +X/+Y/+Z
        var jedna = IsoSvetMrizka.Synteticka(2, 1, 2, 0.5f, (x, y, z) => x == 0 && z == 0 && y == 0 ? (byte)52 : (byte)0);
        var sit = IsoSvetSit.Sestav(jedna);
        T.Je(sit.Sten == 3, $"jedna buňka má 3 stěny (+X+Y+Z), je {sit.Sten}");
        T.Je(sit.Vrcholy.All(v => v.Nx >= -1e-5f && v.Ny >= -1e-5f && v.Nz >= -1e-5f)
             && sit.Vrcholy.Any(v => v.Ny > 0.5f) && sit.Vrcholy.Any(v => v.Nx > 0.5f) && sit.Vrcholy.Any(v => v.Nz > 0.5f),
            "normály jsou jen +X/+Y/+Z a všechny tři jsou zastoupené");
        T.Je(sit.Materialy.SequenceEqual(new[] { 52 }), "v síti je jen pískovec 52");
        var vrch = sit.Vrcholy.First(v => v.Ny > 0.5f);
        var bokX = sit.Vrcholy.First(v => v.Nx > 0.5f);
        var bokZ = sit.Vrcholy.First(v => v.Nz > 0.5f);
        T.Je(vrch.R > bokZ.R && bokZ.R > bokX.R, $"stín: vrch ({vrch.R:F2}) > +Z ({bokZ.R:F2}) > +X ({bokX.R:F2})");

        // greedy: 2×1 stejný materiál na vrchu = 1 stěna +Y (ne 2)
        var pas = IsoSvetMrizka.Synteticka(2, 1, 1, 1f, (_, _, _) => 5);
        var g = IsoSvetSit.Sestav(pas, greedy: true);
        var n = IsoSvetSit.Sestav(pas, greedy: false);
        T.Je(g.Sten < n.Sten, $"greedy {g.Sten} stěn < bez sloučení {n.Sten}");
        int vrchyG = g.Vrcholy.Count(v => v.Ny > 0.5f) / 4;
        T.Je(vrchyG == 1, $"greedy slučuje vrch 2×1 do jedné stěny (je {vrchyG})");

        // vzduch se nekreslí
        var prazdna = IsoSvetMrizka.Synteticka(2, 2, 2, 1f, (_, _, _) => 0);
        T.Je(IsoSvetSit.Sestav(prazdna).Sten == 0, "prázdná mřížka nemá stěny");

        // řez: buňka na +X okraji má +X stěnu, i kdyby „za“ blokem nic nebylo
        var rez = IsoSvetMrizka.Synteticka(1, 4, 1, 1f, (_, y, _) => y < 4 ? (byte)5 : (byte)0);
        var sitRez = IsoSvetSit.Sestav(rez);
        T.Je(sitRez.Vrcholy.Any(v => v.Nx > 0.5f && v.Y >= 0.99f) && sitRez.Vrcholy.Any(v => v.Nx > 0.5f && v.Y <= 0.01f),
            "řez +X jde od podstavy (Y=0) k temeni (Y=1 m = 4×0,25 m)");

        // skutečný startovní blok (hrubý vzorek): všechna id jsou v tabulce
        try
        {
            var data = DataSveta.Najdi(dataSlozka ?? Directory.GetCurrentDirectory());
            var p = new ParametrySveta();
            var geo = new GeologieCs(p, data);
            float x0 = (float)(p.StartBlok[0] * p.BlokM), z0 = (float)(p.StartBlok[1] * p.BlokM);
            var mriz = IsoSvetVzorek.VzorkujParalelne(16, 16, 8f, x0, z0, geo.HladinaMore, () =>
            {
                var g2 = geo.Klon();
                return (x, y) => g2.Sloupec(x, y);
            });
            var id = mriz.Materialy();
            var mimo = id.Where(i => !BarvyVrstev.Ma(i)).ToArray();
            T.Je(mimo.Length == 0, mimo.Length == 0
                ? $"start blok 16×16 @ 8 m: {id.Length} materiálů, všechny v tabulce ({string.Join(",", id)})"
                : $"v tabulce chybí id z generátoru: {string.Join(",", mimo)}");
            var sitBlok = IsoSvetSit.Sestav(mriz);
            T.Je(sitBlok.Sten > 0 && sitBlok.Materialy.All(BarvyVrstev.Ma),
                $"síť start bloku: {sitBlok.Sten} stěn, {sitBlok.Materialy.Length} materiálů");
            T.Je(sitBlok.Vrcholy.All(v => v.Nx >= -1e-5f && v.Ny >= -1e-5f && v.Nz >= -1e-5f),
                "síť start bloku má jen +X/+Y/+Z");
        }
        catch (DirectoryNotFoundException ex)
        {
            T.Je(false, "data generátoru nenalezena: " + ex.Message);
        }
    }
}
