# Moduly organismu — návrh

> **Záznam diskuse.** Platná rozhodnutí jsou od 2026-12-05 (otázka 11, Jan, t1301u) v souborech modulů ve složkách `M01_identita/` až `M20_chov/` (jeden soubor na modul, společné v [Spolecne.md](Spolecne.md)); rozcestník je [Organismus.md](Organismus.md). Tento soubor se dál neupravuje, jména `Animal*` v něm jsou historická (dnes `Organism*`, viz tabulka přejmenování v `Spolecne.md`).

> Poznámka 2026-12-05 (úklid, větev `organismus-uklid`): v podrobném modelu M19 zůstaly staré formulace („jen pod prahem inteligence“, `IntelligenceGate` = „nad ním modul není“), které odporovaly odsouhlasenému t1296u. Opraveno v [M19_ochoceni.md](M19_ochoceni/M19_ochoceni.md): práh je hranice ochočení (`TamingThreshold`), modul mají všechny organismy. Tento záznam diskuse se jinak nemění.

**Návrh, čeká na potvrzení.** Nic zde není schváleno kromě rozhodnutí Jana z 2026-12-05 (t1282u, t1283u): obecný organismus, parametry v modulech, tři skupiny dat v každém modulu, entita = sada modulů, lidé a nestvůry v rozsahu, seznam se bude ladit.
**Odsouhlaseno 2026-12-05 (Jan, t1285u):** seznam oblastí M1–M16 (otázka 1) a konvence `<Modul>.definice/.genetika/.instance`, genetika zatím prázdný slot (otázka 2) — s doplněním: **potřeby nejen fyzické, ale i mentální** (M3). Rozložení parametrů se bude dál ladit.
Přejmenování `Animal*` → `Organism*` v [Organismus.md](Organismus.md) až po odsouhlasení tohoto seznamu. Otevřená položka: [TODODodo → 0. Architektura](TODODodo.md).

## 1. Princip

- **Entita** = `OrganismInstance`; druh = `OrganismDefinition`; vrozené korekce jedince = `OrganismGenetics`. Každá z nich je **soubor částí modulů**: `<Modul>.definice`, `<Modul>.genetika`, `<Modul>.instance`.
- **Definice:** sdílená, neměnná, na druh. **Genetika:** korekce vůči druhu (násobič nebo posun; vzorec dědičnosti zatím není). **Instance:** měnící se stav jedince.
- Efektivní hodnota = definice upravená genetikou (+ případně získanou zkušeností). Obecný vzorec se nezavádí, dokud se neuzavře `Effective` u psychiky ([TODODodo → 4](TODODodo.md)).
- **Neduplikuje se katalog modulů.** [Moduly_PARAMETRY](../docs/Resources/Spolecne/Moduly_PARAMETRY.md) (+ [Tvor](../docs/Resources/Spolecne/Tvor_PARAMETRY.md)) zůstává autoritou `Id`, fází a profilů. Níže se používají **jeho `Id`** a návrh jen **seskupuje** související `Id` do oblastí a přiřazuje jim parametry z Organismu.
- Nová `Id` jsou označená **nový**. Kde Moduly nechává „otevřené“ (`zdravi`), návrh dává tvar.

## 2. Přehled oblastí a modulů

Sloupec „první“ = potřeba pro první entity (laň, zajíc, vlk, vesničan): **ano** / **slot** (prázdný nebo výchozí) / **ne**.

| # | Oblast | `Id` v ModuleSet | Stav v Moduly | První |
|---|---|---|---|---|
| M1 | Identita a skupiny | `identita` | existuje (fáze 1) | ano |
| M2 | Tělo, rozměry, atributy | `anatomie`, `atributy` | existují | ano / slot |
| M3 | Fyziologie, potřeby (fyzické i mentální), výživa | `potreby`, `vyziva` | existují | ano |
| M4 | Vnímání | `vnimani` | existuje (fáze 2) | ano |
| M5 | Pohyb | `pohyb` | existuje | ano |
| M6 | Chování a rozhodování | `rozhodovani`, `cinnosti` | existují | ano |
| M7 | Preference a návyky | `preference`, `rozvrh` | **nový**, existuje | slot / ano |
| M8 | Paměť | `pamet` | existuje (rozšíření) | ne |
| M9 | Sociální vztahy | `socialni_vazby` | existuje (fáze 2) | slot |
| M10 | Psychika | `povaha_rysy`, `emoce_nalada`, `presvedceni` | existuje, **nový**, existuje | slot |
| M11 | Boj a zranitelnost | `boj` | existuje | ne / slot |
| M12 | Zdraví a životní cyklus | `uroven_vitalita`, `zdravi` | existuje, otevřené | slot |
| M13 | Rozmnožování a dědičnost | `rozmnozovani` | existuje (fáze 3) | ne |
| M14 | Ochočení, chov, kořist | `ochoceni`, `korist` | existují | ne |
| M15 | Lidské schopnosti | `povolani`, `dovednosti`, `znalosti_dialog` | existují, **nový** | vesničan |
| M16 | Magie | `magie` | **nový** | ne |
| — | Mimo organismus (svět, infrastruktura) | `populace`, `uroven_detailu`, `casovani`, sběrnice událostí | existují | ne |

## 3. Moduly

**Zkratky:** D = definice (druh), G = genetická korekce, I = instance (stav). Citace = nadpisy v [Organismus.md](Organismus.md).
Seznamy „Chybějící parametry (návrh)“ doplnil Willage-ideas na podnět Jana (t1284u): jsou to parametry, které skutečný organismus potřebuje a které nejsou ani v Organismu, ani ve `Spolecne`. Inspirace: biologie a etologie, DrD, RimWorld, Dwarf Fortress, Crusader Kings. Názvy jsou pracovní; **nic z toho není schváleno**.
Pozn.: slova typu termoregulace, bolest, dýchání jsou v Organismu jen jako **název bez parametrů**, proto jsou zde uvedena jako chybějící.

