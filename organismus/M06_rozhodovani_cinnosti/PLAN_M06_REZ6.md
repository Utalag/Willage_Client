# Plán řezu 6 M06: boj jako zástupná akce a přerušení činností

Stav: NÁVRH ke schválení Janem, **revize po auditu plánu A6, po druhém review
B6 a po rozhodnutích Jana 2026-12-14** (R6P-01 až R6P-14 rozhodnuto,
sekce 11.1; otevřené otázky rozhodnutí Jana už nejsou).
**Start fáze 6A už neblokuje žádné otevřené rozhodnutí Jana**; zbývá jen
schválení plánu Janem a nezávislý audit této revize. Návrhy plánu, které
Jan zatím nepotvrdil, jsou v sekci 11.2. Boj provedeme jako zástupnou
akci, zástupné akce dobře označit a definovat, který bod má danou část
nahradit. Větev `m06-rez-6` z `main` `26492a7` (úklid repa sloučen). Řezy 1 až 5
jsou v `main`, řez 5 krmení a mrtvola jako `f5a0167`. Původní verze tohoto
plánu (plný boj s moduly M11 a M12, R6-01 až R6-14) je nahrazena touto
zástupnou verzí a zůstává v historii větve jako podklad pro budoucí řez
boje a zdraví. Značení jako v plánu řezu 5: ROZHODNUTO (Jan), OVĚŘENO
(čtením kódu nebo spuštěním), PRACOVNÍ (hodnota k ladění, ne rozhodnutí),
NÁVRH, ODCHYLKA (DEV k zápisu), ZÁSTUPNÉ (část, kterou nahradí bod
z tabulky sekce 5). Nálezy auditu A6-01 až A6-16 a místa oprav jsou
v sekci 15.

## 0. Shrnutí pro Jana

Řez 6 je poslední řez dráhy M06, ale boj v něm není skutečný. Cíl řezu je
jediná kontrola: boj jako událost přeruší běžící činnost a systém se po
něm správně vrátí. Skutečný boj, kola, vzorce, zdraví a zranění přijdou až
s moduly M11 a M12 v samostatném řezu boje a zdraví. Do té doby drží místo
v modelu zástupná akce, jasně označená slovem Placeholder, komentářem TODO
s odkazem na náhradní bod a DEV záznamem.

Co řez 6 přidá: metodu `IDecision.NotifyCombatStarted` (R6P-01 A) s výsledkem
boje jako zástupným parametrem, vstup do ACT.Fight a WF.Fight přerušením
běžícího záměru, držení boje, zástupné provedení boje na 30 tiků (R6P-06),
pět výsledků boje OpponentKilled, OpponentFled, SelfFled, Disengaged
a SelfKilled (R6P-02 A a R6P-14), výsledek boje v lovu včetně TR.Hunt.46 (kořist uteče živá),
převzetí mrtvoly vítězem přes stávající L3 výběr Feed, scénáře s hashem
celého logu porovnaným mezi dvěma běhy, alokaci 0 B a tik 1000 entit.

Podle auditu a rozhodnutí Jana platí tři věci, které původní návrh říkal
jinak:

1. **Odložený slot dostává jen hlavní záměr** (R6P-09 A). Kód dnes Escape,
   Rest a Idle jako odložené neukládá a plán to nemění. Po boji se
   potřebové činnosti Rest a Escape vracejí přes L3, ne přes odložený slot.
2. **Stav boje drží jedno místo, modul rozhodovani** (A6-02). Přibudou nové
   klíče stavu a tvrzení původního plánu „žádné klíče navíc“ neplatí
   (sekce 7.3).
3. **Obnova po boji je restart přes odloženého kandidáta** (R6P-08 A, Jan).
   Je to odchylka od INT.33 („uloží přerušený krok“), zapsaná jako DEV.170.

Jan 2026-12-14 rozhodl i zbylé otázky: **R6P-07 A** (boj drží proti L1 i L2
kromě Collapsed, DEV.174), **R6P-10 B** (boj hlásí `ActivityKind.Walk`,
DEV.175), **R6P-11 A** (nový `TR.Hunt.81`, DEV.173), **R6P-12 A**
(`NotifyEvent(CombatStarted)` vyhodí výjimku) a **R6P-13 A** (SCN.13 až
SCN.16). Nově **R6P-14**: pátý výsledek `SelfKilled` (organismus v boji
zemřel) je platný stav bez mechaniky, jak k němu dojde. Důsledky smrti jsou
**NÁVRH plánu** (sekce 6.9), ne rozhodnutí Jana. Původní návrhy
R6-01 až R6-14 plného boje jsou v sekci 12 označené jako odložené do řezu
boje a zdraví.

## 1. Kontext a zdroje pravdy

### 1.1 Kde řez 6 stojí v dráze řezů

Dráha M06 podle rozhodnutí Jana z 2026-12-11: 1 kostra
rozhodování, 2 kandidáti a utilita, 3 workflow jelena, 4 lov,
5 krmení a mrtvola, 6 boj a přerušení. Řezy 1 až 5 jsou v `main`
včetně auditů. Rozhodnutí Jana 2026-12-14 mění řez 6 na zástupnou
verzi: přerušení a návrat se ověří teď, skutečný boj až po přidání
potřebných stavů a hodnot. Po zástupném řezu 6 je M06 jako
rozhodovací systém uzavřené, další práce je kalibrace, integrace
do Godotu a serveru a řez boje a zdraví, který zástupné části
nahradí podle sekce 5.

### 1.2 Zdroje pravdy

- Specifikace: `organismus/KONCEPT_ORGANISMU.md` (X5 katalog
  činností, X6 události a přerušení INT.33, X8 workflow WF.Fight
  a WF.Hunt, X11 OPEN.07, X12 DEV do DEV.166),
  `organismus/M06_rozhodovani_cinnosti/` (RULE.M06.CombatInterrupts,
  RULE.M06.DeferredIntent, ACTREF.Fight),
  `organismus/M11_boj/M11_boj.md` a `organismus/M12_vitalita_zdravi/`
  jen jako cíl náhrady, ne jako rozsah řezu,
  `organismus/ROZHODNUTI.md`, `organismus/ZASADY_API.md`.
- Plány řezů 4 a 5 včetně stavu po auditech, zejména DEV.132
  (TR.Hunt.46 do řezu 6) a R5-07 (převzetí mrtvoly bez výlučnosti,
  spory jsou boj).
- Původní verze tohoto plánu v historii větve jako podklad pro řez
  boje a zdraví. Její zjištění o rozporech specifikace platí dál
  a sekce 12 na ně odkazuje.
- Kód po řezu 5 v `cs/Willage.Organism` a testy
  `cs/Willage.Organism.Tests`, diagramy v `organismus/diagramy/`.
- Auditní checklist: skill `audit-pl-n-a-k-du-nad-repem` (skeptický audit plánů, zadání a kódu nad repem; stará cesta `~/workspace/custom-skills/audit-planu-a-kodu/SKILL.md` neexistuje).

### 1.3 Zásada zástupné akce

Zástupná akce drží místo v modelu, ne v kódu navíc. Rozhraní,
která zůstanou i po náhradě (událost `CombatStarted`, přerušení
a odložený záměr, výsledek boje jako hodnota, TR.Hunt.46, důvody
ukončení), se navrhují jako trvalá a bez označení Placeholder.
Vnitřek, který náhrada vymění (průběh zástupného workflow, zdroj
výsledku zvenku, pevná délka), nese označení Placeholder v názvu
typu, komentář TODO s náhradním bodem a DEV záznam. Žádné poloviční
zdraví, žádné parametry boje, které by se předělávaly: zástupná
verze nemá životy, zranění, kola, vzorce ani situační bonusy,
protože nic z toho nemá kde žít, dokud M11 a M12 neexistují.

## 2. Ověřený stav repa (main `26492a7`)

### 2.1 Baseline

- Testy organismu OK 2103, chyb 0 a kontrola shody diagramů OK
  podle původní verze plánu ověřené spuštěním 2026-12-14. Přepis
  plánu kód nemění, baseline se znovu ověří v 6A před změnami.
- Struktura po úklidu: specifikace v `organismus/`, studie v `geo/`,
  společná data v `sdilene/`, kód v `cs/`.

### 2.2 Co pro přerušení bojem už existuje (OVĚŘENO čtením kódu)

- Katalog činností má definici ACT.Fight: bez potřeby, spouštěč
  událost `M11.EV.CombatStarted`, workflow WF.Fight, cíl Entita.
  `StartStepFor` mapuje WF.Fight na ST.Fight.Start. Kandidát Fight
  se ale nesestavuje a provádění WF.Fight neexistuje.
- `DecisionEventKind.CombatStarted`, `RecalculationReason.CombatStarted`
  a `InterruptReason.CombatStarted` existují. `NotifyEvent` při
  CombatStarted zapíše událost do logu a přepočítá, držený lov
  přepočet blokuje, nezasáhne-li L1 ani L2. Vlastní přerušení bojem
  se neprovádí, komentář v kódu ho odkládá do řezu 6 podle INT.33.
  Signatura `NotifyEvent` nese jen druh události, id cíle a důvod
  ukončení, výsledek boje ani protivníka unést neumí. To je hlavní
  nové rozhraní řezu, viz sekce 6.
- WF.Hunt má kroky ST.Hunt.boj a ST.Hunt.boj_vysl. Provádění je
  projde v jediném tiku bez boje: `AdvanceCatch` řetězí boj,
  boj_vysl, uloveni a ulovek a `CompleteHuntCaught` ohlásí usmrcení
  světu přes `IWorldCarcassAccess.TryReportKill`. Kořist dnes umírá
  dostižením a TR.Hunt.46 chybí podle DEV.132, v tabulce přechodů
  katalogu je komentář, že patří řezu 6.
- Odložený záměr existuje: přerušení vrstvou L2 záměr uloží a po
  dokončení se vrací jako kandidát s původem Deferred, přerušení
  L1 ho ruší (OPEN.14 varianta B, ROZHODNUTO).
  RULE.M06.DeferredIntent říká, že přerušení bojem záměr ukládá
  stejně jako L2. Mechanismus návratu tedy existuje, chybí jen
  jeho použití pro boj. **Oprava A6-01 (OVĚŘENO v `DecisionModule.cs`
  kolem řádku 445):** kód ukládá jako odložený jen hlavní záměr, Escape,
  Rest a Idle se neukládají. Původní návrh plánu počítal s uložením i
  těchto činností; plán to nemění (R6P-09 A, sekce 6.4).
- Krmení WF.Feed, mrtvola jako zdroj a převzetí přes L3 existují
  z řezu 5. Přerušení Feed jinou činností a návrat k mrtvole jsou
  otestované scénáři SCN.10 až SCN.12, chybí přerušení právě bojem.
- Moduly M11 `boj` a M12 `zdravi` v kódu neexistují. Potřeba Péče
  o tělo v kódu není. Scénáře SCN.01 až SCN.12 existují, řez 6
  pokračuje SCN.13 a dál.

### 2.3 Co zástupná verze musí přidat

- Přerušení bojem v M06: vstup do WF.Fight z jakékoli činnosti
  včetně Feed, Rest, Escape a Hunt, uložení odloženého záměru (jen hlavní záměr, R6P-09),
  držení boje proti kadenci, L3, L1 a L2 kromě Collapsed (R6P-07 A), návrat po boji přes odloženého
  kandidáta.
- ZÁSTUPNÉ workflow boje: pevný počet tiků, výsledek zvenku,
  žádný výpočet. Označení a náhradní bod podle sekce 5.
- Výsledek boje v lovu: kořist zabita zástupně, kořist uteče živá
  přes TR.Hunt.46, lovec uteče nebo boj vzdá přes TR.Hunt.81 (R6P-11 A).
  Smrt lovce je platný výsledek SelfKilled bez mechaniky (R6P-14),
  důsledky jsou NÁVRH plánu v sekci 6.9.
- Diagram zástupného workflow a TR.Hunt.46 v katalogu, generátoru,
  grafech a kontrole shody včetně negativního testu.

## 3. Rozhodnutí vlastníka

### 3.1 Rozhodnuté Janem: plán respektuje, znovu neotevírá

1. Boj provedeme jako zástupnou akci. Zástupné akce dobře označit
   a definovat, který bod má danou část nahradit (Jan 2026-12-14).
2. Cíl řezu je kontrola, že boj přeruší jiné akce a systém se po
   něm správně vrátí, ne skutečný boj (Jan 2026-12-14).
3. Boj je událost, ne činnost z užitku. Přeruší jakoukoli činnost
   nebo stav včetně Rest a Escape (INT.33,
   RULE.M06.CombatInterrupts). Přerušení bojem odložený záměr
   ukládá (RULE.M06.DeferredIntent) jen u hlavního záměru, Escape, Rest a Idle se
   neukládají (R6P-09 A), útěk L1 ho ruší (OPEN.14 B).
4. Výpad lovu vede rovnou do boje (TR.Hunt.41) a výsledky lovu ve
   v1 jsou kořist zabita, nebo kořist uteče živá. V zástupné verzi
   výsledek dodává scénář zvenku, cesta v workflow je trvalá.
5. Krmení po úlovku, hlad klesá krmením, krmení je přerušitelné,
   mrtvola přetrvává jako zdroj a jiný vlk ji může převzít bez
   výlučnosti (R5-07). Spor o mrtvolu je v zástupné verzi napadení
   a zástupný boj, vítěz se krmí přes L3.
6. Samotářský vlk ve v1, více nezávislých vlků dovoleno (OPEN.01).
   Zástupný boj je souboj dvojice z pohledu každého tvora zvlášť,
   orchestrace dvojice patří řezu boje a zdraví.
7. Determinismus hashem celého logu, nulové alokace v ustáleném
   tiku včetně logu, tik 1000 entit pod 2,5 ms, Mermaid přes
   generátor, anglické názvy typů, zásady API, žádné mrtvé klíče,
   stávající testy beze změny bez nahlášení (konstantní golden hashe neexistují, determinismus se porovnává mezi dvěma běhy).
8. Složitější model nejdřív, zjednodušení přes konfiguraci
   a presety. Zástupná akce je vědomá vrstva modelu, ne zkratka
   zapečená v rozhodování.

