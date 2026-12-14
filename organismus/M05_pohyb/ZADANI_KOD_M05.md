# Zadání kódu M05 — pohyblivost jedince (dodatek, pro cloud agenta)

Větev práce: pracuj na větvi **`organismus-m05-pohyblivost`** (už založená z `main` `c5b0395`; M01–M05 včetně pohybu, vnímání a docs jsou na této větvi hotové). Novou větev nezakládej, do `main` nemergeuj, nepushuj na `main`. Žádné GitHub Actions ani CI. Cloud agenta nespouštěj znovu.

Zadání vychází z [M05_pohyb.md](M05_pohyb.md), sekce „Pohyblivost jedince“ a „Odsouhlasená rozhodnutí“. Historický a DrD materiál ber jen jako inspiraci tam, kde ho horní část výslovně potvrzuje. Tabulkové rychlosti z „Tabulky dat“ zůstávají platné **pro průměrného jedince druhu**.

Toto zadání **jen implementuj**. Docs (`*.md` ve složkách M01 až M06) **neměň**, kromě krátké aktualizace `cs/Willage.Organism/README.md` (násobič *k*, `BaseMobility`, otevřené body níže). Nesrovnalost nebo mezeru napiš do README jako otevřenou.

Nejdřív **prostuduj existující kód** na této větvi (`cs/Willage.Organism`: `MovementModule`, `SpeciesMovement`, `IMovement`, `IAttributes`, `AttributeBonusTable`, `SpeciesAttributes.Baseline`, `AttributesModule.GetBonus`, `PotrebyModule.SprintStaminaMax`, `OrganismFacade`, `OrganismDefinition`, `ReferenceCreatures`, `MovementTests`). Nepřepisuj hotový pohyb (krok, průchodnost, způsoby, vazbu na `BeginSprint` / `EndSprint`). Teprve potom doplň násobič pohyblivosti.

## Cíl

Doplnit existující modul M05 `pohyb` o **individuální násobič rychlosti z pohyblivosti**:

- v definici druhu pole `BaseMobility` (pracovní hodnoty pěti tvorů);
- výpočet *P*, *b*, *b_ref* a *k* z atributů jedince a typických atributů druhu (M02);
- uplatnění *k* na efektivní rychlost **všech** způsobů v `GetEffectiveSpeed` (a tím i v `Step`);
- průměrný jedinec každého z pěti druhů zůstane na dnešních tabulkových rychlostech.

Modul dál **nehledá trasu** a **nevybírá**, kam se jde. Žádné drátování na konkrétní druhy v produkčním kódu.

## Rozhodnutí Jana (2026-12-06, 17:33 Europe/Prague) — rozhodnuto

1. Pohyblivost se zavádí **teď** jako násobič rychlostí jedince. Toto **nahrazuje** z M05-1 A větu, že `Mobility` v první verzi není, a z M05-2 výklad, že herní rychlosti se z atributů nepočítají. Tabulkové rychlosti a násobiče způsobů z M05-2 zůstávají pro průměrného jedince (*k* = 1). `Maneuvering` zůstává mimo první verzi. `Endurance` v definici pohybu zůstává vypuštěné.
2. Sklon je **asi 11 % za bod bonusu**, podle návrhu Willage-source. Ve vzorci *(b − b_ref) / 9*.
3. ~~**Obratnost zvedá jak rychlost, tak sprintový zásobník.**~~ **Zrušeno Janem 2026-12-06 17:50** – obratnost už je započtená v pohyblivosti; M03 zůstává beze změny.

**Rozhodnutý vzorec:**

- *P* = `BaseMobility` + 2 × bonus Síly jedince + bonus Obratnosti jedince
- *b* = `AttributeBonusTable.BonusFor`(*P*) — stejná tabulka jako u atributů M02
- *P_ref* = `BaseMobility` + 2 × bonus typické Síly druhu + bonus typické Obratnosti druhu (typické stupně jsou `IAttributes.Species.Baseline`, tedy `SpeciesAttributes.Baseline`)
- *b_ref* = `BonusFor`(*P_ref*). *b_ref* **neukládej** jako natvrdo zapsaná čísla pěti druhů; spočítej ho z dat, aby průměrný jedinec měl vždy *k* = 1, když `BaseMobility` sedí s typickými atributy.
- *k* = clamp(1 + (*b* − *b_ref*) / 9, 0,5, 1,5), v reálné aritmetice (ne celé číslo).
- Efektivní rychlost způsobu = dnešní tabulková rychlost způsobu × *k*.

