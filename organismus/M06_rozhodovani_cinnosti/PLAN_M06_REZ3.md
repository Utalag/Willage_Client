> **UZAVŘENO.** Řez 3 je dokončený a sloučený do `main`. Tento plán zůstává jako záznam rozhodnutí a auditu, není to pokyn k další práci. Označeno při úklidu repa 2026-12-14, viz `docs/UKLID_REPA.md`.

<!-- Aktuální výchozí stav větve m06-rez-3b -->
> **Výchozí stav této větve (`m06-rez-3b`, aktualizováno 2026-12-12 po mergi 3A):**
> - Větev vychází z `origin/main` na commitu `ef5c34e` (`Merge branch 'm06-rez-3a' into main`). Řezy 1, 2A, 2B i 3A jsou už v `main`.
> - Výchozí testy na `main`: **OK 1 162, chyb 0**, 0 B alokací (`ConcurrentGarbageCollection=false` v test runneru), `kontrola_shody.py` OK, 116 veřejných typů sedí na `docs/Resources/Organismus/ZASADY_API.md`.
> - Z 3A je v `main` hotové: `MovementModule.GetAllowedModesCore` (0 B), provádění `Idle` a `Rest` (včetně opravy B1 a `StartFatigueStage`), `Collapsed` nad `Escape` (X6), držení `Escape` a vynuceného `Rest`, validace `TryAdvanceWorkflow` (X8) i `ImportState`, `IntentState.Sequence`.
> - **Po auditu 3B (13. 12. 2026):** L1 jen pro hrozbu blíž než bezpečná vzdálenost (B1 varianta A) s prostorovou hysterezí a vyřazením nebezpečných cílů L3 proti kmitání (A + B), důvod dokončení útěku v `IntentCompleted` (D2) a potvrzený přísnější konec útěku podle dosahu vidění (D3) popisuje sekce 14.
> - Rozsah této větve: implementace **řezu 3B** (provádění `Escape`, `Eat`, `Drink`, čímž zmizí i přechodná smyčka `Escape` z 3A, a ověření bezpečné vzdálenosti vs dosah vidění pod 30 m), následný skeptický audit přímo na této větvi a po souhlasu Jana merge `--no-ff` do `main`.

# Plán řezu 3 modulu M06: krok workflow, strana jelena (opraveno)

Stav: opravený plán po auditu 12. 12. 2026. Jan 12. 12. 2026 schválil
všechny doporučené opravy a možnosti auditu (pokyn „Oprav chyby v kódu
a implementuj doporučené možnosti a úpravy“). Rozhodnutí Jana jsou
v sekci 2 označená **[rozhodnutí Jana 12. 12. 2026]**. Pracovní hodnoty
jsou v sekci 6, vědomé odklady v sekci 7, zbývající otevřené body
v sekci 11. Plán navazuje na opravený plán řezu 2
(`/workspace/audit-batch2/plan-m06-rez2-opraveno.md`) a na zásady API
(`../ZASADY_API.md`).

Přehled oprav proti původnímu plánu:

1. Dokončení a selhání jen přes `NotifyEvent`, bez `CompleteIntent`/`CancelIntent`
   z provádění (sekce 4.2). Původní pořadí zdvojovalo ukončení záměru.
2. Pravidlo držení Escape a vynuceného Restu proti L3 (sekce 4.8).
3. Přesný popis `MovementModule.Step`: při mezeře dohání tiky smyčkou
   (sekce 5.1, tabulka 5.6).
4. Přesný dopad na testy po opravené 2A: 4 volání konstruktoru činností,
   2 aserce `OwnedValues.Count == 0`, 1026 testů (sekce 1.1, 4.3).
5. Jednotky Eat/Drink v herních hodinách, `ResourceId` v 2B, Escape bez
   WorldQuery odmítnut při sestavení, `Progress` mimo log a hash,
   monotónní pořadové číslo záměru, mapování `ActivityKind`, validace
   `TryAdvanceWorkflow` proti tabulce X8.

## 0. Kontext, zdroje a předpoklady

### 0.1 Zdroje pravdy

- Repo `~/workspace/willage-client`, `origin/main` `7ea2fbd`
  (řez 1 mergnutý Janem). Větev `m06-rez-2a` je po auditu opravená
  (11 commitů nad `7ea2fbd`, mbox `m06-rez-2a-opraveno.mbox`), čeká na
  Janův souhlas s merge, není mergnutá ani pushnutá.
- Plán řezu 2: `plan-m06-rez2-opraveno.md` (dráha řezů, rozhodnutí Jana,
  odchylky sekce 9, pravidla práce sekce 11).
- Zásady API: `../ZASADY_API.md` (závazná pravidla od 12. 12. 2026).
- Specifikace na `origin/main`:
  `docs/Resources/Organismus/M06_rozhodovani_cinnosti/M06_rozhodovani_cinnosti.md`
  a `docs/Resources/Organismus/KONCEPT_ORGANISMU.md` (X5 katalog činností,
  X6 události a přerušení, X8 workflow WF/ST/TR, X9 scénář SCN.WD,
  X11 otevřené body).
- Kód na `origin/main`: `cs/Willage.Organism`,
  testy `cs/Willage.Organism.Tests`. `AGENTS.md` v repu.
- Auditní checklist `audit-planu-a-kodu`: každé tvrzení o kódu níže je
  ověřené čtením repa na `origin/main`, případně na opravené větvi
  `audit-m06-rez-2a`, a je tak označeno.

### 0.2 Předpoklad: stav po řezu 2B

Řez 3 běží až po větvi 2B podle plánu řezu 2. Plán proto předpokládá
tvary, které 2B teprve vytvoří. Každý takový předpoklad je označený
**[předpoklad 2B]** a před startem řezu 3 se ověří proti skutečnému
kódu po merge 2B; pokud se tvar liší, plán se před implementací opraví,
ne tiše přizpůsobí v kódu:

1. **[předpoklad 2B]** Kandidáty sestavuje `DecisionModule` z katalogu
   činností jako dat konfigurace (`ActivityDefinition`, `DecisionConfiguration`
   z 2A), skóre je utilita s odečtenou normalizovanou cenou (OPEN.15),
   kandidát se skóre ≤ 0 prohrává s `Idle`, závazek a hystereze drží
   `score_at_selection`.
2. **[předpoklad 2B]** Testovací šev řezu 1 (`SetTestCandidates`,
   `ClearTestCandidates`, `HasTestCandidate`) je odstraněný. Ověřený rozsah
   (vyhledáním): volání `SetTestCandidates` je na mainu 13 ve 3 souborech
   (`ScenarioTests.cs` 5, `ScenarioTests.EventPaths.cs` 6,
   `ScenarioTests.Escape.cs` 2), po opravené 2A 16 ve 4 souborech (navíc 3
   v `DecisionAssemblyTests.cs`, test kapacity); všech výskytů metod ševu
   je 18, resp. 21. Všechny jsou v 2B přestavěné na skutečné sestavování. Scénáře
   SCN.01 až SCN.06 procházejí.
3. **[předpoklad 2B]** `EvaluateCandidates(long tick, Span<IntentOption> destination)`
   existuje na `IDecision` bez alokací.
4. **[předpoklad 2B]** `IntentTarget` nese `ResourceId` (id zdroje u cíle Bod
   ze sestavování Eat/Drink, prázdné u ostatních cílů) a totožnost cíle
   Bod se porovnává podle `ResourceId`, když je vyplněné
   **[rozhodnutí Jana 12. 12. 2026: ResourceId do 2B]**.
5. **[předpoklad 2B]** Síla kandidáta `NeedStrength` je v rozsahu 0 až 1
   (naléhavost krát důležitost, oříznuto; zavedeno už opravou 2A)
   a 2B s ní počítá ve skóre.
6. **[předpoklad 2B]** Mermaid diagram, generátor a kontrola shody
   odpovídají kódu po řezu 2.
7. Z opravené 2A (ověřeno na větvi `audit-m06-rez-2a`, 11 commitů nad
   `7ea2fbd`, 17 souborů, +1629/−60, jen `cs/`): katalog činností jako
   data konfigurace, bezalokační `IWorldQuery`, `IPotreby.HasNeed(NeedId)` a
   `GetImportance(NeedId)`, `hunt_pause_until_tick` v `DecisionModule` s
   `IDecision.SetHuntPauseUntil(long tick)`, kapacita kandidátů 16
   s vyhrazeným slotem pro `Idle` podle skutečného obsahu bufferu,
   sestavování kandidátů a přípustnost, totožnost záměru Entita podle id,
   zdrojové činnosti bez pohybu vyřazené `MissingMeans`, aktuální Escape
   mimo L3, `Configuration` a `WorldQuery` na `DecisionModule` jako `internal`.
   Testy po opravené 2A: **1026** (954 na mainu + 72 nových), 0 chyb,
   ověřeno během 12. 12. 2026.

### 0.3 Dráha řezů (kontext)

1. Kostra rozhodování: hotovo, mergnuto.
2. Kandidáti a utilita: 2A hotová a po auditu opravená, 2B popsaná v plánu řezu 2.
3. **Tento řez: krok workflow (`StepActivity`), WF.Escape, WF.Rest,
   WF.Idle, jelen s vlastními potřebami.** Scénář SCN.07.
4. Lov: WF.Hunt výřez, `chase_started_tick`, pauza po vzdání honu.
5. Krmení a mrtvola: WF.Feed.
6. Přerušení bojem a obnova.

## 1. Ověřený stav repa

### 1.1 Kód na `origin/main` a opravené 2A (ověřeno čtením)

- `IActivities : IOrganismModule` vystavuje jen `IDecision Decision`.
  `ActivitiesModule` má konstruktor `ActivitiesModule(IDecision decision)`,
  povinnou závislost `rozhodovani`, volitelné závislosti deklarované
  jako pohyb, potřeby a vnímání, ale tyto moduly **nejsou injektované**,
  konstruktor je nepřijímá. `OwnedValues` je prázdné
  (`Array.Empty<string>()`), kadence `ModuleCadence.EveryTick`.
  XML dokumentace výslovně říká, že `StepActivity` a klíče provádění
  patří řezu 3 a 4 a v řezu 1 se nedeklarují, aby nevznikl dluh
  mrtvých klíčů C14/DEV.27.
- `IDecision : IOrganismModule` vystavuje `Needs` (`IPotreby`),
  `Perception` (`IPerception?`), `Movement` (`IMovement?`), `EntityId`,
  `Parameters`, `LogSink` a operace `Update`, `SelectIntent`,
  `CheckLayers`, `GetCurrentIntent`, `GetDecisionTrace`,
  `CompleteIntent`, `CancelIntent`, `UpdateTarget`, `NotifyEvent`,
  `ExportState`, `ImportState`; po 2A `SetHuntPauseUntil`.
  **Nevystavuje** `IWorldQuery`, konfiguraci rozhodování, posun kroku
  workflow ani veřejný zápis přechodů a událostí pro modul činností.
  Potřeby, pohyb a vnímání téhož jedince jsou pro `ActivitiesModule`
  dostupné přes `Decision.Needs`, `Decision.Movement`, `Decision.Perception`:
  tentýž objekt, žádná duplicitní injekce ani nové kontroly identity
  ve fasádě pro tyto tři.
- **Chování ukončovacích operací (ověřeno, podstatné pro sekci 4.2):**
  - `CompleteIntent(tick)` zavolá `FinishCurrent` (událost IntentCompleted
    s producentem `cinnosti`, přechod ven z workflow, vyčištění záměru)
    a pak **odložený záměr naslepo obnoví**: nastaví ho jako aktuální,
    zapíše vstupní přechod a událost IntentSelected. To je v rozporu
    s OPEN.14 (odložený záměr se znovu hodnotí jako kandidát).
  - `CancelIntent(tick)` zapíše IntentInterrupted s důvodem Cancelled,
    přechod ven a vymaže aktuální **i odložený** záměr.
  - `NotifyEvent(WorkflowCompleted)` zavolá `FinishCurrent` a pak
    `SelectIntent`; odložený záměr nechá jako kandidáta.
    `NotifyEvent(WorkflowFailed)` zapíše přechod ven, vyčistí aktuální
    záměr (odložený ponechá) a přepočítá. `NotifyEvent(TargetLost, targetId)`
    zapíše TargetLost s producentem `cinnosti`, při shodě cíle přechod
    ven a vyčištění, pak přepočet.
- `DecisionModule.Update(tick)` v kadenci vždy volá `SelectIntent`;
  `CheckLayers` dává L1 při `Detected` a vnímané entitě mimo whitelist
  se silou > 0, L2 od `FullyExhausted`, jinak L3. Žádné držení běžícího
  záměru proti L3 dnes neexistuje (sekce 4.8).
