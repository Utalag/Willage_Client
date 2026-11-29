using Willage.Gen.Svet;

namespace Willage.Gen.Api.Ilustrace;

/// <summary>Vstup referenčního řezu sopkou = tvarové parametry bloku M1 Sopky (výchozí hodnoty = ParametrySveta).</summary>
public sealed record SopkaVstup(
    double VyskaMinM = 20, double VyskaMaxM = 40, double SklonDeg = 17, double Gamma = 1.5, double StropDeg = 35,
    double KraterRPodil = 0.12, double KraterHloubkaPodil = 0.25, double RezervaM = 5, double HladkostM = 2, double SloupecM = 128);

/// <summary>Jeden profil kužele (výška min nebo max): skutečné veličiny z <see cref="Sopka"/> a výšky podél řezu.</summary>
public sealed record SopkaProfil(double Hef, double Vyska, double R, double Rc, double D, double Gamma, bool OrezanoStropem, double[] Kuzel, double[] Povrch, double MaxSklonDeg);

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

    /// <summary>Spočítá obě křivky (min a max výška) na <paramref name="body"/> bodech mezi −rozsah a +rozsah (rozsah = 1,15 × největší poloměr, aspoň 60 m).</summary>
    public static SopkaRezVysledek Spocti(SopkaVstup v, int body = 241)
    {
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
            for (int i = 0; i < body; i++) { k[i] = sopky.Kuzel(0, Math.Abs(r[i])); pov[i] = SvetFn.Smin(okoli + k[i], strop, v.HladkostM); }
            for (int i = 1; i < body; i++) maxSklon = Math.Max(maxSklon, Math.Abs(k[i] - k[i - 1]) / (r[i] - r[i - 1]));
            return new SopkaProfil(s.H, vyska, s.R, s.Rc, s.D, s.Gamma, s.H < vyska - 1e-9, k, pov, Math.Atan(maxSklon) * 180 / Math.PI);
        }
        return new SopkaRezVysledek(r, Vzorky(smin, v.VyskaMinM), Vzorky(smax, v.VyskaMaxM), okoli, strop, v.SloupecM, Math.Tan(v.StropDeg * Math.PI / 180), rel.TanStrop[MapaBiomu.Sopecna], 2 * rel.Amp[MapaBiomu.Sopecna] + 0.5);
    }

    /// <summary>Textový souhrn pod řezem (poloměry, využití stropu, největší sklon).</summary>
    public static string[] Souhrn(SopkaRezVysledek r)
    {
        string F(double x) => x.ToString("0.#", System.Globalization.CultureInfo.GetCultureInfo("cs-CZ"));
        string Pr(string n, SopkaProfil p) => $"{n}: zadáno {F(p.Vyska)} m, skutečně {F(p.Hef)} m{(p.OrezanoStropem ? " (omezeno stropem)" : "")}, poloměr {F(p.R)} m, kráter {F(p.Rc)} m / hloubka {F(p.D)} m, γ {F(p.Gamma)}, nejstrmější svah {F(p.MaxSklonDeg)} °";
        return new[] { Pr("Min", r.Min), Pr("Max", r.Max), $"Okolí {F(r.OkoliM)} m, strop povrchu {F(r.StropPovrchuM)} m (sloupec {F(r.SloupecM)} m), rezerva sopečného reliéfu {F(r.RezervaBiomuM)} m" };
    }
}
