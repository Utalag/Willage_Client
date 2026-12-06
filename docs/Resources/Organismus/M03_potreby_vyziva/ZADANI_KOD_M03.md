# Zadání kódu M03 — `potreby`, `vyziva` (pro cloud agenta)

Větev práce: `organismus-m03-potreby` (z `organismus-m02-anatomie-atributy` `cb13494` = kód M02, zatím nemergnutý do `main`; s merge docs `organismus-m03-docs` `51157de`, schválené KontrolBotem, které obsahují dávku Jana t16u a t17u).
Zadání vychází z [M03_potreby_vyziva.md](M03_potreby_vyziva.md) (**horní část**: Účel, Únava, Hlad a žízeň, Rozhraní, Závislosti a časování, Odsouhlasená rozhodnutí, tabulka pěti tvorů), z kódu M01 a M02 v `cs/Willage.Organism` a z [AGENTS.md](../../../../AGENTS.md). Historický „Podrobný model“ dole v docs ber jen tam, kde ho horní část výslovně potvrzuje. Zdrojový podklad pro orientaci (mimo repo, do klienta ho nekopíruj): `mechaniky/organismus-m03-potreby-vyziva-realne.md` (Willage-source).

Toto zadání **jen implementuj**. Cloud agenta nespouštěj znovu, do `main` nemergeuj, nepushuj na `main`. Žádné GitHub Actions ani CI. Docs (`*.md` ve složce M01 až M03) **neměň**; nesrovnalost nebo mezeru napiš do README modulu jako otevřenou.

## Cíl

Doplnit obecný model organismu o dva moduly M03:

- `potreby` — uložené stavy hladu, žízně, **bodů únavy**, sprintového zásobníku, potřeby `Safety` a slotu `SocialContact`; dopočtený stupeň únavy, postihy, naléhavost, štítky pásem; operace, kterými ostatní moduly stav mění (jen vlastník ukládá);
- `vyziva` — druh stravy a převod jídla a pití na body hladu a žízně (příjem hned snižuje hlad / žízeň, bez zásobníku trávení).

Plus **malá změna M02** (`Endurance`, viz níže) a rozšíření fasády o postih z únavy. Výsledek musí jít složit s M01 `identita` a M02 `atributy` (a volitelnou `anatomie`) přes `OrganismFacade` / `OrganismDefinition`, bez drátování na konkrétní druhy v produkčním kódu.

## Rozsah

### V rozsahu

- **Malá změna M02:** volitelné pole druhu `Endurance` (vytrvalost) v `SpeciesAttributes`, výchozí hodnota z Odolnosti, čtení přes `IAttributes` (viz „Vytrvalost“).
- Typy a rozhraní `IPotreby` / `PotrebyModule` / `SpeciesNeeds` a `IVyziva` / `VyzivaModule` / `SpeciesNutrition` (vzor `IIdentity` / `IdentityModule` / `SpeciesIdentity` a M02).
- Stav hladu, žízně, bodů únavy, sprintového zásobníku, `Safety` a (jen u druhů, které ho mají) `SocialContact`; `ActivityLevel`, `LastUpdateTick`.
- Průběžný přepočet podle uplynulého **herního času** (tiky), deterministicky a nezávisle na počtu volání.
- Stupně únavy, tabulka postihů, spojitá naléhavost, štítky `HungerLevel` / `ThirstLevel` (šest pásem), důsledek jen pásma `Critical`.
- Sprintový zásobník: velikost ze vzorce v datech, líný přepočet, spotřeba a obnova, bod únavy při vyčerpání.
- Spánek a odpočinek podle [D3, s. 78] (viz „Odpočinek“), vliv `Critical` hladu a žízně na únavu a odpočinek [D1, s. 126].
- `vyziva`: `DietType`, `DailyEnergyNeedKJ`, `DailyWaterNeedMl`, `StomachCapacityKJ` (jen uložené pole), operace `Eat`, `Drink`.
- Úprava `OrganismDefinition` / `ModuleIds` / `OrganismFacade` jen tam, kde je to nutné.
- `GetEffectiveAttributeBonus` na fasádě bere postih z `IPotreby`, je-li přítomný.
- Testovací data pěti tvorů v `ReferenceCreatures` (atributy z `905221b` beze změny, k tomu `Endurance`, potřeby a výživa).
- Aktualizace `cs/Willage.Organism/README.md` a XML komentářů (česky).

### Mimo rozsah

- M04 a M05 a dál: **žádná rychlost sprintu, pohyblivost, pravidla zvěře a šelem** (zvěř 2× delší výdrž v poklusu a běhu, šelmy 2× rychlejší sprint, útěk) jsou podklad pro M05 (docs ř. 134), v M03 se z nich nic nedělá.
- Kouzla (M16), mimosmyslové schopnosti (M15): čtou jen stupeň únavy; žádný kód ani příznaky pro ně.
- Omdlení a umírání na stupni `Collapsed` (M12, hod 1k6 ze seedu): `potreby` jen hlásí stupeň a zakáže pohyb.
- Emoce a nálada (M10), stres, `socialni_vazby`, preference (M07), rozhodování (M06): žádné moduly, žádná závislost v kódu navíc.
- Zásobník trávení (`DigestionState`), `Appetite`, `Satiety`, `Hydration`, `Energy`, `Nutrition`, `MaxEnergy`, samostatná hodnota `Sleep`, teplo, hygiena, nemoc z prochladnutí, jedovatost a kazivost jídla.
- Šablony sazeb podle `DietType` / hmotnosti (sazby z hmotnosti „později“), genetika (`potreby.genetika`, `vyziva.genetika` jsou prázdné sloty, nic nevytvářej).
- Stínová únava (viz „Otevřené“), omezení počtu spánků za den a pravidlo „po 24 h bez spánku se nicnedělání počítá jako procházka“.
- Úložiště: JSON, `IEntityStore`, event bus. Událost „`Collapsed`“ se v této verzi neimplementuje (v kódu není infrastruktura událostí).
- Merge do `main`, GitHub Actions, NuGet, Godot, nové produktové rozhodování za Jana.

## Závazná rozhodnutí (Jan, t16u a t17u, 2026-12-06, a starší t1287u až t1321u)

