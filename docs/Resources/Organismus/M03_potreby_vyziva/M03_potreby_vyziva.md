# M03 Fyziologie, potřeby (fyzické i mentální), výživa — `potreby`, `vyziva`

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`).

## Účel

Uložené stavy potřeb a jejich růst (`potreby`), co a jak entita přijímá (`vyziva`). Potřeby mají dvě skupiny — **fyzické** a **mentální** (doplněno 2026-12-05, Jan) — se stejnou mechanikou (uložená hodnota 0–100, sazba růstu/poklesu, vstup do vzorce priority), takže rozhodování (M6) je nerozlišuje. **Únava** se od těchto potřeb liší: ukládají se body únavy a stupeň i postihy se dopočítávají (viz odsouhlasená rozhodnutí níže), není to škála 0–100.

## Definice (druh) — `potreby.definice`

`PhysiologyProfile` (sazby základ × modifikátor), `NeedProfile`, `DietType`, `StomachCapacityKJ`.

## Genetika (individuální korekce) — `potreby.genetika`

Zatím prázdný slot (vzorec dědičnosti je odložen). Navržená korekce, čeká na potvrzení: násobiče sazeb (např. rychlejší metabolismus).

## Instance (herní data jedince) — `potreby.instance`

`HungerState`, `ThirstState`, únava (body), potřeba `Bezpeci`, `DigestionState` (až se zavede). **Stres vlastní M10** (t1319u); tento modul ho jen čte přes rozhraní, neukládá.

## Rozhraní

Princip (odsouhlaseno 2026-12-05, Jan, t1303u; viz [Organismus.md](../Organismus.md)): modul má v C# vlastní rozhraní pro definici, genetiku, instanci a výpočet výsledných hodnot. Ostatní systémy s modulem pracují jen přes něj a přes fasádu entity, nikdy přímo s jeho daty.

Co modul nabízí ostatním (jen popis, bez kódu; **návrh, čeká na potvrzení**): stav a naléhavost potřeb (fyzických i mentálních), stupeň únavy s postihy, dotaz na stravu a příjem potravy a vody.

## Závislosti

M1, M2 (hmotnost → sazby později), M5 (aktivita `A` zvyšuje sazby); volitelně M10 (čte emoci strach, z ní roste potřeba `Bezpeci`). **První:** ano. Pravidlo povinných / volitelných závislostí: [Organismus.md](../Organismus.md#závislosti-modulů) (t1317u).

## Odsouhlasená rozhodnutí

Z `Moduly_navrh.md`:

- **Odsouhlaseno 2026-12-05 (Jan, t1287u):** sazby potřeb = základ druhu × modifikátory (aktivita, později hmotnost); zásobník trávení až s mrtvolou / kořistí (do té doby jídlo snižuje hlad okamžitě); mentální potřeby stejnou mechanikou, zvěř zatím `Bezpeci` (+ `SocialniKontakt` u stádových a vlka); **preference = samostatný modul M7** (data/váhy, rozhodování je jen čte). **Únava / výdrž (Jan, t1288u):** únava má **4–5 stupňů** (odpočatý, unavený, vyčerpaný, …); **každý stupeň má tolik bodů, kolik je stupeň Odolnosti** (atribut, M2); s každým nižším stupněm **rostou postihy k základním atributům**. **Odsouhlaseno (Jan, t1292u):** 5 stupňů (odpočatý, unavený, velmi unavený, vyčerpaný, zhroucený = bezvládný / usne); body ubírá běžná činnost pomalu, těžká práce a běh rychleji, bdění v noci; vrací spánek rychle, odpočinek pomalu; **výdrž při sprintu = samostatný krátký zásobník** (doplní se po chvíli klidu, při vyčerpání ubere bod únavy); simulace čte jen stupeň a body. **Přesné postihy dodá Jan** (pracovně 0 / −1 / −2 / −3 / bezvládnost).
- **Odsouhlaseno 2026-12-05 (Jan, t1306u) — tabulka únavy (logika převzata z DrD):** vytrvalost = stupeň Odolnosti (M2); jeden stupeň únavy = tolik bodů, kolik je vytrvalost. Stupně podle nasbírané únavy (v násobcích vytrvalosti):

  | Únava (× vytrvalost) | Stupeň | Důsledek |
  |---|---|---|
  | 0 – 1 | odpočatá | bez postihu |
  | více než 1 – 2 | unavená | síla a obratnost −1*; nesmí sprintovat |
  | více než 2 – 3 | vyčerpaná | síla a obratnost −2*; inteligence −2†; nesmí běžet ani sprintovat (poklus smí); nesesílá kouzla (ani z předmětů); nesoustředí vůli, nemeditují, nepoužívá mimosmyslové schopnosti |
  | více než 3 – 4 | úplně vyčerpaná | síla a obratnost −3*; inteligence −2†; charisma −2; jen se plazí (chůze s postihem −1) |
  | více než 4 | vysílená | omdlévá; bez cizí pomoci umírá během 1k6 hodin |

  \* Postih se odečítá od **bonusu** atributu a může být horší než −5 (např. úplně vyčerpaná postava se silou 4 má bonus −6). † Inteligence nikdy nesmí klesnout pod 2.
  Stupně nahrazují pracovní názvy z t1292u (velmi unavený → vyčerpaná, vyčerpaný → úplně vyčerpaná, zhroucený → vysílená). Omezení pohybu čte M5 `pohyb`, kouzla M16 `magie` (zatím odložena), mimosmyslové schopnosti M15.
- **Odsouhlaseno 2026-12-05 (Jan, t1307u):** pravidlo „inteligence nikdy pod 2“ u tvorů, kteří mají inteligenci 2 a méně (zvěř 1, sliz 0): únava jim inteligenci nesnižuje vůbec.
  - Otevřené: které mentální potřeby mají druhy zvěře; vztah mentálních potřeb k náladě (`emoce_nalada`, M10) — potřeba = hnací hodnota, nálada = výsledný stav.
- **Odsouhlaseno 2026-12-05 (Jan, t1298u):** žádný samostatný modul. Teplo a chlad = potřeba v M3 (stejný mechanismus jako hlad; druh má rozsah snesitelných teplot, srst / oděv ho posouvá). Bolest = součást `zdravi` v M12 (zranění → bolest → postihy jako u únavy). Hygiena = potřeba v M3 (lidé silná, zvířata slabá). První entity nepotřebují nic z toho; jako první přijde teplo a chlad spolu s počasím a ročními obdobími.

- **Odsouhlaseno 2026-12-05 (Jan, t1319u):** tento modul vlastní hlad, žízeň, body únavy a potřebu `Bezpeci`. Jen on je ukládá a mění; ostatní čtou přes rozhraní, nebo vyvolají definovanou operaci (např. `PridejUnavu(body)`). Stres vlastní M10, sem nepatří. Strach z vlka je emoce v psychice; potřeba bezpečí z ní roste.

Z `TODODodo.md` (odškrtnuté položky):

- [x] Oddělit Hunger / Thirst / Digestion / Metabolism
- [x] Časová škála: 1 herní den = 24 reálných minut (`TimeScale = 60`)
- [x] Trávení: jednoduchý zásobník
- [x] Druhové sazby: **společný základ + druhové modifikátory**
- [x] `FoodNutrition` ze Spolecne Vyziva (vč. Jed*, Efekty, kazivost) → Digestion intake

Z `Principy_ze_simulace.md` (ověřeno v simulaci, schváleno):

- **Potřeby v ověřené simulaci jsou uložené hodnoty 0–100**, vyšší = naléhavější (hlad, žízeň, únava, stres). Růst je **sazba za herní hodinu** × `HerniKrok / 3600`. **Ověřeno v simulaci (větev `sim-entity`).** `Entity/Komponenty/PotrebyKomponenta.cs`, `Systemy/PotrebySystem.cs`, `Systemy/RustPotreb.cs`. Škála 0–100 u únavy je **stav staré (ověřené) simulace**, ne cílový model: cíl ukládá body únavy a stupeň dopočítává (t1288u, t1292u, t1306u, t1307u).

Z tabulky „Kde je Organismus širší“ (stav jádra simulace):

| Oblast v Organismu | Stav v jádru |
|---|---|
| Druhové sazby potřeb (základ × modifikátor) a růst podle aktivity \(r + k\cdot A\) | Jedna globální `RustPotreb` pro celý svět, bez závislosti na činnosti |
| Zásobník trávení, vstřebávání, `Energy` / `Nutrition` / `MaxEnergy` (únava v cílovém modelu: uložené body, dopočítaný stupeň) | Jídlo hned snižuje uložený `Hlad`; únava v ověřené (staré) simulaci je uložené 0–100, ne dopočet z energie |

## Návrhy čekající na potvrzení

**Návrh, čeká na potvrzení:**

- **Mentální potřeby — kandidáti (návrh, čeká na potvrzení):**
  - `Bezpeci` (pocit ohrožení / jistoty) — i zvěř; napojení na strach (M10) a vnímání hrozby (M4).
  - `SocialniKontakt` (blízkost stáda / smečky, u lidí rozhovor) — napojení na M9.
  - `Stimulace` / `Zvedavost` (průzkum, hra; u lidí zábava) — mláďata, inteligentní druhy.
  - `Pohodli` / `KlidMysli` (odpočinek mysli, odlišný od spánku).
  - Jen lidé (a inteligentní tvorové): `Soukromi` / prostor, `Uznani`, `Smysl` / ambice, `Vira`.
- Doporučení (návrh): únava je už rozhodnutá (uložené body, dopočítaný stupeň). Sleep jako deficit 0–100 v první verzi; Energy / Nutrition / MaxEnergy až když bude dlouhodobá výživa a hladovění. Dopočítaná `Fatigue = MaxEnergy − Energy` je rozhodnutím o únavě nahrazená.  _(k položce: Které z veličin Sleep / Energy / Nutrition / MaxEnergy jsou v první verzi entity povinné vedle únavy)_

## Chybějící parametry

**Návrh, čeká na potvrzení.** Parametry, které skutečný organismus potřebuje a které nejsou ani v Organismu, ani ve `Spolecne` (inspirace: biologie, etologie, DrD, RimWorld, Dwarf Fortress, Crusader Kings; názvy pracovní).

- `CoreBodyTemperatureC`, `ThermalComfortRange`, `TemperatureTolerance` — nový; termoregulace je v Organismu jen název („chybí“), bez ní nejdou zima, horko, úkryt ani oděv.
- `BasalMetabolicRate` / `MetabolicRateFromMass` — nový; sazby hladu a vody mají z hmotnosti a velikosti vzniknout, ne být ručně.
- `Respiration` / `OxygenDemand` (potápění, výška, kouř) — nový; dýchání je jen název.
- `Excretion` / `BladderLoad` — nový; potřeba, značkování a nákaza; Organismus řeší jen preferenci místa.
- `SleepDebt`, `SleepNeedHours`, `SleepDepth` — nový; spánek je „kostra“, rytmus a regenerace chybí.
- `WaterTolerance` / `Dehydration` důsledky a `Starvation` fáze (hubnutí → slabost → smrt) — nový; dnes jen prahy bez důsledků.
- `Comfort` (pohodlí), `Cleanliness` — nový; lidské potřeby (RimWorld / DF), Organismus je má jako název.
- `Toxicity` / `ToxinLoad` a `Intoxication` (alkohol, jed, léčiva) — nový; `Jed*` je u potravy, stav těla ne.

## Otevřené otázky

- které z Sleep / Energy / Nutrition / MaxEnergy jsou v první verzi povinné vedle únavy; zásobník trávení v první verzi. (Únava: uložené body, dopočítaný stupeň — odsouhlaseno, viz výše.)
- [ ] DietType navíc vs jen tři hodnoty
- [x] Únava: uložená (`ZivaBytost`) vs **dopočítaná** — sjednotit oficiálně — **odsouhlaseno 2026-12-05 (Jan, t1288u, t1292u, t1306u, t1307u):** uložené body únavy, dopočítaný stupeň a postihy; škála 0–100 je stav ověřené simulace, ne cílový model.
- [ ] Které z veličin Sleep / Energy / Nutrition / MaxEnergy jsou v první verzi entity povinné vedle únavy (doplněno Willage-ideas)
- [ ] Termoregulace, dýchání, vylučování, bolest
- [ ] Odsouhlasit pole ve Fyziologii + enumy `HungerLevel` / `ThirstLevel` / `DigestionStatus`
- [ ] Čísla BaseDefaults (šablony diet / velikost)
- [ ] Modifikátory pro kůň / jelen / vlk
- [ ] Důsledky prahů žízně
- [ ] Teplotní modifikátor ztrát vody
- [ ] Spánek: `r, k` na stejném WorldTime
- [ ] Offline skok Δt (analytika / dělený krok)
- [ ] Mapování `NeedId` → `Hunger.Value` / `Thirst.Value` (bez druhé kopie)
- [ ] Priorita potřeb zvířete (t1180) vs váhy `NeedProfile`
- [ ] Decay spánku a dalších Basic potřeb (žízeň sazby ve fyziologii)
- [ ] Které potřeby jsou jen drive bez uložené veličiny

## Podrobný model (přesunuto z Organismu.md)

Původní řádky `Organismus.md` @ `faaac03`: 227–230, 237, 293–296, 301–303, 313, 453–456, 459–462, 468, 501–502, 510, 515–761, 763–799, 801, 1123–1148, 1402–1413, 1486–1506, 1525–1532, 1549–1554, 1558, 1910–2165, 2474–2544. Vlastnictví polí (`Owner`: Species / Genetics / Instance) je v tabulkách u každého pole.

### OrganismDefinition — identita druhu (výřez pro tento modul)

| Id | Name | DataType | Owner | Storage | Unit / Allowed | Description |
| --- | --- | --- | --- | --- | --- | --- |
| `DietType` | Druh stravy | Enum | Species | stored | `DietType` | |

### Objekty a vlastnictví (výřez pro tento modul)

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `OrganismTimeState` | Instance | viz [Fyziologie — datový model](#fyziologie--čas-hlad-žízeň-trávení) |
| `PhysiologyState` | Instance | Hunger / Thirst / Digestion / Energy / Nutrition / Sleep — detail v [Fyziologie — datový model](#fyziologie--čas-hlad-žízeň-trávení) |
| `PhysiologyProfile` | Species | BaseDefaults × SpeciesModifiers |

**Únava (cílový model, odsouhlaseno 2026-12-05, Jan, t1288u, t1292u, t1306u, t1307u):** ukládají se **body únavy**; stupeň (5 stupňů podle násobků vytrvalosti = Odolnosti) a postihy atributů se dopočítávají. Výdrž při sprintu je samostatný krátký zásobník. Simulace čte jen stupeň a body. Tvorové s inteligencí 2 a méně nedostávají snížení inteligence. Starý vzorec `Unava = MaxEnergie − Energie` (computed) a uložená únava 0–100 jsou **nahrazené** tímto pravidlem. Škála 0–100 zůstává jen jako stav ověřené (staré) simulace, ne jako cílový model. Položka Sleep / Energy / Nutrition / MaxEnergy je dál otevřená ([TODODodo.md](../TODODodo.md)).

### Čísla (uložená vs dopočet) (výřez pro tento modul)

| Parametr | Typ | Rozsah | Storage |
| --- | --- | --- | --- |
| Hlad, Žízeň, Spánek | Float | 0–100, vyšší = deficit | stored |
| Hydration, Výživa, Energie | Float | 0–100 / strop MaxEnergie; vyšší = lepší | stored |
| Digestion Remaining* | Float | kJ / jednotky / ml | stored |
| `MaxEnergie` | Float | `50 + Vyziva * 0.5` | computed |

Vzorce: [Fyziologie — datový model](#fyziologie--čas-hlad-žízeň-trávení) + katalog níže. Spánek stále bez `r, k`.

### Doplnit (výřez pro tento modul)

- Termoregulace, dýchání, vylučování, bolest

### Fyziologie — čas, hlad, žízeň, trávení

Stav: **návrh polí**. Navazuje na [Biologie](../M02_telo_atributy/M02_telo_atributy.md#biologie) a katalog [katalog níže](../Spolecne.md#katalog-parametrů) → Fyziologie.
Enumy: [Číselníky](../Spolecne.md#číselníky).

### Rozhodnutí

| Téma | Volba |
| --- | --- |
| Časová škála | **1 herní den = 24 reálných minut** → `TimeScale = 60` |
| Trávení | **jednoduché** — jeden zásobník potravy, postupné vstřebávání |
| Druhové parametry | **společný základ + druhové modifikátory** |
| Simulace | podle uplynulého **herního času**, ne FPS; podporuje offline dopočet |

Čtyři oddělené, propojené systémy (ne jedna proměnná):

| Systém | Význam |
| --- | --- |
| **Hunger** | potřeba přijímat potravu |
| **Thirst** | potřeba přijímat vodu |
| **Digestion** | zpracování přijaté potravy → živiny / energie / voda |
| **Metabolism** | spotřeba a přeměna energie a živin |

Zvíře může být syté a podvyživené; mít energii a být dehydratované.

### Vrstvy vlastnictví

```
OrganismInstance
├── TimeState
│   ├── LastSimulationTime
│   └── SimulationVersion
├── Physiology
│   ├── HungerState
│   ├── ThirstState
│   ├── DigestionState
│   ├── Energy
│   └── Nutrition
└── (ref) OrganismDefinition
    └── PhysiologyProfile   ← BaseDefaults × SpeciesModifiers
