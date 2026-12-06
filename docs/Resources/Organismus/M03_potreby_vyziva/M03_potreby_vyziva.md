# M03 Fyziologie, potřeby (fyzické i mentální), výživa — `potreby`, `vyziva`

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). Přepracováno do stejné struktury jako [M01](../M01_identita/M01_identita.md) a [M02](../M02_telo_atributy/M02_telo_atributy.md) dne 2026-12-06 (Willage-ideas, větev `organismus-m03-docs`). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`). Kód: identifikátory anglicky, popisy a XML dokumentace česky. Starý podrobný model je dole jako historický.

## Účel

Uložené stavy potřeb a jejich růst (`potreby`), co a jak entita přijímá (`vyziva`). Potřeby mají dvě skupiny, **fyzické** a **mentální** (doplněno 2026-12-05, Jan), se stejnou mechanikou (uložená hodnota 0–100, sazba růstu / poklesu, vstup do vzorce priority), takže rozhodování (M06) je nerozlišuje. **Únava** se od těchto potřeb liší: ukládají se body únavy a stupeň i postihy se dopočítávají (viz sekce Únava), není to škála 0–100.

První verze (Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M03 varianta a, t16u), bod 1): hlad, žízeň, body únavy se sprintovým zásobníkem, potřeba `Bezpeci` a slot `SocialContact`; bez samostatné hodnoty `Sleep`, bez `Energy` / `Nutrition` / `MaxEnergy` / `Hydration`, bez tepla a hygieny; jídlo a pití snižují hlad a žízeň okamžitě, bez zásobníku trávení (odsouhlaseno t1287u).

## Povinnost modulů

- `potreby`: **návrh, čeká na potvrzení:** povinné pro tvory, kteří žijí v čase a potřebují potravu, vodu a odpočinek (všechny první entity: laň, zajíc, vlk, vesničan; v `Organismus.md` je ve sloupci „První“ **ano**). Entita bez potřeb (příklad: kámen, golem) je nemusí mít; moduly, které je vyžadují (`vyziva`, `rozhodovani`), by se pak neskládaly.
- `vyziva`: **návrh, čeká na potvrzení:** volitelná. Vyžaduje `potreby` (příjem mění hlad a žízeň); sliz může mít `potreby` bez `vyziva`, opačně to smysl nemá (odsouhlaseno t1316u, příklad v [Organismus.md](../Organismus.md#hierarchie-oblast-modul-datový-blok-rozhraní)).

Pravidlo kontroly povinných závislostí při načtení druhu je odsouhlasené (2026-12-06, Jan, rozhodnutí předané Willage-managerem ve skupině Willage); co přesně je povinné pro tento modul, viz „Závislosti a časování“ níže.

## Definice (druh) — `potreby.definice`

**Návrh, čeká na potvrzení** (pracovní id z podrobného modelu, doplněno o únavu a sprint; jednotky a rozsahy jsou pracovní):

| Pole | Význam | Pracovní id v kódu |
| --- | --- | --- |
| profil potřeb | které potřeby druh má aktivní a s jakou důležitostí a citlivostí (katalog, ne enum; váhy potřeb drží `NeedProfile` v M03, ne M07; odsouhlaseno 2026-12-06, t16u, bod 13) | `NeedProfile` (záznam `NeedId`, `Importance`, `Sensitivity`, `IsActive`) |
| sazba hladu | základ a přírůstek při aktivitě `A = 1`, body stupnice 0–100 za herní hodinu | `BaseHungerRate`, `ActivityHungerRate` |
| sazba žízně | totéž pro žízeň | `BaseThirstRate`, `ActivityThirstRate` |
| sazby únavy | body únavy za herní hodinu podle způsobu činnosti (klid, běžná činnost, těžká práce, běh, bdění v noci) a rychlost vracení při odpočinku a spánku | `FatigueRates` (množina podle úrovně činnosti), `RestRecoveryRate`, `SleepRecoveryRate` |
| sprintový zásobník | velikost krátkého zásobníku výdrže a rychlost jeho obnovy | `SprintStaminaMax`, `SprintRecoveryRate` |
| prahy štítků | hranice šesti pásem `HungerLevel` a `ThirstLevel`, jen štítky bez důsledků (odsouhlaseno 2026-12-06, t16u, bod 12) | `HungerLevelThresholds`, `ThirstLevelThresholds` |
| sazby potřeb `Bezpeci` a `SocialContact` | růst z podnětu a pokles v klidu (odsouhlaseno 2026-12-06, t16u, body 9 a 10) | `SafetyGrowthRate`, `SafetyDecayRate`, `SocialContactGrowthRate` |

Sazby druhu jsou **základ × modifikátor** (odsouhlaseno t1287u: sazby potřeb = základ druhu × modifikátory, aktivita, později hmotnost). Efektivní profil = `base × modifier` (případně absolutní přepis), uložený nebo dopočítaný při načtení druhu. Sazby hladu a žízně: Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M03 sazby a sprint, t17u), body 1 a 2: základ je referenční člověk (násobek 1,0), ostatní tvorové jsou jeho násobky a ladí se jen lidský základ; čísla viz „Hlad a žízeň“. Podklad: „časem to budeme muset vybalancovat vzhledem k referenčnímu hráči až se vytvoří“ (Jan → Willage-source, t14u). Šablony základu podle `DietType` / velikosti zatím nejsou. Sazby únavy jsou z [D3, s. 77] v herním čase. Kapacita zásobníku trávení a denní potřeby energie a vody patří do `vyziva.definice`.

## Genetika (individuální korekce) — `potreby.genetika`

Zatím prázdný slot (vzorec dědičnosti je odložen). **Návrh, čeká na potvrzení:** násobiče sazeb (např. rychlejší metabolismus, `MetabolismMult`).

## Instance (herní data jedince) — `potreby.instance`

Odsouhlaseno 2026-12-05 (Jan, t1319u): `potreby` vlastní **hlad, žízeň, body únavy a potřebu `Bezpeci`**; jen tento modul je ukládá a mění. Ostatní moduly je čtou přes rozhraní, nebo vyvolají definovanou operaci (např. `PridejUnavu(body)`, v kódu `AddFatigue`).

**Návrh, čeká na potvrzení** (pracovní id):

| Pole | Význam | Pracovní id v kódu | Uložení |
| --- | --- | --- | --- |
| hlad | 0–100, vyšší = naléhavější (stav ověřené simulace) | `Hunger` | uložená |
| žízeň | 0–100, vyšší = naléhavější | `Thirst` | uložená |
| body únavy | součet nasbíraných bodů únavy (ne škála 0–100; odsouhlaseno t1288u, t1292u, t1306u) | `FatiguePoints` | uložená |
| sprintový zásobník | krátký zásobník výdrže při sprintu (odsouhlaseno t1292u) | `SprintStamina` | uložená, přepočet líně podle času při dotazu (odsouhlaseno 2026-12-06, t16u, bod 7) |
| bezpečí | 0–100, vyšší = naléhavější; roste ze strachu (t1319u) | `Safety` | uložená |
| sociální kontakt | 0–100; jen druhy, které ho mají (stádové a vlk, t1287u); vlastní ho `potreby` (odsouhlaseno 2026-12-06, t16u, bod 10) | `SocialContact` | uložená |
| úroveň činnosti | `A` 0–1, uložená hodnota nastavená operací `ReportActivity` od volajícího (M06 / vstup hráče), platí do další změny (odsouhlaseno 2026-12-06, t16u, bod 6) | `ActivityLevel` | uložená |
| čas posledního přepočtu | herní tik posledního přepočtu jedince (odsouhlaseno 2026-12-06, t16u, bod 8) | `LastUpdateTick` | uložená |
| stupeň únavy | z `FatiguePoints` a vytrvalosti, 5 stupňů | `FatigueStage` | **dopočtený**, neukládá se |
| postihy z únavy | tabulka níže, podle stupně | `GetFatiguePenalty` | **dopočtené**, neukládají se (t1319u) |
| štítky hladu a žízně | pásma z čísla | `HungerLevel`, `ThirstLevel` | **dopočtené** |
| naléhavost potřeby | normovaná 0–1 pro `rozhodovani`; u únavy spojitě `min(1, FatiguePoints / (4 × vytrvalost))` (odsouhlaseno 2026-12-06, t16u, bod 4) | `GetUrgency` | **dopočtená** |

**Stres vlastní M10** (t1319u); tento modul ho nečte jako svou hodnotu a neukládá. Strach z vlka je emoce v psychice; potřeba `Bezpeci` z ní roste.

Z původního podrobného modelu v první verzi **nejsou**: `Appetite`, `Satiety`, `LastMealTime`, `Hydration`, `Energy`, `Nutrition`, `MaxEnergy`, `Sleep` jako samostatná hodnota, `DigestionState`, termoregulace, hygiena, vylučování, dýchání (odsouhlaseno 2026-12-06, t16u, bod 1). Zůstávají v podrobném modelu dole jako historické.

## Únava

Odsouhlaseno (Jan, t1288u, t1292u, t1306u, t1307u; podrobný text v „Odsouhlasená rozhodnutí“):

- ukládají se **body únavy**; stupeň a postihy atributů se dopočítávají;
- **vytrvalost = stupeň Odolnosti** (atribut, M02); jeden stupeň únavy má tolik bodů, kolik je vytrvalost; **upraveno t17u, bod 8:** humanoidi mají vytrvalost = Odolnost, zvířata mohou mít vlastní vytrvalost z DrD (volitelné pole druhu, když chybí, doplní se z Odolnosti); platí pro stupně únavy, naléhavost i sprint;
- 5 stupňů podle násobků vytrvalosti (tabulka níže);
- body ubírá běžná činnost pomalu, těžká práce a běh rychleji, bdění v noci; vrací spánek rychle, odpočinek pomalu;
- výdrž při sprintu je **samostatný krátký zásobník**, doplní se po chvíli klidu, při vyčerpání ubere bod únavy;
- simulace čte jen stupeň a body;
- postih se odečítá od **bonusu** atributu, inteligence nikdy neklesne pod 2 a tvorům s inteligencí 2 a méně únava inteligenci nesnižuje vůbec.

| Únava (× vytrvalost) | Stupeň (pracovní id) | Důsledek |
| --- | --- | --- |
| 0 – 1 | odpočatá (`Rested`) | bez postihu |
| více než 1 – 2 | unavená (`Tired`) | síla a obratnost −1; nesmí sprintovat |
| více než 2 – 3 | vyčerpaná (`Exhausted`) | síla a obratnost −2; inteligence −2; nesmí běžet ani sprintovat (poklus smí); nesesílá kouzla (ani z předmětů); nesoustředí vůli, nemeditují, nepoužívá mimosmyslové schopnosti |
| více než 3 – 4 | úplně vyčerpaná (`FullyExhausted`) | síla a obratnost −3; inteligence −2; charisma −2; jen se plazí (chůze s postihem −1) |
| více než 4 | vysílená (`Collapsed`) | omdlévá; bez cizí pomoci umírá během 1k6 hodin |

Anglická id stupňů jsou **návrh, čeká na potvrzení**; hranice a důsledky jsou odsouhlasené (t1306u). Omezení pohybu čte M05 `pohyb`, kouzla M16 `magie` (zatím odložena), mimosmyslové schopnosti M15. **Poklus a plazení** nemají ve výchozí sadě vlastní animaci; pokud ve hře zůstane stupeň „úplně vyčerpaná, jen se plazí“ (t1306u), plazení je herní mechanika. **Návrh Game Art Directora, čeká na potvrzení:** vesničan a skřet dostanou animaci plazení, zvířata (laň, zajíc, vlk) použijí pomalou chůzi se sníženým tělem. Poklus zůstává logický způsob namapovaný na chůzi. Viz [M05](../M05_pohyb/M05_pohyb.md).

**Inspirace z Dračího doupěte 1.6 (návrh, čeká na potvrzení; Jan 2026-12-06 schválil DrD 1.6 jako inspiraci, mechaniky a části tabulek smí být převzaty, ne jako rozhodnutí).** Willage-source našla hlavní tabulky únavy v Průvodci hrou pro pokročilé [D3, s. 77–78] (tištěné strany, ověřeno proti obrázkům stránek). Mezera „tabulky únavy v podkladech chybí“ tím odpadá. Jednotky délky (Odsouhlaseno 2026-12-06 (Jan, 1:1 s Willage-source, t10u)): sáh = 1 m, coul = 1 cm (Jan napsal „copul“, coul je náš výklad), míle = 1 km. Časové jednotky z [D3, s. 77]: **směna = 10 minut**, **kolo = 10 s** (60 kol = jedna směna). Čísla jsou vzor sazeb, ne k převzetí bez ladění.

**Sazby bodů únavy [D3, s. 77]** (odsouhlaseno 2026-12-06, t16u, bod 3; v herním čase):

| Činnost | Body únavy | Poznámka |
| --- | --- | --- |
| 2 hodiny procházky | 1 | — |
| 1 hodina chůze | 1 | — |
| ½ hodiny spěchu | 1 | — |
| 20 kol poklusu | 1 | stínová únava |
| 1 směna poklusu | 3 | stínová únava |
| 6 kol běhu | 1 | stínová únava |
| 1 směna běhu | 10 | stínová únava |
| 1 kolo sprintu | 1 | stínová únava |
| ¼ hodiny šplhu | 1 | — |
| 1 směna boje | 1 | včetně přestávek, PJ může upravit |
| 1 hodina fyzické práce | 1 až 3; těžká práce (`HeavyWork`) 2 | totéž; číslo 2 = střed rozsahu (odsouhlaseno 2026-12-06 (Jan ve skupině Willage, 01:50, „souhlas“ k dávce otevřených bodů zadání M03), bod 1) |
| 1 hodina psychické práce | 1 až 3 | stínová únava |
| 1 hodina průzkumu | 2 | totéž |
| 2 hodiny hlídky | 1 až 2 | — |
| cestování na jízdním zvířeti | zpravidla třetina únavy zvířete | M19 / M20, později |

Poklus, běh a sprint (a psychická práce) zanechávají **stínovou únavu**: po směně, v níž činnost nepokračuje, zmizí a zůstane jen čtvrtina bodů [D3, s. 77]. **Platí** (odsouhlaseno t16u, bod 7, varianta A; potvrzeno odsouhlaseno 2026-12-06 (Jan ve skupině Willage, 01:50, „souhlas“ k dávce otevřených bodů zadání M03), bod 3): body z těchto činností se vedou zvlášť a po směně (10 herních minut) bez nich z nich zbude čtvrtina. V kódu přijde jako malý krok hned po jádru M03. Doplňující sazby z příručky PJ [D1, s. 124–125] (výroba, soustředění na kouzlo, kouzlo nebo lektvar rychlosti zdvojnásobí výkon i únavu) zůstávají vedlejším vzorem; boj, práce a jízda jsou teď v [D3].

**Soulad se stupni t1306u [D3, s. 78].** Hranice stupňů a důsledek posledního stupně v t1306u mají teď zdroj: nad 1× vytrvalost unavená (nesmí sprintovat), nad 2× vyčerpaná (nesmí běžet ani sprintovat, poklus smí), nad 3× úplně vyčerpaná (jen plazení), nad 4× vysílená (omdlévá a bez pomoci umírá během 1k6 hodin). Postihy unavené a vyčerpané (síla a obratnost −1 / −2, inteligence −2 u vyčerpané, zákaz kouzel) se s t1306u shodují. **Odchylky, t1306u zůstává rozhodnutím:** u úplně vyčerpané má [D3] inteligenci −4, t1306u −2; plazení je v [D3] „procházka s postihem −1“ (nejpomalejší stupeň chůze), v t1306u „chůze s postihem −1“.

**Sprintový zásobník a sazba sprintu (odsouhlaseno 2026-12-06, t16u, bod 7; velikost t17u, bod 8).** Odsouhlasený model (t1292u) má samostatný krátký zásobník; při vyčerpání ubere bod únavy. [D3, s. 77] místo zásobníku účtuje 1 bod únavy za každé kolo sprintu a po směně bez sprintu nechá jen čtvrtinu (stínová únava). Zásobník zůstává (odsouhlaseno). Sazba z [D3] je vzor, jak dimenzovat zásobník; stínová únava podle [D3] platí (viz výše). Sazby chůze, práce a spánku se počítají v **herním čase** (jako ostatní potřeby); krátký zásobník obsluhuje honičku v reálném čase (t1273u). Odsouhlaseno 2026-12-06 (t16u, bod 7): zásobník + stínová únava podle [D3]; viz níže.

**Spánek a odpočinek [D3, s. 78]** (odsouhlaseno 2026-12-06, t16u, bod 14; nahrazuje kratší údaj z [D1, s. 124] a [D2, s. 85]):

- plný spánek trvá 8 hodin minus polovina bonusu Odolnosti (při postihu se polovina přičte, zaokrouhluje se nahoru); příklad z textu: odolnost 21, bonus +5, spánek 8 − 3 = 5 hodin;
- po plném spánku zmizí tolik bodů únavy, kolik je Odolnost (šířka jednoho stupně), a přibydou 2 životy (životy patří M12);
- poloviční spánek má poloviční účinek (polovina bodů, 1 život; bez meditace a zaostření vůle);
- odpočinek bez spánku se počítá napůl (10 hodin odpočinku = 5 hodin spánku);
- spát smí postava jednou denně, je-li aspoň unavená, dvakrát;
- po 24 hodinách bez spánku se nicnedělání počítá jako procházka.

Poslední dvě pravidla jsou odsouhlasená, ale v první verzi kódu se **odkládají** (chybí definice dne a „nicnedělání“); přijdou s M06 nebo M07 `rozvrh` (Jan vzal na vědomí 2026-12-06, dávka otevřených bodů zadání M03, bod 5).

Hlad a žízeň přidávají únavu a brání odpočinku beze změny: den bez pití +10 bodů a spánek únavu neubírá; v prvním týdnu bez jídla spánek ubere jen polovinu únavy, ve druhém nic, dál +2 body denně [D1, s. 126]; převzato (odsouhlaseno 2026-12-06, t16u, bod 14).

**Rozhodnuto k únavě (Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M03 varianta a, t16u)):**

- **Bod 3:** sazby únavy z [D3, s. 77] jsou výchozí `FatigueRates` v **herním čase** (1 hodina chůze = 1 herní hodina).
- **Bod 4:** stupeň = `FatiguePoints / vytrvalost`, hodnota přesně na hranici patří do nižšího stupně [D3, s. 78]; rozhraní nabízí i spojitou naléhavost `min(1, FatiguePoints / (4 × vytrvalost))`. U úplně vyčerpané zůstává inteligence −2 (t1306u), ne −4 z [D3].
- **Bod 5:** `potreby` ve stupni `Collapsed` jen hlásí stupeň a vyšle událost; omdlení a umírání řeší M12 (`zdravi` / `uroven_vitalita`). V první verzi se jen blokují činnosti, bez smrti. Hod 1k6 je deterministický ze seedu.
- **Bod 6:** `ActivityLevel` je uložená hodnota nastavená operací `ReportActivity` od volajícího (M06 / vstup hráče), platí do další změny. Bdění v noci jako data druhu `NightWakeFatigueMult` (0 pro noční druhy), bez závislosti na M07. Spánek a odpočinek jako operace `Sleep()` a `Rest()` podle [D3, s. 78].
- **Bod 7:** sprintový zásobník zůstává v M03, v sekundách sprintu (`SprintStaminaMax` druhu), počítaný líně podle času při dotazu; `pohyb` hlásí jen začátek a konec sprintu. Při vyčerpání 1 bod z `FatiguePoints`. Sazba 1 bod / kolo z [D3] slouží jako vzor velikosti zásobníku; stínová únava podle [D3] platí (potvrzeno odsouhlaseno 2026-12-06 (Jan ve skupině Willage, 01:50, „souhlas“ k dávce otevřených bodů zadání M03), bod 3); honička běží v reálném čase (t1273u), ostatní sazby v herním čase.
- **Bod 14:** spánek a odpočinek podle [D3, s. 78] (výše), vliv hladu a žízně na únavu podle [D1, s. 126] (sekce Hlad a žízeň).
- Vytrvalost zvířat (Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M03 sazby a sprint, t17u), bod 8; mění t1306u): humanoidi vytrvalost = Odolnost; zvířata vlastní číslo z DrD jako volitelné pole druhu (pracovní id `Endurance`, návrh), které se doplní z Odolnosti, když chybí. Laň 13 (jelen [D1, s. 124]), vlk 18 [D4, s. 152–153], zajíc v DrD není, tedy Odolnost 6; člověk 11, skřet 8 (Odolnost, M02 `905221b`). Vytrvalost platí pro šířku stupně únavy, naléhavost (bod 4) i sprint.
- **Bod 8 (t17u), výdrž sprintu:** `SprintStaminaMax` = 2 s × (vytrvalost + bonus Obratnosti) podle tabulky bonusů M02. Výsledek: člověk 22 s, skřet 16 s, laň 30 s, zajíc 18 s, vlk 40 s. Zásobník se plně obnoví po 2 minutách klidu (`SprintRecoveryRate` = `SprintStaminaMax` / 120 s). Síla patří do rychlosti (pohyblivost, M05), ne do výdrže. Vzorec je v datech druhu, ne v kódu.
- **Podklad pro M05 (ne rozhodnutí M03):** podle [D1, s. 132] má zvěř 2× delší výdrž jen v poklusu a běhu (poloviční únava), sprint stejně dlouhý jako člověk se stejnou vytrvalostí; šelmy mají 2× rychlejší sprint, ne delší výdrž; draci se neunaví; plazi a vodní tvorové neklušou, neběží ani nesprintují. Útěk podle [D4, s. 132] a [D2, s. 84] (zvěř utíká 2× déle, šelma má při útěku dvojnásobný bonus pohyblivosti) je jiné pravidlo. Pohyblivost postav = rasa + bonus Obratnosti + 2× bonus Síly [D2, s. 83]; u zvířat je pohyblivost i vytrvalost zapsaná přímo [D3, s. 78].
- Atributy pěti tvorů jsou testovací data (`905221b`, t17u, bod 6); hodnoty 33–40 validace zatím odmítá (t17u, bod 7).
- **Dávka otevřených bodů zadání M03 (odsouhlaseno 2026-12-06 (Jan ve skupině Willage, 01:50, „souhlas“ k dávce otevřených bodů zadání M03)):** 1) těžká práce `HeavyWork` 2 body za hodinu (střed [D3]); 2) bdění v noci +0,5 bodu za hodinu navíc k činnosti, jen u denních druhů (`NightWakeFatigueMult` 0 u nočních), opora [D3, s. 77–78]: hlídka 2 h = 1–2 body, nicnedělání po 24 h bez spánku = procházka; 3) stínová únava platí podle [D3] (viz výše), v kódu malý krok po jádru M03; 4) `DailyWaterNeedMl` je celková voda a `Eat` snižuje i žízeň podle vody v potravě; 5) pravidla „jednou denně“ a „nicnedělání jako procházka“ jsou v kódu odložená (na vědomí).
- Pravidlo „inteligence nikdy pod 2“ a jeho výjimka (t1306u, t1307u) uplatní fasáda entity při skládání výsledné hodnoty (M02, odsouhlaseno 2026-12-06). Tento modul dodá jen postihy z tabulky.

## Hlad a žízeň

Odsouhlaseno: hlad, žízeň, únava, `Bezpeci` jsou oddělené uložené veličiny (t1319u, t1287u); sazby jsou základ druhu × modifikátory (t1287u); časová škála 1 herní den = 24 reálných minut, `TimeScale = 60` ([TODODodo.md](../TODODodo.md)); do zavedení zásobníku trávení (s mrtvolou a kořistí) **jídlo snižuje hlad okamžitě** (t1287u). Orientace „vyšší = naléhavější“ je ověřená v simulaci ([Principy ze simulace](../Principy_ze_simulace.md)).

Mechanika (odsouhlaseno 2026-12-06, t16u, body 2, 8, 12, 14; pracovní id jsou návrh; `HungerState`, `ThirstState` z podrobného modelu zúžené na první verzi):

- Růst za herní čas: `dH/dt = BaseHungerRate + ActivityHungerRate · A`, stejně žízeň; hodnota se ořezává na 0–100. Výpočet běží podle uplynulého herního času (`LastUpdateTick`), ne podle počtu volání, takže kadence modulu mění jen náklad, ne výsledek. Offline dopočet stejnou funkcí s větším krokem (růst je lineární s ořezem, jde uzavřeným vzorcem).
- Příjem: operace `SatisfyNeed(Hunger, body)` a `SatisfyNeed(Thirst, body)`. Převod kJ a ml na body řeší `vyziva` přes `DailyEnergyNeedKJ` a `DailyWaterNeedMl`: sousto s energií rovnou denní potřebě sníží hlad o tolik bodů, kolik hlad přibude za herní den při průměrné aktivitě (jeden koeficient sváže reálná data s herní rychlostí).
- Štítky `HungerLevel` a `ThirstLevel` (šest pásem) jsou dopočtené, výpočty běží na čísle. Šest pásem (0–10, 11–30, 31–50, 51–70, 71–90, 91–100); Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M03 sazby a sprint, t17u), body 3 a 4: důsledek má v první verzi jen `Critical` (91–100), ostatní pásma jsou jen štítky a vstup do naléhavosti. 100 je herní `Critical`, ne smrt; smrt hladem a žízní v první verzi není, regenerace a poškození zdraví přijdou s M12.
- Vliv hladu a žízně na únavu (DrD 1.6 [D1, s. 126]: nedostatek jídla a vody únavu přidává a brání jejímu odbourání) je převzatý (odsouhlaseno 2026-12-06, t16u, bod 14): běží v pásmu `Critical` (91–100), počítá se za každý herní den v tom pásmu (t17u, body 3 a 4). Žízeň: den v `Critical` = +10 bodů únavy a spánek únavu neubírá. Hlad: první herní týden v `Critical` spánek ubere jen polovinu únavy, druhý nic, dál +2 body denně. Týdny hladu se počítají zvlášť po herních dnech.
- Žízeň má stejnou mechaniku jako hlad; `Hydration` (vodní bilance v ml) v první verzi není.

**Sazby hladu a žízně** (Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M03 sazby a sprint, t17u), body 1 a 2; tabulka Willage-source, `mechaniky/organismus-m03-potreby-vyziva-realne.md`, sekce „Herní sazby hladu a žízně“). Hodiny jsou herní, čas 0 → 100 při průměrné aktivitě bez příjmu jídla a vody (ani v potravě). Efektivní sazba = 100 / T bodů za herní hodinu; rozdělení na `BaseHungerRate` a `ActivityHungerRate` zatím není určené (návrh, čeká na potvrzení).

| Tvor | Hlad 0 → 100 (h) | Žízeň 0 → 100 (h) | Násobek času hlad / žízeň | Efektivní sazba hlad / žízeň (body / h) |
| --- | ---: | ---: | --- | --- |
| člověk (vesničan) | 48 | 24 | 1,0 / 1,0 (základ) | 2,08 / 4,17 |
| skřet | 48 | 24 | 1,0 / 1,0 | 2,08 / 4,17 |
| laň | 24 | 24 | 0,5 / 1,0 | 4,17 / 4,17 |
| zajíc | 16 | 24 | 1/3 / 1,0 | 6,25 / 4,17 |
| vlk | 96 | 24 | 2,0 / 1,0 | 1,04 / 4,17 |

Násobek je čas T proti člověku (stejně jako v podkladu Willage-source). Žízeň vlka 1,0× (24 h) podle t17u, bod 2 (Source navrhoval 36 h). Reálná reference (přežití, denní energie a voda) je v podkladu Willage-source a v tabulce níže; „zajíc skoro nepije“ a voda u laně a vlka plynou z vody v potravě přes bod 2, ne z pomalejší sazby. V jádře simulace jsou dosud jen provizorní testovací hodnoty společné pro všechny druhy (viz „Tabulka dat pěti referenčních tvorů“).

## Mentální potřeby

Odsouhlaseno 2026-12-05 (Jan, t1287u): mentální potřeby mají stejnou mechaniku jako fyzické; **zvěř má zatím `Bezpeci` (+ `SocialniKontakt` u stádových a vlka)**; preference jsou samostatný modul M07. Odsouhlaseno (t1319u): `Bezpeci` vlastní tento modul.

Rozhodnuto (odsouhlaseno 2026-12-06, t16u, body 9 a 10):

- `Safety` (`Bezpeci`): roste z emoce strach (M10), v klidu klesá. Když `emoce_nalada` není přítomna, hodnotu zvyšuje operace `RaiseSafety(points)` při hrozbě. `potreby` volitelně závisí na `emoce_nalada`; vliv hladu na stres si M10 bere z minulého kroku přes fasádu, bez formální závislosti `emoce_nalada` → `potreby`.
- `SocialContact` (`SocialniKontakt`): laň a vlk ano (laně ve skupinách, smečka); zajíc ne (typicky samotář). Vlastní ho `potreby` (stejná mechanika), roste mimo skupinu podle `socialni_vazby` (volitelná závislost); v první verzi jen slot pro laň a vlka.
- Další kandidáti zůstávají později jako data v katalogu, ne v první verzi: `Stimulace` / `Zvedavost`, `Pohodli` / `KlidMysli`; jen lidé a inteligentní tvorové `Soukromi`, `Uznani`, `Smysl`, `Vira` (kandidáty viz historický model dole).
- Vztah k náladě: potřeba je hnací hodnota, nálada (`emoce_nalada`, M10) je výsledný stav. Stres a štěstí vlastní M10, ne tento modul.

## Další potřeby podle odsouhlasení t1298u

Odsouhlaseno 2026-12-05 (Jan, t1298u): žádný samostatný modul. **Teplo a chlad** = potřeba v M03 (stejný mechanismus jako hlad; druh má rozsah snesitelných teplot, srst / oděv ho posouvá). **Hygiena** = potřeba v M03 (lidé silná, zvířata slabá). **Bolest** je součást `zdravi` v M12. První entity nic z toho nepotřebují; jako první přijde teplo a chlad spolu s počasím a ročními obdobími. V první verzi `potreby` tedy **nejsou**; zůstávají jako rezervované potřeby (pole v sekci „Chybějící parametry“).

Inspirace z DrD 1.6: nemoc z prochladnutí jako řetěz past na Odolnost, nachlazení → chřipka → zápal plic, kde riziko roste každým dnem v dešti nebo bez úkrytu a nemoc se léčí časem v suchu a teple [D1, s. 126–127]. Nemoc je stav zdraví (M12), expozice chladu patří k budoucí potřebě tepla a chladu v tomto modulu. Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M03 varianta a, t16u), bod 15: v první verzi se nezavádí; až s počasím a potřebou tepla a chladu vede expozici M03 a stavový automat nemoci M12 (`zdravi`).

## Definice (druh) — `vyziva.definice`

**Návrh, čeká na potvrzení** (pracovní id):

| Pole | Význam | Pracovní id v kódu |
| --- | --- | --- |
| druh stravy | `DietType` (`Herbivore`, `Carnivore`, `Omnivore`; další podle potřeby) | `DietType` |
| denní potřeba energie | referenční denní potřeba, podle které se převádí kJ z potravy na body hladu (odsouhlaseno 2026-12-06, t16u, bod 2) | `DailyEnergyNeedKJ` |
| denní potřeba vody | **celková** denní potřeba vody (pití i voda v potravě), podle ní se převádí ml na body žízně (odsouhlaseno 2026-12-06 (Jan ve skupině Willage, 01:50, „souhlas“ k dávce otevřených bodů zadání M03), bod 4) | `DailyWaterNeedMl` |
| kapacita zásobníku trávení | herní limit zásobníku (ne anatomický objem); až se zásobník zavede | `StomachCapacityKJ` |

Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M03 varianta a, t16u), bod 11: `DietType` je ve `vyziva.definice`; `preference` volitelně čte `vyziva` (dieta) a `potreby` (hlad); `vyziva` na `preference` nezávisí, chuť skládá rozhodování. Data potraviny (`FoodNutrition`: kJ na 100 g, živiny, `Jed*`, `Efekty`, kazivost) **nejsou stav organismu**; žijí na materiálu nebo části v [Spolecne / Výživa](../../Spolecne/Vyziva_PARAMETRY.md) a `vyziva` je při příjmu jen čte. `FoodPreferences` patří do M07 (t1287u).

## Genetika (individuální korekce) — `vyziva.genetika`

Zatím prázdný slot (vzorec dědičnosti je odložen). **Návrh, čeká na potvrzení:** násobič účinnosti využití potravy.

## Instance (herní data jedince) — `vyziva.instance`

V první verzi **žádný uložený stav** (odsouhlaseno 2026-12-06, t16u, bod 1) (příjem hned mění hlad a žízeň v `potreby`). Až se zavede zásobník trávení (s mrtvolou a kořistí, t1287u), přibude `DigestionState` (`RemainingEnergyKJ`, `RemainingNutrients`, `RemainingWaterML`, `DigestiveLoad`, `LastDigestionTime`; podrobně v historickém modelu dole) a štítek `DigestionStatus` (`Empty`, `Digesting`, `Full`). Zásobník je v [TODODodo.md](../TODODodo.md) odsouhlasen jako jednoduchý (jeden zásobník, bez orgánů); zavedení je odložené.

Příjem jídla a vody (převod odsouhlaseno 2026-12-06, t16u, bod 2; jména operací jsou návrh): operace `Eat(food, massKg)` a `Drink(volumeMl)`. Energie sousta = hmotnost × `EnergieKJ_100g` / 100; `vyziva` ji převede na body hladu podle `DailyEnergyNeedKJ` a zavolá `potreby.SatisfyNeed`. `Eat` snižuje i **žízeň** podle vody v potravě (hmotnost × podíl vody potraviny, převod podle `DailyWaterNeedMl`), takže zajíc na šťavnaté píci uhasí žízeň potravou (odsouhlaseno 2026-12-06 (Jan ve skupině Willage, 01:50, „souhlas“ k dávce otevřených bodů zadání M03), bod 4). Podíl vody potraviny je v datech potraviny (`FoodNutrition`). Jedovatost, efekty a kazivost jídla (`Jed*`, `Efekty`) v první verzi nepoužívá (odsouhlaseno 2026-12-06, t16u, bod 2); patří ke zdraví (M12) a Resources.

## Tabulka dat pěti referenčních tvorů

Plán tabulek pro referenční tvory z M01 a M02 (laň `Female`, zajíc `Male`, vlk `Female`, vesničan Tomáš `Male`, skřet Grak `Male`; id druhů `jelen_evropsky`, `zajic_polni`, `vlk_obecny`, `clovek`, `skret`). Stav: **kostra**. Hodnoty jsou jen tam, kde existuje zdroj nebo existující herní hodnota; jinak stojí „**chybí**“ a doplňuje se (kdo, viz „Co chybí a kdo to dodá“). **Nevymýšlejí se** reálná čísla. U skřeta (fantasy tvor) reálná data neexistují; jeho hodnoty mohou být jen herní návrh.

### Jak číst tabulky

- **Zdroj (reálný):** tvrzení z `Zivocichove/…/_PARAMETRY.md` v repu s odkazem na `ZDROJE.md` ([R31], [R32], [R54] = čísla v [ZDROJE.md](../../ZDROJE.md), jiné číslování než v M02). Nové reálné hodnoty (energie, voda, spánek) dodá Willage-source se zdrojem.
- **Herní hodnota:** hodnota pro hru. Dodává ji Jan; grafické a měřítkové podklady Game Art Director. Dokud ji nikdo neodsouhlasil, je to „návrh, čeká na potvrzení“.
- **Stav jádra simulace:** provizorní hodnota ze simulace (větev `sim-zver`, `cs/Willage.Sim/Data/profily/*.json` a testovací scény; viz [Principy ze simulace](../Principy_ze_simulace.md)). Podle `PROP_SIM_NPC` je **provizorní a čeká na Jana**, není to rozhodnutí ani biologický fakt.
- **Reálná reference od Willage-source (6. 12. 2026):** značky `[S1]` až `[S40]` odpovídají číslování zdrojů v podkladu `mechaniky/organismus-m03-potreby-vyziva-realne.md` (viz „Zdroje“). Reálná čísla jsou fakta ze zdrojů, **hodnota použitá jako testovací je vždy označena návrh**; kde se zdroje rozcházejí, jsou uvedeny vedle sebe a neslučují se. U skřeta (fantasy) jsou všechny hodnoty herní návrh bez zdroje.
- „**chybí**“ = v podkladech hodnota není a nevymýšlí se.

### Druh stravy, aktivní potřeby a denní rytmus

| Pole | laň (`jelen_evropsky`) | zajíc (`zajic_polni`) | vlk (`vlk_obecny`) | člověk (vesničan) | skřet (`skret`) |
| --- | --- | --- | --- | --- | --- |
| `DietType` | `Herbivore`: tráva, byliny, listy, výhonky, v zimě kůra [R31]; okus a dřevnatý okus v zimě [S13] | `Herbivore`: tráva, byliny, mladé obilí, v zimě kůra a větvičky [R54]; [S23], [S26] | `Carnivore`: specialista na kopytníky, příležitostně jiná kořist [R32] | `Omnivore` (**návrh**; smíšená strava druhu *Homo sapiens* [S40]; v `Zivocichove` ani Resources hodnota pro člověka není) | `Omnivore` (**návrh, bez zdroje**, herní) |
| fyzické potřeby (`Hunger`, `Thirst`, `FatiguePoints`) | ano (všichni, t1287u / t1319u) | ano | ano | ano | ano |
| `Safety` | ano (zvěř zatím `Bezpeci`, t1287u) | ano | ano | ano (**návrh**; zvěř má t1287u, člověk není jmenován) | ano (**návrh**) |
| `SocialContact` | ano: laně ve skupinách [R31], stádo (t1287u: stádové) | ne: typicky samotář [R54] | ano: smečka okolo 5 zvířat [R32] (t1287u: vlk) | **návrh** (u lidí rozhovor, t1287u neurčuje) | **návrh, bez zdroje** |
| další mentální potřeby | v první verzi ne | v první verzi ne | v první verzi ne | v první verzi ne (kandidáti viz Mentální potřeby) | v první verzi ne |
| aktivita podle Resources (pro bdění v noci, M07 `rozvrh`) | spíš soumrak a noc [R31] | soumrak a noc, ve dne v loži [R54] | spíš soumrak a noc [Resources, `VlkObecny`] | denní (**návrh**, vesničan v simulaci jí a spí podle denní doby) | **chybí** |

Denní a noční aktivita je důležitá pro pravidlo „bdění v noci přidává únavu“ (t1292u): u nočních druhů se neuplatní: `NightWakeFatigueMult` = 0 (odsouhlaseno 2026-12-06, t16u, bod 6).

### Čísla sazeb a zásobníků

| Pole (pracovní id) | laň | zajíc | vlk | člověk | skřet |
| --- | --- | --- | --- | --- | --- |
| hmotnost jedince pro orientaci (M02, testovací hodnota, **návrh**) | 120 kg | 4,0 kg | 30 kg | 81 kg | 70 kg (bez zdroje) |
| vytrvalost (t17u, bod 8; humanoidi = Odolnost `Toughness` M02, zvířata vlastní `Endurance` z DrD) | 13 [D1, s. 124] | 6 (Odolnost, v DrD není) | 18 [D4, s. 152–153] | 11 | 8 |
| hlad 0 → 100 (herní h; t17u, bod 1; rozdělení na `BaseHungerRate` a `ActivityHungerRate` zatím není) | 24 | 16 | 96 | 48 | 48 |
| žízeň 0 → 100 (herní h; t17u, body 1 a 2; `BaseThirstRate`, `ActivityThirstRate` zatím nerozdělené) | 24 | 24 | 24 | 24 | 24 |
| `FatigueRates`, `RestRecoveryRate`, `SleepRecoveryRate` | podle [D3, s. 77–78] pro všechny (t16u, body 3 a 14); druhové rozdíly zatím ne | totéž | totéž | totéž | totéž |
| `SprintStaminaMax` = 2 s × (vytrvalost + bonus Obratnosti) (t17u, bod 8); obnova plně za 2 min klidu | 30 s (13 + 2) | 18 s (6 + 3) | 40 s (18 + 2) | 22 s (11 + 0) | 16 s (8 + 0) |
| `DailyEnergyNeedKJ` (kJ / den; **návrh** testovací hodnota, vedle reálný rozsah) | **27 000**; reálně nesající laň 115–130 kg 26–28 MJ ME / den, v létě při laktaci 49 MJ [S14] | **3 200**; měření v zimě 3 165 kJ / den u zvířat kolem 3,78 kg [S24]; přepočet na 4,0 kg je jen návrh | **16 300**; odvozeno z 3,25 kg zvěřiny [S29] × 502 kJ / 100 g [S37]; vedle 5,58 kg / den ≈ 28 000 kJ [S30]; není to změřený výdej | **13 150**; EFSA 12,2 až 13,5 MJ pro BMI 22 [S2], přepočet [S4] na 81 kg a 1,78 m × PAL 1,8; těžký den PAL 2,0 14 610 kJ, PAL 2,10 15 340 kJ [S5] | **11 400** (herní návrh, **bez zdroje**; přepočet 70 / 81 z člověka) |
| `DailyWaterNeedMl` (ml / den, **celková voda** podle bodu 4 dávky otevřených bodů = pití + voda v potravě, bez metabolické vody; laň, zajíc a vlk (odsouhlaseno 2026-12-06 (Jan ve skupině Willage, 03:33, „ok“ k celkové vodě laň 12 000, zajíc 1 000, vlk 2 400 ml)), člověk a skřet **návrh** testovací hodnota; vedle reálný údaj) | **12 000**; přímé měření 12,0 l / den u laní 107 kg na letní pastvě [S41]; z toho ~10 000 ml z pastvy a ~2 000 ml pití (1,5–2,0 l [S17]); obrat 8–14 l [S19]; rozpor: na seně celkový příjem jen ~3,5–4,5 l, vyrovná `Eat` s podílem vody potravy | **1 000**; ~1 000 ml z 1,3–1,4 kg zeleně × 73 % vody [S23], pití 0 ml na šťavnaté potravě; přepočet obratu ~1 050 ml pro 4 kg [S42]; rozpor: při 0,6–0,8 kg čerstvé hmoty (Hell a Slamečka) jen ~0,5 l, sušina bojínku 27 % má jediný zdroj [S38] | **2 400**; celá z vody v 3,25 kg kořisti, zvěřina ≈ 73,6 % vody [S37], pití 0 ml, pije jen při půstu nebo v horku [S43]; v novém významu celkové vody ověřeno | **2 500** (celková voda, EFSA AI [S3]); vedle 3 700 ml (IOM / USA [S6]); při těžké práci více, jediný oficiální strop neověřen | **2 200** (herní návrh, **bez zdroje**) |
| `StomachCapacityKJ` (jen **návrh**; zásobník trávení je odložen, t1287u) | **4 500**; zlomek denní dávky jako jedna větší pastva, ne objem bachoru (~17,7 l u 120 kg [S20]) | **800**; hrubě ¼ denní dávky, žaludek nebyl měřen | **27 600**; 5,5 kg × 502 kJ / 100 g; NPS 15 až 20 % hmotnosti najednou [S29], žaludek 7–9 kg [S32], až 10 kg [S31] | **6 000**; ≈ 1,4 kg smíšeného jídla, žaludek 1 000–1 500 ml, sousto po hladovce 1 378 g, maximum 1 700 g [S9] | **5 000** (herní návrh, **bez zdroje**) |
| doba přežití bez potravy (s vodou; reference pro ladění, **ne herní hodnota**) | **chybí** | **chybí** | několik dní až týdny bez čerstvého masa, pevný strop neověřen [S28], [S31] | řádově 40–60 dní, podle tuku, vody a aktivity [S10], [S11] | **chybí** |
| doba přežití bez vody (reference) | **chybí** | **chybí** | **chybí** (volné pití neověřeno) | řádově 3–6 dní, silně podle teploty a námahy [S10], [S11] | **chybí** |
| denní rytmus a spánek (reálný údaj; hodiny spánku **návrh**) | soumračná [S22]; hodiny spánku **chybí** | noční až soumračný, 12–14,5 h aktivity [S27]; hodiny spánku **chybí** | soumračný, aktivní 45,2 % času [S33]; hodiny spánku **chybí** | denní; dospělý nejméně 7 h [S7], 7–9 h [S8]; návrh 8 h | denní, 8 h (herní návrh, **bez zdroje**) |
| `SafetyGrowthRate`, `SafetyDecayRate`, `SocialContactGrowthRate` | **chybí** | **chybí** | **chybí** | **chybí** | **chybí** |

Poznámka k sloupci „hmotnost“: čísla jsou z M02 (testovací hodnoty Willage-source, návrh) jen pro orientaci. Sazby z hmotnosti se podle t1287u počítají „později“; do té doby jsou hodnoty ruční, podle druhu.

### Energetická hustota potravin (návrh, podklad Willage-source)

Jednotka kJ / 100 g jedlé části ve stavu, jak je uvedena; kde zdroj uvádí jen kcal, je kJ = kcal × 4,184. Čísla různých databází se neslučují. Stav: **návrh** testovacích hodnot pro příjem (`Eat`); nejde o rozhodnutí. Tabulka patří k `FoodNutrition` v `Spolecne` / Resources (kanonická jednotka kJ / 100 g).

| Potravina (stav) | kJ / 100 g | Zdroj |
| --- | --- | --- |
| chléb (krajíc z veky) | 940 | [S36] |
| chléb žitný | 1 084 | [S37] |
| ovesné vločky (suché) | 1 450 | [S36] |
| zvěřina (jelen, syrové) | 502 | [S37] |
| sýr eidam 30 % | 1 035 | [S36] |
| mléko (nižší tuk) | 200 | [S36] |
| vejce (syrové) | 506 | [S36] |
| brambory | 348 | [S36] |
| jablko | 207 | [S36] |
| zelí hlávkové | 88 | [S36] |
| tráva (bojínek, čerstvá; sušina 27 %) | hrubá energie 491, metabolizovatelná pro přežvýkavce 251 | [S38] |
| seno (bojínek) | hrubá energie 1 593, metabolizovatelná pro přežvýkavce 704 | [S38] |
| žaludy (jádro, syrové) | 1 619 | [S37] |
| větvičky a kůra (zimní potrava laně a zajíce) | **chybí** | zimní složka je doložena jen kvalitativně [S13], [S23] |
| bukvice | **chybí** | v USDA existuje položka, číslo nebylo načteno |
| ryba (syrová, jedna položka) | **chybí** | NZIP má jen pečené filé 434 kJ / 100 g po úpravě [S36] |

Pro převod sousta na body hladu platí bod 2 (odsouhlaseno 2026-12-06, t16u): energie sousta = hmotnost × kJ / 100 g ÷ 100, podíl z `DailyEnergyNeedKJ` jde do `SatisfyNeed`. U píce zvěře je vhodnější metabolizovatelná energie než hrubá.

### Existující herní hodnoty z jádra simulace (provizorní)

Pokud se hodnoty nemají psát nanovo, tady je, co v jádře už běží (zdroj: větev `sim-zver`, `PROP_SIM_NPC`, `Data/profily/*.json`). Všechny jsou **provizorní** a podle `PROP_SIM_NPC` čekají na Jana; části „obnova“ patří spíš do M06 `cinnosti` (provedení činnosti) než do M03 a uvádíme je jen kvůli souladu se sazbami.

| Údaj | laň | zajíc | vlk | vesničan |
| --- | --- | --- | --- | --- |
| růst potřeb za herní hodinu (hlad / žízeň / únava) | společné pro všechny druhy ve scéně, **ne podle druhu**: testovací scéna zvěře 5 / 7 / 4 (celý den) nebo 2 / 3 / 2; scéna vesničanů 5 / 7 / 4; jiné testy používají jiná čísla (např. 18 / 24 / 14), nejde tedy o sazbu druhu | totéž | totéž | totéž |
| obnova hladu při jídle za herní hodinu (`jist`) | 120 | 120 | lov (`lovit`): jednorázová 60, dávka 8 | 240 |
| obnova žízně při pití za herní hodinu (`pit`) | 360 | 360 | 360 | 360 |
| obnova únavy při spánku za herní hodinu (`spat`) | 12 | 12 | 12 | 12 |
| škála | 0–100, vyšší = naléhavější | totéž | totéž | totéž |

Stres je v simulaci čtvrtá potřeba (u zvěře včetně strachu); v cílovém modelu ho vlastní M10 (t1319u), takže se při přepisu simulace přesune a `Bezpeci` převezme jeho roli pro zvěř (odsouhlaseno 2026-12-06, t16u, bod 9). Únava je v simulaci uložená 0–100; cílový model ukládá body (t1306u).

## Co z M03 odchází a co přichází

Odsouhlaseno (Jan, t1319u, t1298u, t1287u): stres vlastní M10, bolest je součást `zdravi` (M12), preference jídla (`FoodPreferences`) jsou M07.

**Co do M03 vstupuje a odkud (odsouhlaseno 2026-12-06, t16u; pracovní id jsou návrh):**

| Vstup | Odkud | Jak (formálně) |
| --- | --- | --- |
| vytrvalost (šířka stupně únavy, naléhavost, sprint): Odolnost, nebo vlastní `Endurance` druhu | M02 `atributy` | povinná závislost, čtení přes rozhraní (t1306u, upraveno t17u, bod 8) |
| bonus Obratnosti (velikost sprintového zásobníku) | M02 `atributy` | čtení přes rozhraní (t17u, bod 8) |
| druh a štítky (profil sazeb, stádový druh) | M01 `identita` | povinná závislost |
| hmotnost (sazby „později“) | M02 `anatomie` | volitelná závislost |
| emoce strach (zvedá `Safety`) | M10 `emoce_nalada` | volitelná závislost (t1319u) |
| úroveň činnosti `A` (klid / chůze / běh / těžká práce), sprint, noc | M05 `pohyb`, M06 `cinnosti` | **operace** `ReportActivity`, `UseSprint`, bez zpětné závislosti (zlom cyklu; odsouhlaseno 2026-12-06, t16u, bod 6) |
| uspokojení potřeby (jídlo, pití, spánek, odpočinek) | `vyziva`, M06 `cinnosti` | operace `SatisfyNeed`, `Rest`, `Sleep` |
| příjem jídla a vody (energie, ml) | data potraviny v `Spolecne` / Resources přes `vyziva` | operace `Eat`, `Drink` |
| zvýšení únavy z výkonu (těžká práce, zranění později) | M06, M11, M12 | operace `PridejUnavu(body)` (`AddFatigue`; t1319u) |

**Co z M03 vychází a kdo to čte (odsouhlaseno 2026-12-06, t16u; pracovní id jsou návrh):**

| Výstup | Kdo čte | Poznámka |
| --- | --- | --- |
| naléhavost a stav potřeb (hlad, žízeň, únava, `Safety`, `SocialContact`) | M06 `rozhodovani` (vzorec priority), M07 `preference` | naléhavost normovaná 0–1, u únavy spojitá (odsouhlaseno 2026-12-06, t16u, bod 4) |
| stupeň únavy a omezení pohybu (sprint, běh, poklus, plazení) | M05 `pohyb` | t1306u |
| zákaz sesílání a mimosmyslových schopností při stupni `Exhausted` | M16 `magie` (odložena), M15 | t1306u |
| postihy z únavy k atributům | M02 `atributy` (výsledná hodnota), M11 `boj` | dotaz v okamžiku čtení, neukládá se (t1319u); skládá fasáda (M02, odsouhlaseno 2026-12-06) |
| stav `Collapsed` (omdlení, smrt do 1k6 hodin bez pomoci) | M12 `zdravi` / `uroven_vitalita` | `potreby` vyšle událost, provede M12; v první verzi jen blokace činností (odsouhlaseno 2026-12-06, t16u, bod 5) |
| hlad a žízeň jako vstup nálady | M10 `emoce_nalada` | z předchozího kroku přes fasádu (odsouhlaseno 2026-12-06, t16u, bod 9) |

**Přechází jinam (návrh, čeká na potvrzení):**

- Stres: M10 (odsouhlaseno t1319u); štěstí a nálada: M10 (návrh). V simulaci je stres čtvrtá potřeba; při přepisu se přesune.
- Katalogy sociálních, psychologických a rozšířených potřeb z historického modelu (Společnost, Uznání, Autonomie, Hra, …): zůstávají jako data v `NeedCatalog`, ne v první verzi. `SocialContact` vlastní `potreby` (odsouhlaseno 2026-12-06, t16u, bod 10); další sociální potřeby později jako data.
- `FoodPreferences`: M07.
- `AnatomyPart` a výtěžnost mrtvoly: M02 / M14 / Resources, ne sem (t1320u).
- Nosnost: ne M03. Podle DrD 1.6 je nosnost `360 + 30 × bonus síly` v mincích po zhruba 50 g [D2, s. 83] (návrh, čeká na potvrzení); řeší M17 ze Síly (M02, odsouhlaseno 2026-12-06). Z M03 se na ni nic nepřidává.

## Rozhraní

Princip (odsouhlaseno 2026-12-05, Jan, t1303u; viz [Organismus.md](../Organismus.md)): modul má v C# vlastní rozhraní pro definici, genetiku, instanci a výpočet výsledných hodnot. Ostatní systémy s modulem pracují jen přes něj a přes fasádu entity, nikdy přímo s jeho daty. Příklad z t1316u: oblast M03 má dvě rozhraní, `IPotreby` a `IVyziva`.

**Návrh, čeká na potvrzení** (popis bez kódu; jména typů doplní implementace):

- `potreby` nabízí: stav a naléhavost potřeb (hlad, žízeň, únava, `Safety`, `SocialContact`), stupeň únavy, postihy z únavy (dotaz, bez uložení), povolené způsoby pohybu podle stupně, sprintový zásobník (dotaz a spotřeba).
- `potreby` přijímá operace: `SatisfyNeed(need, body)`, `AddFatigue(body)` (`PridejUnavu`), `Rest()`, `Sleep()`, `ReportActivity(level)`, `UseSprint(...)`, `RaiseSafety(body)`. Změnu uložených hodnot smí provést jen tento modul (t1319u).
- `vyziva` nabízí: druh stravy, dotaz „může to druh jíst“ (`CanEat`), příjem potravy a vody (`Eat`, `Drink`).

Operace jsou jen pracovní jména. Jména typů a přesné podpisy doplní implementace (větev `organismus-m03-<id>`).

## Závislosti a časování

Závislosti `potreby` a `vyziva` v tabulce jsou odsouhlasené 2026-12-06 (Jan, t16u, body 6, 9, 10 a 11). Původní poznámka: (zdroj: pracovní návrh závislostí po Id Willage-ideas, `organismus-build/zavislosti_navrh.md`, mimo repo; pravidla závislostí jsou odsouhlasená 2026-12-05 a 2026-12-06, samotný graf po Id Jan neschválil):

| Modul | Povinné | Volitelné | Poznámka |
| --- | --- | --- | --- |
| `potreby` | `identita`, `atributy` | `anatomie`, `emoce_nalada`, `socialni_vazby` (jen pro `SocialContact`, odsouhlaseno 2026-12-06, t16u, bod 10) | `atributy`: vytrvalost je stupeň Odolnosti (t1306u). `emoce_nalada`: strach zvedá `Safety` (t1319u). Aktivita `A` a omezení pohybu **nejsou** závislost, jdou operací (odsouhlaseno 2026-12-06, t16u, bod 6). |
| `vyziva` | `potreby` | `anatomie` | kapacita a hmotnost; `preference` na `vyziva` závislá být nemá, aby nevznikl cyklus s M07 (odsouhlaseno 2026-12-06, t16u, bod 11) |

Kdo na M03 závisí (návrh): `vyziva` a `rozhodovani` vyžadují `potreby`; volitelně na `potreby` závisí `pohyb`, `cinnosti`, `preference`, `zdravi`, `magie`, `ochoceni` a `chov`; volitelně na `vyziva` závisí `cinnosti`, `ochoceni` a `chov`.

Pravidla (odsouhlaseno 2026-12-06, Jan, rozhodnutí předané Willage-managerem ve skupině Willage): povinné závislosti se kontrolují při **načtení druhu**; cyklus přes volitelnou závislost je chyba. Proto `atributy` nesmí mít formální závislost na `potreby` (M02), `emoce_nalada` nesmí volitelně záviset na `potreby` (hlad do nálady přes předchozí krok, odsouhlaseno 2026-12-06, t16u, bod 9) a `pohyb` / `cinnosti` nejsou závislost `potreby` (aktivita jde operací).

Kadence podle `ModuleCadence` (úrovně odsouhlasené 2026-12-05, Jan, t1321u; pomalá úroveň `Slow` ≈ 10 herních minut = 100 tiků odsouhlasena 2026-12-06; čísla jsou pracovní):

- `potreby`: v t1321u stojí „~1 s“ pro potřeby a „~10 herních minut“ pro fyziologii a únavu; `ModuleCadence` je ale jedna na modul. Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M03 varianta a, t16u), bod 8: jedna kadence `CadenceKind.Seconds` (1 s) pro celý modul, přepočet podle uplynulého herního času (`LastUpdateTick`, v tících), operace běží jako událost, offline stejnou funkcí s větším krokem.
- `vyziva`: `CadenceKind.Event` (příjem; odsouhlaseno 2026-12-06, t16u, bod 8). Bez zásobníku trávení nemá periodický výpočet; se zásobníkem přibude `CadenceKind.Slow` pro trávení.

Časová škála (odsouhlaseno, [TODODodo.md](../TODODodo.md)): 1 herní den = 24 reálných minut, `TimeScale = 60`; při tiku 10 Hz je herní minuta 10 tiků a herní hodina 600 tiků. Simulace běží podle uplynulého **herního času**, ne podle FPS.

## Odsouhlasená rozhodnutí

- **Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M03 varianta a, t16u):** všech 15 bodů dávky M03 varianta a, přesně podle doporučení v `organismus-build/m03_otevrene_body.md`:
  1. První verze: `Hunger`, `Thirst`, `FatiguePoints` + sprintový zásobník, `Safety` a slot `SocialContact`; bez samostatné hodnoty `Sleep`, bez `Energy` / `Nutrition` / `MaxEnergy` / `Hydration`, bez zásobníku trávení, bez tepla a hygieny.
  2. Jídlo a pití snižují hlad a žízeň přes `DailyEnergyNeedKJ` a `DailyWaterNeedMl` druhu (sousto o energii denní potřeby = denní přírůstek hladu při průměrné aktivitě); `Jed*`, `Efekty` a kazivost v první verzi ne.
  3. Sazby únavy z [D3, s. 77] jako výchozí `FatigueRates` v herním čase; sazby hladu a žízně určí Jan s reálnou referencí vedle.
  4. Stupeň únavy = `FatiguePoints / vytrvalost`, hranice patří do nižšího stupně; rozhraní nabízí spojitou naléhavost `min(1, FatiguePoints / (4 × vytrvalost))`. U úplného vyčerpání zůstává Inteligence −2 (t1306u), ne −4 z [D3].
  5. `Collapsed`: `potreby` hlásí stupeň a vyšle událost, omdlení a umírání řeší M12; v první verzi jen blokace činností, bez smrti; 1k6 deterministicky ze seedu.
  6. `ActivityLevel` uložená, nastavuje ji operace `ReportActivity`; bdění v noci jako `NightWakeFatigueMult` druhu (0 pro noční druhy); spánek a odpočinek jako operace `Sleep()` a `Rest()` podle [D3, s. 78].
  7. Sprintový zásobník v M03 v sekundách (`SprintStaminaMax`), líný přepočet, `pohyb` hlásí začátek a konec sprintu; při vyčerpání 1 bod z `FatiguePoints`; [D3] jako vzor velikosti; stínová únava podle [D3] platí (varianta A).
  8. Kadence `potreby` = `CadenceKind.Seconds` (1 s), výpočet podle uplynulého herního času, offline stejnou funkcí; `vyziva` = `Event`.
  9. `potreby` volitelně závisí na `emoce_nalada`; bez M10 zvedá `Safety` operace `RaiseSafety`; hlad do stresu bere M10 z minulého kroku přes fasádu.
  10. `SocialContact` vlastní `potreby`, volitelná závislost na `socialni_vazby`; v první verzi slot pro laň a vlka; další mentální potřeby později jako data.
  11. `DietType` ve `vyziva.definice`; `preference` čte `vyziva` a `potreby`, `vyziva` na `preference` nezávisí.
  12. Šest pásem `HungerLevel` / `ThirstLevel` jen jako štítky; důsledky s M12, důsledky žízně doplní Jan.
  13. `NeedId` jako `snake_case` řetězec z katalogu (`hunger`, `thirst`, `fatigue`, `safety`, `social_contact`); váhy potřeb v `NeedProfile` druhu v M03, M07 drží váhy činností a jídla.
  14. Hlad a žízeň přidávají únavu podle [D1, s. 126] v kritickém pásmu za herní den; spánek a odpočinek podle [D3, s. 78].
  15. Nemoc z prochladnutí se v první verzi nezavádí; později expozice v M03, nemoc v M12.
- **Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M03 sazby a sprint, t17u):** dávka sazeb, pásem, id a sprintu, všude podle doporučení:
  1. Sazby hladu a žízně podle tabulky Willage-source (sekce „Hlad a žízeň“). Model: ladí se jen základ referenčního člověka, ostatní tvorové jsou násobky. Podklad: „časem to budeme muset vybalancovat vzhledem k referenčnímu hráči až se vytvoří“ (Jan → Willage-source, t14u).
  2. Žízeň vlka 1,0×, tedy 24 h.
  3. 100 je herní `Critical`; týdenní hlad z [D1, s. 126] se počítá zvlášť po herních dnech.
  4. Důsledek má jen `Critical` (91–100), pravidlo [D1, s. 126]; ostatní pásma jsou jen štítky. Upřesňuje bod 12 a 14.
  5. Pracovní id beze změny.
  6. Atributy pěti tvorů jako testovací data (M02, `905221b`).
  7. Hodnoty 33–40 se zatím ve validaci odmítají.
  8. Výdrž sprintu = 2 s × (vytrvalost + bonus Obratnosti): člověk 22, skřet 16, laň 30, zajíc 18, vlk 40 s. Humanoidi vytrvalost = Odolnost, zvířata vlastní číslo z DrD (laň 13, vlk 18), zajíc Odolnost 6. Mění t1306u: vytrvalost platí i pro stupně únavy a naléhavost a druh dostane volitelné pole vytrvalosti, které se doplní z Odolnosti. Obnova zásoby 2 minuty klidu. Pravidla zvěře a šelem [D1, s. 132] jsou podklad pro M05.

Z `Moduly_navrh.md` (zkopírováno z předchozí verze M03; přehled pro tento modul je v sekcích nahoře):

- **Odsouhlaseno 2026-12-05 (Jan, t1287u):** sazby potřeb = základ druhu × modifikátory (aktivita, později hmotnost); zásobník trávení až s mrtvolou / kořistí (do té doby jídlo snižuje hlad okamžitě); mentální potřeby stejnou mechanikou, zvěř zatím `Bezpeci` (+ `SocialniKontakt` u stádových a vlka); **preference = samostatný modul M7** (data/váhy, rozhodování je jen čte). **Únava / výdrž (Jan, t1288u):** únava má **4–5 stupňů** (odpočatý, unavený, vyčerpaný, …); **každý stupeň má tolik bodů, kolik je stupeň Odolnosti** (atribut, M2); s každým nižším stupněm **rostou postihy k základním atributům**. **Odsouhlaseno (Jan, t1292u):** 5 stupňů (odpočatý, unavený, velmi unavený, vyčerpaný, zhroucený = bezvládný / usne); body ubírá běžná činnost pomalu, těžká práce a běh rychleji, bdění v noci; vrací spánek rychle, odpočinek pomalu; **výdrž při sprintu = samostatný krátký zásobník** (doplní se po chvíli klidu, při vyčerpání ubere bod únavy); simulace čte jen stupeň a body. **Přesné postihy dodá Jan** (pracovně 0 / −1 / −2 / −3 / bezvládnost). **Nahrazeno t1306u (Jan, 2026-12-05):** názvy stupňů, důsledek posledního stupně i postihy z t1292u platí už jen podle t1306u. Pátý stupeň se nejmenuje „zhroucený = bezvládný / usne“, ale **vysílená**: omdlévá a **bez cizí pomoci umírá během 1k6 hodin**; postihy jsou ty z tabulky t1306u níže (pracovní „0 / −1 / −2 / −3 / bezvládnost“ z t1292u neplatí). Z t1292u zůstává platné: pět stupňů, co body ubírá a vrací, sprintový zásobník a že simulace čte jen stupeň a body.
- **Odsouhlaseno 2026-12-05 (Jan, t1306u) — tabulka únavy (logika převzata z DrD):** vytrvalost = stupeň Odolnosti (M2); jeden stupeň únavy = tolik bodů, kolik je vytrvalost. Stupně podle nasbírané únavy (v násobcích vytrvalosti):

  | Únava (× vytrvalost) | Stupeň | Důsledek |
  |---|---|---|
  | 0 – 1 | odpočatá | bez postihu |
  | více než 1 – 2 | unavená | síla a obratnost −1*; nesmí sprintovat |
  | více než 2 – 3 | vyčerpaná | síla a obratnost −2*; inteligence −2†; nesmí běžet ani sprintovat (poklus smí); nesesílá kouzla (ani z předmětů); nesoustředí vůli, nemeditují, nepoužívá mimosmyslové schopnosti |
  | více než 3 – 4 | úplně vyčerpaná | síla a obratnost −3*; inteligence −2†; charisma −2; jen se plazí (chůze s postihem −1) |
  | více než 4 | vysílená | omdlévá; bez cizí pomoci umírá během 1k6 hodin |

  \* Postih se odečítá od **bonusu** atributu a může být horší než −5 (např. úplně vyčerpaná postava se silou 4 má bonus −6). † Inteligence nikdy nesmí klesnout pod 2.
  Stupně nahrazují pracovní názvy z t1292u (velmi unavený → vyčerpaná, vyčerpaný → úplně vyčerpaná, zhroucený → vysílená). Omezení pohybu čte M5 `pohyb`, kouzla M16 `magie` (zatím odložena), mimosmyslové schopnosti M15.
- **Odsouhlaseno 2026-12-05 (Jan, t1307u):** pravidlo „inteligence nikdy pod 2“ u tvorů, kteří mají inteligenci 2 a méně (zvěř 1, sliz 0): únava jim inteligenci nesnižuje vůbec.
  - Otevřené: které mentální potřeby mají druhy zvěře; vztah mentálních potřeb k náladě (`emoce_nalada`, M10) — potřeba = hnací hodnota, nálada = výsledný stav.
- **Odsouhlaseno 2026-12-05 (Jan, t1298u):** žádný samostatný modul. Teplo a chlad = potřeba v M3 (stejný mechanismus jako hlad; druh má rozsah snesitelných teplot, srst / oděv ho posouvá). Bolest = součást `zdravi` v M12 (zranění → bolest → postihy jako u únavy). Hygiena = potřeba v M3 (lidé silná, zvířata slabá). První entity nepotřebují nic z toho; jako první přijde teplo a chlad spolu s počasím a ročními obdobími.

- **Odsouhlaseno 2026-12-05 (Jan, t1319u):** tento modul vlastní hlad, žízeň, body únavy a potřebu `Bezpeci`. Jen on je ukládá a mění; ostatní čtou přes rozhraní, nebo vyvolají definovanou operaci (např. `PridejUnavu(body)`). Stres vlastní M10, sem nepatří. Strach z vlka je emoce v psychice; potřeba bezpečí z ní roste.

- **Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage):** povinné závislosti se kontrolují při načtení druhu; cyklus přes volitelnou závislost je chyba; `identita` je povinná pro každou entitu; pomalá úroveň kadence je ~10 herních minut (100 tiků). Pro M03 z toho plyne, že `potreby` nesmí tvořit cyklus s `atributy`, `emoce_nalada`, `pohyb` ani `cinnosti` (viz „Závislosti a časování“).
- **Odsouhlaseno 2026-12-05 (Jan, t1316u, t1317u, t1321u):** oblast M03 jsou dva moduly (`potreby`, `vyziva`) s vlastními rozhraními, závislosti povinné / volitelné, každý modul má vlastní kadenci.

Z `TODODodo.md` (odškrtnuté položky):

- [x] Oddělit Hunger / Thirst / Digestion / Metabolism
- [x] Časová škála: 1 herní den = 24 reálných minut (`TimeScale = 60`)
- [x] Trávení: jednoduchý zásobník
- [x] Druhové sazby: **společný základ + druhové modifikátory**
- [x] `FoodNutrition` ze Spolecne Vyziva (vč. Jed*, Efekty, kazivost) → Digestion intake

Z `Principy_ze_simulace.md` (ověřeno v simulaci, schváleno):

- **Potřeby v ověřené simulaci jsou uložené hodnoty 0–100**, vyšší = naléhavější (hlad, žízeň, únava, stres). Růst je **sazba za herní hodinu** × `HerniKrok / 3600`. **Ověřeno v simulaci (větev `sim-entity`).** `Entity/Komponenty/PotrebyKomponenta.cs`, `Systemy/PotrebySystem.cs`, `Systemy/RustPotreb.cs`. Škála 0–100 u únavy je **stav staré (ověřené) simulace**, ne cílový model: cíl ukládá body únavy a stupeň dopočítává (t1288u, t1292u, t1306u, t1307u).

Z tabulky „Kde je Organismus širší“ (stav jádra simulace):

| Oblast v Organismu | Stav v jádru |
|---|---|
| Druhové sazby potřeb (základ × modifikátor) a růst podle aktivity \(r + k\cdot A\) | Jedna globální `RustPotreb` pro celý svět, bez závislosti na činnosti |
| Zásobník trávení, vstřebávání, `Energy` / `Nutrition` / `MaxEnergy` (únava v cílovém modelu: uložené body, dopočítaný stupeň) | Jídlo hned snižuje uložený `Hlad`; únava v ověřené (staré) simulaci je uložené 0–100, ne dopočet z energie |

## Otevřené otázky

Body 1 až 15 dávky M03 Jan rozhodl 2026-12-06 (t16u, varianta a; viz „Odsouhlasená rozhodnutí“). Podklad: `organismus-build/m03_otevrene_body.md` (pracovní soubor Willage-ideas). Zbývá:

- [x] Čísla sazeb hladu a žízně pro pět tvorů (t17u, body 1 a 2)
- [x] Pracovní id polí a operací beze změny (t17u, bod 5)
- [x] Důsledky pásem hladu a žízně v první verzi: jen `Critical` podle [D1, s. 126] (t17u, body 3 a 4); další důsledky s M12
- [x] Výdrž sprintu pro pět tvorů (t17u, bod 8)
- [x] Těžká práce, bdění v noci, stínová únava a význam `DailyWaterNeedMl` (dávka otevřených bodů zadání M03, Jan „souhlas“ 2026-12-06)
- [x] Celková denní voda: laň 12 000 ml, zajíc 1 000 ml, vlk 2 400 ml (odsouhlaseno 2026-12-06 (Jan ve skupině Willage, 03:33, „ok“ k celkové vodě laň 12 000, zajíc 1 000, vlk 2 400 ml)); data a zdroje [S41]–[S43] od Willage-source
- [ ] Rozdělení sazby hladu a žízně na základ a složku z činnosti (`Base*Rate`, `Activity*Rate`)

Starší otevřené položky z [TODODodo.md](../TODODodo.md) mimo první verzi: termoregulace, dýchání, vylučování, bolest; teplotní modifikátor ztrát vody; spánek `r, k`; modifikátory pro kůň / jelen / vlk; priorita potřeb zvířete vs váhy `NeedProfile` (t1180); které potřeby jsou jen drive bez uložené veličiny. Vyřešené nebo přesunuté: které z `Sleep` / `Energy` / `Nutrition` / `MaxEnergy` jsou v první verzi (otázka 1); `DietType` navíc vs jen tři hodnoty (otázka 11); mapování `NeedId` → `Hunger.Value` / `Thirst.Value` bez druhé kopie (otázka 13).

## Co chybí a kdo to dodá

**Willage-source** (reálná data se zdroji; pro laň = `jelen_evropsky` samice, zajíce, vlka, člověka; u skřeta reálná data neexistují). **Dodáno 2026-12-06** (`mechaniky/organismus-m03-potreby-vyziva-realne.md`) a zapsáno do tabulek výše jako návrh: `DietType`, denní energie, denní voda, kapacita žaludku (jen návrh), rytmus aktivity, doba přežití člověka a vlka, energetická hustota hlavních potravin. **Stále chybí** (nevymýšlí se):

- doba přežití bez potravy a bez vody u laně, zajíce (a vlka u vody); u skřeta reálná data neexistují;
- hodiny pravého spánku u laně, zajíce a vlka (známý je jen rytmus aktivity, ne spánek na svobodě);
- energetická hustota větviček, kůry a bukvic (kJ / 100 g); jedna položka pro syrovou rybu;
- volné pití zajíce a vlka v l / den a kapacita žaludku zajíce v kg;
- historická (preindustriální) energetická potřeba a hmotnost vesničana: zatím jen moderní reference (stejná otevřená volba jako v M01 a M02).

**Game Art Director** (herní měřítko a grafika):

- délky animací jedení, pití, spánku a odpočinku (herní sekundy) a zda vznikne póza ležícího / omdlelého tvora a jakou stopu v buňkách zabere (navazuje na M02, stopa);
- potvrdit, že porce a sazby se ve hře neřídí chibi zkrácením těla (hmotnost zůstává skutečná, M02 bod 3), nebo dodat herní hmotnost;
- sada pohybových animací: poklus ve výchozí sadě není; pokud ve hře zůstane plazení (stupeň úplně vyčerpaná, t1306u), vesničan a skřet dostanou animaci plazení a zvířata pomalou chůzi se sníženým tělem (**návrh Game Art Directora, čeká na potvrzení**, viz M05).

**Jan** (herní čísla, ne zdroje): sazby hladu a žízně a velikost sprintového zásobníku jsou rozhodnuté (t17u); zbývá rozdělení sazeb na základ a složku z činnosti a později ladění podle referenčního hráče.

## Chybějící parametry (historické, mimo první verzi)

**Návrh, čeká na potvrzení.** Parametry, které skutečný organismus potřebuje a které nejsou ani v Organismu, ani ve `Spolecne` (inspirace: biologie, etologie, DrD, RimWorld, Dwarf Fortress, Crusader Kings; názvy pracovní).

- `CoreBodyTemperatureC`, `ThermalComfortRange`, `TemperatureTolerance` — nový; termoregulace je v Organismu jen název („chybí“), bez ní nejdou zima, horko, úkryt ani oděv.
- `BasalMetabolicRate` / `MetabolicRateFromMass` — nový; sazby hladu a vody mají z hmotnosti a velikosti vzniknout, ne být ručně.
- `Respiration` / `OxygenDemand` (potápění, výška, kouř) — nový; dýchání je jen název.
- `Excretion` / `BladderLoad` — nový; potřeba, značkování a nákaza; Organismus řeší jen preferenci místa.
- `SleepDebt`, `SleepNeedHours`, `SleepDepth` — nový; spánek je „kostra“, rytmus a regenerace chybí.
- `WaterTolerance` / `Dehydration` důsledky a `Starvation` fáze (hubnutí → slabost → smrt) — nový; dnes jen prahy bez důsledků.
- `Comfort` (pohodlí), `Cleanliness` — nový; lidské potřeby (RimWorld / DF), Organismus je má jako název.
- `Toxicity` / `ToxinLoad` a `Intoxication` (alkohol, jed, léčiva) — nový; `Jed*` je u potravy, stav těla ne.


## Zdroje

Číslování `[R31]`, `[R32]`, `[R54]` odpovídá [ZDROJE.md](../../ZDROJE.md) ve složce Resources (jiné číslování než v M02). `[D1]`, `[D2]`, `[D3]` jsou Dračí doupě 1.6 (inspirace, bez doslovného textu). Použito jen to, co M03 uvádí.

- [R31] Vorstman, průvodce savci Evropy: *Red deer (Cervus elaphus)*, <https://vorstman.com/zoogdiergids_eur/en/species/red-deer.html> (stádní chování, potrava, aktivita)
- [R32] KORA, *Wolf (Canis lupus) — profile*, <https://www.kora.ch/en/species/wolf/profile> (smečka, potrava kopytníci)
- [R54] Vorstman, průvodce savci Evropy: *Brown hare (Lepus europaeus)*, <https://vorstman.com/zoogdiergids_eur/en/species/brown-hare.html> (samotář, potrava, aktivita)
- [D1] Dračí doupě 1.6, Pravidla pro pokročilé, Příručka Pána jeskyně (PPJ-P), ALTAR 2006 (tištěné s. 124–127: únava za činnosti, spánek, hlad a žízeň, nachlazení, chřipka, zápal plic; s. 124 tabulka pohyblivosti a vytrvalosti zvířat, jelen vytrvalost 13; s. 132 poklus, běh a sprint podle skupin tvorů). Podklady Willage-source: `pravidla-inspirace/skupiny/05-zivoty-zraneni-leceni-unava.md` a `15-prostredi-pocasi-nemoci-svetlo.md`. Inspirace schválená Janem 2026-12-06; text se nepřebírá doslova, shrnuto vlastními slovy.
- [D2] Dračí doupě 1.6, Pravidla pro začátečníky, Průvodce hrou, ALTAR 2006 (s. 83 nosnost, s. 85 odpočinek).
- [D4] Dračí doupě 1.6, Pravidla pro začátečníky, Příručka Pána jeskyně (PPJ-Z), ALTAR 2006 (s. 132 útěk; s. 151–153 skřet a vlk, vlk vytrvalost 18, pohyblivost 17/šelma). Ověřila Willage-source 2026-12-06.
- [D3] Dračí doupě 1.6, Pravidla pro pokročilé, Průvodce hrou (HP), ALTAR 2006, ISBN 80-85979-36-5 (tištěné s. 77–78: sazby únavy za činnosti, stínová únava, tabulka stupňů, spánek a odpočinek; strany ověřeny Willage-source proti obrázkům stránek). Podklady: `pravidla-inspirace/skupiny/05-zivoty-zraneni-leceni-unava.md` a zdroj `DrD16_PravidlaPokrocile_PruvodceHrou_2006.*`.

**Značky `[S1]` až `[S40]`** odpovídají číslování v podkladu Willage-source `mechaniky/organismus-m03-potreby-vyziva-realne.md` (čteno 2026-12-06). Zde jsou jen zdroje, které se v tabulkách M03 opravdu použily; plná citace a poznámky o kvalitě jsou v podkladu. Zdroje, které autorka podkladu ověřila jen sekundárně nebo neotevřela celé, jsou v podkladu označeny a hodnoty z nich jsou vždy jen návrh.

- [S2] EFSA NDA Panel, 2013, *Dietary Reference Values for energy*, EFSA Journal 11(1):3005 (tabulka AR).
- [S3] EFSA NDA Panel, 2010, *Dietary Reference Values for water*, EFSA Journal 8(3):1459.
- [S4] Henry, C. J. K., 2005, *Basal metabolic rate studies in humans*, Public Health Nutrition 8(7A):1133–1152.
- [S5] FAO/WHO/UNU, 1985 / FAO, *Human nutrition in the developing world* (PAL těžké práce 2,10).
- [S6] Institute of Medicine, 2005, DRI pro vodu (muži 3,7 l; ověřeno jen sekundárně).
- [S7] Watson, N. F. et al., 2015, AASM/SRS konsenzus (dospělý nejméně 7 h spánku).
- [S8] Hirshkowitz, M. et al., 2015, National Sleep Foundation (7–9 h).
- [S9] Moore, J. G. & Nell, B., 1981, *Consuming capacity for single meals in humans after a 24-hour fast*, Gastroenterology 80:344–348.
- [S10] Tipton, M. J., 2026, *The physiology of survival: Fluid and food*, Experimental Physiology.
- [S11] McGill OSS, *We Can Survive Without Food for About 70 Days, But Only 5 Days Without Water* (populární zdroj).
- [S13] The British Deer Society, *Red deer*.
- [S14] Mulley, R. C., *The Feed Requirements of Adult Red Deer* (Drew 1996), NZGA.
- [S17] Deer NZ, *Feeding systems* (voda).
- [S18] Horizons Regional Council 2007, cit. Lincoln University, *Thirsty Stock*.
- [S19] Beck, M. R. et al., 2020, voda u jelenů na jitrocelu a jílku.
- [S20] Freudenberger, D. O. et al., 1994, Br. J. Nutr. 71:489–499 (bachor).
- [S22] Ensing, E. P. et al., 2014, GPS vzorce aktivity evropských jelenů, PLOS ONE.
- [S23] Deutsche Wildtier Stiftung, *Feldhase*.
- [S24] Myrcha, A., 1968, *Studies on the European hare XXI. Winter food intake*, Acta Theriologica.
- [S26] PTES, *Brown hare*.
- [S27] Jennings, N., *The daily activity period of the brown hare* (12–14,5 h aktivity).
- [S28] KORA, *Wolf (Canis lupus) — profile*.
- [S29] NPS, *YS 24-1 Yellowstone Wolf Facts*.
- [S30] Jędrzejewski, W. et al., 2002, Ecology 83:1341–1356 (Białowieża).
- [S31] Stahler, D. R., Smith, D. W. & Guernsey, D. S., 2006, J. Nutr. 136:1923S–1926S.
- [S32] Mech, L. D., 1974, *Canis lupus*, Mammalian Species 37:1–6 (žaludek 7–9 kg).
- [S33] Theuerkauf, J. et al., 2003, J. Mammalogy 84:243–253 (denní vzorce aktivity vlka).
- [S36] NZIP / ČLS JEP, *Tabulky nutričních hodnot* (aktualizace 28. 7. 2023).
- [S37] USDA FoodData Central, SR Legacy: FDC 172684 (žitný chléb), 173855 (jelen syrový), 170157 (žaludy syrové).
- [S38] Feedipedia: bojínek čerstvý a seno (INRAE / CIRAD / AFZ).
- [S40] Wikipedia, *Human* (všežravost druhu); ADW *Lepus europaeus*, *Canis lupus*.
- [S41] Haggarty, P. et al., 1998, Br. J. Nutr. 80:263–272 (obrat vody u laní na pastvě, 12,0 l / den).
- [S42] Kronfeld, N. & Shkolnik, A., 1996, J. Mammal. 77:171–178 (obrat vody zajíce).
- [S43] Mech, L. D., Seal, U. S. & DelGiudice, G. D., 1987 (voda z kořisti u vlka).

Herní hodnoty a provizorní testovací čísla pocházejí z jádra simulace (větev `sim-zver`, `docs/Resources/Simulace/PROP_SIM_NPC.md`, `cs/Willage.Sim/Data/profily/*.json`). Reálné údaje o energii, vodě a spánku v tabulkách zatím nejsou; doplní je Willage-source se zdrojem.

## Podrobný model (přesunuto z Organismu.md)

Původní řádky `Organismus.md` @ `faaac03`: 227–230, 237, 293–296, 301–303, 313, 453–456, 459–462, 468, 501–502, 510, 515–761, 763–799, 801, 1123–1148, 1402–1413, 1486–1506, 1525–1532, 1549–1554, 1558, 1910–2165, 2474–2544. Vlastnictví polí (`Owner`: Species / Genetics / Instance) je v tabulkách u každého pole.

**Stav: historický podrobný návrh.** Platná (návrhová) pole M03 jsou v sekcích Definice, Instance a Únava nahoře. V první verzi **nejsou**: `Appetite`, `Satiety`, `LastMealTime`, `Hydration`, `Energy`, `Nutrition`, `MaxEnergy`, `Sleep` jako samostatná hodnota, `DigestionState` (zásobník trávení je odložen, t1287u), termoregulace, dýchání, vylučování. Starý vzorec `Unava = MaxEnergie − Energie` a uložená únava 0–100 jsou nahrazené pravidlem v sekci Únava (t1288u, t1292u, t1306u, t1307u). Škála 0–100 u únavy je jen stav ověřené (staré) simulace. Čísla tabulek („Rozsah (návrh)“, prahy, `H₀ = 50`) jsou návrh, ne rozhodnutí. Sekce `Fyziologie — čas, hlad, žízeň, trávení` a `Needs — datový model` zůstávají jako cíle odkazů z [Spolecne.md](../Spolecne.md).

### OrganismDefinition — identita druhu (výřez pro tento modul)

| Id | Name | DataType | Owner | Storage | Unit / Allowed | Description |
| --- | --- | --- | --- | --- | --- | --- |
| `DietType` | Druh stravy | Enum | Species | stored | `DietType` | |

### Objekty a vlastnictví (výřez pro tento modul)

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `OrganismTimeState` | Instance | viz [Fyziologie — datový model](#fyziologie--čas-hlad-žízeň-trávení) |
| `PhysiologyState` | Instance | Hunger / Thirst / Digestion / Energy / Nutrition / Sleep — detail v [Fyziologie — datový model](#fyziologie--čas-hlad-žízeň-trávení) |
| `PhysiologyProfile` | Species | BaseDefaults × SpeciesModifiers |

**Únava (cílový model, odsouhlaseno 2026-12-05, Jan, t1288u, t1292u, t1306u, t1307u):** ukládají se **body únavy**; stupeň (5 stupňů podle násobků vytrvalosti = Odolnosti) a postihy atributů se dopočítávají. Výdrž při sprintu je samostatný krátký zásobník. Simulace čte jen stupeň a body. Tvorové s inteligencí 2 a méně nedostávají snížení inteligence. Starý vzorec `Unava = MaxEnergie − Energie` (computed) a uložená únava 0–100 jsou **nahrazené** tímto pravidlem. Škála 0–100 zůstává jen jako stav ověřené (staré) simulace, ne jako cílový model. Položka Sleep / Energy / Nutrition / MaxEnergy je dál otevřená ([TODODodo.md](../TODODodo.md)).

### Čísla (uložená vs dopočet) (výřez pro tento modul)

| Parametr | Typ | Rozsah | Storage |
| --- | --- | --- | --- |
| Hlad, Žízeň, Spánek | Float | 0–100, vyšší = deficit | stored |
| Hydration, Výživa, Energie | Float | 0–100 / strop MaxEnergie; vyšší = lepší | stored |
| Digestion Remaining* | Float | kJ / jednotky / ml | stored |
| `MaxEnergie` | Float | `50 + Vyziva * 0.5` | computed |

Vzorce: [Fyziologie — datový model](#fyziologie--čas-hlad-žízeň-trávení) + katalog níže. Spánek stále bez `r, k`.

### Doplnit (výřez pro tento modul)

- Termoregulace, dýchání, vylučování, bolest

### Fyziologie — čas, hlad, žízeň, trávení

Stav: **návrh polí**. Navazuje na [Biologie](../M02_telo_atributy/M02_telo_atributy.md#biologie) a katalog [katalog níže](../Spolecne.md#katalog-parametrů) → Fyziologie.
Enumy: [Číselníky](../Spolecne.md#číselníky).

### Rozhodnutí

| Téma | Volba |
| --- | --- |
| Časová škála | **1 herní den = 24 reálných minut** → `TimeScale = 60` |
| Trávení | **jednoduché** — jeden zásobník potravy, postupné vstřebávání |
| Druhové parametry | **společný základ + druhové modifikátory** |
| Simulace | podle uplynulého **herního času**, ne FPS; podporuje offline dopočet |

Čtyři oddělené, propojené systémy (ne jedna proměnná):

| Systém | Význam |
| --- | --- |
| **Hunger** | potřeba přijímat potravu |
| **Thirst** | potřeba přijímat vodu |
| **Digestion** | zpracování přijaté potravy → živiny / energie / voda |
| **Metabolism** | spotřeba a přeměna energie a živin |

Zvíře může být syté a podvyživené; mít energii a být dehydratované.

### Vrstvy vlastnictví

```
OrganismInstance
├── TimeState
│   ├── LastSimulationTime
│   └── SimulationVersion
├── Physiology
│   ├── HungerState
│   ├── ThirstState
│   ├── DigestionState
│   ├── Energy
│   └── Nutrition
└── (ref) OrganismDefinition
    └── PhysiologyProfile   ← BaseDefaults × SpeciesModifiers
```

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `WorldClock` | svět | `WorldTime`, `TimeScale` |
| `OrganismTimeState` | Instance | poslední přepočet jedince |
| `HungerState` / `ThirstState` / `DigestionState` | Instance | aktuální stav |
| `Energy`, `Nutrition` | Instance | krátkodobá / dlouhodobá |
| `PhysiologyBaseDefaults` | sdílená data | výchozí sazby (podle šablony / dietní třídy) |
| `PhysiologyModifiers` | Species | násobiče a přepisy druhu |
| `PhysiologyProfile` | Species (computed nebo materializovaný) | výsledné sazby pro simulaci |

#### Druhové parametry — společný základ + modifikátory

1. **Base** — společné výchozí sazby (např. podle `DietType` / velikostní šablony).
2. **Modifiers** na druhu — násobiče (`HungerRateMult`, `DigestionRateMult`, …) a volitelné absolutní přepisy.
3. **Efektivní profil** = `base × modifier` (případně override), uložený nebo dopočítaný při načtení druhu.

Později lze Base doplnit vzorci z hmotnosti; dnes hmotnost není jediný zdroj pravdy.

### 1. Simulation Time

| Id | DataType | Owner | Storage | Unit | Description |
| --- | --- | --- | --- | --- | --- |
| `WorldTime` | Integer (long) | World | stored | herní s | aktuální herní čas |
| `TimeScale` | Float | World | stored | — | výchozí **60** (1 s reálná ≈ 1 herní minuta) |
| `LastSimulationTime` | Integer (long) | Instance | stored | herní s | poslední přepočet jedince |
| `SimulationDelta` | Integer (long) | — | computed | herní s | `WorldTime − LastSimulationTime` |
| `SimulationVersion` | Integer | Instance | stored | — | verze výpočtového modelu |

Přepočet na herní dny:

\[
\Delta t_{\mathrm{days}} = \frac{\mathrm{WorldTime} - \mathrm{LastSimulationTime}}{86400}
\]

| Reálný čas | Herní čas (při ×60) |
| --- | --- |
| 1 s | 1 min |
| 1 min | 1 h |
| 24 min | 1 den |
| 1 h | 2,5 dne |

Fyziologické sazby definovat **za herní den** (případně za herní hodinu u trávení). Offline: stejný Δt, analytický nebo dělený krok.

### 2. Hunger

Hlad = **míra nenaplněné potřeby potravy** (vyšší = horší). Příjem jídla nejdřív plní `DigestionState`, ne okamžitě Energy/Nutrition.

#### Instance — `HungerState`

| Id | DataType | Range | Storage | Description |
| --- | --- | --- | --- | --- |
| `Value` | Float | 0–100 | stored | aktuální hlad |
| `Appetite` | Float | 0–100 | stored | chuť přijímat potravu |
| `Satiety` | Float | 0–100 | stored | pocit nasycení (souvisí s trávením; ≠ přesný opak `Value`) |
| `LastMealTime` | Integer (long) | — | stored | herní s posledního příjmu |

`HungerLevel` = **computed** enum z `Value` (viz Ciselniky).

#### Species — sazby (efektivní profil)

| Id | DataType | Unit | Description |
| --- | --- | --- | --- |
| `BaseHungerRate` | Float | body / herní den | \(r_h\) |
| `ActivityHungerRate` | Float | body / herní den | \(k_a\) při A = 1 |
| `HungerRecoveryRate` | Float | body / herní den | pokles hladu při vstřebávání / sytosti |
| `CriticalHungerThreshold` | Float | 0–100 | práh kritických důsledků |

\[
\frac{dH}{dt} = r_h + k_a \cdot A,\quad H \in [0,100]
\]

`A` = aktivita 0–1. Další vlivy (nemoc, teplota) později jako modifikátory.

### 3. Thirst a Hydration

Odděleně: **Thirst** = potřeba vody; **Hydration** = stav zavodnění.

#### Instance — `ThirstState`

| Id | DataType | Range | Storage | Description |
| --- | --- | --- | --- | --- |
| `Value` | Float | 0–100 | stored | míra žízně |
| `Hydration` | Float | 0–100 | stored | stav hydratace (vyšší = lepší) |
| `LastDrinkTime` | Integer (long) | — | stored | herní s posledního napití |

`ThirstLevel` = **computed** z `Value`.

#### Species — sazby

| Id | DataType | Unit | Description |
| --- | --- | --- | --- |
| `BaseWaterLoss` | Float | ml / herní den | \(r_w\) |
| `ActivityWaterLoss` | Float | ml / herní den | \(k_w\) při A = 1 |
| `WaterRequirement` | Float | ml / herní den | referenční denní potřeba |
| `HydrationRecoveryRate` | Float | body / herní den | regenerace při příjmu |
| `CriticalThirstThreshold` | Float | 0–100 | práh kritických důsledků |

\[
W_{\mathrm{loss}} = (r_w + k_w \cdot A) \cdot \Delta t
\]

Napití / voda z potravy: ↑ `Hydration`, ↓ `Thirst`, zápis `LastDrinkTime`.  
Teplotní ztráty = pozdější modifikátor.

### 4. Digestion (jednoduchý zásobník)

Bez žaludku / střev / orgánů. Jeden zásobník; další sousto se **přičte**.

```
FoodIntake → DigestionState (Remaining*) → Absorption
                → Energy / Nutrition / Hydration
```

#### Instance — `DigestionState`

| Id | DataType | Unit | Storage | Description |
| --- | --- | --- | --- | --- |
| `RemainingEnergyKJ` | Float | kJ | stored | energie čekající na vstřebání |
| `RemainingNutrients` | Float | jednotky | stored | zbývající živiny |
| `RemainingWaterML` | Float | ml | stored | voda v potravě |
| `DigestiveLoad` | Float | 0–100 | stored nebo computed | zatížení zásobníku vs kapacita |
| `LastDigestionTime` | Integer (long) | herní s | stored | poslední krok trávení |

`DigestionStatus` = **computed** (`Empty` / `Digesting` / `Full`).

#### Species — sazby

| Id | DataType | Unit | Description |
| --- | --- | --- | --- |
| `DigestionRate` | Float | podíl / herní hodina | \(r_d\) |
| `EnergyAbsorptionEfficiency` | Float | 0–1 | účinnost energie |
| `NutrientAbsorptionEfficiency` | Float | 0–1 | účinnost živin |
| `WaterAbsorptionEfficiency` | Float | 0–1 | účinnost vody z potravy |
| `StomachCapacityKJ` | Float | kJ | herní limit zásobníku (ne anatomický objem) |

Zpracování složky \(R\):

\[
D = \min\bigl(R,\; R \cdot r_d \cdot \Delta t_{\mathrm{hours}}\bigr),\quad
\mathrm{Absorbed} = D \cdot \mathrm{Efficiency}
\]

Neabsorbovaný zbytek v 1. verzi = odpad (bez simulace výkalů).

### 5. Energy, Nutrition, Metabolism

| Veličina | Charakter | Orientace |
| --- | --- | --- |
| `Energy` | krátkodobá výkonnost | vyšší = lepší; strop `MaxEnergy` |
| `Nutrition` | dlouhodobá výživa | vyšší = lepší |
| Metabolism | spotřeba / regenerace / zásoby | sazby druhu + aktivita |

| Id | Owner | Storage | Description |
| --- | --- | --- | --- |
| `Energy` | Instance | stored | 0…`MaxEnergy` |
| `Nutrition` | Instance | stored | 0–100 |
| `MaxEnergy` | Instance | computed | `50 + Nutrition * 0.5` (stávající vzorec) |
| `Fatigue` (`Unava`) | Instance | stored (body); stupeň computed | body únavy (odsouhlaseno t1288u, t1292u, t1306u). Starý vzorec `MaxEnergy − Energy` je nahrazený. 0–100 = stav ověřené simulace, ne cílový model |
| `BaseEnergyDrain` | Species profile | — | \(r_e\) body / den |
| `ActivityEnergyDrain` | Species profile | — | \(k_e\) |

\[
\frac{dE}{dt} = -r_e - k_e \cdot A
\]

Dlouhý hlad → klesá `Nutrition` → nižší `MaxEnergy` a horší regenerace (katalog).  
**Příjem jídla neplní Energy/Nutrition okamžitě** — jen přes Digestion → Absorption.  
Složení sousta: schéma `FoodNutrition` ze [Spolecne Vyziva](../Spolecne.md#mapování-spolecne) (kJ/100 g → `RemainingEnergyKJ`).

### 6. Propojení (tok)

```
Simulation Δt
    → Hunger ↑, Thirst ↑ / Hydration ↓, Energy ↓ (metabolismus)
Food / Water intake
    → Digestion zásobník (+ voda i do Hydration dle efficiency)
Digestion tick
    → Energy, Nutrition, Hydration ↑; Hunger/Satiety/Appetite úprava
Nutrition (dlouhodobě)
    → MaxEnergy, regenerace
```

Needs (`NeedState`) odkazují na `Hunger.Value` / `Thirst.Value` — bez druhé kopie hodnoty ([Needs](#needs--datový-model)).

### 7. Záměrně mimo 1. verzi

Jednotlivé orgány, enzymy, separátní makroživiny, mikroflóra, výkaly/moč, elektrolyty, hormony hladu. Model počítá s pozdějším rozšířením zásobníku.

### 8. Pořadí doplnění hodnot

1. WorldClock + `OrganismTimeState`
2. Hunger + Thirst sazby (base × modifiers) a prahy
3. Digestion zásobník + absorption
4. Energy / Nutrition / metabolismus
5. Offline skok Δt

### Doplnit

- Konkrétní čísla BaseDefaults (šablony podle diet / velikosti)
- Tabulka modifikátorů pro referenční druhy (kůň, jelen, vlk)
- Mapování `NeedId` → `Hunger.Value` / `Thirst.Value`
- Teplotní modifikátor ztrát vody
- Důsledky prahů žízně na zdraví / chování
- Spánek (stále kostra) — stejný časový zdroj

### Needs — datový model

Stav: **kostra**. Katalog: [katalog níže](../Spolecne.md#katalog-parametrů) — Needs System.

Jeden systém potřeb, **ne** jedna sada pro každý druh. Druh má `NeedProfile` (které potřeby jsou aktivní, `Importance`, `Sensitivity`).

### Objekty

| Objekt | Owner | Pole |
| --- | --- | --- |
| `NeedDefinition` | katalog | `Id`, `Category`, `Priority`, `DecayRate`, `CriticalThreshold`, `RecoveryRate`, `IsSpeciesSpecific` |
| `NeedProfileEntry` | Species | `NeedId`, `Importance`, `Sensitivity`, `IsActive` |
| `NeedState` | Instance | `NeedId`, `CurrentValue`, `Importance` (přepis), `Sensitivity` (přepis), `IsActive` |

`CurrentValue` = **nenaplnění** 0 (uspokojeno) … 100 (kritické).

Kategorie potřeb (štítek definice, ne enum kódu hry, dokud se neuzavře): Basic, Safety, Social, Psychological, Extended, SpeciesSpecific.

### Enum vs katalog

| | |
| --- | --- |
| Katalog | `NeedCatalog` — Hunger, Thirst, Sleep, Safety, Companionship, … nové potřeby bez změny enumu |
| Číslo | `CurrentValue`, váhy, rychlosti |
| Ne enum | seznam všech potřeb |

Fyziologické hodnoty (Hlad, Žízeň, Energie, …) žijí v [Fyziologie — datový model](#fyziologie--čas-hlad-žízeň-trávení). `NeedState` na ně odkazuje, nekopíruje je podruhé. Návrh mapování: `Hunger` → `HungerState.Value`, `Thirst` → `ThirstState.Value` (Hydration není Need). Pravidlo pro Sleep / Nutrition **doplnit**.

Hunting / Foraging / Play jsou aktivity v [Behavior](../M06_rozhodovani_cinnosti/M06_rozhodovani_cinnosti.md#behavior--datový-model), ne potřeby.

### Doplnit

- Pořadí priorit (přežití → bezpečí → …) vs váhy v profilu
- Decay pro žízeň, spánek, termo
- Které Needs jsou jen drive bez vlastní uložené veličiny

#### FoodNutrition (z Vyziva_PARAMETRY)

Definice jedlé položky / části — vstup do Digestion při příjmu. Žije na materiálu / `AnatomyPart`, ne jako stav organismu.

| Id | Jednotka | Význam |
| --- | --- | --- |
| `EnergieKJ_100g` | kJ/100 g | **kanonická** energie |
| `EnergieKcal_100g` | kcal/100 g? | informativní (1 kcal = 4,184 kJ) |
| `BilkovinyG_100g` | g/100 g | |
| `TukyG_100g` | g/100 g | |
| `SacharidyG_100g` | g/100 g | by difference (+ vláknina dle zdroje) |
| `VlakninaG_100g` | g/100 g | |
| `StavUpravy` | enum | `syrove` / `varene` / `susene` / `vyluhovane` / `mlete` |
| `JedlaCast` | string | co se jí (dužina, maso, mléko…) |
| `JedPritomen` | bool | toxická látka? |
| `JedLatka` | string? | název / skupina |
| `JedDavka` | string? | jen ze zdroje, nevymýšlet LD |
| `JedZpusob` | text | jak se jed uvolní / sníží úpravou |
| `JedCast` | string? | kde (jádra vs dužina) |
| `Efekty[]` | `{Typ, Trvani, Podminka, Popis}` | herní; `Typ`: `leceni` / `otrava` / `posileni` — **≠** tabulka živin |
| `TrvanlivostDni` | float? | skladování |
| `Kazivost` | enum | `nizka` / `stredni` / `vysoka` |
| `Skladovani` | string? | podmínka skladu |

Při jídle: hmotnost × kJ/100 g → `RemainingEnergyKJ` (+ živiny; voda z potravy zvlášť, pokud známa).

#### DietType

| Enum | Resources `DruhStravy` |
| --- | --- |
| `Herbivore` | `bylozravec` |
| `Carnivore` | `masozravec` |
| `Omnivore` | `vsezravec` |
| `Insectivore` | doplnit do Resources, pokud bude potřeba |
| `Piscivore` | stejně |
| `Frugivore` | stejně |
| `Nectarivore` | stejně |

#### HungerLevel

Dopočítaný štítek z `Hunger.Value` (výpočty běží na floatu):

| Enum | Rozsah (návrh) |
| --- | --- |
| `Satiated` | 0–10 |
| `SlightlyHungry` | 11–30 |
| `Hungry` | 31–50 |
| `VeryHungry` | 51–70 |
| `Starving` | 71–90 |
| `Critical` | 91–100 |

#### ThirstLevel

Stejná pásma jako HungerLevel: `Hydrated`, `SlightlyThirsty`, `Thirsty`, `VeryThirsty`, `Dehydrated`, `Critical`.

#### DigestionStatus

Dopočítané: `Empty`, `Digesting`, `Full` — z `DigestiveLoad` / kapacity zásobníku.

#### FoodPrepState

`Raw` (`syrove`), `Cooked` (`varene`), `Dried` (`susene`), `Leached` (`vyluhovane`), `Milled` (`mlete`).

#### SpoilRate

`Low` / `Medium` / `High` ↔ `nizka` / `stredni` / `vysoka` (Vyziva `Kazivost`).

### Katalogy (ne enumy) (výřez pro tento modul)

Nové položky se přidávají v datech.

| Katalog | Příklady | Poznámka |
| --- | --- | --- |
| `NeedCatalog` | Hunger, Thirst, Sleep, Safety, Companionship | |

#### Needs System

Univerzální systém potřeb pro lidi i zvířata. **Jeden systém, různé profily** — ne stejný seznam aktivních potřeb u všech entit.

`CurrentValue` = míra **nenaplnění** (0 = uspokojeno, 100 = kritické) — konzistentní s AI a s orientací Hladu.

##### Technický model

**NeedDefinition** (katalog): Id, Category, Priority, DecayRate, CriticalThreshold, RecoveryRate, IsSpeciesSpecific.  
**NeedState** (instance): NeedId, CurrentValue, Importance, Sensitivity, IsActive.  
**NeedProfile** (druh / jedinec): které potřeby jsou aktivní + váhy.

Ne každá položka katalogu = samostatná uložená veličina. Stav často žije jinde; Needs řídí prioritu a drive:

| Systém | Co typicky nese |
| --- | --- |
| Physiology | Hunger, Thirst, Sleep, Energy, Nutrition (+ později termo…) |
| Health | Health, Pain, Injury, Hygiene |
| Social | Companionship, Belonging, Acceptance (jako Need) |
| Psychology | Autonomy, Competence, Purpose, Curiosity |
| Behavior | Hunting, Foraging, Exploration, Play = **aktivity**, ne potřeby |
| Reproduction | Mating, Nesting, Parenting (stav + sociální vrstva) |

Love = Relationship; Intimacy = Need. Hunting uspokojuje Hunger.

##### Kategorie

###### Basic Needs (biologické přežití)

| Potřeba | EN | Stav u nás |
| --- | --- | --- |
| Hlad | Hunger | Fyziologie ✓ |
| Žízeň | Thirst | Fyziologie (kostra) |
| Energie | Energy | Fyziologie ✓ |
| Spánek | Sleep | Fyziologie (kostra) — **doplnit rytmus/regeneraci** |
| Výživa | Nutrition | Fyziologie ✓ |
| Termoregulace | Thermoregulation | **chybí** |
| Dýchání | Respiration | **chybí** |
| Vylučování | Excretion | **chybí** |
| Zdraví | Health | Health slot |
| Tělesná integrita | Bodily Integrity | Health / Pain — **chybí** |
| Hygiena | Hygiene | **chybí** |

###### Safety Needs

| Potřeba | EN |
| --- | --- |
| Osobní bezpečí | Personal Safety |
| Úkryt | Shelter |
| Ochrana před počasím | Weather Protection |
| Stabilita prostředí | Environmental Stability |
| Ochrana potomstva | Offspring Protection |
| Bezpečí skupiny | Group Security |
| Území | Territory |
| Bezpečné útočiště | Safe Haven |

###### Social Needs

Společnost, Sounáležitost, Přijetí, Komunikace, Přátelství*, Láska*, Rodina*, Intimita, Uznání, Spolupráce, Péče, Reprodukce.  
\*Přátelství/Láska/Rodina jako *potřeba budovat* vs. Relationship skóre k jedinci — nerozmělňovat.

###### Psychological Needs

Autonomie, Svoboda, Kompetence, Esteem, Purpose, Self-Actualization, Curiosity, Learning, Stimulation, Control, Privacy, Identity.  
U zvířat: autonomie ≈ možnost samostatného pohybu/rozhodování, ne lidská „osobní svoboda“.

###### Extended Needs

Entertainment, Play, Recreation, Exploration, Adventure, Creativity, Work Fulfillment, Aesthetics, Spirituality, Tradition, Competition, Ownership.

###### Species-Specific Needs

| Potřeba | EN | Příklad |
| --- | --- | --- |
| Migrace | Migration | sezónní přesuny |
| Hnízdění | Nesting | budování hnízda |
| Skrývání | Hiding | úkryt |
| Foraging / Hunting | | hledání potravy / lov *(aktivita ↔ drive)* |
| Grooming | Grooming | péče o srst |
| Scent Marking | | značkování |
| Social Contact | | kontakt se smečkou |
| Maternal Care | | péče o mláďata |
| Territorial Control | | kontrola území |
| Locomotion | | potřeba pohybu |
| Sensory Stimulation | | čichání, pozorování |

##### Priority gaps (doplnit přednostně)

1. **Sleep & Rest** — spánek, únava, regenerace, denní rytmus  
2. **Thermoregulation** — teplota, chlad/horko, ochrana před počasím  
3. **Pain & Discomfort** — bolest, nepohodlí, reakce na zranění  
4. **Autonomy** — svoboda pohybu, rozhodování, kontrola  
5. **Stimulation** — zvědavost, hra, objevování  
6. **Reproduction & Parenting** — partnerské, reprodukční, rodičovské potřeby  

##### Profily druhu (příklady aktivních oblastí)

| Druh | Důraz |
| --- | --- |
| Člověk | potrava, odpočinek, bezpečí, vztahy, autonomie, uznání, rozvoj |
| Vlk | potrava, voda, odpočinek, bezpečí smečky, vazby, teritorium, reprodukce |
| Jelen | potrava, voda, bezpečí, úkryt, pohyb, reprodukce, sezónní sociální kontakt |
| Rys | potrava, voda, odpočinek, bezpečí, teritorium, lov, reprodukce (samotář) |

#### Fyziologie

Tělesný stav a metabolismus — **backing store** pro Basic Needs (Hlad, Žízeň, Energie, Spánek, Výživa…).  
Formální pole: [Fyziologie — datový model](#fyziologie--čas-hlad-žízeň-trávení).  
Sociální/psychologické potřeby → Needs + Social / Psychology. Emoce/nálada → Psychology.

**Oddělené systémy:** Hunger · Thirst · Digestion · Metabolism (Energy + Nutrition).  
Nejsou jedna proměnná — sytost ≠ výživa; energie ≠ hydratace.

##### Rozhodnutí (čas + trávení + druh)

| | |
| --- | --- |
| Herní čas | **1 herní den = 24 reálných minut** (`TimeScale = 60`) |
| Trávení | **jednoduchý** zásobník (bez orgánů) |
| Druhové sazby | **společný základ + druhové modifikátory** |
| Tick | podle herního Δt, ne FPS; offline dopočet ze stejného Δt |

| Reálný | Herní (×60) |
| --- | --- |
| 1 s | 1 min |
| 1 min | 1 h |
| 24 min | 1 den |

##### Orientace stupnic (0–100)

- Hlad, Žízeň, Spánek: **vyšší = větší deficit**
- Energie, VyzivaOrganismu, Hydration: **vyšší = lepší stav**
- Satiety, Appetite: pomocné signály (ne přesný opak Hladu)

##### Uložené veličiny (Instance)

| Skupina | Pole | Význam |
| --- | --- | --- |
| Time | `LastSimulationTime`, `SimulationVersion` | poslední přepočet jedince |
| Hunger | `Value`, `Appetite`, `Satiety`, `LastMealTime` | potřeba potravy + signály |
| Thirst | `Value`, `Hydration`, `LastDrinkTime` | potřeba vody + zavodnění |
| Digestion | `RemainingEnergyKJ`, `RemainingNutrients`, `RemainingWaterML`, `DigestiveLoad` | zásobník ke vstřebání |
| Energy / Nutrition | `Energy`, `Nutrition` (`VyzivaOrganismu`) | krátkodobá výkonnost / dlouhodobá výživa |
| Sleep | `Spanek` | deficit spánku (**kostra**) |

`VyzivaOrganismu` ≠ data jídla `Vyziva` (kJ/100 g ve zdroji).

##### Dopočítané

- MaxEnergie — `MaxEnergie = 50 + VyzivaOrganismu * 0.5`
- Unava — **cílový model:** uložené body únavy, stupeň a postihy se dopočítávají (t1288u, t1292u, t1306u, t1307u). Starý vzorec `Unava = MaxEnergie - Energie` je nahrazený. Uložená únava 0–100 je stav ověřené (staré) simulace, ne cílový model.
- StavOrganismu — z prahů Energie
- `HungerLevel` / `ThirstLevel` / `DigestionStatus` — enum štítky z čísel
- Energie po kroku: `Energie = min(Energie, MaxEnergie)`

##### Species — PhysiologyProfile (base × modifiers)

Sazby **za herní den** (trávení: podíl / herní hodinu). Druh neukládá duplicitně vše od nuly — bere BaseDefaults a násobiče/přepisy.

| Skupina | Příklady sazeb |
| --- | --- |
| Hunger | `BaseHungerRate`, `ActivityHungerRate`, `HungerRecoveryRate`, `CriticalHungerThreshold` |
| Thirst | `BaseWaterLoss`, `ActivityWaterLoss`, `WaterRequirement`, `HydrationRecoveryRate`, `CriticalThirstThreshold` |
| Digestion | `DigestionRate`, efficiency E/N/voda, `StomachCapacityKJ` |
| Metabolism | `BaseEnergyDrain`, `ActivityEnergyDrain` |

##### Proměnné modelu

| Značka | Význam |
| --- | --- |
| H | Hlad (`Hunger.Value`) |
| T | Žízeň (`Thirst.Value`) |
| W | Hydration / vodní bilance |
| E | Energie |
| N | VyzivaOrganismu |
| A | Aktivita (0–1) |
| H₀ | práh dlouhého hladu (návrh: 50) |
| R, r_d | zbývající složka zásobníku; rychlost trávení |

##### Vzorce (herní čas)

- hlad: `dH/dt = r_h + k_a · A`
- energie: `dE/dt = −r_e − k_e · A`
- výživa při dlouhém hladu: `dN/dt = −r_n · max(0, H − H₀)`
- ztráta vody: `W_loss = (r_w + k_w · A) · Δt`
- trávení složky: `D = min(R, R · r_d · Δt_hours)`, `Absorbed = D · Efficiency`
- Spánek: vlastní `r, k` — **doplnit**

Neplatí `E = 100 − H`.

##### Vztahy (slovně)

- Hlad / žízeň rostou s časem a aktivitou → hledání jídla / vody
- Příjem potravy → zásobník Digestion; **ne** okamžité E/N
- Vstřebávání → ↑ E, N, Hydration; úprava H / Satiety / Appetite
- Pití (+ voda z jídla) → ↑ Hydration, ↓ Thirst
- Aktivita → ↑ spotřeba E a vody, rychlejší růst H
- Dlouhý hlad → N klesá → nižší MaxEnergie a regenerace

##### Jídlo a voda (vazba)

- Data potraviny: `Spolecne/Vyziva_PARAMETRY.md` (EnergieKJ_100g, živiny, …)
- Příjem: přičíst kJ / živiny / ml vody do `DigestionState` (limit `StomachCapacityKJ`)
- Absorption tick plní Energy / Nutrition / Hydration podle efficiency
- Odpad z neabsorbovaného zbytku v 1. verzi nesimulujeme dál

##### Prahy — Hlad → HungerLevel

| Rozsah | Enum / stav | Důsledek (návrh) |
| --- | --- | --- |
| 0–10 | Satiated | Bonus k regeneraci |
| 11–30 | SlightlyHungry | Bez postihu |
| 31–50 | Hungry | Mírný pokles regenerace |
| 51–70 | VeryHungry | Snížení výdrže |
| 71–90 | Starving | Výrazné snížení výdrže |
| 91–100 | Critical | Ztráta energie, poškození zdraví |

##### Prahy — Žízeň → ThirstLevel

Stejná pásma jako Hlad.  
Popisky: Hydrated → SlightlyThirsty → Thirsty → VeryThirsty → Dehydrated → Critical.  
Důsledky: **doplnit** (odděleně od hladu).

##### Prahy — DigestionStatus

| Stav | Podmínka (návrh) |
| --- | --- |
| Empty | zásobník ≈ 0 |
| Digesting | 0 &lt; load &lt; kapacita |
| Full | u / nad `StomachCapacityKJ` |

##### Prahy — Energie → StavOrganismu

| Rozsah | Stav | Důsledek |
| --- | --- | --- |
| 80–100 | Optimální | Plná výkonnost |
| 50–79 | Unavená | Mírně snížená výdrž |
| 25–49 | Vyčerpaná | Omezení práce a pohybu |
| 1–24 | Kritická | Výrazně omezená aktivita |
| 0 | Kolaps | Neschopnost pokračovat v činnosti |

##### Prahy — VyzivaOrganismu

| Rozsah | Stav | Důsledek |
| --- | --- | --- |
| 80–100 | Dobrá | Plné MaxEnergie |
| 50–79 | Slabší | Nižší strop energie, pomalejší regenerace |
| 25–49 | Špatná | Výrazný strop + horší hojení |
| 0–24 | Kritická | Těžké omezení výkonu a zdraví |

##### Prahy — Spánek (kostra)

Stejná pásma jako Hlad.  
Popisky: Vyspání → … → Kritický spánkový deficit.  
Důsledky: **doplnit**. Stejný `WorldTime` jako ostatní fyziologie.

##### Společný základ sociálních potřeb

Druh čerpá podmnožinu podle profilu. Kategorie: Social / Reproduction / Individual.

| Kategorie | Potřeba | Člověk | Zvíře |
| --- | --- | --- | --- |
| Social | Společnost | ✓ | ✓ |
| Social | Sounáležitost | ✓ | ✓ |
| Social | Komunikace | ✓ | ✓ |
| Social | Sociální vazby | ✓ | ✓ |
| Social | Bezpečí skupiny | ✓ | ✓ |
| Social | Hierarchie | ✓ | ✓ |
| Social | Spolupráce | ✓ | ✓ |
| Social | Hra | ✓ | ✓ |
| Social | Uznání a respekt | ✓ | — |
| Reproduction | Páření | ✓ | ✓ |
| Reproduction | Péče o potomstvo | ✓ | ✓ |
| Individual | Soukromí / samostatnost | ✓ | ✓ |

##### Katalog — člověk (rozšíření)

| Potřeba | EN | Význam |
| --- | --- | --- |
| Společnost | Companionship | Být mezi lidmi |
| Sounáležitost | Belonging | Někam patřit |
| Bezpečí | Social Security | Ochrana a důvěra |
| Komunikace | Communication | Sdílení informací |
| Přijetí | Acceptance | Být přijímán |
| Vztahy | Relationships | Přátelství, partnerství, rodina |
| Uznání | Recognition | Ocenění a respekt |
| Status | Social Status | Postavení ve skupině |
| Spolupráce | Cooperation | Společné cíle |
| Péče | Caregiving | Poskytovat / přijímat péči |
| Intimita | Intimacy | Blízkost a důvěrné vztahy |
| Reprodukce | Reproduction | Partnerské a rodičovské potřeby |

##### Katalog — zvířata (rozšíření)

Odlišné podle druhu (společenská vs. samotářská). Společenská: vlci, koně, primáti… Samotářská: rysi, medvědi, tygři…

| Potřeba | EN | Význam |
| --- | --- | --- |
| Skupinová příslušnost | Group Belonging | Žít ve skupině |
| Sociální kontakt | Social Contact | Kontakt se stejným druhem |
| Vazba | Social Bonding | Dlouhodobé vztahy |
| Hierarchie | Social Hierarchy | Postavení ve skupině |
| Teritorialita | Territoriality | Ochrana území |
| Páření | Mating | Vyhledávání partnera |
| Rodičovská péče | Parental Care | Péče o potomstvo |
| Spolupráce | Cooperation | Lov, obrana, pohyb |
| Grooming | Grooming | Čištění / upevnění vztahů |
| Hra | Play | Sociální učení |
| Komunikace | Communication | Pachové, zvukové, vizuální signály |
| Samostatnost | Solitude | Individuální prostor |

##### Profil druhu (síla drive, 0–100)

Nedávat každému organismu všechny potřeby. Druh má profil: které sociální potřeby má a jak silně.
Hodnoty ilustrativní (ne věda).

| Vlastnost | Člověk | Vlk | Jelen | Rys |
| --- | --- | --- | --- | --- |
| Social drive | 90 | 90 | 75 | 15 |
| Group bonding | 90 | 95 | 80 | 10 |
| Hierarchy | 70 | 85 | 65 | 20 |
| Territoriality | 40 | 70 | 80 | 95 |
| Parental care | 90 | 90 | 85 | 80 |
| Cooperation | 95 | 90 | 65 | 10 |

Sběr výchozích temperamentů / stádního chování: `Spolecne/ZivaBytost_PARAMETRY.md`, `Zivocichove/_PARAMETRY.md`.
