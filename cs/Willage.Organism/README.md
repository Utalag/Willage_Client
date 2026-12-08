# Willage.Organism

Obecný model organismu skládaný z modulů (net9.0, bez Godotu, bez NuGet). Rozhodnutí: [docs/Resources/Organismus/](../../docs/Resources/Organismus/Organismus.md).

## Stav: M01–M05 (identita, anatomie, atributy, potřeby, výživa, vnímání, pohyb)

| Typ | Role |
| --- | --- |
| `IOrganismModule` | kontrakt modulu: `Id`, závislosti, `OwnedValues`, `Cadence` |
| `OrganismDefinition` | druh + volitelné `SpeciesNeeds` / `SpeciesNutrition` / `SpeciesPerception` / `SpeciesMovement`; `Load` / `Compose` hlídají shodu |
| M01 `identita` | povinný |
| M02 `anatomie` | volitelný |
| M02 `atributy` | povinný; volitelné `SpeciesAttributes.Endurance` (vytrvalost druhu 1–32, jinak odolnost jedince) |
| M03 `potreby` | volitelný; kadence 1 s; hlad, žízeň, body únavy, sprint, Safety, operace |
| M03 `vyziva` | volitelný; kadence událost; `Eat` / `Drink` mění stav přes `IPotreby` |
| M04 `vnimani` | volitelný; kadence 1 s; podezření, fáze, seznamy, efektivní smysly; vyžaduje `identita` + `anatomie` |
| M05 `pohyb` | volitelný u entit bez přesunu; u tvorů očekáván; kadence každý tik; poloha, směr (8 výsečí), způsob, cíl, krok po terénu |
| `OrganismFacade.GetEffectiveAttributeBonus` | postih z `IPotreby`, pokud je v sadě (`int? fatiguePenalty`) |

Moduly M03: Id `potreby`, `vyziva`. `potreby` vyžaduje `identita` + `atributy`; `IPotreby.Attributes` musí být tentýž objekt jako `IAttributes`. Sazby hladu/žízně: `100 / (referenční hodiny × násobek druhu)`; referenční hodiny zadává data druhu (`ReferenceNeedRates`), ne konstanty v kódu.

Modul M04 `vnimani`: bez závislosti na `pohyb`. Činnost výstupů je `PerceptionActivity` (mapování z M05 dělá volající). Překrytí smyslů a mřížku entit počítá systém světa; knihovna nabízí `StimulusRules` a přijímá podněty přes `AddSuspicion` / `SetOngoingStimulus`. Síla podnětu `s = 1 − d / R_eff` (0–1). Sazba podezření `dS/dt = FillRate × s × všímavost / 100 × L − DecayRate` v **reálných sekundách** (`tick / TickHz`). Fáze `Calm` / `Suspicious` / `Detected` s hysterezí z prahů v datech druhu. Seznamy: whitelist neplní (`L = 0`), blacklist zrychluje (`L = 2`); výjimka jedince přebíjí druh, na stejné vrstvě vyhrává blacklist. Úhel směru těla: **0° = +Z**, azimut roste po směru hodinových ručiček (pohled shora). V1 bez větru a světla (vítr se v první verzi ignoruje).

Spánek: `FullSleepBaseHours` (8) ± polovina bonusu odolnosti; účinek odečte **vytrvalost** bodů. Odpočinek: `RestEffectFactor` (0,5).

Modul M05: Id `pohyb`. Povinné závislosti `identita`, `anatomie`; volitelné `potreby`, `atributy`, `zdravi`, `inventar`. Bez `potreby` jsou povoleny všechny `AvailableModes` včetně sprintu bez zásobníku. S `potreby` se čte `FastestAllowedMovement`, `IsSprinting` a při sprintu volá existující `BeginSprint` / `EndSprint` — **`Step` nevolá `IPotreby.Update`**; přepočet potřeb (včetně zásobníku sprintu) řídí volající simulace, stejně jako u ostatních modulů s oddělenou kadencí. Ne volá `ReportActivity` (tu volá nastavovatel způsobu, typicky M06 nebo hráč). Rychlosti jsou v m/s v **reálné** sekundě; v intervalu Δ tiků modul provede Δ kroků po `1/10` s (ekvivalentně `rychlost × (Δ / 10)` m). `TimeScale` na pohyb neplatí. Terén jde argumentem `ITerrainSurface.IsPassable`; modul nehledá trasu ani neřeší kolize mezi tvory.

**Pohyblivost jedince (násobič *k*):** v `SpeciesMovement.BaseMobility` (pracovní hodnoty referenčních tvorů). *P* = `BaseMobility` + 2 × surový bonus Síly + surový bonus Obratnosti (`IAttributes.GetBonus`, ne fasáda po únavě). Před čtením tabulky se *P* ořeže na 1–32 (`AttributeBonusTable.BonusForMobilityDegree`) — **platí, potvrzeno Janem 2026-12-06 20:49 (R-2026-12-06-29); variantou bylo rozšíření tabulky** (nahrazuje dřívější výjimku u *P* mimo rozsah). *b* a *b_ref* z tabulky k ořezanému *P* a *P_ref* typického jedince druhu (`SpeciesAttributes.Baseline`); *k* = clamp(1 + (*b* − *b_ref*) / `MobilityRules.SlopeDivisor`, `MinMultiplier`, `MaxMultiplier`). `GetEffectiveSpeed` násobí tabulkovou rychlost × *k*. Bez `IAttributes` je *k* = 1; ve složeném organismu shoda objektů atributů v `OrganismFacade.Compose`. M03 beze změny. Bod 3 z 17:33 (Obratnost + zásobník) **zrušen Janem 2026-12-06 17:50** — obratnost je jen v *P*.