- `BehaviorState` drží klíče rozhodování z M06.S2 (13 na mainu, po 2A
  14 včetně `hunt_pause_until_tick`). Klíče `workflow_step` a
  `current_workflow` vlastní `rozhodovani`. Klíče provádění činností
  v kódu neexistují. Tabulka přechodů X8 (TR.Escape, TR.Rest, TR.Eat,
  TR.Drink, TR.Idle) v kódu neexistuje; `ActivityCatalog` zná jen
  workflow činnosti a počáteční krok (`StartStepFor`).
- `CheckLayers` vytváří cíl L1 útěku jako entitu s id hrozby a
  souřadnicemi x = z = 0, protože `PerceivedEntity` nese jen
  `EntityId`, `Strength`, `Relation`. Souřadnice hrozby tedy
  v aktuálním záměru nejsou; provádění útěku je získá přes
  `IWorldQuery.TryGetEntity` (sekce 4.4). Souřadnice 0,0 se nikdy nesmí
  použít jako poloha hrozby.
- `IntentTarget` nese druh cíle, id a souřadnice x/z; `IntentTarget.Point(x, z)`
  má prázdné id. Cíle Eat/Drink sestavené v 2A jsou body na poloze zdroje
  bez id zdroje, přestože `WorldResourceInfo.ResourceId` existuje. Doplnění
  `ResourceId` je v 2B **[předpoklad 2B]**.
- `IntentState` vystavuje činnost, cíl, skóre při zvolení, tik zvolení,
  plánované tiky, přerušitelnost, workflow a krok workflow. Pořadové
  číslo záměru neexistuje (sekce 4.2).
- Log má tři proudy (`DecisionLogEntry`, `WorkflowTransitionLogEntry`,
  `DecisionEventLogEntry`, `IDecisionLogSink`, nulový a bufferovaný
  sink). Pořadové číslo záznamů a metody zápisu jsou soukromé
  v `DecisionModule`; modul činností dnes **nemůže** zapsat přechod
  workflow ani událost se společným pořadovým číslem (návrh v sekci 4.2).
- `IMovement` vystavuje polohu, režim pohybu, cíl pohybu,
  `MoveToward`, `MoveAway`, `Stop`, `SetMode`, `SetPosition` a
  `Step(long tick, ITerrainSurface terrain)`. `ITerrainSurface.IsPassable(x, z)`
  je kontrakt terénu. `MoveAway` míří na horizont 1000 m od bodu,
  od kterého se utíká. **`MovementModule.Step` (ověřeno):** tik zpět
  vyhodí výjimku, opakované volání v témže tiku nic nedělá, a při mezeře
  **dohání všechny chybějící tiky smyčkou**
  `for (t = _lastStepTick + 1; t <= tick; t++)`, tedy N kroků pohybu
  za mezeru N tiků.
- **Alokační nález (ověřeno):** `MovementModule.GetAllowedModesCore()`
  alokuje nový `List<MovementMode>`, prochází `IReadOnlyList`
  `AvailableModes` přes `foreach` (enumerátor) a řadí `Sort` s lambdou.
  Volá se z konstruktoru, z `SetMode`, z vnitřní úpravy režimu,
  z veřejného `GetAllowedModes()` a z kroku pohybu, když existuje cíl
  pohybu a jedinec není v kolapsu. Volání reálného `IMovement.Step`
  s cílem každý tik proto dnes nesplní 0 B v ustáleném tiku.
  Řeší ho sekce 4.6 (rozhodnutí Jana: refaktor v 3A).
- `IPotreby` vystavuje hlad, žízeň, body únavy, bezpečnost, sociální
  kontakt, stupeň únavy, naléhavost, sprint a operace `Update`,
  `ReportActivity`, `SatisfyNeed`, `AddFatigue`, `RaiseSafety`,
  `Rest`, `Sleep`, `BeginSprint`, `EndSprint`; po 2A `HasNeed`
  a `GetImportance`. Sémantika ověřená v kódu:
  - `SatisfyNeed(tick, need, points)` odmítá `NeedId.Fatigue`
    výjimkou; únava se snižuje jen přes `Rest`/`Sleep`.
  - `Rest(tick, hoursRested)` a `Sleep` berou **herní hodiny**;
    `Rest` násobí obnovu `RestEffectFactor` druhu.
  - `ReportActivity(tick, ActivityKind, activityLevel)` nastaví trvalý
    druh a úroveň činnosti, podle kterých roste únava při dalším
    posunu času; druh Rest navíc ukončí sprint. `ActivityKind` má
    hodnoty Rest, Walk, HeavyWork, Run, Trot, MentalWork (od větve
    `m03-sprint-fatigue` i Sprint); výchozí druh
    v `PotrebyModule` je Rest. Sazby únavy `FatigueRates.DefaultD3()`:
    Rest 0, Walk 1, HeavyWork 2, Run 30, Sprint 60, Trot 18 (MentalWork podle
    konstruktoru; do 2026-12-13 bylo Run 60 a Sprint se mapoval na Run).
  - **Dvojí obnova únavy nehrozí tak, jak tvrdil původní plán:**
    `ReportActivity(Rest)` únavu nesnižuje, jen ji nenechá růst (sazba 0)
    a ukončí sprint; body únavy snižuje jen `Rest(hours)`. Kontrakt
    sekce 5.3 a test přesné hodnoty zůstávají jako pojistka.
  - Modul pohybu `ReportActivity` nevolá; druh činnosti za běžící záměr
    hlásí provádění (sekce 4.5, mapování `ActivityKind`).
  - Hlad, žízeň a únava rostou v herních hodinách, sprintová fyzika
    v reálných sekundách. Herní den = 24 reálných minut, TimeScale 60;
    tik 10 Hz = 0,1 reálné s = 6 herních s; `TicksPerGameHour = 600`.
    Rychlosti pohybu jsou metry za reálnou sekundu a TimeScale na ně
    nepůsobí.
  - Stupně únavy podle poměru bodů únavy k výdrži: Rested ≤ 1,
    Tired ≤ 2, Exhausted ≤ 3, FullyExhausted ≤ 4, Collapsed > 4.
    FullyExhausted dovoluje jen plazení, Collapsed pohyb zakazuje.
- `IPerception.GetPerceived()` vrací `IReadOnlyList<PerceivedEntity>`;
  v hot-path se prochází indexovaným `for`, ne `foreach`.
- `OrganismFacade.Compose` kontroluje identitu objektů (6 kontrol
  `ReferenceEquals`): potřeby/atributy, výživa/potřeby, pohyb/potřeby,
  pohyb/atributy, rozhodování/potřeby, činnosti/rozhodování. Produkční
  orchestrace tiku ve fasádě neexistuje; pořadí volání modulů je
  kontrakt volajícího, resp. scénářového harnessu (sekce 5.1).
- **Testovací dopad (ověřeno vyhledáváním na opravené 2A):**
  - `new ActivitiesModule(...)` se volá **ve 4 místech**:
    `ScenarioTests.Composition.cs:33`, `ScenarioTests.cs:67`, `ScenarioTests.cs:86`
    a `DecisionAssemblyTests.cs:202` (přibylo v 2A). Na mainu jsou 3.
  - Aserce `IActivities.OwnedValues.Count == 0` jsou **2**:
    `ScenarioTests.cs:286` a `DecisionAssemblyTests.cs:205`. Obě se v 3A
    změní (sekce 4.3) a vyjmenují v reportu větve. `ScenarioTests.cs` navíc
    asertuje nepřítomnost `action_outcome` v klíčích rozhodování; ta aserce
    platí dál (klíč vlastní činnosti, ne rozhodování).
  - Počet testů po opravené 2A: 1026. Čísla řádků se po 2B ověří znovu.
  - Terény pro testy existují v `MovementTests.cs` (`OpenTerrain`, `CellTerrain`,
    `SeaRingTerrain`), ale nejsou sdílené; scénář řezu 3 si terén
    definuje nebo sdílení navrhne v reportu.
- Diagramy na mainu: `docs/Resources/Organismus/diagramy/` obsahuje
  `README.md`, `generuj_diagramy.py`, `kontrola_shody.py` a
  `m06-kostra-rozhodovani.mmd`. `kontrola_shody.py` na opravené 2A prochází
  (14 přechodů grafu, 8 TR id). Generované `.mmd` se ručně neupravují.

### 1.2 Specifikace (ověřeno na `origin/main`)

- M06.S1: `rozhodovani` vybírá záměr a sestavuje kandidáty; `cinnosti`
  provádí záměr krok za krokem včetně pohybu k cíli, účinků na
  potřeby, útěku do bezpečné vzdálenosti a hodnocení honu. M06 vlastní
  běžící záměr a stav workflow, záznam rozhodnutí a pauzu po honu.
  Nevlastní potřeby, vnímání, pohyb, preference, paměť, vazby, boj,
  zdraví, mrtvolu ani objekty světa.
- M06.S2, klíče provádění vlastněné modulem `cinnosti`:
  `action_outcome` (enum None, InProgress, Completed, Interrupted,
  Failed, Caught), `action_arrived` (bool), `action_elapsed_ticks`
  (long), `chase_started_tick` (long, −1 když honicka neběží).
  Které z nich řez 3 skutečně používá, ověřuje sekce 4.3.
- M06.S3 závislosti: činnosti povinně vyžadují rozhodování
  (SelectIntent/CompleteIntent/CancelIntent), volitelně volají pohyb
  (MoveToward/MoveAway/Stop), potřeby (SatisfyNeed/Rest/ReportActivity),
  čtou vnímání, přijímají události mrtvoly a zdraví. Rozhodování
  na činnostech nezávisí; směr závislostí cyklus netvoří a řez 3 ho
  nesmí obrátit.
- Operace: `StepActivity` (vstup tik a terén, výstup výsledek kroku
  a postup; předpoklad: aktuální záměr existuje, jinak nicnedělání;
  chyba: tik běží zpět, neznámá činnost znamená Failed),
  `GetProgress` (postup činnosti, nebo žádný), `ApplyActivityEffect`
  (uspokojení potřeby / odpočinek po dorazení k cíli),
  `CompleteIntent`, `CancelIntent`, `UpdateTarget` už v kódu existují.
- Události: IntentSelected a IntentInterrupted a ForcedRestTriggered
  a DecisionRecorded produkuje rozhodování; IntentCompleted
  a TargetLost produkují činnosti.
- X5 činnosti řezu 3: Eat (hlad, WF.Eat, zdroj existuje a je dosažitelný,
  dieta dovoluje potravu, cíl bod), Drink (žízeň, WF.Drink, zdroj vody,
  cíl bod), Escape (bezpečnost, WF.Escape, Detected a bezpečný bod
  dosažitelný), Rest (únava, WF.Rest, místo odpočinku dosažitelné nebo
  aktuální poloha, cíl bod), Idle (fallback, WF.Idle).
- X8 workflow:
  - WF.Escape: Start → EvaluateThreat → ChooseSafePoint → Running →
    SafeReached (TR.Escape.01–04), konec vrací řízení do M06.
  - WF.Rest: Start → FindPlace → LieDown → Resting → WakeUp
    (TR.Rest.01–04). **Rozpor ve specifikaci:** X8 značí WF.Rest
    a jeho stavy/přechody `v1=castecne`, zatímco M06.S11 a rozhodnutí
    OPEN.09 počítají vynucený i běžný Rest ve v1. Rozpor se v řezu 3
    neopravuje tiše; viz sekce 10.
  - WF.Eat: Start → FindSource → ChooseFood → Eating → Done
    (TR.Eat.01–04). WF.Drink: Start → FindSource → CheckSafety →
    Drinking → Done (TR.Drink.01–04).
  - WF.Idle: Start → Waiting (TR.Idle.01); Waiting je koncový stav,
    řízení se vrací do M06 při dalším rozhodnutí.
- X9: SCN.WD.02 jelen s hladem/žíznou/únavou (OPEN.09) se pase, pije,
  odpočívá. SCN.WD.08 jelen Detected, L1 Escape přeruší Eat, jelen
  uteče do bezpečné vzdálenosti 30 m, návrat do M06. SCN.WD.12 únava
  po honu, L2 vynucený Rest, návrat do M06 a nové rozhodnutí.
- X6 přerušení: boj přerušuje každou činnost včetně Rest a Escape;
  samotné zranění útěk nespouští; smrt a kolaps přerušují vše; ztráta
  cíle ruší záměr a M06 vybírá znovu. Obnova po přerušení je OPEN.07.
