# Plán mini řezu M06: drobnosti po řezu 4B (`m06-drobnosti-4B`)

Stav: SCHVÁLENO Janem 14. 12. 2026 (zpráva t213u). Plán je závazný pro implementaci na větvi
`m06-drobnosti-4B` založené z `main` `71a8aa9`. Dokument leží vedle plánů řezů 3 a 4:
`docs/Resources/Organismus/M06_rozhodovani_cinnosti/PLAN_M06_DROBNOSTI_4B.md`.

Značení původu tvrzení jako v plánu řezu 4: **ROZHODNUTO** (Jan), **OVĚŘENO** (přečteno
nebo spuštěno v repu na main `71a8aa9`), **PRACOVNÍ** (hodnota ke kalibraci),
**HYPOTÉZA** (nepotvrzeno), **ODCHYLKA** (vědomý rozdíl proti specifikaci).

## 1. Kontext

Audit řezu 4B nechal tři drobnosti, které žádný další plán nepokrývá (plány řezů 5 a 6
zatím neexistují). Mini řez je uzavře před řezem 5, aby se na nich nestavěl další kód.

### 1.1 Rozhodnutí Jana (14. 12. 2026, t213u)

1. **ROZHODNUTO:** mini řez se schvaluje a jde před řez 5.
2. **ROZHODNUTO:** hodnota `PAR.M06.hunt_max_chase_s` (180 s, v kódu
   `ActivitiesConfiguration.HuntMaxChaseTicks` = 1 800 tiků při 10 Hz) je **PRACOVNÍ**
   hodnota, ne rozhodnutí. Rozhodnutý je jen rozsah 2 až 5 minut (1 200 až 3 000 tiků).
3. **ROZHODNUTO:** sloupec `code=` u řádků PAR odkazuje na kód v `cs/Willage.Organism`
   (konkrétní soubor a člen nebo konstanta). Kód z prototypu MiniMax se nepoužívá ani
   neprochází; z něj se přebírají jen principy a kód se píše čistě znovu. Dosavadní
   odkazy `SpeciesDecision.*`, `SpeciesActivities.*`, `RozhodovaniModule.*` jsou
   odkazy na prototyp a opravují se na `Willage.Organism`.

### 1.2 Ověřený výchozí stav (main `71a8aa9`)

- OVĚŘENO: 1 499 testů OK, 0 chyb; 1 000 entit s lovem 0,61 až 0,69 ms (limit 2,5 ms),
  0 B alokací; `kontrola_shody.py` i `--self-test` končí 0 (10 mutací); 117 veřejných typů.
- OVĚŘENO: jediné varování buildu je CS8509 v `Attributes/AttributeBonusTable.cs`.

## 2. Body mini řezu a pořadí commitů

Pořadí: (0) plán, (1) měření alokací, (2) rovnost, (3) PAR. Každý bod je samostatný commit
(u bodu 3 může být víc commitů). Kód píše autor, poté následuje nezávislý skeptický audit
a opravy na téže větvi; merge do `main` jen s výslovným souhlasem Jana a vždy `--no-ff`.

### 2.1 Bod 1: sdílené měření alokací

**Problém (OVĚŘENO):** alokační testy občas hlásí 24 624 B
(`DecisionAssemblyTests.cs` řádky 102, 686, 715) a 5 856 B
(`ScenarioTests.EventPaths.cs` řádek 286) pod souběžnou zátěží. Hodnota mizí s
`TieredCompilation=0`, `TieredPGO=0` i `QuickJitForLoops=0`. **HYPOTÉZA:** během měření
dokončuje JIT na pozadí rekompilaci (tiering, OSR), a ta se promítne do počítadla vlákna.
Dnes je robustní jen `SteadyAllocatedBytes` v `ActivitiesTests.Audit3A.cs`
(zahřátí, pauza, druhé zahřátí); ostatní měření jsou holá `GC.GetAllocatedBytesForCurrentThread`.

**Řešení:** společný helper `AllocationProbe` v testovacím projektu (nový soubor
`AllocationProbe.cs`, `internal`, nezvyšuje počet veřejných typů knihovny):

