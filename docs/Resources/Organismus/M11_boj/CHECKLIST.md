# M11 Boj a zranitelnost — checklist

Popis oblasti: [M11_boj.md](M11_boj.md). Oblast je jen dokumentace; skutečné moduly jsou `Id` v `ModuleSet` (t1316u). Potřeba pro první entity: ne / slot.

## Odsouhlasená hranice

Hranice: boj čte únavu, emoce a atributy přes rozhraní, vlastní hodnoty jiných modulů nemění (t1319u). Bez psychiky nemá strach a útěk z morálky (volitelná závislost, t1317u).

## Modul `boj`

- [ ] Pole definice / genetiky / instance odsouhlasena Janem
- [ ] Povinné a volitelné závislosti zapsané
- [ ] Rozhraní popsané v docs a odkázané na typy v C#
- [ ] Implementováno v C# (`cs/Willage.Organism`)
- [ ] Testy zelené
- [ ] Review proti docs (KontrolBot, Willage-ideas)
- [ ] Schváleno Janem a v `main`
