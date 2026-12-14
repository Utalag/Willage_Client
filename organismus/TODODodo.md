# TODODodo — checklist datového modelu

Co doplnit a dospecifikovat. Rozcestník modelu: [Organismus.md](Organismus.md); moduly (jeden soubor na modul): ve složkách `M01_identita/` až `M20_chov/`; společné: [Spolecne.md](Spolecne.md).

Stav oblastí: **1 pole odsouhlasena (2026-12-06)**. **2–8 kostra.** Spolecne zmapované do modelu (viz [Spolecne.md](Spolecne.md) → Mapování Spolecne).

## 0. Architektura

- [x] Odsouhlasit `SpeciesDefinition` / `AnimalGenetics` / `AnimalInstance` — **odsouhlaseno 2026-12-05 (Jan)**
  Tři skupiny dat: **druh** = definice entity (sdílená, neměnná, JSON profil); **genetika** = individuální korekce vůči druhu (vrozené, po celý život stejné; zatím prázdný slot); **jedinec** = herní data (měnící se stav, v simulaci komponenty).
- [x] Odsouhlasit schéma parametru (`Owner`, `Storage`) — **odsouhlaseno 2026-12-05 (Jan)** — zatím jen jako dokumentace, ne runtime struktura
- [x] Napojení na Spolecne Moduly/Tvor (`ModuleSet`, jádro zvěře) — návrh v Organismus.md
- [ ] Vzorec dědičnosti (`OrganismGenetics`) — není; **odloženo** (2026-12-05, Jan)
- [x] Odsouhlasit seznam modulů (M1–M16) a konvenci definice/genetika/instance — **odsouhlaseno 2026-12-05 (Jan)**, M3 doplněn o mentální potřeby; rozložení parametrů se dál ladí (návrh Willage-ideas) — viz [Moduly_navrh.md](Moduly_navrh.md); `Animal*` v `Organismus.md` se přejmenují až potom — **provedeno 2026-12-05** (viz níže)
- [x] Zobecnit na lidi a nestvůry — **rozhodnuto 2026-12-05 (Jan, t1282u / t1283u)**: model je **obecný organismus**, skládaný z **modulů**, a bude se v čase ladit. Lidé a nestvůry jsou v rozsahu už teď (dřív: „teď mimo rozsah“, odloženo).
  **Záznam rozhodnutí (obecný organismus a moduly):**
  - Obecné objekty `OrganismDefinition` (definice), `OrganismGenetics` (genetika) a `OrganismInstance` (jedinec) **místo** `Animal*`. Přejmenování textu v `Organismus.md` až po odsouhlasení seznamu modulů.
  - Parametry se dělí do **modulů**. Každý modul nese **všechny tři skupiny dat**: část definice (druh), genetickou korekci a část jedince.
  - Entita = **sada modulů** (`ModuleSet`), navazuje na [Moduly](../docs/Resources/Spolecne/Moduly_PARAMETRY.md) a [Tvor](../docs/Resources/Spolecne/Tvor_PARAMETRY.md); katalog modulů se nekopíruje.
  - Simulace (`Willage.Sim`) je **důkaz funkčnosti** a zdroj poznatků, neomezuje model. Seznam modulů a rozložení parametrů se **mohou měnit** (moduly přibývat, parametry se přesouvat).

- [x] Kanonická jména typů a polí: anglické objekty modelu (`AnimalInstance`, `HungerState`) vs česká pole ve `Spolecne` a v jádru simulace (doplněno Willage-ideas) — **odsouhlaseno 2026-12-05 (Jan)** (podle doporučení)
  Doporučení (návrh): typy v Organismu nechat; držet mapovací tabulku na Spolecne a na komponenty; nová pole pojmenovat jednou a nepřekládat celý sešit najednou.
- [x] Zdroj pravdy vůči `Spolecne/*`: model jen odkazuje, nebo drží kopii polí (doplněno Willage-ideas) — **odsouhlaseno 2026-12-05 (Jan)** (podle doporučení)
  Doporučení (návrh): `Spolecne/*` zůstává autoritou společných bloků; Organismus odkazuje a přidává jen pole organismu, tabulky nekopíruje.
