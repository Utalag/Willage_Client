# Plán ECSS řez 2: model parametrů, napojení modulů, logika

Stav: plán s rozhodnutími Jana R2-01 až R2-27 (2026-12-15 11:41, 11:45, 11:55, 11:58, 12:03, 12:12 a 12:16, sekce 0), žádný otevřený bod k rozhodnutí. Implementace 2A je hotová na Janův pokyn z 2026-12-15 12:21 na konsolidační větvi `ecss-konsolidace` vycházející z `origin/ecss-rez-2` (8f1acdf, základ `origin/main` 7ac6316 plus inventář `13b6a73`), včetně nezávislého skeptického auditu celé 2A, a nahraná na origin jako `ecss-konsolidace`. Na Janův pokyn pokračovat v plánu z 2026-12-15 večer je na téže větvi hotová i fáze 2B F2.1 až F2.7, každý blok s nezávislým skeptickým review a opravami nálezů, ačkoli R2-19 a R2-20 počítaly s 2B až po merge 2A na vlastní větvi. Na main se nic nemerguje, dokud Jan neřekne. Stav kroků je v sekci 6.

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

### 0.1 Rozhodnutí Jana 2026-12-15 11:55, 11:58, 12:03, 12:12 a 12:16

| ID | Rozhodnutí |
| --- | --- |
| R2-14 | ROZHODNUTO, proti NÁVRHu, varianta b): volitelný profil anatomie v `SpeciesAnatomy` Organismu, nové veřejné typy se zápisem v `organismus/ZASADY_API.md`. F2.7 je v rozsahu (řez 2B). Žádný modul M01 až M06 profil zatím nečte. Hashe, goldeny a otisky Organismu se nesmí změnit; kritérium hotovosti: existující goldeny a otisky beze změny, hlídá to test. |
| R2-15 | ROZHODNUTO podle NÁVRHu a): 12 typů částí podle konceptu ECSS sekce 6 a E1-23 (hlava, ruka, noha, křídlo, ocas, chapadlo, oko, ucho, ústa, dráp, ploutev, roh), funkce pohyb, úchop, útok, smysl, obrana, vitální. Funkci vitální zrušilo R2-24 (12:12), klíče podle R2-23. |
| R2-16 | ROZHODNUTO podle NÁVRHu a): vitalita jako příznak vitální části, obrana jako kód (kůže, srst, krunýř, žádná) bez čísel. Podbod R2-16b viz níže (12:03). |
| R2-17 | ROZHODNUTO 11:58 podle NÁVRHu b) (v 11:55 přeskočeno): volné části se nezadávají v datech, odvozují se jako úchopové části bez funkce pohybu, jeden zdroj pravdy. Po R2-27 doplněno minimum, viz R2-27 a F1.A6. |
| R2-18 | ROZHODNUTO, proti NÁVRHu, varianta b): data anatomie rovnou jako pracovní odhad bez čekání na list Anatomie a rozsahy z tabulky. Provenience pravdivě říká "pracovní odhad". F1.A neblokuje F0.1. Je to vědomý odklon od podmínky konceptu ECSS sekce 6 a E1-23 "do kódu až po odladění v tabulce". |
| R2-19 | ROZHODNUTO podle NÁVRHu b): řez 2A (F1 a F1.A, mění jen ECSS) a řez 2B (F2 včetně F2.6 a F2.7), každý vlastní větev z main, audit a merge se souhlasem Jana. Použití větve `ecss-rez-2` viz R2-20. |
| R2-16b | ROZHODNUTO 12:03 podle NÁVRHu: profil bez vitální části je varování, ne chyba. |
| R2-20 | ROZHODNUTO 12:03 podle NÁVRHu: `ecss-rez-2` slouží jako řez 2A (plán celého řezu 2, kód 2A, audit, merge po souhlasu Jana); `ecss-rez-2b` vznikne z main až po merge 2A. |
| R2-21 | ROZHODNUTO 12:03 podle NÁVRHu: typ části, funkce, úchop a obrana jsou v Organismu řetězcové klíče z dat, žádný výčet taxonomie v kódu; nový typ nemění API. |
| R2-22 | ROZHODNUTO 12:03 podle NÁVRHu: do konceptu ECSS sekce 6 a k E1-23 se doplní jen poznámka o rozhodnutí R2-18, původní text zůstane. |
| R2-23 | ROZHODNUTO 12:12 podle NÁVRHu: klíče anatomie bez diakritiky (`kridlo`, `usta`, `uchop`), v Organismu kontrola přes `ModuleGraph.IsValidId` jako u štítků. |
| R2-24 | ROZHODNUTO 12:12 proti NÁVRHu, varianta b): vitalita je samostatný příznak části, funkce `vitalni` ze seznamu funkcí vypadla. Funkce jsou `pohyb`, `uchop`, `utok`, `smysl`, `obrana`. |
| R2-25 | ROZHODNUTO 12:12 proti NÁVRHu, varianta b): počet částí schopných úchopu se zadává v datech a validuje proti částem s funkcí `uchop`. Pravidlo validace viz R2-27. Volné části dál odvozené podle R2-17. |
| R2-26 | ROZHODNUTO 12:12 podle NÁVRHu: 2A se merguje až celá, včetně F1.3 a F1.4 (vzorce z exportu F0.1). |
| R2-27 | ROZHODNUTO 12:16 proti NÁVRHu, varianta b) nejvýš: počet částí schopných úchopu z dat smí být menší nebo roven součtu počtů částí s funkcí `uchop`. Větší je chyba validace, menší je platné a není to varování. Důsledek pro R2-17 (technické výchozí řešení manažera projektu, ne rozhodnutí Jana): volné části = min(počet částí schopných úchopu z dat, součet počtů částí s funkcí `uchop` bez funkce `pohyb`), takže nikdy nepřesáhnou deklarovaný počet. |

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
- Koncept ECSS (sekce 6) a E1-23 říkají, že anatomie přejde do kódu až po odladění v tabulce na listu Anatomie a rozsahy. Jan rozhodnutím R2-04 zařadil anatomii do řezu 2 a rozhodnutím R2-18 určil data jako pracovní odhad bez čekání na tabulku. Je to vědomý odklon od té podmínky; koncept a E1-23 se tím nemění potichu, ve 2A se k nim doplní poznámka o rozhodnutí a původní text zůstane (krok F1.A5, R2-22).
- Počet veřejných typů Organismu (o): `ZASADY_API.md` ř. 29 uvádí 120, ř. 284 (sekce 10) uvádí 117. Příkaz ze sekce 1.10 vrací 121 řádků, z toho `DecisionModule` dvakrát (partial), tedy 120 unikátních typů. Platí 120, ř. 284 je zastaralý a opraví se při zápisu F2.7.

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
- Řez 2A nemění Organismus: kontrola `git diff --stat origin/main -- cs/Willage.Organism` je prázdná a v `cs/Willage.Organism.Tests` se smí změnit jen generovaný `Presets/Generated/EcssGeneratedPresets.cs` (nová hlavička otisku po `--regeneruj`); žádný test Organismu ho nečte, proto se hashe ani goldeny nezmění.
- Hashe, goldeny a otisky Organismu (`DecisionTraceEqualityTests`, `ScenarioTests`, testy řezů 3B až 5C) se bez souhlasu Jana nemění. Každá změna očekávaného záznamu se vyjmenuje v reportu.
- Veřejný povrch Organismu se mění jen v F2.7 podle R2-14 (nové typy anatomie) se zápisem v `ZASADY_API.md`. Jinak se nemění (P3).
- Každý krok: zelené testy Ecss, Organism, Gen, `kontrola_shody`, druhé `--regeneruj` beze změn, 0 em-dashů. Testy pokrývají vlka a aspoň jednoho býložravce (jelen, zajíc).
- Vlk je jen vzorek. Žádná větev kódu podle id druhu, mechaniky i struktura těla jdou z dat druhu a štítků.

