# ECSS řez 1: katalog, převodník a adaptér do Organismu

Stav: první řez schválený k implementaci fáze 1A Janem 2026-12-15.
Plán je upravený podle Janových rozhodnutí o univerzálním jádru,
náhledových stupních a složení hlavního katalogu (sekce 0.1 a 0.4),
podle rozhodnutí Jana k nezávislému posouzení plánu (sekce 0.4),
podle rozhodnutí k fázi 1A (sekce 0.5) a podle rozhodnutí
o Inteligenci zvířat (sekce 0.6). Fáze 1B a 1C se bez
dalšího Janova pokynu a průběžného auditu nespouštějí. Východiskem je koncept ECSS v1.0, který
Jan řešil s GPT a předal jako `ECSS_Koncept_v1.0_0_d29s.md`. Koncept je
koncepční specifikace, číselné příklady v něm jsou kalibrační a herní návrhy,
ne vědecké normy. Nic z konceptu není rozhodnuté v repu, dokud to Jan
neschválí, s výjimkou bodů v sekci 0.1. Ucelený koncepční rámec po
sjednocení je v [KONCEPT_ECSS.md](KONCEPT_ECSS.md), tenhle plán drží
implementační podrobnosti, inventuru a číslované návrhy. Kde se
koncept ECSS v1.0 s plánem rozchází, například jedna vlastnost Pohyb
a strop 800 pro dílčí parametr, platí novější rozhodnutí v plánu.

## 0. Rozhodnutí, pracovní hodnoty a odklady

### 0.1 Rozhodnutí Jana

- ECSS je samostatný projekt ve Willage pro konfiguraci organismů
  (Jan, 2026-12-15).
- ECSS má v repu vlastní složku `ecss/` v kořeni vedle `geo/` a
  `organismus/` (Jan, 2026-12-15). Umístění není návrh k rozhodnutí.
- Cíl je převodník: nahrají se hodnoty organismu, převodník je univerzálně
  oskóruje a výsledek se transformuje do hodnot pro Willage nebo jinam.
  Organismy se tím organicky začlení do kategorií a hodnotových rozsahů a
  lze určit, kdo je na jaké škále v jakých parametrech lepší nebo
  vyspělejší. Vize je eliminovat nelogické lapsy (Jan, 2026-12-15).
- Převodník dává výchozí hodnotu, kterou je možné upravit, ale základ
  vychází z logického základu. Herně pak stačí doladit drobnosti
  (Jan, 2026-12-15).
- Do návrhu patří i již definované parametry z Organismu (Jan, 2026-12-15).
  Jejich inventura je v sekci 7.
- ECSS se postaví univerzálně, zatím bez závazného mapování na stupně.
  Mapování na stupně tam může být jako nezávazná prvotní hrubá kategorizace
  a orientační náhledové hodnoty pro porovnání s hodnotami z pravidel
  Dračího doupě. Teprve potom se mapuje na stupně nebo jinou škálu
  (Jan, 2026-12-15).
- Současný herní systém jede částečně na systému Dračího doupě, který není
  špatný, ale je orientovaný primárně na humanoidy. Z ECSS může vzniknout
  herní systém pro humanoidy i zvířata (Jan, 2026-12-15). První řez proto
  nesmí univerzální škály přizpůsobit humanoidním stupňům.
- Hlavní katalog tvoří 10 zástupců zvěře, průměrný člověk, člověk na
  lidském stropu a 9 top zástupců, referenčních specialistů pro strop
  800, celkem 21 entit (Jan, 2026-12-15; člověk na lidském stropu viz
  0.4, P5). Entity jsou vyjmenované v sekci 4.1, ostatní sekce na ni
  odkazují. Top zástupci jsou katalogové entity ve stejném rozvržení
  tvor v řádku a `metric_id` ve sloupcích, vstupují do transformací,
  kategorií, pořadí a validace stejně jako ostatní entity a jsou
  označení jako referenční specialisté s hodnotami `estimated`. Prostředí
  pohybu, které se na entitu nevztahuje, je neaplikovatelné.
- Pohyb se dělí na let, plavání a pohyb po zemi jako tři samostatné
  vlastnosti, ne jedna vlastnost Pohyb (Jan, 2026-12-15). Příklad je
  vydra: plave, ale i chodí po zemi, a v každém prostředí jinak.
  Srovnání, kategorie a pořadí se proto dělají zvlášť pro každé
  prostředí pohybu.
- Inteligence se dělí do dílčích parametrů, ne jeden kognitivní index
  (Jan, 2026-12-15): vnímání a pozornost, paměť, učení, řešení
  problémů, sociální komunikace, vztahy a sociální vazby, hloubka
  a abstraktní uvažování, prostorové uvažování, plánování a používání
  nástrojů. Každý parametr má vlastní metriku, kotvy, váhu a top
  zástupce, souhrnná Inteligence se dopočítává agregací.
- Skóre 430 průměrného člověka je celkový průměr souhrnné Inteligence
  z deseti dílčích parametrů, ne 430 v každém parametru a ne strop.
  Dílčí skóre člověka se liší podle parametru. Lidský strop, trénovaný
  a geniální jedinec, odpovídá stupni 18 v náhledové škále stupňů
  a platí pro souhrnnou Inteligenci, ne pro každý dílčí parametr
  zvlášť (Jan, 2026-12-15). Stupně dál jsou jen nezávazný orientační
  náhled pro porovnání s pravidly Dračího doupě.

### 0.2 Pracovní hodnoty a návrhy tohoto plánu

- Doladění nad výchozí hodnotou se ukládá jako evidovaná odchylka s důvodem,
  ne jako přepis výsledku. Validace označuje odchylky mimo kategorii nebo
  přes jiný druh na škále. Je to návrh tvaru, který plyne z Janova zadání,
  konkrétní meze v sekci 9 jsou k rozhodnutí.
- Kalibrační konvence konceptu, tedy kotvy 400, 700 a 800 a přírodní
  kalibrace čichu, sluchu, zraku a výbušnosti, Jan schválil jako pracovní
  konvenci prvního řezu (E1-01, sekce 0.5), ne jako biologická fakta.
  Inteligence elfa 500 a vyloučení síly skusu zůstávají návrhy v sekci 13.
- Hodnoty referenčních tvorů v `ReferenceCreatures` jsou pracovní testovací
  data. Plán je tak označuje všude, kde je používá.
- Všechny vzorce adaptéru, pásma kategorií a prahy validace v tomto plánu
  jsou pracovní návrhy první verze, dokud je Jan neschválí.

### 0.3 Výslovně odloženo

- Klasifikace původu, podobnostní klasifikace a hybridy z konceptu zůstávají
  návrh v dokumentu. První řez z nich bere jen to, co dávají samy škály a
  kategorie jako vedlejší produkt skóre, tedy pásmo vlastnosti a pořadí
  entit na škále.
- Stav jedince a kontextové vyhodnocení z konceptu. První řez pracuje jen se
  základním profilem entity, tedy druhovou úrovní, kterou dnes drží
  definice druhu v Organismu.
- Parametry modulů M07 až M20, které v kódu zatím neexistují. Jsou
  vyjmenované v sekci 7.8 jako odložené.
- Konečný výběr biologických specialistů jako referencí 800 pro čich,
  sluch, zrak a výbušnost. Slon (Čich), gepard (Výbušnost), sova (Zrak)
  a netopýr (Sluch) jsou v prvním řezu jen pracovní kalibrace, viz
  E1-03. Kotvy jsou data modelu s vlastní proveniencí (P1), konečné
  referenční entity a jejich surové hodnoty doplní samostatný krok.
- Uživatelské rozhraní katalogu, editor entit a vizualizace škál. První řez
  je datový a výpočetní, výstupem je generovaný přehled v textu.
- Napojení na Godot, server a produkční svět. Generované presety první řez
  jen připraví a ověří proti testům Organismu.
- Závazné mapování univerzálního skóre na stupně atributů nebo jinou herní
  škálu a pravidla herního systému odvozená z ECSS. V prvním řezu jsou
  stupně jen nezávazný náhled v adaptéru a přehledu, viz sekce 7.2 a
  návrh E1-06.
- Další zástupci mimo hlavní katalog z prototypu v Google Tabulkách:
  skřet, elf, kočka, pes a vydra na listu rozšíření a pět evropských
  vrcholových predátorů a pět domácích zvířat na listu dalších
  zástupců. Nevstupují do kategorií, pořadí ani validace hlavního katalogu. Při
  fixních kotvách podle sekce 5.2 je skóre entity stejné, ať je
  v katalogu, nebo ne. Samostatná transformace dalších zástupců
  v prototypu má smysl jen tehdy, když prototyp počítá z rozložení
  katalogu, což ověřuje povinný krok v sekci 15 (P4). Vydra je na rozšíření jako příklad
  tvora se dvěma prostředími pohybu. Top zástupci a člověk na lidském stropu odložením
  nejsou, patří do hlavního katalogu podle sekce 4.1.
  List top zástupců v prototypu drží mapování parametrů na top
  zástupce a řádky entit napojené vzorci na hlavní katalog, aby
  nevznikly dvě verze hodnot.

### 0.4 Rozhodnutí Jana k posouzení plánu

Jan 2026-12-15 schválil tyto návrhy z nezávislého posouzení plánu.
Ostatní sekce na ně odkazují značkou P1 až P8.

- **P1 Surové hodnoty top zástupců a kotva 800** (Jan, 2026-12-15).
  Gepard, sokol a delfín mají v katalogu skutečné surové hodnoty. Kotva
  800 je data modelu s vlastní proveniencí a nepochází z odhadu entity,
  takže změna odhadu top zástupce neposune skóre ostatních entit.
  Dílčí metrika nad kotvou je u biologického profilu povolená,
  normalizace ji ořízne. Strop 800 platí pro skóre vlastnosti, ne pro
  dílčí metriku.
- **P2 Neaplikovatelnost jen u prostředí pohybu** (Jan, 2026-12-15).
  Neaplikovatelná je jen vlastnost prostředí pohybu a nesnižuje pokrytí.
  U Inteligence a ostatních vlastností se hodnota nevynechává, zapisuje
  se jako nízká, nebo jako neznámá, která snižuje pokrytí. Příklad:
  používání nástrojů u zvířat.
- **P3 Presety bez změny veřejného povrchu Organismu** (Jan, 2026-12-15).
  V prvním řezu se presety generují do testovacího projektu jako náhrada
  `ReferenceCreatures`, nebo jako `internal` typy. Veřejný povrch Organismu
  se nemění. Veřejné presety se řeší až později s vlastním záznamem
  v `organismus/ZASADY_API.md`.
- **P4 Ověření vzorců prototypu** (Jan, 2026-12-15). Před převzetím čísel
  z prototypu v Google Tabulkách se ověří jeho vzorce. Pokud transformace
  používají min, max nebo percentil přes katalog, přestaví se na fixní
  kotvy. Je to povinný krok, viz sekce 15.
- **P5 Člověk na lidském stropu** (Jan, 2026-12-15). Hlavní katalog
  dostává entitu člověk, lidský strop, se souhrnnou Inteligencí asi 633,
  tedy stupněm 18 v náhledu, jako referenční entitu pro učení, hloubku
  a abstraktní uvažování a plánování. Hlavní katalog má 21 entit.
- **P6 Pracovní kalibrace specialistů** (Jan, 2026-12-15). Slon pro Čich
  a gepard pro Výbušnost jsou pracovní kalibrace, ne konečný výběr
  specialistů, viz E1-03. Kolibřík se přesouvá na obratnost ve vzduchu
  pod vlastností Let. Top zástupce pozemní Obratnosti je otevřený, viz
  E1-16. Tabulka 4.1 uvádí i top zástupce Inteligence a pracovní top
  zástupce Zraku a Sluchu.
- **P7 SpeciesId průměrného člověka** (Jan, 2026-12-15). Zůstává `clovek`,
  shodně s testy Organismu.
- **P8 Zúžení fáze 1A** (Jan, 2026-12-15). Fáze 1A je zúžené jádro
  s 5 entitami. Plná sada vlastností a entit se přesouvá do fáze 1C.
  Konečný výběr vlastností a entit schválil Jan v sekci 0.5, včetně
  přidání Odolnosti a odložení Obratnosti do 1C.

### 0.5 Rozhodnutí Jana k fázi 1A

Jan 2026-12-15 rozhodl:

- **E1-01 schváleno.** Kalibrační kotvy člověk kolem 400, humanoidní
  extrém 700, biologický specialista 800, anomálie 801 až 999 a 1000
  jako absolutní teoretická hranice, s přírodní kalibrací čichu, sluchu,
  zraku a výbušnosti, platí jako pracovní konvence prvního řezu.
- **E1-05 schváleno.** Souhrnné skóre se počítá váženým průměrem
  dílčích skóre. Minimální pokrytí plnohodnotného skóre je 0,6, pod ním
  je skóre provizorní a vždy nese pokrytí.
- **Výběr fáze 1A schválený s úpravou.** Vlastnosti 1A jsou Síla,
  Pohyb po zemi, Odolnost, Inteligence a Čich. Odolnost je přidaná do
  1A, Obratnost přijde až v 1C po rozhodnutí top zástupce pozemní
  Obratnosti (E1-16). Entity 1A jsou jelen evropský, zajíc polní,
  vlk obecný, průměrný člověk a člověk na lidském stropu. Let a plavání
  se v 1A testují jen mechanismem neaplikovatelného prostředí na
  testovacích datech.
- **E1-16 až E1-22 podle doporučení plánu.** Jan nechal doporučené
  postupy: E1-16 top zástupce pozemní Obratnosti zůstává k výběru před
  1C a Obratnost proto není v 1A; E1-17 plavci se vyjmenují před 1C a
  chybějící data plavání budou neznámá hodnota, ne neaplikovatelné
  prostředí; E1-18 varování přes jiný druh se v 1B počítá vůči entitám,
  které nejsou referenční specialisté; E1-19 vnímání a pozornost
  v Inteligenci znamená zpracování podnětů bez dosahu a citlivosti
  smyslů; E1-20 meze aditivních odchylek v 1B jsou do 5 procentních
  bodů bez varování, 5 až 15 varování a nad 15 schválení Jana;
  E1-21 náhled stupňů v 1B ořezává na 1 až 32 a stupeň 0 zůstává jen
  hodnotou Organismu mimo náhled, upřesněno rozhodnutím Q6 v sekci 0.7:
  stupeň 0 dává náhled jen Inteligenci entity se štítkem `bez_mozku`; E1-22 id entity člověk na lidském
  stropu je `clovek_lidsky_strop` bez presetu Organismu.