### M1 Identita a skupiny — `identita`
- **Účel:** kdo to je, ke kterému druhu patří, do jakých herních skupin.
- **Z Organismu:** *Identita a herní skupiny*, *SpeciesDefinition — identita druhu*, *AnimalIdentity — jedinec*, *Číselníky* (`AnimalSex`, `LifeStage`, `ActivityPeriod` zůstane v M7).
- **D:** `SpeciesId`, `AnimalGroups`, `Nebezpecnost`, `InteligenceDruhu`, `UrovenDruhu`, `Magicke`. **G:** — (identita se nekoriguje). **I:** `Name`, `Sex`, `AgeDays`, `Generation`.
- **Závislosti:** žádné (základ). **První:** ano.
- **Odsouhlaseno 2026-12-05 (Jan, t1300u):** skupiny jsou **štítky** (druh jich má víc: zvěř, býložravec, šelma, humanoid, monstrum, magický…), slouží pravidlům a vyhledávání; schopnosti určují moduly, ne štítek (`humanoid` je jen štítek). Role v M1 nejsou: povolání → M15, role ve stádu / smečce → postavení v M9 + fáze života. Druh v M1: název, štítky, nebezpečnost, délka života, vzácnost výskytu, potravní hladina. Jedinec v M1: jméno, pohlaví (včetně „bez pohlaví“), věk; `Generation` se přesouvá do M18 `historie`.
- **Otázky:** startovní `AnimalGroupCatalog` a mapování `Role`; zda `humanoid` je skupina, nebo jen modulový profil.
- **Chybějící parametry (návrh):** všechny **nový** (v Organismu ani ve `Spolecne` nejsou).
  - `MaxLifespanDays` / `LifespanBand` (délka života druhu) — nový; bez ní nejdou prahy `LifeStage` ani stárnutí.
  - `GenerationTimeDays` (doba do dospělosti) — nový; potřebná pro populace a růst mláděte (Chov má jen `DnyDoDospelosti` u `prace`).
  - `SpeciesRarity` / váha výskytu — nový; rozlišení běžný × vzácný druh při tvorbě světa.
  - `Trophic Level` (potravní hladina, 1–4) — nový; řadí predátory a kořist bez ručních seznamů.

### M2 Tělo, rozměry, atributy — `anatomie`, `atributy`
- **Účel:** fyzická stavba (`anatomie`) a pět základů s bonusem (`atributy`).
- **Z Organismu:** *Biologie* (`BodyMetrics`, `AnatomyPart`, `SizeClass`, `AttributeBaseline` / `Genes` / `State`), *Entita → Atributy*, *Tabulka postihů a bonusů*.
- **D:** velikost, výška, délka, hmotnost, části těla, rozsah atributů. **G:** vrozený potenciál atributů (`AttributeGenes`), odchylka velikosti. **I:** aktuální výška / hmotnost, aktuální atributy, bonus (computed).
- **Závislosti:** M1. **První:** `anatomie` ano; `atributy` ano pro všechny (Jan, t1289u).
- **Otázky:** rozsah atributů zvířat; dopočet `SizeClass`; sémantika síla → nosnost.
- **Odsouhlaseno 2026-12-05 (Jan, t1289u):** **všechny organismy mají základní atributy** (síla, obratnost, odolnost, inteligence, …), tedy `atributy` jsou povinné pro každou entitu, nejen pro vesničana. **Minimum je 0** = téměř absence / pod rozlišovací hranicí; **stupni 0 odpovídá bonus −10** (příklad: zvěř má inteligenci 1, sliz 0). Odolnost zvířat se tedy neodvozuje z hmotnosti, je to přímo jejich atribut. **Upřesnění (Jan, t1290u–t1291u):** stupeň 0 je povolen **jen u inteligence** (tvorové bez mozku, např. sliz: inteligence 0, odolnost 8); ostatní atributy mají minimum 1. **Námět do budoucna (nerozhodnuto):** jemnější stupnice pro zvířata v nízkých hodnotách, např. 1A, 1B, …
- **Chybějící parametry (návrh):** všechny **nový** (v Organismu ani ve `Spolecne` nejsou).
  - `BodyFatPct` / `EnergyReservesKJ` (tuková zásoba) — nový; přežití hladovění, zimní zásoby, `MassKg` je dnes jen údaj.
  - `MuscleMassPct`, `SkeletonStrength` — nový; odvozují sílu, nosnost a zranitelnost kostí.
  - `CarryCapacityKg` ↔ Síla a `LoadKg` (aktuální zátěž) — nový stav zátěže; dnes je nosnost jen hrubé číslo druhu.
  - `GrowthCurve` (výška a hmotnost podle věku) — nový; mládě, dospělec, senior nejsou stejná tělesná velikost.
  - `SexualDimorphism` (rozdíl samec / samice) — nový; velikost, parohy, hmotnost podle pohlaví.
  - `Reach` / `StrideLength` / `JumpHeight` — nový; dosah, délka kroku a výskok pro boj, útěk a překážky.

### M3 Fyziologie, potřeby (fyzické i mentální), výživa — `potreby`, `vyziva`
- **Účel:** uložené stavy 0–100 a jejich růst (`potreby`), co a jak entita přijímá (`vyziva`). Potřeby mají dvě skupiny — **fyzické** a **mentální** (doplněno 2026-12-05, Jan) — se stejnou mechanikou (uložená hodnota 0–100, sazba růstu/poklesu, vstup do vzorce priority), takže rozhodování (M6) je nerozlišuje.
- **Mentální potřeby — kandidáti (návrh, čeká na potvrzení):**
  - `Bezpeci` (pocit ohrožení / jistoty) — i zvěř; napojení na strach (M10) a vnímání hrozby (M4).
  - `SocialniKontakt` (blízkost stáda / smečky, u lidí rozhovor) — napojení na M9.
  - `Stimulace` / `Zvedavost` (průzkum, hra; u lidí zábava) — mláďata, inteligentní druhy.
  - `Pohodli` / `KlidMysli` (odpočinek mysli, odlišný od spánku).
  - Jen lidé (a inteligentní tvorové): `Soukromi` / prostor, `Uznani`, `Smysl` / ambice, `Vira`.
