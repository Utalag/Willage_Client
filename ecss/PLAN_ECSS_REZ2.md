# Plán ECSS řez 2: model parametrů, napojení modulů, logika

Stav: NÁVRH k rozhodnutí Jana. Jen plán, žádný kód. Větev `ecss-rez-2`, základ `origin/main` 7ac6316 plus inventář `13b6a73`.

Cíl podle Jana: ze seznamu parametrů v inventáři nejdřív složit model, pak napojovat moduly a až potom přidávat logiku.

Značky: **(o)** ověřeno v repu při psaní plánu, **(i)** převzato z inventáře nebo studie bez nového ověření, **NÁVRH** je doporučení, ne rozhodnutí.

## 1. Vstupy a zdroje pravdy

| Zdroj | Co z něj plán bere |
| --- | --- |
| `ecss/INVENTAR_PARAMETRU.md`, `ecss/inventar-parametru.csv` | 104 skupin, stav, zdroj hodnoty, mezery. CSV je strojová pravda pro přílohu A. |
| `ecss/KONCEPT_ECSS.md` | škála 0 až 1000, kotvy 400/700/800/1000, vlastnosti a dílčí metriky |
| `ecss/PLAN_ECSS_REZ1.md` sekce 0.4 až 0.7 | P1 až P8, E1-01, E1-05, E1-16 až E1-22, rozhodnutí o Inteligenci zvířat, Q1 až Q7, otisk a `--regeneruj` |
| `ecss/STUDIE_VYUZITI_V_ORGANISMU.md` sekce 2, 9, 10 | návrhy 2.1 až 2.13, co umí a chybí, pořadí kroků 1 až 9 |
| `organismus/M01_*` až `organismus/M06_*` | specifikace modulů s kódem. Pozn. (o): `docs/Resources/Organismus` obsahuje jen `M01_identita.md`, checklist a diagramy, specifikace M01 až M20 jsou v `organismus/`. |
| `organismus/ZASADY_API.md` | povrch API (1.10), verzování (8), testy (9), slot konfigurace M06 chybí (10) |

Ověřený výchozí stav (o):

- ECSS model `ecss-model-1a-2` má 5 vlastností (strength, ground_movement, endurance, intelligence, smell) a 28 metrik, z toho 10 dílčích metrik Inteligence. Katalog `ecss-katalog-1a-3` má 5 entit s proveniencí u každé hodnoty.
- Adaptér mapuje do Organismu jen rychlosti po zemi a dosah čichu (`WillageAdapter.cs`), plus náhledy stupňů a rozsahy vlastností. Klíče letu a plavání v adaptéru jsou, metriky v modelu ne.
- `EcssGeneratedPresets` je `internal` v `Willage.Organism.Tests`, hlavička nese verze a otisk. **Žádný test Organismu ho dnes nečte**, testy dál používají ruční `ReferenceCreatures`.
- Ruční a generované hodnoty se liší, např. vlk Síla 12 vs 11 a Odolnost 18 vs 12, zajíc Síla 3 vs 2. Generované stupně atributů jsou ale jen nezávazný náhled (E1-06, studie 2.1 a 2.13), ne hodnoty k převzetí; atributy zůstávají ruční do rozhodnutí o herní škále. U surových hodnot (rychlosti, dosah čichu) by přepnutí testů změnilo chování.
- `cs/Willage.Organism` nemá žádnou referenci na ECSS, verze ani otisk. Směr závislostí sedí.
- `OrganismDefinition` má sloty M01 až M05, slot M06 chybí. `MovementMode` zná jen pozemní režimy. `EntityId` v identitě a `LifeStage` chybí.
- Moduly M07 až M20 nemají v `cs/Willage.Organism` žádný kód.

## 2. Mapa 104 skupin

Úplná mapa po řádcích je v příloze A. Souhrn:

| Fáze (NÁVRH) | Skupin | Co to je |
| --- | --- | --- |
| F1 model | 13 | biologické druhové veličiny, které dnes ECSS nemá nebo má jen částečně |
| F2 napojení | 5 | preset, odchylky, validace lapsů, provenience, mapování na existující `Species*` |
| F3 logika | 6 | chybějící chování M01 až M06 nad daty z F1 a F2 |
| B beze změny | 15 | konfigurace a stav Organismu, existuje, ECSS se jich netýká (studie 2.13) |
| P později | 65 | mimo řez 2, důvod v R2-12 a R2-13 |

