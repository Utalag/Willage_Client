# Zadání kódu M04 — `vnimani` (pro cloud agenta)

Větev práce: založ novou větev **z `main` `1a525f2`** (M02 + M03 už jsou v `main`; tento hash je kódová základna, ze které větvíš). Navrhovaný název: `organismus-m04-vnimani`. M05 (`pohyb`) na M04 **formálně nezávisí** a naopak (odsouhlasený zlom cyklu); oba moduly lze implementovat na oddělených větvích nebo na jedné, ale **nesmí** vzniknout závislost typů mezi `vnimani` a `pohyb`.

Zadání vychází z [M04_vnimani.md](M04_vnimani.md) (**horní část**: Účel, Definice, Instance, Jak vnímání funguje, Tabulka dat, Rozhraní, Závislosti a časování, Odsouhlasená rozhodnutí). Historický „Podrobný model“ dole a věty typu „čísla / převod se doplní později“ ber jen tam, kde je horní část a tabulka dat výslovně potvrzují; **platí herní čísla a vzorec z „Tabulky dat“** (rozhodnuto 2026-12-06, Jan, DM 06:21). Zdrojový podklad pro orientaci (mimo repo, do klienta ho nekopíruj): `mechaniky/organismus-m04-m05-herni-navrh.md` (Willage-source).

Toto zadání **jen implementuj**. Cloud agenta nespouštěj znovu, do `main` nemergeuj, nepushuj na `main`. Žádné GitHub Actions ani CI. Docs (`*.md` ve složkách M01 až M06) **neměň**; nesrovnalost nebo mezeru napiš do README modulu jako otevřenou.

Nejdřív **prostuduj existující kód** na `main` `1a525f2` (`cs/Willage.Organism`: `IOrganismModule`, `ModuleSet`, `ModuleGraph`, `OrganismFacade`, `OrganismDefinition`, `ComposeException` / `ComposeError`, `ModuleCadence`, `ModuleIds`, `ModuleDescriptor`, M01 `IIdentity` / `IdentityModule` / `SpeciesIdentity`, M02 `IAnatomy` / `IAttributes`, M03 `IPotreby` / `PotrebyModule` / `SpeciesNeeds`, testy a `ReferenceCreatures`). Nepřepisuj, co už existuje. Teprve potom piš kód.

## Cíl

Doplnit obecný model organismu o modul M04 `vnimani`:

- definice druhu (rádiusy smyslů, úhel zraku, všímavost, výchozí seznamy, prahy a sazby podezření);
- instance jedince (podezření, fáze, aktivní vnímání, výjimky seznamů, seznam zájmu);
- čisté výpočty překrytí a síly podnětu, plnění a poklesu podezření a výseče zraku — tak, aby šly testovat **bez systému světa a bez Godotu**;
- operace, kterými ostatní systémy stav mění (jen vlastník ukládá).

Výsledek musí jít složit s M01 a M02 (a volitelně M03) přes `OrganismFacade` / `OrganismDefinition`, bez drátování na konkrétní druhy v produkčním kódu. Hráčova postava má **stejné jádro** vnímání (t1253) — žádná zvláštní větev v produkčním kódu.

## Rozsah

### V rozsahu