- **Odsouhlaseno 2026-12-05 (Jan, t1287u):** sazby potřeb = základ druhu × modifikátory (aktivita, později hmotnost); zásobník trávení až s mrtvolou / kořistí (do té doby jídlo snižuje hlad okamžitě); mentální potřeby stejnou mechanikou, zvěř zatím `Bezpeci` (+ `SocialniKontakt` u stádových a vlka); **preference = samostatný modul M7** (data/váhy, rozhodování je jen čte). **Únava / výdrž (Jan, t1288u):** únava má **4–5 stupňů** (odpočatý, unavený, vyčerpaný, …); **každý stupeň má tolik bodů, kolik je stupeň Odolnosti** (atribut, M2); s každým nižším stupněm **rostou postihy k základním atributům**. **Odsouhlaseno (Jan, t1292u):** 5 stupňů (odpočatý, unavený, velmi unavený, vyčerpaný, zhroucený = bezvládný / usne); body ubírá běžná činnost pomalu, těžká práce a běh rychleji, bdění v noci; vrací spánek rychle, odpočinek pomalu; **výdrž při sprintu = samostatný krátký zásobník** (doplní se po chvíli klidu, při vyčerpání ubere bod únavy); simulace čte jen stupeň a body. **Přesné postihy dodá Jan** (pracovně 0 / −1 / −2 / −3 / bezvládnost).
  - Otevřené: které mentální potřeby mají druhy zvěře; vztah mentálních potřeb k náladě (`emoce_nalada`, M10) — potřeba = hnací hodnota, nálada = výsledný stav.
- **Z Organismu:** *Fyziologie — čas, hlad, žízeň, trávení*, *Needs — datový model*, *Needs System* (katalog), *FoodNutrition* z *Mapování Spolecne*, *FoodPreferences* jde do M7.
- **D:** `PhysiologyProfile` (sazby základ × modifikátor), `NeedProfile`, `DietType`, `StomachCapacityKJ`. **G:** násobiče sazeb (např. rychlejší metabolismus). **I:** `HungerState`, `ThirstState`, únava, `DigestionState` (zavedeno v řezu 5 M06: žaludek a zásobník energie ve `vyziva`, DEV.144), `Stres` (viz M10).
- **Závislosti:** M1, M2 (hmotnost → sazby později), M5 (aktivita `A` zvyšuje sazby). **První:** ano.
- **Otázky:** únava uložená vs dopočítaná; které z Sleep / Energy / Nutrition / Fatigue jsou povinné; zásobník trávení v první verzi.
- **Chybějící parametry (návrh):** všechny **nový** (v Organismu ani ve `Spolecne` nejsou).
  - `CoreBodyTemperatureC`, `ThermalComfortRange`, `TemperatureTolerance` — nový; termoregulace je v Organismu jen název („chybí“), bez ní nejdou zima, horko, úkryt ani oděv.
  - `BasalMetabolicRate` / `MetabolicRateFromMass` — nový; sazby hladu a vody mají z hmotnosti a velikosti vzniknout, ne být ručně.
  - `Respiration` / `OxygenDemand` (potápění, výška, kouř) — nový; dýchání je jen název.
  - `Excretion` / `BladderLoad` — nový; potřeba, značkování a nákaza; Organismus řeší jen preferenci místa.
  - `SleepDebt`, `SleepNeedHours`, `SleepDepth` — nový; spánek je „kostra“, rytmus a regenerace chybí.
  - `WaterTolerance` / `Dehydration` důsledky a `Starvation` fáze (hubnutí → slabost → smrt) — nový; dnes jen prahy bez důsledků.
  - `Comfort` (pohodlí), `Cleanliness` — nový; lidské potřeby (RimWorld / DF), Organismus je má jako název.
  - `Toxicity` / `ToxinLoad` a `Intoxication` (alkohol, jed, léčiva) — nový; `Jed*` je u potravy, stav těla ne.

### M4 Vnímání — `vnimani`
- **Účel:** co entita zjistí (výstupy pach / zvuk / viditelnost, vstupy čich / sluch / zrak), podezření, seznamy.
- **Z Organismu:** *Vnímání — všímavost*, část *Události a reakce* (`WorldEvent` → `PerceivedEvent`), `InteractionProfile.CommunicationRange` ([Všímavost](../docs/Resources/Spolecne/Vsimavost_PARAMETRY.md) je autorita).
- **D:** `PerceptionProfile`, výchozí whitelist / blacklist. **G:** korekce rádiusů a úhlu. **I:** `PerceptionState` (podezření, aktivní vnímání, whitelist / blacklist, seznam zájmu).
- **Závislosti:** M1, M2 (velikost → viditelnost), M5 (činnost mění výstupy). **První:** ano.
- **Otázky:** čísla rádiusů, prahy `AwarenessPhase`, kdo smí událost převést na `PerceivedEvent`.
- **Chybějící parametry (návrh):** všechny **nový** (v Organismu ani ve `Spolecne` nejsou).
  - Per smysl: `SmellSensitivity`, `HearingSensitivity`, `NightVision`, `ColorVision`, `PeripheralVision`, `Touch` / `Vibration` — nový; dnes jen rádius a úhel, druhy vidí různě.
  - `LightLevelModifier` (den / noc / soumrak) a `Camouflage` — nový; viditelnost se skládá ze světla a krytí.
  - `ScentTrailDecay` (stopa pachu) a `TrackVisibility` (stopy) — nový; sledování, lov podle stopy (pozdější větev).
  - `SensoryFatigue` / `AlertnessCost` — nový; aktivní soustředění má stát výdrž a blokuje činnost.
  - `ReactionTimeS` — nový; rychlost reakce na podnět rozhoduje o útěku a boji.

