# Resources — herní obsah Willage

Stav: **návrh kostry**, čeká na Jana. Složka popisuje herní obsah jako data: skupiny, společné parametry a vazby mezi skupinami. Není to návrh vzhledu ani implementace.

Aktuální herní koncept (větev `koncept-hra-vegetace`, geologie odložená): rovná plocha, jedna vrstva, objekty nad terénem, bez kopání a podzemních vrstev. Vegetace je už modelovaná jako data. Tahle dokumentace z toho vychází a rozšiřuje ho o další skupiny; čísla a pravidla, která v kódu ještě nejsou, jsou označená jako návrh.

Rostliny a živočichové se člení **podobně jako v biologii** (druhy, čeledi, …), zjednodušeně na úrovně, které hře k něčemu jsou. Herní užití (strom, zelenina, NPC, nestvůra) je značka, ne složka.

## Základní pravidlo: specializace × nástroj

**Hra je multiplayer od začátku** (Jan t1176).

**Živé bytosti jsou modulární** (Jan 2026-12-03): entita je sada zapojených [modulů](Spolecne/Moduly_PARAMETRY.md) a jejich konfigurace. Stejný modul je pro všechny stejný, liší se hloubkou; entita ukládá jen to, co má. Plánuje se celkový katalog, na začátku málo modulů (jádro: potřeby a stavy, rozhodování podle priorit, pohyb / útěk). Tvor (zvěř, humanoid, nestvůra, postava) se z těchto modulů **skládá**; nestvůra je zvěř nebo humanoid plus moduly hrozby. Viz [Popis tvora](Spolecne/Tvor_PARAMETRY.md).

Hráči se mají **specializovat**. Vyšší specializace odemyká **lepší recepty** a vyšší **výtěžnost**.

Výchozí výsledek (kvalita i výtěžnost) je u **všeho** z **poměru** použitých [dovedností](Postava/Dovednosti_PARAMETRY.md) (může jich být víc) a [kvality nářadí](Naradi/_PARAMETRY.md). Volitelně vstupuje i kvalita materiálu. **Herní skóre** je **volitelná minihra**: bez ní platí ten default; úspěch v ní může výsledek **nad default zvednout**. Návrh: bonus nad potenciál, nástroj pořád zastropuje (jak přesně, je otevřené). Vzorec je v [Spolecne/Kvalita_PARAMETRY.md](Spolecne/Kvalita_PARAMETRY.md).

**Nářadí je potřebná součást výroby a kraftění** (Jan t1165). Recept vyžaduje typ nástroje a minimální kvalitu; bez toho se výroba neprovede. **Některé činnosti jdou dělat `rukou`**, ale výsledek je **hodně mizerný**: `ruka` je nejnižší stupeň nářadí s velmi nízkým stropem a jen u receptů, které ji povolí (t1168). **Nástroj výsledek zastropuje:** vysoká dovednost a podprůměrný nástroj dají **nejvýš průměrnou** kvalitu. Nestačí umět, je potřeba i odpovídající nářadí.

**Jedna postava se nemůže naučit všechny dovednosti** — musí si vybrat. Limit jsou **body přiřazované do dovedností**. **Dočasné pravidlo (3. 12. 2026):** každý [atribut](Postava/Atributy_PARAMETRY.md) má **vlastní fond** (na 1. úrovni **5 × hodnota atributu**, na každé sudé úrovni postavy **+ táž hodnota**); body jdou jen do dovedností pod tím atributem. Úroveň se získává **zkušenostmi za všemožné činnosti** (nejen boj); při vzestupu se fond přepočítá **stejným pravidlem** u postavy i NPC, u hráče body rozděluje **hráč**, u NPC **plán rozvoje** podle **zaměření** (hráč volí jen zaměření, ne body). Zapomínání a volný respec mimo vzestup úrovně zůstávají otevřené.

[Úroveň postavy](Postava/_PARAMETRY.md) dovoluje učit se některá [povolání](Postava/Povolani_PARAMETRY.md) (willageovská, ne kopie z DrD). [Dovednosti](Postava/Dovednosti_PARAMETRY.md) se učí **doplňkově** nad jejich rámec. Stejný princip platí u [NPC](NPC/_PARAMETRY.md). [Rasy a nestvůry](Postava/Rasy_PARAMETRY.md) sdílejí jeden model **definice** druhu (anatomie, rozsahy atributů), oddělený od instance. Hratelné jsou i **jiné rasy než člověk**. Nestvůra, NPC i postava se popisují **stejným katalogem** ([Popis tvora](Spolecne/Tvor_PARAMETRY.md)); postava je totéž podrobněji a má povolání. Ne každé pole platí u každého tvora (komponenty podle druhu, např. ochočení jen pod prahem inteligence). Souhrn: [Principy postavy](Principy/Postava_PRINCIPY.md).