Pravidlo přiřazení (NÁVRH, viz R2-03): do ECSS modelu patří jen skupiny, jejichž zdroj hodnoty v inventáři obsahuje `katalog ECSS` nebo `převodník` a jsou to biologické veličiny druhu. Herní pravidla a ladění (Danger, Rarity, prahy vnímání, konfigurace M06) zůstávají konfigurací Organismu.

## 3. Fáze

Společné pro všechny kroky:

- ECSS nezná Organismus, adaptér zná obojí, generovaný preset je jediná cesta hodnot druhu do Organismu. Kontrola: `grep -ri ecss --include=*.cs cs/Willage.Organism` je prázdný.
- Hashe, goldeny a otisky Organismu (`DecisionTraceEqualityTests`, `ScenarioTests`, testy řezů 3B až 5C) se bez souhlasu Jana nemění. Každá změna očekávaného záznamu se vyjmenuje v reportu.
- Veřejný povrch Organismu se nemění (P3). Každá výjimka jen po rozhodnutí Jana se zápisem v `ZASADY_API.md`.
- Každý krok: zelené testy Ecss, Organism, Gen, `kontrola_shody`, druhé `--regeneruj` beze změn, 0 em-dashů. Testy pokrývají vlka a aspoň jednoho býložravce (jelen, zajíc).
- Vlk je jen vzorek. Žádná větev kódu podle id druhu, mechaniky jdou z dat druhu a štítků.

### F0 Předpoklady (bez kódu)

| Krok | Cíl | Hotovo, když | Dopad |
| --- | --- | --- | --- |
| F0.1 | Vzorce prototypu z Google tabulky v repu (P4, studie 10 krok 1) | vzorce zapsané v `ecss/` a u každého ověřeno, že nepoužívá min, max ani percentil přes katalog (kritérium Jana) | žádný na kód |
| F0.2 | Rozhodnutí R2-01 až R2-06 před F0.1 a F1.3; R2-09 až R2-11 před F1.1, F1.2 a F1.5 | Jan odpoví | žádný |

### F1 Model (ECSS a katalog)

| Krok | Cíl | Hotovo, když | API / hashe / testy |
| --- | --- | --- | --- |
| F1.1 | Drobnost (a), zařazení do F1 schválil Jan: konstanty kódu a verze, forma viz R2-09 | změna kterékoli konstanty (stropy 700/800/1000, kotvy `DegreePreview`, faktory 0,6/0,4, práh 100 `WideSpreadPoints`) zneplatní otisk nebo vynutí novou verzi, hlídá to test | Organismus beze změny; ECSS otisk se změní, presety se jednou přegenerují |
| F1.2 | Drobnost (b), zařazení do F1 schválil Jan: `--regeneruj` skončí nenulovým kódem při chybě validace adaptéru, forma viz R2-10 | test s chybnými daty: kód není 0, varování kód nemění | jen `Willage.Ecss.Tests` |
| F1.3 | Nové metriky a vlastnosti modelu pro skupiny F1 z přílohy A, s kotvami podle F0.1 | každá nová metrika má jednotku, směr, kotvy s proveniencí; validace modelu bez chyb | model a katalog dostanou novou verzi; testy Ecss na počty vlastností a metrik se upraví (dnes asertují 5 entit a 5 vlastností) |
| F1.4 | Surové hodnoty pro entity v rozsahu R2-02 | každá hodnota má provenienci (měřená/odhadnutá/smyšlená + zdroj), neznámá je null, ne 0; let a plavání podle P2 a E1-17 | katalog nová verze; `prehled-skal.md` se přegeneruje |
| F1.5 | Validace lapsů nových metrik v ECSS (pořadí rychlostí, výživa, bezpečná vzdálenost vs zrak) | laps je nález validace s kódem; které lapsy jsou chyba a které varování rozhodne Jan (R2-11) | jen ECSS |

### F2 Napojení na M01 až M06

