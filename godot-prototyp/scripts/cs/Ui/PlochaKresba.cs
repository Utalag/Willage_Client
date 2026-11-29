using Godot;
using Willage.Gen.Api.Ilustrace;
using Willage.Gen.Api.Konfigurator;

namespace WillagePrototyp.Ui;

/// <summary>
/// Knihovna UI (Gen-UI 10): rozvinutá plocha planety = obdélník v poměru X : Y s mřížkou bloků, žlutě počítaný svět (SvetMaxM), červeně začáteční blok,
/// malý blok se sloupcem a šipky na okrajích, které ukazují, že levý ↔ pravý a horní ↔ dolní okraj na sebe navazují (planeta je torus).
/// Geometrie je v čisté logice (<see cref="PlochaSchema"/>), tady se jen kreslí (_Draw) v tmavě zeleném stylu. Nezávisí na generovaném světě.
/// </summary>
[GlobalClass]
public partial class PlochaKresba : Control
{
    public double XM { get; private set; } = 31360;
    public double YM { get; private set; } = 15616;
    public double BlokM { get; private set; } = 128;
    public double SloupecM { get; private set; } = 128;
    public double SvetM { get; private set; } = 4096;
    public double StartX { get; private set; }
    public double StartY { get; private set; }
    /// <summary>Obdélník plochy v souřadnicích ovládacího prvku (poměr X : Y) a počty nakreslených čar a značek okrajů (testy).</summary>
    public Rect2 Obdelnik { get; private set; }
    public int CarX { get; private set; }
    public int CarY { get; private set; }
    public int Znacek { get; private set; }
    public int Car => CarX + CarY;

    const float OkrajVodor = 34, OkrajHore = 26, PasBloku = 64;
    static readonly Color Cyan = new(0.45f, 0.9f, 1f), Text = new(0.78f, 0.92f, 0.82f);

    public void Nastav(double xM, double yM, double blokM, double sloupecM, double svetM, double startX, double startY)
    {
        XM = xM; YM = yM; BlokM = blokM; SloupecM = sloupecM; SvetM = svetM; StartX = startX; StartY = startY;
        QueueRedraw();
    }

    public override void _Draw()
    {
        float sw = Size.X - 2 * OkrajVodor, sh = Size.Y - OkrajHore * 2 - PasBloku;
        var (ox, oy, ow, oh) = PlochaSchema.Vloz(XM, YM, sw, sh);
        var r = new Rect2(OkrajVodor + (float)ox, OkrajHore + (float)oy, (float)ow, (float)oh); Obdelnik = r;
        DrawRect(r, new Color(0.10f, 0.30f, 0.20f));
        Vector2 P(double u, double v) => r.Position + new Vector2((float)(u * r.Size.X), (float)(v * r.Size.Y));
        var carX = PlochaSchema.Cary(XM, BlokM); var carY = PlochaSchema.Cary(YM, BlokM); CarX = carX.Count; CarY = carY.Count;
        var cara = new Color(0.88f, 1f, 0.92f, 0.32f);
        foreach (var u in carX) DrawLine(P(u, 0), P(u, 1), cara, 1f);
        foreach (var v in carY) DrawLine(P(0, v), P(1, v), cara, 1f);
        var (su, sv) = PlochaSchema.PodilSveta(XM, YM, SvetM);
        var sv0 = new Rect2(r.Position, new Vector2((float)(su * r.Size.X), (float)(sv * r.Size.Y)));
        DrawRect(sv0, new Color(1f, 0.85f, 0.2f, 0.42f)); DrawRect(sv0, new Color(1f, 0.85f, 0.2f, 0.9f), false, 1.5f);
        var s = PlochaSchema.StartBlok(XM, YM, BlokM, StartX, StartY);
        var sr = new Rect2(P(s.X, s.Y), new Vector2(Mathf.Max(4, (float)(s.W * r.Size.X)), Mathf.Max(4, (float)(s.H * r.Size.Y))));
        DrawRect(sr, new Color(1f, 0.3f, 0.25f, 0.95f)); DrawCircle(sr.GetCenter(), 4f, new Color(1f, 0.3f, 0.25f));
        DrawRect(r, new Color(0.52f, 0.93f, 0.62f), false, 2f);
        KresliOkraje(r);
        var f = ThemeDB.FallbackFont;
        DrawString(f, new Vector2(r.Position.X, OkrajHore - 14), $"X: {FormatyUi.Cislo(PlochaSchema.Bloku(XM, BlokM))} bloků ({FormatyUi.Cislo(XM)} m)", HorizontalAlignment.Left, -1, 12, Text);
        DrawSetTransform(new Vector2(11, r.End.Y), -Mathf.Pi / 2); DrawString(f, Vector2.Zero, $"Y: {FormatyUi.Cislo(PlochaSchema.Bloku(YM, BlokM))} bloků", HorizontalAlignment.Left, -1, 12, Text); DrawSetTransform(Vector2.Zero);
        KresliBlok();
    }

