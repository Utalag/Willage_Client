using System.Collections.Generic;
using Godot;

namespace WillagePrototyp.Nastroje.Organismus;

/// <summary>Fáze pozornosti pro barevné odlišení (po M06 napojí reálná data organismu).</summary>
public enum AttentionPhase
{
    Calm,
    Suspicious,
    Detected
}

/// <summary>
/// Osm směrů kompasu (2D vodorovná rovina). Stejná konvence jako M05 <c>Heading8</c>:
/// <see cref="North"/> = 0 směřuje +Z; index roste po směru hodinových ručiček (pohled shora).
/// Východ = +X, jih = −Z, západ = −X.
/// </summary>
public enum CompassHeading8
{
    /// <summary>+Z (sever).</summary>
    North = 0,
    /// <summary>+X +Z.</summary>
    NorthEast = 1,
    /// <summary>+X (východ).</summary>
    East = 2,
    /// <summary>+X −Z.</summary>
    SouthEast = 3,
    /// <summary>−Z (jih).</summary>
    South = 4,
    /// <summary>−X −Z.</summary>
    SouthWest = 5,
    /// <summary>−X (západ).</summary>
    West = 6,
    /// <summary>−X +Z.</summary>
    NorthWest = 7
}

/// <summary>Jedna bytost jako kapsle s popiskem — pouze vizuální náhled, bez logiky simulace.</summary>
public readonly struct CreatureDebugView
{
    public string SpeciesKey { get; init; }
    public string DisplayNameCs { get; init; }
    public Vector3 Position { get; init; }
    public float BodyYawRad { get; init; }
    public Color Albedo { get; init; }
    public float Radius { get; init; }
    public float Height { get; init; }
}

/// <summary>Vnímání a stav pro debug vrstvy (kruhy, kužel, kompas).</summary>
public readonly struct OrganismSenseDebugView
{
    public Vector3 Position { get; init; }
    public float VisionRange { get; init; }
    public float VisionHalfAngleDeg { get; init; }
    public float VisionYawRad { get; init; }
    public float HearingRadius { get; init; }
    public float SmellRadius { get; init; }
    public AttentionPhase Attention { get; init; }
    public CompassHeading8 Heading { get; init; }
}

/// <summary>
/// Tenké rozhraní, ze kterého čtou vrstvy vizualizace. Po M06 napojí most z modulu organismu;
/// zatím stačí implementace s pevnými vzorkovými daty.
/// </summary>
public interface IOrganismDebugViewSource
{
    IReadOnlyList<CreatureDebugView> Creatures { get; }
    IReadOnlyList<OrganismSenseDebugView> Senses { get; }
}

/// <summary>
/// Pevná ukázková data pro ladění scény před napojením simulace.
/// Vzorek pokrývá všech 8 směrů kompasu — směr těla i vnímání každé bytosti sedí na jednom směru.
/// </summary>
public sealed class HardcodedOrganismDebugSample : IOrganismDebugViewSource
{
    public static HardcodedOrganismDebugSample Shared { get; } = new();

    readonly IReadOnlyList<CreatureDebugView> _creatures;
    readonly IReadOnlyList<OrganismSenseDebugView> _senses;

