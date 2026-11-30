# PROP: izometrický svět s barvami vrstev (klasické zobrazení)

Větev `koncept-iso-barvy-vrstev` (2026-11-30). Jan t1140u: „vrstvám přiřaď barvy. zkusíme vykreslit svět tak jak by měl být ve hře izometricky s pevnou kamerou.“ Zároveň platí: **klasické zobrazení** (barva na viditelné stěny voxelů). Autotile i 3D kameny jsou odložené studie — jako vzhled je neberu; znovu použiju jen kameru a culled-face meshování.

Základ větve: `koncept-voxel-autotile` (`1682415`), ne holý `main`. **Zdůvodnění:** `origin/main` je pořád `cd7bbe4`, stejný commit, ze kterého vyšel `koncept-voxel-textura`. Na autotile větvi už je `VoxelSit`, `IsoKamera` (ortho 45° / 35,264°) a háčky testů. Generátor (`Willage.Gen`) je stejný jako na main. Vzhled autotile/kamenů do scény nepatří.

Do `docs/sjednoceni/` nic nepatří.

## Co už existuje (znovu použiju)

| Kde | Co | Jak použiju |
|---|---|---|
| `GeologieCs` / `IGeologie.Sloupec` | Skutečný generátor, 512 buněk × 0,25 m, seed 49, `VseKrok06` + klima výchozí | Vzorek startovního bloku 128 m (`StartBlok` 14,14) |
| `materialy_v1.csv` (`barva_hex`) | 78 materiálů včetně půdy, jílu, vápence, dolomitu, pískovce; voda id 250 | Výchozí tóny; kde jsou barvy příliš blízké nebo `~#` / prázdné, upravím v jedné C# tabulce |
| `BarvyNahledu` / `MultiMeshSloupce.Barva` | 2D náhled z CSV; 3D náhled teď barví **hashem id** | Nahradí je centrální tabulka `BarvyVrstev` (nehashovat) |
| `IsoKamera` | Pevná ortho iso, omezený zoom | Stejný úhel; rozsah zoomu zvětším na blok 128 m (min/max jako vlastnost, konstanty autotile nechám) |
| `VoxelSit` / `AutotileSit` (jen meshování) | Culled faces, jen +X/+Y/+Z ke kameře | Nová síť s vertex barvou materiálu, greedy slučování stejné barvy |

Pozn.: Spodek ostrova jako kužel v datech není (docs 1.3) — sloupec končí plochým dnem. Vrstvení ukážu na **řezech stěn vyňatého bloku 128 m** (a na přírodních srázech, pokud ve startovním bloku jsou). Mořská voda: v bajtovém sloupci není (vzduch/dutina = 0); doplním id 250 pod `HladinaMore`, kde je vzduch.

## Cíl

1. Jedna centrální C# tabulka `BarvyVrstev`: každé id z katalogu + voda má jednoznačnou čitelnou barvu a český název. Přirozené tóny, ale dobře odlišitelné. Legenda ve scéně (přítomné materiály v bloku).
2. Vykreslit **skutečný vygenerovaný startovní blok 128 × 128 m** (ne testovací kostky 8×8×8). Pevná iso kamera, omezený zoom (rozsah, tři předvolby celek / střed / detail). Jen viditelné stěny; vrch světlejší, boky tmavší. Na bokách bloku vidět vrstvy.
3. Plynulé FPS — změřím (včetně času sestavení sítě). Když 0,25 m na celých 128 m nepůjde plynule, zúžím vodorovné vzorkování nebo hloubku řezu a negativ zapíšu; buňka v datech zůstává 0,25 m.
4. C# testy tabulky (pokrývá katalog, unikátní barvy, voda, vzduch) + že každá hornina, kterou vzorek generátoru v bloku vydá, má barvu. Godot test scény. Snímky: iso celek, detail boku s vrstvami, legenda.

## Hypotézy

| Test | Očekávání |
|---|---|
| tabulka vs. `materialy_v1.csv` | každé id má barvu a název; vzduch průhledný/neskreslený; voda 250 modrá |
| dvě různá id | různé RGB (po úpravách blízkých CSV tónů) |
| `Sloupec` startovního bloku | žádné id mimo tabulku |
| síť | jen normály +X/+Y/+Z, barva z tabulky, vrch světlejší než bok stejného materiálu |
| kamera | ortografická, 45° / 35,264°, zoom oříznutý |

## Rizika

