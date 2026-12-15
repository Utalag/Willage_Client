# Studie: využití uceleného konceptu ECSS v Organismu

Stav: studie a návrh k 2026-12-15, na Janův pokyn po zapracování
rozsahů kolem indexu do kódu fáze 1A, doplněná podle Janova upřesnění
o konkrétní návrhy, co z převodníku přidat do Organismu. Studie nic
neimplementuje. Sekce 2 je hlavní výstup: seřazený seznam rozšíření
Organismu, která by se tam hodila, u každého cílový modul, přínos,
předpoklady, pořadí a velikost práce a bod k rozhodnutí. Další sekce
popisují tok dat, co už fáze 1A a 1B umí, co chybí, pořadí kroků
a rizika. Číslované návrhy zůstávají v
[PLAN_ECSS_REZ1.md](PLAN_ECSS_REZ1.md) jako E1 a v konceptu zbraní jako
ZBR, studie je shrnuje bez nového číslování.

Umístění v `ecss/` je záměrné stejně jako u uceleného konceptu.
Katalog vlastní oblast ECSS a Organismus ho čte přes adaptér, studie
proto patří k vlastníkovi dat a dokumenty Organismu na ni odkazují.

## 1. Východisko

Organismus je obecný model modulů M01 až M20 a konkrétní organismus
určuje konfigurace. ECSS není další modul simulace. Je to katalog
druhů, škály a převodník, ze kterého se konfigurace generuje.
Směr závislostí je jednosměrný: jádro ECSS nezná Organismus, adaptér
zná obojí a Organismus nezná ECSS. Veřejný povrch Organismu se
prvním řezem nemění a presety se generují do testovacího projektu
nebo jako vnitřní typy.

Dnešní stav v kódu:

- Fáze 1A: jádro převodníku v `cs/Willage.Ecss`, model a katalog
  pěti entit jako JSON data, vlastnosti Síla, Pohyb po zemi,
  Odolnost, Inteligence s deseti dílčími parametry a Čich,
  normalizace mezi kotvami, agregace s pokrytím, kategorie, pořadí
  a validace lapsů.
- Rozsahy kolem indexu podle E1-34 až E1-36 jsou v kódu 1A jako
  pracovní provedení: index je průměr druhu, rozptyl v bodech skóre
  u vlastnosti s přepisem u metriky a entity dává rozsah
  individuality omezený škálou a stropy 700 a 800, skóre vlastnosti
  nad stropem se ořízne na strop s příznakem (`WasCeilingClipped`)
  a chybou je jen mimo biologické referenční specialisty a anomálie,
  humanoid nad 700 je vždy chyba, rozsah se počítá z indexu ořezaného
  na strop, jedinec se generuje deterministicky podle semene se společným faktorem
  a validace překryv rozsahů počítá a varuje u stropu, kategorie
  a přílišné šířky. Šířky rozptylů, trojúhelníkový tvar rozdělení
  a práh příliš širokého rozsahu jsou pracovní odhady.
- Fáze 1B: adaptér v `cs/Willage.Ecss.Willage`, evidované odchylky,
  generátor presetů do testovacího projektu a přehledu škál,
  nezávazný náhled stupňů. Náhled Inteligence dává ne-humanoidům
  stupeň 1 bez výjimky a stupeň 0 jen entitě se štítkem bez mozku,
  jinak se ořízne na 1 až 32, presety v testech mají zvířata na
  stupni 1 a člověka na 12. Adaptér a generátor nesou i rozsahy
  vlastností, přehled je ukazuje vedle indexu a otisk vstupů
  rozptyly zahrnuje.
- Testy ECSS a Organismu procházejí vlastním během. Kalibrace hodnot,
  kotev a rozptylů zůstává pracovní a nedoladěná a prototyp
  v Google Tabulkách není zdroj pravdy.

Hlavní katalog 21 entit, plná sada vlastností, anatomie a rozsahy
těla, zbytek provedení Inteligence zvířat v kódu, tedy manuální
výjimky podle E1-28, a srovnání generovaných
presetů s dnešními pracovními hodnotami patří do fáze 1C a čekají
na Janův pokyn.

## 2. Co konkrétně přidat do Organismu z převodníku

Původní podoba studie popisovala obecnou vazbu a tok dat, ale neříkala
dost konkrétně, co se má v Organismu změnit. Tato sekce to doplňuje.
Návrhy jsou seřazené podle přínosu pro Organismus, ne podle pořadí
implementace. Velikost práce je hrubý odhad S malá, M střední, L velká
a vždy znamená samostatný krok se zelenými testy, ne jeden velký zásah.
Společné pravidlo pro všechny návrhy: Organismus nedostane závislost
na ECSS. Převodník dodá data a výchozí hodnoty přes adaptér a generovaný
preset, Organismus dál pracuje s vlastními typy `Species*` a konfigurací
modulů. Skóre ECSS se nestane runtime bonusem v simulaci.

