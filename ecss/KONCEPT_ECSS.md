# ECSS: ucelený koncept

Stav: koncepční sjednocení k 2026-12-15. Dokument spojuje koncept ECSS
v1.0, plán prvního řezu, prototyp v Google Tabulkách, implementované
fáze 1A a 1B, anatomii a rozsahy ze starého návrhu HeroesOfLegends_V2,
koncept zbraní a boje, koncept učení a předávání znalostí a návrhy
z konverzace o univerzálním kognitivním indexu. Čte se samostatně.
Implementační podrobnosti, inventura parametrů a číslované návrhy
zůstávají v [PLAN_ECSS_REZ1.md](PLAN_ECSS_REZ1.md), tenhle dokument je
koncepční rámec nad nimi.

Umístění v `ecss/` je záměrné. ECSS je samostatná oblast vedle `geo/`
a `organismus/`, katalog vlastní oblast ECSS a Organismus ho čte přes
adaptér. Koncept proto patří k vlastníkovi dat, ne do specifikace
Organismu, a dokumenty Organismu na něj odkazují.

## 1. Co ECSS je a k čemu slouží

ECSS je katalogový a hodnoticí systém pro konfiguraci organismů.
Do převodníku se nahrají hodnoty organismu v přirozených jednotkách,
převodník je univerzálně oskóruje na škálách 0 až 1000 a výsledek se
transformuje do hodnot pro Willage nebo jiný systém přes adaptér
toho systému. Organismy se tím organicky začlení do kategorií
a hodnotových rozsahů a je vidět, kdo je na jaké škále v jakých
parametrech lepší nebo vyspělejší.

Cíl je eliminovat nelogické lapsy. Když všechny druhy projdou stejným
převodníkem, pořadí na škále určuje surová hodnota a kalibrace, ne
odhad při psaní presetu. Nový druh se zařadí sám podle svých hodnot.
Převodník dává výchozí hodnotu z logického základu a herní doladění
jsou drobnosti nad ní, uložené jako evidované odchylky.

Z ECSS může vzniknout herní systém pro humanoidy i zvířata. Současný
systém jede částečně na pravidlech Dračího doupě, která jsou
orientovaná primárně na humanoidy. Univerzální škály ECSS se proto
humanoidním stupňům nepřizpůsobují a mapování na stupně nebo jinou
herní škálu přijde až v adaptéru konkrétního systému.

ECSS není simulace. Simulaci chování, potřeb a rozhodování dělá
Organismus jako obecný model, kde konkrétní organismus určuje
konfigurace. ECSS dodává katalog druhů, škály a výchozí hodnoty,
ze kterých se konfigurace generuje.

## 2. Zásady

1. Surová hodnota není skóre. Hmotnost v kilogramech, rychlost
   v metrech za sekundu a dosah zraku v metrech zůstávají
   v přirozených jednotkách.
2. Každá dílčí metrika má vlastní normalizaci s vlastními kotvami
   a verzí modelu. Jeden univerzální vzorec pro různé veličiny
   neexistuje.
3. Skóre různých vlastností nejsou automaticky vzájemně srovnatelná.
   Síla 500 a Inteligence 500 jsou polohy na různých škálách.
4. Souhrnná vlastnost se počítá z dílčích parametrů, nepřiděluje se
   ručně.
5. Neznámá hodnota není nula. Chybějící údaj je viditelný a snižuje
   pokrytí profilu. Neaplikovatelné prostředí pohybu není nula ani
   neznámá hodnota.
6. Každá hodnota i kotva nese provenienci a stav důkazu: měřená,
   odhadnutá nebo smyšlená. Odhad se nesmí tvářit jako měření.
7. Základní profil druhu, stav jedince a kontext se drží odděleně.
   Stav jedince základní kapacitu nepřepisuje.
8. Adaptér výchozí hodnoty jen odvozuje, zdrojový profil ECSS
   nepřepisuje. Herní doladění je evidovaná odchylka nad výchozí
   hodnotou.
9. Generovaný preset je jediná cesta hodnot druhů do cílového
   systému. Ruční přepis generovaného výstupu mimo odchylky je
   zakázaný a kontrola regenerace ho odhalí.
10. Univerzální jádro ECSS nezná stupně atributů ani jinou herní
    škálu. Stupně jsou jen nezávazný náhled pro porovnání
    s pravidly.

## 3. Katalog a provenience

