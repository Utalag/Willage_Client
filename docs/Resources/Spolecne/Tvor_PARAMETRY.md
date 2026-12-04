# Společný blok: Popis tvora

Stav: **kostra**. Rozhodnutí Jana z 3. 12. 2026 (po fotkách z bestiáře a upřesnění o modulech). Není to katalog čísel, typů poškození ani konkrétních tvorů. Souhrn: [Principy postavy](../Principy/Postava_PRINCIPY.md) (P12–P15).

**Organizační princip:** nejdřív **univerzální jádro**, které má **každý** tvor; vedle něj je **katalog modulů**; konkrétní druh tvora (zvěř, humanoid, nestvůra, hratelná postava, …) je **specifikace** — k jádru přidá potřebné moduly (povinné, nebo volitelné).

Jediný katalog je v [Modulech živé bytosti](Moduly_PARAMETRY.md) — tenhle soubor ho **neopakuje**, jen jádro, přehled a specifikace skládá. Datový základ stavů a povahy zůstává v [Živá bytost](ZivaBytost_PARAMETRY.md); anatomie v [Částech](Casti_PARAMETRY.md). Čísla, tabulky a hesla z inspirace ([43](../ZDROJE.md), [42](../ZDROJE.md)) sem nepatří.

## 1. Univerzální jádro (má každý tvor)

Jádro je **povinné**. Liší se jen **konfigurace a hloubka** (u zvěře třeba užší sada potřeb), ne tím, že by modul chyběl.