| Pořadí | Rozšíření Organismu | Kam | Přínos | Velikost |
| --- | --- | --- | --- | --- |
| 1 | Plné generované presety druhů místo ručních hodnot | M01 až M05, `OrganismDefinition` | jeden zdroj pravdy, nový druh bez ručního přepisu | M až L |
| 2 | Generování jedince z indexu a rozsahů do instance a genetiky | M01, M02, později M13 a M20 | jedinci téhož druhu nejsou totožní, populace drží průměr druhu | M |
| 3 | Validace lapsů při konfiguraci druhu | generování presetu, testy, M03 až M06 | nelogický druh se pozná při vzniku, ne až v simulaci | S až M |
| 4 | Evidované odchylky jako jediný způsob ručního doladění | adaptér, preset, přehled škál | herní doladění bez rozbití logického základu | S |
| 5 | Anatomie částí těla | M02, podklad pro M11 a M12 | čím tvor útočí, co je vitální, co ztratí zraněním | L |
| 6 | Pohyb v prostředích: let a plavání | M05, návazně M06 | sova, netopýr a vydra se pohybují svým prostředím | L |
| 7 | Dílčí parametry Inteligence a autonomie jako vstupy rozhodování | M06, později M08 a M10 | druhy se liší chováním, ne jen potřebami | M až L |
| 8 | Vrozené zbraně a použitelnost nástrojů z požadavků | M02, M11, M15, M17 | boj a nástroje bez seznamů povolených druhů | L |
| 9 | Zranitelnosti a bojový duch | M06, M11, M12 | prahy boje a útěku z dat druhu, ne z ladění | M |
| 10 | Domestikovatelnost a sociální parametry | M09, M19, M20 | ochočení, chov a sociální chování z profilu druhu | M až L |
| 11 | Kategorie, pořadí a potravní vztahy jako vstupy ekologie | M01, M14 | kořist, nebezpečnost a výskyt ověřené proti katalogu | M |
| 12 | Provenience, verze a otisk vstupu v hlavičce presetu a v debug výstupu | preset, debug harness | opakovatelnost a dohledatelnost původu hodnot | S |

### 2.1 Plné generované presety druhů místo ručních hodnot

Co přidat: adaptér a generátor rozšířit z dnešního úzkého presetu
(rychlosti po zemi, dosah čichu, náhled stupňů a rozsahy vlastností
v `EcssGeneratedPresets`) na úplný preset druhu, ze kterého se sestaví
`OrganismDefinition.Load` včetně `SpeciesIdentity`, `SpeciesAnatomy`,
`SpeciesNeeds`, `SpeciesNutrition`, `SpeciesPerception`
a `SpeciesMovement`. Dnešní ruční hodnoty v `ReferenceCreatures`
v testech Organismu se po srovnání nahradí generovanými a zůstanou jen
jako scénářová data, ne jako druhý zdroj hodnot druhů.

Kam: M01 identita, M02 anatomie, M03 potřeby a výživa, M04 vnímání,
M05 pohyb. Generování dál do testovacího projektu nebo vnitřních typů,
veřejný povrch Organismu se nemění.

Přínos: největší ze všech návrhů. Nový druh vznikne záznamem v katalogu
a regenerací, hodnoty si drží pořadí na škálách a laps se pozná při
generování. Dnes se stejná hodnota drží ručně v testech, v tabulce
a v katalogu a může se rozejít.

Předpoklady: doladěná kalibrace a plná sada vlastností ve fázi 1C,
srovnání generovaných presetů s dnešními pracovními hodnotami.
Otevřený bod jsou atributy M02: stupeň je jen nezávazný náhled, takže
preset nesmí náhled vydávat za schválený atribut. Do rozhodnutí
o herní škále zůstávají atributy ruční hodnotou nebo evidovanou
odchylkou, případně Jan schválí náhled pro testy.

Pořadí a velikost: první po fázi 1C, M až L podle počtu parametrů.
K rozhodnutí: přepnutí testů na generované presety jako samostatné
rozhodnutí po srovnání, protože může změnit chování scénářů a hashe
logů, a zacházení s náhledovými stupni atributů.

Dopad na API, hashe a goldeny: použití presetů mimo testy, například
v Godotu, znamená veřejné presety. To je samostatné rozhodnutí se
zápisem v `organismus/ZASADY_API.md` (P3). Rozhodovací bod pro Jana:
zda a kdy presety zveřejnit. Přepnutí testů na generované presety může
změnit hashe logů a goldeny scénářů.

### 2.2 Generování jedince z indexu a rozsahů do instance a genetiky

Co přidat: cestu od vygenerovaného jedince ECSS k instanci Organismu.
Index a rozsah zůstanou u druhu, jedinec dostane vlastní hodnoty:
základní hodnoty atributů do `AttributesModule`, rozměry a hmotnost do
`AnatomyModule`, který už dnes jedincovy rozměry proti rozsahu druhu
validuje, a později násobky rychlostí, dosahů smyslů a výživy. Semeno
jedince se uloží do záznamu jedince, genetika v M01 je dnes prázdný slot
a je přirozené místo pro semeno a faktory jedince. Organismus dostane
hotové hodnoty, ne závislost na generátoru ECSS.

Kam: M01 identita a genetika, M02 atributy a anatomie, později
rozmnožování M13 a chov M20, kde potomek vznikne kombinací faktorů
rodičů a vlastní odchylky.

Přínos: populace vlků nebo jelenů přestane být kopií jednoho jedince,
silnější a slabší jedinci vzniknou z rozsahu druhu a průměr populace
sedí na index. Bez toho je rozsah kolem indexu jen číslo v přehledu.

Předpoklady: rozsahy v kódu 1A už jsou, chybí mapování skóre jedince
na konkrétní parametry instance a rozhodnutí, které parametry se mezi
jedinci vůbec liší. Šířky rozptylů a tvar rozdělení jsou pracovní odhady.

Pořadí a velikost: po presetech druhů, M. K rozhodnutí: seznam
parametrů s individualitou, uložení semene a tvar dědičnosti podle
E1-34 až E1-36.

Dopad na API, hashe a goldeny: semeno v M01 a násobky jedince jsou nová
pole instance a export stavu, pravděpodobně změna veřejného API a hashů
logů a scénářů. Atributy jedince ze skóre by potřebovaly závazné
mapování na stupně (E1-06). Rozhodovací bod pro Jana: změna veřejného
API se zápisem v `organismus/ZASADY_API.md` a závazné mapování podle
E1-06.

### 2.3 Validace lapsů při konfiguraci druhu

