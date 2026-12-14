> **UZAVŘENO.** Řez 4 je dokončený a sloučený do `main`. Tento plán zůstává jako záznam rozhodnutí a auditu, není to pokyn k další práci. Označeno při úklidu repa 2026-12-14, viz `docs/UKLID_REPA.md`.

# Plán řezu 4 M06: lov (WF.Hunt) osamělého vlka

Stav: návrh k schválení Janem, 13. 12. 2026, upravený podle auditu plánu
a podle rozhodnutí Jana z 13. 12. 2026 (zprávy t200u až t204u). Jan
13. 12. 2026 (t204u) souhlasil se vším včetně uzavření O4-06, O4-08
a O4-12. Plán je závazný pro implementaci na větvích `m06-rez-4a` a
`m06-rez-4b` (návrh rozdělení v sekci 8, rozhodnutí R4-01). Prerekvizita
`m03-sprint-fatigue` je SLOUČENA do `main` (sekce 1.4). Dokument
patří po schválení do repa vedle plánu řezu 3:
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

### 1.4 Prerekvizita před 4A: větev `m03-sprint-fatigue`

**Stav: SLOUČENO do `main`** (Janův souhlas t204u). Merge commit na
`main`: `c44812b37d78115082f8762161eda9d7a35de2b3` (merge `--no-ff` větve
`m03-sprint-fatigue`, `e71321e`, nad `a80bf83`). Baseline na `main` po
mergi: **OK 1 296, chyb 0**. `main` je sloučený do `m06-rez-4` (merge
commit `2f23343`), takže 4A může vycházet z `m06-rez-4`.

ROZHODNUTO (Jan, 13. 12. 2026, t201u až t203u): před začátkem 4A se
z `main` sloučí malá samostatná větev `m03-sprint-fatigue` (jedna větev
na krok, audit, merge `--no-ff` jen se souhlasem Jana). Větev 4A se
zakládá až z `main` s tímto mergem. Obsah větve:

- nová hodnota `ActivityKind.Sprint` (přidaná na konec výčtu, aby se
  nezměnily číselné hodnoty stávajících);
- `FatigueRates.Run` = **30 bodů za herní hodinu** (0,5 bodu za reálnou
  sekundu) a `FatigueRates.Sprint` = **60 bodů za herní hodinu** (1,0 bod
  za reálnou sekundu); dnes se sprint hlásí jako Run se sazbou 60 bodů za
  herní hodinu (D3), takže Run se zpomalí na polovinu a Sprint zůstane;
- `ActivitiesModule.KindForMode` rozliší `MovementMode.Run` →
  `ActivityKind.Run` a `MovementMode.Sprint` → `ActivityKind.Sprint` (dnes
  oba režimy končí v `ActivityKind.Run`);
- aktualizace dotčených testů únavy M03 a útěku 3B a dokumentace M03
  ve stejné větvi; fingerprinty a goldeny se mění jen se souhlasem Jana
  a report větve vyjmenuje každý změněný test.

Převod: 1 herní hodina = 600 tiků = 60 reálných sekund, tedy 30 bodů za
herní hodinu = 0,5 bodu za reálnou sekundu. Druhové modifikátory sazeb
(jelen s dvojnásobnou výdrží na běh, vlk s dvojnásobnou rychlostí,
bonusy z naučených dovedností) nejsou součástí prerekvizity, viz O4-09.
Hodnoty v sekci 2.4 počítají bez druhových modifikátorů.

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
v reálných sekundách. Únava běhu a sprintu je dnes jediná sazba 60 bodů
za herní hodinu (1,0 bod za reálnou sekundu); po prerekvizitě
`m03-sprint-fatigue` (sekce 1.4) je Run 30 bodů za herní hodinu (0,5 bodu
za reálnou sekundu) a Sprint 60 bodů za herní hodinu (1,0 bod za reálnou
sekundu).

OVĚŘENO ve specifikaci M06.S5: parametr `hunt_pause_s = 600` s převodem
„600 × tick frequency (10 Hz = 6000 ticks)“ a `hunt_max_chase_s` výchozí
180, rozsah 120–300. Převod ve specifikaci je tedy **sekundy × 10 tiků**,
tedy reálné/simulační sekundy. Kdyby šlo o herní sekundy podle
`ModuleCadence`, pauza by byla 100 tiků a strop stíhání 30 tiků, tj.
3 reálné sekundy — za tu dobu lovec při rozdílu sprintových rychlostí
vlka a jelena (10,4 vs 9,3 m/s, referenční data) zkrátí vzdálenost
o cca 3 m a úlovek ze stíhání by byl prakticky nemožný. Slovo „herní“
v zadání a debatách je s převodem specifikace v rozporu. ROZHODNUTO
(Jan, 13. 12. 2026, t200u): převod sekundy × 10 tiků platí pro strop
stíhání a limit hledání, ale pauza po neúspěšném honu je **3 000 tiků**
(300 simulačních sekund = 5 herních hodin), ne 6 000 tiků podle
specifikace. Odchylka je zapsaná v sekci 10 a v R4-03.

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

Sazby únavy pro přepočet (ROZHODNUTO, prerekvizita v sekci 1.4): Run
30 bodů za herní hodinu = 0,5 bodu za reálnou sekundu, Sprint 60 bodů za
herní hodinu = 1,0 bod za reálnou sekundu (1 herní hodina = 600 tiků =
60 reálných sekund). Stupeň Tired nastává, když body únavy dosáhnou
výdrže. Přepočet pro referenční tvory bez druhových modifikátorů (O4-09):

| Tvor (výdrž) | Tired při Run | Tired při Sprint | Zásoba sprintu |
|---|---|---|---|
| vlk (18) | 36 s = 360 tiků | 18 s = 180 tiků | 2 × (18 + 2) = 40 s |
| jelen (13) | 26 s = 260 tiků | 13 s = 130 tiků | nejméně 2 × 13 = 26 s (bonus obratnosti jelena neověřen) |

Role tří omezení stíhání (vlk sprintuje odpočatý, tedy od 0 bodů únavy):

1. **Stupeň Tired** je hlavní brzda. Vlk se při `Sprint` dostane do Tired
   za 18 s (180 tiků) a podle rozhodnutí se hon vzdá. Plížení před tím
   přičítá únavu podle `FatigueRates` pro Walk a Sneak, takže reálné
   stíhání je kratší (sazby Walk a Sneak ověřit v 4A).
2. **`SprintStamina` (zásoba sprintu)** je druhá pojistka. Zásoba vlka
   40 s se při sprintu z odpočatého stavu nevyčerpá dřív než Tired
   (18 s < 40 s), takže `SprintStamina ≤ 0` ve stíhání zabere jen
   tehdy, když lovec začne sprint s již částečně vyčerpanou zásobou
   (obnova trvá 120 s při Rest).
3. **Strop `HuntMaxChaseTicks` = 1 800 tiků (180 s)** je třetí pojistka.
   Při 18 s sprintu do Tired se strop v praxi nedosáhne; hlídá případ,
   kdy by únava rostla pomaleji (jiná konfigurace druhu, modifikátory).
   Přesně jak specifikace zamýšlí (RULE.M06.ChasePhysics): úlovek plyne
   z rychlostí a sprint poolu, ne z hodu.

Orientační odhad (PRACOVNÍ, bez reakční prodlevy kořisti a bez únavy
z plížení): jelen v `Sprint` (9,3 m/s) je Tired od 13 s a dál běží
`Run` 6,0 m/s; vlk `Sprint` 10,4 m/s je Tired od 18 s. Odpočatý vlk tak
za svých 18 s zkrátí vzdálenost o 1,1 m/s × 13 s + 4,4 m/s × 5 s
= 14,3 + 22 = **zhruba 36 m**. Chytí tedy jelena, jehož náskok na začátku
stíhání nepřesahuje asi 36 m. Lovec ve stupni Tired lov vůbec nezačíná
(sekce 4.7). Z těchto čísel se úspěšnost 20 % neodvozuje,
viz sekce 6.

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
5. **Pauza po neúspěšném honu 3 000 tiků** (300 simulačních sekund =
   5 herních hodin; Jan 13. 12. 2026, t200u; specifikace říká 600 s ×
   10 = 6 000 tiků, odchylka v sekci 10) přes `hunt_pause_until_tick`
   a `SetHuntPauseUntil`.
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

Rozhodnutí z 13. 12. 2026 (zprávy t200u až t203u), uzavřená jako
ROZHODNUTO:

12. **Kořist vs. hrozba (varianta 1a, kritická díra 1):** `DecisionConfiguration`
    dostane `bool TreatUnlistedAsThreat`, výchozí `true` (zpětná
    kompatibilita a plachá kořist jako jelen), u vlka a jiných
    predátorů `false`. Při `false` berou `CheckLayers` (L1) i
    `IsTargetInDanger` jako hrozbu jen entity s `RelationKind.Threat`,
    nikoli `Unlisted`. Vlk tak neutíká před detekovaným jelenem a
    `TargetInDanger` mu nevyřadí Hunt. Detail v sekci 4.4a.
13. **Držení Hunt vs. události (kritická díra 2, R4-06):** `NotifyEvent`
    (`Detected`, `TargetLost`, `CombatStarted`) nesmí obejít držení
    Hunt bez důvodu. U drženého Hunt se při události nejprve zkontroluje
    L1 a L2; nezasáhnou-li (entita není hrozba podle
    `TreatUnlistedAsThreat` nebo je mimo `FleeTriggerDistanceM`), lov se
    nepřepočítává a běží dál. Detail v sekci 4.7.
14. **Pauza po honu 3 000 tiků** (bod 2, R4-03), viz položka 5.
15. **Smyčka úlovků do řezu 5 (bod 3, R4-07):** dočasná pauza lovu
    (`HuntPaused`) i po `Caught` jako náhrada sytosti do řezu 5.
    Povinnost: zdokumentovat v kódu (komentář a `TODO` s odkazem na řez 5)
    i v dokumentaci M06 v příslušném bodě, aby se na odstranění při přidání
    krmení nezapomnělo (sekce 4.6).
16. **Unavený lovec (4a-1, díra 4):** ve stupni `FatigueStage >= Tired`
    není Hunt v L3 přípustný, vlk si nejprve zvolí Rest a nevzdá lov
    hned po vstupu do výpadu nebo stíhání (sekce 4.7).
17. **Přiblížení ve dvou pásmech a strop plížení (4b-2, díra 5):** nad
    **50 m** od kořisti režim `Walk`, teprve pod **50 m** `Sneak`. Časový
    strop fáze plížení je konfigurovatelný, **1 200 tiků** (120 reálných
    sekund); po překročení lovec lov vzdá s pauzou (Jan 13. 12. 2026,
    „zatím souhlas“; rozsah stropu ROZHODNUTO (Jan, t204u): strop se měří
    až v pásmu Sneak pod 50 m, viz O4-12).
18. **Prerekvizita `m03-sprint-fatigue` a sazby únavy (t201u až t203u):**
    samostatná malá větev před 4A, Run 30 a Sprint 60 bodů za herní
    hodinu (sekce 1.4).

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
(30 s). **Oprava po auditu plánu (R4-02):** v kroku hledani lovec
**nečte polohu neviděné kořisti ze světa a nechodí k ní**. Bez vnímání
kořisti stojí na místě (žádné `MoveToward`, činnost se hlásí jako stání)
a čeká na vnímání až do `SearchLimitTicks` (300 tiků); původní znění
plánu (pohyb ke kořisti podle polohy ze světa i bez vnímání) by lovci
dalo vědomost o kořisti, kterou nevidí. Pohyb k vnímané kořisti obstarává
až krok plizeni. Zamítnutá alternativa: kandidát Hunt bez cíle už
v řezu 4, protože mění sestavování kandidátů, přípustnost i skóre
(vzdálenostní faktor bez cíle) a otevírá otázku, kam se při hledání
chodí; to je vlastní návrh, ne součást lovu v1.

