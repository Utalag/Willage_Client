# Organismus

Jeden sešit: **datový model** živočichů + **pracovní katalog** parametrů (dříve sumData / DatovyModel / TODODodo).
Sbírá z oficiálních `_PARAMETRY.md` v Resources; ty se odtud nemění.
Dopočítané parametry jsou označené **dopočítané** včetně logiky.

## Osnova

### Datový model
1. [Architektura](#architektura)
2. [Identita a herní skupiny](#identita-a-herní-skupiny)
3. [Biologie](#biologie)
4. [Fyziologie — čas, hlad, žízeň, trávení](#fyziologie--čas-hlad-žízeň-trávení)
5. [Needs — datový model](#needs--datový-model)
6. [Psychologie — datový model](#psychologie--datový-model)
7. [Social — datový model](#social--datový-model)
8. [Reprodukce — datový model](#reprodukce--datový-model)
9. [Behavior — datový model](#behavior--datový-model)
10. [Memory a Learning — datový model](#memory-a-learning--datový-model)
11. [Vnímání — všímavost](#vnímání--všímavost)
12. [Chov — HusbandryProfile](#chov--husbandryprofile)
13. [Preference a návyky](#preference-a-návyky)
14. [Události a reakce](#události-a-reakce)
15. [Interakce](#interakce)
16. [Vyhodnocení a akce](#vyhodnocení-a-akce)
17. [Mapování Spolecne](#mapování-spolecne)
18. [Číselníky](#číselníky)
19. Checklist: [TODODodo.md](TODODodo.md)

### Katalog parametrů
20. [Cílová architektura](#cílová-architektura) … [Harvesting](#harvesting--butchery-získávání-a-zpracování-kořisti)
21. [Co ještě neřešíme](#co-ještě-neřešíme-vs-resources)
22. Ověřené principy z jádra simulace: [Principy_ze_simulace.md](Principy_ze_simulace.md)

---

# Datový model

## Architektura

Stav: **návrh k odsouhlasení**. Model je pro **živočichy**. Lidi a nestvůry teď nemodelujeme; stejné tři vrstvy (definice / dědičnost / instance) půjdou později zobecnit.

Pracovní katalog je v tomto souboru níže. Oficiální `_PARAMETRY.md` se odtud nemění.
Číselníky jsou sekce téhož sešitu. Checklist: [TODODodo.md](TODODodo.md).

**Skladba entity** (Resources): živá bytost = **jádro + zapojené moduly** ([Moduly](../Spolecne/Moduly_PARAMETRY.md), [Tvor](../Spolecne/Tvor_PARAMETRY.md)). Tento sešit drží **datová pole** druhu/jedince; katalog modulů v Spolecne se nekopíruje — mapování je v [Mapování Spolecne](#mapování-spolecne).

### Tři úrovně

| Úroveň | Otázka | Kde žije |
| --- | --- | --- |
| Organismus | Jak žije jedinec? | `AnimalInstance` + definice druhu |
| Společnost | Jak žijí jedinci spolu? | vztahy, skupiny, interakce — skupina je entita světa |
| Ekosystém | Jak žije svět? | populace, predace, migrace — **ne** uvnitř instance |

`Group` (konkrétní stádo) ≠ `Population` (všichni jedinci druhu v oblasti).

Jedno vyhodnocení pro všechny živé entity: biologické předpoklady, vrozené a získané preference, osobnost, stav, znalost okolí, vztahy, reakce na události. Žádná izolovaná logika na každou preferenci. Detail toku: [Vyhodnocení a akce](#vyhodnocení-a-akce).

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
Vzorec dědičnosti **není rozhodnutý** — viz [TODODodo.md](TODODodo.md).

### AnimalInstance

Složený stav jedince:

| Pole | Typ | Význam |
| --- | --- | --- |
| `Id` | Guid / string | Id jedince |
| `SpeciesId` | Reference | → `SpeciesDefinition` |
| `Identity` | Object | `AnimalIdentity` — [Identita](#identita-a-herní-skupiny) |
| `Genetics` | Object | `AnimalGenetics` |
| `TimeState` | Object | `LastSimulationTime`, `SimulationVersion` — [Fyziologie — datový model](#fyziologie--čas-hlad-žízeň-trávení) |
| `Biology` | Object | [Biologie](#biologie) (+ fyziologie potravy [Fyziologie — datový model](#fyziologie--čas-hlad-žízeň-trávení)) |
| `Needs` | Object | [Needs](#needs--datový-model) |
| `Psychology` | Object | [Psychologie](#psychologie--datový-model) |
| `Social` | Object | [Social](#social--datový-model) |
| `Reproduction` | Object | [Reprodukce](#reprodukce--datový-model) |
| `Husbandry` | Object? | jen `AnimalGroups` obsahuje `prace` — [Chov](#chov--husbandryprofile) |
| `Behavior` | Object | [Behavior](#behavior--datový-model) |
| `Perception` | Object | [Vnímání](#vnímání--všímavost) |
| `Memory` | Object | [Memory](#memory-a-learning--datový-model) |
| `Preferences` | Object | druh + genetika + získané — [Preference](#preference-a-návyky) |
| `Habits` | Object | denní režim a zvyky — [Preference](#preference-a-návyky) |
| `ModuleSet` | List | zapojené `ModuleId` + konfigurace (odkaz na Spolecne katalog) |
| `Conviction` | Integer? | −100…+100; u zvěře default **0**, modul volitelný |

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

`EmotionType` (8 kategorií) je návrh **enumu**. Rozšířené emoce (`Grief`, `Jealousy`, `Curiosity`) patří do **`EmotionCatalog`**, ne do téhož enumu. Viz [Číselníky](#číselníky).

## Oblasti

| # | Sekce | Stav |
| --- | --- | --- |
| 0 | Architektura | návrh |
| 1 | [Identita](#identita-a-herní-skupiny) | pole rozepsaná — druh + herní skupiny, bez čeledi/kmenů |
| 2 | [Biologie](#biologie) · [Fyziologie — datový model](#fyziologie--čas-hlad-žízeň-trávení) | tělo/HP kostra; čas/hlad/žízeň/trávení návrh |
| 3 | [Needs](#needs--datový-model) | kostra |
| 4 | [Psychologie](#psychologie--datový-model) | kostra |
| 5 | [Social](#social--datový-model) | kostra |
| 6 | [Reprodukce](#reprodukce--datový-model) | kostra |
| 7 | [Behavior](#behavior--datový-model) | kostra |
| 8 | [Memory](#memory-a-learning--datový-model) | kostra |
| 9 | [Vnímání](#vnímání--všímavost) | návrh ze Spolecne |
| — | [Mapování Spolecne](#mapování-spolecne) | ZivaBytost, Moduly, Tvor, … |

---

## Identita a herní skupiny

Stav: **návrh polí k odsouhlasení**. Architektura: [Architektura](#architektura). Číselníky: [Číselníky](#číselníky).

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
| `UrovenDruhu` | Úroveň druhu | Integer | Species | stored | ≥ 1 | Životy 1–6 / úroveň → [Biologie](#biologie) |

Rozměry / hmotnost / `SizeClass`: [Biologie](#biologie).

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

Pohlaví a věk nejsou genetický typ. Dědičné atributy / rysy → [Biologie](#biologie), [Psychologie](#psychologie--datový-model).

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

---

## Biologie

Stav: **kostra** (tělo, atributy, HP). Fyziologie potravy/času: [Fyziologie — datový model](#fyziologie--čas-hlad-žízeň-trávení) — **návrh polí**.  
Katalog: [katalog níže](#katalog-parametrů) — Atributy, Fyziologie, Životy, Mana, Zranitelnost.

## Objekty a vlastnictví

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `BodyMetrics` | Species (+ Instance přepis) | velikostní třída, výška, délka, hmotnost |
| `AttributeBaseline` | Species | výchozí hodnota atributů druhu (rozsah zvířat **doplnit**) |
| `AttributeGenes` | Genetics | vrozený potenciál (`Innate`) |
| `AttributeState` | Instance | aktuální hodnota; `Bonus` = **computed** z tabulky postihů |
| `AnimalTimeState` | Instance | viz [Fyziologie — datový model](#fyziologie--čas-hlad-žízeň-trávení) |
| `PhysiologyState` | Instance | Hunger / Thirst / Digestion / Energy / Nutrition / Sleep — detail v [Fyziologie — datový model](#fyziologie--čas-hlad-žízeň-trávení) |
| `PhysiologyProfile` | Species | BaseDefaults × SpeciesModifiers |
| `HealthState` | Instance | životy, zranění (katalog), později nemoci |
| `VulnerabilityProfile` | Species | seznam kódů A–P + násobič |
| `AnatomyPart` | Species | položka `Casti` — viz níže + `AnatomyCatalog` |
| `MovementConfig` | Species | konfigurace modulu `pohyb`: skupina, pohyblivost, vytrvalost, manévrování |
| `CombatSnapshot` | Species / Instance | modul `boj` (volitelný) — útok, obrana, zranitelnost |
| `TamingProfile` | Species (+ Instance progress) | modul `ochoceni` — pod prahem inteligence |
| `LootProfile` | Species | modul `korist` — co zbude po smrti / porážce |
| `VitalityLevel` | Species / Instance | `uroven_vitalita` — životaschopnost = úroveň **1 : 1** (Spolecne Tvor) |

`Unava` = **computed** z `MaxEnergie − Energie` (nesoulad s uloženou únavou v `ZivaBytost` → [TODODodo.md](TODODodo.md)).

### AnatomyPart — pole z `Casti_PARAMETRY`

| Id | DataType | Description |
| --- | --- | --- |
| `Id` | String | snake_case (`maso`, `kuze`, `kosti`, …) |
| `Nazev` | String | zobrazovaný název |
| `TypCasti` | String / katalog | hrubé třídění |
| `DovednostOdhaleni` | List | kdo část vidí jako samostatnou položku |
| `UrovenMin` | Integer | min. úroveň identifikace; 0 → neurčitý kus |
| `DovednostZiskani` | List | kdo umí oddělit / sklidit |
| `VytaznostPct` | Float? | podíl hmoty; křivka podle úrovně |
| `UcinneLatky` | List | zástupný |
| `Efekty` | List | jako Výživa (`leceni` / `otrava` / `posileni`) |
| `Jed*` | Object? | toxicita části |
| `Kvalita` | — | při získání: vzorec Spolecne Kvalita |
| `Vyziva` | Reference? | jedlá část → schéma `FoodNutrition` |

### MovementConfig (modul `pohyb`)

| Id | Description |
| --- | --- |
| `MovementGroup` | humanoid / zvěř / letec / vodní / … |
| `Mobility` | pohyblivost (DD „Pohyblivost“) |
| `Endurance` | vytrvalost pohybu ≠ fyziologická Energie |
| `Maneuvering` | jen letec / vodní |

### CombatSnapshot (modul `boj`, volitelný)

Tahový boj. Pět čísel souboje: **útočné číslo**, **útočnost**, **obranné číslo**, **iniciativa**, **kvalita zbroje**. Životy dál z `VitalityLevel`. Zranitelnost A–P je násobič typu útoku, ne tato čísla.

Humanoid má **zbraň** (tabulku dodá Zbraně). Zvíře má místo zbraně **přirozenou zbraň** se stejnými poli: tesáky, drápy, kopyta, …

#### Zbraň nebo přirozená zbraň (uložené)

| Id | Význam |
| --- | --- |
| `WeaponAttackNumber` | útočné číslo zbraně |
| `WeaponOffense` | útočnost zbraně |
| `WeaponDefenseNumber` | obranné číslo zbraně |
| `NaturalWeaponPartId` | u zvířete část těla (`tesaky`, `drapy`, `kopyta`) |

#### Čísla bojovníka (dopočítané)

Bonus `B(stupeň)` je [tabulka postihů a bonusů](#tabulka-postihů-a-bonusů-bonus-z-hodnoty).

| Id | Vzorec |
| --- | --- |
| `AttackNumber` | `WeaponAttackNumber + B(ceil((Síla + Obratnost) / 2))` |
| `Offense` | `WeaponOffense + B(Síla)` |
| `DefenseNumber` | `B(Obratnost) + WeaponDefenseNumber` |
| `Initiative` | základ pořadí; z čeho se skládá **doplnit**. Do porovnání vstupuje až s hodem |
| `ArmorQuality` | kvalita zbroje; bez zbroje **0**. Odečítá se od zranění, není bonus atributu |

`ceil` = zaokrouhlení **nahoru**. Průměr síly a obratnosti se do útočného čísla nepřičítá sám: nejdřív se z něj vezme bonus z tabulky a přičte se ten.

#### Hod k6

Útok, obrana i iniciativa se v kole porovnávají až po hodu šestistěnnou kostkou. Čísla výše jsou základ hodu.

| Hod | Vzorec |
| --- | --- |
| `AttackRoll` | `AttackNumber + k6` |
| `DefenseRoll` | `DefenseNumber + k6` |
| `InitiativeRoll` | `Initiative + k6` |

Vyšší `InitiativeRoll` začíná, nebo si vybírá svou akci. Soupeři se porovnají navzájem. Při shodě rozhoduje vyšší **Obratnost**, a když je i ta stejná, vyšší **Síla**.

#### Zásah

Porovnává se hod, ne holé číslo.

- `AttackRoll` ≤ `DefenseRoll` → úspěšná obrana.
- `AttackRoll` > `DefenseRoll` → potenciální zranění  
  `AttackRoll − DefenseRoll + Offense − 2 × ArmorQuality`.
- Výsledek **> 0** je zranění o tuto hodnotu. Jinak jde stále o úspěšnou obranu.

| Id | Owner | Storage | Description |
| --- | --- | --- | --- |
| `VulnerabilityCodes` | Species | stored | seznam A–P (+ Plus příznaky); preset „zvíře“ = bez A |
| `CombatInclination` | Species | stored | bojovnost / sklon k boji (≠ Personality.Aggression, ale souvisí) |
| `HitPoints` | Instance | stored / max computed | životy z `VitalityLevel` × (1–6) + Odolnost |

### TamingProfile (modul `ochoceni`)

Jen pod prahem inteligence druhu. Data z `Zivocichove` + Spolecne Chov / Tvor.

| Id | Owner | Description |
| --- | --- | --- |
| `TamingDifficulty` | Species | = `NarocnostOchoceni` |
| `TamingConditions` | Species | `PodminkyOchoceni` (text) |
| `IntelligenceGate` | Species | práh — nad ním modul není (humanoidi typicky —) |
| `TamingProgress` | Instance | 0–100 postup ochočení (**doplnit** křivku) |
| `IsTamed` | Instance | boolean |

Po ochočení může druh dostat podmnožinu `HusbandryProfile`.

### LootProfile (modul `korist`)

Co po tvoru zbude — ne inventář postavy. Váže na `AnatomyPart` + postupy Spolecne Zdroje.

| Id | Owner | Description |
| --- | --- | --- |
| `PartIds` | Species | seznam `AnatomyPart.Id` dostupných z těla |
| `DefaultProcedureIds` | Species | postupy bourání / sběru (odkaz do Spolecne Zdroje, ne kopie) |
| `YieldMassFraction` | Species? | orientační využitelná hmota (řezník ~30 %…100 %) |

Výsledek postupu: **šarže** materiálu (`množství` + `Kvalita`) — viz [Kvalita při sklizni](#kvalita-při-získání-části).

## BodyMetrics — rozměry a hmotnost

Jednotky: **metr** a **kg**. Přepočet z DD: **1 sáh = 1 m**, **1 coul = 1 cm**.

`SizeClass` = obecné označení výšky / velikostní třídy (enum). Není náhradou za přesná čísla.

### Species (výchozí / rozsah dospělce)

| Id | Name | DataType | Owner | Storage | Unit | Description |
| --- | --- | --- | --- | --- | --- | --- |
| `SizeClass` | Třída velikosti | Enum | Species | stored | `SizeClass` | A0…E; viz [Číselníky](#číselníky) |
| `HeightM` | Výška | Float | Species | stored | m | Typicky kohoutek / výška v kohoutku; u ptáků upřesnit |
| `LengthM` | Délka těla | Float | Species | stored | m | Bez ocasu, pokud zdroj říká jinak — poznamenat |
| `MassKgMin` / `MassKgMax` | Hmotnost | Float | Species | stored | kg | Rozsah dospělce, případně podle pohlaví |
| `HeightMMin` / `HeightMMax` | Výška (rozsah) | Float? | Species | stored | m | Volitelné, pokud druh silně kolísá |
| `CarryCapacityKg` | Nosnost | Float? | Species | stored | kg | U jezdeckých / tažných; vztah k Síle **doplnit** |

Mapování Resources: `HmotnostKg`, `VyskaKohoutkuM`, `DelkaTelaM`.

### Instance (jedinec)

| Id | DataType | Storage | Description |
| --- | --- | --- | --- |
| `HeightM` | Float | stored | aktuální výška; default z druhu ± genetika / věk |
| `LengthM` | Float | stored | aktuální délka |
| `MassKg` | Float | stored | aktuální hmotnost (mění se výživou, věkem) |
| `SizeClass` | Enum | computed nebo stored | obvykle z druhu; výjimečný jedinec může přepsat |

`SizeClass` by měl odpovídat největšímu relevantnímu rozměru jedince vůči horní mezi třídy. Automatický výpočet z `HeightM`/`LengthM` — **doplnit pravidlo**.

## Čísla (uložená vs dopočet)

| Parametr | Typ | Rozsah | Storage |
| --- | --- | --- | --- |
| Atribut hodnota | Integer | zvíře: doplnit; škála 1 = dítě, 21 = Herkules | stored |
| Atribut bonus | Integer | tabulka v katalogu | computed |
| Hlad, Žízeň, Spánek | Float | 0–100, vyšší = deficit | stored |
| Hydration, Výživa, Energie | Float | 0–100 / strop MaxEnergie; vyšší = lepší | stored |
| Digestion Remaining* | Float | kJ / jednotky / ml | stored |
| `MaxEnergie` | Float | `50 + Vyziva * 0.5` | computed |
| Životy / úroveň | Integer | **1–6** za úroveň; součet za úrovně | stored (přírůstek); max computed |
| Mana | Float | tabulka později (u zvířat často 0) | stored |
| Výška / délka | Float | m | stored |
| Hmotnost | Float | kg | stored |

Vzorce: [Fyziologie — datový model](#fyziologie--čas-hlad-žízeň-trávení) + katalog níže. Spánek stále bez `r, k`.

## Enum vs katalog

| | |
| --- | --- |
| Enum | `VulnerabilityCode` A–P, `SizeClass` A0–E, `HungerLevel`, `ThirstLevel`, `DigestionStatus` (štítek) |
| Katalog | `AnatomyCatalog`, `InjuryCatalog`, `DiseaseCatalog` |
| Číslo | atributy, fyziologie, životy, rozměry, hmotnost |

## Referenční bestiář (Dračí doupě): kůň

Laň (ani jiný jelenovitý) v tomto výpisu **nemá** bojovou reprezentaci. Jediný zvířecí vzor je **kůň**.
Řádek z bestiáře je **podmnožina** našeho modelu: neřeší potřeby, emoce, vztahy, metabolismus ani strom částí. Ta data u koně doplníme později, neodhadem z tohoto řádku.

| Pole DD | Hodnota | Kam v našem modelu |
| --- | --- | --- |
| Životaschopnost | 3 | úroveň / životní fond druhu — vztah k „1–6 životů za úroveň“ **není** uzavřený |
| Útočné číslo | (0 + 4) = 4, kopyta | přirozená zbraň, zranitelnost **B** (ne zápas A) |
| Obranné číslo | (−2 + 1) = 3 | v DD jiný rozklad; ve Willage `B(Obratnost) + obranné číslo zbraně` |
| Odolnost | 10 | atribut `odolnost` (pásmo 10–12 → bonus 0) |
| Velikost | C | `SizeClass.C` — do 3 m (větší než člověk, ≤ obr) |
| Bojovnost | 3 | sklon k boji; vedle Personality.Aggression, není totéž |
| Zranitelnost | zvíře | preset, ne výčet A–P. Zvíře typicky **nemá A** (zápas); kopyta padají pod **B** |
| Pohyblivost | 18/zvěř | pohyb; kategorie „zvěř“ |
| Vytrvalost | 14/zvěř | výdrž pohybu; není fyziologická Energie |
| Inteligence | 1 | atribut / kotva: 1 = spodní okraj škály (malé dítě / zvířecí). Není `SpeciesIntelligence` enum |
| Poklady | nic | kořist až přes Harvesting, ne „poklad“ |
| Zkušenost | 30 | odměna za překonání; mimo simulaci organismu |
| Ochočenost | 7 | číslo DD; náš `TamingDifficulty` je enum — převod **doplnit** |

Z textu bestiáře (orientace, ne herní vzorec Willage): jezdecký, tažný i závodní kůň; pomalejší tahoun mívá vyšší životaschopnost; divoký kůň (mustang) se ochočuje hůř. Nosnost v DD: do 70 jednotek zátěže, deset takových nákladů ≈ 300 mn, strop téměř 1200 mn. Do našeho modelu nosnost vstoupí až se sémantikou Síly / Velikosti, ne jako opsaný přepočet.

## Doplnit

- Strop atributů u zvířat; další kotvy kromě Síly (kůň: Odolnost 10, Inteligence 1)
- Laň / jelen: bojová reprezentace chybí (není druhý bestiářový řádek)
- Převod Životaschopnost 3 → životy 1–6 za úroveň
- Automatický výpočet `SizeClass` z výšky/délky; nosnost ↔ Síla
- Pohyblivost, Vytrvalost, Bojovnost, Ochočenost 7 → `TamingDifficulty`
- Preset zranitelnosti „zvíře“ rozepsat na A–P
- Násobiče zranitelnosti nad 32
- Termoregulace, dýchání, vylučování, bolest
- Mana u živočichů (default 0, pokud druh není magický)

---

## Fyziologie — čas, hlad, žízeň, trávení

Stav: **návrh polí**. Navazuje na [Biologie](#biologie) a katalog [katalog níže](#katalog-parametrů) → Fyziologie.
Enumy: [Číselníky](#číselníky).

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

Dlouhý hlad → klesá `Nutrition` → nižší `MaxEnergy` a horší regenerace (katalog).  
**Příjem jídla neplní Energy/Nutrition okamžitě** — jen přes Digestion → Absorption.  
Složení sousta: schéma `FoodNutrition` ze [Spolecne Vyziva](#mapování-spolecne) (kJ/100 g → `RemainingEnergyKJ`).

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

Needs (`NeedState`) odkazují na `Hunger.Value` / `Thirst.Value` — bez druhé kopie hodnoty ([Needs](#needs--datový-model)).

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

---

## Needs — datový model

Stav: **kostra**. Katalog: [katalog níže](#katalog-parametrů) — Needs System.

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

Fyziologické hodnoty (Hlad, Žízeň, Energie, …) žijí v [Fyziologie — datový model](#fyziologie--čas-hlad-žízeň-trávení). `NeedState` na ně odkazuje, nekopíruje je podruhé. Návrh mapování: `Hunger` → `HungerState.Value`, `Thirst` → `ThirstState.Value` (Hydration není Need). Pravidlo pro Sleep / Nutrition **doplnit**.

Hunting / Foraging / Play jsou aktivity v [Behavior](#behavior--datový-model), ne potřeby.

## Doplnit

- Pořadí priorit (přežití → bezpečí → …) vs váhy v profilu
- Decay pro žízeň, spánek, termo
- Které Needs jsou jen drive bez vlastní uložené veličiny

---

## Psychologie — datový model

Stav: **kostra**. Katalog: [katalog níže](#katalog-parametrů) — Personality, Emotional System, Mood System.

Vrstvy se nesmí slít: Personality (dlouhodobá) ≠ Emotion (událost) ≠ Mood (hodiny) ≠ Mental health (dny–týdny).

## Objekty

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `PersonalityGenes` | Genetics | `Innate` skóre rysů 0–100 (`RysyPovahy`) |
| `PersonalityState` | Instance | `Acquired` + **computed** `Effective = clamp(Innate + Acquired)` |
| `TemperamentLabel` | Species / Instance | `Povaha` — hrubý štítek (klidná, plašší, agresivní…); u zvěře často stačí |
| `TraitFlags` | Instance / Species | `Vlastnosti` — pojmenované znaky se znaménkem (`pile`, `bojacnost`…) z `TraitFlagCatalog` |
| `Aptitudes` | Genetics / Species | `Vlohy` — sklon k činnostem/atributům (u zvěře typicky jen druh) |
| `Courage` | Instance | `Statecnost` 0–100 — snášení strachu / hrozby |
| `DexterityDerived` | Instance | `Zrucnost` — **návrh:** computed z Obratnosti; u zvěře často nepoužito |
| `EmotionalState` | Instance | `Type` nebo `CatalogId`, `Intensity` 0–100, `Duration`, `Trigger`, `SourceEntityId?` |
| `MoodState` | Instance | `Happiness` (`Stesti`, −100…100 nebo 0–100 — **sjednotit**), `Stress` (`Stres`, u zvěře i strach) |
| `MoodFactorInstance` | Instance | `FactorId`, `Value` −100…100, `Weight`, `Sensitivity`, `Duration`, `Trend` |
| `OptionalAffects` | Instance | `Frustrace`, `Stud` — volitelné 0–100; u zvěře default vypnuto |
| `MentalHealthState` | Instance | slot (chronický stres, odolnost) — pole doplnit |
| `Conviction` | Instance | −100…+100; pásmo **computed** (`ConvictionBand`); zvěř default 0 |

`MoodType` je **computed** štítek z prahů, ne volba hráče a ne uložený enum jako zdroj pravdy.

`M_target = Σ(F·W·S) / Σ(W·S)`. Dynamika: exponenciální přiblížení (katalog).

Mapování Spolecne `ZivaBytost`: `Hlad`/`Zizen` → Fyziologie; `Unava` → computed; `Stres`/`Stesti` → Mood; `Povaha`/`RysyPovahy`/`Vlastnosti`/`Vlohy`/`Statecnost`/`Zrucnost` → tato sekce.

## Enum vs katalog

| | |
| --- | --- |
| Enum | `EmotionCategory` — 8 kategorií (Joy, Sadness, Fear, Anger, Surprise, Disgust, Affection, Calmness) |
| Enum | `ConvictionBand` — 5 pásem přesvědčení (viz Číselníky) |
| Katalog | `EmotionCatalog`, `PersonalityTraitCatalog` (= `RysyPovahy`), `TraitFlagCatalog` (= `Vlastnosti`), `MoodFactorCatalog`, `AptitudeCatalog` |
| Computed enum | `MoodType` |

Osobnostní skóre nejsou enum (Sociability 0–100 je číslo; název rysu je katalog).

## Doplnit

- Vzorec `Effective`
- Které emoce / stavy má který druh (`—` = nepoužívat)
- MoodFactor definice jako data
- Škála `Stesti`: 0–100 (ZivaBytost) vs Happiness −100…100 (Mood) — **sjednotit**
- Zda zvěř vždy zapojuje `Conviction`
- Vazba `EventReactionProfile` → `MoodFactorCatalog` → Mood — [Události](#události-a-reakce). Nové emoce a rysy se tím nepřidávají.

---

## Social — datový model

Stav: **kostra**. Katalog: [katalog níže](#katalog-parametrů) — Relationships, Hierarchy, Groups, Conflict System.

Tři oddělené věci: vztah ke konkrétnímu jedinci ≠ postavení ve skupině ≠ členství.

## Objekty

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `RelationshipState` | Instance (hrana A→B) | `SourceId`, `TargetId`, skóre, `RelationshipType` |
| `Group` | svět (ne uvnitř jedince) | identita skupiny, typ |
| `GroupMembership` | Instance | `GroupId`, role |
| `HierarchyScores` | Instance × Group | Authority, Dominance, Prestige, Power, Experience, Wealth |
| `HerdCohesion` | svět / computed | dočasná skupina v rádiusu (Všímavost t1254–t1256); řetěz přes vzájemný whitelist |
| `GroupDanger` | computed | nebezpečnost skupiny z lokálních bonusů členů; predátor vs hlad |
| `SharedAlarm` | Group | sdílený poplach — jeden člen detekoval hrozbu |
| `Conflict` | svět | typ, příčina, fáze, účastníci, intenzita |

Vztah je evidovaný oběma směry; hodnoty **nemusí** být symetrické (A→B ≠ B→A).

Skóre vztahu (0–100, návrh): Affection, Friendship, Love, Trust, Respect, Fear, Loyalty, Attachment, Rivalry, Hostility.

## Enum vs katalog

| | |
| --- | --- |
| Enum (dočasný) | `RelationshipType`: Stranger, Acquaintance, Friend, CloseFriend, Mate, Family, Rival, Enemy — **míchá typ a valenci**, rozdělit ([TODODodo.md](TODODodo.md)) |
| Enum | `ConflictPhase`, `ConflictResolution`, `ConflictCharacter` (Destructive / Constructive / Competitive / Survival) |
| Katalog | `ConflictCauseCatalog`, `CommunicationSignalCatalog`, typ skupiny může začít jako enum `SocialStructure` a konkrétní skupina je instance |
| Číslo | skóre vztahu, hierarchie, `Intensity` konfliktu |

`Conflict` nevybírá vítěze. Jednání řeší [Behavior](#behavior--datový-model).

Sociální potřeby (Companionship, …) jsou `NeedCatalog`, ne kopie Relationship.

## Doplnit

- Rozdělit `RelationshipType` na druh vazby vs. nepřátelství
- Zda Friendship/Love jsou skóre, typ, nebo obojí
- Hierarchie: které osy platí pro samotářský druh
- Communication zatím bez signálového modelu

---

## Reprodukce — datový model

Stav: **kostra**. Biologické stavy sem. Sociální párování je vztah `Mate` v [Social](#social--datový-model). Potřeba reprodukce je Need v [Needs](#needs--datový-model).

Biologická reprodukce (páření, březost, porod) je zde. Hospodářský provoz (`HusbandryProfile`) je **oddělený objekt** na druhu se značkou `prace` — data z [Chov](../Spolecne/Chov_PARAMETRY.md).

## Objekty

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `ReproductionRules` | Species | `ReproductionType`, `ReproductionMode`, `BrezostDny` / `InkubaceDny`, `PocetMladat` min/max, věk dospělosti |
| `ReproductionState` | Instance | `IsPregnant` nebo sezení, den cyklu, `PartnerId?`, péče o potomky |
| `HusbandryProfile` | Species (`prace`) | krmivo, spotřeba, ustájení, produkce — viz [Chov](#chov--husbandryprofile) |

## Enum vs katalog

| | |
| --- | --- |
| Enum | `ReproductionType` (Sexual, Asexual), `ReproductionMode` (Oviparous, Viviparous, Ovoviviparous) |
| Číslo | `BrezostDny`, `PocetMladat` min/max, `AgeDays` prahy fází |
| Katalog | ne (druhové odchylky jsou čísla na `SpeciesDefinition`) |

`LifeStage` potomka začíná `Embryo` / `Newborn` podle módu — prahy v [Identita](#identita-a-herní-skupiny).

## Doplnit

- Kdo může být `PartnerId` (pohlaví, druh, příbuznost)
- Rodičovská péče jako Need vs. stav
- Sezónnost říje
- Mapování na `BrezostDny` / `PocetMladat` v `Zivocichove`

---

## Behavior — datový model

Stav: **kostra**. Katalog: [katalog níže](#katalog-parametrů) — Behavior jako výstupní vrstva (DecisionMaking zatím ne).

Behavior je **co jedinec dělá**. Není to Need, Emotion ani Relationship.
Hunting uspokojuje Hunger; Play uspokojuje Stimulation.

## Objekty

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `InstinctProfile` | Species | váhy položek `InstinctCatalog` (lov, úkryt, migrace, hnízdění, …) |
| `BehaviorState` | Instance | aktuální aktivita (`BehaviorCatalog` id), cíl (`TargetId` / místo), zbývající čas |
| `DecisionInput` | computed | Needs + Emotions + Mood + Relationships + Perception + Memory → výběr aktivity |

Rozhodování má kontrakt v [Vyhodnocení a akce](#vyhodnocení-a-akce): výstup = jedna `Action`. Číselné váhy se nepíší, dokud neprojde scénář „samotný jelen“.

`Pozice` (`Vector3`, metry) patří instanci ve světě, ne druhu. Až bude napojení na Prostředí.

## Enum vs katalog

| | |
| --- | --- |
| Katalog | `BehaviorCatalog` (Eat, Drink, Hunt, Escape, Explore, Groom, …), `InstinctCatalog` |
| Enum | ne pro seznam činností |

Konfliktní jednání (ústup, souboj, …) jsou `ConflictResolution` v [Social](#social--datový-model); Behavior je provede.

## Doplnit

- Priorita, když se potřeby bijí (zvíře ≠ NPC žebříček)
- Zjednodušená sada činností zvěře (t1180): potrava, voda, útěk, stádo, odpočinek, migrace
- Co je cíl aktivity (entita, bod, skupina)

---

## Memory a Learning — datový model

Stav: **kostra**. V katalogu je oblast označená jako zatím ne.

Sem **nepatří** učení dovedností postavy (strop učitel − 5, fond bodů). To je meta-progression hráče / NPC v Resources.

Sem patří paměť zvířete a rysy získané zkušeností.

## Objekty

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `MemoryRecord` | Instance | co, kdy, `SourceEntityId?`, vazba na emoci / konflikt, síla vzpomínky |
| `AcquiredTraitDelta` | Instance | změna osobnostního rysu (viz [Psychologie](#psychologie--datový-model) `Acquired`) |
| `LearnedResponse` | Instance | podnět → preferovaná aktivita (katalog), vzniklá opakováním |

`PersonalityGenes` zůstávají ve genetice. Paměť je jen instance.

## Enum vs katalog

| | |
| --- | --- |
| Katalog | typ vzpomínky lze přidat do `MemoryKindCatalog` (útok, potrava, spojenec) — zatím neuzavírat jako enum |
| Číslo | síla / stáří vzpomínky |

Řetězec z katalogu: plachost (Personality) → vzpomínka na vlka (Memory) → strach (Emotion) → útěk (Behavior).

## Doplnit

- Zapomínání (decay síly)
- Zda mládě dědí `LearnedResponse` (ne — default jen genetika)
- Kapacita paměti
- Posun jedince mezi whitelist / blacklist přes paměť a náklonnost (Spolecne Všímavost)

---

## Vnímání — všímavost

Stav: **návrh polí** ze [Vsimavost_PARAMETRY](../Spolecne/Vsimavost_PARAMETRY.md). Modul `vnimani` (fáze 2), **stejné jádro** u všech živých bytostí; u zvěře jiné parametry.

### Species — `PerceptionProfile`

| Id | Typ | Význam |
| --- | --- | --- |
| `SmellOutputRadius` | Float | výstup pachu |
| `SoundOutputRadius` | Float | výstup zvuku |
| `VisibilityBase` | Float | výstup viditelnosti (velikost × pohyb × světlo × krytí — vzorec později) |
| `SmellInputRadius` | Float | vstup čichu |
| `HearingInputRadius` | Float | vstup sluchu |
| `VisionAngleDeg` | Float | zrak — úhel výseče; **za zády nevidí** |
| `VisionRange` | Float | zrak — dosah |
| `PassiveAwareness` | Float | pasivní % (číslo později) |
| `ActiveAwarenessBonus` | Float | bonus aktivního soustředění; blokuje jinou činnost |
| `DefaultWhitelistRules` | List | druh/skupina → klid |
| `DefaultBlacklistRules` | List | druh/skupina → ohrožení |

Čísla rádiusů / úhlů / % **doplnit později** (Spolecne bez čísel).

### Instance — `PerceptionState`

| Id | Typ | Význam |
| --- | --- | --- |
| `Suspicion` | Float | ukazatel podezření (plní podněty, časem klesá) |
| `AwarenessPhase` | Enum | `Calm` / `Suspicious` / `Detected` — **computed** z prahů |
| `IsActiveSensing` | Boolean | aktivní všímavost |
| `Whitelist` | List | entity/druhy — reakce klid |
| `Blacklist` | List | entity/druhy — ohrožení |
| `InterestList` | List | cíle `{TargetId, Priority, IsActive}` podle potřeb |
| `OutputModifiers` | Object | korekce činností (plížení, běh) + vítr z Prostředí |

**Ověření:** podnět vznikne jen při překrytí výstupu A se vstupem B (pach↔čich, zvuk↔sluch, viditelnost↔zrak). Síla roste s hloubkou překrytí.

**Seznamy:** určují **reakci**, ne to, zda se vnímání počítá. Whitelist neplní podezření; nezařazený normálně; blacklist zrychleně. Dvě vrstvy: výchozí druhové + výjimky jedince. Paměť / vztahy posouvají jedince mezi seznamy.

**InterestList:** priorita ze síly potřeby × hodnoty cíle × vzdálenosti (váhy později). Příležitost cestou + paměť rozdělaného cíle.

**Stádovost:** skupina v rádiusu soudržnosti jako dočasná entita s nebezpečností (Zivocichove); poplach sdílený — vazba na Social.Groups.

### Doplnit

- Konkrétní čísla profilů (vlk, jelen, kur…)
- Vzorec visibility a síly podnětu
- Prahy `AwarenessPhase`
- Vzorec priority InterestList

---

## Chov — HusbandryProfile

Jen druhy se značkou `prace` (nebo po ochočení podmnožina). Zdroj: [Chov_PARAMETRY](../Spolecne/Chov_PARAMETRY.md).

| Id | Typ | Jednotka | Význam |
| --- | --- | --- | --- |
| `FeedRefs` | List | — | `Krmivo` — odkazy na produkty / pastvu / vodu |
| `FeedConsumption` | Float / text | kg/den | `SpotrebaKrmiva` |
| `WaterNeedNote` | String? | — | `PotrebaVody` (litry až se sjednotí s Thirst) |
| `SpacePerHeadM2` | Float | m²/ks | `ProstorNaKusM2` |
| `HousingBuildingRef` | Reference? | — | `Ustajeni` → Budovy |
| `DaysToAdulthood` | Float | d | `DnyDoDospelosti` |
| `MilkYield` | Float? | | `ProdukceMleka` |
| `EggYield` | Float? | | `ProdukceVajec` |
| `WoolYield` | Float? | | `ProdukceVlny` |
| `MeatNote` | String? | — | `ProdukceMasa` (spíš porážka / Casti) |
| `ClimateNote` | String? | — | `Podnebi` / `Teplota` |
| `CareTasks` | List | — | `Pece` |
| `DiseaseHints` | List | — | `ZdraviNemoci` — bez mechaniky |

`BrezostDny` / `PocetMladat` žijí v `ReproductionRules` (nesdílet duplicitně, jen odkaz).

---

## Mapování Spolecne

Oficiální bloky v `Spolecne/` → kam v tomto modelu. Soubory se nemění.

| Soubor | Do modelu živočicha? | Kam |
| --- | --- | --- |
| [ZivaBytost](../Spolecne/ZivaBytost_PARAMETRY.md) | **ano** | Fyziologie + Psychologie (stavy 0–100, povaha, vlastnosti) |
| [Moduly](../Spolecne/Moduly_PARAMETRY.md) | **ano (odkaz)** | `ModuleSet` + fáze; katalog se nekopíruje |
| [Tvor](../Spolecne/Tvor_PARAMETRY.md) | **ano** | jádro specifikace zvěře; `VitalityLevel` 1:1; `Conviction`; Movement/Combat |
| [Vsimavost](../Spolecne/Vsimavost_PARAMETRY.md) | **ano** | [Vnímání](#vnímání--všímavost) |
| [Vyziva](../Spolecne/Vyziva_PARAMETRY.md) | **ano (potrava)** | `FoodNutrition` na materiálu / části → Digestion intake |
| [Casti](../Spolecne/Casti_PARAMETRY.md) | **ano** | `AnatomyPart` + Harvesting |
| [Chov](../Spolecne/Chov_PARAMETRY.md) | **ano u `prace`** | [HusbandryProfile](#chov--husbandryprofile) |
| [Kvalita](../Spolecne/Kvalita_PARAMETRY.md) | vazba | [Kvalita při získání](#kvalita-při-získání-části); vzorec ve Spolecne |
| [Zdroje](../Spolecne/Zdroje_PARAMETRY.md) | vazba | organismus = zdroj; `LootProfile` + `cinnosti` |
| [Materialy](../Spolecne/Materialy_PARAMETRY.md) | odkaz | šarže výstupů Casti; ne stav organismu |
| [Pestovani](../Spolecne/Pestovani_PARAMETRY.md) | **ne** | rostliny — mimo model živočicha |

### ZivaBytost → pole

| Spolecne | Model | Poznámka |
| --- | --- | --- |
| `Hlad` | `Hunger.Value` | vyšší = deficit |
| `Zizen` | `Thirst.Value` | |
| `Unava` | **computed** `MaxEnergy − Energy` | neukládat podruhé |
| `Stres` | `MoodState.Stress` | u zvěře i strach |
| `Stesti` | `MoodState.Happiness` | škála sjednotit |
| `Frustrace`, `Stud` | `OptionalAffects` | u zvěře default off |
| `Povaha` | `TemperamentLabel` | = dřívější Temperament druhu |
| `RysyPovahy` | `Personality*` 0–100 | |
| `Vlastnosti` | `TraitFlags` | katalog se znaménkem |
| `Vlohy` | `Aptitudes` | u zvěře spíš Species |
| `Zrucnost` | `DexterityDerived` | návrh z Obratnosti |
| `Statecnost` | `Courage` | |

### Moduly → `ModuleSet` (profil zvěře)

Jádro (fáze 1): `identita`, `anatomie`, `uroven_vitalita`, `potreby`, `povaha_rysy`, `rozhodovani`, `cinnosti`, `pohyb`.

Typicky fáze 2 u zvěře: `vnimani`, `vyziva`, `socialni_vazby` (volitelně), `rozvrh` (hrubě = `ActivityPeriod`).

Podle skupiny: `boj` → `CombatSnapshot`; `ochoceni` → `TamingProfile`; `korist` → `LootProfile`; `atributy` jen kde dává smysl; `presvedceni` / `Conviction` default 0.  
`rozvrh` u zvěře = hrubě `ActivityPeriod` (ne denní rozvrh NPC).

### FoodNutrition (z Vyziva_PARAMETRY)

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

### Kvalita při získání části

Vzorec zůstává ve [Spolecne Kvalita](../Spolecne/Kvalita_PARAMETRY.md) — sem jen vazba výsledku:

| Id | Kde | Význam |
| --- | --- | --- |
| `Kvalita` | šarže výstupu | aktuální kvalita instance |
| `KvalitaZaklad` | definice části / druhu | výchozí před vzorcem |
| `SkoreCinnosti` | jedna akce | volitelná minihra 0–100; bez ní default dovednost × nářadí |
| `KvalitaVysledek` | computed | `min(default + bonus(minihra), stropNastroje)` |

### Zdroje / Materiály (hranice)

Organismus je **zdroj** postupů (bourání, sběr částí) dle [Zdroje_PARAMETRY](../Spolecne/Zdroje_PARAMETRY.md).  
Výstup = **šarže** z [Materialy_PARAMETRY](../Spolecne/Materialy_PARAMETRY.md): zatím `množství` + `Kvalita`.  
Postup = podmínky (dovednost, nářadí, místo) → výstupy; provádí modul `cinnosti`.  
[Pěstování](../Spolecne/Pestovani_PARAMETRY.md) do modelu živočicha **nepatří**.

---

## Preference a návyky

Stav: **návrh polí**. Preference = co jedinec upřednostňuje. Návyk = co pravidelně dělá. Nejsou totéž: jelen preferuje místo s rozhledem; návyk je návrat na konkrétní místo každý večer.

Vrstvy (sčítají se, získaná může přepsat váhu):

| Objekt | Owner |
| --- | --- |
| `SpeciesPreferences` | Species |
| `GeneticPreferences` | Genetics |
| `AcquiredPreferences` | Instance |

### Společná položka `PreferenceEntry`

| Id | Typ | Význam |
| --- | --- | --- |
| `PreferenceId` | Reference | položka katalogu |
| `Domain` | Reference | `PreferenceDomainCatalog` |
| `TargetId` | Reference? | konkrétní položka (jablko, nora) |
| `FeatureId` | Reference? | vlastnost cíle (čerstvé, kryté) |
| `PreferenceValue` | Float | −100…+100 |
| `Weight` | Float | důležitost |
| `Context` | Object? | kdy platí (denní doba, sezóna, hlad) |
| `Source` | Enum | `Innate` / `Genetic` / `Acquired` |
| `Confidence` | Float | síla naučené preference |

**Přednost biologie:** preference jen řadí přípustné možnosti. `DietType`, toxicita `Jed*` a hlad mají přednost. Oblíbené jedovaté jídlo se **nebere**.

### Potrava — `FoodPreferences`

Není nový `DietType`. Druh jídla, konkrétní položka, čerstvost, `StavUpravy`, známá / neznámá / dříve odmítnutá.

Chování při příjmu (ne samostatná AI): výběr preferovaného sousta, odmítnutí neoblíbeného, ukládání, krmení mláděte, sdílení ve skupině, hledání podle denní doby.

### Úkryt

| Pojem | Význam |
| --- | --- |
| `HabitatPreference` | prostředí druhu — už `EnvironmentPreferenceCatalog` |
| `ShelterPreference` | typ místa: nora, jeskyně, hnízdo, stáj, louka; krytí, rozhled, únik, teplota, vlhkost, blízkost vody, sám / ve skupině |
| `HomeSite` | kde se jedinec nebo skupina skutečně vrací (instance / skupina, ne natvrdo z druhu) |

### Spánek — `SleepPreferences`

`SleepDurationMin` / `SleepDurationMax`, souvislý spánek vs kratší úseky, místo, povrch, sám / v páru / ve skupině, potřeba rozhledu nebo hlídání, citlivost na hluk, světlo a pohyb.

`Sleep` (deficit 0–100) ≠ `Rest` (ležení, přežvykování, pozorování bez spánku).

`CircadianProfile` zpřesňuje hrubý druhový `ActivityPeriod` (okna bdělosti a odpočinku). Čísla oken **doplnit**.

### Vyměšování — `EliminationPreferences`

Fyziologie odpadu je později (Health). Tady jen chování: `PreferredSubstrate`, `PreferredCover`, `PreferredDistanceFromHome`, `AvoidFoodArea`, `AvoidSleepArea`, `PrivacyPreference`, `GroupBehavior`, `ScentMarking`.

Fyzický objekt výkalu se nezavádí, dokud nemá herní význam (značkování teritoria ano jako signál, ne jako loot).

### Návyky — `HabitState`

| Id | Význam |
| --- | --- |
| `DailyRoutine` | opakovaný denní sled |
| `FeedingHabits` | kdy a kde jí |
| `SleepingHabits` | místo a čas spánku |
| `EliminationHabits` | místo vyměšování |
| `SocialHabits` | s kým tráví čas |

Návyk odkazuje na konkrétní `HomeSite` nebo časové okno. Vzniká opakováním (`Acquired`), není vrozená preference.

---

## Události a reakce

Stav: **návrh polí**. Entita nereaguje na to, co nemohla zjistit.

| Druh | Význam |
| --- | --- |
| `WorldEvent` | stalo se ve světě |
| `PerceivedEvent` | jedinec to zaznamenal (vnímání) |
| `KnownEvent` | dozvěděl se to od jiného |
| `InternalEvent` | uvnitř organismu (bolest, kritický hlad) |

### Záznam

| Id | Typ | Význam |
| --- | --- | --- |
| `EventId` | Reference | `EventCatalog` |
| `WorldTime` | Integer (long) | herní sekundy |
| `ActorId` | Reference? | kdo vyvolal |
| `TargetId` | Reference? | koho se týká |
| `LocationId` | Reference? | kde |
| `Intensity` | Float | síla |
| `Severity` | Float | závažnost |
| `Context` | Object | doplněk |

Kategorie katalogu (ne enum na každou větu): Biological, Feeding, Environmental, Shelter, Social, Relationship, Group, Reproduction, Threat, Activity, PlayerInteraction, Communication.

### `EventReactionProfile`

Druh má výchozí reakci; jedinec ji mění osobností, pamětí, potřebami a sociálním kontextem.

`PredatorDetected` → vnímání → appraisal (nebezpečí, osobnost, zkušenost, smečka/stádo, hlad) → strach, mood faktor hrozby, vzpomínka místa, `SharedAlarm`, motivace útěk. Dva jeleni smí reagovat jinak (útěk, varování, držení u mláděte, odklad u známého vlka).

`EventReactionProfile` → existující `MoodFactorCatalog` → Mood. Nové emoce se nepřidávají.

Nálada **nenařizuje** útěk. Mění ochotu riskovat, komunikovat a hledat bezpečí. Útěk je `Action`.

Následky jedné události jsou pravidla do oblastí, ne kód uvnitř události: psychologie, sociální skóre, paměť (a tím preference), potřeby, pravděpodobnost akce.

### Příklady (ne uzavřený seznam)

| Událost | Emoce | Nálada | Možné chování |
| --- | --- | --- | --- |
| Oblíbená potrava | radost | kladná | příjem |
| Nevhodná potrava | znechucení | záporná | odmítnutí |
| Narušení spánku | vztek / strach | záporná | přesun |
| Bezpečný úkryt | klid | kladná | odpočinek |
| Důvěryhodný jedinec | radost | kladná | přiblížení |
| Útok predátora | strach | záporná | útěk |
| Ztráta člena | smutek | dlouhodobě záporná | hledání, izolace |
| Pomoc hráče | náklonnost | kladná | další kontakt |
| Opakované ohrožení | strach | dlouhodobě záporná | vyhýbání místu nebo osobě |

---

## Interakce

Stav: **kostra**. Žádná nová vztahová skóre — interakce mění ta stávající.

### `InteractionProfile`

| Id | Význam |
| --- | --- |
| `SocialInitiative` | ochota zahájit kontakt |
| `ApproachTolerance` | tolerance přiblížení |
| `PreferredDistance` | sociální vzdálenost |
| `TouchTolerance` | fyzický kontakt |
| `RecognitionAbility` | rozpoznání jedinců |
| `ThreatSensitivity` | citlivost na hrozbu — **není** kopie Fearfulness |
| `SocialResponsiveness` | odezva na sociální podnět |
| `CommunicationRange` | dosah |
| `CommunicationChannels` | zvuk, postoj, pach, dotyk |

Část na druhu, část na jedinci.

### `InteractionCatalog`

Kategorie: sociální, fyzické, skupinové, potravní, reprodukční, komunikační, herní. Záznam: účastníci, podmínky, výsledek, následky jako událost.

Konkrétní volání (varovný křik jelena) se do katalogu signálů **zatím nevypisují** — jen kanály.

---

## Vyhodnocení a akce

Stav: **kontrakt**. Číselné váhy rozhodování **ne**. Pathfinding **ne**.

Tok: svět → `WorldEvent` → vnímání → `PerceivedEvent` / `KnownEvent` → appraisal → paměť, emoce, znalost → motivace (preference + potřeby + vztahy) → jedna `Action` → svět.

`WorldQuery` se ptá světa, neukládá jeho kopii:

| Dotaz | Výsledek |
| --- | --- |
| potrava | kandidáti; pořadí = přípustnost (`DietType`, `Jed*`, hlad) pak `FoodPreferences` |
| voda | nejbližší zdroj |
| úkryt | kandidáti podle `ShelterPreference`; `HomeSite` má přednost, když je bezpečný |
| stádo | členové v dosahu soudržnosti |
| predátor | poslední `PerceivedEvent` hrozby |
| útěk | směr od hrozby, průchodnost z `ITeren` |

### `Action`

Napojené na `BehaviorState` — druhý stav nevzniká.

| Id | Význam |
| --- | --- |
| `ActionId` | `BehaviorCatalog` |
| `TargetId` | cíl |
| `TargetType` | entita / místo / skupina |
| `Preconditions` | kdy smí začít |
| `Duration` | plánovaná délka |
| `Progress` | postup |
| `Interruptible` | lze přerušit |
| `Outcome` | výsledek |
| `Effects` | změny stavů a události |

Startovní akce: hledat vodu, pít, jíst, odpočívat, utéct, následovat stádo.

`MovementConfig` druhu (skupina, pohyblivost, vytrvalost, manévrování) zůstává. Instance nese cíl pohybu a přerušení. Průchodnost jen z `ITeren` (`JeNaPlose`, výška). Trasu nepočítáme.

### Kostry (bez čísel)

| Oblast | Co je pojmenované |
| --- | --- |
| `LifeCycle` | řídí přechody `LifeStage`; zdraví, bolest, termo, dýchání, vylučování, smrt = odkazy, ne vzorce |
| Společnost | vznik a rozpad skupiny, vůdce, teritorium vs domov vs home range, spolupráce |
| Ekosystém | `PopulationState`, `SpeciesInteraction`, potravní řetězec, sezóna — mimo instanci |
| Runtime | scheduler (co se počítá jak často), LOD detail / zjednodušení / populace, offline Δt |
| NPC znalost | hranice, ne dialog: `KnowledgeRecord`, `BeliefState`, kontext a záměr rozhovoru. NPC **nezná** globální stav světa. Do řeči jde jen **AI Context** (osobnost, vztah k hráči, emoce, nálada, potřeby, známé události, cíle, znalosti) — ne surový `AnimalInstance` |

---

## Číselníky

Stav: **návrh k odsouhlasení**, ne hotové definice v kódu.
Pravidlo: [Architektura](#architektura). České hodnoty v Resources se tímto souborem neruší — sloupec Mapování je převod.

## Pevné enumy

### AnimalSex

| Hodnota | Význam |
| --- | --- |
| `Unknown` | nezjištěno |
| `Male` | samec |
| `Female` | samice |
| `Hermaphrodite` | hermafrodit |
| `Asexual` | bez pohlaví / nepohlavní jedinec |

### LifeStage

`Embryo`, `Newborn`, `Juvenile`, `Adolescent`, `Adult`, `Senior`, `Dead`.

Prahy věku podle druhu doplnit. `Dead` je fáze záznamu, ne samostatný systém mrtvol.

### ActivityPeriod

| Enum | Resources `Aktivita` |
| --- | --- |
| `Diurnal` | `denni` |
| `Nocturnal` | `nocni` |
| `Crepuscular` | `soumrakova` |
| `Cathemeral` | v Resources zatím není |

### DietType

| Enum | Resources `DruhStravy` |
| --- | --- |
| `Herbivore` | `bylozravec` |
| `Carnivore` | `masozravec` |
| `Omnivore` | `vsezravec` |
| `Insectivore` | doplnit do Resources, pokud bude potřeba |
| `Piscivore` | stejně |
| `Frugivore` | stejně |
| `Nectarivore` | stejně |

### SocialStructure

| Enum | Resources `StadniChovani` (přibližně) |
| --- | --- |
| `Solitary` | `samotar` |
| `Pair` | pár — doplnit |
| `Family` | rodina |
| `Pack` | `smecka` |
| `Herd` | `stadni` / stádo |
| `Flock` | `hejno` |
| `Colony` | kolonie |
| `Swarm` | `roj` |

`tlupa` z Resources nemá samostatnou hodnotu — dočasně `Family` nebo `Herd`; rozhodnutí v [TODODodo.md](TODODodo.md).

### ReproductionType

`Sexual`, `Asexual`.

### ReproductionMode

`Oviparous` (vejcorodí), `Viviparous` (živorodí), `Ovoviviparous`.

### TamingDifficulty

| Enum | Resources |
| --- | --- |
| `AlreadyTame` | `uz_ochocen` |
| `Low` | `nizka` |
| `Medium` | `stredni` |
| `High` | `vysoka` |
| `PracticallyImpossible` | `prakticky_nemozna` |

### DangerLevel

`VeryLow`, `Low`, `Medium`, `High` ↔ `velmi_nizka` … `vysoka`. Mezistupně sjednotit s Resources.

### SpeciesIntelligence

`Low`, `Medium`, `High` ↔ `nizsi`, `stredni`, `vysoka`.
Není atribut jedince `inteligence`.

### EmotionCategory

Osm kategorií (enum): `Joy`, `Sadness`, `Fear`, `Anger`, `Surprise`, `Disgust`, `Affection`, `Calmness`.

### MoodType

Jen **dopočítaný** štítek: `Neutral`, `Happy`, `Excited`, `Calm`, `Tense`, `Stressed`, `Sad`, `Depressed`, `Apathetic`.
Neukládá se jako volba.

### RelationshipType

Dočasný enum: `Stranger`, `Acquaintance`, `Friend`, `CloseFriend`, `Mate`, `Family`, `Rival`, `Enemy`.
Míchá druh vazby a nepřátelství — rozdělit, viz [TODODodo.md](TODODodo.md).

### ConflictPhase

`Initiation`, `Escalation`, `Confrontation`, `Resolution`, `DeEscalation`, `Aftermath`, `Closed`.

### ConflictResolution

`Withdrawal`, `Negotiation`, `Compromise`, `Intimidation`, `Submission`, `Combat`, `Mediation`, `Reconciliation`, `Separation`, `Expulsion`.

### ConflictCharacter

`Destructive`, `Constructive`, `Competitive`, `Survival`.

### VulnerabilityCode

`A` … `P` (význam v katalogu, sekce Zranitelnost). `CPlus`, `DPlus`, `HPlus`, `PPlus` jako příznak na položce, ne další písmeno.

### HungerLevel

Dopočítaný štítek z `Hunger.Value` (výpočty běží na floatu):

| Enum | Rozsah (návrh) |
| --- | --- |
| `Satiated` | 0–10 |
| `SlightlyHungry` | 11–30 |
| `Hungry` | 31–50 |
| `VeryHungry` | 51–70 |
| `Starving` | 71–90 |
| `Critical` | 91–100 |

### ThirstLevel

Stejná pásma jako HungerLevel: `Hydrated`, `SlightlyThirsty`, `Thirsty`, `VeryThirsty`, `Dehydrated`, `Critical`.

### DigestionStatus

Dopočítané: `Empty`, `Digesting`, `Full` — z `DigestiveLoad` / kapacity zásobníku.

### AwarenessPhase

Dopočítané z `Suspicion`: `Calm`, `Suspicious`, `Detected`.

### ConvictionBand

Pásma z `Conviction` (−100…+100), hranice Spolecne Tvor (t1216):

| Enum | Rozsah |
| --- | --- |
| `LawfulEvil` (`zakonne_zly`) | −100 … −61 |
| `ChaoticEvil` (`zmatene_zly`) | −60 … −21 |
| `Neutral` (`neutralni`) | −20 … +20 |
| `ChaoticGood` (`zmatene_dobry`) | +21 … +60 |
| `LawfulGood` (`zakonne_dobry`) | +61 … +100 |

U zvěře výchozí Conviction **0**.

### FoodPrepState

`Raw` (`syrove`), `Cooked` (`varene`), `Dried` (`susene`), `Leached` (`vyluhovane`), `Milled` (`mlete`).

### SpoilRate

`Low` / `Medium` / `High` ↔ `nizka` / `stredni` / `vysoka` (Vyziva `Kazivost`).

### SizeClass (třída velikosti)

Přepočet DD: **1 sáh = 1 m**, **1 coul = 1 cm**.

| Enum | Popis | Horní mez třídy (přibližně) |
| --- | --- | --- |
| `A0` | drobní tvorové do velikosti obyčejné krysy | 25 cm (25 coulů) |
| `A` | menší nebo stejně velký jako trpaslík | 1,5 m (1,5 sáhu) |
| `B` | větší než trpaslík, menší nebo stejný jako člověk | 2 m |
| `C` | větší než člověk, menší nebo stejný jako obr | 3 m |
| `D` | větší než obr, menší než drak | 20 m |
| `E` | stejný jako drak nebo větší | bez horní meze |

`SizeClass` je **obecné označení**. Přesné rozměry (`HeightM`, `LengthM`, `MassKg`) jsou čísla v [Biologie](#biologie).  
Referenční kůň z bestiáře: **C**.

## Katalogy (ne enumy)

Nové položky se přidávají v datech.

| Katalog | Příklady | Poznámka |
| --- | --- | --- |
| `SpeciesCatalog` | `vlk_obecny`, `jelen_evropsky` | = `SpeciesDefinition`, ne enum druhů |
| `AnimalGroupCatalog` | `prace`, `dravec`, `humanoid`, `lovna_zver`, `hrozba` | základní herní skupiny; **nahrazuje uloženou biologickou taxonomii** |
| `RoleCatalog` | `npc`, `hospodarske`, `lovne`, `hrozba` | Resources; mapuje se na `AnimalGroupCatalog` |
| `NeedCatalog` | Hunger, Thirst, Sleep, Safety, Companionship | |
| `EmotionCatalog` | Grief, Jealousy, Curiosity, Frustration | mimo 8 kategorií enumu; kategorie může být `EmotionCategory` |
| `PersonalityTraitCatalog` | Sociability, Aggression, Curiosity, Patience | hodnota 0–100 |
| `BehaviorCatalog` | Eat, Drink, Hunt, Escape, Explore, Groom | |
| `InstinctCatalog` | Hunting, Hiding, Migration, Nesting | |
| `ConflictCauseCatalog` | ResourceScarcity, Fear, Dominance, Jealousy | |
| `AnatomyCatalog` | Head, Torso, Heart, Limbs | strom, ne pevný seznam v kódu |
| `DiseaseCatalog` | jednotlivé nemoci | prázdné, dokud nebude Health |
| `InjuryCatalog` | Fracture, Wound, Burn, Bite | |
| `CommunicationSignalCatalog` | WarningCall, MatingCall, ThreatDisplay | |
| `EnvironmentPreferenceCatalog` | Forest, Grassland, Mountain, Wetland, Village | výskyt; biomy nejsou enum |
| `MoodFactorCatalog` | Physiological, Occupational, Social, … | faktory nálady; plní je `EventReactionProfile` |
| `MemoryKindCatalog` | Attack, Food, Ally | neuzavřeno |
| `PreferenceDomainCatalog` | Food, Shelter, Sleep, Elimination, Social, Activity | |
| `EventCatalog` | PredatorDetected, FoodFound, … | kategorie, ne věta = enum |
| `InteractionCatalog` | Approach, Groom, AlarmCall, … | kanály ano, konkrétní volání později |
| `TraitFlagCatalog` | `pile`, `klid`, `lenost`, `bojacnost`, `tvrdohlavost` | ZivaBytost `Vlastnosti` |
| `AptitudeCatalog` | vlohy k činnostem / atributům | ZivaBytost `Vlohy` |
| `ModuleCatalog` | `identita`, `potreby`, `vnimani`, … | = Spolecne Moduly (ne kopírovat sem) |
| `MovementGroupCatalog` | zvěř, humanoid, letec, vodní | konfigurace `pohyb` |

## Co zůstává číslo

Hlad a další potřeby 0–100, atributy, životy, intenzita emoce, skóre vztahu, Happiness / Stesti, Conviction −100…100, Suspicion, násobič zranitelnosti, rádiusy vnímání.

---

Checklist otevřených bodů: [TODODodo.md](TODODodo.md).

---

# Katalog parametrů

## Cílová architektura

### Organismus — vrstvy + Needs

**Needs System** = univerzální katalog a priority (co organismus *chce uspokojit*).  
Hodnoty/stav často žijí v Physiology / Health / Social / Psychology — Needs je nesjednocuje do jedné hromady čísel, ale řídí AI priority a profily druhu.

1. **Needs** — Basic / Safety / Social / Psychological / Extended / Species-Specific  
2. **Physiology / Health / Reproduction** (`Biology`) — tělesný stav  
3. **Social** — Relationships, Hierarchy, Groups, Communication, **Conflicts**, Cooperation  
4. **Psychology** — Personality → Emotions → Mood → Mental Health (+ Memory, Motivation, DecisionMaking)  
5. **Behavior** — co skutečně dělá (včetně průběhu konfliktu)

**Jeden Needs System ≠ jedna sada potřeb.** Druh, věk, pohlaví, zdraví, Personality, prostředí → které potřeby jsou aktivní a jakou mají Importance.  
**Need** ≠ Relationship ≠ Activity. **Conflict** ≠ Combat — konflikt je situace (příčina → fáze → řešení); boj je jedna z Resolution.

### Resources & Crafting — materiálový svět

Samostatná větev vedle organismu. Princip:

**Entita obsahuje materiál. Hráč (dovednost × nářadí) materiál získá, rozloží a zpracuje.**  
Loot není pevný seznam předmětů. Jeden společný systém pro řezníka, koželuha, alchymistu… — liší se odbornost (Extraction / Decomposition / Processing), ne jiný engine.

```
Simulation
├── Biology / Social / Psychology / Behavior   ← organismus (viz výše)
│
└── Resources
    ├── Loot
    │   ├── LootDefinitions
    │   ├── LootProfiles          ← potenciál druhu / instance
    │   ├── Extraction
    │   └── Harvesting
    ├── Materials
    │   ├── Organic
    │   ├── Mineral
    │   └── Synthetic
    ├── Decomposition             ← obecný strom, ne jen řeznictví
    │   ├── DecompositionRules
    │   ├── MaterialSeparation
    │   └── YieldCalculation
    └── Processing
        ├── Butchery
        ├── Tanning
        ├── Refining
        └── Alchemy

Skills (napojení)
├── Hunting
├── Butchery
├── Tanning
├── Alchemy
└── Crafting
```

Organismus (zkrácený strom — detail v sekcích níže):

```
Simulation (organismus)
├── Needs                    ← registry + NeedState + SpeciesNeedProfile
│   ├── Basic / Safety / Social / Psychological / Extended
│   └── SpeciesSpecific
├── Biology → Physiology, Health, Reproduction
├── Social → Relationships, Hierarchy, Groups, Communication, Conflicts, Cooperation
├── Psychology → Personality, Emotions, Mood, MentalHealth, Memory, Motivation, DecisionMaking
└── Behavior                 ← aktivity + průběh konfliktu (DecisionMaking)
```

Detail Needs:

```
Needs
├── NeedDefinition (katalog)
├── NeedState (instance organismu)
├── NeedProfile (druh / jedinec: Importance, Sensitivity, IsActive)
└── Categories → Basic, Safety, Social, Psychological, Extended, SpeciesSpecific
```

Detail Social:

```
Social
├── Relationships → RelationshipState, Types, Dynamics, Affection, Trust…
├── Hierarchy → Dominance, Authority, Prestige, Power, SocialRoles
├── Groups → Membership, GroupIdentity, GroupDynamics, Leadership
├── Communication
├── Conflicts → Detection, Causes, Types, Participants, Escalation, Resolution, Consequences, History
└── Cooperation
```
*(Social Needs jako kategorie Needs System — ne duplicitní podsystém.)*

Detail Psychology:

```
Psychology
├── Personality → Temperament, CharacterTraits, Instincts
├── Emotions → EmotionalState, Triggers, Decay, Responses
├── Mood → MoodFactors (data) → MoodCalculation → MoodState → MoodEffects
├── MentalHealth → chronický stres, odolnost, dlouhodobá pohoda…
├── Memory → Experiences, Associations, LearnedResponses
├── Motivation
└── DecisionMaking
```

### Oddělení typů (povinné)

| Typ | Příklad | Proměnlivost |
| --- | --- | --- |
| Personality | Plachost | dlouhodobá (vrozená ± získaná) |
| Mental Health | Chronický stres / dlouhodobá pohoda | dny–týdny+ |
| Mood | Špatná nálada po konfliktu | hodiny–dny |
| Emotion | Strach z vlka teď | krátkodobá (událost) |
| Need (fyziologická) | Hlad | průběžná |
| Need (sociální) | Společnost | průběžná |
| Relationship | Důvěra k jedinci X | středně–dlouhodobá |
| Memory | Špatná zkušenost s vlkem | dlouhodobá |
| Motivation | Touha utéct | krátkodobá |
| Behavior | Útěk | okamžité jednání |

Cyklus: Physiology + Social + Personality + Memory → **Emotion** → **Mood** (plynule k target) → Motivation / DecisionMaking → Behavior → nové události.

### Mapování Biology → tento sešit

| Strom | U nás | Stav |
| --- | --- | --- |
| Physiology.Hunger | Hlad | rozpracováno (+ Time/Digestion) |
| Physiology.Thirst | Žízeň (odděleně od Hydration) | rozpracováno |
| Physiology.Hydration | stav zavodnění | rozpracováno |
| Physiology.Digestion | zásobník + vstřebávání | návrh |
| Physiology.Sleep | Spanek | kostra prahů |
| Physiology.Energy | Energie (+ Unava, StavOrganismu) | rozpracováno |
| Physiology.Nutrition | VyzivaOrganismu | rozpracováno |
| Physiology.Metabolism | spotřeba E + sazby druhu | rozpracováno |
| Health.* | Životy (+ později) | téměř prázdné |
| Reproduction.* | — | ne |

### Mapování Social → tento sešit

| Strom | U nás | Stav |
| --- | --- | --- |
| Social (Needs kategorie) | Social Needs v Needs System | katalog |
| Social.Relationships | Source→Target, asymetrické skóre | rozpracováno |
| Social.Hierarchy | Authority / Dominance / Prestige / … | rozpracováno |
| Social.Groups | členství ve více skupinách + vlastní hierarchie | rozpracováno |
| Social.Communication | signály, řeč | ne |
| Social.Conflicts | Conflict System | rozpracováno |
| Social.Cooperation | spolupráce | ne |

### Mapování Psychology → tento sešit

| Strom | U nás | Stav |
| --- | --- | --- |
| Personality | společné skóre 0–100 + katalogy | katalog |
| Emotions | Emotional System (Intensity / Duration / Trigger) | katalog |
| Mood | Mood Factors → vážený M_target → MoodState (+ MoodType štítek) | katalog |
| MentalHealth | dlouhodobý psychický stav | princip / slot |
| Memory / Learning | — | ne |
| Motivation | krátkodobé cíle AI (≠ Mood.Motivation parametr) | ne |
| DecisionMaking | volba Behavior | ne |

### Mapování Resources → tento sešit / zdroje

| Strom | U nás / oficiální docs | Stav |
| --- | --- | --- |
| LootProfile / Casti | `Spolecne/Casti_PARAMETRY.md` + druh | sběr + rozšíření |
| Extraction / Harvesting | dovednost × nářadí → co jde získat | princip |
| Decomposition | Resource Decomposition Tree | princip |
| Processing | Butchery / Tanning / Alchemy / … | princip |
| Yield / Kvalita | výtěžnost %, `Kvalita_PARAMETRY`, zachování hmoty | částečně ve zdrojích |
| Skills | `Postava/Dovednosti_PARAMETRY.md` (lov, řeznictví, alchymie…) | sběr |

### Mapování Needs → tento sešit

| Kategorie | Stav |
| --- | --- |
| Needs System (celek) | rozpracováno (katalog + principy) |
| Basic → Physiology | Hlad/Žízeň/Energie/Spánek/Výživa ano; termo/dýchání/vylučování chybí |
| Safety | katalog |
| Social / Psychological / Extended / SpeciesSpecific | katalog |
| Priority gaps (6) | Sleep&Rest, Thermo, Pain, Autonomy, Stimulation, Reproduction |

Namespace (později): `Willage.Simulation.Needs.*`, `.Biology.*`, `.Social.*`, `.Psychology.*`, `.Behavior`, `.Resources.*`.

## Co ještě neřešíme (vs Resources)

Tento sešit = hlavně **organismus + sociální/psychická simulace + princip Harvesting**.  
Níže oblasti, které Resources už mají (nebo kostru), a sem ještě nepatří / jen zmínka.

### Herní skupiny — chybí jako celek
- **Suroviny** — katalog, hustota, palivo, těžba/nástroje, světový zdroj (`BunkaTerenu`, vodní těleso)
- **Rostliny** — taxonomie, `UzitkovaKategorie`, instance vegetace, `ParametryVegetace`, produkty ≠ suroviny
- **Živočichové** — taxonomie, `Role`, list druhu (`TypMasa`, ochočení, `Nebezpecnost`, denní aktivita…), zjednodušená AI zvěře (t1180)
- **Prostředí** — terén, iso kamera, den/noc, počasí, render distance, vodní tělesa
- **Postava** — pohyb, dosah, inventář/`Nosnost`, `UrovenPostavy`, sloty vybavení
- **Nářadí** — typ + `KvalitaMin`, opotřebení, `ruka`, obsluha dovedností
- **Vybavení** — sloty, batoh, šití
- **Budovy** — účel, části/materiál, obyvatelé, izolace, údržba, stanice, plán vs volná stavba
- **NPC** — `PrioritaPotreb`, peníze, rozvrh, rodina↔domov, učení, odchod/příchod, SpecialniNPC, trh
- **Nestvůry** — teritorium, nájezdy, `StrachZ`; Zranitelnost/Ochočení/Manévrování → [Zranitelnost](#zranitelnost) (částečně)
- **Zbraně** — tabulka útočného čísla, útočnosti a obranného čísla **dodat**; vzorec souboje je v CombatSnapshot. Kódy A–P a dosah dál otevřené
- **Výrobky** — recepty, `UrovenMin`, lektvary/nápoje, efekty
- **Obchod** — směna, cena (kvalita×vzácnost), měna, služby včetně učení

### Společné bloky — chybí / jen odkaz
- **Kvalita** — `Kvalita`/`KvalitaZaklad`/`SkoreCinnosti`; `default + minihra + strop`; lifecycle (sklizeň→výrobek→opotřebení→oprava); multi-skill/multi-tool; cena v Obchodu
- **Dovednosti** — katalog skupin, fond `atribut × (5 + floor(UrovenPostavy/2))`, zkouška bez dovednosti, **Učení** (strop = učitel−5, cena/doba, NPC)
- **Pěstování** — zemina/pH, spon, výnos, semena, klima, sezóny, les vs pole…
- **Chov** — krmivo, ustájení→Budovy, březost, produkce (mléko/vejce/vlna…)
- **Výživa (potravina)** — kJ/100 g, makra, `Jed*`, `Efekty`, trvanlivost/kazivost, `StavUpravy`, `JedlaCast`
- **Části** — plná tabulka (`DovednostOdhaleni`/`Ziskani`, `UrovenMin`, `VytaznostPct`…) — princip v Harvesting ano

### ZivaBytost / Postava — nesoulad nebo mezera
- **Vlohy**, **Zrucnost** (← obratnost), **Vlastnosti** (`pile`/`lenost`…), mapování `Povaha`/`RysyPovahy` ↔ Personality
- **Statecnost / Frustrace / Stud** jako uložené 0–100 ve ZivaBytost vs vrstvy Psychology — sladit
- **Únava** oficiálně uložená vs u nás **dopočítaná** — sladit
- **Stres / Štěstí** — jen směrování na Mood; chybí sémantika 0–100 a podmnožina u zvěře
- Semantic efekty atributů (síla→nosnost, odolnost→životy…) — máme jen bonusovou tabulku
- Strop atributů u **zvířat**; druhová `Inteligence` / `Nebezpecnost` / `StadniChovani` ↔ entity
- NPC **PrioritaPotreb** (přežití → bezpečí/spánek → práce → sociální) — katalog Needs bez pořadí

### Už v osnově jako „zatím ne“
Health (nemoci/bolest), Reproduction biologie, Memory/Learning/Motivation/DecisionMaking, Communication, Cooperation, Mental Health (detail), Mana tabulka, Needs gaps (termo, dýchání…).

## Entita

### Identita / výskyt

- ID
- Name
- Druh:
    - zvíře
    - humanoid
    - nestvůra
- magické:
    - ano
    - ne
- Uroven — úroveň entity (vstup do Životů a fondu dovedností u postavy)
- **NejčastějšíVyskyt** — kde se entita / druh typicky vyskytuje (biom, podnebí, den/noc, typ lokace: les, pastvina, jeskyně, vesnice…)  
  Sběr: `Zivocichove.OblastVyskytu`, `Prostredi`; u nestvůr i teritorium. Může být seznam + váhy (hlavní vs vzácný výskyt).

### Atributy

Herní stats (≠ Personality). Sběr: `Postava/Atributy_PARAMETRY.md`.

Každý atribut má:

| Pole | Význam |
| --- | --- |
| **Hodnota** (stupeň) | uložená hodnota atributu |
| **Bonus** | **dopočítané** z hodnoty podle tabulky postihů/bonusů (níže) |

| Atribut | Id |
| --- | --- |
| Síla | `sila` |
| Obratnost | `obratnost` |
| Odolnost | `odolnost` |
| Inteligence | `inteligence` |
| Charisma | `charisma` |
| Vzhled | `vzhled` |

*(Únava sem nepatří — ve Fyziologii jako dopočítaná.)*

#### Rozsah hodnoty podle druhu entity

| Druh entity | Default rozsah **hodnoty** |
| --- | --- |
| Humanoid (postava, NPC, …) | **1–21** |
| Nestvůra | **1–40** |
| Zvíře | **doplnit** |

Stejná významová škála napříč druhy — nestvůra může přesáhnout lidský strop.

#### Orientace škály (Síla — referenční)

| Hodnota | Reprezentace |
| --- | --- |
| **1** | malé dítě |
| **21** | Herkules (humanoidní strop default) |
| **~30** | drak (orientačně) |
| 40 | horní default nestvůr |

Ostatní atributy: stejný numerický rozsah; kotvy významu **doplnit**.

#### Tabulka postihů a bonusů (Bonus z hodnoty)

Inspirace DD — platí pro každý atribut stejně. Bonus se **neukládá**, počítá se z hodnoty.

**1–21 (humanoidní pásmo)**

| Stupeň vlastnosti | Postih nebo bonus |
| --- | --- |
| 1 | −5 |
| 2–3 | −4 |
| 4–5 | −3 |
| 6–7 | −2 |
| 8–9 | −1 |
| 10–12 | 0 |
| 13–14 | +1 |
| 15–16 | +2 |
| 17–18 | +3 |
| 19–20 | +4 |
| 21 | +5 |

**22+ (nad humanoidní strop — nestvůry / výjimečné)**

| Stupeň | Bonus |
| --- | --- |
| 22 | +5 |
| 23–24 | +6 |
| 25–26 | +7 |
| 27–28 | +8 |
| 29–30 | +9 |
| 31–32 | +10 |

Od 22 dál: krok **+1 bonus za 2 stupně** (sudé páry).  
33–40: **dopočítat stejným krokem** (návrh: 33–34 → +11 … 39–40 → +14), dokud nebude oficiální tabulka doplněna.

Poznámka: stupeň **21 i 22** dávají **+5** (přechod tabulek).

### Needs System

Univerzální systém potřeb pro lidi i zvířata. **Jeden systém, různé profily** — ne stejný seznam aktivních potřeb u všech entit.

`CurrentValue` = míra **nenaplnění** (0 = uspokojeno, 100 = kritické) — konzistentní s AI a s orientací Hladu.

#### Technický model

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

#### Kategorie

##### Basic Needs (biologické přežití)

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

##### Safety Needs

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

##### Social Needs

Společnost, Sounáležitost, Přijetí, Komunikace, Přátelství*, Láska*, Rodina*, Intimita, Uznání, Spolupráce, Péče, Reprodukce.  
\*Přátelství/Láska/Rodina jako *potřeba budovat* vs. Relationship skóre k jedinci — nerozmělňovat.

##### Psychological Needs

Autonomie, Svoboda, Kompetence, Esteem, Purpose, Self-Actualization, Curiosity, Learning, Stimulation, Control, Privacy, Identity.  
U zvířat: autonomie ≈ možnost samostatného pohybu/rozhodování, ne lidská „osobní svoboda“.

##### Extended Needs

Entertainment, Play, Recreation, Exploration, Adventure, Creativity, Work Fulfillment, Aesthetics, Spirituality, Tradition, Competition, Ownership.

##### Species-Specific Needs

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

#### Priority gaps (doplnit přednostně)

1. **Sleep & Rest** — spánek, únava, regenerace, denní rytmus  
2. **Thermoregulation** — teplota, chlad/horko, ochrana před počasím  
3. **Pain & Discomfort** — bolest, nepohodlí, reakce na zranění  
4. **Autonomy** — svoboda pohybu, rozhodování, kontrola  
5. **Stimulation** — zvědavost, hra, objevování  
6. **Reproduction & Parenting** — partnerské, reprodukční, rodičovské potřeby  

#### Profily druhu (příklady aktivních oblastí)

| Druh | Důraz |
| --- | --- |
| Člověk | potrava, odpočinek, bezpečí, vztahy, autonomie, uznání, rozvoj |
| Vlk | potrava, voda, odpočinek, bezpečí smečky, vazby, teritorium, reprodukce |
| Jelen | potrava, voda, bezpečí, úkryt, pohyb, reprodukce, sezónní sociální kontakt |
| Rys | potrava, voda, odpočinek, bezpečí, teritorium, lov, reprodukce (samotář) |

### Fyziologie

Tělesný stav a metabolismus — **backing store** pro Basic Needs (Hlad, Žízeň, Energie, Spánek, Výživa…).  
Formální pole: [Fyziologie — datový model](#fyziologie--čas-hlad-žízeň-trávení).  
Sociální/psychologické potřeby → Needs + Social / Psychology. Emoce/nálada → Psychology.

**Oddělené systémy:** Hunger · Thirst · Digestion · Metabolism (Energy + Nutrition).  
Nejsou jedna proměnná — sytost ≠ výživa; energie ≠ hydratace.

#### Rozhodnutí (čas + trávení + druh)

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

#### Orientace stupnic (0–100)

- Hlad, Žízeň, Spánek: **vyšší = větší deficit**
- Energie, VyzivaOrganismu, Hydration: **vyšší = lepší stav**
- Satiety, Appetite: pomocné signály (ne přesný opak Hladu)

#### Uložené veličiny (Instance)

| Skupina | Pole | Význam |
| --- | --- | --- |
| Time | `LastSimulationTime`, `SimulationVersion` | poslední přepočet jedince |
| Hunger | `Value`, `Appetite`, `Satiety`, `LastMealTime` | potřeba potravy + signály |
| Thirst | `Value`, `Hydration`, `LastDrinkTime` | potřeba vody + zavodnění |
| Digestion | `RemainingEnergyKJ`, `RemainingNutrients`, `RemainingWaterML`, `DigestiveLoad` | zásobník ke vstřebání |
| Energy / Nutrition | `Energy`, `Nutrition` (`VyzivaOrganismu`) | krátkodobá výkonnost / dlouhodobá výživa |
| Sleep | `Spanek` | deficit spánku (**kostra**) |

`VyzivaOrganismu` ≠ data jídla `Vyziva` (kJ/100 g ve zdroji).

#### Dopočítané

- MaxEnergie — `MaxEnergie = 50 + VyzivaOrganismu * 0.5`
- Unava — `Unava = MaxEnergie - Energie`
- StavOrganismu — z prahů Energie
- `HungerLevel` / `ThirstLevel` / `DigestionStatus` — enum štítky z čísel
- Energie po kroku: `Energie = min(Energie, MaxEnergie)`

#### Species — PhysiologyProfile (base × modifiers)

Sazby **za herní den** (trávení: podíl / herní hodinu). Druh neukládá duplicitně vše od nuly — bere BaseDefaults a násobiče/přepisy.

| Skupina | Příklady sazeb |
| --- | --- |
| Hunger | `BaseHungerRate`, `ActivityHungerRate`, `HungerRecoveryRate`, `CriticalHungerThreshold` |
| Thirst | `BaseWaterLoss`, `ActivityWaterLoss`, `WaterRequirement`, `HydrationRecoveryRate`, `CriticalThirstThreshold` |
| Digestion | `DigestionRate`, efficiency E/N/voda, `StomachCapacityKJ` |
| Metabolism | `BaseEnergyDrain`, `ActivityEnergyDrain` |

#### Proměnné modelu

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

#### Vzorce (herní čas)

- hlad: `dH/dt = r_h + k_a · A`
- energie: `dE/dt = −r_e − k_e · A`
- výživa při dlouhém hladu: `dN/dt = −r_n · max(0, H − H₀)`
- ztráta vody: `W_loss = (r_w + k_w · A) · Δt`
- trávení složky: `D = min(R, R · r_d · Δt_hours)`, `Absorbed = D · Efficiency`
- Spánek: vlastní `r, k` — **doplnit**

Neplatí `E = 100 − H`.

#### Vztahy (slovně)

- Hlad / žízeň rostou s časem a aktivitou → hledání jídla / vody
- Příjem potravy → zásobník Digestion; **ne** okamžité E/N
- Vstřebávání → ↑ E, N, Hydration; úprava H / Satiety / Appetite
- Pití (+ voda z jídla) → ↑ Hydration, ↓ Thirst
- Aktivita → ↑ spotřeba E a vody, rychlejší růst H
- Dlouhý hlad → N klesá → nižší MaxEnergie a regenerace

#### Jídlo a voda (vazba)

- Data potraviny: `Spolecne/Vyziva_PARAMETRY.md` (EnergieKJ_100g, živiny, …)
- Příjem: přičíst kJ / živiny / ml vody do `DigestionState` (limit `StomachCapacityKJ`)
- Absorption tick plní Energy / Nutrition / Hydration podle efficiency
- Odpad z neabsorbovaného zbytku v 1. verzi nesimulujeme dál

#### Prahy — Hlad → HungerLevel

| Rozsah | Enum / stav | Důsledek (návrh) |
| --- | --- | --- |
| 0–10 | Satiated | Bonus k regeneraci |
| 11–30 | SlightlyHungry | Bez postihu |
| 31–50 | Hungry | Mírný pokles regenerace |
| 51–70 | VeryHungry | Snížení výdrže |
| 71–90 | Starving | Výrazné snížení výdrže |
| 91–100 | Critical | Ztráta energie, poškození zdraví |

#### Prahy — Žízeň → ThirstLevel

Stejná pásma jako Hlad.  
Popisky: Hydrated → SlightlyThirsty → Thirsty → VeryThirsty → Dehydrated → Critical.  
Důsledky: **doplnit** (odděleně od hladu).

#### Prahy — DigestionStatus

| Stav | Podmínka (návrh) |
| --- | --- |
| Empty | zásobník ≈ 0 |
| Digesting | 0 &lt; load &lt; kapacita |
| Full | u / nad `StomachCapacityKJ` |

#### Prahy — Energie → StavOrganismu

| Rozsah | Stav | Důsledek |
| --- | --- | --- |
| 80–100 | Optimální | Plná výkonnost |
| 50–79 | Unavená | Mírně snížená výdrž |
| 25–49 | Vyčerpaná | Omezení práce a pohybu |
| 1–24 | Kritická | Výrazně omezená aktivita |
| 0 | Kolaps | Neschopnost pokračovat v činnosti |

#### Prahy — VyzivaOrganismu

| Rozsah | Stav | Důsledek |
| --- | --- | --- |
| 80–100 | Dobrá | Plné MaxEnergie |
| 50–79 | Slabší | Nižší strop energie, pomalejší regenerace |
| 25–49 | Špatná | Výrazný strop + horší hojení |
| 0–24 | Kritická | Těžké omezení výkonu a zdraví |

#### Prahy — Spánek (kostra)

Stejná pásma jako Hlad.  
Popisky: Vyspání → … → Kritický spánkový deficit.  
Důsledky: **doplnit**. Stejný `WorldTime` jako ostatní fyziologie.

### Životy

Základní životy (HP) z úrovně.

| Pravidlo | Hodnota |
| --- | --- |
| Přírůstek za úroveň | **1–6** životů (hod / tabulka / odolnost — **doplnit**, co přesně určuje číslo v pásmu) |
| Celkem (návrh) | součet přírůstků za úrovně 1…Uroven *(± bonusy z Odolnosti / magie — doplnit)* |

Aktuální / maximální životy; vazba na Zranitelnost (odečet po útoku).  
Nestvůry mohou mít jiný strop / více úrovní — stejné pásmo 1–6 za „úroveň“ druhu, dokud neurčíme jinak.

### Mana

Zásoba magické energie.

- Tabulka many **časem** — vázaná na **Inteligenci** nebo **Obratnost** podle **hlavního povolání** (mag vs. …).  
- Doplnit: které povolání → který atribut; regenerace; vztah k magickým: ano/ne.

### Zranitelnost

Definuje, **jakými typy útoku** lze entitě (zejm. nestvůře) ubírat životy / škodit. Váže se na druhy poranění a zbraně/kouzla.  
Sběr: DD Bestiář; v Resources zatím `Nestvury.Odolnost` → Zbraně (nahradit / rozšířit tímto modelem).

#### Princip

- Entita má seznam kódů **Zranitelnost** (písmena A–P).
- Útok má typ (stejný kód). Chybí-li kód u entity → útok **neublíží** (nebo jen detekce u magie — viz C).
- Za písmenem může být **násobič** (typicky ½, 1, 2, …):  
  - &lt; 1 = částečná odolnost  
  - &gt; 1 = zvýšená náchylnost  
  - chybí číslo = násobič 1  
- Po úspěšném útoku: `odebraneZivoty = ceil(zakladniPoskozeni × násobič)`.
- Hráči **neříkat hned** na začátku boje, čím je nestvůra nezranitelná — poznají z reakcí.

Související parametry nestvůr / zvířat (DD + Resources):

| Parametr | Význam | Poznámka |
| --- | --- | --- |
| **Zranitelnost** | seznam `Kód` nebo `Kód×násobič` | tento blok |
| **Ochočení** / `NarocnostOchoceni` | obtížnost výcviku (jízda, let, …) | už v `Zivocichove` |
| **Manévrovací schopnost** | létající / vodní nestvůry | letecký souboj / boj ve vodě — **doplnit** |

#### Katalog typů útoku (kódy)

| Kód | Skupina | Co zahrnuje |
| --- | --- | --- |
| **A** | Zápas | pravidla zápasu / rvačky. **Nemají** nestvůry neschopné zápasu (např. zvířata). Kopnutí ≠ A → jde pod **B**. |
| **B** | Obyčejná zbraň | zbraň naplocho, útok beze zbraně (kop, pěst), pád z výšky, přirozené zbraně nestvůr (pařáty, drápy) |
| **C** | Kouzelná zbraň | magická zbraň. **C+** = kouzelná zbraň s očným démonem proti magickým tvorům. Bez zranitelnosti C neublíží ani démon proti typu (může jen detekovat). |
| **D** | Stříbrná zbraň | stříbro. **D+** = ušlechtilé kovy (zlato, stříbro, …) |
| **E** | Svěcená voda | |
| **F** | Vlčí mor | |
| **G** | Oheň / mráz / výbušniny | ohnivá hlína, rachejtle, hořící olej, mráz |
| **H** | Jed / kyselina / alchymie | jed, kyselina, lektvary, protijedy. **H+** = jen magické alchymistické lektvary |
| **I** | Kouzla I — hraničářská | léčebná / ochranná (údery varování/zloby/nenávisti, uzdravení, ošetření zranění, neutralizuj jed, odstraň únavu, …) |
| **J** | Kouzla II — útočná | barevné blesky, kulové/průrazné blesky, sršnec, temný úder, … |
| **K** | Kouzla III — oheň a mráz | oheň, ohnivý déšť, ledový/zmrzlý blesk, ohnivá koule, … |
| **L** | Kouzla IV — fyzická | metamorfóza, neviditelnost, hyperprostor, zabij, zmiz, zpomalení, … + **zvláštní dotykové útoky** nestvůr (upití úrovně, snížení atributu, ochromení, zkamenění, chronická únava / úbytek životů) |
| **M** | Kouzla V — psychická | hypnóza, spánek, sugesce, zmatek, zastrašení, … + **vzhled/mámivé útoky** (zpěv harpyje, řev, tanec víl, šok zombie, …) |
| **N** | Kouzla VI | např. bílá střela *(katalog kouzel doplnit)* |
| **O** | Podrobování | |
| **P** | Mentální útok | **P+** = nestvůra může mentální útok i **vyvolávat** |

#### Datový model (návrh)

```
ZranitelnostPolozka { Kod: A…P, Nasobic: float? }  // null ⇒ 1.0
Zranitelnost: seznam ZranitelnostPolozka

Utok { TypKodu, PoskozeniZaklad, … }
Efekt = ceil(PoskozeniZaklad * Nasobic)  pokud Kod ∈ Zranitelnost; jinak 0
```

Zbraně / kouzla / lektvary v datech nesou `TypKodu` (+ případně požadavek C+/D+/H+/P+).  
Humanoidi defaultně zranitelní širokou sadou (typicky A–B + relevantní magie) — **doplnit výchozí profil**.

#### Vazby

- → Životy (odečet HP)
- → Zbraně, Výrobky/lektvary, magie (zdroj TypKodu)
- → Nestvůry / Živočichové (profil druhu)
- → Conflict / Behavior (combat = Confrontation s Physical + magie)
- → Health / Pain (později typy poranění jemněji než jen HP)

### Social Behavior

Samostatný systém (`Social`): spolupracuje s Physiology a Psychology, není jejich součástí.
Výstupní jednání je `Behavior` (po DecisionMaking).
Příklad: hladový vlk vs. vazba ke smečce; rys nemusí hledat kontakt (nízká Sociability).

#### Oddělení vrstev (Social × Psychology)

| Věc | Systém | Význam |
| --- | --- | --- |
| **Needs** | Social | co *potřebuje* (drive) |
| **Relationships** | Social | *ke komu* jaký vztah (A→B) |
| **Hierarchy** | Social | *jaké postavení* ve skupině |
| **Groups** | Social | *kam patřím* |
| **Emotions** | Psychology | co právě *prožívá* |

#### Instance u entity (zatím)

- Cíl zájmu
- Domov: nora / stáj / salaš / dům
- Členství ve Groups (viz níže); typ života (samotář / smečka…) → GroupIdentity / profil druhu
- *(Agresivita → Personality.Aggression)*
- Directed vztahy: seznam RelationshipState (Source → Target)
- Hierarchy skóre per Group (ne jedno globální číslo)

#### Podsystémy Social

1. **Relationships** — individuální vazby  
2. **Hierarchy** — postavení a pravomoci  
3. **Groups** — rodiny, smečky, vesnice, …  
4. **Communication** — signály, řeč  
5. **Conflicts** — Conflict System (nejen fyzický boj)  
6. **Cooperation** — spolupráce  
7. **Reproduction (sociální vrstva)** — partnerské / rodičovské *chování*  
   *(biologické stavy v `Biology.Reproduction`; drive v Needs)*  

Sociální *potřeby* (Companionship…) → [Needs System](#needs-system) (kategorie Social), ne duplicitní podsystém.

#### Relationships — vztahy

Vztah dvou entit: evidovaný **obousměrně** (A→B i B→A), hodnoty **nemusí být symetrické** (A miluje B, B jen přátelství).

Vznikají, rostou, mění se, zanikají — ne pevně přidělené.

| Parametr | Význam | Dynamika (příklady) |
| --- | --- | --- |
| Affection | náklonnost | společné zážitky |
| Friendship | přátelství | čas spolu, podpora |
| Love | láska | dlouhodobá partnerská vazba |
| Trust | důvěra | dodržování slibů |
| Respect | respekt | uznání dovedností / činu |
| Fear | strach z druhého | hrozba, dominance |
| Loyalty | oddanost | věrnost vztahu / skupině |
| Attachment | citová vazba | bezpečí při přítomnosti |
| Rivalry | rivalita | soutěž |
| Hostility | nepřátelství | konflikt |

Datový model:

| Pole | Význam |
| --- | --- |
| SourceId / TargetId | kdo → ke komu |
| skóre výše | 0–100 (nebo −100…100 u Hostility/Rivalry dle potřeby) |
| Type | Stranger → Acquaintance → Friend → CloseFriend → RomanticPartner / Family / Rival / Enemy |

#### Social Hierarchy — sociální hierarchie

Postavení entity **vůči členům skupiny**. Ne jedna osa — více dimenzí najednou.

| Typ | EN | Příklad |
| --- | --- | --- |
| Autorita | Authority | starosta, vůdce |
| Dominance | Dominance | dominantní jedinec (smečka) |
| Prestiž | Prestige | uznávaný řemeslník |
| Moc | Power | vlivný člen komunity |
| Zkušenost | Experience | respektovaný veterán |
| Ekonomické postavení | Wealth | bohatý obchodník |
| Sociální role | Social Role | lovec, strážce, léčitel |

Stejný vesničan: vysoká Authority, nízké Wealth, vysoká Prestige, nízká fyzická Dominance.  
Zvířata: spíš Dominance, Experience, reprodukční postavení, přístup ke zdrojům.

Hierarchie je **vázaná na Group** (jiná role ve vesnici vs. v lovecké skupině).

#### Groups — skupiny

Členství oddělené od vztahu i hierarchie. Entita může být ve **více skupinách**; každá má vlastní Hierarchy / Leadership.

Příklady: rodina, přátelská skupina, pracovní skupina, lovecká smečka, vesnice, kmen, cech, armáda; u zvířat smečka / stádo / hejno / roj.

| Podsystém | Význam |
| --- | --- |
| Membership | kdo je člen |
| GroupIdentity | typ a cíle skupiny |
| GroupDynamics | vnitřní dynamika |
| Leadership | vedení (napojení na Hierarchy) |

Instance „Sociální chování“ (samotář / rodina / smečka…) = výchozí sklon druhu / GroupIdentity, ne náhrada Membership.

#### Spolupráce Relationships × Hierarchy × Groups

| Entita | Vztah k vůdci | Postavení (Hierarchy) |
| --- | --- | --- |
| Lovec A | Trust 90 | vysoký Respect |
| Lovec B | Trust 30 | nízký Respect |
| Řemeslník | Respect 95 | vysoká Prestige |
| Strážce | Loyalty 90 | vysoká Authority v obraně |

Relationships = jak jedinec vnímá ostatní. Hierarchy = pravomoci a možnosti ve skupině. Groups = sdílené cíle a příslušnost.

#### Affection & Emotional Bonds (Náklonnost a citové vazby)

Podoblast Relationships (+ emoce v Psychology). Detail kategorií a typů vazeb.

##### Kategorie náklonnosti

| Kategorie | EN | Význam | Vrstva |
| --- | --- | --- | --- |
| Náklonnost | Affection | Obecný pozitivní cit k jedinci | Relationship |
| Láska | Love | Hluboká citová vazba | Relationship (+ Emotion) |
| Přátelství | Friendship | Vzájemná pozitivní vazba | Relationship |
| Důvěra | Trust | Očekávání spolehlivosti | Relationship |
| Oddanost | Loyalty | Věrnost vztahu / skupině | Relationship |
| Empatie | Empathy | Vnímat stav druhého | Personality / schopnost |
| Soucit | Compassion | Motivace pomoci | Need / Emotion |
| Respekt | Respect | Uznání hodnoty druhého | Relationship |
| Žárlivost | Jealousy | Ohrožení důležitého vztahu | Emotion |
| Smutek ze ztráty | Grief | Ztráta blízkého | Emotion |
| Osamělost | Loneliness | Nedostatek žádoucích vazeb | Emotion (← Needs) |

##### Typy vztahu (kvalitativní)

| Typ | Význam |
| --- | --- |
| Friendship | důvěra, společnost, podpora |
| RomanticLove | blízkost, intimita, partnerství |
| FamilyBond | rodičovská / sourozenecká vazba |
| Attachment | připoutání; bezpečí při přítomnosti |

#### Conflict System

Samostatný systém v `Social.Conflicts`. Konflikt = situace mezi jedinci / ve skupině / mezi skupinami / mezi druhy / organismus↔prostředí / **vnitřní** konflikt motivací.  
Nemusí = fyzický boj — často soupeření, spor, psychologické napětí.

Conflict System **nerozhoduje vítěze sám** — vyhodnotí příčinu, účastníky, Personality, Relationships, Hierarchy, Needs, Fear/Motivation; jednání převezme Behavior / DecisionMaking.

##### Druhy (typ průběhu)

| Kategorie | EN | Příklad |
| --- | --- | --- |
| Fyzický | Physical | rvačka, útok, obrana |
| Verbální | Verbal | hádka, urážky |
| Psychologický | Psychological | zastrašování, manipulace |
| Sociální | Social | vyloučení, odmítnutí |
| Majetkový | Property | spor o vlastnictví |
| Územní | Territorial | boj o teritorium |
| Hierarchický | Hierarchical | spor o postavení |
| Ekonomický | Economic | zdroje, obchod |
| Partnerský | Relationship | žárlivost, rozchod |
| Rodinný | Family | generační spory |
| Skupinový | Group | mezi skupinami |
| Mezidruhový | Interspecies | predátor–kořist |

##### Příčiny (proč vznikl ≠ jak probíhá)

Resource Scarcity, Competition, Dominance, Jealousy, Fear, Distrust, Goal Conflict, Injustice, Territoriality, Revenge, Cultural Differences, …

##### Účastníci

| Typ | Příklad |
| --- | --- |
| Individual | dva lovci o kořist |
| Internal Group | dominance ve smečce |
| Intergroup | dvě vesnice o území |
| Interspecies | vlk × ovce |
| Internal | hlad vs. strach opustit úkryt |

##### Životní cyklus (fáze)

Initiation → Escalation → Confrontation → Resolution → De-escalation → Aftermath → Closed.  
Nemusí dojít k Confrontation (ústup po výhružném signálu).

##### Resolution (způsoby řešení)

Withdrawal, Negotiation, Compromise, Intimidation, Submission, Combat, Mediation, Reconciliation, Separation, Expulsion.

##### Character konfliktu

| | Význam |
| --- | --- |
| Destructive | ničí vztahy / zdraví / zdroje |
| Constructive | lepší rozhodnutí, nové pravidlo |
| Competitive | soutěž, růst schopností |
| Survival | konflikt o přežití |

##### Datový model (Conflict)

| Pole | Význam |
| --- | --- |
| Id | identifikátor |
| Type / Cause | typ průběhu / příčina |
| Phase | aktuální fáze |
| Participants | seznam Id |
| Intensity / Duration | síla a trvání |
| LocationId | volitelně místo |

Podsystémy: ConflictDetection, Causes, Types, Participants, Escalation, Resolution, Consequences, History.

##### Dopady (Aftermath) na jiné systémy

| Systém | Dopad |
| --- | --- |
| Relationships | ↓ Trust, Rivalry, Hostility |
| Emotions | vztek, strach, smutek |
| Mood | stres, frustrace |
| Personality | možné Acquired změny |
| Hierarchy | změna postavení |
| Groups | rozpad / vznik / vyhnání |
| Health | zranění, vyčerpání |
| Memory | vzpomínka na konflikt |
| Needs | ↑ Safety |
| Economy / Resources | ztráta majetku |

#### Společný základ sociálních potřeb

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

#### Katalog — člověk (rozšíření)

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

#### Katalog — zvířata (rozšíření)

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

#### Profil druhu (síla drive, 0–100)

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

### Personality System (Systém osobnosti)

Samostatný systém v `Psychology`: jak organismus reaguje, rozhoduje se, navazuje vztahy a chová se.
Společný pro lidi i zvířata; druh přidává specifické vlastnosti / váhy.  
**Atributy** (Síla, Inteligence…) ≠ **Personality** (Charakter) — atribut Inteligence je herní stat; Personality.Intelligence je sklon (vnímavost, učenlivost…).

Sběr: `Spolecne/ZivaBytost_PARAMETRY.md` (`Povaha`, `RysyPovahy`, `Vlastnosti`, `Statecnost`…).

#### Osm základních kategorií

| Kategorie | EN | Příklady |
| --- | --- | --- |
| Temperament | Temperament | klidný, výbušný, nervózní, vyrovnaný |
| Sociální charakter | Sociability | společenský, samotářský, přátelský, nedůvěřivý |
| Emoční stabilita | Emotional Stability | stabilní, úzkostný, citlivý, odolný |
| Odvaha | Courage | odvážný, opatrný, bojácný, riskující |
| Inteligence (sklon) | Intelligence | vnímavý, učenlivý, zvídavý, chápavý |
| Aktivita | Activity | aktivní, líný, energický, vytrvalý |
| Agresivita | Aggression | mírný, dominantní, agresivní, teritoriální |
| Adaptabilita | Adaptability | přizpůsobivý, tvrdohlavý, flexibilní, konzervativní |

#### Společný model skóre (0–100)

Herní parametry, ne vědecká psychometrie. Druh určuje výchozí + které skóre vůbec používá.

| Vlastnost | Rozsah | Význam |
| --- | --- | --- |
| Sociability | 0–100 | Společenskost |
| Aggression | 0–100 | Agresivita |
| Curiosity | 0–100 | Zvědavost |
| Courage | 0–100 | Odvaha |
| Fearfulness | 0–100 | Bázlivost |
| Patience | 0–100 | Trpělivost |
| Activity | 0–100 | Aktivita |
| Adaptability | 0–100 | Přizpůsobivost |
| Intelligence | 0–100 | Kognitivní sklony |
| Empathy | 0–100 | Empatie |
| Dominance | 0–100 | Dominance |
| Loyalty | 0–100 | Loajalita (rys; ≠ Trust ve vztahu) |

#### Rozšíření — člověk

| Kategorie | Rysy |
| --- | --- |
| Sociální | empatický, altruistický, sobecký, manipulativní |
| Morální | čestný, spravedlivý, loajální, bezohledný |
| Pracovní | pečlivý, líný, pracovitý, zodpovědný |
| Kognitivní | kreativní, analytický, zvídavý, impulzivní |
| Emoční | optimistický, pesimistický, trpělivý, náladový |
| Vůle | vytrvalý, disciplinovaný, nerozhodný, cílevědomý |
| Společenské | vůdčí, podřízený, soutěživý, spolupracující |

#### Rozšíření — zvířata

Důraz na instinkty, temperament, sociální reakce.

| Kategorie | Rysy |
| --- | --- |
| Temperament | klidné, nervózní, živé |
| Sociální chování | společenské, samotářské, přátelské |
| Agresivita | agresivní, mírné, dominantní |
| Odvaha | odvážné, opatrné, plaché |
| Zvědavost | zvědavé, nedůvěřivé, ostražité |
| Aktivita | aktivní, líné, vytrvalé |
| Teritoriální chování | teritoriální, tolerantní |
| Mateřské chování | pečující, ochranářské, nezávislé |
| Učení | rychle / pomalu se učící |
| Lovecké chování | vytrvalé, trpělivé, impulzivní |

#### Vrozené vs. získané

Osobnost není úplně statická.

**Innate (vrozené):** genetický temperament, přirozená plachost, instinkty, přirozená agresivita / aktivita.  
**Acquired (získané):** odvaha ze zkušenosti, nedůvěra po traumatu, vyšší společenskost, návyky, tolerance k jiným — vliv prostředí, výchovy, vztahů, Memory/Learning.

U každého skóre lze později držet `Innate` + `Acquired` → **dopočítané** `Effective = clamp(Innate + Acquired)` (přesný vzorec doplnit).

### Emotional System

Součást `Psychology` (ne Social). Propojuje potřeby, osobnost, vztahy, paměť a rozhodování — stejná situace, jiná reakce dvou entit.

#### Emotion ≠ Mood ≠ Mental Health ≠ Personality

| | Emotion | Mood | Mental Health | Personality |
| --- | --- | --- | --- | --- |
| Co | reakce na událost | střednědobý psychický stav | dlouhodobá psychická kondice | charakterové nastavení |
| Příklad | strach z vlka | napjatá nálada po hádce | chronický stres | přirozeně plachý |
| Tempo | Immediate | Short-term (hodiny) | Long-term (dny–týdny) | velmi dlouhodobé |

Detail nálady → [Mood System](#mood-system).  
Veselý člověk může být teď naštvaný; plachý jelen po zkušenosti odvážnější.

#### Osm kategorií (herní klasifikace)

| Kategorie | EN | Emoce |
| --- | --- | --- |
| Radost | Happiness | radost, štěstí, nadšení, euforie |
| Smutek | Sadness | smutek, žal, zklamání, osamělost |
| Strach | Fear | strach, úzkost, panika, nejistota |
| Vztek | Anger | vztek, hněv, podráždění, frustrace |
| Překvapení | Surprise | úžas, překvapení, úlek |
| Odpor | Disgust | znechucení, odpor, averze |
| Náklonnost | Affection | láska, něha, vděčnost, soucit |
| Klid | Calmness | uvolnění, spokojenost, bezpečí, důvěra |

Doplňkové typy (model): Curiosity, Frustration, Grief, Jealousy, …

#### Profil druhu (které emoce simulovat)

Společný Emotional System; druh určuje sadu. `—` = v základní abstrakci nepoužívat (ne „zvíře to nemá“).

| Emoce | Člověk | Vlk | Jelen | Pes |
| --- | --- | --- | --- | --- |
| Radost | ✓ | ✓ | ✓ | ✓ |
| Strach | ✓ | ✓ | ✓ | ✓ |
| Vztek | ✓ | ✓ | ✓ | ✓ |
| Smutek | ✓ | ✓ | ✓ | ✓ |
| Náklonnost | ✓ | ✓ | ✓ | ✓ |
| Zvědavost | ✓ | ✓ | ✓ | ✓ |
| Žárlivost | ✓ | ✓ | kontext | ✓ |
| Vděčnost | ✓ | — | — | — |
| Stud | ✓ | — | — | — |
| Vina | ✓ | — | — | — |

#### Parametry EmotionalState

| Parametr | Rozsah | Význam |
| --- | --- | --- |
| Type | enum | Joy, Fear, Anger, … |
| Intensity | 0–100 | síla |
| Duration | čas | jak dlouho přetrvá |
| Trigger | událost / text | co vyvolalo |
| SourceEntityId | Id? | volitelně kým / čím |

Update: Duration a Intensity klesají s časem (decay); při Intensity≤0 nebo Duration≤0 emoce zmizí.  
Stejný Type + Source se sčítá / prodlužuje (ne nutně nová položka).

Emoce **vznikají z událostí**, ne z oddělených timerů „jen tak“.

#### Příklady triggerů

| Událost | Možná emoce |
| --- | --- |
| Získání potravy | Radost, uspokojení |
| Dlouhodobý hlad | Frustrace |
| Útok predátora | Strach |
| Ztráta partnera | Smutek / Grief |
| Setkání s přítelem | Radost |
| Zrada | Vztek + dopad na Trust |
| Narození potomka | Radost, náklonnost |
| Neznámé prostředí | Nejistota, zvědavost |
| Úspěšný lov | Uspokojení |
| Ohrožení potomka | Strach, agresivita (→ Behavior) |

Jedna událost může spustit více emocí najednou.

#### Tok mezi systémy

```
Perception → Memory + Personality
         → Emotional System (Intensity / Duration)
         → Motivation + DecisionMaking
         → Behavior
         → nové události / Memory
```

Physiology (hlad, energie…) a Social (Needs, Relationships) vstupují do Motivation / DecisionMaking spolu s emocemi.

#### Později

Emocionální konflikty, přechody mezi emocemi, silnější vliv Personality na decay/amplifikaci.

### Mood System

Samostatná vrstva `Psychology.Mood`. **Není seznam nálad** — je to dynamické vyhodnocení životních podmínek (**Mood Factors**).  
Nálada = výsledek součtu mnoha faktorů (krátké/dlouhé, zesilující/protichůdné). Štítky (Happy, Tense…) jsou jen **dopočítané** z výsledku.

#### Tři úrovně (bez kruhových závislostí)

| Vrstva | Co | Příklad |
| --- | --- | --- |
| **Input Factors** | objektivní podmínky | hlad, práce, počasí |
| **Mood** | výsledný psychický stav | spokojenost, podrážděnost |
| **Behavior Modifiers** | dopad na chování | ochota pracovat, komunikovat |

Špatná nálada může snížit pracovní motivaci — ale ta motivace **nesmí** znovu vstoupit jako nezávislý negativní Input Factor, pokud už je důsledkem Mood.

Zásada: **objektivní podmínka ≠ subjektivní hodnocení.** Déšť jednomu vadí, druhému ne — oddělit Value prostředí od Weight/Sensitivity jedince (MoodProfile).

#### Architektura Mood (datově řízené faktory)

```
Psychology / Mood
├── MoodFactors
│   ├── Physiological / Occupational / Social / Status
│   ├── Environmental / Material / Personal / Biological
├── MoodProfiles          ← váhy a citlivosti jedince / druhu
├── MoodSensitivity
├── MoodCalculation       ← M_target
├── MoodDynamics          ← přibližování v čase
├── MoodState
└── MoodEffects           → Behavior Modifiers
```

Objekty: `MoodFactorDefinition`, `MoodFactorInstance`, `MoodProfile`, `MoodState`, `MoodCalculator`, `MoodDynamics`.  
Nové faktory = data, ne změna jádra.

#### Osm kategorií Mood Factors

| Kategorie | EN | Faktory |
| --- | --- | --- |
| Fyziologické | Physiological | hlad, žízeň, energie, únava, bolest, zdraví |
| Pracovní | Occupational | vytížení, úspěch, neúspěch, monotónnost |
| Sociální | Social | přátelství, rodina, samota, konflikty, přijetí |
| Společenské | Status | postavení, uznání, respekt, diskriminace |
| Environmentální | Environmental | počasí, teplota, světlo, hluk, prostředí |
| Materiální | Material | jídlo, bydlení, majetek, bezpečí |
| Osobní | Personal | úspěchy, cíle, svoboda, rozvoj |
| Biologické | Biological | hormony, věk, reprodukce, zdravotní stav |

U zvířat jiné váhy: status u společenských druhů; teritorium/bezpečí i u samotářů.

#### Vlastnosti každého faktoru

| Pole | Význam |
| --- | --- |
| Value / Fᵢ | aktuální vliv (−100…+100), z podmínek |
| Weight / Wᵢ | důležitost pro organismus (profil) |
| Sensitivity / Sᵢ | citlivost jedince na faktor |
| Duration | jak dlouho působí |
| Trend | zlepšuje se / zhoršuje se |

Příklad: stejná těžká práce — A (pracovitost 90, citlivost na únavu 30, potřeba uznání 80) spokojený; B (40 / 85 / 35) vyčerpaný a frustrovaný.

#### Výpočet cílové nálady

Každý faktor → vliv Fᵢ ∈ [−100, +100]. Vážený průměr:

`M_target = Σ(Fᵢ · Wᵢ · Sᵢ) / Σ(Wᵢ · Sᵢ)`

Výsledek −100…+100. Faktory nemusí být lineární (mírná únava ≈ 0, extrémní únava silně negativní).

Ilustrace (stejné váhy): jídlo +80, práce +65, únava −45, počasí +35, přátelé +75, nízký status −40 → orientačně **M_target ≈ +38**.

#### MoodState a štítky

MoodState drží aktuální hodnoty (blíží se k targetu), ne pevný výčet nálad jako primární model.  
Volitelné dimenze / agregáty: Happiness (−100…100), Stress, Confidence, Motivation*, SocialSatisfaction, MentalStability (0–100).  
`CurrentMood` / MoodType = **dopočítané** z prahů (Neutral, Happy, Excited, Calm, Tense, Stressed, Sad, Depressed, Apathetic…) — pro UI a Behavior Modifiers.

\*Motivation zde = složka MoodState; Motivation AI systém je jiná vrstva (nesměšovat Input Factor ↔ důsledek).

#### Dynamika v čase

1. **Immediate** — Emotion  
2. **Short-term** — Mood (hodiny)  
3. **Long-term** — Mental Health (dny–týdny)

`M_{t+Δt} = M_t + (M_target − M_t) · (1 − e^{−k·Δt})`  
`k` moduluje Personality / MentalStability.

#### MoodEffects → Behavior

| Štítek (dopočítaný) | Dopad (návrh) |
| --- | --- |
| Happy | více komunikace / spolupráce |
| Excited | vyšší aktivita, zvědavost |
| Calm | stabilnější rozhodování |
| Tense | vyšší ostražitost |
| Stressed | horší rozhodování pod tlakem |
| Sad / Depressed / Apathetic | méně sociálna / motivace / iniciativy |

Filtr: Personality + druh (stres u zvěře → útěk/obrana).

#### Mental Health (slot)

Chronický stres, dlouhodobá úzkost, vyčerpání, odolnost, dlouhodobá pohoda.  
**Personality → Emotions → Mood → Mental Health** (vzájemné vlivy).

Sběr: `Stres`, `Stesti` z `ZivaBytost_PARAMETRY.md` → Mood / Mental Health (ne duplicitně ve Fyziologii).

### Harvesting & Butchery (Získávání a zpracování kořisti)

Součást `Resources & Crafting`. Platí obecně (zvíře, rostlina, strom, nerost, nestvůra, i rozebíraná výbava) — **Decomposition je obecný systém pravidel**, ne jen řeznictví.

Sběr: `Spolecne/Casti_PARAMETRY.md`, `Spolecne/Kvalita_PARAMETRY.md`, `Postava/Dovednosti_PARAMETRY.md`, `Naradi/_PARAMETRY.md`, taxony živočichů/rostlin.

#### Základní princip

| Role | Co dělá |
| --- | --- |
| Entita / druh | **Loot Profile** = potenciál materiálu (strom částí) |
| Instance | upraví množství/kvalitu (věk, pohlaví, zdraví, výživa, poškození, způsob smrti, stáří kořisti…) |
| Hráč | dovednost + nářadí (+ stanice) = co získá, jak hluboko rozloží, jak kvalitně zpracuje |

**Ne:** pevný loot table předmětů.  
**Ne:** tři různé enginy pro řezníka / koželuha / alchymistu — jeden systém, různé odbornosti.

#### Tři schopnosti (dovednostní osa)

| Schopnost | Význam |
| --- | --- |
| **Extraction** | co z entity dokáže získat |
| **Decomposition** | na jak jemné části umí surovinu rozložit |
| **Processing** | jak kvalitně dál zpracuje (výtěžnost, odpad, kvalita, vzácné komponenty) |

Dovednost **nevyrobí** materiál, který v entitě nebyl — jen zlepší využití, identifikaci a zachování kvality.

#### Hierarchie — Resource Decomposition Tree (příklad: jelen)

```
Jelen (kompletní kořist)
├── Hlava → parohy, lebka, zuby…
├── Trup → hřbet, žebra, orgány…
├── Přední končetiny → kosti, šlachy, maso…
├── Zadní končetiny → stehno → svalovina, tuk, šlachy, odřezky…
├── Kůže → kožešina / useň…
├── Vnitřní orgány → játra, srdce…
└── Krev → alchymie…
```

Výstup jednoho kroku = vstup dalšího.  
Nezkušený: celé stehno. Řezník: jednotlivé druhy masa. Koželuh: kůže. Alchymista: vzácné biologické komponenty.

#### Loot Profile u druhu (ne pevný seznam itemů)

Každá položka stromu:

| Parametr | Význam |
| --- | --- |
| MaterialId | identifikace materiálu / části |
| Quantity | dostupné množství (základ druhu) |
| Quality | kvalita |
| Condition | aktuální stav (instance) |
| ExtractionDifficulty | obtížnost získání |
| RequiredSkill | požadovaná dovednost (+ úroveň) |
| DecompositionProfile | možné další rozložení |

Příklad skupin: Body (Head, Torso, Legs…) / Biological (Skin, Blood, Organs, Bones) / Special (Antlers, Teeth, RareComponents).

#### Zachování materiálu (ekonomika)

Ilustrace (herní, ne věda): stehno 12 kg → maso 7 + tuk 2 + kost 2 + ostatní 1.  
Součet podčástí ≤ výchozí množství. Rozebírání **nevytváří** hmotu navíc.

Dovednost ovlivní: využitelné %, odpad, zachování kvality, odhalení vzácných částí, rychlost — ne magické množení surovin.

#### Profese → dovednost (společný systém)

| Profese | Dovednost (sběr) | Co umožňuje |
| --- | --- | --- |
| Bez zkušeností | Basic Harvesting | základní části / `maso_neurcite` |
| Lovec | Hunting / Lov | lepší zachování kořisti, kvalitnější získání |
| Řezník | Butchery / Řeznictví | porce masa, identifikace |
| Koželuh | Tanning | kůže, useň |
| Kovář / materiál | Material Processing | kosti, rohy dle receptur |
| Alchymista | Alchemy / Alchymie | speciální biologické komponenty |

Požadavky činnosti: dovednost + nástroj (+ pracovní stanice). Kvalita: default z dovednost × nářadí; nástroj zastropuje (viz Kvalita).

#### Druh ≠ instance

Dva jeleni stejného druhu ≠ stejný výnos. Instance mění výsledek: věk/velikost, pohlaví, zdraví, výživa/kondice, poškození těla, způsob usmrcení, doba od získání, zkušenost hráče, nástroje.

#### Tři technické podsystémy

1. **Loot Definition** — co entita obsahuje (profil druhu + úpravy instance)  
2. **Harvesting** — co hráč dokáže získat (Extraction)  
3. **Processing** — další rozklad a zpracování (Decomposition + Processing)

#### Univerzální použití Decomposition

Stejná logika: rostliny (stonek → vlákna…), stromy (kmen → prkna…), nerosty (ruda → kovy…), nestvůry, výbava (zbroj → kov + kůže…).