| Krok | Cíl | Hotovo, když | API / hashe / testy |
| --- | --- | --- | --- |
| F2.1 | Adaptér mapuje metriky F1 na pole `SpeciesIdentity`, `SpeciesAnatomy`, `SpeciesNeeds`, `SpeciesNutrition`, `SpeciesPerception`, `SpeciesMovement` | každý klíč adaptéru odpovídá existujícímu poli Organismu (test přes reflexi v testovacím projektu); neexistující klíče jsou výslovně označené jako budoucí (dnes `FlightCruiseSpeedMS`, `FlightMaxSpeedMS`, `SwimCruiseSpeedMS`, `SwimMaxSpeedMS`) nebo jako mezivýsledek (`TrotSpeedMS` a `SprintSpeedMS` se převádějí na `TrotSpeedMult` a `SprintSpeedMult`) | adaptér nová verze; Organismus beze změny |
| F2.2 | Generovaný preset rozšířený tak, aby z něj šlo v testech sestavit `OrganismDefinition.Load` pro vlka, jelena, zajíce a člověka | test sestaví definici z presetu a projde `Load` bez výjimky | preset zůstává `internal` v testech (P3); veřejné API beze změny |
| F2.3 | Srovnávací test generované vs ruční hodnoty (`ReferenceCreatures`) | test vypíše rozdíly po polích, stupně atributů označené jako náhled; přípustnou odchylku nestanovuji, rozhodne Jan (R2-07) | hashe a goldeny beze změny, scénáře dál na ručních hodnotách |
| F2.4 | Odchylky na všechny parametry presetu (studie 2.4) | odchylka na nový parametr projde mezemi E1-20 a `deviation_stale` | jen ECSS a adaptér |
| F2.5 | Provenience v debug výstupu (studie 2.12) | debug výpis ukáže verze a otisk vedle konfigurace modulů | formát logu a záznam scénáře beze změny, jinak R2-08 |

### F3 Logika po modulech

Každý modul vlastní řez s vlastním plánem, auditem a souhlasem Jana. Kandidáti (o, chybí v kódu): M01 `LifeStage` a kontrola `LifespanDays`; M04 individuální dosahy a seznamy whitelist/blacklist z dat; M05 režimy letu a plavání; M06 prahy nebezpečnosti (OPEN.13) a násobiče kandidáta. Pořadí, rozsah a kritéria hotovosti F3 nejsou rozhodnuté (R2-12). Každý takový řez pravděpodobně mění hashe a goldeny, proto vyžaduje výslovný souhlas.

### Závislosti a kapacita

- Pořadí F0.1, F1.3, F1.4, F2.1, F2.2, F2.3. Cyklus není: ECSS nečte Organismus, F2 jen čte výstup F1.
- F1.1 a F1.2 jsou nezávislé, jdou první (malé, mění jen ECSS).
- Úzké hrdlo je data, ne kód: F1.4 potřebuje surové hodnoty s proveniencí. Při 21 entitách a desítkách nových metrik jde o stovky hodnot, při 5 entitách o desítky (o: dnes 28 hodnot na entitu).
- F1.3 až F1.5 se překrývají s fází 1C plánu řezu 1 (sekce 11.4). Bez R2-01 hrozí dvojí plán téže práce.

### Dopad na testy (odhad)

- Ecss: asertace počtu entit, vlastností a metrik, kontrola regenerace, nové testy validace a otisku. Desítky změněných řádků.
- Organism: nové testy v testovacím projektu (F2.2, F2.3), existující testy beze změny. Pokud Jan zvolí přepnutí na generované presety, změní se většina scénářů; to není součást řezu 2 bez rozhodnutí.

## 4. Rozhodnutí pro Jana

