# Plán ECSS řez 2: model parametrů, napojení modulů, logika

Stav: plán s rozhodnutími Jana R2-01 až R2-13 (2026-12-15 11:41 a 11:45, sekce 0) a otevřenými body R2-14 až R2-19. Jen plán, žádný kód. Větev `ecss-rez-2`, základ `origin/main` 7ac6316 plus inventář `13b6a73`.

Cíl podle Jana: ze seznamu parametrů v inventáři nejdřív složit model, pak napojovat moduly a až potom přidávat logiku.

Značky: **(o)** ověřeno v repu při psaní plánu, **(i)** převzato z inventáře nebo studie bez nového ověření, **NÁVRH** je doporučení, ne rozhodnutí.

## 0. Rozhodnutí Jana (2026-12-15 11:41 a 11:45)

Všechny body R2-01 až R2-13 jsou ROZHODNUTO. Text plánu je na ně upravený.

| ID | Rozhodnutí |
| --- | --- |
| R2-01 | ROZHODNUTO: F1 přebírá fázi 1C plánu řezu 1 (plná sada vlastností, katalog). Sekce 11.4 plánu řezu 1 se má odkázat sem. |
| R2-02 | ROZHODNUTO: 5 dnešních entit; 21 entit až po E1-16, E1-17 a E1-28. |
| R2-03 | ROZHODNUTO: do modelu ECSS patří biologické veličiny podle zdroje hodnoty v inventáři, herní ladění zůstává konfigurací Organismu. |
| R2-04 | ROZHODNUTO, proti NÁVRHu: celá anatomie částí těla je v řezu 2, viz blok F1.A a F2.6. |
| R2-05 | ROZHODNUTO: metriky letu a plavání až po E1-17, logika M05 jako vlastní řez. |
| R2-06 | ROZHODNUTO: export listů se vzorci z Google tabulky do `ecss/` a jejich ověření podle P4, dodá Jan (F0.1). |
| R2-07 | ROZHODNUTO: v řezu 2 jen srovnávací test, stupně se nepřepínají. |
| R2-08 | ROZHODNUTO: provenience jen v debug výpisu, záznam scénáře beze změny. |
| R2-09 | ROZHODNUTO podle původního schválení: ruční zvýšení `AdapterVersion` při změně konstant a test, který hlídá hodnoty konstant včetně prahu 100 `WideSpreadPoints` v jádru ECSS. Konstanty se do otisku nedávají. |
| R2-10 | ROZHODNUTO: `--regeneruj` při chybě validace nic nezapíše a skončí nenulovým kódem, varování kód nemění. |
| R2-11 | ROZHODNUTO: porušení lapsů zatím jako varování. |
| R2-12 | ROZHODNUTO: F3 až po F2, první kandidát M01 `LifeStage`. |
| R2-13 | ROZHODNUTO: seznam mimo rozsah potvrzen, s výjimkou anatomie podle R2-04 (sekce 4.2). |

## 1. Vstupy a zdroje pravdy

| Zdroj | Co z něj plán bere |
| --- | --- |
| `ecss/INVENTAR_PARAMETRU.md`, `ecss/inventar-parametru.csv` | 104 skupin, stav, zdroj hodnoty, mezery. CSV je strojová pravda pro přílohu A. |
| `ecss/KONCEPT_ECSS.md` | škála 0 až 1000, kotvy 400/700/800/1000, vlastnosti a dílčí metriky |
| `ecss/PLAN_ECSS_REZ1.md` sekce 0.4 až 0.7 | P1 až P8, E1-01, E1-05, E1-16 až E1-22, rozhodnutí o Inteligenci zvířat, Q1 až Q7, otisk a `--regeneruj` |
| `ecss/STUDIE_VYUZITI_V_ORGANISMU.md` sekce 2, 9, 10 | návrhy 2.1 až 2.13, co umí a chybí, pořadí kroků 1 až 9 |
| `organismus/M01_*` až `organismus/M06_*` | specifikace modulů s kódem. Pozn. (o): `docs/Resources/Organismus` obsahuje jen `M01_identita.md`, checklist a diagramy, specifikace M01 až M20 jsou v `organismus/`. |
| `ecss/PLAN_ECSS_REZ1.md` E1-23, E1-24, `ecss/KONCEPT_ECSS.md` sekce 6, `organismus/navrhy/koncept-zbrane-a-boj.md` sekce 2.1 a ZBR-01 až ZBR-06 | anatomický profil, typy částí, úchop, volné části |
| `organismus/ZASADY_API.md` | povrch API (1.10), verzování (8), testy (9), slot konfigurace M06 chybí (10) |

