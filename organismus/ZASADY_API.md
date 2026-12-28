# Zásady API organismu

Debata Jana a Utalaga, 12. 12. 2026, opraveno po auditu téhož dne.

Stav: **závazná pravidla schválená Janem 12. 12. 2026** (souhlas s doporučenými
opravami auditu). Dokument je připravený k zařazení do `docs/` jako
pravidla pro další řezy. Do specifikace se nic nezapisuje potichu (sekce 8).

Rozhodnutí Jana 12. 12. 2026 k tomuto dokumentu:

- Zásady platí jako závazná pravidla po zapracování oprav auditu.
- Veřejný povrch se vyjmenuje celý, včetně kompozičního API, hodnotových typů
  a katalogů. Zúžení povrchu (převod na `internal`) se řeší až u fasády pro
  Godot, ne teď.

Východisko: API se navrhuje, jako by ho používal někdo cizí, i když ho
zatím používáme jen my. Fasáda do Godotu, server, budoucí moduly a my dva
za půl roku jsme pro dnešní kód cizí uživatelé. Malé a jasné rozhraní se
míň rozbíjí při každém řezu a drží otevřenou možnost model sdílet nebo
prodávat, aniž by se kvůli tomu dnes cokoli dělalo navíc.

Organismus je obecný model, konkrétní organismus určí konfigurace.
API proto popisuje mechanismy a kontrakty, ne vlastnosti druhů.

## 1. Povrch API

Veřejné API jádra `Willage.Organism` je **přesně množina veřejných typů**
vyjmenovaná níže. Stav odpovídá větvi `m06-rez-3a` (main `01441ae` po merge
řezu 2B plus řez 3A, řez 5 fáze 5K a 5A): 122 veřejných typů (oprava počtu 2026-12-14, výčet z kódu dává 120; NutritionConversion je od auditu 5A vnitřní; řez 2B F2.7 přidává SpeciesAnatomyProfile a SpeciesAnatomyPart podle R2-14, celkem 122; migrace N1 rozhodnutí D1 2026-12-16 nahrazuje SpeciesAnatomyPart typem SpeciesAnatomyRow, počet zůstává 122). Zařazení do skupin je
podle účelu; seznam se generuje z kódu příkazem v sekci 1.10 a při každé
změně povrchu se aktualizuje.

### 1.1 Kompozice a fasáda

`IOrganismModule`, `OrganismFacade`, `OrganismDefinition`, `ModuleSet`,
`ModuleDescriptor`, `ModuleCadence`, `CadenceKind`, `ModuleIds`,
`ComposeException`, `ComposeError`.

### 1.2 Rozhraní modulů (dědí z `IOrganismModule`)

`IIdentity`, `IAnatomy`, `IAttributes`, `IPotreby`, `IVyziva`, `IPerception`,
`IMovement`, `IDecision` (od auditu 3B volitelný parametr `completionReason` v `NotifyEvent`; od řezu 4A důvod neúspěchu lovu i u `WorkflowFailed`), `IActivities`.

### 1.3 Konkrétní moduly

`IdentityModule`, `AnatomyModule`, `AttributesModule`, `PotrebyModule`,
`VyzivaModule`, `PerceptionModule`, `MovementModule`, `DecisionModule`,
`ActivitiesModule`.

Konkrétní třídy jsou veřejné kvůli konstrukci (konstruktor a statický
`Descriptor`). **Každý veřejný člen konkrétní třídy navíc oproti jejímu
rozhraní je součást povrchu.** Nové takové členy se nepřidávají; co uživatel
potřebuje, patří do rozhraní modulu, co potřebují jen testy, je `internal`.
Příklad: `DecisionModule.Configuration` a `DecisionModule.WorldQuery` jsou po
opravě 2A `internal`.

### 1.4 Služby světa a okolí (nejsou moduly)

`IWorldQuery` s `WorldEntityInfo` (od řezu 4A nepoziční vlastnost `SpeedMS`, konečná a nezáporná), `WorldResourceInfo` (od řezu 5A `RemainingMassKg`, `EnergyKJPer100g`, `SmellOutputRadiusM`), `WorldEntityKind`,
`ResourceKind`; od řezu 5A zápisová služba `IWorldCarcassAccess` (včetně `TryGetCarcass` od 5C, Q4); `ITerrainSurface`; `IDecisionLogSink` s implementacemi
`NullDecisionLogSink` a `BufferedDecisionLogSink`.

### 1.5 Konfigurace jako data

