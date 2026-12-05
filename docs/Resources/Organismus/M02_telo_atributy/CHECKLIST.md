# M02 Tělo, rozměry, atributy — checklist

Popis oblasti: [M02_telo_atributy.md](M02_telo_atributy.md). Oblast je jen dokumentace; skutečné moduly jsou `Id` v `ModuleSet` (t1316u). Potřeba pro první entity: ano / slot.

Stav 2026-12-06: docs jsou návrh (větev `organismus-m02-docs`), Jan zatím neodsouhlasil pole ani závislosti; otevřené body jsou v sekci „Otevřené otázky“.

## Modul `anatomie`

- [ ] Pole definice / genetiky / instance odsouhlasena Janem (návrh zapsán; čeká na body 3, 4, 7)
- [ ] Povinné a volitelné závislosti zapsané (návrh: povinná `identita`; čeká na potvrzení)
- [ ] Rozhraní popsané v docs a odkázané na typy v C#
- [ ] Implementováno v C# (`cs/Willage.Organism`)
- [ ] Testy zelené
- [ ] Review proti docs (KontrolBot, Willage-ideas)
- [ ] Schváleno Janem a v `main`

## Modul `atributy`

- [x] Povinnost modulu pro každou entitu odsouhlasena Janem (2026-12-05, t1289u)
- [x] Vlastnictví základních hodnot odsouhlaseno Janem (2026-12-05, t1319u)
- [ ] Pole definice / genetiky / instance odsouhlasena Janem (návrh zapsán; čeká na body 1, 2, 5, 8)
- [ ] Povinné a volitelné závislosti zapsané (návrh: povinná `identita`; čeká na potvrzení)
- [ ] Rozhraní popsané v docs a odkázané na typy v C#
- [ ] Implementováno v C# (`cs/Willage.Organism`)
- [ ] Testy zelené
- [ ] Review proti docs (KontrolBot, Willage-ideas)
- [ ] Schváleno Janem a v `main`
