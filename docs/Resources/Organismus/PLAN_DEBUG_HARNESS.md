# Plán debug harnessu organismu (řezy H1, H2, H3)

> **Stav: schválený plán pro implementaci po řezech H1, H2, H3 (Jan, 13. 12. 2026).**
> **Časování (Jan, 13. 12. 2026): „Harness se staví až se dodělá M06.“** Plán je hotový a uložený na větvi `debug-harness`, ale **implementace H1, H2 ani H3 nezačíná, dokud není dokončený M06** (merge do `main`). Před startem H1 se podle sekce 13 provede brána G0: re-baseline testů a povrchu, kontrola tohoto plánu proti API po M06 a posouzení, zda se místo čistě skriptovaného vlka použijí dokončené činnosti M06, především **`Hunt` pro vlka**.
> - Větev: `debug-harness` nad `main` `a80bf83` (merge commit „Merge main (a80bf83) into debug-harness“). Baseline v době psaní plánu: **OK 1 286, chyb 0**, alokace **0 B**, **117 veřejných typů** shodně se `ZASADY_API.md`, `kontrola_shody.py` OK. Čísla se při bráně G0 přepočítají.
> - Návaznost: námět `NAMET_DEBUG_HARNESS.md` (stejná složka). Tento plán ho nahrazuje v rozhodnutých bodech, námět zůstává jako zdroj záměru.
> - Rozhodnutí Jana: rozdělení do řezů H1, H2, H3; malé doplnění veřejného API `IPotreby` o nastavení hodnoty potřeby v tiku T (sekce 4); harness se staví až po M06.
> - Pracovní hodnoty v plánu jsou označené **[pracovní]**, nic z harnessu se nestává rozhodnutým chováním modelu.

## 0. Cíl

Interaktivní nástroj pro ladění chování organismu nad **skutečným** `Willage.Organism`. Jeden zdroj pravdy: žádný vzorec se nepřepisuje do JavaScriptu. Zároveň je harness **externí klient veřejného API**, takže jím testujeme, zda API umí vše potřebné (Jan, 13. 12. 2026: „Tímto harness vlastně budeme testovat API, zda umí vše potřebné“). Každá věc, kterou harness nejde postavit čistě nad veřejným API, je **nález API** (sekce 5), ne důvod k reflexi.

Zadání od Jana (13. 12. 2026):
- Scéna je vždy stejná, mění se chování (organismus). Do scény jde načíst nebo přidat jiný organismus s výchozím umístěním.
- Menu s konfigurací organismů pro ladění hodnot.
- Jednoduchá vizualizace shora: body, kružnice a výseče podle vnímaných poloměrů.
- Workflow a stav jednotlivých modulů organismu.
- Záznam z logů s krokováním tiků; kdykoli lze přepsat vstup posuvníkem a od toho tiku se průběh přepočítá podle nových hodnot.

## 1. Ověřený stav kódu (čtením repa na `a80bf83`)

Ověřeno čtením zdrojů a krátkým jednorázovým prototypem 13. 12. 2026 (prototyp se neuchoval, závěry jsou v tomto plánu).

- **Sestavení organismu:** `OrganismFacade.Compose(IEnumerable<IOrganismModule>)`. Vzor: `ActivitiesTests.cs` (`Build`), `ScenarioTests.Composition.cs`. Moduly: `PotrebyModule`, `PerceptionModule` (M04, produkční), `MovementModule`, `DecisionModule`, `ActivitiesModule`; identita, anatomie, atributy a výživa jsou nutné nebo volitelné podle druhu.
- **Produkční svět neexistuje.** `IWorldQuery` a `ITerrainSurface` jsou jen rozhraní, stub je `internal` v testech. Plán M06 řezu 3 (sekce 5.1) výslovně říká, že produkční orchestrace tiku neexistuje.
- **Provádění činností v 3B:** `Escape`, `Eat`, `Drink`, `Rest`, `Idle`. `Hunt`, `Search`, `Pursue`, `Feed`, `Fight` dnes končí `Fail` (bude řešit M06).
- **Referenční tvorové** (`ReferenceCreatures`: jelen, zajíc, vlk, člověk, skřet) jsou jen v `Willage.Organism.Tests`. Druhy jsou kód, žádný datový loader; `Species*` jsou neměnné.
- **Vnímání:** `PerceptionModule` nenapojuje nikdo na svět. Z poloh nikdo nepočítá vzdálenost, výseč ani sílu podnětu. Veřejné jsou `StimulusRules.*`, `GetEffectiveInputs()`, `GetEffectiveOutputs(PerceptionActivity)`, `SetOngoingStimulus`, `ReplacePerceived`. Prototyp potvrdil řetěz reálné vnímání, `Detected`, `NotifyEvent(Detected)`, L1 `Escape` (přerušil `Idle`).
- **Testy SCN.07 a `ScenarioTests.Escape` používají `StubPerception`** (fáze ručně). Reálný řetěz vnímání, `Detected`, L1 `Escape` tedy dosud nepokrývá scénářový test; H1 ho pokryje.
- **Uložení stavu:** `ExportState`/`ImportState` mají jen `DecisionModule` a `ActivitiesModule`. Prototyp: obnova uprostřed `Escape` (jen `ImportState` rozhodování a provádění, hodnoty potřeb přes konstruktor, poloha přes `SetPosition`) se rozešla (únava 8,675 vs 8,575 po 60 tících, poloha −169,31 vs −170,22 m po 300 tících). V klidovém stavu obnova seděla.
- **Determinismus a cena replaye:** dva běhy 40 000 tiků scény jelen plus vlk daly stejný hash, 2,9 µs na tik (115 ms celkem). Přepis v tiku 3000 změnil hash, do tiku 2999 byl hash shodný.
- **Čtení karet bez reflexe:** `IPotreby`, `IPerception`, `IDecision` (`EvaluateCandidates`, `CheckLayers`, `GetDecisionTrace`, `ExportState`), `IActivities` (`GetProgress`, `ExportState`, výsledek `StepActivity`), `IMovement`, `ActivityCatalog.WorkflowTransitions`. `EvaluateCandidates` nevolá `ValidateTick`, nemění stav a nealokuje.
- **Tik:** 10 Hz, 600 tiků na herní hodinu (`ModuleCadence`). Hlad a žízeň se mění v řádech desítek tisíc tiků.
- **Prostředí na boxu:** .NET SDK 9 a 10, runtime ASP.NET 9.0.x, Node 24, npm 11. Repo nemá `.sln` pro C# jádro, testy jsou konzolový běžec `T.Is` bez NuGet.

## 2. Hranice a zásady

