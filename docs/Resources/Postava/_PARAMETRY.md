# Skupina: Postava

Stav: **kostra**. V konceptu rovné plochy zatím není pohyb postavy (má přijít po ploše a vegetaci). Výška 1,75 m = 7 hj je rozhodnutí z prototypu ostrova (E89, 2026-11-19).

Skupina **dědí** [kvalitu](../Spolecne/Kvalita_PARAMETRY.md): výchozí výsledek je z poměru dovedností a nářadí; volitelná minihra ho může zvednout nad default, nástroj zastropuje.

Dědí také blok [živá bytost](../Spolecne/ZivaBytost_PARAMETRY.md): hlad (a další potřeby), povaha, vlohy, zručnost, statečnost, kladné a záporné vlastnosti.

Popisuje se **stejnými moduly** jako NPC (humanoidní skladba, [Popis tvora](../Spolecne/Tvor_PARAMETRY.md), [Moduly](../Spolecne/Moduly_PARAMETRY.md)), jen **podrobněji**, a má **povolání**. Úroveň postavy je v modulu `uroven_vitalita` (obdoba životaschopnosti tvora). Moduly, které se na hráčovu postavu nevztahují (typicky ochočení), se nepřipojují.


## Parametry (návrh)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `VyskaM` | float | m | 1,75 (7 hj) | Výška postavy. |
| `Pozice` | Vector3 | m | — | Pozice na terénu (`X`, `Y` z `ITeren.VyskaV`, `Z`). |
| `RychlostMSminus` | float | m/s | ? | Základní rychlost chůze. |
| `DosahM` | float | m | ? | Dosah sběru a práce. |
| Inventář | seznam | — | ? | Nesené předměty (suroviny, produkty rostlin, nářadí, vybavení, zbraně). |
| `Nosnost` | ? | kg / sloty / m³ | ? | Limit inventáře. Model není rozhodnutý. |
| `UrovenPostavy` | int | — | od 1 | Úroveň postavy (ne dovednosti). V modulu `uroven_vitalita` zatím **1 : 1** s životaschopností tvora. Získává se **zkušenostmi za všemožné činnosti** (nejen boj). Při vzestupu se fond přepočítá a **hráč** rozděluje body do dovedností (P15). Dovoluje učit se některá [povolání](Povolani_PARAMETRY.md) a vstupuje do fondů bodů. |
| `Rasa` | vazba | — | viz [Rasy](Rasy_PARAMETRY.md) | Definice rasy / druhu (anatomie, rozsahy atributů). Instance je oddělená, složená z komponent. Hratelné jsou i **jiné rasy než člověk**. |
| `Presvedceni` | int / pásmo | — | **−100 … +100** | Modul přesvědčení (osa dobro / zlo, pět pásem). Hranice **prozatím schválené** (t1216). Viz [Popis tvora](../Spolecne/Tvor_PARAMETRY.md#přesvědčení). |
| Atributy | viz [Atributy](Atributy_PARAMETRY.md) | — | právě pět: síla, obratnost, odolnost, inteligence, charisma | Každý je **stupeň + bonus** (bonus z tabulky podle stupně; tabulka později, bez čísel). Každý má **vlastní fond** dovedností (dočasné pravidlo, 3. 12. 2026). Ostatní hodnoty se z těchto pěti dopočítávají. |
| Povolání | viz [Povolání](Povolani_PARAMETRY.md) | — | willageovská, seznam později | Úroveň postavy otevírá učení některých povolání. Dovednosti se učí navíc. Povolání z DrD se nepřebírají. |

## Vazby

- → [Prostredi](../Prostredi/_PARAMETRY.md): pohyb po terénu, později kamera.
- → [Naradi](../Naradi/_PARAMETRY.md), [Vybaveni](../Vybaveni/_PARAMETRY.md), [Zbrane](../Zbrane/_PARAMETRY.md): vybavené sloty.
- → [Suroviny](../Suroviny/_PARAMETRY.md) a [produkty rostlin](../Rostliny/Produkty/_PARAMETRY.md): obsah inventáře.
- → [Popis tvora](../Spolecne/Tvor_PARAMETRY.md), [Moduly](../Spolecne/Moduly_PARAMETRY.md): humanoidní skladba; postava = totéž podrobněji + povolání (P12–P15).
- → [Rasy](Rasy_PARAMETRY.md): definice rasy (sdílená s nestvůrami); postava je instance, ne ta definice.
- → [Atributy](Atributy_PARAMETRY.md): stupeň a bonus; s `UrovenPostavy` dávají **fondy** bodů po atributech (u NPC stejné pravidlo, P5 / P15). Ostatní hodnoty se dopočítávají z pěti atributů a tabulek.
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
4. Jaký bude první seznam **hratelných ras**? Viz otevřené u [Ras](Rasy_PARAMETRY.md).
