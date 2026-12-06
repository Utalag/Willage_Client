# M06 Chování a rozhodování — `rozhodovani`, `cinnosti`

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`).

## Účel

Z potřeb a situace vybrat záměr (`rozhodovani`) a vykonat ho (`cinnosti`).

## Definice (druh) — `rozhodovani.definice`

`InstinctProfile`, seznam činností a zájmů druhu, váhy.

## Genetika (individuální korekce) — `rozhodovani.genetika`

Zatím prázdný slot (vzorec dědičnosti je odložen). Navržená korekce, čeká na potvrzení: korekce vah.

## Instance (herní data jedince) — `rozhodovani.instance`

`BehaviorState` (aktuální aktivita, cíl, zbývající čas).

## Rozhraní

Princip (odsouhlaseno 2026-12-05, Jan, t1303u; viz [Organismus.md](../Organismus.md)): modul má v C# vlastní rozhraní pro definici, genetiku, instanci a výpočet výsledných hodnot. Ostatní systémy s modulem pracují jen přes něj a přes fasádu entity, nikdy přímo s jeho daty.

Co modul nabízí ostatním (jen popis, bez kódu; **návrh, čeká na potvrzení**): aktuální záměr a činnost; modul přebírá potřeby, vnímání a preference jako vstup a nabízí volbu záměru a jeho průběh.

## Závislosti

M3, M4, M5, M7; později M8, M10. **První:** ano. Pravidlo povinných / volitelných závislostí: [Organismus.md](../Organismus.md#závislosti-modulů) (t1317u). Příklad (odsouhlaseno): `vnimani` je pro `rozhodovani` volitelná — bez ní rozhodování nevidí hrozby.

## Odsouhlasená rozhodnutí

Z `TODODodo.md` (odškrtnuté položky):

- [x] Kontrakt rozhodování: jedna `Action` (pipeline ano)

Z `Principy_ze_simulace.md` (ověřeno v simulaci, schváleno):

- **Priorita (užitek) = síla potřeby (lineární, 0–1) × hodnota cíle × hyperbolický faktor vzdálenosti** `1 / (1 + d / d½)`, kde `d½` je `polovicniVzdalenostM` druhu. **Ověřeno v simulaci (větev `sim-rozhodovani`, schváleno t1270u).** `Rozhodovani/Uzitek.cs`, `Rozhodovani/SestaveniKandidatu.cs`, `Profily/PravidloZajmu.cs`.
- **Závazek a hystereze proti kmitání záměru.** Při zvolení se uloží `SkoreZvoleni`; záměr se drží, dokud vlastní skóre neklesne uspokojováním potřeby. Aktuální cíl zůstává kandidátem (aby se při stejném skóre nepřeskakovalo). Odložený hlavní záměr se po krátké činnosti vrací. **Ověřeno v simulaci (větev `sim-rozhodovani`; opravy ve `sim-npc` a `sim-zver`).** `Rozhodovani/ZamerKomponenta.cs`, `Rozhodovani/HodnoceniZameru.cs`.
- **Útěk a lov.** Útěk končí v bezpečné vzdálenosti uvnitř poloměru vnímání (jinak zvíře kmitá). Lov: plížení, honička, po dostižení právě jedno z **smrt, nebo útěk živá**; po neúspěchu pauza (`pauzaPoNeuspechuS`, u vlka 600 herních s). Šance dostižení je z hashe (u vlka 0,5, čeká na potvrzení). Mrtvola a kořist zatím nejsou — smrt ruší entitu, hlad lovce klesne hned. **Ověřeno v simulaci (větev `sim-cinnosti`, rozsah t1256 / t1257; produkční profily a opravy honičky ve `sim-zver`).** `Cinnosti/UtikatCinnost.cs`, `Cinnosti/LovitCinnost.cs`.

## Návrhy čekající na potvrzení

Zatím žádné samostatné návrhy (viz „Chybějící parametry“ — také návrh, čeká na potvrzení).

## Chybějící parametry

**Návrh, čeká na potvrzení.** Parametry, které skutečný organismus potřebuje a které nejsou ani v Organismu, ani ve `Spolecne` (inspirace: biologie, etologie, DrD, RimWorld, Dwarf Fortress, Crusader Kings; názvy pracovní).

- `RiskTolerance` / `Boldness` a `DecisionNoise` — nový; individuální rozdíly v rozhodování, jinak se dva jedinci chovají stejně.
- `InterruptCost` / `CommitmentStrength` (minimální doba závazku) — nový; ověřený princip z jádra potřebuje parametr v modelu.
- `ActivityBudget` (čas na pastvu, odpočinek, bdělost za den) — nový; ethogram zvěře, dnes jen `ActivityPeriod`.
- `TerritoryRadius` / `TerritoryMarkingRate` — nový; teritorium je v katalogu Needs jen název.
- `ForagingStrategy` (hledání, past, lov ze zálohy, pastva) — nový; liší druhy predátorů a sběračů.
- `PlayTendency` / `ExplorationDrive` jako uložená hodnota — nový; hra a zkoumání jsou v Organismu jen názvy potřeb (`Play`, `Stimulation`).

## Otevřené otázky

- pořadí činností při konfliktu potřeb; minimální sada činností; typ cíle (entita / bod / skupina).
- [ ] Pořadí činností, když se potřeby bijí
- [ ] Minimální sada aktivit zvěře (potrava, voda, útěk, stádo, odpočinek, migrace)
- [ ] Typ cíle aktivity (entita, bod, skupina)
- [ ] Číselné váhy až po scénáři „samotný jelen“
- [ ] Pravidlo vzdání honu (poloměr, doba, únava). Zapsáno z herního návrhu M04/M05, který Jan schválil 2026-12-06 (DM 06:21, přes Willage-manager): fyzika dostižení z M05 (bod M05-4 A) na přímé linii **vždy skončí dostižením**; skutečný vlk uspěje jen v ~20 % honů na jelena (12 z 60, Nelson & Mech 1993). Pravidlo patří do M06, v M04 a M05 není. Čeká na návrh a potvrzení (poloměr, doba, únava).
- [ ] Bezpečná vzdálenost útěku (pole M06, musí být menší než vnímání). Stav jádra simulace: laň 30 m, zajíc 25 m, vlk 30 m, člověk 35 m, skřet chybí. V témže schváleném návrhu Willage-source je k M06 návrh změnit zajíce na 20 m a doplnit skřeta 30 m. Samotná čísla M06 tímto ještě nejsou rozhodnutá.

## Podrobný model (přesunuto z Organismu.md)

Původní řádky `Organismus.md` @ `faaac03`: 932–965, 967, 1321–1367, 1369, 1549–1554, 1561–1562. Vlastnictví polí (`Owner`: Species / Genetics / Instance) je v tabulkách u každého pole.

### Behavior — datový model

Stav: **kostra**. Katalog: [katalog níže](../Spolecne.md#katalog-parametrů) — Behavior jako výstupní vrstva (DecisionMaking zatím ne).

Behavior je **co jedinec dělá**. Není to Need, Emotion ani Relationship.
Hunting uspokojuje Hunger; Play uspokojuje Stimulation.

### Objekty

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `InstinctProfile` | Species | váhy položek `InstinctCatalog` (lov, úkryt, migrace, hnízdění, …) |
| `BehaviorState` | Instance | aktuální aktivita (`BehaviorCatalog` id), cíl (`TargetId` / místo), zbývající čas |
| `DecisionInput` | computed | Needs + Emotions + Mood + Relationships + Perception + Memory → výběr aktivity |

Rozhodování má kontrakt v [Vyhodnocení a akce](#vyhodnocení-a-akce): výstup = jedna `Action`. Číselné váhy se nepíší, dokud neprojde scénář „samotný jelen“.

`Pozice` (`Vector3`, metry) patří instanci ve světě, ne druhu. Až bude napojení na Prostředí.

### Enum vs katalog

| | |
| --- | --- |
| Katalog | `BehaviorCatalog` (Eat, Drink, Hunt, Escape, Explore, Groom, …), `InstinctCatalog` |
| Enum | ne pro seznam činností |

Konfliktní jednání (ústup, souboj, …) jsou `ConflictResolution` v [Social](../M09_socialni_vazby/M09_socialni_vazby.md#social--datový-model); Behavior je provede.

### Doplnit

- Priorita, když se potřeby bijí (zvíře ≠ NPC žebříček)
- Zjednodušená sada činností zvěře (t1180): potrava, voda, útěk, stádo, odpočinek, migrace
- Co je cíl aktivity (entita, bod, skupina)

### Vyhodnocení a akce

Stav: **kontrakt**. Číselné váhy rozhodování **ne**. Pathfinding **ne**.

Tok: svět → `WorldEvent` → vnímání → `PerceivedEvent` / `KnownEvent` → appraisal → paměť, emoce, znalost → motivace (preference + potřeby + vztahy) → jedna `Action` → svět.

`WorldQuery` se ptá světa, neukládá jeho kopii:

| Dotaz | Výsledek |
| --- | --- |
| potrava | kandidáti; pořadí = přípustnost (`DietType`, `Jed*`, hlad) pak `FoodPreferences` |
| voda | nejbližší zdroj |
| úkryt | kandidáti podle `ShelterPreference`; `HomeSite` má přednost, když je bezpečný |
| stádo | členové v dosahu soudržnosti |
| predátor | poslední `PerceivedEvent` hrozby |
| útěk | směr od hrozby, průchodnost z `ITeren` |

#### `Action`

Napojené na `BehaviorState` — druhý stav nevzniká.

| Id | Význam |
| --- | --- |
| `ActionId` | `BehaviorCatalog` |
| `TargetId` | cíl |
| `TargetType` | entita / místo / skupina |
| `Preconditions` | kdy smí začít |
| `Duration` | plánovaná délka |
| `Progress` | postup |
| `Interruptible` | lze přerušit |
| `Outcome` | výsledek |
| `Effects` | změny stavů a události |

Startovní akce: hledat vodu, pít, jíst, odpočívat, utéct, následovat stádo.

`MovementConfig` druhu (skupina, pohyblivost, vytrvalost, manévrování) zůstává. Instance nese cíl pohybu a přerušení. Průchodnost jen z `ITeren` (`JeNaPlose`, výška). Trasu nepočítáme.

#### Kostry (bez čísel)

| Oblast | Co je pojmenované |
| --- | --- |
| `LifeCycle` | řídí přechody `LifeStage`; zdraví, bolest, termo, dýchání, vylučování, smrt = odkazy, ne vzorce |
| Společnost | vznik a rozpad skupiny, vůdce, teritorium vs domov vs home range, spolupráce |
| Ekosystém | `PopulationState`, `SpeciesInteraction`, potravní řetězec, sezóna — mimo instanci |
| Runtime | scheduler (co se počítá jak často), LOD detail / zjednodušení / populace, offline Δt |
| NPC znalost | hranice, ne dialog: `KnowledgeRecord`, `BeliefState`, kontext a záměr rozhovoru. NPC **nezná** globální stav světa. Do řeči jde jen **AI Context** (osobnost, vztah k hráči, emoce, nálada, potřeby, známé události, cíle, znalosti) — ne surový `OrganismInstance` |

### Katalogy (ne enumy) (výřez pro tento modul)

Nové položky se přidávají v datech.

| Katalog | Příklady | Poznámka |
| --- | --- | --- |
| `BehaviorCatalog` | Eat, Drink, Hunt, Escape, Explore, Groom | |
| `InstinctCatalog` | Hunting, Hiding, Migration, Nesting | |
