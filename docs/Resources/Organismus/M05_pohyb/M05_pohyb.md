# M05 Pohyb — `pohyb`

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). Přepracováno do stejné struktury jako [M01](../M01_identita/M01_identita.md), [M02](../M02_telo_atributy/M02_telo_atributy.md) a [M03](../M03_potreby_vyziva/M03_potreby_vyziva.md) dne 2026-12-06 (Willage-ideas, větev `organismus-m04-m05-docs`). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`). Kód: identifikátory anglicky, popisy a XML dokumentace česky. Starý podrobný model je dole jako historický.

## Účel

Kde entita je a jak se přesouvá: poloha a směr těla, **způsoby pohybu** (plížení, chůze, běh, sprint) a jejich rychlosti, krok po terénu s kontrolou průchodnosti a útěk. Modul **nehledá trasu** (pathfinding není, M06 uvádí „trasu nepočítáme“); jde přímo k cíli s obcházením překážek. Modul **nevybírá**, kam a proč se jde: to dělá M06 `rozhodovani` / `cinnosti` (nebo vstup hráče); `pohyb` záměr provádí.

První verze je **rozhodnutá** (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M05-1 A): poloha a směr těla v `pohyb.instance`, způsob a cíl pohybu, krok po terénu každý tik, rychlosti druhu v metrech za reálnou sekundu (odsouhlaseno t1273u), průchodnost z terénu světa (zatím jen „není moře“), omezení způsobů podle únavy z M03; `Endurance` z definice odpadá. **`Maneuvering` v první verzi není.** Bez hledání trasy, bez kolizí mezi tvory (stopa těla v buňkách zůstává jen grafika), bez plavání, šplhání a skoků. Modifikátory povrchu, svahu, počasí, nákladu a zranění v první verzi nejsou (bod M05-3 A), kromě zákazu sprintu při velkém naložení, až bude náklad.

Rozhodnuto 2026-12-06, 17:33 Europe/Prague (Jan): **pohyblivost se zavádí teď** jako individuální násobič všech rychlostí jedince. Toto rozhodnutí **nahrazuje** z M05-1 A větu, že `Mobility` v první verzi není, a z M05-2 výklad, že herní rychlosti se z atributů nepočítají. Tabulkové rychlosti druhu zůstávají platné **pro průměrného jedince druhu** (násobič *k* = 1). Vzorec, pracovní hodnoty a místo aplikace jsou v sekci „Pohyblivost jedince“.

## Povinnost modulu

- `pohyb`: **potvrzeno jako pracovní řešení (Jan 2026-12-06 06:53):** povinný pro tvory, kteří se přesouvají (všechny první entity: laň, zajíc, vlk, vesničan; v `Organismus.md` je ve sloupci „První“ **ano**). Entita bez pohybu (příklad: kámen, strom) ho mít nemusí; moduly, které ho vyžadují, by se pak neskládaly. Pro `cinnosti` je `pohyb` **volitelná** závislost (činnosti, které se bez pohybu obejdou, například spánek).

Pravidlo kontroly povinných závislostí při načtení druhu je odsouhlasené (2026-12-06, Jan, rozhodnutí předané Willage-managerem ve skupině Willage); co přesně je povinné pro tento modul, viz „Závislosti a časování“.

## Definice (druh) — `pohyb.definice`

**Pracovní id jsou potvrzena jako pracovní řešení (Jan 2026-12-06 06:53)** (z podrobného modelu `MovementConfig`, doplněno o rychlosti; jednotky pracovní). Rozsah první verze je rozhodnutý (bod M05-1 A). Měřítko i **herní čísla a násobiče** jsou rozhodnuté (bod M05-2; rozhodnuto 2026-12-06 (Jan, DM 06:21, přes Willage-manager)): herní hodnoty v měřítku scény, reálná data jen reference:

| Pole | Význam | Pracovní id v kódu |
| --- | --- | --- |
| skupina pohybu | štítek z katalogu `MovementGroupCatalog` (zvěř, humanoid, letec, vodní, …); nese jen to, co se ve hře liší mezi skupinami | `MovementGroup` |
| rychlosti způsobů pohybu | m / s v **reálné** sekundě (t1273u): plížení, chůze, běh; dále sprint jako násobek běhu (měřítko t13u, bod M05-2; čísla rozhodnuto 2026-12-06 (Jan, DM 06:21, přes Willage-manager)) | `SneakSpeedMS`, `WalkSpeedMS`, `RunSpeedMS`, `SprintSpeedMult` |
| nabízené způsoby | které způsoby druh má (vlk: chůze a běh; laň: chůze a útěk, což je v logice `Run`), případně doplněné logické způsoby poklus a plazení | `AvailableModes` |
| násobiče logických způsobů | poklus jako násobek chůze; plazení jako násobek plížení (`SneakSpeedMS × CrawlSpeedMult`, pracovní hodnota 0,5; viz „Způsoby pohybu a animace“) | `TrotSpeedMult`, `CrawlSpeedMult` |
| základ pohyblivosti druhu | stupeň, ze kterého se počítá pohyblivost jedince; **pracovní hodnoty**: laň 12, zajíc 13 (Jan, 2026-12-07 13:09 Europe/Prague; dříve návrh Willage-source 25), vlk 15, člověk 11, skřet 9 | `BaseMobility` |
| manévrování | manévrování letce a vodního tvora; **v první verzi není** (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M05-1 A; 17:33 se týká jen pohyblivosti, ne manévrování) | `Maneuvering` |

**Vytrvalost (`Endurance`) z původního `MovementConfig` odpadá** (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M05-1 A): vytrvalost je odsouhlaseně stupeň Odolnosti v M02 (t1306u) a krátkou výdrž při sprintu drží sprintový zásobník v M03 (t1292u, otevřená otázka 7 v M03). Druhá „vytrvalost pohybu“ by byla duplicita; proto není v definici.

Tabulkové rychlosti druhu jsou **ruční hodnoty po druzích** v měřítku scény (odsouhlaseno 2026-12-06 (Jan, 1:1 s Willage-source, t13u), bod M05-2; reálná data a [D4] jen reference) a platí pro **průměrného jedince druhu**. Individuální efektivní rychlost je tabulková rychlost způsobu krát násobič pohyblivosti *k* (rozhodnuto 2026-12-06, 17:33 Europe/Prague (Jan); viz „Pohyblivost jedince“). Rozměry těla, hmotnost a končetiny dodává `anatomie` (M02); rychlosti se na ně neodvozují. Konkrétní čísla a násobiče způsobů jsou v „Tabulce dat“ (rozhodnuto 2026-12-06 (Jan, DM 06:21, přes Willage-manager)).


## Pohyblivost jedince

Rozhodnuto 2026-12-06, 17:33 Europe/Prague (Jan), tři body:

1. Pohyblivost se zavádí **teď** jako násobič rychlostí jedince. Nahrazuje z M05-1 A „v první verzi `Mobility` není“ a z M05-2 výklad, že rychlosti se z atributů nepočítají. `Maneuvering` zůstává mimo první verzi. `Endurance` v definici pohybu zůstává vypuštěné.
2. Sklon je **asi 11 % za bod bonusu**, podle návrhu Willage-source (varianta A). Ve vzorci je to *(b − b_ref) / 9*.
3. ~~**Obratnost zvedá jak rychlost, tak sprintový zásobník.**~~ **Zrušeno Janem 2026-12-06 17:50** – obratnost už je započtená v pohyblivosti (*P*); M03 zůstává beze změny (sprintový zásobník dál používá dnešní vzorec s bonusem Obratnosti, bez nového propojení na *k*).

**Rozhodnutý vzorec** pohyblivosti jedince:

- *P* = základ druhu + 2 × bonus Síly + bonus Obratnosti
- *b* = bonus k hodnotě *P* z tabulky `AttributeBonusTable` (stejná tabulka jako u atributů M02)
- *b_ref* = bonus k pohyblivosti **průměrného jedince druhu** (typické stupně `SpeciesAttributes.Baseline` v M02): *P_ref* = základ druhu + 2 × bonus typické Síly + bonus typické Obratnosti, *b_ref* = `BonusFor`(*P_ref*). Průměrný jedinec má proto *k* = 1 a zůstává na tabulkových rychlostech.
- *k* = clamp(1 + (*b* − *b_ref*) / 9, 0,5, 1,5), aplikovaný **na všechny způsoby** (plazení, plížení, chůze, poklus, běh, sprint). Efektivní rychlost = tabulková rychlost způsobu × *k*.

Bonus Síly a Obratnosti je surový bonus jedince (`IAttributes.GetBonus`), ne efektivní bonus fasády po únavě. Únava v první verzi dál jen omezuje dovolené způsoby (M05-3 A); zpomalení přes efektivní bonusy **není rozhodnuté**.

**Pracovní hodnoty** (návrh Willage-source, ne potvrzené Janem jako konečné číslo; v kódu je drž, označ je jako pracovní):

| Druh | `BaseMobility` | typická Síla / Obratnost (M02, `ReferenceCreatures`) | *P_ref* | *b_ref* |
| --- | ---: | --- | ---: | ---: |
| laň `jelen_evropsky` | 12 | 14 / 15 | 16 | +2 |
| zajíc `zajic_polni` | 13 | 3 / 17 | 8 | −1 |
| vlk `vlk_obecny` | 15 | 12 / 15 | 17 | +3 |
| člověk `clovek` | 11 | 11 / 11 | 11 | 0 |
| skřet `skret` | 9 | 9 / 11 | 7 | −2 |

Sklon 9 a clamp 0,5–1,5 jsou rovněž **pracovní hodnoty**. Bez modulu `atributy` u instance pohybu je *k* = 1 (izolované testy M05). Ve složeném organismu se použije tentýž objekt `IAttributes` jako v sadě.

*P* mimo 1–32 se v kódu M05 před čtením tabulky **ořeže** na 1–32 (`BonusForMobilityDegree`) — **platí, potvrzeno Janem 2026-12-06 20:49 (R-2026-12-06-29); variantou bylo rozšíření tabulky**. Výjimka pro stupně 33–40 v `BonusFor` je provizorium, které zatím není rozhodnuté; Jan potvrdil jen ořez pohyblivosti na 1–32. Četnosti *P* mimo 1–32 viz [ZADANI_KOD_M05.md](ZADANI_KOD_M05.md).

## Genetika (individuální korekce) — `pohyb.genetika`

Zatím prázdný slot (vzorec dědičnosti je odložen). Násobič pohyblivosti *k* z atributů jedince (výše) **není** genetika; individuální korekce z dědičnosti zůstává odložená. **Návrh, čeká na potvrzení:** pozdější genetický násobič rychlosti nad rámec *k*.

## Instance (herní data jedince) — `pohyb.instance`

**Návrh, čeká na potvrzení** (poloha podle stavu jádra simulace `PolohaKomponenta`). Pracovní id jsou potvrzena jako pracovní řešení (Jan 2026-12-06 06:53):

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
| plazení `Crawl` | vesničan a skřet: animace plazení; zvířata: pomalá chůze se sníženým tělem | `SneakSpeedMS` × `CrawlSpeedMult` (nejpomalejší způsob, pod plížením; rozhodnutí Jana 2026-12-06). **Pracovní hodnota** `CrawlSpeedMult` = 0,5; vzorec plazení zůstává, na výsledek i ostatní způsoby se uplatní individuální násobič pohyblivosti *k* (rozhodnuto 2026-12-06, 17:33 Europe/Prague (Jan)). Starší odkaz „chůze s postihem −1“ (t1306u, [D4]) je jen inspirace, ne vzorec v kódu. | jen pokud zůstane stupeň úplně vyčerpaná |
| běh `Run` | běh (laň: útěk) | `RunSpeedMS` | tvory, kteří nemají běh, mají aspoň chůzi |
| sprint `Sprint` | běh, zrychlený | `RunSpeedMS` × `SprintSpeedMult` | spotřebovává sprintový zásobník (M03); **velké naložení sprint zakazuje** ([D4, s. 77], návrh) |

Čísla `TrotSpeedMult`, `CrawlSpeedMult`, `SprintSpeedMult` jsou rozhodnutá (rozhodnuto 2026-12-06 (Jan, DM 06:21, přes Willage-manager), viz „Tabulka dat“). Druh smí nabízet jen způsoby, na které má data (`AvailableModes`); chybějící způsob se nahradí nejbližším pomalejším.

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
- Sprintový zásobník: v implementaci `pohyb` volá existující `IPotreby.BeginSprint` / `EndSprint` (pracovní jméno v tomto dokumentu bylo `UseSprint`). Při prázdném zásobníku `potreby` zakáže sprint a `pohyb` přejde na běh. **`Step` nevolá `IPotreby.Update`** — přepočet potřeb včetně zásobníku sprintu řídí volající (simulace / test), stejně jako u ostatních modulů s oddělenou kadencí.
- Úroveň činnosti `A` (klid, chůze, běh, těžká práce) hlásí operací `ReportActivity` **tentýž volající, který nastavuje způsob pohybu** (M06 `cinnosti` nebo vstup hráče), ne `pohyb`. Důvod: `A` nezahrnuje jen pohyb (těžká práce, spánek), takže jediný hlásitel je jednodušší a `pohyb` volá ven jen `BeginSprint` / `EndSprint`.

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
| **pohyblivost** = rasa (člověk 11, barbar 12, …) + bonus Obratnosti + 2× bonus Síly | [D2, s. 83]; totéž [D4, s. 76–77] | vzor *P* jedince; rozhodnuto 2026-12-06, 17:33 Europe/Prague (Jan): základ druhu + 2 × bonus Síly + bonus Obratnosti, z *P* se bere násobič *k* všech způsobů; tabulkové rychlosti zůstávají pro průměrného jedince (doplňuje M05-1 A a M05-2, viz „Pohyblivost jedince“) |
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

Žádné číslo z tabulek DrD nepřebírám jako schválenou hodnotu pro Willage; jsou to vzory (co se s čím skládá) a reference přepočtu. Reálná data a herní čísla jsou v „Tabulce dat“ (rozhodnuto 2026-12-06 (Jan, DM 06:21, přes Willage-manager)).


## Tabulka dat pěti referenčních tvorů

Referenční tvorové z M01 až M03 (laň `Female`, zajíc `Male`, vlk `Female`, vesničan Tomáš `Male`, skřet Grak `Male`; id druhů `jelen_evropsky`, `zajic_polni`, `vlk_obecny`, `clovek`, `skret`).

### Co je odsouhlaseno

Odsouhlaseno 2026-12-06 (Jan, DM 06:21, přes Willage-manager): platí **celý** herní návrh Willage-source (`mechaniky/organismus-m04-m05-herni-navrh.md`). Pravidla odvození: chůze a plížení = **reálné** (k = 1, kvůli animaci a velikosti těla); běh a sprint = reálné × **k_v = 0,6**, stejně pro všechny včetně člověka a skřeta; sprint vlka je **× 1,6** (10,4 m/s). Jednotka je metr za reálnou sekundu (t1273u).

### Jak číst tabulky

- **Herní hodnota:** rozhodnuté číslo pro první scénu (rozhodnuto 2026-12-06 (Jan, DM 06:21, přes Willage-manager)).
- **Reálná hodnota:** reference se zdrojem z návrhu Willage-source; není herní číslo. Kde zdroj přesného čísla chybí, je to v návrhu **reálný řád** (odhad) a je to tak označené.
- U **skřeta** reálná data neexistují (fantasy tvor). Jeho čísla jsou **herní, bez zdroje** (Jan je potvrdil jako herní bez zdroje). Kde návrh uvádí DrD (b = −2), je to jen inspirace, ne zdroj.
- Pracovní id polí jsou **potvrzena jako pracovní řešení (Jan 2026-12-06 06:53)**.
- „**neověřeno**“ = zdroj je slabý nebo jde o odhad.
- Stav jádra simulace (laň 1,0 / 7,0 / 0,6, zajíc 1,2 / 8,0 / 0,6, vlk 1,4 / 9,0 / 0,6, vesničan 1,4 / 4,2 / 0,8 m/s, skřet chybí) je jen původní provizorium, ne rozhodnuté herní číslo.

### Chůze (`WalkSpeedMS`)

| Tvor (`SpeciesId`) | Herní hodnota | Reálná hodnota (reference) |
| --- | --- | --- |
| laň (`jelen_evropsky`) | 1,4 m/s | meze chůze z Froudeova čísla do 2,3 m/s (dopočet z odhadu výšky kyčle, Alexander & Jayes 1983, abstrakt); jelen na pásu 0,74 až 2,88 m/s (Brockway 1977, **neověřeno**). Přesná rychlost laně **neověřeno** |
| zajíc (`zajic_polni`) | 0,8 m/s | Froude: chůze do 1,1 m/s (dopočet); přesná chůze zajíce **neověřeno** |
| vlk (`vlk_obecny`) | 1,4 m/s | běžný pohyb 8,7 km/h = 2,4 m/s je už klus (Mech 1994, J Mammal 75:741); chůze pod 1,9 m/s (Froude) |
| člověk (`clovek`) | 1,4 m/s | pohodlná chůze muži 20 až 49 let 1,39 až 1,46 m/s (Bohannon 1997, Age Ageing 26:15); DrD 1,25 m/s [D4, s. 77–78] |
| skřet (`skret`) | 1,3 m/s | **chybí** (herní, bez zdroje; DrD b = −2: 0,97 jen inspirace) |

### Plížení (`SneakSpeedMS`)

| Tvor | Herní hodnota | Reálná hodnota (reference) |
| --- | --- | --- |
| laň | 0,6 m/s | **neověřeno**; DrD „potichu“ 2 sáhy za kolo = 0,2 m/s [PH s. 65]; simulace 0,6 až 0,8 |
| zajíc | 0,5 m/s | **neověřeno** (chůze zajíce je už pomalá) |
| vlk | 0,6 m/s | **neověřeno**; stejné odkazy jako u laně |
| člověk | 0,6 m/s | **neověřeno**; DrD 0,2 m/s je pro hru příliš pomalé |
| skřet | 0,6 m/s | **chybí** (herní, bez zdroje) |

### Běh (`RunSpeedMS`)

Běh i sprint mají k_v = 0,6 i u člověka a skřeta.

| Tvor | Herní hodnota | Reálná hodnota (reference) |
| --- | --- | --- |
| laň | 6,0 m/s | reálný řád 10,0 m/s (odhad, odvozen ze sprintu); jeleni prchají 15,6 m/s (56 km/h, Mech, Smith & MacNulty 2015); DrD jelen b = +2: 6,6 |
| zajíc | 8,4 m/s | reálný řád 14,0 m/s (50 km/h; **slabý zdroj**, neověřeno); Garland 1983: špička 20. Toto číslo nejvíc ovlivňuje únik zajíce |
| vlk | 6,5 m/s | reálný řád 10,8 m/s (odhad); obvyklý pohyb 2,4 m/s (Mech 1994); 56 až 64 km/h na několik km (Mech 2015); DrD vlk b = +3: 7,2 |
| člověk | 2,7 m/s | reálný řád 4,5 m/s; vytrvalostní běh 2,3 až 6,5 (Bramble & Lieberman 2004, **neověřeno**); DrD 5,4 |
| skřet | 2,5 m/s | **chybí** (herní, bez zdroje; v návrhu reálný řád 4,2 z DrD b = −2 jen jako inspirace) |

### Sprint (`SprintSpeedMult`, sprint = běh × násobič)

| Tvor | Herní násobič (sprint m/s) | Reálná hodnota (reference) |
| --- | --- | --- |
| laň | × 1,55 (9,3 m/s) | jeleni prchají 15,6 m/s (Mech 2015); Garland 1983: 72 km/h = 20 m/s pro 300 kg (nejspíš wapiti, pro laň neplatí přímo). Reálný řád 15,5 |
| zajíc | × 1,43 (12,0 m/s) | 20 m/s (Garland 1983, tab. I; Williams et al. 2007, J Anat); 70 km/h = 19,4 m/s |
| vlk | × **1,6** (10,4 m/s) | 17,8 m/s (Garland 1983, 64 km/h, 40 kg); 15,6 až 17,8 (Mech 2015) |
| člověk | × 1,7 (4,6 m/s) | rekreační muži 7,27 m/s na 36,6 m (Davis 2011); Bolt 12,42 (Čoh 2018); DrD 9,3. Poměr 0,60 vůči 7,6; DrD násobič sprint/běh 1,72 |
| skřet | × 1,7 (4,3 m/s) | **chybí** (herní, bez zdroje; DrD b = −2: 7,5 jen inspirace) |

Dráha celého sprintu (sprint × zásobník z M03) platí pro **průměrného jedince** (*k* = 1): laň 279 m (30 s), zajíc 216 m (18 s), vlk 416 m (40 s), člověk 101 m (22 s), skřet 69 m (16 s). U silnějšího nebo slabšího jedince se dráha mění s *k*; doba zásobníku se mění jen tehdy, když se změní bonus Obratnosti (vzor M03 beze změny). Reálná dráha honu: laň či srnec 237 m průměr (Acta Theriol 54:207, 2009).

### Poklus (`TrotSpeedMult`) a plazení (`CrawlSpeedMult`)

Hodnota v závorce je výsledná rychlost v m/s u průměrného jedince (poklus = násobič × chůze, plazení = násobič × plížení). `CrawlSpeedMult` = 0,5 je **pracovní hodnota**. Vzorec plazení (`SneakSpeedMS × CrawlSpeedMult`) zůstává; na výsledek i na ostatní způsoby se poté uplatní individuální násobič pohyblivosti *k* (rozhodnuto 2026-12-06, 17:33 Europe/Prague (Jan)).

| Tvor | Herní poklus | Herní plazení | Reálná hodnota (reference) |
| --- | --- | --- | --- |
| laň | × 2,2 (3,1 m/s) | × 0,5 (0,3 m/s) | pásmo klusu z Froudeova čísla (dopočet z odhadu výšky kyčle): laň 2,3 až 5,2 m/s (Alexander & Jayes 1983, abstrakt) |
| zajíc | × 2,25 (1,8 m/s) | × 0,5 (0,25 m/s) | Froude 1,1 až 2,5 m/s |
| vlk | × 1,7 (2,4 m/s) | × 0,5 (0,3 m/s) | Froude 1,9 až 4,3 m/s; vlk 2,4 m/s (Mech 1994) |
| člověk | × 1,45 (2,0 m/s) | × 0,5 (0,3 m/s) | DrD poklus / chůze = 2,88 [D4, s. 77–78]; plazení v DrD je procházka s b − 1, násobič 0,53 [D4, s. 78] (jen reference; herní plazení je polovina plížení, ne chůze) |
| skřet | × 1,4 (1,8 m/s) | × 0,5 (0,3 m/s) | **chybí** (herní, bez zdroje; plazení 0,5 vůči plížení je stejné pravidlo jako u ostatních) |

Poklus je vždy mezi chůzí a během. U člověka a skřeta je těsně pod během, protože k_v zploštil běh. Plazení zvířat je **neověřeno**. Stupeň M03 „úplně vyčerpaná“ se jen plazí.

### Ostatní (zůstává návrh, nebo mimo tato čísla)

| Pole | laň | zajíc | vlk | vesničan | skřet |
| --- | --- | --- | --- | --- | --- |
| `MovementGroup` (**návrh** id; skupina je štítek bez herní váhy, bod M05-4 A) | zvěř | zvěř | zvěř (v první verzi se „šelma“ neřeší, bod M05-4 A) | humanoid | humanoid |
| animace pohybu (**návrh Game Art Directora za vizuál**, čeká na potvrzení; počet směrů je 8, 2D, rozhodnuto 2026-12-06) | chůze, útěk, ostražitost | stání, skok jako chůze, běh, žraní, ulehnutí, ostražitost | chůze, běh; plížení = zpomalená chůze se sníženým tělem | stání, chůze, běh, plížení, práce, jídlo, pití, ulehnutí, omdlení; plazení, pokud zůstane stupeň | stání, chůze, běh, plížení, útok, jídlo, ulehnutí, omdlení; plazení, pokud zůstane stupeň |
| pohyblivost podle DrD | netýká se (v první verzi není) | totéž | totéž | totéž | totéž |
| stopa stojícího tvora v buňkách 0,25 m (M02, jen grafika) | 6×2 | 2×1 | 4×2 | 2×2 | 2×2 |
| stopa **ležícího** tvora v buňkách 0,25 m (Game Art Director) | 5×3 | 2×1 | 4×3 | 7×3 | 5×2 |
| plavání, šplhání, skok | chybí | chybí | chybí | chybí | chybí |

Poznámky:

- Stopa v buňkách je **jen grafika**: zabrané buňky nejsou v první verzi vstupem výpočtu (žádná kolize mezi tvory, rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M05-1 A). Ležící stopa platí pro **všechny ležící stavy** (spánek, omdlení, mrtvola); mění se jen póza (**návrh Game Art Directora za vizuál, čeká na potvrzení**, zapsáno v M02).
- Stojící stopy jsou z [M02](../M02_telo_atributy/M02_telo_atributy.md) (specifikace Game Art Directora); ležící jsou nový podklad. Zajíc a skřet jsou návrh Game Art Directora.
- Fyzika dostižení z těchto čísel vždy skončí dostižením; pravidlo **vzdání honu** patří do [M06](../M06_rozhodovani_cinnosti/M06_rozhodovani_cinnosti.md).

## Co z M05 odchází a co přichází

Odsouhlaseno (Jan, t1273u): rychlosti v metrech za reálnou sekundu. Odsouhlaseno (Jan, t1306u): stupně únavy omezují způsoby pohybu.

**Co do M05 vstupuje a odkud (návrh, čeká na potvrzení):**

| Vstup | Odkud | Jak (formálně) |
| --- | --- | --- |
| druh (rychlosti, skupina, nabízené způsoby) | M01 `identita` | povinná závislost (odsouhlaseno 2026-12-06: `identita` je povinná pro každou entitu) |
| končetiny, hmotnost, způsoby pohybu těla | M02 `anatomie` | povinná závislost |
| stupeň únavy a povolené způsoby | M03 `potreby` | volitelná závislost, čtení přes rozhraní (t1306u) |
| síla a obratnost (pohyblivost jedince, násobič *k*) | M02 `atributy` | volitelná závislost, surový `GetBonus` (ne efektivní bonus po únavě); bez atributů je *k* = 1 |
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

**Potvrzeno jako pracovní řešení (Jan 2026-12-06 06:53)** (zdroj: pracovní návrh závislostí po Id Willage-ideas, `organismus-build/zavislosti_navrh.md`, mimo repo; pravidla závislostí jsou odsouhlasená 2026-12-05 a 2026-12-06):

| Modul | Povinné | Volitelné | Poznámka |
| --- | --- | --- | --- |
| `pohyb` | `identita` (platí pro každou entitu), `anatomie` | `potreby`, `atributy`, `zdravi`, `inventar` | `potreby`: stupeň únavy a povolené způsoby (t1306u), sprint přes `BeginSprint` / `EndSprint`. `atributy`: individuální násobič pohyblivosti *k* (rozhodnuto 2026-12-06, 17:33 Europe/Prague (Jan)). `zdravi`, `inventar`: další modifikátory rychlosti později. `vnimani` **není** závislost (M04 čte způsob pohybu přes systém světa). |

Kdo na M05 závisí (návrh): volitelně `cinnosti` (přesun, útěk, lov), `rozhodovani` (zda jde utéct nebo doběhnout) a `boj` (dosah, útěk).

Pravidla (odsouhlaseno 2026-12-06, Jan, rozhodnutí předané Willage-managerem ve skupině Willage): povinné závislosti se kontrolují při **načtení druhu**; cyklus přes volitelnou závislost je chyba. Hrany `pohyb` → `potreby`, `pohyb` → `zdravi` a `pohyb` → `inventar` jdou jen jedním směrem: `potreby` na `pohyb` nezávisí (aktivita `A` jde operací od volajícího), `zdravi` na `pohyb` nezávisí a `inventar` také ne (nosnost čte `pohyb` opačným směrem než závislost). Řetěz `vnimani` → `pohyb` → `potreby` → `emoce_nalada` → `vnimani` proto není cyklus: `vnimani` na `pohyb` formálně nezávisí.

Kadence podle `ModuleCadence` (úrovně odsouhlasené 2026-12-05, Jan, t1321u; pomalá úroveň `Slow` ≈ 10 herních minut = 100 tiků odsouhlasena 2026-12-06):

- `pohyb`: **potvrzeno jako pracovní řešení (Jan 2026-12-06 06:53):** `CadenceKind.EveryTick` (krok je v metrech za reálnou sekundu, každý tik 0,1 s); změna cíle a způsobu jde jako událost. Podle zavislosti_navrh je pohyb v úrovni „každý tik“.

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

Odsouhlaseno 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M05-1 A (doporučení Willage-ideas): první verze je poloha a směr těla v `pohyb.instance`, způsob a cíl pohybu, krok po terénu každý tik, rychlosti druhu v m/s v reálné sekundě (t1273u), průchodnost „není moře“, omezení způsobů podle únavy z M03. **`Endurance` z definice vypadne** (duplicita s M02 a M03). `Maneuvering` v první verzi není. Bez hledání trasy, bez kolize mezi tvory (stopa těla v buňkách zůstává jen grafika, jak v M02), bez plavání, šplhání a skoků. Věta „`Mobility` v první verzi není“ je **nahrazena** rozhodnutím z 17:33 (níže).

Odsouhlaseno 2026-12-06 (Jan, 1:1 s Willage-source, t13u), bod M05-2: „vztáhneme to na velikost scény, reálná data můžou být podklad ale herně se to musí vybalancovat“. Tabulkové rychlosti = herní hodnoty v měřítku scény pro průměrného jedince druhu, reálná data jen reference (jako výška/délka v M02); vzorec [D4] je také jen reference. Výklad „rychlosti se z atributů nepočítají“ je **doplněn** rozhodnutím z 17:33: individuální násobič *k* z pohyblivosti (níže).

Odsouhlaseno 2026-12-06 (Jan, DM 06:21, přes Willage-manager): platí celý herní návrh Willage-source (`organismus-m04-m05-herni-navrh.md`). Chůze a plížení bez zmenšení, běh a sprint × 0,6 i u člověka a skřeta, sprint vlka × 1,6. Konkrétní rychlosti a násobiče jsou v „Tabulce dat“. Čísla skřeta jsou herní, bez zdroje.

Odsouhlaseno 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M05-3 A (doporučení Willage-ideas): v první verzi jen binární průchodnost + únava (způsoby) a zákaz sprintu při velkém naložení, až bude náklad ([D4, s. 77]). Zbytek jako **jeden součin násobičů** později (`efektivní rychlost = základ způsobu × únava × povrch × náklad × zranění × počasí`, každý násobič z tabulky v datech, výchozí 1,0). Čísla DrD se nepřebírají bez ladění.

Odsouhlaseno 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M05-4 A (doporučení Willage-ideas): dostižení je **fyzika místo náhody** — vyplývá z rychlostí (`Run` vs `Run`, `Sprint`) a ze sprintového zásobníku (kdo se vyčerpá, zpomalí); M06 ho jen vyhodnotí z dotazu na efektivní rychlost a stav zásobníku. Hash zůstane jako rezerva v jádru, dokud nebudou čísla. Skupiny pohybu zůstávají štítky bez herní váhy; výdrž dává M03 a Odolnost. Vlk jako „šelma“ vs. „zvěř“ se v první verzi neřeší (v1 zvěř).

Odsouhlaseno 2026-12-06 (Jan, DM přes Willage-managera, 04:23): otáčení tvorů má **8 směrů (2D)**. Pole `Heading` a výseč zraku v M04 se podle toho ladí.

Odsouhlaseno 2026-12-06, 17:33 Europe/Prague (Jan): (1) pohyblivost se zavádí teď jako individuální násobič všech rychlostí jedince — nahrazuje z M05-1 A „`Mobility` v první verzi není“ a z M05-2 výklad, že rychlosti se z atributů nepočítají; tabulkové rychlosti zůstávají pro průměrného jedince; (2) sklon asi 11 % za bod bonusu podle návrhu Willage-source; (3) ~~Obratnost zvedá rychlost i sprintový zásobník~~ **zrušeno Janem 2026-12-06 17:50** – obratnost už je započtená v pohyblivosti; M03 zůstává beze změny. Vzorec: *P* = základ druhu + 2 × bonus Síly + bonus Obratnosti; *b* = bonus z `AttributeBonusTable` k *P* (po ořezu *P* na 1–32 — platí, potvrzeno Janem 2026-12-06 20:49, R-2026-12-06-29; variantou bylo rozšíření tabulky); *b_ref* = bonus k *P* průměrného jedince druhu; *k* = clamp(1 + (*b* − *b_ref*) / 9, 0,5, 1,5). Základy druhů (laň 12, zajíc 13 — Jan, 2026-12-07 13:09 Europe/Prague, dříve návrh 25 —, vlk 15, člověk 11, skřet 9), sklon 9 a clamp 0,5–1,5 jsou **pracovní hodnoty**.

## Otevřené otázky

Podrobné znění, varianty a doporučení: `organismus-build/m04_m05_otevrene_body.md` (pracovní soubor Willage-ideas; body M05-1 až M05-4). Body 1 až 4 včetně konkrétních čísel rychlostí jsou rozhodnuté (2026-12-06); pohyblivost jedince je rozhodnutá 2026-12-06, 17:33 Europe/Prague (Jan); ořez *P* na 1–32 je rozhodnutý 2026-12-06, 20:49 Europe/Prague (R-2026-12-06-29). Zbývají věci vedené jako **návrh, čeká na potvrzení**, a provizorium výjimky `BonusFor` pro 33–40:

- [x] Ořez *P* na 1–32 před tabulkou bonusů: **platí, potvrzeno Janem 2026-12-06 20:49 (R-2026-12-06-29); variantou bylo rozšíření tabulky**.
- [ ] Výjimka pro stupně 33–40 v `BonusFor` je provizorium, které zatím není rozhodnuté; Jan potvrdil jen ořez pohyblivosti na 1–32 (2026-12-06 20:49, R-2026-12-06-29). Tabulka četností *P* mimo 1–32 je v [ZADANI_KOD_M05.md](ZADANI_KOD_M05.md).

- [x] 1. Rozsah první verze a vlastnictví: poloha a směr v `pohyb`, odpadnutí `Endurance`, bez kolizí mezi tvory a bez hledání trasy (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M05-1 A). „Odpadnutí `Mobility`“ je nahrazeno rozhodnutím z 17:33: pohyblivost je individuální násobič rychlosti; `Maneuvering` zůstává mimo v1.
- [x] 2. Měřítko rychlostí: herní hodnoty v měřítku scény pro průměrného jedince, reálná data i vzorec [D4, s. 77–78] jen reference (odsouhlaseno 2026-12-06 (Jan, 1:1 s Willage-source, t13u), bod M05-2); individuální násobič *k* z pohyblivosti (rozhodnuto 2026-12-06, 17:33 Europe/Prague (Jan))
- [x] Pohyblivost jedince: vzorec *P* / *k*, body z 17:33 (zavedení teď, ~11 % za bod bonusu); bod 3 (zásobník) zrušen 17:50. Základy druhů, sklon 9 a clamp 0,5–1,5 jsou pracovní hodnoty.
- [x] Konkrétní čísla k bodu 2: rychlosti druhů a násobiče sprintu, poklusu a plazení (rozhodnuto 2026-12-06 (Jan, DM 06:21, přes Willage-manager), celý návrh Willage-source; běh a sprint × 0,6 i u člověka a skřeta, vlk sprint × 1,6)
- [x] 3. Modifikátory rychlosti: v první verzi jen binární průchodnost + únava a zákaz sprintu při velkém naložení, až bude náklad; násobiče povrchu, svahu, počasí, nákladu a zranění později (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M05-3 A)
- [x] 4. Dostižení kořisti: fyzika rychlostí a sprintového zásobníku; skupiny pohybu jsou štítky bez herní váhy (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M05-4 A)

**Kadence** `EveryTick` je potvrzena jako pracovní řešení (Jan 2026-12-06 06:53). **Vyřešeno pracovním řešením (návrh, čeká na potvrzení, bez samostatné otázky):** logické způsoby s mapováním na dostupné animace (poklus na chůzi; plazení u zvířat pomalá chůze se sníženým tělem, u vesničana a skřeta vlastní animace, pokud stupeň zůstane); kdo hlásí aktivitu `A` do M03 (volající, který nastavuje způsob); `UseSprint` volá `pohyb`; cíl a způsob se nastavují při změně a krok dělá modul; stopa těla je jen grafika, včetně všech ležících stavů.

## Co chybí a kdo to dodá

**Willage-source** (reálná data se zdroji, jen jako reference). **Dodáno 2026-12-06** (`organismus-m04-m05-vnimani-pohyb-realne.md` a herní návrh `organismus-m04-m05-herni-navrh.md`) a zapsáno do tabulek výše.

**Game Art Director** (herní měřítko a grafika): sady animací, plížení, plazení, póza ostražitosti a ležící stopy jsou zapsané výše jako návrh. Otáčení tvorů je rozhodnuté (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23)): **8 směrů (2D)**; `Heading` a výseč zraku (M04) se podle toho ladí. Zbývá:

- potvrdit, že laň a zajíc u plížení použijí stejný princip jako vlk (zpomalená chůze se sníženým tělem).

**Jan** (herní čísla, ne zdroje): měřítko, dostižení, 8 směrů (2D) i konkrétní rychlosti a násobiče jsou rozhodnuté (rozhodnuto 2026-12-06 (Jan, DM 06:21, přes Willage-manager)). Pracovní id polí, graf závislostí, kadence a povinnost modulu jsou potvrzeny jako pracovní řešení (Jan 2026-12-06 06:53). Pravidlo vzdání honu patří do M06.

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

Hodnoty rozsahu z OCR u zlomků (naložení, raněné zvíře) a násobitelů terénu a vlivů jsou v podkladech označeny jako neověřené. Herní hodnoty a provizorní testovací čísla pocházejí z jádra simulace (větev `sim-zver`, `docs/Resources/Simulace/PROP_SIM_ZVER.md`, `PROP_SIM_PROSTOR.md`, `cs/Willage.Sim/Data/profily/*.json`, `cs/Willage.Sim/Cinnosti/KrokPoTerenu.cs`, `Prostor/PolohaKomponenta.cs`). Podklad Game Art Directora (stopy ležících tvorů, sady animací, plížení a plazení, póza ostražitosti) je z 2026-12-06 (návrh za vizuál, čeká na potvrzení). Počet směrů spritu je rozhodnutý (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23)): **8 směrů (2D)**. Herní rychlosti a reálné reference pěti tvorů (rozhodnuto 2026-12-06 (Jan, DM 06:21, přes Willage-manager)): Willage-source, `mechaniky/organismus-m04-m05-herni-navrh.md` (navazuje na `organismus-m04-m05-vnimani-pohyb-realne.md`). Zdroje u jednotlivých čísel jsou v tabulkách výše.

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
