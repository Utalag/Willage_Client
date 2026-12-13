# Plán řezu 4 M06: lov (WF.Hunt) osamělého vlka

Stav: návrh k schválení Janem, 13. 12. 2026. Po schválení je plán závazný
pro implementaci na větvích `m06-rez-4a` a `m06-rez-4b` (návrh rozdělení
v sekci 8, rozhodnutí R4-01). Dokument patří po schválení do repa vedle
plánu řezu 3:
`docs/Resources/Organismus/M06_rozhodovani_cinnosti/PLAN_M06_REZ4.md`.

Značení původu tvrzení, stejně jako v plánu řezu 3:

- **ROZHODNUTO** — rozhodnutí Jana, plán je znovu neotevírá.
- **OVĚŘENO** — tvrzení přečtené v repu na main `a80bf83` při psaní plánu.
- **PRACOVNÍ** — pracovní hodnota ke kalibraci, není rozhodnutí.
- **NÁVRH** — návrh k rozhodnutí Jana, číslovaný R4-01 až R4-12 v sekci 3.2;
  u každého je doporučení a zamítnutá alternativa.
- **ODCHYLKA** — vědomý rozdíl proti specifikaci, zapisuje se do DEV záznamů
  v `KONCEPT_ORGANISMU.md` v rámci řezu, ne tiše.

## 1. Kontext a zdroje pravdy

### 1.1 Kde řez 4 stojí v dráze řezů

OVĚŘENO (plán řezu 3, sekce 2 a 13–14; main `a80bf83`): řezy 1, 2A, 2B, 3A
a 3B jsou mergnuté po auditech. Řez 3 dal provádění workflow strany jelena:
WF.Idle, WF.Rest, WF.Escape, WF.Eat a WF.Drink, scénář SCN.07, Mermaid graf
workflow jelena a kontrolu shody tabulky přechodů X8. Dráha řezů z plánu
řezu 3 pokračuje: **řez 4 lov, řez 5 krmení a mrtvola, řez 6 přerušení
bojem**. Tento plán je řez 4.

Důsledek pořadí: řez 4 loví a chytá, ale nekrmení (řez 5) ani nebojuje
(řez 6). Hranice s oběma řezy jsou v sekci 4.6 a 7 vymezené tak, aby řez 4
šel mergnout a auditovat samostatně a aby řezy 5 a 6 nemusely měnit
sémantiku kroků lovu, jen doplnit navazující workflow a události.

### 1.2 Zdroje pravdy

V pořadí závaznosti:

1. Rozhodnutí Jana (sekce 3.1) a pravidla repa `AGENTS.md`.
2. Specifikace: `docs/Resources/Organismus/KONCEPT_ORGANISMU.md` (X5 katalog
   činností, X8 stavy a přechody ST.Hunt/TR.Hunt, X9 scénář SCN.WD.01–14,
   X11 otevřené body, X12 odchylky) a
   `docs/Resources/Organismus/M06_rozhodovani_cinnosti/M06_rozhodovani_cinnosti.md`
   (S2 klíče, S4 operace a události, S5 parametry, S6 WF.Hunt).
3. Zásady API `docs/Resources/Organismus/ZASADY_API.md`.
4. Plán řezu 3 včetně sekcí 13 a 14 (stav po auditech 3A a 3B) — zejména
   rozhodnutí o držení záměru, `CompletionReason`, hysterezi L1 a důvodu
   vyřazení `TargetInDanger`, na která řez 4 navazuje.
5. Kód na main `a80bf83` (sekce 2). Kde se kód a specifikace rozcházejí,
   plán to hlásí jako odchylku nebo otevřený bod, neopravuje tiše.

### 1.3 Zásada obecného modelu

ROZHODNUTO (Jan opakovaně, naposledy 12. 12. 2026): Organismus je obecný
model; vlk a jelen jsou příklady promítnuté do modelu, konkrétní organismus
určuje konfigurace. Plán proto nikde nezavádí typ „vlk“ ani „jelen“ do kódu:
lov je činnost ACT.Hunt s workflow WF.Hunt, parametry lovu jsou konfigurace
jako data a referenční tvorové v testech (`ReferenceCreatures`) jsou jen
pracovní testovací data. Kde plán mluví o vlkovi a jelenovi, mluví o
scénáři, ne o kódu.

## 2. Ověřený stav repa (main `a80bf83`)

Vše v této sekci je OVĚŘENO čtením kódu a specifikace 13. 12. 2026.
Baseline testů ověřená spuštěním: **OK 1286, chyb 0** (první běh OK 1285,
chyb 1 — známý nestabilní test výkonu sestavení při 1 000 entitách na
sdílené VM, práh 2,5 ms se neuvolňuje). Tik 1 000 entit s krokem Rest
cca 0,42–0,54 ms.

### 2.1 Co už pro lov existuje

- `ActivityCatalog` má definice Hunt (potřeba Hunger, cíl Entity/Prey,
  náklady čas/únava/materiál 0,5/0,5/0), Search a Pursue (spouštěč parent,
  zdroj WF.Hunt, nikdy samostatné záměry — OPEN.66) a Feed (Hunger,
  WF.Feed, řez 5). `StartStepFor` už mapuje WF.Hunt na `ST.Hunt.hlad`.
- Sestavování kandidátů v `DecisionModule` už kandidáta Hunt vytváří:
  z vnímaných entit filtrovaných vztahem jiným než Safety, silou > 0 a
  shodou druhu ve světě (Prey pro Hunt), kapacita 15 běžných kandidátů
  plus rezerva Idle, pořadí deterministické podle konfigurace a id cíle.
  Přípustnost v pořadí UnknownActivity → TriggerNotMet → HuntPaused →
  MissingMeans → TargetInvalid → TargetInDanger. Pauza lovu se tedy už
  dnes vyhodnocuje přes `hunt_pause_until_tick` a důvod vyřazení
  `HuntPaused` je v logu i trace.
- `IDecision.SetHuntPauseUntil(long)` existuje (rozhodnutí Jana z řezu 2:
  klíč vlastní modul rozhodování, ne činnosti, aby nevznikl cyklus
  závislostí). Veřejná operace `IsHuntPaused` neexistuje záměrně; čtení je
  interní v `DecisionModule`.
