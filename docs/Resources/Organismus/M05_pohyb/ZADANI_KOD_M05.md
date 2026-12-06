# Zadání kódu M05 — `pohyb` (pro cloud agenta)

Větev práce: založ novou větev **z `main` `1a525f2`** (M02 + M03 už jsou v `main`; tento hash je kódová základna, ze které větvíš). Navrhovaný název: `organismus-m05-pohyb`. M04 (`vnimani`) na M05 **formálně nezávisí** a naopak (odsouhlasený zlom cyklu); oba moduly lze implementovat na oddělených větvích nebo na jedné, ale **nesmí** vzniknout závislost typů mezi `pohyb` a `vnimani`.

Zadání vychází z [M05_pohyb.md](M05_pohyb.md) (**horní část**: Účel, Definice, Instance, Způsoby pohybu, Vazba na únavu, Tabulka dat, Rozhraní, Závislosti a časování, Odsouhlasená rozhodnutí). Historický a DrD materiál ber jen jako inspiraci tam, kde ho horní část výslovně potvrzuje; **platí herní rychlosti a násobiče z „Tabulky dat“** (rozhodnuto 2026-12-06, Jan, DM 06:21). Zdrojový podklad pro orientaci (mimo repo, do klienta ho nekopíruj): `mechaniky/organismus-m04-m05-herni-navrh.md` (Willage-source).

Toto zadání **jen implementuj**. Cloud agenta nespouštěj znovu, do `main` nemergeuj, nepushuj na `main`. Žádné GitHub Actions ani CI. Docs (`*.md` ve složkách M01 až M06) **neměň**; nesrovnalost nebo mezeru napiš do README modulu jako otevřenou.

Nejdřív **prostuduj existující kód** na `main` `1a525f2` (`cs/Willage.Organism`: `IOrganismModule`, `ModuleSet`, `ModuleGraph`, `OrganismFacade`, `OrganismDefinition`, `ComposeException` / `ComposeError`, `ModuleCadence`, `ModuleIds`, M01–M03, zejména `IPotreby.FastestAllowedMovement`, `BeginSprint` / `EndSprint`, `FatigueStage`, enum `AllowedMovement` a `ActivityKind`, `ReferenceCreatures`). Nepřepisuj, co už existuje. Teprve potom piš kód.

## Cíl

Doplnit obecný model organismu o modul M05 `pohyb`:

- definice druhu (rychlosti způsobů v m/s v **reálné** sekundě, násobiče sprintu / poklusu / plazení, nabízené způsoby, štítek skupiny);
- instance jedince (poloha X, Z, směr těla v 8 směrech 2D, aktuální způsob, cíl);
- krok po terénu každý tik s binární průchodností a omezením způsobů podle únavy z M03;
- dostižení jako fyzika rychlostí a sprintového zásobníku (M05-4 A).

Modul **nehledá trasu** a **nevybírá**, kam a proč se jde — to dělá M06 nebo vstup hráče; `pohyb` záměr provádí. Výsledek musí jít složit s M01 a M02 (a volitelně M03) přes `OrganismFacade` / `OrganismDefinition`, bez drátování na konkrétní druhy v produkčním kódu.

## Rozsah

### V rozsahu

