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

## Gen-UI 9 – ilustrace skupin parametrů: statický obrázek + rozbalitelný živý pohled (NÁVRH ke schválení)
Zadání Jana (13:44–13:57): u skupin doprovodné referenční ilustrace jako na šablonách, zjednodušeně ukazují, co skupina upravuje; nemusí být interaktivní.
Postupné upřesnění: (1) malé referenční kusy mapy, (2) 6 atlasů od GPT, jedna ilustrace na skupinu podle `gen-ui-parametry.csv` (35 skupin M0–M6, M7–M9 skupiny nemají),
(3) **v základním zobrazení mají všechny skupiny statický obrázek, po kliku na obrázek / „Živý náhled“ se rozbalí živý zjednodušený pohled** (jen u vybraných skupin),
(4) pohled může být mapa, řez nebo izometrický blok, vždy **pevný referenční kus definovaný v kódu, nezávislý na generované mapě i na jádru** (generátor světa se nevolá).

### Co existovalo před (zjištění)
- `PanelSbalitelny`/`SkupinaParametru` měl vlevo `Ilustrace` (TextureRect) a vpravo popis; obrázek podle cesty `ilustrace/<modul>/<skupina>.png`, jinak jediná společná `zastupna.png`.
  **Negativní zjištění:** žádná ze 35 skupin neměla vlastní obrázek, nic nezáviselo na hodnotách parametrů, mapování skupina → obrázek existovalo jen jako konvence cesty (nikde v datech).

### Rozhodnutí
- **Dvě vrstvy v jedné komponentě** (`PanelSbalitelny`, kontejner `Uvod`): statický obrázek 16:9 (vždy) + štítek „dočasný obrázek (návrh)“ + u vybraných skupin tlačítko „▸ Živý náhled (mapa / řez / izo blok)“.
  Rozbalení: klik na obrázek nebo tlačítko; výchozí stav sbalený. Živý pohled = komponenta `ReferencniVyrez`: vlevo **výchozí** hodnoty parametrů, vpravo **aktuální** (přepočítá se při změně parametru skupiny, jen když je rozbalený).
- **Mapování v datech:** `godot-prototyp/nastroje/ilustrace/ilustrace-skupin.csv` (modul;skupina;obrazek;zdroj_obrazku;stav_obrazku;zive_recept;pohled;popisek_zive;rezerva_recept) – okno ji jen čte (`KatalogIlustraci`, `KatalogIlustraciUi`). Přidání živého pohledu = vyplnit `zive_recept`, nový obrázek = přepsat PNG a nastavit `stav_obrazku`.
- **Obrázky = dočasné placeholdery:** ořezy z Janových atlasů (`navrhy/atlas-ilustraci/atlas-1..6.png`) offline nástrojem `tools-offline/orez_atlasu.py` (Pillow, 16:9, 320×180, bez textu); sloupec `zdroj_obrazku` říká, odkud. Řada skupin sdílí podobný obrázek (atlas nemá 35 různých motivů) – finální obrázky se udělají po modulech později (Gemini); soubor stačí přepsat.
- **Živý pohled je pevný referenční kus** (nezávislý na jádru): `Willage.Gen.Api/Ilustrace` – deterministický šum (`ReferencniTeren`), výřez `Vyrez` (výška / třída / pole Q), recept na skupinu (`RecepryTvar/Eroze/Klima/Voda/Horniny/Oblasti`), vykreslení do RGBA (`VyrezRender.Rgba`, izometrický blok `VyrezRender.Izo`). Parametry se čtou jen ze skupiny (`HodnotyVyrezu`: číslo, logická hodnota, pole, tabulka rozvinutá do klíčů s tečkou).
- **Zapnuto 7 skupin** (výběr z příkladů Jana): M0 Rozměry (mapa), M2 Moře (izo), M2 Šev torusu (izo), M3 Vrstvy a mince E82 (řez), M4 Koryto (řez), M5 Pásma planet (mapa), M6 Regionální hladina (řez). Dalších 15 receptů je hotových a v rezervě (zapnutí = jeden řádek v CSV): Mapa klimatu, Biomy M1, Mapa hornin, Masiv E87, Sopky, Kontinenty, Ostrovy, Pánve, Odtok a srážky, Stream power, Toky, Teplota, Vítr a vlhkost, Oázy, Biomy M5.
- Model je **schematický** (zjednodušený model účinku, ne výpočet jádra) – označeno v tooltipu a popisku („pevný referenční kus“).

### Tabulka 35 skupin (statický obrázek vždy; živý pohled u 7)
| # | Modul | Skupina | Obrázek (vždy) | Zdroj obrázku | Živý pohled | Rezerva (recept hotový, vypnutý) |
|---|---|---|---|---|---|---|
| 1 | M0 | Planeta | `m0/planeta.png` | atlas-4:0:0 | – | – |
| 2 | M0 | Rozměry | `m0/rozmery.png` | atlas-4:0:1 | **mapa** – rozmery | – |
| 3 | M0 | Přepínače | `m0/prepinace.png` | atlas-4:0:3 | – | – |
| 4 | M1 | Mapa klimatu | `m1/mapa-klimatu.png` | atlas-4:5:0 | – | klima-oblasti |
| 5 | M1 | Biomy | `m1/biomy.png` | atlas-4:5:3 | – | biom-oblasti |
| 6 | M1 | Mapa hornin | `m1/mapa-hornin.png` | atlas-4:1:3 | – | horniny-oblasti |
| 7 | M1 | Masiv E87 | `m1/masiv-e87.png` | atlas-4:1:0 | – | masiv |
| 8 | M1 | Sopky | `m1/sopky.png` | atlas-4:1:1 | – | sopky |
| 9 | M2 | Kontinenty | `m2/kontinenty.png` | atlas-4:1:2 | – | kontinenty |
| 10 | M2 | Moře | `m2/more.png` | atlas-4:2:0 | **izo** – more | – |
| 11 | M2 | Šev torusu | `m2/sev-torusu.png` | atlas-4:0:0 | **izo** – sev | – |
| 12 | M2 | Ostrovy a start | `m2/ostrovy-a-start.png` | atlas-4:2:2 | – | ostrovy |
| 13 | M2 | Pánve | `m2/panve.png` | atlas-4:2:3 | – | panve |
| 14 | M3 | Vrstvy a mince E82 | `m3/vrstvy-a-mince-e82.png` | atlas-4:3:0 | **rez** – vrstvy | – |
| 15 | M3 | Útvary a šum hornin | `m3/utvary-a-sum-hornin.png` | atlas-4:3:1 | – | – |
| 16 | M3 | Nitro sopky | `m3/nitro-sopky.png` | atlas-4:3:2 | – | – |
| 17 | M4 | Planeta a mřížka | `m4/planeta-a-mrizka.png` | atlas-4:0:2 | – | – |
| 18 | M4 | Odtok a srážky | `m4/odtok-a-srazky.png` | atlas-4:5:1 | – | odtok |
| 19 | M4 | Stream power | `m4/stream-power.png` | atlas-4:4:0 | – | eroze |
| 20 | M4 | Toky a vodníci | `m4/toky-a-vodnici.png` | atlas-4:4:2 | – | toky |
| 21 | M4 | Koryto | `m4/koryto.png` | atlas-6:river | **rez** – koryto | – |
| 22 | M5 | Zeměpis a teplota | `m5/zemepis-a-teplota.png` | atlas-4:5:2 | – | teplota |
| 23 | M5 | Vítr a vlhkost | `m5/vitr-a-vlhkost.png` | atlas-4:5:1 | – | srazky |
| 24 | M5 | Oázy | `m5/oazy.png` | atlas-4:5:3 | – | oazy |
| 25 | M5 | Odtok a prameny | `m5/odtok-a-prameny.png` | atlas-4:6:2 | – | – |
| 26 | M5 | Biomy | `m5/biomy.png` | atlas-4:5:3 | – | biomy |
| 27 | M5 | Pásma planet | `m5/pasma-planet.png` | atlas-4:5:0 | **mapa** – pasma | – |
| 28 | M6 | Dobití hladiny 7c | `m6/dobiti-hladiny-7c.png` | atlas-4:6:3 | – | – |
| 29 | M6 | Obecné | `m6/obecne.png` | atlas-4:0:3 | – | – |
| 30 | M6 | Regionální hladina | `m6/regionalni-hladina.png` | atlas-4:6:3 | **rez** – regionalni | – |
| 31 | M6 | Profil a artéská voda | `m6/profil-a-arteska-voda.png` | atlas-4:6:1 | – | – |
| 32 | M6 | Prameny | `m6/prameny.png` | atlas-4:6:2 | – | – |
| 33 | M6 | Průsak | `m6/prusak.png` | atlas-4:6:0 | – | – |
| 34 | M6 | Pobřežní pás | `m6/pobrezni-pas.png` | atlas-4:2:1 | – | – |
| 35 | M6 | Koeficient průsaku | `m6/koeficient-prusaku.png` | atlas-4:3:3 | – | – |