9. Rozhodnuto Janem 2026-12-14 (sekce 11.1): R6P-01 A (metoda
   `NotifyCombatStarted` se zástupným parametrem, signatura se při náhradě Z2
   změní), R6P-02 až R6P-06 podle doporučení auditu, R6P-08 A (restart přes
   odloženého kandidáta, DEV.170), R6P-09 A (do odloženého slotu jen hlavní
   záměr) a úpravy asercí lovu při nesnížení počtu testů.
10. Rozhodnuto Janem 2026-12-14 (sekce 11.1): R6P-07 A (boj drží proti L1
   i L2 kromě Collapsed), R6P-10 B (boj hlásí `ActivityKind.Walk`),
   R6P-11 A (nový `TR.Hunt.81`), R6P-12 A (`NotifyEvent(CombatStarted)`
   vyhodí výjimku, úprava dotčených testových souborů schválena),
   R6P-13 A (SCN.13 až SCN.16) a R6P-14 (pátý výsledek `SelfKilled` jako
   platný stav bez mechaniky).

### 3.2 Co rozhodnuto není

Otázky rozhodnutí Jana už nejsou otevřené. Zbývají jen návrhy plánu, které
Jan zatím nepotvrdil (sekce 11.2): důsledky smrti z R6P-14 (6.9),
OpponentKilled mimo lov (6.2), rozšíření neukládaných činností o Fight
(6.4), chování `CompleteIntent` a `CancelIntent` během boje (6.4a) a
chybějící ACT.Fight (7.5). Vše o skutečném boji je odložené v sekci 12.

## 4. Cíl a rozsah

### 4.1 Cíl řezu

Po řezu 6 platí: `CombatStarted` přeruší jakoukoli běžící činnost
včetně Feed, Rest, Escape, Eat a Hunt, přerušený hlavní záměr se uloží
jako odložený (Rest, Escape a Idle se neukládají, vracejí se přes L3), tvor projde zástupným workflow boje na pevný počet
tiků, výsledek dodá scénář zvenku a po skončení M06 rozhodne znovu
v témže tiku, odložený záměr vstupuje jako kandidát Deferred.
V lovu výpad a dostižení vedou do zástupného boje, kořist může
utéct živá přes TR.Hunt.46 do pauzy, nebo být zástupně zabita
a mrtvola vznikne dosavadní cestou ohlášení usmrcení. Krmení
přerušené bojem nechá mrtvolu ve světě a vítěz ji může převzít
přes L3. Tím je přerušení a návrat ověřené a řez boje a zdraví
vymění jen vnitřek workflow.

### 4.2 V rozsahu

- M06: přerušení bojem z jakékoli činnosti, uložení odloženého
  záměru, vstup do WF.Fight, držení boje proti kadenci, L3
  i Detected, držení proti L1 a L2 kromě Collapsed (R6P-07 A), stav mrtvý
  po SelfKilled (R6P-14, důsledky NÁVRH 6.9), návrat po boji, důvody ukončení a log.
- ZÁSTUPNÉ workflow boje WF.Fight: kroky podle X8, pevná délka
  v ticích z konfigurace, výsledek zvenku jako vstup scénáře,
  konec podle výsledku. Označení Placeholder a náhradní bod
  podle sekce 5.
- Lov: ST.Hunt.boj jako zástupný boj, TR.Hunt.46 kořist uteče
  živá do pauzy, zástupné zabití kořisti do uloveni a mrtvoly,
  útěk nebo vzdání lovce do pauzy přes TR.Hunt.81 (R6P-11 A), smrt lovce
  jako SelfKilled (R6P-14). Důvody ukončení a pauza podle R6P-04.
- Krmení: přerušení Feed bojem, mrtvola zůstává ve světě,
  převzetí vítězem přes stávající L3 výběr Feed, návrat
  poraženého po boji podle skóre, žádná výlučnost.
- Diagram zástupného WF.Fight (nový společný graf) a TR.Hunt.46 v katalogu,
  generátoru, grafech a kontrole shody včetně negativní mutace (10.6). V grafu je
  zástupnost vidět v popisu uzlu, ne jen v kódu.
- Scénáře SCN.13 až SCN.16, jednotkové testy přerušení všech
  činností, determinismus hashem logu, alokace 0 B, tik 1000
  entit s krokem zástupného boje.
- Dokumentace: M06 podle skutečného chování, DEV záznamy zástupné
  verze, tabulka zástupných částí a náhradních bodů zůstává
  v tomto plánu jako smlouva pro řez boje a zdraví.

### 4.3 Mimo rozsah, výslovně

- Skutečný boj, kola a vzorce, iniciativa, útok, obrana,
  zranitelnost, situační bonusy. Moduly M11 a M12 nevznikají.
- Zdraví a zranění, životy, mechanika smrti, Péče o tělo a léčení.
  Zástupné výsledky SelfFled a Disengaged neznamenají smrt, znamenají útěk
  nebo vzdání podle R6P-02. **Smrt v boji je podle R6P-14 platný výsledek
  `SelfKilled` jako stav bez logiky, jak k němu dojde**; mrtvola lovce,
  zranění, smrt mimo boj a vliv na svět patří do řezu zdraví (vedle R5-53)
  jako OPEN.70 (NÁVRH čísla, 6.9). Mrtvola vzniká jen dosavadní cestou lovu.
- Spor o mrtvolu skutečným bojem, skupinový boj, sociální osa,
  kalibrace parametrů boje, orchestrace dvojice organismů.
- Žádné poloviční zdraví ani parametry boje, které by se
  předělávaly. Konfigurace zástupné verze má jen délku v ticích
  a výchozí výsledek lovu, obojí označené jako zástupné; pauza po boji je
  stávající `HuntPauseTicks`.
- Kalibrace úspěšnosti lovu, integrace do Godotu a serveru,
  produkční svět, fasáda API a přejmenování `IPotreby` a `IVyziva`.

## 5. Zástupné části a náhradní body

Pravidlo označení: každá zástupná část nese slovo Placeholder v názvu typu nebo
členu a komentář `// TODO(řez boje a zdraví) Zn Placeholder: <čím se nahradí>`
s odkazem na řádek této tabulky a DEV záznam ze sekce 10.4. Trvalá rozhraní
označení nemají. Po náhradě musí grep na Placeholder v kódu organismu vrátit
prázdný výsledek a scénáře SCN.13 až SCN.16 musí projít s výsledkem dodaným
skutečným bojem místo vstupu scénáře. Konstantní golden hashe neexistují,
determinismus se porovnává mezi dvěma běhy, takže se při náhradě nic
„nepřepisuje“; mění se jen aserce, které závisejí na délce boje a výsledku.

| # | Zástupná část | Označení v kódu | Náhradní bod: co, modul a řez | Rozhraní, které zůstává |
| --- | --- | --- | --- | --- |
| Z1 | Průběh boje, pevný počet tiků bez výpočtu | `StepPlaceholderFight` (WF.Fight) a `StepPlaceholderHuntCombat` (ST.Hunt.boj) v `ActivitiesModule`, TODO Z1 | Kola boje M11 `boj` v řezu boje a zdraví: iniciativa, útok, obrana, zranění | Vstup `NotifyCombatStarted`, kroky WF.Fight podle X8, `CombatInfo` a `CombatOutcome`, držení proti kadenci a L3 |
| Z2 | Výsledek boje dodaný zvenku | typ `CombatPlaceholderOutcome`, parametr `placeholderOutcome` metody `NotifyCombatStarted` (rozhraní i modul), `ActivitiesConfiguration.PlaceholderHuntCombatOutcome`, TODO Z2 | Výsledek odvozený z kol M11 a životů M12 `zdravi` v řezu boje a zdraví; M11 volá konec boje | Hodnoty `CombatOutcome` a jejich význam pro lov, krmení a návrat, `CombatInfo`, důvody ukončení a událost CombatEnded v logu |
| Z3 | Zabití kořisti v lovu bez životů, mrtvola ohlášením usmrcení | komentář TODO Z3 u `CompleteHuntCaught`, bez nového typu | Smrt kořisti z životů M12, mrtvola přes zobecněnou službu smrti | TR.Hunt.46, cesta boj_vysl, uloveni, ulovek, mrtvola jako zdroj a krmení po úlovku |
| Z4 | Spor o mrtvolu jako napadení a zástupný boj, vítěz bez zranění, párování dvojice v testu | TODO Z4 jen v testech (SCN.15) a pomocník `CombatPair` | Spor skutečným bojem dvojice M11 a M12, zranění a útěk z prahu životů, párování M11 | Přerušení Feed, mrtvola ve světě, převzetí vítězem přes L3, žádná výlučnost |
| Z5 | Délka boje jako pevná pracovní hodnota | `ActivitiesConfiguration.PlaceholderCombatDurationTicks`, TODO Z5 | Délka z kol M11 | Validace při konstrukci, volitelná konfigurace |

Pauza po boji v lovu není zástupná část: je to stávající `HuntPauseTicks`
(R6P-04), jeho kalibrace se řeší mimo řez boje.

**Měřitelné kritérium označení (A6-08).** Po 6C platí tyto grepy v kořeni
repa. Počty jsou součástí kontraktu a mění se jen změnou tohoto plánu:

| Grep | Očekávání |
| --- | --- |
| `grep -rn "TODO(řez boje a zdraví)" cs/Willage.Organism --include=*.cs` | **8 řádků**: Z1 2, Z2 4 (typ, rozhraní, modul, konfigurace), Z3 1, Z5 1 |
| totéž s `Z1`, `Z2`, `Z3`, `Z5` | 2, 4, 1, 1; `Z4` v kódu organismu 0 |
| `grep -rn "TODO(řez boje a zdraví) Z4" cs/Willage.Organism.Tests` | 1 řádek (SCN.15), Z3 a Z4 jsou tak grepovatelné |
| `grep -rn "TODO(řez boje a zdraví) Z2" cs/Willage.Organism.Tests` | 4 řádky (SCN.13 až SCN.16) |
| `grep -rln "Placeholder" cs/Willage.Organism --include=*.cs` | právě soubory `CombatOutcome.cs`, `IDecision.cs`, `DecisionModule.cs`, `ActivitiesModule.cs`, `ActivitiesConfiguration.cs` (Z3 je v `ActivitiesModule.cs`) |
| každý řádek s `Placeholder` v kódu organismu | je buď TODO řádek, nebo deklarace či použití identifikátoru z tabulky; jiný výskyt je chyba |
| po náhradě Z1 až Z5 | oba grepy v `cs/Willage.Organism` vracejí 0 |

Provedení nese implementace jako kontrolu v `ZASADY_API.md` (příkaz sekce 1.10
spolu s těmito dvěma grepy).

## 6. Návrh zástupné verze

Všechny signatury a názvy v této sekci jsou NÁVRH plánu, pokud není uvedeno
ROZHODNUTO. Ověřeno čtením kódu na `main` `26492a7` (odkazy na místa v kódu
jsou jen orientační, ne kontrakt).

### 6.1 Vstup boje a výsledek zvenku (R6P-01 A, ROZHODNUTO Janem 2026-12-14)

`NotifyEvent` unese jen druh události, id cíle a důvod ukončení, protivníka
ani výsledek neunese. Zahájení boje proto jde novou metodou na `IDecision`:

```csharp
/// Zahájí boj; true = přijato, false = odmítnuto (boj už běží, R6P-05).
bool NotifyCombatStarted(long tick, string opponentId, CombatPlaceholderOutcome placeholderOutcome);
/// Stav běžícího boje, nebo null bez boje (jediné místo pravdy, A6-02).
CombatInfo? GetCombat(long tick);
```

- `CombatOutcome` je trvalý výčet: `None = 0` (technická nula, žádný boj, jako
  výsledek se nepředává), `OpponentKilled`, `OpponentFled`, `SelfFled`,
  `Disengaged` (R6P-02 A) a `SelfKilled` (R6P-14, Jan 2026-12-14: organismus
  v boji zemřel, platný stav bez logiky, jak k němu dojde). Výčet má tedy
  **5 výsledků** plus technickou nulu `None`; při náhradě se rozšíří na konci.
- `CombatPlaceholderOutcome` je ZÁSTUPNÝ hodnotový typ `readonly record struct
  CombatPlaceholderOutcome(CombatOutcome Value)` (Z2). Samostatný typ drží
  zástupnost viditelnou v signatuře a v grepu.
- `CombatInfo` je trvalý hodnotový typ `(string OpponentId, CombatOutcome Outcome,
  long StartedTick)`. Po náhradě Z2 zůstává beze změny.
- Chyby volajícího jsou `ArgumentException`: prázdné `opponentId`, `opponentId`
  rovné `EntityId`, výsledek `None` nebo nedefinovaná hodnota. Tik nesmí běžet
  zpět jako u ostatních operací.
- Odmítnutí druhého boje (R6P-05 A): `NotifyCombatStarted` vrátí `false`, nic
  nezmění a zapíše událost `M06.EV.CombatRejected` (nová konstanta
  `DecisionEvents.CombatRejected`, DEV.172). Běžící boj ani odložený slot se
  nemění. Zahájení boje v kroku ST.Hunt.boj téhož lovu je přijaté zahájení,
  ne druhý boj, viz 6.5.

**Odůvodnění bez vnitřního rozporu (A6-09).** Zástupnost je v signatuře
záměrně: parametr `placeholderOutcome` je jediná zástupná část signatury a při
náhradě Z2 se signatura změní odebráním tohoto parametru. Jan to akceptoval
2026-12-14. Plán proto netvrdí, že je signatura stabilní. Stabilní je význam
metody (přerušení, předání řízení, návrat), typ `CombatInfo` a výčet
`CombatOutcome`. Změna signatury při Z2 je jednorázová a kompilátor ji odhalí
na všech místech volání (jedno místo v lovu a volající rig, ne celý kód).

Varianty R6P-01: **A** nová metoda se zástupným parametrem (ROZHODNUTO); **B**
rozšířit `NotifyEvent` o volitelné parametry (nevybráno: zástupnost by byla
v trvalé signatuře existující metody); **C** výsledek v konfiguraci činností
(nevybráno: nelze zadat výsledek konkrétního boje); **D** zástupný zdroj
výsledku jako služba předaná při konstrukci modulu (například
`ICombatPlaceholderOutcomeSource`), metoda `NotifyCombatStarted(tick, opponentId)`
by se při Z2 nezměnila. **D je zvažovaná a nevybraná:** schová zástupnost do
konstrukce, scénář by nemohl zadat výsledek v místě volání a služba by po
náhradě Z2 zanikla jako další typ povrchu API. Jan zvolil A.

