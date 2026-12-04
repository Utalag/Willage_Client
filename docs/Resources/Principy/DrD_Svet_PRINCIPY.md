# Principy světa a hospodářství (návrh)

Stav: **návrh**, schvaluje Jan. Není to implementace ani katalog čísel.

Tento soubor převádí do Willage **obecné principy** z [1] (tvorba světa, živá podoba světa, vesnice a města, hospodářství a politika, ekonomika očima vypravěče). Text je **vlastními slovy**. Nepřebíráme znění pravidel, tabulky ani konkrétní čísla z knihy.

**Záměrně vynechané** (Jan, t1193): hrady, armády a speciální výcvik / úrovně. Až bude zájem, můžou přijít samostatně.

Willage zůstává **budovací a craftingová hra** s **multiplayerem od začátku**, ne simulátor vesnice. Svět se má chovat uvěřitelně. Rozhodnutí, která už v [Resources](../README.md) jsou, tady neopakujeme — jen na ně odkazujeme a navrhujeme, co k nim přidat.

U každého principu je krátký popis, návrh převodu do Willage, vazba na existující soubor a stav **návrh**.

## 1. Tvorba a zákony světa

Zdroj: [1], *Tvorba světa*, *Zákony světa*, *Fyzická podoba světa* (tištěné s. 64–71).

### P1 — Svět má mít soudržná pravidla

Než se doplňují detaily, má být jasné, jaký svět to je a co v něm platí. Nové pravidlo se má vejít do už stanovených zákonů, ne je tiše porušovat. Jinak hráči přestanou světu věřit.

**Do Willage:** zdroj pravdy je dokumentace v `docs/Resources` a později data, ne oddělené nápady z rozhovorů. Výjimky mají být výjimkami, ne druhou sadou pravidel. Platí to i mezi hráči: stejný svět, stejné zákony.

**Vazba:** [README](../README.md) (konvence, vazby skupin), později [Prostredi](../Prostredi/_PARAMETRY.md).

**Stav:** návrh.

### P2 — Krajina a podnebí určují živobytí

Fyzická podoba světa (terén, voda, podnebí, úrodnost, vzdálenosti) nemá být jen kulisou. Určuje, co se kde dá pěstovat, chovat, těžit a kudy má smysl vozit přebytky. Odlišná místa mají vést k odlišnému hospodaření.

**Do Willage:** pěstování a chov už mají podnebí, teploty a nároky na prostředí. Až se vrátí počasí a voda ve světě, mají výnos a péči skutečně ovlivnit — ne jen jako text u druhu. Obchodní cesty a vzdálenost mezi vesnicemi hráčů dávají smysl právě proto, že ne všude roste a chová se totéž.

**Vazba:** [Prostredi](../Prostredi/_PARAMETRY.md) (počasí a voda ve světě jsou zatím návrh / odložené), [Pěstování](../Spolecne/Pestovani_PARAMETRY.md), [Chov](../Spolecne/Chov_PARAMETRY.md), [Suroviny](../Suroviny/_PARAMETRY.md).

**Stav:** návrh.

## 2. Živá podoba světa, vesnice a město

Zdroj: [1], *Živá podoba světa* a související části tvorby světa (tištěné s. 68–77).

### P3 — Lidé, zvěř a rostliny sdílejí jeden živý svět

Obyvatelstvo, zvířata i krajina patří do téhož celku. Zvěř hledá potravu a vodu v reálném prostředí, hospodářská zvířata žijí z pastvy a krmiva, lidé berou obživu z týchž rostlin, zvířat a zdrojů. Svět nemá mít zvlášť „kulisovou přírodu“ a zvlášť „herní vesnici“.

**Do Willage:** tohle už je směr seznamů rostlin, živočichů a surovin a sdíleného bloku živé bytosti. Princip jen potvrzuje, že simulace potřeb (u NPC hlubší, u zvěře lehčí) má čerpat z toho, co ve světě opravdu je.

**Vazba:** [Živá bytost](../Spolecne/ZivaBytost_PARAMETRY.md), [NPC](../NPC/_PARAMETRY.md), [Živočichové](../Zivocichove/_PARAMETRY.md), [Rostliny](../Rostliny/_PARAMETRY.md).

**Stav:** návrh (navazuje na už přijatý směr).

### P4 — Obyvatelstvo se liší způsobem života, ne jen jménem

