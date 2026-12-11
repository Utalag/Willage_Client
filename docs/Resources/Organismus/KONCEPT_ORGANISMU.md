# Koncept organismu: potřeby, prostředky, stupně činností, presety a workflow

**Stav:** hlavní koncepční dokument organismu Willage, stav k 11. 12. 2026. Jan 11. 12. 2026: tento dokument je hlavní koncepční směr Willage pro organismus. Ostatní dokumenty a moduly (M03 až M15) se mají řídit tímto směrem; kde se s ním rozcházejí, platí tento dokument a rozpor se zapíše jako otevřený bod. Číselné hodnoty a implementační detaily dál patří do modulů.

**Nahrazuje:** starší verze konceptu potřeb: `potreby-koncept.md`, `potreby-koncept-diagram.mmd` / `.md`, `potreby-obecny-strom-navrh.md`, `organismus-presety-navrh.md`, sloučený celek `cely-koncept-2026-12-11.md`, poznámku `workflow-2026-12-11.md` a `na-pozdeji.md`. Tyto soubory byly jen pracovní podklady mimo repozitář, v repu žádný z nich nebyl.

**Zdroje:** sloučený celek z 11. 12. 2026 (formulace z debaty s Janem, podrobný strom potřeb, presety, diagram konceptu) a poznámka o workflow z 11. 12. 2026. Opravy schválené Janem 11. 12. 2026 jsou zapracované.

**Označení v textu:**
- **Potvrzeno Janem** = rozhodnutí Jana, platí.
- **[NÁVRH K ROZHODNUTÍ]**, **návrh**, **[POZNÁMKA z chatu s ChatGPT]** = návrhy, ne rozhodnutí. Lze je zpochybnit.
- **Otevřeno** = čeká na rozhodnutí Jana.

### Potvrzeno Janem

Dřívější rozhodnutí:
- **v1 je samotářský vlk.** Sociální činnosti (SocialContact, Reproduce) jsou jen skupinové a mimo v1, příslušnost ke skupině je kontext.
- **Boj je událost**, která může přijít z jakékoli činnosti nebo stavu, včetně odpočinku a útěku. Situace dává bonusy nebo postihy, například překvapení spící nebo zaneprázdněné oběti.
- **Priorita v boji a při zranění:** nejdřív přežít nebo vyhrát (dobojovat nebo utéct), teprve potom se léčit. Samotné zranění útěk nespouští.
- **Vážnost zranění určuje prioritu léčení:** mělké škrábnutí se ošetří lehce, když je čas, hluboká rána potřebuje bezpečné místo, čas a rychlé ošetření.
- **Potřeba „Péče o tělo“ (Groom):** úrovně 1 Péče o tělo, 2 Groom, 3 Očista, Údržba, Ošetření, 4 Léčba zranění pod Ošetřením, s provedením podle anatomie. Léčení trvá stanovenou dobu (`doba_lecby`, otevřeno). Potřeba je plánovaná po v1.
- **Bezpečné místo je relativní:** nejbezpečnější dostupné místo, bez pevného prahu. Hluboká rána jde nejdřív přes hledání místa, mělká rovnou do ošetření.
- **Každá činnost má 4 úrovně:** potřeba, činnost, obecné podčinnosti, druhové provedení podle anatomie (anatomie je otevřená).
- **Modelování chování:** nejdřív kompletní diagramy, potom výřezy. Do M06 jde jen výřez.
- **Lov ve v1:** smysly se vyhodnocují dohromady a rozhoduje nejsilnější podnět. Hodnocení nebezpečnosti je ve v1 vynechané.

Rozhodnutí 11. 12. 2026:
- **Brána k vyšším potřebám je jen měkká, přes užitek.** Tvrdé podmínky přípustnosti (neexistující předmět, chybějící materiál, stav těla) jsou něco jiného a platí dál.
- **Cena = čas + únava + spotřebovaný materiál.**
- **Budoucí hodnota** se odkládá na pozdější plánovací vrstvu, hlavně pro humanoidy.
- **Učení a práce musí mít jasnou cenu.**
- **První scénář: vlk loví jelena.** Jelen musí umět utéct, útěk je proto ve v1 potřeba pro kořist.

### Návrh (není rozhodnutí)

- Zúžená sociální osa ve v1 (viz otevřená otázka 11). Do rozhodnutí platí samotářský vlk.
- Rozlišení potřeby, sklonu (drive) a činnosti; vlastnictví prostředků; presety jako konfigurace; rozdělení odpovědností modulů; ponechání M06 beze změny; pravidlo aktivace potřeb po jedné; psychika a sociální motivace.
- Plán fází A až F, tabulka testovacích scénářů, rizika, „Co nyní nedoporučuji dělat“ a odhad výkonnostní náročnosti z chatu s ChatGPT.
- Tvrzení, že lepší verze činnosti starou nenahrazuje (otevřená otázka 7).

## Myšlenka v jedné větě

Organismus má potřeby ve vrstvách; každá potřeba se sytí činnostmi, které potřebují prostředky; lepší prostředky dávají účinnější činnosti; úsilí přináší výsledky i důsledky; důsledky vytvářejí nové potřeby, a koloběh se opakuje.

## 1. Strom potřeb je generativní

- **Vrstvy:** organismus → pět oblastí (tělo, bezpečí, společnost, mysl, růst) → potřeby → podpotřeby → činnosti. S každou nižší vrstvou se potřeby člení.
- **Svisle:** dosažená potřeba mění dostupnost možností a užitek vyšších činností (hlad → bezpečí → vztahy → …), jen měkká brána přes užitek, žádné odemykání.
- **Vodorovně:** hrubá potřeba se rozpadne na specifičtější (Bezpečí → hrozba, úkryt, počasí, teritorium… a úkryt dál → úkryt před deštěm, před predátorem, před zimou). Rekurze bez konce.
- **Katalog je otevřený**, ne uzavřený enum (`NeedProfile` v M03). Dělení končí tam, kde na potřebu existuje činnost: potřeba bez činnosti je buď budoucí potřeba, nebo jen hnací síla bez slotu.

```
V0  Organismus (přežít, fungovat, předat geny)
├─ V1  Oblasti (5)
│   ├─ V2  Potřeby (sloty M03)
│   │   ├─ V3  Podpotřeby
│   │   │   └─ V4  Činnosti (M06)
```

### V1, Pět oblastí

| # | Oblast | Co řeší |
| --- | --- | --- |
| A | Tělo | udržet tělo v chodu (palivo, voda, vzduch, oprava, teplota) |
| B | Bezpečí | nebýt zabit, zraněn, zahnán (teď i výhledově) |
| C | Společnost | nebýt sám, patřit, mít vztahy |
| D | Mysl | podněty, učení, hra (mozek potřebuje práci) |
| E | Růst | stát se víc než jen přežívat (silné hlavně u humanoidů) |

### V2–V3, Potřeby a jejich členění

#### A. Tělo

| Potřeba (V2) | Podpotřeby (V3) | Činnosti (V4) |
| --- | --- | --- |
| Energie (hlad) | bez členění | Jíst / pastva (býložravci), Krmení po úlovku (dravci) |
| Voda (žízeň) | bez členění | Drink |
| Vzduch (dýchání) | bez členění | žádná činnost, dýchá se pořád |
| Odpočinek (únava) | spánek, odpočinek | Rest, Sleep |
| Teplo (termoregulace) | teplo, chlad | hledání úkrytu / stínu / slunce |
| Zdraví (integrita těla) | léčení ran, nemoc, bolest | Groom – Ošetření |
| Čistota (podpotřeba Péče o tělo) | špína, paraziti | Groom – Očista, Údržba |
| Vylučování | bez členění | zatím bez činnosti |
| Pohyb (lokomoce) | bez členění | pohyb jako takový (chůze, běh) |

