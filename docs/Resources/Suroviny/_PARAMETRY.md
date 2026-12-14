# Skupina: Suroviny

Stav: **podrobný návrh první sady**, čeká na Jana.

Tato složka je **prvotní členění**: nerostné a anorganické položky časem spadnou do [jednotného katalogu materiálů](../Spolecne/Materialy_PARAMETRY.md). Soubory zde zatím zůstávají, nestěhujeme je (t1202). Získávání je [postup](../Spolecne/Zdroje_PARAMETRY.md) (dovednost, nářadí, případně prostředí). **Rudy a ložiska** jen obecně, **dořešit po geologii**.

Skupina **dědí** [kvalitu](../Spolecne/Kvalita_PARAMETRY.md): výchozí výsledek je z poměru dovedností a nářadí; volitelná minihra ho může zvednout nad default, nástroj zastropuje. Žádný druhý vzorec.

Tato skupina obsahuje **jen nerostné a anorganické** suroviny: kámen, hlínu, jíl, písek, rudy, vodu a později další položky z katalogu těžby. **Dřevo, plody, zrno a vlákna sem nepatří** — jsou to [produkty rostlin](../Rostliny/Produkty/_PARAMETRY.md) (také směřují do téhož katalogu materiálů, zatím ve vlastní složce).

Identifikátory, které už existují ve `geo/studie/tezba-studie/data/horniny_tezba_navrh.json`, se přebírají beze změny. Katalog hornin a výnosy buněk zůstávají ve studii těžby; tady jde o herní předmět (co hráč nese, skládá a dává do receptu).

V aktuálním konceptu hry (rovina, bez kopání) ještě není zdroj nerostů ve světě. Výskyt (výchoz, ložisko, vodní těleso) je typ [zdroje](../Spolecne/Zdroje_PARAMETRY.md); konkrétní výskyty a postupy těžby **dořešit po geologii**. Vodu ve světě koncept taky ještě nemá.

