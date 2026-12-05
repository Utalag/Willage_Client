namespace Willage.Sim.Profily;

/// <summary>Profil druhu načtený z JSON; po načtení neměnný.</summary>
public sealed record ProfilDruhu
{
    public required string Druh { get; init; }
    public double PolomerHledaniM { get; init; }
    public double PolovicniVzdalenostM { get; init; }
    public double Hystereze { get; init; }
    public double PrahSpechu { get; init; }
    public double PrahPrilezitosti { get; init; }
    public double PrahZahozeni { get; init; }
    public double KratkaVecMaxS { get; init; }
    public string ReakceOhrozeni { get; init; } = "utikat";
    public double VahaOhrozeni { get; init; }
    public IReadOnlyList<string> Whitelist { get; init; } = Array.Empty<string>();
    public IReadOnlyList<string> Blacklist { get; init; } = Array.Empty<string>();
    public IReadOnlyList<PravidloCinnosti> Cinnosti { get; init; } = Array.Empty<PravidloCinnosti>();
    public IReadOnlyList<PravidloZajmu> Zajmy { get; init; } = Array.Empty<PravidloZajmu>();
}