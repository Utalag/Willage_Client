namespace Willage.Organism.Testy;

public static class TestyFasada
{
    static string Poradi(OrganismFacade f) => string.Join(",", f.Modules.Select(m => m.Id));

    public static void Spust()
    {
        T.Sekce("OrganismFacade.Compose: platné sady");
        {
            var f = OrganismFacade.Compose(Array.Empty<IOrganismModule>());
            T.Je(f.Modules.Count == 0, "prázdná sada je platná (slizu stačí málo)");
        }
        {
            // pořadí výpočtu z povinných závislostí, nezávisle na pořadí předání
            var f = OrganismFacade.Compose(new IOrganismModule[]
            {
                new TestModul("rozhodovani", povinne: new[] { "potreby" }, volitelne: new[] { "vnimani" }),
                new TestModul("potreby", povinne: new[] { "identita" }),
                new TestModul("identita"),
            });
            T.Je(Poradi(f) == "identita,potreby,rozhodovani", "závislosti dřív: " + Poradi(f));
        }
        {
            // stabilní pořadí: nezávislé moduly drží pořadí předání
            var f = OrganismFacade.Compose(new IOrganismModule[] { new TestModul("c"), new TestModul("a"), new TestModul("b") });
            T.Je(Poradi(f) == "c,a,b", "bez závislostí zůstane pořadí předání: " + Poradi(f));
        }
        {
            // volitelná závislost chybí → v pořádku
            var f = OrganismFacade.Compose(new IOrganismModule[]
            {
                new TestModul("identita"),
                new TestModul("rozhodovani", povinne: new[] { "identita" }, volitelne: new[] { "vnimani", "psychika" }),
            });
            T.Je(f.Has("rozhodovani") && !f.Has("vnimani"), "chybějící volitelný modul nevadí");
        }
        {
            // volitelná závislost přítomná ovlivní pořadí (volitelný modul se spočítá dřív)
            var f = OrganismFacade.Compose(new IOrganismModule[]
            {
                new TestModul("rozhodovani", volitelne: new[] { "vnimani" }),
                new TestModul("vnimani"),
            });
            T.Je(Poradi(f) == "vnimani,rozhodovani", "přítomná volitelná závislost řadí: " + Poradi(f));
        }
        {
            // diamant: žádný cyklus
            var f = OrganismFacade.Compose(new IOrganismModule[]
            {
                new TestModul("d", povinne: new[] { "b", "c" }), new TestModul("b", povinne: new[] { "a" }),
                new TestModul("c", povinne: new[] { "a" }), new TestModul("a"),
            });
            T.Je(Poradi(f) == "a,b,c,d", "diamant: " + Poradi(f));
        }

        T.Sekce("OrganismFacade.Compose: chyby hned při sestavení");
        {
            var e = T.Pada(() => OrganismFacade.Compose(new IOrganismModule[] { new TestModul("potreby", povinne: new[] { "identita" }) }),
                ComposeError.MissingRequiredDependency, "chybí povinný");
            T.Je(e?.ModuleId == "potreby" && e.Related.SequenceEqual(new[] { "identita" }) && e.Message.Contains("identita"), "chybějící závislost jmenuje oba moduly");
        }
        {
            var e = T.Pada(() => OrganismFacade.Compose(new IOrganismModule[] { new TestModul("identita"), new TestModul("identita") }),
                ComposeError.DuplicateModuleId, "duplicitní Id");
            T.Je(e?.ModuleId == "identita", "duplicitní Id jmenuje modul");
        }
        {
            var e = T.Pada(() => OrganismFacade.Compose(new IOrganismModule[]
            {
                new TestModul("potreby", vlastni: new[] { "hlad", "unava_body" }),
                new TestModul("psychika", vlastni: new[] { "strach", "unava_body" }),
            }), ComposeError.DuplicateOwnedValue, "dva vlastníci hodnoty");
            T.Je(e != null && e.Message.Contains("unava_body") && e.Message.Contains("potreby") && e.Message.Contains("psychika"), "hlášení jmenuje hodnotu i oba moduly");
        }
        T.Pada(() => OrganismFacade.Compose(new IOrganismModule[] { new TestModul("a", vlastni: new[] { "x", "x" }) }),
            ComposeError.DuplicateOwnedValue, "tatáž hodnota dvakrát v jednom modulu");
        {
            var e = T.Pada(() => OrganismFacade.Compose(new IOrganismModule[]
            {
                new TestModul("a", povinne: new[] { "b" }), new TestModul("b", povinne: new[] { "c" }), new TestModul("c", povinne: new[] { "a" }),
            }), ComposeError.DependencyCycle, "cyklus a→b→c→a");
            T.Je(e != null && e.Related.Count == 4 && e.Related[0] == e.Related[^1] && new[] { "a", "b", "c" }.All(e.Related.Contains), "cyklus uvádí cestu: " + e?.Message);
        }
        T.Pada(() => OrganismFacade.Compose(new IOrganismModule[] { new TestModul("a", povinne: new[] { "a" }) }), ComposeError.DependencyCycle, "modul závisí sám na sobě");
        {
            // cyklus někde vzadu, před ním platné moduly; vlastní vstup do cyklu zvenku
            var e = T.Pada(() => OrganismFacade.Compose(new IOrganismModule[]
            {
                new TestModul("zaklad"), new TestModul("vstup", povinne: new[] { "x" }),
                new TestModul("x", povinne: new[] { "y", "zaklad" }), new TestModul("y", povinne: new[] { "x" }),
            }), ComposeError.DependencyCycle, "cyklus za platným modulem");
            T.Je(e != null && !e.Related.Contains("zaklad") && !e.Related.Contains("vstup"), "cyklus neobsahuje moduly mimo něj: " + e?.Message);
        }
        T.Pada(() => OrganismFacade.Compose(new IOrganismModule[]
        {
            new TestModul("a", volitelne: new[] { "b" }), new TestModul("b", povinne: new[] { "a" }),
        }), ComposeError.DependencyCycle, "cyklus přes přítomnou volitelnou závislost");

        T.Pada(() => OrganismFacade.Compose(new IOrganismModule[] { new TestModul("") }), ComposeError.InvalidModule, "prázdné Id");
        T.Pada(() => OrganismFacade.Compose(new IOrganismModule[] { new TestModul("Identita") }), ComposeError.InvalidModule, "velké písmeno v Id");
        T.Pada(() => OrganismFacade.Compose(new IOrganismModule[] { new TestModul("1abc") }), ComposeError.InvalidModule, "Id začíná číslicí");
        T.Pada(() => OrganismFacade.Compose(new IOrganismModule?[] { null }!), ComposeError.InvalidModule, "null modul");
        T.Pada(() => OrganismFacade.Compose(new IOrganismModule[] { new TestModul("a", povinne: new[] { "" }) }), ComposeError.InvalidModule, "prázdná závislost");
        try { OrganismFacade.Compose(null!); T.Je(false, "null sada nespadla"); } catch (ArgumentNullException) { T.Je(true, "null sada"); }

        T.Sekce("OrganismFacade: přístup přes rozhraní modulu, vlastník hodnoty, jednoznačnost");
        {
            var f = OrganismFacade.Compose(new IOrganismModule[] { new PotrebyTest(), new TestModul("identita"), new VnimaniTest() });
            T.Je(Poradi(f) == "identita,potreby,vnimani", "pořadí s typovanými moduly: " + Poradi(f));
            T.Je(f.Find<IPotrebyTest>() is PotrebyTest && f.Get<IVnimaniTest>() is VnimaniTest, "modul podle veřejného rozhraní");
            T.Je(f.Find<IDisposable>() == null, "chybějící rozhraní → Find vrátí null");
            T.Je(Vyhodi(() => f.Get<IDisposable>()), "Get chybějícího rozhraní vyhodí");
            T.Je(f.Modules.OwnerOf("hlad") == "potreby" && f.Modules.OwnerOf("unava_body") == "potreby" && f.Modules.OwnerOf("strach") == null, "OwnerOf");
            T.Je(f.Modules.Get("potreby") is PotrebyTest && f.Modules.TryGet("vnimani", out var vn) && vn is VnimaniTest && !f.Modules.TryGet("boj", out _), "Get / TryGet podle Id");
            T.Je(Vyhodi(() => f.Modules.Get("boj")), "Get neznámého Id vyhodí");
            T.Je(f.Modules.Select(m => m.Cadence).Count(c => !c.IsPeriodic) == 1, "kadence modulu je dostupná");
        }
        {
            // víc modulů se stejným rozhraním = nejednoznačné
            var f = OrganismFacade.Compose(new IOrganismModule[] { new TestModul("identita"), new PotrebyTest(), new Dvojnik() });
            T.Je(Vyhodi(() => f.Find<IPotrebyTest>()), "dva moduly s jedním rozhraním: výjimka");
        }
        {
            // sada je ověřená a po sestavení nezávislá na změně vstupního seznamu
            var vstup = new List<IOrganismModule> { new TestModul("identita") };
            var f = OrganismFacade.Compose(vstup);
            vstup.Add(new TestModul("boj"));
            T.Je(f.Modules.Count == 1 && !f.Has("boj"), "změna vstupního seznamu sadu nemění");
        }
    }

    sealed class Dvojnik : TestModul, IPotrebyTest { public Dvojnik() : base("potreby2") { } }

    static bool Vyhodi(Action a) { try { a(); return false; } catch (InvalidOperationException) { return true; } catch (KeyNotFoundException) { return true; } }
}
