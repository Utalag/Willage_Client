# Skupina: Nestvůry

Stav: **kostra**. V kódu nejsou. Tahle skupina je **herní role** hrozby nebo lovu, ne taxonomie.

Skupina **dědí** [kvalitu](../Spolecne/Kvalita_PARAMETRY.md): výchozí výsledek je z poměru dovedností a nářadí; volitelná minihra ho může zvednout nad default, nástroj zastropuje.

Dědí také blok [živá bytost](../Spolecne/ZivaBytost_PARAMETRY.md) (stavy 0–100, zjednodušeně jako u zvěře). Skládání simulace: skládá se ze stejných [modulů](../Spolecne/Moduly_PARAMETRY.md) jako zvěř nebo humanoid, plus modulů hrozby (Jan 2026-12-03). Výchozí povahu a potřeby typicky bere z druhu v [Živočichové](../Zivocichove/_PARAMETRY.md); instance (hrozba) je může přepsat (statečnost, vlastnosti, agresivita).

**Definice druhu** (anatomie, rozsahy atributů, sada modulů) je stejný model jako u hratelných ras: [Rasy](../Postava/Rasy_PARAMETRY.md). Nestvůra ve světě je **instance** oddělená od té definice. **Není třetí biologie:** skládá se z modulů **zvěře nebo humanoida** a k tomu z modulů typických pro hrozbu / lov ([Popis tvora](../Spolecne/Tvor_PARAMETRY.md), [Moduly](../Spolecne/Moduly_PARAMETRY.md)). Často bez povolání a bez ochočení u inteligentních. Má jen zapojené moduly, ne všechna pole vyplněná nulou. **Životaschopnost** je obdoba úrovně a **zatím platí 1 : 1**. U zvěřích nestvůr je výchozí přesvědčení **0**; typická humanoidní hrozba modul přesvědčení zapojuje (osa dobro / zlo, −100 … +100).

Taxon (vlk, …) patří do [Živočichové](../Zivocichove/_PARAMETRY.md) se značkou `Role` = `hrozba` a/nebo `lovne`. Zde zůstávají **herní role** hrozby / lovu a bojové parametry (životy, kořist), které do definice rasy ani do čeledi nepatří. Boj je v navrhovaném pořadí obsahu až na konci.

## Parametry definice (návrh)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Id` | string | — | snake_case | Stabilní identifikátor. |
| `Nazev` | string | — | — | Zobrazovaný název. |
| `Rasa` / `Druh` | vazba | — | viz [Rasy](../Postava/Rasy_PARAMETRY.md), [Popis tvora](../Spolecne/Tvor_PARAMETRY.md) | Definice druhu a použitelné komponenty (vitalita, útok, obrana, velikost, pohyb, zranitelnost, kořist, …). Tato skupina je role a instance, ne ta definice. |
| `Typ` | enum | — | zvíře / hrozba? | Rozlišení lovu a útoku. |
| `Zivoty` | ? | — | ? | Odvozují se z `uroven_vitalita` (a případně odolnosti). Vzorec životů je otevřený. |
| `Odolnost` | vazba | — | — | Vůči typům poškození ze [Zbrane](../Zbrane/_PARAMETRY.md). |
| Kořist | seznam | — | ? | Co padne po lovu (produkty; kůže zatím nemá skupinu). |
| `Agresivita` | stupeň / 0–100? | — | z povahy / rysů, nebo vlastní | Sklon zaútočit. Vazba na [živou bytost](../Spolecne/ZivaBytost_PARAMETRY.md) (`RysyPovahy` / `Povaha`). |
| `Teritorium` | vazba / oblast | — | — | Území, které hájí. Vazba na [Prostredi](../Prostredi/_PARAMETRY.md). |
| `Lov` | text / pravidlo | — | podle stravy a hladů | Koho nebo co loví, když má hlad. |
| `HladZeneKUtoku` | pravidlo | — | — | Vysoký / kritický hlad může hnát k **útokům na vesnici** (stádo, člověk). Prahy později. |
| `StrachZ` | seznam | — | oheň, světlo, … | Čeho se drží zpátky (oheň, světlo, hluk, …). Souvisí se `Stres` / strachem. |

Simulace potřeb u nestvůr je **zjednodušená** a navazuje na zvěř (t1180): hlad, žízeň, únava, strach/stres. Není to stejná hloubka jako u vesničanů. Čísla sem nedávám.

## Vazby

- ← [Zbrane](../Zbrane/_PARAMETRY.md): poškození, dosah.
- → [Prostredi](../Prostredi/_PARAMETRY.md): výskyt (den/noc, později biom).
- ← [Moduly](../Spolecne/Moduly_PARAMETRY.md): skladba z profilu zvěře nebo humanoida + moduly hrozby.
- ← [Popis tvora](../Spolecne/Tvor_PARAMETRY.md): stejné schéma jako postava / NPC, jen zapojené moduly.
- ← [Rasy](../Postava/Rasy_PARAMETRY.md): společná definice druhu (anatomie, rozsahy, sada komponent); zde role a instance.
- → [Zivocichove](../Zivocichove/_PARAMETRY.md): taxonomický druh; zjednodušené [chování zvěře](../Zivocichove/_PARAMETRY.md#potřeby-a-chování-zjednodušeně-t1180--t1256) jako základ.
- → [Budovy](../Budovy/_PARAMETRY.md): obrana vesnice; hlad může hnát k útoku na osadu.
- ← [Živá bytost](../Spolecne/ZivaBytost_PARAMETRY.md): stavy 0–100 (hlad žene k útoku, strach z ohně / světla), povaha, agresivita, statečnost, vlastnosti.
- ← [Moduly](../Spolecne/Moduly_PARAMETRY.md): profil nestvůry (jádro + teritorium, lov, hlad k vesnici).

## Příklad (návrh, ne rozhodnutí)

Zatím bez konkrétního druhu — nejdřív je potřeba rozhodnutí, jestli první verze boj vůbec má. Návrh chování: hladový vlk z divočiny se drží teritoria, při vysokém hladu jde k vesnici na stádo; oheň a světlo ho můžou zahnat.

## Otevřené otázky

1. Má první verze nestvůry a lov, nebo jen vesnici bez boje?
2. Jsou hospodářská zvířata tahle skupina, nebo zvlášť?
3. **Potřeby nestvůr (t1180):** jak ostře hlad žene k vesnici a čeho všeho se bojí (oheň, světlo, …)? Prahy později.
4. Je `Agresivita` samostatný parametr, nebo jen rys / povaha z živé bytosti?
5. **Výkon:** kolik hrozeb zároveň počítat stavy a pohyb (stejná otázka jako u zvěře)?
6. Mají nestvůry u instance stejných pět atributů (stupeň + bonus) jako postava, nebo jen rozsahy na definici a odvozené hodnoty z tabulek? Viz [Rasy](../Postava/Rasy_PARAMETRY.md) a [Atributy](../Postava/Atributy_PARAMETRY.md).
7. Které **moduly** z [popisu tvora](../Spolecne/Tvor_PARAMETRY.md) jsou u typické hrozby povinné (životaschopnost, boj, kořist, …) a které skoro nikdy? Kdy je základ zvěř a kdy humanoid? U zvěře je výchozí přesvědčení **0**; zda modul zapojit vždy, je otevřené.
