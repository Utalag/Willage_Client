namespace Willage.Organism.Attributes;

/// <summary>Explicitní sada atributů druhu; neodvozuje se ze štítků ani z názvu druhu.</summary>
public sealed class AttributeSet
{
    readonly AttributeId[] _ids;

    /// <summary>Atributy ve stabilním pořadí podle <see cref="AttributeId"/>.</summary>
    public IReadOnlyList<AttributeId> Attributes { get; }

    /// <summary>Vytvoří sadu z uvedených atributů (bez duplicit).</summary>
    public AttributeSet(IEnumerable<AttributeId> attributes)
    {
        ArgumentNullException.ThrowIfNull(attributes);
        var list = attributes.Distinct().OrderBy(a => a).ToArray();
        if (list.Length == 0) throw new ArgumentException("Sada atributů nesmí být prázdná.", nameof(attributes));
        _ids = list;
        Attributes = Array.AsReadOnly(_ids);
    }

    /// <summary>Čtyři atributy zvířete: Síla, Obratnost, Odolnost, Inteligence.</summary>
    public static AttributeSet Animal { get; } = new(new[] { AttributeId.Strength, AttributeId.Dexterity, AttributeId.Toughness, AttributeId.Intelligence });

    /// <summary>Šest atributů humanoida včetně Charisma a Vzhled.</summary>
    public static AttributeSet Humanoid { get; } = new(new[]
    {
        AttributeId.Strength, AttributeId.Dexterity, AttributeId.Toughness, AttributeId.Intelligence,
        AttributeId.Charisma, AttributeId.Appearance,
    });

    /// <summary>Je atribut součástí sady?</summary>
    public bool Contains(AttributeId id) => Array.BinarySearch(_ids, id) >= 0;

    internal void EnsureContains(AttributeId id)
    {
        if (!Contains(id))
            throw new ArgumentOutOfRangeException(nameof(id), id, $"Atribut „{id}“ není součástí sady druhu.");
    }
}