using Willage.Gen.Svet;

namespace Willage.Gen.Api.Ilustrace;

/// <summary>Vstup referenčního řezu sopkou = tvarové parametry bloku M1 Sopky (výchozí hodnoty = ParametrySveta).</summary>
public sealed record SopkaVstup(
    double VyskaMinM = 20, double VyskaMaxM = 40, double SklonDeg = 17, double Gamma = 1.5, double StropDeg = 35,
    double KraterRPodil = 0.12, double KraterHloubkaPodil = 0.25, double RezervaM = 5, double HladkostM = 2, double SloupecM = 128);

/// <summary>Jeden profil kužele (výška min nebo max): skutečné veličiny z <see cref="Sopka"/> a výšky podél řezu.</summary>
public sealed record SopkaProfil(double Hef, double Vyska, double R, double Rc, double D, double Gamma, bool OrezanoStropem, double[] Kuzel, double[] Povrch, double MaxSklonDeg, bool Vejde = true, double GammaZadano = 0);

/// <summary>Výsledek řezu: souřadnice r v metrech (−X … +X od středu), obě křivky, strop povrchu a čára stropu sklonu.</summary>
public sealed record SopkaRezVysledek(double[] R, SopkaProfil Min, SopkaProfil Max, double OkoliM, double StropPovrchuM, double SloupecM, double TanStropSklonu, double TanReliefu, double RezervaBiomuM);

/// <summary>
/// Gen-UI 10 (M1 Sopky): referenční 2D řez kuželem sopky. NEPOČÍTÁ vlastní aproximaci: sestaví skutečnou třídu <see cref="Sopky"/> (konstruktor počítá hef, rz, rc, gamma, kráter se stropem sklonu a rezervou)
/// na pevném referenčním místě (rovné okolí ve výšce <c>NeutralM = SloupecM/2</c>, výchozí tabulka biomů, pevný seed) a výšku čte z <see cref="Sopky.Kuzel"/>;
/// měkký strop je <see cref="SvetFn.Smin(double, double, double)"/>. Nezávisí na generovaném světě ani na presetu typu planety.
/// </summary>
public static class SopkaRez
{
    public const long ReferencniSeed = 49;
    const double SvetM = 4096;
    static readonly Lazy<Relief> _relief = new(() => new Relief(new ParametrySveta(), ReferencniSeed));

    /// <summary>Ošetří nesmyslné hodnoty z editorů (záporné výšky, sklon mimo 1–80 °, rezerva větší než sloupec …), aby řez nikdy nespadl.</summary>
    public static SopkaVstup Ocisti(SopkaVstup v) => v with
    {
        VyskaMinM = Math.Max(v.VyskaMinM, 1), VyskaMaxM = Math.Max(v.VyskaMaxM, 1), SklonDeg = Math.Clamp(v.SklonDeg, 1, 80), Gamma = Math.Clamp(v.Gamma, 0.2, 6), StropDeg = Math.Clamp(v.StropDeg, 12, 85),
        KraterRPodil = Math.Clamp(v.KraterRPodil, 0, 0.9), KraterHloubkaPodil = Math.Clamp(v.KraterHloubkaPodil, 0, 1), RezervaM = Math.Clamp(v.RezervaM, 0, v.SloupecM), HladkostM = Math.Max(v.HladkostM, 0.05), SloupecM = Math.Max(v.SloupecM, 16),
    };

