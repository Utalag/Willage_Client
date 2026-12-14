# Plán řezu 5 M06: krmení (WF.Feed), mrtvola a konec dočasné pauzy po úlovku

Stav: **revidovaný návrh k schválení Janem** (revize 14. 12. 2026 po rozhodnutích Jana, sekce 0). Plán leží na větvi
`m06-rez-5` (z `main` `c2feb9d`) jako první commit podle
workflow řezů (plán, pak kód, pak skeptický audit a opravy na téže větvi,
merge `--no-ff` jen se souhlasem Jana). Kód se nepíše, dokud Jan nepotvrdí otevřené návrhy v sekci 15 (nově R5-16 až R5-22) nebo jejich doporučení; rozhodnuté body jsou v sekci 0. Nezávislá kontrola plánu je v sekci 16 (nálezy K-01 až K-14).

Značení původu tvrzení (stejné jako v plánech řezů 3 a 4):

- **ROZHODNUTO**: rozhodnutí Jana se zdrojem, plán ho znovu neotevírá.
- **OVĚŘENO**: přečteno v repu nebo spuštěno na `main` `c2feb9d` 14. 12. 2026.
- **PRACOVNÍ**: pracovní hodnota ke kalibraci, není rozhodnutí.
- **NÁVRH**: návrh k rozhodnutí Jana, číslovaný R5-01 až R5-22 (sekce 15),
  s variantami, doporučením a zdůvodněním.
- **ODHAD**: číslo spočtené nebo odhadnuté při psaní plánu, ne změřené.
- **ODCHYLKA**: vědomý rozdíl proti specifikaci, zapisuje se jako DEV záznam
  v X12 `KONCEPT_ORGANISMU.md` v rámci řezu, ne tiše.

## 0. Revize plánu po rozhodnutích Jana z 14. 12. 2026

Zdroj všech položek níže: „Jan 14. 12. 2026“. Sekce 16 (kontrola plánu) popisuje stav před těmito rozhodnutími; číslování R5-01 až R5-15 se nemění, nové návrhy jsou R5-16 až R5-22.

### 0.1 Rozhodnuto (ROZHODNUTO, Jan 14. 12. 2026)

| Bod | Rozhodnutí | Kde v plánu |
|---|---|---|
| R5-15 C | Feed se **nedrží** proti dalším rozhodnutím (R5-10 A), ale jeho skóre se upraví tak, aby krmení u mrtvoly vydrželo do hladu 0 a skončilo `Sated`; útěk, vynucený odpočinek a silnější potřeba krmení přerušují | 5.6 (návrh úpravy a experiment) |
| R5-04 | Jak krmení snižuje hlad | A podle snědené hmoty a energie (kg za hodinu); **B body hladu za herní hodinu jako Eat a hmotu dopočítat** | **ROZHODNUTO Janem 14. 12. 2026: B.** Plán: `FeedEffectPointsPerGameHour`, hmota = body / `HungerPointsPerKg(E)` odvozené z RULE.M03.EatConversion (sekce 5.7); K-14 uzavřeno |
| R5-09 B | **Zásobník trávení se zavádí už v řezu 5** | 5.7, R5-16 až R5-21 |
| R5-08 A, R5-10 A | konec krmení při hladu 0; Feed se nedrží; ostatní R5-01 až R5-14 podle doporučení | 15 |
| Pach mrtvoly | Mrtvola má pachovou stopu, jejíž výstupní rádius **roste se stářím** mrtvoly (záměr); **v řezu 5 jen jako data** (svět, PAR, testy), použití pro hledání se odkládá | 5.8, R5-22, 8 |
| Hledání zdrojů | Zdroje se mají hledat touláním a smysly, M08 si pamatuje jen nalezená místa bez záruky, že tam zdroj příště bude. Dnešní `TryGetNearestResource` je vševědoucí zkratka; hledání a paměť se zavedou **až po řezu 6**, do té doby zkratka platí i pro mrtvolu v řezu 5 | 8, 11 |
| Výměna informací | Záměr: organismy ve skupině budou mít výsledek cílené výměny informací (kde je potrava, voda, co je nebezpečné); jde o záměrnou činnost mezi organismy, ne o automatické sdílení | 8 (jen záznam záměru) |

### 0.2 Co se v plánu změnilo

- **Skóre Feed** (R5-15 C): nový člen `ActivityDefinition.ContinuationCostFactor`, Feed 0, ostatní činnosti 1 (beze změny chování). Sekce 5.6.
- **Účinek krmení** (R5-04 B): `FeedEffectPointsPerGameHour` místo `FeedIntakeKgPerGameHour`; ubraná hmota se odvodí z bodů hladu a energie mrtvoly (`HungerPointsPerKg`), nový parametr pro vazbu není. Sekce 5.1, 6.1, 7.
- **Zásobník trávení** (R5-09 B): nová sekce 5.7, fáze 5B, nový konec `StomachFull`, dopad na `IVyziva`, `DecisionModule`, klíče stavu a API.
- **Pach mrtvoly**: `WorldResourceInfo.SmellOutputRadiusM` jako data, 3 řádky PAR M14, testy stubu. Organismus ho v řezu 5 nečte. Sekce 5.8.
- Drobné nálezy K-xx z kontroly plánu jsou zapracovány už v předchozí verzi (sekce 16.4); v této revizi doplněno: K-04 (postup Feed), K-05, K-06, K-08, K-09, K-11 platí beze změny.
- Odloženo (sekce 8): hledání zdrojů touláním a smysly s pamětí míst po řezu 6, výměna informací ve skupině jako záměr.

### 0.3 Experiment mimo repo (OVĚŘENO spuštěním 14. 12. 2026)

Prototyp v kopii `Willage.Organism` v `/tmp/exp5b` (mimo repo, plán ho nepřebírá jako kód): `StepFeed`, `IWorldCarcassAccess` ve stubu, zásobník ve `VyzivaModule`, `ContinuationCostFactor`, odstranění pauzy po úlovku. Reálná smyčka: každý tik `DecisionModule.Update` (kadenci řídí modul), `ActivitiesModule.StepActivity`, `PotrebyModule.Update`; konfigurace rozhodování Feed, Escape, Drink, Rest, Idle; mrtvola 60 kg, 502 kJ / 100 g, 30 bodů hladu za herní hodinu, voda ve světě 20 m.

| Případ | Výsledek |
|---|---|
| Skóre jako dnes (faktor 1), hlad 50, 40, 30 | Feed skončí přerušením (Idle) při hladu asi 25: tik 560, 350, 150; `Sated` nikdy. **Potvrzuje K-01.** |
| Faktor 0, hlad 40 a 30 | Feed vydrží do hladu 0, důvod `Sated`, tik 837 a 629 |
| Faktor 0, hlad 20 | Feed nezačne (Idle): práh startu zůstává (nový kandidát nemá slevu) |
| Faktor 0, hlad 100 a 50 | krmení se zastaví plným zásobníkem (27 600 kJ, tik asi 920), hlad zůstane nenulový (z 100 na asi 43), ne `Sated` |
| Žízeň 85 při startu | Drink vyhraje, Feed až po napití (tik 1940); při růstu žízně Feed v tiku 2970 vystřídá Drink (přerušení běžícího Feed silnější potřebou) |
| Únava 100 při startu | Rest vyhraje (vynucený odpočinek); přerušení **běžícího** Feed L2 není měřeno, odhad podle sdílené vrstvy L2 s Eat |
| Útěk v tiku 300 | Escape (`SafeDistanceReached`), po konci hrozby Feed pokračuje (tik 340) |
| Mrtvola 3 kg | `CarcassDepleted` v tiku 469, hlad 83,8 |
| Zásobník s prahem návratu 5 % kapacity | Feed a Idle se střídají po asi 80 tiků (blikání), proto hystereze v R5-18 |
| Stávající testy s prototypem | 1 526 OK, 5 chyb: 3 očekávané po odstranění pauzy (`HuntCatchTemporaryPause`, SCN.08 dvakrát), 2 v integračním testu 4B „NotifyEvent(Detected) držený lov“ (zpoždění 0 a 30), **příčina neověřena**, ověřit v 5A. Testy Eat a Drink beze změny |

