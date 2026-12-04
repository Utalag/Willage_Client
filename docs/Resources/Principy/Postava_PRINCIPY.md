# Principy postavy (návrh)

Stav: **zápis rozhodnutí** Jana z 3. 12. 2026, plus otevřené detaily. Není to implementace ani katalog čísel.

Tento soubor drží pohromadě, jak ve Willage funguje **postava**: úroveň, povolání, dovednosti, fondy bodů, učení, **rasy / druhy**, složení atributů a **společný popis tvora**. Navazuje na [Postava](../Postava/_PARAMETRY.md), [Atributy](../Postava/Atributy_PARAMETRY.md), [Dovednosti](../Postava/Dovednosti_PARAMETRY.md), [Povolání](../Postava/Povolani_PARAMETRY.md), [Rasy](../Postava/Rasy_PARAMETRY.md) , [Popis tvora](../Spolecne/Tvor_PARAMETRY.md) a [Moduly](../Spolecne/Moduly_PARAMETRY.md) — pravidla tam neopakuje, jen je zasazuje. Totéž platí pro [NPC](../NPC/_PARAMETRY.md) a [nestvůry](../Nestvury/_PARAMETRY.md).

Inspirace z výtahů pravidel Dračího doupěte pro hráče je jen obecná ([41](../ZDROJE.md)). Oddělení definice rasy od instance a anatomie u druhu se inspiruje i starším pokusem [42](../ZDROJE.md). Společné schéma popisu tvora se inspiruje obecným výkladem polí bestiáře ([43](../ZDROJE.md)). Text je **vlastními slovy**. Povolání z DrD **nepřebíráme**, tabulky, hesla a čísla pravidel (ani z DrD, ani z toho pokusu) sem nepatří.

## 1. Úroveň a povolání

### P1 — Úroveň postavy otevírá učení povolání

Postava má **úroveň postavy** (ne úroveň jednotlivé dovednosti). Ta jí dovoluje začít se učit **některá povolání**. Bez dostatečné úrovně se k danému povolání nedostane. Úroveň se získává **zkušenostmi** (P15). Která úroveň odemyká které povolání, zůstává otevřené.

**Vazba:** [Postava](../Postava/_PARAMETRY.md) (`UrovenPostavy`), [Povolání](../Postava/Povolani_PARAMETRY.md).

**Stav:** rozhodnuto (směr); prahy povolání doplnit později. Postup úrovně viz P15.

### P2 — Povolání budou willageovská, ne kopie z DrD

Povolání ve Willage budou **upravená pro budování, crafting a život vesnice**. Vzory z DrD (uzavřené třídy s dlouhým žebříčkem výlučných větví) se nepřebírají. Konkrétní seznam povolání a jejich čísla teď nezavádíme — jen místo v pravidlech.

**Vazba:** [Povolání](../Postava/Povolani_PARAMETRY.md).

**Stav:** rozhodnuto (nepřebírat); obsah povolání je návrh k pozdějšímu rozepsání.

### P3 — Dovednosti se učí navíc, nad rámec povolání

Povolání není jediný obsah postavy. **Dovednosti** se učí **doplňkově** — vedle povolání, ne místo něj. Specializace tedy může jít do šířky (další činnosti) i do hloubky (lepší výtěžnost a recepty v tom, co už umí). Jedna postava pořád nemůže umět všechno: body i přístup k povoláním jsou omezené, proto vzniká trh.

**Vazba:** [Dovednosti](../Postava/Dovednosti_PARAMETRY.md), [Obchod](../Obchod/_PARAMETRY.md).

**Stav:** rozhodnuto.

## 2. Atributy a fondy bodů

### P4 — Každý atribut má vlastní fond (dočasné pravidlo)

Pět atributů zůstává: síla, obratnost, odolnost, inteligence, charisma. Ke **každému** patří **vlastní fond** bodů dovedností, počítaný z **hodnoty toho atributu** a z úrovně postavy:

- na **1. úrovni**: fond atributu = **5 × hodnota atributu**
- na každé **sudé** úrovni postavy (2, 4, 6, …): k fondu toho atributu **+ hodnota téhož atributu**