Ověřený výchozí stav (o):

- ECSS model `ecss-model-1a-2` má 5 vlastností (strength, ground_movement, endurance, intelligence, smell) a 28 metrik, z toho 10 dílčích metrik Inteligence. Katalog `ecss-katalog-1a-3` má 5 entit s proveniencí u každé hodnoty.
- Adaptér mapuje do Organismu jen rychlosti po zemi a dosah čichu (`WillageAdapter.cs`), plus náhledy stupňů a rozsahy vlastností. Klíče letu a plavání v adaptéru jsou, metriky v modelu ne.
- `EcssGeneratedPresets` je `internal` v `Willage.Organism.Tests`, hlavička nese verze a otisk. **Žádný test Organismu ho dnes nečte**, testy dál používají ruční `ReferenceCreatures`.
- Ruční a generované hodnoty se liší, např. vlk Síla 12 vs 11 a Odolnost 18 vs 12, zajíc Síla 3 vs 2. Generované stupně atributů jsou ale jen nezávazný náhled (E1-06, studie 2.1 a 2.13), ne hodnoty k převzetí; atributy zůstávají ruční do rozhodnutí o herní škále. U surových hodnot (rychlosti, dosah čichu) by přepnutí testů změnilo chování.
- `cs/Willage.Organism` nemá žádnou referenci na ECSS, verze ani otisk. Směr závislostí sedí.
- `OrganismDefinition` má sloty M01 až M05, slot M06 chybí. `MovementMode` zná jen pozemní režimy. `EntityId` v identitě a `LifeStage` chybí.
- Moduly M07 až M20 nemají v `cs/Willage.Organism` žádný kód.
- Anatomie v Organismu (o): veřejná třída `SpeciesAnatomy` má jen `HeightM`, `LengthM`, `HeightMMin/Max`, `MassKgMin/Max` a odvozenou `SizeClass`, s veřejným konstruktorem. Části těla ani úchop nikde v kódu Organismu ani ECSS nejsou. Hashe a goldeny počítají testy (`DecisionTraceEqualityTests`, `ScenarioTests`, testy řezů 3B až 5C) z logu rozhodování, ne z definice druhu.
- Koncept ECSS (sekce 6) a E1-23 říkají, že anatomie přejde do kódu až po odladění v tabulce na listu Anatomie a rozsahy. Jan rozhodnutím R2-04 zařadil anatomii do řezu 2; podmínku odladění v tabulce řeší R2-18.

## 2. Mapa 104 skupin

Úplná mapa po řádcích je v příloze A. Souhrn:

| Fáze | Skupin | Co to je |
| --- | --- | --- |
| F1 model | 13 | biologické druhové veličiny, které dnes ECSS nemá nebo má jen částečně |
| F1.A anatomie | 2 | části těla a úchop (R2-04) |
| F2 napojení | 5 | preset, odchylky, provenience, mapování na existující `Species*` |
| F3 logika | 6 | chybějící chování M01 až M06 nad daty z F1 a F2, až po F2 (R2-12) |
| B beze změny | 15 | konfigurace a stav Organismu, existuje, ECSS se jich netýká (studie 2.13) |
| P později | 63 | mimo řez 2 podle R2-13, sekce 4.2 |

Pravidlo přiřazení (R2-03, ROZHODNUTO): do ECSS modelu patří skupiny, jejichž zdroj hodnoty v inventáři obsahuje `katalog ECSS` nebo `převodník` a jsou to biologické veličiny druhu. Herní pravidla a ladění (Danger, Rarity, prahy vnímání, konfigurace M06) zůstávají konfigurací Organismu. Příloha A je výchozí seznam, přiřazení jednotlivých řádků je NÁVRH podle tohoto pravidla.