Přepočet (z kódu): 100 bodů hladu = 13 kg masa = asi 65 200 kJ; plný zásobník 27 600 kJ = asi 42 bodů hladu.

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
   Přesné citace (kontrola plánu): `ROZHODNUTI.md` ř. 190 „Zásobník trávení až s mrtvolou / kořistí (do té doby jídlo snižuje hlad okamžitě).“; ř. 195 „platí (první verze bez zásobníku trávení potvrzena i v R-2026-12-06-08)“; ř. 421 (R-2026-12-06-08) „bez zásobníku trávení“; `M03_potreby_vyziva.md` ř. 5 „příjem snižuje hlad a žízeň hned, bez zásobníku trávení“; ř. 94 `PAR.M03.stomach_capacity` „zasobnik traveni je odlozen“; `ZADANI_KOD_M03.md` ř. 226 „zásobník trávení se nezavádí“. Rozpor je skutečný: R-2026-12-05-10 váže zásobník na příchod mrtvoly, pozdější potvrzení řeší jen první verzi M03. **Rozhodnuto Janem 14. 12. 2026 (R5-09 B): zásobník se zavádí v řezu 5**, rozpor je tím vyřešen; zbývá nerozhodnuté (R5-16 až R5-21), plán sekce 5.7.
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
5. **Příjem potravy snižuje hlad okamžitě** (R-2026-12-05-10, R-2026-12-06-08); zásobník trávení se podle Jana 14. 12. 2026 (R5-09 B) zavádí už v řezu 5, vztah zásobníku a hladu je otevřený (R5-16, doporučení: hlad klesá hned, zásobník je strop příjmu).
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

10. **R5-15 C** (Jan 14. 12. 2026): Feed se nedrží (R5-10 A), jeho skóre se upraví, aby krmení vydrželo do hladu 0 a skončilo `Sated` (R5-08 A); L1, L2 a silnější potřeba krmení přerušují.
11. **R5-04 B** (Jan 14. 12. 2026): krmení ubírá body hladu za herní hodinu jako Eat; mrtvola přesto ubývá.
12. **R5-09 B** (Jan 14. 12. 2026): zásobník trávení se zavádí v řezu 5.
13. **Pach mrtvoly roste se stářím** (Jan 14. 12. 2026, záměr); v řezu 5 jen jako data světa.
14. **Hledání zdrojů touláním a smysly s pamětí míst (M08) až po řezu 6** (Jan 14. 12. 2026); do té doby zůstává vševědoucí zkratka `TryGetNearestResource`, i pro mrtvolu.

### 3.2 Co rozhodnuto není

OPEN.19 (doba trvání mrtvoly) a OPEN.38 (kažení) mají `jan_decision=none`;
X11 doporučuje variantu A (pevná doba), hodnota je otevřená. Vlastník
mrtvoly, zápis do světa, převzetí a další body jsou v sekci 15 jako R5-02,
R5-03, R5-06, R5-07 a spol. Po rozhodnutích 14. 12. 2026 jsou otevřené navíc
návrhy k zásobníku trávení (R5-16 až R5-21: vztah k hladu, rychlost trávení,
plný žaludek, dopad na Eat a jelena, stav a vlastník, kapacity druhů) a průběh
pachu mrtvoly (R5-22). Dokud Jan nerozhodne, kód se nezačíná.

## 4. Cíl a rozsah

### 4.1 Cíl řezu

Lovec, který chytí kořist, ohlásí usmrcení světu, svět místo živé kořisti
vytvoří mrtvolu s hmotou a energií, rozhodování v témže přepočtu zvolí Feed,
lovec se krmí, hlad klesá krmením (body za herní hodinu jako Eat, zásobník trávení omezuje příjem), hmota mrtvoly klesá o odpovídající díl,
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
- Provádění WF.Feed (sekce 6) a účinek na hlad v bodech za herní hodinu (R5-04 B), úprava skóre Feed (R5-15 C, sekce 5.6).
- Zásobník trávení (R5-09 B, sekce 5.7) a data pachu mrtvoly (sekce 5.8).
- Odstranění dočasné pauzy po úlovku se všemi náležitostmi DEV.128.
- Validace složení pro Feed a pro Hunt (R5-12).
- Řádky TR.Feed.01 až 03 v `WorkflowTransitions`, graf, `kontrola_shody.py`, PAR.
- Testy, scénáře SCN.10 a SCN.11, alokace a výkon, DEV záznamy, `ZASADY_API.md`.

### 4.3 Mimo rozsah

Sekce 8. Stručně: boj a přerušení bojem (řez 6), modul M14 `korist` a M12
smrt jako moduly organismu (podle R5-02), kažení a čerstvost (OPEN.38),
zásobník trávení pro Eat (R5-19), dieta, sociální sdílení a spory o mrtvolu, hledání zdrojů touláním a paměť míst, výměna informací ve skupině, použití pachu při hledání, produkční svět.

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
- `WorldResourceInfo` + tři **nepoziční** vlastnosti `{ get; init; }` po vzoru
  `WorldEntityInfo.SpeedMS`: `RemainingMassKg`, `EnergyKJPer100g` a `SmellOutputRadiusM` (pach, jen data, sekce 5.8), výchozí 0,
  validace v `init` (konečné, ≥ 0, jinak `ArgumentOutOfRangeException`; platí i pro
  `with`). Poziční konstruktor a čtyřprvkový `Deconstruct` zůstávají, Food
  a Water je nevyužívají. Pozor: přidané vlastnosti vstupují do rovnosti
  `record struct`; stávající porovnání mají obě hodnoty 0, takže se nemění.
- `DecisionModule` konstruktor + volitelný parametr `IVyziva? nutrition = null` (přípustnost Feed podle zásobníku, sekce 5.7); `ActivitiesModule` konstruktor + dva volitelné parametry **na konec**:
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
- Držení: Feed **není** držený záměr (R5-10 A, R5-15 C), běží stávající závazek a hystereze L3; aby krmení vydrželo do hladu 0, upravuje se jeho **skóre** (sekce 5.6), ne držení.

### 5.3 Výsledky a důvody

- `CompletionReason` + `Sated`, `CarcassDepleted` a `StomachFull` **na konec výčtu**
  (formát záznamu logu se nemění, jen hodnoty). Krok Eat dál končí bez důvodu
  (`None`), aby se nezměnily hashe řezu 3.
- `ActivityOutcome`: beze změny (Completed, Failed, Interrupted).
- `NotifyEvent`: `WorkflowCompleted` s důvodem `Sated`, `CarcassDepleted` nebo `StomachFull`
  zapíše `IntentCompleted` jako dnes `Caught` (důvod `StomachFull` stejně); povolení důvodů pro `WorkflowFailed`
  se nemění.

### 5.4 Klíče stavu a Export/Import

**Feed samotný nepřidává klíč činností.** Krmení používá `action_arrived`,
`action_elapsed_ticks`, `action_outcome`; id mrtvoly je v `IntentTarget.ResourceId`
(export rozhodování), hmota, energie a pach se čtou ze světa každý krok.
`ActivitiesState` se nemění. Stav mrtvoly je stav světa; jeho uložení a obnovení je
odpovědnost světa (ve stubu není potřeba).

**Nové klíče přináší zásobník trávení (R5-09 B, R5-20 A):** `vyziva` dnes
nevlastní žádnou hodnotu (M03 ř. 28, `OwnedValues` prázdné, kadence OnEvent) a po
řezu 5 vlastní `stomach_contents_kj` a `stomach_updated_tick` (trávení se počítá líně při čtení
a příjmu, kadence se nemění). Dopad: `OwnedValues` a Export/Import `vyziva`
(nové), rozšíření seznamu V1 M03 (DEV, sekce 11), žádný mrtvý klíč (oba se čtou a zapisují).
Test: `ExportState`/`ImportState` uprostřed krmení pokračuje ve stejném kroku, se
stejnou spotřebou a stejným obsahem zásobníku.

### 5.5 Povrch API (dopad na 117 veřejných typů)

| Změna | Typy |
|---|---|
| nové rozhraní `IWorldCarcassAccess` | **+1 → 118** |
| `ResourceKind.Carcass`, `CompletionReason.Sated`, `CarcassDepleted`, `StomachFull`, `RejectionReason.StomachFull` (návrh) | 0 (hodnoty výčtů) |
| `WorldResourceInfo.RemainingMassKg`, `.EnergyKJPer100g`, `.SmellOutputRadiusM` | 0 (členy) |
| `ActivityDefinition.ContinuationCostFactor` + volitelný parametr konstruktoru (R5-15 C) | 0 (člen) |
| `ActivitiesConfiguration` + `FeedEffectPointsPerGameHour` | 0 (člen) |
| `DecisionParameters` + `FeedResumeStomachFraction` (R5-18, umístění ověřit v 5A) | 0 (člen) |
| `ActivitiesModule` konstruktor + 2 volitelné parametry, `DecisionModule` konstruktor + 1 volitelný | 0 (člen) |
| `IVyziva` + 4 členy (`StomachContentsKJ`, `StomachFreeKJ`, `HungerPointsPerKg`, `Ingest`), `VyzivaModule` stav a Export/Import | 0 typů, ale **změna rozhraní** (každá implementace `IVyziva`, i testovací, ji musí doplnit) |
| `IActivities`, `IDecision`, `IPotreby` | beze změny |

`ZASADY_API.md`: sekce 1 (počet 118, skupina 1.4 Služby světa), 1.9 výčty,
sekce 4 (svět nově má úzkou zápisovou službu, vyjmenovat, co se vědomě
nedefinuje: obecná spotřeba Food/Water, rezervace zdroje, vlastnictví
mrtvoly, kažení, použití pachu při hledání), změna `IVyziva`. Report větve vyjmenuje každou změnu povrchu.