### F0 Předpoklady (bez kódu)

| Krok | Cíl | Hotovo, když | Dopad |
| --- | --- | --- | --- |
| F0.1 | Export listů se vzorci z Google tabulky do `ecss/` (R2-06, hotovo exportem přes připojené Google Tabulky na Janův pokyn 2026-12-15, viz sekce 6) | vzorce zapsané v `ecss/export-tabulky/` a u každého ověřeno, že nepoužívá min, max ani percentil přes katalog (kritérium Jana, P4) | žádný na kód; blokovalo jen F1.3 a F1.4, ne F1.A (R2-18) |
| F0.2 | Rozhodnutí R2-01 až R2-27 | hotovo, všechna ROZHODNUTO (sekce 0) | žádný |

### F1 Model (ECSS a katalog), přebírá 1C (R2-01), řez 2A

| Krok | Cíl | Hotovo, když | API / hashe / testy |
| --- | --- | --- | --- |
| F1.1 | Drobnost (a) podle R2-09: test hlídá hodnoty konstant (stropy 700/800/1000, kotvy `DegreePreview`, faktory 0,6/0,4, práh 100 `WideSpreadPoints` v `EcssValidator`) | změna kterékoli konstanty shodí test se zprávou, že je potřeba ručně zvýšit `AdapterVersion` a upravit hlídanou hodnotu; konstanty nejsou v otisku | Organismus beze změny; jen `Willage.Ecss.Tests` |
| F1.2 | Drobnost (b) podle R2-10: `--regeneruj` při chybě validace nic nezapíše a skončí nenulovým kódem | test s chybnými daty: kód není 0 a soubory výstupů se nezměnily; s pouhým varováním kód 0 | jen `Willage.Ecss.Tests` |
| F1.3 | Nové metriky a vlastnosti modelu pro skupiny F1 z přílohy A a plná sada vlastností 1C, s kotvami podle F0.1 | každá nová metrika má jednotku, směr, kotvy s proveniencí; validace modelu bez chyb | model a katalog nová verze; testy Ecss na počty vlastností a metrik se upraví (dnes asertují 5 entit a 5 vlastností) |
| F1.4 | Surové hodnoty pro 5 dnešních entit (R2-02) | každá hodnota má provenienci (měřená/odhadnutá/smyšlená + zdroj), neznámá je null, ne 0; let a plavání až po E1-17 (R2-05) | katalog nová verze; `prehled-skal.md` se přegeneruje |
| F1.5 | Validace lapsů výživy, bezpečné vzdálenosti a typické hodnoty mimo rozsah jako varování podle R2-11 | lapsy hlášené jako varování, pořadí rychlostí chyba | jen ECSS |

### F1.A Anatomie částí těla (R2-04, R2-15, R2-16, R2-18), řez 2A

