# Plán řezu 5 M06: krmení (WF.Feed), mrtvola a konec dočasné pauzy po úlovku

Stav: **návrh k schválení Janem**, 14. 12. 2026. Plán leží na větvi
`m06-rez-5` (z `main` `c2feb9d`) jako první commit podle
workflow řezů (plán, pak kód, pak skeptický audit a opravy na téže větvi,
merge `--no-ff` jen se souhlasem Jana). Kód se nepíše, dokud Jan
nerozhodne návrhy R5-01 až R5-14 a kontrolorem doplněný R5-15 (sekce 15), případně nepotvrdí doporučení. Nezávislá kontrola plánu je v sekci 16 (nálezy K-01 až K-14).

Značení původu tvrzení (stejné jako v plánech řezů 3 a 4):

- **ROZHODNUTO**: rozhodnutí Jana se zdrojem, plán ho znovu neotevírá.
- **OVĚŘENO**: přečteno v repu nebo spuštěno na `main` `c2feb9d` 14. 12. 2026.
- **PRACOVNÍ**: pracovní hodnota ke kalibraci, není rozhodnutí.
- **NÁVRH**: návrh k rozhodnutí Jana, číslovaný R5-01 až R5-14 (sekce 15),
  s variantami, doporučením a zdůvodněním.
- **ODHAD**: číslo spočtené nebo odhadnuté při psaní plánu, ne změřené.
- **ODCHYLKA**: vědomý rozdíl proti specifikaci, zapisuje se jako DEV záznam
  v X12 `KONCEPT_ORGANISMU.md` v rámci řezu, ne tiše.

## 1. Kontext a zdroje pravdy

### 1.1 Kde řez 5 stojí v dráze řezů

OVĚŘENO: řezy 1, 2A, 2B, 3A, 3B, 4 (4A a 4B) a mini řez `m06-drobnosti-4B`
jsou v `main`. Dráha z plánu řezu 3 (sekce 7) a řezu 4 (sekce 1.1):
**řez 4 lov, řez 5 krmení a mrtvola, řez 6 přerušení bojem**. Řez 4 končí
úlovkem (`ActivityOutcome.Caught`, `CompletionReason.Caught`), hlad se
úlovkem nemění a DOČASNÁ pauza lovu po úlovku nahrazuje sytost (DEV.128).
Řez 5 dodá to, co úlovek má následovat: mrtvolu jako zdroj, krmení z ní,
pokles hladu krmením, převzetí mrtvoly jiným vlkem a konec dočasné pauzy.

Předávací seznam řezu 4 pro řez 5 (plán řezu 4, sekce 4.6 a 7, O4-04, O4-05):

1. ukončení Hunt s `Caught`, id kořisti v cíli záměru a v logu, poloha lovce v místě úlovku;
2. mrtvola, její hmotnost a čerstvost (M14), odstranění kořisti ze světa:
   dnes je to **předpoklad hranice** ve scénáři SCN.08 (stub světa kořist po
   úlovku odebere, `ActivitiesTests.Slice4B.cs` ř. 318 až 323);
3. kandidát Feed a provádění WF.Feed;
4. doba trvání mrtvoly OPEN.19 a převzetí jiným vlkem;
5. **povinně** odstranění dočasné pauzy po úlovku (DEV.128) se všemi pěti
   body z plánu řezu 4, sekce 4.6 (kód, M06 S5 a S6, DEV, test).

### 1.2 Zdroje pravdy

V pořadí závaznosti:

1. Rozhodnutí Jana (sekce 3.1) a pravidla `AGENTS.md`.
2. Specifikace: `KONCEPT_ORGANISMU.md` (X5 ACT.Feed, X6 INT.37, INT.44 až 46,
   X8 WF.Feed a TR.Hunt.52, X9 SCN.WD.11, X11 OPEN.19 a OPEN.38, X12 DEV.26,
   DEV.78, DEV.101, DEV.110, DEV.128), `M06_rozhodovani_cinnosti.md` (S5, S6
   WF.Feed, ACTREF.Feed, RULE.M06.FeedingAfterCatch), `M14_korist.md`
   (S2 klíče, S4 operace a události, S6 pravidla), `M03_potreby_vyziva.md`
   (M03.OP.Eat, RULE.M03.EatConversion, PAR.M03.daily_energy_need).
3. `ZASADY_API.md` (povrch 117 typů, sekce 4 služby světa).
4. Plány řezů 3 a 4 včetně stavů po auditech a `PLAN_M06_DROBNOSTI_4B.md`.
5. Kód na `main` `c2feb9d` (sekce 2). Kód prototypu MiniMax se neprochází,
   přebírají se jen principy z docs; každé `code=` míří do `cs/Willage.Organism`
   (rozhodnutí Jana 14. 12. 2026, t213u).

### 1.3 Zásada obecného modelu

ROZHODNUTO (Jan opakovaně, naposledy 12. 12. 2026): organismus je obecný
model, konkrétní tvor je konfigurace. Krmení je činnost ACT.Feed s WF.Feed,
mrtvola je zdroj světa s daty (hmota, energie), ne typ „jelen“. Vlk a jelen
jsou jen referenční testovací data v `ReferenceCreatures`.

## 2. Ověřený stav repa (main `c2feb9d`)

### 2.1 Baseline ověřená spuštěním (14. 12. 2026)

| Kontrola | Výsledek |
|---|---|
| `dotnet run -c Release --project cs/Willage.Organism.Tests` | **OK 1531, chyb 0** |
| tik 1 000 entit s rozhodnutím a krokem lovu | 0,624 ms (sink vypnutý), 0,616 ms (zapnutý); limit 2,5 ms |
| tik 1 000 entit s krokem Restu | 0,423 ms a 0,463 ms |
| alokace ustáleného tiku | 0 B (testy prošly) |
| `python3 docs/Resources/Organismus/diagramy/kontrola_shody.py` | exit 0: 18 přechodů grafu rozhodování, graf jelen 17 a vlk 33 přechodů, tabulka přechodů 50 řádků proti X8, 41 řádků PAR proti kódu |
| `kontrola_shody.py --self-test` | exit 0, odhaleno všech 14 záměrných neshod |
| `dotnet build cs/Willage.Organism -c Release --no-incremental` | jediné varování CS8509 (`Attributes/AttributeBonusTable.cs`) |
| počet veřejných typů (příkaz ze `ZASADY_API.md` 1.10) | 118 řádků, z toho `DecisionModule` dvakrát (partial), tedy **117 typů** |

### 2.2 Co pro krmení už existuje (OVĚŘENO čtením kódu)

- `ActivityCatalog`: definice Feed (potřeba Hunger, spouštěč Need,
  WF.Feed, `TargetKind.Point`, **bez** `ResourceKind`, cena 0,3/0,1/0,3);
  `StartStepFor("WF.Feed")` vrací `ST.Feed.Start`; `ActivityIds.Feed = "ACT.Feed"`.
- `DecisionModule.Assembly.cs` ř. 50 až 55: Feed se **výslovně přeskakuje**
  („Feed patří řezu 5“). Komentář `DecisionConfiguration.Default` říká totéž.
- `DecisionConfiguration.Default` = Hunt, Eat, Drink, Rest, Idle (bez Feed);
  `ReferenceCreatures.WolfDecision` = Hunt, Drink, Rest, Idle (bez Eat i Feed,
  komentář ř. 142 „Feed patří řezu 5“). `DecisionAssemblyTests.cs:156` testuje,
  že `Default` Feed neobsahuje.
- `ActivitiesModule.CompleteHuntCaught` (ř. 882 až 896): `TODO(řez 5)` a
  `Decision.SetHuntPauseUntil(tick + HuntPauseTicks)` i po úlovku, pak
  `NotifyEvent(WorkflowCompleted, Caught)`, které hned přepočítá záměr
  (`DecisionModule.cs` ř. 768 až 774).
- Test pojmenovaný k selhání: `ActivitiesTests.Slice4A.cs` ř. 821 až 849
  `HuntCatchTemporaryPause` (aserce „DOCASNE do rezu 5: po ulovku plati pauza
  lovu v trace jako HuntPaused“); dále SCN.08 v `ActivitiesTests.Slice4B.cs`
  ř. 389 až 400 (po úlovku Hunt `HuntPaused`).
- Dokumentace DEV.128: poznámka u `PAR.M06.hunt_pause_s` v M06 S5 (ř. 123),
  DEV.128 v X12, plán řezu 4 sekce 4.6 a 10 bod 8.
- Provádění Eat (`StepEatDrink`): přesun režimem `TravelMode`, dorazení
  v `ArrivalToleranceM`, převalidování zdroje podle `ResourceId` nejbližšího zdroje
  druhu, účinek `SatisfyNeed` v bodech za herní hodinu, konec při potřebě ≤ 0 nebo
  uplynutí `PlannedTicks`, ztráta zdroje přes `NotifyEvent(TargetLost)`; únava
  krmení `ActivityKind.Walk` s `FeedingActivityLevel` 0,3. Spotřeba zdroje ve světě
  **neexistuje** (odklad z plánu řezu 3, sekce 7).
- M03: `IVyziva.Eat(tick, energyKJPer100g, massKg, waterFraction)` převádí hmotu
  na body hladu podle RULE.M03.EatConversion (`VyzivaModule`); modul `vyziva`
  závisí jen na `potreby` (povinně) a `anatomie` (volitelně).
  `GetUrgency(Hunger)` = hlad / 100, spouštěč Need platí při naléhavosti > 0.
- Svět: `IWorldQuery` je jen pro čtení (`TryGetEntity`, `TryGetNearestResource`),
  `ResourceKind` = Food, Water; `WorldResourceInfo(ResourceId, X, Z, Available)`.
  Jedinou implementací je testovací `WorldQueryStub` (`RemoveEntity`, `AddResource`, `RemoveResource`).
- `ActivitiesModule`: závislosti povinně `rozhodovani`, volitelně `pohyb`,
  `potreby`, `vnimani`; konstruktor `(IDecision, IWorldQuery?, ActivitiesConfiguration?)`;
  `OwnedValues` = 5 klíčů (`action_outcome`, `action_arrived`, `action_elapsed_ticks`, `chase_started_tick`, `stalk_started_tick`).
- Kapacita kandidátů: `MaxRegularCandidates` = `DecisionTrace.MaxCandidates - 1` (15 běžných
  plus rezerva Idle). `AddRegular` při plné kapacitě zahodí kandidáta, jehož blok
  začíná až za koncem (ř. 519 až 547): činnost dál v pořadí konfigurace se při
  plném bufferu **nedostane do výběru**.

