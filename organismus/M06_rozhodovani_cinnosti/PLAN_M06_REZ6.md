# Plán řezu 6 M06: boj jako zástupná akce a přerušení činností

Stav: NÁVRH k rozhodnutí Jana, přepis podle rozhodnutí Jana 2026-12-14:
boj provedeme jako zástupnou akci, zástupné akce dobře označit a
definovat, který bod má danou část nahradit. Větev `m06-rez-6`
z `main` `26492a7` (úklid repa sloučen). Řezy 1 až 5 jsou v `main`,
řez 5 krmení a mrtvola jako `f5a0167`. Původní verze tohoto plánu
(plný boj s moduly M11 a M12, R6-01 až R6-14) je nahrazena touto
zástupnou verzí a zůstává v historii větve jako podklad pro budoucí
řez boje a zdraví. Značení jako v plánu řezu 5: ROZHODNUTO (Jan),
OVĚŘENO (čtením kódu nebo spuštěním), PRACOVNÍ (hodnota k ladění,
ne rozhodnutí), NÁVRH, ODCHYLKA (DEV k zápisu), ZÁSTUPNÉ (část,
kterou nahradí bod z tabulky sekce 5).

## 0. Shrnutí pro Jana

Řez 6 je poslední řez dráhy M06, ale boj v něm není skutečný.
Cíl řezu je jediná kontrola: boj jako událost přeruší jakoukoli
činnost včetně krmení, odpočinku, útěku a lovu a systém se po něm
správně vrátí. Skutečný boj, kola, vzorce, zdraví a zranění přijdou
až s moduly M11 a M12 v samostatném řezu boje a zdraví. Do té doby
drží místo v modelu zástupná akce, jasně označená slovem
Placeholder v názvech, komentářem TODO s odkazem na náhradní bod
a DEV záznamem.

Zástupná verze obsahuje: `CombatStarted` jako událost přerušující
běžící záměr a ukládající ho jako odložený, zástupné workflow boje
na pevný počet tiků s výsledkem zvenku jako vstupem scénáře
(vítězství, prohra, útěk), výsledek boje v lovu včetně TR.Hunt.46
kořist uteče živá, krmení přerušené bojem nechá mrtvolu ve světě
a vítěz ji může převzít přes stávající L3 výběr Feed, scénáře
s hashem celého logu, alokace 0 B a tik 1000 entit. Každá zástupná
část má v sekci 5 definovaný náhradní bod: co ji nahradí, který
modul a řez, jaké rozhraní zůstane stejné a jak se pozná, že
zástupná část zmizela. Výměna má být jen vnitřek workflow, ne
rozhodování.

Rozhodnutí pro Jana jsou R6P-01 až R6P-06 v sekci 11. Původní
návrhy R6-01 až R6-14 plného boje jsou v sekci 12 označené jako
odložené do řezu boje a zdraví, nic z nich se v tomto řezu
neimplementuje ani neztrácí.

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
- Auditní checklist `~/workspace/custom-skills/audit-planu-a-kodu/SKILL.md`.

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
  jeho použití pro boj.
- Krmení WF.Feed, mrtvola jako zdroj a převzetí přes L3 existují
  z řezu 5. Přerušení Feed jinou činností a návrat k mrtvole jsou
  otestované scénáři SCN.10 až SCN.12, chybí přerušení právě bojem.
- Moduly M11 `boj` a M12 `zdravi` v kódu neexistují. Potřeba Péče
  o tělo v kódu není. Scénáře SCN.01 až SCN.12 existují, řez 6
  pokračuje SCN.13 a dál.

### 2.3 Co zástupná verze musí přidat

- Přerušení bojem v M06: vstup do WF.Fight z jakékoli činnosti
  včetně Feed, Rest, Escape a Hunt, uložení odloženého záměru,
  držení boje proti kadenci a L3, návrat po boji přes odloženého
  kandidáta.
- ZÁSTUPNÉ workflow boje: pevný počet tiků, výsledek zvenku,
  žádný výpočet. Označení a náhradní bod podle sekce 5.
