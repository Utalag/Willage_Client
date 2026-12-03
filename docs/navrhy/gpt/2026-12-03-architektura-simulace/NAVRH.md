# Návrh: architektura simulace živých bytostí

- Složka: `docs/navrhy/gpt/2026-12-03-architektura-simulace/`
- Autor: GPT
- Datum: 2026-12-03
- Stav: **návrh** / **k diskusi** (schváleno zapisuje jen Jan)

## Účel

Navrhnout společnou architekturu simulace živých bytostí ve Willage tak, aby postava hráče, běžní vesničané, speciální NPC, zvěř a nestvůry sdíleli jeden základní model stavů a vlastností, ale nemuseli používat stejnou hloubku simulace ani stejné chování. Návrh propojuje již existující datové skupiny v `docs/Resources`; nezavádí druhou paralelní definici jejich parametrů ani nemění pevná rozhodnutí.

## Rozsah

Návrh se týká především těchto existujících dokumentů:

- `docs/Resources/README.md`
- `docs/Resources/Spolecne/ZivaBytost_PARAMETRY.md`
- `docs/Resources/NPC/_PARAMETRY.md`
- `docs/Resources/NPC/SpecialniNPC_PARAMETRY.md`
- `docs/Resources/Zivocichove/_PARAMETRY.md`
- `docs/Resources/Nestvury/_PARAMETRY.md`
- `docs/Resources/Obchod/_PARAMETRY.md`
- `docs/Resources/Postava/Dovednosti_PARAMETRY.md`
- `docs/Resources/Postava/Atributy_PARAMETRY.md`
- související vazby na `Budovy`, `Prostredi`, `Rostliny`, `Suroviny`, `Naradi`, `Spolecne/Vyziva_PARAMETRY.md`, `Spolecne/Chov_PARAMETRY.md` a `Spolecne/Kvalita_PARAMETRY.md`.

Návrh **neřeší** konkrétní číselné prahy potřeb, přesné vzorce změny stavů, kompletní ekonomický model, bojový systém, biologicky přesnou simulaci ani implementaci v C# či GDScriptu. Geologie není v aktuálním konceptu `docs/Resources` aktivní součástí herního světa; návrh proto počítá pouze s obecným rozhraním vůči prostředí a jeho datům. Rovný terén a vegetace zůstávají současným pracovním základem. Kopání ani podzemní vrstvy se tímto návrhem nezavádějí.

## Důvod

Dokumentace již definuje společný blok `ZivaBytost` se stavy a rysy na stupnici 0–100. Tento blok dědí postava, NPC, živočichové a nestvůry. Současně ale jednotlivé skupiny popisují potřeby a chování různou úrovní podrobnosti: NPC mají pořadí priorit a způsoby uspokojení potřeb, zatímco zvěř a nestvůry mají používat zjednodušenou simulaci podle druhu.

Cílem je vyjasnit architektonické rozdělení mezi:
- společný stav bytosti;
- vyhodnocení potřeb a výběr záměru;
- konkrétní vykonávanou činnost;
- vnímání okolí a dostupných možností;
- individuální a skupinové vztahy;
- dlouhodobý vývoj populace;
- časování a úrovně detailu simulace.

Zásadní je, aby se rozdílnost NPC, zvěře a nestvůr řešila konfigurací, aktivními schopnostmi a profilem simulace, nikoli vytvořením několika nesouvisejících systémů živých bytostí.

## Architektura a vazby

### 1. Základní princip

Navrhuje se jedna obecná entita živé bytosti, jejíž společné jádro obsahuje pouze data a mechanismy skutečně sdílené napříč skupinami. Konkrétní herní role určuje, které moduly a stavy se použijí a jak často se vyhodnocují.

| Vrstva | Odpovědnost | Příklady |
|---|---|---|
| Definice druhu / role | Výchozí vlastnosti, potřeby, strava, povaha, nebezpečnost, sociální uspořádání | jelen, vlk, člověk; role `npc`, `hospodarske`, `lovne`, `hrozba` |
| Instance bytosti | Aktuální stav konkrétního jedince, jeho identita a individuální odchylky | konkrétní vesničan, konkrétní jelen |
| Společné moduly | Sdílené mechanismy bez znalosti konkrétního druhu | potřeby, zdraví, pohyb, vnímání |
| Profil simulace | Určuje aktivní moduly a hloubku / frekvenci aktualizace | detailní NPC, běžná zvěř, vzdálená populace |
| Herní kontext | Zpřístupňuje bytosti svět, skupiny, zásoby, budovy a pravidla hráče | domov, stádo, teritorium, pracoviště |

