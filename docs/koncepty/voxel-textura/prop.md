# PROP: koncept globálně ukotvené textury na voxelech 8×8×8

Větev `koncept-voxel-textura` (z `main` `cd7bbe4`, 2026-11-30). Nový koncept (Jan t1120u): vykreslit blok 8×8×8 voxelů a texturu na něj nanést **globálně ukotvenou ke světu**, takže přechází přes více voxelů a neopakuje se na každé kostičce. Do `docs/sjednoceni/` nic nepatří (jen dohodnutá rozhodnutí).

Textura: Janův snímek vrstevnatého pískovce (originál 4096×4096, 14,9 MB) — do repozitáře jen zmenšená kopie (1024 nebo 2048 px, Pillow). Originál se necommituje.

## Co už existuje (znovu použiju, nekopíruju zbytečně)

| Kde | Co | Jak použiju |
|---|---|---|
| `docs/sjednoceni` 1.1, `kontext/datovy-model.md`, `02-model-sveta-a-generovani.md` | **Datová buňka = viditelný voxel = 0,25 m** (rozhodnuto 2026-11-21). Blok 128 m, segment 8 m. Prototyp v `jednotky.gd` má ještě `CELL_M := 0,5` (starší konvence scény). | Koncept bere **0,25 m**. Měřítko textury (metry na 1 opakování) je zvlášť parametr. |
| `skala-studie/rock.gdshader` | Triplanární vzorek z `wpos` a váhy `pow(abs(normála), 4)` | Stejný vzorec v novém, kratším shaderu (jedna 2D textura místo `sampler2DArray`) |
| `godot-prototyp/shaders/terrain_surface.gdshader` | Světové XZ pro procedurální povrch, ne typová textura | Jen inspirace (wpos ve vertexu) |
| `skala-studie/scripts/cube_mesher.gd`, `godot-prototyp/scripts/res_mesher.gd` | Culling stěn, pořadí rohů stěn, AO | Pořadí rohů stěn převezmu; mesher napíšu znovu v C# bez Godotu (testovatelný z `Willage.Gen.Testy`) |
| Editor materiálů (WI-8 / plán 06, větve `mat-v1-t*`) | 2D dlaždice z VPMG, 3D vzorky až T-3 | Koncept je samostatný; VPMG nenapojuju. Až se vrátíme k editoru, stejné world-space mapování může jít na dlaždice z VPMG. |
| E90 LOD / E91 průhlednost | Jiný problém (vzdálenost, řez) | Nesahám na ně |

## Cíl

1. Mesh 8×8×8 buněk, **jen viditelné stěny**. Varianty: plná kostka a vykázlý kus / schody, ať je vidět návaznost přes hrany a vnitřní stěny.
2. Dva režimy vedle sebe: **per-voxel UV** (textura na každé kostičce 0–1) a **triplanár ve světových souřadnicích** (UV z world pos, váhy podle normály; u osově zarovnaných kostek je to totéž jako ostrý výběr osy).
3. Parametry: měřítko textury (m / opakování), offset, posun bloku ve světě (textura zůstane ukotvená, dva sousední bloky na sebe navazují).
4. Dva sousední bloky (šířka bloku = 8 × 0,25 m = 2 m).
5. Scéna z krátkých C# uzlů (`CameraRig`, `VoxelBlok`, kořen konceptu), shader `.gdshader`. Žádný GDScript, žádný monolit.
6. Testy: C# meshing (počet stěn, world/per-voxel UV) + headless Godot test. Snímky do `docs/koncepty/voxel-textura/`: per-voxel vs. globální, detail hrany, dva bloky vedle sebe.

## Hypotézy

| Test | Očekávání |
|---|---|
| plná kostka 8×8×8 | 6 × 8 × 8 = **384** viditelných stěn |
| dva voxely vedle sebe | 10 stěn (společná stěna zmizí) |
| sousední blok +X (oba plné) | 384 − 64 = **320** stěn (šev se vykulí) |
| world UV na švu x = 2 m | stejné UV v rozích sdílené stěny obou bloků |
| posun bloku (jen mesh) | world UV se počítá ze světové polohy, textura „zůstane na místě“ |
| per-voxel | každá stěna má UV v [0, 1], nezávisle na světové poloze |
| Godot scéna | mesh z `VoxelSit`, shader bere world pos; snímky pod Xvfb |

## Rizika / otevřené otázky