- Typy a rozhraní `IPerception` / `PerceptionModule` / `SpeciesPerception` (vzor `IIdentity` / `IdentityModule` / `SpeciesIdentity` a M03 `IPotreby` / `PotrebyModule` / `SpeciesNeeds`). Jména typů doplňuje implementace; tato anglická jména jsou pracovní, drž se jich, ať je styl knihovny jednotný.
- Profil druhu se všemi odsouhlasenými poli a herními čísly z tabulky dat (včetně šesti odchylek od lineárního pravidla).
- Stav jedince: `Suspicion` 0–100, dopočtená `AwarenessPhase` (`Calm` / `Suspicious` / `Detected`) s hysterezí, `IsActiveSensing`, dvě vrstvy seznamů (výchozí pravidla druhu + výjimky jedince), seznam zájmu.
- Čisté funkce (např. `StimulusRules`): `s = 1 − d / R_eff`, `R_eff` podle smyslu, `dS/dt`, výseč zraku proti úhlu směru těla, vztah `GetRelation`. Systém světa je v této knihovně **zastoupený testem**, který tyto funkce volá; mřížku entit 8 m a seskupování stáda **neimplementuj**.
- Operace: `AddSuspicion`, `SetActiveSensing`, `AddToWhitelist`, `AddToBlacklist`, `RemoveFromLists`, `SetInterest`. Dotazy: `GetPerceived`, `GetEffectiveOutputs(activity)`, `GetEffectiveInputs`, `AwarenessPhase`, `Suspicion`, `SuspicionSource`, `GetRelation`.
- Kontext výpočtu výstupů je činnost (`PerceptionActivity`) jako argument, **ne** jako formální závislost na `pohyb`. Vítr se v první verzi **ignoruje** (v API není násobič větru).
- Úprava `OrganismDefinition` / `ModuleIds` / `OrganismFacade` jen tam, kde je to nutné (stejný vzor jako u `SpeciesNeeds`).
- Testovací data pěti tvorů v `ReferenceCreatures` (identita, anatomie, atributy a potřeby z `1a525f2` beze změny; k tomu profil vnímání).
- Aktualizace `cs/Willage.Organism/README.md` a XML komentářů (česky).

### Mimo rozsah

- **Systém světa:** prostorová mřížka, výběr dvojic v dosahu, výpočet skupin a sdíleného poplachu (M04-3 A). Knihovna jen přijme poplach jako `AddSuspicion`. Vzorec nebezpečnosti skupiny a rádiusy soudržnosti patří do M09 / systému světa, čísla čekají — nic z toho zde neimplementuj a nevymýšlej.
- **Vítr a světlo** v první verzi nejsou (M04-1 B): vítr se ignoruje (žádný násobič v API), `LightLevelModifier`, infravidění skřeta, kamufláž a krytí se nezavádějí.
- **Bezpečná vzdálenost útěku** není pole M04 (patří do M06). Čísla ze simulace (laň 30 m, zajíc 25 m, vlk 30 m, člověk 35 m) ani návrh Willage-source (zajíc 20 m, skřet 30 m) do tohoto modulu **nedávej**.
- **Vzdání honu** patří do M06. V M04 není.
- Zástupný poloměr `PlaceholderRadiusM` / `polomerHledaniM` **končí**; první verze používá rádiusy smyslů. Pole nezaváděj.
- Grafika a ladění: kresba výseče / kružnice vnímání, póza „zvedne hlavu“ při `Suspicious`, plížení laně a zajíce (zpomalená chůze se sníženým tělem). To **neblokuje jádro** — v kódu M04 nic z toho nedělej, v README jen zmiň jako mimo rozsah.
- Paměť (M08), sociální vazby (M09), emoce (M10), rozhodování a činnosti (M06): žádné nové moduly. Seznamy posouvá jen operace (`AddToWhitelist` …); prioritu zájmu **nepočítáš** z potřeb (váhy „později“, výpočet patří M06). Délka „krátké věci“ je parametr bez čísla — neimplementuj.
- Genetika (`vnimani.genetika`) je prázdný slot, nic nevytvářej.
- Stopa pachu (`ScentTrailDecay`), viditelnost stop, únava smyslů, `ReactionTimeS`, `NightVision`, `ColorVision`, `Touch`.
- Infrastruktura událostí (`WorldEvent` / `PerceivedEvent` na event busu): v knihovně zatím není (stejně jako v M03). Fázi a zdroj podezření čti z instancí; typ záznamu podnětu pro testy a `GetPerceived` smí existovat, ale žádný bus, žádné katalogové enumy na každou větu.
- Merge do `main`, GitHub Actions, NuGet, Godot, nové produktové rozhodování za Jana.

## Závazná rozhodnutí (Jan, 2026-12-04 až 2026-12-06)

