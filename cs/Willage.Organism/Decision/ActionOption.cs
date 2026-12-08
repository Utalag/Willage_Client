namespace Willage.Organism.Decision;

/// <summary>
/// Kandidát na akci z dotazu na svět (<c>WorldQuery</c> z docs M06): činnost, cíl a případně hodnota cíle, kterou zná svět.
/// Modul rozhodování si kandidáty sám nevymýšlí — svět je dodá.
/// </summary>
/// <param name="ActivityId">Id činnosti z definice druhu.</param>
/// <param name="Target">Cíl akce.</param>
/// <param name="Value">Hodnota cíle; null = vezme se z definice druhu.</param>
public readonly record struct ActionOption(string ActivityId, ActivityTarget Target, double? Value = null);
