# Podskupina: Byliny a květiny

Společné parametry: [../_PARAMETRY.md](../_PARAMETRY.md). Stav: **návrh**. V kódu je druh `Kvetiny` (trsy v záhonech / shlucích, bez produktu).

Složka se jmenuje `Byliny`, v názvu skupiny jsou i květiny.

## Parametry navíc

| Parametr | Typ | Jednotka | Hodnota v kódu / návrh | Význam |
|---|---|---|---|---|
| `PolomerKmeneM` (základ) | float | m | 0,12 u `Kvetiny` | Kolize / zabraná plocha. |
| `Meritko` | float | — | 0,70–1,20 (zvlášť v rozložení) | Neřídí se úplně tabulkou stromů. |
| Produkt (návrh) | vazba | — | v konceptu žádný; později koření / léčivka / ozdoba | Není rozhodnuto. |

## Parametry rozmístění (pole `ParametryVegetace`)

Název `SklukuKvetin` je opsaný z kódu včetně překlepu (v C# chybí „h“ ve „Shluku“). Neměnit, dokud se neupraví kód.

| Parametr | Typ | Jednotka | Výchozí | Význam |
|---|---|---|---|---|
| `MinVzdalenostKvetM` | float | m | 1,1 | Minimální vzdálenost mezi trsy. |
| `Kvetin` | int | — | 520 | Cílový počet trsů na ploše. |
| `SklukuKvetin` | int | — | 18 | Počet středů „záhonů“ (shluků). |
| `PolomerKvetinovehoSklukuM` | float | m | 8 | Poloměr shluku. |

Počet trsů na shluk je v kódu `Kvetin / SklukuKvetin` (aspoň 1).

## Vazby

- **Produkt:** v první verzi může zůstat jen výzdoba (žádný předmět). Později sběr bylin.
- **Nářadí:** ruce, pokud bude sběr.
- **Budovy:** okrasný záhon; později sušárna / alchymie (to už je daleko).

## Příklad (existující druh v konceptu)

`Kvetiny` ve shluku o poloměru 8 m, `Meritko` 0,7–1,2. V konceptu se nesbírají.

## Otevřené otázky

1. Mají květiny v první verzi vůbec produkt, nebo zůstanou jen dekorací ze seedu?
2. Jsou léčivé byliny tahle podskupina, nebo pozdější zvláštní druhy?
3. Opravit v kódu typ `SklukuKvetin` na `ShlukuKvetin`?