| ID | Otázka | Varianty | NÁVRH |
| --- | --- | --- | --- |
| R2-01 | Vztah řezu 2 k fázi 1C | a) F1 převezme 1C; b) 1C zvlášť před řezem 2 | a), sekce 11.4 plánu řezu 1 se odkáže sem |
| R2-02 | Rozsah entit F1 | a) 5 entit 1A; b) hlavní katalog 21 entit (P5) | a) pro nové metriky, 21 entit až po E1-16, E1-17 a E1-28 |
| R2-03 | Co patří do ECSS modelu | a) pravidlo podle zdroje hodnoty v inventáři (sekce 2); b) výběr po skupinách Janem | a), příloha A jako výchozí seznam k odsouhlasení |
| R2-04 | Anatomie částí těla (řádek 5, návrh 5) | a) v F1; b) mimo řez 2 | b), v F1 jen rozměry a hmotnost druhu (řádek 4); části těla až po odladění v tabulce (studie 10 krok 2) |
| R2-05 | Let a plavání (řádek 20) | a) metriky v F1, logika v F3; b) celé mimo řez 2 | a) jen metriky a až po vyjmenování plavců (E1-17); logika M05 vlastní řez |
| R2-06 | Kdo a jak dodá vzorce prototypu (F0.1) | a) export listů se vzorci do `ecss/`; b) přístup pro čtení k tabulce | a), strojově čitelné a verzované |
| R2-07 | Přepnutí testů Organismu na generované presety a přípustná odchylka | a) v řezu 2 jen srovnávací test; b) přepnout se zápisem změn hashů | a); kritérium přípustné odchylky chybí, určí Jan; stupně atributů se nepřepínají do rozhodnutí E1-06 |
| R2-08 | Provenience v záznamu scénáře | a) jen debug výstup; b) i záznam scénáře (mění hashe a goldeny) | a), shodně se studií 2.12 |
| R2-09 | Forma drobnosti (a) | a) ruční zvýšení `AdapterVersion` + test, který hlídá hodnoty konstant; b) konstanty do otisku | b), nejde je zapomenout; práh 100 je v jádru ECSS (`EcssValidator`), ne v adaptéru, takže samotná `AdapterVersion` ho nepokryje |
| R2-10 | Chování `--regeneruj` při chybě | a) zapsat výstupy a skončit nenulovým kódem; b) nezapsat a skončit nenulovým kódem | b), chybný stav se nedostane do repa; varování kód nemění |
| R2-11 | Lapsy jako chyba nebo varování | a) chyba blokuje generování; b) varování | otevřené: hodnoty výživy a bezpečné vzdálenosti nejsou rozhodnuté (studie 9), NÁVRH b) do rozhodnutí hodnot |
| R2-12 | F3: pořadí, rozsah a kritéria | a) rozhodnout teď; b) až po F2 | b); kandidát na první M01 `LifeStage` (malý, ověřeně chybí) |
| R2-13 | Co nebrat do řezu 2 | viz níže | potvrdit seznam |

Mimo řez 2 (NÁVRH, R2-13):

- M07 až M20 (48 skupin, řádky 31 až 78): moduly nemají kód ani odsouhlasené checklisty; model bez spotřebitele by byl spekulace.
- Generování jedince v Organismu, `EntityId`, semeno, genetika a dědičnost (řádky 3 jen část, 87, 88, 95): mění veřejné API, studie 10 krok 5 vyžaduje rozhodnutí Jana a zápis v `ZASADY_API.md`.
- Schéma parametru jako runtime struktura, vrstvy výkonu, uložení a svět (81, 90, 92): bez spotřebitele v M01 až M06.
- Autonomie a manuální výjimky Inteligence zvířat (E1-28 až E1-33): čekají na odladění v tabulce.
- Zbraně, zranitelnosti, domestikovatelnost, ekologie (návrhy 8 až 11): závisí na anatomii a modulech bez kódu.
- Atributy z náhledu stupňů jako závazné hodnoty (E1-06, E1-13, studie 2.13).

## 5. Rizika

- Data místo kódu: F1.4 může být větší než celý kód řezu. Nekvalitní odhady s proveniencí "smyšlená" by se staly zdrojem pravdy.
- Dvojí plán s 1C (R2-01).
- Adaptér dnes obsahuje klíče polí, která v Organismu neexistují (`SpeciesMovement.FlightCruiseSpeedMS` aj.), kontrakt adaptéru proti Organismu není testem hlídaný (F2.1).
- Generovaný preset není spotřebovaný žádným testem Organismu, takže dnes chybu mapování nic nezachytí.
- Rozdíly ruční vs generované hodnoty (vlk Odolnost 18 vs 12) mohou ukázat, že kalibrace ECSS nebo ruční hodnoty jsou chybně; o tom, co platí, rozhoduje Jan.
- Stav "existuje" v inventáři je převzatý z tabulky a ověřený jen namátkou.

## Příloha A: mapa skupin

Sloupce: ř. = řádek CSV (hlavička je řádek 1); ECSS dnes a Organismus dnes: ano, část, ne; (o) ověřeno v repu, (i) převzato z inventáře; Čte = modul, který hodnotu spotřebuje; Fáze = NÁVRH.