#### B. Bezpečí

| Potřeba (V2) | Podpotřeby (V3) | Činnosti (V4) |
| --- | --- | --- |
| Bezpečí | hrozba tady a teď (predátor, nepřítel) | Escape |
| | úkryt (místo, kam se schovat) | hledání úkrytu |
| | počasí (déšť, mráz, vedro) | úkryt, přesun |
| | území (vlastní prostor) | značkování, hlídání |
| | bezpečí skupiny / potomstva | společný útěk, obrana |

#### C. Společnost

| Potřeba (V2) | Podpotřeby (V3) | Činnosti (V4) |
| --- | --- | --- |
| Sociální kontakt | být s druhými | SocialContact |
| Sounáležitost | patřit do skupiny | držet se skupiny |
| Vztahy | přátelství, láska, rodina (budovat) | navazování kontaktu, péče |
| Komunikace | dorozumění | zvuky, gesta, řeč |
| Péče o druhé | mateřská péče, pomoc | péče o mláďata |
| Uznání / status | postavení ve skupině | soupeření, předvádění |
| Rozmnožování | partner, páření, potomstvo | Reproduce, pud/drive, nebo jen činnost z M13? [NÁVRH K ROZHODNUTÍ] |

#### D. Mysl

| Potřeba (V2) | Podpotřeby (V3) | Činnosti (V4) |
| --- | --- | --- |
| Podněty (stimulace) | zvědavost, nové prostředí | Explore |
| Učení | získávat dovednosti | Learn (nácvik), potřeba, nebo drive? rozlišit v M03 [NÁVRH K ROZHODNUTÍ] |
| Hra | procvičování bez rizika | Play (lov ze zábavy), drive/aktivita, nemusí být samostatná potřeba [NÁVRH K ROZHODNUTÍ] |
| Autonomie | sám se rozhodovat, volný pohyb | spíš podmínka, ne činnost |
| Kompetence | zvládat, uspět | lov, soutěž |

#### E. Růst (hlavně humanoidi)

| Potřeba (V2) | Podpotřeby (V3) | Činnosti (V4) |
| --- | --- | --- |
| Tvořivost / práce | vyrábět, stavět, pěstovat | práce (M15) |
| Účel / smysl | proč to dělám | zatím bez činnosti |
| Estetika, tradice, duchovno | bez členění | rituály, zdobení |

### Potřeba, drive a činnost [NÁVRH K ROZHODNUTÍ z kritiky 11. 12. 2026]

Rozlišovat: **potřeba** = deficit nebo stav, který organismus usiluje regulovat (hlad); **drive / sklon** = tendence hledat určitý typ podnětu nebo činnosti (lovecký instinkt); **činnost** = konkrétní chování (lov). V M03 důsledně označit, které položky katalogu jsou skutečné potřeby a které jsou drive/aktivity, z `Hunting`, `Foraging` ani `Exploration` nedělat automaticky potřeby jen proto, že jsou v seznamu.

### Kontrola pokrytí proti M03

**V první verzi je (sloty M03):** Energie (hlad), Voda (žízeň), Odpočinek (únava, body, ne škála 0–100), Bezpečí (jako jedna hodnota, bez členění na podpotřeby), Sociální kontakt (jen laň a vlk). Výřez v1 (první implementační řez) je lov vlka na jelena; smysly se vyhodnocují dohromady a rozhoduje nejsilnější podnět. **Sociální osa:** poslední potvrzený stav je samotářský vlk ve v1. Zúžená sociální osa je jen návrh, který čeká na rozhodnutí Jana (otevřená otázka 11).

**Rozhodnuto po v1 (není v M03, ale je rozhodnuté):** Péče o tělo (nová potřeba: roste časem, ze špíny a ze zranění; sytí ji Groom).

**Rezervováno (v M03 jako budoucí potřeby, bez slotu):** Teplo a chlad (přijde první z rezervovaných, s počasím a ročními obdobími). Hygiena je zrušena jako samostatná potřeba: je podpotřebou Péče o tělo (špína).

Další potřeby aktivovat po jedné, vždy s definicí nenaplnění, zdrojem růstu a uspokojení, vlastníkem stavu, dopadem na výběr akcí a aspoň jedním testovacím scénářem. [NÁVRH K ROZHODNUTÍ z kritiky 11. 12. 2026]

**V katalogu podrobného modelu, ale bez slotu (otevřeno):** Migrace, Hnízdění (budování hnízda), Skrývání, Značkování, Mateřská péče, Teritoriální kontrola, Lokomoce, Senzorická stimulace. Hra, Učení, Zvědavost, spouštěče existují (lov ze zábavy, nácvik), slot potřeby ne. Rozmnožování, není potřeba, patří do M13; pud jako hodnota neexistuje.

**Chybí i v katalogu (jen v otevřených položkách nebo vůbec):** Vzduch / dýchání (na souši nevadí; pod vodou nebo v kouři by vadilo). Vylučování (jen zmíněno jako chybějící parametr). Úkryt a počasí jako podpotřeby Bezpečí, Bezpečí je jedna hodnota; členění na hrozbu / úkryt / počasí / teritorium / skupinu neexistuje.

**Není potřeba záměrně (a proč):** Útěk, činnost (vrstva 1), ne potřeba. Potřeba je Bezpečí. Boj, událost, ne potřeba ani činnost z užitku. Migrace, sezónní činnost, ne potřeba (spouští ji sezóna, ne hodnota). Stavby, mimo datový model organismu (Spolecne.md). Bolest, stav zdraví v M12, ne potřeba (je to signál, ne hnací hodnota). Strach, emoce v M10, zvedá potřebu Bezpečí, není potřeba sama.

### Verdikt: máme vše?

**Vrstva 1 (oblasti): ano.** Pět oblastí pokrývá, co živý tvor potřebuje, a strom se shoduje s Maslowem, což je dobrá kontrola úplnosti.

**Vrstva 2 (potřeby): skoro.** V první verzi chybí: Teplo (rezervováno), Péče o tělo (rozhodnuto, po v1), a celá oblast Mysl (podněty, učení, hra, jen spouštěče bez slotů) a Rozmnožování jako pud. Vzduch a vylučování chybí i v návrhu.

**Vrstva 3 (podpotřeby): ne.** Jediná potřeba, která se dnes člení, je Péče o tělo (Očista / Údržba / Ošetření, ale to je členění činnosti, ne potřeby). Bezpečí se nečlení vůbec: hrozba, úkryt, počasí, teritorium a bezpečí skupiny jsou jedna hodnota.

## 2. Čtyři prostředky

Každá potřeba pro svoje uspokojení potřebuje některý ze čtyř prostředků:

| Prostředek | Co je | Trvanlivost |
| --- | --- | --- |
| Znalost | vědět jak (dovednost, recept, kde je voda) | vydrží a roste učením |
| Předmět | věc s rolí, koná (oštěp, hmoždíř, jehla), nebo chrání či umožňuje (oblečení, vak, přístřeší) | vydrží |
| Materiál | spotřebuje se (bylinky, jídlo, dřevo) | spotřebuje se |
| Práce | čas a úsilí | utratí se |

Práce je potřeba skoro vždycky, i pastva něco stojí; ostatní tři jsou to, co přidávají vyšší stupně. **Nástroj a vybavení jsou sloučeny do jednoho předmětu s rolí**: rozdíl mezi nimi je zatím jen slovní, odděleně by zůstaly, jen pokud je užitek bude počítat jinak.

