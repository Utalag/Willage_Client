# Organismus

Obecný datový model živého organismu, ze kterého jde složit jakýkoli tvor (zvěř, člověk, nestvůra, sliz). Simulace (`Willage.Sim`) je důkaz funkčnosti a zdroj poznatků, model neomezuje. Tento soubor je jen **rozcestník**; vlastní model je rozdělen do modulů ve složkách `M01_identita/` až `M20_chov/` a ladí se po modulech zvlášť.

Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage): dokumentace oblastí je ve složkách `M01_identita/` až `M20_chov/`; každá složka má popis oblasti a `CHECKLIST.md`. Společné části jsou v [Spolecne.md](Spolecne.md).

Janova rozhodnutí k Organismu jsou souhrnně v [ROZHODNUTI.md](ROZHODNUTI.md).

Odsouhlaseno 2026-12-05 (Jan, t1282u, t1283u): model je obecný organismus, skládaný z modulů; seznam modulů a rozložení parametrů se v čase ladí a moduly mohou přibývat.

## Tři skupiny dat

Odsouhlaseno 2026-12-05 (Jan):

| Skupina | Co to je | Objekt |
| --- | --- | --- |
| **Definice druhu** | definice entity; sdílená, neměnná, JSON profil | `OrganismDefinition` |
| **Genetika** | individuální korekce vůči druhu; vrozené, po celý život stejné; zatím prázdný slot | `OrganismGenetics` |
| **Instance jedince** | herní data; měnící se stav (v simulaci komponenty) | `OrganismInstance` |

## Modul a entita

- **Modul** nese všechny tři skupiny dat: `<Modul>.definice`, `<Modul>.genetika`, `<Modul>.instance` (odsouhlaseno 2026-12-05, Jan, t1285u).
- **Entita** je sada modulů (`ModuleSet`); navazuje na [Moduly](../docs/Resources/Spolecne/Moduly_PARAMETRY.md) a [Tvor](../docs/Resources/Spolecne/Tvor_PARAMETRY.md) ve `Spolecne`. Katalog modulů se nekopíruje.
- **Efektivní hodnota** = definice upravená genetikou (+ případně získaná zkušenost).

## Princip implementace

Odsouhlaseno 2026-12-05 (Jan, t1303u): každý modul má v C# vlastní rozhraní (definice, genetika, instance a výpočet výsledných hodnot). Ostatní systémy (simulace, boj, UI) pracují s organismem jen přes tato rozhraní a přes fasádu entity, nikdy přímo s daty modulu. Navazuje na `ModuleSet` ve [Spolecne/Moduly](../docs/Resources/Spolecne/Moduly_PARAMETRY.md).

## Hierarchie: oblast, modul, datový blok, rozhraní

Odsouhlaseno 2026-12-05 (Jan, t1316u). Čtyři úrovně:

- **Oblast** (M01–M20) — jen orientace v dokumentaci, v kódu nic nedělá.
- **Modul** — jeden záznam v `ModuleSet` (např. `potreby`); má vlastní rozhraní, definici / genetiku / instanci a konfiguraci, zapíná se samostatně.
- **Datový blok** — část dat uvnitř modulu (např. `HungerState`), zvenku nepřístupný.
- **Rozhraní** — veřejný kontrakt modulu; jen přes něj a fasádu entity pracují simulace, boj a UI.

Příklad: oblast M03 má dvě rozhraní `IPotreby` a `IVyziva`; sliz může mít `potreby` bez `vyziva`.

## Závislosti modulů

Odsouhlaseno 2026-12-05 (Jan, t1317u). Každý modul deklaruje povinné a volitelné závislosti na jiných modulech. Chybí-li povinný, entita se nesestaví a chyba nastane už při načtení druhu (ne za běhu). Chybí-li volitelný, modul pracuje s menším kontextem (příklad: `rozhodovani` bez `vnimani` nevidí hrozby; `boj` bez psychiky nemá strach / útěk z morálky). Pořadí výpočtu se odvodí ze závislostí.

Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage):

- Povinné závislosti se kontrolují už při **načtení definice druhu**, ne až při sestavení entity (`Compose`). Druh s chybějící povinnou závislostí se nenačte.
- **Cyklus** v grafu závislostí je chyba, i když vede přes volitelnou závislost.
- Modul `identita` (M01) je **povinný pro každou entitu**. Sada modulů bez něj se nesestaví a druh bez něj se nenačte.

