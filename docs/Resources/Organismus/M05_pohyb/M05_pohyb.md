# M05 Pohyb — `pohyb`

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). Přepracováno do stejné struktury jako [M01](../M01_identita/M01_identita.md), [M02](../M02_telo_atributy/M02_telo_atributy.md) a [M03](../M03_potreby_vyziva/M03_potreby_vyziva.md) dne 2026-12-06 (Willage-ideas, větev `organismus-m04-m05-docs`). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`). Kód: identifikátory anglicky, popisy a XML dokumentace česky. Starý podrobný model je dole jako historický.

## Účel

Kde entita je a jak se přesouvá: poloha a směr těla, **způsoby pohybu** (plížení, chůze, běh, sprint) a jejich rychlosti, krok po terénu s kontrolou průchodnosti a útěk. Modul **nehledá trasu** (pathfinding není, M06 uvádí „trasu nepočítáme“); jde přímo k cíli s obcházením překážek. Modul **nevybírá**, kam a proč se jde: to dělá M06 `rozhodovani` / `cinnosti` (nebo vstup hráče); `pohyb` záměr provádí.

První verze (**návrh, čeká na potvrzení**, otevřená otázka 1): poloha a směr, způsoby pohybu s rychlostmi druhu v metrech za reálnou sekundu (odsouhlaseno t1273u), průchodnost z terénu světa (zatím jen „není moře“), omezení způsobů podle únavy z M03; bez povrchových, svahových a váhových modifikátorů rychlosti, bez plavání, šplhání a skoků, bez kolizí mezi tvory.

## Povinnost modulu

- `pohyb`: **návrh, čeká na potvrzení:** povinný pro tvory, kteří se přesouvají (všechny první entity: laň, zajíc, vlk, vesničan; v `Organismus.md` je ve sloupci „První“ **ano**). Entita bez pohybu (příklad: kámen, strom) ho mít nemusí; moduly, které ho vyžadují, by se pak neskládaly. Pro `cinnosti` je `pohyb` **volitelná** závislost (činnosti, které se bez pohybu obejdou, například spánek).

Pravidlo kontroly povinných závislostí při načtení druhu je odsouhlasené (2026-12-06, Jan, rozhodnutí předané Willage-managerem ve skupině Willage); co přesně je povinné pro tento modul, viz „Závislosti a časování“.

## Definice (druh) — `pohyb.definice`

**Návrh, čeká na potvrzení** (pracovní id z podrobného modelu `MovementConfig`, doplněno o rychlosti; jednotky pracovní):

| Pole | Význam | Pracovní id v kódu |
| --- | --- | --- |
| skupina pohybu | štítek z katalogu `MovementGroupCatalog` (zvěř, humanoid, letec, vodní, …); nese jen to, co se ve hře liší mezi skupinami | `MovementGroup` |
| rychlosti způsobů pohybu | m / s v **reálné** sekundě (t1273u): plížení, chůze, běh; dále sprint jako násobek běhu (otevřená otázka 2) | `SneakSpeedMS`, `WalkSpeedMS`, `RunSpeedMS`, `SprintSpeedMult` |
| nabízené způsoby | které způsoby druh má (vlk: chůze a běh; laň: chůze a útěk, což je v logice `Run`), případně doplněné logické způsoby poklus a plazení | `AvailableModes` |
| násobiče logických způsobů | rychlost poklusu a plazení jako násobek chůze, když druh nemá vlastní animaci (viz „Způsoby pohybu a animace“) | `TrotSpeedMult`, `CrawlSpeedMult` |
| pohyblivost, manévrování | jen kde se použije: pohyblivost ve smyslu DrD (stupeň) a manévrování letce a vodního tvora; **v první verzi nejsou** (otevřená otázka 2) | `Mobility`, `Maneuvering` |

**Vytrvalost (`Endurance`) z původního `MovementConfig` v návrhu odpadá**: vytrvalost je odsouhlaseně stupeň Odolnosti v M02 (t1306u) a krátkou výdrž při sprintu drží sprintový zásobník v M03 (t1292u, otevřená otázka 7 v M03). Druhá „vytrvalost pohybu“ by byla duplicita; proto není v definici (návrh, čeká na potvrzení).

Rychlosti druhu jsou **ruční hodnoty po druzích**, ne vzorec z atributů (otevřená otázka 2). Rozměry těla, hmotnost a končetiny dodává `anatomie` (M02); rychlosti se na ně neodvozují.

## Genetika (individuální korekce) — `pohyb.genetika`

Zatím prázdný slot (vzorec dědičnosti je odložen). **Návrh, čeká na potvrzení:** násobič rychlosti (jedinec je trochu rychlejší či pomalejší než druh).

## Instance (herní data jedince) — `pohyb.instance`

**Návrh, čeká na potvrzení** (pracovní id; poloha podle stavu jádra simulace `PolohaKomponenta`):

| Pole | Význam | Pracovní id v kódu | Uložení |
| --- | --- | --- | --- |
| poloha | vodorovné souřadnice v metrech (X, Z); jediný vlastník polohy tvora | `PositionX`, `PositionZ` | uložená |
| směr těla | úhel natočení; potřebuje ho `vnimani` (zrak je výseč, M04) a grafika | `Heading` | uložený |
| aktuální způsob | plížení / chůze / běh / sprint (a logické poklus, plazení) | `MovementMode` | uložený |
| cíl pohybu | bod nebo entita, ke které se jde nebo od které se utíká | `MoveTarget` | uložený |
| výška pod entitou | výška terénu v bodě; nastavuje ji systém světa z terénu, modul ji nedrží jako svou hodnotu | `GroundHeightM` | **dopočtená** (systém prostoru) |
| povolené způsoby | podle stupně únavy z M03 (a později zranění a nákladu) | `GetAllowedModes` | **dopočtené**, neukládají se |
| efektivní rychlost | základ způsobu × omezení (únava; později povrch, náklad, zranění) | `GetEffectiveSpeed(mode)` | **dopočtená** |

Poloha je v `pohyb`, stejně jako v jádru simulace (komponenta s poznámkou „modul `pohyb` (zatím jen poloha)“). Stopa těla v buňkách je jen grafika (M02, viz „Tabulka dat“) a modul ji nedrží.

**Výchozí řešení (návrh, čeká na potvrzení):** cíl a způsob se nastaví jen při **změně** záměru (operace od M06 nebo od vstupu hráče); modul pak každý tik udělá jeden krok. V simulaci krok dělá činnost (`KrokPoTerenu`, volaný z `ProchazetCinnost`, `UtikatCinnost`, `LovitCinnost`); při přepisu se krok přesune do tohoto modulu a činnosti jen zadají cíl a způsob.

## Způsoby pohybu a animace

Hotová fakta od Game Art Directora (2026-12-06; **návrh, čeká na potvrzení**, podklady v `organismus-build/m03_otevrene_body.md`): **poklus ani plazení v plánu animací nejsou** (vlk: chůze a běh; laň: chůze a útěk); animace by vznikly jen pro konkrétní mechaniku. Chibi zkrácení těla je jen vizuální; hmotnost, porce a sazby se řídí reálnými hodnotami. Pro zajíce, vesničana a skřeta sada animací **není potvrzená**.

Stupně únavy odsouhlasené v t1306u ([M03](../M03_potreby_vyziva/M03_potreby_vyziva.md)) ale používají poklus („vyčerpaná: nesmí běžet ani sprintovat, poklus smí“) a plazení („úplně vyčerpaná: jen se plazí, chůze s postihem −1“). **Výchozí řešení (návrh, čeká na potvrzení, bez samostatné otázky):** způsoby pohybu jsou **logické**, ne animační; animace se na ně mapují:

| Způsob (logický) | Animace | Rychlost | Poznámka |
| --- | --- | --- | --- |
| plížení `Sneak` | chůze, zpomalená | `SneakSpeedMS` (stav jádra: 0,6 až 0,8 m/s) | tišší zvuk a nižší viditelnost řeší M04; speciální animaci plížení dodá Game Art Director jen pro lovecké mechaniky, pokud ji vyžádají |
| chůze `Walk` | chůze | `WalkSpeedMS` | základní způsob |
| poklus `Trot` | chůze, zrychlená | `WalkSpeedMS` × `TrotSpeedMult` | existuje jen kvůli pravidlu t1306u („nesmí běžet, poklus smí“); bez vlastní animace |
| plazení `Crawl` | chůze, zpomalená | `WalkSpeedMS` × `CrawlSpeedMult` („chůze s postihem −1“ z t1306u) | bez vlastní animace |
| běh `Run` | běh (laň: útěk) | `RunSpeedMS` | tvory, kteří nemají běh, mají aspoň chůzi |
| sprint `Sprint` | běh, zrychlený | `RunSpeedMS` × `SprintSpeedMult` | spotřebovává sprintový zásobník (M03) |

Čísla `TrotSpeedMult`, `CrawlSpeedMult`, `SprintSpeedMult` **chybí** (herní čísla, Jan; otevřená otázka 2). Druh smí nabízet jen způsoby, na které má data (`AvailableModes`); chybějící způsob se nahradí nejbližším pomalejším.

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

Jan 2026-12-06 schválil DrD 1.6 jako inspiraci (mechaniky a části tabulek smí být použity, ne jako rozhodnutí); text se nepřebírá doslova. Podklady Willage-source: skupiny `06-pohyb-naklad-cestovani.md`, `13-bestiar-nestvury.md`, `14-zvirata-lov-ochocovani-chov.md`. Číslování `[D1]` až `[D3]` je v „Zdroje“. **Hlavní tabulky pohybu jsou v hráčské příručce pro pokročilé, která v podkladech chybí**; nevymýšlí se.

| Mechanika DrD | Stránka | Použití pro `pohyb` (návrh) |
| --- | --- | --- |
| **pohyblivost** je odvozená vlastnost (stupeň 1 až 21): základ podle rasy (např. člověk 11) + bonus Obratnosti + 2× bonus Síly; rychlost závisí na nákladu, rase, síle a obratnosti | [D2, s. 83] | vzor vzorce rychlosti z atributů M02; **v první verzi se nepoužije** (rychlosti jsou ruční po druzích); možná později jako modifikátor jedince (otevřená otázka 2) |
| **naložení** ve čtyřech stupních podle násobků nosnosti (0–1 žádné, >1–2 mírné, >2–3 střední, >3–4 velké) snižuje pohyblivost na části základu (zlomky z OCR: ¾, ½, ¼, **neověřeno**); nosnost 360 + 30 × bonus Síly mincí (1 mince ≈ 50 g) | [D2, s. 83] | modifikátor rychlosti z nákladu z M17 `inventar` (volitelná závislost); nosnost patří M02 a M17; později |
| **náročnost povrchu**: tabulka bodů chůze na míli podle povrchu (dobrá cesta 10, louka 12–14, les 13–17, hustý les 15–25, kamenitá pláň 18–25, křoviska 20–30, bažina 30–80), násobí se terénem (rovina až hory) a ostatními vlivy (zima, vedro, šero, mlha, déšť, bouře, vítr) | [D1, s. 123]; násobitele terénu a vlivů jsou z OCR, **neověřeno** | vzor **ceny průchodu podle povrchu** (`SurfaceCost` × terén × počasí) jako rychlostní násobič; datově tabulka povrch → násobič; později (otevřená otázka 3) |
| **útěk a pronásledování**: obě strany hodí 1k6 + bonus pohyblivosti, vyšší hod mění náskok o 1; počáteční náskok podle vzdálenosti (do 5 sáhů 1, do 10 sáhů 2 …); při nule je oběť dostižena | [D2, s. 84] | vzor pro dostižení kořisti (otevřená otázka 4); u Willage se místo hodu nabízí porovnání rychlostí a sprintového zásobníku |
| **pohybové skupiny** nestvůr: zvěř utíká nebo pronásleduje dvakrát déle než postavy; šelmy mají bonus pohyblivosti ×2; plazi −5; draci a vodní tvorové neomezeně dlouho | [D3, s. 132] | vzor, co by `MovementGroup` měla nést (délka výdrže, násobek rychlosti při honičce); v katalogu Willage jsou zatím jen zvěř, humanoid, letec, vodní (vlk jako „šelma“ je varianta, otevřená otázka 4) |
| **raněné zvíře** na útěku: pod ½ životů má ⅔ rychlosti, pod ⅓ jen ⅓ (zlomky z OCR, **neověřeno**), pod mezí vyřazení 0 | [D1, s. 128] | vzor modifikátoru rychlosti podle zranění z M12 `zdravi` (volitelná závislost), později |
| rychlost průzkumu podle světla (žádné 20, špatné 100, dobré 200 sáhů za směnu) | [D2, s. 83] | vzor vlivu osvětlení na rychlost pohybu a hledání (M04 `LightLevelModifier`), později |

Žádné číslo z této tabulky nepřebírám jako hodnotu pro Willage; jsou to vzory tvaru (co se s čím skládá). Reálná data rychlostí zvířat a lidí chybí a doplní je Willage-source.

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