Bonus Síly a Obratnosti ber z **`IAttributes.GetBonus`** (surový bonus jedince). **Ne** z `OrganismFacade.GetEffectiveAttributeBonus` (únava). Únava v první verzi dál jen omezuje dovolené způsoby (M05-3 A). Zpomalení přes efektivní bonusy není rozhodnuté — nezaváděj ho.

## Pracovní hodnoty (ne konečné rozhodnutí Jana)

Označ je v kódu / XML / README jako pracovní. Neměň je bez nového rozhodnutí.

| Druh | klíč | `BaseMobility` | typická Síla / Obratnost | *P_ref* | *b_ref* (jen kontrola) |
| --- | --- | ---: | --- | ---: | ---: |
| laň | `jelen_evropsky` | 12 | 14 / 15 | 16 | +2 |
| zajíc | `zajic_polni` | 13 | 3 / 17 | 8 | −1 |
| vlk | `vlk_obecny` | 15 | 12 / 15 | 17 | +3 |
| člověk | `clovek` | 11 | 11 / 11 | 11 | 0 |
| skřet | `skret` | 9 | 9 / 11 | 7 | −2 |

Základ zajíce 13 je **pracovní hodnota** (Jan, 2026-12-07 13:09 Europe/Prague); dříve byl v návrhu Willage-source 25. Typické stupně jsou data z `ReferenceCreatures` (`DeerAttributes` atd.; totéž je v tabulce typických hodnot v `M02_telo_atributy.md`). Sklon **9** a clamp **0,5–1,5** jsou rovněž pracovní hodnoty (návrh Willage-source, varianta A). Drž je na jednom místě (např. `MobilityRules`), ne jako magické konstanty rozseté ve výpočtu a v testech; v testu je smíš číst z téhož místa.

## Sprintový zásobník (M03) — zjištění, bez změny M03

Dnešní výpočet v `PotrebyModule.SprintStaminaMax`:

```text
SprintStaminaMax = Species.SprintSecondsPerPoint × (GetEndurance() + GetBonus(AttributeId.Dexterity))
```

`SprintSecondsPerPoint` je u referenčních tvorů 2 s; `GetEndurance()` je `Species.Endurance` nebo základní Odolnost jedince; bonus Obratnosti je surový `IAttributes.GetBonus` (únava zásobník nezmenšuje). Vybití a zotavení: `BeginSprint` / `EndSprint`; při sprintu se zásobník snižuje o reálné sekundy; mimo sprint při činnosti `Rest` se dobíjí rychlostí `SprintStaminaMax / SprintRecoverySeconds` (`SprintRecoverySeconds` = 120 u referenčních tvorů). Viz `PotrebyModule.ApplySprintPhysics`.

**Implementace:** M03 **neměň**. Bod 3 rozhodnutí z 17:33 je **zrušen** (17:50) — obratnost je jen v *P* / *k* v M05; zásobník sprintu zůstává dnešní vzorec M03. *k* násobí jen rychlosti v M05.

Existující integrační čísla dráhy sprintu (laň 279 m / 30 s, zajíc 216 m / 18 s, vlk 416 m / 40 s, člověk 101 m / 22 s, skřet 69 m / 16 s) platí pro průměrného jedince (*k* = 1). Tyto testy musí zůstat zelené.

## Kontrakty a místo aplikace *k*

Existující API znovu použij, nerozbij ho zbytečně.

