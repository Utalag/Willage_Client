# Datový model ECSS a Organismu

Stav: kostra a první část, definuje se postupně s Janem po částech.
Základem a seznamem jsou moduly M01 až M20. V modulech M01 až M06 už
je část hodnot definovaná v kódu a specifikaci, chybějící věci jsou
u každého modulu pojmenované. Moduly M07 až M20 jsou zatím osnova.

Dokument leží v `ecss/` jako `DATOVY_MODEL_ECSS.md` (přesun schválil
Jan 2026-12-16), v `organismus/` na něj zůstává odkaz. Věcně jde
o **datový model ECSS** [R]: ECSS sbírá mnoho reálných dat, indexuje
je a převádí na herní data. Katalogová a herní data proto musí být
oddělená a nesmí se smíchat; do hry se exportuje jen **herní datový
balíček**. Katalog, indexaci a převod vlastní ECSS, zatímco moduly
M01 až M20 jsou konzumenti exportovaného herního balíčku. Dokument
odkazuje na ucelený koncept ECSS, studii využití ECSS a inventář
parametrů, nenahrazuje je.

Účel: definovat celý datový model od základních hodnot po dopočítané,
s provázáním a logikou výpočtů, od fyzické po duševní část, aby
z něj herní logika měla z čeho čerpat. Je to **datový model ECSS
s oddělenou katalogovou a herní vrstvou**: katalog ECSS sbírá reálná
data a indexuje je, převodník z nich vytváří samostatné herní
parametry a exportuje herní datový balíček, ze kterého Organismus
skládá definici druhu, jedince a runtime stav pro herní logiku.
Data se člení do čtyř skupin: **herní, popisná, katalogová a pomocná**
(sekce 0.1). U každé hodnoty se označuje skupina dat, druh hodnoty,
zdroj, jednotka, úroveň, vzorec nebo logika, provázání, herní použití
a povinnost: povinná, volitelná nebo popisná, včetně toho, co se
stane, když chybí. Popisná chybějící hodnota je neznámá a nikdy se
nedosazuje nula. Neaplikovatelné prostředí pohybu je prázdné, ne nula.

## Graf závislostí vrstev

Zdroj diagramu: [diagramy/datovy-model-zavislosti.mmd](diagramy/datovy-model-zavislosti.mmd).

```mermaid
flowchart TD
    subgraph KatalogovaVrstva["Katalogová vrstva ECSS: reálná data a indexace"]
        Model["Katalogová: model ECSS<br/>vlastnosti, metriky, kotvy, váhy, slovníky"]
        Katalog["Katalogová: katalog ECSS<br/>reálné a odhadnuté hodnoty druhu, anatomie"]
        Index["Katalogová: index a rozsah<br/>průměr druhu a rozptyl individuality"]
        Model --> Katalog
        Katalog --> Index
    end
    subgraph Prevod["Převod a export ECSS: jediná hranice vrstev"]
        Adapter["Pomocná: převodník a exportér<br/>mapování katalogových parametrů<br/>na nové herní parametry"]
        Odchylky["Pomocná: evidované odchylky<br/>herní doladění nad výchozí hodnotou"]
        Balicek["Herní datový balíček druhu<br/>jen herní parametry<br/>generovaný preset"]
        Adapter --> Balicek
        Odchylky --> Balicek
    end
    subgraph HerniVrstva["Herní vrstva: Organismus a hra"]
        Definice["Herní: definice druhu<br/>konfigurace modulů M01 až M20"]
        Genetika["Herní a pomocná: genetika a semeno jedince"]
        Jedinec["Herní: hodnoty jedince<br/>z rozsahu a dědičnosti"]
        Instance["Herní: instance a runtime stav<br/>potřeby, vnímání, činnost, zdraví"]
        Dopocet["Herní: dopočítané hodnoty<br/>volné části, bonusy, nosnost"]
        Popisna["Herní popisná data<br/>název, vzhled, popis pro prezentaci"]
        Hra["Herní logika<br/>rozhodování, boj, interakce, UI"]
        Definice --> Jedinec
        Genetika --> Jedinec
        Jedinec --> Instance
        Instance --> Dopocet
        Definice --> Dopocet
        Definice --> Popisna
        Popisna --> Hra
        Dopocet --> Hra
        Instance --> Hra
    end
    Pomocna["Pomocná mimo herní balíček<br/>provenience, otisky, validace, debug"]
    Index --> Adapter
    Balicek --> Definice
    Pomocna -.-> Katalog
    Pomocna -.-> Adapter
```

## Anatomie objektově: tvar těla

Zdroj diagramu: [diagramy/anatomie-objektova.mmd](diagramy/anatomie-objektova.mmd).
Pevné skupiny jsou enum v datech modelu, každá skupina může mít více
instancí. Uvnitř objektu jsou části, ztráta objektu znamená ztrátu
jeho částí.

```mermaid
flowchart TD
    Telo["Tělo organismu"]
    Hlavy["Skupina hlava<br/>1 až n instancí"]
    Trup["Skupina trup"]
    Koncetiny["Skupina končetina<br/>n instancí"]
    Ocas["Skupina ocas"]
    Kridla["Skupina křídlo"]
    Ploutve["Skupina ploutev"]
    Chapadla["Skupina chapadlo"]
    HlavaCast["Části hlavy<br/>ústa, zuby, parohy, rohy<br/>oči, uši, nos"]
    KoncCast["Části končetiny<br/>drápy, kopyta, prsty"]
    TrupCast["Části trupu<br/>kůže, srst, krunýř, obrana"]
    Dopocet["Dopočty nad tělem<br/>volné části, smysly, útok<br/>vitalita, pohybové orgány"]
    Telo --> Hlavy
    Telo --> Trup
    Telo --> Koncetiny
    Telo --> Ocas
    Telo --> Kridla
    Telo --> Ploutve
    Telo --> Chapadla
    Hlavy --> HlavaCast
    Koncetiny --> KoncCast
    Trup --> TrupCast
    HlavaCast --> Dopocet
    KoncCast --> Dopocet
    TrupCast --> Dopocet
```

Stav: pracovní podklad k postupnému definování, 2026-12-16. Větev
`ecss-konsolidace`. Tento soubor nic v repu nemění a sám o sobě nic
nerozhoduje.

Rozsah podle upraveného zadání Jana: základem jsou moduly M01 až M20
jako seznam; definujeme postupně a nemusí to být v pořadí modulů.

- **Plně rozepsané:** kostra vrstev a vlastnictví hodnot, seznam modulů
  M01-M20, identita a taxonomie (M01), fyzické tělo s objektovou
  anatomií, rozměry a základní vlastnosti ECSS (M02).
- **Podle kódu a specifikace, s pojmenovanými chybějícími věcmi:**
  M03 potřeby a výživa, M04 vnímání, M05 pohyb a M06 rozhodování
  a činnosti. V M01-M06 už je většina definovaná, chybí jen pár věcí.
- **Jen osnova:** moduly M07-M20. Definovat se budou postupně, proto tu
  nejsou jejich plné tabulky.
- U každé hodnoty je povinnost **povinná**, **volitelná** nebo
  **popisná** a co se stane, když chybí: výchozí hodnota, neznámé,
  nebo neaplikovatelné. Ne všechny údaje jsou povinné a část je jen
  popisného charakteru.

Zdroje: `ecss/INVENTAR_PARAMETRU.md`, `ecss/KONCEPT_ECSS.md`,
`ecss/STUDIE_VYUZITI_V_ORGANISMU.md`, `ecss/PLAN_ECSS_REZ2.md`,
`ecss/model/model.json`, `ecss/katalog/*.json`,
`ecss/diagramy/README.md`, `organismus/Spolecne.md`,
`organismus/M01_identita/M01_identita.md`,
`organismus/M02_telo_atributy/M02_telo_atributy.md`, specifikace
M03-M06, pro osnovu specifikace M07-M20 a
`organismus/navrhy/koncept-zbrane-a-boj.md`. Úplný seznam zdrojů je
v sekci 8.

## Jak číst značení

Stav hodnoty je uvedený u jejího názvu:

- **[R] rozhodnuté** - rozhodnutí Jana nebo závazná specifikace v repu.
- **[N] návrh** - tvar nebo pravidlo k rozhodnutí, v repu zatím není
  závazné. Sem patří i objektová anatomie z tohoto zadání: je to Janův
  směr pro tento podklad, ale v kódu a datech repa zatím není.
- **[P] pracovní hodnota** - číslo nebo kalibrace existuje, ale není
  doladěná ani nesmí být čtená jako měření či konečné rozhodnutí.
- Kombinace, například **[R/P]**, znamená rozhodnutý mechanismus
  s pracovními čísly.

Druh hodnoty v tabulkách:

| Druh | Význam | Ukládá se jako zdroj pravdy? |
| --- | --- | --- |
| základní | Vstupní údaj katalogu, modelu nebo konfigurace v přirozené jednotce či jako výčet. | Ano, u vlastníka uvedeného v tabulce. |
| odvozená | Hodnota vzniklá transformací při generování presetu nebo vytvoření jedince, například adaptér ECSS → parametr modulu. | Ano v generovaném presetu či instanci, ale vždy dohledatelně ze základních vstupů, verze a odchylek. |
| dopočítaná | Hodnota spočítaná ze základních a runtime hodnot při čtení. | Ne. Případná cache není zdroj pravdy a musí jít kdykoli přepočítat. |
| runtime | Stav konkrétního jedince nebo světa, který se mění během simulace. | Ano, v instanci nebo ve světě podle vlastníka. |

Skupina dat je druhý sloupec tabulek první části (M01 a M02) a říká,
k čemu hodnota slouží: **herní**, **popisná**, **katalogová** nebo
**pomocná** (definice v sekci 0.1). Skupina dat a povinnost jsou dvě
různé osy a nesmí se plést, i když se obě mohou jmenovat „popisná“:
skupina popisná říká účel (popis a prezentace), povinnost popisná
říká chování při chybění (hodnota se nedosazuje a simulaci neřídí).
Herní hodnota může být volitelná, katalogová povinná a popisná
hodnota může být v katalogu povinná, například název druhu.

Povinnost hodnoty je poslední sloupec každé tabulky hodnot:

- **povinná** - bez ní se definice druhu nenačte, entita nesestaví
  nebo hodnota nejde spočítat. Chybění je chyba validace, nikdy tichá
  náhrada. U dopočítané hodnoty to znamená: vstupy jsou povinné
  a výsledek vždy existuje.
- **volitelná** - hodnota smí chybět a tabulka říká, co platí místo ní:
  výchozí hodnota, odvození z jiné hodnoty, nebo že se příslušná
  schopnost či modul na tvora nevztahuje.
- **popisná** - hodnota slouží popisu, srovnání a validaci, sama
  neřídí simulaci. Když chybí, je **neznámá**: nesmí se dosadit nula
  ani odhad bez označení a u ECSS profilu snižuje pokrytí.

Co se stane, když hodnota chybí, má tři podoby a tabulka je vždy
pojmenuje: **výchozí hodnota** (platí uvedená náhrada), **neznámé**
(hodnota se neví, dopočty z ní jsou také neznámé a pokrytí klesá),
nebo **neaplikovatelné** (hodnota se na tvora či prostředí nevztahuje,
neexistuje a pokrytí nesnižuje; typicky prostředí pohybu, ve kterém se
tvor nepohybuje, nebo atribut mimo sadu druhu).

Úroveň hodnoty: **druh** (definice druhu), **jedinec** (vrozená
a neměnná či pomalu se měnící složka konkrétního jedince, typicky
genetika), **instance** (aktuální stav jedince ve světě) a **prostředí**
(svět, předměty, terén, čas). „Jedinec“ a „instance“ se v repu někdy
používají volně; pro datový model je důležité je držet odděleně, protože
genetika jedince se nemění zraněním, zatímco instance ano.

---

## 0. Kostra: vrstvy hodnot, tok dat a vlastnictví

### 0.1 Oddělení katalogových a herních dat a členění do skupin [R]

Datový model ECSS má dvě oddělené datové vrstvy a převod mezi nimi
[R]:

1. **Katalogová vrstva** sbírá mnoho reálných dat o druzích v přirozených
   jednotkách, s proveniencí, nejistotou a rozsahem. Patří sem i odhady
   a smyšlené druhy, vždy označené jako takové. Katalogová data se
   nebalancují pro hru a neobsahují runtime stav.
2. **Indexace** nad katalogem normalizuje dílčí metriky, agreguje
   vlastnosti, počítá index jako průměr druhu, rozsah individuality,
   kategorie a pořadí a validuje lapsy. Indexace je pořád katalogová
   vrstva, ne herní data.
3. **Převod** je jediná hranice mezi vrstvami. Převodník bere katalogové
   parametry a indexy, uplatní evidované herní odchylky a vytvoří
   **nové herní parametry**. Mapování, vzorce a důvody odchylek žijí
   v převodu jako pomocná data ECSS.
4. **Herní vrstva** obsahuje jen herní parametry definice druhu,
   jedince, instance a dopočtů. Do hry se exportuje jen **herní datový
   balíček druhu**, dnes generovaný preset. Hra katalog ECSS nečte,
   katalogové parametry v balíčku nejsou a herní logika na ně neodkazuje.

Vrstvy se nesmí smíchat ani zpětně: herní doladění nepřepisuje reálná
katalogová data, ale zapisuje se jako evidovaná odchylka v převodu.
Změna katalogového parametru sama nemění význam herního parametru;
změna se do hry dostane až novým exportem balíčku. Provenience, verze,
otisky, validační nálezy a mapování zůstávají pomocná data mimo obsah
herního balíčku; balíček může nést jen technickou hlavičku s verzí
a otiskem pro kontrolu původu, herní logika ji nečte jako parametr.

**Pravidlo nového herního parametru i při převodu 1:1 [R].** I když
katalogová hodnota může být pro hru stejná, zavede se pro ni nový
herní parametr s vlastní definicí. Katalogový parametr se do hry
přímo neexportuje a herní parametr není alias katalogového. Nový
herní parametr má vlastní `Id`, název, typ, jednotku, povolený rozsah,
výchozí hodnotu, povinnost, vlastníka v modulech M01 až M20, popis
a provázání na dopočty a herní logiku. Jednotka i číselná hodnota
mohou být shodné, shoda je výsledek převodu, ne sdílená definice.
Vazba „katalogový zdroj → herní parametr“ se eviduje jen v mapování
převodníku, aby šel balíček znovu vygenerovat a zkontrolovat.

Každá hodnota se navíc řadí do jedné ze čtyř skupin podle toho,
k čemu slouží. Skupina popisuje roli hodnoty uvnitř její vrstvy.
V tabulkách první části je u některých hodnot zápis „katalogová →
herní“ nebo „pomocná → herní“: šipka neznamená přesun téže hodnoty,
ale převod, při kterém vznikne samostatný herní parametr podle
pravidla 1:1 výše.

| Skupina | Definice | Kde žije | Příklady | Kdo ji čte |
| --- | --- | --- | --- | --- |
| **herní** | Samostatné herní parametry a hodnoty, podle kterých simulace a herní logika rozhodují a jednají: exportovaný herní datový balíček, definice druhu pro moduly, hodnoty jedince, runtime stav a dopočty, které logika používá. Bez nich hra neběží nebo rozhoduje jinak. | herní datový balíček, `OrganismDefinition`, `OrganismGenetics`, `OrganismInstance`, dopočty při čtení | `SpeciesId`, štítky, nebezpečnost, atributy a bonusy, rozměry jedince, stav objektu těla, volné části | moduly M01-M20, rozhodování M06, boj, svět, Godot |
| **popisná** | Data pro popis, pojmenování, vzhled a prezentaci tvora. Sama neřídí simulaci; jakmile ji začne číst herní logika, přestává být jen popisná a přeřadí se mezi herní. Popisná data existují v obou vrstvách odděleně: katalogový popis zůstává v katalogu a do hry se exportuje nový herní popisný parametr, i při shodném textu 1:1. | katalog ECSS, herní datový balíček, definice druhu, instance, prezentace | název druhu, jméno jedince, šířka těla dokud ji nečte pohyb, podíl hmotnosti objektu dokud ho nečte zdraví a kořist, vzhled části těla | UI, logy, debug harness, srovnání druhů |
| **katalogová** | Reálná, odhadnutá a smyšlená data druhu v katalogu ECSS a jejich indexace: model vlastností a metrik, kotvy, váhy, slovníky, surové hodnoty druhu, index a rozsah individuality, šablona anatomie. Je to zdroj pro převod, ne herní parametr a ne runtime stav. | `ecss/model/model.json`, `ecss/katalog/*.json`, indexace ECSS | `entity_type`, příznaky humanoida a specialisty, metriky Síly a Čichu, rozsahy rozměrů, index a kategorie vlastnosti | převodník ECSS, validace, export herního balíčku a generování jedince |
| **pomocná** | Data, která drží model a převod pohromadě, ale sama nejsou obsahem tvora ani herního balíčku: provenience, verze a otisky, validace a lapsy, mapování katalogových parametrů na herní, evidované odchylky, generování a debug výstupy. Bez nich by nešlo poznat původ hodnot ani opakovat export. | katalog ECSS, převodník a exportér, hlavička herního balíčku, záznam jedince, nástroje | provenience a verze presetu, semeno jedince, sprint v délkách těla jako kontrolní poměr, počty objektů a částí pro přehled těla | validace, generátor, debug harness, audit a testy |

Pravidla členění:

1. **Jedna primární skupina a jedna vrstva.** Parametr patří buď do
   katalogové, nebo do herní vrstvy. Převod mezi vrstvami vždy vytváří
   nový parametr cílové vrstvy; šipka „katalogová → herní“ označuje
   mapování dvou různých parametrů, ne jeden parametr ve dvou vrstvách.
2. **Skupina není povinnost.** Herní hodnota smí být volitelná
   (nebezpečnost s výchozí hodnotou), katalogová povinná
   (`entity_type` v katalogu) a popisná hodnota povinná v katalogu
   a popisná v Organismu (název druhu). Povinnost popisná znamená jen
   chování při chybění, ne účel hodnoty.
3. **Popisná data nesmí tiše řídit hru.** Když prezentace začne
   ovlivňovat rozhodování, například vzhled na sociální reakce, hodnota
   se vědomě přeřadí mezi herní a dostane pravidla jako ostatní herní
   hodnoty.
4. **Pomocná data se neukládají jako obsah tvora.** Otisk, provenience
   a lapsy patří ke zdroji a ke generování; runtime stav jedince je
   nenese, jinak by se pomocná data míchala s herními.
5. **Do hry vstupuje jen herní datový balíček.** Herní logika katalog
   ECSS za běhu nečte a katalogový parametr se do balíčku nekopíruje
   jako tentýž parametr. I převod 1:1 vytvoří nový herní parametr.
6. **Herní balancování se nevrací do katalogu.** Doladění pro hru je
   evidovaná odchylka v převodu; reálná katalogová data se kvůli hře
   nepřepisují, aby zůstala použitelná pro indexaci a jiný převod.

### 0.2 Tok od katalogu k herní logice [R]

```text
model ECSS (metriky, kotvy, váhy, číselníky anatomie)
  + katalog ECSS (surové hodnoty druhu s proveniencí)
  -> normalizace dílčích metrik na skóre 0-1000
  -> agregace do souhrnných vlastností, indexy, rozsahy, kategorie
  -> převodník Willage (nové herní parametry modulů, i při převodu 1:1)
  -> evidované herní odchylky nad výchozími herními hodnotami
  -> export herního datového balíčku druhu (generovaný preset)
  -> OrganismDefinition (definice druhu pro moduly M01-M20)
  -> generování jedince ze semene a rozsahů -> OrganismGenetics
  -> OrganismInstance (runtime stav modulů)
  -> dopočítané hodnoty při čtení
  -> herní logika (rozhodování M06, činnosti, boj, svět, Godot)
```

Závazné zásady tohoto toku:

1. **ECSS není modul simulace.** Je to katalog druhů, škály a převodník.
   Směr závislostí je jednosměrný: jádro ECSS nezná Organismus, adaptér
   zná obojí, Organismus nezná ECSS a za běhu katalog nečte.
2. **Surová hodnota není skóre.** Hmotnost, rychlost, dosah či energie
   zůstávají v přirozených jednotkách. Skóre patří schopnostem
   a srovnání; fyziku adaptér přebírá ze surových hodnot.
3. **Herní datový balíček je jediná cesta hodnot druhů do Organismu.**
   Generovaný preset je dnešní podoba balíčku. Katalogové parametry
   v něm nejsou; i stejná hodnota je v balíčku jako nový herní
   parametr. Ruční doladění je evidovaná odchylka s důvodem v převodu,
   ne přepis katalogu ani výstupu.
   Dnešní ruční `ReferenceCreatures` v testech jsou pracovní testovací
   data, ne druhý zdroj pravdy; přepnutí testů na generované presety je
   samostatné rozhodnutí po srovnání.
4. **Skóre se nestává runtime bonusem.** Do simulace vstupují surové
   hodnoty, kapacity, prahy a parametry modulů, ne holé skóre ECSS.
5. **Neznámá hodnota není nula.** Chybějící údaj snižuje pokrytí profilu.
   Neaplikovatelné prostředí pohybu není nula ani neznámá hodnota:
   vlastnost pro dané prostředí prostě neexistuje.
6. **Každá hodnota i kotva nese provenienci:** měřená, odhadnutá nebo
   smyšlená, se zdrojem. Odhad se nesmí tvářit jako měření.
7. **Základní kapacita druhu, rozvinuté schopnosti jedince a aktuální
   výkon se drží odděleně.** Únava, zranění ani věk nepřepisují katalog
   druhu; patří do instance a do dopočtů efektivních hodnot.
8. **Jeden vlastník hodnoty.** Každý stavový klíč vlastní právě jeden
   modul; ostatní moduly čtou přes rozhraní nebo volají operaci
   vlastníka, nikdy nezapisují do cizího stavu přímo.

Příklady převodu:

| Katalogový parametr | Převod | Nový herní parametr | Co se neexportuje |
| --- | --- | --- | --- |
| `mass_kg` [P], typická hmotnost druhu v kg s proveniencí a rozsahem | 1:1, stejné číslo i jednotka | `MassKg`, herní parametr M02 s vlastním povoleným rozsahem, výchozí hodnotou a provázáním na nosnost, pohyb a kořist | katalogové `mass_kg`, jeho provenience, rozsah individuality a validační lapsy |
| název druhu v katalogu, například „vlk obecný“ | 1:1, stejný text | `DisplayName`, herní popisný parametr M01 pro UI a logy; stabilní herní klíč dál nese samostatné `SpeciesId` | katalogový název jako zdroj pravdy pro hru a katalogové poznámky k názvu |
| `daily_energy_kj`, `stomach_capacity_kj` a tok trávení v kJ | přepočet na herní čas a škálu potřeb podle pravidel M03, případně evidovaná odchylka | herní parametry výživy, například denní potřeba, kapacita žaludku a rychlost příjmu v jednotkách a rozsazích definovaných herním modelem | surové kJ hodnoty, indexy vlastností a katalogové poměry, ze kterých se přepočet odvodil |
| skóre vlastnosti 0-1000 a index druhu | přepočet nebo odvození herní kapacity, prahu či náhledu stupně podle herního systému; holé skóre se nekopíruje | samostatný herní atribut, kapacita nebo práh modulu s vlastní škálou a významem | skóre, kategorie, pořadí a kotvy katalogové indexace |
| šablona anatomie druhu v katalogu | převod struktury na herní objekty těla, i když skupiny a počty zůstanou stejné | herní anatomický profil druhu pro M02 a později zdraví a boj, s vlastními objekty, funkcemi a dopočty | katalogová šablona jako sdílený objekt a katalogové poznámky k částem těla |

### 0.3 Vlastnictví vrstev

| Vrstva / objekt | Co vlastní | Co nevlastní | Stav |
| --- | --- | --- | --- |
| Model ECSS (`ecss/model/model.json`, dnes `ecss-model-2a-2`) | Definice vlastností a metrik, jednotky, směry, kotvy, váhy, kategorie, číselníky anatomie, minimální pokrytí. | Hodnoty konkrétních druhů, herní škálu, runtime stav. | [R] mechanismus, [P] kalibrace |
| Katalog ECSS (`ecss/katalog/*.json`) | Druhový profil: identifikátor, jméno, typ entity, štítky, surové hodnoty s proveniencí, rozsahy, anatomický profil druhu. | Jedince, herní doladění, simulaci. | [R] tvar, [P] hodnoty; dnes 5 entit |
| Převodník a exportér ECSS → Willage | Mapování katalogových parametrů a indexů na nové herní parametry modulů, přepočty i převody 1:1, náhled stupňů, evidované odchylky, export herního datového balíčku a přehledu škál. | Zdrojový katalog ECSS (nepřepisuje ho), herní runtime. Katalogové parametry do balíčku přímo nekopíruje. | [R] |
| Herní datový balíček druhu | Jen herní parametry druhu pro moduly M01 až M20, včetně herních popisných parametrů vytvořených převodem. Dnes generovaný preset. | Katalogové parametry, indexy, kotvy, provenience a mapování; ty zůstávají v ECSS a převodu. Technická hlavička s verzí a otiskem není herní parametr. | [R] princip, [N] konečný formát balíčku |
| `OrganismDefinition` | Sdílená definice druhu pro moduly: identita druhu, anatomie, atributy, potřeby, výživa, vnímání, pohyb a později další moduly. Jeden záznam na druh. | Konkrétního jedince, jeho zranění, polohu ani potřeby. | [R] pro M01-M06; sloty M07-M20 chybí [N] |
| `OrganismGenetics` | Vrozené odchylky jedince od druhu: semeno, faktory a vygenerované základní hodnoty jedince. Jeden záznam na jedince. | Aktuální stav, naučené dovednosti, zranění. | Tvar [R], obsah dnes prázdný slot; naplnění z rozsahů [N] |
| `OrganismInstance` | Konkrétní jedinec ve světě: odkazy na definici a genetiku, složený runtime stav zapojených modulů (`ModuleSet`). | Definici druhu (jen odkazuje), světové objekty. | [R] |
| Modul (např. `identita`, `anatomie`, `atributy`) | Své stavové klíče, svou část definice druhu, svou genetickou korekci a operace nad nimi. Povinné jsou `identita` a `atributy`. | Klíče jiných modulů; cizí hodnoty jen čte. | [R] |
| Svět / prostředí | Poloha v prostoru nad rámec modulu pohybu, terén, světové objekty a předměty, skupiny, čas, počasí, zdroje potravy a vody, mrtvoly jako zdroje světa. | Vnitřní stav organismu. | [R] dělení, konkrétní tvar [N] |
| Herní logika (M06, činnosti, Godot) | Výběr činnosti, provádění záměru, prezentaci. Čte dopočítané a runtime hodnoty. | Základní hodnoty druhu; nemění je, jen přes operace vlastníků mění runtime stav. | [R] |

### 0.4 Schéma definice parametru [R jako dokumentace, N jako runtime struktura]

Každý parametr modelu má mít popsané: `Id`, `Name`, `Layer`
(katalogová / převod / herní), `DataGroup`
(herní / popisná / katalogová / pomocná, sekce 0.1), `Category`,
`DataType`, `DefaultValue`, `MinValue`/`MaxValue`, `Unit`,
`AllowedValues`, `IsSpeciesSpecific`, `IsInherited`, `Owner`
(`Species` / `Genetics` / `Instance`), `Storage` (`stored` /
`computed`) a `Description`. Schéma je odsouhlasené jako dokumentace,
runtime struktura zatím neexistuje. Definice mapování v převodu navíc
nese `SourceCatalogParameterId`, `TargetGameParameterId`,
`ConversionKind` (`identity` pro převod 1:1, `recalculated`,
`derived`, `manual`) a případnou evidovanou odchylku; tyto vazby jsou
pomocná data převodu a do herního balíčku se neexportují jako
závislost herního parametru na katalogu. Tabulky v tomto podkladu jsou
praktickým naplněním tohoto schémata pro první část modelu: sloupec
„skupina dat“ odpovídá `DataGroup`, sloupec „úroveň“ odpovídá `Owner`, sloupec „druh“ rozlišuje `stored` základní
a runtime hodnoty od `computed` dopočítaných a od odvozených hodnot
generovaných při vzniku presetu či jedince.

Pravidlo pro výčet versus katalog: pevná stabilní množina, jejíž změna
znamená změnu kódu, je **enum**; množina rozšiřitelná daty bez změny
kódu je **katalog** (klíče v datech modelu). Tohle rozlišení bude
důležité u skupin anatomie, viz sekce 2.1 a rozhodnutí D1 v sekci 7.

### 0.5 Kostra: seznam modulů M01-M20

Základem datového modelu je seznam modulů M01 až M20. Každý modul má
svou část definice druhu, genetickou korekci a část instance; entita je
sada zapojených modulů (`ModuleSet`). Povinné jsou `identita` (M01)
a `atributy` (M02), ostatní moduly jsou volitelné podle druhu tvora:
kámen nemá potřeby ani smysly, zvíře nemá povolání. Když modul v sadě
chybí, jeho hodnoty jsou neaplikovatelné.

