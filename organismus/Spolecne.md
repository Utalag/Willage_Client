# Společné — principy, schéma polí a vazby mimo jednotlivé moduly

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`).

## Účel

Sem patří to, co nepatří žádnému jednomu modulu: tři skupiny dat, vlastnictví hodnoty, schéma definice parametru, datové typy, skladba entity ze `ModuleSet`, mapování na `Spolecne/*` v Resources, principy běhu simulace, hranice vůči Resources a oblasti mimo organismus. Rozcestník je v [Organismus.md](Organismus.md), moduly jsou v této složce.

## Přejmenování `Animal*` → `Organism*` (provedeno 2026-12-05)

Rozhodnutí: Jan, t1282u–t1283u (obecný organismus), seznam modulů t1285u; provedení po t1301u (otázka 11). Historie starých názvů zůstává v gitu (`Organismus.md` @ `faaac03`); záložní kopie nejsou.

| Dříve | Nyní | Poznámka |
| --- | --- | --- |
| `SpeciesDefinition` | `OrganismDefinition` | definice druhu (jméno z `Moduly_navrh.md` § 1) |
| `AnimalGenetics` | `OrganismGenetics` | individuální korekce |
| `AnimalInstance` | `OrganismInstance` | herní data jedince |
| `AnimalIdentity` | `OrganismIdentity` | M1 |
| `AnimalSex` | `Sex` | M1; hodnota „bez pohlaví“ je `Asexual` (odsouhlaseno t1300u) |
| `AnimalGroups` | `OrganismTags` | skupiny jsou štítky (t1300u) |
| `AnimalGroupCatalog` | `OrganismTagCatalog` | katalog štítků |
| `AnimalTimeState` | `OrganismTimeState` | M3 (čas) |

V historických záznamech `TODODodo.md` a `Moduly_navrh.md` zůstávají staré názvy tak, jak byly odsouhlaseny; otevřené položky v `TODODodo.md` jsou přejmenované.

## Princip implementace (odsouhlaseno 2026-12-05, Jan, t1303u)

Každý modul má v C# vlastní rozhraní (definice, genetika, instance a výpočet výsledných hodnot). Ostatní systémy (simulace, boj, UI) pracují s organismem jen přes tato rozhraní a přes fasádu entity, nikdy přímo s daty modulu. Navazuje na `ModuleSet` ve [Spolecne/Moduly](../docs/Resources/Spolecne/Moduly_PARAMETRY.md).

## Hierarchie (odsouhlaseno 2026-12-05, Jan, t1316u)

Čtyři úrovně: **oblast** M01–M20 (jen dokumentace, v kódu nic nedělá) → **modul** (jeden záznam v `ModuleSet`, vlastní rozhraní, definice / genetika / instance a konfigurace, zapíná se samostatně) → **datový blok** (část dat uvnitř modulu, např. `HungerState`, zvenku nepřístupný) → **rozhraní** (veřejný kontrakt; simulace, boj a UI jen přes něj a fasádu entity). Příklad: M03 má dvě rozhraní `IPotreby` a `IVyziva`; sliz může mít `potreby` bez `vyziva`. Podrobněji v [Organismus.md](Organismus.md).

## Závislosti a úložiště (odsouhlaseno 2026-12-05, Jan, t1317u, t1318u)

Každý modul deklaruje povinné a volitelné závislosti. Chybí-li povinný, entita se nesestaví — chyba už při načtení druhu, ne za běhu. Chybí-li volitelný, modul pracuje s menším kontextem (`rozhodovani` bez `vnimani` nevidí hrozby; `boj` bez psychiky nemá strach / útěk z morálky). Pořadí výpočtu se odvodí ze závislostí. Ukládání a načítání má každý modul vlastní; modul chybějící ve starém uložení dostane výchozí hodnoty z definice druhu. Uložená entita obsahuje jen seznam svých modulů a jejich data; při načtení se sestaví jen tyto moduly.

Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage): povinné závislosti se kontrolují už při načtení definice druhu, ne až v `Compose`; cyklus je chyba i přes volitelnou závislost; `identita` je povinná pro každou entitu.

Úložiště (t1318u): zatím JSON a in-memory paměť, později databáze na serveru. **Návrh, čeká na potvrzení:** přístup k úložišti za rozhraním `IEntityStore`.

## Vlastnictví hodnot (odsouhlaseno 2026-12-05, Jan, t1319u)

Každou hodnotu vlastní právě jeden modul; jen ten ji ukládá a mění. Ostatní čtou přes rozhraní, nebo vyvolají definovanou operaci (např. `PridejUnavu(body)`). `potreby`: hlad, žízeň, body únavy, potřeba `Bezpeci`. Psychika: emoce (strach), nálada (stres), rysy (bázlivost). `atributy`: základní hodnoty; postihy z únavy jen čte a dopočítá výslednou hodnotu, neukládá. Vztahy: náklonnost, důvěra, strach vůči jedinci. Strach z vlka = emoce v psychice, potřeba bezpečí v `potreby` z ní roste. Podrobněji v [Organismus.md](Organismus.md#vlastnictví-hodnot).

## Časování (odsouhlaseno 2026-12-05, Jan, t1321u)

Pevný deterministický tik 10 Hz zůstává; každý modul má vlastní frekvenci: událost (vnímání hrozby, zásah v boji, úlek) / každý tik (pohyb, provádění činnosti) / ~1 s (potřeby, rozhodování, emoce) / ~10 herních minut (fyziologie, únava, nálada, vztahy, zapomínání; posunuto z ~herní minuty, odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage)) / herní hodina–den (růst, stárnutí, rozmnožování, populace). Intervaly jsou pracovní čísla k ladění; pomalé výpočty se rozkládají mezi tiky. Dnešní simulace počítá všechny entity každý tik — to je stav jádra, ne cílový model.

## Hranice vůči Resources (odsouhlaseno 2026-12-05, Jan, t1320u)

M14 `korist` si nechá jen stav těla po smrti (čerstvost, poškození) a potenciál částí druhu. Katalog materiálů, postupy (Extraction, Decomposition, Processing), výtěžnost a zachování hmoty patří do samostatné oblasti [Resources](../docs/Resources/Resources/README.md). Dovednosti a nářadí jsou společné systémy (M15). Výsledná šarže patří do skladu / inventáře. Crafting je samostatný systém. Strom i ruda jdou stejným postupem.

## Vztahy a ochočení (odsouhlaseno 2026-12-05, Jan, t1322u)

Vztah v M09 = typ vazby (více najednou) + tři skóre (náklonnost, důvěra, strach; postavení ve skupině samostatná osa) + konflikt (žádný, rivalita, nepřátelství, otevřený konflikt). `Bond` z M19 je hrana v M09 typu „pán“. M19 má jen `TamingProgress`, `TamingThreshold`, `TamenessDecay` a při dosažení hranice vytvoří vazbu v M09. Viz [M09](M09_socialni_vazby/M09_socialni_vazby.md), [M19](M19_ochoceni/M19_ochoceni.md).

## Odsouhlasená rozhodnutí

Z `Moduly_navrh.md` (úvod):

**Návrh, čeká na potvrzení.** Nic zde není schváleno kromě rozhodnutí Jana z 2026-12-05 (t1282u, t1283u): obecný organismus, parametry v modulech, tři skupiny dat v každém modulu, entita = sada modulů, lidé a nestvůry v rozsahu, seznam se bude ladit.

**Odsouhlaseno 2026-12-05 (Jan, t1285u):** seznam oblastí M1–M16 (otázka 1) a konvence `<Modul>.definice/.genetika/.instance`, genetika zatím prázdný slot (otázka 2) — s doplněním: **potřeby nejen fyzické, ale i mentální** (M3). Rozložení parametrů se bude dál ladit.

Z `TODODodo.md` → 0. Architektura (včetně jedné otevřené položky: vzorec dědičnosti, odloženo) a „Spolecne — stav průchodu“:

- [x] Odsouhlasit `OrganismDefinition` / `OrganismGenetics` / `OrganismInstance` — **odsouhlaseno 2026-12-05 (Jan)**
  Tři skupiny dat: **druh** = definice entity (sdílená, neměnná, JSON profil); **genetika** = individuální korekce vůči druhu (vrozené, po celý život stejné; zatím prázdný slot); **jedinec** = herní data (měnící se stav, v simulaci komponenty).
- [x] Odsouhlasit schéma parametru (`Owner`, `Storage`) — **odsouhlaseno 2026-12-05 (Jan)** — zatím jen jako dokumentace, ne runtime struktura
- [x] Napojení na Spolecne Moduly/Tvor (`ModuleSet`, jádro zvěře) — návrh v Organismus.md
- [ ] Vzorec dědičnosti (`OrganismGenetics`) — není; **odloženo** (2026-12-05, Jan)
- [x] Odsouhlasit seznam modulů (M1–M16) a konvenci definice/genetika/instance — **odsouhlaseno 2026-12-05 (Jan)**, M3 doplněn o mentální potřeby; rozložení parametrů se dál ladí (návrh Willage-ideas) — viz [Moduly_navrh.md](Moduly_navrh.md); `Animal*` v `Organismus.md` se přejmenují až potom
- [x] Zobecnit na lidi a nestvůry — **rozhodnuto 2026-12-05 (Jan, t1282u / t1283u)**: model je **obecný organismus**, skládaný z **modulů**, a bude se v čase ladit. Lidé a nestvůry jsou v rozsahu už teď (dřív: „teď mimo rozsah“, odloženo).
  **Záznam rozhodnutí (obecný organismus a moduly):**
  - Obecné objekty `OrganismDefinition` (definice), `OrganismGenetics` (genetika) a `OrganismInstance` (jedinec) **místo** `Animal*`. Přejmenování textu v `Organismus.md` až po odsouhlasení seznamu modulů.
  - Parametry se dělí do **modulů**. Každý modul nese **všechny tři skupiny dat**: část definice (druh), genetickou korekci a část jedince.
  - Entita = **sada modulů** (`ModuleSet`), navazuje na [Moduly](../docs/Resources/Spolecne/Moduly_PARAMETRY.md) a [Tvor](../docs/Resources/Spolecne/Tvor_PARAMETRY.md); katalog modulů se nekopíruje.
  - Simulace (`Willage.Sim`) je **důkaz funkčnosti** a zdroj poznatků, neomezuje model. Seznam modulů a rozložení parametrů se **mohou měnit** (moduly přibývat, parametry se přesouvat).

- [x] Kanonická jména typů a polí: anglické objekty modelu (`OrganismInstance`, `HungerState`) vs česká pole ve `Spolecne` a v jádru simulace (doplněno Willage-ideas) — **odsouhlaseno 2026-12-05 (Jan)** (podle doporučení)
  Doporučení (návrh): typy v Organismu nechat; držet mapovací tabulku na Spolecne a na komponenty; nová pole pojmenovat jednou a nepřekládat celý sešit najednou.
- [x] Zdroj pravdy vůči `Spolecne/*`: model jen odkazuje, nebo drží kopii polí (doplněno Willage-ideas) — **odsouhlaseno 2026-12-05 (Jan)** (podle doporučení)
  Doporučení (návrh): `Spolecne/*` zůstává autoritou společných bloků; Organismus odkazuje a přidává jen pole organismu, tabulky nekopíruje.
- [x] Minimální podmnožina vrstev pro první entity (laň, zajíc, vlk, vesničan) (doplněno Willage-ideas) — **odsouhlaseno 2026-12-05 (Jan)** (podle doporučení)
  Doporučení (návrh): identita a skupiny, BodyMetrics, fyziologie (hlad / žízeň / spánek a sazby), NeedProfile, vnímání (rádiusy), pohyb, startovní činnosti, DietType, ActivityPeriod; psychologie / sociální vztahy / boj / chov / genetika jen jako prázdné sloty nebo mimo první listy.
- [x] Rozdělit `Organismus.md` na menší soubory a sloučit duplicitní vrstvu Datový model / Katalog parametrů (doplněno Willage-ideas) — **odsouhlaseno: až po odsouhlasení tvaru a jmen** (2026-12-05, Jan)
  Doporučení (návrh): ano, až po odsouhlasení tvaru a jmen; jedna kopie fyziologie a Needs.

- [x] ZivaBytost → Fyziologie + Psychologie
- [x] Moduly / Tvor → ModuleSet, vitalita, přesvědčení, pohyb, boj
- [x] Všímavost → Vnímání
- [x] Výživa → FoodNutrition
- [x] Části → AnatomyPart
- [x] Chov → HusbandryProfile
- [x] Kvalita / Zdroje / Materiály → hranice (Harvesting), ne stav organismu
- [x] Pěstování → **mimo** model živočicha

Z `Principy_ze_simulace.md` (ověřeno v simulaci, schváleno):

- **ECS, datově orientované.** Entita je sada komponent (`struct`, mutace přes `ref`). Logika je v systémech (`ISystem.Tik`). Svět (`SvetSimulace`) jen skládá registry, hodiny, terén a sběrnici. **Ověřeno v simulaci (větev `sim-entity`).** Kód: `Entity/SkladKomponent.cs`, `Systemy/ISystem.cs`, `Jadro/SvetSimulace.cs`.
- **Kapacity a žádné alokace v ustáleném tiku.** Pracovní seznamy a buffery se znovu používají; text činnosti se bere z profilu, v tiku se neskládá. Chůze bez dokončení alokuje **0 B**. Alokace padá jen na vydanou událost (~80–84 B). **Ověřeno v simulaci (větve `sim-rozhodovani`, `sim-cinnosti`, `sim-npc`).**
- **Pevný tik 10 Hz**, nastavitelný. **Ověřeno v simulaci (větev `sim-hodiny`, rozhodnutí t1256).** `Jadro/KonfiguraceHodin.cs` (`VychoziFrekvenceHz = 10`).
- **Herní den 24 reálných minut** (1 reálná minuta = 1 herní hodina, poměr 60), poměr zůstává nastavitelný. **Ověřeno v simulaci (větev `sim-hodiny`, rozhodnutí t1260u).** `KonfiguraceHodin.VychoziDelkaDneMinut`.
- **Všechny entity se přepočítají v každém tiku** pevným krokem (deterministicky, bez `System.Random`; „náhoda“ je hash ze seedu, tiku a entit). Offline Δt / `LastSimulationTime` na instanci jádro zatím nemá.
- **Prostorová mřížka 8 m**, shodná se segmentem GEO, nastavitelná na 8 / 16 / 32 m. **Ověřeno v simulaci (větev `sim-prostor`, rozhodnutí t1260u / t1269u).**
- **Výšková cache se předhřívá jednou** při přípravě scény (`PredehrejTeren`, `PredehrejTerenKolemEntit`). Studený dotaz na generátor je drahý (~25 µs); teplý jde z cache. **Ověřeno v simulaci (větev `sim-prostor`).** `Prostor/CacheTerenu.cs`, `Jadro/SvetSimulace.cs`.
- **Zdroje vody a potravy jsou v základní simulaci nevyčerpatelné.** **Ověřeno v simulaci (větev `sim-cinnosti`, potvrzeno t1273u).**
- **Profily druhů jsou JSON** čtené do neměnných C# záznamů (`ProfilDruhu`: hledání, prahy, rychlosti, činnosti, zájmy, provedení, rozvrh, seznamy). **Ověřeno v simulaci (větev `sim-rozhodovani`, rozhodnutí t1260u; entity ve `sim-npc` a `sim-zver`).** `Profily/ProfilDruhu.cs`, `cs/Willage.Sim/Data/profily/`.
- **Rozpočet:** celý tik při N = 1 000 entit **pod 2,5 ms** (Release, po zahřátí). Je-li měření víc než 2× horší než odhad, hledá se příčina; práh se neuvolňuje.
- **Naměřeno:** `sim-cinnosti` ~0,55 ms; `sim-npc` ~0,52–0,57 ms; `sim-zver` **~0,34 ms** (box 0,34–0,36 ms, PC 0,33 ms). Alokace v ustáleném tiku bez událostí: 0 B.
- **Ověřeno v simulaci (větve `sim-prostor` … `sim-zver`).** Tabulky v příslušných PROP.

Z tabulky „Kde je Organismus širší“ (stav jádra simulace):

| Oblast v Organismu | Stav v jádru |
|---|---|
| `LastSimulationTime`, offline Δt, LOD, scheduler | Všichni v každém tiku 10 Hz |

## Návrhy čekající na potvrzení

- Přístup k úložišti za rozhraním `IEntityStore` — **návrh, čeká na potvrzení** (k odsouhlasenému úložišti t1318u: zatím JSON a in-memory, později databáze na serveru).

(Poznámka k obsahu: sekce „Architektura“ níže je původní text; její tvrzení „lidi a nestvůry teď nemodelujeme“ je přepsáno rozhodnutím t1282u–t1283u — viz poznámka tamtéž.)

## Otevřené otázky

Bez modulu (z `TODODodo.md` → 2. Biologie):

- [ ] Bestiář DD je podmnožina modelu — doplnit u koně potřeby, social, části; nerozšiřovat model na 12 polí bestiáře

Mimo organismus (z `TODODodo.md`, oddíly Ekologie, Populace, Runtime, Scénáře hotovosti, Mimo tento model):

## 18. Ekologie

- [ ] `SpeciesInteraction` (predátor–kořist, konkurence, …) mimo instanci
- [ ] Potravní řetězec a sezóna

## 19. Populace

- [ ] `PopulationState` ≠ `Group`
- [ ] Migrace a úživnost oblasti

## 20. Runtime

- [x] Scheduler: co se počítá jak často — **odsouhlaseno 2026-12-05 (Jan, t1321u):** pevný tik 10 Hz, každý modul má vlastní frekvenci (viz [Časování](#časování-odsouhlaseno-2026-12-05-jan-t1321u)). Intervaly jsou pracovní čísla k ladění; pomalé výpočty se rozkládají mezi tiky. Dnešní simulace počítá vše každý tik.
- [ ] LOD: detail / zjednodušení / populace
- [ ] Offline Δt navázat na fyziologický čas
- [ ] `LastSimulationTime` na instanci u LOD a offline Δt (doplněno Willage-ideas)
  Doporučení (návrh): `LastSimulationTime` až u LOD a offline Δt. (Cílové časování modulů je t1321u; „všichni každý tik“ je stav ověřené simulace, ne cílový model.)

## Scénáře hotovosti

- [ ] Sám jelen: potrava, voda, odpočinek, nebezpečí
- [ ] Dva vlci, stejná strava: jiné sousto a jiné místo odpočinku; jedovaté oblíbené jídlo se nebere
- [ ] Stádo: soudržnost, poplach, mláďata
- [ ] Vlk a jelen: lov nebo útěk
- [ ] Hladová smečka: hledání a spolupráce
- [ ] Zraněné zvíře: omezený pohyb, úkryt, regenerace
- [ ] Matka s mládětem: blízkost, krmení, ochrana
- [ ] Sezóna: aktivita, potrava, migrace
- [ ] Bez hráče: svět pokračuje a po návratu sedí

## Mimo tento model

Budovy, obchod, suroviny, rostliny (Pěstování), nářadí, recepty, inventář a oblast [Resources](../docs/Resources/Resources/README.md) (katalog materiálů, postupy, výtěžnost; t1320u) zůstávají mimo datový model organismu. Sem do modelu živočichů se nepřenášejí. M14 si nechá jen stav těla po smrti a potenciál částí druhu.

## Podrobný model (přesunuto z Organismu.md)

Původní řádky `Organismus.md` @ `faaac03`: 4–5, 37–186, 188, 470–500, 1079–1122, 1370–1376, 1576, 1579–1582, 1584–1586, 1588–1815.

Sbírá z oficiálních `_PARAMETRY.md` v Resources; ty se odtud nemění.
Dopočítané parametry jsou označené **dopočítané** včetně logiky.

### Datový model

#### Architektura

Stav: **návrh k odsouhlasení** (rozhodnutí jednotlivých modulů viz soubory modulů v této složce). Model je pro **obecný organismus**; odsouhlaseno 2026-12-05 (Jan, t1282u, t1283u): lidé a nestvůry jsou v rozsahu a stejné tři vrstvy (definice / genetika / instance) platí pro všechny.

> Původní znění: „Model je pro **živočichy**. Lidi a nestvůry teď nemodelujeme; stejné tři vrstvy (definice / dědičnost / instance) půjdou později zobecnit.“ — tato část je přepsána uvedeným rozhodnutím.

Pracovní katalog je v tomto souboru níže. Oficiální `_PARAMETRY.md` se odtud nemění.
Číselníky jsou sekce téhož sešitu. Checklist: [TODODodo.md](TODODodo.md).

**Skladba entity** (Resources): živá bytost = **jádro + zapojené moduly** ([Moduly](../docs/Resources/Spolecne/Moduly_PARAMETRY.md), [Tvor](../docs/Resources/Spolecne/Tvor_PARAMETRY.md)). Tento sešit drží **datová pole** druhu/jedince; katalog modulů v Spolecne se nekopíruje — mapování je v [Mapování Spolecne](#mapování-spolecne).

##### Tři úrovně

| Úroveň | Otázka | Kde žije |
| --- | --- | --- |
| Organismus | Jak žije jedinec? | `OrganismInstance` + definice druhu |
| Společnost | Jak žijí jedinci spolu? | vztahy, skupiny, interakce — skupina je entita světa |
| Ekosystém | Jak žije svět? | populace, predace, migrace — **ne** uvnitř instance |

`Group` (konkrétní stádo) ≠ `Population` (všichni jedinci druhu v oblasti).

Jedno vyhodnocení pro všechny živé entity: biologické předpoklady, vrozené a získané preference, osobnost, stav, znalost okolí, vztahy, reakce na události. Žádná izolovaná logika na každou preferenci. Detail toku: [Vyhodnocení a akce](M06_rozhodovani_cinnosti/M06_rozhodovani_cinnosti.md#vyhodnocení-a-akce).

#### Tři objekty

| Objekt | Co drží | Kolik záznamů |
| --- | --- | --- |
| `OrganismDefinition` | Společná data druhu | 1 na druh (vlk, jelen, …) |
| `OrganismGenetics` | Vrozené odchylky jedince | 1 na jedince |
| `OrganismInstance` | Konkrétní zvíře ve světě | 1 na jedince |

100 vlků sdílí jednu `OrganismDefinition` (`SpeciesId = vlk_obecny`). U každého jedince se ukládá jen identita, genetika a aktuální stav.

```
OrganismDefinition ──ref──► OrganismInstance
OrganismGenetics    ──1:1──► OrganismInstance
```

##### OrganismDefinition

Druh (`SpeciesId`), herní skupiny (`OrganismTags`), fyzické limity, výchozí atributy, profil potřeb a emocí, sociální a reprodukční pravidla, výchozí chování.
Biologickou taxonomii (čeleď, kmen…) **neukládá**. Odpovídá definici druhu, ne instanci na mapě.

##### OrganismGenetics

Genetický potenciál, vrozené atributy, vrozené osobnostní rysy, dědičné predispozice.
Vzorec dědičnosti **není rozhodnutý** — viz [TODODodo.md](TODODodo.md).

##### OrganismInstance

Složený stav jedince:

| Pole | Typ | Význam |
| --- | --- | --- |
| `Id` | Guid / string | Id jedince |
| `SpeciesId` | Reference | → `OrganismDefinition` |
| `Identity` | Object | `OrganismIdentity` — [Identita](M01_identita/M01_identita.md#identita-a-herní-skupiny) |
| `Genetics` | Object | `OrganismGenetics` |
| `TimeState` | Object | `LastSimulationTime`, `SimulationVersion` — [Fyziologie — datový model](M03_potreby_vyziva/M03_potreby_vyziva.md#fyziologie--čas-hlad-žízeň-trávení) |
| `Biology` | Object | [Biologie](M02_telo_atributy/M02_telo_atributy.md#biologie) (+ fyziologie potravy [Fyziologie — datový model](M03_potreby_vyziva/M03_potreby_vyziva.md#fyziologie--čas-hlad-žízeň-trávení)) |
| `Needs` | Object | [Needs](M03_potreby_vyziva/M03_potreby_vyziva.md#needs--datový-model) |
| `Psychology` | Object | [Psychologie](M10_psychika/M10_psychika.md#psychologie--datový-model) |
| `Social` | Object | [Social](M09_socialni_vazby/M09_socialni_vazby.md#social--datový-model) |
| `Reproduction` | Object | [Reprodukce](M13_rozmnozovani/M13_rozmnozovani.md#reprodukce--datový-model) |
| `Husbandry` | Object? | jen `OrganismTags` obsahuje `prace` — [Chov](M20_chov/M20_chov.md#chov--husbandryprofile) |
| `Behavior` | Object | [Behavior](M06_rozhodovani_cinnosti/M06_rozhodovani_cinnosti.md#behavior--datový-model) |
| `Perception` | Object | [Vnímání](M04_vnimani/M04_vnimani.md#vnímání--všímavost) |
| `Memory` | Object | [Memory](M08_pamet/M08_pamet.md#memory-a-learning--datový-model) |
| `Preferences` | Object | druh + genetika + získané — [Preference](M07_preference_rozvrh/M07_preference_rozvrh.md#preference-a-návyky) |
| `Habits` | Object | denní režim a zvyky — [Preference](M07_preference_rozvrh/M07_preference_rozvrh.md#preference-a-návyky) |
| `ModuleSet` | List | zapojené `ModuleId` + konfigurace (odkaz na Spolecne katalog) |
| `Conviction` | Integer? | −100…+100; u zvěře default **0**, modul volitelný |

#### Vlastnictví hodnoty

Každý parametr má `Owner`:

| Owner | Kde žije hodnota |
| --- | --- |
| `Species` | definice druhu |
| `Genetics` | vrozená složka jedince |
| `Instance` | aktuální stav jedince |

A `Storage`:

| Storage | Význam |
| --- | --- |
| `stored` | ukládá se |
| `computed` | dopočítané (vzorcem); neukládá se jako zdroj pravdy |

#### Schéma definice parametru

Ne každé pole se vyplňuje. Enum nemá `MinValue` / `MaxValue`. Číslo bez katalogu nemá `AllowedValues`.

| Pole | Význam |
| --- | --- |
| `Id` | Stabilní identifikátor (`snake_case` u dat, PascalCase u typu) |
| `Name` | Název |
| `Category` | Oblast (identita, biologie, needs, …) |
| `DataType` | viz níže |
| `DefaultValue` | Výchozí |
| `MinValue` / `MaxValue` | Rozsah, pokud je číselný |
| `Unit` | Jednotka |
| `AllowedValues` | Enum nebo odkaz na katalog |
| `IsSpeciesSpecific` | Liší se podle druhu (profil / váha) |
| `IsInherited` | Může přejít z rodičů do `OrganismGenetics` |
| `Owner` | `Species` / `Genetics` / `Instance` |
| `Storage` | `stored` / `computed` |
| `Description` | Význam a pravidlo změny |

##### Datové typy

| Typ | Použití | Příklad |
| --- | --- | --- |
| `Boolean` | ano/ne | `IsPregnant` |
| `Integer` | celé číslo | `OffspringCount` |
| `Float` | desetinné | `BodyMassKg` |
| `String` | text | `Name` |
| `Enum` | pevný výběr | `Sex` |
| `List` | seznam | `ActiveNeeds` |
| `Reference` | odkaz na definici | `SpeciesId` |
| `Object` | složená struktura | `Physiology` |
| `Dictionary` | klíč → hodnota | `MoodFactors` |

#### Enum vs katalog vs číslo

| Druh | Kdy | Příklad |
| --- | --- | --- |
| **Enum** | konečná stabilní množina; změna = změna kódu | `Sex`, `LifeStage`, `ConflictPhase` |
| **Katalog** | nové položky v datech, bez úpravy enumu | `SpeciesCatalog`, `NeedCatalog`, `BehaviorCatalog` |
| **Číslo** | rozsah nebo průběžná změna | hlad 0–100, hmotnost kg |

`EmotionType` (8 kategorií) je návrh **enumu**. Rozšířené emoce (`Grief`, `Jealousy`, `Curiosity`) patří do **`EmotionCatalog`**, ne do téhož enumu. Viz [Číselníky](#číselníky).

#### Oblasti

| # | Sekce | Stav |
| --- | --- | --- |
| 0 | Architektura | návrh |
| 1 | [Identita](M01_identita/M01_identita.md#identita-a-herní-skupiny) | pole rozepsaná — druh + herní skupiny, bez čeledi/kmenů |
| 2 | [Biologie](M02_telo_atributy/M02_telo_atributy.md#biologie) · [Fyziologie — datový model](M03_potreby_vyziva/M03_potreby_vyziva.md#fyziologie--čas-hlad-žízeň-trávení) | tělo/HP kostra; čas/hlad/žízeň/trávení návrh |
| 3 | [Needs](M03_potreby_vyziva/M03_potreby_vyziva.md#needs--datový-model) | kostra |
| 4 | [Psychologie](M10_psychika/M10_psychika.md#psychologie--datový-model) | kostra |
| 5 | [Social](M09_socialni_vazby/M09_socialni_vazby.md#social--datový-model) | kostra |
| 6 | [Reprodukce](M13_rozmnozovani/M13_rozmnozovani.md#reprodukce--datový-model) | kostra |
| 7 | [Behavior](M06_rozhodovani_cinnosti/M06_rozhodovani_cinnosti.md#behavior--datový-model) | kostra |
| 8 | [Memory](M08_pamet/M08_pamet.md#memory-a-learning--datový-model) | kostra |
| 9 | [Vnímání](M04_vnimani/M04_vnimani.md#vnímání--všímavost) | návrh ze Spolecne |
| — | [Mapování Spolecne](#mapování-spolecne) | ZivaBytost, Moduly, Tvor, … |

#### Enum vs katalog

| | |
| --- | --- |
| Enum | `VulnerabilityCode` A–P, `SizeClass` A0–E, `HungerLevel`, `ThirstLevel`, `DigestionStatus` (štítek) |
| Katalog | `AnatomyCatalog`, `InjuryCatalog`, `DiseaseCatalog` |
| Číslo | atributy, fyziologie, životy, rozměry, hmotnost |

#### Referenční bestiář (Dračí doupě): kůň

Laň (ani jiný jelenovitý) v tomto výpisu **nemá** bojovou reprezentaci. Jediný zvířecí vzor je **kůň**.
Řádek z bestiáře je **podmnožina** našeho modelu: neřeší potřeby, emoce, vztahy, metabolismus ani strom částí. Ta data u koně doplníme později, neodhadem z tohoto řádku.

| Pole DD | Hodnota | Kam v našem modelu |
| --- | --- | --- |
| Životaschopnost | 3 | úroveň / životní fond druhu — vztah k „1–6 životů za úroveň“ **není** uzavřený |
| Útočné číslo | (0 + 4) = 4, kopyta | přirozená zbraň, zranitelnost **B** (ne zápas A) |
| Obranné číslo | (−2 + 1) = 3 | v DD jiný rozklad; ve Willage `B(Obratnost) + obranné číslo zbraně` |
| Odolnost | 10 | atribut `odolnost` (pásmo 10–12 → bonus 0) |
| Velikost | C | `SizeClass.C` — do 3 m (větší než člověk, ≤ obr) |
| Bojovnost | 3 | sklon k boji; vedle Personality.Aggression, není totéž |
| Zranitelnost | zvíře | preset, ne výčet A–P. Zvíře typicky **nemá A** (zápas); kopyta padají pod **B** |
| Pohyblivost | 18/zvěř | pohyb; kategorie „zvěř“ |
| Vytrvalost | 14/zvěř | výdrž pohybu; není fyziologická Energie |
| Inteligence | 1 | atribut / kotva: 1 = spodní okraj škály (malé dítě / zvířecí). Není `SpeciesIntelligence` enum |
| Poklady | nic | kořist až přes Harvesting, ne „poklad“ |
| Zkušenost | 30 | odměna za překonání; mimo simulaci organismu |
| Ochočenost | 7 | číslo DD; náš `TamingDifficulty` je enum — převod **doplnit** |

Z textu bestiáře (orientace, ne herní vzorec Willage): jezdecký, tažný i závodní kůň; pomalejší tahoun mívá vyšší životaschopnost; divoký kůň (mustang) se ochočuje hůř. Nosnost v DD: do 70 jednotek zátěže, deset takových nákladů ≈ 300 mn, strop téměř 1200 mn. Do našeho modelu nosnost vstoupí až se sémantikou Síly / Velikosti, ne jako opsaný přepočet.

#### Mapování Spolecne

Oficiální bloky v `Spolecne/` → kam v tomto modelu. Soubory se nemění.

| Soubor | Do modelu živočicha? | Kam |
| --- | --- | --- |
| [ZivaBytost](../docs/Resources/Spolecne/ZivaBytost_PARAMETRY.md) | **ano** | Fyziologie + Psychologie (stavy 0–100, povaha, vlastnosti) |
| [Moduly](../docs/Resources/Spolecne/Moduly_PARAMETRY.md) | **ano (odkaz)** | `ModuleSet` + fáze; katalog se nekopíruje |
| [Tvor](../docs/Resources/Spolecne/Tvor_PARAMETRY.md) | **ano** | jádro specifikace zvěře; `VitalityLevel` 1:1; `Conviction`; Movement/Combat |
| [Vsimavost](../docs/Resources/Spolecne/Vsimavost_PARAMETRY.md) | **ano** | [Vnímání](M04_vnimani/M04_vnimani.md#vnímání--všímavost) |
| [Vyziva](../docs/Resources/Spolecne/Vyziva_PARAMETRY.md) | **ano (potrava)** | `FoodNutrition` na materiálu / části → Digestion intake |
| [Casti](../docs/Resources/Spolecne/Casti_PARAMETRY.md) | **ano** | `AnatomyPart` + Harvesting |
| [Chov](../docs/Resources/Spolecne/Chov_PARAMETRY.md) | **ano u `prace`** | [HusbandryProfile](M20_chov/M20_chov.md#chov--husbandryprofile) |
| [Kvalita](../docs/Resources/Spolecne/Kvalita_PARAMETRY.md) | vazba | [Kvalita při získání](M14_korist/M14_korist.md#kvalita-při-získání-části); vzorec ve Spolecne |
| [Zdroje](../docs/Resources/Spolecne/Zdroje_PARAMETRY.md) | vazba | organismus = zdroj; `LootProfile` + `cinnosti` |
| [Materialy](../docs/Resources/Spolecne/Materialy_PARAMETRY.md) | odkaz | šarže výstupů Casti; ne stav organismu |
| [Pestovani](../docs/Resources/Spolecne/Pestovani_PARAMETRY.md) | **ne** | rostliny — mimo model živočicha |

##### ZivaBytost → pole

| Spolecne | Model | Poznámka |
| --- | --- | --- |
| `Hlad` | `Hunger.Value` | vyšší = deficit |
| `Zizen` | `Thirst.Value` | |
| `Unava` | uložené **body únavy**; stupeň a postihy se dopočítávají ([M03](M03_potreby_vyziva/M03_potreby_vyziva.md), odsouhlaseno t1288u, t1292u, t1306u, t1307u) | škála 0–100 je stav ověřené simulace, ne cílový model; starý dopočet `MaxEnergy − Energy` je nahrazený |
| `Stres` | `MoodState.Stress` | u zvěře i strach |
| `Stesti` | `MoodState.Happiness` | škála sjednotit |
| `Frustrace`, `Stud` | `OptionalAffects` | u zvěře default off |
| `Povaha` | `TemperamentLabel` | = dřívější Temperament druhu |
| `RysyPovahy` | `Personality*` 0–100 | |
| `Vlastnosti` | `TraitFlags` | katalog se znaménkem |
| `Vlohy` | `Aptitudes` | u zvěře spíš Species |
| `Zrucnost` | `DexterityDerived` | návrh z Obratnosti |
| `Statecnost` | `Courage` | |

##### Moduly → `ModuleSet` (profil zvěře)

Jádro (fáze 1): `identita`, `anatomie`, `atributy`, `uroven_vitalita`, `potreby`, `povaha_rysy`, `rozhodovani`, `cinnosti`, `pohyb`.

Typicky fáze 2 u zvěře: `vnimani`, `vyziva`, `socialni_vazby` (volitelně), `rozvrh` (hrubě = `ActivityPeriod`).

Podle skupiny: `boj` → `CombatSnapshot`; `ochoceni` → `TamingProfile`; `korist` → `LootProfile`; `atributy` mají všechny organismy (odsouhlaseno 2026-12-05, Jan, t1289u), rozsah hodnot u zvířat je otevřený, viz [M02](M02_telo_atributy/M02_telo_atributy.md); `presvedceni` / `Conviction` default 0.  
`rozvrh` u zvěře = hrubě `ActivityPeriod` (ne denní rozvrh NPC).

#### Číselníky

Stav: **návrh k odsouhlasení**, ne hotové definice v kódu.
Pravidlo: [Architektura](#architektura). České hodnoty v Resources se tímto souborem neruší — sloupec Mapování je převod.

#### Pevné enumy

| `ModuleCatalog` | `identita`, `potreby`, `vnimani`, … | = Spolecne Moduly (ne kopírovat sem) |

#### Co zůstává číslo

Hlad a další potřeby 0–100, atributy, životy, intenzita emoce, skóre vztahu, Happiness / Stesti, Conviction −100…100, Suspicion, násobič zranitelnosti, rádiusy vnímání.

Checklist otevřených bodů: [TODODodo.md](TODODodo.md).

### Katalog parametrů

#### Cílová architektura

##### Organismus — vrstvy + Needs

**Needs System** = univerzální katalog a priority (co organismus *chce uspokojit*).  
Hodnoty/stav často žijí v Physiology / Health / Social / Psychology — Needs je nesjednocuje do jedné hromady čísel, ale řídí AI priority a profily druhu.

1. **Needs** — Basic / Safety / Social / Psychological / Extended / Species-Specific  
2. **Physiology / Health / Reproduction** (`Biology`) — tělesný stav  
3. **Social** — Relationships, Hierarchy, Groups, Communication, **Conflicts**, Cooperation  
4. **Psychology** — Personality → Emotions → Mood → Mental Health (+ Memory, Motivation, DecisionMaking)  
5. **Behavior** — co skutečně dělá (včetně průběhu konfliktu)

**Jeden Needs System ≠ jedna sada potřeb.** Druh, věk, pohlaví, zdraví, Personality, prostředí → které potřeby jsou aktivní a jakou mají Importance.  
**Need** ≠ Relationship ≠ Activity. **Conflict** ≠ Combat — konflikt je situace (příčina → fáze → řešení); boj je jedna z Resolution.

##### Resources & Crafting — materiálový svět

Odsouhlaseno 2026-12-05 (Jan, t1320u): samostatná oblast [Resources](../docs/Resources/Resources/README.md) vedle Organismu (podrobný návrh později). Níže je původní náčrt; platná hranice je v oddílu [Hranice vůči Resources](#hranice-vůči-resources-odsouhlaseno-2026-12-05-jan-t1320u).

Samostatná větev vedle organismu. Princip:

**Entita obsahuje materiál. Hráč (dovednost × nářadí) materiál získá, rozloží a zpracuje.**  
Loot není pevný seznam předmětů. Jeden společný systém pro řezníka, koželuha, alchymistu… — liší se odbornost (Extraction / Decomposition / Processing), ne jiný engine.

```
Simulation
├── Biology / Social / Psychology / Behavior   ← organismus (viz výše)
│
└── Resources
    ├── Loot
    │   ├── LootDefinitions
    │   ├── LootProfiles          ← potenciál druhu / instance
    │   ├── Extraction
    │   └── Harvesting
    ├── Materials
    │   ├── Organic
    │   ├── Mineral
    │   └── Synthetic
    ├── Decomposition             ← obecný strom, ne jen řeznictví
    │   ├── DecompositionRules
    │   ├── MaterialSeparation
    │   └── YieldCalculation
    └── Processing
        ├── Butchery
        ├── Tanning
        ├── Refining
        └── Alchemy

Skills (napojení)
├── Hunting
├── Butchery
├── Tanning
├── Alchemy
└── Crafting
```

Organismus (zkrácený strom — detail v sekcích níže):

```
Simulation (organismus)
├── Needs                    ← registry + NeedState + SpeciesNeedProfile
│   ├── Basic / Safety / Social / Psychological / Extended
│   └── SpeciesSpecific
├── Biology → Physiology, Health, Reproduction
├── Social → Relationships, Hierarchy, Groups, Communication, Conflicts, Cooperation
├── Psychology → Personality, Emotions, Mood, MentalHealth, Memory, Motivation, DecisionMaking
└── Behavior                 ← aktivity + průběh konfliktu (DecisionMaking)
```

Detail Needs:

```
Needs
├── NeedDefinition (katalog)
├── NeedState (instance organismu)
├── NeedProfile (druh / jedinec: Importance, Sensitivity, IsActive)
└── Categories → Basic, Safety, Social, Psychological, Extended, SpeciesSpecific
```

Detail Social:

```
Social
├── Relationships → RelationshipState, Types, Dynamics, Affection, Trust…
├── Hierarchy → Dominance, Authority, Prestige, Power, SocialRoles
├── Groups → Membership, GroupIdentity, GroupDynamics, Leadership
├── Communication
├── Conflicts → Detection, Causes, Types, Participants, Escalation, Resolution, Consequences, History
└── Cooperation
```
*(Social Needs jako kategorie Needs System — ne duplicitní podsystém.)*

Detail Psychology:

```
Psychology
├── Personality → Temperament, CharacterTraits, Instincts
├── Emotions → EmotionalState, Triggers, Decay, Responses
├── Mood → MoodFactors (data) → MoodCalculation → MoodState → MoodEffects
├── MentalHealth → chronický stres, odolnost, dlouhodobá pohoda…
├── Memory → Experiences, Associations, LearnedResponses
├── Motivation
└── DecisionMaking
```

##### Oddělení typů (povinné)

| Typ | Příklad | Proměnlivost |
| --- | --- | --- |
| Personality | Plachost | dlouhodobá (vrozená ± získaná) |
| Mental Health | Chronický stres / dlouhodobá pohoda | dny–týdny+ |
| Mood | Špatná nálada po konfliktu | hodiny–dny |
| Emotion | Strach z vlka teď | krátkodobá (událost) |
| Need (fyziologická) | Hlad | průběžná |
| Need (sociální) | Společnost | průběžná |
| Relationship | Důvěra k jedinci X | středně–dlouhodobá |
| Memory | Špatná zkušenost s vlkem | dlouhodobá |
| Motivation | Touha utéct | krátkodobá |
| Behavior | Útěk | okamžité jednání |

Cyklus: Physiology + Social + Personality + Memory → **Emotion** → **Mood** (plynule k target) → Motivation / DecisionMaking → Behavior → nové události.

##### Mapování Biology → tento sešit

| Strom | U nás | Stav |
| --- | --- | --- |
| Physiology.Hunger | Hlad | rozpracováno (+ Time/Digestion) |
| Physiology.Thirst | Žízeň (odděleně od Hydration) | rozpracováno |
| Physiology.Hydration | stav zavodnění | rozpracováno |
| Physiology.Digestion | zásobník + vstřebávání | návrh |
| Physiology.Sleep | Spanek | kostra prahů |
| Physiology.Energy | Energie (+ Unava, StavOrganismu) | rozpracováno |
| Physiology.Nutrition | VyzivaOrganismu | rozpracováno |
| Physiology.Metabolism | spotřeba E + sazby druhu | rozpracováno |
| Health.* | Životy (+ později) | téměř prázdné |
| Reproduction.* | — | ne |

##### Mapování Social → tento sešit

| Strom | U nás | Stav |
| --- | --- | --- |
| Social (Needs kategorie) | Social Needs v Needs System | katalog |
| Social.Relationships | Source→Target, asymetrické skóre | rozpracováno |
| Social.Hierarchy | Authority / Dominance / Prestige / … | rozpracováno |
| Social.Groups | členství ve více skupinách + vlastní hierarchie | rozpracováno |
| Social.Communication | signály, řeč | ne |
| Social.Conflicts | Conflict System | rozpracováno |
| Social.Cooperation | spolupráce | ne |

##### Mapování Psychology → tento sešit

| Strom | U nás | Stav |
| --- | --- | --- |
| Personality | společné skóre 0–100 + katalogy | katalog |
| Emotions | Emotional System (Intensity / Duration / Trigger) | katalog |
| Mood | Mood Factors → vážený M_target → MoodState (+ MoodType štítek) | katalog |
| MentalHealth | dlouhodobý psychický stav | princip / slot |
| Memory / Learning | — | ne |
| Motivation | krátkodobé cíle AI (≠ Mood.Motivation parametr) | ne |
| DecisionMaking | volba Behavior | ne |

##### Mapování Resources → tento sešit / zdroje

| Strom | U nás / oficiální docs | Stav |
| --- | --- | --- |
| LootProfile / Casti | `Spolecne/Casti_PARAMETRY.md` + druh | sběr + rozšíření |
| Extraction / Harvesting | dovednost × nářadí → co jde získat | princip |
| Decomposition | Resource Decomposition Tree | princip |
| Processing | Butchery / Tanning / Alchemy / … | princip |
| Yield / Kvalita | výtěžnost %, `Kvalita_PARAMETRY`, zachování hmoty | částečně ve zdrojích |
| Skills | `Postava/Dovednosti_PARAMETRY.md` (lov, řeznictví, alchymie…) | sběr |

##### Mapování Needs → tento sešit

| Kategorie | Stav |
| --- | --- |
| Needs System (celek) | rozpracováno (katalog + principy) |
| Basic → Physiology | Hlad/Žízeň/Energie/Spánek/Výživa ano; termo/dýchání/vylučování chybí |
| Safety | katalog |
| Social / Psychological / Extended / SpeciesSpecific | katalog |
| Priority gaps (6) | Sleep&Rest, Thermo, Pain, Autonomy, Stimulation, Reproduction |

Namespace (později): `Willage.Simulation.Needs.*`, `.Biology.*`, `.Social.*`, `.Psychology.*`, `.Behavior`, `.Resources.*`.

#### Co ještě neřešíme (vs Resources)

Tento sešit = hlavně **organismus + sociální/psychická simulace + princip Harvesting**.  
Níže oblasti, které Resources už mají (nebo kostru), a sem ještě nepatří / jen zmínka.

##### Herní skupiny — chybí jako celek
- **Suroviny** — katalog, hustota, palivo, těžba/nástroje, světový zdroj (`BunkaTerenu`, vodní těleso)
- **Rostliny** — taxonomie, `UzitkovaKategorie`, instance vegetace, `ParametryVegetace`, produkty ≠ suroviny
- **Živočichové** — taxonomie, `Role`, list druhu (`TypMasa`, ochočení, `Nebezpecnost`, denní aktivita…), zjednodušená AI zvěře (t1180)
- **Prostředí** — terén, iso kamera, den/noc, počasí, render distance, vodní tělesa
- **Postava** — pohyb, dosah, inventář/`Nosnost`, `UrovenPostavy`, sloty vybavení
- **Nářadí** — typ + `KvalitaMin`, opotřebení, `ruka`, obsluha dovedností
- **Vybavení** — sloty, batoh, šití
- **Budovy** — účel, části/materiál, obyvatelé, izolace, údržba, stanice, plán vs volná stavba
- **NPC** — `PrioritaPotreb`, peníze, rozvrh, rodina↔domov, učení, odchod/příchod, SpecialniNPC, trh
- **Nestvůry** — teritorium, nájezdy, `StrachZ`; Zranitelnost/Ochočení/Manévrování → [Zranitelnost](M11_boj/M11_boj.md#zranitelnost) (částečně)
- **Zbraně** — tabulka útočného čísla, útočnosti a obranného čísla **dodat**; vzorec souboje je v CombatSnapshot. Kódy A–P a dosah dál otevřené
- **Výrobky** — recepty, `UrovenMin`, lektvary/nápoje, efekty
- **Obchod** — směna, cena (kvalita×vzácnost), měna, služby včetně učení

##### Společné bloky — chybí / jen odkaz
- **Kvalita** — `Kvalita`/`KvalitaZaklad`/`SkoreCinnosti`; `default + minihra + strop`; lifecycle (sklizeň→výrobek→opotřebení→oprava); multi-skill/multi-tool; cena v Obchodu
- **Dovednosti** — katalog skupin, fond `atribut × (5 + floor(UrovenPostavy/2))`, zkouška bez dovednosti, **Učení** (strop = učitel−5, cena/doba, NPC)
- **Pěstování** — zemina/pH, spon, výnos, semena, klima, sezóny, les vs pole…
- **Chov** — krmivo, ustájení→Budovy, březost, produkce (mléko/vejce/vlna…)
- **Výživa (potravina)** — kJ/100 g, makra, `Jed*`, `Efekty`, trvanlivost/kazivost, `StavUpravy`, `JedlaCast`
- **Části** — plná tabulka (`DovednostOdhaleni`/`Ziskani`, `UrovenMin`, `VytaznostPct`…) — princip v Harvesting ano

##### ZivaBytost / Postava — nesoulad nebo mezera
- **Vlohy**, **Zrucnost** (← obratnost), **Vlastnosti** (`pile`/`lenost`…), mapování `Povaha`/`RysyPovahy` ↔ Personality
- **Statecnost / Frustrace / Stud** jako uložené 0–100 ve ZivaBytost vs vrstvy Psychology — sladit
- **Únava** oficiálně uložená vs u nás **dopočítaná** — sladit
- **Stres / Štěstí** — jen směrování na Mood; chybí sémantika 0–100 a podmnožina u zvěře
- Semantic efekty atributů (síla→nosnost, odolnost→životy…) — máme jen bonusovou tabulku
- Strop atributů u **zvířat**; druhová `Inteligence` / `Nebezpecnost` / `StadniChovani` ↔ entity
- NPC **PrioritaPotreb** (přežití → bezpečí/spánek → práce → sociální) — katalog Needs bez pořadí

##### Už v osnově jako „zatím ne“
Health (nemoci/bolest), Reproduction biologie, Memory/Learning/Motivation/DecisionMaking, Communication, Cooperation, Mental Health (detail), Mana tabulka, Needs gaps (termo, dýchání…).

#### Entita
