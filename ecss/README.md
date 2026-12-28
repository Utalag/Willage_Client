# ECSS

Rozcestník oblasti ECSS: samostatný projekt ve Willage pro konfiguraci
organismů. ECSS má vlastní složku v kořeni repa vedle `geo/` a
`organismus/` (rozhodnutí Jana, 2026-12-15). Kořenový rozcestník je
[../README.md](../README.md), pravidla úklidu jsou v
[../docs/UKLID_REPA.md](../docs/UKLID_REPA.md).

## Co ECSS je

Převodník pro konfiguraci organismů: nahrají se hodnoty organismu
v přirozených jednotkách, převodník je univerzálně oskóruje na škálách
0 až 1000 a výsledek se transformuje do hodnot pro Willage nebo jiný
systém. Organismy se tím organicky začlení do kategorií a hodnotových
rozsahů a lze určit, kdo je na jaké škále v jakých parametrech lepší nebo
vyspělejší. Cílem je eliminovat nelogické lapsy v hodnotách druhů.

Převodník dává výchozí hodnotu z logického základu. Herní doladění se
ukládá jako evidovaná odchylka nad výchozí hodnotou s důvodem, ne jako
přepis výsledku.

ECSS se staví univerzálně bez závazného mapování na stupně. Stupně smí být
jen nezávazná hrubá kategorizace a orientační náhled pro porovnání
s hodnotami z pravidel Dračího doupě. Plánovaný hlavní katalog má 21 entit: 10 zástupců
zvěře, průměrného člověka (`clovek`), člověka na lidském stropu a 9 top
zástupců, referenčních specialistů pro strop 800. V kódu je podle
R2-02 zatím 5 entit, jelen, zajíc, vlk, průměrný člověk a člověk na
lidském stropu, zbytek přijde až po E1-16, E1-17 a E1-28. Top zástupci mají
skutečné surové hodnoty, kotva 800 je data modelu a strop 800 platí
pro skóre vlastnosti, ne pro dílčí metriku. Pohyb se dělí na pohyb
po zemi, let a plavání jako tři samostatné vlastnosti, příkladem je vydra, která plave i chodí
po zemi a v každém prostředí jinak. Inteligence se dělí do deseti
dílčích parametrů od vnímání a paměti po sociální komunikaci, vztahy,
hloubku uvažování a používání nástrojů, souhrn se dopočítává agregací.
Skóre 430 průměrného člověka je celkový průměr souhrnné Inteligence
z deseti dílčích parametrů, ne 430 v každém parametru. Lidský strop
souhrnu, trénovaný a geniální jedinec, odpovídá stupni 18
v nezávazném náhledu a v katalogu ho nese entita člověk na lidském
stropu. U zvířat se rozlišují samostatné stupnice dílčích schopností
Inteligence, souhrn je jen kategorie pro pořadí mezi zvířaty, ne číslo
srovnatelné s člověkem. Náhledový stupeň Inteligence je u zvířat
výchozě 1, u živočichů bez mozku 0 a vyšší jen jako manuálně
nastavená výjimka, například delfín 8, obyčejná zvířata se v rozsahu
1 až 3 neškálují. Inteligence se jako souhrn rozlišuje u humanoidů
nebo tam, kde se manuálně nastaví. Neaplikovatelná je vlastnost
prostředí pohybu a Charisma s Vzhledem platí jen pro humanoidy,
u Inteligence se chybějící schopnost zapisuje jako nízká nebo
neznámá hodnota.

## Stav

- [DATOVY_MODEL_ECSS.md](DATOVY_MODEL_ECSS.md): datový model ECSS
  s oddělenou katalogovou a herní vrstvou, kostra podle modulů M01 až M20,
  první část identita a fyzické tělo s objektovou anatomií, zbytek osnova
  k postupnému definování. Do hry se exportuje jen herní datový balíček.
  Diagramy jsou v [diagramy/datovy-model-zavislosti.mmd](diagramy/datovy-model-zavislosti.mmd)
  a [diagramy/anatomie-objektova.mmd](diagramy/anatomie-objektova.mmd).
- [PLAN_MIGRACE_N1_ANATOMIE.md](PLAN_MIGRACE_N1_ANATOMIE.md): plán
  samostatného kroku N1, migrace katalogové anatomie z plochého
  seznamu částí na vnořené objekty s entitami podle rozhodnutí
  Jana 2026-12-16. Implementováno po blocích N1.0 až N1.8 na větvi
  `ecss-n1-anatomie`, merge zpět i na main jen na Janovo slovo.
- [KONCEPT_ECSS_UCELENY.md](KONCEPT_ECSS_UCELENY.md): ucelený koncept
  ECSS a jediný zdroj pravdy koncepce [UK-08].
- [KONCEPT_ECSS.md](KONCEPT_ECSS.md): starší koncept po koncepčním
  sjednocení, dnes historie. Čte se samostatně, spojuje katalog,
  převodník, anatomii, zbraně, Inteligenci a autonomii a vazbu na
  Organismus. Plán prvního řezu drží implementační podrobnosti
  a číslované návrhy.