| Modul | Id modulů | Oblast | Kód | Kde je v tomto podkladu |
| --- | --- | --- | --- | --- |
| M01 Identita | `identita` | fyzická základna | ano | sekce 1, plně |
| M02 Tělo a atributy | `anatomie`, `atributy` | fyzická | ano | sekce 2-4, plně |
| M03 Potřeby a výživa | `potreby`, `vyziva` | fyzická | ano | sekce 5.1, podle kódu a chybějící věci |
| M04 Vnímání | `vnimani` | fyzická | ano | sekce 5.2, podle kódu a chybějící věci |
| M05 Pohyb | `pohyb` | fyzická | ano, jen pozemní | sekce 5.3, podle kódu a chybějící věci |
| M06 Rozhodování a činnosti | `rozhodovani`, `cinnosti` | herní logika nad fyzickým modelem | ano, řezy 1-5 v main | sekce 5.4, podle kódu a chybějící věci |
| M07 Preference a rozvrh | `preference`, `rozvrh` | duševní | ne | sekce 6, osnova |
| M08 Paměť | `pamet` | duševní | ne | sekce 6, osnova |
| M09 Sociální vazby | `socialni_vazby` | duševní | ne | sekce 6, osnova |
| M10 Psychika | `povaha_rysy`, `emoce_nalada`, `presvedceni` | duševní | ne | sekce 6, osnova |
| M11 Boj | `boj` | fyzická | ne v main | sekce 6, osnova |
| M12 Vitalita a zdraví | `uroven_vitalita`, `zdravi` | fyzická | ne | sekce 6, osnova |
| M13 Rozmnožování | `rozmnozovani` | fyzická | ne | sekce 6, osnova |
| M14 Kořist | `korist` | fyzická | částečně mrtvola ve světě | sekce 6, osnova |
| M15 Lidské schopnosti | `povolani`, `dovednosti`, `znalosti_dialog` | duševní | ne | sekce 6, osnova |
| M16 Magie | `magie` | fantastická | ne | sekce 6, osnova |
| M17 Inventář | `inventar` | fyzická | ne | sekce 6, osnova |
| M18 Historie | `historie` | záznam | ne | sekce 6, osnova |
| M19 Ochočení | `ochoceni` | sociální | ne | sekce 6, osnova |
| M20 Chov | `chov` | fyzická / hospodářská | ne | sekce 6, osnova |

Fyzická část modelu je M01-M05 a z osnovy M11-M14, M17 a fyzická část
M20 včetně genetiky. M06 z fyzických hodnot čerpá a rozhoduje
o činnostech. Duševní část M07-M10, M15, M16, M18 a M19 na fyzický
model naváže v dalších krocích; hranice jsou už teď pojmenované
u vlastností ECSS (Inteligence, Charisma, Vzhled) a u vstupů modulů
v sekci 6.

---

## 1. Identita a taxonomie (M01)

Modul `identita` je povinný pro každou entitu. Říká, kdo jedinec je
a ke kterému druhu patří. Nevlastní tělo, atributy, potřeby ani
chování. Genetická korekce identity je zatím prázdný slot.

Taxonomie: **biologická taxonomie (říše, kmen, třída, čeleď, rod) se
vědomě neukládá [R].** Místo ní nesou zařazení štítky druhu
(`OrganismTags`) a funkční údaje (potravní hladina, nebezpečnost).
Katalog štítků a mapování Resources Role na štítky jsou otevřené
(OPEN.51, OPEN.52).

| Hodnota | Skupina dat | Druh | Zdroj | Jednotka / typ | Úroveň | Vzorec / logika | Provázání / moduly | Použití v herní logice | Povinnost; když chybí |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `SpeciesId` [R] | herní | základní | katalog ECSS / konfigurace | string `snake_case`, např. `vlk_obecny` | druh | Stabilní klíč definice druhu; po zveřejnění se nemění, zobrazovaný název se měnit smí. Patří `OrganismDefinition`, ne modulu `identita`. | M01, všechny moduly přes definici druhu, svět | Odkaz jedince na definici druhu; klíč presetů, odchylek a seznamů vnímání. | povinná; chybí = definice druhu se nenačte |
| Název druhu `Name` [R] | popisná | základní | katalog ECSS | text | druh | Zobrazovaný název, může se měnit bez změny `SpeciesId`. | M01 | UI, logy, debug harness. | povinná v katalogu; chybí = chyba katalogu, v Organismu popisná (zobrazí se `SpeciesId`) |
| Typ katalogové entity `entity_type` [R v ECSS] | katalogová | základní | katalog ECSS | enum v datech: `real_species`, `humanoid_species`, `reference_individual` a další podle katalogu | druh | Rozlišuje skutečný druh od referenčního jedince (člověk na lidském stropu) a top zástupce specialisty. Do Organismu se jako herní hodnota nepřenáší. | ECSS katalog, adaptér | Řídí, zda vzniká preset a zda se entita srovnává jako druh; brání tomu, aby referenční jedinec vystupoval jako druh. | povinná v katalogu ECSS; chybí = chyba katalogu; do Organismu se nepřenáší (neaplikovatelné) |
| `is_humanoid`, `is_reference_specialist`, `allow_anomaly` [R v ECSS] | katalogová | základní | katalog ECSS | bool | druh | Příznaky katalogu: humanoidní strop 700, referenční specialista pro strop 800, povolené anomální pásmo 801-999. | ECSS validace, adaptér | Validace stropů a kategorií; v Organismu se projeví jen přes výsledné hodnoty presetu. | volitelná; chybí = výchozí `false` u všech tří příznaků |
| Štítky druhu `OrganismTags` [R] | herní | základní | katalog ECSS / konfigurace | seznam klíčů, např. `dravec`, `hrozba`, `lovna_zver`, `samotar`, `makrosmatik`, `humanoid` | druh | `HasTag(tag)` je pravda právě když je štítek v seznamu; porovnání přesné, case sensitive. Duplicitní štítek definici nenačte. Katalog štítků chybí [N]. | M01; čtou M02 (sada atributů), M03 (profil sazeb), M04 (pravidla seznamů), M06 | Funkční zařazení místo taxonomie: kdo je hrozba, kořist, humanoid, chovný či magický tvor [N pro poslední dva]. | volitelná; chybí = prázdný seznam, `HasTag` vždy `false` |
| Nebezpečnost `Danger` [N hodnoty] | herní | základní | konfigurace / preset | enum `VeryLow` / `Low` / `Medium` / `High` | druh | Průchozí nastavení, ne schopnost se skóre. Konečné hodnoty čekají na potvrzení. Validace může nebezpečnost ověřit proti vlastnostem a štítkům [N]. | M01, M06, M11 | Hrubý vstup pro hodnocení hrozby a ekologii výskytu; nenahrazuje prahy nebezpečí v M06/M11. | volitelná; chybí = výchozí `Medium` |
| Vzácnost `Rarity` [R] | herní | základní | konfigurace | enum `Common` / `Uncommon` / `Rare` | druh | Nastavení světa a výskytu, ne schopnost druhu. | M01, generování světa | Výskyt a spawn; do simulace jedince nevstupuje. | volitelná; chybí = výchozí `Common` |
| Potravní hladina `TrophicLevel` [R] | herní | základní | konfigurace / katalog | stupeň 1-4 | druh | Rozsah 1-4 se validuje při načtení definice. Odvození z diety a katalogu je návrh [N]. | M01, M04 seznamy, M14, ekologie | Potravní vztahy, návrh whitelist/blacklist a kořisti bez ručního párování druhů. | volitelná; chybí = výchozí 1 |
| Délka života `LifespanDays` [N hodnoty] | herní | základní | katalog ECSS (`lifespan_days`) / konfigurace | dny, kladné konečné | druh | Typická délka života druhu. Kontrola překročení věkem a stárnutí zatím neběží. | M01; čte M12 (fáze života, smrt stářím), M13 (plodnost podle věku) | Stárnutí, fáze života, smrt stářím, chov. | volitelná; chybí = neznámé, stárnutí a smrt stářím se na druh nevztahují (neaplikovatelné), dokud se nedoplní |
| Jméno jedince `name` [R] | popisná | runtime | vytvoření jedince | text, může být prázdné | instance | Nastavuje jen vytvoření jedince; žádný modul do M01 nezapisuje. | M01 | UI, logy, historie jedince. | popisná; chybí = prázdný text, simulaci neovlivní |
| Pohlaví `sex` [R] | herní | základní jedince | vytvoření jedince / generování | enum `Unknown` / `Male` / `Female` / `Hermaphrodite` / `Asexual` | jedinec | Vrozená hodnota jedince; během života se nemění. | M01; čte M02 (dimorfismus [N]), M04, M13 | Rozmnožování, dimorfismus rozměrů a anatomie [N], pravidla seznamů. | volitelná; chybí = výchozí `Unknown`, rozmnožování podle pohlaví je pak neaplikovatelné |
| Věk `age_days` [R klíč, N stárnutí] | herní | runtime | vytvoření jedince, později tik | dny, float ≥ 0 | instance | Věk nad délku života druhu se zatím nekontroluje; přírůstek věku během simulace zatím neběží. Vlastní ho jen M01, M12 ho čte. | M01; čte M02 (růst [N]), M12, M13 | Fáze života, růst, dospělost, plodnost, smrt stářím. | povinná u jedince; chybí = výchozí 0 dní při vytvoření |
| `EntityId` [N] | herní | základní jedince | vytvoření jedince / svět | id | jedinec | Stabilní id jedince; v `IIdentity` zatím chybí, operace `GetEntityId` je ve specifikaci. | M01, svět, M09, M13, M17, M18 | Odkazy mezi jedinci: partner, protivník, vlastník předmětu, rodokmen, seznamy vnímání. | povinná u jedince ve světě; chybí = jedinec nejde odkazovat, vytvoření má selhat |
| Fáze života `LifeStage` [N] | herní | dopočítaná | výpočet z věku a prahů druhu | enum `Embryo` / `Newborn` / `Juvenile` / `Adolescent` / `Adult` / `Senior` / `Dead` | instance | Prahy věku fází podle druhu zatím chybí; `Dead` je fáze záznamu, mrtvolu vytváří M14. První kandidát logiky po řezu 2 (R2-12). | M01/M12; čte M02, M06, M13 | Přípustnost činností, dospělost pro rozmnožování, růstové křivky. | volitelná dopočítaná; chybí prahy druhu = neznámé, činnosti na fázi nezávisí |
| Semeno jedince [N] | pomocná | základní jedince | generování jedince | číslo (seed) | jedinec | Deterministické generování: stejné semeno dá téhož jedince. Patří do záznamu jedince/genetiky, ne do katalogu druhu. V Organismu zatím chybí. | ECSS generátor, `OrganismGenetics`, M13/M20 | Opakovatelnost simulace, scénářů a hashů; základ dědičnosti. | volitelná; chybí = jedinec vznikne z typických hodnot druhu bez individuality |
| Provenience a verze presetu [R částečně] | pomocná | odvozená | generátor presetu | verze modelu, katalogu a adaptéru; otisk vstupů | druh | Výstup ECSS i hlavička generovaného presetu verze a otisk nesou. V Organismu chybí debug výstup původu hodnot a verze definice druhu [N]. | ECSS, adaptér, debug harness | Dohledatelnost, z jakých dat druh vznikl; poznání, zda se chování změnilo kódem, katalogem, nebo odchylkou. | popisná; chybí = neznámé, preset jde použít, ale původ hodnot nejde dohledat |

Otevřené v identitě: katalog štítků, mapování Resources Role na
štítky, konečné hodnoty `Danger`, `LifeStage` a prahy fází, stárnutí
a kontrola `LifespanDays`, stabilní `EntityId`, sémantika presetů
(OPEN.K15) a genetická korekce (OPEN.K16).

### 1.1 Podklad k projednání identity s Janem [N]

Není to hotové rozhodnutí. Cíl debaty: uzavřít tvar identity tak, aby
katalogová data ECSS a herní data Organismu byla oddělená i u hodnot
1:1 a herní balíček nesl jen herní parametry.

Rozdělení vrstev identity:

- **Katalogová (ECSS, do hry se neexportuje):** `id` katalogové
  entity, `name`, `entity_type`, `is_humanoid`,
  `is_reference_specialist`, `allow_anomaly`, katalogové `tags`,
  `movement_environments`, surové `lifespan_days` a provenience.
  Slouží indexaci, validaci stropů a rozhodnutí, zda vzniká preset.
- **Herní druh (balíček, `OrganismDefinition` a `SpeciesIdentity`):**
  nový herní `SpeciesId`, `DisplayName` (dnes `Name`), herní
  `OrganismTags`, `Danger`, `Rarity`, `TrophicLevel`, herní
  `LifespanDays`. I při převodu 1:1 jde o samostatné herní parametry
  s vlastním významem a validací, ne aliasy katalogu.
- **Herní jedinec a instance (`identita`):** `EntityId` [N], `name`,
  `sex`, `age_days`; dopočítaná `LifeStage` [N] z věku a prahů druhu.
- **Pomocná:** semeno jedince, verze a otisk presetu, mapování
  katalogového parametru na herní parametr v převodníku.
- **Popisná:** název druhu a jméno jedince; simulaci sama neřídí.

Návrhy k rozhodnutí, u každého doporučení a alternativa:

- **I1 Katalog štítků.** Doporučení: uzavřený katalog štítků v datech
  modelu ECSS s významem a konzumenty (OPEN.51), neznámý štítek je
  chyba validace; herní `OrganismTags` vznikají převodem. Alternativa
  volné řetězce jako dnes nechává překlep tiše vypnout pravidlo
  v M04/M06.
- **I2 `Danger` a `Rarity`: herní nastavení, ne katalog.** Doporučení:
  obě hodnoty drží herní balíček jako nastavení světa, katalog je
  neindexuje; validace jen varuje při rozporu se štítky a vlastnostmi.
  Alternativa odvozovat `Danger` ze skóre by z hrubého vstupu udělala
  druhý zdroj pravdy o hrozbě.
- **I3 `TrophicLevel`.** Doporučení: herní parametr 1 až 4, převodník
  ho navrhne z diety a katalogu, konečná hodnota je v balíčku
  a odchylka se eviduje. Alternativa čistě ruční hodnota bez návrhu
  vrací lapsy potravních vztahů.
- **I4 `LifespanDays` a stárnutí.** Doporučení: katalogové surové
  `lifespan_days` převést na herní `LifespanDays`, chybějící hodnota
  znamená neznámé a stárnutí se neuplatní; věk nad délku života je
  varování, ne chyba načtení. Alternativa povinná hodnota pro každý
  druh nutí vymýšlet čísla pro fantastické tvory.
- **I5 `EntityId`.** Doporučení: povinné stabilní id jedince ve světě,
  přiděluje svět při vytvoření, `identita` ho jen nese a čte se přes
  `GetEntityId`. Alternativa odkazovat jedince pozicí v seznamu
  rozbije rodokmen, vlastnictví a historii při odstranění jedince.
- **I6 `LifeStage` a prahy fází.** Doporučení: dopočítaná fáze z věku
  a prahů druhu v herním balíčku, prahy volitelné; bez prahů je fáze
  neznámá a činnosti na ní nezávisí. Alternativa pevné prahy pro
  všechny druhy nesedí na hmyz, strom ani draka.
- **I7 Pohlaví a dimorfismus.** Doporučení: `sex` zůstává herní
  hodnota jedince včetně `Unknown`, `Hermaphrodite` a `Asexual`;
  dimorfismus rozměrů a anatomie je až dopočet v M02 podle druhu,
  ne další parametr identity. Alternativa zapisovat dimorfismus
  do identity míchá tělo do M01.
- **I8 Referenční entity.** Doporučení: `entity_type`,
  `is_reference_specialist` a člověk na lidském stropu zůstávají
  katalogová data a preset pro ně nevzniká, pokud Jan nerozhodne
  jinak. Alternativa exportovat je jako druhy by do hry pustila
  kalibrační kotvy jako tvory.


---

## 2. Tělo a anatomie objektově (M02)

### 2.1 Dnešní stav v repu versus objektový tvar z tohoto zadání

Dnešní anatomie v ECSS i v Organismu je **plochý seznam částí těla**
[R, řez 2A/2B]: profil nese typ úchopu, deklarovaný počet částí
schopných úchopu a seznam záznamů „typ části × počet“. Typy částí jsou
klíče v datech modelu (R2-15, R2-21, R2-23): `hlava`, `ruka`, `noha`,
`kridlo`, `ocas`, `chapadlo`, `oko`, `ucho`, `usta`, `drap`, `ploutev`,
`roh`. Funkce jsou `pohyb`, `uchop`, `utok`, `smysl`, `obrana`
(R2-24); vitalita je samostatný příznak části, ne funkce; obrana je kód
`kuze` / `srst` / `krunyr` / `zadna` bez čísel (R2-16). Data pěti entit
jsou pracovní odhad (R2-18) a žádný modul profil zatím nečte.

Známé mezery plochého tvaru:

- **Chybí trup.** Všech pět katalogových entit má jedinou vitální část,
  hlavu; největší část těla v modelu není, takže boj a zdraví nemohou
  zasáhnout ani zranit trup a obrana typu krunýř nemá na čem viset.
- **Počet místo instancí.** Záznam `oko ×2` neříká, ke které hlavě oči
  patří. Hydra s pěti hlavami a kerberos se třemi se plochým seznamem
  popsat nedají tak, aby ztráta jedné hlavy znamenala ztrátu právě
  jejích očí, uší a úst.
- **Smyslové orgány visí vedle hlavy**, ne uvnitř ní, takže ztráta hlavy
  sama o sobě smysly neodebere.
- **Úchop je vlastnost celého profilu**, ne konkrétní části; volné části
  se dopočítávají vzorcem z deklarovaného počtu (R2-17, R2-27), ne ze
  stavu jednotlivých částí.

Objektový tvar z tohoto zadání [N, směr Jana] tyto mezery řeší:

```text
Tělo (anatomický profil druhu / tělo jedince)
 └─ Objekty těla, každý jeden exemplář:
 │    skupina = hlava | trup | končetina | ocas | křídlo | ploutev | chapadlo
 │    ├─ části uvnitř objektu: ústa, zuby, parohy, rohy, oči, uši, drápy, …
 │    ├─ funkce, úchop, obrana, útok, vitalita objektu
 │    └─ stav objektu u jedince: v pořádku / zraněný / ztracený
 └─ Dopočty nad objekty: volné části, smysly, pohybové orgány,
    útočné možnosti, zbývající vitální objekty, úplnost těla
```

Ztráta objektu znamená ztrátu všech jeho částí a funkcí najednou.
Více instancí téže skupiny je normální stav, ne výjimka: hydra má více
objektů skupiny `hlava`, kerberos tři, pavouk osm objektů skupiny
`končetina`, chobotnice osm objektů skupiny `chapadlo`.

Dvě roviny téhož tvaru:

- **Šablona druhu** v katalogu ECSS a v definici druhu říká, kolik
  objektů které skupiny druh má a co v nich je. Počet v šabloně je
  zkratka zápisu, ne runtime hodnota.
- **Tělo jedince** vznikne rozbalením šablony na jednotlivé objekty
  s vlastní identitou (`object_id`) a vlastním stavem. Teprve tady má
  smysl zranění, ztráta a obsazení konkrétního objektu.

### 2.2 Skupiny objektů těla [N]

Pevné skupiny jako enum v datech modelu. Skupina určuje, jaké části
objekt smí nést, jaké funkce z něj typicky plynou a co znamená jeho
ztráta. Konkrétní provedení (ruka versus noha versus tlapa) není další
skupina, ale varianta objektu, viz `variant` v sekci 2.3.

| Skupina | Skupina dat | Typické části uvnitř | Typické funkce | Vitalita | Úchop | Pohyb / prostředí | Ztráta objektu znamená | Povinnost skupiny; když chybí |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `hlava` | katalogová → herní | ústa, zuby, oči, uši, nos/čichový orgán [N], parohy, rohy, zobák [N] | smysl, útok; příjem potravy [N] | obvykle vitální; u více hlav rozhoduje pravidlo vitality skupiny (sekce 2.6) | možný ústy/zobákem, typicky částečný | - | ztrátu jejích smyslů, zubů/parohů a příjmu potravy; smrt jen podle pravidla vitality | volitelná skupina; chybí = tvor nemá smysly hlavy, zuby ani příjem potravy ústy |
| `trup` | katalogová → herní | krunýř/šupiny [N], jedová žláza [N] | obrana | vitální | - | nese ostatní objekty | smrt; trup je nosič těla, jeho ztráta není přežitelná | povinná skupina u tvora s tělem; chybí = tělo nemá nosič ani vitální objekt, varování až chyba [N] |
| `končetina` | katalogová → herní | drápy, kopyto [N], prsty [N] | pohyb, útok; úchop podle varianty | nevitální | plný u ruky, částečný u tlapy, žádný u kopyta | pozemní pohyb; šplhání [N] | pomalejší či znemožněný pozemní pohyb, ztrátu úchopu a drápů této končetiny | volitelná; chybí = žádný pozemní pohyb končetinami a žádný úchop rukou |
| `ocas` | katalogová → herní | žihadlo [N], ploutevní lem [N] | útok, obrana, rovnováha [N] | nevitální | výjimečně chápavý ocas [N] | pomocný pohyb ve vodě i na zemi [N] | ztrátu ocasní zbraně a rovnováhy; u některých druhů jen kosmetické | volitelná; chybí = neaplikovatelné, bez důsledku pro ostatní funkce |
| `křídlo` | katalogová → herní | drápy na křídle [N] | pohyb (let), útok výjimečně | nevitální | zpravidla žádný; v letu obsazené | let | znemožnění letu při ztrátě jednoho z páru; na zemi dál může chodit končetinami | volitelná; chybí = let je neaplikovatelný |
| `ploutev` | katalogová → herní | - | pohyb (plavání) | nevitální | žádný | plavání | horší ovladatelnost a rychlost ve vodě | volitelná; chybí = plavání ploutvemi neaplikovatelné |
| `chapadlo` | katalogová → herní | přísavky [N], žahavé buňky [N] | úchop, útok, pohyb | nevitální | chapadlový | plazení/plavání podle druhu | ztrátu jednoho úchopu a útoku; ostatní chapadla dál fungují | volitelná; chybí = úchop chapadlem neaplikovatelný |

Poznámky ke skupinám:

- `ruka` a `noha` z dnešních 12 typů se v objektovém tvaru stávají
  variantami skupiny `končetina`; `oko`, `ucho`, `usta`, `drap` a `roh`
  se stávají částmi uvnitř objektů; `hlava`, `kridlo`, `ocas`,
  `chapadlo` a `ploutev` přecházejí na skupiny. Přechod je tedy
  přeuspořádání dnešních dat, ne nový slovník od nuly.
- **Chobot** v seznamu skupin není. Dnešní typ úchopu `chobot` by
  v objektovém tvaru byl buď varianta skupiny `chapadlo`, nebo část
  hlavy. K rozhodnutí D3.
- **Zobák** je část hlavy a zároveň typ úchopu; v dnešních 12 typech
  jako část chybí, existuje jen jako typ úchopu.
- Skupina je pevná množina v datech modelu. Zda je to enum v kódu,
  nebo klíče v datech modelu jako dnes (R2-21), je rozhodnutí D1;
  věcně jde o to, že nový druh novou skupinu nevymýšlí, jen skládá
  objekty z pevných skupin.

### 2.3 Objekt těla: šablona druhu a instance jedince

| Hodnota | Skupina dat | Druh | Zdroj | Jednotka / typ | Úroveň | Vzorec / logika | Provázání / moduly | Použití v herní logice | Povinnost; když chybí |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `group` skupina objektu [N] | katalogová | základní | katalog ECSS, model | enum v datech modelu: `hlava`, `trup`, `končetina`, `ocas`, `křídlo`, `ploutev`, `chapadlo` (klíče bez diakritiky podle R2-23) | druh | Pevná množina; validace odmítne neznámou skupinu. | M02; čte M04, M05, M11, M12, M14, M17 | Určuje povolené části, typické funkce a důsledek ztráty. | povinná u každého objektu; chybí nebo neznámá skupina = chyba validace anatomie |
| `count` počet objektů skupiny v šabloně [N] | herní | základní | katalog ECSS | celé číslo ≥ 0 | druh | Zkratka zápisu šablony. Při vytvoření jedince se rozbalí na `count` jednotlivých objektů. Lichý počet párové skupiny je laps-varování, ne chyba [P]. | M02 | Hydra/kerberos: počet hlav je data druhu, ne speciální případ v kódu. | povinná v šabloně; chybí = chyba šablony (nula se zapisuje výslovně, ne vynecháním) |
| `object_id` [N] | herní | základní jedince | vytvoření jedince | id, stabilní po dobu života jedince | jedinec | Identita konkrétního objektu, například levá přední končetina nebo druhá hlava. Zranění, ztráta i obsazení se vážou na něj, ne na skupinu. | M02, M12, M17, M14 | Cílení zranění na část těla, držení nástroje konkrétní částí, potenciál kořisti po částech. | povinná u jedince; chybí = objekt nejde zranit, ztratit ani obsadit, vytvoření těla má selhat |
| `variant` provedení objektu [N] | katalogová | základní | katalog ECSS | klíč v datech, např. u končetiny `ruka` / `noha` / `tlapa` / `kopyto`; u hlavy bez varianty | druh | Varianta zužuje funkce a úchop uvnitř skupiny. Slovník variant je katalog v datech modelu, ne enum [N]. | M02, M05, M11, M17 | Rozliší ruku s plným úchopem od nohy a kopyta bez úchopu, aniž by vznikaly další skupiny. | volitelná; chybí = obecné provedení skupiny bez zúžení funkcí a úchopu |
| `side` / `position` umístění [N] | katalogová | základní | katalog ECSS / vytvoření jedince | enum/klíč: levá/pravá, přední/zadní, pořadí u více hlav | druh / jedinec | Rozlišuje jinak shodné objekty; u párových objektů určuje pár pro let a pohyb. | M02, M05, M12 | Ztráta jednoho křídla z páru, kulhání, cílení útoku. | volitelná; chybí = objekty skupiny se nerozlišují stranou, jen pořadím |
| `functions` funkce objektu [R slovník, N umístění] | herní | základní, částečně dopočítaná | katalog ECSS; dopočet z částí | množina z `pohyb`, `uchop`, `utok`, `smysl`, `obrana` | druh | Funkce objektu je sjednocení funkcí jeho částí a vlastních funkcí objektu (např. pohyb končetiny). Ukládá se v šabloně jen to, co z částí neplyne; zbytek se dopočítává, aby nevznikly dva zdroje pravdy [N]. | M02; čte M04, M05, M11, M17 | Rychlé dotazy: čím tvor útočí, čím se pohybuje, čím uchopí. | volitelná; chybí = dopočítá se sjednocením funkcí částí, prázdná množina je platná (ocas bez funkce) |
| `is_vital` vitální objekt [R příznak, N umístění] | herní | základní | katalog ECSS | bool | druh | Vitalita je samostatný příznak, ne funkce (R2-24). Profil bez vitálního objektu je varování, ne chyba (R2-16b). U více objektů skupiny rozhoduje o smrti pravidlo vitality, sekce 2.6. | M02, M12 | Smrt při ztrátě či zničení vitálního objektu. | volitelná; chybí = výchozí `false`; profil bez vitálního objektu je varování |
| `defense_code` kód obrany objektu [R slovník] | herní | základní | katalog ECSS | klíč: `kuze`, `srst`, `krunyr`, `zadna` | druh | Bez čísel (R2-16). Číselná kvalita obrany a její převod na obranné číslo patří do boje a zdraví, osnova 5.4/5.5. | M02, M11, M12 | Vrozená obrana po objektech: krunýř na trupu chrání jinak než srst na končetině. | volitelná; chybí = výchozí `zadna` |
| `grip_type` typ úchopu objektu [R slovník, N umístění] | herní | základní | katalog ECSS | klíč: `plny`, `castecny`, `zobak`, `chapadlo`, `chobot`, `zadny` | druh | Dnes je typ úchopu jeden pro celý profil; objektově patří objektu či části, která uchopuje. Profil tvora pak nese množinu typů úchopu jako dopočet. | M02, M11, M17, M15 | Použitelnost nástrojů: nástroj deklaruje požadovaný úchop, tvor ho nabídne konkrétním objektem. | volitelná; chybí = výchozí `zadny` |
| `grip_capacity` počet úchopů objektu [N] | herní | základní | katalog ECSS | celé číslo ≥ 0, typicky 0 nebo 1 | druh | Kolik předmětů objekt současně udrží. Nahrazuje dnešní deklarovaný `grip_capable_part_count` celého profilu; zda deklarovaný strop profilu zůstane jako validace, je rozhodnutí D5. | M02, M17, M11 | Jednoruční versus obouruční nástroj, štít do druhé ruky. | volitelná; chybí = výchozí 1 u objektu s úchopem, 0 bez úchopu |
| Podíl hmotnosti/velikosti objektu [N] | popisná | základní | katalog ECSS | podíl 0-1 z hmotnosti těla, nebo kg/m typického objektu | druh | Zatím v modelu není. Bez něj nejde spočítat hmotnost ztracené části, výtěžnost kořisti po objektech ani realistické cílení zranění. Součet podílů objektů má být 1, validace [N]. | M02, M12, M14 | Ztráta části a hmotnost, kořist po částech, velikost cíle útoku. | popisná, dokud ji nečte zdraví a kořist; chybí = neznámé, úplnost těla se počítá z počtu objektů |
| `state` stav objektu [N] | herní | runtime | zdraví M12 přes operace vlastníka | enum: v pořádku / zraněný / ztracený; míra poškození [N] | instance | Stav mění jen M12. Ztracený objekt se nemaže ze záznamu jedince, jen přestane poskytovat části a funkce; jinak by nešlo poznat, co tvor ztratil. | M12 vlastní, M02 čte pro dopočty | Dopočty funkcí, smyslů, úchopu a pohybu nad funkčními objekty. | povinná u jedince; chybí = výchozí v pořádku při vytvoření těla |
| `occupied_by` obsazení objektu [N] | herní | runtime | inventář M17 / činnosti M06 | odkaz na předmět nebo činnost, nebo prázdné | instance | Objekt obsazený pohybem (křídlo v letu, nohy při běhu) nebo drženým nástrojem není volný pro další úchop. | M17, M06, M05 | Volné části jako runtime dopočet, ne druhová konstanta. | volitelná runtime; chybí = objekt je volný |

### 2.4 Části uvnitř objektu

Část je menší jednotka uvnitř objektu: ústa, zuby, parohy, rohy, oči,
uši, drápy a další podle katalogu částí. Část sama o sobě ve světě
neexistuje; existuje jen jako součást svého objektu. **Ztráta objektu
= ztráta všech jeho částí [N, zadání].** Obráceně část může být
poškozená či ztracená bez ztráty celého objektu, například ulomený roh
nebo oko, a objekt dál existuje.

