using System.Collections.Generic;
using System.Linq;
using Godot;
using Willage.Koncepty.Hra;

namespace WillagePrototyp.Koncepty.HraVegetace;

/// <summary>
/// Vykreslí rostliny z <see cref="VegetaceRozlozeni"/> jako MultiMesh (jeden na druh).
/// Připoj na uzel Node3D. Odkaz na Teren (TerenPlocha) vyplň v inspektoru.
/// </summary>
public partial class VegetaceVrstva : Node3D
{
    public const string ShaderCesta = "res://shaders/koncepty/hra_vegetace.gdshader";

    [Export] public NodePath TerenCesta { get; set; } = new("../Teren");
    [Export] public int Seed { get; set; } = 1;
    [Export] public bool Viditelna { get; set; } = true;

    public IReadOnlyList<Rostlina> Rostliny { get; private set; } = [];
    public TerenRovina? Teren { get; private set; }

    public override void _Ready() => Sestav();

    public void Skryt(bool skryt)
    {
        Visible = !skryt;
        Viditelna = !skryt;
    }

    public void Sestav()
    {
        var plocha = GetNodeOrNull<TerenPlocha>(TerenCesta);
        if (plocha is not null)
        {
            if (plocha.Model is null) plocha.Sestav();
            Teren = plocha.Model;
        }
        else
        {
            Teren = new TerenRovina();
            GD.PushWarning("VegetaceVrstva: Teren nenalezen, použiju výchozí rovinu 256×256 m.");
        }

        var p = new ParametryVegetace { Seed = Seed };
        Rostliny = VegetaceRozlozeni.Rozmist(Teren, p);
        Vykresli();
    }

    public int Pocet(DruhVegetace druh) => Rostliny.Count(r => r.Druh == druh);

    void Vykresli()
    {
        foreach (var c in GetChildren())
        {
            if (c is MultiMeshInstance3D) c.QueueFree();
        }
        Pridej(DruhVegetace.Listnac, VegetaceMeshe.Listnac());
        Pridej(DruhVegetace.Jehlicnan, VegetaceMeshe.Jehlicnan());
        Pridej(DruhVegetace.Ker, VegetaceMeshe.Ker());
        Pridej(DruhVegetace.Kvetiny, VegetaceMeshe.Kvetiny());
    }

    void Pridej(DruhVegetace druh, ArrayMesh mesh)
    {
        var seznam = Rostliny.Where(r => r.Druh == druh).ToList();
        if (seznam.Count == 0) return;
        var mm = new MultiMesh
        {
            TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
            Mesh = mesh,
            InstanceCount = seznam.Count,
        };
        for (int i = 0; i < seznam.Count; i++)
        {
            var r = seznam[i];
            var basis = Basis.Identity.Rotated(Vector3.Up, r.YawRad).Scaled(Vector3.One * r.Meritko);
            mm.SetInstanceTransform(i, new Transform3D(basis, new Vector3(r.X, r.Y, r.Z)));
        }
        var inst = new MultiMeshInstance3D
        {
            Name = druh.ToString(),
            Multimesh = mm,
            MaterialOverride = new ShaderMaterial { Shader = GD.Load<Shader>(ShaderCesta) },
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        };
        AddChild(inst);
    }
}