### 5.6 Skóre Feed (R5-15 C, ROZHODNUTO Jan 14. 12. 2026; konkrétní vzorec je NÁVRH)

**Příčina (OVĚŘENO, K-01 a experiment 0.3):** skóre kandidáta je
`s · h / (h + d) − cena / 3`; cena Feed 0,3 / 0,1 / 0,3 dává u mrtvoly (d ≈ 0)
`s − 0,233`, tedy skóre 0 při hladu asi 24 a vyhraje Idle.

**Návrh úpravy:** skóre = `s · h / (h + d) − k · cena / 3`, kde `k` je
`ActivityDefinition.ContinuationCostFactor` **jen pro kandidáta s původem `Current`**
(běžící záměr); pro všechny ostatní kandidáty je `k = 1`. Výchozí hodnota člena je 1
(žádná činnost se nemění), **Feed má 0** (PAR.M06.feed_continuation_cost_factor, PRACOVNÍ).
Změna je jeden řádek v `ComputeScore` a volitelný parametr konstruktoru definice.

Důsledky (OVĚŘENO experimentem 0.3, kromě označeného):

- nový Feed začíná jen při hladu nad asi 24 (nový kandidát cenu platí, práh startu beze změny), běžící Feed pokračuje až do hladu 0: přirozená hystereze startu a konce;
- krmení končí `Sated` v kroku Feed (hlad ≤ 0 po účinku tiku), ne přerušením rozhodováním;
- silnější potřeba (žízeň) běžící Feed přeruší (tik 2970), útěk ho přeruší a po útěku se Feed vrátí; vynucený Rest vyhraje (L2); přerušení běžícího Feed L2 uprostřed krmení **není měřeno** (ODHAD, vrstva je společná s Eat);
- ostatní činnosti mají `k = 1`, jejich skóre a hashe se nemění; testy Eat a Drink s prototypem beze změny (sekce 0.3);
- vedlejší účinek: běžící Feed je proti čerstvým kandidátům (jiný Hunt, Drink s nízkou žízní) zvýhodněn o `cena / 3`; hodnota 0 je nejjednodušší, jiné hodnoty (např. 0,5) nebyly měřeny.

### 5.7 Zásobník trávení (R5-09 B, ROZHODNUTO Jan 14. 12. 2026; podrobnosti jsou NÁVRHY R5-16 až R5-21)

**Co je rozhodnuto a co říká specifikace (OVĚŘENO čtením):**

- Jan 14. 12. 2026: zásobník se zavádí v řezu 5 (R5-09 B). R-2026-12-05-10 (`ROZHODNUTI.md` ř. 190): „zásobník trávení až s mrtvolou / kořistí (do té doby jídlo snižuje hlad okamžitě)“.
- `ROZHODNUTI.md` ř. 195 a 421 (R-2026-12-06-08) a `M03_potreby_vyziva.md` ř. 5, 94: první verze bez zásobníku, `PAR.M03.stomach_capacity` „zásobník trávení je odložen“ (status návrh); `ZADANI_KOD_M03.md` ř. 226 „zásobník se nezavádí“, `StomachCapacityKJ` je jen uložené pole. Tyto formulace platí pro první verzi M03 a rozhodnutím R5-09 B se pro řez 5 překonávají (DEV, sekce 11).
- Kapacity (status **návrh**, ne rozhodnuto): laň 4 500, zajíc 800, **vlk 27 600**, člověk 6 000, skřet 5 000 kJ (`SpeciesNutrition.StomachCapacityKJ` existuje, `ReferenceCreatures.WolfNutrition`).
- **Nerozhodnuto** (specifikace mlčí): rychlost trávení, vztah zásobníku k hladu, chování při plném žaludku, uložení stavu, dopad na Eat a jelena. Viz R5-16 až R5-21; nic z toho plán nevymýšlí jako rozhodnutí, pracovní čísla jsou označena.

**Navržený tvar (doporučené varianty, prototyp v 0.3):**

- `IVyziva` + `StomachContentsKJ(tick)`, `StomachFreeKJ(tick)`, `HungerPointsPerKg(energyKJPer100g)` a `Ingest(tick, energyKJPer100g, massKg)` (vrací přijatou hmotu, nejvýše podle volného místa; hlad sníží přes RULE.M03.EatConversion o přijatou energii; hlad klesá hned, R5-16 A).
- Trávení se počítá líně: při čtení a příjmu se od `stomach_updated_tick` odečte `rychlost · Δtik / 600` (R5-17), bez Update a bez alokace.
- **Vazba body hladu a hmota mrtvoly (R5-04 B):** za tik `body = min(FeedEffectPointsPerGameHour · Δ / 600, hlad)`; `kg = body / HungerPointsPerKg(E)`, kde `HungerPointsPerKg(E) = E · 10 / DailyEnergyNeedKJ · (denní růst hladu v bodech)` je odvozeno ze stávajících dat M03, **bez nového parametru**; `kg` se omezí volným místem zásobníku `/ (E · 10)`; `ConsumeCarcass(kg)` ubere skutečnou hmotu; `Ingest(skutečná hmota)` sníží hlad o stejné body. Vlk: 7,70 bodu na kg při 502 kJ / 100 g (OVĚŘENO výpočtem z kódu a experimentem), takže při pracovních 30 bodech za hodinu je to 3,9 kg za hodinu (PRACOVNÍ, ODHAD).
- Konec `StomachFull`, když volné místo klesne na 0. Přípustnost nového Feed: volné místo ≥ `FeedResumeStomachFraction` · kapacita (pracovně 0,25, R5-18); běžící Feed jen volné místo > 0. `DecisionModule` k tomu dostane volitelné `IVyziva` (sekce 5.1; graf modulů `rozhodovani → vyziva → potreby`, cyklus nevzniká, ověřit testem).
- Eat se zásobníku nedotýká (R5-19 A); hashe řezu 3 se nemění.
- **Herní dopad (OVĚŘENO):** plný zásobník vlka je asi 42 bodů hladu; hlad nad tuto hodnotu se jedním krmením nenasytí, krmení skončí `StomachFull` (z hladu 100 asi na 43). Je to důsledek hodnot (kapacita návrh, růst hladu 25 bodů za den), ne chyba; Jan ho má vědět před schválením (R5-18).

### 5.8 Pach mrtvoly: pouze data v řezu 5 (Jan 14. 12. 2026)

**Rozhodnuto (záměr):** mrtvola má pachovou stopu, jejíž výstupní rádius roste se
stářím mrtvoly. **Rozhodnuto:** hledání zdrojů touláním a smysly s pamětí míst přijde až po
řezu 6, do té doby platí vševědoucí zkratka přes svět, i pro mrtvolu. Pach se proto
v řezu 5 **nepoužívá k hledání**.

**Ověřeno v kódu:** `IWorldQuery.TryGetNearestResource(kind, x, z, out info)` nemá dosah
vnímání ani pozorovatele; používá ho sestavování kandidátů
(`DecisionModule.Assembly.cs` ř. 297) a kroky Eat, Drink i Feed. M04 už má pravidlo
`StimulusRules.EffectiveSmellRadius = SmellInputRadiusM pozorovatele + SmellOutputRadiusM cíle`
(bez větru, M04-1 B) a `SpeciesPerception.SmellOutputRadiusM` (laň 10 m, vlk 10 m);
vlk má vstup čichu 120 m.

**Co řez 5 dělá (jen data):**

- `WorldResourceInfo.SmellOutputRadiusM` (`{ get; init; }`, konečné ≥ 0, výchozí 0; Food a Water 0).
- Svět (stub) drží stáří mrtvoly (tik vzniku) a při dotazu vrátí `min(strop, počátek + růst · stáří v herních hodinách)`; čistá aritmetika, bez alokace. Stáří žije ve světě, organismus ho nezná.
- PAR M14 (`code=none`, žije ve světě; kontrola_shody je nekontroluje), PRACOVNÍ hodnoty, ne rozhodnutí: `PAR.M14.carcass_smell_start_m` 10 m (jako výstup pachu živé laně), `PAR.M14.carcass_smell_growth_m_per_game_hour` 5 m, `PAR.M14.carcass_smell_max_m` 150 m (strop za 28 herních hodin, před koncem doby trvání 48 h). Průběh růstu a hodnoty: R5-22.
- Organismus (rozhodování, činnosti) pole **nečte**; použití přijde s hledáním po řezu 6 (sekce 8). Pole není mrtvé v testech: stub ho plní a testy ověřují validaci a růst.
- Testy: validace `init` (NaN, nekonečno, záporné); stub vrací počátek při stáří 0, lineární růst a strop; Food a Water mají 0; **regresní test zkratky:** vlk najde Feed na mrtvolu daleko za jakýmkoli dosahem čichu (např. 500 m), protože hledání zkratkou je dočasně rozhodnuté. 0 B: stub čte pole bez alokace, organismus se nemění.