### M5 Pohyb — `pohyb`
- **Účel:** přesun, útěk, průchodnost; konfigurace skupiny pohybu.
- **Z Organismu:** *Biologie → MovementConfig*, *Vyhodnocení a akce* (pohyb, `WorldQuery`: průchodnost, útěk).
- **D:** `MovementGroup`, pohyblivost, vytrvalost, manévrování, rychlosti. **G:** násobič rychlosti / vytrvalosti. **I:** cíl pohybu, aktuální způsob (chůze / běh / plížení).
- **Závislosti:** M2 (končetiny, hmotnost), M3 (únava). **První:** ano.
- **Otázky:** čísla pohyblivosti / vytrvalosti; vztah DD hodnot k rychlostem v m/s.
- **Chybějící parametry (návrh):** všechny **nový** (v Organismu ani ve `Spolecne` nejsou).
  - `SprintStaminaPool` a `RecoveryRate` (anaerobní výdrž pro sprint) — nový; zvěř má krátký sprint a pak vyčerpání, `Endurance` je jediné číslo.
  - `MaxSpeedBySurface` (voda, sníh, bahno, svah) — nový; průchodnost je binární, pohyb má záležet na povrchu.
  - `TurnRate` / `Agility` — nový; zatáčení a uhýbání při honičce.
  - `ClimbAbility`, `SwimAbility`, `JumpAbility` — nový; skupina pohybu je jediný štítek.
  - `EnergyCostPerMeter` (cena pohybu podle hmotnosti a rychlosti) — nový; napojení pohybu na únavu a hlad.
  - `MigrationRange` / `HomeRange` — nový; dosah procházky a sezónní přesun, teritorium je jinde nepopsané.

### M6 Chování a rozhodování — `rozhodovani`, `cinnosti`
- **Účel:** z potřeb a situace vybrat záměr (`rozhodovani`) a vykonat ho (`cinnosti`).
- **Z Organismu:** *Behavior — datový model* (`InstinctProfile`, `BehaviorState`, `DecisionInput`), *Vyhodnocení a akce* (`Action`, kontrakt), `BehaviorCatalog`.
- **D:** `InstinctProfile`, seznam činností a zájmů druhu, váhy. **G:** korekce vah. **I:** `BehaviorState` (aktuální aktivita, cíl, zbývající čas).
- **Závislosti:** M3, M4, M5, M7; později M8, M10. **První:** ano.
- **Otázky:** pořadí činností při konfliktu potřeb; minimální sada činností; typ cíle (entita / bod / skupina).
- **Chybějící parametry (návrh):** všechny **nový** (v Organismu ani ve `Spolecne` nejsou).
  - `RiskTolerance` / `Boldness` a `DecisionNoise` — nový; individuální rozdíly v rozhodování, jinak se dva jedinci chovají stejně.
  - `InterruptCost` / `CommitmentStrength` (minimální doba závazku) — nový; ověřený princip z jádra potřebuje parametr v modelu.
  - `ActivityBudget` (čas na pastvu, odpočinek, bdělost za den) — nový; ethogram zvěře, dnes jen `ActivityPeriod`.
  - `TerritoryRadius` / `TerritoryMarkingRate` — nový; teritorium je v katalogu Needs jen název.
  - `ForagingStrategy` (hledání, past, lov ze zálohy, pastva) — nový; liší druhy predátorů a sběračů.
  - `PlayTendency` / `ExplorationDrive` jako uložená hodnota — nový; hra a zkoumání jsou v Organismu jen názvy potřeb (`Play`, `Stimulation`).

### M7 Preference a návyky — `preference` (nový), `rozvrh`
- **Účel:** co jedinec upřednostňuje (preference) a jaký má rytmus (`rozvrh`, `ActivityPeriod`).
- **Z Organismu:** *Preference a návyky* (`PreferenceEntry`, potrava, úkryt, spánek, vyměšování, `HabitState`), `ActivityPeriod` z *Číselníky*, `CircadianProfile`.
- **D:** `SpeciesPreferences`, `ActivityPeriod`, `CircadianProfile`. **G:** `GeneticPreferences`. **I:** `AcquiredPreferences`, `HabitState`, `HomeSite`.
- **Závislosti:** M3 (jídlo), M8 (získané). **První:** `rozvrh` ano (vesničan i zvěř hrubě); `preference` slot.
- **Otázky:** zda preference není součást M6; okna bdělosti; sloučit `rozvrh` do tohoto modulu?
- **Chybějící parametry (návrh):** všechny **nový** (v Organismu ani ve `Spolecne` nejsou).
  - `SeasonalActivityShift` (zima, rozmnožování, migrace) — nový; sezóna mění aktivitu, `CircadianProfile` je jen denní.
  - `MoonLightSensitivity` — nový; noční druhy podle fáze měsíce.
  - `ComfortPreference` (teplota, vlhkost, vítr) — nový; vazba na termoregulaci a úkryt.
  - `Neophobia` / `Neophilia` — nový; ochota zkusit neznámé jídlo, místo, osobu.
  - `AversionLearning` (naučené odmítnutí po otravě) — nový; chuť není jen vrozená, jed se zapamatuje.
  - `RoutineStrictness` — nový; jak pevně se jedinec drží návyku.

### M8 Paměť — `pamet`
- **Účel:** významné události a zkušenosti; posun jedinců mezi seznamy.
- **Z Organismu:** *Memory a Learning — datový model*, `MemoryKindCatalog`.
- **D:** kapacita, rychlost zapomínání. **G:** korekce kapacity. **I:** záznamy (`MemoryRecord`), `LearnedResponse`, `AcquiredTraitDelta`.
- **Závislosti:** M4, M9, M10. **První:** ne.
- **Otázky:** kapacita, tvar úložiště; zda `LearnedResponse` v první verzi.
- **Chybějící parametry (návrh):** všechny **nový** (v Organismu ani ve `Spolecne` nejsou).
  - `Forgetting` rozdělené na krátkodobou a dlouhodobou paměť — nový; Organismus má jedinou kapacitu a decay.
  - `SpatialMemory` (kde je voda, potrava, nebezpečí, úkryt) — nový; zvěř se vrací na místa, `HomeSite` je jen jedno.
  - `IndividualRecognition` (poznám tě po čase) — nový; vztahy a hněv ke konkrétnímu jedinci.
  - `TraumaMemory` (silné vzpomínky ze strachu mizí pomalu) — nový; Organismus má jen zmínku „trauma“.
  - `LearningRate` / `Teachability` — nový; učení zvířat a NPC se liší (tvrdohlavost, inteligence).
  - `SocialLearning` (učení od druhých, matka → mládě) — nový; přenos návyků ve stádě.

