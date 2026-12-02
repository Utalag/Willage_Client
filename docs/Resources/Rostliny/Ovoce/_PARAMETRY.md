# Podskupina: Ovoce

Společné parametry: [../_PARAMETRY.md](../_PARAMETRY.md). Stav: **návrh**. V kódu druhy nejsou (`Listnac` není ovocný strom).

Hlavní produkt: [`plody`](../Produkty/plody.md).

## Parametry navíc (návrh)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| Forma | enum | — | strom / keř | Překryv se [Stromami](../Stromy/_PARAMETRY.md) a [Keři](../Kere/_PARAMETRY.md). |
| `PolomerKmeneM` | float | m | z formy (strom ≈ listnáč, keř ≈ `Ker`) | Kolize. |
| Věk do plodnosti | ? | herní čas / fáze | typicky až `Dospely` | Kdy začne dávat `plody`. |
| Výnos plodů | ? | kus nebo kg / sklizeň | ? | Čísla nejsou. |
| Dřevo při kácení | vazba | — | `drevo`? | Jestli ovocný strom jde i pokácet. |

## Vazby

- **Produkt:** `plody` sklizní (strom zůstává). Případně `drevo` při kácení.
- **Nářadí:** ruce; sekera jen při kácení.
- **Budovy:** spíž, později lis / kuchyně.
- **NPC:** jídlo, práce sadaře.

## Příklad (návrh, ne rozhodnutí)

Ovocný strom ve fázi `Dospely` na okraji vesnice, sklizeň `plody`. Konkrétní druh (jabloň, …) doplní Jan.

## Otevřené otázky

1. Je Ovoce podskupina rostlin, nebo jen značka produktu u stromu / keře?
2. Smí se ovocný strom kácet na `drevo`?
