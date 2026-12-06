# Willage.Organism

Obecný model organismu skládaný z modulů (net9.0, bez Godotu, bez NuGet). Rozhodnutí: [docs/Resources/Organismus/](../../docs/Resources/Organismus/Organismus.md).

## Stav: M01–M03, M05 (identita, anatomie, atributy, potřeby, výživa, pohyb)

| Typ | Role |
| --- | --- |
| `IOrganismModule` | kontrakt modulu: `Id`, závislosti, `OwnedValues`, `Cadence` |
| `OrganismDefinition` | druh + volitelné `SpeciesNeeds` / `SpeciesNutrition` / `SpeciesMovement`; `Load` / `Compose` hlídají shodu |
| M01 `identita` | povinný |
| M02 `anatomie` | volitelný |
| M02 `atributy` | povinný; volitelné `SpeciesAttributes.Endurance` (vytrvalost druhu 1–32, jinak odolnost jedince) |
| M03 `potreby` | volitelný; kadence 1 s; hlad, žízeň, body únavy, sprint, Safety, operace |
| M03 `vyziva` | volitelný; kadence událost; `Eat` / `Drink` mění stav přes `IPotreby` |
| M05 `pohyb` | volitelný u entit bez přesunu; u tvorů očekáván; kadence každý tik; poloha, směr (8 výsečí), způsob, cíl, krok po terénu |
| `OrganismFacade.GetEffectiveAttributeBonus` | postih z `IPotreby`, pokud je v sadě (`int? fatiguePenalty`) |

Moduly M03: Id `potreby`, `vyziva`. `potreby` vyžaduje `identita` + `atributy`; `IPotreby.Attributes` musí být tentýž objekt jako `IAttributes`. Sazby hladu/žízně: `100 / (referenční hodiny × násobek druhu)`; referenční hodiny zadává data druhu (`ReferenceNeedRates`), ne konstanty v kódu.

Spánek: `FullSleepBaseHours` (8) ± polovina bonusu odolnosti; účinek odečte **vytrvalost** bodů. Odpočinek: `RestEffectFactor` (0,5).

Modul M05: Id `pohyb`. Povinné závislosti `identita`, `anatomie`; volitelné `potreby`, `atributy`, `zdravi`, `inventar`. Bez `potreby` jsou povoleny všechny `AvailableModes` včetně sprintu bez zásobníku. S `potreby` se čte `FastestAllowedMovement`, `IsSprinting` a při sprintu volá existující `BeginSprint` / `EndSprint` — **`Step` nevolá `IPotreby.Update`**; přepočet potřeb (včetně zásobníku sprintu) řídí volající simulace, stejně jako u ostatních modulů s oddělenou kadencí. Ne volá `ReportActivity` (tu volá nastavovatel způsobu, typicky M06 nebo hráč). Rychlosti jsou v m/s v **reálné** sekundě; v intervalu Δ tiků modul provede Δ kroků po `1/10` s (ekvivalentně `rychlost × (Δ / 10)` m). `TimeScale` na pohyb neplatí. Terén jde argumentem `ITerrainSurface.IsPassable`; modul nehledá trasu ani neřeší kolize mezi tvory.

### Konvence `Heading8`

`North = 0` směřuje **+Z**; index roste po směru hodinových ručiček (pohled shora). `HeadingDegrees = index × 45`. Po každém kroku se směr přichytí na nejbližší výseč; při přesně polovičním úhlu (např. 112,5° mezi 90° a 135°) platí zaokrouhlení na sudou výseč (`MidpointRounding.ToEven`, tedy 112,5° → index 2).

### Rozhodnutí v kódu (M03 implementace)

- **Čítače Critical:** hodiny v pásmu > 90 se přičítají jen od okamžiku překročení 90 v daném kroku (`(90 − stará hodnota) / sazba` před zbytkem); determinismus jeden velký `Update` = mnoho malých.
- **Stupeň `Collapsed`:** pouze součet běžných a stínových bodů únavy; omdlení/umírání (M12) zde není.
- **Vlastněné klíče:** `activity_kind`, `is_night` a `shadow_fatigue_points` se drží v modulu jako rozhodnutí implementace (docs je neuvádějí jako OwnedValues); simulace je čte při `Update`.
- **Sprint:** zásobník a vyčerpání běží v **reálných sekundách** (tik 10 Hz), ne v herních hodinách; po skončení sprintu uprostřed kroku simulace pokračuje hromadnou větví včetně stínové únavy.
- **`GetDailyGrowthAtAverageActivity`:** 24 × (`Base*Rate` + `Activity*Rate`) pro průměrnou aktivitu A = 1.

