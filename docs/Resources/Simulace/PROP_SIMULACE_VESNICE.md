# PROP: simulace života ve vesnici

Stav: **návrh**, čeká na schválení Jana. Větev `simulace-vesnice` (z `origin/main` `e5d0d61`). Datum: 2026-12-04. Rozhodnutí začít: Jan t1245. Kód se v tomto kroku nepíše. Testy zatím neděláme (t1240).

Citace `[n]` odkazují na [ZDROJE.md](../ZDROJE.md).

## Účel

Ověřit, že jde v C# bez Godotu rozběhnout malou vesnici jako **simulační jádro**: vesničané s potřebami a cílem, dobytek a predátoři, rozhodování z potřeb, pevný tik a měřitelný rozpočet. Hra z toho má později číst stav a události; vykreslení sem nepatří.

Navazuje na už zapsaný model tvora (jádro + katalog modulů + specifikace). Nezavádí druhý systém entit.

## Rozsah prvního prototypu

- **Headless C# knihovna**, oddělená od generování světa (`Willage.Gen`). Návrh umístění: `cs/Willage.Sim` (a později testy vedle). Godot, grafika ani síť v prvním prototypu nejsou.
- **Scéna:** jedna vesnice, přibližně **20 vesničanů**. Každý má potřeby a **cíl** (např. práce, pecovat o potřebu, jít spát). K tomu **dobytek** a **predátoři**.
- Druhy jen z už zapsaných příkladů (vesničan; hospodářská zvířata jako tur, ovce, kur; predátor jako vlk; volitelně jelen jako volná zvěř). Nové druhy (třeba liška) se nezavádějí — viz [hodnocení](https://github.com/Utalag/Willage_Client/blob/gpt-navrhy/docs/navrhy/gpt/2026-12-03-architektura-simulace/HODNOCENI.md).
- **Rozhodování z potřeb** skórováním užitku, rozhodnutí **rozložená v čase**.
- **Pevný simulační tik 10–20 Hz** a orientační rozpočet **asi 2–4 ms** na tik v průměru.
- **Prostorová mřížka**; interakce jdou jako **události**.
- **Tenká paměť entit:** důležité interakce a vztahové hodnoty (náklonnost, hněv). Drby a kronika až později.
- **Všímavost** je v prvním prototypu (**rozhodnuto t1250**): vstupy a výstupy, ověření překrytím, pasivní a aktivní postřeh, ukazatel podezření a **tři seznamy** — whitelist, blacklist a seznam zájmu (t1250 / t1251 / t1252). Viz [Všímavost](../Spolecne/Vsimavost_PARAMETRY.md#seznamy).
- První scéna je **uzavřený výřez** (mřížka + značky zdrojů, budov, výběhu). Napojení na ostrovní terén a geologii se odkládá; simulace má vůči prostředí jen obecné rozhraní (průchodnost, zdroj, budova), jak už navrhuje [51]. Vítr je korekce pachu ve všímavosti, ne samostatný systém počasí.

Do prvního prototypu **nepatří:** stopování, hledání a ukrývání, plný boj, úroveň detailu vzdálených populací, textová AI vrstva, příchod a odchod NPC, obchod a ekonomika vesnice, rozmnožování. Místo pro ně se nechá v rozhraní, ale nestaví se. Vnímání, vítr jako korekce pachu a tři seznamy (reakce i zájem) **do prototypu patří** (t1250 / t1251 / t1252).

Počet kolem 20 vesničanů sedí s už zapsaným pravidlem **málo NPC** (t1179): u nich může jít simulace hlouběji, pathfinding je snesitelnější. Cíl 100–200 entit (včetně zvířat) je **orientační strop k měření**, ne rozsah první scény.

## Co už existuje (rešerše)

### Dokumentace

- **Moduly a tvor.** Jednotná architektura (t1195 / t1196): entita je sada zapojených modulů a jejich konfigurace. Jádro první vlny: potřeby a stavy, rozhodování podle priorit, pohyb / útěk (a nezbytné okolí: identita, povaha, činnosti). Kompletní katalog má fáze 1–3 a rozšíření; paměť je v katalogu **rozšíření**, ne jádro. Večer 3. 12. se doplnily moduly složení tvora. Organizační princip: univerzální jádro + katalog + specifikace (zvěř, humanoid, nestvůra, postava). Viz [Moduly](../Spolecne/Moduly_PARAMETRY.md), [Popis tvora](../Spolecne/Tvor_PARAMETRY.md), [Principy postavy](../Principy/Postava_PRINCIPY.md) (P12–P15).
- **Stavy.** Sdílený základ 0–100: hlad, žízeň, únava, stres (u zvěře i strach), štěstí; volitelně frustrace a stud. Význam krajů a prahy „kritický“ nejsou rozhodnuté. Zdraví, hygiena a zábava jako stav zůstávají otevřené. Viz [Živá bytost](../Spolecne/ZivaBytost_PARAMETRY.md), inspirace [39].
- **NPC.** Pořadí priorit: akutní přežití → bezpečí a spánek → práce a obživa → sociální a psychické potřeby. Způsoby uspokojení (vlastní zásoby, sběr / lov, nákup, práce). Rodina, `Domov`, lehký `Rozvrh`. Paměť, drby, vztahy a kronika jsou u NPC zapsané jako možné rozšíření, ne povinné jádro (t1179, [39]). Viz [NPC](../NPC/_PARAMETRY.md).
- **Zvěř a nestvůry.** Zjednodušené potřeby podle druhu (t1180). Chovaná zvířata berou uspokojení z [Chovu](../Spolecne/Chov_PARAMETRY.md). Nestvůra není třetí biologie: specifikace zvěře nebo humanoida plus hrozba; hlad může hnát k vesnici, strach z ohně / světla. Zda první verze vůbec má boj, je u nestvůr pořád otevřené.
- **Návrh GPT k architektuře simulace [51]** a jeho [hodnocení](https://github.com/Utalag/Willage_Client/blob/gpt-navrhy/docs/navrhy/gpt/2026-12-03-architektura-simulace/HODNOCENI.md). Převzato zúženě (společný princip profilů, oddělení rozhodování a vykonání, LOD jako směr, paměť jako rozšíření). Zamítnuto jako jedna věc k zapracování: celý balík ~16 modulů a nový ověřovací druh. Do Resources se z toho už dostal katalog a fáze; tenhle PROP z toho bere hodiny, rozhraní vůči prostředí a pořadí „nejdřív jádro, pak hloubka“, ne kompletní katalog znovu.
- **Paměť a výkon (poznámky k AI).** Entity si mají pamatovat důležité interakce a pomocné hodnoty vztahů (t1228). Návrh stupnice vztahů −100 … +100; vzpomínky jako krátké záznamy „kdo, co, kdy, jak silně“. Rozložení rozhodnutí, prostorová mřížka a fronta cest; orientační rozpočet 2–4 ms. AI zůstává **volitelná asynchronní textová vrstva**: pravidla rozhodují, model jen mluví. Viz [poznámky k AI](../AI/AI_NPC_POZNAMKY.md).
- **Všímavost (t1248 / t1249 / t1250 / t1251 / t1252).** Schválený model vnímání pro všechny živé bytosti, zapsaný ve [Všímavosti](../Spolecne/Vsimavost_PARAMETRY.md), včetně whitelistu, blacklistu a seznamu zájmu. Patří už do prvního prototypu. Dřív bylo vnímání jen v pozdějších rozšířeních.

### Kód a testy

V `cs/` je dnes **generování světa** (geologie, klima, voda, náhledy), ne život entit. `PrusakSimulace` je scénář průsaku vody, `UdalostiJson` jsou geologické události. V C# ani v prototypu Godotu není entita s potřebami, tik vesnice, utility rozhodování, paměť vztahů ani fronta cest pro tvory. Simulace vesnice se staví **jako nová knihovna**, ne jako rozšíření `Willage.Gen`.

## Návrh

### Vazba na existující modul tvora

Prototyp **skládá entity z už zapsaných modulů**, jen v první vlně bere úzkou sadu:

| Modul | V prototypu |
|---|---|
| `identita`, `potreby`, `povaha_rysy` | ano, datový základ z živé bytosti |
| `rozhodovani`, `cinnosti`, `pohyb` | ano, jádro chování |
| `vyziva` | zjednodušeně: jídlo a voda jako značky zdrojů na mřížce, ne plný katalog postupů |
| `rozvrh`, `socialni_vazby` | zlehka (denní rámec, rodina / stádo); ne minutová simulace |
| `pamet` | tenká verze (viz níže), dřív než v katalogové „fázi rozšíření“, protože to Jan požádal (t1228) |
| `casovani` | jako **infrastruktura knihovny**, ne jako data jedné entity (otázka v katalogu tím zůstává otevřená) |
| `vnimani` | ano, v prvním prototypu (t1250), včetně tří seznamů (t1250–t1252); viz [Všímavost](../Spolecne/Vsimavost_PARAMETRY.md#seznamy) |
| `boj`, `uroven_detailu`, `populace`, `rozmnozovani` | rozhraní případně připravit, chování až v pozdějších krocích |
| `atributy`, `uroven_vitalita`, `presvedceni`, `povolani`, `dovednosti` | u vesničana můžou viset jako data specifikace, ale první prototyp z nich ještě nepočítá kvalitu práce ani vzestup úrovně |

Specifikace se nemění: vesničan je humanoid + povolání / dovednosti; dobytek je profil chovaného zvířete; predátor je zvěř (dravec) s konfigurací teritoria a hladu k vesnici. Hráčova postava se stejným jádrem je otevřená otázka.

### Hodiny a rozpočet

Simulační čas je oddělený od vykreslování. Knihovna běží v **pevném tiku 10–20 Hz** (přesnou hodnotu zvolí Jan). V jednom tiku se aktualizují stavy, zpracují události, posune pohyb a provede jen **část** rozhodnutí.

Orientační rozpočet je **asi 2–4 ms na tik v průměru** (pravidlo palce z poznámek k AI, ne změřené číslo). Špička jednoho tiku smí občas přelézt, ale nesmí se to stát pravidlem. Cesty se nepočítají všem najednou: jdou **frontou** a opakují se z **mezipaměti**, dokud se cíl nebo překážka nezmění ([51]).

Rozhodování se **střídá**: v jednom tiku se přepočítá jen podmnožina entit (např. kruhovým střídáním nebo podle naléhavosti). Zbytek drží platný záměr. Tím se 20 i později 100–200 entit vejde do rozpočtu, aniž by všechny „myslely“ 10–20krát za sekundu.

Úroveň detailu (detailní / běžná / vzdálená) v prvním prototypu **není**. Hodiny a střídání mají nechat prostor, aby šla později přidat.

### Prostorová mřížka a události

Entity, zdroje, budovy a výběh leží na **2D mřížce** (velikost buňky a rozloha scény se zvolí při implementaci, bez předčasných čísel v tomto PROP). Mřížka slouží k sousedství, hledání cíle v okolí a k limitu, koho se týká událost. Není to herní geologie ani ostrovní terén.

Interakce se nepíšou jako přímé volání „A změní B“. Vzniká **událost** (někdo se najedl, došel ke zdroji, predátor zahrozil stádu, došlo ke krádeži nebo hádce). Odběratelé (potřeby, paměť, činnosti) na ni reagují v tiku. Událost je zároveň vstup do paměti.

Pohyb v prototypu stačí jednoduchý: krok k cíli po mřížce, fronta a mezipaměť cest, ustoupení při blokaci. Algoritmus hledání cesty se v tomto zápisu nerozhoduje.

### Rozhodování z potřeb

**Návrh: skórování užitku** (utility / considerations) [52][53], ne strom podmínek a ne plánovač cílů.

Každý kandidát činnosti (jít k vodě, jíst ze spíže, pracovat, spát, utíkat, pást se, lovit, …) dostane skóre z aktuálních stavů, situace a konfigurace profilu. Vybere se nejlepší (nebo jeden z nejlepších, aby se chování nelepilo). Pořadí priorit u NPC [39] do skóre **vstupuje jako váhy a prahy**, ne jako tvrdý žebříček, který by vždycky zakázal nižší potřebu. Ostré výjimky zůstanou jen u ohrožení života (kritická žízeň, bezprostřední hrozba).

Proč tahle volba:

- Stejný modul `rozhodovani` obslouží vesničana, dobytek i predátora; liší se konfigurace a sada kandidátů, ne kód.
- Potřeby běží vedle sebe (hlad i únava, hlad i přítomnost vlka). Strom podmínek by to brzy rozvětvil.
- Střídání v čase je přirozené: skóre se nemusí počítat každému v každém tiku.
- Oddělení `rozhodovani` (záměr) a `cinnosti` (vykonání) už je v katalogu a v hodnocení [51] přijaté jako princip.

Plánovač akcí (řetězení kroků dopředu) je na první prototyp těžký. Čistý automat stavů je jednoduchý, ale špatně skládá souběžné potřeby a profily. Kdyby skórování v praxi bylo nepřehledné, lze ho později zúžit; výchozí směr je utility.

Čísla vah a prahů v tomto PROP nejsou. První sada bude dočasná a ladí se podle měření chování, ne podle tabulky zvenku.

### Paměť a vztahy

Tenký modul `pamet`, v souladu s t1228 a poznámkami k AI, ne celý balík drbů a kroniky:

1. **Vztahy (stav).** K potkaným bytostem pomocné hodnoty: náklonnost, hněv; důvěra a strach podle potřeby. Návrh stupnice **−100 … +100** (není to totéž co stavy 0–100 u živé bytosti, ani přesvědčení). Ukládá se jen u potkaných, takže paměť roste zvolna.
2. **Vzpomínky (události).** Krátký záznam „kdo, co, kdy, jak silně“ (boj / hrozba, krádež, pomoc, sympatie, rozhovor). Důležité zůstanou, drobné časem vyblednou, vztahy se zvolna vracejí k normálu. Počet vzpomínek na entitu je omezený.

Událost založí vzpomínku a posune vztah. Pravidla podle vztahů upraví rozhodování (vyhnout se někomu, přijít na pomoc). Textová vrstva, až přijde, dostane jen výtah: vztah slovy a dvě až tři nejsilnější vzpomínky. Způsob mluvy se zvlášť neukládá.

U zvěře stačí hrubší vztahy (stádo, strach z predátora), ne stejně hluboká paměť jako u vesničana.

**Návrh, čeká na potvrzení:** náklonnost, hněv a strach můžou posouvat konkrétního jedince mezi [seznamy reakcí](../Spolecne/Vsimavost_PARAMETRY.md#seznamy) (náklonnost na whitelist, hněv nebo strach na blacklist). Výchozí zařazení podle druhu nebo skupiny tím zůstává; mění se jen výjimky.

### Scéna prototypu

Uzavřený výřez: pár **domů** (domov), značka **zdroje vody**, značka **zásob / práce**, **výběh** dobytka, okolní prostor pro predátora.

- Vesničané uspokojují potřeby podle priorit a mají cíl (práce nebo péče o potřebu podle denního rámce).
- Dobytek se pase / pije / odpočívá ve výběhu, při hrozbě prchá (profil chovu).
- Predátor se drží okolí, při vysokém hladu se přibližuje ke stádu. Hloubka střetu je otevřená otázka: zjednodušené zahánění a útěk, nebo zatím jen souběh bez útoku. Plný modul `boj` až později.

Hráč do scény v prvním prototypu nemusí vstupovat. Výstup je deník tiku, počty událostí a měření času.

### Všímavost (vnímání)

Model je **schválený** a **patří do prvního prototypu** (t1248 / t1249 / t1250 / t1251 / t1252). Celý rozpis je ve [Všímavosti](../Spolecne/Vsimavost_PARAMETRY.md), tady jen začlenění do prototypu.

Každá bytost má výstupy (rádius pachu, rádius zvuku, viditelnost z velikosti, pohybu, světla a krytí) a vstupy (rádius čichu, rádius sluchu, zrak jako výseč — za zády nevidí). Ověření nastane, když se výstup jedné protne s odpovídajícím vstupem druhé. Činnost a vítr výstupy korigují (plížení ztiší a zpomalí, běh zvýší hluk; vítr natahuje pach po směru a zkracuje ho proti větru). Detekce nejde hodem kostkou v tiku, ale **ukazatelem podezření**, který podněty plní a časem klesá (klid → podezření → zjištěno). Pasivní všímavost je základní procento s korekcemi; aktivní dává bonus, ale bytost mezitím nedělá jinou činnost.

Každá entita má **tři seznamy** (t1250 / t1251 / t1252). Na protějšek na **whitelistu** reaguje klidem a pohodou, na **blacklistu** ohrožením, na nezařazeného obezřetností. **Seznam zájmu** jsou cíle, které se zapínají podle potřeb: hladový vlk má aktivní kořist a loví, najedený má kořist neaktivní a bere ji jako nezařazeného; whitelist vlka tvoří družka a smečka. Cíle mají **priority** (u lovce třeba laň, prodejce i manželka): primárně jde na lov, cestou může zastavit a vyřídit potkaný cíl, nebo se priority přehodnotí. Whitelist a blacklist jsou **stabilní**; mění se hlavně aktivní zájem podle potřeb. Srny se navzájem neplaší, vesničané se ve vesnici volně pohybují a neberou se jako hrozba ani se zbytečně nevyhledávají. Když se vesničan chce určité osobě vyhnout, spustí se strach, vyhýbání a obezřetnost.

**Návrh, čeká na potvrzení:** síla podnětu roste s hloubkou překrytí rádiusů. Dál (viz [Všímavost](../Spolecne/Vsimavost_PARAMETRY.md#seznamy)): vnímání běží u všech a seznam určuje jen reakci (whitelist neplní podezření, nezařazený ho plní normálně, blacklist zrychleně); seznamy mají výchozí pravidla podle druhu nebo skupiny a výjimky pro jedince; paměť a vztahové hodnoty posouvají jedince mezi seznamy (náklonnost na whitelist, hněv nebo strach na blacklist). Priorita cíle ze síly potřeby, hodnoty cíle a vzdálenosti; příležitost cestou se vyřídí, pokud hlavní cíl nespěchá, rozdělaný hlavní cíl se pamatuje, při změně priorit se odloží nebo zahodí. Časový limit „krátké věci“ je otevřený.

Stopování, hledání a ukrývání na všímavost navážou později; nejsou součástí tohoto schválení.

## Pozdější rozšíření

Po ověření jádra, každé na vlastní větvi, v tomto duchu:

- **Stopování, hledání, ukrývání** — navazují na schválenou všímavost; hodí se k lovu a predátorům.
- **Boj** — až bude rozhodnutý rozsah; životy čte z `uroven_vitalita`.
- **Úroveň detailu** — vzdálené entity zjednodušeně, bez zahození stavu při přechodu [51].
- **Volitelná AI textová vrstva** — asynchronně, pravidla rozhodují, model jen mluví; hra bez modelu zůstane hratelná.
- Rodina a zásoby do hloubky, obchod, příchod a odchod, kvalita práce, plán rozvoje, populace.

Geologie a ostrovní terén se nepřipojují, dokud k tomu nebude důvod. Rozhraní prostředí má zůstat úzké.

## Měření a kritéria úspěchu

Měří se v headless běhu, bez Godotu. Testy teď nespouštíme; měřicí program (čas tiku, počty událostí, průběh potřeb) se doplní v implementačních krocích a výsledky sem zapíšou do [Výsledků](#výsledky).

**Co měřit**

- čas tiku: průměr, medián, maximum, podíl tiků nad 4 ms;
- počet rozhodnutí za tik a spravedlnost střídání (nikdo nesmí dlouho čekat, když má kritickou potřebu);
- délka fronty cest a využití mezipaměti;
- průběh potřeb přes herní den (hlad, žízeň, únava) u vzorku vesničanů a zvířat;
- počet a typ událostí (uspokojení potřeby, hrozba, střet, zápis do paměti);
- růst paměti (počty vztahů a vzpomínek);
- všímavost: počty ověření, stav podezření, typ reakce podle seznamu (klid / obezřetnost / ohrožení) a aktivní cíle v seznamu zájmu;
- při stejném semínku stejný průběh (připravenost na pozdější testy, teď se sada nespouští).

**Kritéria úspěchu prvního prototypu** (návrh, potvrdí Jan)

1. Scéna ~20 vesničanů + dobytek + několik predátorů běží headless po celý herní den v průměru **do 2–4 ms** na tik.
2. Potřeby opravdu řídí chování: při dostupném zdroji se kritický hlad nebo žízeň řeší dřív než zbylá práce.
3. Interakce jdou jako události; důležité z nich zůstanou ve vzpomínkách a posunou vztahy.
4. Knihovna nemá závislost na Godotu ani na `Willage.Gen`.
5. Entity odpovídají specifikacím tvora, ne souběžnému modelu.
6. Seznamy drží klid ve stádu a ve vesnici a zapínají zájem podle potřeb: typičtí soukmenovci se navzájem neplaší, vesničané se neberou jako ohrožení, hladový lovec jde za aktivní kořistí.

## Rizika

- **Hledání cest** je známé riziko i při malém počtu NPC, jakmile přibude dobytek a predátoři. Fronta a mezipaměť jsou nutná součást prvního pohybu, ne pozdější optimalizace.
- **Špičky rozhodnutí**, když se střídání neuhlídá nebo všichni najednou změní cíl (poplach).
- **Rozsah.** Katalog modulů je širší než první vlna; hrozí dostavět boj nebo ekonomiku dřív, než umí 20 vesničanů žít z potřeb. Všímavost je v prototypu (t1250); počítání překrytí rádiusů může přidat zátěž, je potřeba ho měřit.
- **Váhy užitku** se můžou stát nepřehledným laděním. Začít úzkou sadou činností a zapsanými prioritami NPC.
- **Dvě pravdy o entitě**, kdyby se stav v knihovně odchýlil od dokumentace tvora. Prototyp má číst stejná jména modulů a stavů.
- **Časový poměr dne.** Při běhu 1:1 je herní den dlouhý na zkoušky; při velkém zrychlení se tik a „lidské“ činnosti snadno rozjedou. Poměr je otevřená otázka.

## Kroky implementace

Každý krok má **vlastní větev** z předchozí (malé commity, do `main` až po schválení, sloučení přes Willage-backend). Kód začíná až po schválení tohoto PROP.

| Krok | Návrh větve | Co vznikne |
|---|---|---|
| 0 | `simulace-vesnice` | Tento PROP, odkazy, záznam v deníku. **Hotovo v tomto kroku.** |
| 1 | `sim-hodiny` | Pevný tik, hodiny, měření času tiku. Ještě bez chování. |
| 2 | `sim-entity` | Entita jako sada modulů; identita, potřeby 0–100, povaha. |
| 3 | `sim-prostor` | Mřížka, umístění, jednoduchý pohyb, fronta a mezipaměť cest, sběrnice událostí. |
| 4 | `sim-rozhodovani` | Skórování užitku, střídání rozhodnutí, oddělení záměru a vykonání. |
| 5 | `sim-cinnosti` | Základní činnosti: pít, jíst, spát, procházet, zástupná práce. |
| 6 | `sim-vesnicani` | Scéna ~20 vesničanů s potřebami, cílem a lehkým rozvrhem. |
| 7 | `sim-dobytek` | Profil chovaného zvířete (existující druhy). |
| 8 | `sim-predatori` | Predátor a vztah ke stádu; hloubka střetu podle rozhodnutí Jana. |
| 9 | `sim-pamet` | Tenká paměť a vztahové hodnoty napojené na události. |
| 10 | `sim-vsimavost` | Všímavost v prototypu (t1250–t1252): vstupy a výstupy, vítr, podezření, whitelist, blacklist a seznam zájmu s prioritami. Výchozí pravidla druhu / skupiny; vazba paměti a výpočet priority podle toho, zda Jan potvrdí návrhy. |

Pozdější větve (stopy, ukrývání, hledání, boj, LOD, textová vrstva) až po ověření této řady.

## Otevřené otázky

1. Má první prototyp běžet na **10, nebo 20 Hz**?
2. Jaký má být **časový poměr herního dne** (zrychleně, nebo zatím 1:1 s reálným časem)?
3. Má prototyp obsahovat **zjednodušený střet** predátora se stádem (útěk, zahánění), nebo zatím jen souběh potřeb a pohybu bez útoku?
4. Má stejné simulační jádro běžet i u **hráčovy postavy**, nebo zatím jen u NPC a zvířat?
5. Má první scéna zůstat na **samostatné abstraktní mřížce**, nebo se už napojit na stávající terén?
6. Potvrzuješ sadu druhů z existujících příkladů (**vesničan; tur / ovce / kur; vlk;** případně jelen), bez zavádění nových druhů?
7. **Rozhodnuto (t1250 / t1251 / t1252):** všímavost (včetně whitelistu, blacklistu a seznamu zájmu) patří už do prvního prototypu.

## Výsledky

*(Zatím prázdné. Doplní se po implementačních krocích a měření.)*

## Vazby

- → [Moduly](../Spolecne/Moduly_PARAMETRY.md), [Popis tvora](../Spolecne/Tvor_PARAMETRY.md), [Živá bytost](../Spolecne/ZivaBytost_PARAMETRY.md)
- → [Všímavost](../Spolecne/Vsimavost_PARAMETRY.md#seznamy): vnímání a tři seznamy v prvním prototypu (t1248–t1252)
- → [NPC](../NPC/_PARAMETRY.md), [Nestvůry](../Nestvury/_PARAMETRY.md), [Živočichové](../Zivocichove/_PARAMETRY.md), [Chov](../Spolecne/Chov_PARAMETRY.md)
- → [Poznámky k AI](../AI/AI_NPC_POZNAMKY.md) (paměť, rozpočet, textová vrstva až později)
- → [Prostředí](../Prostredi/_PARAMETRY.md), [Budovy](../Budovy/_PARAMETRY.md): v prototypu značky na mřížce; vítr jako korekce pachu
- → návrh a hodnocení architektury simulace na větvi `gpt-navrhy` [51]
