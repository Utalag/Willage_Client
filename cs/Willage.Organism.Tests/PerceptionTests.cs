using Willage.Organism;
using Willage.Organism.Anatomy;
using Willage.Organism.Attributes;
using Willage.Organism.Identity;
using Willage.Organism.Perception;

namespace Willage.Organism.Tests;

public static class PerceptionTests
{
    const double Eps = 1e-9;
    const int TickHz = ModuleCadence.TickHz;

    public static void Run()
    {
        DefinitionAndCompose();
        StimulusAndRadius();
        VisionCone();
        SuspicionFillDecay();
        ListsAndRelation();
        ActiveSensing();
        ActivityMultipliers();
        WindSmell();
        PerceivedInterestAlarm();
        Determinism();
        ReviewRound();
    }

    static void DefinitionAndCompose()
    {
        T.Section("M04 definice a sestavení");
        var def = OrganismDefinition.Load("jelen_evropsky", ReferenceCreatures.Deer, ReferenceCreatures.DeerAttributes,
            ReferenceCreatures.WithPerception(AttributeSet.Animal), anatomy: ReferenceCreatures.DeerAnatomy,
            perception: ReferenceCreatures.DeerPerception);
        var facade = def.Compose(new IOrganismModule[]
        {
            ReferenceCreatures.Hind(), ReferenceCreatures.HindAttributes(), ReferenceCreatures.HindAnatomy(),
            ReferenceCreatures.HindPerception(),
        });
        T.Is(facade.Has(ModuleIds.Perception) && ReferenceEquals(facade.Get<IPerception>().Species, ReferenceCreatures.DeerPerception), "laň s vnímáním");
        T.Throws(() => OrganismDefinition.Load("kamen", ReferenceCreatures.Goblin, ReferenceCreatures.MinimalAnimalAttributes,
                new[] { IdentityModule.Descriptor, AttributesModule.DescriptorFor(AttributeSet.Animal), PerceptionModule.Descriptor },
                perception: ReferenceCreatures.GoblinPerception),
            ComposeError.MissingRequiredDependency, "vnimani bez anatomie");
        T.Throws(() => OrganismDefinition.Load("vlk_obecny", ReferenceCreatures.Wolf, ReferenceCreatures.WolfAttributes,
                ReferenceCreatures.WithPerception(AttributeSet.Animal), anatomy: ReferenceCreatures.WolfAnatomy),
            ComposeError.InvalidModule, "deklarace bez SpeciesPerception");
    }

    static void StimulusAndRadius()
    {
        T.Section("M04 s a R_eff");
        var deerIn = ReferenceCreatures.HindPerception().GetEffectiveInputs();
        var wolfOut = ReferenceCreatures.WolfPerceptionModule().GetEffectiveOutputs(PerceptionActivity.Walking);
        var hearEff = StimulusRules.EffectiveHearingRadius(deerIn.HearingInputRadiusM, wolfOut.SoundRadiusM, 1.0);
        T.Is(Math.Abs(hearEff - 18) < Eps, "sluch laň + vlk chůze");
        var smellEff = StimulusRules.EffectiveSmellRadius(deerIn.SmellInputRadiusM, wolfOut.SmellRadiusM);
        T.Is(Math.Abs(smellEff - 50) < Eps, "čich laň 33 m scénář");
        T.Is(Math.Abs(StimulusRules.StimulusStrength(33, smellEff) - (1 - 33.0 / 50)) < Eps, "s čichu ve 33 m");

        var humanIn = ReferenceCreatures.VillagerPerception().GetEffectiveInputs();
        var hareOut = ReferenceCreatures.HarePerceptionModule().GetEffectiveOutputs(PerceptionActivity.Sneaking);
        var visEff = StimulusRules.EffectiveVisionRadius(humanIn.VisionRangeM, hareOut.Visibility, 1);
        T.Is(Math.Abs(visEff - 18.75) < Eps, "člověk vs plížící zajíc");
        T.Is(StimulusRules.StimulusStrength(10, visEff) > 0, "zajíc viditelný v 10 m");
    }