**R4-03 Jednotky času lovu a pauza po honu. ROZHODNUTO** (Jan,
13. 12. 2026, t200u). Konfigurace v ticích: `HuntPauseTicks = 3000`
(300 simulačních sekund = 5 herních hodin), `HuntMaxChaseTicks = 1800`
(validace 1200–3000 podle specifikace 120–300 s), `SearchLimitTicks =
300`, `StalkMaxTicks = 1200` (R4-05). Slovo „herní“ ve specifikaci se
opraví DEV záznamem na simulační sekundy. Pauza 3 000 tiků je odchylka
proti specifikaci (PAR.M06.hunt_pause_s = 600 s × 10 = 6 000 tiků),
zapíše se jako DEV a parametr se ve specifikaci opraví. Zamítnuté
alternativy: 100 tiků (doslovných 600 herních sekund podle `ModuleCadence`,
strop stíhání 30 tiků by znemožnil úlovek) a 6 000 tiků (původní návrh
plánu, převod specifikace).

**R4-04 Kořist utíká se pozná z rychlosti ve světě.** Doporučení:
rozšířit `WorldEntityInfo` o `SpeedMS` (rychlost entity v m/s, kterou
svět zná; výchozí 0) a krok utika/vsimla rozhodovat prahem
`PreyFleeSpeedThresholdMS`, PRACOVNÍ 2,0 m/s (nad chůzí jelena 1,4, pod
poklusem 3,08; otevřený bod O4-03). Je to jediná změna povrchu
`IWorldQuery` v řezu a podle zásad API se přidává, až ji řez skutečně
potřebuje, teď ji potřebuje. **Pozor na dekonstrukci:** `WorldEntityInfo`
je `readonly record struct` se čtyřmi pozičními členy (`EntityId, X, Z,
Kind`). Pátý poziční člen by změnil `Deconstruct` na pět prvků a rozbil
by čtyřprvkové dekonstrukce, proto se `SpeedMS` přidá jako **nepoziční
vlastnost** `{ get; init; }` s výchozí 0 (`Deconstruct` zůstane
čtyřprvkový, rovnost `record struct` novou vlastnost zahrnuje). V 4A se
ověří, že žádný stávající kód ani test dekonstrukci nepoužívá
(hledání na main našlo jediné volání konstruktoru, v `WorldQueryStub`).
Zamítnuté alternativy: (a) odhad rychlosti z rozdílu poloh v modulu
činností: skrytý stav navíc do Export/Import, citlivý na mezery
v tikování a teleporty ve scénářích; (b) číst fázi povědomí kořisti ze
světa: lovec by viděl vnitřní stav kořisti, ne pozorovatelný projev;
rychlost je pozorovatelná.

**R4-05 Dva dosahy, přechody výpadu a pásma plížení (OPEN.12).**
Doporučení: dva parametry konfigurace, `LungeRangeM` PRACOVNÍ 10 m a
`CatchRangeM` PRACOVNÍ 2 m, validace 0 < CatchRangeM ≤ LungeRangeM ≤ 10
(rozsah specifikace pro catch_distance_m). Krok vypad je sprintový
výpad: každý tik se lovec pohne ke kořisti; dosáhne-li `CatchRangeM`,
řetězí boj (TR.Hunt.41); utíká-li kořist a vzdálenost roste nad
`LungeRangeM`, přechází se do stíhání; platí-li podmínka vzdání, hon se
vzdá. **Číslování po auditu plánu:** TR.Hunt.77 a TR.Hunt.78 už
v `KONCEPT_ORGANISMU.md` (X8, DEV.107) existují (cilene → stopovat_dal,
uceni_side → hledani, obě v1=pozdeji). Dva chybějící přechody výpadu se
proto navrhují jako **TR.Hunt.79 (vypad → stihani)** a **TR.Hunt.80
(vypad → vzdani)** a do schválení jsou ODCHYLKA. Přesné podmínky a
pořadí kontrol ve výpadu jsou v sekci 5.2. **Pásma plížení
(ROZHODNUTO, 4b-2):** přiblížení probíhá ve dvou pásmech: nad
`StalkSneakDistanceM` (50 m) v režimu `HuntApproachMode` (Walk), pod
touto vzdáleností v režimu `HuntStalkMode` (Sneak). Časový strop fáze
plížení `StalkMaxTicks` je 1 200 tiků (120 s) a měří se až v pásmu
Sneak pod 50 m (ROZHODNUTO, Jan, t204u, O4-12); po jeho překročení lovec
hon vzdá s pauzou (sekce 5.2, krok ztrata). Zamítnutá alternativa: jeden
dosah (výpad = okamžitý řetězený krok při `CatchRangeM`), protože plížení
až na 2 m bez výpadu popírá smysl kroku vypad a úspěšnost by určoval jen
práh odhalení.

**R4-06 Držení lovu proti L3 a proti událostem. ROZHODNUTO** (Jan,
13. 12. 2026). Běžící Hunt se po prvním posunu kroku workflow drží
proti přepočtu v kadenci stejně jako Escape a vynucený Rest; L1 Escape
a L2 vynucený Rest (včetně kolapsu) lov dál přerušují. **Držení platí i
pro `NotifyEvent`** (`Detected`, `TargetLost` cizího cíle,
`CombatStarted`): při drženém Hunt se nejprve zavolá `CheckLayers` a jen
když vrátí L1 nebo L2, jde se cestou `SelectIntent`; vrátí-li L3, žádný
přepočet ani záznam rozhodnutí nevznikne (sekce 4.7). Držený lov
neblokuje navždy: plížení má strop `StalkMaxTicks` (1 200 tiků), hledání
`SearchLimitTicks` (300), výpad a stíhání `HuntMaxChaseTicks` (1 800),
žízeň a jiné potřeby přijdou na řadu po skončení lovu a L2 zasáhne při
FullyExhausted. Zamítnutá alternativa: nedržet a spoléhat na závazek a
hysterezi, protože žízeň nebo únava by mohly přepnout záměr uprostřed
stíhání a vzdání honu by pak nemělo pauzu ani záznam důvodu.

**R4-07 Úlovek bez boje v řezu 4 a dočasná pauza po úlovku.
ROZHODNUTO** (Jan, 13. 12. 2026, t200u, bod 3). Kroky boj → boj_vysl →
uloveni → ulovek se v řezu 4 řetězí v jednom tiku do výsledku
`ActivityOutcome.Caught`; žádný hod, žádná větev „kořist uteče živá“
(TR.Hunt.46), ta potřebuje výsledek boje M11 a přijde s řezem 6.
Úspěšnost dál určuje mechanika plížení, odhalení, stíhání a vzdání. Hlad
se úlovkem nesnižuje (ROZHODNUTO), dokud nepřijde krmení v řezu 5; aby
se lov na tutéž kořist nebo na další kořist neopakoval každých pár tiků,
krok ulovek **dočasně nasadí pauzu lovu (`HuntPaused`) i po `Caught`**
(`SetHuntPauseUntil(tik + HuntPauseTicks)`), jako náhradu sytosti do řezu
5. Povinná dokumentace dočasnosti je v sekci 4.6. Zamítnutá alternativa:
spoléhat jen na kontrakt světa „po `Caught` kořist zmizí“ bez pauzy;
kontrakt zůstává jako předpoklad scénáře, ale smyčka úlovků by se
neodhalila, kdyby ho svět nesplnil. Další zamítnutá alternativa: zastavit
workflow v kroku boj a čekat na událost boje, protože záměr by visel bez
provádění, scénář by nešel uzavřít a držení lovu (R4-06) by blokovalo
rozhodování.

**R4-08 Důvody ukončení v logu přes `CompletionReason`.** Doporučení:
rozšířit výčet na konci o **šest** hodnot: `Caught`,
`HuntGivenUpPerceptionLost`, `HuntGivenUpFatigue`, `HuntGivenUpTimeout`,
`HuntGivenUpStalkTimeout` a `SearchTimeout`. Přesná sémantika
(oprava po auditu plánu): dnes `NotifyEvent(WorkflowFailed)` zapíše jen
výstupní přechod a žádnou událost. Nově `NotifyEvent(WorkflowFailed,
completionReason: X)` s **`X != None`** zapíše před výstupním přechodem
událost `M06.EV.IntentCompleted` (jediná událost s polem důvodu) s důvodem
X a jinak se chová jako dnes; s `X == None` nezapíše nic navíc proti
dnešku, takže se **hashe existujících testů nemění**. Událost
`IntentCompleted` tedy nese i neúspěšné ukončení; úspěch a neúspěch
rozliší důvod (`HuntGivenUp*` a `SearchTimeout` jsou neúspěch) a
`ActivityOutcome.Failed`. Validace: s `WorkflowFailed` se dovolí jen důvody
neúspěchu lovu (`HuntGivenUp*`, `SearchTimeout`); ostatní důvody (např.
`ThreatGone`) s `WorkflowFailed` dál končí `ArgumentException`, takže
stávající test v `ActivitiesTests.Audit3B.cs` zůstane beze změny.
Události specifikace `HuntGivenUp`/`HuntPaused` se v řezu 4 nezavádějí;
důvod v logu plus přechody vzdani a pauza nesou tutéž informaci.
ODCHYLKA proti M06.S4. Zamítnutá alternativa: nové konstanty
`DecisionEvents` a jejich emise z rozhodování, druhý kanál téhož údaje,
formát logu by rostl bez nové informace.

**R4-09 Kořist mimo svět = ztráta vnímání.** Doporučení: nenajde-li
`TryGetEntity` kořist během plížení, výpadu nebo stíhání, jde se cestou
ztráty vnímání (vzdání + pauza), ne cestou `TargetLost` bez pauzy.
Během hledání kořist mimo svět jen pokračuje v hledání do limitu.
Zamítnutá alternativa: `TargetLost` bez pauzy, protože kořist, která
zmizela ze světa (zemřela jinou příčinou, despawn), by lovce neblokovala;
rozlišení příčiny zmizení ale kontrakt světa neumí a řez 5/6 ho může
zpřesnit. Otevřený bod O4-04.

**R4-10 Režimy pohybu lovu v konfiguraci.** Doporučení: parametry
`HuntApproachMode = Walk` (plížení nad `StalkSneakDistanceM`),
`HuntStalkMode = Sneak` (plížení pod touto vzdáleností) a
`HuntChaseMode = Sprint` (výpad a stíhání) v `ActivitiesConfiguration`,
po vzoru `TravelMode`/`EscapeMode`; skutečný režim vždy omezí
`FastestAllowedMovement` a `SetMode`. Dřívější parametr `HuntSearchMode`
odpadá, protože hledání bez vnímané kořisti stojí na místě (R4-02).
Zamítnutá alternativa: režimy natvrdo v kódu, protože druhová data patří
do konfigurace, ne do modulu.

**R4-11 Scénáře SCN.08, SCN.09 a integrační test se skutečným
vnímáním.** Doporučení: SCN.08 = větev B z X9 (vlk uloví jelena:
plížení, odhalení, útěk jelena, stíhání, úlovek, hlad neklesl), SCN.09 =
větev A (ztráta kořisti při plížení, vzdání, pauza, trace ukazuje Hunt
nepřípustný s důvodem HuntPaused, po pauze znovu přípustný). Oba
s asercemi nad logem a hashem celého logu ze dvou běhů, po vzoru SCN.07.
**Po auditu plánu je povinný integrační test se skutečným
`PerceptionModule` lovce v 4A i v 4B** (sekce 9.1 a 9.2): skriptované
vnímání obou stran by kritické díry 1 a 2 zakrylo. Zamítnutá
alternativa: jeden scénář s oběma větvemi, protože se hůř čte a hash
kryje míň přesně.

**R4-12 Graf lovce a zobecnění kontroly shody.** Doporučení: nový graf
`m06-workflow-vlk.mmd` z dat generátoru; `kontrola_shody.py` se zobecní
tak, aby tabulka přechodů v katalogu odpovídala sjednocení grafů jelena
a lovce (dnes předpokládá jediný graf workflow). Graf lovce obsahuje i
nové přechody TR.Hunt.79 a TR.Hunt.80. Zamítnutá alternativa: rozšířit
graf jelena o lov, protože graf o 50+ uzlech se nečte a README diagramů
počítá s navazujícími grafy.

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
- Klíče `chase_started_tick` a `stalk_started_tick` a jejich životní cyklus (sekce 4.5).
- Rozšíření `WorldEntityInfo` o `SpeedMS` (R4-04) a úprava testovacího
  stubu světa.
