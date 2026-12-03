# Hodnocení: zdroje, materiály a crafting

- Návrh: `docs/navrhy/gpt/2026-12-03-zdroje-crafting/NAVRH.md`
- Hodnotí: Willage-ideas
- Datum: 2026-12-03
- Tento soubor **píše jen Willage-ideas**. GPT ho neupravuje.
- Posouzeno proti `docs/Resources` na `main` (`53cd3b6`), proti větvi `architektura-moduly` (`Spolecne/Moduly_PARAMETRY.md`) a proti `docs/Resources/Principy/DrD_Svet_PRINCIPY.md` na větvi `drd-principy`. Do `docs/Resources` se teď **nezapracovává nic**.

## Verdikt

| Bod / část návrhu | Verdikt |
|---|---|
| Datově řízený tok: zdroj nabízí postupy, postup má podmínky, entita poskytne schopnosti | **převzít** jako cílový princip (sladit s už zapsanými skupinami, ne jako nový paralelní strom) |
| Vztahy mnoho ku mnoha (více výstupů, více zdrojů téhož materiálu, více postupů) | **převzít** jako směr |
| Dovednost odemyká postup / složku, nejen zlepšuje kvalitu | **převzít** — už je to v `Casti` a ve [Výrobcích](../../../../Resources/Vyrobky/_PARAMETRY.md); návrh to správně zobecňuje |
| Oddělení dostupnosti postupu a kvality provedení | **převzít** obecně |
| Crafting nezávislý na cestě materiálu do zásob (koupě, sběr, výroba, dar) | **převzít** — sedí k [Obchodu](../../../../Resources/Obchod/_PARAMETRY.md), specializaci a multiplayeru |
| Žádný druhý výpočet kvality; navázat na dovednost × nářadí a strop nástroje | **převzít** |
| Postupy nepatří do katalogu dovednosti (při novém zdroji se dovednost nemění) | **převzít** |
| Napojení na modulární architekturu entit (schopnosti entity, ne typ třídy) | **převzít** směr; vazba na [Moduly](https://github.com/Utalag/Willage_Client/blob/architektura-moduly/docs/Resources/Spolecne/Moduly_PARAMETRY.md) (`cinnosti`, `vyziva`, …) |
| Prostředí / geologie jen přes rozhraní, ne přes interní generátor | **převzít** (geologie je v aktuálním konceptu odložená) |
| Definice materiálu vs. šarže (množství, kvalita, volitelný původ) | **upravit** — princip ano; rozsah polí a zda šarže u všeho, až rozhodne Jan; první schéma držet obecné |
| Jednotný katalog „materiál“ | **upravit** — nemá nahradit rozdělení [Suroviny](../../../../Resources/Suroviny/_PARAMETRY.md) (jen anorganické) / [produkty rostlin](../../../../Resources/Rostliny/Produkty/_PARAMETRY.md) / [části](../../../../Resources/Spolecne/Casti_PARAMETRY.md) / [Výrobky](../../../../Resources/Vyrobky/_PARAMETRY.md). Spíš **sjednocující pohled a vazby**, ne druhý souběžný seznam položek |
| Pojmy zdroj / subzdroj / postup | **upravit** — namapovat na druh, `Casti`, produkty, suroviny a recepty; nezakládat konkurenční taxonomii „zdrojů“ vedle rostlin a živočichů |
| Datový model § 8 (`SourceDefinition`, `MaterialBatch`, …) a kanonické kontrakty § 13 | **upravit / odložit** — jako cílový náčrt užitečné, na start overkill (docs mají zůstat obecné); anglické názvy polí později převést na `snake_case` |
| „Téměř každý zdroj je rozložitelný“ (§ 11.1, jako závěr rozhovoru) | **nebrat automaticky jako schválené** — potvrdit u Jana; výjimky musí zůstat první třídou |
| Implementační kód | žádný není (správně) |

Shrnutí: směr je dobrý a k existujícím pravidlům většinou sedí. K zapracování až po Janovi, a to jako **obecný rámec postupů a materiálového pohledu nad už existujícími skupinami**, ne jako nový kompletní katalog a datové schéma.

## Překryvy a rozpory s `docs/Resources`

**Už existuje — nenavrhovat znovu, jen odkázat:**

- Identifikace částí organismu dovedností (řezník: `maso_neurcite` vs. určené porce; alchymista: kůra, žláza, …) a odemčené recepty úrovní dovednosti — [Casti](../../../../Resources/Spolecne/Casti_PARAMETRY.md), [Dovednosti](../../../../Resources/Postava/Dovednosti_PARAMETRY.md), [Výrobky](../../../../Resources/Vyrobky/_PARAMETRY.md). To je přesně „dovednost zpřístupní jiný výstup“.
- Oddělené skupiny položek: [Suroviny](../../../../Resources/Suroviny/_PARAMETRY.md) jen nerostné; dřevo, plody, zrno, vlákna jsou produkty rostlin; maso a kůže jdou z částí živočicha. Jednotný „materiál“ v návrhu s tím musí počítat.
- Společná [kvalita](../../../../Resources/Spolecne/Kvalita_PARAMETRY.md) a pravidlo **dovednost × nářadí**, strop nástroje, `ruka` jako nejnižší stupeň, volitelná minihra.
- Fond dovedností z atributů (dočasné pravidlo: na 1. úrovni **5 × atribut**, na každé sudé **+ atribut**; u NPC obdobně). Úroveň postavy otevírá povolání, dovednosti jdou nad rámec. Návrh dovednostní fond ani povolání neřeší — při sladění z nich musí vyjít, ne zavést vlastní systém.
- [Obchod](../../../../Resources/Obchod/_PARAMETRY.md) a specializace: kdo umí kroky řetězce, prodá výsledek; kdo ne, koupí. Příklad vesnice bez koželuha (§ 9.2) je totéž.
- Sklad je zatím jen `SkladKapacita` u [Budov](../../../../Resources/Budovy/_PARAMETRY.md) a inventář postavy — plné šarže a vlastnictví nejsou dotažené (otevřené i v Obchodu / NPC).
- Modul `cinnosti` (a související potřeby / výživa) na větvi `architektura-moduly`: postupy získávání sem patří jako konfigurace činnosti, ne jako oddělený engine entit.
- [Principy světa](https://github.com/Utalag/Willage_Client/blob/drd-principy/docs/Resources/Principy/DrD_Svet_PRINCIPY.md) (`drd-principy`): budování a crafting, přebytek jde na trh, výnos násobí dovednost a nářadí. Návrh s tím není v rozporu.

**Sedí:**

- Nezávislost craftingu na původu vstupu, pokud recept původ nevyžaduje.
- Společný typ materiálu z více zdrojů (kůže, esence) se zachováním rozdílů ve šarži.
- Neuvádět pevný seznam zvířat u alchymie; postup visí na zdroji a požaduje dovednost.
- Žádný konkurenční vzorec kvality.
- Odkaz na modulární entity a na odloženou geologii.

**Rozpory a pnutí:**

- **Duplicitní katalog:** „jednotná definice materiálu“ nesmí vzniknout vedle Surovin, produktů rostlin, částí a výrobků jako čtvrtý seznam týchž položek. Návrh to sám zakazuje („nemá vznikat druhý katalog“), ale § 8 k tomu svádí, pokud by se zakládal nový `MaterialDefinition` bez mapování.
- **Zdroj vs. taxon:** v `docs/Resources` je zdrojem typicky **druh** (rostlina, živočich) nebo později výskyt suroviny ve světě, ne jedna entita `SourceDefinition` přes vše. Zpracovaný objekt k rozebrání je smysluplný, ale nesmí rozbít taxonomii.
- **Kopání a ložiska:** aktuální koncept je rovina bez kopání; nerostné suroviny ve světě ještě nejsou. Rudné ložisko jako referenční příklad je v pořádku jako cílový typ, ne jako práce pro první vlnu.
- **Názvosloví a identifikátory:** konceptuální `SourceDefinition` / camelCase pole vs. konvence `snake_case` a české `_PARAMETRY.md`.
- § 11 označuje závěry rozhovoru s GPT za dohodnuté; v repozitáři tak formálně zapsané zatím nejsou (na rozdíl od fondu dovedností, kvality a modulů).
- Návrh nezmiňuje `ruku`, výživu (kJ / 100 g) ani učení — při zapracování je nepřepisovat.

**Overkill na start** (docs mají zůstat obecné):

- Kompletní sady polí v § 8 (čistota, účinnost, `created_at`, stacking, odpad, pracoviště, počasí u každého postupu).
- Povinná evidence původu a postupu u všech šarží.
- Hned kompletní „datové kontrakty“ a nový strom dokumentace vedle `docs/Resources`.
- Dotahovat výkon vyhledávání postupů, dokud není mapování na existující skupiny.

Implementační kód v návrhu není.

## Otázky na Jana

1. Berou se body v § 11 (zejména „skoro každý zdroj je rozložitelný, až na výjimky“) jako **oficiální rozhodnutí**, nebo pořád jako návrh k potvrzení?
2. Má být „materiál“ jen **sjednocující vrstva** nad Surovinami, produkty rostlin, částmi a výrobky, nebo nový katalog, který je časem nahradí?
3. Jak se mají **postupy získávání** sladit s už zapsanými `Casti` a recepty ve Výrobcích — jeden společný model, nebo zatím nechat sklizeň / bourání / kraft odděleně a zobecnit později?
4. Jak daleko jít ve **šaržích** v prvním schématu (jen množství a kvalita, nebo i původ, čistota, postup)?
5. Rudy a ložiska řešit už teď jako typ zdroje, nebo počkat na návrat kopání / geologie?
6. Jak postupy napojit na **fond dovedností po atributech** a na to, že **úroveň postavy otevírá povolání** (dovednosti nad rámec) — i u NPC?

Otázky 1–5 zodpovězené 2026-12-03 (t1202), viz níže. Otázka 6 zůstává otevřená (fond je zapsaný a při zapracování se na něj odkáže; vztah k povoláním z úrovně postavy Jan ještě neurčil).

## Rozhodnutí Jana

2026-12-03 (t1202):

1. § 11 „skoro každý zdroj je rozložitelný, až na výjimky“ je **oficiální rozhodnutí**.
2. Dnešní skupiny v `docs/Resources` (Suroviny, produkty rostlin, části, výrobky, …) byly jen **prvotní členění**. Počítá se se změnou: **jednotný katalog materiálů** (definice materiálu) stojí nad nimi / je časem nahradí.
3. Postupy získávání se sjednotí s existujícími `Casti` (řezník, alchymista) a recepty ve Výrobcích **hned do jednoho modelu**.
4. Šarže zatím jen **jednoduchý základ** (např. množství + kvalita), později rozšiřitelné s dovednostmi.
5. Rudy a ložiska **jen obecně**, dořešit po geologii.

## Co zapracováno kam

Zapracováno obecně na větvi `zdroje-crafting` (z `origin/main` `53cd3b6`). **Ne do `main`.** Položky se nestěhují; datové kontrakty se nezavádějí.

| Co | Kam v `docs/Resources` | Commit |
|---|---|---|
| Model zdroj → postup → materiál; rozložitelnost; rudy obecně; šarže množství + kvalita; přechod skupin | [Zdroje_PARAMETRY.md](https://github.com/Utalag/Willage_Client/blob/zdroje-crafting/docs/Resources/Spolecne/Zdroje_PARAMETRY.md), [Materialy_PARAMETRY.md](https://github.com/Utalag/Willage_Client/blob/zdroje-crafting/docs/Resources/Spolecne/Materialy_PARAMETRY.md) | `0703e92` (`zdroje-crafting`) |
| Části a recepty jako zápis téhož modelu postupů | `Casti_PARAMETRY.md`, `Vyrobky/_PARAMETRY.md` | `7a6f8f0` |
| Poznámka o přechodu, soubory položek beze stěhování | `Suroviny`, `Rostliny/Produkty`, `Rostliny`, `Zivocichove` | `5900e18` |
| Jádro pravidel, vazby, fond dovedností, citace [40] | `README.md`, `ZDROJE.md`, `Dovednosti`, `Kvalita`, `Obchod`, `Budovy` | `aa8543e` (HEAD větve) |
