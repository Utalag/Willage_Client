using System;
using System.Collections.Generic;
using System.Globalization;
using Godot;
using Willage.Gen.Api.Ilustrace;

namespace WillagePrototyp.Ui;

/// <summary>
/// Knihovna UI (Gen-UI 10): funkční 2D řez kuželem sopky v metrech. Kreslí hotová data z <see cref="SopkaRez"/> (skutečný Sopky.Kuzel a SvetFn.Smin, referenční místo, ne generovaný svět):
/// vyplněný rozsah mezi křivkou min a max výšky, kráter, přímku stropu sklonu z úpatí, vodorovný strop povrchu (SloupecM − SopkaRezervaM) a výsledný povrch po měkkém stropu. Funkčnost před vzhledem: osy, mřížka, popisky.
/// </summary>
[GlobalClass]
public partial class SopkaRezKresba : Control
{
    public SopkaRezVysledek? Vysledek { get; private set; }
    /// <summary>Plocha grafu v souřadnicích ovládacího prvku a rozsahy os (testy).</summary>
    public Rect2 Graf { get; private set; }
    public double XMin { get; private set; }
    public double XMax { get; private set; }
    public double YMin { get; private set; }
    public double YMax { get; private set; }
    /// <summary>Kolikrát je svislé měřítko větší než vodorovné (osy mají různé měřítko).</summary>
    public double Prevyseni { get; private set; } = 1;
    public int Vrstev { get; private set; }

    const float Vlevo = 50, Vpravo = 12, Nahore = 12, Dole = 150;
    static readonly Color Pozadi = new(0.06f, 0.17f, 0.12f), Mrizka = new(0.8f, 1f, 0.85f, 0.14f), Text = new(0.8f, 0.94f, 0.84f), Zem = new(0.30f, 0.24f, 0.16f), Min = new(1f, 0.88f, 0.4f), Max = new(1f, 0.55f, 0.22f),
        Povrch = new(0.95f, 1f, 0.97f), Sklon = new(1f, 0.35f, 0.3f), Strop = new(0.45f, 0.9f, 1f), Sloupec = new(0.7f, 0.7f, 0.7f), Vrchol = new(0.7f, 1f, 0.4f);
    static readonly CultureInfo Cs = CultureInfo.GetCultureInfo("cs-CZ");
    static string F(double x) => x.ToString("0.#", Cs);

    public void Nastav(SopkaRezVysledek v) { Vysledek = v; QueueRedraw(); }

    static double Krok(double rozsah, int cilu)
    {
        double hrub = rozsah / cilu, mag = Math.Pow(10, Math.Floor(Math.Log10(hrub))), n = hrub / mag;
        return (n < 1.5 ? 1 : n < 3.5 ? 2 : n < 7.5 ? 5 : 10) * mag;
    }

