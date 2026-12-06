# M01 Identita a skupiny — `identita`

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`). Kód: identifikátory anglicky, popisy a XML dokumentace česky.

## Účel

Kdo to je, ke kterému druhu patří, do jakých herních skupin.

## Povinnost modulu

Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage): `identita` je **povinná pro každou entitu**. Sada modulů bez ní se nesestaví a definice druhu bez ní se nenačte (kontrola při načtení druhu, viz [Organismus.md](../Organismus.md#závislosti-modulů)).

## Definice (druh) — `identita.definice`

Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage): druh má v M01 **jen tuto šestici polí** (klíč druhu `SpeciesId` k tomu patří jako identifikátor záznamu):

| Pole | Význam | Pracovní id v kódu |
| --- | --- | --- |
| název | zobrazované jméno druhu | `Name` |
| štítky | herní skupiny, množina z `OrganismTagCatalog` (dotaz „má štítek X“) | `OrganismTags` |
| nebezpečnost | `DangerLevel` | `Danger` |
| délka života | typická délka života druhu ve dnech | `LifespanDays` |
| vzácnost | vzácnost výskytu druhu: `Common`, `Uncommon`, `Rare` | `Rarity` |
| potravní hladina | pořadí v potravním řetězci, 1 až 4 | `TrophicLevel` |

Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M02): vzácnost má hodnoty `Common`, `Uncommon`, `Rare`; potravní hladina je 1 až 4. Ostatní pracovní id v kódu, rozsahy a jednotky jsou **návrh, čeká na potvrzení** (doladí implementace M01 a review).

## Genetika (individuální korekce) — `identita.genetika`

Zatím prázdný slot (vzorec dědičnosti je odložen). Identita se nekoriguje.

## Instance (herní data jedince) — `identita.instance`

Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage): jedinec má v M01 **jméno, pohlaví (včetně bez pohlaví) a věk**.

| Pole | Význam | Pracovní id v kódu |
| --- | --- | --- |
| jméno | může být prázdné | `Name` |
| pohlaví | `Sex`, včetně `Asexual` (bez pohlaví) | `Sex` |
| věk | ve dnech | `AgeDays` |

`Generation` patří do M18 (odsouhlaseno t1300u).

`Sex` je enum s hodnotami `Unknown`, `Male`, `Female`, `Hermaphrodite`, `Asexual` (Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M02); dříve pracovní enum).

## Co z M01 odchází

Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage): z M01 odcházejí `IsMagical` / `Magicke` (druh i přepis u jedince), inteligence druhu, úroveň druhu i jedince a nejčastější výskyt. M01 je nemá ani v kódu.

**Návrh, čeká na potvrzení:** kam se přesunou: inteligence druhu do M02 `atributy`, úroveň do M12 `uroven_vitalita`, nejčastější výskyt do M07 `preference`; magičnost se vyřeší s M16 `magie` (odloženo), případně jako štítek `magicky`.

## Rozhraní

Princip (odsouhlaseno 2026-12-05, Jan, t1303u; viz [Organismus.md](../Organismus.md)): modul má v C# vlastní rozhraní pro definici, genetiku, instanci a výpočet výsledných hodnot. Ostatní systémy s modulem pracují jen přes něj a přes fasádu entity, nikdy přímo s jeho daty.

Co modul nabízí ostatním: identita jedince (jméno, pohlaví, věk), druh a štítky (dotaz `HasTag`), nebezpečnost, délka života, vzácnost a potravní hladina. Jména typů doplní implementace (větev `organismus-m01-identita`).

## Závislosti a časování

Žádné závislosti (základ, ostatní moduly na něm mohou záviset). **První:** ano.

Frekvence: herní hodina–den (stárnutí). Výpočet věku je mimo první krok.

## Odsouhlasená rozhodnutí

- **Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage):** šestice polí druhu, jméno / pohlaví / věk jedince; `identita` povinná pro každou entitu; `Sex` pracovní enum; kontrola povinných závislostí při načtení druhu; cyklus přes volitelnou závislost je chyba; pomalá úroveň kadence ~10 herních minut.
- **Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M02):** `Sex` má hodnoty `Unknown`, `Male`, `Female`, `Hermaphrodite`, `Asexual`; vzácnost `Common`, `Uncommon`, `Rare`; potravní hladina 1 až 4.
- **Odsouhlaseno 2026-12-05 (Jan, t1300u):** skupiny jsou **štítky** (druh jich má víc: zvěř, býložravec, šelma, humanoid, monstrum, magický…), slouží pravidlům a vyhledávání; schopnosti určují moduly, ne štítek (`humanoid` je jen štítek). Role v M1 nejsou: povolání → M15, role ve stádu / smečce → postavení v M9 + fáze života. `Generation` se přesouvá do M18 `historie`.
- [x] Biologickou taxonomii (čeleď, kmen…) **neukládat** — jen druh + `OrganismTags`

## Otevřené otázky

- [ ] Startovní `OrganismTagCatalog` (`prace`, `dravec`, `humanoid`, `lovna_zver`, `hrozba`, …)
- [ ] Mapování Resources `Role` ↔ `OrganismTags` (1:1 nebo více značek)
- [ ] Konečné hodnoty enumů `LifeStage`, `DangerLevel` (`Sex` odsouhlasen 2026-12-06)
- [ ] Doba do dospělosti (`GenerationTimeDays`) — kam patří (M13 / M12), návrh

## Podrobný model (přesunuto z Organismu.md)

Původní řádky `Organismus.md` @ `faaac03`: 189–235, 239, 242–246, 248–253, 255, 257–258, 260–285, 287, 1377–1386, 1447–1455, 1549–1557, 1568, 1816–1830. Vlastnictví polí (`Owner`: Species / Genetics / Instance) je v tabulkách u každého pole.

### Identita a herní skupiny

Stav: **historický podrobný návrh.** Platná pole M01 jsou v sekcích Definice a Instance nahoře (odsouhlaseno 2026-12-06). Řádky `Magicke`, `NejcastesiVyskyt`, `InteligenceDruhu`, `UrovenDruhu` a `Uroven` v tabulkách níže z M01 odcházejí (viz „Co z M01 odchází“). Architektura: [Architektura](../Spolecne.md#architektura). Číselníky: [Číselníky](../Spolecne.md#číselníky).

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
| `UrovenDruhu` | Úroveň druhu | Integer | Species | stored | ≥ 1 | Životy 1–6 / úroveň → [Biologie](../M02_telo_atributy/M02_telo_atributy.md#biologie) |

Rozměry / hmotnost / `SizeClass`: [Biologie](../M02_telo_atributy/M02_telo_atributy.md#biologie).

### OrganismIdentity — jedinec (výřez pro tento modul)

| Id | Name | DataType | Owner | Storage | Unit / Allowed | Description |
| --- | --- | --- | --- | --- | --- | --- |
| `Name` | Jméno | String | Instance | stored | | Může být prázdné |
| `Sex` | Pohlaví | Enum | Instance | stored | `Sex` | |
| `AgeDays` | Věk | Float | Instance | stored | den | |
| `Magicke` | Magické | Boolean | Instance | stored | | Default = druh |
| `Uroven` | Úroveň | Integer | Instance | stored | ≥ 1 | |

### OrganismGenetics

Pohlaví a věk nejsou genetický typ. Dědičné atributy / rysy → [Biologie](../M02_telo_atributy/M02_telo_atributy.md#biologie), [Psychologie](../M10_psychika/M10_psychika.md#psychologie--datový-model).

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