- **Implementace 1A spuštěná.** Jan nařídil rozhodnutí zapsat do plánu
  a implementovat fázi 1A. Průběžný audit po 1A zůstává branou před 1B.

### 0.6 Rozhodnutí Jana o Inteligenci zvířat

Jan 2026-12-15 rozhodl, závazně pro ECSS:

- U zvířat stačí definovat samostatné stupnice dílčích schopností
  Inteligence, tedy vnímání a pozornost, paměť, učení, řešení
  problémů, sociální komunikace, vztahy a sociální vazby, hloubka
  a abstraktní uvažování, prostorové uvažování, plánování a používání
  nástrojů, protože ty řídí chování. Dílčí parametry, jejich skóre
  a pořadí mezi zvířaty se zachovávají.
- Souhrnná Inteligence zvířete jako číslo srovnatelné s člověkem
  potřeba není. Souhrn u zvířete slouží jen jako kategorie pro pořadí
  mezi zvířaty a pro odvození náhledového stupně, ne jako srovnání
  s člověkem ani jako humanoidní škálování.
- Náhledový stupeň Inteligence je u zvířat výchozě 1 a u živočichů
  bez mozku 0. Obyčejná zvířata se v rozsahu stupňů 1 až 3
  neškálují, vlk i ostatní obyčejná zvířata zůstávají na stupni 1.
  Vyšší stupeň zvířete je jen manuálně nastavená výjimka, například
  delfín na stupni 8.
- Inteligence se jako souhrn rozlišuje u humanoidů nebo tam, kde se
  manuálně nastaví. Humanoidé s nízkou Inteligencí stupňů 1 až 3
  jsou na hraně zvířecího chování. Průměrný člověk má souhrnnou
  Inteligenci 430 jako celkový průměr deseti dílčích parametrů a
  lidský strop, trénovaný a geniální jedinec, odpovídá stupni 18.
- Pořadí zavedení je nejdřív prototyp v Google Tabulkách a až po
  odladění v tabulce kód. Rozhodnutím Q4 a Q6 v sekci 0.7 už adaptér
  dává náhledový stupeň Inteligence 1 všem ne-humanoidům bez výjimky
  a stupeň 0 entitě se štítkem `bez_mozku`. Manuální výjimky a zbytek
  provedení čekají na odladění v tabulce, viz E1-28.

### 0.7 Rozhodnutí Jana k nálezům auditu kódu 1A a 1B

Jan 2026-12-15 rozhodl k nálezům nezávislého auditu commitu `0555642`.
Všechny body schválil podle návrhu.

- **Q1 Strop skóre vlastnosti.** Vyhodnocení ořízne skóre vlastnosti
  nad stropem entity, humanoid 700 a biologický profil 800, na strop
  a označí ho příznakem s původní hodnotou. Chyba validace zůstává jen
  u entity bez `allow_anomaly`, která není biologický referenční
  specialista. Pracovní výklad k potvrzení Janem: biologický
  specialista je entita s `is_reference_specialist` a bez
  `is_humanoid` a dostane jen informaci `property_ceiling_clipped`;
  humanoid nad 700 je chyba i jako referenční jedinec, protože 700 je
  definice humanoidního extrému; entita s `allow_anomaly` má strop
  1000 a pod 800 se neořezává. Dílčí metrika nad kotvou zůstává
  povolená (P1).
- **Q2 Data Čichu.** Práh detekce pachu a index rozlišování pachů byly
  v katalogu 1A u všech pěti entit prohozené mezi metrikami. Hodnoty
  jsou vrácené do správných metrik jako pracovní odhad. Konkrétní
  čísla ověřená nejsou a pro vlka, jelena ani zajíce doložená nejsou.
  Citace v katalogu jsou orientační: Walker et al. 2006 měří prahy
  u psa, přehled Wackermannová et al. 2016 uvádí, že rozdíl psa
  a člověka závisí na látce a metodice. U obou lidí je prohození
  odvozené z konzistence celého sloupce, ne ze zdroje. Vlk, jelen a zajíc
  nesou štítek `makrosmatik` a test hlídá, že každý makrosmatik má
  Čich i práh detekce lepší než člověk a vlk Čich vyšší než jelen.
- **Q3 Pád generátoru jedinců.** Rozsah individuality počítá dolní
  i horní mez z indexu ořezaného na strop, takže metrika nad stropem
  generátor neshodí. Index v rozsahu zůstává původní hodnotou.
- **Q4 Náhled Inteligence zvířat.** Do vyřešení E1-28 dává adaptér
  náhledový stupeň Inteligence 1 všem ne-humanoidům bez výjimky.
- **Q5 Rozsahy individuality.** Trojúhelníkové rozdělení ze dvou
  rovnoměrných losů, společný faktor váhou 0,6, dílčí odchylka
  parametru váhou 0,4 a šířky rozptylů 40 až 50 bodů jsou pracovní
  hodnoty zapracované v kódu 1A, ne doladěná kalibrace. Platí novější
  směr bodu 1 sekce 15, E1-34 až E1-36 jsou s ním srovnané.
- **Q6 Stupeň 0 v náhledu.** Náhled dává stupeň 0 jen Inteligenci
  entity se štítkem `bez_mozku`, jinak se všechny náhledy ořezávají
  na 1 až 32.
- **Q7 Provenience kotev.** Kotvy modelu nesou provenienci pracovní
  odhad, úroveň podle E1-01, surová hodnota neschválená. E1-01 schválil
  význam úrovní 400, 700, 800 a 1000, ne konkrétní surová čísla. Kotvy
  700 Síly a Odolnosti jsou odvozené mechanicky jako kotva 800 děleno
  1,44, kotvy 700 dílčích parametrů Inteligence jako kotva 800 krát 7/8.
  Kotvy 1000 Síly a Odolnosti jsou kotva 800 krát 5/3 a všechny kotvy
  Inteligence leží na přímce surová hodnota = skóre krát 100/430.
- **Audit po Q1 až Q7** (2026-12-15). Nezávislý audit potvrdil Q1, Q3,
  Q4, Q6 a Q7 v kódu a testech. Opraveno: duplicitní varování
  `range_ceiling_clipped` u vlastnosti už oříznuté stropem, pravdivější
  provenience dat Čichu a kotev 1000 a Inteligence, zastaralé věty
  v konceptu a README. Hodnoty Čichu u člověka zůstávají pracovní
  odhad k potvrzení Janem.
- **Drobnosti.** Generované presety se zaokrouhlují na 4 desetinná
  místa bez šumu plovoucí čárky. Porovnání požadavků nástroje
  s profilem tvora v konceptu a studii je doporučení ZBR-02, ne
  rozhodnutí.
- **Otisk vstupů a regenerace** (Jan, 2026-12-15 09:17). Otisk vstupů
  generovaných výstupů zahrnuje vše, co výstup ovlivňuje, kanonicky
  serializované, odchylka nese otisk základu bez odchylek a se starým
  otiskem je zastaralá, a výstupy se přegenerují jen oficiálním
  příkazem `dotnet run --project cs/Willage.Ecss.Tests -- --regeneruj`.

## 1. Ověřený stav repa

Ověřeno čtením kódu a během testů na větvi `ecss-rez-1` z mainu `442f3f6`.

- Struktura po úklidu: `geo/`, `organismus/`, `sdilene/`, kód v `cs/`.
  GEO a Organismus se drží zvlášť, společná data mají vlastní místo
  `sdilene/` s pravidly v `sdilene/README.md`.
- Organismus je obecný model, konkrétní organismus určuje konfigurace.
  Definici druhu drží `OrganismDefinition` v `cs/Willage.Organism`:
  `SpeciesId`, `SpeciesIdentity` (M01), `SpeciesAttributes` (M02) a
  volitelně `SpeciesAnatomy` (M02), `SpeciesNeeds` (M03),
  `SpeciesNutrition` (M03), `SpeciesPerception` (M04) a `SpeciesMovement`
  (M05), plus deklarace modulů. Rozhodování a provádění činností mají
  vlastní konfigurace `DecisionConfiguration` a `ActivitiesConfiguration`
  (M06), které nejsou součástí `OrganismDefinition`.
- V kódu existují moduly M01 až M06 v rozsahu řezů 1 až 5. Moduly M07 až
  M20 existují jen jako specifikace ve složkách `organismus/M07_...` až
  `organismus/M20_...`, kód pro ně není.
- Referenční tvorové jsou v `cs/Willage.Organism.Tests/ReferenceCreatures.cs`:
  jelen evropský, zajíc polní, vlk obecný, člověk a skřet. Soubor sám říká,
  že jde o pracovní testovací data, ne závazné herní hodnoty. Dnes jsou to ručně psané hodnoty přímo v testech, bez provenience a bez
  kontroly vzájemných pořadí mezi druhy. Testy načítají druhy pod
  `SpeciesId` `jelen_evropsky`, `zajic_polni`, `vlk_obecny`, `clovek` a `skret`.
- Veřejný povrch `Willage.Organism` je v `organismus/ZASADY_API.md` přesný výčet
  veřejných typů. Projekt dnes nemá žádná data druhů ani složku presetů,
  referenční druhy žijí jen v testech a `Willage.Organism.Tests` vidí
  vnitřní typy přes `InternalsVisibleTo`.
- Atributy M02 jsou celočíselné stupně. Sada zvířete je Síla, Obratnost,
  Odolnost a Inteligence, sada humanoida přidává Charisma a Vzhled.
  Potvrzený rozsah stupňů je 1 až 32, vytrvalost zvířat má stejnou mez.
- Zásady API Organismu jsou závazné v `organismus/ZASADY_API.md`:
  konfigurace jako data, úzké kontrakty modulů, veřejný povrch vyjmenovaný.
  ECSS do veřejného povrchu Organismu nesmí přidat nic bez záznamu tamtéž.
- Baseline: testy organismu `OK 2103, chyb 0` vlastním během před psaním
  tohoto plánu.
- Plán řezu 6 M06 je doporučující, ne závazný, a jeho implementace je
  odložená. ECSS je jeden z navazujících bodů a na řezu 6 nezávisí.

## 2. Cíl a principy převodníku

Tok dat prvního řezu:

```text
surové hodnoty entity s proveniencí
  -> normalizace dílčích metrik na skóre 0 až 1000
  -> agregace do souhrnných vlastností a kategorií
  -> adaptér do výchozích hodnot cílového systému
  -> evidované herní odchylky nad výchozími hodnotami
  -> generovaný preset cílového systému a přehled škál
  -> nezávazný náhled stupňů pro porovnání s pravidly, mimo univerzální jádro
```

Principy převzaté z konceptu jako návrh:

1. Surová hodnota není skóre. Hmotnost v kg, rychlost v m/s a dosah zraku
   v m zůstávají v přirozených jednotkách.
2. Každá dílčí metrika má vlastní normalizaci s vlastními kotvami a verzí
   modelu. Jeden univerzální vzorec pro různé veličiny neexistuje.
3. Skóre různých vlastností nejsou automaticky vzájemně srovnatelná. Síla
   500 a inteligence 500 jsou polohy na různých škálách.
4. Souhrnná vlastnost se počítá z dílčích parametrů, nepřiděluje se ručně.
5. Neznámá hodnota není nula. Chybějící údaj je viditelný, snižuje pokrytí
   profilu a bez pravidla nesnižuje skóre.
6. Každá hodnota nese provenienci a stav důkazu: měřená, odhadnutá nebo
   smyšlená. Odhad se nesmí tvářit jako měření.
7. Adaptér výchozí hodnoty jen odvozuje, zdrojový profil ECSS nepřepisuje.
   Herní doladění je odchylka nad výchozí hodnotou, viz sekce 9.
8. Generovaný preset je jediná cesta hodnot druhů do Willage, v prvním
   řezu jen do testů Organismu (P3). Ruční přepis
   generovaného výstupu mimo odchylky je zakázaný a kontrola regenerace ho
   odhalí, viz sekce 10.
9. Pohyb není jedna schopnost. Pohyb po zemi, let a plavání jsou tři
   samostatné vlastnosti s vlastními dílčími parametry, kotvami,
   kategoriemi a pořadím. Rychlost letu sovy se nesrovnává s rychlostí
   běhu koně a rychlost plavání vydry neříká nic o jejím pohybu po zemi.
10. Univerzální jádro ECSS nezná stupně atributů ani jinou herní škálu.
   Stupně 1 až 32 jsou jen nezávazná hrubá kategorizace a orientační
   náhled v adaptéru nebo přehledu pro porovnání s hodnotami z pravidel
   Dračího doupě. Změna herní škály nesmí vyžadovat změnu katalogu,
   kotev ani univerzálního skóre.

Důsledek pro lapsy: pořadí druhů na každé škále určuje surová hodnota a
kalibrace, ne odhad při psaní presetu. Nový druh se zařadí sám podle svých
hodnot. Odchylka, která organismus posune mimo jeho kategorii nebo přes jiný
druh na škále, se při validaci označí a musí být vědomé rozhodnutí.

## 3. Umístění a projekty

Rozhodnuté umístění: vlastní složka `ecss/` v kořeni repa vedle `geo/` a
`organismus/`, s `ecss/README.md` jako indexem oblasti a odkazem
z kořenového `README.md`. Kód podle zvyklosti repa zůstává v `cs/` a index
oblasti na něj odkazuje, stejně jako u GEO a Organismu.

Navržené rozložení uvnitř oblasti:

| Místo | Obsah |
| --- | --- |
| `ecss/README.md` | Index oblasti, stav a odkazy. |
| `ecss/PLAN_ECSS_REZ1.md` | Tento plán. |
| `ecss/model/` | Definice vlastností, dílčích metrik, kotev a agregačních pravidel jako data, verzovaná. |
| `ecss/katalog/` | Entity katalogu, jeden soubor na entitu, surové hodnoty s proveniencí. |
| `ecss/odchylky/` | Herní odchylky nad výchozími hodnotami, jeden soubor na cílový systém a entitu. |
| `ecss/generovano/` | Generovaný přehled škál a kategorií pro čtení lidmi. Negeneruje se ručně. |
| `cs/Willage.Ecss/` | Jádro převodníku: katalog, normalizace, agregace, validace. Bez závislosti na Organismu i enginu. |
| `cs/Willage.Ecss.Willage/` | Adaptér do Organismu a generátor presetů. Závisí na jádru ECSS a na `Willage.Organism`. |
| `cs/Willage.Ecss.Tests/` | Testy jádra, adaptéru, generátoru a scénáře. |

Směr závislostí je jednosměrný a bez cyklu: jádro ECSS nezná Organismus,
adaptér zná obojí, Organismus nezná ECSS. Generované presety jsou data a
kód v Organismu, ne závislost Organismu na ECSS za běhu. Tím zůstává ECSS
použitelné i pro jiný systém, který si napíše vlastní adaptér, a Organismus
si drží závazné zásady API beze změny.