1. **Čistě debug nástroj mimo herní build.** Žádná závislost herního kódu ani `Willage.Organism` na harnessu. Harness referencuje organismus, ne naopak. Ověřitelné: `grep -rn "DebugHarness" cs/Willage.Organism cs/Willage.Organism.Tests` nic nevrátí, `Willage.Organism.csproj` nemá nové reference.
2. **Žádná reflexe** do vnitřností modulů ani nad veřejnými typy. Stav se čte jen přes veřejná rozhraní, log a hodnotové typy. Ověřitelné grepem na `System.Reflection`, `BindingFlags`, `GetMethod`, `GetField`, `GetProperty` v harnessu. (Výjimka: `RuntimeInformation` pro metadata exportu.)
3. **Žádný NuGet v C#:** čisté `net9.0` a ASP.NET Minimal API ze sdíleného frameworku. Žádný `PackageReference` v `.csproj` harnessu. Ověřit v H1, že `dotnet build` projde offline.
4. **Žádné GitHub Actions.** Ověření spouští agent příkazy z tohoto plánu a uvede je v reportu větve.
5. **Testy:** konzolový běžec `T.Is` stejného stylu jako `Willage.Organism.Tests` (bez NuGet). Výstup `OK N, chyb 0`, nenulový exit kód při chybě.
6. **Jazyk:** anglické identifikátory typů a členů v C# i TS, XML komentáře česky, texty UI a dokumentace česky. Bez em-dash pomlček.
7. **Žádné nové veřejné API organismu jen kvůli harnessu mimo schválené** (sekce 4). Cokoli dalšího je nález (sekce 5) a rozhoduje Jan.
8. **Lokální provoz:** server naslouchá jen na `127.0.0.1`, bez autentizace, CORS jen pro dev server UI (`http://localhost:5173`). Nikdy není součástí herního buildu.
9. **Harness ukazuje pravdu o API, i nepohodlnou.** Chybová hláška konstruktoru nebo modulu se zobrazí beze změny; harness neopravuje neplatnou konfiguraci tiše.
10. **Pracovní hodnoty a presety** jsou označené jako pracovní.

## 3. Rozhodnutí vlastníka (Jan)

| Rozhodnutí | Zdroj |
|---|---|
| Přístup: lokální C# backend nad skutečným organismem plus TypeScript UI, výpočet jen v C# | Jan 12. a 13. 12. 2026 |
| Rozsah v1: deterministická timeline, 2D pohled shora, přepis posuvníky od tiku T, přidání dalšího organismu | Jan 13. 12. 2026 |
| Rozdělení do řezů H1, H2, H3 | schválení plánu 13. 12. 2026 |
| Malé veřejné doplnění `IPotreby`: nastavení hodnoty potřeby v tiku T (sekce 4) | Jan 13. 12. 2026 |
| **Harness se staví až po dokončení M06** | Jan 13. 12. 2026 |

## 4. Schválené doplnění veřejného API (H1): `IPotreby.SetNeedValue`

Důvod: hlad, žízeň a sociální potřebu dnes nejde zvýšit vůbec (jen `SatisfyNeed` snižuje), únavu nejde nastavit na přesnou hodnotu (`AddFatigue` nahoru, `Rest`/`Sleep` v hodinách dolů), safety nahoru `RaiseSafety`, dolů `SatisfyNeed`. Posuvník v tiku T oběma směry bez toho nejde. Doplnění slouží i pozdějším účelům (události, načtení stavu, Godot).

**Signatura (v `IPotreby`, implementace v `PotrebyModule`, bez nového typu, počet veřejných typů zůstává 117):**

```csharp
/// <summary>Nastaví hodnotu potřeby přímo, oběma směry. Stav se nejdřív dopočte do tiku.</summary>
void SetNeedValue(long tick, NeedId need, double value);
```

Jediný implementátor `IPotreby` v repu je `PotrebyModule` (ověřeno grepem), takže změna rozhraní nic dalšího nerozbije.

**Přesná pravidla:**

1. **Validace argumentů proběhne před jakoukoli změnou stavu** (selhání nic nezmění, ani `LastUpdateTick`):
   - neznámé `NeedId` (`Enum.IsDefined`): `ArgumentOutOfRangeException`;
   - `value` NaN nebo ±Infinity: `ArgumentOutOfRangeException`;
   - `Hunger`, `Thirst`, `Safety`, `SocialContact`: rozsah 0 až 100 včetně, jinak `ArgumentOutOfRangeException` (stejně jako konstruktor, `ValidateScale`);
   - `Fatigue`: `value ≥ 0`, bez horní meze (stejně jako konstruktor, `ValidateNonNeg`, a `FatiguePoints` není shora omezené).
2. **Potřeba není u druhu aktivní:** `InvalidOperationException` stejně jako `SatisfyNeed` (včetně `SocialContact` u druhu bez slotu). `Fatigue` je povinná.
3. **Tik:** `tick < LastUpdateTick` je `ArgumentOutOfRangeException` (tik nesmí běžet zpět), beze změny stavu. `tick == LastUpdateTick` nedopočítává nic. `tick > LastUpdateTick` nejdřív dopočte stav (`AdvanceTo`) a až potom hodnotu přepíše, takže po volání platí `Hunger == value` přesně a `LastUpdateTick == tick`.
4. **Co se při zápisu děje:**
   - `Hunger`, `Thirst`: přepíše hodnotu a zavolá `ResetCriticalCountersIfNeeded` (opuštění pásma nad 90 vynuluje počítadla kritických hodin, zůstává-li v pásmu, počítadla běží dál; vstup do pásma nad 90 počítá hodiny od dalšího kroku, protože počítadla jsou v tu chvíli nulová).
   - `Fatigue`: nastaví `FatiguePoints` (reálnou i stínovou část dohromady) přesně na `value`. Stínová únava se vynuluje včetně počítadla klidu stínové únavy, takže `FatiguePoints == value`. Sprint se nemění (stejně jako `AddFatigue`); `BeginSprint` ho při stupni horším než `Rested` dál odmítne.
   - `Safety`, `SocialContact`: přepíše hodnotu.
   - Druh aktivity, úroveň aktivity ani jiné hodnoty se nemění.
