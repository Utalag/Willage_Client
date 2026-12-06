# M05 Pohyb — checklist

Popis oblasti: [M05_pohyb.md](M05_pohyb.md). Oblast je jen dokumentace; skutečné moduly jsou `Id` v `ModuleSet` (t1316u). Potřeba pro první entity: ano.

Stav 2026-12-06: rozsah první verze (bod M05-1 A), měřítko rychlostí (bod M05-2), modifikátory (bod M05-3 A) a dostižení (bod M05-4 A) jsou rozhodnuté; otáčení tvorů má 8 směrů (2D). Pracovní id polí, závislosti a kadence zůstávají **návrh, čeká na potvrzení**. Konkrétní čísla rychlostí a násobičů chybí. Rychlosti pěti referenčních tvorů jsou kostra: čtyři druhy mají jen provizorní herní hodnoty ze simulace, reálná čísla „chybí“, nic se nevymýšlí.

## Odsouhlasená hranice

Rychlosti jsou v metrech za reálnou sekundu (t1273u). Stupně únavy omezují způsoby pohybu (t1306u), sprintový zásobník je v M03 (t1292u). Vytrvalost = Odolnost (M02). Není tu: výběr cíle a činnosti (M06), hledání trasy.

## Modul `pohyb`

- [x] Rychlosti v metrech za reálnou sekundu odsouhlaseny Janem (t1273u; čísla rychlostí ne)
- [x] Omezení způsobů pohybu podle stupně únavy odsouhlaseno Janem (2026-12-05, t1306u)
- [ ] Pole definice / genetiky / instance odsouhlasena Janem (rozsah první verze rozhodnutý, bod M05-1 A; pracovní id zůstávají návrh, čeká na potvrzení)
- [ ] Povinné a volitelné závislosti zapsané (návrh: povinné `identita`, `anatomie`; volitelné `potreby`, `atributy`, `zdravi`, `inventar`; `vnimani` není závislost; čeká na potvrzení grafu)
- [ ] Kadence zapsaná (návrh: `EveryTick`)
- [ ] Rychlosti pro pět tvorů doplněny (chybí; měřítko rozhodnuté, bod M05-2: herní hodnoty v měřítku scény; návrh připraví Willage-source; animace Game Art Director)
- [x] Modifikátory rychlosti rozhodnuty (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M05-3 A: v první verzi jen binární průchodnost + únava a zákaz sprintu při velkém naložení, až bude náklad)
- [x] Dostižení kořisti a výdrž při honičce rozhodnuty (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M05-4 A: fyzika rychlostí a sprintového zásobníku)
- [x] Otáčení tvorů: 8 směrů (2D) (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23))
- [ ] Rozhraní popsané v docs a odkázané na typy v C#
- [ ] Implementováno v C# (`cs/Willage.Organism`)
- [ ] Testy zelené
- [ ] Review proti docs (KontrolBot, Willage-ideas)
- [ ] Schváleno Janem a v `main`
