using System.Diagnostics;
using Willage.Gen.Api;
using Willage.Gen.Api.Dto;
using Willage.Sim.Gen;
using Willage.Sim.Prostor;

namespace Willage.Sim.Gen.Testy;

/// <summary>Testy <see cref="TerenZGeneratoru"/> s falešnou fasádou a s opravdovým generátorem.</summary>
public static class TestyAdapter
{
    public static void Spust()
    {
        FalesnaFasada();
        OpravdovyGenerator();
    }

    const double MaxSouradnice = TerenZGeneratoru.MaxSouradniceM;

    static void FalesnaFasada()
    {
        T.Sekce("adaptér, falešná fasáda: převod Q16 a mapování z → Y");
        const double xM = 1984.375, zM = 1990.625;
        const long ocekX = 130_048_000, ocekY = 130_457_600;
        var q = SouradniceQ16.ZMetru(xM, zM);
        T.Je(q.X == ocekX && q.Y == ocekY, $"ZMetru({xM}, {zM}) → ({q.X}, {q.Y})");
        T.Blizko(q.X / (double)SouradniceQ16.JednotekNaMetr, xM, 1e-9, "X zpět v m");
        T.Blizko(q.Y / (double)SouradniceQ16.JednotekNaMetr, zM, 1e-9, "z simulace = Y fasády v m");

        var fasada = new FalesnaDotazySveta(new BodPovrchu(15.5, 9, true));
        var teren = new TerenZGeneratoru(fasada);
        var b = teren.Bod(xM, zM);
        T.Je(fasada.Posledni is { } p && p.X == ocekX && p.Y == ocekY, "fasáda dostala z simulace jako Y");
        T.Je(b.VyskaM == 15.5 && b.Material == 9 && b.JeMore, "přenesena výška, materiál, moře");

        T.Vyhodi<ArgumentNullException>(() => new TerenZGeneratoru(null!), "null fasáda");
        fasada.Reset();
        T.Vyhodi<ArgumentOutOfRangeException>(() => teren.Bod(double.NaN, 0), "NaN bez volání fasády");
        T.Je(fasada.PocetBod == 0, "po NaN fasáda nevolána");
        T.Vyhodi<ArgumentOutOfRangeException>(() => teren.Bod(0, double.NegativeInfinity), "∞ bez fasády");
        T.Je(fasada.PocetBod == 0, "po ∞ fasáda nevolána");

        T.Vyhodi<ArgumentOutOfRangeException>(() => teren.Bod(1e13, 0), "souřadnice mimo rozsah Q16 bez fasády");
        T.Vyhodi<ArgumentOutOfRangeException>(() => teren.Bod(0, -2e12), "záporná souřadnice mimo rozsah bez fasády");
        T.Je(fasada.PocetBod == 0, "po souřadnicích mimo rozsah fasáda nevolána");
        T.Vyhodi<ArgumentOutOfRangeException>(() => teren.Bod(double.NaN, 0), "NaN výjimka nese název parametru");
        try { teren.Bod(1, double.NaN); } catch (ArgumentOutOfRangeException e) { T.Je(e.ParamName == "z", "výjimka pojmenuje parametr z"); }
        T.Je(teren.Bod(MaxSouradnice, -MaxSouradnice).Material == 9, "souřadnice na hranici rozsahu projde");
        fasada.Reset();

        T.Sekce("výkon: adaptér s falešnou fasádou (ns na dotaz)");
        fasada.Reset();
        var sw = Stopwatch.StartNew();
        const int n = 200_000;
        for (int i = 0; i < n; i++) _ = teren.Bod(i * 0.01, i * 0.02);
        Console.WriteLine($"    falešná fasáda: {sw.Elapsed.TotalNanoseconds / n:0} ns/dotaz ({fasada.PocetBod} volání Bod)");
        T.Je(fasada.PocetBod == n, "počet volání fasády");
    }

