# Principy postavy (návrh)

Stav: **zápis rozhodnutí** Jana z 3. 12. 2026, plus otevřené detaily. Není to implementace ani katalog čísel.

Tento soubor drží pohromadě, jak ve Willage funguje **postava**: úroveň, povolání, dovednosti, fondy bodů, učení, **rasy / druhy** a složení atributů. Navazuje na [Postava](../Postava/_PARAMETRY.md), [Atributy](../Postava/Atributy_PARAMETRY.md), [Dovednosti](../Postava/Dovednosti_PARAMETRY.md), [Povolání](../Postava/Povolani_PARAMETRY.md) a [Rasy](../Postava/Rasy_PARAMETRY.md) — pravidla tam neopakuje, jen je zasazuje. Totéž platí pro [NPC](../NPC/_PARAMETRY.md) a definici, kterou sdílejí i [nestvůry](../Nestvury/_PARAMETRY.md).

Inspirace z výtahů pravidel Dračího doupěte pro hráče je jen obecná ([41](../ZDROJE.md)). Oddělení definice rasy od instance a anatomie u druhu se inspiruje i starším pokusem [42](../ZDROJE.md). Text je **vlastními slovy**. Povolání z DrD **nepřebíráme**, tabulky a čísla pravidel (ani z DrD, ani z toho pokusu) sem nepatří.

## 1. Úroveň a povolání

### P1 — Úroveň postavy otevírá učení povolání

Postava má **úroveň postavy** (ne úroveň jednotlivé dovednosti). Ta jí dovoluje začít se učit **některá povolání**. Bez dostatečné úrovně se k danému povolání nedostane. Jak se úroveň získává a která úroveň odemyká které povolání, zůstává otevřené.

**Vazba:** [Postava](../Postava/_PARAMETRY.md) (`UrovenPostavy`), [Povolání](../Postava/Povolani_PARAMETRY.md).

**Stav:** rozhodnuto (směr); prahy a postup úrovně doplnit později.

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

Body z fondu jednoho atributu jdou **jen do dovedností, které pod ten atribut patří**. Přesunout je do jiného atributu nelze (přerozdělení a zapomínání zůstávají otevřené).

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

Běžní vesničané i speciální NPC používají **podobný** model: úroveň, willageovská povolání, dovednosti navíc a fondy po atributech. Nemají být jinou sadou pravidel než postava. Zjednodušení (užší výběr, nižší stropy) je možné, ale princip je stejný. Stejně jako postava odkazují na **definici rasy / druhu** (ne jen člověk).

**Vazba:** [NPC](../NPC/_PARAMETRY.md), [Speciální NPC](../NPC/SpecialniNPC_PARAMETRY.md), [Rasy](../Postava/Rasy_PARAMETRY.md).

**Stav:** rozhodnuto (princip); míra zjednodušení u NPC je otevřená.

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

## Otevřené otázky

1. Jak postava (a NPC) **získává úroveň postavy**? Čím se měří postup, a rostou s úrovní i atributy (stupně)?
2. **Která povolání** Willage bude mít a od jaké úrovně postavy se které smí začít učit? Kolik povolání smí jedna postava držet najednou?
3. Co povolání **konkrétně dává** (přístup k receptům, výchozí dovednosti, jen oprávnění učit se obor, …), a jak se to liší od volně přiřazených dovedností?
4. **Mapování dovedností na atributy** — která činnost patří pod který fond? (Skupiny činností v [Dovednostech](../Postava/Dovednosti_PARAMETRY.md) zatím atribut nemají.)
5. Musí žák při učení **utratit body z fondu**, nebo stačí čas u učitele? Platí strop −5 i když se hráč učí od NPC?
6. Čím se dočasný model pěti fondů **nahradí**, až přestane stačit? (jen poznamenej, že je dočasný; nástupce teď nevymýšlíme.)
7. Mají NPC **stejné číselné fondy** jako hráčova postava, nebo jen stejný princip v lehčí podobě?
8. **Zapomínání** a **přerozdělení** bodů (respec) zůstávají otevřené.
9. Rozsahy **stupňů** atributů, podoba **tabulky bonusů** a seznam **odvozených hodnot** — viz [Atributy](../Postava/Atributy_PARAMETRY.md) (doplnit později, bez čísel teď).
10. Co ve vzorci fondu (P4) je **hodnota** atributu — stupeň, nebo něco jiného?
11. **Které odvozené hodnoty** existují (nosnost, rychlost, zručnost, životy, …)?
12. Bere se stupeň jedince z rozsahu rasy **kostkami**, volbou hráče, nebo jinak?
13. Ovlivňuje rasa fondy dovedností **jen přes stupeň** atributu, nebo má i další úpravy fondu?
14. Jaký bude první **seznam hratelných ras**, a které definice jsou jen pro nestvůry? Jak se rasa vztahuje k taxonu v [Živočichové](../Zivocichove/_PARAMETRY.md)?

## Zdroj

[41] Výtahy pravidel *Dračího doupěte* pro hráče a postavy (povolání řady Edice E a sbírka dovedností), poskytl Jan, bez URL. Inspirace jen pro obecné principy (atributy, vztah povolání a dovedností, učení). Shrnutí vlastními slovy je tento soubor. Herní text, tabulky ani čísla pravidel sem nepřebíráme.

[42] *HeroesOfLegends_V2* (veřejný repozitář Jana). Inspirace pro oddělení definice rasy / druhu od instance a pro anatomii u definice. Model, architekturu ani čísla (tabulky bonusů, rozsahy) nepřebíráme. Shrnutí vlastními slovy je tento soubor a [Rasy](../Postava/Rasy_PARAMETRY.md).

Seznam pěti atributů je ve zdrojích už jako [22](../ZDROJE.md).