- `ActivityOutcome` má hodnoty None/InProgress/Completed/Interrupted/
  Failed/**Caught**; Caught zatím nikdo nenastavuje, je rezervované pro
  řez 4.
- `DecisionConfiguration.Default` obsahuje Hunt, Eat, Drink, Rest, Idle.
- Diagramy: `docs/Resources/Organismus/diagramy/` obsahuje graf kostry
  rozhodování a graf workflow jelena (`m06-workflow-jelen.mmd`, 22 uzlů,
  17 přechodů), offline generátor `generuj_diagramy.py` a
  `kontrola_shody.py`. README diagramů výslovně říká, že navazující grafy
  (lov, přehled chování) přijdou s řezy 4 až 6.

### 2.2 Co pro lov chybí — jádro řezu 4

- **Provádění WF.Hunt neexistuje.** `ActivitiesModule.StepActivity` umí
  Idle/Rest/Escape/Eat/Drink; vše ostatní končí `Fail` přes
  `NotifyEvent(WorkflowFailed)`. Kandidát Hunt tedy už dnes může vyhrát
  L3, ale jeho provedení okamžitě selže. Zároveň `ValidateCompleteness`
  vyžaduje, aby každá činnost rozhodovací konfigurace kromě Idle byla
  v `ExecutedActivities`, takže konfigurace vlka s Huntem dnes buď nejde
  složit, nebo Hunt při každém výběru selhává. Řez 4 tuto díru zavírá.
- Tabulka `WorkflowTransitions` v `ActivityCatalog` má jen 17 řádků strany
  jelena; řádky WF.Hunt chybí, takže kontrola shody lov nekryje.
- Klíč `chase_started_tick` (specifikace M06.S2, vlastník činnosti) není
  deklarovaný; plán řezu 3 ho výslovně odložil do řezu 4. `OwnedValues`
  činností jsou dnes přesně `action_outcome`, `action_arrived`,
  `action_elapsed_ticks`.
- Operace specifikace M06.S4 `EvaluateChase`, `ReportChaseCaught`,
  `ReportChaseFailed` a události `HuntGivenUp`, `HuntPaused` v kódu jako
  veřejné API neexistují. `DecisionEvents` má IntentSelected/Interrupted/
  Completed, ForcedRestTriggered, DecisionRecorded, TargetLost,
  CombatStarted.
- `IWorldQuery` umí `TryGetEntity(id, out WorldEntityInfo{EntityId, X, Z,
  Kind})` a `TryGetNearestResource`. `WorldEntityInfo` **nenese rychlost,
  režim pohybu, fázi povědomí ani živý/mrtvý stav** kořisti. Lovec tedy
  dnes z kontraktu světa nepozná, jestli kořist utíká (krok
  `ST.Hunt.utika`), a nepozná ani to, že kořist zemřela.
- `PerceivedEntity(EntityId, Strength, Relation)` nenese polohu ani smysl;
  poloha se čte ze světa. `AwarenessPhase` je fáze vlastního vnímání
  lovce; fázi kořisti lovec přes žádný kontrakt nečte.
- **Hunt není držený záměr.** Držení proti přepočtu v kadenci platí jen pro
  Escape z L1 a vynucený Rest z L2 (`IsHeldIntent`). Běžící lov může
  kadence L3 přepnout na jinou činnost, pokud ji pustí závazek a
  hystereze. Uprostřed stíhání je to nežádoucí (sekce 4.7, návrh R4-06).

### 2.3 Časové jednotky — ověřený rozpor specifikace

OVĚŘENO v kódu (`ModuleCadence`): TickHz = 10, TicksPerGameMinute = 10,
TicksPerGameHour = 600. Jedna reálná sekunda simulace je jedna herní
minuta; herní den je 24 reálných minut. Pohybová rychlost je v metrech za
reálnou sekundu (krok = rychlost/10 na tik), sprint pool se čerpá
v reálných sekundách, únava běhu je 60 bodů za herní hodinu.

OVĚŘENO ve specifikaci M06.S5: parametr `hunt_pause_s = 600` s převodem
„600 × tick frequency (10 Hz = 6000 ticks)“ a `hunt_max_chase_s` výchozí
180, rozsah 120–300. Převod ve specifikaci je tedy **sekundy × 10 tiků**,
tedy reálné/simulační sekundy. Kdyby šlo o herní sekundy podle
`ModuleCadence`, pauza by byla 100 tiků a strop stíhání 30 tiků, tj.
3 reálné sekundy — za tu dobu lovec při rozdílu sprintových rychlostí
vlka a jelena (10,4 vs 9,3 m/s, referenční data) zkrátí vzdálenost
o cca 3 m a úlovek ze stíhání by byl prakticky nemožný. Slovo „herní“
v zadání a debatách je s převodem specifikace v rozporu. Plán to řeší
návrhem R4-03 a odchylkou DEV (sekce 10); do rozhodnutí Jana platí
převod specifikace.

### 2.4 Referenční hodnoty pro scénář (pracovní testovací data)

OVĚŘENO v `ReferenceCreatures` a modulech potřeb/pohybu/vnímání; vše
PRACOVNÍ, ne rozhodnutí:

- Rychlosti: jelen plížení 0,6, chůze 1,4, běh 6,0, sprint ×1,55 = 9,3 m/s;
  vlk plížení 0,6, chůze 1,4, běh 6,5, sprint ×1,6 = 10,4 m/s.
- Vnímání: jelen zrak 310°/40 m, vlk 250°/150 m.
- Sprint pool: `SprintSecondsPerPoint` 2 s/bod, obnova 120 s při Rest;
  sprint lze začít jen ve stupni Rested a s kladnou zásobou
  (`BeginSprint`), stupně únavy Rested/Tired/Exhausted/FullyExhausted/
  Collapsed podle násobků výdrže; nejrychlejší povolený pohyb: Collapsed
  žádný, FullyExhausted Crawl, Exhausted Trot, Tired Run, Rested Sprint
  při kladné zásobě, jinak Run.
- Hlad 0→100: jelen 24, vlk 96 herních hodin; žízeň 24 h všichni.

Důsledek pro mechaniku: sprintová zásoba vlka (výdrž 18, 2 s/bod plus
bonus obratnosti) je řádově desítky reálných sekund; stíhání rozhodne
zásoba a únava dřív, než časový strop 180 s. Časový strop je pojistka,
ne hlavní brzda — přesně jak specifikace zamýšlí (RULE.M06.ChasePhysics:
úlovek plyne z rychlostí a sprint poolu, ne z hodu).

## 3. Rozhodnutí vlastníka a návrhy k rozhodnutí

### 3.1 Rozhodnuté Janem — plán respektuje, znovu neotevírá

1. **Lov v1 je sight-only lov osamělého vlka** (OPEN.01, blok A,
   11. 12. 2026). Více nezávislých osamělých vlků je dovoleno; sociální
   osa lovu je první krok po v1. Sluch a čich jako spouštěče stopování
   (TR.Hunt.07/08) jsou ve specifikaci `pozdeji`.
2. **Hodnocení nebezpečí lovce se ve v1 přeskakuje** (ST.Hunt.nebezpecnost
   a nebezp_hon jsou `pozdeji`; prahy nebezpečí OPEN.13 po v1).
3. **Ztráta kořisti při plížení znamená vzdání honu** (větev
   ST.Hunt.ztrata → TR.Hunt.39 → vzdání; X9 větev A).
4. **Výpad přechází do boje** (TR.Hunt.41 vypad → boj). Vlastní boj a
   přerušení bojem je řez 6; hranice v sekci 4.6.
5. **Pauza po neúspěšném honu 600 s** přes `hunt_pause_until_tick` a
   `SetHuntPauseUntil` (parametr rozhodnutý, převod na tiky viz R4-03).
6. **Vzdání honu při prvním z:** ztráta kořisti z vnímání, únava ve stupni
   Tired nebo prázdný sprint pool, časový limit stíhání 2–5 minut,
   výchozí 3 (PRACOVNÍ hodnota ke kalibraci, rozsah rozhodnutý).
7. **Úspěšnost lovu kolem 20 % má vyjít z mechaniky** — žádný hod na
   úlovek, žádná pravděpodobnost v kódu lovu (RULE.M06.ChasePhysics).
8. **Po úlovku následuje krmení** (řez 5); **hlad klesá až krmením, ne
   úlovkem**. Krmení je přerušitelné, mrtvola přetrvává jako zdroj a může
   ji převzít jiný vlk; doba trvání mrtvoly OPEN.19 je řez 5.
9. **Spouštěč lovu ve v1 je hlad.** Zábava (hra) a učení jako trénink jsou
   debatované koncepty; ve specifikaci jsou starty ST.Hunt.zabava a
   ST.Hunt.uceni `pozdeji` a potřeby pro ně v M03 neexistují (TR.Hunt.02/03
   „potřeba není v M03 → otevreno“). Řez 4 je výslovně odkládá (sekce 7);
   rozpor se specifikací tu není, specifikace říká totéž.
10. **Search končí časovým limitem** (OPEN.06 varianta A, Jan
    11. 12. 2026); prohledaná místa až po v1 s M08. Hodnota limitu je
    otevřená (R4-02).
11. Závazné korekce z řezu 1 a pravidla řezů 2–3: anglické názvy typů a
    rozhraní, české jen datové identifikátory modulů a klíče specifikace,
    XML dokumentace česky; žádné mrtvé klíče `OwnedValues`; 0 B alokací
    v ustáleném tiku včetně logu; tik 1 000 entit pod 2,5 ms s logováním
    i bez; determinismus hashem celého logu; Mermaid graf shodný s kódem;
    žádné tiché opravy specifikace; stávající testy, fingerprinty a
    goldeny se bez souhlasu Jana nemění; jedna větev na krok, malé
    commity, merge do main jen po auditu a souhlasu Jana; po dokončení
    větve hlásit Janovi odkaz na větev, resp. poslední commit.

### 3.2 Návrhy k rozhodnutí Jana

Každý návrh má doporučení; bez rozhodnutí Jana se v implementaci použije
doporučení a v reportu větve se to výslovně uvede.

**R4-01 Rozdělení na 4A/4B.** Doporučení: **rozdělit**.
4A = jádro provádění lovu (konfigurace, klíče, kroky WF.Hunt, vzdání,
pauza, úlovek, jednotkové testy). 4B = integrace (scénáře SCN.08/09 dvou
organismů, Mermaid graf lovce a rozšíření kontroly shody, alokace a
výkon, DEV záznamy). Zdůvodnění v sekci 8. Zamítnutá alternativa: jedna
větev `m06-rez-4` — audit by nesl zároveň novou sémantiku kroků i nový
dvouorganismový testovací rig a generátor diagramů; řez 3 ukázal, že
rozdělení audit zmenší a 4A je samostatně mergnutelná.

**R4-02 Lov jen na vnímanou kořist; Search jako potvrzovací krok.**
Specifikace si protiřečí: přípustnost ACT.Hunt vyžaduje vnímanou kořist,
ale X9 SCN.WD.04 počítá s hledáním bez vnímané kořisti, které skončí
podle OPEN.06. Sestavování kandidátů dnes vytváří Hunt jen z vnímaných
entit. Doporučení: **řez 4 loví jen vnímanou kořist**; kroky hledani →
vnimana → hledani_konec se provádějí jako řetězené kontroly nad cílem
záměru (kořist mezitím mohla z vnímání zmizet); hledání bez cíle
(kandidát Hunt bez entity, toulání) se odkládá po v1, resp. do řezu
s M08. Limit hledání `SearchLimitTicks`, PRACOVNÍ výchozí 300 tiků
(30 s). Zamítnutá alternativa: kandidát Hunt bez cíle už v řezu 4 —
mění sestavování kandidátů, přípustnost i skóre (vzdálenostní faktor bez
cíle) a otevírá otázku, kam se při hledání chodí; to je vlastní návrh,
ne součást lovu v1.

**R4-03 Jednotky času lovu: sekundy × 10 tiků.** Doporučení: konfigurace
v ticích — `HuntPauseTicks = 6000`, `HuntMaxChaseTicks = 1800` (validace
rozsahu 1200–3000 podle specifikace 120–300 s), `SearchLimitTicks = 300`.
Slovo „herní“ se ve specifikaci opraví DEV záznamem na simulační sekundy.
Zamítnutá alternativa: herní čas podle `ModuleCadence` (pauza 100 tiků,
strop stíhání 30 tiků) — strop 3 reálné sekundy znemožní úlovek ze
stíhání a pauza 10 reálných sekund je proti záměru „vlk si dá pohov“.

**R4-04 Kořist utíká se pozná z rychlosti ve světě.** Doporučení:
rozšířit `WorldEntityInfo` o `SpeedMS` (rychlost entity v m/s, kterou
svět zná; výchozí 0) a krok utika/vsimla rozhodovat prahem
`PreyFleeSpeedThresholdMS`, PRACOVNÍ 2,0 m/s (nad chůzí jelena 1,4, pod
poklusem 3,08). Je to jediná změna povrchu `IWorldQuery` v řezu a podle
zásad API se přidává, až ji řez skutečně potřebuje — teď ji potřebuje.
Zamítnuté alternativy: (a) odhad rychlosti z rozdílu poloh v modulu
činností — skrytý stav navíc do Export/Import, citlivý na mezery
v tikování a teleporty ve scénářích; (b) číst fázi povědomí kořisti ze
světa — lovec by viděl vnitřní stav kořisti, ne pozorovatelný projev;
rychlost je pozorovatelná.

**R4-05 Dva dosahy: výpad a úlovek (OPEN.12).** Doporučení: dva parametry
konfigurace — `LungeRangeM` PRACOVNÍ 10 m a `CatchRangeM` PRACOVNÍ 2 m,
validace 0 < CatchRangeM ≤ LungeRangeM ≤ 10 (rozsah specifikace pro
catch_distance_m). Krok vypad je sprintový výpad: každý tik se lovec
pohne ke kořisti; dosáhne-li CatchRangeM, řetězí boj (TR.Hunt.41);
utíká-li kořist a vzdálenost roste nad LungeRangeM, přechází se do
stíhání; platí-li podmínka vzdání, hon se vzdá. Poslední dva přechody
X8 nemá — navrhují se jako nové TR.Hunt.77/78 a do schválení jsou
ODCHYLKA. Zamítnutá alternativa: jeden dosah (výpad = okamžitý řetězený
krok při CatchRangeM) — plížení až na 2 m bez výpadu popírá smysl kroku
vypad a úspěšnost by určoval jen práh odhalení.

**R4-06 Držení lovu proti L3.** Doporučení: běžící Hunt po prvním posunu
kroku workflow držet proti přepočtu v kadenci stejně jako Escape a
vynucený Rest; L1 Escape a L2 vynucený Rest (včetně kolapsu) lov dál
přerušují. Zamítnutá alternativa: nedržet a spoléhat na závazek a
hysterezi — žízeň nebo únava by mohly přepnout záměr uprostřed stíhání
a vzdání honu by pak nemělo pauzu ani záznam důvodu.

**R4-07 Úlovek bez boje v řezu 4.** Doporučení: kroky boj → boj_vysl →
uloveni → ulovek se v řezu 4 řetězí v jednom tiku do výsledku
`ActivityOutcome.Caught`; žádný hod, žádná větev „kořist uteče živá“
(TR.Hunt.46) — ta potřebuje výsledek boje M11 a přijde s řezem 6.
Úspěšnost dál určuje mechanika plížení, odhalení, stíhání a vzdání.
Zamítnutá alternativa: zastavit workflow v kroku boj a čekat na událost
boje — záměr by visel bez provádění, scénář by nešel uzavřít a držení
lovu (R4-06) by blokovalo rozhodování.

**R4-08 Důvody ukončení v logu přes `CompletionReason`.** Doporučení:
rozšířit výčet na konci o `Caught`, `HuntGivenUpPerceptionLost`,
`HuntGivenUpFatigue`, `HuntGivenUpTimeout`, `SearchTimeout` a dovolit
důvod i u události `WorkflowFailed` (dnes jen `WorkflowCompleted`).
Události specifikace `HuntGivenUp`/`HuntPaused` se v řezu 4 nezavádějí;
důvod v logu plus přechody vz_* a pauza nesou tutéž informaci. ODCHYLKA
proti M06.S4. Zamítnutá alternativa: nové konstanty `DecisionEvents` a
jejich emise z rozhodování — druhý kanál téhož údaje, formát logu by rostl
bez nové informace.

**R4-09 Kořist mimo svět = ztráta vnímání.** Doporučení: nenajde-li
`TryGetEntity` kořist během plížení, výpadu nebo stíhání, jde se cestou
ztráty vnímání (vzdání + pauza), ne cestou `TargetLost` bez pauzy.
Během hledání kořist mimo svět jen pokračuje v hledání do limitu.
Zamítnutá alternativa: `TargetLost` bez pauzy — kořist, která zmizela ze
světa (zemřela jinou příčinou, despawn), by lovce neblokovala; rozlišení
příčiny zmizení ale kontrakt světa neumí a řez 5/6 ho může zpřesnit.
Otevřený bod O4-04.

**R4-10 Režimy pohybu lovu v konfiguraci.** Doporučení: parametry
`HuntSearchMode = Walk`, `HuntStalkMode = Sneak`, `HuntChaseMode =
Sprint` v `ActivitiesConfiguration`, po vzoru `TravelMode`/`EscapeMode`;
skutečný režim vždy omezí `FastestAllowedMovement` a `SetMode`.
Zamítnutá alternativa: režimy natvrdo v kódu — druhová data patří do
konfigurace, ne do modulu.

**R4-11 Scénáře SCN.08 a SCN.09.** Doporučení: SCN.08 = větev B z X9
(vlk uloví jelena: plížení, odhalení, útěk jelena, stíhání, úlovek,
hlad neklesl), SCN.09 = větev A (ztráta kořisti při plížení, vzdání,
pauza, trace ukazuje Hunt nepřípustný s důvodem HuntPaused, po pauze
znovu přípustný). Oba s asercemi nad logem a hashem celého logu ze dvou
běhů, po vzoru SCN.07. Zamítnutá alternativa: jeden scénář s oběma
větvemi — hůř se čte a hash kryje míň přesně.

**R4-12 Graf lovce a zobecnění kontroly shody.** Doporučení: nový graf
`m06-workflow-vlk.mmd` z dat generátoru; `kontrola_shody.py` se zobecní
tak, aby tabulka přechodů v katalogu odpovídala sjednocení grafů jelena
a lovce (dnes předpokládá jediný graf workflow). Zamítnutá alternativa:
rozšířit graf jelena o lov — jeden graf o 50+ uzlech se nečte a README
diagramů počítá s navazujícími grafy.

## 4. Cíl a rozsah

### 4.1 Cíl řezu

Organismus s činností Hunt v rozhodovací i prováděcí konfiguraci loví
vnímanou kořist podle WF.Hunt v1: hledá ji, plíží se, při odhalení
stíhá, chytá ji dosažením úlovkového dosahu, nebo hon vzdá podle
rozhodnutých podmínek a nasadí pauzu. Celý průběh je čitelný z logu
(přechody TR.Hunt.*, důvod ukončení, pauza v trace) a deterministický.

### 4.2 V rozsahu

- Provádění WF.Hunt v `ActivitiesModule` pro v1 kroky X8 (sekce 5).
- Konfigurace lovu v `ActivitiesConfiguration` (sekce 4.4), validace
  složení pro Hunt v `ValidateCompleteness`.
- Klíč `chase_started_tick` a jeho životní cyklus (sekce 4.5).
- Rozšíření `WorldEntityInfo` o `SpeedMS` (R4-04) a úprava testovacího
  stubu světa.
- Držení lovu proti L3 (R4-06), důvody ukončení (R4-08).
- Řádky WF.Hunt v tabulce `WorkflowTransitions` katalogu.
- Testy: jednotkové (4A), scénáře SCN.08/09, graf lovce, kontrola shody,
  alokace a výkon (4B). Odhad v sekci 9.4.
- DEV záznamy odchylek (sekce 10) a aktualizace seznamu povrchu API
  v `ZASADY_API.md` (sekce 4.8).

### 4.3 Mimo rozsah

Viz sekce 7 (výslovně odloženo). Stručně: krmení a mrtvola (řez 5), boj
a přerušení bojem (řez 6), zábava a učení jako spouštěče, sluch/čich,
stopování, hodnocení nebezpečí, lov bez vnímané kořisti, sociální lov,
predátorská přípustnost podle druhu.

### 4.4 Konfigurace lovu (návrh signatur)

NÁVRH: `ActivitiesConfiguration` se rozšíří o parametry s výchozími
hodnotami, po vzoru stávajících (`ArrivalToleranceM`, `FleeSafeDistanceM`,
`RestCompleteStage`, `TravelMode`, `EscapeMode`). Všechny hodnoty PRACOVNÍ
ke kalibraci, pokud není uvedeno jinak:

| Parametr | Typ | Výchozí | Validace | Původ |
|---|---|---|---|---|
| `HuntPauseTicks` | long | 6000 | > 0 | ROZHODNUTO 600 s, převod R4-03 |
| `HuntMaxChaseTicks` | long | 1800 | 1200–3000 | ROZHODNUTO rozsah 120–300 s, výchozí 180 s |
| `SearchLimitTicks` | long | 300 | > 0 | OPEN.06, hodnota PRACOVNÍ (R4-02) |
| `LungeRangeM` | double | 10 | 0 < Catch ≤ Lunge ≤ 10 | OPEN.12 (R4-05) |
| `CatchRangeM` | double | 2 | > 0 | OPEN.12 (R4-05) |
| `PreyFleeSpeedThresholdMS` | double | 2,0 | ≥ 0, konečná | PRACOVNÍ (R4-04) |
| `HuntSearchMode` | MovementMode | Walk | definovaná hodnota | PRACOVNÍ (R4-10) |
| `HuntStalkMode` | MovementMode | Sneak | definovaná hodnota | PRACOVNÍ (R4-10) |
| `HuntChaseMode` | MovementMode | Sprint | definovaná hodnota | PRACOVNÍ (R4-10) |

Parametry lovu se validují vždy, ne jen když je Hunt prováděný — stejně
jako dnes `ArrivalToleranceM`. Výjimka po vzoru Eat/Drink efektů (kladné
jen když prováděné) se nepoužije, protože výchozí hodnoty jsou platné
vždy a podmíněná validace by skrývala chybnou konfiguraci.

Složení (`ValidateCompleteness`): je-li Hunt v `ExecutedActivities`,
vyžaduje se `IWorldQuery`, pohyb a vnímání (`Decision.Perception` není
null) — bez vnímání nejde vyhodnotit ztrátu kořisti, bez světa polohu a
rychlost. Chyba složení se hlásí při konstrukci, ne až při prvním lovu,
po vzoru Escape/Eat/Drink.

### 4.5 Klíče provádění

OVĚŘENO: činnosti vlastní `action_outcome`, `action_arrived`,
`action_elapsed_ticks`. Řez 4 přidá **právě jeden** klíč, který skutečně
používá:

- `chase_started_tick` (specifikace M06.S2, vlastník činnosti): tik
  začátku stíhání, −1 když stíhání neběží. Nastavuje se při vstupu do
  kroku vypad (výpad je začátek honu v úzkém smyslu; časový strop kryje
  výpad i stíhání) i při přímém vstupu do stihani z kroku utika, podle
  toho, co nastane dřív; při přechodu vypad → stihani se nepřepisuje.
  Nuluje se (−1) při každém ukončení záměru Hunt (úlovek, vzdání, konec
  hledání, přerušení jinou vrstvou se pozná podle nového záměru — klíč
  se při prvním kroku jiného záměru resetuje stejně jako ostatní stav
  provádění).

`ActivitiesState` se rozšíří o pole `ChaseStartedTick` s výchozí −1;
`ImportState` validuje −1 nebo ≥ 0 a ne větší než aktuální tik
obnovení, po vzoru stávajících validací. Žádné další klíče: poloha a
rychlost kořisti se čtou ze světa každý krok, poslední známá poloha se
neukládá (R4-04 zamítá skrytý stav), důvod vzdání nese log, ne klíč.

Klíč `hunt_pause_until_tick` zůstává vlastněný rozhodováním
(ROZHODNUTO v řezu 2, ODCHYLKA proti M06.S2 už zaznamenaná); řez 4 ho
jen nastavuje přes `SetHuntPauseUntil`.

### 4.6 Hranice s řezy 5 a 6

**Co řez 4 předá řezu 5 (krmení):** ukončení záměru Hunt s výsledkem
`ActivityOutcome.Caught`, důvodem `CompletionReason.Caught`, id kořisti
v cíli záměru a v logu, polohou lovce v místě úlovku. Hlad se úlovkem
nemění (ROZHODNUTO). **Co nepředá:** mrtvolu, její hmotnost ani čerstvost
(M14), odstranění kořisti ze světa — to je věc světa, resp. řezu 5.
Dokud svět kořist po úlovku neodstraní nebo neoznačí jako mrtvou, může
rozhodování vybrat Hunt na tutéž kořist znovu; ve scénáři SCN.08 svět
(stub) kořist při úlovku odstraní a test to výslovně popíše jako
předpoklad hranice. Řez 5 nahradí odstranění vznikem mrtvoly a kandidátem
Feed. Otevřený bod O4-05.

**Co řez 4 předá řezu 6 (boj):** kroky boj a boj_vysl existují
v tabulce přechodů i grafu a řetězí se deterministicky do uloveni.
**Co nepředá:** výsledek boje, větev TR.Hunt.46 (kořist uteče živá),
události CombatStarted/CombatEnded z lovu, zranění a péči o tělo.
Řez 6 nahradí řetězení čekáním na výsledek M11; sémantika kroků před
bojem se nemění.

### 4.7 Vrstvy nad lovem — hraniční stavy

- **L1 Escape nad lovem:** Detected hrozba uvnitř meze útěku přeruší lov
  stávající cestou `SelectIntent`; lov se stane odloženým záměrem podle
  stávajících pravidel (útěk ruší dřívější odložený záměr, OPEN.14 B).
  Pauza lovu se přerušením L1 **nenasazuje** — hon nevzdal lovec, přerušila
  ho hrozba. Po útěku může lov vstoupit do rozhodnutí jako odložený
  kandidát. `chase_started_tick` se resetuje prvním krokem nového záměru.
- **L2 vynucený Rest:** FullyExhausted přeruší lov stejně jako jiný
  záměr L3; lov se odloží, pauza se nenasazuje. **Kolaps** (Collapsed)
  přerušuje vše včetně lovu a vynutí Rest; pohyb se zastaví stávající
  mechanikou pohybu. Lovec v kolapsu kořist nechytá ani když je
  v dosahu — krok workflow se pro přerušený záměr už neprovádí.
- **Únava během stíhání** se řeší vzdáním (Tired/prázdný sprint), dřív
  než by nastoupil L2 práh FullyExhausted; L2 je až pojistka pro lov
  začínající ve vysoké únavě.
- **Vzdálenost 0** (kořist na poloze lovce): blizko i dosazeno platí,
  řetězí se výpad/boj/úlovek; dělení vzdáleností se nikde neprovádí,
  směr pohybu při nulové vzdálenosti se neurčuje (pohyb se nezadává).
- **Kořist mimo svět:** R4-09. **Kořist vnímaná, ale svět ji nezná**
  (rozpor vnímání a světa): zachází se jako s kořistí mimo svět.
- **Cíl záměru není entita** (chybná konfigurace, ruční `SelectIntent`
  s bodovým cílem): krok lovu selže `WorkflowFailed` bez pauzy, po vzoru
  stávajících selhání; test to kryje.
- **Opakovaný krok ve stejném tiku a dohánění tiků:** stávající kostra
  kroku (idempotence podle tiku a pořadového čísla záměru, delta tiků)
  platí beze změny; řetězené rozhodovací kroky se vyhodnocují v rámci
  jednoho kroku provádění a každý přechod se loguje zvlášť.

### 4.8 Povrch API

Změny povrchu v řezu 4, všechny se zapíšou do seznamu v `ZASADY_API.md`
v rámci 4B:

- `WorldEntityInfo` + pole `SpeedMS` (R4-04). Konstruktor s výchozí
  hodnotou 0, aby stávající volání v testech a stubu zůstala platná.
- `ActivitiesConfiguration` + 9 parametrů lovu (sekce 4.4).
- `ActivitiesState` + pole `ChaseStartedTick`; `OwnedValues` činností
  + `chase_started_tick`.
- `CompletionReason` + 5 hodnot na konci výčtu (R4-08); `NotifyEvent`
  dovolí důvod i pro `WorkflowFailed`. Formát logu se mění jen
  přidáním hodnot výčtu, struktura záznamu ne.
- `DecisionModule.IsHeldIntent` rozšíření na Hunt (R4-06) — vnitřní,
  bez změny signatur.
- Žádné nové veřejné typy, žádná nová rozhraní, `IActivities` ani
  `IDecision` se nemění. Operace specifikace `EvaluateChase`,
  `ReportChaseCaught`, `ReportChaseFailed` se jako veřejné API
  nezavádějí (ODCHYLKA, sekce 10) — vyhodnocení stíhání je vnitřní krok
  workflow a výsledek nese outcome a log, po vzoru řezu 3, kde se
  `IsHuntPaused` také nepřidávalo na veřejné rozhraní.

## 5. Kontrakty a sémantika kroku workflow

### 5.1 Obecné pravidlo kroku

Platí kostra řezu 3: nově vybraný záměr se neprovádí v tiku výběru;
krok je idempotentní pro stejný tik a pořadové číslo záměru; rozhodovací
kroky (type=decision v X8) se řetězí v rámci jednoho kroku provádění,
dokud se nedojde na krok typu step nebo end; každý přechod jde přes
`TryAdvanceWorkflow` s id TR a loguje se. Pohyb se zadává přes
`IMovement.MoveToward` a krokuje stávající cestou; režim se nastavuje
přes `SetMode` (omezení na povolené režimy řeší pohyb a potřeby).
Činnost pro únavu se hlásí přes `ReportActivity`: hledání a plížení
`Walk`, výpad a stíhání `Run` (sprintová únava a čerpání poolu běží
přes potřeby při režimu Sprint).

Vnímanost kořisti: `Decision.Perception.GetPerceived()` obsahuje id
kořisti se silou > 0. Poloha a rychlost: `TryGetEntity` každý krok.
Vzdálenost je euklidovská v rovině XZ, stejně jako u Escape/Eat.

### 5.2 Kroky WF.Hunt v1 a jejich sémantika

Řádky tabulky přechodů pro katalog (31 řádků v1 z X8; TR.Hunt.46
odložený do řezu 6, TR.Hunt.77/78 navržené v R4-05):

| Krok | Typ | Sémantika kroku v řezu 4 | Přechody |
|---|---|---|---|
| ST.Hunt.hlad | start | vstup záměru; řetězí do hledání | TR.01 → hledani |
| ST.Hunt.hledani | step | režim HuntSearchMode; pohyb ke kořisti, je-li známá její poloha ze světa; jinak stát. Každý tik řetězí vnimana | TR.05 → vnimana |
| ST.Hunt.vnimana | decision | kořist vnímaná? ano → utika; ne → hledani_konec | TR.06 / TR.09 |
| ST.Hunt.hledani_konec | decision | uplynul SearchLimitTicks od začátku záměru? ano → m06 (konec bez pauzy, důvod SearchTimeout, outcome Failed); ne → hledani | TR.74 / TR.73 |
| ST.Hunt.utika | decision | kořist utíká (SpeedMS > práh)? ano → stihani; ne → plizeni | TR.19 / TR.20 |
| ST.Hunt.plizeni | step | režim HuntStalkMode, pohyb ke kořisti; každý tik řetězí blizko | TR.34 → blizko |
| ST.Hunt.blizko | decision | vzdálenost ≤ LungeRangeM? ano → vypad; ne → vsimla | TR.35 / TR.36 |
| ST.Hunt.vsimla | decision | kořist utíká? ano → stihani; ne → ztrata | TR.37 / TR.38 |
| ST.Hunt.ztrata | decision | kořist nevnímaná nebo mimo svět? ano → vzdani; ne → plizeni | TR.39 / TR.40 |
| ST.Hunt.vypad | step | režim HuntChaseMode, pohyb ke kořisti; chase_started_tick při vstupu; vzdálenost ≤ CatchRangeM → boj; kořist utíká a vzdálenost > LungeRangeM → stihani (TR.77 NÁVRH); podmínka vzdání → vzdani (TR.78 NÁVRH) | TR.41 / TR.77 / TR.78 |
| ST.Hunt.stihani | step | režim HuntChaseMode, pohyb ke kořisti; chase_started_tick při vstupu, není-li nastaven; každý tik řetězí dosazeno | TR.56 → dosazeno |
| ST.Hunt.dosazeno | decision | vzdálenost ≤ CatchRangeM? ano → dostizeni; ne → vz_vnimani | TR.57 / TR.58 |
| ST.Hunt.vz_vnimani | decision | kořist nevnímaná nebo mimo svět? ano → vzdani (důvod PerceptionLost); ne → unava | TR.59 / TR.60 |
| ST.Hunt.unava | decision | stupeň únavy ≥ Tired nebo SprintStamina ≤ 0? ano → vzdani (důvod Fatigue); ne → vz_cas | TR.61 / TR.62 |
| ST.Hunt.vz_cas | decision | tik − chase_started_tick ≥ HuntMaxChaseTicks? ano → vzdani (důvod Timeout); ne → stihani | TR.63 / TR.64 |
| ST.Hunt.dostizeni | step | řetězí boj | TR.43 → boj |
| ST.Hunt.boj | step | řez 4: řetězí boj_vysl (R4-07); řez 6: čekání na M11 | TR.42 → boj_vysl |
| ST.Hunt.boj_vysl | decision | řez 4: vždy uloveni; větev TR.46 až řez 6 | TR.45 → uloveni |
| ST.Hunt.uloveni | step | outcome Caught; řetězí ulovek | TR.52 → ulovek |
| ST.Hunt.ulovek | end | NotifyEvent WorkflowCompleted, důvod Caught; hlad beze změny | — |
| ST.Hunt.vzdani | step | SetHuntPauseUntil(tik + HuntPauseTicks); outcome Failed; řetězí pauza | TR.65 → pauza |
| ST.Hunt.pauza | step | řetězí m06 (pauza běží v rozhodování, workflow nečeká) | TR.66 → m06 |
| ST.Hunt.m06 | end | NotifyEvent WorkflowFailed s důvodem vzdání, resp. SearchTimeout | — |

Pořadí kontrol vzdání ve stíhání je podle X8: dosažení, vnímání, únava,
čas. Dosažení má přednost před vzdáním — kořist v dosahu se chytá i při
únavě Tired v témže tiku. Ve výpadu platí totéž pořadí: úlovek, pak
přechod do stíhání, pak vzdání.

Poznámka k plížení: krok plizeni řetězí blizko každý tik, takže smyčka
plizeni → blizko → vsimla → ztrata → plizeni proběhne v jednom kroku
provádění a pohyb se zadá jednou. Log nese všechny přechody; objem logu
při dlouhém plížení je stejný problém jako u Escape a řeší se kapacitou
sinku, ne potlačením přechodů (kontrola shody je vyžaduje).

### 5.3 Postup (GetProgress)

NÁVRH: postup lovu = 1 − vzdálenost / vzdálenost při začátku záměru,
omezený na 0–1; bez známé polohy kořisti 0. Postup je mimo log a hash
(ověřeno v řezu 3), takže vzorec není součástí determinismu. Vzdálenost
při začátku se odvodí z cíle záměru, neukládá se nový stav; je-li cíl
bez polohy, postup 0. Alternativa 0 po celou dobu lovu je přijatelná,
ale harness a ladění postup využijí.

### 5.4 Determinismus a alokace

Krok lovu nesmí alokovat v ustáleném tiku: průchod vnímaných entit
indexovaným `for`, žádné LINQ, žádné řetězcové operace nad id kromě
porovnání, přechody přes existující mechanismus. Měření po vzoru řezu 3B:
ustálený krok stíhání (kořist trvale vnímaná, nedosažitelná, sprint
běží) se zapnutým i vypnutým sinkem musí dát 0 B a test musí ověřit, že
měřený krok opravdu běží ve stihani, ne že opakovaně vybírá a končí
(nález auditu 3B). Tik 1 000 entit s krokem lovu pod 2,5 ms.

## 6. Pracovní hodnoty

Shrnutí hodnot, které nejsou rozhodnutí a kalibrují se až na scénářích a
simulaci (sekce 4.4 a 2.4): SearchLimitTicks 300, LungeRangeM 10,
CatchRangeM 2, práh útěku kořisti 2,0 m/s, režimy Walk/Sneak/Sprint,
náklady Hunt 0,5/0,5/0 z katalogu (ověřeno, řez 4 je nemění), referenční
rychlosti a vnímání tvorů. Úspěšnost kolem 20 % se v řezu 4 **neměří**
jako akceptační kritérium — vyžaduje dávkovou simulaci s reálným vnímáním
obou stran; řez 4 dodá mechaniku a scénáře, kalibrace je samostatný krok
po řezu 6, až bude boj. V reportu 4B se to výslovně uvede, aby se
scénářový úlovek nečetl jako důkaz úspěšnosti.

## 7. Výslovně odloženo

- **Krmení, mrtvola, převzetí kořisti jiným vlkem, doba trvání mrtvoly**
  (OPEN.19) — řez 5. Včetně kandidáta Feed a WF.Feed.
- **Boj, výsledek boje, kořist uteče živá (TR.Hunt.46), přerušení bojem,
  zranění a péče o tělo** — řez 6 (M11/M12).
- **Zábava a učení jako spouštěče lovu** (ST.Hunt.zabava/uceni,
  TR.Hunt.02/03/04) — potřeby v M03 neexistují, koncept; po v1.
- **Sluch a čich, poznání kořisti, stopy a stopování, číhání**
  (TR.Hunt.07/08 a navazující) — po v1, souvisí s M08.
- **Hodnocení nebezpečí lovce** (OPEN.13) — po v1.
- **Lov bez vnímané kořisti** (kandidát bez cíle, toulání, prohledaná
  místa) — R4-02, po v1 s M08.
- **Predátorská přípustnost podle druhu/diety** — odloženo Janem už
  v řezu 2, řez 4 na tom nic nemění; Hunt může v konfiguraci dostat
  kdokoli, koho konfigurace určí. Druh kořisti ve světě (Prey) je jediná
  podmínka cíle.
- **Sociální lov, smečka, sdílení kořisti** — po v1 (OPEN.01).
- **Události HuntGivenUp/HuntPaused a operace EvaluateChase/
  ReportChase*** jako veřejné API — R4-08, sekce 10.
- **Kalibrace úspěšnosti 20 %** — po řezu 6 (sekce 6).

## 8. Rozdělení do větví a pořadí commitů

NÁVRH R4-01: dvě větve po vzoru řezu 3. Každá větev se po dokončení
hlásí Janovi s odkazem na poslední commit, audit a merge dělá druhý
agent; další větev se nezakládá před mergem předchozí, pokud Jan
nerozhodne jinak.

### 8.1 Větev `m06-rez-4a` — jádro provádění lovu

Samostatně mergnutelná: po 4A jde lov provést a jednotkově ověřit, chybí
jen dvouorganismový scénář a graf.

Commity (malé, jeden logický krok):

1. Plán řezu 4 do repa (`PLAN_M06_REZ4.md`) — pokud Jan schválí uložení
   plánu do repa jako u řezu 3.
2. `WorldEntityInfo.SpeedMS` + stub světa (AddEntity/MoveEntity se
   rychlostí), bez změny chování.
3. Konfigurace lovu v `ActivitiesConfiguration` + validace složení pro
   Hunt + testy konfigurace.
4. `CompletionReason` rozšíření + důvod u `WorkflowFailed` + držení lovu
   v `IsHeldIntent` + testy rozhodování.
5. Klíč `chase_started_tick`: `OwnedValues`, `ActivitiesState`,
   Export/Import + testy stavu.
6. Řádky WF.Hunt v tabulce přechodů katalogu.
7. Provádění WF.Hunt v `ActivitiesModule` (sekce 5) + postup.
8. Jednotkové testy lovu (`ActivitiesTests.Slice4A.cs`): hledání a limit,
   plížení, výpad, stíhání, tři vzdání a pauza, úlovek, hraniční stavy
   sekce 4.7, determinismus hashe, alokace kroku stíhání.

### 8.2 Větev `m06-rez-4b` — integrace, scénáře, graf

1. Testovací rig dvou organismů (vlk a jelen, sdílený stub světa,
   skriptované vnímání jelena, synchronizace polohy a rychlosti jelena
   do stubu každý tik).
2. SCN.08 a SCN.09 s log asercemi a hashem (sekce 9.2).
3. Graf `m06-workflow-vlk.mmd`: data v generátoru, zobecnění
   `kontrola_shody.py` na sjednocení grafů (R4-12), README diagramů.
4. Alokace a výkon: tik 1 000 entit s krokem lovu, sink zapnutý/vypnutý.
5. DEV záznamy odchylek do `KONCEPT_ORGANISMU.md`, aktualizace povrchu
   API v `ZASADY_API.md`, sekce stavu po auditu v tomto plánu.

### 8.3 Pravidla práce na větvích

Platí pravidla repa a řezů 1–3: komunikace česky a stručně, produktová
rozhodnutí Jana, report končí navrženými dalšími kroky; bez CI, ověření
lokálně (`~/.dotnet/dotnet run --project
cs/Willage.Organism.Tests/Willage.Organism.Tests.csproj -c Release`);
PROP před experimenty; fingerprinty a goldeny bez souhlasu Jana neměnit;
větve nemazat; merge do main jen se souhlasem Jana po auditu; tokeny
nikdy netisknout ani neukládat. Push přes konektor je snapshot vybraných
UTF-8 souborů — jeden snapshot na logický commit se stejnou zprávou a po
pushi ověřit shodu stromu vzdálené větve s lokální.

## 9. Scénáře a testy

### 9.1 Jednotkové testy 4A

Po vzoru `ActivitiesTests.Slice3B.cs`, rig jednoho organismu se stubem
vnímání a světa. Krytí minimálně:

- Konfigurace: výchozí hodnoty, neplatné rozsahy (pauza ≤ 0, strop mimo
  1200–3000, Catch > Lunge, Lunge > 10, záporný práh), složení Hunt bez
  světa/pohybu/vnímání odmítnuto.
- Hledání: kořist vnímaná → plížení; kořist nevnímaná → hledání do
  limitu → konec SearchTimeout bez pauzy; kořist se během hledání objeví
  → lov pokračuje.
- Plížení: přiblížení režimem Sneak; kořist začne utíkat → stíhání;
  kořist zmizí z vnímání → vzdání + pauza; kořist mimo svět → totéž
  (R4-09).
- Výpad: vstup při LungeRangeM, úlovek při CatchRangeM, útěk kořisti
  nad LungeRangeM → stíhání, `chase_started_tick` se nepřepisuje.
- Stíhání: úlovek dosažením; vzdání ztrátou vnímání; vzdání únavou
  (Tired i prázdný sprint zvlášť); vzdání časovým stropem; pořadí
  kontrol (dosažení v témže tiku jako únava = úlovek).
- Pauza: po vzdání je Hunt v trace nepřípustný s důvodem HuntPaused,
  po uplynutí pauzy přípustný; přerušení L1/L2 pauzu nenasazuje.
- Úlovek: outcome Caught, důvod Caught, hlad beze změny, další rozhodnutí
  bez lovu na odstraněnou kořist.
- Držení: kadence uprostřed stíhání záměr nepřepne; L1 a kolaps lov
  přeruší.
- Stav: Export/Import uprostřed stíhání včetně `chase_started_tick`,
  neplatné hodnoty odmítnuty.
- Hraniční: vzdálenost 0, cíl není entita, kořist vnímaná ale mimo svět,
  opakovaný krok v témže tiku.
- Determinismus: hash celého logu ze dvou běhů stejný; alokace
  ustáleného kroku stíhání 0 B se sinkem i bez.

### 9.2 Scénáře SCN.08 a SCN.09 (4B)

Dva organismy, sdílený stub světa. Pořadí tiku jako v SCN.07 pro každý
organismus: rozhodnutí, krok činností, potřeby; mezi organismy se po
kroku jelena synchronizuje jeho poloha a rychlost do stubu světa, aby
vlk četl aktuální `SpeedMS`. Vnímání jelena je skriptované (fáze a
vnímané entity nastavuje scénář), vnímání vlka rovněž — řez 4 netestuje
M04, testuje lov. Reálné vnímání obou stran patří do kalibrace po řezu 6.

**SCN.08 (větev B X9, úlovek):** vlk s hladem 80 (hodnota z X9,
ilustrativní), jelen se pase; vlk vybere Hunt, plíží se; jelen dosáhne
Detected, L1 Escape jelena přeruší jeho Eat, jelen utíká; vlk přejde do
stíhání, dostihne jelena na CatchRangeM, outcome Caught. Aserce nad
logem vlka: přechody TR.Hunt.01/05/06/20/34 a cesta přes stihani
(TR.37 nebo TR.19 podle skriptu), TR.56/57/43/42/45/52; IntentCompleted
s důvodem Caught; hlad vlka po úlovku neklesl; log jelena nese
IntentInterrupted a Escape. Svět při úlovku jelena odstraní (hranice
řezu 5, sekce 4.6) a vlk dál neloví tutéž kořist. Hash logů obou
organismů ze dvou běhů stejný.

**SCN.09 (větev A X9, vzdání a pauza):** vlk se plíží, kořist zmizí
z vnímání (scénář ji odebere z vnímaných entit i ze světa); vzdání
TR.39/65/66, důvod HuntGivenUpPerceptionLost; následné rozhodnutí má
Hunt v trace nepřípustný s důvodem HuntPaused; po posunu času za pauzu
je Hunt znovu přípustný. Hash ze dvou běhů stejný.

Časy a skóre z X9 jsou ilustrativní (ověřeno v plánu řezu 3); scénáře
asertují pořadí přechodů a důvody, ne absolutní tiky z X9.

### 9.3 Graf a kontrola shody

Graf lovce obsahuje v1 kroky WF.Hunt a přechody tabulky katalogu včetně
navržených TR.Hunt.77/78, pokud je Jan schválí; jinak se výpad
zjednoduší podle rozhodnutí R4-05 a graf odpovídá kódu. Kontrola shody
musí po zobecnění dál chytit nesoulad grafu jelena i lovce s X8,
tabulkou a kódem; negativní test kontroly (záměrná neshoda v kopii dat)
je součástí 4B, aby zobecnění kontrolu neoslabilo.

### 9.4 Odhad rozsahu testů

Odhad, ne měření: 4A cca 60–90 nových asercí v 10–14 testovacích
funkcích, 4B cca 30–45 asercí (SCN.08/09, graf, výkon). Celkový počet
testů po řezu 4 řádově 1 380–1 420 proti baseline 1 286. Nové soubory:
`ActivitiesTests.Slice4A.cs`, `ActivitiesTests.Slice4B.cs` (scénáře a
výkon), rozšíření `WorldQueryStub`. Stávající testy se nemění, kromě
případných volání konstruktoru `WorldEntityInfo`, která výchozí hodnota
`SpeedMS` zachová.

## 10. Odchylky proti specifikaci

K zápisu jako DEV záznamy v 4B, po schválení příslušných návrhů:

1. **Jednotky času lovu** (R4-03): specifikace M06.S5 převádí sekundy
   ×10 tiků; slovo „herní“ v debatách a zadání tomu odporuje. Oprava
   znění na simulační sekundy.
2. **Search bez kořisti** (R4-02): X9 SCN.WD.04 počítá s hledáním bez
   vnímané kořisti, přípustnost ACT.Hunt vyžaduje kořist vnímanou.
   Řez 4 provádí hledání jen nad cílem záměru; hledání bez cíle po v1.
3. **Přechody výpadu** (R4-05): TR.Hunt.77 (vypad → stihani) a
   TR.Hunt.78 (vypad → vzdani) v X8 chybí; navrhují se k doplnění.
4. **Boj bez výsledku** (R4-07): TR.Hunt.46 (kořist uteče živá) se
   v řezu 4 neprovádí; boj_vysl jde vždy do uloveni. Doplní řez 6.
5. **Události a operace lovu** (R4-08): `HuntGivenUp`, `HuntPaused`,
   `EvaluateChase`, `ReportChaseCaught`, `ReportChaseFailed`
   z M06.S4 se jako veřejné API nezavádějí; důvod ukončení nese
   `CompletionReason` v logu. Navazuje na rozhodnutí řezu 2 o
   `IsHuntPaused`.
6. **Vlastník pauzy** — už zaznamenaná odchylka z řezu 2
   (`hunt_pause_until_tick` vlastní rozhodování), řez 4 ji nemění.

## 11. Otevřené body

- **O4-01 (OPEN.06)** Hodnota limitu hledání — návrh 300 tiků (R4-02),
  kalibrace se scénáři.
- **O4-02 (OPEN.12)** Jeden, nebo dva dosahy lovu a jejich hodnoty —
  návrh R4-05.
- **O4-03** Práh rychlosti útěku kořisti a režimy pohybu lovu — pracovní
  hodnoty R4-04/R4-10; poklus jelena 3,08 m/s je nad prahem 2,0, takže
  jelen v poklusu se čte jako utíkající. Je to záměr, nebo má práh být
  nad poklusem?
- **O4-04** Kořist mimo svět: pauza jako při ztrátě vnímání (R4-09),
  nebo bez pauzy, až svět umí říct příčinu zmizení (řez 5/6).
- **O4-05** Po úlovku: kdo a kdy odstraní kořist ze světa, aby se lov
  neopakoval na mrtvou kořist — hranice řezu 5 (sekce 4.6). Do řezu 5
  to dělá svět/scénář.
- **O4-06** Únava při plížení: vzdání pro únavu platí jen ve stíhání
  a výpadu podle X8; lovec ve stupni Tired se může plížit dál a vzdá se
  až při stíhání. Je to záměr, nebo má únava ukončit i plížení?
- **O4-07** Postup lovu (sekce 5.3) — vzorec, nebo nula do úlovku.
- **O4-08** Objem logu při plížení (přechody každý tik) — kapacita sinku
  vs potlačení opakovaných přechodů; souvisí s harnessem a L1 nálezem
  z auditu 3B (náklad přepočtu při trvalém Detected).

## 12. Akceptační kritéria

Řez 4 je hotový, když:

1. Konfigurace vlka (Hunt v rozhodovací i prováděcí konfiguraci) jde
   složit a lov se provede podle sekce 5 bez selhání `WorkflowFailed`
   na cestě k úlovku i vzdání.
2. Všechny testy procházejí lokálně, včetně stávajících 1 286 asercí
   baseline, SCN.08/09 a hashe logů ze dvou běhů.
3. Ustálený krok stíhání alokuje 0 B se zapnutým i vypnutým sinkem;
   tik 1 000 entit s krokem lovu je pod 2,5 ms.
4. `kontrola_shody.py` prochází pro graf jelena i lovce; vygenerované
   `.mmd` odpovídají generátoru, ručně se neupravují.
5. Pauza po vzdání je vidět v trace jako důvod vyřazení HuntPaused a po
   jejím uplynutí je Hunt znovu přípustný.
6. Hlad lovce úlovkem neklesne; žádný hod ani `System.Random` v cestě
   lovu.
7. Odchylky sekce 10 jsou zapsané jako DEV záznamy, povrch API
   v `ZASADY_API.md` je aktualizovaný, plán má sekci stavu po auditu.
8. Každá větev je po dokončení ohlášená Janovi s odkazem na poslední
   commit; merge do main až po auditu a souhlasu Jana.

## 13. Stav po auditu 4A

Vyplní se po auditu větve `m06-rez-4a`, po vzoru sekce 13 plánu řezu 3.

## 14. Stav po auditu 4B

Vyplní se po auditu větve `m06-rez-4b`, po vzoru sekce 14 plánu řezu 3.