## 6. WF.Feed: stavy, přechody a sémantika

### 6.1 Tabulka přechodů (X8, beze změny id)

| Krok | Typ | Sémantika v řezu 5 | Přechod |
|---|---|---|---|
| ST.Feed.Start | start | vstup záměru; řetězí hned | TR.Feed.01 → GoToCarcass |
| ST.Feed.GoToCarcass | step | přesun `TravelMode` k mrtvole; dorazení v `ArrivalToleranceM`; při přesunu kontrola, že nějaká mrtvola existuje, při dorazení převalidování podle `ResourceId` (vzor Eat) | TR.Feed.02 → Feeding |
| ST.Feed.Feeding | step | každý tik s `delta > 0` (R5-04 B, R5-09 B): `body = min(FeedEffectPointsPerGameHour · delta / 600, hlad)`; `kg = body / HungerPointsPerKg(E)`, omezeno volným místem zásobníku `/ (E · 10)`; `ConsumeCarcass(kg)`; skutečná hmota do `IVyziva.Ingest` (hlad klesne o stejné body); energie `E` z téhož dotazu `TryGetNearestResource`, který v tomto kroku prošel `SourceValid` (K-13); únava `ActivityKind.Walk` s `FeedingActivityLevel` | TR.Feed.03 → Done |
| ST.Feed.Done | end | `NotifyEvent(WorkflowCompleted)` s důvodem `Sated`, `CarcassDepleted` nebo `StomachFull` | návrat do M06 |

Konec v kroku Feeding, **v tomto pořadí** (první splněná podmínka):

1. hlad ≤ 0 po účinku tohoto tiku → TR.Feed.03, `Sated` (R5-08 A; díky R5-15 C dosažitelné, OVĚŘENO);
2. po spotřebě mrtvola už není `Available` (vyčerpaná) → TR.Feed.03, `CarcassDepleted`; snědená část se započte (hmota i hlad);
3. volné místo zásobníku ≤ 0 → TR.Feed.03, `StomachFull` (R5-09 B);
4. jinak krmení pokračuje.

Hmota a hlad se vždy berou z téže skutečné snědené hmoty: svět odebere `kg`, zásobník přijme právě `kg` (test: součet snědeného vlky ≤ výchozí hmota, hlad klesl přesně o `kg · HungerPointsPerKg`).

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

- **Plný zásobník:** nový Feed se nenabídne, dokud volné místo nedosáhne `FeedResumeStomachFraction` kapacity (R5-18); kandidát je vyřazen důvodem `StomachFull` (návrh, prototyp používal `MissingMeans`). Hladový vlk s plným žaludkem tedy zvolí jinou činnost (Idle, Drink, Rest). Test.
- **Pach mrtvoly** nemění přípustnost ani výběr Feed (sekce 5.8): mrtvolu najde zkratka světa.

### 6.4 Determinismus, alokace a výkon

- Žádné `System.Random`, žádné LINQ ani řetězcové operace v kroku krmení;
  id mrtvoly je řetězec ze světa uložený v cíli záměru, porovnává se ordinálně.
- Ustálený krok Feeding (velká mrtvola, hlad vysoký): **0 B** se sinkem i bez
  něj přes sdílené `AllocationProbe.Measure` (mini řez 4B), test ověří, že měřený
  krok je opravdu `ST.Feed.Feeding` téhož záměru a hmota opravdu ubývá.
- Výkon: tik 1 000 krmících entit (rozhodnutí v kadenci a krok) pod 2,5 ms;
  stávající výkonové testy lovu a Restu beze změny limitu.
- Trávení líně, jen aritmetika nad dvěma čísly (obsah, tik); `Ingest` bez alokací (ODHAD, ověřit 0 B v 5B).
- Stub světa: `ConsumeCarcass` a `TryGetNearestResource` bez alokací (indexovaný
  průchod, úprava položky na místě).

## 7. Konfigurace a PAR

### 7.1 Nové a změněné parametry

| Parametr | Kde | Typ | Výchozí | Validace | Původ |
|---|---|---|---|---|---|
| `FeedEffectPointsPerGameHour` | `ActivitiesConfiguration` (na konec konstruktoru) | double | 0 | konečné ≥ 0; > 0, když se Feed provádí (vzor Eat/Drink) | R5-04 B (Jan 14. 12. 2026: jako Eat); hodnota PRACOVNÍ |
| `ContinuationCostFactor` | `ActivityDefinition` (volitelný parametr konstruktoru) | double | 1 (Feed 0 v katalogu) | konečné, 0 až 1 | R5-15 C; hodnota 0 je NÁVRH |
| `FeedResumeStomachFraction` | `DecisionParameters` (umístění ověřit v 5A) | double | 0,25 | konečné, 0 až 1 | R5-18 A, PRACOVNÍ |
| rychlost trávení | odvozená z `DailyEnergyNeedKJ / 24` (R5-17 B), bez parametru; při variantě A parametr druhu | | | | R5-17 |

Řádky PAR (kontrola_shody je vyžaduje, jinak skript selže; parametr a řádek v jednom commitu):

- nový: `PAR.M06.feed_effect_points_per_game_hour | unit=body hladu za herni hodinu | default=0 | range=0 az neomezene, nad 0 kdyz se Feed provadi | status=pracovni | src=Jan 2026-12-14 R5-04 (jako Eat); referencni vlk 30 je pracovni | code=ActivitiesConfiguration.cs:FeedEffectPointsPerGameHour`
- nový: `PAR.M06.feed_continuation_cost_factor | unit=podil 0 az 1 | default=0 pro Feed, 1 pro ostatni cinnosti | range=0 az 1 | status=navrh | src=Jan 2026-12-14 R5-15 C; hodnota 0 je navrh | code=ActivityDefinition.cs:ContinuationCostFactor`
- nový: `PAR.M06.feed_resume_stomach_fraction | unit=podil 0 az 1 | default=0.25 | range=0 az 1 | status=pracovni | src=plan rezu 5 R5-18 | code=DecisionParameters.cs:FeedResumeStomachFraction` (soubor ověřit v 5A)
- upravit: `PAR.M03.stomach_capacity` (ř. 94): src „zásobník trávení zaveden v řezu 5 M06, Jan 14. 12. 2026, R5-09 B“, status zůstává navrh (R5-21); upravit i větu v M03 ř. 5 a 28 (vyziva v první verzi bez zásobníku a bez hodnoty).
- upravit poznámku k `PAR.M06.hunt_pause_s` (ř. 123): pauza po úlovku **odstraněna v řezu 5** (DEV.128 vyřešeno), pauza platí jen po vzdání honu.
- `PAR.M06.feeding_activity_level`: src doplnit „platí i pro krmení z mrtvoly“.
- Při R5-17 A navíc `PAR.M03.digestion_rate_kj_per_game_hour` (`code=SpeciesNutrition.cs`); při R5-17 B (doporučení) nový PAR není, rychlost je odvozená z `PAR.M03` denní energie.

PAR M14 (`M14_korist.md` S5, skript je nekontroluje, `code=none`, žijí ve světě): `carcass_lifetime_s` podle R5-06 (status navrh nebo pracovni); **nové (pach, sekce 5.8, R5-22):** `carcass_smell_start_m` 10, `carcass_smell_growth_m_per_game_hour` 5, `carcass_smell_max_m` 150, vše `status=pracovni`, `src=Jan 2026-12-14 (pach roste se stářím, záměr); hodnoty plan rezu 5`; `freshness_start`, `spoilage_rate` beze změny (OPEN.38 odloženo). Testovací data mrtvoly (hmota, energie) nejsou PAR, jsou to data stubu světa.

### 7.2 Pracovní hodnoty (ODHAD, ne rozhodnutí)