### Konvence `Heading8`

`North = 0` směřuje **+Z**; index roste po směru hodinových ručiček (pohled shora). `HeadingDegrees = index × 45`. Po každém kroku se směr přichytí na nejbližší výseč; při přesně polovičním úhlu (např. 112,5° mezi 90° a 135°) platí zaokrouhlení na sudou výseč (`MidpointRounding.ToEven`, tedy 112,5° → index 2).

### Rozhodnutí v kódu (M03 implementace)

- **Čítače Critical:** hodiny v pásmu > 90 se přičítají jen od okamžiku překročení 90 v daném kroku (`(90 − stará hodnota) / sazba` před zbytkem); determinismus jeden velký `Update` = mnoho malých.
- **Stupeň `Collapsed`:** pouze součet běžných a stínových bodů únavy; omdlení/umírání (M12) zde není.
- **Vlastněné klíče:** `activity_kind`, `is_night` a `shadow_fatigue_points` se drží v modulu jako rozhodnutí implementace (docs je neuvádějí jako OwnedValues); simulace je čte při `Update`.
- **Sprint:** zásobník a vyčerpání běží v **reálných sekundách** (tik 10 Hz), ne v herních hodinách; po skončení sprintu uprostřed kroku simulace pokračuje hromadnou větví včetně stínové únavy.
- **`GetDailyGrowthAtAverageActivity`:** 24 × (`Base*Rate` + `Activity*Rate`) pro průměrnou aktivitu A = 1.

### Rozhodnutí v kódu (M04 implementace)

- **Čas podezření:** reálné sekundy (`ModuleCadence.TickHz`), stejně jako sprint M03.
- **Úhel směru:** `double` ve stupních, 0° = +Z, po směru hodin.
- **Konflikt seznamů:** výjimka jedince přebíjí druh; na stejné vrstvě blacklist před whitelistem.
- **`SoundOutputRadius`:** uložená hodnota „v klidu“ (chůze); běh = × 2,5 přes `PerceptionActivity`, ne druhé pole.
- **`VisibilityBase`:** ruční datum druhu, ne vzorec z anatomie.
- **`GetPerceived`:** dopočtený seznam; systém světa ho nastaví přes `ReplacePerceived` po vyhodnocení.

### Rozhodnutí v kódu (M05 implementace)

1. **Sprint:** používá `IPotreby.BeginSprint` / `EndSprint`, ne nové API v M03.
2. **`ReportActivity`:** nevolá modul pohyb.
3. **Bez `potreby`:** všechny nabízené způsoby včetně sprintu.
4. **`SetMode` nad strop únavy:** snížení na nejrychlejší dovolený způsob.
5. **Cíl:** v1 je bod (X, Z); sledování živého cíle aktualizuje volající.
6. **`MovementGroup`:** stringový štítek bez vlivu na výpočet.
7. **Vlastněné klíče cíle:** `move_target_x` / `move_target_z` (logická dvojice pro `move_target` z docs).
8. **Grafika, vzdání honu, bezpečné vzdálenosti:** mimo rozsah M05 (M06 / Game Art).
9. **Plazení (Jan, 2026-12-06):** nejpomalejší způsob; rychlost = `SneakSpeedMS × CrawlSpeedMult` (násobič vůči plížení, ne chůzi). Referenční `CrawlSpeedMult` = 0,5 u pěti tvorů v testech; na všechny způsoby včetně plazení se pak uplatní násobič pohyblivosti *k*.
10. **Pohyblivost:** výpočet v `MobilityRules`; `b_ref` se nikdy neukládá natvrdo — vždy z baseline druhu.

### Tabulka rychlostí M05 (testovací data pěti tvorů, m/s)

| Druh | `BaseMobility` | Sneak | Walk | Run | Sprint (×) | Trot (×) | Crawl (× Sneak) |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| laň `jelen_evropsky` | 12 | 0,6 | 1,4 | 6,0 | ×1,55 → 9,3 | ×2,2 → 3,1 | ×0,5 → **0,3** |
| zajíc `zajic_polni` | 13 | 0,5 | 0,8 | 8,4 | ×1,43 → 12,0 | ×2,25 → 1,8 | ×0,5 → **0,25** |
| vlk `vlk_obecny` | 15 | 0,6 | 1,4 | 6,5 | ×1,6 → 10,4 | ×1,7 → 2,4 | ×0,5 → **0,3** |
| člověk `clovek` | 11 | 0,6 | 1,4 | 2,7 | ×1,7 → 4,6 | ×1,45 → 2,0 | ×0,5 → **0,3** |
| skřet `skret` | 9 | 0,6 | 1,3 | 2,5 | ×1,7 → 4,3 | ×1,4 → 1,8 | ×0,5 → **0,3** |