- zahřátí, `Thread.Sleep(300)`, druhé zahřátí;
- měření v **3 oknech** po zadaném počtu iterací, výsledek je **minimum** oken (stálá
  alokace je ve všech oknech, jednorázový šum JIT jen v některém);
- smyčka oken s `MethodImplOptions.AggressiveOptimization`;
- při nenulovém výsledku vypíše všechna tři okna, aby šlo šum odlišit od skutečné alokace;
- `SteadyAllocatedBytes` se stane tenkým obalem nad helperem (stejná signatura), takže
  stávající volání se nemění.

Na helper se převedou všechna alokační měření (nalezená přes `GetAllocatedBytesForCurrentThread`
v `cs/Willage.Organism.Tests`): `DecisionAssemblyTests.cs` (4 místa), `ScenarioTests.cs`,
`ScenarioTests.Utility.cs`, `ScenarioTests.EventPaths.cs`. Buffery sinků ve scénářích
musí unést 3 okna (kapacity se případně zvětší, přetečení se kontroluje jako dnes).

**Sebekontrola:** test, že helper záměrně vloženou alokaci odhalí (krok alokující pole
v každé iteraci vrátí > 0 a krok bez alokace 0) a že jednorázová alokace jen v prvním okně
výsledek nezkazí (dokumentované chování minima).

**`<TieredPGO>false</TieredPGO>`:** nepřidává se, pokud helper stačí; jinak se přidá se
zdůvodněním a naměřenými daty.

**Ověření (musí se spustit):** celá sada aspoň 10x v Release; několik běhů pod souběžnou
zátěží (8 paralelních běhů na 8 jádrech). Časové limity při přetížení se ignorují, alokační
testy padat nesmějí.

### 2.2 Bod 2: obsahová rovnost DecisionTrace, BehaviorState, TraceCandidateBuffer

**Problém (OVĚŘENO):** `InlineArray` vlastnost neumí generovaná rovnost záznamů:
`==`, `Equals`, `GetHashCode` a použití v `HashSet` na `BehaviorState`, `DecisionTrace`
a `TraceCandidateBuffer` padají. V produkci se nepoužívají; testy to obcházejí ručně
(`ScenarioTests.cs` řádky 337 až 347, `ActivitiesTests.Slice4B.cs` řádky 160 až 165).

**Řešení (`DecisionTrace.cs`):** vlastní obsahové `Equals(TraceCandidateBuffer)`,
`Equals(DecisionTrace)`, `GetHashCode` a operátory `==`, `!=` tam, kde je to nutné,
vždy jen přes prvních `CandidateCount` kandidátů; smetí za `CandidateCount` se ignoruje.
Kopie bufferu přes lokální proměnnou kvůli CS9165 (InlineArray vlastnost nejde indexovat
přes referenci). Bez alokací. `BehaviorState` využije rovnost `DecisionTrace` ve svém
generovaném `Equals`. Počet veřejných typů zůstává 117 (nemění se typy, jen členy;
`ZASADY_API.md` se zkontroluje a případně doplní).

**Testy:** shoda, rozdíl v kandidátovi, rozdíl v počtu, ignorování smetí za
`CandidateCount`, `HashSet` (vložení a nalezení, rovnost hashe stejných obsahů),
0 B alokací při porovnání a hashování. Ruční obcházení v testech se odstraní a nahradí
přímým porovnáním.

### 2.3 Bod 3: PAR řádky M06 odpovídají kódu a kontrola je hlídá

**Problém (OVĚŘENO):** v S5 `M06_rozhodovani_cinnosti.md` chybí asi 45 řádků PAR pro
konfigurační parametry, které už kód má. Zastaralé řádky: `catch_distance_m` (kód má
`CatchRangeM` v `ActivitiesConfiguration`), `hunt_give_up_radius_m` (DEV.38),
`hunt_give_up_fatigue_stage` s prázdným `code=` a `half_distance_m` (kód
`DecisionConfiguration.HalfDistanceM`, výchozí 25). Všechny řádky navíc odkazují na
prototyp MiniMax místo na `Willage.Organism`.

**Řešení:**

