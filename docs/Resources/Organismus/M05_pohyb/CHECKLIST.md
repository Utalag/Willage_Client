# M05 Pohyb — checklist

Popis oblasti: [M05_pohyb.md](M05_pohyb.md). Oblast je jen dokumentace; skutečné moduly jsou `Id` v `ModuleSet` (t1316u). Potřeba pro první entity: ano.

Stav 2026-12-06: rozsah první verze (bod M05-1 A), měřítko i konkrétní herní rychlosti a násobiče (bod M05-2, rozhodnuto 2026-12-06 (Jan, DM 06:21, přes Willage-manager)), modifikátory (bod M05-3 A) a dostižení (bod M05-4 A) jsou rozhodnuté; otáčení tvorů má 8 směrů (2D). Pracovní id polí, závislosti, kadence a povinnost modulu jsou **potvrzeny jako pracovní řešení (Jan 2026-12-06 06:53)**. Čísla skřeta jsou herní, bez zdroje. Pravidlo vzdání honu patří do M06.

## Odsouhlasená hranice

Rychlosti jsou v metrech za reálnou sekundu (t1273u). Stupně únavy omezují způsoby pohybu (t1306u), sprintový zásobník je v M03 (t1292u). Vytrvalost = Odolnost (M02). Není tu: výběr cíle a činnosti (M06), hledání trasy.

## Modul `pohyb`

- [x] Rychlosti v metrech za reálnou sekundu odsouhlaseny Janem (t1273u)
- [x] Omezení způsobů pohybu podle stupně únavy odsouhlaseno Janem (2026-12-05, t1306u)
- [x] Pole definice / genetiky / instance odsouhlasena Janem (rozsah první verze rozhodnutý, bod M05-1 A; pracovní id potvrzena jako pracovní řešení, Jan 2026-12-06 06:53)
- [x] Povinné a volitelné závislosti zapsané (potvrzeno jako pracovní řešení, Jan 2026-12-06 06:53: povinné `identita`, `anatomie`; volitelné `potreby`, `atributy`, `zdravi`, `inventar`; `vnimani` není závislost)
- [x] Kadence zapsaná (potvrzeno jako pracovní řešení, Jan 2026-12-06 06:53: `EveryTick`)
- [x] Rychlosti pro pět tvorů doplněny (rozhodnuto 2026-12-06 (Jan, DM 06:21, přes Willage-manager), celý návrh Willage-source; běh a sprint × 0,6 i u člověka a skřeta, vlk sprint × 1,6; skřet herní, bez zdroje; animace Game Art Director zůstávají návrh)
- [x] Modifikátory rychlosti rozhodnuty (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M05-3 A: v první verzi jen binární průchodnost + únava a zákaz sprintu při velkém naložení, až bude náklad)
- [x] Dostižení kořisti a výdrž při honičce rozhodnuty (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M05-4 A: fyzika rychlostí a sprintového zásobníku)
- [x] Otáčení tvorů: 8 směrů (2D) (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23))
- [ ] Rozhraní popsané v docs a odkázané na typy v C#
- [ ] Implementováno v C# (`cs/Willage.Organism`)
- [ ] Testy zelené
- [ ] Review proti docs (KontrolBot, Willage-ideas)
- [ ] Schváleno Janem a v `main`
