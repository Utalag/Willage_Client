# Plán řezu 5 M06: krmení (WF.Feed), mrtvola a konec dočasné pauzy po úlovku

Stav: **revidovaný návrh k schválení Janem** (revize 14. 12. 2026 po rozhodnutích Jana, sekce 0 a 18; druhá revize po kontrole 8ea2dcb, sekce 17). Plán leží na větvi
`m06-rez-5` (z `main` `c2feb9d`) jako první commit podle
workflow řezů (plán, pak kód, pak skeptický audit a opravy na téže větvi,
merge `--no-ff` jen se souhlasem Jana). Kód se nepíše, dokud Jan nepotvrdí otevřené návrhy v sekci 15 (otevřené R5-20, R5-22, R5-27 až R5-30) nebo jejich doporučení; rozhodnuté body jsou v sekci 0. Nezávislá kontrola plánu je v sekci 16 (nálezy K-01 až K-14), kontrola revize `d8c0f10` v sekci 17 (nálezy N-01 až N-14).

Značení původu tvrzení (stejné jako v plánech řezů 3 a 4):

- **ROZHODNUTO**: rozhodnutí Jana se zdrojem, plán ho znovu neotevírá.
- **OVĚŘENO**: přečteno v repu nebo spuštěno na `main` `c2feb9d` 14. 12. 2026.
- **PRACOVNÍ**: pracovní hodnota ke kalibraci, není rozhodnutí.
- **NÁVRH**: návrh k rozhodnutí Jana, číslovaný R5-01 až R5-30 (sekce 15),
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

### 0.4 Druhá revize po rozhodnutích Jana a po kontrole 8ea2dcb (14. 12. 2026)

Jan rozhodl o modelu žaludku (stupnice hladu 0 až 100 jednotná, žaludek 0 až 50, 1 bod žaludku = 2 body hladu, kapacita z dat druhu, energie potravy určuje kg na bod), o konci krmení (hlad 0, plný žaludek, vyčerpaná mrtvola; R5-24 A), o Eat přes žaludek (R5-19 B), o obecné brzdě lovu a krmení plným žaludkem (R5-25 A) a o pracovních kapacitách; DQ-1 se neposílá (sekce 3.1 body 15 až 20). Plán je přepsán v sekcích 5.4, 5.5, 5.7, 6.1, 6.3, 7.1, 9.2, 10.1, 10.3, 10.5, 11, 12 a 15; nová sekce 18 obsahuje srovnání modelu, experiment, dispozice nálezů N-01 až N-14 a nové otázky **R5-27 až R5-30** (rychlost trávení, faktor Eat, práh hystereze, `EatConversion`). Nové otázky nejsou schváleny, čekají na Jana.

### 0.5 Třetí revize: kontrola 32e4b01 a vyvážení energie (14. 12. 2026)

Kontrola 32e4b01 (sekce 17.6, nálezy M-01 až M-11) je zapracována v sekci 19. Jan požaduje, aby se energie srovnala (R5-30); sekce 15.2 obsahuje varianty A až E s tabulkami pro vlka, jelena, zajíce, člověka a skřeta a s dopadem na řez 3, M03 a převody; doporučení A čeká na rozhodnutí Jana. R5-20, R5-22, R5-27, R5-28 a R5-29 zůstávají otevřené beze změny.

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

15. **Stupnice hladu je 0 až 100 a jednotná pro všechny druhy; žaludek má normalizovanou stupnici 0 až 50** (Jan 14. 12. 2026). Skutečnou velikost (kapacitu v kJ) určuje konfigurace druhu. 1 bod žaludku = 2 body hladu, plný žaludek = 100 bodů hladu. Hlad se k obsahu žaludku nepočítá 1:1 a může růst i s prázdným žaludkem. Energie potravy určuje, kolik kg odpovídá bodu žaludku (ne nový parametr druhu). Nahrazuje varianty R5-23 (sekce 18.2).
16. **Krmení končí při hladu 0 (hlad nejde do mínusu), plným žaludkem nebo vyčerpanou mrtvolou** (Jan 14. 12. 2026, R5-24 A); R5-08 a R5-15 C včetně faktoru pokračování pro Feed platí.
17. **Stejný žaludek a převod platí pro všechno jídlo, tedy i pro Eat** (Jan 14. 12. 2026, R5-19 B).
18. **Plný žaludek vyřadí lov i krmení obecným příznakem v katalogu** (Jan 14. 12. 2026, R5-25 A), ne vlčí výjimkou.
19. **Kapacity druhů jsou pracovní hodnoty; DQ-1 na Willage-source se zatím neposílá** (Jan 14. 12. 2026).
20. **Obecné pravidlo (Jan 14. 12. 2026): vlk je jen vzorek.** Všechno platí obecně pro všechny druhy a odvozuje se z dat druhu; čísla se ukazují na vlkovi a na jednom býložravci (jelen).

### 3.2 Co rozhodnuto není

OPEN.19 (doba trvání mrtvoly) a OPEN.38 (kažení) mají `jan_decision=none`;
X11 doporučuje variantu A (pevná doba), hodnota je otevřená. Vlastník
mrtvoly, zápis do světa, převzetí a další body jsou v sekci 15 jako R5-02,
R5-03, R5-06, R5-07 a spol. Po rozhodnutích 14. 12. 2026 zůstávají otevřené: uložení stavu žaludku (R5-20),
průběh pachu mrtvoly (R5-22) a nové otázky R5-27 až R5-30 (rychlost trávení,
faktor pokračování Eat, práh hystereze, vztah k EatConversion). R5-16, R5-18,
R5-19, R5-21 a R5-23 až R5-26 jsou rozhodnuté nebo nahrazené (sekce 15). Dokud Jan nerozhodne, kód se nezačíná.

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
dieta, sociální sdílení a spory o mrtvolu, hledání zdrojů touláním a paměť míst, výměna informací ve skupině, použití pachu při hledání, produkční svět.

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

**Feed samotný nepřidává klíč činností.** Krmení používá `action_arrived`, `action_elapsed_ticks`, `action_outcome`; id mrtvoly je v `IntentTarget.ResourceId`, hmota, energie a pach se čtou ze světa každý krok. `ActivitiesState` se nemění. Stav mrtvoly je stav světa.

