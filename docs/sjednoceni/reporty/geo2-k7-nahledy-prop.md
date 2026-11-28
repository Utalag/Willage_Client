# PROP: náhled M3 přes celý svět rychleji, izolace náhledu na GEO2, zbylé závislosti na GEO1 (Jan t1079u)

Větev `geo2-k7-nahledy` (z `geo2-k7-voda`). GEO1 se **nemaže**, tag `geo1-final` se **nevytváří**, `main` beze změny.

## Výchozí stav (měření na boxu, `--jen=GEO2NAHLED`, 8 vláken, mapa `MaterialPovrchu` jako `NahledyModuluApi.Mapa`)
| seed | 64 × 64 | 256 × 256 | otisk 64 / 256 |
|---|---|---|---|
| 49 | 5,96–6,40 s | 7,03 s | `cebf2b201504fea8` / `fd8ee833ef1f6eb0` |
| 7 | 4,24–4,97 s | 5,60 s | `83fc0deb7f9ff080` / `99ceed03ad85232f` |

256 × 256 je skoro stejně drahé jako 64 × 64 → cenu nese pevná práce na dlaždici, ne počet bodů. Dočasná instrumentace (necommitnuta):
`IndexUtvaruE84.Sestav` 15 825× = **43,2 s CPU ze ~48 s** (seed 49), uvnitř 615 429 volání `TvorbaUtvaru.Features(cx, cy)` – na každou instanci
tělesa celé `Features` (všech 5 druhů v okolí, každý s `VyskaTvar` středu) jen proto, aby se z nich vybral jeden útvar.

## N1 Zrychlení náhledu (bitově stejné)
- Hypotéza: útvar buňky mřížky (druh, gi, gj) jde postavit přímo (`TvorbaUtvaru.Make` se stejným hashem a středem) – stejná čísla jako výběr z `Features`.
  Jediný zásah do GEO1: veřejná metoda jen ke čtení (jako dřív `Mrizka`). S `UtvaryKlicGd = true` (klíč GDScriptu, závislý na pořadí) zůstane stará cesta.
- Očekávání: `Sestav` ~20–30× levnější, náhled 64 × 64 pod 1 s; zrychlí i přípravu kontextu bloku (V8, voda).
- Případně větší dlaždice líného indexu (64 → 128/256 m), pokud zbude fixní cena.
- Kontrola: otisky map výše beze změny, `--jen=GEO2K7` (líný ≡ blok), `--jen=GEO2` (otisky GEO2), celá sada, V8 hodnoty beze změny.

## N2 Izolace náhledu M3 na GEO2 (filtr podle události)
- GEO1 režimy: „jen vrstvy“ = materiál vrstvy (bez útvarů, skarnu, nitra sopek), „jen útvary + nitro sopek“ = materiál útvaru/skarnu/sopky, jinak 0.
- Návrh GEO2: „jen vrstvy“ = stav po první události `zasobnik` (`ChronologieGeo2.BodPred(1, …)`); „jen útvary + nitro sopek“ = vzorek, jehož geometrický
  původ není `zasobnik` nebo prošel transformací (skarn), jinak 0. Vše = dnešní sloupec GEO2. Na GEO1 (`GeologieV2 = false`) beze změny.
- Godot `PohledRezu` posílá jen číslo režimu – UI se nemění.

## N3 Zbylé závislosti nástrojů na GEO1
- `Casy`, `Paralelne`, `ParalelniSloupce`: `g.Geo.VyplnSloupec(…, 0,25, 128)` → `g.Sloupec` (na GEO1 stejné bajty, na GEO2 GEO2). Test pořadí v `TestyKrok05` přes `Sloupec`.
- `OtiskKrok3`, V8, parita s GDScriptem: jen návrh (rozhodne Jan).

## Výsledky
(doplní se)
