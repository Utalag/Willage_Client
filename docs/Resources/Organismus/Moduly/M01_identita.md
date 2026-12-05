# M01 Identita a skupiny — `identita`

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`).

## Účel

Kdo to je, ke kterému druhu patří, do jakých herních skupin.

## Definice (druh) — `identita.definice`

`SpeciesId`, `OrganismTags`, `Nebezpecnost`, `InteligenceDruhu`, `UrovenDruhu`, `Magicke`.

## Genetika (individuální korekce) — `identita.genetika`

Zatím prázdný slot (vzorec dědičnosti je odložen). Navržená korekce, čeká na potvrzení: — (identita se nekoriguje).

## Instance (herní data jedince) — `identita.instance`

`Name`, `Sex`, `AgeDays`. (`Generation` se přesouvá do M18 — odsouhlaseno t1300u.)

## Rozhraní

Princip (odsouhlaseno 2026-12-05, Jan, t1303u; viz [Organismus.md](../Organismus.md)): modul má v C# vlastní rozhraní pro definici, genetiku, instanci a výpočet výsledných hodnot. Ostatní systémy s modulem pracují jen přes něj a přes fasádu entity, nikdy přímo s jeho daty.

Co modul nabízí ostatním (jen popis, bez kódu; **návrh, čeká na potvrzení**): identita jedince (jméno, pohlaví, věk), druh a štítky (dotaz „má štítek X“), nebezpečnost, délka života a potravní hladina.

## Závislosti

Žádné (základ). **První:** ano.

## Odsouhlasená rozhodnutí

Z `Moduly_navrh.md`:

- **Odsouhlaseno 2026-12-05 (Jan, t1300u):** skupiny jsou **štítky** (druh jich má víc: zvěř, býložravec, šelma, humanoid, monstrum, magický…), slouží pravidlům a vyhledávání; schopnosti určují moduly, ne štítek (`humanoid` je jen štítek). Role v M1 nejsou: povolání → M15, role ve stádu / smečce → postavení v M9 + fáze života. Druh v M1: název, štítky, nebezpečnost, délka života, vzácnost výskytu, potravní hladina. Jedinec v M1: jméno, pohlaví (včetně „bez pohlaví“), věk; `Generation` se přesouvá do M18 `historie`.

Z `TODODodo.md` (odškrtnuté položky):

- [x] Biologickou taxonomii (čeleď, kmen…) **neukládat** — jen druh + `OrganismTags`

## Návrhy čekající na potvrzení

Zatím žádné samostatné návrhy (viz „Chybějící parametry“ — také návrh, čeká na potvrzení).

## Chybějící parametry

**Návrh, čeká na potvrzení.** Parametry, které skutečný organismus potřebuje a které nejsou ani v Organismu, ani ve `Spolecne` (inspirace: biologie, etologie, DrD, RimWorld, Dwarf Fortress, Crusader Kings; názvy pracovní).

- `MaxLifespanDays` / `LifespanBand` (délka života druhu) — nový; bez ní nejdou prahy `LifeStage` ani stárnutí.
- `GenerationTimeDays` (doba do dospělosti) — nový; potřebná pro populace a růst mláděte (Chov má jen `DnyDoDospelosti` u `prace`).
- `SpeciesRarity` / váha výskytu — nový; rozlišení běžný × vzácný druh při tvorbě světa.
- `Trophic Level` (potravní hladina, 1–4) — nový; řadí predátory a kořist bez ručních seznamů.

## Otevřené otázky

- startovní `OrganismTagCatalog` a mapování `Role`; zda `humanoid` je skupina, nebo jen modulový profil.
- [ ] Odsouhlasit startovní `OrganismTagCatalog` (`prace`, `dravec`, `humanoid`, `lovna_zver`, `hrozba`, …)
- [ ] Mapování Resources `Role` ↔ `OrganismTags` (1:1 nebo více značek)
- [ ] Odsouhlasit enumy (`Sex`, `LifeStage`, …)
- [ ] Váha výskytu (hlavní vs vzácný)

## Podrobný model (přesunuto z Organismu.md)

Původní řádky `Organismus.md` @ `faaac03`: 189–235, 239, 242–246, 248–253, 255, 257–258, 260–285, 287, 1377–1386, 1447–1455, 1549–1557, 1568, 1816–1830. Vlastnictví polí (`Owner`: Species / Genetics / Instance) je v tabulkách u každého pole.

### Identita a herní skupiny

Stav: **návrh polí k odsouhlasení**. Architektura: [Architektura](Spolecne.md#architektura). Číselníky: [Číselníky](Spolecne.md#číselníky).

**Biologickou taxonomii (říše, kmen, třída, čeleď, rod) v modelu neukládáme.**  
Stačí **druh** (`SpeciesId`) + **základní herní skupiny** (`OrganismTags`): práce, dravci, humanoidi, …

Složky `Zivocichove/...` v Resources můžou dál existovat jako dokumentace; datový model z nich bere jen id druhu a herní značky, ne strom taxonů.

### Co se ukládá

| Úroveň | Ukládat | Poznámka |
| --- | --- | --- |
| Biologická hierarchie | **ne** | čeleď, kmen, řád… mimo model |
| Druh | **ano** | `SpeciesId` — klíč definice |
| Herní skupiny | **ano** | seznam z `OrganismTagCatalog` |
| Poddruh / odrůda | **ne** | |

`SpeciesId`: `snake_case` (`vlk_obecny`, `kun_domaci`). Po zveřejnění se nemění. Zobrazovaný `Nazev` se smí upravit.

Jedinec ve světě odkazuje na `SpeciesId`. 100 vlků = jedna `OrganismDefinition`.

### Herní skupiny (`OrganismTags`)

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
Vztah k Resources `Role` (`npc`, `hospodarske`, `lovne`, `hrozba`): mapování níže; v modelu je kanonické **`OrganismTags`**.

### OrganismDefinition — identita druhu (výřez pro tento modul)

| Id | Name | DataType | Owner | Storage | Unit / Allowed | Description |
| --- | --- | --- | --- | --- | --- | --- |
| `SpeciesId` | Id druhu | String | Species | stored | snake_case | Stabilní klíč |
| `Nazev` | Název | String | Species | stored | | České jméno |
| `NazevLatinsky` | Latinský název | String? | Species | stored | | Volitelné, jen popis |
| `OrganismTags` | Herní skupiny | List | Species | stored | `OrganismTagCatalog` | práce, dravec, humanoid, … |
| `Magicke` | Magické | Boolean | Species | stored | default ne | Jedinec může výjimečně přepsat |
| `NejcastesiVyskyt` | Nejčastější výskyt | List | Species | stored | `EnvironmentPreferenceCatalog` | |
| `Nebezpecnost` | Nebezpečnost | Enum | Species | stored | `DangerLevel` | |
| `InteligenceDruhu` | Inteligence druhu | Enum | Species | stored | `SpeciesIntelligence` | Není atribut jedince |
| `UrovenDruhu` | Úroveň druhu | Integer | Species | stored | ≥ 1 | Životy 1–6 / úroveň → [Biologie](M02_telo_atributy.md#biologie) |

Rozměry / hmotnost / `SizeClass`: [Biologie](M02_telo_atributy.md#biologie).

### OrganismIdentity — jedinec (výřez pro tento modul)

| Id | Name | DataType | Owner | Storage | Unit / Allowed | Description |
| --- | --- | --- | --- | --- | --- | --- |
| `Name` | Jméno | String | Instance | stored | | Může být prázdné |
| `Sex` | Pohlaví | Enum | Instance | stored | `Sex` | |
| `AgeDays` | Věk | Float | Instance | stored | den | |
| `Magicke` | Magické | Boolean | Instance | stored | | Default = druh |
| `Uroven` | Úroveň | Integer | Instance | stored | ≥ 1 | |

### OrganismGenetics

Pohlaví a věk nejsou genetický typ. Dědičné atributy / rysy → [Biologie](M02_telo_atributy.md#biologie), [Psychologie](M10_psychika.md#psychologie--datový-model).

### Mapování na Resources

| Tento model | Resources |
| --- | --- |
| `SpeciesId` | `Id` druhu |
| `OrganismTags` | `Role` + zjednodušení (ne taxonomie složek) |
| `prace` | `hospodarske` |
| `dravec` / `hrozba` | `hrozba`, částečně `lovne` u predátorů |
| `lovna_zver` | `lovne` |
| `humanoid` | člověk / NPC (taxon v Resources zatím otevřený) |
| Biologická cesta složek | **neukládá se** |
| `ActivityPeriod` | `Aktivita` |
| `DietType` | `DruhStravy` |
| `SocialStructure` | `StadniChovani` |
| `NejcastesiVyskyt` | `OblastVyskytu` |

### Pravidla

- Čeleď / kmen / řád do dat **nepatří**.
- Druh může být v několika skupinách (`prace` + `lovna_zver` u prasete).
- `Pozice` ve světě = instance, ne druh.

#### Sex

| Hodnota | Význam |
| --- | --- |
| `Unknown` | nezjištěno |
| `Male` | samec |
| `Female` | samice |
| `Hermaphrodite` | hermafrodit |
| `Asexual` | bez pohlaví / nepohlavní jedinec |

#### DangerLevel

`VeryLow`, `Low`, `Medium`, `High` ↔ `velmi_nizka` … `vysoka`. Mezistupně sjednotit s Resources.

#### SpeciesIntelligence

`Low`, `Medium`, `High` ↔ `nizsi`, `stredni`, `vysoka`.
Není atribut jedince `inteligence`.

### Katalogy (ne enumy) (výřez pro tento modul)

Nové položky se přidávají v datech.

| Katalog | Příklady | Poznámka |
| --- | --- | --- |
| `SpeciesCatalog` | `vlk_obecny`, `jelen_evropsky` | = `OrganismDefinition`, ne enum druhů |
| `OrganismTagCatalog` | `prace`, `dravec`, `humanoid`, `lovna_zver`, `hrozba` | základní herní skupiny; **nahrazuje uloženou biologickou taxonomii** |
| `RoleCatalog` | `npc`, `hospodarske`, `lovne`, `hrozba` | Resources; mapuje se na `OrganismTagCatalog` |
| `EnvironmentPreferenceCatalog` | Forest, Grassland, Mountain, Wetland, Village | výskyt; biomy nejsou enum |

#### Identita / výskyt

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