**Stav žaludku (R5-20, otevřená; plán se do rozhodnutí Jana řídí doporučením kontroly 32e4b01, M-04):** `VyzivaModule` dnes nevlastní žádnou hodnotu a nemá `ExportState`; `potreby` ani `pohyb` ho také nemají, ale `potreby` **deklaruje své klíče v `OwnedValues`** a parametry konstruktoru jsou jen počáteční hodnoty těchto klíčů (vzor `PotrebyModule(..., hunger:, thirst:)`). Plán proto počítá s **dvěma klíči `stomach_points` (0 až 50) a `stomach_updated_tick` v `OwnedValues` modulu `vyziva`**, s obnovou volitelnými parametry konstruktoru `stomachPoints` a `stomachTick`, čtecím `StomachPoints(tick)` a **bez nového veřejného typu stavu** (N-09). Důsledky: dvě nové řádky KEY v M03 a v `V1.M03` (DEV), změna `Descriptor` a kontroly `OrganismDefinition`, žádné mrtvé klíče (oba se používají). Variantu bez klíčů (R5-20 A') plán nepoužije, dokud ji Jan výslovně neschválí. Test: stav uložený čtením a obnovený konstruktorem pokračuje se stejným obsahem a trávením; deklarace klíčů souhlasí s modulem.

### 5.5 Povrch API (dopad na 117 veřejných typů)

| Změna | Typy |
|---|---|
| nové rozhraní `IWorldCarcassAccess` | **+1 → 118** |
| `ResourceKind.Carcass`, `CompletionReason.Sated`, `CarcassDepleted`, `StomachFull`, `RejectionReason.StomachFull` (návrh) | 0 (hodnoty výčtů) |
| `WorldResourceInfo.RemainingMassKg`, `.EnergyKJPer100g`, `.SmellOutputRadiusM` | 0 (členy) |
| `ActivityDefinition.ContinuationCostFactor`, `.RequiresStomachSpace` + volitelné parametry konstruktoru (R5-15 C, R5-25 A) | 0 (členy) |
| `ActivitiesConfiguration` + `FeedEffectPointsPerGameHour` | 0 (člen) |
| `DecisionParameters` + `StomachResumeFraction` (`DecisionTrace.cs`) | 0 (člen) |
| `ActivitiesModule` konstruktor + 2 volitelné parametry, `DecisionModule` konstruktor + 1 volitelný (`IVyziva`) | 0 (člen) |
| `IVyziva` + `StomachPoints`, `StomachFreePoints`, `HungerPointsPerKg`, `Ingest` (a doplněná XML dokumentace `IVyziva.Eat`, M-03); `VyzivaModule` + volitelné parametry konstruktoru stavu a (R5-20 A) dva klíče v `OwnedValues` | 0 typů; změna rozhraní s **jedinou implementací** `VyzivaModule` (N-09, OVĚŘENO grepem), jiné implementace neexistují |
| `IActivities`, `IDecision`, `IPotreby` | beze změny |

Po řezu 5 je typů **118** a řádků ve `ZASADY_API.md` 1.10 **119** (grep počítá `DecisionModule` dvakrát, partial; N-08). `ZASADY_API.md`: sekce 1 (počet), 1.9 výčty, sekce 4 (zápisová služba světa, co se nedefinuje: obecná spotřeba Food/Water, rezervace zdroje, vlastnictví mrtvoly, kažení, použití pachu při hledání), změna `IVyziva`. Report větve vyjmenuje každou změnu povrchu.

### 5.6 Skóre Feed (R5-15 C, ROZHODNUTO Jan 14. 12. 2026; konkrétní vzorec je NÁVRH)

**Příčina (OVĚŘENO, K-01 a experiment 0.3):** skóre kandidáta je
`s · h / (h + d) − cena / 3`; cena Feed 0,3 / 0,1 / 0,3 dává u mrtvoly (d ≈ 0)
`s − 0,233`, tedy skóre 0 při hladu asi 24 a vyhraje Idle.

**Návrh úpravy:** skóre = `s · h / (h + d) − k · cena / 3`, kde `k` je
`ActivityDefinition.ContinuationCostFactor` **jen pro kandidáta s původem `Current`**
(běžící záměr); pro všechny ostatní kandidáty je `k = 1`. Výchozí hodnota člena je 1
(žádná činnost se nemění), **Feed má 0** (PAR.M06.feed_continuation_cost_factor, PRACOVNÍ).
Změna **není jeden řádek**: `ComputeScore(in IntentCandidate)` (`DecisionModule.Assembly.cs` ř. 152) nemá odkaz na definici činnosti. Prototyp řeší 3 řádky s lineárním `TryGetActivity` (bez alokace). Čistší je nést faktor v cenových polích kandidáta při jeho sestavení pro původ `Current` (`ExistingIntentOption`, cena × k), takže `ComputeScore` zůstane beze změny a ostatní činnosti mají skóre identické (N-05). Cena je `WeightedCost` (vážený průměr složek), `cena / 3` v textu platí jen při stejných vahách. Vzorec nemá žádnou konstantu vlka: závisí jen na síle potřeby (hlad / 100), faktoru vzdálenosti, cenách z katalogu a faktoru `k` činnosti; hystereze `StomachResumeFraction` je podíl kapacity daného druhu.

Důsledky (OVĚŘENO experimentem 0.3, kromě označeného):

- nový Feed začíná jen při hladu nad asi 24 (nový kandidát cenu platí, práh startu beze změny), běžící Feed pokračuje až do hladu 0: přirozená hystereze startu a konce;
- krmení končí `Sated` v kroku Feed (hlad ≤ 0 po účinku tiku), ne přerušením rozhodováním;
- silnější potřeba (žízeň) běžící Feed přeruší (tik 2970), útěk ho přeruší a po útěku se Feed vrátí; vynucený Rest vyhraje (L2); přerušení běžícího Feed L2 uprostřed krmení **není měřeno** (ODHAD, vrstva je společná s Eat);
- ostatní činnosti mají `k = 1`, jejich skóre a hashe se nemění; testy Eat a Drink s prototypem beze změny (sekce 0.3);
- vedlejší účinek: běžící Feed je proti čerstvým kandidátům (jiný Hunt, Drink s nízkou žízní) zvýhodněn o `cena / 3`; hodnota 0 je nejjednodušší, jiné hodnoty (např. 0,5) nebyly měřeny.

### 5.7 Zásobník trávení (R5-09 B, model podle rozhodnutí Jana 14. 12. 2026, sekce 18.2)

**Rozhodnuto (Jan 14. 12. 2026):** zásobník se zavádí v řezu 5, stupnice hladu 0 až 100 je jednotná, žaludek má stupnici 0 až 50, kapacita v kJ je z konfigurace druhu, 1 bod žaludku = 2 body hladu, hlad se k obsahu žaludku nepočítá 1:1, stejný žaludek a převod pro všechno jídlo (Eat i Feed), plný žaludek vyřadí lov, Eat i Feed obecným příznakem katalogu, kapacity jsou pracovní hodnoty. **Specifikace (OVĚŘENO čtením):** `ROZHODNUTI.md` ř. 190, 195, 421 a `M03_potreby_vyziva.md` ř. 5, 94 mluví o první verzi bez zásobníku, `ZADANI_KOD_M03.md` ř. 226 „zásobník se nezavádí“; to se pro řez 5 překonává rozhodnutím Jana (DEV, sekce 11).

**Obecné vzorce (jen data druhu, bez konstant vlka):** `C` = `StomachCapacityKJ`, `g` = `GetDailyGrowthAtAverageActivity(Hunger)` (body hladu za den), `e` = energie potravy (kJ na 100 g), `T100 = 2 400 / g` herních hodin (doba růstu hladu z 0 na 100).

- 1 bod žaludku = `C / 50` kJ; 1 bod hladu = `C / 100` kJ; kg potravy na bod hladu = `C / 100 / (e · 10)`, tedy `HungerPointsPerKg(e) = e · 10 / (C / 100)`.
- Příjem `p` bodů hladu: hlad − `p`, žaludek + `p / 2`; `p ≤ min(hlad, 2 · volné místo)` (hlad nejde do mínusu, žaludek nad 50).
- Trávení (neutrální, `m = 1`, R5-27): žaludek − `m · g / 48` bodu za herní hodinu (lazy při čtení a příjmu), tj. `C · g · m / 2 400` kJ za hodinu; plný žaludek se vyprázdní za `T100 / m` hodin. Při `m = 1` platí invariant **hlad + 2 · žaludek = konst.** (OVĚŘENO, sekce 18.3).
- Příznak `ActivityDefinition.RequiresStomachSpace` (Hunt, Eat, Feed): nový kandidát (původ Fresh nebo Deferred) vyžaduje volné místo ≥ `StomachResumeFraction · 50` bodů (R5-29), běžící záměr (původ `Current`) jen volné místo > 0; důvod vyřazení `RejectionReason.StomachFull` (návrh).

**Čísla (OVĚŘENO výpočtem z `ReferenceCreatures`):**

| Veličina | Vlk | Jelen (laň) |
|---|---|---|
| `C` (pracovní) | 27 600 kJ | 4 500 kJ |
| `g` | 25 bodů za den | 100 bodů za den |
| `T100` (m = 1, doba vyprázdnění plného žaludku) | 96 h | 24 h |
| 1 bod žaludku / 1 bod hladu | 552 kJ / 276 kJ | 90 kJ / 45 kJ |
| kg masa (502 kJ / 100 g) na bod hladu a plný žaludek | 0,055 kg a 5,5 kg (18,2 bodu hladu na kg; podle RULE.M03.EatConversion by to bylo 7,70) | trávová potrava nemá v datech světa energii ani hmotu, kg se neurčují (Eat hmotu nespotřebovává, odloženo) |
| trávení, `m = 1` | 287,5 kJ/h = 0,52 bodu žaludku/h | 187,5 kJ/h = 2,08 bodu žaludku/h |
| `FeedEffectPointsPerGameHour` / `EatEffectPointsPerGameHour` (pracovní) | 30 bodů/h | 20 bodů/h |

**Krok krmení (Feed):** za tik `p = min(FeedEffectPointsPerGameHour · Δ / 600, hlad, 2 · volné místo)`; `kg = p / HungerPointsPerKg(e)`; `ConsumeCarcass(kg)`; `Ingest(skutečná hmota · HungerPointsPerKg)`. **Krok Eat:** `p = min(EatEffectPointsPerGameHour · Δ / 600, hlad, 2 · volné místo)`; `Ingest(p)`, hmota se nespotřebovává.

**Konce:** Feed: hlad 0 (`Sated`), mrtvola vyčerpána (`CarcassDepleted`), žaludek plný (`StomachFull`). Eat: hlad 0 (důvod None jako dnes, hashe řezu 3), žaludek plný (`StomachFull`).

**Vztah Janových rozhodnutí a RULE.M03.EatConversion (R5-30, otevřená):** převod potravy na hlad přes žaludek (`100 / C` bodu hladu na kJ) se s `EatConversion` (`1 / κ`, `κ = DailyEnergyNeedKJ / g`) rovná právě tehdy, když platí **identita `C = E · T100 / 24`** (energie plného žaludku = energie 100 bodů hladu). S pracovními daty neplatí: poměr `ρ = K100 / C` je vlk 2,36, zajíc 2,67, člověk 4,38, skřet 4,56, jelen 6,0 (OVĚŘENO). Čísla v této sekci a v 15.1 jsou s **dnešními pracovními kapacitami**; po rozhodnutí o R5-30 se kapacity a případně další data přepíší podle zvolené varianty (15.2). Fázování: v 5A se Feed převádí podle `EatConversion`, v 5B se přejde na žaludek (9.1 bod 4, 9.2 bod 3). `IVyziva.Eat` zůstává pro stávající API a `NutritionTests`, aktivity ho nepoužívají (DEV 6a).

**Co zůstává otevřené:** rychlost trávení `m` (R5-27, plán používá neutrální 1), pokračování Eat (R5-28), hystereze (R5-29), `EatConversion` (R5-30); kapacity jsou pracovní.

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
$1**5A (bez žaludku):** `p = min(FeedEffectPointsPerGameHour · delta / 600, hlad)`, `Needs.SatisfyNeed`, `HungerPointsPerKg = e · 10 · g / E`. **5B (se žaludkem):** `p = min(FeedEffectPointsPerGameHour · delta / 600, hlad, 2 · volné místo žaludku)`; `kg = p / HungerPointsPerKg(E)`; `ConsumeCarcass(kg)`; `Ingest(skutečná hmota · HungerPointsPerKg(E))` (hlad klesne o stejné body, žaludek vzroste o `p / 2`); energie `E` z téhož dotazu `TryGetNearestResource`, který v tomto kroku prošel `SourceValid` (K-13); únava `ActivityKind.Walk` s `FeedingActivityLevel` | TR.Feed.03 → Done |
| ST.Feed.Done | end | `NotifyEvent(WorkflowCompleted)` s důvodem `Sated`, `CarcassDepleted` nebo `StomachFull` | návrat do M06 |

Konec v kroku Feeding, **v tomto pořadí** (první splněná podmínka):

1. hlad ≤ 0 po účinku tohoto tiku → TR.Feed.03, `Sated` (R5-08 A; díky R5-15 C dosažitelné, OVĚŘENO);
2. po spotřebě mrtvola už není `Available` (vyčerpaná) → TR.Feed.03, `CarcassDepleted`; snědená část se započte (hmota i hlad);
3. (od fáze 5B) volné místo zásobníku ≤ 0 → TR.Feed.03, `StomachFull` (R5-09 B). **Souběh hladu 0 a plného žaludku v témže tiku** (z hladu 100 a prázdného žaludku nastane obojí): platí pořadí, tedy `Sated` (bod 1 před bodem 3); test kontroluje `CompletionReason`, ne jen stav (M-05, M-08);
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

- **Plný zásobník (R5-25 A, R5-29):** kandidáty s `RequiresStomachSpace` (Hunt, Eat, Feed) vyřadí důvod `StomachFull`, dokud volné místo nedosáhne `StomachResumeFraction · 50` bodů; běžící záměr se vyřadí jen při volném místu 0. Hladový tvor s plným žaludkem zvolí jinou činnost (Idle, Drink, Rest). Rozlišení běžícího záměru **podle původu kandidáta (`CandidateOrigin.Current`), ne podle `validateTarget`**: v prototypu cesta čerstvých kandidátů Hunt volá `ExistingIntentOption` s `validateTarget = false`, takže rozlišení podle `validateTarget` nic neblokovalo (OVĚŘENO, N-04); čerstvý kandidát shodný s běžícím záměrem se později přeznačí na `Current`, proto se i jeho přípustnost musí posoudit jako běžící. Test.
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
| `FeedEffectPointsPerGameHour` | `ActivitiesConfiguration` (na konec konstruktoru) | double | 0 | konečné ≥ 0; > 0, když se Feed provádí (vzor Eat/Drink) | R5-04 B; hodnota PRACOVNÍ |
| `ContinuationCostFactor` | `ActivityDefinition` (volitelný parametr konstruktoru) | double | 1 (Feed 0 v katalogu; Eat podle R5-28) | konečné, 0 až 1 | R5-15 C; hodnota 0 je NÁVRH |
| `RequiresStomachSpace` | `ActivityDefinition` (volitelný parametr konstruktoru) | bool | false (Hunt, Eat, Feed true) | | R5-25 A (Jan 14. 12. 2026) |
| `StomachResumeFraction` | `DecisionParameters` (`DecisionTrace.cs`, OVĚŘENO) | double | 0,25 | konečné, 0 až 1 | R5-29, PRACOVNÍ |
| trávení `m` | konstanta 1 v kódu (neutrální), parametr až podle R5-27 | | | | R5-27 |

Řádky PAR (kontrola_shody je vyžaduje, jinak skript selže; parametr a řádek v jednom commitu; `default=` se bere z `codeval=`, N-11). Počet řádků PAR M06 se zvýší ze 41 na **44** (tři nové M06, N-07); tabulka přechodů z 50 na 53, graf vlka z 33 na 36, self-test z 14 na 15 mutací:

- nový: `PAR.M06.feed_effect_points_per_game_hour | unit=body hladu za herni hodinu | default=0 | range=0 az neomezene, nad 0 kdyz se Feed provadi | status=pracovni | src=Jan 2026-12-14 R5-04 (jako Eat); referencni vlk 30 je pracovni | code=ActivitiesConfiguration.cs:FeedEffectPointsPerGameHour`
- nový: `PAR.M06.continuation_cost_factor | unit=podil 0 az 1 | default=1 | codeval=1 | range=0 az 1 (Feed ma v katalogu 0, ostatni cinnosti 1) | status=navrh | src=Jan 2026-12-14 R5-15 C; hodnota 0 je navrh | code=ActivityDefinition.cs:ContinuationCostFactor`
- nový: `PAR.M06.stomach_resume_fraction | unit=podil 0 az 1 | default=0.25 | range=0 az 1 | status=pracovni | src=plan rezu 5 R5-29 | code=DecisionTrace.cs:StomachResumeFraction`
- upravit: `PAR.M03.stomach_capacity` (ř. 94): `src` „zásobník trávení zaveden v řezu 5 M06, Jan 14. 12. 2026, R5-09 B; hodnoty pracovní“, status pracovni (nebyl návrh); upravit i věty v M03 ř. 5 a 28 a doplnit `RULE.M03.StomachScale` (žaludek 0 až 50, 1 bod žaludku = 2 body hladu, kg na bod z energie potravy; status rozhodnuto, Jan 14. 12. 2026). Konstanty 50 a 2 nejsou ladicí parametry, nemají řádek PAR.
- upravit poznámku k `PAR.M06.hunt_pause_s` (ř. 123): pauza po úlovku **odstraněna v řezu 5** (DEV.128 vyřešeno), pauza platí jen po vzdání honu.
- `PAR.M06.feeding_activity_level`: src doplnit „platí i pro krmení z mrtvoly“.
- Rychlost trávení nemá PAR (`m = 1` odvozeno z dat druhu); při odpovědi na R5-27 B nebo C přibude `PAR.M03.digestion_multiplier`.

PAR M14 (`M14_korist.md` S5, skript je nekontroluje, `code=none`, žijí ve světě): `carcass_lifetime_s` podle R5-06; **nové (pach, sekce 5.8, R5-22):** `carcass_smell_start_m` 10, `carcass_smell_growth_m_per_game_hour` 5, `carcass_smell_max_m` 150, vše `status=pracovni`, `src=Jan 2026-12-14 (pach roste se stářím, záměr); hodnoty plan rezu 5`; `freshness_start`, `spoilage_rate` beze změny (OPEN.38 odloženo). Testovací data mrtvoly (hmota, energie) nejsou PAR.

### 7.2 Pracovní hodnoty (ODHAD, ne rozhodnutí)

- `FeedEffectPointsPerGameHour` referenčního vlka **30 bodů hladu za herní hodinu** (stejně jako Drink vlka, jelen Eat 20); podle modelu žaludku (5.7, 18,2 bodu hladu na kg masa, ne 7,70) je to asi 1,65 kg za hodinu; hlad 80 → 0 za 2,7 herní hodiny, tedy **1 600 tiků** (kontrola 32e4b01, M-07). Předchozí hodnota 5 kg/h je zrušena (R5-04 B).
- Energie masa mrtvoly ve stubu **502 kJ na 100 g** (zdroj: `ZADANI_KOD_M03.md` ř. 287, „1 kg zvěřiny 502 kJ / 100 g = 5 020 kJ“).
- Jedlá hmota mrtvoly referenčního jelena ve stubu **60 kg** (laň 63 až 240 kg v `ReferenceCreatures.DeerAnatomy`). Podíl jedlé hmoty je **vymyšlený**: `PAR.M14.yield_mass_fraction` má ve specifikaci `default=neurceno`, 60 kg je jen pracovní testovací hodnota.
- Přepočet (OVĚŘENO z kódu a experimentem): vlk 16 300 kJ za den, hlad 25 bodů za den (96 herních hodin z 0 na 100), 1 kg při 502 kJ / 100 g = 5 020 kJ. **Přepočet podle modelu žaludku (5.7):** 1 bod hladu = C / 100 = 276 kJ, tedy 1 kg = **18,2 bodu hladu** (podle RULE.M03.EatConversion by bylo 7,70, R5-30); plný žaludek 27 600 kJ = 5,5 kg = 100 bodů hladu. Mrtvola 60 kg odpovídá asi 1 090 bodům hladu, tedy asi 10,9 plným nasycením vlka z hladu 100 (dřív 4,6), převzetí má co převzít. Původní text (7,70 bodu na kg, 42 bodů na plný zásobník) platil pro model před rozhodnutím Jana o žaludku 0 až 50 (kontrola 32e4b01, M-07).
- Zásobník (PRACOVNÍ): kapacity druhů `PAR.M03.stomach_capacity` (vlk 27 600, laň 4 500 kJ), neutrální trávení `m = 1` odvozené z dat (vlk 287,5 kJ/h, jelen 187,5 kJ/h; R5-27), `StomachResumeFraction` 0,25 (flapping při `m = 0,5` bez prahu a s 0,05 jen částečně odstraněn, 0,25 OVĚŘENO bez krátkých startů; R5-29).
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
4. `ActivitiesModule`: konstruktor, `OptionalDependencies` + `vyziva`, validace složení (R5-12), `StepFeed` podle sekce 6.1 **bez žaludku a bez nového převodu** (M-01): hlad klesá o body za hodinu přes `Needs.SatisfyNeed` jako Eat, hmota mrtvoly o `p / HungerPointsPerKg`, kde v 5A **`HungerPointsPerKg = e · 10 · g / E` podle stávajícího RULE.M03.EatConversion** (čistá funkce dat druhu a energie, `g` = `GetDailyGrowthAtAverageActivity`, `E` = `DailyEnergyNeedKJ`); konec jen `Sated` a `CarcassDepleted`; `ProgressFor` Feed (K-04: `1 − Hunger / 100` jako u Eat). Mezistav po 5A tak nemá žádný nový převod a neodporuje rozhodnutím: Eat a Feed jdou stejnou stávající cestou, žaludek i převod přes něj přicházejí **spolu ve fázi 5B**.
5. `CompletionReason.Sated`, `CarcassDepleted`.
6. **DEV.128:** `CompleteHuntCaught` bez pauzy, s `TryReportKill`; přepis testu
   `HuntCatchTemporaryPause` (sekce 10.3); M06 S5 poznámka, M06 S6 krok
   ulovek, DEV.128 doplnit o „vyřešeno v řezu 5, commit ...“ (záznam se nemaže).
7. Řádky TR.Feed.01 až 03 v `WorkflowTransitions` (tabulka 53 řádků).
8. Úprava dotčených testů 4A a 4B a `ReferenceCreatures` (sekce 10.3), oprava harnessu kvůli 2 chybám integračního testu 4B (příčina nalezena kontrolou N-10: druhý `IntentSelected` Hunt v tiku úlovku, harness odstraní jelena až po kroku).

### 9.2 Fáze 5B: zásobník trávení, Eat přes žaludek, brzda lovu (R5-09 B, R5-19 B, R5-25 A)

Rozhodnutí o fázi (Eat přes žaludek, bod 3 od Jana): Eat jde přes žaludek **v 5B, ne dřív**, protože 5A (Feed, mrtvola, pauza) je samostatně smysluplný a testovatelný celek bez stavu žaludku a Eat se v 5A nemění vůbec (hashe a scénáře řezu 3 beze změny). 5B je jediné místo, které sahá na chování Eat.

1. `VyzivaModule`: stav žaludku (volitelné parametry konstruktoru, klíče podle R5-20), líné trávení, `StomachPoints`, `StomachFreePoints`, `HungerPointsPerKg`, `Ingest`; `IVyziva` rozšířeno a **XML dokumentace `IVyziva.Eat`** doplněna (M-03: aktivity ho nepoužívají, Eat a Feed jdou přes `Ingest` do žaludku; `Eat` žaludek nenaplní; při vyvážení podle R5-30 dávají obě cesty stejné body hladu); testy modulu (příjem, strop, trávení v čase, invariant `hlad + 2 · žaludek`, obnova ze stavu, **rovnost `HungerPointsPerKg` a převodu `Eat`** pro referenční druhy).
2. `ActivityDefinition.RequiresStomachSpace` (Hunt, Eat, Feed), `CompletionReason.StomachFull`, `RejectionReason.StomachFull`, `DecisionParameters.StomachResumeFraction` + PAR, `DecisionModule` + volitelné `IVyziva`, přípustnost podle původu kandidáta (5.7, 6.3).
3. `StepFeed` přechází z `SatisfyNeed` (5A) na `Ingest` a `HungerPointsPerKg` se mění z `e · 10 · g / E` na `e · 10 / (C / 100)`; **Eat přes `Ingest`** (hlad klesá jako dnes o body za hodinu, žaludek roste o polovinu, konec `StomachFull`). Při vyvážení podle R5-30 (A, B, C, D) jsou oba vzorce **totožné** (OVĚŘENO prototypem, poměr 1,000 pro všech pět druhů), takže přepnutí v 5B nemění množství snězené hmoty ani testy Feed z 5A; bez vyvážení se množství změní (vlk 2,36krát víc bodů na kg) a přepnutí je viditelná odchylka, kterou musí potvrdit Jan (R5-30).
4. Validace složení: prováděný Eat vyžaduje `IVyziva` se stejnou instancí `Needs` (jako Feed, R5-12); úprava dotčených rigů Eat (sekce 10.3).
5. Alokační a výkonový test s trávením a příznakem; `ZASADY_API.md` pro `IVyziva`.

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
- Krok Feed: TR.Feed.01, 02, 03 v logu v tomto pořadí; hlad klesá přesně podle  snědené hmoty (`kg · HungerPointsPerKg`: v 5A podle RULE.M03.EatConversion, v 5B podle žaludku 5.7; totožné při vyvážení podle R5-30) a hmota mrtvoly o totéž; konec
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
$1**souběh hladu 0 a plného žaludku (M-05):** z hladu 100 a prázdného žaludku skončí Feed i Eat v témže tiku s důvodem `Sated` (ne `StomachFull`), ověřeno přes `CompletionReason` v logu; z hladu 75 s předplněným žaludkem 30 skončí `StomachFull` při hladu nad 0; příjem omezený volným místem; invariant `hlad + 2 · žaludek` při `m = 1`; hlad z 100 a 75 a 50 vede ke Sated při žaludku 50, 37,5 a 25 (jednotně pro vlka i jelena); trávení vyprázdní plný žaludek za `T100` (vlk 96 h, jelen 24 h); Eat přes `Ingest` (hlad jako dnes, žaludek roste, konec `StomachFull` jen při plném žaludku před hladem 0); `RequiresStomachSpace` vyřadí Hunt, Eat i Feed při volném místu pod prahem (nový kandidát) a jen při 0 (běžící záměr); test běžícího Feed, který projde tikem s volným místem pod prahem; žádné blikání při `m = 0,5` s prahem 0,25; stav z konstruktoru; 0 B v ustáleném kroku s trávením.
- **Pach (data, 5.8):** viz sekce 5.8; organismus pach nečte, test zkratky (mrtvola 500 m daleko se pořád najde).

### 10.2 Scénáře 5C (SCN.12 v 5B)

- **SCN.10 vlk a jelen: úlovek, mrtvola, krmení.** Skutečné `DecisionModule`,
  `ActivitiesModule`, `MovementModule`, `PotrebyModule`, `VyzivaModule` vlka
  a `PerceptionModule` vlka, jelen jako v SCN.08. Očekávání: `Caught`, mrtvola
  na místě jelena, Feed bez prodlevy kadence, TR.Feed.01 až 03, hlad z 80 na 0
  krmením (ne úlovkem), hmota mrtvoly klesne přesně o snědené, konec `Sated`;
  po nasycení s druhým vnímaným jelenem Hunt nevzniká (skóre Hunt ≤ 0, práh proti Idle; samotný spouštěč je nesplněn jen při hladu přesně 0), ne kvůli pauze. Hash logů ze dvou běhů stejný.
- **K-01 vyřešeno rozhodnutím R5-15 C (sekce 5.6):** s upraveným skórem Feed krmení v běžící smyčce končí `Sated` při hladu 0. Podle modelu žaludku 0 až 50 (5.7) platí pro každý počáteční hlad z prázdného žaludku (OVĚŘENO prototypem, 18.3: vlk i jelen z hladu 100, 75, 50, 30); `StomachFull` nastane jen při žaludku předplněném z dřívějšího jídla. Věta o hladu do asi 42 platila pro model před rozhodnutím Jana (kontrola 32e4b01, M-07).
- **SCN.11 převzetí mrtvoly.** Vlk A se krmí, člověk z blacklistu (`clovek`,
  referenční data O4-13) ho vyžene útěkem; hladový vlk B (bez lovu) zvolí Feed na
  tutéž mrtvolu a dojí ji (`CarcassDepleted`); vlk A po útěku už mrtvolu nemá
  (`MissingMeans`). Druhá varianta: doba trvání mrtvoly vyprší dřív, než vlk B
  dorazí = `TargetLost`. Součet snědeného A + B = výchozí hmota.
- **SCN.12 plný žaludek (5B).** Hladový vlk (hlad 100) a hladový jelen na pastvě se krmí z prázdného žaludku do hladu 0 (žaludek 50, resp. při hladu 75 žaludek 37,5), skončí `Sated`; vlk s plným žaludkem a hladem nad 50 po rozhodnutí neloví (`StomachFull`), dokud trávení neuvolní `StomachResumeFraction` kapacity; po návratu volného místa se vrátí k mrtvolce (pokud existuje). Samostatné případy: `m = 0,5` bez blikání, žaludek předplněný z předchozího jídla ukončí krmení `StomachFull` před hladem 0.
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

**Dopad zavedení žaludku na řez 3 (Eat; OVĚŘENO grepem a prototypem, fáze 5B):** prováděný Eat je v `ActivitiesTests.cs` (1), `ActivitiesTests.Slice3B.cs` (4), `ActivitiesTests.Audit3B.cs` (1) a `ActivitiesTests.Slice4B.cs` (1), tedy 7 míst s `eatEffectPointsPerGameHour`; kandidát Eat se jinak jen sestavuje v `ScenarioTests*.cs` a `DecisionAssemblyTests.cs` bez provádění (tam žaludek nic nemění, `IVyziva` v `DecisionModule` je volitelné). V těchto 7 rigách se doplní `VyzivaModule` jelena (`HindNutrition()` existuje) se stejnou instancí `Needs`. Trajektorie hladu při Eat se nemění (hlad klesá o stejné body za hodinu), dokud žaludek není plný; z prázdného žaludku a při `m = 1` se plný dosáhne nejdřív při hladu 0 (OVĚŘENO: jelen z hladu 100, 75, 50 a 30 končí při žaludku 50, 37,5, 25 a 15). Pevné hashe logů v testech nejsou (determinismus = dva běhy), takže hashe řezu 3 se nemění; rozdíl by vznikl jen u testů, které by plnily Eat nad rámec hladu 100 nebo předplněný žaludek. Pokud Jan potvrdí R5-28 (faktor pokračování 0 také pro Eat), změní se **chování Eat v běžící smyčce**: dnes Eat končí při hladu asi 20 (OVĚŘENO na základně bez žaludku: z hladu 100 končí v 20, z hladu 50 a 30 bliká Eat/Idle při hladu 20) a po změně dojde do hladu 0; scénáře jelena s reálnou smyčkou (SCN.01 až SCN.07 jsou jen rozhodování) by se musely zkontrolovat, hashe se opět nemění, aserce o konci Eat ano.

Testy, které musí zůstat beze změny: SCN.01 až SCN.07, SCN.09 (kromě složení
rigu), všechny testy jelena, `ActivitiesTests.Audit3B.cs`.

### 10.4 Odhad rozsahu (ODHAD)

Zhruba 45 až 70 nových asercí (z 1 531 na asi 1 610 až 1 650), 15 až 20 upravených testovacích míst (kontrola plánu, K-03: původně 8 až 12), 1 nový veřejný typ, 3 nové parametry (`FeedEffectPointsPerGameHour`, `ContinuationCostFactor`, `StomachResumeFraction`), 4 nové členy `IVyziva` (`StomachPoints`, `StomachFreePoints`, `HungerPointsPerKg`, `Ingest`), příznak `RequiresStomachSpace`,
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
4. Krmení u mrtvoly v reálné smyčce skončí `Sated` při hladu 0 (R5-15 C, R5-24 A), nebo `StomachFull` při plném žaludku, nebo `CarcassDepleted`; hlad nejde do mínusu; bez blikání Feed/Idle; žízeň, útěk a vynucený odpočinek krmení přeruší; skóre a hashe činností s faktorem 1 beze změny.
5. Mrtvola přetrvává po přerušení krmení a jiný tvor s Feed ji převezme.
6. Žaludek podle sekce 5.7 (stupnice 0 až 50, 1 bod žaludku = 2 body hladu, kapacita z dat druhu) platí stejně pro vlka (Feed) i jelena (Eat); Hunt, Eat i Feed vyřazuje obecný příznak `RequiresStomachSpace`; stav se obnoví z parametrů konstruktoru; Eat podle R5-19 B ve fázi 5B.
7. `SmellOutputRadiusM` je ve světě (stub) a roste se stářím podle PAR; organismus ho nečte a hledání zdrojů zůstává zkratkou (regresní test).
8. Ustálený krok krmení (i s trávením) 0 B se sinkem i bez; tik 1 000 entit s krmením
   i s lovem pod 2,5 ms; stávající alokační testy 0 B.
9. `kontrola_shody.py` exit 0 (tabulka 53 řádků = 50 na main + 3, PAR 44 řádků = 41 na main + 3 nové, grafy podle
   generátoru), `--self-test` exit 0 s 15 mutacemi; `.mmd` se ručně neupravují.
10. Povrch 118 veřejných typů (grep ze `ZASADY_API.md` 1.10 pak vrátí 119 řádků, `DecisionModule` je dvakrát) odpovídá `ZASADY_API.md` včetně změny `IVyziva` bez nového typu pro stav žaludku (R5-20); jediné varování buildu CS8509.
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
6. **Zásobník trávení zaveden v řezu 5** (R5-09 B, Jan 14. 12. 2026) proti M03 v1 „bez zásobníku“ (`M03_potreby_vyziva.md` ř. 5, 28, 94) a `ZADANI_KOD_M03.md` ř. 226; převod potravy na hlad pro Eat a Feed přes žaludek (stupnice 0 až 50, 1 bod žaludku = 2 body hladu) **nahrazuje pro tyto činnosti RULE.M03.EatConversion** (R5-30); `vyziva` nově drží stav žaludku (R5-20: klíče v `OwnedValues` podle doporučení); změna `IVyziva`; Eat prochází žaludkem (změna řezu 3, fáze 5B).
6a. **`IVyziva.Eat` zůstává vedle `Ingest`** (M-03): `Eat` přepočítá energii na hlad podle RULE.M03.EatConversion a žaludek nenaplní, aktivity (Eat, Feed) používají `Ingest`; vznikají dvě cesty jídla na hlad v jednom modulu. DEV v M03 a XML dokumentace `Eat` (9.2 bod 1). Při vyvážení podle R5-30 (A, B, C, D) dávají obě cesty tytéž body hladu; bez vyvážení se liší podle druhu (vlk 2,36krát, jelen 6krát). Odstranění `Eat` z `IVyziva` by byla změna povrchu a patří Janovi.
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
| Jednotky: body za herní hodinu vs tiky, převod bodů na kg a kJ | 6.1, 7.2 | přepočet `delta / TicksPerGameHour` (600), `HungerPointsPerKg(e) = e · 10 / (C / 100)` podle modelu žaludku (5.7), ne podle RULE.M03.EatConversion; test přesné hodnoty (18,2 bodu na kg při 502 kJ / 100 g pro vlka) |
| Dvojí spotřeba v opakovaném kroku téhož tiku | 6.1 | stávající idempotence kroku; test |
| Rovnost `WorldResourceInfo` po přidání vlastností | 5.1 | výchozí 0; test, že Food a Water se porovnávají jako dřív |
| Podhodnocený dopad na testy | 10.3 | grep `ActivityIds.Hunt` (91 výskytů v 10 souborech), `DecisionConfiguration.Default` (7), `new ActivitiesModule(` (9) na začátku 5A, seznam do reportu |
| `kontrola_shody.py` padne na nový parametr bez PAR | 7.1 | parametr a řádek PAR v jednom commitu |
| Změna hashů a trace u testů s `Default` | R5-13 | doporučení ponechat `Default`; při A vyjmenovat změny |
| Feed nikdy nekončí, když hlad roste rychleji než příjem | 6.1 | validace > 0; 30 bodů za hodinu ≫ růst hladu 1,04 bodu za hodinu; konec i plným zásobníkem nebo vyčerpáním; test |
| Mrtvola s energií 0 nebo extrémní hmotou | 6.3 | validace `init`, test |
| Ztráta stavu mrtvoly při uložení | 5.4 | stav světa, mimo organismus; vyjmenovat v ZASADY_API |
| Skóre Feed s faktorem 0 zvýhodní běžící Feed proti čerstvým kandidátům | 5.6 | jen Feed má 0, ostatní 1; test skóre a trace; hodnoty mezi 0 a 1 neměřeny |
| Blikání Feed/Idle a Eat/Idle při plném žaludku | 5.7, R5-29 | při `m = 1` se nevyskytuje (invariant), při `m = 0,5` bez prahu vlk 3 101 krátkých startů za 120 h, jelen 1 995; práh 0,25 je odstraní (OVĚŘENO); hystereze podle původu kandidáta |
| Převod hladu přes žaludek se rozchází s energetickou bilancí (vlk 18,2 bodu hladu na kg místo 7,70 podle EatConversion, jelen 6krát) | 5.7, 15.2, R5-30 | Jan požaduje energii srovnat (14. 12. 2026): varianty A až D v 15.2, doporučení A; do rozhodnutí kód převodu v 5B nepíše (5A používá EatConversion) |
| Změna `IVyziva` | 5.5 | jediná implementace `VyzivaModule` (OVĚŘENO, N-09); `ReferenceCreatures` a `OrganismDefinition` pokračují beze změny deklarací |
| `vyziva` začne držet stav | 5.4, R5-20 | podle doporučení R5-20 A: klíče v `OwnedValues` a obnova konstruktorem jako `potreby`, bez nového typu (N-09); kontrola deklarace modulu v testech |
| Pach jako mrtvá data | 5.8 | zamýšleně jen data; stub ho plní, testy ověřují růst a strop; použití po řezu 6, jinak odstranit |
| Eat přes žaludek mění řez 3 | 5.7, 10.3 | až v 5B, 7 rigů doplnit o `VyzivaModule`, hashe se nemění, trajektorie Eat beze změny do plného žaludku; R5-28 (faktor Eat) mění konec Eat a vyžaduje souhlas Jana |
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
- **O5-07** Umístění `StomachResumeFraction` (`DecisionParameters` v `DecisionTrace.cs`) a jméno `RejectionReason.StomachFull` ověřit při 5B.
- **O5-05** Hmota a energie mrtvoly podle druhu a hmotnosti těla
  (`yield_mass_fraction`, Resources) jsou ve stubu pevné.

## 14. Stav po auditu

Doplní se po skeptickém auditu větve `m06-rez-5`.

## 15. Návrhy k rozhodnutí Jana (R5-01 až R5-15, R5-16 až R5-26 a nově R5-27 až R5-30; rozhodnuté 14. 12. 2026 jsou označeny)

Každý návrh: varianty, doporučení, zdůvodnění. Bez rozhodnutí se kód nezačíná.

| ID | Otázka | Varianty | Doporučení a zdůvodnění |
|---|---|---|---|
| R5-01 | Jak řez rozdělit | A jedna větev `m06-rez-5`, fáze 5A, 5B a 5C, jeden audit na konci; B totéž s mezi-auditem po 5A (a volitelně po 5B); C samostatné větve s mergem mezi | **B**: workflow Jana je jedna větev na řez; mezi-audit po 5A chytí chyby kontraktu světa dřív, než na něm stojí scénáře, a nevyžaduje merge navíc |
| R5-02 | Kde žije mrtvola a jak se ubírá hmota | A svět za úzkým rozhraním `IWorldCarcassAccess` (+1 typ); B modul M14 `korist` v organismu už teď (potřebuje i M12 smrt a volání mezi organismy); C zápis přes `ActivityStepResult`, svět ho uplatní po kroku | **A**: nejmenší povrch, hmota se ubere dřív, než klesne hlad (zachování hmoty i se dvěma krmícími); B je správný cíl, ale bez M12 a orchestrace mezi organismy je to velký krok navíc; C dovolí sníst víc, než mrtvola má |
| R5-03 | Kdo a kdy vytvoří mrtvolu | A lovec ohlásí usmrcení světu v kroku `ulovek` před přepočtem; B svět pozná `Caught` až po kroku a mrtvolu vytvoří sám | **A**: při B přepočet v tiku úlovku mrtvolu ještě nevidí; vidí-li lovec jinou kořist, zvolí Hunt, který se po prvním kroku podrží, a krmení se odloží o celý další lov (bez pauzy reálné riziko) |
| R5-04 | Jak krmení snižuje hlad | A podle snědené hmoty a energie přes `IVyziva.Eat` (RULE.M03.EatConversion); B body hladu za herní hodinu jako Eat a hmotu dopočítat | **ROZHODNUTO Janem 14. 12. 2026: B** (původní doporučení A zamítnuto; hmota se dopočítá z bodů a energie, plán 5.7). Vazba na R5-23: varianta D by změnila převod bodů na hmotu |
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
| R5-16 | Vztah zásobníku k hladu (k R5-09 B) | původně A hlad klesá hned a zásobník je strop příjmu; B hlad klesá postupně trávením; C prahový | **ROZHODNUTO Janem 14. 12. 2026** (viz R5-23): hlad klesá hned při požití, ale nepočítá se 1:1 vůči obsahu žaludku; 1 bod žaludku = 2 body hladu. Původní varianty jsou překonané. |
| R5-17 | Rychlost trávení | původně A parametr druhu v kJ/h (vlk 2 300, ODHAD); B `DailyEnergyNeedKJ / 24` (vlk 679 kJ/h); C násobek denního výdeje | **PŘEPOČTENO, doporučení se mění (nová otázka R5-27):** při Janově převodu je neutrální rychlost `m · g / 48` bodu žaludku za herní hodinu, tj. `C · g · m / 2 400` kJ/h, s `m = 1`: vlk 287,5 kJ/h (0,52 bodu/h), jelen 187,5 kJ/h (2,08 bodu/h), plný žaludek se vyprázdní za `T100 = 2 400 / g` h (vlk 96 h, jelen 24 h). Bez nového parametru z dat druhu; stará hodnota B (679 kJ/h) a A (2 300 kJ/h) odpadá. `m ≠ 1` je otázka R5-27. |
| R5-18 | Chování při plném žaludku | původně A konec `StomachFull` a práh obnovy 0,25, B bez hystereze, C pauza | **ČÁSTEČNĚ ROZHODNUTO (Jan 14. 12. 2026):** krmení končí také plným žaludkem (R5-24 A) a plný žaludek vyřadí Hunt, Eat a Feed (R5-25 A). **Práh nového kandidáta (hystereze) je nová otázka R5-29**; běžící záměr se vyřadí jen při volném místě 0, rozlišení podle `CandidateOrigin.Current` (N-04, ověřeno prototypem). |
| R5-19 | Dopad na Eat a jelena | původně A zásobník jen pro Feed; B zásobník i pro Eat | **ROZHODNUTO Janem 14. 12. 2026: B** (Eat jde přes žaludek, stejný převod pro všechno jídlo). Dopad na řez 3 (sekce 10.3): rigy prováděného Eat doplnit o `VyzivaModule`, trajektorie a hashe beze změny, **fáze 5B**. Faktor pokračování Eat je R5-28. |
| R5-20 | Vlastník a uložení stavu žaludku | **A klíče `stomach_points` a `stomach_updated_tick` deklarované v `OwnedValues` modulu `vyziva`, obnova parametry konstruktoru, žádný nový typ** (doporučení kontroly 32e4b01, M-04); A' stav jen v parametrech konstruktoru bez klíčů (vyžaduje výslovný souhlas Jana); B stav v `potreby`; C trávení každý tik | **OTEVŘENÁ, rozhodnutí Jana chybí.** Doporučení: **A** (vzor `PotrebyModule`: klíče v `OwnedValues`, parametry konstruktoru jako počáteční hodnoty; pravidlo „každou hodnotu vlastní právě jeden modul“, `ROZHODNUTI.md` ř. 157, a kontrola `ModuleGraph` zůstanou splněny). Dopad A: dva klíče `KEY.vyziva.stomach_points` a `KEY.vyziva.stomach_updated_tick` v M03 a v `V1.M03` (změna spec, DEV), změna deklarace `VyzivaModule.Descriptor` a `OrganismDefinition`; žádný nový veřejný typ. Dřívější doporučení A' (bez klíčů) plán nepoužívá. Lazy trávení bez alokace (ODHAD, 0 B ověřit). |
| R5-21 | Kapacity druhů | A potvrdit stávající `PAR.M03.stomach_capacity` jako pracovní; B jen vlka | **ROZHODNUTO Janem 14. 12. 2026: kapacity jsou pracovní hodnoty** (laň 4 500, zajíc 800, vlk 27 600, člověk 6 000, skřet 5 000 kJ); skutečnou velikost určuje konfigurace druhu. DQ-1 na Willage-source se zatím neposílá. |
| R5-22 | Průběh a hodnoty pachu mrtvoly (jen data, Jan 14. 12. 2026) | A lineárně od počátku se stropem (10 m, +5 m za herní hodinu, strop 150 m); B lineárně bez stropu; C nasycení (rychlý růst, pak zpomalení); D prodleva (čerstvá nevoní, růst od hodiny X); hodnoty vždy PRACOVNÍ | **A**: nejjednodušší, čistá aritmetika bez alokace, počátek jako živá laň (10 m), strop brání neomezenému dosahu; kažení (OPEN.38) může křivku později nahradit. Použití pachu při hledání se v řezu 5 neřeší (sekce 8) |
| R5-23 | Vztah hladu a žaludku při krmení | A až E z původního návrhu | **ROZHODNUTO Janem 14. 12. 2026:** stupnice hladu 0 až 100 jednotná, žaludek 0 až 50, 1 bod žaludku = 2 body hladu, kapacita v kJ z konfigurace druhu, hlad se nepočítá 1:1 vůči obsahu a může růst i s prázdným žaludkem; energie potravy určuje kg na bod žaludku. V terminologii recenzenta je to **varianta D** (`μ = ρ`, plný žaludek = 100 bodů hladu); s `A-ρ` při `ρ = 1` se shoduje v normalizovaných bodech, liší se v kJ na bod (kapacita je datum druhu `C`, ne `K100`). Podrobně a čísla v sekci 15.1 a 18.2. |
| R5-24 | Pokračování a konec Feed při konci plným žaludkem | A `ContinuationCostFactor` 0 a konec při hladu 0; B k tomu síla potřeby běžícího Feed podle volného místa | **ROZHODNUTO Janem 14. 12. 2026: A.** Krmení končí hladem 0 (hlad nejde do mínusu), plným žaludkem nebo vyčerpanou mrtvolou; R5-08 a R5-15 C platí. Jednotně pro vlka i jelena: z prázdného žaludku a hladu `H0` se `Sated` dosáhne při žaludku `H0 / 2` (OVĚŘENO, 18.3). |
| R5-25 | Plný žaludek a Hunt, Eat, Feed | A obecný příznak v katalogu; B jen Feed; C krátká pauza | **ROZHODNUTO Janem 14. 12. 2026: A** (`ActivityDefinition.RequiresStomachSpace`, ne vlčí výjimka); ověřeno prototypem: žaludek 40 z 50 (volno 20 %) lov vyřadil, 20 z 50 ne (18.3). |
| R5-26 | Rychlost trávení jako násobek denního výdeje | A `m = 1`; B `m > 1`; C parametr druhu v kJ/h | **NAHRAZENO R5-27:** násobek se po novém převodu vztahuje k `T100`, ne k `DailyEnergyNeedKJ / 24` (vlk 679 kJ/h by byl `m = 2,36`). |
| R5-27 | **Nová:** rychlost trávení `m` (násobek neutrální rychlosti `g / 48` bodu žaludku za hodinu) | A `m = 1` pevně v kódu, bez parametru; B globální parametr (`PAR.M03.digestion_multiplier`); C parametr druhu (data od Willage-source, DQ-1) | **A** pro řez 5: neutrální, odvozeno z dat druhu, platí invariant `hlad + 2 · žaludek = konst.` (OVĚŘENO) a žaludek se vyprázdní právě když se hlad vrátí na `H0`. Změna doporučení proti R5-17 B a R5-26 A je daná novým převodem (vlk 287,5 místo 679 kJ/h). Při `m < 1` zůstává žaludek déle plný (vlk po 24 h: `m = 1` hlad 25 a žaludek 37,5; `m = 0,5` žaludek asi 43,8, ODHAD výpočtem), vyžaduje hysterezi (R5-29); při `m > 1` je organismus hladový s prázdným žaludkem dřív. B nebo C až se skutečnými daty, neschváleno za Jana. |
| R5-28 | **Nová:** faktor pokračování pro Eat (`ContinuationCostFactor`) | A Eat 0 jako Feed; B Eat 1 (dnešní chování řezu 3) | **A**, ale mění chování řezu 3, proto potřebuje souhlas Jana: s faktorem 1 Eat končí při hladu asi 20 a bliká Eat/Idle (OVĚŘENO na základně bez žaludku, tedy existující chování řezu 3, žaludek nic nepřidává); s faktorem 0 jelen dojí do `Sated` při žaludku `H0 / 2` (OVĚŘENO). Jan rozhodl faktor jen pro Feed (R5-15 C). Dopad v 10.3, umístění v 5B. |
| R5-29 | **Nová:** práh pro nového kandidáta při plném žaludku (hystereze) a jeho vliv na start | A `StomachResumeFraction` 0,25; B 0,2 (ODHAD, nezměřeno); C 0 | **A (PRACOVNÍ)**, ale přepočet ukazuje důsledek, který dřív nebyl vidět: po jídle z hladu 100 platí `hlad + 2 · žaludek = 100`, takže nový Hunt, Eat a Feed je možný až při hladu ≥ `100 · f`, tj. 25 při `f = 0,25` (práh startu skóre je asi 24; start se tedy posune o asi 1 bod hladu; výpočet z invariantu, shoduje se s experimentem D: žaludek 40 blokuje, 20 ne). Při `m = 1` hystereze flapping nepotřebuje (OVĚŘENO: 5 startů za 120 h při prahu 0, 0,05 i 0,25); při `m = 0,5` bez prahu 3 101 krátkých startů za 120 h u vlka a 1 995 u jelena (OVĚŘENO), s 0,25 žádný. Doporučení se nemění v hodnotě, mění se důvod (ochrana při `m ≠ 1`); B by ponechala start na 24. |
| R5-30 | **Nová, rozšířená po požadavku Jana (14. 12. 2026):** vyvážení energie. Plný žaludek zruší 100 bodů hladu u každého druhu, ale energie v žaludku pokryje výdej jen vlka 40,6 h z 96 h, jelena 4,0 h z 24 h (poměr `K100 / C` vlk 2,36, zajíc 2,67, člověk 4,38, skřet 4,56, jelen 6,0, kapacity pracovní) | podrobně a s tabulkami v 15.2: **A** kapacita se odvodí z energie (`C = E · T100 / 24`), hlad i `E` zůstanou; **B** doba hladu se odvodí z kapacity (`T100 = 24 · C / E`), mění rozhodnutý `hunger_time_multiplier`; **C** denní energie se odvodí z kapacity (`E = 24 · C / T100`); **D** `E` i `C` se u každého druhu přiblíží geometrickému průměru, hlad zůstane; E (rezerva těla mimo žaludek) zvažováno, mimo rozsah řezu 5 | **A**, neschváleno za Jana: jediná varianta, která nemění rozhodnuté hodnoty (`hunger_time_multiplier` má status rozhodnuto) ani žádný test (OVĚŘENO: 1 531 z 1 531 beze změny), mění jen `PAR.M03.stomach_capacity` (status návrh, žádný test ji nečte); převod `Eat` a `Ingest` pak vychází stejně (OVĚŘENO, poměr 1,00 u všech pěti druhů) a trávení při `m = 1` odpovídá výdeji `E / 24`. Cena: kapacity vlk 65 200 kJ (13 kg masa), člověk 26 300 kJ; skutečné velikosti žaludků neznáme (DQ-1 se neposílá), proto pracovní. |

### 15.1 R5-23: rozhodnutý model a srovnání s variantami recenzenta

**ROZHODNUTO Janem 14. 12. 2026.** Původní návrh variant A až E a jejich tabulky jsou v historii větve (commit `8ea2dcb`); zde zůstává jen rozhodnutý model a jeho vztah k nim. Obecné veličiny: `g` denní přírůstek hladu, `T100 = 2 400 / g` h, `C` kapacita žaludku v kJ (pracovní data druhu), `e` energie potravy (kJ na 100 g).

| Pravidlo | Vzorec | Vlk | Jelen (laň) |
|---|---|---|---|
| Stupnice | hlad 0 až 100, žaludek 0 až 50, 1 bod žaludku = 2 body hladu | totéž | totéž |
| Jeden bod hladu v kJ | `C / 100` | 276 kJ | 45 kJ |
| Jeden bod žaludku v kJ | `C / 50` | 552 kJ | 90 kJ |
| Potrava na bod hladu (kg) | `C / 100 / (e · 10)` | 0,055 kg masa (502 kJ / 100 g), tj. 18,2 bodu na kg | bez energie a hmoty v datech světa, kg se neurčují |
| Plný žaludek | 100 bodů hladu | 27 600 kJ = 5,5 kg masa | 4 500 kJ |
| Z hladu 100, 75, 50, 30 se hlad 0 dosáhne při žaludku | `H0 / 2` | 50, 37,5, 25, 15 (OVĚŘENO prototypem) | 50, 37,5, 25, 15 (OVĚŘENO) |
| Trávení při `m = 1` | `g / 48` bodu žaludku za hodinu | 0,52 bodu/h, plný za 96 h | 2,08 bodu/h, plný za 24 h |
| Růst hladu bez jídla | `g / 24` bodu za hodinu (beze změny) | 1,04/h | 4,17/h |

**Janův příklad** (hlad 75, prázdný žaludek, hlad 0 při žaludku 37,5 z 50, tedy ze 3/4) platí přesně a je OVĚŘEN prototypem pro vlka i jelena. Důsledek (jen dřívější návrat hladu) plyne z invariantu `hlad + 2 · žaludek = konst.` při `m = 1`: po jídle z 75 se hlad vrátí na 75 právě když je žaludek prázdný, za `T100 · 75 / 100` h (vlk 72 h, jelen 18 h; OVĚŘENO křivkou trávení). Poté hlad roste i s prázdným žaludkem.

**Vztah k variantám recenzenta:** model je **varianta D** (`μ = ρ = K100 / C`, plný žaludek = 100 bodů), použitá i pro Eat (R5-19 B), proto odpadá nekonzistence Eat × Feed z původní tabulky 2. S **A-ρ při `ρ = 1`** se shoduje v normalizovaných bodech (plný žaludek pokryje celou stupnici hladu, hlad 0 z libovolného `H0` z prázdného žaludku), liší se v kJ: A-ρ by odvodilo `C = K100` (vlk 65 200 kJ, jeden bod hladu `κ` = 652 kJ), Jan ponechává kapacitu jako datum druhu (vlk 27 600 kJ) a bod hladu je `C / 100` (276 kJ). Cena: energetická bilance není 1:1 (R5-30). N-01 a N-02 jsou tím vyřešeny (hlad 0 je dosažitelný z každého hladu a hlad se po jídle trvale nezasekne na 68).

### 15.2 R5-30: vyvážení energie (návrhy variant, rozhodnutí patří Janovi)

**Zadání Jana (14. 12. 2026):** nesoulad energie musí být srovnán, energie vybalancována tak, aby to sedělo. **Zachovávám závazná rozhodnutí:** hlad 0 až 100 jednotně, žaludek 0 až 50, 1 bod žaludku = 2 body hladu, plný žaludek = 100 bodů hladu, kapacita je datum druhu, krmení končí hladem 0, plným žaludkem nebo vyčerpanou mrtvolou, Eat přes žaludek, plný žaludek blokuje Hunt i Feed. Vše je odvozeno z dat druhu (`E` = `DailyEnergyNeedKJ`, `g` = denní přírůstek hladu, `T100 = 2 400 / g` h, `C` = `StomachCapacityKJ`), žádná konstanta vlka.

**Příčina nesouladu (OVĚŘENO výpočtem a prototypem):** plný žaludek = 100 bodů hladu = energie `K100 = E · T100 / 24`. Pokud `C ≠ K100`, platí `ρ = K100 / C ≠ 1` a Eat přes žaludek (`C / 100` kJ na bod) dává ρ-krát víc bodů hladu než RULE.M03.EatConversion (`κ = E / g` = `K100 / 100` kJ na bod). Tři veličiny jsou tedy svázané **jednou identitou `C = E · T100 / 24`**, přitom mají různý status v M03: `hunger_time_multiplier` (→ `T100`) je **rozhodnuto**, `daily_energy_need` (`E`) a `stomach_capacity` (`C`) jsou **návrh** (pracovní). Jedna z nich se odvodí, nebo se dvě přiblíží. Při splněné identitě platí (OVĚŘENO v tabulkách níže): **(1)** Eat a Ingest dávají tytéž body hladu (poměr 1,00 u všech pěti druhů, tedy se vyřeší i dva převody v `vyziva`, M-03, číselně; kód zůstává dvěma cestami), **(2)** plný žaludek se při `m = 1` vyprázdní za `T100`, přesně za dobu, na kterou jeho energie pokryje výdej, **(3)** trávení při `m = 1` (`C · g / 2 400` kJ/h) je rovno výdeji `E / 24`.

**Co znamenají kg:** sloupec „kg masa“ je energie plného žaludku při jediné hustotě energie v datech repa (maso, 502 kJ / 100 g); rostlinná potrava nemá v datech světa energii ani hmotu, takže u jelena, zajíce a ostatních je to jen ilustrace, ne fakt o žaludku. Skutečné velikosti žaludků neznáme, kapacity jsou pracovní.

**Varianta 0 (srovnání): bez vyvážení**, stav plánu 32e4b01 (prototyp `Exp7`):

| Druh | E (kJ/den) | C (kJ) | kg masa na plný žaludek | hlad 0 → 100 (h) | vyprázdnění plného žaludku (h) | energie žaludku pokryje výdej (h) | body hladu na kg masa | Eat ÷ Ingest |
|---|---|---|---|---|---|---|---|---|
| vlk | 16 300 | 27 600 | 5,50 | 96,0 | 96,0 | 40,6 | 18,2 | 0,42 |
| jelen (laň) | 27 000 | 4 500 | 0,90 | 24,0 | 24,0 | 4,0 | 111,6 | 0,17 |
| zajíc | 3 200 | 800 | 0,16 | 16,0 | 16,0 | 6,0 | 627,5 | 0,38 |
| člověk | 13 150 | 6 000 | 1,20 | 48,0 | 48,0 | 11,0 | 83,7 | 0,23 |
| skřet | 11 400 | 5 000 | 1,00 | 48,0 | 48,0 | 10,5 | 100,4 | 0,22 |

Vlk: 30 bodů hladu za hodinu = 1,65 kg masa za hodinu.

**Varianta A: kapacita se odvodí z energie** (`C = E · T100 / 24` = `K100`; hlad, `T100` a `E` beze změny).

| Druh | E (kJ/den) | C (kJ) | kg masa na plný žaludek | hlad 0 → 100 (h) | vyprázdnění plného žaludku (h) | energie žaludku pokryje výdej (h) | body hladu na kg masa | Eat ÷ Ingest |
|---|---|---|---|---|---|---|---|---|
| vlk | 16 300 | 65 200 | 12,99 | 96,0 | 96,0 | 96,0 | 7,7 | 1,00 |
| jelen (laň) | 27 000 | 27 000 | 5,38 | 24,0 | 24,0 | 24,0 | 18,6 | 1,00 |
| zajíc | 3 200 | 2 133 | 0,42 | 16,0 | 16,0 | 16,0 | 235,3 | 1,00 |
| člověk | 13 150 | 26 300 | 5,24 | 48,0 | 48,0 | 48,0 | 19,1 | 1,00 |
| skřet | 11 400 | 22 800 | 4,54 | 48,0 | 48,0 | 48,0 | 22,0 | 1,00 |

Vlk: 30 bodů/h = 3,90 kg masa za hodinu (jako před modelem žaludku, shodné s EatConversion), mrtvola 60 kg = 4,6 plných nasycení z hladu 100.

**Varianta B: doba hladu se odvodí z kapacity** (`T100 = 24 · C / E`, tedy `g = 100 · E / C`; `C` a `E` beze změny; mění rozhodnutý `hunger_time_multiplier`: vlk 0,847, jelen 0,083, zajíc 0,125, člověk 0,228, skřet 0,219).

| Druh | E (kJ/den) | C (kJ) | kg masa na plný žaludek | hlad 0 → 100 (h) | vyprázdnění plného žaludku (h) | energie žaludku pokryje výdej (h) | body hladu na kg masa | Eat ÷ Ingest |
|---|---|---|---|---|---|---|---|---|
| vlk | 16 300 | 27 600 | 5,50 | 40,6 | 40,6 | 40,6 | 18,2 | 1,00 |
| jelen (laň) | 27 000 | 4 500 | 0,90 | 4,0 | 4,0 | 4,0 | 111,6 | 1,00 |
| zajíc | 3 200 | 800 | 0,16 | 6,0 | 6,0 | 6,0 | 627,5 | 1,00 |
| člověk | 13 150 | 6 000 | 1,20 | 11,0 | 11,0 | 11,0 | 83,7 | 1,00 |
| skřet | 11 400 | 5 000 | 1,00 | 10,5 | 10,5 | 10,5 | 100,4 | 1,00 |

**Varianta C: denní energie se odvodí z kapacity** (`E = 24 · C / T100`; hlad a `C` beze změny).

| Druh | E (kJ/den) | C (kJ) | kg masa na plný žaludek | hlad 0 → 100 (h) | vyprázdnění plného žaludku (h) | energie žaludku pokryje výdej (h) | body hladu na kg masa | Eat ÷ Ingest |
|---|---|---|---|---|---|---|---|---|
| vlk | 6 900 | 27 600 | 5,50 | 96,0 | 96,0 | 96,0 | 18,2 | 1,00 |
| jelen (laň) | 4 500 | 4 500 | 0,90 | 24,0 | 24,0 | 24,0 | 111,6 | 1,00 |
| zajíc | 1 200 | 800 | 0,16 | 16,0 | 16,0 | 16,0 | 627,5 | 1,00 |
| člověk | 3 000 | 6 000 | 1,20 | 48,0 | 48,0 | 48,0 | 83,7 | 1,00 |
| skřet | 2 500 | 5 000 | 1,00 | 48,0 | 48,0 | 48,0 | 100,4 | 1,00 |

**Varianta D: přiblížení obou návrhových hodnot** (`K100' = √(K100 · C)`, tedy `C' = K100'` a `E' = 24 · C' / T100`; hlad a `T100` beze změny; geometrický průměr je mechanické pravidlo bez biologické opory, jde o kompromis).

| Druh | E (kJ/den) | C (kJ) | kg masa na plný žaludek | hlad 0 → 100 (h) | vyprázdnění plného žaludku (h) | energie žaludku pokryje výdej (h) | body hladu na kg masa | Eat ÷ Ingest |
|---|---|---|---|---|---|---|---|---|
| vlk | 10 605 | 42 421 | 8,45 | 96,0 | 96,0 | 96,0 | 11,8 | 1,00 |
| jelen (laň) | 11 023 | 11 023 | 2,20 | 24,0 | 24,0 | 24,0 | 45,5 | 1,00 |
| zajíc | 1 960 | 1 306 | 0,26 | 16,0 | 16,0 | 16,0 | 384,3 | 1,00 |
| člověk | 6 281 | 12 562 | 2,50 | 48,0 | 48,0 | 48,0 | 40,0 | 1,00 |
| skřet | 5 339 | 10 677 | 2,13 | 48,0 | 48,0 | 48,0 | 47,0 | 1,00 |

Vlk: 30 bodů/h = 2,54 kg masa za hodinu.

**Varianta E: energetická rezerva těla mimo žaludek** (zvažováno, nenavrhuji pro řez 5). Žaludek by nesl jen část energie a zbytek `K100 − C` by kryla rezerva (tuk, hmotnost), která se spotřebovává a doplňuje trávením. Nekoliduje se závaznými rozhodnutími, ale vyžaduje nový stav v M03 (rezerva v kJ, vazba na hmotnost a M12 vyhladovění), mění význam hladu (už by nebyl jen energetický deficit) a **neřeší** rozdíl dvou převodů ani poměr ρ, jen mu dává fyzický význam. Patří do pozdějšího řezu M03; do plánu se zapíše jako odložené.

**Dopady variant** (kde je OVĚŘENO, jde o běh celé sady `Willage.Organism.Tests` na kopii repa s upravenými referenčními daty, 14. 12. 2026):

| | 0 | A | B | C | D |
|---|---|---|---|---|---|
| Měněná data | nic | 5 hodnot `stomach_capacity` (návrh) | 5 hodnot `hunger_time_multiplier` (**rozhodnuto**) | 5 hodnot `daily_energy_need` (návrh) | 5 hodnot `stomach_capacity` i `daily_energy_need` (návrh) |
| Testy repa (OVĚŘENO) | 1 531 OK | **1 531 OK, 0 chyb** | 1 517 OK, 14 chyb (M03: sazby hladu po druzích, denní hlad, násobek času, kritická hladina, 2 Eat) | 1 529 OK, 2 chyby (Eat člověk 13 150 a vlk 16 300 kJ, pevné hodnoty v testu) | 1 529 OK, 2 chyby (stejné 2 Eat) |
| Scénáře a rigy řezu 3 | beze změny | beze změny (kapacitu nečte žádný test, grep OVĚŘEN i během) | scénáře projdou, ale hladové doby se mění (jelen 4,0 h z 0 na 100, start Feed či Eat při hladu asi 24 po asi 1 h; ODHAD z čísel, herní dopad NEMĚŘENO) | beze změny (`E` čte jen `VyzivaModule.Eat`) | beze změny |
| M03 spec | beze změny | PAR `stomach_capacity` (hodnoty, status, src), nové RULE `StomachCapacity` (`C = E · T100 / 24`); EatConversion beze změny | PAR `hunger_time_multiplier`, `reference_hunger_hours` (referenční člověk už by nebyl 48 h), kritické hodiny, tabulka sazeb | PAR `daily_energy_need`, tabulka dat | PAR obě, tabulka dat |
| EatConversion a dva převody (M-03) | liší se druhově (0,42 vlk až 0,17 jelen) | **totožné** (1,00) | totožné | totožné | totožné |
| Trávení při `m = 1` | vlk 287,5 kJ/h proti výdeji 679 | = výdej `E / 24` | = výdej | = výdej | = výdej |
| Dopad na Feed | vlk 1,65 kg/h | vlk 3,90 kg/h | 1,65 kg/h | 1,65 kg/h | 2,54 kg/h |
| Realismus dat | kapacity pracovní | kapacity velké (vlk 65 200 kJ, člověk 26 300 kJ; ODHAD, bez zdroje) | hlad extrémně rychlý u malých (jelen 4 h) | `E` člověka 3 000 a laně 4 500 kJ/den (ODHAD: pod obvyklým řádem pro tyto druhy, mimo data) | oba kompromisní |

**Doporučení (jedno): A**, neschváleno za Jana. **Proč:** (1) nemění rozhodnuté hodnoty ani řez 3 (OVĚŘENO: 0 chyb z 1 531), (2) mění jen `stomach_capacity`, který má status návrh a žádný test ho nečte, (3) ponechává `E` (nejblíže veličině, kterou lze doložit) a `T100` (rozhodnuto), (4) srovná Eat a Ingest na tytéž body hladu, takže přepnutí převodu v 5B (9.2 bod 3) nemění množství snězené hmoty, (5) trávení při `m = 1` pak přesně odpovídá výdeji (`E / 24`) a R5-27 A má přímý energetický význam. **Cena:** kapacity jsou velké a nepodložené (DQ-1 se neposílá), plný žaludek vlka je 13 kg masa. Pokud Jan důvěřuje kapacitám víc než `E`, je to **C** nebo kompromis **D**; B nedoporučuji (mění rozhodnuté a je nejdražší). **Implementace pravidla (obecně, bez konstant):** kapacita zůstává datem druhu v konfiguraci, ale u referenčních druhů ji test hlídá proti identitě (`|C − E · T100 / 24| / C < 1e-6`); u cizích druhů s jiným `C` je odchylka dovolená a poměr `ρ` zůstane druhově závislý (dokumentováno v DEV).

**Co se po rozhodnutí přepíše:** čísla v 5.7, 7.2, 15.1 a řádcích R5-17, R5-21, R5-27 (kJ/h), M03 podle tabulky dopadů, DEV 6 a 6a a případně PAR `stomach_capacity` v 7.1; kód se nezačíná.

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

## 17. Kontrola revize (d8c0f10)

Nezávislý skeptický recenzent, 14. 12. 2026, klon `/workspace/audit-3a-clone`, HEAD `d8c0f10` (větev `m06-rez-5`), srovnáno s předchozí verzí `046951e` (K-01 až K-14) a `main` `c2feb9d`. Značení: **OVĚŘENO** = přečteno v repu nebo změřeno vlastním během, **TVRZENO** = převzato od autora bez vlastního ověření, **NEOVĚŘENO** = nešlo ověřit. Experimenty jsem opakoval v kopii `/tmp/exp5c` (mimo repo, kopie autorova `/tmp/exp5b` s mými dodatky); prototyp není kód plánu.

### 17.1 Verdikt

**Spustit až po opravách a po rozhodnutí Jana o R5-23 až R5-26.** Základ plánu (zápisová služba světa, DEV.128, WF.Feed, zásobník) drží; dvě věci blokují start kódu: vztah hladu a žaludku (N-01, N-02, R5-23) a chybějící brzda lovu při plném žaludku (N-03, R5-25). Baseline: `dotnet run -c Release --project cs/Willage.Organism.Tests` na `d8c0f10` **OK 1531, chyb 0** (OVĚŘENO vlastním během); `kontrola_shody.py` exit 0, `--self-test` exit 0 (spuštěno po commitu, sekce 17.5). Build jsem neinspektoval (jen varování CS8509 podle plánu, TVRZENO).

### 17.2 Co sedí (OVĚŘENO)

- Rozhodnutí Jana 14. 12. 2026 plán respektuje v sekcích 0 a 3.1 (R5-15 C, R5-04 B, R5-09 B, pach jen data, hledání a výměna informací odloženy). Jediná textová chyba byla zastaralá řádka R5-04 v tabulce sekce 15 (doporučení A), opraveno (N-13).
- Přepočet vlka z kódu: `GetDailyGrowthAtAverageActivity(Hunger)` = 25, 1 kg při 502 kJ / 100 g = 5 020 kJ = **7,70 bodu**, 100 bodů = **12,99 kg** = 65 200 kJ, plný zásobník 27 600 kJ = **42,3 bodu** (`ReferenceCreatures.cs` ř. 64, `VyzivaModule.cs` ř. 41 až 44; spuštěno v `/tmp/exp5c`).
- Pach: `StimulusRules.EffectiveSmellRadius` (`StimulusRules.cs` ř. 26) a `SpeciesPerception.SmellOutputRadiusM` (`SpeciesPerception.cs` ř. 17, 75; `PerceptionModule.cs` ř. 105) existují; strop 150 m = 10 + 5 · 28 h (28 h < 48 h doba trvání) sedí; organismus pole nečte, regresní test 500 m dává smysl, protože `TryGetNearestResource` nemá dosah (N-12).
- Pevné hashe logů v testech nejsou (grep na `0x`, `expectedHash`, `GoldenHash` prázdný), determinismus se testuje porovnáním dvou běhů; faktor 1 u ostatních činností nemění jejich skóre (OVĚŘENO čtením `ComputeScore`).

### 17.3 Nálezy

| ID | Závažnost | Stav | Nález, důkaz a oprava |
|---|---|---|---|
| N-01 | **Vysoká** | OVĚŘENO (kód, spec, výpočet) | Kapacita zásobníku vlka (27 600 kJ) pokrývá jen 42,3 bodu stupnice hladu 100 (`ReferenceCreatures.cs` ř. 64; stupnice = 4 dny energie = 65 200 kJ). Z hladu nad 42 se jedním krmením hlad 0 a `Sated` nedosáhne, což plán v 5.7 přiznává, ale zároveň doporučuje R5-16 A, R5-17 B, R5-18 A, R5-21 A, které rozpor neřeší. Stejný rozpor mají všechny druhy (poměr stupnice ku kapacitě ρ: vlk 2,36, zajíc 2,67, člověk 4,38, skřet 4,56, jelen 6,0; plný žaludek 16,7 až 42,3 bodu). Spec významu hladu k žaludku nic neříká (M03 ř. 5, 94; `ROZHODNUTI.md` ř. 190, 195, 421). Řešení: nový návrh **R5-23** (sekce 15.1) s variantami A až E a poměrem ρ, obecně z dat druhu. |
| N-02 | **Vysoká** | OVĚŘENO měřením a výpočtem; číselný průběh ODHAD | Doporučení R5-17 B (rychlost trávení = `DailyEnergyNeedKJ / 24`) je neutrální: při okamžitém poklesu hladu platí `H + obsah / κ = konst.`, takže hlad nelze dlouhodobě snížit pod `100 − 100 / ρ`, ať je mrtvola jakkoli velká. Měřeno v `/tmp/exp5c` (hlad 100, mrtvola 5 000 kg, prototyp s hysterezí 25 %, 60 herních hodin): rychlost 679 kJ/h dá ustálený hlad **asi 68** (67,9 až 68,4), `Sated` nikdy; rychlost 2 300 kJ/h (3,4 násobek výdeje) kolísá mezi asi 3 a 28. Pozn.: absolutní hodnota 68 je zatížena chybou prototypu v N-04, závěr „pod asi 58 nikdy“ je výpočet. Konzistence s R5-04 B (trávení hlad neovlivňuje, jen uvolňuje místo) platí, ale pak trávení určuje jen to, jak často lze jíst; k čemu je trávení, je tedy otázka R5-23/R5-26. Oprava: R5-17 B označeno jako podmíněné, nový návrh **R5-26** (rychlost jako násobek výdeje `m`), dotaz DQ-1. |
| N-03 | Střední až vysoká | OVĚŘENO čtením | Plný žaludek brzdí jen Feed (plán 6.3, 5.7). Hunt má v `DecisionModule.Assembly.cs` ř. 329 až 337 jen `HuntPaused` a `Fatigued`; po odstranění pauzy po úlovku (R5-11 A, DEV.128) a při hladu po plném žaludku (vlk 57,7 při A) má Hunt skóre `0,577 − 0,333 > 0`, takže vlk s plným žaludkem zabíjí další kořist, kterou nemůže sníst (Feed je blokovaný). Tvrzení v R5-11 „nízký hlad vypne Hunt“ platí jen při hladu pod asi 33. Oprava: nový návrh **R5-25** (obecná brzda přes katalog, ne vlčí výjimka). |
| N-04 | Střední | OVĚŘENO měřením | Hystereze R5-18: blikání Feed/Idle při prahu 5 % **reprodukováno** (střídání po 70 až 80 tiků od tiku 920). Při prahu 25 % se v mém dosazení do prototypu (nový kandidát blokován při volném místě pod 25 %) **běžící Feed zastavil** při volném místě 24,6 % (tik asi 1 570), i když plán tvrdí „běžící Feed jen volné místo > 0“. Příčina není dohledána do kódu; hodnota příznaku `validateTarget` evidentně nerozlišuje běžící záměr. Oprava: R5-18 doplněno, že výjimka musí být podle `CandidateOrigin.Current` a mít test ve fázi 5B (běžící Feed projde tikem, kdy volné místo klesne pod práh). |
| N-05 | Střední | OVĚŘENO čtením (měření autora TVRZENO) | Vzorec: v kódu je `priority − WeightedCost` (vážený průměr, `ActivityDefinition.cs` ř. 218), `cena / 3` jen při stejných vahách. Změna **není jeden řádek**: `ComputeScore(in IntentCandidate)` nemá definici činnosti; prototyp přidal 3 řádky s lineárním `TryGetActivity` (bez alokace). Doporučeno nést faktor v cenových polích kandidáta s původem `Current` při sestavení (`ExistingIntentOption`), `ComputeScore` beze změny. Odložený Feed po L2 Restu (původ Deferred) platí plnou cenu: po Restu při hladu pod asi 24 nepokračuje (čtením, neměřeno). Hashe a determinismus: ostatní činnosti k = 1 mají skóre identické, prototyp: 1 526 z 1 531 testů prošlo, 5 chyb viz N-10. Opraveno v 5.6. Vzorec je obecný (žádná konstanta vlka). |
| N-06 | Střední | OVĚŘENO měřením (L2) a čtením (L1, L2), částečně neměřeno | Faktor 0 neblokuje nutné činnosti: L1 a L2 jsou vrstvy před skórem (`DecisionModule.cs` ř. 178 až 186, 224 až 262) a Feed není držený. **Měřeno v `/tmp/exp5c`:** po přidání únavy v tiku 300 (stupeň Collapsed, +80 až +800 bodů) přejde Feed v témže tiku na Rest, stejně pro faktor 0 i 1; při stupni Exhausted (+50) Feed pokračuje. Stupeň FullyExhausted přesně nezasažen (přeskok Exhausted → Collapsed mezi 50 a 80 body), spoléhá se na kód. Po vynuceném Restu se Feed za 12 000 tiků nevrátil (Rest běžel celou dobu, neanalyzováno). Vedlejší účinek faktoru 0: Feed vítězí nad Drink, dokud žízeň nepřeroste hlad (žízeň 90 při hladu 100: pití až po 920 tiků krmení; omezeno dobou krmení). Neměřeno: přerušení běžícího Feed žízní uprostřed krmení (autor: tik 2 970, TVRZENO). |
| N-07 | Nízká | OVĚŘENO | Počty: `kontrola_shody.py` na `main` a na větvi: **50** řádků tabulky přechodů, **41** řádků PAR. Plán píše 53 (= 50 + 3 řádky TR.Feed, správný cíl) a „PAR 42“ jen v předchozí verzi `046951e` (ř. 557 starého textu); `d8c0f10` má „PAR počet podle nových řádků“. Správně: po 3 nových řádcích PAR M06 **44** (45 při R5-17 A); graf vlka 33 + 3 = **36**; self-test 14 + 1 = **15** mutací. Opraveno v kritériu 9. |
| N-08 | Nízká | OVĚŘENO | `grep` ze `ZASADY_API.md` 1.10 dá 118 řádků, duplicita jen `DecisionModule` (partial), tedy **117 typů** na `main`. Po řezu 5 bude řádků 119 a typů 118; plán 5.5 počítá +1 (`IWorldCarcassAccess`), ale stav výživy může přidat další veřejný typ (N-09). Doplněno do kritéria 10. |
| N-09 | Střední | OVĚŘENO grepem a čtením | `IVyziva` má **jedinou implementaci** `VyzivaModule`; žádná testovací implementace neexistuje (`TestModule.cs` ř. 22 je jen komentář), dopad „každá testovací implementace“ je tedy nulový. Skutečný dopad je jinde: `VyzivaModule.OwnedValues` je prázdné a statický `Descriptor` bez klíčů, `OrganismDefinition.cs` ř. 122 a 151 porovnává deklaraci s modulem, `ReferenceCreatures.cs` ř. 189 a 193 `Descriptor` používají (následují automaticky). `ExportState` mají jen `DecisionModule` a `ActivitiesModule`; `potreby` ani `pohyb` ho nemají, stav se obnovuje parametry konstruktoru (vzor `PotrebyModule(..., hunger:, thirst:)`). Plánované „Export/Import `vyziva`“ proto buď přidá nový veřejný typ stavu (+1 typ, nezapočten v 5.5), nebo se použije vzor parametrů konstruktoru. Doporučení: konstruktorové parametry, bez nového typu; patří k R5-20. |
| N-10 | Nízká | OVĚŘENO měřením | 2 chyby integračního testu 4B (`ActivitiesTests.Slice4B.cs` ř. 485, zpoždění 0 a 30) **příčina nalezena:** `huntHeld` zůstane `true`, ale počet událostí `IntentSelected` s Hunt je **2 místo 1** (měřeno, zpoždění 0: tik 543, zpoždění 30: tik 569). Po úlovku už nebrání druhému lovu pauza a scénový harness (`HuntScene.Step`, ř. 315 až 322) odstraní jelena a nastaví `DeerAlive = false` až po kroku, takže v tiku úlovku přepočet znovu zvolí Hunt. Je to potvrzení rizika R5-03 (ohlášení usmrcení musí proběhnout před `NotifyEvent` a svět musí kořist odebrat ve stejném kroku) a důvod, proč musí fáze 5A upravit harness. Zbývá v 5A potvrdit, na jakou entitu se druhý Hunt zvolil (neměřeno). |
| N-11 | Nízká | OVĚŘENO čtením skriptu (nespuštěno) | Řádek `feed_continuation_cost_factor` s `default=0 pro Feed, 1 pro ostatni` by `kontrola_shody.py` odmítl (`default` se porovnává s kódem, `codeval=` ho přebije; `check_par` ř. 121 až 160). Řádek `feed_resume_stomach_fraction` měl `code=DecisionParameters.cs`, soubor neexistuje (`DecisionParameters` je v `DecisionTrace.cs` ř. 248). Opraveno v 7.1. |
| N-12 | Nízká | OVĚŘENO čtením | Pach: viz 17.2. Doplněno, že vstup čichu vlka 120 m uvedený v 5.8 je TVRZENO, nepřečetl jsem ho. Řádky PAR M14 jsou mimo kontrolu skriptu, `code=none`. |
| N-13 | Střední | OVĚŘENO | Úplnost a soulad bodů R5-16 až R5-22: (a) R5-04 v tabulce sekce 15 měla stále doporučení A, opraveno na ROZHODNUTO B; (b) R5-17 B závisí na N-02, R5-18 na N-04, R5-21 (kapacity jako data) je překonáno R5-23 (kapacita odvozená z ρ); (c) R5-19 A (Eat bez žaludku) znamená, že jelen jí jinak než vlk, což odporuje Janově požadavku obecnosti; (d) chyběla rozhodnutí: R5-23 (vztah hladu a žaludku), R5-24 (skóre při plném žaludku), R5-25 (brzda lovu), R5-26 (rychlost trávení), dotaz DQ-1; (e) R5-08 „konec při hladu 0“ je nově v rozporu se záměrem Jana „do plného žaludku“ (R5-23). Janovým rozhodnutím plán jinak neprotiřečí. |
| N-14 | Nízká | OVĚŘENO | Plán používá vlčí čísla jako konstanty (42 bodů, 7,70 b./kg, 679 kJ/h, 0,25, 2 300). Jsou správně jako příklad; vzorce jsou obecné (`κ = E / g`, `K100 = 100 κ`, `ρ = K100 / C`). Doplněna věta v 5.6 a 5.7 a tabulky vlk, jelen, zajíc v 15.1. |

NEOVĚŘENO: výkon a 0 B budoucího kódu, rozšíření generátoru grafu na 36 přechodů, přerušení běžícího Feed žízní uprostřed krmení (jen TVRZENO autorem), přesná příčina druhého Hunt v N-10, FullyExhausted přímo, skutečná velikost jedné porce a doba trávení druhů (DQ-1).

### 17.4 Dotaz pro Willage-source (DQ-1, nejde o rozhodnutí)

Bez vymýšlení faktů potřebujeme: (1) kolik organismu (vlk, jelen, zajíc, člověk) se vejde najednou, v kg nebo v násobcích denní potřeby; (2) jak dlouho se jídlo tráví a zda je rychlost větší než výdej; (3) zda stupnice hladu 100 (doba bez jídla) má odpovídat násobku obsahu žaludku (Janův nápad „dvojnásobek“) nebo energii celé stupnice. Do odpovědi se doplní `ρ` a `m` jako data druhu.

### 17.5 Provedené opravy v plánu

Zastaralé doporučení R5-04, číslo PAR 44 a grep 119 v kritériích, opis „jeden řádek v ComputeScore“ (5.6), kód řádků PAR (`codeval`, `DecisionTrace.cs`), hlavička a značení (R5-26, sekce 17), poznámky u R5-17 a R5-18, nové body R5-23 až R5-26 a sekce 15.1, tato sekce. Zásadní doporučení R5-01 až R5-22 jsem nepřepsal.

## 18. Revize 2 po rozhodnutích Jana (14. 12. 2026) a po kontrole 8ea2dcb

Autor plánu (Willage-manager). Značení: **OVĚŘENO** = spuštěno nebo přečteno v repu tento den, **ODHAD** = výpočet nebo úsudek bez měření, **NEMĚŘENO** = nezkoušeno. Experimenty běžely v prototypu mimo repo (`/tmp/exp5d`, kopie `/tmp/exp5b` s mými úpravami `IVyziva`, `VyzivaModule`, katalogu činností, `DecisionModule` a `StepFeed`/Eat); prototyp **není kód plánu** a do repa se nedostal. Vlk je jen vzorek, čísla jsou na vlkovi a na jelenovi (laň).

### 18.1 Rozhodnutí Jana a kde jsou v plánu

| Rozhodnutí (Jan 14. 12. 2026) | Kde |
|---|---|
| Hlad 0 až 100 jednotně, žaludek 0 až 50, 1 bod žaludku = 2 body hladu, kapacita z dat druhu, hlad ne 1:1 vůči obsahu, energie potravy určuje kg na bod (R5-16, R5-23) | 3.1 (15), 5.7, 15.1, 18.2 |
| Krmení končí hladem 0, plným žaludkem nebo vyčerpanou mrtvolou; R5-24 A, R5-08 a R5-15 C platí | 3.1 (16), 5.7, 6.1 |
| Eat přes žaludek, R5-19 B | 3.1 (17), 9.2, 10.3, 18.4 |
| Plný žaludek vyřadí lov, Eat i Feed obecným příznakem, R5-25 A | 3.1 (18), 5.7, 6.3 |
| Kapacity pracovní (R5-21), DQ-1 se neposílá | 3.1 (19), 15 |
| Obecné pravidlo: vlk je jen vzorek | 3.1 (20), 5.7, 15.1 |

### 18.2 Model (shrnutí)

Vzorce a tabulka vlk × jelen jsou v 5.7 a 15.1. Jádro: `1 bod hladu = C / 100` kJ, `1 bod žaludku = C / 50` kJ, `kg na bod hladu = C / 100 / (e · 10)`, příjem `p ≤ min(hlad, 2 · volné místo)`, trávení `m · g / 48` bodu žaludku za hodinu (`m = 1`). Žádná konstanta vlka v pravidlech, vlk a jelen se liší jen daty druhu (`C`, `g`, `e`).

### 18.3 Experiment (prototyp mimo repo, 14. 12. 2026)

| Co | Výsledek | Stav |
|---|---|---|
| Feed vlka, mrtvola 100 kg, z hladu 100 / 75 / 50 / 30 z prázdného žaludku, `m = 1` | `Sated` při hladu 0 a žaludku **50 / 37,5 / 25 / 15**; snědeno 5,70 / 4,27 / 2,85 / 1,71 kg; 1 start, žádný krátký; `Sated` v tiku 2 079 / 1 562 / 1 044 / 629 (včetně dojití k mrtvole, 600 tiků = 1 herní hodina) | OVĚŘENO |
| Eat jelena (pastva) z hladu 100 / 75 / 50 / 30, faktor pokračování 0 | `Sated` při žaludku 50 / 37,5 / 25 / 15; 1 až 2 starty; tik 3 797 / 2 851 / 1 904 / 1 146 | OVĚŘENO |
| Eat jelena, faktor 1 (dnešní skóre) | končí při hladu asi 20 (žaludek 40 / 27,5 / 15,1 / 5), pak bliká Eat/Idle (4 / 8 / 13 / 31 startů za 6 000 tiků); **stejně i základna bez žaludku** (řez 3), žaludek tedy nic nepřidává ani neubírá | OVĚŘENO |
| Trávení bez potravy ze žaludku 50 a hladu 0, `m = 1` | vlk: hlad 12,5 / 25 / 50 / 100 za 12 / 24 / 48 / 96 h, žaludek 43,7 / 37,5 / 25 / 0; jelen totéž za 3 / 6 / 12 / 24 h; invariant `hlad + 2 · žaludek = 100` | OVĚŘENO |
| Blokování lovu, vlk hlad 80, jelen 60 m | žaludek 0 a 20 z 50: Hunt zvolen; **40 z 50 (volno 20 % pod prahem 25 %) a 50: Idle, kandidát Hunt nepřípustný** | OVĚŘENO |
| Blikání, vlk 1 000 kg mrtvoly 120 h | `m = 1`: 5 startů při prahu 0, 0,05 i 0,25 (žádné flapping); `m = 2`: totéž; `m = 0,5`: prah 0 dá **3 101 krátkých startů**, 0,05 žádný krátký (10 startů), 0,25 žádný (3 starty) | OVĚŘENO |
| Blikání, jelen Eat 48 h | `m = 0,5`: prah 0 dá 1 787 (faktor 1) a 1 995 (faktor 0) krátkých startů, prah 0,25 žádný; `m = 1` a faktor 0: 7 startů, žádný krátký | OVĚŘENO |
| Přerušení Feed | žízeň 85: nejdřív Drink, Feed až po napití (tik 1 940); útěk v tiku 300: Feed → Escape → Feed v tiku 340 a `Sated` v 2 167; únava (Rest): Feed nezačne | OVĚŘENO (návrat Feed po vynuceném Restu v delším okně NEMĚŘENO) |
| Běžící Feed projde tikem s volným místem pod prahem (N-04) | v prototypu po opravě rozlišení podle původu kandidáta ano (jeden start, žádný krátký) | OVĚŘENO v prototypu, v plánu test v 5B |
| 0 B v ustáleném kroku, 1 000 entit pod 2,5 ms, determinismus dvou běhů s trávením | NEMĚŘENO (prototyp neměřil), plán drží kritéria ve 10 | ODHAD |
| kg potravy jelena | pastva nemá v datech světa energii ani hmotu | NEMĚŘENO |
| Hodnoty `FeedEffectPointsPerGameHour` 30 a `EatEffectPointsPerGameHour` 20, kapacity | pracovní, bez zdroje | ODHAD |

### 18.4 Dopad Eat přes žaludek na řez 3 a fáze

Podrobně v 10.3. Shrnutí: Eat se zavádí **ve fázi 5B**, ne v 5A. 5A je samostatný celek (Feed, mrtvola, pauza) bez stavu žaludku a nemění žádné chování řezu 3. V 5B se do 7 rigů s prováděným Eat doplní `VyzivaModule` jelena; trajektorie hladu při Eat se nemění, dokud žaludek není plný, z prázdného žaludku a při `m = 1` se plný dosáhne nejdřív při hladu 0, takže scénáře jelena a determinismus zůstávají. Pevné hashe logů v testech nejsou (OVĚŘENO grepem, N-07 recenzenta). Jediná změna chování, kterou by plán navrhoval navíc, je faktor 0 pro Eat (R5-28), a ta čeká na Jana.

### 18.5 Dispozice nálezů kontroly (N-01 až N-14)

| ID | Dispozice |
|---|---|
| N-01, N-02 | Vyřešeno rozhodnutím Jana (varianta D, 15.1): hlad 0 je dosažitelný z každého hladu z prázdného žaludku, ověřeno (18.3). |
| N-03 | R5-25 A, příznak `RequiresStomachSpace` pro Hunt, Eat i Feed (5.7, 6.3), ověřeno v prototypu. |
| N-04 | Přijato: rozlišení podle `CandidateOrigin.Current`; chybu prototypu (rozlišení podle `validateTarget`) jsem reprodukoval (nic neblokovalo) a opravil; test v 5B (10.1). |
| N-05 | Přijato: faktor se nese v cenových polích kandidáta s původem `Current` při sestavení (`ExistingIntentOption`), `ComputeScore` beze změny (5.6 podle kontroly). Odložený Feed po Restu platí plnou cenu (jen čtením, NEMĚŘENO). |
| N-06 | Přijato: L1 a L2 jsou před skórem, faktor 0 je neblokuje; zkoušeno žízeň, útěk a únava (18.3); FullyExhausted přímo NEMĚŘENO. |
| N-07, N-08 | Přijato: PAR 44, přechody 53, graf vlka 36, self-test 15, typů 118 a řádků 119 (5.5, 7.1). |
| N-09 | Přijato částečně: žádný nový typ, stav obnovený parametry konstruktoru; klíče v `OwnedValues` podle M-04 (5.4, R5-20 otevřená); `IVyziva` má jedinou implementaci (5.5). |
| N-10 | Přijato jako oprava harnessu testu 4B ve fázi 5A (hlášení usmrcení před `NotifyEvent`, svět odebere kořist ve stejném kroku), beze změny rozsahu. |
| N-11 | Přijato: řádky PAR s `codeval=`, `DecisionParameters` v `DecisionTrace.cs` (7.1). |
| N-12 | Pach beze změny (jen data, regresní test dosahu 500 m); vstup čichu vlka 120 m zůstává TVRZENO. |
| N-13 | Rozpory (R5-19, R5-08, R5-21, chybějící R5-23 až R5-26) vyřešeny rozhodnutími Jana a přepsanými řádky sekce 15. |
| N-14 | Přijato: vzorce obecné, vlk a jelen jako příklady (5.7, 15.1). |

### 18.6 Nové otázky (R5-27 až R5-30, neschváleno za Jana)

Podrobně v tabulce sekce 15. Souhrn s doporučením:

| ID | Otázka | Doporučení |
|---|---|---|
| R5-27 | Rychlost trávení `m`: doporučení se **mění** (neutrální `g / 48` bodu žaludku za hodinu, vlk 287,5 kJ/h místo 679) | A `m = 1` bez parametru; parametr až s daty |
| R5-28 | Faktor pokračování 0 i pro Eat (mění chování řezu 3: Eat dnes končí při hladu asi 20) | A, po souhlasu Jana |
| R5-29 | Práh nového kandidáta při plném žaludku: při `m = 1` zbytečný, ale po jídle z hladu 100 posune start o asi 1 bod (25 místo 24) | A 0,25 pracovně (B 0,2 ODHAD) |
| R5-30 | Vyvážení energie (poměr `K100 / C` je druhově závislý, vlk 2,36 až jelen 6,0); rozšířeno požadavkem Jana 14. 12. 2026, varianty A až E v 15.2 | A (kapacita se odvodí z energie), neschváleno za Jana |

### 18.7 Co zůstává otevřené

DQ-1 (skutečné velikosti žaludku, rychlost trávení, vztah stupnice hladu k žaludku) se neposílá; kapacity a hodnoty `FeedEffectPointsPerGameHour` a `EatEffectPointsPerGameHour` jsou pracovní. Hledání zdrojů touláním a pamětí a výměna informací ve skupině zůstávají v sekci 8.


### 17.6 Kontrola 32e4b01

Nezávislý skeptický recenzent, 14. 12. 2026, klon /workspace/audit-3a-clone, HEAD 32e4b01 (větev m06-rez-5), srovnáno s 8ea2dcb a main c2feb9d. Prototyp autora /tmp/exp5d jsem znovu spustil (výstupy níže), MiniMax kód jsem nečetl. Značení jako v 17.3.

#### Verdikt

**Spustit až po rozhodnutí Jana o otevřených otázkách; plán zatím není připravený ke schválení bez výhrad.** Věrnost rozhodnutí Jana je dobrá, model žaludku 0 až 50 je zapracován správně a čísla modelu sedí. Blokují tři věci: (1) dvě fáze 5A porušují rozhodnutí o Eat a žaludku, pokud se neupřesní (M-01); (2) R5-20 A' ruší deklarované klíče stavu bez rozhodnutí Jana a bez ověření pravidla vlastnictví (M-04); (3) R5-30 odhaluje skutečný důsledek (energetická bilance není 1:1 a liší se mezi druhy), který Jan má vidět jako rozhodnutí, ne jen jako DEV zápis (M-02).

#### Co sedí (OVĚŘENO)

- Přepočet modelu z dat ReferenceCreatures: vlk C 27 600 kJ, 1 bod hladu = 276 kJ, 1 bod žaludku = 552 kJ; jelen 45 kJ a 90 kJ. Vlk: 1 kg masa (5 020 kJ) = 18,2 bodu hladu, podle RULE.M03.EatConversion 7,70, poměr 2,36. Plný žaludek vlka 5,5 kg masa.
- Neutrální trávení g / 48 bodu žaludku za hodinu: vlk 0,521 bodu/h = 287,5 kJ/h, jelen 2,083 bodu/h = 187,5 kJ/h; plný žaludek se vyprázdní za T100 = 2 400 / g, tedy 96 h vlk a 24 h jelen. Běh /tmp/exp5d část C to potvrzuje (vlk hlad 12,5 / 25 / 50 / 100 za 12 / 24 / 48 / 96 h, žaludek 43,7 / 37,5 / 25 / 0; jelen totéž za 3 / 6 / 12 / 24 h).
- Část A a B prototypu: z prázdného žaludku skončí Feed vlka i Eat jelena (faktor 0) Sated při hladu 0 a žaludku 50 / 37,5 / 25 / 15 pro hlad 100 / 75 / 50 / 30. Janův příklad (hlad 0 při 3/4 žaludku z hladu 75) platí.
- Eat jelena s faktorem 1 končí při hladu asi 20 a bliká Eat/Idle stejně se žaludkem i bez něj (část B a G), takže žaludek sám chování řezu 3 nemění, dokud není plný.
- Rigy s prováděným Eat: 7 míst s eatEffectPointsPerGameHour (ActivitiesTests.cs 1, Slice3B 4, Audit3B 1, Slice4B 1). Pevné hashe logů v testech nejsou (grep prázdný).
- Počty: PAR 44, přechody 53, graf vlka 36, self-test 15 mutací, 118 typů (119 řádků grepu) jsou v plánu uvedeny správně (7.1, 10.5). Kontrola_shody.py po commitu viz konec sekce.
- Blokování lovu plným žaludkem (část D): žaludek 40 z 50 a 50 z 50 Hunt nepustí, 0 a 20 pustí. Blikání při m = 0,5 bez prahu (vlk 3 101, jelen 1 995 krátkých startů) a jeho odstranění prahem 0,25 se reprodukovalo.
- Rozhodnutí Jana jsou v 3.1 bodech 15 až 20 zapsána věrně a plán je neotevírá; R5-24 A, R5-19 B, R5-25 A a pracovní kapacity jsou označeny jako ROZHODNUTO.

#### Nálezy

| ID | Závažnost | Stav | Nález, důkaz a oprava |
|---|---|---|---|
| M-01 | **Vysoká** | OVĚŘENO čtením plánu | Fázování odporuje rozhodnutím. 9.1 bod 4: 5A provádí StepFeed **bez stavu žaludku**, ale s převodem HungerPointsPerKg = e · 10 / (C / 100), tedy s převodem, který bez žaludku nemá strop. 5A je podle 9.1 samostatně zelená a mezi-audit po 5A (R5-01 B) ji posuzuje, takže mezistav by měl Feed, který snižuje hlad 2,36krát rychleji na kg než EatConversion, a žádný žaludek, ačkoli Jan rozhodl žaludek už v řezu 5 (R5-09 B). Navíc 5A mění převod hmoty, aniž by to 9.1 označilo jako dočasné. Oprava návrhu (bez rozhodnutí za Jana): buď 5A použije pro hmotu převod EatConversion a žaludek i nový převod přijdou spolu v 5B, nebo 5A zahrne žaludek. Plán to musí říct výslovně; rozhodnutí o pořadí fází je vnitřní, ale mezistav nesmí odporovat rozhodnutí. |
| M-02 | **Vysoká** | OVĚŘENO výpočtem | R5-30 je správně, ale podceňuje rozsah. Převod „1 bod hladu = C / 100 kJ“ znamená, že poměr vůči RULE.M03.EatConversion je ρ = K100 / C a **liší se podle druhu**: vlk 2,36, zajíc 2,67, člověk 4,38, skřet 4,56, jelen (laň) 6,0 (kapacity pracovní). Plné jídlo zruší hlad 100, který odpovídá T100 hodinám výdeje, zatímco energie v žaludku pokryje jen C / (E / 24) hodin výdeje: vlk 27 600 / 679 = 40,6 h proti 96 h, jelen 4 500 / 1 125 = 4,0 h proti 24 h. Energetická bilance tedy není 1:1 a poměr není jednotný mezi druhy, přestože stupnice hladu a žaludku jednotné jsou. Jan rozhodl „hlad se nepočítá 1:1“, ale poměr závislý na druhu z pracovních kapacit z rozhodnutí přímo neplyne. Doporučení: předložit Janovi jako rozhodnutí (R5-30), ne jen DEV zápis; buď přijmout poměr podle pracovních kapacit, nebo kapacity odvodit z K100 (pak by poměr byl jednotný, což Jan zamítl ponecháním kapacity jako data druhu). |
| M-03 | Střední | OVĚŘENO čtením kódu | IVyziva.Eat zůstává a používá EatConversion, aktivity ho nepoužívají (StepEatDrink volá Decision.Needs.SatisfyNeed, ActivitiesModule.cs ř. 538). Vznikají dva převody jídla na hlad v jednom modulu vyziva: veřejné Eat (7,70 bodu na kg u vlka) a Ingest pro aktivity (18,2). Kdo zavolá Eat zvenčí (hostitel, testy M03), dostane jiný výsledek než organismus při jídle. Plán to uvádí v R5-30 A, ale nenavrhuje, jak se tomu vyhnout. Doporučení: v DEV zapsat a v XML dokumentaci IVyziva.Eat uvést, že aktivity používají Ingest; odstranění Eat (B) je změna povrchu a patří Janovi. |
| M-04 | Střední | OVĚŘENO čtením | R5-20 A' (stav žaludku v parametrech konstruktoru, bez klíčů) autor změnil bez přepočtu a bez rozhodnutí Jana, s odvoláním na N-09. N-09 doporučilo konstruktorové parametry místo nového veřejného typu, ale **ne zrušení klíčů**. PotrebyModule deklaruje klíče v OwnedValues a parametry konstruktoru jsou jen jejich počáteční hodnoty (PotrebyModule.cs ř. 70 až 88), takže vzor „jako potreby“ bez klíčů neplatí. Pravidlo řezů (3.1 bod 9) zakazuje mrtvé klíče, ne klíče vůbec; pravidlo vlastnictví (ROZHODNUTI.md ř. 157: každou hodnotu vlastní právě jeden modul) mluví o vlastnictví hodnot. Stav žaludku bez klíče není vidět v deklaraci modulu ani v kontrole ModuleGraph. Doporučení: klíče stomach_points a stomach_updated_tick deklarovat v OwnedValues a obnovovat parametry konstruktoru (žádný nový typ), nebo Jan výslovně schválí stav bez klíčů. Opraveno znění 5.4. |
| M-05 | Střední | OVĚŘENO čtením plánu | Chybí otázka k současnému hladu 0 a plnému žaludku. Při hladu 100 z prázdného žaludku nastanou oba konce v témže tiku; plán 6.1 dává přednost Sated (pořadí 1 před 3), prototyp to tak dělá (část A: hlad 0,0, žaludek 50,0). To je v pořádku, ale log a testy mají tento případ výslovně pokrýt (důvod Sated, ne StomachFull). Doplnit do testů 10.1, ne jako rozhodnutí. |
| M-06 | Nízká | OVĚŘENO | Počty a kritéria sedí (viz výše). Zastaralé zůstaly texty: hlavička a značení (R5-26), 3.2 (otevřené R5-16 až R5-21), 4.3 (zásobník pro Eat mimo rozsah, přitom R5-19 B), 7.2 (7,70 bodu na kg, 3,9 kg/h, 42 bodů, 4,6 vlka), 10.1 a rizika (EatConversion, 7,70), 10.2 (hlad do asi 42), 9.1 (příčina 4B neověřena), kritérium 10 (případný nový typ). Opraveno přímo v plánu. |
| M-07 | Nízká | OVĚŘENO výpočtem | Důsledek nového převodu pro hmotu: 30 bodů hladu za hodinu odpovídá asi 1,65 kg masa za hodinu (dřív 3,9), mrtvola 60 kg odpovídá asi 10,9 plným nasycením vlka z hladu 100 (dřív 4,6). Opraveno v 7.2. Není to chyba modelu, jen zastaralá čísla. |
| M-08 | Nízká | OVĚŘENO během prototypu | Prototyp počítá „konce plným žaludkem“ podle volného místa v tiku konce, takže konec Sated při současném plném žaludku (hlad 100) je započten jako plný žaludek (část A, H0 = 100: „plnym zaludkem 1“). Tvrzení plánu o Sated tím není vyvráceno, ale čísla prototypu o důvodech konce nelze brát jako důkaz důvodu. Test v repu má kontrolovat CompletionReason. |
| M-09 | Nízká | OVĚŘENO čtením | R5-28 (faktor 0 i pro Eat) mění chování řezu 3 a plán to správně označuje jako čekající na Jana. Doporučení A je rozumné kvůli jednotnosti s Feed, ale není nutné pro řez 5; pokud Jan nerozhodne, zůstává Eat s faktorem 1 a končí při hladu asi 20 (existující chování). |
| M-10 | Nízká | OVĚŘENO během prototypu | R5-29: při m = 1 hystereze nic nemění (5 startů při prahu 0, 0,05 i 0,25). Práh 0,25 posune start nového kandidáta na hlad 25, tedy asi o 1 bod nad práh skóre 24. Doporučení 0,25 jako pracovní je přijatelné; hodnota není rozhodnutí. |
| M-11 | Nízká | OVĚŘENO čtením | R5-27 A (m = 1 bez parametru) je konzistentní s modelem a invariantem hlad + 2 · žaludek. Doporučení je rozumné; m ≠ 1 zůstává otevřené bez dat (DQ-1 se neposílá). |

NEOVĚŘENO: 0 B a výkon budoucího kódu, návrat Feed po vynuceném Restu, chování při m < 1 mimo prototyp, skutečné kapacity druhů.

#### Otevřené otázky pro Jana po této kontrole

R5-20 (uložení stavu žaludku: klíče + konstruktor, nebo bez klíčů), R5-22 (pach), R5-27 (m), R5-28 (faktor Eat), R5-29 (práh), R5-30 (poměr vůči EatConversion, navíc závislý na druhu). Fázování 5A (M-01) je věc plánu, ne rozhodnutí Jana, ale musí být opraveno před startem kódu.

## 19. Revize 3: oprava po kontrole 32e4b01 a vyvážení energie (14. 12. 2026)

Autor plánu (Willage-manager). Značení jako v sekci 18. Prototypy mimo repo: `/tmp/v530` (celá sada testů na kopii repa s upravenými referenčními daty, varianty 0, A, B, C, D) a `/tmp/v530s` (prototyp `VyzivaModule` z `/tmp/exp5d` s výpisem `Exp7`: kapacita, kg na plný žaludek, doba hladu, doba vyprázdnění, krmení z hladu 100 a 50 do `Sated`, poměr převodu `Eat` a `Ingest`). Prototyp není kód plánu.

### 19.1 Dispozice nálezů M-01 až M-11

| ID | Dispozice |
|---|---|
| M-01 | **Opraveno, zvolena možnost „5A bez nového převodu“.** 5A převádí Feed podle stávajícího RULE.M03.EatConversion (`HungerPointsPerKg = e · 10 · g / E`, hlad přes `SatisfyNeed` jako Eat), žaludek i převod přes něj přicházejí spolu v 5B (9.1 bod 4, 9.2 bod 3, 6.1). **Zdůvodnění:** (a) mezistav po 5A nezavádí žádný nový převod a neodporuje rozhodnutím Jana (Eat i Feed jdou stejnou stávající cestou, žaludek není napůl); (b) Eat se mění až v 5B, takže 5A nemění nic z řezu 3; (c) při vyvážení podle R5-30 (A až D) jsou oba vzorce totožné (OVĚŘENO, poměr 1,00 u pěti druhů), takže přepnutí v 5B nemění množství snězené hmoty ani testy Feed z 5A; (d) alternativa „5A se žaludkem“ by do první fáze natlačila změnu Eat a rozhraní `IVyziva` a zhoršila izolaci mezi-auditu 5A. Cena: dočasný vzorec v 5A (testovaný) a test rovnosti obou vzorců v 5B. |
| M-02 | **Rozšířeno a rozpracováno:** R5-30 je rozhodnutí Jana s variantami A až E (15.2); poměr `K100 / C` je druhově závislý (vlk 2,36, zajíc 2,67, člověk 4,38, skřet 4,56, jelen 6,0), zdůvodněn přes identitu `C = E · T100 / 24`. |
| M-03 | **Opraveno:** DEV 6a v sekci 11, XML dokumentace `IVyziva.Eat` v 9.2 bod 1, test rovnosti `HungerPointsPerKg` a převodu `Eat`; odstranění `Eat` ponecháno Janovi. |
| M-04 | **R5-20 ponechána jako otevřená otázka s doporučením recenzenta** (klíče `stomach_points` a `stomach_updated_tick` v `OwnedValues`, obnova konstruktorem, bez nového typu): řádek R5-20, 5.4, 5.5, 12. Varianta bez klíčů jen s výslovným souhlasem Jana. |
| M-05 | **Opraveno:** test souběhu hladu 0 a plného žaludku (důvod `Sated`, kontrola `CompletionReason`) v 6.1 a 10.1. |
| M-06, M-07 | Opravy čísel provedl recenzent přímo v plánu; přepočet kg za hodinu (30 bodů/h = 1,65 kg/h při převodu přes žaludek, 3,90 kg/h při EatConversion) jsem ověřil prototypem, platí v obou režimech podle R5-30. |
| M-08 | **Opraveno:** test v repu kontroluje `CompletionReason`, čísla prototypu o důvodech konce nejsou důkaz (6.1). |
| M-09, M-10, M-11 | Beze změny: R5-28, R5-29 a R5-27 zůstávají otevřené a doporučení se neměnila. |

### 19.2 Experiment k R5-30 (OVĚŘENO spuštěním, 14. 12. 2026)

- **Kontrola hodnot:** vlk, jelen, zajíc, člověk, skřet (údaje v tabulkách 15.2). Při splněné identitě `C = E · T100 / 24` se **Eat a Ingest rovnají** (poměr 1,000 u všech pěti druhů ve variantách A, B, C, D; ve stavu bez vyvážení 0,42 vlk, 0,17 jelen, 0,38 zajíc, 0,23 člověk, 0,22 skřet) a **vyprázdnění plného žaludku se rovná době pokrytí výdeje** (vlk 96 h, jelen 24 h, zajíc 16 h, člověk 48 h, skřet 48 h; bez vyvážení 40,6, 4,0, 6,0, 11,0, 10,5 h).
- **Krmení z hladu 100 a 50** z prázdného žaludku končí ve všech variantách hladem 0 při žaludku 50 a 25 (OVĚŘENO pro 5 druhů × 5 variant), množství masa je `100 / (body hladu na kg)`: vlk ve stavu bez vyvážení 5,50 / 2,75 kg, A 12,99 / 6,49 kg, D 8,45 / 4,23 kg.
- **Sada testů repa** (kopie, upravená referenční data): 0 → 1 531 OK; A → 1 531 OK; B → 1 517 OK, 14 chyb (M03: sazby hladu, denní hlad, násobek času, kritická hladina, 2 Eat); C → 1 529 OK, 2 chyby; D → 1 529 OK, 2 chyby (2 Eat s pevnými hodnotami 13 150 a 16 300 kJ).
- **NEMĚŘENO:** herní dopad B a D na chování jelena, skutečné velikosti žaludků a energie rostlinné potravy (v datech světa nejsou), 0 B a výkon, vliv na SCN.12 po volbě.

### 19.3 Otevřené po této revizi

R5-20, R5-22, R5-27, R5-28, R5-29 beze změny, R5-30 čeká na výběr varianty (doporučení A). Kód se nezačíná.
