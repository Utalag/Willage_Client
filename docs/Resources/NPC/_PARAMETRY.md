# Skupina: NPC

Stav: **návrh schématu**. Obecné, detaily doplnit později. **Víc parametrů, než se nakonec ve hře použije, je záměr.** V kódu vesničané ještě nejsou.

NPC **není taxon**. Taxonomický druh (člověk) patří do [Živočichové](../Zivocichove/_PARAMETRY.md); zde je herní role (`Role = npc`), život, práce a vztah k hráči.

Skupina **dědí** [kvalitu](../Spolecne/Kvalita_PARAMETRY.md): výchozí výsledek práce je z poměru dovedností a nářadí; volitelná minihra ho může zvednout nad default, nástroj zastropuje.

Dědí také blok [živá bytost](../Spolecne/ZivaBytost_PARAMETRY.md): hlad, další potřeby, povaha, vlohy, zručnost, statečnost, vlastnosti. Potřeby níže **nejsou druhý seznam** — berou se z toho bloku; zde je jen, jak je vesničan řeší.

Hra stojí na **budování a craftingu** (proto seznamy zvířat, rostlin a surovin). Svět se má chovat **uvěřitelně**, ale **nejde o simulátor vesnice** — jen lehká verze.

Inspirace podle Jana (lehce, bez citace zdroje): Daniel Vávra (Kingdom Come) — NPC řeší potřeby (třeba hlad) i podle toho, kolik mají peněz: když nemají, šetří a jdou si spíš něco nasbírat, než aby kupovali drahé jídlo. Tady z toho bereme jen tenhle smysl, ne hloubku simulátoru.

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
| `Druh` | vazba | — | člověk v [Živočichové](../Zivocichove/_PARAMETRY.md) | Taxon, ke kterému se role váže. |
| Potřeby | viz [živá bytost](../Spolecne/ZivaBytost_PARAMETRY.md) | — | `Hlad` + další (spánek, …) | Stav potřeb; stupnice doplnit později. |
| `PrioritaPotreb` | seznam / pořadí | — | návrh: spánek, hlad, práce, … | Čemu dá přednost, když se potřeby bijí. Přesné pořadí doplnit později. |
| `ZpusobyUspokojeni` | seznam | — | zásoby, sběr/lov, nákup, práce | Jak potřebu řeší — viz níže. |
| `Povolani` | vazba / text | — | — | Povolání = [dovednosti](../Postava/Dovednosti_PARAMETRY.md), které ovládá (specializace). |
| `Dovednosti` | seznam | — | úroveň z bodů / typ povolání | Stejný model jako u postavy; detaily fondu u NPC doplnit později. |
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

Potřeby bere z [živé bytosti](../Spolecne/ZivaBytost_PARAMETRY.md) (`Hlad` a zástup dalších: žízeň, spánek, únava, …). Tady se řeší **jak** a **v jakém pořadí**.

Způsoby (návrh, může jich použít víc, podle situace a peněz):

1. **Vlastní zásoby** — sní, co má doma nebo v inventáři (produkty rostlin, maso, voda).
2. **Sběr / lov** — bere z reálných [Rostlin](../Rostliny/_PARAMETRY.md) a [Živočichů](../Zivocichove/_PARAMETRY.md) ve světě (ne z abstraktního „jídla“ mimo ty seznamy).
3. **Nákup** — podle [ceny](../Obchod/_PARAMETRY.md) a toho, kolik má `Penize`. Když nemá (nebo je zboží drahé), **šetří** a spíš jde nasbírat / ulovit, než aby kupoval drahé jídlo.
4. **Práce / výroba** — vydělá (mzda, prodej výrobku) nebo si věc vyrobí sám, pokud má dovednost a nářadí.

Který způsob zvolí, vyplývá z priority potřeb, peněz, dostupnosti zásob a toho, co je ve světě k dispozici. Přesná pravidla doplnit později.

## Domov, rodina a denní rozvrh

Vesničané se pohybují a žijí **v rodinách kolem určitých NPC** (hlava domácnosti je jen pracovní označení, ne rozhodnutí o hierarchii). `Domov` je budova, v níž figurují jako [obyvatelé](../Budovy/_PARAMETRY.md). Rodina může sdílet zásoby a střechu; zda i pokladnu, je otázka.

`Rozvrh` je lehký denní rámec (ráno práce nebo pecovat o potřebu, jídlo, trh, spánek) — ne minutová simulace. Má svět udělat čitelným, ne ho mikromanageovat.

## Povolání a role na trhu

**Povolání = dovednosti.** Vesničan má (typicky úzkou) specializaci stejně jako postava: řemeslo, sběr, chov, stavba, … Výsledek práce řídí stejný vzorec dovednost × nářadí, strop nástroje platí. Tím vzniká smysl trhu: kdo něco neumí, koupí výrobek nebo službu.

