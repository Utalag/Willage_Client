# Podskupina: Keře

Společné parametry: [../_PARAMETRY.md](../_PARAMETRY.md). Stav: **návrh**, druh `Ker` už je v kódu.

V konceptu keř zatím nemá produkt (jen zobrazení a rozestupy). Návrh: část keřů dá [`plody`](../Produkty/plody.md).

## Parametry navíc

| Parametr | Typ | Jednotka | Hodnota v kódu / návrh | Význam |
|---|---|---|---|---|
| `PolomerKmeneM` (základ) | float | m | 0,45 | V kódu u `Ker` (spíš poloměr keře než kmene). |
| Úprava `Meritko` | float | — | × 0,85–1,15 po fázi | V `VegetaceRozlozeni`. |
| Produkt (návrh) | vazba | — | `plody` u ovocných keřů; výjimečně `vlakna` | V kódu není. |

## Parametry rozmístění

| Parametr | Typ | Jednotka | Výchozí | Význam |
|---|---|---|---|---|
| `MinVzdalenostKerM` | float | m | 2,4 | Minimální vzdálenost mezi keři. |
| `Keru` | int | — | 280 | Cílový počet keřů na ploše (některé pokusy o místo mohou selhat). |

Keře jsou rozptýlené (ne ve shlucích jako stromy), nesmějí sedět na kmenech stromů.

## Vazby

- **Produkt:** návrh `plody` (sběr, keř zůstává). Případně hrubé `vlakna` — spíš úloha [technických rostlin](../TechnickeRostliny/_PARAMETRY.md).
- **Nářadí:** ruce, případně nůžky / srp (návrh).
- **Ovoce:** overlap s podskupinou Ovoce u bobulovin — otevřená otázka.

## Příklad (existující druh v konceptu)

`Ker`, fáze `Dospely`, rozptýlený mimo kmeny. Produkt v konceptu ještě nemá.

## Otevřené otázky

1. Je `Ker` jeden univerzální druh, nebo se rozpadne na bobuloviny, okrasné keře atd.?
2. Kácí se keř na dřevo (malý výnos `drevo`), nebo jen sběr plodů?
