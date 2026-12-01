namespace Willage.Koncepty.Hra;

/// <summary>
/// Herní terén jako entita: výška v metrech v bodě (X, Z). Godot Y je nahoru.
/// Teď stačí rovina; později může stejné rozhraní obalit generátor.
/// </summary>
public interface ITeren
{
    /// <summary>Šířka plochy podél osy X (metry).</summary>
    float SirkaM { get; }

    /// <summary>Délka plochy podél osy Z (metry).</summary>
    float DelkaM { get; }

    /// <summary>Světová souřadnice rohu (min X, min Z).</summary>
    float X0 { get; }

    float Z0 { get; }

    /// <summary>Výška povrchu (Y) v bodě. Mimo plochu je to stále definované, ale <see cref="JeNaPlose"/> je false.</summary>
    float VyskaV(float x, float z);

    bool JeNaPlose(float x, float z);
}
