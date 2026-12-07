# M04 Vnímání — checklist

Popis oblasti: [M04_vnimani.md](M04_vnimani.md). Oblast je jen dokumentace; skutečné moduly jsou `Id` v `ModuleSet` (t1316u). Potřeba pro první entity: ano.

Stav 2026-12-06: rozsah první verze (bod M04-1 B), měřítko i konkrétní herní čísla smyslů, prahů a podezření (bod M04-2, rozhodnuto 2026-12-06 (Jan, DM 06:21, přes Willage-manager)) a vlastník skupiny (bod M04-3 A) jsou rozhodnuté; otáčení tvorů má 8 směrů (2D). Pracovní id polí, závislosti, kadence a povinnost modulu jsou **potvrzeny jako pracovní řešení (Jan 2026-12-06 06:53)**. Schéma vnímání (Jan, t1248–t1257) je odsouhlasené. Čísla skřeta jsou herní, bez zdroje.

## Odsouhlasená hranice

Schéma všímavosti (2026-12-04, t1248–t1257): výstupy a vstupy, ověření překrytím, síla podle hloubky překrytí, podezření místo hodu v každém tiku, tři seznamy ve dvou vrstvách, seznam zájmu, skupina a sdílený poplach, hráčova postava se stejným jádrem. `vnimani` je pro `rozhodovani` volitelná závislost (t1317u). Herní čísla (rádiusy, úhly, procenta, prahy) jsou rozhodnutá (rozhodnuto 2026-12-06 (Jan, DM 06:21, přes Willage-manager)).

## Modul `vnimani`

- [x] Schéma vnímání (výstupy, vstupy, překrytí, podezření, seznamy, seznam zájmu, skupina, hráčova postava) odsouhlaseno Janem (2026-12-04, t1248–t1257; bez čísel)
- [x] `vnimani` je pro `rozhodovani` volitelná závislost (2026-12-05, t1317u)
- [x] Pole definice / genetiky / instance odsouhlasena Janem (rozsah první verze rozhodnutý, bod M04-1 B; pracovní id potvrzena jako pracovní řešení, Jan 2026-12-06 06:53)
- [x] Povinné a volitelné závislosti zapsané (potvrzeno jako pracovní řešení, Jan 2026-12-06 06:53: povinné `identita`, `anatomie`; bez volitelných; `pohyb` není závislost)
- [x] Kadence zapsaná (potvrzeno jako pracovní řešení, Jan 2026-12-06 06:53: `Seconds`, 1 s; pokles podezření podle uplynulého času)
- [x] Čísla smyslů, prahů a podezření pro pět tvorů doplněna (rozhodnuto 2026-12-06 (Jan, DM 06:21, přes Willage-manager), celý návrh Willage-source; skřet herní, bez zdroje)
- [x] Skupina a sdílený poplach: vlastník určen (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M04-3 A: počítá systém světa, `vnimani` poplach jen přijme, trvalé vazby v M09)
- [x] Otáčení tvorů: 8 směrů (2D) (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23); výseč zraku podle `Heading` v M05)
- [ ] Rozhraní popsané v docs a odkázané na typy v C#
- [ ] Implementováno v C# (`cs/Willage.Organism`)
- [ ] Testy zelené
- [ ] Review proti docs (KontrolBot, Willage-ideas)
- [ ] Schváleno Janem a v `main`