### 6.2 Výsledky a jejich význam podle kontextu (R6P-02 A, ROZHODNUTO)

Kontext určuje `DecisionModule` při zahájení boje: lov je běžící Hunt
v kroku ST.Hunt.boj proti kořisti jako cíli záměru, vše ostatní je boj mimo
lov. Tabulka výsledek × kontext (řádek OpponentKilled mimo lov je NÁVRH
plánu, ostatní je důsledek rozhodnutí):

| Výsledek | Lov (krok ST.Hunt.boj) | Spor o mrtvolu (Feed, pak Fight) | Napadení spícího tvora (Rest, pak Fight) |
| --- | --- | --- | --- |
| OpponentKilled | kořist zástupně zabita: TR.Hunt.45, TR.Hunt.52, `Caught`, ohlášení usmrcení (Z3), WorkflowCompleted | **zakázáno** výjimkou, viz níže | **zakázáno** výjimkou |
| OpponentFled | TR.Hunt.46 do pauzy, důvod `PreyEscapedCombat`, **WorkflowFailed** | WF.Fight končí, důvod `CombatOpponentFled`, M06 rozhodne znovu | totéž, spáč rozhodne znovu |
| SelfFled | TR.Hunt.81 do vzdani a pauzy, `HuntGivenUpCombat`, WorkflowFailed (R6P-11 A, 6.6) | WF.Fight končí, `CombatSelfFled`, rozhodnutí znovu, Escape jen z L1 | totéž |
| Disengaged | TR.Hunt.81 do vzdani a pauzy, `HuntGivenUpCombat`, WorkflowFailed (R6P-11 A, 6.6) | WF.Fight končí, `CombatDisengaged` | totéž |
| **SelfKilled** (R6P-14) | lovec zemřel v boji: `CombatEnded` s `CombatSelfKilled`, lovec přejde do stavu mrtvý, Hunt se ukončí bez úlovku a bez mrtvoly kořisti (NÁVRH 6.9) | tvor zemřel v boji: `CombatEnded` s `CombatSelfKilled`, stav mrtvý (NÁVRH 6.9) | totéž |

**Poznámka k ostatním kontextům mimo lov (B6-06).** Pro Eat, Drink, Escape,
Idle a Hunt mimo krok boje platí stejná pravidla jako pro spor o mrtvolu
a napadení spícího tvora: boj přeruší běžící záměr a vstoupí do WF.Fight.
OpponentKilled je **zakázáno** výjimkou (NÁVRH níže). OpponentFled, SelfFled
a Disengaged ukončí WF.Fight s odpovídajícím důvodem `Combat*` a M06 rozhodne
znovu. SelfKilled (R6P-14) ukončí WF.Fight s `CombatSelfKilled` a tvor přejde
do stavu mrtvý, bez dalšího rozhodnutí (NÁVRH 6.9). Rozdíl je jen v odloženém slotu (6.4): Eat, Drink a Hunt mimo krok boje
jsou hlavní záměr a uloží se, Escape a Idle se neuloží a starší odložený záměr
zůstává. Escape po boji se nevrací přes slot, jen přes L1, když hrozba trvá.

**OpponentKilled mimo lov (NÁVRH):** zakázat. `NotifyCombatStarted` vyhodí
`InvalidOperationException` s textem, že smrt protivníka mimo lov se v řezu 6 nezavádí
(sekce 4.3). Zákaz se týká jen smrti **protivníka**; smrt vlastního organismu
je SelfKilled a je povolená v každém kontextu (R6P-14). Důvod: tichá náhrada za `Disengaged` by schovala chybu vstupu
scénáře a přidala by druhý význam jedné hodnotě. Alternativa je definovat
OpponentKilled mimo lov jako Disengaged; plán ji nedoporučuje.
Rozhodnutí o kontextu je technické, Jan ho nemusí potvrzovat, ale
v DEV.168 je zapsané jako návrh.

### 6.3 Přerušení a vstup boje do rozhodování (A6-03, NÁVRH)

Ověřeno v kódu: `SelectIntent` vybírá jen z vrstev L1, L2 a L3
(`CheckLayers`), kandidát Fight se v L3 nesestavuje a `ApplySelection` ukládá
odložený záměr jen při `check.Layer != Layer3Utility` a jen pro hlavní záměr.
Boj proto nemá cestu přes L3. Návrh: **boj vstupuje přímým vstupem přes novou
hodnotu vrstvy** a sdílí s L1 a L2 stávající tělo `SelectIntent`.

- `DecisionLayer.Combat = 4` na konec výčtu (číselné hodnoty stávajících se
  nemění, `Layer` se míchá do hashe jako `(ulong)d.Layer`). `CheckLayers` novou
  hodnotu **nevrací** (nemění se, aby se vstup boje nemíchal do kadence).
  Hodnotu nastaví jen soukromá metoda zahájení boje volaná z
  `NotifyCombatStarted`, která sestaví `LayerCheck { Layer = Combat,
  ForcedActivityId = ACT.Fight, Threat = cíl protivníka }` a projde stejným
  `BuildOptions`, `RecordDecision` a `ApplySelection` jako L1 a L2 (vynucený
  záměr na prvním místě, kandidáti L3 za ním s `LayerOverride`).
- **Větev pro `DecisionLayer.Combat` v `BuildOptions` (B6-01).** Ověřeno
  v kódu: `BuildOptions` (`DecisionModule.cs` řádky 364 až 384) má jen dvě
  větve, L3 vrátí kandidáty ze sestavování, L1 sestaví Escape a **vše ostatní
  sestaví Rest** jako vynucený záměr. `LayerCheck.ForcedActivityId` se přitom
  nepoužívá. Bez úpravy by tedy `DecisionLayer.Combat` vybrala Rest.
  `BuildOptions` proto dostane větev pro `DecisionLayer.Combat`: vynucený
  kandidát je `ACT.Fight`, cíl je protivník (`check.Threat` =
  `IntentTarget.Entity(opponentId)`), původ `CandidateOrigin.Forced`, spouštěč
  `TriggerKind.Event` se zdrojem `M11.EV.CombatStarted`, síla pracovní hodnota
  `Parameters.NoNeedStrength` (Fight nemá potřebu). Větev L2 zůstává výchozí
  jen pro `Layer2ForcedRest`, ostatní větve se nemění. **Test:** po
  `NotifyCombatStarted` je vítěz rozhodnutí `ACT.Fight` s cílem protivníka
  a vrstva záznamu `DecisionLayer.Combat`, a to i když má tvor únavu, při které
  by L2 vynutila Rest (vlk i býložravec, 10.1).
- `RecalculationReason.CombatStarted` a `InterruptReason.CombatStarted` už
  existují, použijí se. `DecisionTrace` se nemění (zůstává 8 vlastností,
  `DecisionTraceEqualityTests` se nedotýká); nová je jen hodnota `Layer` v záznamu.
- `ApplySelection`: větev uložení odloženého záměru (kolem řádku 445) platí
  beze změny pro vrstvu Combat a ukládá jen hlavní záměr, viz 6.4. Nová je
  podmínka `IntentInterrupted` s `InterruptReason.CombatStarted` (dnes
  ternární výraz zná jen L1 a L2) a výjimka „Fight se jako odložený
  neukládá“ (nález při ověření, viz 15.1).
- `EnterTransitionId` a `ExitTransitionId`: pro vrstvu Combat vrací prázdné
  id (přechod do WF.Fight nese TR.Fight.01 ve workflow, přechody TR.Prehled.25
  až 27 jsou v X8 `v1=pozdeji` a řez 6 je nezavádí).
- `IsHeldIntent`: Fight zvolený vrstvou Combat je držený **od okamžiku
  zvolení**, bez čekání na první posun kroku (dnešní podmínka
  `_workflowStep != StartStepFor` by nechala boj v kroku Start nechráněný
  proti `Detected` ve stejném tiku).
- `Update` a nová pomocná `HeldCombatBlocksRecalculation` (obdoba
  `HeldHuntBlocksRecalculation`): boj nepřepočítává kadence ani události
  `Detected` a `TargetLost` cizího cíle. Vrstvy L1 a L2 boj nepřeruší, kromě
  Collapsed (**R6P-07 A**, viz níže).
- Přerušení lovu bojem: lov mimo krok ST.Hunt.boj boj z vnějšku přeruší a
  uloží jako odložený (Hunt je hlavní záměr). To je změna proti R4-06
  (držený lov blokuje `CombatStarted`); aserce v `ActivitiesTests.Slice4A.cs`
  kolem řádku 214 se upraví, viz 10.3.
- Stará cesta `NotifyEvent(CombatStarted)`: vyhodí `ArgumentException` s odkazem
  na `NotifyCombatStarted` (**R6P-12 A**).

**Oprava původního tvrzení (A6-03).** Původní plán psal, že boj „drží stejně
jako držený lov“. To neplatí: lov L1 a L2 přerušují (R4-06, kód `Update` a
`HeldHuntBlocksRecalculation` vracejí blokaci jen při `Layer3Utility`). Chování
boje vůči L1 a L2 je proto samostatné rozhodnutí, ne dědictví po lovu.

**R6P-07 A, L1 a L2 během zástupného boje (ROZHODNUTO Janem 2026-12-14).**
Boj drží proti L1 i L2 kromě Collapsed. Collapsed boj ukončí jako SelfFled
(`CombatEnded` s `CombatSelfFled`) a tvor padne do L2 vynuceného Restu.
Je to odchylka od X6 (Detected přerušuje jakoukoli činnost), zapsaná jako
DEV.174, která už není podmíněná. Prakticky: `HeldCombatBlocksRecalculation`
a `Update` drží boj, i když `CheckLayers` vrátí L1 nebo L2 s únavou jinou
než Collapsed. Při Collapsed se boj ukončí, stav boje se vyčistí a
`SelectIntent` proběhne s L2. Odložený slot se při Collapsed chová jako u L2
(uložený hlavní záměr zůstává, pokud ho L2 nepřepíše). Držený boj v lovu
(krok ST.Hunt.boj) se chová stejně: Collapsed ho ukončí jako SelfFled a
vede cestou R6P-11 A (TR.Hunt.81).

### 6.4 Odložený slot a návrat (R6P-08 A a R6P-09 A, ROZHODNUTO Janem)

**Co se ukládá (R6P-09 A).** Do odloženého slotu jde jen **hlavní záměr** podle
dnešního pravidla v `DecisionModule.cs` kolem řádku 445:
`previousAction is not (Escape or Rest or Idle)`. Plán toto pravidlo
**nemění**. Rozšíření pravidla o `Fight` (přerušený boj se jako odložený
neukládá) je **NÁVRH plánu, ne rozhodnutí Jana**: Jan rozhodl jen R6P-09 A,
tedy dnešní pravidlo. Důvod návrhu: Fight je vynucená činnost z události,
stejně jako Escape a Rest, a uložený Fight by se po návratu objevil jako
kandidát Deferred bez nového `CombatStarted`, tedy boj bez události boje.
Ověřeno čtením kódu: původní tvrzení plánu, že se při boji odloží i Rest,
Escape a Idle, bylo chybné a scénář SCN.16 by neprošel.

**Přepis jediného slotu.** Slot `deferred_action` je jeden. Nový uložený
hlavní záměr **přepíše** dříve uložený (dnešní chování: tři přiřazení bez
kontroly prázdnosti). Důsledky pro boj:

- Přerušený Feed, Eat, Drink nebo Hunt (lov mimo krok boje) se uloží a případný
  starší odložený záměr zmizí.
- Přerušený Rest, Escape, Idle nebo Fight se **neuloží a starší odložený záměr
  zůstává** beze změny (neuloží se, ale ani se nesmaže).
- Vstup do `Escape` vrstvou L1 slot maže (OPEN.14 B). Boj L1 nepřeruší
  (R6P-07 A), takže se to během boje nestane.
- Po skončení boje vstoupí uložený záměr jako kandidát s původem Deferred
  a vyhraje, jen když je pořád přípustný a jeho skóre stačí. Dopad na
  potřebové činnosti: Rest ani Escape se z boje **nevracejí přes slot**,
  vracejí se přes L3 (únava a potřeba je zvolí znovu) nebo přes L2/L1, když
  podmínky platí.

**Obnova po boji (R6P-08 A).** Po boji se činnost obnoví **restartem přes
odloženého kandidáta** stejně jako u L2: od začátku workflow, ne od přerušeného
kroku. Tím se OPEN.07 pro zástupnou verzi uzavírá rozhodnutím Jana
2026-12-14. Odchylka od INT.33 („uloží přerušený krok“, `workflow_step` se
neukládá) je DEV.170. Po náhradě Z1 až Z5 platí dál.

### 6.4a `CompleteIntent` a `CancelIntent` zvenku během boje (B6-02, NÁVRH)

Ověřeno v kódu: `CompleteIntent` ukončí běžící záměr a **obnoví odložený
záměr přímo** (bez rozhodnutí a bez kontroly přípustnosti), `CancelIntent`
zruší běžící záměr a smaže odložený slot. Provádění činností je nevolá
(komentář v `IActivities`), volají je jen testy a vnější kód. Bez pravidla by
`CompleteIntent` během boje boj přeskočil a obnovil odložený záměr přímo,
proti R6P-08 A.

**NÁVRH (plán, ne rozhodnutí Jana):** během boje (běžící `ACT.Fight`, nebo
`ACT.Hunt` v kroku `ST.Hunt.boj`) obě volání **boj ukončí jako `Disengaged`**:

| Volání | Fight (WF.Fight) | Hunt v kroku ST.Hunt.boj |
| --- | --- | --- |
| `CompleteIntent(tick)` | zapíše `CombatEnded` s `CombatDisengaged`, ukončí Fight s důvodem `CombatDisengaged`, vyčistí stav boje a **neobnoví** odložený záměr přímo; M06 rozhodne znovu přes `SelectIntent` v témže tiku, odložený záměr vstoupí jako kandidát Deferred (R6P-08 A). Vrací zvolený záměr, ne obnovený odložený. | totéž pro Hunt: `CombatEnded` s `CombatDisengaged`, Hunt se ukončí jako neúspěch s pauzou a `HuntGivenUpCombat` (cesta R6P-11 A: TR.Hunt.81, pauza), pak rozhodnutí znovu přes `SelectIntent`. |
| `CancelIntent(tick)` | zapíše `CombatEnded` s `CombatDisengaged`, ukončí Fight a smaže odložený slot jako dnes (zrušení zvenku odložený záměr zahazuje). | totéž pro Hunt, bez pauzy a bez nového rozhodnutí (dnešní význam Cancel). |

