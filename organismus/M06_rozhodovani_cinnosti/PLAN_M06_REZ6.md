# Plán řezu 6 M06: boj (M11), zdraví (M12) a přerušení činností

Stav: NÁVRH k rozhodnutí Jana. Větev `m06-rez-6` z `main` `26492a7`
(úklid repa sloučen, schváleno Janem 2026-12-14 14:18). Řezy 1 až 5 jsou
v `main`, řez 5 krmení a mrtvola jako `f5a0167`. Značení jako v plánu
řezu 5: ROZHODNUTO (Jan), OVĚŘENO (čtením kódu nebo spuštěním),
PRACOVNÍ (hodnota k ladění, ne rozhodnutí), NÁVRH, ODCHYLKA (DEV k zápisu).

## 0. Shrnutí pro Jana

Řez 6 je poslední řez dráhy M06. Po něm má být v1 rozhodování a činností
kompletní: rozhodování ve třech vrstvách, kandidáti a utilita, workflow
jelena, lov, krmení a mrtvola a nově boj jako událost, která přeruší
jakoukoli činnost včetně krmení, odpočinku a útěku.

Důležité zjištění z průzkumu: boj nejde udělat jen v M06. Specifikace ho
dělí na tři moduly a dva z nich v kódu vůbec nejsou:

- M11 `boj` vlastní vyhodnocení kol, útok, obranu, iniciativu a
  zranitelnost. Kód neexistuje, existuje jen MiniMax prototyp na větvi
  `minimax-organismus-m11`, který se podle stojícího pravidla nepřebírá,
  jen se z něj čte tvar.
- M12 `zdravi` vlastní životy, zranění a smrt. Kód neexistuje a bez něj
  nemá boj kam odečíst zranění ani jak poznat smrt kořisti. Dnes úlovek
  znamená smrt bez boje, `TryReportKill` mrtvolu vytvoří rovnou.
- M06 vlastní vstup z události boje, přerušení, odložený záměr a návrat
  po boji. V kódu jsou připravené zárodky: `DecisionEventKind.CombatStarted`,
  `InterruptReason.CombatStarted`, definice ACT.Fight v katalogu a kroky
  ST.Hunt.boj a ST.Hunt.boj_vysl, ale přerušení se zatím neprovádí, jen
  přepočet, a TR.Hunt.46 (kořist uteče z boje živá) v tabulce přechodů
  chybí podle DEV.132, která ho výslovně odkládá do řezu 6.

Návrh proto je: řez 6 zavede M11 a minimální M12 podle jejich v1 štítků
(partial) a napojí je na M06. Fázování 6A jádro boje a zdraví, průběžný
audit, 6B integrace do M06 a lovu, 6C scénáře, diagramy a dokumentace.
Rozhodnutí pro Jana jsou R6-01 až R6-14 v sekci 14, každé s doporučením
a zamítnutou alternativou.

## 1. Kontext a zdroje pravdy

### 1.1 Kde řez 6 stojí v dráze řezů

Dráha M06 podle rozhodnutí Jana z 2026-12-11: 1 kostra rozhodování,
2 kandidáti a utilita, 3 workflow jelena, 4 lov, 5 krmení a mrtvola,
6 boj a přerušení. Řezy 1 až 5 jsou v `main` včetně auditů. Po řezu 6
zbývá mimo dráhu: kalibrace (úspěšnost lovu kolem 20 %, parametry boje
a hladu), integrace do Godotu a serveru, sociální osa, paměť a hledání
zdrojů, potřeba Péče o tělo a léčení, řez zdraví s postihy hladovění
(R5-53) a fasáda API pro jednoduchou simulaci. Nic z toho není součást
řezu 6, viz sekce 4.3 a 15.

### 1.2 Zdroje pravdy

- Specifikace: `organismus/KONCEPT_ORGANISMU.md` (X5 katalog činností,
  X6 události a přerušení INT.33, X8 workflow WF.Fight a WF.Hunt,
  X9 scénář SCN.WD.09, SCN.WD.13 a SCN.WD.14, X11 OPEN.07, OPEN.31,
  OPEN.32, X12 DEV do DEV.166), `organismus/M06_rozhodovani_cinnosti/`,
  `organismus/M11_boj/M11_boj.md`, `organismus/M12_vitalita_zdravi/`,
  `organismus/ROZHODNUTI.md` (R-2026-12-05-15 cílový bojový systém),
  `organismus/ZASADY_API.md`.
- Plány řezů 4 a 5 včetně stavu po auditech, zejména DEV.132
  (TR.Hunt.46 do řezu 6), DEV.150 (hledání zdrojů až po řezu 6) a
  R5-07 (převzetí mrtvoly bez výlučnosti, spory jsou sociální chování).
- Kód po řezu 5 v `cs/Willage.Organism` a testy
  `cs/Willage.Organism.Tests`, diagramy v `organismus/diagramy/`.
- Auditní checklist `~/workspace/custom-skills/audit-planu-a-kodu/SKILL.md`.

### 1.3 Zásada obecného modelu

Organismus je obecný model, vlk, jelen, člověk a skřet jsou příklady
promítnuté do něj. Konkrétní organismus určuje konfigurace: sada modulů,
data druhu, parametry a presety. Boj se navrhuje jako plný model
(zbraně, zbroj, zranitelnost, situační bonusy, práh útěku) a zjednodušení
je vědomá volba přes konfiguraci a presety, například přirozená zbraň
zvířete, nulová zbroj a vypnuté situační bonusy, ne zapečená zkratka
v kódu. Filozofie Jana: složitější model nejdřív, zjednodušit později.

## 2. Ověřený stav repa (main `26492a7`)

### 2.1 Baseline ověřená spuštěním (14. 12. 2026)

- Testy organismu: OK 2103, chyb 0
  (`~/.dotnet/dotnet run -c Release --project cs/Willage.Organism.Tests`).
- Kontrola shody diagramů: OK, graf jelen 17 a vlk 36 přechodů, tabulka
  přechodů 53 řádků proti X8, 49 řádků PAR proti kódu.
- Veřejný povrch API: 120 veřejných typů podle ZASADY_API sekce 1
  (oprava počtu 2026-12-14). V sekci 10 téhož dokumentu zůstává starý
  údaj 117, rozpor k opravě v dokumentaci řezu 6, ne tichá oprava teď.
- Struktura po úklidu: specifikace v `organismus/`, studie v `geo/`,
  společná data v `sdilene/`, kód v `cs/`. Plán řezu 6 patří vedle
  plánů předchozích řezů do `organismus/M06_rozhodovani_cinnosti/`.

### 2.2 Co pro boj už existuje (OVĚŘENO čtením kódu)

- Katalog činností má definici ACT.Fight: bez potřeby, spouštěč událost
  `M11.EV.CombatStarted`, workflow WF.Fight, cíl Entita, náklady
  0,3 a 0,5 (PRACOVNÍ). `StartStepFor` mapuje WF.Fight na ST.Fight.Start.
  Kandidát Fight se ale nesestavuje a provádění by skončilo
  `WorkflowFailed` jako neznámá činnost mimo prováděné.
- `DecisionEventKind.CombatStarted`, `RecalculationReason.CombatStarted`
  a `InterruptReason.CombatStarted` existují. `NotifyEvent` při
  CombatStarted zapíše událost do logu a přepočítá, držený lov přepočet
  blokuje, nezasáhne-li L1 ani L2 (R4-06). Vlastní přerušení bojem se
  neprovádí, komentář v kódu ho odkládá do řezu 6 podle INT.33.
