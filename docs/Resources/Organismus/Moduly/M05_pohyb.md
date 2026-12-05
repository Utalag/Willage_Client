# M05 Pohyb — `pohyb`

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`).

## Účel

Přesun, útěk, průchodnost; konfigurace skupiny pohybu.

## Definice (druh) — `pohyb.definice`

`MovementGroup`, pohyblivost, vytrvalost, manévrování, rychlosti.

## Genetika (individuální korekce) — `pohyb.genetika`

Zatím prázdný slot (vzorec dědičnosti je odložen). Navržená korekce, čeká na potvrzení: násobič rychlosti / vytrvalosti.

## Instance (herní data jedince) — `pohyb.instance`

cíl pohybu, aktuální způsob (chůze / běh / plížení).

## Rozhraní

Princip (odsouhlaseno 2026-12-05, Jan, t1303u; viz [Organismus.md](../Organismus.md)): modul má v C# vlastní rozhraní pro definici, genetiku, instanci a výpočet výsledných hodnot. Ostatní systémy s modulem pracují jen přes něj a přes fasádu entity, nikdy přímo s jeho daty.

Co modul nabízí ostatním (jen popis, bez kódu; **návrh, čeká na potvrzení**): způsoby pohybu a jejich rychlosti, průchodnost pro druh, stav výdrže při sprintu.

## Závislosti

M2 (končetiny, hmotnost), M3 (únava). **První:** ano.

## Odsouhlasená rozhodnutí

Z `TODODodo.md` (odškrtnuté položky):

- [x] `MovementConfig` + `CombatSnapshot` + `VitalityLevel` 1:1 (ze Spolecne Tvor) — pole navržena
- [x] `WorldQuery` + `Action` na `BehaviorState`; `MovementConfig` druhu zůstává

Z `Principy_ze_simulace.md` (ověřeno v simulaci, schváleno):

- **Pohyb v metrech za reálnou sekundu** (chůze, běh, plížení v profilu druhu). **Ověřeno v simulaci (větve `sim-prostor`, `sim-cinnosti`).**

## Návrhy čekající na potvrzení

Zatím žádné samostatné návrhy (viz „Chybějící parametry“ — také návrh, čeká na potvrzení).

## Chybějící parametry

**Návrh, čeká na potvrzení.** Parametry, které skutečný organismus potřebuje a které nejsou ani v Organismu, ani ve `Spolecne` (inspirace: biologie, etologie, DrD, RimWorld, Dwarf Fortress, Crusader Kings; názvy pracovní).

- `SprintStaminaPool` a `RecoveryRate` (anaerobní výdrž pro sprint) — nový; zvěř má krátký sprint a pak vyčerpání, `Endurance` je jediné číslo.
- `MaxSpeedBySurface` (voda, sníh, bahno, svah) — nový; průchodnost je binární, pohyb má záležet na povrchu.
- `TurnRate` / `Agility` — nový; zatáčení a uhýbání při honičce.
- `ClimbAbility`, `SwimAbility`, `JumpAbility` — nový; skupina pohybu je jediný štítek.
- `EnergyCostPerMeter` (cena pohybu podle hmotnosti a rychlosti) — nový; napojení pohybu na únavu a hlad.
- `MigrationRange` / `HomeRange` — nový; dosah procházky a sezónní přesun, teritorium je jinde nepopsané.

## Otevřené otázky

- čísla pohyblivosti / vytrvalosti; vztah DD hodnot k rychlostem v m/s.
- [ ] Čísla pohyblivosti / vytrvalosti; preset zranitelnosti „zvíře“
- [ ] Průchodnost z `ITeren`; pathfinding ne
- [ ] Startovní akce: voda, pití, jídlo, odpočinek, útěk, stádo

## Podrobný model (přesunuto z Organismu.md)

Původní řádky `Organismus.md` @ `faaac03`: 293–296, 307, 332–340, 501–502, 507, 1549–1554, 1577. Vlastnictví polí (`Owner`: Species / Genetics / Instance) je v tabulkách u každého pole.

### Objekty a vlastnictví (výřez pro tento modul)

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `MovementConfig` | Species | konfigurace modulu `pohyb`: skupina, pohyblivost, vytrvalost, manévrování |

#### MovementConfig (modul `pohyb`)

| Id | Description |
| --- | --- |
| `MovementGroup` | humanoid / zvěř / letec / vodní / … |
| `Mobility` | pohyblivost (DD „Pohyblivost“) |
| `Endurance` | vytrvalost pohybu ≠ fyziologická Energie |
| `Maneuvering` | jen letec / vodní |

### Doplnit (výřez pro tento modul)

- Pohyblivost, Vytrvalost, Bojovnost, Ochočenost 7 → `TamingDifficulty`

### Katalogy (ne enumy) (výřez pro tento modul)

Nové položky se přidávají v datech.

| Katalog | Příklady | Poznámka |
| --- | --- | --- |
| `MovementGroupCatalog` | zvěř, humanoid, letec, vodní | konfigurace `pohyb` |