## 3. Fáze

Společné pro všechny kroky:

- ECSS nezná Organismus, adaptér zná obojí, generovaný preset je jediná cesta hodnot druhu do Organismu. Kontrola: `grep -ri ecss --include=*.cs cs/Willage.Organism` je prázdný.
- Hashe, goldeny a otisky Organismu (`DecisionTraceEqualityTests`, `ScenarioTests`, testy řezů 3B až 5C) se bez souhlasu Jana nemění. Každá změna očekávaného záznamu se vyjmenuje v reportu.
- Veřejný povrch Organismu se nemění (P3). Každá výjimka jen po rozhodnutí Jana se zápisem v `ZASADY_API.md` (anatomie viz R2-14).
- Každý krok: zelené testy Ecss, Organism, Gen, `kontrola_shody`, druhé `--regeneruj` beze změn, 0 em-dashů. Testy pokrývají vlka a aspoň jednoho býložravce (jelen, zajíc).
- Vlk je jen vzorek. Žádná větev kódu podle id druhu, mechaniky i struktura těla jdou z dat druhu a štítků.

### F0 Předpoklady (bez kódu)

| Krok | Cíl | Hotovo, když | Dopad |
| --- | --- | --- | --- |
| F0.1 | Export listů se vzorci z Google tabulky do `ecss/`, dodá Jan (R2-06), včetně listu Anatomie a rozsahy, pokud platí R2-18 a) | vzorce zapsané v `ecss/` a u každého ověřeno, že nepoužívá min, max ani percentil přes katalog (kritérium Jana, P4) | žádný na kód |
| F0.2 | Rozhodnutí R2-14 až R2-19 | Jan odpoví; R2-15 až R2-18 blokují F1.A, R2-19 určuje větve | žádný |

### F1 Model (ECSS a katalog), přebírá 1C (R2-01)

| Krok | Cíl | Hotovo, když | API / hashe / testy |
| --- | --- | --- | --- |
| F1.1 | Drobnost (a) podle R2-09: test hlídá hodnoty konstant (stropy 700/800/1000, kotvy `DegreePreview`, faktory 0,6/0,4, práh 100 `WideSpreadPoints` v `EcssValidator`) | změna kterékoli konstanty shodí test se zprávou, že je potřeba ručně zvýšit `AdapterVersion` a upravit hlídanou hodnotu; konstanty nejsou v otisku | Organismus beze změny; jen `Willage.Ecss.Tests` |
| F1.2 | Drobnost (b) podle R2-10: `--regeneruj` při chybě validace nic nezapíše a skončí nenulovým kódem | test s chybnými daty: kód není 0 a soubory výstupů se nezměnily; s pouhým varováním kód 0 | jen `Willage.Ecss.Tests` |
| F1.3 | Nové metriky a vlastnosti modelu pro skupiny F1 z přílohy A a plná sada vlastností 1C, s kotvami podle F0.1 | každá nová metrika má jednotku, směr, kotvy s proveniencí; validace modelu bez chyb | model a katalog nová verze; testy Ecss na počty vlastností a metrik se upraví (dnes asertují 5 entit a 5 vlastností) |
| F1.4 | Surové hodnoty pro 5 dnešních entit (R2-02) | každá hodnota má provenienci (měřená/odhadnutá/smyšlená + zdroj), neznámá je null, ne 0; let a plavání až po E1-17 (R2-05) | katalog nová verze; `prehled-skal.md` se přegeneruje |
| F1.5 | Validace lapsů nových metrik v ECSS (pořadí rychlostí, výživa, bezpečná vzdálenost vs zrak) | laps je nález validace s kódem a závažností varování (R2-11) a má test s daty, která ho vyvolají | jen ECSS |

### F1.A Anatomie částí těla (R2-04)