- Výsledek boje v lovu: kořist zabita zástupně, kořist uteče živá
  přes TR.Hunt.46, lovec uteče. Smrt lovce zástupná verze nemá,
  viz sekce 4.3.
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
   ukládá (RULE.M06.DeferredIntent), útěk L1 ho ruší (OPEN.14 B).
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
   stávající testy a goldeny beze změny bez nahlášení.
8. Složitější model nejdřív, zjednodušení přes konfiguraci
   a presety. Zástupná akce je vědomá vrstva modelu, ne zkratka
   zapečená v rozhodování.

### 3.2 Co rozhodnuto není

Jen věci zástupné verze: tvar vstupu výsledku zvenku, délka
zástupného boje, pauza po boji v lovu, chování při druhém
CombatStarted během boje a rozsah scénářů. Předkládá je sekce 11
jako R6P návrhy. Vše o skutečném boji je odložené v sekci 12.

## 4. Cíl a rozsah

### 4.1 Cíl řezu

Po řezu 6 platí: `CombatStarted` přeruší jakoukoli běžící činnost
včetně Feed, Rest, Escape, Eat a Hunt, přerušený záměr se uloží
jako odložený, tvor projde zástupným workflow boje na pevný počet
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
  i Detected, návrat po boji, důvody ukončení a log.
- ZÁSTUPNÉ workflow boje WF.Fight: kroky podle X8, pevná délka
  v ticích z konfigurace, výsledek zvenku jako vstup scénáře,
  konec podle výsledku. Označení Placeholder a náhradní bod
  podle sekce 5.
- Lov: ST.Hunt.boj jako zástupný boj, TR.Hunt.46 kořist uteče
  živá do pauzy, zástupné zabití kořisti do uloveni a mrtvoly,
  útěk lovce do pauzy. Důvody ukončení a pauza podle R6P-04.
- Krmení: přerušení Feed bojem, mrtvola zůstává ve světě,
  převzetí vítězem přes stávající L3 výběr Feed, návrat
  poraženého po boji podle skóre, žádná výlučnost.
- Diagram zástupného WF.Fight a TR.Hunt.46 v katalogu, generátoru,
  grafech a kontrole shody včetně negativní mutace. V grafu je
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
- Zdraví a zranění, životy, smrt z boje, smrt lovce, Péče o tělo
  a léčení. Zástupný výsledek prohra neznamená smrt, znamená
  útěk nebo vzdání podle R6P-02. Mrtvola vzniká jen dosavadní
  cestou lovu, smrt mimo lov se nezavádí.
- Spor o mrtvolu skutečným bojem, skupinový boj, sociální osa,
  kalibrace parametrů boje, orchestrace dvojice organismů.
- Žádné poloviční zdraví ani parametry boje, které by se
  předělávaly. Konfigurace zástupné verze má jen délku v ticích
  a pauzu, obojí označené jako zástupné.
- Kalibrace úspěšnosti lovu, integrace do Godotu a serveru,
  produkční svět, fasáda API a přejmenování `IPotreby` a `IVyziva`.

## 5. Zástupné části a náhradní body

Pravidlo označení: každá zástupná část nese slovo Placeholder
v názvu typu nebo členu, komentář `TODO(řez boje a zdraví)` 
s odkazem na řádek této tabulky a DEV záznam ze sekce 10.
Trvalá rozhraní označení nemají. Po náhradě musí grep na
Placeholder v kódu organismu vrátit prázdný výsledek a scénáře
SCN.13 až SCN.16 musí projít s výsledkem dodaným skutečným
bojem místo vstupu scénáře, hashe se při náhradě vědomě přepíšou
a vyjmenují.