### M9 Sociální vztahy — `socialni_vazby`
- **Účel:** vztahy mezi jedinci, skupiny, stádo / smečka, konflikty.
- **Z Organismu:** *Social — datový model*, *Social Behavior* (katalog: vztahy, hierarchie, skupiny, konflikty), *Interakce* (`InteractionProfile`), `SharedAlarm`, `HerdCohesion`.
- **D:** `SocialStructure`, `InteractionProfile`. **G:** korekce sklonů. **I:** `RelationshipState`, `GroupMembership`, `HierarchyScores`.
- **Závislosti:** M1, M4, M8, M10. **První:** slot (stádo až později).
- **Otázky:** `RelationshipType` rozdělit; počet skóre; kdy zapojit hierarchii a konflikty.
- **Chybějící parametry (návrh):** všechny **nový** (v Organismu ani ve `Spolecne` nejsou).
  - `TerritorialAggression` a `TerritoryOverlapTolerance` — nový; vztah k cizím jedincům v teritoriu.
  - `DominanceRank` (jedna osa) a `RankStability` — nový; zjednodušená hierarchie pro zvěř, Organismus má šest os.
  - `HerdSize` rozsah (min, optimum, max) — nový; stádo pod minimum je nervózní, nad maximum se dělí.
  - `SocialNeed` jako uložená hodnota (osamělost) — nový; u lidí i stádních druhů, dnes je potřeba jen v katalogu.
  - `Reputation` (jak mě vidí skupina jako celek, ne jednotlivec) — nový; CK / DF-styl postavení; `Trust` už je skóre vztahu.
  - `Kinship` (příbuznost, rodokmen) — nový; vazba na rodinu, partnera a dědičnost.
  - `GroupMorale` — nový; sdílený strach a útěk celého stáda.

### M10 Psychika — `povaha_rysy`, `emoce_nalada` (nový), `presvedceni`
- **Účel:** povaha, emoce, nálada, přesvědčení.
- **Z Organismu:** *Psychologie — datový model*, *Personality System*, *Emotional System*, *Mood System*, *Události a reakce* (`EventReactionProfile`, `MoodFactorCatalog`), `Conviction`.
- **D:** druhová povaha, profil emocí, `Conviction` výchozí. **G:** `PersonalityGenes` (vrozené). **I:** získané rysy, `EmotionalState`, `MoodState`, `Stres`, `Stesti`, `Conviction`.
- **Závislosti:** M3 (stres z hladu), M4, M9. **První:** slot (`povaha_rysy` hrubě, `Stres` už z M3).
- **Otázky:** `Effective = clamp(Innate + Acquired)`; škála `Stesti`; zda zvěř zapojuje `presvedceni`.
- **Chybějící parametry (návrh):** všechny **nový** (v Organismu ani ve `Spolecne` nejsou).
  - `Morale` (bojová morálka, ochota držet pozici) — nový; v Organismu jen zmínka, rozhoduje o útěku z boje.
  - `StressThreshold` / `BreakdownType` (zhroucení: útěk, agrese, apatie) — nový; RimWorld-styl mentální zlom, `MentalHealthState` je jen slot.
  - `Traits` s pevnou sadou a opozicí (odvaha × plachost) — nový; osobnostní osy bez konkrétních rysů se těžko ladí.
  - `Mourning` (doba a dopad smutku po ztrátě) — nový; `Grief` je v Organismu jen položka katalogu emocí.
  - `Boredom` / `Stimulation` jako stavy — nový; zvědavost, hra, nuda u lidí a inteligentních druhů.
  - `Addiction` (závislost) a `Craving` — nový; DF/RimWorld, v Organismu jen zmínka.
  - `Beliefs` / `Values` (co je pro jedince důležité) — nový; základ konfliktů a rozhodnutí u lidí; `Conviction` je jedna osa.
  - `MoodMemory` / `Thoughts` (seznam důvodů nálady s dobou) — nový; hráč má vidět, proč je nálada taková.

### M11 Boj a zranitelnost — `boj`
- **Účel:** útok, obrana, iniciativa, zranění, zranitelnost.
- **Z Organismu:** *Biologie → CombatSnapshot* (čísla bojovníka, hod k6, zásah), *Zranitelnost* (kódy A–P), *Mana* jde do M16.
- **D:** přirozená zbraň, `VulnerabilityCodes`, `CombatInclination`. **G:** korekce útoku / obrany. **I:** aktuální výbava (zbraň), stav souboje.
- **Závislosti:** M2 (atributy, části), M12 (životy). **První:** ne (lov zatím smrt / útěk).
- **Otázky:** tahový boj vs reálný čas; základ iniciativy; tabulka zbraní.
- **Odsouhlaseno 2026-12-05 (Jan, t1293u):** boj v kolech (~1–2 s herního času), která běží sama v reálném čase (iniciativa, útok, obrana, zranění podle logiky DrD); zvěř bojuje stejnými pravidly (lov = boj, laň se může bránit / utéct, hranice útěku); mimo dohled hráče zjednodušené statistické vyhodnocení; tahový režim s pauzou později jako volba hráče se stejnými pravidly; první entity: lov zatím dostižení = smrt, kola boje v samostatném kroku simulace.
- **Chybějící parametry (návrh):** všechny **nový** (v Organismu ani ve `Spolecne` nejsou).
  - `AttackSpeed` / `Recovery` (doba mezi útoky) — nový; k6 po kolech nezná rychlost zbraně a těla.
  - `ArmorCoverageByPart` (pancíř po částech těla) a `HitLocationWeights` — nový; zásah do hlavy × končetiny, vazba na `AnatomyPart`.
  - `DamageTypes` skutečné (řezné, bodné, tupé, kousnutí) a `DamageResistance` — nový; Organismus má kódy A–P bez fyzikálního modelu.
  - `Reach` / `Range` (dosah zbraně, kopí) — nový; vzdálenost boje.
  - `FearOfInjury` / `FleeThresholdHp` (kdy zvíře uteče) — nový; hranice útěku v boji.
  - `Stealth` / `Ambush` bonus — nový; útok ze zálohy, plížení.
  - `ThreatDisplay` (výhružné chování před bojem) — nový; zvířata často blufují místo boje.