Katalogová entita je druhový profil: stabilní identifikátor, jméno,
typ entity, štítky a surové hodnoty dílčích metrik. Hlavní katalog
prvního řezu má 21 entit: 10 zástupců zvěře, průměrného člověka,
člověka na lidském stropu a 9 top zástupců jako referenčních
specialistů pro strop 800. Další zástupci z prototypu, skřet, elf,
kočka, pes, vydra, evropští vrcholoví predátoři a domácí zvířata,
jsou rozšíření mimo hlavní srovnání, dokud se o jejich zařazení
nerozhodne.

Každá surová hodnota nese metriku, hodnotu, jednotku, stav důkazu,
zdroj, případně metodiku, populaci, pohlaví, věk, podmínky
a nejistotu. Chybějící metrika znamená neznámou hodnotu. Nezapisuje
se nula a nevyplňuje se odhad bez označení.

Top zástupci jsou katalogové entity jako ostatní a vstupují do
transformací, kategorií, pořadí i validace. Jejich surové hodnoty
mohou ležet nad kotvou 800. Kotva je data modelu s vlastní
proveniencí, ne odhad převzatý z entity, takže změna odhadu top
zástupce neposune skóre ostatních.

Rozsahy hodnot druhu patří vedle typické hodnoty dospělého jedince,
aby z katalogu šel generovat jedinec, ne jen průměr. Index dané
hodnoty, tedy skóre dílčího parametru i souhrnné skóre vlastnosti,
určuje průměrnou hodnotu druhu. Kolem indexu katalog nese rozsah
pro míru náhodné individuality jedince, aby dva jedinci téhož druhu
nebyli totožní, ale pořád patřili k druhu a jeho kategorii. Rozsah
musí průměrnou hodnotu obsahovat a validace to hlídá. Anatomie
a rozsahy se nejdřív ladí v prototypu v Google Tabulkách, až se tam
odladí, přejdou do modelu, katalogu a kódu.

## 4. Vlastnosti a dílčí parametry

Vlastnost je skupina dílčích parametrů v přirozených jednotkách.
Dílčí parametr se normalizuje vlastními kotvami a souhrnné skóre
vlastnosti se z dílčích skóre dopočítává agregací s vahami
a pokrytím.

Schopnosti se skóre:

| Vlastnost | Dílčí parametry | Kalibrace |
| --- | --- | --- |
| Síla | horní a dolní část těla, tah, tlak, nosnost | lidská, člověk kolem 400 |
| Obratnost | změna směru, stabilita, koordinace, přesnost, reakce | lidská |
| Odolnost | doba udržení zátěže, pokles výkonu, zotavení, opakovatelnost | lidská |
| Výbušnost | akcelerace z klidu, nástup výkonu, relativní výkon, odraz | přírodní |
| Zrak | ostrost, citlivost za šera, detekce pohybu, zorné pole, dosah | přírodní |
| Sluch | citlivost, frekvenční rozsah, lokalizace, rozlišování, dosah | přírodní |
| Čich | detekční práh, rozlišování, sledování stopy, pachová paměť, dosah | přírodní |
| Inteligence | deset parametrů podle sekce 7 | lidská u humanoidů |
| Charisma a Vzhled | jen humanoidní sada, zatím odhadové metriky | lidská |

Síla skusu není metrikou Síly ani vstupem do souhrnné síly. Jako
parametr vrozené zbraně existovat může, protože tam patří mechanicky.

Tělo, výživa a část potřeb nejsou schopnosti se skóre. Jsou to
surové fyzikální hodnoty, které adaptér přebírá v přirozených
jednotkách a ECSS u nich hlídá rozsahy, poměry a pořadí. Skóre patří
schopnostem, surové hodnoty patří fyzice.

### 4.1 Pohyb v prostředích

Pohyb není jedna schopnost. Pohyb po zemi, let a plavání jsou tři
samostatné vlastnosti, každá s vlastními dílčími parametry, kotvami,
vahami, pokrytím, kategorií a pořadím. Vydra plave i chodí po zemi
a v každém prostředí jinak, sova létá vysoko a po zemi je pomalá.
Výkon v jednom prostředí se nepromítá do druhého.

Tvor, který se v prostředí nepohybuje, nemá v něm nulu ani neznámou
hodnotu. Prostředí se na něj nevztahuje, vlastnost nemá skóre,
kategorii ani pořadí a nesnižuje pokrytí. Neaplikovatelnost platí
jen pro prostředí pohybu. U ostatních vlastností se hodnota
zapisuje jako nízká, nebo jako neznámá, která pokrytí snižuje.

Prostředí pohybu se může rozšířit o plazení a vznášení jako další
samostatné vlastnosti se stejnou sémantikou, až se bude řešit plná
sada. Teleport biologický pohyb není a do ECSS nepatří.

## 5. Normalizace, kotvy a agregace