- 512 × 512 volání `Sloupec` může trvat desítky sekund až minuty (první sestavení GEO2 bloku). Změřím; případně paralelní sloupce (`GeologieCs.Klon`) nebo hrubší krok.
- Hashem barvené náhledy a některé CSV tóny (rulové fialové, podobné šedé) jsou špatně čitelné — tabulka je upraví, odchylku od CSV uvedu.
- llvmpipe na boxu podhodnotí FPS oproti Janovu PC.
- Řez stěnou bloku není „přírodní ostrov“, ale jediný spolehlivý způsob, jak v jednom 128 m čtverci ukázat vrstvy, dokud spodek ostrova v datech není.

## Výsledky

Implementováno na větvi `koncept-iso-barvy-vrstev`. Scéna `godot-prototyp/nastroje/koncepty/iso-barvy-vrstev/KonceptIsoBarvyVrstev.tscn`. Snímky v této složce.

### Co vyšlo

- Centrální tabulka `Willage.Koncepty.BarvyVrstev` (78 záznamů): každé id z `materialy_v1.csv` + voda 250, české názvy, jedinečná RGB u neprůhledných. Vzduch (0) průhledný, nekreslí se. Viz tabulka v `README.md`.
- Startovní blok 128 × 128 m z `GeologieCs` (seed 49, `StartBlok` 14,14, `VseKrok06` + klima), ne testovací kostky. 23 materiálů v bloku, všechny v tabulce.
- Pevná ortho kamera 45° / 35,264°, zoom 18–200 (předvolby 1/2/3: 150 / 70 / 24), konstanty autotile 2–8 beze změny.
- Culled +X/+Y/+Z, greedy slučování, stín vrch 1,00 / +Z 0,84 / +X 0,70. Na řezných stěnách je vrstvení čitelné (snímek `02-detail-boku.png`).
- Legenda přítomných materiálů ve scéně (`03-legenda.png` je výřez).
- Časy na boxu (llvmpipe): ctor geologie 0,5 s, vzorek 9,1 s, síť 2,4 s, celkem `_Ready` 12,6 s. Síť 5490 stěn. FPS ve stavovém řádku **30–35** (Engine.FPS 38). Smyčka `FramePostDraw` bez vsync nahlásila falešných ~450 FPS — nepoužívat. Na Janově GPU by mělo být s rezervou plynulé.
- Testy: C# `--jen=ISOBARVY` 22/0, `VOXEL` 23/0, `KAMENY` 44/0, `AUTOTILE` 77/0. Godot `KonceptIsoBarvyVrstevTest` 14/0.

### Negativní nálezy

- **Vodorovný krok 0,5 m, ne 0,25 m.** 512 × 512 `Sloupec` by po prvním zkompilování GEO2 trvalo řádově minuty i paralelně (64 × 64 @ 2 m = 1,8 s → 256× více). Svisle zůstává 0,25 m, vrstvy jsou metry mocné, na řezech jsou čitelné. Na povrchu i na řezech jsou proto vodorovné „schodky“ 0,5 m.
- **Řez stěnou bloku ≠ přírodní ostrov.** Spodek ostrova v datech není (docs 1.3). Startovní blok je vnitrozemí: povrch 67–74 m, hladina moře 60 m, na temeni žádné moře. Vrstvy jsou vidět, protože jsme uřízli 128 m kostku od z = 0 m nahoru.
- **Voda 250 je v legendě, na povrchu bloku ale skoro není.** Doplňuje se jen do vzduchu pod hladinou 60 m (dutiny). Není to pobřežní ostrov.
- **Odchylky od CSV:** černé uhlí (50) je v katalogu žluté — přepsáno na téměř černou. Minerály 100–107 a voda mají v CSV zápis `~#… (barva třídy)` — doplněny konkrétní tóny. Řada šedých / béžových horských typů (55–74) by z katalogu splývala; rozrůznil jsem je (některé páry mimo startovní blok zůstávají blízké, pod vzdáleností ~20 v RGB). Ortorula / svor jsou čitelně růžové a červené, spíš „mapa“ než čistě přírodní kámen. Ornice (2) a dolomit (49) mají ve startovním bloku vzdálenost ~18, ale sedí v jiné výšce.
- Autotile ani 3D kameny se jako vzhled nepoužily (jen `IsoKamera` a myšlenka culled faces).
- llvmpipe podhodnocuje FPS a bez vsync nejde měřit smyčkou `FramePostDraw`.
