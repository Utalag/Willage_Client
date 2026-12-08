using Godot;

namespace WillagePrototyp.Nastroje.Organismus;

/// <summary>Procedurální meshe pro debug vrstvy (kruhy, výseč kužele).</summary>
public static class OrganismusMeshUtil
{
    public static ArrayMesh MakeHorizontalDisc(float radius, int segments, float y = 0.02f)
    {
        var st = new SurfaceTool();
        st.Begin(Mesh.PrimitiveType.Triangles);
        st.SetColor(Colors.White);
        for (int i = 0; i < segments; i++)
        {
            float t0 = i / (float)segments * Mathf.Tau;
            float t1 = (i + 1) / (float)segments * Mathf.Tau;
            st.AddVertex(new Vector3(0, y, 0));
            st.AddVertex(new Vector3(Mathf.Cos(t0) * radius, y, Mathf.Sin(t0) * radius));
            st.AddVertex(new Vector3(Mathf.Cos(t1) * radius, y, Mathf.Sin(t1) * radius));
        }
        st.GenerateNormals();
        return st.Commit();
    }

    public static ArrayMesh MakeVisionSector(float range, float halfAngleDeg, int arcSegments, float y = 0.03f)
    {
        float half = Mathf.DegToRad(halfAngleDeg);
        var st = new SurfaceTool();
        st.Begin(Mesh.PrimitiveType.Triangles);
        st.SetColor(Colors.White);
        for (int i = 0; i < arcSegments; i++)
        {
            float a0 = -half + (i / (float)arcSegments) * (2f * half);
            float a1 = -half + ((i + 1) / (float)arcSegments) * (2f * half);
            Vector3 o = new(0, y, 0);
            // Místní 0° = +Z (sever M05); kladný úhel roste po směru hodin k +X (východ).
            Vector3 p0 = new(Mathf.Sin(a0) * range, y, Mathf.Cos(a0) * range);
            Vector3 p1 = new(Mathf.Sin(a1) * range, y, Mathf.Cos(a1) * range);
            st.AddVertex(o);
            st.AddVertex(p0);
            st.AddVertex(p1);
        }
        st.GenerateNormals();
        return st.Commit();
    }

    public static StandardMaterial3D MakeUnshaded(Color c, float alpha = 0.35f)
    {
        var m = new StandardMaterial3D
        {
            AlbedoColor = new Color(c.R, c.G, c.B, alpha),
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            CullMode = BaseMaterial3D.CullModeEnum.Disabled
        };
        return m;
    }

    /// <summary>
    /// Jednotkový směr v rovině XZ podle konvence M05: North = +Z, East = +X, South = −Z, West = −X.
    /// </summary>
    public static Vector3 HeadingToVector(CompassHeading8 h) => h switch
    {
        CompassHeading8.North => new Vector3(0, 0, 1),
        CompassHeading8.NorthEast => new Vector3(1, 0, 1).Normalized(),
        CompassHeading8.East => new Vector3(1, 0, 0),
        CompassHeading8.SouthEast => new Vector3(1, 0, -1).Normalized(),
        CompassHeading8.South => new Vector3(0, 0, -1),
        CompassHeading8.SouthWest => new Vector3(-1, 0, -1).Normalized(),
        CompassHeading8.West => new Vector3(-1, 0, 0),
        CompassHeading8.NorthWest => new Vector3(-1, 0, 1).Normalized(),
        _ => new Vector3(0, 0, 1)
    };

    /// <summary>
    /// Godot <c>Rotation.Y</c> pro daný směr. Úhel M05 roste po směru hodin (0 = +Z).
    /// Kladný <c>Rotation.Y</c> v Godotu otáčí +Z směrem k +X, což odpovídá směru hodinových
    /// ručiček v konvenci M05 (sever = +Z, východ = +X), proto je yaw = +úhel M05.
    /// Platí pro meshe, jejichž místní 0° směřuje +Z (výseč z <see cref="MakeVisionSector"/>).
    /// </summary>
    public static float HeadingToGodotYawRad(CompassHeading8 h) =>
        (int)h * (Mathf.Pi / 4f);

    /// <summary>
    /// Báze, která zarovná osu +Y (výchozí osa <see cref="CylinderMesh"/>) do vodorovného směru <paramref name="dir"/>.
    /// </summary>
    public static Basis BasisWithYAlong(Vector3 dir)
    {
        var d = dir.Normalized();
        // LookingAt směřuje −Z na cíl; nejdřív mapujeme +Y → −Z, pak na dir.
        return Basis.LookingAt(d, Vector3.Up) * new Basis(Vector3.Right, -Mathf.Pi / 2f);
    }

    public static Color AttentionColor(AttentionPhase phase) => phase switch
    {
        AttentionPhase.Calm => new Color("5cb85c"),
        AttentionPhase.Suspicious => new Color("f0ad4e"),
        AttentionPhase.Detected => new Color("d9534f"),
        _ => Colors.White
    };
}