### M12 Zdraví a životní cyklus — `uroven_vitalita`, `zdravi`
- **Účel:** úroveň / životaschopnost, životy, zranění, věk a fáze života.
- **Z Organismu:** *Katalog → Životy*, `HealthState`, `VitalityLevel`, `LifeStage` a prahy z `AgeDays`, `LifeCycle` (TODODodo → 16).
- **D:** `UrovenDruhu` (z M1), prahy `LifeStage`. **G:** odchylka odolnosti. **I:** aktuální životy, zranění, `LifeStage`, nemoci (slot).
- **Závislosti:** M1, M2. **První:** slot (smrt = zrušení entity).
- **Otázky:** vzorec životů (1–6 za úroveň vs životaschopnost); `zdravi` samostatně, nebo uvnitř `uroven_vitalita`.
- **Odsouhlaseno 2026-12-05 (Jan, t1288u):** dva moduly — `uroven_vitalita` (úroveň, zásoba životů, fáze života) a `zdravi` (zranění po částech, krvácení, bolest, nemoci, hojení, příčina smrti; jen u složitějších tvorů). Životy: základ z DrD (1–6 za úroveň) upravený odolností z genetiky; zvířata bez úrovně podle hmotnosti. První entity: zabití = smrt, `zdravi` jen slot.
- **Chybějící parametry (návrh):** všechny **nový** (v Organismu ani ve `Spolecne` nejsou).
  - `Pain` (úroveň bolesti), `PainTolerance` — nový; bolest je v Organismu jen název.
  - `Bleeding` (krvácení), `BloodVolume` — nový; smrt vykrvácením, rány.
  - `InjuryByPart` (zranění po částech těla) a `InfectionRisk` — nový; hojení, zmrzačení, bez toho „životy“ jsou jedno číslo.
  - `ImmuneStrength` / `DiseaseResistance` a `DiseaseState` (nemoc s průběhem, inkubace) — nový; `DiseaseCatalog` je prázdný.
  - `RegenerationRate` (hojení podle výživy, spánku, věku) — nový; vazba na `Nutrition` a spánek.
  - `AgeEffects` (síla, výdrž, plodnost, smysly podle věku) — nový; stárnutí mění parametry ostatních modulů.
  - `DeathCause` (hlad, žízeň, zranění, nemoc, stáří) — nový; záznam pro události a kořist.
  - `Hygiene` / `Infection` (špína, rány) — nový; hygiena je v Moduly otevřená, v Organismu jen název.

### M13 Rozmnožování a dědičnost — `rozmnozovani`
- **Účel:** páření, březost, péče o mláďata; vzorec dědičnosti genetiky.
- **Z Organismu:** *Reprodukce — datový model*, `AnimalGenetics` (vzorec dědičnosti, TODODodo → 0).
- **D:** `ReproductionRules`. **G:** vrozená plodnost. **I:** `ReproductionState`, partner, péče.
- **Závislosti:** M1, M9, M12. **První:** ne.
- **Otázky:** vzorec dědičnosti (zatím odloženo); říje / sezóna.
- **Chybějící parametry (návrh):** všechny **nový** (v Organismu ani ve `Spolecne` nejsou).
  - `FertilityByAge`, `FertilityState` — nový; plodnost mimo `BrezostDny` a `PocetMladat`.
  - `BreedingSeasonWindow` (říje, sezóna) — nový; u zvěře rozhoduje, kdy se páří.
  - `MateChoiceCriteria` (síla, zdraví, postavení, vzhled) — nový; kdo koho vybere.
  - `Lactation` / `ParentalInvestment` a `WeaningAge` — nový; mládě závisí na rodiči, mléko stojí energii.
  - `MutationRate` / `HeritabilityByTrait` — nový; vzorec dědičnosti potřebuje rozsah a míru dědivosti.
  - `LitterSurvivalRate` — nový; vazba na populaci.
  - `Pregnancy` stav (stádium, zátěž, úbytek výkonu) — nový; březost mění pohyb, hlad a boj.

### M14 Kořist — `korist` (+ M19 `ochoceni`, M20 `chov`)
- **Účel:** zdomácnění, hospodářský provoz, co po tvoru zbude.
- **Z Organismu:** *TamingProfile*, *LootProfile*, *Chov — HusbandryProfile*, *Harvesting & Butchery*, `AnatomyPart` (část těla = zdroj).
- **D:** `TamingDifficulty`, `HusbandryProfile`, `LootProfile`. **G:** — (nebo kvalita kořisti). **I:** `TamingProgress`, stav chovu, stav těla po smrti.
- **Závislosti:** M2, M3, M12. **První:** ne.
- **Otázky:** převod DD Ochočenost → `TamingDifficulty`; zda je chov samostatný modul.
- **Chybějící parametry (návrh):** všechny **nový** (v Organismu ani ve `Spolecne` nejsou).
  - `TamenessDecay` (ochočení časem mizí bez péče) a `Bond` k jedné osobě — nový; křivka `TamingProgress` je otevřená.
  - `TrainingSkills` (příkazy: následuj, hlídej, tahej) a `TrainingCapacity` — nový; kůň, pes, jestřáb.
  - `ProductionByCondition` (mléko / vlna podle výživy a zdraví) — nový; chov bez vazby na stav je statický.
  - `CarcassFreshness` / `SpoilageRate` těla — nový; kořist se kazí, pach láká další.
  - `ButcheryYieldByCondition` (zdraví, tuk, věk) — nový; výtěžnost z instance, Harvesting má jen princip.

