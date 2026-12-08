namespace Willage.Organism.Memory;

/// <summary>
/// Naučená reakce (<c>pamet.instance</c>, docs M08: <c>LearnedResponse</c>): podnět → preferovaná aktivita (katalog),
/// vzniklá opakováním. Neměnný záznam; modul ho při dalším opakování nahrazuje posílenou kopií.
/// </summary>
public sealed class LearnedResponse
{
    /// <summary>Podnět (id; katalog podnětů je otevřený).</summary>
    public string StimulusId { get; }
    /// <summary>Preferovaná aktivita (id z katalogu činností).</summary>
    public string ActivityId { get; }
    /// <summary>Kolikrát se reakce opakovala.</summary>
    public int Repetitions { get; }
    /// <summary>Síla naučení 0–1 (opakování / počet opakování pro plnou sílu).</summary>
    public double Strength { get; }
    /// <summary>Poslední tik, kdy se reakce opakovala.</summary>
    public long LastTick { get; }

    /// <summary>Vytvoří a ověří naučenou reakci.</summary>
    /// <param name="stimulusId">Podnět.</param>
    /// <param name="activityId">Preferovaná aktivita.</param>
    /// <param name="repetitions">Počet opakování (aspoň 1).</param>
    /// <param name="repetitionsForFullStrength">Počet opakování pro plnou sílu (aspoň 1).</param>
    /// <param name="lastTick">Poslední tik opakování.</param>
    public LearnedResponse(string stimulusId, string activityId, int repetitions, int repetitionsForFullStrength, long lastTick)
    {
        if (!MemoryKindCatalog.IsValidId(stimulusId))
            throw new ArgumentException($"Neplatný podnět „{stimulusId}“.", nameof(stimulusId));
        if (!MemoryKindCatalog.IsValidId(activityId))
            throw new ArgumentException($"Neplatná aktivita „{activityId}“.", nameof(activityId));
        if (repetitions < 1) throw new ArgumentOutOfRangeException(nameof(repetitions), repetitions, "Počet opakování musí být aspoň 1.");
        if (repetitionsForFullStrength < 1) throw new ArgumentOutOfRangeException(nameof(repetitionsForFullStrength), repetitionsForFullStrength, "Počet opakování pro plnou sílu musí být aspoň 1.");
        if (lastTick < 0) throw new ArgumentOutOfRangeException(nameof(lastTick), lastTick, "Tik musí být ≥ 0.");
        StimulusId = stimulusId;
        ActivityId = activityId;
        Repetitions = repetitions;
        Strength = Math.Min(1.0, repetitions / (double)repetitionsForFullStrength);
        LastTick = lastTick;
    }
}