1. **Hranice vlastnictví (t1319u):** `potreby` vlastní hlad, žízeň, body únavy a `Safety`; jen modul tyto hodnoty ukládá a mění, ostatní čtou přes rozhraní nebo volají operaci. Stres vlastní M10, sem nepatří.
2. **Únava jsou body**, ne škála 0–100. Stupeň a postihy se **dopočítají**, neukládají se. Sprint je samostatný zásobník (t1288u, t1292u, t1306u, t1307u).
3. **Vytrvalost** (t17u, bod 8; mění t1306u): humanoidi = Odolnost, zvířata mohou mít vlastní číslo z DrD jako volitelné pole druhu (`Endurance`), které se při absenci doplní z Odolnosti. Vytrvalost platí pro šířku stupně únavy, naléhavost i velikost sprintu.
4. **Stupeň únavy** = `FatiguePoints / vytrvalost`; hodnota **přesně na hranici patří do nižšího stupně** (t16u, bod 4). Spojitá naléhavost únavy `min(1, FatiguePoints / (4 × vytrvalost))`.
5. **Sprint** (t17u, bod 8): `SprintStaminaMax` = 2 s × (vytrvalost + bonus Obratnosti z tabulky M02) → člověk 22, skřet 16, laň 30, zajíc 18, vlk 40 s. Plná obnova po 2 minutách klidu, tedy `SprintRecoveryRate` = `SprintStaminaMax` / 120 s. **Vzorec i čísla 2 s a 120 s jsou v datech druhu, ne v kódu.** Síla do výdrže nepatří.
6. **Sazby hladu a žízně** (t17u, body 1 a 2): ladí se jen základ referenčního člověka, ostatní tvorové jsou jeho **násobky času**. Hodiny 0 → 100 při průměrné aktivitě bez příjmu: hlad 48 / 48 / 24 / 16 / 96, žízeň 24 / 24 / 24 / 24 / 24 (člověk, skřet, laň, zajíc, vlk). Žízeň vlka je 1,0× (24 h). Rozdělení sazby na `Base*Rate` a `Activity*Rate` zůstává **otevřené**.
7. **Pásma** (t17u, body 3 a 4): šest pásem 0–10, 11–30, 31–50, 51–70, 71–90, 91–100. **Jen `Critical` (91–100)** má důsledek (výběr [D1, s. 126]); ostatní pásma jsou štítky a vstup do naléhavosti. 100 je herní `Critical`, **ne smrt**; smrt hladem a žízní v první verzi není. Týdny hladu se počítají zvlášť, po herních dnech.
8. **Pracovní id** beze změny (t17u, bod 5): použij je tak, jak jsou v docs a v tomto zadání, nepřekládej a nevymýšlej jiná.
9. **Atributy pěti tvorů** jsou testovací data (`905221b`, t17u, bod 6). **Hodnoty 33–40** validace dál odmítá (bod 7).
10. **Kadence:** `potreby` = `CadenceKind.Seconds`, 1 s (`ModuleCadence.EverySeconds(1)`), výpočet podle uplynulého herního času; operace běží jako událost; offline stejnou funkcí s větším krokem. `vyziva` = `CadenceKind.Event` (`ModuleCadence.OnEvent`).
11. **Závislosti:** `potreby` povinně `identita`, `atributy`; volitelně `anatomie`, `emoce_nalada`, `socialni_vazby`. `vyziva` povinně `potreby`, volitelně `anatomie`. Aktivita `A`, sprint a noc **nejsou** závislost, jdou operací (zlom cyklu). `atributy` **nesmí** záviset na `potreby` (zůstává tak, jak je v M02), žádný cyklus.
12. **Jídlo a pití** snižují hlad a žízeň **hned** přes `DailyEnergyNeedKJ` a `DailyWaterNeedMl` druhu: sousto s energií rovnou denní potřebě sníží hlad o tolik bodů, kolik hlad přibude za herní den při průměrné aktivitě. `Jed*`, `Efekty`, kazivost ne.
13. **`Collapsed`:** modul jen hlásí stupeň a blokuje pohyb; omdlení a smrt řeší M12 později.
14. **`NeedId`** jsou `snake_case` řetězce z katalogu (`hunger`, `thirst`, `fatigue`, `safety`, `social_contact`); váhy potřeb drží `NeedProfile` druhu v M03.
15. Pravidlo „inteligence nikdy pod 2“ a jeho výjimka (t1306u, t1307u) zůstává na fasádě M02 (už implementováno); `potreby` dodá jen postihy z tabulky.

## Vytrvalost (`Endurance`) — změna M02 uvnitř M03

**Rozhodnutí v kódu (docs nerozhodují, který modul pole vlastní; KontrolBot to výslovně požádala uvést):** pole `Endurance` patří do **M02 `SpeciesAttributes`** jako malá změna M02 v rámci M03. Důvod: t1306u váže vytrvalost na Odolnost a docs (tabulka „Co do M03 vstupuje“) uvádějí jako zdroj vytrvalosti M02 `atributy`. Do `potreby.definice` ho **nedávej**.

- `SpeciesAttributes` dostane volitelný parametr (např. `int? endurance = null`, v obou konstruktorech) a vlastnost `Endurance` (`int?`, jen pro čtení).
- `IAttributes` dostane `int GetEndurance()` (nebo vlastnost `Endurance`): vrací `Species.Endurance`, je-li zadáno, jinak **základní Odolnost jedince** (`GetBaseline(AttributeId.Toughness)`). Humanoidi pole nemají, vytrvalost = jejich Odolnost.
- Validace pole: celé číslo; **provizorně 1–32** jako potvrzená škála (33–40 se odmítají jako u atributů, bod 9; docs škálu vytrvalosti neuvádějí), jasné české hlášení. Hodnota se používá bez postihu z únavy (sprint i šířka stupně jdou ze základu).
- Vytrvalost **není** nový atribut: nepřidává se do `AttributeId`, nemá klíč v `OwnedValues` a nemění sadu atributů ani bonusové tabulky.
- Zachovej zpětnou kompatibilitu: stávající volání konstruktorů a testy M02 musí zůstat zelené beze změny kromě případných doplnění.

Hodnoty (návrh, testovací data): laň 13 (jelen [D1, s. 124]), vlk 18 [D4, s. 152–153]; člověk, skřet a zajíc `Endurance` **nezadají**, takže vychází jejich Odolnost (člověk 11, skřet 8, zajíc 6; zajíc v DrD není).

## Veřejné rozhraní, Id, vlastnictví, závislosti, kadence

