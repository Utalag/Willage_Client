# Skupina: Zbraně

Stav: **kostra**. V kódu nejsou. V navrhovaném pořadí obsahu přicházejí až s nestvůrami.

Skupina **dědí** [kvalitu](../Spolecne/Kvalita_PARAMETRY.md): výchozí výsledek je z poměru dovedností a nářadí; volitelná minihra ho může zvednout nad default, nástroj zastropuje.

## Parametry definice (návrh)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Id` | string | — | snake_case | Stabilní identifikátor. |
| `Nazev` | string | — | — | Zobrazovaný název. |
| `TypPoskozeni` | enum | — | ? | Až bude model boje. |
| `Poskozeni` | ? | — | ? | Číselný model není rozhodnutý. |
| `DosahM` | float | m | ? | Dosah. |
| Recept | vazba | — | — | Typicky `drevo` + kov ze [Surovin](../Suroviny/_PARAMETRY.md). |

## Vazby

- → [Nestvury](../Nestvury/_PARAMETRY.md): poškození a dosah.
- → [Postava](../Postava/_PARAMETRY.md) / [NPC](../NPC/_PARAMETRY.md): držená zbraň.
- ← [Budovy](../Budovy/_PARAMETRY.md): výroba (kovárna).
- ← [Naradi](../Naradi/_PARAMETRY.md): otázka, zda se nářadí smí použít jako zbraň.

## Příklad (návrh, ne rozhodnutí)

Bez konkrétní zbraně, dokud není jasný rozsah boje.

## Otevřené otázky

1. Bude boj v reálném čase, nebo spíš obrana vesnice v noci?
2. Smí se nářadí použít jako zbraň?