    static void VisionCone()
    {
        T.Section("M04 výseč zraku");
        var inputs = ReferenceCreatures.VillagerPerception().GetEffectiveInputs();
        T.Is(StimulusRules.IsInVisionCone(0, 10, inputs.VisionAngleDeg), "cíl vpředu");
        T.Is(!StimulusRules.IsInVisionCone(0, 180, inputs.VisionAngleDeg), "cíl za zády při 200°");
        T.Is(StimulusRules.IsInVisionCone(0, 95, inputs.VisionAngleDeg), "hranice 200° pole");
        T.Is(ReferenceCreatures.DeerPerception.VisionAngleDeg == 310, "laň 310°");
        T.Is(ReferenceCreatures.HarePerception.VisionAngleDeg == 340, "zajíc 340°");
        var deerVision = ReferenceCreatures.HindPerception().GetEffectiveInputs();
        var visionBehind = StimulusRules.IsInVisionCone(0, 180, deerVision.VisionAngleDeg)
            ? StimulusRules.StimulusStrength(5, deerVision.VisionRangeM) : 0;
        T.Is(visionBehind == 0, "za zády zrak 0 i v dosahu");
    }

    static void SuspicionFillDecay()
    {
        T.Section("M04 plnění a pokles");
        var species = ReferenceCreatures.DeerPerception;
        var fillOnly = species.FillRatePerSecond * 1 * species.PassiveAwarenessPercent / 100 * species.UnlistedListMultiplier;
        T.Is(Math.Abs(fillOnly - 25) < Eps, "laň pasivní 25 b/s plnění");
        var rate = StimulusRules.SuspicionRatePerSecond(species, 1, false, RelationKind.Unlisted);
        T.Is(Math.Abs(rate - 20) < Eps, "s=1 net 20 b/s");

        var m = ReferenceCreatures.HindPerception();
        var neutral = new PerceptionTargetInfo("slime-1", "sliz", ReferenceCreatures.Goblin.OrganismTags);
        m.SetOngoingStimulus(0, "slime-1", SenseKind.Vision, 1, neutral);
        m.Update(TickHz);
        T.Is(Math.Abs(m.Suspicion - 20) < 0.01, "1 s plnění");

        var decay = new PerceptionModule(species, ReferenceCreatures.Hind(), "jelen_evropsky", 0, suspicion: 70);
        decay.Update(14 * TickHz);
        T.Is(decay.Suspicion < 20 && decay.AwarenessPhase == AwarenessPhase.Calm, "70→klid za 14 s");

        var hyst = new PerceptionModule(species, ReferenceCreatures.Hind(), "jelen_evropsky", 0, suspicion: 72);
        hyst.Update(0);
        T.Is(hyst.AwarenessPhase == AwarenessPhase.Detected, "nad 70 detected");
        hyst.SetOngoingStimulus(0, "x", SenseKind.Vision, 0);
        for (var t = 1; t <= 4 * TickHz; t++) hyst.Update(t);
        T.Is(hyst.Suspicion < 70 && hyst.Suspicion >= 50 && hyst.AwarenessPhase == AwarenessPhase.Detected, "hystereze nad 50");
    }

    static void ListsAndRelation()
    {
        T.Section("M04 seznamy");
        var hind = ReferenceCreatures.HindPerception();
        var wolf = WolfTarget("w1");
        T.Is(hind.GetRelation(wolf) == RelationKind.Threat, "vlk blacklist dravec tag");
        var deerFriend = new PerceptionTargetInfo("h2", "jelen_evropsky", ReferenceCreatures.Deer.OrganismTags);
        T.Is(hind.GetRelation(deerFriend) == RelationKind.Safety, "whitelist druhu");
        var rateWhite = StimulusRules.SuspicionRatePerSecond(ReferenceCreatures.DeerPerception, 1, false, RelationKind.Safety);
        T.Is(Math.Abs(rateWhite + ReferenceCreatures.DeerPerception.DecayRatePerSecond) < Eps, "whitelist jen pokles");
        T.Is(StimulusRules.SuspicionRatePerSecond(ReferenceCreatures.DeerPerception, 1, false, RelationKind.Threat)
            > StimulusRules.SuspicionRatePerSecond(ReferenceCreatures.DeerPerception, 1, false, RelationKind.Unlisted),
            "blacklist L=2");

        hind.AddToWhitelist(0, "w1");
        T.Is(hind.GetRelation(wolf) == RelationKind.Safety, "výjimka jedince přebije druh");
    }