Drž se vzoru M01 a M02: veřejná rozhraní **musí** dědit z `IOrganismModule` (jinak `Find<T>` a `AmbiguousInterface` nefungují). Identifikátory typů anglicky (`IPotreby`, `PotrebyModule`, `SpeciesNeeds`, `IVyziva`, `VyzivaModule`, `SpeciesNutrition`, `NeedId`, …). Id modulů z dokumentace zůstávají daty: `potreby`, `vyziva`.

### Id modulů a povinnost

Doplň `ModuleIds.Needs = "potreby"` a `ModuleIds.Nutrition = "vyziva"`.

Povinnost modulů je v docs **návrh** (entita bez potřeb, např. kámen, golem, je mít nemusí) → v kódu jsou **oba moduly volitelné** (bez nového `ComposeError`). Nesplněná povinná závislost `vyziva` → `potreby` a `potreby` → `identita` / `atributy` se hlídá existujícím `MissingRequiredDependency`. Nové kódy `ComposeError` přidávej jen když je to nezbytné.

### `OrganismDefinition` a fasáda

Vzor M02 (`anatomie`): druh drží sdílený neměnný objekt, jedinec na něj odkazuje, `Compose` z definice hlídá `ReferenceEquals`.

- Rozšiř `OrganismDefinition.Load` o **volitelné** `SpeciesNeeds? needs = null` a `SpeciesNutrition? nutrition = null` (za dnešní `anatomy`, aby se nerozbila volání). Deklarace `potreby` je právě tehdy, když je zadáno `SpeciesNeeds`; deklarace `vyziva` právě tehdy, když je zadáno `SpeciesNutrition`; nesoulad = `InvalidModule` s jasným hlášením (stejně jako u anatomie).
- `Compose` z definice: `IPotreby.Species` a `IVyziva.Species` ukazují na tentýž objekt druhu; jinak `SpeciesMismatch` s hlášením.
- `PotrebyModule` čte vytrvalost a bonus Obratnosti přes `IAttributes` **téhož jedince**: dostane ho v konstruktoru a vystaví ho jako `IPotreby.Attributes`. `OrganismFacade.Compose` selže `ModuleMismatch` (česky), když v sadě je `IPotreby` a `IPotreby.Attributes` není tentýž objekt jako `IAttributes` v sadě. Žádný skrytý globální stav.
- `PotrebyModule` a `VyzivaModule` mají `DescriptorFor(...)` (vlastněné klíče závisí na druhu, např. `social_contact`), jako `AttributesModule.DescriptorFor`. `Compose` z definice porovná deklaraci modulu s deklarací druhu (`ModuleMismatch`) jako dnes.
- **Fasáda:** `OrganismFacade.GetEffectiveAttributeBonus(AttributeId id, int? fatiguePenalty = null)`: je-li postih zadán, chová se přesně jako dnes (testy M02 ho zadávají synteticky); když je `null` a v sadě je `IPotreby`, vezme se postih z `IPotreby.GetFatiguePenalty(id)`; bez `potreby` je postih 0. Pravidla inteligence zůstávají tam, kde jsou. Žádná závislost `atributy` → `potreby`.

### Vlastněné hodnoty (klíče `snake_case`)

`potreby` (návrh pracovních id z docs, doplněno o nutný stav, viz „Otevřené“): `hunger`, `thirst`, `fatigue_points`, `sprint_stamina`, `safety`, `social_contact` (**jen** když druh slot má), `activity_level`, `last_update_tick`; dodatečný stav (rozhodnutí v kódu): `activity_kind`, `is_night`, `is_sprinting`, `hunger_critical_hours`, `thirst_critical_hours`. `vyziva` v první verzi **nevlastní žádnou hodnotu** (bez uloženého stavu).

Stav mění jen metody vlastníka (`PotrebyModule`); `ModuleSet.EnsureCanWrite` / `CanWrite` cizímu modulu zápis zakáže jako u M01 a M02. Veřejné čtení vrací kopie / hodnoty, ne měnitelné objekty.

## `potreby.definice` — `SpeciesNeeds`

Sdílený neměnný objekt druhu. Povinné pole nechybí; neplatné hodnoty hodí výjimku už při vytvoření (jako `SpeciesIdentity`).

| Pole (pracovní id) | Význam / pravidlo |
| --- | --- |
| `NeedProfile` | záznamy (`NeedId`, `Importance`, `Sensitivity`, `IsActive`); které potřeby druh má. `hunger`, `thirst`, `fatigue` jsou aktivní vždy; `safety` a `social_contact` podle dat. **Slot `SocialContact` existuje jen tehdy, když ho profil aktivuje.** Váhy čte M06, `GetUrgency` je **nenásobí**. |
| `BaseHungerRate`, `ActivityHungerRate` | body škály 0–100 za herní hodinu, `dH/dt = Base + Activity · A` |
| `BaseThirstRate`, `ActivityThirstRate` | totéž pro žízeň |
| `FatigueRates` | body únavy za herní hodinu podle `ActivityKind`; viz „Únava“ |
| `NightWakeFatigueMult` | násobič únavy z bdění v noci (0 pro noční druhy) |
| `FullSleepBaseHours`, `RestEffectFactor` | 8 h plného spánku a podíl účinku odpočinku bez spánku (0,5); viz „Odpočinek“ |
| `SprintSecondsPerPoint`, `SprintRecoverySeconds` | 2 s a 120 s, vzorec sprintu v datech |
| `HungerLevelThresholds`, `ThirstLevelThresholds` | horní meze šesti pásem (10, 30, 50, 70, 90, 100) |
| `SafetyGrowthRate`, `SafetyDecayRate`, `SocialContactGrowthRate` | **docs hodnoty nemají** (viz „Otevřené“); volitelné (`null` = ta změna nenastává sama) |

### Sazby hladu a žízně jako násobky

Sazby druhu jsou **základ × modifikátor** (t1287u, t17u). Drž je tak, aby šlo ladit jen základ referenčního člověka:

- jeden sdílený datový objekt `ReferenceNeedRates` s hodinami 0 → 100 referenčního člověka: **hlad 48 h, žízeň 24 h** (hodnoty zadá jen `ReferenceCreatures`, v produkčním kódu žádná konstanta 48 / 24);
- druh nese **násobek času** `HungerTimeMultiplier`, `ThirstTimeMultiplier` (> 0, konečný): čas T = referenční hodiny × násobek; efektivní sazba = **100 / T** bodů za herní hodinu;
- `SpeciesNeeds` při vytvoření **dopočte** `BaseHungerRate` a `BaseThirstRate` = 100 / T a uloží je; `ActivityHungerRate` a `ActivityThirstRate` jsou v první verzi **0**, protože rozdělení čeká na Jana (viz „Otevřené“). Vzorec `Base + Activity · A` v kódu **zůstává**, takže po rozhodnutí se změní jen data.
- Denní přírůstek při průměrné aktivitě (pro `vyziva`) = 24 × efektivní sazba; **jedna funkce** (např. `GetDailyGrowthAtAverageActivity(NeedId)`), aby se po rozdělení sazeb změnilo jediné místo.

Násobky tvorů (podle `ReferenceCreatures`, zadej jako násobek času vůči člověku): hlad 1,0 / 1,0 / 0,5 / ⅓ / 2,0, žízeň 1,0 u všech. Pozor na zaokrouhlení (⅓ × 48 = 16): testy porovnávají s tolerancí (např. 1e-9), ne přesnou rovností.

## `potreby.instance` — `PotrebyModule`

První modul v knihovně s **měnitelným stavem**; udělej ho čistý a deterministický.

- Vytvoření: druh (`SpeciesNeeds`), `IAttributes` jedince, počáteční hodnoty (výchozí: hlad, žízeň, body únavy, `Safety`, `SocialContact` = 0, zásobník plný, `ActivityKind.Rest`, `A = 0`) a počáteční tik. Hodnoty hlad / žízeň / `Safety` / `SocialContact` ve škále 0–100, body únavy ≥ 0, zásobník 0–`SprintStaminaMax`; vše konečná čísla (české hlášení).
- **Čas:** `long` tik, 1 herní hodina = `ModuleCadence.TicksPerGameHour` (600) tiků. `Update(long tick)` dopočte stav z `LastUpdateTick` na `tick` (tik < poslední = chyba). Každá operace nejdřív sama dopočte stav na svůj tik a pak provede změnu. **Výsledek nesmí záviset na tom, kolikrát se `Update` volá**: jeden velký krok = mnoho malých (v toleranci čísel). Růst je lineární s ořezem 0–100, jde uzavřeným vzorem; počty celých herních dnů v `Critical` se počítají z nasbíraných hodin, ne z počtu volání.
- Čtení: `Hunger`, `Thirst`, `FatiguePoints`, `Safety`, `SocialContact` (u druhu bez slotu dotaz hodí jasnou českou výjimku, žádná implicitní nula), `ActivityLevel`, `LastUpdateTick`, `GetUrgency(NeedId)`, `HungerLevel`, `ThirstLevel`, `FatigueStage`, `GetFatiguePenalty(AttributeId)`, `FastestAllowedMovement`, `SprintStamina`, `SprintStaminaMax`.
- Operace (pracovní jména z docs, přesné podpisy dodej konzistentně; každá bere tik jako první argument): `ReportActivity`, `SatisfyNeed`, `AddFatigue` (`PridejUnavu`), `Rest`, `Sleep`, `RaiseSafety`, `BeginSprint`, `EndSprint`.
  - `ReportActivity(tick, ActivityKind kind, double a, bool isNight = false)`: uloží `ActivityLevel` `A` (0–1), druh činnosti a příznak noci; platí do další změny.
  - `SatisfyNeed(tick, NeedId, points)`: sníží hlad, žízeň, `Safety` nebo `SocialContact` o kladný počet bodů (ořez na 0). Pro `fatigue` hodí výjimku (únava se snižuje jen `Rest` / `Sleep`), pro neaktivní potřebu také.
  - `AddFatigue(tick, points)`: přičte kladné body únavy (z výkonu, zranění později).
  - `RaiseSafety(tick, points)`: zvýší `Safety` o kladné body (ořez na 100); používá se při hrozbě, když `emoce_nalada` není.

### Naléhavost a štítky

- `GetUrgency`: hlad, žízeň, `Safety`, `SocialContact` = hodnota / 100; únava = `min(1, FatiguePoints / (4 × vytrvalost))`. Výsledek 0–1.
- Štítky z čísla (výpočty zůstávají na čísle): `HungerLevel` `Satiated`, `SlightlyHungry`, `Hungry`, `VeryHungry`, `Starving`, `Critical`; `ThirstLevel` `Hydrated`, `SlightlyThirsty`, `Thirsty`, `VeryThirsty`, `Dehydrated`, `Critical`. Meze pásem jsou data druhu (`*LevelThresholds`).
- **Jen `Critical`** má důsledek v M03. Důsledky ostatních pásem v kódu nevytvářej.

## Únava

### Stupně a postihy

Stupeň z `FatiguePoints / vytrvalost`, mezní hodnota patří do **nižšího** stupně (pracovní id stupňů z docs, návrh):

| Únava (× vytrvalost) | Stupeň | Postihy k bonusu atributu | Pohyb |
| --- | --- | --- | --- |
| 0 až 1 | `Rested` | žádné | vše |
| >1 až 2 | `Tired` | Síla −1, Obratnost −1 | nesmí sprintovat |
| >2 až 3 | `Exhausted` | Síla −2, Obratnost −2, Inteligence −2 | nesmí běžet ani sprintovat (poklus smí) |
| >3 až 4 | `FullyExhausted` | Síla −3, Obratnost −3, Inteligence −2, Charisma −2 | jen se plazí (chůze s postihem −1) |
| >4 | `Collapsed` | viz „Otevřené“ | žádný (omdlévá) |

Postihy se **odečítají od bonusu** atributu, ne od základu, a **neukládají se**. Inteligence −2 zůstává i u úplně vyčerpané (t1306u, ne −4 z [D3]). `GetFatiguePenalty` vrací kladné číslo postihu a nehlídá, jestli druh atribut má (Charisma mají jen humanoidi; fasáda ho ptá jen na atributy sady). Zákaz kouzel a mimosmyslových schopností na `Exhausted` a výše **neimplementuj**, čte ho M16 a M15 ze stupně.

`FastestAllowedMovement` (pracovní jméno, enum např. `None`, `Crawl`, `Trot`, `Run`, `Sprint`): vrací nejrychlejší dovolený způsob pohybu podle stupně (Rested → `Sprint`, Tired → `Run`, Exhausted → `Trot`, FullyExhausted → `Crawl`, Collapsed → `None`). Sprint navíc potřebuje nenulový zásobník (viz níže). Plazení a poklus nemají v M03 animaci, jen logický způsob; pohyb samotný je M05.

