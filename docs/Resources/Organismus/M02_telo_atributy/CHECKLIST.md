# M02 Tělo, rozměry, atributy — checklist

Popis oblasti: [M02_telo_atributy.md](M02_telo_atributy.md). Oblast je jen dokumentace; skutečné moduly jsou `Id` v `ModuleSet` (t1316u). Potřeba pro první entity: ano / slot.

Stav 2026-12-06: Jan rozhodl body 1 až 8 dávky M02 (rozsah polí, škála, `SizeClass`, fasáda, nosnost, první verze anatomie, tabulka bonusů). Pracovní id a závislosti zůstávají návrh; zbylé body jsou v sekci „Otevřené otázky“.

## Modul `anatomie`

- [x] Pole definice / genetiky / instance odsouhlasena Janem (2026-12-06, body 3, 4, 6, 7; pracovní id jsou návrh)
- [ ] Povinné a volitelné závislosti zapsané (návrh: povinná `identita`; čeká na potvrzení)
- [ ] Rozhraní popsané v docs a odkázané na typy v C#
- [ ] Implementováno v C# (`cs/Willage.Organism`)
- [ ] Testy zelené
- [ ] Review proti docs (KontrolBot, Willage-ideas)
- [ ] Schváleno Janem a v `main`

## Modul `atributy`

- [x] Povinnost modulu pro každou entitu odsouhlasena Janem (2026-12-05, t1289u)
- [x] Vlastnictví základních hodnot odsouhlaseno Janem (2026-12-05, t1319u)
- [x] Pole definice / genetiky / instance odsouhlasena Janem (2026-12-06, body 1, 2, 5, 8; pracovní id jsou návrh)
- [ ] Povinné a volitelné závislosti zapsané (návrh: povinná `identita`; čeká na potvrzení)
- [ ] Rozhraní popsané v docs a odkázané na typy v C#
- [ ] Implementováno v C# (`cs/Willage.Organism`)
- [ ] Testy zelené
- [ ] Review proti docs (KontrolBot, Willage-ideas)
- [ ] Schváleno Janem a v `main`