- **`SpeciesMovement`:** přidej `BaseMobility` (celé číslo, pracovní hodnoty výše). Stávající pole rychlostí neměň. Konstruktor aktualizuj; volající v `ReferenceCreatures` a v testech doplň. `BaseMobility` nenech jako natvrdo zapsané větve podle druhu v produkční logice — je to datum druhu.
- **`MovementModule` / `IMovement`:** volitelná závislost na `atributy` už je v `MovementModule.Descriptor` (`OptionalDeps` obsahuje `ModuleIds.Attributes`), ale konstruktor dnes `IAttributes` **nepřebírá**. Doplň volitelný `IAttributes?` (výchozí `null`) a zveřejni ho na `IMovement` obdobně jako `Needs`. Bez `IAttributes` je *k* = 1 (izolované unit testy pohybu zůstanou na tabulkových rychlostech).
- **Složený organismus:** když je v sadě `IAttributes`, modul pohybu **musí** použít tentýž objekt (stejně jako fasáda už kontroluje shodu `IPotreby.Attributes`). Nenech ve `Compose` situaci, kde sada atributy má, ale pohyb je tiše počítá s *k* = 1. Doplň kontrolu do `OrganismFacade` podle vzoru potřeb.
- **Výpočet *k*:** jeden znovupoužitelný typ (např. `MobilityRules` ve jmenném prostoru `Movement`). *P* a *P_ref* počítej z `BaseMobility` a bonusů; *b* / *b_ref* přes `AttributeBonusTable`. Pokud tabulka vyžaduje `AttributeId`, přidej tenké přetížení / pomocníka pro stupeň pohyblivosti v rozsahu 1–32 (ne jako inteligenci se stupněm 0). Nové bonusy pro 33–40 **nevymýšlej**.
- **`GetEffectiveSpeed`:** dnešní tabulková rychlost způsobu (včetně `Crawl = SneakSpeedMS × CrawlSpeedMult`, `Trot = WalkSpeedMS × TrotSpeedMult`, `Sprint = RunSpeedMS × SprintSpeedMult`) krát *k*. Tím pádem i `Step` (vzdálenost = efektivní rychlost × Δt / `TickHz`) násobič použije. `TimeScale` na pohyb dál neaplikuj.
- Únava, průchodnost, `BeginSprint` / `EndSprint`, `Step` nevolá `IPotreby.Update` — beze změny.

## Mimo rozsah tohoto dodatku

- Změny M03 (zásobník, `BeginSprint` / `EndSprint`, veřejné API).
- `Maneuvering`, plavání, šplhání, skoky, trasa, kolize mezi tvory.
- Zpomalení z únavy, povrchu, nákladu, zranění, počasí (M05-3 A beze změny, kromě už rozhodnutého omezení způsobů).
- Genetický násobič (`pohyb.genetika` zůstává prázdný slot; *k* z atributů není genetika).
- Merge do `main`, GitHub Actions, spouštění dalších cloud agentů.

## Testy, které přidej

Nové testy (klidně v `MovementTests.cs` nebo vedle) ve `cs/Willage.Organism.Tests`, běžec `T`. Bez Godotu, deterministicky. Existující testy M05 musí zůstat zelené (průměrný jedinec / testy bez `IAttributes` mají *k* = 1). `cs/Willage.Gen.Testy` se nesmí rozbít.

Minimální nová sada:

1. **Průměrný jedinec, všech pět druhů:** jedinec s typickými atributy druhu (`ReferenceCreatures` Síla / Obratnost) má *k* = 1 a `GetEffectiveSpeed` u všech nabízených způsobů shodné s dnešní tabulkou (tolerance jako dosud, např. 0,05 m/s). Ověř i přes `Compose` (atributy v sadě, ne jen `MovementModule` bez `IAttributes`).
2. **Slabý a silný jedinec:** u každého z pěti druhů aspoň jedna kombinace pod typickým *P* a jedna nad ním (stupně Síly / Obratnosti v 1–32 a výsledné *P* také v 1–32). Slabý je pomalejší, silný rychlejší; *k* sedí na vzorec. Vhodné je oddělit změnu jen Síly (zásobník M03 se nemění) od změny Obratnosti (mění se *k* i zásobník — zásobník jen čti, M03 neměň).
3. **Clamp na obou koncích:** sestav kombinace s *P* v 1–32, kde surové 1 + (*b* − *b_ref*) / 9 klesne pod 0,5 a kde stoupne nad 1,5; výsledné *k* je 0,5, resp. 1,5, a rychlosti jsou tabulka × clamp. Příklad v rozsahu 1–32: člověk Síla 1, Obratnost 10 → *P* = 1, *b* = −5, *b_ref* = 0, surové *k* ≈ 0,444 → 0,5; člověk Síla 17, Obratnost 21 → *P* = 22, *b* = +5, surové *k* ≈ 1,556 → 1,5. U zajíce dolní clamp *k* při surovém *P* v 1–32 nenastane (minimum v tomto intervalu *P* = 1, *b* = −5, *b_ref* = −1, surové *k* ≈ 0,556); horní ano (např. *P* = 32, *b* = +10, surové *k* ≈ 2,222 → 1,5). Část kombinací Síla/Obratnost 1–32 teď dá *P* < 1 (ořez na 1, *k* stejně ≈ 0,556). *P* mimo 1–32 se ořeže (platí, potvrzeno Janem 2026-12-06 20:49, R-2026-12-06-29); do těchto testů clampu *k* ale dávej kombinace, kde už surové *P* leží v 1–32.
4. **Pořadí způsobů:** pro všechny druhy × relevantní kombinace atributů (průměr, slabý, silný, oba clamy tam, kde jdou sestavit s *P* v 1–32) platí Crawl < Sneak < Walk < Trot < Run < Sprint u nabízených způsobů (stejné pořadí jako dnešní `SpeedOrder`). *k* je společný, takže pořadí se nesmí zlomit.
5. **Determinismus:** jeden velký `Step` (velké Δt, volající mezitím případně posune potřeby stejně) dá stejnou polohu jako stejný čas na mnoho malých kroků (stejný terén, stejný cíl, stejný způsob). Alespoň chůze a sprint u jednoho tvora; typické atributy stačí. Čísla z existujících testů (např. člověk `Step(300)` vs. 300× `Step(1)` při sprintu) musí zůstat v platnosti u průměrného jedince.

