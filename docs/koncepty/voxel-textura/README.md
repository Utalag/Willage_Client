# Koncept: globálně ukotvená textura na voxelech 8×8×8

Scéna: `godot-prototyp/nastroje/koncepty/voxel-textura/KonceptVoxelTextura.tscn`.
Buňka 0,25 m, blok 2 × 2 × 2 m. Textura `piskovec.png` (2048 px, zmenšená z Janova originálu).

## Spuštění na Janově PC

Godot 4.7.2 .NET, pracovní kopie `C:\dev\Willage_Client`, větev `koncept-voxel-textura`.

```bat
cd /d C:\dev\Willage_Client
git fetch origin
git checkout koncept-voxel-textura
git pull

set G=C:\Users\krejc\OneDrive\Desktop\Godot_v4.7.2-stable_mono_win64\Godot_v4.7.2-stable_mono_win64.exe
"%G%" --path godot-prototyp nastroje/koncepty/voxel-textura/KonceptVoxelTextura.tscn
```

Vlevo per-voxel UV (textura na každé kostičce), vpravo globální ukotvení. Dole dva sousední bloky se schody. Myší otáčíš kameru, kolečkem přiblížíš. Posuvníky: měřítko (metry na jedno opakování textury), offset, posun obou bloků, posun jen pravého (mezera na švu — textura zůstane na světě).

## Testy

```bat
cd /d C:\dev\Willage_Client\cs\Willage.Gen.Testy
dotnet run -c Release -- --jen=VOXEL

set G=C:\Users\krejc\OneDrive\Desktop\Godot_v4.7.2-stable_mono_win64\Godot_v4.7.2-stable_mono_win64.exe
set GC=C:\Users\krejc\OneDrive\Desktop\Godot_v4.7.2-stable_mono_win64\Godot_v4.7.2-stable_mono_win64_console.exe
"%GC%" --headless --path C:\dev\Willage_Client\godot-prototyp --import
"%G%" --path C:\dev\Willage_Client\godot-prototyp nastroje/testy/KonceptVoxelTexturaTest.tscn -- --snimky=C:\dev\Willage_Client\docs\koncepty\voxel-textura
```

Na boxu: Godot `/workspace/tools/Godot_v4.7.2-stable_mono_linux_x86_64/Godot_v4.7.2-stable_mono_linux.x86_64`, snímky pod Xvfb / stávající DISPLAY.