```

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `WorldClock` | svět | `WorldTime`, `TimeScale` |
| `OrganismTimeState` | Instance | poslední přepočet jedince |
| `HungerState` / `ThirstState` / `DigestionState` | Instance | aktuální stav |
| `Energy`, `Nutrition` | Instance | krátkodobá / dlouhodobá |
| `PhysiologyBaseDefaults` | sdílená data | výchozí sazby (podle šablony / dietní třídy) |
| `PhysiologyModifiers` | Species | násobiče a přepisy druhu |
| `PhysiologyProfile` | Species (computed nebo materializovaný) | výsledné sazby pro simulaci |

#### Druhové parametry — společný základ + modifikátory

1. **Base** — společné výchozí sazby (např. podle `DietType` / velikostní šablony).
2. **Modifiers** na druhu — násobiče (`HungerRateMult`, `DigestionRateMult`, …) a volitelné absolutní přepisy.
3. **Efektivní profil** = `base × modifier` (případně override), uložený nebo dopočítaný při načtení druhu.

Později lze Base doplnit vzorci z hmotnosti; dnes hmotnost není jediný zdroj pravdy.

### 1. Simulation Time

| Id | DataType | Owner | Storage | Unit | Description |
| --- | --- | --- | --- | --- | --- |
| `WorldTime` | Integer (long) | World | stored | herní s | aktuální herní čas |
| `TimeScale` | Float | World | stored | — | výchozí **60** (1 s reálná ≈ 1 herní minuta) |
| `LastSimulationTime` | Integer (long) | Instance | stored | herní s | poslední přepočet jedince |
| `SimulationDelta` | Integer (long) | — | computed | herní s | `WorldTime − LastSimulationTime` |
| `SimulationVersion` | Integer | Instance | stored | — | verze výpočtového modelu |

Přepočet na herní dny:

\[
\Delta t_{\mathrm{days}} = \frac{\mathrm{WorldTime} - \mathrm{LastSimulationTime}}{86400}
\]

| Reálný čas | Herní čas (při ×60) |
| --- | --- |
| 1 s | 1 min |
| 1 min | 1 h |
| 24 min | 1 den |
| 1 h | 2,5 dne |

Fyziologické sazby definovat **za herní den** (případně za herní hodinu u trávení). Offline: stejný Δt, analytický nebo dělený krok.

### 2. Hunger

Hlad = **míra nenaplněné potřeby potravy** (vyšší = horší). Příjem jídla nejdřív plní `DigestionState`, ne okamžitě Energy/Nutrition.

#### Instance — `HungerState`

| Id | DataType | Range | Storage | Description |
| --- | --- | --- | --- | --- |
| `Value` | Float | 0–100 | stored | aktuální hlad |
| `Appetite` | Float | 0–100 | stored | chuť přijímat potravu |
| `Satiety` | Float | 0–100 | stored | pocit nasycení (souvisí s trávením; ≠ přesný opak `Value`) |
| `LastMealTime` | Integer (long) | — | stored | herní s posledního příjmu |

`HungerLevel` = **computed** enum z `Value` (viz Ciselniky).

#### Species — sazby (efektivní profil)

| Id | DataType | Unit | Description |
| --- | --- | --- | --- |
| `BaseHungerRate` | Float | body / herní den | \(r_h\) |
| `ActivityHungerRate` | Float | body / herní den | \(k_a\) při A = 1 |
| `HungerRecoveryRate` | Float | body / herní den | pokles hladu při vstřebávání / sytosti |
| `CriticalHungerThreshold` | Float | 0–100 | práh kritických důsledků |

\[
\frac{dH}{dt} = r_h + k_a \cdot A,\quad H \in [0,100]
\]

`A` = aktivita 0–1. Další vlivy (nemoc, teplota) později jako modifikátory.

### 3. Thirst a Hydration

Odděleně: **Thirst** = potřeba vody; **Hydration** = stav zavodnění.

#### Instance — `ThirstState`

| Id | DataType | Range | Storage | Description |
| --- | --- | --- | --- | --- |
| `Value` | Float | 0–100 | stored | míra žízně |
| `Hydration` | Float | 0–100 | stored | stav hydratace (vyšší = lepší) |
| `LastDrinkTime` | Integer (long) | — | stored | herní s posledního napití |

`ThirstLevel` = **computed** z `Value`.

#### Species — sazby

| Id | DataType | Unit | Description |
| --- | --- | --- | --- |
| `BaseWaterLoss` | Float | ml / herní den | \(r_w\) |
| `ActivityWaterLoss` | Float | ml / herní den | \(k_w\) při A = 1 |
| `WaterRequirement` | Float | ml / herní den | referenční denní potřeba |
| `HydrationRecoveryRate` | Float | body / herní den | regenerace při příjmu |
| `CriticalThirstThreshold` | Float | 0–100 | práh kritických důsledků |

\[
W_{\mathrm{loss}} = (r_w + k_w \cdot A) \cdot \Delta t
\]

Napití / voda z potravy: ↑ `Hydration`, ↓ `Thirst`, zápis `LastDrinkTime`.  
Teplotní ztráty = pozdější modifikátor.

### 4. Digestion (jednoduchý zásobník)

Bez žaludku / střev / orgánů. Jeden zásobník; další sousto se **přičte**.

```
FoodIntake → DigestionState (Remaining*) → Absorption
                → Energy / Nutrition / Hydration