### Co jsem zkoušel a nevyšlo / omezení (negativní)
- Ořezy z atlasů mají pevné souřadnice (ladil jsem je ručně podle atlasu 4 a 6); atlas 4 nemá motivy pro všechny skupiny, proto se obrázky opakují (např. M0 Planeta a M2 Šev torusu = torus, M5 Biomy / Oázy / M1 Biomy = jeden motiv) a vždy je to jen „nejbližší“ motiv.
- Atlasy 1–3 a 5 mají popisky přímo v dlaždicích; použité ořezy jsou jen z částí bez textu.
- První verze (jen živé výřezy místo obrázku) byla nahrazena zadáním z 13:55; recepty zůstaly.
- Izometrický blok je jednoduchý (sloupce po 2 px), na hranách je jemné šrafování; pro návrh stačí.
- Pásma planet čtou jen typ „mírné“ (tabulka Planety, výchozí), ostatní typy planet nejsou v pohledu; Regionální hladina nepoužívá `HladinaPrechodM`, `HladinaPodlahaM`.
- „Uložit sadu…“, rádio/checkbox a další TODO z Gen-UI 8 platí dál.

### TODO
- Finální obrázky po modulech (Gemini), pak `stav_obrazku` → `hotovo`, odstranit štítek placeholderu.
- Rozhodnutí Jana, které z 15 receptů v rezervě zapnout; případně živý pohled otáčet / přepínat před-po jako posuvník.

### Ověření (Gen-UI 9)
C# sada 837 OK / 0 chyb (782 dosavadních + 55 nových: výřezy, tabulka ilustrací, recepty). Godot: GeneratorSvetaTest 52, NahledyTest 23, NahledyM4M6Test 23, JadroTest 12, GalerieUiTest 8 (nově galerie ilustrací),
SablonaSnimkyTest 88 (nově: 35 obrázků + štítky, sbalený/rozbalený živý pohled u 7 skupin, živá změna hladiny moře) – vše 0 chyb.
Snímky: `gen-ui/9-ilustrace/galerie/galerie-ilustraci.png`, `moduly/modul-M0..M9.png`, `moduly/skupiny/<modul>-<skupina>-sbaleno|rozbaleno.png`.

