# Willage.Organism

Obecný model organismu skládaný z modulů (net9.0, bez Godotu, bez NuGet). Rozhodnutí: [docs/Resources/Organismus/](../../docs/Resources/Organismus/Organismus.md).

## Stav: M01–M03 (identita, anatomie, atributy, potřeby, výživa)

| Typ | Role |
| --- | --- |
| `IOrganismModule` | kontrakt modulu: `Id`, závislosti, `OwnedValues`, `Cadence` |
| `OrganismDefinition` | druh + volitelné `SpeciesNeeds` / `SpeciesNutrition`; `Load` / `Compose` hlídají shodu |
| M01 `identita` | povinný |
| M02 `anatomie` | volitelný |
| M02 `atributy` | povinný; volitelné `SpeciesAttributes.Endurance` (vytrvalost druhu 1–32, jinak odolnost jedince) |
| M03 `potreby` | volitelný; kadence 1 s; hlad, žízeň, body únavy, sprint, Safety, operace |
| M03 `vyziva` | volitelný; kadence událost; `Eat` / `Drink` mění stav přes `IPotreby` |
| `OrganismFacade.GetEffectiveAttributeBonus` | postih z `IPotreby`, pokud je v sadě (`int? fatiguePenalty`) |

Moduly M03: Id `potreby`, `vyziva`. `potreby` vyžaduje `identita` + `atributy`; `IPotreby.Attributes` musí být tentýž objekt jako `IAttributes`. Sazby hladu/žízně: `100 / (referenční hodiny × násobek druhu)`; referenční hodiny zadává data druhu (`ReferenceNeedRates`), ne konstanty v kódu.

Spánek: `FullSleepBaseHours` (8) ± polovina bonusu odolnosti; účinek odečte **vytrvalost** bodů. Odpočinek: `RestEffectFactor` (0,5).

### Rozhodnutí v kódu (M03 implementace)

- **Čítače Critical:** hodiny v pásmu > 90 se přičítají jen od okamžiku překročení 90 v daném kroku (`(90 − stará hodnota) / sazba` před zbytkem); determinismus jeden velký `Update` = mnoho malých.
- **Stupeň `Collapsed`:** pouze součet běžných a stínových bodů únavy; omdlení/umírání (M12) zde není.
- **Vlastněné klíče:** `activity_kind`, `is_night` a `shadow_fatigue_points` se drží v modulu jako rozhodnutí implementace (docs je neuvádějí jako OwnedValues); simulace je čte při `Update`.
- **Sprint:** zásobník a vyčerpání běží v **reálných sekundách** (tik 10 Hz), ne v herních hodinách; po skončení sprintu uprostřed kroku simulace pokračuje hromadnou větví včetně stínové únavy.
- **`GetDailyGrowthAtAverageActivity`:** 24 × (`Base*Rate` + `Activity*Rate`) pro průměrnou aktivitu A = 1.

## Otevřené / rozhodnutí v kódu

1. `Endurance` v M02 `SpeciesAttributes` (1–32).
2. Rozdělení `Base*Rate` / `Activity*Rate` hladu a žízně: activity = 0 do rozhodnutí Jana.
3. `waterFraction` u `Eat` — rozhodnutí v kódu (docs nemají Id pole).
4. Stínová únava: po směně (100 tiků) bez poklusu/běhu/sprintu/psychické práce zbude čtvrtina stínových bodů jako obyčejná únava (zbytek zmizí); další směna klidu už nečtvrtí, dokud nepřibydou nové stínové body. Odpočinek/spánek nejdřív ubírá stínové body.
5. Sazba psychické práce v produkčních datech není (rozsah 1–3 v docs).
6. `DailyWaterNeedMl` laně/zajíce v `ReferenceCreatures` (návrh 12000 / 1000 ml dle docs 6bbcca5 na větvi `organismus-m03-docs`) — testovací návrh čekající na Jana.
7. Odložené do M06/M07: limit spánků za den; po 24 h bez spánku „nicnedělání“ = procházka.
8. Safety / SocialContact automatické sazby v datech null — jen operace.

Testy: `dotnet run -c Release --project cs/Willage.Organism.Tests`. Referenční tvory v `ReferenceCreatures.cs` (pracovní data).