### 2.3 Co pro krmení chybí (jádro řezu 5)

- Mrtvola neexistuje v kódu ani ve světě; modul M14 `korist` nemá kód
  (M14.S1 to říká výslovně), M12 `zdravi` a smrt také ne.
- Svět nemá zápisový kontrakt: nikdo neumí odebrat hmotu zdroje ani ohlásit
  usmrcení kořisti.
- Kandidát Feed se nesestavuje a WF.Feed se neprovádí (padl by do `Fail`).
- Tabulka `WorkflowTransitions` nemá řádky TR.Feed.01 až 03; graf vlka je nemá.
- `CompletionReason` nemá důvody konce krmení.

### 2.4 Ověřené rozpory a mezery specifikace (k zápisu, ne k tiché opravě)

1. **Vlastník mrtvoly.** M14.S1 a S2: stav mrtvoly (`carcass_state`, `remaining_mass`,
   ...) vlastní modul `korist` každého organismu a vzniká na `M12.EV.Death`
   (INT.37, RULE.M14.CarcassCreatedOnDeath). V kódu není M12 ani M14 a krmící
   tvor je jiný organismus než mrtvý. Řešení je R5-02 a R5-03.
2. **Svět jen odpovídá na dotazy** (`ZASADY_API.md` sekce 4) proti krmení, které musí
   hmotu mrtvoly ubírat (RULE.M14.MassConservation, převzetí jiným vlkem). R5-02.
3. **Přehled chování X8:** TR.Prehled.21 vede Hunt → **Eat** (v1=později, „vlk jí
   až po lovu“), ST.Prehled.Feed neexistuje, zatímco X5 a X8 mají ACT.Feed
   a WF.Feed jako v1. Řez 5 jde podle ACT.Feed a WF.Feed; rozpor se zapíše
   jako ODCHYLKA (sekce 11) s návrhem opravy přehledu, přehled se tiše nemění.
4. **M14.S7** jmenuje krmení jako „Eat (krmení)“; X5 má samostatné ACT.Feed. Totéž,
   zapsat jako poznámku v DEV.
5. **Zásobník trávení.** R-2026-12-05-10 (Jan, t1287u): „zásobník trávení až
   s mrtvolou / kořistí (do té doby jídlo snižuje hlad okamžitě)“; stav
   „platí (první verze bez zásobníku trávení potvrzena i v R-2026-12-06-08)“;
   M03 spec: „bez zásobníku trávení“, `PAR.M03.stomach_capacity` „zásobník je
   odložen“. Řez 5 přináší mrtvolu, proto je to otevřená otázka R5-09.
   Přesné citace (kontrola plánu): `ROZHODNUTI.md` ř. 190 „Zásobník trávení až s mrtvolou / kořistí (do té doby jídlo snižuje hlad okamžitě).“; ř. 195 „platí (první verze bez zásobníku trávení potvrzena i v R-2026-12-06-08)“; ř. 421 (R-2026-12-06-08) „bez zásobníku trávení“; `M03_potreby_vyziva.md` ř. 5 „příjem snižuje hlad a žízeň hned, bez zásobníku trávení“; ř. 94 `PAR.M03.stomach_capacity` „zasobnik traveni je odlozen“; `ZADANI_KOD_M03.md` ř. 226 „zásobník trávení se nezavádí“. Rozpor je skutečný: R-2026-12-05-10 váže zásobník na příchod mrtvoly, pozdější potvrzení řeší jen první verzi M03.
6. **INT.37 „M06 zruší záměr na mrtvou entitu“.** Jiný lovec téže kořisti dnes
   pozná zmizení kořisti ze světa jako ztrátu vnímání (R4-09) a vzdá se
   s pauzou 3 000 tiků. Řez 5 to nemění (O5-03).

## 3. Rozhodnutí vlastníka

### 3.1 Rozhodnuté Janem: plán respektuje, znovu neotevírá

1. **Po úlovku následuje krmení, hlad klesá krmením, ne úlovkem; krmení je
   přerušitelné; mrtvola přetrvává jako zdroj a může ji převzít jiný vlk**
   (RULE.M06.FeedingAfterCatch, RULE.M14.FeedingFollowsCatch a
   RULE.M14.CarcassPersists se status=rozhodnuto; DEV.26, DEV.78, DEV.101,
   DEV.110; plán řezu 4 sekce 3.1 bod 8).
2. **Dočasná pauza po úlovku se v řezu 5 odstraňuje** (Jan 13. 12. 2026, plán
   řezu 4 sekce 3.1 bod 15 a 4.6; DEV.128 „podmínka odstranění je zavedení
   krmení WF.Feed v řezu 5“). Pauza po **vzdání** honu (3 000 tiků) zůstává beze
   změny. Zda pauzu nahradit něčím jiným, je R5-11.
3. **Pauza po vzdání 3 000 tiků**, strop stíhání 1 800 tiků jako pracovní
   hodnota (Jan 14. 12. 2026, t213u), ostatní parametry lovu beze změny.
4. **Jednotka účinku jídla a pití: body za herní hodinu** (Jan 12. 12. 2026,
   plán řezu 3); relevantní pro R5-04 variantu B.
5. **Příjem potravy snižuje hlad okamžitě, bez zásobníku trávení** v první
   verzi (R-2026-12-05-10, R-2026-12-06-08); s výhradou bodu 2.4.5 (R5-09).
6. **Dieta a podmínka dravce se nekontrolují** (odklad z řezu 2, Jan
   12. 12. 2026); přípustnost ACT.Feed „dieta dovoluje kořist“ tedy zůstává
   odložená, Feed smí mít každý, komu ho dá konfigurace.
7. **Lov v1 je sight-only osamělý vlk, více nezávislých osamělých vlků je
   dovoleno** (OPEN.01 A, 11. 12. 2026). Sociální sdílení kořisti je po v1.
8. **L1 útěk ruší odložený záměr** (OPEN.14 B, 12. 12. 2026), L2 záměr odkládá.
9. Pravidla řezů: anglické identifikátory, česká XML dokumentace, české jen
   datové id a klíče PAR; žádné mrtvé klíče `OwnedValues`; 0 B alokací
   v ustáleném tiku včetně logu; tik 1 000 entit pod 2,5 ms; determinismus
   hashem logu; Mermaid graf generovaný a shodný s kódem; každý konfigurační
   parametr má řádek PAR s `code=` do `cs/Willage.Organism` (mini řez 4B,
   DEV.139); fingerprinty a goldeny jen se souhlasem Jana; workflow řezu
   (Jan 12. 12. 2026): plán, kód, nezávislý audit, merge `--no-ff` se souhlasem.

### 3.2 Co rozhodnuto není

OPEN.19 (doba trvání mrtvoly) a OPEN.38 (kažení) mají `jan_decision=none`;
X11 doporučuje variantu A (pevná doba), hodnota je otevřená. Vlastník
mrtvoly, zápis do světa, přepočet krmení na hlad, převzetí, konec krmení,
zásobník trávení a další body jsou v sekci 15 jako R5-01 až R5-14. Dokud Jan
nerozhodne, kód se nezačíná.

## 4. Cíl a rozsah

### 4.1 Cíl řezu

Lovec, který chytí kořist, ohlásí usmrcení světu, svět místo živé kořisti
vytvoří mrtvolu s hmotou a energií, rozhodování v témže přepočtu zvolí Feed,
lovec se krmí, hlad klesá podle snědené hmoty, hmota mrtvoly klesá o totéž,
krmení končí nasycením, vyčerpáním mrtvoly nebo přerušením a mrtvolu může
převzít jiný hladový tvor s Feed. Dočasná pauza po úlovku zmizí. Vše
čitelné z logu (TR.Feed.*, důvod konce) a deterministické.

### 4.2 V rozsahu

- Zápisový kontrakt světa pro usmrcení a krmení (R5-02, R5-03), rozšíření
  `ResourceKind` a `WorldResourceInfo`, stub světa.
- Vznik mrtvoly v kroku `ST.Hunt.ulovek` přes kontrakt (nahrazuje předpoklad
  hranice ve SCN.08).
- Kandidát Feed v sestavování (zrušení výjimky ř. 50 až 55), definice Feed
  s `ResourceKind.Carcass`.
- Provádění WF.Feed (sekce 5) a účinek na hlad (R5-04).
- Odstranění dočasné pauzy po úlovku se všemi náležitostmi DEV.128.
- Validace složení pro Feed a pro Hunt (R5-12).
- Řádky TR.Feed.01 až 03 v `WorkflowTransitions`, graf, `kontrola_shody.py`, PAR.
- Testy, scénáře SCN.10 a SCN.11, alokace a výkon, DEV záznamy, `ZASADY_API.md`.

### 4.3 Mimo rozsah

Sekce 8. Stručně: boj a přerušení bojem (řez 6), modul M14 `korist` a M12
smrt jako moduly organismu (podle R5-02), kažení a čerstvost (OPEN.38),
zásobník trávení (podle R5-09), dieta, sociální sdílení a spory o mrtvolu,
vnímání mrtvoly smysly, produkční svět.

## 5. Kontrakty a nová API (návrh signatur podle doporučení R5)

Signatury platí pro doporučené varianty; při jiném rozhodnutí Jana se
sekce upraví před začátkem kódu.

### 5.1 Zápisová služba světa (R5-02 A, R5-03 A)

NÁVRH: nové veřejné rozhraní v `Decision/WorldQuery.cs` vedle `IWorldQuery`,
**není modul** (nedědí `IOrganismModule`), předává se **konstruktorem**
`ActivitiesModule` (ZASADY_API 4: služba držená po celý život modulu):

```csharp
/// <summary>Zápisová služba světa pro usmrcení kořisti a krmení z mrtvoly (řez 5). Není modul.</summary>
public interface IWorldCarcassAccess
{
    /// <summary>
    /// Lovec ohlásí usmrcení kořisti v kroku ST.Hunt.ulovek. Svět kořist jako živou
    /// entitu odebere a na jejím místě vytvoří mrtvolu (zdroj ResourceKind.Carcass).
    /// Vrací false, když entita už není živá kořist (jiný lovec byl rychlejší);
    /// pak se mrtvola nevytváří a carcass je default.
    /// </summary>
    bool TryReportKill(long tick, string preyEntityId, out WorldResourceInfo carcass);

    /// <summary>
    /// Odebere z mrtvoly nejvýše requestedKg hmoty a vrátí skutečně odebranou hmotu,
    /// 0 až requestedKg; 0, když mrtvola neexistuje, je vyčerpaná nebo nedostupná.
    /// Atomické vůči ostatním volajícím; pořadí volání je pořadí kroků simulace.
    /// </summary>
    double ConsumeCarcass(long tick, string carcassId, double requestedKg);
}
```

