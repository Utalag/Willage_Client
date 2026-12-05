namespace Willage.Sim.Gen.Testy;

/// <summary>Minimální běžec testů (bez NuGet), stejný styl jako Willage.Sim.Testy (kopie, aby testy adaptéru nezávisely na jiném spustitelném projektu).</summary>
public static class T
{
    public static int Chyb, Ok;
    public static void Je(bool c, string co) { if (c) Ok++; else { Chyb++; Console.WriteLine("  CHYBA: " + co); } }
    public static void Blizko(double a, double b, double tol, string co) => Je(Math.Abs(a - b) <= tol, $"{co}: {a} ≠ {b} (±{tol})");
    public static void Sekce(string s) => Console.WriteLine("- " + s);

    public static void Vyhodi<TVyjimka>(Action akce, string co) where TVyjimka : Exception
    {
        try { akce(); Je(false, co + ": výjimka nenastala"); }
        catch (TVyjimka) { Je(true, co); }
        catch (Exception e) { Je(false, $"{co}: jiná výjimka {e.GetType().Name}"); }
    }
}
