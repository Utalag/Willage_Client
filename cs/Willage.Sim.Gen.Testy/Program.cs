using Willage.Sim.Gen.Testy;

// Adaptér terénu: dotnet run -c Release --project cs/Willage.Sim.Gen.Testy
var sw = System.Diagnostics.Stopwatch.StartNew();
TestyAdapter.Spust();
TestyProstorGen.Spust();
Console.WriteLine($"OK {T.Ok}, chyb {T.Chyb} ({sw.Elapsed.TotalSeconds:0.0} s)");
return T.Chyb == 0 ? 0 : 1;