Rozsah podle inventáře (M02 Anatomie / Části těla ř. 5, Studie návrh 5 ř. 98), studie 2.5, konceptu ECSS sekce 6, E1-23 a konceptu zbraní 2.1: části těla s typem, počtem, funkcí, vitalitou a obranou; úchop (plný, částečný, zobák, chapadlo, chobot, žádný); počet částí schopných úchopu; volné části. Rozměry a hmotnost druhu (ř. 4) patří do F1.3 a F1.A je jen validuje proti sobě.

Rozdělení odpovědnosti:

| Vrstva | Co do ní patří | Krok |
| --- | --- | --- |
| Model ECSS | definice typů částí, funkcí, typů úchopu a tvaru záznamu části; anatomický profil je strukturovaná data entity, ne skóre 0 až 1000, nevstupuje do vlastností ani pokrytí | F1.A1 |
| Katalog ECSS | anatomický profil 5 entit (vlk, jelen, zajíc, člověk, člověk na lidském stropu) s proveniencí | F1.A3 |
| Kontrakt a validace | povinné položky, platné výčty, celá nezáporná čísla, konzistence úchopu a volných částí, lapsy proti rozměrům a pohybu | F1.A2 |
| Otisk a přehled | profil je vstup výstupu, proto patří do otisku vstupů (rozhodnutí Jana 09:17: otisk zahrnuje vše, co výstup ovlivňuje); přehled ukáže profil vedle škál | F1.A4 |
| Organismus, jen data | profil v generovaném presetu v testech (F2.6); v definici druhu jen podle R2-14 | F2.6, F2.7 |
| Logika | vrozené zbraně, zranění částí, použitelnost nástrojů, sloty inventáře, smyslové orgány pro M04, končetiny a křídla pro M05 | mimo řez 2 (R2-13), sekce 4.2 |

| Krok | Cíl | Hotovo, když | API / hashe / testy |
| --- | --- | --- | --- |
| F1.A1 | Model: typy částí, funkcí a úchopu jako data modelu, ne výčty zadrátované v kódu druhů | seznam typů a funkcí odpovídá rozhodnutí R2-15; nový typ části jde přidat úpravou dat modelu a novou verzí modelu bez změny kódu adaptéru | model nová verze; Organismus beze změny |
| F1.A2 | Validace profilu | každé pravidlo má test s chybnými daty: neznámý typ nebo funkce je chyba; počet není celé nezáporné číslo je chyba; úchop `žádný` s nenulovým počtem úchopových částí je chyba; úchopových částí víc než částí s funkcí úchopu je chyba; lapsy (profil bez části s funkcí pohybu u entity s rychlostí po zemi, rozpor s rozměry) jsou varování podle R2-11; zda je chybou profil bez vitální části, závisí na R2-16 | jen ECSS |
| F1.A3 | Data 5 entit | každá entita má profil, každá položka má provenienci; data podle R2-18; vlk, jelen, zajíc a člověk se liší jen daty, kód žádný druh nezná | katalog nová verze |
| F1.A4 | Otisk a přehled | změna profilu změní otisk vstupů a zastará odchylky (`deviation_stale`); druhé `--regeneruj` beze změn | ECSS otisk se jednou změní, presety se přegenerují |

Volné části (počet úchopových částí, které nejsou obsazené pohybem) jsou podle konceptu zbraní 2.1 závislé na stavu (křídlo v letu). V řezu 2 jde jen o druhovou hodnotu; zda je to data, nebo odvozená hodnota, řeší R2-17.

### F2 Napojení na M01 až M06