| Hodnota | Skupina dat | Druh | Zdroj | Jednotka / typ | Úroveň | Vzorec / logika | Provázání / moduly | Použití v herní logice | Povinnost; když chybí |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `part_type` typ části [N] | katalogová | základní | katalog ECSS, model | klíč v datech: `usta`, `zuby`, `parohy`, `rohy`, `oci`, `usi`, `drapy`, `zobak`, `nos` [N], `kopyto` [N], `zihadlo` [N], `jedova_zlaza` [N] | druh | Katalog částí v datech modelu; každá část patří do povolených skupin objektů (oči a ústa do hlavy, drápy do končetiny/křídla). Validace odmítne část v nepovolené skupině [N]. | M02; čte M04, M11, M12, M14 | Nositel smyslu, zbraně a úchopu uvnitř objektu. | povinná u každé části; chybí nebo část v nepovolené skupině = chyba validace |
| `count` počet částí v objektu [N] | herní | základní | katalog ECSS | celé číslo ≥ 0 | druh | Počet uvnitř jednoho objektu: dvě oči v hlavě, jeden pár parohů. U více hlav se násobí počtem objektů až v dopočtu, ne v datech. | M02 | Redundance smyslů a zbraní; ztráta jedné hlavy odebere přesně její části. | povinná v šabloně; chybí = chyba šablony |
| `functions` funkce části [R slovník] | herní | základní | katalog ECSS | množina z `pohyb`, `uchop`, `utok`, `smysl`, `obrana` | druh | Například ústa: `utok`, případně `uchop`; oči a uši: `smysl`; drápy, zuby, rohy, parohy: `utok`, rohy i `obrana`. Příjem potravy jako funkce je návrh [N], jinak plyne z typu části `usta`. | M02, M04, M11 | Vrozené zbraně a smysly se odvozují z částí, ne ze seznamu druhů. | volitelná; chybí = prázdná množina, část je popisná |
| `sense` smyslová modalita části [N] | herní | základní | katalog ECSS | enum: zrak / sluch / čich; později další | druh | Váže část na vstup vnímání: oči → zrak, uši → sluch, nos → čich. Dnes čichový orgán v anatomii chybí a čich se v datech váže na ústa; objektový tvar má mít `nos` [N]. Číselné dosahy patří M04, osnova 5.2. | M02, M04 | Přítomnost a redundance smyslu; ztráta očí vypne zrak, ztráta jedné hlavy ho jen oslabí. | volitelná; chybí = část není smyslový orgán (neaplikovatelné) |
| `grip_type` úchop části [R slovník, N umístění] | herní | základní | katalog ECSS | klíč jako u objektu | druh | Úchop může nést část (ústa, zobák) místo celého objektu. Pro dopočty se sčítá přes funkční části a objekty. | M02, M17, M11 | Vlk drží kořist ústy, pták zobákem; nástroj musí sedět na konkrétní úchop. | volitelná; chybí = výchozí `zadny` |
| Útočný profil části [N] | herní | základní | katalog ECSS / převodník | typ poškození, dosah m, rychlost útoku, síla skusu N | druh | Vrozená zbraň je odvozená z části těla; čísla a vzorce boje patří do osnovy 5.4. Síla skusu není metrikou Síly ECSS, jako parametr zbraně existovat může [R]. | M02, M11, M12 | Čím tvor útočí, když nedrží nástroj; zranění části zbraň omezuje nebo ruší. | volitelná; chybí = část s funkcí `utok` útočí základním profilem druhu [N], bez funkce `utok` neaplikovatelné |
| `defense_code` obrana části [R slovník] | herní | základní | katalog ECSS | klíč: `kuze`, `srst`, `krunyr`, `zadna` | druh | Část může mít jinou obranu než objekt, například rohy `zadna` na hlavě se srstí. | M02, M11, M12 | Cílení útoku na slaběji chráněnou část. | volitelná; chybí = dědí kód obrany svého objektu |
| `state` stav části [N] | herní | runtime | zdraví M12 | enum: v pořádku / poškozená / ztracená | instance | Část ztracená spolu s objektem se odvozuje ze stavu objektu, zvlášť se neukládá. Samostatně ztracená část se ukládá u jedince. | M12 vlastní, M02 čte | Ulomený roh, slepé oko: funkce klesá bez ztráty celého objektu. | povinná u jedince; chybí = výchozí v pořádku |
| Provenience záznamu anatomie [R] | pomocná | základní | katalog ECSS | stav důkazu + zdroj | druh | Dnešní profily jsou `estimated`, „pracovní odhad, R2-18“. Objektová data ponesou provenienci stejně jako surové hodnoty. | ECSS katalog | Odhad anatomie se nesmí tvářit jako měření. | popisná; chybí = neznámé, záznam se má hlásit jako bez provenience |

### 2.5 Funkce, úchop, obrana a útok jako dopočty nad tělem

Funkce těla jako celku se neukládají. Dopočítávají se z funkčních
objektů a částí jedince; druhová šablona dává dopočet pro typického
nepoškozeného jedince.

| Hodnota | Skupina dat | Druh | Zdroj | Jednotka / typ | Úroveň | Vzorec / logika | Provázání / moduly | Použití v herní logice | Povinnost; když chybí |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Počty objektů podle skupiny [N] | pomocná | dopočítaná | tělo jedince / šablona druhu | počet | instance / druh | Součet objektů skupiny; zvlášť funkčních a ztracených. | M02 | Přehled těla, validace, debug diagram anatomie. | povinná dopočítaná; vstupy z těla jedince vždy existují |
| Počty částí podle typu [N] | pomocná | dopočítaná | tělo jedince | počet | instance | Součet `count` částí typu přes všechny funkční objekty. Hydra s 5 hlavami po 2 očích má 10 očí; po ztrátě hlavy 8. | M02, M04, M14 | Redundance smyslů a zbraní, potenciál kořisti. | povinná dopočítaná; bez částí daného typu je výsledek 0, ne neznámé |
| Funkční pokrytí těla [N] | herní | dopočítaná | tělo jedince | počty objektů/částí pro každou funkci | instance | Pro každou funkci součet funkčních objektů a částí, které ji nesou. Dnešní diagram anatomie takto počítá pohyb/úchop/útok/smysl/obranu nad plochým seznamem [R/P]. | M02; čte M04, M05, M11, M17 | Rychlá odpověď, zda tvor ještě může útočit, uchopit, pohybovat se. | povinná dopočítaná; funkce bez nositele má počet 0 |
| Typy úchopu tvora [N] | herní | dopočítaná | tělo jedince | množina klíčů úchopu | instance | Sjednocení `grip_type` funkčních objektů a částí bez `zadny`. | M02, M17, M11, M15 | Porovnání s požadavky nástroje bez seznamu povolených druhů. | povinná dopočítaná; bez úchopu prázdná množina |
| Volné části [R vzorec pro druh, N runtime tvar] | herní | dopočítaná | tělo jedince, obsazení, stav | počet | instance | Dnes pro druh: `min(deklarovaný počet částí schopných úchopu, součet částí s funkcí uchop bez funkce pohyb)` (R2-17, R2-27), v datech se neukládá. Objektově runtime [N]: součet `grip_capacity` funkčních úchopových objektů/částí, které nejsou obsazené pohybem, nástrojem ani zraněním. Člověk 2, vlk 1 (ústa), jelen a zajíc 0 [P data]. | M02, M17, M11, M06 | Kolik nástrojů tvor současně drží; obouruční zbraň, štít, nesení kořisti. | povinná dopočítaná; bez úchopu 0 |
| Smysly přítomné a jejich redundance [N] | herní | dopočítaná | části se `sense` | pro každý smysl: přítomen ano/ne, počet orgánů | instance | Smysl je přítomen, když má jedinec aspoň jeden funkční orgán modality. Počet orgánů je redundance; jak redundance mění dosah a všímavost, definuje M04, osnova 5.2. | M02, M04 | Ztráta očí vypne zrak; ztráta jedné z více hlav ho jen oslabí. | povinná dopočítaná; smysl bez orgánu = nepřítomen, ne neznámé |
| Pohybové orgány podle prostředí [N] | herní | dopočítaná | objekty s funkcí `pohyb` | počty pro zemi / let / plavání | instance | Končetiny → země, křídla → let, ploutve → plavání, chapadla a ocas podle varianty. Musí sedět s prostředími pohybu druhu v ECSS; nesoulad je laps-varování [N]. | M02, M05, M06 | Zda tvor v prostředí vůbec může fungovat a co ztráta orgánu udělá s pohybem. | povinná dopočítaná; prostředí bez orgánů = neaplikovatelné pro pohyb |
| Útočné možnosti (vrozené zbraně) [N] | herní | dopočítaná | části s funkcí `utok` | seznam odkazů na části/objekty | instance | Každá funkční útočná část je kandidátní vrozená zbraň. Výběr zbraně a čísla patří M11, osnova 5.4. | M02, M11, M06 | Výchozí zbraň, když tvor nedrží nástroj; ztráta nástroje nevrací tvora do bezbrannosti. | povinná dopočítaná; bez útočné části prázdný seznam, tvor je bez vrozené zbraně |
| Obranný profil těla [N] | herní | dopočítaná | `defense_code` objektů a částí | rozložení kódů obrany po těle | instance | Ne jedno číslo za tvora, ale obrana podle zasaženého objektu. Převod na čísla patří M11/M12. | M02, M11, M12 | Zásah do krunýře trupu versus zásah do končetiny. | povinná dopočítaná; objekt bez kódu obrany má `zadna` |
| Úplnost těla [N] | herní | dopočítaná | tělo jedince | podíl 0-1 | instance | Podíl funkčních objektů z původního těla, vážený podílem hmotnosti objektů [N], jinak prostý počet. | M02, M12, M14 | Závažnost poškození těla, hodnota mrtvoly, přehled stavu. | povinná dopočítaná; bez podílů hmotnosti se počítá z počtu objektů |

### 2.6 Vitalita a ztráta objektu

| Hodnota / pravidlo | Skupina dat | Druh | Zdroj | Jednotka / typ | Úroveň | Vzorec / logika | Provázání / moduly | Použití v herní logice | Povinnost; když chybí |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Pravidlo vitality skupiny [N] | herní | základní | katalog ECSS | enum: `any` / `all` / práh počtu | druh | U skupiny s více vitálními objekty říká, kolik jich musí zůstat funkčních. Jedna hlava: ztráta = smrt. Hydra/kerberos: `any`, smrt až po ztrátě poslední hlavy. Trup je jeden a vitální vždy. Bez tohoto pravidla by příznak `is_vital` u více hlav znamenal smrt při ztrátě kterékoli. | M02, M12 | Přežití ztráty hlavy u vícehlavých tvorů bez speciálního kódu. | volitelná; chybí = výchozí ztráta kteréhokoli vitálního objektu znamená smrt |
| Zbývající vitální objekty [N] | herní | dopočítaná | tělo jedince, pravidlo vitality | počet podle skupiny | instance | Počet funkčních vitálních objektů skupiny proti pravidlu vitality. | M02, M12, M06 | Blízkost smrti, rozhodnutí o útěku a léčbě. | povinná dopočítaná; bez vitálních objektů 0 a varování profilu |
| Smrt ztrátou objektu [N] | herní | runtime událost | zdraví M12 | událost | instance | Když funkční vitální objekty klesnou pod pravidlo vitality, M12 vyhlásí smrt s příčinou zranění. Ztráta nevitálního objektu sama smrt ani útěk nespouští [R pro zranění obecně]. | M12, M06, M14 | Přechod do mrtvoly, ukončení činností. | povinná událost zdraví; bez M12 neaplikovatelné, ztráta objektu smrt nevyhlásí |
| Kaskáda ztráty objektu [N] | herní | dopočítaná / runtime | tělo jedince | seznam odebraných částí a funkcí | instance | Ztracený objekt odebere své části, funkce, smysly, úchop, útočné možnosti a pohybové orgány ze všech dopočtů sekce 2.5. Držený nástroj v ztraceném objektu padá do světa [N]. | M02, M04, M05, M11, M12, M17 | Jedno pravidlo místo speciálních případů pro každý druh a část. | povinná dopočítaná; vždy plyne ze stavu těla |
| Regenerace objektu [N] | herní | základní / runtime | katalog ECSS, zdraví M12 | ano/ne, doba dorůstání | druh / instance | Zatím nedefinováno. Hydra dorůstání hlav by byla data druhu, ne výjimka v kódu. | M02, M12 | Fantastičtí tvorové; mimo první definici, jen zaznamenat jako možnost. | volitelná; chybí = neaplikovatelné, ztracený objekt nedorůstá |

### 2.7 Příklady převodu dnešních profilů na objekty [P data, N tvar]

| Tvor | Objekty těla | Dopočty |
| --- | --- | --- |
| Člověk | trup ×1 (vitální, kůže); hlava ×1 (oči ×2, uši ×2, ústa ×1; vitální); končetina `ruka` ×2 (úchop plný, útok); končetina `noha` ×2 (pohyb, útok) | volné části 2; smysly zrak/sluch/čich; pohyb země |
| Vlk | trup ×1 (vitální, srst); hlava ×1 (oči ×2, uši ×2, ústa ×1 s úchopem částečným a útokem; vitální); končetina `noha` ×4 (pohyb, útok, drápy); ocas ×1 | volné části 1 (ústa); útočné možnosti zuby a drápy; pohyb země |
| Jelen | trup ×1 (vitální, srst); hlava ×1 (oči ×2, uši ×2, ústa ×1, parohy ×2 s útokem a obranou; vitální); končetina `noha` ×4 (pohyb, útok); ocas ×1 | volné části 0; obrana parohů; pohyb země |
| Kerberos [N příklad] | trup ×1 (vitální); hlava ×3 (každá oči ×2, uši ×2, ústa ×1; pravidlo vitality `any`); končetina `noha` ×4; ocas ×1 | ztráta jedné hlavy: −2 oči, −2 uši, −1 ústa, tvor žije; smrt až po třetí |
| Sova [N příklad] | trup ×1; hlava ×1 (oči, uši, zobák s úchopem); křídlo ×2 (pohyb let); končetina `noha` ×2 (úchop částečný, drápy) | pohyb let i země; v letu jsou křídla obsazená, volný úchop nesou nohy |
| Chobotnice [N příklad] | trup ×1 (vitální); hlava ×1 (oči); chapadlo ×8 (úchop chapadlový, útok, pohyb) | volné části až 8 podle obsazení; pohyb plavání/plazení |

Dnešní dopočtené hodnoty z diagramu anatomie pro srovnání [P]:
člověk volné části 2, vlk 1, jelen 0, zajíc 0; vitální část má každý
právě jednu (hlavu), protože trup v dnešním tvaru chybí. Objektový
tvar přidá trup jako druhý vitální objekt a počty se změní; to je
vědomý důsledek, ne chyba převodu.

### 2.8 Validace anatomie (lapsy)

Dnešní pracovní pravidla [P] a jejich objektové pokračování [N].
Porušení lapsů je zatím varování, ne chyba (R2-11); neznámý typ,
funkce, úchop či kód obrany je chyba.

- Úchop deklarovaný bez objektu či části s funkcí `uchop`.
- Lichý počet párové skupiny (křídla, ploutve, párové končetiny).
- Smyslový orgán mimo hlavu, respektive část v nepovolené skupině.
- Jediný pohybový objekt u tvora s rychlostí po zemi.
- Sprint nad 30 délek těla za sekundu; křídla při hmotnosti nad 30 kg.
  Prahy jsou pracovní návrh; katalog dnes žádný laps nehlásí, zajíc je
  nejblíž sprintovému prahu na 24 délkách těla za sekundu.
- Profil bez vitálního objektu (varování, R2-16b).
- [N] Prostředí pohybu druhu bez odpovídajících pohybových orgánů
  a naopak: let bez křídel, plavání bez ploutví, chapadel nebo ocasu.
- [N] Součet podílů hmotnosti objektů není 1; trup chybí.
- [N] Pravidlo vitality u skupiny s jedním objektem jiné než „ztráta =
  smrt“ nedává smysl a má se hlásit.


### 2.9 Cvičné zpracování: oblast hlava [N]

Tato sekce je cvičné zpracování první oblasti do hloubky podle vzoru:
jaká oblast se řeší, co obsahuje, jaké varianty má a co daná varianta
umí nebo jaké má vlastnosti. Není to rozhodnutí o hodnotách. Čísla
v příkladech jsou pracovní ilustrace [P], ne katalogová kalibrace.
Smysl cvičení je ověřit tvar dat: organismus se sestaví z presetů
objektů a schopností, souvislosti hlídá validace a hodnoty vnímání
vznikají dopočtem, ne ručním zadáváním všech parametrů.

Oblast hlava řeší smyslové orgány, příjem potravy, vrozené zbraně
a úchop na hlavě. Anatomie (M02) vlastní strukturu, vnímání (M04)
z ní dopočítává vstupy smyslů, boj (M11) útočné možnosti a výživa
(M03) příjem potravy. Překryv modulů je tady provázání, ne duplicita:
každá hodnota má jednoho vlastníka a ostatní moduly čtou dopočet.

Konvence názvů po refaktoru (sekce 2.11): katalogové parametry
anglicky `snake_case` (`eye_direction_deg`), herní parametry
anglicky PascalCase (`VisionAngleDeg`), česky bez diakritiky jen
slovník skupin, entit, variant a schopností. I převod 1:1 zakládá
nový herní parametr.

#### Co hlava obsahuje

Hlava je objekt skupiny `hlava` a uvnitř nese seznam entit částí.
Každá entita má variantu, počet, postavení, schopnosti, vlastnosti
a podmínky, za kterých schopnost platí. Entita, která na hlavě není,
se nezapisuje; chybějící entita znamená neaplikovatelné, ne nulu.

| Entita hlavy | Varianty [N] | Schopnosti | Vlastnosti (katalogové) | Podmínky | Počet a postavení | Povinnost; když chybí |
| --- | --- | --- | --- | --- | --- | --- |
| `oci` oči | `predni`, `bocni`, `temenni`, `slozene`, `jednoduche` | vidění; volitelně noční vidění, vnímání pohybu, barevné vidění | `eye_range_m`, `eye_field_deg`, `eye_direction_deg`, citlivost na světlo | tma, mlha, voda, oslnění mění účinný dosah násobičem | počet kusů a směr každého oka; pár symetricky, více očí seznamem | volitelná; chybí = tvor nemá zrak, `VisionRangeM` neaplikovatelné |
| `usi` uši | `boltec`, `bez_boltce`, `echolokacni`, `pohyblive` | slyšení; u netopýra echolokace (vysílání a příjem) | `ear_range_m`, směrovost, `echolocation_range_m` | hluk a vítr snižují účinný dosah; echolokace je aktivní a vydává zvuk | počet a strana; pohyblivé uši mění směr [N] | volitelná; chybí = tvor nemá sluch ani echolokaci |
| `nos` nos a čichový orgán | `cumak`, `nozdry`, `rypak` | čich; volitelně stopování | `nose_range_m`, citlivost | vítr a směr větru [N], déšť | jeden orgán, postavení vpředu | volitelná; chybí = tvor nemá čich; dnes čich v anatomii zastupují ústa, `nos` je návrh |
| `usta` ústa | `tlama`, `pysk`, `sosak` [N] | příjem potravy, úchop částečný, kousnutí | `mouth_bite_force_n`, rychlost příjmu [N] | obsazená ústa nedrží další předmět | jedny na hlavu | volitelná; chybí = příjem potravy ústy neaplikovatelný |
| `zuby` zuby | `trhakove`, `hlodave`, `bylozrave`, `kly` | útok, trhání a žvýkání potravy | typ poškození, síla skusu přes ústa | poškozené zuby snižují útok i příjem [N] | sada jako celek, ne po zubech | volitelná; chybí = kousnutí jen ústy bez zubního útoku |
| `zobak` zobák | `dravy`, `zrnity`, `vodni` | úchop zobákový, útok, příjem potravy | `beak_force_n`, délka | - | jeden na hlavu, nahrazuje ústa a zuby | volitelná; chybí = neaplikovatelné; zobák a zuby současně validace hlásí |
| `rohy` rohy | `primé`, `zakroucene`, `bocni` | útok, obrana | délka, typ poškození | ulomený roh útok ruší | pár nebo jeden, postavení na hlavě | volitelná; chybí = neaplikovatelné |
| `parohy` parohy | `lopatove`, `vetvene` | útok, obrana, popisný znak pohlaví a věku | rozpětí, počet výsad popisně | sezónní shazování [N], jen jedno pohlaví jako odchylka presetu | pár | volitelná; chybí = neaplikovatelné |
| `chobot` chobot [N, D3] | `uchopovy`, `sosaci` | úchop chobotový, čich, příjem potravy a vody | délka, síla úchopu | obsazený chobot nedrží další předmět | jeden, vpředu | volitelná; chybí = neaplikovatelné; umístění na hlavě proti variantě chapadla je D3 |
| `vibrisy` hmatové vousy [N] | `cumakove`, `ocni` | hmat na krátkou vzdálenost | `whisker_range_m` | tma hmat neomezuje | svazek jako celek | popisná až volitelná; chybí = neaplikovatelné |

Schopnost orgánu není jedno číslo. Ucho může jen slyšet, nebo
u netopýra vysílat a přijímat echolokaci. Oko může mít dosah, zorný
úhel a upravenou viditelnost za tmy, mlhy nebo pod vodou. Podmínka je
násobič účinné hodnoty pro dané prostředí, zapsaný u schopnosti
v katalogu; herní dopočet ho použije podle aktuálního prostředí
a stavu jedince.

#### Oko jako entita a celkové zorné pole

Oko je entita uvnitř hlavy, ne jeden parametr druhu. Hlava nese
seznam očí a každé oko má druh, postavení a vlastní zorný úhel:

| Hodnota oka | Skupina dat | Jednotka / typ | Logika | Povinnost; když chybí |
| --- | --- | --- | --- | --- |
| `eye_variant` | katalogová | klíč varianty: `predni`, `bocni`, `temenni`, `slozene`, `jednoduche` | Varianta předvyplní preset oka: typický směr, úhel a schopnosti. Druh mění jen odchylky. | povinná u oka; chybí = chyba presetu |
| `eye_count` | katalogová → herní | celé číslo ≥ 1 | Počet očí téže varianty a postavení v hlavě. Více druhů očí je více záznamů. | povinná; chybí = chyba šablony |
| `eye_direction_deg` | katalogová | stupně od směru hlavy, -180 až 180 | Postavení oka: vepředu blízko 0, zboku kolem ±70 až ±90, temenní nahoru [N]. Směr hlavy vůči tělu je runtime stav [N]. | povinná; chybí = výchozí 0 podle presetu varianty |
| `eye_field_deg` | katalogová | stupně 0 až 360 | Zorný úhel jednoho oka. Interval oka je `eye_direction_deg ± eye_field_deg/2`. | povinná; chybí = výchozí z presetu varianty |
| `eye_range_m` | katalogová | m | Dosah jednoho oka za referenčních podmínek. | povinná pro zrak; chybí = neznámé, oko vidí bez dosahu a validace to hlásí |
| `eye_light_coefficients` | katalogová | násobiče pro `den`, `sero`, `tma`, `oslneni` | Koeficient podle světelných podmínek. Efektivní dohled oka = `eye_range_m × koeficient světla × násobič prostředí × viditelnost cíle`. Noční oko má koeficient tmy blízko 1, denní nízký. Zpřesněno v sekci 2.11. | volitelná; chybí koeficient = 1, světlo dohled nemění |
| `eye_condition_factors` | katalogová | násobiče pro mlhu, vodu a další prostředí | Nesvětelné podmínky oka vedle světla. | volitelná; chybí = 1 |
| `eye_abilities` | katalogová → herní | množina: `nocni`, `pohyb`, `barva` | Schopnosti varianty; herní důsledek definuje M04, například noční vidění jako násobič tmy. | volitelná; chybí = prázdná množina |

Dopočty vnímání nad všemi funkčními očima všech hlav jedince:

- **Celkové zorné pole** je sjednocení intervalů všech očí.
  Příklad člověk: oči směr ±30°, úhel 120° dávají intervaly
  -90 až 30 a -30 až 90, sjednocení 180°, překryv obou očí 60°.
  Příklad jelen: oči směr ±70°, úhel 160° dávají sjednocení
  300° a překryv 20°; zboku postavené oči kryjí téměř celé okolí,
  vepředu postavené dávají větší binokulární překryv pro odhad
  vzdálenosti. Čísla jsou pracovní ilustrace [P].
- **Binokulární pole** je průnik intervalů aspoň dvou očí.
  Herní parametr `BinocularAngleDeg` [N] může nést jeho šířku.
- **Slepé sektory** jsou doplněk sjednocení do 360°. Dnešní M04 zná
  jednu výseč `VisionAngleDeg` kolem směru pohledu [R]; zda herní
  balíček ponese seznam sektorů, nebo jednu výseč a binokulární
  úhel, je rozhodnutí H1.
- **Dosah zraku** je po sektorech: v daném směru platí největší
  účinný dosah očí, jejichž interval směr kryje. Plochý export
  `VisionRangeM` je maximum přes oči za referenčních podmínek.
  Ztráta oka zmenší pole nebo překryv, dosah zbývajícího oka
  zůstává; redundance se tedy projeví v poli, ne v dosahu.
- **Účinná hodnota podle podmínek** se počítá až v situaci:
  dosah oka krát násobič světla, mlhy a vody a krát viditelnost
  cíle podle M04. Katalog drží násobiče, hra drží podmínky.

Obdobně ucho: dosah sluchu je maximum přes funkční uši, pár uší
dává směrovost jako dopočet [N] a echolokace je samostatný kanál
`EcholocationRangeM` [N] s aktivním vysíláním, takže netopýr
vnímá i bez světla, ale jeho vysílání je výstup, který mohou
slyšet ostatní. Nos: dosah čichu je maximum přes orgány, vítr
účinný dosah a směr mění až v situaci [N]. Ztráta hlavy odebere
její oči, uši i nos najednou; u více hlav dopočty běží nad
zbývajícími hlavami a smysl slábne, nezmizí.

#### Presety a sestavení organismu

Preset je šablona objektu nebo entity v kódu a datech modelu
s výchozími hodnotami varianty. Druh preset vybere a zapíše jen
odchylky, například počet hlav, přítomnost parohů u samce nebo
násobič dosahu. Souvislosti hlídá validace: zobák a zuby současně,
oko bez dosahu, echolokace bez uší, lichý počet párových očí
a podobné lapsy se hlásí při sestavení, ne až ve hře.

| Tvor | Sestavení hlavy z presetů | Odchylky | Dopočtené vnímání [P ilustrace] |
| --- | --- | --- | --- |
| Člověk | `hlava ×1`: `oci predni ×2`, `usi boltec ×2`, `nos ×1`, `usta ×1`, `zuby ×1` | žádná | pole 180°, binokulární 60°, sluch a čich základní |
| Vlk | `hlava ×1`: `oci predni ×2`, `usi boltec pohyblive ×2`, `nos cumak ×1`, `usta ×1`, `zuby trhakove ×1` | čich násobič dosahu, ústa úchop částečný | pole užší než jelen, čich nejsilnější ze příkladů, útok zuby |
| Jelen | `hlava ×1`: `oci bocni ×2`, `usi pohyblive ×2`, `nos ×1`, `usta ×1`, `parohy ×2` | parohy jen samec, sezónní [N] | pole 300°, binokulární 20°, obrana a útok parohy |
| Netopýr | `hlava ×1`: `oci jednoduche ×2`, `usi echolokacni ×2`, `nos ×1`, `usta ×1`, `zuby ×1` | zrak slabý, echolokace hlavní kanál | zrak krátký, `EcholocationRangeM` nezávislý na světle, vysílání je slyšitelný výstup |
| Hydra | `hlava ×5` z presetu `hlava_hydra`, každá `oci ×2`, `usi ×2`, `usta ×1`, `zuby ×1` | pravidlo vitality `any` | pole sjednocení pěti hlav, ztráta hlavy pole zmenší, tvor žije |
| Kerberos | `hlava ×3` z presetu hlavy vlka | pravidlo vitality `any` | tři sady smyslů a zubů, smrt až po ztrátě poslední hlavy |

#### Katalogová a herní data hlavy

Katalogová data hlavy se do hry neexportují: presety a varianty
entit, katalogové parametry očí, uší a nosu, násobiče podmínek,
provenience a validace sestavení. Herní balíček nese jen herní
parametry, každý nový i při převodu 1:1, a nemusí mít hlubokou
strukturu katalogu. Zda balíček ponese i strukturu hlavy pro
zranění částí, je otevřený bod H2; plochý tvar níže stačí pro
dnešní M04.

| Herní parametr | Zdroj v katalogu | Logika převodu | Povinnost; když chybí |
| --- | --- | --- | --- |
| `VisionRangeM` [R] | `eye_range_m` funkčních očí | maximum přes oči za referenčních podmínek | volitelná; chybí oči = neaplikovatelné |
| `VisionAngleDeg` [R] | intervaly očí | šířka sjednocení, nebo hlavní výseč podle H1 | volitelná; chybí oči = neaplikovatelné |
| `BinocularAngleDeg` [N] | průnik intervalů očí | šířka binokulárního pole | volitelná; chybí překryv = 0 |
| `NightVisionFactor` [N] | `eye_light_coefficients` pro `tma` | násobič dosahu za tmy nejlepšího oka | volitelná; chybí = výchozí podle M04 [N] |
| `HearingInputRadiusM` [R] | `ear_range_m` | maximum přes uši | volitelná; chybí uši = neaplikovatelné |
| `EcholocationRangeM` [N] | `echolocation_range_m` | samostatný kanál, aktivní vysílání | volitelná; chybí = neaplikovatelné |
| `SmellInputRadiusM` [R] | `nose_range_m` | maximum přes čichové orgány | volitelná; chybí nos = neaplikovatelné |
| Úchop a útok hlavy [R tvar] | `usta`, `zobak`, `zuby`, `rohy`, `parohy`, `chobot` | funkce a útočné možnosti jako dopočty sekce 2.5 | volitelná; chybí entity = hlava neuchopuje ani neútočí |

