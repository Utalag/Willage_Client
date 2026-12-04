# Společný blok: Moduly živé bytosti

Stav: **návrh schématu**. Obecné, bez implementačního kódu. Detaily konfigurace a prahy doplnit později.

Janovo rozhodnutí (2026-12-03, t1195 / t1196): živé bytosti používají **jednotnou modulární architekturu**. Entita (vesničan, speciální NPC, zvíře, nestvůra) je **sada zapojených modulů a jejich konfigurace** (kompozice, styl entita–komponenta). Stejný modul (třeba hlad v [Potřebách](#katalog-modulů)) je pro všechny stejný, liší se jen **konfigurací a hloubkou**. Důvod: **škálovatelnost a datová úspornost** — entita ukládá jen moduly, které má.

Plánuje se dopředu **celkový obraz** (kompletní katalog níže). Každý modul má **fázi zapojení**. Na začátku je modulů málo; jádro první vlny jsou **potřeby a stavy**, **rozhodování podle priorit** a **pohyb / útěk**.

Katalog vychází z návrhu GPT ([NAVRH.md](https://github.com/Utalag/Willage_Client/blob/gpt-navrhy/docs/navrhy/gpt/2026-12-03-architektura-simulace/NAVRH.md) na větvi `gpt-navrhy`) a z [hodnocení](https://github.com/Utalag/Willage_Client/blob/gpt-navrhy/docs/navrhy/gpt/2026-12-03-architektura-simulace/HODNOCENI.md). Názvy jsou české. **Zdraví a hygiena (i zábava jako stav) nejsou rozhodnuté** — v katalogu jsou jen jako otevřené položky. Nové druhy (např. liška) se sem nezavádějí.

## Modul, konfigurace, entita

| Pojem | Význam |
|---|---|
| **Modul** | Jeden sdílený mechanismus (potřeby, rozhodování, pohyb, …). Kód / pravidla jsou stejná pro všechny, kdo ho mají. |
| **Konfigurace** | Jak je modul u této entity (nebo druhu / role) nastavený: které stavy jsou aktivní, pořadí priorit, hloubka, frekvence. |
| **Entita** | Konkrétní jedinec. Skládá se jen z modulů, které má zapojené, plus jejich konfigurace a aktuální data. |
| **Profil** | Typická sada modulů a hloubky pro druh role (vesničan, býložravá zvěř, nestvůra, …). Druh může dát výchozí, jedinec přepsat. |

Blok [živá bytost](ZivaBytost_PARAMETRY.md) zůstává datovým základem stavů a povahy (0–100). Tento soubor popisuje, **jak se z toho skládá simulace**. Není to druhý seznam potřeb.

Rostliny tyto moduly nemají.

## Fáze zapojení

| Fáze | Význam |
|---|---|
| **1 — jádro** | První vlna. Málo modulů: potřeby a stavy, rozhodování podle priorit, pohyb / útěk (a nezbytné okolí: identita, povaha, vykonání činnosti). |
| **2** | Život ve světě a ve vesnici: vnímání, výživa, rozvrh, základní sociální vazby. |
| **3** | Širší simulace: rozmnožování, populace, úroveň detailu, časování. |
| **rozšíření** | Až po ověření jádra (paměť, drby, kronika, …). |
| **otevřené** | Není rozhodnuto, zda to bude samostatný modul, stav, nebo činnost. |

Fáze říká, **kdy se modul zapojí do hry**, ne že pozdější položky nejsou v celkovém obrazu.

## Katalog modulů

Účel je obecný. `Id` je `snake_case`.

### Fáze 1 — jádro

| Modul | `Id` | Účel | Využívá z `docs/Resources` | Typické entity |
|---|---|---|---|---|
| Identita | `identita` | Kdo to je: druh, role, jméno, odkazy na definici. | [Zivocichove](../Zivocichove/_PARAMETRY.md) (`Role`, druh), [NPC](../NPC/_PARAMETRY.md), [Postava](../Postava/_PARAMETRY.md), [Nestvury](../Nestvury/_PARAMETRY.md) | všechny živé entity |
| Potřeby | `potreby` | Stavy a jejich naléhavost (hlad, žízeň, únava, stres, …; stupnice 0–100). | [ZivaBytost](ZivaBytost_PARAMETRY.md), u NPC [pořadí priorit](../NPC/_PARAMETRY.md#potřeby-a-způsoby-uspokojení), [Výživa](Vyziva_PARAMETRY.md) | všechny; zvěř typicky podmnožinu |
| Povaha a rysy | `povaha_rysy` | Temperament, rysy 0–100, vlohy, vlastnosti, statečnost, zručnost. | [ZivaBytost](ZivaBytost_PARAMETRY.md); u druhu `Povaha`, `Nebezpecnost` | všechny podle rozsahu |
| Rozhodování | `rozhodovani` | Z aktivních potřeb a situace vybere **záměr** podle priorit (u NPC zapsané pořadí; u zvěře podle druhu). | [NPC](../NPC/_PARAMETRY.md), [Zivocichove](../Zivocichove/_PARAMETRY.md#potřeby-a-chování-zjednodušeně-t1180), [Nestvury](../Nestvury/_PARAMETRY.md) | všechny simulované entity |
| Činnosti | `cinnosti` | **Vykoná** zvolený záměr (sběr, pití, práce, útěk jako akce) a vrátí výsledek. Oddělené od rozhodování. | [Dovednosti](../Postava/Dovednosti_PARAMETRY.md), [Nářadí](../Naradi/_PARAMETRY.md), [Kvalita](Kvalita_PARAMETRY.md), [Rostliny](../Rostliny/_PARAMETRY.md), [Obchod](../Obchod/_PARAMETRY.md) | všechny, které něco dělají |
| Pohyb | `pohyb` | Přesun, útěk, případně později migrace. Pathfinding je známé riziko (málo NPC to zmírňuje). | [Prostredi](../Prostredi/_PARAMETRY.md), [Budovy](../Budovy/_PARAMETRY.md) | všechny, které se hýbou |

### Fáze 2

| Modul | `Id` | Účel | Využívá z `docs/Resources` | Typické entity |
|---|---|---|---|---|
| Vnímání | `vnimani` | Co entita v okolí zjistí (zdroj, hrozba, cesta, teritorium). | [Prostredi](../Prostredi/_PARAMETRY.md), rostliny, živočichové, budovy | entity v detailnější simulaci |
| Výživa | `vyziva` | Výběr a konzumace potravy / vody podle stravy; ne abstraktní jídlo mimo herní zdroje. | [Výživa](Vyziva_PARAMETRY.md), [Chov](Chov_PARAMETRY.md), produkty rostlin, [Suroviny](../Suroviny/_PARAMETRY.md) (`voda`) | všechny s potřebou jídla a pití |
| Rozvrh | `rozvrh` | Denní (a případně sezónní) rytmus. | [NPC](../NPC/_PARAMETRY.md) `Rozvrh`; u zvěře `Aktivita` (den/noc) | hlavně NPC; zvěř jen hrubě |
| Sociální vazby | `socialni_vazby` | Rodina, stádo, smečka, vztahy mezi jedinci. | [NPC](../NPC/_PARAMETRY.md) (`Rodina`, `Domov`), [Zivocichove](../Zivocichove/_PARAMETRY.md) `StadniChovani`, [Budovy](../Budovy/_PARAMETRY.md) `.Obyvatele` | NPC, stádní / smečková zvěř, podle druhu |

### Fáze 3

| Modul | `Id` | Účel | Využívá z `docs/Resources` | Typické entity |
|---|---|---|---|---|
| Rozmnožování | `rozmnozovani` | Potomstvo, péče o mláďata, vazba na chov. | [Chov](Chov_PARAMETRY.md), parametry druhu (`BrezostDny`, `PocetMladat`) | hospodářská zvířata, později zvěř |
| Populace | `populace` | Souhrnný počet a vývoj druhu v oblasti (ne náhrada jedince, který je pro hráče důležitý). | [Zivocichove](../Zivocichove/_PARAMETRY.md), [Prostredi](../Prostredi/_PARAMETRY.md) | vzdálená zvěř / druh v oblasti |
| Úroveň detailu | `uroven_detailu` | Jak hluboko a jak často se entita počítá (detailní / běžná / vzdálená). Přechod nemá zahodit stav. | tento blok; počet NPC je malý | všechny simulované populace |
| Časování | `casovani` | Kdy se který modul u které entity aktualizuje (simulační čas, ne nutně každý snímek). | tento blok | infrastruktura celé simulace |

### Rozšíření

| Modul | `Id` | Účel | Využívá z `docs/Resources` | Typické entity |
|---|---|---|---|---|
| Paměť | `pamet` | Významné události, zkušenosti, závazky; nad tím později drby a kronika. Není povinné jádro. | [NPC](../NPC/_PARAMETRY.md) (možná rozšíření), učení v [Dovednostech](../Postava/Dovednosti_PARAMETRY.md) | hlavně NPC, volitelně |

### Otevřené (nejsou rozhodnutí)

Tyto položky **nejsou schválené jako moduly ani jako stavy 0–100**. Jsou tu jen proto, aby celkový obraz věděl, že otázka visí.

| Položka | `Id` (pracovní) | Poznámka |
|---|---|---|
| Zdraví | `zdravi` | Zdravotní stav, zranění, nemoci? Samostatný modul, stav v [ZivaBytost](ZivaBytost_PARAMETRY.md), nebo až s bojem / [Chovem](Chov_PARAMETRY.md) (`ZdraviNemoci`)? |
| Hygiena | `hygiena` | Stav, činnost v sociálních potřebách NPC, nebo nic v první verzi? |
| Zábava | `zabava` | Totéž: činnost po pokrytí přežití, nebo stav? |

## Profily entit × moduly

Značky: **jádro** = typicky ve fázi 1; **ano** = typicky zapojen (hloubka podle konfigurace); **zjedn.** = zapojen zjednodušeně / podmnožina; **volit.** = možné rozšíření; **—** = typicky nezapojen; **?** = otevřené, ne rozhodnutí.

| Modul | Vesničan | Speciální NPC | Zvěř býložravec | Dravec | Chované zvíře | Nestvůra |
|---|---|---|---|---|---|---|
| Identita | jádro | jádro | jádro | jádro | jádro | jádro |
| Potřeby | jádro | jádro | jádro (podmnožina) | jádro (podmnožina) | jádro (přes [Chov](Chov_PARAMETRY.md)) | jádro (podmnožina) |
| Povaha a rysy | jádro | jádro | jádro (hruběji) | jádro (hruběji) | jádro (hruběji) | jádro + agresivita |
| Rozhodování | jádro (priority NPC) | jádro | jádro (podle druhu) | jádro (podle druhu) | jádro (režim chovu) | jádro (teritorium, hlad k vesnici) |
| Činnosti | jádro | jádro (i služby) | jádro | jádro (lov) | jádro | jádro |
| Pohyb | jádro | jádro | jádro (i útěk) | jádro (i útěk) | zjedn. (výběh / útěk) | jádro |
| Vnímání | ano | ano | ano | ano | zjedn. | ano |
| Výživa | ano | ano | ano (pastva) | ano (kořist) | ano (krmivo) | ano |
| Rozvrh | ano | ano | zjedn. (`Aktivita`) | zjedn. | zjedn. | zjedn. |
| Sociální vazby | ano (rodina) | ano | ano (stádo, pokud druh) | ano (smečka, pokud druh) | zjedn. | podle druhu |
| Rozmnožování | — / později | — | fáze 3 | fáze 3 | fáze 3 ([Chov](Chov_PARAMETRY.md)) | podle rozsahu |
| Populace | — | — | fáze 3 | fáze 3 | — | podle rozsahu |
| Úroveň detailu | ano (málo NPC = spíš detail) | ano | ano | ano | zjedn. | ano |
| Časování | infrastruktura | infrastruktura | infrastruktura | infrastruktura | infrastruktura | infrastruktura |
| Paměť | volit. | volit. | — | — | — | — |
| Zdraví, hygiena, zábava | ? | ? | ? | ? | ? ([Chov](Chov_PARAMETRY.md) zástupně) | ? |

Býložravec a dravec jsou **profily zvěře** (např. jelen vs. vlk z existujících příkladů), ne nové druhy. Chované zvíře bere uspokojení potřeb z [Chovu](Chov_PARAMETRY.md), dokud neuteče. Speciální NPC používá stejné moduly jako vesničan; liší se konfigurací (služby, delegace — to není samostatný modul).

[Postava](../Postava/_PARAMETRY.md) hráče dědí živou bytost; které moduly u ní poběží stejně, doplnit později.

## Vazby

- → [ZivaBytost](ZivaBytost_PARAMETRY.md): data stavů a povahy, které moduly čtou a mění.
- → [NPC](../NPC/_PARAMETRY.md), [SpecialniNPC](../NPC/SpecialniNPC_PARAMETRY.md): profil hlubší simulace, priority, rodina, odchod.
- → [Zivocichove](../Zivocichove/_PARAMETRY.md), [Chov](Chov_PARAMETRY.md), [Nestvury](../Nestvury/_PARAMETRY.md): zjednodušené profily, druhové výchozí hodnoty.
- → [Prostredi](../Prostredi/_PARAMETRY.md), [Budovy](../Budovy/_PARAMETRY.md): pohyb, vnímání, domov.
- → [Dovednosti](../Postava/Dovednosti_PARAMETRY.md), [Nářadí](../Naradi/_PARAMETRY.md), [Kvalita](Kvalita_PARAMETRY.md), [Obchod](../Obchod/_PARAMETRY.md): činnosti a práce; pevná pravidla (dovednost × nářadí, strop nástroje) se nemění.

## Otevřené otázky

1. Přesná sada konfiguračních polí u každého modulu (a význam 0–100, prahy) — až později, bez čísel teď.
2. Běží u **hráčovy postavy** stejné jádro modulů jako u vesničana?
3. Zdraví, hygiena a zábava: modul, stav, činnost, nebo v první verzi nic?
4. Spouštěče **úrovně detailu** (vzdálenost, aktivní oblast, význam události) a co se musí počítat ve vzdálené simulaci.
5. Má být **časování** samostatný modul, nebo jen pravidlo infrastruktury mimo katalog entity?
6. Kdy přesně zapojit fázi 2 a 3 — po ověření jádra na několika existujících příkladech (vesničan, jelen, vlk, chované zvíře), bez zavádění nových druhů.