**Učení** (t1173 / t1174): žák nejvýš na úroveň o **5 níž** než učitel. Vesničané se dovzdělávají — učí je hráč sám, nebo je pošle k jinému hráči / NPC za úplatu či směnu ([Učení](Postava/Dovednosti_PARAMETRY.md#učení), [Obchod](Obchod/_PARAMETRY.md)).

Úroveň dovednosti obecně řídí **výtěžnost (%)**, **identifikaci částí**, **odemčení postupů** a **přístup k navazujícím receptům**.

To otevírá **trh**: výrobky, nástroje a **služby** specialistů. Viz [Obchod](Obchod/_PARAMETRY.md). Je to zjednodušený realismus — nikdo ve skutečnosti taky neumí všechno stejně dobře.

Specializace umí organismus **rozdělit dál**. Příklad: **alchymista** vidí kořen, list, květ, semeno, kůru, žlázu, krev, kosti, …. **Řezník** bez dovednosti dostane jen neurčitý kus `maso_neurcite` a omezené množství; mistr vytěží celé tělo a porce identifikuje (kyčle, plec, žebra, vnitřnosti, kůže, kosti, tuk). Z určené porce jde ve [vaření](Vyrobky/_PARAMETRY.md) udělat lepší recept než z neurčitého masa. Model: seznam `Casti` u druhu; vlastnosti části jsou viditelné a získatelné jen s příslušnou dovedností. Viz [Spolecne/Casti_PARAMETRY.md](Spolecne/Casti_PARAMETRY.md).

## Zdroje, materiály a postupy

**Rozhodnuto (t1202).** [Zdroj](Spolecne/Zdroje_PARAMETRY.md) ve světě nabízí **postupy**. Postup má podmínky (dovednost, nářadí, případně prostředí); výstupy jsou **materiály** z [jednotného katalogu](Spolecne/Materialy_PARAMETRY.md). Dovednost **odemyká postupy**, nejen kvalitu; výsledek pořád počítá **dovednost × nářadí** (žádný druhý vzorec). Crafting je **nezávislý na původu** materiálu v zásobě. Šarže je zatím jednoduchá (**množství + kvalita**), později rozšiřitelná. Skoro každý zdroj je **rozložitelný**, až na výslovné výjimky. Rudy a ložiska jen obecně, **dořešit po geologii**.

Dnešní skupiny položek ([Suroviny](Suroviny/_PARAMETRY.md), [produkty rostlin](Rostliny/Produkty/_PARAMETRY.md), výstupy částí, [Výrobky](Vyrobky/_PARAMETRY.md)) jsou **prvotní členění** — počítá se s přechodem do katalogu materiálů; soubory se v tomto kroku nestěhují. [Části](Spolecne/Casti_PARAMETRY.md) a recepty ve Výrobcích jsou zápisy **téhož modelu** postupů, ne oddělené systémy. Fond dovedností (5 × atribut na 1. úrovni, + atribut na sudé; u NPC obdobně) se nemění. Postupy u živé bytosti patří k modulu činnosti (`cinnosti`) na větvi `architektura-moduly` (v `main` zatím není). Podklad: [ZDROJE.md](ZDROJE.md) [40].

## Konvence

### Jednotky

- Délky a vzdálenosti jsou v **metrech**. V názvech parametrů, které už v kódu existují, zůstává přípona `M` (`SirkaM`, `OkrajM`, `PolomerKmeneM`).
- Úhly v existujícím kódu rostlin jsou v **radiánech** (`YawRad`). Jestli mají datové soubory používat stupně, je otevřená otázka.
- Objem vody: **litry** a **m³** (1 m³ = 1000 l), stejně jako ve studii vody a v `jednotky.gd` (E94).
- Herní jednotka `hj` (0,25 m) z E89 platí v prototypu ostrova pro kopání, stavby a výšku postavy (1,75 m = 7 hj). V konceptu rovné plochy se zatím počítá v metrech. Zda se `hj` použije i tady, je otevřená otázka.
- Blok v konceptu hry je **128 m** (`TerenRovina.BlokM`), výchozí plocha 256 × 256 m. To není totéž co blok 8 m v `jednotky.gd` u geologického prototypu — nezaměňovat.

### Identifikátory

- **Suroviny a produkty rostlin:** stabilní `Id` ve `snake_case`. Kde už klíč existuje ve studii těžby (`tezba-studie/data/horniny_tezba_navrh.json`), použije se stejný (`pisek`, `jil`, `hlina`, `ruda_med`, `ruda_zelezo`).
- **Taxony rostlin a živočichů:** `Id` ve `snake_case` podle českého jména (`dub_letni`, `smrk_ztepily`) plus pole `NazevLatinsky`. V C# konceptu vegetace zatím zůstávají PascalCase enumy (`Listnac`, `Jehlicnan`, `Ker`, `Kvetiny`, `FazeRustu`) — to je hrubý herní typ, ne taxonomický druh. Mapování je v [Rostliny/_PARAMETRY.md](Rostliny/_PARAMETRY.md).
- `Id` se po zveřejnění nemění. Zobrazovaný `Nazev` se smí upravit.

### Definice jako data

Každá položka je definice (u organismů **druh**) oddělená od instance ve světě. Stejný přístup jako u `Rostlina` (data) a MultiMesh (zobrazení). Nové položky se přidávají daty, ne novým kódem. Instance ve světě je vždy **druh** — nejnižší úroveň taxonu. Odrůdy (kultivary) neřešíme, je to zjednodušené. Nikdy se ve světě nestaví čeleď ani rod.

### Taxonomie rostlin a živočichů

Biologická řada je:

**Říše → Oddělení** (rostliny) **nebo Kmen** (živočichové) **→ Třída → Řád → Čeleď → Rod → Druh**.

Ve složkách používáme úrovně, které nesou společné herní parametry:

| Úroveň | Rostliny | Živočichové | Složka |
|---|---|---|---|
| říše | Rostliny | Živočichové | kořen skupiny |
| oddělení / kmen | např. krytosemenné, nahosemenné | např. strunatci, členovci | ano |
| třída | např. dvouděložné, jednoděložné, jehličnany | např. savci, ptáci | ano |
| řád | např. bukotvaré, lipnotvaré | např. primáti | **jen údaj** v `_PARAMETRY.md` čeledi (`Rad`, `RadLatinsky`), bez vlastní složky |
| čeleď | např. bukovité, lipnicovité | později | ano |
| rod | např. dub, pšenice | později | ano |
| druh | např. dub letní, pšenice setá | později | ano (složka s `_PARAMETRY.md`) |

Řád jako složku vynecháváme, protože u první sady nepřidává vlastní herní parametry. Když se ukáže, že je potřeba, složka se doplní. Odrůdy se nezavádějí (ani jako pole): brukev zelná je druh, ne „odrůda zelí“.

Názvy složek jsou bez diakritiky (`Bukovite`, `DubLetni`). Nadpis souboru nese české i latinské jméno.

### Dědění parametrů

1. Každá úroveň taxonu má právě jeden soubor **`_PARAMETRY.md`**.
2. Nižší úroveň **dědí všechny parametry předků** (říše → … → přímý rodič).
3. V `_PARAMETRY.md` nižší úrovně se uvádí jen:
   - totožnost (`Id`, `Nazev`, `NazevLatinsky`) a odkaz na rodiče;
   - **nové** parametry, které na vyšších úrovních nejsou;
   - **přepis** zděděné hodnoty, vždy označený jako přepis (neopisovat beze změny celou tabulku předka).
4. Platná hodnota parametru u druhu je nejbližší přepis směrem nahoru. Není-li přepis, platí hodnota z říše (nebo „nenastaveno“).
5. Vazby (produkt, nářadí) se chovají stejně: čeleď může nastavit výchozí produkt, druh ho může přepsat nebo doplnit.

### Užitková kategorie (značka, ne složka)

Dřívější složky Stromy, Keře, Zelenina, Ovoce, Obiloviny, Byliny a Technické rostliny **nejsou taxonomie**. Jsou to herní užití, pole `UzitkovaKategorie` (seznam značek) typicky na rodu nebo druhu.

Hodnoty první sady: `strom`, `ker`, `zelenina`, `ovoce`, `obilovina`, `bylina`, `kvetina`, `technicka`. Jeden druh může mít víc značek (jabloň domácí: `strom` + `ovoce`).

Parametry rozmístění z `ParametryVegetace` (`MinVzdalenostStromM`, `Keru`, …) patří k **značce**, ne k čeledi, a zůstávají v [Rostliny/_PARAMETRY.md](Rostliny/_PARAMETRY.md).

U živočichů je analogická značka `Role` (`npc`, `hospodarske`, `lovne`, `hrozba`). Skupiny [NPC](NPC/_PARAMETRY.md) a [Nestvůry](Nestvury/_PARAMETRY.md) popisují herní chování a vážou se na druh v [Živočichové](Zivocichove/_PARAMETRY.md).

### Výživa, pěstování, chov, kvalita, části, živá bytost, moduly (sdílené bloky)

Jedlé položky používají [Spolecne/Vyziva_PARAMETRY.md](Spolecne/Vyziva_PARAMETRY.md). Kanonická energie je **kJ na 100 g jedlé části**.

Pěstované rostliny (a u stromů lesnická podmnožina polí) používají [Spolecne/Pestovani_PARAMETRY.md](Spolecne/Pestovani_PARAMETRY.md): zemina, spon, výnos, semena, doba růstu, podnebí, teploty a další.

Hospodářská zvířata používají [Spolecne/Chov_PARAMETRY.md](Spolecne/Chov_PARAMETRY.md): krmivo, prostor, ustájení, rozmnožování, produkce, péče (jako pěstování u rostlin).

**Kvalita** je důležitý parametr skoro u všeho. Schéma, vznik, šíření a účinky jsou v [Spolecne/Kvalita_PARAMETRY.md](Spolecne/Kvalita_PARAMETRY.md). Skupiny ho dědí.

Dovednosti (předběžný náhled): [Postava/Dovednosti_PARAMETRY.md](Postava/Dovednosti_PARAMETRY.md). Platí i pro NPC. Atributy: [Postava/Atributy_PARAMETRY.md](Postava/Atributy_PARAMETRY.md) — právě pět základních, každý je **stupeň + bonus** (bonus z tabulky podle stupně; tabulka později, bez čísel). Ostatní hodnoty se z nich **dopočítávají** + tabulky. Dočasně má každý atribut vlastní fond (5 × hodnota na 1. úrovni, + hodnota na každé sudé úrovni). Povolání: [Postava/Povolani_PARAMETRY.md](Postava/Povolani_PARAMETRY.md). Rasy / druhy (definice): [Postava/Rasy_PARAMETRY.md](Postava/Rasy_PARAMETRY.md). Společný popis tvora (volitelné komponenty): [Spolecne/Tvor_PARAMETRY.md](Spolecne/Tvor_PARAMETRY.md). Principy: [Principy/Postava_PRINCIPY.md](Principy/Postava_PRINCIPY.md).

Části organismu, které odhalí specializace: [Spolecne/Casti_PARAMETRY.md](Spolecne/Casti_PARAMETRY.md). Zpracované recepty: [Vyrobky](Vyrobky/_PARAMETRY.md) (lektvary, nápoje). Obojí je zápis [postupů](Spolecne/Zdroje_PARAMETRY.md); položky cílí do [katalogu materiálů](Spolecne/Materialy_PARAMETRY.md).

**Živá bytost** (postava, NPC, živočich, nestvůra): [Spolecne/ZivaBytost_PARAMETRY.md](Spolecne/ZivaBytost_PARAMETRY.md) — základní stavy a rysy povahy na stupnici **0–100** (hlad, žízeň, únava, stres, štěstí, …), povaha, vlohy, zručnost, statečnost, vlastnosti. Rostliny blok nemají. Skládání simulace: [Moduly](Spolecne/Moduly_PARAMETRY.md).

**Moduly** živé bytosti: [Spolecne/Moduly_PARAMETRY.md](Spolecne/Moduly_PARAMETRY.md) — jednotná architektura, fáze zapojení, profily zvěře a vesničana; doplněné moduly složení tvora (anatomie, atributy, životaschopnost / úroveň, boj, přesvědčení, …).

**Popis tvora:** [Spolecne/Tvor_PARAMETRY.md](Spolecne/Tvor_PARAMETRY.md) — **univerzální jádro** (má každý tvor), katalog modulů a **specifikace** (zvěř, humanoid, NPC, postava, nestvůra). Postava je humanoid podrobněji a má povolání. Nestvůra = specifikace zvěře nebo humanoida + moduly hrozby. Životaschopnost je obdoba úrovně (**zatím 1 : 1**). Přesvědčení: osa dobro / zlo, **−100 … +100**, pět pojmenovaných pásem; u zvěře výchozí **0**.

**Všímavost** (modul `vnimani`): [Spolecne/Vsimavost_PARAMETRY.md](Spolecne/Vsimavost_PARAMETRY.md) — stejné jádro u všech živých bytostí (zvěř, NPC, lidé i hráč), parametry podle druhu. Vstupy a výstupy, ověření překrytím, pasivní a aktivní postřeh, ukazatel podezření, whitelist, blacklist a seznam zájmu (t1248–t1252). Patří už do prvního prototypu vesnice.




Zdroje čísel: [ZDROJE.md](ZDROJE.md).

**Víc parametrů, než se nakonec použije, je záměr.** Lepší je mít údaje připravené a později některé vypnout, než je doplňovat zpětně (Jan, t1155).

### Soubory

V každé herní skupině a na každé úrovni taxonu je právě jeden sjednocující soubor **`_PARAMETRY.md`**. Vypisuje parametry (název, typ, jednotka, rozsah nebo výchozí hodnota, význam) a vazby. U taxonu jen to, co úroveň přidává nebo přepisuje.

Konkrétní druhy a položky jsou u **Rostlin** a **Živočichů** (příklady mírné Evropy / vesnice) a u **Surovin**. Ostatní skupiny zůstávají kostrou herních rolí. Příklad v kostře je vždy označený jako *příklad / návrh*, není to rozhodnutí.

### Vazby

Vazba je odkaz `Skupina.Id` nebo cesta taxonu (čeleď / rod / druh). Typické směry:

| Od | K | Přes / pravidlo |
|---|---|---|
| [Povolání](Postava/Povolani_PARAMETRY.md) | učení povolání, přístup k oboru | úroveň postavy otevírá některá povolání; dovednosti se učí navíc |
| [Dovednosti](Postava/Dovednosti_PARAMETRY.md) | výtěžnost %, identifikace [částí](Spolecne/Casti_PARAMETRY.md), odemčené [postupy](Spolecne/Zdroje_PARAMETRY.md) a [recepty](Vyrobky/_PARAMETRY.md), kvalita | úroveň z bodů fondu **příslušného atributu**; bez dovednosti nízká šance a neurčitý kus |
| [Učení](Postava/Dovednosti_PARAMETRY.md#učení) | [Postava](Postava/_PARAMETRY.md), [NPC](NPC/_PARAMETRY.md) (vesničan i [speciální](NPC/SpecialniNPC_PARAMETRY.md)); [Obchod](Obchod/_PARAMETRY.md) | strop žáka = učitel − 5; učí hráč sám, nebo pošle vesničana k jinému hráči / NPC za úplatu či směnu |
| [Nářadí](Naradi/_PARAMETRY.md) typ + `KvalitaMin` | podmínka receptu | bez požadovaného nástroje výroba neproběhne; některé recepty povolují `ruku` s velmi nízkým stropem |
| [Nářadí](Naradi/_PARAMETRY.md) `.Kvalita` | strop výsledku | `KvalitaVysledek = min(potencial, stropNastroje)` |
| Herní skóre (volitelná minihra) | bonus nad default dovednost × nářadí | bez minihry platí default; návrh: nástroj strop drží |
| Kvalita vstupu (volitelně) | default / potenciál | materiál / organismus / ingredience (např. kyčle vs. `maso_neurcite`) |
| Druh rostliny / živočicha | `Casti` | vlastnosti části (účinky, toxicita, kvalita); identita podle dovednosti |
| `Casti` | [Výrobky](Vyrobky/_PARAMETRY.md) | ingredience; určená část odemyká lepší recept než neurčitý kus; obojí je tentýž [model postupů](Spolecne/Zdroje_PARAMETRY.md) |
| Recept výrobku | `Dovednost.Uroven` + typ vstupu | odemčení od prahu; navazující vaření / alchymie podle identifikace |
| [Zdroj](Spolecne/Zdroje_PARAMETRY.md) | postup (dovednost, nářadí, prostředí) → [materiál](Spolecne/Materialy_PARAMETRY.md) | sklizeň, bourání, těžba, recept i rozložení; šarže zatím množství + kvalita |
| [Kvalita](Spolecne/Kvalita_PARAMETRY.md) / vzácnost | [Obchod](Obchod/_PARAMETRY.md) | cena zboží a služeb |
| [Atributy](Postava/Atributy_PARAMETRY.md) | stupeň + bonus; odvozené hodnoty | bonus je tabulková hodnota ze stupně; ostatní veličiny z pěti atributů + tabulek (tabulky později, bez čísel) |
| [Atributy](Postava/Atributy_PARAMETRY.md) a úroveň postavy | fond bodů dovedností | 1. úroveň: 5 × atribut; každá sudá: + atribut |
| [Rasy](Postava/Rasy_PARAMETRY.md) (definice) | [Postava](Postava/_PARAMETRY.md), [NPC](NPC/_PARAMETRY.md), [Nestvůry](Nestvury/_PARAMETRY.md) | společná definice druhu (anatomie, rozsahy atributů, sada komponent) oddělená od instance; hratelné i jiné rasy než člověk; anatomie → [Části](Spolecne/Casti_PARAMETRY.md) |
| [Moduly](Spolecne/Moduly_PARAMETRY.md) | živé entity (kompozice + konfigurace) | jednotná architektura; fáze zapojení; stejný modul, různá hloubka; doplněné moduly složení tvora (Jan 2026-12-03) |
| [Popis tvora](Spolecne/Tvor_PARAMETRY.md) | [Postava](Postava/_PARAMETRY.md), [NPC](NPC/_PARAMETRY.md), [Nestvůry](Nestvury/_PARAMETRY.md), [Živočichové](Zivocichove/_PARAMETRY.md) | univerzální jádro + katalog + specifikace; nestvůra = zvěř nebo humanoid + hrozba; životaschopnost ≈ úroveň (zatím 1 : 1); přesvědčení −100 … +100, pět pásem |
| [Živá bytost](Spolecne/ZivaBytost_PARAMETRY.md) | [Postava](Postava/_PARAMETRY.md), [NPC](NPC/_PARAMETRY.md), [Živočichové](Zivocichove/_PARAMETRY.md), [Nestvůry](Nestvury/_PARAMETRY.md) | stavy a rysy 0–100, povaha, vlohy, zručnost, statečnost, vlastnosti |
| [Moduly](Spolecne/Moduly_PARAMETRY.md) | živé entity (kompozice + konfigurace) | jednotná architektura; fáze zapojení; stejný modul, různá hloubka (Jan 2026-12-03) |
| [Chov](Spolecne/Chov_PARAMETRY.md) | hospodářští [Živočichové](Zivocichove/_PARAMETRY.md); ustájení → [Budovy](Budovy/_PARAMETRY.md) | krmivo, prostor, rozmnožování, produkce, péče |
| Fond bodů dovedností | trh | nikdo neobsáhne všechno → směna výrobků, nástrojů a služeb |
| [NPC](NPC/_PARAMETRY.md) potřeby | [Živá bytost](Spolecne/ZivaBytost_PARAMETRY.md) (0–100) | pořadí: přežití (voda zdarma, levné jídlo) → bezpečí a spánek → práce a obživa → sociální; malý počet NPC |
| [NPC](NPC/_PARAMETRY.md) `Domov` / `Rodina` | [Budovy](Budovy/_PARAMETRY.md) `.Obyvatele` | žijí v rodinách kolem určitých NPC |
| [NPC](NPC/_PARAMETRY.md) povolání | [Dovednosti](Postava/Dovednosti_PARAMETRY.md) × [Nářadí](Naradi/_PARAMETRY.md) | stejný vzorec kvality jako u postavy |
| [NPC](NPC/_PARAMETRY.md) role na trhu | [Obchod](Obchod/_PARAMETRY.md) | nákup, prodej přebytků, služby |
| [Speciální NPC](NPC/SpecialniNPC_PARAMETRY.md) | služby za hráče, sortiment, později delegace chodu vesnice | dovednost × nářadí; správa budov a vesničanů |
| [NPC](NPC/_PARAMETRY.md) příchod a odchod | [Budovy](Budovy/_PARAMETRY.md) `.Obyvatele`; [Živá bytost](Spolecne/ZivaBytost_PARAMETRY.md) (potřeby, povaha) | nejsou trvalou součástí vesnice; práh a varování, co si odnáší, návrat, příchod nových |

Jednotlivé `_PARAMETRY.md` vazby rozvádějí.

## Skupiny

| Složka | Obsah | Stav |
|---|---|---|
| [Suroviny](Suroviny/_PARAMETRY.md) | jen nerostné a anorganické suroviny (kámen, hlína, jíl, písek, rudy, voda, …); **prvotní členění** vůči [katalogu materiálů](Spolecne/Materialy_PARAMETRY.md); rudy obecně, po geologii | podrobné, první na řadě |
| [Rostliny](Rostliny/_PARAMETRY.md) | říše rostlin: taxonomie + produkty (dřevo, plody, zrno, vlákna; prvotní členění katalogu materiálů) | podrobné, taxonomie |
| [Zivocichove](Zivocichove/_PARAMETRY.md) | říše živočichů: taxonomie + chov / lov; zjednodušené potřeby zvěře (hlad, žízeň, únava, strach); NPC a nestvůry se sem vážou | taxonomie, příklady druhů |
| [Prostredi](Prostredi/_PARAMETRY.md) | terén, kamera, světlo, později den a noc, voda ve světě, počasí | kostra |
| [Postava](Postava/_PARAMETRY.md) | pohyb, inventář, nosnost; úroveň, [atributy](Postava/Atributy_PARAMETRY.md), [povolání](Postava/Povolani_PARAMETRY.md), [dovednosti](Postava/Dovednosti_PARAMETRY.md), [rasy / druhy](Postava/Rasy_PARAMETRY.md) | kostra |
| [Naradi](Naradi/_PARAMETRY.md) | nástroje; povinná součást výroby (typ + min. kvalita, strop výsledku) | návrh |
| [Vybaveni](Vybaveni/_PARAMETRY.md) | oblečení, batoh, nošené předměty mimo zbraně a nářadí | kostra |
| [Budovy](Budovy/_PARAMETRY.md) | stavby (účel, části a materiál, kapacita, kvalita, obyvatelé, …) | návrh |
| [NPC](NPC/_PARAMETRY.md) | vesničané (potřeby, rodina, práce, trh, odchod/příchod) a [speciální NPC](NPC/SpecialniNPC_PARAMETRY.md) (služby, obchod, delegace); ne taxonomie | návrh |
| [Nestvury](Nestvury/_PARAMETRY.md) | herní role hrozby / lovu (agresivita, teritorium, hlad k vesnici, strach z ohně/světla); definice druhu sdílená s rasami, ne taxonomie | návrh |
| [Zbrane](Zbrane/_PARAMETRY.md) | zbraně a vztah k nestvůrám | kostra |
| [Vyrobky](Vyrobky/_PARAMETRY.md) | zpracované recepty (lektvary, nápoje, …) jako postupy téhož modelu; odemčení dovedností; prvotní členění katalogu | kostra |
| [Obchod](Obchod/_PARAMETRY.md) | směna výrobků, nástrojů a služeb; cena z kvality a vzácnosti | kostra |

## Principy světa a hospodářství (návrh)

Obecné principy tvorby světa, osídlení a hospodářství, inspirované svazkem *Dračí doupě – Pravidla pro experty – Svět* (v1.6, [44](ZDROJE.md)): [Principy/DrD_Svet_PRINCIPY.md](Principy/DrD_Svet_PRINCIPY.md). Text je vlastními slovy, bez přepisu pravidel a tabulek. Stav: **návrh**, schvaluje Jan. Zatím jen svět, vesnice / město a hospodářství (hrady, armády a výcvik jsou vynechané).

## Jak se skupiny vážou

- **Prostředí** nese terén, na který se staví rostliny a budovy. Voda ve světě (tok, studna, hladina) je zdroj suroviny `voda`.
- **Rostliny** rostou na terénu jako druhy v taxonomii a jsou typickým [zdrojem](Spolecne/Zdroje_PARAMETRY.md). Sklizeň dává **produkty rostlin** (dřevo, plody, zrno, vlákna). Ve složkách je zatím neřadíme mezi Suroviny; cílově jde o položky [katalogu materiálů](Spolecne/Materialy_PARAMETRY.md).
- **Suroviny** se berou z terénu nebo vodního tělesa (později i z povrchových objektů). Nesměšovat s dřevem a vlákny ve stávajících složkách; cílově stejný katalog. Rudy a ložiska jen obecně, **dořešit po geologii**. Analogická nerostná hierarchie je jen návrh, viz Suroviny.
- **Nářadí** je potřebné k těžbě, sklizni i **výrobě / kraftění**. Recept chce typ a minimální kvalitu; kvalita kusu zastropuje výsledek.
- **Budovy** mají účel, části s materiálem (suroviny a produkty rostlin), kapacitu osob, kvalitu ze stavitele × nářadí × materiálu, vybavení a obyvatele. Některé dál vyrábějí nebo skladují. Výstavba chce dovednost a nářadí.
- **Živočichové** jsou taxonomie (stejné dědění jako rostliny) plus herní parametry druhu (typ masa, ochočení, výskyt, zdroje, …), blok [živé bytosti](Spolecne/ZivaBytost_PARAMETRY.md) (stavy 0–100, povaha dříve jako temperament) a u hospodářských [Chov](Spolecne/Chov_PARAMETRY.md). Zvěř má **zjednodušenou** simulaci potřeb (hledání potravy a vody, útěk, odpočinek, migrace). **NPC** a **nestvůry** jsou role (`Role`) na druhu a blok živé bytosti dědí. Definice rasy / druhu (anatomie, rozsahy atributů) je společná a oddělená od instance — [Rasy](Postava/Rasy_PARAMETRY.md). Nestvůry navíc: agresivita, teritorium, lov, hlad může hnát k vesnici, strach z ohně / světla.
- **NPC** jsou běžní vesničané (potřeby, rodina u budovy, rozvrh, povolání a dovednosti navíc, role na trhu; první prototyp simulace viz [PROP](Simulace/PROP_SIMULACE_VESNICE.md)) a [speciální NPC](NPC/SpecialniNPC_PARAMETRY.md), které hráč nalézá nebo získává: ze začátku suplují dovednosti a trochu obchodují, později na ně lze delegovat část chodu vesnice. Mohou být i **jiné rasy než člověk**. **Nejsou trvalou součástí vesnice** — za určitých podmínek mohou odejít; protějškem je příchod nových ([příchod a odchod](NPC/_PARAMETRY.md#příchod-a-odchod-t1175)).
- **Postava** nese inventář, odkaz na [rasu](Postava/Rasy_PARAMETRY.md) a dědí tutéž živou bytost (hlad, povaha, vlohy, …). Hratelné jsou i jiné rasy než člověk.
- **Vybavení** se navléká nebo nese v slotech postavy (a později NPC).
- **Zbraně** se vážou na druhy se značkou `hrozba` / skupinu Nestvůry (poškození, dosah). Dokud není rozhodnutý rozsah boje, je to jen místo v tabulce.
- **Části** (`Casti`) jsou podčásti druhu rostliny nebo živočicha a zároveň výstupy [postupu](Spolecne/Zdroje_PARAMETRY.md). Úroveň dovednosti určuje výtěžnost a jak jemně je část identifikovaná (řezník: `maso_neurcite` vs. kyčle / plec / …; alchymista: kůra, žláza, …). Bez dovednosti není určená část samostatnou ingrediencí.
- **Výrobky** vznikají z receptu (lektvary, nápoje, jídlo, …) — recept je tentýž model postupu. Recept odemyká úroveň dovednosti; určená část odemyká lepší navazující recept než neurčitý kus. Crafting neřeší, kudy vstup do zásob přišel. Výrobky cílí do katalogu materiálů (soubory zatím zde).
- **Obchod** je směna výrobků, nástrojů, částí i **služeb**. Cena se odvíjí od kvality a vzácnosti. Drží pohromadě specializaci: body do dovedností nestačí na všechno, proto vzniká trh (kdo postup neumí, koupí výsledek). Účastní se ho i NPC (nákup podle peněz, prodej, služby); speciální NPC mají i vlastní sortiment.

## Dialogy NPC a malé jazykové modely

AI má být jen **volitelná textová vrstva** (replika NPC, později třeba kronika a drby) nad rozhodnutím pravidel v C#. Hra musí fungovat i bez modelu. Poznámky k zásadám a výsledky zkoušky malých modelů na Janově telefonu (2026-12-04) jsou v [AI/AI_NPC_POZNAMKY.md](AI/AI_NPC_POZNAMKY.md).

## Simulace života ve vesnici

Jan t1245 / t1253: první prototyp jako **headless C# knihovna** bez Godotu. Scéna na **našem terénu** (výstup `Willage.Gen` přes tenké rozhraní nebo adaptér): **2–3 NPC**, **laň**, **zajíc polní** a **vlk**. Dobytek, kur a stádo do prototypu nepatří. Herní den je zrychlený, poměr půjde nastavit. Hráčova postava sdílí vnímání, ale ne rozhodování; herně nevnímaná entita se hráči nezobrazí. Navazuje na [moduly](Spolecne/Moduly_PARAMETRY.md) a [popis tvora](Spolecne/Tvor_PARAMETRY.md). Návrh rozsahu, hodin, rozhodování z potřeb, paměti a kroků implementace: [Simulace/PROP_SIMULACE_VESNICE.md](Simulace/PROP_SIMULACE_VESNICE.md). Všímavost (včetně whitelistu, blacklistu, seznamu zájmu a pravidla pro hráče) patří už do prvního prototypu (t1250–t1253, [Všímavost](Spolecne/Vsimavost_PARAMETRY.md#seznamy), [hráčova postava](Spolecne/Vsimavost_PARAMETRY.md#hráčova-postava)). Stav PROP: **návrh**. Kód zatím není. Nebezpečnost skupiny (stádo nebo smečka jako entita, t1254) je [pozdější rozšíření](Zivocichove/_PARAMETRY.md#stádovost-a-nebezpečnost-skupiny), mimo první scénu. Otevřené zůstávají otázky 1 (10, nebo 20 Hz) a 3 (zjednodušený lov, nebo jen souběh).

## Co sem nepatří

Katalog hornin, výnosy buněk a výrobní jednotky studie těžby zůstávají ve `tezba-studie/` a v `docs/sjednoceni/materialy.csv`. Sem se z nich přebírají jen **identifikátory a názvy** surovin, které mají být herním předmětem. Geologie je teď odložená; kopání v aktuálním konceptu hry není.

## Otevřené otázky (společné)

1. Sjednotit později identifikátory na jeden styl (`snake_case` u dat, PascalCase u C# enumů), nebo nechat obojí a držet převodní tabulku? U taxonů používat české, nebo latinské `Id`?
2. Jak přesně se herní suroviny / katalog materiálů napojí na `Material.Id` / `materialy.csv`, až se vrátí kopání a vrstvy terénu? Rudy a ložiska zatím jen obecně (t1202).
3. Mají se stavby a postava počítat v metrech, nebo v `hj` (0,25 m)?
4. Jaký je první rozsah hry (spíš stavba vesnice, přežití, nebo i boj)? Od toho se odvíjí hloubka NPC, nestvůr a zbraní.
5. Inventář: sloty, hmotnost, objem, nebo kombinace?
6. Cesty: podskupina budov, nebo vrstva prostředí (v `docs/sjednoceni` jsou stavby a cesty oddělené)?
7. Mají mít řády vlastní složky, nebo stačí údaj u čeledi?
8. Mají nerostné suroviny analogickou hierarchii (třída → skupina → minerál/hornina)? Návrh je v [Suroviny/_PARAMETRY.md](Suroviny/_PARAMETRY.md). Při přechodu do katalogu materiálů spíš jako značka — sloučení složek je další krok.
9. **Rozhodnuto (t1161 / t1162, upřesněno 3. 12. 2026 / t1213, t1215, t1216, t1217):** body do dovedností; **každý atribut má vlastní fond** (5 × hodnota atributu na 1. úrovni, + táž hodnota na každé sudé). Pravidlo je **dočasné**. Úroveň postavy otevírá učení některých [povolání](Postava/Povolani_PARAMETRY.md); dovednosti se učí navíc. Atribut je **stupeň + bonus**; ostatní hodnoty z pěti atributů a tabulek (tabulky později). Rasy a nestvůry sdílejí definici druhu oddělenou od instance; hratelné i jiné rasy než člověk. Nestvůra, NPC i postava se skládají z modulů; nestvůra je zvěř nebo humanoid plus hrozba. Životaschopnost je obdoba úrovně (**zatím 1 : 1**). Přesvědčení: osa dobro / zlo, **−100 … +100**, pět pojmenovaných pásem s **prozatím schválenými** hranicemi (t1216); u zvěře výchozí **0**. Zkušenosti z všemožných činností zvyšují hlavní úroveň; při vzestupu stejné fondy u postavy i NPC, u hráče body rozděluje hráč, u NPC plán podle **zaměření**. Otevřené: mapování dovedností na atributy, seznam zaměření a pravidlo rozdělení v rámci zaměření, váhy činností, růst atributů, **zapomínání** a volný **respec**, zda zvěř vždy zapojuje přesvědčení, seznam ras a odvozených hodnot, prahy použitelnosti, vzorec životů. Viz [Principy postavy](Principy/Postava_PRINCIPY.md).
10. **Rozhodnuto (t1161):** herní skóre je volitelná minihra; bez ní platí default z dovednost × nářadí, úspěch může výsledek zvednout nad default. Otevřené: tvar bonusu, strop nástroje vs. minihra, riziko neúspěchu, rozsah, NPC — viz [Kvalita](Spolecne/Kvalita_PARAMETRY.md).
11. Vidí specialista části organismu už v terénu, nebo až při zpracování? Jsou lektvary a nápoje dvě skupiny?
12. **Rozhodnuto (t1202):** jednotný katalog materiálů, jeden model postupů, jednoduchá šarže, rozložitelnost, rudy obecně. Otevřené: které zdroje jsou **výjimkou** z rozložitelnosti; kdy sloučit složky položek; jak postupy souvisí s tím, že **úroveň postavy otevírá povolání** (dovednosti nad rámec).
