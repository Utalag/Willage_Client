# Koncept: vápencové kameny na bokách ostrova 8×8×8

Scéna: `godot-prototyp/nastroje/koncepty/voxel-kameny/KonceptVoxelKameny.tscn`.
Buňka 0,25 m, ostrov 2 × 2 × 2 m. Tráva, květy a liány tu nejsou — jdou vidět boky.

Vlevo (výchozí pohled) ostrov z procedurálních sražených kvádrů a pár špičatých kamenů dole.
Textury `vapenec-masivni.png`, `vapenec-vrstveny.png`, `vapenec-lavicovy.png` (1024 px, bezešvé, Pillow).
Tlačítka: Ostrov, Detail boků, Srovnání s kostkami. Myší otáčíš kameru, kolečkem přiblížíš.

## Spuštění na Janově PC

Godot 4.7.2 .NET, pracovní kopie `C:\dev\Willage_Client`, větev `koncept-voxel-kameny`.

```bat
cd /d C:\dev\Willage_Client
git fetch origin
git checkout koncept-voxel-kameny
git pull

set G=C:\Users\krejc\OneDrive\Desktop\Godot_v4.7.2-stable_mono_win64\Godot_v4.7.2-stable_mono_win64.exe
"%G%" --path godot-prototyp nastroje/koncepty/voxel-kameny/KonceptVoxelKameny.tscn
```

## Testy

```bat
cd /d C:\dev\Willage_Client\cs\Willage.Gen.Testy
dotnet run -c Release -- --jen=KAMENY
dotnet run -c Release -- --jen=VOXEL

set G=C:\Users\krejc\OneDrive\Desktop\Godot_v4.7.2-stable_mono_win64\Godot_v4.7.2-stable_mono_win64.exe
set GC=C:\Users\krejc\OneDrive\Desktop\Godot_v4.7.2-stable_mono_win64\Godot_v4.7.2-stable_mono_win64_console.exe
"%GC%" --headless --path C:\dev\Willage_Client\godot-prototyp --import
"%G%" --path C:\dev\Willage_Client\godot-prototyp nastroje/testy/KonceptVoxelKamenyTest.tscn -- --snimky=C:\dev\Willage_Client\docs\koncepty\voxel-kameny
```

Na boxu: Godot `/workspace/tools/Godot_v4.7.2-stable_mono_linux_x86_64/Godot_v4.7.2-stable_mono_linux.x86_64`, snímky pod Xvfb (`DISPLAY=:99`).