Tabulkové sloupce rychlostí platí pro **průměrného jedince** (*k* = 1).

## M06 — `rozhodovani` a `cinnosti` (rozhodování a provádění činností)

| Typ | Role |
| --- | --- |
| `IRozhodovani` / `RozhodovaniModule` | z potřeb, vnímání a kandidátů ze světa vybere záměr (jedna `Action` — kontrakt odsouhlasený Janem); kadence 1 s |
| `ICinnosti` / `CinnostiModule` | každý tik záměr provede: pohyb k cíli, účinky na potřeby, útěk, vyhodnocení honu; kadence každý tik |
| `SpeciesDecision` | definice druhu: seznam činností, váhy instinktů (`InstinctProfile`), `HalfDistanceM` (d½), doba závazku |
| `SpeciesActivities` | definice druhu: bezpečná vzdálenost útěku, tolerance příchodu, vzdálenost dostižení, poloměr a doba vzdání honu, pauza po neúspěchu |
| `BehaviorCatalog`, `InstinctCatalog` | katalogy jako data (id řetězce), ne enumy; druh si může přidat vlastní činnost |
| `ActionState` | `BehaviorState`: činnost, cíl, skóre při zvolení, tik zvolení, plánovaná délka, přerušitelnost |

**Priorita (schváleno t1270u):** síla potřeby (lineární 0–1 z `IPotreby.GetUrgency`) × hodnota cíle × `1 / (1 + d / d½)`. **Závazek a hystereze (ověřeno v simulaci):** skóre při zvolení se uloží, aktuální cíl zůstává kandidátem, záměr se drží, dokud vlastní skóre neklesne; odložený hlavní záměr se po krátké činnosti vrací. **Hrozby:** bez modulu `vnimani` se činnost s `RequiresThreat` nenabídne (rozhodnuto Janem); hrozba musí být vnímaná, nesmí být na whitelistu, smí přerušit záměr i bez poklesu vlastního skóre. **Hon (M05-4 A):** dostižení je fyzika — `EvaluateChase` dostane rychlosti a zbývající sprint; hash se nepoužívá.

Kandidáty na akci (`ActionOption`: činnost, cíl, volitelná hodnota cíle) dodává svět; modul si je nevymýšlí. Vzdálenost k cíli se počítá z `IMovement`, je-li modul `pohyb` v sadě. `cinnosti` hlásí činnost modulu `potreby` přes `ReportActivity` (M05 ji nevolá).

### Pracovní hodnoty – nerozhodnuto Janem (M06)

1. Rozdělení závislostí: `rozhodovani` vyžaduje `potreby`, volitelně `vnimani`, `pohyb`, `vyziva`, `preference`, `rozvrh`, `pamet`, `emoce_nalada`; `cinnosti` vyžaduje `rozhodovani`, volitelně `pohyb`, `potreby`, `vnimani`, `vyziva`.
2. Síla potřeby se násobí `Importance` z profilu potřeb druhu; `Sensitivity` se zatím nepoužívá.
3. Činnost bez potřeby má sílu potřeby 1; bez modulu `pohyb` je faktor vzdálenosti 1.
4. `ThreatUrgencyFloor` (spodní hranice síly potřeby u reakce na hrozbu) a `DefaultInstinctWeight`; hodnota cíle u hrozby se násobí sílou vnímaného podnětu.
5. `CommitmentTicks` (minimální doba závazku) — docs ji vedou jako návrh `CommitmentStrength`.
6. Tvar `SpeciesActivities` a všechna jeho čísla: bezpečná vzdálenost útěku, tolerance příchodu, vzdálenost dostižení, poloměr a doba vzdání honu, pauza po neúspěchu (jádro simulace: vlk 600 herních s). Pravidlo vzdání honu i bezpečné vzdálenosti patří do M06 (R-2026-12-06-19), čísla ne.
7. Tvar účinků činnosti (`ActivityEffect`): body potřeby a herní hodiny za reálnou sekundu.
8. `TargetType` (entita / bod / skupina) a porovnání cílů; odložený záměr se ukládá jen při přechodu na krátkou činnost, která není reakcí na hrozbu.
9. V testovacích datech: bezpečná vzdálenost útěku 35 m (člověk), 100 tiků pauzy po neúspěchu honu.

### Otevřené body M06

1. **Kolize vlastněných hodnot:** moduly `potreby` a `vnimani` si oba nárokují `last_update_tick`, takže je nelze složit do jedné entity (`Compose` selže na `DuplicateOwnedValue`). Dokud se klíč nerozdělí, nejde `rozhodovani` propojit s vnímáním v ostré sadě. Testy M06 proto skládají sadu bez `vnimani`.
2. Pořadí činností při konfliktu potřeb, minimální sada činností zvěře a číselné váhy (docs: „až po scénáři samotný jelen“).
3. Pravidlo vzdání honu (poloměr, doba, únava) a bezpečné vzdálenosti útěku pěti tvorů — návrh Willage-source (zajíc 20 m, skřet 30 m) čeká na rozhodnutí.
4. `RiskTolerance` / `Boldness`, `DecisionNoise`, `ActivityBudget`, `TerritoryRadius`, `ForagingStrategy`, `PlayTendency` — v docs jen návrh, neimplementováno.
5. Genetika `rozhodovani` (korekce vah) — prázdný slot.
6. Pravidla „spát jednou denně“ a „po 24 h bez spánku nicnedělání = procházka“ (odloženo do M06/M07 z M03).
7. Kořist, smrt a hlad lovce po dostižení řeší svět / M11, M14 — `cinnosti` jen hlásí `Caught`.

