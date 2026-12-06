namespace Willage.Organism.Anatomy;

/// <summary>Herní třída velikosti těla (A0–E); dopočítává se z herních rozměrů, neukládá se ručně.</summary>
public enum SizeClass
{
    /// <summary>Neplatná / nesestavená hodnota.</summary>
    None = 0,
    /// <summary>Velmi malý (horní mez 0,25 m).</summary>
    A0,
    /// <summary>Malý (horní mez 1,5 m).</summary>
    A,
    /// <summary>Střední (horní mez 2 m).</summary>
    B,
    /// <summary>Velký (horní mez 3 m).</summary>
    C,
    /// <summary>Velmi velký (horní mez 20 m — provizorium, v docs chybí).</summary>
    D,
    /// <summary>Obří (nad 20 m — provizorium, v docs chybí).</summary>
    E,
}