```mermaid
flowchart TD
    Hlava["Objekt hlava<br/>1 az n instanci"]
    Oci["Oci: seznam druhu oci<br/>pocet, smer, uhel, dosah, podminky"]
    Usi["Usi: slyset nebo echolokace<br/>dosah, smerovost"]
    Nos["Nos: cich<br/>dosah, vitr"]
    Usta["Usta, zuby, zobak<br/>prijem, uchop, utok"]
    Rohy["Rohy, parohy, chobot<br/>utok, obrana, uchop"]
    Pole["Dopocet: celkove zorne pole<br/>sjednoceni intervalu oci"]
    Binok["Dopocet: binokularni pole<br/>prunik intervalu"]
    Vnimani["Herni balicek vnimani<br/>VisionRangeM, VisionAngleDeg<br/>HearingInputRadiusM, SmellInputRadiusM"]
    Hlava --> Oci
    Hlava --> Usi
    Hlava --> Nos
    Hlava --> Usta
    Hlava --> Rohy
    Oci --> Pole
    Oci --> Binok
    Pole --> Vnimani
    Binok --> Vnimani
    Usi --> Vnimani
    Nos --> Vnimani
```

Diagram je i jako soubor `ecss/diagramy/hlava.mmd`.

K rozhodnutí z cvičení hlavy:

- H1: herní balíček nese seznam zorných sektorů, nebo jednu výseč
  `VisionAngleDeg` a `BinocularAngleDeg` jako dnes M04. Zpřesněno
  v sekci 2.10: katalog drží sektory vůči ose hlavy a stabilnímu
  natočení k trupu, hra si vezme fixní nebo dílčí hodnoty podle potřeby.
- H2: herní balíček nese strukturu hlavy pro zranění částí, nebo
  jen ploché dopočítané hodnoty; uvidí se u boje a zdraví.
- H3: echolokace je samostatný smyslový kanál vedle sluchu, včetně
  slyšitelného vysílání jako výstupu.
- H4: násobiče podmínek (tma, mlha, voda, hluk, vítr) žijí
  v katalogu u orgánu a hra dodává podmínky situace.
- H5: refaktor názvů parametrů je zpracovaný v sekci 2.11,
  katalogové parametry anglicky `snake_case`, herní PascalCase,
  česky jen slovník. Migrace kódu a dat je bod N1.
- H6: chobot jako část hlavy proti variantě chapadla (D3)
  a parohy jako odchylka pohlaví a sezóny v presetu.

### 2.10 Rozpracovaná anatomie celého těla [R směr, N detaily]

Tato sekce rozpracovává anatomii celou podle Janova směru: tělo se
skládá objektově z pevných skupin `hlava`, `trup`, `koncetina`,
`ocas`, `kridlo`, `ploutev` a `chapadlo`, každá skupina může mít více
instancí a uvnitř objektu jsou entity částí. Definuje se po oblastech:
jaká oblast se řeší, co obsahuje, jaké varianty má a co daná varianta
umí nebo jaké má vlastnosti. Organismus se sestaví z presetů objektů,
entit a schopností a jen z odchylek druhu, bez úplného zadávání všech
parametrů. Souvislosti hlídá validace a hodnoty pro hru vznikají
dopočtem z katalogové struktury.

Katalog drží úplnou strukturu. Podle herních potřeb se z ní vezme
a dopočítá jedna fixní hodnota, více dílčích hodnot, nebo struktura
objektů pro zranění a cílení. Co hra skutečně potřebuje, ukáže až
herní logika; export se proto nedefinuje předem jako jediný pevný
tvar. Katalogová a herní data zůstávají oddělená a do hry jde jen
herní datový balíček. I převod 1:1 zakládá nový herní parametr
s vlastním názvem, typem, jednotkou, povinností a provázáním.

Věci, které se opakují nebo se vyskytnou vícekrát s podobnou logikou,
dostanou společný sdílený modul a definici jednou. Druh, objekt ani
část si logiku nekopírují; odkazují na sdílenou definici a zapisují
jen variantu, počet, postavení a odchylky.

Zdroj diagramu:
[diagramy/anatomie-hloubka.mmd](diagramy/anatomie-hloubka.mmd).

```mermaid
flowchart TD
    Katalog["Katalog ECSS<br/>presety objektu, entit a schopnosti<br/>provenience a validace"]
    Telo["Telo organismu<br/>sestava presetu a odchylek"]
    Hlava["hlava 1 az n<br/>oci, usi, nos, usta, zuby<br/>zobak, rohy, parohy"]
    Trup["trup<br/>povrch, obrana, vnitrni organy<br/>vitalita a nosnost"]
    Koncetina["koncetina n<br/>prsty, kopyta, paraty, drapy<br/>pohyb, uchop, utok"]
    Ocas["ocas<br/>rovnovaha, uchop, zihadlo<br/>pomocny pohyb"]
    Kridlo["kridlo, pary<br/>let a plachteni"]
    Ploutev["ploutev<br/>plavani a rizeni"]
    Chapadlo["chapadlo n<br/>uchop, utok, pohyb, hmat"]
    Sdilene["Sdilene moduly definovane jednou<br/>organ, schopnost, uchop<br/>zbran, obrana, vazba na potrebu"]
    Zbran["Modul zbrane<br/>vrozene tesaky, drapy, rohy<br/>i vytvorene nastroje"]
    Dopocet["Dopocety nad funkcnimi objekty<br/>volne uchopy, sektory zraku<br/>dosahy smyslu, pohyb, utok, obrana"]
    Vitalita["Vitalita a ztrata objektu<br/>kaskada casti a funkci"]
    Balicek["Herni datovy balicek<br/>fixni hodnota, dilci hodnoty<br/>nebo struktura podle potreby hry"]
    Katalog --> Telo
    Telo --> Hlava
    Telo --> Trup
    Telo --> Koncetina
    Telo --> Ocas
    Telo --> Kridlo
    Telo --> Ploutev
    Telo --> Chapadlo
    Hlava --> Sdilene
    Trup --> Sdilene
    Koncetina --> Sdilene
    Ocas --> Sdilene
    Kridlo --> Sdilene
    Ploutev --> Sdilene
    Chapadlo --> Sdilene
    Sdilene --> Zbran
    Sdilene --> Dopocet
    Telo --> Vitalita
    Dopocet --> Balicek
    Vitalita --> Balicek
```

#### Společný tvar oblasti, objektu a entity

Každá oblast používá stejný tvar, aby se definice dala skládat
a validovat jednotně:

| Úroveň | Co nese | Skupina dat | Povinnost; když chybí |
| --- | --- | --- | --- |
| Oblast a skupina objektu | Pevný klíč skupiny, povolené entity, typické funkce, pravidlo vitality a ztráty. | katalogová | povinná; neznámá skupina je chyba validace |
| Preset objektu | Variantu, výchozí entity, počty, postavení, schopnosti a vlastnosti. | katalogová | povinný pro použitý objekt; chybí = objekt nejde sestavit |
| Instance objektu v šabloně druhu | Počet instancí, stranu, pár, pořadí, stabilní natočení vůči trupu a odchylky druhu. | katalogová → herní | povinná; nula se zapisuje výslovně nebo se objekt vynechá jako neaplikovatelný |
| Entita uvnitř objektu | Typ entity, variantu, počet, postavení, schopnosti, vlastnosti a podmínky. | katalogová | volitelná; chybí = příslušná schopnost je neaplikovatelná, ne nulová |
| Schopnost | Sdílený modul schopnosti, parametry, podmínky, aktivní nebo pasivní režim a výstup. | katalogová → herní | volitelná; chybí = entita schopnost nemá |
| Stav jedince | Stav objektu a entity, obsazení, zranění a ztráta. | herní runtime | povinný u jedince; výchozí stav je v pořádku a volný |
| Vzhled a popis | Barva, vzor, tvar a textový popis pro prezentaci. | popisná | popisná; chybí = neznámé a simulaci neřídí |
| Provenience a validace | Zdroj, stav důkazu, verze presetu, lapsy a otisk vstupu. | pomocná | popisná až povinná podle katalogu; chybí = záznam bez provenience se hlásí |

Postavení se zapisuje jen tam, kde mění dopočet: strana, přední
nebo zadní pár, pořadí instance, místo připojení a stabilní natočení
vůči ose trupu. Běžný popis typu „levá přední“ je odvozený z těchto
hodnot, ne další zdroj pravdy.

#### Hlava

Hlava je podrobně cvičně zpracovaná v sekci 2.9. Pro celou anatomii
platí její entity oči, uši, nos, ústa, zuby, zobák, rohy, parohy,
chobot a vibrisy, varianty, schopnosti a podmínky. Tady se doplňuje
pravidlo osy hlavy a exportu podle herní potřeby.

- Zorné pole oka je definované ve směru osy jeho hlavy. Interval oka
  se nejdřív spočítá vůči ose hlavy a potom se otočí o stabilní
  natočení hlavy vůči trupu. Pokud hra nepočítá s otáčením hlavy,
  je výseč pevně definovaná právě vůči tomuto stabilnímu natočení.
- U hydry a kerbera se intervaly všech hlav převádějí do společných
  souřadnic trupu a teprve tam se sjednocují. Když hlavy koukají
  stejným směrem, jejich pole se překrývají a šířka celkového pole
  neroste násobkem počtu hlav. Redundance se projeví v překryvu,
  binokulárním poli a odolnosti proti ztrátě oka nebo hlavy.
- Ztráta oka nebo hlavy může výseč zmenšit nesymetricky. Samotná
  šířka pole proto nestačí jako úplný popis; katalog drží sektory
  a export může nést levý a pravý dosah úhlu od osy trupu, střed
  výseče, binokulární překryv, slepé sektory, nebo seznam sektorů.
- Katalogová pravda jsou intervaly jednotlivých očí. Herní balíček
  si podle potřeby vezme jednu fixní spočítanou hodnotu, například
  `VisionAngleDeg`, nebo dílčí hodnoty sektorů a dosahů. Validace
  převodu ohlásí laps, když zvolený plochý export ztrácí podstatnou
  informaci, například nesouvislé pole nebo výraznou nesymetrii.
- Ucho může jen slyšet, nebo nést aktivní echolokaci. Oko nese dosah,
  úhel, postavení a násobiče viditelnosti za tmy, mlhy, vody
  a oslnění. Tesáky, zuby, rohy a parohy nesou sdílený modul zbraně,
  ústa a zobák modul úchopu a vazbu na potřebu příjmu potravy.

#### Trup

Trup je nosič těla, hlavní vitální objekt a místo obrany povrchu,
vnitřních orgánů a kapacity těla. Neřeší rychlosti ani sílu jako
vlastnosti ECSS; ty zůstávají v katalogových vlastnostech a do těla
se vážou přes rozměry, hmotnost a pohybové orgány.

| Entita trupu | Varianty [N] | Schopnosti a funkce | Vlastnosti | Podmínky a postavení | Povinnost; když chybí |
| --- | --- | --- | --- | --- | --- |
| Povrch těla | `kuze`, `srst`, `peri`, `supiny`, `krunyr`, `pancer`, `holy` | obrana, maskování popisně, tepelná ochrana [N] | kód obrany, pokrytí povrchu, tloušťka nebo kvalita [N] | mokro, línání a poškození mohou obranu měnit [N] | volitelná; chybí = obrana `zadna` |
| Hrudní a břišní část | `jednotny`, `cleneny`, `segmentovany` | vitalita, nosnost, připojení ostatních objektů | délka, šířka, podíl hmotnosti, počet segmentů | segmenty mají pořadí od hlavy k ocasu | povinná jako součást trupu; chybí = trup je jeden celek |
| Vnitřní orgány | `srdce`, `plice`, `zaludek`, `traveni`, `jedova_zlaza` a další podle potřeby | vitalita, dýchání, trávení, tvorba jedu | kapacita, rychlost, odolnost orgánu [N] | zranění trupu může orgán omezit bez ztráty celého trupu [N] | volitelná do hloubky; chybí = orgán se samostatně neřeší a vitalitu nese trup |
| Hřbetní a břišní výrůstky | `ostny`, `ploutevni_lem`, `hrbetni_vyrustky` | obrana, útok výjimečně, stabilizace ve vodě | počet, délka, modul zbraně u ostnů | postavení na hřbetě nebo břiše | volitelná; chybí = neaplikovatelné |
| Mléčné, pachové a jiné žlázy | podle druhu | výživa mláďat, značkování, obranný výměšek [N] | kapacita a rychlost obnovy [N] | věk, pohlaví a období jako odchylka presetu | volitelná; chybí = schopnost neaplikovatelná |

Trup je zpravidla jeden. Segmentovaný tvor může mít více instancí
nebo jeden trup s počtem segmentů; volba je rozhodnutí A2, protože
ovlivňuje cílení zranění a ztrátu části těla. Ztráta trupu není
přežitelná. Zranění trupu bez ztráty může omezit vnitřní orgány,
pohyb a obranu podle zdraví M12.

#### Končetina

Končetina řeší pozemní pohyb, šplhání, úchop a základní útok.
Varianta určuje, které entity a schopnosti dávají smysl; ruka, noha,
tlapa a kopyto nejsou další skupiny.

| Entita končetiny | Varianty [N] | Schopnosti a funkce | Vlastnosti | Podmínky a postavení | Povinnost; když chybí |
| --- | --- | --- | --- | --- | --- |
| Celá končetina | `ruka`, `noha`, `predni_noha`, `zadni_noha`, `tlapa`, `kopytova_noha`, `hmyzi_noha`, `pavouci_noha` | pohyb, šplhání, skok, úchop podle varianty, útok | délka, nosnost, příspěvek k rychlosti [N], stabilní natočení | strana, přední nebo zadní pár, pořadí u více párů; při běhu obsazená pohybem | volitelná skupina; chybí = pozemní pohyb končetinami neaplikovatelný |
| Dlaň, chodidlo nebo tlapa | `dlan`, `chodidlo`, `tlapa`, `polstarky` | úchop, opora, tichý pohyb [N], hmat | plocha opory, citlivost, grip modul | měkký nebo tvrdý povrch mění účinnost [N] | volitelná; chybí = končetina končí bez zvláštní koncové entity |
| Prsty | `palec_protistojny`, `prsty_uchopove`, `prsty_behove`, `srostle` | úchop, manipulace, šplhání | počet prstů, délka, síla úchopu, obratnost úchopu | obsazený úchop nedrží další předmět | volitelná; chybí = jemný úchop prsty neaplikovatelný |
| Kopyto | `jednoduche`, `rozeklane`, `dvojite` | opora, běh, kop jako modul zbraně | tvrdost, plocha, typ poškození kopu | tvrdý povrch, led a bláto mění pohyb [N] | volitelná; chybí = neaplikovatelné; kopyto a prsty s plným úchopem validace hlásí |
| Drápy a pařáty | `drapy_behove`, `drapy_uchopove`, `paraty_drave`, `zatahovatelne` | útok, úchop kořisti, šplhání | délka, ostrost, modul zbraně, grip modul | zatažené drápy neútočí a nehlukují [N] | volitelná; chybí = útok drápy neaplikovatelný |
| Ostruha a další výrůstky | `ostruha`, `trn` | útok jako modul zbraně | délka, typ poškození | postavení na zadní straně končetiny | volitelná; chybí = neaplikovatelné |

Druhy úchopů končetiny jsou sdílený modul úchopu: žádný, částečný
tlapou, plný rukou s protistojným palcem, pařátový úchop kořisti
a případně úchop nohou. Základní útok končetiny nese modul zbraně:
drápy a pařáty řežou nebo bodají, kopyto kope, pěst a tlapa útočí
tupě. Ztráta končetiny odebere její úchop, zbraň a příspěvek
k pohybu; ztráta prstů nebo drápů může úchop a útok jen omezit.

#### Ocas

Ocas řeší rovnováhu, pomocný pohyb, úchop, útok a popisné signály.
Není povinnou součástí těla a jeho ztráta zpravidla není smrtelná.

| Entita ocasu | Varianty [N] | Schopnosti a funkce | Vlastnosti | Podmínky a postavení | Povinnost; když chybí |
| --- | --- | --- | --- | --- | --- |
| Celý ocas | `kratky`, `dlouhy`, `chapavy`, `ploutevni`, `kyjovity`, `zihadlovy` | rovnováha, pomocný pohyb, úchop, útok, signalizace popisně | délka, podíl hmotnosti, pohyblivost | jeden vzadu; u více ocasů pořadí a strana | volitelná; chybí = neaplikovatelné |
| Špička a kyj | `spicka`, `kyj`, `ostny` | útok jako modul zbraně | hmotnost kyje, typ poškození, dosah švihu | švih potřebuje volný prostor [N] | volitelná; chybí = ocasní útok jen základním švihem nebo žádný |
| Žihadlo | `jedove`, `bez_jedu` | útok, jed jako podmínka zbraně | délka, zásoba jedu, obnova jedu [N] | jed se spotřebovává a obnovuje podle schopnosti | volitelná; chybí = neaplikovatelné |
| Ploutevní lem | `svisly`, `vodorovny` | plavání a řízení ve vodě | plocha, tuhost | účinný jen ve vodě | volitelná; chybí = ocas ve vodě jen pomáhá rovnováze |
| Chápavý konec | `chapavy_konec`, `prstovy_konec` | úchop jako sdílený modul | síla a kapacita úchopu | obsazený ocas nedrží další předmět a hůř vyvažuje [N] | volitelná; chybí = úchop ocasem neaplikovatelný |

#### Křídlo

Křídlo řeší let a plachtění. Počet se zapisuje po párech a instance
nesou stranu a číslo páru, protože ztráta jednoho křídla z páru má
jiný důsledek než ztráta celého páru u tvora s více páry.

| Entita křídla | Varianty [N] | Schopnosti a funkce | Vlastnosti | Podmínky a postavení | Povinnost; když chybí |
| --- | --- | --- | --- | --- | --- |
| Celé křídlo | `pernate`, `blanite_netopyri`, `hmyzi`, `klouzave` | let, plachtění, brzdění, výjimečně útok | rozpětí, plocha, nosnost vztlaku, skládací ano/ne | pár, strana, číslo páru; v letu obsazené; mokré nebo poškozené křídlo má nižší účinnost [N] | volitelná skupina; chybí = let neaplikovatelný |
| Letky nebo blána | `letky`, `blana`, `supiny` | vztlak a řízení letu | plocha, poškození plochy [N] | chybějící letky snižují vztlak, ne nutně ruší let | volitelná do hloubky; chybí = plocha se řeší jen na celém křídle |
| Dráp na křídle | `drap_kridelni` | útok a šplhání jako modul zbraně a úchopu | délka, typ poškození | použitelný hlavně mimo let [N] | volitelná; chybí = neaplikovatelné |
| Rameno a připojení | podle varianty křídla | přenos síly letu, zranitelnost | nosnost, podíl hmotnosti | připojení k trupu, strana | popisná až volitelná; chybí = připojení se samostatně neřeší |

Let není jen přítomnost křídel. Dopočet ověří úplnost párů, plochu
a vztlak proti hmotnosti a rychlosti letu z katalogových vlastností.
Práh hmotnosti pro křídla a vzorec vztlaku zůstávají pracovní
rozhodnutí A4; anatomie dodává orgány, ECSS dodává rychlosti
a rozměry, pohyb M05 dodává herní použití.

#### Ploutev

Ploutev řeší plavání, řízení a stabilizaci ve vodě. Postavení
rozhoduje o funkci víc než samotný počet.

| Entita ploutve | Varianty [N] | Schopnosti a funkce | Vlastnosti | Podmínky a postavení | Povinnost; když chybí |
| --- | --- | --- | --- | --- | --- |
| Celá ploutev | `prsni`, `brisni`, `hrbetni`, `ritni`, `ocasni` | pohon, řízení, stabilizace, brzdění | plocha, tuhost, příspěvek k rychlosti a obratnosti [N] | strana u párových, poloha na trupu u nepárových; účinná ve vodě | volitelná skupina; chybí = plavání ploutvemi neaplikovatelné |
| Paprsky a blána | `mekke_paprsky`, `tvrde_paprsky`, `blana` | tvar ploutve, obrana ostny | počet paprsků popisně, ostrost ostnů | poškození plochy snižuje účinnost [N] | volitelná do hloubky; chybí = plocha jen na celé ploutvi |
| Trny ploutve | `trny_jedove`, `trny_bez_jedu` | obrana a útok jako modul zbraně | délka, jed a obnova [N] | aktivní při dotyku nebo útoku podle schopnosti | volitelná; chybí = neaplikovatelné |

Ocasní ploutev může být entita ocasu, nebo samostatný objekt skupiny
`ploutev` připojený k ocasu. Volba musí být jedna v katalogu
variant, aby se pohon ve vodě nepočítal dvakrát. Ztráta párové
ploutve zhorší řízení nesymetricky, ztráta hřbetní ploutve hlavně
stabilitu.

#### Chapadlo

Chapadlo řeší úchop, útok, pohyb a hmat bez pevné kostry končetiny.
Každé chapadlo je samostatný objekt, aby ztráta jednoho odebrala
právě jeho úchop a útok.

| Entita chapadla | Varianty [N] | Schopnosti a funkce | Vlastnosti | Podmínky a postavení | Povinnost; když chybí |
| --- | --- | --- | --- | --- | --- |
| Celé chapadlo | `uchopove`, `zahave`, `krmne`, `pohybove` | úchop, útok, plazení, plavání, hmat | délka, síla, kapacita úchopu, pohyblivost | pořadí kolem těla, strana; obsazené chapadlo nedrží další předmět | volitelná skupina; chybí = úchop chapadlem neaplikovatelný |
| Přísavky | `prisavky_radove`, `prisavky_koncove` | úchop a držení kořisti | počet popisně, síla přisátí | hladký a mokrý povrch mění účinnost [N] | volitelná; chybí = úchop jen ovinutím |
| Žahavé buňky | `zahave_bunky` | útok a obrana, jed | síla žahnutí, obnova [N] | dotyk spouští schopnost; vlastní tělo musí být odolné [N] | volitelná; chybí = neaplikovatelné |
| Špička chapadla | `spicka_citlive`, `kyj_prisavkovy`, `drap_koncovy` | jemný úchop, hmat, útok | citlivost, modul zbraně u drápu | konec chapadla, postavení v prostoru runtime | volitelná; chybí = chapadlo končí bez zvláštní entity |
| Chobot jako příbuzný tvar | `chobot` [D3/H6] | úchop, čich, příjem potravy a vody | délka, síla úchopu, dosah čichu | připojení k hlavě proti variantě chapadla je otevřené rozhodnutí | volitelná; chybí = neaplikovatelné |


#### Sdílené moduly anatomie a příbuzné logiky

Sdílený modul je definice jednou v datech modelu nebo katalogu.
Objekt, entita, předmět i činnost na něj odkazují a doplňují jen
vlastní parametry. Tím se stejná logika nepíše zvlášť pro tesáky,
drápy, rohy, nůž a meč, ani zvlášť pro oko, ucho a nos.

| Sdílený modul | Definice jednou | Kde se používá | Vlastní data použití | Dopočet nebo herní použití | Povinnost; když chybí |
| --- | --- | --- | --- | --- | --- |
| Objekt těla | Skupina, povolené entity, vitalita, ztráta a stav. | hlava, trup, končetina, ocas, křídlo, ploutev, chapadlo | varianta, počet, strana, pár, pořadí, natočení, odchylky | funkční objekty, kaskáda ztráty, úplnost těla | povinný pro každou část těla; chybí = tvor nemá anatomii |
| Entita části | Typ entity, povolené skupiny, varianty a výchozí schopnosti. | oči, zuby, prsty, kopyta, přísavky a další | počet, postavení, stav, odchylky | funkce objektu a těla | volitelná; chybí = schopnost entity neaplikovatelná |
| Orgán | Smyslová nebo vnitřní funkce, vstup, dosah, citlivost, podmínky a redundance. | oko, ucho, nos, vibrisy, žaludek, jedová žláza | varianta, parametry, stav | účinná hodnota smyslu nebo vnitřní funkce v situaci | volitelný; chybí = příslušný smysl nebo funkce neaplikovatelná |
| Schopnost | Co varianta umí, aktivní nebo pasivní režim, parametry, podmínky, násobiče, cena a výstup. | vidění, echolokace, let, úchop, jed, trávení | úroveň nebo parametry nositele, zapnutí v situaci | účinná hodnota po podmínkách a stavu | volitelná; chybí = schopnost tvor nemá |
| Úchop | Typ úchopu, kapacita, síla, obratnost, požadavky na předmět a obsazení. | ruka, tlapa, pařát, ústa, zobák, ocas, chapadlo, chobot | nositel, počet volných úchopů, držený předmět | volné části podle typu úchopu, použitelnost nástroje | volitelný; chybí = žádný úchop daného typu |
| Zbraň | Útočný profil, typ poškození, dosah, rychlost, přesnost, požadavky, podmínky a zvláštní účinky. | tesáky, zuby, drápy, pařáty, kopyta, rohy, parohy, žihadlo, ostny i vytvořené zbraně | nositel nebo předmět, stav, obsazený úchop, munice nebo jed | útočné možnosti, výběr zbraně, zásah a poškození v M11 | volitelný; chybí = nositel touto cestou neútočí |
| Obrana | Povrch, pokrytí, kvalita, odolnosti a zranitelnosti podle typu poškození. | kůže, srst, peří, šupiny, krunýř, rohy, ostny, štít a zbroj jako předměty | objekt nebo předmět, pokrytá plocha, stav | obrana zasaženého objektu, případně vážený průměr těla | volitelná; chybí = obrana `zadna` |
| Vazba na potřebu | Potřeba, role zdroje, spotřebitele, kapacity nebo rychlosti, podmínky a jednotka toku. | ústa a zobák pro příjem, žaludek pro kapacitu, pohybové orgány pro výdej, žlázy pro tvorbu | nositel, rychlost, kapacita, stav | příjem a výdej potřeb M03, péče o tělo a omezení činností | volitelná; chybí = anatomie potřebu přímo neovlivňuje |
| Pohybový efektor | Prostředí, způsob pohybu, příspěvek k rychlosti, obratnosti, nosnosti a ceně pohybu. | končetiny, křídla, ploutve, chapadla, ocas | počet, pár, stav, obsazení | schopnost pohybu v prostředí a omezení po ztrátě | volitelný; chybí = pohyb tímto efektorem neaplikovatelný |
| Preset a odchylka | Šablona objektu, entity nebo schopnosti a evidovaná změna proti šabloně. | celý katalog druhů | vybraný preset, odchylky druhu, pohlaví a věku | sestavení organismu bez ručního zadávání všech parametrů | povinný mechanismus katalogu; chybí preset = objekt se musí definovat celý a validace to hlásí |

Modul zbraně je společný pro vrozené a vytvořené zbraně. Rozdíl je
v nositeli a životním cyklu, ne v útočné logice:

| Vlastnost zbraně | Vrozená zbraň | Vytvořená zbraň |
| --- | --- | --- |
| Nositel | Entita těla, například tesáky v ústech, drápy na končetině, rohy na hlavě, žihadlo na ocasu. | Předmět v inventáři nebo ve světě. |
| Získání a ztráta | Vzniká s tělem jedince; zranění nebo ztráta entity a objektu ji omezí nebo odebere. | Získá se, drží, odkládá, ztrácí a předává jako předmět. |
| Úchop | Může úchop nepotřebovat, například tesáky, nebo obsazovat vlastní objekt, například pařát držící kořist. | Vyžaduje volný úchop odpovídajícího typu, kapacity a síly. |
| Použitelnost | Plyne z přítomnosti a stavu entity. | Porovnávají se požadavky zbraně s profilem tvora: úchop, síla, velikost, dovednost a znalost. |
| Stav a spotřeba | Poškození těla, únava, zásoba jedu a obnova. | Opotřebení předmětu, munice, nabíjení a údržba. |
| Herní parametry | Nový herní parametr útočné možnosti vázaný na objekt nebo entitu, pokud hra strukturu potřebuje. | Nový herní parametr předmětu; útočná logika čte stejný modul zbraně. |

Stejný princip platí pro obranu: krunýř trupu, šupiny, rohy a štít
sdílejí modul obrany, ale krunýř je vázaný na trup a štít na úchop
a inventář. Orgán a schopnost se sdílejí mezi hlavou, trupem
i chapadlem, aby echolokace, jed, čich a trávení neměly pokaždé
jiný tvar dat.

#### Dopočty nad celým tělem

Dopočty běží nad funkčními objekty a entitami jedince. Šablona druhu
dává dopočet typického nepoškozeného jedince; runtime stav, obsazení
a podmínky situace dávají účinnou hodnotu. Katalogové hodnoty se
dopočtem nemění.

