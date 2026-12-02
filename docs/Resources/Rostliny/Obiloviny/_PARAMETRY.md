# Podskupina: Obiloviny

Společné parametry: [../_PARAMETRY.md](../_PARAMETRY.md). Stav: **návrh**. V kódu druhy nejsou.

Hlavní produkt: [`zrno`](../Produkty/zrno.md).

## Parametry navíc (návrh)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| Pole / záhon | vazba | — | větší plocha než zelenina | Kde roste. |
| Výsev | vazba | — | část `zrno` jako osivo | Uzavření cyklu. |
| Doba růstu | ? | herní čas | ? | Fáze pole. |
| Výnos zrna | ? | kg / plocha | ? | Čísla nejsou. |
| Zálivka | vazba | — | `voda`? | Není rozhodnuto. |

Rozmístění „divokého“ obilí ze seedu (jako keře a květiny) pravděpodobně nebude; typicky ho hráč nebo NPC zaseje. To je rozdíl proti `ParametryVegetace`.

## Vazby

- **Produkt:** `zrno`.
- **Nářadí:** motyka (příprava), srp / kosa (sklizeň).
- **Budovy:** stodola, později mlýn a pec na chleba.
- **Suroviny:** případně `hlina`, `voda`.
- **NPC:** sedlák, jídlo.

## Příklad (návrh, ne rozhodnutí)

Pole zaseté zrnem, fáze `Dospely` → sklizeň `zrno`, část zpět jako osivo. Konkrétní obilninu doplní Jan.

## Otevřené otázky

1. Jedna obilnina v první verzi, nebo hned více druhů?
2. Stačí tři `FazeRustu`, nebo pole potřebuje stavy typu zoráno / zaseto / zralé / strniště?
