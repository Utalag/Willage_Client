namespace Willage.Organism.Perception;

/// <summary>Definice vnímání druhu (sdílený neměnný objekt).</summary>
public sealed class SpeciesPerception
{
    /// <summary>Úhel výseče zraku ve stupních (0 &lt; úhel ≤ 360).</summary>
    public double VisionAngleDeg { get; }
    /// <summary>Dosah zraku (m).</summary>
    public double VisionRangeM { get; }
    /// <summary>Vstup sluchu (m).</summary>
    public double HearingInputRadiusM { get; }
    /// <summary>Vstup čichu (m).</summary>
    public double SmellInputRadiusM { get; }
    /// <summary>Výstup zvuku v klidu/chůzi (m).</summary>
    public double SoundOutputRadiusM { get; }
    /// <summary>Výstup pachu (m).</summary>
    public double SmellOutputRadiusM { get; }
    /// <summary>Základ viditelnosti druhu (ruční hodnota, ne vzorec z anatomie).</summary>
    public double VisibilityBase { get; }
    /// <summary>Pasivní všímavost (%).</summary>
    public double PassiveAwarenessPercent { get; }
    /// <summary>Bonus aktivního vnímání (procentní body).</summary>
    public double ActiveAwarenessBonusPercent { get; }
    /// <summary>Práh přechodu do podezření.</summary>
    public double SuspiciousThreshold { get; }
    /// <summary>Práh přechodu do zjištěno.</summary>
    public double DetectedThreshold { get; }
    /// <summary>Návrat z zjištěno na podezření (pod tuto hodnotu).</summary>
    public double DetectedReturnThreshold { get; }
    /// <summary>Návrat z podezření na klid (pod tuto hodnotu).</summary>
    public double SuspiciousReturnThreshold { get; }
    /// <summary>Plnění při síle 1 (body/s).</summary>
    public double FillRatePerSecond { get; }
    /// <summary>Pokles bez podnětu (body/s).</summary>
    public double DecayRatePerSecond { get; }
    /// <summary>Násobič seznamů pro blacklist.</summary>
    public double BlacklistListMultiplier { get; }
    /// <summary>Násobič seznamů pro nezařazeného.</summary>
    public double UnlistedListMultiplier { get; }
    /// <summary>Násobič seznamů pro whitelist (0 = neplní).</summary>
    public double WhitelistListMultiplier { get; }
    /// <summary>Výchozí whitelist druhu.</summary>
    public IReadOnlyList<PerceptionListRule> DefaultWhitelist { get; }
    /// <summary>Výchozí blacklist druhu.</summary>
    public IReadOnlyList<PerceptionListRule> DefaultBlacklist { get; }