Co přidat: kontrolu konfigurace druhu při generování presetu a v testech,
ne až za běhu simulace. Konkrétně poměry výživy M03 (kapacita žaludku
vůči denní energii, průtok trávení vůči výdeji), bezpečná vzdálenost
útěku `FleeSafeDistanceM` v M06 vůči dosahu zraku M04, pořadí rychlostí
M05 v každém prostředí, shoda seznamů vnímání se štítky a stravou
a nebezpečnost M01 vůči vlastnostem a štítkům. Chyba zastaví generování,
varování se vypíše do přehledu a odchylka ho může vědomě přebít
s důvodem.

Kam: jen generátor presetů a testy, vstupy z M03 až M06. Kontroly lapsů
nepatří do Organismu: veřejná metoda `OrganismDefinition.Load` se nemění
a nedostane žádnou novou výjimku, protože by to změnilo její chování
a mohlo shodit dnešní testovací data (rozhodnutí Jana 2026-12-15).

Přínos: lapsy, kvůli kterým převodník vznikl, se chytí při vzniku druhu.
Dnes je validace v jádru ECSS, ale není bránou pro hodnoty, které
Organismus skutečně používá z ručních dat.

Předpoklady: prahy chyb a varování a rozhodnutí, které kontroly jsou
tvrdé. Známé lapsy výživy a bezpečné vzdálenosti čekají na rozhodnutí
o hodnotách, validace je má označit, ne tiše opravit.

Pořadí a velikost: validace lapsů v generátoru a testech jde před plné
presety z 2.1 (rozhodnutí Jana 2026-12-15, viz krok 4 v sekci 10),
S až M. K rozhodnutí: tvrdé chyby proti varováním a zacházení se
známými lapsy.

### 2.4 Evidované odchylky jako jediný způsob ručního doladění

Co přidat: rozšířit dnešní odchylky z fáze 1B na všechny parametry
presetu a zapojit je do pracovního postupu Organismu. Každé herní
doladění hodnoty druhu je záznam s důvodem, autorem, datem a otiskem
základu, přehled škál ukazuje výchozí a výslednou hodnotu vedle sebe
a zastaralá odchylka po změně katalogu se označí k přezkoumání. Ruční
přepis generovaného presetu bez odchylky odhalí kontrola regenerace.

Kam: adaptér a generátor, přehled škál, testy. Do Organismu se odchylka
nedostane jako mechanismus, jen výsledná hodnota v presetu.

Přínos: ladění pro hru zůstane možné, ale každá výjimka z logického
základu je vidět a po změně katalogu se přepočítá, místo aby tiše
zůstala stará absolutní hodnota.

Předpoklady: meze odchylek podle E1-08 a E1-20 jako pracovní hodnoty.
Pořadí a velikost: spolu s presety, S. K rozhodnutí: meze, nad kterými
odchylka potřebuje výslovné schválení.

### 2.5 Anatomie částí těla

Co přidat: anatomický profil druhu do M02 vedle dnešních rozměrů
v `SpeciesAnatomy`: části těla s typem, počtem a funkcí, vitální části,
úchop, vrozená obrana a rozsahy hmotnosti, délky a výšky v přirozených
jednotkách. Stav částí jedince, tedy zranění a ztráta části, patří až
do zdraví M12, M02 drží profil druhu.

Kam: M02 anatomie jako data druhu, podklad pro M11 boj, M12 zdraví,
M04 vnímání přes smyslové orgány a M05 pohyb přes končetiny a křídla.

Přínos: z anatomie plyne, čím tvor útočí, co je vitální, jaký má úchop
a co ztratí zraněním, bez speciálních případů pro každý druh. Bez ní
zůstane boj zástupný a zdraví nemá na co vázat zranění.

Předpoklady: odladění anatomie a rozsahů v tabulce a provedení v ECSS 1C
podle E1-23 a E1-24, taxonomie typů částí těla. Pořadí a velikost:
po presetech, před zdravím a bojem, L. K rozhodnutí: taxonomie částí
a míra podrobnosti profilu.

### 2.6 Pohyb v prostředích: let a plavání

Co přidat: způsoby pohybu pro let a plavání do M05. Dnes `MovementMode`
zná jen pozemní způsoby plížení, chůzi, poklus, běh, sprint a plazení
a `SpeciesMovement` jen pozemní rychlosti. Přidat cestovní a maximální
rychlost letu a plavání, neaplikovatelné prostředí bez způsobu pohybu
a vazbu na prostředí ve světě, aby rozhodování M06 umělo přesun, útěk
a lov i ve vzduchu a ve vodě. Vznášení a plazení jako další prostředí
jsou návrh E1-27.

Kam: M05 pohyb, návazně M06 rozhodování a činnosti a dotaz na prostředí
ve světě. Rychlosti dodá katalog jako surové hodnoty vlastností Let
a Plavání.

Přínos: sova, netopýr, vydra nebo delfín se přestanou tvářit jako
pozemní tvorové s divnými rychlostmi. Neaplikovatelné prostředí zůstane
prázdné, ne nula, takže jelen bez letu není pomalý letec.

Předpoklady: let a plavání jako katalogové vlastnosti ve fázi 1C,
vyjmenování plavců podle E1-17 a prostředí ve světě. Pořadí a velikost:
po 1C, L, protože se dotkne provádění činností. K rozhodnutí: zda je
prostředí samostatný rozměr vedle způsobu pohybu, nebo nové hodnoty
`MovementMode`.

Dopad na API, hashe a goldeny: nové hodnoty veřejného enumu
`MovementMode` nebo rozměr prostředí mění veřejné API, činnosti M06
a hashe scénářů. Rozhodovací bod pro Jana: změna veřejného API se
zápisem v `organismus/ZASADY_API.md`.

### 2.7 Dílčí parametry Inteligence a autonomie jako vstupy rozhodování

