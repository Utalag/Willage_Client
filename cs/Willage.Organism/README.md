# Willage.Organism

Obecný model organismu skládaný z modulů (net9.0, bez Godotu, bez NuGet). Rozhodnutí: [docs/Resources/Organismus/](../../docs/Resources/Organismus/Organismus.md).

## Stav: kontrakt, fasáda a modul M01 `identita`

Hotový je modul M01 `identita` (jen schválená pole, Jan 2026-12-06); ostatní moduly zatím neexistují.

| Typ | Role |
| --- | --- |
| `IOrganismModule` | kontrakt modulu: `Id`, `RequiredDependencies`, `OptionalDependencies`, `OwnedValues` (jeden vlastník hodnoty), `Cadence` |
| `ModuleCadence` | vlastní frekvence nad pevným tikem 10 Hz: `None` (neplatné) / událost / každý tik / sekundy / `Slow` (10 herních minut = 100 tiků) / herní hodina–den; interval v ticích, volitelná fáze; `TicksPerGameMinute` = 10, `TicksPerGameHour` = 600, `SlowIntervalTicks` = 100 |
| `ModuleDescriptor` | deklarace modulu bez stavu (Id, závislosti, hodnoty, kadence); ověřuje se z ní sada už při načtení druhu |
| `ModuleSet` | ověřená sada modulů v pořadí výpočtu odvozeném ze závislostí; `Find<T>()` / `Get<T>()` podle veřejného rozhraní modulu, `Get(id)`, `OwnerOf(klíč)`, `CanWrite` / `EnsureCanWrite` |
| `OrganismFacade.Compose(moduly)` | sestaví a ověří sadu; při chybě hned `ComposeException` (`ComposeError`) |
| `OrganismDefinition` | definice druhu: `SpeciesId`, `SpeciesIdentity`, deklarace modulů. `Load` ověří sadu při načtení druhu (chybějící povinná závislost, cyklus, duplicity, chybějící `identita`); `Compose` složí jedince a hlídá shodu s druhem (Id, obsah deklarace, `IIdentity.Species` je tentýž objekt) |
| `IIdentity` / `IdentityModule` | M01: `Species`, `Name`, `Sex`, `AgeDays`, `HasTag(tag)` |
| `SpeciesIdentity` | M01 druh, šestice polí: `Name`, `OrganismTags`, `Danger` (`DangerLevel`), `LifespanDays`, `Rarity` (`SpeciesRarity`), `TrophicLevel` (1–4); neplatná hodnota hodí výjimku při vytvoření; `HasTag` |
| `Sex` | **pracovní enum**: `Unknown`, `Male`, `Female`, `Hermaphrodite`, `Asexual` |

`Compose` i `OrganismDefinition.Load` selžou při: neplatném / null modulu, neplatné kadenci (`None` nebo periodická s intervalem ≤ 0), neplatném Id závislosti, duplicitním `Id`, **chybějící `identita` (`MissingIdentity`; povinná pro každou entitu)**, hodnotě s dvěma vlastníky, chybějící povinné závislosti a cyklu závislostí. Navíc `Compose` odmítne stejné veřejné rozhraní u dvou modulů (`AmbiguousInterface`). Chybějící volitelná závislost je v pořádku. Hrany pro pořadí výpočtu tvoří povinné i *přítomné* volitelné závislosti (volitelný modul se spočítá dřív; cyklus přes volitelnou závislost je chyba, Jan 2026-12-06). Veřejné rozhraní modulu je rozhraní odvozené od `IOrganismModule` (kromě něj samotného).

Konvence: typy a členy anglicky (`OrganismFacade`, `ModuleSet`; Spolecne.md), `Id` modulů a hodnot z dokumentace česky malými písmeny s „_“ (`identita`, `potreby`), popisy a XML dokumentace česky, hlášení výjimek česky.

## Testy

`dotnet run -c Release --project cs/Willage.Organism.Tests` (vlastní běžec jako ve `Willage.Gen.Testy`). Referenční tvory (laň, zajíc, vlk, vesničan, skřet) jsou v `ReferenceCreatures.cs` jako **pracovní testovací data** z Willage-source, ne závazné herní hodnoty.

## Otevřené otázky (zvolena nejjednodušší varianta)

1. Pracovní id polí M01 podle docs (`organismus-m01-docs`): `Name`, `OrganismTags`, `Danger`, `LifespanDays`, `Rarity`, `TrophicLevel`; jedinec `Name`, `Sex`, `AgeDays`. Typy: `Danger` = `DangerLevel` (None, VeryLow, Low, Medium, High; `None` neplatné), `Rarity` = `SpeciesRarity` (None, Common, Uncommon, Rare; škála čeká na potvrzení), `LifespanDays` = `double` > 0 (typická délka života, ne maximum), `TrophicLevel` = `int` 1–4 (návrh škály).
2. `Sex` je pracovní enum podle docs (`Unknown`, `Male`, `Female`, `Hermaphrodite`, `Asexual`); hodnoty se doladí. Jan psal „bez pohlaví“ = `Asexual`.
3. Katalog štítků (`OrganismTagCatalog`) zatím není: štítek je jen Id ve tvaru snake_case, bez duplicit. Ověření proti katalogu přijde s katalogem.
4. Věk nad `LifespanDays` je platný (délka života je typická, ne maximální). Věk nad biologické maximum M01 nekontroluje, maximum neukládá.
5. Stárnutí (výpočet `AgeDays` v čase) není součástí prvního kroku M01; kadence `identita` je zatím herní hodina–den a modul nic nepočítá. Instance je po vytvoření neměnná; zápis (např. `AdvanceAge`) přijde až se stárnutím a půjde jen přes vlastníka.
6. Klíče vlastněných hodnot `identita`: `name`, `sex`, `age_days` (snake_case z polí docs); formát klíčů obecně zůstává otevřený (zatím libovolný řetězec).
7. Pomalá úroveň kadence (`Slow`, 100 tiků = 10 herních minut) je pracovní číslo k ladění; nahradila dřívější úroveň „herní minuta“. Fáze (`Phase`) pro rozkládání výpočtů mezi tiky: schéma přidělování neexistuje.
8. Cyklus přes *volitelnou* závislost je chyba (odsouhlaseno Janem 2026-12-06).
9. Kontrakt řeší sestavení, ne ukládání: `IEntityStore` čeká na potvrzení; až bude, zápis hodnoty je dovolený jen když `OwnerOf(key) == module.Id` (vynucuje už `ModuleSet.EnsureCanWrite`). Genetika `identita` je prázdný slot.
10. `OrganismDefinition` zatím nenačítá z JSONu; `Load` bere hotovou `SpeciesIdentity` a seznam `ModuleDescriptor`. Mapování JSON ↔ typy přijde se `IEntityStore` / načítáním druhů.
11. Závislosti v dokumentaci jsou psané po oblastech (M1, M2…), ne po `Id` modulů; `Id` závislostí se doplní u každého modulu zvlášť.
12. Z M01 odešly `Magicke`, inteligence druhu, úroveň a nejčastější výskyt (docs 2026-12-06); v kódu nejsou.
