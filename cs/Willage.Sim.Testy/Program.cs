using Willage.Sim.Testy;

// Konzolový běžec testů simulačního jádra: dotnet run -c Release --project cs/Willage.Sim.Testy
// Ladění jedné sady: --jen=HODINY | MERENI | ENTITY | UDALOSTI | VYKON | TEREN | PROSTOR | PROFILY | ROZHODOVANI | CINNOSTI | NPC. Bez argumentu běží vše.
var jen = args.FirstOrDefault(a => a.StartsWith("--jen="))?[6..]?.ToUpperInvariant();
var sw = System.Diagnostics.Stopwatch.StartNew();

if (jen is null or "HODINY") TestyHodiny.Spust();
if (jen is null or "MERENI") TestyMereni.Spust();
if (jen is null or "ENTITY") TestyEntity.Spust();
if (jen is null or "UDALOSTI") TestyUdalosti.Spust();
if (jen is null or "VYKON") TestyVykon.Spust();
if (jen is null or "TEREN") TestyTeren.Spust();
if (jen is null or "PROSTOR") TestyProstor.Spust();
if (jen is null or "PROFILY") TestyProfily.Spust();
if (jen is null or "ROZHODOVANI") TestyRozhodovani.Spust();
if (jen is null or "CINNOSTI") TestyCinnosti.Spust();
if (jen is null or "NPC") TestyNpc.Spust();

Console.WriteLine($"OK {T.Ok}, chyb {T.Chyb} ({sw.Elapsed.TotalSeconds:0.0} s)");
return T.Chyb == 0 ? 0 : 1;