- Typy a rozhraní `IMovement` / `MovementModule` / `SpeciesMovement` (vzor M01–M03). Jména typů doplňuje implementace; tato anglická jména jsou pracovní, drž se jich.
- Pole definice: `MovementGroup`, `SneakSpeedMS`, `WalkSpeedMS`, `RunSpeedMS`, `SprintSpeedMult`, `TrotSpeedMult`, `CrawlSpeedMult`, `AvailableModes`. **Ne** `Endurance`, **ne** `Mobility`, **ne** `Maneuvering` (M05-1 A).
- Instance: `PositionX`, `PositionZ`, `Heading` (8 směrů 2D), `MovementMode`, `MoveTarget`. `GroundHeightM` modul nevlastní (dodá argument / systém světa, v první verzi může zůstat mimo). `GetAllowedModes` a `GetEffectiveSpeed(mode)` jsou dopočtené.
- Operace: `SetMode`, `MoveToward`, `MoveAway`, `Stop`, `SetPosition` (jen pro přemístění systémem světa / testem). Krok po terénu dělá modul sám každý tik; terén dostane jako argument (`ITerrainSurface` nebo stejně úzké rozhraní v této knihovně: `IsPassable(x, z)`). Modul světu nesahá.
- Průchodnost v první verzi jen binární („není moře“). Když přímý krok není průchozí, zkus odchylky ±45° a ±90° (jako `KrokPoTerenu` v simulaci). Trasu nehledej. Krok nikdy nepřekročí zbývající vzdálenost k cíli.
- Vazba na M03: čti `IPotreby.FastestAllowedMovement` a stupně únavy; při sprintu volej existující **`BeginSprint` / `EndSprint`** (v kódu M03 už jsou — nové API `UseSprint` nezaváděj). Bez `potreby` jsou povoleny všechny `AvailableModes`.
- Úprava `OrganismDefinition` / `ModuleIds` / `OrganismFacade` jen tam, kde je to nutné (vzor `SpeciesNeeds`).
- Testovací data pěti tvorů v `ReferenceCreatures` (existující data z `1a525f2` beze změny; k tomu rychlosti a způsoby).
- Aktualizace `cs/Willage.Organism/README.md` a XML komentářů (česky).

### Mimo rozsah

- **Hledání trasy** (pathfinding). M06 uvádí „trasu nepočítáme“.
- **Kolize mezi tvory.** Stopa těla v buňkách (stojící i ležící) je **jen grafika** (M02 / Game Art Director) a není vstupem výpočtu (M05-1 A).
- Plavání, šplhání, skoky. `Mobility`, `Maneuvering`. Druhá „vytrvalost pohybu“.
- Násobiče povrchu, svahu, počasí, nákladu a zranění (M05-3 A) — později jako jeden součin, výchozí 1,0. **Zákaz sprintu při velkém naložení** až bude `inventar` (M17); modul `inventar` teď není, pravidlo nezaváděj a nosnost nevymýšlej. Volitelná závislost `inventar` / `zdravi` smí být v deklaraci (string id, vzor `emoce_nalada` v M03), ale bez chování.
- **Vzdání honu** (poloměr, doba, únava) patří do **M06**. Fyzika na přímé linii z těchto rychlostí vždy skončí dostižením — to je záměr M05-4 A, v M05 hon neukončuj.
- **Bezpečné vzdálenosti útěku** patří do **M06**, nejsou pole M05 ani M04. Do dat pohybu je nedávej.
- Grafika a animace **neblokují jádro**: sady klipů, plížení laně a zajíce (návrh: zpomalená chůze se sníženým tělem jako u vlka), kresba 8 směrů (návrh 5 kreslených + 3 zrcadlené). V kódu M05 nic z toho nedělej; logické způsoby stačí. V README zmiň jako mimo rozsah.
- `ReportActivity` do M03 **nevolá** `pohyb`. Úroveň činnosti `A` hlásí ten, kdo nastavuje způsob (M06 / hráč). `pohyb` volá ven jen `BeginSprint` / `EndSprint`.
- Genetika (`pohyb.genetika`) je prázdný slot, nic nevytvářej.
- Merge do `main`, GitHub Actions, NuGet, Godot, nové produktové rozhodování za Jana.

## Závazná rozhodnutí (Jan, t1273u, t1292u, t1306u, 2026-12-05 až 2026-12-06)