- [x] Minimální podmnožina vrstev pro první entity (laň, zajíc, vlk, vesničan) (doplněno Willage-ideas) — **odsouhlaseno 2026-12-05 (Jan)** (podle doporučení)
  Doporučení (návrh): identita a skupiny, BodyMetrics, fyziologie (hlad / žízeň / spánek a sazby), NeedProfile, vnímání (rádiusy), pohyb, startovní činnosti, DietType, ActivityPeriod; psychologie / sociální vztahy / boj / chov / genetika jen jako prázdné sloty nebo mimo první listy.
- [x] Rozdělit `Organismus.md` na menší soubory a sloučit duplicitní vrstvu Datový model / Katalog parametrů (doplněno Willage-ideas) — **odsouhlaseno: až po odsouhlasení tvaru a jmen** (2026-12-05, Jan)
  Doporučení (návrh): ano, až po odsouhlasení tvaru a jmen; jedna kopie fyziologie a Needs.
- [x] Přejmenovat `Animal*` → `Organism*` a rozdělit `Organismus.md` na soubory podle modulů (otázka 11) — **odsouhlaseno 2026-12-05 (Jan, t1301u), provedeno 2026-12-05**
- [x] Závislosti modulů — **odsouhlaseno 2026-12-05 (Jan, t1317u):** každý modul deklaruje povinné a volitelné závislosti; chybí-li povinný, entita se nesestaví (chyba při načtení druhu, ne za běhu); chybí-li volitelný, modul pracuje s menším kontextem. Pořadí výpočtu ze závislostí. Ukládání má každý modul vlastní; chybějící modul ve starém uložení dostane výchozí hodnoty z definice druhu. Uložená entita obsahuje jen seznam svých modulů a jejich data; při načtení se sestaví jen tyto moduly. Viz [Organismus.md](Organismus.md#závislosti-modulů).
- [x] Úložiště — **odsouhlaseno 2026-12-05 (Jan, t1318u):** zatím JSON a in-memory paměť, později databáze na serveru.
  **Návrh, čeká na potvrzení:** přístup k úložišti za rozhraním `IEntityStore`.
- [x] Jeden vlastník hodnoty — **odsouhlaseno 2026-12-05 (Jan, t1319u):** každou hodnotu vlastní právě jeden modul; jen ten ji ukládá a mění; ostatní čtou přes rozhraní nebo vyvolají definovanou operaci (např. `PridejUnavu(body)`). Viz [Organismus.md](Organismus.md#vlastnictví-hodnot).
- [x] Hranice M14 vůči oblasti Resources — **odsouhlaseno 2026-12-05 (Jan, t1320u):** M14 si nechá stav těla po smrti a potenciál částí; katalog materiálů, postupy a výtěžnost jdou do [Resources](../docs/Resources/Resources/README.md).

  `Organismus.md` je teď jen rozcestník; každý modul má vlastní soubor ve složkách `M01_identita/` až `M20_chov/`, společné části jsou v [Spolecne.md](Spolecne.md) (tam je i tabulka přejmenování). [Moduly_navrh.md](Moduly_navrh.md) zůstává jako záznam diskuse.
- [x] Hierarchie oblast → modul → datový blok → rozhraní — **odsouhlaseno 2026-12-05 (Jan, t1316u)**. Viz [Organismus.md](Organismus.md#hierarchie-oblast-modul-datový-blok-rozhraní).
- [x] Složky oblastí — **odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage):** `Moduly/` se přesunulo do `M01_identita/` až `M20_chov/`, každá složka má `CHECKLIST.md`.
- [x] Kontrola závislostí — **odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage):** povinné závislosti se kontrolují už při načtení druhu, ne jen v `Compose`; cyklus přes volitelnou závislost je chyba.
- [x] Princip implementace — **odsouhlaseno 2026-12-05 (Jan, t1303u)**
  Každý modul má v C# vlastní rozhraní (definice, genetika, instance a výpočet výsledných hodnot). Ostatní systémy (simulace, boj, UI) pracují s organismem jen přes tato rozhraní a přes fasádu entity, nikdy přímo s daty modulu. Navazuje na `ModuleSet` ve [Spolecne/Moduly](../docs/Resources/Spolecne/Moduly_PARAMETRY.md).

## 1. Identita a herní skupiny

- [x] Biologickou taxonomii (čeleď, kmen…) **neukládat** — jen druh + `OrganismTags`
- [x] Pole M01 — **odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage):** druh má jen šestici název, štítky, nebezpečnost, délka života, vzácnost, potravní hladina; jedinec jméno, pohlaví (včetně bez pohlaví) a věk. Viz [M01](M01_identita/M01_identita.md).
- [x] `identita` je povinná pro každou entitu — **odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage)**
- [ ] Odsouhlasit startovní `OrganismTagCatalog` (`prace`, `dravec`, `humanoid`, `lovna_zver`, `hrozba`, …)
- [ ] Mapování Resources `Role` ↔ `OrganismTags` (1:1 nebo více značek)
- [ ] Odsouhlasit enumy (`Sex`, `LifeStage`, …) — `Sex` je zatím **pracovní enum**, doladí se později (odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage))
- [ ] Prahy `LifeStage` z `AgeDays` podle druhu
- [ ] `tlupa` → `SocialStructure` (Family vs Herd)
- [ ] DietType navíc vs jen tři hodnoty
- [ ] `Cathemeral` vs Resources `Aktivita`
- [ ] Váha výskytu (hlavní vs vzácný)