Ukládání a načítání má každý modul vlastní. Modul chybějící ve starém uložení dostane výchozí hodnoty z definice druhu. Uložená entita obsahuje jen seznam svých modulů a jejich data; při načtení se sestaví jen tyto moduly.

## Úložiště

Odsouhlaseno 2026-12-05 (Jan, t1318u): zatím JSON a in-memory paměť, později databáze na serveru.

**Návrh, čeká na potvrzení:** přístup k úložišti za rozhraním `IEntityStore`.

## Vlastnictví hodnot

Odsouhlaseno 2026-12-05 (Jan, t1319u). Každou hodnotu vlastní právě jeden modul; jen ten ji ukládá a mění. Ostatní ji čtou přes rozhraní, nebo vyvolají definovanou operaci (např. `PridejUnavu(body)`).

| Hodnota | Vlastník |
| --- | --- |
| hlad, žízeň, body únavy, potřeba `Bezpeci` | `potreby` (M03) |
| emoce (strach), nálada (stres), rysy (bázlivost) | psychika (M10) |
| základní hodnoty atributů | `atributy` (M02); postihy z únavy jen čte a dopočítá výslednou hodnotu, neukládá |
| náklonnost, důvěra, strach vůči jedinci | `socialni_vazby` (M09) |

Strach z vlka = emoce v psychice; potřeba bezpečí v `potreby` z ní roste.

## Časování modulů

Odsouhlaseno 2026-12-05 (Jan, t1321u). Pevný deterministický tik 10 Hz zůstává. Každý modul má vlastní frekvenci:

- **událost** — vnímání hrozby, zásah v boji, úlek
- **každý tik** — pohyb, provádění činnosti
- **~1 s** — potřeby, rozhodování, emoce
- **~10 herních minut** — fyziologie, únava, nálada, vztahy, zapomínání
- **herní hodina–den** — růst, stárnutí, rozmnožování, populace

Intervaly jsou pracovní čísla k ladění. Pomalé výpočty se rozkládají mezi tiky.

Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage): pomalá úroveň se posouvá z ~herní minuty na **~10 herních minut**, aby se nepřekrývala s úrovní ~1 s. Při `TimeScale` 60 je herní minuta ≈ 1 s reálného času (10 tiků), takže by obě úrovně běžely stejně často. 10 herních minut ≈ 100 tiků. Číslo je dál pracovní.

## Hranice vůči oblasti Resources

Odsouhlaseno 2026-12-05 (Jan, t1320u). M14 `korist` si nechá jen stav těla po smrti (čerstvost, poškození) a potenciál částí druhu. Katalog materiálů, postupy získávání (Extraction, Decomposition, Processing), výtěžnost a zachování hmoty patří do samostatné oblasti [Resources](../docs/Resources/Resources/README.md) (vedle Organismu). Dovednosti a nářadí jsou společné systémy (dovednosti postavy: M15). Výsledná šarže patří do skladu / inventáře. Crafting je samostatný systém. Strom i ruda jdou stejným postupem; potenciál dodá jejich definice.

## Vztahy a ochočení

Odsouhlaseno 2026-12-05 (Jan, t1322u). Vztah v M09 = typ vazby (více najednou: rodič, potomek, sourozenec, partner, člen smečky/stáda, známý, pán) + hodnocení (tři skóre náklonnost, důvěra, strach; postavení ve skupině samostatná osa) + konflikt (žádný, rivalita, nepřátelství, otevřený konflikt), kombinovatelný s jakoukoli vazbou. `Bond` z M19 je hrana v M09 typu „pán“ (vysoká náklonnost a důvěra). M19 má jen `TamingProgress`, `TamingThreshold`, `TamenessDecay` a při dosažení hranice vytvoří vazbu v M09. Detail: [M09](M09_socialni_vazby/M09_socialni_vazby.md), [M19](M19_ochoceni/M19_ochoceni.md).

## Moduly

Sloupec „#“ je **oblast** dokumentace (M01–M20) — v kódu nic nedělá. Skutečný modul je `Id` v `ModuleSet`. Sloupec „První“ = potřeba pro první entity (laň, zajíc, vlk, vesničan): ano / slot / ne.