5. **Odvozené stupně** (`HungerLevel`, `ThirstLevel`, `FatigueStage`, `FastestAllowedMovement`, `GetUrgency`, `GetFatiguePenalty`) se v `PotrebyModule` počítají při čtení z polí (`LevelBands`, `ComputeFatigueStage`), nic se nekešuje, takže jsou po volání hned konzistentní. Test to potvrdí (bod 7).
6. **Alokace:** 0 B v ustáleném stavu (bez LINQ, closures, boxingu); alokuje jen chybová cesta s výjimkou.
7. **Log a události:** modul nic nezapisuje, nevolá ostatní moduly. Přepis si eviduje volající (harness ho zapíše jako override).
8. **Dokumentace:** XML komentář česky v rozhraní, v implementaci `<inheritdoc />`; `ZASADY_API.md` sekce 1.2 (poznámka u `IPotreby`: od H1 `SetNeedValue`), sekce 3 nebo 6 (kontrakt zápisu hodnoty) a sekce 10 (odkaz na nálezy této větve).
9. **Regresní testy** v `Willage.Organism.Tests` (nový soubor `NeedsTests.SetValue.cs`, zařazený do `NeedsTests.Run`):
   - **Orákulum konstruktorem:** pro každou potřebu a mřížku hodnot (0, 0,001, každý práh stupňů ±0,001 podle `SpeciesNeeds.*LevelThresholds`, 50, 99,999, 100; pro únavu násobky vytrvalosti 1×, 2×, 3×, 4× a ±0,001) platí, že modul po `SetNeedValue` má stejné `HungerLevel`/`ThirstLevel`/`FatigueStage`/`FastestAllowedMovement`/`GetUrgency`/`GetFatiguePenalty` jako čerstvý modul vytvořený konstruktorem s touto hodnotou.
   - Oba směry pro všech pět potřeb u jelena (má social slot); člověk bez slotu: `InvalidOperationException` pro `SocialContact`.
   - Hranice 0 a 100 (únava 0) přijaty; −0,001, 100,001, NaN, +Inf, −Inf odmítnuty; po odmítnutí beze změny hodnoty a `LastUpdateTick`.
   - Neznámé `NeedId` (`(NeedId)99`) odmítnuto.
   - Tik zpět odmítnut beze změny; stejný tik bez dopočtu; tik dopředu dopočte a přepíše (hodnota přesně `value`).
   - Únava: stínová část nulová po zápisu, `FatiguePoints == value`; po zápisu nad `Rested` za běžícího sprintu se `IsSprinting` nemění a výjimka nevznikne.
   - Kritická počítadla: žízeň nastavená na 95 a dopočtená o 1 herní den (14 400 tiků) přidá +10 únavy; po nastavení na 50 a zpět na 95 se den počítá od začátku.
   - Determinismus: stejná sekvence volání dvakrát dá shodné hodnoty.
   - Alokace: po zahřátí 10 000 volání ve smyčce se `Update` dá 0 B (`GC.GetAllocatedBytesForCurrentThread`).
   - Sada s `VyzivaModule` v jedné fasádě: zápis nic nerozbije (výživa nic z potřeb nekešuje; ověřit čtením při implementaci).
10. **Počet typů se nemění** (117), ověří se příkazem ze `ZASADY_API.md` sekce 1.10; změna povrchu (jeden člen rozhraní) je uvedená v reportu větve.

## 5. Nálezy API z průzkumu (neřešit v H1, evidovat)

| ID | Nález | Dopad a obejití v harnessu |
|---|---|---|
| N1 | `ExportState`/`ImportState` chybí v potřebách, vnímání, pohybu (i v identitě, anatomii, atributech, výživě) | Snapshot a obnova nejsou lossless (prototyp, sekce 1). Harness používá deterministický replay od tiku 0. Pro Godot a uložení hry je to dluh (už v `ZASADY_API` sekce 10). |
| N2 | `DecisionModule.Configuration` je `internal`, konfigurace provádění je privátní pole | Zvenčí nejde přečíst váhy, `half_distance`, `FleeTriggerDistanceM`, `FleeSafeDistanceM`, `ArrivalToleranceM`, seznam činností. Harness drží vlastní DTO, ze kterého organismus sestavil, a zobrazuje to. Pro externího klienta bez znalosti konfigurace je to mezera. |
| N3 | `ReferenceCreatures` je jen v testovacím projektu | Harness má vlastní tvorbu druhů z DTO (sekce 6) a test proti `ReferenceCreatures` proti rozchodu hodnot. Přesun do sdílené knihovny je pozdější rozhodnutí. |
| N4 | `Heading8` je po 45° (`HeadingDegrees = index * 45`) | Výseč zraku se natáčí jen po 45°. Konvence: 0° = +Z, po směru hodinových ručiček. UI to označí. |
| N5 | `BufferedDecisionLogSink` má pevnou kapacitu a při přetečení zahazuje (`Dropped*`); `DecisionTrace.MaxCandidates` je 16 | Harness používá vlastní `IDecisionLogSink` bez zahazování se stropem, který při překročení běh zastaví s chybou. Zahozené kandidáty nad 16 zobrazí jako `DroppedCandidates`. |
| N6 | `EvaluateCandidates` vrací kandidáty s `Admissible = true`, záporným skóre a `Rejection = NonPositiveScore` (prototyp: `Eat` −0,039, `Drink` −0,005, `Rest` −0,118 vedle `Idle` 0) | Je to záměr (kandidát se skóre ≤ 0 prohrává s `Idle`), ale UI to musí zobrazit srozumitelně: „přípustný, ale skóre ≤ 0, prohrává s Idle“, ne jako chybu ani jako vyřazení. Důvody `TargetInDanger`, `MissingMeans`, `CommitmentHeld` a další se zobrazí s českým popisem. |
| N7 | Getter `IMovement.MoveTarget` při `HasMoveTarget == false` hází výjimku | Harness vždy nejdřív čte `HasMoveTarget`. |
| N8 | Klíče provádění (`action_outcome` a další) jsou jen názvy v `OwnedValues`, obecné úložiště neexistuje | Karta Provádění čte `ExportState` a výsledek `StepActivity` a mapuje je na názvy klíčů. |
| N9 | Aktuální rychlost není ve veřejném API, jen `GetEffectiveSpeed(mode)` | Harness počítá rychlost z rozdílu poloh. |
| N10 | `Hunt`, `Search`, `Pursue`, `Feed`, `Fight` se v 3B neprovádějí | Řeší M06; vlk je do té doby skriptovaný (brána G0, sekce 13). |
| N11 | Sdílená instance `IWorldQuery` pro víc modulů je jen konvence volajícího | Harness má jednu instanci scény (sekce 7.2). |
| N12 | Scénářové testy nepokrývají reálné vnímání, `Detected`, L1 `Escape` | První pokrytí je test v H1. |
| N13 | Vnímání nemá produkční napojení na svět | Adaptér svět na vnímání je v harnessu (sekce 7.3); kandidát na budoucí produkční službu. |

Nálezy N1 až N13 se po ověření v H1 až H3 zapíší do reportu větve jako vstup pro budoucí řezy a Godot fasádu. Žádný z nich H1 neřeší.

## 6. Architektura a struktura složek

```
cs/Willage.Organism.DebugHarness/        jádro session (Core/), presety (Presets/), tenké Minimal API (Api/), Program.cs
cs/Willage.Organism.DebugHarness.Tests/  konzolový běžec T.Is, bez NuGet
tools/debug-harness-ui/                  TypeScript + Vite + Canvas/SVG (H2, H3)
docs/Resources/Organismus/PLAN_DEBUG_HARNESS.md   tento plán
```

