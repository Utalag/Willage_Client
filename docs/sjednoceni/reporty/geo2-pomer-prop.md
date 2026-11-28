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

## Výsledky (box, 8 vláken; kód = `geo2-zbytek` 65c6964 + nástroj 4930db9)

### Výběr bloků
GEO1 skarn jako proxy nefunguje (GEO1 dává skarn i do nekarbonátů: 28 681 z 29 878 bloků seedu 7 má skarn). Proxy kontaktu GEO2 v `GEO2POKRYTI`:
sloupec, kde ve vrstvách leží karbonát přímo nad granitoidem (cíl a náhrada `skarn_kontakt`), vzorek 8×8 sloupců na blok, celý svět
(29 875–29 879 bloků + 14 815–15 029 bloků přes šev mince na seed, ~35 s). Podíl bloků s nenulovým kontaktem 73–75 %, medián pokrytí u nich 23–25 %.
U všech 15 vybraných bloků potvrdilo skutečné pokrytí chůzí kontaktu (`GEO2POMALY`, krok 2 m) 77–100 % sloupců. Výpis: `geo2-pomer-data/pokryti-vyber.txt`.
Vybráno: na seed 3 bloky na souši s pokrytím 100 %, nejsilnější blok sopky a nejsilnější šev mince na souši.

### Poměr GEO2/GEO1 (V8 krok 0,25 m; „GEO2 sloupce“ = max vlákno / GEO1). Data: `geo2-pomer-data/box-pomer.csv` (1. běh), `box-znovu.csv` (2. běh + diagnostika)
Box je sdílený. Tři hodnoty z 1. běhu byly šum (seed 49 (0,0) 4,61× → 0,66× ve 2. běhu, seed 7 (2181,1628) 0,23× → 1,08×,
seed 100 (3776,6400) kontext 18,9 s → 0,87 s). Proto se každý blok nad ×1,5 měřil dvakrát.

**Standardních 33 bloků V8 (3 seedy × 11):** 29 z 33 ≤ ×1,5 (medián poměru 0,67×). Nad ×1,5 ve dvou bězích:
| seed, blok | kategorie | poměr běh 1 / běh 2 | pokrytí kontaktem | podíl času kontaktních sloupců |
|---|---|---|---|---|
| 7 (2048,1024) | náhodné | 1,97 / 1,74 | 46,7 % | 74,9 % |
| 7 (1856,1024) | šev mince | 1,82 / 1,55 | 54,7 % | 75,4 % |
| 7 (1664,1728) | hornatina | 2,02 / 1,54 | 59,0 % | 84,9 % |
| 49 (1664,1728) | hornatina | 1,63 / 1,66 | 4,2 % | 11,7 % (GEO1 je tu rychlé, 2,2 s; GEO2 3,6 s bez kontaktu) |

**15 vybraných bloků s velkým kontaktem:** 9 z 15 nad ×1,5, 6 pod (0,62–0,96×), přestože pokrytí je u všech 77–100 %.
| seed, blok | druh | poměr běh 1 / běh 2 | pokrytí | `Pred` (krok 1 m) | volání `Hranice` | čas v `Hranice` |
|---|---|---|---|---|---|---|
| 7 (2048,1920) | sopka | **4,39 / 3,98** | 89 % | 416 349 | 432 569 | 46 % |
| 100 (2432,4608) | blok | 2,45 / 2,64 | 100 % | 484 290 | 500 618 | 56 % |
| 100 (3776,6400) | šev | 2,60 / 2,38 | 100 % | 479 572 | 495 904 | 51 % |
| 100 (1920,2048) | sopka | 2,17 / 2,54 | 77 % | 375 230 | 391 462 | 46 % |
| 49 (3584,7296) | blok | 2,12 / 2,46 | 100 % | 483 713 | 499 987 | 44 % |
| 49 (1152,1536) | sopka | 2,18 / 2,00 | 83 % | 400 521 | 416 853 | 47 % |
| 49 (1216,2304) | šev | 1,96 / 1,91 | 99 % | 473 653 | 489 767 | 50 % |
| 7 (1664,2304) | blok | 2,04 / 1,65 | 100 % | 482 804 | 499 115 | 51 % |
| 7 (3328,4992) | blok | 2,55 / 1,37 | 100 % | 495 812 | 512 147 | 45 % |
| 49 (1920,5888) | blok | 0,62 | 100 % | 461 905 | **16 384** | 3 % |
| 7 (5504,2176) | blok | 0,65 | 100 % | 461 039 | **16 384** | 3 % |
| 100 (2048,13440) | blok | 0,82 | 100 % | 463 830 | **16 966** | 3 % |
| 49 (3712,13696), 7 (8256,4992), 100 (1920,14464) | blok/šev/blok | 0,96 / 0,95 / 0,67 | 99–100 % | – | – | – |