Definice druhu poskytuje výchozí hodnoty. Instance může mít vlastní hodnoty a vlastnosti. Konkrétní bytost nemusí obsahovat všechny moduly. Například jelen nemusí používat štěstí, sociální paměť ani ekonomické rozhodování; vesničan naopak potřebuje práci, vztahy, zásoby a případně paměť.

Toto rozdělení navazuje na pravidlo v `Spolecne/ZivaBytost_PARAMETRY.md`, podle něhož druh nastavuje výchozí hodnoty a konkrétní jedinec je může přepsat nebo doplnit.

### 2. Společný základ stavů 0–100

Stávající stupnice 0–100 zůstává společným datovým základem. Návrh nemění význam ani krajní hodnoty stupnice; ty jsou v současné dokumentaci otevřené a musí být rozhodnuty později.

| Stav / vlastnost | Společné použití | Typická aktivita |
|---|---|---|
| `Hlad` | Potřeba potravy | jídlo, pastva, lov, sběr |
| `Zizen` | Potřeba vody | pití, hledání vody |
| `Unava` | Potřeba spánku / odpočinku | spánek, odpočinek |
| `Stres` | Zátěž, neklid a u zvířat také strach | únik, hledání bezpečí, uklidnění |
| `Stesti` | Celková pohoda, zejména u postav a NPC | sociální a volnočasové činnosti |
| `Frustrace`, `Stud` | Volitelné doplňkové stavy | podle aktivních potřeb a pravidel role |

`Povaha`, `RysyPovahy`, `Vlohy`, `Zrucnost`, `Statecnost` a `Vlastnosti` zůstávají odlišnými charakteristikami, nikoli dalšími potřebami. Návrh doporučuje zachovat rozdíl:
- `Povaha` jako hrubý temperament;
- `RysyPovahy` jako stupňované vlastnosti 0–100;
- `Vlastnosti` jako pojmenované kladné či záporné znaky s konkrétním účinkem;
- `Vlohy` jako nadání ovlivňující učení nebo činnosti.

Ne všechny charakteristiky musejí být aktivní u každé bytosti. Zvěř může mít pouze povahu a několik relevantních rysů; detailnější osobnost je vhodnější pro NPC.

Zdraví není v aktuálním společném bloku rozhodnuto jako další stav 0–100. Návrh proto ponechává zdraví v samostatném modulu `Health` a neprohlašuje jej za schválenou součást společné stupnice. Totéž platí pro hygienu a zábavu: mohou být potřebami, činnostmi nebo součástí psychického stavu, ale zatím to není rozhodnuto.

### 3. Moduly simulace

Následující členění je architektonický návrh. Neznamená, že všechny moduly musejí být implementovány najednou nebo že každá bytost musí mít každý z nich.

| Modul | Odpovědnost | Použití |
|---|---|---|
| `Identity` | Stabilní identita jedince, vazba na druh a herní roli | Všechny bytosti |
| `Needs` | Evidence aktivních potřeb a jejich naléhavosti | Všechny bytosti podle profilu |
| `Behavior` | Vyhodnocení situace, priorit a výběr záměru | Všechny bytosti; rozdílná složitost |
| `Actions` | Vykonávání konkrétních činností | Všechny bytosti |
| `Perception` | Zjišťování dostupných podnětů a objektů v okolí | Detailní simulace |
| `Movement` | Přesun, navigace, lokální pohyb a případně migrace | Podle profilu |
| `Social` | Vztahy, rodina, stádo, smečka a skupinové vazby | Podle druhu a role |
| `Nutrition` | Výběr a konzumace potravy, kompatibilita se stravou | Všechny bytosti s potřebou potravy |
| `Schedule` | Denní a případně sezónní rytmus | Především NPC a některé druhy |
| `Health` | Zdravotní stav, zranění, nemoci a zotavení | Podle rozsahu hry |
| `Reproduction` | Rozmnožování, potomstvo a péče o mláďata | Populační / ekologická simulace |
| `Memory` | Ukládání významných zkušeností a událostí | Volitelné rozšíření, zejména NPC |
| `Traits` | Vyhodnocení povahy, vloh a individuálních vlastností | Všechny bytosti podle rozsahu |
| `Population` | Souhrnný stav a dlouhodobý vývoj populace druhu | Vzdálená simulace |
| `SimulationClock` / `Scheduler` | Plánování aktualizací a přidělení výpočetního času | Globální infrastruktura |
| `LOD` | Volba detailu simulace podle vzdálenosti a významu | Všechny simulované populace |