## Otevřené / rozhodnutí v kódu

1. `Endurance` v M02 `SpeciesAttributes` (1–32).
2. Rozdělení `Base*Rate` / `Activity*Rate` hladu a žízně: activity = 0 do rozhodnutí Jana.
3. `waterFraction` u `Eat` — rozhodnutí v kódu (docs nemají Id pole).
4. Stínová únava: po směně (100 tiků) bez poklusu/běhu/sprintu/psychické práce zbude čtvrtina stínových bodů jako obyčejná únava (zbytek zmizí); další směna klidu už nečtvrtí, dokud nepřibydou nové stínové body. Odpočinek/spánek nejdřív ubírá stínové body.
5. Sazba psychické práce v produkčních datech není (rozsah 1–3 v docs).
6. Odložené do M06/M07: limit spánků za den; po 24 h bez spánku „nicnedělání“ = procházka.
7. Safety / SocialContact automatické sazby v datech null — jen operace.
8. M05: násobiče povrchu, svahu, počasí, nákladu a zranění později (výchozí 1,0); zákaz sprintu při velkém naložení až s `inventar` (M17).
9. M05: plavání, šplhání, skoky, `Maneuvering` — mimo první verzi.
10. M05: **P mimo 1–32** se ořeže na 1–32 v `BonusForMobilityDegree` — **platí, potvrzeno Janem 2026-12-06 20:49 (R-2026-12-06-29); variantou bylo rozšíření tabulky**. Výjimka pro stupně 33–40 v `BonusFor` je provizorium, které zatím není rozhodnuté; Jan potvrdil jen ořez pohyblivosti na 1–32.

`DailyWaterNeedMl` laně, zajíce a vlka (12 000 / 1 000 / 2 400 ml) je odsouhlaseno Janem 2026-12-06.

## Otevřené body pro Jana (M04)

1. Výchozí whitelist laně jako celý druh `jelen_evropsky` (včetně samce) — v testovacích datech druh, ne pohlaví.
2. Výchozí seznamy skřeta v docs chybí — v testovacích datech prázdné.
3. Vzorec nebezpečnosti skupiny a rádiusy soudržnosti patří do M09 / systému světa — v M04 se neimplementují.

## Mimo rozsah M04 (záměrně)

Systém světa (mřížka, sdílený poplach skupiny kromě přijetí `AddSuspicion`), vítr/světlo v1, bezpečná vzdálenost útěku a vzdání honu (M06), grafika výseče, genetika `vnimani`, event bus `PerceivedEvent`, váhy zájmu z potřeb (M06).

Testy: `dotnet run -c Release --project cs/Willage.Organism.Tests`. Referenční tvory v `ReferenceCreatures.cs` (pracovní data včetně profilů vnímání a rychlostí pěti tvorů).

## M07 — `preference` a `rozvrh` (preference, návyky a denní rytmus)

| Typ | Role |
| --- | --- |
| `IPreference` / `PreferenceModule` | vrstvy druh / genetika / zkušenost, návyky, domovské místo; kadence na událost |
| `SpeciesPreferences`, `GeneticPreferences` (prázdný slot), `AcquiredPreferences` | definice / genetika / instance preferencí |
| `PreferenceEntry`, `PreferenceContext`, `PreferenceDomainCatalog`, `PreferenceSource` | společná položka preference, kontext (část dne, pásmo hladu), katalog domén |
| `ShelterPreference`, `SleepPreferences`, `EliminationPreferences`, `HomeSite` | úkryt, spánek, vyměšování, domovské místo jedince nebo skupiny |
| `HabitState`, `HabitEntry`, `HabitCatalog` | návyky oddělené od preferencí; vznikají opakováním |
| `FoodCandidate`, `FoodKind`, `FoodKnowledge`, `FoodAcceptance` | posouzení jídla: biologie má přednost před chutí |
| `IRozvrh` / `RozvrhModule` | denní rytmus, okna bdělosti, pravidla spánku; kadence pomalá (10 herních minut) |
| `SpeciesSchedule`, `ActivityPeriod`, `CircadianProfile`, `CircadianWindow`, `DayPart` | definice rozvrhu druhu, hrubý rytmus, okna bdělosti, části dne |

`preference` (slot) a `rozvrh` (ano) jsou dva moduly; `ActivityPeriod` je v `SpeciesSchedule` (`rozvrh.definice`), i když ho tabulka v docs M07 uvádí u definice druhu — **rozhodnutí v kódu**. Čas dne dodává simulace přes `RozvrhModule.Update(tick, gameHour)`; modul si ho nevymýšlí. `OrganismDefinition.Load` má volitelné `preferences` a `schedule` a hlídá soulad dat a deklarací; `OrganismFacade.Compose` hlídá, že `preference` i `rozvrh` používají tentýž objekt `IPotreby` (a `preference` i `IVyziva`) jako moduly v sadě.

