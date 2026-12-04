# PROP: simulace života ve vesnici

Stav: **schváleno** (Jan t1258). Otázky a návrhy rozhodnuté t1253–t1257. Větev `simulace-vesnice` (z `origin/main` `e5d0d61`). Datum: 2026-12-04. Rozhodnutí začít: Jan t1245. Kód až po schválení tohoto PROP. Testy zatím neděláme (t1240).

Citace `[n]` odkazují na [ZDROJE.md](../ZDROJE.md).

## Účel

Ověřit, že jde v C# bez Godotu rozběhnout malou scénu jako **simulační jádro**: 2–3 NPC s potřebami a cílem, skupinka **3–4 laní**, zajíc a vlk, rozhodování z potřeb, pevný tik **10 Hz** (s možností nastavení) a měřitelný rozpočet **na našem terénu**. Hra z toho má později číst stav a události; vykreslení sem nepatří.

Navazuje na už zapsaný model tvora (jádro + katalog modulů + specifikace). Nezavádí druhý systém entit.

## Rozsah prvního prototypu

- **Headless C# knihovna** `cs/Willage.Sim` (název je návrh; později testy vedle). Godot, grafika ani síť v prvním prototypu nejsou. Na typy `Willage.Gen` **nenavazuje přímo**: terén čte přes **tenké rozhraní nebo adaptér** z výstupu generátoru (t1253), ne jako rozšíření geologie.
- **Scéna:** uzavřený výřez **na našem terénu**, **2–3 NPC**. Každý má potřeby a **cíl** (např. práce, pečovat o potřebu, jít spát). K tomu skupinka **3–4 laní**, **zajíc polní** a **vlk**. Dobytek, kur a hospodářské stádo do prototypu **nepatří** (t1253); skupinka laní a její stádovost **patří** (t1256).
- Druhy: NPC z existující specifikace humanoida; laně jsou samice už zapsaného [jelena evropského](../Zivocichove/Strunatci/Savci/Jelenoviti/Jelen/JelenEvropsky/_PARAMETRY.md), ne nový druh; vlk z existujícího profilu; **zajíc polní** je nový stručný profil (t1253). Liška se nezavádí — viz dřívější [hodnocení](https://github.com/Utalag/Willage_Client/blob/gpt-navrhy/docs/navrhy/gpt/2026-12-03-architektura-simulace/HODNOCENI.md).
- **Rozhodování z potřeb** skórováním užitku, rozhodnutí **rozložená v čase**. U **hráčovy postavy** se rozhodovací část **nepoužije** (t1253): postava se rozhoduje sama, vnímání ale sdílí.
- **Pevný simulační tik 10 Hz** s možností nastavení (t1256) a orientační rozpočet **asi 2–4 ms** na tik v průměru. **Herní den je zrychlený**, poměr půjde nastavit (t1253).
- **Terén z výstupu generátoru**; mřížka smí zůstat jako index. Interakce jdou jako **události**.
- **Tenká paměť entit:** důležité interakce a vztahové hodnoty (náklonnost, hněv). Drby a kronika až později.
- **Všímavost** je v prvním prototypu (**rozhodnuto t1250**): vstupy a výstupy, ověření překrytím, pasivní a aktivní postřeh, ukazatel podezření a **tři seznamy** — whitelist, blacklist a seznam zájmu (t1250 / t1251 / t1252). Hráč dostává stejné informace, i jen vizuálně: herně nevnímaná entita se mu nezobrazí (t1253). Viz [Všímavost](../Spolecne/Vsimavost_PARAMETRY.md#seznamy) a [hráčova postava](../Spolecne/Vsimavost_PARAMETRY.md#hráčova-postava).
- První scéna je **uzavřený výřez na terénu z `Willage.Gen`**. Geologické vnitřnosti se do simulace netahají; adaptér poskytne průchodnost, výšku, značky zdrojů a budov, v duchu obecného rozhraní [51]. Vítr je korekce pachu ve všímavosti, ne samostatný systém počasí.

Do prvního prototypu **nepatří:** stopování, hledání a ukrývání, **podrobný boj**, úroveň detailu vzdálených populací, textová AI vrstva, příchod a odchod NPC, obchod a ekonomika vesnice, rozmnožování, dobytek, kur a hospodářské stádo. Místo pro pozdější rozšíření se nechá v rozhraní, ale nestaví se. Vnímání, vítr jako korekce pachu, tři seznamy, **stádovost** (vznik a rozpad skupiny, bonusy podle sousedů, sdílený poplach, nebezpečnost skupiny) a **zjednodušený lov** s vyhodnocením smrt/život při dostižení **do prototypu patří** (t1250–t1257).

Počet **2–3 NPC** sedí s už zapsaným pravidlem **málo NPC** (t1179): u nich může jít simulace hlouběji, pathfinding je snesitelnější. Cíl 100–200 entit (včetně zvířat) zůstává **orientační strop k měření**, ne rozsah první scény.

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

V `cs/` je dnes **generování světa** (geologie, klima, voda, náhledy), ne život entit. `PrusakSimulace` je scénář průsaku vody, `UdalostiJson` jsou geologické události. V C# ani v prototypu Godotu není entita s potřebami, tik vesnice, utility rozhodování, paměť vztahů ani fronta cest pro tvory. Simulace vesnice se staví **jako nová knihovna**, ne jako rozšíření generátoru. Terén z výstupu `Willage.Gen` čte přes tenké rozhraní nebo adaptér, bez přímé závislosti na typech generátoru (t1253).

## Návrh

### Vazba na existující modul tvora

Prototyp **skládá entity z už zapsaných modulů**, jen v první vlně bere úzkou sadu:

| Modul | V prototypu |
|---|---|
| `identita`, `potreby`, `povaha_rysy` | ano, datový základ z živé bytosti |
| `rozhodovani`, `cinnosti`, `pohyb` | ano, jádro chování; `rozhodovani` se u hráčovy postavy nespouští (t1253) |
| `vyziva` | zjednodušeně: jídlo a voda jako značky zdrojů na terénu, ne plný katalog postupů |
| `rozvrh`, `socialni_vazby` | zlehka (denní rámec, rodina / soukmenovci); ne minutová simulace |
| `pamet` | tenká verze (viz níže), dřív než v katalogové „fázi rozšíření“, protože to Jan požádal (t1228) |
| `casovani` | jako **infrastruktura knihovny**, ne jako data jedné entity (otázka v katalogu tím zůstává otevřená) |
| `vnimani` | ano, v prvním prototypu (t1250), včetně tří seznamů (t1250–t1252); viz [Všímavost](../Spolecne/Vsimavost_PARAMETRY.md#seznamy) |
| `boj`, `uroven_detailu`, `populace`, `rozmnozovani` | rozhraní případně připravit, chování až v pozdějších krocích |
| `atributy`, `uroven_vitalita`, `presvedceni`, `povolani`, `dovednosti` | u vesničana můžou viset jako data specifikace, ale první prototyp z nich ještě nepočítá kvalitu práce ani vzestup úrovně |

Specifikace se nemění: NPC je humanoid + povolání / dovednosti; laň a zajíc jsou profily zvěře (ne chov); vlk je zvěř (dravec) s konfigurací teritoria a hladu ke kořisti. Hráčova postava sdílí vnímání, ale ne rozhodování (t1253).

### Hodiny a rozpočet

Simulační čas je oddělený od vykreslování. Knihovna běží v **pevném tiku 10 Hz** s možností nastavení (t1256). V jednom tiku se aktualizují stavy, zpracují události, posune pohyb a provede jen **část** rozhodnutí.

Orientační rozpočet je **asi 2–4 ms na tik v průměru** (pravidlo palce z poznámek k AI, ne změřené číslo). Špička jednoho tiku smí občas přelézt, ale nesmí se to stát pravidlem. Cesty se nepočítají všem najednou: jdou **frontou** a opakují se z **mezipaměti**, dokud se cíl nebo překážka nezmění ([51]).

Reálný čas tiku a herní čas dne jsou oddělené. **Rozhodnuto (t1253):** herní den poběží **zrychleně** a **poměr půjde nastavit**.

Rozhodování se **střídá**: v jednom tiku se přepočítá jen podmnožina entit (např. kruhovým střídáním nebo podle naléhavosti). Zbytek drží platný záměr. První scéna je malá (2–3 NPC a zvěř); střídání má nechat prostor i pro pozdější větší počet entit, aniž by všechny „myslely“ v každém tiku.

Úroveň detailu (detailní / běžná / vzdálená) v prvním prototypu **není**. Hodiny a střídání mají nechat prostor, aby šla později přidat.

### Terén, prostor a události

**Rozhodnuto (t1253):** scéna poběží na **našem terénu**, ne na abstraktní mřížce jako na světě. Prototyp se napojí na **výstup generátoru** (`Willage.Gen`).

Čtení terénu jde přes **tenké rozhraní nebo adaptér**, ne přímou závislostí knihovny `Willage.Sim` na typech generátoru. Adaptér (žije vedle simulace) z výstupu generátoru poskytne, co simulace k pohybu a situacím potřebuje: výšku v bodě, průchodnost, případně typ povrchu a značky zdrojů. Vnitřnosti geologie a ostrovního generování se do simulace netahají. Rozhraní se může opřít o myšlenku `ITeren` z [Prostředí](../Prostredi/_PARAMETRY.md), ale `Willage.Sim` na konkrétní třídy `Willage.Gen` neodkazuje.

Mřížka může zůstat jako **index** (sousedství, hledání cíle v okolí, limit, koho se týká událost), položená přes terén. Není to samostatný abstraktní svět.

Interakce se nepíšou jako přímé volání „A změní B“. Vzniká **událost** (někdo se najedl, došel ke zdroji, predátor zahrozil, došlo ke krádeži nebo hádce). Odběratelé (potřeby, paměť, činnosti) na ni reagují v tiku. Událost je zároveň vstup do paměti.

Pohyb v prototypu stačí jednoduchý: krok k cíli po terénu (s oporou indexu), fronta a mezipaměť cest, ustoupení při blokaci. Algoritmus hledání cesty se v tomto zápisu nerozhoduje.

### Rozhodování z potřeb

**Návrh: skórování užitku** (utility / considerations) [52][53], ne strom podmínek a ne plánovač cílů.

Každý kandidát činnosti (jít k vodě, jíst ze spíže, pracovat, spát, utíkat, pást se, lovit, …) dostane skóre z aktuálních stavů, situace a konfigurace profilu. Vybere se nejlepší (nebo jeden z nejlepších, aby se chování nelepilo). Pořadí priorit u NPC [39] do skóre **vstupuje jako váhy a prahy**, ne jako tvrdý žebříček, který by vždycky zakázal nižší potřebu. Ostré výjimky zůstanou jen u ohrožení života (kritická žízeň, bezprostřední hrozba).

Proč tahle volba:

- Stejný modul `rozhodovani` obslouží NPC, zvěř i predátora; liší se konfigurace a sada kandidátů, ne kód. U **hráčovy postavy** se rozhodovací část **nepoužije** (t1253): postava se rozhoduje sama.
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

U zvěře stačí hrubší vztahy (soukmenovci, strach z predátora), ne stejně hluboká paměť jako u NPC.

**Rozhodnuto (t1256):** náklonnost, hněv a strach posouvají konkrétního jedince mezi [seznamy reakcí](../Spolecne/Vsimavost_PARAMETRY.md#seznamy) (náklonnost na whitelist, hněv nebo strach na blacklist). Výchozí zařazení podle druhu nebo skupiny tím zůstává; mění se jen výjimky.

### Scéna prototypu

Uzavřený výřez **na terénu z generátoru**: pár **domů** (domov), značka **zdroje vody**, značka **zásob / práce**, okolní prostor pro zvěř a predátora. Výběh a hospodářská zvířata v prototypu **nejsou**.

- **2–3 NPC** uspokojují potřeby podle priorit a mají cíl (práce nebo péče o potřebu podle denního rámce).
- Skupinka **3–4 laní** (jelen evropský) a **zajíc polní** se pasou / pijí / odpočívají, při hrozbě prchají (profil zvěře, ne chov). Laně tvoří dočasnou skupinu podle stádovosti (vznik a rozpad, bonusy podle sousedů, sdílený poplach, nebezpečnost skupiny).
- **Vlk** se drží okolí, při vysokém hladu se přibližuje ke kořisti. Prototyp má **zjednodušený lov** (plížení, honička, ulovení, nebo útěk kořisti). Když vlk kořist **dostihne**, vyhodnotí se jen **smrt, nebo útěk živá** (t1256 / t1257). Podrobný boj je samostatný blok až později.

**Rozhodnuto (t1253) k hráčově postavě:** má **stejné principy vnímání**, ale **rozhoduje se sama**, takže modul `rozhodovani` se u ní nepoužije. Dostává stejné informace jako bytost ve všímavosti, i kdyby jen vizuálně: entita, kterou postava herně nevnímá (třeba plížící se vlk, kterého si nevšimla), se hráči **nezobrazí**. Rozpis je ve [Všímavosti](../Spolecne/Vsimavost_PARAMETRY.md#hráčova-postava). Hráč do scény v prvním prototypu nemusí vstupovat; pravidlo platí, jakmile v ní postava je (i v headless záznamu jako „neviděné“). Výstup je deník tiku, počty událostí a měření času.

### Všímavost (vnímání)

Model je **schválený** a **patří do prvního prototypu** (t1248 / t1249 / t1250 / t1251 / t1252 / t1253). Celý rozpis je ve [Všímavosti](../Spolecne/Vsimavost_PARAMETRY.md), tady jen začlenění do prototypu.

Každá bytost má výstupy (rádius pachu, rádius zvuku, viditelnost z velikosti, pohybu, světla a krytí) a vstupy (rádius čichu, rádius sluchu, zrak jako výseč — za zády nevidí). Ověření nastane, když se výstup jedné protne s odpovídajícím vstupem druhé. Činnost a vítr výstupy korigují (plížení ztiší a zpomalí, běh zvýší hluk; vítr natahuje pach po směru a zkracuje ho proti větru). Detekce nejde hodem kostkou v tiku, ale **ukazatelem podezření**, který podněty plní a časem klesá (klid → podezření → zjištěno). Pasivní všímavost je základní procento s korekcemi; aktivní dává bonus, ale bytost mezitím nedělá jinou činnost.

Každá entita má **tři seznamy** (t1250 / t1251 / t1252). Na protějšek na **whitelistu** reaguje klidem a pohodou, na **blacklistu** ohrožením, na nezařazeného obezřetností. **Seznam zájmu** jsou cíle, které se zapínají podle potřeb: hladový vlk má aktivní kořist a loví, najedený má kořist neaktivní a bere ji jako nezařazeného; whitelist vlka tvoří družka a smečka. Cíle mají **priority** (u lovce třeba laň, prodejce i manželka): primárně jde na lov, cestou může zastavit a vyřídit potkaný cíl, nebo se priority přehodnotí. Whitelist a blacklist jsou **stabilní**; mění se hlavně aktivní zájem podle potřeb. Srny se navzájem neplaší, vesničané se ve vesnici volně pohybují a neberou se jako hrozba ani se zbytečně nevyhledávají. Když se vesničan chce určité osobě vyhnout, spustí se strach, vyhýbání a obezřetnost.

**Rozhodnuto (t1256):** síla podnětu roste s hloubkou překrytí rádiusů (číselný převod až později). Dál (viz [Všímavost](../Spolecne/Vsimavost_PARAMETRY.md#seznamy)): vnímání běží u všech a seznam určuje jen reakci (whitelist neplní podezření, nezařazený ho plní normálně, blacklist zrychleně); seznamy mají výchozí pravidla podle druhu nebo skupiny a výjimky pro jedince; paměť a vztahové hodnoty posouvají jedince mezi seznamy (náklonnost na whitelist, hněv nebo strach na blacklist). Priorita cíle ze síly potřeby, hodnoty cíle a vzdálenosti; příležitost cestou se vyřídí, pokud hlavní cíl nespěchá, rozdělaný hlavní cíl se pamatuje, při změně priorit se odloží nebo zahodí. Délka „krátké věci“ je parametr bez čísla.

Stopování, hledání a ukrývání na všímavost navážou později; nejsou součástí tohoto schválení.

## Pozdější rozšíření

Po ověření jádra, každé na vlastní větvi, v tomto duchu:

- **Stopování, hledání, ukrývání** — navazují na schválenou všímavost; hodí se k lovu a predátorům.
- **Podrobný boj** — samostatný blok až později; životy čte z `uroven_vitalita`. V prototypu je u lovu jen jednoduché vyhodnocení smrt/život při dostižení (t1257), ne tento blok.
- **Hospodářská stáda** (dobytek, ovce, kur) — stádovost je v prototypu ověřená na skupince laní; chov a hospodářské stádo až později.
- **Úroveň detailu** — vzdálené entity zjednodušeně, bez zahození stavu při přechodu [51].
- **Volitelná AI textová vrstva** — asynchronně, pravidla rozhodují, model jen mluví; hra bez modelu zůstane hratelná.
- Rodina a zásoby do hloubky, obchod, příchod a odchod, kvalita práce, plán rozvoje, populace.

Geologické vnitřnosti a ostrovní generování se do simulace netahají. Terén z výstupu generátoru se čte jen přes tenké rozhraní (t1253). Rozhraní prostředí má zůstat úzké.

## Měření a kritéria úspěchu

Měří se v headless běhu, bez Godotu. Testy teď nespouštíme; měřicí program (čas tiku, počty událostí, průběh potřeb) se doplní v implementačních krocích a výsledky sem zapíšou do [Výsledků](#výsledky).

**Co měřit**

- čas tiku: průměr, medián, maximum, podíl tiků nad 4 ms;
- počet rozhodnutí za tik a spravedlnost střídání (nikdo nesmí dlouho čekat, když má kritickou potřebu);
- délka fronty cest a využití mezipaměti;
- průběh potřeb přes herní den (hlad, žízeň, únava) u vzorku NPC a zvěře;
- počet a typ událostí (uspokojení potřeby, hrozba, střet, zápis do paměti);
- růst paměti (počty vztahů a vzpomínek);
- všímavost: počty ověření, stav podezření, typ reakce podle seznamu (klid / obezřetnost / ohrožení) a aktivní cíle v seznamu zájmu;
- stádovost: vznik a rozpad skupin, počty členů, sdílené poplachy;
- lov: dostižení a výsledek (smrt, nebo útěk živá);
- při stejném semínku stejný průběh (připravenost na pozdější testy, teď se sada nespouští).

**Kritéria úspěchu prvního prototypu**

1. Scéna **2–3 NPC + skupinka 3–4 laní + zajíc + vlk** na terénu z generátoru běží headless po celý (zrychlený) herní den v pevném tiku **10 Hz** (s možností nastavení) v průměru **do 2–4 ms** na tik.
2. Potřeby opravdu řídí chování: při dostupném zdroji se kritický hlad nebo žízeň řeší dřív než zbylá práce. U hráčovy postavy se rozhodovací modul nespouští.
3. Interakce jdou jako události; důležité z nich zůstanou ve vzpomínkách a posunou vztahy.
4. Knihovna nemá závislost na Godotu. Na `Willage.Gen` se váže jen přes tenké rozhraní nebo adaptér, ne přímou závislostí na typech generátoru.
5. Entity odpovídají specifikacím tvora, ne souběžnému modelu.
6. Seznamy drží klid u soukmenovců a u NPC a zapínají zájem podle potřeb: typičtí soukmenovci se navzájem neplaší, NPC ve vsi se neberou jako ohrožení, hladový lovec jde za aktivní kořistí. Entita, kterou hráčova postava herně nevnímá, se hráči nezobrazí.
7. Skupinka laní vzniká a rozpadá se podle stádovosti; bonusy závisejí na sousedech v rádiusu, poplach se sdílí, predátor zvažuje nebezpečnost skupiny. Při dostižení kořisti je výsledek jen **smrt, nebo útěk živá**.

## Rizika

- **Hledání cest na terénu** je náročnější než na prázdné mřížce (sklon, průchodnost z generátoru). Fronta a mezipaměť jsou nutná součást prvního pohybu, ne pozdější optimalizace. Malý počet entit (2–3 NPC, skupinka laní, zajíc a vlk) riziko snižuje, terén ho zase zvedá.
- **Vazba na generátor.** Přímá závislost `Willage.Sim` na typech `Willage.Gen` by svázala simulaci s vnitřnostmi generování. Řešení je tenké rozhraní a adaptér; hrozí, že adaptér časem ztoustne, pokud se do něj potáhnou geologické detaily.
- **Špičky rozhodnutí**, když se střídání neuhlídá nebo všichni najednou změní cíl (sdílený poplach, honička).
- **Stádovost v prototypu.** Přepočet skupin, dva rádiusy a sdílený poplach můžou přidat zátěž nebo způsobit blikání skupiny, pokud se interval a rádiusy špatně nastaví; je potřeba to měřit.
- **Rozsah.** Katalog modulů je širší než první vlna; hrozí rozvinout jednoduché vyhodnocení smrt/život do podrobného boje, nebo dostavět ekonomiku dřív, než umí malá scéna žít z potřeb. Všímavost a překrytí rádiusů jsou v prototypu; zátěž se má měřit.
- **Váhy užitku** se můžou stát nepřehledným laděním. Začít úzkou sadou činností a zapsanými prioritami NPC.
- **Dvě pravdy o entitě**, kdyby se stav v knihovně odchýlil od dokumentace tvora. Prototyp má číst stejná jména modulů a stavů.
- **Zrychlený den.** Poměr jde nastavit (t1253), ale při velkém zrychlení se tik a „lidské“ činnosti snadno rozjedou; poměr se má ladit podle měření, ne odhadem.

## Kroky implementace

Každý krok má **vlastní větev** z předchozí (malé commity, do `main` až po schválení, sloučení přes Willage-backend). Programové jádro, projekty, rozhraní a testy jednotlivých kroků rozepisuje [plán implementace jádra](PLAN_IMPLEMENTACE_JADRA.md).

| Krok | Návrh větve | Co vznikne |
|---|---|---|
| 0 | `simulace-vesnice` | Tento PROP, odkazy, záznam v deníku. **Dokumentace je připravená ke schválení před kódem** (t1248–t1257). |
| 1 | `sim-hodiny` | Pevný tik **10 Hz** s možností nastavení, hodiny, **zrychlený den s nastavitelným poměrem**, měření času tiku. Ještě bez chování. |
| 2 | `sim-entity` | Entita jako sada modulů; identita, potřeby 0–100, povaha. |
| 3 | `sim-teren` | Tenké rozhraní / adaptér na výstup `Willage.Gen` (výška, průchodnost, značky zdrojů). `Willage.Sim` na typy generátoru přímo nenavazuje. |
| 4 | `sim-prostor` | Umístění a pohyb na terénu, mřížka jako index, fronta a mezipaměť cest, sběrnice událostí. |
| 5 | `sim-rozhodovani` | Skórování užitku, střídání rozhodnutí, oddělení záměru a vykonání. U hráčovy postavy se modul nespouští. |
| 6 | `sim-cinnosti` | Základní činnosti: pít, jíst, spát, procházet, zástupná práce; zjednodušený lov (plížení, honička, ulovení, nebo útěk). Při dostižení jen vyhodnocení **smrt, nebo útěk živá**. |
| 7 | `sim-npc` | Scéna **2–3 NPC** s potřebami, cílem a lehkým rozvrhem. |
| 8 | `sim-zver` | Skupinka **3–4 laní** (jelen evropský), zajíc polní a vlk; vztah predátora ke kořisti. Dobytek, kur a hospodářské stádo se nepřidávají. |
| 9 | `sim-pamet` | Tenká paměť a vztahové hodnoty napojené na události; posun jedinců mezi seznamy. |
| 10 | `sim-vsimavost` | Všímavost v prototypu: vstupy a výstupy, síla podnětu podle hloubky překrytí, vítr, podezření, whitelist, blacklist a seznam zájmu s prioritami a příležitostí cestou; u hráčovy postavy stejné vnímání bez rozhodování a skrytí herně nevnímaných entit. |
| 11 | `sim-stadovost` | Dočasná skupina laní: řetězové propojení, dva rádiusy, přepočet zhruba jednou za vteřinu, bonusy podle sousedů, nebezpečnost skupiny a sdílený poplach. |

Pozdější větve (stopy, ukrývání, hledání, podrobný boj, hospodářská stáda, LOD, textová vrstva) až po ověření této řady.

## Otázky

Všechny otázky tohoto PROP jsou rozhodnuté. PROP je **připravený ke schválení před kódem**.

1. **Rozhodnuto (t1256):** první prototyp běží na **10 Hz** s možností nastavení.
2. **Rozhodnuto (t1253):** herní den poběží **zrychleně** a **poměr půjde nastavit**.
3. **Rozhodnuto (t1256 / t1257):** prototyp obsahuje **zjednodušený lov** (plížení, honička, ulovení, nebo útěk kořisti). Když predátor kořist **dostihne**, vyhodnotí se jen **smrt, nebo útěk živá**. Podrobný boj je samostatný blok až později.
4. **Rozhodnuto (t1253):** hráčova postava má **stejné principy vnímání**, ale **rozhoduje se sama**, takže rozhodovací část se u ní nepoužije. Dostává stejné informace, i kdyby jen vizuálně: entita, kterou postava herně nevnímá, se hráči nezobrazí. Viz [Všímavost](../Spolecne/Vsimavost_PARAMETRY.md#hráčova-postava).
5. **Rozhodnuto (t1253):** scéna poběží na **našem terénu**, ne na abstraktní mřížce. Prototyp se napojí na výstup `Willage.Gen` přes **tenké rozhraní nebo adaptér**, ne přímou závislostí.
6. **Rozhodnuto (t1253 / t1256):** druhy v prototypu jsou skupinka **3–4 laní** (jelen evropský), **zajíc polní**, **vlk** a **2–3 NPC**. Dobytek, kur a hospodářské stádo do prototypu nepatří. Stádovost laní patří do prototypu.
7. **Rozhodnuto (t1250 / t1251 / t1252):** všímavost (včetně whitelistu, blacklistu a seznamu zájmu) patří už do prvního prototypu.

## Výsledky

*(Zatím prázdné. Doplní se po implementačních krocích a měření.)*

## Vazby

- → [Plán implementace jádra](PLAN_IMPLEMENTACE_JADRA.md) (projekty, systémy, kroky a testy; větev `sim-plan`)
- → [Moduly](../Spolecne/Moduly_PARAMETRY.md), [Popis tvora](../Spolecne/Tvor_PARAMETRY.md), [Živá bytost](../Spolecne/ZivaBytost_PARAMETRY.md)
- → [Všímavost](../Spolecne/Vsimavost_PARAMETRY.md#seznamy): vnímání a tři seznamy v prvním prototypu (t1248–t1256); [hráčova postava](../Spolecne/Vsimavost_PARAMETRY.md#hráčova-postava) (t1253)
- → [NPC](../NPC/_PARAMETRY.md), [Nestvůry](../Nestvury/_PARAMETRY.md), [Živočichové](../Zivocichove/_PARAMETRY.md) (obecný rámec chování t1256), [stádovost a nebezpečnost skupiny](../Zivocichove/_PARAMETRY.md#stádovost-a-nebezpečnost-skupiny) (t1254–t1256, v prototypu u skupinky laní), [Chov](../Spolecne/Chov_PARAMETRY.md)
- → [Poznámky k AI](../AI/AI_NPC_POZNAMKY.md) (paměť, rozpočet, textová vrstva až později)
- → [Prostředí](../Prostredi/_PARAMETRY.md), [Budovy](../Budovy/_PARAMETRY.md): terén z výstupu generátoru přes adaptér; značky zdrojů; vítr jako korekce pachu
- → [Zajíc polní](../Zivocichove/Strunatci/Savci/Zajicoviti/Zajic/ZajicPolni/_PARAMETRY.md), [Jelen evropský](../Zivocichove/Strunatci/Savci/Jelenoviti/Jelen/JelenEvropsky/_PARAMETRY.md), [Vlk obecný](../Zivocichove/Strunatci/Savci/Psoviti/Vlk/VlkObecny/_PARAMETRY.md)
- → návrh a hodnocení architektury simulace na větvi `gpt-navrhy` [51]
