namespace Willage.Organism.Tests;

/// <summary>Zkušební modul s volně zadanými deklaracemi.</summary>
public class TestModule : IOrganismModule
{
    public string Id { get; }
    public IReadOnlyCollection<string> RequiredDependencies { get; }
    public IReadOnlyCollection<string> OptionalDependencies { get; }
    public IReadOnlyCollection<string> OwnedValues { get; }
    public ModuleCadence Cadence { get; }

    public TestModule(string id, string[]? required = null, string[]? optional = null, string[]? owned = null, ModuleCadence? cadence = null)
    {
        Id = id;
        RequiredDependencies = required ?? Array.Empty<string>();
        OptionalDependencies = optional ?? Array.Empty<string>();
        OwnedValues = owned ?? Array.Empty<string>();
        Cadence = cadence ?? ModuleCadence.EverySeconds(1);
    }
}

/// <summary>Veřejná rozhraní zkušebních modulů (jako budoucí IPotreby / IVyziva); odvozená od IOrganismModule.</summary>
public interface INeedsTest : IOrganismModule { }
public interface IPerceptionTest : IOrganismModule { }
public sealed class NeedsTest : TestModule, INeedsTest
{
    public NeedsTest() : base("potreby", required: new[] { "identita" }, owned: new[] { "hlad", "zizen", "unava_body" }) { }
}
public sealed class PerceptionTest : TestModule, IPerceptionTest
{
    public PerceptionTest() : base("vnimani", required: new[] { "identita" }, cadence: ModuleCadence.OnEvent) { }
}