| Dopočet | Vstupy | Logika | Výstup pro hru | Když vstup chybí |
| --- | --- | --- | --- | --- |
| Funkční objekty a entity | Stav objektu a entity, pravidlo ztráty objektu | Ztracený objekt odebere všechny své entity; poškozená entita může mít sníženou účinnost podle zdraví. | Seznam použitelných objektů a entit nebo jen počty podle skupiny a funkce. | Bez stavu se počítá nepoškozené tělo šablony. |
| Volné úchopy | Kapacita úchopů, typ úchopu, obsazení nástrojem, pohybem a zraněním | Součet volné kapacity zvlášť podle typu úchopu; celkový počet volných částí je součet jen tehdy, když hra typy nerozlišuje. | Počet a typy volných úchopů pro nástroje, nesení a obouruční použití. | Bez úchopové entity je výsledek 0 pro daný typ. |
| Zorné sektory a pole | Interval každého oka, osa hlavy, stabilní natočení hlavy vůči trupu, stav očí a hlav | Interval oka se otočí do souřadnic trupu, sjednocení dá celkové pole, průnik aspoň dvou očí binokulární pole, doplněk slepé sektory, levý a pravý okraj nesymetrii. | Sektory, šířka, levý a pravý úhel, střed, binokulární úhel, slepé sektory nebo jedna fixní výseč. | Bez očí je zrak neaplikovatelný, ne pole 0 stupňů jako schopnost. |
| Dosah zraku po směrech | Dosah a interval očí, násobiče podmínek, viditelnost cíle | V daném směru platí největší účinný dosah očí kryjících směr; plochý dosah je maximum za referenčních podmínek. | Dosah podle sektoru nebo jeden `VisionRangeM` a násobiče podmínek. | Bez dosahu oka je hodnota neznámá a validace ji hlásí. |
| Sluch, echolokace, čich a hmat | Dosahy orgánů, počet a postavení, podmínky hluku, větru a prostředí | Maximum přes funkční orgány, pár orgánů přidává směrovost; echolokace je aktivní samostatný kanál s výstupem vysílání. | Dosahy a směrovost podle smyslu, aktivní kanály zvlášť. | Bez orgánu je smysl neaplikovatelný. |
| Útočné možnosti | Moduly zbraně funkčních entit a držených předmětů, úchop, stav a spotřeba | Seznam dostupných zbraní s nositelem, požadavky a omezením; výběr a čísla zásahu řeší M11. | Kandidátní zbraně pro rozhodování a boj. | Bez zbraně je seznam prázdný; tvor může být bezbranný touto cestou. |
| Obrana těla | Modul obrany objektů a entit, pokrytí, typ poškození, držená obrana | Obrana se čte pro zasažený objekt; průměr těla jen jako odvozený přehled vážený pokrytím nebo podílem hmotnosti. | Obrana podle objektu, odolnosti a zranitelnosti, případně souhrn. | Bez obrany platí `zadna`, ne neznámá obrana. |
| Pohyb podle prostředí | Pohybové efektory, páry, plocha křídel a ploutví, hmotnost, rychlosti ECSS, stav a obsazení | Prostředí je použitelné, když existuje funkční efektor a splní podmínky, například úplný pár křídel a dostatečný vztlak; ztráta efektoru rychlost a obratnost omezí podle M05. | Použitelnost prostředí, omezení rychlosti a obratnosti, cena pohybu. | Bez efektoru je prostředí neaplikovatelné, ne rychlost 0 jako naměřená schopnost. |
| Příjem a kapacita potřeb | Ústa, zobák, chobot, žaludek a další vazby na potřebu, stav entit | Rychlost příjmu je součet nebo maximum podle modulu potřeby; kapacita se čte z orgánu trupu; výdej pohybu se váže na efektory a činnosti. | Vstupy pro M03 a omezení činností M06. | Bez příjmové entity je příjem touto cestou neaplikovatelný. |
| Vitalita a smrt | Vitální objekty, pravidlo vitality skupiny, stav objektů | Funkční vitální objekty se porovnají s pravidlem skupiny; pokles pod pravidlo vyhlásí smrt v M12. | Zbývající vitální objekty, blízkost smrti, událost smrti. | Bez vitálního objektu profil varuje; smrt ztrátou se bez pravidla neodvozuje. |
| Úplnost a hmotnost těla | Podíly hmotnosti objektů, stav objektů a entit | Součet podílů funkčních objektů; bez podílů prostý podíl počtu objektů jako slabší náhrada. | Závažnost poškození, hodnota mrtvoly a kořisti po částech. | Bez podílů hmotnosti je výsledek odhad z počtu a označí se jako pracovní. |

#### Příklady sestavení z presetů

Příklady ukazují sestavu, ne katalogovou kalibraci. Čísla a varianty
jsou ilustrace tvaru; druh zapisuje presety a odchylky, dopočty
a validace dodají souvislosti.

| Tvor | Sestavení těla z presetů | Odchylky | Dopočty a důsledky |
| --- | --- | --- | --- |
| Člověk | trup; hlava s očima vpředu, ušima, nosem, ústy a zuby; končetina ruka ×2 s prsty; končetina noha ×2 | žádná zvláštní | volné úchopy 2 plné, zorné pole symetrické, pozemní pohyb, útok pěstí nebo drženou zbraní |
| Vlk | trup; hlava s očima, pohyblivýma ušima, čenichem, ústy a trháky; noha ×4 s drápy; ocas | čich silnější, ústa částečný úchop | volný úchop 1 ústy, zbraně tesáky a drápy, pozemní pohyb |
| Jelen | trup; hlava s očima zboku, ušima, nosem, ústy a parohy; noha ×4 s kopyty; ocas | parohy jen samec a sezónně | široké zorné pole, malý binokulární překryv, žádný úchop, útok parohy a kopem |
| Netopýr | trup; hlava s jednoduchýma očima a echolokačníma ušima; křídlo blanité ×2; noha ×2 s drápy | zrak slabý, echolokace hlavní kanál | let jen s úplným párem křídel, echolokace nezávislá na světle, úchop drápy mimo let |
| Kůň | trup; hlava s očima zboku, ušima, nozdrami a zuby; noha ×4 s kopyty; ocas | žádná zvláštní | žádný úchop, pozemní pohyb, útok kopem a kousnutím, široké pole |
| Hydra | trup; hlava ×5 z presetu hlavy s očima, ušima, ústy a zuby; noha ×4; ocas | pravidlo vitality hlav `any` | pole je sjednocení pěti hlav v souřadnicích trupu, ztráta hlavy pole a zbraně zmenší, smrt až po poslední hlavě |
| Kerberos | trup; hlava vlka ×3; noha ×4; ocas | pravidlo vitality hlav `any` | tři sady smyslů a tesáků, překryv polí při stejném směru hlav, ztráta hlavy tvor přežije |
| Drak [ilustrace] | trup s šupinami; hlava s očima, ušima, nozdrami, ústy a zuby; končetina pařát ×4; křídlo blanité ×2; ocas s kyjem nebo ostny | ohnivá žláza jako schopnost orgánu [N], obrana šupin | let, pozemní pohyb, úchop pařáty, zbraně zuby, drápy, ocas a zvláštní schopnost; ztráta křídla let zruší, pozemní pohyb zůstane |

#### Validace anatomie do hloubky

Validace hlídá souvislosti při sestavení katalogu a presetu, aby
chyba vznikla v datech, ne až v herní logice. Laps je varování,
neznámá skupina, entita, varianta, schopnost nebo modul je chyba.

- Entita v nepovolené skupině, například oko na končetině bez
  výslovné fantastické odchylky, zuby a zobák současně na jedné hlavě,
  kopyto a prsty s plným úchopem na téže končetině.
- Úchop deklarovaný bez úchopové entity, nástrojový požadavek bez
  odpovídajícího typu úchopu v presetu druhu, kapacita úchopu menší
  než součet povinně držených předmětů v presetu.
- Zbraň bez nositele, vrozená zbraň na entitě bez funkce útoku,
  jedová zbraň bez jedové žlázy nebo zásoby jedu.
- Let bez křídel, neúplný pár křídel, plocha křídel a hmotnost
  v rozporu s pracovním prahem vztlaku, plavání bez ploutví,
  chapadel, ocasu nebo jiného pohybového efektoru vody.
- Smysl bez orgánu, oko bez dosahu a úhlu, echolokace bez uší nebo
  vysílací entity, čich bez nosu nebo jiné čichové entity.
- Profil bez trupu nebo vitálního objektu, pravidlo vitality
  u skupiny s jedním objektem, součet podílů hmotnosti objektů
  mimo toleranci.
- Plochý export zorného pole ztrácí nesouvislé sektory nebo
  nesymetrii nad tolerancí; export pak musí nést dílčí hodnoty,
  nebo validace ohlásí laps převodu.
- Preset odkazuje na neznámý sdílený modul, variantu nebo schopnost;
  odchylka mění hodnotu, kterou preset ani katalog nemá.

#### K rozhodnutí z rozpracované anatomie

- A1: názvy parametrů a klíčů jsou refaktorované v dokumentu
  v sekci 2.11 včetně mapovací tabulky migrace slovníku anatomie.
  Migrace katalogu, adaptéru, presetů a otisků je bod N1
  a potřebuje souhlas Jana.
- A2: trup jako jeden objekt, více segmentů, nebo jeden objekt
  s počtem segmentů; a jak hluboko řešit vnitřní orgány trupu.
- A3: katalog variant končetiny a hranice mezi variantou, entitou
  a schopností, například pařát jako varianta končetiny, entita
  drápů, nebo obojí v presetu.
- A4: vzorec a prahy letu a plavání z plochy orgánů, hmotnosti
  a rychlostí ECSS; dnešní prahy lapsů jsou pracovní.
- A5: číselný model modulu zbraně a obrany pro M11 a M12, včetně
  typů poškození, odolností, zranitelností, jedu a opotřebení.
- A6: rozsah vazby anatomie na potřeby, hlavně příjem potravy,
  kapacita žaludku, dýchání, tepelná ochrana a péče o tělo.
- A7: tvar herního balíčku podle potřeby hry: fixní hodnoty,
  dílčí hodnoty, nebo struktura objektů pro zranění, cílení
  a inventář. Katalog strukturu drží vždy.
- A8: regenerace objektů a entit, dorůstání hlav, ocasu, zubů
  a parohů jako data druhu a pravidla zdraví.
- A9: chobot jako část hlavy, varianta chapadla, nebo samostatná
  entita se sdílenými moduly úchopu, čichu a příjmu.
- A10: deklarovaný počet úchopových částí zrušit a volné úchopy
  počítat jen z objektů, entit, stavu a obsazení, nebo deklaraci
  nechat jako validační strop katalogu.


### 2.11 Oblasti datového modelu, speciální schopnosti a refaktor názvů [R směr, N detaily]

Janův směr z 2026-12-16: datový model se sestavuje po oblastech
a do hloubky. Každá oblast se definuje stejným vzorem: jaká oblast
se řeší, co obsahuje, jaké varianty má a co daná varianta umí nebo
jaké má vlastnosti. Opakovaná logika dostane společný sdílený modul
definovaný jednou. Organismus se sestaví z presetů objektů, entit
a schopností a jen z odchylek druhu, bez úplného zadávání všech
parametrů; souvislosti hlídá validace a hodnoty pro hru vznikají
dopočtem. Katalog drží úplnou strukturu a podle herních potřeb se
z ní vezme a dopočítá fixní hodnota, více dílčích hodnot, nebo
struktura. Do hry jde jen herní datový balíček a i převod 1:1
zakládá nový herní parametr. Skupiny dat jsou herní, popisná,
katalogová a pomocná a povinnost je povinná, volitelná, nebo
popisná, včetně chování při chybění (sekce 0.1).

Zdroj diagramu:
[diagramy/oblasti-datoveho-modelu.mmd](diagramy/oblasti-datoveho-modelu.mmd).

```mermaid
flowchart TD
    Katalog["Katalog ECSS<br/>realna, odhadnuta a vyznacne<br/>fiktivni data, presety a odchylky"]
    Anatomie["Anatomie<br/>hlava, trup, koncetina, ocas<br/>kridlo, ploutev, chapadlo"]
    Fyzicke["Fyzicke metriky<br/>rychlosti, vykony, pomery<br/>rozmery a hmotnost"]
    Intelekt["Intelekt a inteligence<br/>dilci kapacity a autonomie"]
    Socialni["Socialni chovani<br/>vazby, skupina, komunikace"]
    Osobnost["Osobnost<br/>rysy, emoce, nalada<br/>preference a temperament"]
    Potreby["Potreby prevzate<br/>koncept potreb, M03 a M06<br/>strom, prostredky, cinnosti, ceny"]
    Specialni["Specialni schopnosti<br/>modifikatory hodnot<br/>nasobeni, pricteni, prepsani"]
    Indexace["Indexace a dopocety<br/>skore, index, rozsah<br/>efektivni hodnoty podle podminek"]
    Prevod["Prevodnik a evidovane odchylky<br/>jedina hranice vrstev"]
    Balicek["Herni datovy balicek<br/>jen herni parametry<br/>fixni, dilci, nebo struktura"]
    Hra["Organismus a herni logika<br/>M01 az M20"]
    Katalog --> Anatomie
    Katalog --> Fyzicke
    Katalog --> Intelekt
    Katalog --> Socialni
    Katalog --> Osobnost
    Anatomie --> Indexace
    Fyzicke --> Indexace
    Intelekt --> Indexace
    Socialni --> Indexace
    Osobnost --> Indexace
    Potreby --> Indexace
    Specialni --> Indexace
    Indexace --> Prevod
    Prevod --> Balicek
    Balicek --> Hra
    Potreby --> Hra
```

#### Refaktor názvů parametrů

Konvence názvů po refaktoru dokumentu:

- Katalogové parametry, vlastnosti, metriky a surové metriky mají
  anglický název `snake_case` s jednotkou v příponě, kde jednotka
  existuje, například `mass_kg`, `vision_range_m`,
  `visual_field_deg`, `eye_direction_deg` a `daily_energy_kj`.
  Tak už je pojmenovaný dnešní katalog: 11 vlastností, 35 metrik
  a 18 surových metrik v `ecss/model/model.json`
  (`ecss-model-2a-2`).
- Herní parametry mají anglický název PascalCase s jednotkou
  v příponě, například `MassKg`, `VisionRangeM`,
  `VisionAngleDeg` a `EcholocationRangeM`. I převod 1:1 zakládá
  nový herní parametr, herní parametr není alias katalogového.
- Česky bez diakritiky zůstává jen slovník: skupiny objektů těla,
  entity, varianty, schopnosti, funkce, typy úchopu a kódy obrany,
  například `hlava`, `trup`, `koncetina`, `oci`, `predni`,
  `bocni`, `echolokacni`, `uchop`, `utok`, `plny` a `kuze`.
  Český je i popisek pro člověka, ten ale není klíč.
- Id modulů Organismu (`identita`, `anatomie`, `potreby`,
  `vyziva`, `vnimani`, `pohyb`, `rozhodovani`, `cinnosti` a další)
  jsou data specifikace a nepřekládají se; nejsou to názvy
  parametrů ECSS.
- Runtime klíče instance v kódu Organismu, například `hunger`,
  `stomach_kj` a `fatigue_points`, se tímto refaktorem nemění.
  Změna kódu, katalogových dat a otisků je samostatný krok
  a potřebuje Janův souhlas s migrací a regenerací otisků
  a presetů, protože otisk presetu typy částí zahrnuje.

Přejmenování parametrů v dokumentu, staré na nové:

| Starý název v dokumentu | Nový katalogový název | Význam |
| --- | --- | --- |
| `hmotnost_kg` | `mass_kg` | typická hmotnost druhu, v katalogu už existuje |
| `denni_energie_kj` | `daily_energy_kj` | denní energetická potřeba, v katalogu už existuje |
| `kapacita_zaludku_kj` | `stomach_capacity_kj` | kapacita žaludku, v katalogu už existuje |
| `oko_druh` | `eye_variant` | varianta oka, hodnota je český klíč slovníku |
| `oko_pocet` | `eye_count` | počet očí téže varianty a postavení |
| `oko_smer_deg` | `eye_direction_deg` | směr oka vůči ose hlavy |
| `oko_uhel_deg` | `eye_field_deg` | zorný úhel jednoho oka, celkové pole je `visual_field_deg` |
| `oko_dosah_m` | `eye_range_m` | dosah jednoho oka za referenčních podmínek, souhrnný dosah je `vision_range_m` |
| `oko_podminky` | `eye_condition_factors` | násobiče podmínek oka, světlo se zpřesňuje níže |
| `oko_schopnosti` | `eye_abilities` | schopnosti oka, hodnoty jsou české klíče slovníku |
| `ucho_dosah_m` | `ear_range_m` | dosah jednoho ucha, souhrnný dosah je `hearing_range_m` |
| `echolokace_dosah_m` | `echolocation_range_m` | dosah echolokace |
| `nos_dosah_m` | `nose_range_m` | dosah čichového orgánu, souhrnný dosah je `smell_range_m` |
| `usta_sila_skusu_n` | `mouth_bite_force_n` | síla skusu úst |
| `zobak_sila_n` | `beak_force_n` | síla zobáku |
| `vibrisy_dosah_m` | `whisker_range_m` | dosah hmatových vousů |

Mapovací tabulka migrace slovníku anatomie, staré na nové. Dnešní
slovník v modelu má 12 typů částí (`hlava`, `ruka`, `noha`,
`kridlo`, `ocas`, `chapadlo`, `oko`, `ucho`, `usta`, `drap`,
`ploutev`, `roh`), 5 funkcí, 6 typů úchopu a 4 kódy obrany
a používá ho 5 katalogových profilů. Nová anatomie z něj dělá
strukturální migraci, ne přejmenování: přibývá skupina `trup`,
`ruka` a `noha` se slučují do skupiny `koncetina` jako varianty
a `oko`, `ucho`, `usta`, `drap` a `roh` se přesouvají na entity
uvnitř objektů. Migrace znamená novou verzi modelu, úpravu
validátoru, který má staré typy natvrdo, a regeneraci otisků
a presetů. Kód a data se touto sekcí nemění.

| Starý klíč a úroveň | Nový klíč a úroveň | Migrace |
| --- | --- | --- |
| `hlava`, typ části | `hlava`, skupina objektu | zůstává, entity uvnitř se doplní |
| chybí | `trup`, skupina objektu | přibývá, dnes žádný profil trup nemá a hlava je jediná vitální část |
| `ruka`, typ části | `koncetina`, skupina objektu, varianta `ruka` | sloučení do skupiny, varianta nese úchop a prsty |
| `noha`, typ části | `koncetina`, skupina objektu, varianta `noha` a další varianty končetiny | sloučení do skupiny, varianta nese pohyb a koncovou entitu |
| `ocas`, typ části | `ocas`, skupina objektu | zůstává |
| `kridlo`, typ části | `kridlo`, skupina objektu | zůstává, počítá se po párech |
| `ploutev`, typ části | `ploutev`, skupina objektu | zůstává |
| `chapadlo`, typ části | `chapadlo`, skupina objektu | zůstává, chobot je otevřený bod A9 |
| `oko`, typ části | `oci`, entita uvnitř `hlava` | přesun na entitu, parametry `eye_*` |
| `ucho`, typ části | `usi`, entita uvnitř `hlava` | přesun na entitu, parametry `ear_*` |
| `usta`, typ části | `usta`, entita uvnitř `hlava` | přesun na entitu |
| `drap`, typ části | `drapy`, entita uvnitř `koncetina` | přesun na entitu, nese modul zbraně |
| `roh`, typ části | `rohy`, entita uvnitř `hlava` | přesun na entitu; u jelena je dnešní `roh` 2 ve skutečnosti `parohy` a migrace to opraví jako data, ne jako přejmenování |
| funkce `pohyb`, `uchop`, `utok`, `smysl`, `obrana` | funkce zůstávají, doplní se vazba na potřebu a pohybový efektor | sdílené moduly sekce 2.10 |
| typy úchopu `plny`, `castecny`, `zobak`, `chapadlo`, `chobot`, `zadny` | typy úchopu zůstávají jako slovník modulu úchopu | deklarovaný počet úchopových částí je otevřený bod A10 |
| kódy obrany `kuze`, `srst`, `krunyr`, `zadna` | kódy obrany zůstávají jako slovník modulu obrany | povrch trupu a dalších objektů |

#### Efektivní dohled oka a koeficient podle světelných podmínek

Oko nese základní dosah a koeficienty podle světelných podmínek.
Efektivní dohled je dopočet v situaci, ne uložená katalogová
hodnota:

| Hodnota oka | Skupina dat | Jednotka / typ | Logika | Povinnost; když chybí |
| --- | --- | --- | --- | --- |
| `eye_range_m` | katalogová | m | Dosah jednoho oka za referenčních podmínek, pracovní referenční podmínka je denní světlo [N potvrdit]. | povinná pro zrak; chybí = neznámé a validace hlásí oko bez dosahu |
| `eye_light_coefficients` | katalogová | násobiče pro `den`, `sero`, `tma`, `oslneni` | Koeficient světelných podmínek varianty oka. Denní oko má za tmy nízký koeficient, noční oko vysoký a za oslnění nižší. Hodnoty jsou pracovní odhad, ne kalibrace. | volitelná; chybí koeficient = 1, světlo dohled nemění |
| `eye_condition_factors` | katalogová | násobiče pro mlhu, vodu a další prostředí | Nesvětelné podmínky oka vedle světla. | volitelná; chybí = 1 |
| `effective_eye_range_m` | herní dopočítaná | m | `eye_range_m × koeficient světla × násobič prostředí × viditelnost cíle`, dále omezená sektorem oka a stavem oka a hlavy. Počítá se v situaci podle aktuálního světla a prostředí, katalog drží koeficienty a hra dodává podmínky. | povinná dopočítaná pro funkční oko; bez oka je zrak neaplikovatelný |

Herní balíček si podle potřeby vezme například `VisionRangeM`
a `NightVisionFactor`, nebo dílčí koeficienty světla jako nové
herní parametry. Speciální schopnost noční vidění koeficienty
upravuje nebo přepisuje podle pravidel níže, základní hodnoty oka
se tím nemění.

#### Speciální schopnosti jako modifikátory hodnot

Speciální schopnost je sdílený modul definovaný jednou. Nese seznam
úprav hodnot a každá úprava míří jen na určené parametry. Schopnost
sama hodnoty nekopíruje a nemění katalogový základ; účinná hodnota
vzniká složením základu, odchylek druhu, úprav schopností, stavu
jedince a podmínek situace v tomto pořadí [N potvrdit pořadí].

| Část schopnosti | Skupina dat | Obsah | Povinnost; když chybí |
| --- | --- | --- | --- |
| Klíč a varianta schopnosti | katalogová | Český klíč slovníku, například `nocni_videni` a `nesmrtelnost`, a varianta nebo úroveň schopnosti. | povinná; neznámá schopnost je chyba validace |
| Nositel a zdroj | katalogová → herní | Druh, objekt nebo entita těla, předmět, požehnání nebo jiný zdroj [N]; ztráta nositele úpravy ruší. | povinný; chybí = schopnost nemá nositele a neuplatní se |
| Seznam úprav | katalogová | Každá úprava: cílový parametr, operace, hodnota, podmínky a priorita. | povinný; prázdný seznam je popisná schopnost bez herního účinku a validace ji hlásí |
| Cílový parametr | pomocná | Katalogový parametr `snake_case`, nebo herní parametr PascalCase, na který úprava míří. Úprava nesmí mířit na parametr, který nositel nemá, ledaže ho výslovně zakládá [N]. | povinný u úpravy; neznámý cíl je chyba validace |
| Operace | katalogová | `nasobeni`, `pricteni`, nebo `prepsani`. Násobení a přičtení se skládají, přepsání nahrazuje hodnotu po nižších prioritách. | povinná u úpravy |
| Hodnota a jednotka | katalogová | Číslo v jednotce cílového parametru, u násobení bezrozměrný násobič. | povinná u úpravy |
| Podmínky | katalogová | Prostředí, světlo, věk, stav, aktivace a cena schopnosti, například mana nebo únava [N]. | volitelná; chybí = úprava platí vždy, když je schopnost aktivní |
| Priorita a konflikty | pomocná | Vyšší priorita se uplatní později. Dvě přepsání téhož parametru na stejné prioritě jsou konflikt a validace je hlásí, nerozhoduje pořadí v souboru. Násobení a přičtení na stejné prioritě se skládají v pořadí operací [N]. | povinná; chybí = výchozí priorita presetu |
| Popis a provenience | popisná a pomocná | Textový popis účinku a zdroj hodnoty schopnosti. | popisná; chybí = neznámé, simulaci neřídí |

Příklady:

- Noční vidění `nocni_videni` upravuje nebo přepisuje
  `eye_light_coefficients` pro `sero` a `tma`, případně herní
  `NightVisionFactor`. Nemění dosah za dne, zorný úhel ani sluch.
- Nesmrtelnost `nesmrtelnost` přepisuje stárnutí, například
  rychlost stárnutí na 0, a nemění zranění, zdraví ani smrt
  násilím. Nesmrtelný tvor pořád může zemřít zraněním podle M12,
  jen nestárne. Délka života `lifespan_days` jako katalogový údaj
  druhu se tím nepřepisuje, přepisuje se herní parametr stárnutí
  jedince [N název].
- Regenerace, odolnost na jed, echolokace a let bez křídel jsou
  další schopnosti téhož tvaru; každá míří jen na své parametry
  a podmínky. Anomální pásmo skóre 801 až 999 je prostor takových
  schopností, ne jejich mechanika.

#### Úroveň, životy a životaschopnost

Jan 2026-12-16: každý organismus má svou úroveň, minimum je 1.
S každou úrovní roste vitalita a životy a zlepšují se dovednosti.
Životy jsou body zdraví, ne počet návratů po smrti. Úroveň není
skóre ECSS ani stupeň Inteligence a má ji i zvěř.

| Hodnota | Skupina dat | Obsah a odvození | Povinnost; když chybí |
| --- | --- | --- | --- |
| Typická úroveň dospělého jedince | katalogová, druh | Stanovená hodnota druhu, u zvěře zhruba úroveň dospělého jedince. Převodník ji může navrhnout ze skóre a hmotnosti, stanovená hodnota je pak evidovaná odchylka od návrhu. Návrh názvu [N]: `typical_adult_level`. | povinná katalogová; chybí = neznámé, typická úroveň se neodvozuje z nuly |
| Úroveň jedince | herní, jedinec | Vlastní úroveň organismu, minimum 1. Mládě je pod typickou úrovní druhu, výjimečný jedinec nad ní, obojí jako odchylka od typické úrovně. S úrovní roste vitalita a životy a zlepšují se dovednosti podle druhu a zaměření, ne všechny stejně, lovec roste v lovu a humanoid v řemesle podle učení. Návrh názvu [N]: `Level`. | povinná herní; chybí = úroveň 1 |
| Životy | herní, M12 | Body zdraví. Základ životů se určuje hodem 1k6 za každou úroveň zvlášť, deterministicky ze seedu jedince a čísla úrovně, stejně jako generování individuality ze seedu v ECSS. Příspěvek úrovně i je `max(1, hod_i + bonus za odolnost)`, kde hod_i je 1 až 6 a bonus za odolnost může být záporný, proto je podlaha nejméně 1 život za každou úroveň. Maximální životy jsou součet příspěvků za všechny úrovně jedince. Dospělý jedinec vzniklý rovnou na typické úrovni druhu dostane hody za všechny své úrovně najednou a výsledek je opakovatelný bez ukládání každého hodu zvlášť. Katalog kvůli základu nedostane nový parametr, druh se liší typickou úrovní dospělého jedince a bonusem za odolnost, ne základem. Aktuální životy jsou runtime stav. Návrh názvů [N]: `HitPointsMax` a `HitPointsCurrent`. | povinná herní dopočítaná; chybí seed jedince nebo bonus = neznámé, životy se neodvozují z nuly |
| Životaschopnost a vitalita | dopočítaná | Souhrn z úrovně, životů, odolnosti a stavu těla pro srovnání a zobrazení, ne samostatně zadávaný parametr. Vitalita roste s úrovní přes životy výše. Návrh názvu [N]: `Viability`. | povinná dopočítaná; chybí vstup = neznámé |

Speciální schopnosti tyto hodnoty upravují nebo přepisují jen
v určeném rozsahu, stejně jako ostatní parametry: nesmrtelnost
přepisuje stárnutí, ne zranění ani životy; regenerace upravuje
zotavení, ne úroveň. Smrt násilím, stářím a ztrátou vitálního
objektu řeší M12. Základ 1 až 6 je rozhodnutý Janem 2026-12-16:
hod 1k6 za každou úroveň deterministicky ze seedu jedince a čísla
úrovně.
Otevřené zůstává, zda se bonus za odolnost počítá aktuální pro
všechny úrovně, nebo se příspěvek uzamkne při dosažení úrovně
s tehdejším bonusem [N].

#### Oblast fyzické metriky

Oblast řeší měřitelné fyzické výkony a poměry těla, ze kterých se
odvozují hodnoty pro pohyb, únavu, boj a potřeby. Obsahuje rozměry
a hmotnost (sekce 3), vlastnosti a metriky ECSS (sekce 4) a poměry
mezi nimi. Varianta oblasti je prostředí a režim výkonu: země, let
a plavání jsou samostatné vlastnosti a neaplikovatelné prostředí je
prázdné, ne nulová rychlost.

| Obsah oblasti | Varianty | Vlastnosti a metriky (katalogové) | Odvozené herní hodnoty | Povinnost; když chybí |
| --- | --- | --- | --- | --- |
| Rozměry a hmotnost | podle stavby těla | `mass_kg`, `height_m`, `length_m` a jejich min a max | `MassKg`, `HeightM`, `LengthM`, velikostní třída, nosnost | povinná s anatomií; chybí = neznámé, dopočty z rozměrů se nepočítají |
| Síla a výkon | horní a dolní část těla, tah, tlak | `upper_body_strength_n`, `lower_body_strength_n`, `pulling_force_n`, `pushing_force_n`, `carrying_capacity_kg` | nosnost, použitelnost nástrojů, útok a obrana přes modul zbraně | volitelná; chybějící metrika = neznámé a nižší pokrytí, ne nula |
| Rychlosti podle prostředí | země, let, plavání; režimy chůze, poklus, běh, sprint | `walk_speed_ms`, `trot_speed_ms`, `run_speed_ms`, `sprint_speed_ms`; rychlosti letu a plavání v modelu zatím chybí [N] | rychlosti režimů M05, cena pohybu, dosažitelnost cíle v M06 | volitelná po prostředích; chybí prostředí = neaplikovatelné, chybí režim = režim se nenabízí |
| Zrychlení a obratnost | start, změna směru, odraz | `acceleration_ms2`, `direction_change_s` | výpad, útěk, manévrování, iniciativa | volitelná; chybí = neznámé |
| Vytrvalost a zotavení | udržení zátěže, opakování výkonu, zotavení | `sustained_load_hours`, `repeat_performance_ratio`, `recovery_rate_per_hour`, `fatigue_resistance_index` | sazby únavy, sprintový zásobník, zotavení a léčení | volitelná; chybějící metrika = neznámé a nižší pokrytí |
| Smyslové výkony | zrak, sluch, čich a další orgány anatomie | `vision_range_m`, `visual_field_deg`, `hearing_range_m`, `smell_range_m` a parametry orgánů sekce 2.9 | vstupy smyslů M04 a efektivní hodnoty podle podmínek | volitelná po smyslech; chybí orgán = smysl neaplikovatelný |
| Poměry a kontrolní hodnoty | sprint v délkách těla, plocha křídel proti hmotnosti, kapacita žaludku proti denní energii | dopočítané poměry z metrik výše, pomocná skupina dat | validace lapsů, ne přímý herní bonus | popisná kontrolní; chybí vstup = neznámé a laps se nehlásí |

Fyzická metrika se neukládá dvakrát jako skóre i jako herní bonus.
Katalog drží surovou hodnotu, indexaci a rozsah individuality,
převodník z nich odvodí herní parametr a evidovanou odchylku.
Skóre vlastnosti slouží ke srovnání a kategorii, ne jako runtime
bonus.