    HardcodedOrganismDebugSample()
    {
        _creatures =
        [
            new CreatureDebugView
            {
                SpeciesKey = "doe",
                DisplayNameCs = "laň",
                Position = new Vector3(-6f, 0f, -4f),
                BodyYawRad = OrganismusMeshUtil.HeadingToGodotYawRad(CompassHeading8.NorthEast),
                Albedo = new Color("c9a66b"),
                Radius = 0.35f,
                Height = 1.1f
            },
            new CreatureDebugView
            {
                SpeciesKey = "hare",
                DisplayNameCs = "zajíc",
                Position = new Vector3(-2f, 0f, 5f),
                BodyYawRad = OrganismusMeshUtil.HeadingToGodotYawRad(CompassHeading8.West),
                Albedo = new Color("b8b0a8"),
                Radius = 0.22f,
                Height = 0.55f
            },
            new CreatureDebugView
            {
                SpeciesKey = "wolf",
                DisplayNameCs = "vlk",
                Position = new Vector3(7f, 0f, 2f),
                BodyYawRad = OrganismusMeshUtil.HeadingToGodotYawRad(CompassHeading8.South),
                Albedo = new Color("5c5f66"),
                Radius = 0.4f,
                Height = 1.15f
            },
            new CreatureDebugView
            {
                SpeciesKey = "human",
                DisplayNameCs = "člověk",
                Position = new Vector3(3f, 0f, -6f),
                BodyYawRad = OrganismusMeshUtil.HeadingToGodotYawRad(CompassHeading8.North),
                Albedo = new Color("6b8fbd"),
                Radius = 0.32f,
                Height = 1.5f
            },
            new CreatureDebugView
            {
                SpeciesKey = "goblin",
                DisplayNameCs = "skřet",
                Position = new Vector3(-5f, 0f, 7f),
                BodyYawRad = OrganismusMeshUtil.HeadingToGodotYawRad(CompassHeading8.SouthWest),
                Albedo = new Color("6a9e5c"),
                Radius = 0.28f,
                Height = 0.95f
            },
            // Doplněné směry East, SouthEast a NorthWest — vzorek pokrývá všech 8 směrů kompasu.
            new CreatureDebugView
            {
                SpeciesKey = "fox",
                DisplayNameCs = "liška",
                Position = new Vector3(-10f, 0f, -5f),
                BodyYawRad = OrganismusMeshUtil.HeadingToGodotYawRad(CompassHeading8.East),
                Albedo = new Color("e08a4b"),
                Radius = 0.26f,
                Height = 0.7f
            },
            new CreatureDebugView
            {
                SpeciesKey = "owl",
                DisplayNameCs = "sova",
                Position = new Vector3(-9f, 0f, 0f),
                BodyYawRad = OrganismusMeshUtil.HeadingToGodotYawRad(CompassHeading8.SouthEast),
                Albedo = new Color("9b8ac4"),
                Radius = 0.24f,
                Height = 0.6f
            },
            new CreatureDebugView
            {
                SpeciesKey = "bear",
                DisplayNameCs = "medvěd",
                Position = new Vector3(8f, 0f, -8f),
                BodyYawRad = OrganismusMeshUtil.HeadingToGodotYawRad(CompassHeading8.NorthWest),
                Albedo = new Color("7a5230"),
                Radius = 0.45f,
                Height = 1.3f
            }
        ];

        _senses =
        [
            SenseAt(_creatures[0], 14f, 35f, 8f, 11f, AttentionPhase.Calm, CompassHeading8.NorthEast),
            SenseAt(_creatures[1], 6f, 25f, 4f, 5f, AttentionPhase.Suspicious, CompassHeading8.West),
            SenseAt(_creatures[2], 18f, 45f, 12f, 15f, AttentionPhase.Detected, CompassHeading8.South),
            SenseAt(_creatures[3], 10f, 30f, 7f, 6f, AttentionPhase.Calm, CompassHeading8.North),
            SenseAt(_creatures[4], 8f, 40f, 5f, 9f, AttentionPhase.Suspicious, CompassHeading8.SouthWest),
            SenseAt(_creatures[5], 9f, 30f, 6f, 8f, AttentionPhase.Calm, CompassHeading8.East),
            SenseAt(_creatures[6], 7f, 35f, 5f, 4f, AttentionPhase.Suspicious, CompassHeading8.SouthEast),
            SenseAt(_creatures[7], 16f, 40f, 11f, 13f, AttentionPhase.Detected, CompassHeading8.NorthWest)
        ];
    }

    static OrganismSenseDebugView SenseAt(
        CreatureDebugView c,
        float visionRange,
        float visionHalfAngle,
        float hearing,
        float smell,
        AttentionPhase phase,
        CompassHeading8 heading) =>
        new()
        {
            Position = c.Position,
            VisionRange = visionRange,
            VisionHalfAngleDeg = visionHalfAngle,
            VisionYawRad = OrganismusMeshUtil.HeadingToGodotYawRad(heading),
            HearingRadius = hearing,
            SmellRadius = smell,
            Attention = phase,
            Heading = heading
        };

    public IReadOnlyList<CreatureDebugView> Creatures => _creatures;
    public IReadOnlyList<OrganismSenseDebugView> Senses => _senses;
}