Formát dat katalogu, modelu a odchylek je v návrhu JSON, stejně jako
společné tabulky v `sdilene/`. Katalog ECSS do `sdilene/` nepatří: má
vlastníka, kterým je oblast ECSS, a čtenáře přes adaptéry. Do `sdilene/`
by patřila až data, která čte více oblastí přímo, což u katalogu není
záměr.

## 4. Rozsah prvního řezu

První řez obsahuje:

- katalog entit se surovými hodnotami v přirozených jednotkách a
  proveniencí každé hodnoty,
- definice vlastností a dílčích metrik pro parametry, které Organismus už
  používá, viz inventura v sekci 7,
- normalizaci dílčích metrik na skóre 0 až 1000 kusově lineární
  interpolací mezi kotvami, se směrem metriky,
- agregaci dílčích skóre do souhrnné vlastnosti s vahami, pokrytím a
  označením provizorního skóre při neúplném profilu,
- kategorie jako pásma skóre vlastnosti a pořadí entit na škále jako
  vedlejší produkt skóre, u pohybu zvlášť pro pohyb po zemi, let a
  plavání,
- adaptér do výchozích hodnot Organismu pro parametry z inventury, bez
  závazného mapování na stupně,
- nezávazný náhled stupňů 1 až 32 vedle univerzálního skóre pro hrubou
  kategorizaci a porovnání s pravidly Dračího doupě,
- evidované herní odchylky nad výchozími hodnotami s validací proti
  kategoriím a pořadím na škálách,
- validaci proti lapsům a rozsahům, viz sekce 8,
- generování presetů Organismu a přehledu škál, deterministicky a
  s kontrolou regenerace,
- hlavní katalog 21 entit podle sekce 4.1 s pracovními a odhadnutými
  hodnotami označenými podle provenience, v plném rozsahu až ve fázi 1C
  (P8),
- scénáře a testy podle sekce 11.

První řez neobsahuje věci ze sekce 0.3. Zejména neobsahuje klasifikaci
původu, podobnost, hybridy, stav jedince, kontext, editor ani napojení na
Godot.

### 4.1 Hlavní katalog: 10 zástupců zvěře, průměrný člověk, lidský strop a top zástupci

Hlavní katalog je zvolený tak, aby pokrýval škály vlastností a parametry
Organismu, ne aby byl úplným katalogem zvěře. Má 21 entit, 10 plus 1 plus 1 plus 9:

| Entita | Proč je v hlavním katalogu |
| --- | --- |
| jelen evropský | velký býložravec z referenčních tvorů, pohyb, zrak a výživa |
| zajíc polní | malá kořist, sprint, výbušnost a obratnost |
| vlk obecný | predátor z referenčních tvorů, vytrvalost, čich a lov |
| medvěd hnědý | horní část škály síly a čichu, velká hmotnost |
| liška obecná | menší predátor, obratnost, sluch a čich |
| divoké prase | silný všežravec, čich a odolnost |
| srnec obecný | menší spárkatá zvěř, sprint a zrak |
| kůň domácí | velký býložravec, síla, pohyb a vytrvalost |
| sova pálená | noční specialista, pracovní top zástupce Zraku (P6), i sluch, top zástupce Inteligence pro vnímání a pozornost, létající zástupce |
| netopýr | pracovní top zástupce Sluchu (P6), top zástupce Inteligence pro prostorové uvažování, malá hmotnost a obratnost |
| průměrný člověk | kalibrační reference lidské škály, `SpeciesId` `clovek` (P7), cíle Síla 400 a souhrnná Inteligence 430 jako celkový průměr deseti dílčích parametrů, návrhy E1-01 a E1-02 |
| člověk, lidský strop | referenční entita trénovaného a geniálního jedince (P5), souhrnná Inteligence asi 633, stupeň 18 v náhledu, top zástupce Inteligence pro učení, hloubku a abstraktní uvažování a plánování |
| slon africký | top zástupce Síly, pracovní kalibrace Čichu (P6), top zástupce Inteligence pro paměť a vztahy a sociální vazby |
| gepard | top zástupce běhu a sprintu, pracovní kalibrace Výbušnosti (P6), skutečné surové hodnoty (P1) |
| pštros dvouprstý | top zástupce chůze a Pohybu po zemi |
| velbloud jednohrbý | top zástupce vytrvalosti a Odolnosti |
| kolibřík | top zástupce obratnosti ve vzduchu pod vlastností Let (P6) |
| rorýs obecný | top zástupce Letu |
| sokol stěhovavý | top zástupce maximální rychlosti letu, skutečné surové hodnoty (P1) |
| delfín skákavý | top zástupce Plavání, top zástupce Inteligence pro sociální komunikaci, pozemní pohyb neaplikovatelný, skutečné surové hodnoty (P1) |
| vrána obecná | top zástupce Inteligence pro řešení problémů a používání nástrojů mezi zvířaty |

Sova a netopýr mají v hlavním katalogu pozemní i letové hodnoty zvlášť.
Jejich dřívější rychlosti v prototypu byly rychlosti letu zapsané
v pozemních metrikách, což je přesně laps, který rozdělení pohybu
odstraňuje. Plavecké hodnoty mají zástupci, kteří plavou, ostatním
zůstává plavání prázdné jako neaplikovatelné. Které entity hlavního
katalogu plavou, je otevřené, viz E1-17. Vydra není v hlavním
katalogu; v prototypu je na listu rozšíření jako příklad tvora,
který plave i chodí po zemi a v každém prostředí má jiný výkon.
Top zástupci jsou referenční specialisté s hodnotami `estimated`, viz sekce
0.1. Gepard, sokol a delfín mají v katalogu skutečné surové hodnoty
sprintu, střemhlavého letu a plavání (P1). Kotva 800 je data modelu
s vlastní proveniencí a nepochází z odhadu entity. Dílčí metrika nad
kotvou je u biologického profilu povolená a normalizace ji ořízne na
skóre nejvyšší kotvy metriky. Strop 800 platí pro skóre vlastnosti, ne
pro dílčí metriku. Top zástupce pozemní Obratnosti je otevřený, viz
E1-16. Výr a orel, top zástupci vnímání v prototypu, v hlavním katalogu
nejsou, vnímání a pozornost v něm zastupuje sova.

Jelen, zajíc, vlk a člověk přebírají pracovní hodnoty z
`ReferenceCreatures`, označené jako odhadnuté. Průměrný člověk má `SpeciesId`
`clovek` shodné s testy Organismu (P7). Člověk na lidském stropu je referenční
entita, jeho id a případný preset jsou otevřené, viz E1-22. Ostatní zástupci mají
v prototypu odhadnuté hodnoty typických dospělých jedinců, také označené
jako odhadnuté. Žádná hodnota hlavního katalogu se nevydává za měření, dokud
k ní není doložený zdroj. Skřet, elf, kočka a pes z dřívějšího prototypu
jsou rozšíření mimo hlavní katalog, ne součást hlavního srovnání.

## 5. Datový model

### 5.1 Entity a surové hodnoty

Entita katalogu je druhový profil. Nese stabilní id ve tvaru snake_case
shodné s `SpeciesId` Organismu, zobrazované jméno, typ entity (reálný druh,
humanoidní druh, smyšlená entita), štítky a surové hodnoty dílčích metrik.

Každá surová hodnota nese:

| Pole | Význam |
| --- | --- |
| `metric_id` | Identifikátor dílčí metriky z definice modelu. |
| `value` | Surová hodnota v přirozené jednotce metriky. |
| `unit` | Jednotka, musí odpovídat definici metriky. |
| `evidence_status` | `measured`, `estimated` nebo `fictional`. |
| `source` | Zdroj údaje nebo měření, u odhadu a smyšlené hodnoty důvod. |
| `method` | Metodika nebo měřicí protokol, pokud existuje. |
| `population`, `sex`, `age` | Populace, pohlaví a věk, pokud jsou relevantní. |
| `condition` | Podmínky měření, pokud jsou relevantní. |
| `uncertainty` | Nejistota nebo interval, pokud je známá. |
| `model_version` | Verze modelu, vůči které byla hodnota zapsaná. |

Chybějící metrika v entitě znamená neznámou hodnotu. Nezapisuje se nula a
nevyplňuje se odhad bez označení `estimated`.

U pohybu se navíc rozlišuje neaplikovatelné prostředí. Tvor, který
nelétá, nemá let nula ani neznámý let, let se na něj nevztahuje.
Totéž platí pro plavání a v krajním případě i pro pohyb po zemi.
Aplikovatelnost prostředí pohybu nese entita jako štítky prostředí,
například pohyb po zemi, let a plavání, a definice vlastnosti pohybu
se vyhodnocuje jen pro aplikovatelná prostředí. Neaplikovatelná
vlastnost nemá skóre, kategorii ani pořadí a nesnižuje pokrytí
profilu. Neznámá hodnota v aplikovatelném prostředí pokrytí snižuje
jako každá jiná chybějící metrika. Neaplikovatelnost platí jen pro
prostředí pohybu (P2). U ostatních vlastností se hodnota nevynechává,
zapisuje se jako nízká, nebo jako neznámá, která snižuje pokrytí.

### 5.2 Definice modelu

Model je data, ne kód. Definice dílčí metriky nese id, vlastnost, do které
patří, jednotku, směr (vyšší je lepší, nižší je lepší, optimální interval,
kategorická), povolený rozsah surové hodnoty a normalizační kotvy jako
dvojice surová hodnota a skóre. Definice vlastnosti nese dílčí metriky,
váhy a agregační metodu. Výchozí agregační metoda je vážený aritmetický
průměr, geometrický průměr a minimum jsou povolené volby definice
vlastnosti, ne skrytá chování kódu.

Kotvy musí být monotónní podle směru metriky a skóre kotev v rozsahu 0 až
1000. Normalizace je kusově lineární interpolace mezi sousedními kotvami,
mimo krajní kotvy se výsledek omezí na skóre krajní kotvy, dokud definice metriky výslovně nepovolí extrapolaci do anomálního pásma.
Kotvy jsou data modelu s vlastní proveniencí, ne hodnoty převzaté
z odhadu konkrétní entity (P1). Každá kotva proto nese surovou hodnotu,
skóre, stav důkazu, zdroj a volitelnou metodiku. Pracovní kotva
označená `estimated` se nesmí číst jako měření a skutečná surová
hodnota entity se od stavu důkazu kotvy odlišuje. Surová hodnota nad
nejvyšší kotvou je u biologického profilu platná a zůstává v katalogu
beze změny.

### 5.3 Výsledek vyhodnocení

Vyhodnocení entity vrací pro každou dílčí metriku skóre nebo neznámou
hodnotu a pro každou vlastnost souhrnné skóre, pokrytí profilu, kategorii a
verzi modelu. Provizorní skóre z neúplného profilu se počítá jen ze známých
složek a vždy nese pokrytí. Hranice minimálního pokrytí pro plnohodnotné
skóre je návrh k rozhodnutí v sekci 13. Pokrytí se počítá zvlášť pro
každou vlastnost, u pohybu tedy zvlášť pro pohyb po zemi, let a
plavání, a neaplikovatelné prostředí do pokrytí nevstupuje. Vydra tak
může mít plné pokrytí pozemního pohybu i plavání a žádné pokrytí
letu, protože let se na ni nevztahuje, ne protože by údaj chyběl.

### 5.4 Typy jádra

Názvy typů anglicky, popisy a XML dokumentace česky, podle pravidel repa.
Navržený veřejný povrch jádra prvního řezu, vyjmenovaný celý:

- `EcssCatalog`, `EcssEntity`, `RawObservation`, `EvidenceStatus`
- `MetricDefinition`, `MetricDirection`, `NormalizationAnchor`,
  `MetricWeight`, `PropertyDefinition`, `AggregationMethod`, `EcssModel`
- `EcssEvaluator`, `EntityEvaluation`, `MetricScore`, `PropertyScore`
- `EcssValidator`, `ValidationIssue`, `ValidationSeverity`, `EcssJson`
- `ScoreCategory` a pásma kategorií jako data modelu

Adaptér a odchylky:

- `WillageAdapter`, `WillagePreset`, `AdapterVersion`
- `GameDeviation`, `DeviationKind`, `DeviationSet`
- `PresetGenerator`, `GenerationReport`

Přesné signatury jádra 1A jsou zapsané zde před kódem, aby audit měl co
ověřovat:

```csharp
public static class EcssJson
{
    public static EcssModel LoadModel(string path);
    public static EcssCatalog LoadCatalog(string directory);
    public static string SerializeEvaluations(
        IReadOnlyList<EntityEvaluation> evaluations);
}

public static class EcssEvaluator
{
    public static IReadOnlyList<EntityEvaluation> Evaluate(
        EcssCatalog catalog, EcssModel model);
}

public static class EcssValidator
{
    public static IReadOnlyList<ValidationIssue> Validate(
        EcssCatalog catalog, EcssModel model);
}
```

Datové typy jsou neměnné záznamy s pojmenovanými vlastnostmi podle
sekcí 5.1 a 5.2. Chybějící dílčí skóre i souhrnné skóre se zapisuje
jako `null`, nikdy jako `NaN`. Neaplikovatelné prostředí pohybu má
`IsApplicable` false, skóre, kategorii i pořadí `null` a pokrytí 0,
které do žádného souhrnu nevstupuje. Remíza v pořadí dává stejné
pořadí a výstup se řadí deterministicky podle id entity a vlastnosti.
Směry optimální interval a kategorická metrika jsou v 1A výslovně
odložené: validace je odmítne chybou, dokud je nedefinuje další krok. Veřejný povrch Organismu se prvním
řezem nemění (P3). Generované presety vznikají v testovacím projektu
jako náhrada `ReferenceCreatures`, nebo jako `internal` typy, a používají jen
existující veřejné typy definic druhů. Veřejné presety v Organismu
přijdou až s vlastním záznamem v `organismus/ZASADY_API.md`.

## 6. Vlastnosti a dílčí metriky prvního řezu

Vlastnosti vycházejí z konceptu a z parametrů Organismu. První řez definuje
tyto vlastnosti:

| Vlastnost | Dílčí metriky, příklad jednotek | Kalibrace, návrh |
| --- | --- | --- |
| Síla | síla horní části těla N, síla dolní části těla N, tahová síla N, tlaková síla N, nosnost kg | lidská, průměrný člověk kolem 400 |
| Obratnost | změna směru s, stabilita, koordinace, přesnost pohybu, reakce s | lidská |
| Odolnost | doba udržení zátěže h, pokles výkonu v čase, rychlost zotavení, opakovatelnost výkonu | lidská |
| Inteligence | vnímání a pozornost, paměť, učení, řešení problémů, sociální komunikace, vztahy a sociální vazby, hloubka a abstraktní uvažování, prostorové uvažování, plánování, používání nástrojů, vše index | lidská u humanoidů, průměrný člověk souhrn 430 jako celkový průměr, ne v každém parametru, lidský strop souhrnu stupeň 18 asi 633, elf 500 jako návrh; u zvířat samostatné stupnice dílčích schopností a souhrn jen jako kategorie, náhledový stupeň výchozě 1, bez mozku 0, vyšší stupeň jen manuální výjimkou |
| Charisma a Vzhled | jen humanoidní sada atributů, dílčí metriky zatím odhadové | lidská, jen humanoidi |
| Pohyb po zemi | rychlost chůze m/s, rychlost běhu m/s, rychlost sprintu m/s, rychlost poklusu m/s, rychlost na delší dráze m/s, akcelerace po zemi m/s² | přírodní i lidská podle metriky |
| Let | rychlost cestovního letu m/s, maximální rychlost letu m/s, akcelerace ve vzduchu m/s², vytrvalost letu h, obratnost ve vzduchu | přírodní, specialista nejvýše 800 |
| Plavání | rychlost cestovního plavání m/s, maximální rychlost plavání m/s, akcelerace ve vodě m/s², vytrvalost plavání h, obratnost ve vodě | přírodní, specialista nejvýše 800 |
| Výbušnost | akcelerace z klidu m/s², nástup výkonu, výkon vztažený k hmotnosti, odraz m | přírodní, specialista nejvýše 800 |
| Zrak | zraková ostrost, citlivost za šera, detekce pohybu, zorné pole stupně, dosah za referenčních podmínek m | přírodní, specialista nejvýše 800 |
| Sluch | citlivost, frekvenční rozsah Hz, lokalizace, rozlišování, dosah za referenčních podmínek m | přírodní, specialista nejvýše 800 |
| Čich | detekční práh, rozlišování pachů, sledování stopy, pachová paměť, dosah za referenčních podmínek m | přírodní, specialista nejvýše 800 |
| Tělo | výška m, délka m, hmotnost kg, rozsahy výšky a hmotnosti | bez skóre schopnosti, surové hodnoty a odvozená třída velikosti |
| Výživa a potřeby | denní energie kJ, denní voda ml, kapacita žaludku kJ, doba vyprázdnění žaludku h, rychlost příjmu kJ/h, časy hladu a žízně h, délka spánku h | bez univerzálního skóre, surové hodnoty a poměrové kontroly |

Hodnoty jsou tedy rozdělené do skupin vlastností a každá skupina má
různé druhy dílčích parametrů v přirozených jednotkách. Dílčí parametr se
normalizuje vlastními kotvami a souhrnné skóre vlastnosti se z dílčích
skóre dopočítává agregací s vahami a pokrytím. Prototyp v Google
Tabulkách používá podmnožinu dílčích metrik, která stačí pro hlavní katalog
a parametry Organismu, úplný seznam metrik vlastností doplní implementace
podle této sekce a inventury v sekci 7.

Pohyb je rozdělený podle prostředí podle rozhodnutí Jana. Pohyb po
zemi, let a plavání jsou tři samostatné vlastnosti, každá s vlastními
dílčími parametry, kotvami, vahami, pokrytím, kategorií a pořadím.
Tvor může mít jednu, dvě i všechny tři, například vydra pozemní pohyb
a plavání, sova pozemní pohyb a let a jelen pozemní pohyb a plavání.
Výkon v jednom prostředí se nepromítá do druhého. Prototyp používá
pro let a plavání cestovní a maximální rychlost jako dílčí parametry,
úplný seznam doplní implementace stejně jako u ostatních vlastností.

Inteligence je skupina deseti dílčích parametrů podle rozhodnutí Jana,
ne jeden kognitivní index. Metriky prototypu jsou
`vnimani_pozornost_index`, `pamet_index`, `uceni_index`,
`reseni_problemu_index`, `socialni_komunikace_index`,
`vztahy_vazby_index`, `hloubka_abstraktni_uvazovani_index`,
`prostorove_uvazovani_index`, `planovani_index` a
`pouzivani_nastroju_index`. Každá má vlastní kotvy a váhu, v prototypu
stejnou váhu 0,1 a stejné kotvy jako dřívější kognitivní index, a top
zástupce pro kalibraci: vnímání sova, výr a orel, paměť slon, učení člověk na lidském stropu, řešení problémů člověk a mezi
zvířaty vrána, sociální komunikace delfín, vztahy slon, hloubka
a abstraktní uvažování člověk na lidském stropu, prostorové uvažování
netopýr, plánování člověk na lidském stropu a používání nástrojů
člověk a mezi zvířaty vrána (P5, P6). Výr a orel v hlavním katalogu
nejsou. Vlastní kotvy parametrů jsou zatím jen formální, prototyp
má pro všechny parametry stejné kotvy. Překryv vnímání a pozornosti
se Zrakem, Sluchem a Čichem je otevřený, viz E1-19. Souhrnná Inteligence se dopočítává
váženou agregací dílčích skóre a pokrytí Inteligence se počítá zvlášť.
Inteligence nemá neaplikovatelné parametry (P2). Používání nástrojů
u zvířat, která nástroje nepoužívají, se zapisuje jako nízká hodnota,
a kde údaj chybí, jako neznámá hodnota, která snižuje pokrytí
Inteligence. Vynechání by souhrn zvířete počítalo z devíti parametrů
místo deseti a zkreslilo by pořadí mezi zvířaty. Hodnoty jsou
odhadnuté a označené `estimated`. Původní `kognitivni_index` je
nahrazený a do souhrnu nevstupuje.

Podle rozhodnutí Jana v sekci 0.6 se u zvířat rozlišují samostatné
stupnice dílčích schopností, protože ty řídí chování. Souhrnná
Inteligence zvířete není číslo srovnatelné s člověkem, slouží jen
jako kategorie pro pořadí mezi zvířaty a pro náhledový stupeň.
Náhledový stupeň je u zvířat výchozě 1 a u živočichů bez mozku 0.
Obyčejná zvířata se v rozsahu stupňů 1 až 3 neškálují, vlk i ostatní
obyčejná zvířata zůstávají 1. Vyšší stupeň zvířete je jen manuálně
nastavená výjimka, například delfín 8. Souhrnná
Inteligence se rozlišuje u humanoidů nebo tam, kde se manuálně
nastaví, humanoidé stupňů 1 až 3 jsou na hraně zvířecího chování.

Kalibrace Inteligence: skóre 430 průměrného člověka je celkový
vážený průměr souhrnné Inteligence z deseti dílčích parametrů, ne 430
v každém parametru. Dílčí skóre člověka v prototypu se liší podle
parametru a jejich vážený průměr dává souhrn 430. Lidský strop,
trénovaný a geniální jedinec, odpovídá stupni 18 v nezávazné
náhledové škále stupňů a platí pro souhrnnou Inteligenci, ne pro
každý dílčí parametr zvlášť. V katalogu ho nese entita člověk na
lidském stropu (P5). Při náhledových kotvách 400 na 11,
700 na 20, 800 na 24 a 1000 na 32 odpovídá stupeň 18 souhrnnému
skóre asi 633 a celkový průměr 430 stupni asi 12. Strop 18 je tedy pod humanoidním extrémem
700, který má náhledový stupeň 20, a kotvy jsou v souladu, žádný laps
k rozhodnutí z toho nevzniká. Kotvy se bez rozhodnutí Jana nemění
a stupně zůstávají jen nezávazný orientační náhled pro porovnání
s pravidly Dračího doupě, ne součást univerzálního jádra.

Síla skusu je podle konceptu z katalogových statistik a skórování
vyloučená. V prvním řezu není metrikou ani vstupem adaptéru, je to návrh
k rozhodnutí v sekci 13.

Důležitý rozdíl: ne každý parametr Organismu je schopnost se skóre. Tělo,
výživa a část potřeb jsou surové fyzikální hodnoty, které adaptér přebírá
v přirozených jednotkách a ECSS u nich hlídá rozsahy, poměry a pořadí, ne
skóre 0 až 1000. Skóre patří schopnostem, surové hodnoty patří fyzice.
Adaptér proto u každého parametru v inventuře říká, zda výchozí hodnotu
odvozuje ze surové hodnoty, ze skóre, z kategorie, nebo zda jde
o průchozí herní nastavení mimo ECSS.

## 7. Inventura parametrů Organismu

Značení pokrytí prvního řezu:

- **A** adaptér odvozuje výchozí hodnotu ze surové hodnoty nebo skóre ECSS,
- **B** průchozí kategorická nebo herní hodnota, ECSS ji nese a validuje,
  ale neskóruje,
- **C** dopočítává Organismus, ECSS dodává jen vstupy,
- **D** odloženo, ECSS v prvním řezu nepokrývá.

### 7.1 M01 identita, `SpeciesIdentity` a `OrganismDefinition.SpeciesId`

| Parametr | Jednotka a směr | ECSS zdroj | Pokrytí |
| --- | --- | --- | --- |
| `SpeciesId` | snake_case id | id entity katalogu | A |
| `Name` | text | jméno entity | A |
| `OrganismTags` | štítky snake_case | štítky entity, funkční kategorie jako návrh | B |
| `Danger` | výčet VeryLow až High | odvozený návrh z vlastností a štítků, hodnota průchozí | B |
| `LifespanDays` | dny, vyšší je delší život | surová metrika délky života | A |
| `Rarity` | výčet Common až Rare | ekologické nastavení výskytu, ne schopnost | B |
| `TrophicLevel` | celé číslo 1 až 4 | klasifikace původu a stravy | B |

Nebezpečnost a vzácnost nejsou schopnosti organismu ve smyslu ECSS.
Nebezpečnost může validace porovnat s vlastnostmi a štítky a označit
nesoulad, například vysokou nebezpečnost u entity bez dravčích štítků a
s nízkými vlastnostmi. Vzácnost je nastavení světa a ECSS ji jen nese.

### 7.2 M02 tělo a atributy, `SpeciesAnatomy` a `SpeciesAttributes`

| Parametr | Jednotka a směr | ECSS zdroj | Pokrytí |
| --- | --- | --- | --- |
| `HeightM`, `LengthM` | m, bez směru schopnosti | surové metriky těla | A |
| `HeightMMin`, `HeightMMax` | m, volitelné | rozsah surové metriky | A |
| `MassKgMin`, `MassKgMax` | kg, volitelné | rozsah surové metriky | A |
| `SizeClass` | dopočtená třída | vstupy výška a délka | C |
| `AttributeSet` Animal nebo Humanoid | sada atributů | typ entity a štítky | B |
| Atribut Síla, stupeň 1 až 32 | vyšší je lepší | skóre vlastnosti Síla | náhled |
| Atribut Obratnost, stupeň 1 až 32 | vyšší je lepší | skóre vlastnosti Obratnost | náhled |
| Atribut Odolnost, stupeň 1 až 32 | vyšší je lepší | skóre vlastnosti Odolnost | náhled |
| Atribut Inteligence, stupeň 0 až 32, 0 jen inteligence | vyšší je lepší | u humanoidů a manuálně nastavených entit skóre souhrnné Inteligence, u zvířat kategorie ze samostatných stupnic dílčích schopností, výchozě 1, bez mozku 0, vyšší stupeň jen manuální výjimkou | náhled |
| Atribut Charisma a Vzhled, jen humanoidi | vyšší je lepší | skóre vlastností Charisma a Vzhled, zatím odhad | náhled |
| `Endurance` zvířat, 1 až 32, humanoidi null | vyšší je lepší | skóre vlastnosti Odolnost, samostatný náhled | náhled |

Stupně atributů nejsou součástí univerzálního jádra ECSS a v prvním řezu
nejsou závazným výstupem adaptéru. Adaptér a přehled je smí ukazovat jen
jako nezávaznou prvotní hrubou kategorizaci a orientační náhledové hodnoty
pro porovnání s hodnotami z pravidel Dračího doupě, vždy vedle
univerzálního skóre a s označením, že jde o náhled. Pracovní náhledové
kotvy prototypu jsou skóre 0 na stupeň 1, 400 na 11, 700 na 20, 800 na 24
a 1000 na 32, zaokrouhlení na nejbližší celé číslo a ořez na 1 až 32.
Tyto kotvy nejsou rozhodnutí o herní škále. Závazné mapování na stupně
nebo jinou škálu přijde až v adaptéru konkrétního herního systému a je
odložené v návrhu E1-06. Dokud Jan o škále nerozhodne, generovaný preset
nesmí náhledové stupně vydávat za schválené atributy a přepnutí testů
Organismu na ně není součástí prvního řezu.

### 7.3 M03 potřeby, `SpeciesNeeds` a `FatigueRates`

| Parametr | Jednotka a směr | ECSS zdroj | Pokrytí |
| --- | --- | --- | --- |
| `NeedProfile`: aktivní potřeby Hunger, Thirst, Fatigue, Safety, SocialContact, důležitost a citlivost | váhy bez jednotky | profil potřeb entity a štítky, například sociální druh | B |
| Násobek času hladu a žízně vůči referenčnímu člověku, z nich `BaseHungerRate` a `BaseThirstRate` | hodiny do plné potřeby, delší je pomalejší růst | surové metriky času hladu a žízně | A |
| `ActivityHungerRate`, `ActivityThirstRate` | body za hodinu a jednotku aktivity | odvozeno z denní energie a aktivity, první řez průchozí | B |
| `FatigueRates` Rest, Walk, Trot, Run, Sprint, HeavyWork, MentalWork | body únavy za herní hodinu, nižší je levnější | výchozí sazby Organismu, úprava podle Odolnosti jako návrh | B |
| `NightWakeRate`, `NightWakeFatigueMult` | body za hodinu a násobič | denní nebo noční aktivita entity | A |
| `FullSleepBaseHours` | hodiny, bez směru schopnosti | surová metrika délky spánku | A |
| `RestEffectFactor` | podíl 0 až 1 | herní nastavení odpočinku | B |
| `SprintSecondsPerPoint`, `SprintRecoverySeconds` | sekundy | odvozeno z Výbušnosti a Odolnosti jako návrh, první řez průchozí | B |
| `HungerLevelThresholds`, `ThirstLevelThresholds` | šest mezí pásem do 100 | společné pásmování potřeb, ne vlastnost druhu | B |
| `SafetyGrowthRate`, `SafetyDecayRate`, `SocialContactGrowthRate` | body za hodinu, volitelné | chování a sociálnost entity, první řez průchozí | B |

