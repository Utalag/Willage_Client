using System;
using System.Diagnostics;
using Willage.Gen.Api.Ilustrace;
using Willage.Gen.Data;

namespace Willage.Gen.Testy;

/// <summary>Pomůcka (jen s SCHEMA_VYPIS=1): vypíše všechna schémata z rejstříku s výchozími parametry a časem výpočtu (panely, souhrn, upozornění). Nic neověřuje.</summary>
public static class SchemaVypis
{
    public static void Spust()
    {
        if (Environment.GetEnvironmentVariable("SCHEMA_VYPIS") != "1") return;
        var k = KontextSchemat.ZDat(DataSveta.Najdi(AppContext.BaseDirectory));
        var jen = Environment.GetEnvironmentVariable("SCHEMA_JEN")?.Split(',');
        foreach (var (n, f) in SchemaRejstrik.Schemata)
        {
            if (jen is not null && Array.IndexOf(jen, n) < 0) continue;
            var sw = Stopwatch.StartNew(); var v = f(k.Zaklad!, k);
            Console.WriteLine($"## {n}: {sw.ElapsedMilliseconds} ms, panelů {v.Panely.Count}");
            TestySchemataM1.Vypis(n, v);
        }
    }
}
