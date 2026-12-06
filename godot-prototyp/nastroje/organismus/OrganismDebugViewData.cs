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

/// <summary>Osm směrů kompasu (2D vodorovná rovina, sever = −Z ve scéně).</summary>
public enum CompassHeading8
{
    North,
    NorthEast,
    East,
    SouthEast,
    South,
    SouthWest,
    West,
    NorthWest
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

/// <summary>Pevná ukázková data pro ladění scény před napojením simulace.</summary>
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
                BodyYawRad = 0.4f,
                Albedo = new Color("c9a66b"),
                Radius = 0.35f,
                Height = 1.1f
            },
            new CreatureDebugView
            {
                SpeciesKey = "hare",
                DisplayNameCs = "zajíc",
                Position = new Vector3(-2f, 0f, 5f),
                BodyYawRad = -1.2f,
                Albedo = new Color("b8b0a8"),
                Radius = 0.22f,
                Height = 0.55f
            },
            new CreatureDebugView
            {
                SpeciesKey = "wolf",
                DisplayNameCs = "vlk",
                Position = new Vector3(7f, 0f, 2f),
                BodyYawRad = 2.1f,
                Albedo = new Color("5c5f66"),
                Radius = 0.4f,
                Height = 1.15f
            },
            new CreatureDebugView
            {
                SpeciesKey = "human",
                DisplayNameCs = "člověk",
                Position = new Vector3(3f, 0f, -6f),
                BodyYawRad = 0.9f,
                Albedo = new Color("6b8fbd"),
                Radius = 0.32f,
                Height = 1.5f
            },
            new CreatureDebugView
            {
                SpeciesKey = "goblin",
                DisplayNameCs = "skřet",
                Position = new Vector3(-5f, 0f, 7f),
                BodyYawRad = -0.5f,
                Albedo = new Color("6a9e5c"),
                Radius = 0.28f,
                Height = 0.95f
            }
        ];

        _senses =
        [
            SenseAt(_creatures[0], 14f, 35f, 8f, 11f, AttentionPhase.Calm, CompassHeading8.NorthEast),
            SenseAt(_creatures[1], 6f, 25f, 4f, 5f, AttentionPhase.Suspicious, CompassHeading8.West),
            SenseAt(_creatures[2], 18f, 45f, 12f, 15f, AttentionPhase.Detected, CompassHeading8.South),
            SenseAt(_creatures[3], 10f, 30f, 7f, 6f, AttentionPhase.Calm, CompassHeading8.North),
            SenseAt(_creatures[4], 8f, 40f, 5f, 9f, AttentionPhase.Suspicious, CompassHeading8.SouthWest)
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
            VisionYawRad = c.BodyYawRad,
            HearingRadius = hearing,
            SmellRadius = smell,
            Attention = phase,
            Heading = heading
        };

    public IReadOnlyList<CreatureDebugView> Creatures => _creatures;
    public IReadOnlyList<OrganismSenseDebugView> Senses => _senses;
}