## 2. Biologie

- [x] Rozsah atributů: škála 1 až 40 pro všechny, zvířata čtyři atributy (Jan, 2026-12-06, viz M02)
- [ ] Kotvy významu atributů kromě Síly (vzor DD **kůň**: Odolnost 10, Inteligence 1). Laň bojový řádek **nemá**
- [ ] Bestiář DD je podmnožina modelu — doplnit u koně potřeby, social, části; nerozšiřovat model na 12 polí bestiáře
- [x] `SizeClass` A0–E + rozměry/hmotnost (`BodyMetrics`) — 1 sáh = 1 m, 1 coul = 1 cm
- [ ] Pravidlo dopočtu `SizeClass` z výšky/délky; nosnost ↔ Síla
- [x] `MovementConfig` + `CombatSnapshot` + `VitalityLevel` 1:1 (ze Spolecne Tvor) — pole navržena
- [x] `TamingProfile` / `LootProfile` (moduly `ochoceni` / `korist`) — pole navržena
- [x] Vzorec útočného čísla, útočnosti, obrany a zranění (tahový boj)
- [ ] Tabulka zbraní (útočné číslo, útočnost, obranné číslo) — dodá se zvlášť; zvíře použije stejná pole u tesáků / drápů / kopyt
- [x] Útok, obrana i iniciativa: základ + hod **k6**, vyšší iniciativa začíná nebo volí akci
- [x] Shoda iniciativy: vyšší Obratnost, pak vyšší Síla
- [ ] Z čeho je základ `Initiative` před hodem k6
- [x] Cílový bojový systém — **odsouhlaseno 2026-12-05 (Jan, t1293u):** viz [M11](M11_boj/M11_boj.md) (boj v kolech ~1–2 s herního času, která běží sama v reálném čase; iniciativa, útok, obrana, zranění podle logiky DrD; zvěř bojuje stejnými pravidly, lov = boj; mimo dohled hráče zjednodušené statistické vyhodnocení; tahový režim s pauzou později jako volba hráče se stejnými pravidly). Související odškrtnuté položky výše: vzorec útočného čísla, útočnosti, obrany a zranění; útok, obrana i iniciativa = základ + hod k6; shoda iniciativy: vyšší Obratnost, pak vyšší Síla.
- [ ] Postupné zapojení boje do simulace (kdy režim začíná, jak se kola zapojí do jádra): (doplněno Willage-ideas)
  Doporučení (návrh): u zvěře zatím jednoduchý výsledek lovu (dostižení = smrt nebo útěk), dokud nebude samostatný blok souboje.