Alternativa je odmítnout obě volání výjimkou během boje. Plán ji nedoporučuje,
protože by změnila veřejné chování volání, které dnes vždy uspěje, a protože
zrušení boje zvenku je legitimní požadavek. Mimo boj se obě metody nemění.

**Testy:** během Fight zavolat `CompleteIntent`: boj skončí `Disengaged`,
log nese `CombatEnded`, odložený záměr se neobnoví přímo a je kandidátem
Deferred v dalším rozhodnutí. Totéž s `CancelIntent`: odložený slot je prázdný.
Stejné dva testy pro Hunt v kroku `ST.Hunt.boj`, a kontrola, že mimo boj se
chování obou metod nezměnilo.

### 6.5 Zástupné provedení boje a druh činnosti (Z1, Z5, A6-12)

**WF.Fight** (mimo lov): kroky podle X8 `ST.Fight.Start` až `ST.Fight.Done` a
přechody `TR.Fight.01` až `TR.Fight.04` (v X8 existují, v tabulce přechodů
katalogu zatím nejsou). První `StepActivity` po zahájení posune řetěz Start,
React, Evaluate do kroku Combat. Krok Combat trvá
`PlaceholderCombatDurationTicks` tiků (R6P-06, 30) měřených od
`CombatInfo.StartedTick`, pak `TR.Fight.04` do Done a
`NotifyEvent(WorkflowCompleted, completionReason: Combat*)` s důvodem podle
výsledku (7.4). Tiché tiky kroku Combat se nelogují jako přechody.
Provedení čte `Decision.GetCombat(tick)`, `ActivitiesState` se nemění (7.3).

**Lov.** `ST.Hunt.boj` je krok běžícího Hunt, ne samostatný záměr. Lov po
`TR.Hunt.41` nebo `TR.Hunt.43` zavolá `NotifyCombatStarted` s kořistí jako
protivníkem a výsledkem z `ActivitiesConfiguration.PlaceholderHuntCombatOutcome`
(výchozí `OpponentKilled`, R6P-03). `DecisionModule` pozná kontext lovu (6.2),
**nepřeruší** Hunt (výjimka Hunt v kroku boje), zapíše událost
`M11.EV.CombatStarted` a uloží stav boje. Lov čeká v kroku boje do uplynutí
délky boje a pak rozhodne podle výsledku (6.6). Událost CombatStarted lovu
tedy vzniká voláním `NotifyCombatStarted` z lovu, ne jinou cestou, a je to
jediné volání v kódu organismu kromě vstupu zvenku (scénář nebo budoucí M11).

**Druh činnosti pro únavu a sprint (R6P-10 B, ROZHODNUTO Janem 2026-12-14).**
Boj hlásí do `Needs.ReportActivity` každý tik kroku Combat (u lovu i WF.Fight)
hodnotu **`ActivityKind.Walk` na úrovni `MovingActivityLevel`**. Je to
zástupná hodnota, zapsaná jako DEV.175 (už ne podmíněná): únava roste jako
při chůzi a sprint se bojem nedobíjí. Skutečný boj dostane vlastní druh
při náhradě (R6-14). Varianty A (Rest) a C (nový `ActivityKind.Combat`)
nebyly vybrány. Pohyb: během boje se volá
`movement.Stop()` a `movement.Step` jednou za krok (stejný vzor jako
`StopHuntMovement`), aby tvor nedojel z boje.

### 6.6 Výsledek boje v lovu a přechod lovce (R6P-11 A, ROZHODNUTO Janem 2026-12-14, A6-04)

Lov po skončení délky boje projde `TR.Hunt.42` do `ST.Hunt.boj_vysl` a pak:

- **OpponentKilled:** `TR.Hunt.45`, `TR.Hunt.52` a `CompleteHuntCaught` jako dnes
  (ohlášení usmrcení přes `IWorldCarcassAccess.TryReportKill`, Z3),
  `WorkflowCompleted` s důvodem `Caught`, hlad úlovkem neklesá.
- **OpponentFled:** `TR.Hunt.46` do `ST.Hunt.pauza`, pak `TR.Hunt.66` do M06.
  Pauzu nasadí `SetHuntPauseUntil(tick + HuntPauseTicks)` před přepočtem.
  Událost je **`WorkflowFailed`** s důvodem `PreyEscapedCombat`: lov neuspěl,
  kořist žije, což je totéž co vzdání honu, jen s jiným důvodem. (`WorkflowCompleted`
  je vyhrazený pro úlovek.) **Pozor:** `NotifyEvent` dnes přijímá důvod u
  `WorkflowFailed` jen z whitelistu `huntFailureReason` (HuntGivenUpPerceptionLost,
  HuntGivenUpFatigue, HuntGivenUpTimeout, HuntGivenUpStalkTimeout,
  SearchTimeout). **`PreyEscapedCombat` a `HuntGivenUpCombat` se do whitelistu
  musí přidat**, jinak `NotifyEvent` vyhodí `ArgumentException` (ověřeno v kódu
  `NotifyEvent`). Combat* důvody boje mimo lov patří jen k `WorkflowCompleted`.
- **SelfFled a Disengaged (R6P-11 A):** nový přechod **`TR.Hunt.81`**
  `ST.Hunt.boj_vysl` do `ST.Hunt.vzdani` podle vzoru TR.Hunt.79 a TR.Hunt.80
  (řádek v X8 s `src=new`), pak TR.Hunt.65 a TR.Hunt.66, pauza přes
  `HuntPauseTicks` (R6P-04 A, bez nového parametru) a **`WorkflowFailed`**
  s důvodem `HuntGivenUpCombat`. Lovec boj vzdá bez útěku. DEV.173 zapisuje
  odchylku od TR.Prehled.15 (prohraný boj lovce vede do Escape, v1=v1) a už není
  podmíněná. Varianty B (TR.Hunt.46 i pro lovce) a C (Escape podle
  TR.Prehled.15) nebyly vybrány. Whitelist `huntFailureReason` v `NotifyEvent`
  se doplní o `PreyEscapedCombat` a `HuntGivenUpCombat`.
- **SelfKilled (R6P-14):** lovec v boji zemřel. Cesta a důsledky jsou NÁVRH
  plánu, viz 6.9. Lov skončí bez úlovku, bez mrtvoly kořisti a bez pauzy,
  protože mrtvý lovec už neloví.

### 6.7 Krmení a převzetí mrtvoly

Vlk A se krmí z mrtvoly, vlk B ho napadne. Feed vlka A se přeruší bojem
a uloží jako odložený (Feed je hlavní záměr), mrtvola zůstává ve světě beze
změny. Po boji vítěz rozhodne znovu a mrtvolu najde jako kandidáta Feed
přes L3, poražený stejně podle skóre a přípustnosti. Žádná výlučnost, žádný
zábor, R5-07 trvá. Vítěz i poražený se umí ke krmení vrátit, když skóre stačí,
a neumí, když mrtvola mezitím zmizela nebo hlad klesl. Vítěz bez zranění je
ZÁSTUPNÉ Z4.

### 6.8 Dvojice v scénářích a konzistence výsledků (A6-13)

Zástupná verze nemá orchestraci dvojice (R6-03 odloženo). Scénáře ji dělá
**testovací rig**, ne kód organismu:

- Pomocník `CombatPair` v testech zavolá v **jednom tiku** `NotifyCombatStarted`
  na obou stranách před jejich `StepActivity`: lovec s výsledkem z pohledu
  lovce, kořist s odpovídajícím zrcadlovým výsledkem (OpponentFled na straně
  lovce znamená SelfFled na straně kořisti, Disengaged zůstává Disengaged).
  OpponentKilled na straně lovce kořist nenotifikuje, svět ji odstraní
  ohlášením usmrcení.
- Konzistenci hlídá pomocník: obě strany mají stejný `StartedTick`, stejnou
  délku boje, a jejich `CombatEnded` události padnou do téhož tiku se
  zrcadlovými důvody. Rozpor je chyba testu, ne rozhodování.
- **Tabulka zrcadlení výsledků v `CombatPair` (B6-09).** Výsledek je vždy
  z pohledu tvora, kterému se předává. Kontext určuje, jestli je výsledek
  povolený (6.2): OpponentKilled je povolený jen lovci v kroku ST.Hunt.boj.

| Výsledek strany A | Zrcadlo na straně B | Kdy nastává |
| --- | --- | --- |
| OpponentKilled (A lovec) | B se **nenotifikuje**: svět B odstraní ohlášením usmrcení, B žádný boj nezahajuje | úlovek lovce (SCN.14) |
| OpponentFled (A) | SelfFled (B utekl sám) | kořist uteče lovci (SCN.13); obránce uteče útočníkovi (SCN.15, SCN.16) |
| SelfFled (A utekl sám) | OpponentFled (B) | lovec uteče z boje, kořist zůstává; napadený obránce uteče, útočník vidí útěk protivníka |
| Disengaged (A) | Disengaged (B) | boj se rozejde bez vítěze, obě strany stejně |
| OpponentKilled na straně obránce (B není lovec) | **nepřípustné**: `NotifyCombatStarted` na straně B vyhodí výjimku (6.2), pomocník takový vstup odmítne jako chybu testu | smrt útočníka jako vstup obránce se nezadává; zadává se SelfKilled na straně útočníka |
| SelfKilled (A zemřel, A je lovec) | OpponentKilled (B, kořist vidí smrt protivníka): kořist je v boji mimo kontext lovu, kde je OpponentKilled zakázaný (6.2), proto **NÁVRH**: B se v tomto případě nenotifikuje výsledkem OpponentKilled, ale `Disengaged`, nebo se nenotifikuje vůbec; plán doporučuje `Disengaged` | lovec zemřel v boji s kořistí (R6P-14) |
| SelfKilled (A zemřel, A není lovec) | Disengaged (B), NÁVRH ze stejného důvodu | napadený tvor zemřel v boji mimo lov |
| SelfKilled na obou stranách | nepřípustné, chyba testu | obě strany nemohou zároveň zemřít v témže zástupném boji, dokud řez zdraví neurčí jinak |

  Ostatní kombinace (například obě strany SelfFled, nebo OpponentKilled
  s notifikací druhé strany) jsou **rozpor** a pomocník je odmítne chybou testu.
  Součet: povolené páry jsou (OpponentKilled, nenotifikováno), (OpponentFled,
  SelfFled), (SelfFled, OpponentFled), (Disengaged, Disengaged) a (SelfKilled,
  Disengaged) jako NÁVRH. Obránce
  (není lovec) nikdy nedostane OpponentKilled; když jeho protivník zemře (SelfKilled),
  dostane podle NÁVRHu výše Disengaged.
- Výběr zrcadla je tabulka v testu, ne logika modulu. M11 v řezu boje a
  zdraví převezme párování a pomocník zanikne (Z4).

### 6.9 Smrt v boji: výsledek SelfKilled (R6P-14, ROZHODNUTO Janem 2026-12-14; důsledky jsou NÁVRH plánu)

**Rozhodnutí Jana, doslova:** „Boj a smrt lovce bych dal zatím jako stav bez
logiky jak k tomu dojde, protože je to důsledek boje. Ale stav je za mě
validní. (Jde o podcenění kořisti a přecenění schopností)“.

**Co je rozhodnuté:** pátý výsledek boje `SelfKilled` (organismus v boji
zemřel) je **platná hodnota** výčtu `CombatOutcome`. Mechanika, jak k němu
dojde, se nezavádí. Výsledek je v zástupné verzi zadaný zvenku jako ostatní,
tedy parametrem `NotifyCombatStarted`, a v lovu také volitelně přes
`ActivitiesConfiguration.PlaceholderHuntCombatOutcome` (hodnota `SelfKilled`
je tam platná). Platí pro Fight i pro Hunt (tabulka 6.2).

**Důsledky smrti jsou NÁVRH plánu, ne rozhodnutí Jana**, v minimálním rozsahu:

1. Konec boje zapíše `CombatEnded` s výsledkem `SelfKilled` (důvod
   `CombatSelfKilled` v `CompletionReason`, 7.4) a stav boje se vyčistí.
2. Organismus přejde do **stavu mrtvý**: nové pole `BehaviorState.IsDead`
   (bool), klíč `is_dead`, výchozí `false` v `Empty` i v `default`.
   Přidává **1 klíč**, viz 7.3.
3. Rozhodování se dál nespouští. NÁVRH chování po smrti, definovaně a bez
   výjimky:
   - `Update` vrátí `false` a nic nezapíše;
   - `SelectIntent` nic nezmění a vrátí `null`;
   - `NotifyEvent` a `NotifyCombatStarted` nic nezmění (`NotifyCombatStarted`
     vrátí `false`), událost se nezapíše;
   - `CompleteIntent`, `CancelIntent`, `UpdateTarget` a `SetHuntPauseUntil`
     nic nezmění (`CompleteIntent` vrátí `null`);
   - `StepActivity` v `ActivitiesModule` nic neprovede, nehne se a vrátí
     `None` (čte `IsDead` přes rozhodování, případně přes getter
     `IDecision.IsDead`, NÁVRH nového člena);
   - tik se dál validuje jako jinde (nesmí běžet zpět).
   Alternativa (výjimka po smrti) by nutila volající rigy smrt ošetřovat,
   proto ji plán nedoporučuje.
4. Odložený slot se smaže, běžící záměr (Fight nebo Hunt) se ukončí a
   vyčistí. Návrat přes odloženého kandidáta se nekoná.
5. U lovu: Hunt skončí bez úlovku, bez mrtvoly kořisti (kořist žije) a bez
   pauzy. Přechod v grafu se nezavádí, konec jde mimo tabulku přechodů jako
   ukončení záměru (NÁVRH), takže tabulka zůstává na 59 řádcích.
6. Export a import zachová `IsDead`; import mrtvého stavu s běžícím bojem
   nebo běžícím záměrem se odmítne výjimkou (NÁVRH validace).

