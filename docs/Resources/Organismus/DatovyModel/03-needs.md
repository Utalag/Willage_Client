# 3. Needs

Stav: **kostra**. Katalog: [sumData.md](../sumData.md) — Needs System.

Jeden systém potřeb, **ne** jedna sada pro každý druh. Druh má `NeedProfile` (které potřeby jsou aktivní, `Importance`, `Sensitivity`).

## Objekty

| Objekt | Owner | Pole |
| --- | --- | --- |
| `NeedDefinition` | katalog | `Id`, `Category`, `Priority`, `DecayRate`, `CriticalThreshold`, `RecoveryRate`, `IsSpeciesSpecific` |
| `NeedProfileEntry` | Species | `NeedId`, `Importance`, `Sensitivity`, `IsActive` |
| `NeedState` | Instance | `NeedId`, `CurrentValue`, `Importance` (přepis), `Sensitivity` (přepis), `IsActive` |

`CurrentValue` = **nenaplnění** 0 (uspokojeno) … 100 (kritické).

Kategorie potřeb (štítek definice, ne enum kódu hry, dokud se neuzavře): Basic, Safety, Social, Psychological, Extended, SpeciesSpecific.

## Enum vs katalog

| | |
| --- | --- |
| Katalog | `NeedCatalog` — Hunger, Thirst, Sleep, Safety, Companionship, … nové potřeby bez změny enumu |
| Číslo | `CurrentValue`, váhy, rychlosti |
| Ne enum | seznam všech potřeb |

Fyziologické hodnoty (Hlad, Žízeň, Energie, …) žijí v [02-fyziologie](02-fyziologie.md). `NeedState` na ně odkazuje, nekopíruje je podruhé. Návrh mapování: `Hunger` → `HungerState.Value`, `Thirst` → `ThirstState.Value` (Hydration není Need). Pravidlo pro Sleep / Nutrition **doplnit**.

Hunting / Foraging / Play jsou aktivity v [07](07-behavior.md), ne potřeby.

## Doplnit

- Pořadí priorit (přežití → bezpečí → …) vs váhy v profilu
- Decay pro žízeň, spánek, termo
- Které Needs jsou jen drive bez vlastní uložené veličiny
