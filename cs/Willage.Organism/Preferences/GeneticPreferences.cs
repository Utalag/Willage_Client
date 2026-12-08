namespace Willage.Organism.Preferences;

/// <summary>
/// Genetika preferencí (<c>preference.genetika</c>, docs M07: <c>GeneticPreferences</c>). Zatím prázdný slot —
/// vzorec dědičnosti je odložen; položky se dají přidat jako data, ale kód je sám nevytváří.
/// </summary>
public sealed class GeneticPreferences
{
    /// <summary>Individuální korekce vůči druhu (prázdný slot).</summary>
    public IReadOnlyList<PreferenceEntry> Entries { get; }

    /// <summary>Vytvoří genetiku preferencí; výchozí je prázdná.</summary>
    /// <param name="entries">Položky vrstvy <see cref="PreferenceSource.Genetic"/>.</param>
    public GeneticPreferences(IEnumerable<PreferenceEntry>? entries = null)
    {
        var list = entries?.ToList() ?? new List<PreferenceEntry>();
        foreach (var entry in list)
        {
            ArgumentNullException.ThrowIfNull(entry);
            if (entry.Source != PreferenceSource.Genetic)
                throw new ArgumentException($"Genetika smí obsahovat jen položky vrstvy Genetic („{entry.PreferenceId}“ je {entry.Source}).", nameof(entries));
        }
        Entries = list.AsReadOnly();
    }

    /// <summary>Prázdný slot genetiky.</summary>
    public static GeneticPreferences Empty { get; } = new();
}
