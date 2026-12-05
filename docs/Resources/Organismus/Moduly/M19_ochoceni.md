# M19 Ochočení — `ochoceni`

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`).

## Účel

Osobní vztah jedince k někomu: hranice ochočení, postup, připoutání k osobě, postupné mizení bez péče. Mají ho všechny organismy.

## Definice (druh) — `ochoceni.definice`

`TamingDifficulty` (hranice ochočení druhu).

## Genetika (individuální korekce) — `ochoceni.genetika`

Zatím prázdný slot — nic se nekoriguje.

## Instance (herní data jedince) — `ochoceni.instance`

`TamingProgress`, `Bond` (připoutání k osobě), `IsTamed`.

## Rozhraní

Princip (odsouhlaseno 2026-12-05, Jan, t1303u; viz [Organismus.md](../Organismus.md)): modul má v C# vlastní rozhraní pro definici, genetiku, instanci a výpočet výsledných hodnot. Ostatní systémy s modulem pracují jen přes něj a přes fasádu entity, nikdy přímo s jeho daty.

Co modul nabízí ostatním (jen popis, bez kódu; **návrh, čeká na potvrzení**): hranice a postup ochočení, připoutání k osobě, dotaz „je ochočený“.

## Závislosti

M2, M3, M12; vazba na M9 (vztahy). **První:** ne.

## Odsouhlasená rozhodnutí

Z `Moduly_navrh.md`:

- **Odsouhlaseno 2026-12-05 (Jan, t1296u–t1297u):** M14 se dělí na tři moduly:
  - **M19 `ochoceni`** — mají **všechny** organismy (i lidé, viz stockholmský syndrom), liší se jen hranicí ochočení (pes nízká, vlk a člověk velmi vysoká, bez mozku nedosažitelná). Je to osobní vztah jedince: hranice, postup `TamingProgress`, připoutání `Bond` k osobě, `TamenessDecay` bez péče. Divoký vlk se může výjimečně přidat k hráči. Vazba na M9 vztahy.

Z `TODODodo.md` (odškrtnuté položky):

- [x] `TamingProfile` / `LootProfile` (moduly `ochoceni` / `korist`) — pole navržena

## Návrhy čekající na potvrzení

Zatím žádné samostatné návrhy (viz „Chybějící parametry“ — také návrh, čeká na potvrzení).

## Chybějící parametry

**Návrh, čeká na potvrzení.** Parametry, které skutečný organismus potřebuje a které nejsou ani v Organismu, ani ve `Spolecne` (inspirace: biologie, etologie, DrD, RimWorld, Dwarf Fortress, Crusader Kings; názvy pracovní).

- `TamenessDecay` (ochočení časem mizí bez péče) a `Bond` k jedné osobě — nový; křivka `TamingProgress` je otevřená.
- `TrainingSkills` (příkazy: následuj, hlídej, tahej) a `TrainingCapacity` — nový; kůň, pes, jestřáb.

## Otevřené otázky

- převod DD Ochočenost → `TamingDifficulty`.
- [ ] Převod DD Ochočenost 7 → `TamingDifficulty`; křivka `TamingProgress`

## Podrobný model (přesunuto z Organismu.md)

Původní řádky `Organismus.md` @ `faaac03`: 227–230, 240–241, 293–296, 309, 397–410, 1437–1446. Vlastnictví polí (`Owner`: Species / Genetics / Instance) je v tabulkách u každého pole.

### OrganismDefinition — identita druhu (výřez pro tento modul)

| Id | Name | DataType | Owner | Storage | Unit / Allowed | Description |
| --- | --- | --- | --- | --- | --- | --- |
| `NarocnostOchoceni` | Náročnost ochočení | Enum | Species | stored | `TamingDifficulty` | |
| `PodminkyOchoceni` | Podmínky ochočení | String | Species | stored | | |

### Objekty a vlastnictví (výřez pro tento modul)

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `TamingProfile` | Species (+ Instance progress) | modul `ochoceni` — všechny organismy; liší se hranicí ochočení |

#### TamingProfile (modul `ochoceni`)

Mají ho všechny organismy (i lidé). Práh je hranice ochočení (`TamingThreshold`), ne nepřítomnost modulu: pes nízká, vlk a člověk velmi vysoká, bez mozku nedosažitelná. Divoký vlk se může výjimečně přidat. Data z `Zivocichove` + Spolecne Chov / Tvor.

| Id | Owner | Description |
| --- | --- | --- |
| `TamingDifficulty` | Species | = `NarocnostOchoceni` |
| `TamingConditions` | Species | `PodminkyOchoceni` (text) |
| `TamingThreshold` | Species | hranice ochočení — práh úspěchu, ne nepřítomnost modulu (pes nízká, vlk a člověk velmi vysoká, bez mozku nedosažitelná). Souvisí s `TamingDifficulty` |
| `TamingProgress` | Instance | 0–100 postup ochočení (**doplnit** křivku) |
| `IsTamed` | Instance | boolean |

Po ochočení může druh dostat podmnožinu `HusbandryProfile`.

#### TamingDifficulty

| Enum | Resources |
| --- | --- |
| `AlreadyTame` | `uz_ochocen` |
| `Low` | `nizka` |
| `Medium` | `stredni` |
| `High` | `vysoka` |
| `PracticallyImpossible` | `prakticky_nemozna` |
