# PROP: dva dluhy jádra z G-6 (Jan t1088u, [pt1088u])

Větev `gen-g6-dluhy` z `main` 87c34b5. Oprava mění chování jádra, proto PROP + měření před a po a seznam otisků ke schválení.

## Dluh 1: `GeologieCs.MaterialPovrchu` vracel vzduch
- Buňka k sloupce GEO2 je pevná, když její střed (k + 0,5)·0,25 m leží nejvýš na povrchu. Kód bral střed buňky, ve které povrch leží
  (`⌊(p − 1e-9)/C⌋·C + 0,125`); když je povrch v dolní polovině buňky, je střed nad povrchem = vzduch (0).
- Oprava: nejvyšší pevná buňka `k = ⌊p/C − 0,5⌋`, materiál ve středu `(k + 0,5)·C`; `k < 0` → 0.
- Měření (`--jen=G6DLUHY`, seed 49, bez eroze, mřížka 48 × 48 přes svět, srovnání se `Sloupec(x, y)[k]`):

| | bodů | MaterialPovrchu ≠ sloupec | z toho vzduch místo horniny |
|---|---|---|---|
| před | 2304 | 529 (23,0 %) | 529 |
| po | 2304 | 0 | 0 |

## Dluh 2: M7 měnil výstup M3
- M7 dělal `g.Svet.Eroze = e.Eroze` přímo na instanci GeologieCs z M3 (jediná mutace výstupu modulu). M3 v paměti pak ukazoval erodovaný svět
  (starší `SvetKrok06` se tím měnil zpětně a náhled M3 musel stavět vlastní geologii).
- Oprava: `SvetFn.SErozi(eroze)` = plytká kopie funkce světa s erozí, `GeologieCs.SErozi(eroze)` = nová geologie nad kopií (prázdné keše vrstev a GEO2);
  M7 ji použije jen když je eroze zapnutá. Náhled M3 (`NahledyModuluApi`) bere výstup M3 přímo, vlastní instance zrušena.

## Výsledek
- Nový test `TestyG6Dluhy` (`--jen=G6DLUHY`, 7 kontrol): M3 bez eroze, M7 geologie je kopie s erozí, povrch M3 = povrch bez eroze, tvar stejný, MaterialPovrchu = sloupec.
- Změněná úmyslně jedna kontrola `TestyG1` (opakovaný běh): dřív „geologie M3 má erozi“, nově „M3 bez eroze, geologie planety (M7) s erozí“.
- Celá C# sada: 754 OK, 0 chyb (dřív 747 + 7 nových). Otisky planety beze změny: mapa `800d420bb00047de`, klima `cb11da8d141a2a5e`, 86 vodníků, 0 oáz.
- Změněné otisky: žádný zlatý otisk sady se nezměnil. Mění se jen výstup `MaterialPovrchu` (~23 % bodů světa, vzduch → hornina): mapa vrstvy
  „materiál povrchu“ v náhledu M3 a `BodDto.MaterialPovrchu` v dotazech na bod; pod tím žádný test nemá zlatý otisk.
- Godot testy (G-5, G-6, G-7, jádro) na větvi: 22, 17, 21, 12 OK.