Rozšíření stávajících typů (bez nových typů):

- `ResourceKind` + `Carcass` **na konec výčtu** (Food = 0, Water = 1 beze změny).
- `WorldResourceInfo` + dvě **nepoziční** vlastnosti `{ get; init; }` po vzoru
  `WorldEntityInfo.SpeedMS`: `RemainingMassKg` a `EnergyKJPer100g`, výchozí 0,
  validace v `init` (konečné, ≥ 0, jinak `ArgumentOutOfRangeException`; platí i pro
  `with`). Poziční konstruktor a čtyřprvkový `Deconstruct` zůstávají, Food
  a Water je nevyužívají. Pozor: přidané vlastnosti vstupují do rovnosti
  `record struct`; stávající porovnání mají obě hodnoty 0, takže se nemění.
- `ActivitiesModule` konstruktor + dva volitelné parametry **na konec**:
  `IWorldCarcassAccess? carcassAccess = null`, `IVyziva? nutrition = null`;
  stávající volání zůstanou platná. `OptionalDependencies` činností + `vyziva`.
  Graf modulů: `cinnosti → vyziva → potreby`, `vyziva` na `cinnosti` ani
  `rozhodovani` nezávisí, **cyklus nevzniká** (ověřit v 5A testem `ModuleGraph`).
- Proč ne rozšířit `IWorldQuery`: změnilo by kontrakt „svět jen odpovídá“ pro
  všechny čtenáře (rozhodování, vnímání) a donutilo každou implementaci
  dotazu implementovat zápis. Proč ne zápis přes `ActivityStepResult`: hlad by
  klesl dřív, než svět potvrdí hmotu, a dva krmící by mohli sníst víc, než
  mrtvola má (porušení RULE.M14.MassConservation). Detail R5-02.

### 5.2 Rozhodování: kandidát Feed

- `ActivityCatalog` Feed: `TargetKind.Point` + `ResourceKind.Carcass` (dnes bez
  zdroje). Cena 0,3/0,1/0,3 se nemění.
- `DecisionModule.Assembly.cs`: zrušit přeskočení Feed; Feed se sestaví stávající
  cestou zdroje (nejbližší `Carcass` od vlastní polohy, jen při splněném
  spouštěči, `Available`; jinak `MissingMeans`). Druhově specifické větvení `RemainingMassKg > 0` se do sestavování nepíše (obecný model): kontrakt světa říká, že vyčerpaná mrtvola má `Available = false` (kontrola plánu, K-08).
  Žádný nový důvod vyřazení. Feed **nepodléhá** `HuntPaused` ani `Fatigued`
  (ty platí jen pro Hunt).
- **Kapacita (nález z kódu, sekce 2.2):** při 15 a více vnímaných kořistech
  zaplní kandidáti Hunt celou kapacitu a Feed, je-li v konfiguraci za Hunt, se
  zahodí (zapíše se jen do počtu `droppedCandidates` v trace, kandidátem v trace není). Kontrakt řezu: v referenčních konfiguracích je **Feed před
  Hunt**; `DecisionConfiguration` pořadí nevynucuje, ale test se 16 vnímanými
  kořistmi a mrtvolou ověří, že Feed v trace je a zvítězí. Zvážit (bez
  rozhodnutí Jana jde o vnitřek) validaci „Feed před Hunt“ v konstruktoru
  konfigurace; doporučení: jen test a XML dokumentace, validace by měnila
  chování cizích konfigurací.
- **Skóre Feed proti Hunt (ODHAD):** skóre = s · h / (h + d) − cena / 3.
  Feed u mrtvoly (d ≈ 0 až 2 m): s − 0,233. Hunt na jinou kořist (d ≥ 0):
  nejvýše s − 0,333. Při stejné naléhavosti hladu Feed u mrtvoly vždy vede;
  test to ověří s druhou vnímanou kořistí na 60 m (náhrada stávající aserce SCN.08).
- Držení: Feed **není** držený záměr (R5-10 A), běží stávající závazek
  a hystereze L3.

### 5.3 Výsledky a důvody

- `CompletionReason` + `Sated` a `CarcassDepleted` **na konec výčtu**
  (formát záznamu logu se nemění, jen hodnoty). Krok Eat dál končí bez důvodu
  (`None`), aby se nezměnily hashe řezu 3.
- `ActivityOutcome`: beze změny (Completed, Failed, Interrupted).
- `NotifyEvent`: `WorkflowCompleted` s důvodem `Sated` nebo `CarcassDepleted`
  zapíše `IntentCompleted` jako dnes `Caught`; povolení důvodů pro `WorkflowFailed`
  se nemění.

### 5.4 Klíče stavu a Export/Import

**Žádný nový klíč.** Krmení používá `action_arrived`, `action_elapsed_ticks`,
`action_outcome`; id mrtvoly je v `IntentTarget.ResourceId` (export
rozhodování), hmota a energie se čtou ze světa každý krok. `ActivitiesState` se
nemění. Stav mrtvoly je stav světa; jeho uložení a obnovení je odpovědnost
světa (ve stubu není potřeba). Test: `ExportState`/`ImportState` uprostřed krmení
pokračuje ve stejném kroku a se stejnou spotřebou.

### 5.5 Povrch API (dopad na 117 veřejných typů)

| Změna | Typy |
|---|---|
| nové rozhraní `IWorldCarcassAccess` | **+1 → 118** |
| `ResourceKind.Carcass`, `CompletionReason.Sated`, `CompletionReason.CarcassDepleted` | 0 (hodnoty výčtů) |
| `WorldResourceInfo.RemainingMassKg`, `.EnergyKJPer100g` | 0 (členy) |
| `ActivitiesConfiguration` + `FeedIntakeKgPerGameHour` | 0 (člen) |
| `ActivitiesModule` konstruktor + 2 volitelné parametry | 0 (člen) |
| `IActivities`, `IDecision`, `IPotreby`, `IVyziva` | beze změny |

`ZASADY_API.md`: sekce 1 (počet 118, skupina 1.4 Služby světa), 1.9 výčty,
sekce 4 (svět nově má úzkou zápisovou službu, vyjmenovat, co se vědomě
nedefinuje: obecná spotřeba Food/Water, rezervace zdroje, vlastnictví
mrtvoly, kažení). Report větve vyjmenuje každou změnu povrchu.

## 6. WF.Feed: stavy, přechody a sémantika

### 6.1 Tabulka přechodů (X8, beze změny id)

| Krok | Typ | Sémantika v řezu 5 | Přechod |
|---|---|---|---|
| ST.Feed.Start | start | vstup záměru; řetězí hned | TR.Feed.01 → GoToCarcass |
| ST.Feed.GoToCarcass | step | přesun `TravelMode` k mrtvole; dorazení v `ArrivalToleranceM`; při přesunu kontrola, že nějaká mrtvola existuje, při dorazení převalidování podle `ResourceId` (vzor Eat) | TR.Feed.02 → Feeding |
| ST.Feed.Feeding | step | každý tik s `delta > 0`: požadavek `FeedIntakeKgPerGameHour · delta / 600`, `ConsumeCarcass`, skutečná hmota do `IVyziva.Eat` s `EnergyKJPer100g` mrtvoly (energie z téhož dotazu `TryGetNearestResource`, který v tomto kroku prošel `SourceValid`, ne z druhého dotazu; K-13); únava `ActivityKind.Walk` s `FeedingActivityLevel` | TR.Feed.03 → Done |
| ST.Feed.Done | end | `NotifyEvent(WorkflowCompleted)` s důvodem `Sated` nebo `CarcassDepleted` | návrat do M06 |

Konec v kroku Feeding, **v tomto pořadí** (první splněná podmínka):

1. hlad ≤ 0 po účinku tohoto tiku → TR.Feed.03, `Sated` (R5-08 A);
2. `ConsumeCarcass` vrátil méně, než se žádalo, a mrtvola už není (`RemainingMassKg`
   0 nebo zdroj zmizel) → TR.Feed.03, `CarcassDepleted`; snědená část se
   započte (hmota i hlad);
3. jinak krmení pokračuje.

Mrtvola zmizí **před dorazením** (doba trvání, jiný tvor ji dojedl) → ztráta
cíle `NotifyEvent(TargetLost)` jako u Eat (výstup TR.Prehled.20), bez TR.Feed.03.
Přerušení L1, L2 nebo jiným záměrem L3 jde stávající cestou rozhodování,
mrtvola zůstává (RULE.M14.CarcassPersists). Kolaps: jako Eat, bez pokroku
a bez spotřeby. `PlannedTicks` Feed = 0 (bez plánované délky).

Tiché smyčky nevznikají: Feeding je krokový stav, který se opakuje bez
přechodu; za jedno krmení se zapíší nejvýše 3 přechody a 1 událost konce.

### 6.2 Změna kroku ST.Hunt.ulovek (WF.Hunt)

Nové pořadí v `CompleteHuntCaught`: zastavit pohyb lovu; outcome `Caught`;
`carcassAccess.TryReportKill(tick, preyId, out _)` (výsledek false se jen loguje
nepřímo tím, že mrtvola nevznikne; úlovek platí); **bez**
`SetHuntPauseUntil`; komentář `TODO(řez 5)` smazat; `NotifyEvent(WorkflowCompleted, Caught)`.
Ohlášení musí proběhnout **před** `NotifyEvent`, protože ten hned přepočítá záměr
a mrtvola musí v tom přepočtu existovat (R5-03). Hlad se úlovkem dál nemění.
TR.Hunt.52 (uloveni → ulovek) a id kroků se nemění.

### 6.3 Vrstvy a hraniční stavy

- **L1 nad krmením:** útěk přeruší Feed, odložený záměr se ruší (OPEN.14 B);
  po útěku nové rozhodnutí, mrtvola dál existuje, Feed může znovu vyhrát.
- **L2 nad krmením:** vynucený Rest přeruší Feed a odloží ho (INT.11); po Restu
  se vrátí jako kandidát s původem Deferred, mrtvola se převaliduje.
