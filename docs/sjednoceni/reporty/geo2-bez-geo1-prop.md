# PROP: smazání GEO1 (Jan t1080u: souhlas se všemi čtyřmi návrhy)

Větev `geo2-bez-geo1` (z `geo2-k7-nahledy`). Tag `geo1-final` se **nevytváří** (jen se zapíše, na který commit patří), `main` beze změny.

## Rozhodnutí Jana
1. `OtiskKrok3` nahradit otiskem GEO2 stejné oblasti (384 m, 2 m v XY) po 0,25 m přes `GeologieCs.Sloupec`.
2. V8 smazat s GEO1, výsledky zůstanou v dokumentech; regresní testy bez GEO1 (sopka, SkarnJine) přesunout mezi testy GEO2.
3. Testy parity s GDScriptem smazat, hashe nechat v dokumentaci jako historii, `Puvodni()` přepnout na GEO2 – **nové otisky Krok5/Krok06 k odsouhlasení Janem**.
4. Srovnávací části `TestyGeo2K1b`–`K4` a `TestyGeo2Pokryti` smazat, zbytek nechat.

## Plán (malé commity, po každém build a příslušné testy)
- C1 PROP.
- C2 `OtiskKrok3` → GEO2; nová hodnota „krok 3“ do dokumentu.
- C3 `Puvodni()` → GEO2 (přepínač `GeologieV2` odstranit z parametrů, schématu, klíče M3), nové otisky `Krok5`/`Krok06`/segmenty, testy G1/G3/G6/G7/krok 5/6 upravit (staré hodnoty archivovat zde).
- C4 V8: odstranit `V8/*`, `TestyGeo2V8` (srovnání), `GEO2V8*`; regresní testy sopka a SkarnJine přepsat bez GEO1 (do `TestyGeo2Regrese`).
- C5 K1b–K4, Pokryti, Pomaly: srovnávací části pryč, zbytek ponechat (co jde bez GEO1).
- C6 Smazání kódu GEO1: `GeoVrstvy.Bod/VyplnSloupec/VyplnSloupecRezim/RezimSloupce`, `Utvary.MatFeats/HostOk/SkarnD`, `HostiteleUtvaru.JeHostitel`,
  `ParalelniSloupce` (zůstává přes `Sloupec`), větve GEO1 v `GeologieCs`/`SloupceGeo2`, `TvarE84` bez indexu, `TovarnaE84(indexBloku:false)`; zůstává, co GEO2 používá
  (`VrstvySloupce.Hranice`, `SumHornin`, `MinceE82`, `NitroSopky`, `Utvary.Sdf/FeatMat`, `TvorbaUtvaru`, `HostiteleUtvaru.MineralOk`).
- C7 Výsledky, soupis smazaného, návrh commitu pro tag.

## Kritéria
Celá sada projde; otisky GEO2 (`--jen=GEO2` hodnoty, otisky vody `3abcfd77033fac85` / `c1edae4660ab7e4d`, mapa, klima) beze změny; jediné nové otisky: krok 3, `Krok5`, `Krok06`, segmenty `Puvodni`.

## Výsledky
(doplní se)