| Krok | Cíl | Hotovo, když | API / hashe / testy |
| --- | --- | --- | --- |
| F2.1 | Adaptér mapuje metriky F1 na pole `SpeciesIdentity`, `SpeciesAnatomy`, `SpeciesNeeds`, `SpeciesNutrition`, `SpeciesPerception`, `SpeciesMovement` | každý klíč adaptéru odpovídá existujícímu poli Organismu (test přes reflexi v testovacím projektu); neexistující klíče jsou výslovně označené jako budoucí (dnes `FlightCruiseSpeedMS`, `FlightMaxSpeedMS`, `SwimCruiseSpeedMS`, `SwimMaxSpeedMS`) nebo jako mezivýsledek (`TrotSpeedMS` a `SprintSpeedMS` se převádějí na `TrotSpeedMult` a `SprintSpeedMult`) | adaptér nová verze; Organismus beze změny |
| F2.2 | Generovaný preset rozšířený tak, aby z něj šlo v testech sestavit `OrganismDefinition.Load` pro vlka, jelena, zajíce a člověka | test sestaví definici z presetu a projde `Load` bez výjimky | preset zůstává `internal` v testech (P3); veřejné API beze změny |
| F2.3 | Srovnávací test generované vs ruční hodnoty (`ReferenceCreatures`), R2-07 | test vypíše rozdíly po polích, stupně atributů označené jako náhled; nic se nepřepíná, test rozdíly jen hlásí a nepadá na ně | hashe a goldeny beze změny, scénáře dál na ručních hodnotách |
| F2.4 | Odchylky na všechny parametry presetu (studie 2.4) | odchylka na nový parametr projde mezemi E1-20 a `deviation_stale` | jen ECSS a adaptér |
| F2.5 | Provenience v debug výpisu (R2-08) | debug výpis ukáže verze a otisk vedle konfigurace modulů | formát logu a záznam scénáře beze změny |
| F2.6 | Anatomický profil v generovaném presetu | `internal` preset v testech nese profil pro vlka, jelena, zajíce a člověka; test ověří, že se profil přenesl beze ztráty a že vlk i býložravec mají odlišný profil jen z dat | veřejné API, hashe, goldeny a otisky Organismu beze změny; Organismus profil nečte |
| F2.7 | Profil v definici druhu Organismu, jen pokud Jan zvolí R2-14 b) | podle R2-14 | mění veřejné API, viz R2-14 |

### F3 Logika po modulech (R2-12)

Až po F2. Každý modul vlastní řez s vlastním plánem, auditem a souhlasem Jana. První kandidát M01 `LifeStage` a kontrola `LifespanDays`. Další kandidáti (o, chybí v kódu): M04 individuální dosahy a seznamy whitelist/blacklist z dat; M06 prahy nebezpečnosti (OPEN.13) a násobiče kandidáta. M05 let a plavání je vlastní řez po E1-17 (R2-05). Logika nad anatomií (zbraně, zranění, nástroje, inventář) do F3 řezu 2 nepatří, je mimo rozsah (R2-13). Kritéria hotovosti F3 stanoví plán příslušného řezu. Každý takový řez pravděpodobně mění hashe a goldeny, proto vyžaduje výslovný souhlas.

### Závislosti a kapacita

- Pořadí: F0.1, F1.3, F1.4, F2.1, F2.2, F2.3. F1.A závisí jen na F0 (R2-15 až R2-18) a na rozměrech z F1.3 pro lapsy, F2.6 na F1.A a F2.2. Cyklus není: ECSS nečte Organismus, F2 jen čte výstup F1.
- F1.1 a F1.2 jsou nezávislé, jdou první (malé, mění jen ECSS).
- F1.A může běžet souběžně s F1.3 a F1.4 až po rozhodnutí R2-15 až R2-18; jinak by se model navrhoval dřív, než je jasná taxonomie, a přepisoval by se.
- Úzké hrdlo jsou data: F1.4 desítky surových hodnot pro 5 entit (o: dnes 28 hodnot na entitu); F1.A odhadem 4 až 12 typů částí na entitu, tedy 20 až 60 záznamů s proveniencí pro 5 entit.

Odhad rozsahu (odhad, ne závazek):

- Bez anatomie: F1 malý až střední krok ECSS (F1.1 a F1.2 malé, F1.3 až F1.5 střední, hlavně data), F2 střední.
- F1.A je nový druh dat v ECSS: strukturovaný profil místo metriky, vlastní schéma, načítání, validace, otisk a přehled. Velikostí odpovídá zhruba F1.3 a F1.4 dohromady, studie 2.5 ji hodnotí jako L. F1 tím vzroste asi na dvojnásobek, celý řez 2 asi o 50 až 70 procent. F2.6 je malý krok, F2.7 by byl střední a s dopadem na API.
- Testy: Ecss odhadem desítky nových asercí jen za validaci anatomie (každé pravidlo F1.A2 aspoň jeden test s chybnými daty a jeden s platnými), plus změny počtů a regenerace.