## Parametry definice

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Id` | string | — | `snake_case`, stabilní | Identifikátor definice. U položek z katalogu těžby stejný klíč (`pisek`, `jil`, `hlina`, `ruda_med`, …). |
| `Nazev` | string | — | český zobrazený název | Lze změnit, `Id` ne. |
| `TypSuroviny` | enum | — | `Nerost`, `Ruda`, `Kapalina` | Hrubé třídění první sady. |
| `KatalogSurovinaId` | int? | — | 200–221, nebo prázdné | Číselné id z `horniny_tezba_navrh.json` (`pisek` = 202, …). `voda` a návrhové `kamen` ho nemají. |
| `KatalogMaterialId` | int? | — | id z `materialy.csv` | Hornina, ze které surovina typicky vzniká po obnovení kopání. Volitelné. |
| `JednotkaMnozstvi` | enum | — | `kg`, `m3`, `l`, případně `kus` | Jak se množství počítá v inventáři a v receptu. Není rozhodnuté jednotně — u každé položky je návrh. |
| `HustotaKgM3` | float? | kg/m³ | z katalogu materiálů, pokud je | Převod mezi hmotností a objemem. |
| `Kusovy` | bool | — | v katalogu těžby u sypkých `false` | Zda jde o kusy (drahokamy), nebo sypkou / spojitou surovinu. |
| `Skladovatelne` | bool | — | výchozí ano | Zda jde uložit do inventáře a skladu. |
| `Palivo` | bool | — | výchozí ne | Zda se surovina pálí jako palivo (uhlí později; dřevo je produkt rostlin). |

Čísla výnosu, doby těžby a kvality sem zatím nedáváme jako závazná — ve studii těžby už některé jsou, ale do hry nejsou schválené.

## Vazby (co může mít každá surovina)

| Vazba | Směr | Cíl | Význam |
|---|---|---|---|
| `ZdrojTyp` | surovina → svět | `BunkaTerenu` / `PovrchovyObjekt` / `VodniTeleso` | Odkud se bere. V aktuálním konceptu nic z toho ve hře není, kromě budoucího napojení. |
| `ZdrojId` | surovina → svět | `Material.Key` nebo id objektu | Konkrétní hornina nebo objekt. |
| `MinTridaNastroje` | surovina → [Nářadí](../Naradi/_PARAMETRY.md) | `ruka`, `kamen`, `bronz`, `zelezo`, `ocel` | Minimální třída nástroje z T01. |
| `NastrojId` | surovina → [Nářadí](../Naradi/_PARAMETRY.md) | `ryc`, `krumpac`, … | Typ nářadí (návrh, v kódu není). |
| `PouzitiStavba` | surovina → [Budovy](../Budovy/_PARAMETRY.md) | recept stavby | Vstup do stavby. |
| `PouzitiVyroba` | surovina → [Budovy](../Budovy/_PARAMETRY.md) / [Nářadí](../Naradi/_PARAMETRY.md) | recept výroby | Zpracování (pec, dílna) nebo výroba nástroje. |
| `PouzitiPostava` | surovina → [Postava](../Postava/_PARAMETRY.md) / [NPC](../NPC/_PARAMETRY.md) | spotřeba | Typicky pití (`voda`). |

## Položky první sady

| Id | Název | Typ | Soubor |
|---|---|---|---|
| `kamen` | kámen | Nerost | [kamen.md](kamen.md) |
| `hlina` | hlína | Nerost | [hlina.md](hlina.md) |
| `jil` | jíl | Nerost | [jil.md](jil.md) |
| `pisek` | písek | Nerost | [pisek.md](pisek.md) |
| `ruda_med` | měděná ruda | Ruda | [ruda_med.md](ruda_med.md) |
| `ruda_zelezo` | železná ruda | Ruda | [ruda_zelezo.md](ruda_zelezo.md) |
| `voda` | voda | Kapalina | [voda.md](voda.md) |

`hlina` a `jil` jsou v katalogu dvě položky, proto mají dva soubory. `kamen` je návrhový souhrn za stavební kámen; katalog má zvlášť `blok_horniny` a `sterk`.

## Další položky v katalogu těžby (zatím bez vlastního souboru)

Ve `suroviny` katalogu T01 ještě jsou mimo jiné: `blok_horniny` (200, stavební kámen / kvádr), `sterk` (201), `vapno` (205), `sul` (206), `sadrovec` (207), `uhli` (208), `lignit` (209), `ruda_fe_ti` (212), `ruda_zlato` (213), `ruda_vzacne` (214), `drahokamy` (215), `diamanty` (216), `granaty` (217), `kremenny_pisek` (218), `snih` (219), `prach` (220), `jalovina` (221). Do první sady je nedáváme; `Id` je rezervované.


## Návrh analogické hierarchie (otevřená otázka)

Nerosty se **nedělí biologicky**. Jestli mají mít podobný strom složek jako rostliny a živočichové, je rozhodnutí pro Jana. Návrh, zatím **bez rozházení existujících souborů** položek:

| Úroveň (návrh) | Příklady | Poznámka |
|---|---|---|
| Třída látky | minerál, hornina, ruda, kapalina | Blízko dnešnímu `TypSuroviny` (`Nerost`, `Ruda`, `Kapalina`). |
| Skupina | silikáty, karbonáty, oxidy, zeminy, rudy Fe/Cu, … | Chemická nebo praktická skupina; u hornin spíš petrografická třída (vyvřelina, usazenina, …). |
| Minerál / hornina | křemen, kalcit, žula, jíl | Odpovídá `KatalogMaterialId` / `materialy.csv`. |
| Herní surovina | `pisek`, `jil`, `ruda_med`, `voda` | To, co hráč nese — někdy totožné s horninou, někdy výstup (ruda z horniny). |

`kamen` / `blok_horniny` ukazuje problém: jeden herní předmět může krýt víc hornin. Strom by tedy neměl nahradit seznam surovin, jen je zařadit.

Dokud to Jan neschválí, položky první sady zůstávají naplocho v této složce. Dědění parametrů (jako u rostlin) by dávalo smysl až u společných vlastností skupiny (sypkost, minimální třída nástroje).

## Otevřené otázky

1. Má první verze jeden `kamen`, nebo hned rozdělení na `blok_horniny` a `sterk` podle katalogu?
2. Odkud se nerosty berou, dokud je kopání odložené — povrchové kameny / výchozy jako objekty nad terénem, nebo suroviny až po návratu vrstev? (Rudy a ložiska jen obecně, dořešit po geologii — t1202.)
3. Jednotka množství: sjednotit na kg, na m³, nebo nechat vodu v litrech a sypké v kg / m³?
4. Mají se do první sady přidat `uhli` nebo `vapno`, nebo stačí kámen, hlína, jíl, písek, dvě rudy a voda?
5. Musí hráč rudu nejdřív určit dovedností Mineralogie (studie těžby), nebo v první verzi padne už jako `ruda_med` / `ruda_zelezo`?
6. Zavést u surovin strom třída → skupina → minerál/hornina, nebo nechat plochý seznam s `TypSuroviny`? Při přechodu do katalogu materiálů spíš jako značka u definice — **doplnit při slučování složek**.