1. **M04-1 B** (2026-12-06, 04:23 Europe/Prague): první verze je vnímání podle schématu (výstupy a vstupy, podezření a tři fáze, seznamy ve dvou vrstvách, seznam zájmu), **bez větru a světla**. Vítr se v1 ignoruje (v API není násobič větru).
2. **M04-2** a herní čísla (2026-12-06, 06:21 Europe/Prague): dosahy jsou herní hodnoty v měřítku scény; platí **celý** herní návrh Willage-source. Dosahy smyslů × 0,25, čich (vstup) × 0,125, včetně šesti odchylek (zrak laně 40 m a zajíce 35 m, zrak vlka 150 m, čich zajíce 18 m, čich člověka 3 m a skřeta 4 m). Čísla skřeta jsou herní, bez zdroje. Reálná data a DrD jsou jen reference, do vzorců je neber.
3. **M04-3 A** (2026-12-06, 04:23): skupinu a sdílený poplach počítá **systém světa**; `vnimani` poplach jen přijme (`AddSuspicion`). Trvalé vazby zůstávají v M09.
4. **Otáčení 8 směrů (2D)** (2026-12-06, 04:23): výseč zraku se ladí podle směru těla. 8 směrů je zobrazení / diskretizace `Heading`, **ne** omezení úhlu zorného pole (člověk 200° zůstává 200°).
5. **Schéma** (t1248–t1257): podnět jen při překrytí výstupu se vstupem (pach↔čich, zvuk↔sluch, viditelnost↔zrak); síla roste s hloubkou překrytí; podezření místo hodu v tiku; fáze klid / podezření / zjištěno; whitelist podezření neplní, nezařazený normálně, blacklist zrychleně; seznamy určují reakci, ne to, zda se vnímání počítá; hráč má stejné jádro.
6. **Pracovní id polí, graf závislostí, kadence a povinnost modulu** jsou **pracovní řešení, Jan potvrdil k použití**. Použij je tak, jak jsou v docs a v tomto zadání, nepřekládej a nevymýšlej jiná. Nejsou blokující otevřenou otázkou.
7. **Hranice vlastnictví** (t1319u, stejný princip jako M03): uložené hodnoty mění jen tento modul; ostatní čtou přes rozhraní nebo volají operaci.
8. **Závislosti** (pracovní řešení, Jan potvrdil k použití): povinné `identita`, `anatomie`; žádné volitelné modulové závislosti. `pohyb` **není** závislost (zlom cyklu). Režim pohybu, poloha a směr jdou argumentem výpočtu (systém světa / test).
9. **Kadence** (pracovní řešení, Jan potvrdil k použití): `CadenceKind.Seconds`, 1 s — `ModuleCadence.EverySeconds(1)`. Pokles a plnění podezření podle uplynulého času z `LastUpdateTick` (ne podle FPS). Operace běží kdykoli.
10. **Povinnost modulu** (pracovní řešení, Jan potvrdil k použití): `vnimani` je povinný pro tvory, kteří reagují na okolí (všechny první entity); entita bez vnímání (příklad: kámen) ho mít nemusí. Pro `rozhodovani` je `vnimani` volitelná závislost (t1317u) — modul `rozhodovani` zde nevzniká.

## Veřejné rozhraní, Id, vlastnictví, závislosti, kadence

### Id modulů a povinnost

- `ModuleIds.Perception = "vnimani"` (const vedle stávajících `Identity`, `Anatomy`, `Attributes`, `Needs`, `Nutrition`). Id z docs se nepřekládá.
- Deklarace: povinné závislosti `identita`, `anatomie` (`ModuleIds.Identity`, `ModuleIds.Anatomy`). Volitelné: žádné.
- `OrganismDefinition.Load`: přidej volitelný argument `SpeciesPerception? perception = null` a stejnou kontrolu jako u `SpeciesNeeds` (deklarace bez definice / definice bez deklarace / chybí povinná `anatomie`, když je `vnimani` v sadě).
- `OrganismDefinition.Compose` a `OrganismFacade.Compose` rozšíř jen o nezbytné kontroly (stejný vzor: instance musí odpovídat definici druhu). Fasáda nemá počítat překrytí sama.

### Vlastněné hodnoty (klíče `snake_case`)