#### Oblast intelekt a inteligence

Oblast řeší kognitivní kapacity, ne znalosti. Obsahuje deset
dílčích parametrů Inteligence, souhrn, režim souhrnu podle entity
a autonomii. Varianty jsou humanoid, zvíře, tvor bez mozku
a manuální výjimka. Podrobná definice je v sekci 4.2 a v osnově
duševní části, tady je místo oblasti v celku a její vazby.

| Obsah oblasti | Varianty | Vlastnosti a metriky (katalogové) | Odvozené herní hodnoty | Povinnost; když chybí |
| --- | --- | --- | --- | --- |
| Dílčí kapacity | deset parametrů | `perception_attention_index`, `memory_index`, `learning_index`, `problem_solving_index`, `social_communication_index`, `relationships_bonds_index`, `abstract_reasoning_index`, `spatial_reasoning_index`, `planning_index`, `tool_use_index` | kapacita paměti, rychlost učení, délka plánů, použitelnost nástrojů, vyjednávání | volitelná; chybějící parametr = neznámé a nižší pokrytí |
| Souhrn Inteligence | humanoid, zvíře, bez mozku, výjimka | vážený průměr dílčích parametrů, průměrný člověk 430 jako celkový průměr | náhled stupně, zvíře výchoze stupeň 1, bez mozku 0, výjimka s důvodem například delfín 8 | volitelná; bez výjimky se souhrn zvířete neškáluje |
| Autonomie | sedm úrovní od reaktivní po reflexivní | úroveň autonomie a její odvození nebo validace proti kapacitám [N] | složitost rozhodování a plánování v M06 | volitelná; chybí = neznámé a rozhodování jede základním modelem |
| Instinkty | vrozené vzorce druhu | spouštěče a váha instinktu [N] | kandidáti bez potřeby, například lov ze zábavy a nácvik | volitelná; chybí = žádný instinktivní spouštěč |

Inteligence automaticky nepřiděluje znalosti, dovednosti ani
zkušenosti. Kapacitu nese katalog druhu, znalosti jedinec, skupina
a artefakty, dovednosti vznikají praxí a zkušenosti historií.
Odděleně se drží instinkty, kognitivní kapacita, autonomie
a chování jako realizace v M06.

#### Oblast sociální chování

Oblast řeší vztahy, skupinu a komunikaci. Obsahuje sociálnost
druhu, vazby mezi jedinci, členství a roli ve skupině a sociální
parametry ECSS. Varianty jsou samotář, stádní a smečkový tvor
a typy vazeb. Podrobná osnova je v duševní části, modul M09.

| Obsah oblasti | Varianty | Vlastnosti a parametry | Odvozené herní hodnoty | Povinnost; když chybí |
| --- | --- | --- | --- | --- |
| Sociálnost druhu | `samotar`, `stadni`, `smeckovy` [N slovník] | typ a velikost skupiny, potřeba sociálního kontaktu | kandidáti sociálních činností, skupinový kontext M06 | volitelná; chybí = tvor se chová jako samotář bez sociálních kandidátů [N potvrdit] |
| Vazby jedinců | rodič, potomek, sourozenec, partner, člen skupiny, známý, pán, učednická vazba | náklonnost, důvěra a strach jako tři skóre orientované hrany | sympatie do skóre záměrů, učení a ochočení přes vazbu | volitelná; chybí vazba = nezařazený vztah |
| Skupina a role | role ve skupině, hierarchie na jednu osu | členství, postavení, soudržnost a nebezpečnost skupiny jako dopočty | skupinový kontext, sdílený poplach, obrana skupiny | volitelná; chybí = jedinec bez skupiny |
| Komunikace | signály, řeč, písmo [N] | `social_communication_index`, `charisma_index` u humanoidů | dialog, vyjednávání, předávání znalostí | volitelná; chybí = komunikace jen signály druhu [N] |

Skupina je kontext, ne činnost ani stav činnosti. Strach vůči
jedinci v sociální oblasti se odděluje od emoce strachu
v osobnosti a od potřeby Bezpečí v potřebách.

#### Oblast osobnost

Oblast řeší rysy, emoce, náladu, preference a temperament, tedy jak
jedinec vyhodnocuje možnosti. Obsahuje vrozenou část druhu,
genetickou korekci a získanou část ze zkušenosti. Varianty jsou
temperamenty a katalog rysů. Podrobná osnova je v duševní části,
moduly M07 a M10.

| Obsah oblasti | Varianty | Vlastnosti a parametry | Odvozené herní hodnoty | Povinnost; když chybí |
| --- | --- | --- | --- | --- |
| Rysy | katalog rysů a temperamentů [N] | vrozená hodnota, genetická korekce, získaná část, výsledný rys | násobiče kandidátů M06 a profil reakcí na události | volitelná; chybí = neutrální rys a násobič 1 |
| Emoce | kategorie emocí [N] | intenzita, trvání, původce, úbytek v čase | síla reakce, strach událostí do potřeby Bezpečí | volitelná; chybí emoce = klidový stav |
| Nálada a stres | faktory nálady [N] | cílová nálada, rychlost přibližování, stres | ochota riskovat a komunikovat, ne příkaz k útěku | volitelná; chybí = neutrální nálada |
| Preference a návyky | domény preferencí, návyky, domovské místo | hodnota preference, zdroj, jistota, síla návyku | váha kandidáta M06, nikdy neobejde tvrdou přípustnost | volitelná; chybí = žádná preference a váha 1 |
| Vzhled a působení | jen humanoidní sada | `appearance_index`, `charisma_index` | sociální působení a prezentace | volitelná, jen humanoidi; u zvířat neaplikovatelné |

Rys ani preference samy nevyvolají činnost a netvoří pevné
archetypy. Jen modifikují vyhodnocení kandidátů, které vznikají
z potřeb, spouštěčů a vnímání.

#### Oblast potřeby, převzatá z existujícího zpracování

Potřeby se tady znovu neopisují. Zpracované jsou v konceptu
organismu a v modulech M03 a M06 a tato oblast na ně odkazuje
a napojuje je na anatomii, fyzické metriky a inteligenci:

- `organismus/KONCEPT_ORGANISMU.md` sekce X1 a X5: slovník
  potřeby, prostředku, činnosti, ceny a spouštěče, katalog potřeb
  a činností, důsledky a kontrola katalogu. Potřeba je uložená
  hodnota v M03, která roste a sytí se činností; činnost má čtyři
  úrovně potřeba, činnost, obecné podčinnosti a druhové provedení.
- `organismus/M03_potreby_vyziva/M03_potreby_vyziva.md`:
  potřeby, výživa, únava a sazby. V kódu a v sekci 5.1 tohoto
  dokumentu: hlad, žízeň, únava, Bezpečí a sociální kontakt,
  žaludek a energetická rezerva, sprintový zásobník.
- `organismus/M06_rozhodovani_cinnosti/M06_rozhodovani_cinnosti.md`:
  rozhodování a činnosti, kandidáti, utilita, cena a workflow.
  V kódu a v sekci 5.4: vrstvy L1 až L3, závazek, lov a krmení.

Prostředky činností jsou čtyři typy: znalost, předmět s rolí,
materiál a práce. Každý typ má svého vlastníka a dostupnost je
dotaz, ne univerzální správce zdrojů. Cena činnosti je čas plus
únava plus spotřebovaný materiál a vstupuje do skóre kandidáta.
Měkká brána k vyšším potřebám jde jen přes utilitu, utilita nikdy
neobejde tvrdou přípustnost.

Napojení oblasti potřeb na ostatní oblasti:

| Vazba | Odkud | Kam | Logika |
| --- | --- | --- | --- |
| Příjem a kapacita | anatomie, ústa, zobák, chobot a žaludek | potřeby M03 | rychlost příjmu a kapacita žaludku omezují sycení hladu a žízně |
| Výdej a únava | fyzické metriky a pohybové efektory | potřeby M03 a činnosti M06 | rychlost, výkon a vytrvalost určují cenu činnosti v únavě a čase |
| Vnímání cíle | anatomie orgánů a efektivní hodnoty smyslů | činnosti M06 | kandidát vzniká jen z vnímaného nebo známého cíle |
| Prostředek znalost | intelekt, paměť a učení | činnosti M06 | znalost je prostředek činnosti, kapacita drží učení a specializaci |
| Prostředek předmět | anatomie úchopu a fyzické metriky síly | činnosti M06 | použitelnost nástroje se porovnává s úchopem, silou a velikostí |
| Sociální kontakt | sociální chování a vazby | potřeby M03 a činnosti M06 | potřeba sociálního kontaktu se sytí kontaktem se členem skupiny |
| Bezpečí a strach | osobnost, emoce a vnímání hrozby | potřeby M03 | strach zvedá potřebu Bezpečí událostí, útěk spouští až fáze Detected |
| Péče o tělo | anatomie a zdraví | potřeby M03 | zranění zvedá potřebu Péče o tělo, hygiena je její podpotřeba |

#### K rozhodnutí z oblastí a refaktoru názvů

- N1: migrace slovníku anatomie podle mapovací tabulky jako
  samostatný krok s novou verzí modelu, validátorem a regenerací
  otisků a presetů; do té doby kód a katalog drží starý slovník.
- N2: referenční podmínka dosahu oka a hodnoty koeficientů světla
  pro den, šero, tmu a oslnění podle variant oka.
- N3: pořadí skládání základu, odchylek, speciálních schopností,
  stavu a podmínek a pravidlo konfliktu dvou přepsání.
- N4: rychlosti a metriky letu a plavání ve fyzických metrikách
  a jejich top zástupci pro kalibraci.
- N5: autonomie jako odvozená hodnota, nebo parametr validovaný
  proti kapacitám Inteligence.
- N6: katalog rysů, temperamentů, emocí a preferencí osobnosti
  a strop jejich násobičů do M06.
- N7: sociálnost druhu jako slovník a výchozí chování při chybění.

H1 a H5 z cvičení hlavy a A1 z rozpracované anatomie jsou touto
sekcí zpracované do dokumentu: sektory drží katalog a hra si vezme
fixní nebo dílčí hodnoty podle potřeby a názvy parametrů jsou
refaktorované podle konvence výše. Migrace kódu a dat podle N1
zůstává samostatným krokem se souhlasem Jana.

Stav migrace N1 (2026-12-16, větev `ecss-n1-anatomie`): celá
migrace N1.0 až N1.8 je implementovaná podle
[PLAN_MIGRACE_N1_ANATOMIE.md](PLAN_MIGRACE_N1_ANATOMIE.md), model
`ecss-model-2b-1` a katalog `ecss-katalog-2b-1` drží vnořené
objekty s entitami, trup ve všech profilech a jelení parohy.
Herní export podle D1, kanonický otisk vnořeného tvaru a regenerace
presetů jsou hotové v herní fázi N1.5 a N1.6, závěr N1.8 je celek
a audit. Merge zpět i na main jen na Janovo slovo.

---

## 3. Rozměry (M02)

Rozměry jsou surové fyzikální hodnoty, ne schopnosti se skóre [R].
Adaptér je přebírá v přirozených jednotkách a ECSS u nich hlídá
rozsahy, poměry a pořadí. Herní rozměry (výška a délka) se vědomě liší
od reálné hmotnosti: výška a délka jsou herní míry pro prostor
a viditelnost, hmotnost je reálná pro výživu, nosnost a kořist.

| Hodnota | Skupina dat | Druh | Zdroj | Jednotka / typ | Úroveň | Vzorec / logika | Provázání / moduly | Použití v herní logice | Povinnost; když chybí |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Typická výška druhu `HeightM` [R tvar, P hodnoty] | herní | základní | katalog ECSS (`height_m`) / konfigurace | m, herní výška | druh | Typická hodnota dospělého jedince; index pro generování jedince. | M02; čte M04, M05, M11 | Velikostní třída, viditelnost, dosah a cílení. | povinná, má-li druh modul `anatomie`; bez anatomie neaplikovatelné |
| Typická délka druhu `LengthM` [R tvar, P hodnoty] | herní | základní | katalog ECSS (`length_m`) | m, herní délka; u humanoidů hloubka těla | druh | Jako výška. Význam délky se liší podle stavby těla, proto ji doplňuje anatomie objektů. | M02, M04, M05 | Velikostní třída, prostor, sprint v délkách těla. | povinná, má-li druh modul `anatomie`; bez anatomie neaplikovatelné |
| Šířka těla [N] | popisná | základní | katalog ECSS | m | druh | V modelu zatím chybí; M02 ji vědomě nechává jen grafice. Bez ní nejde určit průchodnost úzkých míst ani plochu cíle. K rozhodnutí D7. | M02, M05, M11 | Průchodnost, kolize, plocha zásahu. | popisná; chybí = neznámé, průchodnost a plocha cíle se z ní nepočítají |
| Rozsahy výšky a délky `HeightMMin/Max`, `LengthMMin/Max` [R částečně] | katalogová | základní | katalog ECSS | m | druh | Rozsah individuality kolem typické hodnoty. V Organismu existují jen rozsahy výšky jako volitelné; rozsah délky chybí, v ECSS katalogu jsou min/max pro výšku, délku i hmotnost. Typická hodnota mimo rozsah je laps-varování [P]. | ECSS, M02 | Generování jedince, validace rozměrů jedince proti druhu. | volitelná; chybí = jedinec má typickou hodnotu bez individuality rozměrů |
| Typická hmotnost druhu [N v Organismu] | katalogová | základní | katalog ECSS (`mass_kg`) | kg, reálná | druh | V ECSS katalogu existuje; v `SpeciesAnatomy` Organismu typická hmotnost chybí, jsou jen meze. Bez ní nemá generování jedince střed rozsahu. | ECSS, M02, M03, M14 | Index hmotnosti, výživa, kořist, životy zvířat podle hmotnosti [N]. | volitelná; chybí = neznámé, generování hmotnosti jedince nemá střed rozsahu |
| Meze hmotnosti `MassKgMin/Max` [R tvar, P hodnoty] | katalogová | základní | katalog ECSS | kg | druh | Rozsah hmotnosti dospělého jedince druhu. | M02 | Validace jedince, generování. | povinná, má-li druh modul `anatomie`; bez anatomie neaplikovatelné |
| Výška, délka a hmotnost jedince `height_m`, `length_m`, `mass_kg` [R] | herní | základní jedince | generování z rozsahů / vytvoření jedince | m, m, kg | jedinec | Dnes hodnoty jedince proti rozsahu druhu validuje `AnatomyModule`. Generování ze semene a rozsahů je návrh cesty ECSS → instance [N]. Po vytvoření jsou v první verzi neměnné; růst chybí. | M02; čte M03, M04, M05, M11, M14, M17 | Konkrétní tělo jedince pro všechny fyzické dopočty. | povinná, má-li jedinec modul `anatomie`; bez anatomie neaplikovatelné |
| Velikostní třída `SizeClass` [R, P meze D/E] | herní | dopočítaná | výpočet z rozměrů jedince | enum A0-E | instance | Podle maxima z herní výšky a délky vůči horní mezi třídy; hodnota přesně na mezi patří do nižší třídy. Meze: A0 0,25 m, A 1,5 m, B 2 m, C 3 m, D 20 m (provizorium), nad 20 m je E. Neukládá se. | M02; čte M04 (viditelnost), M05, M11, M17 (minimální velikost pro nástroj) | Hrubé porovnání velikostí, použitelnost nástrojů, viditelnost. | povinná dopočítaná z rozměrů; bez anatomie neaplikovatelné |
| Sprint v délkách těla [P] | pomocná | dopočítaná | sprintová rychlost / délka těla | délky těla za sekundu | druh / instance | Kontrolní poměr anatomie vůči rozměrům; nad 30 délek těla za sekundu je laps-varování. Zajíc 24, vlk 9,5, jelen 6,6, člověk 2,6 [P]. | ECSS validace, M02, M05 | Odhalí nesoulad rychlosti a velikosti těla při tvorbě druhu. | popisná kontrolní; chybí rychlost nebo délka = neznámé, laps se nehlásí |
| Růst a pohlavní dimorfismus [N] | herní | odvozená / runtime | věk, pohlaví, křivky druhu | m, kg podle věku | jedinec / instance | Zatím chybí. M02 čte věk a pohlaví z M01 právě pro pozdější růst a dimorfismus. Křivky patří druhu, aktuální rozměry instanci. | M01, M02, M12, M13, M20 | Mláďata, dospívání, chov, rozdíly samce a samice. | volitelná; chybí = rozměry jedince se věkem ani pohlavím nemění |
| Rozměry objektů těla [N] | popisná | základní | katalog ECSS | m / podíl těla | druh | Velikost hlavy, trupu, končetiny vůči tělu; souvisí s podílem hmotnosti objektu v sekci 2.3. Zatím v modelu není. | M02, M11, M12, M14 | Cílení zranění, kořist po objektech, grafika. | popisná; chybí = neznámé, cílení a kořist po objektech se nepočítají |

Pracovní rozměry referenčních tvorů [P, testovací hodnoty]: laň výška
1,1 m, délka 1,4 m, hmotnost 120 kg; zajíc 0,35 m, 0,5 m, 4,0 kg;
vlk 0,8 m, 1,1 m, 30 kg; člověk 1,75 m, 0,5 m, 81 kg; skřet 1,25 m,
0,4 m, 70 kg. Nejsou to doladěné katalogové hodnoty.

Chybí v rozměrech: typická hmotnost a rozsah délky v Organismu, šířka
těla, růst a dimorfismus, rozměry a podíly hmotnosti objektů těla,
generování rozměrů jedince ze semene do instance.

---

## 4. Základní vlastnosti a dílčí parametry ECSS, atributy (ECSS, M02)

### 4.1 Pravidla škál [R mechanismus, P kalibrace]

- Vlastnost je skupina dílčích parametrů v přirozených jednotkách.
  Každý dílčí parametr se normalizuje vlastními kotvami na skóre
  0-1000; jeden univerzální vzorec pro různé veličiny neexistuje.
- Normalizace je kusově lineární interpolace mezi sousedními kotvami
  (dvojice surová hodnota → skóre); mimo krajní kotvy se výsledek
  omezí na skóre krajní kotvy. Směr metriky říká, zda je vyšší hodnota
  lepší, nebo nižší hodnota lepší (např. práh čichu, čas změny směru).
- Souhrnné skóre vlastnosti je vážený aritmetický průměr dílčích skóre.
  Geometrický průměr a minimum jen výslovnou volbou definice vlastnosti.
  Provizorní skóre z neúplného profilu se počítá jen ze známých složek
  a vždy nese pokrytí; minimální pokrytí plnohodnotného skóre je 0,6.
- Pracovní kalibrační konvence: 0 zanedbatelná schopnost, 400 úroveň
  průměrného člověka u lidské kalibrace, 430 souhrnná Inteligence
  průměrného člověka jako celkový průměr, 700 extrémní strop humanoidní
  bytosti, 800 horní hranice běžné biologické výkonnosti, 801-999
  anomální či fantastické, 1000 absolutní teoretická hranice.
- Stropy 700 a 800 platí pro skóre vlastnosti. Dílčí metrika nad kotvou
  je u biologického profilu povolená a normalizace ji ořízne; surová
  hodnota top zástupce může ležet nad kotvou 800, kotva je data modelu
  s vlastní proveniencí, ne odhad převzatý z entity.
- Skóre různých vlastností nejsou vzájemně srovnatelná: Síla 500
  a Inteligence 500 jsou polohy na různých škálách.
- Kategorie vlastnosti je pásmo skóre definované v modelu, ne pořadí
  v katalogu; přidání druhu nesmí měnit kategorie ostatních. Dnešní
  pásma modelu: 0-100 zanedbatelná, 100-250 nízká, 250-400 podlidská,
  400-500 lidská úroveň, 500-600 nadlidská, 600-700 výjimečná,
  700-800 biologický specialista, nad 800 anomální [P].
- Index vlastnosti i parametru je průměrná hodnota druhu. Kolem indexu
  je rozsah individuality: rozptyl v bodech skóre, dolní a horní mez
  omezená škálou a stropem 700/800. Překryv rozsahů dvou druhů není
  laps; pořadí druhů určuje index.
- Jedinec se z rozsahu generuje deterministicky podle semene, se
  společným faktorem jedince (pracovně 0,6) a menšími dílčími
  odchylkami (0,4) [P], aby nevznikali tvorové extrémní ve všem
  najednou a průměr populace seděl na index.

### 4.2 Vlastnosti v dnešním modelu ECSS

Model `ecss-model-2a-2` má 11 vlastností a 35 metrik. Fyzické
vlastnosti jsou rozepsané plně; Inteligence, Charisma a Vzhled jsou tu
jen jako hranice k duševní části, jejich vnitřní definice patří do
pozdějšího kroku.

| Vlastnost | Skupina dat | Dílčí parametry (jednotka, váha) | Druh / úroveň | Vzorec / logika | Provázání | Použití v herní logice | Povinnost; když chybí |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Síla `strength` [R/P] | katalogová | síla horní části těla (N, 0,2), síla dolní části těla (N, 0,2), tah (N, 0,2), tlak (N, 0,2), nosnost (kg, 0,2) | základní metriky druhu; skóre odvozené | Normalizace po metrikách, vážený průměr; lidská kalibrace, člověk kolem 400. Síla skusu sem nepatří, je parametrem vrozené zbraně. Rozptyl individuality 45 bodů [P]. | ECSS; adaptér → M02 atribut Síla (náhled), M17 nosnost, M11 | Nosnost, použitelnost nástrojů, boj; surové síly v N zůstávají pro fyziku. | volitelná jako celek; chybějící dílčí metrika = neznámé a nižší pokrytí, ne nula; bez nosnosti a sil nejde odvodit atribut ani nosnost |
| Pohyb po zemi `ground_movement` [R/P] | katalogová | rychlost chůze (m/s, 0,2), poklusu (m/s, 0,2), běhu (m/s, 0,3), sprintu (m/s, 0,3) | základní metriky druhu; skóre odvozené | Samostatná vlastnost prostředí země. Adaptér bere rychlosti ze surových hodnot, skóre slouží ke kategorii a srovnání. Rozptyl 40 bodů [P]. | ECSS; adaptér → M05 rychlosti | Pozemní rychlosti režimů pohybu; pořadí rychlostí validuje lapsy. | volitelná; chybí = tvor se po zemi nepohybuje (neaplikovatelné), chybějící jednotlivá rychlost = neznámé a režim se nenabízí |
| Let a plavání [R princip, N v modelu] | katalogová | cestovní a maximální rychlost letu, resp. plavání (m/s) a další dílčí parametry [N] | základní metriky druhu; skóre odvozené | Rozhodnuto: tři samostatné vlastnosti podle prostředí, každá s vlastními parametry, kotvami, kategorií a pořadím. Neaplikovatelné prostředí = vlastnost neexistuje, ne nula. V dnešním modelu ECSS ale let a plavání jako vlastnosti zatím nejsou, je jen pozemní pohyb. | ECSS; adaptér → M05, M06 | Sova, netopýr, vydra a delfín se pohybují svým prostředím; jelen bez letu není pomalý letec. | volitelná; chybí = prostředí je pro tvora neaplikovatelné, ne nulová rychlost |
| Odolnost `endurance` [R/P] | katalogová | doba udržení zátěže (h, 0,25), rychlost zotavení (1/h, 0,25), opakovatelnost výkonu (poměr, 0,25), odolnost proti únavě (index, 0,25) | základní metriky druhu; skóre odvozené | Vážený průměr; rozptyl 40 bodů [P]. Nesmí se plést s atributem Odolnost ani s vytrvalostí `Endurance` v M02, viz sekce 4.3. | ECSS; adaptér → M03 sazby únavy a spánku [N mapování], M12 | Únava, zotavení, sprintový zásobník, léčení. | volitelná; chybějící metrika = neznámé a nižší pokrytí |
| Obratnost `agility` [P neúplná] | katalogová | dnes jen čas změny směru (s, váha 1, nižší je lepší) | základní metrika druhu; skóre odvozené | Koncept počítá s dílčími parametry změna směru, stabilita, koordinace, přesnost a reakce; v modelu je zatím jediná metrika. Top zástupce pozemní kalibrace chybí. Rozptyl 45 bodů [P]. | ECSS; adaptér → M02 Obratnost (náhled), M05 násobič k, M11 iniciativa | Manévrování, iniciativa, přesnost. | volitelná; chybí = neznámé, atribut Obratnosti se z ECSS neodvodí |
| Výbušnost `explosiveness` [P neúplná] | katalogová | dnes jen akcelerace (m/s², váha 1) | základní metrika druhu; skóre odvozené | Koncept počítá s akcelerací z klidu, nástupem výkonu, relativním výkonem a odrazem; v modelu je zatím jediná metrika. Přírodní kalibrace, specialista gepard [P]. Rozptyl 45 bodů [P]. | ECSS; adaptér → M05, M11 výpad | Výpad lovce, skoky, start útěku. | volitelná; chybí = neznámé |
| Zrak `vision` [P neúplná] | katalogová | dosah zraku (m, 0,7), zorné pole (stupně, 0,3) | základní metriky druhu; skóre odvozené | Koncept počítá i s ostrostí, citlivostí za šera a detekcí pohybu; v modelu jsou dvě metriky. Přírodní kalibrace, specialista sova/orel [P]. Rozptyl 35 bodů [P]. | ECSS; adaptér → M04 `VisionRangeM`, `VisionAngleDeg` | Vstup zraku; surový dosah a úhel jdou do M04, skóre ke srovnání. | volitelná; chybí dosah nebo úhel = neznámé, vstup zraku v M04 se z ECSS neodvodí |
| Sluch `hearing` [P neúplná] | katalogová | dnes jen dosah sluchu (m, váha 1) | základní metrika druhu; skóre odvozené | Koncept počítá s citlivostí, frekvenčním rozsahem, lokalizací a rozlišováním; v modelu je jediná metrika. Specialista netopýr [P]. Rozptyl 35 bodů [P]. | ECSS; adaptér → M04 `HearingInputRadiusM` | Vstup sluchu. | volitelná; chybí = neznámé, vstup sluchu v M04 se z ECSS neodvodí |
| Čich `smell` [R/P] | katalogová | detekční práh (ppm, 0,25, nižší je lepší), rozlišování (index, 0,2), sledování stopy (index, 0,25), pachová paměť (index, 0,15), dosah čichu (m, 0,15) | základní metriky druhu; skóre odvozené | Přírodní kalibrace, specialista slon [P]. Rozptyl 50 bodů [P]. | ECSS; adaptér → M04 `SmellInputRadiusM` | Vstup čichu; sledování stopy pro lov a hledání. | volitelná; chybějící metrika = neznámé a nižší pokrytí |
| Inteligence `intelligence` [R tvar] | katalogová | 10 dílčích parametrů po váze 0,1: vnímání a pozornost, paměť, učení, řešení problémů, sociální komunikace, vztahy, hloubka uvažování, prostorové uvažování, plánování, používání nástrojů (index) | základní metriky druhu; skóre odvozené | Souhrn člověka 430 je celkový průměr, ne 430 v každém parametru. Zvíře má náhledový stupeň výchoze 1, bez mozku 0, vyšší jen manuální výjimkou (delfín 8); dílčí stupnice zvířat se rozlišují, protože řídí chování. Podrobná definice patří duševní části. | ECSS; adaptér → M02 náhled, vstupy M06-M10, M15, M17 | Kapacity, ne znalosti: paměť, učení, plánování, používání nástrojů jako předpoklad nástrojů. | volitelná; chybějící dílčí parametr = neznámé a nižší pokrytí; souhrn zvířete se bez výjimky neškáluje |
| Charisma a Vzhled `charisma`, `appearance` [P] | katalogová | po jednom indexu s váhou 1, jen humanoidní sada | základní metriky druhu; skóre odvozené | Odhadové metriky; u zvířat se vlastnosti neaplikují a atributy Charisma/Vzhled zvířecí modul nevlastní. | ECSS; adaptér → M02 náhled | Sociální působení humanoidů; duševní část. | volitelná, jen humanoidi; u zvířat neaplikovatelné |

Surové metriky bez skóre v dnešním modelu (18): tělo - hmotnost,
výška, délka a jejich min/max; výživa - denní energie, denní voda,
kapacita žaludku, dny energetické rezervy, hodiny vyprazdňování
žaludku, rychlost příjmu; potřeby - hodiny spánku; identita - délka
života; chování - bezpečná vzdálenost útěku. Tyto hodnoty adaptér
přebírá v přirozených jednotkách a validace u nich hlídá poměry.

### 4.3 Atributy M02 a vztah ke skóre ECSS

