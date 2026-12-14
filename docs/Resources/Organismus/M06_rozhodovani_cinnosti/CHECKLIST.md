# M06 Chování a rozhodování — checklist

Popis oblasti: [M06_rozhodovani_cinnosti.md](M06_rozhodovani_cinnosti.md). Oblast je jen dokumentace; skutečné moduly jsou `Id` v `ModuleSet` (t1316u). Potřeba pro první entity: ano.

## Modul `rozhodovani`

- [ ] Pole definice / genetiky / instance odsouhlasena Janem
- [ ] Povinné a volitelné závislosti zapsané
- [ ] Rozhraní popsané v docs a odkázané na typy v C#
- [ ] Implementováno v C# (`cs/Willage.Organism`)
- [ ] Testy zelené
- [ ] Review proti docs (KontrolBot, Willage-ideas)
- [ ] Schváleno Janem a v `main`

## Modul `cinnosti`

- [ ] **Otevřený bod pro řez 6 (Jan 14. 12. 2026):** **Směr pro řez se zdravím (Jan 14. 12. 2026, 09:50):** energetické zásoby jsou v řádu dnů (datum druhu, `EnergyStoreDays`); při dosažení 0 organismus **umírá**; předtím vzniknou **příznaky podvýživy** (postupné postihy). Řeší se později v řezu se zdravím; v M06 řezu 5 se nic z toho neimplementuje (jen příznak `IsStarving` a čtení `EnergyStoreFraction`). **Rezerva bez stropu (Jan 14. 12. 2026, 09:57) a rozsah optima (09:59):** `EnergyStoreDays` je optimální (startovací) rezerva; optimum je rozsah (dolní a horní mez ve dnech potřeby, datum druhu); pod dolní mezí podvýživa, nad horní obezita, 0 smrt; v řezu 5 bez postihů. Dále: V řezu 6 (boj, zranění) nebo tam, kde vznikne zdraví, se MUSÍ dořešit postihy za hladovění (slabost, ztráta síly a rychlosti, úbytek zdraví) a případná smrt vyhladověním; v řezu 5 hladovění nemá postih (`PLAN_M06_REZ5.md`, sekce 8 a 20.6) **R5-53 (Jan 14. 12. 2026, 10:21): odloženo do zdravotního řezu** včetně nesouladu velikostních tříd (Jan: zajíc A0, vlk A, laň nebo jelen B, pravidla DrD jelen C; repo: zajíc A, laň A, F chybí).
- [ ] **Plán řezu 5 SCHVÁLEN Janem 2026-12-14 10:21** (`PLAN_M06_REZ5.md`, 22.12): R5-49 A, R5-50 A se S-03, R5-51 A, R5-52 a až d A. Pořadí: 5K, 5A, průběžný audit, 5B, 5C, závěrečný audit; merge jen se souhlasem Jana.
- [ ] Pravidlo vzdání honu (poloměr, doba, únava) rozhodnuto (otevřený bod z herního návrhu M04/M05, Jan 2026-12-06, DM 06:21: patří do M06)
- [ ] Bezpečné vzdálenosti útěku pro pět tvorů potvrzeny (stav simulace + návrh Willage-source: zajíc 20 m, skřet 30 m; čeká na rozhodnutí)
- [ ] Pole definice / genetiky / instance odsouhlasena Janem
- [ ] Povinné a volitelné závislosti zapsané
- [ ] Rozhraní popsané v docs a odkázané na typy v C#
- [ ] Implementováno v C# (`cs/Willage.Organism`)
- [ ] Testy zelené
- [ ] Review proti docs (KontrolBot, Willage-ideas)
- [ ] Schváleno Janem a v `main`
