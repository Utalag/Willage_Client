# M04 Vnímání — `vnimani`

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). Přepracováno do stejné struktury jako [M01](../M01_identita/M01_identita.md), [M02](../M02_telo_atributy/M02_telo_atributy.md) a [M03](../M03_potreby_vyziva/M03_potreby_vyziva.md) dne 2026-12-06 (Willage-ideas, větev `organismus-m04-m05-docs`). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`). Kód: identifikátory anglicky, popisy a XML dokumentace česky. Starý podrobný model je dole jako historický.

## Účel

Co entita zjistí o okolí a jak snadno ji zjistí ostatní. Modul drží **výstupy** (pach, zvuk, viditelnost), **vstupy** (čich, sluch, zrak jako výseč), ukazatel **podezření** se třemi fázemi (klid / podezření / zjištěno), **seznamy** (whitelist, blacklist, seznam zájmu) a výjimky jedince. Bytost není vševědoucí: podnět vznikne až při překrytí výstupu jedné bytosti se vstupem druhé a záleží na vzdálenosti, směru, činnosti a větru.

Odsouhlasený návrh schématu je ve [Spolecne/Vsimavost_PARAMETRY.md](../../Spolecne/Vsimavost_PARAMETRY.md) (rozhodnutí Jana t1248–t1257, 2026-12-04); tento dokument ho přenáší do struktury modulu a **nepřidává nová pravidla**. Herní čísla (rádiusy, úhly, procenta, prahy) jsou v „Tabulce dat“ (rozhodnuto 2026-12-06 (Jan, DM 06:21, přes Willage-manager)).

Rozsah první verze je **rozhodnutý** (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M04-1 B): vnímání podle schématu bez větru a světla (vítr se v první verzi ignoruje, v API není násobič větru; vítr jako stav přijde s prostředím). Herní čísla smyslů, prahů a podezření jsou rozhodnutá (rozhodnuto 2026-12-06 (Jan, DM 06:21, přes Willage-manager)): platí celý návrh Willage-source, viz „Tabulka dat pěti referenčních tvorů“. Zástupný poloměr (`PlaceholderRadiusM`) platil jen do těchto čísel. Seznamy a výjimky jedince patří do `vnimani.instance`; struktura `Soused` ze simulace je vhodná podoba pro `GetPerceived`.

## Povinnost modulu

- `vnimani`: **potvrzeno jako pracovní řešení (Jan 2026-12-06 06:53):** povinné pro tvory, kteří reagují na okolí (všechny první entity: laň, zajíc, vlk, vesničan; v `Organismus.md` je ve sloupci „První“ **ano**; Jan 2026-12-04, t1250: všímavost patří už do prvního prototypu vesnice). Entita bez smyslů (příklad: kámen) ho mít nemusí; modul, který ho vyžaduje, by se pak neskládal. Pro `rozhodovani` je `vnimani` **volitelná** závislost (odsouhlasený příklad t1317u: bez ní rozhodování nevidí hrozby).
- Hráčova postava má **stejné jádro** vnímání jako ostatní živé bytosti, rozhoduje se sama a modul `rozhodovani` se u ní nepoužije (odsouhlaseno t1253).

Pravidlo kontroly povinných závislostí při načtení druhu je odsouhlasené (2026-12-06, Jan, rozhodnutí předané Willage-managerem ve skupině Willage); co přesně je povinné pro tento modul, viz „Závislosti a časování“.

## Definice (druh) — `vnimani.definice`

**Pracovní id jsou potvrzena jako pracovní řešení (Jan 2026-12-06 06:53)** (z podrobného modelu `PerceptionProfile`; jednotky jsou pracovní). Rozsah první verze je rozhodnutý (bod M04-1 B). Měřítko i **herní čísla** jsou rozhodnutá (bod M04-2; rozhodnuto 2026-12-06 (Jan, DM 06:21, přes Willage-manager)): herní hodnoty v měřítku scény, reálná data jen reference (jako výška/délka v M02):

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
| zástupný poloměr | bývalý jeden poloměr, který zastupoval všechny smysly do rozhodnutí o číslech; teď platí rádiusy smyslů níže (stav jádra simulace; bod M04-1 B) | `PlaceholderRadiusM` |

Pravidla seznamů (**návrh, čeká na potvrzení**) se odkazují na **id druhu** nebo **štítek** z `OrganismTags` ([M01](../M01_identita/M01_identita.md): například `dravec`). Jádro simulace porovnává druh nebo „roli“ (`lan`, `vesnican`); role v M01 nejsou (povolání patří M15), takže podmínka „laň“ nebo „vesničan“ se v cíli vyjádří druhem a štítkem, případně pohlavím z `identita`. Jemnější podmínky (povolání) přijdou s M15.

**Bezpečná vzdálenost útěku** (`bezpecnaVzdalenostM` v profilu simulace) **není** pole vnímání, patří činnosti útěk (M06). Ze simulace ale plyne **omezení na data** (návrh, čeká na potvrzení): bezpečná vzdálenost musí být menší než vnímání tvora, jinak zvíře po konci útěku vstoupí zpět do dosahu hrozby a kmitá na hranici (viz PROP_SIM_ZVER, sekce o kmitání). Test profilů to v simulaci hlídá.

## Genetika (individuální korekce) — `vnimani.genetika`

Zatím prázdný slot (vzorec dědičnosti je odložen). **Návrh, čeká na potvrzení:** násobiče rádiusů a úhlu zraku (jedinec vidí nebo čichá o trochu lépe či hůře než druh).

## Instance (herní data jedince) — `vnimani.instance`

**Návrh, čeká na potvrzení** (doplněno o dva zdůvodněné záznamy). Pracovní id z podrobného modelu `PerceptionState` jsou potvrzena jako pracovní řešení (Jan 2026-12-06 06:53):

| Pole | Význam | Pracovní id v kódu | Uložení |
| --- | --- | --- | --- |
| podezření | ukazatel; podněty ho plní, časem klesá (odsouhlaseno t1256: místo hodu v každém tiku) | `Suspicion` | uložená |
| zdroj podezření | nejsilnější nedávný podnět: `{SourceId, Sense, Direction}`; bez něj se bytost nemá na co otočit a po „zjištěno“ neví, před kým reagovat | `SuspicionSource` | uložená |
| aktivní vnímání | bytost je soustředěná (zastavila se, otočila se) | `IsActiveSensing` | uložená |
| výjimky jedince | konkrétní entity na whitelistu a blacklistu jedince (druhá vrstva nad pravidly druhu; paměť a vztahy je posouvají) | `Whitelist`, `Blacklist` | uložená |
| seznam zájmu | cíle `{TargetId, Priority, IsActive}`; zapíná se podle potřeb (t1251 / t1252) | `InterestList` | uložená |
| čas posledního přepočtu | herní tik posledního přepočtu podezření (pokles podezření podle uplynulého času) | `LastUpdateTick` | uložená |
| fáze pozornosti | `Calm` / `Suspicious` / `Detected` z prahů podezření | `AwarenessPhase` | **dopočtená** |
| efektivní výstupy a vstupy | profil × korekce činnosti; vítr a světlo v1 ne (vítr se ignoruje, násobič v API není) | `GetEffectiveOutputs`, `GetEffectiveInputs` | **dopočtené**, neukládají se |
| vnímané entity | seznam entit, které bytost právě zachytila: `{EntityId, Strength, Relation}` | `GetPerceived` | **dopočtený** při přepočtu, neukládá se |

**Výchozí řešení (návrh, čeká na potvrzení):** korekce činnosti (plížení, chůze, běh) se **nepřenášejí jako uložené pole**. Modul nezávisí na `pohyb` (zlom cyklu, viz „Závislosti a časování“), a proto kdo výstupy počítá (systém světa, viz „Rozhraní“), čte režim pohybu z `pohyb` a předá ho jako argument `GetEffectiveOutputs(activity)`. Vítr se v první verzi ignoruje (v API není násobič větru). Tak nevzniká druhá kopie režimu pohybu a vlastník režimu zůstává jen `pohyb`.

Z původního podrobného modelu v první verzi **nejsou**: `SmellSensitivity`, `HearingSensitivity`, `NightVision`, `ColorVision`, `PeripheralVision`, `Touch`, `LightLevelModifier`, `Camouflage`, `ScentTrailDecay`, `TrackVisibility`, `SensoryFatigue`, `ReactionTimeS` (viz „Chybějící parametry“ níže, historické).

## Jak vnímání funguje

Odsouhlaseno (Jan, t1248–t1257, 2026-12-04; podrobný text je ve [Vsimavost_PARAMETRY.md](../../Spolecne/Vsimavost_PARAMETRY.md); herní čísla jsou v „Tabulce dat“, rozhodnuto 2026-12-06 (Jan, DM 06:21, přes Willage-manager)):

- **Výstupy** (co ze sebe bytost vydává): rádius pachu, rádius zvuku, viditelnost. **Vstupy** (čím vnímá): rádius čichu, rádius sluchu, zrak jako výseč s úhlem a dosahem; za zády nevidí. Výchozí hodnoty bere druh, jedinec je může mít upravené.
- **Korekce** výstupů: činnost (plížení ztiší zvuk a sníží viditelnost, ale zpomalí; běh zvýší hluk) a vítr (rádius pachu se natahuje po větru a zkracuje proti větru; směr a sílu dodává prostředí). Další korekce (déšť, terén, krytí) se zatím nerozhodují.
- **Ověření:** podnět vznikne jen při překrytí výstupu s odpovídajícím vstupem (pach↔čich, zvuk↔sluch, viditelnost↔zrak). **Síla podnětu roste s hloubkou překrytí** (t1256); převod na číslo se doplní později.
- **Pasivní a aktivní všímavost:** pasivní je základní procento upravené korekcemi; aktivní dává bonus k postřehu, ale bytost mezitím nedělá jinou činnost.
- **Podezření místo hodu v každém tiku:** podněty plní ukazatel, časem klesá; při překročení prahů následují fáze **klid → podezření → zjištěno**. Zjištění není automaticky odhalení; tón reakce určují seznamy, ne prahy.
- **Seznamy** (t1250, t1256): whitelist (klid), blacklist (ohrožení), seznam zájmu (cíle). Seznam neříká, zda bytost toho druhého vnímá, ale **jak zareaguje**. Vnímání běží u všech; whitelist podezření neplní, nezařazený plní normálně, blacklist zrychleně. Dvě vrstvy: výchozí pravidla druhu nebo skupiny a výjimky jedince; paměť (M08) a vztahy (M09) jedince mezi seznamy posouvají.
- **Seznam zájmu** (t1251, t1252, t1256): zapíná se podle potřeb; priorita ze **síly potřeby × hodnoty cíle × vzdálenosti** (váhy později); příležitost cestou a paměť rozdělaného hlavního cíle; délka „krátké věci“ je parametr bez čísla.
- **Stádo a smečka** (t1254–t1256): dočasný stav podle rádiusu, v určitých případech jedna entita s nebezpečností z lokálních bonusů členů; sdílený poplach ve skupině; přepočet skupin zhruba jednou za vteřinu přes prostorovou mřížku. Rozpis je v [Zivocichove/_PARAMETRY.md](../../Zivocichove/_PARAMETRY.md#stádovost-a-nebezpečnost-skupiny).
- **Hráčova postava** (t1253): stejné principy vnímání, rozhoduje se sama; herně nevnímaná entita se hráči nezobrazí.

**Výchozí řešení pro výpočet (návrh, čeká na potvrzení):** překrytí rádiusů, výseče zraku a skupin počítá **systém světa** nad prostorovou mřížkou (v jádru simulace mřížka 8 m, `MrizkaEntit`), ne každý modul sám. Modul dodává profil, stav a efektivní výstupy; systém vyhodnotí dvojice v dosahu, naplní podezření a při překročení prahu vydá `PerceivedEvent` (viz podrobný model dole). Tím se zodpovídá i starý bod „kdo smí převést událost z `WorldEvent` na `PerceivedEvent`“: smí to jen tento systém po překročení prahu. Čísla prahů a převod překrytí na sílu jsou rozhodnutá (rozhodnuto 2026-12-06 (Jan, DM 06:21, přes Willage-manager), viz „Tabulka dat“).

**Skupiny a poplach (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M04-3 A):** `vnimani` sdílený poplach sám nepočítá. Skupinu (řetěz propojených členů přes vzájemný whitelist, nebezpečnost, bonusy) počítá **systém světa** nad prostorovou mřížkou jednou za vteřinu a dá členům dočasný bonus a událost poplachu; `vnimani` poplach jen přijme jako podnět (`AddSuspicion`). Trvalé vazby a `StadniChovani` zůstávají v M09. Vzorec nebezpečnosti a rádiusy soudržnosti čekají na čísla (patří i do otázky M09).

## Stav jádra simulace (zástupné vnímání)

Ověřeno v jádru simulace (větve `sim-rozhodovani`, `sim-zver`; podle PROP_SIM_ZVER jsou čísla **provizorní a čekají na Jana**):

- Vnímání je jen poloměr `polomerHledaniM`: tvor v poloměru má vztah podle seznamů, mimo poloměr pro rozhodování neexistuje. V kódu je označeno „ZÁSTUPNÉ do sim-vsimavost“.
- Seznamy ze simulace (`Seznamy.VztahK`, `SeznamyKomponenta`): druhá vrstva výjimek jedince (množiny entit) má přednost před pravidly druhu (seznam druhů nebo rolí); výsledek je `Ohrozeni`, `Bezpeci` nebo `Nezarazeny`. Vyhodnocení se dělá **jednou za přepočet** do struktury souseda (`Soused`: id, vztah, druh, role, vzdálenost) a pravidla zájmu čtou hotové hodnoty. Přepočet je střídaný (perioda 10 tiků, tedy 1 s).
- V cíli patří seznamy a výjimky do `vnimani.instance` (v simulaci jsou zatím v rozhodování). Přepis je rozhodnutý (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M04-1 B); vzor `Soused` je vhodná podoba pro `GetPerceived`.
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

Žádné číslo z této tabulky DrD nepřebírám jako hodnotu pro Willage; jsou to vzory tvaru (co se s čím skládá). Reálné reference a herní čísla smyslů jsou v „Tabulce dat“ (rozhodnuto 2026-12-06 (Jan, DM 06:21, přes Willage-manager)).

## Tabulka dat pěti referenčních tvorů

Referenční tvorové z M01 až M03 (laň `Female`, zajíc `Male`, vlk `Female`, vesničan Tomáš `Male`, skřet Grak `Male`; id druhů `jelen_evropsky`, `zajic_polni`, `vlk_obecny`, `clovek`, `skret`).

### Co je odsouhlaseno

Odsouhlaseno 2026-12-06 (Jan, DM 06:21, přes Willage-manager): platí **celý** herní návrh Willage-source (`mechaniky/organismus-m04-m05-herni-navrh.md`, navazuje na podklad R `organismus-m04-m05-vnimani-pohyb-realne.md`). Pravidla odvození: dosahy zraku, sluchu, výstupu zvuku a pachu a úniková vzdálenost = reálný řád × **0,25**; čich (vstup) = reálný řád × **0,125** (0,25 a ještě × 0,5, protože v1 nemá vítr); úhly bez škálování; procenta a prahy jsou čistě herní. Šest označených odchylek od lineárního pravidla (zrak laně 40 a zajíce 35, zrak vlka 150, čich zajíce 18, čich člověka 3 a skřeta 4) je součástí schváleného návrhu.

### Jak číst tabulky

- **Herní hodnota:** rozhodnuté číslo pro první scénu (rozhodnuto 2026-12-06 (Jan, DM 06:21, přes Willage-manager)).
- **Reálná hodnota:** reference se zdrojem z návrhu Willage-source (podklad R); není herní číslo. Číselný maximální dosah smyslů v literatuře často neexistuje, „reálná“ je u dosahů **odhad nebo dopočet, ne měření**, kde je to v návrhu tak označené.
- U **skřeta** reálná data neexistují (fantasy tvor). Jeho čísla jsou **herní, bez zdroje** (Jan je potvrdil jako herní bez zdroje).
- Pracovní id polí jsou **potvrzena jako pracovní řešení (Jan 2026-12-06 06:53)**.
- „**neověřeno**“ = zdroj je slabý nebo jde o odhad; číslo se jako reálný fakt nevydává.
- Stav jádra simulace (`polomerHledaniM` 40 / 35 / 40 / 40 m, skřet chybí) je jen původní zástupný poloměr, ne herní číslo smyslů.

### Úhel zorného pole (`VisionAngleDeg`)

| Tvor (`SpeciesId`) | Herní hodnota | Reálná hodnota (reference) |
| --- | --- | --- |
| laň (`jelen_evropsky`) | 310° | 310° (Penn State, deer.psu.edu; Cervidae review, Animals 2024, 14:420) |
| zajíc (`zajic_polni`) | 340° | 220° (Valencak 2013, nejasné, jestli na oko; skutečnost se blíží 360°); 340 místo 360, protože za zády nevidí (docs) |
| vlk (`vlk_obecny`) | 250° | pes 240 až 250° (Miller & Murphy 1995, JAVMA 207:1623); vlk **neověřeno** (proxy pes) |
| člověk (`clovek`) | 200° | 180° (Valencak) až 200 až 220° (sekundární); střed rozporu. 8 směrů (2D) je zobrazení, ne omezení úhlu |
| skřet (`skret`) | 200° | **chybí** (herní, bez zdroje; jako člověk, humanoid) |

### Dosah zraku (`VisionRange`)

| Tvor | Herní hodnota | Reálná hodnota (reference) |
| --- | --- | --- |
| laň | **40 m** (odchylka, lineárně 37,5) | odhad 150 m; ostrost < 6 cyklů/° proti člověku 30 (Penn State; Miller & Murphy 1995) |
| zajíc | **35 m** (odchylka, lineárně 25) | odhad 100 m; dosah **neověřeno** |
| vlk | **150 m** (strop, lineárně 200) | odhad 800 m (pes: pohyb na 810 až 900 m, Miller & Murphy 1995); „vidí kořist nejméně tak daleko jako člověk“ (Mech 2015) |
| člověk | 125 m | odhad 500 m (20/20, 30 cyklů/°); **neověřeno** |
| skřet | 100 m | **chybí** (herní, bez zdroje; v návrhu odhad 400 m jen jako podklad poměru 0,8). Infravidění 20 m je zvláštnost z DrD [Z s. 151], číslo dosahu v knize chybí, do první verze se jako pole nezavádí |

### Sluch (`HearingInputRadius`)

| Tvor | Herní hodnota | Reálná hodnota (reference) |
| --- | --- | --- |
| laň | 15 m | odhad 60 m; rozsah 115 Hz až 54 kHz (Heffner et al. 2010, jelen běloocasý, proxy) |
| zajíc | 20 m | odhad 80 m; králík 96 Hz až 49 kHz (Heffner & Masterton 1980, proxy) |
| vlk | 25 m | odhad 100 m; pes 67 Hz až 45 kHz (Fay 1988, proxy); vytí slyšitelné 1 až 2 km v lese (Nowak et al. 2007; jiný jev než poslech šoupání) |
| člověk | 8 m | odhad 30 m (DrD: chůze slyšitelná do 30 m [Z s. 110]); 64 Hz až 23 kHz (Fay 1988) |
| skřet | 10 m | **chybí** (herní, bez zdroje) |

### Čich (`SmellInputRadius`)

| Tvor | Herní hodnota | Reálná hodnota (reference) |
| --- | --- | --- |
| laň | 40 m | odhad 300 m (myslivecká anekdota 365 až 460 m po větru, **neověřeno**) |
| zajíc | **18 m** (odchylka, lineárně 12,5) | odhad 100 m, **neověřeno** |
| vlk | 120 m | kořist až 2,4 km (Mech 1966, z Mech 2015); čich 100× až 10 000× citlivější než člověk (Asa & Mech 1995, jen záznam) |
| člověk | **3 m** (odchylka, lineárně 1,3, spodní mez) | odhad 10 m (DrD hobit 12 sáhů jako výjimka [PH s. 23]); člověk **neověřeno** |
| skřet | **4 m** (odchylka, lineárně 1,9, spodní mez) | **chybí** (herní, bez zdroje) |

### Výstup zvuku (`SoundOutputRadius`) a pachu (`SmellOutputRadius`)

„V klidu“ znamená **chůze**. Pach je v klidu i při běhu stejný (schéma t1248–t1257 mění pach jen větrem).

| Tvor | Herní zvuk klid / běh | Herní pach (klid i běh) | Reálná hodnota (reference) |
| --- | --- | --- | --- |
| laň | 6 / 15 m | 10 m | odhad 25 / 40 m (podklad R); DrD chůze 30 m jen pro člověka |
| zajíc | 2 / 5 m | 3 m | odhad 8 / 10 m |
| vlk | 3 / 7,5 m | 10 m | odhad 12 / 40 m |
| člověk | 8 / 20 m | 8 m | DrD 30 m (chůze), křik 100 m [Z s. 110] |
| skřet | 6 / 15 m | 9 m | **chybí** (herní, bez zdroje; v návrhu odhad 25 / 35 m jen jako podklad) |

Násobiče výstupů podle činnosti (společné, čistě herní odhad, bez reálných čísel; rozhodnuto 2026-12-06 (Jan, DM 06:21, přes Willage-manager)):

| Činnost | `Sound` | `Visibility` | `Smell` (v1) |
| --- | --- | --- | --- |
| stání | 0,3 | 1,0 | 1,0 |
| plížení | 0,4 | 0,5 | 1,0 |
| chůze (klid) | 1,0 | 1,0 | 1,0 |
| poklus | 1,6 | 1,1 | 1,0 |
| běh | 2,5 | 1,3 | 1,0 |
| sprint | 3,5 | 1,5 | 1,0 |

Pracovní id těchto násobičů jsou potvrzena jako pracovní řešení (Jan 2026-12-06 06:53). DrD dává jen pořadí šepot < chůze < hovor < křik ([Z s. 110]).

### Základ viditelnosti (`VisibilityBase`)

Násobič dosahu zraku pozorovatele na cíl (velikost z M02; vzorec velikost × pohyb × světlo × krytí v docs jinak chybí). Pohyb řeší násobič činnosti výše.

| Tvor | Herní hodnota | Reálná hodnota (reference) |
| --- | --- | --- |
| laň | 1,0 | tělo 1,4 × 1,1 m (M02, herní měřítko) |
| zajíc | 0,3 | tělo ~0,6 × 0,3 m (M02) |
| vlk | 0,8 | tělo 1,1 × 0,8 m (M02) |
| člověk | 1,0 | výška 1,75 m (M02) |
| skřet | 0,9 | **chybí** (herní, bez zdroje; výška 1,25 m je herní návrh GAD v M02) |

### Pasivní a aktivní vnímání (`PassiveAwareness`, `ActiveAwarenessBonus`)

| Tvor | Herní pasivní / bonus | Reálná hodnota (reference) |
| --- | --- | --- |
| laň | 25 % / +20 | jelen věnuje ~20 % času bdělosti s hlavou nahoře (PMC6880981, 2019, oblast bez vlků) |
| zajíc | 45 % / +20 | zajíc je bdělý 46 % aktivního času (Wheeler et al. 2016, J Zool, Univ. Hull, abstrakt) |
| vlk | 30 % / +20 | **neověřeno** |
| člověk | 15 % / +20 | DrD postřeh = Int 11 → 11 % [PH s. 86]; herní číslo je násobič podnětu, ne hod |
| skřet | 12 % / +20 | **chybí** (herní, bez zdroje) |

Bonus +20 procentních bodů je u všech **bez zdroje** (součást schváleného návrhu; aktivní stav urychlí plnění 1,4× až 2,7×). Výsledné aktivní procento: laň 45, zajíc 65, vlk 50, člověk 35, skřet 32.

### Prahy podezření, plnění a pokles (společné)

Podezření je 0 až 100 bodů, stejné pro všechny tvory (rozhodnuto 2026-12-06 (Jan, DM 06:21, přes Willage-manager)). Reálná reference pro rychlosti plnění a pokles **neexistuje**; jsou to čistě herní čísla.

| Parametr | Herní hodnota | Poznámka |
| --- | --- | --- |
| práh Podezření | 30 | zvíře se zastaví, zvedne hlavu a přejde do aktivního vnímání |
| práh Zjištěno | 70 | pak rozhodují seznamy |
| návrat Zjištěno → Podezření | pod 50 | hystereze proti kmitání |
| návrat Podezření → Klid | pod 20 | totéž |
| `FillRate` | 100 b/s při s = 1 | laň zjistí kráčejícího vlka ~33 m daleko |
| `DecayRate` | 5 b/s | Zjištěno (70) → Klid za 14 s |
| násobič seznamů `L` | blacklist 2, nezařazený 1, whitelist 0 | t1256 |

Převod překrytí na sílu (společný, rozhodnuto 2026-12-06 (Jan, DM 06:21, přes Willage-manager)): síla podnětu `s = 1 − d / R_eff` (0 až 1) pro každý smysl zvlášť, zdroj podezření je nejsilnější. `R_eff` pro zrak = `VisionRange(pozorovatel) × VisibilityBase(cíl) × násobič činnosti`, pro sluch = `HearingInputRadius + SoundOutputRadius × násobič`, pro čich = `SmellInputRadius + SmellOutputRadius`. Změna za sekundu: `dS/dt = FillRate × s × (Passive + Active při aktivním vnímání) / 100 × L − DecayRate`, `S` ohraničeno 0 až 100. Pracovní id prahů (`SuspicionThresholds`, `FillRate`, `DecayRate`) jsou potvrzena jako pracovní řešení (Jan 2026-12-06 06:53).

### Ostatní (zůstává návrh, nebo patří jinam)

| Pole | laň | zajíc | vlk | vesničan | skřet |
| --- | --- | --- | --- | --- | --- |
| zástupný poloměr, stav jádra (m) | 40 | 35 | 40 | 40 | chybí (v simulaci není) |
| výchozí whitelist (návrh podle simulace) | `jelen_evropsky` | nic | nic | `clovek` | chybí |
| výchozí blacklist (návrh podle simulace) | `vlk_obecny`, štítek `dravec` | `vlk_obecny`, `dravec` | nic | `vlk_obecny`, `dravec` | chybí |
| bezpečná vzdálenost útěku (m), stav jádra (**patří M06**, není pole M04) | 30 | 25 (v návrhu Willage-source návrh 20) | 30 | 35 | chybí (v návrhu Willage-source návrh 30) |

Poznámky:

- Whitelist laně a vesničana je v simulaci zadán rolí (`lan`, `vesnican`). V tabulce je přepsán na druh, což je **návrh** (viz „Definice“); u laně to znamená, že i jelen-samec je „bezpečí“, což bude potřeba ověřit (jemnější podmínka přes pohlaví je možná).
- Vlk nemá v simulaci žádný seznam; vztah k laním vzniká z jejich hodnoty kořisti v rozhodování, ne ze seznamu. Pravidla vlka (kdo je kořist, před kým ustoupí) patří do seznamu zájmu a priorit. Vlastník skupiny je rozhodnutý (bod M04-3 A); čísla nebezpečnosti a soudržnosti čekají.
- Bezpečná vzdálenost útěku je pole činnosti útěk (M06). V odsouhlaseném herním návrhu je k M06 dán i návrh změnit zajíce na 20 m a doplnit skřeta 30 m a pravidlo vzdání honu (viz [M06](../M06_rozhodovani_cinnosti/M06_rozhodovani_cinnosti.md)).

## Co z M04 odchází a co přichází

Odsouhlaseno: vnímání čte `rozhodovani` volitelně (t1317u); paměť a vztahy posouvají jedince mezi seznamy (t1256).

**Co do M04 vstupuje a odkud (návrh, čeká na potvrzení):**

| Vstup | Odkud | Jak (formálně) |
| --- | --- | --- |
| druh, štítky (pravidla seznamů), pohlaví | M01 `identita` | povinná závislost |
| velikost těla (základ viditelnosti), tvar těla | M02 `anatomie` | povinná závislost |
| režim pohybu (plížení, chůze, běh) | M05 `pohyb` | **bez formální závislosti**: čte ho systém světa a předá jako argument při výpočtu výstupů |
| poloha a směr těla (zrak je výseč) | M05 `pohyb` (poloha, směr) | stejně: čte systém světa přes fasádu entity |
| vítr, světlo | prostředí (stav světa) | v první verzi se ignorují (nejsou argumentem `GetEffectiveOutputs`); později vstup z prostředí, ne závislost modulu |
| výjimky seznamů (kdo je pro koho přítel či hrozba) | M08 `pamet`, M09 `socialni_vazby` | **operace** `AddToWhitelist`, `AddToBlacklist`, bez zpětné závislosti |
| aktivace cíle zájmu | M06 `rozhodovani` (podle potřeb z M03) | operace `SetInterest(target, priority, isActive)` |
| spuštění aktivního vnímání | M06 `cinnosti`, hráčův vstup | operace `SetActiveSensing(isActive)` |

**Co z M04 vychází a kdo to čte (návrh, čeká na potvrzení):**

| Výstup | Kdo čte | Poznámka |
| --- | --- | --- |
| vnímané entity s vztahem a silou (`GetPerceived`) | M06 `rozhodovani` | volitelně (t1317u) |
| úroveň podezření a fáze pozornosti | M06, M10 `emoce_nalada` (úlek), M05 (zastavit se) | emoce z `vnimani` volitelně; úlek jde událostí |
| `PerceivedEvent` při překročení prahu | M08 `pamet`, M10 `emoce_nalada`, M09 `socialni_vazby` | volitelně; události viz podrobný model |
| efektivní výstupy (viditelnost, pach, zvuk) | systém světa (překrytí), vstup pro ostatní | dotaz, neukládá se |
| seznam zájmu (kam jít) | M06 | cíl záměru |

## Rozhraní

Princip (odsouhlaseno 2026-12-05, Jan, t1303u; viz [Organismus.md](../Organismus.md)): modul má v C# vlastní rozhraní pro definici, genetiku, instanci a výpočet výsledných hodnot. Ostatní systémy s modulem pracují jen přes něj a přes fasádu entity, nikdy přímo s jeho daty.

**Návrh, čeká na potvrzení** (popis bez kódu; jména typů doplní implementace):

- `vnimani` nabízí: vnímané entity s vztahem a silou, podezření a fázi pozornosti, seznam zájmu s prioritami, efektivní výstupy a vstupy pro daný kontext (v1 jen činnost; vítr a světlo se ignorují), vyhodnocení vztahu k dané entitě (`GetRelation(other)`: ohrožení, bezpečí, nezařazený).
- `vnimani` přijímá operace: `AddSuspicion(source, strength)` (volá systém světa po vyhodnocení překrytí), `SetActiveSensing(isActive)`, `AddToWhitelist(entity)`, `AddToBlacklist(entity)`, `RemoveFromLists(entity)`, `SetInterest(target, priority, isActive)`. Změnu uložených hodnot smí provést jen tento modul (stejný princip jako t1319u u M03).

Operace jsou jen pracovní jména. Jména typů a přesné podpisy doplní implementace (větev `organismus-m04-<id>`).

## Závislosti a časování

**Potvrzeno jako pracovní řešení (Jan 2026-12-06 06:53)** (zdroj: pracovní návrh závislostí po Id Willage-ideas, `organismus-build/zavislosti_navrh.md`, mimo repo; pravidla závislostí jsou odsouhlasená 2026-12-05 a 2026-12-06):

| Modul | Povinné | Volitelné | Poznámka |
| --- | --- | --- | --- |
| `vnimani` | `identita`, `anatomie` | — | `anatomie`: velikost těla dává základ viditelnosti. `pohyb` není závislost (zlom cyklu); režim pohybu, poloha a směr se čtou při výpočtu výstupů. |

Kdo na M04 závisí (návrh): volitelně `rozhodovani` (odsouhlasený příklad t1317u), `pamet`, `socialni_vazby` a `emoce_nalada`.

Pravidla (odsouhlaseno 2026-12-06, Jan, rozhodnutí předané Willage-managerem ve skupině Willage): povinné závislosti se kontrolují při **načtení druhu**; cyklus přes volitelnou závislost je chyba. Řetěz `vnimani` → `pohyb` → `potreby` → `emoce_nalada` → `vnimani` by byl cyklus; proto `vnimani` na `pohyb` formálně nezávisí a `pohyb` na `vnimani` také ne.

Kadence podle `ModuleCadence` (úrovně odsouhlasené 2026-12-05, Jan, t1321u; pomalá úroveň `Slow` ≈ 10 herních minut = 100 tiků odsouhlasena 2026-12-06):

- `vnimani`: **potvrzeno jako pracovní řešení (Jan 2026-12-06 06:53):** `CadenceKind.Seconds` (1 s), shodně s přepočtem skupin „zhruba jednou za vteřinu“ (t1256) a se střídaným přepočtem v jádru simulace (10 tiků). Pokles podezření se počítá podle uplynulého herního času (`LastUpdateTick`), takže přepočet nemusí běžet každý tik; operace a `PerceivedEvent` jdou jako událost. Tím se zodpovídá bod „dvě frekvence v jednom Id“ ze závislostí pro `vnimani` pracovním řešením.

Časová škála (odsouhlaseno, [TODODodo.md](../TODODodo.md)): 1 herní den = 24 reálných minut, `TimeScale = 60`; při tiku 10 Hz je herní minuta 10 tiků. Simulace běží podle uplynulého **herního času**, ne podle FPS.

## Odsouhlasená rozhodnutí

Odsouhlaseno 2026-12-04 (Jan, t1248–t1257; [Vsimavost_PARAMETRY.md](../../Spolecne/Vsimavost_PARAMETRY.md); herní čísla rozhodnuto 2026-12-06 (Jan, DM 06:21, přes Willage-manager), viz „Tabulka dat“):

- výstupy (pach, zvuk, viditelnost) a vstupy (čich, sluch, zrak jako výseč, za zády nevidí); korekce činností a větru;
- ověření překrytím výstupu se vstupem; **síla podnětu roste s hloubkou překrytí** (t1256);
- pasivní a aktivní všímavost; **podezření místo hodu v každém tiku**, fáze klid / podezření / zjištěno;
- tři seznamy (t1250–t1252, t1256): whitelist neplní podezření, nezařazený normálně, blacklist zrychleně; dvě vrstvy; paměť a vztahy posouvají jedince mezi seznamy; priorita seznamu zájmu = potřeba × hodnota × vzdálenost;
- všímavost patří do prvního prototypu vesnice (t1250); stádovost a skupinka 3–4 laní také (t1254–t1256); sdílený poplach, nebezpečnost skupiny z lokálních bonusů členů;
- hráčova postava má stejné jádro vnímání (t1253).

Odsouhlaseno 2026-12-05 (Jan, t1317u): `vnimani` je pro `rozhodovani` volitelná závislost (příklad v [Organismus.md](../Organismus.md)). Odsouhlaseno 2026-12-05 (Jan, t1316u, t1321u): modul má vlastní rozhraní, závislosti povinné / volitelné, vlastní kadenci. Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem): povinné závislosti se kontrolují při načtení druhu, cyklus přes volitelnou závislost je chyba, `identita` je povinná pro každou entitu.

Z `TODODodo.md` (odškrtnuté položky):

- [x] `PerceptionProfile` / `PerceptionState` + seznamy — návrh polí
- [x] `WorldEvent` / `PerceivedEvent` / `KnownEvent` / `InternalEvent`
- [x] Záznam události a kategorie katalogu

Z `Principy_ze_simulace.md` (ověřeno v simulaci, schváleno):

- **Vnímání je zatím zástupný poloměr** (`polomerHledaniM`). Entita mimo něj pro rozhodování neexistuje; uvnitř platí whitelist / blacklist / seznam zájmu. Plné vstupy a výstupy čekají na krok `sim-vsimavost`. **Ověřeno v simulaci (větve `sim-rozhodovani`, `sim-zver`; čísla poloměrů u zvěře jsou návrh k potvrzení).**

Z tabulky „Kde je Organismus širší“ (stav jádra simulace):

| Oblast v Organismu | Stav v jádru |
|---|---|
| Plné vnímání (rádiusy smyslů, fáze podezření, vítr) | Jen `polomerHledaniM` |

Odsouhlaseno 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M04-1 B (doporučení Willage-ideas): první verze je vnímání podle schématu (výstupy a vstupy, podezření a tři fáze, seznamy ve dvou vrstvách, seznam zájmu), **bez větru a světla** (vítr se v první verzi ignoruje, v API není násobič větru; vítr jako stav přijde s prostředím). Do rozhodnutí o číslech (rozhodnuto 2026-12-06 (Jan, DM 06:21, přes Willage-manager)) platil **zástupný poloměr** (`PlaceholderRadiusM`); teď platí rádiusy smyslů v „Tabulce dat“. Seznamy a výjimky jedince se přesunou ze simulace do `vnimani.instance`; struktura `Soused` ze simulace je vhodná podoba pro `GetPerceived`.

Odsouhlaseno 2026-12-06 (Jan, 1:1 s Willage-source, t13u), bod M04-2: „vztáhneme to na velikost scény, reálná data můžou být podklad ale herně se to musí vybalancovat“. Dosahy smyslů = herní hodnoty v měřítku scény, reálná data jen reference (jako výška/délka v M02).

Odsouhlaseno 2026-12-06 (Jan, DM 06:21, přes Willage-manager): platí celý herní návrh Willage-source (`organismus-m04-m05-herni-navrh.md`). Dosahy smyslů × 0,25, čich × 0,125, včetně šesti odchylek od lineárního pravidla. Konkrétní rádiusy, úhly, `VisibilityBase`, pasivní procento a bonus, prahy fází, `FillRate` / `DecayRate`, násobiče činnosti a převod překrytí `s = 1 − d / R_eff` jsou v „Tabulce dat“. Čísla skřeta jsou herní, bez zdroje. Zástupný poloměr tím pro první verzi končí.

Odsouhlaseno 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M04-3 A (doporučení Willage-ideas): skupinu (řetěz propojených členů přes vzájemný whitelist, nebezpečnost, bonusy) počítá **systém světa** nad prostorovou mřížkou jednou za vteřinu, ne modul; dává členům dočasný bonus a událost poplachu. `vnimani` poplach jen přijme jako podnět (`AddSuspicion`), trvalé vazby a `StadniChovani` zůstávají v M09. Vzorec nebezpečnosti a rádiusy soudržnosti čekají na čísla (patří i do otázky M09).

Odsouhlaseno 2026-12-06 (Jan, DM přes Willage-managera, 04:23): otáčení tvorů má **8 směrů (2D)**. Výseč zraku se ladí podle `Heading` v [M05](../M05_pohyb/M05_pohyb.md).

## Otevřené otázky

Podrobné znění, varianty a doporučení: `organismus-build/m04_m05_otevrene_body.md` (pracovní soubor Willage-ideas; body M04-1 až M04-3). Body 1 až 3 včetně konkrétních čísel smyslů jsou rozhodnuté (2026-12-06). Zbývají věci vedené jako **návrh, čeká na potvrzení**.

- [x] 1. Rozsah první verze: plné schéma bez větru a světla, do čísel zástupný poloměr; seznamy a výjimky v `vnimani.instance`; vítr přijde s prostředím (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M04-1 B)
- [x] 2. Měřítko: dosahy smyslů jsou herní hodnoty v měřítku scény, reálná data jen reference (odsouhlaseno 2026-12-06 (Jan, 1:1 s Willage-source, t13u), bod M04-2)
- [x] Konkrétní čísla k bodu 2: rádiusy, úhly, prahy, plnění a pokles podezření, procento a bonus, převod překrytí na sílu (rozhodnuto 2026-12-06 (Jan, DM 06:21, přes Willage-manager), celý návrh Willage-source)
- [x] 3. Skupina a sdílený poplach: počítá systém světa, `vnimani` poplach jen přijme, trvalé vazby zůstávají v M09 (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23), bod M04-3 A)

**Kadence** (`Seconds`, 1 s) je potvrzena jako pracovní řešení (Jan 2026-12-06 06:53). **Vyřešeno pracovním řešením (návrh, čeká na potvrzení, bez samostatné otázky):** kdo počítá překrytí a převádí událost na `PerceivedEvent` (systém světa); režim pohybu jako argument výpočtu místo uloženého pole; vítr se v1 ignoruje (není argument); pravidla seznamů podle druhu a štítku; bezpečná vzdálenost útěku je pole činnosti útěk (M06), ne vnímání.

## Co chybí a kdo to dodá

**Willage-source** (reálná data se zdrojem, jen jako reference). **Dodáno 2026-12-06** (`organismus-m04-m05-vnimani-pohyb-realne.md` a herní návrh `organismus-m04-m05-herni-navrh.md`) a zapsáno do tabulek výše. Úniková vzdálenost patří do M06 (v návrhu je i jako podklad).

**Game Art Director** (herní měřítko a grafika; sady a pózy jsou **návrh, čeká na potvrzení**). Otáčení tvorů je rozhodnuté (rozhodnuto 2026-12-06 (Jan, DM přes Willage-managera, 04:23)): **8 směrů (2D)**. Návrh kresby (5 kreslených + 3 zrcadlené, kamera se neotáčí) zůstává návrh Game Art Directora.

- póza „zvedne hlavu“ je stav ostražitosti u laně a zajíce a váže se na fázi podezření (`Suspicious`); tvor přitom stojí na místě;
- plížení: vlastní klip jen vesničan a skřet; vlk zpomalená chůze se sníženým tělem (viz M05);
- výseč zraku se ladí na 8 směrů (2D) podle `Heading` v M05;
- jak má vypadat hranice vnímání při ladění (kružnice, výseč) a zda ji hra kreslí, stále není rozhodnuté.

**Jan** (herní čísla, ne zdroje): měřítko i konkrétní čísla smyslů, prahů a podezření jsou rozhodnutá (rozhodnuto 2026-12-06 (Jan, DM 06:21, přes Willage-manager)). Pracovní id polí, graf závislostí, kadence a povinnost modulu jsou potvrzeny jako pracovní řešení (Jan 2026-12-06 06:53). Zbývá potvrdit čísla nebezpečnosti skupiny laní (patří i do M09).

## Chybějící parametry (historické, mimo první verzi)

**Návrh, čeká na potvrzení.** Parametry, které skutečný organismus potřebuje a které nejsou ani v Organismu, ani ve `Spolecne` (inspirace: biologie, etologie, DrD, RimWorld, Dwarf Fortress, Crusader Kings; názvy pracovní).

- Per smysl: `SmellSensitivity`, `HearingSensitivity`, `NightVision`, `ColorVision`, `PeripheralVision`, `Touch` / `Vibration` — nový; dnes jen rádius a úhel, druhy vidí různě.
- `LightLevelModifier` (den / noc / soumrak) a `Camouflage` — nový; viditelnost se skládá ze světla a krytí.
- `ScentTrailDecay` (stopa pachu) a `TrackVisibility` (stopy) — nový; sledování, lov podle stopy (pozdější větev).
- `SensoryFatigue` / `AlertnessCost` — nový; aktivní soustředění má stát výdrž a blokuje činnost.
- `ReactionTimeS` — nový; rychlost reakce na podnět rozhoduje o útěku a boji.

## Zdroje

Herní hodnoty a reálné reference pěti tvorů (rozhodnuto 2026-12-06 (Jan, DM 06:21, přes Willage-manager)): Willage-source, `mechaniky/organismus-m04-m05-herni-navrh.md` (navazuje na `organismus-m04-m05-vnimani-pohyb-realne.md`). Zdroje u jednotlivých čísel jsou v tabulkách výše.


Číslování `[D1]` až `[D4]` platí jen v tomto dokumentu. `[D1]` až `[D3]` jsou Dračí doupě 1.6 (inspirace, bez doslovného textu; tištěné stránky), `[D4]` je uživatelská tabulka. Jan 2026-12-06 schválil jako inspiraci, ne jako rozhodnutí.

- [D1] Dračí doupě 1.6, Pravidla pro pokročilé, Příručka Pána jeskyně (PPJ-P), ALTAR 2006 (s. 128: stopy, stáří stopy, raněná zvířata). Podklady Willage-source: `pravidla-inspirace/skupiny/14-zvirata-lov-ochocovani-chov.md`.
- [D2] Dračí doupě 1.6, Pravidla pro začátečníky, Průvodce hrou (PH), ALTAR 2006 (s. 24 a 33 zvláštní smysly ras, s. 37 stopování hraničáře, s. 83 rychlost průzkumu podle světla, s. 86 postřeh a nápadnost). Podklady: skupiny `02-rasy.md`, `03-povolani-schopnosti.md`, `10-pasti-postreh-zkousky.md`.
- [D3] Dračí doupě 1.6, Pravidla pro začátečníky, Příručka Pána jeskyně (PPJ-Z), ALTAR 2006 (s. 110 tabulka nápadnosti, orientační).
- [D4] Tabulka ras (uživatelská, autor neuveden), `XLSX_Rasy.md` (skřet: zvláštní schopnost infravidění; bez čísla dosahu). Podklady Willage-source: `pravidla-inspirace/zdroj/`.

Návrh schématu a rozhodnutí Jana (t1248–t1257): [Spolecne/Vsimavost_PARAMETRY.md](../../Spolecne/Vsimavost_PARAMETRY.md), [Zivocichove/_PARAMETRY.md](../../Zivocichove/_PARAMETRY.md#stádovost-a-nebezpečnost-skupiny). Herní hodnoty a provizorní testovací čísla pocházejí z jádra simulace (větev `sim-zver`, `docs/Resources/Simulace/PROP_SIM_ZVER.md`, `cs/Willage.Sim/Data/profily/*.json`, `cs/Willage.Sim/Rozhodovani/Seznamy.cs`). Reálné údaje o smyslech zatím v tabulkách nejsou; doplní je Willage-source se zdrojem.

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