- **`Willage.Organism.DebugHarness`:** SDK `Microsoft.NET.Sdk.Web`, `net9.0`, `Nullable`, `ImplicitUsings`, jen `ProjectReference` na `Willage.Organism`. Žádný `PackageReference`. JSON přes `System.Text.Json` (camelCase, výčty jako řetězce).
- **`Willage.Organism.DebugHarness.Tests`:** `Microsoft.NET.Sdk` s `FrameworkReference Microsoft.AspNetCore.App`, `ProjectReference` na harness a (jen pro test shody druhů) na `Willage.Organism.Tests`. HTTP testy startují aplikaci na portu 0 na `127.0.0.1` a volají ji přes `HttpClient` (bez `WebApplicationFactory`, ta je NuGet).
- **`tools/debug-harness-ui`:** `package.json` s dev závislostmi jen `typescript` a `vite`, bez UI frameworku, `package-lock.json` v repu, `node_modules` a `dist` v `.gitignore`. Vite dev server proxuje `/api` na harness.
- **Směr závislostí:** UI, HTTP vrstva, jádro session, `Willage.Organism`. Opačný směr neexistuje.
- **Jádro session (`Core/`):**
  - `Scene`: entity, zdroje, terén, snapshot světa (sekce 7.2), implementuje `IWorldQuery` a `ITerrainSurface` (otevřený terén, volitelně obdélníkové překážky v H3).
  - `OrganismRig`: složený organismus (fasáda plus moduly) a adaptér vnímání.
  - `ScriptedEntity`: entita bez organismu (poloha, trajektorie, deklarovaná činnost pro viditelnost).
  - `SimulationRunner`: replay od tiku 0 s přepisy, záznam snímků a logu.
  - `RecordingLogSink`: vlastní `IDecisionLogSink` bez zahazování.
  - `Timeline`: snímky (`FrameDto`) po tiku, kontrolní hash, kontrolní body po 1 000 tících.
  - `SpeciesFactory`: sestavení `Species*` z DTO (jelen, vlk jako předvolby ze stejných čísel jako `ReferenceCreatures`).
  - `SessionStore`: sessions v paměti (id, horizont, přepisy).
- **Tenká HTTP vrstva (`Api/`):** jen mapování endpointů na jádro, žádná logika simulace.

## 7. Simulační model harnessu

### 7.1 Deterministický replay od tiku 0 s přepisy (proč ne snapshot)

- **Proč ne snapshot a obnova:** viz N1 a sekce 1. Bez uložení stavu potřeb, vnímání a pohybu by obnova ztratila skrytý stav (stínová únava, sprint, počítadla kritických hodin, ongoing stimul, hystereze fáze, `_fleeing`, cíl pohybu). Replay nic neztratí a je levný (2,9 µs na tik pro dvě entity, 100 000 tiků řádově desetiny sekundy; orientační, rozpočet v H1 je nad 100 000 tiků pod 2 s).
- **Model:** relace je trojice (`SceneConfig`, seznam `Override`, horizont `N`). Stav v tiku t vzniká výhradně z nové kompozice podle `SceneConfig` a běhu tiků 1 až t s přepisy. Seek na t menší než horizont je čtení uložených snímků (bez přepočtu). Přepis v tiku T zahodí snímky od T a **přepočítá celý běh 0 až N** (bez obnovy části stavu), čímž splní „od tiku T podle nových hodnot“ bez rizika ztráty vnitřního stavu.
- **Tik 0:** kompozice všech entit, `Decision.SelectIntent(0)` pro každý organismus (jako SCN.07), snímek tiku 0. Počáteční hodnoty potřeb a polohy jdou do konstruktorů.
- **Tiky 1 až N:** pořadí v sekci 7.2. Snímek t je stav **po** dokončení tiku t.
- **Přepis (`Override`) v tiku T** se aplikuje na začátku tiku T, před krokem tiku (sekce 7.2, bod 1). Přepisy jsou po tiku a pořadovém čísle vytvoření deterministicky řazené. Podporované druhy (v1): `needValue` (`SetNeedValue`), `position` (`SetPosition`), `movementMode` (`SetMode`), `scriptedPosition`, `scriptedVelocity`, `resourcePosition`, `resourceAvailable` (jen H3, pokud `IWorldQuery` dovolí), `activeSensing` (`SetActiveSensing`). Přepis, který modul odmítne výjimkou, vrací chybu s původní zprávou a relace zůstane beze změny.
- **Horizont:** výchozí 100 000 tiků, strop 200 000 [pracovní]. Snímek jedné entity je řádově 100 B, tj. 20 MB na dvě entity a 100 000 tiků.
- **Kontrolní hash:** FNV-1a nad bity všech hodnot snímků (poloha, potřeby, stupně, fáze, podezření, činnost, krok, výsledek) a nad záznamem logu včetně kandidátů. Kontrolní body: kumulativní hash každých 1 000 tiků. Hash je určený k porovnání **na stejné platformě a runtime** (matematické funkce, např. `Math.Atan2`, nemají zaručenou bitovou shodu mezi platformami); export nese `RuntimeInformation` a UI při rozdílu platformy varuje.
- **Karty pro historický tik:** záznam rozhodnutí z logu platí pro tik, ve kterém rozhodnutí proběhlo. Pro libovolný tik T poskytne endpoint karet volitelný „co kdyby“ výpočet: **inspekční replay** nové instance do tiku T a volání `EvaluateCandidates`, `CheckLayers` (nemění stav, neovlivní relaci).

### 7.2 Pořadí tiku a svět

Kontrakt plánu M06 řezu 3, sekce 5.1: vnímání, rozhodování (`Update` nebo `NotifyEvent`), `StepActivity`, potřeby `Update`. Harness ho dodrží pro každou entitu a víc entit řeší dvěma fázemi nad **zamrzlým snapshotem světa**:

1. Aplikace přepisů tiku t.
2. Posun skriptovaných entit (nové polohy se zapíšou do snapshotu nového tiku).
3. **Fáze A (pro každý organismus v pořadí podle id, ordinálně):** adaptér vnímání (7.3), `Perception.Update(t)`, a pokud fáze vnímání právě přešla na `Detected`, `Decision.NotifyEvent(t, Detected)`, jinak `Decision.Update(t)`.
4. **Fáze B (stejné pořadí):** `Activities.StepActivity(t, terrain)`, potom `Needs.Update(t)`. Pohyb se kroku neúčastní zvlášť (volá ho `StepActivity` právě jednou).
5. Po fázi B se do snapshotu světa zapíšou nové polohy a pořídí se snímek tiku t.

`IWorldQuery` čte ze **zamrzlého snapshotu začátku tiku**, ne z živých poloh, aby výsledek nezávisel na pořadí entit. Test (H1): permutace pořadí přidání entit nezmění hash snímků jednotlivých entit. Skriptovaná entita nemá moduly; v `IWorldQuery` je jako `WorldEntityKind.Threat` (nebo jiný druh podle předvolby).

### 7.3 Adaptér svět na vnímání (`PerceptionAdapter`)

Pro každého pozorovatele a každou jinou entitu (organismus nebo skriptovanou) v každém tiku fáze A:

1. Vzdálenost z poloh snapshotu, azimut `Atan2(dx, dz)` ve stupních, 0° = +Z, po směru hodinových ručiček (stejná konvence jako `Heading8` a `StimulusRules.IsInVisionCone`).
2. Činnost cíle pro vnímání (`PerceptionActivity`) z jeho režimu pohybu: `Sneak` na `Sneaking`, `Walk` na `Walking`, `Trot` na `Trotting`, `Run` na `Running`, `Sprint` na `Sprinting`, stojící (bez cíle pohybu) `Standing`; `Crawl` nemá protějšek, mapování **[pracovní]** na `Sneaking` s ověřením proti specifikaci M04 v H1. Skriptovaná entita nese činnost v konfiguraci.
3. Výstupy cíle `GetEffectiveOutputs(activity)` (u skriptované entity z konfigurace druhu), vstupy pozorovatele `GetEffectiveInputs()`.
4. Efektivní poloměry `StimulusRules.EffectiveVisionRadius`, `EffectiveHearingRadius`, `EffectiveSmellRadius` a síla `StimulusRules.StrongestStimulus` (výseč podle `HeadingDegrees` pozorovatele, tedy po 45°, N4).
5. Zdroj podezření = entita s nejsilnějším podnětem: `SetOngoingStimulus(t, id, smysl, síla, PerceptionTargetInfo)`; bez podnětu síla 0 (vyčistí ongoing). `PerceptionTargetInfo` nese id instance, klíč druhu a štítky druhu z konfigurace entity (např. `dravec`, `hrozba` pro vlka).
6. `ReplacePerceived` se všemi entitami se silou větší než 0, řazeno podle síly sestupně, pak podle id; vztah z `GetRelation(PerceptionTargetInfo)`.
7. Adaptér běží **každý tik** [pracovní]; prototyp s tímto frekvenčním nastavením fungoval. Alternativa (jen v kadenci vnímání, 1 s) je otevřený bod 14.4.

### 7.4 Čtení stavu bez reflexe

Karty a snímky čtou výhradně veřejné rozhraní (sekce 1). Konfigurace, kterou zvenčí nejde přečíst (N2), se zobrazuje z DTO relace. Rychlost z rozdílu poloh (N9), závazek z `BehaviorState.ActionStartedTick` plus `DecisionParameters.CommitmentTicks`, odložený záměr z `BehaviorState`.

## 8. JSON kontrakty a endpointy

Všechny kontrakty jsou DTO v `Willage.Organism.DebugHarness.Core`, serializace `System.Text.Json` (camelCase, výčty jako řetězce). TS typy v `tools/debug-harness-ui/src/contracts.ts` jsou ručně vedené zrcadlo; shodu hlídá **golden soubory**: C# test serializuje vzorová DTO do `tools/debug-harness-ui/test/golden/*.json` (a porovná s uloženými), TS test je načte a ověří povinná pole.

### 8.1 DTO (přehled)

- `SceneConfigDto`: `schemaVersion`, `tickHz` (10), `terrain`, `resources[]` (`id`, `kind` Food/Water, `x`, `z`, `available`), `entities[]`.
- `EntityConfigDto`: `id`, `kind` (`organism` nebo `scripted`), `spawnTick` (výchozí 0), `start` (`x`, `z`, `heading`), `species` (`SpeciesDto` nebo id předvolby), `needsInitial` (hlad, žízeň, únava, bezpečí, sociální), `decisionConfig`, `decisionParameters`, `activitiesConfig`, `script` (pro skriptovanou: `waypoints[]` nebo `velocity`, `perceptionActivity`, `tags[]`, `speciesKey`).
- `OverrideDto`: `tick`, `entityId` (nebo `resourceId`), `kind`, `need`, `value`, `x`, `z`, `mode`, `active`, `seq` (pořadí vytvoření, přidělí server).
- `FrameDto` (jedna entita, jeden tik): `tick`, `entityId`, `x`, `z`, `headingDeg`, `mode`, `hasTarget`, `targetX/Z`, `speedMps`, `hunger`, `thirst`, `fatiguePoints`, `safety`, `social` (nullable), `fatigueStage`, `hungerLevel`, `thirstLevel`, `phase`, `suspicion`, `perceivedCount`, `ongoingSourceId`, `activityId`, `workflowStep`, `outcome`, `arrived`, `elapsedTicks`.
- `CardsDto` (jedna entita, tik T): `needs`, `perception` (vstupy, výstupy, efektivní poloměry vůči sledovaným cílům, vnímané entity), `decision` (`layer`, `forcedActivity`, `current`, `deferred`, `commitmentUntilTick`, `lastDecision` s kandidáty, volitelně `whatIf` s kandidáty z inspekčního replaye), `workflow` (`workflowId`, `step`, `transitions[]` z X8 s označením poslední použité, `progress`), `activities` (`lastStepResult`, `activitiesState` a mapování na klíče), `movement`.
- `CandidateDto`: `activityId`, `target`, `origin`, `trigger`, `triggerSource`, `needStrength`, `targetValue`, `distanceFactor`, `costTime/Fatigue/Material`, `costWeightTime/Fatigue/Material` (z konfigurace nebo záznamu), `weight`, `multiplier`, `score`, `admissible`, `rejection`, `rejectionText` (česky), `selected`.
- `LogDto`: `decisions[]` (s kandidáty), `transitions[]`, `events[]`, `droppedCandidates`, sloučené pořadí (tik, id entity, pořadové číslo).
- `ExportDto`: `schemaVersion`, `harnessVersion`, `runtime` (`RuntimeInformation`), `gitCommit` (pokud je k dispozici), `presetId` (nebo null), `scene` (`SceneConfigDto`), `overrides[]`, `horizonTicks`, `controlHash`, `checkpoints[]` (tik, hash).

### 8.2 Endpointy (REST, JSON, jen `127.0.0.1`)

| Příkaz | Metoda a cesta | Význam |
|---|---|---|
| presets | GET `/api/presets` | seznam předvoleb s popisem, co ukazují |
| preset | POST `/api/sessions` s `{ presetId }` nebo `{ scene }` | vytvoří relaci z předvolby nebo konfigurace, vrátí `sessionId` a stav |
| stav | GET `/api/sessions/{id}` | konfigurace, přepisy, horizont, aktuální tik |
| step | POST `/api/sessions/{id}/step` `{ ticks }` | posun aktuálního tiku (+1, +10, +100), případné prodloužení horizontu |
| seek | POST `/api/sessions/{id}/seek` `{ tick }` | skok na tik (čtení uložených snímků) |
| runToEvent | POST `/api/sessions/{id}/run-to-event` `{ kind, entityId?, maxTicks }` | běží do události: `IntentSelected`, `IntentInterrupted`, `IntentCompleted`, `ForcedRestTriggered`, `TargetLost`, přechod fáze na `Detected`, změna kroku workflow, změna výsledku provádění; vrací tik události nebo důvod zastavení |
| patch | POST `/api/sessions/{id}/patch` `{ overrides: [...] }` nebo DELETE `.../overrides/{seq}` | přidá nebo odebere přepisy, přepočítá běh 0 až horizont, vrací nový hash |
| addEntity | POST `/api/sessions/{id}/entities` `{ entity }` | přidá organismus nebo skriptovanou entitu na výchozí polohu, reset a replay |
| config | PUT `/api/sessions/{id}/entities/{entityId}/config` | změna konfigurace entity (nová kompozice), reset a replay (H3) |
| frame | GET `/api/sessions/{id}/frames?from=&to=&entity=` | snímky pro vykreslení |
| cards | GET `/api/sessions/{id}/cards?tick=&entity=&whatIf=` | karty modulů (7.1) |
| log | GET `/api/sessions/{id}/log?from=&to=&entity=` | tříproudový log |
| export | GET `/api/sessions/{id}/export` | `ExportDto` |
| import | POST `/api/import` `{ export }` | načte záznam, přehraje a vrátí shodu hashe (`reproduced`, první neshodný kontrolní bod) |

