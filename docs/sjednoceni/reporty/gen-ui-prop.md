# PROP: UI okna Generátor světa, body 1–6 (Jan t1088u, [pt1088u])

Větve (řetěz z `main` 87c34b5): `gen-ui-1` → `gen-ui-2` → … → `gen-ui-6`. Jen C#, krátké skripty, uzly viditelné v editoru, žádné experimenty
v jádře (jádro řeší `gen-g6-dluhy` zvlášť). Všechny dnešní otisky planety musí zůstat beze změny (mapa `800d420bb00047de`, klima `cb11da8d141a2a5e`, 86 vodníků).

| # | Větev | Co | Ověření |
|---|---|---|---|
| 1 | gen-ui-1 | Pryč zástupná tlačítka a panely (Uložit sadu, U-1, U-2, poznámky M7–M9 a 7d v řezu); neutrální text u nehotových modulů | Godot testy G-5/G-6/G-7 upravené, snímky |
| 2 | gen-ui-2 | Seed v horní liště; Uložit/Načíst WPLN přes FileDialog | test: seed → klíče M0…, soubor uložen/načten přes dialog |
| 3 | gen-ui-3 | Sbalitelné skupiny parametrů + hledání (diakritika, víc slov) | C# test hledání, Godot test, snímek |
| 4 | gen-ui-4 | Nápověda „?“ z metadat schématu | C# test textu, Godot test |
| 5 | gen-ui-5 | Jedno synchronizované ovládání izolace (M1–M6) | Godot testy izolace |
| 6 | gen-ui-6 | Značka zastaralého náhledu a řezu | Godot test |

## Zjištění před začátkem (opravuje můj dřívější odhad)
- Schéma parametrů **nemá žádné texty `popis` k jednotlivým parametrům** (`Napoveda` je prázdná u všech 202, `Poznamka` mají jen 9 zamčených).
  Nápověda v bodu 4 se proto skládá jen z existujících metadat (název, skupina, modul, typ, jednotka, rozsah, výchozí a aktuální hodnota, důvod zamčení).
  Skutečné věty o tom, co parametr dělá, zůstávají k dopsání do slotu `Napoveda`.
- Godot testy i snímky jdou na boxu (Godot mono + Xvfb), PC Janovi není potřeba.

## Základ před změnami
C# sada 747 OK / 0 chyb; Godot `GeneratorSvetaTest` 22 OK; snímky před změnou: `gen-ui/pred/`.