#### Oddělení rozhodování a vykonávání

`Behavior` rozhoduje, co se bytost pokusí udělat. `Actions` provádí vlastní činnost a vrací výsledek nebo stav, proč nebyla dokončena.

Příklad:
1. `Needs` vyhodnotí, že hlad dosáhl významné naléhavosti.
2. `Behavior` zvolí záměr získat potravu.
3. `Perception` nebo dostupný kontext nabídne možné zdroje.
4. `Behavior` vybere konkrétní cíl s ohledem na stravu, vzdálenost, nebezpečí a dostupnost.
5. `Movement` bytost přesune k cíli.
6. `Actions` provede sběr, lov nebo konzumaci.
7. `Needs` aktualizuje hlad podle výsledku.

Stejný princip může použít NPC, jelen i nestvůra; liší se dostupnými činnostmi, prioritami, schopnostmi a parametry druhu. Pokud akce selže (zdroj zmizel, cesta není průchodná, cíl je nebezpečný), výsledek se vrátí do rozhodování a bytost může zvolit jinou možnost.

### 4. Potřeby, priority a chování podle skupiny

Společný modul `Needs` nemá obsahovat jediný univerzální žebříček priorit. Má poskytovat aktivní potřeby a jejich aktuální naléhavost. Pořadí a pravidla výběru záměrů určuje profil bytosti.

**NPC – hlubší profil**

U běžných vesničanů se zachová již zapsané pořadí:
1. akutní přežití;
2. bezpečí a spánek;
3. práce a obživa;
4. sociální a psychické potřeby.

Způsoby uspokojení zůstávají navázané na existující data: vlastní zásoby, sběr / lov z reálných rostlin a živočichů, nákup podle peněz a ceny, práce nebo výroba. Vesničan nemá získávat abstraktní jídlo mimo evidované herní zdroje. Při nedostatku peněz má přednost levné, vlastní nebo nasbírané jídlo před drahým nákupem.

`Behavior` u NPC zohledňuje také domov, rodinu, rozvrh, práci, majetek, peníze, vztahy a případně paměť. Malý počet NPC ve vesnici umožňuje hlubší simulaci, ale neznamená povinnost simulovat každou drobnou činnost.

**Zvěř – zjednodušený profil**

Zvěř používá společný základ stavů, ale typicky jen hlad, žízeň, únavu a strach / stres. Pořadí priorit se odvozuje od druhu, jeho stravy, povahy, nebezpečnosti, aktivity a stádového chování.

Příklady záměrů:
- jelen: pastva, pití, odpočinek, držení se stáda a útěk;
- vlk: pohyb v teritoriu, hledání kořisti, lov, odpočinek a případný ústup;
- samotářský všežravec: hledání dostupné potravy a únik před silnější hrozbou.

Jde o ilustrace profilů, nikoli o schválené kompletní chování konkrétních druhů.

**Hospodářská a ochočená zvířata**

Používají stejné potřeby, ale zdroje uspokojení vycházejí z bloku `Chov`: krmivo, voda, ustájení a péče. Volné hledání potravy je relevantní jen tehdy, pokud to dovolí jejich režim nebo utečou.

**Nestvůry**

Vycházejí ze zjednodušeného profilu zvěře a rozšiřují jej o herní parametry skupiny `Nestvury`: teritorium, lov, agresivitu, hlad vedoucí případně k útoku na vesnici a strach z ohně, světla nebo jiných podnětů. Bojové parametry zůstávají v `Nestvury` a souvisejících skupinách; tento návrh nerozhoduje, zda bude boj součástí první hratelné verze.

### 5. NPC, speciální NPC a paměť

Běžní vesničané a speciální NPC používají stejný základ živé bytosti a stejný systém potřeb, dovedností a činností. Rozdíl je v jejich herní roli a oprávněních.

**Běžný vesničan**
- má domov, rodinu, zásoby, peníze, povolání a rozvrh;
- řeší potřeby podle existujícího pořadí priorit;
- vykonává práci podle dovedností a dostupného nářadí;
- může nakupovat, prodávat přebytky a nabízet služby;
- může se vzdělávat u hráče, jiného hráče nebo NPC;
- může z vesnice odejít a později se případně vrátit.