    static void ReviewRound()
    {
        T.Section("M04 review opravy");
        var hind = ReferenceCreatures.HindPerception();
        var wolf = WolfTarget("w1");
        hind.AddToWhitelist(0, "vlk_obecny");
        T.Is(hind.GetRelation(wolf) == RelationKind.Safety, "whitelist druhu vlk_obecny přebije blacklist druhu");
        var hind2 = ReferenceCreatures.HindPerception();
        hind2.AddToBlacklist(0, "jelen_evropsky");
        var deerFriend = new PerceptionTargetInfo("h2", "jelen_evropsky", ReferenceCreatures.Deer.OrganismTags);
        T.Is(hind2.GetRelation(deerFriend) == RelationKind.Threat, "blacklist druhu přebije whitelist druhu");
        var hind3 = ReferenceCreatures.HindPerception();
        hind3.AddToWhitelist(0, "dravec");
        T.Is(hind3.GetRelation(wolf) == RelationKind.Safety, "whitelist štítku přebije blacklist štítku");

        var neutral = new PerceptionTargetInfo("slime-1", "sliz", ReferenceCreatures.Goblin.OrganismTags);
        var from50 = new PerceptionModule(ReferenceCreatures.DeerPerception, ReferenceCreatures.Hind(), "jelen_evropsky", 0, suspicion: 50);
        from50.AddSuspicion(TickHz, "slime-1", SenseKind.Vision, 1, neutral);
        T.Is(Math.Abs(from50.Suspicion - 70) < 0.01, "AddSuspicion 1 s bez dvojitého poklesu");
        var sameTick = ReferenceCreatures.HindPerception();
        sameTick.AddSuspicion(0, "slime-1", SenseKind.Vision, 1, neutral);
        // Stejný tik jako LastUpdateTick: AddSuspicion aplikuje právě 1 tik (1/TickHz s).
        // Laň, s=1, nezařazený, pasivní: dS/dt = 100×1×25/100×1 − 5 = 20 b/s; × 0,1 s = +2.
        T.Is(Math.Abs(sameTick.Suspicion - 2) < Eps, "AddSuspicion ve stejném tiku: přesně +2");

        T.Is(!ThrowsInv(() => hind.AddToWhitelist(0, "slime-1")), "id slime-1 povoleno");

        T.Is(StimulusRules.IsInVisionCone(350, 10, ReferenceCreatures.HarePerception.VisionAngleDeg), "350°/10° wrap");

        double OneStep()
        {
            var m = ReferenceCreatures.HindPerception();
            m.SetOngoingStimulus(0, "w1", SenseKind.Smell, 0.5, WolfTarget("w1"));
            m.Update(100);
            return m.Suspicion;
        }
        double ManySteps()
        {
            var m = ReferenceCreatures.HindPerception();
            m.SetOngoingStimulus(0, "w1", SenseKind.Smell, 0.5, WolfTarget("w1"));
            for (var t = 1; t <= 100; t++) m.Update(t);
            return m.Suspicion;
        }
        T.Is(Math.Abs(OneStep() - ManySteps()) < Eps, "1 krok = N kroků");

        T.Is(ThrowsRange(() => (object)new SpeciesPerception(200, 40, 15, 40, 6, 10, 1, 25, 20, 70, 70, 50, 20, 100, 5, 2, 1, 0)),
            "Suspicious < Detected");

        var def = OrganismDefinition.Load("jelen_evropsky", ReferenceCreatures.Deer, ReferenceCreatures.DeerAttributes,
            ReferenceCreatures.WithPerception(AttributeSet.Animal), anatomy: ReferenceCreatures.DeerAnatomy,
            perception: ReferenceCreatures.DeerPerception);
        var wrongSpeciesId = new PerceptionModule(ReferenceCreatures.DeerPerception, ReferenceCreatures.Hind(), "zajic_polni", 0);
        T.Throws(() => def.Compose(new IOrganismModule[]
        {
            ReferenceCreatures.Hind(), ReferenceCreatures.HindAttributes(), ReferenceCreatures.HindAnatomy(), wrongSpeciesId,
        }), ComposeError.SpeciesMismatch, "Compose: SpeciesId vnímání");

        var withSource = new PerceptionModule(ReferenceCreatures.DeerPerception, ReferenceCreatures.Hind(), "jelen_evropsky", 0, suspicion: 4);
        withSource.AddSuspicion(0, "x", SenseKind.Vision, 0.2, neutral);
        T.Is(withSource.SuspicionSource is not null, "zdroj při podnětu");
        withSource.SetOngoingStimulus(0, "x", SenseKind.Vision, 0);
        withSource.Update(10 * TickHz);
        T.Is(withSource.Suspicion <= 0 && withSource.SuspicionSource is null, "zdroj vynulován při poklesu na 0");
    }

    static bool ThrowsInv(Action a)
    {
        try { a(); return false; }
        catch (InvalidOperationException) { return true; }
        catch (ArgumentException) { return true; }
    }

    static bool ThrowsRange(Func<object> f)
    {
        try { f(); return false; }
        catch (ArgumentOutOfRangeException) { return true; }
    }

