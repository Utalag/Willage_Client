# Resources — herní obsah Willage

Stav: **návrh kostry**, čeká na Jana. Složka popisuje herní obsah jako data: skupiny, společné parametry a vazby mezi skupinami. Není to návrh vzhledu ani implementace.

Aktuální herní koncept (větev `koncept-hra-vegetace`, geologie odložená): rovná plocha, jedna vrstva, objekty nad terénem, bez kopání a podzemních vrstev. Vegetace je už modelovaná jako data. Tahle dokumentace z toho vychází a rozšiřuje ho o další skupiny; čísla a pravidla, která v kódu ještě nejsou, jsou označená jako návrh.

## Konvence

### Jednotky

- Délky a vzdálenosti jsou v **metrech**. V názvech parametrů, které už v kódu existují, zůstává přípona `M` (`SirkaM`, `OkrajM`, `PolomerKmeneM`).
- Úhly v existujícím kódu rostlin jsou v **radiánech** (`YawRad`). Jestli mají datové soubory používat stupně, je otevřená otázka.
- Objem vody: **litry** a **m³** (1 m³ = 1000 l), stejně jako ve studii vody a v `jednotky.gd` (E94).
- Herní jednotka `hj` (0,25 m) z E89 platí v prototypu ostrova pro kopání, stavby a výšku postavy (1,75 m = 7 hj). V konceptu rovné plochy se zatím počítá v metrech. Zda se `hj` použije i tady, je otevřená otázka.
- Blok v konceptu hry je **128 m** (`TerenRovina.BlokM`), výchozí plocha 256 × 256 m. To není totéž co blok 8 m v `jednotky.gd` u geologického prototypu — nezaměňovat.

### Identifikátory

- **Suroviny a produkty rostlin:** stabilní `Id` ve `snake_case`. Kde už klíč existuje ve studii těžby (`tezba-studie/data/horniny_tezba_navrh.json`), použije se stejný (`pisek`, `jil`, `hlina`, `ruda_med`, `ruda_zelezo`).
- **Druhy rostlin v C#:** zůstávají PascalCase, jak jsou v kódu (`Listnac`, `Jehlicnan`, `Ker`, `Kvetiny`, `FazeRustu.Sazenice` / `Mlady` / `Dospely`).
- `Id` se po zveřejnění nemění. Zobrazovaný `Nazev` se smí upravit.

### Definice jako data

Každá položka je definice (druh) oddělená od instance ve světě. Stejný přístup jako u `Rostlina` (data) a MultiMesh (zobrazení). Nové položky se přidávají daty, ne novým kódem.

### Soubory

V každé skupině (a podskupině rostlin) je právě jeden sjednocující soubor **`_PARAMETRY.md`**. Vypisuje parametry, které položky skupiny mohou mít (název, typ, jednotka, rozsah nebo výchozí hodnota, význam), a k čemu se vážou.

Konkrétní položky jsou zatím jen u skupin, které rozepisujeme napřed: **Suroviny** a **Rostliny** (včetně produktů). Ostatní skupiny zůstávají kostrou. Příklad v kostře je vždy označený jako *příklad / návrh*, není to rozhodnutí.

### Vazby

Vazba je odkaz `Skupina.Id` (případně podskupina). Typické směry jsou v tabulce skupin níže a v jednotlivých `_PARAMETRY.md`.

## Skupiny

| Složka | Obsah | Stav |
|---|---|---|
| [Suroviny](Suroviny/_PARAMETRY.md) | jen nerostné a anorganické suroviny (kámen, hlína, jíl, písek, rudy, voda, …) | podrobné, první na řadě |
| [Rostliny](Rostliny/_PARAMETRY.md) | rostliny a jejich produkty (dřevo, plody, zrno, vlákna) | podrobné, druhé na řadě |
| [Prostredi](Prostredi/_PARAMETRY.md) | terén, kamera, světlo, později den a noc, voda ve světě, počasí | kostra |
| [Postava](Postava/_PARAMETRY.md) | pohyb, inventář, nosnost | kostra |
| [Naradi](Naradi/_PARAMETRY.md) | nástroje k těžbě, sklizni a stavbě | kostra |
| [Vybaveni](Vybaveni/_PARAMETRY.md) | oblečení, batoh, nošené předměty mimo zbraně a nářadí | kostra |
| [Budovy](Budovy/_PARAMETRY.md) | stavby, dílny, sklady, recepty | kostra |
| [NPC](NPC/_PARAMETRY.md) | vesničané, práce, potřeby | kostra |
| [Nestvury](Nestvury/_PARAMETRY.md) | zvířata a hrozby | kostra |
| [Zbrane](Zbrane/_PARAMETRY.md) | zbraně a vztah k nestvůrám | kostra |

## Jak se skupiny vážou

- **Prostředí** nese terén, na který se staví rostliny a budovy. Voda ve světě (tok, studna, hladina) je zdroj suroviny `voda`.
- **Rostliny** rostou na terénu. Sklizeň dává **produkty rostlin** (dřevo, plody, zrno, vlákna), ne položky skupiny Suroviny.
- **Suroviny** se berou z terénu nebo vodního tělesa (později i z povrchových objektů). Nesměšovat s dřevem a vlákny.
- **Nářadí** určuje, čím jde surovina nebo rostlina získat (sekera → dřevo, motyka → záhon, krumpáč → kámen a rudy).
- **Budovy** spotřebovávají suroviny a produkty rostlin podle receptu; některé budovy suroviny a produkty dále zpracovávají nebo skladují. NPC mají v budovách práci.
- **Postava** nese inventář (suroviny, produkty, nářadí, vybavení, zbraně).
- **Vybavení** se navléká nebo nese v slotech postavy (a později NPC).
- **Zbraně** se vážou na **nestvůry** (poškození, dosah). Dokud není rozhodnutý rozsah boje, je to jen místo v tabulce.

## Co sem nepatří

Katalog hornin, výnosy buněk a výrobní jednotky studie těžby zůstávají ve `tezba-studie/` a v `docs/sjednoceni/materialy.csv`. Sem se z nich přebírají jen **identifikátory a názvy** surovin, které mají být herním předmětem. Geologie je teď odložená; kopání v aktuálním konceptu hry není.

## Otevřené otázky (společné)

1. Sjednotit později identifikátory na jeden styl (`snake_case` u dat, PascalCase u C# enumů), nebo nechat obojí a držet převodní tabulku?
2. Jak přesně se herní suroviny napojí na `Material.Id` / `materialy.csv`, až se vrátí kopání a vrstvy terénu?
3. Mají se stavby a postava počítat v metrech, nebo v `hj` (0,25 m)?
4. Jaký je první rozsah hry (spíš stavba vesnice, přežití, nebo i boj)? Od toho se odvíjí hloubka NPC, nestvůr a zbraní.
5. Inventář: sloty, hmotnost, objem, nebo kombinace?
6. Cesty: podskupina budov, nebo vrstva prostředí (v `docs/sjednoceni` jsou stavby a cesty oddělené)?