### Rozhodnutí v kódu (M05 implementace)

1. **Sprint:** používá `IPotreby.BeginSprint` / `EndSprint`, ne nové API v M03.
2. **`ReportActivity`:** nevolá modul pohyb.
3. **Bez `potreby`:** všechny nabízené způsoby včetně sprintu.
4. **`SetMode` nad strop únavy:** snížení na nejrychlejší dovolený způsob.
5. **Cíl:** v1 je bod (X, Z); sledování živého cíle aktualizuje volající.
6. **`MovementGroup`:** stringový štítek bez vlivu na výpočet.
7. **Vlastněné klíče cíle:** `move_target_x` / `move_target_z` (logická dvojice pro `move_target` z docs).
8. **Grafika, vzdání honu, bezpečné vzdálenosti:** mimo rozsah M05 (M06 / Game Art).
9. **Plazení (Jan, 2026-12-06):** nejpomalejší způsob; rychlost = `SneakSpeedMS × CrawlSpeedMult` (násobič vůči plížení, ne chůzi). Referenční `CrawlSpeedMult` = 0,5 u pěti tvorů v testech. **Pracovní hodnota:** Jan chce později rychlosti odvozovat z pohyblivosti (základ druhu + 2 × bonus za sílu + bonus za obratnost); tabulku a návrh připraví Willage-source a napojí se jako další krok po merge M05.

### Tabulka rychlostí M05 (testovací data pěti tvorů, m/s)

| Druh | Sneak | Walk | Run | Sprint (×) | Trot (×) | Crawl (× Sneak) |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| laň `jelen_evropsky` | 0,6 | 1,4 | 6,0 | ×1,55 → 9,3 | ×2,2 → 3,1 | ×0,5 → **0,3** |
| zajíc `zajic_polni` | 0,5 | 0,8 | 8,4 | ×1,43 → 12,0 | ×2,25 → 1,8 | ×0,5 → **0,25** |
| vlk `vlk_obecny` | 0,6 | 1,4 | 6,5 | ×1,6 → 10,4 | ×1,7 → 2,4 | ×0,5 → **0,3** |
| člověk `clovek` | 0,6 | 1,4 | 2,7 | ×1,7 → 4,6 | ×1,45 → 2,0 | ×0,5 → **0,3** |
| skřet `skret` | 0,6 | 1,3 | 2,5 | ×1,7 → 4,3 | ×1,4 → 1,8 | ×0,5 → **0,3** |

## Otevřené / rozhodnutí v kódu

1. `Endurance` v M02 `SpeciesAttributes` (1–32).
2. Rozdělení `Base*Rate` / `Activity*Rate` hladu a žízně: activity = 0 do rozhodnutí Jana.
3. `waterFraction` u `Eat` — rozhodnutí v kódu (docs nemají Id pole).
4. Stínová únava: po směně (100 tiků) bez poklusu/běhu/sprintu/psychické práce zbude čtvrtina stínových bodů jako obyčejná únava (zbytek zmizí); další směna klidu už nečtvrtí, dokud nepřibydou nové stínové body. Odpočinek/spánek nejdřív ubírá stínové body.
5. Sazba psychické práce v produkčních datech není (rozsah 1–3 v docs).
6. Odložené do M06/M07: limit spánků za den; po 24 h bez spánku „nicnedělání“ = procházka.
7. Safety / SocialContact automatické sazby v datech null — jen operace.
8. M05: násobiče povrchu, svahu, počasí, nákladu a zranění později (výchozí 1,0); zákaz sprintu při velkém naložení až s `inventar` (M17).
9. M05: plavání, šplhání, skoky, `Mobility`, `Maneuvering` — mimo první verzi.

`DailyWaterNeedMl` laně, zajíce a vlka (12 000 / 1 000 / 2 400 ml) je odsouhlaseno Janem 2026-12-06.

Testy: `dotnet run -c Release --project cs/Willage.Organism.Tests`. Referenční tvory v `ReferenceCreatures.cs` (pracovní data včetně rychlostí M05).