**Učení a práce jsou prostředek i potřeba zároveň.** Učení je potřeba (oblast Mysl) a zároveň prostředek (znalost); práce je potřeba (oblast Růst, naplnění prací) a zároveň prostředek (výrobky, nástroje). Obě slouží lepšímu komfortu. Systém je tím sebereferenční: sycení těchto potřeb dává prostředky k lepšímu sycení ostatních potřeb. **Rozhodnutí Jana 11. 12. 2026: obojí musí mít jasnou cenu (čas, únava, materiál), aby se tvor nezacyklil v učení jen proto, aby se učil, užitek je nesmí přeceňovat.**

### Vlastnictví a dostupnost prostředků [NÁVRH K ROZHODNUTÍ z kritiky 11. 12. 2026]

Každý typ prostředku má jiného vlastníka: znalosti spravují znalostní, paměťové nebo dovednostní systémy podle povahy; objekty světový objektový/inventářový systém; materiály Resources; práci organismus/pracovník a jeho stavové moduly. Žádný společný ResourceManager, který by převzal vlastnictví všech čtyř typů, společný může být jen dotazovací kontrakt nebo plánovací pohled.

Dostupnost prostředku není jen „existuje/neexistuje", ale bohatý dotaz: existence a množství, dosažitelnost, vlastnictví nebo oprávnění, stav a funkčnost, kvalita a vhodnost, časová dostupnost, konkurence s jiným organismem nebo úkolem, riziko získání nebo použití.

Co není prostředek: potřeba, akce, workflow, preference, vlastnictví, energie a únava (ta je stav organismu, který omezuje práci).

### Instrumentální podpotřeby

