# Archiv: hodnocení organismu od GPT (2026-12-05)

> **Archiv návrhu GPT, není zdroj pravdy.**

- Zdroj: Jan poslal hodnocení v chatu 2026-12-05 (t1313u). GPT prostudoval dokumentaci v `main` pod `docs/Resources/Organismus/` (moduly M01–M20, společná specifikace, rozcestník `Organismus.md`, `Moduly_navrh.md` a především `TODODodo.md`).
- GPT hodnotil **návrh cílového datového modelu**, ne hotovou implementaci, a rozlišoval odsouhlasené, návrh a otevřené.
- Tento soubor je souhrn po sekcích, ne doslovný přepis celé zprávy.

## Hodnocení Willage-ideas

Body 1–3 z recenze (rozpory v dokumentaci vůči už odsouhlaseným rozhodnutím) jsou opravené v této větvi (`organismus-uklid`):

1. **M19 Ochočení** — práh je hranice ochočení (`TamingThreshold`), ne nepřítomnost modulu; modul mají všechny organismy (t1296u).
2. **Únava v M03** — ukládají se body únavy, stupeň a postihy se dopočítávají; škála 0–100 je stav ověřené (staré) simulace, ne cílový model (t1288u, t1292u, t1306u, t1307u).
3. **Boj** — cílový systém je odsouhlasený (t1293u, M11); postupné zapojení do simulace zůstává otevřené, s doporučením (návrh): zvěř zatím jednoduchý výsledek lovu, dokud nebude blok souboje.

Bod **A** (hierarchie oblast → modul v `ModuleSet` → datový blok → rozhraní) Jan odsouhlasil 2026-12-05 (t1316u). Zapsáno v [Organismus.md](../../Resources/Organismus/Organismus.md) a stručně v [Spolecne.md](../../Resources/Organismus/Moduly/Spolecne.md).

Body **B–F** Jan odsouhlasil 2026-12-05. Zapsáno v `Organismus.md`, `Spolecne.md` a příslušných modulech:

- **B** (t1317u) povinné a volitelné závislosti modulů; chyba chybějícího povinného už při načtení druhu; uložená entita obsahuje jen své moduly a jejich data.
- **Úložiště** (t1318u) zatím JSON a in-memory paměť, později databáze na serveru. **Návrh, čeká na potvrzení:** rozhraní `IEntityStore`.
- **C** (t1319u) jeden vlastník hodnoty (stres M10, únava a `Bezpeci` M03, atributy M02 čtou postihy a dopočítávají výslednou hodnotu; strach vůči jedinci M09).
- **D** (t1320u) rozklad a výtěžnost do samostatné oblasti [Resources](../../Resources/Resources/README.md); M14 si nechá stav těla po smrti a potenciál částí.
- **E** (t1321u) modulární časování: pevný tik 10 Hz, různé frekvence modulů; intervaly jsou pracovní čísla k ladění.
- **F** (t1322u) M09 typ vazby / tři skóre / konflikt; `Bond` je hrana M09 typu „pán“; M19 má jen `TamingProgress`, `TamingThreshold`, `TamenessDecay`.

## Souhrn hodnocení GPT

### Celkové hodnocení

Celková koncepce: **8,5/10** (architektonické hodnocení dokumentace, ne skóre projektu).

| Oblast | Hodnocení |
|---|---|
| Modularita a rozšiřitelnost | 9/10 |
| Rozdělení odpovědností | 9/10 |
| Datový model a vlastnictví dat | 8/10 |
| Biologická a behaviorální provázanost | 8,5/10 |
| Konzistence mezi moduly | 7/10 |
| Uzavřenost specifikace | 6/10 |
| Připravenost k implementaci celku | 6/10 |

Závěr GPT: směr je velmi dobrý, není důvod vracet se k základní koncepci ani ji zásadně předělávat. Dokumentace už obsahuje několik velmi dobrých architektonických rozhodnutí. Největší problém nyní není nedostatek modulů, ale jejich vzájemné hranice, nejednotná terminologie a několik nevyřešených vazeb. `TODODodo.md` není jen seznam drobných nedodělků — obsahuje rozhodnutí, která mohou ovlivnit strukturu systému, a ta by se měla řešit před implementací dalších částí.

### 1. Nejsilnější části

**A. Obecný organismus a skládání z modulů.** Tři skupiny dat (`OrganismDefinition`, `OrganismGenetics`, `OrganismInstance`); každý modul nese vlastní části těchto skupin, entita je `ModuleSet`. Vlk, člověk i nestvůra se skládají ze stejných prvků s rozdílnými moduly a konfigurací. Genetika má rezervovaný prostor, není násilně implementovaná. Doporučení: princip zachovat. Zdroj: `Organismus.md`.

**B. Vlastní rozhraní každého modulu.** Ostatní systémy nesmějí přistupovat přímo k interním datům, jen přes rozhraní a fasádu entity (rozhodnutí z 5. 12.). Umožňuje to měnit vnitřek modulu, kontrolovat změny stavů, sjednotit přístup simulace, boje a UI a později přidávat moduly. Dokument popisuje princip, ale neřeší společný kontrakt rozhraní, životní cyklus, inicializaci a aktualizaci — to je další návrhová etapa, ne důvod měnit princip. Zdroj: `Moduly/Spolecne.md`.

