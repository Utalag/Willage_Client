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

## Výsledky
(doplní se)

### Schválení (Jan t1079u, 2026-11-28 21:49 Europe/Prague)
Nové otisky vody GEO2 schváleny: klima zap `377a8210f82c856a` → `3abcfd77033fac85`, klima vyp `8e239a68c6d01be0` → `c1edae4660ab7e4d`.
Pokračování (náhled M3, izolace na GEO2, závislosti na GEO1) na větvi `geo2-k7-nahledy`.
