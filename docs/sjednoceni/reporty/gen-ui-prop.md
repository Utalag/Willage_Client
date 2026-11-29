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