    static void ActiveSensing()
    {
        T.Section("M04 aktivní vnímání");
        var passive = StimulusRules.SuspicionRatePerSecond(ReferenceCreatures.DeerPerception, 1, false, RelationKind.Unlisted);
        var active = StimulusRules.SuspicionRatePerSecond(ReferenceCreatures.DeerPerception, 1, true, RelationKind.Unlisted);
        T.Is(active > passive, "bonus +20 pp");
        T.Is(Math.Abs(active - passive - ReferenceCreatures.DeerPerception.FillRatePerSecond * 20 / 100) < Eps, "rozdíl 20 b/s při s=1");
    }

    static void ActivityMultipliers()
    {
        T.Section("M04 násobiče činnosti");
        var m = ReferenceCreatures.WolfPerceptionModule();
        var stand = m.GetEffectiveOutputs(PerceptionActivity.Standing);
        var walk = m.GetEffectiveOutputs(PerceptionActivity.Walking);
        var sneak = m.GetEffectiveOutputs(PerceptionActivity.Sneaking);
        var run = m.GetEffectiveOutputs(PerceptionActivity.Running);
        T.Is(Math.Abs(stand.SoundRadiusM / walk.SoundRadiusM - 0.3) < Eps, "stání 0,3× zvuk");
        T.Is(Math.Abs(sneak.Visibility / walk.Visibility - 0.5) < Eps, "plížení 0,5 viditelnost");
        T.Is(Math.Abs(run.SoundRadiusM / walk.SoundRadiusM - 2.5) < Eps, "běh 2,5× zvuk");
        T.Is(Math.Abs(sneak.SmellRadiusM - walk.SmellRadiusM) < Eps, "pach v1 beze změny");
    }

    static void WindSmell()
    {
        T.Section("M04 čich v1 bez větru");
        T.Is(Math.Abs(StimulusRules.EffectiveSmellRadius(40, 10) - 50) < Eps, "R_eff = vstup + výstup");
        T.Is(Math.Abs(StimulusRules.EffectiveSmellRadius(3, 8) - 11) < Eps, "jen součet radii");
        T.Is(Math.Abs(StimulusRules.EffectiveSmellRadius(40, 10) - StimulusRules.EffectiveSmellRadius(30, 20)) < Eps, "výměna vstup/výstup se stejným součtem");
    }

    static void PerceivedInterestAlarm()
    {
        T.Section("M04 GetPerceived, zájem, poplach");
        var m = ReferenceCreatures.HindPerception();
        m.SetInterest(0, new InterestEntry("berry_bush", 3, true));
        T.Is(m.InterestList.Count == 1 && m.InterestList[0].TargetId == "berry_bush", "SetInterest");
        m.ReplacePerceived(new[] { new PerceivedEntity("w1", 0.4, RelationKind.Threat) });
        T.Is(m.GetPerceived().Count == 1 && m.GetPerceived()[0].Strength == 0.4, "GetPerceived");

        var alarm = ReferenceCreatures.HindPerception();
        alarm.AddSuspicion(10 * TickHz, "herd-alarm", SenseKind.Hearing, 0.8);
        T.Is(alarm.Suspicion > 0, "AddSuspicion poplach bez překrytí");

        var deerIn = ReferenceCreatures.HindPerception().GetEffectiveInputs();
        var wolfOut = ReferenceCreatures.WolfPerceptionModule().GetEffectiveOutputs(PerceptionActivity.Walking);
        var sSmell = StimulusRules.StimulusStrength(33, StimulusRules.EffectiveSmellRadius(deerIn.SmellInputRadiusM, wolfOut.SmellRadiusM));
        T.Is(sSmell > 0, "čichový podnět 33 m");
        var hunt = ReferenceCreatures.HindPerception();
        hunt.SetOngoingStimulus(0, "w1", SenseKind.Smell, sSmell, WolfTarget("w1"));
        for (var step = 1; step <= 200; step++) hunt.Update(step * TickHz);
        T.Is(hunt.AwarenessPhase == AwarenessPhase.Detected, "trvající podnět → Detected");
    }

    static void Determinism()
    {
        T.Section("M04 determinismus");
        double Run()
        {
            var a = ReferenceCreatures.HindPerception();
            a.SetOngoingStimulus(0, "w1", SenseKind.Smell, 0.5, WolfTarget("w1"));
            a.Update(50);
            a.Update(100);
            return a.Suspicion;
        }
        T.Is(Math.Abs(Run() - Run()) < Eps, "stejné Δt → stejné podezření");
    }

    static PerceptionTargetInfo WolfTarget(string id) =>
        new(id, "vlk_obecny", ReferenceCreatures.Wolf.OrganismTags);
}