**Rozhodování preference jen čte** (R-2026-12-05-10): `RozhodovaniModule` má volitelné `IPreference` a `IRozvrh`. S preferencemi se hodnota cíle násobí `GetActivityWeight` (1 = neutrální); mimo okno bdělosti se hodnota činnosti násobí `InactiveValueFactor`, ale ne u reakce na hrozbu, u činnosti s potřebou únavy a u činnosti druhu `Rest` (spánek a odpočinek v okně odpočinku jsou naopak žádoucí). Bez obou modulů se skóre nemění.

**Pravidla odložená z M03** (docs M03, odsouhlaseno Janem; R-2026-12-06-10 bod 5) jsou implementovaná v `rozvrh`: „spát jednou denně, je-li aspoň unavená, dvakrát“ (`CanSleep` / `RegisterSleep`, stupeň únavy z `IPotreby`) a „po 24 hodinách bez spánku se nicnedělání počítá jako procházka“ (`GetIdleActivityKind`).

### Pracovní hodnoty – nerozhodnuto Janem (M07)

1. Rozdělení závislostí: `preference` volitelně `potreby`, `vyziva`, `pamet`; `rozvrh` volitelně `potreby` (docs M07: „M3 (jídlo), M8 (získané)“ bez rozdělení).
2. Kadence: `preference` na událost, `rozvrh` pomalá úroveň (10 herních minut).
3. Výchozí okna bdělosti `CircadianProfile.ForPeriod`: denní 6–20, noční 20–6, soumračný 4–8 a 18–22, celodenní 0–24 (docs: „Čísla oken doplnit“).
4. Hranice částí dne `DayPart`: noc 20–4, svítání 4–6, den 6–18, soumrak 18–20.
5. `InactiveValueFactor` = 0,5 (násobič hodnoty činnosti mimo bdělost).
6. `ToxicityLimit` = 0 — jídlo s toxicitou nad limitem se nebere, i když je oblíbené (`Jed*` je v M03 mimo rozsah).
7. `HungerOverridesPreferenceUrgency` = 0,9 — od této naléhavosti hladu se záporná chuť zvedne na 0 a dříve odmítnuté jídlo se přijme.
8. `UnknownFoodScore` = 0 — neznámé jídlo je neutrální (`Neophobia` / `Neophilia` v docs chybí).
9. `HabitRepetitionsForFullStrength` = 5 — po pěti opakováních má návyk plnou sílu (`RoutineStrictness` v docs chybí).
10. Váha činnosti pro rozhodování: 1 + efektivní hodnota / 100, ořezaná na 0–2 (`ActivityWeightPerPoint` = 0,01).
11. `FoodKind.Other` zatím nepřijme žádný druh; bez modulu `vyziva` se strava druhu nekontroluje a bez `potreby` hlad nepřebíjí chuť.
12. Definice herního dne pro pravidla spánku = 24 herních hodin od absolutní herní hodiny; „nicnedělání“ = `ActivityKind.Rest` bez spánku (po 24 h bez spánku `Walk`). Čísla 1 / 2 / 24 h jsou z docs M03 odsouhlasená, definice dne a nicnedělání ne.

### Otevřené body M07

1. Čísla vah a příklady preferencí pro vlka a jelena; okna bdělosti pro denní / noční / soumračný druh (otevřené otázky v docs M07) — v kódu jsou jen pracovní hodnoty výše.
2. `Cathemeral` vs Resources `Aktivita` — v Resources zatím není.
3. Chybějící parametry z docs: `SeasonalActivityShift`, `MoonLightSensitivity`, `ComfortPreference`, `Neophobia` / `Neophilia`, `AversionLearning`, `RoutineStrictness` — neimplementováno; kontext preference proto zná jen část dne a pásmo hladu, ne sezónu.
4. `ShelterPreference`, `SleepPreferences`, `EliminationPreferences` a `HomeSite` jsou zatím data — nikdo je nečte (M06, M09 a systém světa).
5. Genetika `preference` je prázdný slot; dědičnost je odložená.
6. Ukládání a načítání (`AcquiredPreferences`, `HabitState`, `HomeSite`, stav rozvrhu) přes JSON / `IEntityStore` — mimo tuto verzi.
7. Zda `rozvrh` nesloučit s `preference` a zda preference není součást M06 (otevřené otázky v docs M07).
8. `Sleep` ≠ `Rest`: deficit spánku řeší M03, `rozvrh` jen hlídá limit spánků za den a pravidlo nicnedělání.

## M08 — `pamet` (paměť)