- WF.Hunt má kroky ST.Hunt.boj a ST.Hunt.boj_vysl a přechody TR.Hunt.41,
  TR.Hunt.42, TR.Hunt.43 a TR.Hunt.45 v katalogu, grafu vlka i kódu.
  Provádění je ale projde v jediném tiku bez boje: `AdvanceCatch`
  řetězí boj, boj_vysl, uloveni a ulovek a `CompleteHuntCaught` ohlásí
  usmrcení světu přes `IWorldCarcassAccess.TryReportKill`. Kořist tedy
  dnes umírá dostižením, přesně jak říká R-2026-12-05-15 pro první
  entity, a TR.Hunt.46 chybí podle DEV.132.
- Odložený záměr existuje: přerušení vrstvou L2 záměr uloží a po
  dokončení se vrací jako kandidát s původem Deferred, přerušení L1 ho
  ruší (OPEN.14 varianta B, ROZHODNUTO). RULE.M06.DeferredIntent říká,
  že přerušení bojem záměr ukládá stejně jako L2.
- Atributy M02 existují: `IAttributes` s `GetBaseline`, `GetBonus`
  a `GetEndurance`, tabulka bonusů pro stupně 1 až 32, anatomie s hmotností
  jedince. Referenční druhy mají atributy Síla, Obratnost a Odolnost
  (laň 14, 15, 12; vlk 12, 15, 10; zajíc 3, 17, 6; člověk 11, 11, 11;
  skřet 9, 11, 8) a hmotnosti instancí (laň 120 kg, vlk 30 kg).
  Pracovní testovací data, ne závazné herní hodnoty.
- Potřeba Safety existuje v M03 včetně `RaiseSafety`. Potřeba Péče
  o tělo v kódu není, `NeedId` ji nemá. Únava má stupně a sazby podle
  `ActivityKind`, bojový druh činnosti mezi nimi není.
- Svět je pro organismus čtecí `IWorldQuery` plus zápisová služba
  mrtvoly `IWorldCarcassAccess` z řezu 5. Produkční implementace světa
  neexistuje, scénáře používají testovací stub a rig dvou organismů
  `HuntScene` z řezu 4B, rozšířený v řezu 5 o `IVyziva`.
- Scénáře SCN.01 až SCN.12 existují, řez 6 pokračuje SCN.13 a dál.

### 2.3 Co pro boj chybí (jádro řezu 6)

- Modul M11 `boj` celý: data druhu pro boj, snapshot čísel souboje,
  deterministické hody k6, vyhodnocení kola, stav souboje, zranitelnost.
- Modul M12 `zdravi` v rozsahu v1 partial: životy, `ApplyDamage`, smrt
  a příčina smrti. Bez něj boj nemá důsledek.
- Přerušení bojem v M06: vstup do WF.Fight z jakékoli činnosti včetně
  Rest, Escape a Feed, držení boje proti kadenci a L3, návrat po boji,
  obnova odloženého záměru.
- Výsledek boje v lovu: kořist zabita, kořist uteče živá (TR.Hunt.46),
  lovec uteče nebo zemře, pauza po neúspěchu.
- Smrt organismu jako stav: mrtvý tvor nerozhoduje, neprovádí činnost,
  jeho záměry a cíle ostatních se ruší, mrtvola vzniká i mimo lov.
- Diagram WF.Fight a přechody TR.Fight.01 až 04 v katalogu, grafu
  a kontrole shody. Dnes v tabulce přechodů katalogu nejsou.
- Konfigurace boje v datech druhu a presetech, validace složení
  (prováděný Hunt a Fight vyžadují boj a zdraví, vzor R5-12).

### 2.4 Ověřené rozpory a mezery specifikace (k zápisu, ne k tiché opravě)

1. **Rozsah v1 boje.** M06 S11 říká: boj o kořist uvnitř WF.Hunt je ve
   v1, obecný boj Fight mimo lov je později. M11 S11 a X9 ale vedou
   SCN.WD.13 boj z Restu a SCN.WD.14 zranění jako v1 a ACT.Fight má
   štítek castecne. Zadání řezu 6 jako posledního řezu s přerušením
   činností míří na obecný mechanismus. Plán navrhuje obecný mechanismus
   přerušení a WF.Fight v řezu 6 a štítky v1 po řezu srovnat, viz R6-02.
2. **Délka kola boje proti tiku.** PAR.M11.combat_round_seconds říká
   1 až 2 herní sekundy, rozhodnuto. Herní hodina je 600 tiků, herní
   sekunda je tedy šestina tiku a kolo by nešlo krokovat. Stejný rozpor
   jednotek řešil řez 4 u lovu (DEV.129, simulacní sekundy). Plán
   navrhuje kolo v ticích, PRACOVNÍ 10 tiků, a zápis DEV, viz R6-05.
3. **Vzorce čísel souboje.** RULE.M11 v M11 S6 jsou převzaté z MiniMax
   kódu a zápis se znaménky je v textu nejednoznačný, například
   AttackNumber z útočného čísla zbraně, bonusu z průměru Síly a
   Obratnosti a postihů únavy. Základ iniciativy, odečet postihu únavy
   a párování varianty Plus jsou konflikty DEV.62, DEV.66 a DEV.69.
   Plán vzorce přepisuje do jednoznačné podoby jako NÁVRH k potvrzení,
   viz R6-06, a nic z MiniMax kódu nepřebírá.
4. **Kdo řídí kola dvou organismů.** Specifikace říká, že M11 vyhlašuje
   události a M06 na ně reaguje, ale neříká, kdo volá ResolveRound pro
   dvojici a v jakém pořadí se krokuje svět. Orchestrace mezi organismy
   zatím neexistuje, rig ji dělá v testu. Plán navrhuje řízení přes
   provádění činností a sdílený kontrakt dvojice, viz sekce 5.2 a R6-03.
5. **Životy zvířat a humanoidů.** M12 říká přírůstek 1 až 6 za úroveň
   jako návrh a zvířata bez úrovně mají životy podle hmotnosti, vzorec
   chybí. Bez čísla nejde boj kalibrovat ani testovat smrt kořisti.
   Plán navrhuje PRACOVNÍ vzorce, viz R6-04.
6. **Péče o tělo a léčení.** Zranění má zvednout potřebu Péče o tělo,
   ale potřeba v kódu není a M12 S11 léčení, bolest a zranění po částech
   těla odkládá později. Řez 6 proto zranění zaznamená jen jako úbytek
   životů a příznak pro pozdější řez zdraví, viz R6-13.
7. **Útěk z boje a z lovu.** TR.Hunt.49 lovec prohrál a utíká má štítek
   později, hranice útěku je OPEN.32 a útěk spouští jen Detected nebo
   prohraný boj. Plán navrhuje práh životů jako konfiguraci a útěk přes
   stávající L1 Escape po skončení boje, viz R6-07.
8. **Smrt a mrtvola mimo lov.** Mrtvolu dnes vytváří jen lovec ohlášením
   usmrcení kořisti. Smrt v boji mimo lov, smrt lovce a smrt hladem
   (řez zdraví) nemají cestu vzniku mrtvoly. Plán navrhuje zobecnění
   zápisové služby světa, viz R6-11.
9. **Situační bonusy a obnova po boji.** OPEN.31 a OPEN.07 nemají
   rozhodnutí Jana, specifikace má doporučení. Plán je předkládá jako
   R6-08 a R6-09 s pracovními hodnotami, aby řez nemusel čekat.
10. **Dva moduly M12.** Specifikace dělí M12 na `uroven_vitalita` a
    `zdravi` se dvěma sadami klíčů. Kód žádný z nich nemá. Plán navrhuje
    jeden modul `zdravi` v řezu 6 a rozdělení až s úrovněmi, viz R6-03
    a DEV k zápisu.

## 3. Rozhodnutí vlastníka

### 3.1 Rozhodnuté Janem: plán respektuje, znovu neotevírá

1. Boj je událost, ne činnost z užitku. Přeruší jakoukoli činnost nebo
   stav včetně Rest a Escape (sekce 4 zadání, INT.33, RULE.M06.CombatInterrupts).
