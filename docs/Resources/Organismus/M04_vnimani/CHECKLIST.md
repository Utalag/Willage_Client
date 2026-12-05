# M04 Vnímání — checklist

Popis oblasti: [M04_vnimani.md](M04_vnimani.md). Oblast je jen dokumentace; skutečné moduly jsou `Id` v `ModuleSet` (t1316u). Potřeba pro první entity: ano.

Stav 2026-12-06: docs jsou návrh (větev `organismus-m04-m05-docs`), Jan zatím neodsouhlasil pole ani závislosti; otevřené body jsou v sekci „Otevřené otázky“ (1 až 3). Schéma vnímání (Jan, t1248–t1257) je odsouhlasené bez čísel. Hodnoty pěti referenčních tvorů jsou kostra (smysly „chybí“), nic se nevymýšlí.

## Odsouhlasená hranice

Schéma všímavosti (2026-12-04, t1248–t1257): výstupy a vstupy, ověření překrytím, síla podle hloubky překrytí, podezření místo hodu v každém tiku, tři seznamy ve dvou vrstvách, seznam zájmu, skupina a sdílený poplach, hráčova postava se stejným jádrem. `vnimani` je pro `rozhodovani` volitelná závislost (t1317u). Čísla (rádiusy, úhly, procenta, prahy) neexistují.

## Modul `vnimani`

- [x] Schéma vnímání (výstupy, vstupy, překrytí, podezření, seznamy, seznam zájmu, skupina, hráčova postava) odsouhlaseno Janem (2026-12-04, t1248–t1257; bez čísel)
- [x] `vnimani` je pro `rozhodovani` volitelná závislost (2026-12-05, t1317u)
- [ ] Pole definice / genetiky / instance odsouhlasena Janem (návrh zapsán; čeká na body 1 a 2)
- [ ] Povinné a volitelné závislosti zapsané (návrh: povinné `identita`, `anatomie`; bez volitelných; `pohyb` není závislost; čeká na potvrzení grafu)
- [ ] Kadence zapsaná (návrh: `Seconds`, 1 s; pokles podezření podle uplynulého času)
- [ ] Čísla smyslů, prahů a podezření pro pět tvorů doplněna (chybí; Jan, Willage-source, Game Art Director; body 2)
- [ ] Skupina a sdílený poplach: vlastník určen (bod 3)
- [ ] Rozhraní popsané v docs a odkázané na typy v C#
- [ ] Implementováno v C# (`cs/Willage.Organism`)
- [ ] Testy zelené
- [ ] Review proti docs (KontrolBot, Willage-ideas)
- [ ] Schváleno Janem a v `main`