| Typ | Role |
| --- | --- |
| `IMemory` / `MemoryModule` | krátkodobá a dlouhodobá paměť, zapomínání, naučené reakce a získané změny rysů; kadence pomalá (10 herních minut) |
| `SpeciesMemory` | definice druhu: kapacity, sazby zapomínání, násobič silného zážitku, práh zapomenutí, síla pro vstup do dlouhodobé paměti |
| `GeneticMemory` | korekce kapacity (docs M08: návrh čekající na potvrzení); výchozí prázdný slot |
| `MemoryRecord` | záznam vzpomínky: druh, předmět, původce, vazba na emoci a konflikt, poloha, tik, síla 0–100, příznak silného zážitku |
| `MemoryKindCatalog` | katalog druhů vzpomínek (data, ne enum): místa (voda, potrava, nebezpečí, úkryt), útok, spojenec, zranění |
| `LearnedResponse` | podnět → preferovaná aktivita, síla 0–1 podle počtu opakování |
| `AcquiredTraitDelta` | získaná změna osobnostního rysu (jen evidence; součet a ořez na rozsah rysu dělá psychika M10) |
| `MemoryRules` | efektivní kapacita (druh + genetika + bonus inteligence) a úbytek síly záznamu |

**Rozhodnuté Janem (t1299u):** krátkodobá a dlouhodobá paměť, kapacita z druhu upravená inteligencí, silné zážitky (strach, zranění) mizí pomalu, jako první paměť míst (voda, potrava, nebezpečí, úkryt). Závislosti: povinně `atributy` (úprava kapacity inteligencí), volitelně `vnimani`, `socialni_vazby`, `emoce_nalada` — modul M09 v kódu není a modul M10 (psychika) paměť nečte; modul je v první verzi nečte. `OrganismDefinition.Load` má volitelné `memory`; deklarace bez dat druhu projde (jako u M06) a chybu dá až `Compose`. `OrganismFacade.Compose` hlídá, že `pamet` používá tentýž objekt `IAttributes` jako modul atributy. Vlastněné klíče: `memory_short_term`, `memory_long_term`, `learned_responses`, `acquired_trait_deltas`, `memory_last_update_tick`.

### Pracovní hodnoty – nerozhodnuto Janem (M08)

1. Rozdělení závislostí: povinné `atributy`, volitelné `vnimani`, `socialni_vazby`, `emoce_nalada` (docs M08: „M4, M9, M10“ bez rozdělení).
2. Kadence: pomalá úroveň (10 herních minut) — zapomínání je v seznamu pomalé úrovně (Jan, t1321u), ale docs M08 ji neuvádějí.
3. Kapacity: krátkodobá 8 záznamů (návrh v docs), dlouhodobá 24 záznamů (docs číslo neuvádějí).
4. Sazby zapomínání: krátkodobá 20 bodů síly za herní hodinu, dlouhodobá 2 body za herní hodinu.
5. Násobič úbytku u silného zážitku 0,25; práh zapomenutí 5; síla pro přímý vstup do dlouhodobé paměti 80.
6. Vzorec kapacity: kapacita druhu + korekce genetiky + `CapacityPerIntelligenceBonusPoint` (1) × bonus inteligence z tabulky atributů, nejméně 1 záznam.
7. Tvar úložiště: krátkodobá paměť je buffer pevné kapacity (přetečení vyhodí nejstarší), dlouhodobá má pevnou kapacitu a přetečení vyhodí nejslabší záznam (při shodě nejstarší). Kruhový buffer z návrhu docs je v tomto tvaru jen obsahově, ne jako pole.
8. Pravidlo přesunu do dlouhodobé paměti: opakování stejného klíče (druh, předmět, původce) záznam posílí o `RepetitionStrengthBonus` (10) a přesune; nový záznam nad `LongTermPromotionStrength` jde rovnou tam.
9. Síla vzpomínky 0–100 (stejná škála jako podezření v M04); `LearnedResponse` má sílu 0–1.
10. `RepetitionsForFullStrength` = 5 opakování pro plnou sílu naučené reakce; jiná aktivita pro tentýž podnět reakci nahradí (počet opakování od 1).
11. Rozsah `AcquiredTraitDelta` −100…+100; modul změny jen sčítá (`GetTraitDelta`), neořezává je na rozsah rysu.
12. Čas zapomínání se počítá z tiků (`ModuleCadence.TicksPerGameHour` = 600); `MemoryRecord.Tick` je čas události zadaný volajícím a nemusí být rovný tiku zápisu.
13. Katalog `MemoryKindCatalog`: startovní sada `place_water`, `place_food`, `place_danger`, `place_shelter`, `attack`, `ally`, `injury`; katalog je otevřený (libovolné `snake_case` id).
14. Genetika `GeneticMemory.CapacityBonus` — docs M08 ji uvádějí jako návrh čekající na potvrzení.

### Otevřené body M08