- [ ] Čísla pohyblivosti / vytrvalosti; preset zranitelnosti „zvíře“
- [ ] Co určuje hod v pásmu životů **1–6** za úroveň (vs životaschopnost)
- [ ] Násobiče zranitelnosti pro stupně 33–40; násobič útoku vs bonus atributu nesplést
- [x] Únava: uložená (`ZivaBytost`) vs **dopočítaná** — sjednotit oficiálně — **odsouhlaseno 2026-12-05 (Jan, t1288u, t1292u, t1306u, t1307u):** ukládají se **body únavy**; stupeň a postihy atributů se z nich dopočítávají (5 stupňů, každý má tolik bodů, kolik je stupeň Odolnosti / vytrvalost; výdrž při sprintu je samostatný krátký zásobník; simulace čte jen stupeň a body; tvorové s inteligencí 2 a méně nedostávají snížení inteligence). Škála 0–100 je stav ověřené (staré) simulace, ne cílový model. Detail: [M03](M03_potreby_vyziva/M03_potreby_vyziva.md).
- [ ] Které z veličin Sleep / Energy / Nutrition / MaxEnergy jsou v první verzi entity povinné vedle únavy (doplněno Willage-ideas)
  Doporučení (návrh): únava je už rozhodnutá (uložené body, dopočítaný stupeň — viz položka výše). Sleep jako deficit 0–100 v první verzi; Energy / Nutrition / MaxEnergy až když bude dlouhodobá výživa a hladovění. Dopočítaná `Fatigue = MaxEnergy − Energy` je tímto rozhodnutím o únavě nahrazená a do první verze nepatří.
- [x] `AnatomyPart` pole z Casti — v Biologii
- [x] Vazba Kvalita / Zdroje / šarže materiálu při získání části
- [ ] Termoregulace, dýchání, vylučování, bolest
- [ ] Mana u živočichů (default 0)
- [ ] Sémantika atributů (síla → nosnost) — mimo tabulku bonusů
- [ ] Převod DD Ochočenost 7 → `TamingDifficulty`; křivka `TamingProgress`

### 2b. Fyziologie — čas, hlad, žízeň, trávení

