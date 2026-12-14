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

- [ ] **Otevřený bod (Jan 14. 12. 2026):** **Směr pro řez se zdravím (Jan 14. 12. 2026, 09:50):** energetické zásoby jsou v řádu dnů (datum druhu, `EnergyStoreDays`); při dosažení 0 organismus **umírá**; předtím vzniknou **příznaky podvýživy** (postupné postihy). Řeší se později v řezu se zdravím; v M06 řezu 5 se nic z toho neimplementuje (jen příznak `IsStarving` a čtení `EnergyStoreFraction`). **Prahy rezervy (Jan 14. 12. 2026, 09:55):** ve zdravotním řezu dostane každý druh v datech **prahy energetické rezervy**: pod prahem začíná podvýživa, nad prahem obezita. **Rezerva nemá horní strop (Jan 14. 12. 2026, 09:57):** `EnergyStoreDays` je optimální (startovací) rezerva, ne strop; nad prahem obezity (datum druhu) přijdou postihy ve zdravotním řezu; v řezu 5 žádné postihy obezity. **Rozsah (Jan 09:59):** optimum je rozsah (dolní a horní mez ve dnech potřeby, datum druhu) a startovací hodnota; pod dolní mezí podvýživa, nad horní obezita, 0 smrt (PLAN_M06_REZ5.md, 22.10, R5-52). Postihy za hladovění (slabost, ztráta síly a rychlosti, úbytek zdraví) a případná smrt vyhladověním (`RULE.M12.DeathCause`, příčina `hlad`) se MUSÍ dořešit tam, kde vznikne zdraví; v M06 řezu 5 hladovění nemá postih a smrt vyhladověním se nezavádí (`M06_rozhodovani_cinnosti/PLAN_M06_REZ5.md`, sekce 8 a 20.6) **R5-53 (Jan 14. 12. 2026, 10:21): vzorec rezervy ze velikosti a Odolnosti a nesoulad velikostních tříd odloženy do zdravotního řezu** (Jan: zajíc A0, vlk A, laň nebo jelen B, pravidla DrD jelen C; repo: zajíc A, laň A, F chybí).
- [ ] Pole definice / genetiky / instance odsouhlasena Janem
- [ ] Povinné a volitelné závislosti zapsané
- [ ] Rozhraní popsané v docs a odkázané na typy v C#
- [ ] Implementováno v C# (`cs/Willage.Organism`)
- [ ] Testy zelené
- [ ] Review proti docs (KontrolBot, Willage-ideas)
- [ ] Schváleno Janem a v `main`