Identita, anatomie, atributy: `SpeciesIdentity`, `SpeciesAnatomy`
(od řezu 2B F2.7 volitelný parametr konstruktoru `profile` a vlastnost
`Profile`), `SpeciesAnatomyProfile`, `SpeciesAnatomyRow`,
`SpeciesAttributes`, `AttributeSet`, `AttributeBaseline`. Profil
anatomie nese typ úchopu, deklarovaný počet částí schopných úchopu,
příznak organismu bez trupu a ploché řádky anatomie jako řetězcové
klíče z dat: řádek objektu se skupinou, variantou a počtem instancí
a řádek entity s indexem nadřazeného řádku a počtem entity na jeden
objekt, takže struktura vnořené anatomie katalogu jde z řádků
zpětně složit (migrace N1, rozhodnutí D1 Jana 2026-12-16, náhrada
typu SpeciesAnatomyPart typem SpeciesAnatomyRow, povrch zůstává
122 typů). Volné části v profilu nejsou uložená hodnota ani výpočet
a žádný modul ho zatím nečte.
Potřeby a výživa: `SpeciesNeeds`, `NeedProfileEntry`, `ReferenceNeedRates`,
`FatigueRates` (od větve `m03-sprint-fatigue` i vlastnost `Sprint` a volitelný parametr konstruktoru `sprint`), `SpeciesNutrition`.
Vnímání: `SpeciesPerception`, `PerceptionActivityMultipliers`,
`PerceptionActivityTables`, `PerceptionListRule`.
Pohyb: `SpeciesMovement`.
Rozhodování: `DecisionParameters`, `DecisionConfiguration` (od auditu 3B navíc
`FleeSafeDistanceM` a `FleeTriggerDistanceM`, parametry konstruktoru
`fleeSafeDistanceM = 30` a `fleeTriggerDistanceM = 25`; od řezu 4A navíc
`TreatUnlistedAsThreat` a `HuntGiveUpFatigueStage`), `ActivityDefinition`,
`ResponseCurve` (řez 5 fáze 5K: křivka odezvy síly potřeby; `ContinuationCostFactor` od 5A).
Provádění: `ActivitiesConfiguration` (od řezu 4A navíc 11 parametrů lovu:
pauza, stropy hledání, plížení a stíhání, hranice pásem, dosahy výpadu
a úlovku, práh rychlosti kořisti a tři režimy pohybu lovu; od řezu 4B
navíc dvanáctý parametr `HuntApproachMaxTicks`, pojistný strop celého
přiblížení, rozhodnutí A4-02, DEV.138).

### 1.6 Katalogy a identifikátory

`ActivityCatalog` (včetně tabulky přechodů X8 `WorkflowTransition`),
`ActivityIds`, `DecisionEvents`, `NeedIdExtensions`.
Statická pravidla a tabulky: `AttributeBonusTable`, `SizeClassRules`,
`StimulusRules`, `MobilityRules`.
Výchozí hodnoty v katalogu (ceny, `half_distance_m`) jsou pracovní preset
konfigurace, ne vlastnost modulu (sekce 2).

### 1.7 Hodnotové typy stavu, záměru a vnímání

`BehaviorState`, `IntentTarget`, `IntentState`, `IntentCandidate`, `IntentOption`,
`DecisionTrace`, `TraceCandidate`, `TraceCandidateBuffer`, `LayerCheck`,
`PerceivedEntity`, `PerceptionInputs`, `PerceptionOutputs`, `PerceptionTargetInfo`,
`InterestEntry`, `SuspicionSource`, `MoveTarget`, `ActivityStepResult`,
`ActivityProgress`, `ActivitiesState` (od řezu 4A navíc pole `ChaseStartedTick` a `StalkStartedTick` s výchozí minus 1).

### 1.8 Záznamy logu

`DecisionLogEntry`, `DecisionLogKind`, `DecisionLogRef`, `DecisionEventLogEntry` (od auditu 3B pole `CompletionReason`),
`DecisionEventKind`, `WorkflowTransitionLogEntry`.

### 1.9 Výčty

