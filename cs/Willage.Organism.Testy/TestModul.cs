namespace Willage.Organism.Testy;

/// <summary>Zkušební modul s volně zadanými deklaracemi.</summary>
public class TestModul : IOrganismModule
{
    public string Id { get; }
    public IReadOnlyCollection<string> RequiredDependencies { get; }
    public IReadOnlyCollection<string> OptionalDependencies { get; }
    public IReadOnlyCollection<string> OwnedValues { get; }
    public ModuleCadence Cadence { get; }

    public TestModul(string id, string[]? povinne = null, string[]? volitelne = null, string[]? vlastni = null, ModuleCadence? kadence = null)
    {
        Id = id;
        RequiredDependencies = povinne ?? Array.Empty<string>();
        OptionalDependencies = volitelne ?? Array.Empty<string>();
        OwnedValues = vlastni ?? Array.Empty<string>();
        Cadence = kadence ?? ModuleCadence.EverySeconds(1);
    }
}

/// <summary>Veřejná rozhraní zkušebních modulů (jako budoucí IPotreby / IVyziva).</summary>
public interface IPotrebyTest { }
public interface IVnimaniTest { }
public sealed class PotrebyTest : TestModul, IPotrebyTest
{
    public PotrebyTest() : base("potreby", povinne: new[] { "identita" }, vlastni: new[] { "hlad", "zizen", "unava_body" }) { }
}
public sealed class VnimaniTest : TestModul, IVnimaniTest
{
    public VnimaniTest() : base("vnimani", povinne: new[] { "identita" }, kadence: ModuleCadence.OnEvent) { }
}