Co přidat: kognitivní profil druhu jako konfigurační data, která čte
rozhodování M06 a později paměť M08 a psychika M10: deset dílčích
parametrů Inteligence jako kapacity, které zpřístupňují operace, například
paměť a učení pro zapamatování míst a zkušeností, plánování pro délku
plánů, sociální komunikace a vztahy pro skupinové chování a používání
nástrojů pro M15. K tomu autonomie jako odvozená funkční úroveň
a oddělení instinktů, schopností, autonomie a chování. Náhled Inteligence zvířat podle E1-28 je v kódu už hotový: preset
dává zvířatům stupeň 1 a entitě se štítkem bez mozku stupeň 0. Čekají
jen manuální výjimky nad stupeň 1, například delfín 8.

Kam: nejdřív konfigurační data čtená M06, vlastní modul až s M08 a M10.
Kapacita se oddělí od znalostí, dovedností a zkušeností jedince.

Přínos: druhy se začnou lišit chováním, ne jen potřebami a rychlostmi.
Vlk, havran a člověk dostanou jiné dostupné operace, ne jen jiný bonus.

Předpoklady: rozhodnutí E1-28 až E1-33 a moduly M08 a M10, které zatím
nemají kód. Pořadí a velikost: oprava stupně zvířat je hotová, manuální výjimky
podle E1-28 jsou malé, plný profil M až L po vzniku modulů. K rozhodnutí: autonomie odvozená
pravidlem, nebo parametr konfigurace, a kde v datech žijí instinkty.

### 2.8 Vrozené zbraně a použitelnost nástrojů z požadavků

Co přidat: vrozené zbraně jako data anatomie druhu (drápy, zuby, zobák,
rohy, kopyta, jed) a požadavky nástrojů jako data předmětu (typ úchopu,
počet částí těla, minimální velikost a Síla, práh používání nástrojů,
typ dovednosti). Doporučení ZBR-02 z konceptu zbraní, zatím ne rozhodnutí:
použitelnost se spočítá porovnáním požadavků s profilem tvora, ne
seznamem povolených druhů. Vrozená a nástrojová obrana se řídí
stejným dělením.

Kam: profil tvora do M02, mechanika použití do M11 boj, dovednosti
a znalosti do M15, nástroje jako předměty do M17 inventář, výběr zbraně
do M06. Moduly M11, M15 a M17 zatím nemají kód.

Přínos: nový druh z katalogu získá použitelné nástroje sám podle
parametrů a ztráta nástroje vrací tvora na vrozené zbraně, ne na
bezbrannost. Je to konkrétní náhrada zástupných částí boje řezu 6.

Předpoklady: anatomie částí těla a rozhodnutí ZBR-01 až ZBR-06.
Pořadí a velikost: po anatomii, L. K rozhodnutí: potvrzení ZBR-02, které je zatím
jen doporučení, dovednost jako měkký práh a jed jako vrozená zbraň
podle ZBR-03 a ZBR-04.

### 2.9 Zranitelnosti a bojový duch

Co přidat: zranitelnosti jako násobky podle typu poškození s výchozí
hodnotou 1 a bojový duch jako práh ochoty bojovat. Bojový duch vstoupí
do rozhodování M06 vedle prahů nebezpečí lovce a kořisti, aby volba mezi
bojem a útěkem měla základ v druhu a jedinci, ne jen v ladění scénáře.
Zranitelnosti použije zdraví M12 a boj M11.

Kam: data druhu z katalogu, čtení v M06, M11 a M12. Typy poškození musí
nejdřív existovat jako společný slovník.

Přínos: druh se liší ochotou bojovat a citlivostí na typy poškození bez
speciálního kódu a odchylky se evidují stejně jako herní doladění.

Předpoklady: anatomie, typy poškození a rozhodnutí E1-25 a E1-26.
Pořadí a velikost: data M, mechanika až se zdravím a bojem.
K rozhodnutí: slovník typů poškození a tvar prahu bojového ducha.

### 2.10 Domestikovatelnost a sociální parametry

Co přidat: domestikovatelnost a sociální parametry druhu jako vstupy
ochočení M19, chovu M20 a sociálních vazeb M09, navázané na dílčí
parametry sociální komunikace a vztahů. Jedinec si nese vlastní zkušenost
s člověkem a skupinou, druh dodává výchozí sklon.

Kam: data druhu z katalogu, moduly M09, M19 a M20, které zatím nemají
kód. Přínos: ochočení a chov nebudou pro každý druh ručně laděné číslo
bez základu a sociální druhy se poznají z profilu.

Předpoklady: vznik modulů M09, M19 a M20 a rozhodnutí E1-26.
Pořadí a velikost: až s moduly, M až L. K rozhodnutí: zda je
domestikovatelnost jedna hodnota, nebo profil podle zacházení.

### 2.11 Kategorie, pořadí a potravní vztahy jako vstupy ekologie

Co přidat: využití kategorií, pořadí a štítků katalogu mimo samotný
druh: ověření nebezpečnosti a potravní hladiny M01 proti vlastnostem,
návrh vztahů kořisti pro M14 a seznamů vnímání M04 ze štítků a stravy
a podklad pro výskyt ve světě. Vzácnost zůstane nastavením světa, ne
schopností druhu.

Kam: M01 identita, M04 vnímání, M14 kořist a generování světa mimo
Organismus. Přínos: potravní řetězec a vztahy hrozba a kořist vzniknou
z katalogu konzistentně pro všechny druhy, ne ručně po dvojicích.

Předpoklady: hlavní katalog 21 entit a štítky s funkčními kategoriemi.
Pořadí a velikost: po hlavním katalogu, M. K rozhodnutí: které vztahy
se odvozují a které zůstávají ručním nastavením světa.

### 2.12 Provenience, verze a otisk vstupu v hlavičce presetu a v debug výstupu

