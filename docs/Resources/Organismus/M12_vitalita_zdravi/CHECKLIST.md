# M12 Úroveň, vitalita a zdraví — checklist

Popis oblasti: [M12_vitalita_zdravi.md](M12_vitalita_zdravi.md). Oblast je jen dokumentace; skutečné moduly jsou `Id` v `ModuleSet` (t1316u). Potřeba pro první entity: slot.

## Modul `uroven_vitalita`

- [ ] Pole definice / genetiky / instance odsouhlasena Janem
- [ ] Povinné a volitelné závislosti zapsané
- [ ] Rozhraní popsané v docs a odkázané na typy v C#
- [ ] Implementováno v C# (`cs/Willage.Organism`)
- [ ] Testy zelené
- [ ] Review proti docs (KontrolBot, Willage-ideas)
- [ ] Schváleno Janem a v `main`

## Modul `zdravi`

- [ ] **Otevřený bod (Jan 14. 12. 2026):** **Směr pro řez se zdravím (Jan 14. 12. 2026, 09:50):** energetické zásoby jsou v řádu dnů (datum druhu, `EnergyStoreDays`); při dosažení 0 organismus **umírá**; předtím vzniknou **příznaky podvýživy** (postupné postihy). Řeší se později v řezu se zdravím; v M06 řezu 5 se nic z toho neimplementuje (jen příznak `IsStarving` a čtení `EnergyStoreFraction`). **Prahy rezervy (Jan 14. 12. 2026, 09:55):** ve zdravotním řezu dostane každý druh v datech **prahy energetické rezervy**: pod prahem začíná podvýživa, nad prahem obezita. V řezu 5 je rezerva shora omezená `EnergyStoreDays` (strop `Bmax`), takže obezita bude vyžadovat povolit rezervu nad tento strop (otázka pro zdravotní řez, nic se v řezu 5 neimplementuje). postihy za hladovění (slabost, ztráta síly a rychlosti, úbytek zdraví) a případná smrt vyhladověním (`RULE.M12.DeathCause`, příčina `hlad`) se MUSÍ dořešit tam, kde vznikne zdraví; v M06 řezu 5 hladovění nemá postih a smrt vyhladověním se nezavádí (`M06_rozhodovani_cinnosti/PLAN_M06_REZ5.md`, sekce 8 a 20.6)
- [ ] Pole definice / genetiky / instance odsouhlasena Janem
- [ ] Povinné a volitelné závislosti zapsané
- [ ] Rozhraní popsané v docs a odkázané na typy v C#
- [ ] Implementováno v C# (`cs/Willage.Organism`)
- [ ] Testy zelené
- [ ] Review proti docs (KontrolBot, Willage-ideas)
- [ ] Schváleno Janem a v `main`