    /// <summary>Vytvoří a ověří definici vnímání druhu.</summary>
    public SpeciesPerception(
        double visionAngleDeg,
        double visionRangeM,
        double hearingInputRadiusM,
        double smellInputRadiusM,
        double soundOutputRadiusM,
        double smellOutputRadiusM,
        double visibilityBase,
        double passiveAwarenessPercent,
        double activeAwarenessBonusPercent,
        double suspiciousThreshold,
        double detectedThreshold,
        double detectedReturnThreshold,
        double suspiciousReturnThreshold,
        double fillRatePerSecond,
        double decayRatePerSecond,
        double blacklistListMultiplier,
        double unlistedListMultiplier,
        double whitelistListMultiplier,
        IEnumerable<PerceptionListRule>? defaultWhitelist = null,
        IEnumerable<PerceptionListRule>? defaultBlacklist = null)
    {
        VisionAngleDeg = ValidateAngle(visionAngleDeg, nameof(visionAngleDeg));
        VisionRangeM = ValidatePositive(visionRangeM, nameof(visionRangeM));
        HearingInputRadiusM = ValidatePositive(hearingInputRadiusM, nameof(hearingInputRadiusM));
        SmellInputRadiusM = ValidatePositive(smellInputRadiusM, nameof(smellInputRadiusM));
        SoundOutputRadiusM = ValidatePositive(soundOutputRadiusM, nameof(soundOutputRadiusM));
        SmellOutputRadiusM = ValidatePositive(smellOutputRadiusM, nameof(smellOutputRadiusM));
        VisibilityBase = ValidatePositive(visibilityBase, nameof(visibilityBase));
        PassiveAwarenessPercent = ValidatePercent(passiveAwarenessPercent, nameof(passiveAwarenessPercent));
        ActiveAwarenessBonusPercent = ValidateFiniteNonNeg(activeAwarenessBonusPercent, nameof(activeAwarenessBonusPercent));
        SuspiciousThreshold = ValidatePercent(suspiciousThreshold, nameof(suspiciousThreshold));
        DetectedThreshold = ValidatePercent(detectedThreshold, nameof(detectedThreshold));
        DetectedReturnThreshold = ValidatePercent(detectedReturnThreshold, nameof(detectedReturnThreshold));
        SuspiciousReturnThreshold = ValidatePercent(suspiciousReturnThreshold, nameof(suspiciousReturnThreshold));
        if (suspiciousThreshold >= detectedThreshold)
            throw new ArgumentOutOfRangeException(nameof(suspiciousThreshold), suspiciousThreshold, "Práh podezření musí být pod prahem zjištěno.");
        if (detectedReturnThreshold >= detectedThreshold)
            throw new ArgumentOutOfRangeException(nameof(detectedReturnThreshold), detectedReturnThreshold, "Návrat z zjištěno musí být pod prahem zjištěno.");
        if (suspiciousReturnThreshold >= suspiciousThreshold)
            throw new ArgumentOutOfRangeException(nameof(suspiciousReturnThreshold), suspiciousReturnThreshold, "Návrat z podezření musí být pod prahem podezření.");
        FillRatePerSecond = ValidatePositive(fillRatePerSecond, nameof(fillRatePerSecond));
        DecayRatePerSecond = ValidateFiniteNonNeg(decayRatePerSecond, nameof(decayRatePerSecond));
        BlacklistListMultiplier = ValidatePositive(blacklistListMultiplier, nameof(blacklistListMultiplier));
        UnlistedListMultiplier = ValidatePositive(unlistedListMultiplier, nameof(unlistedListMultiplier));
        if (whitelistListMultiplier < 0 || !double.IsFinite(whitelistListMultiplier))
            throw new ArgumentOutOfRangeException(nameof(whitelistListMultiplier), whitelistListMultiplier, "Násobič whitelistu musí být konečné číslo ≥ 0.");
        DefaultWhitelist = ValidateRules(defaultWhitelist ?? Array.Empty<PerceptionListRule>());
        DefaultBlacklist = ValidateRules(defaultBlacklist ?? Array.Empty<PerceptionListRule>());
    }

    static IReadOnlyList<PerceptionListRule> ValidateRules(IEnumerable<PerceptionListRule> rules)
    {
        var list = rules.ToList();
        foreach (var rule in list)
            if (string.IsNullOrEmpty(rule.RuleId) || !ModuleGraph.IsValidId(rule.RuleId))
                throw new ArgumentException($"Neplatné pravidlo seznamu „{rule.RuleId}“.", nameof(rules));
        return list.AsReadOnly();
    }

    static double ValidateAngle(double value, string name)
    {
        if (!double.IsFinite(value) || value <= 0 || value > 360)
            throw new ArgumentOutOfRangeException(name, value, "Úhel výseče musí být v intervalu (0, 360] stupňů.");
        return value;
    }

    static double ValidatePositive(double value, string name)
    {
        if (!double.IsFinite(value) || value <= 0)
            throw new ArgumentOutOfRangeException(name, value, "Hodnota musí být kladné konečné číslo.");
        return value;
    }

    static double ValidatePercent(double value, string name)
    {
        if (!double.IsFinite(value) || value < 0 || value > 100)
            throw new ArgumentOutOfRangeException(name, value, "Procento musí být 0–100.");
        return value;
    }

    static double ValidateFiniteNonNeg(double value, string name)
    {
        if (!double.IsFinite(value) || value < 0)
            throw new ArgumentOutOfRangeException(name, value, "Hodnota musí být konečné číslo ≥ 0.");
        return value;
    }
}