1. Kapacita, tvar úložiště (kruhový buffer vs volný seznam), sazby a práh zapomínání — v docs otevřené otázky; v kódu jsou jen pracovní hodnoty výše.
2. Posun jedince mezi whitelist / blacklist přes paměť a náklonnost (docs M08 „Doplnit“) — neimplementováno; modul `vnimani` jen jako volitelná závislost.
3. `AcquiredTraitDelta` uložené v paměti nikdo nečte: modul psychiky (M10) už v kódu je a počítá `Effective = clamp(Innate + Acquired)` (Jan, t1299u) z vlastního seznamu změn, ale změny z `pamet` do něj automaticky nepřebírá.
4. `LearnedResponse` zatím nikdo nečte (rozhodování M06 ani činnosti na paměť nesahají); zda `LearnedResponse` v první verzi vůbec má být, je otevřená otázka docs.
5. Chybějící parametry z docs M08: `SpatialMemory` (mimo paměť míst), `IndividualRecognition`, `TraumaMemory`, `LearningRate` / `Teachability`, `SocialLearning` — neimplementováno.
6. Ukládání a načítání paměti přes JSON / `IEntityStore` — mimo tuto verzi.
7. Zda mládě dědí `LearnedResponse` (docs: ne, default jen genetika) — v kódu se nedědí nic, genetika je prázdný slot.
8. Vazba vzpomínky na emoci a konflikt je jen id (`EmotionId`, `ConflictId`); modul M09 v kódu není a modul M10 emoce z paměti nečte.

## M10 — `povaha_rysy`, `emoce_nalada`, `presvedceni` (psychika)

| Typ | Role |
| --- | --- |
| `IPersonality` / `PersonalityModule` | modul `povaha_rysy`: rysy osobnosti; `GetInnate` / `GetAcquired` / `GetEffective`; kadence pomalá (10 herních minut) |
| `SpeciesPersonality` | definice druhu: výchozí skóre rysů 0–100 a hrubý štítek temperamentu |
| `PersonalityGenes` | korekce vrozeného skóre rysu (návrh z docs M10; jinak prázdný slot) |
| `PersonalityTraitCatalog` | katalog rysů (data): `sociability`, `aggression`, `curiosity`, `courage`, `fearfulness`, `patience`, `activity`, `adaptability`, `intelligence`, `empathy`, `dominance`, `loyalty` |
| `IEmotions` / `EmotionsModule` | modul `emoce_nalada`: emoce z událostí, faktory nálady, cílová nálada, stav nálady a stres; kadence ~1 s |
| `SpeciesEmotions` | definice druhu: profil emocí (kategorie), profily faktorů (váha, citlivost), sazby úbytku a přibližování |
| `EmotionalState` | emoce: kategorie, volitelně id z katalogu, síla 0–100, trvání v herních hodinách, spouštěč, původce |
| `MoodFactorInstance` / `MoodFactorProfile` | vliv faktoru −100…+100 + trend; váha a citlivost z profilu druhu |
| `MoodRules` | `M_target = Σ(F·W·S) / Σ(W·S)`, `M_{t+Δt} = M_t + (M_target − M_t)·(1 − e^{−k·Δt})`, cílový stres, dopočítaný `MoodType` |
| `EmotionCatalog` / `MoodFactorCatalog` | katalogy (data, otevřené): doplňkové emoce a faktory nálady |
| `IConviction` / `ConvictionModule` | modul `presvedceni`: přesvědčení −100…+100 a dopočítané pásmo; kadence jen na událost |
| `SpeciesConviction` | definice druhu: výchozí přesvědčení (zvěř 0) a příznak, zda druh přesvědčení zapojuje |

**Rozhodnuté Janem:** rys = vrozená část (genetika) + získaná část (zážitky), omezená na rozsah rysu; vzorec `Effective = clamp(Innate + Acquired)` (t1299u / R-2026-12-05-17). Emoce (strach), náladu (stres) a rysy (bázlivost) vlastní jen psychika (t1319u); potřeba `Bezpeci` z emoce jen roste v M03. Pásma `ConvictionBand` jsou z docs M10 (hranice Spolecne Tvor, t1216); u zvěře je výchozí `Conviction` 0. Osm kategorií `EmotionCategory`, devět štítků `MoodType` (dopočítaných) a vzorec nálady jsou z docs M10. `AcquiredTraitDelta` se přebírá z modulu `pamet` (M08) — nic se neduplikuje. `OrganismDefinition.Load` má volitelné `personality`, `emotions`, `conviction`; deklarace bez dat druhu projde (jako u M06 a M08) a chybu dá až `Compose`. `Compose` hlídá, že modul jedince používá tentýž objekt definice druhu. Vlastněné klíče: `personality_acquired`, `personality_temperament`, `emotion_states`, `mood_factors`, `mood_state`, `emotions_last_update_tick`, `conviction`.

### Pracovní hodnoty – nerozhodnuto Janem (M10)