| # | Modul | `Id` v `ModuleSet` | Soubor | První |
| --- | --- | --- | --- | --- |
| M01 | Identita a skupiny | `identita` | [M01_identita.md](M01_identita/M01_identita.md) | ano |
| M02 | Tělo, rozměry, atributy | `anatomie`, `atributy` | [M02_telo_atributy.md](M02_telo_atributy/M02_telo_atributy.md) | ano / slot |
| M03 | Fyziologie, potřeby (fyzické i mentální), výživa | `potreby`, `vyziva` | [M03_potreby_vyziva.md](M03_potreby_vyziva/M03_potreby_vyziva.md) | ano |
| M04 | Vnímání | `vnimani` | [M04_vnimani.md](M04_vnimani/M04_vnimani.md) | ano |
| M05 | Pohyb | `pohyb` | [M05_pohyb.md](M05_pohyb/M05_pohyb.md) | ano |
| M06 | Chování a rozhodování | `rozhodovani`, `cinnosti` | [M06_rozhodovani_cinnosti.md](M06_rozhodovani_cinnosti/M06_rozhodovani_cinnosti.md) | ano |
| M07 | Preference a návyky | `preference`, `rozvrh` | [M07_preference_rozvrh.md](M07_preference_rozvrh/M07_preference_rozvrh.md) | slot / ano |
| M08 | Paměť | `pamet` | [M08_pamet.md](M08_pamet/M08_pamet.md) | ne |
| M09 | Sociální vztahy | `socialni_vazby` | [M09_socialni_vazby.md](M09_socialni_vazby/M09_socialni_vazby.md) | slot |
| M10 | Psychika | `povaha_rysy`, `emoce_nalada`, `presvedceni` | [M10_psychika.md](M10_psychika/M10_psychika.md) | slot |
| M11 | Boj a zranitelnost | `boj` | [M11_boj.md](M11_boj/M11_boj.md) | ne / slot |
| M12 | Úroveň, vitalita a zdraví | `uroven_vitalita`, `zdravi` | [M12_vitalita_zdravi.md](M12_vitalita_zdravi/M12_vitalita_zdravi.md) | slot |
| M13 | Rozmnožování a dědičnost | `rozmnozovani` | [M13_rozmnozovani.md](M13_rozmnozovani/M13_rozmnozovani.md) | ne |
| M14 | Kořist | `korist` | [M14_korist.md](M14_korist/M14_korist.md) | ne |
| M15 | Lidské schopnosti | `povolani`, `dovednosti`, `znalosti_dialog` | [M15_lidske_schopnosti.md](M15_lidske_schopnosti/M15_lidske_schopnosti.md) | vesničan |
| M16 | Magie (odloženo) | `magie` | [M16_magie.md](M16_magie/M16_magie.md) | ne |
| M17 | Nošení a inventář | `inventar` | [M17_inventar.md](M17_inventar/M17_inventar.md) | — |
| M18 | Rodokmen a osobní historie | `historie` | [M18_historie.md](M18_historie/M18_historie.md) | — |
| M19 | Ochočení | `ochoceni` | [M19_ochoceni.md](M19_ochoceni/M19_ochoceni.md) | ne |
| M20 | Chov | `chov` | [M20_chov.md](M20_chov/M20_chov.md) | ne |

M14 (kořist), M19 (ochočení) a M20 (chov) vznikly rozdělením původního M14 (odsouhlaseno t1296u–t1297u). M16 (magie) je odloženo, zůstává rezervované `Id` (t1293u). M17 a M18 jsou nové moduly (t1294u, t1295u).

## Další dokumenty

- [ROZHODNUTI.md](ROZHODNUTI.md) — chronologický soupis Janových rozhodnutí k Organismu (kdy, co, varianty, stav, jak vrátit).
- [Spolecne.md](Spolecne.md) — to, co nepatří jednomu modulu: schéma polí, vlastnictví hodnoty, mapování na `Spolecne/*`, principy běhu, hranice vůči Resources, přejmenování `Animal*` → `Organism*`.
- [Principy_ze_simulace.md](Principy_ze_simulace.md) — ověřené principy z jádra `Willage.Sim`.
- [Resources](../docs/Resources/Resources/README.md) — samostatná oblast materiálů a postupů (hranice vůči M14, t1320u); podrobný návrh později.
- [TODODodo.md](TODODodo.md) — hlavní seznam otevřených otázek.
- [Moduly_navrh.md](Moduly_navrh.md) — záznam diskuse o modulech (platná rozhodnutí jsou ve složkách `Mxx_*/`); obsahuje i příklady sad modulů pro laň, zajíce, vlka, vesničana a nestvůru.
