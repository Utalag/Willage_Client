# Skupina: NPC

Stav: **návrh schématu**. Obecné, detaily doplnit později. **Víc parametrů, než se nakonec ve hře použije, je záměr.** V kódu vesničané ještě nejsou.

NPC **není taxon**. Taxonomický druh patří do [Živočichové](../Zivocichove/_PARAMETRY.md); herní **definice rasy / druhu** je v [Rasy](../Postava/Rasy_PARAMETRY.md). Popisuje se **stejnými moduly** jako postava (humanoidní skladba, [Popis tvora](../Spolecne/Tvor_PARAMETRY.md), [Moduly](../Spolecne/Moduly_PARAMETRY.md)), typicky s víc moduly než jednoduchá hrozba, včetně povolání a obvykle přesvědčení; neochočuje se. Zde je herní role (`Role = npc`), život, práce a vztah k hráči. Vesničan může být i **jiné rasy než člověk**.

Skupina **dědí** [kvalitu](../Spolecne/Kvalita_PARAMETRY.md): výchozí výsledek práce je z poměru dovedností a nářadí; volitelná minihra ho může zvednout nad default, nástroj zastropuje.

Dědí také blok [živá bytost](../Spolecne/ZivaBytost_PARAMETRY.md): hlad, další potřeby, povaha, vlohy, zručnost, statečnost, vlastnosti. Potřeby níže **nejsou druhý seznam** — berou se z toho bloku; zde je jen, jak je vesničan řeší. Skládání simulace (moduly a konfigurace, profil vesničana / speciálního NPC) je v [Modulech](../Spolecne/Moduly_PARAMETRY.md) (Jan 2026-12-03).

Hra stojí na **budování a craftingu** (proto seznamy zvířat, rostlin a surovin). Svět se má chovat **uvěřitelně**, ale **nejde o simulátor vesnice** — jen lehká verze.

Inspirace podle Jana, lehce: [39](../ZDROJE.md) — NPC řeší potřeby i podle peněz (když nemají, šetří a spíš nasbírají, než aby kupovali drahé jídlo). **Počet NPC ve vesnici zůstává malý**, takže u nich může být **hlubší simulace** a zmírní se problém pathfindingu (t1179). Pořád to není nutně plný simulátor; možné rozšíření je níže.

NPC **nejsou trvalou součástí vesnice**: za určitých podmínek mohou odejít. Platí pro vesničany i [speciální NPC](SpecialniNPC_PARAMETRY.md) (t1175). Protějškem odchodu je příchod nových.

Dva okruhy:

- **Běžní vesničané** — tento soubor: rodiny, potřeby, práce, trh.
- **Speciální NPC** — [SpecialniNPC](SpecialniNPC_PARAMETRY.md): hráč je nalézá nebo získává; ze začátku suplují některé dovednosti a trochu obchodují, později na ně lze delegovat část chodu vesnice.