Pracovní klíče (Jan potvrdil k použití): uložené stavy instance, například `suspicion`, `is_active_sensing`, a kolekce výjimek / zájmu. Dopočtené hodnoty (`AwarenessPhase`, efektivní vstupy a výstupy, `GetPerceived`) se **neukládají** a do `OwnedValues` nepatří. Přesný seznam klíčů drž konzistentní se stylem M03 (`hunger`, `fatigue_points`, …).

### Kontext výpočtu — bez typů z M05

Aby nevznikla formální závislost na `pohyb`, kontext je z primitiv a typů tohoto modulu:

- vzdálenost `d` v metrech, úhel směru pozorovatele v stupních (0–360, 0 = +Z nebo jak zvolíš v rozhodnutí v kódu — uveď to v README), azimut cíle;
- činnost výstupů: enum v tomto modulu, např. `PerceptionActivity` (`Standing`, `Sneaking`, `Walking`, `Trotting`, `Running`, `Sprinting`); mapování z M05 dělá volající (test / budoucí systém světa), ne tento modul;
- vítr: v první verzi se ignoruje; parametr násobiče větru nezaváděj.

## `vnimani.definice` — `SpeciesPerception`

Pole (pracovní id, Jan potvrdil k použití) a **herní hodnoty**. Vzorce i čísla prahů a sazeb jsou **v datech druhu**, ne jako magické konstanty v logice (i když jsou u všech pěti stejné, ať jdou změnit daty).

| Pole | laň `jelen_evropsky` | zajíc `zajic_polni` | vlk `vlk_obecny` | člověk `clovek` | skřet `skret` |
| --- | ---: | ---: | ---: | ---: | ---: |
| `VisionAngleDeg` | 310 | 340 | 250 | 200 | 200 |
| `VisionRange` (m) | 40 | 35 | 150 | 125 | 100 |
| `HearingInputRadius` (m) | 15 | 20 | 25 | 8 | 10 |
| `SmellInputRadius` (m) | 40 | 18 | 120 | 3 | 4 |
| `SoundOutputRadius` (m, „v klidu“ = chůze) | 6 | 2 | 3 | 8 | 6 |
| `SmellOutputRadius` (m, klid i běh) | 10 | 3 | 10 | 8 | 9 |
| `VisibilityBase` | 1,0 | 0,3 | 0,8 | 1,0 | 0,9 |
| `PassiveAwareness` (%) | 25 | 45 | 30 | 15 | 12 |
| `ActiveAwarenessBonus` (procentní body) | +20 | +20 | +20 | +20 | +20 |

Společná data (v definici každého druhu, stejná čísla):

- práh Podezření 30, práh Zjištěno 70, návrat Zjištěno → Podezření pod 50, návrat Podezření → Klid pod 20;
- `FillRate` = 100 b/s při `s = 1`;
- `DecayRate` = 5 b/s;
- násobič seznamů `L`: blacklist 2, nezařazený 1, whitelist 0.

Násobiče výstupů podle činnosti (společné, odsouhlasené; pracovní id zvol v datech, např. tabulka podle `PerceptionActivity`):

| Činnost | `Sound` | `Visibility` | `Smell` (v1) |
| --- | ---: | ---: | ---: |
| stání | 0,3 | 1,0 | 1,0 |
| plížení | 0,4 | 0,5 | 1,0 |
| chůze (klid) | 1,0 | 1,0 | 1,0 |
| poklus | 1,6 | 1,1 | 1,0 |
| běh | 2,5 | 1,3 | 1,0 |
| sprint | 3,5 | 1,5 | 1,0 |

`SoundOutputRadius` ukládej jako hodnotu „v klidu“ (chůze). Sloupec „zvuk běh“ v docs (15 / 5 / 7,5 / 20 / 15 m) je přesně klid × násobič běhu 2,5 — druhý rádius nezaváděj.

Výchozí seznamy (testovací data, **návrh podle simulace**; v produkčním kódu jen data druhu):

| Druh | whitelist | blacklist |
| --- | --- | --- |
| laň | `jelen_evropsky` | `vlk_obecny`, štítek `dravec` |
| zajíc | nic | `vlk_obecny`, `dravec` |
| vlk | nic | nic |
| vesničan (`clovek`) | `clovek` | `vlk_obecny`, `dravec` |
| skřet | chybí v docs → v datech prázdné | prázdné |