1. **M05-1 A** (2026-12-06, 04:23 Europe/Prague): první verze je poloha a směr v `pohyb.instance`, způsob a cíl, krok každý tik, rychlosti v m/s v reálné sekundě (t1273u), průchodnost „není moře“, omezení způsobů podle únavy z M03. `Endurance` z definice odpadá (duplicita s M02/M03). `Mobility` a `Maneuvering` v první verzi nejsou. Bez trasy, bez kolizí mezi tvory, bez plavání / šplhání / skoků.
2. **M05-2** a herní čísla (2026-12-06, 06:21 Europe/Prague): rychlosti jsou herní hodnoty v měřítku scény; platí **celý** herní návrh Willage-source. Chůze a plížení bez zmenšení (k = 1); běh a sprint = reálné × **0,6** i u člověka a skřeta; sprint vlka × **1,6** (10,4 m/s). Čísla skřeta jsou herní, bez zdroje. Reálná data, stav jádra simulace i vzorec [D4] jsou jen reference.
3. **M05-3 A** (2026-12-06, 04:23): v první verzi jen binární průchodnost + únava (a zákaz sprintu při velkém naložení, až bude náklad). Ostatní násobiče později.
4. **M05-4 A** (2026-12-06, 04:23): dostižení je fyzika rychlostí (`Run` vs `Run`, `Sprint`) a sprintového zásobníku M03; skupiny pohybu jsou **štítky bez herní váhy**. Vlk v první verzi zůstává skupina „zvěř“, ne „šelma“.
5. **Otáčení 8 směrů (2D)** (2026-12-06, 04:23). Pole `Heading` a výseč zraku v M04 se podle toho ladí; typ `Heading` žije v tomto modulu, M04 dostane úhel jako primitivum od volajícího.
6. **Pracovní id polí, graf závislostí, kadence a povinnost modulu** jsou **pracovní řešení, Jan potvrdil k použití**. Použij je tak, jak jsou v docs a v tomto zadání. Nejsou blokující otevřenou otázkou.
7. **Hranice vlastnictví** (t1319u): polohu, směr, způsob a cíl ukládá jen tento modul.
8. **Závislosti** (pracovní řešení, Jan potvrdil k použití): povinné `identita`, `anatomie`; volitelné `potreby`, `atributy`, `zdravi`, `inventar`. `vnimani` **není** závislost. Terén není závislost modulu, jde argumentem kroku. `potreby` na `pohyb` nezávisí (aktivita `A` jde operací od volajícího).
9. **Kadence** (pracovní řešení, Jan potvrdil k použití): `CadenceKind.EveryTick` — `ModuleCadence.EveryTick`. Rychlost je v metrech za reálnou sekundu; při `TickHz` 10 je krok `rychlost × (Δtiky / 10)` metrů. Potřeby běží v herním čase, pohyb v reálném (t1273u).
10. **Povinnost modulu** (pracovní řešení, Jan potvrdil k použití): `pohyb` je povinný pro tvory, kteří se přesouvají (všechny první entity); entita bez pohybu (kámen, strom) ho mít nemusí. Pro `cinnosti` je `pohyb` volitelná závislost — modul činností zde nevzniká.

## Veřejné rozhraní, Id, vlastnictví, závislosti, kadence

### Id modulů a povinnost

- `ModuleIds.Movement = "pohyb"`.
- Deklarace: povinné `ModuleIds.Identity`, `ModuleIds.Anatomy`; volitelné `ModuleIds.Needs`, `ModuleIds.Attributes`, plus string id `"zdravi"`, `"inventar"` (moduly ještě nejsou, stejný vzor jako `"emoce_nalada"` v `PotrebyModule`).
- `OrganismDefinition.Load`: volitelný argument `SpeciesMovement? movement = null` a kontroly jako u `SpeciesNeeds` (včetně: `pohyb` vyžaduje anatomii druhu).
- `IMovement` čte `IPotreby?` jen když je v sadě; `OrganismFacade.Compose` hlídej stejný objekt potřeb, je-li přítomen (vzor `IVyziva` vs `IPotreby`).

### Vlastněné hodnoty (klíče `snake_case`)

Pracovní klíče (Jan potvrdil k použití), např. `position_x`, `position_z`, `heading`, `movement_mode`, `move_target`. Dopočtené (`GetAllowedModes`, `GetEffectiveSpeed`) do `OwnedValues` nepatří.

### Způsoby a směr

Logické způsoby (enum např. `MovementMode`): `Sneak`, `Walk`, `Trot`, `Run`, `Sprint`, `Crawl`. Stání je `Stop()` / žádný přesun, ne nutně další způsob — pro M04 ho volající mapuje na činnost „stání“.

Rychlosti:

- plížení = `SneakSpeedMS`;
- chůze = `WalkSpeedMS`;
- poklus = `WalkSpeedMS × TrotSpeedMult`;
- plazení = `SneakSpeedMS × CrawlSpeedMult` (rozhodnutí Jana 2026-12-06: plazení je nejpomalejší, pod plížením). `CrawlSpeedMult` = 0,5 je **pracovní hodnota**; později se rychlosti odvodí z pohyblivosti (základ druhu + 2 × bonus za sílu + bonus za obratnost).
- běh = `RunSpeedMS`;
- sprint = `RunSpeedMS × SprintSpeedMult`.