**Speciální NPC**
- je zvláštní role v rámci skupiny NPC, nikoli samostatný biologický základ;
- může poskytovat služby nebo obchodovat na základě vlastní dovednosti a nářadí;
- může později převzít delegovanou správu části vesnice, budov nebo svěřených vesničanů;
- může také odejít; odchod správce musí zanechat řešitelný stav správy svěřené oblasti.

**Paměť jako rozšíření**

Paměť nemá být povinnou součástí každé entity. Pro NPC může uchovávat zejména:
- významné události a zkušenosti;
- vztahy a jejich změny;
- informace získané od jiných postav;
- důležité závazky, křivdy, odměny nebo sliby;
- události vhodné pro kroniku vesnice.

Drby a šíření informací lze později postavit nad pamětí a sociálními vazbami. Kronika může být souhrnným záznamem významných událostí, nikoli nutně kopií kompletní paměti všech obyvatel. Trávicí smyčka a další detailní biologické procesy nejsou podmínkou prvního schématu. Tato rozšíření odpovídají inspiraci uvedené v [39], ale zdroj je výslovně nevymezuje jako povinné jádro.

### 6. Sociální skupiny a populace

Je potřeba rozlišit tři úrovně:

| Úroveň | Co eviduje | Příklady |
|---|---|---|
| Jedinec | Aktuální stav a individuální identitu | konkrétní NPC, jelen, vlk |
| Sociální skupina | Vazby mezi jedinci | rodina, stádo, smečka, skupina mláďat |
| Populace druhu | Souhrnný počet a dlouhodobý vývoj | populace jelenů v oblasti, vlčí populace |

`Social` řeší vztahy konkrétních jedinců a členství ve skupinách. `Population` řeší souhrnné počty a změny v čase; nemá nahrazovat individuální simulaci tam, kde je jedinec právě důležitý pro hráče.

Pro ekologii se navrhuje sledovat obecně:
- počet jedinců nebo skupin v oblasti;
- dostupnost potravy a vody;
- narození a úmrtnost;
- přesuny mezi oblastmi;
- tlak predátorů a případně člověka;
- dostupné prostředí a vhodnost oblasti pro druh.

Konkrétní ekologické vzorce, reprodukční čísla a hustoty populací zůstávají mimo tento návrh. Jejich hodnoty musejí vycházet z dat druhů nebo být označeny jako herní aproximace.

### 7. Ekonomika vesnice a multiplayer

Multiplayer od začátku je pevné rozhodnutí. Simulace proto nesmí předpokládat, že vesnice a její ekonomika patří jediné lokální instanci hráče.

Návrh rozlišuje:
- **vnitřní ekonomiku vesnice** – zásoby, majetek, peníze, výrobu, spotřebu, mzdy a služby obyvatel;
- **vnější obchod** – transakce mezi hráči a případně mezi hráčem a NPC;
- **osobní vlastnictví** – majetek konkrétního NPC nebo hráče;
- **spravované zásoby** – zásoby budovy, skladu nebo vesnice, k nimž mají přístup jen oprávněné role.

`Behavior` NPC může vybírat nákup nebo prodej, ale vlastní transakce musí být provedena ekonomickým systémem, který ověří dostupnost, cenu a oprávnění. NPC nesmí automaticky utrácet nebo převádět společné zásoby bez pravidel vlastnictví a přístupu.

Obchodní nabídky a služby zůstávají navázané na `Obchod`. Kvalita práce zůstává podle existujícího pravidla dovednost × nářadí; nástroj výsledek zastropuje. Učení jako služba mezi hráči a NPC používá stávající pravidlo stropu žáka = úroveň učitele − 5.

### 8. Učení a specializace

Návrh nepřidává nový systém dovedností. Simulace živých bytostí pouze využívá stávající skupiny `Postava/Dovednosti_PARAMETRY.md` a `Postava/Atributy_PARAMETRY.md`.

Pevná pravidla zůstávají:
- postava se nemůže naučit všechny dovednosti;
- výsledek práce vychází z dovednosti × nářadí;
- nástroj zastropuje kvalitu výsledku;
- kvalita je společný parametr;
- atributy vycházejí z inspirace Dračí doupě;
- žák se při učení nedostane výše než na úroveň učitele − 5;
- učit může hráč, jiný hráč nebo NPC, podle existujících pravidel a možností služby.

`Memory` může zaznamenat zkušenosti s učením, ale nesmí obcházet fond bodů dovedností ani pravidlo stropu učitele. Přesná rychlost učení, způsob přidělování bodů NPC a další otevřené detaily zůstávají v dokumentu dovedností.

