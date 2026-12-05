# Datový model živočichů — architektura

Stav: **návrh k odsouhlasení**. Model je pro **živočichy**. Lidi a nestvůry teď nemodelujeme; stejné tři vrstvy (definice / dědičnost / instance) půjdou později zobecnit.

Pracovní katalog parametrů zůstává v [sumData.md](../sumData.md). Oficiální `_PARAMETRY.md` se odtud nemění.
Otevřené body: [TODODodo.md](../TODODodo.md). Číselníky: [Ciselniky.md](Ciselniky.md).

## Tři objekty

| Objekt | Co drží | Kolik záznamů |
| --- | --- | --- |
| `SpeciesDefinition` | Společná data druhu | 1 na druh (vlk, jelen, …) |
| `AnimalGenetics` | Vrozené odchylky jedince | 1 na jedince |
| `AnimalInstance` | Konkrétní zvíře ve světě | 1 na jedince |

100 vlků sdílí jednu `SpeciesDefinition` (`SpeciesId = vlk_obecny`). U každého jedince se ukládá jen identita, genetika a aktuální stav.

```
SpeciesDefinition ──ref──► AnimalInstance
AnimalGenetics    ──1:1──► AnimalInstance
```

### SpeciesDefinition

Druh (`SpeciesId`), herní skupiny (`AnimalGroups`), fyzické limity, výchozí atributy, profil potřeb a emocí, sociální a reprodukční pravidla, výchozí chování.
Biologickou taxonomii (čeleď, kmen…) **neukládá**. Odpovídá definici druhu, ne instanci na mapě.

### AnimalGenetics

Genetický potenciál, vrozené atributy, vrozené osobnostní rysy, dědičné predispozice.
Vzorec dědičnosti **není rozhodnutý** — viz TODODodo.

### AnimalInstance

Složený stav jedince:

| Pole | Typ | Význam |
| --- | --- | --- |
| `Id` | Guid / string | Id jedince |
| `SpeciesId` | Reference | → `SpeciesDefinition` |
| `Identity` | Object | `AnimalIdentity` — [01](01-identita-taxonomie.md) |
| `Genetics` | Object | `AnimalGenetics` |
| `TimeState` | Object | `LastSimulationTime`, `SimulationVersion` — [02-fyziologie](02-fyziologie.md) |
| `Biology` | Object | [02](02-biologie.md) (+ fyziologie potravy [02-fyziologie](02-fyziologie.md)) |
| `Needs` | Object | [03](03-needs.md) |
| `Psychology` | Object | [04](04-psychologie.md) |
| `Social` | Object | [05](05-social.md) |
| `Reproduction` | Object | [06](06-reprodukce.md) |
| `Behavior` | Object | [07](07-behavior.md) |
| `Memory` | Object | [08](08-memory-learning.md) |

## Vlastnictví hodnoty

Každý parametr má `Owner`:

| Owner | Kde žije hodnota |
| --- | --- |
| `Species` | definice druhu |
| `Genetics` | vrozená složka jedince |
| `Instance` | aktuální stav jedince |

A `Storage`:

| Storage | Význam |
| --- | --- |
| `stored` | ukládá se |
| `computed` | dopočítané (vzorcem); neukládá se jako zdroj pravdy |

## Schéma definice parametru

Ne každé pole se vyplňuje. Enum nemá `MinValue` / `MaxValue`. Číslo bez katalogu nemá `AllowedValues`.

| Pole | Význam |
| --- | --- |
| `Id` | Stabilní identifikátor (`snake_case` u dat, PascalCase u typu) |
| `Name` | Název |
| `Category` | Oblast (identita, biologie, needs, …) |
| `DataType` | viz níže |
| `DefaultValue` | Výchozí |
| `MinValue` / `MaxValue` | Rozsah, pokud je číselný |
| `Unit` | Jednotka |
| `AllowedValues` | Enum nebo odkaz na katalog |
| `IsSpeciesSpecific` | Liší se podle druhu (profil / váha) |
| `IsInherited` | Může přejít z rodičů do `AnimalGenetics` |
| `Owner` | `Species` / `Genetics` / `Instance` |
| `Storage` | `stored` / `computed` |
| `Description` | Význam a pravidlo změny |

### Datové typy

| Typ | Použití | Příklad |
| --- | --- | --- |
| `Boolean` | ano/ne | `IsPregnant` |
| `Integer` | celé číslo | `OffspringCount` |
| `Float` | desetinné | `BodyMassKg` |
| `String` | text | `Name` |
| `Enum` | pevný výběr | `AnimalSex` |
| `List` | seznam | `ActiveNeeds` |
| `Reference` | odkaz na definici | `SpeciesId` |
| `Object` | složená struktura | `Physiology` |
| `Dictionary` | klíč → hodnota | `MoodFactors` |

## Enum vs katalog vs číslo

| Druh | Kdy | Příklad |
| --- | --- | --- |
| **Enum** | konečná stabilní množina; změna = změna kódu | `AnimalSex`, `LifeStage`, `ConflictPhase` |
| **Katalog** | nové položky v datech, bez úpravy enumu | `SpeciesCatalog`, `NeedCatalog`, `BehaviorCatalog` |
| **Číslo** | rozsah nebo průběžná změna | hlad 0–100, hmotnost kg |

`EmotionType` (8 kategorií) je návrh **enumu**. Rozšířené emoce (`Grief`, `Jealousy`, `Curiosity`) patří do **`EmotionCatalog`**, ne do téhož enumu. Viz [Ciselniky.md](Ciselniky.md).

## Oblasti

| # | Soubor | Stav |
| --- | --- | --- |
| 0 | tento soubor | návrh architektury |
| 1 | [01-identita-taxonomie.md](01-identita-taxonomie.md) | pole rozepsaná — druh + herní skupiny, bez čeledi/kmenů |
| 2 | [02-biologie.md](02-biologie.md) · [02-fyziologie.md](02-fyziologie.md) | tělo/HP kostra; čas/hlad/žízeň/trávení návrh |
| 3 | [03-needs.md](03-needs.md) | kostra |
| 4 | [04-psychologie.md](04-psychologie.md) | kostra |
| 5 | [05-social.md](05-social.md) | kostra |
| 6 | [06-reprodukce.md](06-reprodukce.md) | kostra |
| 7 | [07-behavior.md](07-behavior.md) | kostra |
| 8 | [08-memory-learning.md](08-memory-learning.md) | kostra |