Různé skupiny lidí se nemají lišit jen názvem. Mohou mít jiný způsob obživy, jiná obydlí, jinou stravu, jiné tempo života. Odlišnost má vyplývat z místa a historie, ne z nálepky.

**Do Willage:** první verze může zůstat u jednoho venkovského způsobu života. Až přibudou vzdálenější osady nebo jiní hráči v jiném kraji, rozdíly ať rostou z prostředí a specializace, ne z katalogu ras. Strava a bydlení už mají data (výživa, budovy, produkty).

**Vazba:** [Výživa](../Spolecne/Vyziva_PARAMETRY.md), [Budovy](../Budovy/_PARAMETRY.md), [NPC](../NPC/_PARAMETRY.md).

**Stav:** návrh.

### P5 — Osídlení vzniká z důvodů

Vesnice a města nemají vyrůst náhodně uprostřed ničeho. Vznikají tam, kde je důvod: úrodná půda, voda, suroviny, křižovatka cest, bezpečí, místo směny. Špatně položená osada živoří nebo se lidem nechce v ní zůstávat.

**Do Willage:** hráčova vesnice i osady jiných hráčů by měly dávat smysl v krajině. Noví NPC spíš přijdou tam, kde je práce, jídlo a střecha, než do prázdného místa bez zdroje. To doplňuje už zapsaný příchod a odchod obyvatel.

