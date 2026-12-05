# M04 Vnímání — `vnimani`

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). Přepracováno do stejné struktury jako [M01](../M01_identita/M01_identita.md), [M02](../M02_telo_atributy/M02_telo_atributy.md) a [M03](../M03_potreby_vyziva/M03_potreby_vyziva.md) dne 2026-12-06 (Willage-ideas, větev `organismus-m04-m05-docs`). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`). Kód: identifikátory anglicky, popisy a XML dokumentace česky. Starý podrobný model je dole jako historický.

## Účel

Co entita zjistí o okolí a jak snadno ji zjistí ostatní. Modul drží **výstupy** (pach, zvuk, viditelnost), **vstupy** (čich, sluch, zrak jako výseč), ukazatel **podezření** se třemi fázemi (klid / podezření / zjištěno), **seznamy** (whitelist, blacklist, seznam zájmu) a výjimky jedince. Bytost není vševědoucí: podnět vznikne až při překrytí výstupu jedné bytosti se vstupem druhé a záleží na vzdálenosti, směru, činnosti a větru.

Odsouhlasený návrh schématu je ve [Spolecne/Vsimavost_PARAMETRY.md](../../Spolecne/Vsimavost_PARAMETRY.md) (rozhodnutí Jana t1248–t1257, 2026-12-04); tento dokument ho přenáší do struktury modulu a **nepřidává nová pravidla**. Všechna čísla (rádiusy, úhly, procenta, prahy) ve schématu **chybí** a tady také.

Rozsah první verze je návrh, čeká na potvrzení (otevřená otázka 1): vnímání podle schématu bez větru a světla; do doby, než přijdou čísla, ho může nahradit jeden zástupný poloměr jako v jádru simulace (viz „Stav jádra simulace“).

## Povinnost modulu

- `vnimani`: **návrh, čeká na potvrzení:** povinné pro tvory, kteří reagují na okolí (všechny první entity: laň, zajíc, vlk, vesničan; v `Organismus.md` je ve sloupci „První“ **ano**; Jan 2026-12-04, t1250: všímavost patří už do prvního prototypu vesnice). Entita bez smyslů (příklad: kámen) ho mít nemusí; modul, který ho vyžaduje, by se pak neskládal. Pro `rozhodovani` je `vnimani` **volitelná** závislost (odsouhlasený příklad t1317u: bez ní rozhodování nevidí hrozby).
- Hráčova postava má **stejné jádro** vnímání jako ostatní živé bytosti, rozhoduje se sama a modul `rozhodovani` se u ní nepoužije (odsouhlaseno t1253).

Pravidlo kontroly povinných závislostí při načtení druhu je odsouhlasené (2026-12-06, Jan, rozhodnutí předané Willage-managerem ve skupině Willage); co přesně je povinné pro tento modul, viz „Závislosti a časování“.

## Definice (druh) — `vnimani.definice`

**Návrh, čeká na potvrzení** (pracovní id z podrobného modelu `PerceptionProfile`; jednotky jsou pracovní, **čísla chybí**):

| Pole | Význam | Pracovní id v kódu |
| --- | --- | --- |
| výstup pachu | rádius pachu v klidu (m) | `SmellOutputRadius` |
| výstup zvuku | rádius zvuku v klidu (m) | `SoundOutputRadius` |
| základ viditelnosti | základ výstupu viditelnosti; skládá se z velikosti, pohybu, světla a krytí (vzorec později) | `VisibilityBase` |
| vstup čichu | rádius čichu (m) | `SmellInputRadius` |
| vstup sluchu | rádius sluchu (m) | `HearingInputRadius` |
| zrak, úhel | úhel výseče ve stupních; **za zády nevidí** | `VisionAngleDeg` |
| zrak, dosah | dosah výseče (m) | `VisionRange` |
| pasivní všímavost | základní procento v klidu | `PassiveAwareness` |
| bonus aktivního vnímání | bonus soustředění; bytost při něm nedělá jinou činnost | `ActiveAwarenessBonus` |
| výchozí whitelist a blacklist druhu | pravidla „druh nebo štítek → klid“ a „druh nebo štítek → ohrožení“ | `DefaultWhitelistRules`, `DefaultBlacklistRules` |
| zástupný poloměr | jeden poloměr, který zastupuje všechny smysly, dokud nejsou čísla (stav jádra simulace) | `PlaceholderRadiusM` |

Pravidla seznamů (**návrh, čeká na potvrzení**) se odkazují na **id druhu** nebo **štítek** z `OrganismTags` ([M01](../M01_identita/M01_identita.md): například `dravec`). Jádro simulace porovnává druh nebo „roli“ (`lan`, `vesnican`); role v M01 nejsou (povolání patří M15), takže podmínka „laň“ nebo „vesničan“ se v cíli vyjádří druhem a štítkem, případně pohlavím z `identita`. Jemnější podmínky (povolání) přijdou s M15.

**Bezpečná vzdálenost útěku** (`bezpecnaVzdalenostM` v profilu simulace) **není** pole vnímání, patří činnosti útěk (M06). Ze simulace ale plyne **omezení na data** (návrh, čeká na potvrzení): bezpečná vzdálenost musí být menší než vnímání tvora, jinak zvíře po konci útěku vstoupí zpět do dosahu hrozby a kmitá na hranici (viz PROP_SIM_ZVER, sekce o kmitání). Test profilů to v simulaci hlídá.

## Genetika (individuální korekce) — `vnimani.genetika`

Zatím prázdný slot (vzorec dědičnosti je odložen). **Návrh, čeká na potvrzení:** násobiče rádiusů a úhlu zraku (jedinec vidí nebo čichá o trochu lépe či hůře než druh).

## Instance (herní data jedince) — `vnimani.instance`

**Návrh, čeká na potvrzení** (pracovní id z podrobného modelu `PerceptionState`, doplněno o dva zdůvodněné záznamy):

| Pole | Význam | Pracovní id v kódu | Uložení |
| --- | --- | --- | --- |
| podezření | ukazatel; podněty ho plní, časem klesá (odsouhlaseno t1256: místo hodu v každém tiku) | `Suspicion` | uložená |
| zdroj podezření | nejsilnější nedávný podnět: `{SourceId, Sense, Direction}`; bez něj se bytost nemá na co otočit a po „zjištěno“ neví, před kým reagovat | `SuspicionSource` | uložená |
| aktivní vnímání | bytost je soustředěná (zastavila se, otočila se) | `IsActiveSensing` | uložená |
| výjimky jedince | konkrétní entity na whitelistu a blacklistu jedince (druhá vrstva nad pravidly druhu; paměť a vztahy je posouvají) | `Whitelist`, `Blacklist` | uložená |
| seznam zájmu | cíle `{TargetId, Priority, IsActive}`; zapíná se podle potřeb (t1251 / t1252) | `InterestList` | uložená |
| čas posledního přepočtu | herní tik posledního přepočtu podezření (pokles podezření podle uplynulého času) | `LastUpdateTick` | uložená |
| fáze pozornosti | `Calm` / `Suspicious` / `Detected` z prahů podezření | `AwarenessPhase` | **dopočtená** |
| efektivní výstupy a vstupy | profil × korekce (činnost, vítr, později světlo a zranění) | `GetEffectiveOutputs`, `GetEffectiveInputs` | **dopočtené**, neukládají se |
| vnímané entity | seznam entit, které bytost právě zachytila: `{EntityId, Strength, Relation}` | `GetPerceived` | **dopočtený** při přepočtu, neukládá se |

**Výchozí řešení (návrh, čeká na potvrzení):** korekce činnosti (plížení, chůze, běh) a větru se **nepřenášejí jako uložené pole**. Modul nezávisí na `pohyb` (zlom cyklu, viz „Závislosti a časování“), a proto kdo výstupy počítá (systém světa, viz „Rozhraní“), čte režim pohybu z `pohyb` a vítr z prostředí a předá je jako argument `GetEffectiveOutputs(context)`. Tak nevzniká druhá kopie režimu pohybu a vlastník režimu zůstává jen `pohyb`.

Z původního podrobného modelu v první verzi **nejsou**: `SmellSensitivity`, `HearingSensitivity`, `NightVision`, `ColorVision`, `PeripheralVision`, `Touch`, `LightLevelModifier`, `Camouflage`, `ScentTrailDecay`, `TrackVisibility`, `SensoryFatigue`, `ReactionTimeS` (viz „Chybějící parametry“ níže, historické).

## Jak vnímání funguje

Odsouhlaseno (Jan, t1248–t1257, 2026-12-04; podrobný text je ve [Vsimavost_PARAMETRY.md](../../Spolecne/Vsimavost_PARAMETRY.md), čísla zatím chybí):

- **Výstupy** (co ze sebe bytost vydává): rádius pachu, rádius zvuku, viditelnost. **Vstupy** (čím vnímá): rádius čichu, rádius sluchu, zrak jako výseč s úhlem a dosahem; za zády nevidí. Výchozí hodnoty bere druh, jedinec je může mít upravené.
- **Korekce** výstupů: činnost (plížení ztiší zvuk a sníží viditelnost, ale zpomalí; běh zvýší hluk) a vítr (rádius pachu se natahuje po větru a zkracuje proti větru; směr a sílu dodává prostředí). Další korekce (déšť, terén, krytí) se zatím nerozhodují.
- **Ověření:** podnět vznikne jen při překrytí výstupu s odpovídajícím vstupem (pach↔čich, zvuk↔sluch, viditelnost↔zrak). **Síla podnětu roste s hloubkou překrytí** (t1256); převod na číslo se doplní později.
- **Pasivní a aktivní všímavost:** pasivní je základní procento upravené korekcemi; aktivní dává bonus k postřehu, ale bytost mezitím nedělá jinou činnost.
- **Podezření místo hodu v každém tiku:** podněty plní ukazatel, časem klesá; při překročení prahů následují fáze **klid → podezření → zjištěno**. Zjištění není automaticky odhalení; tón reakce určují seznamy, ne prahy.
- **Seznamy** (t1250, t1256): whitelist (klid), blacklist (ohrožení), seznam zájmu (cíle). Seznam neříká, zda bytost toho druhého vnímá, ale **jak zareaguje**. Vnímání běží u všech; whitelist podezření neplní, nezařazený plní normálně, blacklist zrychleně. Dvě vrstvy: výchozí pravidla druhu nebo skupiny a výjimky jedince; paměť (M08) a vztahy (M09) jedince mezi seznamy posouvají.
- **Seznam zájmu** (t1251, t1252, t1256): zapíná se podle potřeb; priorita ze **síly potřeby × hodnoty cíle × vzdálenosti** (váhy později); příležitost cestou a paměť rozdělaného hlavního cíle; délka „krátké věci“ je parametr bez čísla.
- **Stádo a smečka** (t1254–t1256): dočasný stav podle rádiusu, v určitých případech jedna entita s nebezpečností z lokálních bonusů členů; sdílený poplach ve skupině; přepočet skupin zhruba jednou za vteřinu přes prostorovou mřížku. Rozpis je v [Zivocichove/_PARAMETRY.md](../../Zivocichove/_PARAMETRY.md#stádovost-a-nebezpečnost-skupiny).
- **Hráčova postava** (t1253): stejné principy vnímání, rozhoduje se sama; herně nevnímaná entita se hráči nezobrazí.

**Výchozí řešení pro výpočet (návrh, čeká na potvrzení):** překrytí rádiusů, výseče zraku a skupin počítá **systém světa** nad prostorovou mřížkou (v jádru simulace mřížka 8 m, `MrizkaEntit`), ne každý modul sám. Modul dodává profil, stav a efektivní výstupy; systém vyhodnotí dvojice v dosahu, naplní podezření a při překročení prahu vydá `PerceivedEvent` (viz podrobný model dole). Tím se zodpovídá i starý bod „kdo smí převést událost z `WorldEvent` na `PerceivedEvent`“: smí to jen tento systém po překročení prahu. Čísla prahů jsou v otevřené otázce 2.

**Skupiny a poplach (návrh, čeká na potvrzení, otevřená otázka 3):** `vnimani` sdílený poplach sám nepočítá. Skupinu (řetěz propojených členů, nebezpečnost, bonusy) určí systém světa a dá členům dočasný bonus a událost poplachu; trvalé vazby a `StadniChovani` zůstávají v M09.

## Stav jádra simulace (zástupné vnímání)

Ověřeno v jádru simulace (větve `sim-rozhodovani`, `sim-zver`; podle PROP_SIM_ZVER jsou čísla **provizorní a čekají na Jana**):

- Vnímání je jen poloměr `polomerHledaniM`: tvor v poloměru má vztah podle seznamů, mimo poloměr pro rozhodování neexistuje. V kódu je označeno „ZÁSTUPNÉ do sim-vsimavost“.
- Seznamy ze simulace (`Seznamy.VztahK`, `SeznamyKomponenta`): druhá vrstva výjimek jedince (množiny entit) má přednost před pravidly druhu (seznam druhů nebo rolí); výsledek je `Ohrozeni`, `Bezpeci` nebo `Nezarazeny`. Vyhodnocení se dělá **jednou za přepočet** do struktury souseda (`Soused`: id, vztah, druh, role, vzdálenost) a pravidla zájmu čtou hotové hodnoty. Přepočet je střídaný (perioda 10 tiků, tedy 1 s).
- V cíli patří seznamy a výjimky do `vnimani.instance` (v simulaci jsou zatím v rozhodování). Přepis je v otevřené otázce 1; vzor `Soused` je vhodná podoba pro `GetPerceived`.
- Chybí všímavost (`sim-vsimavost`), paměť (`sim-pamet`) a stádovost (`sim-stadovost`): žádný vítr, plížení kořist neukryje, laně se neplaší navzájem.

## Inspirace z Dračího doupěte 1.6 (návrh, čeká na potvrzení)

Jan 2026-12-06 schválil DrD 1.6 jako inspiraci (mechaniky a části tabulek smí být použity, ne jako rozhodnutí); text se nepřebírá doslova. Podklady Willage-source: skupiny `02-rasy.md`, `03-povolani-schopnosti.md`, `06-pohyb-naklad-cestovani.md`, `10-pasti-postreh-zkousky.md`, `14-zvirata-lov-ochocovani-chov.md`. Číslování `[D1]` až `[D4]` je v „Zdroje“.

| Mechanika DrD | Stránka | Použití pro `vnimani` (návrh) |
| --- | --- | --- |
| zvláštní smysly ras: čich na živé tvory do 12 sáhů, dosah se zkracuje materiálem a pozná jen třídu velikosti (hobit); infravidění do 20 sáhů, neproniká materiálem, nefunguje na slunci ani v mlze (trpaslík); echolokace ve tmě a mlze (kroll) | [D2, s. 24, 33] | vzor **senzoru s filtrem**: smysl má dosah, útlum a výjimky podle štítků (`OrganismTags`: teplokrevný, magický…); doplňuje rádiusy v definici |
| skřet má infravidění (sloupec zvláštní schopnost) | [D4] (uživatelská tabulka, bez autora) | podklad pro `NightVision` skřeta; číslo dosahu v tabulce není |
| postřeh skrytých věcí: každá věc má **nápadnost** v %, pozorovatel si všimne, když hod (k%) mínus bonus Inteligence nepřekročí nápadnost; nápadnost je „základní pravděpodobnost objevení“ náhodným pozorovatelem; bez hledání se nic nenajde | [D2, s. 86]; tabulka nápadnosti [D3, s. 110] (čísla jsou jen orientační, až o desítky procent) | hodnota nápadnosti **statických věcí** (stopa, past, úkryt, zásoby) proti vnímání tvora; mezi bytostmi platí schválené podezření místo hodu, takže hod DrD se **nepřebírá** |
| rychlost průzkumu podle světla: žádné 20, špatné (pochodeň) 100, dobré (slunce) 200 sáhů za směnu | [D2, s. 83] | vzor vlivu osvětlení na vnímání a hledání (`LightLevelModifier`), později |
| stopy: šance zkřížit stopy zvěře 15 % za 3 směny, upravuje se hustotou zvěře; stáří stopy 1k6 (2 až 12 směn, nebo hodin); šance si všimnout stopy; stopování −10 % za 24 h stáří stopy | [D1, s. 128]; [D2, s. 37] | vzor **rozpadu informace v čase** pro pachovou stopu a stopy (`ScentTrailDecay`, `TrackVisibility`), pozdější větev |

Žádné číslo z této tabulky nepřebírám jako hodnotu pro Willage; jsou to vzory tvaru (co se s čím skládá). Reálná data smyslů zvířat a lidí chybí a doplní je Willage-source (viz „Co chybí a kdo to dodá“).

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