Chyby: HTTP 400 s `{ error, detail, module? }` (původní text výjimky), 404 pro neznámou relaci, 409 při překročení stropu horizontu nebo logu. Server je jednoprocesový, relace zamykané po jedné.

## 9. Presety (pracovní testovací stavy)

Každý preset nese konfiguraci, vstupy, přepisy a popis, co ukazuje a jaká je hranice platnosti. Označeno **[pracovní]**.

1. **SCN.07 (jelen plus skriptovaný vlk)** [pracovní]. Převzato z `RunScenario07` (`ActivitiesTests.Slice3B.cs`): jelen s hladem 70, žízní 50, únavou 20; činnosti rozhodování `Eat`, `Drink`, `Rest`, `Idle`; provádění `Escape`, `Eat`, `Drink`, `Rest`; `CommitmentTicks = 1000`, účinek `Eat` 200 a `Drink` 300 bodů za herní hodinu; zdroje `pastvina` (4, 0) a `potok` (−4, 0). Vlk se objeví v tiku, ve kterém jelen poprvé dosáhne kroku `ST.Eat.Eating` po druhém hladovění (tik se při přípravě presetu určí během a zapíše do presetu; test ověří, že v tom tiku je opravdu v tomto kroku). **Rozdíl proti testu:** harness používá reálné `PerceptionModule`, ne `StubPerception`, takže kritéria jsou kvalitativní (pořadí `Eat`, `Drink`, `Rest`, nakonec `Escape`, přechody workflow v logu, útěk končí na `FleeSafeDistanceM` nebo důvodem `ThreatOutOfSight`/`ThreatGone`), ne shoda čísel s testem.
2. **Hranice 25 m a 30 m plus `TargetInDanger`** [pracovní]. Stojící `Detected` hrozba ve vzdálenosti, kterou posuvník mění; jelen je v `Eat` a pastvina leží 9 m od hrozby. Ukazuje: spuštění L1 pod `FleeTriggerDistanceM` (25 m), držení běžícího `Escape` do `FleeSafeDistanceM` (30 m), vyřazení cílů blíž než 30 m k `Detected` hrozbě důvodem `RejectionReason.TargetInDanger` a absenci kmitání (400 tiků `Eat`/`Drink` 9 m od hrozby bez kmitnutí; vzor testů `ActivitiesTests.AntiOscillation.cs`).
3. **Únava a kolaps** [pracovní]. Jelen (vytrvalost 13: `Rested` do 13, `Tired` do 26, `Exhausted` do 39, `FullyExhausted` do 52, nad 52 `Collapsed`) s únavou v pásmu `FullyExhausted` ukazuje L2 vynucený `Rest` a odložený záměr; přepis únavy přes `SetNeedValue` na `Collapsed` ukazuje zákaz pohybu (`Collapsed` nad `Escape`, rozhodnutí Jana 12. 12. 2026) a návrat po odpočinku.

Skriptovaný vlk se v `Presetech` 1 a 2 po bráně G0 může nahradit vlkem s činností `Hunt` z M06 (sekce 13).

## 10. Řez H1: jádro, API doplnění, presety, tenké HTTP/JSON

**Rozsah:**
1. Doplnění `IPotreby.SetNeedValue` podle sekce 4, `ZASADY_API.md`, regresní testy v `Willage.Organism.Tests`.
2. Projekty `Willage.Organism.DebugHarness` a `Willage.Organism.DebugHarness.Tests` (struktura v sekci 6).
3. Jádro session: `Scene`, `OrganismRig` (jelen a vlk ze stejných čísel jako `ReferenceCreatures`), `ScriptedEntity`, `PerceptionAdapter`, `SimulationRunner` (replay s přepisy), `RecordingLogSink`, `Timeline`, kontrolní hash a kontrolní body.
4. Presety 1, 2, 3 (sekce 9).
5. Tenké HTTP/JSON API: `presets`, `sessions` (preset), `step`, `seek`, `run-to-event`, `patch`, `frames`, `cards`, `log`, `export`, `import` (tj. kontrakty sekce 8, bez `addEntity` a `config`, které jsou v H3).

**Výstupy:** kód, testy, aktualizovaný `ZASADY_API.md`, report větve se seznamem změn povrchu a ověřených příkazů.

**Testy (`DebugHarness.Tests`, běžec `T.Is`):**
- **Determinismus:** pro každý z presetů 1 až 3 dva běhy dají shodný hash snímků i logu.
- **Přepis v T nemění 0 až T−1:** pro přepis `needValue` (hlad nahoru i dolů), `position`, `scriptedPosition` je hash kontrolních bodů a snímků do tiku T−1 shodný s během bez přepisu, od tiku T se liší.
- **Replay je souvislý běh:** hash běhu s přepisem v T přes replay je shodný se souvislým během, který přepis aplikuje v tiku T (druhá nezávislá cesta v testu).
- **Pořadí entit:** permutace pořadí přidání dvou organismů nezmění hash snímků jednotlivých entit (zamrzlý snapshot).
- **Živé propojení `PerceptionModule` na `Detected` na L1 `Escape`:** skriptovaný vlk se přiblíží; reálné vnímání přejde na `Detected`, harness pošle `NotifyEvent(Detected)`, v logu je `IntentInterrupted` s `Layer1Escape` a `IntentSelected` pro `ACT.Escape` v tiku přechodu fáze (nebo bezprostředně po něm); útěk končí `CompletionReason` podle sekce 9. (Pokrývá N12.)
- **Presety:** SCN.07 má v logu přechody `Eat`, `Drink`, `Rest`, `Escape` v tomto pořadí; preset 2 ukáže `TargetInDanger` u pastviny a bez kmitání; preset 3 ukáže L2 vynucený `Rest` a po přepisu na `Collapsed` zákaz pohybu.
- **Shoda druhů:** druhy sestavené harnessem mají stejné hodnoty (vytrvalost, sazby, poloměry vnímání, `SpeciesMovement`) jako `ReferenceCreatures` (test s referencí na testovací projekt).
- **Neodpovídající konfigurace:** chyby konstruktorů (např. `FleeTriggerDistanceM > FleeSafeDistanceM`) se vrátí jako 400 s původní zprávou, relace se nezmění.
- **Log:** `RecordingLogSink` nezahazuje; strop vrátí chybu, ne tiché zahazování. V krátkém běhu (SCN.07) paralelní zápis do `BufferedDecisionLogSink` dá shodný `ComputeHash` ve dvou během a `DroppedCount == 0`.
- **API:** smoke test přes `HttpClient` nad všemi endpointy H1; golden JSON se generují a porovnávají.
- **Výkon (orientačně, box):** replay 100 000 tiků dvou entit pod 2 s, snímek `frames` 10 000 tiků pod 200 ms.

