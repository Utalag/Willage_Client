# Skupina: Postava

Stav: **kostra**. V konceptu rovné plochy zatím není pohyb postavy (má přijít po ploše a vegetaci). Výška 1,75 m = 7 hj je rozhodnutí z prototypu ostrova (E89, 2026-11-19).

Skupina **dědí** [kvalitu](../Spolecne/Kvalita_PARAMETRY.md): výchozí výsledek je z poměru dovedností a nářadí; volitelná minihra ho může zvednout nad default, nástroj zastropuje.

Dědí také blok [živá bytost](../Spolecne/ZivaBytost_PARAMETRY.md): hlad (a další potřeby), povaha, vlohy, zručnost, statečnost, kladné a záporné vlastnosti.

## Parametry (návrh)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `VyskaM` | float | m | 1,75 (7 hj) | Výška postavy. |
| `Pozice` | Vector3 | m | — | Pozice na terénu (`X`, `Y` z `ITeren.VyskaV`, `Z`). |
| `RychlostMSminus` | float | m/s | ? | Základní rychlost chůze. |
| `DosahM` | float | m | ? | Dosah sběru a práce. |
| Inventář | seznam | — | ? | Nesené předměty (suroviny, produkty rostlin, nářadí, vybavení, zbraně). |
| `Nosnost` | ? | kg / sloty / m³ | ? | Limit inventáře. Model není rozhodnutý. |
| `UrovenPostavy` | int | — | od 1 | Úroveň postavy (ne dovednosti). Dovoluje učit se některá [povolání](Povolani_PARAMETRY.md) a vstupuje do fondů bodů. Jak se získává, doplnit později. |
| Atributy | viz [Atributy](Atributy_PARAMETRY.md) | — | síla, obratnost, odolnost, inteligence, charisma | Inspirace Dračí doupě. Každý má **vlastní fond** dovedností (dočasné pravidlo, 3. 12. 2026). |
| Povolání | viz [Povolání](Povolani_PARAMETRY.md) | — | willageovská, seznam později | Úroveň postavy otevírá učení některých povolání. Dovednosti se učí navíc. Povolání z DrD se nepřebírají. |

## Vazby

- → [Prostredi](../Prostredi/_PARAMETRY.md): pohyb po terénu, později kamera.
- → [Naradi](../Naradi/_PARAMETRY.md), [Vybaveni](../Vybaveni/_PARAMETRY.md), [Zbrane](../Zbrane/_PARAMETRY.md): vybavené sloty.
- → [Suroviny](../Suroviny/_PARAMETRY.md) a [produkty rostlin](../Rostliny/Produkty/_PARAMETRY.md): obsah inventáře.
- → [Atributy](Atributy_PARAMETRY.md): vlastnosti postavy; s `UrovenPostavy` dávají **fondy** bodů po atributech.
- → [Povolání](Povolani_PARAMETRY.md): která povolání smí postava na své úrovni začít učit.
- → [Dovednosti](Dovednosti_PARAMETRY.md): doplňková specializace, recepty, výtěžnost; body z fondu příslušného atributu.
- → [Principy postavy](../Principy/Postava_PRINCIPY.md): souhrn rozhodnutí.
- → [Obchod](../Obchod/_PARAMETRY.md): prodej výrobků, nástrojů a služeb.
- → [Budovy](../Budovy/_PARAMETRY.md): stavba, výroba, sklad.
- ← [Živá bytost](../Spolecne/ZivaBytost_PARAMETRY.md): hlad, povaha, vlohy, zručnost, statečnost, vlastnosti.

## Příklad (návrh, ne rozhodnutí)

Postava vysoká 1,75 m chodí po rovině a v dosahu kácí strom sekerou; do inventáře přijde produkt `drevo`.

## Otevřené otázky

1. Inventář: sloty, hmotnost, objem, nebo kombinace?
2. Počítat rozměry postavy v metrech, nebo v `hj`?
3. Je ve hře jedna ovládaná postava, nebo i přepínání / výprava (brána výprav od úrovně vesnice 10 je starší rozhodnutí, sem zatím nepatří)?