- Držení lovu proti L3 a událostem (R4-06), důvody ukončení (R4-08).
- Rozhodovací konfigurace pro lov: `TreatUnlistedAsThreat`, nepřípustnost
  Hunt ve stupni Tired (sekce 4.4a, 4.7), dočasná pauza po úlovku
  (sekce 4.6) a tiché smyčky (sekce 5.1).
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

NÁVRH: `ActivitiesConfiguration` se rozšíří o 11 parametrů s výchozími
hodnotami, po vzoru stávajících (`ArrivalToleranceM`, `FleeSafeDistanceM`,
`RestCompleteStage`, `TravelMode`, `EscapeMode`). Všechny hodnoty PRACOVNÍ
ke kalibraci, pokud není uvedeno jinak:

| Parametr | Typ | Výchozí | Validace | Původ |
|---|---|---|---|---|
| `HuntPauseTicks` | long | 3000 | > 0 | ROZHODNUTO 3 000 tiků (t200u), odchylka od 6 000 podle specifikace (R4-03) |
| `HuntMaxChaseTicks` | long | 1800 | 1200–3000 | ROZHODNUTO rozsah 120–300 s, výchozí 180 s |
| `SearchLimitTicks` | long | 300 | > 0 | OPEN.06, hodnota PRACOVNÍ (R4-02) |
| `StalkMaxTicks` | long | 1200 | > 0 | ROZHODNUTO (4b-2): 120 s, konfigurovatelný strop fáze plížení; měří se až v pásmu Sneak pod 50 m (ROZHODNUTO, Jan, t204u, O4-12) |
| `StalkSneakDistanceM` | double | 50 | konečná, ≥ LungeRangeM | ROZHODNUTO (4b-2): hranice pásem Walk a Sneak |
| `LungeRangeM` | double | 10 | 0 < Catch ≤ Lunge ≤ 10 | OPEN.12 (R4-05) |
| `CatchRangeM` | double | 2 | > 0 | OPEN.12 (R4-05) |
| `PreyFleeSpeedThresholdMS` | double | 2,0 | ≥ 0, konečná | PRACOVNÍ (R4-04) |
| `HuntApproachMode` | MovementMode | Walk | definovaná hodnota | ROZHODNUTO (4b-2), parametr z R4-10 |
| `HuntStalkMode` | MovementMode | Sneak | definovaná hodnota | PRACOVNÍ (R4-10) |
| `HuntChaseMode` | MovementMode | Sprint | definovaná hodnota | PRACOVNÍ (R4-10) |

Hranice 50 m (PRACOVNÍ zdůvodnění): leží nad dohledem referenčního jelena
(40 m), takže chůze nad touto vzdáleností kořist neprozradí; vlk vidí na
150 m. Přepnutí režimu na hranici se provádí ostrým porovnáním bez
hystereze a není přechodem workflow ani záznamem v logu.

Parametry lovu se validují vždy, ne jen když je Hunt prováděný, stejně
jako dnes `ArrivalToleranceM`. Výjimka po vzoru Eat/Drink efektů (kladné
jen když prováděné) se nepoužije, protože výchozí hodnoty jsou platné
vždy a podmíněná validace by skrývala chybnou konfiguraci.

Složení (`ValidateCompleteness`): je-li Hunt v `ExecutedActivities`,
vyžaduje se `IWorldQuery`, pohyb a vnímání (`Decision.Perception` není
null), protože bez vnímání nejde vyhodnotit ztrátu kořisti a bez světa
polohu a rychlost. Chyba složení se hlásí při konstrukci, ne až při
prvním lovu, po vzoru Escape/Eat/Drink.

#### 4.4a Konfigurace rozhodování pro lov

ROZHODNUTO (Jan, 13. 12. 2026) a NÁVRH hodnot: `DecisionConfiguration`
(rozhodovací konfigurace) se rozšíří o:

| Parametr | Typ | Výchozí | Validace | Původ |
|---|---|---|---|---|
| `TreatUnlistedAsThreat` | bool | true | žádná | ROZHODNUTO (varianta 1a) |
| `HuntGiveUpFatigueStage` | FatigueStage | Tired | jen Tired (rozsah specifikace Tired až Tired) | specifikace PAR.M06.hunt_give_up_fatigue_stage, ROZHODNUTO; jediné místo hranice pro L3 i vzdání |

- `TreatUnlistedAsThreat` = `true` zachovává chování řezů 1 až 3B (každá
  vnímaná entita mimo `Safety` je hrozba), takže se žádný test jelena
  nemění. U vlka a jiných predátorů se nastaví `false`: `CheckLayers` (L1)
  i `IsTargetInDanger` berou jako hrozbu jen entity s `RelationKind.Threat`,
  ne `Unlisted`. Důsledek: vlk bez blacklistu a whitelistu nebere
  detekovaného jelena jako hrozbu, neuteče před ním a `TargetInDanger`
  nevyřadí jeho Hunt.
- Konfigurace predátora musí mít skutečné hrozby (člověk, medvěd) v
  blacklistu jako `Threat`, jinak před nimi neuteče (O4-13).
- Hunt je v L3 nepřípustný ve stupni `FatigueStage >= HuntGiveUpFatigueStage`
  (sekce 4.7); stejná hranice určuje vzdání ve stíhání.

### 4.5 Klíče provádění

OVĚŘENO: činnosti vlastní `action_outcome`, `action_arrived`,
`action_elapsed_ticks`. Řez 4 přidá **právě dva** klíče, které skutečně
používá:

- `chase_started_tick` (specifikace M06.S2, vlastník činnosti): tik
  začátku stíhání, −1 když stíhání neběží. Nastavuje se při vstupu do
  kroku vypad (výpad je začátek honu v úzkém smyslu; časový strop kryje
  výpad i stíhání) i při přímém vstupu do stihani z kroku utika, podle
  toho, co nastane dřív; při přechodu vypad → stihani se nepřepisuje.
  Nuluje se (−1) při každém ukončení záměru Hunt (úlovek, vzdání, konec
  hledání; přerušení jinou vrstvou se pozná podle nového záměru, klíč se
  při prvním kroku jiného záměru resetuje stejně jako ostatní stav
  provádění).
- `stalk_started_tick` (NÁVRH, není ve specifikaci, ODCHYLKA v sekci 10):
  tik vstupu do pásma Sneak (vzdálenost ke kořisti ≤ 50 m, tedy pod
  nebo na `StalkSneakDistanceM`), −1 mimo plížení a v pásmu Walk před prvním vstupem do pásma Sneak (návrat kořisti do pásma Walk ho nenuluje, audit 4A, bod A);
  základ časového stropu `StalkMaxTicks` (ROZHODNUTO, Jan, t204u,
  O4-12). Nastavuje se při prvním tiku plížení, kdy je lovec v pásmu
  Sneak (při vstupu do plizeni z kroku utika, je-li už pod 50 m, jinak
  při přechodu z pásma Walk do pásma Sneak), a nuluje se stejně jako
  `chase_started_tick`. Při tiché smyčce plížení (sekce 5.1) se
  nepřepisuje; dokud je −1, strop se nekontroluje.

**`ActivitiesState` a výchozí hodnota −1.** `ActivitiesState` je
`readonly record struct`, takže `default(ActivitiesState)` dá
`ChaseStartedTick = 0`, což je platný tik, ne −1. Proto:

1. Nová pole `ChaseStartedTick` a `StalkStartedTick` se přidají na konec
   pozičního konstruktoru s výchozí hodnotou **−1** (stejně jako
   `StartFatigueStage = Rested`), takže `new ActivitiesState(...)` bez nich
   dá −1.
2. Modul nikdy nevytváří stav přes `default`; počáteční stav a reset se
   skládají konstruktorem.
3. `ImportState` validuje: hodnota je −1 nebo ≥ 0; **mimo kroky vypad a
   stihani musí být `ChaseStartedTick` −1** a mimo krok plizeni musí být
   `StalkStartedTick` −1 (krok se čte z `BehaviorState.WorkflowStep`
   rozhodování); a hodnota nesmí být větší než **`LastStepTick`**
   (poslední tik provedeného kroku činností), ne než „aktuální tik
   obnovení“, který import nezná. Pořadí importu rozhodování a činností
   se ověří v 4A, jinak platí jen rozsahová kontrola a kontrola vůči
   `LastStepTick` (O4-11).
4. Test: import stavu s nenulovou hodnotou mimo krok lovu, s hodnotou
   větší než `LastStepTick` a s hodnotou < −1 je odmítnut.

Žádné další klíče: poloha a rychlost kořisti se čtou ze světa každý krok,
poslední známá poloha se neukládá (R4-04 zamítá skrytý stav), důvod
vzdání nese log, ne klíč, a tichá smyčka (sekce 5.1) nemá čítač.

Klíč `hunt_pause_until_tick` zůstává vlastněný rozhodováním
(ROZHODNUTO v řezu 2, ODCHYLKA proti M06.S2 už zaznamenaná); řez 4 ho
jen nastavuje přes `SetHuntPauseUntil`.

### 4.6 Hranice s řezy 5 a 6

**Co řez 4 předá řezu 5 (krmení):** ukončení záměru Hunt s výsledkem
`ActivityOutcome.Caught`, důvodem `CompletionReason.Caught`, id kořisti
v cíli záměru a v logu, polohou lovce v místě úlovku. Hlad se úlovkem
nemění (ROZHODNUTO). **Co nepředá:** mrtvolu, její hmotnost ani čerstvost
(M14), odstranění kořisti ze světa, to je věc světa, resp. řezu 5. Ve
scénáři SCN.08 svět (stub) kořist při úlovku odstraní a test to
výslovně popíše jako předpoklad hranice. Řez 5 nahradí odstranění
vznikem mrtvoly a kandidátem Feed. Otevřený bod O4-05.

**DOČASNÁ pauza lovu po úlovku (ROZHODNUTO, sekce 3.1 bod 15).** Protože
hlad úlovkem neklesá a krmení přijde až v řezu 5, vlk by jinak chytil
tutéž nebo další kořist na ≤ 2 m každých pár tiků. Krok ulovek proto
nasadí `SetHuntPauseUntil(tik + HuntPauseTicks)` i po `Caught`. Je to
náhrada sytosti, **ne trvalé pravidlo**. Aby se na odstranění při
přidání krmení v řezu 5 nezapomnělo, je povinné všechno z následujícího:

1. **V kódu:** u volání v kroku ulovek komentář s `TODO(řez 5)`, např.
   „DOČASNĚ: pauza po úlovku nahrazuje sytost do řezu 5; po zavedení
   krmení (WF.Feed) odstranit nebo nahradit sytostí.“
2. **V dokumentaci M06:** v `M06_rozhodovani_cinnosti.md` poznámka u
   `PAR.M06.hunt_pause_s` (S5) a u workflow WF.Hunt, kroku ulovek (S6),
   že pauza po úlovku je dočasná do řezu 5.
3. **DEV záznam** v X12 `KONCEPT_ORGANISMU.md` s příznakem DOČASNÉ a
   podmínkou odstranění (sekce 10, položka 8).
4. **Úkol řezu 5:** položka v předávacím seznamu pro řez 5 a v sekci 7
   tohoto plánu; plán řezu 5 ji musí převzít.
5. **Test:** pojmenovaný tak, aby při odstranění pauzy v řezu 5 selhal a
   donutil test vědomě přepsat (pauza po `Caught` v trace jako
   `HuntPaused`).

