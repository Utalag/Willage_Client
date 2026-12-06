namespace Willage.Organism.Perception;

/// <summary>Čisté výpočty překrytí smyslů, síly podnětu a sazby podezření (bez systému světa).</summary>
public static class StimulusRules
{
    /// <summary>Síla podnětu <c>s = 1 − d / R_eff</c> v intervalu 0–1; při <c>d ≥ R_eff</c> vrací 0.</summary>
    public static double StimulusStrength(double distanceM, double effectiveRadiusM)
    {
        if (!double.IsFinite(distanceM) || distanceM < 0)
            throw new ArgumentOutOfRangeException(nameof(distanceM), distanceM, "Vzdálenost musí být konečné číslo ≥ 0.");
        if (!double.IsFinite(effectiveRadiusM) || effectiveRadiusM <= 0)
            throw new ArgumentOutOfRangeException(nameof(effectiveRadiusM), effectiveRadiusM, "Efektivní dosah musí být kladné číslo.");
        if (distanceM >= effectiveRadiusM) return 0;
        return Math.Clamp(1.0 - distanceM / effectiveRadiusM, 0, 1);
    }

    /// <summary>Efektivní dosah zraku: dosah pozorovatele × viditelnost cíle × násobič činnosti cíle.</summary>
    public static double EffectiveVisionRadius(double observerVisionRangeM, double targetVisibilityBase, double targetVisibilityActivityMult)
        => observerVisionRangeM * targetVisibilityBase * targetVisibilityActivityMult;

    /// <summary>Efektivní dosah sluchu: vstup pozorovatele + výstup zvuku cíle × násobič zvuku činnosti.</summary>
    public static double EffectiveHearingRadius(double observerHearingInputM, double targetSoundOutputM, double targetSoundActivityMult)
        => observerHearingInputM + targetSoundOutputM * targetSoundActivityMult;

    /// <summary>Efektivní dosah čichu v1: vstup pozorovatele + výstup pachu cíle (činnost a vítr = 1).</summary>
    public static double EffectiveSmellRadius(double observerSmellInputM, double targetSmellOutputM, double windMultiplier = 1.0)
        => observerSmellInputM + targetSmellOutputM * windMultiplier;

    /// <summary>
    /// Je cíl ve výseči zraku? 0° směr = +Z, azimut roste po směru hodinových ručiček (pohled shora).
    /// </summary>
    public static bool IsInVisionCone(double headingDeg, double targetAzimuthDeg, double visionAngleDeg)
    {
        var delta = NormalizeAngleDeg(targetAzimuthDeg - headingDeg);
        return Math.Abs(delta) <= visionAngleDeg / 2.0 + 1e-9;
    }

    /// <summary>Nejsilnější síla ze tří smyslů po výseči zraku.</summary>
    public static double StrongestStimulus(
        double distanceM,
        PerceptionInputs observerInputs,
        double headingDeg,
        double targetAzimuthDeg,
        double visionEffectiveRadiusM,
        double hearingEffectiveRadiusM,
        double smellEffectiveRadiusM,
        out SenseKind dominantSense)
    {
        var vision = IsInVisionCone(headingDeg, targetAzimuthDeg, observerInputs.VisionAngleDeg)
            ? StimulusStrength(distanceM, visionEffectiveRadiusM)
            : 0;
        var hearing = StimulusStrength(distanceM, hearingEffectiveRadiusM);
        var smell = StimulusStrength(distanceM, smellEffectiveRadiusM);

        dominantSense = SenseKind.Vision;
        var best = vision;
        if (hearing > best) { best = hearing; dominantSense = SenseKind.Hearing; }
        if (smell > best) { best = smell; dominantSense = SenseKind.Smell; }
        return best;
    }

    /// <summary>Sazba změny podezření (body/s): plnění mínus pokles.</summary>
    public static double SuspicionRatePerSecond(
        SpeciesPerception species,
        double stimulusStrength,
        bool isActiveSensing,
        RelationKind relation)
    {
        var listMult = relation switch
        {
            RelationKind.Safety => species.WhitelistListMultiplier,
            RelationKind.Threat => species.BlacklistListMultiplier,
            RelationKind.Unlisted => species.UnlistedListMultiplier,
            _ => species.UnlistedListMultiplier,
        };
        var awareness = species.PassiveAwarenessPercent + (isActiveSensing ? species.ActiveAwarenessBonusPercent : 0);
        var fill = species.FillRatePerSecond * stimulusStrength * awareness / 100.0 * listMult;
        return fill - species.DecayRatePerSecond;
    }

    /// <summary>Dopočte fázi pozornosti s hysterezí z aktuálního podezření a předchozí fáze.</summary>
    public static AwarenessPhase ComputeAwarenessPhase(SpeciesPerception species, double suspicion, AwarenessPhase previous)
    {
        switch (previous)
        {
            case AwarenessPhase.Detected:
                if (suspicion >= species.DetectedReturnThreshold) return AwarenessPhase.Detected;
                if (suspicion >= species.SuspiciousReturnThreshold) return AwarenessPhase.Suspicious;
                return AwarenessPhase.Calm;
            case AwarenessPhase.Suspicious:
                if (suspicion >= species.DetectedThreshold) return AwarenessPhase.Detected;
                if (suspicion < species.SuspiciousReturnThreshold) return AwarenessPhase.Calm;
                return AwarenessPhase.Suspicious;
            default:
                if (suspicion >= species.DetectedThreshold) return AwarenessPhase.Detected;
                if (suspicion >= species.SuspiciousThreshold) return AwarenessPhase.Suspicious;
                return AwarenessPhase.Calm;
        }
    }

    static double NormalizeAngleDeg(double degrees)
    {
        var x = degrees % 360.0;
        if (x > 180) x -= 360;
        if (x < -180) x += 360;
        return x;
    }
}