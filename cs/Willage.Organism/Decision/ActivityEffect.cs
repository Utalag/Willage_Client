namespace Willage.Organism.Decision;

/// <summary>Druh účinku činnosti na stav jedince (pole <c>Effects</c> akce z docs M06).</summary>
public enum EffectKind
{
    /// <summary>Bez účinku (pohyb, útěk, hledání).</summary>
    None = 0,
    /// <summary>Uspokojení potřeby body za reálnou sekundu.</summary>
    SatisfyNeed,
    /// <summary>Odpočinek bez spánku: herní hodiny za reálnou sekundu.</summary>
    Rest,
    /// <summary>Spánek: herní hodiny za reálnou sekundu.</summary>
    Sleep,
}

/// <summary>
/// Účinek činnosti. PRACOVNÍ HODNOTA – nerozhodnuto Janem: docs M06 uvádějí jen „Effects — změny stavů a události“ bez tvaru;
/// jednotky jsou zvolené tak, aby šly účinky aplikovat každý tik (body potřeby a herní hodiny za reálnou sekundu).
/// </summary>
/// <param name="Kind">Druh účinku.</param>
/// <param name="AmountPerSecond">Množství za reálnou sekundu (body potřeby, nebo herní hodiny u odpočinku a spánku).</param>
public readonly record struct ActivityEffect(EffectKind Kind, double AmountPerSecond)
{
    /// <summary>Bez účinku.</summary>
    public static ActivityEffect None => new(EffectKind.None, 0);
}