Co přidat: do hlavičky generovaného presetu a do debug výstupu verze
modelu, katalogu a adaptéru a otisk vstupů, aby šlo u každého druhu
dohledat, z jakých dat vznikl. Debug harness pak ukáže původ hodnot
vedle konfigurace modulů. Formát logu rozhodování a záznam scénáře se
nemění: hashe a goldeny v `DecisionTraceEqualityTests`,
`ScenarioTests` a testech řezů 3B až 5C zůstávají beze změny
(rozhodnutí Jana 2026-12-15).

Kam: generátor presetů a debug harness, bez změny simulace a bez změny
logu. Přínos: opakovatelnost a rychlé poznání, zda se chování změnilo
kódem, katalogem, nebo odchylkou.

Předpoklady: presety z návrhu 2.1. Verzi a otisk vstupů nese hlavička
presetu už dnes, takže je to z velké části hotové. Otisk vstupů dnes
nezahrnuje kotvy, váhy, kategorie a štítky. Jeho rozšíření je otevřený
NÁVRH, nerozhodnuto.
Pořadí a velikost: spolu s presety, S.

Dopad na API, hashe a goldeny: žádný, dokud se nemění formát logu
a záznamu scénáře. Rozhodovací bod pro Jana: případné ukládání
provenience do logu nebo záznamu scénáře by změnilo hashe a goldeny
a je samostatné rozhodnutí. Dnes se nenavrhuje.

### 2.13 Co do Organismu nepřidávat

- Závislost Organismu na ECSS ani čtení katalogu za běhu simulace.
  Převodník pracuje při generování, simulace čte konfiguraci modulů.
- Skóre jako runtime bonus k rozhodování nebo boji. Skóre patří
  srovnání a kategoriím, do simulace vstupují surové hodnoty, kapacity
  a prahy.
- Generování celé konfigurace rozhodování M06 z katalogu. Ladění
  činností nemá logický základ v druhu a katalog by se stal druhým
  místem ladění chování.
- Závazné stupně atributů z náhledu, dokud Jan nerozhodne o herní
  škále podle E1-06 a E1-13.
- Editor katalogu uvnitř Organismu. Katalog se ladí v prototypu
  a datech ECSS, Organismus je spotřebitel presetů.

## 3. Katalog a převodník jako zdroj presetů a konfigurace

Tok dat do Organismu:

```text
katalog ECSS: surové hodnoty druhu s proveniencí
  -> normalizace a agregace: indexy, rozsahy, kategorie, pořadí
  -> adaptér: výchozí hodnoty parametrů modulů Organismu
  -> evidované herní odchylky nad výchozími hodnotami
  -> generovaný preset druhu a přehled škál
  -> konfigurace modulů konkrétního organismu
```

Zásady, které studie doporučuje držet:

- Generovaný preset je jediná cesta hodnot druhů do Organismu.
  Ruční přepis generovaného výstupu mimo odchylky je zakázaný
  a kontrola regenerace ho odhalí. Dnešní `ReferenceCreatures`
  v testech Organismu jsou pracovní testovací data, ne druhý zdroj
  pravdy. Přepnutí testů na generované presety je samostatné
  rozhodnutí po srovnání v 1C, protože může změnit chování scénářů
  a hashe logů.
- Skóre patří schopnostem, surové hodnoty patří fyzice. Adaptér
  u rychlostí, dosahů, rozměrů a výživy bere výchozí hodnotu ze
  surové hodnoty a skóre používá ke kategorii a srovnání. U atributů
  a pohyblivosti je stupeň jen nezávazný náhled, závazné mapování
  na herní škálu rozhodne až konkrétní herní systém.
- Parametry bez logického základu v druhu, například ladění
  rozhodování M06, ECSS negeneruje. Jejich úprava jde přes odchylky
  nebo konfiguraci modulu, ne přes katalog. Jinak se katalog stane
  druhým místem, kde se ladí chování, a lapsy se vrátí.
- Každý generovaný výstup nese verze modelu, katalogu a adaptéru
  a otisk vstupů. Skóre bez verze modelu a pokrytí se nepublikuje
  jako plnohodnotné.

Vazba na moduly M01 až M20 podle inventury plánu, značení pokrytí
A adaptér odvozuje, B průchozí hodnota, C dopočítává Organismus,
D odloženo:

| Modul | Vstup z ECSS | Stav |
| --- | --- | --- |
| M01 identita | identifikátor, jméno, štítky, délka života | průchozí, nebezpečnost a vzácnost nejsou skóre |
| M02 tělo a atributy | rozměry, rozsahy, velikostní třída, anatomie, náhled atributů | částečně 1B, anatomie až 1C |
| M03 potřeby a výživa | denní energie a voda, kapacita žaludku, rezerva, průtoky, sazby únavy | surové hodnoty a poměrové kontroly, plné mapování až 1C |
| M04 vnímání | dosahy zraku, sluchu a čichu, zorné pole | čich v 1B, zrak a sluch až 1C |
| M05 pohyb | pozemní rychlosti, let a plavání jako surové hodnoty a skóre | pozemní v 1B, další prostředí čekají na způsoby pohybu modulu |
| M06 rozhodování | validace parametrů s základem v druhu, vstupy z autonomie a bojového ducha | negeneruje se celá konfigurace chování |
| M07 preference a rozvrh | vstupy z dílčích parametrů a autonomie | modul zatím bez kódu |
| M08 paměť | paměť, učení a zkušenosti jako kapacity | modul zatím bez kódu |
| M09 sociální vazby | sociální komunikace, vztahy, domestikovatelnost | modul zatím bez kódu |
| M10 psychika | bojový duch, prahy nebezpečí, motivace | modul zatím bez kódu |
| M11 boj | vrozené zbraně, úchop, zranitelnosti, nástroje | návrh, skutečný boj až nad anatomií |
| M12 vitalita a zdraví | části těla, zranění částí, odolnost, rozsahy těla | návrh, modul zatím bez kódu |
| M13 rozmnožování | věk, rozsahy, genetika jedince z indexu a rozsahu | návrh |
| M14 kořist | potravní vztahy z katalogu a kategorií | návrh |
| M15 lidské schopnosti | používání nástrojů, dovednosti, znalosti | návrh, kapacita se odděluje od znalostí |
| M16 magie | anomální pásmo 801 až 999 jako prostor, ne mechanika | odloženo |
| M17 inventář | nástroje jako předměty s požadavky použitelnosti | návrh |
| M18 historie | provenience a verze jako vzor pro záznamy | průchozí |
| M19 ochočení | domestikovatelnost a sociální parametry | návrh |
| M20 chov | domestikovatelnost, rozsahy, genetika populace | návrh |