| # | Zástupná část | Označení v kódu | Náhradní bod: co, modul a řez | Rozhraní, které zůstává |
| --- | --- | --- | --- | --- |
| Z1 | Průběh boje ve WF.Fight, pevný počet tiků bez výpočtu | `CombatPlaceholderWorkflow`, `CombatPlaceholderConfiguration.DurationTicks`, TODO Z1 | Kola boje M11 `boj` v řezu boje a zdraví: iniciativa, útok, obrana, zranění | Vstup `CombatStarted`, kroky WF.Fight podle X8, konec výsledkem `CombatOutcome`, držení proti kadenci a L3 |
| Z2 | Výsledek boje dodaný zvenku scénářem | `CombatPlaceholderOutcome` jako vstup zahájení, TODO Z2 | Výsledek odvozený z kol M11 a životů M12 `zdravi` v řezu boje a zdraví | Hodnoty `CombatOutcome` a jejich význam pro lov, krmení a návrat, důvody ukončení v logu |
| Z3 | Zabití kořisti v lovu bez životů, mrtvola ohlášením usmrcení jako dnes | komentář TODO Z3 u `AdvanceCatch` a cesty uloveni, bez nového typu | Smrt kořisti z životů M12, mrtvola přes zobecněnou službu smrti v řezu boje a zdraví | TR.Hunt.46, cesta boj_vysl, uloveni, ulovek, mrtvola jako zdroj a krmení po úlovku |
| Z4 | Spor o mrtvolu jako napadení a zástupný boj, vítěz bez zranění | scénářový vstup výsledku, TODO Z4 v testu a plánu | Spor skutečným bojem dvojice M11 a M12, zranění a útěk z prahu životů | Přerušení Feed, mrtvola ve světě, převzetí vítězem přes L3, žádná výlučnost |
| Z5 | Délka boje a pauza po boji jako pevné pracovní hodnoty | `CombatPlaceholderConfiguration`, TODO Z5 | Délka z kol M11, pauza a práh útěku z konfigurace druhu a životů M12 | Místo parametrů v konfiguraci činností, validace při konstrukci, důvod pauzy v logu |

Co zástupné není a náhrada to nemění: mechanismus přerušení
a odloženého záměru, vstup do WF.Fight a jeho kroky, TR.Hunt.46,
důvody ukončení, log událostí boje, převzetí mrtvoly přes L3
a scénáře SCN.13 až SCN.16 jako aserce přerušení a návratu.

## 6. Návrh zástupné verze

### 6.1 Vstup boje a výsledek zvenku

`NotifyEvent` dnes unese jen druh události, id cíle a důvod
ukončení. Zástupná verze potřebuje navíc protivníka a výsledek.
Návrh podle R6P-01: nová metoda na `IDecision` jako trvalý vstup
boje, například `NotifyCombatStarted(tick, opponentId, outcome)`,
kde `outcome` je ZÁSTUPNÝ vstup scénáře typu
`CombatPlaceholderOutcome` a po náhradě Z2 parametr zmizí
a výsledek dodá M11. Alternativa rozšířit `NotifyEvent` o další
volitelné parametry plán nedoporučuje, signatura by nesla
zástupnost v trvalém rozhraní a hashe logu by se měnily dvakrát.

Výsledek `CombatOutcome` je trvalý výčet hodnot: `OpponentKilled`,
`OpponentFled`, `SelfFled`, `Disengaged`. Hodnota `SelfKilled`
se v zástupné verzi nezavádí, smrt z boje je mimo rozsah a výčet
se při náhradě rozšíří na konci. Zástupný vstup scénáře volí
z těchto hodnot, význam pro lov a návrat je stejný jako po
náhradě.

### 6.2 Přerušení a držení boje

Nové chování při zahájení boje:

- Běžící záměr se přeruší s důvodem `CombatStarted`, uloží se
  jako odložený včetně cíle a skóre, stejně jako při L2. Platí
  pro Feed, Rest, Escape, Eat, Drink, Idle i Hunt mimo krok boje.
  Výjimka: běžící Hunt ve kroku ST.Hunt.boj se nepřerušuje, boj
  je jeho součástí a výsledek dodá vstup lovu podle 6.3.
- M06 vstoupí do záměru ACT.Fight s cílem protivníka a workflow
  WF.Fight. Kandidáti L3 se během boje nesestavují, kadence ani
  Detected boj neshodí, stejně jako držený lov. L2 vynucený Rest
  boj nepřeruší, kolaps ano, tvor v boji ve stupni Collapsed boj
  vzdá výsledkem `SelfFled` a padne do L2. Druhý `CombatStarted`
  během boje se podle R6P-05 odmítne a zaloguje, nepřepíše běžící
  boj ani odložený záměr.
