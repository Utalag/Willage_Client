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
    readonly IDotazySveta _dotazy;

    public TerenZGeneratoru(IDotazySveta dotazy)
    {
        ArgumentNullException.ThrowIfNull(dotazy);
        _dotazy = dotazy;
    }

    public BodPovrchu Bod(double x, double z)
    {
        if (!double.IsFinite(x) || !double.IsFinite(z))
            throw new ArgumentOutOfRangeException();
        var dto = _dotazy.Bod(SouradniceQ16.ZMetru(x, z));
        return new BodPovrchu(dto.PovrchM, dto.MaterialPovrchu, dto.More);
    }
}