| Hodnota | Skupina dat | Druh | Zdroj | Jednotka / typ | Úroveň | Vzorec / logika | Provázání / moduly | Použití v herní logice | Povinnost; když chybí |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Sada atributů `AttributeSet` [R] | herní | základní | definice druhu podle štítků | množina atributů | druh | Šest atributů, zvířata jen čtyři (bez Charisma a Vzhledu). Klíče atributů mimo sadu modul nevlastní a dotaz na ně je chyba. | M01 štítky, M02 | Které atributy tvor vůbec má. | povinná; chybí = definice druhu se nenačte, modul `atributy` je povinný |
| Základní hodnota atributu druhu `AttributeBaseline` [R tvar, P hodnoty] | herní | základní | konfigurace / preset; stupně z ECSS jen náhled | stupeň 1-32, Inteligence 0-32 | druh | Stupně jsou nezávazný náhled pro porovnání s pravidly, ne závazná škála jádra ECSS [R]. Závazné mapování skóre na stupně nebo jinou herní škálu rozhodne až herní systém. Do té doby jsou atributy ruční hodnota nebo evidovaná odchylka, případně náhled schválený pro testy. | ECSS adaptér, M02; čte M03, M05, M11, M12, M17 | Vstup bonusů pro pohyb, boj, únavu, nosnost. | povinná pro každý atribut sady; atribut mimo sadu je neaplikovatelný |
| Hodnota atributu jedince [R] | herní | základní jedince | vytvoření jedince / generování z rozsahu [N] | stupeň | jedinec | Dnes se zadává při vytvoření; genetické odchylky, trénink a růst chybí. Po vytvoření v první verzi neměnná. | M02 | Individualita jedince v atributech. | povinná pro každý atribut sady; chybí = výchozí základní hodnota druhu |
| Bonus atributu [R] | herní | dopočítaná | tabulka stupně | int −10 až +10 | instance | Tabulka: stupeň 0 → −10 (jen Inteligence), 1 → −5, 2-3 → −4, 4-5 → −3, 6-7 → −2, 8-9 → −1, 10-12 → 0, 13-14 → +1, 15-16 → +2, 17-18 → +3, 19-20 → +4, 21-22 → +5, 23-24 → +6, 25-26 → +7, 27-28 → +8, 29-30 → +9, 31-32 → +10. Neukládá se. Stupně 33-40 bonus nemají a dotaz je odmítnut jako provizorium, ačkoli klíče připouštějí rozsah 1-40; sjednocení škály chybí. | M02; čte M03, M05, M11 | Převod stupně na herní bonus. | povinná dopočítaná; atribut mimo sadu neaplikovatelný, stupeň 33-40 chyba |
| Vytrvalost `Endurance` [R pravidlo, P hodnoty] | herní | základní druhu / dopočítaná jedince | definice druhu, jinak Odolnost jedince | stupeň 1-32 | druh / jedinec | Vytrvalost je `Endurance` druhu, je-li zadané, jinak základní Odolnost jedince. Není to atribut, nemá klíč ani položku v sadě. Pracovní hodnoty: laň 13, vlk 18, ostatní nezadáno. | M02; čte M03 | Šířka stupně únavy, naléhavost únavy, velikost sprintového zásobníku. | volitelná; chybí = výchozí základní Odolnost jedince |
| Efektivní bonus po únavě [R] | herní | dopočítaná | bonus − postih z únavy, skládá fasáda | int | instance | Postih se odečítá od bonusu, ne od základu. Inteligence nikdy pod bonus stupně 2 (−4); tvorům s Inteligencí 2 a méně únava Inteligenci nesnižuje vůbec. M02 na potřeby nezávisí, postih dodá fasáda. | M02, M03, fasáda; čte M05, M11 | Aktuální výkon místo základní kapacity. | povinná dopočítaná; bez postihu z únavy rovná se bonusu atributu |
| Index, rozsah a kategorie vlastnosti [R/P] | katalogová | odvozená | převodník ECSS | skóre 0-1000, body rozptylu, pásmo | druh | Viz pravidla 4.1. Rozptyly 35-50 bodů jsou pracovní odhady; tvar rozdělení uvnitř rozsahu a práh příliš širokého rozsahu jsou pracovní. | ECSS, adaptér, přehled škál | Srovnání druhů, generování jedince, validace lapsů. | popisná pro srovnání, povinná pro generování jedince; chybí pokrytí pod 0,6 = skóre je provizorní a značí se tak |
| Skóre jedince a jeho základní hodnoty [N] | pomocná → herní | odvozená | generování ze semene a rozsahů | skóre, surové hodnoty | jedinec | Jedinec dostane vlastní hodnoty do genetiky a instance; katalog dál nese jen průměr a rozsah druhu. Mapování skóre jedince na konkrétní parametry instance a seznam parametrů s individualitou chybí. | ECSS generátor, `OrganismGenetics`, M02 | Populace jedinců téhož druhu nejsou kopie; průměr sedí na index. | volitelná; chybí semeno nebo rozsahy = jedinec má typické hodnoty druhu |

Chybí ve vlastnostech: let a plavání jako vlastnosti modelu ECSS,
plné dílčí parametry Obratnosti, Výbušnosti, Zraku a Sluchu, top
zástupce pozemní Obratnosti, vyjmenování plavců hlavního katalogu,
doladěná kalibrace kotev a rozptylů, závazné mapování na herní škálu,
mapování skóre jedince na parametry instance, genetické odchylky,
trénink a růst atributů, sjednocení škály atributů 1-32 versus 1-40.


---

## 5. Moduly M03-M06 podle kódu a specifikace: co je definované a co chybí

M01 a M02 jsou rozepsané v sekcích 1-4. M03-M06 mají kód
i specifikaci a většina hodnot je definovaná; níže je pro každý modul
shrnutí definovaných hodnot a pojmenované chybějící věci. Nejsou to
plné tabulky všech klíčů - ty drží specifikace modulů a inventář
parametrů. U každé skupiny hodnot je povinnost a chování při chybění.

### 5.1 M03 Potřeby a výživa (`potreby`, `vyziva`) - kód existuje

Definované a v kódu: profil potřeb druhu, sazby hladu a žízně, únava
se sprintovým zásobníkem, pásma a naléhavost, výživa se žaludkem
a energetickou rezervou (řez 5), převod potravy a pití na body potřeb.

| Skupina hodnot | Druh / úroveň | Vzorec / logika | Povinnost; když chybí |
| --- | --- | --- | --- |
| Profil potřeb druhu: aktivace, `Importance`, `Sensitivity` pro Hunger, Thirst, Fatigue, Safety, SocialContact [R] | základní / druh | Určuje, které potřeby druh má a jak silně vstupují do rozhodování. | volitelná po potřebách; neaktivní potřeba je neaplikovatelná a její naléhavost je 0 |
| Sazby hladu a žízně: referenční hodiny člověka 48 h hlad, 24 h žízeň [R], násobky času druhu [R/P], základní sazba `100 / (referenční hodiny × násobek)` bodů za herní hodinu | základní / druh, sazba dopočítaná | Růst potřeby = základní sazba + sazba aktivity × úroveň činnosti A, ořez 0-100. Rozdělení na základ a aktivitu čeká na rozhodnutí, sazby aktivity jsou dnes 0 [N]. | povinná pro aktivní potřebu; chybí násobek = výchozí 1,0 |
| Únava: sazby podle činnosti (Rest 0, Walk 1, HeavyWork 2, Trot 18, Run 30, Sprint 60 bodů za herní hodinu [R], MentalWork 1-3 [N]), noční bdění, plný spánek 8 h [R], faktor odpočinku 0,5 [R] | základní / druh | Body únavy se ukládají, stupeň se dopočítává z poměru k vytrvalosti: do 1× Rested, do 2× Tired, do 3× Exhausted, do 4× FullyExhausted, nad 4× Collapsed [R]. Stínová únava z rychlých činností po 10 herních minutách klidu klesne na čtvrtinu [R]. | povinná pro modul `potreby`; chybí sazba činnosti = neznámé, činnost únavu nepřidává, dokud se sazba nedoplní [N] |
| Sprintový zásobník [R] | runtime / instance, maximum dopočítané | `SprintStaminaMax = SprintSecondsPerPoint (2 s) × (vytrvalost + bonus Obratnosti)`; obnova plná po 120 s klidu; vyčerpání přidá 1 bod stínové únavy a sprint ukončí. | povinná runtime; bez modulu `potreby` neaplikovatelné, sprint se neomezuje zásobníkem |
| Stav potřeb: `hunger`, `thirst`, `safety`, `social_contact` 0-100, `fatigue_points`, kritické hodiny hladu a žízně [R] | runtime / instance | Naléhavost = hodnota / 100, u únavy `min(1, body / (4 × vytrvalost))` [R]. Pásma hladu a žízně podle prahů 10/30/50/70/90/100 [R]. Kritické pásmo má důsledky na únavu a spánek [R]. | povinná runtime pro aktivní potřeby; `social_contact` jen u druhů se slotem, jinak neaplikovatelné |
| Výživa druhu: `DietType`, denní energie kJ, denní voda ml, kapacita žaludku kJ, dny rezervy, hodiny vyprazdňování žaludku, rychlost příjmu kJ/h [R tvar, P hodnoty] | základní / druh | Surové hodnoty z katalogu ECSS přes adaptér; poměry hlídá validace lapsů jako varování [R]. | volitelná jako modul; bez `vyziva` platí jednodušší převod potravy přímo na body hladu, s `vyziva` model žaludku a rezervy |
| Žaludek a rezerva jedince: `stomach_kj`, `energy_store_kj` [R] | runtime / instance | Jídlo plní jen žaludek do kapacity, příjem rychlostí `IntakeRateKJPerHour`; žaludek se vyprazdňuje rychlostí kapacita / hodiny vyprazdňování do rezervy; rezerva ubývá denní energií za den, nemá strop, ořezává se na 0. Signál hladu = `(1 − S/C) × (50 + 50 × max(0, 1 − B/Bref))`, kde `Bref` je denní energie × minimální dny rezervy [R]. Hlad klesá krmením, ne ulovením [R]. | povinná runtime s modulem `vyziva`; bez něj neaplikovatelné |
| Potrava a pití z prostředí: energie kJ/100 g, hmotnost kg, podíl vody, objem ml [R] | základní / prostředí | Bez `vyziva`: body hladu = energie sousta / denní energie × denní přírůstek hladu, obdobně žízeň z vody. S `vyziva` plní žaludek a žízeň podle vody. | povinná u zdroje potravy; chybí energie = neznámé, sousto hlad nesytí, dokud se nedoplní |

Chybí v M03:

- Potřeba **Péče o tělo** včetně hygieny jako podpotřeby - rozhodnutá
  po v1, v kódu není. Zvedá ji zranění přes M12, sytí ji Groom/Treat.
  Povinnost [N]: volitelná potřeba; bez ní zranění potřebu nevyvolá.
- Potřeba **Teplo/chlad** - rezervovaná, nedefinovaná.
- Čísla růstu a úbytku **Safety** a **SocialContact** - sazby existují
  jako pole, hodnoty chybí.
- Rozdělení sazby hladu a žízně na základní a aktivitní část.
- Přesné číslo sazby **MentalWork** a hodiny spánku jednotlivých druhů
  v datech (ECSS má `sleep_hours`, mapování do M03 chybí).
- Důsledky **hladovění a obezity**: dnes jen příznak `IsStarving` bez
  postihu; postihy, podvýživa a smrt vyhladověním patří do řezu
  zdraví. Vzorec rezervy z velikosti a Odolnosti (R5-53) chybí,
  `EnergyStoreMaxDays` se v kódu nečte.
- Kalibrace žaludku: kapacita pod denní potřebou u části druhů je
  známý laps k rozhodnutí o hodnotách, ne tichá oprava.

### 5.2 M04 Vnímání (`vnimani`) - kód existuje

Definované a v kódu: vstupy a výstupy smyslů druhu, prahy a dynamika
podezření, seznamy whitelist/blacklist a výjimky jedince, nejsilnější
podnět ze tří smyslů.

| Skupina hodnot | Druh / úroveň | Vzorec / logika | Povinnost; když chybí |
| --- | --- | --- | --- |
| Vstupy druhu: `VisionRangeM`, `VisionAngleDeg`, `HearingInputRadiusM`, `SmellInputRadiusM` [R tvar, P hodnoty] | základní / druh | Dosahy a zorné pole; adaptér je bere ze surových metrik Zraku, Sluchu a Čichu ECSS. | volitelná po smyslech; chybí vstup = smysl je neaplikovatelný, tvor jím nevnímá; chybí hodnota v katalogu = neznámé a nižší pokrytí |
| Výstupy druhu: `SoundOutputRadiusM`, `SmellOutputRadiusM`, `VisibilityBase` [R tvar, P hodnoty] | základní / druh | Jak snadno tvora zjistí ostatní. `VisibilityBase` je ruční hodnota druhu, ne vzorec z anatomie a velikosti. | povinná s modulem `vnimani`; chybí = výchozí viditelnost 1,0 [N potvrdit] |
| Všímavost: `PassiveAwarenessPercent`, `ActiveAwarenessBonusPercent` (20 u všech pěti druhů) [R/P] | základní / druh | Rychlost plnění podezření roste s všímavostí a aktivním vnímáním. | povinná s modulem; chybí bonus = výchozí 0 |
| Prahy a dynamika: Suspicious 30, Detected 70, návraty 50 a 20, plnění 100 bodů/s při síle 1, úbytek 5 bodů/s, násobiče seznamů blacklist 2, nezařazený 1, whitelist 0 [R] | základní / druh | Síla podnětu `s = 1 − d/R_eff` ořezaná na 0-1; efektivní dosah zraku = dosah pozorovatele × viditelnost cíle × násobič činnosti a cíl musí být ve výseči; sluch a čich sčítají vstup pozorovatele a výstup cíle. `dS/dt = FillRate × s × všímavost/100 × L − DecayRate`. Fáze Calm/Suspicious/Detected s hysterezí. | povinná s modulem; chybí = výchozí hodnoty výše jako společný základ [P] |
| Násobiče činnosti pro zvuk a viditelnost [R] | základní / druh a prostředí | Stání, plížení, chůze, poklus, běh, sprint mění výstupy cíle; pach se činností v první verzi nemění, vítr a světlo se ignorují. | povinná tabulka; neznámá činnost = výchozí násobič chůze 1,0 |
| Seznamy druhu a výjimky jedince: `DefaultWhitelist`, `DefaultBlacklist`, `whitelist_overrides`, `blacklist_overrides`, `interest_list` [R mechanismus, N data] | základní / druh, runtime / instance | Vztah Safety/Threat/Unlisted; výjimka jedince přebíjí pravidlo druhu, na stejné vrstvě má přednost blacklist. Whitelist podezření neplní. | volitelná; chybí seznam = všichni nezařazení s násobičem 1 |
| Stav: `suspicion` 0-100, `is_active_sensing`, `suspicion_source`, vnímané entity [R] | runtime / instance, vnímané dopočítané | Zdroj podezření je smysl a entita s nejsilnějším podnětem; smysly se vyhodnocují společně. Přerušení činnosti řeší M06 z fáze Detected, ne M04. | povinná runtime s modulem; bez modulu neaplikovatelné |

Chybí v M04:

- Data seznamů: referenční vlk má seznamy částečně prázdné, výchozí
  whitelist/blacklist jsou návrh; odvození seznamů ze štítků, diety
  a potravní hladiny je návrh studie ECSS.
- Individuální korekce dosahů jedince z rozsahů ECSS a ze stavu
  smyslových orgánů anatomie: ztráta očí či uší dnes dosah nemění,
  protože M04 anatomii objektů nečte. Vazba orgán → vstup smyslu je
  hlavní chybějící provázání s sekcí 2.
- Vítr a světlo, směr v `suspicion_source`, násobiče činnosti per druh.
- Sladění herních poloměrů s biologickou škálou: bezpečná vzdálenost
  útěku pod dosahem zraku je známý laps k rozhodnutí.
- `VisibilityBase` jako vzorec z velikosti a anatomie místo ruční
  hodnoty.

### 5.3 M05 Pohyb (`pohyb`) - kód existuje, jen pozemní

Definované a v kódu: poloha a směr, pozemní režimy a rychlosti,
individuální násobič pohyblivosti k, povolené režimy podle únavy,
krok po terénu s binární průchodností.

| Skupina hodnot | Druh / úroveň | Vzorec / logika | Povinnost; když chybí |
| --- | --- | --- | --- |
| Pozemní rychlosti druhu: `SneakSpeedMS`, `WalkSpeedMS`, `RunSpeedMS`, násobiče `TrotSpeedMult`, `SprintSpeedMult`, `CrawlSpeedMult` 0,5 [R tvar, P hodnoty] | základní / druh | Poklus = chůze × násobič poklusu, sprint = běh × násobič sprintu, plazení = plížení × násobič plazení. Rychlosti v m za reálnou sekundu; běh je reálný řád × 0,6 [P]. Adaptér bere rychlosti ze surových metrik pozemního pohybu ECSS. | volitelná po režimech; chybí rychlost režimu = režim se nenabízí (neaplikovatelný), ne nulová rychlost |
| Nabízené režimy `AvailableModes`, skupina pohybu `MovementGroup`, `BaseMobility` [N/P] | základní / druh | `MovementGroup` je štítek bez herní váhy. Nabízené režimy jsou návrh: zvěř Walk a Run, humanoidi všech šest. | volitelná; chybí `AvailableModes` = nabízejí se režimy s definovanou rychlostí [N potvrdit] |
| Násobič pohyblivosti k [R vzorec, P konstanty] | dopočítaná / instance | `P = BaseMobility + 2 × bonus Síly + bonus Obratnosti`, bonus k P z tabulky M02 po ořezu P na 1-32, `k = clamp(1 + (b − b_ref)/9, 0,5, 1,5)`, kde `b_ref` je bonus průměrného jedince druhu. Efektivní rychlost = tabulková × k. Bez atributů je k = 1. | povinná dopočítaná; chybí atributy = výchozí k = 1 |
| Povolené režimy podle únavy [R] | dopočítaná / instance | Rested všechny nabízené, sprint jen s nenulovým zásobníkem; Tired bez sprintu; Exhausted bez běhu a sprintu; FullyExhausted jen plazení; Collapsed žádný pohyb. Bez modulu `potreby` jsou povoleny všechny nabízené. | povinná dopočítaná; bez `potreby` neaplikovatelné omezení |
| Poloha, směr, cíl: `position_x/z`, `heading` 8 směrů, `movement_mode`, `move_target_x/z` [R] | runtime / instance | Krok za tik = efektivní rychlost / 10 (tik 10 Hz), nikdy přes zbývající vzdálenost; neprůchodný cíl zkouší odchylky ±45° a ±90°; směr se zarovná na 8 směrů. Modul nehledá trasu, jde přímo k cíli. Výška terénu není klíč modulu, nastavuje ji svět. | povinná runtime s modulem; bez modulu `pohyb` neaplikovatelné, entita se nepřesouvá |
| Průchodnost terénu [R v1] | základní / prostředí | Binární: průchodné, nebo ne; povrch rychlost v první verzi neovlivňuje. | povinná od světa při kroku; chybí terén = krok je chyba |

Chybí v M05:

- **Let a plavání**: režimy, cestovní a maximální rychlosti, vazba na
  prostředí ve světě a na pohybové orgány anatomie. `MovementMode`
  zná jen pozemní způsoby. Rozhodnutí, zda je prostředí samostatný
  rozměr vedle způsobu pohybu, nebo nové hodnoty `MovementMode`,
  mění veřejné API.
- Šplhání, skoky a manévrování letce a vodního tvora (OPEN.60).
- Modifikátor zranění z M12 a nákladu z M17 v efektivní rychlosti;
  závislosti jsou ve specifikaci volitelné, moduly zatím neexistují.
- Výška terénu jako klíč, vliv povrchu na rychlost, hledání trasy.
- Vazba na anatomii: ztráta končetiny, křídla či ploutve dnes rychlost
  ani režimy nemění.

### 5.4 M06 Rozhodování a činnosti (`rozhodovani`, `cinnosti`) - kód existuje, řezy 1-5 v main

M06 není fyzický modul, ale je to místo, kde se fyzické hodnoty
potkávají v herní logice: naléhavost potřeb, vnímané entity, rychlosti
a vzdálenosti určují volbu činnosti. Řezy 1-5 jsou v main; řez 6
(zástupný boj) je plán doporučující a odložený, kód se bez Janova
pokynu nestartuje.

Definované a v kódu: katalog činností v1 (Hunt, Eat, Drink, Escape,
Rest, Search, Pursue, Feed, Fight, Idle), hodnocení kandidátů
s cenou a závazkem, lov, krmení z mrtvoly, útěk na bezpečnou
vzdálenost, vynucený odpočinek, logování rozhodnutí a determinismus
podle hashe logu.

| Skupina hodnot | Druh / úroveň | Vzorec / logika | Povinnost; když chybí |
| --- | --- | --- | --- |
| Konfigurace rozhodování: sada činností, `HalfDistanceM` 100 m [R], váhy ceny čas/únava/materiál, bezpečná vzdálenost útěku (laň 30, zajíc 20, vlk 30, člověk 35, skřet 30 m [R]), spouštěcí vzdálenost útěku | základní / druh | Cena je vážený průměr složek s vahami 1,1,1 ořezaný na 0-1 a odečítá se od užitku [R]. Bezpečná vzdálenost se porovnává s dosahem zraku. | povinná s modulem; chybí bezpečná vzdálenost = neznámé, útěk nemá cílové kritérium a validace ji má hlásit jako laps |
| Parametry rozhodování: kadence přibližně 1 s a okamžitý přepočet na Detected, boj, ztrátu cíle a konec workflow [R], závazek `commitment_ticks`, kapacita kandidátů 16 s rezervovaným Idle | základní / druh a instance | Rozhodnutí se nedělá každý tik; přerušení bojem a Detected přepočet vynutí. | povinná s modulem; chybí = výchozí hodnoty konfigurace [P] |
| Definice činnosti: `ActivityId`, potřeba, spouštěč, workflow, druh cíle, ceny, plánované tiky, přerušitelnost, křivka potřeby | základní / druh | Tvrdá přípustnost před skóre; kandidát se skóre a důvodem odmítnutí se loguje. | povinná pro nabízenou činnost; činnost bez definice se nenabízí (neaplikovatelná) |
| Parametry lovu a krmení: pauza lovu, stropy pronásledování, plížení a přibližování, vzdálenosti plížení, výpadu a chycení, práh rychlosti kořisti pro útěk | základní / druh | Lov v1 je jen zrakový, lovec sám, hodnocení nebezpečnosti se přeskakuje, ztráta kořisti při plížení = vzdání, výpad přechází do boje. Po chycení následuje krmení z mrtvoly, přerušitelné hrozbou; mrtvola přetrvává a může ji převzít jiný vlk [R]. | povinná pro činnost Hunt/Feed; bez nich se činnost nenabízí |
| Stav rozhodnutí: běžící a odložený záměr, cíl, skóre, workflow a krok, stopy kandidátů, hodiny fází lovu | runtime / instance | Přerušení odloží záměr; útěk odložený záměr ruší [R]. Log rozhodnutí je deterministický a hashuje se celý. | povinná runtime s modulem |
| Vstupy ze světa přes `WorldQuery`: zdroje, entity, mrtvola | runtime / prostředí | Rozsah dotazu na svět je otevřený (OPEN.16). Doba trvání mrtvoly chybí (OPEN.19). | povinná rozhraní; chybí zdroj = činnost na něj není přípustná |

Chybí v M06:

- Slot konfigurace M06 v `OrganismDefinition`; konfigurace dnes žije
  mimo definici druhu.
- Činnosti později: Sleep, SeekFood/Water, Explore, Groom, Treat,
  Migrate, Play, Learn, SocialContact, Reproduce, Hide včetně
  workflow, cen a důsledků. Spouštěče lovu zábava a učení vedle hladu.
- Prostředky činností v plném tvaru znalost/nástroj/materiál/práce
  a úrovně prostředků 3-4; přípustnost podle diety a dostupnosti
  prostředků je odložená.
- Prahy nebezpečnosti lovce a kořisti ve třech pásmech (pokračovat,
  vzdát, utéct) a výběr kořisti; v1 nebezpečnost přeskakuje.
- Profil instinktů a váha instinktu; násobiče kandidáta z M07-M10
  (preference, paměť, emoce, skupina) jsou pevně 1.
- Zástupný boj řezu 6 jako ověření přerušení činností; skutečný boj
  potřebuje M11 a M12. Plán řezu 6 je doporučující, ne závazný.
- Známé drobnosti z auditů: hodiny plížení se při návratu do pásma
  nenulují, skóre lovu je záporné za přibližně 35 m při výchozí
  `HalfDistanceM`, důvod dosažení bezpečné vzdálenosti se neloguje,
  vynucený Rest nemá plánované tiky a může se zacyklit.

---

## 6. Osnova modulů M07-M20

Ostatní moduly mají specifikaci jako návrh, ale nemají kód, s výjimkou
mrtvoly jako zdroje světa pro M14. Definovat se budou postupně; tady je
jen jejich místo v kostře, fyzické vstupy z předchozích sekcí a hlavní
chybějící věci. Povinnost je u těchto modulů zatím jednotná: modul je
volitelný v sadě organismu; když chybí, jeho hodnoty jsou
neaplikovatelné a ostatní moduly na ně nesmí spoléhat jinak než přes
volitelné závislosti a události.

| Modul | Oblast | Fyzické vstupy z tohoto podkladu | Stav | Hlavní chybějící definice |
| --- | --- | --- | --- | --- |
| M07 Preference a rozvrh (`preference`, `rozvrh`) | duševní / čas | potřeby M03, dieta, hodiny spánku ECSS | specifikace návrh, kód ne | katalog domén preferencí, druhová okna bdělosti, neofobie, averze po otravě |
| M08 Paměť (`pamet`) | duševní | dílčí parametry paměti a učení ECSS, události M04 | specifikace návrh, kód ne | kapacity a zapomínání, poloha místa, relevance pro M06 |
| M09 Sociální vazby (`socialni_vazby`) | duševní / sociální | štítky druhu, sociální parametry ECSS | specifikace návrh, kód ne | sociálnost druhu, role, vzorce soudržnosti, přírůstky a úbytek vztahů |
| M10 Psychika (`povaha_rysy`, `emoce_nalada`, `presvedceni`) | duševní | potřeby M03, bojový duch, prahy nebezpečí | specifikace návrh, kód ne | seznam rysů, faktory nálady, převod rysů a emocí na násobiče M06 |
| M11 Boj (`boj`) | fyzická | anatomie objektů a částí, vrozené zbraně, úchop, atributy, únava | specifikace návrh, kód jen v MiniMax větvi mimo main | převod zbraní ECSS na čísla, katalog zranitelností a typů poškození, situační bonusy, hranice útěku z boje, zasažený objekt těla |
| M12 Vitalita a zdraví (`uroven_vitalita`, `zdravi`) | fyzická | objekty těla a vitalita, hmotnost, Odolnost, rezerva M03, věk M01 | specifikace návrh, kód ne | úroveň, životy a životaschopnost organismu (sekce 2.11), typická úroveň dospělého jedince, katalog zranění a nemocí, závažnost, bolest, krvácení, léčba, postihy hladovění a obezity, fáze života |
| M13 Rozmnožování (`rozmnozovani`) | fyzická | pohlaví, věk, fáze života, genetika jedince, rozměry | specifikace návrh, kód ne | druhové hodnoty březosti a vrhu, sezóna říje, rodičovská péče a cena mléka, postihy březosti, vzorec dědičnosti a mutace |
| M14 Kořist (`korist`) | fyzická | hmotnost a objekty těla mrtvého tvora, energie potravy | mrtvola jako zdroj světa částečně v kódu řezu 5, modul ne | kažení a životnost mrtvoly, potenciál částí podle objektů těla, katalog materiálů v Resources, vzorec počáteční hmoty |
| M15 Lidské schopnosti (`povolani`, `dovednosti`, `znalosti_dialog`) | duševní | používání nástrojů a řešení problémů ECSS, úchop | specifikace návrh, kód ne | katalog dovedností a povolání, škála a křivka růstu, ceny učení a práce, tvar záznamu znalosti |
| M16 Magie (`magie`) | duševní / fantastická | anomální pásmo ECSS 801-999 jako prostor, ne mechanika | specifikace návrh, kód ne | katalog kouzel, zdroj many, účinky, odolnost a přetížení |
| M17 Inventář (`inventar`) | fyzická | volné části a úchop z anatomie, Síla a nosnost ECSS, rozměry | specifikace návrh, kód ne | typy slotů podle anatomie a obsazení objektů, vzorec nosnosti a křivka násobiče rychlosti podle zátěže, držený nástroj, světové objekty |
| M18 Historie (`historie`) | záznam | `EntityId`, rodiče a potomci, příčina smrti | specifikace návrh, kód ne | detail záznamů, kapacita a retence, vazba na paměť M08 |
| M19 Ochočení (`ochoceni`) | sociální / chov | domestikovatelnost a sociální parametry ECSS, potřeby a zdraví | specifikace návrh, kód ne | převod obtížnosti ochočení, přírůstek za péči a definice péče, hodnoty vazby pán, výcvik |
| M20 Chov (`chov`) | fyzická / hospodářská | rozměry, výživa, rozmnožování, genetika a rozsahy ECSS | specifikace návrh, kód ne | hodnoty profilu chovu, katalog produktů a produkce, úkoly péče, dědičnost a plemena |

Pořadí definování fyzických modulů z osnovy, které studie ECSS
doporučuje: anatomie jako data, potom zdraví M12 a teprve potom boj
M11 se zbraněmi; pohyb v prostředích M05/M06 po katalogových
vlastnostech letu a plavání; inventář M17 nad úchopem a volnými
částmi; kořist M14 nad objekty těla; rozmnožování a chov nad
genetikou jedince z rozsahů.

---

## 7. Rozhodnutí potřebná pro první část

Návrhy k rozhodnutí Jana. U každého je doporučení a zamítnutá či
odložená alternativa, aby rozhodnutí šlo udělat bez dalšího studia.

- **D1 Skupiny anatomie: enum v kódu, nebo klíče v datech modelu?**
  Zadání říká pevné skupiny jako enum v datech modelu. Dnešní
  rozhodnutí R2-21 říká typ části, funkce, úchop a obrana jsou
  řetězcové klíče z dat a nový typ nemění API. Doporučení: skupiny
  držet jako pevný výčet v datech modelu ECSS (validace odmítne
  neznámou skupinu) a v Organismu dál jako klíče, aby se API neměnilo
  s každou úpravou modelu. Alternativa enum v C# by skupiny
  zadrátovala do kódu a nový fantastický tvor by čekal na změnu API.
- **D2 Končetina: varianta, nebo další skupiny?** Doporučení: jedna
  skupina `končetina` a varianty `ruka` / `noha` / `tlapa` / `kopyto`
  jako katalog v datech. Alternativa samostatné skupiny ruka a noha
  by rozbila jednotné pravidlo ztráty a pohybu a pavouk i kůň by
  potřebovali další výjimky.
- **D3 Chobot a zobák.** Doporučení: zobák je část hlavy a typ úchopu;
  chobot je varianta skupiny `chapadlo` s typem úchopu `chobot`.
  Alternativa chobot jako část hlavy by ztrátu hlavy slona spojila
  s úchopem, což věcně sedí, ale rozbije jednotný tvar chapadla.
- **D4 Pravidlo vitality u více hlav.** Doporučení: pravidlo vitality
  skupiny jako data druhu (`any` / `all` / práh), výchozí ztráta
  kteréhokoli vitálního objektu znamená smrt. Alternativa počítat
  vitalitu jen z trupu a hlavu nechat nevitální by ztratilo smrt
  ztrátou jediné hlavy u běžných tvorů.