**Mimo rozsah, jako OPEN.70 (NÁVRH čísla, další volné po OPEN.69):** mrtvola
lovce či jiného tvora, zranění, smrt mimo boj a vliv smrti na svět (odstranění
entity, záznam úmrtí). Patří do řezu zdraví vedle R5-53.

**Vztah k dokumentaci.** Ověřeno v docs: smrt popisuje INT.37
(`M12.EV.Death`: přeruší cokoli, entita končí, M14 vytvoří mrtvolu, M18
zapíše úmrtí), RULE.M12.DeathCause (příčiny hlad, žízeň, zranění, nemoc,
stáří), DEV.65 a DEV.75 (smrt řeší M12, mrtvolu vlastní M14) a OPEN.35
(smrt ve stupni Collapsed). Výsledek boje se smrtí vlastního tvora docs
nepopisují; TR.Hunt.49 zná jen prohraný boj lovce vedoucí k útěku
(v1=pozdeji). Plán se od INT.37 odchyluje v tom, že entita po smrti
nekončí ve světě a mrtvola nevzniká: jen příznak stavu. To zapisuje
**DEV.176** (navržené). V kódu smrt dnes neexistuje (ověřeno: hledání
`smrt|death|dead` v `cs/Willage.Organism` našlo jen zmínky o mrtvole).

**Testy (10.1):** Fight se SelfKilled a Hunt se SelfKilled, oba pro vlka
i býložravce; chování po smrti pro každou metodu z bodu 3; odložený slot
prázdný; export a import mrtvého stavu; `PlaceholderHuntCombatOutcome =
SelfKilled` v lovu. Samostatný scénář se nepřidává, protože jednotkové testy
stačí a rozsah SCN.13 až SCN.16 je rozhodnutý (R6P-13 A).

## 7. Kontrakty a nová API

Signatury jsou NÁVRH v duchu ZASADY_API: nové veřejné členy patří do
rozhraní, ne na konkrétní třídu, konfigurace je data, krok workflow bez
alokací, žádné `IEnumerable` v kroku. Nové názvy typů anglicky, zástupné
části nesou Placeholder. Čísla níže se po implementaci přepíšou skutečnými.

### 7.1 Nové a měněné typy

| Typ nebo člen | Soubor (návrh) | Trvalé / zástupné |
| --- | --- | --- |
| `enum CombatOutcome` (None, OpponentKilled, OpponentFled, SelfFled, Disengaged, SelfKilled) | nový `Decision/CombatOutcome.cs` | trvalý |
| `readonly record struct CombatPlaceholderOutcome(CombatOutcome Value)` | `Decision/CombatOutcome.cs` | ZÁSTUPNÉ Z2, zmizí |
| `readonly record struct CombatInfo(string OpponentId, CombatOutcome Outcome, long StartedTick)` | `Decision/CombatOutcome.cs` | trvalý |
| `IDecision.NotifyCombatStarted(long tick, string opponentId, CombatPlaceholderOutcome placeholderOutcome)` vrací `bool` | `IDecision.cs` | trvalá metoda, parametr ZÁSTUPNÝ Z2 |
| `IDecision.GetCombat(long tick)` vrací `CombatInfo?` | `IDecision.cs` | trvalé |
| `DecisionLayer.Combat = 4` | `DecisionEnums.cs` | trvalé |
| `DecisionEvents.CombatEnded = "M11.EV.CombatEnded"`, `DecisionEvents.CombatRejected = "M06.EV.CombatRejected"` | `IntentTarget.cs` | trvalé (CombatRejected je DEV.172) |
| `CompletionReason`: `PreyEscapedCombat`, `HuntGivenUpCombat`, `CombatOpponentKilled`, `CombatOpponentFled`, `CombatSelfFled`, `CombatDisengaged`, `CombatSelfKilled` na **konec** výčtu za `StomachFull` | `DecisionEnums.cs` | trvalé |
| `ActivitiesConfiguration`: `PlaceholderCombatDurationTicks`, `PlaceholderHuntCombatOutcome` | `ActivitiesConfiguration.cs` | ZÁSTUPNÉ Z5 a Z2 |
| `ActivityCatalog.WorkflowTransitions`: `TR.Fight.01` až `TR.Fight.04`, `TR.Hunt.46` a `TR.Hunt.81` (R6P-11 A) | `ActivityCatalog.cs` | trvalé |

Povrch API roste o **3 veřejné typy** (CombatOutcome, CombatPlaceholderOutcome,
CombatInfo). Výčet v ZASADY_API (sekce 1, aktuálně 120 typů) se aktualizuje v
6C včetně označení zástupných typů, které zmizí (`CombatPlaceholderOutcome`).
Nový modul ani nový soubor jádra mimo `CombatOutcome.cs` nevzniká.

### 7.2 Kdo vlastní stav a výsledek boje (A6-02, NÁVRH)

**Jediné místo pravdy je modul rozhodovani.** `DecisionModule` drží protivníka,
výsledek a tik zahájení v `BehaviorState`. `ActivitiesModule` je čte přes
`IDecision.GetCombat(tick)` (getter na `IDecision`, ne přes `IActivities`) a
sám žádný stav boje nedrží. Důvod: výsledek vstupuje přes `IDecision` a
rozhodování musí vědět o boji i bez provádění (například při zahájení boje bez
modulu činností), a jedno místo pravdy odstraňuje riziko rozbíhajícího se
stavu po exportu a importu. `ActivitiesState` se **nemění**, délka boje se
počítá z `CombatInfo.StartedTick` a z `PlaceholderCombatDurationTicks`.

Konec boje píše `DecisionModule`: při `WorkflowCompleted` boje, při přerušení
boje kolapsem (Collapsed, R6P-07 A, výsledek `SelfFled`), při `TargetLost` protivníka (výsledek
`Disengaged`), při `CancelIntent` (`Disengaged`) a při selhání provádění
Fight (`Failed`, výsledek `Disengaged`) a při výsledku `SelfKilled` (6.9).
V každém případě zapíše událost `M11.EV.CombatEnded` a stav vyčistí. Po smrti
(`IsDead`) už konec boje nenastává, protože boj nemůže začít.

### 7.3 Nová pole stavu a klíče (A6-02, A6-07; nahrazuje tvrzení „žádné klíče navíc“)

Původní věta „žádné klíče stavu navíc“ **neplatí a je odstraněna**. Do
`BehaviorState` přibudou tři pole (klíče vlastní rozhodovani, nejsou v M06.S2
specifikace, zapíšou se jako DEV.172):

| Pole `BehaviorState` | Klíč | Výchozí v `Empty` |
| --- | --- | --- |
| `CombatOpponentId` (string) | `combat_opponent_id` | `""` |
| `CombatOutcome` (`CombatOutcome`) | `combat_outcome` | `None` |
| `CombatStartedTick` (long) | `combat_started_tick` | `-1` |
| `IsDead` (bool), NÁVRH 6.9 | `is_dead` | `false` |

**`BehaviorState.Empty` a `default` (B6-08).** `BehaviorState.Empty` nastaví
`CombatStartedTick = -1` a `CombatOutcome = None`, `CombatOpponentId = ""`.
Hodnota `default(BehaviorState)` má `CombatStartedTick = 0`,
`CombatOutcome = None` a `CombatOpponentId = null`. Import ji **toleruje
stejně jako u ostatních polí**: při `CombatOutcome = None` se
`CombatStartedTick` a `CombatOpponentId` nekontrolují a po importu se uloží
jako bez boje (`-1` a `""`), tedy normalizované. Kontrola tiku zahájení
platí jen při výsledku jiném než `None`.

- Klíče se přidají do `Owned` v `DecisionModule` (dnes 14 klíčů) a do testu
  vlastněných klíčů. Přibudou **4 klíče**: tři pro boj a `is_dead` pro stav
  mrtvý (NÁVRH 6.9), tedy **18 klíčů**. Test `ScenarioTests.cs` řádek 321
  (dnes 14) se přepíše na 18 (R6P-12 A počítal s 17 bez smrti). Klíče **nenesou** Placeholder: po náhradě Z2 zůstávají,
  M11 jen mění zdroj hodnoty.
- Validace v `ImportState` (odmítne výjimkou, netiše neopraví): `CombatOutcome`
  musí být definovaná hodnota; `None` znamená bez boje a pak `CombatOpponentId`
  je prázdné či `null` a `CombatStartedTick` je libovolný
  (tolerance vůči `default` struktuře jako u ostatních polí, viz výše); jinak je `CombatOpponentId` neprázdné, `CombatStartedTick >=
  ActionStartedTick`, a boj odpovídá stavu workflow: běžící `ACT.Fight` s
  workflow `WF.Fight`, nebo `ACT.Hunt` v kroku `ST.Hunt.boj`.
  `_lastTickSeen` po importu zahrne i `CombatStartedTick`. Při `IsDead = true`
  musí být stav bez boje (`CombatOutcome = None`), bez běžícího záměru a bez
  odloženého záměru, jinak výjimka (NÁVRH 6.9).
- `DecisionTraceEqualityTests` hlídá počet **vlastností `DecisionTrace` (8)**, ne
  `BehaviorState`. `DecisionTrace` se nemění, test zůstává beze změny.
  `BehaviorState` je `record struct` s generovanou rovností, nové pole se do
  ní dostane samo; test obnovy stavu uprostřed boje to ověří.
- `ActivitiesModule.ImportState` čte stav rozhodování, proto se rozhodování
  obnovuje před činnostmi (stávající pravidlo řezu 4); nové omezení pro
  `ActivitiesState` nevzniká.

### 7.4 Nosič výsledku boje v logu (A6-06, doporučení varianta 1)

| Var. | Nosič | Důsledek |
| --- | --- | --- |
| 1 | Nové hodnoty `CompletionReason` na konec výčtu (`CombatOpponentKilled`, `CombatOpponentFled`, `CombatSelfFled`, `CombatDisengaged`, `CombatSelfKilled` a pro lov `PreyEscapedCombat`, `HuntGivenUpCombat`) | `DecisionEventLogEntry` se nemění, `ComputeHash` už `CompletionReason` míchá (ověřeno v `DecisionLog.cs`), hashe bez boje zůstávají, žádná nová alokace. |
| 2 | Nové pole `CombatOutcome` v `DecisionEventLogEntry` a jeho míchání do `ComputeHash` | Rozšíří záznam o pole, které by většina událostí nesla jako 0, a změní tvar zápisu do sinku a testy logu. |

**Doporučení: varianta 1.** Výsledek nese `IntentCompleted` (důvod ukončení
záměru) i událost `M11.EV.CombatEnded` (`DecisionEvents.CombatEnded`, výrobce
`boj` jako u CombatStarted). `CombatEnded` nese vždy `Combat*` důvod podle
výsledku bez ohledu na to, jak záměr skončil, `IntentCompleted` lovu nese
`Caught`, `PreyEscapedCombat` nebo `HuntGivenUpCombat`. Důvody neúspěchu lovu se
přidají do whitelistu `huntFailureReason` v `NotifyEvent` (6.6); `Combat*` patří
jen k `WorkflowCompleted`. Ukončení boje kolapsem (Collapsed, R6P-07 A) zapíše `CombatEnded` s
`CombatSelfFled` a pak `IntentInterrupted` s důvodem L2, takže log říká, že boj
skončil kolapsem, ne dokončením. L1 a L2 kromě Collapsed boj nepřeruší.

### 7.5 Konfigurace boje (A6-07, R6P-03, R6P-04, R6P-06)

Konfigurace je **volitelná, s výchozími hodnotami**, předává se jako dva nové
volitelné parametry konstruktoru `ActivitiesConfiguration` (konfigurace
provádění, ne `DecisionConfiguration`):

```csharp
long placeholderCombatDurationTicks = 30,                              // Z5, R6P-06
CombatOutcome placeholderHuntCombatOutcome = CombatOutcome.OpponentKilled // Z2, R6P-03
```

- Pauza po boji v lovu je stávající `HuntPauseTicks` (R6P-04), **žádný nový
  parametr** (3 000 tiků z DEV.129).
- Chyba při konstrukci **jen u neplatných hodnot**: `placeholderCombatDurationTicks
  <= 0` a `placeholderHuntCombatOutcome` rovné `None` nebo nedefinované. `SelfKilled` je
  platná hodnota (R6P-14), výchozí zůstává `OpponentKilled`. Bez těchto
  parametrů se konfigurace nevaliduje na přítomnost boje a **47 volání**
  `new ActivitiesConfiguration(...)` v 11 testovacích souborech se nemění
  (dopad nulový, ověřeno grepem: 47 volání v 11 souborech).
- `ExecutedActivities`: aby tvor boj zvenku **provedl**, musí obsahovat
  `ACT.Fight`. Bez něj `StepActivity` vrátí Failed (stávající pravidlo neprováděné
  činnosti), boj skončí `Disengaged` a log to ukáže. Fight v `DecisionConfiguration.
  Activities` **není** potřeba (Fight se nesestavuje v L3). Validace úplnosti
  v `ValidateCompleteness` požadavek na Fight **nepřidává** ani pro prováděný Hunt:
  zahájení boje v lovu je krok Hunt a nepotřebuje Fight (to by rozbilo
  existující rigy, viz nulový dopad výše).
- **Chybějící ACT.Fight a boj zvenku (B6-07, NÁVRH).** Ověřeno v kódu:
  `StepActivity` má větve jen pro prováděné činnosti a vše ostatní jde do
  `Fail`, který ohlásí `NotifyEvent(WorkflowFailed)`. Když ACT.Fight chybí
  v `ExecutedActivities`, boj zvenku skončí **v prvním kroku provádění**
  jako `Disengaged` (`CombatEnded`) a výsledek ze scénáře se nikdy
  neuplatní. Rig bez Fight by tak tiše dával jiný výsledek, než scénář zadal.
  **NÁVRH:** ponechat bez povinnosti při konstrukci (kvůli nulovému dopadu na
  stávající rigy), ale chování **výslovně popsat a otestovat**: test bez
  ACT.Fight v `ExecutedActivities` ověří, že boj zvenku skončí v prvním kroku
  `WorkflowFailed` a `CombatEnded` s `CombatDisengaged`, a že výsledek
  zadaný scénářem se neuplatní. Scénáře SCN.13 až SCN.16 a testy boje mají
  ACT.Fight v `ExecutedActivities`. Alternativa (povinný ACT.Fight při
  konstrukci, když se boj má provádět) by rozbila rigy bez Fight, které boj
  nezahajují, pokud by se podmínka nedala při konstrukci poznat, proto ji plán
  nedoporučuje. Boj lovu (krok ST.Hunt.boj) Fight nepotřebuje, viz výše.