```

#### Instance — `DigestionState`

| Id | DataType | Unit | Storage | Description |
| --- | --- | --- | --- | --- |
| `RemainingEnergyKJ` | Float | kJ | stored | energie čekající na vstřebání |
| `RemainingNutrients` | Float | jednotky | stored | zbývající živiny |
| `RemainingWaterML` | Float | ml | stored | voda v potravě |
| `DigestiveLoad` | Float | 0–100 | stored nebo computed | zatížení zásobníku vs kapacita |
| `LastDigestionTime` | Integer (long) | herní s | stored | poslední krok trávení |

`DigestionStatus` = **computed** (`Empty` / `Digesting` / `Full`).

#### Species — sazby

| Id | DataType | Unit | Description |
| --- | --- | --- | --- |
| `DigestionRate` | Float | podíl / herní hodina | \(r_d\) |
| `EnergyAbsorptionEfficiency` | Float | 0–1 | účinnost energie |
| `NutrientAbsorptionEfficiency` | Float | 0–1 | účinnost živin |
| `WaterAbsorptionEfficiency` | Float | 0–1 | účinnost vody z potravy |
| `StomachCapacityKJ` | Float | kJ | herní limit zásobníku (ne anatomický objem) |

Zpracování složky \(R\):

\[
D = \min\bigl(R,\; R \cdot r_d \cdot \Delta t_{\mathrm{hours}}\bigr),\quad
\mathrm{Absorbed} = D \cdot \mathrm{Efficiency}
\]

Neabsorbovaný zbytek v 1. verzi = odpad (bez simulace výkalů).

### 5. Energy, Nutrition, Metabolism

| Veličina | Charakter | Orientace |
| --- | --- | --- |
| `Energy` | krátkodobá výkonnost | vyšší = lepší; strop `MaxEnergy` |
| `Nutrition` | dlouhodobá výživa | vyšší = lepší |
| Metabolism | spotřeba / regenerace / zásoby | sazby druhu + aktivita |

| Id | Owner | Storage | Description |
| --- | --- | --- | --- |
| `Energy` | Instance | stored | 0…`MaxEnergy` |
| `Nutrition` | Instance | stored | 0–100 |
| `MaxEnergy` | Instance | computed | `50 + Nutrition * 0.5` (stávající vzorec) |
| `Fatigue` (`Unava`) | Instance | stored (body); stupeň computed | body únavy (odsouhlaseno t1288u, t1292u, t1306u). Starý vzorec `MaxEnergy − Energy` je nahrazený. 0–100 = stav ověřené simulace, ne cílový model |
| `BaseEnergyDrain` | Species profile | — | \(r_e\) body / den |
| `ActivityEnergyDrain` | Species profile | — | \(k_e\) |

\[
\frac{dE}{dt} = -r_e - k_e \cdot A
\]

Dlouhý hlad → klesá `Nutrition` → nižší `MaxEnergy` a horší regenerace (katalog).  
**Příjem jídla neplní Energy/Nutrition okamžitě** — jen přes Digestion → Absorption.  
Složení sousta: schéma `FoodNutrition` ze [Spolecne Vyziva](../Spolecne.md#mapování-spolecne) (kJ/100 g → `RemainingEnergyKJ`).

### 6. Propojení (tok)

```
Simulation Δt
    → Hunger ↑, Thirst ↑ / Hydration ↓, Energy ↓ (metabolismus)