### Sazby

`FatigueRates` jsou body za **herní hodinu** podle činnosti, výchozí hodnoty z [D3, s. 77] (t16u, bod 3), dané jako data (pro všechny druhy stejné; „druhové rozdíly zatím ne“). Pomocná továrna s `[D3]` v XML je v pořádku, **pět tvorů v ní není**:

| `ActivityKind` | Body za herní hodinu | Zdroj / poznámka |
| --- | --- | --- |
| `Rest` (klid) | 0 | únavu neroste; vrací ji `Rest()` a `Sleep()` |
| `Walk` (běžná činnost) | 1 | 1 hodina chůze = 1 bod |
| `HeavyWork` | **provizorně 2** | [D3] uvádí „1 až 3“ za hodinu, přesné číslo chybí (viz „Otevřené“) |
| `Run` | 60 | 6 kol běhu (kolo = 10 s) = 1 bod |

Sprint se z `FatigueRates` neúčtuje, má vlastní zásobník. `NightWakeFatigueMult`: když volající hlásí `isNight = true` a činnost není `Rest`, přidá se k sazbě `NightWakeRate × NightWakeFatigueMult` (sazba `NightWakeRate` je součást `FatigueRates`; v docs **číslo chybí**, viz „Otevřené“).

### Vliv `Critical` hladu a žízně na únavu [D1, s. 126]

Počítá se za každý herní den, který tvor stráví v pásmu `Critical` (hodnota > 90). Drž dvě nasbírané hodnoty v `Critical` (hodiny, odděleně pro hlad a žízeň) a dny jako celé násobky 24 h.

- **Žízeň:** každý celý herní den v `Critical` přidá **+10 bodů únavy**; dokud je žízeň v `Critical`, `Rest` i `Sleep` únavu **neubírají**.
- **Hlad:** dokud je hlad v `Critical`, v prvním herním týdnu (dny 0–7 v `Critical`) `Rest` / `Sleep` ubere **jen polovinu**, ve druhém týdnu **nic**; po dvou týdnech každý další celý herní den přidá **+2 body únavy**. Týdny hladu se počítají zvlášť po herních dnech.
- Čítače se nulují, když hodnota z `Critical` vyjde (viz „Otevřené“).

## Sprintový zásobník

- `SprintStaminaMax` = `SprintSecondsPerPoint × (vytrvalost + bonus Obratnosti)`, kde vytrvalost je `IAttributes.GetEndurance()` a bonus je `IAttributes.GetBonus(Dexterity)` (základní bonus z tabulky M02, **bez** postihu z únavy). Dopočítává se (neukládá se). Žádné `if (jeVlk)`.
- **Reálný čas:** zásobník je v sekundách sprintu a honička běží v reálném čase (t1273u): 1 s = `ModuleCadence.TickHz` (10) tiků, ne herní čas.
- `BeginSprint(tick)` vrátí `false` (a nic nezmění), když stupeň únavy není `Rested` nebo je zásobník prázdný. `EndSprint(tick)` ukončí sprint. Za běhu sprintu zásobník klesá o 1 za sekundu; při dosažení nuly sprint skončí sám a ubere se **1 bod z `FatiguePoints`** (jednou za vyčerpání). Přepočet je líný podle času při dotazu a při každé operaci.
- Obnova: `SprintStaminaMax / SprintRecoverySeconds` za sekundu, plná po 2 minutách klidu. „Klid“ = `ActivityKind.Rest` (viz „Otevřené“).

## Odpočinek (spánek a odpočinek podle [D3, s. 78], t16u bod 14)

Operace `Sleep(tick, hoursSlept)` a `Rest(tick, hoursRested)`. Čas samotný uplyne přes `Update` (hlad a žízeň rostou i ve spánku); tyto operace dopočtou stav na tik a pak odečtou únavu.

- Plný spánek trvá `FullSleepBaseHours` (**8 h**, v datech druhu) mínus polovina bonusu Odolnosti; při záporném bonusu (postihu) se polovina **přičte**, zaokrouhluje se nahoru (příklad z docs: bonus +5 → 8 − 3 = 5 h).
- Po plném spánku zmizí tolik bodů únavy, kolik je **vytrvalost** (šířka jednoho stupně); body únavy neklesnou pod 0. Poloviční spánek má poloviční účinek (lineárně, `min(1, hoursSlept / plnýSpánek)`; životy patří M12, **nedělej je**).
- Odpočinek bez spánku se počítá **napůl**: `Rest(hours)` = `Sleep(hours / 2)`.
- Vliv `Critical` hladu a žízně na odečet viz výše.
- Omezení počtu spánků za den a pravidlo „po 24 hodinách bez spánku se nicnedělání počítá jako procházka“ v první verzi **neimplementuj** (viz „Otevřené“).

Docs jmenují v definici `RestRecoveryRate` a `SleepRecoveryRate`; pravidlo [D3, s. 78] je ale jen „plný spánek odečte vytrvalost bodů, odpočinek bez spánku napůl“. **Rozhodnutí v kódu:** místo dvou sazeb jsou v datech `FullSleepBaseHours` (8) a `RestEffectFactor` (0,5), další čísla se nezavádějí; v README to uveď.

## `vyziva` — `SpeciesNutrition`, `VyzivaModule`

Definice druhu (sdílený neměnný objekt): `DietType` (`Herbivore`, `Carnivore`, `Omnivore`; další hodnoty z docs `Insectivore` … **nepřidávej**), `DailyEnergyNeedKJ` (> 0), `DailyWaterNeedMl` (≥ 0), `StomachCapacityKJ` (> 0, **jen uložené pole**, zásobník trávení se nezavádí).