- Řádky PAR v `M06_rozhodovani_cinnosti.md` (S5): kontrola shody hlídá, že každý
  konfigurační parametr má řádek PAR s výchozí hodnotou souhlasící s kódem
  (dnes **49** řádků). Přibudou **2 řádky** (celkem 51):
  - `PAR.M06.placeholder_combat_duration_ticks | unit=tik | default=30 | range=nad 0 | status=pracovni | src=R6P-06 Jan 2026-12-14, ZASTUPNE Z5 | code=ActivitiesConfiguration.cs:PlaceholderCombatDurationTicks`
  - `PAR.M06.placeholder_hunt_combat_outcome | unit=vysledek boje | default=OpponentKilled | range=OpponentKilled, OpponentFled, SelfFled, Disengaged, SelfKilled | status=rozhodnuto | src=R6P-03, ZASTUPNE Z2 | code=ActivitiesConfiguration.cs:PlaceholderHuntCombatOutcome`
  Řádky se zapíší **ve stejném commitu** jako parametry, jinak kontrola
  shody selže (novým parametrem bez řádku se zabývá i mutace self-testu
  „PAR: novy konfiguracni parametr bez radku“).

### 7.6 Signatura výsledku lovu (A6-02)

Lov bere výsledek z `ActivitiesConfiguration.PlaceholderHuntCombatOutcome` a
předá ho jako `new CombatPlaceholderOutcome(configuration.PlaceholderHuntCombatOutcome)`
do `IDecision.NotifyCombatStarted`. Interní metoda lovu
`StepHuntCombat(tick, intent)` čte `Decision.GetCombat(tick)`, počítá
`tick - StartedTick` proti `PlaceholderCombatDurationTicks` a při dosažení
provede přechody podle 6.6. Žádná nová veřejná operace nevzniká.

### 7.7 Dopad na nálezy a shrnutí změn rozhraní

- `IDecision`: +2 členy (`NotifyCombatStarted`, `GetCombat`).
- `DecisionModule`: `Owned` +4 klíče (3 boj, 1 `is_dead`), `ExportState`/`ImportState` +4 pole.
- `IDecision`: případně getter `IsDead` (NÁVRH 6.9), pak +3 členy.
- `IActivities` a `ActivitiesState`: beze změny.
- `NotifyEvent`: whitelist `huntFailureReason` +2 hodnoty, osud
  `DecisionEventKind.CombatStarted` vyhodí `ArgumentException` (R6P-12 A).
- `ActivityCatalog.WorkflowTransitions`: +5 řádků (`TR.Fight.01` až `04`,
  `TR.Hunt.46`) a `TR.Hunt.81`, celkem +6 řádků (53 na 59).

## 8. Výslovně odloženo

Do řezu boje a zdraví podle sekce 12: moduly M11 a M12, kola
a vzorce, zdraví, zranění a smrt, Péče o tělo a léčení, spor
o mrtvolu skutečným bojem, orchestrace dvojice, situační bonusy,
práh útěku z životů, kalibrace parametrů boje. Mrtvola po smrti v boji,
zranění, smrt mimo boj a vliv smrti na svět jsou OPEN.70 v řezu zdraví
(vedle R5-53); řez 6 má jen stav mrtvý (R6P-14, NÁVRH 6.9).
Mimo dráhu M06: kalibrace úspěšnosti lovu, integrace do Godotu
a serveru, produkční svět, sociální osa, paměť a hledání zdrojů,
fasáda API a přejmenování `IPotreby` a `IVyziva`.

## 9. Rozdělení a pořadí commitů

Jedna větev `m06-rez-6`, fáze 6A, průběžný audit, 6B, 6C a závěrečný audit.
Rozsah je malý, ale fázování drží stejný důvod jako u řezů 4 a 5: mechanismus
přerušení musí být ověřený sám, než se na něj naváže lov a krmení, jinak se
chyby přerušení a chyby integrace hledají najednou. Každá fáze samostatně
zelená včetně kontroly shody diagramů. Pokud 6A projde bez nálezů, 6B a 6C může
audit spojit, rozhodnutí auditu, ne plánu. **Start 6A už nečeká na žádné otevřené rozhodnutí Jana** (R6P-07 a R6P-12
jsou rozhodnuté); čeká na schválení plánu Janem a na nezávislý audit této revize.

### 9.1 Fáze 6A: mechanismus přerušení a zástupné workflow

1. Typy `CombatOutcome`, `CombatPlaceholderOutcome`, `CombatInfo`, hodnoty
   `DecisionLayer.Combat`, `CompletionReason` a `DecisionEvents` podle 7.1,
   čtyři pole `BehaviorState` (tři pro boj a `IsDead`) s validací importu (7.3), parametry
   `placeholderCombatDurationTicks` a `placeholderHuntCombatOutcome` s řádky PAR (7.5).
2. Přerušení v rozhodování: `NotifyCombatStarted`, vstup přes vrstvu Combat
   (6.3), uložení odloženého záměru podle R6P-09 (6.4), držení proti L1 a L2 kromě
   Collapsed (R6P-07 A), výjimka staré cesty `NotifyEvent(CombatStarted)` (R6P-12 A),
   stav mrtvý po SelfKilled (R6P-14, NÁVRH 6.9),
   odmítnutí druhého boje, konec boje (7.2), události CombatStarted,
   CombatEnded a CombatRejected.
3. Katalog: přechody `TR.Fight.01` až `TR.Fight.04` v `ActivityCatalog`, zástupné
   provedení WF.Fight (`StepPlaceholderFight`) na pevný počet tiků, alokace
   kroku 0 B.
4. Jednotkové testy přerušení Feed, Eat, Drink, Hunt (mimo krok boje), Rest, Escape
   a Idle, návrat odloženého kandidáta, přepis slotu, kolaps během boje,
   export a import uprostřed boje. Průběžný audit po 6A jako skutečná brána
   před integrací.

### 9.2 Fáze 6B: integrace do lovu a krmení

1. Lov přes zástupný boj: krok `ST.Hunt.boj` (`StepPlaceholderHuntCombat`),
   `TR.Hunt.46`, `TR.Hunt.81` pro SelfFled a Disengaged (R6P-11 A), SelfKilled
   v lovu (R6P-14), důvody
   `PreyEscapedCombat` a `HuntGivenUpCombat` ve whitelistu `NotifyEvent`, pauza přes
   `HuntPauseTicks`, přepis dotčených testů lovu podle 10.3.
2. Krmení přerušené bojem a převzetí mrtvoly vítězem přes L3, návrat poraženého
   podle skóre.
3. Seznam dotčených rigů grepem (47 volání `new ActivitiesConfiguration` je
   beze změny, přibudou jen rigy, které chtějí výsledek jiný než
   OpponentKilled nebo boj zvenku).

### 9.3 Fáze 6C: scénáře, diagramy a dokumentace

1. Scénáře SCN.13 až SCN.16 podle sekce 10.2 (rozsah R6P-13 A),
   determinismus hashem celého logu mezi dvěma běhy, tik 1000 entit s krokem
   zástupného boje.
2. Diagramy a kontrola shody podle 10.6.
3. Srovnání specifikace: M06 podle skutečného chování, řádky PAR, X8 (TR.Hunt.81) a X12 DEV záznamy zástupné verze, ZASADY_API povrch s označením
   zástupných typů. Štítky v1 boje se nemění na hotové, ACT.Fight zůstává
   castecne do řezu boje a zdraví.
4. Sekce stavu po auditu v tomto plánu a verdikt uzavření dráhy M06 jako
   rozhodovacího systému.

### 9.4 Pravidla práce na větvi

Malé commity po logických celcích, zprávy česky bez diakritiky. Každá zástupná
část označená podle sekce 5 v kódu, testech i dokumentaci. Žádné mrtvé klíče,
žádné nové české názvy typů, Mermaid jen přes generátor, stávající testy se
mění jen vyjmenovaně v sekci 10.3 a po schválení plánu. **Konstantní golden
hashe v testech neexistují** (ověřeno grepem: determinismus se porovnává mezi
dvěma běhy, například `ActivitiesTests.Slice4B.cs` kolem řádků 401 a 446), takže
se „přepisují hashe“ nikdy; mění se jen aserce, které závisejí na tiku
úlovku nebo na počtu záznamů logu. Po každé fázi plné testy, kontrola shody a
vlastní audit podle checklistu. Merge do main jen se souhlasem Jana po auditu.

## 10. Testy, odchylky a kritéria

### 10.1 Jednotkové testy 6A a 6B

Testy rozhraní a přerušení se **parametrizují přes `ReferenceCreatures` pro
vlka i býložravce** (A6-14): pomocník `CombatRigs` sestaví rig vlka
(`ReferenceCreatures.Wolf`) a jelena (`ReferenceCreatures.Deer`), případně
zajíce, s `ACT.Fight` v `ExecutedActivities`. Vlk je jen vzorový organismus:
žádný test nesmí záviset na druhu, každé pravidlo musí proběhnout i pro
býložravce (Eat místo Feed, Escape místo Hunt).

- Přerušení: zahájení boje přeruší Feed, Eat, Drink, Rest, Escape, Idle a Hunt
  mimo krok boje; odložený záměr se uloží **jen u hlavního záměru** (Feed, Eat,
  Drink, Hunt) a u Rest, Escape, Idle a Fight se neuloží a starší slot
  zůstává; uložený hlavní záměr přepíše starší odložený (R6P-09, 6.4).
- Držení boje: kadence a `Detected` boj neshodí; chování L1 a L2 podle vybrané
  R6P-07 A: boj drží proti L1 i L2 kromě Collapsed, Collapsed ho ukončí jako
  SelfFled a tvor padne do L2;
  druhý boj se odmítne (`false`, událost CombatRejected, stav beze změny).
- Návrat: po boji odložený kandidát vyhraje i prohraje podle skóre a
  přípustnosti, mrtvola mezitím zmizelá návrat ke krmení zruší, hlad kleslý pod
  práh stejně; Rest a Escape se z boje vracejí přes L3, ne přes slot.
- Konec boje: pro každý z pěti výsledků a každý kontext z tabulky 6.2
  správný důvod ukončení, událost CombatEnded a pravidlo o OpponentKilled
  mimo lov (výjimka).
- Zástupné workflow: délka v ticích přesně podle konfigurace, výsledek se
  zapíše do logu, export a import uprostřed boje dá stejný konec a stejný
  hash mezi dvěma běhy, validace importu (7.3) odmítne neplatné kombinace.
- Lov: kořist zástupně zabita a mrtvola vznikne, kořist uteče živá přes
  TR.Hunt.46 do pauzy s `PreyEscapedCombat` (WorkflowFailed), lovec uteče nebo
  boj rozejde přes TR.Hunt.81 s `HuntGivenUpCombat` (R6P-11 A), hlad úlovkem neklesne ani v zástupné verzi;
  whitelist `NotifyEvent` přijme oba nové důvody neúspěchu.
- Krmení: přerušení Feed bojem, mrtvola ve světě zůstává, vítěz se krmí přes L3,
  poražený se vrátí, jen když skóre stačí.
- Validace: neplatná délka (<= 0) a neplatný výsledek lovu (None, nedefinovaný)
  selžou při konstrukci; **bez parametrů se konfigurace nevaliduje a stávající
  volání `new ActivitiesConfiguration` jsou beze změny**.
- Alokace kroku zástupného boje 0 B se sinkem i bez, ověřeno měřením
  ustáleného kroku jako u lovu a krmení.
- Označení: grepy z 5 (tabulka výskytů) vracejí očekávané počty.
- Smrt v boji (R6P-14, NÁVRH 6.9), pro vlka i býložravce: Fight se SelfKilled
  a Hunt se SelfKilled (i přes `PlaceholderHuntCombatOutcome = SelfKilled`)
  zapíší `CombatEnded` s `CombatSelfKilled`, nastaví `IsDead`, smažou
  odložený slot a ukončí běžící záměr; lov skončí bez úlovku a bez mrtvoly
  kořisti. Po smrti `Update` vrací `false`, `SelectIntent` a
  `CompleteIntent` vracejí `null`, `NotifyEvent`, `NotifyCombatStarted`,
  `CancelIntent` nic nezmění a `StepActivity` nic neprovede; log se
  nezmění. Export a import mrtvého stavu dá stejný stav, neplatná kombinace
  (mrtvý s běžícím bojem) se odmítne.
- Stará cesta `NotifyEvent(CombatStarted)` vyhodí `ArgumentException`
  (R6P-12 A).
- Druh činnosti: boj hlásí `ActivityKind.Walk` na úrovni
  `MovingActivityLevel` (R6P-10 B), ověřeno únavou po boji.

### 10.2 Scénáře 6C

- SCN.13 Kořist uteče z boje živá: vlk výpadem zahájí zástupný boj s laní,
  výsledek `OpponentFled` (lovec) a `SelfFled` (laň), TR.Hunt.46, pauza lovu,
  vlk bez mrtvoly a hlad neklesl, laň pokračuje vlastním rozhodováním.
- SCN.14 Úlovek zástupným bojem: výsledek `OpponentKilled`, mrtvola vznikne
  dosavadní cestou, vlk přejde na Feed a hlad klesá krmením. Navazuje na
  SCN.08 a SCN.10.
- SCN.15 Přerušení krmení a převzetí: vlk A se krmí z mrtvoly, vlk B ho napadne,
  Feed se přeruší a odloží, boj skončí `Disengaged` nebo `OpponentFled` (ne
  OpponentKilled mimo lov), vítěz se krmí, poražený po boji rozhodne znovu a
  mrtvola se dělí bez výlučnosti. TODO Z4 v testu.
- SCN.16 Boj z Restu a návrat: spící zvíře napadeno, Rest přerušen a
  **neuložen** (R6P-09 A), zástupný boj skončí `SelfFled` obránce, obránce
  rozhodne znovu a Rest se vrátí **přes L3** (nebo L2), jen když únava a skóre
  stačí. Žádné zranění ani léčení se nespustí, zástupná verze je nemá. Pokud
  měl obránce před Restem starší odložený hlavní záměr, zůstal ve slotu a po
  boji se vrací jako kandidát.
