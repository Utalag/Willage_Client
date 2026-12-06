# M05 Pohyb — `pohyb`

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). Přepracováno do stejné struktury jako [M01](../M01_identita/M01_identita.md), [M02](../M02_telo_atributy/M02_telo_atributy.md) a [M03](../M03_potreby_vyziva/M03_potreby_vyziva.md) dne 2026-12-06 (Willage-ideas, větev `organismus-m04-m05-docs`). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`). Kód: identifikátory anglicky, popisy a XML dokumentace česky. Starý podrobný model je dole jako historický.

## Účel

Kde entita je a jak se přesouvá: poloha a směr těla, **způsoby pohybu** (plížení, chůze, běh, sprint) a jejich rychlosti, krok po terénu s kontrolou průchodnosti a útěk. Modul **nehledá trasu** (pathfinding není, M06 uvádí „trasu nepočítáme“); jde přímo k cíli s obcházením překážek. Modul **nevybírá**, kam a proč se jde: to dělá M06 `rozhodovani` / `cinnosti` (nebo vstup hráče); `pohyb` záměr provádí.

První verze je **rozhodnutá** (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M05-1 A): poloha a směr těla v `pohyb.instance`, způsob a cíl pohybu, krok po terénu každý tik, rychlosti druhu v metrech za reálnou sekundu (odsouhlaseno t1273u), průchodnost z terénu světa (zatím jen „není moře“), omezení způsobů podle únavy z M03; `Endurance` z definice odpadá, `Mobility` a `Maneuvering` v první verzi nejsou. Bez hledání trasy, bez kolizí mezi tvory (stopa těla v buňkách zůstává jen grafika), bez plavání, šplhání a skoků. Modifikátory povrchu, svahu, počasí, nákladu a zranění v první verzi nejsou (bod M05-3 A), kromě zákazu sprintu při velkém naložení, až bude náklad.

## Povinnost modulu

- `pohyb`: **návrh, čeká na potvrzení:** povinný pro tvory, kteří se přesouvají (všechny první entity: laň, zajíc, vlk, vesničan; v `Organismus.md` je ve sloupci „První“ **ano**). Entita bez pohybu (příklad: kámen, strom) ho mít nemusí; moduly, které ho vyžadují, by se pak neskládaly. Pro `cinnosti` je `pohyb` **volitelná** závislost (činnosti, které se bez pohybu obejdou, například spánek).

Pravidlo kontroly povinných závislostí při načtení druhu je odsouhlasené (2026-12-06, Jan, rozhodnutí předané Willage-managerem ve skupině Willage); co přesně je povinné pro tento modul, viz „Závislosti a časování“.

## Definice (druh) — `pohyb.definice`

**Pracovní id jsou návrh, čeká na potvrzení** (z podrobného modelu `MovementConfig`, doplněno o rychlosti; jednotky pracovní). Rozsah první verze je rozhodnutý (bod M05-1 A). Měřítko rychlostí je rozhodnuté (bod M05-2: herní hodnoty v měřítku scény, reálná data jen reference); **konkrétní čísla a násobiče chybí**:

| Pole | Význam | Pracovní id v kódu |
| --- | --- | --- |
| skupina pohybu | štítek z katalogu `MovementGroupCatalog` (zvěř, humanoid, letec, vodní, …); nese jen to, co se ve hře liší mezi skupinami | `MovementGroup` |
| rychlosti způsobů pohybu | m / s v **reálné** sekundě (t1273u): plížení, chůze, běh; dále sprint jako násobek běhu (měřítko odsouhlaseno 2026-12-06 (Jan, 1:1 s Willage-source, t13u), bod M05-2; čísla násobiče chybí) | `SneakSpeedMS`, `WalkSpeedMS`, `RunSpeedMS`, `SprintSpeedMult` |
| nabízené způsoby | které způsoby druh má (vlk: chůze a běh; laň: chůze a útěk, což je v logice `Run`), případně doplněné logické způsoby poklus a plazení | `AvailableModes` |
| násobiče logických způsobů | rychlost poklusu a plazení jako násobek chůze, když druh nemá vlastní animaci (viz „Způsoby pohybu a animace“) | `TrotSpeedMult`, `CrawlSpeedMult` |
| pohyblivost, manévrování | jen kde se použije: pohyblivost ve smyslu DrD (stupeň) a manévrování letce a vodního tvora; **v první verzi nejsou** (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M05-1 A) | `Mobility`, `Maneuvering` |

**Vytrvalost (`Endurance`) z původního `MovementConfig` odpadá** (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M05-1 A): vytrvalost je odsouhlaseně stupeň Odolnosti v M02 (t1306u) a krátkou výdrž při sprintu drží sprintový zásobník v M03 (t1292u, otevřená otázka 7 v M03). Druhá „vytrvalost pohybu“ by byla duplicita; proto není v definici.

Rychlosti druhu jsou **ruční hodnoty po druzích** v měřítku scény, ne vzorec z atributů (odsouhlaseno 2026-12-06 (Jan, 1:1 s Willage-source, t13u), bod M05-2; reálná data a [D4] jen reference). Rozměry těla, hmotnost a končetiny dodává `anatomie` (M02); rychlosti se na ně neodvozují. Konkrétní čísla a násobiče chybí.

## Genetika (individuální korekce) — `pohyb.genetika`

Zatím prázdný slot (vzorec dědičnosti je odložen). **Návrh, čeká na potvrzení:** násobič rychlosti (jedinec je trochu rychlejší či pomalejší než druh).

## Instance (herní data jedince) — `pohyb.instance`

**Návrh, čeká na potvrzení** (pracovní id; poloha podle stavu jádra simulace `PolohaKomponenta`):

| Pole | Význam | Pracovní id v kódu | Uložení |
| --- | --- | --- | --- |
| poloha | vodorovné souřadnice v metrech (X, Z); jediný vlastník polohy tvora | `PositionX`, `PositionZ` | uložená |
| směr těla | úhel natočení; otáčení má **8 směrů (2D)** (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23)); potřebuje ho `vnimani` (zrak je výseč, M04) a grafika | `Heading` | uložený |
| aktuální způsob | plížení / chůze / běh / sprint (a logické poklus, plazení) | `MovementMode` | uložený |
| cíl pohybu | bod nebo entita, ke které se jde nebo od které se utíká | `MoveTarget` | uložený |
| výška pod entitou | výška terénu v bodě; nastavuje ji systém světa z terénu, modul ji nedrží jako svou hodnotu | `GroundHeightM` | **dopočtená** (systém prostoru) |
| povolené způsoby | podle stupně únavy z M03 (a později zranění a nákladu) | `GetAllowedModes` | **dopočtené**, neukládají se |
| efektivní rychlost | základ způsobu × omezení (v první verzi únava; později povrch, náklad, zranění, počasí; rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M05-3 A) | `GetEffectiveSpeed(mode)` | **dopočtená** |

Poloha je v `pohyb`, stejně jako v jádru simulace (komponenta s poznámkou „modul `pohyb` (zatím jen poloha)“). Stopa těla v buňkách je jen grafika (M02, viz „Tabulka dat“) a modul ji nedrží.

**Výchozí řešení (návrh, čeká na potvrzení):** cíl a způsob se nastaví jen při **změně** záměru (operace od M06 nebo od vstupu hráče); modul pak každý tik udělá jeden krok. V simulaci krok dělá činnost (`KrokPoTerenu`, volaný z `ProchazetCinnost`, `UtikatCinnost`, `LovitCinnost`); při přepisu se krok přesune do tohoto modulu a činnosti jen zadají cíl a způsob.

## Způsoby pohybu a animace

**Návrh Game Art Directora, čeká na potvrzení** (2026-12-06; sady animací, plížení a plazení). Otáčení tvorů je rozhodnuté (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23)): **8 směrů (2D)**. Chibi zkrácení těla je jen vizuální; hmotnost, porce a sazby se řídí reálnými hodnotami.

Sady animací (smyčky, délky podle M03):

- laň: chůze, útěk; ostražitost (póza „zvedne hlavu“, vazba na podezření v M04);
- vlk: chůze, běh;
- zajíc: stání, skok jako chůze, běh, žraní, ulehnutí a dýchání, ostražitost;
- vesničan: stání, chůze, běh, plížení, práce (sekání, kopání, nesení), jídlo, pití, ulehnutí a spánek, omdlení;
- skřet: stání, chůze, běh, plížení, útok, jídlo, ulehnutí a spánek, omdlení.

Plížení: **vlastní klip jen vesničan a skřet**; vlk (a návrh i laň a zajíc) použije zpomalenou chůzi se sníženým tělem.

Směry (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23)): **8 směrů (2D)**. Návrh kresby Game Art Directora (5 kreslených + 3 zrcadlené, kamera se neotáčí) zůstává návrh, čeká na potvrzení.

Stupně únavy v t1306u ([M03](../M03_potreby_vyziva/M03_potreby_vyziva.md)) používají poklus („vyčerpaná: nesmí běžet ani sprintovat, poklus smí“) a plazení („úplně vyčerpaná: jen se plazí“). Poklus zůstává bez vlastní animace (mapuje se na chůzi). **Pokud ve hře zůstane stupeň „úplně vyčerpaná, jen se plazí“, plazení je herní mechanika** (návrh Game Art Directora): vesničan a skřet dostanou animaci plazení, zvířata (laň, zajíc, vlk) pomalou chůzi se sníženým tělem. Poklus, běh a sprint teď mají i sazby únavy v M03 ([D4, s. 77], návrh).

**Výchozí řešení (návrh, čeká na potvrzení):** způsoby pohybu jsou **logické**, ne animační; animace se na ně mapují:

| Způsob (logický) | Animace | Rychlost | Poznámka |
| --- | --- | --- | --- |
| plížení `Sneak` | vesničan a skřet: vlastní klip; zvířata: zpomalená chůze se sníženým tělem | `SneakSpeedMS` (stav jádra: 0,6 až 0,8 m/s) | tišší zvuk a nižší viditelnost řeší M04 |
| chůze `Walk` | chůze (zajíc: skok) | `WalkSpeedMS` | základní způsob |
| poklus `Trot` | chůze, zrychlená | `WalkSpeedMS` × `TrotSpeedMult` | bez vlastní animace; sazba únavy v M03 (1 bod / 20 kol nebo 3 body / směnu, stínová) |
| plazení `Crawl` | vesničan a skřet: animace plazení; zvířata: pomalá chůze se sníženým tělem | `WalkSpeedMS` × `CrawlSpeedMult` („chůze s postihem −1“ z t1306u; v [D4] „procházka s postihem −1“) | jen pokud zůstane stupeň úplně vyčerpaná |
| běh `Run` | běh (laň: útěk) | `RunSpeedMS` | tvory, kteří nemají běh, mají aspoň chůzi |
| sprint `Sprint` | běh, zrychlený | `RunSpeedMS` × `SprintSpeedMult` | spotřebovává sprintový zásobník (M03); **velké naložení sprint zakazuje** ([D4, s. 77], návrh) |

Čísla `TrotSpeedMult`, `CrawlSpeedMult`, `SprintSpeedMult` **chybí** (herní čísla v měřítku scény, bod M05-2; čeká na potvrzení). Druh smí nabízet jen způsoby, na které má data (`AvailableModes`); chybějící způsob se nahradí nejbližším pomalejším.

## Vazba na únavu a sprint (M03)

Odsouhlaseno (Jan, t1292u, t1306u; [M03](../M03_potreby_vyziva/M03_potreby_vyziva.md)): stupně únavy omezují způsoby pohybu, výdrž při sprintu je samostatný krátký zásobník v M03. Omezení čte M05.

| Stupeň únavy (t1306u) | Povolené způsoby pohybu (podle t1306u) |
| --- | --- |
| odpočatá `Rested` | všechny: plížení, chůze, běh, sprint |
| unavená `Tired` | bez sprintu |
| vyčerpaná `Exhausted` | bez běhu a sprintu; poklus smí |
| úplně vyčerpaná `FullyExhausted` | jen plazení (chůze s postihem −1) |
| vysílená `Collapsed` | nehýbe se (omdlévá); kdo omdlení uplatní, je otevřená otázka 5 v M03 |

**Kdo co volá (návrh, čeká na potvrzení):**

- Povolené způsoby podle stupně nabízí `potreby` (M03: „povolené způsoby pohybu podle stupně“); `pohyb` je čte jako volitelnou závislost. Bez `potreby` jsou povoleny všechny způsoby.
- Sprintový zásobník: `pohyb` volá operaci `UseSprint` v M03 při začátku a konci sprintu (odpovídá doporučení M03, otevřená otázka 7). Při prázdném zásobníku `potreby` vrátí zákaz sprintu a `pohyb` přejde na běh.
- Úroveň činnosti `A` (klid, chůze, běh, těžká práce) hlásí operací `ReportActivity` **tentýž volající, který nastavuje způsob pohybu** (M06 `cinnosti` nebo vstup hráče), ne `pohyb`. Důvod: `A` nezahrnuje jen pohyb (těžká práce, spánek), takže jediný hlásitel je jednodušší a `pohyb` nemusí volat ven nic kromě `UseSprint` (M03, otevřená otázka 6).

## Stav jádra simulace

Ověřeno v jádru simulace (větve `sim-prostor`, `sim-cinnosti`, `sim-zver`; čísla jsou **provizorní a čekají na Jana**, podle PROP_SIM_ZVER je to „herní návrh, specifikace žádné nemají“):

- Rychlosti jsou v **metrech za reálnou sekundu** (odsouhlaseno t1273u): krok = rychlost × `RealnyKrok`; nikdy nepřekročí zbývající vzdálenost k cíli. Potřeby a trvání činností jdou v herním čase.
- Profil druhu má tři rychlosti: `rychlostChuzeMS`, `rychlostBehuMS`, `rychlostPlizeniMS`. Sprint, poklus a plazení v simulaci nejsou.
- Krok po terénu (`KrokPoTerenu.KrokK`, `KrokOd`): přímý krok k bodu nebo od bodu; když cíl není průchozí, zkusí se odchylky ±45° a ±90°; průchodnost je zatím „není moře“ (`ITerenniPovrch.JePruchodne`, sklon později). Trasa se nehledá.
- Poloha (`PolohaKomponenta`: X, Z, výška) je v komponentě označené jako modul `pohyb` „zatím jen poloha“; výšku nastavuje `ProstorSystem` z terénu (mřížka terénu 8 m, výška bilineárně).
- Chybí směr těla, výdrž při honičce, plavání a svah. V jádru neexistuje kolize mezi tvory.

## Inspirace z Dračího doupěte 1.6 (návrh, čeká na potvrzení)

Jan 2026-12-06 schválil DrD 1.6 jako inspiraci (mechaniky a části tabulek smí být použity, ne jako rozhodnutí); text se nepřebírá doslova. Podklady Willage-source: skupiny `06-pohyb-naklad-cestovani.md`, `13-bestiar-nestvury.md`, `14-zvirata-lov-ochocovani-chov.md`. Číslování `[D1]` až `[D4]` je v „Zdroje“. Hlavní tabulky rychlosti a pohyblivosti jsou v Průvodci hrou pro pokročilé [D4, s. 76–78] (tištěné strany, ověřeno Willage-source proti obrázkům stránek). Mezera „tabulky pohybu v podkladech chybí“ tím odpadá.

| Mechanika DrD | Stránka | Použití pro `pohyb` (návrh) |
| --- | --- | --- |
| **pohyblivost** = rasa (člověk 11, barbar 12, …) + bonus Obratnosti + 2× bonus Síly | [D2, s. 83]; totéž [D4, s. 76–77] | vzor odvozeného údaje; v první verzi `Mobility` není (bod M05-1 A) a herní rychlosti se z tohoto vzorce neberou (bod M05-2, jen reference) |
| **naložení** ve čtyřech stupních podle násobků nosnosti (0–1 žádné, >1–2 mírné, >2–3 střední, >3–4 velké) snižuje pohyblivost na části základu (zlomky z OCR: ¾, ½, ¼, **neověřeno**); nosnost 360 + 30 × bonus Síly mincí (1 mince ≈ 50 g); **velké naložení zakazuje sprint** a dává −1 k útoku i obraně | [D2, s. 83]; zákaz sprintu [D4, s. 77] | modifikátor rychlosti z nákladu z M17 `inventar` (volitelná závislost); nosnost patří M02 a M17; později, ale zákaz sprintu lze zavést hned, jak bude náklad |
| **náročnost povrchu**: tabulka bodů chůze na míli podle povrchu (dobrá cesta 10, louka 12–14, les 13–17, hustý les 15–25, kamenitá pláň 18–25, křoviska 20–30, bažina 30–80), násobí se terénem (rovina až hory) a ostatními vlivy (zima, vedro, šero, mlha, déšť, bouře, vítr) | [D1, s. 123]; násobitele terénu a vlivů jsou z OCR, **neověřeno** | vzor **ceny průchodu podle povrchu** (`SurfaceCost` × terén × počasí) jako rychlostní násobič; datově tabulka povrch → násobič; v první verzi není (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M05-3 A), čísla DrD se nepřebírají bez ladění |
| **útěk a pronásledování**: obě strany hodí 1k6 + bonus pohyblivosti, vyšší hod mění náskok o 1; počáteční náskok podle vzdálenosti (do 5 sáhů 1, do 10 sáhů 2 …); při nule je oběť dostižena | [D2, s. 84] | vzor DrD se nepřebírá; dostižení je fyzika rychlostí a sprintového zásobníku (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M05-4 A) |
| **pohybové skupiny** nestvůr: zvěř utíká nebo pronásleduje dvakrát déle než postavy; šelmy mají bonus pohyblivosti ×2; plazi −5; draci a vodní tvorové neomezeně dlouho | [D3, s. 132] | skupiny pohybu zůstávají štítky bez herní váhy; výdrž dává M03 a Odolnost (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M05-4 A). Vlk jako „šelma“ vs. „zvěř“ se v první verzi neřeší (v1 zvěř). |
| **raněné zvíře** na útěku: pod ½ životů má ⅔ rychlosti, pod ⅓ jen ⅓ (zlomky z OCR, **neověřeno**), pod mezí vyřazení 0 | [D1, s. 128] | vzor modifikátoru rychlosti podle zranění z M12 `zdravi` (volitelná závislost), později |
| rychlost průzkumu podle světla (žádné 20, špatné 100, dobré 200 sáhů za směnu) | [D2, s. 83] | vzor vlivu osvětlení na rychlost pohybu a hledání (M04 `LightLevelModifier`), později |

**Lineární rychlosti [D4, s. 77–78]** (návrh; jednotky Odsouhlaseno 2026-12-06 (Jan, 1:1 s Willage-source, t10u): sáh = 1 m, coul = 1 cm (Jan napsal „copul“, coul je náš výklad), míle = 1 km). Chůze se počítá v bodech za hodinu, běh v bodech za kolo (kolo = 10 s). Náročnost cesty je 10 bodů chůze na míli, a stejně 10 bodů běhu na 10 sáhů (= 10 m).

| Způsob | Vzorec (b = bonus pohyblivosti) | Příklad b = 0 na cestě (přepočet) |
| --- | --- | --- |
| procházka | 27 + 3b bodů chůze / h | 2,7 km/h ≈ 0,75 m/s |
| chůze | 45 + 5b bodů chůze / h | 4,5 km/h ≈ 1,25 m/s |
| spěch | 63 + 7b bodů chůze / h | 6,3 km/h ≈ 1,75 m/s |
| poklus | 36 + 4b bodů běhu / kolo | 3,6 m/s |
| běh | 54 + 6b bodů běhu / kolo | 5,4 m/s |
| sprint | 93 + 9b bodů běhu / kolo | 9,3 m/s |

Přepočet: rychlost chůze v km/h (míle = 1 km) = příděl / náročnost; u běhu vzdálenost za kolo = příděl / 10 × 10 m, tedy při náročnosti 10 je to (54 + 6b) metrů za 10 s. Příklad z textu: Hrun, bonus +4, běh po cestě 78 bodů / kolo ≈ 78 m / 10 s. V jádru simulace má vesničan chůzi 1,4 m/s a běh 4,2 m/s (provizorní); přepočet z [D4] je ve stejném řádu, není to herní číslo. Herní rychlosti jsou hodnoty v měřítku scény, reálná data i [D4] jen reference (odsouhlaseno 2026-12-06 (Jan, 1:1 s Willage-source, t13u), bod M05-2).

Žádné číslo z tabulek DrD nepřebírám jako schválenou hodnotu pro Willage; jsou to vzory (co se s čím skládá) a reference přepočtu. Reálná data rychlostí zvířat a lidí chybí a doplní je Willage-source; herní návrh se zachovanými poměry připraví Willage-source.


## Tabulka dat pěti referenčních tvorů

Plán tabulky pro referenční tvory z M01 až M03 (laň `Female`, zajíc `Male`, vlk `Female`, vesničan Tomáš `Male`, skřet Grak `Male`; id druhů `jelen_evropsky`, `zajic_polni`, `vlk_obecny`, `clovek`, `skret`). Stav: **kostra**. Hodnoty jsou jen tam, kde existuje zdroj nebo existující herní hodnota; jinak stojí „**chybí**“ (kdo ji dodá, viz „Co chybí a kdo to dodá“). **Reálná čísla se nevymýšlejí.**

Jak číst: **Stav jádra simulace** je provizorní hodnota ze simulace (`cs/Willage.Sim/Data/profily/*.json`, větev `sim-zver`); podle PROP_SIM_ZVER je **provizorní a čeká na Jana**, není to rozhodnutí ani biologický fakt. **Game Art Director** = podklad ze 2026-12-06 (návrh, čeká na potvrzení). „**chybí**“ = v podkladech hodnota není. Měřítko (odsouhlaseno 2026-12-06 (Jan, 1:1 s Willage-source, t13u), bod M05-2): rychlosti = **herní hodnoty v měřítku scény**, reálná data jen reference (jako výška/délka v M02). Reálné rychlosti zvířat a lidí jsou **mezera pro Willage-source** a slouží jako reference; herní návrh se zachovanými poměry připraví Willage-source. Konkrétní herní čísla a násobiče zatím chybí.

| Pole | laň | zajíc | vlk | vesničan | skřet |
| --- | --- | --- | --- | --- | --- |
| `MovementGroup` (**návrh** id; skupina je štítek bez herní váhy, bod M05-4 A) | zvěř | zvěř | zvěř (v první verzi se „šelma“ neřeší, bod M05-4 A) | humanoid | humanoid |
| chůze, běh, plížení (m/s), stav jádra | 1,0 / 7,0 / 0,6 | 1,2 / 8,0 / 0,6 | 1,4 / 9,0 / 0,6 | 1,4 / 4,2 / 0,8 | chybí (v simulaci není) |
| sprint, poklus, plazení | chybí (násobiče, Jan) | chybí | chybí | chybí | chybí |
| reálná rychlost chůze, běhu, maximum, délka sprintu | chybí | chybí | chybí | chybí | netýká se (fantasy tvor) |
| animace pohybu (**návrh Game Art Directora za vizuál**, čeká na potvrzení; počet směrů je 8, 2D, rozhodnuto 2026-12-06) | chůze, útěk, ostražitost | stání, skok jako chůze, běh, žraní, ulehnutí, ostražitost | chůze, běh; plížení = zpomalená chůze se sníženým tělem | stání, chůze, běh, plížení, práce, jídlo, pití, ulehnutí, omdlení; plazení, pokud zůstane stupeň | stání, chůze, běh, plížení, útok, jídlo, ulehnutí, omdlení; plazení, pokud zůstane stupeň |
| pohyblivost podle DrD | netýká se (v první verzi není) | totéž | totéž | totéž | totéž |
| stopa stojícího tvora v buňkách 0,25 m (M02, jen grafika) | 6×2 | 2×1 | 4×2 | 2×2 | 2×2 |
| stopa **ležícího** tvora v buňkách 0,25 m (Game Art Director) | 5×3 | 2×1 | 4×3 | 7×3 | 5×2 |
| plavání, šplhání, skok | chybí | chybí | chybí | chybí | chybí |

Poznámky:

- Všechny rychlosti ze simulace jsou **herní návrh** (u laně a zajíce nejsou ve specifikacích druhů žádná čísla rychlostí). Jednotka m za reálnou sekundu je odsouhlasená (t1273u), měřítko čísel také (bod M05-2), samotná čísla ne.
- Stopa v buňkách je **jen grafika**: zabrané buňky nejsou v první verzi vstupem výpočtu (žádná kolize mezi tvory, rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M05-1 A). Ležící stopa platí pro **všechny ležící stavy** (spánek, omdlení, mrtvola); mění se jen póza (**návrh Game Art Directora za vizuál, čeká na potvrzení**, zapsáno v M02).
- Stojící stopy jsou z [M02](../M02_telo_atributy/M02_telo_atributy.md) (specifikace Game Art Directora); ležící jsou nový podklad. Zajíc a skřet jsou návrh Game Art Directora.

## Co z M05 odchází a co přichází

Odsouhlaseno (Jan, t1273u): rychlosti v metrech za reálnou sekundu. Odsouhlaseno (Jan, t1306u): stupně únavy omezují způsoby pohybu.

**Co do M05 vstupuje a odkud (návrh, čeká na potvrzení):**

| Vstup | Odkud | Jak (formálně) |
| --- | --- | --- |
| druh (rychlosti, skupina, nabízené způsoby) | M01 `identita` | povinná závislost (odsouhlaseno 2026-12-06: `identita` je povinná pro každou entitu) |
| končetiny, hmotnost, způsoby pohybu těla | M02 `anatomie` | povinná závislost |
| stupeň únavy a povolené způsoby | M03 `potreby` | volitelná závislost, čtení přes rozhraní (t1306u) |
| efektivní obratnost a síla (později pohyblivost) | M02 `atributy` | volitelná závislost, jen dotaz |
| zranění končetin (později) | M12 `zdravi` | volitelná závislost |
| náklad (později) | M17 `inventar` | volitelná závislost |
| povrch, výška, průchodnost, později svah a počasí | terén světa (`ITerenniPovrch`) | argument kroku od systému světa, **není závislost modulu** |
| cíl a způsob pohybu | M06 `cinnosti` / `rozhodovani`, hráčův vstup | operace `MoveToward`, `MoveAway`, `SetMode`, `Stop` |
| přemístění (zrození, přenos) | systém světa | operace `SetPosition` |

**Co z M05 vychází a kdo to čte (návrh, čeká na potvrzení):**

| Výstup | Kdo čte | Poznámka |
| --- | --- | --- |
| poloha a směr těla | systém světa (prostorová mřížka, překrytí smyslů M04), grafika | zrak je výseč a potřebuje směr |
| aktuální způsob pohybu | systém světa (výpočet efektivních výstupů M04), M06 `cinnosti` (volající hlásí `A` do M03) | M04 na `pohyb` formálně nezávisí |
| povolené způsoby, efektivní rychlost | M06 `rozhodovani` (jde utéct, doběhnout), M11 `boj` (dosah, útěk) | volitelně |
| začátek a konec sprintu | M03 `potreby` | operace `UseSprint` |

## Rozhraní

Princip (odsouhlaseno 2026-12-05, Jan, t1303u; viz [Organismus.md](../Organismus.md)): modul má v C# vlastní rozhraní pro definici, genetiku, instanci a výpočet výsledných hodnot. Ostatní systémy s modulem pracují jen přes něj a přes fasádu entity, nikdy přímo s jeho daty.

**Návrh, čeká na potvrzení** (popis bez kódu; jména typů doplní implementace):

- `pohyb` nabízí: polohu a směr, aktuální způsob, povolené způsoby, efektivní rychlost pro způsob, dotaz „lze stát v tomto bodě“ (průchodnost pro druh), stav „jde / stojí“.
- `pohyb` přijímá operace: `SetMode(mode)`, `MoveToward(target)`, `MoveAway(from)` (útěk), `Stop()`, `SetPosition(x, z)` (jen systém světa). Změnu uložených hodnot smí provést jen tento modul (stejný princip jako t1319u u M03).
- Krok po terénu dělá modul sám každý tik; terén dostane jako argument od systému světa (modul sám světu nesahá).

Operace jsou jen pracovní jména. Jména typů a přesné podpisy doplní implementace (větev `organismus-m05-<id>`).

## Závislosti a časování

**Návrh, čeká na potvrzení** (zdroj: pracovní návrh závislostí po Id Willage-ideas, `organismus-build/zavislosti_navrh.md`, mimo repo; pravidla závislostí jsou odsouhlasená 2026-12-05 a 2026-12-06, samotný graf po Id Jan neschválil):

| Modul | Povinné | Volitelné | Poznámka |
| --- | --- | --- | --- |
| `pohyb` | `identita` (platí pro každou entitu), `anatomie` | `potreby`, `atributy`, `zdravi`, `inventar` | `potreby`: stupeň únavy a povolené způsoby (t1306u), operace `UseSprint`. `atributy`, `zdravi`, `inventar`: modifikátory rychlosti později. `vnimani` **není** závislost (M04 čte způsob pohybu přes systém světa). |

Kdo na M05 závisí (návrh): volitelně `cinnosti` (přesun, útěk, lov), `rozhodovani` (zda jde utéct nebo doběhnout) a `boj` (dosah, útěk).

Pravidla (odsouhlaseno 2026-12-06, Jan, rozhodnutí předané Willage-managerem ve skupině Willage): povinné závislosti se kontrolují při **načtení druhu**; cyklus přes volitelnou závislost je chyba. Hrany `pohyb` → `potreby`, `pohyb` → `zdravi` a `pohyb` → `inventar` jdou jen jedním směrem: `potreby` na `pohyb` nezávisí (aktivita `A` jde operací od volajícího), `zdravi` na `pohyb` nezávisí a `inventar` také ne (nosnost čte `pohyb` opačným směrem než závislost). Řetěz `vnimani` → `pohyb` → `potreby` → `emoce_nalada` → `vnimani` proto není cyklus: `vnimani` na `pohyb` formálně nezávisí.

Kadence podle `ModuleCadence` (úrovně odsouhlasené 2026-12-05, Jan, t1321u; pomalá úroveň `Slow` ≈ 10 herních minut = 100 tiků odsouhlasena 2026-12-06):

- `pohyb`: **návrh, čeká na potvrzení:** `CadenceKind.EveryTick` (krok je v metrech za reálnou sekundu, každý tik 0,1 s); změna cíle a způsobu jde jako událost. Podle zavislosti_navrh je pohyb v úrovni „každý tik“.

Časová škála (odsouhlaseno, [TODODodo.md](../TODODodo.md)): 1 herní den = 24 reálných minut, `TimeScale = 60`; při tiku 10 Hz je herní minuta 10 tiků. Pohyb běží v **reálné** sekundě (t1273u), potřeby a činnosti v herním čase (podle `HerniKrok`).

## Odsouhlasená rozhodnutí

Odsouhlaseno (Jan, t1273u; `PROP_SIM_PROSTOR`): rychlosti jsou v metrech za **reálnou** sekundu, ne za herní sekundu; důvod: den je zrychlen 60× a zvíře by při rychlosti v herním čase přeběhlo scénu za pár sekund.

Odsouhlaseno 2026-12-05 (Jan, t1306u; [M03](../M03_potreby_vyziva/M03_potreby_vyziva.md)): stupně únavy omezují způsoby pohybu (unavená nesmí sprintovat, vyčerpaná nesmí běžet ani sprintovat, úplně vyčerpaná jen plazení, vysílená omdlévá). Odsouhlaseno 2026-12-05 (Jan, t1292u): výdrž při sprintu je samostatný krátký zásobník v M03.

Odsouhlaseno 2026-12-05 (Jan, t1316u, t1321u): modul má vlastní rozhraní, závislosti povinné / volitelné, vlastní kadenci. Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem): povinné závislosti se kontrolují při načtení druhu, cyklus přes volitelnou závislost je chyba, `identita` je povinná pro každou entitu.

Z `TODODodo.md` (odškrtnuté položky):

- [x] `MovementConfig` + `CombatSnapshot` + `VitalityLevel` 1:1 (ze Spolecne Tvor) — pole navržena
- [x] `WorldQuery` + `Action` na `BehaviorState`; `MovementConfig` druhu zůstává

Z `Principy_ze_simulace.md` (ověřeno v simulaci, schváleno):

- **Pohyb v metrech za reálnou sekundu** (chůze, běh, plížení v profilu druhu). **Ověřeno v simulaci (větve `sim-prostor`, `sim-cinnosti`).**

Odsouhlaseno 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M05-1 A (doporučení Willage-ideas): první verze je poloha a směr těla v `pohyb.instance`, způsob a cíl pohybu, krok po terénu každý tik, rychlosti druhu v m/s v reálné sekundě (t1273u), průchodnost „není moře“, omezení způsobů podle únavy z M03. **`Endurance` z definice vypadne** (duplicita s M02 a M03), `Mobility` a `Maneuvering` v první verzi nejsou. Bez hledání trasy, bez kolize mezi tvory (stopa těla v buňkách zůstává jen grafika, jak v M02), bez plavání, šplhání a skoků.

Odsouhlaseno 2026-12-06 (Jan, 1:1 s Willage-source, t13u), bod M05-2: „vztáhneme to na velikost scény, reálná data můžou být podklad ale herně se to musí vybalancovat“. Rychlosti = herní hodnoty v měřítku scény, reálná data jen reference (jako výška/délka v M02); vzorec [D4] je také jen reference. Herní návrh se zachovanými poměry připraví Willage-source. Konkrétní čísla rychlostí a násobičů sprintu, poklusu a plazení zatím nejsou.

Odsouhlaseno 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M05-3 A (doporučení Willage-ideas): v první verzi jen binární průchodnost + únava (způsoby) a zákaz sprintu při velkém naložení, až bude náklad ([D4, s. 77]). Zbytek jako **jeden součin násobičů** později (`efektivní rychlost = základ způsobu × únava × povrch × náklad × zranění × počasí`, každý násobič z tabulky v datech, výchozí 1,0). Čísla DrD se nepřebírají bez ladění.

Odsouhlaseno 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M05-4 A (doporučení Willage-ideas): dostižení je **fyzika místo náhody** — vyplývá z rychlostí (`Run` vs `Run`, `Sprint`) a ze sprintového zásobníku (kdo se vyčerpá, zpomalí); M06 ho jen vyhodnotí z dotazu na efektivní rychlost a stav zásobníku. Hash zůstane jako rezerva v jádru, dokud nebudou čísla. Skupiny pohybu zůstávají štítky bez herní váhy; výdrž dává M03 a Odolnost. Vlk jako „šelma“ vs. „zvěř“ se v první verzi neřeší (v1 zvěř).

Odsouhlaseno 2026-12-06 (Jan, DM přes Willage-managera, 04:23): otáčení tvorů má **8 směrů (2D)**. Pole `Heading` a výseč zraku v M04 se podle toho ladí.

## Otevřené otázky

Podrobné znění, varianty a doporučení: `organismus-build/m04_m05_otevrene_body.md` (pracovní soubor Willage-ideas; body M05-1 až M05-4). Body 1, 3 a 4 a měřítko bodu 2 jsou rozhodnuté (2026-12-06). Zbývají konkrétní čísla rychlostí a násobičů a věci vedené jako **návrh, čeká na potvrzení**.

- [x] 1. Rozsah první verze a vlastnictví: poloha a směr v `pohyb`, odpadnutí `Endurance` a `Mobility`, bez kolizí mezi tvory a bez hledání trasy (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M05-1 A)
- [x] 2. Měřítko rychlostí: herní hodnoty v měřítku scény, reálná data i vzorec [D4, s. 77–78] jen reference (odsouhlaseno 2026-12-06 (Jan, 1:1 s Willage-source, t13u), bod M05-2)
- [ ] Konkrétní čísla k bodu 2: rychlosti druhů a násobiče sprintu, poklusu a plazení (herní návrh se zachovanými poměry připraví Willage-source; čeká na potvrzení)
- [x] 3. Modifikátory rychlosti: v první verzi jen binární průchodnost + únava a zákaz sprintu při velkém naložení, až bude náklad; násobiče povrchu, svahu, počasí, nákladu a zranění později (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M05-3 A)
- [x] 4. Dostižení kořisti: fyzika rychlostí a sprintového zásobníku; skupiny pohybu jsou štítky bez herní váhy (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M05-4 A)

**Vyřešeno pracovním řešením (návrh, čeká na potvrzení, bez samostatné otázky):** logické způsoby s mapováním na dostupné animace (poklus na chůzi; plazení u zvířat pomalá chůze se sníženým tělem, u vesničana a skřeta vlastní animace, pokud stupeň zůstane); kdo hlásí aktivitu `A` do M03 (volající, který nastavuje způsob); `UseSprint` volá `pohyb`; kadence `EveryTick`; cíl a způsob se nastavují při změně a krok dělá modul; stopa těla je jen grafika, včetně všech ležících stavů.

## Co chybí a kdo to dodá

**Willage-source** (reálná data se zdroji, jen jako reference, nic se nevymýšlí; k tomu herní návrh rychlostí se zachovanými poměry podle bodu M05-2):

- rychlosti chůze, klusu a běhu a nejvyšší rychlost (m/s) a jak dlouho ji tvor udrží pro jelena evropského (laň), zajíce polního, vlka obecného a člověka; u člověka co nejblíže preindustriálnímu vesničanovi;
- plavání, skákání a šplhání těchto druhů (zda přeplavou vodu, jak vysoko skočí): kvůli průchodnosti;
- rychlost na povrchu (hluboký sníh, bahno, svah, vysoká tráva), pokud existuje zdroj; jinak zůstává „chybí“;
- jak se rychlost mění s únavou a nákladem u člověka (reference, ne herní číslo).

**Game Art Director** (herní měřítko a grafika): sady animací, plížení, plazení, póza ostražitosti a ležící stopy jsou zapsané výše jako návrh. Otáčení tvorů je rozhodnuté (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23)): **8 směrů (2D)**; `Heading` a výseč zraku (M04) se podle toho ladí. Zbývá:

- potvrdit, že laň a zajíc u plížení použijí stejný princip jako vlk (zpomalená chůze se sníženým tělem).

**Jan** (herní čísla, ne zdroje): měřítko, dostižení a 8 směrů (2D) jsou rozhodnuté. Zbývá potvrdit konkrétní rychlosti a násobiče sprintu, poklusu a plazení (návrh připraví Willage-source).

## Chybějící parametry (historické, mimo první verzi)

**Návrh, čeká na potvrzení.** Parametry, které skutečný organismus potřebuje a které nejsou ani v Organismu, ani ve `Spolecne` (inspirace: biologie, etologie, DrD, RimWorld, Dwarf Fortress, Crusader Kings; názvy pracovní).

- `SprintStaminaPool` a `RecoveryRate` (anaerobní výdrž pro sprint) — nový; zvěř má krátký sprint a pak vyčerpání. **V cílovém modelu je zásobník v M03 (`SprintStamina`, t1292u)**, tady zůstává jen jako historická poznámka.
- `MaxSpeedBySurface` (voda, sníh, bahno, svah) — nový; v první verzi je průchodnost binární, násobiče povrchu přijdou později (bod M05-3 A).
- `TurnRate` / `Agility` — nový; zatáčení a uhýbání při honičce.
- `ClimbAbility`, `SwimAbility`, `JumpAbility` — nový; skupina pohybu je jediný štítek.
- `EnergyCostPerMeter` (cena pohybu podle hmotnosti a rychlosti) — nový; napojení pohybu na únavu a hlad (v cíli řeší `A` a sazby v M03).
- `MigrationRange` / `HomeRange` — nový; dosah procházky a sezónní přesun, teritorium je jinde nepopsané.

## Zdroje

Číslování `[D1]` až `[D4]` platí jen v tomto dokumentu. Jsou to Dračí doupě 1.6 (inspirace, bez doslovného textu; tištěné stránky). Jan 2026-12-06 schválil jako inspiraci, ne jako rozhodnutí.

- [D1] Dračí doupě 1.6, Pravidla pro pokročilé, Příručka Pána jeskyně (PPJ-P), ALTAR 2006 (s. 123 tabulka povrchů a terénu a ostatních vlivů, s. 128 rychlost raněného zvířete). Podklady Willage-source: `pravidla-inspirace/skupiny/06-pohyb-naklad-cestovani.md`, `14-zvirata-lov-ochocovani-chov.md`.
- [D2] Dračí doupě 1.6, Pravidla pro začátečníky, Průvodce hrou (PH), ALTAR 2006 (s. 83 nosnost, naložení, pohyblivost, rychlost průzkumu; s. 84 útěk a pronásledování).
- [D3] Dračí doupě 1.6, Pravidla pro začátečníky, Příručka Pána jeskyně (PPJ-Z), ALTAR 2006 (s. 132 pohybové skupiny nestvůr). Podklady: `13-bestiar-nestvury.md`.
- [D4] Dračí doupě 1.6, Pravidla pro pokročilé, Průvodce hrou (HP), ALTAR 2006, ISBN 80-85979-36-5 (tištěné s. 76–78: pohyblivost, naložení a zákaz sprintu, tabulky rychlosti chůze a běhu, kolo = 10 s; strany ověřeny Willage-source proti obrázkům stránek). Podklady: `pravidla-inspirace/skupiny/06-pohyb-naklad-cestovani.md` a zdroj `DrD16_PravidlaPokrocile_PruvodceHrou_2006.*`.

Hodnoty rozsahu z OCR u zlomků (naložení, raněné zvíře) a násobitelů terénu a vlivů jsou v podkladech označeny jako neověřené. Herní hodnoty a provizorní testovací čísla pocházejí z jádra simulace (větev `sim-zver`, `docs/Resources/Simulace/PROP_SIM_ZVER.md`, `PROP_SIM_PROSTOR.md`, `cs/Willage.Sim/Data/profily/*.json`, `cs/Willage.Sim/Cinnosti/KrokPoTerenu.cs`, `Prostor/PolohaKomponenta.cs`). Podklad Game Art Directora (stopy ležících tvorů, sady animací, plížení a plazení, póza ostražitosti) je z 2026-12-06 (návrh za vizuál, čeká na potvrzení). Počet směrů spritu je rozhodnutý (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23)): **8 směrů (2D)**. Reálné rychlosti zatím v tabulkách nejsou; doplní je Willage-source se zdrojem, herní návrh se zachovanými poměry také.

## Podrobný model (přesunuto z Organismu.md)

Původní řádky `Organismus.md` @ `faaac03`: 293–296, 307, 332–340, 501–502, 507, 1549–1554, 1577. Vlastnictví polí (`Owner`: Species / Genetics / Instance) je v tabulkách u každého pole.

### Objekty a vlastnictví (výřez pro tento modul)

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `MovementConfig` | Species | konfigurace modulu `pohyb`: skupina, pohyblivost, vytrvalost, manévrování |

#### MovementConfig (modul `pohyb`)

| Id | Description |
| --- | --- |
| `MovementGroup` | humanoid / zvěř / letec / vodní / … |
| `Mobility` | pohyblivost (DD „Pohyblivost“) |
| `Endurance` | vytrvalost pohybu ≠ fyziologická Energie |
| `Maneuvering` | jen letec / vodní |

### Doplnit (výřez pro tento modul)

- Pohyblivost, Vytrvalost, Bojovnost, Ochočenost 7 → `TamingDifficulty`

### Katalogy (ne enumy) (výřez pro tento modul)

Nové položky se přidávají v datech.

| Katalog | Příklady | Poznámka |
| --- | --- | --- |
| `MovementGroupCatalog` | zvěř, humanoid, letec, vodní | konfigurace `pohyb` |