1. Závislosti: docs M10 uvádějí „M4, M9; volitelně M3“. Modul `socialni_vazby` (M09) v kódu není, proto jsou všechny závislosti deklarované jako **volitelné** a modul je v první verzi nečte (stejně jako M08). Kdyby M4 a M9 byly povinné, entita s psychikou by se bez M09 nesestavila.
2. Kadence: `povaha_rysy` pomalá úroveň (10 herních minut), `emoce_nalada` ~1 s, `presvedceni` jen na událost. Docs M10 kadenci neuvádějí; emoce patří do úrovně ~1 s a nálada do pomalé úrovně (Jan, t1321u), ale modul má jednu kadenci.
3. Genetika `PersonalityGenes` (korekce vrozeného skóre rysu, rozsah −100…+100) — docs M10 ji uvádějí jako návrh čekající na potvrzení; jinak je genetika prázdný slot a vzorec dědičnosti odložen. Moduly `emoce_nalada` a `presvedceni` genetiku nemají (docs ji pro ně neuvádějí).
4. Časová jednotka modulu `emoce_nalada` je **herní hodina** (600 tiků): úbytek síly emoce, trvání emoce, konstanty `k` nálady a stresu.
5. Sazby: úbytek síly emoce 120 bodů za herní hodinu (výchozí), trvání ubývá 1:1 s časem; `k` nálady 0,5 / herní hodinu, `k` stresu 1,0 / herní hodinu.
6. Výpočet stresu: `cíl = max(0, −M_target) × 1,0 + síla strachu × 0,5`, ořez na 0–100. Docs M10 uvádějí `Stres` jako složku `MoodState`, ale ne jeho výpočet.
7. Prahy `MoodType`: stres ≥ 80 `Stressed`, ≥ 50 `Tense`; štěstí ≤ −60 `Depressed`, ≤ −25 `Sad`, ≤ −10 `Apathetic`, ≥ 60 `Excited`, ≥ 25 `Happy`, (0, 25) `Calm`, jinak `Neutral`. Pořadí: stres má přednost před štěstím.
8. Škála štěstí: `Happiness` −100…+100 (podle vzorce nálady z docs M10). Docs mají otevřenou otázku „sjednotit škálu `Stesti` 0–100 vs −100…100“; zvoleno −100…+100.
9. Sčítání emocí: stejná kategorie + stejné id emoce + stejný původce → síla se sčítá (ořez na 100), trvání se prodlužuje na maximum, spouštěč se přepíše posledním.
10. Katalog `EmotionCatalog` a zařazení do kategorií: `curiosity`→Surprise, `frustration`→Anger, `grief`→Sadness, `jealousy`→Anger, `gratitude`→Affection, `shame`→Sadness, `guilt`→Sadness. Docs M10 uvádějí jen příklady.
11. Startovní sada `MoodFactorCatalog` (34 faktorů v osmi kategoriích) vychází z výčtu u kategorií v docs M10; katalog je otevřený.
12. `SpeciesEmotions.Default`: všech osm kategorií emocí a všechny faktory katalogu s váhou 1 a citlivostí 1.
13. `SpeciesConviction.IsActive` (zda druh přesvědčení zapojuje) — otevřená otázka docs M10; výchozí `true`, neaktivní druh přesvědčení jen drží výchozí hodnotu a změna skončí výjimkou.
14. `Courage` (`Statecnost`) je v kódu rys `courage` (výsledný rys 0–100), ne samostatné pole instance.

### Otevřené body M10

1. Vazba `EventReactionProfile` → `MoodFactorCatalog` → nálada není implementována: události (`PredatorDetected` apod.) do psychiky předává volající systém přes `AddEmotion` / `SetMoodFactor`. Emoce tedy vznikají z událostí, ale bez automatického vyhodnocení (nebezpečí, osobnost, zkušenost, stádo, hlad).
2. Psychika nečte `vnimani` (M04), `socialni_vazby` (M09, v kódu není) ani `potreby` (M03): stres z hladu, vliv stáda a zkušenosti z paměti se nepočítají. Modul `potreby` naopak nečte strach z psychiky (potřeba `Bezpeci` z emoce jen roste — zatím ji nikdo nenapájí).
3. `AcquiredTraitDelta` z modulu `pamet` se do rysů automaticky nepřebírá: `povaha_rysy` drží vlastní seznam změn (`AddAcquired`). Sloučení obou zdrojů je otevřené.
4. Rysy neovlivňují emoce ani náladu (docs M10: „silnější vliv Personality na decay/amplifikaci“ je odložený).
5. `TraitFlags` (`Vlastnosti`), `Aptitudes` (`Vlohy`), `DexterityDerived` (`Zrucnost`), `OptionalAffects` (`Frustrace`, `Stud`) a `MentalHealthState` nejsou implementovány.
6. `MoodFactorInstance.Duration` není implementováno: faktor platí, dokud ho volající nezmění nebo neodstraní.
7. Nálada nemá Behavior Modifiers (`MoodEffects`): štítek `MoodType` je jen k dispozici čtecím systémům, sám nic neřídí (nálada nenařizuje útěk — to je `Action` v M06).
8. Chybějící parametry z docs M10: `Morale`, `StressThreshold` / `BreakdownType`, `Traits` s opozicí, `Mourning`, `Boredom` / `Stimulation`, `Addiction` / `Craving`, `Beliefs` / `Values`, `MoodMemory` / `Thoughts` — neimplementováno.
9. Ilustrace v docs M10 („jídlo +80, práce +65, únava −45, počasí +35, přátelé +75, nízký status −40 → orientačně M_target ≈ +38“) neodpovídá prostému průměru se stejnými váhami (+28,3). Kód počítá vzorec `Σ(F·W·S)/Σ(W·S)` přesně.
10. Ukládání a načítání psychiky přes JSON / `IEntityStore` — mimo tuto verzi.
11. `CHECKLIST.md` M10: pole definice / genetiky / instance nejsou Janem odsouhlasená, takže celý modul stojí na návrzích z docs M10 a na pracovních hodnotách výše.