- Každý scénář: orchestrace dvojice podle 6.8 (jeden tik, zrcadlové výsledky,
  shoda `StartedTick` a tiku `CombatEnded`), log aserce přechodů a událostí,
  hash celého logu stejný ve dvou bězích, výsledek boje jako vstup scénáře
  označený v testu jako zástupný (TODO Z2). Rozsah SCN.13 až SCN.16 je rozhodnutý
  (R6P-13 A). Smrt v boji (SelfKilled) se ověřuje jednotkovými testy, ne scénářem.

### 10.3 Dopad na existující testy (A6-11)

Jan schválil úpravy asercí lovu a **počty testů nesmí klesnout** (počty
`T.Is` se nesnižují, aserce se přepisují na cestu přes boj, ne oslabují).
Změní se tyto soubory:

| Soubor | Co se mění |
| --- | --- |
| `ActivitiesTests.Slice4A.cs` | Aserce, že lov nepřepočítá `CombatStarted` (kolem řádku 214, držený lov) se přepíše: boj z vnějšku lov přeruší a uloží; testy úlovku dostižením v témže tiku čekají délku boje. **Řádek 970 (B6-04):** aserce `WorkflowTransitions.Count(t => t.WorkflowId == "WF.Hunt") == 33` čeká 33 řádků WF.Hunt (ověřeno v katalogu: 33). S `TR.Hunt.46` a `TR.Hunt.81` (R6P-11 A) jich bude **35**; aserce se přepíše na nový počet, počet asercí neklesne. |
| `ActivitiesTests.Audit4A.cs` | Aserce úlovku a `Caught` v témže tiku. |
| `ActivitiesTests.Slice4B.cs` | SCN.08 a SCN.09: trajektorie a tik úlovku se posunou o délku boje, aserce pořadí přechodů dostanou kroky boje. |
| `ActivitiesTests.Slice5C.cs` | SCN.10: úlovek a `hungerAtCatch` se měří v tiku konce boje, ne v tiku dostižení. |

**Další soubory (R6P-12 A, úpravu schválil Jan 2026-12-14):**

| Soubor | Co se mění |
| --- | --- |
| `ScenarioTests.EventPaths.cs` řádky 151 až 165 | Sekce „NotifyEvent CombatStarted“ čeká záznam události a okamžitý přepočet. Nově `NotifyEvent(CombatStarted)` vyhodí `ArgumentException`; aserce se přepíšou na očekávanou výjimku a na chování `NotifyCombatStarted`, počty asercí neklesnou. |
| `ScenarioTests.EventPaths.cs` řádek 271 | Alokační test volá `NotifyEvent(CombatStarted)` v cyklu 50 entit a měří 0 B. Smyčka přejde na `NotifyCombatStarted` s platným protivníkem a výsledkem (druhý boj v běžícím boji vrátí `false`), nebo se výjimka testuje mimo měřené okno. Test musí dál měřit 0 B. |
| `ActivitiesTests.Slice4A.cs` řádek 214 | Test drženého lovu volá `NotifyEvent(CombatStarted)`; převede se na `NotifyCombatStarted`, který lov mimo krok boje přeruší a uloží. |
| `ScenarioTests.cs` řádek 321 | Počet klíčů rozhodování 14 se přepíše na **18** (3 klíče boje a `is_dead`). |

Počet Organism testů 2103 **vzroste**, nic neklesne.

- Určující je změna chování: lov po výpadu nebo dostižení čeká v kroku boje
  30 tiků (výchozí OpponentKilled), úlovek nastane o délku boje později než
  dnes. Rig, který boj nepotřebuje zkoumat, může zvolit kratší délku
  (nejmenší platná je 1 tik), ale úlovek pak i tak nastane později než dnes,
  takže aserce o tiku úlovku se v dotčených testech posunou; scénáře SCN.08
  až SCN.10 se přepíšou na cestu přes boj.
- **Tvrzení o hashích se opravuje:** konstantní golden hashe neexistují,
  determinismus se porovnává mezi dvěma běhy. Žádná konstanta se nepřepisuje
  a plán nesmí slibovat „vyjmenované hashe“ v commitu integrace.
- Testy krmení SCN.10 až SCN.12 vytvářejí mrtvolu přes `TryReportKill` a loví
  jen tam, kde scénář loví. Přímé vytvoření mrtvoly ve stubu zůstává pro
  testy krmení bez lovu.
- Katalog a tabulka přechodů: tabulka `ActivityCatalog.WorkflowTransitions` roste
  z 53 na 59 řádků (`TR.Fight.01` až `04`, `TR.Hunt.46`, `TR.Hunt.81`); počty řádků v grafech a mutace self-testu viz 10.6.
- Výčet `CompletionReason` roste na konci, číselné hodnoty stávajících se
  nemění, hashe bez boje zůstávají shodné mezi běhy.

### 10.4 Odchylky proti specifikaci (navržené DEV, číslování od DEV.167)

Konečné číslo určí implementace podle stavu X12 (poslední zapsané je DEV.166).
Všechny níže jsou **navržené DEV**.

- DEV.167 boj jako zástupná akce podle rozhodnutí Jana 2026-12-14, tabulka
  zástupných částí Z1 až Z5 a náhradních bodů v sekci 5, skutečný boj až řez
  boje a zdraví s M11 a M12.
- DEV.168 výsledek boje dodaný zvenku (R6P-01 A): metoda
  `NotifyCombatStarted` se zástupným parametrem, **signatura se při náhradě Z2
  změní** (Jan akceptoval); OpponentKilled mimo lov zakázán (NÁVRH 6.2); žádná
  kola, vzorce, zdraví ani zranění v řezu 6.
- DEV.169 délka zástupného boje 30 tiků jako pracovní hodnota (R6P-06),
  pauza po boji v lovu je stávající `HuntPauseTicks` (R6P-04), výchozí výsledek lovu
  `OpponentKilled` (R6P-03).
- DEV.170 **obnova po boji restartem přes odloženého kandidáta, ne od přerušeného
  kroku, rozhodl Jan (R6P-08 A) 2026-12-14**; odchylka od INT.33 („uloží
  přerušený krok“) a uzavření OPEN.07 pro zástupnou verzi, po náhradě platí dál.
- DEV.171 do odloženého slotu jde jen hlavní záměr, Escape, Rest a Idle
  se neukládají (R6P-09 A, rozhodl Jan); rozšíření o Fight je NÁVRH plánu (6.4), slot je jeden a nový záměr starší
  přepisuje; odchylka od INT.33 (neukládá se `workflow_step`).
- DEV.172 nová pole a klíče stavu rozhodovani (`combat_opponent_id`,
  `combat_outcome`, `combat_started_tick`), `DecisionLayer.Combat`, události
  `CombatEnded` a `CombatRejected`, nové hodnoty `CompletionReason`.
- DEV.173 (R6P-11 A, rozhodl Jan) nový přechod `TR.Hunt.81` `boj_vysl` do `vzdani`,
  odchylka od TR.Prehled.15 (prohraný boj lovce do Escape); důvody
  `PreyEscapedCombat` a `HuntGivenUpCombat` ve whitelistu neúspěchu lovu.
- DEV.174 (R6P-07 A, rozhodl Jan) boj drží proti L1 a L2 kromě Collapsed,
  odchylka od X6 (Detected přerušuje jakoukoli činnost).
- DEV.175 (R6P-10 B, rozhodl Jan) boj hlásí `ActivityKind.Walk` jako zástupnou
  hodnotu místo vlastního druhu.
- DEV.176 (NÁVRH, R6P-14) výsledek `SelfKilled` nastaví stav mrtvý
  (`is_dead`) a rozhodování se zastaví; odchylka od INT.37 (`M12.EV.Death`:
  entita končí, M14 vytvoří mrtvolu, M18 zapíše úmrtí), protože mrtvola,
  odstranění entity a záznam úmrtí patří do řezu zdraví (OPEN.70).
- DEV.177 (R6P-12 A, rozhodl Jan) `NotifyEvent(CombatStarted)` vyhodí
  `ArgumentException`; zahájení boje jde jen přes `NotifyCombatStarted`.
- Uzavření DEV.132 provedením TR.Hunt.46 bez nového čísla.
- Štítky v1 ACT.Fight a WF.Fight zůstávají castecne, srovnání až v řezu boje
  a zdraví.

### 10.5 Akceptační kritéria (definice hotovosti, A6-16)

- **Organism testy bez chyb a ≥ 2103** (počet roste, nic neklesne), **Gen 754/0**,
  **kontrola_shody OK**, **self-test 15/15** (po rozšíření podle 10.6 počet
  mutací roste, nesmí klesnout) a **dotnet build bez chyb**. Každá fáze samostatně.
- Alokace kroku zástupného boje 0 B, tik 1000 entit s krokem boje pod 2,5 ms
  se sinkem i bez.
- Scénáře SCN.13 až SCN.16 (rozsah R6P-13 A) procházejí s hashem logu ve dvou
  bězích a ověřují přerušení a návrat, ne výsledek boje.
- Každá zástupná část označená Placeholder, TODO a DEV podle sekce 5, **grepy
  z tabulky v sekci 5 vracejí očekávané počty**, žádný mrtvý klíč, žádný nový
  český název typu, povrch API vyjmenovaný v ZASADY_API včetně zástupných typů.
- Plán má sekci stavu po auditu a verdikt, co zbývá do řezu boje a zdraví.
  Merge jen po auditu a souhlasu Jana.

### 10.6 Diagramy a kontrola shody (A6-15)

- **Kam patří WF.Fight:** do **nového společného grafu `m06-workflow-boj.mmd`**
  generovaného z `generuj_diagramy.py` (Fight je činnost jelena i vlka, vlastní
  graf drží jedno místo pravdy). Grafy `m06-workflow-jelen.mmd` a
  `m06-workflow-vlk.mmd` se nemění o WF.Fight, vlk dostane `TR.Hunt.46` a
  `TR.Hunt.81` (R6P-11 A).
- **Přepis popisu `ST.Hunt.boj`** v grafu vlka (`generuj_diagramy.py` kolem řádku
  127, dnes „rez 4 retezi vysledek, M11 az rez 6“): nový popis uzlu je zástupný
  boj na 30 tiků, M11 až řez boje a zdraví; uzel `ST.Hunt.boj_vysl` (dnes „rez 4
  vzdy uloveni“) popisuje větve podle `CombatOutcome`. Zástupnost je vidět v
  popisu uzlu.
- **Kontrola shody:** dnes 18 přechodů grafu rozhodování, 8 s id TR, **49 řádků
  PAR**, graf jelen 17 a vlk 36 přechodů, **tabulka 53 řádků** proti X8
  (výstup spuštěný 2026-12-14 na větvi s touto revizí plánu: OK, self-test
  15/15). Po řezu 6: PAR 51 řádků (smrt žádný parametr nepřidává), tabulka 59, vlk 38
  (TR.Hunt.46 a TR.Hunt.81), nový graf boje 4 přechody; sjednocení grafů pro porovnání
  s tabulkou se rozšíří z dvou na tři grafy.
- **Self-test:** dnes 15 záměrných neshod. Přibudou nejméně 2 mutace: chybějící
  řádek `TR.Fight.03` v tabulce katalogu a chybějící `TR.Hunt.46` v grafu vlka
  (celkem 17, přesný seznam určí 6C). Negativní test pro nový graf je součástí
  6C.

## 11. Rozhodnutí Jana a návrhy plánu R6P

Rozhodnuto Janem 2026-12-14: R6P-01 A, R6P-02 až R6P-06 podle doporučení,
R6P-07 A, R6P-08 A, R6P-09 A, R6P-10 B, R6P-11 A, R6P-12 A, R6P-13 A,
R6P-14, úpravy asercí lovu. Technické věci mimo tuto sekci
rozhoduje plán.

### 11.1 ROZHODNUTO Janem 2026-12-14

| ID | Otázka | Rozhodnutí |
| --- | --- | --- |
| R6P-01 | Tvar vstupu výsledku zvenku | **A** nová metoda `IDecision.NotifyCombatStarted` se zástupným parametrem výsledku; Jan akceptuje, že se signatura při náhradě Z2 změní; vrací `bool` (R6P-05). Varianta D (zdroj výsledku jako služba při konstrukci) zvažována a nevybrána, 6.1. |
| R6P-02 | Výsledky zástupného boje | **A** OpponentKilled, OpponentFled, SelfFled, Disengaged, bez smrti tvora; tabulka výsledek × kontext a pravidlo OpponentKilled mimo lov jsou NÁVRH plánu (6.2). |
| R6P-03 | Výchozí výsledek lovu | **A** OpponentKilled, scénáře útěku výsledek volí výslovně; volitelná konfigurace s výchozími hodnotami (7.5). |
| R6P-04 | Pauza po boji v lovu | **A** pauza po útěku kořisti i po SelfFled a Disengaged lovce přes stávající `HuntPauseTicks`, bez nového parametru. |
| R6P-05 | Druhý CombatStarted během boje | **A** odmítnout a zalogovat, `NotifyCombatStarted` vrací `false`. |
| R6P-06 | Délka zástupného boje | **A** 30 tiků z konfigurace, PRACOVNÍ. |
| R6P-08 | Obnova činnosti po boji (OPEN.07) | **A** restart přes odloženého kandidáta jako u L2; OPEN.07 uzavřeno pro zástupnou verzi; odchylka od INT.33 je DEV.170. |
| R6P-09 | Co se uloží do odloženého záměru | **A** jen hlavní záměr podle dnešního pravidla (Escape, Rest, Idle se neukládají); potřebové činnosti se vracejí přes L3; popis přepisu jediného slotu v 6.4. |
| Aserce lovu | Úpravy asercí v existujících testech lovu | **Schváleno**, počty testů nesmí klesnout (10.3). |
| R6P-07 | L1 a L2 během zástupného boje | **A** boj drží proti L1 i L2 kromě Collapsed; Collapsed boj ukončí jako SelfFled a padne do L2; DEV.174 platí (6.3). |
| R6P-10 | Druh činnosti pro únavu a sprint v boji | **B** boj hlásí `ActivityKind.Walk` na úrovni `MovingActivityLevel`; DEV.175 platí (6.5). |
| R6P-11 | Přechod lovce po SelfFled a Disengaged | **A** nový `TR.Hunt.81` boj_vysl do vzdani, `WorkflowFailed` s `HuntGivenUpCombat`; DEV.173 platí; whitelist `huntFailureReason` doplnit o `PreyEscapedCombat` a `HuntGivenUpCombat` (6.6). |
| R6P-12 | Osud `NotifyEvent(CombatStarted)` a aserce mimo seznam lovu | **A** `NotifyEvent(CombatStarted)` vyhodí `ArgumentException` s odkazem na `NotifyCombatStarted`; převést testová místa `ScenarioTests.EventPaths.cs` řádky 151 až 165 a alokační test řádek 271 (dál měří 0 B), `ActivitiesTests.Slice4A.cs` řádek 214 a `ScenarioTests.cs` řádek 321 (klíče 14 na 18 kvůli `is_dead`). Počty asercí nesmí klesnout. Jan tím schválil úpravu těchto souborů (10.3). |
| R6P-13 | Rozsah scénářů | **A** SCN.13 až SCN.16 (10.2). |
| R6P-14 | Smrt v boji | Jan doslova: „Boj a smrt lovce bych dal zatím jako stav bez logiky jak k tomu dojde, protože je to důsledek boje. Ale stav je za mě validní. (Jde o podcenění kořisti a přecenění schopností)“. Pátý výsledek `SelfKilled` je platná hodnota výčtu, bez mechaniky, zadaná jako ostatní, i přes `PlaceholderHuntCombatOutcome`. Důsledky smrti jsou NÁVRH plánu (6.9). |