| Modul | `Id` | Minimální obsah (návrh) |
|---|---|---|
| Identita | `identita` | Kdo to je: jméno, odkaz na definici rasy / druhu, role. |
| Anatomie | `anatomie` | Plán těla, velikost, [části](Casti_PARAMETRY.md) (i krátký seznam). |
| Životaschopnost / úroveň | `uroven_vitalita` | Obdoba úrovně (u postavy `UrovenPostavy`, u nestvůry / zvěře životaschopnost). **Zatím 1 : 1.** Odvozené životy a zkušenosti viz [níže](#životaschopnost-a-úroveň). |
| Potřeby | `potreby` | Stavy z [živé bytosti](ZivaBytost_PARAMETRY.md) (0–100). U zvěře typicky podmnožina. |
| Povaha a rysy | `povaha_rysy` | Temperament a rysy; hloubka podle druhu. |
| Rozhodování | `rozhodovani` | Z potřeb a situace vybere záměr. |
| Činnosti | `cinnosti` | Záměr vykoná. |
| Pohyb | `pohyb` | Přesun a útěk. Skupina pohybu (humanoid, zvěř, letec, vodní, …), pohyblivost, vytrvalost a manévrování jsou **konfigurace** tohoto modulu. |

To je stejné simulační jádro jako ve [fázi 1 katalogu](Moduly_PARAMETRY.md#fáze-1--jádro), doplněné o anatomii a životaschopnost / úroveň, aby je měl každý tvor. Zúžení nebo rozšíření této povinné sady je otevřené jen jako drobná korekce, ne jako jiný princip.

## 2. Katalog modulů

Úplný katalog (simulace ve fázích, pak moduly popisu a schopností, použitelnost, datové vazby) je v [Spolecne/Moduly_PARAMETRY.md](Moduly_PARAMETRY.md). Tady je jen **rejstřík** toho, co specifikace může k jádru přidat:

| Modul | `Id` | Jednou větou |
|---|---|---|
| Atributy | `atributy` | Pět základů (stupeň + bonus); inteligence řídí chování i použitelnost jiných modulů. |
| Boj | `boj` | Útok, obrana, zranitelnost; životy čte z `uroven_vitalita`. |
| Přesvědčení | `presvedceni` | Osa dobro / zlo, hodnota **−100 … +100**, pět pojmenovaných pásem. Viz [níže](#přesvědčení). |
| Ochočení | `ochoceni` | Zdomácnění; jen pod prahem inteligence; opírá se o [Chov](Chov_PARAMETRY.md). |
| Kořist | `korist` | Co po tvoru zbude (hrozba / lov). |
| Povolání | `povolani` | Willageovské povolání. |
| Dovednosti | `dovednosti` | Dovednosti a fondy po atributech. |
| Vnímání | `vnimani` | Vstupy a výstupy, ověření překrytím, podezření. Stejné jádro u všech bytostí, parametry podle druhu. Viz [Všímavost](Vsimavost_PARAMETRY.md). |
| Výživa | `vyziva` | Výběr a konzumace potravy / vody z herních zdrojů. |
| Rozvrh | `rozvrh` | Denní nebo sezónní rytmus. |
| Sociální vazby | `socialni_vazby` | Rodina, stádo, smečka. |
| Rozmnožování, populace, úroveň detailu, časování, paměť | viz katalog | Fáze 3 a rozšíření; zapojují se podle specifikace a fáze hry. |

Bojovnost / morálka není samostatný modul: je to konfigurace `povaha_rysy` a `rozhodovani`.

**Všímavost (t1248–t1252):** modul `vnimani` má stejné jádro u zvěře, NPC, lidí i hráče; liší se parametry podle druhu. Patří už do prvního prototypu vesnice; entity mají whitelist, blacklist a seznam zájmu. Rozpis je ve [Všímavosti](Vsimavost_PARAMETRY.md#seznamy), ne v tomto souboru. Do povinného univerzálního jádra (fáze 1) se tím nepřesouvá — fáze zapojení zůstává 2.

## 3. Specifikace (profily)

Specifikace = **jádro + přidané moduly**. U každého přidaného modulu je, zda je u tohoto druhu **povinný**, nebo **volitelný**. Nestvůra není třetí biologie: nejdřív se zvolí specifikace **zvěře, nebo humanoida**, a k ní se přidají moduly hrozby.

Značky: **povinný** = typicky vždy u tohoto druhu; **volitelný** = podle konkrétního druhu nebo jedince; **—** = typicky se nepřipojuje.

### Zvěř

Vychází z už navržených profilů v [Modulech](Moduly_PARAMETRY.md#profily-entit--moduly) a z [Živočichů](../Zivocichove/_PARAMETRY.md) (býložravec, dravec, chované zvíře). Druhý seznam potřeb se nezavádí.

| Modul | Býložravec | Dravec | Chované zvíře |
|---|---|---|---|
| `vyziva` | povinný | povinný | povinný (přes [Chov](Chov_PARAMETRY.md)) |
| `vnimani` | typicky povinný | typicky povinný | typicky povinný (hrubší parametry) |
| `socialni_vazby` | volitelný (stádo) | volitelný (smečka) | volitelný |
| `rozvrh` | volitelný (`Aktivita`) | volitelný | volitelný |
| `boj` | volitelný | typicky povinný | volitelný (spíš útěk) |
| `ochoceni` | volitelný (pod prahem inteligence) | volitelný (pod prahem inteligence) | typicky povinný |
| `korist` | volitelný (lov) | volitelný (lov) | — / podle porážky |
| `atributy`, `presvedceni`, `povolani`, `dovednosti` | — / jen kde dávají smysl (přesvědčení výchozí **0**, zapojení otevřené) | — / jen kde dávají smysl | typicky — |

### Humanoid (základ)

Společný základ pro vesničana, speciální NPC, hratelnou postavu a humanoidní nestvůru.

| Modul | Povinný / volitelný |
|---|---|
| `atributy` | povinný |
| `presvedceni` | typicky povinný (osa dobro / zlo, −100 … +100) |
| `vyziva`, `vnimani` | typicky povinný |
| `socialni_vazby` | typicky povinný u vesničana; u jiné role podle druhu |
| `rozvrh` | typicky povinný u vesničana; jinde volitelný |
| `boj` | volitelný (ne každý humanoid je bojovník) |
| `ochoceni` | typicky — (inteligentní bytosti se neochočují) |

### NPC

Specifikace **humanoida**, navíc:

| Modul | Povinný / volitelný |
|---|---|
| `povolani` | typicky povinný (willageovské povolání, úroveň otevírá učení) |
| `dovednosti` | typicky povinný (doplňkově, z fondů) |

Speciální NPC používá stejnou specifikaci; liší se konfigurací (služby, delegace).

### Hratelná postava

Specifikace **humanoida**, jen **podrobněji**, a má povolání:

| Modul | Povinný / volitelný |
|---|---|
| `povolani` | povinný |
| `dovednosti` | povinný (podrobněji než u běžného NPC) |
| `boj` | volitelný podle rozsahu hry |

### Nestvůra

1. Zvolit specifikaci **zvěře**, nebo **humanoida** (bestie může být obojí).
2. K ní přidat moduly hrozby / lovu:

| Modul | Povinný / volitelný |
|---|---|
| `boj` | typicky povinný |
| `korist` | typicky povinný u lovu / hrozby |
| `presvedceni` | typicky u humanoidní nestvůry; u zvěře výchozí **0**, zda modul zapojit vždy, je otevřené |

Teritorium a hlad k vesnici jsou **konfigurace** `rozhodovani` (a potřeb), ne nutně nové moduly. Role `hrozba` / `lovne` zůstává značkou u [Živočichů](../Zivocichove/_PARAMETRY.md) a skupiny [Nestvůry](../Nestvury/_PARAMETRY.md).

Použitelnost dál platí (prahy bez čísel, doplnit později): ochočení jen pod prahem inteligence; charisma typicky jen u inteligentních; manévrování jen u letce / vodního tvora (konfigurace `pohyb`).

Definice rasy / druhu ([Rasy](../Postava/Rasy_PARAMETRY.md), případně taxon v [Živočichové](../Zivocichove/_PARAMETRY.md)) určí specifikaci a výchozí rozsahy. Instance nese jádro, přidané moduly a aktuální data.

## Životaschopnost a úroveň

Modul `uroven_vitalita` patří do **jádra**. **Životaschopnost je obdoba úrovně** tvora.

- U hratelné postavy a NPC je kanonická hodnota **úroveň postavy** (`UrovenPostavy`).
- U nestvůry a typicky u zvěře je kanonická hodnota **životaschopnost**.
- **Zatím platí převod 1 : 1** (prozatímní pravidlo, 3. 12. 2026 / t1213): stejné číslo znamená stejnou úroveň.

Z tohoto modulu se odvozuje **zdraví / počet životů** (spolu s odolností, pokud je zapojený modul `atributy`, a s naší tabulkou — vzorec životů **doplnit později**).

**Zkušenosti** se získávají **za všemožné činnosti** (práce, výroba, učení, průzkum, boj a podobně, nejen boj) a slouží k získání **hlavní úrovně**. Při zvýšení úrovně se **přepočítá fond** bodů po atributech (**stejné pravidlo** u postavy i NPC) a body se rozdělují do dovedností: u hráčovy postavy je rozděluje **hráč**, u NPC **plán rozvoje** podle **zaměření**, které hráč zvolí (ne konkrétní body) — P15. Učení od učitele (strop −5) tím není zrušené. Váhy činností, seznam zaměření a pravidlo rozdělení v rámci zaměření jsou otevřené (bez čísel teď).

Vztah k otevřenému modulu `zdravi` v katalogu simulace je otevřený — životy se odvozují zde; samostatné zdraví jako stav nebo modul není rozhodnuté.

## Přesvědčení

Modul `presvedceni` stojí vedle povahy, ne místo ní. Osa v základu je **dobrý, nebo zlý**. Hodnota je celé číslo **−100 … +100** (záporné ke zlu, kladné k dobru, 0 uprostřed). Pět pojmenovaných stupňů jsou **pásma** na této ose.

Hranice jsou **prozatím schválené** (t1216; symetricky kolem nuly, neutrální pás širší o jeden stupeň):

| Pásmo | `Id` | Rozsah (prozatím, t1216) |
|---|---|---|
| zákonně zlý | `zakonne_zly` | −100 … −61 |
| zmateně zlý | `zmatene_zly` | −60 … −21 |
| neutrální | `neutralni` | −20 … +20 |
| zmateně dobrý | `zmatene_dobry` | +21 … +60 |
| zákonně dobrý | `zakonne_dobry` | +61 … +100 |

U zvěře je výchozí hodnota **0** (spadá do neutrálního pásma). Zda zvěř modul zapojuje vždy, nebo jen někdy, zůstává otevřené.

## Odvozené hodnoty (návrh)

Vzorce jsou naše, později, bez čísel.

| Hodnota | Modul | Odvození (návrh) |
|---|---|---|
| Životy / vitalita | `uroven_vitalita` (jádro; + odolnost z `atributy`, je-li zapojen) | z životaschopnosti / úrovně a případně odolnosti |
| Útok | `boj` (podle specifikace) | atributy (zblízka typicky síla, na dálku typicky obratnost — otevřené) + zbraň nebo přirozená zbraň z `anatomie` |
| Obrana | `boj` (podle specifikace) | atributy (typicky obratnost) + zbroj nebo přirozená ochrana z `anatomie` (zbroj a kůže typicky nesčítat, otevřené) |
| Pohyblivost, vytrvalost, manévrování | konfigurace `pohyb` (jádro) | pohyblivost může souviset s obratností; vytrvalost s odolností; manévrování jen letec / vodní |
| Zkušenosti | vazba na `uroven_vitalita` (jádro) | z všemožných činností (nejen boj) zvyšují hlavní úroveň; při vzestupu stejné fondy, u hráče body rozděluje hráč, u NPC plán podle zaměření (P15). Váhy činností a seznam zaměření otevřené. |

## Vazby

- → [Moduly](Moduly_PARAMETRY.md): jediný katalog; tento soubor definuje jádro a specifikace.
- → [Živá bytost](ZivaBytost_PARAMETRY.md), [Části](Casti_PARAMETRY.md), [Chov](Chov_PARAMETRY.md), [Živočichové](../Zivocichove/_PARAMETRY.md): už navržené bloky zvířat, bez zdvojování.
- → [Rasy](../Postava/Rasy_PARAMETRY.md): definice určuje specifikaci, sadu modulů a rozsahy.
- → [Atributy](../Postava/Atributy_PARAMETRY.md), [Povolání](../Postava/Povolani_PARAMETRY.md), [Dovednosti](../Postava/Dovednosti_PARAMETRY.md).
- → [Postava](../Postava/_PARAMETRY.md), [NPC](../NPC/_PARAMETRY.md), [Nestvůry](../Nestvury/_PARAMETRY.md): instance specifikací.
- → [Všímavost](Vsimavost_PARAMETRY.md): rozpis `vnimani` (vstupy a výstupy, ověření, podezření).
- → [Principy postavy](../Principy/Postava_PRINCIPY.md): P12–P15.

## Otevřené otázky

1. Má se povinné jádro ještě zúžit, nebo rozšířit (např. zda `rozhodovani`, `cinnosti` a `pohyb` musí mít úplně každý tvor)? Princip „jádro + specifikace“ platí.
2. **Rozhodnuto prozatím (t1213):** životaschopnost a úroveň jsou **1 : 1**. Otevřené: přesný vzorec **životů** (a útoku, obrany, pohybu).
3. Který atribut vstupuje do kterého útoku (síla zblízka, obratnost na dálku)?
4. Seznam **skupin pohybu** — má být kratší, nebo jemnější? Platí vytrvalost u všech?
5. Kde přesně je **práh inteligence** pro ochočení, bojovnost a charisma? (později, bez čísel)
6. **Rozhodnuto (t1213 / t1215 / t1216):** přesvědčení má rozsah −100 … +100 a pět pojmenovaných pásem s **prozatím schválenými** hranicemi (tabulka výše); u zvěře výchozí **0**. Otevřené: zda zvěř modul zapojuje vždy.
7. **Rozhodnuto (t1213 / t1216 / t1217):** zkušenosti z všemožných činností (nejen boj) zvyšují hlavní úroveň; při vzestupu stejné fondy u postavy i NPC, u hráče body rozděluje hráč, u NPC plán podle **zaměření** (ne konkrétní body). Otevřené: váhy činností, seznam zaměření a pravidlo rozdělení v rámci zaměření.
8. Jaké **typy zranitelnosti** Willage zavede (vlastní seznam)?
9. Počítá se u zbroje a přirozené ochrany jen jeden strop?
10. Jak se otevřené `zdravi` slučuje s životy z `uroven_vitalita`?
11. **Rozhodnuto (t1248–t1252):** všímavost platí pro všechny bytosti se stejným jádrem a patří už do prvního prototypu vesnice; entity mají whitelist, blacklist a seznam zájmu. Otevřené: čísla, síla podnětu podle hloubky překrytí a návrhy k seznamům — viz [Všímavost](Vsimavost_PARAMETRY.md#seznamy).
