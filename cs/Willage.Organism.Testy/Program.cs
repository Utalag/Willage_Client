using Willage.Organism.Testy;

TestyKadence.Spust();
TestyFasada.Spust();

Console.WriteLine($"OK {T.Ok}, chyb {T.Chyb}");
return T.Chyb == 0 ? 0 : 1;
