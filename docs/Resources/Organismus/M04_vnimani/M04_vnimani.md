# M04 Vnímání — `vnimani`

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`).

## Účel

Co entita zjistí (výstupy pach / zvuk / viditelnost, vstupy čich / sluch / zrak), podezření, seznamy.

## Definice (druh) — `vnimani.definice`

`PerceptionProfile`, výchozí whitelist / blacklist.

## Genetika (individuální korekce) — `vnimani.genetika`

Zatím prázdný slot (vzorec dědičnosti je odložen). Navržená korekce, čeká na potvrzení: korekce rádiusů a úhlu.

## Instance (herní data jedince) — `vnimani.instance`

`PerceptionState` (podezření, aktivní vnímání, whitelist / blacklist, seznam zájmu).

## Rozhraní

Princip (odsouhlaseno 2026-12-05, Jan, t1303u; viz [Organismus.md](../Organismus.md)): modul má v C# vlastní rozhraní pro definici, genetiku, instanci a výpočet výsledných hodnot. Ostatní systémy s modulem pracují jen přes něj a přes fasádu entity, nikdy přímo s jeho daty.

Co modul nabízí ostatním (jen popis, bez kódu; **návrh, čeká na potvrzení**): co jedinec vnímá (seznam zájmu, úroveň podezření, dosah smyslů) a jak je vnímatelný pro ostatní (viditelnost, pach, zvuk).

## Závislosti

M1, M2 (velikost → viditelnost), M5 (činnost mění výstupy). **První:** ano.

## Odsouhlasená rozhodnutí

Z `TODODodo.md` (odškrtnuté položky):

- [x] `PerceptionProfile` / `PerceptionState` + seznamy — návrh polí
- [x] `WorldEvent` / `PerceivedEvent` / `KnownEvent` / `InternalEvent`
- [x] Záznam události a kategorie katalogu

Z `Principy_ze_simulace.md` (ověřeno v simulaci, schváleno):

- **Vnímání je zatím zástupný poloměr** (`polomerHledaniM`). Entita mimo něj pro rozhodování neexistuje; uvnitř platí whitelist / blacklist / seznam zájmu. Plné vstupy a výstupy (čich, sluch, zrak, vítr, podezření) čekají na krok `sim-vsimavost` podle [Všímavosti](../../Spolecne/Vsimavost_PARAMETRY.md). **Ověřeno v simulaci (větve `sim-rozhodovani`, `sim-zver`; čísla poloměrů u zvěře jsou návrh k potvrzení).**

Z tabulky „Kde je Organismus širší“ (stav jádra simulace):

| Oblast v Organismu | Stav v jádru |
|---|---|
| Plné vnímání (rádiusy smyslů, fáze podezření, vítr) | Jen `polomerHledaniM` |

## Návrhy čekající na potvrzení

Zatím žádné samostatné návrhy (viz „Chybějící parametry“ — také návrh, čeká na potvrzení).

## Chybějící parametry

**Návrh, čeká na potvrzení.** Parametry, které skutečný organismus potřebuje a které nejsou ani v Organismu, ani ve `Spolecne` (inspirace: biologie, etologie, DrD, RimWorld, Dwarf Fortress, Crusader Kings; názvy pracovní).

- Per smysl: `SmellSensitivity`, `HearingSensitivity`, `NightVision`, `ColorVision`, `PeripheralVision`, `Touch` / `Vibration` — nový; dnes jen rádius a úhel, druhy vidí různě.
- `LightLevelModifier` (den / noc / soumrak) a `Camouflage` — nový; viditelnost se skládá ze světla a krytí.
- `ScentTrailDecay` (stopa pachu) a `TrackVisibility` (stopy) — nový; sledování, lov podle stopy (pozdější větev).
- `SensoryFatigue` / `AlertnessCost` — nový; aktivní soustředění má stát výdrž a blokuje činnost.
- `ReactionTimeS` — nový; rychlost reakce na podnět rozhoduje o útěku a boji.

## Otevřené otázky

- čísla rádiusů, prahy `AwarenessPhase`, kdo smí událost převést na `PerceivedEvent`.
- [ ] Čísla rádiusů / úhlů / % pro vlk, jelen, kur
- [ ] Prahy `AwarenessPhase` a vzorec síly podnětu
- [ ] Vzorec priority `InterestList`
- [ ] Kdo smí událost převést z World na Perceived (práh vnímání)

## Podrobný model (přesunuto z Organismu.md)

Původní řádky `Organismus.md` @ `faaac03`: 1004–1052, 1054, 1239–1264, 1507–1510, 1549–1554, 1572. Vlastnictví polí (`Owner`: Species / Genetics / Instance) je v tabulkách u každého pole.

### Vnímání — všímavost

Stav: **návrh polí** ze [Vsimavost_PARAMETRY](../../Spolecne/Vsimavost_PARAMETRY.md). Modul `vnimani` (fáze 2), **stejné jádro** u všech živých bytostí; u zvěře jiné parametry.

#### Species — `PerceptionProfile`

| Id | Typ | Význam |
| --- | --- | --- |
| `SmellOutputRadius` | Float | výstup pachu |
| `SoundOutputRadius` | Float | výstup zvuku |
| `VisibilityBase` | Float | výstup viditelnosti (velikost × pohyb × světlo × krytí — vzorec později) |
| `SmellInputRadius` | Float | vstup čichu |
| `HearingInputRadius` | Float | vstup sluchu |
| `VisionAngleDeg` | Float | zrak — úhel výseče; **za zády nevidí** |
| `VisionRange` | Float | zrak — dosah |
| `PassiveAwareness` | Float | pasivní % (číslo později) |
| `ActiveAwarenessBonus` | Float | bonus aktivního soustředění; blokuje jinou činnost |
| `DefaultWhitelistRules` | List | druh/skupina → klid |
| `DefaultBlacklistRules` | List | druh/skupina → ohrožení |

Čísla rádiusů / úhlů / % **doplnit později** (Spolecne bez čísel).

#### Instance — `PerceptionState`

| Id | Typ | Význam |
| --- | --- | --- |
| `Suspicion` | Float | ukazatel podezření (plní podněty, časem klesá) |
| `AwarenessPhase` | Enum | `Calm` / `Suspicious` / `Detected` — **computed** z prahů |
| `IsActiveSensing` | Boolean | aktivní všímavost |
| `Whitelist` | List | entity/druhy — reakce klid |
| `Blacklist` | List | entity/druhy — ohrožení |
| `InterestList` | List | cíle `{TargetId, Priority, IsActive}` podle potřeb |
| `OutputModifiers` | Object | korekce činností (plížení, běh) + vítr z Prostředí |

**Ověření:** podnět vznikne jen při překrytí výstupu A se vstupem B (pach↔čich, zvuk↔sluch, viditelnost↔zrak). Síla roste s hloubkou překrytí.

**Seznamy:** určují **reakci**, ne to, zda se vnímání počítá. Whitelist neplní podezření; nezařazený normálně; blacklist zrychleně. Dvě vrstvy: výchozí druhové + výjimky jedince. Paměť / vztahy posouvají jedince mezi seznamy.

**InterestList:** priorita ze síly potřeby × hodnoty cíle × vzdálenosti (váhy později). Příležitost cestou + paměť rozdělaného cíle.

**Stádovost:** skupina v rádiusu soudržnosti jako dočasná entita s nebezpečností (Zivocichove); poplach sdílený — vazba na Social.Groups.

#### Doplnit

- Konkrétní čísla profilů (vlk, jelen, kur…)
- Vzorec visibility a síly podnětu
- Prahy `AwarenessPhase`
- Vzorec priority InterestList

### Události a reakce

Stav: **návrh polí**. Entita nereaguje na to, co nemohla zjistit.

| Druh | Význam |
| --- | --- |
| `WorldEvent` | stalo se ve světě |
| `PerceivedEvent` | jedinec to zaznamenal (vnímání) |
| `KnownEvent` | dozvěděl se to od jiného |
| `InternalEvent` | uvnitř organismu (bolest, kritický hlad) |

#### Záznam

| Id | Typ | Význam |
| --- | --- | --- |
| `EventId` | Reference | `EventCatalog` |
| `WorldTime` | Integer (long) | herní sekundy |
| `ActorId` | Reference? | kdo vyvolal |
| `TargetId` | Reference? | koho se týká |
| `LocationId` | Reference? | kde |
| `Intensity` | Float | síla |
| `Severity` | Float | závažnost |
| `Context` | Object | doplněk |

Kategorie katalogu (ne enum na každou větu): Biological, Feeding, Environmental, Shelter, Social, Relationship, Group, Reproduction, Threat, Activity, PlayerInteraction, Communication.

#### AwarenessPhase

Dopočítané z `Suspicion`: `Calm`, `Suspicious`, `Detected`.

### Katalogy (ne enumy) (výřez pro tento modul)

Nové položky se přidávají v datech.

| Katalog | Příklady | Poznámka |
| --- | --- | --- |
| `EventCatalog` | PredatorDetected, FoodFound, … | kategorie, ne věta = enum |