- **L3:** Feed není držený; žízeň nebo jiná činnost ho může vystřídat přes
  závazek a hysterezi (krmení je přerušitelné, rozhodnuto).
- **Nehladový tvor** (hlad 0): Feed nemá splněný spouštěč, mrtvola zůstává
  (SCN.WD.11 „když vlk není hladový, krmení se nekoná“).
- **Dva krmící** (R5-07 A): oba mají Feed na tutéž mrtvolu, svět dělí hmotu
  v pořadí volání, součet snědeného ≤ výchozí hmota.
- **Dva lovci, jedna kořist ve stejném tiku:** první `TryReportKill` vytvoří mrtvolu. Druhý lovec úlovek nedostane: `StepHunt` čte `TryGetEntity` a úlovek hned ohlašuje bez mezikroku, takže druhý už kořist ve světě nevidí, vyhodnotí ji jako ztrátu a vzdá se podle R4-09 (OVĚŘENO čtením `ActivitiesModule.StepHunt` ř. 704 až 745; kontrola plánu, K-05). `false` z `TryReportKill` je jen obrana kontraktu a testuje se přímo na stubu; mrtvolu druhý vlk vidí jako zdroj Feed (pauza po vzdání krmení neblokuje).
- **Jiný lovec téže kořisti** ji ztratí ze světa a vzdá se podle R4-09
  s pauzou 3 000 tiků; krmení pauza neblokuje (O5-03).
- **Hunt bez krmení v konfiguraci:** bez pauzy by lovec zabíjel opakovaně, hlad
  by neklesal. Proto validace složení (R5-12 A).
- **Ohlášení usmrcení bez služby světa:** validace R5-12 to vylučuje při
  konstrukci; za běhu se neřeší.
- **Mrtvola s `EnergyKJPer100g` 0:** hmota ubývá, hlad ne; dovoleno (data světa),
  krmení skončí vyčerpáním. Test.

### 6.4 Determinismus, alokace a výkon

- Žádné `System.Random`, žádné LINQ ani řetězcové operace v kroku krmení;
  id mrtvoly je řetězec ze světa uložený v cíli záměru, porovnává se ordinálně.
- Ustálený krok Feeding (velká mrtvola, hlad vysoký): **0 B** se sinkem i bez
  něj přes sdílené `AllocationProbe.Measure` (mini řez 4B), test ověří, že měřený
  krok je opravdu `ST.Feed.Feeding` téhož záměru a hmota opravdu ubývá.
- Výkon: tik 1 000 krmících entit (rozhodnutí v kadenci a krok) pod 2,5 ms;
  stávající výkonové testy lovu a Restu beze změny limitu.
- Stub světa: `ConsumeCarcass` a `TryGetNearestResource` bez alokací (indexovaný
  průchod, úprava položky na místě).

## 7. Konfigurace a PAR

### 7.1 Nové a změněné parametry

`ActivitiesConfiguration` + 1 parametr (na konec konstruktoru, s výchozí hodnotou):

| Parametr | Typ | Výchozí | Validace | Původ |
|---|---|---|---|---|
| `FeedIntakeKgPerGameHour` | double | 0 | konečné ≥ 0; > 0, když se Feed provádí (vzor Eat/Drink) | PRACOVNÍ, R5-05; výchozí 0 = neprovádí se |

Řádky S5 M06 (kontrola_shody je vyžaduje, jinak skript selže):

- nový: `PAR.M06.feed_intake_kg_per_game_hour | unit=kg za herni hodinu | default=0 | range=0 az neomezene, nad 0 kdyz se Feed provadi | status=pracovni | src=plan rezu 5 R5-05; referencni vlk 5 kg za herni hodinu je pracovni | code=ActivitiesConfiguration.cs:FeedIntakeKgPerGameHour`
- upravit poznámku k `PAR.M06.hunt_pause_s` (ř. 123): pauza po úlovku **odstraněna
  v řezu 5** (DEV.128 vyřešeno), pauza platí jen po vzdání honu.
- `PAR.M06.feeding_activity_level`: src doplnit „platí i pro krmení z mrtvoly“.

PAR M14 (`M14_korist.md` S5, skript je nekontroluje): `carcass_lifetime_s` podle
R5-06 (status navrh nebo pracovni, `code=-`, protože žije ve světě, ne
v `cs/Willage.Organism`); `freshness_start`, `spoilage_rate` beze změny (OPEN.38
odloženo). Testovací data mrtvoly (hmota, energie) nejsou PAR, jsou to
data stubu světa.

### 7.2 Pracovní hodnoty (ODHAD, ne rozhodnutí)

- `FeedIntakeKgPerGameHour` referenčního vlka **5 kg za herní hodinu**.
- Energie masa mrtvoly ve stubu **502 kJ na 100 g** (zdroj: `M03_potreby_vyziva/ZADANI_KOD_M03.md` ř. 287, „1 kg zvěřiny 502 kJ / 100 g = 5 020 kJ“; původní návrh 550 byl odhad bez zdroje, opraveno v kontrole plánu, sekce 16).
- Jedlá hmota mrtvoly referenčního jelena ve stubu **60 kg** (laň 63 až 240 kg v `ReferenceCreatures.DeerAnatomy`). Podíl jedlé hmoty je **vymyšlený**: `PAR.M14.yield_mass_fraction` má ve specifikaci `default=neurceno`, takže 60 kg je jen pracovní testovací hodnota (kontrola plánu).
- Přepočet (OVĚŘENO z kódu při kontrole plánu): vlk 16 300 kJ za den (`ReferenceCreatures.WolfNutrition`), hlad 0 → 100 za 96 herních hodin (`ReferenceRates` 48 h krát `hungerMult` 2), tedy 25 bodů za den; 1 kg při 502 kJ / 100 g = 5 020 kJ ≈ **7,7 bodu hladu**. Hlad 80 → 0 by dalo ≈ 10,4 kg ≈ 2,08 herní hodiny ≈ **1 250 tiků** krmení (původních 8,4 bodu/kg, 9,5 kg a 1 140 tiků vycházelo z neověřených 550 kJ / 100 g). Pozor: v běžící smyčce rozhodování krmení končí dřív, než hlad klesne na 0 (nález K-01, sekce 16). Mrtvola 60 kg nasytí zhruba šest hladových vlků (60 / 10,4), převzetí jiným vlkem má co převzít.
- Doba trvání mrtvoly ve stubu podle R5-06 (návrh 28 800 tiků = 48 herních hodin).

## 8. Výslovně odloženo

- **Boj a přerušení bojem** (řez 6, M11): `ST.Hunt.boj`/`boj_vysl` dál jen řetězí,
  TR.Hunt.46 (kořist uteče živá), `CombatStarted` nad krmením, zranění a péče
  o tělo, obnova po boji (OPEN.07). Řez 5 nesmí měnit sémantiku kroků lovu
  před `ulovek`; `TryReportKill` v řezu 6 zůstane v kroku `ulovek` (po
  vyhraném boji), takže řez 6 ho jen přesune za výsledek M11.
- **Moduly M12 `zdravi` (smrt) a M14 `korist` v organismu** (podle R5-02):
  `CreateCarcass`, `ConsumePart`, `GetCarcassState` jako operace světa; přechod na
  modul je samostatný krok, kontrakt `IWorldCarcassAccess` ho nepředjímá.
- **Kažení, čerstvost, pach** (OPEN.38, `TickDecay`, `CarcassSpoiled`, v1=později).
- **Zásobník trávení** (podle R5-09).
- **Dieta** u Feed i Eat (odklad Jana z řezu 2).
- **Sdílení, spory a hierarchie u mrtvoly, smečka** (OPEN.01, po v1); v1 jen
  nezávislí osamělí vlci bez výlučnosti (R5-07).
- **Vnímání mrtvoly smysly** (zrak, čich, mrchožrouti): Feed hledá mrtvolu jako
  zdroj světa bez vnímání, stejně jako Eat hledá jídlo (OPEN.16 C).
- **Spotřeba Food a Water ve světě** (Eat a Drink dál nespotřebovávají zdroj).
- **Rozklad na části a materiály** (`part_potential`, Resources).
- **Události `CarcassCreated`/`CarcassDepleted` jako veřejné události rozhodování**
  (INT.44, INT.45): mrtvola se pozná dotazem na zdroj v přepočtu, konec krmení
  nese `CompletionReason` (ODCHYLKA, sekce 11).
- **Kalibrace úspěšnosti lovu a délky krmení** (po řezu 6).
- **O4-10** (držené Escape a Rest v `NotifyEvent`) trvá.

## 9. Rozdělení a pořadí commitů

NÁVRH R5-01: **jedna větev `m06-rez-5`** (workflow Jana 12. 12. 2026), uvnitř dvě
fáze, každá samostatně zelená. Audit je nezávislý a proběhne na téže větvi
po 5B (s volitelným mezi-auditem po 5A, R5-01).

### 9.1 Fáze 5A: kontrakty, jádro krmení, konec pauzy

1. `WorldQuery.cs`: `ResourceKind.Carcass`, vlastnosti `WorldResourceInfo`,
   `IWorldCarcassAccess`; stub světa (`AddCarcass`, `TryReportKill`, `ConsumeCarcass`,
   počítadla volání, doba trvání mrtvoly jako parametr stubu); testy validace
   `init` a stubu.
2. `ActivitiesConfiguration.FeedIntakeKgPerGameHour` + validace + řádek PAR v S5
   (ve stejném commitu, jinak `kontrola_shody.py` padá).
3. Katalog Feed s `Carcass`, sestavování Feed, test kapacity 16 kořistí.
4. `ActivitiesModule`: konstruktor, `OptionalDependencies` + `vyziva`,
   validace složení (R5-12), `StepFeed` podle sekce 6.1, `ProgressFor` Feed
   (oprava z kontroly plánu, K-04: `1 − Hunger / 100` jako u Eat; „hlad na začátku záměru“ by byl nový skrytý stav mimo `ActivitiesState`).
5. `CompletionReason.Sated`, `CarcassDepleted`.
6. **DEV.128:** `CompleteHuntCaught` bez pauzy, s `TryReportKill`; přepis testu
   `HuntCatchTemporaryPause` (sekce 10.3); M06 S5 poznámka, M06 S6 krok
   ulovek, DEV.128 doplnit o „vyřešeno v řezu 5, commit ...“ (záznam se
   nemaže, mění se jeho stav).
7. Řádky TR.Feed.01 až 03 v `WorkflowTransitions` (tabulka 53 řádků).
8. Úprava dotčených testů 4A a 4B a `ReferenceCreatures` (sekce 10.3).