Food / Water intake
    → Digestion zásobník (+ voda i do Hydration dle efficiency)
Digestion tick
    → Energy, Nutrition, Hydration ↑; Hunger/Satiety/Appetite úprava
Nutrition (dlouhodobě)
    → MaxEnergy, regenerace
```

Needs (`NeedState`) odkazují na `Hunger.Value` / `Thirst.Value` — bez druhé kopie hodnoty ([Needs](#needs--datový-model)).

### 7. Záměrně mimo 1. verzi

Jednotlivé orgány, enzymy, separátní makroživiny, mikroflóra, výkaly/moč, elektrolyty, hormony hladu. Model počítá s pozdějším rozšířením zásobníku.

### 8. Pořadí doplnění hodnot

1. WorldClock + `OrganismTimeState`
2. Hunger + Thirst sazby (base × modifiers) a prahy
3. Digestion zásobník + absorption
4. Energy / Nutrition / metabolismus
5. Offline skok Δt

### Doplnit

- Konkrétní čísla BaseDefaults (šablony podle diet / velikosti)
- Tabulka modifikátorů pro referenční druhy (kůň, jelen, vlk)
- Mapování `NeedId` → `Hunger.Value` / `Thirst.Value`
- Teplotní modifikátor ztrát vody
- Důsledky prahů žízně na zdraví / chování
- Spánek (stále kostra) — stejný časový zdroj

### Needs — datový model

Stav: **kostra**. Katalog: [katalog níže](../Spolecne.md#katalog-parametrů) — Needs System.

Jeden systém potřeb, **ne** jedna sada pro každý druh. Druh má `NeedProfile` (které potřeby jsou aktivní, `Importance`, `Sensitivity`).

### Objekty

| Objekt | Owner | Pole |
| --- | --- | --- |
| `NeedDefinition` | katalog | `Id`, `Category`, `Priority`, `DecayRate`, `CriticalThreshold`, `RecoveryRate`, `IsSpeciesSpecific` |
| `NeedProfileEntry` | Species | `NeedId`, `Importance`, `Sensitivity`, `IsActive` |
| `NeedState` | Instance | `NeedId`, `CurrentValue`, `Importance` (přepis), `Sensitivity` (přepis), `IsActive` |

`CurrentValue` = **nenaplnění** 0 (uspokojeno) … 100 (kritické).

Kategorie potřeb (štítek definice, ne enum kódu hry, dokud se neuzavře): Basic, Safety, Social, Psychological, Extended, SpeciesSpecific.

### Enum vs katalog

| | |
| --- | --- |
| Katalog | `NeedCatalog` — Hunger, Thirst, Sleep, Safety, Companionship, … nové potřeby bez změny enumu |
| Číslo | `CurrentValue`, váhy, rychlosti |
| Ne enum | seznam všech potřeb |

Fyziologické hodnoty (Hlad, Žízeň, Energie, …) žijí v [Fyziologie — datový model](#fyziologie--čas-hlad-žízeň-trávení). `NeedState` na ně odkazuje, nekopíruje je podruhé. Návrh mapování: `Hunger` → `HungerState.Value`, `Thirst` → `ThirstState.Value` (Hydration není Need). Pravidlo pro Sleep / Nutrition **doplnit**.

Hunting / Foraging / Play jsou aktivity v [Behavior](../M06_rozhodovani_cinnosti/M06_rozhodovani_cinnosti.md#behavior--datový-model), ne potřeby.

### Doplnit

- Pořadí priorit (přežití → bezpečí → …) vs váhy v profilu
- Decay pro žízeň, spánek, termo
- Které Needs jsou jen drive bez vlastní uložené veličiny

#### FoodNutrition (z Vyziva_PARAMETRY)

Definice jedlé položky / části — vstup do Digestion při příjmu. Žije na materiálu / `AnatomyPart`, ne jako stav organismu.

| Id | Jednotka | Význam |
| --- | --- | --- |
| `EnergieKJ_100g` | kJ/100 g | **kanonická** energie |
| `EnergieKcal_100g` | kcal/100 g? | informativní (1 kcal = 4,184 kJ) |
| `BilkovinyG_100g` | g/100 g | |
| `TukyG_100g` | g/100 g | |
| `SacharidyG_100g` | g/100 g | by difference (+ vláknina dle zdroje) |
| `VlakninaG_100g` | g/100 g | |
| `StavUpravy` | enum | `syrove` / `varene` / `susene` / `vyluhovane` / `mlete` |
| `JedlaCast` | string | co se jí (dužina, maso, mléko…) |
| `JedPritomen` | bool | toxická látka? |
| `JedLatka` | string? | název / skupina |
| `JedDavka` | string? | jen ze zdroje, nevymýšlet LD |
| `JedZpusob` | text | jak se jed uvolní / sníží úpravou |
| `JedCast` | string? | kde (jádra vs dužina) |
| `Efekty[]` | `{Typ, Trvani, Podminka, Popis}` | herní; `Typ`: `leceni` / `otrava` / `posileni` — **≠** tabulka živin |
| `TrvanlivostDni` | float? | skladování |
| `Kazivost` | enum | `nizka` / `stredni` / `vysoka` |
| `Skladovani` | string? | podmínka skladu |

Při jídle: hmotnost × kJ/100 g → `RemainingEnergyKJ` (+ živiny; voda z potravy zvlášť, pokud známa).

#### DietType

| Enum | Resources `DruhStravy` |
| --- | --- |
| `Herbivore` | `bylozravec` |
| `Carnivore` | `masozravec` |
| `Omnivore` | `vsezravec` |
| `Insectivore` | doplnit do Resources, pokud bude potřeba |
| `Piscivore` | stejně |
| `Frugivore` | stejně |
| `Nectarivore` | stejně |

#### HungerLevel

Dopočítaný štítek z `Hunger.Value` (výpočty běží na floatu):

| Enum | Rozsah (návrh) |
| --- | --- |
| `Satiated` | 0–10 |
| `SlightlyHungry` | 11–30 |
| `Hungry` | 31–50 |
| `VeryHungry` | 51–70 |
| `Starving` | 71–90 |
| `Critical` | 91–100 |

#### ThirstLevel

Stejná pásma jako HungerLevel: `Hydrated`, `SlightlyThirsty`, `Thirsty`, `VeryThirsty`, `Dehydrated`, `Critical`.

#### DigestionStatus

Dopočítané: `Empty`, `Digesting`, `Full` — z `DigestiveLoad` / kapacity zásobníku.

#### FoodPrepState

`Raw` (`syrove`), `Cooked` (`varene`), `Dried` (`susene`), `Leached` (`vyluhovane`), `Milled` (`mlete`).

#### SpoilRate

`Low` / `Medium` / `High` ↔ `nizka` / `stredni` / `vysoka` (Vyziva `Kazivost`).

### Katalogy (ne enumy) (výřez pro tento modul)

Nové položky se přidávají v datech.

| Katalog | Příklady | Poznámka |
| --- | --- | --- |
| `NeedCatalog` | Hunger, Thirst, Sleep, Safety, Companionship | |

#### Needs System

Univerzální systém potřeb pro lidi i zvířata. **Jeden systém, různé profily** — ne stejný seznam aktivních potřeb u všech entit.

`CurrentValue` = míra **nenaplnění** (0 = uspokojeno, 100 = kritické) — konzistentní s AI a s orientací Hladu.

##### Technický model

**NeedDefinition** (katalog): Id, Category, Priority, DecayRate, CriticalThreshold, RecoveryRate, IsSpeciesSpecific.  
**NeedState** (instance): NeedId, CurrentValue, Importance, Sensitivity, IsActive.  
**NeedProfile** (druh / jedinec): které potřeby jsou aktivní + váhy.

Ne každá položka katalogu = samostatná uložená veličina. Stav často žije jinde; Needs řídí prioritu a drive:

| Systém | Co typicky nese |
| --- | --- |
| Physiology | Hunger, Thirst, Sleep, Energy, Nutrition (+ později termo…) |
| Health | Health, Pain, Injury, Hygiene |
| Social | Companionship, Belonging, Acceptance (jako Need) |
| Psychology | Autonomy, Competence, Purpose, Curiosity |
| Behavior | Hunting, Foraging, Exploration, Play = **aktivity**, ne potřeby |
| Reproduction | Mating, Nesting, Parenting (stav + sociální vrstva) |

Love = Relationship; Intimacy = Need. Hunting uspokojuje Hunger.

##### Kategorie

###### Basic Needs (biologické přežití)

| Potřeba | EN | Stav u nás |
| --- | --- | --- |
| Hlad | Hunger | Fyziologie ✓ |
| Žízeň | Thirst | Fyziologie (kostra) |
| Energie | Energy | Fyziologie ✓ |
| Spánek | Sleep | Fyziologie (kostra) — **doplnit rytmus/regeneraci** |
| Výživa | Nutrition | Fyziologie ✓ |
| Termoregulace | Thermoregulation | **chybí** |
| Dýchání | Respiration | **chybí** |
| Vylučování | Excretion | **chybí** |
| Zdraví | Health | Health slot |
| Tělesná integrita | Bodily Integrity | Health / Pain — **chybí** |
| Hygiena | Hygiene | **chybí** |

###### Safety Needs

| Potřeba | EN |
| --- | --- |
| Osobní bezpečí | Personal Safety |
| Úkryt | Shelter |
| Ochrana před počasím | Weather Protection |
| Stabilita prostředí | Environmental Stability |
| Ochrana potomstva | Offspring Protection |
| Bezpečí skupiny | Group Security |
| Území | Territory |
| Bezpečné útočiště | Safe Haven |

###### Social Needs

Společnost, Sounáležitost, Přijetí, Komunikace, Přátelství*, Láska*, Rodina*, Intimita, Uznání, Spolupráce, Péče, Reprodukce.  
\*Přátelství/Láska/Rodina jako *potřeba budovat* vs. Relationship skóre k jedinci — nerozmělňovat.

###### Psychological Needs

Autonomie, Svoboda, Kompetence, Esteem, Purpose, Self-Actualization, Curiosity, Learning, Stimulation, Control, Privacy, Identity.  
U zvířat: autonomie ≈ možnost samostatného pohybu/rozhodování, ne lidská „osobní svoboda“.

###### Extended Needs

Entertainment, Play, Recreation, Exploration, Adventure, Creativity, Work Fulfillment, Aesthetics, Spirituality, Tradition, Competition, Ownership.

###### Species-Specific Needs

| Potřeba | EN | Příklad |
| --- | --- | --- |
| Migrace | Migration | sezónní přesuny |
| Hnízdění | Nesting | budování hnízda |
| Skrývání | Hiding | úkryt |
| Foraging / Hunting | | hledání potravy / lov *(aktivita ↔ drive)* |
| Grooming | Grooming | péče o srst |
| Scent Marking | | značkování |
| Social Contact | | kontakt se smečkou |
| Maternal Care | | péče o mláďata |
| Territorial Control | | kontrola území |
| Locomotion | | potřeba pohybu |
| Sensory Stimulation | | čichání, pozorování |

##### Priority gaps (doplnit přednostně)

1. **Sleep & Rest** — spánek, únava, regenerace, denní rytmus  
2. **Thermoregulation** — teplota, chlad/horko, ochrana před počasím  
3. **Pain & Discomfort** — bolest, nepohodlí, reakce na zranění  
4. **Autonomy** — svoboda pohybu, rozhodování, kontrola  
5. **Stimulation** — zvědavost, hra, objevování  
6. **Reproduction & Parenting** — partnerské, reprodukční, rodičovské potřeby  

##### Profily druhu (příklady aktivních oblastí)

| Druh | Důraz |
| --- | --- |
| Člověk | potrava, odpočinek, bezpečí, vztahy, autonomie, uznání, rozvoj |
| Vlk | potrava, voda, odpočinek, bezpečí smečky, vazby, teritorium, reprodukce |
| Jelen | potrava, voda, bezpečí, úkryt, pohyb, reprodukce, sezónní sociální kontakt |
| Rys | potrava, voda, odpočinek, bezpečí, teritorium, lov, reprodukce (samotář) |

#### Fyziologie

Tělesný stav a metabolismus — **backing store** pro Basic Needs (Hlad, Žízeň, Energie, Spánek, Výživa…).  
Formální pole: [Fyziologie — datový model](#fyziologie--čas-hlad-žízeň-trávení).  
Sociální/psychologické potřeby → Needs + Social / Psychology. Emoce/nálada → Psychology.

**Oddělené systémy:** Hunger · Thirst · Digestion · Metabolism (Energy + Nutrition).  
Nejsou jedna proměnná — sytost ≠ výživa; energie ≠ hydratace.

##### Rozhodnutí (čas + trávení + druh)

| | |
| --- | --- |
| Herní čas | **1 herní den = 24 reálných minut** (`TimeScale = 60`) |
| Trávení | **jednoduchý** zásobník (bez orgánů) |
| Druhové sazby | **společný základ + druhové modifikátory** |
| Tick | podle herního Δt, ne FPS; offline dopočet ze stejného Δt |

| Reálný | Herní (×60) |
| --- | --- |
| 1 s | 1 min |
| 1 min | 1 h |
| 24 min | 1 den |

##### Orientace stupnic (0–100)

- Hlad, Žízeň, Spánek: **vyšší = větší deficit**
- Energie, VyzivaOrganismu, Hydration: **vyšší = lepší stav**
- Satiety, Appetite: pomocné signály (ne přesný opak Hladu)

##### Uložené veličiny (Instance)

| Skupina | Pole | Význam |
| --- | --- | --- |
| Time | `LastSimulationTime`, `SimulationVersion` | poslední přepočet jedince |
| Hunger | `Value`, `Appetite`, `Satiety`, `LastMealTime` | potřeba potravy + signály |
| Thirst | `Value`, `Hydration`, `LastDrinkTime` | potřeba vody + zavodnění |
| Digestion | `RemainingEnergyKJ`, `RemainingNutrients`, `RemainingWaterML`, `DigestiveLoad` | zásobník ke vstřebání |
| Energy / Nutrition | `Energy`, `Nutrition` (`VyzivaOrganismu`) | krátkodobá výkonnost / dlouhodobá výživa |
| Sleep | `Spanek` | deficit spánku (**kostra**) |

`VyzivaOrganismu` ≠ data jídla `Vyziva` (kJ/100 g ve zdroji).

##### Dopočítané

- MaxEnergie — `MaxEnergie = 50 + VyzivaOrganismu * 0.5`
- Unava — **cílový model:** uložené body únavy, stupeň a postihy se dopočítávají (t1288u, t1292u, t1306u, t1307u). Starý vzorec `Unava = MaxEnergie - Energie` je nahrazený. Uložená únava 0–100 je stav ověřené (staré) simulace, ne cílový model.
- StavOrganismu — z prahů Energie
- `HungerLevel` / `ThirstLevel` / `DigestionStatus` — enum štítky z čísel
- Energie po kroku: `Energie = min(Energie, MaxEnergie)`

##### Species — PhysiologyProfile (base × modifiers)

Sazby **za herní den** (trávení: podíl / herní hodinu). Druh neukládá duplicitně vše od nuly — bere BaseDefaults a násobiče/přepisy.

| Skupina | Příklady sazeb |
| --- | --- |
| Hunger | `BaseHungerRate`, `ActivityHungerRate`, `HungerRecoveryRate`, `CriticalHungerThreshold` |
| Thirst | `BaseWaterLoss`, `ActivityWaterLoss`, `WaterRequirement`, `HydrationRecoveryRate`, `CriticalThirstThreshold` |
| Digestion | `DigestionRate`, efficiency E/N/voda, `StomachCapacityKJ` |
| Metabolism | `BaseEnergyDrain`, `ActivityEnergyDrain` |

##### Proměnné modelu

| Značka | Význam |
| --- | --- |
| H | Hlad (`Hunger.Value`) |
| T | Žízeň (`Thirst.Value`) |
| W | Hydration / vodní bilance |
| E | Energie |
| N | VyzivaOrganismu |
| A | Aktivita (0–1) |
| H₀ | práh dlouhého hladu (návrh: 50) |
| R, r_d | zbývající složka zásobníku; rychlost trávení |

##### Vzorce (herní čas)

- hlad: `dH/dt = r_h + k_a · A`
- energie: `dE/dt = −r_e − k_e · A`
- výživa při dlouhém hladu: `dN/dt = −r_n · max(0, H − H₀)`
- ztráta vody: `W_loss = (r_w + k_w · A) · Δt`
- trávení složky: `D = min(R, R · r_d · Δt_hours)`, `Absorbed = D · Efficiency`
- Spánek: vlastní `r, k` — **doplnit**

Neplatí `E = 100 − H`.

##### Vztahy (slovně)

- Hlad / žízeň rostou s časem a aktivitou → hledání jídla / vody
- Příjem potravy → zásobník Digestion; **ne** okamžité E/N
- Vstřebávání → ↑ E, N, Hydration; úprava H / Satiety / Appetite
- Pití (+ voda z jídla) → ↑ Hydration, ↓ Thirst
- Aktivita → ↑ spotřeba E a vody, rychlejší růst H
- Dlouhý hlad → N klesá → nižší MaxEnergie a regenerace

##### Jídlo a voda (vazba)

- Data potraviny: `Spolecne/Vyziva_PARAMETRY.md` (EnergieKJ_100g, živiny, …)
- Příjem: přičíst kJ / živiny / ml vody do `DigestionState` (limit `StomachCapacityKJ`)
- Absorption tick plní Energy / Nutrition / Hydration podle efficiency
- Odpad z neabsorbovaného zbytku v 1. verzi nesimulujeme dál

##### Prahy — Hlad → HungerLevel

| Rozsah | Enum / stav | Důsledek (návrh) |
| --- | --- | --- |
| 0–10 | Satiated | Bonus k regeneraci |
| 11–30 | SlightlyHungry | Bez postihu |
| 31–50 | Hungry | Mírný pokles regenerace |
| 51–70 | VeryHungry | Snížení výdrže |
| 71–90 | Starving | Výrazné snížení výdrže |
| 91–100 | Critical | Ztráta energie, poškození zdraví |

##### Prahy — Žízeň → ThirstLevel

Stejná pásma jako Hlad.  
Popisky: Hydrated → SlightlyThirsty → Thirsty → VeryThirsty → Dehydrated → Critical.  
Důsledky: **doplnit** (odděleně od hladu).

##### Prahy — DigestionStatus

| Stav | Podmínka (návrh) |
| --- | --- |
| Empty | zásobník ≈ 0 |
| Digesting | 0 &lt; load &lt; kapacita |
| Full | u / nad `StomachCapacityKJ` |

##### Prahy — Energie → StavOrganismu

| Rozsah | Stav | Důsledek |
| --- | --- | --- |
| 80–100 | Optimální | Plná výkonnost |
| 50–79 | Unavená | Mírně snížená výdrž |
| 25–49 | Vyčerpaná | Omezení práce a pohybu |
| 1–24 | Kritická | Výrazně omezená aktivita |
| 0 | Kolaps | Neschopnost pokračovat v činnosti |

##### Prahy — VyzivaOrganismu

| Rozsah | Stav | Důsledek |
| --- | --- | --- |
| 80–100 | Dobrá | Plné MaxEnergie |
| 50–79 | Slabší | Nižší strop energie, pomalejší regenerace |
| 25–49 | Špatná | Výrazný strop + horší hojení |
| 0–24 | Kritická | Těžké omezení výkonu a zdraví |

##### Prahy — Spánek (kostra)

Stejná pásma jako Hlad.  
Popisky: Vyspání → … → Kritický spánkový deficit.  
Důsledky: **doplnit**. Stejný `WorldTime` jako ostatní fyziologie.

##### Společný základ sociálních potřeb

Druh čerpá podmnožinu podle profilu. Kategorie: Social / Reproduction / Individual.

| Kategorie | Potřeba | Člověk | Zvíře |
| --- | --- | --- | --- |
| Social | Společnost | ✓ | ✓ |
| Social | Sounáležitost | ✓ | ✓ |
| Social | Komunikace | ✓ | ✓ |
| Social | Sociální vazby | ✓ | ✓ |
| Social | Bezpečí skupiny | ✓ | ✓ |
| Social | Hierarchie | ✓ | ✓ |
| Social | Spolupráce | ✓ | ✓ |
| Social | Hra | ✓ | ✓ |
| Social | Uznání a respekt | ✓ | — |
| Reproduction | Páření | ✓ | ✓ |
| Reproduction | Péče o potomstvo | ✓ | ✓ |
| Individual | Soukromí / samostatnost | ✓ | ✓ |

##### Katalog — člověk (rozšíření)

| Potřeba | EN | Význam |
| --- | --- | --- |
| Společnost | Companionship | Být mezi lidmi |
| Sounáležitost | Belonging | Někam patřit |
| Bezpečí | Social Security | Ochrana a důvěra |
| Komunikace | Communication | Sdílení informací |
| Přijetí | Acceptance | Být přijímán |
| Vztahy | Relationships | Přátelství, partnerství, rodina |
| Uznání | Recognition | Ocenění a respekt |
| Status | Social Status | Postavení ve skupině |
| Spolupráce | Cooperation | Společné cíle |
| Péče | Caregiving | Poskytovat / přijímat péči |
| Intimita | Intimacy | Blízkost a důvěrné vztahy |
| Reprodukce | Reproduction | Partnerské a rodičovské potřeby |

##### Katalog — zvířata (rozšíření)

Odlišné podle druhu (společenská vs. samotářská). Společenská: vlci, koně, primáti… Samotářská: rysi, medvědi, tygři…

| Potřeba | EN | Význam |
| --- | --- | --- |
| Skupinová příslušnost | Group Belonging | Žít ve skupině |
| Sociální kontakt | Social Contact | Kontakt se stejným druhem |
| Vazba | Social Bonding | Dlouhodobé vztahy |
| Hierarchie | Social Hierarchy | Postavení ve skupině |
| Teritorialita | Territoriality | Ochrana území |
| Páření | Mating | Vyhledávání partnera |
| Rodičovská péče | Parental Care | Péče o potomstvo |
| Spolupráce | Cooperation | Lov, obrana, pohyb |
| Grooming | Grooming | Čištění / upevnění vztahů |
| Hra | Play | Sociální učení |
| Komunikace | Communication | Pachové, zvukové, vizuální signály |
| Samostatnost | Solitude | Individuální prostor |

##### Profil druhu (síla drive, 0–100)

Nedávat každému organismu všechny potřeby. Druh má profil: které sociální potřeby má a jak silně.
Hodnoty ilustrativní (ne věda).

| Vlastnost | Člověk | Vlk | Jelen | Rys |
| --- | --- | --- | --- | --- |
| Social drive | 90 | 90 | 75 | 15 |
| Group bonding | 90 | 95 | 80 | 10 |
| Hierarchy | 70 | 85 | 65 | 20 |
| Territoriality | 40 | 70 | 80 | 95 |
| Parental care | 90 | 90 | 85 | 80 |
| Cooperation | 95 | 90 | 65 | 10 |

Sběr výchozích temperamentů / stádního chování: `Spolecne/ZivaBytost_PARAMETRY.md`, `Zivocichove/_PARAMETRY.md`.