Každá dílčí metrika má definici: jednotku, směr, povolený rozsah
a normalizační kotvy jako dvojice surová hodnota a skóre. Směr říká,
zda je vyšší hodnota lepší, nebo nižší hodnota lepší. Normalizace je
kusově lineární interpolace mezi sousedními kotvami a mimo krajní
kotvy se výsledek omezí na skóre krajní kotvy.

Kalibrační konvence prvního řezu je schválená jako pracovní
konvence, ne jako biologická fakta:

| Skóre | Význam |
| ---: | --- |
| 0 | nulová nebo prakticky zanedbatelná schopnost podle metriky |
| 400 | orientační úroveň průměrného člověka u lidské kalibrace |
| 430 | souhrnná Inteligence průměrného člověka jako celkový průměr |
| 700 | extrémní strop humanoidní bytosti pro jednotlivou vlastnost |
| 800 | horní hranice běžné biologické výkonnosti, biologický specialista |
| 801 až 999 | anomální, mimořádně pozměněné nebo fantastické schopnosti |
| 1000 | absolutní teoretická hranice parametru |

Stropy 700 a 800 platí pro skóre vlastnosti. Dílčí metrika nad
kotvou je u biologického profilu povolená a normalizace ji ořízne.
Čich, sluch, zrak a výbušnost se kalibrují podle biologických
specialistů, ne automaticky podle průměrného člověka. Pracovní
kalibrace specialistů jsou slon pro Čich, gepard pro Výbušnost,
sova pro Zrak a netopýr pro Sluch. Konečný výběr specialistů je
samostatný krok.

Souhrnné skóre se počítá váženým aritmetickým průměrem dílčích
skóre. Geometrický průměr a minimum jsou povolené jen výslovnou
volbou definice vlastnosti, kde slabá složka celek omezuje.
Provizorní skóre z neúplného profilu se počítá jen ze známých
složek a vždy nese pokrytí. Minimální pokrytí plnohodnotného skóre
je 0,6.

### 5.1 Index jako průměr a rozsah individuality

Index parametru i vlastnosti je průměrná hodnota druhu, ne hodnota
každého jedince. Kolem indexu se definuje rozsah individuality:
rozptyl v bodech skóre a z něj odvozená dolní a horní mez, omezená
rozsahem škály a stropem vlastnosti, u humanoidů 700 a u běžných
biologických profilů 800. Rozptyl v bodech skóre se používá místo
procent z indexu, protože škála 0 až 1000 je společná a procento
z nízkého indexu by rozsah uměle zužovalo a z vysokého rozšiřovalo.
Rozsah se definuje pro vlastnosti a stejný princip platí pro dílčí
parametry, jejichž indexy se při generování jedince pohybují
v rozsahu své vlastnosti.

Jedinec se z rozsahu generuje deterministicky podle semene, aby
simulace zůstala opakovatelná a stejné semeno dalo téhož jedince.
Individualita není nezávislá pro každý parametr zvlášť: jedinec má
společný faktor, například celkovou zdatnost a velikost, a k němu
menší dílčí odchylky parametrů, jinak by vznikali tvorové silní
ve všem nebo slabí ve všem jen náhodou losu po parametrech.
Vygenerovaný jedinec je instance v Organismu a jeho hodnoty patří
genetice a instanci, ne katalogu druhu. Katalog nese průměr
a rozsah, jedinec nese konkrétní hodnoty.

Překryv rozsahů dvou druhů na škále sám není laps. Jedinec slabšího
druhu může být v parametru lepší než jedinec silnějšího druhu
a pořadí druhů určuje průměr, tedy index. Validace překryv počítá
a označuje až rozsah, který přesahuje strop vlastnosti, opouští
kategorii druhu o celé pásmo, nebo je tak široký, že průměr přestává
druh popisovat. Šířka rozsahu je proto data katalogu s proveniencí
jako ostatní hodnoty, ne skrytá konstanta generátoru.

Kategorie vlastnosti je pásmo skóre definované v modelu a pořadí
entit na škále je vedlejší produkt skóre. Přidání druhu nesmí měnit
kategorie ostatních, proto kategorie plynou z pásem, ne z pořadí
v katalogu. U pohybu se kategorie a pořadí počítají zvlášť pro
každé prostředí a jen mezi entitami, na které se prostředí vztahuje.

## 6. Anatomie a rozsahy

Anatomický profil entity nese velikostní třídu odvozenou z rozměrů,
rozsahy hmotnosti, délky a výšky, maximální věk a seznam částí těla
s typem, počtem a funkcí. Typy částí zahrnují hlavu, ruku, nohu,
křídlo, ocas, chapadlo, oko, ucho, ústa, dráp, ploutev a roh.
Z částí těla přirozeně plyne, čím tvor útočí, co je vitální, jaký má
úchop a co ztratí zraněním, bez speciálních případů pro každý druh.