**Co řez 4 předá řezu 6 (boj):** kroky boj a boj_vysl existují
v tabulce přechodů i grafu a řetězí se deterministicky do uloveni.
**Co nepředá:** výsledek boje, větev TR.Hunt.46 (kořist uteče živá),
události CombatStarted/CombatEnded z lovu, zranění a péči o tělo.
Řez 6 nahradí řetězení čekáním na výsledek M11; sémantika kroků před
bojem se nemění.

### 4.7 Vrstvy nad lovem: hraniční stavy

- **L1 Escape nad lovem:** Detected hrozba uvnitř meze útěku přeruší lov
  stávající cestou `SelectIntent`. Hrozbou je entita podle
  `TreatUnlistedAsThreat` (u predátora jen `RelationKind.Threat`, sekce
  4.4a). **Oprava po auditu plánu:** kód při L1 volá `ClearDeferred`
  (OPEN.14 B): přerušený záměr se **neukládá** a případný dřívější
  odložený záměr se zahodí. Hunt se tedy po útěku **nevrací jako
  odložený kandidát**; lovec po útěku rozhoduje znovu od nuly z aktuální
  situace a Hunt může zvítězit jen jako běžný kandidát L3, je-li přípustný
  (pauza neplatí, lovec není unavený, kořist je vnímaná). Odložení záměru
  platí jen pro L2 (INT.11). Pauza lovu se přerušením L1 **nenasazuje**,
  hon nevzdal lovec, přerušila ho hrozba. `chase_started_tick` a
  `stalk_started_tick` se resetují prvním krokem nového záměru.
- **L2 vynucený Rest:** FullyExhausted přeruší lov stejně jako jiný
  záměr L3; lov se **odloží** (to je případ L2, kde se odložení ukládá),
  pauza se nenasazuje. **Kolaps** (Collapsed) přerušuje vše včetně lovu
  a vynutí Rest; pohyb se zastaví stávající mechanikou pohybu. Lovec
  v kolapsu kořist nechytá ani když je v dosahu, krok workflow se pro
  přerušený záměr už neprovádí.
- **Držení Hunt a události (ROZHODNUTO, R4-06).** `IsHeldIntent` se
  rozšíří o Hunt po prvním posunu kroku (stejně jako Escape a Rest). `Update`
  v kadenci drží Hunt, dokud `CheckLayers` vrací L3. Totéž musí platit pro
  `NotifyEvent`: pro `Detected`, `CombatStarted` a `TargetLost` s cizím
  cílem (cíl události není cíl lovu) se při drženém Hunt nejprve zavolá
  `CheckLayers`. Vrátí-li L3 (L1 ani L2 nezasáhly, např. entita není
  hrozba podle `TreatUnlistedAsThreat` nebo je dál než
  `FleeTriggerDistanceM`), `SelectIntent` se **nevolá**, nevznikne
  přepočet ani záznam rozhodnutí a držený lov běží dál. Vrátí-li L1 nebo
  L2, jde se stávající cestou `SelectIntent` a lov se přeruší. Události
  `TargetLost` a `CombatStarted` zapíší svůj záznam jako dnes, formát
  logu se nemění. Hunt sám `TargetLost` nevysílá, ztráta kořisti jde
  vzdáním (R4-09). Stejná mezera existuje u držených Escape a Rest;
  změna v řezu 4 se jich nedotkne, aby se nezměnily hashe stávajících
  testů (O4-10).
- **Predátor a kořist (ROZHODNUTO, varianta 1a):** při
  `TreatUnlistedAsThreat = false` je detekovaná kořist `Unlisted` pro
  vlka bez blacklistu: nespustí L1 a `IsTargetInDanger` jí nevyřadí
  Hunt, ani když je cíl od sebe sama 0 m.
- **Unavený lovec (ROZHODNUTO, 4a-1):** Hunt je v L3 nepřípustný ve
  stupni `FatigueStage >= HuntGiveUpFatigueStage` (Tired a výš). Nový
  důvod vyřazení `RejectionReason.Fatigued` (přidaný na konec výčtu) se
  hodnotí v `CheckAdmissibility` hned za `HuntPaused`. Vlk si místo
  lovu zvolí např. Rest a loví odpočatý; nevzdá se tak hned po vstupu
  do výpadu nebo stíhání. Běžící Hunt, který ve stupni Rested začal a
  během plížení klesl do Tired, L3 nepřepočítává (držení) a vzdá se
  už v plížení stejným vzdáním `HuntGivenUpFatigue` s pauzou
  (ROZHODNUTO, Jan, t204u, O4-06; kontrola v kroku ztrata, sekce 5.2).
- **Únava během stíhání** se řeší vzdáním (Tired nebo prázdný sprint),
  dřív než by nastoupil L2 práh FullyExhausted; L2 je až pojistka pro
  lov začínající ve vysoké únavě, která ale už Hunt do L3 nepustí.
- **Vzdálenost 0** (kořist na poloze lovce): blizko i dosazeno platí,
  řetězí se výpad/boj/úlovek; dělení vzdáleností se nikde neprovádí,
  směr pohybu při nulové vzdálenosti se neurčuje (pohyb se nezadává).
- **Kořist mimo svět:** R4-09. **Kořist vnímaná, ale svět ji nezná**
  (rozpor vnímání a světa): zachází se jako s kořistí mimo svět.
- **Cíl záměru není entita** (chybná konfigurace, ruční `SelectIntent`
  s bodovým cílem): krok lovu selže `WorkflowFailed` bez pauzy, po vzoru
  stávajících selhání (bez důvodu, tedy beze změny hashů); test to kryje.
- **Opakovaný krok ve stejném tiku a dohánění tiků:** stávající kostra
  kroku (idempotence podle tiku a pořadového čísla záměru, delta tiků)
  platí beze změny; řetězené rozhodovací kroky se vyhodnocují v rámci
  jednoho kroku provádění, každý skutečně provedený přechod se loguje
  zvlášť a tiché smyčky se neprovádějí (sekce 5.1).

### 4.8 Povrch API

Změny povrchu v řezu 4, všechny se zapíšou do seznamu v `ZASADY_API.md`
v rámci 4B:

- `WorldEntityInfo` + nepoziční vlastnost `SpeedMS` `{ get; init; }`
  s výchozí 0 (R4-04); poziční konstruktor i čtyřprvkový `Deconstruct` se
  nemění, takže stávající volání v testech a stubu zůstanou platná.
- `ActivitiesConfiguration` + 11 parametrů lovu (sekce 4.4).
- `DecisionConfiguration` + `TreatUnlistedAsThreat` a
  `HuntGiveUpFatigueStage` (sekce 4.4a).
- `RejectionReason` + `Fatigued` na konci výčtu (sekce 4.7).
- `ActivitiesState` + pole `ChaseStartedTick` a `StalkStartedTick`
  s výchozí −1 (sekce 4.5); `OwnedValues` činností + `chase_started_tick`
  a `stalk_started_tick`.
- `ActivityKind.Sprint` a sazby `FatigueRates.Run`/`Sprint` jsou
  prerekvizita (sekce 1.4), ne součást řezu 4.
- `CompletionReason` + 6 hodnot na konci výčtu (R4-08); `NotifyEvent`
  dovolí důvod neúspěchu lovu i pro `WorkflowFailed` a při `X != None`
  zapíše `IntentCompleted`. Formát logu se mění jen přidáním hodnot
  výčtu, struktura záznamu ne.
- `DecisionModule.IsHeldIntent` rozšíření na Hunt a držení v
  `NotifyEvent` (R4-06) jsou vnitřní, bez změny signatur.
- Žádné nové veřejné typy, žádná nová rozhraní, `IActivities` ani
  `IDecision` se nemění. Operace specifikace `EvaluateChase`,
  `ReportChaseCaught`, `ReportChaseFailed` se jako veřejné API
  nezavádějí (ODCHYLKA, sekce 10); vyhodnocení stíhání je vnitřní krok
  workflow a výsledek nese outcome a log, po vzoru řezu 3, kde se
  `IsHuntPaused` také nepřidávalo na veřejné rozhraní.

## 5. Kontrakty a sémantika kroku workflow

### 5.1 Obecné pravidlo kroku

Platí kostra řezu 3: nově vybraný záměr se neprovádí v tiku výběru;
krok je idempotentní pro stejný tik a pořadové číslo záměru; rozhodovací
kroky (type=decision v X8) se řetězí v rámci jednoho kroku provádění,
dokud se nedojde na krok typu step nebo end; každý skutečně provedený
přechod jde přes `TryAdvanceWorkflow` s id TR a loguje se. Pohyb se
zadává přes `IMovement.MoveToward` a krokuje stávající cestou; režim se
nastavuje přes `SetMode` (omezení na povolené režimy řeší pohyb a
potřeby). Činnost pro únavu se hlásí přes `ReportActivity`: hledání
(stání) jako klid, plížení `Walk` (u pásma Sneak podle režimu), výpad a
stíhání jako `Sprint` po prerekvizitě sekce 1.4 (sprintová únava a
čerpání poolu běží přes potřeby při režimu Sprint).

Vnímanost kořisti: `Decision.Perception.GetPerceived()` obsahuje id
kořisti se silou > 0. Poloha a rychlost: `TryGetEntity` každý krok.
Vzdálenost je euklidovská v rovině XZ, stejně jako u Escape/Eat.

**Tiché smyčky a objem logu (O4-08, ROZHODNUTO (Jan), t204u).** Řetězy rozhodovacích kroků, které
se vracejí do téhož krokového stavu, se **neprovádějí jako zalogované
přechody**:

- plizeni → blizko → vsimla → ztrata → plizeni: 4 přechody za tik; ze
  150 m trvá přiblížení řádově 1 400 až 2 500 tiků, tedy až 10 000
  záznamů na jeden hon;
- hledani → vnimana → hledani_konec → hledani: 3 přechody za tik;
- stihani → dosazeno → vz_vnimani → unava → vz_cas → stihani: 5 přechodů
  za tik.

Pravidlo: krok činností vyhodnotí řetěz rozhodovacích kroků **čistě**
(bez `TryAdvanceWorkflow`). Skončí-li řetěz znovu ve stejném kroku,
nic se nezapíše a uložený krok workflow zůstane (plizeni, hledani,
stihani). Skončí-li jinde (výpad, stíhání, vzdání, úlovek), provede a
zaloguje se skutečně projitá cesta od uloženého kroku, např. TR.34
plizeni → blizko a TR.35 blizko → vypad. Neexistuje žádný skrytý čítač ani
nový stav v Export/Import. Zpětné hrany smyček (TR.40 ztrata → plizeni,
TR.73 hledani_konec → hledani, TR.64 vz_cas → stihani) se proto v logu
nikdy nezapíšou; zůstávají v tabulce přechodů, v grafu a v kódu jako
konstanty čistého vyhodnocení, takže `kontrola_shody.py` dál prochází.
Jejich provedení kryje jednotkový test čistého vyhodnocení, ne log.

Dopad: (a) **hashe**: nový je jen log lovu, stávající hashe a goldeny se
nemění; (b) **objem logu**: jeden hon zapíše řádově desítku přechodů
místo tisíců; (c) **výkonový test 1 000 entit**: ustálený krok loguje
0 záznamů za tik, měří se jen čisté vyhodnocení, sink zapnutý i vypnutý;
(d) **harness**: neuvidí smyčku v přechodech, ale ve stopě rozhodnutí
(`GetProgress`, `DecisionTrace`) a v uloženém kroku. Zbylý náklad
přepočtu L1 při trvalém Detected (nález auditu 3B) tím řešen není a zůstává
v O4-08.

### 5.2 Kroky WF.Hunt v1 a jejich sémantika

Řádky tabulky přechodů pro katalog (33 řádků: 31 z X8 plus nové
TR.Hunt.79 a TR.Hunt.80 z R4-05; TR.Hunt.46 je odložený do řezu 6):