Rozsah podle inventáře (M02 Anatomie / Části těla ř. 5, Studie návrh 5 ř. 98), studie 2.5, konceptu ECSS sekce 6, E1-23 a konceptu zbraní 2.1: části těla s typem, počtem, funkcemi, příznakem vitality (R2-24) a kódem obrany; typ úchopu (`plny`, `castecny`, `zobak`, `chapadlo`, `chobot`, `zadny`); počet částí schopných úchopu zadaný v datech (R2-25). Volné části se odvozují z profilu (R2-17), v datech nejsou. Rozměry a hmotnost druhu (ř. 4) patří do F1.3 a F1.A je jen validuje proti sobě.

Rozdělení odpovědnosti:

| Vrstva | Co do ní patří | Krok |
| --- | --- | --- |
| Model ECSS | 12 typů částí a 5 funkcí (R2-15, R2-24), příznak vitality části (R2-24), 6 typů úchopu, kódy obrany (R2-16), vše jako klíče bez diakritiky (R2-23) a tvar záznamu části jako data modelu; anatomický profil je strukturovaná data entity, ne skóre 0 až 1000, nevstupuje do vlastností ani pokrytí | F1.A1 |
| Katalog ECSS | anatomický profil 5 entit (vlk, jelen, zajíc, člověk, člověk na lidském stropu) s proveniencí "pracovní odhad" (R2-18) | F1.A3 |
| Kontrakt a validace | povinné položky, platné kódy, celá nezáporná čísla, konzistence úchopu, lapsy proti rozměrům a pohybu | F1.A2 |
| Otisk a přehled | profil je vstup výstupu, proto patří do otisku vstupů (rozhodnutí Jana 09:17); přehled ukáže profil vedle škál | F1.A4 |
| Odvozené hodnoty | volné části = min(počet částí schopných úchopu z dat, součet částí s funkcí `uchop` bez funkce `pohyb`) (R2-17, R2-27), druhová hodnota bez stavu | F1.A6 |
| Dokumentace | pravdivý stav v konceptu ECSS sekce 6 a u E1-23 (odklon podle R2-18) | F1.A5 |
| Organismus | profil v generovaném presetu v testech (F2.6) a volitelný profil v `SpeciesAnatomy` (F2.7, R2-14) | řez 2B |
| Logika | vrozené zbraně, zranění částí, použitelnost nástrojů, sloty inventáře, volné části podle stavu (křídlo v letu), smyslové orgány pro M04, končetiny a křídla pro M05 | mimo řez 2 (R2-13), sekce 4.2 |

| Krok | Cíl | Hotovo, když | API / hashe / testy |
| --- | --- | --- | --- |
| F1.A1 | Model: typy částí, funkce, typy úchopu a kódy obrany jako data modelu, ne výčty zadrátované v kódu druhů | model obsahuje typy `hlava`, `ruka`, `noha`, `kridlo`, `ocas`, `chapadlo`, `oko`, `ucho`, `usta`, `drap`, `ploutev`, `roh` (R2-15), funkce `pohyb`, `uchop`, `utok`, `smysl`, `obrana` (R2-24), typy úchopu `plny`, `castecny`, `zobak`, `chapadlo`, `chobot`, `zadny` a kódy obrany `kuze`, `srst`, `krunyr`, `zadna` (R2-16); vitalita je logický příznak části, ne funkce (R2-24); všechny klíče projdou pravidlem `IsValidId` (R2-23); nový typ části jde přidat úpravou dat modelu a novou verzí modelu bez změny kódu adaptéru | model nová verze; Organismus beze změny |
| F1.A2 | Validace profilu | každé pravidlo má test s chybnými daty: neznámý typ, funkce, úchop nebo kód obrany je chyba; počet není celé nezáporné číslo je chyba; typ úchopu `zadny` s nenulovým počtem částí schopných úchopu je chyba; počet částí schopných úchopu z dat větší než součet počtů částí s funkcí `uchop` je chyba, menší nebo rovný je platný bez varování (R2-27); testy: případ "větší" dá chybu, případ "menší" projde bez chyby i bez varování, případ "rovno" projde; lapsy (profil bez části s funkcí pohybu u entity s rychlostí po zemi, rozpor s rozměry podle pravidla níže) jsou varování podle R2-11; profil bez části s příznakem vitality je varování (R2-16b, R2-24) | jen ECSS |
| F1.A3 | Data 5 entit | každá entita má profil, každá položka má provenienci "pracovní odhad" se zdrojem úvahy (v dnešním schématu `evidence_status` = `estimated` a zdroj začíná textem "pracovní odhad, R2-18", nový stav důkazu nevzniká; (o) `EvidenceStatus` zná jen Measured, Estimated, Fictional); vlk, jelen, zajíc a člověk se liší jen daty, kód žádný druh nezná; data všech 5 entit splňují pravidlo "nejvýš" z R2-27 (validace bez chyby), referenční očekávání: člověk a člověk na lidském stropu 2 části schopné úchopu (`ruka` ×2), vlk 1 (`usta`), jelen a zajíc 0 a typ úchopu `zadny` | katalog nová verze |
| F1.A4 | Otisk a přehled | změna profilu změní otisk vstupů a zastará odchylky (`deviation_stale`); druhé `--regeneruj` beze změn | ECSS otisk se jednou změní, presety se přegenerují |
| F1.A5 | Sjednocení dokumentace s R2-18 | koncept ECSS sekce 6 a E1-23 uvádí, že anatomie je v kódu jako pracovní odhad podle rozhodnutí Jana a tabulka se s repem srovná později; jen doplněná poznámka o rozhodnutí, původní text zůstává (R2-22) | jen dokumentace |
| F1.A6 | Odvození volných částí (R2-17, R2-27) | jedna funkce v jádru ECSS počítá volné části jako min(počet částí schopných úchopu z dat, součet počtů částí s funkcí `uchop` a bez funkce `pohyb`), adaptér a přehled ji jen přebírají; volné části nikdy nepřesáhnou deklarovaný počet; v datech ani modelu pole volných částí není a validace ho odmítne jako neznámou položku; test na datech katalogu: člověk 2 (min(2, 2), ruce), vlk 1 (min(1, 1), `usta` s funkcí `uchop` bez `pohyb`), jelen a zajíc 0 (min(0, 0)); test minima na testovacích datech mimo katalog: deklarovaný počet menší než počet částí s funkcí `uchop` bez `pohyb` dá volné části rovné deklarovanému počtu, a část s funkcemi `uchop` i `pohyb` se do volných částí nepočítá; očekávané hodnoty jsou jen v testu, kód žádný druh nezná | jen ECSS; Organismus beze změny |