Zranitelnosti jsou parametry druhu jako násobky podle typu
poškození s výchozí hodnotou 1. Bojový duch jako práh ochoty
bojovat a domestikovatelnost jsou druhové parametry pro rozhodování
a sociální vrstvu. V ECSS jsou to katalogová data a validace
rozsahů, mechaniku z nich dělají moduly boje, zdraví a rozhodování.

Anatomie, rozsahy, zranitelnosti, bojový duch a domestikovatelnost
jsou návrh pro fázi 1C. Ladí se nejdřív v prototypu v Google
Tabulkách a do kódu přejdou až po odladění v tabulce. Do té doby
nejsou součástí modelu implementovaných fází.

Poznámka k rozhodnutí Jana R2-18 (2026-12-15, plán řezu 2): anatomie
částí těla je v kódu řezu 2A jako pracovní odhad bez čekání na list
Anatomie a rozsahy z tabulky. Je to vědomý odklon od podmínky výše,
původní text zůstává a tabulka se s repem srovná později. Rozsahy
hmotnosti, výšky a délky v katalogu řezu 2A jsou, zranitelnosti,
bojový duch a domestikovatelnost v kódu zatím nejsou.

Poznámka k migraci N1 (2026-12-16): anatomie v katalogu přešla
z plochého seznamu částí na vnořené objekty těla s entitami uvnitř
podle plánu migrace N1 na větvi `ecss-n1-anatomie`, včetně herního
exportu podle D1 a regenerace presetů a otisků v poslední fázi
téže migrace, původní text výše zůstává.

## 7. Inteligence, autonomie a učení

Inteligence je skupina deseti dílčích parametrů: vnímání
a pozornost, paměť, učení, řešení problémů, sociální komunikace,
vztahy a sociální vazby, hloubka a abstraktní uvažování, prostorové
uvažování, plánování a používání nástrojů. Každý parametr má vlastní
metriku, kotvy, váhu a top zástupce. Vnímání a pozornost znamená
zpracování podnětů bez dosahu a citlivosti smyslů, aby se nepřekrývala
se Zrakem, Sluchem a Čichem.

Skóre 430 průměrného člověka je celkový vážený průměr souhrnné
Inteligence z deseti parametrů, ne 430 v každém parametru. Dílčí
skóre člověka se liší podle parametru. Lidský strop, trénovaný
a geniální jedinec, odpovídá stupni 18 v nezávazném náhledu
a platí pro souhrnnou Inteligenci, ne pro každý parametr zvlášť.
V katalogu ho nese entita člověk na lidském stropu jako referenční
jedinec, ne druh.

U zvířat se rozlišují samostatné stupnice dílčích schopností, protože
ty řídí chování: paměť a učení určují, co si zvíře pamatuje
a naučí, sociální komunikace a vztahy smečku a stádo, vnímání
a pozornost rychlost reakce. Souhrnná Inteligence zvířete není číslo
srovnatelné s člověkem. Souhrn slouží jen jako kategorie pro pořadí
mezi zvířaty a pro náhledový stupeň. Náhledový stupeň je u zvířat
výchozě 1 a u živočichů bez mozku 0. Obyčejná zvířata se
neškálují, vyšší stupeň je jen manuálně nastavená výjimka
s důvodem, například delfín na stupni 8. Inteligence se jako souhrn
rozlišuje u humanoidů nebo tam, kde se manuálně nastaví. Humanoidé
s nízkou Inteligencí jsou na hraně zvířecího chování.

Čtyři systémy se drží odděleně: instinkty jako vrozené vzorce druhu,
kognitivní schopnosti jako kapacity, autonomie jako rozsah
samostatného rozhodování a chování jako realizace. Komplexní
chování nemusí znamenat vysokou kognitivní komplexitu. Pavouk staví
složitou síť a včela zvládá navigaci a sociální úkoly bez
abstraktního plánování, takže složitost chování sama nezvedá stupeň
Inteligence zvířete ani nezakládá manuální výjimku.

Autonomie se popisuje sedmi úrovněmi: reaktivní chování, situační
rozhodování, zkušenostní rozhodování, adaptivní chování, plánované
chování, strategická autonomie a reflexivní autonomie. Není to
škála Inteligence ani povinná lineární škála a může se lišit mezi
jedinci druhu podle zkušeností a vývoje. Odvozuje se z kombinace
dílčích parametrů, instinktů, zkušeností a motivace, ne ze
souhrnného skóre ani z náhledového stupně.

