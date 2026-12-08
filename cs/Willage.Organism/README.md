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
