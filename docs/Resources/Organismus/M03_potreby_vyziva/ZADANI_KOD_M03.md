# Zadání kódu M03 — `potreby`, `vyziva` (pro cloud agenta)

> **Stav po řezu 5 M06 (2026-12-14, R-2026-12-14-01, DEV.144, DEV.145, DEV.158, DEV.159):** body tohoto zadání o okamžitém snížení hladu jídlem (ř. 13, 63, 226, 230, 287) platí jen pro druhy bez modulu `vyziva`. `VyzivaModule` drží žaludek a zásobník energie (`DigestionState`): `Eat` plní žaludek a vrací přijatou energii v kJ, trávení přesouvá energii do zásobníku rychlostí `C / T`, hlad je signál `(1 − S / C) · (50 + 50 · max(0, 1 − B / Bref))`. Nová povinná data druhu: `StomachEmptyingHours`, `IntakeRateKJPerHour` (> `C / T`), `EnergyStoreDays`, volitelně `EnergyStoreMinDays` a `EnergyStoreMaxDays`. Podrobnosti v `PLAN_M06_REZ5.md` 5.5 a 5.7.

Větev práce: `organismus-m03-potreby` (z `organismus-m02-anatomie-atributy` `cb13494` = kód M02, zatím nemergnutý do `main`; s merge docs `organismus-m03-docs`, naposledy `0162317` (dávka Jana t16u a t17u a otevřené body zadání odsouhlasené 2026-12-06 v 01:50 Europe/Prague; předchozí schválený stav `51157de`).
Zadání vychází z [M03_potreby_vyziva.md](M03_potreby_vyziva.md) (**horní část**: Účel, Únava, Hlad a žízeň, Rozhraní, Závislosti a časování, Odsouhlasená rozhodnutí, tabulka pěti tvorů), z kódu M01 a M02 v `cs/Willage.Organism` a z [AGENTS.md](../../../../AGENTS.md). Historický „Podrobný model“ dole v docs ber jen tam, kde ho horní část výslovně potvrzuje. Zdrojový podklad pro orientaci (mimo repo, do klienta ho nekopíruj): `mechaniky/organismus-m03-potreby-vyziva-realne.md` (Willage-source).

Toto zadání **jen implementuj**. Cloud agenta nespouštěj znovu, do `main` nemergeuj, nepushuj na `main`. Žádné GitHub Actions ani CI. Docs (`*.md` ve složce M01 až M03) **neměň**; nesrovnalost nebo mezeru napiš do README modulu jako otevřenou.

## Cíl

Doplnit obecný model organismu o dva moduly M03:

- `potreby` — uložené stavy hladu, žízně, **bodů únavy**, sprintového zásobníku, potřeby `Safety` a slotu `SocialContact`; dopočtený stupeň únavy, postihy, naléhavost, štítky pásem; operace, kterými ostatní moduly stav mění (jen vlastník ukládá);
- `vyziva` — druh stravy a převod jídla a pití na body hladu a žízně (do řezu 5 M06 příjem hned snižoval hlad; od řezu 5 žaludek a zásobník energie, viz poznámka nahoře).

Plus **malá změna M02** (`Endurance`, viz níže) a rozšíření fasády o postih z únavy. Výsledek musí jít složit s M01 `identita` a M02 `atributy` (a volitelnou `anatomie`) přes `OrganismFacade` / `OrganismDefinition`, bez drátování na konkrétní druhy v produkčním kódu.

## Rozsah

### V rozsahu

- **Malá změna M02:** volitelné pole druhu `Endurance` (vytrvalost) v `SpeciesAttributes`, výchozí hodnota z Odolnosti, čtení přes `IAttributes` (viz „Vytrvalost“).
- Typy a rozhraní `IPotreby` / `PotrebyModule` / `SpeciesNeeds` a `IVyziva` / `VyzivaModule` / `SpeciesNutrition` (vzor `IIdentity` / `IdentityModule` / `SpeciesIdentity` a M02).
- Stav hladu, žízně, bodů únavy, sprintového zásobníku, `Safety` a (jen u druhů, které ho mají) `SocialContact`; `ActivityLevel`, `LastUpdateTick`.
- Průběžný přepočet podle uplynulého **herního času** (tiky), deterministicky a nezávisle na počtu volání.
- Stupně únavy, tabulka postihů, spojitá naléhavost, štítky `HungerLevel` / `ThirstLevel` (šest pásem), důsledek jen pásma `Critical`.
- Sprintový zásobník: velikost ze vzorce v datech, líný přepočet, spotřeba a obnova, bod únavy při vyčerpání.
- Sazba `HeavyWork` 2 body za herní hodinu a bdění v noci +0,5 bodu za hodinu navíc k činnosti (jen denní druhy; `NightWakeFatigueMult` 0 u nočních) — obojí odsouhlasené, hodnoty v datech.
- `Eat` snižuje i žízeň podle vody v potravě; `DailyWaterNeedMl` je **celková** denní potřeba (pití i voda v potravě).
- **Krok 2 po jádru:** stínová únava (samostatný commit na stejné větvi, až po zelených testech jádra).
- Drobnosti z review M02 (KontrolBot), viz stejnojmenná sekce.
- Spánek a odpočinek podle [D3, s. 78] (viz „Odpočinek“), vliv `Critical` hladu a žízně na únavu a odpočinek [D1, s. 126].
- `vyziva`: `DietType`, `DailyEnergyNeedKJ`, `DailyWaterNeedMl` (celková voda), `StomachCapacityKJ` (jen uložené pole), operace `Eat` (hlad i žízeň z vody v potravě), `Drink`.
- Úprava `OrganismDefinition` / `ModuleIds` / `OrganismFacade` jen tam, kde je to nutné.
- `GetEffectiveAttributeBonus` na fasádě bere postih z `IPotreby`, je-li přítomný.
- Testovací data pěti tvorů v `ReferenceCreatures` (atributy z `905221b` beze změny, k tomu `Endurance`, potřeby a výživa).
- Aktualizace `cs/Willage.Organism/README.md` a XML komentářů (česky).

### Mimo rozsah

- M04 a M05 a dál: **žádná rychlost sprintu, pohyblivost, pravidla zvěře a šelem** (zvěř 2× delší výdrž v poklusu a běhu, šelmy 2× rychlejší sprint, útěk) jsou podklad pro M05 (docs ř. 134), v M03 se z nich nic nedělá.
- Kouzla (M16), mimosmyslové schopnosti (M15): čtou jen stupeň únavy; žádný kód ani příznaky pro ně.
- Omdlení a umírání na stupni `Collapsed` (M12, hod 1k6 ze seedu): `potreby` jen hlásí stupeň a zakáže pohyb.
- Emoce a nálada (M10), stres, `socialni_vazby`, preference (M07), rozhodování (M06): žádné moduly, žádná závislost v kódu navíc.
- (Zásobník trávení `DigestionState` a zásobník energie zavedeny v řezu 5 M06, viz poznámka nahoře.) `Appetite`, `Satiety`, `Hydration`, `Energy`, `Nutrition`, `MaxEnergy` (zásobník energie je nový prvek, ne tyto názvy, DEV.153), samostatná hodnota `Sleep`, teplo, hygiena, nemoc z prochladnutí, jedovatost a kazivost jídla.
- Šablony sazeb podle `DietType` / hmotnosti (sazby z hmotnosti „později“), genetika (`potreby.genetika`, `vyziva.genetika` jsou prázdné sloty, nic nevytvářej).
- Omezení počtu spánků za den a pravidlo „po 24 h bez spánku se nicnedělání počítá jako procházka“ (odložené do M06 / M07; Jan vzal na vědomí). Stínová únava **není** mimo rozsah: patří do Kroku 2 po jádru.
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
12. **Jídlo a pití** snižují hlad a žízeň **hned** přes `DailyEnergyNeedKJ` a `DailyWaterNeedMl` druhu: sousto s energií rovnou denní potřebě sníží hlad o tolik bodů, kolik hlad přibude za herní den při průměrné aktivitě. `DailyWaterNeedMl` je **celková** denní voda (pití i voda v potravě; odsouhlaseno 2026-12-06, 01:50 Europe/Prague). `Eat` snižuje i žízeň podle vody v potravě. `Jed*`, `Efekty`, kazivost ne.
13. **`Collapsed`:** modul jen hlásí stupeň a blokuje pohyb; omdlení a smrt řeší M12 později.
14. **`NeedId`** jsou `snake_case` řetězce z katalogu (`hunger`, `thirst`, `fatigue`, `safety`, `social_contact`); váhy potřeb drží `NeedProfile` druhu v M03.
15. Pravidlo „inteligence nikdy pod 2“ a jeho výjimka (t1306u, t1307u) zůstává na fasádě M02 (už implementováno); `potreby` dodá jen postihy z tabulky.
16. **Dávka otevřených bodů zadání M03** (odsouhlaseno 2026-12-06, Jan ve skupině Willage, 01:50 Europe/Prague, „souhlas“ k doporučením Willage-ideas; zapsáno v docs `0162317`):
    1. `HeavyWork` = **2** body únavy za herní hodinu (střed rozsahu 1 až 3 z [D3]) — odsouhlaseno, není provizorium.
    2. Bdění v noci: **+0,5** bodu únavy za herní hodinu **navíc k činnosti**, jen u denních druhů (`NightWakeFatigueMult` 0 u nočních; násobek skřeta zůstává jako v docs / testovací tabulce). Hodnota 0,5 je v datech (`NightWakeRate`).
    3. Stínová únava **platí** (t16u, bod 7, varianta A): body z poklusu, běhu, sprintu a psychické práce se vedou zvlášť a po směně (10 herních minut) bez této činnosti z nich zbude čtvrtina. V kódu jako **Krok 2 po jádru** (samostatný commit).
    4. `DailyWaterNeedMl` je celková voda; `Eat` snižuje i žízeň podle vody v potravě.
    5. Pravidla „spát jednou denně, je-li aspoň unavená, dvakrát“ a „po 24 h bez spánku se nicnedělání počítá jako procházka“ zůstávají v kódu **odložená** (M06 / M07); Jan je vzal na vědomí. V README je uveď.

## Pořadí práce (dva commity, stejná větev)

Pracuj jen na `organismus-m03-potreby`. **Nesplácej oba kroky do jednoho commitu.**

1. **Krok 1 — jádro:** všechno v rozsahu kromě stínové únavy (včetně `Endurance`, sazeb, pásem, sprintového zásobníku, odpočinku, příjmu s vodou v potravě, bdění +0,5 a drobností z review M02). Oba testovací příkazy zelené. Jeden commit.
2. **Krok 2 po jádru — stínová únava:** až po zeleném kroku 1, podle sekce níže. Oba testovací příkazy znovu zelené. Samostatný druhý commit na téže větvi.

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
| `NightWakeRate`, `NightWakeFatigueMult` | sazba bdění v noci (**0,5** bodu za herní hodinu, v datech) a násobič druhu (0 u nočních, 1 u denních) |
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
| `HeavyWork` | **2** (odsouhlaseno 2026-12-06, 01:50 Europe/Prague) | střed rozsahu „1 až 3“ z [D3] |
| `Run` | **30** (rozhodnutí Jana 2026-12-13, dříve 60) | 0,5 bodu za reálnou s (1 reálná s = 1 herní minuta) |
| `Sprint` | **60** (rozhodnutí Jana 2026-12-13, nová činnost) | 1,0 bod za reálnou s |

Sprint se účtuje dvojím způsobem: činnost `ActivityKind.Sprint` (hlášená přes `ReportActivity`, např. provedením M06 při režimu pohybu Sprint) roste podle `FatigueRates.Sprint`, a vyčerpání zásobníku sprintu přidá navíc jednorázový bod únavy. Pokud konstruktor `FatigueRates` nedostane sprint, rovná se sazbě běhu (zpětná kompatibilita). Druhy mohou mít vlastní sazby (např. dvojnásobná výdrž na běh = poloviční sazba), výchozí `DefaultD3()` je zatím pro všechny druhy stejné. Bdění v noci (odsouhlaseno 2026-12-06, 01:50 Europe/Prague): když volající hlásí `isNight = true` a činnost **není** `Rest`, přičte se k sazbě činnosti `NightWakeRate × NightWakeFatigueMult`. `NightWakeRate` je v datech (**0,5** bodu za herní hodinu, stejné pro všechny druhy, nejde o syntetickou testovací hodnotu). U nočních druhů je násobič 0 (laň, zajíc, vlk), u denních 1 (člověk). Násobek skřeta zůstává **1** jako v tabulce testovacích dat (v docs je rytmus skřeta „chybí“, je to návrh).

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

Definice druhu (sdílený neměnný objekt): `DietType` (`Herbivore`, `Carnivore`, `Omnivore`; další hodnoty z docs `Insectivore` … **nepřidávej**), `DailyEnergyNeedKJ` (> 0), `DailyWaterNeedMl` (**celková** denní voda, pití i voda v potravě, **> 0**), `StomachCapacityKJ` (> 0, **jen uložené pole**, zásobník trávení se nezavádí).

- Závislosti: povinně `potreby`, volitelně `anatomie`; kadence `OnEvent`; žádné vlastněné hodnoty.
- `VyzivaModule` je vytvořen s `IPotreby` téhož jedince (stejná kontrola `ModuleMismatch` jako u atributů). Sám nic neukládá, **hlad a žízeň mění jen přes `IPotreby.SatisfyNeed`**.
- `Eat(tick, energyKJPer100g, massKg, waterFraction = 0)`: energie sousta v kJ = `massKg × 1000 / 100 × energyKJPer100g` (docs píší vzorec s hmotností v gramech, tady je kg); body hladu = `energie / DailyEnergyNeedKJ × denní přírůstek hladu při průměrné aktivitě`. Příklad kontroly: člověk s `DailyEnergyNeedKJ` 13 150 sní 13 150 kJ → hlad klesne o 50 bodů (24 h × 100 / 48 h). Zároveň se sníží **žízeň**: voda sousta v ml = `massKg × 1000 × waterFraction` (1 g vody ≈ 1 ml); body žízně = `vodaMl / DailyWaterNeedMl × denní přírůstek žízně při průměrné aktivitě`. Příklad: sousto pokryje celou denní potřebu vody → žízeň klesne o 100 bodů. `waterFraction` je 0–1 (konečné číslo). Docs říkají „podíl vody potraviny“ v `FoodNutrition`, ale pracovní id pole v docs ani ve `Spolecne/Vyziva_PARAMETRY.md` ještě není — tvar podpisu (`waterFraction` jako další argument `Eat`, knihovna `FoodNutrition` nemodeluje) je **rozhodnutí v kódu**, viz „Otevřené“.
- `Drink(tick, volumeMl)`: body žízně = `volumeMl / DailyWaterNeedMl × denní přírůstek žízně při průměrné aktivitě`.
- Údaje o potravině (`FoodNutrition` ze `Spolecne` / Resources) se v knihovně nemodelují; `Eat` bere kJ na 100 g, hmotnost a podíl vody. Metodu `CanEat` v této verzi **neimplementuj** (viz „Otevřené“).

## Validace

Neplatný vstup hodí výjimku při vytvoření (`ArgumentException` / `ArgumentOutOfRangeException`, česky, konkrétně), jako v M01 a M02.

- Čísla sazeb, násobků, zásobníku, hodin, energií: konečná (`IsFinite`), kladná tam, kde je to ve významu (násobek času > 0, `DailyEnergyNeedKJ` > 0, `DailyWaterNeedMl` > 0, `waterFraction` v intervalu 0–1).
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

Výživa (návrh testovacích hodnot z docs, kJ za den, ml za den **celkové** vody, kJ):

| Tvor | `DietType` | `DailyEnergyNeedKJ` | `DailyWaterNeedMl` | `StomachCapacityKJ` |
| --- | --- | ---: | ---: | ---: |
| laň | `Herbivore` | 27 000 | **8000 (PROVIZORIUM)** | 4 500 |
| zajíc | `Herbivore` | 3 200 | **400 (PROVIZORIUM)** | 800 |
| vlk | `Carnivore` | 16 300 | 2 400 | 27 600 |
| člověk | `Omnivore` | 13 150 | 2 500 | 6 000 |
| skřet | `Omnivore` | 11 400 | 2 200 | 5 000 |

`DailyWaterNeedMl` je celková denní voda (pití i voda v potravě). Člověk 2500 ml je celková potřeba z docs (EFSA). U **laně a zajíce** docs zatím uvádějí jen volné pití (2000 / 0) a celkovou vodu má dodat Willage-source: čísla **8000** a **400** jsou **PROVIZORIUM** jen v `ReferenceCreatures`, aby zajíc (a laň) mohli uhasit žízeň potravou; nejsou herní rozhodnutí a po dodání Source je nahradíš. 8000 ml u laně je jen zaokrouhlená spodní mez rozsahu 8–14 l z [S19] v docs, 400 ml u zajíce je testovací náhradní číslo **bez opory ve zdrojích**. Vlk 2400 a skřet 2200 zůstávají návrh z docs.

`DietType` člověka a skřeta je návrh (skřet bez zdroje), skřetí čísla jsou herní návrh. Hodnoty `NeedProfile` (`Importance`, `Sensitivity`) docs **neuvádějí**: v testovacích datech neutrální `1,0` označ jako provizorní. `Safety` aktivní u všech pěti (u člověka a skřeta návrh), `SocialContact` jen laň a vlk (zajíc je samotář, v první verzi je slot jen pro laň a vlka). `SafetyGrowthRate`, `SafetyDecayRate` a `SocialContactGrowthRate` v testovacích datech **nezadávej** (`null`), docs je nemají.

Pomocné deklarace (jako dnešní `IdentityAndAttributes` / `WithAnatomy`): doplň varianty s `potreby` a `vyziva` (a `anatomie`) pro `OrganismDefinition.Load`. Starý zkušební `NeedsTest` v `TestModule.cs` (Id `potreby` s klíči `hlad`, `zizen`, `unava_body`) je test stub pro obecné testy grafu; neměň jeho účel, ale ujisti se, že se nikdy nekombinuje se skutečným `PotrebyModule` v jedné sadě.

## Testy, které přidej

Nové soubory (např. `NeedsTests.cs`, `NutritionTests.cs`, `FatigueTests.cs`), zapoj do `Program.cs`. Konkrétní případy:

1. **Vytrvalost (M02):** laň 13, vlk 18, zajíc 6, člověk 11, skřet 8; `Endurance` nezadané = Odolnost jedince; 0, záporné, 33 a 40 selžou; `AttributeId` a sada atributů se nezměnily; stávající testy M02 zůstanou zelené.
2. **Pět tvorů:** efektivní sazby a denní přírůstky z tabulky, hodiny 0 → 100 (48 / 48 / 24 / 16 / 96 a 24 ×5) s tolerancí, `SprintStaminaMax` 22 / 16 / 30 / 18 / 40 s, aktivní potřeby (`SocialContact` jen laň a vlk, ostatním dotaz selže).
3. **Vzorec v datech:** jiná hodnota `SprintSecondsPerPoint` nebo referenčních hodin změní výsledek bez zásahu do kódu; tabulka násobků funguje (zdvojnásobení referenčního času zdvojnásobí T u všech).
4. **Stupně únavy:** přesně na hranici (1× / 2× / 3× / 4× vytrvalost) patří do nižšího stupně, těsně nad hranicí do vyššího; pro laň (13) a skřeta (8) jiné body, stejný poměr; postihy z tabulky (včetně Charisma −2 jen na `FullyExhausted` a Inteligence −2 od `Exhausted`); naléhavost únavy `min(1, body / (4 × vytrvalost))` včetně stropu.
5. **Fasáda:** `GetEffectiveAttributeBonus` bez zadaného postihu vezme postih z `IPotreby` (Tomáš na `Tired`: Síla a Obratnost −1 oproti základnímu bonusu); s explicitním postihem se chová jako dnes; bez `potreby` je výsledek základní bonus; zvíře s inteligencí ≤ 2 inteligenci neklesne; člověk s vyšší inteligencí neklesne pod bonus stupně 2 (−4); postih se odečítá od bonusu, základ a bonus v `IAttributes` se nemění; Charisma u laně dál hodí výjimku.
6. **Čas, sazby únavy a bdění v noci:** `Update` v jednom kroku = mnoho malých kroků (hlad, žízeň, body únavy, počet dnů v `Critical`); `Update` zpět v čase selže; sazba z `ActivityKind` a `A` se uplatní od dalšího přepočtu; ořez 0–100; `A` mimo 0–1 selže. `HeavyWork` přidá 2 body za herní hodinu. Bdění: člověk (`NightWakeFatigueMult` 1) při `Walk` a `isNight = true` dostane 1 + **0,5** = 1,5 bodu za hodinu; vlk (násobič 0) při stejné činnosti v noci zůstane na 1; `Rest` v noci únavu nepřidá. Hodnota 0,5 je v datech (změna `NightWakeRate` změní výsledek, testuj skutečných 0,5, ne syntetickou náhradu).
7. **Štítky a `Critical`:** meze šesti pásem (10 / 11, 30 / 31, …, 90 / >90); důsledek má jen `Critical`; hodnota 100 není smrt (modul dál funguje); den v `Critical` žízně přidá +10 a `Rest` / `Sleep` neubírá; hlad v prvním týdnu ubírá polovinu, ve druhém nic, po dvou týdnech +2 za den; týdny se počítají po herních dnech; čítače se nulují po opuštění `Critical`.
8. **Sprint:** plný zásobník, spotřeba v reálných sekundách (10 tiků = 1 s), vyčerpání ubere právě 1 bod únavy a sprint skončí, obnova za 120 s v klidu (`Rest`) na plnou hodnotu, `BeginSprint` selže na stupních od `Tired` a při prázdném zásobníku; hodnoty 22 / 16 / 30 / 18 / 40 s.
9. **Spánek a odpočinek:** délka plného spánku 8 − polovina bonusu Odolnosti (bonus +5 → 5 h, záporný bonus přičte nahoru), plný spánek odečte vytrvalost bodů, poloviční spánek polovinu, `Rest(h)` = `Sleep(h / 2)`, ořez na 0.
10. **Příjem:** `Eat` a `Drink` snižují hlad a žízeň o body podle `DailyEnergyNeedKJ` / `DailyWaterNeedMl` (kontrola: člověk 13 150 kJ → hlad −50 bodů; vlk 16 300 kJ → hlad −25 bodů; 1 kg zvěřiny 502 kJ / 100 g = 5 020 kJ). `Eat` s `waterFraction` snižuje i žízeň: sousto s vodou rovnou `DailyWaterNeedMl` (např. zajíc 400 ml při provizorní celkové potřebě 400 ml, `waterFraction` a `massKg` tak, aby `massKg × 1000 × waterFraction` = 400) sníží žízeň o 100 bodů; člověk 2500 ml vody v potravě stejně. Žízeň ani hlad neklesnou pod 0. `DailyWaterNeedMl` 0 při vytvoření druhu selže. Provizorní 8000 / 400 u laně a zajíce označ v testech jako provizorium.
11. **Graf modulů:** `potreby` bez `atributy` (např. zkušební sada) → `MissingRequiredDependency`; `vyziva` bez `potreby` → `MissingRequiredDependency`; entita bez `potreby` a `vyziva` se dál složí (sliz); `atributy` nemají `potreby` v závislostech (cyklus nevznikne); kadence `potreby` = `Seconds` (1 s), `vyziva` = `Event`; vlastněné klíče a `OwnerOf` / `CanWrite` / `EnsureCanWrite` (cizí modul nesmí psát `hunger`).
12. **`OrganismDefinition.Load` / `Compose`:** shoda objektu druhu u `potreby` a `vyziva`, `ModuleMismatch`, `SpeciesMismatch`, deklarace bez `SpeciesNeeds` (a naopak) selže, `IPotreby.Attributes` z jiného jedince selže.
13. Existující testy M01 a M02 a fasády zůstanou zelené.

Žádná logika „jen pro tento testovací druh“ v produkčním kódu.

## Krok 2 po jádru — stínová únava

Až po zeleném kroku 1 a jeho commitu. Do jádra (krok 1) stínovou únavu **nemíchej**; struktura `FatigueRates` a uložených bodů jí ale nesmí bránit.

**Pravidlo** (odsouhlaseno t16u, bod 7, varianta A; potvrzeno 2026-12-06, 01:50 Europe/Prague; [D3, s. 77]): body únavy z **poklusu, běhu, sprintu a psychické práce** se vedou **zvlášť** (stínové). Po jedné **směně** (10 herních minut = `ModuleCadence.SlowIntervalTicks`, 100 tiků) bez této činnosti z těchto stínových bodů **zbude čtvrtina**. Ostatní body únavy (chůze, těžká práce, bdění v noci, `AddFatigue`, důsledek `Critical`) stínové nejsou a tímto pravidlem se nekryjí.

Doplň:

- `ActivityKind.Trot` (poklus) a `ActivityKind.MentalWork` (psychická práce). Sazba poklusu z [D3]: 1 směna poklusu = 3 body → **18 bodů za herní hodinu** (v datech). Sazba psychické práce v [D3] je „1 až 3“ a **nemá** odsouhlasené přesné číslo: v produkčních výchozích datech ji nevymýšlej, v testech zadej hodnotu výslovně a v README ji uveď jako otevřenou.
- Sprint: stínový je bod únavy, který vznikne vyčerpáním zásobníku (`FatiguePoints` +1), a jakýkoli další bod z sprintu, kdyby přibyl.
- Po směně bez dané stínové činnosti zbude čtvrtina **těch** stínových bodů (jednou za ukončený výpad: zbylá čtvrtina se stane obyčejnými body a dál se nečtvrtí, dokud znovu nezačne táž činnost). Docs říkají jen „zbude čtvrtina“; že zbylá čtvrtina přestane být stínová, je **rozhodnutí v kódu**, v README ho pojmenuj.
- `FatiguePoints` (čtené, stupeň, naléhavost, postihy) je součet obyčejných a ještě stínových bodů. Odpočinek a spánek ubírají z úhrnu (nejprve ze stínových, pak z obyčejných — rozhodnutí v kódu, docs pořadí neuvádějí).
- Determinismus: stejný úsek času jedním krokem i po částech dá stejný úhrn i stejný zbytek stínových bodů.

**Testy kroku 2** (nový soubor nebo doplnění, zapoj do `Program.cs`):

1. Hodina běhu (`Run`, od 2026-12-13 30 bodů/h, původně 60) přidá 30 stínových bodů; po 10 herních minutách `Rest` z nich zbude 7,5 (čtvrtina), úhrn klesne o 22,5. Další směna v klidu už zbylých 7,5 nečtvrtí. Hodina sprintu (`Sprint`, 60 bodů/h) přidá 60 stínových bodů a po směně zbude 15.
2. Stejně poklus (sazba 18/h) a psychická práce (sazba zadaná v testu).
3. Vyčerpání sprintu: +1 bod je stínový a po směně bez sprintu z něj zbude 0,25 (úhrn a stupeň to zohlední; u tvorů s velkou vytrvalostí stačí kontrola úhrnu).
4. Hodina chůze nebo `HeavyWork` se po směně klidu **nečtvrtí**. `AddFatigue` a body z `Critical` také ne.
5. Člověk v noci při chůzi: +0,5 z bdění se nečtvrtí, 1 bod z chůze také ne.
6. Jeden velký `Update` = několik menších (úhrn i zbytek stínových bodů).

Po zelených testech (oba příkazy) samostatný commit, například „Organismus M03: stínová únava (krok 2)“.

## Kritérium hotovo

- `dotnet run -c Release --project cs/Willage.Organism.Tests` je zelené.
- `dotnet run -c Release --project cs/Willage.Gen.Testy` je zelené (Organism nepoužívá, ale nesmí se nic rozbít; test G-4 `ZrusVse` je občas flaky — při jediném selhání spusť znovu, viz AGENTS.md).
- Testy pusť lokálně na VM, ani jedno nepotřebuje Godot. Žádné GitHub Actions ani CI.
- Dva commity na `organismus-m03-potreby`: nejdřív jádro (krok 1), potom stínová únava (krok 2); po každém kroku oba testovací příkazy zelené.
- `cs/Willage.Organism/README.md` popisuje M03 (volitelné moduly `potreby` a `vyziva`, `Endurance` v M02, čas a tiky, sazby jako násobky, štítky a `Critical`, únava, sprint, odpočinek, příjem včetně vody v potravě, fasáda, testovací data, stínová únava po kroku 2) a obsahuje sekci otevřených otázek z tohoto zadání, včetně odložených pravidel spánku (Jan vzal na vědomí, M06 / M07) a provizoria celkové vody laně a zajíce.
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

## Drobnosti z review M02 (KontrolBot, udělat v rámci M03)

Neblokující položky z review kódu M02. Udělej je v **kroku 1** (jádro), malé testy a opravy, bez změny odsouhlaseného chování M02. Nové soubory končí znakem nového řádku.

1. Test, který projde celou tabulku bonusů stupňů 0–32 (`AttributeBonusTable.BonusFor`) a ověří očekávané bonusy.
2. Test odmítnutí hodnot 33–40 kontroluje, že hlášení obsahuje slovo „provizorium“.
3. Konstruktor `SpeciesAttributes(AttributeSet, AttributeBaseline)` musí odmítnout baseline, která obsahuje atributy mimo sadu.
4. `OrganismDefinition.Load` ověří deklaraci modulu `atributy` vůči sadě už při načtení druhu, nejen až v `Compose`.
5. Odstraň nedosažitelné větve `throw` v `AttributeBonusTable`.
6. Hustší testy validace anatomie: výška jedince mimo rozsah druhu, `HeightMMin` > `HeightMMax`, nekonečno nebo 0 na úrovni druhu. `ThrowsRange` musí očekávat konkrétní typ výjimky, ne obecnou `ArgumentException`.
7. Testy fasády: záporný postih (má selhat) a inteligence 0 a 3 (pravidlo podlahy / výjimky ≤ 2).
8. Každý nový soubor končí znakem nového řádku.

## Otevřené / rozhodnutí v kódu

V docs zůstává otevřené. V kódu z toho udělej jen tohle (a v README to pojmenuj):

1. **Kam patří `Endurance`:** docs nerozhodují. **Rozhodnutí v kódu:** do M02 `SpeciesAttributes` (malá změna M02 v rámci M03), výchozí hodnota z Odolnosti jedince; čte se přes `IAttributes`; škála provizorně 1–32.
2. **Rozdělení sazby hladu a žízně** na `Base*Rate` a `Activity*Rate` je v docs **otevřené**. V kódu: `Base` = 100 / T, `Activity` = 0 v první verzi; vzorec `Base + Activity · A` zůstává; denní přírůstek při průměrné aktivitě je počítaný jednou funkcí. „Průměrnou aktivitu“ docs nedefinují, proto ji nezaváděj.
3. **Pracovní id** (`FatiguePoints`, `SprintStamina`, `Safety`, …, `NeedId` řetězce, klíče `snake_case`) jsou návrh; použij konzistentně. Klíče `activity_kind`, `is_night`, `is_sprinting`, `hunger_critical_hours`, `thirst_critical_hours` a `ActivityKind` (`Rest`, `Walk`, `HeavyWork`, `Run`) jsou **dodatečný stav / typ**, který docs nejmenují; zvolená nejmenší varianta, v README označ jako rozhodnutí v kódu.
4. **Povinnost modulů** `potreby` a `vyziva` je návrh → v kódu volitelné (bez nového `ComposeError`).
5. **Čas:** simulace nemá hodiny, takže operace a `Update` berou `long` tik explicitně (1 herní hodina = 600 tiků); sprint počítá v reálných sekundách (10 tiků = 1 s). Docs říkají „reálný čas“ u sprintu (honička, t1273u) a „herní čas“ u ostatních potřeb; jiný výklad nezaváděj.
6. **`HeavyWork` = 2** a **`NightWakeRate` = 0,5** jsou odsouhlasené (2026-12-06, 01:50 Europe/Prague), hodnoty v datech, nejsou provizorium ani syntetický test. `NightWakeFatigueMult` skřeta zůstává **návrh 1** (v docs rytmus „chybí“).
7. **Stínová únava je odsouhlasená** (t16u, bod 7, varianta A). Není otevřený produktový bod: implementuj ji v **Kroku 2 po jádru**. Rozhodnutí v kódu (docs mlčí): zbylá čtvrtina přestane být stínová; odpočinek ubírá nejdřív stínové body. Sazba psychické práce zůstává otevřená („1 až 3“).
8. **Stupeň `Collapsed`:** docs neuvádějí postihy k atributům, jen omdlení. **Rozhodnutí v kódu:** postihy `FullyExhausted` zůstávají (stupeň není lepší než předchozí); `FastestAllowedMovement` = `None`. Událost „`Collapsed`“ a hod 1k6 se neimplementují (M12).
9. **Odečet při spánku:** docs říkají „tolik bodů, kolik je Odolnost (šířka jednoho stupně)“ a t17u mění šířku stupně na vytrvalost → odečítá se **vytrvalost**. Délka plného spánku se bere z **bonusu Odolnosti** (ne vytrvalosti). Zaokrouhlení záporného bonusu: velikost nahoru, jak ukazuje příklad v docs. Poloviční spánek lineárně.
10. **Omezení spánku** „jednou denně, je-li aspoň unavená, dvakrát“ a „po 24 h bez spánku se nicnedělání počítá jako procházka“ zůstávají **odložená do M06 / M07** (chybí definice dne a „nicnedělání“). Jan to 2026-12-06 **vzal na vědomí**. V první verzi **neimplementuj**; v README je výslovně uveď jako odložené.
11. **Vliv `Critical`:** dny se počítají z nasbíraných hodin v pásmu `Critical` (hodnota > 90, protože pásmo „91–100“ má pro spojitou hodnotu mezeru); čítače se **nulují po opuštění pásma** (docs mlčí); blokace / polovina odečtu při spánku platí, dokud je potřeba v `Critical` (u hladu podle týdne), a týká se `Rest` i `Sleep`.
12. **Hranice pásem** u spojité hodnoty: horní meze 10 / 30 / 50 / 70 / 90 / 100 jako „≤“; v docs jsou jen celočíselné rozsahy.
13. **„Klid“ pro obnovu sprintu** = `ActivityKind.Rest`; docs „po 2 minutách klidu“ nedefinují, zda chůze klid je. Zásobník se počítá z uložené činnosti platné v daném úseku.
14. **`Eat` / `Drink` a voda v potravě:** `DailyWaterNeedMl` je celková potřeba (odsouhlaseno). `Eat` má navíc `waterFraction` (0–1, podíl vody potraviny z docs); voda v ml = `massKg × 1000 × waterFraction`. Tento tvar je **rozhodnutí v kódu**: docs pole v `FoodNutrition` jmenují jen jako „podíl vody potraviny“, pracovní id v docs ani ve `Vyziva_PARAMETRY.md` ještě není a knihovna `FoodNutrition` nemodeluje. `CanEat` se neimplementuje. **Celková voda laně a zajíce čeká na Willage-source:** v `ReferenceCreatures` jsou jen označená provizoria 8000 ml a 400 ml (nenulová, aby šlo uhasit žízeň potravou); po dodání je nahradíš. Rozpor „zajíc nikdy neuhasí žízeň“ tím odpadá.
15. **`SafetyGrowthRate`, `SafetyDecayRate`, `SocialContactGrowthRate`** docs nemají čísla → volitelné, v datech `null` (bez automatické změny); `RaiseSafety` a `SatisfyNeed` fungují vždy. `NeedProfile` `Importance` a `Sensitivity` nemají číslo → provizorní neutrální `1,0` v testovacích datech; `GetUrgency` je nepoužívá.
16. **Vazba `PotrebyModule` na `IAttributes` v konstruktoru** (stejný objekt jako v sadě, jinak `ModuleMismatch`) je volba implementace; docs říkají jen „čtení přes rozhraní“.
17. **Hodnoty 33–40** dál odmítá validace (provizorium M02). **Mez `D` = 20 m a třída `E`** v M02 se nemění.
18. **`RestRecoveryRate` / `SleepRecoveryRate`** z definice v docs nahrazují datová pole `FullSleepBaseHours` (8) a `RestEffectFactor` (0,5), protože [D3, s. 78] další sazbu nedává.