- Po skončení zástupného boje M06 rozhodne znovu v témže tiku.
  Odložený záměr vstupuje jako kandidát Deferred a vyhraje, jen
  když je pořád přípustný a skóre stačí. Obnova od přerušeného
  kroku se nezavádí, stejně jako u L2. Feed se tak vrátí
  k mrtvole přes L3, když mrtvola existuje a hlad trvá.
- Útěk jako výsledek `SelfFled` vede po boji do rozhodování,
  kde L1 Escape nastane jen z vnímané hrozby podle dnešních
  pravidel. Zástupná verze útěk sama nespouští bez Detected,
  aby se neměnila pravidla L1.

### 6.3 Zástupné workflow a lov

WF.Fight kroky Start, React, Evaluate, Combat a Done podle X8 se
provádějí jako řetěz v tiku zahájení až do kroku Combat. Krok
Combat trvá `DurationTicks` tiků, PRACOVNÍ 30, pak Done
s výsledkem ze vstupu. Tiché tiky kroku Combat se nelogují jako
přechody, log nese zahájení, přerušení a konec s výsledkem,
stejný důvod jako u lovu. Únava se zástupným bojem nemění
a Safety se nezvyšuje, obojí patří skutečnému boji a zranění,
zástupná verze si je nevymýšlí.

Lov: výpad a dostižení místo okamžitého úlovku vstoupí do kroku
ST.Hunt.boj a čekají pevný počet tiků na výsledek ze vstupu lovu.
Konfigurace scénáře nebo rigu dodá výsledek pro daný lov, výchozí
hodnota pro stávající testy je podle R6P-03. Výsledky:

- `OpponentKilled`: boj_vysl, uloveni, ulovek jako dnes, mrtvola
  ohlášením usmrcení, hlad klesá až krmením. ZÁSTUPNÉ Z3.
- `OpponentFled`: TR.Hunt.46 do pauzy, důvod ukončení
  `PreyEscapedCombat` jako nová hodnota `CompletionReason`
  na konec výčtu, pauza lovu podle R6P-04.
- `SelfFled` a `Disengaged`: pauza a důvod `HuntGivenUpCombat`,
  lovec pak rozhoduje znovu, žádný okamžitý nový lov.

### 6.4 Krmení a převzetí mrtvoly

Vlk A se krmí z mrtvoly, vlk B ho napadne. Feed vlka A se přeruší
a odloží, mrtvola zůstává ve světě beze změny. Po zástupném boji
vítěz rozhodne znovu a mrtvolu najde jako kandidáta Feed přes L3,
poražený stejně podle skóre a přípustnosti. Žádná výlučnost,
žádný zábor, R5-07 trvá. Scénář ověří obě větve výsledku, vítěz
i poražený se umí ke krmení vrátit, když skóre stačí, a neumí,
když mrtvola mezitím zmizí nebo hlad klesl.

## 7. Kontrakty a nová API

Signatury jsou NÁVRH v duchu ZASADY_API: nové veřejné členy patří
do rozhraní, ne na konkrétní třídu, konfigurace je data, krok
workflow bez alokací, žádné `IEnumerable` v kroku. Nové názvy
typů anglicky, zástupné části nesou Placeholder.

- `CombatOutcome` trvalý výčet výsledku boje, hodnoty podle 6.1.
- `CombatPlaceholderOutcome` ZÁSTUPNÝ vstup scénáře Z2, nebo
  přímo `CombatOutcome` jako vstup podle R6P-01. Plán doporučuje
  samostatný zástupný typ, aby grep na Placeholder našel i vstup
  a náhrada Z2 byla vidět jako smazání typu.
- `CombatPlaceholderConfiguration` ZÁSTUPNÁ konfigurace Z1 a Z5:
  `DurationTicks` a pauza po boji v lovu, validace vždy při
  konstrukci, i když se boj neprovádí, vzor parametrů lovu.