Detail: [M03 — Fyziologie](M03_potreby_vyziva/M03_potreby_vyziva.md#fyziologie--čas-hlad-žízeň-trávení).

- [x] Oddělit Hunger / Thirst / Digestion / Metabolism
- [x] Časová škála: 1 herní den = 24 reálných minut (`TimeScale = 60`)
- [x] Trávení: jednoduchý zásobník
- [x] Druhové sazby: **společný základ + druhové modifikátory**
- [ ] Odsouhlasit pole ve Fyziologii + enumy `HungerLevel` / `ThirstLevel` / `DigestionStatus`
- [x] `FoodNutrition` ze Spolecne Vyziva (vč. Jed*, Efekty, kazivost) → Digestion intake
- [ ] Čísla BaseDefaults (šablony diet / velikost)
- [ ] Modifikátory pro kůň / jelen / vlk
- [ ] Důsledky prahů žízně
- [ ] Teplotní modifikátor ztrát vody
- [ ] Spánek: `r, k` na stejném WorldTime
- [ ] Offline skok Δt (analytika / dělený krok)

## 3. Needs

- [ ] Mapování `NeedId` → `Hunger.Value` / `Thirst.Value` (bez druhé kopie)
- [ ] Priorita potřeb zvířete (t1180) vs váhy `NeedProfile`
- [ ] Decay spánku a dalších Basic potřeb (žízeň sazby ve fyziologii)
- [ ] Které potřeby jsou jen drive bez uložené veličiny

## 4. Psychologie

- [x] Mapování ZivaBytost (`Povaha`, `RysyPovahy`, `Vlastnosti`, `Vlohy`, `Statecnost`, `Stres`, `Stesti`, …) — pole v Psychologie
- [x] Vzorec `Effective = clamp(Innate + Acquired)` — odsouhlaseno 2026-12-05 (Jan, t1299u): vrozená + získaná část, omezeno na rozsah rysu
- [ ] Profil emocí / stavů druhu (podmnožina u zvěře)
- [ ] Sjednotit škálu `Stesti` (0–100) vs Happiness (−100…100)
- [ ] Pole `MentalHealthState`
- [ ] Mood faktory jako data (`MoodFactorCatalog`)
- [ ] Zda zvěř vždy zapojuje `Conviction`

## 5. Social

- [ ] Friendship a Love: skóre, typ, nebo obojí
- [x] Kolik vztahových skóre na hranu v první verzi (katalog má 10 os; tenká paměť typicky 2–3) (doplněno Willage-ideas) — odsouhlaseno 2026-12-05 (Jan, t1299u): tři skóre náklonnost, důvěra, strach; postavení ve skupině je samostatná osa
- [x] Rozdělit `RelationshipType` (typ vazby zvlášť, rivalita / nepřátelství zvlášť) — **odsouhlaseno 2026-12-05 (Jan, t1322u):** vztah = typ vazby (více najednou: rodič, potomek, sourozenec, partner, člen smečky/stáda, známý, pán) + hodnocení (tři skóre; postavení ve skupině samostatná osa) + konflikt (žádný, rivalita, nepřátelství, otevřený konflikt), kombinovatelný s jakoukoli vazbou. `Bond` z M19 = hrana v M09 typu „pán“. Viz [M09](M09_socialni_vazby/M09_socialni_vazby.md).
- [ ] Které osy hierarchie platí u samotáře
- [ ] Signály komunikace (`CommunicationSignalCatalog`) — prázdné
- [x] `HerdCohesion` / `GroupDanger` / `SharedAlarm` — objekty v Social (čísla práhů chybí)
- [ ] Čísla rádiusu soudržnosti a vzorec nebezpečnosti skupiny

## 6. Reprodukce a chov

- [ ] Kdo smí být partner (pohlaví, druh, příbuznost)
- [ ] Říje / sezóna
- [ ] Rodičovská péče: Need vs stav vs aktivita
- [ ] Sladit `BrezostDny` / `PocetMladat` s `Zivocichove`
- [x] `HusbandryProfile` ze Spolecne Chov — pole navržena
- [ ] Vyplnit Husbandry u referenčních `prace` druhů (kůň, ovce, kur…)

## 7. Behavior

- [ ] Pořadí činností, když se potřeby bijí
- [ ] Minimální sada aktivit zvěře (potrava, voda, útěk, stádo, odpočinek, migrace)
- [ ] Typ cíle aktivity (entita, bod, skupina)
- [x] Kontrakt rozhodování: jedna `Action` (pipeline ano)
- [ ] Číselné váhy až po scénáři „samotný jelen“

## 8. Memory a Learning

- [ ] Decay vzpomínek
- [ ] Kapacita
- [ ] Tvar úložiště paměti: kruhový buffer pevné kapacity vs volný seznam (doplněno Willage-ideas)
  Doporučení (návrh): kruhový buffer s pevnou kapacitou (návrh 8 záznamů na jedince).
- [ ] `MemoryKindCatalog` — nechat otevřený
- [ ] Učení dovedností hráče (učitel − 5) sem nepatří
- [ ] Posun whitelist/blacklist přes paměť a vztahy

## 9. Vnímání (Spolecne Všímavost)

Detail: [M04 — Vnímání](M04_vnimani/M04_vnimani.md#vnímání--všímavost).

- [x] `PerceptionProfile` / `PerceptionState` + seznamy — návrh polí
- [ ] Čísla rádiusů / úhlů / % pro vlk, jelen, kur
- [ ] Prahy `AwarenessPhase` a vzorec síly podnětu
- [ ] Vzorec priority `InterestList`

## Spolecne — stav průchodu

- [x] ZivaBytost → Fyziologie + Psychologie
- [x] Moduly / Tvor → ModuleSet, vitalita, přesvědčení, pohyb, boj
- [x] Všímavost → Vnímání
- [x] Výživa → FoodNutrition
- [x] Části → AnatomyPart
- [x] Chov → HusbandryProfile
- [x] Kvalita / Zdroje / Materiály → hranice (Harvesting), ne stav organismu
- [x] Pěstování → **mimo** model živočicha

## 10. Preference

Detail: [M07 — Preference](M07_preference_rozvrh/M07_preference_rozvrh.md#preference-a-návyky).

- [x] Společná `PreferenceEntry` a vrstvy druh / genetika / zkušenost
- [x] Potrava, úkryt (`Habitat` / `Shelter` / `HomeSite`), spánek, vyměšování
- [x] Biologie má přednost před chutí (`DietType`, `Jed*`, hlad)
- [ ] Čísla vah a příklady pro vlka a jelena

## 11. Návyky a rytmus

- [x] `HabitState` oddělený od preference
- [x] `CircadianProfile` zpřesňuje `ActivityPeriod`; `Sleep` ≠ `Rest`
- [ ] Okna bdělosti pro denní / noční / soumračný druh

## 12. Události

- [x] `WorldEvent` / `PerceivedEvent` / `KnownEvent` / `InternalEvent`
- [x] Záznam události a kategorie katalogu
- [ ] Kdo smí událost převést z World na Perceived (práh vnímání)

## 13. Reakce na události

- [x] `EventReactionProfile` → emoce, `MoodFactorCatalog`, paměť, motivace
- [x] Nálada nemění akci přímo
- [ ] Tabulka reakcí pro jelen a vlk (predátor, potrava, narušení spánku)

## 14. Znalosti a AI Context

Mimo simulaci zvířete. Hranice pro pozdější NPC.

- [x] NPC nezná globální stav; do řeči jde výběr, ne surová instance
- [ ] Objekty `KnowledgeRecord` / `BeliefState` až s dialogem

## 15. Interakce

- [x] `InteractionProfile` a kategorie `InteractionCatalog`
- [ ] `ThreatSensitivity` nesplést s rysem strachu — ověřit na příkladu
- [ ] Konkrétní signály (varovný křik) nechat zavřené

## 16. Zdraví a životní cyklus

- [ ] `LifeCycle` řídí `LifeStage` a důsledky (tělo, potřeby, postavení)
- [ ] Zdraví, bolest, termo, dýchání, vylučování, smrt — jen sloty

## 17. Pohyb a navigace

- [x] `WorldQuery` + `Action` na `BehaviorState`; `MovementConfig` druhu zůstává
- [ ] Průchodnost z `ITeren`; pathfinding ne
- [ ] Startovní akce: voda, pití, jídlo, odpočinek, útěk, stádo

## 18. Ekologie

- [ ] `SpeciesInteraction` (predátor–kořist, konkurence, …) mimo instanci
- [ ] Potravní řetězec a sezóna

## 19. Populace

- [ ] `PopulationState` ≠ `Group`
- [ ] Migrace a úživnost oblasti

## 20. Runtime

- [x] Scheduler: co se počítá jak často — **odsouhlaseno 2026-12-05 (Jan, t1321u):** pevný deterministický tik 10 Hz zůstává; každý modul má vlastní frekvenci (událost / každý tik / ~1 s / ~10 herních minut / herní hodina–den; pomalá úroveň posunuta z ~herní minuty — odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage)). Intervaly jsou pracovní čísla k ladění; pomalé výpočty se rozkládají mezi tiky. Dnešní simulace počítá vše každý tik — to je stav jádra, ne cílový model. Viz [Organismus.md](Organismus.md#časování-modulů).
- [ ] LOD: detail / zjednodušení / populace
- [ ] Offline Δt navázat na fyziologický čas
- [ ] `LastSimulationTime` na instanci u LOD a offline Δt (doplněno Willage-ideas)
  Doporučení (návrh): `LastSimulationTime` až u LOD a offline Δt. (Cílové časování je t1321u.)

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

Budovy, obchod, suroviny, rostliny (Pěstování), nářadí, recepty, inventář a oblast [Resources](../docs/Resources/Resources/README.md) (katalog materiálů, postupy, výtěžnost; t1320u) zůstávají mimo datový model organismu. M14 si nechá jen stav těla po smrti a potenciál částí druhu.