**Kritéria hotovosti H1 (každé ověřitelné příkazem):**
1. `cd cs/Willage.Organism.Tests && dotnet run -c Release`: `OK N, chyb 0`, kde N je baseline z brány G0 plus nové testy `SetNeedValue`; alokační testy 0 B.
2. Grep veřejných typů (sekce 1.10 `ZASADY_API.md`): 117 typů beze změny (nebo hodnota po bráně G0), `SetNeedValue` doplněný v `ZASADY_API.md`; `python3 docs/Resources/Organismus/diagramy/kontrola_shody.py` OK.
3. `dotnet run -c Release --project cs/Willage.Organism.DebugHarness.Tests`: `OK N, chyb 0`.
4. `git diff <báze>..HEAD -- cs/Willage.Organism` obsahuje jen `IPotreby.cs`, `PotrebyModule.cs`; testy a dokumentace jinde.
5. Grepy z bodů 1 až 3 sekce 2 (zpětná závislost, reflexe, NuGet) jsou čisté.
6. Ruční spuštění `dotnet run --project cs/Willage.Organism.DebugHarness` a `curl` ukázky z reportu (vytvoření relace z presetu 1, `step`, `patch`, `export` a `import` se shodným hashem).
7. Report větve vyjmenuje každou změnu povrchu a nálezy N1 až N13 ověřené nebo doplněné.
8. Skeptický audit na téže větvi, opravy, merge `--no-ff` až po souhlasu Jana.

## 11. Řez H2: TypeScript UI, mapa shora, timeline, posuvníky

**Rozsah (`tools/debug-harness-ui/`, vanilla TypeScript, Vite, Canvas/SVG):**
1. **2D pohled shora:** body entit a zdrojů (jídlo, voda), popisky, převod světových souřadnic (+Z nahoru, osa X doprava, rotace po směru hodinových ručiček jako `Heading8`), zoom a posun. Kruhy: efektivní **sluch** a **čich** (z karty vnímání), **výseč zraku** s úhlem z `GetEffectiveInputs().VisionAngleDeg` (jelen 310°) a efektivním dosahem, natočená podle `Heading8` po 45° (poznámka N4 v UI), kruhy `FleeTrigger` 25 m a `FleeSafe` 30 m kolem **hrozby** (barevně odlišené). Model má kruhy a výseč, ne ovály.
2. **Timeline:** posuvník tiku, tlačítka `+1`, `+10`, `+100`, pole „skok na tik N“, **běž do události** (výběr druhu události z `runToEvent`), přehrávání 1× a 10×, zobrazení herního času (tik na herní minutu a hodinu z `ModuleCadence`), značky událostí z logu na časové ose.
3. **Posuvníky vstupů** s přepisem v tiku T (aktuální tik): hlad a žízeň **oběma směry** (`SetNeedValue`), únava, bezpečí, sociální (jen druhy se slotem), poloha hrozby (tažení bodu v mapě nebo čísla), rychlost skriptované hrozby, poloha jelena. Změna vytvoří `Override` v tiku T, zavolá `patch` a UI se překreslí z nových snímků. Seznam přepisů s možností odebrání.
4. **Označení:** každá změna, která není přepis, ale vyžaduje novou kompozici, se v H2 nenabízí (je v H3).

**Testy a ověření bez prohlížeče** (na boxu není prohlížeč):
- `npm ci`, `npm run build` (Vite build prochází, TypeScript `strict` bez chyb), `npm test` (vestavěný test runner Node nad `.ts` pomocí odstraňování typů v Node 24, ověřit v H2; jinak minimální závislost navíc, o které rozhodne Jan).
- **Čisté funkce bez DOM:** transformace souřadnic a úhlů (azimut 0° = +Z po směru hodinových ručiček, `Heading8` na úhel), generátor kreslicích příkazů pro snímek (`buildDrawList(frame, cards)`) vrací kruhy a výseče s poloměry a úhly přesně podle DTO; testováno bez Canvas.
- **Kontrakty:** golden JSON z C# testů se načtou a ověří (sekce 8).
- **Smoke skript** `tools/debug-harness-ui/scripts/smoke.mjs` proti běžícímu harnessu: vytvoří relaci z presetu 1, `seek`, `patch` s přepisem hladu nahoru i dolů v tiku T, ověří shodu snímků před T a rozdíl po T.
- **Ruční ověření v prohlížeči** (Jan nebo agent s prohlížečem, bod mimo možnosti boxu): přiložený kontrolní seznam (mapa se vykreslí, kruhy odpovídají číslům v kartě vnímání, posuvník hladu oběma směry mění průběh od T, +1/+10/+100 a skok fungují, běž do události zastaví na správném tiku).

**Kritéria hotovosti H2:** příkazy výše projdou; ruční kontrolní seznam odškrtnutý (nebo výslovně označený jako neověřený na boxu); žádná logika simulace v TS (grep na vzorce útěku a skóre je prázdný); skeptický audit a merge až po souhlasu Jana.

## 12. Řez H3: karty modulů, workflow, konfigurace, další organismus, export a import

**Rozsah:**
1. **6 karet modulů** (z `CardsDto`), s vyznačením aktivního kroku a hran toku dat při tiku:
   - **Potřeby (M03):** hodnoty a stupně (`HungerLevel`, `ThirstLevel`, `FatigueStage`), naléhavost a důležitost, sprint.
   - **Vnímání (M04):** fáze, podezření, zdroj, vnímané entity se silou a vztahem, vstupy a výstupy, efektivní poloměry, vzdálenosti, `Detected`.
   - **Rozhodování (M06):** vrstva L1/L2/L3 (`CheckLayers`), vynucená činnost, **všichni kandidáti** přes `EvaluateCandidates` (a záznam posledního rozhodnutí z logu) s cílem, původem, spouštěčem, silou potřeby, hodnotou cíle, faktorem vzdálenosti, složkami ceny a jejich vahami, váhou, násobičem, skóre, příznakem přípustnosti, **důvodem vyřazení česky** (včetně `TargetInDanger`, `NonPositiveScore`, `CommitmentHeld`, `MissingMeans`, `LowerScore`), vítězem; závazek, odložený záměr, pauza honu. Zobrazení N6: „přípustný, ale skóre ≤ 0, prohrává s Idle“ se liší od „vyřazen: důvod“.
   - **Workflow:** aktivní krok, tabulka přechodů X8 aktivního workflow z `ActivityCatalog.WorkflowTransitions`, poslední použitý přechod, `Progress`.
   - **Provádění:** `StepActivity` výsledek, `ActivitiesState` a mapování na `action_outcome`, `action_arrived`, `action_elapsed_ticks`.
   - **Pohyb:** režim, povolené režimy, cíl, poloha, měřená rychlost, směr (`Heading8`).
