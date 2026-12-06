using Willage.Organism.Tests;

CadenceTests.Run();
FacadeTests.Run();
IdentityTests.Run();
DefinitionTests.Run();
AnatomyTests.Run();
AttributesTests.Run();

Console.WriteLine($"OK {T.Ok}, chyb {T.Errors}");
return T.Errors == 0 ? 0 : 1;