### 9. Příchod a odchod NPC

Odchod a příchod NPC je součástí životního cyklu bytosti, nikoli pouhé smazání entity. Identita, dovednosti, historie a sociální vazby mají zůstat zachovatelné i poté, co NPC přestane být obyvatelem vesnice.

Návrh doporučuje rozlišovat minimálně tyto stavy vztahu k vesnici:
- přítomný obyvatel;
- dočasně nepřítomný (například učení u jiného hráče);
- návštěvník / obchodník;
- odešlý bývalý obyvatel;
- nově příchozí uchazeč nebo přistěhovalec.

Při odchodu se odstraní vazba na aktuální domov a seznam obyvatel budovy. Samotná identita bytosti se nemaže. Dovednosti jsou její vlastní a typicky zůstávají s ní. Co se stane s majetkem, rodinou, rozpracovanou prací a delegovanou správou, zůstává otevřené podle stávajících dokumentů NPC.

U speciálního NPC, které spravovalo oblast, musí být možné zjistit, že správa nemá aktivního správce. Hráč ji pak může převzít nebo delegovat jinam. Automatické předání pravomocí se tímto návrhem neschvaluje.

### 10. Napojení na svět a prostředí

Simulace živých bytostí nemá znát interní implementaci terénu, vegetace ani budoucí geologie. Má pracovat přes herní data a rozhraní prostředí.

Pro aktuální koncept `docs/Resources` jsou relevantní:
- terén a dostupné pozice;
- rostliny a jejich produkty;
- živočichové a jejich druhové definice;
- voda jako zdroj;
- budovy, domovy, sklady a pracoviště;
- později počasí, denní doba a další parametry prostředí.

Bytost potřebuje zjistit například:
- zda je v místě možné stát nebo se pohybovat;
- zda je zdroj potravy nebo vody dostupný;
- zda je objekt dosažitelný;
- zda je oblast bezpečná nebo patří do teritoria;
- zda je budova přístupná a zda má volnou kapacitu.

Tato data poskytuje svět / prostředí. Simulace bytosti pouze žádá o informace nebo provádí akce přes definované herní operace. Díky tomu lze později změnit způsob reprezentace terénu, aniž by bylo nutné přepisovat potřeby a chování bytostí.

Geologie je v aktuálním konceptu odložená. Návrh proto nestanovuje vazbu na geologické vrstvy, voxely, jeskyně ani těžbu. Pokud se geologie později vrátí do aktivního herního světa, může prostředí zpřístupnit další typy zdrojů, průchodnosti, úkrytů a nebezpečí stejným rozhraním.

### 11. Časování, výkon a úrovně detailu

Ne všechny bytosti potřebují aktualizaci každý snímek. Návrh odděluje simulační čas od vykreslování a používá plánovač, který určuje, kdy se má který modul aktualizovat.

Doporučené úrovně:

| Úroveň | Typické použití | Co se počítá |
|---|---|---|
| Detailní | bytost blízko hráče, v interakci nebo důležitá pro aktuální událost | pohyb, vnímání, rozhodování, akce, interakce |
| Běžná | bytost v aktivní oblasti, ale bez přímé interakce | potřeby, zjednodušené rozhodování, práce, hledání potravy, denní rytmus |
| Vzdálená | vzdálená zvěř a populace mimo aktivní oblast | souhrnné změny populace, migrace, narození, úmrtnost a spotřeba zdrojů |

Přechod mezi úrovněmi musí zachovat kontinuitu. Bytost nesmí při přechodu z detailní do vzdálené simulace náhle získat nebo ztratit potřeby, zásoby, vztahy či rozpracované činnosti. Vzdálená simulace může události agregovat, ale musí aktualizovat stav tak, aby při návratu do detailu odpovídal uplynulému času.

**Pathfinding je známé riziko.** Malý počet NPC ve vesnici toto riziko zmírňuje, ale počet volně žijících zvířat může být výrazně vyšší. Návrh doporučuje:
- neprovádět hledání cesty pro každou bytost neustále;
- plánovat cestu až při skutečné potřebě přesunu;
- opakovaně používat existující cíl, pokud se podmínky nezměnily;
- pro vzdálenou simulaci používat přesuny mezi oblastmi místo detailní navigace;
- rozlišovat lokální pohyb a dlouhodobou migraci;
- přepočítávat cestu při zablokování, změně cíle nebo významné změně prostředí.

Konkrétní algoritmus navigace a limity počtu entit nejsou tímto návrhem rozhodnuty.

