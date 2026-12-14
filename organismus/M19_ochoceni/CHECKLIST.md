# M19 Ochočení — checklist

Popis oblasti: [M19_ochoceni.md](M19_ochoceni.md). Oblast je jen dokumentace; skutečné moduly jsou `Id` v `ModuleSet` (t1316u). Potřeba pro první entity: ne.

## Odsouhlasená hranice

Hranice (t1322u): jen `TamingProgress`, `TamingThreshold`, `TamenessDecay`; při dosažení prahu vytvoří vazbu „pán“ v M09. Ochočení má každý organismus, `TamingThreshold` nahrazuje `IntelligenceGate`. Není tu: `Bond` ani skóre vztahu (M09).

## Modul `ochoceni`

- [ ] Pole definice / genetiky / instance odsouhlasena Janem
- [ ] Povinné a volitelné závislosti zapsané
- [ ] Rozhraní popsané v docs a odkázané na typy v C#
- [ ] Implementováno v C# (`cs/Willage.Organism`)
- [ ] Testy zelené
- [ ] Review proti docs (KontrolBot, Willage-ideas)
- [ ] Schváleno Janem a v `main`
