# Podskupina: Technické rostliny

Společné parametry: [../_PARAMETRY.md](../_PARAMETRY.md). Stav: **návrh**. V kódu druhy nejsou.

První příklady (ne rozhodnutí seznamu): **len** a **konopí**. Hlavní produkt: [`vlakna`](../Produkty/vlakna.md).

## Parametry navíc (návrh)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| Druh (návrh `Id`) | string | — | `len`, `konopi` | Ještě nejsou v `DruhVegetace`. |
| Pěstování | vazba | — | záhon / pole, podobně jako obiloviny | Typicky seté, ne divoké shluky. |
| Výnos vláken | ? | kg / plocha | ? | Čísla nejsou. |
| Zpracování po sklizni | vazba | — | krok nebo budova (máčení, vochlování) | Jestli padne rovnou `vlakna`. |
| Vedlejší produkt | vazba | — | semeno / olej — mimo první sadu | — |

Fáze růstu stejné: `Sazenice`, `Mlady`, `Dospely`.

## Vazby

- **Produkt:** `vlakna`.
- **Nářadí:** srp / ruce (sklizeň), motyka (výsev).
- **Budovy:** sušárna / máčírna (později), tkalcovna, výroba [vybavení](../../Vybaveni/_PARAMETRY.md).
- **Nepatří do [Surovin](../../Suroviny/_PARAMETRY.md).**

## Příklad (návrh, ne rozhodnutí)

Záhon `len`, fáze `Dospely` → sklizeň, z ní `vlakna` do receptu batohu nebo oděvu.

## Otevřené otázky

1. Len i konopí v první sadě, nebo jen jeden druh?
2. Povinné zpracování po sklizni, nebo rovnou `vlakna`?
3. Nové hodnoty `DruhVegetace`, nebo datové `Id` mimo enum?
