# PROP: voda a M3 na GEO2 (běhy sloupce), otisky GEO1 → GEO2, příprava smazání GEO1 (krok 3 ze schválených tří, Jan 1075u)

Větev `geo2-k7-voda` (z `geo2-pomer`). GEO1 se **nemaže** a tag `geo1-final` se **nevytváří** – jen příprava a soupis.

## Výchozí stav (průzkum kódu)
- Voda (`PodzemniVodaFn`, `Prameny`, `RegionalniHladina`, `Doplnovani`, `ProfilSloupce`) čte geologii jen přes `IGeologie`
  (`Sloupec` = 512 bajtů po 0,25 m, `MaterialPovrchu`, `NitroSopky`, `VNitruSopky`, povrch). Implementace je jediná: `GeologieCs` (GEO1: `GeoVrstvy.VyplnSloupec` / `Bod`).
- M3 (`M3Geologie`) vrací `GeologieCs`; M7 do ní napojí erozi a předá ji vodě (`SvetKrok06`). API náhledů (`NahledyModuluApi`) čte `GeologieCs.Sloupec`
  (režim izolace `VyplnSloupecRezim` je čistě GEO1).
- GEO2 má hotové: `KontextBlokuE84.Sestav` (kontext bloku), výchozí `KontextBloku.Sloupec` (běhy K4 + raster, Jan t1043u),
  `ProstorVody.DoSloupce` (převod vzorků na dnešní bajtový sloupec pro vodu, připravený pro K7).
- GEO2 stojí na částech GEO1: `GeoVrstvy.Hranice` / `VrstvySloupce` (zásobník), `Utvary.Sdf`, `Utvary.FeatMat` (materiál těles v `TvarE84`),
  `NitroSopky`, `MinceE82`, `SumHornin`. Ty se mazat nesmí.

## Návrh
1. `SloupceGeo2` (nový soubor, `Willage.Gen/Geologie`): sloupec z `KontextBloku.Sloupec` v bloku 128 m světa (zarovnaném na `BlokM`),
   kontexty líně a v omezené paměti (LRU 16 bloků, vláknově bezpečné, sdílené klony), převod `ProstorVody.DoSloupce`;
   nitro sopky = vzorky s geometrickým původem v události `sopka`. Změna eroze (M7) kontexty zahodí.
2. `GeologieCs`: přepínač `ParametrySveta.GeologieV2` (výchozí **true**): `Sloupec`, `MaterialPovrchu`, `NitroSopky`, `VNitruSopky` z GEO2;
   false = GEO1 (souběžný provoz, kritérium 7 v `geo2-v8-prop.md`). Povrch, mince, moře, eroze beze změny (nejsou GEO1-specifické).
   Parametr patří do klíče M3 (`RozdeleniParametru.M3`), katalog GEO2 do souborů M3.
3. Otisky: spustit celou sadu, testy, které se změní kvůli GEO2, rozdělit na (a) GEO1-specifické (ekvivalence s GDScriptem, keš útvarů –
   zůstávají na GEO1, odejdou s ním) a (b) otisky výstupu světa/vody → nová hodnota GEO2, stará archivovaná v tomto dokumentu.
4. Soupis smazání GEO1 (co přesně odejde) a kontrola, že na tom nic jiného nezávisí (grep volání + build bez těchto symbolů na zkušební větvi, ne commit).

## Očekávání
Voda a M7 se změní tam, kde se liší geologie (V8: 0,003–1,9 % buněk bloků; skarn jen v karbonátech, O1). Změny se zdokumentují (otisky, počty pramenů).
Riziko: výkon vody (kontext bloku ~1 s na 8 vláknech); změří se na testech vody a v nástroji `VodaBlok`.

## Výsledky (box, 28. 11. 2026)

### K7-1 Řídké dotazy po celém světě: líný kontext světa (negativní výsledek → změna návrhu)
- První běh celé sady s LRU 16 kontextů bloků 128 m **visel > 20 min** v G-6: náhled M3 `MaterialPovrchu` vzorkuje body po celém světě 4096 m
  (≈ 1024 bloků, kontext bloku 0,6–1,9 s) a LRU se přetáčí. Běh jsem zabil.
- Měření ceny malých kontextů (1 vlákno): 128 m 1927 ms, 32 m 178 ms, 8 m 34,5 ms, 1 m 16,6 ms, 0,25 m 11 ms, samotná kompilace 0,1 ms
  – cenu nese příprava okraje, ne kompilace.
