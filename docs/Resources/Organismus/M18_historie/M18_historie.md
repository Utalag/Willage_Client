# M18 Rodokmen a osobní historie — `historie`

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`).

## Účel

Rodokmen a osobní historie jedince; podrobnosti v „Odsouhlasená rozhodnutí“.

## Definice (druh) — `historie.definice`

Zatím nespecifikováno (návrh polí čeká na diskusi).

## Genetika (individuální korekce) — `historie.genetika`

Zatím prázdný slot — nic se nekoriguje.

## Instance (herní data jedince) — `historie.instance`

`Generation` (přesunuto z M1, t1300u); rodokmen a záznam událostí života — podrobná pole zatím nespecifikována.

## Rozhraní

Princip (odsouhlaseno 2026-12-05, Jan, t1303u; viz [Organismus.md](../Organismus.md)): modul má v C# vlastní rozhraní pro definici, genetiku, instanci a výpočet výsledných hodnot. Ostatní systémy s modulem pracují jen přes něj a přes fasádu entity, nikdy přímo s jeho daty.

Co modul nabízí ostatním (jen popis, bez kódu; **návrh, čeká na potvrzení**): rodokmen (rodiče, potomci, rod původu) a objektivní záznam klíčových událostí života.

## Závislosti

Vazby (z odsouhlaseného rozhodnutí): M13 (rodiče → genetika), M9 (příbuzenství jako vazba), M12 (příčina smrti), M15 (povolání); od M8 (paměť) se liší tím, že odkazuje na záznamy historie.

## Odsouhlasená rozhodnutí

Z `Moduly_navrh.md`:

- **Odsouhlaseno 2026-12-05 (Jan, t1295u):** jeden modul — **rodokmen** (rodiče, potomci, generace, rod / smečka původu) a **osobní historie** (objektivní záznam klíčových událostí života: narození a místo, zranění, uloveno / přežitý útok, povolání, vztahy, příčina smrti).
- Rozdíl od paměti (M8): historie = co se objektivně stalo, nezapomíná se; paměť = co si jedinec pamatuje, může zkreslit a zapomenout a odkazuje na záznamy historie.
- Vazby: M13 (rodiče → genetika), M9 (příbuzenství jako vazba), M12 (příčina smrti), M15 (povolání).

## Návrhy čekající na potvrzení

Zatím žádné samostatné návrhy (viz „Chybějící parametry“ — také návrh, čeká na potvrzení).

## Chybějící parametry

**Návrh, čeká na potvrzení.** Parametry, které skutečný organismus potřebuje a které nejsou ani v Organismu, ani ve `Spolecne` (inspirace: biologie, etologie, DrD, RimWorld, Dwarf Fortress, Crusader Kings; názvy pracovní).

Zatím nezapsány.

## Otevřené otázky

Žádné zapsané.

## Podrobný model (přesunuto z Organismu.md)

Původní řádky `Organismus.md` @ `faaac03`: 248–251, 256. Vlastnictví polí (`Owner`: Species / Genetics / Instance) je v tabulkách u každého pole.

### OrganismIdentity — jedinec (výřez pro tento modul)

| Id | Name | DataType | Owner | Storage | Unit / Allowed | Description |
| --- | --- | --- | --- | --- | --- | --- |
| `Generation` | Generace | Integer | Instance | stored | ≥ 0 | |
