# Koncept: učení a předávání znalostí

Debata Jana a Utalaga, 12. 12. 2026 (noc, během schvalování řezu 1 M06).
Stav: koncept k debatě, nic z toho není rozhodnuté v repu ani ve specifikaci.
Východisko: až přijdou humanoidi, přibude velké množství možností záměru,
sympatií a vztahů. Na to patří rozhodovací a učící algoritmus jako vrstva
nad modulárním modelem organismu.

Organismus je stále obecný model, příklady v tomto konceptu (vlk, jelen,
humanoid, kovář) jsou jen promítnutí do něj. Konkrétní organismus určí
konfigurace: sestava modulů, potřeby, činnosti, parametry a presety.
Koncept proto popisuje mechanismy obecného modelu, ne vlastnosti
jednotlivých druhů. (Jan, 12. 12. 2026)

Ucelený koncepční rámec ECSS, Inteligence a autonomie je v
`ecss/KONCEPT_ECSS.md` sekce 7, tenhle dokument drží podrobnosti
učení a předávání znalostí.

## 1. Co humanoidi přidají

Tři druhy složitosti, každý chce jiný algoritmus:

1. Výbuch záměrů. Vlk má katalog o pěti činnostech, humanoid záměry
   odvozené z předmětů, míst a rolí. Kandidáti se negenerují z pevného
   seznamu, ale skládají z potřeby, dostupného prostředku a vnímané
   příležitosti (koncept potřeb a prostředků to předjímal). Utilita
   škáluje lineárně s počtem kandidátů, prasknout může generování:
   kombinací je moc, bude potřeba filtrovat podle relevance a kontextu.
2. Sympatie a vztahy. Nový mechanismus nepotřebují: sympatie je hodnota
   vztahu v M09, která vstupuje do skóre sociálního záměru stejně jako
   hlad do skóre lovu. Přibude vstup, rozhodování zůstává.
3. Plány a učení. Utilita jednoho kroku neumí řetěz „potřebuju nástroj,
   na nástroj železo, pro železo k dolu". Na to patří plánovací vrstva
   nad M06 (zpětné řetězení od cíle přes prostředky), která M06 dodává
   záměry po krocích. A pevné váhy nezachytí zkušenost konkrétního
   jedince.

## 2. Učení hodnot záměrů

- Po dokončení činnosti se porovná očekávaný přínos se skutečným a
  hodnota záměru se posune (bandit / TD update).
- Opakovaný úspěch vytvoří návyk, opakované selhání záměr utlumí.
- Sympatie se učí stejně, jen z událostí: dar, pomoc a urážka posouvají
  hodnotu vztahu.
- Vše deterministické, každý update je záznam v logu, rozhodnutí dál jde
  vysvětlit z DecisionTrace.

Učení se navrhuje jako vrstva nad M06 s vlastním kontraktem: čte výsledky
činností a události, zapisuje úpravy vah, návyků a vztahů. Rozhraní,
které potřebuje (výsledek činnosti, proud událostí), řezy 1 až 6 už
připravují, takže rozhodnutí může počkat na humanoidy.

Naučené komponenty mají místo i jinde, vždy uvnitř kontraktů modulů:

- Offline ladění parametrů: evoluční optimalizace vah utility, prahů a
  cen nad scénáři SCN.01 až SCN.12. Runtime zůstává pravidlová a
  vysvětlitelná, čísla najde stroj.
- Heuristiky uvnitř modulu za stejným rozhraním (např. politika hledání
  kořisti, pozicování při plížení), naučené offline, destilované do malé
  sítě, deterministická inference. Rozhraní modulů jsou zásuvky.
- Osobnost a variace řeší genetika a parametry.
- SLM patří k humanoidnímu dialogu, tedy do vrstvy nad organismem.

## 3. Předávání znalostí

Bez předávání je strop civilizace to, co stihne jeden život, a simulace
skončí v době kamenné. Akumulace znalostí dělá z učení pokrok.

Napojení na model: v konceptu potřeb a prostředků je znalost jeden ze
čtyř prostředků (znalost, předmět, materiál, práce). Recept nebo technika
odemyká činnost, nebo snižuje její cenu. Bez znalosti záměr buď
nevznikne, nebo je tak drahý, že ho utilita nevybere.

### Nositelé znalosti