Referenční časy člověka v `ReferenceNeedRates`, dnes 48 hodin hladu a 24
hodin žízně jako pracovní testovací data, se v ECSS stanou kotvami metrik
času hladu a žízně, ne skrytou konstantou adaptéru.

### 7.4 M03 výživa, `SpeciesNutrition`

| Parametr | Jednotka a směr | ECSS zdroj | Pokrytí |
| --- | --- | --- | --- |
| `DietType` Herbivore, Carnivore, Omnivore | výčet | klasifikace stravy, souvisí s potravní hladinou | B |
| `DailyEnergyNeedKJ` | kJ za den, bez směru schopnosti | surová metrika výživy | A |
| `DailyWaterNeedMl` | ml za den | surová metrika výživy | A |
| `StomachCapacityKJ` | kJ | surová metrika výživy | A |
| `EnergyStoreDays`, `EnergyStoreMinDays`, `EnergyStoreMaxDays` | dny rezervy | surové metriky rezervy | A |
| `StomachEmptyingHours` | herní hodiny | surová metrika trávení | A |
| `IntakeRateKJPerHour` | kJ za herní hodinu | surová metrika příjmu potravy | A |
| Odvozené průtoky a poměry, například `IntakeFlowRatio` | bez jednotky | vstupy výše, validace poměrů | C |

U výživy ECSS neuděluje skóre lepší nebo horší. Hlídá poměry: kapacita
žaludku vůči denní energii, průtok trávení vůči výdeji, rychlost příjmu
vůči průtoku a rezervu ve dnech. Právě tady vznikají lapsy typu žaludek
menší než denní potřeba bez vysvětlení nebo trávení pomalejší než výdej.

### 7.5 M04 vnímání, `SpeciesPerception`

| Parametr | Jednotka a směr | ECSS zdroj | Pokrytí |
| --- | --- | --- | --- |
| `VisionAngleDeg` | stupně 0 až 360 | surová metrika zorného pole | A |
| `VisionRangeM` | m, vyšší je delší dosah | surová metrika dosahu zraku za referenčních podmínek | A |
| `HearingInputRadiusM` | m, vyšší je citlivější sluch | surová metrika dosahu sluchu | A |
| `SmellInputRadiusM` | m, vyšší je citlivější čich | surová metrika dosahu čichu | A |
| `SoundOutputRadiusM` | m, vyšší je hlučnější | surová metrika výstupu zvuku | A |
| `SmellOutputRadiusM` | m, vyšší je silnější pach | surová metrika výstupu pachu | A |
| `VisibilityBase` | bez jednotky, vyšší je viditelnější | odvozeno z těla a štítků, první řez průchozí | B |
| `PassiveAwarenessPercent` | procenta, vyšší je všímavější | návrh odvození ze skóre smyslů, první řez průchozí | B |
| `ActiveAwarenessBonusPercent` | procentní body | herní nastavení aktivního vnímání | B |
| Prahy podezření a zjištění a návratové prahy | procenta | společné chování vnímání, ne vlastnost druhu | B |
| `FillRatePerSecond`, `DecayRatePerSecond` | body za sekundu | společné chování vnímání | B |
| Násobiče seznamů blacklist, unlisted, whitelist | násobiče | vztahová pravidla, ne schopnost | B |
| `DefaultWhitelist`, `DefaultBlacklist` | pravidla podle id a štítků | vztahy mezi entitami, návrh odvození ze štítků | B |

Dosahy smyslů jsou v Organismu herní poloměry v metrech. V ECSS jsou to
surové metriky za referenčních podmínek, které se zároveň normalizují do
skóre Zraku, Sluchu a Čichu. Adaptér bere výchozí poloměr ze surové
hodnoty, skóre slouží ke kategorii a srovnání. Tím se neztratí fyzikální
význam a pořadí druhů na škále i v poloměrech je stejné.

### 7.6 M05 pohyb, `SpeciesMovement`

| Parametr | Jednotka a směr | ECSS zdroj | Pokrytí |
| --- | --- | --- | --- |
| `MovementGroup` | štítek skupiny | štítky entity včetně prostředí pohybu | B |
| `BaseMobility` | celé číslo, vyšší je pohyblivější | skóre vlastnosti Pohyb po zemi | náhled |
| `SneakSpeedMS`, `WalkSpeedMS`, `RunSpeedMS` | m/s, vyšší je rychlejší | surové metriky pozemních rychlostí | A |
| `SprintSpeedMult` | násobič běhu, větší než 1 | surová metrika maximální pozemní rychlosti a běhu | A |
| `TrotSpeedMult` | násobič chůze, větší než 1 | surová metrika poklusu a chůze | A |
| `CrawlSpeedMult` | násobič plížení 0 až 1 | herní nastavení plazení | B |
| `AvailableModes` Sneak, Walk, Trot, Run, Sprint, Crawl | množina způsobů | anatomie a štítky entity, dnes jen pozemní způsoby | B |
| Rychlost cestovního a maximálního letu | m/s, vyšší je rychlejší | surové metriky vlastnosti Let | A jako surové hodnoty, způsob pohybu v Organismu zatím neexistuje |
| Rychlost cestovního a maximálního plavání | m/s, vyšší je rychlejší | surové metriky vlastnosti Plavání | A jako surové hodnoty, způsob pohybu v Organismu zatím neexistuje |
| Prostředí pohybu entity | štítky pohyb po zemi, let, plavání | aplikovatelnost vlastností pohybu | B |

Maximální rychlost sprintu se v ECSS zapisuje jako surová metrika v m/s a
adaptér z ní a z rychlosti běhu odvodí násobič. Dnešní tvar v Organismu,
tedy násobič místo absolutní rychlosti, se nemění. Validace hlídá pořadí
pozemních rychlostí plížení, chůze, poklus, běh a sprint a zvlášť
pořadí cestovní a maximální rychlosti letu a plavání.

Organismus dnes umí jen pozemní způsoby pohybu. ECSS proto let a
plavání v prvním řezu skóruje a nese jako surové hodnoty, adaptér je
ukazuje ve výchozích hodnotách a přehledu, ale generovaný preset
z nich nevytváří způsob pohybu, který v M05 neexistuje. Přidání letu a
plavání do `SpeciesMovement` je samostatný bod modulu M05, plán ECSS
mu připraví data a škály. `BaseMobility` jako náhled vychází jen
z pozemního pohybu, let ani plavání ho nezvyšují, jinak by sova a
netopýr vypadali jako rychlí pozemní tvorové.

### 7.7 M06 rozhodování a činnosti

`DecisionConfiguration` a `ActivitiesConfiguration` nejsou definice druhu,
jsou to konfigurace chování konkrétního organismu. První řez ECSS je proto
negeneruje celé. Pokrývá jen parametry, které mají logický základ
v druhu, zbytek je herní nastavení mimo ECSS a případná úprava jde přes
odchylky.

| Parametr | Vztah k ECSS | Pokrytí |
| --- | --- | --- |
| Seznam činností a `ExecutedActivities` | schopnosti a role entity, návrh odvození ze štítků a stravy | B |
| `ActivityDefinition`: potřeba, spouštěč, workflow, cíl, prostředek | katalog činností Organismu, ne vlastnost druhu | D |
| Složky ceny činností, hodnota cíle, plánované tiky, přerušitelnost, křivka potřeby | herní ladění rozhodování | D |
| `HalfDistanceM`, váhy ceny | herní ladění rozhodování | D |
| `FleeSafeDistanceM` v rozhodování i provádění | rozhodnuté hodnoty podle druhu, validace vůči dosahu zraku a rychlosti | B |
| `FleeTriggerDistanceM`, `TreatUnlistedAsThreat` | chování a vztahy | B |
| `HuntGiveUpFatigueStage`, `StomachResumeFraction`, `MinMealHours` | chování lovu a krmení | B |
| Parametry lovu: pauza, stropy tiků, hranice plížení, dosah výpadu a úlovku, práh rychlosti kořisti, režimy pohybu lovu | chování lovu, dosahy lze validovat vůči pohybu v příslušném prostředí a Výbušnosti | B |
| Účinky Eat, Drink a Feed v bodech za hodinu | odvozeno z výživy v pozdějším kroku, první řez průchozí | B |
| Tolerance dorazení, úrovně aktivity, režimy přesunu a útěku, stupeň ukončení Restu | herní nastavení provádění | D |

Bezpečné vzdálenosti útěku jsou rozhodnuté hodnoty podle druhu: jelen 30 m,
zajíc 20 m, vlk 30 m, člověk 35 m a skřet 30 m. ECSS je v prvním řezu
nemění, jen validuje vůči dosahu zraku. Laps je například bezpečná
vzdálenost menší než dosah, na který druh hrozbu vůbec zjistí, bez
vysvětlení v odchylce.

### 7.8 Moduly bez kódu a další odložené parametry

V kódu zatím neexistují parametry modulů M07 preference a rozvrh, M08
paměť, M09 sociální vazby, M10 psychika, M11 boj, M12 vitalita a zdraví,
M13 rozmnožování, M14 kořist, M15 lidské schopnosti, M16 magie, M17
inventář, M18 historie, M19 ochočení a M20 chov. ECSS pro ně v prvním řezu
nedefinuje metriky ani adaptér. Až modul vznikne, jeho plán si z tohoto
plánu vezme tvar mapování a doplní řádky inventury, stejně jako navazující
plány berou podklad z plánu řezu 6 M06.

Odložené je také odvozování parametrů označených B z vlastností ECSS,
například všímavosti ze smyslů, sazeb únavy z Odolnosti nebo seznamů
vnímání ze štítků. První řez je nese jako průchozí hodnoty s proveniencí
odhadu a validuje jejich rozsahy. Odvození přijde až s daty, která ho
obhájí, ne jako vzorec vymyšlený předem.

## 8. Validace proti lapsům

Validace má tři úrovně: chyba zastaví generování, varování generování
povolí a zapíše se do přehledu, informace jen popisuje stav profilu.

Chyby:

- jednotka hodnoty neodpovídá definici metriky, hodnota je mimo povolený
  rozsah, není konečná nebo chybí provenience,
- kotvy metriky nejsou monotónní podle směru, váhy vlastnosti jsou záporné
  nebo všechny nulové, agregační metoda není známá,
- chybějící údaj je zapsaný jako nula bez stavu důkazu,
- skóre vlastnosti je mimo 0 až 1000, humanoidní profil bez označení
  anomálie překračuje navržený strop 700, běžný biologický profil bez
  označení anomálie, který není referenční specialista, překračuje
  navržený strop 800; stropy platí pro skóre vlastnosti, dílčí metrika
  nad kotvou je povolená a normalizace ji ořízne (P1); vyhodnocení
  skóre nad stropem ořízne na strop s příznakem a biologický
  referenční specialista dostane jen informaci
  `property_ceiling_clipped`, ne chybu (Q1 v sekci 0.7),
- pořadí rychlostí pohybu je porušené v některém prostředí, tedy
  pozemní rychlosti, cestovní a maximální rychlost letu nebo cestovní
  a maximální rychlost plavání, násobiče pohybu nesplňují meze
  Organismu, dosahy a rozměry nejsou kladné,
- entita má hodnoty letu nebo plavání, ale nemá příslušné prostředí
  pohybu mezi štítky, nebo naopak tvrdí prostředí pohybu a všechny
  jeho metriky chybí bez označení neznámé hodnoty,
- výživa porušuje tvrdé podmínky Organismu, například rychlost příjmu není
  větší než průtok trávení u druhu s modulem výživy,
- odchylka míří na neexistující parametr, nemá důvod, nebo její základ
  neodpovídá aktuální výchozí hodnotě a je označená jako zastaralá,
- generovaný preset neodpovídá regeneraci z katalogu, modelu, adaptéru a
  odchylek.

Varování:

- pokrytí vlastnosti je pod hranicí plnohodnotného skóre, skóre je
  provizorní, u pohybu se pokrytí sleduje zvlášť pro každé prostředí,
- poměr výživy je mimo obvyklé pásmo, například kapacita žaludku vůči
  denní energii nebo průtok trávení vůči výdeji,
- bezpečná vzdálenost útěku je menší než dosah zraku, nebezpečnost
  neodpovídá štítkům a vlastnostem, potravní hladina neodpovídá stravě,
- odchylka posouvá entitu mimo její kategorii vlastnosti nebo přes jiný
  druh na škále, viz sekce 9; zacházení s top zástupci v tomto varování
  je otevřené, viz E1-18,
- surová hodnota a skóre si odporují v pořadí vůči jiné entitě, což se
  může stát jen chybou kotev nebo odchylkou, ne samotnou normalizací.

Kategorie a pořadí se u pohybu počítají zvlášť pro pohyb po zemi, let
a plavání a jen mezi entitami, na které se prostředí vztahuje. Vydra
tak může být v plavání vysoko a v pozemním pohybu uprostřed, sova
v letu vysoko a po zemi nízko a jelen v letu nemá kategorii ani
pořadí, protože nelétá.

Kategorie vlastnosti je pásmo skóre definované v modelu. Pracovní návrh
pásem: 0 až 99 zanedbatelná, 100 až 249 nízká, 250 až 399 pod lidskou
úrovní, 400 až 499 lidská úroveň, 500 až 599 nad lidskou úrovní, 600 až
699 výjimečná, 700 až 800 biologický specialista, 801 až 1000 anomální.
Pásma jsou návrh k rozhodnutí a u přírodní kalibrace se čtou jen jako
poloha na škále, ne jako srovnání s člověkem. Přehled škál navíc ukazuje
pořadí entit v katalogu pro každou vlastnost, aby bylo vidět, kdo je
v parametru lepší nebo vyspělejší.

## 9. Herní odchylky nad výchozími hodnotami

Výchozí hodnota z převodníku je základ. Herní doladění se neukládá jako
přepis výsledku, ale jako odchylka:

| Pole | Význam |
| --- | --- |
| `entity_id` | Entita katalogu. |
| `target` | Parametr cílového systému, například `SpeciesMovement.RunSpeedMS`. |
| `kind` | `multiplier` pro kladné číselné hodnoty, `additive` pro procenta a případně budoucí schválenou herní škálu, `set` jen pro kategorické hodnoty. Meze pro `additive` jsou otevřené, viz E1-20. Odchylka náhledového stupně není závazné herní doladění. |
| `value` | Hodnota odchylky, násobek, přičtení nebo kategorická hodnota. |
| `reason` | Důvod doladění, povinný. |
| `author`, `date` | Kdo a kdy odchylku zavedl. |
| `base_value` a otisk základu | Výchozí hodnota a otisk vstupu, vůči kterému byla odchylka schválená. |
| `review` | Stav přezkoumání, například pracovní nebo schválená Janem. |

Pravidla:

