# Podskupina: Stromy

Společné parametry rostlin: [../_PARAMETRY.md](../_PARAMETRY.md). Stav: **návrh**, část už je v kódu.

Druhy v kódu: `Listnac`, `Jehlicnan`. Hlavní produkt: [`drevo`](../Produkty/drevo.md).

## Parametry navíc (definice druhu)

| Parametr | Typ | Jednotka | Hodnota v kódu / návrh | Význam |
|---|---|---|---|---|
| `PolomerKmeneM` (základ) | float | m | `Listnac` 0,35; `Jehlicnan` 0,28 | Před vynásobením `Meritko`. |
| Produkt | vazba | — | `drevo` | Výnos podle `Faze` a `Meritko` (čísla nejsou). |
| Solitér | bool | — | v rozložení ano | Dospělý solitér má větší `Meritko` (1,05–1,30). |

Výška stromu v datech zatím není (jen `Meritko` a mesh).

## Parametry rozmístění (pole `ParametryVegetace`)

| Parametr | Typ | Jednotka | Výchozí | Význam |
|---|---|---|---|---|
| `MinVzdalenostStromM` | float | m | 6,5 | Minimální vzdálenost mezi stromy. |
| `ShlukuListnac` | int | — | 8 | Počet shluků listnáčů na ploše. |
| `ShlukuJehlicnan` | int | — | 6 | Počet shluků jehličnanů. |
| `PolomerShlukuM` | float | m | 16 | Poloměr shluku. Středy shluků se drží aspoň 1,6 × tohoto poloměru od sebe. |
| `StromuVeShlukuOd`, `StromuVeShlukuDo` | int | — | 6–12 | Počet stromů v jednom shluku (včetně). |
| `SoliteruListnac` | int | — | 10 | Solitéry listnáčů mimo shluky. |
| `SoliteruJehlicnan` | int | — | 8 | Solitéry jehličnanů. |

Keře se nesázejí přes kmeny stromů (v rozložení min. vzdálenost 0,7 × `MinVzdalenostKerM`).

## Vazby

- **Produkt:** `drevo` při kácení. Ovocné stromy — viz otevřená otázka skupiny (Ovoce vs Stromy).
- **Nářadí:** `sekera`.
- **Budovy:** dřevěné stavby, milíř, sklad dřeva.
- **Prostředí:** jen na ploše `ITeren`, za `OkrajM`.

## Příklad (existující druhy v konceptu, ne nová položka)

`Listnac` na souřadnicích z rozložení, `Faze = Dospely`, `Meritko ≈ 1,1`, `YawRad` libovolné, `PolomerKmeneM ≈ 0,39`. Kácení sekerou → `drevo`.

## Otevřené otázky

1. Mají listnáč a jehličnan jiné dřevo, jiný výnos, nebo jen jiný mesh?
2. Půjde strom znovu vysadit (sazenice), a kdo to dělá (postava / NPC)?