Vlk v `ReferenceCreatures` už má štítek `dravec` (a `hrozba`) — pravidlo blacklistu podle štítku se o něj opře přes `IIdentity` / `SpeciesIdentity.HasTag`. Whitelist laně jako celý druh (včetně samce) je v datech tak, jak je v tabulce; produktová pochybnost je v „Otevřené body pro Jana“, v kódu ji neřeš pohlavím, dokud Jan nerozhodne.

`VisibilityBase` ber z tabulky jako ruční hodnotu druhu, **ne** jako vzorec z `SizeClass` (vzorec velikost × světlo × krytí v docs chybí).

Validace: rádiusy a dosahy > 0; úhel v (0, 360]; procenta a prahy v rozumných mezích (0–100, hysteréze pod prahy, `FillRate` > 0, `DecayRate` ≥ 0); neplatná definice → stejný styl výjimek jako M02/M03 (`ArgumentOutOfRangeException` / `ComposeException` podle vzoru existujícího kódu).

## `vnimani.instance` — `PerceptionModule`

Uložené: `Suspicion` (0–100), `IsActiveSensing`, `LastUpdateTick`, výjimky whitelist/blacklist jedince, `InterestList` (`TargetId`, `Priority`, `IsActive`). Dopočtené: `AwarenessPhase`, efektivní vstupy/výstupy, `GetPerceived`.

Konstruktor bere `SpeciesPerception` a `IIdentity` (plus přístup k anatomii druhu, je-li potřeba k deklaraci závislosti; viditelnost v1 jde z `VisibilityBase` cíle, ne z výšky). Stejně jako M03: explicitní tik, determinismus, žádný skrytý globální čas.

### Podezření a fáze

- `s = 1 − d / R_eff`, ohraničeno 0–1; při `d ≥ R_eff` podnět tohoto smyslu nevznikne (`s = 0`).
- `R_eff` zrak = `VisionRange(pozorovatel) × VisibilityBase(cíl) × násobič viditelnosti činnosti cíle`.
- `R_eff` sluch = `HearingInputRadius(pozorovatel) + SoundOutputRadius(cíl) × násobič zvuku činnosti cíle`.
- `R_eff` čich = `SmellInputRadius(pozorovatel) + SmellOutputRadius(cíl)` (pach se činností v1 nemění; vítr se ignoruje).
- Zrak navíc: cíl musí ležet ve výseči `VisionAngleDeg` kolem směru těla pozorovatele; **za zády nevidí**. Mimo výseč je `s` zraku 0, i když `d < R_eff`.
- Zdroj podezření je smysl / entita s nejsilnějším `s`.
- `dS/dt = FillRate × s × (PassiveAwareness + (IsActiveSensing ? ActiveAwarenessBonus : 0)) / 100 × L − DecayRate`.
- `S` ohraničeno 0–100.
- `L`: blacklist 2, nezařazený 1, whitelist 0 (whitelist **neplní**; pokles `DecayRate` platí dál).
- Fáze s hysterezí: z `Calm` na `Suspicious` při `S ≥ 30`, z `Suspicious` na `Detected` při `S ≥ 70`; zpět `Detected` → `Suspicious` pod 50, `Suspicious` → `Calm` pod 20. Na hranici výstupu z fáze se drží vyšší fáze, dokud hodnota neklesne **pod** práh návratu.
- Čas sazeb: **reálné sekundy** (10 tiků = 1 s při `ModuleCadence.TickHz`). Příklad z docs: bez podnětu `Detected` (70) → `Calm` za 14 s při `DecayRate` 5 b/s. Stejná jednotka jako sprint v M03 (`ticks / TickHz`) a rychlosti v M05. Věta o „herním čase“ u kadence znamená uplynulé tiky simulace (`LastUpdateTick`), ne násobení `TimeScale`. Viz „Otevřené / rozhodnutí v kódu“.