Body z fondu jednoho atributu jdou **jen do dovedností, které pod ten atribut patří**. Přesunout je do jiného atributu nelze (zapomínání a volné přerozdělení mimo vzestup úrovně zůstávají otevřené). Při vzestupu úrovně se fond přepočítá (u NPC **stejným pravidlem** jako u postavy) a body se rozdělují do dovedností: u hráče je rozděluje hráč, u NPC plán rozvoje podle **zaměření** (P15).

Toto pravidlo je **dočasné**, dokud ho nenahradíme lepším. Vzorec a příslušnost dovedností k atributům jsou v [Atributy](../Postava/Atributy_PARAMETRY.md) a [Dovednosti](../Postava/Dovednosti_PARAMETRY.md). Co ve vzorci znamená „hodnota“ po rozhodnutí o stupni a bonusu (typicky stupeň, nebo něco jiného), je otevřené.

**Stav:** rozhodnuto, ale výslovně dočasné (3. 12. 2026).

### P10 — Atribut je stupeň a bonus

Základních atributů je **právě pět** (síla, obratnost, odolnost, inteligence, charisma). Další základní se nezavádějí. Každý atribut se skládá ze **stupně** a **bonusu**. Bonus je **tabulková hodnota odvozená od stupně**. Tabulka bude **naše**, navrhneme ji později; sem patří jen místo v pravidlech, **bez čísel**.

**Vazba:** [Atributy](../Postava/Atributy_PARAMETRY.md).

**Stav:** rozhodnuto (3. 12. 2026, po recenzi HoL_V2); tabulku doplnit později.

### P11 — Ostatní hodnoty se dopočítávají z pěti atributů a tabulek

Všechny **ostatní** (odvozené) hodnoty se počítají z **pěti základních atributů** a **tabulek**. Tabulky jsou opět naše, zatím jen zástupné místo, bez čísel. Seznam odvozených veličin doplnit později.

**Vazba:** [Atributy](../Postava/Atributy_PARAMETRY.md), [Živá bytost](../Spolecne/ZivaBytost_PARAMETRY.md) (např. návrh zručnosti z obratnosti).

**Stav:** rozhodnuto (směr); seznam veličin a tabulky později.

## 3. NPC, učení a kvalita práce

### P5 — NPC stojí na stejném principu

Běžní vesničané i speciální NPC používají **podobný** model: úroveň ze zkušeností za činnosti, willageovská povolání, dovednosti navíc a fondy po atributech. **Fondy při vzestupu jsou stejné pravidlo** jako u hráčovy postavy (P4). Body se u nich rozdělují podle **plánu rozvoje**; hráč plán ovlivní jen volbou **zaměření**, ne konkrétními body (P15). Nemají být jinou sadou pravidel než postava. Stejně jako postava odkazují na **definici rasy / druhu** (ne jen člověk).

**Vazba:** [NPC](../NPC/_PARAMETRY.md), [Speciální NPC](../NPC/SpecialniNPC_PARAMETRY.md), [Rasy](../Postava/Rasy_PARAMETRY.md), [Dovednosti](../Postava/Dovednosti_PARAMETRY.md).

**Stav:** rozhodnuto (princip, upřesněno 4. 12. 2026 / t1217); seznam zaměření později.

### P6 — Učení má strop učitel minus 5