- **Odsouhlaseno 2026-12-05 (Jan, t1296u–t1297u):** M14 se dělí na tři moduly:
  - **M14 `korist`** — co z tvora zbude po smrti (suroviny z částí těla, kvalita podle genetiky a stavu těla). Má každý organismus.
  - **M19 `ochoceni`** — mají **všechny** organismy (i lidé, viz stockholmský syndrom), liší se jen hranicí ochočení (pes nízká, vlk a člověk velmi vysoká, bez mozku nedosažitelná). Je to osobní vztah jedince: hranice, postup `TamingProgress`, připoutání `Bond` k osobě, `TamenessDecay` bez péče. Divoký vlk se může výjimečně přidat k hráči. Vazba na M9 vztahy.
  - **M20 `chov`** — jen zdomácnělé druhy: produkty zaživa (mléko, vlna, vejce), rozmnožování v zajetí, péče. Hospodářská vlastnost druhu (ochočený vlk není chovný, ovce ano).

### M15 Lidské schopnosti — `povolani`, `dovednosti`, `znalosti_dialog` (nový)
- **Účel:** povolání, dovednosti a fondy, znalosti a kontext pro dialog.
- **Z Organismu:** *Znalosti a AI Context* (`KnowledgeRecord`, `BeliefState`), hranice *Memory a Learning*; povolání a dovednosti jsou v [Postava](../docs/Resources/Postava/_PARAMETRY.md), ne v Organismu.
- **D:** povolání, rozsah dovedností. **G:** vrozené vlohy (`Vlohy`). **I:** úroveň dovedností, plán rozvoje, znalosti. Inventář zůstává v [Vybavení](../docs/Resources/Vybaveni/_PARAMETRY.md) a [Postava](../docs/Resources/Postava/_PARAMETRY.md).
- **Závislosti:** M2, M6, M8, M10. **První:** vesničan (jen `povolani` / zástupná práce).
- **Otázky:** kam patří inventář (modul, nebo mimo organismus); hranice dialogu a `AI` ([AI_NPC_POZNAMKY](../docs/Resources/AI/AI_NPC_POZNAMKY.md)).
- **Chybějící parametry (návrh):** všechny **nový** (v Organismu ani ve `Spolecne` nejsou).
  - `Skills` s úrovní, zkušeností a vášní / sklonem (RimWorld) — nový; fond a plán rozvoje neříkají, co postava ráda dělá.
  - `Languages` a `Literacy` — nový; dialog, obchod, čtení.
  - `Debts`, `Income`, `Obligations` — nový; ekonomický stav NPC (CK / DF); `Wealth` existuje jen jako osa hierarchie v Organismu.
  - `Ambitions` / `Goals` a `Loyalties` — nový; dlouhodobé cíle pro rozhodování a dialog.
  - `Fatigue` pracovní × `Burnout` — nový; práce bez odpočinku snižuje výkon.
  - `Appearance` (vzhled, charisma) — nový; sociální vliv, obchod (`Prestige` už je osa hierarchie).
  - `Housing` / `Home` a `Workplace` — nový; domov a práce NPC jsou v NPC dokumentu, ne v modelu organismu.
  - `Inventory` (sloty, nosnost) — nový; Postava má `Nosnost` jako otevřené `?`.

### M16 Magie — `magie` (nový)
- **Odloženo 2026-12-05 (Jan, t1293u):** magie zatím stranou, je příliš komplexní; modul zůstává jen jako rezervované `Id`.
- **Účel:** magická zásoba, magické vlastnosti.
- **Z Organismu:** *Katalog → Mana*, `Magicke` (z M1), kódy kouzel v *Zranitelnost*.
- **D:** `Magicke`, zdroj many. **G:** vrozený talent. **I:** aktuální `Mana`.
- **Závislosti:** M1, M2 (atribut podle povolání), M11. **První:** ne.
- **Otázky:** zda je `magie` modul, nebo konfigurace `atributy` / `boj`; tabulka many.
- **Chybějící parametry (návrh):** všechny **nový** (v Organismu ani ve `Spolecne` nejsou).
  - `ManaRegenRate` a `ManaSource` — nový; regenerace many je v Organismu „doplnit“.
  - `SpellList` / `Spellbook` a `CastingFatigue` — nový; kouzla a cena kouzlení.
  - `MagicResistance` / `MagicSensitivity` — nový; tvor vnímá a odolává magii (vazba na kódy C–P).
  - `ManaBurn` / `MagicCorruption` — nový; riziko přetížení magií.

### M17 Nošení a inventář — `inventar` (nový)
- **Odsouhlaseno 2026-12-05 (Jan, t1294u):** samostatný modul pro jakýkoli organismus (vlk nese kořist, veverka zásoby, vesničan batoh); nosnost ze síly (M2). Rozšíření **majetek** (vlastnictví, dluhy) jen pro lidi a inteligentní tvory. **Znalosti a dialog** zůstávají v M15, jen pro tvory s dostatečnou inteligencí.

### M18 Rodokmen a osobní historie — `historie` (nový)
- **Odsouhlaseno 2026-12-05 (Jan, t1295u):** jeden modul — **rodokmen** (rodiče, potomci, generace, rod / smečka původu) a **osobní historie** (objektivní záznam klíčových událostí života: narození a místo, zranění, uloveno / přežitý útok, povolání, vztahy, příčina smrti).
- Rozdíl od paměti (M8): historie = co se objektivně stalo, nezapomíná se; paměť = co si jedinec pamatuje, může zkreslit a zapomenout a odkazuje na záznamy historie.
- Vazby: M13 (rodiče → genetika), M9 (příbuzenství jako vazba), M12 (příčina smrti), M15 (povolání).

### Mimo organismus
`populace`, `uroven_detailu`, `casovani` a sběrnice událostí (`WorldEvent`) jsou infrastruktura světa, ne data jedince (*Ekologie*, *Populace*, *Runtime* v [TODODodo](TODODodo.md)).

## 4. Příklady sad modulů

Značky: ● povinný, ○ slot / zjednodušeně, — nezapojen. Návrh; rozhodují hloubku až čísla profilů.