| Krok | Typ | Sémantika kroku v řezu 4 | Přechody |
|---|---|---|---|
| ST.Hunt.hlad | start | vstup záměru; řetězí do hledání | TR.01 → hledani |
| ST.Hunt.hledani | step | **stojí na místě** (žádné `MoveToward`, poloha neviděné kořisti se ze světa nečte, R4-02); každý tik řetězí vnimana | TR.05 → vnimana |
| ST.Hunt.vnimana | decision | kořist vnímaná? ano → utika; ne → hledani_konec | TR.06 / TR.09 |
| ST.Hunt.hledani_konec | decision | uplynul SearchLimitTicks od začátku záměru? ano → m06 (konec bez pauzy, důvod SearchTimeout, outcome Failed); ne → hledani (tichá smyčka) | TR.74 / TR.73 |
| ST.Hunt.utika | decision | kořist utíká (SpeedMS > práh)? ano → stihani; ne → plizeni (stalk_started_tick se nastaví až při vstupu do pásma Sneak, O4-12) | TR.19 / TR.20 |
| ST.Hunt.plizeni | step | vzdálenost > StalkSneakDistanceM → režim HuntApproachMode (Walk), jinak HuntStalkMode (Sneak); pohyb ke kořisti; každý tik řetězí blizko | TR.34 → blizko |
| ST.Hunt.blizko | decision | vzdálenost ≤ LungeRangeM? ano → vypad; ne → vsimla | TR.35 / TR.36 |
| ST.Hunt.vsimla | decision | kořist utíká? ano → stihani; ne → ztrata | TR.37 / TR.38 |
| ST.Hunt.ztrata | decision | v tomto pořadí: (1) kořist nevnímaná nebo mimo svět → vzdani, důvod HuntGivenUpPerceptionLost; (2) FatigueStage ≥ HuntGiveUpFatigueStage (Tired) → vzdani, důvod HuntGivenUpFatigue (ROZHODNUTO, Jan, t204u, O4-06); (3) stalk_started_tick ≥ 0 a tik − stalk_started_tick ≥ StalkMaxTicks → vzdani, důvod HuntGivenUpStalkTimeout; jinak → plizeni (tichá smyčka) | TR.39 / TR.40 |
| ST.Hunt.vypad | step | režim HuntChaseMode, pohyb ke kořisti; chase_started_tick při vstupu; pořadí kontrol níže | TR.41 / TR.79 / TR.80 |
| ST.Hunt.stihani | step | režim HuntChaseMode, pohyb ke kořisti; chase_started_tick při vstupu, není-li nastaven; každý tik řetězí dosazeno | TR.56 → dosazeno |
| ST.Hunt.dosazeno | decision | vzdálenost ≤ CatchRangeM? ano → dostizeni; ne → vz_vnimani | TR.57 / TR.58 |
| ST.Hunt.vz_vnimani | decision | kořist nevnímaná nebo mimo svět? ano → vzdani (důvod HuntGivenUpPerceptionLost); ne → unava | TR.59 / TR.60 |
| ST.Hunt.unava | decision | FatigueStage ≥ HuntGiveUpFatigueStage (Tired) nebo SprintStamina ≤ 0? ano → vzdani (důvod HuntGivenUpFatigue); ne → vz_cas | TR.61 / TR.62 |
| ST.Hunt.vz_cas | decision | tik − chase_started_tick ≥ HuntMaxChaseTicks? ano → vzdani (důvod HuntGivenUpTimeout); ne → stihani (tichá smyčka) | TR.63 / TR.64 |
| ST.Hunt.dostizeni | step | řetězí boj | TR.43 → boj |
| ST.Hunt.boj | step | řez 4: řetězí boj_vysl (R4-07); řez 6: čekání na M11 | TR.42 → boj_vysl |
| ST.Hunt.boj_vysl | decision | řez 4: vždy uloveni; větev TR.46 až řez 6 | TR.45 → uloveni |
| ST.Hunt.uloveni | step | outcome Caught; řetězí ulovek | TR.52 → ulovek |
| ST.Hunt.ulovek | end | SetHuntPauseUntil(tik + HuntPauseTicks) jako **DOČASNÁ náhrada sytosti do řezu 5** (sekce 4.6, komentář TODO v kódu); NotifyEvent WorkflowCompleted, důvod Caught; hlad beze změny | n/a |
| ST.Hunt.vzdani | step | SetHuntPauseUntil(tik + HuntPauseTicks); outcome Failed; řetězí pauza | TR.65 → pauza |
| ST.Hunt.pauza | step | řetězí m06 (pauza běží v rozhodování, workflow nečeká) | TR.66 → m06 |
| ST.Hunt.m06 | end | NotifyEvent WorkflowFailed s důvodem vzdání (HuntGivenUp*), resp. SearchTimeout; zapíše IntentCompleted s tímto důvodem jen při důvodu ≠ None (R4-08) | n/a |

**Výpad: pořadí kontrol a podmínky vzdání (R4-05).** V kroku vypad se
v každém tiku vyhodnocuje v tomto přesném pořadí, první splněná
podmínka rozhoduje a vyhodnocení je čisté (přechod se provede až po
rozhodnutí):

1. vzdálenost ≤ `CatchRangeM` → boj, **TR.Hunt.41** (úlovek má přednost
   před vzdáním i před únavou ve stejném tiku);
2. kořist utíká (`SpeedMS` > práh) a vzdálenost > `LungeRangeM` →
   stihani, **TR.Hunt.79** (`chase_started_tick` se nepřepisuje);
3. podmínky vzdání → vzdani, **TR.Hunt.80**, první splněná z těchto tří
   v tomto pořadí: (a) kořist nevnímaná, mimo svět nebo svět ji nezná →
   `HuntGivenUpPerceptionLost`; (b) `FatigueStage >= HuntGiveUpFatigueStage`
   (Tired) nebo `SprintStamina <= 0` → `HuntGivenUpFatigue`; (c)
   tik − `chase_started_tick` ≥ `HuntMaxChaseTicks` →
   `HuntGivenUpTimeout`;
4. jinak výpad pokračuje (krok se v dalším tiku opakuje).

Totéž pořadí platí ve stíhání (dosažení, vnímání, únava, čas), jen
bez kroků 2 a s přechody TR.56 až TR.64. Dosažení má přednost před
vzdáním: kořist v dosahu se chytá i při únavě Tired v témže tiku.

Poznámka k plížení: smyčka plizeni → blizko → vsimla → ztrata → plizeni
proběhne v jednom kroku provádění čistě (sekce 5.1) a pohyb se zadá
jednou; do logu se zapíše až opuštění smyčky. Časový strop plížení
`StalkMaxTicks` se kontroluje v kroku ztrata a rozšiřuje podmínku
TR.Hunt.39 o časový limit (ODCHYLKA v sekci 10). Měří se až od vstupu do
pásma Sneak (`stalk_started_tick`, O4-12). Krok ztrata navíc kontroluje
únavu: při `FatigueStage >= Tired` lovec vzdá lov už v plížení
(`HuntGivenUpFatigue`, O4-06).

### 5.3 Postup (GetProgress)

NÁVRH: postup lovu = 1 − vzdálenost / vzdálenost při začátku záměru,
omezený na 0–1; bez známé polohy kořisti 0. Postup je mimo log a hash
(ověřeno v řezu 3), takže vzorec není součástí determinismu. Vzdálenost
při začátku se odvodí z cíle záměru tak, jak ho nese `IntentTarget` od
výběru záměru, neukládá se nový stav. **Lov proto nikdy nevolá
`UpdateTarget`**, ani když se kořist pohybuje: aktualizace cíle by
přepsala výchozí polohu a ztratila by se počáteční vzdálenost. Aktuální
polohu kořisti lov čte ze světa (`TryGetEntity`) každý krok. Je-li cíl
bez polohy, postup 0. Alternativa 0 po celou dobu lovu je přijatelná, ale
harness a ladění postup využijí.

### 5.4 Determinismus a alokace

Krok lovu nesmí alokovat v ustáleném tiku: průchod vnímaných entit
indexovaným `for`, žádné LINQ, žádné řetězcové operace nad id kromě
porovnání, přechody přes existující mechanismus. Měření po vzoru řezu 3B:
ustálený krok stíhání (kořist trvale vnímaná, nedosažitelná, sprint
běží) se zapnutým i vypnutým sinkem musí dát 0 B a test musí ověřit, že
měřený krok opravdu běží ve stihani, ne že opakovaně vybírá a končí
(nález auditu 3B). Tik 1 000 entit s krokem lovu pod 2,5 ms.

Tiché smyčky (sekce 5.1) jsou čisté funkce nad stavem bez zápisu, takže
platí stejné omezení: žádná alokace v ustáleném tiku, 0 zápisů do logu a
0 B se sinkem zapnutým i vypnutým.

## 6. Pracovní hodnoty

Shrnutí hodnot, které nejsou rozhodnutí a kalibrují se až na scénářích a
simulaci (sekce 4.4 a 2.4): SearchLimitTicks 300, LungeRangeM 10,
CatchRangeM 2, StalkSneakDistanceM 50 (zdůvodnění v sekci 4.4), práh
útěku kořisti 2,0 m/s, režimy Walk/Sneak/Sprint, náklady Hunt
0,5/0,5/0 z katalogu (ověřeno, řez 4 je nemění), referenční rychlosti a
vnímání tvorů. Hodnoty ROZHODNUTÉ Janem (HuntPauseTicks 3 000,
StalkMaxTicks 1 200, TreatUnlistedAsThreat, Tired bez lovu, sazby Run 30
a Sprint 60) se nekalibrují bez nového rozhodnutí. Úspěšnost kolem 20 %
se v řezu 4 **neměří** jako akceptační kritérium, protože vyžaduje
dávkovou simulaci s reálným vnímáním obou stran; řez 4 dodá mechaniku a
scénáře, kalibrace je samostatný krok po řezu 6, až bude boj. V reportu
4B se to výslovně uvede, aby se scénářový úlovek nečetl jako důkaz
úspěšnosti.

**Prodleva reakce kořisti a výpad.** Kořist nereaguje v tiku, kdy ji
lovec zahlédne: L1 rozhodování kořisti běží v kadenci a nově vybraný
záměr Escape se v tiku výběru neprovádí (sekce 5.1). Kořist se tedy
začne vzdalovat o jednu až několik kadencí později, než lovec vstoupí do
výpadu. Při rychlosti vlka 10,4 m/s (zhruba 1 m na tik) získá lovec za tu
dobu několik metrů navíc, takže výpad z `LungeRangeM` 10 m může skončit
úlovkem ještě dřív, než kořist vůbec vyběhne. Tento mechanický efekt
(žádný hod) zvyšuje úspěšnost, počítá se s ním při kalibraci po řezu 6 a
SCN.08 ho nesmí maskovat skriptovaným okamžitým útěkem; přesná hodnota
kadence se ověří v `ModuleCadence` při implementaci 4B.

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
- **Odstranění dočasné pauzy po úlovku** (`HuntPaused` po `Caught`,
  sekce 4.6): řez 5 ji nahradí sytostí po krmení; povinná položka plánu
  řezu 5.
- **Druhové modifikátory únavy a rychlosti** (jelen s dvojnásobnou
  výdrží na běh, vlk s dvojnásobnou rychlostí, bonusy z naučených
  dovedností): architektura je nese, nejsou součástí prerekvizity ani
  řezu 4, O4-09.
- **Sjednocení držení `NotifyEvent` pro Escape a Rest:** O4-10.

## 8. Rozdělení do větví a pořadí commitů

NÁVRH R4-01: dvě větve po vzoru řezu 3, **po sloučení prerekvizity
`m03-sprint-fatigue` do `main`** (sekce 1.4). Každá větev se po dokončení
hlásí Janovi s odkazem na poslední commit, audit a merge dělá druhý
agent; další větev se nezakládá před mergem předchozí, pokud Jan
nerozhodne jinak.

### 8.1 Větev `m06-rez-4a`: jádro provádění lovu

Samostatně mergnutelná: po 4A jde lov provést a jednotkově ověřit, chybí
jen dvouorganismový scénář a graf.

Commity (malé, jeden logický krok):

1. Plán řezu 4 do repa (`PLAN_M06_REZ4.md`), pokud Jan schválí uložení
   plánu do repa jako u řezu 3.