## 4. Index, rozsahy, generování jedinců a genetika

Index parametru i vlastnosti je průměrná hodnota druhu. Rozsah kolem
indexu dává míru náhodné individuality, aby dva jedinci téhož druhu
nebyli totožní, ale pořád patřili k druhu a jeho kategorii. Pořadí
druhů určuje index, překryv rozsahů sám není laps a jedinec slabšího
druhu může být v parametru lepší než jedinec silnějšího druhu.

Využití v Organismu:

- Generování jedince ze semene dává konkrétní hodnoty instance.
  Stejné semeno dá téhož jedince, takže simulace, scénáře a hashe
  logů zůstávají opakovatelné. Semeno patří do záznamu jedince,
  ne do katalogu druhu.
- Společný faktor jedince plus menší dílčí odchylky brání tvorům
  extrémním ve všem najednou. Průměr populace sedí na index, což
  testy generování ověřují.
- Vygenerované hodnoty patří genetice a instanci Organismu. Katalog
  dál nese jen průměr a rozsah druhu a základní kapacita druhu se
  jedincem nepřepisuje. Rozvinuté schopnosti podle věku, zkušeností
  a učení a aktuální výkon podle únavy, stresu a zdraví jsou další
  vrstvy nad kapacitou, ne přepis katalogu.
- Dědičnost a rozmnožování M13 a chov M20 mohou z rozsahu a semene
  odvozovat potomky jako kombinaci faktorů rodičů a vlastní odchylky.
  Tvar dědičnosti je návrh, katalog k němu dodává jen průměr, rozsah
  a provenienci šířky.
- Rozsahy těla, hmotnosti, délky a výšky z anatomie se řídí stejným
  principem průměr a rozsah, ale v přirozených jednotkách, ne
  v bodech skóre. Do kódu přejdou až po odladění v tabulce v 1C.

Otevřené pracovní body: šířky rozptylů podle vlastnosti a druhu,
tvar rozdělení uvnitř rozsahu, práh příliš širokého rozsahu
a korelace společného faktoru mezi vzdálenými vlastnostmi, například
Síla a Inteligence. Všechno jsou to data a pracovní hodnoty, ne
rozhodnutí Jana, a mění se bez změny tvaru API.

## 5. Anatomie, zdraví a boj

Anatomický profil je v ECSS návrh pro 1C, laděný nejdřív v tabulce:
velikostní třída, rozsahy hmotnosti, délky a výšky, maximální věk
a části těla s typem, počtem a funkcí. Z částí těla plyne, čím tvor
útočí, co je vitální, jaký má úchop a co ztratí zraněním, bez
speciálních případů pro každý druh.

Využití v Organismu:

- M12 vitalita a zdraví: zranění se váže na část těla, vitální části
  rozhodují o smrti, ztráta části omezuje pohyb, vnímání i vrozené
  zbraně. Zranitelnosti jako násobky podle typu poškození jsou
  parametry druhu s výchozí hodnotou 1 a odchylky se evidují stejně
  jako herní doladění.
- M11 boj: vrozené zbraně a obrana se odvozují z anatomie, nástroje
  jsou předměty z inventáře M17. Bojový duch jako práh ochoty
  bojovat vstupuje do rozhodování M06 vedle prahů nebezpečí lovce
  a kořisti.
- Zástupný boj řezu 6 M06 je doporučující a odložený. Skutečný boj
  se navrhne nad anatomií a zbraněmi jako sladění plánu řezu 6
  s tehdejším kódem, ne jako další zástupná vrstva. Zástupné části
  a náhradní body plánu řezu 6 tím dostávají konkrétní náhradu:
  průběh boje z kol M11, výsledek z životů a zranění M12, smrt
  a mrtvola ze zdraví místo ohlášení usmrcení.

Riziko je rozsah: anatomie, zdraví a boj jsou tři moduly najednou.
Studie doporučuje pořadí anatomie jako data v 1C, potom zdraví
a teprve potom boj, každý krok samostatně zelený.

## 6. Zbraně vrozené a nástroje

Dvě základní skupiny se navzájem nevylučují. Vrozené zbraně jsou
součást těla z anatomie: drápy, zuby a čelisti, zobák, rohy
a parohy, kopyta, ocas, jedové žlázy a žihadlo, chapadla. Tvor je
má vždy a jsou výchozí zbraň, když žádný nástroj nedrží. Nástroje
jsou předměty mimo tělo: nůž, meč, kopí, sekera, luk, prak, hůl,
štít a zbroj jako obranné nástroje. Dají se vyrobit, najít, ztratit,
zlomit a předat a ztráta vrací tvora na vrozené zbraně.