Učení (předání zkušenosti v konkrétní dovednosti, včetně dovzdělávání vesničanů) už je v pravidlech: žák nejvýš na úroveň o **5 níž**, než má učitel. Učí hráč sám, nebo vesničana pošle k jinému hráči či NPC za úplatu nebo směnu. Tady se to jen potvrzuje, text pravidla je u [Učení](../Postava/Dovednosti_PARAMETRY.md#učení).

**Stav:** rozhodnuto dříve (t1173 / t1174); beze změny.

### P7 — Kvalita je dovednost krát nářadí; bez dovednosti to jde hůř, ne nikam

Výsledek práce pořád řídí poměr dovedností a kvality nářadí; nástroj výsledek zastropuje. Bez dovednosti činnost **není nemožná**, jen vychází **hůř** (nízká výtěžnost, neurčitý výsledek). Vzorec se zde nepřepisuje — viz [Kvalita](../Spolecne/Kvalita_PARAMETRY.md) a [základní pravidlo](../README.md).

**Stav:** rozhodnuto dříve; beze změny.

## 4. Rasy a definice druhu

### P8 — Rasy a nestvůry sdílejí jeden model definice, oddělený od instance

Hratelné rasy i nestvůry používají **stejný typ definice** druhu: anatomie (například počet nohou a části těla) a rozsahy atributů. Definice je katalog, ne bytost ve světě. Konkrétní postava, vesničan nebo nestvůra je **instance** složená z **komponent** (atributy, úroveň, povolání, dovednosti, stavy živé bytosti, …), ne jeden objekt, který by do sebe slil definici, boj, kořist i postup najednou.

Anatomie se napojuje na už zavedený blok [Části](../Spolecne/Casti_PARAMETRY.md). Herní role hrozby nebo lovu zůstává u [Nestvůr](../Nestvury/_PARAMETRY.md); biologická taxonomie u [Živočichů](../Zivocichove/_PARAMETRY.md). Kostra definice: [Rasy](../Postava/Rasy_PARAMETRY.md).

**Stav:** rozhodnuto (3. 12. 2026); seznam ras a přesná anatomická pole doplnit později.

### P9 — Hratelné jsou i jiné rasy než člověk

Hráčova postava nemusí být jen člověk; zpřístupníme i **jiné rasy**. Konkrétní seznam teď nezavádíme. Stejná definice rasy platí i pro NPC.

**Vazba:** [Rasy](../Postava/Rasy_PARAMETRY.md), [Postava](../Postava/_PARAMETRY.md), [NPC](../NPC/_PARAMETRY.md).

**Stav:** rozhodnuto (směr); seznam později.

### P12 — Společné schéma popisu tvora; postava je totéž podrobněji a s povoláním

Nestvůra, NPC i hratelná postava se popisují **stejným schématem**, složeným z [modulů](../Spolecne/Moduly_PARAMETRY.md). Hratelná postava je de facto **totéž**, jen **podrobněji zpracované** a má **povolání**. NPC stojí mezi tím: stejné moduly, typicky víc než jednoduchá nestvůra, včetně povolání.

Skládání profilů a odvození z atributů je v [Popisu tvora](../Spolecne/Tvor_PARAMETRY.md). Čísla, tabulky a konkrétní tvory z inspirace sem nepatří.

**Stav:** rozhodnuto (3. 12. 2026).

### P13 — Univerzální jádro, katalog modulů a specifikace

Každý tvor má **stejné univerzální jádro** (identita, anatomie, životaschopnost / úroveň, potřeby, povaha, rozhodování, činnosti, pohyb — hloubka je konfigurace). Vedle toho je **jeden katalog modulů**. Konkrétní druh tvora je **specifikace**: k jádru přidá potřebné moduly, povinné nebo volitelné.

Používají se už navržené **moduly živé bytosti a zvířat** (potřeby, povaha, rozhodování, pohyb, výživa, chov, části, …). Nestvůra **není třetí biologie**: zvolí se specifikace **zvěře, nebo humanoida** a k ní se přidají typické moduly hrozby (boj, kořist, teritorium, …). Co specifikace nepřidá, instance nemá — ne jeden objekt se všemi poli vyplněnými nulou.

Rozpis jádra, rejstřík a profily: [Popis tvora](../Spolecne/Tvor_PARAMETRY.md).

Použitelnost určují obecná pravidla. Příklady (prahy bez čísel, doplnit později): **ochočení** jen pod prahem inteligence; **charisma** typicky jen u inteligentních; **přesvědčení** typicky u inteligentních / humanoidů; **manévrování** jen u letce nebo vodního tvora; **povolání** a podrobné dovednosti u postavy a NPC.

Inspirace volitelných částí definice: [42](../ZDROJE.md). Směr „má jen to, co platí“ bereme; jejich vždy přítomná pole s výchozí nulou ne.

**Vazba:** [Moduly](../Spolecne/Moduly_PARAMETRY.md), [Popis tvora](../Spolecne/Tvor_PARAMETRY.md), [Rasy](../Postava/Rasy_PARAMETRY.md), [Živočichové](../Zivocichove/_PARAMETRY.md).

**Stav:** rozhodnuto (3. 12. 2026).

### P14 — Přesvědčení a životaschopnost jako moduly

**Přesvědčení** je samostatný modul. Osa v **základu** zůstává **dobrý, nebo zlý** (kladné hodnoty k dobru, záporné ke zlu). Hodnota je celé číslo v rozsahu **−100 … +100**. Pět pojmenovaných stupňů jsou **pásma** na této ose. Hranice jsou **prozatím schválené** (t1216, tabulka v [Popisu tvora](../Spolecne/Tvor_PARAMETRY.md#přesvědčení)):

- zákonně zlý (−100 … −61)
- zmateně zlý (−60 … −21)
- neutrální (−20 … +20)
- zmateně dobrý (+21 … +60)
- zákonně dobrý (+61 … +100)

Stojí vedle povahy, ne místo ní. Cizí stupnice a tabulky nepřebíráme. U zvěře je výchozí hodnota **0** (pásmo neutrální, pokud je modul zapojený); zda ho zvěř má vždy, je otevřené.

**Životaschopnost je obdoba úrovně** tvora (modul `uroven_vitalita`). U postavy a NPC je kanonická úroveň postavy, u nestvůry a typicky u zvěře životaschopnost. **Zatím platí převod 1 : 1** (prozatímní pravidlo, 3. 12. 2026). Z tohoto modulu se odvozuje **zdraví / životy** (vzorec životů později). Zkušenosti, které úroveň zvyšují, popisuje P15.

**Vazba:** [Moduly](../Spolecne/Moduly_PARAMETRY.md), [Popis tvora](../Spolecne/Tvor_PARAMETRY.md).

**Stav:** rozhodnuto (3.–4. 12. 2026 / t1213, t1215, t1216); hranice pásem platí **prozatím**. Vzorec životů později.

### P15 — Zkušenosti z činností zvyšují hlavní úroveň; rozdělení bodů u hráče a u NPC

**Zkušenosti** slouží k získání **hlavní úrovně** postavy (NPC stejně v principu). Získávají se **za všemožné činnosti**, nejen za boj: práci, výrobu, učení, průzkum, boj a podobně. Konkrétní množství a váhy činností doplnit později, bez čísel teď.

Při zvýšení úrovně se **přepočítá fond** bodů podle dočasného pravidla po atributech (P4) a body se **rozdělují do dovedností**:

- u **hráčovy postavy** body rozděluje **hráč**;
- u **NPC** podle **definovaného plánu rozvoje**. Hráč plán ovlivní jen volbou **zaměření**, ne konkrétními body; plán pak body podle toho zaměření rozdělí. Fondy při vzestupu jsou u NPC **stejné pravidlo** jako u hráčovy postavy (P4).

Otevřené: seznam zaměření a přesné pravidlo rozdělení v rámci zaměření (později, bez čísel teď); zapomínání a volný respec mimo vzestup úrovně; váhy činností u zkušeností. Učení dovednosti od učitele (strop −5) tím není zrušené.

**Vazba:** [Postava](../Postava/_PARAMETRY.md), [NPC](../NPC/_PARAMETRY.md), [Atributy](../Postava/Atributy_PARAMETRY.md), [Dovednosti](../Postava/Dovednosti_PARAMETRY.md), [Popis tvora](../Spolecne/Tvor_PARAMETRY.md), [Moduly](../Spolecne/Moduly_PARAMETRY.md).

**Stav:** rozhodnuto (3.–4. 12. 2026 / t1213, t1216, t1217).

## Otevřené otázky

1. **Rozhodnuto (t1213 / t1216 / t1217):** úroveň se získává **zkušenostmi za všemožné činnosti** (nejen boj). Při vzestupu body u hráčovy postavy rozděluje **hráč**; u NPC **plán rozvoje** podle **zaměření**, které hráč zvolí (ne konkrétní body). Fondy u NPC jsou **stejné pravidlo**. Otevřené: **rostou s úrovní i atributy** (stupně)? Seznam zaměření později.
2. **Která povolání** Willage bude mít a od jaké úrovně postavy se které smí začít učit? Kolik povolání smí jedna postava držet najednou?
3. Co povolání **konkrétně dává** (přístup k receptům, výchozí dovednosti, jen oprávnění učit se obor, …), a jak se to liší od volně přiřazených dovedností?
4. **Mapování dovedností na atributy** — která činnost patří pod který fond? (Skupiny činností v [Dovednostech](../Postava/Dovednosti_PARAMETRY.md) zatím atribut nemají.)
5. Musí žák při učení **utratit body z fondu**, nebo stačí čas u učitele? Platí strop −5 i když se hráč učí od NPC?
6. Čím se dočasný model pěti fondů **nahradí**, až přestane stačit? (jen poznamenej, že je dočasný; nástupce teď nevymýšlíme.)
7. **Rozhodnuto (t1217):** NPC mají při vzestupu **stejné fondy** (stejné pravidlo) jako hráčova postava.
8. **Zapomínání** a volné **přerozdělení** bodů (respec) **mimo vzestup úrovně** zůstávají otevřené. Při vzestupu platí P15 (hráč / plán rozvoje).
9. Rozsahy **stupňů** atributů, podoba **tabulky bonusů** a seznam **odvozených hodnot** — viz [Atributy](../Postava/Atributy_PARAMETRY.md) (doplnit později, bez čísel teď).
10. Co ve vzorci fondu (P4) je **hodnota** atributu — stupeň, nebo něco jiného?
11. **Které odvozené hodnoty** existují (nosnost, rychlost, zručnost, životy, …)?
12. Bere se stupeň jedince z rozsahu rasy **kostkami**, volbou hráče, nebo jinak?
13. Ovlivňuje rasa fondy dovedností **jen přes stupeň** atributu, nebo má i další úpravy fondu?
14. Jaký bude první **seznam hratelných ras**, a které definice jsou jen pro nestvůry? Jak se rasa vztahuje k taxonu v [Živočichové](../Zivocichove/_PARAMETRY.md)?
15. Má se povinné **jádro** v [Popisu tvora](../Spolecne/Tvor_PARAMETRY.md) ještě zúžit, nebo rozšířit? Princip jádro + specifikace platí.
16. **Rozhodnuto prozatím (t1213):** životaschopnost a úroveň platí **1 : 1**. Otevřené: přesné vzorce **životů**, útoku, obrany a pohybu — naše tabulky později.
17. Kde jsou **prahy inteligence** pro ochočení, bojovnost a charisma? (doplnit později, teď bez čísel)
18. **Rozhodnuto (t1213 / t1216 / t1217):** zkušenosti z **všemožných činností** slouží k získání **hlavní úrovně**. Při vzestupu body u hráče rozděluje hráč; u NPC plán rozvoje podle **zaměření** (hráč volí jen zaměření, ne body). Fondy u NPC jsou stejné pravidlo. Učení od učitele (strop −5) zůstává. Otevřené: seznam zaměření, pravidlo rozdělení v rámci zaměření a váhy činností (bez čísel teď).
19. **Rozhodnuto (t1213 / t1215 / t1216):** přesvědčení je modul, osa dobro / zlo, rozsah **−100 … +100**, pět pojmenovaných **pásem**. Hranice jsou **prozatím schválené** (viz [Popis tvora](../Spolecne/Tvor_PARAMETRY.md#přesvědčení)). U zvěře výchozí hodnota **0**. Otevřené: zda zvěř modul zapojuje vždy, nebo jen někdy.
20. Jaký bude první seznam **skupin pohybu** a **typů zranitelnosti** (vlastní, ne cizí kódy)?

## Zdroj

[41] Výtahy pravidel *Dračího doupěte* pro hráče a postavy (povolání řady Edice E a sbírka dovedností), poskytl Jan, bez URL. Inspirace jen pro obecné principy (atributy, vztah povolání a dovedností, učení). Shrnutí vlastními slovy je tento soubor. Herní text, tabulky ani čísla pravidel sem nepřebíráme.

[42] *HeroesOfLegends_V2* (veřejný repozitář Jana). Inspirace pro oddělení definice rasy / druhu od instance, pro anatomii u definice a pro to, že některé části mohou chybět. Model, architekturu ani čísla (tabulky bonusů, rozsahy) nepřebíráme. Shrnutí vlastními slovy je tento soubor, [Rasy](../Postava/Rasy_PARAMETRY.md) a [Popis tvora](../Spolecne/Tvor_PARAMETRY.md).

[43] Fotky stran bestiáře *Dračího doupěte* (parametry popisu nestvůry a ukázková hesla), poskytl Jan, 3. 12. 2026, bez URL. Inspirace pro společné schéma popisu tvora a pro to, že ne každé pole platí u každého tvora. Shrnutí vlastními slovy je tento soubor, [Popis tvora](../Spolecne/Tvor_PARAMETRY.md) a [Moduly](../Spolecne/Moduly_PARAMETRY.md). Herní text, tabulky, hesla ani čísla pravidel sem nepřebíráme.

Seznam pěti atributů je ve zdrojích už jako [22](../ZDROJE.md).