NÁVRH (R2-19): řez rozdělit na 2A model (F1.1 až F1.5 a F1.A, mění jen ECSS a generované výstupy) a 2B napojení (F2.1 až F2.7). Každý na vlastní větvi z main s plánem, kódem, auditem a mergem po souhlasu Jana. 2A nemění Organismus vůbec, takže audit 2A je jednodušší a 2B staví na mergnutém modelu.

### Dopad na testy (odhad)

- Ecss: asertace počtu entit, vlastností a metrik, kontrola regenerace, test konstant (F1.1), test `--regeneruj` (F1.2), validace lapsů a anatomie.
- Organism: nové testy v testovacím projektu (F2.2, F2.3, F2.6), existující testy beze změny. Přepínání na generované hodnoty není součástí řezu 2 (R2-07).

## 4. Otevřené body a rozsah

### 4.1 Otevřené body pro Jana

| ID | Otázka | Varianty | NÁVRH |
| --- | --- | --- | --- |
| R2-14 | Anatomie v definici druhu Organismu | a) v řezu 2 profil jen v ECSS a v `internal` presetu testů, `SpeciesAnatomy` beze změny; b) rozšířit `SpeciesAnatomy` o volitelný profil částí, nové veřejné typy se zápisem v `ZASADY_API.md` | a). Žádný modul M01 až M06 profil zatím nečte, veřejný typ bez spotřebitele by se pravděpodobně měnil s prvním řezem zdraví nebo boje. Varianta b) by logy, hashe a goldeny neměla měnit, pokud profil nic nečte; ověřilo by se to během implementace. |
| R2-15 | Taxonomie typů částí a funkcí, míra podrobnosti (studie 2.5 to nechává k rozhodnutí) | a) typy podle konceptu ECSS sekce 6 a E1-23 (hlava, ruka, noha, křídlo, ocas, chapadlo, oko, ucho, ústa, dráp, ploutev, roh) a funkce pohyb, úchop, útok, smysl, obrana, vitální; b) podrobnější členění (např. levá a pravá strana, trup) | a), podrobnost přidat až s M12 a M11. Seznam funkcí je můj NÁVRH, inventář ani koncept ho uzavřený nemají. |
| R2-16 | Tvar vitality a obrany části | a) vitalita jako příznak vitální části, obrana jako kód typu (kůže, srst, krunýř, žádná) bez čísla; b) číselné hodnoty (body vitality, hodnota obrany) | a). Čísla patří do M12 a M11, které nemají kód; čísla bez spotřebitele by byla smyšlená. Zda je profil bez vitální části chyba, nebo varování, otevřené. |
| R2-17 | Volné části | a) druhová hodnota v datech; b) odvozená z počtu úchopových částí bez funkce pohybu | b), jeden zdroj pravdy; stav (křídlo v letu) až s logikou mimo řez 2 |
| R2-18 | Zdroj dat anatomie vs podmínka konceptu "až po odladění v tabulce" | a) Jan doladí list Anatomie a rozsahy a exportuje ho v F0.1, data se převezmou s proveniencí; b) data rovnou v katalogu jako pracovní odhad s proveniencí | a), drží jediný směr tabulka, repo, kód a nerozchází se s E1-23. Pokud list ještě není připravený, F1.A čeká. |
| R2-19 | Rozdělení řezu | a) jeden řez 2; b) 2A model (F1, F1.A) a 2B napojení (F2), každý vlastní větev, audit a merge | b), důvod v sekci 3, Závislosti a kapacita |

### 4.2 Mimo řez 2 (R2-13, ROZHODNUTO)