### 9.2 Fáze 5B: scénáře, graf, dokumentace

1. SCN.10 a SCN.11 (sekce 10.2), integrační test se skutečným vnímáním lovce.
2. Generátor: graf vlka + WF.Feed (36 přechodů), přegenerovat `.mmd`;
   `kontrola_shody.py` pro WF.Feed + nová mutace self-testu (chybějící řádek
   TR.Feed.02 v X8), tedy 15 mutací.
3. Alokační a výkonový test krmení.
4. DEV záznamy (sekce 11), `ZASADY_API.md`, M06 S6 WF.Feed (implementační
   poznámka), M14 S5 a S10 poznámka o vlastníku mrtvoly, README diagramů,
   sekce „Stav po auditu“ v tomto plánu.

### 9.3 Pravidla práce na větvi

Klon `/workspace/audit-3a-clone`; malé commity; po každém commitu build
a testy; `kontrola_shody.py` a `--self-test` po každé změně katalogu, PAR nebo
grafu; fingerprinty a goldeny se nemění (v repu nejsou pevné hashe logu,
OVĚŘENO grepem, determinismus se ověřuje porovnáním dvou běhů); žádné
GitHub Actions; větev se pushuje, merge do `main` až po auditu a souhlasu Jana.

## 10. Testy a kritéria

### 10.1 Jednotkové testy 5A

- Kontrakt: `WorldResourceInfo` odmítne NaN, nekonečno a zápor v obou nových
  vlastnostech; `ResourceKind.Carcass` je poslední hodnota (Food 0, Water 1).
- Stub: `TryReportKill` odebere entitu a vytvoří mrtvolu na její poloze,
  podruhé vrátí false; `ConsumeCarcass` nikdy nevrátí víc než zbytek ani zápor,
  hmota se zachová (součet).
- Konfigurace: `FeedIntakeKgPerGameHour` záporné, NaN, 0 při prováděném Feed
  odmítnuto; výchozí 0.
- Složení (R5-12): Feed prováděný bez `IWorldQuery`, bez `IWorldCarcassAccess`,
  bez `IVyziva`, bez pohybu odmítnut; Hunt bez Feed v konfiguraci odmítnut
  se srozumitelnou zprávou; graf modulů bez cyklu.
- Sestavování: Feed bez mrtvoly = `MissingMeans`; s mrtvolou s `RemainingMassKg` 0
  nebo `Available = false` = `MissingMeans`; hlad 0 = `TriggerNotMet`; Feed
  není `HuntPaused` ani `Fatigued`; 16 vnímaných kořistí a Feed před Hunt
  v konfiguraci: Feed v trace a vítězí.
- Krok Feed: TR.Feed.01, 02, 03 v logu v tomto pořadí; hlad klesá přesně podle
  snědené hmoty (RULE.M03.EatConversion) a hmota mrtvoly o totéž; konec
  `Sated` při hladu ≤ 0; konec `CarcassDepleted` u malé mrtvoly, snědená část
  započtena; mrtvola zmizí před dorazením = `TargetLost`; mrtvola s energií 0;
  kolaps bez spotřeby; opakovaný krok v témže tiku nespotřebuje dvakrát;
  dohánění tiků (delta > 1) spotřebuje úměrně; Export/Import uprostřed krmení.
- Vrstvy: L1 přeruší Feed, mrtvola zůstane, po útěku Feed znovu přípustný;
  L2 Feed odloží a po Restu se vrátí; žízeň vystřídá Feed přes L3.
- Úlovek (náhrada dočasného testu, sekce 10.3): po `Caught` vznikne mrtvola,
  hlad v tiku úlovku beze změny, **Hunt v trace není `HuntPaused`**
  (`HuntPauseUntilTick` zůstane −1), přepočet v témže tiku zvolí Feed na
  mrtvolu; po vzdání honu pauza 3 000 tiků trvá (regresní).
- Dva lovci, jedna kořist ve stejném tiku: jedna mrtvola, druhý lovec se vzdá (R4-09) a krmí se z téže mrtvoly; `TryReportKill` podruhé přímo na stubu vrací false.

### 10.2 Scénáře 5B

- **SCN.10 vlk a jelen: úlovek, mrtvola, krmení.** Skutečné `DecisionModule`,
  `ActivitiesModule`, `MovementModule`, `PotrebyModule`, `VyzivaModule` vlka
  a `PerceptionModule` vlka, jelen jako v SCN.08. Očekávání: `Caught`, mrtvola
  na místě jelena, Feed bez prodlevy kadence, TR.Feed.01 až 03, hlad z 80 na 0
  krmením (ne úlovkem), hmota mrtvoly klesne přesně o snědené, konec `Sated`;
  po nasycení s druhým vnímaným jelenem Hunt nevzniká (skóre Hunt ≤ 0, práh proti Idle; samotný spouštěč je nesplněn jen při hladu přesně 0), ne kvůli pauze. Hash logů ze dvou běhů stejný.
- **POZOR (kontrola plánu, K-01):** s `WolfDecision.Update` v každé kadenci krmení skončí přerušením rozhodováním přibližně při hladu 24, ne `Sated` při hladu 0 (ověřeno experimentem s Eat). Očekávání SCN.10 „hlad z 80 na 0, konec `Sated`“ platí jen po rozhodnutí R5-15 (varianta B).
- **SCN.11 převzetí mrtvoly.** Vlk A se krmí, člověk z blacklistu (`clovek`,
  referenční data O4-13) ho vyžene útěkem; hladový vlk B (bez lovu) zvolí Feed na
  tutéž mrtvolu a dojí ji (`CarcassDepleted`); vlk A po útěku už mrtvolu nemá
  (`MissingMeans`). Druhá varianta: doba trvání mrtvoly vyprší dřív, než vlk B
  dorazí = `TargetLost`. Součet snědeného A + B = výchozí hmota.
- SCN.08 a SCN.09 dál procházejí (SCN.08 s upravenou koncovou asercí).

### 10.3 Dopad na existující testy (OVĚŘENO grepem, úplný seznam ověřit v 5A)

| Soubor | Místo | Změna |
|---|---|---|
| `ActivitiesTests.Slice4A.cs` | `HuntCatchTemporaryPause` ř. 821 až 849 | **musí selhat** po odstranění pauzy; přepsat na `HuntCatchCreatesCarcassNoPause` (sekce 10.1), komentář „DOCASNY“ pryč |
| `ActivitiesTests.Slice4A.cs` | `BuildWolf` ř. 34 až 75, `HuntActivities()` ř. 402, rig ř. 1063 | Feed v rozhodování (před Hunt) i provádění, stub jako `IWorldCarcassAccess`, `VyzivaModule` vlka, `FeedIntakeKgPerGameHour` |
| `ActivitiesTests.Slice4A.cs` | validační testy ř. 267 až 308 jen na úrovni `ActivitiesConfiguration`; ř. 312 až 324 tři záporné testy složení přes `Build` (Hunt bez světa, bez pohybu, bez vnímání) | ř. 267 až 308 nedotčeny; ř. 312 až 324 by s R5-12 A dál házely výjimku, ale z jiného důvodu (chybí Feed), tedy zůstaly **falešně zelené**: doplnit Feed do jejich konfigurací a ověřit text výjimky (K-03); každý změněný test vyjmenovat v reportu |
| `ActivitiesTests.Slice4A.cs` | ř. 890 (rig `wrong` s vlastní `DecisionConfiguration` s bodovým Hunt), ř. 935 (`HuntActivities()`), ř. 1040 až 1063 (rig se skutečným vnímáním a vlastní konfigurací rozhodování) | konfigurace rozhodování bez Feed by s R5-12 A nešla sestavit; doplnit Feed a `IWorldCarcassAccess` (doplněno kontrolou plánu, K-03) |
| `ActivitiesTests.Slice4B.cs` | ř. 59, 143, 217 a 233 (vlastní `ActivitiesConfiguration` s Hunt, HuntScene, export stropu přiblížení, výkonové rigy) | totéž (doplněno kontrolou plánu, K-03) |
| `ActivitiesTests.Slice4A.cs`, `ActivitiesTests.Audit4A.cs`, `ActivitiesTests.Slice4B.cs` | testy s výsledkem `Caught` (Slice4A ř. 618, 666, 687, 766, 886, 997; Audit4A ř. 101; Slice4B ř. 317) | po úlovku se v témže přepočtu zvolí Feed: zkontrolovat aserce o `GetCurrentIntent`, trace, logu a hashi po úlovku; hash determinismu ř. 997 se změní, v obou bězích stejně (doplněno kontrolou plánu, K-03) |
| `ActivitiesTests.Slice4A.cs`, `ActivitiesTests.Audit4A.cs` | ř. 395 (vlastnosti `WolfDecision`), Audit4A ř. 157 (`WolfDecision` s Detected) | přidání Feed do `WolfDecision` zvětší počet kandidátů v trace; zkontrolovat aserce počtu (doplněno kontrolou plánu, K-03) |
| `ActivitiesTests.Slice4B.cs` | `HuntScene` ř. 232 a 300 až 323 | odstranění jelena přes `RemoveEntity` nahradí `TryReportKill` stubu; jelen se přestane krokovat podle světa |
| `ActivitiesTests.Slice4B.cs` | SCN.08 ř. 389 až 400 | aserce „po úlovku HuntPaused“ nahradit „Hunt přípustný, vítězí Feed“ |
| `ActivitiesTests.Audit4A.cs` | ř. 101 (`Caught` a sprint) | ověřit, rig přes `BuildWolf` |
| `ReferenceCreatures.cs` | `WolfDecision` ř. 142 až 154 | + Feed před Hunt; nová `WolfNutrition` (16 300 kJ) |
| `DecisionAssemblyTests.cs` | ř. 128, 156 | definice Feed s `Carcass`; ř. 156 jen při R5-13 A |
| `ScenarioTests.Cost.cs`, `DecisionAssemblyTests.cs:152, 679` | `DecisionConfiguration.Default` | jen při R5-13 A: v trace přibude kandidát Feed (`MissingMeans`), aserce počtu a pořadí kandidátů zkontrolovat |
| `ScenarioTests.EventPaths.cs` | ř. 112 komentář „bez mrtvoly (řez 5)“ | jen text |
| výkonové a alokační testy lovu | `ActivitiesTests.Slice4B.cs` | rig se změní (Feed v konfiguraci), měření a limity beze změny |