**Vazba:** [NPC — příchod a odchod](../NPC/_PARAMETRY.md#příchod-a-odchod-t1175), [Prostredi](../Prostredi/_PARAMETRY.md), [Budovy](../Budovy/_PARAMETRY.md).

**Stav:** návrh.

### P6 — Vesnice a město se liší rolí, nejen velikostí

Vesnic je typicky víc a jsou menší; stojí blízko půdy a denní práce. Město (nebo větší trh) je místo směny, řemesel a správy — přebytky z okolí se tu potkávají. Není to jen „stejná vesnice s více domy“.

**Do Willage:** u jedné hráčské osady stačí nejdřív vesnice s možností trhu. „Město“ může být později větší uzel (vlastní nebo sdílený mezi hráči), kde má smysl prodávat přebytky a učit se řemeslu. Mechanický práh (počet obyvatel, budovy, tržiště) je otevřený.

**Vazba:** [NPC](../NPC/_PARAMETRY.md), [Obchod](../Obchod/_PARAMETRY.md), [Budovy](../Budovy/_PARAMETRY.md), [Speciální NPC](../NPC/SpecialniNPC_PARAMETRY.md) (delegace správy).

**Stav:** návrh.

### P7 — Správa osady je lehká a lze ji svěřit

Společnost má nějaké vrstvy práce a rozhodování (domácnosti, řemeslo, správa). Nemusí to být složitý žebříček hodností. Důležité je, že chod osady nemusí řídit jeden člověk do posledního detailu.

**Do Willage:** tohle už pokrývá delegace na speciální NPC. Nepřidávat teď samostatný systém titulů a úřadů. Stačí, že domácnosti pracují, specialisté obsluhují řemeslo a správce, kterého hráč pověří, hlídá svěřenou oblast.

**Vazba:** [Speciální NPC — delegace](../NPC/SpecialniNPC_PARAMETRY.md#delegace-chodu-vesnice-návrh-t1172), [NPC](../NPC/_PARAMETRY.md).

**Stav:** návrh (spíš potvrzení existujícího směru).

## 3. Hospodářství

Zdroj: [1], *Hospodářství a politika* (tištěné s. 3–18) a *Ekonomika* v příručce pro vypravěče (tištěné s. 78–).

### P8 — Spokojenost obyvatel je hospodářská veličina

Jak se lidem v osadě žije, nemá vliv jen na to, jestli odejdou. Ovlivňuje i to, jak ochotně a s jakým výsledkem pracují. Spokojenost zvedají slušné živobytí, bezpečí, spravedlivé zacházení a užitečné společné stavby. Sráží ji hlad, přetížení povinnostmi, špatné bydlení, nebezpečí nebo pocit, že se s nimi zachází tvrdě.

**Do Willage:** `Spokojenost` u NPC už existuje jako důvod k odchodu. Návrh je použít **tu samou** (nebo z ní odvozenou osadnickou) veličinu i u práce a výnosu: nespokojená osada méně vyprodukuje a spíš se vyprázdní; spokojená drží lidi a lépe nese úrodu i řemeslo. Stupnici a prahy sjednotit až později s blokem živé bytosti (0–100 u osobních stavů; zda je spokojenost osady totéž, je otázka).

**Vazba:** [NPC — příchod a odchod](../NPC/_PARAMETRY.md#příchod-a-odchod-t1175), [Živá bytost](../Spolecne/ZivaBytost_PARAMETRY.md), [Budovy](../Budovy/_PARAMETRY.md).

**Stav:** návrh.

### P9 — Dávky a povinnosti mají dvojí účinek

To, co osada od lidí vybírá (podíl z úrody, práce, odvod lidí nebo zboží), plní společnou pokladnu nebo potřebu, ale zároveň zatěžuje domácnosti. Čím víc se bere, tím spíš klesá spokojenost a ochota zůstat. Mírnější podíl nechá lidem víc, ale do společného jde méně.

**Do Willage:** nekopírovat daňové tabulky. Pokud hráč (nebo správce) vybírá podíl z produkce nebo práci navíc, má to být vidět na zásobách i na náladě. První verze může být jen podíl z výnosu a dobrovolná práce; složité druhy dávek nejsou nutné. Souvisí to i s tím, že NPC bez peněz sahají po vlastním a po sběru, ne po drahém nákupu.

**Vazba:** [NPC](../NPC/_PARAMETRY.md) (peníze, zásoby, priority), [Obchod](../Obchod/_PARAMETRY.md), [Speciální NPC](../NPC/SpecialniNPC_PARAMETRY.md).

**Stav:** návrh.

### P10 — Výnos závisí na lidech, půdě, náladě a podmínkách

Úroda a užitek z chovu nejsou pevné číslo u druhu. Záleží na tom, kolik je pracovníků na dané ploše, jaká je půda, jak se lidem žije a jaké je období (počasí, podnebí). Příliš málo lidí neobdělá půdu; tlačenice a vyčerpání taky výnos nezvednou. Zvlášť špatná sezóna může dobrou práci zhatit, příznivá ji naopak podpoří.

**Do Willage:** základ výnosu už je u druhu v [Pěstování](../Spolecne/Pestovani_PARAMETRY.md) a [Chovu](../Spolecne/Chov_PARAMETRY.md) a dál ho násobí dovednost, nářadí a kvalita. Princip přidává **stav osady a sezónu** jako další vliv, ne místo specializace. Konkrétní vzorec a počasí jsou otevřené (počasí je v prostředí zatím odložené).

**Vazba:** [Pěstování](../Spolecne/Pestovani_PARAMETRY.md), [Chov](../Spolecne/Chov_PARAMETRY.md), [Kvalita](../Spolecne/Kvalita_PARAMETRY.md), [Prostredi](../Prostredi/_PARAMETRY.md), [Dovednosti](../Postava/Dovednosti_PARAMETRY.md).

**Stav:** návrh.

### P11 — Hospodářský čas běží v sezónách

Důsledky hospodářských rozhodnutí se neukážou v minutách, ale v týdnech a obdobích (osev, růst, sklizeň, zima). Denní život postav může běžet rychleji než úroda na poli.

**Do Willage:** denní rozvrh NPC (práce, jídlo, spánek) zůstává krátký. Pole, sady a chov ať se řídí kalendářem, který už pěstování připouští. Není potřeba zvláštní „strategický mód“; stačí, aby hráč viděl, že letos setí a zima něco znamenají. Jak sladit herní den a sezónu je otevřené.

**Vazba:** [Pěstování](../Spolecne/Pestovani_PARAMETRY.md) (kalendář, doba růstu), [Chov](../Spolecne/Chov_PARAMETRY.md) (růst, rozmnožování), [NPC](../NPC/_PARAMETRY.md) (`Rozvrh`), [Prostredi](../Prostredi/_PARAMETRY.md).

**Stav:** návrh.

### P12 — Chov je součást hospodářství, ne jen seznam zvířat

Chovaná zvířata spotřebovávají krmivo a vodu, potřebují prostor a přístřešek a rozmnožují se jen do té kapacity, kterou osada unese. Užití (maso, mléko, vlna, vejce, tah) přichází až z této péče. Divoká zvěř se počítá jinak: žije v krajině, ne ve stáji.

**Do Willage:** blok [Chov](../Spolecne/Chov_PARAMETRY.md) už má krmivo, plochu, ustájení, rozmnožování a produkci. Princip přidává **kapacitu osady**: víc kusů, než unesou pastva, krmivo a chlév, má zhoršit stav zvířat i výnos, ne jen „vejít se do seznamu“. Bez konkrétních tabulkových stavů z [1]; čísla druhů zůstávají v datech chovu a ve [ZDROJE.md](../ZDROJE.md).

**Vazba:** [Chov](../Spolecne/Chov_PARAMETRY.md), [Živočichové](../Zivocichove/_PARAMETRY.md), [Budovy](../Budovy/_PARAMETRY.md) (ustájení), [Rostliny / produkty](../Rostliny/Produkty/_PARAMETRY.md) (krmivo).

**Stav:** návrh.

### P13 — Přebytky patří na trh

Když osada vypěstuje nebo odchová víc, než spotřebuje, má to kam dát: prodat, směnit, uložit. Když jí naopak něco chybí, má to kde sehnat — u sousedů, u jiného hráče, na trhu. Cena se má odvíjet od vzácnosti, kvality a toho, jak je k věci daleko, ne od pevného ceníku mimo svět.

**Do Willage:** přesně tohle má [Obchod](../Obchod/_PARAMETRY.md) držet pohromadě se specializací. Princip jen zdůrazňuje, že hospodářský výnos (P10–P12) je vstup do trhu mezi vesničany i mezi hráči, včetně služeb a učení.

**Vazba:** [Obchod](../Obchod/_PARAMETRY.md), [NPC](../NPC/_PARAMETRY.md), [Kvalita](../Spolecne/Kvalita_PARAMETRY.md).

**Stav:** návrh.

### P14 — Hospodářství má zůstat lehké

I když je model uvěřitelný, hra ho nemá počítat do posledního zrna. Sleduje se to, co hráč a osada opravdu poznají: jestli je dost jídla, jestli jsou lidé spokojení, jestli je komu práci svěřit, jestli je co směnit. Zbytek lze zjednodušit.

**Do Willage:** to souhlasí s rozhodnutím, že Willage není simulátor vesnice, a s malým počtem NPC. Nové vlivy (spokojenost, dávky, sezóna, kapacita chovu) přidávat jen tam, kde změní rozhodnutí hráče. Detaily z [1] neimplementovat jako úplný účetní systém.

**Vazba:** [README](../README.md), [NPC](../NPC/_PARAMETRY.md), [Obchod](../Obchod/_PARAMETRY.md).

**Stav:** návrh.

## Otevřené otázky

1. Je spokojenost osady (P8) **totéž** co `Spokojenost` jednotlivého NPC, nebo souhrn / zvlášť počítaná veličina?
2. Má hráč z vesnice **vybírat podíl** (P9), nebo je první verze jen produkce domácností a trh bez daně?
3. Má sezóna a počasí (P10, P11) ovlivnit úrodu už v první verzi, nebo počasí zůstane odložené, jak je teď u [Prostředí](../Prostredi/_PARAMETRY.md)?
4. Jak sladit **herní den** NPC s **kalendářem** pole a chovu (kolik herních dní je sezóna)?
5. Je mezi vesnicí a městem (P6) mechanický práh (tržiště, počet obyvatel, řemesla), nebo jen volné označení?
6. Má kapacita chovu (P12) být tvrdý strop (další kus se nevejde), nebo měkký (vejde se, ale klesá zdraví a výnos)?
7. Přitahuje spokojená a zásobená osada **nové NPC** sama, nebo jen po nabídce / zásahu hráče? (navazuje na otevřené otázky u [příchodu](../NPC/_PARAMETRY.md#příchod-a-odchod-t1175))
8. Mají společné stavby (studna, tržiště, shromaždiště) přímý vliv na spokojenost, nebo stačí, že plní svou praktickou funkci?

## Zdroj

[1] *Dračí doupě – Pravidla pro experty – Svět*, verze 1.6, ALTAR 2002 (v [ZDROJE.md](../ZDROJE.md) jako položka 44). Použité části: *Hospodářství a politika* (tištěné s. 3–18); *Tvorba světa*, *Zákony světa*, *Duchovní / fyzická / živá podoba světa* (tištěné s. 64–77); *Ekonomika* v příručce Pána jeskyně (tištěné s. 78–). Tištěná strana v hlavní části odpovídá přibližně stránce PDF minus 2.

Text, tabulky a čísla pravidel sem nepatří. Jde jen o principy, které lze ve Willage použít vlastním způsobem.
