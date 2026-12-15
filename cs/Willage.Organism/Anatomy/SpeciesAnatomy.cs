namespace Willage.Organism.Anatomy;

/// <summary>
/// Anatomie druhu (definice, sdílená a neměnná): herní rozměry, volitelné rozsahy a hmotnost.
/// <see cref="SizeClass"/> je jen dopočtená vlastnost.
/// </summary>
public sealed class SpeciesAnatomy
{
    /// <summary>Typická herní výška druhu (m).</summary>
    public double HeightM { get; }
    /// <summary>Typická herní délka druhu (m); u humanoidů hloubka těla.</summary>
    public double LengthM { get; }
    /// <summary>Volitelný minimální herní výška druhu (m).</summary>
    public double? HeightMMin { get; }
    /// <summary>Volitelný maximální herní výška druhu (m).</summary>
    public double? HeightMMax { get; }
    /// <summary>Volitelný minimální reálná hmotnost druhu (kg).</summary>
    public double? MassKgMin { get; }
    /// <summary>Volitelný maximální reálná hmotnost druhu (kg).</summary>
    public double? MassKgMax { get; }

    /// <summary>Volitelný strukturální profil částí těla (F2.7), výchozí null.</summary>
    public SpeciesAnatomyProfile? Profile { get; }

    /// <summary>Dopočtená třída velikosti z herních rozměrů druhu.</summary>
    public SizeClass SizeClass => SizeClassRules.FromGameDimensions(HeightM, LengthM);

    /// <summary>Vytvoří a ověří anatomii druhu.</summary>
    public SpeciesAnatomy(double heightM, double lengthM, double? massKgMin = null, double? massKgMax = null, double? heightMMin = null, double? heightMMax = null, SpeciesAnatomyProfile? profile = null)
    {
        ValidatePositive(heightM, nameof(heightM), "Herní výška");
        ValidatePositive(lengthM, nameof(lengthM), "Herní délka");
        ValidateOptionalRange(heightMMin, heightMMax, nameof(heightMMin), nameof(heightMMax), "výšky");
        ValidateOptionalRange(massKgMin, massKgMax, nameof(massKgMin), nameof(massKgMax), "hmotnosti");

        HeightM = heightM;
        LengthM = lengthM;
        HeightMMin = heightMMin;
        HeightMMax = heightMMax;
        MassKgMin = massKgMin;
        MassKgMax = massKgMax;
        Profile = profile;
    }

    internal static void ValidateIndividualDimensions(double heightM, double lengthM, double massKg, SpeciesAnatomy species)
    {
        ValidatePositive(heightM, nameof(heightM), "Herní výška");
        ValidatePositive(lengthM, nameof(lengthM), "Herní délka");
        ValidatePositive(massKg, nameof(massKg), "Hmotnost");
        if (species.HeightMMin is { } hMin && heightM < hMin)
            throw new ArgumentOutOfRangeException(nameof(heightM), heightM, $"Herní výška musí být alespoň {hMin} m (rozsah druhu).");
        if (species.HeightMMax is { } hMax && heightM > hMax)
            throw new ArgumentOutOfRangeException(nameof(heightM), heightM, $"Herní výška nesmí přesáhnout {hMax} m (rozsah druhu).");
        if (species.MassKgMin is { } mMin && massKg < mMin)
            throw new ArgumentOutOfRangeException(nameof(massKg), massKg, $"Hmotnost musí být alespoň {mMin} kg (rozsah druhu).");
        if (species.MassKgMax is { } mMax && massKg > mMax)
            throw new ArgumentOutOfRangeException(nameof(massKg), massKg, $"Hmotnost nesmí přesáhnout {mMax} kg (rozsah druhu).");
    }

    static void ValidatePositive(double value, string paramName, string label)
    {
        if (!double.IsFinite(value) || value <= 0)
            throw new ArgumentOutOfRangeException(paramName, value, $"{label} musí být konečné číslo větší než 0.");
    }

    static void ValidateOptionalRange(double? min, double? max, string minName, string maxName, string label)
    {
        if (min is { } lo && (!double.IsFinite(lo) || lo <= 0))
            throw new ArgumentOutOfRangeException(minName, min, $"Dolní mez {label} musí být konečné číslo větší než 0.");
        if (max is { } hi && (!double.IsFinite(hi) || hi <= 0))
            throw new ArgumentOutOfRangeException(maxName, max, $"Horní mez {label} musí být konečné číslo větší než 0.");
        if (min is { } a && max is { } b && a > b)
            throw new ArgumentException($"Dolní mez {label} nesmí být větší než horní.", minName);
    }
}