`Update(tick)` aplikuje pokles (a pokud test/svět předal trvající podnět, i plnění) podle `Δt`. `AddSuspicion(tick, sourceId, s)` (nebo ekvivalent s identifikací smyslu) je vstup od systému světa po vyhodnocení překrytí: `s` je síla 0–1, modul sám dopočte `L`, všímavost a `dS`. Při více podnětech v intervalu ber nejsilnější.

`GetPerceived` vrací aktuálně vnímané entity (id, síla, vztah) — podoba `Soused` ze simulace. V testech je „svět“ seznam objektů s profilem, činností, polohou a směrem.

`GetRelation`: `Safety` / `Threat` / `Unlisted` (pracovní anglická jména enumu). Dvě vrstvy: výjimka jedince přebíjí pravidlo druhu; na stejné vrstvě má přednost blacklist před whitelistem (rozhodnutí v kódu). Pravidlo může být id druhu, štítek (`dravec`) nebo id instance.

## Testovací data pěti tvorů (jen testy, ne produkční kód)

V `ReferenceCreatures` doplň `SpeciesPerception` pro laň, zajíce, vlka, Tomáše (`clovek`) a Graka (`skret`) přesně podle tabulky výše. Existující identity / anatomie / atributy / potřeby z `main` `1a525f2` **neměň**. Žádné herní číslo pěti tvorů nepatří do produkční logiky.

Poznámka v docs „laň zjistí kráčejícího vlka ~33 m daleko“ je orientace k `FillRate`, ne druhý vzorec. Test smí ověřit, že ve 33 m existuje čichový podnět (`R_eff` = 40 + 10 = 50 m, vlk je na blacklistu laně, `L = 2`) a že při trvajícím podnětu podezření časem dosáhne `Detected`. Nepředepisuj jiné `R_eff` než vzorec.

## Testy, které přidej

Nový soubor (např. `PerceptionTests.cs`) ve `cs/Willage.Organism.Tests`, stejný běžec `T` jako ostatní. Bez Godotu, bez náhody, deterministicky.

Minimální sada:

1. Složení s M01+M02 (a volitelně M03): `OrganismDefinition.Load` + `Compose` s `vnimani` projde; kámen / definice bez anatomie a s `vnimani` selže; deklarace bez `SpeciesPerception` selže (vzor M03).
2. `s` a `R_eff` pro všechny tři smysly na konkrétních číslech (alespoň laň vs. kráčející vlk a člověk vs. plížící se zajíc — malá `VisibilityBase` 0,3).
3. Výseč zraku: cíl ve výseči je vidět, cíl za zády (mimo `VisionAngleDeg`) není, i když je v `VisionRange`. Úhel 200° / 310° / 340° není oříznutý na 8 směrů.
4. Plnění a pokles: `s = 1`, pasivní laň, `L = 1` → 25 b/s před poklesem; bez podnětu 70 → pod 20 za 14 s a fáze spadne do `Calm`; hystereze (nad 70 zůstane `Detected` až do poklesu pod 50).
5. Seznamy: whitelist neplní (`L = 0`, jen pokles), blacklist `L = 2`, štítek `dravec` u vlka; výjimka jedince přebije druh.
6. Aktivní vnímání přičte bonus (+20 pp).
7. Násobiče činnosti: stání ztiší zvuk (0,3), plížení sníží viditelnost (0,5), běh 2,5× zvuk; pach v1 beze změny.
8. Vítr se v1 ignoruje; `R_eff` čichu je jen součet rádiusů (žádný násobič větru).
9. `GetPerceived` / `GetRelation` / `SetInterest` ukládá a vrací, bez výpočtu vah z potřeb.
10. `AddSuspicion` jako poplach od „systému světa“ zvedne podezření i bez lokálního překrytí (M04-3 A: modul poplach jen přijímá).
11. Dva běhy se stejným Δt dají stejné `Suspicion` (determinismus).

`cs/Willage.Gen.Testy` se nesmí rozbít.

## Kritérium hotovo

