namespace Willage.Organism.Needs;

/// <summary>Stupeň únavy dopočtený z bodů únavy a vytrvalosti (neukládá se).</summary>
public enum FatigueStage
{
    /// <summary>0 až 1× vytrvalost.</summary>
    Rested,
    /// <summary>&gt;1 až 2× vytrvalost.</summary>
    Tired,
    /// <summary>&gt;2 až 3× vytrvalost.</summary>
    Exhausted,
    /// <summary>&gt;3 až 4× vytrvalost.</summary>
    FullyExhausted,
    /// <summary>&gt;4× vytrvalost.</summary>
    Collapsed,
}