Kapacita, znalosti, dovednosti, zkušenosti a autonomie se oddělují.
Inteligence je kapacita a nesmí automaticky přidělovat znalosti.
Katalog nese kapacitu druhu, znalosti nesou jedinec, skupina
a artefakty, dovednosti vznikají praxí a zkušenosti historií
jedince. U humanoidů neexistuje jeden atribut Inteligence zvyšující
všechno. Herní důsledky se odvozují z dílčích parametrů podle
oblastí, paměť na kapacitu znalostí, učení na rychlost dovedností,
plánování na délku plánů, sociální parametry na vyjednávání
a používání nástrojů na práci s nástroji. Odvození patří do
adaptéru a herního systému, ne do univerzálního jádra.

Výkon má tři vrstvy: základní kapacity druhu z katalogu, rozvinuté
schopnosti jedince podle věku, zkušeností a učení a aktuálně
dostupný výkon ovlivněný únavou, stresem a zdravím. Katalog nese
jen první vrstvu. Rozvinutá vrstva patří genetice, instanci
a učení, aktuální výkon stavům jedince.

Podrobnosti učení a předávání znalostí, nositelé, kanály, věrnost
a specializace jsou v konceptu
[../organismus/navrhy/koncept-uceni-a-predavani-znalosti.md](../organismus/navrhy/koncept-uceni-a-predavani-znalosti.md).

## 8. Zbraně: vrozené a nástroje

Zbraně mají dvě základní skupiny a navzájem se nevylučují.

Vrozené zbraně jsou součást těla, odvozené z anatomického profilu:
drápy, zuby a čelisti, zobák, rohy a parohy, kopyta, ocas, jedové
žlázy a žihadlo, chapadla. Každá je vázaná na část těla a zranění
části ji omezuje. Tvor je má vždy a v boji jsou výchozí zbraň, když
žádný nástroj nedrží. Vrozená obrana, kůže, srst a krunýř, se řídí
stejným dělením.

Zbraně jako nástroje jsou předměty mimo tělo: nůž, meč, kopí,
sekera, luk a šípy, prak, hůl, štít a zbroj jako obranné nástroje.
Patří do inventáře a světa, dají se vyrobit, najít, ztratit, zlomit
a předat. Ztráta nástroje vrací tvora na vrozené zbraně, ne do
bezbrannosti.

Použitelnost nástroje se určuje porovnáním požadavků předmětu
s profilem tvora, ne seznamem povolených druhů. Nástroj deklaruje
jako data typ úchopu, počet částí těla, minimální velikost a sílu,
práh používání nástrojů a typ dovednosti. Tvor přináší úchop
z anatomie, počet volných částí, velikost a Sílu, dílčí parametry
používání nástrojů a řešení problémů, naučenou dovednost a znalosti.
Nový druh z katalogu tím získá použitelné nástroje sám podle svých
parametrů a nový nástroj se zařadí podle požadavků bez úpravy kódu
druhů. Je to stejný princip proti lapsům jako u převodníku.

Podrobnosti a návrhy k rozhodnutí jsou v konceptu
[../organismus/navrhy/koncept-zbrane-a-boj.md](../organismus/navrhy/koncept-zbrane-a-boj.md).

## 9. Adaptér, odchylky a generování

Tok dat:

```text
surové hodnoty entity s proveniencí
  -> normalizace dílčích metrik na skóre 0 až 1000
  -> agregace do souhrnných vlastností a kategorií
  -> adaptér do výchozích hodnot cílového systému
  -> evidované herní odchylky nad výchozími hodnotami
  -> generovaný preset cílového systému a přehled škál
  -> nezávazný náhled stupňů pro porovnání s pravidly
```

Adaptér vybírá vlastnosti potřebné cílovým systémem, převádí
jednotky a rozsahy a mapuje skóre nebo surové hodnoty na interní
parametry. U rychlostí, dosahů, rozměrů a výživy bere výchozí
hodnotu ze surové hodnoty a skóre slouží ke kategorii a srovnání.
Adaptér je verzovaný a oddělený od katalogových dat. Zdrojový profil
ECSS nepřepisuje.

Stupně atributů jsou v adaptéru jen nezávazná hrubá kategorizace
a orientační náhled pro porovnání s hodnotami z pravidel Dračího
doupě, vždy vedle univerzálního skóre a s označením náhledu.
Závazné mapování na stupně nebo jinou škálu rozhodne až konkrétní
herní systém.

