# Skupina: Postava

Stav: **kostra**. V konceptu rovné plochy zatím není pohyb postavy (má přijít po ploše a vegetaci). Výška 1,75 m = 7 hj je rozhodnutí z prototypu ostrova (E89, 2026-11-19).

Skupina **dědí** [kvalitu](../Spolecne/Kvalita_PARAMETRY.md): výsledek práce je *f*(dovednosti, kvalita nářadí, herní skóre činnosti, volitelně kvalita vstupu); nástroj výsledek zastropuje.

## Parametry (návrh)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `VyskaM` | float | m | 1,75 (7 hj) | Výška postavy. |
| `Pozice` | Vector3 | m | — | Pozice na terénu (`X`, `Y` z `ITeren.VyskaV`, `Z`). |
| `RychlostMSminus` | float | m/s | ? | Základní rychlost chůze. |
| `DosahM` | float | m | ? | Dosah sběru a práce. |
| Inventář | seznam | — | ? | Nesené předměty (suroviny, produkty rostlin, nářadí, vybavení, zbraně). |
| `Nosnost` | ? | kg / sloty / m³ | ? | Limit inventáře. Model není rozhodnutý. |

## Vazby

- → [Prostredi](../Prostredi/_PARAMETRY.md): pohyb po terénu, později kamera.
- → [Naradi](../Naradi/_PARAMETRY.md), [Vybaveni](../Vybaveni/_PARAMETRY.md), [Zbrane](../Zbrane/_PARAMETRY.md): vybavené sloty.
- → [Suroviny](../Suroviny/_PARAMETRY.md) a [produkty rostlin](../Rostliny/Produkty/_PARAMETRY.md): obsah inventáře.
- → [Dovednosti](Dovednosti_PARAMETRY.md): specializace, recepty, výtěžnost.
- → [Obchod](../Obchod/_PARAMETRY.md): prodej výrobků, nástrojů a služeb.
- → [Budovy](../Budovy/_PARAMETRY.md): stavba, výroba, sklad.

## Příklad (návrh, ne rozhodnutí)

Postava vysoká 1,75 m chodí po rovině a v dosahu kácí strom sekerou; do inventáře přijde produkt `drevo`.

## Otevřené otázky

1. Inventář: sloty, hmotnost, objem, nebo kombinace?
2. Počítat rozměry postavy v metrech, nebo v `hj`?
3. Je ve hře jedna ovládaná postava, nebo i přepínání / výprava (brána výprav od úrovně vesnice 10 je starší rozhodnutí, sem zatím nepatří)?
