# Koncept: autotile ze znaků, pevná iso kamera

Scéna: `godot-prototyp/nastroje/koncepty/voxel-autotile/KonceptVoxelAutotile.tscn`.
Buňka 0,25 m, ostrov 8×8×8 s dírami a schody. Kamera je **pevná izometrická** (ortografická, 45° / 35,264°); mění se jen zoom (kolečko, rozsah 2–8).

Každá viditelná stěna (+Y temeno, +X pravý bok, +Z levý bok) má 4bitovou masku sousedů (0–15) a dlaždici se znakem. Červená značka na hraně = tady **není** soused se stejnou obnaženou stěnou. Číslo masky je v rohu dlaždice. Odlišný odstín podle směru.

Znaky: `'` `>` `^` `7` `<` `O` `+` `T` `v` `L` `|` `J` `=` `U` `*` `X` (masky 0–15). Atlas: `glyphs/atlas-16.png`.

Ovládání: LMB odebere buňku, RMB přidá na vnější stranu kliknuté stěny, R reset ostrova, H zapne/vypne karty pod spodkem, kolečko zoom. Tlačítka Celek / Detail / Reset.

## Spuštění na Janově PC

Godot 4.7.2 .NET, pracovní kopie `C:\dev\Willage_Client`, větev `koncept-voxel-autotile`.

```bat
cd /d C:\dev\Willage_Client
git fetch origin
git checkout koncept-voxel-autotile
git pull

set G=C:\Users\krejc\OneDrive\Desktop\Godot_v4.7.2-stable_mono_win64\Godot_v4.7.2-stable_mono_win64.exe
"%G%" --path godot-prototyp nastroje/koncepty/voxel-autotile/KonceptVoxelAutotile.tscn
```

## Testy

```bat
cd /d C:\dev\Willage_Client\cs\Willage.Gen.Testy
dotnet run -c Release -- --jen=AUTOTILE
dotnet run -c Release -- --jen=VOXEL
dotnet run -c Release -- --jen=KAMENY

set G=C:\Users\krejc\OneDrive\Desktop\Godot_v4.7.2-stable_mono_win64\Godot_v4.7.2-stable_mono_win64.exe
set GC=C:\Users\krejc\OneDrive\Desktop\Godot_v4.7.2-stable_mono_win64\Godot_v4.7.2-stable_mono_win64_console.exe
"%GC%" --headless --path C:\dev\Willage_Client\godot-prototyp --import
"%G%" --path C:\dev\Willage_Client\godot-prototyp nastroje/testy/KonceptVoxelAutotileTest.tscn -- --snimky=C:\dev\Willage_Client\docs\koncepty\voxel-autotile
```

Na boxu: Godot `/workspace/tools/Godot_v4.7.2-stable_mono_linux_x86_64/Godot_v4.7.2-stable_mono_linux.x86_64`, snímky pod Xvfb (`DISPLAY=:99`).
