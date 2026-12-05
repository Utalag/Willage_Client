# Organismus

Obecný datový model živého organismu, ze kterého jde složit jakýkoli tvor (zvěř, člověk, nestvůra, sliz). Simulace (`Willage.Sim`) je důkaz funkčnosti a zdroj poznatků, model neomezuje. Tento soubor je jen **rozcestník**; vlastní model je rozdělen do modulů ve složce [Moduly/](Moduly/) a ladí se po modulech zvlášť.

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
- **Entita** je sada modulů (`ModuleSet`); navazuje na [Moduly](../Spolecne/Moduly_PARAMETRY.md) a [Tvor](../Spolecne/Tvor_PARAMETRY.md) ve `Spolecne`. Katalog modulů se nekopíruje.
- **Efektivní hodnota** = definice upravená genetikou (+ případně získaná zkušenost).

## Princip implementace

Odsouhlaseno 2026-12-05 (Jan, t1303u): každý modul má v C# vlastní rozhraní (definice, genetika, instance a výpočet výsledných hodnot). Ostatní systémy (simulace, boj, UI) pracují s organismem jen přes tato rozhraní a přes fasádu entity, nikdy přímo s daty modulu. Navazuje na `ModuleSet` ve [Spolecne/Moduly](../Spolecne/Moduly_PARAMETRY.md).

## Hierarchie: oblast, modul, datový blok, rozhraní

Odsouhlaseno 2026-12-05 (Jan, t1316u). Čtyři úrovně:

- **Oblast** (M01–M20) — jen orientace v dokumentaci, v kódu nic nedělá.
- **Modul** — jeden záznam v `ModuleSet` (např. `potreby`); má vlastní rozhraní, definici / genetiku / instanci a konfiguraci, zapíná se samostatně.
- **Datový blok** — část dat uvnitř modulu (např. `HungerState`), zvenku nepřístupný.
- **Rozhraní** — veřejný kontrakt modulu; jen přes něj a fasádu entity pracují simulace, boj a UI.

Příklad: oblast M03 má dvě rozhraní `IPotreby` a `IVyziva`; sliz může mít `potreby` bez `vyziva`.

## Moduly

Sloupec „#“ je **oblast** dokumentace (M01–M20) — v kódu nic nedělá. Skutečný modul je `Id` v `ModuleSet`. Sloupec „První“ = potřeba pro první entity (laň, zajíc, vlk, vesničan): ano / slot / ne.

| # | Modul | `Id` v `ModuleSet` | Soubor | První |
| --- | --- | --- | --- | --- |
| M01 | Identita a skupiny | `identita` | [M01_identita.md](Moduly/M01_identita.md) | ano |
| M02 | Tělo, rozměry, atributy | `anatomie`, `atributy` | [M02_telo_atributy.md](Moduly/M02_telo_atributy.md) | ano / slot |
| M03 | Fyziologie, potřeby (fyzické i mentální), výživa | `potreby`, `vyziva` | [M03_potreby_vyziva.md](Moduly/M03_potreby_vyziva.md) | ano |
| M04 | Vnímání | `vnimani` | [M04_vnimani.md](Moduly/M04_vnimani.md) | ano |
| M05 | Pohyb | `pohyb` | [M05_pohyb.md](Moduly/M05_pohyb.md) | ano |
| M06 | Chování a rozhodování | `rozhodovani`, `cinnosti` | [M06_rozhodovani_cinnosti.md](Moduly/M06_rozhodovani_cinnosti.md) | ano |
| M07 | Preference a návyky | `preference`, `rozvrh` | [M07_preference_rozvrh.md](Moduly/M07_preference_rozvrh.md) | slot / ano |
| M08 | Paměť | `pamet` | [M08_pamet.md](Moduly/M08_pamet.md) | ne |
| M09 | Sociální vztahy | `socialni_vazby` | [M09_socialni_vazby.md](Moduly/M09_socialni_vazby.md) | slot |
| M10 | Psychika | `povaha_rysy`, `emoce_nalada`, `presvedceni` | [M10_psychika.md](Moduly/M10_psychika.md) | slot |
| M11 | Boj a zranitelnost | `boj` | [M11_boj.md](Moduly/M11_boj.md) | ne / slot |
| M12 | Úroveň, vitalita a zdraví | `uroven_vitalita`, `zdravi` | [M12_vitalita_zdravi.md](Moduly/M12_vitalita_zdravi.md) | slot |
| M13 | Rozmnožování a dědičnost | `rozmnozovani` | [M13_rozmnozovani.md](Moduly/M13_rozmnozovani.md) | ne |
| M14 | Kořist | `korist` | [M14_korist.md](Moduly/M14_korist.md) | ne |
| M15 | Lidské schopnosti | `povolani`, `dovednosti`, `znalosti_dialog` | [M15_lidske_schopnosti.md](Moduly/M15_lidske_schopnosti.md) | vesničan |
| M16 | Magie (odloženo) | `magie` | [M16_magie.md](Moduly/M16_magie.md) | ne |
| M17 | Nošení a inventář | `inventar` | [M17_inventar.md](Moduly/M17_inventar.md) | — |
| M18 | Rodokmen a osobní historie | `historie` | [M18_historie.md](Moduly/M18_historie.md) | — |
| M19 | Ochočení | `ochoceni` | [M19_ochoceni.md](Moduly/M19_ochoceni.md) | ne |
| M20 | Chov | `chov` | [M20_chov.md](Moduly/M20_chov.md) | ne |

M14 (kořist), M19 (ochočení) a M20 (chov) vznikly rozdělením původního M14 (odsouhlaseno t1296u–t1297u). M16 (magie) je odloženo, zůstává rezervované `Id` (t1293u). M17 a M18 jsou nové moduly (t1294u, t1295u).

## Další dokumenty

- [Moduly/Spolecne.md](Moduly/Spolecne.md) — to, co nepatří jednomu modulu: schéma polí, vlastnictví hodnoty, mapování na `Spolecne/*`, principy běhu, hranice vůči Resources, přejmenování `Animal*` → `Organism*`.
- [Principy_ze_simulace.md](Principy_ze_simulace.md) — ověřené principy z jádra `Willage.Sim`.
- [TODODodo.md](TODODodo.md) — hlavní seznam otevřených otázek.
- [Moduly_navrh.md](Moduly_navrh.md) — záznam diskuse o modulech (platná rozhodnutí jsou v `Moduly/`); obsahuje i příklady sad modulů pro laň, zajíce, vlka, vesničana a nestvůru.