### 11.2 NÁVRHY PLÁNU, které Jan zatím nepotvrdil

Otázky rozhodnutí Jana už nejsou otevřené. Zůstávají návrhy plánu. Nejsou to
rozhodnutí Jana a implementace je provede, jen pokud je Jan nezmění.

| Návrh | Obsah | Kde |
| --- | --- | --- |
| Důsledky smrti (R6P-14) | `CombatEnded` s `CombatSelfKilled`, stav mrtvý (`is_dead`), rozhodování se zastaví definovaně bez výjimky, odložený slot se smaže; mrtvola, zranění, smrt mimo boj a vliv na svět jako OPEN.70 v řezu zdraví | 6.9, 7.3 |
| Zrcadlo SelfKilled ve dvojici | druhá strana dostane Disengaged | 6.8 |
| OpponentKilled mimo lov | zakázat výjimkou | 6.2 |
| Fight se neukládá jako odložený | rozšíření pravidla R6P-09 A | 6.4 |
| `CompleteIntent` a `CancelIntent` během boje | boj skončí jako Disengaged | 6.4a |
| Chybějící ACT.Fight | bez povinnosti při konstrukci, chování popsat a otestovat | 7.5 |

## 12. Odložené návrhy plného boje R6-01 až R6-14

Původní návrhy plného boje se v tomto řezu nerozhodují ani
neimplementují. Platí pro řez boje a zdraví, kde se znovu
předloží s tehdejším stavem kódu. Podklad je původní verze
tohoto plánu v historii větve.

| ID | Téma | Kam odloženo |
| --- | --- | --- |
| R6-01 | Fázování plného boje 6A, audit, 6B, 6C | řez boje a zdraví, fázování podle jeho rozsahu |
| R6-02 | Rozsah obecného Fight proti boji o kořist | zástupná verze obecný mechanismus přerušení dělá, skutečný obecný boj řez boje a zdraví |
| R6-03 | Orchestrace dvojice a jeden modul zdravi | řez boje a zdraví, M11 a M12 |
| R6-04 | Životy zvířat a humanoidů | řez boje a zdraví, M12 |
| R6-05 | Délka kola boje v ticích | řez boje a zdraví, M11, rozpor PAR.M11 trvá |
| R6-06 | Vzorce čísel souboje | řez boje a zdraví, M11 |
| R6-07 | Hranice útěku z boje, OPEN.32 | řez boje a zdraví, práh z životů M12 |
| R6-08 | Obnova činnosti po boji, OPEN.07 | **řeší R6P-08 A (Jan 2026-12-14)** a DEV.170, po náhradě platí dál |
| R6-09 | Situační bonusy, OPEN.31 | řez boje a zdraví, M11 |
| R6-10 | Pauza a důvody po boji v lovu | zástupná verze R6P-04, kalibrace se skutečným bojem |
| R6-11 | Smrt a mrtvola mimo lov | řez boje a zdraví, zobecněná služba smrti; stav mrtvý po SelfKilled řeší R6P-14 a NÁVRH 6.9, mrtvola a vliv na svět OPEN.70 |
| R6-12 | Spor o mrtvolu skutečným bojem | zástupná verze přerušení a převzetí, skutečný spor řez boje a zdraví |
| R6-13 | Zranění a Péče o tělo | řez zdraví včetně R5-53 |
| R6-14 | Únava z boje, ActivityKind.Combat | řez boje a zdraví; zástupná verze hlásí Walk (R6P-10 B, DEV.175) |

Rozsah scénářů zástupné verze (dříve v 3.2 jako nerozhodnutý) je R6P-13 A (sekce 11.1).

Rozpory specifikace z původní verze plánu trvají a zástupná verze
je neřeší ani nezametá: délka kola proti tiku, vzorce čísel
souboje, životy bez vzorce, orchestrace dvojice, dva moduly M12
a štítky v1 obecného Fight. Všechny patří řezu boje a zdraví.

## 13. Rizika (checklist auditu plánu)

| Riziko | Kde | Ošetření |
| --- | --- | --- |
| Zástupná část bez označení se stane trvalou | 5 | Placeholder v názvu, TODO s náhradním bodem, DEV, tabulka grepů s počty v akceptaci |
| Výsledek zvenku se zapeče do rozhodování | 6.1, Z2 | samostatný zástupný typ, po náhradě se odebere parametr, význam přerušení zůstává |
| Přerušení bojem rozbije držení lovu a odložený záměr | 6.3, 6.4 | výjimka pro Hunt v kroku boje, přepis slotu popsán, testy přerušení všech činností |
| Boj uloží Fight nebo potřebovou činnost jako odloženou | 6.4 | Escape, Rest, Idle a Fight se neukládají, test přepisu slotu |
| Zástupný boj nafoukne rozsah o poloviční zdraví | 4.3, 8 | výslovný zákaz, konfigurace jen délka a výchozí výsledek lovu, průběžný audit |
| Stávající testy lovu se přepíšou tiše | 10.3 | seznam souborů, počty `T.Is` nesmí klesnout, aserce se přepisují, ne oslabují |
| Stav boje nepřežije export a import | 7.3 | tři pole `BehaviorState` s validací, test obnovy uprostřed boje a hashe mezi běhy |
| Nejednotný stav boje mezi moduly | 7.2 | jediné místo pravdy v rozhodovani, činnosti jen čtou `GetCombat` |
| Alokace v kroku boje a logu | 6.5, 10.1 | pevný počet tiků bez výpočtu, měření 0 B se sinkem i bez |
| Whitelist `NotifyEvent` odmítne nové důvody lovu | 6.6 | `PreyEscapedCombat` a `HuntGivenUpCombat` do `huntFailureReason`, test |
| Kontrola shody selže po přidání parametrů | 7.5, 10.6 | řádky PAR ve stejném commitu, rozšíření grafů a self-testu v 6C |
| Štítky v1 se označí jako hotové, ačkoli boj je zástupný | 9.3, 10.4 | ACT.Fight zůstává castecne do řezu boje a zdraví |

## 14. Co po řezu 6 zbývá

Po zástupném řezu 6 je dráha M06 uzavřená jako rozhodovací
systém: rozhodování, kandidáti a utilita, workflow jelena, lov,
krmení a mrtvola a přerušení bojem s návratem. Zbývá, v
doporučeném pořadí:

1. Kalibrace a integrace do Godotu a serveru: viditelné chování
   ve světě, produkční svět, výkon ve velkém počtu entit.
2. Řez boje a zdraví: M11 a M12, náhrada zástupných částí Z1
   až Z5 podle sekce 5, návrhy R6-01 až R6-14 znovu předložené,
   Péče o tělo a R5-53.
3. Sociální osa, paměť a hledání zdrojů, učení, fasáda API
   a presety pro jednoduchou simulaci, konsolidační průchod
   výjimek.

## 15. Audit plánu A6: kde je každý nález opraven

Nezávislý audit plánu A6 (skill `audit-pl-n-a-k-du-nad-repem`) a jeho
ověření proti kódu na `main` `26492a7`. Číslování A6-01 až A6-16. Ověřeno
čtením kódu, ne převzato.

| Nález | Co | Kde je oprava |
| --- | --- | --- |
| A6-01 | Plán odkládal i Rest, Escape, Idle, kód je neukládá (`DecisionModule.cs` kolem 445) | 6.4, R6P-09 A, SCN.16 v 10.2, sekce 2.2 |
| A6-02 | Jedno místo vlastnictví stavu a výsledku, nová pole a klíče, signatury | 6.1, 7.1 až 7.3, 7.6; věta „žádné klíče navíc“ odstraněna |
| A6-03 | Mechanismus vstupu boje, dopad na `IsHeldIntent`, `Update`, trace; oprava „drží jako lov“ | 6.3, R6P-07 |
| A6-04 | Přechod lovce po SelfFled a Disengaged, whitelist `huntFailureReason`, Completed či Failed | 6.6, R6P-11 |
| A6-05 | Duplicitní pauza po boji místo stávajícího `HuntPauseTicks` (pořadí v zadání nebylo uvedeno, přiřazeno podle obsahu) | 7.5, R6P-04, 5 |
| A6-06 | Nosič výsledku v logu, `CombatEnded` | 7.4, 7.1, DEV.172 |
| A6-07 | Volitelná konfigurace, řádky PAR, dopad na 47 volání v testech | 7.5, 10.1 |
| A6-08 | Měřitelné označení Z1 až Z5, grepovatelné Z3 a Z4 | 5 (tabulka grepů) |
| A6-09 | Odůvodnění R6P-01 si protiřečilo, varianta D | 6.1 |
| A6-10 | DEV.170 odkazuje na rozhodnutí Jana; R6-08 a rozsah scénářů pod R6P | 10.4, 11, 12, R6P-13 |
| A6-11 | Dopad na testy, soubory lovu, počet 2103 roste | 10.3 |
| A6-12 | Co hlásí `Needs.ReportActivity` podle varianty | 6.5, R6P-10 |
| A6-13 | Orchestrace dvojice a konzistence výsledků | 6.8, 10.2 |
| A6-14 | Testy přes `ReferenceCreatures` pro vlka i býložravce | 10.1 |
| A6-15 | Graf WF.Fight, popis `ST.Hunt.boj`, dopad na kontrolu shody | 10.6 |
| A6-16 | Skill auditu, definice hotovosti, `IntentInterrupted` s důvodem boje | 1.2, 10.5, 7.4 |

### 15.1 Co se při ověření proti kódu lišilo od auditu nebo ho doplnilo

- **Fight se v původním pravidlu odložení neřešil.** Při přerušení Fightu vrstvou
  L1 nebo L2 by pravidlo `is not (Escape or Rest or Idle)` uložilo Fight jako
  odložený. Plán proto pravidlo rozšiřuje o Fight, jako NÁVRH plánu, ne jako rozhodnutí Jana (6.4, DEV.171).
- **TR.Fight.01 až 04 a TR.Hunt.46 už v X8 existují**, v `ActivityCatalog` nejsou;
  řez je doplní do tabulky, ne do X8 (do X8 jde jen `TR.Hunt.81` při R6P-11 A).
- **Konstantní golden hashe neexistují**, tvrzení o „přepsání hashů“ je opraveno
  (3.1, 9.4, 10.3).
- **Stará cesta `NotifyEvent(CombatStarted)`** je používána i v `ScenarioTests.
  EventPaths.cs` (2 místa) a `ScenarioTests.cs` drží počet klíčů rozhodovani 14;
  oba soubory nejsou na seznamu Jana, proto R6P-12.
- Komentář v `ActivityCatalog` tvrdí, že `TR.Hunt.79` a `TR.Hunt.80` v X8 chybí;
  v `KONCEPT_ORGANISMU.md` jsou. Je to zastaralý komentář, plán na něj odkazuje
  jen jako na místo úpravy při řezu 6C.
- Zástupný boj lovu není samostatný záměr: lov zůstává běžícím Hunt v kroku
  `ST.Hunt.boj` a `NotifyCombatStarted` ho nepřeruší (výjimka z původního plánu
  zůstává, ale je přesně popsána v 6.5).
- Nezávislost stavu: `ActivitiesState` se nemění (stav boje drží jen rozhodovani),
  původní plán předpokládal klíče v provádění.

## 16. Druhý review plánu B6 (nad 610fa9f): kde je každý nález opraven

| Nález | Co | Kde je oprava |
| --- | --- | --- |
| B6-01 | `BuildOptions` by pro vrstvu Combat sestavila Rest | 6.3 (větev Combat a test vítěze Fight) |
| B6-02 | `CompleteIntent` a `CancelIntent` zvenku během boje | 6.4a (NÁVRH: boj skončí Disengaged, testy) |
| B6-03 | Alokační test s `NotifyEvent(CombatStarted)` na řádku 271 | 11.2, řádek R6P-12 varianta A |
| B6-04 | Počet řádků WF.Hunt v `ActivitiesTests.Slice4A.cs` řádek 970 | 10.3, řádek Slice4A |
| B6-05 | Rozšíření neukládaných činností o Fight vydávané za rozhodnutí Jana | 6.4, DEV.171, 15.1 (NÁVRH s důvodem) |
| B6-06 | Tabulka 6.2 bez ostatních kontextů mimo lov | 6.2 (poznámka) |
| B6-07 | Chybějící ACT.Fight ukončí boj v prvním kroku | 7.5 (NÁVRH: popsat a otestovat) |
| B6-08 | `BehaviorState.Empty` a `default` pro nová pole | 7.3 |
| B6-09 | Úplná tabulka zrcadlení výsledků | 6.8 |

R6P-07, R6P-10, R6P-11, R6P-12 a R6P-13 jsou od 2026-12-14 rozhodnuté (sekce 11.1), stejně jako nové R6P-14.