- doplnit řádky PAR pro všechny konfigurační parametry `DecisionParameters`,
  `DecisionConfiguration` a `ActivitiesConfiguration` (mj. SearchLimitTicks 300,
  StalkMaxTicks 1 200, HuntApproachMaxTicks 3 600, StalkSneakDistanceM 50, LungeRangeM 10,
  CatchRangeM 2, PreyFleeSpeedThresholdMS 2,0, režimy Hunt, FleeTriggerDistanceM 25, váhy
  nákladů, TreatUnlistedAsThreat, účinky Eat a Drink, HuntMaxChaseTicks 1 800 jako PRACOVNÍ
  hodnota, HalfDistanceM, HuntPauseTicks 3 000 a další);
- opravit zastaralé řádky a přepsat `code=` na `cs/Willage.Organism`;
- nový záznam DEV v `KONCEPT_ORGANISMU.md` (X12) s popisem sjednocení S5 s kódem;
- `kontrola_shody.py`: kontrola PAR. Každý řádek `PAR.M06.*` má neprázdný `code=`
  ve tvaru `Soubor.cs:Člen`, který existuje v `cs/Willage.Organism`, a kde jde hodnotu
  zjistit (výchozí hodnota parametru konstruktoru, číselná konstanta), `default=` se s ní
  shoduje. Řádek se stavem `navrh` bez implementace smí mít `code=-`;
- `--self-test`: 1 nová mutace (celkem 11), například změněná výchozí hodnota PAR nebo
  neexistující `code=`, kterou kontrola musí odhalit.

## 3. Mimo rozsah

- Změna chování modulů, kalibrace pracovních hodnot, nové činnosti (řez 5 a 6).
- `[Obsolete(error)]` pro zákaz porovnávání (zamítnuto) a odložení PAR za řez 6.
- Kód a konstanty z prototypu MiniMax.

## 4. Kritéria hotovosti

1. Build bez nových varování (jediné povolené CS8509 v `AttributeBonusTable.cs`).
2. Všechny testy OK, 0 chyb; základ 1 499, nový počet se uvede v reportu.
3. Perf 1 000 entit s lovem pod 2,5 ms a 0 B alokací.
4. `python3 kontrola_shody.py` i `--self-test` končí 0, self-test má 11 mutací.
5. Alokační testy: sada 10x v Release a několik běhů pod souběžnou zátěží bez selhání
   alokačních testů; výsledky zapsané v reportu a v sekci 6 tohoto plánu.
6. Počet veřejných typů 117 (jinak aktualizovaný `ZASADY_API.md` se zdůvodněním).
7. Větev `m06-drobnosti-4B` pushnutá na origin, klon čistý.
8. Nezávislý skeptický audit a opravy na téže větvi, teprve potom žádost o souhlas
   s merge `--no-ff`.

## 5. Odchylky a otevřené body

Zapisují se průběžně v sekci 6 (stav po implementaci).

## 6. Stav po implementaci

### 6.1 Bod 1: měření alokací (hotovo, commit viz git log)

- ROZHODNUTO (Jan, 14. 12. 2026, přes řídicího agenta): původní 24 624 B ani 5 856 B se
  **nepodařilo zopakovat** a další pátrání se neprovádí. Oprava je **preventivní zpevnění
  měření**, ne ověřená oprava konkrétní příčiny; JIT hypotéza zůstává nepotvrzená.
- OVĚŘENO (spuštěno na starém kódu `71a8aa9`): 0 alokačních selhání ve 32 během s 8 paralelními
  procesy, 40 během s 20 paralelními procesy (jen časové limity) a 16 během na 2 jádrech
  (taskset, jen časové limity).
- OVĚŘENO (nový kód): 10 sériových běhů v Release a 16 běhů ve 2 kolech po 8 paralelních procesech:
  vždy `OK 1503, chyb 0`, žádné okno měření nenulové.
- Počet testů 1 499 na 1 503 (4 kontroly sebekontroly `AllocationProbe`).
- ODCHYLKA proti návrhu: u měření, kde je krok závislý na stavu (hon má strop 1 800 tiků,
  Rest dokončí kolem tiku 25 100, běžící útěk), jsou okna kratší (334 a 3 334 kroků), aby
  celkový počet kroků zůstal jako dřív. Jinak by se měřilo i legitimní jednorázové dokončení
  (264 B při přechodu Rest na WakeUp), které není ustálený stav.
