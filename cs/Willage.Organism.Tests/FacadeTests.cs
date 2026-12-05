namespace Willage.Organism.Tests;

public static class FacadeTests
{
    static string Order(OrganismFacade facade) => string.Join(",", facade.Modules.Select(m => m.Id));

    public static void Run()
    {
        T.Section("OrganismFacade.Compose: platné sady");
        {
            var facade = OrganismFacade.Compose(Array.Empty<IOrganismModule>());
            T.Is(facade.Modules.Count == 0, "prázdná sada je platná (slizu stačí málo)");
        }
        {
            // pořadí výpočtu z povinných závislostí, nezávisle na pořadí předání
            var facade = OrganismFacade.Compose(new IOrganismModule[]
            {
                new TestModule("rozhodovani", required: new[] { "potreby" }, optional: new[] { "vnimani" }),
                new TestModule("potreby", required: new[] { "identita" }),
                new TestModule("identita"),
            });
            T.Is(Order(facade) == "identita,potreby,rozhodovani", "závislosti dřív: " + Order(facade));
        }
        {
            // stabilní pořadí: nezávislé moduly drží pořadí předání
            var facade = OrganismFacade.Compose(new IOrganismModule[] { new TestModule("c"), new TestModule("a"), new TestModule("b") });
            T.Is(Order(facade) == "c,a,b", "bez závislostí zůstane pořadí předání: " + Order(facade));
        }
        {
            // volitelná závislost chybí → v pořádku
            var facade = OrganismFacade.Compose(new IOrganismModule[]
            {
                new TestModule("identita"),
                new TestModule("rozhodovani", required: new[] { "identita" }, optional: new[] { "vnimani", "psychika" }),
            });
            T.Is(facade.Has("rozhodovani") && !facade.Has("vnimani"), "chybějící volitelný modul nevadí");
        }
        {
            // volitelná závislost přítomná ovlivní pořadí (volitelný modul se spočítá dřív)
            var facade = OrganismFacade.Compose(new IOrganismModule[]
            {
                new TestModule("rozhodovani", optional: new[] { "vnimani" }),
                new TestModule("vnimani"),
            });
            T.Is(Order(facade) == "vnimani,rozhodovani", "přítomná volitelná závislost řadí: " + Order(facade));
        }
        {
            // diamant: žádný cyklus
            var facade = OrganismFacade.Compose(new IOrganismModule[]
            {
                new TestModule("d", required: new[] { "b", "c" }), new TestModule("b", required: new[] { "a" }),
                new TestModule("c", required: new[] { "a" }), new TestModule("a"),
            });
            T.Is(Order(facade) == "a,b,c,d", "diamant: " + Order(facade));
        }

        T.Section("OrganismFacade.Compose: chyby hned při sestavení");
        {
            var e = T.Throws(() => OrganismFacade.Compose(new IOrganismModule[] { new TestModule("potreby", required: new[] { "identita" }) }),
                ComposeError.MissingRequiredDependency, "chybí povinný");
            T.Is(e?.ModuleId == "potreby" && e.Related.SequenceEqual(new[] { "identita" }) && e.Message.Contains("identita"), "chybějící závislost jmenuje oba moduly");
        }
        {
            var e = T.Throws(() => OrganismFacade.Compose(new IOrganismModule[] { new TestModule("identita"), new TestModule("identita") }),
                ComposeError.DuplicateModuleId, "duplicitní Id");
            T.Is(e?.ModuleId == "identita", "duplicitní Id jmenuje modul");
        }
        {
            var e = T.Throws(() => OrganismFacade.Compose(new IOrganismModule[]
            {
                new TestModule("potreby", owned: new[] { "hlad", "unava_body" }),
                new TestModule("psychika", owned: new[] { "strach", "unava_body" }),
            }), ComposeError.DuplicateOwnedValue, "dva vlastníci hodnoty");
            T.Is(e != null && e.Message.Contains("unava_body") && e.Message.Contains("potreby") && e.Message.Contains("psychika"), "hlášení jmenuje hodnotu i oba moduly");
        }
        T.Throws(() => OrganismFacade.Compose(new IOrganismModule[] { new TestModule("a", owned: new[] { "x", "x" }) }),
            ComposeError.DuplicateOwnedValue, "tatáž hodnota dvakrát v jednom modulu");
        {
            var e = T.Throws(() => OrganismFacade.Compose(new IOrganismModule[]
            {
                new TestModule("a", required: new[] { "b" }), new TestModule("b", required: new[] { "c" }), new TestModule("c", required: new[] { "a" }),
            }), ComposeError.DependencyCycle, "cyklus a→b→c→a");
            T.Is(e != null && e.Related.Count == 4 && e.Related[0] == e.Related[^1] && new[] { "a", "b", "c" }.All(e.Related.Contains), "cyklus uvádí cestu: " + e?.Message);
        }
        T.Throws(() => OrganismFacade.Compose(new IOrganismModule[] { new TestModule("a", required: new[] { "a" }) }), ComposeError.DependencyCycle, "modul závisí sám na sobě");
        {
            // cyklus někde vzadu, před ním platné moduly; vlastní vstup do cyklu zvenku
            var e = T.Throws(() => OrganismFacade.Compose(new IOrganismModule[]
            {
                new TestModule("zaklad"), new TestModule("vstup", required: new[] { "x" }),
                new TestModule("x", required: new[] { "y", "zaklad" }), new TestModule("y", required: new[] { "x" }),
            }), ComposeError.DependencyCycle, "cyklus za platným modulem");
            T.Is(e != null && !e.Related.Contains("zaklad") && !e.Related.Contains("vstup"), "cyklus neobsahuje moduly mimo něj: " + e?.Message);
        }
        T.Throws(() => OrganismFacade.Compose(new IOrganismModule[]
        {
            new TestModule("a", optional: new[] { "b" }), new TestModule("b", required: new[] { "a" }),
        }), ComposeError.DependencyCycle, "cyklus přes přítomnou volitelnou závislost");

        T.Throws(() => OrganismFacade.Compose(new IOrganismModule[] { new TestModule("") }), ComposeError.InvalidModule, "prázdné Id");
        T.Throws(() => OrganismFacade.Compose(new IOrganismModule[] { new TestModule("Identita") }), ComposeError.InvalidModule, "velké písmeno v Id");
        T.Throws(() => OrganismFacade.Compose(new IOrganismModule[] { new TestModule("1abc") }), ComposeError.InvalidModule, "Id začíná číslicí");
        T.Throws(() => OrganismFacade.Compose(new IOrganismModule?[] { null }!), ComposeError.InvalidModule, "null modul");
        T.Throws(() => OrganismFacade.Compose(new IOrganismModule[] { new TestModule("a", required: new[] { "" }) }), ComposeError.InvalidModule, "prázdná závislost");
        {
            var e = T.Throws(() => OrganismFacade.Compose(new IOrganismModule[] { new TestModule("potreby", required: new[] { "Identita" }) }),
                ComposeError.InvalidModule, "překlep Identita v povinné závislosti je neplatné Id, ne chybějící závislost");
            T.Is(e != null && e.Related.SequenceEqual(new[] { "Identita" }) && e.Message.Contains("Identita"), "hlášení jmenuje neplatné Id závislosti");
        }
        T.Throws(() => OrganismFacade.Compose(new IOrganismModule[] { new TestModule("a", optional: new[] { "Vnimani" }) }),
            ComposeError.InvalidModule, "překlep ve volitelné závislosti je neplatné Id");
        {
            var e = T.Throws(() => OrganismFacade.Compose(new IOrganismModule[] { new NoCadence() }),
                ComposeError.InvalidModule, "default kadence (None) je neplatná");
            T.Is(e?.ModuleId == "a" && e.Message.Contains("None"), "hlášení jmenuje None");
        }
        T.Throws(() => OrganismFacade.Compose(new IOrganismModule[] { new TestModule("a", cadence: new ModuleCadence(CadenceKind.Seconds, 0, 0)) }),
            ComposeError.InvalidModule, "periodická kadence s intervalem 0 je neplatná");
        T.Throws(() => OrganismFacade.Compose(new IOrganismModule[] { new TestModule("a", cadence: new ModuleCadence(CadenceKind.GameMinute, -1, 0)) }),
            ComposeError.InvalidModule, "periodická kadence se záporným intervalem je neplatná");
        {
            var e = T.Throws(() => OrganismFacade.Compose(new IOrganismModule[] { new TestModule("identita"), new NeedsTest(), new DuplicateNeeds() }),
                ComposeError.AmbiguousInterface, "dvě implementace téhož veřejného rozhraní");
            T.Is(e != null && e.Error == ComposeError.AmbiguousInterface && e.Message.Contains("INeedsTest") && e.Related.Contains("INeedsTest"),
                "AmbiguousInterface jmenuje rozhraní: " + e?.Message);
        }
        try { OrganismFacade.Compose(null!); T.Is(false, "null sada nespadla"); } catch (ArgumentNullException) { T.Is(true, "null sada"); }

        T.Section("OrganismFacade: přístup přes rozhraní modulu, vlastník hodnoty, zápis jen vlastníkem");
        {
            var facade = OrganismFacade.Compose(new IOrganismModule[] { new NeedsTest(), new TestModule("identita"), new PerceptionTest() });
            T.Is(Order(facade) == "identita,potreby,vnimani", "pořadí s typovanými moduly: " + Order(facade));
            T.Is(facade.Find<INeedsTest>() is NeedsTest && facade.Get<IPerceptionTest>() is PerceptionTest, "modul podle veřejného rozhraní");
            T.Is(facade.Find<IDisposable>() == null, "chybějící rozhraní → Find vrátí null");
            T.Is(ThrowsOp(() => facade.Get<IDisposable>()), "Get chybějícího rozhraní vyhodí");
            T.Is(facade.Modules.OwnerOf("hlad") == "potreby" && facade.Modules.OwnerOf("unava_body") == "potreby" && facade.Modules.OwnerOf("strach") == null, "OwnerOf");
            T.Is(facade.Modules.Get("potreby") is NeedsTest && facade.Modules.TryGet("vnimani", out var perception) && perception is PerceptionTest && !facade.Modules.TryGet("boj", out _), "Get / TryGet podle Id");
            T.Is(ThrowsOp(() => facade.Modules.Get("boj")), "Get neznámého Id vyhodí");
            T.Is(facade.Modules.Select(m => m.Cadence).Count(c => !c.IsPeriodic) == 1, "kadence modulu je dostupná");
            T.Is(facade.Modules.CanWrite("potreby", "hlad") && facade.Modules.CanWrite("potreby", "unava_body"), "vlastník smí zapisovat");
            T.Is(!facade.Modules.CanWrite("identita", "hlad") && !facade.Modules.CanWrite("potreby", "strach"), "cizí nebo neexistující hodnota se nezapisuje");
            T.Is(ThrowsOp(() => facade.Modules.EnsureCanWrite("identita", "hlad")), "cizí zápis (IEntityStore) je chyba");
            T.Is(ThrowsOp(() => facade.Modules.EnsureCanWrite("potreby", "strach")), "zápis hodnoty bez vlastníka je chyba");
            facade.Modules.EnsureCanWrite("potreby", "hlad");
            T.Is(true, "vlastník projde EnsureCanWrite");
        }
        {
            // sada je ověřená a po sestavení nezávislá na změně vstupního seznamu
            var input = new List<IOrganismModule> { new TestModule("identita") };
            var facade = OrganismFacade.Compose(input);
            input.Add(new TestModule("boj"));
            T.Is(facade.Modules.Count == 1 && !facade.Has("boj"), "změna vstupního seznamu sadu nemění");
        }
    }

    sealed class NoCadence : IOrganismModule
    {
        public string Id => "a";
        public IReadOnlyCollection<string> RequiredDependencies => Array.Empty<string>();
        public IReadOnlyCollection<string> OptionalDependencies => Array.Empty<string>();
        public IReadOnlyCollection<string> OwnedValues => Array.Empty<string>();
        public ModuleCadence Cadence => default;
    }

    sealed class DuplicateNeeds : TestModule, INeedsTest { public DuplicateNeeds() : base("potreby2") { } }

    static bool ThrowsOp(Action action) { try { action(); return false; } catch (InvalidOperationException) { return true; } catch (KeyNotFoundException) { return true; } }
}
