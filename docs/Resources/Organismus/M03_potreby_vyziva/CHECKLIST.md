# M03 Fyziologie, potřeby (fyzické i mentální), výživa — checklist

Popis oblasti: [M03_potreby_vyziva.md](M03_potreby_vyziva.md). Oblast je jen dokumentace; skutečné moduly jsou `Id` v `ModuleSet` (t1316u). Potřeba pro první entity: ano.

Stav 2026-12-06: Jan odsouhlasil všech 15 bodů dávky M03 (t16u, varianta a, podle doporučení v `organismus-build/m03_otevrene_body.md`); zapsáno v „Odsouhlasená rozhodnutí“. Pracovní id polí a operací zůstávají návrh. Chybí čísla sazeb hladu a žízně pro pět tvorů (návrh připraví Willage-ideas s Willage-source, potvrdí Jan) a velikost `SprintStaminaMax`.

## Odsouhlasená hranice

Vlastník (t1319u): hlad, žízeň, body únavy, potřeba `Bezpeci`. Únava = uložené body, stupeň a postihy se dopočítávají, sprint je samostatný zásobník. Není tu: emoce a nálada (M10), postihy atributů (M02 je jen dopočítá).

## Modul `potreby`

- [x] Hranice vlastnictví (hlad, žízeň, body únavy, `Bezpeci`) odsouhlasena Janem (2026-12-05, t1319u)
- [x] Stupně únavy, hranice a postihy odsouhlaseny Janem (2026-12-05, t1288u, t1292u, t1306u, t1307u)
- [x] Sazby = základ druhu × modifikátory; mentální potřeby stejnou mechanikou; zvěř zatím `Bezpeci` (+ `SocialniKontakt` u stádových a vlka) (2026-12-05, t1287u)
- [x] Pole definice / genetiky / instance odsouhlasena Janem (2026-12-06, t16u, body 1, 3, 4, 6, 7, 9, 10, 12, 13; pracovní id jsou návrh)
- [x] Povinné a volitelné závislosti zapsané (povinné `identita`, `atributy`; volitelné `anatomie`, `emoce_nalada`, `socialni_vazby`; 2026-12-06, t16u, body 9, 10)
- [x] Kadence zapsaná (`CadenceKind.Seconds`, 1 s, podle uplynulého herního času; 2026-12-06, t16u, bod 8)
- [x] Čísla sazeb a sprintu pro pět tvorů doplněna (hlad a žízeň, důsledky pásem a výdrž sprintu: 2026-12-06, t17u; sazby únavy [D3, s. 77–78]: t16u). Rozdělení sazeb na základ a složku z činnosti zatím chybí
- [ ] Rozhraní popsané v docs a odkázané na typy v C#
- [ ] Implementováno v C# (`cs/Willage.Organism`)
- [ ] Testy zelené
- [ ] Review proti docs (KontrolBot, Willage-ideas)
- [ ] Schváleno Janem a v `main`

## Modul `vyziva`

- [x] Do zavedení zásobníku trávení jídlo snižuje hlad okamžitě (2026-12-05, t1287u); zásobník trávení a energie zaveden v řezu 5 M06 (R-2026-12-14-01, RULE.M03.HungerSignal a RULE.M03.StomachEnergyStore), okamžitý převod platí jen pro druhy bez `vyziva`
- [x] Pole definice / genetiky / instance odsouhlasena Janem (2026-12-06, t16u, body 2 a 11; pracovní id jsou návrh)
- [x] Povinné a volitelné závislosti zapsané (povinná `potreby`; volitelná `anatomie`; 2026-12-06, t16u, bod 11)
- [x] Kadence zapsaná (`Event`; zásobník trávení až později; 2026-12-06, t16u, bod 8)
- [ ] Data `DietType`, `DailyEnergyNeedKJ`, `DailyWaterNeedMl`, `StomachCapacityKJ` pro pět tvorů zapsána jako návrh se zdroji od Willage-source (2026-12-06); skřet jen herní návrh; chybí přežití bez potravy a vody u laně a zajíce, hodiny spánku zvířat, kJ větviček, kůry a bukvic
- [ ] Rozhraní popsané v docs a odkázané na typy v C#
- [ ] Implementováno v C# (`cs/Willage.Organism`)
- [ ] Testy zelené
- [ ] Review proti docs (KontrolBot, Willage-ideas)
- [ ] Schváleno Janem a v `main`