`ActivityKind` (od větve `m03-sprint-fatigue` i hodnota `Sprint`), `ActivityOutcome`, `AllowedMovement`, `AttributeId`, `AwarenessPhase`, `CandidateOrigin`,
`CompletionReason` (od auditu 3B, důvod dokončení v IntentCompleted; od řezu 4A navíc `Caught`, čtyři důvody vzdání honu a `SearchTimeout` na konci výčtu), `DangerLevel`,
`DecisionLayer`, `DietType`, `FatigueStage`, `Heading8`, `HungerLevel`,
`InterruptReason`, `MovementMode`, `NeedId`, `PerceptionActivity`,
`RecalculationReason`, `RejectionReason` (od auditu 3B i člen `TargetInDanger`, od řezu 4A i člen `Fatigued` na konci výčtu), `RelationKind`,
`ResponseCurveKind` (řez 5 fáze 5K), `SenseKind`, `Sex`,
`SizeClass`, `SpeciesRarity`, `TargetKind`, `ThirstLevel`, `TriggerKind`.

### 1.10 Pravidla povrchu

- Co není ve výčtu 1.1 až 1.9, je vnitřek. Vnitřek se smí měnit bez ohledu
  na uživatele, povrch ne.
- Nový veřejný typ nebo veřejný člen se přidává vědomě, s důvodem
  v reportu větve, ne jako vedlejší efekt implementace. Report větve
  vyjmenuje každou změnu povrchu a tento seznam se ve stejné větvi upraví.
- Seznam se ověřuje z kódu, např.
  `grep -rhoE "^\s*public (sealed |static |abstract |readonly |partial |record |ref )*(class|struct|interface|enum|record) [A-Za-z0-9_]+" --include=*.cs cs/Willage.Organism`.
  Automatický test povrchu je vhodný krok, až se bude zužovat pro fasádu.
- Zúžení povrchu (konkrétní moduly, pomocné tabulky a pravidla jako
  `internal`) se řeší až u fasády pro Godot (rozhodnutí Jana 12. 12. 2026).

## 2. Konfigurace jako data

- Konkrétní organismus určuje konfigurace: sestava modulů, potřeby,
  činnosti, parametry a presety. Kód modulu neobsahuje vlastnosti druhů.
- Výchozí hodnoty zapsané v kódu (např. `ActivityCatalog`, `DecisionConfiguration.Default`,
`half_distance_m = 25`) jsou **pracovní preset** konfigurace s označeným
  statusem, ne vlastnost modulu. Modul s nimi pracuje jen přes předanou
  konfiguraci; přesun presetů do datových souborů je pozdější krok.
- Každý nový parametr je data konfigurace s pracovním nebo rozhodnutým
  statusem, ne konstanta v kódu modulu.
- Konfigurace se validuje při vytvoření a neplatná se odmítne výjimkou
  s jasnou zprávou (např. složky ceny mimo rozsah 0 až 1). Tichá oprava
  neplatné konfigurace není dovolená.
- Kolekce v konfiguraci se navenek vydávají jen pro čtení tak, aby nešly
  přetypovat a měnit (např. `Array.AsReadOnly` vytvořené jednou v konstruktoru).
- Presety jsou konfigurace, ne další datová vrstva ani kód.

## 3. Kontrakty modulů

- Každý modul má jedno veřejné rozhraní dědící z `IOrganismModule`,
  datový identifikátor v `ModuleIds` a deklarované závislosti.
  Závislosti nesmí tvořit cyklus, sestavení fasády cyklus odmítne
  (`ComposeException` s `ComposeError.DependencyCycle`).
- Veřejné členy konkrétní třídy modulu navíc oproti rozhraní jsou součást
  povrchu (sekce 1.3) a nepřidávají se.
- Modul čte cizí stav jen přes rozhraní vlastníka, zapisuje jen vlastní
  klíče. Každá hodnota má právě jednoho vlastníka.
- Volitelná závislost znamená definované chování bez ní, popsané
  v kontraktu a pokryté testem, ne náhodné selhání ani tichý chybný
  výsledek. Příklady: bez pohybu je faktor vzdálenosti pracovní hodnota 1;
  bez pohybu se na nejbližší zdroj nedotazuje a kandidát se vyřadí
  důvodem `MissingMeans` (oprava 2A).
- Přesné signatury místo slovních popisů. V horké cestě žádné
  `List<T>`, `IEnumerable<T>` ani LINQ, jen předané buffery, `Span<T>`
  a `bool TryGet...(..., out struct)`. Průchod cizí kolekcí indexovaným
  `for`, nikdy `foreach` nad `IReadOnlyList<T>`.
- Názvy typů a rozhraní anglicky, české jen datové identifikátory
  modulů a klíče ze specifikace, XML dokumentace česky.

## 4. Služby světa

