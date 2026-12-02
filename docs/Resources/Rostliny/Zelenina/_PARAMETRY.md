# Podskupina: Zelenina

Společné parametry: [../_PARAMETRY.md](../_PARAMETRY.md). Stav: **návrh**. V kódu druhy nejsou.

Pěstuje se na záhonu, typicky jednoletá sklizeň. Konkrétní druhy (mrkev, kapusta, …) tady ještě nejmenujeme závazně — jen schéma.

## Parametry navíc (návrh)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| Záhon | vazba | — | stavba nebo úprava terénu | Kde smí růst. Zda spotřebuje `hlina`, není rozhodnuto. |
| Doba růstu | ? | herní čas | ? | Přechod `Sazenice` → `Dospely`. V kódu růst v čase není. |
| Zálivka | vazba | — | surovina `voda`? | Jestli záhon vodu spotřebovává. |
| Produkt | vazba | — | ? | Vlastní typ, nebo [`plody`](../Produkty/plody.md)? |
| Osivo | vazba | — | část sklizně zpět | Není rozhodnuto. |

Fáze `Sazenice` / `Mlady` / `Dospely` zůstanou stejné enum hodnoty, pokud stačí tři stavy záhonu.

## Vazby

- **Nářadí:** motyka (příprava), ruce nebo srp (sklizeň).
- **Budovy:** záhon, spíž, později skleník.
- **Suroviny:** případně `hlina`, `voda`.
- **NPC:** zahradník, jídlo.

## Příklad (návrh, ne rozhodnutí)

Záhon 1 × 2 m, druh zatím bez `Id`, fáze `Dospely` → sklizeň do inventáře. Konkrétní zeleninu doplní Jan.

## Otevřené otázky

1. Vlastní produkt, nebo `plody`?
2. Je záhon budova, nebo jen stav rostliny na terénu?
3. Jaké druhy patří do první sady?