- `FeedEffectPointsPerGameHour` referenčního vlka **30 bodů hladu za herní hodinu** (stejně jako Drink vlka, jelen Eat 20); při 7,70 bodu na kg je to 3,9 kg za hodinu, hlad 80 → 0 za 2,7 herní hodiny, tedy **1 600 tiků**. Předchozí hodnota 5 kg/h je zrušena (R5-04 B).
- Energie masa mrtvoly ve stubu **502 kJ na 100 g** (zdroj: `ZADANI_KOD_M03.md` ř. 287, „1 kg zvěřiny 502 kJ / 100 g = 5 020 kJ“).
- Jedlá hmota mrtvoly referenčního jelena ve stubu **60 kg** (laň 63 až 240 kg v `ReferenceCreatures.DeerAnatomy`). Podíl jedlé hmoty je **vymyšlený**: `PAR.M14.yield_mass_fraction` má ve specifikaci `default=neurceno`, 60 kg je jen pracovní testovací hodnota.
- Přepočet (OVĚŘENO z kódu a experimentem): vlk 16 300 kJ za den, hlad 25 bodů za den (96 herních hodin z 0 na 100), 1 kg při 502 kJ / 100 g = 5 020 kJ = **7,70 bodu hladu**; 100 bodů = 13 kg = asi 65 200 kJ; plný zásobník 27 600 kJ = 5,5 kg = asi **42 bodů**. Mrtvola 60 kg nasytí asi 4,6 vlka od hladu 100 nebo víc od nižšího hladu, převzetí má co převzít.
- Zásobník (PRACOVNÍ, ODHAD): rychlost trávení vlka při R5-17 A 2 300 kJ za herní hodinu (prázdný za 12 h, použito v experimentu), při R5-17 B 679 kJ za herní hodinu (prázdný za 40,6 h); `FeedResumeStomachFraction` 0,25 (hodnota 0,05 způsobila blikání, ověřeno; 0,25 není měřeno).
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
- **Kažení a čerstvost** (OPEN.38, `TickDecay`, `CarcassSpoiled`, v1=později); pach jako data viz 5.8, jeho vliv na kažení ne.
- **Zásobník trávení pro Eat a další druhy potravy** (R5-19), kalibrace kapacit a rychlosti trávení (R5-17, R5-21).
- **Dieta** u Feed i Eat (odklad Jana z řezu 2).
- **Sdílení, spory a hierarchie u mrtvoly, smečka** (OPEN.01, po v1); v1 jen
  nezávislí osamělí vlci bez výlučnosti (R5-07).
- **Hledání zdrojů touláním a smysly + paměť míst, po řezu 6, rozhodnuto Janem 14. 12. 2026.** Zdroje se mají hledat touláním a smysly (zrak, sluch, čich) a M08 si pamatuje jen nalezená místa, bez záruky, že tam zdroj příště bude. Dnešní `TryGetNearestResource` je vševědoucí zkratka, která **zůstává i pro mrtvolu v řezu 5** (Feed ji hledá jako Eat jídlo, OPEN.16 C). Navazují činnosti ACT.SeekFood a ACT.SeekWater s WF.SeekFood (v1=později; `M06_rozhodovani_cinnosti.md` ř. 247, 284, 380, `KONCEPT_ORGANISMU.md` ř. 98). Sem patří i **použití pachu mrtvoly při hledání** (efektivní dosah čichu `EffectiveSmellRadius`, mrchožrouti, vnímání mrtvoly jako podnět M04); v řezu 5 jsou k dispozici jen data pachu (5.8).
- **Výměna informací ve skupině (záměr, Jan 14. 12. 2026):** organismy ve skupině budou mít informace (kde je potrava, kde voda, co je nebezpečné) jako **výsledek cílené výměny**, tedy záměrné činnosti mezi organismy, ne automatického sdílení. Navazuje na paměť míst (M08) a sociální vazby (M09), patří k řezu hledání a paměti zdrojů po řezu 6. Zapsáno jen jako záměr, nic se nenavrhuje a řez 5 se ho nedotýká.
- **Spotřeba Food a Water ve světě** (Eat a Drink dál nespotřebovávají zdroj).
- **Rozklad na části a materiály** (`part_potential`, Resources).
- **Události `CarcassCreated`/`CarcassDepleted` jako veřejné události rozhodování**
  (INT.44, INT.45): mrtvola se pozná dotazem na zdroj v přepočtu, konec krmení
  nese `CompletionReason` (ODCHYLKA, sekce 11).
- **Kalibrace úspěšnosti lovu a délky krmení** (po řezu 6).
- **O4-10** (držené Escape a Rest v `NotifyEvent`) trvá.

## 9. Rozdělení a pořadí commitů

NÁVRH R5-01: **jedna větev `m06-rez-5`** (workflow Jana 12. 12. 2026), uvnitř tři
fáze, každá samostatně zelená. Audit je nezávislý a proběhne na téže větvi
po 5C (s mezi-auditem po 5A a volitelně po 5B, R5-01).

### 9.1 Fáze 5A: kontrakty, jádro krmení, skóre, konec pauzy

1. `WorldQuery.cs`: `ResourceKind.Carcass`, vlastnosti `WorldResourceInfo` (včetně `SmellOutputRadiusM`, jen data),
   `IWorldCarcassAccess`; stub světa (`AddCarcass`, `TryReportKill`, `ConsumeCarcass`,
   stáří a pach mrtvoly, počítadla volání, doba trvání jako parametr stubu); testy validace
   `init`, růstu pachu a stubu.
2. `ActivitiesConfiguration.FeedEffectPointsPerGameHour` + validace + řádek PAR v S5
   (ve stejném commitu, jinak `kontrola_shody.py` padá); `ActivityDefinition.ContinuationCostFactor` + řádek PAR, úprava `ComputeScore` (5.6) s testem, že ostatní činnosti mají skóre beze změny.
3. Katalog Feed s `Carcass`, sestavování Feed, test kapacity 16 kořistí.
4. `ActivitiesModule`: konstruktor, `OptionalDependencies` + `vyziva`,
   validace složení (R5-12), `StepFeed` podle sekce 6.1 **bez zásobníku** (hlad přes stávající převod M03 a nová čistá funkce `HungerPointsPerKg`), `ProgressFor` Feed (K-04: `1 − Hunger / 100` jako u Eat).
5. `CompletionReason.Sated`, `CarcassDepleted`.
6. **DEV.128:** `CompleteHuntCaught` bez pauzy, s `TryReportKill`; přepis testu
   `HuntCatchTemporaryPause` (sekce 10.3); M06 S5 poznámka, M06 S6 krok
   ulovek, DEV.128 doplnit o „vyřešeno v řezu 5, commit ...“ (záznam se nemaže).
7. Řádky TR.Feed.01 až 03 v `WorkflowTransitions` (tabulka 53 řádků).
8. Úprava dotčených testů 4A a 4B a `ReferenceCreatures` (sekce 10.3), vyšetření 2 chyb integračního testu 4B (příčina neověřena).

### 9.2 Fáze 5B: zásobník trávení (R5-09 B)

1. `IVyziva` + členy, `VyzivaModule` stav, líné trávení, `OwnedValues`, Export/Import (R5-20), V1 M03, testy modulu (příjem do kapacity, trávení v čase, determinismus, Export/Import).
2. `CompletionReason.StomachFull`, `RejectionReason.StomachFull` (návrh), `DecisionParameters.FeedResumeStomachFraction` + PAR, `DecisionModule` + volitelné `IVyziva`, přípustnost Feed (hystereze R5-18).
3. `StepFeed` přechází z převodu M03 na `Ingest`; test blikání (Feed/Idle) při plném žaludku a návratu volného místa.
4. Alokační a výkonový test s trávením; změna `ZASADY_API.md` pro `IVyziva`.

### 9.3 Fáze 5C: scénáře, graf, dokumentace

1. SCN.10, SCN.11 a SCN.12 (sekce 10.2), integrační test se skutečným vnímáním lovce.
2. Generátor: graf vlka + WF.Feed (36 přechodů), přegenerovat `.mmd`;
   `kontrola_shody.py` pro WF.Feed + nová mutace self-testu (chybějící řádek
   TR.Feed.02 v X8), tedy 15 mutací.
3. Alokační a výkonový test krmení.
4. DEV záznamy (sekce 11), `ZASADY_API.md`, M06 S6 WF.Feed (implementační
   poznámka), M14 S5 a S10 poznámka o vlastníku mrtvoly a pachu, M03 poznámky o zásobníku, README diagramů,
   sekce „Stav po auditu“ v tomto plánu.

### 9.4 Pravidla práce na větvi

Klon `/workspace/audit-3a-clone`; malé commity; po každém commitu build
a testy; `kontrola_shody.py` a `--self-test` po každé změně katalogu, PAR nebo
grafu; fingerprinty a goldeny se nemění (v repu nejsou pevné hashe logu,
OVĚŘENO grepem, determinismus se ověřuje porovnáním dvou běhů); žádné
GitHub Actions; větev se pushuje, merge do `main` až po auditu a souhlasu Jana.

## 10. Testy a kritéria

### 10.1 Jednotkové testy 5A a 5B

- Kontrakt: `WorldResourceInfo` odmítne NaN, nekonečno a zápor v obou nových
  vlastnostech; `ResourceKind.Carcass` je poslední hodnota (Food 0, Water 1).
- Stub: `TryReportKill` odebere entitu a vytvoří mrtvolu na její poloze,
  podruhé vrátí false; `ConsumeCarcass` nikdy nevrátí víc než zbytek ani zápor,
  hmota se zachová (součet).
- Konfigurace: `FeedEffectPointsPerGameHour` záporné, NaN, 0 při prováděném Feed
  odmítnuto; výchozí 0; `ContinuationCostFactor` mimo 0 až 1 odmítnut.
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

