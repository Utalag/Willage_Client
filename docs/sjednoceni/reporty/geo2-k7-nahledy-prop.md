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

## Výsledky (box, 28. 11. 2026, 8 vláken, box hlučný – cizí `grep` 100 % jádra)

### N1 Náhled M3 přes svět – hypotéza potvrzena, bitově stejné
`TvorbaUtvaru.UtvarBunky(druh, gi, gj)` (jediný zásah do GEO1, jen čtení; s `UtvaryKlicGd` stará cesta) + líná dlaždice 64 → 128 m:

| mapa `MaterialPovrchu` | před | `UtvarBunky`, dlaždice 64 m | + dlaždice 128 m | 256 m (nepoužito) | otisk (všude stejný) |
|---|---|---|---|---|---|
| seed 49, 64 × 64 | 5,96–6,40 s | 1,95 s | **1,39 s** | 1,27 s | `cebf2b201504fea8` |
| seed 7, 64 × 64 | 4,24–4,97 s | 0,94 s | **0,73 s** | 0,78 s | `83fc0deb7f9ff080` |
| seed 49, 256 × 256 | 7,03 s | 2,26 s | **2,10 s** | 1,87 s | `fd8ee833ef1f6eb0` |
| seed 7, 256 × 256 | 5,60 s | 1,41 s | **1,22 s** | 1,08 s | `99ceed03ad85232f` |

Seed 49 běží první (obsahuje JIT a načtení dat). V testu G-6 náhled M3 64 × 64: 4,8–5,0 s → **0,83–1,03 s**.
Dlaždice 256 m jen o 5–10 % rychlejší, ale bodový dotaz staví 4× větší plochu a jedno vlákno blokuje víc ostatních → zvolena 128 m (= blok světa).
Kontrola: `--jen=GEO2K7` 0 různých (3 bloky × 524 288 buněk + 3 × 20 000 bodů), `--jen=GEO2` OK 228, otisky bloků `GEO2POMALY`
seed 7 (1664,1728) `5C19F4DDB9DCA6C0`, seed 100 (1024,1024) `2C11A041575263C3` beze změny; kontext bloku 1,15–1,19 → 1,06–1,09 s (−8 %).

### N2 Izolace náhledu M3 na GEO2
- `GeologieCs.SloupecRezim(x, y, RezimIzolace)`: GEO2 = filtr podle události (`SloupceGeo2.SloupecRezim`), GEO1 = `VyplnSloupecRezim` (beze změny).
  `NahledyModuluApi.Rez` už `GeoVrstvy` nepoužívá. Godot `PohledRezu` posílá jen číslo režimu – beze změny kódu.
- Test G-6 (32 sloupců řezu y = 1984): „jen útvary“ ≠ „vše“ 0 buněk, pevné buňky mimo útvary ≠ „jen vrstvy“ 0, buněk útvarů 90; GEO1 „jen vrstvy“ přes
  novou metodu = `VyplnSloupecRezim`. Řez 384 × 512: jen vrstvy 6–8 ms, vše 33–71 ms, jen útvary 786–951 ms (v něm se překročí práh 512 sloupců
  a sestaví se kontext bloku ~0,8 s – stejná cena jako u prvního hustého řezu).

### N3 Nástroje
- `cas`, `par` a `ParalelniSloupce` přes `GeologieCs.Sloupec`. GEO1 (`Puvodni`) beze změny: segmenty `99b4ca3f63f07a1d`, `0dc5e424a936b4f1`,
  `4391f413f91891ef`, `059d807ab04b7f00`; blok 14,14 1 = 4 vlákna `ddc93f9662db4fb8` (= `krok05-prop.md`).
  GEO2 (výchozí): blok 14,14 po 0,25 m 1 = 4 = 8 vláken `c4cfdf17ae0ad931` (16,2 / 4,0 / 2,1 s; GEO1 12,8 / 3,5 s).
- Test pořadí dotazů v `TestyKrok05` jde přes `Sloupec` (GEO2: 1024 sloupců, přes práh – míchá líný kontext a kontext bloku, výsledek stejný).

### Celá sada
**OK 753, chyb 0** (nový test G-6), 2 min 10 s (dřív 2 min 52 s). Otisky vody a V8 beze změny.

### Zbývající závislosti na GEO1 (zkušební build bez GEO1, necommitováno, worktree smazán): 20 chyb ve 14 souborech (dřív 25 v 16)
- Produkce a API: **žádné** (`NahledyModuluApi` vyřešen). `ParalelniSloupce`, `cas`, `par` už GEO1 nepotřebují.
- Nástroje: `OtiskKrok3` (otisk „krok 3“ v `eroze`/`klima otisky`/`otisk`).
- Testy: `TestyKrok05` a `TestyG1` (segmenty GDScriptu přes `Puvodni`), `TestyG6` (GEO1 větev izolace), GEO2 `K1b`, `K2`, `K3`, `K4` (srovnání se starou cestou),
  `TestyGeo2Pokryti`, V8 (`TestyGeo2V8`, `V8Blok`, `V8Ladeni`, `V8Pricina`, `V8Zdroje`).

### Návrhy k rozhodnutí (Jan) – nic z toho není provedeno
1. `OtiskKrok3`: (a) nechat jako historický otisk GEO1 do smazání a smazat s ním; nebo (b) nahradit otiskem GEO2 stejné oblasti po 0,25 m přes `GeologieCs.Sloupec`
   (nová hodnota, krok z 1 m GEO2 nemá). Doporučuji (b) – otisk pak hlídá geologii, kterou svět opravdu používá.
2. V8 (srovnání GEO2 × GEO1): výsledky jsou zapsané v PROP (`geo2-v8-prop.md`, `geo2-pomer-prop.md`); při smazání GEO1 nástroj odstranit, regresní testy V8, které
   GEO1 nepotřebují (sopka raster = Bod, SkarnJine), přesunout mezi testy GEO2 bez srovnání. Doporučuji.
3. Parita s GDScriptem (`TestyKrok05`/`TestyG1` segmenty, `Krok5()`/`Krok06()`, `Puvodni`): C# GEO1 je port GDScriptu; po smazání ztrácí smysl. Návrh: hashe
   nechat v dokumentaci jako historii, testy smazat s GEO1, `Puvodni()` přepnout na GEO2 (nové otisky `Krok5`/`Krok06` k odsouhlasení).
4. `TestyGeo2K1b`–`K4`, `TestyGeo2Pokryti`: srovnání se starou cestou smazat, části bez GEO1 nechat.

### Další kroky
1. Jan: Godot testy na PC (`JadroTest`, `NahledyTest`, `NahledyM4M6Test` – otisky vody; `PohledRezu` izolace vizuálně).
2. Rozhodnout body 1–4; potom samostatná větev se smazáním GEO1 a tag `geo1-final`.
