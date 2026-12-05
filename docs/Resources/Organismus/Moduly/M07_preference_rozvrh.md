# M07 Preference a návyky — `preference`, `rozvrh`

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`).

## Účel

Co jedinec upřednostňuje (preference) a jaký má rytmus (`rozvrh`, `ActivityPeriod`).

## Definice (druh) — `preference.definice`

`SpeciesPreferences`, `ActivityPeriod`, `CircadianProfile`.

## Genetika (individuální korekce) — `preference.genetika`

Zatím prázdný slot (vzorec dědičnosti je odložen). Navržená korekce, čeká na potvrzení: `GeneticPreferences`.

## Instance (herní data jedince) — `preference.instance`

`AcquiredPreferences`, `HabitState`, `HomeSite`.

## Rozhraní

Princip (odsouhlaseno 2026-12-05, Jan, t1303u; viz [Organismus.md](../Organismus.md)): modul má v C# vlastní rozhraní pro definici, genetiku, instanci a výpočet výsledných hodnot. Ostatní systémy s modulem pracují jen přes něj a přes fasádu entity, nikdy přímo s jeho daty.

Co modul nabízí ostatním (jen popis, bez kódu; **návrh, čeká na potvrzení**): preference (váhy) pro rozhodování, denní rytmus a okna aktivity, návyky.

## Závislosti

M3 (jídlo), M8 (získané). **První:** `rozvrh` ano (vesničan i zvěř hrubě); `preference` slot.

## Odsouhlasená rozhodnutí

Z `TODODodo.md` (odškrtnuté položky):

- [x] Společná `PreferenceEntry` a vrstvy druh / genetika / zkušenost
- [x] Potrava, úkryt (`Habitat` / `Shelter` / `HomeSite`), spánek, vyměšování
- [x] Biologie má přednost před chutí (`DietType`, `Jed*`, hlad)
- [x] `HabitState` oddělený od preference
- [x] `CircadianProfile` zpřesňuje `ActivityPeriod`; `Sleep` ≠ `Rest`

Z `Principy_ze_simulace.md` (ověřeno v simulaci, schváleno):


Z tabulky „Kde je Organismus širší“ (stav jádra simulace):

| Oblast v Organismu | Stav v jádru |
|---|---|
| Preference (vrstvy druh / genetika / zkušenost), cirkadiánní okna | Rozvrh NPC podle herní hodiny; zvěř zatím bez oken bdělosti |

## Návrhy čekající na potvrzení

Zatím žádné samostatné návrhy (viz „Chybějící parametry“ — také návrh, čeká na potvrzení).

## Chybějící parametry

**Návrh, čeká na potvrzení.** Parametry, které skutečný organismus potřebuje a které nejsou ani v Organismu, ani ve `Spolecne` (inspirace: biologie, etologie, DrD, RimWorld, Dwarf Fortress, Crusader Kings; názvy pracovní).

- `SeasonalActivityShift` (zima, rozmnožování, migrace) — nový; sezóna mění aktivitu, `CircadianProfile` je jen denní.
- `MoonLightSensitivity` — nový; noční druhy podle fáze měsíce.
- `ComfortPreference` (teplota, vlhkost, vítr) — nový; vazba na termoregulaci a úkryt.
- `Neophobia` / `Neophilia` — nový; ochota zkusit neznámé jídlo, místo, osobu.
- `AversionLearning` (naučené odmítnutí po otravě) — nový; chuť není jen vrozená, jed se zapamatuje.
- `RoutineStrictness` — nový; jak pevně se jedinec drží návyku.

## Otevřené otázky

- zda preference není součást M6; okna bdělosti; sloučit `rozvrh` do tohoto modulu?
- [ ] `Cathemeral` vs Resources `Aktivita`
- [ ] Čísla vah a příklady pro vlka a jelena
- [ ] Okna bdělosti pro denní / noční / soumračný druh

## Podrobný model (přesunuto z Organismu.md)

Původní řádky `Organismus.md` @ `faaac03`: 227–230, 236, 1169–1236, 1238, 1393–1401, 1549–1554, 1571. Vlastnictví polí (`Owner`: Species / Genetics / Instance) je v tabulkách u každého pole.

### OrganismDefinition — identita druhu (výřez pro tento modul)

| Id | Name | DataType | Owner | Storage | Unit / Allowed | Description |
| --- | --- | --- | --- | --- | --- | --- |
| `ActivityPeriod` | Aktivita | Enum | Species | stored | `ActivityPeriod` | |

### Preference a návyky

Stav: **návrh polí**. Preference = co jedinec upřednostňuje. Návyk = co pravidelně dělá. Nejsou totéž: jelen preferuje místo s rozhledem; návyk je návrat na konkrétní místo každý večer.

Vrstvy (sčítají se, získaná může přepsat váhu):

| Objekt | Owner |
| --- | --- |
| `SpeciesPreferences` | Species |
| `GeneticPreferences` | Genetics |
| `AcquiredPreferences` | Instance |

#### Společná položka `PreferenceEntry`

| Id | Typ | Význam |
| --- | --- | --- |
| `PreferenceId` | Reference | položka katalogu |
| `Domain` | Reference | `PreferenceDomainCatalog` |
| `TargetId` | Reference? | konkrétní položka (jablko, nora) |
| `FeatureId` | Reference? | vlastnost cíle (čerstvé, kryté) |
| `PreferenceValue` | Float | −100…+100 |
| `Weight` | Float | důležitost |
| `Context` | Object? | kdy platí (denní doba, sezóna, hlad) |
| `Source` | Enum | `Innate` / `Genetic` / `Acquired` |
| `Confidence` | Float | síla naučené preference |

**Přednost biologie:** preference jen řadí přípustné možnosti. `DietType`, toxicita `Jed*` a hlad mají přednost. Oblíbené jedovaté jídlo se **nebere**.

#### Potrava — `FoodPreferences`

Není nový `DietType`. Druh jídla, konkrétní položka, čerstvost, `StavUpravy`, známá / neznámá / dříve odmítnutá.

Chování při příjmu (ne samostatná AI): výběr preferovaného sousta, odmítnutí neoblíbeného, ukládání, krmení mláděte, sdílení ve skupině, hledání podle denní doby.

#### Úkryt

| Pojem | Význam |
| --- | --- |
| `HabitatPreference` | prostředí druhu — už `EnvironmentPreferenceCatalog` |
| `ShelterPreference` | typ místa: nora, jeskyně, hnízdo, stáj, louka; krytí, rozhled, únik, teplota, vlhkost, blízkost vody, sám / ve skupině |
| `HomeSite` | kde se jedinec nebo skupina skutečně vrací (instance / skupina, ne natvrdo z druhu) |

#### Spánek — `SleepPreferences`

`SleepDurationMin` / `SleepDurationMax`, souvislý spánek vs kratší úseky, místo, povrch, sám / v páru / ve skupině, potřeba rozhledu nebo hlídání, citlivost na hluk, světlo a pohyb.

`Sleep` (deficit 0–100) ≠ `Rest` (ležení, přežvykování, pozorování bez spánku).

`CircadianProfile` zpřesňuje hrubý druhový `ActivityPeriod` (okna bdělosti a odpočinku). Čísla oken **doplnit**.

#### Vyměšování — `EliminationPreferences`

Fyziologie odpadu je později (Health). Tady jen chování: `PreferredSubstrate`, `PreferredCover`, `PreferredDistanceFromHome`, `AvoidFoodArea`, `AvoidSleepArea`, `PrivacyPreference`, `GroupBehavior`, `ScentMarking`.

Fyzický objekt výkalu se nezavádí, dokud nemá herní význam (značkování teritoria ano jako signál, ne jako loot).

#### Návyky — `HabitState`

| Id | Význam |
| --- | --- |
| `DailyRoutine` | opakovaný denní sled |
| `FeedingHabits` | kdy a kde jí |
| `SleepingHabits` | místo a čas spánku |
| `EliminationHabits` | místo vyměšování |
| `SocialHabits` | s kým tráví čas |

Návyk odkazuje na konkrétní `HomeSite` nebo časové okno. Vzniká opakováním (`Acquired`), není vrozená preference.

#### ActivityPeriod

| Enum | Resources `Aktivita` |
| --- | --- |
| `Diurnal` | `denni` |
| `Nocturnal` | `nocni` |
| `Crepuscular` | `soumrakova` |
| `Cathemeral` | v Resources zatím není |

### Katalogy (ne enumy) (výřez pro tento modul)

Nové položky se přidávají v datech.

| Katalog | Příklady | Poznámka |
| --- | --- | --- |
| `PreferenceDomainCatalog` | Food, Shelter, Sleep, Elimination, Social, Activity | |