- **Skóre Feed (R5-15 C):** v reálné smyčce (rozhodování každý tik, krok, potřeby) vlk s hladem 40 u mrtvoly skončí `Sated` při hladu 0 (ne Idle při hladu asi 25); s `ContinuationCostFactor` 1 skončí přerušením (regresní důkaz K-01); hlad 20 Feed nezačne; činnosti s faktorem 1 mají skóre i hash beze změny; žízeň a útěk běžící Feed přeruší, po útěku se Feed vrátí; Rest při vyčerpání vyhraje.
- **Vazba body a hmota (R5-04 B):** za tik se sníží hlad o `min(body za hodinu · Δ / 600, hlad)` a hmota mrtvoly o `body / HungerPointsPerKg(E)`; dva krmící snědí v součtu nejvýše výchozí hmotu; mrtvola s energií 0 hmota ubývá a hlad ne (dovoleno, krmení skončí vyčerpáním).
- **Zásobník (R5-09 B, fáze 5B):** příjem omezený volným místem; trávení v čase uvolní místo přesně podle rychlosti; hlad 100 vede k `StomachFull` a nenulovému hladu; nový Feed až při volném místu ≥ `FeedResumeStomachFraction` (žádné blikání Feed/Idle); běžící Feed pokračuje při volném místu > 0; Export/Import uprostřed krmení zachová obsah a tik; Eat je beze změny (hashe řezu 3); 0 B v ustáleném kroku krmení s trávením.
- **Pach (data, 5.8):** viz sekce 5.8; organismus pach nečte, test zkratky (mrtvola 500 m daleko se pořád najde).

### 10.2 Scénáře 5C (SCN.12 v 5B)

- **SCN.10 vlk a jelen: úlovek, mrtvola, krmení.** Skutečné `DecisionModule`,
  `ActivitiesModule`, `MovementModule`, `PotrebyModule`, `VyzivaModule` vlka
  a `PerceptionModule` vlka, jelen jako v SCN.08. Očekávání: `Caught`, mrtvola
  na místě jelena, Feed bez prodlevy kadence, TR.Feed.01 až 03, hlad z 80 na 0
  krmením (ne úlovkem), hmota mrtvoly klesne přesně o snědené, konec `Sated`;
  po nasycení s druhým vnímaným jelenem Hunt nevzniká (skóre Hunt ≤ 0, práh proti Idle; samotný spouštěč je nesplněn jen při hladu přesně 0), ne kvůli pauze. Hash logů ze dvou běhů stejný.
- **K-01 vyřešeno rozhodnutím R5-15 C (sekce 5.6):** s upraveným skórem Feed krmení v běžící smyčce končí `Sated` při hladu 0 (OVĚŘENO prototypem pro hlad do asi 42, výš končí `StomachFull`). SCN.10 proto startuje s hladem v rozsahu jednoho zásobníku (např. 40) nebo očekává `StomachFull`; hlad 80 → 0 jedním krmením po zavedení zásobníku neplatí.
- **SCN.11 převzetí mrtvoly.** Vlk A se krmí, člověk z blacklistu (`clovek`,
  referenční data O4-13) ho vyžene útěkem; hladový vlk B (bez lovu) zvolí Feed na
  tutéž mrtvolu a dojí ji (`CarcassDepleted`); vlk A po útěku už mrtvolu nemá
  (`MissingMeans`). Druhá varianta: doba trvání mrtvoly vyprší dřív, než vlk B
  dorazí = `TargetLost`. Součet snědeného A + B = výchozí hmota.
- **SCN.12 plný zásobník (5B).** Hladový vlk (hlad 100) se krmí do plného zásobníku, skončí `StomachFull`, hlad zůstane nenulový, vlk nezačne znovu krmit, dokud trávení neuvolní `FeedResumeStomachFraction` kapacity; po návratu volného místa se vrátí k mrtvolce (pokud existuje).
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

**Ověřeno prototypem (sekce 0.3):** po odstranění pauzy a přidání Feed do prototypu selhaly 3 očekávané testy (`HuntCatchTemporaryPause`, SCN.08 dvakrát) a 2 aserce integračního testu 4B „NotifyEvent(Detected) držený lov neshodí ani znovu nezvolí“ (zpoždění 0 a 30); příčina druhých dvou **není ověřena** (podezření: po úlovku už není pauza a lovec zvolí jiný záměr), vyšetřit v 5A. Testy Eat, Drink, Rest a Escape prototyp neovlivnil. Změna `IVyziva` ve fázi 5B: doplnit každou testovací implementaci `IVyziva` (grep v 5B).

Testy, které musí zůstat beze změny: SCN.01 až SCN.07, SCN.09 (kromě složení
rigu), všechny testy jelena, `ActivitiesTests.Audit3B.cs`.

### 10.4 Odhad rozsahu (ODHAD)

Zhruba 45 až 70 nových asercí (z 1 531 na asi 1 610 až 1 650), 15 až 20 upravených testovacích míst (kontrola plánu, K-03: původně 8 až 12), 1 nový veřejný typ, 3 nové parametry (`FeedEffectPointsPerGameHour`, `ContinuationCostFactor`, `FeedResumeStomachFraction`), 4 nové členy `IVyziva`,
3 řádky přechodů, asi 3 nové řádky PAR M06 a 1 upravený M03 (a 3 řádky M14 mimo kontrolu), 4 až 6 DEV záznamů.

### 10.5 Akceptační kritéria (definice hotovosti)

1. Všechny testy procházejí lokálně, včetně SCN.10, SCN.11, SCN.12 a upravených
   testů; report vyjmenuje každý změněný stávající test a důvod.
2. `TODO(řez 5)` v kódu není (`grep -rn "TODO(řez 5)" cs/` prázdné); po úlovku
   neplatí `HuntPaused`; DEV.128 je označený jako vyřešený, M06 S5 a S6 jsou
   aktualizované; pauza po vzdání honu dál 3 000 tiků.
3. Hlad klesá jen krmením (R5-04 B): v tiku úlovku beze změny, při krmení o body za herní
   hodinu podle `FeedEffectPointsPerGameHour`; hmota mrtvoly klesá o `body / HungerPointsPerKg`;
   součet snědeného ≤ výchozí hmota.
4. Krmení u mrtvoly v reálné smyčce skončí `Sated` při hladu 0 (R5-15 C), pokud se vejde do zásobníku, jinak `StomachFull`; bez blikání Feed/Idle; žízeň, útěk a vynucený odpočinek krmení přeruší; skóre a hashe činností s faktorem 1 beze změny.
5. Mrtvola přetrvává po přerušení krmení a jiný tvor s Feed ji převezme.
6. Zásobník trávení (R5-09 B) funguje podle rozhodnutí Jana k R5-16 až R5-21; Export/Import zachová stav; Eat podle R5-19.
7. `SmellOutputRadiusM` je ve světě (stub) a roste se stářím podle PAR; organismus ho nečte a hledání zdrojů zůstává zkratkou (regresní test).
8. Ustálený krok krmení (i s trávením) 0 B se sinkem i bez; tik 1 000 entit s krmením
   i s lovem pod 2,5 ms; stávající alokační testy 0 B.
9. `kontrola_shody.py` exit 0 (tabulka 53 řádků, PAR počet podle nových řádků, grafy podle
   generátoru), `--self-test` exit 0 s 15 mutacemi; `.mmd` se ručně neupravují.
10. Povrch 118 veřejných typů odpovídá `ZASADY_API.md` včetně změny `IVyziva`; jediné varování buildu CS8509.
11. DEV záznamy sekce 11 v X12; plán má sekci stavu po auditu.
12. Žádný `System.Random` ani hod v krmení; determinismus hashem logu dvou běhů.
13. Merge do `main` až po nezávislém auditu a souhlasu Jana.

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
6. **Zásobník trávení zaveden v řezu 5** (R5-09 B, Jan 14. 12. 2026) proti M03 v1 „bez zásobníku“ (`M03_potreby_vyziva.md` ř. 5, 28, 94) a `ZADANI_KOD_M03.md` ř. 226; `vyziva` nově vlastní 2 klíče stavu, rozšíření V1 M03, změna `IVyziva`.
7. **Převzetí bez výlučnosti** podle R5-07 (spec převzetí popisuje po přerušení prvního vlka, souběh neřeší).
8. **TR.Feed.03 a přerušení** (kontrola plánu, K-10): X8 má v podmínce TR.Feed.03 „nasycení nebo mrtvola spotřebována nebo přerušeno“; plán vede přerušení (L1, L2, L3) stávající cestou rozhodování (výstupní přechod TR.Prehled.20 a spol.), do `ST.Feed.Done` jde jen `Sated` a `CarcassDepleted`.
9. **`ConsumeCarcass` ořezává, `ConsumePart` hlásí chybu** (M14.OP.ConsumePart: „mass je vetsi nez zbytek“ je chyba): řez 5 vrací skutečně odebranou hmotu místo chyby (K-10).
10. **Jednotka Feed** je body hladu za herní hodinu jako Eat a Drink (R5-04 B, Jan 14. 12. 2026); původní K-14 (kg za hodinu) je tím uzavřeno.