Herní doladění se ukládá jako evidovaná odchylka nad výchozí
hodnotou: entita, cílový parametr, druh odchylky, hodnota, povinný
důvod, autor, datum a otisk základu. Odchylka se přepočítá na nový
základ, když se změní katalog, model nebo adaptér. Když se základ
posune natolik, že důvod nemusí platit, validace ji označí jako
zastaralou k přezkoumání. Malá odchylka je běžné doladění, odchylka
mimo kategorii nebo přes jiný druh na škále je vědomé rozhodnutí
a validace ji označí.

Generování presetů a přehledu škál je deterministické a kontrola
regenerace odhalí ruční přepis. Generovaný výstup nese verze modelu,
katalogu a adaptéru a otisk vstupů. Skóre bez verze modelu
a pokrytí se nepublikuje jako plnohodnotné.

Validace proti lapsům hlídá jednotky, rozsahy, provenienci,
monotónnost kotev, váhy, stropy vlastností, pořadí rychlostí
v každém prostředí pohybu, shodu hodnot se štítky prostředí, poměry
výživy, bezpečnou vzdálenost útěku vůči dosahu zraku a odchylky
mimo kategorie a pořadí. Chyba zastaví generování, varování se
zapíše do přehledu.

## 10. Vazba na Organismus

Organismus je obecný model modulů M01 až M20 a konkrétní organismus
určuje konfigurace. ECSS je zdroj katalogu druhů a výchozích hodnot
pro konfiguraci, ne další modul simulace. Směr závislostí je
jednosměrný: jádro ECSS nezná Organismus, adaptér zná obojí
a Organismus nezná ECSS. Veřejný povrch Organismu se prvním řezem
nemění a presety se generují do testovacího projektu nebo jako
vnitřní typy.

Vazby podle modulů:

- M01 identita: identifikátor, jméno, štítky a délka života
  z katalogu. Nebezpečnost, vzácnost a potravní hladina jsou
  průchozí nastavení, ne schopnosti se skóre.
- M02 tělo a atributy: rozměry, rozsahy, velikostní třída
  a anatomický profil jako surové hodnoty. Atributy ve stupních
  jsou jen náhled.
- M03 potřeby a výživa: časy hladu a žízně, denní energie a voda,
  kapacita žaludku, rezerva a průtoky jako surové hodnoty
  a poměrové kontroly.
- M04 vnímání: dosahy zraku, sluchu a čichu a zorné pole jako surové
  metriky, skóre smyslů ke kategorii a srovnání.
- M05 pohyb: pozemní rychlosti jako surové metriky, let a plavání
  jako surové hodnoty a skóre, dokud modul nemá způsoby pohybu pro
  další prostředí. Pohyblivost jako náhled jen z pozemního pohybu.
- M06 rozhodování a činnosti: konfigurace chování se negeneruje
  celá. ECSS validuje parametry s logickým základem v druhu,
  například bezpečnou vzdálenost útěku, a dodává vstupy z autonomie
  a bojového ducha, až budou rozhodnuté.
- M07 až M10 preference, paměť, sociální vazby a psychika: vstupy
  z dílčích parametrů Inteligence, vztahů a autonomie, až moduly
  vzniknou.
- M11 boj a M12 zdraví: vrozené zbraně a úchop z anatomie, nástroje
  jako předměty, zranitelnosti jako násobky, zranění částí těla.
  Zástupný boj řezu 6 M06 je doporučující a odložený, skutečný boj
  se navrhne nad anatomií a zbraněmi jako sladění plánu řezu 6
  s tehdejším kódem.
- M13 až M20 rozmnožování, kořist, lidské schopnosti, magie,
  inventář, historie, ochočení a chov: katalogová data druhu jako
  vstupy, například domestikovatelnost pro ochočení a chov, dovednosti
  s nástroji pro lidské schopnosti a nástroje pro inventář.

Inventura již definovaných parametrů Organismu s mapováním na
vlastnosti a metriky ECSS je v plánu prvního řezu. Parametry bez
logického základu v druhu, například ladění rozhodování, ECSS
negeneruje a případná úprava jde přes odchylky.

## 11. Stav, rozhodnutí a návrhy

### 11.1 Rozhodnuté

Rozhodnutí Jana, závazná pro další práci:

- ECSS je samostatný projekt ve vlastní složce `ecss/` a převodník
  jako výchozí hodnota s evidovanými odchylkami nad ní.
- Univerzální jádro bez závazného mapování na stupně, stupně jen
  nezávazný náhled pro porovnání s pravidly.
- Kotvy 400, 700 a 800, anomálie 801 až 999 a 1000 jako absolutní
  teoretická hranice, jako pracovní konvence prvního řezu.
- Vážený průměr jako výchozí agregace a minimální pokrytí 0,6.
- Pohyb po zemi, let a plavání jako samostatné vlastnosti
  a neaplikovatelné prostředí není nula.