- `dotnet run -c Release --project cs/Willage.Organism.Tests` je zelené.
- `dotnet run -c Release --project cs/Willage.Gen.Testy` je zelené (Organism nepoužívá, ale nesmí se nic rozbít; test G-4 `ZrusVse` je občas flaky — při jediném selhání spusť znovu, viz AGENTS.md).
- Testy pusť lokálně na VM, ani jedno nepotřebuje Godot. Žádné GitHub Actions ani CI.
- `cs/Willage.Organism/README.md` popisuje M04 (volitelný modul `vnimani`, závislosti, kadence, vzorec `s` a `dS/dt`, fáze, seznamy, argument činnosti bez závislosti na `pohyb`, hranice vůči systému světa a M06, testovací data) a obsahuje sekci otevřených otázek z tohoto zadání.
- XML dokumentace česky, bez „TODO“ záplat a bez dočasných hacků.
- Práce jen na větvi založené z `main` `1a525f2`; nemergeuj, nepushuj na `main`, žádný force push, žádné mazání větví.

## Povinná pravidla pro agenta

- Nejdřív prostuduj existující kód na `main` `1a525f2` a znovu ho použij (kontrakt `IOrganismModule`, `ModuleSet`, `ModuleGraph`, `OrganismFacade`, `OrganismDefinition`, `ComposeError`, `ModuleCadence`, testovací běžec `T`, styl validace, `ReferenceCreatures`, M03 jako vzor volitelného modulu). Nepřepisuj, co už existuje.
- Identifikátory a testy anglicky; XML dokumentace, hlášení výjimek a README česky; Id modulů z docs (`vnimani`, `identita`, `anatomie`, …) jsou data, nepřekládají se.
- net9.0, bez Godotu, bez NuGet v `Willage.Organism`.
- Žádné GitHub Actions ani CI; testy jen lokálně.
- Nemergeuj, nepushuj na `main`.
- Žádná zalogovaná větev podle druhu, žádné magické konstanty pěti tvorů v produkčním kódu; čísla jsou data.
- Na `pohyb` se typově nenavažuj. Pokud M05 na stejné větvi už existuje, mapování činnosti a směru dělá test / volající, ne tento modul.
- Produktová rozhodnutí nevymýšlej; nejasnosti z docs zapiš do README jako otevřené a drž se sekcí níže.

## Otevřené / rozhodnutí v kódu

V docs je část věcí pořád označená „návrh, čeká na potvrzení“. **Pracovní id, graf, kadence a povinnost Jan potvrdil k použití** — drž se jich. V kódu zbytek udělej jen takto (a v README to pojmenuj):

1. **Jednotka času podezření:** docs u kadence mluví o herním čase, tabulka má `FillRate` / `DecayRate` v b/s a příklad „70 → klid za 14 s“. **Rozhodnutí v kódu:** reálné sekundy (`TickHz`), shodně se sprintem M03 a pohybem M05.
2. **Úhel směru:** vstup výseče je `double` ve stupních, aby M04 nemělo typ z M05. Konvence nuly (např. 0° = +Z, nárůst po směru hodin) uveď v README a dodrž v testech.
3. **Konflikt seznamů:** výjimka jedince přebíjí druh; na stejné vrstvě vyhrává blacklist.
4. **Sloupec zvuku „běh“:** odvozený z `SoundOutputRadius × 2,5`, ne druhé uložené pole.
5. **`VisibilityBase`:** ruční datum druhu, ne vzorec z anatomie.
6. **Skupiny / `PerceivedEvent` bus / váhy zájmu / vítr / světlo:** mimo rozsah, jak je výše.
7. Starší věta v docs „převod překrytí na číslo se doplní později“ je překonaná tabulkou dat — platí vzorec `s = 1 − d / R_eff`.

## Otevřené body pro Jana

Tyto body implementace neblokují; v kódu se drž tabulky a zápisu v README, nic vymýšlej jinak.

1. Výchozí whitelist laně je v docs přepsaný z role na druh `jelen_evropsky`, což zahrnuje i jelena-samce; docs říkají, že to bude potřeba ověřit (jemnější podmínka přes pohlaví je možná). V testovacích datech je celý druh.
2. Výchozí whitelist / blacklist skřeta v docs chybí; v testovacích datech jsou prázdné.
3. Vzorec nebezpečnosti skupiny laní a rádiusy soudržnosti čekají na čísla a patří i do M09 / systému světa — v M04 se neimplementují.