Pravidlo lapsu anatomie proti rozměrům a částem (F1.A2) je pracovní
provedení, ne rozhodnutí Jana: Jan 2026-12-15 rozhodl jen laps
dodělat v 2A, konkrétní pravidla a prahy jsou návrh. Vše je
varování podle R2-11, chybí-li oba rozměry nebo metrika, laps se
nezakládá, chybí-li jeden rozměr, použije se druhý. Více hlav se
nehlásí, fantazijní tvor může být vědomý, ostatní fantazijní tvary
varování povrchuje k prohlédnutí. Prahy rozměrů se u entity
s příznakem anomálie nehlásí. Pravidlo zná jen dnešních 12 typů
částí, nový typ přidaný úpravou dat modelu laps nepokrývá, dokud
se pravidlo nerozšíří, a nad neplatným profilem, kde chyby hlásí
validace kódů, se laps nehlásí podruhé. Prahy jsou pracovní a při
schvalování celé 2A je Jan posoudí s příklady: sprint v délkách
těla trestá malé tvory a odpouští velkým, křídla nad práh varují
i tvora, který nelétá:

- úchop proti částem: typ úchopu jiný než `zadny`, deklarovaný
  počet nula a zároveň žádná část s funkcí `uchop`, deklarovaný
  počet menší než části s funkcí `uchop` je podle R2-27 platný
  bez varování;
- párové části `oko`, `ucho`, `ruka`, `noha`, `kridlo` a `ploutev`
  s lichým součtem přes všechny záznamy typu;
- oko, ucho nebo ústa bez hlavy a více úst než hlav;
- kladný dosah nebo pole zraku bez oka a kladný dosah sluchu bez
  ucha, čich orgán ve slovníku nemá a nehlásí se;
- jediná část s funkcí `pohyb` u entity s rychlostí po zemi;
- sprint nad pracovní práh 30 délek těla za sekundu, délka těla je
  větší z typické výšky a délky, rovnost prahu projde;
- křídla při hmotnosti nad pracovní práh 30 kg, rovnost projde,
  let je dál odložený podle R2-05 a práh jen povrchuje nepoměr.

### F2 Napojení na M01 až M06, řez 2B

| Krok | Cíl | Hotovo, když | API / hashe / testy |
| --- | --- | --- | --- |
| F2.1 | Adaptér mapuje metriky F1 na pole `SpeciesIdentity`, `SpeciesAnatomy`, `SpeciesNeeds`, `SpeciesNutrition`, `SpeciesPerception`, `SpeciesMovement` | každý klíč adaptéru odpovídá existujícímu poli Organismu (test přes reflexi v testovacím projektu); neexistující klíče jsou výslovně označené jako budoucí (dnes `FlightCruiseSpeedMS`, `FlightMaxSpeedMS`, `SwimCruiseSpeedMS`, `SwimMaxSpeedMS`) nebo jako mezivýsledek (`TrotSpeedMS` a `SprintSpeedMS` se převádějí na `TrotSpeedMult` a `SprintSpeedMult`) | adaptér nová verze; Organismus beze změny |
| F2.2 | Generovaný preset rozšířený tak, aby z něj šlo v testech sestavit `OrganismDefinition.Load` pro vlka, jelena, zajíce a člověka | test sestaví definici z presetu a projde `Load` bez výjimky | preset zůstává `internal` v testech (P3); veřejné API beze změny |
| F2.3 | Srovnávací test generované vs ruční hodnoty (`ReferenceCreatures`), R2-07 | test vypíše rozdíly po polích, stupně atributů označené jako náhled; nic se nepřepíná, test rozdíly jen hlásí a nepadá na ně | hashe a goldeny beze změny, scénáře dál na ručních hodnotách |
| F2.4 | Odchylky na všechny parametry presetu (studie 2.4) | odchylka na nový parametr projde mezemi E1-20 a `deviation_stale` | jen ECSS a adaptér |
| F2.5 | Provenience v debug výpisu (R2-08) | debug výpis ukáže verze a otisk vedle konfigurace modulů | formát logu a záznam scénáře beze změny |
| F2.6 | Anatomický profil v generovaném presetu | `internal` preset v testech nese profil pro vlka, jelena, zajíce a člověka; test ověří, že se profil přenesl beze ztráty a že vlk i býložravec mají odlišný profil jen z dat | veřejné API, hashe, goldeny a otisky Organismu beze změny |
| F2.7 | Volitelný profil anatomie v `SpeciesAnatomy` (R2-14 b) | viz F2.7 níže | mění veřejné API, zápis v `ZASADY_API.md` |