11. **Vševědoucí hledání zdroje** (`TryGetNearestResource` bez dosahu vnímání) proti principu hledání touláním a smysly s pamětí míst: zkratka zůstává i pro mrtvolu; hledání a paměť až po řezu 6 (Jan 14. 12. 2026), ACT.SeekFood a ACT.SeekWater jsou v1=později. Poznámka v DEV, ne oprava.
12. **Skóre Feed** s `ContinuationCostFactor` (R5-15 C): rozšíření vzorce skóre M06 o činnost-specifický faktor pokračování; doplnit poznámku k RULE.M06 skóre.
13. **Pach mrtvoly jako data světa** (Jan 14. 12. 2026): M14 pach jen navrhuje (`CarcassFreshness`, `SpoilageRate`, pach); řez 5 přidává růst výstupního rádia pachu se stářím jako pracovní PAR M14, bez použití v organismu.

## 12. Rizika (checklist auditu plánu)

| Riziko | Kde | Opatření |
|---|---|---|
| Cyklus závislostí přes `vyziva` | 5.1 | `vyziva` závisí jen na `potreby`; test grafu modulů v 5A |
| Kapacita kandidátů: Feed vytlačený 15 kandidáty Hunt | 5.2 | Feed před Hunt v konfiguraci, test 16 kořistí |
| Hunt po úlovku na jinou kořist se podrží dřív, než vznikne mrtvola | 6.2, R5-03 | ohlášení usmrcení před `NotifyEvent`, test výběru Feed v tiku úlovku |
| Hlad sníží víc, než mrtvola dala (dva krmící) | 5.1 | `ConsumeCarcass` vrací skutečnou hmotu, hlad až z ní; test součtu |
| Jednotky: body za herní hodinu vs tiky, převod bodů na kg a kJ | 6.1, 7.2 | přepočet `delta / TicksPerGameHour` (600), `HungerPointsPerKg` z RULE.M03.EatConversion; test přesné hodnoty (7,70 bodu na kg při 502 kJ / 100 g) |
| Dvojí spotřeba v opakovaném kroku téhož tiku | 6.1 | stávající idempotence kroku; test |
| Rovnost `WorldResourceInfo` po přidání vlastností | 5.1 | výchozí 0; test, že Food a Water se porovnávají jako dřív |
| Podhodnocený dopad na testy | 10.3 | grep `ActivityIds.Hunt` (91 výskytů v 10 souborech), `DecisionConfiguration.Default` (7), `new ActivitiesModule(` (9) na začátku 5A, seznam do reportu |
| `kontrola_shody.py` padne na nový parametr bez PAR | 7.1 | parametr a řádek PAR v jednom commitu |
| Změna hashů a trace u testů s `Default` | R5-13 | doporučení ponechat `Default`; při A vyjmenovat změny |
| Feed nikdy nekončí, když hlad roste rychleji než příjem | 6.1 | validace > 0; 30 bodů za hodinu ≫ růst hladu 1,04 bodu za hodinu; konec i plným zásobníkem nebo vyčerpáním; test |
| Mrtvola s energií 0 nebo extrémní hmotou | 6.3 | validace `init`, test |
| Ztráta stavu mrtvoly při uložení | 5.4 | stav světa, mimo organismus; vyjmenovat v ZASADY_API |
| Skóre Feed s faktorem 0 zvýhodní běžící Feed proti čerstvým kandidátům | 5.6 | jen Feed má 0, ostatní 1; test skóre a trace; hodnoty mezi 0 a 1 neměřeny |
| Blikání Feed/Idle při plném zásobníku | 5.7, R5-18 | hystereze `FeedResumeStomachFraction` (0,05 ověřeně bliká, 0,25 neměřeno); test |
| Hlad nad asi 42 bodů se jedním krmením nenasytí | 5.7 | důsledek kapacity (návrh) a růstu hladu; Jan to musí vědět před schválením R5-18, R5-21 |
| Změna `IVyziva` rozbije další implementace | 5.5 | grep implementací v 5B, doplnit testovací |
| `vyziva` začne vlastnit stav (dnes nevlastní nic) | 5.4 | nové klíče, Export/Import, V1 M03, DEV; žádný mrtvý klíč |
| Pach jako mrtvá data | 5.8 | zamýšleně jen data; stub ho plní, testy ověřují růst a strop; použití po řezu 6, jinak odstranit |
| Řez 6 musí posunout vznik mrtvoly za boj | 8 | `TryReportKill` zůstává v `ulovek`, který je za `boj_vysl` |

## 13. Otevřené body (bez nutnosti rozhodnutí před kódem)

- **O5-01** Postup krmení (`GetProgress`): návrh `1 − Hunger / 100` jako u Eat (kontrola plánu, K-04: hlad na začátku záměru by vyžadoval nový stav); mimo log a hash, lze změnit bez dopadu.
- **O5-02** Revalidace mrtvoly při přesunu přes „nejbližší zdroj druhu“
  (vzor Eat) může při dvou mrtvolách blízko sebe hlásit falešnou ztrátu
  cíle; v řezu 5 přijatelné, dotaz podle id až s produkčním světem.
- **O5-03** Jiný lovec, kterému kořist usmrtil soused, se vzdá s pauzou
  3 000 tiků (R4-09, O4-04); krmení pauza neblokuje. Změna až s M12.
- **O5-04** Vnímání mrtvoly a mrchožrouti (jelen mrtvolu ignoruje, protože nemá Feed).
- **O5-06** Nalezení jiné mrtvoly se starším (větším) pachem: v řezu 5 se pach nepoužívá, otázka „nejbližší nebo nejlépe cítěná mrtvola“ patří k hledání po řezu 6.
- **O5-07** Umístění `FeedResumeStomachFraction` (`DecisionParameters` nebo jinde) a jméno `RejectionReason.StomachFull` ověřit při 5B.
- **O5-05** Hmota a energie mrtvoly podle druhu a hmotnosti těla
  (`yield_mass_fraction`, Resources) jsou ve stubu pevné.

## 14. Stav po auditu

Doplní se po skeptickém auditu větve `m06-rez-5`.

## 15. Návrhy k rozhodnutí Jana (R5-01 až R5-15, nově R5-16 až R5-22; rozhodnuté 14. 12. 2026 jsou označeny)

Každý návrh: varianty, doporučení, zdůvodnění. Bez rozhodnutí se kód nezačíná.