- Parametry: bezpečné vzdálenosti útěku rozhodnuté (sekce 2);
  `arrival_tolerance_m` pracovní, rozsah 0–10, podle druhu; kadence
  rozhodování cca 1 s rozhodnutá (OPEN.17), číslo pracovní;
  `commitment_ticks` pracovní 0.

### 1.3 Tvary z opravené 2A, na které řez 3 navazuje (ověřeno na větvi)

- `ActivityDefinition` nese: činnost, potřebu, trigger a trigger_src
  (OPEN.66), workflow, druh cíle, druh zdroje, druh cílové entity,
  složky ceny normalizované 0 až 1, `PlannedTicks`, přerušitelnost.
  **Nenese** velikost ani rychlost účinku na potřebu, režim pohybu,
  toleranci dorazení, bezpečnou vzdálenost, práh ukončení odpočinku
  ani kontrakt spotřeby zdroje. To vše řez 3 doplní jako data
  konfigurace (sekce 4.5), ne jako konstanty v modulu.
- `DecisionConfiguration` drží činnosti (navenek `Array.AsReadOnly`,
  uvnitř `ReadOnlySpan`), `half_distance_m` a váhy ceny. Výchozí činnosti:
  Hunt, Eat, Drink, Rest, Idle. Definice Escape existuje, ale jako běžný
  kandidát nevzniká (jen vynuceně vrstvou L1); aktuální ani odložený
  Escape se po opravě 2A mezi kandidáty L3 nepřidává. Slot pro
  konfiguraci v `OrganismDefinition` neexistuje.
- `IWorldQuery` má přesně dvě metody, obě bezalokační
  `bool TryGet...(..., out struct)`: entita podle id a nejbližší zdroj
  podle druhu (Food/Water) a polohy. Odpověď nese id, polohu a
  dostupnost. **Neexistuje** dotaz na bezpečný bod, místo odpočinku,
  zdroj podle id ani spotřeba zdroje; produkční implementace neexistuje,
  jen testovací stub.
- Sestavování v opravené 2A: Eat/Drink cílí na bod nejbližšího dostupného
  zdroje od vlastní polohy; bez modulu pohybu se svět neptá a kandidát
  dostane `MissingMeans`. Rest cílí na aktuální polohu, bez pohybu na
  žádný cíl. Síla kandidáta je oříznutá na 0 až 1. Totožnost aktuálního
  záměru Entita se porovnává podle id a poloha cíle se bere ze světa.
  Sestavování není v 2A zapojené do `SelectIntent`; zapojení je 2B
  **[předpoklad 2B]**.

## 2. Rozhodnutí vlastníka (Jan)

Plán je respektuje a nepřehodnocuje.

### 2.1 Rozhodnutí k řezu 3 **[rozhodnutí Jana 12. 12. 2026]**

Jan schválil všechna doporučení auditu plánu řezu 3:

1. **Rozdělení na 3A a 3B** (sekce 8).
2. **Bezalokační refaktor `MovementModule.GetAllowedModesCore`** jako
   samostatný commit větve 3A, bez změny veřejného kontraktu `IMovement`
   a bez změny chování (sekce 4.6).
3. **Dokončení a selhání jen přes `NotifyEvent`** (WorkflowCompleted,
   WorkflowFailed, TargetLost); provádění nevolá `CompleteIntent` ani
   `CancelIntent` (sekce 4.2).
4. **Držení Escape do SafeReached a vynuceného Restu do
   `RestCompleteStage = Tired`**; přerušit je smí jen L1 (u Restu)
   a později boj (sekce 4.8).
5. **`RestCompleteStage = Tired`** jako výchozí práh ukončení Restu.
6. **Jednotky účinku Eat/Drink: body potřeby za herní hodinu**, sladěné
   s M03 (sekce 4.5).
7. **`ResourceId` v `IntentTarget` už ve větvi 2B** **[předpoklad 2B]**.
8. **Konfigurace s Escape bez `IWorldQuery` se odmítne při sestavení**,
   ne smyčkou `Failed` za běhu (sekce 4.1, 4.5).
9. Díry kontraktů vyřešit podle auditu: `Progress` mimo log a hash
   s předepsanými vzorci, monotónní pořadové číslo záměru, explicitní
   mapování `ActivityKind`, validace `TryAdvanceWorkflow` proti tabulce
   X8 (sekce 4.1, 4.2, 4.5).

### 2.2 Dřívější rozhodnutí

- **Blok A (11. 12. 2026):** OPEN.01 samotářský vlk ve v1 (víc
  nezávislých vlků smí existovat); OPEN.02 práh L2 FullyExhausted,
  Collapsed je důsledkový stav, ne práh rozhodnutí; OPEN.09 jelen má
  ve v1 hlad, žízeň a únavu; OPEN.64 kandidáty sestavuje M06, svět
  odpovídá jen přes WorldQuery; OPEN.66 každá činnost má `trigger`
  a `trigger_src`.
- **OPEN.17:** kadence rozhodování cca 1 s plus okamžitý přepočet při
  událostech Detected, boj, ztráta cíle, dokončení a selhání workflow.
- **OPEN.15:** cena se od utility odečítá jako samostatný člen,
  převodní váhy jsou parametry.
- **OPEN.06:** Hledání kořisti končí časovým limitem (řez 4, řez 3
  se netýká).
- **OPEN.03:** názvy `IntentState`, `IntentCandidate`, `IntentOption`;
  `Action*` názvy se v novém kódu nevytvářejí.
- **OPEN.14 varianta B (12. 12. 2026):** útěk L1 ruší odložený záměr;
  po útěku rozhoduje M06 znovu. Odložený záměr vzniká přerušením L2
  a znovu se hodnotí jako kandidát.
- **Rozhodnutí k řezu 2 (12. 12. 2026):** pauza po honu vlastní
  `rozhodovani` s `SetHuntPauseUntil`; kapacita kandidátů 16
  (15 + vyhrazený Idle); složky ceny normalizované 0 až 1, Rest má
  `cost_fatigue = 0`, skóre ≤ 0 prohrává s Idle, oprava dvojího
  odečtu ceny u odloženého záměru; `IPotreby` se rozšiřuje read-only
  o `HasNeed(NeedId)` a `GetImportance(NeedId)`; `UnknownActivity`
  zůstává vyřazený kandidát, nepřípustné skóre je pevně `0.0`, nikdy
  `NaN`, kontrola diety a predátora výslovně odložená; řez 2 rozdělený
  na 2A a 2B, šev mizí až v 2B. Po auditu 2A téhož dne: síla kandidáta
  normalizovaná na 0 až 1, opravy 2A provedené před merge.
- **Zásady API (12. 12. 2026)** platí jako závazná pravidla; povrch se
  vyjmenovává, zúžení až u fasády pro Godot.
- **Bezpečné vzdálenosti útěku (10. 12. 2026):** laň/jelen 30 m,
  zajíc 20 m, vlk 30 m, člověk 35 m, skřet 30 m; porovnávají se
  s dosahem vidění.
- **Po ulovení následuje krmení**, hlad klesá krmením, ne okamžitě
  při ulovení; krmení je přerušitelné, mrtvola přetrvává jako zdroj
  (řez 5; řez 3 tomu nesmí bránit).
- **Postup implementace (11. 12. 2026):** logovací mechanismus pro
  hodnocení chování, stavů a událostí; základní řez první, rozšiřovat
  až po úspěchu předchozích; testovací scénáře od základního řezu
  k plnému modelu; Mermaid grafy aktuální a odpovídající kódu.
- **Organismus je obecný model**, konkrétní organismus určuje
  konfigurace. Jelen v řezu 3 je příklad promítnutý do modelu, ne
  zvláštní kód pro jelena. Žádné `if (jelen)` v modulu.
- **Mermaid místo draw.io (10. 12. 2026)**; `.mmd` je generovaný
  výstup, ručně se neupravuje.
- Produktová rozhodnutí jsou Janova; merge do main jen po jeho auditu
  a souhlasu.

## 3. Cíl a rozsah řezu 3

### 3.1 Cíl

Zvolený záměr se skutečně provádí krok za krokem: modul `cinnosti`
každý tik posune běžící workflow (WF.Escape, WF.Rest, WF.Idle,
WF.Eat, WF.Drink), pohne jedincem přes modul pohyb, po dorazení
uplatní účinek na potřeby, zapíše přechody a události do logu
a po dokončení/selhání vrátí řízení M06 k novému rozhodnutí.
Jelen s vlastními potřebami (OPEN.09) se pase, pije, odpočívá
a při Detected uteče do bezpečné vzdálenosti 30 m (SCN.07).

### 3.2 V rozsahu

1. `StepActivity` a `GetProgress` na `IActivities` s přesnými
   signaturami (sekce 4.1), včetně chování bez záměru, při neznámé
   činnosti, při tiku zpět, při opakovaném kroku v témže tiku
   a při mezeře více tiků.
2. Stav provádění v `ActivitiesModule`: klíče `action_outcome`,
   `action_arrived`, `action_elapsed_ticks` (sekce 4.3), uložení a obnovení
   stavu.
3. Kontrakt posunu kroku workflow s validací proti tabulce X8, zápisu
   přechodů a událostí se společným pořadovým číslem logu a pořadové
   číslo záměru (sekce 4.2).
4. Pravidlo držení Escape a vynuceného Restu proti L3 v `DecisionModule`
   (sekce 4.8).
5. WF.Idle, WF.Rest (běžný i vynucený L2), WF.Escape, WF.Eat, WF.Drink
   podle X8, s přechody TR.* v logu.
6. Účinky na potřeby po dorazení: Eat/Drink přes `SatisfyNeed` v bodech
   za herní hodinu, Rest přes `Rest` a `ReportActivity` podle kontraktu
   sekce 5.3, druh činnosti podle mapování `ActivityKind` (sekce 4.5).
7. Pohyb při provádění: `MoveToward` k bodovému cíli, `MoveAway`
   od hrozby, `Stop` po dorazení a bezpečí, krok pohybu řízený
   z `StepActivity` (sekce 5.1), včetně bezalokační opravy
   `MovementModule` (sekce 4.6).
8. Scénář SCN.07 (sekce 9.1), jednotkové testy provádění, regrese
   SCN.01 až SCN.06, alokace a výkon.
9. Mermaid graf workflow strany jelena, generátor a kontrola shody
   (sekce 9.4).

### 3.3 Mimo rozsah

Lov a WF.Hunt, `chase_started_tick`, nastavení pauzy po honu (řez 4);
krmení a mrtvola (řez 5); přerušení bojem a obnova po boji (řez 6,
OPEN.07); sociální osa, péče o tělo/Groom, teplo, rozmnožování,
migrace; produkční implementace WorldQuery nad světem hry;
orchestrace tiku celé simulace; změny specifikace (jen návrhy
v reportu, sekce 10).

## 4. Kontrakty

Signatury níže vycházejí ze schválených doporučení auditu
(rozhodnutí Jana 12. 12. 2026, sekce 2.1). Anglické názvy typů a metod,
česká XML dokumentace, české jen ModuleIds a klíče stavu. Veřejné
rozhraní modulu dědí `IOrganismModule`. Každý nový veřejný typ a člen
se vyjmenuje v reportu větve a doplní do seznamu povrchu v zásadách API.

### 4.1 `IActivities`: StepActivity, GetProgress, konstrukce

```csharp
public interface IActivities : IOrganismModule
{
    IDecision Decision { get; }

    /// <summary>M06.OP.StepActivity: jeden krok provádění běžícího záměru.</summary>
    ActivityStepResult StepActivity(long tick, ITerrainSurface terrain);

    /// <summary>M06.OP.GetProgress: postup běžící činnosti, nebo null.</summary>
    ActivityProgress? GetProgress(long tick);

    ActivitiesState ExportState();
    void ImportState(in ActivitiesState state);
}

public enum ActivityOutcome
{
    None, InProgress, Completed, Interrupted, Failed, Caught
}

public readonly record struct ActivityStepResult(
    ActivityOutcome Outcome,
    string? ActivityId,
    string? WorkflowId,
    string? WorkflowStep,
    long ElapsedTicks,
    double Progress);

public readonly record struct ActivityProgress(
    string ActivityId,
    string WorkflowId,
    string WorkflowStep,
    long ElapsedTicks,
    long PlannedTicks,
    bool Arrived,
    double Fraction);
```

- `ActivityOutcome` kopíruje enum klíče `action_outcome` z M06.S2 včetně
  `Caught`; v řezu 3 se `Caught` nikdy nenastavuje (patří řezu 4), ale
  enum se nedefinuje dvakrát ani ořezaně.
