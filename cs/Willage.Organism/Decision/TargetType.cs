namespace Willage.Organism.Decision;

/// <summary>
/// Typ cíle akce. PRACOVNÍ HODNOTA – nerozhodnuto Janem: docs M06 vedou „typ cíle (entita / bod / skupina)“ jako otevřenou otázku;
/// tři hodnoty jsou převzaté z návrhu <c>Action.TargetType</c>.
/// </summary>
public enum TargetType
{
    /// <summary>Bez cíle (např. nicnedělání).</summary>
    None = 0,
    /// <summary>Živá entita (kořist, hrozba).</summary>
    Entity,
    /// <summary>Místo ve světě (voda, potrava, úkryt).</summary>
    Point,
    /// <summary>Skupina (stádo, smečka).</summary>
    Group,
}