2. Cílový bojový systém R-2026-12-05-15: boj v kolech asi 1 až 2 sekundy,
   iniciativa, útok, obrana a zranění podle logiky DrD, zvěř stejnými
   pravidly, lov je boj, laň se může bránit nebo utéct, hranice útěku
   existuje. Mimo dohled hráče zjednodušené statistické vyhodnocení,
   tahový režim později. První entity lov dostižení rovná se smrt, kola
   boje v samostatném kroku simulace. M16 magie odloženo.
3. Výpad lovu vede rovnou do boje (TR.Hunt.41, Jan 2026-12-10) a boj má
   vlastní události (TR.Hunt.42). Výsledky lovu ve v1: kořist zabita,
   nebo kořist uteče živá.
4. Samotné zranění útěk nespouští. Nejdřív přežít nebo vyhrát, pak
   léčit. Zranění zvedne Péči o tělo až přes M12 a závažnost.
5. Útěk L1 spouští jen Detected a hrozba mimo whitelist, bezpečná
   vzdálenost se porovnává s dosahem zraku. Útěk ruší odložený záměr
   (OPEN.14 varianta B). Přerušení bojem odložený záměr ukládá
   (RULE.M06.DeferredIntent).
6. Krmení po úlovku, hlad klesá krmením, krmení je přerušitelné,
   mrtvola přetrvává jako zdroj a jiný vlk ji může převzít bez
   výlučnosti (R5-07). Spory o mrtvolu jsou boj, ne zábor.
7. Samotářský vlk ve v1, více nezávislých vlků dovoleno, sociální osa
   později (OPEN.01). Boj je proto souboj dvojice, ne smečky.
8. Determinismus hashem celého logu, nulové alokace v ustáleném tiku
   včetně logu, tik 1000 entit pod 2,5 ms, Mermaid přes generátor,
   anglické názvy typů, zásady API, žádné mrtvé klíče, stávající testy
   a goldeny beze změny bez nahlášení.
9. Složitější model nejdřív, zjednodušení přes konfiguraci a presety.
   Organismus je obecný model, konkrétní tvor je konfigurace.

### 3.2 Co rozhodnuto není

OPEN.07 obnova činnosti po boji, OPEN.31 situační bonusy, OPEN.32
hranice útěku, OPEN.33 stupnice závažnosti zranění, OPEN.34 doba léčení,
vzorce životů, délka kola v ticích, osud lovce po prohraném boji a
rozsah obecného Fight proti boji o kořist. Vše předkládá sekce 14 jako
R6 návrhy s doporučením, aby Jan rozhodl před implementací 6B.

## 4. Cíl a rozsah

### 4.1 Cíl řezu

Po řezu 6 platí: výpad a dostižení v lovu nezabíjejí samy, vedou do boje
v kolech, ve kterém se kořist brání a může utéct živá, lovec může být
zraněn, utéct nebo zemřít a mrtvola vzniká až smrtí kořisti. Boj mimo
lov, například napadení u mrtvoly nebo spící oběti, přeruší běžící
činnost včetně Feed, Rest a Escape, po boji M06 rozhodne znovu a
odložený záměr se vrátí jako kandidát. Tím je dráha M06 uzavřená a
další práce je kalibrace a integrace, ne nový mechanismus rozhodování.

### 4.2 V rozsahu

- Modul M11 `boj`: data druhu `SpeciesCombat`, přirozená zbraň a zbroj
  jako konfigurace, snapshot čísel souboje z atributů a únavy,
  deterministické hody k6, vyhodnocení útoku a kola, zranitelnost podle
  kódu útoku, stav souboje a protivníka, události začátku, zásahu a
  konce boje jako záznamy logu a návratové hodnoty, ne jako sběrnice.
- Modul M12 `zdravi` v rozsahu v1 partial: maximální a aktuální životy,
  `ApplyDamage`, smrt a příčina smrti, čtení stavu pro rozhodování a
  práh útěku. Bez bolesti, krvácení, nemocí a léčení.
- M06: přerušení bojem z jakékoli činnosti, vstup do WF.Fight, držení
  boje proti kadenci, L3 i Detected, útěk z boje přes L1 po skončení
  nebo vzdání boje, obnova odloženého záměru, důvody ukončení a log.
- Lov: ST.Hunt.boj jako skutečný boj v kolech, TR.Hunt.46 kořist uteče
  živá do pauzy, smrt kořisti do uloveni a mrtvoly, zranění a smrt
  lovce, pauza po neúspěchu podle R6-10.
- Krmení: přerušení Feed bojem, převzetí mrtvoly vítězem přes stávající
  L3 výběr Feed, návrat poraženého po boji podle skóre, žádná výlučnost.
- Smrt organismu: mrtvý tvor nedělá nic, jeho běžící záměr končí,
  cíle ostatních na něj se ztrácejí přes TargetLost, mrtvola vzniká
  přes zápisovou službu světa i mimo lov podle R6-11.
- Diagram WF.Fight a TR.Hunt.46 v katalogu, generátoru, grafech a
  kontrole shody včetně negativního testu. Dokumentace M06, M11, M12,
  X8, X11 a X12 srovnaná se stavem po řezu, DEV záznamy od DEV.167.
- Scénáře SCN.13 až SCN.16, jednotkové testy, determinismus, alokace
  a tik 1000 entit s krokem boje.

### 4.3 Mimo rozsah

- Kalibrace úspěšnosti lovu a parametrů boje, jen pracovní hodnoty a
  měření pro kalibraci po řezu.
- Integrace do Godotu, serveru a produkčního světa. Svět dál zastupuje
  testovací stub a rig, smlouvy se navrhují tak, aby je produkční svět
  mohl implementovat beze změny organismu.
- Smečkový a skupinový boj, sociální osa, pomoc spojence, boj více
  proti jednomu. V1 je dvojice, data a stav protivníka jsou ale navržené
  tak, aby rozšíření na více protivníků nebylo přepsání modulu.
- Magie M16, zbraně a zbroj jako předměty inventáře M17, výroba a
  opravy. Zbraň a zbroj jsou v řezu 6 data konfigurace a druhu.
- Péče o tělo jako potřeba, léčení, bolest, krvácení, nemoci, fáze
  života a úrovně. Patří do řezu zdraví spolu s R5-53.
- Zjednodušené statistické vyhodnocení mimo dohled hráče a tahový režim.
  Kontrakt kola se navrhne tak, aby statistický režim mohl sdílet vstupy
  a výstupy, vzorec se nezavádí.
- Učení, paměť, hledání zdrojů a výměna informací. Odklady z řezu 5
  trvají.

## 5. Návrh modelu boje

### 5.1 Kdo s kým a jak boj vzniká

Boj je vždy dvojice: útočník a obránce, každý s vlastním modulem `boj`
a `zdravi`. Zdroj boje nese `CombatSource`: `HuntLunge` výpad nebo
dostižení v lovu, `Attacked` napadení zvenku, `CarcassDispute` spor
o mrtvolu jako zvláštní případ napadení u zdroje, `WorldEvent` událost
světa. Zdroj je datum pro log, situační bonus a návrat do workflow,
ne samostatná pravidla pro každý zdroj.

Boj vzniká třemi cestami, všechny přes stejný vstup M06:

1. Lovec v kroku ST.Hunt.vypad nebo ST.Hunt.dostizeni dosáhne kořisti.
   Provádění lovu místo okamžitého úlovku zahájí boj a WF.Hunt čeká
   v kroku ST.Hunt.boj na výsledek.
2. Vnější útočník napadne tvora v jakékoli činnosti. Orchestrace světa
   nebo rig zavolá zahájení boje na obou organismech, M06 obránce
   přeruší běžící činnost a vstoupí do WF.Fight, M06 útočníka stejně,
   pokud už nebojuje v lovu.
