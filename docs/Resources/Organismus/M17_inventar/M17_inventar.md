# M17 Nošení a inventář — `inventar`

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`).

## Účel

Samostatný modul nošení a inventáře pro jakýkoli organismus (vlk nese kořist, veverka zásoby, vesničan batoh); podrobnosti v „Odsouhlasená rozhodnutí“.

## Definice (druh) — `inventar.definice`

Zatím nespecifikováno (návrh polí čeká na diskusi).

## Genetika (individuální korekce) — `inventar.genetika`

Zatím prázdný slot — nic se nekoriguje.

## Instance (herní data jedince) — `inventar.instance`

Zatím nespecifikováno (návrh polí čeká na diskusi).

## Rozhraní

Princip (odsouhlaseno 2026-12-05, Jan, t1303u; viz [Organismus.md](../Organismus.md)): modul má v C# vlastní rozhraní pro definici, genetiku, instanci a výpočet výsledných hodnot. Ostatní systémy s modulem pracují jen přes něj a přes fasádu entity, nikdy přímo s jeho daty.

Co modul nabízí ostatním (jen popis, bez kódu; **návrh, čeká na potvrzení**): co jedinec nese, nosnost (ze síly), případně majetek (jen lidé a inteligentní tvorové).

## Závislosti

Nosnost ze síly (M2). Další závislosti zatím neurčeny.

## Odsouhlasená rozhodnutí

Z `Moduly_navrh.md`:

- **Odsouhlaseno 2026-12-05 (Jan, t1294u):** samostatný modul pro jakýkoli organismus (vlk nese kořist, veverka zásoby, vesničan batoh); nosnost ze síly (M2). Rozšíření **majetek** (vlastnictví, dluhy) jen pro lidi a inteligentní tvory. **Znalosti a dialog** zůstávají v M15, jen pro tvory s dostatečnou inteligencí.

## Návrhy čekající na potvrzení

Zatím žádné samostatné návrhy (viz „Chybějící parametry“ — také návrh, čeká na potvrzení).

## Chybějící parametry

**Návrh, čeká na potvrzení.** Parametry, které skutečný organismus potřebuje a které nejsou ani v Organismu, ani ve `Spolecne` (inspirace: biologie, etologie, DrD, RimWorld, Dwarf Fortress, Crusader Kings; názvy pracovní).

- `Inventory` (sloty, nosnost) — nový; Postava má `Nosnost` jako otevřené `?`. (přesunuto z M15 — inventář je samostatný modul, t1294u)

## Otevřené otázky

Žádné zapsané.

## Podrobný model (přesunuto z Organismu.md)

Z `Organismu.md` sem zatím nic nepatří (modul je zatím jen v návrhu).
