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
Stav: C1–C6 hotovo na větvi `geo2-bez-geo1` (z `geo2-k7-nahledy`), `main` nedotčen, tag `geo1-final` **nevytvořen**.

### Testy
- Celá sada: **OK 747, chyb 0** (~2,5 min). `--jen=GEO2`: OK 224, chyb 0 (dříve 228 před smazáním srovnání V8/K1b–K4). Sestavení Testy, Api, Nastroje: 0 chyb, 0 varování.
- Negativní/nepříjemné: (1) po smazání `TvarE84` selhal jeden test v K3 (`oprava čočky přidá buňky čočky`) – počítal s cestou „před K3“, tedy s GEO1; srovnání smazáno podle rozhodnutí 4, V7 (determinismus vláken) a V6 (uzly plochy) zůstaly. (2) Godot testy (`JadroTest`, `NahledyTest`, `NahledyM4M6Test`, `PohledRezu`) na boxu neběží – čekají na PC.

### Co bylo smazáno
- `OtiskKrok3`: místo GEO1 čte GEO2 (`GeologieCs.Sloupec`, krok 0,25 m).
- `ParametrySveta.GeologieV2` (přepínač), schéma parametrů regenerováno: 202 parametrů.
- V8: `Testy/V8/*` (7 souborů), `TestyGeo2V8.cs`, příkazy `GEO2V8*`; regrese sopka a `SkarnJine` přesunuty do `TestyGeo2Regrese.cs`.
- Parita s GDScriptem (testy), hashe zůstávají v dokumentaci jako historie.
- Kód GEO1: `GeoVrstvy.Bod/VyplnSloupec/VyplnSloupecRezim/RezimSloupce`, `Utvary.MatFeats/HostOk/SkarnD/Karst/Granitoid`, `HostiteleUtvaru.JeHostitel`, starý `TvarE84` (zůstává `TvarSopky`), příznak `indexBloku` v `TovarnaE84` (index je jediná cesta).
- Testy: srovnávací části K1b, K2, K3 (`Blok`, „před K3“), K4, Pokrytí.
- Celkem proti `geo2-k7-nahledy` (614c561): zhruba −740 řádků (kód i testy) v 23 souborech plus smazané soubory V8 (viz `git diff --stat 614c561..`).
- Zůstává (používá GEO2): `VrstvySloupce.Hranice`, `SumHornin`, `MinceE82`, `NitroSopky`, `KatalogHornin`, `Utvary.Sdf/FeatMat`, `TvorbaUtvaru`, `HostiteleUtvaru.MineralOk`, `GeoVrstvy` jako kontejner.

### Nové otisky (k odsouhlasení Janem)
| Co | Staré (GEO1) | Nové (GEO2) |
|---|---|---|
| Krok 3 (blok, 0,25 m) | 9f32311e046f8b6a | e6075eef5a82c7b6 |
| Krok 3 s erozí | – | 5fd6d3a238a2a3eb |
| Krok 3 `Puvodni()` | – | b169f3ce54c08ef3 |
| Voda `Krok5()/Krok06()` | 7714d1a1d34e00ad (18 pramenů, beze změny) | 148b142f65daf9bd |
| Voda `Puvodni()` | – | 9a50a34c6725a349 |
| Segmenty `Puvodni()` | 059d807ab04b7f00, 4391f413f91891ef, … | 7889554e691c814b, d46a88e4239379fa, 10bedeb4337923b9 |
| Blok `par` | – | c4cfdf17ae0ad931 |
| `voda` opravy=false | – | 51ef60840336a995 |

### Návrh pro tag
`geo1-final` patří na **614c561** (poslední commit `geo2-k7-nahledy`, ještě s kódem GEO1). Tag čeká na Janův pokyn.
