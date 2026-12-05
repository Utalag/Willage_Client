# M13 Rozmnožování a dědičnost — `rozmnozovani`

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`).

## Účel

Páření, březost, péče o mláďata; vzorec dědičnosti genetiky.

## Definice (druh) — `rozmnozovani.definice`

`ReproductionRules`.

## Genetika (individuální korekce) — `rozmnozovani.genetika`

Zatím prázdný slot (vzorec dědičnosti je odložen). Navržená korekce, čeká na potvrzení: vrozená plodnost.

## Instance (herní data jedince) — `rozmnozovani.instance`

`ReproductionState`, partner, péče.

## Rozhraní

Princip (odsouhlaseno 2026-12-05, Jan, t1303u; viz [Organismus.md](../Organismus.md)): modul má v C# vlastní rozhraní pro definici, genetiku, instanci a výpočet výsledných hodnot. Ostatní systémy s modulem pracují jen přes něj a přes fasádu entity, nikdy přímo s jeho daty.

Co modul nabízí ostatním (jen popis, bez kódu; **návrh, čeká na potvrzení**): plodnost a stav rozmnožování, partner, vznik potomka a předání genetiky.

## Závislosti

M1, M9, M12. **První:** ne.

## Odsouhlasená rozhodnutí

Z `Principy_ze_simulace.md` (ověřeno v simulaci, schváleno):


Z tabulky „Kde je Organismus širší“ (stav jádra simulace):

| Oblast v Organismu | Stav v jádru |
|---|---|
| Paměť, vztahy, nálada, emoce, osobnost, konflikty, reprodukce, genetika | Připravují se kroky `sim-pamet`, `sim-vsimavost`, `sim-stadovost`; zbytek později |

## Návrhy čekající na potvrzení

Zatím žádné samostatné návrhy (viz „Chybějící parametry“ — také návrh, čeká na potvrzení).

## Chybějící parametry

**Návrh, čeká na potvrzení.** Parametry, které skutečný organismus potřebuje a které nejsou ani v Organismu, ani ve `Spolecne` (inspirace: biologie, etologie, DrD, RimWorld, Dwarf Fortress, Crusader Kings; názvy pracovní).

- `FertilityByAge`, `FertilityState` — nový; plodnost mimo `BrezostDny` a `PocetMladat`.
- `BreedingSeasonWindow` (říje, sezóna) — nový; u zvěře rozhoduje, kdy se páří.
- `MateChoiceCriteria` (síla, zdraví, postavení, vzhled) — nový; kdo koho vybere.
- `Lactation` / `ParentalInvestment` a `WeaningAge` — nový; mládě závisí na rodiči, mléko stojí energii.
- `MutationRate` / `HeritabilityByTrait` — nový; vzorec dědičnosti potřebuje rozsah a míru dědivosti.
- `LitterSurvivalRate` — nový; vazba na populaci.
- `Pregnancy` stav (stádium, zátěž, úbytek výkonu) — nový; březost mění pohyb, hlad a boj.

## Otevřené otázky

- vzorec dědičnosti (zatím odloženo); říje / sezóna.
- [ ] Kdo smí být partner (pohlaví, druh, příbuznost)
- [ ] Říje / sezóna
- [ ] Rodičovská péče: Need vs stav vs aktivita
- [ ] Sladit `BrezostDny` / `PocetMladat` s `Zivocichove`

## Podrobný model (přesunuto z Organismu.md)

Původní řádky `Organismus.md` @ `faaac03`: 899–929, 931, 1429–1436. Vlastnictví polí (`Owner`: Species / Genetics / Instance) je v tabulkách u každého pole.

### Reprodukce — datový model

Stav: **kostra**. Biologické stavy sem. Sociální párování je vztah `Mate` v [Social](../M09_socialni_vazby/M09_socialni_vazby.md#social--datový-model). Potřeba reprodukce je Need v [Needs](../M03_potreby_vyziva/M03_potreby_vyziva.md#needs--datový-model).

Biologická reprodukce (páření, březost, porod) je zde. Hospodářský provoz (`HusbandryProfile`) je **oddělený objekt** na druhu se značkou `prace` — data z [Chov](../../Spolecne/Chov_PARAMETRY.md).

### Objekty

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `ReproductionRules` | Species | `ReproductionType`, `ReproductionMode`, `BrezostDny` / `InkubaceDny`, `PocetMladat` min/max, věk dospělosti |
| `ReproductionState` | Instance | `IsPregnant` nebo sezení, den cyklu, `PartnerId?`, péče o potomky |
| `HusbandryProfile` | Species (`prace`) | krmivo, spotřeba, ustájení, produkce — viz [Chov](../M20_chov/M20_chov.md#chov--husbandryprofile) |

### Enum vs katalog

| | |
| --- | --- |
| Enum | `ReproductionType` (Sexual, Asexual), `ReproductionMode` (Oviparous, Viviparous, Ovoviviparous) |
| Číslo | `BrezostDny`, `PocetMladat` min/max, `AgeDays` prahy fází |
| Katalog | ne (druhové odchylky jsou čísla na `OrganismDefinition`) |

`LifeStage` potomka začíná `Embryo` / `Newborn` podle módu — prahy v [Identita](../M01_identita/M01_identita.md#identita-a-herní-skupiny).

### Doplnit

- Kdo může být `PartnerId` (pohlaví, druh, příbuznost)
- Rodičovská péče jako Need vs. stav
- Sezónnost říje
- Mapování na `BrezostDny` / `PocetMladat` v `Zivocichove`

#### ReproductionType

`Sexual`, `Asexual`.

#### ReproductionMode

`Oviparous` (vejcorodí), `Viviparous` (živorodí), `Ovoviviparous`.