    /// <summary>Značky navazování: stejně vysoko šipky ven z levého i pravého okraje, stejně daleko doprava šipky ven z horního i dolního okraje.</summary>
    void KresliOkraje(Rect2 r)
    {
        Znacek = 0; const float d = 11, h = 6;
        foreach (var z in PlochaSchema.ZnackyOkraju)
        {
            float y = r.Position.Y + (float)z * r.Size.Y, x = r.Position.X + (float)z * r.Size.X;
            DrawColoredPolygon(new[] { new Vector2(r.Position.X - d, y), new Vector2(r.Position.X - 1, y - h), new Vector2(r.Position.X - 1, y + h) }, Cyan);
            DrawColoredPolygon(new[] { new Vector2(r.End.X + d, y), new Vector2(r.End.X + 1, y - h), new Vector2(r.End.X + 1, y + h) }, Cyan);
            DrawColoredPolygon(new[] { new Vector2(x, r.Position.Y - d), new Vector2(x - h, r.Position.Y - 1), new Vector2(x + h, r.Position.Y - 1) }, Cyan);
            DrawColoredPolygon(new[] { new Vector2(x, r.End.Y + d), new Vector2(x - h, r.End.Y + 1), new Vector2(x + h, r.End.Y + 1) }, Cyan);
            Znacek += 4;
        }
        var f = ThemeDB.FallbackFont;
        DrawString(f, new Vector2(r.End.X - 170, r.End.Y + 24), "okraje navazují (torus)", HorizontalAlignment.Right, 170, 11, Cyan);
    }

    /// <summary>Malý izometrický blok vlevo dole: šířka = blok, výška = sloupec (v poměru, 0,2–3násobek šířky).</summary>
    void KresliBlok()
    {
        float e = 26, h = e * (float)Mathf.Clamp(SloupecM / Mathf.Max(BlokM, 1), 0.2, 3.0), x0 = 12, y0 = Size.Y - 18;
        var d = new Vector2(e * 0.5f, -e * 0.32f); var A = new Vector2(x0, y0); var B = A + new Vector2(e, 0); var up = new Vector2(0, -h);
        DrawColoredPolygon(new[] { A, B, B + up, A + up }, new Color(0.20f, 0.50f, 0.35f));
        DrawColoredPolygon(new[] { B, B + d, B + d + up, B + up }, new Color(0.13f, 0.36f, 0.25f));
        DrawColoredPolygon(new[] { A + up, B + up, B + d + up, A + d + up }, new Color(0.50f, 0.90f, 0.60f));
        var f = ThemeDB.FallbackFont;
        DrawString(f, new Vector2(x0 + e + d.X + 8, y0 - 4), $"blok {FormatyUi.Cislo(BlokM)} m", HorizontalAlignment.Left, -1, 12, Text);
        DrawString(f, new Vector2(x0 + e + d.X + 8, y0 - 20), $"sloupec (výška) {FormatyUi.Cislo(SloupecM)} m", HorizontalAlignment.Left, -1, 12, Text);
    }
}