Pomocné konstrukce jedince s jinou Sílou / Obratností stav na existujícím API M02 (`AttributesModule` / `AttributeBaseline`), ne na novém zadním vchodu.

## Kritérium hotovo

- `dotnet run -c Release --project cs/Willage.Organism.Tests` je zelené.
- `dotnet run -c Release --project cs/Willage.Gen.Testy` je zelené (Organism nepoužívá, ale nesmí se nic rozbít; test G-4 `ZrusVse` je občas flaky — při jediném selhání spusť znovu, viz AGENTS.md).
- Testy pusť lokálně na VM, ani jedno nepotřebuje Godot. Žádné GitHub Actions ani CI.
- `cs/Willage.Organism/README.md` popisuje násobič pohyblivosti (*P*, *k*, `BaseMobility`, ořez *P* 1–32 — platí, potvrzeno Janem 2026-12-06 20:49, R-2026-12-06-29) a nemaže stávající popis M05.
- XML dokumentace česky, bez „TODO“ záplat a bez dočasných hacků.
- Práce jen na větvi `organismus-m05-pohyblivost`; nemergeuj, nepushuj na `main`, žádný force push, žádné mazání větví. M03 veřejné API neměň.

## Povinná pravidla pro agenta

- Nejdřív prostuduj existující kód na této větvi a znovu ho použij. Nepřepisuj, co už existuje, a nerozšiřuj M03.
- Identifikátory a testy anglicky; XML dokumentace, hlášení výjimek a README česky; Id modulů z docs jsou data, nepřekládají se.
- net9.0, bez Godotu, bez NuGet v `Willage.Organism`.
- Žádné GitHub Actions ani CI; testy jen lokálně.
- Nemergeuj, nepushuj na `main`.
- Žádná zalogovaná větev podle druhu, žádné magické konstanty pěti tvorů v produkční logice; `BaseMobility` a rychlosti jsou data.
- Na `vnimani` se typově nenavažuj.
- Produktová rozhodnutí nevymýšlej; nejasnosti z docs zapiš do README jako otevřené a drž se sekcí níže. Zejména nevymýšlej bonusy 33–40 (výjimka v `BonusFor` je provizorium, které zatím není rozhodnuté). Ořez *P* na 1–32 platí (potvrzeno Janem 2026-12-06 20:49, R-2026-12-06-29; variantou bylo rozšíření tabulky).

## Otevřené / rozhodnutí v kódu

Pracovní id, graf, kadence a povinnost Jan potvrdil k použití — drž se jich. V kódu zbytek udělej jen takto (a v README to pojmenuj):

1. **Sprintový zásobník:** M03 neměň; použij stávající `BeginSprint` / `EndSprint` a stávající `SprintStaminaMax`.
2. **`Step` a potřeby:** `Step` nevolá `IPotreby.Update`; Update potřeb řídí volající.
3. **Bez `IAttributes` u `MovementModule`:** *k* = 1. Ve složeném organismu se atributy musí navázat na tentýž objekt.
4. **`b_ref`:** vždy z typického baseline druhu a `BaseMobility`, ne hardcoded tabulka pěti bonusů.
5. **P mimo 1–32:** před `AttributeBonusTable.BonusForMobilityDegree` ořez *P* na 1–32 — **platí, potvrzeno Janem 2026-12-06 20:49 (R-2026-12-06-29); variantou bylo rozšíření tabulky**. Bonusy 33–40 pro atributy nevymýšlej; výjimka v `BonusFor` je provizorium, které zatím není rozhodnuté.
6. Ostatní rozhodnutí v kódu z původního M05 (Heading8, MovementGroup jako štítek, cíl je bod, `SetMode` nad strop únavy snižuje způsob, `ReportActivity` nevolá pohyb) zůstávají v platnosti.