#### F2.7 Profil anatomie v Organismu (R2-14), řez 2B

- **API.** `SpeciesAnatomy` dostane volitelný profil (výchozí hodnota null) jako nový nepovinný parametr konstruktoru a vlastnost jen pro čtení. Přibudou veřejné typy pro profil a část těla; typ části, funkce, úchop a obrana jsou řetězcové klíče z dat (R2-21), takže nový typ části nemění API. Klíče se v konstruktoru kontrolují jen syntakticky jako ostatní klíče (`ModuleGraph.IsValidId`), věcně je hlídá validace ECSS. Důsledek (o): `IsValidId` pouští jen malá písmena a až z, číslice a podtržítko a začíná písmenem, takže klíče musí být bez diakritiky už v modelu ECSS (F1.A1), např. `kridlo`, `usta`, `drap`, `uchop`, `krunyr`, shodně s dnešními id v ECSS (`vlk_obecny`, `bez_mozku`). Tvar klíčů a kontrola přes `IsValidId` jsou ROZHODNUTO (R2-23). Nové identifikátory anglicky, XML dokumentace česky. Povrch vzroste ze 120 na 120 plus počet nových typů; `ZASADY_API.md` sekce 1.5 a 1.10 se doplní ve stejné větvi a ř. 284 se opraví ze 117 na skutečný počet.
- **Load a serializace definice.** `OrganismDefinition.Load` přijímá `SpeciesAnatomy` jako objekt; serializace definice druhu v Organismu dnes neexistuje (o: žádný JSON ani `Deserialize` v `cs/Willage.Organism`), takže se žádný formát nemění. `AnatomyModule` nemá `ExportState`/`ImportState` (dluh ze sekce 10 `ZASADY_API.md`) a profil je data druhu, ne stav instance, takže se uložení stavu netýká. Kontrola profilu v konstruktoru stejně jako u ostatních `Species*` (neplatný počet nebo prázdný klíč vyhodí výjimku); hlavní brána zůstává validace ECSS.
- **Kompatibilita.** Existující volání `new SpeciesAnatomy(...)` a `Load` bez profilu se překládají a chovají beze změny (nepovinný parametr na konci). `ReferenceCreatures` a všechny testy zůstávají bez profilu, `Load` profil nevyžaduje. Profil čte jen nový test, žádný modul.
- **Obsah profilu.** Část těla nese typ, počet, funkce, příznak vitality (R2-24) a kód obrany; profil nese typ úchopu a počet částí schopných úchopu zadaný v datech (R2-25). Konstruktor kontroluje klíče přes `IsValidId` (R2-23); pravidlo "nejvýš" mezi počtem úchopových částí a funkcemi hlídá validace ECSS (R2-27), Organismus ho neopakuje.
- **Volné části (R2-17).** Profil v Organismu nese jen části s funkcemi, volné části v něm nejsou jako uložená hodnota (zdvojený zdroj pravdy) ani jako výpočet (druhá implementace téhož vzorce vedle ECSS). Odvození v Organismu přijde až s prvním modulem, který je čte (mimo řez 2), a pak jen jako výpočet nad částmi profilu a deklarovaným počtem částí schopných úchopu (min podle R2-27).
- **Hashe, goldeny a otisky.** Kritérium hotovosti podle Jana: existující goldeny a otisky Organismu beze změny, hlídá to test. Navíc NÁVRH testu: stejný scénář vlka a býložravce s profilem a bez profilu dá shodný log a shodný hash.
- **Hotovo, když:** výše uvedené testy projdou, seznam veřejných typů z příkazu 1.10 odpovídá `ZASADY_API.md`, veřejné změny jsou vyjmenované v reportu větve, preset z F2.6 jde předat do `SpeciesAnatomy` v testu pro vlka, jelena, zajíce a člověka.

### F3 Logika po modulech (R2-12)

Až po F2. Každý modul vlastní řez s vlastním plánem, auditem a souhlasem Jana. První kandidát M01 `LifeStage` a kontrola `LifespanDays`. Další kandidáti (o, chybí v kódu): M04 individuální dosahy a seznamy whitelist/blacklist z dat; M06 prahy nebezpečnosti (OPEN.13) a násobiče kandidáta. M05 let a plavání je vlastní řez po E1-17 (R2-05). Logika nad anatomií (zbraně, zranění, nástroje, inventář) do F3 řezu 2 nepatří, je mimo rozsah (R2-13). Kritéria hotovosti F3 stanoví plán příslušného řezu. Každý takový řez pravděpodobně mění hashe a goldeny, proto vyžaduje výslovný souhlas.

### Závislosti a kapacita