- Chronologie bez indexu a bez přípravy (líné plochy se dopočtou samy) by stačila na výkon, ale **není shodná**: 1 buňka z 2 097 152
  jiná (seed 7, (1733, 1813, 43,375): 36 místo 8) – `TvarE84` bez indexu bere kandidáty jen z `Features(x, y)` staré cesty a těleso
  z indexu (přesná obálka) mine. Proto ne.
- **Řešení:** `KontextBloku.Liny(c)` – kontext celého světa bez předpřípravy; plochy kontaktu se dopočítají líně (už to uměly), index těles
  (`TvarE84Index`, `PlochaElipsoiduE84`) se staví líně po dlaždicích 64 m s okrajem `Okraj(c, 1 m) + 1 m` (`IPripravaLine`). Připravený index
  bloku má přednost, takže cesta V8 a kontextů bloků se nemění.
- Shoda (`--jen=GEO2K7`): líný × kontext bloku po buňkách na seed 7 (1664,1728) kontakt, seed 7 (2048,1920) sopka, seed 100 (1024,1024):
  sloupce z běhů 3 × 524 288 buněk, **0 různých**; body 3 × 20 000, **0 různých**.
- Cena (box, hlučný): líný sloupec hustě v bloku ≈ 0,7–1,1 ms, náhodně po světě ≈ 4–7 ms (první dotaz v dlaždici staví index), bod náhodně
  ≈ 3,4 ms se stavbou dlaždice / ≈ 80–160 µs bez ní.
- `SloupceGeo2`: body vždy z bloku v paměti, jinak z líného kontextu; sloupce z líného kontextu, dokud blok nemá `PrahSloupcu` = 512 sloupců,
  pak se bloku sestaví kontext (LRU 16). Obě cesty dávají stejné bajty (test: 576 sloupců před/po sestavení bloku, 0 různých, 1 sestavený blok),
  takže výsledek nezávisí na pořadí dotazů.

### K7-2 Přepínač a napojení
- `ParametrySveta.GeologieV2` (výchozí **true**, `Puvodni()` = false), v klíči M3, katalog `v1/materials-catalog-v1.json` v souborech M3,
  metadata ve skupině „Útvary a šum hornin“, schéma přegenerováno (203 parametrů, SHA256 `0f15430f5ef626c0`), G-5 203 editorů.
- `GeologieCs.Sloupec`, `MaterialPovrchu`, `NitroSopky`, `VNitruSopky` čtou GEO2 (`SloupceGeo2`, sdílené klony). Povrch, mince, moře, eroze beze změny.
  `NitroSopky` nechává předběžný test `Sopky.Nejblizsi` (mimo sopky null jako dřív).

### K7-3 Otisky (celá sada OK 752, chyb 0, 2 min 52 s; na GEO1 ≈ 3 min)
Změnily se jen otisky vody bloku 14,14 (seed 49); mapa, klima, počty vodníků a pramenů beze změny:

| otisk | GEO1 (archiv) | GEO2 |
|---|---|---|
| klima zap: voda 14,14 | `377a8210f82c856a` | **`3abcfd77033fac85`** |
| klima vyp (fasáda, `KlimaKrok07=false`): voda 14,14 | `8e239a68c6d01be0` | **`c1edae4660ab7e4d`** |
| klima zap: mapa / klima / vodníků / prameny 3×3 | `800d420bb00047de` / `cb11da8d141a2a5e` / 86 / 21 | beze změny |
| klima vyp: vodníků / prameny 3×3 | 92 / 20 | beze změny |
| krok 3 (`OtiskKrok3`, čte `GeoVrstvy.VyplnSloupec` přímo) | `9f32311e046f8b6a` | beze změny (GEO1 záměrně) |
| `Krok5()` / `Krok06()` / segment `Puvodni()` | `7714d1a1d34e00ad` / `8e239a68c6d01be0` / `059d807ab04b7f00` | beze změny (`Puvodni` = GEO1) |