Potřeba si pro svoje dosažení vyvolá další potřeby, například potřeba jídla vyvolá potřebu znalosti (kde je kořist), potřebu nástroje (čím ji ulovit), potřebu bezpečí (nenechat se při lovu zranit), potřebu spolupráce (lov ve smečce) nebo potřebu vybavení (v čem to donést). Každá z těch podpotřeb se zase může dělit dál. Rozdíl proti svislému pohybu: tyhle podpotřeby existují *pro* tu rodičovskou, jsou instrumentální, ne nové vyšší. Důsledek pro model: rozhodování musí umět posloupnost („nejdřív oštěp, pak lov"), ne jen jednu činnost, to je zase mezera s ohodnocením investice.

## 3. Stupně činností

- **Činnost má verze (tiery):** lov zuby → lov oštěpem → lov lukem; pastva → sběr → pěstování; leh na zemi → úkryt → obydlí. Lepší verze vyžaduje výrobní akci (vyrobit nástroj), akci, jejímž výstupem není přímé sycení potřeby, ale lepší činnost.
- **Brána k vyšším potřebám je jen měkká, přes užitek (rozhodnutí Jana 11. 12. 2026).** Tvrdá brána se nedělá, vytváří stavy, ze kterých se nedá dostat. Brána může být i „komfort NEBO dovednost" (léčení) nebo „komfort A prostředky" (hezčí oblečení), to jsou podmínky pro stupně, ne tvrdá brána.
- **Návrh: lepší verze starou nenahrazuje**, přidává se jako alternativa a stará zůstává jako záloha. Není rozhodnuto, viz otevřená otázka 7.
- **Rozměry efektivity:** rychlejší, levnější (méně únavy), bezpečnější, výnosnější.
- **Cesta vylepšení podle druhu:** zvěř vylepšuje učením, úpravou prostředí a pospolitostí; humanoid spojuje všechny čtyři prostředky, hlavně učení s nástroji.
- **Prostředky vylepšení jsou čtyři:** učení, úprava prostředí (nora, hnízdo, úkryt), nástroje, pospolitost (společný brloh, dělba práce, učení od druhých, práce).

### Slovník: záměr, workflow, procedura, akce

Platí jeden slovník, navázaný na 4 úrovně činností (potvrzeno Janem 11. 12. 2026):

| Pojem | Význam | Úroveň 4 úrovní činností |
| --- | --- | --- |
| **záměr (Intent)** | volba činnosti v M06 | 2. úroveň, činnost |
| **workflow** | detailní diagram činnosti s tabulkou přechodů (kroky, větvení, přerušení) | průběh činnosti |
| **procedura (Procedure)** | obecná podčinnost | 3. úroveň |
| **akce (Action)** | druhové provedení podle anatomie | 4. úroveň |

Dřívější označení „postup (Procedure) = definice s kroky“ se nahrazuje: definice s kroky je workflow. Podrobně v §6.

### Příklady

- **Spánek u zvěře:** potřeba stejná (odpočinek), prostředek se vylepšuje, křoví (nic nestojí, nic nedá) → nora (stojí práci, dá bezpečí a teplo) → hnízdo (další stupeň).
- **Oblečení u člověka:** teplo a ochrana → lepší oblečení (komfort, výdrž) → hezčí oblečení (estetika, status). Brána: dostatečný komfort *a* prostředky.
- **Léčení:** provizorní obvaz (nic nepotřebuje, léčí málo) → bylinky (znalost + sběr) → mastičky (zpracování) → kouzla (další systém). Brána: komfort *nebo* dovednost. Výrobní řetězec: sběr → výroba → kouzlo.

## 4. Úsilí, výsledky a důsledky

- **Úsilí je cena, výsledek je sycení potřeby, důsledky jsou to, co se veze s tím.** Příklad, boj: lovecký boj dá úlovek, ale klidně i zranění (→ potřeba Péče o tělo), únavu (→ odpočinek) nebo smrt; obranný boj dá přežití, ale zase zranění a vyčerpání.
- **Důsledky se vrací do potřeb:** zranění zvedne Péči o tělo, únava odpočinek, prohraný boj bezpečí. Smyčka: úsilí → důsledky → nové potřeby.
- **Důsledky vytvářejí potřebu lepších prostředků:** zranění z boje → potřeba zbroje, prohraný boj → potřeba lepší zbraně, zima → potřeba lepšího oblečení. Lepší vybavení je obojí zároveň, vyšší potřeba i reakce na to, co se stalo. Obě smyčky (generativní strom a důsledky) se tu potkávají.

## 5. Presety organismů

Preset je vrstva nad definicí druhu: balíček toho, co má celá skupina organismů společné, které potřeby, které činnosti, jaké prostředky a stupně, jestli je skupina kontext. Definice konkrétního organismu je pak **preset + svoje odlišnosti**. Presety se skládají ze dvou os: způsob obživy (býložravec / dravec / humanoid) a společenskost (sociální / asociální).

**[NÁVRH K ROZHODNUTÍ z kritiky 11. 12. 2026]** Preset ale NENÍ čtvrtá skupina dat vedle definice, genetiky a instance. Je to způsob sestavení a konfigurace organismu z již definovaných druhových, genetických a instančních dat a z jeho sady modulů, ne druhé úložiště týchž hodnot, které už vlastní moduly.

Čtyři úrovně presetů: profil druhu (výchozí vlastnosti a sada modulů); varianta druhu / role (např. vlk samotářský vs. smečkový); individuální profil (vrozené a získané odchylky); aktuální instance (stav, vztahy, vzpomínky, návyky, cíle). **Genetika je odložená**, žádná dědičnost, dokud nebude schválen její samostatný model.

### Býložravec

- **Potřeby:** Hlad, Žízeň, Únava, Bezpečí, Péče o tělo (po v1).
- **Činnosti:** Jíst (pastva), Pít, Útěk, Odpočinek. Žádný lov, žádné krmení po úlovku.
- **Prostředky:** hlavně znalost (kde je potrava) a práce; nástroje skoro žádné.
- **Smysly:** hlavně zrak (útěk začíná tím, že hrozbu vidí).
- **Důsledky, na kterých záleží:** únava z útěku, zranění při neúspěšném útěku.
- **Příklad:** laň (sociální), zajíc (asociální).

### Dravec

- **Potřeby:** Hlad, Žízeň, Únava, Bezpečí, Péče o tělo (po v1). Hlad spouští lov; vedle něj lov ze zábavy a z učení.
- **Činnosti:** Lov, Krmení (následek úlovku), Pít, Útěk, Odpočinek. Žádné samostatné Jíst, hunger klesá krmením, ne úlovkem.
- **Prostředky:** zuby → nástroje (u humanoidních dravců); znalost (stopování, poznání kořisti).
- **Smysly:** čich a sluch vedle zraku; vyhodnocení nebezpečnosti před lovem (ve v1 vynechané).
- **Důsledky, na kterých záleží:** zranění z boje, únava z honu, ztracená kořist.
- **Příklad:** vlk (sociální).

### Humanoid

- **Potřeby:** všechny výše + Učení a Práce jako potřeby (ne jen prostředky), sociální kontakt, vztahy.
- **Činnosti:** všechno, co zvěř, plus výroba nástrojů, plánování, práce, stavba.
- **Prostředky:** všechny čtyři, znalost, předmět (nástroje i vybavení), materiál, práce. Investice do nástroje se tu vyplatí nejvíc.
- **Plánování:** posloupnosti („nejdřív oštěp, pak lov") a ohodnocení budoucí hodnoty, to je ta pozdější plánovací vrstva, kterou zvěř skoro nepotřebuje.
- **Příklad:** člověk (sociální), skřet (sociální).

### Sociální

- **Potřeba navíc:** Sociální kontakt.
- **Skupina je kontext, ne činnost:** soudržnost, společný cíl, společný útěk, lov ve smečce. Skupina mění užitek a cíle činností.
- **Příklad:** laň, vlk, člověk, skřet.

### Asociální

- **Bez sociálního kontaktu**, potřeba v profilu není.
- **Samotář:** žádná soudržnost, žádný společný útěk, žádný lov ve smečce.
- **Příklad:** zajíc.

### Složení, příklady

| Organismus | Preset obživy | Preset společenskosti | Poznámka |
| --- | --- | --- | --- |
| Vlk | dravec | sociální | v1: samotářský vlk (potvrzeno); zúžená sociální osa je jen návrh čekající na Jana |
| Zajíc | býložravec | asociální | bez sociálního kontaktu |
| Laň | býložravec | sociální | stádo |
| Člověk | humanoid | sociální | nástroje, plánování |
| Skřet | humanoid | sociální | návrh, upřesnit |

Složení vysvětluje, proč se matice z M06 liší: laň 5 činností, zajíc 4, vlk 5.

### Presety a diagramy

Každý preset rozšiřuje diagram (přehled chování) o specifické akce a potřeby: dravec přidá lov, krmení a vyhodnocení nebezpečnosti (po v1), býložravec pastvu a útěk, humanoid výrobu nástrojů, plánování, práci a stavbu, toho bude mít nejvíc. Diagramy pak zůstanou udržitelné: jeden základ plus překryvy presetů, místo zvláštního diagramu na každý druh.

### Vazba presetů na model

- Definice druhu (JSON, `ModuleSet`) se z presetu sestaví a přepíše jen svoje odlišnosti, preset je konfigurace, ne čtvrtá datová vrstva a ne druhé úložiště hodnot, které už vlastní moduly. [NÁVRH K ROZHODNUTÍ]
- Presety jsou data, ne kód, stejně jako definice druhů. U každého presetového pole uvést, do kterého modulu skutečně patří.
- Oddělit druhové výchozí hodnoty od individuálních odchylek a aktuálního stavu; dva jedinci stejného druhu mohou mít rozdílné preference, návyky, psychiku a vztahy.
- Určit povinné a volitelné moduly pro jednotlivé profily organismů podle pravidel `ModuleSet`.
- Preset neurčuje čísla (ta přijdou při osekávání), jen co organismus má a nemá.
- Nezavádět dědičnost ani genetické vzorce před jejich samostatným schválením.

## 6. Workflow: provádění činností [poznámka zapracovaná se změnami schválenými Janem 11. 12. 2026]

Poznámka o workflow z 11. 12. 2026, zapracovaná se změnami, které Jan schválil 11. 12. 2026. Workflow není nová vrstva vedle diagramů. Je to pojmenování toho, co už detailní diagramy činností s tabulkou přechodů dělají.

Myšlenka: organismus v M06 zvolí záměr, tedy činnost. Workflow činnosti ji provede jako stavový automat s kroky, větvením a přerušením. Definice je sdílená, každý jedinec má vlastní průběh.

### 6.1 Slovník

| Pojem | Co je | Kde se volí nebo provádí |
| --- | --- | --- |
| **záměr (Intent)** | volba činnosti v M06 | rozhodování M06 |
| **workflow** | detailní diagram činnosti s tabulkou přechodů: podmínky, kroky, větvení, přerušení, vstupy, výstupy | provádění v rámci M06 |
| **procedura (Procedure)** | obecná podčinnost, krok workflow | 3. úroveň 4 úrovní činností |
| **akce (Action)** | druhové provedení podle anatomie | 4. úroveň 4 úrovní činností |

Příklad: záměr „napít se“ vede do workflow „získat pitnou vodu“. Jeho procedury jsou obecné podčinnosti (dojít k vodě, nabrat, vypít) a každá se provede jako akce podle anatomie druhu. Výrobní činnost (vyrobit nástroj) je workflow, jehož výstupem není přímé sycení potřeby, ale lepší činnost.

Minimální kontrakt workflow (návrh): identifikátor a kategorie, požadovaný výsledek, vstupní podmínky, potřebné znalosti nebo dovednosti, požadované objekty a nástroje, požadované materiály a jejich množství a kvalita, pracovní a časová náročnost, kroky (procedury), výstupy a vedlejší produkty, spotřeba a ztráty, možnost přerušení a obnovení, rizika a možné neúspěchy. Vlastní datový kontrakt patří do příslušné oblasti, ne celý do M06.

### 6.2 Rozhodování a provádění

M06 vyhodnotí situaci (potřeby, zkušenosti, osobnost, vnímání, dostupné možnosti) a zvolí záměr. Workflow činnosti ho provede. Výsledek (získaná potrava, spotřeba energie, zkušenost, neúspěch) se vrací jako zpětná vazba do potřeb a paměti.

### 6.3 Workflow „Lov kořisti“

Diagram lovu (`lov_v2`) je workflow „Lov kořisti“. Kroky podle poznámky:

1. **Vyhledání kořisti** se všemi smysly dohromady, rozhoduje nejsilnější podnět.
2. **Vyhodnocení cíle**: vzdálenost, velikost, dostupnost. Část s hodnocením rizika je mimo v1.
3. **Přiblížení**: volba pohybu, případně plížení.
4. **Zahájení útoku**: výpad vede do boje s vlastními událostmi.
5. **Vyhodnocení výsledku**: ve v1 kořist zabita, nebo kořist unikne živá. Utíkající kořist vede do stíhání.
6. **Zpracování kořisti**: krmení a aktualizace stavu organismu.

Workflow má podmínky, větvení, opakování a přerušení. Když kořist při plížení zmizí, lov se vzdá s pauzou 600 s. Větev „kořist není vnímána“ a hledání patří do v1.

### 6.4 Stavový automat a sdílené definice (návrh)

Aktivní workflow je stavový automat. Organismus provádí aktuální krok a znovu vyhodnocuje jen při změně situace. Definice workflow jsou sdílené: jedna definice lovu pro mnoho vlků, každý s vlastním průběhem, cíli a parametry. Souvisí s odhadem výkonu v §7, který je jen odhad z chatu s ChatGPT, ne měření.

### 6.5 Přirovnání k agentním systémům

| Agentní systém | Willage |
| --- | --- |
| Cíl | záměr |
| Plánovač | rozhodování (M06) |
| Tool | procedura |
| Workflow | workflow činnosti |
| Stav běhu | aktuální krok workflow |
| Výsledek nástroje | výsledek činnosti |
| Kontext | vnímání a paměť |

Rozdíl: Willage může mít workflow předem definovaná a prováděná deterministicky, nemusí je generovat pomocí LLM.

### 6.6 Procedury nejsou svázané s jedním druhem

Stejnou proceduru „pohyb k cíli“ používá vlk, člověk i zajíc, každý s jinými schopnostmi a provedením. To je 4. úroveň, druhové provedení podle anatomie.

### 6.7 Stav běžícího workflow

Pro v1 je stav běžícího workflow v `BehaviorState` v M06, jako aktuální krok tabulky přechodů (Jan 11. 12. 2026). Samostatný workflow engine se nestaví, dokud ho nebudou potřebovat vnořené výrobní řetězce humanoidů.

### 6.8 Přerušení

Boj je událost, která může přerušit jakoukoli činnost, tedy i běžící workflow (rozhodnuto dříve). Pravidla, kdy se workflow obnoví od přerušeného kroku a kdy začne od začátku, jsou otevřená.

### 6.9 Otevřené otázky workflow

1. Stav workflow po v1: zůstane v `BehaviorState`, nebo vznikne samostatný systém pro vnořené řetězce? (viz otázka 9 v §8)
2. Jak se workflow definují v datech: katalog vedle činností, součást definic druhů, nebo samostatná datová oblast?
3. Pravidla obnovení po přerušení: od kroku, nebo od začátku?
4. Jak workflow souvisí s kontraktem jedné `Action` v M06?
5. Kde v implementaci končí M06? (viz otázka 10 v §8)

## 7. Co z toho plyne pro model, plán práce a otevřené otázky

Mezery v užitku jsou jádro celé věci. Užitek dnes nevidí cenu, budoucí hodnotu ani riziko. **Rozhodnutí Jana 11. 12. 2026: pro začátek se cena počítá jako čas, únava a spotřebovaný materiál.** Budoucí hodnota (investice do nástroje) se odkládá na pozdější plánovací vrstvu, hlavně pro humanoidy, u zvěře ji skoro nepotřebujeme (rozhodnutí Jana 11. 12. 2026). Vyhodnocení nebezpečnosti v lovu je zatím jediná výjimka, kdy užitek riziko vidí, a ve v1 je vynechané.

### Rozdělení odpovědností [NÁVRH K ROZHODNUTÍ z kritiky 11. 12. 2026]

Žádný jeden univerzální modul, který by vlastnil potřeby, motivace, prostředky, workflow i presety. Odpovědnost: M03 potřeby a výživa; M06 chování a rozhodování (výběr záměru, jedna `Action`); M07 preference a návyky; M08 paměť; M09 sociální vztahy; M10 psychika; M15 lidské schopnosti; Resources materiály a workflow; společné systémy / svět objekty, inventáře, pracovní kapacity a prostředí. Žádný modul Motivace, motivace je výsledek vyhodnocení vstupů (potřeby, emoce, nálada, vztahy, vnímání, paměť), ne další uložená hodnota.

### M06 zůstává [NÁVRH K ROZHODNUTÍ z kritiky 11. 12. 2026]

Algoritmus i užitek beze změny (priorita = síla potřeby × hodnota cíle × 1 / (1 + d / d½), závazek a hystereze). Doplní se jen kontrola přípustnosti činnosti. Číselné váhy až po prvním scénáři „vlk loví jelena“.

Společný tok od potřeby k výsledku: 1. svět a události → 2. vnímání (M04) → 3. vyhodnocení události (M10 a návazné moduly) → 4. potřeby (M03) → 5. preference a návyky (M07) → 6. paměť (M08) → 7. sociální kontext (M09) → 8. prostředky a workflow (ověření znalostí, objektů, materiálů, kapacity) → 9. rozhodování (M06: jedna `Action`) → 10. provedení (`BehaviorState`) → 11. výsledek a následky (vlastníci aktualizují stavy; významná zkušenost do M08).

Kritické pravidlo přípustnosti: preference, motivace ani osobnost nesmí obejít tvrdé podmínky, organismus nemůže použít neexistující objekt, spotřebovat nedostupný materiál, provést workflow bez vstupů, jíst biologicky vyloučenou potravu ani vykonat činnost, kterou mu nedovoluje tělesný nebo aktuální stav. Řadí jen přípustné možnosti.

### Výkonnostní náročnost [POZNÁMKA z chatu s ChatGPT 11. 12. 2026]

Návrh a orientační odhad, ne plán ani rozhodnutí.

Váhy a parametry se primárně definují ručně v datových profilech a pravidlech; systém je během simulace nevytrénovává zpětným šířením chyby jako neuronová síť. Zátěž: potřeby a fyziologie nízká, psychika a osobnost nízká, vnímání a paměť střední až vysoká, rozhodování střední až vysoká, činnosti a simulace střední až vysoká. Největší problém není samotné rozhodování, ale množství organismů, frekvence rozhodování a rozsah vnímání.

Orientační odhad, NE měření a NE rozhodnutá hodnota: jeden organismus (30 aktivních potřeb a motivací, 20 osobnostních parametrů, 30 relevantních vzpomínek, 50 možných činností, 10 cílů na činnost) = max. 500 kombinací × ~20 operací ≈ 10 000 operací na jedno rozhodování. Na jedno vyhodnocení všech organismů: 100 = 1 mil. operací, 1 000 = 10 mil., 10 000 = 100 mil., 100 000 = 1 mld., počty operací, ne naměřené časy.

Tři úrovně simulace: L0 detailní (organismy v blízkosti hráče, plný výpočet), L1 zjednodušená (okolní oblasti, méně časté rozhodování, omezené vnímání, agregované potřeby), L2 abstraktní (vzdálené populace a ekosystémy, statistický model). Navazují na LOD a offline Δt, které jsou v dokumentaci už otevřená práce, nenahrazují je.

Optimalizace: událostní aktualizace (nepočítat vše každý snímek), hierarchie rozhodování (kategorie → činnost → cíl), filtrování kandidátů (nehodnotit neproveditelné činnosti), sdílení druhových dat, paměť s omezeným kontextem, deterministické výpočty. Výpočet stavu oddělit od rozhodování: fyziologie průběžně, psychika pomalu, paměť při událostech, rozhodování jen v intervalu nebo při významné změně, činnost běží jako samostatný proces.

Orientační cíle pro první benchmark, NE garantované limity: 100–500 detailně simulovaných jedinců, celkem 10 000 aktivních jedinců, rozhodování 1× za 1–10 s simulovaného času, vzdálené populace agregovaně, stejný seed a vstupy = stejný výsledek. Kadence 1× za 1–10 s herního času je v souladu s kadencemi M06 (rozhodování cca po sekundě).

Kontrast s ověřeným stavem: `Principy_ze_simulace.md`, tik pod 2,5 ms při 1 000 entitách, naměřeno ~0,34 ms pro sim-zver; deterministický tik 10 Hz; 0 alokací ve stabilním tiku. Odhady výše čekají na ověření měřením, až po stabilizaci základního rozhodování.

### Psychika a sociální motivace [NÁVRH K ROZHODNUTÍ z kritiky 11. 12. 2026]

Rysy M10 jen modifikují vyhodnocení, nejsou příkazy. Krádež není jeden parametr: rys + motiv + příležitost + kontext + paměť; agresivita není automaticky násilí. Žádné pevné archetypy (zloděj, lhář) a žádné nové rysy typu Kleptomania / Dishonesty / TheftTendency bez prokázání, že je nelze vyjádřit existujícími rysy a situací.

### Organismus jako autonomní rozhodovací systém [POZNÁMKA z chatu s ChatGPT 11. 12. 2026]

Janova poznámka: simulátor strukturou připomíná LLM. Podobnost vzniká přirozeně z požadavku simulovat živý organismus, ne snahou kopírovat LLM. Organismus není soubor potřeb a činností, ale autonomní rozhodovací systém, který průběžně interpretuje svůj vnitřní stav a okolní svět, kognitivní architektura agentů.

Mapování: potřeby (M03) = motivace a cíle; vnímání = vstupní kontext; paměť (M08) = kontextová a dlouhodobá paměť; psychika (M10) = osobnostní a behaviorální nastavení; preference (M07) = preference a hodnoticí kritéria; sociální vazby (M09) = model vztahů a sociální kontext; rozhodování (M06) = inference a výběr další akce; činnosti a workflow = nástroje a jejich vykonávání; výsledek činnosti = zpětná vazba z prostředí; učení a adaptace = aktualizace vnitřního modelu.

Tři společné principy: (a) rozhodování na základě kontextu, stav + okolí + paměť + osobnost + preference + vztahy, ne jen nejsilnější potřeba; (b) oddělení znalostí a vykonávání, vyhodnotit potřebu → rozhodnout činnost → provést workflow činnosti → zjistit prostředky → provést → zpracovat výsledek → aktualizovat stav, jako agent používající nástroje; (c) zpětná vazba a učení, rozdíl očekávaného a skutečného výsledku mění budoucí strategii (např. neúspěšný lov na místě → ztráta zájmu o oblast, změna trasy).

Klíčový rozdíl: LLM má naučené statistické parametry, Willage má explicitně uložené znalosti v datech, paměti a pravidlech, deterministické jádro; pravděpodobnostní generování vs. explicitní rozhodovací model. Willage nemusí být neuronová síť, přesto může vykazovat komplexní, zdánlivě inteligentní chování.

Důsledky: potřeby nejsou příkazy, ale vstupy do rozhodování; paměť není jen archiv, ale ovlivňuje budoucí interpretaci situací; psychika je dlouhodobé nastavení rozhodovacího systému; preference jsou hodnoticí kritéria; činnost je proces s podmínkami, průběhem a výsledkem; učení nemění základní biologickou definici druhu, ale individuální zkušenostní model.

Dvě vrstvy inteligence: (1) schopnost organismu, co dokáže vnímat, pochopit, zapamatovat si a vykonat; (2) strategie organismu, jak se rozhoduje, co upřednostňuje, jak řeší konflikty mezi cíli. Dva vlci mohou mít stejné schopnosti, ale zcela odlišné chování.

### První verze zůstává úzká [NÁVRH K ROZHODNUTÍ z kritiky 11. 12. 2026]

Další potřeby aktivovat po jedné, vždy s definicí nenaplnění, zdrojem růstu a uspokojení, vlastníkem stavu, dopadem na výběr akcí a aspoň jedním testovacím scénářem.

### Plán fází A–F [NÁVRH K ROZHODNUTÍ z kritiky 11. 12. 2026]

Návrh, ne plán ani rozhodnutí.

- **A**: terminologické a architektonické sjednocení (slovník, rozlišení v M03/M06, presety jako konfigurace).
- **B**: kontrakty dostupnosti prostředků a workflow.
- **C**: stabilizace minimálního rozhodování (první scénář „vlk loví jelena“).
- **D**: preference, paměť a individuální rozdíly.
- **E**: sociální a psychologická vrstva.
- **F**: presety a širší populace.

### Testovací scénáře [NÁVRH K ROZHODNUTÍ z kritiky 11. 12. 2026]

Návrh, ne plán ani rozhodnutí.

| Scénář | Co ověřuje |
|---|---|
| **První scénář: vlk loví jelena** (Jan 11. 12. 2026) | M03 + M04 + M06: hlad spustí lov vlka, jelen hledá potravu a vodu a odpočívá; smysly se vyhodnocují dohromady a rozhoduje nejsilnější podnět; jelen při ohrožení utíká (útěk kořisti je ve v1); bez sociálního kontextu (samotářský vlk) a bez hodnocení nebezpečnosti (mimo v1) |
| Dva vlci stejného druhu | M07 + M08 + M10, stejné potřeby, odlišné přípustné cíle |
| Oblíbená, ale jedovatá potrava | M03 + M07 + výživa, preference nepřebije nepřípustnost |
| Dva jedinci a rozdílné vztahy | M09 + M10 + M06, odlišná reakce na spojence a na nedůvěryhodného jedince |
| Hladová smečka | M03 + M06 + M09, spolupráce bez centrálního skriptu |
| Zraněné zvíře | M03 + M05 + M06 + health, stav těla ovlivní činnosti a volbu úkrytu |
| Workflow výroby | Resources + znalosti + objekty + materiály + práce, bez vstupů nelze zahájit |
| Dva vesničané s odlišnou osobností | M07–M10 + M06, stejná situace, rozdílný vysvětlitelný výběr |
| Jedinec s manipulativním sklonem | M10 + M09 + M06, rys mění tendence, nevyvolá automaticky manipulaci |
| Učení z následků | M08 + M07/M10, významná zkušenost změní naučenou reakci nebo rys |

### Rizika [NÁVRH K ROZHODNUTÍ z kritiky 11. 12. 2026]

Návrh, ne plán ani rozhodnutí.

Smíchání potřeby, drive a aktivity; jeden univerzální Resource systém; workflow, procedura a činnost jako synonyma; preset jako další kopie dat; rys jako automatický příkaz; aktivace příliš mnoha potřeb; předčasné číselné váhy; přímý zápis mezi moduly; genetika bez schváleného modelu.

### Co nyní nedoporučuji dělat [NÁVRH K ROZHODNUTÍ z kritiky 11. 12. 2026]

Návrh, ne plán ani rozhodnutí.

Nezavádět modul Motivace; nepřepisovat M06 bez testů; neaktivovat všechny potřeby najednou; nevytvářet univerzální sklad/prostředkový systém; nepřesouvat Resources do Organismu; nezaměňovat získávání materiálu s craftingem; nedělat z rysů automatické akce; nezavádět rysy typu Kleptomania / Dishonesty / TheftTendency; nepovažovat preset za další datovou vrstvu; neimplementovat dědičnost; neuzavírat číselné váhy před základními scénáři.

### Otevřené otázky

Sloučený seznam je níže v §8. Otevřené zůstává, jestli má být ve v1 zúžená sociální osa, nebo zůstane samotářský vlk (otázka 11).

### Jak do toho zapadají diagramy

Diagramy lovu a přehledu chování už strukturu mají: potřeba (spouštěč) → činnosti → důsledky → nové potřeby (zranění → Péče o tělo) a rozhodování → činnosti → návrat. Prostředky už jsou v diagramech doplněné (pole `prostredky` v `prechody.yaml`, 28 uzlů činností, anotace říkají „předmět (s rolí)"), diagram pak ukazuje nejen proč a co, ale i čím. Prostředky jsou propsané i do prostoru Willage. Detailní diagramy činností s tabulkou přechodů jsou workflow ve smyslu §6; diagram lovu je workflow „Lov kořisti“.

## 8. Otevřené otázky

Sloučeno s 10 otázkami z kritiky 11. 12. 2026 (označeny [K]); bez duplicit. Rozhodnutí Jana 11. 12. 2026, už není otevřené: brána k vyšším potřebám je jen měkká, přes užitek.

1. **Má se Bezpečí členit na podpotřeby?** Jedna hodnota `Safety` vs. zvlášť hrozba / úkryt / počasí / teritorium / skupina.
2. **Dostane Mysl sloty?** Hra, učení a zvědavost dnes fungují jako spouštěče bez potřeby. Má vzniknout potřeba Podněty / Hra / Učení, nebo zůstanou jen spouštěče? Které psychologické potřeby M03 mají být aktivní pro člověka v první verzi a které až později? [K]
3. **Rozmnožování jako pud?** Má vzniknout hodnota (roste časem, sytí ji páření), nebo zůstane rozmnožování jen činností z M13 bez hnací potřeby?
4. **Vzduch a vylučování: vědomě vynechat?** Na souši je nepotřebujeme; pod vodou / v kouři ano. Stačí je zatím prohlásit za mimo rozsah?
5. **Pohyb jako potřeba?** Lokomoce je v katalogu. Má zvíře v kleci „potřebu se hýbat", nebo je pohyb jen prostředek k ostatním potřebám?
6. **Ohodnocení investice:** jak má rozhodování ocenit výrobní akci (nástroj teď, výnos později), když užitková funkce zná jen okamžitý prospěch?
7. **Verze činností: náhrada, nebo alternativa?** Má lepší verze starou nahradit, nebo se přidat vedle ní jako záloha?
8. **Prostředky, jen koncepční klasifikace, nebo typované kontrakty?** [K] Mají být čtyři typy prostředků pouze koncepční klasifikací, nebo se z nich mají stát typované kontrakty v Resources/Spolecne?
9. **Kde je uložen a vykonáván stav běžícího workflow?** [K] Pro v1 rozhodl Jan 11. 12. 2026: v `BehaviorState` v M06, jako aktuální krok tabulky přechodů. Pro pozdější vnořené výrobní řetězce humanoidů zůstává otevřené, jestli vznikne samostatný systém workflow.
10. **Minimální rozdíl mezi záměrem, workflow, procedurou a akcí v implementaci?** [K] Pojmy viz slovník v §3 a §6.
11. **Sociální osa ve v1: zůstane samotářský vlk, nebo přijde zúžená sociální osa?** [K] Poslední potvrzený stav je samotářský vlk. Zúžená sociální osa je jen návrh (vnímání ostatních vlků a přítomnost ve skupině, bez lovu ve smečce, společného útěku a koheze) a čeká na rozhodnutí Jana. Pokud ji Jan přijme, navazuje otázka, jestli se SocialContact ve v1 rozvíjí sám, nebo jen přes události a kontakt.
12. **Jak se M09 zapojuje do M06?** [K] Je uveden v rozhodovacím toku, ale není v aktuálním základním seznamu závislostí M06, jak se vztahový kontext předává a zda bude M09 volitelnou závislostí?
13. **Které lidské osobnostní popisy v M10 mají být samostatné numerické rysy a které pouze interpretace kombinace skóre?** [K]
14. **Jak rozlišit naučenou preferenci, návyk a naučenou reakci v M07/M08?** [K]
15. **Presety, kde žijí, sémantika, osy, verzování?** Kde žijí (datové soubory vedle definic druhů)? Přepisuje druh preset, nebo jen doplňuje výchozí hodnoty (sémantika dědičnosti)? Stačí dvě osy, nebo přibude další (např. všežravec)? Jak verzovat, aby změna definice druhu nepoškodila již existující instance? [K, verzování]
16. **Kdy a jak bude rozhodnuta genetická korekce, která je nyní odložená?** [K]

### Šest směrů rozpracování (Jan 10. 12. 2026 večer, pořád volně a bez čísel)

1. Ke každé potřebě aspoň jedna činnost (jinak strom nemá jasný konec a nenapojí se na diagramy chování).
2. Katalog důsledků (u každé činnosti: co přináší kromě výsledku a které potřeby to zvedne).
3. Stupně činností s prostředky (u každého stupně: jaké prostředky potřebuje a v čem je lepší).
4. Kdo co má (zvěř / humanoidi / oba), řeší presety výše.
5. Jednotné názvosloví (potřeba: léčení, čistota; činnost: Ošetření, Očista).
6. Seznam otevřených otázek k rozhodnutí (viz výše).

## 9. Kdy je koncept hotový

- Každý list stromu potřeb má aspoň jednu činnost.
- Každá činnost z přehledu chování má potřebu (například Migrate, Skrývání).
- Každá činnost má aspoň jeden důsledek.
- Každá větev uvádí, pro koho platí (zvěř / humanoidi / oba).

## 10. Diagram konceptu (Mermaid)

```mermaid
flowchart TD
  classDef need fill:#dbeafe,stroke:#2563eb,color:#1e3a8a
  classDef act fill:#dcfce7,stroke:#16a34a,color:#14532d
  classDef cons fill:#ffedd5,stroke:#ea580c,color:#7c2d12
  classDef mean fill:#ede9fe,stroke:#7c3aed,color:#4c1d95
  classDef gate fill:#fef9c3,stroke:#ca8a04,color:#713f12
  classDef res fill:#f0fdf4,stroke:#16a34a,color:#14532d
  classDef env fill:#ccfbf1,stroke:#0d9488,color:#134e4a

  %% ============ STROM POTŘEB ============
  subgraph STROM["Strom potřeb, otevřený katalog, dělení končí tam, kde je činnost"]
    direction TB
    subgraph TELO["Tělo"]
      direction TB
      TELO_N["Tělo"]:::need
      HLAD["Hlad (v1)"]:::need
      ZIZEN["Žízeň (v1)"]:::need
      UNAVA["Únava (v1)"]:::need
      SPANEK["Spánek a odpočinek"]:::need
      TEPLO["Teplo a chlad (rezerva)"]:::need
      PECE["Péče o tělo (po v1)"]:::need
      OCISTA["Očista, podpotřeba<br/>čistota"]:::need
      OSETRENI["Ošetření, podpotřeba<br/>léčení"]:::need
      TELO_N --> HLAD
      TELO_N --> ZIZEN
      TELO_N --> UNAVA
      TELO_N --> TEPLO
      TELO_N --> PECE
      UNAVA --> SPANEK
      PECE --> OCISTA
      PECE --> OSETRENI
    end
    subgraph BEZPECI["Bezpečí"]
      direction TB
      BEZPECI_N["Bezpečí (v1)"]:::need
      HROZBA["Hrozba"]:::need
      UTEK["Útěk"]:::act
      SKRYVANI["Skrývání"]:::act
      BOJ["Boj"]:::act
      UKRYT["Úkryt"]:::need
      POCASI["Počasí"]:::need
      TERITORIUM["Teritorium"]:::need
      SKUP_BEZPECI["Skupinové bezpečí"]:::need
      BEZPECI_BUD["Rozpad na zdroje ohrožení<br/>= budoucí rozšíření;<br/>M03 má jednu hodnotu Safety"]:::gate
      BEZPECI_N --> HROZBA
      BEZPECI_N --> UKRYT
      BEZPECI_N --> POCASI
      BEZPECI_N --> TERITORIUM
      BEZPECI_N --> SKUP_BEZPECI
      BEZPECI_N -.-> BEZPECI_BUD
      HROZBA --> UTEK
      HROZBA --> SKRYVANI
      HROZBA --> BOJ
    end
    subgraph SPOL["Společnost"]
      direction TB
      SPOL_N["Společnost"]:::need
      SOC["Sociální kontakt<br/>(M03; v1 = samotářský vlk,<br/>zúžená osa jen návrh)"]:::need
      VZTAHY["Vztahy"]:::need
      ROZM["Rozmnožování (M13)"]:::need
      SPOL_N --> SOC
      SPOL_N --> VZTAHY
      SPOL_N --> ROZM
    end
    subgraph MYSL["Mysl (otevřeno: sloty, nebo jen spouštěče?)"]
      direction TB
      MYSL_N["Mysl"]:::need
      UCENI["Učení"]:::need
      HRA["Hra"]:::need
      ZVEDAVOST["Zvědavost"]:::need
      STIMULY["Stimuly"]:::need
      MYSL_N --> UCENI
      MYSL_N --> HRA
      MYSL_N --> ZVEDAVOST
      MYSL_N --> STIMULY
    end
    subgraph RUST["Růst"]
      direction TB
      RUST_N["Růst"]:::need
      TVORIVOST["Tvořivost"]:::need
      PRACE_P["Práce jako potřeba<br/>naplnění prací"]:::need
      ZLEPSOVANI["Zlepšování prostředků"]:::need
      RUST_N --> TVORIVOST
      RUST_N --> PRACE_P
      RUST_N --> ZLEPSOVANI
    end
  end

  %% ============ PROSTŘEDKY ============
  subgraph PROSTREDKY["Prostředky, co činnost potřebuje"]
    direction TB
    ZNAL["Znalost<br/>vydrží a roste učením"]:::mean
    PREDMET["Předmět<br/>role: koná / chrání"]:::mean
    MATERIAL["Materiál<br/>spotřebuje se"]:::mean
    PRACE_M["Práce jako prostředek<br/>čas a úsilí"]:::mean
  end

  %% ============ PROSTŘEDÍ ============
  subgraph PROSTREDI["Prostředí, podmínky a zdroje činnosti (NE pátý prostředek)"]
    direction TB
    MISTO["Místo<br/>nora, teritorium, bezpečná trasa"]:::env
    PROSTOR["Prostor a dostupnost<br/>dosažitelnost z pozice"]:::env
    SOC_KONTEXT["Sociální kontext<br/>přítomnost skupiny"]:::env
  end

  %% ============ MECHANISMUS ============
  subgraph MECH["Mechanismus, koloběh"]
    direction TB
    POT["Potřeba"]:::need
    INSTR["Instrumentální podpotřeby<br/>znalost, předmět, bezpečí, spolupráce"]:::need
    PLAN["Plán: nejdřív oštěp, pak lov"]:::act
    CIN["Činnost"]:::act
    VYS["Výsledek<br/>potřeba sycena"]:::res
    DUS["Důsledky"]:::cons
    NP["Nové potřeby"]:::need
    DOST["Změna dostupnosti<br/>možností"]:::need
    UZITEK["Změna užitku<br/>vyšších činností"]:::need
    ZRAN["Zranění z boje"]:::cons
    ZBROJ["Potřeba zbroje"]:::need
    POT --> INSTR
    INSTR --> PLAN
    PLAN --> CIN
    POT --> CIN
    CIN --> VYS
    CIN --> DUS
    DUS --> NP
    NP --> POT
    VYS --> DOST
    DOST --> UZITEK
    UZITEK --> POT
    DUS --> ZRAN
    ZRAN --> PECE
    ZRAN --> ZBROJ
    ZBROJ --> POT
  end

  %% ============ STUPNĚ ČINNOSTÍ ============
  subgraph STUPNE["Stupně činností, příklady"]
    direction TB
    subgraph SPANEK_S["Spánek"]
      direction LR
      KROVI["Křoví<br/>nic nestojí, nic nedá"]:::act
      NORA["Nora<br/>stojí práci, dá bezpečí a teplo"]:::act
      HNIZDO["Hnízdo<br/>další stupeň"]:::act
      KROVI --> NORA --> HNIZDO
    end
    subgraph OBLECENI_S["Oblečení"]
      direction LR
      OB1["Teplo a ochrana"]:::act
      OB2["Lepší oblečení<br/>komfort, výdrž"]:::act
      OB3["Hezčí oblečení<br/>estetika, status"]:::act
      OB1 --> OB2 --> OB3
    end
    subgraph LECENI_S["Léčení"]
      direction LR
      LE1["Provizorní obvaz"]:::act
      LE2["Bylinky"]:::act
      LE3["Mastičky"]:::act
      LE4["Kouzla"]:::act
      LE1 --> LE2 --> LE3 --> LE4
    end
    subgraph LOV_S["Lov"]
      direction LR
      LO1["Lov zuby"]:::act
      LO2["Lov oštěpem"]:::act
      LO3["Lov lukem"]:::act
      LO1 --> LO2 --> LO3
    end
  end

  %% ============ STAVY ČINNOSTÍ ============
  subgraph STAVY["Stavy činnosti, tři různé stavy"]
    direction LR
    ST_DOST["Dostupná<br/>činnost existuje"]:::act
    ST_PROV["Proveditelná<br/>prostředky a podmínky splněny"]:::act
    ST_VYH["Aktuálně výhodná<br/>nejvyšší užitek"]:::act
    ST_DOST --> ST_PROV --> ST_VYH
  end

  %% ============ BRÁNY A CENA ============
  subgraph BRANY["Brány a cena, rozhodnutí Jana 11. 12. 2026"]
    direction TB
    GATE1["Měkká brána: jen užitek<br/>žádná tvrdá brána"]:::gate
    GATE2["Cena = čas + únava<br/>+ spotřebovaný materiál"]:::gate
    GATE3["Budoucí hodnota →<br/>plánovací vrstva (humanoidi)"]:::gate
    GATE4["Učení a práce: jasná cena<br/>jinak zacyklení"]:::gate
  end

  LEGENDA["Legenda: modrá = potřeba, zelená = činnost, oranžová = důsledek, fialová = prostředek, tyrkysová = prostředí, žlutá = brána / cena"]:::gate

  %% ============ HRANY MEZI ČÁSTMI ============
  TELO_N --> POT
  BEZPECI_N --> POT
  SPOL_N --> POT
  MYSL_N --> POT
  RUST_N --> POT
  ZNAL --> CIN
  PREDMET --> CIN
  MATERIAL --> CIN
  PRACE_M --> CIN
  MISTO --> CIN
  PROSTOR --> CIN
  SOC_KONTEXT --> CIN
  CIN -.-> ST_DOST
  PRACE_P -. "stejné slovo, jiný význam" .-> PRACE_M
  CIN -.-> KROVI
  CIN -.-> OB1
  CIN -.-> LE1
  CIN -.-> LO1
  GATE2 -.-> CIN
  GATE1 -.-> UZITEK
  GATE4 -.-> CIN
```