    /// <summary>Spočítá obě křivky (min a max výška) na <paramref name="body"/> bodech mezi −rozsah a +rozsah (rozsah = 1,15 × největší poloměr, aspoň 60 m).</summary>
    public static SopkaRezVysledek Spocti(SopkaVstup v, int body = 241)
    {
        v = Ocisti(v);
        double okoli = v.SloupecM * 0.5, strop = v.SloupecM - v.RezervaM;
        var rel = _relief.Value;
        Sopky Sestav(double vyska)
        {
            var p = new ParametrySveta
            {
                SvetMaxM = SvetM, SloupecM = v.SloupecM, Sopek = 1, SopkaVyskaMinM = vyska, SopkaVyskaMaxM = vyska, SopkaSklonDeg = v.SklonDeg, SopkaGamma = v.Gamma,
                SopkaStropDeg = v.StropDeg, KraterRPodil = v.KraterRPodil, KraterHloubkaPodil = v.KraterHloubkaPodil, SopkaRezervaM = v.RezervaM, StropPovrchuHladkostM = v.HladkostM,
            };
            var h = new HashSveta(ReferencniSeed);
            return new Sopky(p, h, new MapaBiomu(p, h, SvetM), (x, y, w) => okoli, rel, SvetM, strop);
        }
        var smin = Sestav(v.VyskaMinM); var smax = Sestav(v.VyskaMaxM);
        double rozsah = Math.Max(1.15 * Math.Max(smin.Seznam[0].R, smax.Seznam[0].R), 60);
        body = Math.Max(body, 3) | 1;
        var r = new double[body];
        for (int i = 0; i < body; i++) r[i] = -rozsah + 2 * rozsah * i / (body - 1);
        SopkaProfil Vzorky(Sopky sopky, double vyska)
        {
            var s = sopky.Seznam[0];
            var k = new double[body]; var pov = new double[body]; double maxSklon = 0;
            if (s.H <= 0.01)   // sopka se pod strop nevejde (příliš velká rezerva): bez kužele
            {
                for (int i = 0; i < body; i++) pov[i] = SvetFn.Smin(okoli, strop, v.HladkostM);
                return new SopkaProfil(0, vyska, 0, 0, 0, s.Gamma, true, k, pov, 0, false, v.Gamma);
            }
            for (int i = 0; i < body; i++) { k[i] = sopky.Kuzel(0, Math.Abs(r[i])); pov[i] = SvetFn.Smin(okoli + k[i], strop, v.HladkostM); }
            for (int i = 1; i < body; i++) maxSklon = Math.Max(maxSklon, Math.Abs(k[i] - k[i - 1]) / (r[i] - r[i - 1]));
            return new SopkaProfil(s.H, vyska, s.R, s.Rc, s.D, s.Gamma, s.H < vyska - 1e-9, k, pov, Math.Atan(maxSklon) * 180 / Math.PI, true, v.Gamma);
        }
        return new SopkaRezVysledek(r, Vzorky(smin, v.VyskaMinM), Vzorky(smax, v.VyskaMaxM), okoli, strop, v.SloupecM, Math.Tan(v.StropDeg * Math.PI / 180), rel.TanStrop[MapaBiomu.Sopecna], 2 * rel.Amp[MapaBiomu.Sopecna] + 0.5);
    }

    /// <summary>Textový souhrn pod řezem (poloměry, využití stropu, největší sklon).</summary>
    public static string[] Souhrn(SopkaRezVysledek r)
    {
        string F(double x) => x.ToString("0.#", System.Globalization.CultureInfo.GetCultureInfo("cs-CZ"));
        string Pr(string n, SopkaProfil p) => $"{n}: zadáno {F(p.Vyska)} m, skutečně {F(p.Hef)} m{(p.OrezanoStropem ? " (omezeno stropem)" : "")}, poloměr {F(p.R)} m, kráter {F(p.Rc)} m / hloubka {F(p.D)} m, γ {F(p.Gamma)}{(Math.Abs(p.Gamma - p.GammaZadano) > 0.005 ? $" (zadáno {F(p.GammaZadano)}, omezil to strop sklonu)" : "")}, nejstrmější svah {F(p.MaxSklonDeg)} °";
        return new[] { Pr("Min", r.Min), Pr("Max", r.Max), $"Okolí {F(r.OkoliM)} m, strop povrchu {F(r.StropPovrchuM)} m (sloupec {F(r.SloupecM)} m), rezerva sopečného reliéfu {F(r.RezervaBiomuM)} m" };
    }
}