- Inteligence v deseti dílčích parametrech, souhrn člověka 430 jako
  celkový průměr a lidský strop stupeň 18.
- Inteligence zvířete výchozě stupeň 1, bez mozku 0, vyšší jen
  manuální výjimkou. Škálování obyčejných zvířat neplatí.
- Hlavní katalog 21 entit včetně top zástupců a člověka na lidském
  stropu, presety bez změny veřejného povrchu Organismu.
- Anatomie a rozsahy těla nejdřív v tabulce, až se odladí, tak do
  kódu. Rozsahy individuality kolem indexu jsou na Janův pokyn už
  v kódu 1A jako pracovní provedení, šířky a tvar rozdělení jsou
  pracovní hodnoty.
- Index hodnoty určuje průměrnou hodnotu druhu a kolem indexu se
  definují rozsahy pro míru náhodné individuality jedince.
- Zbraně vrozené a nástroje se nevylučují a musí jít určit, co smí
  tvor jako nástroj používat. Způsob určení, porovnání požadavků
  nástroje s profilem tvora, je zatím jen doporučení ZBR-02 v konceptu
  zbraní, ne rozhodnutí.

### 11.2 Implementované

Fáze 1A, jádro převodníku s pěti vlastnostmi a pěti entitami,
a fáze 1B, adaptér, odchylky a generátor, jsou implementované
v C# po průběžném auditu po 1A. Kalibrace hodnot a kotev zůstává
pracovní a nedoladěná a prototyp v Google Tabulkách není zdroj
pravdy. Čísla z prototypu se přebírají až po ověření jeho vzorců.

Známé lapsy k rozhodnutí trvají: kapacita žaludku menší než denní
energie u části entit a bezpečná vzdálenost útěku menší než dosah
zraku, což je nesoulad herních poloměrů vnímání a biologické škály.
Validace je označuje, rozhodnutí o hodnotách je Janovo.

### 11.3 Návrhy a odklady

Návrhy k rozhodnutí jsou číslované v plánu prvního řezu jako E1
a v konceptu zbraní jako ZBR. Patří sem mimo jiné elf 500, vyloučení
síly skusu jako formální rozhodnutí, pásma kategorií, meze odchylek,
průchozí parametry, top zástupce pozemní Obratnosti, vyjmenování
plavců, anatomie a rozsahy pro 1C, tvar rozsahu kolem indexu
a generování jedince z rozsahu, provedení Inteligence zvířat
v kódu po odladění v tabulce a návrhy na autonomii a oddělení
systémů.

Odložené je závazné mapování na herní škálu a herní systém z ECSS,
klasifikace původu, podobnost a hybridy, stav jedince a kontext jako
součást katalogu, editor katalogu a napojení na Godot a server.
Kategorie a škály dává převodník jako vedlejší produkt skóre,
klasifikace nad nimi přijde až s potřebou, která ji obhájí.

## 12. Zhodnocení změn při sjednocení

Sjednocení prošlo koncept ECSS v1.0, plán prvního řezu, prototyp,
implementované fáze, starý návrh HeroesOfLegends_V2, koncept zbraní,
koncept učení a návrhy z konverzace o kognitivním indexu. Výsledek:

Zachováno jako užitečné:

- Převodník, katalog s proveniencí, normalizace po metrikách,
  agregace s pokrytím a validace lapsů z konceptu ECSS. Je to jádro,
  na kterém stojí implementované fáze.
- Kotvy 400, 700 a 800 a přírodní kalibrace smyslů a výbušnosti
  jako pracovní konvence. Bez stropů kategorie ztrácejí význam.
- Rozdělení pohybu podle prostředí a neaplikovatelné prostředí.
  Odstraňuje laps rychlosti letu v pozemních metrikách.
- Deset dílčích parametrů Inteligence a samostatné stupnice zvířat.
  Souhrnné číslo zvířete srovnatelné s člověkem se nepoužívá.
- Anatomie, rozsahy, zranitelnosti, bojový duch
  a domestikovatelnost ze starého návrhu. Jsou to místa, kde byl
  ECSS tenký a kde boj a zdraví potřebují data druhu.
- Dvě skupiny zbraní a použitelnost z požadavků. Nový druh
  i nástroj se zařadí bez ručních seznamů.
- Oddělení instinktů, schopností, autonomie a chování a oddělení
  kapacity, znalostí, dovedností a zkušeností. Brání tomu, aby
  jedno číslo řídilo chování, bonusy i znalosti.
- Odchylky nad výchozí hodnotou a generování jako jediná cesta.
  Bez nich se lapsy vrátí přes doladění a ruční přepisy.