- Závislosti: povinně `potreby`, volitelně `anatomie`; kadence `OnEvent`; žádné vlastněné hodnoty.
- `VyzivaModule` je vytvořen s `IPotreby` téhož jedince (stejná kontrola `ModuleMismatch` jako u atributů). Sám nic neukládá, **hlad a žízeň mění jen přes `IPotreby.SatisfyNeed`**.
- `Eat(tick, energyKJPer100g, massKg)`: energie sousta v kJ = `massKg × 1000 / 100 × energyKJPer100g` (docs píší vzorec s hmotností v gramech, tady je kg); body hladu = `energie / DailyEnergyNeedKJ × denní přírůstek hladu při průměrné aktivitě`. Příklad kontroly: člověk s `DailyEnergyNeedKJ` 13 150 sní 13 150 kJ → hlad klesne o 50 bodů (24 h × 100 / 48 h).
- `Drink(tick, volumeMl)`: body žízně = `volumeMl / DailyWaterNeedMl × denní přírůstek žízně při průměrné aktivitě`; druh s `DailyWaterNeedMl = 0` pít nemůže → jasná česká výjimka (viz „Otevřené“).
- Údaje o potravině (`FoodNutrition` ze `Spolecne` / Resources) se v knihovně nemodelují; `Eat` bere jen kJ na 100 g a hmotnost. Metodu `CanEat` v této verzi **neimplementuj** (viz „Otevřené“).

## Validace

Neplatný vstup hodí výjimku při vytvoření (`ArgumentException` / `ArgumentOutOfRangeException`, česky, konkrétně), jako v M01 a M02.

- Čísla sazeb, násobků, zásobníku, hodin, energií: konečná (`IsFinite`), kladná tam, kde je to ve významu (násobek času > 0, `DailyEnergyNeedKJ` > 0, `DailyWaterNeedMl` ≥ 0).
- Pásma: horní meze striktně rostou a poslední je 100.
- Hodnoty potřeb mimo 0–100, záporné body únavy, záporný / nekonečný počet bodů v operacích, `A` mimo 0–1, tik zpět v čase: chyba.
- `Endurance` mimo 1–32 (včetně 33–40): chyba (viz výše). Hodnoty atributů 33–40 dál odmítá M02.
- `NeedProfile`: neznámé `NeedId` nebo duplicita = chyba; `hunger`, `thirst`, `fatigue` nelze deaktivovat.

## Testovací data pěti tvorů (jen testy, ne produkční kód)

Doplň `cs/Willage.Organism.Tests/ReferenceCreatures.cs`. Identita M01 a anatomie a atributy M02 zůstávají beze změny. Nová data potřeb a výživy jsou **pracovní testovací data**, ne závazné herní hodnoty. V `cs/Willage.Organism` žádné `if (jeLaň)` ani konstanty druhů.

| Tvor | `Endurance` (M02) | vytrvalost | hlad: čas × (T, h) | žízeň: čas × (T, h) | Obr. bonus | `SprintStaminaMax` | `NightWakeFatigueMult` | `SocialContact` |
| --- | --- | ---: | --- | --- | ---: | ---: | ---: | --- |
| člověk Tomáš | — | 11 (Odolnost) | 1,0 (48) | 1,0 (24) | 0 | 22 s | 1 | ne |
| skřet Grak | — | 8 (Odolnost) | 1,0 (48) | 1,0 (24) | 0 | 16 s | 1 | ne |
| laň | 13 | 13 | 0,5 (24) | 1,0 (24) | +2 | 30 s | 0 | ano |
| zajíc | — | 6 (Odolnost) | ⅓ (16) | 1,0 (24) | +3 | 18 s | 0 | ne |
| vlk | 18 | 18 | 2,0 (96) | 1,0 (24) | +2 | 40 s | 0 | ano |

Efektivní sazby (body za herní hodinu), hlad / žízeň: člověk a skřet 2,0833 / 4,1667; laň 4,1667 / 4,1667; zajíc 6,25 / 4,1667; vlk 1,0417 / 4,1667. Denní přírůstek při průměrné aktivitě: hlad 50 / 50 / 100 / 150 / 25, žízeň 100 u všech.

Výživa (návrh testovacích hodnot z docs, kJ za den, ml za den, kJ):

| Tvor | `DietType` | `DailyEnergyNeedKJ` | `DailyWaterNeedMl` | `StomachCapacityKJ` |
| --- | --- | ---: | ---: | ---: |
| laň | `Herbivore` | 27 000 | 2 000 | 4 500 |
| zajíc | `Herbivore` | 3 200 | 0 | 800 |
| vlk | `Carnivore` | 16 300 | 2 400 | 27 600 |
| člověk | `Omnivore` | 13 150 | 2 500 | 6 000 |
| skřet | `Omnivore` | 11 400 | 2 200 | 5 000 |

`DietType` člověka a skřeta je návrh (skřet bez zdroje), skřetí čísla jsou herní návrh. Hodnoty `NeedProfile` (`Importance`, `Sensitivity`) docs **neuvádějí**: v testovacích datech neutrální `1,0` označ jako provizorní. `Safety` aktivní u všech pěti (u člověka a skřeta návrh), `SocialContact` jen laň a vlk (zajíc je samotář, v první verzi je slot jen pro laň a vlka). `SafetyGrowthRate`, `SafetyDecayRate` a `SocialContactGrowthRate` v testovacích datech **nezadávej** (`null`), docs je nemají.

Pomocné deklarace (jako dnešní `IdentityAndAttributes` / `WithAnatomy`): doplň varianty s `potreby` a `vyziva` (a `anatomie`) pro `OrganismDefinition.Load`. Starý zkušební `NeedsTest` v `TestModule.cs` (Id `potreby` s klíči `hlad`, `zizen`, `unava_body`) je test stub pro obecné testy grafu; neměň jeho účel, ale ujisti se, že se nikdy nekombinuje se skutečným `PotrebyModule` v jedné sadě.

## Testy, které přidej

Nové soubory (např. `NeedsTests.cs`, `NutritionTests.cs`, `FatigueTests.cs`), zapoj do `Program.cs`. Konkrétní případy:

1. **Vytrvalost (M02):** laň 13, vlk 18, zajíc 6, člověk 11, skřet 8; `Endurance` nezadané = Odolnost jedince; 0, záporné, 33 a 40 selžou; `AttributeId` a sada atributů se nezměnily; stávající testy M02 zůstanou zelené.
2. **Pět tvorů:** efektivní sazby a denní přírůstky z tabulky, hodiny 0 → 100 (48 / 48 / 24 / 16 / 96 a 24 ×5) s tolerancí, `SprintStaminaMax` 22 / 16 / 30 / 18 / 40 s, aktivní potřeby (`SocialContact` jen laň a vlk, ostatním dotaz selže).
3. **Vzorec v datech:** jiná hodnota `SprintSecondsPerPoint` nebo referenčních hodin změní výsledek bez zásahu do kódu; tabulka násobků funguje (zdvojnásobení referenčního času zdvojnásobí T u všech).
4. **Stupně únavy:** přesně na hranici (1× / 2× / 3× / 4× vytrvalost) patří do nižšího stupně, těsně nad hranicí do vyššího; pro laň (13) a skřeta (8) jiné body, stejný poměr; postihy z tabulky (včetně Charisma −2 jen na `FullyExhausted` a Inteligence −2 od `Exhausted`); naléhavost únavy `min(1, body / (4 × vytrvalost))` včetně stropu.
5. **Fasáda:** `GetEffectiveAttributeBonus` bez zadaného postihu vezme postih z `IPotreby` (Tomáš na `Tired`: Síla a Obratnost −1 oproti základnímu bonusu); s explicitním postihem se chová jako dnes; bez `potreby` je výsledek základní bonus; zvíře s inteligencí ≤ 2 inteligenci neklesne; člověk s vyšší inteligencí neklesne pod bonus stupně 2 (−4); postih se odečítá od bonusu, základ a bonus v `IAttributes` se nemění; Charisma u laně dál hodí výjimku.
6. **Čas a determinismus:** `Update` v jednom kroku = mnoho malých kroků (hlad, žízeň, body únavy, počet dnů v `Critical`); `Update` zpět v čase selže; sazba z `ActivityKind` a `A` se uplatní od dalšího přepočtu; ořez 0–100; `A` mimo 0–1 selže.
7. **Štítky a `Critical`:** meze šesti pásem (10 / 11, 30 / 31, …, 90 / >90); důsledek má jen `Critical`; hodnota 100 není smrt (modul dál funguje); den v `Critical` žízně přidá +10 a `Rest` / `Sleep` neubírá; hlad v prvním týdnu ubírá polovinu, ve druhém nic, po dvou týdnech +2 za den; týdny se počítají po herních dnech; čítače se nulují po opuštění `Critical`.
8. **Sprint:** plný zásobník, spotřeba v reálných sekundách (10 tiků = 1 s), vyčerpání ubere právě 1 bod únavy a sprint skončí, obnova za 120 s v klidu (`Rest`) na plnou hodnotu, `BeginSprint` selže na stupních od `Tired` a při prázdném zásobníku; hodnoty 22 / 16 / 30 / 18 / 40 s.
9. **Spánek a odpočinek:** délka plného spánku 8 − polovina bonusu Odolnosti (bonus +5 → 5 h, záporný bonus přičte nahoru), plný spánek odečte vytrvalost bodů, poloviční spánek polovinu, `Rest(h)` = `Sleep(h / 2)`, ořez na 0.
10. **Příjem:** `Eat` a `Drink` snižují hlad a žízeň o body podle `DailyEnergyNeedKJ` / `DailyWaterNeedMl` (kontrola: člověk 13 150 kJ → −50 bodů; vlk 16 300 kJ → −25 bodů; 1 kg zvěřiny 502 kJ / 100 g = 5 020 kJ); zajíc (`DailyWaterNeedMl` 0) `Drink` selže česky; hlad neklesne pod 0.
11. **Graf modulů:** `potreby` bez `atributy` (např. zkušební sada) → `MissingRequiredDependency`; `vyziva` bez `potreby` → `MissingRequiredDependency`; entita bez `potreby` a `vyziva` se dál složí (sliz); `atributy` nemají `potreby` v závislostech (cyklus nevznikne); kadence `potreby` = `Seconds` (1 s), `vyziva` = `Event`; vlastněné klíče a `OwnerOf` / `CanWrite` / `EnsureCanWrite` (cizí modul nesmí psát `hunger`).
12. **`OrganismDefinition.Load` / `Compose`:** shoda objektu druhu u `potreby` a `vyziva`, `ModuleMismatch`, `SpeciesMismatch`, deklarace bez `SpeciesNeeds` (a naopak) selže, `IPotreby.Attributes` z jiného jedince selže.
13. Existující testy M01 a M02 a fasády zůstanou zelené.

Žádná logika „jen pro tento testovací druh“ v produkčním kódu.

## Kritérium hotovo

- `dotnet run -c Release --project cs/Willage.Organism.Tests` je zelené.
- `dotnet run -c Release --project cs/Willage.Gen.Testy` je zelené (Organism nepoužívá, ale nesmí se nic rozbít; test G-4 `ZrusVse` je občas flaky — při jediném selhání spusť znovu, viz AGENTS.md).
- Testy pusť lokálně na VM, ani jedno nepotřebuje Godot. Žádné GitHub Actions ani CI.
- `cs/Willage.Organism/README.md` popisuje M03 (volitelné moduly `potreby` a `vyziva`, `Endurance` v M02, čas a tiky, sazby jako násobky, štítky a `Critical`, únava, sprint, odpočinek, příjem, fasáda, testovací data) a obsahuje sekci otevřených otázek z tohoto zadání.
- XML dokumentace česky, bez „TODO“ záplat a bez dočasných hacků.
- Práce jen na větvi `organismus-m03-potreby`; nemergeuj, nepushuj na `main`, žádný force push, žádné mazání větví.

## Povinná pravidla pro agenta

- Nejdřív prostuduj existující kód M01 a M02 a znovu ho použij (kontrakt `IOrganismModule`, `ModuleSet`, `ModuleGraph`, `OrganismFacade`, `OrganismDefinition`, `ComposeError`, `ModuleCadence`, testovací běžec `T`, styl validace, `ReferenceCreatures`). Nepřepisuj, co už existuje (např. tabulku bonusů, `SizeClass`, pravidlo inteligence na fasádě).
- Identifikátory a testy anglicky; XML dokumentace, hlášení výjimek a README česky; Id modulů z docs (`potreby`, `vyziva`, `identita`, `atributy`, `anatomie`) jsou data, nepřekládají se.
- net9.0, bez Godotu, bez NuGet v `Willage.Organism`.
- Žádné GitHub Actions ani CI; testy jen lokálně.
- Nemergeuj, nepushuj na `main`, pracuj jen na `organismus-m03-potreby`.
- Žádná zalogovaná větev podle druhu, žádné magické konstanty pěti tvorů v produkčním kódu; vzorec sprintu a sazby jsou data.
- M04 a M05 se nedotýkej.
- Produktová rozhodnutí nevymýšlej; nejasnosti z docs zapiš do README jako otevřené a drž se sekce níže.

