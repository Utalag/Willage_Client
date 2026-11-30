using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Godot;
using Willage.Gen.Api.Ilustrace;

namespace WillagePrototyp.Ui;

/// <summary>
/// Knihovna UI (Gen-UI 10): obecný kreslič funkčního schématu (<see cref="SchemaPanel"/>): grafy x–y s osami v jednotkách, svislé/vodorovné čáry, pásma, body, rastr tříd (mapa) a vodorovné sloupce.
/// Jen vykresluje data, která spočítala třída schématu v Willage.Gen.Api (skutečný kód generátoru). Legenda je pod grafem (u mapy vpravo), aby šla ověřit v textu i na snímku.
/// </summary>
[GlobalClass]
public partial class SchemaPanelKresba : Control
{
    public SchemaPanel? Panel { get; private set; }
    public Rect2 Graf { get; private set; }
    /// <summary>Kolik grafických prvků se naposledy nakreslilo (série, čáry, pásma, body, sloupce, rastr) – testy.</summary>
    public int Prvku { get; private set; }
    public IReadOnlyList<string> Legenda { get; private set; } = Array.Empty<string>();

    const float Vlevo = 54, Vpravo = 12, Nahore = 6, Dole = 22, Radek = 16;
    static readonly Color Pozadi = new(0.06f, 0.17f, 0.12f), Mrizka = new(0.8f, 1f, 0.85f, 0.14f), Text = new(0.8f, 0.94f, 0.84f);
    static readonly CultureInfo Cs = CultureInfo.GetCultureInfo("cs-CZ");
    static string F(double x) => x.ToString("0.##", Cs);
    static Color B(uint rgb) => new(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f);

    public void Nastav(SchemaPanel p)
    {
        Panel = p;
        var l = new List<string>();
        foreach (var s in p.Serie) if (s.Legenda && s.Nazev != "") l.Add(s.Nazev);
        foreach (var s in p.Pasy) l.Add(s.Nazev);
        foreach (var s in p.Body) if (s.Nazev != "") l.Add(s.Nazev);
        if (p.Rastr is not null) l.AddRange(p.Rastr.Popisky.Where(x => x != ""));
        Legenda = l;
        int vyska = p.Vyska > 0 ? p.Vyska : 200;
        bool vpravo = p.Rastr is not null;
        int legRadku = vpravo ? 0 : (l.Count + 1) / 2;
        if (p.Druh == DruhPanelu.Sloupce) { vyska = 22 * Math.Max(1, p.Sloupce.Count) + 8; legRadku = 0; }
        CustomMinimumSize = new Vector2(440, vyska + (p.Druh == DruhPanelu.Sloupce ? 0 : Nahore + Dole) + legRadku * Radek + 4);
        QueueRedraw();
    }

    static double Krok(double rozsah, int cilu)
    {
        if (rozsah <= 0) return 1;
        double hrub = rozsah / cilu, mag = Math.Pow(10, Math.Floor(Math.Log10(hrub))), n = hrub / mag;
        return (n < 1.5 ? 1 : n < 3.5 ? 2 : n < 7.5 ? 5 : 10) * mag;
    }

    Texture2D? _rastrTex; // drží texturu rastru naživu do dalšího překreslení

    public override void _Draw()
    {
        DrawRect(new Rect2(Vector2.Zero, Size), Pozadi); Prvku = 0;
        if (Panel is null) return;
        if (Panel.Druh == DruhPanelu.Sloupce) KresliSloupce(Panel); else KresliXy(Panel);
    }

    void KresliSloupce(SchemaPanel p)
    {
        var f = ThemeDB.FallbackFont; const float popisek = 170, text = 150;
        float sirka = Size.X - popisek - text - 10; double mx = p.MaxSloupce > 0 ? p.MaxSloupce : Math.Max(1e-9, p.Sloupce.Select(s => Math.Max(s.Hodnota, s.Druha ?? 0)).DefaultIfEmpty(1).Max());
        Graf = new Rect2(popisek, 4, sirka, Size.Y - 8);
        for (int i = 0; i < p.Sloupce.Count; i++)
        {
            var s = p.Sloupce[i]; float y = 4 + i * 22;
            DrawString(f, new Vector2(4, y + 14), s.Popis, HorizontalAlignment.Left, popisek - 8, 12, Text);
            float w = (float)Math.Clamp(s.Hodnota / mx, 0, 1) * sirka;
            DrawRect(new Rect2(popisek, y + 2, Math.Max(w, 1), 16), B(s.Barva));
            if (s.Druha is double d) DrawRect(new Rect2(popisek, y + 2, Math.Max((float)Math.Clamp(d / mx, 0, 1) * sirka, 1), 16), new Color(1, 1, 1, 0.9f), false, 1.5f);
            DrawString(f, new Vector2(popisek + sirka + 6, y + 14), s.Text != "" ? s.Text : F(s.Hodnota), HorizontalAlignment.Left, text, 11, Text);
            Prvku++;
        }
    }