- **`Progress`/`Fraction` není součástí logu ani hashe.** Žádný proud logu
  postup nenese. Formát logu mění jen rozšíření události IntentCompleted
  o důvod dokončení (rozhodnutí Jana 13. 12. 2026, sekce 14). Postup je jen návratová
  hodnota `StepActivity` a `GetProgress`; determinismus postupu ověřují
  jednotkové testy rovností hodnot ze dvou běhů. Hodnota je vždy
  0 až 1, nikdy `NaN`. Vzorce jsou předepsané, ne „na implementaci“:

| Situace | `Progress` |
| --- | --- |
| Žádný záměr | 0 (`GetProgress` vrací null) |
| `PlannedTicks > 0` (kromě Escape) | `min(1, elapsed / planned)` |
| Eat, Drink před dorazením | 0 |
| Eat, Drink po dorazení | `clamp(1 − hodnota potřeby / 100, 0, 1)` |
| Rest před dorazením | 0 |
| Rest po dorazení | `clamp((4 − r) / (4 − h), 0, 1)`, kde r je poměr bodů únavy k výdrži a h horní mez poměru cílového stupně (Tired: 2, Rested: 1, Exhausted: 3); cílový stupeň je `RestCompleteStage`, nejvýš o stupeň lepší než stupeň při zahájení (oprava B1, sekce 13), při zahájení v Rested je to Rested |
| Escape | `clamp(vzdálenost k hrozbě / FleeSafeDistanceM, 0, 1)`; hrozba ve světě není: 1 |
| Idle | 0 |

- `ApplyActivityEffect` ze specifikace se v řezu 3 realizuje jako vnitřní
  krok `StepActivity` po dorazení, ne jako veřejná metoda, stejně jako
  CheckAdmissibility a ComputeScore v řezu 2.
- Konstrukce: potřeby, pohyb a vnímání se berou přes
  `Decision.Needs/Movement/Perception` (tentýž objekt, žádné nové kontroly
  identity ve fasádě). Nově se injektuje jen to, co `IDecision` nevystavuje:

```csharp
public ActivitiesModule(
    IDecision decision,
    IWorldQuery? worldQuery = null,
    ActivitiesConfiguration? configuration = null)
```

- **Bez konfigurace (`configuration == null`) je provádění vypnuté:**
  `StepActivity` vrací `None` bez pohybu, účinku a zápisu, `GetProgress`
  vrací null. Tím se 4 stávající volání `new ActivitiesModule(decision)`
  (sekce 1.1) nemění a chování řezů 1 a 2 zůstává. Klíče provádění
  (sekce 4.3) modul deklaruje vždy.
- **S konfigurací se při sestavení ověří úplnost** (výjimka
  `ArgumentException` s výčtem chybějících věcí, žádné selhání za běhu,
  zásady API sekce 7) **[rozhodnutí Jana 12. 12. 2026]**:
  1. Když má rozhodování vnímání (`Decision.Perception != null`), může L1
     vynutit Escape, proto ho `ActivitiesConfiguration.ExecutedActivities`
     musí obsahovat.
  2. Escape v konfiguraci vyžaduje `worldQuery != null` (poloha hrozby)
     a `Decision.Movement != null` (útěk).
  3. Eat a Drink v konfiguraci vyžadují `worldQuery != null` (převalidování
     zdroje) a `Decision.Movement != null` (bez pohybu je sestavování stejně
     vyřadí `MissingMeans`, oprava 2A).
  4. Když je `decision` instance `DecisionModule`, každá činnost jeho
     konfigurace (čtené přes `internal Configuration` v rámci sestavení)
     kromě Idle musí být v `ExecutedActivities`. Tím se vyloučí smyčka
     „zvolit Hunt, Failed, znovu zvolit Hunt“ v řezu 3, kde Hunt ještě
     provádět neumíme. Idle provádění umí vždy.
- Fasáda nemůže ověřit, že činnosti a rozhodování sdílejí tutéž instanci
  WorldQuery, protože rozhodování ji nevystavuje; zůstává konvence
  volajícího a test scénáře (zásady API sekce 10).

### 4.2 Posun kroku workflow, pořadové číslo záměru a log

Krok workflow vlastní `rozhodovani` (`workflow_step`, `current_workflow`),
ale posouvá ho provádění. Pořadové číslo logu je soukromé
v `DecisionModule`. Rozšíření `IDecision`:

```csharp
/// <summary>
/// Posune krok běžícího workflow podle tabulky přechodů X8 a zapíše přechod
/// do logu. Vrací false bez zápisu, když běžící záměr mezitím neodpovídá
/// očekávání (jiné pořadové číslo záměru nebo jiný krok). Přechod, který
/// v tabulce X8 není, je programová chyba: ArgumentException, nic se nezapíše.
/// </summary>
bool TryAdvanceWorkflow(
    long tick,
    long expectedIntentSequence,
    string expectedStep,
    string nextStep,
    string transitionId);
```

- **Pořadové číslo záměru:** `IntentState` dostane `long Sequence`. Číslo
  je monotónní pro jedince, zvyšuje se o 1 při každém zápisu události
  IntentSelected (nový záměr, včetně obnovy odloženého záměru), nikdy
  se nevrací. Ukládá se v `BehaviorState.IntentSequence` přes
  `ExportState`/`ImportState` jako vnitřní účetnictví, ne klíč specifikace
  (do `OwnedValues` se nedeklaruje). Nahrazuje původní identitu „činnost +
  tik zvolení“, která kolidovala při opětovném zvolení téže činnosti
  v témže tiku (např. Escape, SafeReached a znovu L1).
- **Validace proti X8:** do `ActivityCatalog` přibude tabulka přechodů
  jako data (`WorkflowTransitions`: workflow, krok z, krok do, TR id) pro
  WF.Escape (TR.Escape.01 až 04), WF.Rest (TR.Rest.01 až 04), WF.Eat
  (TR.Eat.01 až 04), WF.Drink (TR.Drink.01 až 04) a WF.Idle (TR.Idle.01).
  `TryAdvanceWorkflow` ověří, že čtveřice (aktuální workflow,
  `expectedStep`, `nextStep`, `transitionId`) je řádkem tabulky; vyhledání
  je bezalokační průchod polem. `kontrola_shody.py` se rozšíří o shodu
  tabulky s X8 (sekce 9.4).
- `false` znamená zastaralý záměr (přerušení L1/L2 nebo událost v témže
  tiku): krok provádění pro tento záměr končí bez zápisu, výsledek je
  `Interrupted`.
- Přechod se zapisuje jako `WorkflowTransitionLogEntry` se společným
  pořadovým číslem; formát záznamu přechodu z řezu 1 se nemění. Záznam
  události nese od auditu 3B navíc `CompletionReason` (sekce 14).
- **Dokončení, selhání a ztráta cíle jen přes `NotifyEvent`**
  **[rozhodnutí Jana 12. 12. 2026]**. Provádění **nevolá**
  `CompleteIntent` ani `CancelIntent`; `CompleteIntent` by odložený záměr
  naslepo obnovil a následný `NotifyEvent` by ukončil i ten (falešný
  IntentCompleted pro záměr, který nikdy neběžel, rozpor s OPEN.14),
  `CancelIntent` by smazal odložený záměr a zdvojil události. Předepsané
  pořadí (mění log a hash):

| Cesta | Kroky provádění | Co zapíše rozhodování |
| --- | --- | --- |
| Dokončení | 1. `TryAdvanceWorkflow` do koncového kroku (SafeReached, WakeUp, Done) s TR z X8; 2. `action_outcome = Completed`; 3. `NotifyEvent(tick, WorkflowCompleted)` | IntentCompleted (producent `cinnosti`), přechod ven, nové rozhodnutí s důvodem WorkflowCompleted; odložený záměr je kandidát |
| Selhání | 1. `action_outcome = Failed`; 2. `NotifyEvent(tick, WorkflowFailed)` | přechod ven, vyčištění aktuálního záměru (odložený zůstává), nové rozhodnutí s důvodem WorkflowFailed |
| Ztráta cíle | 1. `action_outcome = Failed`; 2. `NotifyEvent(tick, TargetLost, targetId)` | TargetLost (producent `cinnosti`), přechod ven, nové rozhodnutí s důvodem TargetLost |

- Producent událostí IntentCompleted a TargetLost je v zápisu už dnes
  `cinnosti`; zapisuje je rozhodování, aby pořadová čísla držel jeden
  zapisovatel. Odchylka je jen v cestě volání (sekce 10).
- Nově zvolený záměr po přepočtu v témže tiku se v témže tiku
  **neprovádí**: `StepActivity` si pamatuje pořadové číslo záměru, který
  v tomto tiku krokoval, a druhý krok téhož tiku pro jiné pořadové číslo
  vrátí `InProgress` bez účinku a zápisu.
- Slepá obnova odloženého záměru v `CompleteIntent` zůstává v kódu beze
  změny (veřejné API řezu 1, provádění ho nepoužívá); rozpor s OPEN.14
  se uvede v reportu jako známá nekonzistence (sekce 10).

### 4.3 Klíče provádění: které řez 3 skutečně používá

| Klíč (M06.S2) | Řez 3 | Zdůvodnění |
| --- | --- | --- |
| `action_outcome` | ano | Výsledek posledního kroku; čte ho `GetProgress`, log a volající po návratu řízení do M06; přežije uložení stavu. |
| `action_arrived` | ano | Rozlišuje fázi přesunu a fázi účinku (Eating, Drinking, Resting); odvoditelné z polohy jen pro bodové cíle, ne pro Rest na místě a Escape. |
| `action_elapsed_ticks` | ano | Postup, plánovaný konec, idempotence opakovaného kroku; odvození z tiku zvolení selhává po přerušení a obnovení stavu. |
| `chase_started_tick` | **ne** | Patří honičce řezu 4; v řezu 3 se nedeklaruje (C14/DEV.27). |
| `hunt_pause_until_tick` | ne (už existuje) | Od 2A ho vlastní `rozhodovani`; řez 3 ho nemění. |

- `OwnedValues` modulu `cinnosti` budou přesně tyto tři klíče. **Obě**
  aserce `OwnedValues.Count == 0` (`ScenarioTests.cs:286`,
  `DecisionAssemblyTests.cs:205`, čísla řádků po opravené 2A, po 2B se
  ověří) se změní na počet 3, přítomnost tří klíčů a nepřítomnost
  `chase_started_tick`; změna se vyjmenuje v reportu větve. `OwnedValues`
  rozhodování zůstávají 14 (pořadové číslo záměru a vrstva zvolení jsou
  vnitřní účetnictví, sekce 4.2 a 4.8).
- Stav provádění se ukládá a obnovuje:

```csharp
public readonly record struct ActivitiesState(
    ActivityOutcome Outcome,
    bool Arrived,
    long ElapsedTicks,
    long LastStepTick,
    long SteppedIntentSequence,
    FatigueStage StartFatigueStage = FatigueStage.Rested); // oprava B1, sekce 13
```

  `LastStepTick` a `SteppedIntentSequence` jsou vnitřní účetnictví
  idempotence, ne klíče specifikace; do `OwnedValues` se nedeklarují,
  ale do uloženého stavu patří, jinak obnovení uprostřed tiku zdvojí
  účinek.
- Obnovení stavu se zápornými `ElapsedTicks`, záporným
  `SteppedIntentSequence` nebo s `SteppedIntentSequence` větším než
  pořadové číslo záměru v rozhodování se odmítne výjimkou, ne tiše opraví.
  `LastStepTick` v budoucnu proti prvnímu kroku po obnovení znamená
  tik zpět a výjimku (sekce 5.1).

### 4.4 WorldQuery při provádění

- Escape: poloha hrozby přes `TryGetEntity(target.Id, out var threat)`
  každý krok; hrozba se může pohybovat, bezpečná vzdálenost se měří
  k aktuální poloze. Když hrozba ve světě není, útěk se dokončí jako
  bezpečný (sekce 5.4).
- Eat/Drink **[předpoklad 2B: `ResourceId` v `IntentTarget`]**: při dorazení
  a v každém kroku účinku se zdroj převaliduje dotazem
  `TryGetNearestResource` od vlastní polohy. Zdroj platí, když odpověď
  existuje, je `Available` a její `ResourceId` se rovná `ResourceId`
  cíle. Jinak ztráta cíle (sekce 4.2, 5.5). Po dorazení je jedinec
  u zdroje, takže nejbližší zdroj je cílový; „týž zdroj se vyčerpal“
  a „jiný zdroj je blíž“ se tím rozliší podle id.