Druh nabízí jen `AvailableModes`. Chybějící způsob se nahradí nejbližším pomalejším. V testovacích datech pěti tvorů jsou čísla pro všechny logické způsoby — zařaď je do `AvailableModes` (animace je mimo rozsah).

`Heading8` (nebo ekvivalent): 8 hodnot po 45° (např. `North = 0` …). Při kroku se směr **přichytí** na jeden z osmi. Exponuj i úhel ve stupních, ať M04 / testy nemusí typ přebírat.

Omezení z M03 (`AllowedMovement` / `FastestAllowedMovement` a tabulka t1306u):

| Stupeň únavy | Povolené způsoby |
| --- | --- |
| `Rested` | všechny nabízené (včetně sprintu, pokud `BeginSprint` uspěje) |
| `Tired` | bez sprintu |
| `Exhausted` | bez běhu a sprintu; poklus smí |
| `FullyExhausted` | jen plazení |
| `Collapsed` | žádný pohyb (`AllowedMovement.None`) |

`GetAllowedModes` je průnik `AvailableModes` a tohoto stropu. `SetMode` na zakázaný rychlejší způsob **sniž** na nejrychlejší dovolený (při prázdném zásobníku sprint → běh, jak říkají docs). `SetMode(Sprint)` při přítomnosti `IPotreby` volá `BeginSprint(tick)`; přechod pryč ze sprintu volá `EndSprint(tick)`. Bez `potreby` sprint povol (všechny způsoby) a zásobník neřeš.

`ReportActivity` nevolej. Test / budoucí M06 může po `SetMode` samo nahlásit činnost.

## `pohyb.definice` — `SpeciesMovement` a tabulka rychlostí

Herní hodnoty (rozhodnuto 2026-12-06, 06:21 Europe/Prague). Jednotka m/s v reálné sekundě. Sprint v závorce je `RunSpeedMS × SprintSpeedMult` (kontrola zaokrouhlení: laň 9,3; zajíc 12,0; vlk 10,4; člověk 4,6; skřet 4,3 m/s — srovnej s násobičem, drobné zaokrouhlení uveď v testu s tolerancí, např. 0,05 m/s). Poklus v závorce je násobič × chůze, plazení v závorce je násobič × plížení.

| Pole | laň `jelen_evropsky` | zajíc `zajic_polni` | vlk `vlk_obecny` | člověk `clovek` | skřet `skret` |
| --- | ---: | ---: | ---: | ---: | ---: |
| `WalkSpeedMS` | 1,4 | 0,8 | 1,4 | 1,4 | 1,3 |
| `SneakSpeedMS` | 0,6 | 0,5 | 0,6 | 0,6 | 0,6 |
| `RunSpeedMS` | 6,0 | 8,4 | 6,5 | 2,7 | 2,5 |
| `SprintSpeedMult` (výsledný sprint) | × 1,55 (9,3) | × 1,43 (12,0) | × 1,6 (10,4) | × 1,7 (4,6) | × 1,7 (4,3) |
| `TrotSpeedMult` (výsledný poklus) | × 2,2 (3,1) | × 2,25 (1,8) | × 1,7 (2,4) | × 1,45 (2,0) | × 1,4 (1,8) |
| `CrawlSpeedMult` (výsledné plazení, × plížení) | × 0,5 (0,3) | × 0,5 (0,25) | × 0,5 (0,3) | × 0,5 (0,3) | × 0,5 (0,3) |
| `MovementGroup` (štítek bez váhy) | `zver` | `zver` | `zver` | `humanoid` | `humanoid` |

Rychlosti jsou **ruční data druhu**, ne vzorec z atributů ani z anatomie. Anatomie je povinná závislost (tělo musí existovat), ale rychlost z výšky / hmotnosti nepočítej.

