# Skupina: Budovy

Stav: **kostra**. V konceptu rovné plochy stavby ještě nejsou. Půdorys v metrech je rozhodnutí z objektové vrstvy (`docs/sjednoceni`, 1.12). Seznam pecí a dílen ze studie těžby (`tezba-studie/navrhy/zarizeni.md`) sem patří jako pozdější katalog, ne jako první sada.

Skupina **dědí** [kvalitu](../Spolecne/Kvalita_PARAMETRY.md): výsledek práce je *f*(dovednosti, kvalita nářadí, herní skóre činnosti, volitelně kvalita vstupu); nástroj výsledek zastropuje.

## Parametry definice (návrh)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Id` | string | — | snake_case | Stabilní identifikátor. |
| `Nazev` | string | — | — | Zobrazovaný název. |
| `PudorysM` | float × float | m | ? (dříve zmíněný domek 3,5 m) | Půdorys stavby. |
| `VyskaM` | float | m | ? | Výška. |
| Recept stavby | seznam (Id, množství) | podle suroviny / produktu | — | Vstupy ze [Surovin](../Suroviny/_PARAMETRY.md) a [produktů rostlin](../Rostliny/Produkty/_PARAMETRY.md). |
| Recepty výroby | seznam | — | — | Co budova vyrábí (nářadí, zpracování rudy, sklad). |
| `PraceNPC` | vazba | — | — | Typ práce, kterou tu může dělat NPC. |
| KatalogZarizeniId | string? | — | např. `dymacka`, `milir` | Volitelný odkaz do studie těžby. |

## Vazby

- ← [Suroviny](../Suroviny/_PARAMETRY.md), [Rostliny/Produkty](../Rostliny/Produkty/_PARAMETRY.md): stavební a výrobní vstupy (`kamen`, `drevo`, `hlina`, `pisek`, `voda`, …).
- → [Naradi](../Naradi/_PARAMETRY.md), [Vybaveni](../Vybaveni/_PARAMETRY.md), [Zbrane](../Zbrane/_PARAMETRY.md): výroba.
- → [NPC](../NPC/_PARAMETRY.md): pracoviště.
- → [Postava](../Postava/_PARAMETRY.md): stavba a použití.
- → [Prostredi](../Prostredi/_PARAMETRY.md): kotva na terénu.

## Příklad (návrh, ne rozhodnutí)

Sklad z `drevo` + `kamen`. Dmýchací pec (`dymacka`) taví `ruda_med` / `ruda_zelezo` s palivem z `drevo` (později dřevěné uhlí).

## Otevřené otázky

1. První sada budov: jen sklad a přístřešek, nebo hned dílna a pec?
2. Stavět po dílech, nebo z plánu (hotový typ)?
3. Cesty jako podskupina budov, nebo zvlášť?
4. Převzít identifikátory zařízení ze studie těžby (`milir`, `pec_hrncirska`, …) beze změny?