Testy, které musí zůstat beze změny: SCN.01 až SCN.07, SCN.09 (kromě složení
rigu), všechny testy jelena, `ActivitiesTests.Audit3B.cs`.

### 10.4 Odhad rozsahu (ODHAD)

Zhruba 45 až 70 nových asercí (z 1 531 na asi 1 580 až 1 600), 15 až 20 upravených testovacích míst (kontrola plánu, K-03: původně 8 až 12), 1 nový veřejný typ, 1 konfigurační parametr,
3 řádky přechodů, 1 až 2 řádky PAR, 4 až 6 DEV záznamů.

### 10.5 Akceptační kritéria (definice hotovosti)

1. Všechny testy procházejí lokálně, včetně SCN.10, SCN.11 a upravených
   testů; report vyjmenuje každý změněný stávající test a důvod.
2. `TODO(řez 5)` v kódu není (`grep -rn "TODO(řez 5)" cs/` prázdné); po úlovku
   neplatí `HuntPaused`; DEV.128 je označený jako vyřešený, M06 S5 a S6 jsou
   aktualizované; pauza po vzdání honu dál 3 000 tiků.
3. (Podmíněno rozhodnutím R5-15, K-01.) Hlad klesá jen krmením: v tiku úlovku beze změny, při krmení přesně podle
   snědené hmoty; hmota mrtvoly klesá o totéž; součet snědeného ≤ výchozí hmota.
4. Mrtvola přetrvává po přerušení krmení a jiný tvor s Feed ji převezme.
5. Ustálený krok krmení 0 B se sinkem i bez; tik 1 000 entit s krmením
   i s lovem pod 2,5 ms; stávající alokační testy 0 B.
6. `kontrola_shody.py` exit 0 (tabulka 53 řádků, PAR 42 řádků, grafy podle
   generátoru), `--self-test` exit 0 s 15 mutacemi; `.mmd` se ručně neupravují.
7. Povrch 118 veřejných typů odpovídá `ZASADY_API.md`; jediné varování buildu CS8509.
8. DEV záznamy sekce 11 v X12; plán má sekci stavu po auditu.
9. Žádný `System.Random` ani hod v krmení; determinismus hashem logu dvou běhů.
10. Merge do `main` až po nezávislém auditu a souhlasu Jana.

## 11. Odchylky proti specifikaci (DEV k zápisu v řezu 5)

1. **Mrtvola jako zdroj světa** (R5-02): M14.S2 a S4 dávají stav mrtvoly modulu
   `korist` organismu a vznik na `M12.EV.Death`; řez 5 ji drží svět za
   `IWorldCarcassAccess`, `CreateCarcass` nahrazuje ohlášení usmrcení lovcem
   (`TryReportKill`), `ConsumePart` nahrazuje `ConsumeCarcass` bez částí těla.
2. **Zápisová služba světa** proti `ZASADY_API.md` 4 (svět jen odpovídá).
3. **Události M14** `CarcassCreated`/`CarcassDepleted` (INT.44, INT.45) nejsou
   události rozhodování; mrtvolu najde přepočet dotazem na zdroj, konec krmení
   nese `CompletionReason.Sated`/`CarcassDepleted` v `IntentCompleted`.
4. **Přehled chování X8** TR.Prehled.21 (Hunt → Eat, později) proti ACT.Feed
   a WF.Feed (v1): řez 5 jde podle WF.Feed; návrh doplnit ST.Prehled.Feed
   a přechod Hunt → Feed se předloží Janovi zvlášť.
5. **DEV.128 vyřešeno:** pauza po úlovku odstraněna (stav záznamu, ne smazání).
6. **Zásobník trávení** podle R5-09 (při odkladu: R-2026-12-05-10 váže zásobník
   na mrtvolu, řez 5 ho vědomě nezavádí).
7. **Převzetí bez výlučnosti** podle R5-07 (spec převzetí popisuje po přerušení prvního vlka, souběh neřeší).
8. **TR.Feed.03 a přerušení** (kontrola plánu, K-10): X8 má v podmínce TR.Feed.03 „nasycení nebo mrtvola spotřebována nebo přerušeno“; plán vede přerušení (L1, L2, L3) stávající cestou rozhodování (výstupní přechod TR.Prehled.20 a spol.), do `ST.Feed.Done` jde jen `Sated` a `CarcassDepleted`.
9. **`ConsumeCarcass` ořezává, `ConsumePart` hlásí chybu** (M14.OP.ConsumePart: „mass je vetsi nez zbytek“ je chyba): řez 5 vrací skutečně odebranou hmotu místo chyby (K-10).
10. **Jednotka kg za herní hodinu u Feed** proti rozhodnuté jednotce body za herní hodinu u Eat a Drink (R5-04, K-14).

## 12. Rizika (checklist auditu plánu)

| Riziko | Kde | Opatření |
|---|---|---|
| Cyklus závislostí přes `vyziva` | 5.1 | `vyziva` závisí jen na `potreby`; test grafu modulů v 5A |
| Kapacita kandidátů: Feed vytlačený 15 kandidáty Hunt | 5.2 | Feed před Hunt v konfiguraci, test 16 kořistí |
| Hunt po úlovku na jinou kořist se podrží dřív, než vznikne mrtvola | 6.2, R5-03 | ohlášení usmrcení před `NotifyEvent`, test výběru Feed v tiku úlovku |
| Hlad sníží víc, než mrtvola dala (dva krmící) | 5.1 | `ConsumeCarcass` vrací skutečnou hmotu, hlad až z ní; test součtu |
| Jednotky: kg za herní hodinu vs tiky, kJ na 100 g | 6.1, 7.2 | přepočet `delta / TicksPerGameHour` (600), RULE.M03.EatConversion beze změny; test přesné hodnoty |
| Dvojí spotřeba v opakovaném kroku téhož tiku | 6.1 | stávající idempotence kroku; test |
| Rovnost `WorldResourceInfo` po přidání vlastností | 5.1 | výchozí 0; test, že Food a Water se porovnávají jako dřív |
| Podhodnocený dopad na testy | 10.3 | grep `ActivityIds.Hunt` (91 výskytů v 10 souborech), `DecisionConfiguration.Default` (7), `new ActivitiesModule(` (9) na začátku 5A, seznam do reportu |
| `kontrola_shody.py` padne na nový parametr bez PAR | 7.1 | parametr a řádek PAR v jednom commitu |
| Změna hashů a trace u testů s `Default` | R5-13 | doporučení ponechat `Default`; při A vyjmenovat změny |
| Feed nikdy nekončí, když hlad roste rychleji než příjem | 6.1 | validace > 0; ODHAD 7,7 bodu/kg × 5 kg/h = 38,5 bodu/h ≫ růst hladu 1,04 bodu/h; test |
| Mrtvola s energií 0 nebo extrémní hmotou | 6.3 | validace `init`, test |
| Ztráta stavu mrtvoly při uložení | 5.4 | stav světa, mimo organismus; vyjmenovat v ZASADY_API |
| Řez 6 musí posunout vznik mrtvoly za boj | 8 | `TryReportKill` zůstává v `ulovek`, který je za `boj_vysl` |

## 13. Otevřené body (bez nutnosti rozhodnutí před kódem)

- **O5-01** Postup krmení (`GetProgress`): návrh `1 − Hunger / 100` jako u Eat (kontrola plánu, K-04: hlad na začátku záměru by vyžadoval nový stav); mimo log a hash, lze změnit bez dopadu.
- **O5-02** Revalidace mrtvoly při přesunu přes „nejbližší zdroj druhu“
  (vzor Eat) může při dvou mrtvolách blízko sebe hlásit falešnou ztrátu
  cíle; v řezu 5 přijatelné, dotaz podle id až s produkčním světem.
- **O5-03** Jiný lovec, kterému kořist usmrtil soused, se vzdá s pauzou
  3 000 tiků (R4-09, O4-04); krmení pauza neblokuje. Změna až s M12.
- **O5-04** Vnímání mrtvoly a mrchožrouti (jelen mrtvolu ignoruje, protože nemá Feed).
- **O5-05** Hmota a energie mrtvoly podle druhu a hmotnosti těla
  (`yield_mass_fraction`, Resources) jsou ve stubu pevné.

## 14. Stav po auditu

Doplní se po skeptickém auditu větve `m06-rez-5`.

## 15. Návrhy k rozhodnutí Jana (R5-01 až R5-14, R5-15 doplnil kontrolor)

Každý návrh: varianty, doporučení, zdůvodnění. Bez rozhodnutí se kód nezačíná.

