# PROP: izometrický svět s barvami vrstev (klasické zobrazení)

Větev `koncept-iso-barvy-vrstev` (2026-11-30). Jan t1140u: „vrstvám přiřaď barvy. zkusíme vykreslit svět tak jak by měl být ve hře izometricky s pevnou kamerou.“ Zároveň platí: **klasické zobrazení** (barva na viditelné stěny voxelů). Autotile i 3D kameny jsou odložené studie — jako vzhled je neberu; znovu použiju jen kameru a culled-face meshování.

Základ větve: `koncept-voxel-autotile` (`1682415`), ne holý `main`. **Zdůvodnění:** `origin/main` je pořád `cd7bbe4`, stejný commmit, ze kterého vyšel `koncept-voxel-textura`. Na autotile větvi už je `VoxelSit`, `IsoKamera` (ortho 45° / 35,264°) a háčky testů. Generátor (`Willage.Gen`) je stejný jako na main. Vzhled autotile/kamenů do scény nepatří.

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

*(doplním po implementaci, včetně negativních nálezů.)*