2. **Tříproudový log** (rozhodnutí, přechody workflow, události) filtrovatelný podle entity a tiku, synchronizovaný s timeline.
3. **Menu konfigurace organismu:** editace `DecisionConfiguration` (činnosti z katalogu a jejich složky ceny a hodnota cíle, `HalfDistanceM`, váhy, `FleeSafe` a `FleeTrigger` jedním polem pro rozhodování i provádění), `DecisionParameters` (kadence, fáze, `ThreatUrgencyFloor`, `NoNeedStrength`, `CommitmentTicks`), `ActivitiesConfiguration` (provedené činnosti, tolerance dorazení, účinky `Eat` a `Drink`, `RestCompleteStage`, úrovně aktivity, režimy), parametry druhu (potřeby, vnímání, pohyb). **Změna konfigurace znamená novou kompozici, reset a replay, což UI řekne nahlas** před potvrzením a po něm („konfigurace se projeví od tiku 0, přepisy zůstávají“). Chyby validace konstruktorů se zobrazí beze změny textu.
4. **Přidání a načtení dalšího organismu:** endpoint `addEntity` (organismus z předvolby druhu nebo skriptovaná entita), výchozí poloha, počáteční potřeby, volitelný `spawnTick` (moduly se konstruují s `initialTick`, ověřit v H3 proti konstruktorům), reset a replay; výběr entity pro karty a posuvníky.
5. **Export a import reprodukovatelného záznamu:** `ExportDto` (preset nebo scéna, přepisy, horizont, kontrolní hash a kontrolní body, runtime); import záznam přehraje a ukáže „reprodukováno“ nebo první neshodný kontrolní bod a rozdíl platformy.

**Testy:**
- Golden JSON karet a logu; karta Rozhodování obsahuje u presetu 2 kandidáta s `TargetInDanger` a u SCN.07 záporné skóre s `NonPositiveScore` bez zaměnění za vyřazení.
- Změna konfigurace entity (např. `HalfDistanceM`, váha ceny) změní skóre kandidátů shodně s přímou kompozicí organismu v testu (druhá nezávislá cesta).
- Neplatná konfigurace vrátí 400 s původním textem a nezmění relaci.
- `addEntity`: dva organismy, hash každé entity nezávislý na pořadí přidání; skriptovaná entita se v `IWorldQuery` chová jako hrozba.
- Export a import: roundtrip dá shodný `controlHash` a všechny kontrolní body; úmyslně změněný přepis ukáže první neshodný bod.
- UI: čisté funkce karet (formátování důvodů vyřazení, rozlišení N6), smoke skript rozšířený o `config`, `addEntity`, `export`, `import`.

**Kritéria hotovosti H3:** příkazy ze sekcí 10 a 11 plus testy H3 projdou; ruční kontrolní seznam karet a konfigurace; report větve s aktualizovaným seznamem nálezů N1 až N13; skeptický audit a merge až po souhlasu Jana.

## 13. Harmonogram a brána před H1

Časování řídí Jan: **harness se staví až po dokončení M06.** Odhady časové náročnosti plán neuvádí.

| Krok | Podmínka | Výstup |
|---|---|---|
| 0. Plán (hotovo) | schválení Janem 13. 12. 2026 | tento soubor na `debug-harness` |
| 1. Dokončení M06 | všechny řezy M06 hotové a mergnuté do `main` (Jan) | nový `main` |
| 2. **Brána G0 před H1** | viz níže | upravený plán a souhlas ke startu |
| 3. H1 | G0 splněna | větev `debug-harness-h1` |
| 4. Audit a merge H1 | skeptický audit na téže větvi, souhlas Jana | merge `--no-ff` do `debug-harness` |
| 5. H2, audit, merge | po H1 | větev `debug-harness-h2` |
| 6. H3, audit, merge | po H2 | větev `debug-harness-h3` |
| 7. Merge `debug-harness` do `main` | výslovný souhlas Jana | harness a `SetNeedValue` v `main` |

**Brána G0 (před startem H1, provede manažer a nezávislý audit):**
1. Merge aktuálního `main` do `debug-harness` (bez konfliktů, bez cizích souborů).
2. **Re-baseline:** `dotnet run -c Release` v `Willage.Organism.Tests` (počet testů, 0 B alokací), grep veřejných typů a shoda se `ZASADY_API.md`, `kontrola_shody.py`. Čísla v tomto plánu (1 286, 117) se přepíšou skutečnými.
3. **Kontrola tohoto plánu proti API po M06:** pořadí tiku (plán M06 řezu 3, sekce 5.1 a jeho nástupci), podpis `IWorldQuery`, `ITerrainSurface`, `IPerception`, `IDecision`, `IActivities`, přidané události a důvody vyřazení, změny `DecisionTrace` a logu, nové činnosti v `ActivityCatalog`. Rozpory se opraví v plánu před implementací, ne tiše v kódu.
4. **Využití dokončených akcí z M06:** pokud M06 po dokončení provádí `Hunt` (a `Search`, `Pursue`, `Feed`, `Fight` podle toho, co bylo schváleno), posoudit, zda **vlk v presetech 1 a 2 není skriptovaná entita, ale organismus s `DecisionModule` a `ActivitiesModule`** (preset „vlk loví jelena“, vlastní potřeby vlka). Skriptovaná entita zůstává jako režim pro deterministické presety přesných vzdáleností (preset 2). Rozhodnutí a dopad na DTO (`EntityConfigDto` je již pro oba druhy připravené) se zapíše do plánu.
5. Ověřit, že `dotnet build` nového `Microsoft.NET.Sdk.Web` projektu projde offline (bez NuGet) a že `node` a `npm` jsou k dispozici; jinak nahlásit Janovi.
6. Souhlas Jana se startem H1 po zhodnocení bodů 1 až 5.

**Větve a práce (pravidla projektu):** každý řez má vlastní větev z `debug-harness`, na které je nejdřív uložený tento schválený plán, pak na ní pracuje druhý agent (cloud agentům se vždy zadává explicitní model), potom na téže větvi proběhne skeptický audit a opravy, a po souhlasu Jana merge `--no-ff`. Do `main` jen s výslovným souhlasem Jana, bez GitHub Actions. Kvalita před úsporou usage (Jan 12. 12. 2026).

## 14. Otevřené body a rizika

1. **Brána G0, bod 4:** vlk s `Hunt` místo skriptovaného (závisí na rozsahu M06).
2. **Kam jde `SetNeedValue`:** plán počítá s H1 a mergem spolu s harnessem; alternativa je malá samostatná větev z `main` dřív. Rozhodne Jan při schvalování H1.
3. **Horizont a paměť:** strop 200 000 tiků je pracovní; při více entitách se přehodnotí (snímek na entitu řádově 100 B).
4. **Adaptér vnímání každý tik, nebo v kadenci 1 s:** pracovně každý tik (prototyp fungoval); rozdíl v chování ověřit v H1 a případně změnit na volitelný parametr.
5. **Mapování `Crawl` na `PerceptionActivity`:** chybí protějšek; pracovně `Sneaking`, ověřit proti M04.
6. **Hash mezi platformami:** není zaručen (matematické funkce); export nese runtime, UI varuje.
7. **UI bez prohlížeče na boxu:** H2 a H3 mají ruční kontrolní seznam; plné ověření vyžaduje Jana nebo agenta s prohlížečem.
8. **Test runner pro TS:** vestavěný Node test na `.ts` se ověří v H2; případná nová dev závislost vyžaduje souhlas.
9. **Spawn entity v tiku T (`spawnTick`):** předpoklad, že konstruktory modulů s `initialTick` stačí pro skutečnou kompozici v tiku T, ověřit v H3; jinak jen `spawnTick = 0`.
10. **N1 až N13** zůstávají nálezy pro budoucí řezy; žádný se v H1 až H3 neřeší.