### 12. Doporučené pořadí realizace

Jde o návrh pořadí vývoje, nikoli o závazný plán:

1. **Společná entita a stavy** – identita, druh, role, základní stavy 0–100 a individuální přepisy.
2. **Potřeby a akce** – jednoduché vyhodnocení naléhavosti a oddělení rozhodnutí od vykonání.
3. **První profily** – ověřit stejný základ na jednom NPC a několika druzích zvěře s rozdílnou stravou a sociálním chováním.
4. **Pohyb a vnímání** – cíle, dosažitelnost, útěk, hledání zdrojů.
5. **NPC život** – domov, rodina, rozvrh, práce, zásoby a obchod.
6. **Speciální NPC a delegace** – služby, správa budov a svěřených obyvatel.
7. **Sociální vazby a paměť** – nejprve jen významné vztahy a události.
8. **Populační simulace a LOD** – vzdálené skupiny a přechody mezi úrovněmi detailu.
9. **Rozšíření ekologie a reprodukce** – až podle potřeby a ověřených dat druhů.

První ověření by mělo pokrýt alespoň:
- jelena jako stádního býložravce s útěkem;
- vlka jako masožravce se smečkou a lovem;
- lišku jako převážně samotářského oportunistického všežravce;
- jednoho běžného vesničana s potřebami, domovem, prací a zásobami.

Tím se ověří, že systém není ve skutečnosti jen NPC systém s dodatečně připojenou zvěří.

## Kompatibilita s existujícím

Revize níže vychází z aktuálně načtených souborů `docs/Resources` na větvi `main` a z pravidel a zadání ve složce `docs/navrhy/gpt` na větvi `gpt-navrhy`.

| Existující dokument | Co už definuje | Jak návrh navazuje |
|---|---|---|
| `README.md` | Skupiny, dědění parametrů, vazby, specializaci × nástroj, multiplayer a herní koncept s rovnou plochou | Návrh používá existující skupiny a jejich vazby; nepřidává paralelní datovou taxonomii |
| `Spolecne/ZivaBytost_PARAMETRY.md` | Sdílené stavy a rysy 0–100, dědění postavou, NPC, živočichy a nestvůrami | Je základem společného jádra; návrh nemění otevřené prahy ani význam stupnice |
| `NPC/_PARAMETRY.md` | Pořadí priorit, způsoby uspokojení, rodina, domov, práce, trh, učení a odchod / příchod | Návrh převádí tato pravidla do profilu hlubší simulace NPC |
| `NPC/SpecialniNPC_PARAMETRY.md` | Služby, obchod a možná delegace správy; speciální NPC mohou odejít | Speciální NPC zůstává rozšířením skupiny NPC, nikoli odděleným jádrem |
| `Zivocichove/_PARAMETRY.md` | Taxonomie, druhové vlastnosti, role, zjednodušené potřeby a chování, chov | Návrh zachovává jednodušší profil zvěře podle druhu |
| `Nestvury/_PARAMETRY.md` | Hrozby, teritorium, lov, hlad k vesnici a strach z ohně / světla | Nestvůry používají základ zvěře a doplňují herní parametry hrozby |
| `Obchod/_PARAMETRY.md` | Směna výrobků, nástrojů a služeb; kvalita a vzácnost; nevyřešená měna | Návrh odděluje rozhodnutí NPC od ověření a provedení transakce |
| `Postava/Dovednosti_PARAMETRY.md` | Specializace, kvalita práce, učení a strop učitele − 5 | Návrh tato pravidla pouze využívá |
| `Postava/Atributy_PARAMETRY.md` | Pět atributů inspirovaných DrD a fond bodů dovedností | Návrh nemění atributy ani výpočet fondu |

### Zjištění z revize

