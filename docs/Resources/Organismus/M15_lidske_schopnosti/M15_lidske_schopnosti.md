# M15 Lidské schopnosti — `povolani`, `dovednosti`, `znalosti_dialog`

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`).

## Účel

Povolání, dovednosti a fondy, znalosti a kontext pro dialog.

## Definice (druh) — `povolani.definice`

povolání, rozsah dovedností.

## Genetika (individuální korekce) — `povolani.genetika`

Zatím prázdný slot (vzorec dědičnosti je odložen). Navržená korekce, čeká na potvrzení: vrozené vlohy (`Vlohy`).

## Instance (herní data jedince) — `povolani.instance`

úroveň dovedností, plán rozvoje, znalosti. Inventář zůstává v [Vybavení](../../Vybaveni/_PARAMETRY.md) a [Postava](../../Postava/_PARAMETRY.md).

## Rozhraní

Princip (odsouhlaseno 2026-12-05, Jan, t1303u; viz [Organismus.md](../Organismus.md)): modul má v C# vlastní rozhraní pro definici, genetiku, instanci a výpočet výsledných hodnot. Ostatní systémy s modulem pracují jen přes něj a přes fasádu entity, nikdy přímo s jeho daty.

Co modul nabízí ostatním (jen popis, bez kódu; **návrh, čeká na potvrzení**): povolání, dovednosti, znalosti pro dialog (jen tvorové s dostatečnou inteligencí).

## Závislosti

M2, M6, M8, M10. **První:** vesničan (jen `povolani` / zástupná práce).

## Odsouhlasená rozhodnutí

Z `TODODodo.md` (odškrtnuté položky):

- [x] NPC nezná globální stav; do řeči jde výběr, ne surová instance

## Návrhy čekající na potvrzení

Zatím žádné samostatné návrhy (viz „Chybějící parametry“ — také návrh, čeká na potvrzení).

## Chybějící parametry

**Návrh, čeká na potvrzení.** Parametry, které skutečný organismus potřebuje a které nejsou ani v Organismu, ani ve `Spolecne` (inspirace: biologie, etologie, DrD, RimWorld, Dwarf Fortress, Crusader Kings; názvy pracovní).

- `Skills` s úrovní, zkušeností a vášní / sklonem (RimWorld) — nový; fond a plán rozvoje neříkají, co postava ráda dělá.
- `Languages` a `Literacy` — nový; dialog, obchod, čtení.
- `Debts`, `Income`, `Obligations` — nový; ekonomický stav NPC (CK / DF); `Wealth` existuje jen jako osa hierarchie v Organismu.
- `Ambitions` / `Goals` a `Loyalties` — nový; dlouhodobé cíle pro rozhodování a dialog.
- `Fatigue` pracovní × `Burnout` — nový; práce bez odpočinku snižuje výkon.
- `Appearance` (vzhled, charisma) — nový; sociální vliv, obchod (`Prestige` už je osa hierarchie).
- `Housing` / `Home` a `Workplace` — nový; domov a práce NPC jsou v NPC dokumentu, ne v modelu organismu.

## Otevřené otázky

- kam patří inventář (modul, nebo mimo organismus); hranice dialogu a `AI` ([AI_NPC_POZNAMKY](../../AI/AI_NPC_POZNAMKY.md)).
- [ ] Objekty `KnowledgeRecord` / `BeliefState` až s dialogem

## Podrobný model (přesunuto z Organismu.md)

Původní řádky `Organismus.md` @ `faaac03`: 1549–1554, 1575. Vlastnictví polí (`Owner`: Species / Genetics / Instance) je v tabulkách u každého pole.

### Katalogy (ne enumy) (výřez pro tento modul)

Nové položky se přidávají v datech.

| Katalog | Příklady | Poznámka |
| --- | --- | --- |
| `AptitudeCatalog` | vlohy k činnostem / atributům | ZivaBytost `Vlohy` |