Validace: rychlosti > 0; násobiče sprintu a poklusu > 1 (poklus je mezi chůzí a během — ověř `Walk × Trot < Run`, s malou tolerancí); `CrawlSpeedMult` v (0, 1), takže pro každý druh platí plazení < plížení (test pro všech pět tvorů); `SpeedOrder` má `Crawl` jako nejpomalejší; `AvailableModes` neprázdné a bez duplicit.

Dráha sprintu uvedená v docs (zásobník M03 × rychlost sprintu: laň 279 m / 30 s, zajíc 216 m / 18 s, vlk 416 m / 40 s, člověk 101 m / 22 s, skřet 69 m / 16 s) je vhodný integrační test s existujícím `SprintStaminaMax`, ne nové pole M05.

## `pohyb.instance` — `MovementModule`

Konstruktor: `SpeciesMovement`, `IIdentity`, `IAnatomy`, volitelně `IPotreby?`, výchozí poloha a směr. `Step(tick, terrain)` posune entitu, je-li zadán cíl a způsob není stání / `Collapsed`. **`Step` nevolá `IPotreby.Update`** — přepočet potřeb (včetně zásobníku sprintu) řídí volající.

- `MoveToward(target)` / `MoveAway(from)` uloží cíl (bod X, Z; případně id entity nech jako bod, který test aktualizuje — sledování živé entity patří volajícímu / M06, v1 stačí bod).
- Cíl a způsob se nastaví při změně záměru; každý tik jeden krok.
- Čas: `vzdálenost = GetEffectiveSpeed(mode) × (Δtiky / ModuleCadence.TickHz)`. `TimeScale` na pohyb **neaplikuj**.
- Po úspěšném kroku aktualizuj `Heading` na 8 směrů podle směru kroku.

## Testovací data pěti tvorů (jen testy, ne produkční kód)

V `ReferenceCreatures` doplň `SpeciesMovement` přesně podle tabulky. Identitu, anatomii, atributy a potřeby z `1a525f2` **neměň**. Skupina vlka je `zver`. Žádné herní číslo pěti tvorů nepatří do produkční logiky.

## Testy, které přidej

Nový soubor (např. `MovementTests.cs`) ve `cs/Willage.Organism.Tests`, běžec `T`. Bez Godotu, deterministicky.

Minimální sada:

1. Složení s M01+M02 (a volitelně M03): `Load` + `Compose` s `pohyb` projde; bez anatomie selže; deklarace bez `SpeciesMovement` selže.
2. Rychlosti pěti tvorů a odvozené sprint / poklus / plazení (tolerance na zaokrouhlení).
3. Krok: za 10 tiků (1 s) ujde po volném terénu přesně `WalkSpeedMS` metrů směrem k cíli; nepřekročí cíl (krátký zbývající úsek).
4. `MoveAway` zvětšuje vzdálenost od bodu stejnou rychlostí.
5. Neprůchozí pole přímo před entitou: krok zvolí odchylku ±45° nebo ±90°, pokud je volná; ze všech stran moře se nehne.
6. `Heading` po kroku je jeden z 8 směrů.
7. Únava: s `IPotreby` na stupni `Tired` nelze sprintovat; `Exhausted` povolí poklus, ne běh; `FullyExhausted` jen plazení; `Collapsed` se nehne. Bez `potreby` jsou způsoby volné.
8. Sprint: `SetMode(Sprint)` volá `BeginSprint`; po vyčerpání zásobníku přechod na běh a `EndSprint`. Integrační: člověk při sprintu 4,6 m/s a zásobníku 22 s urazí řádově 101 m.
9. Dostižení (M05-4 A, bez vzdání honu): vlk sprintem 10,4 m/s dohání laň během 6,0 m/s na přímé linii — vzdálenost klesá; po vyčerpání zásobníku vlka se rozdíl rychlostí změní podle zbylých způsobů. **Žádný test nesmí implementovat pravidlo vzdání honu ani bezpečnou vzdálenost.**
10. `SetPosition` nastaví polohu bez kroku; `Stop` zastaví.
11. Dva běhy se stejným Δt a terénem dají stejnou polohu (determinismus).
12. `MovementGroup` je v datech, na rychlost nemá vliv.

`cs/Willage.Gen.Testy` se nesmí rozbít.

## Kritérium hotovo

