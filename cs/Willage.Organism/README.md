# Willage.Organism

Obecný model organismu skládaný z modulů (net9.0, bez Godotu, bez NuGet). Rozhodnutí: [docs/Resources/Organismus/](../../docs/Resources/Organismus/Organismus.md).

## Stav: kontrakt a fasáda (první kód)

Žádný konkrétní modul zatím neexistuje (M01 `identita` čeká na rozhodnutí Jana: pole, enum `Sex`, přesun složek, kontrola závislostí při načtení druhu).

| Typ | Role |
| --- | --- |
| `IOrganismModule` | kontrakt modulu: `Id`, `RequiredDependencies`, `OptionalDependencies`, `OwnedValues` (jeden vlastník hodnoty), `Cadence` |
| `ModuleCadence` | vlastní frekvence nad pevným tikem 10 Hz: `None` (neplatné) / událost / každý tik / sekundy / herní minuta / herní hodina–den; interval v ticích, volitelná fáze; `TicksPerGameMinute` = 10, `TicksPerGameHour` = 600 |
| `ModuleSet` | ověřená sada modulů v pořadí výpočtu odvozeném ze závislostí; `Find<T>()` / `Get<T>()` podle veřejného rozhraní modulu, `Get(id)`, `OwnerOf(klíč)`, `CanWrite` / `EnsureCanWrite` |
| `OrganismFacade.Compose(moduly)` | sestaví a ověří sadu; při chybě hned `ComposeException` (`ComposeError`) |

`Compose` selže při: neplatném / null modulu, neplatné kadenci (`None` nebo periodická s intervalem ≤ 0), neplatném Id závislosti, duplicitním `Id`, hodnotě s dvěma vlastníky, stejném veřejném rozhraní u dvou modulů (`AmbiguousInterface`), chybějící povinné závislosti a cyklu závislostí. Chybějící volitelná závislost je v pořádku. Hrany pro pořadí výpočtu tvoří povinné i *přítomné* volitelné závislosti (volitelný modul se spočítá dřív). Veřejné rozhraní modulu je rozhraní odvozené od `IOrganismModule` (kromě něj samotného).

Konvence: typy a členy anglicky (`OrganismFacade`, `ModuleSet`; Spolecne.md), `Id` modulů a hodnot česky malými písmeny s „_“ (`potreby`, `unava_body`), hlášení výjimek a komentáře česky.

## Testy

`dotnet run -c Release --project cs/Willage.Organism.Tests` (vlastní běžec jako ve `Willage.Gen.Testy`; identifikátory v kódu jsou anglicky, popisy a XML dokumentace česky).

## Otevřené otázky (zvolena nejjednodušší varianta)

1. Cyklus přes *volitelnou* závislost je chyba (volitelné hrany řadí, pokud je modul přítomen). Alternativa: volitelné hrany při cyklu ignorovat.
2. Časová škála je rozhodnutá: TimeScale 60 při 10 Hz znamená 1 herní minuta = `TicksPerGameMinute` (10 tiků) a 1 herní hodina = `TicksPerGameHour` (600 tiků). Úrovně kadence (který modul běží jak často, včetně pomalé úrovně) zůstávají otevřené — rozhoduje Jan. `ModuleCadence.Periodic` pořád bere interval od volajícího (pracovní čísla k ladění uvnitř úrovně).
3. Pole `Phase` (rozklad pomalých výpočtů mezi tiky) je přidané ze zmínky „pomalé výpočty se rozkládají mezi tiky“; schéma přidělování fází není.
4. Formát klíče vlastněné hodnoty (`OwnedValues`): zatím libovolný řetězec (`hlad`, `unava_body`); ladí se s prvním modulem.
5. Kontrakt zatím řeší jen sestavení (`Id`, závislosti, vlastnictví, kadence). Rozhraní pro definici / genetiku / instanci modulu a samotný výpočet (tik, události) přijdou s prvním modulem. Úložiště (`IEntityStore`) čeká na potvrzení; až bude, zápis hodnoty je dovolený jen když `OwnerOf(key) == module.Id`. Pravidlo už vynucuje `ModuleSet.EnsureCanWrite` (test odmítne cizí zápis); stejnou kontrolu musí dělat i úložiště.
6. Kontrola závislostí „při načtení druhu“: `Compose` je jednotný bod, který se při načtení druhu zavolá; samotné načtení druhu (`OrganismDefinition`) ještě neexistuje.
7. Závislosti v dokumentaci jsou psané po oblastech (M1, M2…), ne po `Id` modulů; `Id` závislostí se doplní u každého modulu zvlášť.