## Otevřené / rozhodnutí v kódu

V docs zůstává otevřené. V kódu z toho udělej jen tohle (a v README to pojmenuj):

1. **Kam patří `Endurance`:** docs nerozhodují. **Rozhodnutí v kódu:** do M02 `SpeciesAttributes` (malá změna M02 v rámci M03), výchozí hodnota z Odolnosti jedince; čte se přes `IAttributes`; škála provizorně 1–32.
2. **Rozdělení sazby hladu a žízně** na `Base*Rate` a `Activity*Rate` je v docs **otevřené**. V kódu: `Base` = 100 / T, `Activity` = 0 v první verzi; vzorec `Base + Activity · A` zůstává; denní přírůstek při průměrné aktivitě je počítaný jednou funkcí. „Průměrnou aktivitu“ docs nedefinují, proto ji nezaváděj.
3. **Pracovní id** (`FatiguePoints`, `SprintStamina`, `Safety`, …, `NeedId` řetězce, klíče `snake_case`) jsou návrh; použij konzistentně. Klíče `activity_kind`, `is_night`, `is_sprinting`, `hunger_critical_hours`, `thirst_critical_hours` a `ActivityKind` (`Rest`, `Walk`, `HeavyWork`, `Run`) jsou **dodatečný stav / typ**, který docs nejmenují; zvolená nejmenší varianta, v README označ jako rozhodnutí v kódu.
4. **Povinnost modulů** `potreby` a `vyziva` je návrh → v kódu volitelné (bez nového `ComposeError`).
5. **Čas:** simulace nemá hodiny, takže operace a `Update` berou `long` tik explicitně (1 herní hodina = 600 tiků); sprint počítá v reálných sekundách (10 tiků = 1 s). Docs říkají „reálný čas“ u sprintu (honička, t1273u) a „herní čas“ u ostatních potřeb; jiný výklad nezaváděj.
6. **Sazba únavy `HeavyWork`:** [D3] uvádí 1 až 3 body za hodinu a „PJ může upravit“; provizorně **2** (střed rozsahu), čeká na Jana. **`NightWakeRate`:** v docs číslo chybí; v testovacích datech 0, mechanika `NightWakeRate × NightWakeFatigueMult` se testuje s **syntetickou** nenulovou hodnotou a je označená jako provizorium. `NightWakeFatigueMult` pro skřeta je návrh (1, docs rytmus skřeta uvádějí „chybí“).
7. **Stínová únava** poklusu, běhu a sprintu ([D3, s. 77], po směně bez činnosti zbude čtvrtina): docs ji zároveň schvalují (t16u, bod 7) a označují za vzor / návrh. **Neimplementuj**, jen ji v README uveď jako otevřenou; struktura `FatigueRates` jí nesmí bránit.
8. **Stupeň `Collapsed`:** docs neuvádějí postihy k atributům, jen omdlení. **Rozhodnutí v kódu:** postihy `FullyExhausted` zůstávají (stupeň není lepší než předchozí); `FastestAllowedMovement` = `None`. Událost „`Collapsed`“ a hod 1k6 se neimplementují (M12).
9. **Odečet při spánku:** docs říkají „tolik bodů, kolik je Odolnost (šířka jednoho stupně)“ a t17u mění šířku stupně na vytrvalost → odečítá se **vytrvalost**. Délka plného spánku se bere z **bonusu Odolnosti** (ne vytrvalosti). Zaokrouhlení záporného bonusu: velikost nahoru, jak ukazuje příklad v docs. Poloviční spánek lineárně.
10. **Omezení spánku** „jednou denně, je-li aspoň unavená, dvakrát“ a „po 24 h bez spánku se nicnedělání počítá jako procházka“ jsou odsouhlasené, ale chybí definice dne a „nicnedělání“ → **v první verzi neimplementuj**, v README uveď jako odložené.
11. **Vliv `Critical`:** dny se počítají z nasbíraných hodin v pásmu `Critical` (hodnota > 90, protože pásmo „91–100“ má pro spojitou hodnotu mezeru); čítače se **nulují po opuštění pásma** (docs mlčí); blokace / polovina odečtu při spánku platí, dokud je potřeba v `Critical` (u hladu podle týdne), a týká se `Rest` i `Sleep`.
12. **Hranice pásem** u spojité hodnoty: horní meze 10 / 30 / 50 / 70 / 90 / 100 jako „≤“; v docs jsou jen celočíselné rozsahy.
13. **„Klid“ pro obnovu sprintu** = `ActivityKind.Rest`; docs „po 2 minutách klidu“ nedefinují, zda chůze klid je. Zásobník se počítá z uložené činnosti platné v daném úseku.
14. **`Eat` / `Drink`:** vstup je jen `energyKJPer100g` a `massKg` (resp. `volumeMl`), protože `FoodNutrition` žije mimo knihovnu; `CanEat` se neimplementuje (v docs chybí typ potraviny). Voda z potravy v první verzi není (`Eat` žízeň nemění), takže **zajíc s `DailyWaterNeedMl` 0 nemá jak uhasit žízeň**: `Drink` selže. Tento rozpor docs (zajíc „skoro nepije“, ale žízeň roste) čeká na Jana / Willage-ideas, řeš ho v README, ne v kódu.
15. **`SafetyGrowthRate`, `SafetyDecayRate`, `SocialContactGrowthRate`** docs nemají čísla → volitelné, v datech `null` (bez automatické změny); `RaiseSafety` a `SatisfyNeed` fungují vždy. `NeedProfile` `Importance` a `Sensitivity` nemají číslo → provizorní neutrální `1,0` v testovacích datech; `GetUrgency` je nepoužívá.
16. **Vazba `PotrebyModule` na `IAttributes` v konstruktoru** (stejný objekt jako v sadě, jinak `ModuleMismatch`) je volba implementace; docs říkají jen „čtení přes rozhraní“.
17. **Hodnoty 33–40** dál odmítá validace (provizorium M02). **Mez `D` = 20 m a třída `E`** v M02 se nemění.
18. **`RestRecoveryRate` / `SleepRecoveryRate`** z definice v docs nahrazují datová pole `FullSleepBaseHours` (8) a `RestEffectFactor` (0,5), protože [D3, s. 78] další sazbu nedává.