## Výsledek (větve gen-ui-1 … gen-ui-7)
| # | Větev | Výsledek |
|---|---|---|
| 1 | gen-ui-1 | pryč zástupná tlačítka a panely, neutrální text u nehotových modulů; snímky `gen-ui/pred`, `gen-ui/1-uklid` |
| 2 | gen-ui-2 | seed v liště (`SeedPlanety`, synchronní s editorem M0), Uložit jako… / Načíst… přes FileDialog; `gen-ui/2-seed-dialog` |
| 3 | gen-ui-3 | sbalitelné skupiny + hledání (`HledaniParametru` v C#, `SkupinaParametru`, `HledaniLista`); `gen-ui/3-hledani` |
| 4 | gen-ui-4 | nápověda „?“ z metadat (`NapovedaParametru`) v panelu pod parametry; `gen-ui/4-napoveda` |
| 5 | gen-ui-5 | jeden stav izolace: tlačítko, rozbalovátko vrstev a rozbalovátko režimu řezu M3 se přepisují navzájem; `gen-ui/5-izolace` |
| 6 | gen-ui-6 | značka a ztmavení zastaralého náhledu a řezu (`ZastaralostNahledu`); `gen-ui/6-zastaraly` |
| 7 | gen-ui-7 | krok k návrhu okna od Jana (t1090u): tmavě zelené téma (`nastroje/GeneratorSvetaTema.tres`), ilustrace + popis u každé skupiny (`IlustraceSkupin`, složka `nastroje/ilustrace/`); `gen-ui/7-tema` |

Jádro (dluhy G-6) je ve větvi `gen-g6-dluhy`, viz `gen-g6-dluhy-prop.md`.

### Návrh okna od Jana (t1090u) × stav
Hotovo: horní lišta se seedem a Uložit/Načíst WPLN, seznam modulů se stavem a časem, sbalitelné skupiny s ilustrací a popisem, posuvník + číselník, přepínače, nápověda, izolace, značka zastaralosti, náhled s výběrem vrstvy a úsečkou řezu, řez s údajem x/y/z pod kurzorem, řetěz přepočtu dole + stav jádra, tmavě zelené téma.
Zbývá (jen UI, žádné jádro): stavová tečka v seznamu modulů místo barevného textu, odznak stavu planety v liště, zaškrtnutí v řetězu přepočtu, velikost náhledu jako popisek, skutečné ilustrace (stačí soubory `res://nastroje/ilustrace/<modul>/<skupina>.png`), pravý sloupec do posuvného kontejneru (při M5 přeteče okno 1600 × 960 – už před touto prací), tlačítko „Uložit sadu“ (v bodu 1 odstraněno jako zástupné; v návrhu je vypnuté).

---

# Gen-UI 8 (+ 9): sdílená knihovna UI a šablona okna z návrhů od Jana (t1093u, [pt1093u])

Větev `gen-ui-8` (z `gen-ui-7`). Podklady od Jana: návrhy oken M0–M5, katalogy komponent M0 a M1 a hlavní reference **Knihovna UI kontejnerů**
(všechno v `docs/sjednoceni/reporty/gen-ui/navrhy/`). Jen UI, jádro beze změny; otisky planety stejné (mapa `800d420bb00047de`, klima `cb11da8d141a2a5e`, 86 vodníků).

## Rozhodnutí
1. **Jedna sdílená knihovna, žádný design zvlášť pro modul.** Obecné komponenty jsou ve `godot-prototyp/scripts/cs/Ui/` (namespace `WillagePrototyp.Ui`)
   a `godot-prototyp/nastroje/ui/` (scény). Okno `GeneratorSveta.tscn` je z nich složené; na modulu závisí jen to, co dodává data (konfigurátor ze schématu,
   `NahledModulu`, `PohledRezu`) – ne vzhled.
2. **Jeden motiv** `nastroje/GeneratorSvetaTema.tres` (tmavě zelená): typové varianty `PrimarniTlacitko`, `Zalozka`, `PolozkaModulu`, `HlavickaSkupiny`,
   `Odznak{Zeleny,Zluty,Cerveny,Sedy}`, `InfoBox`/`VarovaniBox`/`ChybaBox`/`UspechBox`, `KrokRetezu*`, `LegendaBox`, `KurzorLista`, `KartaHlavicka`, `Tlumeny`; přepínač
   (CheckButton) jako zelená „pilulka“, ProgressBar zeleně. Barvy a rámečky se mění jen tady.
3. **Typ řádku parametru se vybírá podle schématu** (`EditorParametru`, `PopisEditoru.Druh`): celé/desetinné → číslo (+ posuvník, když schéma zná rozsah) s jednotkou;
   `JenCteni`/potvrzená planeta → zámek (ikona + důvod v tooltipu, pole nelze měnit); logický → přepínač on/off; výběr s ≤ 4 možnostmi → přepínací tlačítka
   (volitelná ikona volby `ikony/volby/<parametr>_<volba>.png`), delší výběr → rozbalovací seznam; pole se dvěma čísly (`StartBlok`) → souřadnice X, Y; dvojice `…Min…`/`…Max…`
   ve stejné skupině (`DvojiceParametru.Najdi`, čistý C#) → řádek **Rozsah** (`RozsahParametru`, dva samostatné editory); text → textové pole; ostatní pole a tabulky zůstávají JSON.
4. **Hodnoty jen z reálných dat.** Legenda (`LegendaNahledu`), souhrn náhledu (`SouhrnNahledu`) a souhrn parametrů (`SouhrnParametru`) jsou čistý C# v `Willage.Gen.Api`
   (testované), počítají z hodnot mapy, `NahledMapyDto.Cisla` a sady parametrů; klíč, který se nespočetl, se v souhrnu neukáže. Texty popisů modulů jsou prozatímní (`PopisModulu`).
5. **Ilustrace a ikony jsou slot na soubor.** Ilustrace skupiny `res://nastroje/ilustrace/<modul>/<skupina>.png`, ikona skupiny `<skupina>-ikona.png`, ikona modulu `ilustrace/ikony/<modul>.png`,
   ikony kategorií `ilustrace/ikony/kategorie/<název>.png` (sada 19 zástupných ikon), UI ikony `ilustrace/ikony/ui/`. Chybí-li soubor, použije se zástupný; skutečné obrázky se jen dopíšou.
6. **Dev galerie** `nastroje/ui/GalerieUi.tscn` (+ `GalerieUiTest`) ukazuje všechny komponenty pohromadě jako reference od Jana; hodnoty jsou ilustrační.
7. Generované `.import` soubory nových PNG nejsou v commitu (Godot je vytvoří při otevření projektu); testy na boxu spouští nejdřív `godot --headless --import`.

## Knihovna: komponenty × reference Knihovna UI
| Skupina v referenci | Komponenta (soubor v `scripts/cs/Ui/`, scéna v `nastroje/ui/`) |
|---|---|
| Panely: hlavní rozbalený/sbalený (ilustrace + popis) | `PanelSbalitelny` (+ `PanelSbalitelny.tscn`); parametrová skupina = `SkupinaParametru` (potomek, `SkupinaParametru.tscn`) |
| Panely: informační / varovný / chybový / úspěšný | `PanelHlaska` (`Druh`: Info, Varovani, Chyba, Uspech) |
| Panel statistický / souhrn | `PanelStatistika` (ikona, název, hodnota) |
| Vstupy: číslo s jednotkou, zamčená, posuvník, rozsah, X/Y, text, rozbalovací seznam | `EditorParametru` (řádek ze schématu), `RozsahParametru` |
| Volby: přepínač, tlačítka s ikonou | `EditorParametru` (Prepinac, Volba ≤ 4) |
| Volby: rádio, checkbox | `VolbaRadio`, `VolbaZaskrtavaci` (zatím jen v galerii; schéma nemá, co by je určilo → TODO) |
| Volby: segmentový přepínač / záložky | `SegmentovyPrepinac` (záložky vrstev náhledu) |
| Náhledy: mapa, 3D model, profil/řez | `NahledModulu` (mapa, záložky), `Nahled3DTorus` (torus v SubViewportu), `ProfilRezu` + `PohledRezu` |
| Tabulka / seznam | `TabulkaUi` (`TabulkaPasem` u M5 zatím vlastní) |
| Stavové štítky + průběh výpočtu | `StavovyStitek` (SPOČÍTÁNO / PROBÍHÁ / ČEKÁ / CHYBA / NEAKTIVNÍ), `PrubehVypoctu` |
| Ikony kategorií | `IkonaUi` + 19 zástupných PNG |
| Akční tlačítka | `AkcniTlacitka` + varianta `PrimarniTlacitko` |
| Navigace pipeline M0 → M9 s fajfkami | `KrokRetezu` (+ `RetezPrepoctu` v okně) |
| Legenda náhledu | `LegendaUi` |
| Karta s nadpisem | `KartaPanel` |

## Návrhy M0–M5 × stav (snímky `gen-ui/8-sablona/moduly/modul-M0.png` … `modul-M9.png`, 1920 × 1080)
Společně pro všechny moduly: horní lišta (logo, verze, odznak „NEPOTVRZENÁ/POTVRZENÁ PLANETA“, seed, příkazy), seznam modulů se stavovou tečkou, ikonou, stavem a časem, hlavička modulu
(ikona, popis, štítek stavu), akční tlačítka, parametrové skupiny s ikonou/ilustrací/popisem, hledání, nápověda, pravý sloupec v posuvném kontejneru (**M5 už nepřetéká okno**),
záložky vrstev + popisek velikosti, legenda (M1 typy reliéfu, M2, M3, M4, M5, M6 podle vrstvy), souhrn parametrů a souhrn náhledu, řez s údajem x/y/z, diagnostika (otisk, čas, paměť),
dole řetěz přepočtu s fajfkami, zvýrazněný zvolený modul, štítek stavu a průběh výpočtu (%).

| Návrh | Hotovo | Chybí / TODO (nespočítáme nebo neumíme) |
|---|---|---|
| M0 | Torus (3D) výchozí záložka (mapa biomů na `TorusMesh`, přibližné omotání), Mapa: výška/eroze/teplota/srážky/biomy, souhrn parametrů se světem X × Y, blokem, sloupcem, startovním blokem, diagnostika (otisk mapy, čas, paměť) | záložka Mřížka a „projekce“ (jen mapa); 3D torus není věrná projekce, jen orientační; hodnota „uzel klimatu a eroze 32 m“ je v M4, ne v M0 |
| M1 | záložky vrstev (výška, typ reliéfu, horniny, sopky, masiv, reliéf), legenda typů reliéfu s podíly, profil, souhrn (počet sopek …) | záložky Sklon / Křivost / Orientace / Rozdíl (jádro je nepočítá) |
| M2 | pevnina / moře / výška / pánve / šev / rozdíl M2 − M1, legenda s podílem pevnina/moře, řez i pod hladinou, souhrn (kontinenty, ostrovy, pánve) | vrstva „Hloubka oceánu“ (nespočítaná) |
| M3 | typy hornin / mince / výška, legenda hornin s podíly, geologický řez s režimy, souhrn | záložky Věk / Struktury / Intruze a „pořadí vrstev“ (jádro nemá), legenda je z reálné mapy, ne z návrhu |
| M4 | výška / erozní síť / změna / jezera / koryta, souhrn eroze (průměr, max, uzly), řez po erozi | záložka Sedimenty, náhledy „před/po“ vedle sebe, statistika „řez M3 vs M4“ |
| M5 | biomy / teplota / srážky / vlhkost / koryta / jen klima, legenda biomů s podíly, tabulka pásem, řez s teplotou a srážkami | záložka Pásy a „podíly pásů“ jako graf, biomové pásy v řezu |
| M6–M9 | stejná šablona (záložky M6 včetně vody), M6d/M8/M9 štítek NEAKTIVNÍ | – |

## Další TODO (UI, jádro netřeba)
- Skutečné ilustrace skupin, ikony modulů a kategorií (sloty hotové).
- „Uložit sadu…“ je vypnuté tlačítko (jádro nemá pojmenované sady parametrů).
- Rádio / zaškrtávací volby zatím jen v knihovně (schéma neříká, který výběr je rádio).
- Ikony voleb v tlačítkové volbě (slot `ikony/volby/…`).
- Jednotné `TabulkaUi` i pro tabulku pásem M5.
- Torus 3D: věrnější mapování (dnes UV toru); rotace myší.

## Ověření
C# sada a Godot testy: `GeneratorSvetaTest`, `NahledyTest`, `NahledyM4M6Test`, `JadroTest`, `GalerieUiTest`, `SablonaSnimkyTest` – výsledky v závěrečné zprávě; snímky
`gen-ui/8-sablona/` (okno, `moduly/`, `galerie/knihovna-ui-galerie.png`, `nahledy/`, `nahledy-m4m6/`).

Výsledky (Gen-UI 8): C# sada 782 OK / 0 chyb; Godot: GeneratorSvetaTest 52 OK, NahledyTest 23 OK, NahledyM4M6Test 23 OK, JadroTest 12 OK, GalerieUiTest 6 OK, SablonaSnimkyTest 55 OK – všechny 0 chyb.

## Gen-UI 9 – referenční výřezy mapy u skupin parametrů (NÁVRH ke schválení)
Zadání Jana (13:44, upřesněno 13:46): u skupin parametrů doprovodné referenční obrázky, zjednodušeně ukazují, co skupina upravuje; mohou, ale nemusí být interaktivní.
Upřesnění: „malé referenční kusy mapy, na kterých se to demonstruje“ – jen návrh, nemusí být hotové pro všechny skupiny.

### Co už existuje (zjištění před stavbou)
- `PanelSbalitelny` / `SkupinaParametru` má vlevo `Ilustrace` (TextureRect 150×100) a vpravo popis; obrázek se bere z `res://nastroje/ilustrace/<modul>/<skupina>.png` (`IlustraceSkupin.Cesta`), jinak je to jediná společná zástupná `zastupna.png`. Žádná skupina nemá vlastní obrázek (negativní zjištění: 35 skupin v M0–M6, všechny ukazují totéž zástupné PNG; M7–M9 parametry nemají).
- Nic v ilustraci nezávisí na hodnotách parametrů (statické PNG, bez kresby v C#).
- Skupiny: M0 3, M1 5, M2 5, M3 3, M4 5, M5 6, M6 8 (celkem 35, 202 parametrů).

### Rozhodnutí (návrh)
- **Referenční výřez** = malá mřížka (64×64 buněk po 32 m, tj. ~2 km), kterou generuje čistá C# logika (`Willage.Gen.Api/Ilustrace`) deterministicky z pevného základního terénu; skupina na ni použije svůj efekt a ukáže se **vlevo „výchozí“, vpravo „aktuální“** hodnoty parametrů → když uživatel posune slider, pravý výřez se živě přepočítá (interaktivní). Pokud jsou hodnoty výchozí, oba výřezy jsou stejné.
- Mapování skupina → recept výřezu je v datech (`KatalogVyrezu`, tabulka modul/skupina/recept/popisek), ne v okně. Skupina bez receptu zůstane na zástupném obrázku (nic se nevymýšlí).
- Barevně stejný tmavě zelený design jako zbytek knihovny; vlastní PNG podle cesty `ilustrace/<modul>/<skupina>.png` má přednost před výřezem (Jan může kdykoli nahradit).
- Výřezy jsou *schematické*: neběží v nich skutečné jádro generátoru (to je pro 64×64 pomalé a závislé na celé planetě), ale zjednodušený model téhož efektu (viz tabulka). Označeno jako orientační.