- Metoda zahájení boje na `IDecision` podle 6.1, trvalé rozhraní
  se zástupným parametrem výsledku. Po náhradě Z2 parametr zmizí,
  metoda a její význam pro přerušení zůstávají.
- Důvody ukončení `PreyEscapedCombat` a `HuntGivenUpCombat`
  na konec `CompletionReason`, číselné hodnoty stávajících se
  nemění, hashe bez boje zůstávají.
- Žádný nový modul, žádné klíče stavu navíc mimo stávající
  odložený záměr a krok workflow. Stav zástupného boje, tedy
  zbývající tiky a výsledek, drží provádění činností a musí
  přežít export a import, jinak obnova uprostřed boje změní
  výsledek. Klíče, pokud vzniknou, nesou Placeholder v názvu
  a po náhradě zmizí s DEV záznamem, žádný mrtvý klíč.
- Povrch API roste o asi 3 typy. Výčet v ZASADY_API se aktualizuje
  v 6C včetně označení, které typy jsou zástupné a zmizí.

## 8. Výslovně odloženo

Do řezu boje a zdraví podle sekce 12: moduly M11 a M12, kola
a vzorce, zdraví, zranění a smrt, Péče o tělo a léčení, spor
o mrtvolu skutečným bojem, orchestrace dvojice, situační bonusy,
práh útěku z životů, kalibrace parametrů boje.
Mimo dráhu M06: kalibrace úspěšnosti lovu, integrace do Godotu
a serveru, produkční svět, sociální osa, paměť a hledání zdrojů,
fasáda API a přejmenování `IPotreby` a `IVyziva`.

## 9. Rozdělení a pořadí commitů

Jedna větev `m06-rez-6`, fáze 6A, průběžný audit, 6B, 6C
a závěrečný audit. Rozsah je malý, ale fázování drží stejný důvod
jako u řezů 4 a 5: mechanismus přerušení musí být ověřený sám,
než se na něj naváže lov a krmení, jinak se chyby přerušení
a chyby integrace hledají najednou. Každá fáze samostatně zelená
včetně kontroly shody diagramů. Pokud 6A projde bez nálezů,
6B a 6C může audit spojit, rozhodnutí auditu, ne plánu.

### 9.1 Fáze 6A: mechanismus přerušení a zástupné workflow

1. Typy `CombatOutcome`, `CombatPlaceholderOutcome`
   a `CombatPlaceholderConfiguration` s validací, metoda zahájení
   boje na `IDecision`, DEV záznam zástupné verze.
2. Přerušení v rozhodování: uložení odloženého záměru, vstup do
   WF.Fight, držení proti kadenci a L3, odmítnutí druhého boje,
   návrat po boji, log zahájení, přerušení a konce.
3. Zástupné provádění WF.Fight na pevný počet tiků, stav přes
   export a import, alokace kroku 0 B.
4. Jednotkové testy přerušení Feed, Rest, Escape, Eat a Idle,
   návrat odloženého kandidáta, kolaps během boje. Průběžný
   audit po 6A jako skutečná brána před integrací.

### 9.2 Fáze 6B: integrace do lovu a krmení

1. Lov přes zástupný boj: ST.Hunt.boj na pevný počet tiků,
   TR.Hunt.46, důvody `PreyEscapedCombat` a `HuntGivenUpCombat`,
   pauza, přepis dotčených testů lovu s vyjmenovanými hashi.
2. Krmení přerušené bojem a převzetí mrtvoly vítězem přes L3,
   návrat poraženého podle skóre.
3. Validace složení: prováděný Fight a Hunt se zástupným bojem
   vyžadují konfiguraci zástupného boje, chyba při konstrukci,
   ne za běhu. Seznam dotčených rigů grepem, úprava v jednom
   commitu.

### 9.3 Fáze 6C: scénáře, diagramy a dokumentace

1. Scénáře SCN.13 až SCN.16 podle sekce 10.2, determinismus
   hashem celého logu, tik 1000 entit s krokem zástupného boje.