| ID | Otázka | Varianty | Doporučení a zdůvodnění |
|---|---|---|---|
| R5-01 | Jak řez rozdělit | A jedna větev `m06-rez-5`, fáze 5A a 5B, jeden audit na konci; B totéž s mezi-auditem po 5A; C dvě větve 5A a 5B s mergem mezi | **B**: workflow Jana je jedna větev na řez; mezi-audit po 5A chytí chyby kontraktu světa dřív, než na něm stojí scénáře, a nevyžaduje merge navíc |
| R5-02 | Kde žije mrtvola a jak se ubírá hmota | A svět za úzkým rozhraním `IWorldCarcassAccess` (+1 typ); B modul M14 `korist` v organismu už teď (potřebuje i M12 smrt a volání mezi organismy); C zápis přes `ActivityStepResult`, svět ho uplatní po kroku | **A**: nejmenší povrch, hmota se ubere dřív, než klesne hlad (zachování hmoty i se dvěma krmícími); B je správný cíl, ale bez M12 a orchestrace mezi organismy je to velký krok navíc; C dovolí sníst víc, než mrtvola má |
| R5-03 | Kdo a kdy vytvoří mrtvolu | A lovec ohlásí usmrcení světu v kroku `ulovek` před přepočtem; B svět pozná `Caught` až po kroku a mrtvolu vytvoří sám | **A**: při B přepočet v tiku úlovku mrtvolu ještě nevidí; vidí-li lovec jinou kořist, zvolí Hunt, který se po prvním kroku podrží, a krmení se odloží o celý další lov (bez pauzy reálné riziko) |
| R5-04 | Jak krmení snižuje hlad | A podle snědené hmoty a energie přes `IVyziva.Eat` (RULE.M03.EatConversion); B body hladu za herní hodinu jako Eat a hmotu dopočítat | **A**: spec (M14 ConsumePart, SCN.WD.11 M03.OP.Eat) i zachování hmoty počítají s hmotou; převzetí jiným vlkem dává smysl jen, když hmota ubývá; B by měl dvě nezávislé sazby |
| R5-05 | Rychlost krmení | `FeedIntakeKgPerGameHour` pracovně 5 kg/h (hlad 80 → 0 asi 1 250 tiků při 502 kJ / 100 g); jiná hodnota | **5 kg/h jako PRACOVNÍ** hodnota referenčního vlka, kalibrace po řezu 6; výchozí v kódu 0 (neprovádí se) po vzoru Eat a Drink |
| R5-06 | Doba trvání mrtvoly (OPEN.19) | A pevná doba v herních hodinách (X11 doporučení); B do snědení; C do snědení nebo rozkladu podle počasí | **A**, hodnota jako parametr světa (stub), pracovně 48 herních hodin = 28 800 tiků; organismus jen správně reaguje na zmizení mrtvoly; kažení (OPEN.38) později |
| R5-07 | Převzetí jiným vlkem | A bez výlučnosti: kdo má Feed a hlad, krmí se, svět dělí hmotu v pořadí kroků; B výlučnost (zábor), druhý čeká; C převzetí až po odchodu prvního | **A**: v1 má nezávislé osamělé vlky bez sociální osy (OPEN.01 A); výlučnost a spory jsou sociální chování po v1; A pokrývá převzetí po přerušení i souběh |
| R5-08 | Kdy krmení končí nasycením | A hlad ≤ 0 (jako Eat); B práh sytosti jako parametr (např. hlad ≤ 20) | **A**: konzistentní s Eat a spouštěčem hladu (naléhavost > 0); B přidá parametr bez dat ke kalibraci. **Kontrola plánu (K-01):** hlad 0 je kódově dosažitelný jen při držení Feed (R5-15 B), jinak krmení skončí dřív přerušením rozhodováním |
| R5-09 | Zásobník trávení s mrtvolou (R-2026-12-05-10) | A odložit, hlad klesá hned (M03 v1, R-2026-12-06-08), zapsat DEV; B zavést zásobník (`StomachCapacityKJ` existuje); C jen strop jednoho krmení kapacitou žaludku | **A**: M03 spec v1 výslovně bez zásobníku, B mění M03 a všechny testy hladu; C bez trávení nic neřeší (vlk se hned vrátí). Rozpor s formulací „až s mrtvolou“ ale musí rozhodnout Jan |
| R5-10 | Držet Feed proti přepočtu L3 | A nedržet, běžný závazek a hystereze; B držet jako Hunt | **A**: krmení je podle rozhodnutí přerušitelné, žízeň má mít možnost ho vystřídat; mrtvola zůstává, takže přerušení nic neztrácí. **Kontrola plánu (K-01):** nedržený Feed ale končí přerušením, jakmile skóre Feed klesne na 0 (hlad asi 24), viz R5-15 |
| R5-11 | Náhrada pauzy po úlovku | A odstranit bez náhrady, sytost plyne z poklesu hladu; B krátká pauza lovu po krmení | **A**: nízký hlad vypne Hunt i Feed přes skóre ≤ 0 (práh proti Idle; samotný spouštěč je nesplněn jen při hladu přesně 0, K-09), pauza by byla druhá, nesledovaná brzda; DEV.128 se uzavře čistě |
| R5-12 | Validace složení | A Hunt v konfiguraci rozhodování vyžaduje Feed a prováděný Hunt vyžaduje `IWorldCarcassAccess`, prováděný Feed vyžaduje svět, zápisovou službu, `IVyziva` (jejíž `Needs` je tatáž instance jako `Decision.Needs`, jinak by hlad klesal v jiném modulu, než ho krok čte; K-06) a pohyb; B jen Feed, Hunt bez Feed dovolit | **A**: bez pauzy by lovec bez Feed zabíjel opakovaně a hlad by neklesal; chyba při konstrukci, ne za běhu (vzor řezů 3 a 4); cena je úprava rigů a validačních testů 4A (sekce 10.3) |
| R5-13 | Přidat Feed do `DecisionConfiguration.Default` | A přidat (Default obsahuje Hunt, s R5-12 A by s prováděním jinak neprošel); B nepřidat, Default zůstane jen pro rozhodování bez provádění lovu | **B**: Default s prováděnými činnostmi dnes žádný test nesestavuje (OVĚŘENO: `new ActivitiesModule(` s konfigurací jen v rizích 4A, 4B a `ActivitiesTests.cs`); A mění trace testů s Default bez užitku. Doplnit XML dokumentaci, že Default s prováděným Hunt neprojde validací |
| R5-14 | Rozsah dokumentace spec v řezu 5 | A jen DEV záznamy a poznámky v M06, M14, X8 beze změny; B rovnou upravit X8 přehled (ST.Prehled.Feed) a M14 S2/S4 | **A**: spec se nemění potichu (ZASADY_API 8); návrh úpravy X8 a M14 se předloží Janovi zvlášť po auditu |
| R5-15 (doplnil kontrolor) | Jak krmení končí a zda se Feed drží proti přepočtu L3 (K-01) | A nedržet: krmení končí přerušením rozhodováním, jakmile skóre Feed klesne na 0 (hlad asi 24), `Sated` při hladu 0 je v praxi nedosažitelný a Feed s Idle se mohou střídat v každé kadenci; B držet Feed jako Hunt (rozšířit `IsHeldIntent` a držení v `NotifyEvent`), L1 a L2 ho přerušují, končí `Sated` nebo `CarcassDepleted`; C jiné skóre Feed (nižší cena nebo práh sytosti jako parametr, R5-08 B) | **Rozhodnutí patří Janovi.** Doporučení kontrolora: **B**, protože odpovídá slovům specifikace (SCN.WD.11 „hlad klesl krmením“, TR.Feed.03 „nasycení“), dává smysl R5-08 A a nevyrábí blikání Feed/Idle; cena: žízeň krmení nevystřídá (L1 a L2 ano), zásah do rozhodování a testy držení. Doporučení R5-08 a R5-10 se pak čtou společně s touto volbou |


## 16. Kontrola plánu (nezávislý skeptický recenzent, 14. 12. 2026)

Kontroloval jsem plán na `m06-rez-5` HEAD `1a29f8c` nad `main` `c2feb9d`, klon `/workspace/audit-3a-clone`. Značení: **OVĚŘENO** = přečteno v kódu a docs nebo spuštěno, **TVRZENO** = převzato z plánu bez ověření, **NEOVĚŘENO** = nešlo ověřit.

### 16.1 Verdikt

Plán lze předložit Janovi **po provedených opravách této sekce** a s jedním novým rozhodnutím **R5-15** (nález K-01). Kód se nezačíná, dokud Jan R5-15 nerozhodne, protože bez něj jsou očekávání SCN.10 a akceptační kritérium 3 v reálné smyčce nesplnitelná.

### 16.2 Co sedí (OVĚŘENO)

- Baseline: `dotnet run -c Release --project cs/Willage.Organism.Tests` dal **OK 1531, chyb 0**; `kontrola_shody.py` a `--self-test` exit 0 (14 mutací); 118 řádků výčtu veřejných typů = 117 typů (`DecisionModule` dvakrát).
- Přechody TR.Feed.01 až 03 a stavy ST.Feed.* odpovídají X8 (`KONCEPT_ORGANISMU.md` ř. 614 až 620); v `WorkflowTransitions` ani v grafu vlka nejsou (graf vlka je jen WF.Hunt, 33 přechodů, takže doplnění Feed je změna generátoru, ne jen přegenerování).
- Test `HuntCatchTemporaryPause` je na `ActivitiesTests.Slice4A.cs` ř. 821 až 849, SCN.08 aserce `HuntPaused` na `ActivitiesTests.Slice4B.cs` ř. 389 až 400, předpoklad hranice (`RemoveEntity` po úlovku) ř. 318 až 323; `TODO(řez 5)` a `SetHuntPauseUntil` v `CompleteHuntCaught` ř. 887 až 891; přeskočení Feed v `DecisionModule.Assembly.cs` ř. 50 až 55.
- Kapacita: `MaxRegularCandidates` = 15; `AddRegular` při plném bufferu zahodí kandidáta, který by přišel za konec, takže Feed za Hunt při 15 a více kořistech vypadne z kandidátů; Feed před Hunt ho zachová. Skóre: cena Feed (0,3+0,1+0,3)/3 = 0,233, Hunt (0,5+0,5+0)/3 = 0,333, tedy Feed u mrtvoly vede, pokud není mrtvola výrazně dál než kořist.
- Riziko B u R5-03 je skutečné: Hunt se drží až od prvního kroku mimo Start (`IsHeldIntent`), takže bez mrtvoly v přepočtu tiku úlovku by se po úlovku mohl zvolit nový Hunt a krmení by se odložilo.
- Počty dopadu na testy: `ActivityIds.Hunt` 91 výskytů v 10 testovacích souborech, `DecisionConfiguration.Default` 7, `new ActivitiesModule(` 9 (všechno sedí).
- Předávací seznam řezu 4 (PLAN_M06_REZ4 4.6, 7, sekce 10 bod 8) je v plánu pokrytý včetně pěti náležitostí DEV.128; O4-04, O4-05, O4-10 jsou převzaty.
- Cyklus závislostí nevzniká: `vyziva` závisí na `potreby` (povinně) a `anatomie` (volitelně), na `cinnosti` ne. Nový typ `IWorldCarcassAccess` je nutný, pokud se drží zásada ZASADY_API sekce 4 „svět jen odpovídá“; alternativa je zápis přes `IWorldQuery`, která by tu zásadu porušila u všech čtenářů.
- Číselné vstupy z kódu: 16 300 kJ vlk (`ReferenceCreatures.WolfNutrition`), hlad 0 → 100 za 96 herních hodin (48 h krát `hungerMult` 2), 25 bodů za den, 600 tiků na herní hodinu, 28 800 tiků = 48 herních hodin.
- Citace rozporu R5-09 jsou v sekci 2.4 bod 5 doplněny přesně (řádky v `ROZHODNUTI.md`, M03, ZADANI_KOD_M03).

### 16.3 Nálezy

