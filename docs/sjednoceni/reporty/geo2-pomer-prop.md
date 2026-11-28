# PROP: poměr GEO2/GEO1 na blocích s velkým kontaktem (krok 2 ze schválených tří, Jan 1075u)

Větev `geo2-pomer` (z `geo2-zbytek`). Jen měření, kód knihovny se nemění (přibude jen měřicí nástroj v `Willage.Gen.Testy`).

## Otázka
Platí doporučení „GEO2 kolem ×1,5 GEO1“ (t1047u, kritérium 4 v `geo2-v8-prop.md`) i na blocích s velkým kontaktním pásmem
(skarn, sopky, švy mince) na seedech 49, 7 a 100? Které bloky jsou mimo a proč?

## Metrika (stejná jako `geo2-v8-seedy-prop.md`)
`--jen=GEO2V8 --seedy=S --blok=ox,oy` (krok 0,25 m): poměr = „GEO2 sloupce“ (maximum času vlákna, jen `Sloupec`) / GEO1 (stěnový čas
paralelního `VyplnSloupec`). Kontext GEO2 se uvádí zvlášť. Pokrytí kontaktem = podíl sloupců s chůzí kontaktu (`--jen=GEO2POMALY`, krok 2 m).

## Výběr bloků (podle změřeného pokrytí, ne odhadem)
1. Nový nástroj `--jen=GEO2POKRYTI --seed=S`: pro všechny bloky 128 m světa (mřížka po 128 m) vzorek 8×8 sloupců GEO1 → podíl sloupců se skarnem;
   příznak sopky (blok protíná úpatí sopky) a švu mince (blok posunutý o 64 m přes šev mezi bloky s různou mincí).
2. Na seed: 3 bloky s největším podílem skarnu, 1 blok sopky a 1 blok švu s největším podílem skarnu; u vybraných bloků se změří skutečné
   pokrytí chůzí kontaktu GEO2.
3. K tomu 11 standardních bloků V8 (kategorie náhodné / šev / hornatina / sopka) pro srovnání.

## Postup
Box: V8 na všech vybraných blocích (3 seedy). PC (24 vláken): totéž jedním během (střídání není potřeba, GEO1 i GEO2 v jednom běhu).
Pro bloky nad ×1,5: příčina z diagnostiky `GEO2POMALY` (pokrytí, volání `Hranice`, `Pred`, čas na sloupec).

## Hypotézy
- P1: po krocích E1–E11 a Z1–Z3 drží poměr ≤ ×1,5 na všech standardních blocích.
- P2: bloky s pokrytím kontaktu > ~50 % sloupců budou nad ×1,5 (náklad ∝ počet volání `Pred`).

## Výsledky
(doplní se)