1. **Společný blok živé bytosti už existuje.** Není důvod vytvářet nový soubor nebo druhý seznam základních potřeb. Architektura má rozšířit způsob, jakým se stávající data používají.
2. **Rozdílná hloubka simulace je v dokumentaci již naznačena.** NPC mají podrobnější priority; zvěř a nestvůry zjednodušenou sadu potřeb a chování podle druhu. Návrh tuto asymetrii zachovává.
3. **NPC nejsou simulátorem vesnice.** Dokumentace výslovně míří na lehkou, ale uvěřitelnou simulaci. Hlubší paměť a sociální detaily jsou možné rozšíření, nikoli povinný základ.
4. **Speciální NPC patří do skupiny NPC.** Nemá vzniknout druhá implementační ani datová větev živých bytostí.
5. **Ekonomika a multiplayer už mají základní vazby.** Obchod zahrnuje hráče, NPC, výrobky, nástroje a služby; konkrétní měna a pravidla trhu zůstávají otevřené.
6. **Příchod a odchod jsou již součástí návrhu NPC.** Architektura musí zachovat identitu bytosti i mimo vesnici a rozlišit odchod od dočasné nepřítomnosti.
7. **Aktuální koncept prostředí je rovná plocha a vegetace.** Geologie a podzemní vrstvy se do tohoto návrhu nesmějí nenápadně vracet jako hotová součást.
8. **Některé pojmy zůstávají záměrně otevřené.** Patří sem význam krajů stupnice 0–100, prahy potřeb, zdraví, přesná hloubka paměti, pravidla populace, limity pathfindingu a ekonomická měna.

### Soubory, které by se později mohly doplnit

Doporučuje se nejprve schválit architektonické členění a teprve poté rozhodnout, zda a kde rozšířit stávající dokumenty. Předběžně by šlo o tyto cílené úpravy:

- `Spolecne/ZivaBytost_PARAMETRY.md` – doplnit pouze schválený seznam společných stavů a jasně oddělit stav, rys, vlohu a vlastnost.
- `NPC/_PARAMETRY.md` – doplnit profil simulace, stavy přítomnosti a návaznost na paměť / sociální vazby, pokud budou schváleny.
- `NPC/SpecialniNPC_PARAMETRY.md` – doplnit pravidla stavu delegace a chování při odchodu správce.
- `Zivocichove/_PARAMETRY.md` – případně doplnit obecné parametry profilu simulace a vazbu na skupinové chování.
- `Nestvury/_PARAMETRY.md` – případně zpřesnit vazbu na zjednodušené potřeby a herní reakce na podněty.
- `Obchod/_PARAMETRY.md` – později vymezit vlastnictví, oprávnění a oddělení interních zásob od obchodu mezi hráči.
- `Prostredi/_PARAMETRY.md` – později popsat informace a operace, které prostředí poskytuje simulaci (dosažitelnost, zdroje, bezpečí, voda).
- případně nový společný dokument pro `Social`, `Memory`, `Population` nebo `SimulationClock` – **jen pokud** se ukáže, že jejich rozsah už nelze přehledně začlenit do stávajících souborů. Zatím se nový dokument nezakládá.

## Stav rozhodnutí

| Tvrzení | Stav |
|---|---|
| Základní stavy a rysy živé bytosti používají stupnici 0–100 | **schváleno v existující dokumentaci** |
| Společný blok živé bytosti dědí postava, NPC, živočichové a nestvůry | **schváleno v existující dokumentaci** |
| NPC mají pořadí priorit přežití → bezpečí a spánek → práce a obživa → sociální potřeby | **schváleno v existující dokumentaci** |
| Zvěř a nestvůry používají zjednodušenou simulaci podle druhu | **schváleno v existující dokumentaci** |
| Malý počet NPC umožňuje hlubší simulaci | **schváleno v existující dokumentaci** |
| Multiplayer od začátku | **pevné rozhodnutí Jana** |
| Specializace a výsledek práce dovednost × nářadí; nástroj výsledek zastropuje | **pevné rozhodnutí Jana** |
| Společná kvalita | **pevné rozhodnutí Jana** |
| Atributy inspirované Dračí doupě | **pevné rozhodnutí Jana** |
| Málo NPC | **pevné rozhodnutí Jana** |
| Jednotná modulární architektura s volitelnými moduly a profily simulace | **návrh** |
| Oddělení `Behavior` a `Actions` | **návrh** |
| Tři úrovně simulace: detailní, běžná, vzdálená | **návrh** |
| Samostatné moduly `Social`, `Memory`, `Population`, `LOD` a plánovač | **návrh** |
| Stavy přítomnosti NPC oddělující dočasnou nepřítomnost od odchodu | **návrh** |
| Oddělení vnitřní ekonomiky vesnice od obchodu mezi hráči | **návrh architektonického rozdělení; konkrétní pravidla otevřená** |
| Geologie jako zdroj dat pro simulaci | **mimo aktuální rozsah; otevřít až při návratu geologie do herního konceptu** |

## Co má Willage-ideas ověřit