    void KresliXy(SchemaPanel p)
    {
        var f = ThemeDB.FallbackFont;
        int legRadku = p.Rastr is not null ? 0 : (Legenda.Count + 1) / 2;
        float legPrava = p.Rastr is not null ? 150 : 0;
        var plocha = new Rect2(Vlevo, Nahore, Mathf.Max(Size.X - Vlevo - Vpravo - legPrava, 50), Mathf.Max(Size.Y - Nahore - Dole - legRadku * Radek - 4, 50));
        if (p.StejneMeritko) { float s = Mathf.Min(plocha.Size.X, plocha.Size.Y); plocha = new Rect2(plocha.Position, new Vector2(s, s)); }
        Graf = plocha;
        double x0 = p.X0, x1 = p.X1 > p.X0 ? p.X1 : p.X0 + 1, y0 = p.Y0, y1 = p.Y1 > p.Y0 ? p.Y1 : p.Y0 + 1;
        float X(double m) => plocha.Position.X + (float)((m - x0) / (x1 - x0) * plocha.Size.X);
        float Y(double m) => plocha.End.Y - (float)((m - y0) / (y1 - y0) * plocha.Size.Y);
        double kx = Krok(x1 - x0, 8), ky = Krok(y1 - y0, 5);
        if (p.Rastr is not null)
        {
            var r = p.Rastr; var data = new byte[r.Sirka * r.Vyska * 4];
            for (int i = 0; i < r.Tridy.Length; i++)
            {
                var c = B(r.Paleta[Math.Min(r.Tridy[i], r.Paleta.Length - 1)]); data[i * 4] = (byte)(c.R * 255); data[i * 4 + 1] = (byte)(c.G * 255); data[i * 4 + 2] = (byte)(c.B * 255); data[i * 4 + 3] = 255;
            }
            var img = Image.CreateFromData(r.Sirka, r.Vyska, false, Image.Format.Rgba8, data);
            _rastrTex = ImageTexture.CreateFromImage(img); DrawTextureRect(_rastrTex, plocha, false); Prvku++;
        }
        for (double x = Math.Ceiling(x0 / kx) * kx; x <= x1 + 1e-9; x += kx)
        {
            DrawLine(new Vector2(X(x), plocha.Position.Y), new Vector2(X(x), plocha.End.Y), Mrizka, 1f);
            DrawString(f, new Vector2(X(x) - 24, plocha.End.Y + 13), F(x), HorizontalAlignment.Center, 48, 11, Text);
        }
        for (double y = Math.Ceiling(y0 / ky) * ky; y <= y1 + 1e-9; y += ky)
        {
            DrawLine(new Vector2(plocha.Position.X, Y(y)), new Vector2(plocha.End.X, Y(y)), Mrizka, 1f);
            DrawString(f, new Vector2(plocha.Position.X - 50, Y(y) + 4), F(y), HorizontalAlignment.Right, 46, 11, Text);
        }
        DrawRect(plocha, new Color(1, 1, 1, 0.3f), false, 1f);
        DrawString(f, new Vector2(plocha.End.X - 300, plocha.End.Y - 4 - 0), p.OsaX, HorizontalAlignment.Right, 296, 10, new Color(Text, 0.7f));
        DrawString(f, new Vector2(plocha.Position.X + 4, plocha.Position.Y + 11), p.OsaY, HorizontalAlignment.Left, 300, 10, new Color(Text, 0.7f));
        foreach (var s in p.Pasy)
        {
            var pts = new List<Vector2>(); for (int i = 0; i < s.X.Length; i++) pts.Add(new Vector2(X(s.X[i]), Y(s.YHorni[i])));
            for (int i = s.X.Length - 1; i >= 0; i--) pts.Add(new Vector2(X(s.X[i]), Y(s.YDolni[i])));
            var c = B(s.Barva); c.A = 0.55f;
            try { DrawColoredPolygon(pts.ToArray(), c); } catch { /* neplatný polygon (samoprotínání) */ }
            Prvku++;
        }
        foreach (var s in p.Serie)
        {
            var c = B(s.Barva);
            // NaN/nekonečno = mezera v čáře (např. 7c bez doplňování, tlaková výška mimo dosah)
            var beh = new List<Vector2>();
            void Vykresli()
            {
                if (beh.Count > 1)
                {
                    var pts = beh.ToArray();
                    if (s.Caskovana) { for (int i = 0; i + 1 < pts.Length; i += 6) DrawPolyline(pts[i..Math.Min(i + 4, pts.Length)], c, s.Tloustka, true); }
                    else DrawPolyline(pts, c, s.Tloustka, true);
                }
                beh.Clear();
            }
            for (int i = 0; i < s.X.Length; i++)
            {
                if (!double.IsFinite(s.Y[i]) || !double.IsFinite(s.X[i])) { Vykresli(); continue; }
                beh.Add(new Vector2(X(s.X[i]), Mathf.Clamp(Y(s.Y[i]), plocha.Position.Y - 2, plocha.End.Y + 2)));
            }
            Vykresli();
            Prvku++;
        }
        foreach (var c in p.Cary)
        {
            var col = B(c.Barva); Vector2 a, b;
            if (c.Svisla) { a = new Vector2(X(c.Hodnota), plocha.Position.Y); b = new Vector2(X(c.Hodnota), plocha.End.Y); } else { a = new Vector2(plocha.Position.X, Y(c.Hodnota)); b = new Vector2(plocha.End.X, Y(c.Hodnota)); }
            if (c.Hodnota < (c.Svisla ? x0 : y0) - 1e-9 || c.Hodnota > (c.Svisla ? x1 : y1) + 1e-9) continue;
            if (c.Caskovana) DrawDashedLine(a, b, col, 1.5f, 5f); else DrawLine(a, b, col, 1.5f);
            if (c.Popis != "") DrawString(f, c.Svisla ? a + new Vector2(3, 24) : b + new Vector2(-4 - 240, -3), c.Popis, c.Svisla ? HorizontalAlignment.Left : HorizontalAlignment.Right, 240, 10, col);
            Prvku++;
        }
        foreach (var b in p.Body)
        {
            var pos = new Vector2(X(b.X), Y(b.Y)); DrawCircle(pos, b.Polomer, B(b.Barva)); if (b.Nazev != "") DrawString(f, pos + new Vector2(6, -4), b.Nazev, HorizontalAlignment.Left, 200, 10, B(b.Barva)); Prvku++;
        }
        // legenda
        float ly = plocha.End.Y + Dole + 2;
        if (p.Rastr is not null)
        {
            float yy = plocha.Position.Y + 2;
            for (int i = 0; i < p.Rastr.Popisky.Length; i++)
            {
                if (p.Rastr.Popisky[i] == "") continue;
                DrawRect(new Rect2(plocha.End.X + 8, yy + 2, 10, 10), B(p.Rastr.Paleta[i])); DrawString(f, new Vector2(plocha.End.X + 22, yy + 11), p.Rastr.Popisky[i], HorizontalAlignment.Left, legPrava - 26, 10, Text); yy += 15;
            }
        }
        else
        {
            int i = 0;
            void Polozka(string nazev, uint barva)
            {
                float lx = 8 + (i % 2) * (Size.X / 2); float yy = ly + (i / 2) * Radek; i++;
                DrawRect(new Rect2(lx, yy + 4, 14, 3), B(barva)); DrawString(f, new Vector2(lx + 20, yy + 11), nazev, HorizontalAlignment.Left, Size.X / 2 - 28, 10, Text);
            }
            foreach (var s in p.Serie) if (s.Legenda && s.Nazev != "") Polozka(s.Nazev, s.Barva);
            foreach (var s in p.Pasy) Polozka(s.Nazev, s.Barva);
            foreach (var s in p.Body) if (s.Nazev != "") Polozka(s.Nazev, s.Barva);
        }
    }
}