- Svět kandidáty nesestavuje ani nehodnotí, jen odpovídá na dotazy
  (OPEN.64). `IWorldQuery` je úzké a typované podle skutečných dotazů,
  ne obecný dotazovací jazyk a ne univerzální správce zdrojů.
- Nový dotaz se přidává, až ho řez skutečně potřebuje, a v plánu se
  výslovně vyjmenuje, co se vědomě nedefinuje.
- Služba se předává volajícím jedním ze dvou dovolených způsobů:
  - **konstruktorem**, když ji modul drží po celou dobu života
    (`IWorldQuery`, `IDecisionLogSink`);
  - **parametrem volání**, když jde o vstup kroku simulace
    (`ITerrainSurface` v `IMovement.Step(tick, terrain)` a podle plánu řezu 3
    v `IActivities.StepActivity(tick, terrain)`).
  Způsob se u každé služby uvede v kontraktu a nemění se bez záznamu
  v reportu. Ve scénářích službu nahrazuje stub se stejným rozhraním.

## 5. Log a pozorovatelnost

- Rozhodnutí jde zpětně přečíst: kandidáti, původ, spouštěč a jeho
  zdroj, přípustnost a důvod vyřazení, složky skóre, cena a váhy,
  vrstva, důvod přepočtu. DecisionTrace a log se zapisují ze stejných
  dat.
- Formát logu je součást API. Nové důvody vyřazení a složky se přidávají
  bez změny struktury záznamu, hodnoty výčtů se přidávají na konec a
  nepřečíslovávají.
- **Změna kapacity je změna formátu.** Zvýšení `DecisionTrace.MaxCandidates`
  z 8 na 16 v řezu 2A změnilo veřejný `TraceCandidateBuffer`, velikost
  záznamu a jeho paměť. Taková změna se hlásí v reportu větve jako změna
  formátu i povrchu, s dopadem na paměť a hash.
- Logování nesmí změnit chování ani alokace simulace, vypnutý i zapnutý
  bufferovaný sink alokují v ustáleném tiku 0 B.
- **Rovnost záznamů s inline polem je obsahová (mini řez po 4B).**
  `DecisionTrace` (a z něj `BehaviorState`) porovnává a hashuje jen prvních
  `CandidateCount` kandidátů, smetí za nimi se ignoruje. Samotný
  `TraceCandidateBuffer` porovnává všech 16 slotů. Porovnání, hash i
  `HashSet` nealokují. Počet veřejných typů se tím nemění (jen členy).
- **Řez 5 fáze 5B (členy, bez nových typů):** `IVyziva` nese čtení žaludku a zásobníku s tikem (`Hunger`, `StomachPoints`, `StomachFreePoints`, `StomachKJ`, `EnergyStoreKJ`, `EnergyStoreFraction`, `IsStarving`, `IsReserveDeclining`) a bez tiku (`EnergyStoreReferenceKJ`, `EnergyStoreStartKJ`, `HungerPointsPerKg`), `Eat` vrací přijatou energii. `VyzivaModule` nemá veřejný člen navíc oproti `IVyziva`.
- **Řez 5 fáze 5C (členy, bez nových typů):** dotaz na mrtvolu podle id je na `IWorldCarcassAccess.TryGetCarcass` (Q4, přesun z dočasného `IWorldQuery.TryGetResource` ve 5B); `IWorldQuery` zůstává jen entita a nejbližší zdroj podle druhu.

## 6. Kontrakty chování

Součástí API nejsou jen signatury, ale i záruky, na které se uživatel
spoléhá:

- Determinismus: stejný vstup a konfigurace dají stejný běh a stejný
  hash logu. Žádné `System.Random`, pořadí kandidátů a remíz je pevné
  a popsané.
- Alokace: 0 B v ustáleném tiku, ověřitelné přes
  `GC.GetAllocatedBytesForCurrentThread` po zahřátí.
- Výkon: rozpočet tiku pod 2,5 ms při 1 000 entitách, měřený
  s logováním i bez něj. Čísla z cizího stroje jsou orientační, práh se
  neuvolňuje.
- Vrstvy a záruky (nejsou pravděpodobnostní):
  - **L1 útěk** nastane při rozhodnutí (kadence nebo událost), když je
    fáze vnímání `Detected` **a** existuje vnímaná entita mimo whitelist
    (vztah jiný než `Safety`) se silou > 0. Mezi rozhodnutími se fáze
    nevyhodnocuje.
  - **L2 vynucený odpočinek** od prahu `FullyExhausted`, vyhodnocený při
    rozhodnutí.
  - Jinak rozhoduje utilita (L3).