- Jedinec: dovednost v paměti (M08).
- Skupina: sdílená kultura.
- Artefakt: znalost mimo tělo (kniha, vzorový nástroj, stavba). Přežije
  smrt nositele a odpojuje znalost od paměti jedince. Písmo je
  technologie, která násobí kapacitu předávání, ne dekorace.

### Kanály předávání

- Pozorování: kdo vidí činnost, má šanci ji převzít. Zvládnou i zvířata,
  mládě učící se lov pozorováním už v modelu je jako spouštěč.
- Učení: záměr učit se a učit. Stojí čas obou stran, váže se na
  sympatie (učíš toho, koho máš rád).
- Artefakt: přečíst a okopírovat. Pomalé, ale věrné.

### Věrnost, mutace, zapomínání

- Předání není dokonalé: malá šance na vylepšení při kopírování je motor
  inovace, jinak svět zamrzne v prvním nalezeném řešení.
- Smrt posledního nositele bez artefaktu je motor ztráty. Technologie
  vznikají, šíří se a zanikají, z toho vzniká historie.
- Brzdy proti příliš rychlému pokroku: cena učení, kapacita paměti,
  složitější znalosti vyžadují jazyk, později písmo.

## 4. Obecný základ a specializace

Každý nemusí umět vše (Jan, 12. 12. 2026). Dvě vrstvy znalostí:

- Obecný základ umí každý: oheň, sběr, voda, základní přístřeší,
  orientace. Předává se výchovou a pozorováním, skoro zadarmo. V datech
  součást presetu humanoida, ne učení od nuly pro každého jedince.
- Specializace je hluboká znalost jednoho řemesla: kovář, tesař,
  zemědělec. Předává se učením u mistra, trvá dlouho, váže se na vztah.
  Kapacita paměti a času nutí jedince vybrat si. Tři brzdy drží
  specializaci při životě: omezená kapacita, cena učení, zapomínání
  nepoužívaného.

Důsledky, které se nemusí programovat zvlášť:

- Učednictví jako sociální vazba: mistr si vybírá učně podle sympatií a
  schopností, učeň platí prací. Vazba mistr-učeň přežije do další
  generace.
- Zranitelnost skupiny: smrt jediného kováře bez učně znamená ztrátu
  kovu, dokud znalost nepřijde odjinud nebo ji někdo znovu neobjeví.
- Poptávka řídí nabídku: moc kovářů a málo zemědělců zdraží jídlo,
  utilita zemědělství stoupne a další generace se učí spíš to.
  Rovnováha profesí je důsledek cen a potřeb, ne tabulka.
- Dělba práce není naprogramovaná role, ale důsledek předávání a směny
  přes sympatie a obchod.

## 5. Typované vazby (M09)

Dědičné řemeslo je stále vztah učeň-mistr, jen s další vztahovou vrstvou
(Jan, 12. 12. 2026). Vazby proto nemají být jedno číslo sympatie, ale
typované vrstvy nad stejnou dvojicí osob:

- Učednická vazba otevírá kanál učení: co se předává, jak rychle, s
  jakou věrností.
- Příbuzenská vazba přidává dřívější start, přístup k rodinným
  artefaktům a receptům, dědictví dílny a nářadí, ale i očekávání a
  tlak. Dítě kováře se kovářem stát může, ale i musí, i když by radši
  lovilo. Z napětí vznikají příběhy.
- Sympatie dál řídí pomoc a obchod, nezávisle na řemesle.
- Příslušnost ke skupině nese soudržnost a normy.

Každá vrstva vstupuje do jiného systému: sympatie do utility sociálních
záměrů, učednictví do učení, příbuzenství do péče a dědictví, skupina do
soudržnosti. Stejný pár lidí může mít silnou příbuzenskou vazbu a
zápornou sympatii.

## 6. Fázování

- Zvířata: jen pozorování (mládě u matky, lov jako učení už v modelu je).
- Humanoidi: učení hodnot záměrů, sympatie z událostí, učednictví,
  specializace.
- Později: artefakty, jazyk a písmo jako technologie uvnitř světa,
  plánovací vrstva nad M06.
- Offline: evoluční ladění parametrů nad scénáři, nezávisle na runtime.

## 7. Specializace jako herní mechanika