- Žádný nový dotaz se v řezu 3 nepřidává: bezpečný bod a místo
  odpočinku WorldQuery neumí a řez 3 je nepotřebuje (Escape míří pryč
  od hrozby přes `MoveAway`, Rest odpočívá na místě nebo na bodovém
  cíli ze sestavování). OPEN.63 zůstává otevřený.
- Dotazy jsou bezalokační `bool TryGet...(..., out struct)`.

### 4.5 Konfigurace provádění jako data

Chybějící údaje z `ActivityDefinition` doplní samostatná
`ActivitiesConfiguration` (rozšíření `ActivityDefinition` by zasahovalo do
katalogu z 2A a 2B). Konstruktor validuje rozsahy a neplatnou
konfiguraci odmítne výjimkou, stejně jako `DecisionConfiguration`:

```csharp
public sealed class ActivitiesConfiguration
{
    public ActivitiesConfiguration(
        IReadOnlyList<string> executedActivities,
        double arrivalToleranceM = 1.0,            // pracovní, rozsah 0 až 10
        double fleeSafeDistanceM = 30.0,           // podle druhu, rozhodnuté hodnoty sekce 2.2
        double eatEffectPointsPerGameHour = 0,     // pracovní, > 0 když se provádí Eat
        double drinkEffectPointsPerGameHour = 0,   // pracovní, > 0 když se provádí Drink
        FatigueStage restCompleteStage = FatigueStage.Tired, // rozhodnutí Jana 12. 12. 2026
        double feedingActivityLevel = 0.3,         // pracovní, rozsah 0 až 1 (OPEN.18)
        double movingActivityLevel = 1.0,          // pracovní, rozsah 0 až 1 (OPEN.18)
        MovementMode travelMode = MovementMode.Walk,  // pracovní
        MovementMode escapeMode = MovementMode.Run);  // pracovní

    public IReadOnlyList<string> ExecutedActivities { get; } // Array.AsReadOnly, jednou v konstruktoru
    // vlastnosti jen pro čtení pro každý parametr
}
```

- **Jednotky [rozhodnutí Jana 12. 12. 2026]:** účinek Eat/Drink je
  v bodech potřeby (škála 0 až 100) za **herní hodinu**, stejně jako
  rychlosti potřeb v M03. Za krok se uplatní
  `rate × uplynulé tiky / 600` (`TicksPerGameHour = 600`). Odpočinek
  `Rest(tick, hodiny)` dostává `uplynulé tiky / 600` herních hodin. Záměna
  reálných a herních sekund je chyba řádu 60×; test ji chytí přesnou
  hodnotou (sekce 9.2).
- Validace: tolerance mimo 0 až 10, bezpečná vzdálenost ≤ 0, záporná
  rychlost účinku, rychlost 0 u prováděné Eat nebo Drink, úroveň
  aktivity mimo 0 až 1, `restCompleteStage` horší než Exhausted, režim
  pohybu mimo enum, duplicitní nebo neznámá činnost (mimo
  `ActivityCatalog`) v `executedActivities`: výjimka při vytvoření.
- **Mapování `ActivityKind` (pevný kontrakt, mění hash):** provádění volá
  `ReportActivity(tick, kind, level)` v každém kroku před účinkem podle fáze:

| Fáze | `ActivityKind` | `activityLevel` |
| --- | --- | --- |
| Přesun (`MoveToward`) a útěk (`MoveAway`) | podle skutečného režimu pohybu: Sneak, Walk, Crawl → Walk; Trot → Trot; Run → Run; Sprint → Sprint (od větve `m03-sprint-fatigue`, dříve Run, Sprint → Run) | `movingActivityLevel` |
| Eating, Drinking | Walk | `feedingActivityLevel` |
| LieDown, Resting, WakeUp | Rest | 0 |
| Idle (Waiting) | Rest | 0 |
| Kolaps (pohyb zakázán) | Rest | 0 |

  Sprintovou výdrž řídí stávající kontrakt pohybu a potřeb
  (`BeginSprint`/`EndSprint` v `MovementModule`); řez 3 ho nemění.
- Umístění konfigurace v `OrganismDefinition` zůstává otevřený bod
  z plánu řezu 2; řez 3 předává konfiguraci konstruktoru jako data.

### 4.6 Alokace: pohyb v hot-path **[rozhodnutí Jana 12. 12. 2026]**

- Nález ze sekce 1.1: `GetAllowedModesCore()` alokuje `List<MovementMode>`,
  enumerátor a lambdu. Řez 3 volá `IMovement.Step` s cílem každý tik.
- Oprava: bezalokační refaktor uvnitř `MovementModule` jako **první
  samostatný commit větve 3A**: povolené režimy jako bitová maska
  (`int` nad hodnotami `MovementMode`), průchod `Species.AvailableModes`
  indexovaným `for`, výběr podle `ModeRank` bez `Sort`. `ClampModeToAllowed`
  a krok pohybu pracují s maskou. Veřejné `GetAllowedModes()` smí dál
  vytvářet seznam (mimo hot-path) ze stejné masky ve stejném pořadí.
- Bez změny veřejného kontraktu `IMovement` a bez změny chování; stávající
  testy pohybu projdou beze změny asercí. Nový test: 0 B pro
  `Step` s cílem v ustáleném stavu. Je to zásah mimo M06 a report ho tak
  označí.
- Další alokační rizika řezu 3: `foreach` nad `GetPerceived()` (použít
  indexovaný `for`), řetězce id v logu (jen reference), výjimky v běžné
  cestě (ne), `string` id kroků a přechodů (konstanty z katalogu).

### 4.7 Graf závislostí

- `cinnosti` → `rozhodovani` (povinná), volitelně čte pohyb, potřeby,
  vnímání přes vlastnosti `IDecision` a volá WorldQuery. `rozhodovani`
  na `cinnosti` nezávisí. Cyklus nevzniká; `TryAdvanceWorkflow` je
  volání činností do rozhodování, tedy stávající směr.
- Test složení reálných modulů ověří, že `OrganismFacade.Compose` neskončí
  `ComposeError.DependencyCycle` ani `ComposeError.DuplicateOwnedValue` po přidání tří klíčů
  činností a že klíče nemají dva vlastníky.

### 4.8 Držení Escape a vynuceného Restu proti L3 **[rozhodnutí Jana 12. 12. 2026]**

Bez pravidla by běžící Escape nebo vynucený Rest nahradila L3 při
nejbližší kadenci, jakmile skončí `Detected` nebo `FullyExhausted`
(sekce 1.1: `Update` vždy volá `SelectIntent`). SCN.07 („útěk končí až na
≥ 30 m“) a práh ukončení Restu by pak neplatily.

- **Držený záměr:** běžící Escape (vždy z L1) a Rest zvolený vrstvou L2.
  Drží, dokud jeho workflow neskončí dokončením, selháním nebo ztrátou
  cíle (sekce 4.2). Escape končí SafeReached (sekce 5.4), vynucený Rest
  WakeUp při `RestCompleteStage = Tired` nebo lepším (sekce 5.3).
- **Aktivace prováděním:** držení platí až od prvního úspěšného
  `TryAdvanceWorkflow` záměru (krok workflow už není Start). Bez modulu
  činností nebo s vypnutým prováděním se tedy nic nemění a scénáře
  řezů 1 a 2 (např. návrat z Escape do L3 po zmizení hrozby) platí beze
  změny.
- **Vrstva zvolení** se ukládá v `BehaviorState.CurrentSelectionLayer`
  (`DecisionLayer`, `ExportState`/`ImportState`, vnitřní účetnictví, ne klíč
  specifikace), aby šlo odlišit vynucený Rest od běžného.
- **Co držení dělá:** `Update(tick)` v kadenci, když `CheckLayers` dá L3,
  nebo L2 při běžícím Escape (X6: L2 nepřerušuje Escape), a záměr je
  držený, **nepřepočítává**: nezapíše záznam rozhodnutí ani událost,
  trace zůstává z posledního rozhodnutí a `Update` vrátí false.
- **Co držení přeruší:**
  - L1 (`Detected` s hrozbou blíž než vzdálenost spuštění, u běžícího
    útěku blíž než bezpečná vzdálenost, sekce 14):
    vynucený Rest přeruší Escape (stávající
    přechod TR.Prehled.17, odložený záměr podle OPEN.14 B); běžící Escape
    se při L1 znovu zvolí s aktuální hrozbou jako dnes.
  - Boj (`NotifyEvent(CombatStarted)`): přepočet bez držení stávající
    cestou; vlastní přerušení bojem je řez 6.
  - Události ukončení drženého záměru (WorkflowCompleted, WorkflowFailed,
    TargetLost) záměr nejdřív ukončí, takže následný výběr už není držený.
- Běžný Rest zvolený L3 držený není; platí závazek a hystereze z 2B.
- **Kolaps během Escape [rozhodnutí Jana 12. 12. 2026, audit 3A]:**
  při `Collapsed` organismus fyzicky nemá kapacitu na pohyb, proto L2
  vynucený Rest má přednost i před L1 (`CheckLayers` vrací L2 i při
  Detected) a přeruší i držený Escape (X6 „kolaps přerušuje vše“, přechod
  TR.Prehled.16, IntentInterrupted s důvodem Layer2ForcedRest). Od Rested
  po FullyExhausted má organismus kapacitu na pohyb a L1 Escape dál
  přeruší nenucený (L3) i vynucený (L2) Rest okamžitě.
- Testy: Escape drží přes ztrátu `Detected` až do 30 m; vynucený Rest drží
  přes konec `FullyExhausted` až do Tired; L1 vynucený Rest přeruší; běžný
  Rest L3 držený není; bez provádění se chování řezu 1 nemění; stav
  držení přežije `ExportState`/`ImportState`.

## 5. Sémantika kroku workflow

### 5.1 Pořadí v tiku a idempotence

Produkční orchestrace tiku neexistuje (sekce 1.1); řez 3 předepisuje
kontrakt pro volajícího a scénářový harness ho dodrží:

1. vnímání se aktualizuje,
2. rozhodování: `Update(tick)` v kadenci, resp. `NotifyEvent` při
   události (OPEN.17), s držením podle sekce 4.8,
3. `StepActivity(tick, terrain)`: uvnitř nahlásí druh činnosti
   (`ReportActivity`, sekce 4.5), nastaví cíl a režim pohybu a zavolá
   `Movement.Step(tick, terrain)` právě jednou; volající krok pohybu pro
   tutéž entitu a tik zvlášť nevolá,
4. potřeby: `Update` volajícího podle stávajícího kontraktu M03.

- Opakovaný `StepActivity` v témže tiku pro týž záměr: vrátí stejný
  výsledek bez dalšího pohybu, účinku i zápisu do logu.
- **Mezera N tiků** (volající krokoval naposledy před N tiky):
  `action_elapsed_ticks` vzroste o N, účinek Eat/Drink/Rest se uplatní
  za N tiků najednou podle vzorců sekce 4.5 a **pohyb dožene všech N
  tiků**: `MovementModule.Step` při mezeře prochází chybějící tiky smyčkou
  (ověřeno, sekce 1.1). Kontrola dorazení a bezpečné vzdálenosti se dělá
  až po kroku pohybu podle výsledné polohy. Přechody workflow se
  v mezeře neztrácejí: krok vyhodnotí podmínky podle aktuálního stavu
  a zapíše nejvýš jeden přechod na volání, kromě řetězu Start-stavů
  v sekci 5.2. Důsledek: při mezeře může jedinec cíl během dohánění
  přejít; `Stop` přijde až po kroku. Test to ověří.
- Tik zpět (`tick < LastStepTick`): výjimka, stejně jako u potřeb
  a rozhodování. Žádný záměr: výsledek `None`, žádný zápis do logu,
  žádné volání pohybu.

### 5.2 Start-stavy a řetězení přechodů

Každý workflow začíná krokem Start. Aby jelen nečekal několik tiků
v prázdných stavech, jeden `StepActivity` smí projít řetěz
Start → další stav → prováděcí stav, pokud podmínky přechodů platí
okamžitě (např. WF.Rest Start → FindPlace → LieDown → Resting při
odpočinku na místě). Každý přechod se zapíše zvlášť s TR id z X8.
Řetěz je omezený počtem stavů workflow; cyklus přechodů v jednom
kroku je chyba implementace a test ho ověří počtem záznamů logu.

### 5.3 WF.Rest a WF.Idle

- WF.Rest: FindPlace: cíl je bod ze záměru, nebo aktuální poloha, když
  cíl chybí. Přesun `MoveToward`, po dorazení v toleranci `Stop`, LieDown,
  pak Resting.