| Oblast | Laň | Zajíc | Vlk | Vesničan | Nestvůra (zvíře jako hrozba) |
|---|---|---|---|---|---|
| M1 identita | ● | ● | ● | ● | ● |
| M2 tělo / atributy | ● / — | ● / — | ● / ○ | ● / ● | ● / ○ |
| M3 potřeby, výživa | ● | ● | ● | ● | ● (podmnožina) |
| M4 vnímání | ● | ● | ● | ● | ● |
| M5 pohyb | ● | ● | ● | ● | ● |
| M6 chování | ● | ● | ● | ● | ● (teritorium, hlad k vesnici) |
| M7 preference, rozvrh | ○ (aktivita) | ○ | ○ | ○ / ● rozvrh | ○ |
| M8 paměť | — | — | ○ | ○ | — |
| M9 sociální vztahy | ○ stádo | — | ○ smečka | ○ | — |
| M10 psychika | ○ (strach) | ○ | ○ | ○ | ○ agresivita |
| M11 boj | — | — | ○ (kousnutí) | — | ● |
| M12 zdraví, cyklus | ○ | ○ | ○ | ○ | ○ |
| M13 rozmnožování | — | — | — | — | — |
| M14 ochočení, kořist | ○ kořist | ○ kořist | — | — | ● kořist |
| M15 lidské schopnosti | — | — | — | ○ povolání | — |
| M16 magie | — | — | — | — | — |

Nestvůra není třetí biologie ([Tvor](../docs/Resources/Spolecne/Tvor_PARAMETRY.md)): zde jde o zvířecí typ (vlk z divočiny z [Nestvůr](../docs/Resources/Nestvury/_PARAMETRY.md)), humanoidní nestvůra by měla sloupec vesničana s `boj` a `korist`.

## 5. Nejdůležitější chybějící parametry (návrh)

Výběr z per-modulových seznamů nahoře; seřazeno podle toho, co nejvíc chybí k věrohodné simulaci prvních entit a lidí.

1. **Termoregulace a tepelný komfort** (M3): tělesná teplota, pásmo komfortu, tolerance — bez nich není zima, horko, úkryt ani oděv.
2. **Metabolismus z hmotnosti a tuková zásoba** (M3, M2): sazby hladu a vody z velikosti těla, přežití hladovění.
3. **Bolest, krvácení, zranění po částech těla, nemoc a imunita** (M12): „životy“ jsou jedno číslo; chybí průběh zranění a hojení.
4. **Morálka a mentální zlom** (M10, M9): rozhoduje o útěku z boje i chování lidí pod stresem (RimWorld-styl).
5. **Výdrž pro sprint a cena pohybu** (M5): honička a útěk potřebují krátký sprint a vyčerpání.
6. **Smysly po jednotlivých smyslech a světlo** (M4): noční vidění, citlivost čichu a sluchu, maskování.
7. **Teritorium a domovský okrsek** (M5, M6, M9): hájení území, dosah procházky, vztah k cizím jedincům.
8. **Dlouhodobá a prostorová paměť, poznání jedince** (M8): kde je voda a nebezpečí, kdo mi ublížil.
9. **Stárnutí a plodnost podle věku** (M12, M13): věk mění sílu, výdrž, smysly i rozmnožování.
10. **Lidé: sociální potřeba, pohodlí, hygiena, závislost, ambice, jazyk, majetek a dluhy** (M3, M10, M15): to, co dělá z vesničana postavu, ne jen „zvíře s rozvrhem“.

## 6. Otevřené otázky podle pořadí diskuse

Pořadí podle toho, co blokuje sestavení prvních entit.

1. **Seznam a seskupení modulů:** schválit 16 oblastí a mapování na stávající `Id`; nové: `preference`, `emoce_nalada`, `znalosti_dialog`, `magie`.
2. **Konvence částí:** `<Modul>.definice` / `.genetika` / `.instance` — jednotný tvar, kde je genetika zatím prázdný slot.
3. **M3:** únava (uložená vs dopočítaná) a povinné veličiny; sazby základ × modifikátor.
4. **M7 / M6:** zda jsou `preference` samostatné nebo součást `rozhodovani`; `rozvrh` zvlášť, nebo uvnitř.
5. **M12:** `uroven_vitalita` a `zdravi` jako jeden modul, nebo dva; vzorec životů.
6. **M11:** tahový boj vs reálný čas; co zůstane u zvěře jako výsledek lovu.
7. **M15:** kam patří inventář a dialog; **M16:** `magie` modul vs konfigurace.
8. **M14:** zda je chov samostatný modul.
    - **Odsouhlaseno 2026-12-05 (Jan, t1296u–t1297u):** viz M14 — tři moduly `korist`, `ochoceni` (M19, všichni), `chov` (M20).
9. **M9 / M10 / M8:** počet vztahových skóre, kapacita paměti, `Effective` u psychiky (po prvních entitách).
    - **Odsouhlaseno 2026-12-05 (Jan, t1299u):** M9 — vztah k jedinci má tři skóre: náklonnost, důvěra, strach; postavení ve skupině je samostatná jedna osa. M8 — krátkodobá a dlouhodobá paměť, kapacita z druhu upravená inteligencí, silné zážitky (strach, zranění) mizí pomalu; jako první paměť míst (voda, potrava, nebezpečí, úkryt). M10 — rys = vrozená část (genetika) + získaná část (zážitky), omezeno na rozsah rysu.
10. **Chybějící parametry:** které z oddílu 5 zavést první a v jakém modulu; zda `termoregulace`, `bolest` a `hygiena` mají být samostatné moduly.
    - **Odsouhlaseno 2026-12-05 (Jan, t1298u):** žádný samostatný modul. Teplo a chlad = potřeba v M3 (stejný mechanismus jako hlad; druh má rozsah snesitelných teplot, srst / oděv ho posouvá). Bolest = součást `zdravi` v M12 (zranění → bolest → postihy jako u únavy). Hygiena = potřeba v M3 (lidé silná, zvířata slabá). První entity nepotřebují nic z toho; jako první přijde teplo a chlad spolu s počasím a ročními obdobími.
11. **Po schválení:** přejmenovat `Animal*` v `Organismus.md`, rozdělit sešit na soubory podle modulů ([TODODodo → 0](TODODodo.md)).
