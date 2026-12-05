# M05 Pohyb — checklist

Popis oblasti: [M05_pohyb.md](M05_pohyb.md). Oblast je jen dokumentace; skutečné moduly jsou `Id` v `ModuleSet` (t1316u). Potřeba pro první entity: ano.

Stav 2026-12-06: docs jsou návrh (větev `organismus-m04-m05-docs`), Jan zatím neodsouhlasil pole ani závislosti; otevřené body jsou v sekci „Otevřené otázky“ (1 až 4). Rychlosti pěti referenčních tvorů jsou kostra: čtyři druhy mají jen provizorní herní hodnoty ze simulace, reálná čísla „chybí“, nic se nevymýšlí.

## Odsouhlasená hranice

Rychlosti jsou v metrech za reálnou sekundu (t1273u). Stupně únavy omezují způsoby pohybu (t1306u), sprintový zásobník je v M03 (t1292u). Vytrvalost = Odolnost (M02). Není tu: výběr cíle a činnosti (M06), hledání trasy.

## Modul `pohyb`

- [x] Rychlosti v metrech za reálnou sekundu odsouhlaseny Janem (t1273u; čísla rychlostí ne)
- [x] Omezení způsobů pohybu podle stupně únavy odsouhlaseno Janem (2026-12-05, t1306u)
- [ ] Pole definice / genetiky / instance odsouhlasena Janem (návrh zapsán; čeká na body 1 a 2)
- [ ] Povinné a volitelné závislosti zapsané (návrh: povinné `identita`, `anatomie`; volitelné `potreby`, `atributy`, `zdravi`, `inventar`; `vnimani` není závislost; čeká na potvrzení grafu)
- [ ] Kadence zapsaná (návrh: `EveryTick`)
- [ ] Rychlosti pro pět tvorů doplněny (reálné chybí: Willage-source; herní čísla Jan; animace Game Art Director; bod 2)
- [ ] Modifikátory rychlosti (povrch, svah, počasí, náklad, zranění) rozhodnuty (bod 3)
- [ ] Dostižení kořisti a výdrž při honičce rozhodnuty (bod 4)
- [ ] Rozhraní popsané v docs a odkázané na typy v C#
- [ ] Implementováno v C# (`cs/Willage.Organism`)
- [ ] Testy zelené
- [ ] Review proti docs (KontrolBot, Willage-ideas)
- [ ] Schváleno Janem a v `main`