- M07 až M20 (48 skupin, řádky 31 až 78): moduly nemají kód ani odsouhlasené checklisty.
- Generování jedince v Organismu, `EntityId`, semeno, genetika a dědičnost (řádky 3 jen část, 87, 88, 95): až po rozhodnutí Jana o změně veřejného API se zápisem v `ZASADY_API.md` (studie 10 krok 5).
- Schéma parametru jako runtime struktura, vrstvy výkonu, uložení a svět (81, 90, 92): bez spotřebitele v M01 až M06.
- Autonomie a manuální výjimky Inteligence zvířat (E1-28 až E1-33).
- Zbraně, zranitelnosti, domestikovatelnost, ekologie (návrhy 8 až 11). Anatomie jako data je v řezu 2 (R2-04); vrozené zbraně, zranění částí, použitelnost nástrojů a sloty inventáře nad ní zůstávají mimo, shodně se ZBR-06.
- Závazné stupně atributů z náhledu (E1-06, E1-13, studie 2.13).

## 5. Rizika

- Data místo kódu: F1.4 a F1.A3 mohou být větší než celý kód řezu. Nekvalitní odhady s proveniencí "smyšlená" by se staly zdrojem pravdy.
- Anatomie výrazně zvětšuje řez (sekce 3). Bez R2-15 až R2-18 hrozí přepracování modelu a bez R2-19 jeden velký audit.
- Riziko zadrátování: struktura těla podle vlka. Pojistka: typy a funkce jako data modelu, testy na vlkovi, býložravci a člověku, žádná větev podle id druhu.
- Riziko předčasného API (R2-14 b): veřejné typy anatomie bez spotřebitele se změní s M12 nebo M11.
- Adaptér dnes obsahuje klíče polí, která v Organismu neexistují, kontrakt adaptéru proti Organismu není testem hlídaný (F2.1).
- Generovaný preset není spotřebovaný žádným testem Organismu, takže dnes chybu mapování nic nezachytí.
- Rozdíly ruční vs generované hodnoty (vlk Odolnost 18 vs 12) mohou ukázat, že kalibrace ECSS nebo ruční hodnoty jsou chybně; o tom, co platí, rozhoduje Jan.
- Test konstant (R2-09) chrání jen proti zapomenutí; zvýšení `AdapterVersion` zůstává ruční krok a otisk změnu konstanty nezachytí.
- Stav "existuje" v inventáři je převzatý z tabulky a ověřený jen namátkou.

## Příloha A: mapa skupin

Sloupce: ř. = řádek CSV (hlavička je řádek 1); ECSS dnes a Organismus dnes: ano, část, ne; (o) ověřeno v repu, (i) převzato z inventáře; Čte = modul, který hodnotu spotřebuje; Fáze = NÁVRH podle R2-03, R2-04 a R2-13.

| ř. | Blok | Skupina | Stav inv. | ECSS dnes | Organismus dnes | Čte | Fáze |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 2 | M01 | Identita / Druh | existuje | část (o) | ano (o) | M01 | F1 |
| 3 | M01 | Identita / Jedinec | částečně | ne (o) | část (o) | M01 | F3 |
| 4 | M02 | Anatomie / Druh a jedinec | existuje | ne (o) | ano (o) | M02 | F1 |
| 5 | M02 | Anatomie / Části těla | chybí | ne (o) | ne (i) | M02 | F1.A |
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
| 98 | Studie ECSS | Návrh 5 / Anatomie | návrh | ne (o) | ne (i) | M02, M11, M12 | F1.A |
| 99 | Studie ECSS | Návrh 6 / Pohyb v prostředích | návrh | část (o) | ne (i) | M05, M06 | F1 |
| 100 | Studie ECSS | Návrh 7 / Inteligence a autonomie | návrh | část (o) | ne (i) | M06 | P |
| 101 | Studie ECSS | Návrh 8 / Zbraně | návrh | ne (o) | ne (i) | M11, M17 | P |
| 102 | Studie ECSS | Návrh 9 / Zranitelnosti a bojový duch | návrh | ne (o) | ne (i) | M11, M12 | P |
| 103 | Studie ECSS | Návrh 10 / Domestikovatelnost | návrh | ne (o) | ne (i) | M09, M19, M20 | P |
| 104 | Studie ECSS | Návrh 11 / Ekologie | návrh | část (o) | ne (i) | M01, M14 | P |
| 105 | Studie ECSS | Návrh 12 / Provenience | částečně | ano (o) | ne (o) | debug | F2 |
