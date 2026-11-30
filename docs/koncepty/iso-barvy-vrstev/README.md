# Koncept: izometrický svět s barvami vrstev

Klasické zobrazení: barva materiálu na viditelných stěnách voxelů, pevná iso kamera.
Scéna: `godot-prototyp/nastroje/koncepty/iso-barvy-vrstev/KonceptIsoBarvyVrstev.tscn`.

Startovní blok 128 × 128 m (`StartBlok` 14,14, seed 49, skutečný `GeologieCs`).
Vodorovný krok vzorku 0,5 m (256 × 256 sloupců), svisle buněčná výška 0,25 m.
Jen stěny +Y (vrch, světlejší), +X a +Z (boky, tmavší; +X trochu víc). Stejný materiál se slučuje.
Na řezných stěnách bloku jsou vidět vrstvy — spodek ostrova jako kužel v datech není (docs 1.3).

Ovládání: **1** celek, **2** střed, **3** detail boku, **L** legenda, kolečko zoom (18–200).

Snímky: `01-iso-celek.png`, `02-detail-boku.png`, `03-legenda.png` (výřez legendy ze scény).

## Tabulka barev (centrální `BarvyVrstev`)

Všechny záznamy katalogu `materialy_v1.csv` + voda 250. Vzduch (0) se nekreslí.

| id | název | barva |
|---|---|---|
| 0 | vzduch | průhledná |
| 1 | tráva / drn | `#569c40` |
| 2 | Ornice, humus | `#825634` |
| 3 | Štěrk, hlinitopísčité sedimenty | `#e2ce96` |
| 4 | Zvětralá břidlice a jíly | `#c87c60` |
| 5 | Masivní jeskynní vápenec | `#e4d6b2` |
| 6 | žula | `#c4b2bc` |
| 7 | Diabaz (= čedič gen-v3) | `#445484` |
| 8 | měděná ruda | `#20a894` |
| 9 | železná ruda | `#c84030` |
| 10 | Věčný sníh a led | `#f4f8ff` |
| 11 | mlha | `#c8d6e8` |
| 12 | ložiskový jíl | `#d66838` |
| 20 | Peridotit / dunit | `#46562a` |
| 21 | Kimberlit (komíny) | `#0c5048` |
| 22 | Lherzolit, olivín | `#6c8424` |
| 23 | Eklogit | `#40b060` |
| 24 | Pyroxenit | `#40644e` |
| 25 | Serpentinit (hadec) | `#1c5c30` |
| 26 | Gabro | `#286c3a` |
| 27 | Norit / anortozit | `#184c46` |
| 28 | Fe-Ti rudní zóna (magnetit) | `#822850` |
| 29 | Granulit | `#144458` |
| 30 | Amfibolit | `#248076` |
| 31 | Spodní přechodová břidlice / rula | `#486058` |
| 32 | Migmatit | `#68448c` |
| 33 | Ortorula | `#a85c94` |
| 34 | Biotitická rula | `#78346c` |
| 35 | Dvojslídná rula | `#bc78a8` |
| 36 | Granodiorit | `#b0c4a4` |
| 37 | Světlá granitoidní žula | `#dcd0d8` |
| 38 | Pegmatitové žíly | `#eca4c4` |
| 39 | Krystalický kvarcit | `#94a4b0` |
| 40 | Svor (granáty, slídy) | `#b03040` |
| 41 | Fylit | `#703038` |
| 42 | Skarn (kontakt) | `#583080` |
| 43 | Přechodová zóna krystalinika | `#d8947c` |
| 44 | Hlubinný vápenec / křída | `#b09c70` |
| 45 | Prachovec | `#b06c30` |
| 46 | Slepenec | `#d48c40` |
| 47 | Kamenná sůl (dómy) | `#f4f0e8` |
| 48 | Sádrovec, anhydrit | `#e8c4b0` |
| 49 | Dolomit | `#8c6028` |
| 50 | Černé uhlí (sloj) | `#1c1816` |
| 51 | Jílová břidlice | `#848c58` |
| 52 | Křemenný pískovec | `#d4a424` |
| 53 | Hnědé uhlí / lignit | `#604020` |
| 54 | Spraš a zvětraliny | `#c8bc48` |
| 55 | Písčité podloží pahorků | `#a89858` |
| 56 | Vápencové výchozy | `#d0c8a8` |
| 57 | Zvětralé vyvřeliny | `#6c483c` |
| 58 | Lesní půdy, flyš | `#5c7848` |
| 59 | Pískovcové věže a stěny | `#f8e0a8` |
| 60 | Zvětralá žula vysočin | `#cc8494` |
| 61 | Horské hřebeny (Šumava/Krkonoše) | `#4c5864` |
| 62 | Krystalické břidlice svahů | `#7c6c94` |
| 63 | Žulové masivy hřbetů | `#a8b4cc` |
| 64 | Strmé skalní stěny | `#9c4c2c` |
| 65 | Vysokohorské krystalinikum | `#a4b080` |
| 66 | Subalpínské pásmo (skály, sutě) | `#dcb0c8` |
| 67 | Alpínský stupeň | `#586478` |
| 68 | Vysokohorský granit | `#9c7440` |
| 69 | Vysokohorské kvarcity a břidlice | `#8094a4` |
| 70 | Extrémní hřebeny | `#bcc0cc` |
| 71 | Velehorský masiv | `#bc8c48` |
| 72 | Skalní věže | `#484034` |
| 73 | Vrcholové pyramidy | `#949c94` |
| 74 | Nejvyšší bod (skála, led) | `#e4ecf4` |
| 75 | Sopouch (vulkanický kanál) | `#d02818` |
| 100 | diamanty | `#30c4b0` |
| 101 | drahokamy | `#487ce4` |
| 102 | vzácné kovy (Li, Sn, Ta) | `#94c430` |
| 103 | titanomagnetit (Fe-Ti) | `#842428` |
| 104 | černé uhlí (minerál) | `#10101c` |
| 105 | hnědé uhlí (minerál) | `#503418` |
| 106 | granáty | `#a81838` |
| 107 | zlato | `#ecbc18` |
| 250 | voda (moře / hladina) | `#3074c4` |

