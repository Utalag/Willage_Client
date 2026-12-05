# M20 Chov — `chov`

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`).

## Účel

Hospodářské vlastnosti zdomácnělého druhu: produkty zaživa (mléko, vlna, vejce), rozmnožování v zajetí, péče. Mají ho jen zdomácnělé druhy.

## Definice (druh) — `chov.definice`

`HusbandryProfile` (druh).

## Genetika (individuální korekce) — `chov.genetika`

Zatím prázdný slot — nic se nekoriguje.

## Instance (herní data jedince) — `chov.instance`

stav chovu.

## Rozhraní

Princip (odsouhlaseno 2026-12-05, Jan, t1303u; viz [Organismus.md](../Organismus.md)): modul má v C# vlastní rozhraní pro definici, genetiku, instanci a výpočet výsledných hodnot. Ostatní systémy s modulem pracují jen přes něj a přes fasádu entity, nikdy přímo s jeho daty.

Co modul nabízí ostatním (jen popis, bez kódu; **návrh, čeká na potvrzení**): produkty zaživa, stav chovu a péče (jen zdomácnělé druhy).

## Závislosti

M2, M3, M12 (a M19 — zdomácnění). **První:** ne.

## Odsouhlasená rozhodnutí

Z `Moduly_navrh.md`:

- **Odsouhlaseno 2026-12-05 (Jan, t1296u–t1297u):** M14 se dělí na tři moduly:
  - **M20 `chov`** — jen zdomácnělé druhy: produkty zaživa (mléko, vlna, vejce), rozmnožování v zajetí, péče. Hospodářská vlastnost druhu (ochočený vlk není chovný, ovce ano).

Z `TODODodo.md` (odškrtnuté položky):

- [x] `HusbandryProfile` ze Spolecne Chov — pole navržena

Z `Principy_ze_simulace.md` (ověřeno v simulaci, schváleno):


Z tabulky „Kde je Organismus širší“ (stav jádra simulace):

| Oblast v Organismu | Stav v jádru |
|---|---|
| `HusbandryProfile`, hospodářská zvířata | Mimo prototyp (t1253) |

## Návrhy čekající na potvrzení

Zatím žádné samostatné návrhy (viz „Chybějící parametry“ — také návrh, čeká na potvrzení).

## Chybějící parametry

**Návrh, čeká na potvrzení.** Parametry, které skutečný organismus potřebuje a které nejsou ani v Organismu, ani ve `Spolecne` (inspirace: biologie, etologie, DrD, RimWorld, Dwarf Fortress, Crusader Kings; názvy pracovní).

- `ProductionByCondition` (mléko / vlna podle výživy a zdraví) — nový; chov bez vazby na stav je statický.

## Otevřené otázky

- [ ] Vyplnit Husbandry u referenčních `prace` druhů (kůň, ovce, kur…)

## Podrobný model (přesunuto z Organismu.md)

Původní řádky `Organismus.md` @ `faaac03`: 1055–1076, 1078. Vlastnictví polí (`Owner`: Species / Genetics / Instance) je v tabulkách u každého pole.

### Chov — HusbandryProfile

Jen druhy se značkou `prace` (nebo po ochočení podmnožina). Zdroj: [Chov_PARAMETRY](../../Spolecne/Chov_PARAMETRY.md).

| Id | Typ | Jednotka | Význam |
| --- | --- | --- | --- |
| `FeedRefs` | List | — | `Krmivo` — odkazy na produkty / pastvu / vodu |
| `FeedConsumption` | Float / text | kg/den | `SpotrebaKrmiva` |
| `WaterNeedNote` | String? | — | `PotrebaVody` (litry až se sjednotí s Thirst) |
| `SpacePerHeadM2` | Float | m²/ks | `ProstorNaKusM2` |
| `HousingBuildingRef` | Reference? | — | `Ustajeni` → Budovy |
| `DaysToAdulthood` | Float | d | `DnyDoDospelosti` |
| `MilkYield` | Float? | | `ProdukceMleka` |
| `EggYield` | Float? | | `ProdukceVajec` |
| `WoolYield` | Float? | | `ProdukceVlny` |
| `MeatNote` | String? | — | `ProdukceMasa` (spíš porážka / Casti) |
| `ClimateNote` | String? | — | `Podnebi` / `Teplota` |
| `CareTasks` | List | — | `Pece` |
| `DiseaseHints` | List | — | `ZdraviNemoci` — bez mechaniky |

`BrezostDny` / `PocetMladat` žijí v `ReproductionRules` (nesdílet duplicitně, jen odkaz).