Aktualizováno: `TestyG3` (2×), `TestyG6`, `TestyG7`, Godot testy `JadroTest`, `NahledyTest`, `NahledyM4M6Test` (Godot testy na boxu nespouštím – potvrdí Jan).
Vstup vody v bloku 14,14 (seed 49 bez eroze, 64 × 64 sloupců po 2 m): jiný materiál 16 426 z 2 097 152 buněk (0,78 %), z toho volno ↔ hornina 29.
Výkon: tentýž blok GEO1 362 ms, GEO2 1101 ms (1 vlákno, včetně sestavení kontextu bloku); `klima otisky` celé 18 s; náhled M3 `MaterialPovrchu`
64 × 64 přes celý svět 4,8–5,0 s (dřív desítky ms) – staví se líné dlaždice indexu po celém světě.

### K7-4 Soupis smazání GEO1 (zkušební build na dočasném worktree, necommitováno, worktree smazán)
Co by odešlo (Willage.Gen se bez toho přeloží):
- `GeoVrstvy.Bod`, `VyplnSloupec`, `VyplnSloupecRezim` + `RezimSloupce` (≈ 60 řádků; třída `GeoVrstvy` zůstává jako kontejner Svet/Katalog/Sum/Mince/Vrstvy/Sopky/Utvary pro GEO2);
- `Utvary.MatFeats`, `HostOk`, `SkarnD`, pole `Karst`; `HostiteleUtvaru.JeHostitel` (zůstává `MineralOk` – čte ho `FeatMat`);
- `ParalelniSloupce`; větve GEO1 v `GeologieCs` a přepínač `GeologieV2` (+ `Puvodni` → GEO2, tím se změní otisky `Krok5`/`Krok06`/segment);
- `TvarE84` bez indexu a `TovarnaE84(indexBloku: false)` (jen `TestyGeo2K1b`).

Musí zůstat (GEO2 na nich stojí): `VrstvySloupce.Hranice` (zásobník), `SumHornin`, `MinceE82`, `NitroSopky`, `KatalogHornin`, `Utvary.Sdf` a `FeatMat`,
`TvorbaUtvaru.Features` a `Mrizka` (`IndexUtvaruE84.Sestav`), `HostiteleUtvaru.MineralOk`.

**Na GEO1 ještě závisí (blokuje smazání) – 25 chyb buildu v 16 souborech:**
- API: `NahledyModuluApi` – režimy izolace náhledu M3 „jen vrstvy“ / „jen útvary + nitro sopek“ (`VyplnSloupecRezim`), UI v Godotu `PohledRezu`.
  Potřeba GEO2 izolace (např. filtr podle `GeoUdalost`/druhu události) – rozhodnutí Jana.
- Nástroje: `OtiskKrok3` (otisk krok 3 v `klima otisky`), `Casy`, `Paralelne`.
- Testy: `TestyKrok05` (parita s GDScriptem, hashe `059d807ab04b7f00` / `4391f413f91891ef`), `TestyG1`, `TestyG6`, GEO2 `K1b`, `K2`, `K3`, `K4`,
  `V8` (`TestyGeo2V8`, `V8Blok`, `V8Ladeni`, `V8Pricina`, `V8Zdroje` – GEO1 je tam reference poměru a rozdílů), `TestyGeo2Pokryti`.
  Ty odejdou nebo se přepíšou spolu s GEO1 (V8 a parita s GDScriptem ztratí smysl).
- Mimo C#: GDScript prototyp má vlastní geologii (`geo_vrstvy.gd`), C# GEO1 je její port – smazání C# GEO1 ji nemění.

Závěr: produkční cesta (voda, M3, M7) na GEO1 už nezávisí. Před smazáním zbývá: izolace náhledu M3 na GEO2, převést nebo zrušit `OtiskKrok3`/`Casy`/`Paralelne`,
rozhodnout o testech parity a V8, `Puvodni` přepnout na GEO2 (nové otisky `Krok5`/`Krok06`). Pak smazat a označit `geo1-final` (Jan).

### Další kroky
1. Jan: potvrdit nové otisky vody a spustit Godot testy (`JadroTest`, `NahledyTest`, `NahledyM4M6Test`) na PC.
2. Rozhodnout izolaci náhledu M3 na GEO2 (filtr podle události) a osud `OtiskKrok3`, V8 a parity s GDScriptem.
3. Zrychlit náhled M3 přes celý svět (větší dlaždice indexu, paralelní stavba) – dnes 4,8 s na 64 × 64.
4. Teprve pak smazání GEO1 na vlastní větvi a tag `geo1-final`.