Doporučení ZBR-02 z konceptu zbraní, zatím ne rozhodnutí: použitelnost
nástroje se určuje porovnáním požadavků předmětu s profilem tvora,
ne seznamem povolených druhů. Nástroj deklaruje
jako data typ úchopu, počet částí těla, minimální velikost a sílu,
práh používání nástrojů a typ dovednosti. Tvor přináší úchop
z anatomie, počet volných částí, velikost a Sílu, dílčí parametry
používání nástrojů a řešení problémů, naučenou dovednost a znalosti.
Nový druh z katalogu získá použitelné nástroje sám podle parametrů
a nový nástroj se zařadí podle požadavků bez úpravy kódu druhů.
Podrobnosti a návrhy ZBR jsou v konceptu zbraní.

Pro Organismus z toho plyne dělení odpovědnosti: ECSS dodává profil
tvora a požadavky jako data, M17 inventář drží předměty, M15 lidské
schopnosti dovednosti a znalosti, M11 boj mechaniku použití
a M06 rozhodování výběr zbraně v situaci. Kapacita používat nástroj
není znalost konkrétního nástroje a inteligence znalosti nepřiděluje.

## 7. Inteligence, autonomie a rozhodování

Inteligence je deset dílčích parametrů. U zvířat se rozlišují
samostatné stupnice schopností, protože ty řídí chování, souhrn je
jen kategorie pro pořadí mezi zvířaty a náhledový stupeň výchozí 1,
bez mozku 0 a vyšší jen manuální výjimkou, například delfín 8.
U humanoidů souhrn rozlišuje, průměr člověka je 430 jako celkový
průměr a lidský strop odpovídá stupni 18 v náhledu. Náhled
Inteligence zvířat (výchozí stupeň 1, bez mozku 0) je v kódu hotový
a čekají jen manuální výjimky podle E1-28.

Využití v rozhodování:

- Dílčí parametry určují, jaké kognitivní operace jsou pro entitu
  dostupné, ne bonus ke všemu. Paměť a učení pro M08, sociální
  komunikace a vztahy pro M09, plánování a řešení problémů pro
  délku a složitost plánů v M06, používání nástrojů pro M15 a M17.
- Instinkty, kognitivní schopnosti, autonomie a chování se drží
  odděleně. Autonomie v sedmi úrovních od reaktivního chování po
  reflexivní autonomii je odvozená funkční úroveň, ne škála
  Inteligence, a může se lišit mezi jedinci druhu. Komplexní chování
  pavouka a včely samo nezvedá stupeň Inteligence.
- Kapacita, znalosti, dovednosti, zkušenosti a autonomie se
  oddělují. Katalog nese kapacitu druhu, znalosti nesou jedinec,
  skupina a artefakty, dovednosti vznikají praxí a zkušenosti
  historií jedince. Podrobnosti jsou v konceptu učení a předávání
  znalostí a návrhy E1-29 až E1-33 čekají na rozhodnutí.
- Bezpečnostní a lovecké prahy M06 mají logický základ v druhu,
  například bezpečná vzdálenost útěku vůči dosahu zraku a bojový
  duch. ECSS je validuje a dodává výchozí hodnoty, ladění rozhodování
  zůstává v konfiguraci modulu a odchylkách.

## 8. Odchylky a generování

Herní doladění je evidovaná odchylka nad výchozí hodnotou: entita,
cílový parametr, druh odchylky, hodnota, povinný důvod, autor,
datum a otisk základu. Odchylka se přepočítá na nový základ, když
se změní katalog, model nebo adaptér, a zastaralá odchylka se označí
k přezkoumání. Malá odchylka je běžné doladění, odchylka mimo
kategorii nebo přes jiný druh na škále je vědomé rozhodnutí
a validace ji označí. Meze odchylek a aditivních odchylek jsou
pracovní hodnoty plánu.

Generování presetů a přehledu je deterministické, kontrola
regenerace odhalí ruční přepis a výstup nese verze a otisk vstupů
včetně rozptylů. Studie doporučuje stejný režim pro každý další
generovaný výstup do Organismu: anatomii, zbraně, jedince
a konfigurace modulů. Generátor, který nejde zkontrolovat
regenerací, do Organismu nepatří.

## 9. Co už umí a co chybí

Umí, ověřeno kódem a testy:

- Katalog s proveniencí, normalizace po metrikách, agregace
  s pokrytím, kategorie, pořadí a validace lapsů pro pět vlastností
  a pět entit.
- Index a rozsah individuality ve skóre vlastnosti i parametru,
  stropy 700 a 800 s ořezem skóre vlastnosti a příznakem, chyba
  validace jen mimo biologické referenční specialisty a anomálie,
  neaplikovatelné prostředí bez rozsahu, generování jedince podle
  semene i u metriky nad stropem a validace překryvu.
- Adaptér výchozích hodnot, odchylky s mezemi a varováními,
  generátor presetů a přehledu s kontrolou regenerace, náhled
  stupňů označený jako náhled, náhled Inteligence zvířat stupeň 1
  a stupeň 0 jen se štítkem bez mozku.
- Závislosti jednosměrné a veřejný povrch Organismu beze změny.

Chybí, v pořadí dopadu:

- Doladěná kalibrace. Hodnoty, kotvy, rozptyly a tvar rozdělení jsou
  pracovní odhady. Lapsy výživy a bezpečné vzdálenosti čekají na
  rozhodnutí o hodnotách.
- Plná sada vlastností a hlavní katalog 21 entit, Obratnost s top
  zástupcem, let a plavání jako katalogové vlastnosti, vyjmenování
  plavců a srovnání presetů s `ReferenceCreatures` ve fázi 1C.
- Anatomie a rozsahy těla v kódu, zranitelnosti, bojový duch
  a domestikovatelnost. Zatím návrh laděný v tabulce.
- Manuální výjimky Inteligence zvířat nad stupeň 1 podle E1-28
  a návrhy autonomie E1-29 až E1-33.