**C. Oddělení potřeby, nálady, emoce a chování.** Need, Emotion, Mood, Personality a Behavior jsou rozlišené; nálada přímo nenařizuje akci, jen může ovlivnit ochotu riskovat nebo hledat bezpečí. Konkrétní útěk vzniká rozhodováním. Paměť je oddělená od osobní historie: paměť může být zkreslená a zapomenutá, historie je objektivní záznam. Zdroje: M03, M06 a související moduly.

### 2. Problémy 2.1–2.4 a 4. Rozpory 4.1–4.5

GPT v recenzi rozebíral problémy a rozpory mezi moduly (v původní zprávě oddíly 2.1–2.4 a 4.1–4.5). Willage-ideas proti `main` ověřil tři konkrétní rozpory v textu vůči už odsouhlaseným rozhodnutím a v této větvi je opravil (viz hodnocení výše: M19, únava, boj). Další navržené úpravy hranic a vlastnictví (závislosti, jeden vlastník hodnoty, Resources vs. M14, časování, vztahy a `Bond`) jsou body B–F a čekají na Jana.

### 5. Priority A / B / C

GPT doporučil nejdřív uzavřít společné základy, teprve potom doplňovat katalog parametrů.

**Priorita C — konkrétní konfigurace a ladění** (až po ověření modelu): číselné váhy potřeb a preferencí; rádiusy vnímání a prahy událostí; konkrétní profily vlka, jelena a koně; prahy soudržnosti stáda; délka paměti a její kapacita; konkrétní parametry chovu; dovednostní a bojové číselníky.

**Co GPT zatím nedoporučoval řešit:** vymýšlet desítky dalších osobnostních rysů, emocí, typů paměti nebo sociálních skóre. Katalog budoucích možností je už široký; další rozšiřování by teď spíš zvyšovalo složitost. Nejdřív musí být jasné, jak spolu současné moduly komunikují. Zdroj: `TODODodo.md`.

### 6. Výkonnost a simulace

Dokumentace je podle GPT překvapivě dobrá. `Principy_ze_simulace.md` uvádí ECS a datově orientovaný přístup, pevný tik 10 Hz, deterministické vyhodnocování, opakované využívání bufferů, JSON profily druhů, prostorovou mřížku, předhřívání terénní cache a měřený rozpočet pod 2,5 ms pro 1 000 entit — konkrétní výsledky, ne jen předpoklady.

Upozornění: cílový datový model bude výrazně širší než současné jádro. Současná simulace počítá všechny entity každým tikem, což je ověřené a pro dnešní rozsah rozumné. V cílovém systému přibude psychologie, sociální vztahy, paměť, zdraví, reprodukce, boj, inventář a chov. GPT neříká, že 10 Hz nebude stačit; nechtěl by, aby každý modul musel být aktualizován při každém tiku. Doporučuje zachovat pevný simulační čas, ale navrhnout modulární časování: okamžité reakce na události, pravidelné aktualizace potřeb a chování, pomalejší aktualizace fyziologie, dlouhé intervaly pro reprodukci, růst a populaci. To by mělo být součástí cílové architektury už teď, i když se realizace může odložit.

### 7. Jak by GPT postupoval dál

Nedoporučuje teď doplňovat jednotlivé parametry v každém modulu. Nejprve dokončit společnou architektonickou vrstvu, v tomto pořadí:

1. Uzavřít strukturu modulů (oblasti, skutečné moduly, datové bloky, rozhraní a závislosti).
2. Uzavřít pravidla vlastnictví dat (každá hodnota má jednoho vlastníka; ostatní ji čtou nebo mění přes definované operace).
3. Dokončit společný životní cyklus entity (vznik, inicializace, aktivace modulů, aktualizace, smrt, uchování historie, případné obnovení).
4. Dopracovat vazby mezi organismem a světem (zdroje, prostředí, části těla, materiály, inventář, dovednosti a činnosti).
5. Ověřit model na referenčních organismech (laň, zajíc, vlk, vesničan a jedna nestvůra — každá ukáže jinou kombinaci modulů).
6. Teprve potom doplňovat konkrétní hodnoty a prahy.

### 8. Konečný názor GPT

Návrh přestal být pouhým modelem zvířete a začal být obecným modelem živé entity. To je správně pro Willage: stejný systém má obsloužit zvěř, hospodářská zvířata, vesničany, hráčské postavy, nestvůry a případně další inteligentní bytosti, aniž by pro každou skupinu vznikal jiný systém potřeb, pohybu, rozhodování nebo sociálních vztahů.

Největší riziko vidí v tom, že se bude příliš rychle rozšiřovat katalog parametrů, zatímco společné kontrakty a hranice modulů ještě nejsou uzavřené. To by změnil ne omezením cílové vize, ale tím, že se nejprve dokončí její společné základy.

Verdikt: architekturu zachovat, nevracet se na začátek, ale před další implementací udělat jednu konsolidační revizi společných pravidel a otevřených rozporů. Tím se sníží riziko, že později bude nutné předělávat už hotové moduly kvůli nepřesným hranicím.