| ř. | Blok | Skupina | Stav inv. | ECSS dnes | Organismus dnes | Čte | Fáze |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 2 | M01 | Identita / Druh | existuje | část (o) | ano (o) | M01 | F1 |
| 3 | M01 | Identita / Jedinec | částečně | ne (o) | část (o) | M01 | F3 |
| 4 | M02 | Anatomie / Druh a jedinec | existuje | ne (o) | ano (o) | M02 | F1 |
| 5 | M02 | Anatomie / Části těla | chybí | ne (o) | ne (i) | M02 | P |
| 6 | M02 | Atributy / Druh a jedinec | existuje | část (o) | ano (o) | M02 | B |
| 7 | M02 | Atributy / Odvozené | částečně | část (o) | část (i) | M02 | P |
| 8 | M03 | Potřeby / Profil druhu | existuje | ne (o) | ano (i) | M03 | B |
| 9 | M03 | Potřeby / Sazby | částečně | ne (o) | část (i) | M03 | F1 |
| 10 | M03 | Potřeby / Únava a spánek | částečně | část (o) | část (i) | M03 | F1 |
| 11 | M03 | Potřeby / Pásma a stav | částečně | ne (o) | část (i) | M03 | B |
| 12 | M03 | Potřeby / Odvozené | existuje | ne (o) | ano (i) | M03 | B |
| 13 | M03 | Výživa / Druh | existuje | ne (o) | ano (i) | M03 | F1 |
| 14 | M03 | Výživa / Stav a odvozené | existuje | ne (o) | ano (i) | M03 | B |
| 15 | M03 | Výživa / Potrava a pití | existuje | ne (o) | ano (i) | M03 | B |
| 16 | M04 | Vnímání / Vstupy a výstupy druhu | existuje | část (o) | ano (i) | M04 | F1 |
| 17 | M04 | Vnímání / Prahy a dynamika | částečně | ne (o) | část (i) | M04 | F3 |
| 18 | M04 | Vnímání / Stav a podnět | existuje | ne (o) | ano (i) | M04 | F3 |
| 19 | M05 | Pohyb / Druh | částečně | část (o) | část (o) | M05 | F1 |
| 20 | M05 | Pohyb / Prostředí pohybu | chybí | část (o) | ne (o) | M05 | F1 |
| 21 | M05 | Pohyb / Stav a odvozené | částečně | ne (o) | část (i) | M05 | P |
| 22 | M06 | Rozhodování / Konfigurace | existuje | ne (o) | ano (o) | M06 | B |
| 23 | M06 | Rozhodování / Parametry | částečně | ne (o) | část (i) | M06 | F3 |
| 24 | M06 | Katalog činností / Definice činnosti | existuje | ne (o) | ano (i) | M06 | B |
| 25 | M06 | Katalog činností / Činnosti později | návrh | ne (o) | ne (i) | M06 | P |
| 26 | M06 | Činnosti / Konfigurace | existuje | ne (o) | ano (i) | M06 | B |
| 27 | M06 | Činnosti / Hon | existuje | ne (o) | ano (i) | M06 | B |
| 28 | M06 | Činnosti / Hon: chybějící | chybí | ne (o) | ne (i) | M06 | F3 |
| 29 | M06 | Rozhodování / Stav a vstupy | existuje | ne (o) | ano (i) | M06 | B |
| 30 | M06 | Rozhodování / Přípustnost a násobiče | návrh/chybí | ne (o) | ne (i) | M06 | F3 |
| 31 | M07 | Preference / Definice a záznam | návrh | ne (o) | ne (o) | M07 | P |
| 32 | M07 | Preference / Potrava | návrh | ne (o) | ne (o) | M07 | P |
| 33 | M07 | Preference / Návyky a domov | návrh | ne (o) | ne (o) | M07 | P |
| 34 | M07 | Rozvrh / Druh a parametry | návrh | ne (o) | ne (o) | M07 | P |
| 35 | M08 | Paměť / Definice druhu | návrh | ne (o) | ne (o) | M08 | P |
| 36 | M08 | Paměť / Záznamy | návrh | ne (o) | ne (o) | M08 | P |
| 37 | M09 | Sociální vazby / Definice druhu | chybí/návrh | ne (o) | ne (o) | M09 | P |
| 38 | M09 | Sociální vazby / Vztah a skupina | návrh | ne (o) | ne (o) | M09 | P |
| 39 | M10 | Povaha a rysy / Definice druhu | návrh | ne (o) | ne (o) | M10 | P |
| 40 | M10 | Emoce a nálada / Definice a parametry | návrh | ne (o) | ne (o) | M10 | P |
| 41 | M10 | Přesvědčení a psychika / Parametry | návrh/chybí | ne (o) | ne (o) | M10 | P |
| 42 | M11 | Boj / Druhová definice | návrh/chybí | ne (o) | ne (o) | M11 | P |
| 43 | M11 | Zranitelnost / Profil a katalog | návrh | ne (o) | ne (o) | M11 | P |
| 44 | M11 | Boj / Genetika a stav | návrh | ne (o) | ne (o) | M11 | P |
| 45 | M11 | Boj / Pravidla kola | návrh/chybí | ne (o) | ne (o) | M11 | P |
| 46 | M11 | Boj / Čísla souboje | návrh | ne (o) | ne (o) | M11 | P |
| 47 | M11 | Vrozené zbraně / Seznam a parametry | návrh/chybí | ne (o) | ne (o) | M11 | P |
| 48 | M11 | Vrozená obrana / Parametry | návrh/chybí | ne (o) | ne (o) | M11 | P |
| 49 | M11 | Nástroje jako zbraně / Katalog předmětu | návrh/chybí | ne (o) | ne (o) | M11 | P |
| 50 | M11 | Použitelnost nástroje / Profil tvora a výsledek | návrh/chybí | ne (o) | ne (o) | M11 | P |
| 51 | M12 | Zdraví / Moduly a životy | návrh/chybí | ne (o) | ne (o) | M12 | P |
| 52 | M12 | Zdraví / Fáze života | návrh/chybí | ne (o) | ne (o) | M12 | P |
| 53 | M12 | Zdraví / Zranění a bolest | návrh/chybí | ne (o) | ne (o) | M12 | P |
| 54 | M12 | Zdraví / Nemoci a léčení | návrh/chybí | ne (o) | ne (o) | M12 | P |
| 55 | M12 | Zdraví / Kolaps, smrt, hladovění | částečně | ne (o) | část (o) | M12 | P |
| 56 | M13 | Rozmnožování / Druhová definice | návrh/chybí | ne (o) | ne (o) | M13 | P |
| 57 | M13 | Rozmnožování / Dědičnost a stav | návrh/chybí | ne (o) | ne (o) | M13 | P |
| 58 | M14 | Kořist / Mrtvola | částečně | ne (o) | část (o) | M14 | P |
| 59 | M14 | Kořist / Kažení a části | návrh/chybí | ne (o) | ne (o) | M14 | P |
| 60 | M15 | Lidské schopnosti / Moduly a podmínka | chybí | ne (o) | ne (o) | M15 | P |
| 61 | M15 | Povolání / Jedinec a katalog | návrh/chybí | ne (o) | ne (o) | M15 | P |
| 62 | M15 | Dovednosti / Katalog a jedinec | návrh/chybí | ne (o) | ne (o) | M15 | P |
| 63 | M15 | Vlohy a znalosti / Jedinec | návrh/chybí | ne (o) | ne (o) | M15 | P |
| 64 | M16 | Magie / Modul a zásoba | návrh/chybí | ne (o) | ne (o) | M16 | P |
| 65 | M16 | Magie / Kouzla | návrh/chybí | ne (o) | ne (o) | M16 | P |
| 66 | M16 | Magie / Odolnost a přetížení | návrh/chybí | ne (o) | ne (o) | M16 | P |
| 67 | M17 | Inventář / Modul a sloty | návrh/chybí | ne (o) | ne (o) | M17 | P |
| 68 | M17 | Inventář / Nosnost | návrh/chybí | část (o) | ne (o) | M17 | P |
| 69 | M17 | Inventář / Vybavení a vlastnictví | návrh/chybí | ne (o) | ne (o) | M17 | P |
| 70 | M17 | Inventář / Předmět | návrh/chybí | ne (o) | ne (o) | M17 | P |
| 71 | M18 | Historie / Modul a rodokmen | návrh/chybí | ne (o) | ne (o) | M18 | P |
| 72 | M18 | Historie / Záznamy | návrh/chybí | ne (o) | ne (o) | M18 | P |
| 73 | M19 | Ochočení / Modul a obtížnost | návrh | ne (o) | ne (o) | M19 | P |
| 74 | M19 | Ochočení / Postup a rozpad | návrh/chybí | ne (o) | ne (o) | M19 | P |
| 75 | M19 | Ochočení / Vazba pán a výcvik | návrh/chybí | ne (o) | ne (o) | M19 | P |
| 76 | M20 | Chov / Modul a profil | návrh | ne (o) | ne (o) | M20 | P |
| 77 | M20 | Chov / Produkty a produkce | návrh/chybí | ne (o) | ne (o) | M20 | P |
| 78 | M20 | Chov / Péče a ostatní | návrh/chybí | ne (o) | ne (o) | M20 | P |
| 79 | Společné | Tři skupiny dat / Definice, genetika, instance | částečně | ne (o) | část (i) | všechny | B |
| 80 | Společné | Skladba entity / Moduly a klíče | částečně | ne (o) | část (i) | všechny | B |
| 81 | Společné | Schéma parametru / Definice parametru | návrh | ne (o) | ne (i) | - | P |
| 82 | Společné | Čas / Tik a kadence | částečně | ne (o) | část (i) | všechny | B |
| 83 | Společné | Preset a odchylky / Generování | návrh | část (o) | ne (o) | M01-M05 | F2 |
| 84 | Společné | ECSS katalog / Entita a hodnota | návrh | ano (o) | ne (i) | ECSS | F1 |
| 85 | Společné | ECSS převodník / Normalizace a agregace | návrh | ano (o) | ne (i) | ECSS | F1 |
| 86 | Společné | Index a rozsah / Individualita | návrh | část (o) | ne (i) | ECSS, M02 | F1 |
| 87 | Společné | Generování jedince / Semeno a odchylky | návrh | ano (o) | ne (o) | M01, M02 | P |
| 88 | Společné | Genetika / Dědičnost | návrh/chybí | ne (o) | ne (i) | M13 | P |
| 89 | Společné | Inteligence a autonomie / Dílčí parametry | návrh | část (o) | ne (o) | M06 | P |
| 90 | Společné | Vrstvy výkonu / Kapacita, rozvoj, aktuální | návrh | ne (o) | ne (i) | M02, M15 | P |
| 91 | Společné | Provenience a verze / Výstup | částečně | ano (o) | ne (o) | debug | F2 |
| 92 | Společné | Uložení a prostředí / Entita a svět | návrh/chybí | ne (o) | ne (i) | M06, M17 | P |
| 93 | Společné | Rozhodování a validace / Přípustnost a lapsy | částečně | část (o) | část (i) | M06 | B |
| 94 | Studie ECSS | Návrh 1 / Presety druhů | návrh | část (o) | ne (o) | M01-M05 | F2 |
| 95 | Studie ECSS | Návrh 2 / Jedinec z rozsahů | návrh | ano (o) | ne (o) | M01, M02 | P |
| 96 | Studie ECSS | Návrh 3 / Validace lapsů | návrh | část (i) | ne (i) | generátor | F1 |
| 97 | Studie ECSS | Návrh 4 / Odchylky | návrh | část (o) | ne (i) | adaptér | F2 |
| 98 | Studie ECSS | Návrh 5 / Anatomie | návrh | ne (o) | ne (i) | M02, M11, M12 | P |
| 99 | Studie ECSS | Návrh 6 / Pohyb v prostředích | návrh | část (o) | ne (i) | M05, M06 | F1 |
| 100 | Studie ECSS | Návrh 7 / Inteligence a autonomie | návrh | část (o) | ne (i) | M06 | P |
| 101 | Studie ECSS | Návrh 8 / Zbraně | návrh | ne (o) | ne (i) | M11, M17 | P |
| 102 | Studie ECSS | Návrh 9 / Zranitelnosti a bojový duch | návrh | ne (o) | ne (i) | M11, M12 | P |
| 103 | Studie ECSS | Návrh 10 / Domestikovatelnost | návrh | ne (o) | ne (i) | M09, M19, M20 | P |
| 104 | Studie ECSS | Návrh 11 / Ekologie | návrh | část (o) | ne (i) | M01, M14 | P |
| 105 | Studie ECSS | Návrh 12 / Provenience | částečně | ano (o) | ne (o) | debug | F2 |