Vyřazeno nebo odloženo:

- Jedna vlastnost Pohyb z konceptu ECSS. Nahrazená třemi
  vlastnostmi podle prostředí, koncept v tomhle bodě zastaral.
- Jeden kognitivní index a škálování obyčejných zvířat. Nahrazené
  deseti parametry, samostatnými stupnicemi a výchozím stupněm 1.
- Stupně atributů jako součást jádra a generování celých konfigurací
  chování z katalogu. Stupně jsou náhled a chování je ladění mimo
  katalog.
- Ploché statistiky, generování kostkami, přesvědčení, poklad
  a spawn ze starého návrhu. Nemají surové hodnoty ani normalizaci
  a míchají biologii, lore a svět do jedné entity.
- Klasifikace původu, podobnost, hybridy, stav jedince a kontext
  v katalogu. Zůstávají návrh pro pozdější krok, první řez z nich
  bere jen kategorie a pořadí ze škál.
- Čísla z konverzace o kognitivním indexu a z prototypu jako hotová
  kalibrace. Byla ilustrační, respektive pracovní, a přebírají se až
  po ověření a odladění.

Rozpory a nedodělky, které sjednocení pojmenovává, ale nerozhoduje:

- Koncept ECSS říká, že strop 800 platí pro konkrétní parametr,
  plán prvního řezu ho drží pro skóre vlastnosti a dílčí metriku nad
  kotvou povoluje s oříznutím. Platí plán jako novější rozhodnutí,
  koncept je v tomhle bodě překonaný.
- Prototyp v Tabulkách není sladěný s plánem ve všech bodech,
  například člověk na lidském stropu a skutečné hodnoty top zástupců
  v něm chyběly a kalibrace není doladěná. Prototyp je nástroj
  ladění, ne zdroj pravdy.
- Kód 1B z rozhodnutí o Inteligenci zvířat promítá jen náhled:
  ne-humanoid má náhledový stupeň 1 a entita se štítkem `bez_mozku`
  stupeň 0 (Q4 a Q6). Manuální výjimky, režim Inteligence entity
  a anatomie s rozsahy těla v kódu nejsou, pořadí je nejdřív
  tabulka, potom kód. Rozsahy individuality kolem indexu jsou
  v kódu 1A jako pracovní provedení.
- Člověk na lidském stropu je referenční jedinec zapsaný jako
  katalogová entita vedle druhů. Ostatní vlastnosti mimo Inteligenci
  má zatím jako předpoklad průměrného člověka a preset pro něj
  nevzniká.
- Obratnost nemá top zástupce pozemní kalibrace a plavci hlavního
  katalogu nejsou vyjmenovaní. Obojí patří před fázi 1C.

## 13. Pořadí další práce

1. Doladit kalibraci v prototypu v Google Tabulkách, včetně lapsů
   výživy a bezpečné vzdálenosti, a ověřit vzorce prototypu před
   převzetím čísel.
2. Rozhodnout návrhy, které blokují fázi 1C, zejména top zástupce
   pozemní Obratnosti, plavce hlavního katalogu a provedení
   Inteligence zvířat v kódu.
3. Fáze 1C: plná sada vlastností, hlavní katalog 21 entit, anatomie
   a rozsahy po odladění v tabulce a srovnání generovaných presetů
   s dnešními pracovními hodnotami.
4. Přepnutí testů Organismu na generované presety jako samostatné
   rozhodnutí po srovnání v 1C.
5. Skutečný boj a zbraně nad anatomií jako sladění plánu řezu 6 M06
   s tehdejším kódem, ne jako další zástupná vrstva.
6. Závazná herní škála a herní systém z ECSS jako samostatný bod po
   prvním řezu.

## 14. Dokumenty

- [PLAN_ECSS_REZ1.md](PLAN_ECSS_REZ1.md): plán prvního řezu,
  inventura parametrů, fázování a číslované návrhy E1.
- [README.md](README.md): index oblasti ECSS a stav.
- [../organismus/navrhy/koncept-zbrane-a-boj.md](../organismus/navrhy/koncept-zbrane-a-boj.md):
  zbraně vrozené a nástroje, použitelnost z požadavků a návrhy ZBR.
- [../organismus/navrhy/koncept-uceni-a-predavani-znalosti.md](../organismus/navrhy/koncept-uceni-a-predavani-znalosti.md):
  učení, předávání znalostí, specializace a autonomie.
- Koncept ECSS v1.0 od GPT je východisko, ne zdroj pravdy. Kde se
  s tímhle dokumentem nebo plánem rozchází, platí novější rozhodnutí
  zapsaná v plánu.