- Odchylka se přepočítá na nový základ, když se změní katalog, model nebo
  adaptér. Když se výchozí hodnota posune natolik, že důvod odchylky nemusí
  platit, validace ji označí jako zastaralou k přezkoumání, ne ji tiše
  zahodí.
- Malá odchylka je běžné herní doladění. Pracovní návrh mezí: do 10 %
  násobku bez varování, 10 až 25 % varování v přehledu, nad 25 % nebo
  posun přes kategorii či jiný druh na škále vyžaduje výslovné schválení
  Jana zapsané v odchylce. Meze jsou návrh k rozhodnutí.
- Odchylka nesmí obejít tvrdé meze cílového systému. Výsledek po odchylce
  prochází stejnou validací jako výchozí hodnota a konstrukcí typů
  Organismu, které neplatné hodnoty odmítají výjimkou.
- Jedna odchylka míří na jeden parametr. Hromadné ladění druhu se zapisuje
  jako více odchylek, aby bylo vidět, co přesně se mění a proč.

## 10. Generování presetů a jediná cesta do Willage

Generátor čte katalog, model, adaptér a odchylky a vytváří:

- generovaný kód presetů v testovacím projektu Organismu jako náhrada
  ručně psaných hodnot `ReferenceCreatures`, místo je NÁVRH
  `cs/Willage.Organism.Tests/Presets/Generated/`, případně jako `internal` typy,
  bez změny veřejného povrchu Organismu (P3),
  s hlavičkou, že soubor se needituje ručně, a s verzemi katalogu, modelu a
  adaptéru a otiskem vstupů,
- přehled škál v `ecss/generovano/` se skóre, kategoriemi, pořadím entit,
  pokrytím, varováními, seznamem odchylek a nezávazným náhledem stupňů
  pro porovnání s pravidly Dračího doupě.

Generování je deterministické: stabilní pořadí entit a parametrů podle id,
invariantní formát čísel, pevná pravidla zaokrouhlení a žádný čas generování
ve výstupu. Stejný vstup dá bajtově stejný výstup. Kontrola regenerace
v testech generuje do paměti a porovnává s uloženým výstupem. Ruční přepis
generovaného souboru kontrola odhalí jako rozdíl.

Referenční tvorové v testech Organismu se v prvním řezu nemažou. Krok 1C
porovná výchozí hodnoty hlavního katalogu s dnešními pracovními hodnotami
referenčních tvorů a rozdíly zapíše do přehledu. Náhledové stupně se
porovnávají s hodnotami z pravidel jen orientačně. Přepnutí testů a
scénářů na generované presety a závazné mapování na herní škálu jsou
samostatná rozhodnutí Jana po vidění rozdílů, protože mohou změnit
chování scénářů a hashe logů. Otisky a goldeny se bez Janova souhlasu
nemění.

## 11. Fázování, scénáře a testy

Fázování je malé a každá fáze je samostatně zelená. Průběžný audit je
brána mezi fázemi, stejně jako u řezů M06.

### 11.1 Fáze 1A: jádro převodníku

- Projekty `Willage.Ecss` a `Willage.Ecss.Tests`, datový model sekce 5,
  načtení modelu a katalogu z JSON, normalizace, agregace, kategorie a
  validace sekce 8 bez adaptéru.
- Rozsah 1A je zúžený na jádro (P8) a schválený Janem v sekci 0.5:
  vlastnosti Síla, Pohyb po zemi, Odolnost, Inteligence a Čich a
  5 entit. Definice vlastností a metrik jako data v `ecss/model/`,
  entity v `ecss/katalog/`, kotvy jako pracovní hodnoty s proveniencí
  označené v datech. Obratnost přijde až v 1C po rozhodnutí E1-16.
- Entity 1A schválené Janem: jelen evropský, zajíc polní, vlk obecný,
  průměrný člověk (`clovek`) a člověk na lidském stropu
  (`clovek_lidsky_strop`, E1-22), aby Inteligence měla referenci
  lidského stropu. Člověk na lidském stropu je referenční jedinec, ne
  druh. V 1A má mimo Inteligenci výslovně stejné pracovní hodnoty jako
  průměrný člověk, označené jako odhad a předpoklad referenční entity,
  aby se netvrdilo, že trénovaný a geniální jedinec má zároveň jinou
  Sílu, pohyb, Odolnost nebo Čich. Vlastní hodnoty ostatních vlastností
  se doplní až s daty v 1C, preset Organismu pro něj nevzniká.
- Smysl 1A schválený Janem je Čich, protože mezi referenčními tvory má
  největší rozptyl dosahů a ověří přírodní kalibraci.
- Let a plavání se v 1A testují jen na testovacích datech mechanismu
  neaplikovatelného prostředí, jejich metriky a katalogové hodnoty
  přijdou v 1C.
- Hodnoty top zástupců se v 1A nepřebírají. Skutečná surová hodnota
  entity a pracovní kotva modelu se odlišují stavem důkazu a zdrojem
  podle sekce 5.2, takže odhad kotvy se nevydává za měření entity.
- Testy: normalizace na kotvách a mezi nimi, směr metriky, chybějící údaj
  není nula, pokrytí a provizorní skóre, vážená agregace, geometrický
  průměr s nulou podle explicitního pravidla, neplatné kotvy a váhy,
  determinismus opakovaného vyhodnocení, pohyb po zemi, let a plavání
  jako samostatné vlastnosti, neaplikovatelné prostředí bez skóre,
  kategorie, pořadí a vlivu na pokrytí.

### 11.2 Průběžný audit po 1A

- Audit proti tomuto plánu a auditnímu checklistu: závislosti projektů,
  veřejný povrch jádra, jednotky a směry metrik, zacházení s chybějícími
  údaji, žádné tiché změny specifikace Organismu.
- Fáze 1B začíná až po auditu a Janově pokynu.
- Audit po 1A proběhl 2026-12-15 na Janův pokyn pokračovat. Ověřeno:
  jádro bez závislosti na Organismu, veřejný povrch podle sekce 5,
  testy ECSS a Organismu vlastním během. Nálezy opravené v rámci 1A:
  validace duplicitní rychlosti házela výjimku místo nálezu, dvojí
  započtení metriky ve vlastnosti a metrika nezapočtená ve své
  vlastnosti procházely bez nálezu a vyhodnocení duplicitních id
  padalo na slovníku místo srozumitelné chyby. Kalibrace hodnot
  a kotev zůstává pracovní, audit ji neschvaluje jako doladěnou.

### 11.3 Fáze 1B: adaptér, odchylky a generátor

- Projekt `Willage.Ecss.Willage`, mapování parametrů inventury sekce 7,
  odchylky sekce 9, generátor presetů a přehledu sekce 10.
- Stav: implementováno 2026-12-15 po auditu po 1A a Janově pokynu
  pokračovat. Adaptér odvozuje z dat 1A pozemní rychlosti a násobiče,
  dosah čichu a náhled stupňů, let a plavání nese jako surové hodnoty,
  pokud jsou v katalogu. Úplné mapování inventury včetně těla, výživy
  a vnímání přijde s daty 1C, kalibrace zůstává pracovní.
- Testy: nezávazný náhled stupňů včetně hranic, zaokrouhlení a označení
  náhledu, bez vlivu na univerzální skóre,
  surové hodnoty pozemního pohybu, letu, plavání, vnímání, těla a
  výživy do definic druhů a přehledu, `BaseMobility` jen z pozemního
  pohybu,
  odchylka násobkem a přičtením, zastaralá odchylka, odchylka přes
  kategorii a přes jiný druh jako varování, determinismus generování a
  kontrola regenerace, generovaný preset projde `OrganismDefinition.Load`.

### 11.4 Fáze 1C: plná sada vlastností, hlavní katalog a srovnání

Poznámka podle rozhodnutí Jana R2-01 (2026-12-15): fázi 1C přebírá
fáze F1 plánu řezu 2 v [PLAN_ECSS_REZ2.md](PLAN_ECSS_REZ2.md).
Text níže zůstává jako původní zadání 1C.

- Plná sada vlastností sekce 6 a doplnění hlavního katalogu na všech
  21 entit podle sekce 4.1 (P8). Jelen, zajíc, vlk a člověk přebírají pracovní hodnoty
  z `ReferenceCreatures` a označují se jako odhadnuté. Medvěd, liška,
  divoké prase, srnec, kůň, sova a netopýr mají odhadnuté hodnoty
  typických dospělých jedinců z prototypu, také označené jako odhadnuté.
  Čísla z prototypu se přebírají až po povinném ověření jeho vzorců
  podle sekce 15 (P4).
  Atributy se zpětně promítnou jen do nezávazného náhledu stupňů, ne do
  univerzálního skóre jako měření. Rychlosti, rozměry, dosahy smyslů a
  výživa se zapíšou jako surové hodnoty s proveniencí pracovních dat.
- Skřet, elf, kočka, pes a vydra z prototypu nejsou v hlavním katalogu.
  Zůstávají rozšířením mimo hlavní katalog, transformace, kategorie,
  pořadí a validaci, dokud Jan nerozhodne o jejich zařazení. Vydra je
  příklad dvou prostředí pohybu, sova a netopýr mají pozemní a letové
  hodnoty zvlášť a plavci hlavního katalogu hodnoty plavání.
  Přehled škál vypíše surové hodnoty top zástupců, které leží nad
  kotvou 800 a normalizace je ořízla (P1).
- Přehled škál hlavního katalogu, kalibrační kontrola průměrného člověka a
  srovnání výchozích hodnot s dnešními hodnotami `ReferenceCreatures`,
  rozdíly vypsané a vysvětlené. Náhled stupňů se porovná s pravidly
  Dračího doupě jen orientačně.
- Scénáře: nový druh se zařadí na škály bez ručního posouvání ostatních,
  laps v pořadí rychlostí validace odmítne, odchylka přes jiný druh na
  škále se označí, změna kotvy modelu přepočítá skóre i presety a
  zastaralé odchylky se vypíšou, vydra má odlišné skóre pozemního
  pohybu a plavání, jelen nemá skóre letu a sova má nízký pozemní
  pohyb a vysoký let.

- Návrh pro 1C z HeroesOfLegends_V2 (Jan, 2026-12-15): anatomický
  profil a rozsahy hodnot druhu podle bodů E1-23 až E1-27. Nejdřív
  se ladí v prototypu v Google Tabulkách na listu Anatomie a rozsahy,
  až se tam odladí, přejdou do modelu a katalogu jako data a do kódu.
  Do té doby nejsou součástí modelu 1A ani 1B a jejich hodnoty
  v tabulce jsou pracovní odhady s proveniencí, ne zdroj pravdy.

Akceptace prvního řezu: testy ECSS zelené, testy Organismu neklesnou pod
baseline a projdou, kontrola regenerace prochází, přehled škál ukazuje
všech 21 entit hlavního katalogu s kategoriemi a pokrytím,
kalibrační cíle člověka a lapsy validace jsou vypsané a srovnání
s dnešními hodnotami je zapsané. Počet testů se zapíše z vlastního běhu
při implementaci, plán číslo předem neslibuje.

## 12. Verzování

- Verze modelu: definice metrik, kotev, vah a pásem kategorií. Změna kotvy
  nebo váhy je nová verze modelu a přepočítá skóre všech entit.
- Verze katalogu: entity a surové hodnoty. Přidání entity je menší změna,
  změna surové hodnoty existující entity se zapisuje s důvodem
  v provenienci.
- Verze adaptéru: mapování do cílového systému. Náhledové kotvy stupňů
  mají vlastní označení náhledu a jejich změna nemění verzi modelu ani
  univerzální skóre. Závazná herní škála dostane vlastní verzi adaptéru
  až po rozhodnutí Jana.
- Generovaný výstup nese všechny tři verze a otisk vstupů. Skóre bez verze
  modelu a pokrytí se nepublikuje jako plnohodnotné.
- Porovnání dvou entit platí jen při stejné verzi modelu. Přehled škál
  verzi modelu vždy uvádí.

## 13. Návrhy k rozhodnutí Jana

Každý návrh má doporučení a zamítnutou alternativu. Rozhodnutí jsou Janova,
plán je nevydává za schválená.

- **E1-01 Kalibrační kotvy 400, 700 a 800: schváleno Janem
  2026-12-15.** Pracovní konvence prvního řezu, průměrný člověk kolem
  400 u lidské kalibrace, humanoidní extrém nejvýše 700, běžný
  biologický specialista nejvýše 800, anomálie 801 až 999 a 1000 jako
  absolutní teoretická hranice, přírodní kalibrace čichu, sluchu, zraku
  a výbušnosti. Zamítnutá alternativa: škály bez stropů podle druhu,
  kde lapsy hlídá jen pořadí a kategorie ztrácejí význam.
- **E1-02 Inteligence člověka 430, lidský strop stupeň 18 a elf 500.**
  Rozhodnutí Jana: skóre 430 průměrného člověka je celkový průměr
  souhrnné Inteligence z deseti dílčích parametrů, ne 430 v každém
  parametru, a lidský strop, trénovaný a geniální jedinec, odpovídá
  stupni 18 v náhledové škále pro souhrnnou Inteligenci, ne pro každý
  dílčí parametr zvlášť, tedy souhrnnému skóre asi 633 při náhledových
  kotvách 400 na 11 a 700 na 20. V katalogu lidský strop nese entita
  člověk na lidském stropu (P5). Doporučení: elf 500 přijmout jako kalibrační
  cíl souhrnné vlastnosti Inteligence smyšlené entity, dílčí parametry
  se dopočítají tak, aby souhrny vyšly. Souhrn se rozlišuje u
  humanoidů nebo manuálně nastavených entit, u zvířat platí sekce
  0.6. Zamítnutá alternativa: člověk
  400 jako ostatní vlastnosti a 430 číst jako lidský strop.
- **E1-03 Přírodní kalibrace čichu, sluchu, zraku a výbušnosti.**
  Rozhodnutí Jana (2026-12-15, P6): slon pro Čich a gepard pro
  Výbušnost jsou pracovní kalibrace, ne konečný výběr specialistů.
  Stejně pracovní jsou sova pro Zrak a netopýr pro Sluch. Kotvy jsou
  data modelu s vlastní proveniencí (P1). Doporučení k mechanismu:
  kotvy smyslů a výbušnosti podle biologických specialistů, konečné
  referenční entity a jejich surové hodnoty doplnit samostatným krokem.
  Zamítnutá alternativa: lidská kalibrace i pro smysly, kde člověk
  vychází kolem 400 a rozdíly zvířat se stlačí do horní části škály.
