# 2b. Fyziologie — čas, hlad, žízeň, trávení

Stav: **návrh polí**. Navazuje na [02-biologie.md](02-biologie.md) a katalog [sumData.md](../sumData.md) → Fyziologie.
Enumy: [Ciselniky.md](Ciselniky.md).

## Rozhodnutí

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

## Vrstvy vlastnictví

```
AnimalInstance
├── TimeState
│   ├── LastSimulationTime
│   └── SimulationVersion
├── Physiology
│   ├── HungerState
│   ├── ThirstState
│   ├── DigestionState
│   ├── Energy
│   └── Nutrition
└── (ref) SpeciesDefinition
    └── PhysiologyProfile   ← BaseDefaults × SpeciesModifiers
```

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `WorldClock` | svět | `WorldTime`, `TimeScale` |
| `AnimalTimeState` | Instance | poslední přepočet jedince |
| `HungerState` / `ThirstState` / `DigestionState` | Instance | aktuální stav |
| `Energy`, `Nutrition` | Instance | krátkodobá / dlouhodobá |
| `PhysiologyBaseDefaults` | sdílená data | výchozí sazby (podle šablony / dietní třídy) |
| `PhysiologyModifiers` | Species | násobiče a přepisy druhu |
| `PhysiologyProfile` | Species (computed nebo materializovaný) | výsledné sazby pro simulaci |

### Druhové parametry — společný základ + modifikátory

1. **Base** — společné výchozí sazby (např. podle `DietType` / velikostní šablony).
2. **Modifiers** na druhu — násobiče (`HungerRateMult`, `DigestionRateMult`, …) a volitelné absolutní přepisy.
3. **Efektivní profil** = `base × modifier` (případně override), uložený nebo dopočítaný při načtení druhu.

Později lze Base doplnit vzorci z hmotnosti; dnes hmotnost není jediný zdroj pravdy.

## 1. Simulation Time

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

## 2. Hunger

Hlad = **míra nenaplněné potřeby potravy** (vyšší = horší). Příjem jídla nejdřív plní `DigestionState`, ne okamžitě Energy/Nutrition.

### Instance — `HungerState`

| Id | DataType | Range | Storage | Description |
| --- | --- | --- | --- | --- |
| `Value` | Float | 0–100 | stored | aktuální hlad |
| `Appetite` | Float | 0–100 | stored | chuť přijímat potravu |
| `Satiety` | Float | 0–100 | stored | pocit nasycení (souvisí s trávením; ≠ přesný opak `Value`) |
| `LastMealTime` | Integer (long) | — | stored | herní s posledního příjmu |

`HungerLevel` = **computed** enum z `Value` (viz Ciselniky).

### Species — sazby (efektivní profil)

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

## 3. Thirst a Hydration

Odděleně: **Thirst** = potřeba vody; **Hydration** = stav zavodnění.

### Instance — `ThirstState`

| Id | DataType | Range | Storage | Description |
| --- | --- | --- | --- | --- |
| `Value` | Float | 0–100 | stored | míra žízně |
| `Hydration` | Float | 0–100 | stored | stav hydratace (vyšší = lepší) |
| `LastDrinkTime` | Integer (long) | — | stored | herní s posledního napití |

`ThirstLevel` = **computed** z `Value`.

### Species — sazby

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

## 4. Digestion (jednoduchý zásobník)

Bez žaludku / střev / orgánů. Jeden zásobník; další sousto se **přičte**.

```
FoodIntake → DigestionState (Remaining*) → Absorption
                → Energy / Nutrition / Hydration
```

### Instance — `DigestionState`

| Id | DataType | Unit | Storage | Description |
| --- | --- | --- | --- | --- |
| `RemainingEnergyKJ` | Float | kJ | stored | energie čekající na vstřebání |
| `RemainingNutrients` | Float | jednotky | stored | zbývající živiny |
| `RemainingWaterML` | Float | ml | stored | voda v potravě |
| `DigestiveLoad` | Float | 0–100 | stored nebo computed | zatížení zásobníku vs kapacita |
| `LastDigestionTime` | Integer (long) | herní s | stored | poslední krok trávení |

`DigestionStatus` = **computed** (`Empty` / `Digesting` / `Full`).

### Species — sazby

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

## 5. Energy, Nutrition, Metabolism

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
| `Fatigue` (`Unava`) | Instance | computed | `MaxEnergy − Energy` |
| `BaseEnergyDrain` | Species profile | — | \(r_e\) body / den |
| `ActivityEnergyDrain` | Species profile | — | \(k_e\) |

\[
\frac{dE}{dt} = -r_e - k_e \cdot A
\]

Dlouhý hlad → klesá `Nutrition` → nižší `MaxEnergy` a horší regenerace (sumData).  
**Příjem jídla neplní Energy/Nutrition okamžitě** — jen přes Digestion → Absorption.

## 6. Propojení (tok)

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

Needs (`NeedState`) odkazují na `Hunger.Value` / `Thirst.Value` — bez druhé kopie hodnoty ([03-needs.md](03-needs.md)).

## 7. Záměrně mimo 1. verzi

Jednotlivé orgány, enzymy, separátní makroživiny, mikroflóra, výkaly/moč, elektrolyty, hormony hladu. Model počítá s pozdějším rozšířením zásobníku.

## 8. Pořadí doplnění hodnot

1. WorldClock + `AnimalTimeState`
2. Hunger + Thirst sazby (base × modifiers) a prahy
3. Digestion zásobník + absorption
4. Energy / Nutrition / metabolismus
5. Offline skok Δt

## Doplnit

- Konkrétní čísla BaseDefaults (šablony podle diet / velikosti)
- Tabulka modifikátorů pro referenční druhy (kůň, jelen, vlk)
- Mapování `NeedId` → `Hunger.Value` / `Thirst.Value`
- Teplotní modifikátor ztrát vody
- Důsledky prahů žízně na zdraví / chování
- Spánek (stále kostra) — stejný časový zdroj