- `dotnet run -c Release --project cs/Willage.Organism.Tests` je zelené.
- `dotnet run -c Release --project cs/Willage.Gen.Testy` je zelené (Organism nepoužívá, ale nesmí se nic rozbít; test G-4 `ZrusVse` je občas flaky — při jediném selhání spusť znovu, viz AGENTS.md).
- Testy pusť lokálně na VM, ani jedno nepotřebuje Godot. Žádné GitHub Actions ani CI.
- `cs/Willage.Organism/README.md` popisuje M05 (volitelný modul `pohyb`, závislosti, kadence `EveryTick`, rychlosti v reálné sekundě, 8 směrů, krok a průchodnost, vazba na `FastestAllowedMovement` a `BeginSprint` / `EndSprint`, hranice vůči M06 a grafice, testovací data) a obsahuje sekci otevřených otázek z tohoto zadání.
- XML dokumentace česky, bez „TODO“ záplat a bez dočasných hacků.
- Práce jen na větvi založené z `main` `1a525f2`; nemergeuj, nepushuj na `main`, žádný force push, žádné mazání větví.

## Povinná pravidla pro agenta

- Nejdřív prostuduj existující kód na `main` `1a525f2` a znovu ho použij (kontrakt modulů, `OrganismFacade`, `OrganismDefinition`, `ModuleCadence.EveryTick` a `TickHz`, `IPotreby.BeginSprint` / `EndSprint` / `FastestAllowedMovement`, běžec `T`, `ReferenceCreatures`). Nepřepisuj, co už existuje, a nerozšiřuj M03 o nové operace, pokud stačí stávající.
- Identifikátory a testy anglicky; XML dokumentace, hlášení výjimek a README česky; Id modulů z docs (`pohyb`, `identita`, `anatomie`, `potreby`, …) jsou data, nepřekládají se.
- net9.0, bez Godotu, bez NuGet v `Willage.Organism`.
- Žádné GitHub Actions ani CI; testy jen lokálně.
- Nemergeuj, nepushuj na `main`.
- Žádná zalogovaná větev podle druhu, žádné magické konstanty pěti tvorů v produkčním kódu; rychlosti jsou data.
- Na `vnimani` se typově nenavažuj.
- Produktová rozhodnutí nevymýšlej; nejasnosti z docs zapiš do README jako otevřené a drž se sekcí níže.

## Otevřené / rozhodnutí v kódu

V docs je část věcí pořád označená „návrh, čeká na potvrzení“. **Pracovní id, graf, kadence a povinnost Jan potvrdil k použití** — drž se jich. V kódu zbytek udělej jen takto (a v README to pojmenuj):

1. **Sprintové API:** docs mluví o `UseSprint`. **Rozhodnutí v kódu:** použij už existující `IPotreby.BeginSprint` / `EndSprint`. Novou operaci v M03 nepřidávej.
2. **`Step` a potřeby:** `Step` nevolá `IPotreby.Update`; Update potřeb řídí volající.
3. **`ReportActivity`:** volá nastavovatel způsobu, ne `pohyb`.
4. **Bez `potreby`:** všechny `AvailableModes` včetně sprintu, bez zásobníku.
5. **`SetMode` nad strop únavy:** snížení na nejrychlejší dovolený, ne tichý no-op bez změny.
6. **Cíl entity:** v1 je bod (X, Z); sledování živého cíle aktualizuje volající.
7. **Konvence `Heading8`:** 0 = +Z (nebo jak zvolíš), nárůst po směru hodin po 45°; stejnou konvenci popiš v README (ať ji M04 testy mohou sdílet jako čísla).
8. **`MovementGroup`:** stringový štítek (`zver`, `humanoid`), bez vlivu na výpočet.
9. Grafika, vzdání honu a bezpečné vzdálenosti: mimo rozsah, jak je výše.

## Otevřené body pro Jana

V této verzi **není produktový bod, který by blokoval implementaci jádra M05**. Grafika (plížení laně a zajíce, kresba 8 směrů) neblokuje jádro. Pravidlo vzdání honu a bezpečné vzdálenosti útěku jsou otevřené v M06, do tohoto zadání nepatří.

Pokud by se během implementace objevila rozporná věta v historické části docs, řídí se horní část a tabulka dat; rozpor zapiš do README, čísla z tabulky neměň.