- [PLAN_ECSS_REZ1.md](PLAN_ECSS_REZ1.md): plán prvního řezu. Katalog
  entit, normalizace, agregace, adaptér do Organismu, inventura již
  definovaných parametrů Organismu, odchylky, validace, generování
  presetů a nezávazný náhled stupňů. Rozhodnutí Jana k posouzení plánu
  z 2026-12-15 jsou v sekci 0.4 a rozhodnutí k fázi 1A v sekci 0.5:
  E1-01 a E1-05 schválené, vlastnosti 1A Síla, Pohyb po zemi, Odolnost,
  Inteligence a Čich, Obratnost až v 1C, entity jelen, zajíc, vlk,
  průměrný člověk a člověk na lidském stropu a E1-16 až E1-22 podle
  doporučení plánu. Fáze 1A a 1B jsou implementované na větvi
  `ecss-rez-1` po průběžném auditu po 1A, 1C je převzatá plánem řezu 2 a její modelová část F1 je hotová lokálně na větvi ecss-konsolidace, viz PLAN_ECSS_REZ2.md.
  Rozsahy kolem indexu podle E1-34 až E1-36 jsou na Janův pokyn
  zapracované do kódu 1A jako pracovní provedení: index je průměr
  druhu, rozptyl v bodech skóre dává rozsah individuality a jedinec
  se generuje deterministicky podle semene. Šířky rozptylů a tvar
  rozdělení jsou pracovní odhady, kalibrace není doladěná.
  Kalibrace hodnot a kotev zůstává pracovní a nedoladěná. Anatomie
  a rozsahy z HeroesOfLegends_V2 jsou v kódu řezu 2A jako pracovní
  odhad podle R2-18, vědomá odchylka od původního ladění v tabulce,
  viz PLAN_ECSS_REZ2.md. Rozhodnutí
  o Inteligenci zvířat je v sekci 0.6 plánu. Adaptér podle Q4 a Q6
  v sekci 0.7 už dává ne-humanoidům náhledový stupeň Inteligence 1
  a entitě se štítkem `bez_mozku` stupeň 0, manuální výjimky a zbytek
  provedení podle E1-28 přijdou až po odladění v tabulce. Koncepční
  návrh zbraní pro Organismus je v
  [../organismus/navrhy/koncept-zbrane-a-boj.md](../organismus/navrhy/koncept-zbrane-a-boj.md).
  Studie využití uceleného konceptu ECSS v Organismu je v
  [STUDIE_VYUZITI_V_ORGANISMU.md](STUDIE_VYUZITI_V_ORGANISMU.md).
  Inventář parametrů Organismu podle bloků M01 až M20, exportovaný
  2026-12-15 z prototypu v Google Tabulkách jako verzovaná kopie, je
  v [INVENTAR_PARAMETRU.md](INVENTAR_PARAMETRU.md) a strojově
  v [inventar-parametru.csv](inventar-parametru.csv). Tabulka zůstává
  pracovní. Diagram anatomie s dopočtenými parametry, generovaný
  z katalogu, je v [diagramy/anatomie.mmd](diagramy/anatomie.mmd)
  s náhledem a tabulkou v [diagramy/README.md](diagramy/README.md).
- Východiskem je koncept ECSS v1.0, který Jan řešil s GPT. Koncept je
  koncepční specifikace, číselné příklady v něm jsou kalibrační a herní
  návrhy. Nic z konceptu není rozhodnuté v repu, dokud to Jan neschválí,
  kromě rozhodnutí Jana zapsaných v sekcích 0.1, 0.4, 0.5 a 0.6 plánu.

## Rozložení

Podle plánu prvního řezu. Fáze 1A vytvořila model, katalog a jádro
s testy, fáze 1B adaptér, odchylky a generátor, zbytek převzal
plán řezu 2, části 2A i 2B jsou hotové na větvi
ecss-konsolidace a čekají na Janův souhlas s merge na main:

- `model/`: definice vlastností, dílčích metrik, kotev a agregačních
  pravidel jako verzovaná data.
- `katalog/`: entity katalogu, surové hodnoty s proveniencí.
- `odchylky/`: herní odchylky nad výchozími hodnotami, zatím prázdná sada.
- `generovano/`: generovaný přehled škál a kategorií.
  Negeneruje se ručně.
- `export-tabulky/`: verzovaný export všech 15 listů Google tabulky
  ECSS prototyp se vzorci jako CSV, jeden soubor na list, a ověření
  P4 v [export-tabulky/README.md](export-tabulky/README.md). Export
  z 2026-12-15 přes připojené Google Tabulky, krok F0.1 plánu řezu 2.
  Tabulka zůstává pracovní, repo je verzovaná kopie.
- Kód v `cs/`: `Willage.Ecss` jako jádro převodníku bez závislosti na
  Organismu a `Willage.Ecss.Tests` jako testy. `Willage.Ecss.Willage`
  jako adaptér a generátor presetů míří do testovacího projektu
  Organismu jako `internal` typy, bez změny veřejného povrchu
  Organismu. Přepnutí testů Organismu na generované presety je
  samostatné rozhodnutí Jana po srovnání podle plánu řezu 2.

Generované výstupy, tedy `ecss/generovano/prehled-skal.md` a
`cs/Willage.Organism.Tests/Presets/Generated/EcssGeneratedPresets.cs`,
se needitují ručně. Po záměrné změně modelu, katalogu, odchylek nebo
adaptéru se přegenerují z kořene repa příkazem
`dotnet run --project cs/Willage.Ecss.Tests -- --regeneruj` (rozhodnutí
Jana 2026-12-15). Běh bez přepínače je čistě kontrolní a při nesouladu
selže s tímto příkazem v hlášce. Otisk vstupů v hlavičce výstupů
zahrnuje kotvy, váhy, agregaci, aplikovatelnost vlastností,
kategorie, rozptyly, slovník a profily anatomie, štítky a příznaky
entit, surové i neskorované hodnoty, odchylky a verze modelu,
katalogu a adaptéru.
Odchylka nese v `base_fingerprint` otisk základu bez odchylek a se
starým otiskem se označí jako zastaralá.

GEO a Organismus se drží zvlášť a ECSS je další samostatná oblast.
Společná data všech projektů zůstávají v [../sdilene](../sdilene), katalog
ECSS tam nepatří, vlastní ho oblast ECSS a čte se přes adaptéry.