- Janova textura nemusí být bezešvá (okraje L–R a T–B). Změřím a zapíšu; v konceptu ji neupravuju.
- Na osově zarovnaných kostkách se triplanární mix neprojeví (váha jedné osy = 1). Rozmazání na šikmých ploškách uvidíme až u měkkého meshe (MC / dual contouring). Zaznamenám jako limit konceptu.
- Souřadnice: Godot Y nahoru. Geologie často bere Z svisle. Koncept je čistě vykreslovací, Y-up.

## Výsledky

Commity: 8285318 PROP plán, 1de3f0a textura 2048, a9a9180 `VoxelSit` + C# testy, dále scéna/shader/snímky (viz git log větve).

### Co vzniklo
- `cs/Willage.Koncepty/VoxelSit.cs` — culled-face mesh 8×8×8 bez Godotu. Buňka **0,25 m**, blok **2 × 2 × 2 m**. Varianty: plná kostka, výkus 4×4×4, schody, schody přes dva bloky (`SchodySvet`).
- Godot uzly: `CameraRig`, `VoxelBlok`, kořen `KonceptVoxelTextura` (scény v `godot-prototyp/nastroje/koncepty/voxel-textura/`).
- Shader `shaders/koncepty/voxel_triplanar.gdshader`: režim 0 = UV z meshe (per-voxel), režim 1 = triplanár z `MODEL_MATRIX * VERTEX` a vah `pow(abs(n), ostrost)` jako `rock.gdshader`. Měřítko je **metry na 1 opakování** (výchozí 2 m).
- Parametry ve scéně: měřítko, offset X/Y, posun obou bloků, posun jen pravého (mezera na švu).

### Testy

| Test | Výsledek |
|---|---|
| C# `--jen=VOXEL` | **OK 23, chyb 0** — 384 stěn plné kostky i výkusu, 10 stěn dvou voxelů, šev dvou plných bloků 320, world UV na švu x = 2 m shodné, posun bloku mění UV o Δ/měřítko, per-voxel UV v [0, 1] a nezávislé na počátku |
| C# celá sada | **OK 777, chyb 0** (původních 754 + 23 nových) |
| Godot headless | KonceptVoxelTexturaTest **14/0** |
| Godot Xvfb (`DISPLAY=:99`, llvmpipe) | KonceptVoxelTexturaTest **14/0**, 4 snímky |

Snímky: `docs/koncepty/voxel-textura/01-per-voxel-vs-globalni.png`, `02-detail-hrany.png`, `03-dva-bloky.png`, `04-dva-bloky-mezera.png`.

### Hypotézy
Vše potvrzené. Na osově zarovnaných kostkách je triplanární váha jedné osy 1 (žádný mix), jak bylo v rizicích.

### Negativní nálezy / slabiny
1. **Textura není bezešvá.** Zmenšená kopie 2048×2048: průměrný rozdíl okrajů L–R 24,9, T–B 27,1 (max 158 / 170 v kanálech 0–255). Při měřítku 2 m je na bloku právě jedno opakování, šev textury tedy na 8×8×8 kostce skoro nevidět; na větších plochách nebo menším měřítku bude vidět. Texturu jsem neupravoval.
2. **Chevron na hranách výkusu.** Na svislé hraně mezi projekcemi X a Z se směr kresby v rovině UV neshoduje (U = Z vs. U = X). Vrstvy ve výšce (V = Y) navazují. Typické pro triplanár, ne chyba meshe.
3. **Rozmazání na šikmých ploškách se v konceptu neukáže** — všechny stěny jsou osově zarovnané. Mix podle normály začne hrát až u měkkého meshe (MC / dual contouring).
4. **Jemná čára na švu dvou bloků** (snímek 03) je ze stínování (normály / dva meshe), ne z nesouladu textury. Po odsunutí pravého o 0,5 m (snímek 04) textura na obou kusech zůstává ukotvená ke světu.
5. Prototyp `jednotky.gd` má pořád `CELL_M := 0,5` (starší konvence scény ostrova). Koncept bere dohodnutou datovou buňku 0,25 m (1.1). Sjednocení prototypu je jiný úkol.
6. Editor materiálů (T-3, 3D vzorky VPMG) není napojený — záměrně. Stejné world-space mapování lze později dát na dlaždice z VPMG.

### Jak spustit
Viz `docs/koncepty/voxel-textura/README.md`. Na Janově PC: větev `koncept-voxel-textura`, Godot `C:\Users\krejc\OneDrive\Desktop\Godot_v4.7.2-stable_mono_win64\Godot_v4.7.2-stable_mono_win64.exe --path godot-prototyp nastroje/koncepty/voxel-textura/KonceptVoxelTextura.tscn`.