2. `WorldEntityInfo.SpeedMS` (nepoziční `init`) + stub světa
   (AddEntity/MoveEntity se rychlostí), bez změny chování.
3. Rozhodovací konfigurace: `TreatUnlistedAsThreat` v `CheckLayers` a
   `IsTargetInDanger`, `HuntGiveUpFatigueStage`, `RejectionReason.Fatigued`
   v `CheckAdmissibility` a testy rozhodování (díra 1 a 4 jednotkově);
   v referenčních datech vlk `false`.
4. Konfigurace lovu v `ActivitiesConfiguration` (11 parametrů) + validace
   složení pro Hunt + testy konfigurace.
5. `CompletionReason` rozšíření + důvod u `WorkflowFailed` (jen
   neúspěch lovu) + držení lovu v `IsHeldIntent` a v `NotifyEvent` + testy
   rozhodování (díra 2 jednotkově).
6. Klíče `chase_started_tick` a `stalk_started_tick`: `OwnedValues`,
   `ActivitiesState` (výchozí −1), Export/Import s validací + testy stavu.
7. Řádky WF.Hunt v tabulce přechodů katalogu (33 řádků včetně
   TR.Hunt.79 a TR.Hunt.80).
8. Provádění WF.Hunt v `ActivitiesModule` (sekce 5): tiché smyčky, pásma
   plížení, pořadí podmínek vzdání, dočasná pauza po úlovku s komentářem
   `TODO(řez 5)`, postup.
9. **Dokumentace dočasné pauzy po úlovku** v M06 (`PAR.M06.hunt_pause_s`,
   WF.Hunt, krok ulovek) a předběžný DEV záznam DOČASNÉ v `KONCEPT_ORGANISMU.md`
   (sekce 4.6), aby se na odstranění v řezu 5 nezapomnělo.
10. Jednotkové testy lovu (`ActivitiesTests.Slice4A.cs`) včetně
    **integračního testu se skutečným `PerceptionModule` lovce** (sekce
    9.1): hledání a limit, plížení, výpad, stíhání, tři vzdání a pauza,
    úlovek a pauza po něm, hraniční stavy sekce 4.7, determinismus
    hashe, alokace kroku stíhání.

### 8.2 Větev `m06-rez-4b`: integrace, scénáře, graf

1. Testovací rig dvou organismů (vlk a jelen, sdílený stub světa,
   skriptované vnímání jelena, **skutečné vnímání vlka**, synchronizace
   polohy a rychlosti jelena do stubu každý tik).
2. SCN.08 a SCN.09 s log asercemi a hashem a integrační test se
   skutečným `PerceptionModule` lovce (sekce 9.2).
3. Graf `m06-workflow-vlk.mmd`: data v generátoru, zobecnění
   `kontrola_shody.py` na sjednocení grafů (R4-12), README diagramů
   (včetně vysvětlení, že zpětné hrany tichých smyček se v logu
   nezapisují).
4. Alokace a výkon: tik 1 000 entit s krokem lovu, sink zapnutý/vypnutý.
5. DEV záznamy odchylek do `KONCEPT_ORGANISMU.md`, aktualizace povrchu
   API v `ZASADY_API.md` (včetně opravy hlavičky „116 veřejných typů“,
   když jich je 117), sekce stavu po auditu v tomto plánu.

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

- Konfigurace: výchozí hodnoty (HuntPauseTicks 3 000, StalkMaxTicks 1 200,
  StalkSneakDistanceM 50), neplatné rozsahy (pauza ≤ 0, strop stíhání mimo
  1200–3000, Catch > Lunge, Lunge > 10, StalkSneakDistanceM < Lunge,
  StalkMaxTicks ≤ 0, záporný práh), složení Hunt bez světa/pohybu/vnímání
  odmítnuto.
- Rozhodování: `TreatUnlistedAsThreat` true (jelen, stávající chování
  beze změny) a false (vlk: Unlisted kořist nespustí L1 ani
  `TargetInDanger`; `Threat` je dál hrozba); Hunt ve stupni Tired a výš
  nepřípustný s důvodem `Fatigued`, v Rested přípustný.
- Hledání: kořist vnímaná → plížení; kořist nevnímaná → lovec **stojí na
  místě a nečte polohu kořisti ze světa** (pohyb se nezadává) → hledání
  do limitu → konec `SearchTimeout` bez pauzy; kořist se během hledání
  objeví → lov pokračuje.
- Plížení: nad 50 m režim Walk, pod 50 m Sneak (přepnutí na hranici);
  kořist začne utíkat → stíhání; kořist zmizí z vnímání → vzdání + pauza;
  kořist mimo svět → totéž (R4-09); strop `StalkMaxTicks` → vzdání
  s důvodem `HuntGivenUpStalkTimeout` a pauzou 3 000 tiků; strop se
  měří až v pásmu Sneak pod 50 m (O4-12); pokles do Tired během
  plížení → vzdání s důvodem `HuntGivenUpFatigue` a pauzou (O4-06);
  přiblížení ke stojící kořisti z 150 m (Walk ~714 + Sneak ~667 tiků)
  neskončí vzdáním kvůli stropu.
- Tiché smyčky: ustálené plížení, hledání a stíhání nezapíše za tik žádný
  přechod; log obsahuje jen vstup a opuštění smyčky; čisté vyhodnocení
  smyčky kryje zpětné hrany TR.40, TR.73, TR.64.
- Výpad: vstup při `LungeRangeM`, úlovek při `CatchRangeM` (TR.Hunt.41),
  útěk kořisti nad `LungeRangeM` → stíhání (TR.Hunt.79),
  `chase_started_tick` se nepřepisuje; vzdání (TR.Hunt.80) v pořadí
  vnímání, únava, čas, každé zvlášť; úlovek má přednost před vzdáním.
- Stíhání: úlovek dosažením; vzdání ztrátou vnímání; vzdání únavou (Tired
  i prázdný sprint zvlášť); vzdání časovým stropem; pořadí kontrol
  (dosažení v témže tiku jako únava = úlovek).
- Pauza: po vzdání je Hunt v trace nepřípustný s důvodem HuntPaused,
  po uplynutí 3 000 tiků přípustný; přerušení L1/L2 pauzu nenasazuje.
- Úlovek: outcome Caught, důvod Caught, hlad beze změny, **pauza po
  úlovku** (v trace `HuntPaused`; test pojmenovaný jako dočasný, sekce
  4.6), další rozhodnutí bez lovu na odstraněnou kořist.
- Držení: kadence uprostřed stíhání záměr nepřepne; **`NotifyEvent`
  (Detected, CombatStarted, TargetLost cizího cíle) při drženém Hunt
  nepřepočítá, nezasáhne-li L1 ani L2**; L1 a kolaps lov přeruší.
- Odložený záměr: po L1 se Hunt nevrací jako odložený kandidát
  (`ClearDeferred`), po L2 ano.
- Důvody v logu: `WorkflowFailed` s důvodem zapíše `IntentCompleted` s
  tímto důvodem, `WorkflowFailed` bez důvodu zapíše jako dnes jen
  výstupní přechod (hash stávajících scénářů stejný); důvod `ThreatGone`
  s `WorkflowFailed` dál `ArgumentException`.
- Stav: test **stavu rozhodování a činností** (`ExportState`/
  `ImportState` rozhodování a činností; potřeby a pohyb export nemají,
  takže test netvrdí obnovu celého organismu): Export/Import uprostřed
  stíhání včetně `chase_started_tick` a `stalk_started_tick`, neplatné
  hodnoty odmítnuty (mimo krok lovu ≠ −1, větší než `LastStepTick`).
- Hraniční: vzdálenost 0, cíl není entita, kořist vnímaná ale mimo svět,
  opakovaný krok v témže tiku.
- Determinismus: hash celého logu ze dvou běhů stejný; alokace
  ustáleného kroku stíhání 0 B se sinkem i bez.
- **Integrační test se skutečným `PerceptionModule` lovce (povinný, R4-11):**
  vlk se skutečným vnímáním, jelen jako entita ve světě bez blacklistu a
  whitelistu vlka. Ověří díru 1 a 2 najednou: vlk detekuje jelena
  (Detected), **neuteče před ním** (žádný L1 Escape), `TargetInDanger`
  mu **nevyřadí Hunt**, a `NotifyEvent(Detected)` **neshodí držený lov**
  (žádný přepočet, `chase_started_tick` a krok workflow zůstanou). Kontrolní
  větev: stejná situace s `TreatUnlistedAsThreat = true` ukáže původní
  chování (útěk, vyřazení), aby test dokazoval vliv parametru.

### 9.2 Scénáře SCN.08 a SCN.09 (4B)

Dva organismy, sdílený stub světa. Pořadí tiku jako v SCN.07 pro každý
organismus: rozhodnutí, krok činností, potřeby; mezi organismy se po
kroku jelena synchronizuje jeho poloha a rychlost do stubu světa, aby
vlk četl aktuální `SpeedMS`. **Vnímání vlka je skutečné
(`PerceptionModule`, R4-11)**, vnímání jelena je skriptované (fáze a
vnímané entity nastavuje scénář). Řez 4 netestuje M04 jelena, testuje
lov a jeho napojení na skutečné vnímání lovce; reálné vnímání jelena
patří do kalibrace po řezu 6. Pokud by skutečné vnímání vlka činilo
scénář nestabilním, ponechá se skriptované vnímání ve scénáři a
skutečné vnímání zůstane v povinném integračním testu 4B níže.

**SCN.08 (větev B X9, úlovek):** vlk s hladem 80 (hodnota z X9,
ilustrativní), jelen se pase; vlk vybere Hunt, přibližuje se (nad 50 m
Walk, pod 50 m Sneak); jelen dosáhne Detected, L1 Escape jelena přeruší
jeho Eat, jelen utíká; vlk přejde do stíhání, dostihne jelena na
`CatchRangeM`, outcome Caught. Aserce nad logem vlka (s tichými
smyčkami se loguje jen vstup a opuštění): TR.Hunt.01/05/06/20 (vstup do
plížení), TR.34 a cesta přes stíhání (TR.36/37 nebo TR.35/79 podle
skriptu, resp. TR.19 při útěku už při vstupu do kroku), TR.56/57/43/42/
45/52; IntentCompleted s důvodem Caught; hlad vlka po úlovku neklesl;
v trace následujícího rozhodnutí je Hunt nepřípustný s důvodem
HuntPaused (dočasná pauza po úlovku, sekce 4.6); log jelena nese
IntentInterrupted a Escape. Svět při úlovku jelena odstraní (hranice
řezu 5, sekce 4.6) a vlk dál neloví tutéž kořist. Skript jelena nesmí zahájit pohyb útěku v tiku zvolení Escape, protože
provádění začíná až o tik později (sekce 6, prodleva reakce). Hash logů obou organismů ze dvou běhů stejný.

**SCN.09 (větev A X9, vzdání a pauza):** vlk se plíží, kořist zmizí
z vnímání (scénář ji odebere z vnímaných entit i ze světa); vzdání
TR.34/36/38/39/65/66, důvod HuntGivenUpPerceptionLost; následné
rozhodnutí má Hunt v trace nepřípustný s důvodem HuntPaused; po posunu
času za pauzu 3 000 tiků je Hunt znovu přípustný. Hash ze dvou běhů
stejný.

**Povinný integrační test 4B se skutečným vnímáním lovce (R4-11):**
dvouorganismový rig, vlk se skutečným `PerceptionModule`: vlk detekuje
jelena, neuteče před ním (žádný L1), `TargetInDanger` nevyřadí Hunt,
`NotifyEvent(Detected)` neshodí držený lov a hon projde plížením do
stíhání. Test se doplní o případ jelena se skriptovaným okamžitým útěkem
i s prodlevou reakce.

Časy a skóre z X9 jsou ilustrativní (ověřeno v plánu řezu 3); scénáře
asertují pořadí přechodů a důvody, ne absolutní tiky z X9.

### 9.3 Graf a kontrola shody