### Příčina odlehlých bloků (nová, P2 upřesněna)
Počet `Pred` je ve všech plně pokrytých blocích skoro stejný (~460–500 tis. na 16 384 sloupců), **rozhoduje, kolik z nich vyžaduje nové `Hranice`**.
V rychlých blocích padne q′ = π(q) + η·u do téhož sloupce (u je svislé: plochá hranice granitoidu pod plochým terénem) → paměť sloupce trefí,
1 volání `Hranice` na sloupec, 3 % času. V pomalých blocích je kontakt šikmý (svah, sopka, zvlněné vrstvy pod hornatinou), q′ leží v sousedním sloupci
a každé `Pred` stojí jedno `Hranice` (~7–8 µs) → 45–56 % času. Pokrytí samo poměr nepředpovídá; pomalý blok = velké pokrytí × šikmý kontakt.
U sopky seedu 7 (2048,1920) navíc GEO1 je rychlé (2,6 s, nitro sopky je pro GEO1 jednoduché) a medián sloupce GEO2 je vyšší (0,31 ms proti 0,21).
Seed 49 (1664,1728) je nad ×1,5 bez kontaktu (4 %): GEO1 je zde neobvykle rychlé (1,5–2,2 s) a GEO2 3,6 s; samostatná příčina zatím neurčena.

### Odpověď
**Doporučení ×1,5 všude neplatí.** Drží na 29 z 33 standardních bloků (medián 0,67×), ale ne na blocích, kde se velké pokrytí kontaktem potká
se šikmou plochou kontaktu: 9 z 15 vybraných bloků je 1,4–2,6×, sopka seedu 7 ~4×. P1 se tedy nepotvrdila (4 z 33 standardních bloků nad ×1,5,
zato těsně: 1,54–1,74× ve 2. běhu), P2 se potvrdila jen zčásti (rozhoduje sklon kontaktu, ne samotné pokrytí).
Zlepšení bez změny výsledku tu už nevidím: q′ je pokaždé jiný bod. Řešením je návrh 3 z `geo2-pomaly-blok-prop.md` (dotaz na materiál v jedné hloubce
bez sestavení celého zásobníku sloupce, změna kontraktu zásobníku) nebo návrh 2 (méně `Pred`); obojí čeká na Janovo schválení.

### PC
Potvrzení na Janově PC zatím chybí. Běh na PC (worktree `wt-pomer`, 33 standardních + 15 vybraných bloků) se spustil v pozadí ještě předtím, než Jan
odešel od PC. Výsledky ani odstranění `wt-pomer` se kvůli neschváleným kartám nepřečetly → zbývá jako krok (log `C:\dev\Willage_Client\wt-pomer\pc-pomer.log`).

### Rozhodnutí Jana (t1079u, 2026-11-28 21:49 Europe/Prague)
Limit ×1,5 u bloků se šikmým kontaktem **zatím nechat** – zapsáno jako místo k optimalizaci (deník, blok C, skupina 7 Výkon, „GEO2 U4“):
×1,4–2,6 na vybraných blocích, sopka seed 7 (2048,1920) ~×4, příčina nové volání `Hranice` v každém sloupci na šikmém kontaktu (q′ v sousedním sloupci).
Kandidáti: jednohloubkový dotaz na materiál (změna kontraktu, rozhodne Jan) nebo méně volání `Pred`. Neimplementuje se.
