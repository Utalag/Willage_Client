using Willage.Gen.Api;
using Willage.Gen.Api.Dto;
using Willage.Sim.Prostor;

namespace Willage.Sim.Gen;

/// <summary>
/// <see cref="ITerenniPovrch"/> nad <see cref="IDotazySveta.Bod"/>. Souřadnice simulace (x, z) v metrech;
/// vodorovné <c>z</c> simulace mapuje na <c>Y</c> generátoru (GEO má svislé z jinde).
/// Volání fasády není vláknově bezpečné — volající řadí do fronty (jako WillageJadro); adaptér nezamyká.
/// </summary>
public sealed class TerenZGeneratoru : ITerenniPovrch
{
    /// <summary>Největší povolená souřadnice v metrech; dál by převod na Q16 (long, 2⁻¹⁶ m) přetekl. Planeta má desítky kilometrů.</summary>
    public const double MaxSouradniceM = 1e12;

    readonly IDotazySveta _dotazy;

    public TerenZGeneratoru(IDotazySveta dotazy)
    {
        ArgumentNullException.ThrowIfNull(dotazy);
        _dotazy = dotazy;
    }

    public BodPovrchu Bod(double x, double z)
    {
        if (!(Math.Abs(x) <= MaxSouradniceM)) throw new ArgumentOutOfRangeException(nameof(x), x, "souřadnice musí být konečná a v rozsahu ±" + MaxSouradniceM + " m");
        if (!(Math.Abs(z) <= MaxSouradniceM)) throw new ArgumentOutOfRangeException(nameof(z), z, "souřadnice musí být konečná a v rozsahu ±" + MaxSouradniceM + " m");
        var dto = _dotazy.Bod(SouradniceQ16.ZMetru(x, z));
        return new BodPovrchu(dto.PovrchM, dto.MaterialPovrchu, dto.More);
    }
}