- Resting každý krok: `ReportActivity(tick, ActivityKind.Rest, 0)` a
  `Rest(tick, uplynulé tiky / 600)`. `ReportActivity(Rest)` jen zastaví
  růst únavy a ukončí sprint, body únavy snižuje jen `Rest(hours)` (sekce
  1.1). Test ověří přesnou změnu bodů únavy za známý počet tiků proti
  vzorci M03 (`RestEffectFactor`).
- Ukončení Rest: WakeUp a dokončení (sekce 4.2), když stupeň únavy klesne
  na `RestCompleteStage` (výchozí **Tired**, rozhodnutí Jana) nebo lepší
  **a zároveň je lepší než stupeň při zahájení záměru** (oprava B1,
  rozhodnutí Jana 12. 12. 2026: Rest zvolený při Tired končí až na Rested,
  zvolený při Rested se únavou nedokončí), nebo když uplyne
  `PlannedTicks > 0`. Stupeň při zahájení se ukládá v
  `ActivitiesState.StartFatigueStage`. Vynucený Rest L2 a běžný Rest se
  prováděním neliší; vynucený je ale držený proti L3 (sekce 4.8). Po
  dokončení rozhoduje M06 znovu přes `NotifyEvent(WorkflowCompleted)` a
  odložený záměr se hodnotí jako kandidát (OPEN.14), ne naslepo obnoví.
- Kolaps během Rest není selhání: odpočinek pokračuje, dokud únava
  neklesne; pohyb se nevolá.
- WF.Idle: Start → Waiting (TR.Idle.01), pak každý krok `InProgress` bez
  pohybu (pohyb se zastaví při vstupu do Waiting), druh činnosti Rest
  s úrovní 0 (sekce 4.5), bez dalšího účinku na potřeby. Idle se samo
  nedokončuje; končí až novým rozhodnutím v kadenci nebo událostí.
  Tím se předchází smyčce dokončení, přepočet, Idle v témže tiku.

### 5.4 WF.Escape

- EvaluateThreat: hrozba je cíl záměru (entita), poloha z WorldQuery
  každý krok (sekce 4.4).
- ChooseSafePoint: bezpečný bod se v řezu 3 nepočítá jako bod světa;
  směr útěku je pryč od aktuální polohy hrozby přes `MoveAway`. Když je
  jedinec přesně na poloze hrozby (vzdálenost 0), směr je aktuální směr
  pohybu, a když jedinec stojí, kladná osa x (pracovní pravidlo, test
  povinný). Žádné dělení nulou, žádný `NaN`.
- Running: režim `escapeMode` z konfigurace omezený povolenými režimy
  pohybu, `MoveAway` se obnovuje, když se hrozba pohne.
- **SafeReached** (dokončení podle sekce 4.2), když platí aspoň jedno:
  1. vzdálenost k aktuální poloze hrozby ≥ `FleeSafeDistanceM` (jelen 30 m,
     rozhodnuto);
  2. hrozba ve světě není (`TryGetEntity` vrací false); důvod se zapíše
     jako `CompletionReason.ThreatGone` v události IntentCompleted
     (rozhodnutí Jana 13. 12. 2026, sekce 14);
  3. dosah vidění druhu je menší než `FleeSafeDistanceM`, vzdálenost
     k hrozbě je **aspoň rovna dosahu vidění** a hrozba zároveň není mezi
     vnímanými entitami (přísnější výklad potvrzený Janem 13. 12. 2026:
     nevnímaná hrozba uvnitř dosahu vidění útěk neukončí).
  Důvod dokončení v IntentCompleted: bod 1 `SafeDistanceReached`, bod 2
  `ThreatGone`, bod 3 `ThreatOutOfSight`; ostatní dokončení `None`.
  Samotný konec fáze `Detected` útěk neukončí: Escape je držený (sekce 4.8).
  Pak `Stop`, návrat do M06 a okamžitý přepočet.
- Terénem zablokovaný útěk: pohyb řeší alternativy v modulu pohyb; když
  se vzdálenost nezvětšuje, útěk v řezu 3 nemá časový limit a běží dál
  (otevřený bod 3 v sekci 11).
- Kolaps během útěku: L2 přeruší Escape a vynutí Rest (sekce 4.8).
- **Bez WorldQuery nebo bez pohybu se Escape nespustí:** konfigurace
  provádění s Escape bez nich se odmítne při sestavení (sekce 4.1)
  **[rozhodnutí Jana 12. 12. 2026]**. Původní chování „Failed a znovu
  zvolit L1 v témže tiku“ se ruší.

### 5.5 WF.Eat a WF.Drink

- FindSource/ChooseFood resp. CheckSafety: cíl je bod zdroje se
  `ResourceId` ze sestavování **[předpoklad 2B]**. Přesun `MoveToward` v režimu
  `travelMode`; dorazení v `ArrivalToleranceM`. CheckSafety u Drink znamená
  v řezu 3 jen převalidování zdroje, žádný nový model nebezpečí.
- Eating/Drinking: každý krok `ReportActivity(tick, Walk, feedingActivityLevel)`
  a `SatisfyNeed(tick, Hunger/Thirst, rate × uplynulé tiky / 600)` s rate
  v bodech za herní hodinu. Ukončení: hodnota potřeby klesne na 0, nebo
  uplyne `PlannedTicks > 0`. Po dokončení `Stop` a návrat do M06.
- Zdroj zmizí, vyčerpá se nebo má jiné id před dorazením či během
  účinku: ztráta cíle přes `NotifyEvent(TargetLost, targetId)`, výsledek
  `Failed`, okamžitý přepočet. Kandidát se sestaví znovu, pokud zdroj
  existuje jinde.
- Dieta u Eat se v řezu 3 nekontroluje (odklad z řezu 2 pokračuje).
- Bez pohybu nebo bez WorldQuery se Eat/Drink neprovádí: sestavování je
  vyřadí `MissingMeans` (oprava 2A) a konfigurace provádění je bez nich
  odmítnuta (sekce 4.1).

### 5.6 Hraniční stavy a chyby

| Situace | Chování |
| --- | --- |
| Provádění vypnuté (bez konfigurace) | `None`, žádný log, žádný pohyb |
| Žádný záměr | `None`, žádný log, žádný pohyb |
| Činnost mimo `ExecutedActivities` nebo mimo katalog | `Failed` přes `NotifyEvent(WorkflowFailed)`, přepočet; u `DecisionModule` brání smyčce validace při sestavení (sekce 4.1) |
| Tik zpět | výjimka |
| Opakovaný krok v témže tiku | stejný výsledek, bez účinku a zápisu |
| Mezera N tiků | elapsed +N, účinek za N tiků, **pohyb dožene N tiků smyčkou**, kontrola dorazení po kroku |
| Konfigurace s Escape bez WorldQuery nebo pohybu | výjimka při sestavení |
| Konfigurace s Eat/Drink bez WorldQuery nebo pohybu | výjimka při sestavení |
| Hrozba zmizela ze světa | Escape dokončen jako bezpečný (SafeReached, `ThreatGone` v IntentCompleted); L1 ji dál nevynutí ani při trvajícím `Detected` |
| Hrozba v bezpečné vzdálenosti nebo dál při `Detected` | L1 Escape nevynutí, platí L3 (B1 varianta A, sekce 14) |
| Hrozba v pásmu `FleeTriggerDistanceM` až `FleeSafeDistanceM` při `Detected` | běžící Escape pokračuje do bezpečné vzdálenosti; neutíkající jedinec L1 nespustí (hystereze B, sekce 14) |
| Cíl L3 blíž k `Detected` hrozbě než `FleeSafeDistanceM` | kandidát nepřípustný, `RejectionReason.TargetInDanger` (varianta A, sekce 14) |
| Konec `Detected` během Escape | Escape pokračuje (držení) do bezpečné vzdálenosti |
| Zdroj nedostupný nebo jiné `ResourceId` | `Failed`, TargetLost, přepočet |
| Kolaps mimo Rest a Escape | `InProgress` bez pokroku, `ReportActivity(Rest, 0)`, L2 zasáhne v kadenci |
| Kolaps během Escape | L2 přeruší i držený Escape a vynutí Rest (sekce 4.8) |
| Záměr přerušen L1/L2 nebo událostí mezi kroky | rozhodování záměr přepíše před krokem (pořadí sekce 5.1); krok převezme nový záměr s novým pořadovým číslem jako nový (`InProgress`), přerušení nese log rozhodování (IntentInterrupted, přechod ven) |
| Záměr se změní uvnitř kroku | `TryAdvanceWorkflow` vrátí false, `Interrupted`, žádný zápis přechodu (obranná větev, v jednovláknovém pořadí tiku nedosažitelná) |
| Přechod mimo tabulku X8 | `ArgumentException` (programová chyba), nic se nezapíše |
| `PlannedTicks` uplynul | dokončení, i když potřeba není na 0; Escape plánované tiky ignoruje, končí SafeReached |
| Obnovení stavu uprostřed účinku | pokračuje z `action_arrived` a elapsed, účinek se nezdvojí |

## 6. Pracovní hodnoty

Pracovní hodnoty drží konfigurace jako data, ne konstanty modulu.
Kde je hodnota rozhodnutá Janem, je to výslovně uvedeno.

| Hodnota | Návrh | Status |
| --- | --- | --- |
| `ArrivalToleranceM` | 1,0 m | pracovní; specifikace: rozsah 0 až 10, podle druhu |
| `FleeSafeDistanceM` | jelen 30, zajíc 20, vlk 30, člověk 35, skřet 30 m | rozhodnuto Janem 10. 12. 2026 |
| Rychlost účinku Eat | body hladu za **herní hodinu**, hodnotu zvolí scénář | jednotka rozhodnuta Janem 12. 12. 2026, kalibrace pracovní |
| Rychlost účinku Drink | body žízně za **herní hodinu**, hodnotu zvolí scénář | totéž |
| `RestCompleteStage` | Tired | rozhodnuto Janem 12. 12. 2026 |
| `feedingActivityLevel` | 0,3 | pracovní (OPEN.18) |
| `movingActivityLevel` | 1,0 | pracovní (OPEN.18) |
| Mapování `ActivityKind` | tabulka sekce 4.5 | schváleno jako kontrakt 12. 12. 2026 |
| `travelMode` / `escapeMode` | Walk / Run, omezeno povolenými režimy | pracovní |
| Směr útěku při vzdálenosti 0 | aktuální směr pohybu, jinak +x | pracovní, test povinný |
| Vzorce `Progress` | tabulka sekce 4.1, mimo log a hash | schváleno 12. 12. 2026 |

## 7. Výslovně odloženo

- Lov, WF.Hunt, `chase_started_tick`, nastavení pauzy po honu,
  hodnocení honicky: řez 4.
- Krmení, mrtvola, převzetí mrtvoly: řez 5.
- Přerušení bojem, obnova po boji (OPEN.07), zranění a léčení: řez 6
  a navazující práce. Boj v řezu 3 záměr přeruší jen stávající cestou
  `NotifyEvent` v rozhodování; provádění na boj nijak nereaguje.
- Kontrola diety u Eat a „druh je dravec“ u Hunt: odklad
  z rozhodnutí Jana k řezu 2 pokračuje, dokud Jan nerozhodne jinak.
- Dotaz WorldQuery na bezpečný bod / místo odpočinku (OPEN.63),
  spotřeba a vyčerpávání zdroje ve světě, produkční WorldQuery.
- Slot konfigurace rozhodování/činností v `OrganismDefinition`.
- Sociální osa, Groom/péče o tělo, teplo, rozmnožování, migrace,
  následování stáda (skupina je kontext, ne činnost).
- Změny specifikace: jen návrhy v reportu větve (sekce 10).

## 8. Rozdělení do větví **[rozhodnutí Jana 12. 12. 2026]**

Řez 3 se dělí do dvou větví jako řez 2. Každá větev je samostatně zelená
a mergnutelná po auditu. 3B běží až po auditu a souhlasu Jana s merge
3A, nebo po jeho výslovném souhlasu stavět 3B nad nemergnutou 3A.

### 8.1 Větev 3A (`m06-rez-3a`), nad main po merge 2B

1. Bezalokační refaktor `MovementModule.GetAllowedModesCore` (sekce 4.6),
   první samostatný commit, chování a testy pohybu beze změny.
2. Kontrakty: `IActivities.StepActivity/GetProgress/ExportState/ImportState`,
   `ActivityOutcome`, `ActivityStepResult`, `ActivityProgress`, `ActivitiesState`,
   `ActivitiesConfiguration` s validací, konstruktor s volitelným
   WorldQuery a konfigurací a s kontrolou úplnosti (sekce 4.1).
