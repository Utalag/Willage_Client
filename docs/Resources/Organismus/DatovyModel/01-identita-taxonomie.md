# 1. Identita a herní skupiny

Stav: **návrh polí k odsouhlasení**. Architektura: [00-architektura.md](00-architektura.md). Číselníky: [Ciselniky.md](Ciselniky.md).

**Biologickou taxonomii (říše, kmen, třída, čeleď, rod) v modelu neukládáme.**  
Stačí **druh** (`SpeciesId`) + **základní herní skupiny** (`AnimalGroups`): práce, dravci, humanoidi, …

Složky `Zivocichove/...` v Resources můžou dál existovat jako dokumentace; datový model z nich bere jen id druhu a herní značky, ne strom taxonů.

## Co se ukládá

| Úroveň | Ukládat | Poznámka |
| --- | --- | --- |
| Biologická hierarchie | **ne** | čeleď, kmen, řád… mimo model |
| Druh | **ano** | `SpeciesId` — klíč definice |
| Herní skupiny | **ano** | seznam z `AnimalGroupCatalog` |
| Poddruh / odrůda | **ne** | |

`SpeciesId`: `snake_case` (`vlk_obecny`, `kun_domaci`). Po zveřejnění se nemění. Zobrazovaný `Nazev` se smí upravit.

Jedinec ve světě odkazuje na `SpeciesId`. 100 vlků = jedna `SpeciesDefinition`.

## Herní skupiny (`AnimalGroups`)

Katalog (ne biologická taxonomie). Druh může mít **více** značek.

| Id | Název | Příklady |
| --- | --- | --- |
| `prace` | Pracovní / hospodářská | kůň, vůl, ovce, kur |
| `dravec` | Dravec | vlk, rys, jestřáb |
| `humanoid` | Humanoid | člověk, později elf… |
| `lovna_zver` | Lovná zvěř | jelen, zajíc, divočák |
| `hrozba` | Hrozba / nestvůří role | agresivní predátor u vesnice |
| `samotar` | Samotářský sklon (značka) | rys — volitelné, nebo jen `SocialStructure` |

Seznam není uzavřený — nové skupiny do katalogu, ne do enumu.  
Vztah k Resources `Role` (`npc`, `hospodarske`, `lovne`, `hrozba`): mapování níže; v modelu je kanonické **`AnimalGroups`**.

## SpeciesDefinition — identita druhu

| Id | Name | DataType | Owner | Storage | Unit / Allowed | Description |
| --- | --- | --- | --- | --- | --- | --- |
| `SpeciesId` | Id druhu | String | Species | stored | snake_case | Stabilní klíč |
| `Nazev` | Název | String | Species | stored | | České jméno |
| `NazevLatinsky` | Latinský název | String? | Species | stored | | Volitelné, jen popis |
| `AnimalGroups` | Herní skupiny | List | Species | stored | `AnimalGroupCatalog` | práce, dravec, humanoid, … |
| `Magicke` | Magické | Boolean | Species | stored | default ne | Jedinec může výjimečně přepsat |
| `ActivityPeriod` | Aktivita | Enum | Species | stored | `ActivityPeriod` | |
| `DietType` | Druh stravy | Enum | Species | stored | `DietType` | |
| `SocialStructure` | Sociální uspořádání | Enum | Species | stored | `SocialStructure` | Výchozí; konkrétní smečka = Group |
| `NejcastesiVyskyt` | Nejčastější výskyt | List | Species | stored | `EnvironmentPreferenceCatalog` | |
| `NarocnostOchoceni` | Náročnost ochočení | Enum | Species | stored | `TamingDifficulty` | |
| `PodminkyOchoceni` | Podmínky ochočení | String | Species | stored | | |
| `Nebezpecnost` | Nebezpečnost | Enum | Species | stored | `DangerLevel` | |
| `InteligenceDruhu` | Inteligence druhu | Enum | Species | stored | `SpeciesIntelligence` | Není atribut jedince |
| `UrovenDruhu` | Úroveň druhu | Integer | Species | stored | ≥ 1 | Životy 1–6 / úroveň → [02](02-biologie.md) |

Rozměry / hmotnost / `SizeClass`: [02-biologie.md](02-biologie.md).

## AnimalIdentity — jedinec

| Id | Name | DataType | Owner | Storage | Unit / Allowed | Description |
| --- | --- | --- | --- | --- | --- | --- |
| `Name` | Jméno | String | Instance | stored | | Může být prázdné |
| `Sex` | Pohlaví | Enum | Instance | stored | `AnimalSex` | |
| `LifeStage` | Životní fáze | Enum | Instance | stored | `LifeStage` | Nebo computed z `AgeDays` |
| `AgeDays` | Věk | Float | Instance | stored | den | |
| `Generation` | Generace | Integer | Instance | stored | ≥ 0 | |
| `Magicke` | Magické | Boolean | Instance | stored | | Default = druh |
| `Uroven` | Úroveň | Integer | Instance | stored | ≥ 1 | |

## AnimalGenetics

Pohlaví a věk nejsou genetický typ. Dědičné atributy / rysy → [02](02-biologie.md), [04](04-psychologie.md).

## Mapování na Resources

| Tento model | Resources |
| --- | --- |
| `SpeciesId` | `Id` druhu |
| `AnimalGroups` | `Role` + zjednodušení (ne taxonomie složek) |
| `prace` | `hospodarske` |
| `dravec` / `hrozba` | `hrozba`, částečně `lovne` u predátorů |
| `lovna_zver` | `lovne` |
| `humanoid` | člověk / NPC (taxon v Resources zatím otevřený) |
| Biologická cesta složek | **neukládá se** |
| `ActivityPeriod` | `Aktivita` |
| `DietType` | `DruhStravy` |
| `SocialStructure` | `StadniChovani` |
| `NejcastesiVyskyt` | `OblastVyskytu` |

## Pravidla

- Čeleď / kmen / řád do dat **nepatří**.
- Druh může být v několika skupinách (`prace` + `lovna_zver` u prasete).
- `Pozice` ve světě = instance, ne druh.