| ID | Otázka | Varianty | Doporučení a zdůvodnění |
|---|---|---|---|
| R5-01 | Jak řez rozdělit | A jedna větev `m06-rez-5`, fáze 5A, 5B a 5C, jeden audit na konci; B totéž s mezi-auditem po 5A (a volitelně po 5B); C samostatné větve s mergem mezi | **B**: workflow Jana je jedna větev na řez; mezi-audit po 5A chytí chyby kontraktu světa dřív, než na něm stojí scénáře, a nevyžaduje merge navíc |
| R5-02 | Kde žije mrtvola a jak se ubírá hmota | A svět za úzkým rozhraním `IWorldCarcassAccess` (+1 typ); B modul M14 `korist` v organismu už teď (potřebuje i M12 smrt a volání mezi organismy); C zápis přes `ActivityStepResult`, svět ho uplatní po kroku | **A**: nejmenší povrch, hmota se ubere dřív, než klesne hlad (zachování hmoty i se dvěma krmícími); B je správný cíl, ale bez M12 a orchestrace mezi organismy je to velký krok navíc; C dovolí sníst víc, než mrtvola má |
| R5-03 | Kdo a kdy vytvoří mrtvolu | A lovec ohlásí usmrcení světu v kroku `ulovek` před přepočtem; B svět pozná `Caught` až po kroku a mrtvolu vytvoří sám | **A**: při B přepočet v tiku úlovku mrtvolu ještě nevidí; vidí-li lovec jinou kořist, zvolí Hunt, který se po prvním kroku podrží, a krmení se odloží o celý další lov (bez pauzy reálné riziko) |
| R5-04 | Jak krmení snižuje hlad | A podle snědené hmoty a energie přes `IVyziva.Eat` (RULE.M03.EatConversion); B body hladu za herní hodinu jako Eat a hmotu dopočítat | **A**: spec (M14 ConsumePart, SCN.WD.11 M03.OP.Eat) i zachování hmoty počítají s hmotou; převzetí jiným vlkem dává smysl jen, když hmota ubývá; B by měl dvě nezávislé sazby |
| R5-05 | Rychlost krmení | `FeedEffectPointsPerGameHour` pracovně 30 bodů za herní hodinu (= 3,9 kg za hodinu, hlad 40 → 0 asi 800 tiků, hlad 80 → 0 asi 1 600 tiků); jiná hodnota | **30 jako PRACOVNÍ** hodnota referenčního vlka, kalibrace po řezu 6; výchozí v kódu 0 (neprovádí se) po vzoru Eat a Drink; původní 5 kg/h zrušeno rozhodnutím R5-04 B |
| R5-06 | Doba trvání mrtvoly (OPEN.19) | A pevná doba v herních hodinách (X11 doporučení); B do snědení; C do snědení nebo rozkladu podle počasí | **A**, hodnota jako parametr světa (stub), pracovně 48 herních hodin = 28 800 tiků; organismus jen správně reaguje na zmizení mrtvoly; kažení (OPEN.38) později |
| R5-07 | Převzetí jiným vlkem | A bez výlučnosti: kdo má Feed a hlad, krmí se, svět dělí hmotu v pořadí kroků; B výlučnost (zábor), druhý čeká; C převzetí až po odchodu prvního | **A**: v1 má nezávislé osamělé vlky bez sociální osy (OPEN.01 A); výlučnost a spory jsou sociální chování po v1; A pokrývá převzetí po přerušení i souběh |
| R5-08 | Kdy krmení končí nasycením | A hlad ≤ 0 (jako Eat); B práh sytosti jako parametr | **ROZHODNUTO Janem 14. 12. 2026: A** (díky R5-15 C dosažitelné, ověřeno prototypem); krmení může skončit dřív plným zásobníkem (`StomachFull`) nebo vyčerpáním mrtvoly |
| R5-09 | Zásobník trávení s mrtvolou (R-2026-12-05-10) | A odložit; **B zavést zásobník** (`StomachCapacityKJ` existuje); C jen strop jednoho krmení kapacitou | **ROZHODNUTO Janem 14. 12. 2026: B.** Plán sekce 5.7, fáze 5B; podrobnosti nerozhodnuté v R5-16 až R5-21 |
| R5-10 | Držet Feed proti přepočtu L3 | **A nedržet**; B držet jako Hunt | **ROZHODNUTO Janem 14. 12. 2026: A** (spolu s R5-15 C: nedržet, ale upravit skóre; žízeň a silnější potřeba přerušují, ověřeno) |
| R5-11 | Náhrada pauzy po úlovku | A odstranit bez náhrady, sytost plyne z poklesu hladu; B krátká pauza lovu po krmení | **A**: nízký hlad vypne Hunt i Feed přes skóre ≤ 0 (práh proti Idle; samotný spouštěč je nesplněn jen při hladu přesně 0, K-09), pauza by byla druhá, nesledovaná brzda; DEV.128 se uzavře čistě |
| R5-12 | Validace složení | A Hunt v konfiguraci rozhodování vyžaduje Feed a prováděný Hunt vyžaduje `IWorldCarcassAccess`, prováděný Feed vyžaduje svět, zápisovou službu, `IVyziva` (jejíž `Needs` je tatáž instance jako `Decision.Needs`, jinak by hlad klesal v jiném modulu, než ho krok čte; K-06) a pohyb; B jen Feed, Hunt bez Feed dovolit | **A**: bez pauzy by lovec bez Feed zabíjel opakovaně a hlad by neklesal; chyba při konstrukci, ne za běhu (vzor řezů 3 a 4); cena je úprava rigů a validačních testů 4A (sekce 10.3) |
| R5-13 | Přidat Feed do `DecisionConfiguration.Default` | A přidat (Default obsahuje Hunt, s R5-12 A by s prováděním jinak neprošel); B nepřidat, Default zůstane jen pro rozhodování bez provádění lovu | **B**: Default s prováděnými činnostmi dnes žádný test nesestavuje (OVĚŘENO: `new ActivitiesModule(` s konfigurací jen v rizích 4A, 4B a `ActivitiesTests.cs`); A mění trace testů s Default bez užitku. Doplnit XML dokumentaci, že Default s prováděným Hunt neprojde validací |
| R5-14 | Rozsah dokumentace spec v řezu 5 | A jen DEV záznamy a poznámky v M06, M14, X8 beze změny; B rovnou upravit X8 přehled (ST.Prehled.Feed) a M14 S2/S4 | **A**: spec se nemění potichu (ZASADY_API 8); návrh úpravy X8 a M14 se předloží Janovi zvlášť po auditu |
| R5-15 (doplnil kontrolor) | Jak krmení končí a zda se Feed drží proti přepočtu L3 (K-01) | A nedržet, skóre beze změny; B držet jako Hunt; **C jiné skóre Feed** | **ROZHODNUTO Janem 14. 12. 2026: C** (Feed se nedrží, skóre se upraví, aby krmení vydrželo do hladu 0). Konkrétní úprava (`ContinuationCostFactor`, Feed 0, sekce 5.6) je NÁVRH ověřený experimentem; Jan potvrdí konkrétní vzorec a hodnotu 0 |

| R5-16 | Vztah zásobníku k hladu (nově, k R5-09 B) | A hlad klesá hned při požití, zásobník je strop příjmu a trávením se uvolňuje místo (prototyp); B hlad klesá postupně podle trávení (krmení naplní žaludek, hlad klesá dál po konci krmení); C hybrid (část hned, zbytek trávením) | **A**: souhlasí s rozhodnutím „jídlo snižuje hlad okamžitě“ (R-2026-12-05-10), s R5-04 B (body za hodinu jako Eat) a s R5-15 C (krmení do hladu 0); u B by hlad 0 při krmení nebyl dosažitelný |
| R5-17 | Rychlost trávení | A parametr druhu v kJ za herní hodinu (vlk pracovně 2 300 = prázdný za 12 h, ODHAD bez zdroje, použito v experimentu); B odvodit z `DailyEnergyNeedKJ / 24` (vlk 679 kJ za hodinu, prázdný za 40,6 h, plný zásobník asi 42 bodů hladu = asi 1,7 dne růstu hladu); C jedna globální hodnota | **B**: bez nových dat pro jelena, zajíce, člověka a skřeta (hodnoty by se vymýšlely), energeticky konzistentní; A jen chce-li Jan druhové rozdíly. Experiment běžel s A, B je pomalejší, kvalitativní závěry (strop zásobníkem) platí, číselně neověřeno |
| R5-18 | Chování při plném žaludku | A konec `StomachFull`, nový Feed až při volném místu ≥ `FeedResumeStomachFraction` (pracovně 0,25), běžící jen při volném místu > 0; B bez hystereze (ověřeno: při 5 % Feed a Idle blikají po asi 80 tiků); C zásobník Feed nebrzdí, jen ořízne příjem | **A**. Jan má vědět o důsledku: hlad nad asi 42 bodů (27 600 kJ ≈ 5,5 kg) se jedním krmením nenasytí (z hladu 100 asi na 43) |
| R5-19 | Dopad na Eat a jelena | A zásobník jen pro Feed, Eat dál okamžitý (hashe řezu 3 beze změny); B zásobník i pro Eat (laň 4 500 kJ, mění testy a hashe Eat, kapacity jsou návrh) | **A**: B až po potvrzení kapacit a kalibraci; rozpor s větou M03 „příjem snižuje hlad hned“ řeší DEV |
| R5-20 | Vlastník a uložení stavu | A `vyziva` drží `stomach_contents_kj` a `stomach_updated_tick`, trávení líně (kadence OnEvent, 0 B); B stav v `potreby`; C trávení každý tik v Update | **A**: `vyziva` dnes nevlastní žádnou hodnotu, přibydou 2 klíče, Export/Import a rozšíření V1 M03 (DEV); C by změnilo kadenci a výkon |
| R5-21 | Kapacity druhů | A potvrdit stávající hodnoty `PAR.M03.stomach_capacity` jako pracovní (laň 4 500, zajíc 800, vlk 27 600, člověk 6 000, skřet 5 000 kJ); B potvrdit jen vlka | **A pracovně**: v řezu 5 Feed používá jen vlk, ostatní hodnoty zůstávají; `ZADANI_KOD_M03.md` ř. 226 je překonáno R5-09 B |
| R5-22 | Průběh a hodnoty pachu mrtvoly (jen data, Jan 14. 12. 2026) | A lineárně od počátku se stropem (10 m, +5 m za herní hodinu, strop 150 m); B lineárně bez stropu; C nasycení (rychlý růst, pak zpomalení); D prodleva (čerstvá nevoní, růst od hodiny X); hodnoty vždy PRACOVNÍ | **A**: nejjednodušší, čistá aritmetika bez alokace, počátek jako živá laň (10 m), strop brání neomezenému dosahu; kažení (OPEN.38) může křivku později nahradit. Použití pachu při hledání se v řezu 5 neřeší (sekce 8) |

## 16. Kontrola plánu (nezávislý skeptický recenzent, 14. 12. 2026)

*Poznámka k revizi: sekce 16 popisuje plán před rozhodnutími Jana z 14. 12. 2026 (sekce 0). Nález K-01 je vyřešen rozhodnutím R5-15 C, K-14 rozhodnutím R5-04 B; stanoviska k R5-04, R5-05, R5-08, R5-09, R5-10 níže jsou překonána sekcí 15.*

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
