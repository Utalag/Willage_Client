using Willage.Gen.Api.Ilustrace;
using Willage.Gen.Svet;

namespace Willage.Gen.Testy;

/// <summary>Gen-UI 10: referenční řez sopkou (M1 Sopky) – čte skutečnou třídu Sopky a SvetFn.Smin. Volá se z TestyPopisy (--jen=GENUI).</summary>
public static class TestySopkaRez
{
    public static void Spust()
    {
        T.Sekce("Gen-UI 10: referenční 2D řez sopkou (skutečný Sopky.Kuzel a SvetFn.Smin)");
        var v = new SopkaVstup(); var r = SopkaRez.Spocti(v); int st = r.R.Length / 2;
        var mx = r.Max; double tanS = Math.Tan(17 * Math.PI / 180);
        T.Je(r.R.Length == 241 && Math.Abs(r.R[st]) < 1e-9 && r.R[0] == -r.R[^1] && r.OkoliM == 64 && r.StropPovrchuM == 123, $"řez je souměrný kolem středu, okolí 64 m, strop povrchu 128 − 5 = 123 m ({r.R.Length} bodů, ±{r.R[^1]:0.#} m)");
        T.Je(mx.Hef == 40 && mx.Vyska == 40 && !mx.OrezanoStropem && r.Min.Hef == 20 && !r.Min.OrezanoStropem && mx.Hef > r.Min.Hef, "výchozí: min 20 m a max 40 m se vejde pod strop (nic se neořízne)");
        double rz = mx.Hef / tanS;
        T.Je(Math.Abs(mx.Rc - 0.12 * rz) < 1e-9 && Math.Abs(mx.R - (rz + mx.Rc)) < 1e-9 && Math.Abs(mx.D - Math.Min(0.25 * mx.Hef, 0.5 * mx.Rc * (0.95 * Math.Tan(35 * Math.PI / 180) - r.TanReliefu))) < 1e-9 && mx.D < 0.25 * mx.Hef && Math.Abs(r.Min.R - 20 / tanS * 1.12) < 1e-9, $"poloměry z vzorce: rz = h / tan(sklon), kráter 12 % rz, R = rz + rc = {mx.R:0.#} m, hloubka kráteru {mx.D:0.#} m (25 % výšky by bylo 10 m, omezí ji sklon stěn kráteru)");
        // nezávislá kontrola vzorků: svah h·((R − r)/(R − rc))^γ, kráter h − D·(1 − (r/rc)²), mimo 0
        bool ok = true;
        for (int i = 0; i < r.R.Length; i++)
        {
            double q = Math.Abs(r.R[i]), e = q >= mx.R ? 0 : q >= mx.Rc ? mx.Hef * Math.Pow((mx.R - q) / (mx.R - mx.Rc), mx.Gamma) : mx.Hef - mx.D * (1 - (q / mx.Rc) * (q / mx.Rc));
            if (Math.Abs(e - mx.Kuzel[i]) > 1e-9) { ok = false; break; }
        }
        T.Je(ok && Math.Abs(mx.Kuzel[st] - (mx.Hef - mx.D)) < 1e-9 && mx.Kuzel[0] == 0 && mx.Kuzel[^1] == 0, "všech 241 vzorků kužele = vzorec profilu (svah, kráter, mimo kužel 0); uprostřed dno kráteru h − D");
        T.Je(Enumerable.Range(0, r.R.Length).All(i => mx.Povrch[i] <= r.StropPovrchuM + 1e-9 && Math.Abs(mx.Povrch[i] - SvetFn.Smin(r.OkoliM + mx.Kuzel[i], 123, 2)) < 1e-12) && Math.Abs(mx.Povrch[0] - 64) < 1e-6, "povrch = SvetFn.Smin(okolí + kužel), nikdy nad stropem; daleko od sopky okolí 64 m");
        // strop: velká sopka se omezí
        var velka = SopkaRez.Spocti(v with { VyskaMinM = 20, VyskaMaxM = 200 }).Max;
        T.Je(velka.OrezanoStropem && velka.Hef < 200 && 64 + velka.Hef <= 123 - (2 * 0.0) && Math.Abs(velka.Hef - (123 - 64 - r.RezervaBiomuM)) < 1e-9, $"výška 200 m se omezí stropem: skutečně {velka.Hef:0.#} m = 123 − 64 − rezerva reliéfu {r.RezervaBiomuM:0.#} m");
        var nizky = SopkaRez.Spocti(v with { RezervaM = 20 });
        T.Je(nizky.StropPovrchuM == 108 && nizky.Max.Hef < 40 && nizky.Max.OrezanoStropem, $"větší rezerva (20 m) sníží strop na 108 m a omezí výšku sopky na {nizky.Max.Hef:0.#} m");
        // gamma: výchozí strop sklonu ji omezí
        var g3 = SopkaRez.Spocti(v with { Gamma = 3 }).Max; double capG = (0.95 * Math.Tan(35 * Math.PI / 180) - r.TanReliefu) / tanS;
        T.Je(Math.Abs(g3.Gamma - capG) < 1e-9 && g3.Gamma < 3 && g3.Gamma > 1.5 && g3.GammaZadano == 3 && SopkaRez.Souhrn(SopkaRez.Spocti(v with { Gamma = 3 }))[1].Contains("zadáno 3, omezil to strop sklonu") && !SopkaRez.Souhrn(r)[1].Contains("omezil"), $"gamma 3 omezí strop sklonu 35 °: skutečně {g3.Gamma:0.00} (vzorec (0,95·tan(strop) − tanRel) / tan(sklon))");
        var g3b = SopkaRez.Spocti(v with { Gamma = 3, StropDeg = 60 }).Max;
        T.Je(g3b.Gamma == 3 && g3b.Kuzel[st + 40] < mx.Kuzel[st + 40] && SopkaRez.Spocti(v with { Gamma = 1 }).Max.Gamma == 1, "při volném stropu (60 °) platí gamma 3 a svah je při patě plošší než u 1,5; gamma 1 = rovný kužel");
        var k4 = SopkaRez.Spocti(v with { KraterRPodil = 0.4 }).Max;
        T.Je(Math.Abs(k4.Rc - 0.4 * (k4.Hef / tanS)) < 1e-9 && k4.Rc > 3 * mx.Rc && k4.D > mx.D && Math.Abs(k4.D - 10) < 1e-9, $"kráter 0,4: poloměr {k4.Rc:0.#} m (z {mx.Rc:0.#}), hloubka {k4.D:0.#} m (z {mx.D:0.#})");
        var sk = SopkaRez.Spocti(v with { SklonDeg = 30 }).Max;
        T.Je(sk.R < mx.R && Math.Abs(sk.R - (40 / Math.Tan(30 * Math.PI / 180)) * 1.12) < 1e-9, "strmější sklon (30 °) kužel zúží");
        T.Je(SopkaRez.Spocti(v).Max.Kuzel.SequenceEqual(mx.Kuzel) && SopkaRez.Souhrn(r).Length == 3, "výsledek nezávisí na ničem než na vstupu (opakované volání stejné), souhrn má 3 řádky");
    }
}