    public override void _Draw()
    {
        var f = ThemeDB.FallbackFont; Vrstev = 0;
        var graf = new Rect2(Vlevo, Nahore, Mathf.Max(Size.X - Vlevo - Vpravo, 50), Mathf.Max(Size.Y - Nahore - Dole, 50)); Graf = graf;
        DrawRect(new Rect2(Vector2.Zero, Size), Pozadi);
        if (Vysledek is null) return;
        var v = Vysledek; int n = v.R.Length;
        XMin = v.R[0]; XMax = v.R[^1];
        double vrch = Math.Max(v.SloupecM, Math.Max(v.OkoliM + v.Max.Hef, v.OkoliM + v.Min.Hef));
        YMin = v.OkoliM - Math.Max(6, (vrch - v.OkoliM) * 0.12); YMax = vrch + Math.Max(3, (vrch - v.OkoliM) * 0.06);
        float X(double m) => graf.Position.X + (float)((m - XMin) / (XMax - XMin) * graf.Size.X);
        float Y(double m) => graf.End.Y - (float)((m - YMin) / (YMax - YMin) * graf.Size.Y);
        Prevyseni = (graf.Size.Y / (YMax - YMin)) / (graf.Size.X / (XMax - XMin));
        // mřížka a osy v metrech
        double kx = Krok(XMax - XMin, 8), ky = Krok(YMax - YMin, 6);
        for (double x = Math.Ceiling(XMin / kx) * kx; x <= XMax + 1e-9; x += kx)
        {
            DrawLine(new Vector2(X(x), graf.Position.Y), new Vector2(X(x), graf.End.Y), Mrizka, 1f);
            DrawString(f, new Vector2(X(x) - 20, graf.End.Y + 14), F(x), HorizontalAlignment.Center, 40, 11, Text);
        }
        for (double y = Math.Ceiling(YMin / ky) * ky; y <= YMax + 1e-9; y += ky)
        {
            DrawLine(new Vector2(graf.Position.X, Y(y)), new Vector2(graf.End.X, Y(y)), Mrizka, 1f);
            DrawString(f, new Vector2(graf.Position.X - 46, Y(y) + 4), F(y), HorizontalAlignment.Right, 42, 11, Text);
        }
        // okolí (země)
        DrawRect(new Rect2(graf.Position.X, Y(v.OkoliM), graf.Size.X, graf.End.Y - Y(v.OkoliM)), Zem);
        // vyplněný rozsah mezi křivkou min a max (svislé proužky po vzorcích)
        float dx = (float)(graf.Size.X / (n - 1)) + 0.6f;
        for (int i = 0; i < n; i++)
        {
            float a = Y(v.OkoliM + v.Min.Kuzel[i]), b = Y(v.OkoliM + v.Max.Kuzel[i]);
            if (a - b > 0.2f) DrawRect(new Rect2(X(v.R[i]) - dx / 2, b, dx, a - b), new Color(0.50f, 0.32f, 0.16f));
        }
        Vrstev++;
        // strop sklonu: z úpatí největšího kužele přímka se sklonem tan(SopkaStropDeg) dovnitř
        if (v.Max.Vejde)
        {
            foreach (int s in new[] { -1, 1 })
            {
                double xz = s * v.Max.R, dxm = Math.Min(v.Max.R, (YMax - v.OkoliM) / v.TanStropSklonu);
                DrawDashedLine(new Vector2(X(xz), Y(v.OkoliM)), new Vector2(X(xz - s * dxm), Y(v.OkoliM + dxm * v.TanStropSklonu)), Sklon, 1.5f, 5f);
            }
            Vrstev++;
        }
        // vodorovné čáry: horní okraj sloupce, strop povrchu, nejvyšší možný vrchol, okolí
        void Vodorovna(double m, Color c, string popis, bool plna = false, float tl = 1.5f)
        {
            if (plna) DrawLine(new Vector2(graf.Position.X, Y(m)), new Vector2(graf.End.X, Y(m)), c, tl);
            else DrawDashedLine(new Vector2(graf.Position.X, Y(m)), new Vector2(graf.End.X, Y(m)), c, tl, 6f);
            DrawString(f, new Vector2(graf.Position.X + 4, Y(m) - 3), popis, HorizontalAlignment.Left, -1, 11, c);
        }
        Vodorovna(v.SloupecM, Sloupec, $"okraj sloupce {F(v.SloupecM)} m");
        double rezBiom = v.RezervaBiomuM; double vrchol = v.StropPovrchuM - rezBiom;
        Vodorovna(v.StropPovrchuM, Strop, $"strop povrchu {F(v.StropPovrchuM)} m");
        if (vrchol > v.OkoliM) DrawString(f, new Vector2(graf.End.X - 6 - 330, Y(vrchol) + 13), $"nejvyšší vrchol {F(vrchol)} m", HorizontalAlignment.Right, 330, 11, Vrchol);
        if (vrchol > v.OkoliM) DrawDashedLine(new Vector2(graf.Position.X, Y(vrchol)), new Vector2(graf.End.X, Y(vrchol)), Vrchol, 1f, 3f);
        Vodorovna(v.OkoliM, Text, $"okolí {F(v.OkoliM)} m", true, 1f);
        Vrstev++;
        // křivky: kužel min a max (okolí + Sopky.Kuzel), výsledný povrch po měkkém stropu
        void Krivka(double[] h, Color c, float tl, bool pricist)
        {
            var body = new Vector2[n];
            for (int i = 0; i < n; i++) body[i] = new Vector2(X(v.R[i]), Y(pricist ? v.OkoliM + h[i] : h[i]));
            DrawPolyline(body, c, tl, true);
        }
        Krivka(v.Min.Kuzel, Min, 2f, true); Krivka(v.Max.Kuzel, Max, 2.5f, true);
        Krivka(v.Min.Povrch, Povrch, 1f, false); Krivka(v.Max.Povrch, Povrch, 1f, false);
        Vrstev++;
        // kráter: popisky poloměru a hloubky
        if (v.Max.Vejde)
        {
            float cy = Y(v.OkoliM + v.Max.Kuzel[n / 2]);
            float yk = Y(v.OkoliM + v.Max.Hef) - 6;
            DrawLine(new Vector2(X(-v.Max.Rc), yk), new Vector2(X(v.Max.Rc), yk), Max, 1.5f);
            DrawLine(new Vector2(X(-v.Max.Rc), yk - 3), new Vector2(X(-v.Max.Rc), yk + 3), Max, 1.5f); DrawLine(new Vector2(X(v.Max.Rc), yk - 3), new Vector2(X(v.Max.Rc), yk + 3), Max, 1.5f);
            DrawCircle(new Vector2(X(0), cy), 2.5f, Max);
        }
        DrawRect(graf, new Color(0.52f, 0.93f, 0.62f), false, 1.5f);
        // názvy os, přev., legenda
        DrawString(f, new Vector2(graf.Position.X, graf.End.Y + 30), "vzdálenost od středu sopky (m)", HorizontalAlignment.Center, graf.Size.X, 12, Text);
        DrawSetTransform(new Vector2(12, graf.GetCenter().Y + 60), -Mathf.Pi / 2); DrawString(f, Vector2.Zero, "výška sloupce (m)", HorizontalAlignment.Left, 120, 12, Text); DrawSetTransform(Vector2.Zero);
        float ly = graf.End.Y + 42, lx = graf.Position.X; int radek = 0;
        void Polozka(Color c, string t, bool caskovana = false)
        {
            float y0 = ly + radek++ * 15;
            if (caskovana) DrawDashedLine(new Vector2(lx, y0 + 6), new Vector2(lx + 22, y0 + 6), c, 2f, 4f); else DrawLine(new Vector2(lx, y0 + 6), new Vector2(lx + 22, y0 + 6), c, 2.5f);
            DrawString(f, new Vector2(lx + 28, y0 + 11), t, HorizontalAlignment.Left, graf.Size.X - 28, 11, Text);
        }
        Polozka(Min, $"kužel s nejmenší výškou: {F(v.Min.Hef)} m"); Polozka(Max, $"kužel s největší výškou: {F(v.Max.Hef)} m, kráter ⌀ {F(2 * v.Max.Rc)} m (závorka)");
        Polozka(Povrch, "povrch po měkkém stropu (SvetFn.Smin)"); Polozka(new Color(0.50f, 0.32f, 0.16f), "rozsah výšek mezi nejmenší a největší");
        Polozka(Sklon, $"strop sklonu {F(Math.Atan(v.TanStropSklonu) * 180 / Math.PI)} ° (z úpatí)", true); Polozka(Strop, "strop povrchu = sloupec − rezerva", true);
        DrawString(f, new Vector2(lx, ly + radek * 15 + 11), $"svislé měřítko {F(Prevyseni)}× větší než vodorovné", HorizontalAlignment.Left, graf.Size.X, 10, new Color(Text, 0.7f));
    }
}