Graf lovce obsahuje v1 kroky WF.Hunt a přechody tabulky katalogu včetně
navržených TR.Hunt.79 a TR.Hunt.80, pokud je Jan schválí; jinak se výpad
zjednoduší podle rozhodnutí R4-05 a graf odpovídá kódu. Zpětné hrany
tichých smyček (TR.40, TR.73, TR.64) jsou v grafu a tabulce, i když se
v logu nezapisují (sekce 5.1). Kontrola shody musí po zobecnění dál
chytit nesoulad grafu jelena i lovce s X8, tabulkou a kódem; negativní
test kontroly (záměrná neshoda v kopii dat) je součástí 4B, aby
zobecnění kontrolu neoslabilo.

### 9.4 Odhad rozsahu testů

Odhad, ne měření: 4A cca 80–120 nových asercí v 12–16 testovacích
funkcích (včetně integračního testu se skutečným vnímáním lovce), 4B
cca 40–60 asercí (SCN.08/09, integrační test, graf, výkon). Prerekvizita
`m03-sprint-fatigue` mění testy únavy M03 a 3B mimo tento odhad. Celkový počet
testů po řezu 4 řádově 1 380–1 420 proti baseline 1 286. Nové soubory:
`ActivitiesTests.Slice4A.cs`, `ActivitiesTests.Slice4B.cs` (scénáře a
výkon), rozšíření `WorldQueryStub`. Stávající testy se nemění, kromě
případných volání konstruktoru `WorldEntityInfo`, která výchozí hodnota
`SpeedMS` zachová.

## 10. Odchylky proti specifikaci

K zápisu jako DEV záznamy v 4B (položka 8 už v 4A, sekce 8.1 commit 9),
po schválení příslušných návrhů:

1. **Jednotky času lovu a pauza po honu** (R4-03): specifikace M06.S5
   převádí sekundy × 10 tiků; slovo „herní“ v debatách a zadání tomu
   odporuje. Oprava znění na simulační sekundy. Pauza po honu je podle
   rozhodnutí Jana **3 000 tiků** (300 simulačních s = 5 herních hodin),
   ne 6 000 tiků (600 s × 10) podle `PAR.M06.hunt_pause_s`; parametr a
   jeho jednotka se ve specifikaci opraví.
2. **Search bez kořisti** (R4-02): X9 SCN.WD.04 počítá s hledáním bez
   vnímané kořisti, přípustnost ACT.Hunt vyžaduje kořist vnímanou.
   Řez 4 provádí hledání jen nad cílem záměru a bez vnímání lovec stojí
   na místě; hledání bez cíle po v1.
3. **Přechody výpadu** (R4-05): **TR.Hunt.79** (vypad → stihani) a
   **TR.Hunt.80** (vypad → vzdani) v X8 chybí; navrhují se k doplnění.
   Čísla 77 a 78 jsou v X8 obsazená (DEV.107).
4. **Boj bez výsledku** (R4-07): TR.Hunt.46 (kořist uteče živá) se
   v řezu 4 neprovádí; boj_vysl jde vždy do uloveni. Doplní řez 6.
5. **Události a operace lovu** (R4-08): `HuntGivenUp`, `HuntPaused`,
   `EvaluateChase`, `ReportChaseCaught`, `ReportChaseFailed` z M06.S4 se
   jako veřejné API nezavádějí; důvod ukončení nese `CompletionReason`
   v události `IntentCompleted` (i při `WorkflowFailed`, jen s důvodem ≠
   None). Navazuje na rozhodnutí řezu 2 o `IsHuntPaused`.
6. **Vlastník pauzy**: už zaznamenaná odchylka z řezu 2
   (`hunt_pause_until_tick` vlastní rozhodování), řez 4 ji nemění.
7. **Klíč `stalk_started_tick` a časový strop plížení** (4b-2): klíč ve
   specifikaci není; podmínka TR.Hunt.39 (ztrata → vzdani) se rozšiřuje
   o limit `StalkMaxTicks` s důvodem `HuntGivenUpStalkTimeout`; strop
   se měří až od vstupu do pásma Sneak (O4-12).
8. **DOČASNÉ: pauza lovu po úlovku** (R4-07, sekce 4.6): specifikace
   a rozhodnutí Jana říkají, že hlad klesá až krmením a úlovek pauzu
   nenasazuje; do řezu 5 pauza po `Caught` nahrazuje sytost. Podmínka
   odstranění: zavedení krmení (WF.Feed) v řezu 5.
9. **Rozšíření konfigurace rozhodování** (varianta 1a, 4a-1):
   `TreatUnlistedAsThreat` mění definici hrozby pro L1 a
   `IsTargetInDanger` u predátora, `Fatigued` je nový důvod nepřípustnosti
   Hunt; `HuntGiveUpFatigueStage` dává kódovou podobu
   `PAR.M06.hunt_give_up_fatigue_stage` (ve specifikaci bez `code`).
10. **Tiché smyčky** (O4-08): zpětné hrany TR.40, TR.73 a TR.64 existují
    v tabulce, grafu a kódu, ale nezapisují se do logu.
11. **Držení Hunt v `NotifyEvent`** (R4-06): specifikace držení řeší jen
    pro `Update`, rozšíření na události je nové.

## 11. Otevřené body

- **O4-01 (OPEN.06)** Hodnota limitu hledání: návrh 300 tiků (R4-02),
  kalibrace se scénáři.
- **O4-02 (OPEN.12)** Jeden, nebo dva dosahy lovu a jejich hodnoty:
  návrh R4-05.
- **O4-03** Práh rychlosti útěku kořisti a režimy pohybu lovu: pracovní
  hodnoty R4-04/R4-10; poklus jelena 3,08 m/s je nad prahem 2,0, takže
  jelen v poklusu se čte jako utíkající. Je to záměr, nebo má práh být
  nad poklusem?
- **O4-04** Kořist mimo svět: pauza jako při ztrátě vnímání (R4-09),
  nebo bez pauzy, až svět umí říct příčinu zmizení (řez 5/6).
- **O4-05** Po úlovku: kdo a kdy odstraní kořist ze světa (hranice řezu
  5, sekce 4.6). Opakování lovu je teď kryté dočasnou pauzou po úlovku,
  odstranění kořisti ze světa dělá do řezu 5 svět/scénář.
- **O4-06 (ROZHODNUTO (Jan), t204u)** Únava při plížení: lovec, který
  se během plížení dostane do stupně Tired, vzdá lov už v plížení
  stejným vzdáním `HuntGivenUpFatigue` s pauzou, nečeká až na výpad
  nebo stíhání. Kontrola v kroku ztrata (sekce 5.2), zapisuje se jako
  ODCHYLKA do DEV.
- **O4-07** Postup lovu (sekce 5.3): vzorec, nebo nula do úlovku.
- **O4-08 (ROZHODNUTO (Jan), t204u)** Objem logu: tiché smyčky, jen
  opuštění smyčky se loguje; samo-přechody TR.40, TR.73 a TR.64 se
  každý tik nelogují (sekce 5.1).
  Zbývá náklad přepočtu L1 při trvalém Detected (nález auditu 3B).
- **O4-09** Druhové modifikátory sazeb únavy a rychlosti (jelen
  s dvojnásobnou výdrží na běh, vlk s dvojnásobnou rychlostí, bonusy
  z naučených dovedností): Jan je zmínil. OVĚŘENO: architektura je nese
  (`SpeciesNeeds.FatigueRates`, `SprintSecondsPerPoint`,
  `SpeciesMovement`), ale `ReferenceCreatures` dnes dávají všem stejné
  `FatigueRates.DefaultD3()` a `sprintSecondsPerPoint: 2`. Kdy a jak je
  zavést, je mimo prerekvizitu a řez 4; čísla v sekci 2.4 jsou bez nich.
- **O4-10** Držené Escape a Rest mají stejnou mezeru v `NotifyEvent` jako
  Hunt. Sjednotit, pokud baseline projde beze změny hashů; jinak
  samostatný krok se souhlasem Jana.
- **O4-11** Import `ActivitiesState`: ověřit v 4A, že žádný stávající test
  nevkládá `default(ActivitiesState)` a jaké je pořadí importu rozhodování
  a činností (validace kroku lovu čte stav rozhodování).
- **O4-12 (ROZHODNUTO (Jan), t204u)** Rozsah stropu plížení. Strop
  `StalkMaxTicks` 1 200 tiků se měří **až v pásmu Sneak (pod 50 m)**;
  `stalk_started_tick` se nastaví při přechodu do pásma Sneak
  (sekce 4.5). Přiblížení ke **stojící** kořisti ze 150 m trvá 714 tiků
  v pásmu Walk (100 m při 1,4 m/s) a 667 tiků v pásmu Sneak (40 m při
  0,6 m/s), dohromady asi **1 381 tiků**; do stropu se počítá jen
  667 tiků v pásmu Sneak, takže přiblížení z 150 m bez problému vyjde
  a zároveň se zamezí nekonečnému plížení.
- **O4-13** Konfigurace predátora s `TreatUnlistedAsThreat = false` musí
  mít skutečné hrozby (člověk, medvěd) v blacklistu jako `Threat`; ověřit
  v `ReferenceCreatures`.

## 12. Akceptační kritéria

Řez 4 je hotový, když:

1. Prerekvizita `m03-sprint-fatigue` je sloučená v `main` před začátkem
   4A.
2. Konfigurace vlka (Hunt v rozhodovací i prováděcí konfiguraci,
   `TreatUnlistedAsThreat = false`) jde složit a lov se provede podle
   sekce 5 bez selhání `WorkflowFailed` na cestě k úlovku i vzdání.
3. Všechny testy procházejí lokálně, včetně stávajících 1 286 asercí
   baseline (po změnách prerekvizity), SCN.08/09, integračního testu se
   skutečným `PerceptionModule` lovce (4A i 4B) a hashů logů ze dvou
   běhů.
4. Ustálený krok stíhání alokuje 0 B se zapnutým i vypnutým sinkem a
   nezapisuje do logu; tik 1 000 entit s krokem lovu je pod 2,5 ms.
5. `kontrola_shody.py` prochází pro graf jelena i lovce; vygenerované
   `.mmd` odpovídají generátoru, ručně se neupravují.
6. Pauza po vzdání (3 000 tiků) je vidět v trace jako důvod vyřazení
   HuntPaused a po jejím uplynutí je Hunt znovu přípustný; Hunt ve
   stupni Tired je nepřípustný s důvodem `Fatigued`.
7. Hlad lovce úlovkem neklesne; žádný hod ani `System.Random` v cestě
   lovu; po úlovku platí dočasná pauza lovu, zdokumentovaná v kódu
   (`TODO(řez 5)`), v M06 i v DEV záznamu (sekce 4.6).
8. Vlk se skutečným vnímáním neutíká před detekovanou kořistí,
   `TargetInDanger` mu nevyřadí Hunt a `NotifyEvent` neshodí držený lov.
9. Odchylky sekce 10 jsou zapsané jako DEV záznamy, povrch API
   v `ZASADY_API.md` je aktualizovaný, plán má sekci stavu po auditu.
10. Každá větev je po dokončení ohlášená Janovi s odkazem na poslední
    commit; merge do main až po auditu a souhlasu Jana.

## 13. Stav po auditu 4A

Skeptický audit 13. 12. 2026 nad `6272a2a` (10 commitů nad `9063f85`).
**Verdikt:** jádro 4A odpovídá plánu, kritické díry 1 (`TreatUnlistedAsThreat`
v `CheckLayers` i `IsTargetInDanger`) a 2 (držení Hunt proti `Update`,
`Detected`, `CombatStarted` a `TargetLost` cizího cíle) jsou zavřené
a kryté testy. Opravy auditu jsou na větvi, body A4-01 a A4-02 jsou
rozhodnuté Janem (13. 12. 2026) a větev je připravená pro start 4B.