2. Grafy jelena a vlka rozšířené o WF.Fight a TR.Hunt.46,
   generátor, kontrola shody a negativní mutace. Zástupnost
   vidět v popisu uzlu grafu.
3. Srovnání specifikace: M06 podle skutečného chování, X8
   a X12 DEV záznamy zástupné verze, ZASADY_API povrch
   s označením zástupných typů. Štítky v1 boje se nemění na
   hotové, ACT.Fight zůstává castecne do řezu boje a zdraví.
4. Sekce stavu po auditu v tomto plánu a verdikt uzavření dráhy
   M06 jako rozhodovacího systému.

### 9.4 Pravidla práce na větvi

Malé commity po logických celcích, zprávy česky bez diakritiky.
Každá zástupná část označená podle sekce 5 v kódu, testech
i dokumentaci. Žádné mrtvé klíče, žádné nové české názvy typů,
Mermaid jen přes generátor, stávající testy a goldeny se mění jen
vyjmenovaně v sekci 10.3 a po schválení plánu. Po každé fázi plné
testy, kontrola shody a vlastní audit podle checklistu. Merge do
main jen se souhlasem Jana po auditu.

## 10. Testy, odchylky a kritéria

### 10.1 Jednotkové testy 6A a 6B

- Přerušení: zahájení boje přeruší Feed, Rest, Escape, Eat
  a Idle, odložený záměr se uloží včetně cíle, držený boj
  kadence ani Detected neshodí, L2 boj nepřeruší, kolaps ano,
  druhý boj se odmítne a zaloguje.
- Návrat: po boji odložený kandidát vyhraje i prohraje podle
  skóre a přípustnosti, mrtvola mezitím zmizelá návrat ke krmení
  zruší, hlad kleslý pod práh stejně.
- Zástupné workflow: délka v ticích přesně podle konfigurace,
  výsledek ze vstupu se zapíše do logu a důvodů ukončení,
  export a import uprostřed boje dá stejný konec a stejný hash.
- Lov: kořist zástupně zabita a mrtvola vznikne, kořist uteče
  živá přes TR.Hunt.46 do pauzy, lovec uteče do pauzy, hlad
  úlovkem neklesne ani v zástupné verzi.
- Krmení: přerušení Feed bojem, mrtvola ve světě zůstává, vítěz
  se krmí přes L3, poražený se vrátí, jen když skóre stačí.
- Validace: neplatná délka a pauza selžou při konstrukci,
  prováděný Hunt a Fight bez konfigurace zástupného boje selžou
  při konstrukci.
- Alokace kroku zástupného boje 0 B se sinkem i bez, ověřeno
  měřením ustáleného kroku jako u lovu a krmení.
- Označení: grep na Placeholder najde přesně části Z1, Z2 a Z5
  a TODO Z1 až Z5, žádná zástupná část bez označení.

### 10.2 Scénáře 6C

- SCN.13 Kořist uteče z boje živá: vlk výpadem zahájí zástupný
  boj s laní, výsledek `OpponentFled`, TR.Hunt.46, pauza lovu,
  vlk bez mrtvoly a hlad neklesl, laň pokračuje vlastním
  rozhodováním.
- SCN.14 Úlovek zástupným bojem: výsledek `OpponentKilled`,
  mrtvola vznikne dosavadní cestou, vlk přejde na Feed a hlad
  klesá krmením. Navazuje na SCN.08 a SCN.10.
- SCN.15 Přerušení krmení a převzetí: vlk A se krmí z mrtvoly,
  vlk B ho napadne, Feed se přeruší a odloží, vítěz se krmí,
  poražený po boji rozhodne znovu a mrtvola se dělí bez
  výlučnosti.
- SCN.16 Boj z Restu a návrat: spící zvíře napadeno, Rest
  přerušen a odložen, zástupný boj skončí útěkem obránce,
  obránce rozhodne znovu a Rest se vrátí jako kandidát, jen
  když únava a skóre stačí. Žádné zranění ani léčení se
  nespustí, zástupná verze je nemá.
- Každý scénář: log aserce přechodů a událostí, hash celého logu
  stejný ve dvou bězích, výsledek boje jako vstup scénáře
  označený v testu jako zástupný.