- Uložení a obnovení stavu: **cíl** je, aby celý stav organismu přežil
  uložení a obnovení včetně pauz, závazků a odložených záměrů. Skrytý
  stav mimo `ExportState`/`ImportState` je dluh. Dnes má
  `ExportState`/`ImportState` jen modul rozhodování; dluh ostatních modulů
  je v sekci 10.

## 7. Chyby a hranice

- Neplatná konfigurace, duplicitní klíč a cyklus závislostí jsou chyby
  při sestavení, ne za běhu simulace. Odmítají se výjimkou s důvodem.
  Patří sem i konfigurace, které by za běhu vedly k opakovanému selhání
  (např. Escape bez `IWorldQuery`, plán řezu 3).
- Chybějící prostředek, neplatný cíl a nesplněný spouštěč nejsou chyby,
  ale důvody vyřazení kandidáta v záznamu rozhodnutí.
- Kapacity jsou pevné a sjednocené napříč výpočtem, tracem a logem,
  fallback má vyhrazené místo a přidává se podle skutečného obsahu
  bufferu. Přetečení kapacity se počítá jako zahození v záznamu, nikdy
  jako růst bufferu v tiku ani pád.
- Reprezentace chybějící hodnoty je předepsaná: skóre nepřípustného
  kandidáta je `0.0` s příznakem, nikdy `NaN`.
- Rozsahy hodnot z dokumentace platí i v kódu: co je dokumentované jako
  0 až 1, se v kódu ořízne nebo validuje (např. síla kandidáta
  `NeedStrength`, oprava 2A).

## 8. Verzování a kompatibilita

- Dokud model používá jen Willage, API se smí měnit po řezech, ale
  každá změna povrchu i formátu logu se vyjmenuje v reportu větve
  a seznam v sekci 1 se upraví.
- Odchylky proti specifikaci se zapisují jako odchylky schválené Janem
  a návrh jejich zápisu do specifikace se předkládá zvlášť. Specifikace
  se nemění potichu.
- Kdyby model šel ven, verze API, licence a podpora se rozhodnou
  zvlášť. Do té doby stačí držet povrch malý, konfiguraci jako data
  a jádro bez závislosti na Godotu.

## 9. Příklady a testy

- Scénáře SCN jsou ukázky použití i pojistka: nastavení, kroky, aserce
  nad logem. Nové chování přichází se scénářem nebo jednotkovým testem,
  ne s ručním pozorováním.
- **Dovolené:** jednotkový test interního kroku přes `InternalsVisibleTo`
  (např. `AssembleCandidates`, `IsHuntPaused`), pokud volá stejný kód, jaký
  běží v produkci.
- **Zakázané:** šev, který vkládá stav nebo kandidáty mimo produkční cestu
  a obchází tak veřejné API (např. `SetTestCandidates` řezu 1). Takový šev je
  dočasný, je označený a jeho odstranění má vlastní krok v plánu (řez 2B).
- Scénáře nad veřejným chováním (SCN) jdou přes veřejné API, ne přes
  interní kroky.
- Aserce se neoslabují. Změna očekávaného záznamu se v reportu vyjmenuje
  s důvodem.

## 10. Známé nekonzistence a otevřené body

- Názvy `IPotreby` a `IVyziva` jsou české, novější rozhraní anglická.
  Přejmenování je rozhodnutí Jana, do té doby se nové české názvy typů
  nezavádějí.
- Velikost povrchu: 122 veřejných typů včetně konkrétních modulů
  a pomocných tabulek. Zúžení se řeší u fasády pro Godot (rozhodnutí Jana
  12. 12. 2026).
- **Dluh uložení stavu:** `ExportState`/`ImportState` má `DecisionModule`
  a od řezu 3A i `ActivitiesModule`. Identita, anatomie, atributy, potřeby,
  výživa, vnímání a pohyb uložení stavu nemají; jsou otevřený dluh bez termínu.
- Umístění konfigurace rozhodování: slot v `OrganismDefinition` zatím
  neexistuje, konfigurace se předává konstruktoru modulu.
- Sdílená instance `IWorldQuery` pro víc modulů se fasádou ověřit
  nedá, zatím konvence volajícího.
- Retence záznamu rozhodnutí (OPEN.61) a pořadí a idempotence událostí
  (OPEN.69) nejsou rozhodnuté, současné chování je pracovní.