| ID | Závažnost | Stav | Nález a oprava |
|---|---|---|---|
| K-01 | **Vysoká** | OVĚŘENO experimentem | Krmení v běžící smyčce skončí **přerušením rozhodováním**, ne `Sated`. Feed není držený, takže každá kadence (1 s) přepočítá skóre; jakmile skóre Feed klesne na 0 (cena 0,233, tedy hlad asi 24 při vzdálenosti k mrtvole blízko nuly), vyhraje fallback Idle (práh proti Idle). Experiment: vlk s hladem 80 a zdrojem Eat (cena 0,2) s `Decision.Update` a `StepActivity` v každém tiku jedl jen do hladu 20 a pak se střídal Eat a Idle zhruba každých 330 tiků (`/tmp/exp5`, klon nedotčen). Stávající testy Eat to nevidí, protože volají jen `StepActivity`. Důsledek: SCN.10 („hlad z 80 na 0, konec `Sated`“), akceptační kritérium 3, R5-08 A a „1 140 tiků“ jsou v plánu nesplnitelné a `Sated` je mrtvá větev. Oprava v plánu: popsáno u SCN.10, kritéria 3, R5-08, R5-10 a nový návrh **R5-15**. Rozhodnutí neměním. Stejná vlastnost už dnes platí pro Eat u jelena (mimo rozsah řezu 5, jen poznámka). |
| K-02 | Střední | OVĚŘENO | Energie masa 550 kJ / 100 g byla **odhad bez zdroje**; repo má zdroj **502 kJ / 100 g** (`ZADANI_KOD_M03.md` ř. 287). Opraveno v 7.2, R5-05 a rizicích: 7,7 bodu/kg, 10,4 kg a asi 1 250 tiků místo 8,4, 9,5 a 1 140. Hodnoty 60 kg (podíl jedlé hmoty je vymyšlený, `yield_mass_fraction` je ve spec `neurceno`) a 5 kg/h jsou **vymyšlené pracovní hodnoty**, označeno. |
| K-03 | Střední | OVĚŘENO grepem a čtením | Dopad na testy je **podhodnocen**. Chyběly: rigy s vlastní konfigurací rozhodování (Slice4A ř. 890, 935, 1040 až 1063), Slice4B ř. 59, 143, 217, 233, šest testů s `Caught` ve Slice4A plus Audit4A ř. 101 a Slice4B ř. 317, `WolfDecision` v Audit4A ř. 157 a Slice4A ř. 395. Tři záporné testy složení (Slice4A ř. 312 až 324) by s R5-12 A zůstaly **falešně zelené** (výjimka z jiného důvodu). Testy ř. 267 až 308 jsou jen na úrovni konfigurace a nedotčené. Odhad 8 až 12 míst opraven na 15 až 20; tabulka 10.3 doplněna. |
| K-04 | Střední | OVĚŘENO | `ProgressFor` Feed „1 − hlad / hlad na začátku záměru“ potřebuje nový skrytý stav, ale plán říká „žádný nový klíč, `ActivitiesState` se nemění“ (ten má 8 členů a hlad na začátku v něm není). Opraveno na `1 − Hunger / 100` jako u Eat (9.1 bod 4, O5-01). |
| K-05 | Střední | OVĚŘENO čtením | Sekce 6.3 a test „dva lovci, jedna kořist ve stejném tiku“ tvrdily, že druhý lovec dostane `false` z `TryReportKill`. `StepHunt` čte `TryGetEntity` a úlovek hned ohlašuje, takže druhý lovec kořist už ve světě nevidí a vzdá se podle R4-09. Opraveno (6.3, 10.2). `false` se testuje přímo na stubu. |
| K-06 | Nízká až střední | OVĚŘENO | Chybí validace, že `IVyziva.Needs` je tatáž instance jako `Decision.Needs`; při jiné instanci by hlad klesal jinde, než ho čte krok, a krmení by běželo do vyčerpání mrtvoly. Doplněno do R5-12. |
| K-07 | Nízká | OVĚŘENO | `WolfNutrition` (16 300 kJ) i `WolfNutritionModule()` v `ReferenceCreatures.cs` **už existují** (ř. 64, 120); plán tvrdil „nová `WolfNutrition`“. Opraveno v 10.3 (chybí jen instance modulu v rigu). |
| K-08 | Nízká | OVĚŘENO | Kontrola `RemainingMassKg > 0` přímo v sestavování by byla druhově specifické větvení v obecném modelu. Doporučení: svět nastaví `Available = false` u vyčerpané mrtvoly (`SourceValid` i sestavování už `Available` čtou). Text 5.2 opraven; zda se tak rozhodne, je detail implementace. |
| K-09 | Nízká | OVĚŘENO | „Hlad 0 vypne spouštěč“ je nepřesné: `TriggerMet` je nesplněn jen při naléhavosti přesně 0, v dalším tiku hlad vyroste. Skutečná brzda je skóre ≤ 0 (práh proti Idle). Opraveno v R5-11 a SCN.10; závěr R5-11 A tím nezměněn. |
| K-10 | Nízká | OVĚŘENO | Další odchylky od specifikace do sekce 11: (a) X8 TR.Feed.03 obsahuje „přerušeno“, plán vede přerušení stávající cestou; (b) `M14.OP.ConsumePart` při nadměrné hmotě hlásí chybu, `ConsumeCarcass` ořezává; (c) `PAR.M14.carcass_lifetime_s` má jednotku „herní s“, plán mluví o hodinách a tikách (48 h = 172 800 herních s = 28 800 tiků), jednotku při zápisu PAR sjednotit. Nová DEV číslovat od DEV.140 a upravit řádek se seznamem DEV v X12 (ř. 1114). Doplněno (a), (b) jako položky 8 a 9. |
| K-11 | Nízká | OVĚŘENO | „Feed se tiše zahodí“: zahození se zapíše do počtu `droppedCandidates`, kandidátem v trace Feed není. Text 5.2 upřesněn. Při 15 kořistech stejně vypadne i Drink a Rest (stávající chování, mimo rozsah, Feed před Hunt to nemění). |
| K-12 | Info | OVĚŘENO čtením | Kontrola „kapacita 16 kandidátů, InlineArray“: Feed nepřidává pole do `TraceCandidate`, rovnost `DecisionTrace` z mini řezu 4B se Feed nedotýká. Export/Import uprostřed krmení: žádný nový klíč, hmota a energie jsou ve světě; test v plánu je dostačující, pokud ověří i pokračování po `ImportState` v témže kroku. |
| K-13 | Info | OVĚŘENO čtením | Krok Feeding čte energii z `TryGetNearestResource` (nejbližší mrtvola, ne podle id). Aby se hmota a energie nebraly ze dvou různých mrtvol, musí krok použít výsledek téhož dotazu, který prošel `SourceValid`. Doplněno do 6.1. |
| K-14 | Info | OVĚŘENO | Janovo rozhodnutí o jednotce „body za herní hodinu“ platí pro **Eat a Drink** (PLAN_M06_REZ3 ř. 356). R5-04 A zavádí pro Feed druhou jednotku (kg za herní hodinu), což není porušení, ale Jan by o tom měl vědět výslovně. |

NEOVĚŘENO: výkon a 0 B budoucího kódu krmení (kód neexistuje), rozšíření generátoru grafu na 36 přechodů, a stav varování buildu (jen test běh proběhl, výstup buildu jsem neinspektoval).

### 16.4 Provedené opravy v plánu

Opraveny jen faktické chyby a nejasnosti: sekce 7.2, R5-05, rizika (čísla a zdroj), 5.2 (zahození, `RemainingMassKg`), 6.1 (energie z jednoho dotazu), 6.3 a 10.2 (dva lovci), 9.1 a O5-01 (postup), 10.3 a 10.4 (dopad na testy), 10.2 a 10.5 (podmíněnost SCN.10 a kritéria 3), R5-08, R5-10, R5-11, R5-12 (poznámky), 2.4 bod 5 (přesné citace), sekce 11 (položky 8 až 10), hlavička a nadpis sekce 15. Přidán návrh R5-15. Zásadní doporučení R5-01 až R5-14 jsem nepřepsal.

### 16.5 Stanovisko k doporučením R5-01 až R5-15

| ID | Stanovisko | Důvod |
|---|---|---|
| R5-01 | Souhlas (B) | Jedna větev na řez podle workflow Jana, mezi-audit po 5A chytí chyby kontraktu světa dřív. |
| R5-02 | Souhlas (A) | Úzká zápisová služba je nejmenší povrch a drží zachování hmoty; typ je nutný při zachování zásady „svět jen odpovídá“. |
| R5-03 | Souhlas (A) | Riziko odložení krmení novým honem je ověřené (`IsHeldIntent`); Feed vede proti Hunt na jinou kořist. |
| R5-04 | Souhlas (A) s výhradou | Hmota a energie dávají smysl pro převzetí, ale Jan má výslovně potvrdit druhou jednotku kg za herní hodinu (K-14) a energii 502 kJ / 100 g (K-02). |
| R5-05 | Souhlas jako PRACOVNÍ | 5 kg/h je vymyšlená hodnota bez zdroje; přepočet opraven na asi 1 250 tiků (K-02). |
| R5-06 | Souhlas (A) | Pevná doba je doporučení X11; jednotku „herní s“ v PAR M14 sjednotit (K-10). |
| R5-07 | Souhlas (A) | V1 má osamělé vlky bez výlučnosti (OPEN.01 A); souběh řeší svět pořadím kroků. |
| R5-08 | Nesouhlas, dokud není R5-15 | Hlad ≤ 0 je při nedrženém Feed nedosažitelný, `Sated` by byla mrtvá větev (K-01). |
| R5-09 | Souhlas (A), ale rozhodnout musí Jan | Citace ukazují skutečný rozpor („až s mrtvolou“ proti „bez zásobníku“); žaludek vlka 27 600 kJ je asi 5,5 kg masa, hlad 80 → 0 chce 10,4 kg, takže zásobník by měl hmatatelný herní dopad. |
| R5-10 | Podmíněný souhlas | A platí jen při volbě A v R5-15; jinak držet Feed (K-01). |
| R5-11 | Souhlas (A) | Zdůvodnění opraveno: brzdou je skóre ≤ 0, ne spouštěč (K-09). |
| R5-12 | Souhlas (A) | Doplněna kontrola stejné instance `Needs` (K-06); počítat s úpravou 15 až 20 testovacích míst a třemi falešně zelenými testy (K-03). |
| R5-13 | Souhlas (B) | `Default` s prováděním nic nesestavuje, přidání Feed by jen měnilo trace. |
| R5-14 | Souhlas (A) | Spec se nemění potichu (ZASADY_API 8). |
| R5-15 | Nový, doporučení B | Viz K-01; rozhodnutí patří Janovi. |