- **2A:** merge do main až celé 2A včetně F1.3 a F1.4 (R2-26), kódování až na pokyn Jana. F1.1 a F1.2 nezávislé, jdou první. F1.A nezávisí na F0.1 (R2-18) a může začít hned po schválení plánu. F1.3 a F1.4 čekaly na F0.1, export je hotový (sekce 6) a čekají na Janův pokyn k implementaci. F1.A2 lapsy proti rozměrům potřebují rozměry z F1.3; do té doby se validují proti dnešním datům, nebo se ten laps přidá až po F1.3.
- **2B:** začne až po merge 2A do main. Pořadí F2.1, F2.2, F2.3, F2.4, F2.5; F2.6 po F2.2; F2.7 po F2.6. Cyklus není: ECSS nečte Organismus, 2B jen čte výstup 2A, Organismus nezná ECSS ani po F2.7 (profil jsou vlastní typy Organismu, mapuje je adaptér).
- **Úzké hrdlo jsou data:** F1.4 desítky surových hodnot pro 5 entit (o: dnes 28 hodnot na entitu); F1.A3 odhadem 4 až 12 typů částí na entitu, tedy 20 až 60 záznamů pro 5 entit, všechny jako pracovní odhad.

Odhad rozsahu (odhad, ne závazek), vztaženo k plánu bez anatomie:

- **2A:** F1.1 a F1.2 malé, F1.3 až F1.5 střední (hlavně data). F1.A velikostí zhruba jako F1.3 a F1.4 dohromady, odvození volných částí je malý přírůstek. 2A je asi dvojnásobek původního F1. Výhodou R2-18 je, že F1.A může jít souběžně s čekáním na F0.1.
- **2B:** původní F2 střední, F2.6 malý, F2.7 střední (veřejné typy, konstruktor, zápis API, test neměnnosti hashů). 2B asi o 40 až 50 procent větší než původní F2.
- **Celý řez 2:** asi o 70 až 90 procent větší než plán bez anatomie.

Větve (R2-19 a R2-20, ROZHODNUTO): `ecss-rez-2` slouží jako 2A. Na ní je plán celého řezu 2 (2A i 2B), po schválení přibude kód 2A, audit a opravy a po souhlasu Jana merge `--no-ff` do main. 2B dostane vlastní větev `ecss-rez-2b` z main až po merge 2A; plán 2B zůstává v tomto dokumentu a na začátku větve 2B se zreviduje proti mergnutému stavu.

### Dopad na testy (odhad)

- Ecss: asertace počtu entit, vlastností a metrik, kontrola regenerace, test konstant (F1.1), test `--regeneruj` (F1.2), validace lapsů a anatomie včetně případů "větší", "menší" a "rovno" u počtu úchopových částí (R2-27) a testu minima u volných částí (F1.A6).
- Organism: nové testy v testovacím projektu (F2.2, F2.3, F2.6, F2.7 včetně testu neměnnosti hashů a goldenů), existující testy beze změny. Přepínání na generované hodnoty není součástí řezu 2 (R2-07).

## 4. Otevřené body a rozsah

### 4.1 Otevřené body pro Jana

Žádný otevřený bod k rozhodnutí před implementací, pracovní prahy lapsu anatomie Jan posoudí při schvalování celé 2A. Závislost na datech F0.1 je splněná exportem 2026-12-15 (sekce 6), F1.3, F1.4 a F1.5 jsou hotové na Janův pokyn a laps anatomie proti rozměrům z F1.A2 je dodělaný v 2A na Janův pokyn z 2026-12-15 podle pracovního pravidla v sekci F1.A.

### 4.2 Mimo řez 2 (R2-13, ROZHODNUTO)

- M07 až M20 (48 skupin, řádky 31 až 78): moduly nemají kód ani odsouhlasené checklisty.
- Generování jedince v Organismu, `EntityId`, semeno, genetika a dědičnost (řádky 3 jen část, 87, 88, 95): až po rozhodnutí Jana o změně veřejného API se zápisem v `ZASADY_API.md` (studie 10 krok 5).
- Schéma parametru jako runtime struktura, vrstvy výkonu, uložení a svět (81, 90, 92): bez spotřebitele v M01 až M06.
- Autonomie a manuální výjimky Inteligence zvířat (E1-28 až E1-33).
- Zbraně, zranitelnosti, domestikovatelnost, ekologie (návrhy 8 až 11). Anatomie jako data je v řezu 2 (R2-04); vrozené zbraně, zranění částí, použitelnost nástrojů a sloty inventáře nad ní zůstávají mimo, shodně se ZBR-06.
- Závazné stupně atributů z náhledu (E1-06, E1-13, studie 2.13).

## 5. Rizika

- Data místo kódu: F1.4 a F1.A3 mohou být větší než celý kód řezu. Nekvalitní odhady s proveniencí "smyšlená" by se staly zdrojem pravdy.
- Anatomie výrazně zvětšuje řez (sekce 3, asi o 70 až 90 procent). Rozdělení na 2A a 2B (R2-19) drží audity menší.
- Data anatomie jako pracovní odhad bez tabulky (R2-18): později se mohou rozejít s listem Anatomie a rozsahy; srovnání tabulky s repem je otevřená práce mimo řez 2.
- Riziko zadrátování: struktura těla podle vlka. Pojistka: typy a funkce jako data modelu, testy na vlkovi, býložravci a člověku, žádná větev podle id druhu.
- Předčasné API (R2-14 b): veřejné typy anatomie bez spotřebitele se pravděpodobně změní s M12 nebo M11; řetězcové klíče (R2-21) tento dopad zmenšují.
- Neměnnost hashů po F2.7 stojí na tom, že profil nic nečte; každé pozdější čtení profilu modulem je nový řez se souhlasem Jana.
- Adaptér dnes obsahuje klíče polí, která v Organismu neexistují, kontrakt adaptéru proti Organismu není testem hlídaný (F2.1).
- Generovaný preset není spotřebovaný žádným testem Organismu, takže dnes chybu mapování nic nezachytí.
- Rozdíly ruční vs generované hodnoty (vlk Odolnost 18 vs 12) mohou ukázat, že kalibrace ECSS nebo ruční hodnoty jsou chybně; o tom, co platí, rozhoduje Jan.
- Test konstant (R2-09) chrání jen proti zapomenutí; zvýšení `AdapterVersion` zůstává ruční krok a otisk změnu konstanty nezachytí.
- Stav "existuje" v inventáři je převzatý z tabulky a ověřený jen namátkou.