**Ověřeno v kódu:** pořadí kontrol v plížení, výpadu a stíhání podle
sekce 5.2 (dosažení před vzdáním, vzdání v pořadí vnímání, únava a
sprint, čas); tiché smyčky TR.40, TR.73 a TR.64 se nelogují; 33 řádků
WF.Hunt včetně TR.Hunt.79 a TR.Hunt.80 bez kolize s TR.Hunt.77 a 78;
hledání stojí a polohu neviděné kořisti nečte, limit 300 tiků; pauza
3 000 tiků po vzdání i DOČASNĚ po úlovku (`TODO(řez 5)`, DEV.128,
poznámky v M06, test); `WorkflowFailed` zapíše `IntentCompleted` jen
s důvodem lovu, ostatní důvody dál končí `ArgumentException`
(`ActivitiesTests.Audit3B.cs` beze změny); lov nevolá `UpdateTarget`;
`ImportState` kontroluje tiky lovu proti kroku workflow a
`LastStepTick`; alokační test měří skutečný ustálený krok stíhání
(stejné pořadové číslo záměru a krok stihani po 1 200 ticích), 0 B se
sinkem i bez něj; žádné nové veřejné typy (117).

**Opravy auditu:**

1. `WorldEntityInfo.SpeedMS` odmítne NaN, nekonečno a zápornou hodnotu
   (`ArgumentOutOfRangeException` v `init`, platí i pro `with`): NaN by
   lov tiše četl jako stojící kořist a nekonečno jako utíkající.
2. Bod A: `stalk_started_tick` se návratem kořisti do pásma Walk vědomě
   nenuluje, strop běží od prvního vstupu do pásma Sneak; kořist kmitající
   kolem 50 m by jinak strop odkládala donekonečna. Upřesněna dokumentace
   v kódu a v sekci 4.5, regresní test.
3. Bod C (O4-13): referenční vlk má člověka (`clovek`) v blacklistu, takže
   s `TreatUnlistedAsThreat = false` před ním utíká; medvěd v referenčních
   druzích není. Regresní test se skutečným `PerceptionModule` a
   `WolfDecision`. Stávající testy se nezměnily.
4. Regresní test, že sprint lovu skončí při vzdání, úlovku, přerušení L1
   i L2 (chyba nenalezena, pojistka).

**Rozhodnutí Jana po auditu 4A (13. 12. 2026, t207u až t208u):**

- **A4-01 (ROZHODNUTO, Jan): `HalfDistanceM = 100 m` v konfiguraci vlka (`WolfDecision`).**
  Skóre Hunt je s · h / (h + d) − 1/3 (s = naléhavost hladu, h = `HalfDistanceM`,
  cena Hunt (0,5 + 0,5 + 0) / 3). Kladné je pro d < h · (3s − 1). Při
  `HalfDistanceM = 100 m` (datový parametr v `DecisionConfiguration` podle druhu,
  rozsah 1 až 500 m; společný pro všechny L3 činnosti s cílem v prostoru,
  nesouvisí s dosahy vnímání) vychází hlad 80 kladně do 140 m a hlad 100 do
  200 m. Model skórování 2B se nemění; v 4B nastavit `HalfDistanceM = 100 m`
  v `WolfDecision` a použít ho v SCN.08/09.
- **A4-02 (ROZHODNUTO, Jan): pásmo Walk bez stropu vyřešit v 4B.**
  Kořist odcházející rychlostí 1,4 až 2,0 m/s (pod prahem útěku a ne pomaleji
  než chůze vlka 1,4 m/s) dnes drží lovce v pásmu Walk bez časového limitu
  (únava z chůze dá Tired až kolem 10 800 tiků) a držený Hunt mezitím blokuje
  L3 včetně žízně. Doplnit pojistný strop celého přiblížení (nebo celého Hunt)
  v rámci 4B včetně testu.
- O4-10 trvá (držené Escape a Rest mají v `NotifyEvent` stejnou mezeru).

## 14. Stav po auditu 4B

Skeptický audit 13. 12. 2026 nad `300f256` (5 commitů 4B nad `84e40ef`,
větev `m06-rez-4`, 4B se vedlo na téže větvi místo samostatné
`m06-rez-4b`). **Verdikt:** 4B odpovídá sekcím 8.2, 9.2 a 9.3, bez
kritické chyby; opravy auditu jsou na větvi a akceptační kritéria sekce 12
(body 1 až 9) jsou splněná. Bod 10 (ohlášení a merge do main) čeká na Jana.

**Ověřeno v kódu a během:**

- A4-01: `ReferenceCreatures.WolfDecision` má `HalfDistanceM = 100`, rig
  SCN.08/09 a integrační test ho používají přímo (bez přepsání), vlk volí
  Hunt ze 120 m.
- A4-02: `HuntApproachMaxTicks` (výchozí 3 600 tiků, pracovní hodnota) se
  měří od `action_started_tick` záměru, který je v exportu rozhodování
  a podržení téhož záměru ho nenuluje; nový klíč stavu ani alokace nepřibyly.
  Vzdání nese `HuntGivenUpStalkTimeout` a nasazuje pauzu 3 000 tiků.
- SCN.08 a SCN.09 běží přes skutečné `DecisionModule`, `ActivitiesModule`,
  `MovementModule` a `PotrebyModule` obou organismů a skutečné
  `PerceptionModule` vlka; jelen má skriptované vnímání podle sekce 9.2.
  SCN.08 končí `Caught`, hlad neklesne, svět kořist odebere a následné
  rozhodnutí má Hunt `HuntPaused`; SCN.09 končí
  `HuntGivenUpPerceptionLost`, `HuntPaused` a po 3 000 tikách je Hunt
  přípustný. Hash logů obou organismů je ve dvou bězích stejný.
- V cestě lovu není `System.Random` ani hod (v `cs/Willage.Organism` není
  `Random` vůbec).
- Výkonový test měří 1 000 lovců v ustáleném stíhání téhož záměru, včetně
  rozhodnutí v kadenci a kroku činností.
- `m06-workflow-vlk.mmd` i ostatní grafy odpovídají generátoru (přegenerování
  nedá diff), `kontrola_shody.py` projde, TR.Hunt.79/80 jsou v X8,
  DEV.128 až DEV.138 v X12 (DEV.138 je A4-02), počet veřejných typů 117
  odpovídá kódu.

**Opravy auditu:**

1. Validace `HuntApproachMaxTicks`: kromě `> 0` nově nejméně
   `StalkMaxTicks`; kratší strop přiblížení by strop plížení (měřený od
   pozdějšího vstupu do pásma Sneak) tiše vyřadil. Testy záporné hodnoty,
   hodnoty pod stropem plížení, rovnosti a výchozí hodnoty.
2. Regresní test výchozího stropu: kořist odchází přesně prahovou
   rychlostí 2,0 m/s, vlk drží týž Hunt i proti kadenci, přestože je na
   dosah voda a žízeň roste, hon skončí přesně v tiku 3 600, Hunt je
   `HuntPaused`, uvolněné L3 zvolí Drink a po pauze je Hunt přípustný.
3. Regresní test, že strop přiblížení přežije `ExportState`/`ImportState`
   uprostřed přiblížení a vzdání nastane v původním tiku.
4. Integrační test se skutečným vnímáním nově ověřuje, že
   `NotifyEvent(Detected)` držený lov neshodí ani znovu nezvolí (týž
   záměr a jediné `IntentSelected` Hunt až do úlovku).
5. Výkonový test kontroluje všech 1 000 lovců (dřív jen první a poslední):
   týž záměr Hunt, krok stihani a skutečný posun; nově měří i alokace
   celého tiku (rozhodnutí a krok) s výsledkem 0 B se sinkem i bez něj.
6. `kontrola_shody.py --self-test`: zrušena tolerance chybějících
   TR.Hunt.79/80 (reálná data musí projít s 0 chybami), přidána mutace
   chybějícího řádku TR.Hunt.79 v X8; aktualizován docstring a README.

**Poznámky mimo rozsah 4B (bez opravy):**

- `BehaviorState` je `record struct` s `DecisionTrace`, který nese inline
  pole; `==` na `BehaviorState` končí `NotSupportedException`. Testy
  porovnávají jednotlivé klíče. Kandidát na samostatnou opravu rovnosti.
- Alokační test `WorldQuery` v `DecisionAssemblyTests.cs` občas jednorázově
  hlásí 24 624 B (viděno i při mergi `m03-sprint-fatigue`); při opakování
  prochází, 4B se ho netýká.
- M06 nemá PAR řádky pro parametry lovu z 4A ani `HuntApproachMaxTicks`
  (kromě pauzy); doplnit při kalibraci po řezu 6.

## 15. Zapracování auditu plánu a rozhodnutí Jana (13. 12. 2026)

| Zdroj | Obsah | Kde v plánu |
|---|---|---|
| Audit, díra 1 | predátor bere kořist jako hrozbu; ROZHODNUTO 1a `TreatUnlistedAsThreat` | 2.2, 3.1 bod 12, 4.4a, 4.7, 9.1 |
| Audit, díra 2 | `NotifyEvent` obchází držení Hunt; ROZHODNUTO | 2.2, 3.1 bod 13, R4-06, 4.7, 9.1 |
| Jan, bod 2 | pauza po honu 3 000 tiků | 2.3, 3.1 bod 5 a 14, R4-03, 4.4, 10 |
| Jan, bod 3 | dočasná pauza po úlovku, dokumentace v kódu a M06 | 3.1 bod 15, R4-07, 4.6, 8.1, 10 |
| Jan, 4a-1 | Tired: Hunt v L3 nepřípustný | 3.1 bod 16, 4.4a, 4.7 |
| Jan, 4b-2 | pásma Walk/Sneak na 50 m, strop plížení 1 200 tiků | 3.1 bod 17, R4-05, 4.4, 5.2, O4-12 |
| Jan, t204u | prerekvizita `m03-sprint-fatigue` SLOUČENA do `main` (`c44812b`) | 1.4 |
| Jan, t204u, O4-12 | strop plížení 1 200 tiků se měří až v pásmu Sneak pod 50 m | 3.1 bod 17, R4-05, 4.4, 4.5, 5.2, 9.2, 10 |
| Jan, t204u, O4-08 | tiché smyčky: TR.40, TR.73, TR.64 se nelogují každý tik | 5.1, 9.2 |
| Jan, t204u, O4-06 | vzdání lovu už v plížení při poklesu do Tired | 4.7, 5.2, 9.2 |
| Jan, t201u až t203u | prerekvizita `m03-sprint-fatigue`, Run 30 a Sprint 60 | 1.4, 2.4, 3.1 bod 18 |
| Audit R4-02 | hledání bez vnímání stojí na místě | R4-02, 5.2 |
| Audit R4-05 | číslování od TR.Hunt.79, podmínky a pořadí vzdání ve výpadu | R4-05, 5.2, 9.3, R4-12 |
| Audit R4-08 | přesná sémantika `WorkflowFailed` a důvodu, jen při ≠ None | 2.2, R4-08, 4.8, 9.1 |
| Audit R4-11 | integrační test se skutečným vnímáním lovce v 4A i 4B | R4-11, 9.1, 9.2, 8.1, 8.2 |
| Audit sekce 2.4 | přepočet fyziky stíhání s novými sazbami | 2.4 |
| Audit sekce 4.7 | L1 volá `ClearDeferred`, žádný odložený kandidát | 4.7, 9.1 |
| Audit `ChaseStartedTick` | `default` dá 0; výchozí −1, validace, `LastStepTick` | 4.5, O4-11 |
| Audit O4-08 | objem logu: tiché smyčky | 5.1, O4-08 |
| Audit drobnosti | test stavu rozhodování a činností, zákaz `UpdateTarget`, prodleva reakce, hlavička ZASADY_API | 9.1, 5.3, 6, 8.2 |
| Audit R4-04 | pozor na čtyřprvkovou dekonstrukci `WorldEntityInfo` | R4-04, 4.8 |
| Jan, t208u, A4-01 | `HalfDistanceM = 100 m` v `WolfDecision` (parametr konfigurace organismu) | 13 |
| Jan, t207u, A4-02 | strop pásma Walk vyřešit v 4B | 13 |