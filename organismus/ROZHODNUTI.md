# Rozhodnutí k Organismu

Jedno místo se všemi **Janovými rozhodnutími** k oblasti Organismus, aby šlo zpětně dohledat, co platilo a čím to případně bylo nahrazeno. Pracovní rozhodnutí Willage-managera, která Jan později potvrdil, zůstávají v záznamu i s touto historií (viz [R-2026-12-06-29](#r-2026-12-06-29)). Záznamy se stavem `návrh na později` nejsou okamžitým rozhodnutím k implementaci.

Tento soubor **nic nového nerozhoduje**. Jen přepisuje to, co už je zapsané v dokumentech Organismu, v CHECKLIST, v zadáních kódu a (u pozdějších bodů 2026-12-06) ve zprávě Willage-managera. Položky označené v docs jako „návrh“ tu nejsou, kromě výslovně označených záznamů (návrh na později; pracovní hodnoty čekající na doladnění). Kde zdroj údaj nemá, je „neuvedeno“.

- Časové údaje jsou v **Europe/Prague**, pokud zdroj neuvádí jinak.
- Identifikátory (`Hunger`, `Mobility`, M04-1) zůstávají anglicky, popis je česky.
- Každé rozhodnutí má stabilní id (`R-YYYY-MM-DD-NN`) pro odkazy mezi záznamy.
- **Stav** je `platí`, `nahrazeno` / `platí částečně` s odkazem na nahrazující rozhodnutí, nebo `návrh na později`.
- Změna rozhodnutí vyžaduje nové Janovo rozhodnutí a úpravu uvedených dokumentů; do `main` se nemerguje bez Janova souhlasu.

## Přehled

| Id | Datum a čas | Stručně | Stav |
| --- | --- | --- | --- |
| [R-2026-12-04-01](#r-2026-12-04-01) | 2026-12-04, čas neuveden | Schéma vnímání (t1248–t1257) | platí |
| [R-2026-12-05-01](#r-2026-12-05-01) | 2026-12-05, čas neuveden | Obecný organismus z modulů (t1282u, t1283u) | platí |
| [R-2026-12-05-02](#r-2026-12-05-02) | 2026-12-05, čas neuveden | Tři skupiny dat a konvence definice / genetika / instance (t1285u) | platí |
| [R-2026-12-05-03](#r-2026-12-05-03) | 2026-12-05, čas neuveden | Rozhraní modulů v C# (t1303u) | platí |
| [R-2026-12-05-04](#r-2026-12-05-04) | 2026-12-05, čas neuveden | Hierarchie oblast / modul / datový blok / rozhraní (t1316u) | platí |
| [R-2026-12-05-05](#r-2026-12-05-05) | 2026-12-05, čas neuveden | Povinné a volitelné závislosti modulů (t1317u) | platí (doplněno [R-2026-12-06-02](#r-2026-12-06-02)) |
| [R-2026-12-05-06](#r-2026-12-05-06) | 2026-12-05, čas neuveden | Úložiště zatím JSON a paměť (t1318u) | platí |
| [R-2026-12-05-07](#r-2026-12-05-07) | 2026-12-05, čas neuveden | Vlastnictví hodnot (t1319u) | platí |
| [R-2026-12-05-08](#r-2026-12-05-08) | 2026-12-05, čas neuveden | Časování modulů, tik 10 Hz (t1321u) | platí částečně ([R-2026-12-06-03](#r-2026-12-06-03)) |
| [R-2026-12-05-09](#r-2026-12-05-09) | 2026-12-05, čas neuveden | Atributy u všech organismů, stupeň 0 jen u inteligence (t1289u–t1291u) | platí |
| [R-2026-12-05-10](#r-2026-12-05-10) | 2026-12-05, čas neuveden | Sazby potřeb, trávení, mentální potřeby, preference = M07 (t1287u) | platí |
| [R-2026-12-05-11](#r-2026-12-05-11) | 2026-12-05, čas neuveden | Únava v bodech, pět stupňů, sprintový zásobník (t1288u, t1292u) | platí částečně ([R-2026-12-05-12](#r-2026-12-05-12)) |
| [R-2026-12-05-12](#r-2026-12-05-12) | 2026-12-05, čas neuveden | Tabulka únavy t1306u | platí (vytrvalost zvířat upřesňuje [R-2026-12-06-09](#r-2026-12-06-09)) |
| [R-2026-12-05-13](#r-2026-12-05-13) | 2026-12-05, čas neuveden | Inteligence a únava (t1307u) | platí |
| [R-2026-12-05-14](#r-2026-12-05-14) | 2026-12-05, čas neuveden | Teplo, hygiena a bolest (t1298u) | platí |
| [R-2026-12-05-15](#r-2026-12-05-15) | 2026-12-05, čas neuveden | Cílový bojový systém (t1293u) | platí |
| [R-2026-12-05-16](#r-2026-12-05-16) | 2026-12-05, čas neuveden | Skupiny jsou štítky, role nepatří do M01 (t1300u) | platí |
| [R-2026-12-05-17](#r-2026-12-05-17) | 2026-12-05, čas neuveden | Vzorec `Effective` a tři skóre vztahu (t1299u) | platí |
| [R-2026-12-05-18](#r-2026-12-05-18) | 2026-12-05, čas neuveden | Rozdělení M14 a nové M17–M20 (t1294u–t1297u) | platí |
| [R-2026-12-05-19](#r-2026-12-05-19) | 2026-12-05, čas neuveden | Hranice M14 vůči Resources (t1320u) | platí |
| [R-2026-12-05-20](#r-2026-12-05-20) | 2026-12-05, čas neuveden | Vztahy v M09 a ochočení v M19 (t1322u) | platí |
| [R-2026-12-05-21](#r-2026-12-05-21) | 2026-12-05, čas neuveden | Zvířata zkrácená k chibi, reálné hodnoty jako druhý sloupec | platí |
| [R-2026-12-05-22](#r-2026-12-05-22) | datum neuveden (t1273u) | Rychlosti v metrech za reálnou sekundu | platí |
| [R-2026-12-06-01](#r-2026-12-06-01) | 2026-12-06, čas neuveden | Dokumentace ve složkách M01–M20 | platí |
| [R-2026-12-06-02](#r-2026-12-06-02) | 2026-12-06, čas neuveden | Kontrola závislostí při načtení druhu, zákaz cyklu, povinná `identita` | platí |
| [R-2026-12-06-03](#r-2026-12-06-03) | 2026-12-06, čas neuveden | Pomalá kadence ~10 herních minut | platí |
| [R-2026-12-06-04](#r-2026-12-06-04) | 2026-12-06, čas neuveden | Pole M01 (šestice druhu, jméno / pohlaví / věk, co z M01 odchází) | platí (hodnoty `Sex`, vzácnost a potravní hladina v [R-2026-12-06-05](#r-2026-12-06-05)) |
| [R-2026-12-06-05](#r-2026-12-06-05) | 2026-12-06, čas neuveden | Dávka M02 (atributy, rozměry, `SizeClass`, nosnost, tabulka bonusů) | platí |
| [R-2026-12-06-06](#r-2026-12-06-06) | 2026-12-06, čas neuveden | Převod jednotek: sáh = 1 m, coul = 1 cm, míle = 1 km (t10u) | platí |
| [R-2026-12-06-07](#r-2026-12-06-07) | 2026-12-06, čas neuveden | Měřítko scény pro smysly a rychlosti (M04-2, M05-2, t13u) | platí částečně ([R-2026-12-06-27](#r-2026-12-06-27)) |
| [R-2026-12-06-08](#r-2026-12-06-08) | 2026-12-06, čas neuveden | Dávka M03, 15 bodů, varianta a (t16u) | platí |
| [R-2026-12-06-09](#r-2026-12-06-09) | 2026-12-06, čas neuveden | Sazby hladu a žízně, pásma, výdrž sprintu (t17u) | platí |
| [R-2026-12-06-10](#r-2026-12-06-10) | 2026-12-06 01:50 | Otevřené body zadání M03 (těžká práce, noc, stínová únava, celková voda) | platí |
| [R-2026-12-06-11](#r-2026-12-06-11) | 2026-12-06 03:33 | Denní voda laň 12 000, zajíc 1 000, vlk 2 400 ml | platí |
| [R-2026-12-06-12](#r-2026-12-06-12) | 2026-12-06, přesný čas neuveden | Merge M02, M03 a docs do main („schvaluji“) | platí |
| [R-2026-12-06-13](#r-2026-12-06-13) | 2026-12-06 04:23 | M04-1 B: schéma bez větru a světla, zástupný poloměr | platí |
| [R-2026-12-06-14](#r-2026-12-06-14) | 2026-12-06 04:23 | M04-3 A: skupinu a poplach počítá svět | platí |
| [R-2026-12-06-15](#r-2026-12-06-15) | 2026-12-06 04:23 | M05-1 A: poloha a směr v `pohyb`, bez trasy a kolizí, bez `Endurance` / `Mobility` | platí částečně ([R-2026-12-06-27](#r-2026-12-06-27)) |
| [R-2026-12-06-16](#r-2026-12-06-16) | 2026-12-06 04:23 | M05-3 A: v1 jen průchodnost a únava | platí |
| [R-2026-12-06-17](#r-2026-12-06-17) | 2026-12-06 04:23 | M05-4 A: dostižení z rychlosti a sprintového zásobníku | platí |
| [R-2026-12-06-18](#r-2026-12-06-18) | 2026-12-06 04:23 | Otáčení tvorů v 8 směrech (2D) | platí |
| [R-2026-12-06-19](#r-2026-12-06-19) | 2026-12-06 06:21 | Herní čísla M04/M05 podle Willage-source | platí částečně ([R-2026-12-06-24](#r-2026-12-06-24)) |
| [R-2026-12-06-20](#r-2026-12-06-20) | 2026-12-06, čas neuveden | DrD 1.6 jen jako inspirace, ne jako rozhodnutí o číslech | platí |
| [R-2026-12-06-21](#r-2026-12-06-21) | 2026-12-06 06:53 | Pracovní id, závislosti a kadence jako pracovní řešení | platí |
| [R-2026-12-06-22](#r-2026-12-06-22) | 2026-12-06 07:10 | M04 a M05 se implementují souběžně | platí |
| [R-2026-12-06-23](#r-2026-12-06-23) | 2026-12-06 15:00 a 15:06 | Samostatná Godot ladicí scéna; napojení organismu až po M06 | platí |
| [R-2026-12-06-24](#r-2026-12-06-24) | 2026-12-06 15:20 | Plazení je nejpomalejší; pracovně Crawl = Sneak × 0,5 | platí |
| [R-2026-12-06-25](#r-2026-12-06-25) | 2026-12-06 15:25 | Vzorec pohyblivosti = základ druhu + 2 × bonus Síly + bonus Obratnosti | platí (zavedení hned: [R-2026-12-06-27](#r-2026-12-06-27)) |
| [R-2026-12-06-26](#r-2026-12-06-26) | 2026-12-06 16:30 a 16:31 | Merge M04, M05 a docs do main (`c5b0395`) | platí |
| [R-2026-12-06-27](#r-2026-12-06-27) | 2026-12-06 17:33 | Pohyblivost hned jako násobič rychlostí jedince; obratnost zvyšuje rychlost i sprintový zásobník | platí částečně ([R-2026-12-06-28](#r-2026-12-06-28), bod 3) |
| [R-2026-12-06-28](#r-2026-12-06-28) | 2026-12-06 17:50 | Zrušení bodu 3 z R-27: obratnost nezvyšuje sprintový zásobník zvlášť | platí |
| [R-2026-12-06-29](#r-2026-12-06-29) | 2026-12-06 17:50; potvrzeno 20:49 | Pohyblivost mimo 1–32 se ořezává; tabulka bonusů beze změny | platí, potvrzeno Janem 2026-12-06 20:49 |
| [R-2026-12-06-30](#r-2026-12-06-30) | 2026-12-06 20:41 | Výpočet pohyblivosti platí; druhové základy se musí doladit (v kódu se teď nemění) | platí (výpočet); základ zajíce: [R-2026-12-07-01](#r-2026-12-07-01); ostatní základy čekají na doladnění |
| [R-2026-12-06-31](#r-2026-12-06-31) | 2026-12-06 20:49 | Další úpravy rychlosti půjdou přes dovednosti (např. efektivní sprint) | návrh na později |
| [R-2026-12-07-01](#r-2026-12-07-01) | 2026-12-07 13:09 | Základ pohyblivosti zajíce 25 → 13 (pracovní hodnota) | platí |

## 2026-12-04

### R-2026-12-04-01

- **Datum a čas:** 2026-12-04, přesný čas neuveden (Jan, t1248–t1257)
- **Co se rozhodlo:** Schéma vnímání: výstupy (pach, zvuk, viditelnost) a vstupy (čich, sluch, zrak jako výseč, za zády nevidí); korekce činností a větru; ověření překrytím, síla podnětu roste s hloubkou překrytí (t1256); pasivní a aktivní všímavost; podezření místo hodu v každém tiku, fáze klid / podezření / zjištěno; tři seznamy (whitelist, nezařazený, blacklist) ve dvou vrstvách; priorita seznamu zájmu = potřeba × hodnota × vzdálenost; všímavost patří do prvního prototypu vesnice; stádovost a skupinka 3–4 laní, sdílený poplach, nebezpečnost skupiny z lokálních bonusů; hráčova postava má stejné jádro vnímání.
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** M04 `vnimani`; později i M09 (trvalé vazby, stádovost)
- **Jak by se dalo vrátit:** nové rozhodnutí, které schéma změní, a oprava [M04_vnimani.md](M04_vnimani/M04_vnimani.md) a [Vsimavost_PARAMETRY.md](../docs/Resources/Spolecne/Vsimavost_PARAMETRY.md)
- **Stav:** platí (rozsah první verze a čísla upřesňují [R-2026-12-06-13](#r-2026-12-06-13) a [R-2026-12-06-19](#r-2026-12-06-19); vítr v první verzi se ignoruje)
- **Zapsáno v:** [M04_vnimani.md](M04_vnimani/M04_vnimani.md#odsouhlasená-rozhodnutí)

## 2026-12-05

### R-2026-12-05-01

- **Datum a čas:** 2026-12-05, přesný čas neuveden (Jan, t1282u, t1283u)
- **Co se rozhodlo:** Model je obecný organismus, skládaný z modulů. Seznam modulů a rozložení parametrů se v čase ladí a moduly mohou přibývat.
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** celý Organismus
- **Jak by se dalo vrátit:** neuvedeno (změna by vyžadovala nové rozhodnutí o tvaru modelu)
- **Stav:** platí
- **Zapsáno v:** [Organismus.md](Organismus.md)

### R-2026-12-05-02

- **Datum a čas:** 2026-12-05, přesný čas neuveden (Jan; konvence t1285u)
- **Co se rozhodlo:** Tři skupiny dat: definice druhu (`OrganismDefinition`, sdílená, neměnná, JSON profil), genetika (`OrganismGenetics`, individuální korekce, zatím prázdný slot) a instance jedince (`OrganismInstance`). Modul nese všechny tři skupiny jako `<Modul>.definice`, `<Modul>.genetika`, `<Modul>.instance`. Efektivní hodnota = definice upravená genetikou (případně získaná zkušenost). Potřeby jsou nejen fyzické, ale i mentální (M03). Výchozí seznam oblastí byl M1–M16; později přibyly další moduly (viz [R-2026-12-05-18](#r-2026-12-05-18)).
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** všechny moduly; [Organismus.md](Organismus.md), [Spolecne.md](Spolecne.md)
- **Jak by se dalo vrátit:** neuvedeno
- **Stav:** platí
- **Zapsáno v:** [Organismus.md](Organismus.md), [Spolecne.md](Spolecne.md)

### R-2026-12-05-03

- **Datum a čas:** 2026-12-05, přesný čas neuveden (Jan, t1303u)
- **Co se rozhodlo:** Každý modul má v C# vlastní rozhraní (definice, genetika, instance a výpočet výsledných hodnot). Ostatní systémy (simulace, boj, UI) pracují s organismem jen přes tato rozhraní a přes fasádu entity, nikdy přímo s daty modulu.
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** všechny moduly
- **Jak by se dalo vrátit:** neuvedeno
- **Stav:** platí
- **Zapsáno v:** [Organismus.md](Organismus.md#princip-implementace)

### R-2026-12-05-04

- **Datum a čas:** 2026-12-05, přesný čas neuveden (Jan, t1316u)
- **Co se rozhodlo:** Čtyři úrovně: oblast (M01–M20) je jen orientace v dokumentaci; modul je jeden záznam v `ModuleSet` s vlastním rozhraním a zapíná se samostatně; datový blok je část dat uvnitř modulu, zvenku nepřístupný; rozhraní je veřejný kontrakt. Příklad: oblast M03 má dvě rozhraní `IPotreby` a `IVyziva`; sliz může mít `potreby` bez `vyziva`.
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** všechny moduly
- **Jak by se dalo vrátit:** neuvedeno
- **Stav:** platí
- **Zapsáno v:** [Organismus.md](Organismus.md#hierarchie-oblast-modul-datový-blok-rozhraní)

### R-2026-12-05-05

- **Datum a čas:** 2026-12-05, přesný čas neuveden (Jan, t1317u)
- **Co se rozhodlo:** Každý modul deklaruje povinné a volitelné závislosti. Chybí-li povinný, entita se nesestaví a chyba nastane už při načtení druhu (ne za běhu). Chybí-li volitelný, modul pracuje s menším kontextem (příklad: `rozhodovani` bez `vnimani` nevidí hrozby; `boj` bez psychiky nemá strach / útěk z morálky). Pořadí výpočtu se odvodí ze závislostí.
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** všechny moduly
- **Jak by se dalo vrátit:** neuvedeno
- **Stav:** platí; doplněno [R-2026-12-06-02](#r-2026-12-06-02) (kontrola při načtení definice, zákaz cyklu i přes volitelnou závislost, povinná `identita`)
- **Zapsáno v:** [Organismus.md](Organismus.md#závislosti-modulů)

### R-2026-12-05-06

- **Datum a čas:** 2026-12-05, přesný čas neuveden (Jan, t1318u)
- **Co se rozhodlo:** Úložiště je zatím JSON a in-memory paměť, později databáze na serveru.
- **Varianty:** neuvedeno (návrh `IEntityStore` zůstává návrh, čeká na potvrzení, sem nepatří jako rozhodnutí)
- **Proč:** neuvedeno
- **Čeho se týká:** načítání a ukládání entit
- **Jak by se dalo vrátit:** neuvedeno
- **Stav:** platí
- **Zapsáno v:** [Organismus.md](Organismus.md#úložiště)

### R-2026-12-05-07

- **Datum a čas:** 2026-12-05, přesný čas neuveden (Jan, t1319u)
- **Co se rozhodlo:** Každou hodnotu vlastní právě jeden modul; jen ten ji ukládá a mění. Ostatní ji čtou přes rozhraní, nebo vyvolají definovanou operaci (např. `PridejUnavu(body)`). Hlad, žízeň, body únavy a potřebu `Bezpeci` vlastní `potreby` (M03). Emoce, náladu a rysy vlastní psychika (M10). Základní hodnoty atributů vlastní `atributy` (M02); postihy z únavy jen čte a dopočítá. Náklonnost, důvěru a strach vůči jedinci vlastní `socialni_vazby` (M09).
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** M02, M03, M09, M10 a ostatní moduly
- **Jak by se dalo vrátit:** neuvedeno
- **Stav:** platí
- **Zapsáno v:** [Organismus.md](Organismus.md#vlastnictví-hodnot), [M02_telo_atributy.md](M02_telo_atributy/M02_telo_atributy.md), [M03_potreby_vyziva.md](M03_potreby_vyziva/M03_potreby_vyziva.md)

### R-2026-12-05-08

- **Datum a čas:** 2026-12-05, přesný čas neuveden (Jan, t1321u)
- **Co se rozhodlo:** Pevný deterministický tik 10 Hz zůstává. Každý modul má vlastní frekvenci: událost; každý tik; ~1 s; pomalá úroveň; herní hodina–den.
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** běh všech modulů
- **Jak by se dalo vrátit:** neuvedeno
- **Stav:** platí částečně — pomalá úroveň se z ~herní minuty posunula na ~10 herních minut ([R-2026-12-06-03](#r-2026-12-06-03)); číslo 10 minut je dál pracovní
- **Zapsáno v:** [Organismus.md](Organismus.md#časování-modulů)

### R-2026-12-05-09

- **Datum a čas:** 2026-12-05, přesný čas neuveden (Jan, t1289u, upřesnění t1290u–t1291u)
- **Co se rozhodlo:** Všechny organismy mají základní atributy (síla, obratnost, odolnost, inteligence, …); `atributy` jsou povinné pro každou entitu. Minimum je 0 = téměř absence / pod rozlišovací hranicí; stupni 0 odpovídá bonus −10 (příklad: zvěř má inteligenci 1, sliz 0). Odolnost zvířat se neodvozuje z hmotnosti, je to přímo jejich atribut. Upřesnění: stupeň 0 je povolen jen u inteligence; ostatní atributy mají minimum 1. Námět jemnější stupnice pro zvířata (1A, 1B, …) zůstal nerozhodnutý a sem jako rozhodnutí nepatří.
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** M02 `atributy`
- **Jak by se dalo vrátit:** neuvedeno
- **Stav:** platí (škála 1 až 40 a sada šesti atributů: [R-2026-12-06-05](#r-2026-12-06-05); hodnoty 33–40 se zatím ve validaci odmítají: [R-2026-12-06-09](#r-2026-12-06-09))
- **Zapsáno v:** [M02_telo_atributy.md](M02_telo_atributy/M02_telo_atributy.md#odsouhlasená-rozhodnutí)

### R-2026-12-05-10

- **Datum a čas:** 2026-12-05, přesný čas neuveden (Jan, t1287u)
- **Co se rozhodlo:** Sazby potřeb = základ druhu × modifikátory (aktivita, později hmotnost). Zásobník trávení až s mrtvolou / kořistí (do té doby jídlo snižuje hlad okamžitě). Mentální potřeby stejnou mechanikou; zvěř zatím `Bezpeci` (a `SocialniKontakt` u stádových a vlka). Preference = samostatný modul M07 (data/váhy, rozhodování je jen čte).
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** M03, M07
- **Jak by se dalo vrátit:** neuvedeno
- **Stav:** platí částečně (bod „zásobník trávení až s mrtvolou“ naplněn a nahrazen [R-2026-12-14-01](#r-2026-12-14-01) v řezu 5 M06; zbytek platí)
- **Zapsáno v:** [M03_potreby_vyziva.md](M03_potreby_vyziva/M03_potreby_vyziva.md#odsouhlasená-rozhodnutí)

### R-2026-12-05-11

- **Datum a čas:** 2026-12-05, přesný čas neuveden (Jan, t1288u, t1292u)
- **Co se rozhodlo:** Únava má stupně; každý stupeň má tolik bodů, kolik je stupeň Odolnosti (M02); s každým nižším stupněm rostou postihy k základním atributům. t1292u: pět stupňů (odpočatý, unavený, velmi unavený, vyčerpaný, zhroucený = bezvládný / usne); body ubírá běžná činnost pomalu, těžká práce a běh rychleji, bdění v noci; vrací spánek rychle, odpočinek pomalu; výdrž při sprintu = samostatný krátký zásobník (doplní se po chvíli klidu, při vyčerpání ubere bod únavy); simulace čte jen stupeň a body. Přesné postihy měly přijít od Jana (pracovně 0 / −1 / −2 / −3 / bezvládnost).
- **Varianty:** před t1292u se v t1288u uvádělo 4–5 stupňů; t1292u stanovil pět
- **Proč:** neuvedeno
- **Čeho se týká:** M03, M02, M05 (omezení pohybu, sprint)
- **Jak by se dalo vrátit:** vrátit názvy stupňů, důsledek posledního stupně a pracovní postihy by znamenalo zrušit [R-2026-12-05-12](#r-2026-12-05-12); pět stupňů, co body ubírá a vrací, a sprintový zásobník by zůstaly, pokud je nové rozhodnutí nezmění
- **Stav:** platí částečně — názvy stupňů, důsledek posledního stupně a postihy nahrazuje [R-2026-12-05-12](#r-2026-12-05-12). Z t1292u zůstává platné: pět stupňů, co body ubírá a vrací, sprintový zásobník a že simulace čte jen stupeň a body.
- **Zapsáno v:** [M03_potreby_vyziva.md](M03_potreby_vyziva/M03_potreby_vyziva.md#odsouhlasená-rozhodnutí)

### R-2026-12-05-12

- **Datum a čas:** 2026-12-05, přesný čas neuveden (Jan, t1306u)
- **Co se rozhodlo:** Tabulka únavy (logika z DrD): vytrvalost = stupeň Odolnosti (M02); jeden stupeň únavy = tolik bodů, kolik je vytrvalost. Stupně: odpočatá (0–1, bez postihu); unavená (více než 1–2, síla a obratnost −1*, nesmí sprintovat); vyčerpaná (více než 2–3, síla a obratnost −2*, inteligence −2†, nesmí běžet ani sprintovat, poklus smí; nesesílá kouzla, nesoustředí vůli, nemedituje, nepoužívá mimosmyslové schopnosti); úplně vyčerpaná (více než 3–4, síla a obratnost −3*, inteligence −2†, charisma −2, jen se plazí); vysílená (více než 4, omdlévá, bez cizí pomoci umírá během 1k6 hodin). Postih se odečítá od bonusu atributu a může být horší než −5. Inteligence nikdy nesmí klesnout pod 2. Stupně nahrazují pracovní názvy z t1292u.
- **Varianty:** neuvedeno (nahrazuje pracovní názvy a postihy z t1292u)
- **Proč:** neuvedeno
- **Čeho se týká:** M03, M02, M05, později M16 a M15
- **Jak by se dalo vrátit:** vrátit se k pracovní tabulce z [R-2026-12-05-11](#r-2026-12-05-11) a opravit M03 a navázané docs
- **Stav:** platí; [R-2026-12-06-09](#r-2026-12-06-09) (t17u, bod 8) upřesňuje, že u zvířat může být vytrvalost vlastní číslo z DrD, ne vždy Odolnost, a že u úplného vyčerpání zůstává Inteligence −2, ne −4 z [D3] (už v [R-2026-12-06-08](#r-2026-12-06-08), bod 4)
- **Zapsáno v:** [M03_potreby_vyziva.md](M03_potreby_vyziva/M03_potreby_vyziva.md#odsouhlasená-rozhodnutí)

### R-2026-12-05-13

- **Datum a čas:** 2026-12-05, přesný čas neuveden (Jan, t1307u)
- **Co se rozhodlo:** Pravidlo „inteligence nikdy pod 2“ u tvorů, kteří mají inteligenci 2 a méně (zvěř 1, sliz 0): únava jim inteligenci nesnižuje vůbec.
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** M02, M03
- **Jak by se dalo vrátit:** neuvedeno
- **Stav:** platí
- **Zapsáno v:** [M03_potreby_vyziva.md](M03_potreby_vyziva/M03_potreby_vyziva.md#odsouhlasená-rozhodnutí), [M02_telo_atributy.md](M02_telo_atributy/M02_telo_atributy.md)

### R-2026-12-05-14

- **Datum a čas:** 2026-12-05, přesný čas neuveden (Jan, t1298u)
- **Co se rozhodlo:** Žádný samostatný modul pro teplo, hygienu ani bolest. Teplo a chlad = potřeba v M03 (stejný mechanismus jako hlad; druh má rozsah snesitelných teplot, srst / oděv ho posouvá). Hygiena = potřeba v M03 (lidé silná, zvířata slabá). Bolest je součást `zdravi` v M12. První entity nic z toho nepotřebují; jako první přijde teplo a chlad spolu s počasím a ročními obdobími. V první verzi tyto potřeby nejsou (rezervovaná pole).
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** M03, M12
- **Jak by se dalo vrátit:** neuvedeno
- **Stav:** platí (první verze bez tepla a hygieny potvrzena i v [R-2026-12-06-08](#r-2026-12-06-08), bod 1 a 15)
- **Zapsáno v:** [M03_potreby_vyziva.md](M03_potreby_vyziva/M03_potreby_vyziva.md#další-potřeby-podle-odsouhlasení-t1298u)

### R-2026-12-05-15

- **Datum a čas:** 2026-12-05, přesný čas neuveden (Jan, t1293u)
- **Co se rozhodlo:** Boj v kolech (~1–2 s herního času), která běží sama v reálném čase (iniciativa, útok, obrana, zranění podle logiky DrD). Zvěř bojuje stejnými pravidly (lov = boj, laň se může bránit / utéct, hranice útěku). Mimo dohled hráče zjednodušené statistické vyhodnocení. Tahový režim s pauzou později jako volba hráče se stejnými pravidly. První entity: lov zatím dostižení = smrt, kola boje v samostatném kroku simulace. M16 (magie) je odloženo, zůstává rezervované `Id`.
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** M11, M16 (odloženo)
- **Jak by se dalo vrátit:** neuvedeno
- **Stav:** platí
- **Zapsáno v:** [M11_boj.md](M11_boj/M11_boj.md#odsouhlasená-rozhodnutí), [Organismus.md](Organismus.md)

### R-2026-12-05-16

- **Datum a čas:** 2026-12-05, přesný čas neuveden (Jan, t1300u)
- **Co se rozhodlo:** Skupiny jsou štítky (druh jich má víc: zvěř, býložravec, šelma, humanoid, monstrum, magický…), slouží pravidlům a vyhledávání; schopnosti určují moduly, ne štítek (`humanoid` je jen štítek). Role v M01 nejsou: povolání → M15, role ve stádu / smečce → postavení v M09 + fáze života. `Generation` se přesouvá do M18 `historie`. V sekci odsouhlasených rozhodnutí M01 je bez data a zprávy také odškrtnuté: biologickou taxonomii (čeleď, kmen…) neukládat — jen druh + `OrganismTags`.
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** M01, M09, M15, M18
- **Jak by se dalo vrátit:** neuvedeno
- **Stav:** platí
- **Zapsáno v:** [M01_identita.md](M01_identita/M01_identita.md#odsouhlasená-rozhodnutí)

### R-2026-12-05-17

- **Datum a čas:** 2026-12-05, přesný čas neuveden (Jan, t1299u)
- **Co se rozhodlo:** Vzorec rysu `Effective = clamp(Innate + Acquired)` — vrozená + získaná část, omezeno na rozsah rysu. Na hranu vztahu v první verzi tři skóre: náklonnost, důvěra, strach; postavení ve skupině je samostatná osa.
- **Varianty:** neuvedeno (katalog měl 10 os; tenká paměť typicky 2–3)
- **Proč:** neuvedeno
- **Čeho se týká:** M10 (rysy), M09 (vztahy)
- **Jak by se dalo vrátit:** neuvedeno
- **Stav:** platí (typ vazby a konflikt doplňuje [R-2026-12-05-20](#r-2026-12-05-20))
- **Zapsáno v:** [TODODodo.md](TODODodo.md)

### R-2026-12-05-18

- **Datum a čas:** 2026-12-05, přesný čas neuveden (Jan, t1294u–t1297u)
- **Co se rozhodlo:** Původní M14 se dělí na tři moduly. M14 `korist` — co z tvora zbude po smrti (má každý organismus). M19 `ochoceni` — mají všechny organismy (i lidé), liší se jen hranicí ochočení; je to osobní vztah jedince (hranice, `TamingProgress`, připoutání, `TamenessDecay`). M20 `chov` — jen zdomácnělé druhy (produkty zaživa, rozmnožování v zajetí, péče); ochočený vlk není chovný. M17 (inventář) a M18 (historie) jsou nové moduly (t1294u, t1295u).
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** M14, M17, M18, M19, M20
- **Jak by se dalo vrátit:** sloučit znovu oblasti by vyžadovalo nové rozhodnutí a úpravu rozcestníku i složek
- **Stav:** platí; obsah M14 a M19 upřesňují [R-2026-12-05-19](#r-2026-12-05-19) a [R-2026-12-05-20](#r-2026-12-05-20)
- **Zapsáno v:** [M14_korist.md](M14_korist/M14_korist.md#odsouhlasená-rozhodnutí), [M19_ochoceni.md](M19_ochoceni/M19_ochoceni.md), [M20_chov.md](M20_chov/M20_chov.md), [Organismus.md](Organismus.md)

### R-2026-12-05-19

- **Datum a čas:** 2026-12-05, přesný čas neuveden (Jan, t1320u)
- **Co se rozhodlo:** M14 si nechá jen stav těla po smrti (čerstvost, poškození) a potenciál částí druhu. Katalog materiálů, postupy získávání (Extraction, Decomposition, Processing), výtěžnost a zachování hmoty patří do samostatné oblasti Resources. Dovednosti a nářadí jsou společné systémy (dovednosti postavy: M15). Výsledná šarže patří do skladu / inventáře. Crafting je samostatný systém. Strom i ruda jdou stejným postupem; potenciál dodá jejich definice.
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** M14, Resources, M15, inventář
- **Jak by se dalo vrátit:** neuvedeno
- **Stav:** platí
- **Zapsáno v:** [Organismus.md](Organismus.md#hranice-vůči-oblasti-resources), [M14_korist.md](M14_korist/M14_korist.md)

### R-2026-12-05-20

- **Datum a čas:** 2026-12-05, přesný čas neuveden (Jan, t1322u)
- **Co se rozhodlo:** Vztah v M09 = typ vazby (více najednou: rodič, potomek, sourozenec, partner, člen smečky/stáda, známý, pán) + hodnocení (tři skóre náklonnost, důvěra, strach; postavení ve skupině samostatná osa) + konflikt (žádný, rivalita, nepřátelství, otevřený konflikt), kombinovatelný s jakoukoli vazbou. M19 má jen `TamingProgress`, `TamingThreshold`, `TamenessDecay`. Při dosažení hranice vytvoří vazbu v M09. `Bond` je hrana v M09 typu „pán“ (vysoká náklonnost a důvěra), ne pole M19.
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** M09, M19
- **Jak by se dalo vrátit:** neuvedeno
- **Stav:** platí
- **Zapsáno v:** [Organismus.md](Organismus.md#vztahy-a-ochočení), [M09_socialni_vazby.md](M09_socialni_vazby/M09_socialni_vazby.md), [M19_ochoceni.md](M19_ochoceni/M19_ochoceni.md)

### R-2026-12-05-21

- **Datum a čas:** 2026-12-05, přesný čas neuveden (Jan, rozhodnutí předané Willage-managerem; záznam: Willage-source, sekce „Rozhodnutí 5. 12. 2026“, a Game Art Director, `spec.md`)
- **Co se rozhodlo:** Zvířata budou ve hře zkrácená a stylizovaná k chibi postavám; platí délky ze specifikace Game Art Directora. Reálné hodnoty se zdroji zůstanou v M02 `BodyMetrics` jako druhý sloupec vedle herního měřítka.
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** M02 `anatomie` / `BodyMetrics`, grafika
- **Jak by se dalo vrátit:** neuvedeno
- **Stav:** platí (stejný princip dvou sloupců později u smyslů a rychlostí: [R-2026-12-06-07](#r-2026-12-06-07))
- **Zapsáno v:** [M02_telo_atributy.md](M02_telo_atributy/M02_telo_atributy.md#co-je-odsouhlaseno)

### R-2026-12-05-22

- **Datum a čas:** neuvedeno (Jan, t1273u; `PROP_SIM_PROSTOR`). Kalendářní den v docs u tohoto citátu často chybí; zařazeno sem, protože na něj odkazují pozdější rozhodnutí M03 a M05.
- **Co se rozhodlo:** Rychlosti jsou v metrech za **reálnou** sekundu, ne za herní sekundu.
- **Varianty:** neuvedeno
- **Proč:** den je zrychlen 60× a zvíře by při rychlosti v herním čase přeběhlo scénu za pár sekund
- **Čeho se týká:** M05 `pohyb`
- **Jak by se dalo vrátit:** neuvedeno
- **Stav:** platí
- **Zapsáno v:** [M05_pohyb.md](M05_pohyb/M05_pohyb.md#odsouhlasená-rozhodnutí)

## 2026-12-06

### R-2026-12-06-01

- **Datum a čas:** 2026-12-06, přesný čas neuveden (Jan, rozhodnutí předané Willage-managerem ve skupině Willage)
- **Co se rozhodlo:** Dokumentace oblastí je ve složkách `M01_identita/` až `M20_chov/`; každá složka má popis oblasti a `CHECKLIST.md`. Společné části jsou v [Spolecne.md](Spolecne.md).
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** dokumentace Organismu
- **Jak by se dalo vrátit:** neuvedeno
- **Stav:** platí
- **Zapsáno v:** [Organismus.md](Organismus.md), [TODODodo.md](TODODodo.md)

### R-2026-12-06-02

- **Datum a čas:** 2026-12-06, přesný čas neuveden (Jan, rozhodnutí předané Willage-managerem ve skupině Willage)
- **Co se rozhodlo:** Povinné závislosti se kontrolují už při načtení definice druhu, ne až při sestavení entity (`Compose`). Druh s chybějící povinnou závislostí se nenačte. Cyklus v grafu závislostí je chyba, i když vede přes volitelnou závislost. Modul `identita` (M01) je povinný pro každou entitu; sada modulů bez něj se nesestaví a druh bez něj se nenačte.
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** všechny moduly, zejména M01
- **Jak by se dalo vrátit:** neuvedeno
- **Stav:** platí (doplňuje [R-2026-12-05-05](#r-2026-12-05-05))
- **Zapsáno v:** [Organismus.md](Organismus.md#závislosti-modulů), [M01_identita.md](M01_identita/M01_identita.md), [Spolecne.md](Spolecne.md)

### R-2026-12-06-03

- **Datum a čas:** 2026-12-06, přesný čas neuveden (Jan, rozhodnutí předané Willage-managerem ve skupině Willage)
- **Co se rozhodlo:** Pomalá úroveň kadence se posouvá z ~herní minuty na ~10 herních minut, aby se nepřekrývala s úrovní ~1 s. Při `TimeScale` 60 je herní minuta ≈ 1 s reálného času (10 tiků). 10 herních minut ≈ 100 tiků. Číslo je dál pracovní.
- **Varianty:** neuvedeno
- **Proč:** při původní ~herní minutě by pomalá úroveň běžela stejně často jako úroveň ~1 s
- **Čeho se týká:** časování všech modulů
- **Jak by se dalo vrátit:** vrátit pomalou úroveň na ~herní minutu v [Organismus.md](Organismus.md) a v modulech, které na `Slow` odkazují
- **Stav:** platí (upřesňuje [R-2026-12-05-08](#r-2026-12-05-08))
- **Zapsáno v:** [Organismus.md](Organismus.md#časování-modulů)

### R-2026-12-06-04

- **Datum a čas:** 2026-12-06, přesný čas neuveden (Jan, rozhodnutí předané Willage-managerem ve skupině Willage)
- **Co se rozhodlo:** Druh má v M01 jen šestici polí (k tomu `SpeciesId` jako klíč záznamu): název, štítky, nebezpečnost, délka života, vzácnost, potravní hladina. Jedinec má v M01 jméno, pohlaví (včetně bez pohlaví) a věk. Z M01 odcházejí `IsMagical` / `Magicke`, inteligence druhu, úroveň druhu i jedince a nejčastější výskyt. `Sex` byl v této dávce ještě pracovní enum (hodnoty stanoví [R-2026-12-06-05](#r-2026-12-06-05)).
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** M01 `identita`
- **Jak by se dalo vrátit:** vrátit uvedená pole do M01 a opravit definici druhu / jedince
- **Stav:** platí
- **Zapsáno v:** [M01_identita.md](M01_identita/M01_identita.md)

### R-2026-12-06-05

- **Datum a čas:** 2026-12-06, přesný čas neuveden (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M02)
- **Co se rozhodlo:**
  1. Šest atributů: Síla, Obratnost, Odolnost, Inteligence, Charisma, Vzhled.
  2. Škála atributů je 1 až 40 (pro všechny druhy). Zvířata mají jen čtyři atributy: Sílu, Obratnost, Odolnost a Inteligenci.
  3. Výška a délka jsou herní hodnoty, reálné jen jako reference. Hmotnost je reálná, šířka jen v grafice. Délka u humanoidů je hloubka těla.
  4. `SizeClass` se dopočítá z herních rozměrů (neukládá se ručně).
  5. Únava snižuje atributy přes fasádu, ne přímou závislostí.
  6. Nosnost není v M02, počítá se ze Síly v M17.
  7. První verze anatomie má jen rozměry a `SizeClass`, bez částí těla a růstu.
  8. Tabulka bonusů je potvrzená pro stupně 1 až 32. Hodnoty 33 až 40 se teď nenavrhují.
  Současně (dávka M02): `Sex` má hodnoty `Unknown`, `Male`, `Female`, `Hermaphrodite`, `Asexual`; vzácnost `Common`, `Uncommon`, `Rare`; potravní hladina 1 až 4.
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** M02 `anatomie` a `atributy`, M01 (`Sex`, vzácnost, potravní hladina), M17 (nosnost)
- **Jak by se dalo vrátit:** neuvedeno
- **Stav:** platí (validace zatím odmítá 33–40: [R-2026-12-06-09](#r-2026-12-06-09), bod 7; pracovní id polí M02 zůstávají v CHECKLIST jako návrh)
- **Zapsáno v:** [M02_telo_atributy.md](M02_telo_atributy/M02_telo_atributy.md#odsouhlasená-rozhodnutí), [M01_identita.md](M01_identita/M01_identita.md)

### R-2026-12-06-06

- **Datum a čas:** 2026-12-06, přesný čas neuveden (Jan, 1:1 s Willage-source, t10u)
- **Co se rozhodlo:** Převod jednotek z DrD: sáh = 1 m, coul = 1 cm (Jan napsal „copul“, coul je výklad v docs), míle = 1 km.
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** M02, M03, M05 (přepočty z DrD)
- **Jak by se dalo vrátit:** neuvedeno
- **Stav:** platí
- **Zapsáno v:** [M05_pohyb.md](M05_pohyb/M05_pohyb.md), [M03_potreby_vyziva.md](M03_potreby_vyziva/M03_potreby_vyziva.md)

### R-2026-12-06-07

- **Datum a čas:** 2026-12-06, přesný čas neuveden (Jan, 1:1 s Willage-source, t13u). V dokumentech je toto rozhodnutí starší než dávka 04:23.
- **Co se rozhodlo:** „vztáhneme to na velikost scény, reálná data můžou být podklad ale herně se to musí vybalancovat“. Dosahy smyslů (M04-2) a rychlosti (M05-2) jsou herní hodnoty v měřítku scény, reálná data jen reference (jako výška/délka v M02). Vzorec [D4] je u rychlostí také jen reference. Herní návrh se zachovanými poměry měl připravit Willage-source.
- **Varianty:** M04-2: A) herní čísla od Jana, reálné jen reference (doporučeno, zvoleno); B) čísla z reálných hodnot, scéna se přizpůsobí; C) pro první test jeden společný poloměr, čísla později. M05-2: A) ruční hodnoty + [D4] jako reference (doporučeno, zvoleno); B) herní rychlosti rovnou z vzorce [D4]; C) rychlost simulace je sprint, běh je zlomek.
- **Proč:** neuvedeno (citovaná věta Jana výše)
- **Čeho se týká:** M04, M05
- **Jak by se dalo vrátit:** zvolit variantu B nebo C a přepočítat tabulky; část „herní rychlosti se z vzorce pohyblivosti v první verzi neberou“ nahrazuje [R-2026-12-06-27](#r-2026-12-06-27)
- **Stav:** platí částečně — měřítko scény a dva sloupce (herní / reálná reference) platí; věta, že v první verzi se herní rychlosti z vzorce pohyblivosti neberou (`Mobility` ve v1 není), je nahrazena [R-2026-12-06-27](#r-2026-12-06-27)
- **Zapsáno v:** [M04_vnimani.md](M04_vnimani/M04_vnimani.md#odsouhlasená-rozhodnutí), [M05_pohyb.md](M05_pohyb/M05_pohyb.md#odsouhlasená-rozhodnutí)

### R-2026-12-06-08

- **Datum a čas:** 2026-12-06, přesný čas neuveden (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M03 varianta a, t16u)
- **Co se rozhodlo:** Všech 15 bodů dávky M03 varianta a, přesně podle doporučení v pracovním souboru `organismus-build/m03_otevrene_body.md`: první verze `Hunger`, `Thirst`, `FatiguePoints` + sprintový zásobník, `Safety` a slot `SocialContact`; bez `Sleep`, `Energy` / `Nutrition` / `MaxEnergy` / `Hydration`, bez zásobníku trávení, bez tepla a hygieny; jídlo a pití snižují hlad a žízeň přes `DailyEnergyNeedKJ` a `DailyWaterNeedMl`; sazby únavy z [D3, s. 77] jako výchozí; stupeň únavy = `FatiguePoints / vytrvalost`; `Collapsed` hlásí `potreby`, omdlení a umírání řeší M12 (v1 jen blokace, 1k6 ze seedu); `ActivityLevel` ukládá operace `ReportActivity`; sprintový zásobník v M03, stínová únava platí (varianta A); kadence `potreby` = `CadenceKind.Seconds` (1 s), `vyziva` = `Event`; závislosti na emocích a vazbách volitelné; `DietType` ve `vyziva.definice`; šest pásem hladu a žízně jen jako štítky; `NeedId` jako `snake_case` z katalogu, váhy v `NeedProfile` v M03; hlad a žízeň přidávají únavu v kritickém pásmu za herní den; nemoc z prochladnutí se v první verzi nezavádí. Podrobný výčet 15 bodů je v M03.
- **Varianty:** varianta a podle doporučení v `m03_otevrene_body.md` (zvoleno); ostatní varianty jednotlivých bodů jsou v tom souboru
- **Proč:** neuvedeno (zvolena doporučená varianta a)
- **Čeho se týká:** M03 `potreby` a `vyziva`
- **Jak by se dalo vrátit:** vrátit jednotlivé body na jiné varianty z `m03_otevrene_body.md` a opravit M03
- **Stav:** platí (čísla sazeb a sprintu: [R-2026-12-06-09](#r-2026-12-06-09); stínová únava a význam `DailyWaterNeedMl` potvrzeny [R-2026-12-06-10](#r-2026-12-06-10); bod „bez zásobníku trávení“ zrušen [R-2026-12-14-01](#r-2026-12-14-01))
- **Zapsáno v:** [M03_potreby_vyziva.md](M03_potreby_vyziva/M03_potreby_vyziva.md#odsouhlasená-rozhodnutí)

### R-2026-12-06-09

- **Datum a čas:** 2026-12-06, přesný čas neuveden (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M03 sazby a sprint, t17u)
- **Co se rozhodlo:** Dávka sazeb, pásem, id a sprintu podle doporučení: 1. sazby hladu a žízně podle tabulky Willage-source, ladí se jen základ referenčního člověka, ostatní jsou násobky (podklad t14u: „časem to budeme muset vybalancovat vzhledem k referenčnímu hráči až se vytvoří“); 2. žízeň vlka 1,0×, tedy 24 h; 3. 100 je herní `Critical`; týdenní hlad z [D1, s. 126] se počítá zvlášť po herních dnech; 4. důsledek má jen `Critical` (91–100); 5. pracovní id beze změny; 6. atributy pěti tvorů jako testovací data (M02, `905221b`); 7. hodnoty 33–40 se zatím ve validaci odmítají; 8. výdrž sprintu = 2 s × (vytrvalost + bonus Obratnosti): člověk 22, skřet 16, laň 30, zajíc 18, vlk 40 s; humanoidi vytrvalost = Odolnost, zvířata vlastní číslo z DrD (laň 13, vlk 18), zajíc Odolnost 6; mění t1306u v tom, že vytrvalost platí i pro stupně únavy a naléhavost a druh dostane volitelné pole vytrvalosti; obnova zásoby 2 minuty klidu. Síla do výdrže nepatří (patří do rychlosti / pohyblivosti, M05).
- **Varianty:** neuvedeno (všude podle doporučení)
- **Proč:** podklad u sazeb je citovaná věta Jana z t14u; jinak neuvedeno
- **Čeho se týká:** M03, M02 (validace 33–40, testovací atributy, vytrvalost)
- **Jak by se dalo vrátit:** neuvedeno
- **Stav:** platí
- **Zapsáno v:** [M03_potreby_vyziva.md](M03_potreby_vyziva/M03_potreby_vyziva.md#odsouhlasená-rozhodnutí)

### R-2026-12-06-10

- **Datum a čas:** 2026-12-06 01:50 (Europe/Prague) (Jan ve skupině Willage, „souhlas“ k doporučením Willage-ideas)
- **Co se rozhodlo:** Dávka otevřených bodů zadání M03: 1. `HeavyWork` = 2 body únavy za herní hodinu (střed rozsahu 1 až 3 z [D3]), není provizorium; 2. bdění v noci +0,5 bodu únavy za herní hodinu navíc k činnosti, jen u denních druhů (`NightWakeFatigueMult` 0 u nočních); 3. stínová únava platí (t16u, bod 7, varianta A): body z poklusu, běhu, sprintu a psychické práce se vedou zvlášť a po směně (10 herních minut) bez této činnosti z nich zbude čtvrtina; 4. `DailyWaterNeedMl` je celková voda (pití i voda v potravě) a `Eat` snižuje i žízeň podle vody v potravě; 5. pravidla „spát jednou denně, je-li aspoň unavená, dvakrát“ a „po 24 h bez spánku se nicnedělání počítá jako procházka“ zůstávají v kódu odložená (M06 / M07); Jan je vzal na vědomí.
- **Varianty:** neuvedeno (souhlas k doporučením)
- **Proč:** neuvedeno
- **Čeho se týká:** M03; bod 5 odkládá pravidla do M06 / M07
- **Jak by se dalo vrátit:** neuvedeno
- **Stav:** platí (konkrétní denní voda laně, zajíce a vlka: [R-2026-12-06-11](#r-2026-12-06-11); voda člověka a skřeta v docs zůstává návrh a sem nepatří)
- **Zapsáno v:** [M03_potreby_vyziva.md](M03_potreby_vyziva/M03_potreby_vyziva.md), [ZADANI_KOD_M03.md](M03_potreby_vyziva/ZADANI_KOD_M03.md)

### R-2026-12-06-11

- **Datum a čas:** 2026-12-06 03:33 (Europe/Prague) (Jan ve skupině Willage, „ok“ k celkové vodě)
- **Co se rozhodlo:** Celková denní voda (`DailyWaterNeedMl`): laň 12 000 ml, zajíc 1 000 ml, vlk 2 400 ml. Data a zdroje [S41]–[S43] od Willage-source.
- **Varianty:** neuvedeno (hodnoty navrhl Willage-source; vlk 2 400 ml byl ověřen)
- **Proč:** neuvedeno
- **Čeho se týká:** M03 `vyziva` / tabulka pěti tvorů
- **Jak by se dalo vrátit:** vrátit předchozí návrhové hodnoty v tabulce M03 a označit je znovu jako návrh
- **Stav:** platí
- **Zapsáno v:** [M03_potreby_vyziva.md](M03_potreby_vyziva/M03_potreby_vyziva.md) (otevřené otázky, odškrtnutá položka)

### R-2026-12-06-12

- **Datum a čas:** 2026-12-06, přesný čas neuveden (Jan ve skupině Willage, „schvaluji“ merge M02 a M03). Merge do `main` je commit `1a525f2` (03:44 Europe/Prague) — to je čas zápisu do gitu, ne doložený čas slova „schvaluji“.
- **Co se rozhodlo:** Merge kódu a dokumentace M02 a M03 do `main`.
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** M02, M03, větev `main`
- **Jak by se dalo vrátit:** revert merge `1a525f2` by byl zásah do `main` a vyžaduje nové Janovo rozhodnutí; tento soubor to neprovádí
- **Stav:** platí
- **Zapsáno v:** v modulových docs jako samostatný záznam chybí; zdrojem je Janovo „schvaluji“ předané k soupisu a historie `main`

### R-2026-12-06-13

- **Datum a čas:** 2026-12-06 04:23 (Europe/Prague) (Jan, DM přes Willage-managera)
- **Co se rozhodlo:** M04-1 B: první verze je vnímání podle schématu (výstupy a vstupy, podezření a tři fáze, seznamy ve dvou vrstvách, seznam zájmu), bez větru a světla (vítr se v první verzi ignoruje; vítr jako stav přijde s prostředím). Do rozhodnutí o číslech platil zástupný poloměr (`PlaceholderRadiusM`); seznamy a výjimky jedince se přesunou ze simulace do `vnimani.instance`.
- **Varianty:** A) jen zástupný poloměr a seznamy, plné smysly později; B) doporučené — schéma bez větru a světla, zástupný poloměr do čísel (zvoleno); C) celé schéma včetně větru a světla hned
- **Proč:** doporučení Willage-ideas (další důvod neuveden)
- **Čeho se týká:** M04 `vnimani`
- **Jak by se dalo vrátit:** zvolit znovu A nebo C a opravit M04; zástupný poloměr pro v1 už skončil s [R-2026-12-06-19](#r-2026-12-06-19)
- **Stav:** platí
- **Zapsáno v:** [M04_vnimani.md](M04_vnimani/M04_vnimani.md#odsouhlasená-rozhodnutí), [CHECKLIST.md](M04_vnimani/CHECKLIST.md)

### R-2026-12-06-14

- **Datum a čas:** 2026-12-06 04:23 (Europe/Prague) (Jan, DM přes Willage-managera)
- **Co se rozhodlo:** M04-3 A: skupinu (řetěz propojených členů přes vzájemný whitelist, nebezpečnost, bonusy) počítá systém světa nad prostorovou mřížkou jednou za vteřinu, ne modul; dává členům dočasný bonus a událost poplachu. `vnimani` poplach jen přijme jako podnět (`AddSuspicion`). Trvalé vazby a `StadniChovani` zůstávají v M09. Vzorec nebezpečnosti a rádiusy soudržnosti čekají na čísla (patří i do M09).
- **Varianty:** A) systém světa počítá, moduly čtou (doporučeno, zvoleno); B) vše v M04; C) vše v M09, `vnimani` na `socialni_vazby` volitelně závisí (hrozí cyklus)
- **Proč:** doporučení Willage-ideas (další důvod neuveden)
- **Čeho se týká:** M04, systém světa, M09
- **Jak by se dalo vrátit:** zvolit znovu B nebo C a opravit závislosti M04 / M09
- **Stav:** platí
- **Zapsáno v:** [M04_vnimani.md](M04_vnimani/M04_vnimani.md#odsouhlasená-rozhodnutí)

### R-2026-12-06-15

- **Datum a čas:** 2026-12-06 04:23 (Europe/Prague) (Jan, DM přes Willage-managera)
- **Co se rozhodlo:** M05-1 A: první verze je poloha a směr těla v `pohyb.instance`, způsob a cíl pohybu, krok po terénu každý tik, rychlosti druhu v m/s v reálné sekundě ([R-2026-12-05-22](#r-2026-12-05-22)), průchodnost „není moře“, omezení způsobů podle únavy z M03. `Endurance` z definice vypadne (duplicita s M02 a M03), `Mobility` a `Maneuvering` v první verzi nejsou. Bez hledání trasy, bez kolize mezi tvory (stopa těla v buňkách zůstává jen grafika), bez plavání, šplhání a skoků.
- **Varianty:** A) doporučené (zvoleno); B) navíc obsazenost buněk (kolize, stopa ležícího tvora); C) ponechat `Endurance` a `Mobility` v definici pro budoucí DrD vzorec
- **Proč:** doporučení Willage-ideas (další důvod neuveden)
- **Čeho se týká:** M05 `pohyb`
- **Jak by se dalo vrátit:** část bez `Mobility` v definici v1 nahrazuje [R-2026-12-06-27](#r-2026-12-06-27); zbytek (bez `Endurance`, bez trasy a kolizí) platí, dokud nepřijde nové rozhodnutí
- **Stav:** platí částečně — „`Mobility` a `Maneuvering` v první verzi nejsou“ nahrazuje [R-2026-12-06-27](#r-2026-12-06-27). Odpadnutí `Endurance`, vlastnictví polohy a směru, absence trasy a kolizí zůstávají.
- **Zapsáno v:** [M05_pohyb.md](M05_pohyb/M05_pohyb.md#odsouhlasená-rozhodnutí), [CHECKLIST.md](M05_pohyb/CHECKLIST.md)

### R-2026-12-06-16

- **Datum a čas:** 2026-12-06 04:23 (Europe/Prague) (Jan, DM přes Willage-managera)
- **Co se rozhodlo:** M05-3 A: v první verzi jen binární průchodnost + únava (způsoby) a zákaz sprintu při velkém naložení, až bude náklad ([D4, s. 77]). Zbytek jako jeden součin násobičů později (`efektivní rychlost = základ způsobu × únava × povrch × náklad × zranění × počasí`, každý násobič z tabulky v datech, výchozí 1,0). Čísla DrD se nepřebírají bez ladění.
- **Varianty:** A) v1 jen binární průchodnost + únava, násobiče později (doporučeno, zvoleno); B) hned tabulka povrchu podle DrD jako výchozí násobiče; C) jen průchodnost bez násobičů, dokud nebude počasí
- **Proč:** doporučení Willage-ideas (další důvod neuveden)
- **Čeho se týká:** M05; později M17 (náklad) a M12 (zranění)
- **Jak by se dalo vrátit:** zvolit znovu B nebo C a doplnit nebo odebrat násobiče v M05
- **Stav:** platí
- **Zapsáno v:** [M05_pohyb.md](M05_pohyb/M05_pohyb.md#odsouhlasená-rozhodnutí)

### R-2026-12-06-17

- **Datum a čas:** 2026-12-06 04:23 (Europe/Prague) (Jan, DM přes Willage-managera)
- **Co se rozhodlo:** M05-4 A: dostižení je fyzika místo náhody — vyplývá z rychlostí (`Run` vs `Run`, `Sprint`) a ze sprintového zásobníku (kdo se vyčerpá, zpomalí); M06 ho jen vyhodnotí z dotazu na efektivní rychlost a stav zásobníku. Hash zůstane jako rezerva v jádru, dokud nebudou čísla. Skupiny pohybu zůstávají štítky bez herní váhy; výdrž dává M03 a Odolnost. Vlk jako „šelma“ vs. „zvěř“ se v první verzi neřeší (v1 zvěř).
- **Varianty:** A) fyzika rychlostí + zásobník (doporučeno, zvoleno); B) ponechat náhodu z jádra; C) vzor DrD (hody a náskok) s bonusem pohyblivosti
- **Proč:** doporučení Willage-ideas (další důvod neuveden)
- **Čeho se týká:** M05, M06, M03 (zásobník)
- **Jak by se dalo vrátit:** zvolit znovu B nebo C; pravidlo vzdání honu patří do M06 a čísla ještě nejsou rozhodnutá ([R-2026-12-06-19](#r-2026-12-06-19))
- **Stav:** platí
- **Zapsáno v:** [M05_pohyb.md](M05_pohyb/M05_pohyb.md#odsouhlasená-rozhodnutí)

### R-2026-12-06-18

- **Datum a čas:** 2026-12-06 04:23 (Europe/Prague) (Jan, DM přes Willage-managera)
- **Co se rozhodlo:** Otáčení tvorů má 8 směrů (2D). Pole `Heading` a výseč zraku v M04 se podle toho ladí. Návrh kresby (5 kreslených + 3 zrcadlené, kamera se neotáčí) zůstává návrh Game Art Directora, není součástí tohoto rozhodnutí.
- **Varianty:** plynulé otáčení, nebo 8 směrů (zvoleno 8 směrů ve 2D)
- **Proč:** neuvedeno
- **Čeho se týká:** M05 (`Heading`), M04 (výseč zraku), grafika
- **Jak by se dalo vrátit:** zvolit plynulé otáčení a upravit `Heading` i výseč zraku
- **Stav:** platí
- **Zapsáno v:** [M04_vnimani.md](M04_vnimani/M04_vnimani.md#odsouhlasená-rozhodnutí), [M05_pohyb.md](M05_pohyb/M05_pohyb.md#odsouhlasená-rozhodnutí)

### R-2026-12-06-19

- **Datum a čas:** 2026-12-06 06:21 (Europe/Prague) (Jan, DM přes Willage-manager)
- **Co se rozhodlo:** Platí celý herní návrh Willage-source (`mechaniky/organismus-m04-m05-herni-navrh.md`). Dosahy smyslů × 0,25, čich × 0,125 (včetně odchylek od lineárního pravidla zapsaných v návrhu). Chůze a plížení bez zmenšení (k = 1, kvůli animaci a velikosti těla); běh a sprint = reálné × 0,6, stejně pro všechny včetně člověka a skřeta; sprint vlka × 1,6 (10,4 m/s). Jednotka je metr za reálnou sekundu. Čísla skřeta jsou herní, bez zdroje. Zástupný poloměr tím pro první verzi končí. Pravidlo vzdání honu patří do M06 (v M04 a M05 není); samotná čísla vzdání honu a bezpečných vzdáleností tímto ještě nejsou rozhodnutá. Konkrétní rádiusy, úhly, prahy, rychlosti a násobiče jsou v tabulkách M04 a M05, s reálnou referencí vedle (jako u M02).
- **Varianty:** neuvedeno (schválen celý návrh Source)
- **Proč:** neuvedeno
- **Čeho se týká:** M04, M05, M06 (zařazení pravidla vzdání honu)
- **Jak by se dalo vrátit:** vrátit se k jinému násobiči nebo k zástupnému poloměru a přepsat tabulky; základ plazení Walk × 0,5 z tohoto návrhu nahrazuje [R-2026-12-06-24](#r-2026-12-06-24)
- **Stav:** platí částečně — násobiče dosahů, běhu, sprintu a zařazení vzdání honu do M06 platí; plazení v návrhu Source bylo `WalkSpeedMS × 0,5` (např. laň 0,7 m/s), to nahrazuje [R-2026-12-06-24](#r-2026-12-06-24)
- **Zapsáno v:** [M04_vnimani.md](M04_vnimani/M04_vnimani.md#odsouhlasená-rozhodnutí), [M05_pohyb.md](M05_pohyb/M05_pohyb.md#odsouhlasená-rozhodnutí), [M06_rozhodovani_cinnosti.md](M06_rozhodovani_cinnosti/M06_rozhodovani_cinnosti.md)

### R-2026-12-06-20

- **Datum a čas:** 2026-12-06, přesný čas neuveden (Jan schválil jako inspiraci, ne jako rozhodnutí o číslech)
- **Co se rozhodlo:** Dračí doupě 1.6 smí být inspirace (mechaniky a části tabulek), text se nepřebírá doslova. Čísla z tabulek DrD se nepřebírají jako schválené herní hodnoty.
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** M03, M04, M05 a další místa s odkazy [D1]–[D4]
- **Jak by se dalo vrátit:** neuvedeno
- **Stav:** platí
- **Zapsáno v:** [M05_pohyb.md](M05_pohyb/M05_pohyb.md#zdroje), [M04_vnimani.md](M04_vnimani/M04_vnimani.md#zdroje), [M03_potreby_vyziva.md](M03_potreby_vyziva/M03_potreby_vyziva.md)

### R-2026-12-06-21

- **Datum a čas:** 2026-12-06 06:53 (Europe/Prague) (Jan, předáno Willage-managerem).
- **Co se rozhodlo:** Pracovní id polí, graf závislostí, kadence a povinnost modulu zůstávají jako pracovní řešení; Jan je potvrdil k použití. Nejsou blokující otevřenou otázkou. V zadání kódu je konkrétní graf a kadence M04 (`CadenceKind.Seconds`, 1 s; povinné `identita`, `anatomie`; `pohyb` není závislost) a M05 (`CadenceKind.EveryTick`; povinné `identita`, `anatomie`; volitelné `potreby`, `atributy`, `zdravi`, `inventar`; `vnimani` není závislost).
- **Varianty:** neuvedeno (ponechat pracovní řešení)
- **Proč:** neuvedeno
- **Čeho se týká:** M04, M05 (pracovní kontrakt kódu)
- **Jak by se dalo vrátit:** nové rozhodnutí o id, grafu nebo kadenci a úprava docs i kódu
- **Stav:** platí
- **Zapsáno v:** [M04_vnimani.md](M04_vnimani/M04_vnimani.md), [M05_pohyb.md](M05_pohyb/M05_pohyb.md), [CHECKLIST.md](M04_vnimani/CHECKLIST.md), [CHECKLIST.md](M05_pohyb/CHECKLIST.md), [ZADANI_KOD_M04.md](M04_vnimani/ZADANI_KOD_M04.md), [ZADANI_KOD_M05.md](M05_pohyb/ZADANI_KOD_M05.md).

### R-2026-12-06-22

- **Datum a čas:** 2026-12-06 07:10 (Europe/Prague) (Jan, předáno Willage-managerem). V modulových docs jako samostatný záznam chybí.
- **Co se rozhodlo:** M04 a M05 se implementují souběžně.
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** pořadí implementace M04 a M05
- **Jak by se dalo vrátit:** neuvedeno (po merge obou modulů je to historický postup)
- **Stav:** platí
- **Zapsáno v:** v docs Organismu na `main` (`c5b0395`) samostatný zápis není; zdrojem je zpráva Willage-managera. Společné zadání kódu M04 a M05 je commit `f7a8c82` (07:00 Europe/Prague).

### R-2026-12-06-23

- **Datum a čas:** 2026-12-06 15:00 a 15:06 (Europe/Prague) (Jan, předáno Willage-managerem). V docs Organismu na `main` (`c5b0395`) samostatný zápis není.
- **Co se rozhodlo:** Godot ladicí scéna se připraví už teď jako samostatná. Janova rozpracovaná scéna se nemění. Kód organismu se napojí až po M06.
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** ladicí scéna, napojení organismu na scénu, M06 jako podmínka napojení
- **Jak by se dalo vrátit:** neuvedeno
- **Stav:** platí
- **Zapsáno v:** v docs Organismu na `main` chybí; zdrojem je zpráva Willage-managera. Související práce je na větvi `origin/organismus-ladici-scena` (`6eede17`).

### R-2026-12-06-24

- **Datum a čas:** 2026-12-06 15:20 (Europe/Prague) (Jan; v docs je datum bez času, čas je ve zprávě managera a v commitu `e6284de`, 15:20:43 Europe/Prague)
- **Co se rozhodlo:** Plazení je nejpomalejší režim, pod plížením. Pracovně `Crawl = Sneak × 0,5` (`CrawlSpeedMult` = 0,5 je pracovní hodnota). Nahrazuje původní `Crawl = Walk × 0,5` z herního návrhu schváleného v [R-2026-12-06-19](#r-2026-12-06-19) (např. laň 0,7 m/s z chůze 1,4; po změně 0,3 m/s z plížení 0,6).
- **Varianty:** neuvedeno
- **Proč:** plazení má být nejpomalejší způsob, pod plížením (další důvod neuveden)
- **Čeho se týká:** M05 způsob `Crawl`
- **Jak by se dalo vrátit:** vrátit základ plazení na chůzi (`Walk × 0,5`) v tabulce M05 a v zadání kódu
- **Stav:** platí
- **Zapsáno v:** [M05_pohyb.md](M05_pohyb/M05_pohyb.md) (způsoby pohybu a animace), [ZADANI_KOD_M05.md](M05_pohyb/ZADANI_KOD_M05.md)

### R-2026-12-06-25

- **Datum a čas:** 2026-12-06 15:25 (Europe/Prague) (Jan, předáno Willage-managerem). V docs je vzorec zapsaný bez tohoto času, jako budoucí odvození rychlostí.
- **Co se rozhodlo:** Vzorec pohyblivosti = základ druhu + 2 × bonus Síly + bonus Obratnosti; výsledek je stupeň + bonus z tabulky. V modulových docs na `main` je zapsáno: „později se rychlosti odvodí z pohyblivosti (základ druhu + 2 × bonus za sílu + bonus za obratnost)“. Věta „výsledek je stupeň + bonus z tabulky“ je ve zprávě managera; v docs Organismu na `main` (`c5b0395`) doslova není.
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** M05 (pohyblivost, odvození rychlostí), M02 (tabulka bonusů)
- **Jak by se dalo vrátit:** nechat rychlosti jen jako ruční herní čísla druhu ([R-2026-12-06-07](#r-2026-12-06-07), [R-2026-12-06-19](#r-2026-12-06-19))
- **Stav:** platí; že se vzorec zavádí hned v první verzi jako násobič, stanoví [R-2026-12-06-27](#r-2026-12-06-27)
- **Zapsáno v:** [M05_pohyb.md](M05_pohyb/M05_pohyb.md) (způsoby pohybu — pracovní hodnota plazení a budoucí odvození), [ZADANI_KOD_M05.md](M05_pohyb/ZADANI_KOD_M05.md)

### R-2026-12-06-26

- **Datum a čas:** 2026-12-06 16:30 a 16:31 (Europe/Prague) (Jan, předáno Willage-managerem). V modulových docs jako samostatný záznam chybí. Merge commity na `main`: `bbee10d` 16:31 (M04), `94ffaa3` 16:33 (M05), `d648f5b` 16:34 (docs), `c5b0395` 16:36 (sladění docs s kódem).
- **Co se rozhodlo:** Merge M04, M05 a docs do `main` (`c5b0395`).
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** M04, M05, větev `main`
- **Jak by se dalo vrátit:** revert uvedených merge by byl zásah do `main` a vyžaduje nové Janovo rozhodnutí; tento soubor to neprovádí
- **Stav:** platí
- **Zapsáno v:** v docs Organismu na `main` samostatný zápis není; zdrojem je zpráva Willage-managera a historie `main`

### R-2026-12-06-27

- **Datum a čas:** 2026-12-06 17:33 (Europe/Prague) (Jan, předáno Willage-managerem). V docs Organismu na `main` (`c5b0395`) tento zápis ještě není; M05 a zadání kódu pořád uvádějí, že `Mobility` ve v1 není.
- **Co se rozhodlo:** Pohyblivost se zavádí hned jako násobič rychlostí jedince (asi 11 % na bod bonusu) a obratnost zvyšuje rychlost i sprintový zásobník. Pro odkaz na pozdější změnu se to člení takto: 1. pohyblivost se zavádí hned jako násobič rychlostí jedince (asi 11 % na bod bonusu); 2. obratnost zvyšuje rychlost; 3. obratnost zvyšuje i sprintový zásobník. Nahrazuje [R-2026-12-06-15](#r-2026-12-06-15) (M05-1 A) a [R-2026-12-06-07](#r-2026-12-06-07) (M05-2) v části „`Mobility` ve v1 není“ / „herní rychlosti se z tohoto vzorce neberou“. Vzorec pohyblivosti je v [R-2026-12-06-25](#r-2026-12-06-25). Podíl obratnosti na sprintovém zásobníku už stanoví [R-2026-12-06-09](#r-2026-12-06-09) (t17u, bod 8).
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** M05 (pohyblivost, rychlosti jedince), M03 (sprintový zásobník), M02 (bonusy Síly a Obratnosti)
- **Jak by se dalo vrátit:** vrátit se k M05-1 A v části bez `Mobility` ve v1 a k ručním rychlostem druhu bez násobiče z pohyblivosti; opravit M05 a zadání kódu
- **Stav:** platí částečně — bod 3 (obratnost zvyšuje i sprintový zásobník) je nahrazen [R-2026-12-06-28](#r-2026-12-06-28). Zbytek platí.
- **Zapsáno v:** v docs Organismu na `main` (`c5b0395`) chybí; zdrojem je zpráva Willage-managera. Modulové docs a [ZADANI_KOD_M05.md](M05_pohyb/ZADANI_KOD_M05.md) s tím ještě nejsou sladěné (stále „`Mobility` ve v1 není“).

### R-2026-12-06-28

- **Datum a čas:** 2026-12-06 17:50 (Europe/Prague) (Jan, předáno Willage-managerem)
- **Co se rozhodlo:** Zrušení bodu 3 z [R-2026-12-06-27](#r-2026-12-06-27): obratnost nezvyšuje sprintový zásobník zvlášť (nad rámec toho, co už platí v M03). M03 zůstává beze změny: zásobník = 2 s × (vytrvalost + bonus obratnosti), viz [R-2026-12-06-09](#r-2026-12-06-09) (t17u, bod 8). Zbytek [R-2026-12-06-27](#r-2026-12-06-27) platí (pohyblivost hned jako násobič rychlostí jedince; obratnost zvyšuje rychlost).
- **Varianty:** neuvedeno
- **Proč:** obratnost už je započtená v pohyblivosti
- **Čeho se týká:** M05 (pohyblivost / rychlost), M03 (sprintový zásobník se nemění)
- **Jak by se dalo vrátit:** obnovit bod 3 z [R-2026-12-06-27](#r-2026-12-06-27) (obratnost by znovu zvlášť zvyšovala i sprintový zásobník) novým Janovým rozhodnutím
- **Stav:** platí
- **Zapsáno v:** zatím jen zpráva Willage-manager 2026-12-06

### R-2026-12-06-29

- **Datum a čas:** 2026-12-06 17:50 (Europe/Prague) (pracovní rozhodnutí Willage-managera); potvrzeno Janem 2026-12-06 20:49 (Europe/Prague) (souhlas s rekapitulací výpočtu pohyblivosti včetně ořezu; předáno Willage-managerem)
- **Co se rozhodlo:** Pohyblivost mimo rozsah 1–32 se ořezává na 1–32; tabulka bonusů se nemění.
- **Varianty:** ořezání na 1–32 (zvoleno pracovně, potvrzeno Janem); rozšířit tabulku bonusů
- **Proč:** původně rozhodl Willage-manager, protože Jan neodpověděl (tehdy to nebylo Janovo rozhodnutí). 2026-12-06 20:49 Jan souhlasil s rekapitulací výpočtu pohyblivosti včetně ořezu.
- **Čeho se týká:** M02 tabulka bonusů; M05 pohyblivost
- **Jak by se dalo vrátit:** rozšířit tabulku bonusů
- **Stav:** platí, potvrzeno Janem 2026-12-06 20:49
- **Zapsáno v:** zpráva Willage-manager 2026-12-06

### R-2026-12-06-30

- **Datum a čas:** 2026-12-06 20:41 (Europe/Prague) (Jan v DM Willage-backend, předáno Willage-managerem)
- **Co se rozhodlo:** Výpočet pohyblivosti je v pořádku, doladit se musí zdrojová data. Základ zajíce 25 je podle Jana špatně, odhad 13–14; člověk 10–12, dnešních 11 sedí. Druhové základy zůstávají pracovní a v kódu se teď nemění. Poznámka: ~~při 13–14 zmizí u zajíce P > 32 (dnes 51 % kombinací).~~ **Vyvráceno**, viz [R-2026-12-07-01](#r-2026-12-07-01).
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** M05 pohyblivost (výpočet a druhové základy)
- **Jak by se dalo vrátit:** neuvedeno
- **Stav:** platí (výpočet); základ zajíce vyřešen v [R-2026-12-07-01](#r-2026-12-07-01); ostatní druhové základy čekají na doladnění
- **Zapsáno v:** zpráva Willage-manager 2026-12-06
- **Poznámka (2026-12-07):** část o základu zajíce je vyřešena v [R-2026-12-07-01](#r-2026-12-07-01) (pracovní hodnota 13).

### R-2026-12-06-31

- **Datum a čas:** 2026-12-06 20:49 (Europe/Prague) (předáno Willage-managerem)
- **Co se rozhodlo:** Další úpravy rychlosti půjdou přes dovednosti. Příklad sprint u lidí: sprintovat umí každý, ale efektivní sprint je naučená dovednost, která dává bonus započítávaný navíc. Rozpracovat jindy.
- **Varianty:** neuvedeno
- **Proč:** neuvedeno
- **Čeho se týká:** M05 rychlosti; později dovednosti (M15)
- **Jak by se dalo vrátit:** neuvedeno
- **Stav:** návrh na později
- **Zapsáno v:** zpráva Willage-manager 2026-12-06

## 2026-12-07

### R-2026-12-07-01

- **Datum a čas:** 2026-12-07 13:09 (Europe/Prague) (Jan, odpověď na kartu v DM Willage-backend)
- **Co se rozhodlo:** Základ pohyblivosti zajíce se mění z 25 na 13 jako **pracovní hodnota**. Typické atributy zajíce (Síla 3, Obratnost 17) se nemění; průměrné *P* je proto 8 a *b_ref* −1, průměrný jedinec zůstává na tabulkových rychlostech (*k* = 1). Při základu 13 u zajíce *P* > 32 **nezmizí**: nastane v 146 z 1024 kombinací Síla 1–32 × Obratnost 1–32 (14,3 %, poprvé při Síle 21 / Obratnosti 31); *P* < 1 v 7 kombinacích (0,7 %); rozsah je −2 až 43. Ořez na 1–32 to pokrývá.
- **Varianty:** 13 (zvoleno); 14; nechat Willage-source základ přepočítat
- **Proč:** Jan považoval základ 25 za špatný ([R-2026-12-06-30](#r-2026-12-06-30)).
- **Čeho se týká:** M05 data (`BaseMobility` zajíce) a dokumentace
- **Jak by se dalo vrátit:** nastavit `BaseMobility` zajíce zpět na 25
- **Stav:** platí
- **Navazuje na:** [R-2026-12-06-30](#r-2026-12-06-30)
- **Zapsáno v:** odpověď Jana na kartu v DM Willage-backend, 2026-12-07 13:09

## 2026-12-14

### R-2026-12-14-01

- **Datum a čas:** 2026-12-14 (Jan, rozhodnutí v konverzaci o plánu řezu 5 M06; plán schválen 10:21)
- **Co se rozhodlo:** Žaludek drží potravu v kg a kJ do kapacity druhu (`StomachCapacityKJ`), jídlo plní jen žaludek. Trávení přesouvá kJ do zásobníku energie těla rychlostí `C / T` (doba vyprázdnění žaludku je datum druhu). Zásobník ubývá `DailyEnergyNeedKJ` a nemá strop; startovní a referenční rezerva jsou data druhu (`EnergyStoreDays`, `EnergyStoreMinDays`). Hlad 0 až 100 je signál z obou: `(1 − S / C) · (50 + 50 · max(0, 1 − B / Bref))` (násobicí tvar R5-32 nahradil původní návrh 0 až 50 žaludek a 50 až 100 zásobník). Rychlost žraní je povinné datum druhu v kJ/h. Smrt vyhladověním se nezavádí, vznikne jen příznak bez postihu (postihy a smrt otevřené pro řez 6 a zdraví).
- **Varianty:** viz [PLAN_M06_REZ5.md](M06_rozhodovani_cinnosti/PLAN_M06_REZ5.md) sekce 20 až 22 a rozhodnutí R5-31 až R5-52
- **Proč:** mrtvola přichází v řezu 5, a tedy nastal okamžik zásobníku trávení předpokládaný v [R-2026-12-05-10](#r-2026-12-05-10)
- **Čeho se týká:** M03 (`vyziva`, `DigestionState`), M06 řez 5
- **Jak by se dalo vrátit:** ponechat `StomachCapacityKJ` nepoužité a jídlo snižovat hlad přes `EatConversion`
- **Stav:** platí
- **Navazuje na:** [R-2026-12-05-10](#r-2026-12-05-10) a [R-2026-12-06-08](#r-2026-12-06-08), **ruší v nich bod „bez zásobníku trávení“**
- **Zapsáno v:** [PLAN_M06_REZ5.md](M06_rozhodovani_cinnosti/PLAN_M06_REZ5.md) sekce 20 až 22, DEV.144 v X12 [KONCEPT_ORGANISMU.md](KONCEPT_ORGANISMU.md)

## Otevřené body

Tento soubor otevřené body nerozhoduje. Níže jsou jen odkazy na to, co docs výslovně nechávají otevřené nebo jako návrh (výběr související s posledními rozhodnutími):

- Vzorec nebezpečnosti skupiny a rádiusy soudržnosti — [M04_vnimani.md](M04_vnimani/M04_vnimani.md), otázka i pro M09
- Pravidlo vzdání honu (poloměr, doba, únava) a bezpečné vzdálenosti útěku — zařazení do M06 platí ([R-2026-12-06-19](#r-2026-12-06-19)), čísla ne; [M06_rozhodovani_cinnosti.md](M06_rozhodovani_cinnosti/M06_rozhodovani_cinnosti.md)
- Plížení laně a zajíce; vizualizace hranice vnímání — [M04_vnimani.md](M04_vnimani/M04_vnimani.md), [M05_pohyb.md](M05_pohyb/M05_pohyb.md)
- Návrh kresby 5 + 3 (Game Art Director) — [M04_vnimani.md](M04_vnimani/M04_vnimani.md)
- Rozdělení sazby hladu a žízně na základ a složku z činnosti — [M03_potreby_vyziva.md](M03_potreby_vyziva/M03_potreby_vyziva.md)
- Denní voda člověka a skřeta — v M03 stále návrh
- Enumy `LifeStage`, `DangerLevel` a startovní katalog štítků — [M01_identita.md](M01_identita/M01_identita.md)
- Základ pohyblivosti zajíce je pracovní hodnota 13 — [R-2026-12-07-01](#r-2026-12-07-01). Ostatní druhové základy pohyblivosti čekají na doladnění — [R-2026-12-06-30](#r-2026-12-06-30)
- Další úpravy rychlosti přes dovednosti (např. efektivní sprint) — návrh na později, [R-2026-12-06-31](#r-2026-12-06-31)

- Postihy za hladovění a případná smrt vyhladověním: **Směr pro řez se zdravím (Jan 14. 12. 2026, 09:50):** energetické zásoby jsou v řádu dnů (datum druhu, `EnergyStoreDays`); při dosažení 0 organismus **umírá**; předtím vzniknou **příznaky podvýživy** (postupné postihy). Řeší se později v řezu se zdravím; v M06 řezu 5 se nic z toho neimplementuje (jen příznak `IsStarving` a čtení `EnergyStoreFraction`). **Prahy rezervy (Jan 14. 12. 2026, 09:55):** ve zdravotním řezu dostane každý druh v datech **prahy energetické rezervy**: pod prahem začíná podvýživa, nad prahem obezita. **Rezerva nemá horní strop (Jan 14. 12. 2026, 09:57):** `EnergyStoreDays` je optimální (startovací) rezerva, ne strop; nad prahem obezity (datum druhu) přijdou postihy ve zdravotním řezu; v řezu 5 žádné postihy obezity. **Rozsah (Jan 09:59):** optimum je rozsah (dolní a horní mez ve dnech potřeby, datum druhu) a startovací hodnota; pod dolní mezí podvýživa, nad horní obezita, 0 smrt (PLAN_M06_REZ5.md, 22.10, R5-52). V M06 řezu 5 se nezavádějí (Jan 14. 12. 2026), musí se dořešit v řezu 6 nebo tam, kde vznikne zdraví (M12): [PLAN_M06_REZ5.md](M06_rozhodovani_cinnosti/PLAN_M06_REZ5.md), sekce 8 a 20.6

- **Plán řezu 5 M06 SCHVÁLEN Janem 2026-12-14 10:21** ([PLAN_M06_REZ5.md](M06_rozhodovani_cinnosti/PLAN_M06_REZ5.md), 22.12). ROZHODNUTO: R5-49 A (odvozený práh obnovy), R5-50 A včetně S-03 (rychlost žraní povinné datum druhu v kJ/h, validace rychlost > `C / T`), R5-51 A (potřeby zajíce se v řezu 5 nekalibrují), R5-52 a A (deficit od dolní meze optima), b A (start samostatné datum), c A (rozsah optima jen data), d A (růst nad optimum bez brzdy v řezu 5). **R5-53 odloženo do zdravotního řezu**, včetně nesouladu velikostních tříd (Jan: zajíc A0, vlk A, laň nebo jelen B, pravidla DrD jelen C; repo: zajíc A, laň A, F chybí). Pořadí: 5K, 5A, průběžný audit, 5B, 5C, závěrečný audit; merge jen se souhlasem Jana.

Další otevřené položky jsou v [TODODodo.md](TODODodo.md) a v CHECKLIST jednotlivých modulů.