    static void OpravdovyGenerator()
    {
        T.Sekce("adaptér, opravdový generátor (přeskočí, pokud chybí data)");
        GeneratorSveta gen;
        try { gen = GeneratorSveta.Otevri(AppContext.BaseDirectory); }
        catch (DirectoryNotFoundException ex)
        {
            Console.WriteLine("    PŘESKOČENO: " + ex.Message);
            return;
        }

        gen.Sluzba.Generuj();
        var geo = gen.Stav.Hotovo().Svet.Geologie;
        var teren = new TerenZGeneratoru(gen.Dotazy);

        var rng = new Random(42);
        int more = 0; double vMin = double.MaxValue, vMax = double.MinValue;
        for (int i = 0; i < 100; i++)
        {
            double x = rng.NextDouble() * 256 + 1792;
            double z = rng.NextDouble() * 256 + 1792;
            var q = SouradniceQ16.ZMetru(x, z);
            var primy = gen.Dotazy.Bod(q);
            var zTerenu = teren.Bod(x, z);
            if (zTerenu.JeMore) more++;
            vMin = Math.Min(vMin, zTerenu.VyskaM); vMax = Math.Max(vMax, zTerenu.VyskaM);
            T.Blizko(zTerenu.VyskaM, primy.PovrchM, 1e-9, $"Bod[{i}] výška = Dotazy.Bod");
            T.Je(zTerenu.Material == primy.MaterialPovrchu && zTerenu.JeMore == primy.More, $"Bod[{i}] materiál a moře");
            T.Blizko(primy.PovrchM, geo.Povrch(q.XM, q.YM), 1e-9, $"Bod[{i}] Dotazy.PovrchM = Geologie.Povrch");

            long ix = rng.NextInt64(7168, 8192);
            long iy = rng.NextInt64(7168, 8192);
            var stred = SouradniceQ16.StredBunky(ix, iy);
            double xs = stred.XM, zs = stred.YM;
            var bStred = teren.Bod(xs, zs);
            var dtoStred = gen.Dotazy.Bod(stred);
            T.Blizko(bStred.VyskaM, dtoStred.PovrchM, 1e-9, $"střed buňky[{i}] = Dotazy.Bod");
            T.Blizko(bStred.VyskaM, geo.Povrch(xs, zs), 1e-9, $"střed buňky[{i}] výška = Geologie.Povrch");
        }

        Console.WriteLine($"    vzorek 100 bodů: výška {vMin:0.0}–{vMax:0.0} m, moře v {more} bodech");
        // Vzorek výše je souš; moře se hledá na hrubé mapě planety (uzly po KrokM), aby se ověřilo i mapování příznaku moře.
        var mapa = gen.Dotazy.Mapa(VrstvaMapyDto.Vyska);
        double? mx = null, mz = null;
        for (int j = 0; j < mapa.Ny && mx is null; j += 2)
            for (int i = 0; i < mapa.Nx; i += 2)
                if (gen.Dotazy.Bod(SouradniceQ16.ZMetru(i * mapa.KrokM, j * mapa.KrokM)).More) { mx = i * mapa.KrokM; mz = j * mapa.KrokM; break; }
        if (mx is double xm && mz is double zm)
        {
            var primyMore = gen.Dotazy.Bod(SouradniceQ16.ZMetru(xm, zm));
            var bMore = teren.Bod(xm, zm);
            T.Je(bMore.JeMore && primyMore.More, $"moře nalezeno v ({xm}, {zm}): adaptér hlásí moře");
            T.Je(!((ITerenniPovrch)teren).JePruchodne(xm, zm), "moře je neprůchodné");
            T.Blizko(bMore.VyskaM, primyMore.PovrchM, 1e-9, "výška v moři = Dotazy.Bod");
        }
        else Console.WriteLine("    POZOR: na mapě planety nebylo nalezeno žádné moře, mapování příznaku moře se neověřilo");

        double x0 = 1900.125, z0 = 1920.375;
        var a = teren.Bod(x0, z0);
        var b = teren.Bod(x0, z0);
        T.Je(a == b, "opakované dotazy stejný výsledek");

        T.Sekce("výkon: adaptér s opravdovým generátorem (µs na dotaz)");
        var sw = Stopwatch.StartNew();
        const int op = 5000;
        for (int i = 0; i < op; i++)
        {
            double x = 1800 + i * 0.08;
            double z = 1900 + i * 0.06;
            _ = teren.Bod(x, z);
        }
        Console.WriteLine($"    opravdový generátor: {sw.Elapsed.TotalMicroseconds / op:0.0} µs/dotaz");
    }

    sealed class FalesnaDotazySveta : IDotazySveta
    {
        readonly BodPovrchu _odpoved;
        public SouradniceQ16? Posledni { get; private set; }
        public int PocetBod { get; private set; }

        public FalesnaDotazySveta(BodPovrchu odpoved) => _odpoved = odpoved;

        public void Reset() { Posledni = null; PocetBod = 0; }

        public BodDto Bod(SouradniceQ16 p)
        {
            Posledni = p;
            PocetBod++;
            return new BodDto(p, _odpoved.VyskaM, _odpoved.Material, _odpoved.JeMore, null, null, null);
        }

        public SloupecDto Sloupec(SouradniceQ16 p) => throw new NotSupportedException();
        public RezDto Rez(SouradniceQ16 od, SouradniceQ16 @do, double krokM) => throw new NotSupportedException();
        public MapaDto Mapa(VrstvaMapyDto vrstva) => throw new NotSupportedException();
    }
}
