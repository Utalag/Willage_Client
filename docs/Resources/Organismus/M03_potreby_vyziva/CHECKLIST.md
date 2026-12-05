# M03 Fyziologie, potřeby (fyzické i mentální), výživa — checklist

Popis oblasti: [M03_potreby_vyziva.md](M03_potreby_vyziva.md). Oblast je jen dokumentace; skutečné moduly jsou `Id` v `ModuleSet` (t1316u). Potřeba pro první entity: ano.

Stav 2026-12-06: docs jsou návrh (větev `organismus-m03-docs`), Jan zatím neodsouhlasil pole ani závislosti; otevřené body jsou v sekci „Otevřené otázky“ (1 až 15). Hodnoty pěti referenčních tvorů jsou kostra (většina „chybí“), nic se nevymýšlí.

## Odsouhlasená hranice

Vlastník (t1319u): hlad, žízeň, body únavy, potřeba `Bezpeci`. Únava = uložené body, stupeň a postihy se dopočítávají, sprint je samostatný zásobník. Není tu: emoce a nálada (M10), postihy atributů (M02 je jen dopočítá).

## Modul `potreby`

- [x] Hranice vlastnictví (hlad, žízeň, body únavy, `Bezpeci`) odsouhlasena Janem (2026-12-05, t1319u)
- [x] Stupně únavy, hranice a postihy odsouhlaseny Janem (2026-12-05, t1288u, t1292u, t1306u, t1307u)
- [x] Sazby = základ druhu × modifikátory; mentální potřeby stejnou mechanikou; zvěř zatím `Bezpeci` (+ `SocialniKontakt` u stádových a vlka) (2026-12-05, t1287u)
- [ ] Pole definice / genetiky / instance odsouhlasena Janem (návrh zapsán; čeká na body 1, 3, 4, 6, 7, 9, 10, 12, 13)
- [ ] Povinné a volitelné závislosti zapsané (návrh: povinné `identita`, `atributy`; volitelné `anatomie`, `emoce_nalada`, `socialni_vazby`; čeká na body 8, 9, 10)
- [ ] Kadence zapsaná (návrh: jedna kadence na modul; čeká na bod 8)
- [ ] Čísla sazeb a sprintu pro pět tvorů doplněna (hlad a žízeň chybí; sazby únavy mají návrh z DrD HP s. 77–78). Reálná reference energie a vody od Willage-source je v tabulce jako návrh (2026-12-06)
- [ ] Rozhraní popsané v docs a odkázané na typy v C#
- [ ] Implementováno v C# (`cs/Willage.Organism`)
- [ ] Testy zelené
- [ ] Review proti docs (KontrolBot, Willage-ideas)
- [ ] Schváleno Janem a v `main`

## Modul `vyziva`

- [x] Do zavedení zásobníku trávení jídlo snižuje hlad okamžitě (2026-12-05, t1287u)
- [ ] Pole definice / genetiky / instance odsouhlasena Janem (návrh zapsán; čeká na body 2 a 11)
- [ ] Povinné a volitelné závislosti zapsané (návrh: povinná `potreby`; volitelná `anatomie`; čeká na bod 11)
- [ ] Kadence zapsaná (návrh: `Event`; zásobník trávení až později)
- [ ] Data `DietType`, `DailyEnergyNeedKJ`, `DailyWaterNeedMl`, `StomachCapacityKJ` pro pět tvorů zapsána jako návrh se zdroji od Willage-source (2026-12-06); skřet jen herní návrh; chybí přežití bez potravy a vody u laně a zajíce, hodiny spánku zvířat, kJ větviček, kůry a bukvic
- [ ] Rozhraní popsané v docs a odkázané na typy v C#
- [ ] Implementováno v C# (`cs/Willage.Organism`)
- [ ] Testy zelené
- [ ] Review proti docs (KontrolBot, Willage-ideas)
- [ ] Schváleno Janem a v `main`