- `<TieredPGO>false</TieredPGO>` se nepřidává: nic nenasvědčuje, že je potřeba.

### 6.2 Bod 2: obsahová rovnost (hotovo, commit viz git log)

- OVĚŘENO: `TraceCandidateBuffer` implementuje `IEquatable`, `==`, `!=`, `Equals` a
  `GetHashCode` přes všech 16 slotů; `DecisionTrace` má vlastní `Equals` a `GetHashCode`
  jen přes prvních `CandidateCount` kandidátů (počet oříznutý na 0 až 16). `BehaviorState`
  zůstává generovaný `record struct` a využívá rovnost `DecisionTrace`.
- ODCHYLKA proti zadání: samotný buffer nezná `CandidateCount`, proto porovnává všechny
  sloty včetně smetí; ignorování smetí platí na úrovni `DecisionTrace` a `BehaviorState`.
- Nový soubor testů `DecisionTraceEqualityTests.cs` (23 kontrol). Ruční obcházení v
  `ScenarioTests.cs` a `ActivitiesTests.Slice4B.cs` nahrazeno přímým `==`. Počet testů 1 503 na 1 526.
- `ZASADY_API.md`: doplněna věta o rovnosti; počet veřejných typů zůstává 117.

### 6.3 Bod 3: PAR (hotovo, commit viz git log)

- OVĚŘENO: S5 `M06_rozhodovani_cinnosti.md` má 41 řádků PAR (36 konfiguračních parametrů a
  5 řádků hodnot podle druhu `flee_safe_distance_*`); před změnou jich bylo 19 a většina
  odkazovala v `code=` na prototyp (`SpeciesDecision`, `SpeciesActivities`, `RozhodovaniModule`).
  Všech 35 konfiguračních členů `DecisionParameters`, `DecisionConfiguration` a
  `ActivitiesConfiguration` má řádek (rozdíl 35 proti 36: `flee_safe_distance_m` ukazuje na
  dva členy a dva řádky mají `code=-`).
- Opravené řádky: `catch_distance_m` nahrazen `catch_range_m` (2 m, OPEN.12);
  `hunt_give_up_radius_m` odstraněn (DEV.38, kód poloměr nemá); `hunt_give_up_fatigue_stage`
  má `code=`; `half_distance_m` má výchozí 25 (dřív "dle druhu"); `hunt_max_chase_s` je
  PRACOVNÍ (rozsah 120 až 300 s rozhodnutý, hodnota 180 s = 1 800 tiků pracovní, pole
  `codeval=1800`). Dva řádky bez implementace (`default_instinct_weight`, `treat_duration_s`)
  mají status=navrh a `code=-`.
- Nový záznam DEV.139 v X12 `KONCEPT_ORGANISMU.md` (rozsahy DEV.01 až DEV.139 aktualizované).
- `kontrola_shody.py`: kontrola PAR (tvar a existence `code=`, shoda `default=` / `codeval=` s kódem,
  pokrytí všech konfiguračních členů, `code=-` jen u status=navrh) a 1 nová mutace
  (změněný default `stalk_max_ticks`); self-test má 11 mutací. Ručně ověřeno i odstranění řádku,
  neexistující identifikátor, prázdné `code=`, špatný enum, špatný bool a špatné `codeval=`.
- ODCHYLKA proti zadání: složky ceny jednotlivých činností (`ActivityCatalog`) nemají řádky PAR;
  jsou to data katalogu X5 (`cost_time`, `cost_fatigue`, `cost_material`), v S5 je to uvedeno.
  Zadání odhadovalo asi 45 řádků, skutečný počet je 41.

## 7. Souhrn ověření (poslední běh)

Počet testů 1 526, chyb 0; perf 1 000 entit s lovem 0,60 až 0,63 ms, 0 B alokací;
`kontrola_shody.py` a `--self-test` končí 0 (11 mutací); jediné varování buildu CS8509.