3. `IDecision.TryAdvanceWorkflow` s tabulkou přechodů X8 v `ActivityCatalog`,
   `IntentState.Sequence` a `BehaviorState.IntentSequence` (sekce 4.2).
4. Držení Escape a vynuceného Restu, `BehaviorState.CurrentSelectionLayer`
   (sekce 4.8).
5. Klíče `action_outcome`, `action_arrived`, `action_elapsed_ticks` v
   `OwnedValues` činností; změna obou asercí `OwnedValues.Count == 0`
   (sekce 4.3); test složení bez cyklu a duplicitního klíče.
6. Kostra kroku: idempotence, mezera tiků s doháněním pohybu, tik zpět,
   žádný záměr, vypnuté provádění, neznámá činnost, řetězení
   Start-stavů, pořadí dokončení a selhání přes `NotifyEvent` (sekce 4.2,
   5.1, 5.2, 5.6), mapování `ActivityKind`.
7. WF.Idle a WF.Rest včetně přesunu k bodu odpočinku, účinku `Rest`
   a `ReportActivity` a prahu `RestCompleteStage = Tired`.
8. Jednotkové testy 3A a scénářové testy vynuceného Restu L2
   s odloženým záměrem (bez falešného IntentCompleted, odložený záměr
   jako kandidát) a běžného Restu/Idle; alokace a výkon s reálným
   pohybem.

Hotovo 3A, když: všechny stávající testy po 2B procházejí (jediné změny
asercí jsou dvě aserce počtu klíčů činností, vyjmenované v reportu),
nové testy 3A procházejí, 0 B v ustáleném tiku včetně kroku pohybu,
tik 1 000 entit pod 2,5 ms s logováním i bez, specifikace a goldeny
nezměněny, `kontrola_shody.py` prochází.

### 8.2 Větev 3B (`m06-rez-3b`), nad 3A

1. WF.Escape: poloha hrozby z WorldQuery, `MoveAway`, SafeReached podle
   sekce 5.4, držení, hraniční stavy.
2. WF.Eat a WF.Drink: přesun ke zdroji, převalidování podle `ResourceId`
   **[předpoklad 2B]**, účinek `SatisfyNeed` v bodech za herní hodinu,
   ztráta cíle.
3. Scénář SCN.07 (sekce 9.1) a regrese SCN.01 až SCN.06.
4. Mermaid graf workflow strany jelena, rozšíření generátoru a kontroly
   shody včetně tabulky přechodů (sekce 9.4).
5. Alokace a výkon celého kroku včetně WorldQuery dotazů; report
   s odchylkami sekce 10.

Hotovo 3B, když platí akceptační kritéria sekce 12.

## 9. Scénáře a testy

Scénáře jsou automatické testy v `cs/Willage.Organism.Tests`, zapsané
do `Program.cs` podle vzoru ostatních. Žádné ruční pozorování.
Determinismus se ověřuje hashem celého logu ze dvou běhů téhož vstupu,
jako SCN.01 až SCN.06. Aserce nad logem a stavem; interní kroky smí
jednotkový test volat přes `InternalsVisibleTo` (zásady API sekce 9),
scénáře jdou přes veřejné API.

### 9.1 SCN.07 Jelen s potřebami a útěk (větev 3B)

Podle žebříku scénářů a X9 SCN.WD.02 + SCN.WD.08:

- Nastavení: jelen jako konfigurace obecného modelu: potřeby hlad,
  žízeň, únava (OPEN.09), činnosti Eat, Drink, Rest, Idle a Escape
  (jen vynuceně L1) v `ExecutedActivities`; bezpečná vzdálenost 30 m;
  zdroje potravy a vody s `ResourceId` přes stub WorldQuery; vnímání přes
  stub; reálné moduly potřeb, pohybu, rozhodování a činností se
  sdílenými objekty. Rychlosti účinků (body za herní hodinu), tolerance
  dorazení a `RestCompleteStage = Tired` jsou data scénáře.
- Kroky: hlad roste, rozhodnutí zvolí Eat, přesun ke zdroji, Eating
  snižuje hlad, dokončení přes `NotifyEvent(WorkflowCompleted)` a nové
  rozhodnutí; obdobně Drink a Rest; během Eat se objeví Detected hrozba,
  L1 Escape přeruší Eat a zruší odložený záměr (OPEN.14 B), jelen utíká,
  fáze Detected mezitím skončí, ale Escape drží, při 30 m SafeReached,
  návrat do M06, nové rozhodnutí bez obnovení přerušeného Eat.
- Aserce: přechody WF.Eat/WF.Drink/WF.Rest/WF.Escape v logu s TR id
  podle X8 a v pořadí; hlad a žízeň klesají jen během Eating/Drinking
  přesně podle `rate × tiky / 600`; únava klesá během Resting podle
  vzorce; útěk končí až na vzdálenosti ≥ 30 m, ne dřív a ne při konci
  Detected; po útěku rozhoduje M06 znovu; žádný IntentCompleted pro
  záměr, který neběžel; hash logu ze dvou běhů stejný.

### 9.2 Jednotkové testy

- Krok bez záměru, vypnuté provádění, činnost mimo `ExecutedActivities`,
  tik zpět, opakovaný krok v témže tiku, mezera N tiků (elapsed, účinek
  a poloha po dohnání N kroků pohybu přesnou hodnotou, převod tik na
  herní hodiny u Restu i u Eat/Drink).
- `TryAdvanceWorkflow`: zastaralé pořadové číslo nebo krok vrací false bez
  zápisu; přechod mimo tabulku X8 vyhodí `ArgumentException` bez zápisu;
  přerušení L1/L2 mezi kroky dá `Interrupted`.
- Pořadové číslo záměru: monotónní, roste při každém IntentSelected,
  přežije `ExportState`/`ImportState`; opětovné zvolení téže činnosti
  v témže tiku má nové číslo a krok ho v témže tiku neprovede.
- Dokončení, selhání a ztráta cíle: přesná posloupnost záznamů logu
  podle tabulky sekce 4.2, odložený záměr zůstává kandidátem, žádné
  volání `CompleteIntent`/`CancelIntent`.
- Držení (sekce 4.8): Escape přes konec Detected, vynucený Rest přes
  konec FullyExhausted, přerušení L1, běžný Rest L3 nedržený, bez
  provádění beze změny chování řezu 1.
- Klíče: `OwnedValues` činností přesně tři, `chase_started_tick` chybí;
  uložení a obnovení stavu uprostřed Eating/Resting bez zdvojení účinku;
  neplatný obnovený stav se odmítne.
- Rest: přesná změna bodů únavy za známý počet tiků, ukončení na
  Tired i na `PlannedTicks`, kolaps během Rest.
- Idle: Waiting se samo nedokončuje, pohyb stojí, `ReportActivity(Rest, 0)`.
- Mapování `ActivityKind` pro každou fázi tabulky sekce 4.5.
- Escape: hrozba se pohybuje, hrozba zmizí, vzdálenost 0 na startu,
  dosah vidění menší než bezpečná vzdálenost, kolaps během útěku,
  dokončení přesně na bezpečné vzdálenosti a ne před ní.
- Eat/Drink: dorazení v toleranci, zdroj zmizí nebo změní id před
  dorazením i během účinku (TargetLost), potřeba na 0 ukončí dřív než
  `PlannedTicks` a naopak, účinek přesnou hodnotou za tik.
- `Progress`: každý řádek tabulky sekce 4.1, nikdy `NaN`, mimo log.
- Konfigurace: rozsahy, úplnost (Escape při vnímání, Escape a Eat/Drink
  bez WorldQuery nebo pohybu, činnost rozhodování mimo
  `ExecutedActivities`) se odmítne výjimkou při sestavení.
- Složení reálných modulů bez cyklu a duplicitního klíče.

### 9.3 Regrese, alokace a výkon

- SCN.01 až SCN.06 a všechny testy po 2B procházejí bez oslabení asercí;
  jediné povolené změny asercí jsou dvě aserce počtu klíčů činností
  (sekce 4.3), vyjmenované v reportu. Testy pohybu po bezalokačním
  refaktoru procházejí beze změny.
- Alokace: `GC.GetAllocatedBytesForCurrentThread` v ustáleném stavu po
  zahřátí, pro vypnutý i zapnutý bufferovaný sink, s reálným pohybem,
  potřebami a stubem WorldQuery; krok pro každé workflow zvlášť. Cíl 0 B.
- Výkon: 1 000 entit, tik s rozhodováním v kadenci (se skutečným
  sestavováním z 2B) a krokem workflow pro všechny entity, s logováním
  i bez; rozpočet pod 2,5 ms na tik. Referenční čísla po opravené 2A
  (sdílená VM, orientační): tik 0,258 ms bez logu a 0,317 ms s logem,
  samotné sestavování 0,9 až 1,6 ms na kolo všech 1 000 entit. Měření
  víc než 2× horší než řez 2 znamená hledat příčinu.

### 9.4 Mermaid

- Nový graf workflow strany jelena (WF.Escape, WF.Rest, WF.Idle,
  WF.Eat, WF.Drink se stavy a TR přechody podle X8) v
  `docs/Resources/Organismus/diagramy/`, generovaný rozšířeným
  `generuj_diagramy.py`; `.mmd` se ručně neupravuje.
- `kontrola_shody.py` se rozšíří o shodu grafu s X8 a s kroky
  workflow v kódu; neshoda končí kódem 1 a znamená nehotový řez.
- Stávající graf kostry rozhodování zůstává aktuální; README diagramů
  se aktualizuje o nový graf.

## 10. Odchylky a doplňky proti specifikaci

Specifikace se v řezu 3 nemění. Odchylky se zapíší do reportu větve
a návrh zápisu do specifikace se předloží Janovi zvlášť:

1. **WF.Rest `v1=castecne` v X8** proti M06.S11 a OPEN.09. Řez 3 provádí
   běžný i vynucený Rest ve v1; návrh: sjednotit značení v X8 na `v1=v1`.
2. **Cesta zápisu událostí IntentCompleted/TargetLost.** Producent
   v záznamu je `cinnosti` podle specifikace; zapisuje je rozhodování přes
   `NotifyEvent`, aby log držel jeden zapisovatel pořadových čísel.
3. **`ApplyActivityEffect` jako vnitřní krok**, ne veřejná operace.
4. **Nové parametry konfigurace provádění** (rychlosti účinků Eat/Drink
   v bodech za herní hodinu, `RestCompleteStage`, úrovně aktivity, režimy
   pohybu, `ExecutedActivities`; `arrival_tolerance_m` existuje) zatím nejsou
   PAR záznamy; návrh zápisu do M06.S5.
5. **Vnitřní účetnictví v uloženém stavu bez klíče specifikace:**
   `LastStepTick`, `SteppedIntentSequence`, `StartFatigueStage` v činnostech;
   `IntentSequence`, `CurrentSelectionLayer` v rozhodování.
6. **Pravidlo držení Escape a vynuceného Restu** (sekce 4.8) zpřesňuje
   X6 a M06.S11; návrh zápisu do X6.
7. **Tabulka přechodů X8 jako data v kódu** (sekce 4.2) zdvojuje X8;
   shodu hlídá `kontrola_shody.py`.
8. **Bezalokační refaktor pohybu** je zásah mimo M06 vynucený alokačním
   pravidlem; veřejný kontrakt pohybu se nemění.
9. **Známá nekonzistence:** `CompleteIntent` naslepo obnovuje odložený záměr
   (rozpor s OPEN.14). Provádění ho nepoužívá; oprava veřejného API
   řezu 1 je samostatný návrh.
10. **Kolaps nad Escape** (rozhodnutí Jana 12. 12. 2026, sekce 4.8): X8
    TR.Prehled.12 („a není Detected“) a TR.Prehled.16 („kromě Escape“)
    platí od FullyExhausted; při Collapsed kód dává L2 přednost i před L1
    a přeruší Escape podle X6. Návrh zápisu: doplnit výjimku Collapsed do
    podmínek TR.Prehled.12 a TR.Prehled.16.
11. **Konec Restu zlepšením proti stupni při zahájení** (oprava B1) zpřesňuje
    TR.Prehled.19 a M06.S11; návrh zápisu do X8.

## 11. Otevřené body

Body, které plán dřív nechával Janovi, jsou rozhodnuté (sekce 2.1):
rozdělení 3A/3B, refaktor pohybu, `RestCompleteStage = Tired`, `ResourceId`
v 2B, jednotky Eat/Drink, Escape bez WorldQuery jako chyba sestavení,
držení Escape a Restu, díry kontraktů. **Start 3A neblokuje žádný bod.**
Zbývá:

1. **Kolaps během Escape:** rozhodnuto Janem 12. 12. 2026 při auditu 3A,
   kolaps přeruší Escape a vynutí Rest (sekce 4.8).
2. **Sdílená instance WorldQuery** mezi rozhodováním a činnostmi se
   fasádou ověřit nedá; zatím konvence volajícího a test scénáře.
3. **Limit zablokovaného útěku** (sekce 5.4): v řezu 3 bez limitu, návrh
   po zkušenosti ze scénářů, obdobně OPEN.06 u lovu.
4. **Dieta u Eat při provádění:** odklad z řezu 2 pokračuje.
5. **OPEN.20 Idle jako činnost:** řez 3 předjímá variantu A jako řezy
   1 a 2.
6. **OPEN.63 bezpečné místo a místo odpočinku** jako dotaz světa: řez 3
   ho nepotřebuje.
7. **OPEN.18 úrovně aktivity a kalibrace rychlostí účinků:** pracovní
   hodnoty konfigurace, kalibrace po scénářích.
8. **OPEN.61 retence záznamu a OPEN.69 pořadí událostí:** řez 3 drží
   stávající model a nesmí znemožnit plný model.
9. **Umístění konfigurace** rozhodování a činností v `OrganismDefinition`.

## 12. Akceptační kritéria a pravidla práce

### 12.1 Akceptační kritéria řezu 3 (po 3B)

- `StepActivity` provádí WF.Escape, WF.Rest, WF.Idle, WF.Eat a WF.Drink
  podle X8; každý přechod je řádkem tabulky X8 a je v logu s TR id
  a společným pořadovým číslem; dokončení, selhání a ztráta cíle jdou
  jen přes `NotifyEvent` a spouštějí okamžitý přepočet (OPEN.17).
- Jelen s hladem, žízní a únavou (OPEN.09) projde SCN.07: Eat, Drink,
  Rest a Escape do bezpečné vzdálenosti 30 m s držením přes konec
  Detected, vše z logu a stavu, determinismus hashem logu ze dvou běhů.
- Vynucený Rest drží do Tired, přerušit ho smí jen L1; běžný Rest drží
  jen podle závazku a hystereze z 2B.
- Klíče činností jsou přesně `action_outcome`, `action_arrived`,
  `action_elapsed_ticks`; `chase_started_tick` neexistuje; stav provádění
  i pořadové číslo záměru se ukládají a obnovují bez zdvojení účinku.
- Účinky na potřeby běží jen po dorazení, jednotky sedí (body za herní
  hodinu u Eat/Drink, herní hodiny u Restu), druh činnosti podle
  mapování `ActivityKind`; testy ověřují přesné hodnoty.
- Hraniční stavy sekce 5.6 mají testy; žádný `NaN`; `Progress` podle
  vzorců sekce 4.1 a mimo log; neplatná nebo neúplná konfigurace se
  odmítne při sestavení.
- Regrese SCN.01 až SCN.06 a všechny testy po 2B procházejí; jediné
  změny asercí jsou dvě aserce počtu klíčů činností, vyjmenované
  v reportu. Specifikace, fingerprinty a goldeny beze změny.
- 0 B alokací v ustáleném tiku pro obě varianty sinku a každé workflow,
  včetně reálného kroku pohybu; tik 1 000 entit pod 2,5 ms s logováním
  i bez, čísla v reportu.
- Mermaid graf workflow jelena je generovaný, kontrola shody prochází
  včetně tabulky přechodů, graf odpovídá kódu a X8.
- Report větví vyjmenuje změny povrchu API, odchylky sekce 10, pracovní
  hodnoty sekce 6 a zbývající otevřené body sekce 11.

### 12.2 Pravidla práce

Jako v plánu řezu 2 sekce 11 a `AGENTS.md` repa:

- Implementace Utalag ve vlastní větvi (`m06-rez-3a`, pak `m06-rez-3b`),
  malé commity, jedna větev na krok, větve se nemažou.
- Dodání mboxem Janovi; Janův audit proti specifikaci, `AGENTS.md`,
  testům a výkonovým limitům; merge do main jen se souhlasem Jana.
- Žádné tiché opravy specifikace; rozpory se hlásí v reportu
  s návrhem zápisu.
- Testy, fingerprinty a goldeny beze změny, kromě dvou vyjmenovaných
  asercí o počtu klíčů činností.
- Nulové alokace v ustáleném tiku, rozpočet tiku pod 2,5 ms při
  1 000 entitách, měřeno v obou větvích.
- Anglické názvy typů a metod, české jen ModuleIds a klíče stavu,
  XML dokumentace česky. Komunikace česky a stručně, report končí
  navrženými dalšími kroky.
- Organismus je obecný model; jelen je konfigurace, ne zvláštní kód.

## 13. Stav po auditu 3A (12. 12. 2026)

Skeptický audit větve `m06-rez-3a` a opravy schválené Janem téhož dne:

1. **B1, konec Restu (oprava):** Rest se dokončí, až stupeň únavy klesne
   na `RestCompleteStage` nebo lepší a zároveň je lepší než stupeň při
   zahájení záměru. Bez toho se L3 Rest zvolený při Tired dokončil
   v témže tiku a výběr a dokončení se opakovaly každý tik (6 záznamů
   logu za tik). Stupeň při zahájení se ukládá v
   `ActivitiesState.StartFatigueStage`; starší uložený stav bez něj má
   výchozí Rested, Rest se pak únavou nedokončí a smyčka nevzniká.
2. **Kolaps nad Escape (rozhodnutí Jana):** při Collapsed má L2 přednost
   i před L1 a přeruší i držený Escape; od Rested po FullyExhausted L1
   Escape přeruší jakýkoli Rest včetně drženého L2 (sekce 4.8, odchylka
   10 v sekci 10). Žádný existující test opak nečekal.
3. **`ActivityOutcome.Interrupted`:** rozhodování přepisuje záměr před
   krokem činností (pořadí tiku sekce 5.1), takže krok přerušení mezi
   kroky nehlásí, ale rovnou převezme nový záměr s novým pořadovým
   číslem. Přerušení zaznamenává log rozhodování (IntentInterrupted
   a přechod ven). `Interrupted` zůstává pro změnu záměru uvnitř kroku
   (`TryAdvanceWorkflow` vrátí false); tabulka 5.6 a XML dokumentace
   jsou sladěné. Odložit krok nového záměru o tik jen kvůli hlášení
   `Interrupted` by bylo proti pravidlu, že nově zvolený záměr se provádí
   od dalšího kroku.
4. **Přechodný stav Escape v 3A:** WF.Escape provádí až větev 3B. Do té
   doby krok Escape skončí `Failed` a `NotifyEvent(WorkflowFailed)` při
   trvajícím Detected v témže tiku znovu zvolí Escape, takže každý tik
   vznikne nový výběr (smyčka Failed a znovu L1). Ta je vědomě přijatá
   jen do 3B, která ji odstraní skutečným prováděním útěku (sekce 5.4).
5. **Další opravy:** validace `DecisionModule.ImportState` (záporné
   `IntentSequence` a neplatná `CurrentSelectionLayer` se odmítnou),
   kolaps ve FindPlace hlásí `ReportActivity(Rest, 0)` bez přesunu, Idle
   předává terén volajícího, výkonový test má neměřený zahřívací průchod
   a alokační testy měří až po zahřátí. Testovací běžec má vypnutý
   souběžný GC: alokační testy (i ty z 2A a 2B) dřív zhruba v každém
   třetím běhu zachytily 1,6 až 24 KB i na nezměněném kódu, bez
   souběžného GC bylo 8 z 8 běhů čistých. Kód modulu se tím nemění.

## 14. Stav po auditu 3B (13. 12. 2026)

Skeptický audit větve `m06-rez-3b` a rozhodnutí Jana téhož dne:

1. **B1, smyčka útěku (varianta A):** L1 vynutí Escape jen pro vnímanou
   hrozbu, která je ve světě blíž než bezpečná vzdálenost (ostré `<`,
   stejná mez, na které provádění útěk dokončí). Hrozba v bezpečné
   vzdálenosti nebo dál a hrozba, kterou svět nezná, L1 nespustí; platí L3
   i při trvajícím `Detected`. Z více hrozeb se přeskočí vzdálené a L1 cílí
   na první blízkou. Tím zmizela smyčka „vybrat Escape, hned SafeReached,
   znovu vybrat“ každý tik po dosažení bezpečné vzdálenosti, při první
   detekci dál než bezpečná vzdálenost i po zmizení hrozby ze světa.
   Bez dotazu na svět nebo bez pohybu se vzdálenost změřit nedá a L1
   platí jako v řezech 1 a 2.
   - Bezpečná vzdálenost je zkopírovaná do konfigurace rozhodování:
     `DecisionConfiguration.FleeSafeDistanceM` (parametr konstruktoru
     `fleeSafeDistanceM = 30`, konečné číslo > 0, jinak výjimka). Sestavení
     `ActivitiesModule` s prováděným Escape odmítne neshodu s
     `ActivitiesConfiguration.FleeSafeDistanceM` výjimkou.
   - Testovací scénáře L1 (SCN.03, SCN.04, OPEN.14 B, držení 3A, kolaps
     nad Escape) mají hrozbu nově ve stubu světa do 30 m; jejich aserce se
     nezměnily. Test 3A „hrozba mimo svět dokončí Escape“ odebere hrozbu
     ze světa až po zvolení Escape.
   - **Kmitání na hranici útěku (uzavřeno, rozhodnutí Jana 13. 12. 2026,
     kombinace A + B):** dřív L3 po útěku volila cíl uvnitř nebezpečné zóny
     (např. Eat u zdroje 9 m od trvale `Detected` hrozby), jedinec se vrátil
     pod 30 m a L1 znovu zvolila Escape zhruba jednou za kadenci. Řešení:
     - **B, prostorová hystereze L1:** `DecisionConfiguration.FleeTriggerDistanceM`
       (parametr `fleeTriggerDistanceM = 25`, pracovní; konečné číslo > 0
       a nejvýš `FleeSafeDistanceM`, rovnost povolena, jinak výjimka).
       Neutíkající jedinec spustí L1 jen pro hrozbu blíž než vzdálenost
       spuštění (< 25 m). Běžící Escape drží L1 s mezí `FleeSafeDistanceM`
       (< 30 m), takže útěk zahájený na 15 m doběhne přes pásmo 25 až 30 m
       až na 30 m. Po dokončení útěk neběží a hrozba v pásmu 25 až 30 m L1
       nespustí, až pod 25 m.
     - **A, nebezpečné cíle L3:** při `Detected` je kandidát (L3 i běžící
       nebo odložený záměr v přípustnosti), jehož cíl s polohou (bod nebo
       entita) leží blíž k některé vnímané hrozbě se známou polohou ve světě
       než `FleeSafeDistanceM`, nepřípustný s novým důvodem
       `RejectionReason.TargetInDanger` (poslední v pořadí kontrol
       přípustnosti). Hrozba je jako u L1 vnímaná entita mimo whitelist se
       silou > 0. Idle bez cíle zůstává vždy přípustný; Rest na místě uvnitř
       nebezpečné zóny se vyřadí, mimo ni zůstává. Po konci `Detected` jsou
       cíle znovu přípustné. Vynucené záměry L1 a L2 se kontrolou nevyřazují.
     - **Časový debounce v M06 je odložen** (rozhodnutí Jana 13. 12. 2026);
       A + B kmitání v testech odstraňují bez něj (300+ tiků bez nového
       zvolení Escape i cíle v nebezpečné zóně).
2. **D2, důvod dokončení útěku:** nový výčet `CompletionReason` (None,
   SafeDistanceReached, ThreatGone, ThreatOutOfSight), pole
   `DecisionEventLogEntry.CompletionReason` (součást hashe logu) a volitelný
   parametr `IDecision.NotifyEvent(..., CompletionReason completionReason
   = CompletionReason.None)`. Jiný důvod než None smí jen
   `WorkflowCompleted`, jinak `ArgumentException` bez zápisu. Provádění
   předává důvod podle podmínky SafeReached (sekce 5.4). Bez alokací.
3. **D3, konec útěku podle dosahu vidění:** kód beze změny; sekce 5.4 bod 3
   popisuje potvrzený přísnější výklad (vzdálenost ≥ dosah vidění
   a hrozba není vnímaná).
4. **Testy z auditu:** alokační a výkonové testy Escape měří skutečný útěk
   v Running (dřív hrozba za bezpečnou vzdáleností dokončila útěk hned
   a měřil se jen výběr a dokončení), výkon Eat pro 1 000 entit, zmizení
   hrozby během útěku, regresní testy B1 a D2.
