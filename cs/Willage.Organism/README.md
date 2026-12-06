# Willage.Organism

Obecný model organismu skládaný z modulů (net9.0, bez Godotu, bez NuGet). Rozhodnutí: [docs/Resources/Organismus/](../../docs/Resources/Organismus/Organismus.md).

## Stav: kontrakt, fasáda, M01 `identita`, M02 `anatomie` a `atributy`

| Typ | Role |
| --- | --- |
| `IOrganismModule` | kontrakt modulu: `Id`, `RequiredDependencies`, `OptionalDependencies`, `OwnedValues` (jeden vlastník hodnoty), `Cadence` |
| `ModuleCadence` | vlastní frekvence nad pevným tikem 10 Hz (viz dříve) |
| `ModuleSet` / `OrganismFacade.Compose` | ověřená sada modulů; chybějící `identita` → `MissingIdentity`, chybějící `atributy` → `MissingAttributes` |
| `OrganismDefinition` | druh: `SpeciesId`, `Identity`, povinné `Attributes`, volitelné `Anatomy`, deklarace modulů; `Load` / `Compose` hlídají shodu instancí s druhem |
| M01 `IIdentity` / `IdentityModule` | identita jedince a druhu |
| M02 `IAnatomy` / `AnatomyModule` | **volitelný**: herní `HeightM`, `LengthM`, reálná `MassKg`, dopočtená `SizeClass` |
| M02 `IAttributes` / `AttributesModule` | **povinný**: sada atributů druhu, základní stupně, bonus z tabulky (1–32; 0 jen inteligence) |
| `OrganismFacade.GetEffectiveAttributeBonus` | výsledný bonus po postihu z únavy (argument); inteligence ≤ 2 postih nesnižuje; bonus inteligence neklesne pod −4 |

Moduly M02: Id `anatomie`, `atributy`; kadence obou `OnEvent`; závislost na `identita`. `atributy` nemají závislost na `potreby`. Klíče hodnot atributů: `strength` … `appearance` (jen ty, které sada druhu má). Anatomie: `height_m`, `length_m`, `mass_kg`; `SizeClass` se neukládá.

`SizeClassRules.FromGameDimensions` bere maximum z herní výšky a délky; meze A0–C z docs; **provizorium**: horní mez D = `SizeClassRules.ProvisionalClassDUpperBoundM` (20 m), třída E nad 20 m.

Validace atributů: inteligence 0–32, ostatní 1–32; **provizorium**: stupně 33–40 odmítnuty (tabulka bonusů jen do 32).

Testy: `dotnet run -c Release --project cs/Willage.Organism.Tests`. Referenční tvory v `ReferenceCreatures.cs` (anatomie a atributy = pracovní testovací data z M02 docs).

## Otevřené otázky (zvolena nejjednodušší varianta)

1. Pracovní anglická id polí (`HeightM`, `AttributeId.Strength` …) podle docs M02; klíče vlastněných hodnot snake_case.
2. **Povinnost `atributy`** odsouhlasena; **`anatomie` volitelná** (sliz bez těla).
3. Závislost obou modulů na `identita` a kadence událost jsou návrh z docs — platí v této verzi.
4. **SizeClass D/E a mez 20 m** jsou provizorium (v docs chybí); konstanta `ProvisionalClassDUpperBoundM`.
5. **`HeightMMin` / `HeightMMax`:** v testovacích datech nevyplněno, dokud docs nedají herní rozsah.
6. Hodnoty atributů pěti tvorů čekají na potvrzení — jen v testech.
7. **Bonus 33–40** čeká na Jana — validace odmítá; po tabulce se povolí.
8. Postih únavy na fasádě: inteligence ≤ 2 bez postihu; jinak bonus inteligence ≥ bonus stupně 2 (−4).
9. M01: `Sex`, `SpeciesRarity` (Common–Rare) a potravní hladina 1–4 **odsouhlaseny 2026-12-06**; `DangerLevel` konečné hodnoty v docs stále čekají.
10. Katalog štítků, stárnutí, JSON / `IEntityStore` — jako v M01.