namespace Willage.Organism.Tests;

/// <summary>Minimální běžec testů (bez NuGet), stejný styl jako ve Willage.Gen.Testy.</summary>
public static class T
{
    public static int Errors, Ok;
    public static void Is(bool condition, string what) { if (condition) Ok++; else { Errors++; Console.WriteLine("  CHYBA: " + what); } }
    public static void Section(string s) => Console.WriteLine("- " + s);

    /// <summary>Očekává <see cref="ComposeException"/> daného druhu; vrátí ji pro další kontrolu.</summary>
    public static ComposeException? Throws(Action action, ComposeError kind, string what)
    {
        try { action(); Is(false, what + ": nespadlo"); return null; }
        catch (ComposeException e) { Is(e.Error == kind, $"{what}: {e.Error} místo {kind} ({e.Message})"); return e; }
    }
}
