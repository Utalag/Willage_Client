namespace Willage.Organism.Testy;

/// <summary>Minimální běžec testů (bez NuGet), stejný jako ve Willage.Gen.Testy.</summary>
public static class T
{
    public static int Chyb, Ok;
    public static void Je(bool c, string co) { if (c) Ok++; else { Chyb++; Console.WriteLine("  CHYBA: " + co); } }
    public static void Sekce(string s) => Console.WriteLine("- " + s);

    /// <summary>Očekává <see cref="ComposeException"/> daného druhu; vrátí ji pro další kontrolu.</summary>
    public static ComposeException? Pada(Action a, ComposeError druh, string co)
    {
        try { a(); Je(false, co + ": nespadlo"); return null; }
        catch (ComposeException e) { Je(e.Error == druh, $"{co}: {e.Error} místo {druh} ({e.Message})"); return e; }
    }
}