### 10.3 Dopad na existující testy

- Testy lovu řezu 4 a scénáře SCN.08 a SCN.09 počítají s úlovkem
  dostižením v témže tiku. Po 6B lov čeká v kroku boje pevný
  počet tiků, trajektorie a hashe se změní i při výsledku
  `OpponentKilled`. Rigy se doplní o konfiguraci zástupného boje
  a výsledek, scénáře se přepíšou na cestu přes boj, ne na
  oslabené aserce. Seznam se v 6A ověří grepem na prováděný Hunt
  a vyjmenuje v commitu integrace.
- Testy krmení SCN.10 až SCN.12 vznikají mrtvolu přes
  `TryReportKill` a loví jen tam, kde scénář loví. Přímé vytvoření
  mrtvoly ve stubu zůstává pro testy krmení bez lovu.
- Testy `NotifyEvent` s CombatStarted dnes čekají přepočet. Nově
  zahájení boje jde novou metodou a čeká přerušení a WF.Fight,
  záznam události v logu se rozšíří o výsledek na konci boje.
- Katalog a tabulka přechodů: počty řádků a grafů se změní
  o TR.Fight a TR.Hunt.46, kontrola shody a její self-test se
  aktualizují.
- Výčet `CompletionReason` roste na konci, číselné hodnoty
  stávajících se nemění, hashe bez boje zůstávají.

### 10.4 Odchylky proti specifikaci (DEV k zápisu v řezu 6)

Číslování od DEV.167, konečné číslo určí implementace podle
stavu X12:

- DEV.167 boj jako zástupná akce podle rozhodnutí Jana
  2026-12-14, tabulka zástupných částí Z1 až Z5 a náhradních
  bodů v tomto plánu sekce 5, skutečný boj až řez boje a zdraví
  s M11 a M12.
- DEV.168 výsledek boje dodaný zvenku scénářem, žádná kola,
  vzorce, zdraví ani zranění v řezu 6.
- DEV.169 délka zástupného boje a pauza po boji jako pracovní
  hodnoty konfigurace, kalibrace až se skutečným bojem.
- DEV.170 obnova po boji přes odloženého kandidáta, ne od kroku,
  uzavření OPEN.07 pro zástupnou verzi, po náhradě platí dál.
- Uzavření DEV.132 provedením TR.Hunt.46 bez nového čísla.
- Štítky v1 ACT.Fight a WF.Fight zůstávají castecne, srovnání
  až v řezu boje a zdraví, ne v tomto řezu.

### 10.5 Akceptační kritéria (definice hotovosti)

- Všechny fáze zelené: plné testy, kontrola shody diagramů,
  alokace kroku zástupného boje 0 B, tik 1000 entit s krokem
  boje pod 2,5 ms se sinkem i bez.
- Scénáře SCN.13 až SCN.16 procházejí s hashem logu ve dvou
  bězích a ověřují přerušení a návrat, ne výsledek boje.
- Každá zástupná část označená Placeholder, TODO a DEV podle
  sekce 5, grep na Placeholder odpovídá tabulce, žádný mrtvý
  klíč, žádný nový český název typu, povrch API vyjmenovaný
  v ZASADY_API včetně zástupných typů.
- Plán má sekci stavu po auditu a verdikt, co zbývá do řezu
  boje a zdraví. Merge jen po auditu a souhlasu Jana.

## 11. Návrhy k rozhodnutí Jana R6P-01 až R6P-06

Každá položka: varianty, doporučení a zdůvodnění. Doporučení
není rozhodnutí, dokud ho Jan nepotvrdí. Technické věci mimo
tuto tabulku rozhoduje plán.

