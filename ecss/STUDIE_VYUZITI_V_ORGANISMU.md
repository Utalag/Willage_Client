# Studie: využití uceleného konceptu ECSS v Organismu

Stav: studie a návrh k 2026-12-15, na Janův pokyn po zapracování
rozsahů kolem indexu do kódu fáze 1A. Studie nic neimplementuje.
Popisuje, jak ucelený koncept ECSS v [KONCEPT_ECSS.md](KONCEPT_ECSS.md)
využít v Organismu, co už fáze 1A a 1B umí, co chybí, v jakém pořadí
kroky dělat a jaká jsou rizika. Číslované návrhy zůstávají v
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
  nad stropem se ořízne na strop s příznakem a chybou je jen mimo
  biologické referenční specialisty a anomálie, rozsah se počítá
  z indexu ořezaného na strop, jedinec se
  generuje deterministicky podle semene se společným faktorem
  a validace překryv rozsahů počítá a varuje u stropu, kategorie
  a přílišné šířky. Šířky rozptylů, trojúhelníkový tvar rozdělení
  a práh příliš širokého rozsahu jsou pracovní odhady.
- Fáze 1B: adaptér v `cs/Willage.Ecss.Willage`, evidované odchylky,
  generátor presetů do testovacího projektu a přehledu škál,
  nezávazný náhled stupňů. Náhled Inteligence dává ne-humanoidům
  stupeň 1 bez výjimky a stupeň 0 jen entitě se štítkem bez mozku.
  Adaptér a generátor nesou i rozsahy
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

## 2. Katalog a převodník jako zdroj presetů a konfigurace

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

## 3. Index, rozsahy, generování jedinců a genetika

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

## 4. Anatomie, zdraví a boj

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

## 5. Zbraně vrozené a nástroje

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

## 6. Inteligence, autonomie a rozhodování

Inteligence je deset dílčích parametrů. U zvířat se rozlišují
samostatné stupnice schopností, protože ty řídí chování, souhrn je
jen kategorie pro pořadí mezi zvířaty a náhledový stupeň výchozě 1,
bez mozku 0 a vyšší jen manuální výjimkou, například delfín 8.
U humanoidů souhrn rozlišuje, průměr člověka je 430 jako celkový
průměr a lidský strop odpovídá stupni 18 v náhledu. Provedení
Inteligence zvířat v kódu čeká na odladění v tabulce podle E1-28.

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

## 7. Odchylky a generování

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

## 8. Co už umí a co chybí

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

## 9. Pořadí kroků

1. Doladit kalibraci v prototypu v Google Tabulkách, včetně lapsů
   výživy a bezpečné vzdálenosti a šířek rozptylů, a ověřit vzorce
   prototypu před převzetím čísel.
2. Rozhodnout návrhy blokující fázi 1C: top zástupce pozemní
   Obratnosti, plavci hlavního katalogu, provedení Inteligence
   zvířat v kódu a anatomie po odladění v tabulce.
3. Fáze 1C: plná sada vlastností, hlavní katalog 21 entit, anatomie
   a rozsahy v kódu a srovnání generovaných presetů s dnešními
   pracovními hodnotami.
4. Přepnutí testů Organismu na generované presety jako samostatné
   rozhodnutí po srovnání v 1C.
5. Jedinec a genetika v Organismu nad indexem, rozsahem a semenem,
   včetně dědičnosti pro M13 a M20.
6. Zdraví M12 nad anatomií a potom skutečný boj M11 a zbraně jako
   sladění plánu řezu 6 M06 s tehdejším kódem.
7. Autonomie a učení pro M06 až M15 podle návrhů E1-29 až E1-33,
   až moduly vzniknou.
8. Závazná herní škála a herní systém z ECSS jako samostatný bod po
   prvním řezu.

## 10. Rizika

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

## 11. Závěr

Ucelený koncept ECSS se v Organismu využije jako zdroj katalogu
druhů, škál, výchozích hodnot a rozsahů individuality, ze kterých
adaptér generuje presety a konfiguraci modulů. Organismus dál dělá
simulaci potřeb, rozhodování a chování. Fáze 1A a 1B a rozsahy
kolem indexu mechanismus ověřily na úzkém jádru. Další hodnota je
v doladěné kalibraci, plném katalogu a anatomii v 1C, potom
v jedinci a genetice, zdraví a boji nad anatomií a autonomii
pro rozhodování. Každý krok má zůstat samostatně zelený a rozhodnutí
o kalibraci, přepnutí presetů a herní škále zůstávají Janova.