3. Spor o mrtvolu: druhý vlk napadne krmícího se vlka. Mechanismus je
   stejný jako napadení, rozdíl je jen zdroj a to, že po boji vítěz
   najde mrtvolu jako kandidáta Feed přes L3. Žádný zábor mrtvoly
   nevzniká, R5-07 trvá.

Podmínky zahájení: oba žijí, nejsou už v boji s jiným protivníkem,
vzdálenost je v dosahu útoku podle konfigurace a útočník má přirozenou
zbraň nebo zbraň z konfigurace. Nesplnění není tiché selhání, zahájení
vrací důvod odmítnutí a log ho nese. Druh bez modulu `boj` bojovat
nemůže, napadení na něj je chyba složení, ne běhu, viz validace 7.3.

### 5.2 Orchestrace dvojice a vlastnictví stavu

Každý organismus vlastní svůj stav boje a zdraví. Kolo boje ale potřebuje
oba snapshoty a oba zásahy, takže ho nemůže vyhodnotit jeden modul bez
druhého. Návrh podle vzoru zápisové služby světa z řezu 5:

- Čistá funkce vyhodnocení kola v M11 bere snapshoty obou, konfiguraci
  kola, semeno a situační bonusy a vrací výsledek kola bez vedlejších
  účinků. Je deterministická, bez alokací a testovatelná sama.
- Modul `boj` každého tvora drží stav, protivníka, číslo kola a čas
  dalšího kola. Krok provádění WF.Fight nebo ST.Hunt.boj v tiku kola
  zavolá vyhodnocení přes kontrakt dvojice a uplatní zásah na vlastním
  modulu `zdravi`. Zásah na protivníka uplatní protivníkův vlastní krok
  ze stejného výsledku kola, takže nikdo nezapisuje do cizího stavu.
- Aby oba kroky viděly stejné kolo, výsledek kola se počítá ze semene
  odvozeného z tiku, čísla kola a id obou tvorů seřazených podle id.
  Pořadí kroků v tiku pak výsledek nemění, jen pořadí zápisů v logu,
  které rig a budoucí svět drží pevné jako u lovu: obránce před
  útočníkem, nebo podle id, rozhodne se v 6B a zapíše do scénářů.
- Alternativa zamítnutá v R6-03: svět jako rozhodčí boje za službou
  `IWorldCombatAccess`. Byla by to druhá zápisová služba a boj by se
  nedal testovat bez světa, přitom vzorce patří organismu, ne světu.

### 5.3 Průběh kola a konec boje

Kolo trvá `CombatRoundTicks` tiků, PRACOVNÍ 10. Mezi koly tvor stojí
v boji, pohyb řídí boj, ne běžící činnost, únava roste sazbou boje
podle sekce 6.3. V tiku kola:

1. Iniciativa obou: základ z bonusu Obratnosti po únavě plus hod k6.
   Vyšší začíná, remíza podle Obratnosti, pak Síly, pak id, aby pořadí
   bylo deterministické i bez náhody navíc.
2. Útok prvního: hod útoku proti hodu obrany druhého, potenciální
   zranění podle vzorců sekce 5.5, zranitelnost podle kódu útoku,
   situační bonus jen v prvním kole podle R6-09.
3. Pokud druhý žije a neutekl, útok druhého stejně.
4. Vyhodnocení konce: smrt jednoho, útěk jednoho podle prahu R6-07,
   vzdání útočníka po limitu kol bez zásahu podle konfigurace, nebo
   další kolo. Samotné zranění boj neukončuje ani útěk nespouští.

Konec boje nese `CombatOutcome`: `OpponentKilled`, `OpponentFled`,
`SelfFled`, `SelfKilled`, `Disengaged` bez rozhodnutí. M06 podle něj
pokračuje: lov do uloveni, pauzy nebo útěku, obecný boj zpět do
rozhodování, krmení přes nový výběr L3.

### 5.4 Zranění, smrt a útěk z boje

Zranění odečítá jen modul `zdravi` přes `ApplyDamage`. Životy neklesnou
pod nulu, nula znamená smrt a příčinu smrti `Injury`. Mrtvý tvor má
příznak smrti v modulu zdraví, M06 a činnosti ho čtou a nic dalšího
neprovádějí. Zranění bez smrti v řezu 6 jen sníží životy, zvedne Safety
podle konfigurace a zapíše se do logu. Péče o tělo a léčení přijdou
s řezem zdraví, data o zásahu ale log nese už teď, aby šla zpětně číst.

Útěk z boje není L1 během kola. Mezi koly M06 vyhodnotí práh útěku
z konfigurace druhu a stavu životů, případně Safety. Když práh padne,
tvor boj vzdá, protivník dostane výsledek `OpponentFled` a utíkající
vstoupí do WF.Escape vrstvou L1, protože hrozba je vnímaná a blízko.
Bezpečná vzdálenost a dosah zraku platí jako dnes. Kořist, která
z boje uteče, se vrací do stíhání nebo pauzy podle R6-10, ne rovnou
do bezpečí.

### 5.5 Vzorce čísel souboje (NÁVRH k potvrzení R6-06)

Přepis RULE.M11 do jednoznačné podoby, hodnoty PRACOVNÍ:

- Útočné číslo = útočné číslo zbraně + bonus průměru Síly a Obratnosti
  zaokrouhleného nahoru, minus větší z postihů únavy Síly a Obratnosti,
  plus genetický bonus útoku z konfigurace druhu, výchozí 0.
- Útočnost = útočnost zbraně + bonus Síly, minus postih únavy Síly,
  plus genetický bonus útoku.
- Obranné číslo = bonus Obratnosti, minus postih únavy Obratnosti,
  plus obranné číslo zbraně, plus genetický bonus obrany.
- Základ iniciativy = bonus Obratnosti, minus postih únavy Obratnosti.
- Hod útoku = útočné číslo + k6, hod obrany = obranné číslo + k6,
  hod iniciativy = základ iniciativy + k6.
- Potenciální zranění = hod útoku minus hod obrany plus útočnost
  minus dvojnásobek kvality zbroje. Záporné nebo nulové znamená bez
  zranění, ne léčení.
- Výsledné zranění = strop potenciálního zranění krát násobič
  zranitelnosti pro kód útoku. Chybí-li kód v profilu druhu, zranění
  je 0. Chybí-li násobič, je 1. Kódy A až P a presety zvíře a humanoid
  podle M11 S6, přirozená zbraň zvířete nese kód B, G nebo H podle
  konfigurace druhu.
- Postih únavy se odvozuje ze stupně únavy M03 tabulkou v konfiguraci
  boje, PRACOVNÍ: Rested 0, Tired 1, Exhausted 2, FullyExhausted 3,
  Collapsed bojovat nemůže. Dnes kód postihy únavy pro atributy
  nevystavuje, tabulka proto patří do konfigurace boje, ne do M03.

Příklad z M11 S9 jako kontrola: útočné číslo 5, útočnost 2, obranné
číslo 3, zbroj 0, hody 4 a 2 dávají zranění 6. Plán ho přebírá jako
jednotkový test, aby vzorec byl ověřený proti specifikaci.

### 5.6 Determinismus hodů

Hod k6 je čistá funkce semene a proudu. Semeno kola se skládá z tiku
kola, čísla kola a stabilního hashe id obou tvorů. Stabilní hash je
FNV-1a nad UTF-8 id, nikdy `string.GetHashCode`, který je mezi běhy
náhodný. Proudy podle PAR.M11: útok 1, obrana 2, iniciativa 3, a uvnitř
kola se proud rozliší i stranou podle pořadí id, aby oba hody útoku
nebyly stejné. Stejné vstupy dají stejné kolo na obou organismech i při
obnově ze stavu, což testuje hash celého logu scénářů.

## 6. Dopady na rozhodování, katalog a činnosti

### 6.1 Přerušení a držení boje

CombatStarted přestane být jen přepočet. Nové chování `NotifyEvent`:

- Běžící záměr se přeruší s důvodem `CombatStarted`, uloží se jako
  odložený včetně cíle a skóre, stejně jako při L2. Výjimka: běžící
  Hunt ve kroku boje se nepřerušuje, boj je jeho součástí, a běžící
  Fight se nepřerušuje druhým bojem, ten se odmítne podle 5.1.
- M06 vstoupí do záměru ACT.Fight s cílem protivníka a workflow
  WF.Fight, vrstva záznamu je událostní, ne L3. Kandidáti L3 se během
  boje nesestavují, kadence ani Detected boj neshodí, stejně jako
  držený lov. L2 vynucený Rest boj nepřeruší, kolaps ano, tvor v boji
  ve stupni Collapsed boj vzdá a padne.
- Po skončení boje M06 rozhodne znovu v témže tiku. Odložený záměr
  vstupuje jako kandidát Deferred a vyhraje, jen když je pořád
  přípustný a skóre stačí. Obnova od přerušeného kroku se nezavádí,
  viz R6-08. Feed se tak vrátí k mrtvole přes L3, když mrtvola
  existuje a hlad trvá, což pokrývá přerušení i převzetí.
- Smrt tvora ruší běžící i odložený záměr bez obnovy. Smrt protivníka
  ukončí boj výsledkem, ne TargetLost.

### 6.2 Katalog a workflow

ACT.Fight v katalogu zůstává, náklady 0,3 a 0,5 jsou PRACOVNÍ a
v řezu 6 se nemění, protože Fight nevzniká z utility. Do tabulky
přechodů přibudou TR.Fight.01 až 04 podle X8 a TR.Hunt.46 podle
DEV.132. WF.Fight kroky Start, React, Evaluate, Combat a Done se
provádějí jako řetěz v tiku zahájení až do kroku Combat, kola běží
v kroku Combat, konec jde přes Done zpět do M06. Tiché smyčky kol se
nelogují jako přechody, každé kolo má vlastní záznam boje v logu,
jinak by log rostl o přechod každých 10 tiků bez nové informace,
stejný důvod jako DEV.136 u lovu.

Graf vlka se rozšíří o TR.Hunt.46 a uzel boje s výsledky, graf jelena
o WF.Fight, protože jelen se brání a utíká. Generátor a kontrola shody
se rozšíří o oba grafy a negativní mutaci TR.Fight a TR.Hunt.46.
Generované `.mmd` se ručně neupravují.

### 6.3 Únava, Safety a potřeby

Boj přidá `ActivityKind.Combat` na konec výčtu, číselné hodnoty
ostatních se nemění, sazba PRACOVNÍ jako Sprint 60 bodů za herní
hodinu, protože boj je krátký a intenzivní. Provádění boje hlásí
činnost každé kolo, ne každý tik, aby se nezměnily hashe scénářů bez
boje. Zásah zvedne Safety obránce podle konfigurace, PRACOVNÍ o
zranění krát koeficient, strop 100. Safety pak ovlivní L1 po boji a
skóre Escape, samotný zásah útěk nespouští. Hlad, žízeň a žaludek se
bojem nemění, trávení běží dál podle času.

### 6.4 Lov a mrtvola po boji

- Kořist zemře v boji: WF.Hunt jde boj_vysl, uloveni, ulovek jako dnes,
  mrtvola vzniká ohlášením usmrcení, hlad klesá až krmením. Rozdíl
  proti dnešku je jen cesta: smrt nastane z životů, ne dostižením.
- Kořist uteče z boje živá: TR.Hunt.46 do pauzy, důvod ukončení
  `PreyEscapedCombat` jako nová hodnota `CompletionReason` na konec
  výčtu, pauza lovu podle R6-10. Kořist je zraněná a její životy
  zůstávají snížené pro další lov.
- Lovec uteče nebo je zraněn a vzdá: pauza a důvod
  `HuntGivenUpCombat`, lovec pak řeší Escape a Safety, ne okamžitý
  nový lov.
- Lovec zemře: záměr končí smrtí, mrtvola lovce vzniká podle R6-11,
  kořist pokračuje vlastním rozhodováním.
- Bez modulu boje nebo zdraví se prováděný Hunt nesestaví, validace
  podle 7.3. Dnešní chování dostižení rovná se smrt se vědomě ruší a
  testy SCN.08 a SCN.09 se přepíšou na boj, viz sekce 10.3. Hashe se
  změní a plán je vyjmenuje, nezmění se tiše.

## 7. Kontrakty a nová API (návrh signatur podle doporučení R6)

Signatury jsou NÁVRH v duchu ZASADY_API: rozhraní modulů dědí
z `IOrganismModule`, nové veřejné členy patří do rozhraní, ne na
konkrétní třídu, konfigurace je data, hot-path bez alokací, žádné
`IEnumerable` v kroku kola. Nové názvy typů anglicky, id modulů `boj`
a `zdravi` jsou data ze specifikace.

### 7.1 Modul boj (M11)

Nové typy v `cs/Willage.Organism/Combat/`:

- `SpeciesCombat` data druhu: přirozená zbraň, výchozí zbroj, profil
  zranitelnosti, genetické bonusy, bojovnost a práh útěku. Neměnný
  sdílený objekt jako ostatní `Species*`.
- `CombatWeapon` hodnotový typ: id, útočné číslo, útočnost, obranné
  číslo, kód útoku a příznak Plus. Přirozená zbraň je jen pojmenovaný
  preset téhož typu, ne zvláštní cesta.
- `ICombat` rozhraní modulu: stav, protivník, číslo kola, snapshot,
  zahájení, vzdání a vyhodnocení kola přes kontrakt dvojice.
- `CombatModule` konkrétní modul, id `boj`, povinná závislost
  `atributy`, volitelné `potreby` pro postih únavy a `zdravi` pro
  čtení životů vlastního tvora. Závislost na M06 nevzniká, řízení má
  provádění činností, takže cyklus nehrozí.
- `CombatState` výčet Idle, Engaged, Withdrawn podle KEY.boj.combat_state.
- `CombatSource` a `CombatOutcome` výčty podle sekce 5.
- `CombatSnapshot` a `CombatRoundResult` hodnotové typy bez alokací,
  výsledek kola nese iniciativu, oba útoky, zranění a výsledek konce.
- `CombatConfiguration` parametry: délka kola v ticích, situační bonusy,
  postihy únavy, limit kol bez zásahu, sazba Safety ze zásahu.

Klíče stavu podle M11 S2, všechny živé, žádný mrtvý: `combat_weapon`,
`combat_armor_quality`, `combat_state`, `combat_round`,
`combat_opponent_id`. Klíč `combat_situational_modifier` má štítek
později a v řezu 6 se nezavádí, bonus je vstup kola, ne uložený stav.
Export a import stavu boje včetně čísla kola a protivníka, obnova
uprostřed boje dá stejné další kolo jako bez obnovy.

### 7.2 Modul zdravi (M12 v1 partial)

Nové typy v `cs/Willage.Organism/Health/`:

- `SpeciesHealth` data druhu: vzorec životů, úroveň nebo hmotnostní
  koeficient, práh útěku jako podíl životů.
- `IHealth` rozhraní modulu: aktuální a maximální životy, podíl životů,
  příznak smrti, příčina smrti, `ApplyDamage` a `Die`.
- `HealthModule` konkrétní modul, id `zdravi`, povinná závislost
  `identita`, volitelná `anatomie` pro hmotnost. Klíče podle M12 S2
  v rozsahu v1: `hit_points_max`, `hit_points_current`, `death_cause`.
  Klíče úrovně, fáze života, zranění, bolesti, krvácení a nemoci mají
  štítek později a nezavádějí se, aby nevznikly mrtvé klíče.
