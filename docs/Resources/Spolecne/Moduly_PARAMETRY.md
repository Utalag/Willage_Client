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

Katalog simulace (fáze 1–3 a rozšíření) je rozhodnutí z dopoledne 3. 12. 2026 (větev `architektura-moduly`). Večer téhož dne se doplňuje o **moduly složení tvora** (anatomie, atributy, životaschopnost / úroveň, boj, přesvědčení, …). Organizační princip je v [Popisu tvora](Tvor_PARAMETRY.md): **univerzální jádro** + tento katalog + **specifikace** (zvěř, humanoid, nestvůra, postava, …).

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
| Rozhodování | `rozhodovani` | Z aktivních potřeb a situace vybere **záměr** podle priorit (u NPC zapsané pořadí; u zvěře podle druhu). | [NPC](../NPC/_PARAMETRY.md), [Zivocichove](../Zivocichove/_PARAMETRY.md#potřeby-a-chování-zjednodušeně-t1180--t1256), [Nestvury](../Nestvury/_PARAMETRY.md) | všechny simulované entity |
| Činnosti | `cinnosti` | **Vykoná** zvolený záměr (sběr, pití, práce, útěk jako akce) a vrátí výsledek. Oddělené od rozhodování. | [Dovednosti](../Postava/Dovednosti_PARAMETRY.md), [Nářadí](../Naradi/_PARAMETRY.md), [Kvalita](Kvalita_PARAMETRY.md), [Rostliny](../Rostliny/_PARAMETRY.md), [Obchod](../Obchod/_PARAMETRY.md) | všechny, které něco dělají |
| Pohyb | `pohyb` | Přesun, útěk, případně později migrace. Pathfinding je známé riziko (málo NPC to zmírňuje). | [Prostredi](../Prostredi/_PARAMETRY.md), [Budovy](../Budovy/_PARAMETRY.md) | všechny, které se hýbou |

### Fáze 2

| Modul | `Id` | Účel | Využívá z `docs/Resources` | Typické entity |
|---|---|---|---|---|
| Vnímání | `vnimani` | Co entita v okolí zjistí: sady výstupů (pach, zvuk, viditelnost) a vstupů (čich, sluch, zrak jako výseč); ověření překrytím, ukazatel podezření, whitelist, blacklist a seznam zájmu. Stejné jádro u všech živých bytostí, parametry podle druhu (t1248–t1252). | [Všímavost](Vsimavost_PARAMETRY.md), [Prostredi](../Prostredi/_PARAMETRY.md) (vítr), rostliny, živočichové, budovy | všechny živé bytosti |
| Výživa | `vyziva` | Výběr a konzumace potravy / vody podle stravy; ne abstraktní jídlo mimo herní zdroje. | [Výživa](Vyziva_PARAMETRY.md), [Chov](Chov_PARAMETRY.md), produkty rostlin, [Suroviny](../Suroviny/_PARAMETRY.md) (`voda`) | všechny s potřebou jídla a pití |
| Rozvrh | `rozvrh` | Denní (a případně sezónní) rytmus. Není to **plán rozvoje** dovedností (ten patří k `dovednosti` / NPC, P15). | [NPC](../NPC/_PARAMETRY.md) `Rozvrh`; u zvěře `Aktivita` (den/noc) | hlavně NPC; zvěř jen hrubě |
| Sociální vazby | `socialni_vazby` | Rodina, stádo, smečka, vztahy mezi jedinci; u zvěře i [nebezpečnost skupiny](../Zivocichove/_PARAMETRY.md#stádovost-a-nebezpečnost-skupiny) (t1254). | [NPC](../NPC/_PARAMETRY.md) (`Rodina`, `Domov`), [Zivocichove](../Zivocichove/_PARAMETRY.md) `StadniChovani`, [Budovy](../Budovy/_PARAMETRY.md) `.Obyvatele` | NPC, stádní / smečková zvěř, podle druhu |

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

## Moduly složení tvora (popis a schopnosti)

Rozhodnutí Jana z 3. 12. 2026 (večer, po bestiáři): tvor se skládá **ze stejné modulární architektury**. Níže katalog doplňujeme o moduly popisu a schopností. Není to druhý systém — entita má pořád jen zapojené moduly a jejich konfiguraci.

Zvěř už má profily v tabulce níž (býložravec, dravec, chované zvíře). **Nestvůra není třetí biologie:** skládá se z modulů **zvěře** (lovná zvěř, dravec, …) **nebo humanoida** (jako postava / NPC) a k tomu z modulů typických pro hrozbu nebo lov. Hratelná postava je humanoidní skladba, jen podrobněji, s povoláním.

### Doplněný katalog

| Modul | `Id` | Účel | Využívá z `docs/Resources` | Použitelnost (návrh) |
|---|---|---|---|---|
| Anatomie | `anatomie` | Plán těla, velikost, části organismu, počet končetin. | [Části](Casti_PARAMETRY.md), [Rasy](../Postava/Rasy_PARAMETRY.md) | typicky u všech; hloubka podle druhu |
| Atributy | `atributy` | Pět základních (stupeň + bonus) a vstup do odvozených hodnot. Inteligence v tomto modulu řídí chování i to, které jiné moduly dávají smysl. | [Atributy](../Postava/Atributy_PARAMETRY.md) | typicky humanoid a podrobnější tvor; u zvěře podle potřeby; charisma typicky jen u inteligentních |
| Životaschopnost / úroveň | `uroven_vitalita` | **Životaschopnost je obdoba úrovně tvora.** U postavy a NPC je to `UrovenPostavy`; u nestvůry a zvěře životaschopnost. **Zatím platí převod 1 : 1** (prozatímní pravidlo). Z tohoto modulu se odvozují **životy** (vzorec později). **Zkušenosti** z všemožných činností (práce, výroba, učení, průzkum, boj, …) zvyšují hlavní úroveň. | [Postava](../Postava/_PARAMETRY.md), [Atributy](../Postava/Atributy_PARAMETRY.md) (odolnost u životů), [Dovednosti](../Postava/Dovednosti_PARAMETRY.md), [Popis tvora](Tvor_PARAMETRY.md) | typicky u všech, kdo mají úroveň nebo životaschopnost |
| Boj | `boj` | Útok, obrana, zranitelnost; životy čte z `uroven_vitalita` (a odolnosti). | [Atributy](../Postava/Atributy_PARAMETRY.md), [Části](Casti_PARAMETRY.md), [Zbraně](../Zbrane/_PARAMETRY.md) | u toho, kdo může bojovat |
| Přesvědčení | `presvedceni` | Osa v **základu** je **dobrý, nebo zlý**. Hodnota je celé číslo **−100 … +100**. Pět pojmenovaných stupňů jsou **pásma** (zákonně zlý, zmateně zlý, neutrální, zmateně dobrý, zákonně dobrý). Hranice **prozatím schválené** (t1216): [Popis tvora](Tvor_PARAMETRY.md#přesvědčení). Není náhradou povahy. | [Živá bytost](ZivaBytost_PARAMETRY.md) (povaha, ne zdvojení) | typicky u inteligentních / humanoidů; u zvěře výchozí hodnota **0**, zda modul zapojit vždy, je otevřené |
| Ochočení | `ochoceni` | Zdomácnění a krocení. | [Chov](Chov_PARAMETRY.md), [Živočichové](../Zivocichove/_PARAMETRY.md) (`NarocnostOchoceni`) | jen pod prahem inteligence; inteligentní bytosti modul nemají |
| Kořist | `korist` | Co po tvoru zbude. | [Nestvůry](../Nestvury/_PARAMETRY.md) | typicky hrozba / lov; u postavy je inventář, ne kořist |
| Povolání | `povolani` | Willageovské povolání. | [Povolání](../Postava/Povolani_PARAMETRY.md) | jen postava a NPC |
| Dovednosti | `dovednosti` | Dovednosti a fondy po atributech. Při vzestupu se fond přepočítá **stejným pravidlem** u postavy i NPC: u hráče body rozděluje **hráč**, u NPC **plán rozvoje** podle **zaměření** (hráč volí jen zaměření, ne body). Plán rozvoje není denní `rozvrh`. | [Dovednosti](../Postava/Dovednosti_PARAMETRY.md), [Atributy](../Postava/Atributy_PARAMETRY.md), [NPC](../NPC/_PARAMETRY.md), `uroven_vitalita` | typicky postava a NPC, u hráče podrobněji |

Skupina pohybu, pohyblivost, vytrvalost a manévrování jsou **konfigurace** už existujícího modulu `pohyb`, ne nové položky katalogu. Bojovnost / morálka je konfigurace `povaha_rysy` a `rozhodovani`.

Vztah `uroven_vitalita` k otevřenému `zdravi` (výše) je otevřený: životy se z životaschopnosti / úrovně odvozují; zda bude ještě samostatný modul zdraví, zůstává otázkou katalogu simulace.

Co je **univerzální jádro** (povinné u každého tvora) a co která **specifikace** (zvěř, humanoid, NPC, postava, nestvůra) k jádru přidává, je v [Popisu tvora](Tvor_PARAMETRY.md) — ten katalog neopakuje, je to místo, kde se jádro a profily skládají.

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
| Vnímání | ano | ano | ano | ano | ano (hrubší) | ano |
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

[Postava](../Postava/_PARAMETRY.md) hráče dědí živou bytost a skládá se z humanoidních modulů (jádro simulace + atributy, životaschopnost / úroveň, typicky přesvědčení, povolání, dovednosti, anatomie, boj podle rozsahu). Které simulační moduly u ní poběží stejně jako u vesničana, doplnit později.

Sloupec **Nestvůra** v tabulce výše je výchozí profil hrozby. Konkrétní nestvůra ale **nejdřív** bere sadu **zvěře** (býložravec / dravec / jiné zvíře) **nebo humanoida** a teprve k tomu přidá typické moduly hrozby (`boj`, `korist`, teritorium a hlad k vesnici v konfiguraci rozhodování, případně `presvedceni` u inteligentního humanoida).

Doplněné moduly složení typicky: anatomie u všech profilů; `uroven_vitalita` u postavy / NPC / nestvůry (a podle potřeby u zvěře); `atributy` a `presvedceni` hlavně u humanoida; `ochoceni` u zvěře pod prahem inteligence; `povolani` a `dovednosti` u vesničana, speciálního NPC a postavy; `korist` a `boj` u hrozby a lovu.

## Vazby

- → [ZivaBytost](ZivaBytost_PARAMETRY.md): data stavů a povahy, které moduly čtou a mění.
- → [NPC](../NPC/_PARAMETRY.md), [SpecialniNPC](../NPC/SpecialniNPC_PARAMETRY.md): profil hlubší simulace, priority, rodina, odchod.
- → [Zivocichove](../Zivocichove/_PARAMETRY.md), [Chov](Chov_PARAMETRY.md), [Nestvury](../Nestvury/_PARAMETRY.md): zjednodušené profily, druhové výchozí hodnoty.
- → [Všímavost](Vsimavost_PARAMETRY.md): rozpis modulu `vnimani` (vstupy a výstupy, ověření, podezření).
- → [Prostredi](../Prostredi/_PARAMETRY.md), [Budovy](../Budovy/_PARAMETRY.md): pohyb, vnímání, domov; vítr jako korekce pachu.
- → [Dovednosti](../Postava/Dovednosti_PARAMETRY.md), [Nářadí](../Naradi/_PARAMETRY.md), [Kvalita](Kvalita_PARAMETRY.md), [Obchod](../Obchod/_PARAMETRY.md): činnosti a práce; pevná pravidla (dovednost × nářadí, strop nástroje) se nemění.
- → [Popis tvora](Tvor_PARAMETRY.md): skládání modulů do zvěře, humanoida, nestvůry a postavy; životaschopnost / úroveň, přesvědčení, boj.
- → [Části](Casti_PARAMETRY.md), [Atributy](../Postava/Atributy_PARAMETRY.md), [Rasy](../Postava/Rasy_PARAMETRY.md): anatomie a atributy jako zapojené moduly.

## Otevřené otázky

1. Přesná sada konfiguračních polí u každého modulu (a význam 0–100, prahy) — až později, bez čísel teď.
2. Běží u **hráčovy postavy** stejné jádro modulů jako u vesničana?
3. Zdraví, hygiena a zábava: modul, stav, činnost, nebo v první verzi nic?
4. Spouštěče **úrovně detailu** (vzdálenost, aktivní oblast, význam události) a co se musí počítat ve vzdálené simulaci.
5. Má být **časování** samostatný modul, nebo jen pravidlo infrastruktury mimo katalog entity?
6. Kdy přesně zapojit fázi 2 a 3 — po ověření jádra na několika existujících příkladech (vesničan, jelen, vlk, chované zvíře), bez zavádění nových druhů.
7. **Rozhodnuto prozatím (t1213):** životaschopnost a úroveň jsou **1 : 1**. Otevřené: vzorec **životů**.
8. **Rozhodnuto (t1213 / t1215 / t1216):** přesvědčení má rozsah −100 … +100 a pět pojmenovaných pásem s **prozatím schválenými** hranicemi; u zvěře výchozí **0**. Otevřené: zda zvěř modul zapojuje vždy.
9. Jak se otevřené `zdravi` slučuje s životy odvozenými z `uroven_vitalita`?
10. **Rozhodnuto (t1213 / t1216 / t1217):** zkušenosti z všemožných činností zvyšují hlavní úroveň; při vzestupu body u hráče rozděluje hráč, u NPC plán rozvoje podle **zaměření** (ne konkrétní body). Fondy u NPC jsou **stejné pravidlo**. Otevřené: váhy činností, seznam zaměření a pravidlo rozdělení v rámci zaměření.
11. **Rozhodnuto (t1248–t1252):** všímavost má stejné jádro u všech živých bytostí (vstupy a výstupy, ověření překrytím, pasivní / aktivní, ukazatel podezření, whitelist, blacklist a seznam zájmu) a patří už do prvního prototypu vesnice. Otevřené: čísla a návrhy k seznamům (plnění podezření, vrstvy, vazba na paměť, výpočet priority, příležitost cestou) — viz [Všímavost](Vsimavost_PARAMETRY.md#seznamy).