Pro specializace se pak přidá herní mechanika (Jan, 12. 12. 2026).
Simulační vrstva (předávání znalostí, učednictví, kapacita) běží pod
povrchem, herní mechanika je to, co z ní hráč vidí a používá: volba a
rozvoj profese, kvalita výrobků podle úrovně dovednosti, služby a ceny
specialistů, reputace. Mechanika se navrhne až s humanoidy, koncept ji
jen předjímá, aby simulační data měla kam růst.

## 8. Kapacita, znalosti, dovednosti, zkušenosti a autonomie

Doplnění z konverzace o UCI (Universal Cognitive Index), kterou Jan
sdílel 15. 12. 2026. Čísla v konverzaci byla ilustrační, ne
naměřená, nic se z ní nepřebírá jako hodnota. Návrhy k rozhodnutí
jsou vedené v plánu ECSS jako E1-29 až E1-33, tady je jen vazba na
učení a znalosti, bez duplikace celého textu.

Čtyři systémy se drží odděleně: instinkty jako vrozené vzorce
druhu, kognitivní schopnosti jako kapacity, autonomie jako rozsah
samostatného rozhodování a chování jako realizace v M06. Komplexní
chování nemusí znamenat vysokou kognitivní komplexitu, pavouk
a včela zvládají složité vzorce bez abstraktního plánování, takže
složitost chování sama není důkaz Inteligence ani znalosti.

Stejně se odděluje kapacita, znalosti, dovednosti, zkušenosti
a autonomie. Inteligence je kapacita a nesmí automaticky
přidělovat znalosti: dílčí parametry Inteligence v ECSS, například
paměť, učení a používání nástrojů, určují, jak rychle a zda vůbec
se znalost osvojí a udrží, ne že ji tvor má. Znalosti dál nesou
jedinec, skupina a artefakt podle sekce 3, dovednosti vznikají
praxí a zkušenosti historií jedince. Učení hodnot záměrů ze sekce
2 tak pracuje se zkušeností konkrétního jedince, ne s kapacitou
druhu, a předávání znalostí ze sekce 3 kapacitu předpokládá, ale
nenahrazuje.

Autonomie se navrhuje popisovat sedmi úrovněmi od reaktivního
chování přes situační, zkušenostní a adaptivní rozhodování
a plánované a strategické chování po reflexivní autonomii. Není to
škála Inteligence ani povinná lineární škála a může se lišit mezi
jedinci druhu podle zkušeností a vývoje. Pro učení z toho plyne, že
rozsah autonomního chování zvířete určuje kombinace instinktů,
dílčích schopností a zkušeností, ne souhrnný stupeň Inteligence,
který je u zvířat výchozě 1 a vyšší jen manuální výjimkou podle
plánu ECSS. U humanoidů se herní důsledky odvozují z dílčích
oblastí, ne z jednoho atributu, a výkon má tři vrstvy: základní
kapacity druhu z katalogu ECSS, rozvinuté schopnosti jedince podle
věku, zkušeností a učení a aktuálně dostupný výkon ovlivněný
únavou, stresem a zdravím. Stav jedince základní kapacitu
nepřepisuje.

## 9. Otevřené otázky

1. Znalost diskrétní (umí/neumí recept), nebo spojitá dovednost s
   úrovní, kde předání přenáší část úrovně a praxe ji dorovnává?
2. Specializace vzniká sama z učení, kapacity a poptávky, nebo ji určuje
   role přidělená skupinou? (Dědičné řemeslo je podle Jana obojí:
   učednictví plus příbuzenská vrstva, viz sekce 5.)
3. Kapacita paměti jedince a cena učení: jaké hodnoty drží specializaci,
   ale nebrzdí pokrok do kamenné doby?
4. Jak se měří věrnost předání a šance mutace, aby inovace nebyla ani
   vzácná, ani samozřejmá?
5. Kde žije sdílená kultura skupiny v datech, aby nebyla další
   univerzální modul proti zásadám specifikace?
6. Autonomie podle E1-30: odvozuje se z dílčích parametrů, instinktů
   a zkušeností pravidlem, nebo je to parametr konfigurace druhu
   a jedince, který se jen validuje proti kapacitám?
7. Kde žijí instinkty jako vrozené vzorce v datech, aby se
   nezaměňovaly se znalostmi ani s naučenými návyky ze sekce 2?