- **E1-04 Síla skusu vyloučená.** Doporučení: síla skusu není metrika ani
  vstup adaptéru v prvním řezu, podle konceptu. Zamítnutá alternativa:
  přidat ji jako dílčí metriku Síly, což by zvýhodnilo dravce v souhrnné
  síle bez vztahu k ostatním složkám.
- **E1-05 Agregace a pokrytí: schváleno Janem 2026-12-15.** Výchozí
  vážený aritmetický průměr, geometrický průměr a minimum jen výslovnou
  volbou definice vlastnosti, minimální pokrytí plnohodnotného skóre
  0,6, pod ním provizorní skóre s pokrytím. Zamítnutá alternativa:
  chybějící složky počítat jako nulu, což koncept výslovně zakazuje.
- **E1-06 Mapování skóre na stupně atributů: odložené a nezávazné.**
  Rozhodnutí Jana: ECSS se postaví univerzálně bez závazného mapování na
  stupně. Stupně 1 až 32 smí být v adaptéru a přehledu jen jako nezávazná
  prvotní hrubá kategorizace a orientační náhled pro porovnání
  s hodnotami z pravidel Dračího doupě, s pracovními náhledovými kotvami
  0 na 1, 400 na 11, 700 na 20, 800 na 24 a 1000 na 32. Závazné mapování
  na stupně nebo jinou škálu se rozhodne až pro konkrétní herní systém.
  Zamítnutá alternativa pro první řez: závazné stupně jako součást
  univerzálního jádra, které by ECSS přizpůsobilo humanoidní škále.
- **E1-07 Pásma kategorií.** Doporučení: pásma sekce 8 jako pracovní
  definice modelu, měnitelná verzí modelu. Zamítnutá alternativa: kategorie
  odvozovat z pořadí v katalogu, kde přidání druhu mění kategorie ostatních.
- **E1-08 Meze odchylek.** Doporučení: do 10 % bez varování, 10 až 25 %
  varování, nad 25 % nebo přes kategorii či jiný druh schválení Jana
  zapsané v odchylce. Zamítnutá alternativa: odchylky bez mezí, kde se
  lapsy vrátí přes doladění.
- **E1-09 Generované presety jako kód.** Doporučení: generátor vytváří
  kód presetů do testovacího projektu Organismu nebo jako `internal` (P3)
  a přehled škál, kontrola regenerace v testech,
  běh hry na ECSS nezávisí. Zamítnutá alternativa: načítání katalogu za běhu
  hry, které přidává závislost a verzi dat do simulace.
- **E1-10 Hlavní katalog.** Rozhodnutí Jana: hlavní katalog 21 entit
  podle sekce 4.1, tedy 10 zástupců zvěře, průměrný člověk, člověk na
  lidském stropu (P5) a 9 top zástupců.
  Pracovní a odhadnuté hodnoty jsou označené podle provenience, skřet,
  elf, kočka, pes a vydra zůstávají rozšířením mimo hlavní srovnání,
  vydra jako příklad dvou prostředí pohybu. Srovnání
  výchozích hodnot s dnešními hodnotami `ReferenceCreatures` před
  přepnutím testů. Zamítnutá alternativa: začít prázdným katalogem a
  reálnými měřeními, což první řez zdrží o sběr dat.
- **E1-11 Průchozí parametry B.** Doporučení: parametry označené B
  v inventuře ECSS v prvním řezu nese a validuje, ale neodvozuje
  z vlastností. Zamítnutá alternativa: vymyslet odvozovací vzorce pro
  všímavost, únavu a seznamy vnímání hned, bez dat, která je obhájí.
- **E1-12 M06 konfigurace mimo generování.** Doporučení: rozhodování a
  činnosti se v prvním řezu negenerují, ECSS validuje jen parametry
  s logickým základem v druhu, například bezpečnou vzdálenost útěku.
  Zamítnutá alternativa: generovat celé konfigurace chování z katalogu,
  což míchá druh organismu s laděním chování.

- **E1-13 Herní systém z ECSS.** Odložené: zda a jak z univerzálních škál
  vznikne herní systém pro humanoidy i zvířata, který nahradí nebo doplní
  současný systém částečně převzatý z Dračího doupě. První řez připraví
  univerzální skóre, kategorie, pořadí a náhled stupňů, pravidla herního
  systému nerozhoduje.

- **E1-14 Prostředí pohybu.** Rozhodnutí Jana: pohyb se dělí na pohyb
  po zemi, let a plavání jako tři samostatné vlastnosti. Návrh tvaru:
  aplikovatelnost prostředí nese entita štítky, neaplikovatelné
  prostředí nemá skóre, kategorii, pořadí ani vliv na pokrytí a není
  to nula ani neznámá hodnota. Rozhodnutí Jana (2026-12-15, P2):
  neaplikovatelnost platí jen pro prostředí pohybu, u ostatních
  vlastností se hodnota zapisuje jako nízká nebo neznámá. Zamítnutá alternativa: jedna vlastnost
  Pohyb s rychlostí v nejlepším prostředí, kde sova, netopýr a vydra
  vypadají jako pozemní tvorové a lapsy mezi prostředími nejsou vidět.

- **E1-15 Dílčí parametry Inteligence.** Rozhodnutí Jana: Inteligence se
  dělí do deseti dílčích parametrů sekce 6, každý s vlastní metrikou,
  kotvami, vahou a top zástupcem, souhrn se dopočítává agregací
  a pokrytí se počítá zvlášť. U zvířat jsou dílčí parametry samostatné
  stupnice schopností, které řídí chování, a souhrn je jen kategorie
  pro pořadí mezi zvířaty, ne číslo srovnatelné s člověkem, viz
  sekce 0.6. Návrh tvaru: stejná váha 0,1 a stejné
  kotvy pro všechny parametry v prvním řezu, používání nástrojů u zvířat jako nízká
  hodnota, nebo neznámá s odpovídajícím pokrytím, ne neaplikovatelné
  (P2). Zamítnutá alternativa: jeden kognitivní
  index, kde sociální, prostorová a nástrojová složka nejsou vidět
  a zvíře se srovnává s člověkem jedním číslem.

Body z posouzení plánu. Jan 2026-12-15 nechal doporučené postupy
podle sekce 0.5. Body, které patří do 1B nebo 1C, se tím nestávají
rozsahem 1A:

- **E1-16 Top zástupce pozemní Obratnosti.** Podle doporučení zůstává
  k výběru před 1C: kočkovitá šelma s doloženou rychlou změnou směru
  na zemi. Konkrétní druh vybere Jan, Obratnost proto není v 1A.
- **E1-17 Plavání v hlavním katalogu.** Podle doporučení se plavci
  vyjmenují v tabulce 4.1 před 1C. Savci, kteří plavat umějí, ale data
  chybí, mají plavání aplikovatelné s neznámou hodnotou, ne
  neaplikovatelné, aby pokrytí ukázalo mezeru.
- **E1-18 Varování přes jiný druh na škále a top zástupci.** Podle
  doporučení se varování v 1B počítá jen vůči entitám, které nejsou
  referenční specialisté, a top zástupci se v pořadí přehledu ukazují
  zvlášť.
- **E1-19 Překryv vnímání a pozornosti se smysly.** Podle doporučení
  vnímání a pozornost v Inteligenci znamená zpracování podnětů, tedy
  pozornost a rozlišení, bez dosahu a citlivosti smyslů. Validace 1A
  hlídá, že metrika Inteligence nepřebírá metriky smyslů.
- **E1-20 Meze aditivních odchylek procent.** Podle doporučení jsou
  meze pro `additive` v 1B do 5 procentních bodů bez varování, 5 až 15
  varování a nad 15 schválení Jana.
- **E1-21 Stupeň 0 Inteligence a ořez náhledu na 1 až 32.** Podle
  doporučení náhled v 1B ořezává na 1 až 32 pro všechny atributy a
  stupeň 0 zůstává jen hodnotou Organismu mimo náhled. Rozhodnutí Jana
  v sekci 0.6 to pro Inteligenci upřesňuje: náhledový stupeň zvířete
  je výchozě 1, u živočichů bez mozku 0 a vyšší jen manuální
  výjimkou, obyčejná zvířata se v rozsahu 1 až 3 neškálují. Podle Q4
  a Q6 v sekci 0.7 je v kódu výchozí stupeň 1 pro ne-humanoidy bez
  výjimky a stupeň 0 jen pro Inteligenci entity se štítkem
  `bez_mozku`, jinak se náhled ořezává na 1 až 32. Manuální výjimky
  přijdou podle E1-28. Závazné mapování se rozhodne zvlášť.
- **E1-22 Id entity člověk na lidském stropu.** Podle doporučení je id
  `clovek_lidsky_strop` bez presetu Organismu.

Návrhy z HeroesOfLegends_V2 pro 1C. Jan 2026-12-15 rozhodl, že se
anatomie a rozsahy zapíšou do plánu jako návrh pro 1C a zatím do
prototypu v Google Tabulkách, až se tam trochu odladí, tak do kódu.
Tvar níže je návrh, ne schválená implementace:

- **E1-23 Anatomický profil entity.** Poznámka k rozhodnutí Jana
  R2-18 (2026-12-15, plán řezu 2): anatomie částí těla je v kódu
  řezu 2A jako pracovní odhad bez čekání na odladění v tabulce,
  původní text návrhu níže zůstává a tabulka se srovná později.
  Doporučení: entita katalogu
  nese vedle surových hodnot anatomický profil podle starého návrhu
  `BodyDimension` a `BodyPart`: velikostní třída odvozená z rozměrů,
  rozsahy hmotnosti, délky a výšky, maximální věk a seznam částí těla
  s typem, počtem a funkcí (hlava, ruka, noha, křídlo, ocas,
  chapadlo, oko, ucho, ústa, dráp, ploutev, roh). Z částí těla
  přirozeně plyne, čím tvor útočí, co je vitální a co ztratí
  zraněním, bez speciálních případů pro každý druh. Vrozené zbraně
  a úchop se odvozují z částí těla, viz koncepční návrh
  `organismus/navrhy/koncept-zbrane-a-boj.md`. Zamítnutá alternativa:
  rozměry dál jen jako jednotlivé metriky bez struktury těla, kde
  boj a zdraví musí části těla domýšlet pro každý druh zvlášť.
- **E1-24 Rozsahy hodnot druhu vedle typické hodnoty.** Doporučení:
  katalog nese typickou hodnotu dospělého jedince a vedle ní rozsah
  druhu (minimum a maximum, případně variabilitu), aby z katalogu
  šel generovat jedinec, ne jen průměr. Navazuje na genetiku
  a instanci v Organismu. Rozsah musí obsahovat typickou hodnotu,
  validace to hlídá. Zamítnutá alternativa: jen bodové hodnoty, kde
  variabilita druhu vzniká až ručním doladěním presetů.
- **E1-25 Zranitelnosti jako násobky.** Doporučení: parametry druhu
  jako násobky podle typu poškození s výchozí hodnotou 1, odchylky
  evidované stejně jako herní doladění sekce 9. Vstup pro M11 boj
  a M12 zdraví, v ECSS jen katalogová data a validace rozsahů.
  Zamítnutá alternativa: zranitelnosti jen v konfiguraci boje, kde
  pro ně není logický základ v druhu ani srovnání mezi druhy.
- **E1-26 Bojový duch a domestikovatelnost.** Doporučení: druhové
  parametry pro práh ochoty bojovat a domestikovatelnost jako
  katalogová data pro M06 rozhodování a sociální vrstvu. Dnes má
  Organismus prahy nebezpečí lovce a kořisti bez datového zdroje
  v druhu. Zamítnutá alternativa: prahy dál jen jako pracovní
  parametry konfigurace chování bez vazby na druh.
- **E1-27 Mobilita o plazení a vznášení.** Doporučení: prostředí
  pohybu rozšířit vedle země, letu a plavání o plazení a vznášení
  jako další samostatné vlastnosti se stejnou sémantikou
  neaplikovatelného prostředí podle E1-14, až se v 1C bude řešit
  plná sada. Teleport ze starého návrhu do ECSS nepatří, není to
  biologický pohyb. Zamítnutá alternativa: plazení a vznášení
  schovat do pozemního pohybu a letu, kde had a vznášející se tvor
  vypadají jako běžci a letci.

Rozhodnutí Jana o Inteligenci zvířat ze sekce 0.6 a co zbývá
rozhodnout k jeho provedení:

- **E1-28 Provedení Inteligence zvířat v tabulce a potom v kódu.**
  Rozhodnutí Jana je v sekci 0.6. V prototypu v Google Tabulkách je
  náhledový stupeň Inteligence zvířete výchozě 1, u živočicha bez
  mozku 0 a vyšší jen jako manuálně nastavená výjimka, například
  delfín 8. Obyčejná zvířata se v rozsahu stupňů 1 až 3 neškálují a
  souhrn dílčích skóre stupeň zvířete neurčuje, slouží jen jako
  kategorie pro pořadí mezi zvířaty. Po odladění v tabulce se do
  kódu promítne: režim Inteligence entity (humanoid nebo manuálně
  nastavená, zvíře, živočich bez mozku), manuální stupeň výjimky
  jako data katalogu s důvodem, odvození náhledového stupně zvířete
  v adaptéru místo dnešního přímého mapování souhrnného skóre na
  stupeň 1 až 32, validace výchozího stupně 1, stupně 0 bez mozku a
  manuálních výjimek a testy pro vlka 1, delfína 8, živočicha bez
  mozku 0 a člověka 430 se stupněm asi 12. Dílčí parametry a jejich
  pořadí mezi zvířaty v jádru zůstávají. Částečně provedeno podle Q4
  a Q6 v sekci 0.7: adaptér dává ne-humanoidům stupeň 1 bez výjimky
  a entitě se štítkem `bez_mozku` stupeň 0. K rozhodnutí zbývá: které
  další druhy dostanou manuální výjimku nad stupeň 1 a jak se výjimka
  zapíše do katalogu. Doporučení:
  výjimky nad stupeň 1 jen manuálně s důvodem a živočicha bez mozku
  nést štítkem entity. Zamítnutá alternativa: souhrnné skóre zvířete
  dál mapovat na humanoidní stupně nebo na rozsah 1 až 3, kde vlk,
  slon a vrána vycházejí jako nízká humanoidní Inteligence.

Návrhy z konverzace o UCI (Universal Cognitive Index), kterou Jan
sdílel 2026-12-15. Čísla v konverzaci byla ilustrační, ne naměřená,
do katalogu se z ní nic přímo nepřebírá. Závazná rozhodnutí sekcí
0.5 a 0.6 se tím nemění: dílčí parametry Inteligence, souhrn člověka
430 jako celkový průměr, lidský strop stupeň 18, zvíře výchozě
stupeň 1, bez mozku 0, vyšší jen manuální výjimkou, stupně jen
nezávazný náhled, kotvy 400, 700 a 800, vážený průměr a pokrytí
0,6. Lidská Inteligence je referenční základ a rozsah jsou všechny
živočišné skupiny. Chybějící důkaz není nula a souhrn je sekundární
vůči vektoru dílčích schopností, což ECSS už drží přes pokrytí
a provizorní skóre. Tvar níže je návrh k rozhodnutí, ne schválená
implementace, a do kódu ani tabulky se zatím nepromítá:

- **E1-29 Čtyři oddělené systémy: instinkty, kognitivní schopnosti,
  autonomie a chování.** Doporučení: ECSS katalog nese jen kognitivní
  kapacity druhu, tedy dílčí parametry Inteligence a ostatních
  vlastností. Instinkty jsou vrozené vzorce druhu mimo skóre
  Inteligence, autonomie je odvozený rozsah samostatného
  rozhodování (E1-30) a chování je realizace v M06 rozhodování
  a činnostech. Komplexní chování nemusí znamenat vysokou
  kognitivní komplexitu, pavouk staví složitou síť a včela zvládá
  navigaci a sociální úkoly bez abstraktního plánování, takže
  složitost chování sama nezvedá stupeň Inteligence zvířete nad
  výchozí 1 ani nezakládá manuální výjimku. Zamítnutá alternativa:
  jeden atribut Inteligence, ze kterého se odvozuje chování,
  autonomie i herní bonusy najednou.
- **E1-30 Autonomie jako odvozená funkční úroveň.** Doporučení:
  autonomie se popisuje sedmi úrovněmi, reaktivní chování, situační
  rozhodování, zkušenostní rozhodování, adaptivní chování,
  plánované chování, strategická autonomie a reflexivní autonomie.
  Není to vědecká škála Inteligence ani povinná lineární škála
  a může se lišit mezi jedinci téhož druhu podle zkušeností
  a vývoje. Odvozuje se z kombinace dílčích parametrů Inteligence,
  instinktů, zkušeností a motivace, ne ze souhrnného skóre ani
  z náhledového stupně. Zvíře na stupni 1 tak může mít autonomii
  situační až adaptivní a manuální výjimka delfína na stupni 8 sama
  o sobě vyšší autonomii nezakládá. Vazba na moduly: M06
  rozhodování a činnosti, M07 preference a rozvrh, M08 paměť a M10
  psychika, u humanoidů M15 lidské schopnosti. ECSS pro autonomii
  v prvním řezu nedefinuje metriku ani adaptér, jen vstupy z dílčích
  parametrů. Zamítnutá alternativa: autonomii ztotožnit se stupněm
  Inteligence, kde zvíře na stupni 1 vypadá jako čistě reaktivní
  a humanoid na nízkém stupni ztrácí samostatnost, kterou mu dávají
  instinkty a zkušenosti.
- **E1-31 Oddělení kapacity, znalostí, dovedností, zkušeností
  a autonomie.** Doporučení: Inteligence je kognitivní kapacita
  a nesmí automaticky přidělovat znalosti. ECSS katalog nese
  kapacitu druhu, znalosti nesou jedinec v M08 paměti, skupina
  v kultuře a artefakty, dovednosti vznikají praxí a zkušenosti
  historií jedince, viz koncept
  `organismus/navrhy/koncept-uceni-a-predavani-znalosti.md`.
  Vysoký dílčí parametr učení nebo používání nástrojů tedy jen
  určuje, jak rychle a zda vůbec se znalost osvojí, ne že ji tvor
  má. Zamítnutá alternativa: kapacitu, znalost a dovednost slít do
  jednoho čísla, kde chytrý tvor automaticky umí řemeslo a zvíře
  s dobrou pamětí vypadá jako nositel kultury.
- **E1-32 Herní důsledky humanoidů podle oblastí.** Doporučení:
  u humanoidů neexistuje jeden atribut Inteligence zvyšující
  všechno. Herní důsledky se odvozují z dílčích parametrů podle
  oblastí, paměť na kapacitu znalostí a zapamatování receptů, učení
  na rychlost osvojování dovedností, hloubka uvažování na
  dostupnost složitějších konceptů, řešení problémů na efektivitu
  technických úloh, plánování na délku a složitost plánů, sociální
  komunikace a vztahy na vyjednávání a vedení a používání nástrojů
  na práci s nástroji, viz i použitelnost zbraní jako nástrojů
  v konceptu zbraní. Odvození patří do adaptéru a herního systému
  podle E1-13, ne do univerzálního jádra ECSS, a náhledový stupeň
  zůstává jen hrubá kategorizace pro porovnání s DrD. Zamítnutá
  alternativa: souhrnnou Inteligenci převést na jeden bonus ke
  všem kognitivním činnostem, kde specializace postav mizí.
- **E1-33 Tři vrstvy výkonu.** Doporučení: rozlišovat základní
  kapacity druhu, rozvinuté schopnosti jedince podle věku,
  zkušeností a učení a aktuálně dostupný výkon ovlivněný únavou,
  stresem a zdravím. Katalog ECSS nese jen první vrstvu, tedy
  typického dospělého jedince a rozsahy druhu podle E1-24.
  Rozvinutá vrstva patří genetice a instanci Organismu a učení
  podle konceptu učení a znalostí, aktuální výkon stavům jedince,
  únava v M03 potřebách, stres v M10 psychice a zdraví v M12
  vitalitě a zdraví. Základní kapacita se stavem jedince
  nepřepisuje. Zamítnutá alternativa: unavenému nebo zraněnému
  tvorovi snižovat katalogové skóre, kde se druh, jedinec
  a okamžitý stav slijí do jednoho čísla.

Rozhodnutí Jana 2026-12-15 o rozsazích kolem indexu a návrhy
k jeho provedení. Index daných hodnot určuje průměrnou hodnotu
druhu, ale budeme potřebovat rozsahy kolem indexu pro určitou míru
náhodné individuality. Anatomie je návrh pro 1C. Rozsahy kolem indexu
Jan nařídil zapracovat už do kódu 1A, viz bod 1 sekce 15, s pracovními
hodnotami podle Q5 v sekci 0.7. Dál se ladí v prototypu v Google
Tabulkách na listech Rozsahy indexu a Rozsahy parametrů a doladěné
hodnoty nahradí pracovní:

- **E1-34 Tvar rozsahu kolem indexu.** Doporučení: index dílčího
  parametru i souhrnné vlastnosti je průměrná hodnota druhu a katalog
  vedle něj nese rozptyl v bodech skóre, ze kterého se odvozuje dolní
  a horní mez rozsahu individuality, omezená rozsahem škály 0 až 1000
  a stropem vlastnosti 700 u humanoidů a 800 u běžných biologických
  profilů. Rozsah průměrnou hodnotu obsahuje a šířka rozsahu je data
  katalogu s proveniencí a stavem důkazu, v prototypu odhadnutá.
  Rozsah se definuje pro vlastnosti a dílčí parametry používají
  rozptyl své vlastnosti, dokud se pro parametr nerozhodne vlastní.
  Navazuje na E1-24 rozsahy hodnot druhu, které tím dostávají tvar
  průměr a rozptyl místo jen minima a maxima tělesných rozměrů.
  Zamítnutá alternativa: rozsah jako procento z indexu, kde nízký
  index má uměle úzký rozsah a vysoký uměle široký, ačkoli škála
  je společná.
- **E1-35 Generování jedince z rozsahu.** Doporučení: jedinec se
  z rozsahu kolem indexu generuje deterministicky podle semene, aby
  simulace zůstala opakovatelná, stejné semeno dalo téhož jedince
  a hashe logů se neměnily náhodou mimo semeno. Individualita není
  nezávislá pro každý parametr: jedinec má společný faktor, například
  celkovou zdatnost a velikost, a k němu menší dílčí odchylky
  parametrů v jejich rozsazích. Vygenerované hodnoty patří genetice
  a instanci Organismu, katalog dál nese jen průměr a rozsah druhu
  a základní kapacita druhu se jedincem nepřepisuje, viz E1-33.
  Kód 1A používá pracovní tvar rozdělení podle Q5: trojúhelníkový
  faktor ze dvou rovnoměrných losů, společný faktor váhou 0,6 a dílčí
  odchylku parametru váhou 0,4, se šířkami rozptylů 40 až 50 bodů.
  Konečný tvar, například oříznuté normální rozdělení s rozptylem
  jako směrodatnou odchylkou, se rozhodne před 1C. Zamítnutá alternativa: losovat každý
  parametr nezávisle rovnoměrně mezi minimem a maximem, kde vznikají
  tvorové extrémní ve všem najednou a průměr druhu v populaci
  nesedí na index.
- **E1-36 Validace překryvu rozsahů.** Doporučení: překryv rozsahů
  dvou druhů na škále sám není laps ani chyba, pořadí druhů určuje
  průměr, tedy index, a jedinec slabšího druhu může být v parametru
  lepší než jedinec silnějšího druhu. Validace překryvy počítá
  a varuje až u rozsahu, který přesahuje strop vlastnosti, opouští
  kategorii druhu o celé pásmo, nebo je tak široký, že průměr
  přestává druh popisovat. V prototypu se překryv počítá vzorci
  pro každou vlastnost a entitu, aby bylo vidět, kde se druhy
  v individualitě potkávají. Zamítnutá alternativa: překryv rozsahů
  zakázat, kde by se druhy musely na škále uměle rozestupovat
  a individualita by zmizela právě u blízkých druhů.

Otevřené otázky konceptu zúžené na první řez: které vlastnosti jsou
povinné pro plnohodnotný profil, přesné dílčí metriky a váhy Síly,
pozemního pohybu, letu, plavání, Odolnosti a Obratnosti, kteří biologičtí zástupci budou referencí 800 a
zda referencí bude druhový průměr, typický dospělý jedinec, nebo doložený
výjimečný jedinec, a jak se schvalují anomálie nad 800. Plán je nechává
otevřené a první řez je neblokuje, protože kotvy a váhy jsou data modelu
s verzí.

## 14. Rizika

- Rozsah: katalog, klasifikace, podobnost, hybridy a adaptéry jsou další
  velký projekt vedle GEO a Organismu. První řez je úzký schválně a věci
  ze sekce 0.3 se do něj nesmí vrátit bez rozhodnutí Jana.
- Kalibrace jako fakta: kotvy a cíle jsou herní konvence. Provenience,
  stav důkazu a verze modelu musí zůstat viditelné, jinak se pracovní
  hodnoty začnou číst jako měření.
- Duplicita: referenční druhy dnes žijí v `ReferenceCreatures` a společná
  data v `sdilene/`. ECSS musí být zdroj, ze kterého se presety generují,
  ne další místo ručního opisování hodnot. Proto kontrola regenerace a
  zákaz ručních přepisů mimo odchylky.
- Zpětné promítnutí atributů do náhledu stupňů v kroku 1C je provizorní.
  Nesmí se tvářit jako naměřený profil ani jako závazná herní škála, jinak
  první katalog zdědí dnešní pracovní odhady a humanoidní orientaci
  pravidel jako zdánlivě ověřené univerzální škály.
- Míchání prostředí pohybu: rychlosti letu zapsané v pozemních
  metrikách, jako dřív u sovy a netopýra v prototypu, posunou tvora na
  pozemní škále a skryjí jeho skutečný pozemní výkon. Rozdělení pohybu
  a validace štítků prostředí tomu mají bránit.
- Změna presetů může změnit chování scénářů Organismu a hashe logů.
  Přepnutí testů na generované presety je proto samostatné rozhodnutí po
  srovnání, ne součást prvního řezu.

## 15. Další kroky

1. E1-01 a E1-05 Jan schválil a výběr 1A rozhodl v sekci 0.5.
   E1-06 a E1-13 jsou odložené, E1-10 je rozhodnutá hlavním katalogem
   21 entit podle sekce 4.1 a E1-16 až E1-22 se řídí doporučenými
   postupy sekce 0.5. Rozhodnutí o Inteligenci zvířat je v sekci 0.6
   a jeho provedení v tabulce a potom v kódu v E1-28. Výchozí stupeň 1
   zvířat a stupeň 0 se štítkem `bez_mozku` jsou v kódu podle Q4 a Q6
   v sekci 0.7, zbytek E1-28 čeká. E1-02, E1-04 a E1-07 až E1-12 zůstávají návrhy
   pro další fáze, pokud je Jan nerozhodne dřív. Návrhy E1-29 až
   E1-33 z konverzace o UCI, autonomie a oddělení instinktů,
   schopností, znalostí, dovedností, zkušeností a autonomie, čekají
   na rozhodnutí a do kódu ani tabulky se zatím nepromítají.
   Rozhodnutí o rozsazích kolem indexu je v návrzích E1-34 až E1-36.
   Jan 2026-12-15 nařídil zapracovat je do hotového kódu fáze 1A:
   rozptyl v bodech skóre u vlastnosti s přepisem u metriky a entity,
   rozsah ve skóre vlastnosti i parametru omezený škálou a stropy
   700 a 800, generování jedince deterministicky podle semene se
   společným faktorem a validace překryvu. Šířky rozptylů 40 až 50
   bodů, trojúhelníkový tvar rozdělení se společným faktorem 0,6 a
   dílčí odchylkou 0,4 (Q5) a práh příliš širokého rozsahu
   100 bodů jsou pracovní odhady, ne doladěná kalibrace, a ladí se
   dál v prototypu na listech Rozsahy indexu a Rozsahy parametrů.
2. Povinný krok před převzetím čísel z prototypu v Google Tabulkách
   (P4): ověřit vzorce transformací. Pokud počítají z rozložení
   katalogu, tedy min, max nebo percentil přes katalog, přestaví se na
   fixní kotvy podle sekce 5.2. Do té doby se čísla z prototypu
   nepřebírají do `ecss/model/` ani `ecss/katalog/`. Podle dosavadního
   popisu, který v repu ověřit nejde, prototyp drží hlavní katalog
   s tvorem v řádku a `metric_id` ve sloupcích, pohyb rozdělený podle
   prostředí, deset dílčích parametrů Inteligence, list rozšíření
   s vydrou, list dalších zástupců a list top zástupců napojený vzorci
   na hlavní katalog. Doplní se do něj člověk na lidském stropu (P5)
   a skutečné surové hodnoty geparda, sokola a delfína (P1). Prototyp
   je nástroj ladění kalibrace, ne zdroj pravdy.
3. Implementace fáze 1A na větvi `ecss-rez-1`, průběžný audit jako
   brána, potom 1B a 1C podle sekce 11 až po Janově pokynu.
4. Konkrétní referenční entity pro přírodní kalibraci smyslů a výbušnosti
   a závazná herní škála jako samostatné body po prvním řezu.