## 6. Stav implementace 2A (2026-12-15)

Konsolidační větev `ecss-konsolidace` z `origin/ecss-rez-2` 8f1acdf,
jen lokálně, bez merge na main a bez pushe. Baseline před
implementací vlastním během: ECSS OK 87, Organismus OK 2103.

| Krok | Stav |
| --- | --- |
| F0.1 export vzorců | hotovo 2026-12-15 exportem přes připojené Google Tabulky na Janův pokyn, ne dodáním Janem podle původního znění R2-06. Všech 15 listů tabulky ECSS prototyp je v `ecss/export-tabulky/` jako CSV se vzorci, celkem 6358 buněk se vzorcem. Ověření P4 je v `ecss/export-tabulky/README.md`: normalizace a agregace stojí na fixních kotvách z listu Kotvy a váhy, PERCENTILE ani AVERAGE se nevyskytují, MIN a MAX jsou ořez jedné hodnoty, relativní jsou jen pořadí RANK, překryv rozsahů a validace a do skóre nevstupují. P4 je splněné, F1.3 a F1.4 už F0.1 neblokuje |
| F1.1 test konstant | hotovo, pojmenované konstanty stropů, faktorů a prahu 100, kotvy náhledu hlídá chování |
| F1.2 `--regeneruj` | hotovo podle R2-10, test chyby i pouhého varování |
| F1.3 nové metriky a vlastnosti | hotovo 2026-12-15 na Janův pokyn, model `ecss-model-2a-2`, otisk `ecss-otisk-4`. Přidány vlastnosti Obratnost, Výbušnost, Zrak, Sluch, Charisma a Vzhled se 7 metrikami a kotvami přesně z exportu F0.1 a 18 neskorovaných metrik těla, výživy, spánku, životnosti a bezpečné vzdálenosti. Let a plavání dál odložené podle R2-05. Charisma a Vzhled platí jen pro humanoidy (`applies_to: humanoid`) a vědomě nemají rozptyl, export ho nemá. `flee_safe_distance_m` je v katalogu jen jako průchozí rozhodnutá herní hodnota M06 pro validaci vůči dosahu zraku, adaptér ji nikdy negeneruje. Dílčí metriky sekce 6 plánu řezu 1 bez kotev v exportu (stabilita, koordinace, přesnost a reakce Obratnosti, další metriky Výbušnosti, Zraku a Sluchu) a části F1 skupin bez zdroje v exportu (sazby potřeb, většina únavy, `EnergyStoreMin/MaxDays`, výstupní poloměry a všímavost, sneak a crawl) jsou vědomě odložené, kotvy se nevymýšlejí. Existující kalibrace 1A se exportem nepřepisovala, rozptyl Odolnosti proto dál neodpovídá exportu (40 proti 50 v exportu, rozptyl Čichu 50 s exportem sedí) a kalibrace zůstává otevřená |
| F1.4 surové hodnoty 5 entit | hotovo 2026-12-15 na Janův pokyn, katalog `ecss-katalog-2a-2`. Nové skorované hodnoty a neskorované hodnoty těla, výživy, spánku a životnosti čtyř entit exportu jsou strojově z exportu F0.1 s proveniencí pracovní odhad, bezpečná vzdálenost je průchozí rozhodnutá herní hodnota M06, všechny observace přerazítkované na `ecss-model-2a-2`, neznámé a neaplikovatelné hodnoty absent a ne nula. Člověk na lidském stropu, kterého export neobsahuje, má mimo Inteligenci výslovně hodnoty průměrného člověka jako předpoklad referenčního jedince. Existující hodnoty 1A se exportem nepřepisovaly, jejich rozdíly proti exportu zůstávají otevřená kalibrace: z 72 srovnatelných hodnot se repo a export liší ve 36, u zvířat systematicky v dílčí Inteligenci, nosnosti a vytrvalosti, část rozdílů může být jiná definice metriky. Typické hmotnost, výška a délka jsou z listu Katalog, min a max z listu Anatomie a rozsahy, typické hodnoty listu Anatomie a rozsahy se vědomě nepoužívají a liší se, takže jelenova typická výška a délka jsou pod min a F1.5 to má hlásit jako varování, ne srovnat. Životnost je z listu Katalog ve dnech, maximální věk listu Anatomie a rozsahy má jinou sémantiku. Test pokrytí je zpět na všechny aplikovatelné vlastnosti |
| F1.5 validace lapsů | hotovo 2026-12-15 na Janův pokyn. Lapsy jako varování podle R2-11: kapacita žaludku pod denní energií, rychlost příjmu nejvýš na úrovni toku trávení, průtok trávení za den pod denní energií, bezpečná vzdálenost útěku pod dosahem zraku a typická hodnota rozměrů mimo rozsah min až max. Obrácený rozsah min nad max je chyba, pořadí rychlostí je chyba a rovnost rychlostí je podle listu 06 porušení. Katalog hlásí 4 lapsy žaludku, 5 lapsů bezpečné vzdálenosti a 2 lapsy jelenových rozměrů |
| F1.A1 až F1.A6 anatomie | hotovo, původně model `ecss-model-2a-1` a otisk `ecss-otisk-3`, po F1.3 a F1.4 model `ecss-model-2a-2`, katalog `ecss-katalog-2a-2`, otisk `ecss-otisk-4`. Laps anatomie proti rozměrům a částem z F1.A2 dodělaný 2026-12-15 na Janův pokyn podle pracovního pravidla v sekci F1.A jako varování podle R2-11, katalog 2A žádný takový laps nehlásí |
| Migrace N1 celá | hotovo 2026-12-16 na větvi `ecss-n1-anatomie` podle `PLAN_MIGRACE_N1_ANATOMIE.md`: vnořené objekty s entitami, model `ecss-model-2b-1`, katalog `ecss-katalog-2b-1`, trup ve všech profilech, jelení parohy, validátor a lapsy na entity a objekty, diagram regenerovaný, herní export D1, otisk vnořeného tvaru a regenerace presetů v herní fázi N1.5 a N1.6, závěr N1.8 celek a audit |