| ID | Otázka | Varianty | Doporučení |
| --- | --- | --- | --- |
| R6P-01 | Tvar vstupu výsledku zvenku | A nová metoda zahájení boje na IDecision se zástupným typem výsledku; B rozšířit NotifyEvent o volitelné parametry; C výsledek v konfiguraci činností | **A**: zástupnost je vidět v typu a po náhradě Z2 parametr zmizí, B nese zástupnost v trvalé signatuře a C neumí výsledek pro konkrétní boj |
| R6P-02 | Výsledky zástupného boje | A OpponentKilled, OpponentFled, SelfFled, Disengaged bez smrti tvora; B i SelfKilled jako vstup scénáře; C jen vítězství a prohra | **A**: prohra bez zdraví znamená útěk nebo vzdání, B by zavedla smrt bez M12 a mrtvolu mimo lov, C nestačí pro TR.Hunt.46 a návrat |
| R6P-03 | Výchozí výsledek lovu pro stávající testy | A OpponentKilled jako výchozí, scénáře útěku výsledek volí výslovně; B výsledek povinný v každém rigu lovu | **A**: stávající testy lovu projdou cestou přes boj s nejmenší změnou, B je čistší, ale přepíše všechny rigy najednou |
| R6P-04 | Pauza po boji v lovu | A pauza po útěku kořisti i po útěku lovce; B pauza jen po útěku kořisti; C bez pauzy | **A**: stejná logika jako vzdání honu, důvody se rozliší v logu, délka PRACOVNÍ jako pauza po vzdání |
| R6P-05 | Druhý CombatStarted během boje | A odmítnout a zalogovat, běžící boj i odložený záměr zůstávají; B přerušit boj novým bojem; C fronta bojů | **A**: v1 je dvojice a zástupná verze nemá stav pro více protivníků, B a C patří řezu boje a zdraví |
| R6P-06 | Délka zástupného boje | A 30 tiků pevně z konfigurace; B 10 tiků; C délka podle výsledku | **A**: dost dlouhá na ověření držení proti kadenci a přerušení, C by předstírala model boje, který zástupná verze nemá |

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
| R6-08 | Obnova činnosti po boji, OPEN.07 | zástupná verze rozhoduje R6P a DEV.170, po náhradě platí dál |
| R6-09 | Situační bonusy, OPEN.31 | řez boje a zdraví, M11 |
| R6-10 | Pauza a důvody po boji v lovu | zástupná verze R6P-04, kalibrace se skutečným bojem |
| R6-11 | Smrt a mrtvola mimo lov | řez boje a zdraví, zobecněná služba smrti |
| R6-12 | Spor o mrtvolu skutečným bojem | zástupná verze přerušení a převzetí, skutečný spor řez boje a zdraví |
| R6-13 | Zranění a Péče o tělo | řez zdraví včetně R5-53 |
| R6-14 | Únava z boje, ActivityKind.Combat | řez boje a zdraví, zástupná verze únavu nemění |

Rozpory specifikace z původní verze plánu trvají a zástupná verze
je neřeší ani nezametá: délka kola proti tiku, vzorce čísel
souboje, životy bez vzorce, orchestrace dvojice, dva moduly M12
a štítky v1 obecného Fight. Všechny patří řezu boje a zdraví.

## 13. Rizika (checklist auditu plánu)

| Riziko | Kde | Ošetření |
| --- | --- | --- |
| Zástupná část bez označení se stane trvalou | 5, 10.1 | Placeholder v názvu, TODO s náhradním bodem, DEV, grep v akceptaci |
| Výsledek zvenku se zapeče do rozhodování | 6.1, Z2 | samostatný zástupný typ, po náhradě parametr zmizí, rozhraní přerušení zůstává |
| Přerušení bojem rozbije držení lovu a odložený záměr | 6.2 | výjimka pro Hunt v kroku boje, testy přerušení všech činností |
| Zástupný boj nafoukne rozsah o poloviční zdraví | 4.3, 8 | výslovný zákaz, konfigurace jen délka a pauza, průběžný audit |
| Stávající testy lovu se přepíšou tiše | 10.3 | seznam grepem v 6A, hashe vyjmenované v commitu integrace |
| Stav boje nepřežije export a import | 7 | klíče s Placeholder, test obnovy uprostřed boje a hashe |
| Alokace v kroku boje a logu | 6.3, 10.1 | pevný počet tiků bez výpočtu, měření 0 B se sinkem i bez |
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