1. Zda návrh správně respektuje stávající rozdělení `ZivaBytost`, `NPC`, `Zivocichove` a `Nestvury`, aniž by vytvářel konkurenční dokumentaci.
2. Zda je vhodné popsat společnou architekturu v jediném dokumentu, nebo zda některé části patří přímo do existujících parametrických souborů.
3. Zda jsou navržené moduly skutečně společné mechanismy, nebo zda některé z nich (například `Population`, `Memory`, `Social`) mají být jen volitelnými rozšířeními.
4. Zda jsou tři úrovně simulace dostatečně obecné a zda odpovídají plánovanému počtu NPC a zvěře.
5. Zda návrh přiměřeně řeší přechod mezi detailní a vzdálenou simulací bez ztráty stavu.
6. Zda je oddělení rozhodování (`Behavior`) a vykonávání (`Actions`) vhodné pro všechny skupiny.
7. Zda je ekonomické rozdělení na interní zásoby vesnice, osobní majetek a vnější obchod v souladu se zamýšleným multiplayerem.
8. Zda návrh nepředpokládá žádné dosud neschválené geologické, podzemní nebo těžební funkce.
9. Zda je pořadí první ověřovací sady (jelen, vlk, liška a jeden vesničan) vhodné pro ověření společného jádra.

## Otevřené otázky pro Jana

1. Má být jednotná modulární architektura živých bytostí přijata jako cílový princip, nebo mají být některé skupiny (zejména NPC a zvěř) oddělené až na úrovni vyššího systému?
2. Má být `Health` samostatný modul a stav, nebo se má zdraví později začlenit do společného bloku `ZivaBytost`?
3. Které potřeby kromě hladu, žízně, únavy, stresu a štěstí mají být skutečně součástí první společné sady? Zejména hygiena, zábava a sociální kontakt.
4. Má být paměť NPC součástí první verze simulace, nebo až následné rozšíření po ověření základních potřeb a činností?
5. Mají se rodiny, stáda a smečky řešit jedním obecným modelem sociálních skupin, nebo mají mít odlišné mechanismy?
6. Jakou míru vzdálené simulace populace požadovat v první hratelné verzi? Má se vzdálená zvěř počítat jako populace, nebo jako zjednodušené skupiny konkrétních jedinců?
7. Jaký má být cílový model pokračování simulace vesnice, když vlastník není přítomen, zejména v multiplayeru?
8. Jak přesně se mají oddělit osobní zásoby NPC, rodinné zásoby, zásoby budovy a společné zásoby vesnice?
9. Jaká pravidla oprávnění mají mít hráči, návštěvníci a NPC při přístupu k budovám, zásobám a obyvatelům?
10. Má být přechod mezi úrovněmi simulace řízen především vzdáleností od hráče, aktivní oblastí, významem události, nebo kombinací těchto faktorů?
11. Jaké minimální chování musí být zachováno při přechodu do vzdálené simulace (například spotřeba potravy, únava, rozmnožování, úmrtnost, přesun)?
12. Které informace má prostředí poskytovat přes stabilní rozhraní pro pohyb, hledání zdrojů a vyhodnocení nebezpečí?

## Zdroje

1. `docs/Resources/Spolecne/ZivaBytost_PARAMETRY.md` – společné stavy a rysy 0–100, dědění a otevřené otázky.
2. `docs/Resources/NPC/_PARAMETRY.md` – potřeby a priority NPC, způsoby uspokojení, rodina, práce, obchod, učení a odchod / příchod.
3. `docs/Resources/NPC/SpecialniNPC_PARAMETRY.md` – služby, obchod a delegace správy.
4. `docs/Resources/Zivocichove/_PARAMETRY.md` – taxonomie, druhové parametry, zjednodušené potřeby a chování zvěře.
5. `docs/Resources/Nestvury/_PARAMETRY.md` – herní role hrozby, teritorium, lov a strach z podnětů.
6. `docs/Resources/Obchod/_PARAMETRY.md` – zboží, služby, kvalita, vzácnost a otevřené otázky ekonomiky.
7. `docs/Resources/Postava/Dovednosti_PARAMETRY.md` – specializace, dovednosti a pravidla učení.
8. `docs/Resources/Postava/Atributy_PARAMETRY.md` – atributy a fond bodů dovedností.
9. `docs/Resources/README.md` – konvence, vazby skupin a pevná pravidla herního obsahu.
10. FB příspěvek Daniela Vávry, 27. 11. 2026, screenshoty od Jana, bez URL; uveden v `docs/Resources/ZDROJE.md` jako zdroj [39]. Použit pouze pro již zapsanou inspiraci stupnice 0–100, pořadí priorit NPC a možné rozšíření hlubší simulace.