Ve startovním bloku (seed 49) bylo 23 materiálů: 2, 3, 4, 5, 6, 7, 8, 20, 26, 28, 30, 33, 36, 38, 40, 42, 47, 49, 50, 51, 52, 54, 250.

## Spuštění na Janově PC

Godot 4.7.2 .NET, pracovní kopie `C:\dev\Willage_Client`, větev `koncept-iso-barvy-vrstev`.

```bat
cd /d C:\dev\Willage_Client
git fetch origin
git checkout koncept-iso-barvy-vrstev
git pull

set G=C:\Users\krejc\OneDrive\Desktop\Godot_v4.7.2-stable_mono_win64\Godot_v4.7.2-stable_mono_win64.exe
"%G%" --path godot-prototyp nastroje/koncepty/iso-barvy-vrstev/KonceptIsoBarvyVrstev.tscn
```

První načtení na boxu trvalo ~12 s (vzorek 9,1 s, síť 2,4 s). Ve stavovém řádku je FPS.

## Testy

```bat
cd /d C:\dev\Willage_Client\cs\Willage.Gen.Testy
dotnet run -c Release -- --jen=ISOBARVY
dotnet run -c Release -- --jen=VOXEL
dotnet run -c Release -- --jen=KAMENY
dotnet run -c Release -- --jen=AUTOTILE

set G=C:\Users\krejc\OneDrive\Desktop\Godot_v4.7.2-stable_mono_win64\Godot_v4.7.2-stable_mono_win64.exe
set GC=C:\Users\krejc\OneDrive\Desktop\Godot_v4.7.2-stable_mono_win64\Godot_v4.7.2-stable_mono_win64_console.exe
"%GC%" --headless --path C:\dev\Willage_Client\godot-prototyp --import
"%G%" --path C:\dev\Willage_Client\godot-prototyp nastroje/testy/KonceptIsoBarvyVrstevTest.tscn -- --snimky=C:\dev\Willage_Client\docs\koncepty\iso-barvy-vrstev
```

Na boxu: Godot `/workspace/tools/Godot_v4.7.2-stable_mono_linux_x86_64/Godot_v4.7.2-stable_mono_linux.x86_64`, snímky pod Xvfb (`DISPLAY=:99`).