- `DeathCause` výčet podle M12: None, Hunger, Thirst, Injury, Disease,
  OldAge. V řezu 6 se používá Injury, ostatní jsou data pro řez zdraví.

Jeden modul místo dvou podle R6-03 je ODCHYLKA proti M12 S2, kde
životy vlastní `uroven_vitalita`. Zápis DEV a poznámka v M12, rozdělení
až s úrovněmi a fázemi života.

### 7.3 Validace složení a konfigurace

Podle vzoru R5-12 chyba při konstrukci, ne za běhu:

- Prováděný Hunt vyžaduje modul `boj` a `zdravi` lovce a zápisovou
  službu mrtvoly jako dnes. Bez boje by lov znovu zabíjel dostižením.
- Prováděný Fight vyžaduje `boj` a `zdravi`. Rozhodování bez provádění
  Fight v konfiguraci mít může, kandidát se nesestavuje z utility.
- Druh s modulem `boj` bez `SpeciesCombat` nebo s neplatným kódem
  útoku se nesestaví. Druh s `zdravi` bez kladných životů se nesestaví.
- Parametry boje se validují vždy, i když se boj neprovádí, stejně
  jako parametry lovu v řezu 4: délka kola kladná, bonusy v rozsahu
  0 až 6, práh útěku 0 až 1, postihy únavy nezáporné a neklesající
  se stupněm únavy.

### 7.4 Povrch API

Odhad nových veřejných typů: M11 asi 9, M12 asi 5, rozšíření výčtů
`CompletionReason` a `ActivityKind` bez nových typů, `ModuleIds` dva
nové členy. Povrch roste ze 120 asi na 134 typů. Každý nový typ musí
projít ZASADY_API sekce 1.10 a výčet v dokumentu se aktualizuje
v 6C včetně opravy starého údaje 117 v sekci 10. Žádný nový veřejný
člen na konkrétní třídě mimo rozhraní.

### 7.5 Parametry a pracovní hodnoty

Všechny hodnoty PRACOVNÍ, kalibrace po řezu 6:

| Parametr | Pracovní hodnota | Poznámka |
| --- | --- | --- |
| CombatRoundTicks | 10 tiků | 1 simulacní sekunda, DEV proti PAR.M11 |
| SurpriseBonusSleeping | 3 | OPEN.31, jen první kolo |
| SurpriseBonusBusy | 2 | krmení, pastva, práce |
| SurpriseBonusUndetected | 2 | útočník nebyl vnímán |
| FleeHealthFraction kořist | 0,35 | podíl životů pro útěk z boje |
| FleeHealthFraction dravec | 0,20 | vlk vydrží déle |
| MaxRoundsWithoutHit | 20 kol | pak Disengaged, lov do pauzy |
| CombatFatigueRate | 60 bodů za herní hodinu | jako Sprint |
| SafetyPerDamage | 2 body Safety za zranění | strop 100 |
| Životy zvířete | hmotnost kg krát 1, nejméně 5 | laň 120, vlk 30, zajíc 5 |
| Životy humanoida | 10 plus bonus Odolnosti krát 2 plus úroveň krát 3 | člověk asi 13, skřet asi 9 |

Životy jsou nejcitlivější pracovní hodnota. Při zranění z příkladu M11
6 na kolo by laň se 120 životy vydržela desítky kol, což je špatně.
Proto R6-04 předkládá i variantu životů podle hmotnosti s menším
koeficientem a variantu pevných životů druhu v datech. Bez rozhodnutí
Jana se implementuje doporučená varianta a scénáře ji změří: cílem je
boj lovce a kořisti v řádu 3 až 10 kol, ne přesné číslo.

## 8. Výslovně odloženo

- Statistické vyhodnocení mimo dohled, tahový režim, magie, inventář
  zbraní a zbroje, skupinový boj, pomoc spojence a sociální spory
  nad rámec dvojice.
- Péče o tělo, léčení, bolest, krvácení, nemoci, fáze života, úrovně
  a rozdělení M12 na dva moduly. Řez zdraví včetně R5-53.
- Situační bonusy prostředí, výšková výhoda, obklíčení a morálka z M10.
  Kontrakt bonusu existuje, hodnoty prostředí jsou 0.
- Zranění po částech těla a cílené útoky. Kód útoku a zranitelnost
  stačí pro v1, část těla se v logu nese jako prázdná hodnota.
- Kalibrace, integrace do Godotu a serveru, produkční svět, fasáda
  pro jednoduchou simulaci a přejmenování `IPotreby` a `IVyziva`.
- Hledání zdrojů, paměť míst a výměna informací podle DEV.150.

## 9. Rozdělení a pořadí commitů

Jedna větev `m06-rez-6`, fáze 6A, průběžný audit, 6B, 6C a závěrečný
audit. Důvod fázování: řez zavádí dva nové moduly a mění výsledek lovu,
který drží scénáře SCN.08 a SCN.09. Jádro boje musí být ověřené samo,
než se na něj naváže přerušení a lov, jinak se chyby vzorců a chyby
integrace hledají najednou. Každá fáze samostatně zelená včetně
kontroly shody diagramů.

### 9.1 Fáze 6A: jádro boje a zdraví

1. Data druhu a konfigurace boje a zdraví, validace, presety přirozených
   zbraní a zranitelnosti, referenční druhy doplněné o boj a zdraví.
2. Deterministické hody, snapshot a čisté vyhodnocení útoku a kola,
   jednotkové testy vzorců včetně příkladu M11 S9.
3. Modul `zdravi`: životy, ApplyDamage, smrt, klíče, export a import.
4. Modul `boj`: stav, zahájení a vzdání, kola přes kontrakt dvojice,
   klíče, export a import, alokace kroku kola 0 B.
5. Dokumentace M11 a M12 podle skutečného kódu, PAR řádky a DEV zápisy
   jádra. Průběžný audit po 6A jako skutečná brána před integrací.

### 9.2 Fáze 6B: integrace do M06, lovu a krmení

1. Přerušení bojem v rozhodování, odložený záměr, držení boje,
   důvody ukončení a log, testy přerušení Rest, Escape a Feed.
2. Provádění WF.Fight a TR.Fight.01 až 04 v katalogu, únava boje,
   Safety ze zásahu, útěk z boje do L1 Escape.
3. Lov přes boj: ST.Hunt.boj v kolech, TR.Hunt.46, důvody
   `PreyEscapedCombat` a `HuntGivenUpCombat`, pauza, smrt lovce
   a kořisti, přepis SCN.08 a SCN.09 na boj s vyjmenovanými hashi.
4. Smrt organismu a mrtvola mimo lov, TargetLost na mrtvého,
   spor o mrtvolu a převzetí vítězem.
5. Validace složení pro Hunt a Fight, úprava rigů, které lov provádějí
   bez boje, seznam dotčených testů podle sekce 10.3.

### 9.3 Fáze 6C: scénáře, diagramy a dokumentace

1. Scénáře SCN.13 až SCN.16 podle sekce 10.2, determinismus hashem
   celého logu, tik 1000 entit s krokem boje.
2. Grafy jelena a vlka rozšířené o WF.Fight a TR.Hunt.46, generátor,
   kontrola shody a negativní mutace.
3. Srovnání specifikace: M06 S11 štítky v1, M11 a M12 podle kódu,
   X8, X11 uzavření OPEN.07, OPEN.31 a OPEN.32 podle rozhodnutí,
   X12 DEV od DEV.167, ZASADY_API povrch a oprava počtu typů.
4. Sekce stavu po auditu v tomto plánu a verdikt uzavření dráhy M06.

### 9.4 Pravidla práce na větvi

Malé commity po logických celcích, zprávy česky bez diakritiky, kód
čistě ze specifikace, MiniMax jen jako tvarová reference. Žádné mrtvé
klíče, žádné nové české názvy typů, Mermaid jen přes generátor,
stávající testy a goldeny se mění jen vyjmenovaně v sekci 10.3 a po
schválení plánu. Po každé fázi plné testy, kontrola shody a vlastní
audit podle checklistu. Merge do main jen se souhlasem Jana po auditu.

