using Godot;
using Willage.Gen.Api.Ilustrace;

namespace WillagePrototyp.Ui;

/// <summary>
/// Knihovna UI (Gen-UI 10): kresba pevného referenčního torusu natáhnutého podle rozměru planety X × Y s mřížkou bloků a malým blokem se sloupcem.
/// Geometrie je v čisté logice (<see cref="TorusSchema"/>), tady se jen kreslí (_Draw) v tmavě zeleném stylu. Nezávisí na generovaném světě.
/// Žlutě je počítaný svět (SvetMaxM), červeně začáteční blok.
/// </summary>
[GlobalClass]
public partial class TorusKresba : Control
{
    public double XM { get; private set; } = 31360;
    public double YM { get; private set; } = 15616;
    public double BlokM { get; private set; } = 128;
    public double SloupecM { get; private set; } = 128;
    public double SvetM { get; private set; } = 4096;
    public double StartX { get; private set; }
    public double StartY { get; private set; }
    /// <summary>Kolik políček povrchu a čar mřížky se naposledy nakreslilo (testy).</summary>
    public int Policek { get; private set; }
    public int Car { get; private set; }

    public void Nastav(double xM, double yM, double blokM, double sloupecM, double svetM, double startX, double startY)
    {
        XM = xM; YM = yM; BlokM = blokM; SloupecM = sloupecM; SvetM = svetM; StartX = startX; StartY = startY;
        QueueRedraw();
    }

    static readonly Color Tmava = new(0.07f, 0.22f, 0.15f), Svetla = new(0.52f, 0.93f, 0.62f);

    public override void _Draw()
    {
        var stred = Size / 2; float meritko = Mathf.Min(Size.X * 0.48f, Size.Y * 0.47f);
        Vector2 P(BodTorusu b) => stred + new Vector2((float)b.Sx, (float)b.Sy) * meritko;
        Vector2[] Ctyri(PolickoTorusu q) => new[] { P(q.A), P(q.B), P(q.C), P(q.D) };

        var povrch = TorusSchema.Povrch(XM, YM); Policek = povrch.Count;
        foreach (var q in povrch)
        {
            var c = Tmava.Lerp(Svetla, (float)q.Stin); var v = Ctyri(q);
            DrawColoredPolygon(v, c); DrawPolyline(new[] { v[0], v[1], v[2], v[3], v[0] }, c, 1f);
        }
        Car = 0;
        foreach (var u in TorusSchema.Mrizka(XM, YM, BlokM, vzorku: 24))
            if (u.A.Predni && u.B.Predni) { DrawLine(P(u.A), P(u.B), new Color(0.88f, 1f, 0.92f, 0.45f), 1f); Car++; }
        var (su, sv) = TorusSchema.PodilSveta(XM, YM, SvetM);
        foreach (var q in TorusSchema.Oblast(XM, YM, 0, su, 0, sv, 16, 10)) DrawColoredPolygon(Ctyri(q), new Color(1f, 0.85f, 0.2f, 0.42f));
        double bu = BlokM / Mathf.Max(XM, 1), bv = BlokM / Mathf.Max(YM, 1);
        foreach (var q in TorusSchema.Oblast(XM, YM, StartX * bu, (StartX + 1) * bu, StartY * bv, (StartY + 1) * bv, 2, 2)) { var v = Ctyri(q); DrawColoredPolygon(v, new Color(1f, 0.3f, 0.25f, 0.95f)); DrawCircle((v[0] + v[2]) / 2, 3.5f, new Color(1f, 0.3f, 0.25f)); }
        KresliBlok();
    }

    /// <summary>Malý izometrický blok vlevo dole: šířka = blok, výška = sloupec (v poměru, 0,2–3násobek šířky).</summary>
    void KresliBlok()
    {
        float e = 30, h = e * (float)Mathf.Clamp(SloupecM / Mathf.Max(BlokM, 1), 0.2, 3.0), x0 = 12, y0 = Size.Y - 26;
        var d = new Vector2(e * 0.5f, -e * 0.32f); var A = new Vector2(x0, y0); var B = A + new Vector2(e, 0); var up = new Vector2(0, -h);
        DrawColoredPolygon(new[] { A, B, B + up, A + up }, new Color(0.20f, 0.50f, 0.35f));
        DrawColoredPolygon(new[] { B, B + d, B + d + up, B + up }, new Color(0.13f, 0.36f, 0.25f));
        DrawColoredPolygon(new[] { A + up, B + up, B + d + up, A + d + up }, new Color(0.50f, 0.90f, 0.60f));
        var f = ThemeDB.FallbackFont; var c = new Color(0.78f, 0.92f, 0.82f);
        DrawString(f, new Vector2(x0, y0 + 14), $"blok {Willage.Gen.Api.Konfigurator.FormatyUi.Cislo(BlokM)} m", HorizontalAlignment.Left, -1, 12, c);
        DrawString(f, new Vector2(x0 + e + d.X + 6, y0 - h / 2 + 4), $"sloupec {Willage.Gen.Api.Konfigurator.FormatyUi.Cislo(SloupecM)} m", HorizontalAlignment.Left, -1, 12, c);
    }
}