## Parametry instance (návrh)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Id` | string | — | snake_case | Konkrétní vesničan nebo typ. |
| `Nazev` | string | — | — | Jméno nebo typ. |
| `TypNpc` | enum | — | `vesnican`, `specialni` | Běžný obyvatel, nebo [speciální NPC](SpecialniNPC_PARAMETRY.md). |
| `Rasa` | vazba | — | viz [Rasy](../Postava/Rasy_PARAMETRY.md) | Definice rasy / druhu (ne jen člověk). Instance je tenhle vesničan, ne ta definice. |
| `Druh` | vazba? | — | volitelně taxon v [Živočichové](../Zivocichove/_PARAMETRY.md) | Taxon, pokud dává smysl; typicky přes definici rasy. |
| Potřeby | viz [živá bytost](../Spolecne/ZivaBytost_PARAMETRY.md) | 0–100 | hlad, žízeň, únava, stres, štěstí (volitelně frustrace, stud) | Základní stavy; stupnice ve sdíleném bloku [39](../ZDROJE.md). |
| `PrioritaPotreb` | pořadí skupin | — | viz níže (t1178) | Čemu dá přednost, když se potřeby bijí. |
| `ZpusobyUspokojeni` | seznam | — | zásoby, sběr/lov, nákup, práce | Jak potřebu řeší — viz níže. |
| `Povolani` | vazba / seznam | — | [Povolání](../Postava/Povolani_PARAMETRY.md) | Willageovské povolání (ne kopie z DrD). Úroveň NPC otevírá učení některých povolání, stejně jako u postavy. |
| `Presvedceni` | int / pásmo | — | **−100 … +100** | Modul přesvědčení (osa dobro / zlo, pět pásem). Hranice **prozatím schválené** (t1216). Viz [Popis tvora](../Spolecne/Tvor_PARAMETRY.md#přesvědčení). |
| Atributy | viz [Atributy](../Postava/Atributy_PARAMETRY.md) | — | právě pět; stupeň + bonus | Stejné složení jako u postavy. Ostatní hodnoty se dopočítávají z atributů a tabulek. |
| `Dovednosti` | seznam | — | úroveň z bodů příslušného atributu | Doplňkově nad rámec povolání. Stejný princip fondů jako u [postavy](../Postava/Atributy_PARAMETRY.md) (dočasné pravidlo, 3. 12. 2026). |
| `Uroven` | int? | — | od 1 | Úroveň NPC (obdoba `UrovenPostavy`). **Zatím 1 : 1** s životaschopností. Získává se **zkušenostmi za všemožné činnosti** (nejen boj). Při vzestupu se fond přepočítá **stejným pravidlem** jako u postavy a body se rozdělují podle `PlanRozvoje` (P15). Vstup do fondů a k povoláním. |
| `PlanRozvoje` | profil / plán | — | definovaný plán + **zaměření** | Při vzestupu se body z **téhož fondu** (stejné pravidlo jako u postavy) rozdělují podle tohoto plánu, ne denním `Rozvrh`. Hráč plán ovlivní jen volbou **zaměření**, ne konkrétními body; plán pak body podle zaměření rozdělí. Seznam zaměření a přesné pravidlo rozdělení později. |
| `Naradi` | vazba | — | typ + kvalita | Čím pracuje; stropuje výsledek. |
| `Penize` | číslo? | měna? | — | Hotovost. Jednotka měny je otázka u [Obchodu](../Obchod/_PARAMETRY.md). |
| `Majetek` / `Zasoby` | seznam / vazba | — | jídlo, suroviny, nástroje | Vlastní zásoby a věci, případně podíl rodiny. |
| `Domov` | vazba | — | [Budovy](../Budovy/_PARAMETRY.md) `.Obyvatele` | Kde bydlí. |
| `Rodina` | vazba / skupina | — | další NPC | Žije a pohybuje se v rodině kolem určitých NPC. |
| `Rozvrh` | seznam úseků | — | den / období | Orientační denní chod (práce, jídlo, spánek, trh). |
| `VeVzdelavani` | ano / ne | — | ne | Jestli je zrovna v učení (u hráče, nebo poslaný jinam). |
| `MistoUceni` | vazba / text | — | vlastní hráč, jiný hráč, NPC | Kam byl k učení poslán. Viz [Učení](../Postava/Dovednosti_PARAMETRY.md#učení). |
| `RoleNaTrhu` | enum / text | — | prodává, kupuje, služba | Jak se účastní [Obchodu](../Obchod/_PARAMETRY.md). |
| Inventář | seznam | — | ? | Zda nese věci u sebe, nebo jen v domě / zásobách. |

## Potřeby a způsoby uspokojení

Potřeby a rysy bere z [živé bytosti](../Spolecne/ZivaBytost_PARAMETRY.md) (stupnice 0–100). Tady je **pořadí priorit** a **jak** je vesničan řeší (t1178, [39](../ZDROJE.md)). Číselné prahy „kritický“ / „pod práh“ doplnit později.

### Pořadí priorit

1. **Akutní přežití.** Kritická žízeň: voda **zdarma** ze studny / potoka (surovina `voda`, ne drahý nákup). Kritický hlad: nejdřív **levné / vlastní / nasbírané** jídlo, drahá hospoda až nakonec.
2. **Bezpečí a spánek.** Vysoká únava, nízké zdraví — hledá úkryt, domov, spánek. Až když ho přežití netlačí tak ostře.
3. **Práce a obživa.** Když klesnou peníze nebo zásoby pod práh, mají práce, sběr a výroba **přednost před zbytnými výdaji**.
4. **Sociální a psychické potřeby** (stres, zábava, hygiena) — až po pokrytí přežití.

### Způsoby uspokojení

Návrh, může jich použít víc, podle situace, priority a peněz:

1. **Vlastní zásoby** — sní, co má doma nebo v inventáři (produkty rostlin, maso, voda).
2. **Sběr / lov** — bere z reálných [Rostlin](../Rostliny/_PARAMETRY.md) a [Živočichů](../Zivocichove/_PARAMETRY.md) ve světě (ne z abstraktního „jídla“ mimo ty seznamy).
3. **Nákup** — podle [ceny](../Obchod/_PARAMETRY.md) a `Penize`. Drahé jídlo (hospoda) až když nestačí levnější cesty.
4. **Práce / výroba** — vydělá (mzda, prodej výrobku) nebo si věc vyrobí sám, pokud má dovednost a nářadí.

### Možná rozšíření / hlubší simulace

**Počet NPC ve vesnici zůstává malý**, proto u nich může jít simulace hlouběji (t1179). Obecně, bez rozpracování teď:

- paměť
- drby
- vztahy
- kronika
- trávicí smyčka

Není to povinná součást prvního schématu.

K dialogům, paměti a vztahům jako textové vrstvě viz [poznámky k AI](../AI/AI_NPC_POZNAMKY.md) (zkouška 2026-12-04, t1229–t1240).

## Domov, rodina a denní rozvrh

Vesničané se pohybují a žijí **v rodinách kolem určitých NPC** (hlava domácnosti je jen pracovní označení, ne rozhodnutí o hierarchii). `Domov` je budova, v níž figurují jako [obyvatelé](../Budovy/_PARAMETRY.md). Rodina může sdílet zásoby a střechu; zda i pokladnu, je otázka.

`Rozvrh` je lehký denní rámec (ráno práce nebo pecovat o potřebu, jídlo, trh, spánek) — ne minutová simulace. Má svět udělat čitelným, ne ho mikromanageovat.

## Povolání, dovednosti a role na trhu

NPC stojí na **podobném principu** jako [postava](../Postava/_PARAMETRY.md) (Jan, 3. 12. 2026; [principy](../Principy/Postava_PRINCIPY.md#p5--npc-stojí-na-stejném-principu)). Odkazuje na [definici rasy](../Postava/Rasy_PARAMETRY.md) (i jinou než člověk), má pět atributů (stupeň + bonus), úroveň, smí se učit některá [povolání](../Postava/Povolani_PARAMETRY.md) (willageovská, ne kopie z DrD) a **dovednosti navíc**, z fondů po atributech. Specializace je typicky úzká. Výsledek práce řídí stejný vzorec dovednost × nářadí, strop nástroje platí. Bez dovednosti činnost jde hůř, ne je nemožná. Tím vzniká smysl trhu: kdo něco neumí, koupí výrobek nebo službu.

**Vzdělávání vesničanů** (t1174): základní NPC se musí dovzdělávat, nestačí jednou nastavené povolání. Pravidlo učení se nemění — viz [Učení](../Postava/Dovednosti_PARAMETRY.md#učení): hráč je může **učit sám**, nebo je **poslat do učení** k jinému hráči či NPC za **úplatu nebo směnu**. Strop učitele − 5 platí. Po dobu učení jinde je vesničan typicky **nepřítomný** (nedělá práci doma, nespí ve svém `Domov`). To není totéž co odchod z vesnice — viz níže. Detaily nepřítomnosti při učení jsou otevřené.

Na trhu může prodávat přebytky, kupovat, co mu chybí, nebo nabízet práci. Vazba na [Obchod](../Obchod/_PARAMETRY.md).


## Příchod a odchod (t1175)

NPC může vesnici **opustit**. Není součástí osady natrvalo. Čísla (prah, doby, šance) sem nedávám, jen obecné parametry.

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Spokojenost` | stupeň? | — | — | Jak se mu ve vesnici žije. Stupnice doplnit později. |
| `Vernost` | stupeň? | — | — | Nakolik drží s vesnicí / hráčem. U speciálních viz i [SpecialniNPC](SpecialniNPC_PARAMETRY.md). |
| `PodminkyOdchodu` | seznam | — | příklady níže | Co ho tlačí k odchodu. Může se skládat víc důvodů. |
| `PrahOdchodu` | práh | — | bez čísla | Kdy už podmínky stačí k tomu, aby odešel. Konkrétní hodnotu doplnit později. |
| `VarovaniPredOdchodem` | ano / signál | — | — | Hráč má šanci poznat, že se odchod blíží (nespokojenost, řeči, sbalené věci, …). Forma je otevřená. |
| `CoSiOdnasi` | seznam | — | majetek, dovednosti, … | Co odejde s ním a co ve vesnici zůstane. |
| `RodinaOdchazi` | pravidlo | — | s ním / zůstane / podle situace | Jestli odchází celá rodina, nebo jen on. |
| `Navrat` | ano / ne / podmíněně | — | — | Zda se může později vrátit, a za jakých okolností. |
| `PrichodNovych` | pravidlo / zdroj | — | protějšek odchodu | Jak do vesnice přicházejí noví NPC (návštěva, přistěhování, najmutí, …). |

Příklady podmínek odchodu (ne úplný seznam, bez prahů):

- dlouho **neuspokojené potřeby** ([živá bytost](../Spolecne/ZivaBytost_PARAMETRY.md): hlad a další; může hrát i povaha);
- **chudoba** (málo peněz, prázdné zásoby);
- **špatné bydlení** (kvalita, kapacita, stav [budovy](../Budovy/_PARAMETRY.md), kde je obyvatel);
- **nedostatek práce**;
- **vztahy** (v rodině, k hráči, k ostatním);
- **nebezpečí** (hrozba, strach, statečnost);
- **lepší nabídka jinde** (jiná vesnice, jiný hráč, práce venku).

Po odchodu přestane být v `Obyvatele` svého `Domov`. Dovednosti si typicky odnáší s sebou (jsou jeho). Co z majetku a zda s ním jde rodina, je otevřené. Odchod není totéž co dočasná nepřítomnost v učení.

Protějšek: vesnice může **přijímat nové** NPC. Jak přesně přicházejí, je otevřené — jen místo v schématu, aby odchod nezůstal bez protiváhy.

## Vazby

- ← [Moduly](../Spolecne/Moduly_PARAMETRY.md): profil vesničana / speciálního NPC (humanoidní skladba).
- ← [Popis tvora](../Spolecne/Tvor_PARAMETRY.md): stejné schéma jako postava, typicky včetně povolání a přesvědčení; modul ochočení se nepřipojuje.
- ← [Rasy](../Postava/Rasy_PARAMETRY.md): definice rasy / druhu (anatomie, rozsahy, sada komponent); NPC je instance, může být i jiné rasy než člověk.
- ← [Živá bytost](../Spolecne/ZivaBytost_PARAMETRY.md): stavy 0–100, rysy povahy, vlohy, zručnost, statečnost, vlastnosti; dlouho neuspokojené potřeby a povaha vstupují do odchodu.
- ← [Moduly](../Spolecne/Moduly_PARAMETRY.md): profil vesničana / speciálního NPC (jádro + hlubší konfigurace, paměť jako rozšíření).
- → [Budovy](../Budovy/_PARAMETRY.md): `Domov` a pracoviště (obyvatelé); při odchodu z `Obyvatele` zmizí.
- → [Rodina](#domov-rodina-a-denní-rozvrh): skupina vesničanů kolem určitých NPC.
- ← [Rostliny](../Rostliny/_PARAMETRY.md) / [produkty](../Rostliny/Produkty/_PARAMETRY.md), [Zivocichove](../Zivocichove/_PARAMETRY.md): sběr, lov, jídlo a suroviny — jen z těchto seznamů.
- ← [Suroviny](../Suroviny/_PARAMETRY.md): voda a nerosty, které zpracovává.
- → [Povolání](../Postava/Povolani_PARAMETRY.md), [Dovednosti](../Postava/Dovednosti_PARAMETRY.md), [Atributy](../Postava/Atributy_PARAMETRY.md), [Nářadí](../Naradi/_PARAMETRY.md): stejný princip jako u postavy (povolání + dovednosti z fondů po atributech, kvalita práce); při vzestupu **stejné fondy** jako u postavy, body podle `PlanRozvoje` (zaměření, P15); [učení](../Postava/Dovednosti_PARAMETRY.md#učení) (strop = učitel − 5; způsoby t1174).
- → [Obchod](../Obchod/_PARAMETRY.md): nákup, prodej, služby; učení jako obchodovatelná služba (úplata nebo směna, i mezi hráči).
- → [Postava](../Postava/_PARAMETRY.md): zadávání práce, obchod, později delegace přes [speciální NPC](SpecialniNPC_PARAMETRY.md).
- → [Zivocichove](../Zivocichove/_PARAMETRY.md): druh, ke kterému se role váže.

## Příklad (návrh, ne rozhodnutí)

Dřevorubec bydlí s rodinou v malém domě, má sekeru průměrné kvality a dovednost kácení. Když má hlad a málo peněz, nesáhne po drahém mase na trhu — vezme, co je ve spíži, nebo nasbírá plody. Přebytečné dřevo prodá. Správce chléva, až ho hráč získá, k téhle rodině typicky nepatří — to je jiný okruh, viz [SpecialniNPC](SpecialniNPC_PARAMETRY.md).

## Otevřené otázky

1. **Částečně rozhodnuto (t1170 / t1178 / t1179):** vesničané mají vlastní život (potřeby se stupnicí a pořadím priorit, rodina, rozvrh, trh). Počet NPC je malý, hlubší simulace je možná (paměť, drby, vztahy, kronika, … — zatím jen jako rozšíření). Otevřené: které rozšíření přijde a jak hluboko.
2. Jak se přidělují práce — ručně hráčem, automaticky podle budov, nebo delegací na [speciální NPC](SpecialniNPC_PARAMETRY.md)?
3. Sdílí rodina jednu pokladnu a zásoby, nebo má každý svoje?
4. **Rozhodnuto (3. 12. 2026 / t1213, t1216, t1217):** NPC mají **podobný princip** jako postava (rasa / druh, úroveň ze **zkušeností za všemožné činnosti**, povolání, dovednosti z fondů po atributech, stupeň a bonus). Při vzestupu platí **stejné fondy** jako u hráčovy postavy. Body se rozdělují podle **plánu rozvoje**; hráč plán ovlivní jen volbou **zaměření**, ne konkrétními body. Otevřené: seznam zaměření a přesné pravidlo rozdělení v rámci zaměření.
5. Je `Rozvrh` vázaný na herní den / počasí, nebo stačí hrubé stavy (pracuje / jí / spí)?
6. Učení vesničanů: doba, cena a body z fondu — viz otevřené u [Učení](../Postava/Dovednosti_PARAMETRY.md#učení).
7. Co vesničan během učení **jinde** dělá (jen mizí, nebo u učitele i žije / pracuje)? Je **záruka návratu** (zejména u jiného hráče)?
8. **Odchod (t1175):** jak složit práh z víc podmínek a jak hráče včas varovat? (čísla později)
9. Odchází s ním vždycky **rodina**, nebo jen někdy? Co přesně z majetku si odnese a co zůstane v domě?
10. Za jakých podmínek se může **vrátit**? Jak přicházejí **noví** NPC (sami, po nabídce, do prázdného domu, …)?
11. Jak rozeznat dočasnou nepřítomnost (učení jinde) od trvalého odchodu?
12. **Výkon:** pathfinding mnoha NPC po mapě (sběr, učení, obchod) může být problém. Malý počet vesničanů to zmírňuje — stačí to, nebo je potřeba zjednodušit pohyb (teleport mezi činnostmi, hrubší cesty, …)?
13. Význam krajů stupnice 0–100 a číselné prahy (kritická žízeň / hlad, práh peněz a zásob) — viz [živá bytost](../Spolecne/ZivaBytost_PARAMETRY.md).
14. Které rasy budou u vesničanů běžné a které spíš u [speciálních NPC](SpecialniNPC_PARAMETRY.md)? Viz [Rasy](../Postava/Rasy_PARAMETRY.md).