## 10. Testy a kritéria

### 10.1 Jednotkové testy 6A a 6B

- Vzorce: snapshot pro referenční druhy, příklad M11 S9 se zraněním 6,
  zranitelnost bez kódu dá 0, násobič pod 1 a nad 1, zbroj, postihy
  únavy, iniciativa a remízy.
- Hody: stejné semeno dá stejné kolo, jiný proud dá jiný hod, obnova
  ze stavu uprostřed boje dá stejné další kolo, hash id je stabilní.
- Zdraví: ApplyDamage odečte, pod nulu nejde, smrt a příčina, mrtvému
  další zranění odmítne, export a import životů.
- Boj: zahájení odmítne mrtvého, už bojujícího a cíl mimo dosah,
  vzdání, limit kol bez zásahu, situační bonus jen první kolo.
- Přerušení: CombatStarted přeruší Rest, Escape, Feed a Eat, odložený
  záměr se uloží, držený boj kadence ani Detected neshodí, L2 boj
  nepřeruší, kolaps ano, po boji odložený kandidát vyhraje i prohraje
  podle skóre a přípustnosti.
- Lov: kořist zemře v boji a mrtvola vznikne, kořist uteče živá přes
  TR.Hunt.46 do pauzy, lovec uteče, lovec zemře, zraněná kořist má
  snížené životy v dalším lovu.
- Validace složení: Hunt bez boje, Fight bez zdraví, neplatné parametry
  a kódy útoku selžou při konstrukci.
- Alokace kroku kola a kroku WF.Fight 0 B se sinkem i bez, ověřeno
  měřením ustáleného kroku jako u lovu a krmení.

### 10.2 Scénáře 6C

- SCN.13 Boj o kořist: vlk výpadem zahájí boj s laní, laň se brání,
  po poklesu životů pod práh uteče živá, TR.Hunt.46, pauza lovu,
  laň zraněná, vlk bez mrtvoly a hlad neklesl.
- SCN.14 Úlovek bojem: vlk laň v boji zabije, mrtvola vznikne smrtí,
  vlk přejde na Feed a hlad klesá krmením. Navazuje na SCN.08 a SCN.10
  a nahrazuje jejich cestu dostižení rovná se smrt.
- SCN.15 Přerušení krmení a převzetí: vlk A se krmí z mrtvoly, vlk B
  ho napadne, Feed se přeruší a odloží, vítěz se krmí, poražený po boji
  rozhodne znovu a mrtvola se dělí bez výlučnosti.
- SCN.16 Boj z Restu a zranění: spící zvíře napadeno, Rest přerušen,
  situační bonus prvního kola, obránce uteče přes L1 do bezpečné
  vzdálenosti, zranění zůstává, Safety zvýšená, léčení se nespustí.
- Každý scénář: log aserce přechodů a událostí, hash celého logu
  stejný ve dvou bězích, počty kol a zranění jako pracovní hodnoty
  označené v testu.

### 10.3 Dopad na existující testy (OVĚŘENO grepem, úplný seznam ověřit v 6A)

- SCN.08 a SCN.09 a testy lovu řezu 4 počítají s úlovkem dostižením.
  Po 6B kořist v boji může utéct nebo vydržet kola, trajektorie a hashe
  se změní. Rigy se doplní o boj a zdraví a scénáře se přepíšou na
  výsledek boje, ne na oslabené aserce.
- Testy krmení SCN.10 až SCN.12 vznikají mrtvolu přes TryReportKill.
  Cesta přes boj se jich dotkne jen tam, kde scénář loví, přímé vytvoření
  mrtvoly ve stubu zůstává pro testy krmení bez lovu.
- Testy `NotifyEvent` s CombatStarted dnes čekají přepočet. Nově čekají
  přerušení a WF.Fight, záznam události v logu se rozšíří.
- Validace složení zasáhne rigy prováděného Hunt bez modulů boje
  a zdraví. Seznam se v 6A ověří grepem na prováděný Hunt a Fight
  a vyjmenuje v commitu validace.
- Katalog a tabulka přechodů: počty řádků a grafů se změní o TR.Fight
  a TR.Hunt.46, kontrola shody a její self-test se aktualizují.
- Výčty `CompletionReason` a `ActivityKind` rostou na konci, číselné
  hodnoty stávajících se nemění, hashe bez boje zůstávají.

### 10.4 Odhad rozsahu (ODHAD)

Dva nové moduly asi 1200 řádků kódu, integrace M06 asi 600 řádků,
testy a scénáře asi 1200 řádků, dokumentace a diagramy asi 400 řádků.
Srovnatelné s řezem 5 bez modelu hladu. Riziko není objem, ale změna
výsledku lovu a orchestrace dvojice.

### 10.5 Akceptační kritéria (definice hotovosti)

- Všechny fáze zelené: plné testy, kontrola shody diagramů, alokace
  kroku boje 0 B, tik 1000 entit s krokem boje pod 2,5 ms se sinkem
  i bez.
- Scénáře SCN.13 až SCN.16 procházejí s hashem logu ve dvou bězích.
- Žádný mrtvý klíč, žádný nový český název typu, povrch API vyjmenovaný
  v ZASADY_API, DEV záznamy zapsané, štítky v1 srovnané.
- Plán má sekci stavu po auditu a verdikt, co po řezu 6 zbývá do
  kalibrace a integrace. Merge jen po auditu a souhlasu Jana.

## 11. Odchylky proti specifikaci (DEV k zápisu v řezu 6)

Číslování od DEV.167, konečné číslo určí implementace podle stavu X12:

- DEV.167 délka kola v ticích místo herních sekund PAR.M11.
- DEV.168 jeden modul `zdravi` místo `uroven_vitalita` a `zdravi`.
- DEV.169 vzorce životů zvířat a humanoidů jako pracovní hodnoty.
- DEV.170 vzorce čísel souboje jednoznačně přepsané, základ iniciativy
  a postihy únavy jako pracovní tabulka.
- DEV.171 obecný Fight a přerušení v řezu 6 proti M06 S11 později,
  štítky v1 srovnané po řezu.
- DEV.172 obnova po boji přes odloženého kandidáta, ne od kroku,
  uzavření OPEN.07 podle R6-08.
- DEV.173 situační bonusy jako pracovní tabulka, uzavření OPEN.31.
- DEV.174 práh útěku z podílu životů, uzavření OPEN.32 bez M10.
- DEV.175 smrt a mrtvola mimo lov přes zobecněnou službu světa.
- DEV.176 zranění bez Péče o tělo a léčení, jen životy a Safety,
  návaznost na řez zdraví a R5-53.
- Uzavření DEV.132 provedením TR.Hunt.46 bez nového čísla.

## 12. Rizika (checklist auditu plánu)

| Riziko | Kde | Ošetření |
| --- | --- | --- |
| Orchestrace dvojice zapíše do cizího stavu | 5.2 | čisté vyhodnocení kola, každý uplatní zásah na sobě, test pořadí kroků |
| Hody nejsou deterministické mezi běhy | 5.6 | FNV hash id, zákaz GetHashCode, hash logu scénářů |
| Boj trvá desítky kol a blokuje lov i krmení | 5.5, 7.5 | limit kol bez zásahu, práh útěku, měření kol ve scénářích pro kalibraci |
| Životy a zranění nesedí řádově | 7.5, R6-04 | pracovní hodnoty označené, scénáře měří počet kol, kalibrace po řezu |
| Přerušení bojem rozbije držení lovu a odložený záměr | 6.1 | výjimka pro Hunt v boji, testy přerušení všech činností |
| Smrt tvora nechá běžící záměr nebo cíl ostatních | 5.4, 6.4 | smrt ruší záměry, TargetLost na mrtvého, scénář smrti lovce |
| Nové moduly vytvoří cyklus závislostí | 7.1, 7.2 | boj čte atributy, potřeby a zdraví, M06 čte boj a zdraví, žádná hrana zpět |
| Validace složení rozbije rigy lovu | 7.3, 10.3 | seznam grepem v 6A, úprava rigů v jednom commitu |
| Alokace v kroku kola a logu | 5.3, 10.1 | hodnotové typy, záznam kola bez řetězců navíc, měření 0 B |
| Rozsah naroste o léčení a sociální boj | 4.3, 8 | výslovné odklady, fázování a průběžný audit |

