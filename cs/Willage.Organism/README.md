# Willage.Organism

Obecný model organismu skládaný z modulů (net9.0, bez Godotu, bez NuGet). Rozhodnutí: [docs/Resources/Organismus/](../../docs/Resources/Organismus/Organismus.md).

## Stav: kontrakt a fasáda (první kód)

Žádný konkrétní modul zatím neexistuje (M01 `identita` čeká na rozhodnutí Jana: pole, enum `Sex`, přesun složek, kontrola závislostí při načtení druhu).

| Typ | Role |
| --- | --- |
| `IOrganismModule` | kontrakt modulu: `Id`, `RequiredDependencies`, `OptionalDependencies`, `OwnedValues` (jeden vlastník hodnoty), `Cadence` |
| `ModuleCadence` | vlastní frekvence nad pevným tikem 10 Hz: událost / každý tik / sekundy / herní minuta / herní hodina–den; interval v ticích, volitelná fáze |
| `ModuleSet` | ověřená sada modulů v pořadí výpočtu odvozeném ze závislostí; `Find<T>()` / `Get<T>()` podle veřejného rozhraní modulu, `Get(id)`, `OwnerOf(klíč)` |
| `OrganismFacade.Compose(moduly)` | sestaví a ověří sadu; při chybě hned `ComposeException` (`ComposeError`) |

`Compose` selže při: neplatném / null modulu, duplicitním `Id`, hodnotě s dvěma vlastníky, chybějící povinné závislosti a cyklu závislostí. Chybějící volitelná závislost je v pořádku. Hrany pro pořadí výpočtu tvoří povinné i *přítomné* volitelné závislosti (volitelný modul se spočítá dřív).

Konvence: typy a členy anglicky (`OrganismFacade`, `ModuleSet`; Spolecne.md), `Id` modulů a hodnot česky malými písmeny s „_“ (`potreby`, `unava_body`), hlášení výjimek a komentáře česky.

## Testy

`dotnet run -c Release --project cs/Willage.Organism.Testy` (vlastní běžec jako ve `Willage.Gen.Testy`).

## Otevřené otázky (zvolena nejjednodušší varianta)

1. Cyklus přes *volitelnou* závislost je chyba (volitelné hrany řadí, pokud je modul přítomen). Alternativa: volitelné hrany při cyklu ignorovat.
2. Délka herní minuty / hodiny v ticích není rozhodnutá; `ModuleCadence.Periodic(kind, ticky, fáze)` bere interval od volajícího. Intervaly jsou „pracovní čísla k ladění“.
3. Pole `Phase` (rozklad pomalých výpočtů mezi tiky) je přidané ze zmínky „pomalé výpočty se rozkládají mezi tiky“; schéma přidělování fází není.
4. Formát klíče vlastněné hodnoty (`OwnedValues`): zatím libovolný řetězec (`hlad`, `unava_body`); ladí se s prvním modulem.
5. Kontrakt zatím řeší jen sestavení (`Id`, závislosti, vlastnictví, kadence). Rozhraní pro definici / genetiku / instanci modulu, ukládání (`IEntityStore`, čeká na potvrzení) a samotný výpočet (tik, události) přijdou s prvním modulem.
6. Kontrola závislostí „při načtení druhu“: `Compose` je jednotný bod, který se při načtení druhu zavolá; samotné načtení druhu (`OrganismDefinition`) ještě neexistuje.
7. Závislosti v dokumentaci jsou psané po oblastech (M1, M2…), ne po `Id` modulů; `Id` závislostí se doplní u každého modulu zvlášť.