- Zbraně jako data a mechanika, zdraví a skutečný boj nad anatomií.
- Napojení na Godot a server, editor katalogu a závazná herní škála.
  Všechno odloženo za první řez.

## 10. Pořadí kroků

Pořadí implementace se liší od pořadí podle přínosu v sekci 2, protože
některé přínosné věci čekají na kalibraci, katalog nebo moduly, které
zatím nemají kód. Odkazy v závorkách míří na návrhy sekce 2.

1. Doladit kalibraci v prototypu v Google Tabulkách, včetně lapsů
   výživy a bezpečné vzdálenosti a šířek rozptylů. Krok je hotový, až
   jsou vzorce prototypu zapsané v repu (například jako tabulka
   v `ecss/`) a ověřené proti P4: pevné kotvy, žádné min, max ani
   percentil (kritérium z rozhodnutí Jana 2026-12-15). Náhledový stupeň
   Inteligence zvířat v presetu je už opravený.
2. Rozhodnout návrhy blokující fázi 1C: top zástupce pozemní
   Obratnosti, plavci hlavního katalogu, manuální výjimky
   Inteligence zvířat podle E1-28 a anatomie po odladění v tabulce.
3. Fáze 1C: plná sada vlastností, hlavní katalog 21 entit, anatomie
   a rozsahy v kódu a srovnání generovaných presetů s dnešními
   pracovními hodnotami.
4. Nejdřív validace lapsů jako brána generování jen v generátoru
   presetů a v testech, bez změny `OrganismDefinition.Load` (2.3).
   Potom plné generované presety druhů, odchylky na všechny parametry
   presetu a provenience s otiskem v hlavičce presetu a v debug výstupu
   (2.1, 2.4, 2.12). Přepnutí testů Organismu na generované presety je
   samostatné rozhodnutí po srovnání v 1C.
5. Jedinec a genetika v Organismu nad indexem, rozsahem a semenem,
   včetně dědičnosti pro M13 a M20 (2.2). Krok začíná až po Janově
   rozhodnutí o změně veřejného API se zápisem v
   `organismus/ZASADY_API.md` (kritérium z rozhodnutí Jana
   2026-12-15).
6. Anatomie částí těla do M02 (2.5), potom zdraví M12 a skutečný boj
   M11 se zbraněmi, zranitelnostmi a bojovým duchem jako sladění plánu
   řezu 6 M06 s tehdejším kódem (2.8, 2.9).
7. Pohyb v prostředích let a plavání do M05 a M06 (2.6) a kategorie
   a potravní vztahy pro ekologii (2.11), až bude hlavní katalog.
8. Dílčí parametry Inteligence, autonomie a učení pro M06 až M15
   a domestikovatelnost pro M09, M19 a M20 podle návrhů E1-29 až
   E1-33, až moduly vzniknou (2.7, 2.10).
9. Závazná herní škála a herní systém z ECSS jako samostatný bod po
   prvním řezu.

## 11. Rizika

- Kalibrace jako fakta. Kotvy, cíle, rozptyly a tvar rozdělení jsou
  pracovní konvence a odhady. Provenience, stav důkazu a verze
  modelu musí zůstat viditelné, jinak se pracovní hodnoty začnou
  číst jako měření a rozhodnutí o lapsu se udělá nad odhadem.
- Duplicita zdrojů pravdy. Referenční druhy žijí v testech
  Organismu, společná data v `sdilene/` a prototyp v Tabulkách.
  ECSS musí být zdroj, ze kterého se presety generují, a ostatní
  místa se po srovnání v 1C přepnou nebo označí jako odvozená.
- Rozsah projektu. Katalog, anatomie, zdraví, boj, autonomie
  a herní systém jsou další velký projekt vedle GEO a Organismu.
  První řez je úzký schválně a odložené věci se do něj nesmí vrátit
  bez rozhodnutí Jana.
- Generování celého chování z katalogu. Konfigurace rozhodování
  a ladění modulů nemají logický základ v druhu. Kdyby je ECSS
  generoval, katalog by se stal druhým místem ladění chování
  a validace lapsů by ztratila význam.
- Individualita proti pořadí druhů. Příliš široké rozsahy nebo
  nezávislé losování po parametrech vytvoří jedince extrémní ve všem
  a průměr populace přestane sedět na index. Společný faktor,
  deterministické semeno a validace překryvu a šířky to hlídají,
  šířky ale musí odladit tabulka a scénáře.
- Veřejný povrch Organismu. Presety a jedinci nesmí prvním řezem
  měnit veřejné rozhraní modulů. Generování do testovacího projektu
  a vnitřních typů drží změnu povrchu jako samostatné rozhodnutí
  se záznamem v zásadách API.
- Determinismus. Generování jedince, presetů a přehledu musí zůstat
  bajtově opakovatelné. Náhodnost mimo semeno, čas generování
  ve výstupu nebo pořadí podle slovníku by rozbily hashe logů
  a kontrolu regenerace.

## 12. Závěr

Ucelený koncept ECSS se v Organismu využije jako zdroj katalogu
druhů, škál, výchozích hodnot a rozsahů individuality, ze kterých
adaptér generuje presety a konfiguraci modulů. Organismus dál dělá
simulaci potřeb, rozhodování a chování. Fáze 1A a 1B a rozsahy
kolem indexu mechanismus ověřily na úzkém jádru. Největší přínos pro
Organismus mají plné generované presety druhů místo ručních hodnot,
generování jedince z indexu a rozsahů, validace lapsů při konfiguraci
a evidované odchylky, potom anatomie částí těla, pohyb v prostředích
a dílčí parametry Inteligence s autonomií, jak je řadí sekce 2.
Každý krok má zůstat samostatně zelený a rozhodnutí o kalibraci,
přepnutí presetů a herní škále zůstávají Janova.