## 13. Otevřené body bez nutnosti rozhodnutí před kódem

- O6-01 Přesné pořadí kroků dvojice v tiku a zápisů logu se určí v 6B
  podle rigu a zapíše do scénářů, výsledek kola na něm nezávisí.
- O6-02 Tvar záznamu kola v logu, zda nový typ záznamu, nebo rozšíření
  události, se určí v 6A podle ZASADY_API sekce 5 a dopadu na hashe.
- O6-03 Presety zbraní zvířat podle druhu, zuby, drápy, rohy a kopyta,
  se doplní jako data referenčních druhů, model je obecný.
- O6-04 Statistický režim mimo dohled sdílí vstupy a výstupy kola,
  vzorec až s integrací do světa.

## 14. Návrhy k rozhodnutí Jana R6-01 až R6-14

Každá položka: varianty, doporučení a zdůvodnění. Doporučení není
rozhodnutí, dokud ho Jan nepotvrdí. Technické věci mimo tuto tabulku
rozhoduje plán.

| ID | Otázka | Varianty | Doporučení |
| --- | --- | --- | --- |
| R6-01 | Jak řez rozdělit | A jedna fáze a audit na konci; B fáze 6A jádro, průběžný audit, 6B integrace, 6C scénáře; C samostatné větve M11, M12 a M06 | **B**: dva nové moduly a změna výsledku lovu najednou je moc na jeden audit, samostatné větve by nechaly main s bojem bez přerušení |
| R6-02 | Rozsah boje ve v1 | A jen boj o kořist uvnitř WF.Hunt podle M06 S11; B obecný mechanismus přerušení a WF.Fight včetně sporu o mrtvolu a napadení z Restu | **B**: přerušení krmení a převzetí mrtvoly obecný mechanismus potřebuje, A by ho stejně postavilo uvnitř lovu a pak přepisovalo |
| R6-03 | Kdo řídí kola a kolik modulů M12 | A čisté vyhodnocení kola v M11, každý tvor uplatní zásah na sobě, jeden modul `zdravi`; B svět jako rozhodčí za službou, dva moduly M12 podle specifikace | **A**: vzorce patří organismu, boj jde testovat bez světa a úrovně zatím nejsou, rozdělení M12 až s nimi |
| R6-04 | Životy zvířat a humanoidů | A zvíře hmotnost krát 1, humanoid základ plus Odolnost a úroveň; B zvíře hmotnost krát 0,3, humanoid pevně podle druhu; C životy jako datum druhu bez vzorce | **C s pracovními hodnotami v datech a vzorcem jako presetem**: konfigurace určuje tvora, vzorec z hmotnosti je jen výchozí preset a kalibrace mění data, ne kód |
| R6-05 | Délka kola boje | A 10 tiků, 1 simulacní sekunda; B 20 tiků; C 1 až 2 herní sekundy podle PAR.M11 | **A**: C nejde krokovat, herní sekunda je šestina tiku, A drží boj svižný a měřitelný, DEV zápis |
| R6-06 | Vzorce čísel souboje | A přepis RULE.M11 podle sekce 5.5; B jednodušší model bez zranitelnosti a zbroje; C jiný systém než DrD logika | **A**: cílový systém R-2026-12-05-15 je DrD logika, zjednodušení přes presety, ne vynechání částí modelu |
| R6-07 | Hranice útěku z boje, OPEN.32 | A podíl životů z konfigurace druhu; B práh Safety; C strach z M10; D žádný práh, útěk jen rozhodnutím M06 | **A s Safety jako druhým vstupem**: M10 neexistuje, podíl životů je čitelný a laditelný, D nechává kořist bojovat do smrti |
| R6-08 | Obnova činnosti po boji, OPEN.07 | A odložený záměr jako kandidát L3; B obnova od přerušeného kroku; C zrušit a rozhodnout znovu bez odloženého | **A**: mechanismus existuje z L2, svět se bojem změnil a krok nemusí platit, C ztrácí návrat ke krmení a práci |
| R6-09 | Situační bonusy, OPEN.31 | A pevná tabulka pracovních hodnot; B odvozené z vnímání; C žádné, jen iniciativa útočníka | **A**: čitelná a laditelná, hodnoty sekce 7.5, B je složitější na ladění bez dat |
| R6-10 | Pauza a důvody po boji v lovu | A kořist uteče i lovec vzdá s pauzou lovu; B pauza jen po útěku kořisti; C bez pauzy | **A**: stejná logika jako vzdání honu, zraněný lovec nemá hned lovit znovu, důvody se rozliší v logu |
| R6-11 | Smrt a mrtvola mimo lov | A zobecnit službu světa na ohlášení smrti každého tvora; B mrtvola jen z lovu, ostatní smrt bez mrtvoly; C modul M14 korist už teď | **A**: spor o mrtvolu a smrt lovce mrtvolu potřebují, C je velký krok bez orchestrace světa |
| R6-12 | Spor o mrtvolu | A napadení a boj dvojice, vítěz se krmí přes L3; B výlučnost mrtvoly; C silnější hlad vyhraje bez boje | **A**: navazuje na R5-07 bez výlučnosti a dává převzetí mechanismus, B a C zavádějí sociální pravidla mimo v1 |
| R6-13 | Zranění a Péče o tělo v řezu 6 | A jen životy, Safety a log, léčení v řezu zdraví; B rovnou potřeba Péče o tělo a Groom; C zranění bez vlivu na chování | **A**: B je další řez sám o sobě, C ztrácí důsledek zranění pro útěk a další lov |
| R6-14 | Únava z boje | A nový ActivityKind.Combat se sazbou jako Sprint; B stávající HeavyWork; C bez únavy z boje | **A**: boj je měřitelně jiná zátěž a sazba se ladí v datech, B by slila práci a boj do jedné sazby |

## 15. Co po řezu 6 zbývá

Po řezu 6 je dráha M06 uzavřená a v1 rozhodování a činností kompletní
v rozsahu štítků po srovnání v 6C. Zbývá, v doporučeném pořadí:

1. Kalibrace: úspěšnost lovu, počet kol boje, životy a zranění, hlad
   a rezerva, parametry útěku. Měření ze scénářů a rigů, ne odhady.
2. Integrace do Godotu a serveru: produkční svět, orchestrace tvorů,
   viditelné chování ve světě a výkon ve velkém počtu entit.
3. Řez zdraví: Péče o tělo, léčení, bolest, postihy hladovění a smrt
   hladem podle R5-53, fáze života a úrovně, rozdělení M12.
4. Paměť, hledání zdrojů a sociální osa: hledání potravy a vody bez
   vševědoucího dotazu, skupina a smečka, spory nad rámec dvojice.
5. Fasáda API a presety pro jednoduchou simulaci, rozhodnutí
   o přejmenování `IPotreby` a `IVyziva`, příklad od nuly do běžícího
   vlka, pokud se model bude nabízet ven.
6. Konsolidační průchod výjimek a skrytých vazeb z řezů 1 až 6, než
   přibude další modul.

## 16. Stav po auditu

Vyplní se po průběžném auditu 6A a závěrečném auditu 6C. Do té doby
je plán návrh k rozhodnutí Jana podle sekce 14.