- **D5 Deklarovaný počet částí schopných úchopu.** Dnes ho data
  deklarují a volné části jsou minimum z deklarace a dopočtu
  (R2-25, R2-27). Doporučení pro objektový tvar: deklaraci zrušit
  a volné části počítat jen z objektů, částí, stavu a obsazení;
  jeden zdroj pravdy. Alternativa deklaraci nechat jako strop
  validace, kdyby katalog potřeboval úchop omezit pod anatomický
  součet.
- **D6 Katalog částí: uzavřený, nebo rozšiřitelný daty?** Doporučení:
  katalog v datech modelu jako dnes, každá část s povolenými
  skupinami, funkcemi a případnou smyslovou modalitou; nová část je
  nová verze modelu, ne změna kódu druhů. Do katalogu doplnit `nos`,
  `zuby`, `parohy`, `zobak`, `kopyto`, `zihadlo` a `jedova_zlaza`.
- **D7 Šířka těla a podíly hmotnosti objektů.** Doporučení: šířku
  přidat jako popisnou hodnotu druhu a podíl hmotnosti objektu jako
  popisnou hodnotu šablony; povinnými se stanou, až je začne číst
  pohyb, zdraví nebo kořist. Alternativa dál bez šířky nechává
  průchodnost a plochu cíle na odhadu z výšky a délky.
- **D8 Funkce příjmu potravy.** Doporučení: funkci `prijem_potravy`
  nepřidávat a příjem odvozovat z části `usta`; funkce zůstávají
  pohyb, úchop, útok, smysl a obrana podle R2-24. Alternativa nová
  funkce by pomohla tvorům sajícím nektar či krev bez úst, ale mění
  slovník funkcí pro všechny moduly.
- **D9 Let a plavání v modelu ECSS.** Rozhodnutý princip tří
  prostředí zatím nemá vlastnosti v modelu. Doporučení: doplnit let
  a plavání jako vlastnosti se surovými rychlostmi dřív, než se bude
  definovat pohyb v prostředích v M05, včetně vyjmenování plavců
  hlavního katalogu. Bez toho adaptér nemá co předat M05.
- **D10 Škála atributů 1-32 versus 1-40.** Bonusová tabulka je
  potvrzená pro 1-32 a stupně 33-40 se odmítají, klíče ale připouštějí
  1-40. Doporučení: sjednotit na 1-32, dokud herní systém nerozhodne
  o závazné škále; anomální pásmo ECSS řeší fantastické tvory bez
  prodlužování tabulky bonusů.

## 8. Zdroje

- `ecss/INVENTAR_PARAMETRU.md` - inventář 104 skupin parametrů M01-M20,
  stav v kódu a chybějící body. Pozor: inventář je export z 2026-12-15
  a anatomii ještě vede jako chybějící; řez 2A/2B ji mezitím přidal
  jako plochý seznam částí.
- `ecss/KONCEPT_ECSS.md` - ucelený koncept, zásady, vlastnosti,
  anatomie, zbraně, rozhodnuté versus návrhy.
- `ecss/STUDIE_VYUZITI_V_ORGANISMU.md` - co z převodníku přidat do
  Organismu, pořadí kroků a co nepřidávat.
- `ecss/PLAN_ECSS_REZ2.md` - rozhodnutí R2-01 až R2-27, anatomie
  v řezu 2A/2B, volné části R2-17 a R2-27.
- `ecss/model/model.json` (`ecss-model-2a-2`), `ecss/katalog/*.json`,
  `ecss/diagramy/README.md` - dnešní vlastnosti, metriky, číselníky
  anatomie a dopočtené parametry pěti entit.
- `organismus/Spolecne.md` - tři objekty definice/genetika/instance,
  vlastnictví a schéma parametru.
- `organismus/M01_identita/M01_identita.md`,
  `organismus/M02_telo_atributy/M02_telo_atributy.md`,
  `organismus/M03_potreby_vyziva/M03_potreby_vyziva.md`,
  `organismus/M04_vnimani/M04_vnimani.md`,
  `organismus/M05_pohyb/M05_pohyb.md`,
  `organismus/M06_rozhodovani_cinnosti/M06_rozhodovani_cinnosti.md` -
  specifikace modulů s kódem.
- Specifikace M07-M20 ve složkách `organismus/M07_*` až
  `organismus/M20_*` a `organismus/navrhy/koncept-zbrane-a-boj.md` -
  osnova ostatních modulů a návrhy ZBR-01 až ZBR-06.
- Kód `cs/Willage.Organism/` - `ModuleIds`, `OrganismDefinition`
  a složky modulů M01-M06 jako důkaz, co skutečně existuje.

---

# Osnova duševní a sociální části

Povinnost hodnot se i v této části označuje stejně jako ve fyzické části: povinná, volitelná nebo popisná, s chováním při chybění.

Stav: osnova k postupnému definování po částech, ne hotový datový model.
Vznikla z repozitáře Willage_Client, větev `ecss-konsolidace`
(`ecss/INVENTAR_PARAMETRU.md`, `ecss/KONCEPT_ECSS.md` sekce 7,
`organismus/navrhy/koncept-uceni-a-predavani-znalosti.md`,
moduly M06 až M10, M15, M16, M18 až M20).
Konkrétní hodnoty, vzorce a tabulky se doplní až při definování
jednotlivých částí; tady je jen to, co se v které části bude
definovat a na čem závisí.

## Závazné kotvy (rozhodnuté Janem, platí pro všechny části)

- Inteligence má deset dílčích parametrů (vnímání a pozornost, paměť,
  učení, řešení problémů, sociální komunikace, vztahy a sociální
  vazby, hloubka a abstraktní uvažování, prostorové uvažování,
  plánování, používání nástrojů); souhrn průměrného člověka je 430
  jako celkový vážený průměr, ne hodnota každého parametru.
- Zvíře má souhrnný stupeň Inteligence výchozě 1, tvor bez mozku 0,
  vyšší stupeň je jen manuálně nastavená výjimka s důvodem
  (například delfín 8). Obyčejná zvířata se neškálují; dílčí
  parametry zvířat se přesto rozlišují, protože řídí chování.
- Autonomie se popisuje sedmi úrovněmi (reaktivní, situační,
  zkušenostní, adaptivní, plánované, strategické, reflexivní
  chování). Není to škála Inteligence ani povinně lineární škála.
- Odděleně se drží: instinkty (vrozené vzorce druhu), kognitivní
  kapacita, znalosti, dovednosti, zkušenosti, autonomie a chování
  (realizace v M06). Komplexní chování samo neznamená vysokou
  kognitivní kapacitu.
- Inteligence je kapacita a automaticky nepřiděluje znalosti.
  Kapacitu nese katalog druhu, znalosti jedinec, skupina a artefakty,
  dovednosti vznikají praxí, zkušenosti historií jedince.
- Výkon má tři vrstvy: základní kapacita druhu, rozvinuté schopnosti
  jedince (věk, zkušenosti, učení) a aktuálně dostupný výkon
  (únava, stres, zdraví). Stav jedince základní kapacitu nepřepisuje.
- Skupina je kontext, ne činnost ani stav činnosti (rozhodnuto,
  `FollowHerd` odstraněn). Boj je událost z libovolné činnosti,
  útěk spouští jen fáze Detected z M04, ne potřeba Bezpečí sama.
- ECSS je zdroj katalogu a výchozích hodnot, ne modul simulace;
  směr závislostí je ECSS → adaptér → Organismus, Organismus ECSS
  nezná. Stupně atributů jsou jen nezávazný náhled, ne závazná škála.
  Skóre ECSS se nepoužívá jako runtime bonus a celá konfigurace
  chování se z katalogu negeneruje.

## Jak se bude každá část definovat

U každé části se postupně určí, ve stejném pořadí:

1. Které hodnoty část vlastní (jeden vlastník na klíč) a které jen čte.
2. U každé hodnoty: druh (základní / odvozená / dopočítaná / runtime),
   zdroj (katalog ECSS, konfigurace druhu, genetika, zkušenost,
   výpočet, prostředí), jednotka a úroveň (druh / jedinec / instance /
   prostředí).
3. Vzorec nebo logika výpočtu, včetně toho, co se stane při chybějícím
   vstupu (chybějící hodnota není nula; bez volitelné závislosti modul
   pracuje s menším kontextem).
4. Provázání na ostatní moduly: vstupy, výstupy, události, násobiče
   do rozhodování.
5. Použití v herní logice: co z hodnot čte hra (UI, dialog, ekonomika,
   vyprávění), aniž by si držela vlastní kopii stavu.
6. Stav každé položky: rozhodnuté / pracovní hodnota / návrh /
   chybí. Návrh se nesmí tvářit jako rozhodnutí.

Průřezově pro všechny části: definice druhu, genetická korekce
a stav instance jako tři oddělené skupiny dat; determinismus
(stejné semeno, stejný jedinec a průběh); logování rozhodnutí tak,
aby šlo chování zpětně vysvětlit; provenience a verze u hodnot
z ECSS; evidované odchylky jako jediná cesta ručního doladění
generovaných presetů.

## Části k definování

### 1. Rozhodování a činnosti (M06)

Stav: jediná část s kódem (řezy 1 až 5 v main: kandidáti, utility,
vrstvy, workflow lovu, krmení a mrtvola). Řez 6 (zástupný boj) je
plán doporučující, ne závazný, implementace odložená; bez pokynu
Jana se nezačíná a před implementací se plán sladí s tehdejším kódem.

Bude se definovat (dodefinovat nad hotovým jádrem):

- Sestavování kandidátů: z katalogu činností druhu, potřeb,
  spouštěčů a vnímaných cílů; dotaz na svět (WorldQuery) a jeho
  rozsah a limit kandidátů; filtrování relevance u humanoidů, kde
  kandidáti vznikají z předmětů, míst a rolí, ne z pevného seznamu.
- Přípustnost před skóre: tvrdé podmínky (existence a dostupnost
  cíle, stav těla, dieta, pauza po honu) a důvod vyřazení v záznamu.
- Prostředky činností ve čtyřech typech: znalost, nástroj/předmět,
  materiál, práce; typované kontrakty prostředků a kontrola
  dostupnosti (CheckMeansAvailability, zatím později); jak chybějící
  prostředek činnost vyloučí, nebo jen zdraží.
- Utility: složky skóre (síla potřeby, hodnota cíle, faktor
  vzdálenosti, váha preference, násobiče instinktu, bdělosti, emocí,
  paměti a skupinového kontextu - dnes pevně 1) a započtení ceny
  (čas, únava, materiál); prahová logika proti Idle, závazek
  a hystereze, odložený záměr.
- Vrstvy L1 až L3: L1 útěk při Detected, L2 vynucený odpočinek při
  vyčerpání, L3 utilita; co každá vrstva přerušuje a co se po ní
  obnovuje; kadence rozhodování a okamžité přepočty na události.
- Workflow činností: stavy a přechody, úrovně činnosti (potřeba →
  záměr → procedura → druhové provedení podle anatomie), důsledky
  činností, přerušitelnost; činnosti později (spánek, hledání,
  péče o tělo, hra, učení, sociální kontakt, migrace, skrývání)
  a spouštěče lovu zábava a učení vedle hladu.
- Prahy nebezpečnosti lovce i kořisti ve třech pásmech (pokračovat /
  vzdát / utéct) a výběr kořisti; ve v1 se nebezpečnost přeskakuje.
- Záznam rozhodnutí (trace): co musí obsahovat, aby šlo každé
  rozhodnutí vysvětlit a použít pro učení a ladění.

Závisí na: potřebách M03 (naléhavost, důležitost, únava), vnímání
M04 (cíle, fáze Detected, whitelist/blacklist), pohybu M05 (poloha,
rychlosti, režimy), anatomii M02 pro 4. úroveň provedení, světě
(objekty, zdroje, mrtvoly). Násobiče čekají na M07 až M10, prostředky
na M15 a M17, boj na M11 a zdraví na M12.

### 2. Preference a rozvrh (M07)

Stav: návrh bez kódu; specifikace a pracovní hodnoty existují.

Bude se definovat:

- Záznam preference: doména, cíl, vlastnost, kontext, hodnota, zdroj,
  jistota; katalog domén (známá je zatím jen sociální) a rozsah
  hodnoty; druhová sada preferencí.
- Tři vrstvy preferencí (druh, genetika, zkušenost) a jejich váhy;
  převod efektivní preference na váhu kandidáta v M06 a její strop;
  pravidlo, že preference nikdy neobejde tvrdou přípustnost.
- Preference potravy: dieta a toxicita jako biologická hranice,
  neofobie/neofilie, neznámá potrava, naučené odmítnutí po otravě,
  přebití chuti hladem. Sjednotit s dietou v M03, aby nebyla dvakrát.
- Návyky: katalog návyků, posilování opakováním, síla návyku,
  domovské místo (HomeSite) jedince i skupiny a jeho vazba na
  odpočinek a sociální kontakt.
- Rozvrh: okna bdělosti druhu (denní, noční, soumrakový režim),
  části dne jako jediný zdroj pravdy pro noc, pravidla spánku
  (počet, délka, závislost na únavě), činitel nebdělosti pro M06
  a jeho výjimky; sezónní posun a světlo zatím chybí.

Závisí na: M03 (únava, hlad), M06 (váha a činitel jako vstupy),
ECSS katalogu pro druhové hodnoty, prostředí (čas dne, sezóna).
Návyky a získané preference závisí na paměti a zkušenosti (M08).

### 3. Paměť a učení (M08 + koncept učení)

Stav: návrh bez kódu; koncept učení a předávání znalostí je debata,
nic z něj není rozhodnuté v repu.

Bude se definovat:

- Záznam vzpomínky: druh, předmět, původce, síla, čas, místo
  (poloha místa zatím chybí); katalog druhů vzpomínek (místa vody,
  potravy, nebezpečí, úkrytu, útok, spojenec, zranění) a zda
  vzpomínky na konkrétní jedince.
- Krátkodobá a dlouhodobá paměť: kapacity, povýšení silných záznamů,
  zapomínání (sazby, práh, pomalejší mizení silných zážitků),
  přetečení a co se vyhodí; napojení kapacity na dílčí parametr
  paměti z Inteligence a na genetickou korekci.
- Síla vzpomínky z emoce a vztahu; relevance vzpomínek pro M06
  (jak vzpomínka mění hodnotu cíle nebo násobič kandidáta).
- Naučené reakce (podnět → činnost, síla z opakování) a evidence
  získaných změn rysů (vlastní ji M08, výsledný rys počítá M10 -
  duplicitu evidence sjednotit).
- Učení hodnot záměrů: porovnání očekávaného a skutečného přínosu,
  posun vah, návyků a vztahů z výsledků a událostí; deterministicky
  a s záznamem v logu. Vrstva nad M06, ne uvnitř něj.
- Předávání znalostí: nositelé (jedinec, skupina jako sdílená
  kultura, artefakt), kanály (pozorování, učení, artefakt), věrnost
  a mutace při kopírování, ztráta smrtí posledního nositele, brzdy
  (cena učení, kapacita paměti, jazyk a písmo). Obecný základ
  v presetu humanoida vs. specializace učením u mistra.
- Plánovací vrstva nad M06 pro řetězy prostředků (nástroj → železo →
  důl), až přijdou humanoidi; utilita jednoho kroku na to nestačí.

Závisí na: Inteligenci (paměť, učení jako kapacity), M06 (výsledky
činností, trace), M09 (sympatie a učednická vazba jako kanál),
M10 (emoce), M15 (znalosti a dovednosti jako obsah), M18 (odkaz na
objektivní historii), prostředí (artefakty, místa).

### 4. Sociální vazby a skupina (M09)

Stav: návrh bez kódu. Rozhodnuté: vztah má tři skóre (náklonnost,
důvěra, strach), postavení ve skupině je jedna osa, skupina je
kontext. Prahy a vzorce jsou návrh.

Bude se definovat:

- Sociálnost druhu (samotář, stádní, smečkový), typ a velikost
  skupiny; sociální osa ve v1 zatím chybí.
- Vztah jako orientovaná hrana A → B: typy vazby (více najednou:
  rodič, potomek, sourozenec, partner, člen skupiny, známý, pán,
  učednická a příbuzenská vrstva), tři skóre, konflikt (typ, fáze,
  intenzita, příčina); počáteční skóre, přírůstky z interakcí
  a úbytek v čase; katalog interakcí.
- Členství a role ve skupině (katalog rolí chybí), hierarchie
  na jednu osu a případné další osy později jako data.
- Dopočítané hodnoty skupiny: soudržnost, nebezpečnost skupiny,
  sdílený poplach; vzorce a poloměry zatím chybí. Skupina sama žije
  ve světě, jedinec vlastní jen členství.
- Jak vztahy vstupují do M06: sympatie do skóre sociálních záměrů,
  skupinový kontext, poplach jen přes vrstvu L1; strach vůči jedinci
  (M09) oddělit od emoce strachu (M10).
- Sdílená kultura skupiny jako nositel znalostí: kde v datech žije,
  aby nevznikl další univerzální modul.

Závisí na: ECSS (sociální parametry druhu, domestikovatelnost),
M06 (kontext, sociální činnosti), M08 (vzpomínky z událostí vztahů),
M10 (emoce), M19 (hrana pán), M13 a M18 (příbuzenství), světě
(skupiny jako objekty).

### 5. Psychika: rysy, emoce, nálada, přesvědčení (M10)

Stav: návrh bez kódu; povaha a rysy hrubě ve v1 specifikace, emoce,
nálada a přesvědčení později, duševní zdraví jen slot.

Bude se definovat:

- Katalog rysů (dvanáct základních, seznam zatím nevypsaný),
  vrozená hodnota druhu, genetická korekce, získaná část ze
  zkušenosti, výsledný rys a jeho rozsah; temperament jako štítek
  a katalog temperamentů.
- Převod rysů na násobiče M06 a na profil reakcí na události;
  pravidlo, že rys jen modifikuje vyhodnocení, nikdy sám nevyvolá
  činnost a netvoří pevné archetypy.
- Emoce: kategorie, intenzita, trvání, původce, slévání stejné
  emoce, úbytek v čase; síla emoce z události; strach do potřeby
  Bezpečí jen událostí do M03, ne přímým zápisem.
- Nálada a stres: faktory nálady a jejich katalog, cílová nálada
  z faktorů, rychlost přibližování, cílový stres, prahy štítků
  nálady; napojení vstupů hlad, žízeň, bezpečí; vliv nálady na
  ochotu riskovat, komunikovat a hledat bezpečí (ne příkaz k útěku).
- Přesvědčení jako jedna osa a její pásma; zda a jak ji zapojuje
  zvěř, je otevřené.
- Duševní zdraví: stav, práh stresu, typy zhroucení - zatím jen
  slot, definovat až s potřebou.

Závisí na: M03 (potřeby jako vstupy faktorů), M04 (vnímané události),
M06 (násobiče), M08 (evidence získaných rysů, vzpomínky z emocí),
M09 (vztahy vs. emoce), ECSS a genetice (vrozená část rysů).

### 6. Inteligence a autonomie (ECSS + vstupy modulů)

Stav: rámec rozhodnutý (viz kotvy), provedení v kódu částečné:
náhled stupně zvířat hotový, dílčí parametry a autonomie jako vstupy
modulů jsou návrh; kalibrace hodnot pracovní, nedoladěná.

Bude se definovat:

- Deset dílčích parametrů: metrika, kotvy, váha a top zástupce
  každého; normalizace na skóre 0 až 1000 a agregace do souhrnu
  s pokrytím; rozsahy individuality kolem indexu druhu.
- Režim souhrnu podle entity: humanoid (souhrn se rozlišuje),
  zvíře (stupeň 1, dílčí škály řídí chování), bez mozku (0),
  manuální výjimka s důvodem; jak se režim a výjimka zapisují
  v katalogu a presetu.
- Autonomie sedmi úrovní: zda se odvozuje pravidlem z dílčích
  parametrů, instinktů, zkušeností a motivace, nebo je parametrem
  konfigurace druhu a jedince, který se jen validuje proti
  kapacitám; rozdíly mezi jedinci druhu podle vývoje a zkušeností.
- Instinkty jako vrozené vzorce druhu: kde v datech žijí, aby se
  nezaměňovaly se znalostmi ani naučenými návyky; váha instinktu
  a spouštěče bez potřeby (drive: lov ze zábavy, nácvik, pud).
- Odvození herních důsledků z dílčích parametrů podle oblastí
  (paměť → kapacita znalostí, učení → rychlost dovedností,
  plánování → délka plánů, sociální parametry → vyjednávání,
  používání nástrojů → práce s nástroji) v adaptéru a herním
  systému, ne v univerzálním jádru; žádný jeden atribut zvyšující
  všechno.
- Tři vrstvy výkonu v datech: kapacita druhu, rozvinuté schopnosti
  jedince, aktuální výkon; co z toho vlastní katalog, genetika,
  instance a stav.

Závisí na: ECSS katalogu a kalibraci v prototypu (nejdřív tabulka,
potom kód), adaptérů do presetů, modulech, které parametry čtou
(M06, M08, M10, M15). Blokuje definování kapacity paměti, učení
a použitelnosti nástrojů.

### 7. Dovednosti, povolání, znalosti, jazyky (M15)

Stav: návrh bez kódu; katalog dovedností a povolání, škála a křivka
růstu i ceny chybí. Podmínka dostatečné inteligence nedefinovaná -
naváže na část 6, ne na jeden práh souhrnu bez rozmyslu.

Bude se definovat:

- Katalog dovedností a povolání, rozsah dovedností povolání,
  zastupná práce vesničana jako první verze, pracoviště, plán rozvoje.
- Dovednost jedince: úroveň, zkušenost, křivka růstu, přírůstek
  za činnost, cena učení a práce v čase a únavě, požadovaná úroveň
  činnosti, zastropování úrovně nástrojem; vlohy a jejich vliv na
  rychlost učení a výsledek.
- Znalosti: tvar záznamu (téma, obsah, jistota, zdroj), diskrétní
  znalost vs. spojitá dovednost, recepty jako prostředek znalost
  v M06; obecný základ v presetu vs. specializace.
- Jazyky a gramotnost: katalog jazyků, úrovně, vazba na předávání
  znalostí a dialog; výběr znalostí do dialogu podle tématu
  a vztahu k posluchači, NPC nezná globální stav.
- Dovednost jako prostředek: co odemyká, co jen zlevňuje, a že
  dovednost nevyrobí materiál, který v entitě nebyl; použitelnost
  nástrojů porovnáním požadavků nástroje s profilem tvora (úchop
  z anatomie, velikost, Síla, parametr používání nástrojů, naučená
  dovednost), ne seznamem povolených druhů.

Závisí na: části 6 (kapacity), M08 (paměť jako zdroj a kapacita),
M06 (činnosti Learn a Work, prostředky), M17 (nástroje, recepty
a inventář), M09 (učednictví, dialog), anatomii M02 (úchop).

### 8. Magie (M16)

Stav: celé odložené rozhodnutím Jana, jen rezervované Id a šablona
kontraktů; kód neexistuje. Definovat až po rozhodnutí, že magie
do hry patří, a v jaké podobě.

Bude se definovat:

- Přítomnost modulu a podmínka magičnosti; zásoba many (maximum,
  počáteční hodnota, zdroj, regenerace) a její odvození (povolání,
  atribut, druh; zvěř výchozě bez many).
- Katalog kouzel: cena v maně a únavě, doba seslání, materiál, cíl
  a dosah, účinek, požadovaná dovednost; vrozená vs. naučená kouzla.
- Podmínka seslání (kouzlo v seznamu, dost many, práh únavy)
  a provedení jako činnost v M06 přes workflow.
- Odolnost a citlivost na magii, přetížení a zkažení: pravidla
  vzniku, uplatnění a důsledků zatím chybí; magický talent
  v genetice.
- Vztah k ECSS: pásmo skóre 801 až 999 je prostor anomálních
  schopností, ne mechanika magie.

Závisí na: M15 (dovednosti, povolání), M06 (činnost a cena),
M03 (únava), M11 a M12 (účinky v boji a zdraví), genetice.

### 9. Historie (M18)

Stav: návrh bez kódu, celé později. Rozdíl od paměti odsouhlasený:
historie je objektivní záznam a nezapomíná se, paměť je subjektivní,
může zkreslit a zapomenout a na historii odkazuje.

Bude se definovat:

- Rodokmen: rodiče, potomci, generace, rod a skupina původu, místo
  a čas narození; role rodičů a udržování seznamu potomků.
- Záznamy života append-only: druh události, čas, místo, detail,
  účastníci; katalog klíčových událostí, oprávnění zápisu, kapacita
  a retence, detail podle druhu události.
- Příčina, čas a místo smrti, záznam povolání; vazba na paměť
  (paměť drží jen odkaz na záznam historie).
- Co z historie čte herní logika: kronika, reputace, dědictví,
  příběhy; a co zůstává jen ladicí záznam.

Závisí na: M13 (rozmnožování, rodiče), M12 (smrt a její příčina),
M15 (povolání), M09 (vztahy, původ), M08 (odkazy), událostech
všech modulů.

### 10. Ochočení (M19)

Stav: návrh bez kódu, celé později. Rozhodnuté: připoutání není pole
M19, ale hrana pán v M09; dotaz „je ochočený“ čte tuto hranu.

Bude se definovat:

- Obtížnost a hranice ochočení druhu a jedince, převod stupnice
  ochočenosti na hranici, strukturované podmínky ochočení;
  domestikovatelnost z ECSS a její tvar.
- Postup ochočení: přírůstek za péči a jeho křivka, co je péče
  a kolik stojí, vliv potřeb a zdraví, krotitel, čas poslední péče,
  rozpad bez péče.
- Vznik a zánik hrany pán v M09: hodnoty náklonnosti a důvěry při
  vzniku, jeden pán, zánik při poklesu postupu na nulu.
- Výcvik: kapacita příkazů, katalog příkazů (následuj, hlídej,
  tahej), jak příkaz vstupuje do M06, aniž by obešel potřeby
  a vrstvy L1 a L2.

Závisí na: M09 (hrana a skóre), M03 a M12 (péče, potřeby, zdraví),
ECSS (domestikovatelnost, sociální parametry), M06 (činnosti péče
a příkazy), M08 a M10 (zkušenost s krotitelem).

### 11. Chov a genetika duševní části (M20 + dědičnost)

Stav: návrh bez kódu, celé později; modul mají jen zdomácnělé druhy,
ochočený vlk není chovný. Genetika a dědičnost jsou odložené,
prázdné sloty; žádný dědičný model se zatím nevymýšlí.

Bude se definovat:

- Profil chovu druhu a značka chovný/zdomácnělý; podmínky chovu
  (krmivo, prostor, ustájení, klima), produkty a jejich katalog,
  produkce podle stavu (výživa, zdraví), úkoly péče a jejich cena
  v M06; rozmnožování v zajetí řídí M13, M20 eviduje podmínky.
- Genetické korekce duševních hodnot: rysy, preference, kapacita
  paměti, vlohy, magický talent, parametry Inteligence v rozsazích
  individuality; co je korekce druhového základu a co samostatná
  hodnota jedince.
- Generování jedince z indexu a rozsahů ECSS deterministicky podle
  semene: společný faktor a dílčí odchylky, aby nevznikali tvorové
  silní nebo slabí ve všem jen náhodou; semeno v záznamu jedince.
- Dědičnost při rozmnožování: vzorec předání duševních korekcí,
  mutace, vliv rodičů a prostředí výchovy (naučené se nedědí
  geneticky, předává se učením a pozorováním - hranici definovat);
  plemena jako posunuté rozsahy druhu.

Závisí na: ECSS (index, rozsahy, domestikovatelnost), M13
(rozmnožování), M18 (rodokmen), M19 (ochočení vs. zdomácnění),
částech 2, 3, 5, 6 a 7 (které duševní hodnoty vůbec mají genetickou
korekci).

## Navržené pořadí definování

Pořadí drží závislosti: nejdřív to, na čem ostatní stojí, a části
s kódem se jen dodefinují.

1. Inteligence a autonomie (část 6) - rámec je rozhodnutý, chybí
   provedení; blokuje paměť, učení, dovednosti i nástroje. Souběžně
   kalibrace v prototypu ECSS.
2. M06 dodefinování (část 1) - násobiče a prostředky jako prázdné
   vstupy s kontraktem, aby měly M07 až M10 a M15 kam zapisovat;
   prahy nebezpečnosti a činnosti později podle potřeby scénářů.
3. Preference a rozvrh (část 2) a psychika (část 5) - první
   skutečné násobiče do M06, malé a uzavřené.
4. Paměť a učení (část 3) - potřebuje kapacity z části 6 a výsledky
   činností z M06; předávání znalostí až s humanoidy.
5. Sociální vazby (část 4) - potřebuje psychiku a paměť pro
   přírůstky vztahů; skupina jako kontext pro M06.
6. Dovednosti, povolání, znalosti, jazyky (část 7) - humanoidní
   vrstva nad částmi 3, 4 a 6.
7. Historie (část 9) - může vzniknout kdykoli jako append-only
   záznam, plnou hodnotu dá až s rodokmenem a povoláními.
8. Ochočení (část 10) a chov s genetikou (část 11) - potřebují
   sociální hrany, ECSS domestikovatelnost a rozmnožování.
9. Magie (část 8) - až po rozhodnutí Jana, že a v jaké podobě
   do hry patří; do té doby jen rezervované Id.

## Otevřené otázky napříč částmi

- Kde žijí instinkty v datech a jak se váha instinktu spojí
  se spouštěči bez potřeby (drive).
- Autonomie: odvozovat pravidlem, nebo parametr validovaný proti
  kapacitám.
- Znalost diskrétní, nebo spojitá dovednost s úrovní; kde žije
  sdílená kultura skupiny.
- Kapacity paměti a cena učení tak, aby držely specializaci
  a nebrzdily pokrok; věrnost předání a šance mutace.
- Které duševní hodnoty mají genetickou korekci a jak se dědí;
  hranice mezi dědičností a výchovou.
- Detail a retence historie vs. paměti; co z obojího vidí hráč.