## Otevřené body pro Jana

### Ořez *P* na 1–32 (rozhodnuto) a výjimka `BonusFor` 33–40 (zatím nerozhodnuto)

**Platí, potvrzeno Janem 2026-12-06 20:49 (R-2026-12-06-29); variantou bylo rozšíření tabulky:** v M05 se *P* před čtením tabulky **ořeže** na 1–32; dřívější záměr házet výjimku u *P* mimo rozsah je **nahrazen** tímto ořezem v kódu.

`AttributeBonusTable.BonusFor` / `ValidateDegree` (`cs/Willage.Organism/Attributes/AttributeBonusTable.cs`) potvrzuje bonusy jen pro stupně 1–32 u **atributů** (inteligence navíc 0). Výjimka pro stupně 33–40 v `BonusFor` je provizorium, které zatím není rozhodnuté; Jan potvrdil jen ořez pohyblivosti na 1–32 (2026-12-06 20:49, R-2026-12-06-29). Validace atributů jedince proto **Sílu ani Obratnost 33–40 dnes neumožní**.

`SpeciesAttributes` má jen typický `Baseline`, **nemá** min/max ani generační rozsah druhu (`cs/Willage.Organism/Attributes/SpeciesAttributes.cs`). Genetika je prázdný slot. Dokumentace M02 (`M02_telo_atributy.md`) odsouhlasuje škálu atributů 1–40 pro všechny druhy a stupeň 0 jen u inteligence; druhově vázané rozsahy generace v kódu ani v definici druhu nejsou. Rozsahy rasy člověk z DrD (síla 6–16, obratnost 9–14) jsou v M02 uvedené jen jako zdroj typické hodnoty vesničana, **ne** jako vynucené min/max.

Spočitatelný prostor pro *P* je proto **Síla 1–32 × Obratnost 1–32 = 1024 celočíselných dvojic** na druh (kódem povolené stupně). *P* = `BaseMobility` + 2 × `BonusFor`(Síla) + `BonusFor`(Obratnost), základy výše, tabulka bonusů z `AttributeBonusTable` (1 → −5, 2–3 → −4, …, 31–32 → +10). Typické *P_ref* sedí s tabulkou v sekci pracovních hodnot.

| Druh | *P* průměrného jedince | *P* min (Síla 1, Obratnost 1) | *P* max (Síla 32, Obratnost 32) | *P* < 1 | *P* > 32 | podíl *P* > 32 z 1024 | *P* v 1–32 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| laň | 16 | −3 | 42 | 13 | 120 | 11,72 % | 891 |
| zajíc | 8 | −2 | 43 | 7 | 146 | 14,26 % | 871 |
| vlk | 17 | 0 | 45 | 1 | 200 | 19,53 % | 823 |
| člověk | 11 | −4 | 41 | 21 | 100 | 9,77 % | 903 |
| skřet | 7 | −6 | 39 | 44 | 64 | 6,25 % | 916 |

První kombinace s *P* = 33 v uspořádání (Síla 1…32, uvnitř Obratnost 1…32): laň Síla 23 / Obratnost 29; zajíc Síla 21 / Obratnost 31; vlk Síla 19 / Obratnost 31; člověk Síla 23 / Obratnost 31; skřet Síla 25 / Obratnost 31. Zajíc pod 1 padne v 7 dvojicích (minimum *P* = −2: Síla 1 a Obratnost 1, 2, 3, 4, 5; Síla 2 nebo 3 a Obratnost 1). Vlk pod 1 padne jen v jediné dvojici (1, 1) → *P* = 0.

Implementace používá `clamp(P, 1, 32)` před tabulkou (viz výše). Bonusy 33–40 pro atributy se nevymýšlejí.

Grafika, pravidlo vzdání honu a bezpečné vzdálenosti útěku zůstávají mimo M05 (M06 / Game Art). Kdyby se v historické části docs objevila rozporná věta, řídí se horní část M05_pohyb.md a toto zadání; rozpor zapiš do README, tabulková čísla průměrného jedince neměň.