Rozpory plánu proti kódu nalezené při kontrole: `EvidenceStatus`
zná Measured, Estimated a Fictional, ne Invented, text F1.A3 je
opravený. Laps anatomie proti rozměrům z F1.A2 byl dodělaný
2026-12-15 na Janův pokyn v 2A, pravidlo je pracovní provedení
v sekci F1.A, ne rozhodnutí Jana o prazích.
Bloky F1.1, F1.2, F1.3, F1.4, F1.5 a F1.A1 až F1.A6 jsou v kódu
hotové, každý z bloků F1.3, F1.4 a F1.5 s vlastním nezávislým
skeptickým review a opravami nálezů. Nezávislý skeptický audit
celé 2A je hotový 2026-12-15, opravy auditu jsou malé commity
na této větvi (neznámá vnořená položka JSON jako chyba načtení,
součty částí anatomie bez přetečení a laps ne nad duplicitní
funkcí, testy negenerování `flee_safe_distance_m` a otisku
slovníku i částí anatomie, přísné načítání JSON včetně povinných
položek, duplicitních klíčů a enumů i pro odchylky, deterministické
výstupy bez ohledu na kulturu a OS, adaptér bez výjimky při chybě
validace, nula u metriky nižší-je-lepší a chybějící profil
anatomie jako chyba). Ověření vlastním během při auditu:
ECSS testy OK 167, Organismus OK 2103 (první běh měl 2 výkonové
chyby tiku 1 000 entit s Feed 2,599 a 3,471 ms nad prahem
2,5 ms, opakovaný běh zelený, Organismus se v 2A nemění),
Gen testy OK 754 za 8 minut 14 sekund, kontrola shody diagramů
OK a druhé `--regeneruj` beze změn. Zbývá jen Janův souhlas
s merge celé 2A podle R2-26 včetně cílové větve a jména větve
na originu a posouzení pracovních bodů při schvalování: prahy
lapsu anatomie 30 délek těla a 30 kg, Charisma a Vzhled jen pro
humanoidy a bez rozptylu, průchozí role `flee_safe_distance_m`,
kalibrační rozdíly repo proti exportu 36 ze 72 a rovnost
rychlostí jako chyba pořadí podle listu 06. Do té doby se nic
nepushuje a nemerguje na main. Rozpor proti původnímu znění R2-06 a F0.1: export nedodal Jan jako soubor, vznikl přes připojené Google Tabulky na Janův pokyn z 2026-12-15. Další rozpor z exportu: hlavní katalog tabulky má 20 entit bez člověka na lidském stropu, ačkoli plán řezu 1 P5 počítá s jeho doplněním a katalog v repu entitu má. Je zapsaný v `ecss/export-tabulky/README.md`.
Řez 2B (F2.1 až F2.7) je hotový 2026-12-15 večer na Janův pokyn
pokračovat v plánu, na konsolidační větvi `ecss-konsolidace` místo
vlastní větve po merge 2A podle R2-19 a R2-20, merge na main až
na Janův pokyn. F2.1 registr cílů adaptéru a mapování metrik na
pole Species* s reflexním testem a úplností oběma směry, adaptér
`ecss-adapter-willage-2b-3`. F2.2 generovaný preset se všemi
mapovanými poli a sestavení OrganismDefinition.Load v testech pro
vlka, jelena, zajíce a člověka, herní konfigurace bez zdroje v ECSS
zůstává ruční. F2.3 srovnávací test generovaných a ručních hodnot,
rozdíly se jen hlásí a stupně jsou označené jako nezávazný náhled.
F2.4 odchylky na všechny parametry presetu, meze E1-20, doména
výsledného stavu a atomické neuplatnění při její chybě. F2.5 debug
výpis provenience přes přepínač `--debug` testovacího runneru.
F2.6 strukturální anatomický profil v generovaném presetu, přesné
porovnání profilů čtyř druhů, provenience zůstává v katalogu a
volné části nejsou uložená hodnota. F2.7 volitelný profil v
SpeciesAnatomy, nové veřejné typy SpeciesAnatomyProfile a
SpeciesAnatomyPart, povrch 122 typů zapsaný v ZASADY_API, žádný
modul profil nečte a hashe ani goldeny se nemění.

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