## Gen-UI 10 – samostatná scéna pro každý blok (skupinu) parametrů (rozpracováno, M0 jako první)
Nový směr Jana (2026-11-29 22:20–22:27): projdeme postupně bloky parametrů, každý dostane **samostatnou scénu** (vlastní `.tscn` + krátký C# skript, ve sdílené knihovně UI, tmavě zelený styl).
Scény nejsou vázané na generovaný svět – jen vizuální reprezentace a interaktivita pro nastavování; ne všechny bloky mají interaktivitu. Používá se, co vzniklo v gen-ui-9 (`ReferencniVyrez`, recepty, CSV).
Hned udělaný je jen **M0** (dohodnuto s Janem); M1–M6 jsou jen návrh popisů v datech.

### Záměr (před stavbou)
1. **Planeta**: statický obrázek toru + popis (a řádky Seed, Klima).
2. **Rozměry**: interaktivní pevný referenční torus natažený podle rozměru planety X/Y, mřížka bloků podle `BlokM` (počet bloků), výška sloupce; nezávislé na generátoru.
3. **Přepínače**: bez obrázku; každý přepínač = srozumitelný název + popis + přepínač + interní název malým písmem (texty schválil Jan). Klima (typ planety) není přepínač: tlačítka s popisem.
4. **Popisy všude**: karta bloku = krátký popis bloku, každý parametr = název + jednovětný popis + interní název; **v datech** (`godot-prototyp/nastroje/popisy/popisy.csv`), ne v kódu. M0 hotové; M1–M6 návrh z kódu (`k-overeni`, kde význam v kódu nedoložím).
5. Mapování skupina → vlastní scéna v datech (`ilustrace-skupin.csv`, sloupec `scena`).

### Rozhodnutí a zjištění (M0)
- **Scéna bloku = odvozená scéna `SkupinaParametru.tscn`** (dědičnost scén) + krátký skript `: SkupinaParametru`. Přiřazení skupina → scéna je **v datech**: nový 10. sloupec `scena` v `nastroje/ilustrace/ilustrace-skupin.csv` (prázdný = obecná scéna skupiny). `KonfiguratorModulu` jen vezme cestu z katalogu a instancuje; nic nemá zadrátované podle názvu skupiny. Hotové scény: `nastroje/ui/bloky/{BlokPlaneta,BlokRozmery,BlokPrepinace}.tscn`, skripty `scripts/cs/Ui/Bloky/*.cs`.
- **Popisy jsou v datech**: `godot-prototyp/nastroje/popisy/popisy.csv` (typ skupina / parametr / volba; klíč = plné id parametru; stav `schvaleno` / `navrh` / `k-overeni`; zdroj). Čte je čistá `TabulkaPopisu` (Willage.Gen.Api, testovaná), do UI je dodá `PopisyUi`. Schéma popisy nemá (`Napoveda` je prázdná), proto vlastní tabulka vedle `gen-ui-parametry.csv`.
- **Řádek parametru** (`EditorParametru`) ukazuje název, jednovětný popis a malým písmem interní název (u neschváleného textu i štítek „návrh popisu“ / „k ověření“). Dvojice Min/Max mají oba popisy v řádku Rozsah. Výčet s popisy možností (Klima) jsou tlačítka s popisem u každé možnosti.
- **Torus v Rozměrech**: pevný referenční torus (R : r = X : Y, r ≤ 0,85 R, aby se trubice nezlomila), natahuje ho posuvník / pole planeta X a Y (jen náhled, do parametrů se nezapisuje – `PlanetaXM/YM` jsou v M2 a M4, ne v M0). Mřížka bloků po `BlokM` (zhuštěná na nejvýš 64 čar na osu a to je v textu napsané), žlutě počítaný svět (`SvetMaxM`), červeně `StartBlok`, malý blok se sloupcem (`SloupecM`). Geometrie je čistá (`TorusSchema`), `TorusKresba` ji jen kreslí.
- **Přepínače**: bez obrázku (`BezUvodu`), každý přepínač je karta; schování řádku hledáním schová i kartu a obrázek se po hledání nevrací.
- **Záměr „žádný obrázek“ u Přepínačů** vs. test z Gen-UI 9 „každá skupina má statický obrázek“: tabulka ilustrací obrázek u Přepínačů dál obsahuje (35 souborů), scéna ho jen nezobrazuje.

### Negativní / překvapivá zjištění
- **Chyba v receptu Koryto z Gen-UI 9** (zjištěno při ověřování významu parametrů v kódu): recept počítal šířku jako A·Q^C a hloubku jako 0,3·šířka. Skutečné vzorce (`ErozeSvetaFn`) jsou šířka = max(MinŠířka, A·√Q) a hloubka = min(MaxHloubka, C·Q^0,4). Opraveno v receptu i v ukázce (přidáno `KorytoC`).
- **Rozměry už nejsou živý výřez**: starý recept `rozmery` je v rezervě (nahrazen torusem), proto v tabulce ilustrací ubyl jeden živý pohled (7 → 6) a SablonaSnimkyTest má 86 místo 88 kontrol.
- Většina parametrů M1–M3 nemá v kódu komentář o významu, takže jejich popis je jen odvozený z názvu a je označený `k-overeni`; nic jsem si nevymýšlel nad rámec názvu a skupiny. Hledání parametrů (HledaniParametru) zatím prohledává jen názvy ze schématu, ne nové české názvy z tabulky popisů.
- Neověřeno: vzhled v Godot editoru (jen Xvfb snímky), popisy M1–M6 jsou návrh a Jan je schvaluje po blocích.

### Popisy v datech (stav)
| | schváleno | návrh | k ověření |
|---|---|---|---|
| M0 parametry (10) | 4 (přepínače) | 6 | 0 |
| M0 skupiny (3) + volby klimatu (5) | 0 | 8 | 0 |
| M1–M6 parametry (192) | 0 | 83 | **109** |
| M1–M6 skupiny (32) | 0 | 22 | **10** |
Po modulech (parametry návrh / k ověření): M1 3 / 39, M2 16 / 22, M3 2 / 14, M4 20 / 0, M5 12 / 17, M6 30 / 17.

### Výsledky testů (2026-11-29)
- C# `Willage.Gen.Testy` celé: **OK 864, chyb 0** (nové: popisy v datech, sloupec `scena`, `TorusSchema`; 117 kontrol sekce `--jen=GENUI`).
- Godot headless / Xvfb: GeneratorSvetaTest 52, NahledyTest 23, NahledyM4M6Test 23, JadroTest 12, GalerieUiTest 8, SablonaSnimkyTest 86 (dřív 88, viz výše), **BlokyM0Test 27** – vše 0 chyb.
- Snímky: `docs/sjednoceni/reporty/gen-ui/10-sceny/` – `m0-cely.png`, `m0-planeta.png`, `m0-rozmery.png`, `m0-prepinace-blok.png`, `m0-prepinace.png`, `m0-rozmery-31360x15616.png`, `m0-rozmery-62720x15616.png`, `m0-rozmery-12800x25600.png`, `m1-popisy.png`, `m4-popisy.png` (M1 a M4 jen ukázka popisů bez vlastní scény).

### Návrh bloku M1 (k diskusi s Janem)
- **Mapa klimatu (5)**: interaktivní – mapa oblastí klimatu (recept `klima-oblasti` už je) řízená rozteč / přechod / síla; `KlimaKHorniny` a `KlimaKVoda` (zamčené, 1.0) jen popis.
- **Biomy (7)**: interaktivní – mapa oblastí biomů (`biom-oblasti`) + **tabulka biomů** (5 biomů × posun, převýšení, vlna, drsnost, strop sklonu, hřeben) s malým profilem každého biomu; tabulka potřebuje nový komponent (dnes je to JSON v textovém poli). Podíly biomů jako jeden pětihodnotový řádek se sloupcovým náhledem.
- **Mapa hornin (4)**: interaktivní jen částečně – mapa oblastí hornin (`horniny-oblasti`); tabulka hornin podle biomů je jen seznam (názvy hornin z katalogu), proto kandidát na „jen obrázek + popis + seznam“.
- **Masiv E87 (12)**: interaktivní řez pevného masivu (recept `masiv`): zdvih, vlnění, detail, podhůří.
- **Sopky (14)**: dva pohledy – izometrická sopka (výška, sklon, kráter) a mapa rozmístění (počet, rozteč, odstup od okraje a od startu); zbytek jen popis.
- Před stavbou je potřeba od Jana schválit popisy M1 (3 návrh / 39 k ověření), hlavně významy parametrů Masivu E87 a Sopek.

### Gen-UI 10 – změna 23:09: Rozměry jako rozvinutá plocha (místo 3D toru)
Jan: „Mapa se jako torus chová, ale zobrazovat se bude jako rozvinutá plocha.“ Tím se **nahrazuje** 3D torus v bloku Rozměry popsaný výše (sekce Rozhodnutí a zjištění); statický obrázek bloku Planeta zůstává torus.
- `BlokRozmery` kreslí obdélník v poměru X : Y (vložený na střed plochy náhledu) s mřížkou bloků po `BlokM`, žlutě `SvetMaxM` (od levého horního rohu), červeně `StartBlok`, malým blokem se sloupcem a popisky „X: 245 bloků (31 360 m)“ / „Y: 122 bloků“.
- **Navazování okrajů**: na levém a pravém okraji jsou ve stejné výšce, na horním a dolním ve stejném místě tyrkysové šipky směřující ven (3 značky na hranu, 12 celkem) a nápis „okraje navazují (torus)“; souhrn pod plochou to říká i textem („levý ↔ pravý a horní ↔ dolní okraj na sebe navazují“).
- Čistá logika `PlochaSchema` (Willage.Gen.Api, nahradila `TorusSchema`): vložení obdélníku, polohy čar mřížky (zhuštěné na nejvýš 64 čar na osu), podíl světa, zlomek začátečního bloku, značky okrajů, souhrnné texty. Godot: `PlochaKresba` (kresba), `PlochaRozmeryView` (posuvníky / pole X, Y a texty), scéna `nastroje/ui/PlochaRozmeryView.tscn`, uzel `Plocha` v `BlokRozmery.tscn`. Texty v `popisy.csv` (popis skupiny Rozměry) upraveny na „rozvinutou plochu“.
- **`PlanetaXM/YM` v M0 nerozhoduji**: náhled X × Y je dál jen lokální (výchozí 31 360 × 15 616 m), přesun parametrů do M0 čeká na Jana.
- Zjištění: při dlouhé ose X (62 720 m) je plocha široká jako celý náhled, takže se s větším X zmenšuje její výška (ne šířka); mřížka se zhušťuje (8 × 2 bloků na čáru), v textu je to napsané.
- Testy: C# celé **OK 863, chyb 0** (sekce GENUI 116); Godot GeneratorSvetaTest 52, NahledyTest 23, NahledyM4M6Test 23, JadroTest 12, GalerieUiTest 8, SablonaSnimkyTest 86, BlokyM0Test 27 – 0 chyb. Snímky v `docs/sjednoceni/reporty/gen-ui/10-sceny/` přegenerované: `m0-rozmery-31360x15616.png`, `m0-rozmery-62720x15616.png` (+ `m0-rozmery-12800x25600.png`, `m0-rozmery.png`, `m0-cely.png`, `m0-planeta.png`, `m0-prepinace*.png`, `m1-popisy.png`, `m4-popisy.png`).

### Gen-UI 10 – M1: ověřené popisy a návrh scén (jen návrh, nic se nestaví)

Zdroj pravdy: `godot-prototyp/nastroje/popisy/popisy.csv` (M1 = 5 karet bloků + 42 parametrů; **36 parametrů `navrh` = ověřeno v kódu, 6 `k-overeni`**; sloupec `zdroj` říká, kde v kódu je to ověřeno). Výchozí hodnoty ověřeny proti `Willage.Gen/Svet/ParametrySveta.cs`. Jan zadal „obětujeme vizuální prezentaci za efektivní zobrazení“: scény bloků jsou jednoduchá funkční schémata (2D řezy, grafy funkcí, mapy), ne hezká grafika. Scény mají volat **skutečné třídy z `Willage.Gen`** (`MapaBiomu`, `Relief`, `Masiv`, `Sopky.Kuzel`, `SvetFn.Smin`), ne vlastní aproximace.

**Zjištění**
- `MasivM0`/`MasivM1` nejsou moduly ani čísla bloků: jsou to meze `smoothstep(M0, M1, váha biomu hornatina)`; 0 = masiv se nezačne, 1 = plný masiv.
- Nepoužívá se (6, všechny `k-overeni`): `KlimaMapaRoztecM`, `KlimaMapaPrechodM`, `KlimaMapaSila` (mapa klimatu není v C# přenesená, v GDScriptu běží jen pro klima ze seedu, které není v nabídce), `KlimaKVoda` (preset ji jen uloží), `MasivPodilDetail` (čte se nikde, ani v GDScriptu), `BiomVelkeOblasti` (zapnutí = `NotSupportedException`).
- `KlimaKHorniny` je ověřený, ale všechny dnešní presety mají 1, takže zatím nic nemění. `Podil` (podíly biomů) vždy přepíše preset typu planety, ruční změna je bez účinku.
- Recepty M1 z gen-ui-9 (Mapa klimatu, Biomy, Mapa hornin, Masiv, Sopky) byly **vlastní aproximace, ne kód světa**; pro scény M1 je nahradí volání skutečných tříd. `SopkaRezervaM` navíc **není** jediná rezerva: výška sopky je omezená `stropPovrchu − h0 − (2·amplituda sopečného biomu + 0,5)`.

**Profil sopky (`Sopky.Kuzel`, `SvetFn.Smin`)**
- Poloměry: `rz = hef / tan(SopkaSklonDeg)`, `rc = KraterRPodil · rz`, `R = rz + rc`; `hef = min(lerp(VyskaMin, VyskaMax, t), stropPovrchu − h0 − rezerva)`.
- Mimo kužel `r ≥ R`: 0. Svah `rc ≤ r < R`: `h(r) = hef · ((R − r) / (R − rc))^γ`. Kráter `r < rc`: `h(r) = hef − D · (1 − (r/rc)²)`.
- Omezení: `γ = min(SopkaGamma, (0,95·tan(SopkaStropDeg) − tanRel) / tan(SopkaSklonDeg))`, `D = min(KraterHloubkaPodil · hef, 0,5 · rc · (0,95·tan(SopkaStropDeg) − tanRel))`, `tanRel` = strop sklonu sopečného biomu.
- Výsledná výška: `Smin(h0 + Σ kužel)`, `Smin(h) = min(h, c) − k·ln(1 + e^(−|h − c|/k))`, `c = SloupecM − SopkaRezervaM`, `k = StropPovrchuHladkostM`.

**Návrh scén (interaktivní = mění parametry, náhled se hýbe)**
1. *Mapa klimatu*: bez obrázku, jen popis a tři parametry šedě jako „nepoužívá se“; `KlimaKHorniny` = sloupcový graf 4 ukázkových vah hornin před/po `w^k` a normalizaci. Doporučení: skrýt/odstranit nepoužívané parametry po Janově schválení.
2. *Biomy*: 2D mapa oblastí z `MapaBiomu` na pevném seedu (barva = biom; hýbe `BiomRoztecM`, `BiomPrechodM`), pruh podílů (jen čtení, přepíše preset), 5×6 tabulka tvaru reliéfu + 1D řez reliéfem vybraného biomu se sklonovým stropem `RezervaSklonu · tan(strop)` (hýbe tabulka, `Oktav`, `RezervaSklonu`).
3. *Mapa hornin*: mapa oblastí z `MapaHornin` (`HorninyRoztecM`, `HorninyPrechodM`), sloupcový graf zastoupení hornin v jednom bodě s čárou 6 % a řezem na `Zastupcu` nejvýraznějších; `HorninyBiomu` jako seznam hornin podle názvů z `materialy_v1.csv`.
4. *Masiv E87*: graf `smoothstep(M0, M1, w)` (hýbe MasivM0/M1), 1D řez přechodem nížina→hornatina se zdvihem, amplitudou, frekvencí, sklonovým stropem (`MasivPodilStropu`) a podhůřím (`PodhuriM`, `PodhuriVlnaM`), zvětšená výseč s jemnými nerovnostmi (`P87DetailM`, `P87Dfreq`, `DetailMaxM`). `MasivPodilDetail` šedě.
5. *Sopky*: **2D řez kuželem podle vzorce výše**: dvě křivky (VyskaMin a VyskaMax) s vyplněným rozsahem, sklon určuje šířku, `SopkaGamma` zakřivení, přímka stropu sklonu (`SopkaStropDeg`), kráter (`KraterRPodil`, `KraterHloubkaPodil`), vodorovná čára `SloupecM − SopkaRezervaM` a měkký strop podle `StropPovrchuHladkostM`. Rozmístění na mapě (Sopek, rozteč, tolerance, okraj, odstup od startu) jen volitelně, malá mapa podle `Sopky` nebo jen popis.

Testy po změně dat: C# **OK 863, chyb 0**; Godot BlokyM0Test 27, GeneratorSvetaTest 52 – 0 chyb.

### Gen-UI 10 – M1 Sopky: schválení a scéna BlokSopky (29. 11. 23:39)

Jan schválil popisy bloku Sopky („Souhrn“ 23:39): karta + 14 parametrů mají v `popisy.csv` stav `schvaleno` (ostatní M1 zůstává `navrh` / `k-overeni`; 6 nepoužívaných parametrů se zatím NESKRÝVÁ, čeká na Jana; přesun `PlanetaXM/YM` do M0 také čeká).

**Scéna** `nastroje/ui/bloky/BlokSopky.tscn` + `scripts/cs/Ui/Bloky/BlokSopky.cs` (odvozená od `SkupinaParametru`, ve sloupci `scena` v `ilustrace-skupin.csv`), v knihovně UI `SopkaRezView.tscn` + `SopkaRezKresba.cs` (kreslení) a v Api čistá logika `Ilustrace/SopkaRez.cs`.
- **Funkční řez, ne aproximace:** `SopkaRez` sestaví skutečnou třídu `Sopky` (konstruktor spočítá `hef`, `rz`, `rc`, `gamma`, kráter, strop sklonu i rezervu) na pevném referenčním místě (rovné okolí `NeutralM = SloupecM/2 = 64 m`, výchozí tabulka biomů, seed 49, bez presetu typu planety) a výšku čte z `Sopky.Kuzel`. Měkký strop je `SvetFn.Smin`, který jsem **zveřejnil jako `public static Smin(h, c, k)`** (instanční verze ho volá; chování světa se nemění, C# testy světa beze změny).
- **Co řez kreslí (osy v metrech, mřížka):** křivka min a max výšky s vyplněným rozsahem, kráter (závorka ⌀ a hloubka v souhrnu), přerušované přímky stropu sklonu z úpatí kužele (`tan(SopkaStropDeg)`), vodorovné čáry: okraj sloupce, strop povrchu `SloupecM − SopkaRezervaM` a nejvyšší možný vrchol (strop − rezerva sopečného reliéfu), výsledný povrch po měkkém stropu.
- **Živě ho hýbe 9 tvarových parametrů:** `SopkaVyskaMinM`, `SopkaVyskaMaxM`, `SopkaSklonDeg`, `SopkaGamma`, `SopkaStropDeg`, `KraterRPodil`, `KraterHloubkaPodil`, `SopkaRezervaM`, `StropPovrchuHladkostM`. `Sopek`, `SopkyRoztecM`, `SopkyRoztecTol`, `SopkyOkrajM`, `SopkaOdOkrajeStartuM` řez nemění (jen popis rozmístění, test to hlídá).
- **Zjištění z řezu (skutečné chování kódu, ne chyba scény):**
  - Výchozí `SopkaGamma` 1,5 je už **omezená** stropem sklonu na ≤ 1,6; gamma 3 se při stropu 35 ° projeví jen jako 1,6 (souhrn říká „zadáno 3, omezil to strop sklonu“). Skutečné gamma 3 je vidět až při stropu ~60 ° (snímek `gamma3-strop60`).
  - Hloubka kráteru je při výchozích hodnotách omezená sklonem stěn kráteru (3,8 m, ne 25 % z 40 m = 10 m).
  - Výška sopky je omezená i rezervou sopečného reliéfu (`2·amplituda + 0,5` = 6,5 m), takže nejvyšší vrchol je 116,5 m a měkký strop 123 m se kužele při výchozích hodnotách prakticky nedotkne; `StropPovrchuHladkostM` (v editoru nejvýš 10 m) čáru povrchu ohne jen málo (~1 m u vrcholu).
  - Editor dovoluje hodnoty, které by kód zboří (např. `SopkaStropDeg` pod 10 °, rezerva 120 m): řez je ošetří (`SopkaRez.Ocisti`, sopka, která se nevejde, se nekreslí, souhrn to řekne).
- Řez na pevném referenčním místě záměrně ignoruje preset typu planety (ten násobí tabulku biomů, tedy strop sklonu reliéfu); to je v poznámce pod řezem.

Testy: C# **OK 875, chyb 0** (nová sada „referenční 2D řez sopkou“ ověřuje všech 241 vzorků proti vzorci profilu, `Smin`, omezení stropem, gammu, kráter); Godot nový `BlokySopkyTest` 18 kontrol; ostatní sady viz zpráva. Snímky: `docs/sjednoceni/reporty/gen-ui/10-sceny/m1-sopky-vychozi.png`, `m1-sopky-gamma3.png`, `m1-sopky-krater04.png`, doplňkově `m1-sopky-gamma3-strop60.png`.

### Gen-UI 10 – M1 (Masiv, Biomy, Mapa hornin, Mapa klimatu) a M6 (voda): funkční scény nad skutečným kódem (30. 11.)

**Zadání (Jan 00:21):** všude, kde se konfiguruje, funkční scéna jako BlokSopky: skutečné třídy generátoru na pevném referenčním místě, nezávislém na světě; parametry hýbou schématem živě, kde to dává smysl, jinak jen popis; nepoužívané parametry zešedlé „kód nepoužívá“ (skrytí rozhodne Jan); kde kód mlčky omezí hodnotu, „zadáno X, platí Y“. Pořadí: M1, M6 (důraz zvodnění), pak M2–M5 (zatím nehotové).

**Architektura (společná, malá):** čisté C# třídy schémat v `Willage.Gen.Api/Ilustrace` (`SchemataM1`, `SchemataM6`, rejstřík `SchemaRejstrik`, výsledek `SchemaVysledek` = panely Xy/sloupce/rastr + souhrn + upozornění) volají SKUTEČNÉ třídy (Masiv, Relief, MapaBiomu, MapaHornin, SvetFn, VrstvySloupce, PodzemniVodaFn, RegionalniHladina, Doplnovani, ProfilSloupce, Prameny, VykonPramene, PobrezniPas, PrusakDutina, PrusakKoeficient, NapajeniVody). Godot je kreslí obecně (`SchemaView`, `SchemaPanelKresba`), blok je `BlokSchema` + vlastní `.tscn` (`Blok*.tscn`, sloupec `scena`). Přepočet se omezuje na ~120 ms; těžké případy se hlídají (pramenů > 60 000 kandidátů = „nepočítá“). Čáry s NaN se v kresliči přerušují (7c, tlaková výška).

**Behavior-preserving refaktor** (jen zpřístupnění, bez změny výsledků, C# sady beze změny): `SvetFn.VyskaBezSopek` statická, `VrstvySloupce.ZostriVahy`, `NapajeniVody.ZdrojDobiti`, `Relief.Freq`.

**Zjištění o skutečném chování (M1):**
- Délky vln se při velké amplitudě NATAHUJÍ (frekvence se až 3× sníží), nejsou omezeny: `P87AmpM` 60 m → „zadáno 125 m, platí …“; i výchozí pahorkatina má zadáno 140 m, platí 172 m. Souhrn to ukazuje.
- `Podil`, `KlimaKHorniny`, `KlimaKVoda`, `PlanetaXM/YM`, `SvetMaxM`, `BlokM`, `SloupecM` jsou v editoru jen ke čtení (`JenCteni`); presety přepisují `Podil`, `KlimaKHorniny`, `KlimaKVoda`, tabulku biomů, `P87AmpM`, `MasivZdvihM`, `PodhuriM` – referenční schémata presety záměrně ignorují (poznámka v bloku).
- Nepoužívané (zešedlé): `MasivPodilDetail`, `KlimaMapaRoztecM`, `KlimaMapaPrechodM`, `KlimaMapaSila`, `KlimaKVoda` (nastavují ho presety, kód ho nečte). `BiomVelkeOblasti = ano` shodí generátor (`NotSupportedException`); schéma to zobrazí jako upozornění a kreslí dál.
- Hornina id 53 (hnědé uhlí / lignit) je v seznamech hornin, ale chybí v katalogu materiálů – kód ji bere jako těsnění.

**Referenční krajina pro vodu** (`ReferencniGeologie : IGeologie`, ručně popsaná, ne generovaný svět; řez y = 0, x 0–820 m): moře vlevo (hladina 60 m, břeh x = 100, pláž ze štěrku, strmý břeh +14 m na 50 m), hřbet x = 450 (104 m), údolí x ≈ 620 s roklí (eroze 5 m), drsný reliéf (sinusy), vrstvy zula/pískovec/jíl/slepenec skloněné ze hřbetu do údolí 0,2 m/m, sopečná zátka x 530–560 (nitro), jílová čočka v hloubce 3,5–4,5 m (x 640–720), vápencová čepice x 700–780. Obsahuje všechny druhy: vývěr, kontakt, kras, zavěšenou a sevřenou vodu.

**Jak zvodnění ve skutečnosti funguje (z kódu, ověřeno schématy):**
1. *Regionální hladina* (`RegionalniHladina`): vážený průměr povrchu v uzlech mřížky (8 m) v okně poloměru 48 m, minus `HloubkaD0M` (1,5 m), plus `β·(průměr − povrch)`. U moře lineární/plynulý přechod `HladinaPrechodM` k hladině moře, mořské uzly vstupují hladinou moře (`HladinaBezMorskychUzlu`), podlaha. Není to proudění: žádný sklon, propustnost ani doplňování – hladina je tlumená kopie terénu. V referenčním řezu leží hladina průměrně 2 m pod povrchem, nejhlouběji 8 m, i na hřbetu je mělko; v ~8 úsecích je nad povrchem (vývěrová zóna).
2. *Hladina sleduje erozi*: hladina se počítá z povrchu před erozí a o hrubou erozi se sníží, takže rokle hladinu odkryje (75,52 vs 75,69 m v ose rokle).
3. *Profil sloupce* (`ProfilSloupce`): z vrstev a propustnosti (ostrý práh K ≥ 6,3·10⁻⁸ m/s nebo rozpustný; spraš/pískovec K = 10⁻⁷ se chová jako štěrk 10⁻⁴) dělí sloupec na volnou nasycenou vodu, zavěšenou vodu (film 0,5 m nad těsněním ležícím nad hladinou – konstanta) a sevřenou (tlakovou) vrstvu pod těsněním. `SopkaNepropustna` dělá ze sopečné zátky těsnění.
4. *Artéská voda* (`Doplnovani`): sevřená vrstva má tlakovou výšku = nejvyšší výchoz STEJNÉ HORNINY (podle id materiálu, ne podle vrstvy) na mřížce 8 m v okruhu 192 m. V referenčním řezu přetéká nad povrch x = 480–528 a 560–664 m; kde v okruhu žádný výchoz není (x ≥ 668), kód tlak nezná a vrstvu bere jako běžnou.
5. *Prameny* (`Prameny`, `VykonPramene`): kandidáti v buňkách 24 m (krok 2 m), buňka dá pramen s pravděpodobností 0,6, jen v zóně vývěru; druh určí povrch (sníh > kontakt [sklon ≥ 0,5] > kras > vývěr); rozestup 8 m; `Q*` určují jen jmenovitý výkon, skutečný výkon omezuje kapacita okolních buněk. V ref. výřezu 22 pramenů (vývěr 14, kras 7, kontakt 1). Seed vody se v kódu uplatní JEN u pramenů.
6. *Dobití 7c* (`NapajeniVody`, modul M5): dobití e = max ze tří zdrojů (smoothstep odtoku w klimatu 0,05→0,3; vzdálenost od pobřeží 100→400 m; koryta 48→160 m; vodníci/oázy 96→250 m); kde e = 0, hladina vůbec neexistuje, jinde je snížená o `HladinaSuchoM·(1 − e)`, nejvýš 30 m. Funguje jen se zapnutým klimatem.
7. *Průsak* (`PrusakDutina`, `PrusakKoeficient`): dnes jen plnění uzavřených dutin (hra/nástroj), regionální hladinu ani prameny neovlivňuje; kromě pobřežního pásu. Štěrk 50 % za 10 min, slepenec 17 h, pískovec 7 dní, jíl se za 13 dní téměř nezaplní.
8. *Pobřežní pás* (`PobrezniPas`): s `PrusakPobrezi = ano` je šířka dosah mořské vody v nejpropustnější vrstvě v okně pod povrchem za `PobrezHorizontDni`, spád z rozdílu hladin / `PobrezTlakDelkaM` v mezích Min–Max; jinak pevný `HladinaPrechodM`. `PobrezMaxM` je zároveň dosah hledání břehu.

**Co je slabé / chybí:**
- Hladina není hydrologie: žádné proudění, žádný sklon hladiny z propustnosti, žádné doplňování srážkami (kromě volitelného 7c); hladina přilne k terénu (mělká i na hřbetu).
- Ostrý práh propustnosti (pískovec = štěrk), tlak jen z výchozu stejné horniny (ne z vrstvy), zavěšená voda jen film 0,5 m, průsak se do hladiny nepromítá, tabulka koeficientu je jen JSON.
- Nehlídané vstupy: `KrokKandidatuM` > buňka (editor povolí max 10 m, takže jen při malé buňce), `MrizkaHladinyM`/`PolomerHladinyM` tak, že v okně nezbude uzel → hladina NaN („bez hladiny“); `PobrezPorovitost` nic nemění (žádný propustný materiál bez porozity); id 53 chybí v katalogu.
- 7c: kde není dobití, hladina neexistuje (přerušená čára) – netriviální chování pro uživatele.

**Negativní výsledky:** (1) první referenční krajina byla příliš hladká, prameny nevznikaly → přidán drsný reliéf; (2) původní pláž příliš pozvolná, přechod u moře se nepoznal → strmý břeh +14 m na 50 m; (3) kreslič rastru ztrácel texturu (bílá mapa pramenů), opraveno držením `ImageTexture`; (4) hodnoty `KrokKandidatuM` 40 a 100 m nelze v editoru zadat (strop 10); (5) 7c panel používá vymyšlený průběh vlhkosti w(x) – je to v textu.

**Testy:** C# plná sada **OK 931, chyb 0** (nové `TestySchemataM1`, `TestySchemataM6` ~60 kontrol); Godot: GeneratorSvetaTest 52, NahledyTest 23, NahledyM4M6Test 23, JadroTest 12, GalerieUiTest 8, SablonaSnimkyTest 86, BlokyM0Test 27, BlokySopkyTest 18, BlokyM1Test 18, nový BlokyM6Test 31 – vše 0 chyb. Snímky: `docs/sjednoceni/reporty/gen-ui/10-sceny/m1-*.png`, `m6-*.png`.

**Popisy:** M6 parametry, které jsou ověřené v kódu (hladina, profil, prameny kromě `QSnih`/`Tlakovy`, Seed, PobrezPorovitost), mají stav `navrh`; `schvaleno` jen to, co schválil Jan. Zbývá `k-overeni` u `QSnih`, `Tlakovy`, M5 dobití je `navrh`.

### Gen-UI 10 – M2 (Moře a kontinenty): PROP před implementací (30. 11.)

**Skutečný kód (přečteno):** `MaskaPevniny` (kontinenty = Voronoi buňky ze seedu, `m = tanh(e/(KontinentVelikost·2500)) + ClenitostSila·F`, ostrovy, šev, start, práh = kvantil masky na mřížce `MrizkaPrahuM`), `MoreSklon` (moře `Aplikuj`: pod k = 0,5 sníží povrch o `HloubkaMoreM + max(0, h − neutral)`, sklon `SklonKontinentu·max(0, D − D0)`, `D0 = max(SklonOdPobreziM, největší D ve startu)`), `Panve` (profil `−D(1 − (r/R)²)²`), `PeriodickySum`, `ParametryMore`.

**Návrh scén (M2 je planetární měřítko, 31 360 × 15 616 m, seed 49 jako M1; nezávisle na generovaném světě):**
1. *Kontinenty*: mapa pevniny planety z `MaskaPevniny.K` (+ středy kontinentů, ostrovy, start), distribuční funkce masky s prahem (ukazuje, jak kvantil dává `PodilMore`), řez maskou. Hýbou: `KontinentuMin/Max`, `KontinentVelikost`, `Clenitost*`, `SumVln`, `WarpVln`, `*Lambda*`, `WarpM`, `MrizkaPrahuM`.
2. *Moře*: řez pobřežím přes `MoreSklon.Aplikuj` (před/po, hladina moře), křivka sklonu s `D0` („zadáno `SklonOdPobreziM`, platí D0“), sloupce podílu moře zadáno / po odchylce / skutečné.
3. *Šev torusu*: řez maskou přes šev (s a bez parametrů švu) a mapa pásu švu se zvlněným okrajem.
4. *Ostrovy a start*: mapa planety s ostrovy, detail ostrova a startu, zvednutí startu, „zadáno N ostrovů, platí M“.
5. *Pánve*: mapa středů pánví, profil `Panve.Posun` přes střed, „zadáno N, platí M“.

**Rizika předem:** výpočet masky na celé planetě je dražší než M1/M6 (kvantil na mřížce, Dijkstra pro `MoreSklon`); změřit a případně zhrubit výchozí mřížku jen v náhledu. Vstupy, které kód nehlídá (`Math.Clamp` s `KontinentuMin > KontinentuMax`, `SumVln = 0` → NaN) ošetřit upozorněním. K Panve/Ostrovům/Středům přidáno jen čtení (`MaskaPevniny.Ostrovy`, `StredyKontinentu`, `StartX/Y`), výpočet se nemění.

### Gen-UI 10 – M2: výsledek (30. 11.)

**Co je hotovo:** 5 bloků (Kontinenty, Moře, Šev torusu, Ostrovy a start, Pánve) nad skutečnými třídami `MaskaPevniny`, `MoreSklon`, `Panve`, `PeriodickySum` (schémata `SchemataM2`, registr `SchemaRejstrik`). Do `MaskaPevniny` přibyly jen čtecí přístupy (`StredyKontinentu`, `Ostrovy`, `StartX/Y`), chování generátoru se nezměnilo.

**Zjištění v reálném kódu:**
1. `HladinaMoreM` povrch neupravuje; jen určuje, co je moře (`JeMore`) a je zdrojem pro vodu M5/M6. Pokud `neutrál − HloubkaMoreM ≥ HladinaMoreM`, moře nevznikne (varování ve schématu).
2. `D0` (začátek sklonu) je `max(SklonOdPobreziM, největší vzdálenost od moře ve startu)` – výchozí 0 → platí 607 m; „zadáno X, platí Y“.
3. `SevMekkySpad = 0` (výchozí) znamená, že `SevMekkyPasM` nic nemění; `SevZvlneniM = 0` vyřadí obě vlnové délky švu.
4. Horní mez vlnové délky zkreslení je `SumLambdaMaxM` (vlastní parametr není).
5. Podíl moře: zadáno 0,35 → po odchylce ze seedu 0,374 → na mapě 0,373 (seed posune o ±OdchylkaMoreProcBodu, kód omezí na 1–90 %).
6. Počet ostrovů: výchozí 4 z 5 (kód zkouší nejvýš 512 kandidátů); pánví při `PanviPocet` 12 nalezne méně → „zadáno N, platí M“. Pánve jsou zapnuté až `VseKrok06` (vlajka `Panve` je výchozí false).
7. Nehlídané vstupy (generátor shodí): `KontinentuMin > KontinentuMax`, `MrizkaPrahuM`/`MrizkaVzdalenostiM` ≤ 0 nebo příliš jemné. Schéma je odchytí a vypíše větu místo pádu; editor sám Min>Max nezabrání (rozsahy 1–8).
8. Výpočet masky na celé planetě je dražší než M1/M6 (Moře ≈ 640 ms v jednom vlákně) → přepočet je omezen na 120 ms a běží v hlavním vlákně.

**Nález v UI (opraveno):** blok schématu bral hodnoty jen z editorů svého bloku, ale M2 (a i M1/M6) sdílí parametry mezi bloky (maska ↔ moře ↔ šev ↔ ostrovy). `BlokSchema` nyní čte všechny editory modulu a sleduje jejich změny. Dopad na M1/M6: výstup je teď správně závislý i na parametrech z jiných bloků (dřív by ukazoval výchozí).

**Co je slabé:** náhledy jsou planetární (31 360 × 15 616 m, seed 49), ne generovaný svět; Moře je jen 1D řez rovným terénem, ne reliéfem; mřížka mapy 128×64 (grafický kompromis); ostrovy se losují ze seedu, takže drobná změna parametru může přesunout celé rozložení.

**Negativní výsledky:** (1) první předpoklad, že KontinentuMin 0 jde zadat, je chybný (editor min 1); (2) předpoklad, že Min>Max je jediný pád, byl chybný, proběhla sonda; (3) test jediného kontinentu původně selhával kvůli sdíleným editorům (viz nález).

**Testy:** C# `TestySchemataM2` (~40 kontrol, včetně přímého porovnání se skutečnými třídami a Throws), Godot `BlokyM2Test` 28 kontrol 0 chyb; snímky `10-sceny/m2-*.png`. Popisy M2: ověřené v kódu = `navrh`, nic `schvaleno`.

### Gen-UI 10 – M3 (Geologie): PROP před scénami (30. 11.)

**Skutečný kód (přečteno):** `MinceE82` (50/50 podle hashe bloku 128 m, hladký přechod `P82PrechodM` bilineárně v rohu), `VrstvySloupce` (zástupci pásem, `ZostriVahy`, oříznutí na 25 % výšky tvaru, `SlucTenke` pod 0,25 m, `MinceZvedni` zvedá vápenec k `zTvar − P82PodM` a vyklíní jíl), `SumHornin` (A10, tabulka sum_hornin_v1.csv), `HostiteleUtvaru` (A1), `TvorbaUtvaru`/`Utvary` (E84: mřížka a četnost útvarů pevné v kódu), `NitroSopky` a jeho analytická kopie `TvarSopky` (GEO2, to, co skutečně generuje sloupce). `GeologieCs.SloupecRezim` už má izolaci vrstev/útvarů (G-6).

**Návrh:** schémata nesestavují vlastní aproximaci, ale skutečný `GeologieCs` světa seed 49 na pevném místě (nejbližší šev bloků s různou mincí od středu světa při podílu 0,5, tedy místo se s parametry nehýbe) a čtou z něj skutečné sloupce. Referenční svět je bez moře a pánví (jinak místo leží pod mořem – první sonda ukázala výšku 39 m = dno moře). Bloky: *Vrstvy a mince E82* (řez přes šev, síla mince podél řezu, pásma zadáno × skutečně, vrstvy se mincí/bez), *Útvary a šum hornin* (mapa útvarů, řez žílou, řez dómem, šum hornin A10 zapnuto × původní), *Nitro sopky* (řez první sopkou).

**Rizika předem:** cena (konstrukce `GeologieCs` ≈ 0,3 s, sloupec ≈ 3 ms → drží se jedna instance pro stejné parametry), závislost na reliéfu (místo je ve skutečném světě, relief z M1 se v něm tedy projeví – je to správně, ale řez není „rovná krajina“), `NitroSopky.Mat` × skutečný sloupec se v ~3 % buněk liší (hranice pruhu, povrch pod kuželem).

### Gen-UI 10 – M3: výsledek (30. 11.)

**Hotovo:** 3 bloky (Vrstvy a mince E82, Útvary a šum hornin, Nitro sopky) nad skutečným `GeologieCs` (seed 49, pevné místo u středu světa, bez moře a pánví); řezy jsou skutečné sloupce (`SloupecRezim` JenVrstvy / Vse), mince `MinceE82.Sila`, vrstvy `GeoVrstvy.Hranice`, útvary `TvorbaUtvaru.UtvarBunky`, šum `SumHornin.MocnostN01`, nitro `NitroSopky`. Přibyly jen čtecí přístupy (`VrstvySloupce.PasmaIdx`/`VapenecId`) a `KontextSchemat.Data`/`Zna`.

**Zjištění v reálném kódu:**
1. `P82PrechodM` větší než blok (128 m): smoothstep nikdy nedosáhne 0/1, mince nedosáhne plné síly ani uprostřed bloku (ověřeno přímo na `MinceE82`). Záporný přechod = původní skok.
2. `P82Podil` je jen práh na hashi bloku: skutečný podíl bloků s vápencem na světě 4096 m je přibližný (0,49 při 0,5); 0 = nikde, 1 = všude. `P82Vapenec = ne` vypíná i `P82Podil`, `P82PodM` a `P82PrechodM`.
3. `P82PodM`: cíl vápence je výška tvaru − P82PodM; pod 0,25 m se mince neuplatní; vápenec končí právě na výšce tvaru − 2 m (79,5 m z 81,5 m), jíl nad ním se vyklíní.
4. Podíly pásem se normalizují součtem (dvojnásobek všech = totéž); součet ≤ 0 → dělí se 1, výška pásem 0, zbyde záložní vrstva (hornina 20).
5. `DomPasmoSedimenty` patří svým účinkem k útvarům (poloha středu dómu), ne k vrstvám, ale je ve skupině Vrstvy a mince (podle metadat). Mění výšku středu dómu (zde z 59,6 m na hodnotu na 55–75 % výšky tvaru; test ověřuje rozdíl > 0,5 m).
6. `A1Hostitele` omezuje jen minerály 8 a 9 (`HostiteleUtvaru.MineralOk`): minerál 8 smí do 2 z 19 vrstev, 9 také; ostatní části `utvary_hostitele.json` kód nečte (jen se načtou). Minerály jsou ve žíle vzácné (8 % výškových hladin), v jednom řezu často nejsou vůbec.
7. `A10SumHornin`: všech 19 aktivních vrstevních hornin má vlastní řádek v `sum_hornin_v1.csv`; šum přítomnosti hornin (V1_PRES) přepínač nemění.
8. Hustota útvarů je velká: v okně 320 × 320 m je 1878 útvarů (740 žil, 459 čoček, 450 krasů, 159 dómů, 70 komínů); mřížka a četnost jsou pevné v kódu (`TvorbaUtvaru.Mrizka`).
9. `UtvaryKlicGd`: s klíčem round(4·c) kód počítá výšku tvaru jinak než index těles (ten ho přímo nepoužívá); kolize klíče se v okně počítají.
10. Nitro sopky: `SopkaPruduchRM` platí jen jako dolní mez, skutečný poloměr průduchu je max(zadáno, 35 % poloměru kráteru) – výchozí „zadáno 2 m, platí 4,29 m“; `SopkaSlupkaM` < 0,5 platí 0,5. Pruhy se měří od povrchu kužele (`zPovKuz`), ne od skutečného povrchu po měkkém stropu, proto je ~3 % buněk řezu proti `NitroSopky.Mat` mírně jinak (hranice pruhu, povrch pod kuželem).

**Co je slabé:** náhled je jedno místo světa (ne průměr ani celý svět); relief místa závisí na parametrech M1; schéma staví skutečný `GeologieCs` (první sestavení ≈ 0,3 s, další sloupce ≈ 3 ms) – živý přepočet na hlavním vlákně trvá 0,2–0,35 s; mapa útvarů je jen přehled středů (ne tvary); minerály v řezu často nejsou vidět; popisky legendy rastru jsou zkrácené.

**Negativní výsledky:** (1) první referenční svět s mořem měl v místě dno moře (výška 39 m) – vypnuto moře a pánve jen v náhledu; (2) předpoklad, že řez sopkou = `NitroSopky.Mat`, platí jen z ~97 %; (3) minerály 8/9 se v běžném řezu žílou neukázaly (proto čtecí věta o hostitelích).

**Testy:** C# `TestySchemataM3` (~35 kontrol, srovnání se skutečnými třídami) – celá sada OK 1002, chyb 0, Godot `BlokyM3Test` 23 kontrol 0 chyb; snímky `10-sceny/m3-*.png`. Popisy M3: ověřené v kódu = `navrh`.

### Gen-UI 10 – M4 (Eroze planety): PROP před implementací (30. 11.)

**Skutečný kód (přečteno):** `ParametryEroze`, `VypocetEroze.Spocti` (podklad → odtoky → opakovaně `PriorityFlood.Vypln` → `Smerovani.D8` → `Smerovani.Akumulace` → `StreamPower.Krok`), `SitToku.Oznac/Toky/DelkaKoryt`, `Vodnici.Najdi`, `ErozeSvetaFn` (koryto, interpolace E), `PeriodickyPodklad` (pás prolnutí u švu), `M4Eroze` (jak pipeline modul sestavuje svět planety) a `HydrologieKlimatu.Vodnici` (M5 používá stejné parametry vodníků).

**Co z kódu plyne předem:**
1. `M4Eroze` běží jen s `VseKrok06`, a ten staví `SvetFn.More` (moře) vždy; `VypocetEroze` pak bere odtok z `OdtokMore`, ne z `Odtoky(podil)`. Parametr `OdtokPodil` se tedy při generování nepoužije (ověřím sondou: hodnoty 0 a 1 dají shodnou mapu).
2. Vodníci z `Vodnici.Najdi` (M4) se v pipeline při zapnutém klimatu (výchozí) nahradí `HydrologieKlimatu.Vodnici` (M5); parametry `AKritM2`, `SpecifickyOdtokLsKm2`, `VodnikVahaKopcu` platí v obou, ale plocha povodí je v M5 vážená klimatickým odtokem.
3. `Kanonicky()` vynechává koryto, vodníky a interpolaci z klíče keše mapy, protože mapu nemění.

**Návrh scén (náhled = skutečný výpočet na zmenšené planetě):** referenční „mini planeta“ 112 × 72 uzlů v kroku `KrokM` (při 32 m 3,6 × 2,3 km), seed 49, jeden kontinent, moře kolem – stavba je skutečný `ErozePlanety.SvetPlanety` + `VypocetEroze.Spocti`, žádná vlastní aproximace; výsledek se drží v keši podle parametrů, které mapu mění (úprava koryta ho nepřepočítává). Celá planeta (31 km, 980 × 488 uzlů) pro živý náhled nejde (sekundy).
1. *Planeta a mřížka*: počet uzlů Nx × Ny a paměť („zadáno rozměr, platí Nx·KrokM“), šev planety: skutečný `PeriodickyPodklad` přes šev vs. surová funkce světa, mapa podkladu mini planety.
2. *Odtok a srážky*: mapa moře (odtok) a jezer (`PriorityFlood`), mapa plochy povodí A, sloupce odtok/jezera/hloubka výplně.
3. *Stream power*: mapa eroze E se stropem `MaxEroseM`, podélný profil nejdelšího toku (podklad × po erozi), křivka kroku F(A) = K·dt·A^m/L, souhrn (kroky × dt, uzly na stropu).
4. *Toky a vodníci*: mapa koryt, pramenů a vodníků (`Vodnici.Najdi`), rozdělení ploch povodí s prahem `AKritM2`, váha kopce pramenů vs. práh vodníka.
5. *Koryto*: příčný řez korytem (`ErozeSvetaFn.Koryto`) pro tři průtoky, křivky šířky a hloubky podle Q (`ErozeSvetaFn.Rozmer`), srovnání tří interpolací E mezi uzly.

**Rizika předem:** nehlídané vstupy (`KrokM ≤ 0` shodí výpočet výjimkou i AggregateException, `EpsilonVyplneM ≤ 0` zruší odtok z jezer, `PasProlnutiM` obří zdrží výpočet řádově sekundy, `KrokuCasu` v tisících) – schéma je odchytí větou, ne pádem. Do `ErozeSvetaFn` přibyde jen veřejná statická `Rozmer` (výpočet šířky a hloubky; konstruktor ji používá, výsledek se nemění).

### Gen-UI 10 – M4: výsledek (30. 11.)

**Hotovo:** 5 bloků (Planeta a mřížka, Odtok a srážky, Stream power, Toky a vodníci, Koryto) nad skutečnými třídami `ErozePlanety`, `VypocetEroze`, `PriorityFlood`, `Smerovani`, `StreamPower`, `SitToku`, `Vodnici`, `ErozeSvetaFn`, `PeriodickyPodklad` (schémata `SchemataM4`). Přibyla jen veřejná statická `ErozeSvetaFn.Rozmer` (výpočet šířky a hloubky koryta, konstruktor ji používá, výsledek je stejný). Referenční kus je „mini planeta“ 112 × 72 uzlů v kroku `KrokM` (seed 49, jeden kontinent, moře kolem) sestavená stejným kódem jako pipeline (`M4Eroze`); mapa se drží v keši podle parametrů, které ji mění (změna koryta ji nepřepočítá, test ověřuje počítadlem).

**Zjištění v reálném kódu:**
1. **`OdtokPodil` se nepoužije.** `M4Eroze` běží jen s `VseKrok06`, ten vždy staví `SvetFn.More`, a `VypocetEroze` pak bere odtok z `OdtokMore` (moře), ne z `Odtoky(podil)`. Zkouška: 0 % a 100 % dají bitově shodné `A` i `H`. Popis nese „Nepoužívá se“ (zešedne); nic jsem nemazal.
2. **`EpsilonVyplneM ≤ 0` zruší řeky.** Editor povolí 0–0,1; při 0 jsou vyplněná jezera dokonale rovná, D8 z nich nenajde spád a koryta zmizí (104 → 0 uzlů koryta v náhledu).
3. **Pády:** `KrokM ≤ 0` skončí `AggregateException` (0) nebo `IndexOutOfRangeException` (záporný), `SchemaRejstrik.Spocti` AggregateException nechytá, proto schéma vstup odmítne větou. Planeta menší než 2 uzly totéž.
4. **Pomalé vstupy:** `PasProlnutiM` 10⁶ m trvá přes 28 s (svět se staví jako planeta + pás), `KrokuCasu` 1000 přes 2 s (editor povolí nejvýš 200). Schéma je v náhledu odmítne větou.
5. **`PlanetaXM`/`PlanetaYM`** se zaokrouhlí na celé uzly: `Nx = round(PlanetaXM / KrokM)` („zadáno 31360 m, platí 31368 m“ při kroku 24 m). Mřížka planety je 980 × 488 = 478 240 uzlů (paměť ≈ 8,6 MB); časy odhaduji jen z mini planety (≈ 14 s).
6. **Šev:** funkce světa je na švu nespojitá, `PeriodickyPodklad` ji vyhladí pásem; `PasProlnutiM` 0 i záporný pás prolnutí vypnou (podmínka `xs < W`), šev zůstane skokem.
7. **Stream power:** `K`, `KrokuCasu`, `DtRoku`, `MaxEroseM` ≤ 0 → eroze 0 (záporné `K` terén zvedá, ale výsledek se ořízne na podklad: `H = min(h, H0)`); `M = 1` v náhledu vyhloubí jezera do odtoku; `Srazky = 0` → plocha povodí 0, žádné koryto ani vodník.
8. **Vodníci mají dvě cesty:** M4 (`Vodnici.Najdi`) a M5 (`HydrologieKlimatu.Vodnici`, výchozí s klimatem). Tři parametry (`AKritM2`, `SpecifickyOdtokLsKm2`, `VodnikVahaKopcu`) platí v obou, ale M5 počítá plochu z klimatického odtoku. Náhled ukazuje větev M4.
9. **Koryto:** šířka je shora omezena krokem mřížky, zdola `KorytoMinSirkaM`; `KorytoMinSirkaM` větší než krok → platí krok. `InterpolaceE` s neznámou hodnotou se potichu bere jako `bilinearni`. B-spline uzly neprotíná, bilineární a Catmull-Rom ano (test).
10. **Klíč keše mapy** vynechává koryto, vodníky a interpolaci – jejich změna mapu nemění, jak ukazuje i naše keš.
11. **Editor omezuje rozsahy:** `KrokuCasu` max 200, `KorytoMinSirkaM` max 10, `Srazky` max 10, `OdtokPodil` 0–1, takže část pádů přes UI nedosáhnu (`KrokM` min 8 je nad nulou).

**Co je slabé:** referenční kus je zmenšená planeta (3,6 × 2,3 km při kroku 32 m), takže plochy povodí jsou řádově menší než na celé planetě (1,8 km² proti stovkám km²) a eroze je v náhledu jiného rozsahu; moře a kontinent v něm jsou ze seedu 49 s výchozím mořem, ne z parametrů M2; náhled vodníků je větev M4, ne klimatická větev M5; první sestavení světa ≈ 0,12 s a výpočet mapy 0,2–0,4 s v hlavním vlákně (změna parametrů mapy se projeví s tímto zpožděním); `Planeta` blok staví svět bez moře pro šev (jiný než mapa); odhad času celé planety je hrubý.

**Negativní výsledky:** (1) první pokus o referenční kus na počátku skutečné planety byl z většiny moře (šev) – nahrazen mini planetou; (2) `OdtokPodil` jsem původně chtěl ukazovat jako mapu odtoků – sonda ukázala, že se nepoužije; (3) předpoklad, že `KrokuCasu` 1000 jde přes UI, byl chybný (max 200), test upraven na 200.

**Testy:** C# `TestySchemataM4` (~35 kontrol: srovnání se skutečnými třídami, sondy pádů, keš), Godot `BlokyM4Test` 30 kontrol 0 chyb; snímky `10-sceny/m4-*.png`. Popisy M4: ověřené v kódu = `navrh`, nic `schvaleno`.