**Vzdělávání vesničanů** (t1174): základní NPC se musí dovzdělávat, nestačí jednou nastavené povolání. Hráč je může **učit sám**, nebo je **poslat do učení** k jinému hráči (multiplayer, pokud bude) či k NPC — za **úplatu nebo směnu** ([Obchod](../Obchod/_PARAMETRY.md)). Strop učitele − 5 platí. Po dobu učení jinde je vesničan typicky **nepřítomný** (nedělá práci doma, nespí ve svém `Domov`). To není totéž co odchod z vesnice — viz níže. Detaily nepřítomnosti při učení jsou otevřené.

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

- ← [Živá bytost](../Spolecne/ZivaBytost_PARAMETRY.md): hlad a další potřeby, povaha, vlohy, zručnost, statečnost, vlastnosti; dlouho neuspokojené potřeby a povaha vstupují do odchodu.
- → [Budovy](../Budovy/_PARAMETRY.md): `Domov` a pracoviště (obyvatelé); při odchodu z `Obyvatele` zmizí.
- → [Rodina](#domov-rodina-a-denní-rozvrh): skupina vesničanů kolem určitých NPC.
- ← [Rostliny](../Rostliny/_PARAMETRY.md) / [produkty](../Rostliny/Produkty/_PARAMETRY.md), [Zivocichove](../Zivocichove/_PARAMETRY.md): sběr, lov, jídlo a suroviny — jen z těchto seznamů.
- ← [Suroviny](../Suroviny/_PARAMETRY.md): voda a nerosty, které zpracovává.
- → [Dovednosti](../Postava/Dovednosti_PARAMETRY.md), [Nářadí](../Naradi/_PARAMETRY.md): povolání a kvalita práce; [učení](../Postava/Dovednosti_PARAMETRY.md#učení) (strop = učitel − 5; způsoby t1174).
- → [Obchod](../Obchod/_PARAMETRY.md): nákup, prodej, služby; učení jako obchodovatelná služba (úplata nebo směna, i mezi hráči).
- → [Postava](../Postava/_PARAMETRY.md): zadávání práce, obchod, později delegace přes [speciální NPC](SpecialniNPC_PARAMETRY.md).
- → [Zivocichove](../Zivocichove/_PARAMETRY.md): druh, ke kterému se role váže.

## Příklad (návrh, ne rozhodnutí)

Dřevorubec bydlí s rodinou v malém domě, má sekeru průměrné kvality a dovednost kácení. Když má hlad a málo peněz, nesáhne po drahém mase na trhu — vezme, co je ve spíži, nebo nasbírá plody. Přebytečné dřevo prodá. Správce chléva, až ho hráč získá, k téhle rodině typicky nepatří — to je jiný okruh, viz [SpecialniNPC](SpecialniNPC_PARAMETRY.md).

## Otevřené otázky

1. **Částečně rozhodnuto (t1170):** vesničané mají lehký vlastní život (potřeby, rodina, rozvrh, trh), ne čistě pracovní sílu a ne plný simulátor. Otevřené: jak hluboko to sahá (nálada, návštěvy, zvyky).
2. Jak se přidělují práce — ručně hráčem, automaticky podle budov, nebo delegací na [speciální NPC](SpecialniNPC_PARAMETRY.md)?
3. Sdílí rodina jednu pokladnu a zásoby, nebo má každý svoje?
4. Mají běžní vesničané stejný fond bodů dovedností jako postava, nebo jen typ povolání s úrovní?
5. Je `Rozvrh` vázaný na herní den / počasí, nebo stačí hrubé stavy (pracuje / jí / spí)?
6. Učení vesničanů: doba, cena a body z fondu — viz otevřené u [Učení](../Postava/Dovednosti_PARAMETRY.md#učení).
7. Co vesničan během učení **jinde** dělá (jen mizí, nebo u učitele i žije / pracuje)? Je **záruka návratu** (zejména u jiného hráče)?
8. Je hra **multiplayer**, aby šlo vesničany posílat k jiným hráčům, nebo je to jen výhled?
9. **Odchod (t1175):** jak složit práh z víc podmínek a jak hráče včas varovat? (čísla později)
10. Odchází s ním vždycky **rodina**, nebo jen někdy? Co přesně z majetku si odnese a co zůstane v domě?
11. Za jakých podmínek se může **vrátit**? Jak přicházejí **noví** NPC (sami, po nabídce, do prázdného domu, …)?
12. Jak rozeznat dočasnou nepřítomnost (učení jinde) od trvalého odchodu?
