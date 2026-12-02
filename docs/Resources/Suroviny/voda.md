# Surovina: Voda

> Schéma parametrů: [_PARAMETRY.md](_PARAMETRY.md). Stav: **návrh**, čeká na Jana.

Voda jako **předmět v inventáři a v receptu**. Proud, hladina a prameny ve světě patří do [Prostředí](../Prostredi/_PARAMETRY.md) a do studie vody; tady je jen to, co lze nabrat, nést a spotřebovat.

V katalogu surovin T01 položka `voda` není (voda je v buňkách v m³ / litrech). Jednotky převodu platí stejné: 1 m³ = 1000 l (`jednotky.gd`, E94).

## Parametry

| Parametr | Hodnota (návrh) |
|---|---|
| `Id` | `voda` |
| `Nazev` | voda |
| `TypSuroviny` | `Kapalina` |
| `KatalogSurovinaId` | — |
| `JednotkaMnozstvi` | návrh: `l` |
| `HustotaKgM3` | 1000 |
| `Kusovy` | `false` |
| `Skladovatelne` | ano (v nádobě / nádrži — typ nádoby není rozhodnutý) |
| `Palivo` | ne |

## Vazby

- **Zdroj ve světě:** vodní těleso v prostředí (potok, pramen, studna, hladina). V konceptu rovné plochy voda není. Nabrání typicky bez kovu, třída `ruka`, ale je potřeba nádoba (otevřená otázka — nádoba jako vybavení, nebo implicitní?).
- **Nářadí:** návrh — vědro / nádoba, ne krumpáč.
- **Použití ve stavbách a výrobě:** malta a hašení vápna (katalog: vápno + `voda`, malta = hašené vápno + `pisek` + `voda`), později cihly, hašení, chlazení. Zalévání záhonu — vazba na [Rostliny](../Rostliny/_PARAMETRY.md) (zelenina, obiloviny), není rozhodnuté, jestli záhon vodu spotřebovává.
- **Použití u postavy a NPC:** pití, potřeba „voda“.
- **Není palivo ani produkt rostliny.**

## Otevřené otázky

1. Je voda v inventáři vždy v nádobě (samostatný předmět), nebo se `voda` počítá v litrech jako ostatní suroviny?
2. Má se v první verzi objevit alespoň studna / zdroj na rovině, nebo voda až s terénem a studií vody?
3. Čistota / pitná vs užitková voda — v první verzi vůbec řešit?
