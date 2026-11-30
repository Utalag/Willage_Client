# PROP: koncept vápencových kamenů na bokách ostrova 8×8×8

Větev `koncept-voxel-kameny` (z `koncept-voxel-textura` `df9bc58`, 2026-11-30). Navazuje na Jan t1120u (globální textura) a t1129u: „Můžeš to zkusit a vytvořit ty kameny třeba z vápence jako na předchozím obrázku?“ a „Trávu zatím vynech. Chci boky.“ Do `docs/sjednoceni/` nic nepatří.

Referenční vzhled (plovoucí ostrovy, malovaný styl): tělo pod temenem je z nastohovaných nepravidelných kamenných kvádrů — zhruba kvádr se sraženými hranami, nízký počet plošek, mírně různá velikost a natočení, viditelné tmavé spáry, světlejší horní hrany a tmavší spodky. Spodek se zužuje do několika podlouhlých špičatých kamenů (jako krápníky). Materiál: **vápenec**, světle teplá šedá; varianty masivní / vrstvený / lavicový. Trávu, květy a liány vynechávám.

## Co už existuje (znovu použiju)

| Kde | Co | Jak použiju |
|---|---|---|
| `Willage.Koncepty.VoxelSit` | Culled-face 8×8×8, buňka 0,25 m | Tvar ostrova (obsazenost) + srovnání „holé kostky“ |
| `CameraRig`, `voxel_triplanar.gdshader` | Orbitální kamera, world-space triplanár | Kameru beze změny; shader rozšířím o zesvětlení shora / ztmavení zdola |
| `skala-studie/scripts/pieces.gd` | 1 viditelná buňka = 1 kámen, MultiMesh, hash otočení | Stejný princip, tvary ale v C# (ne GLB z Blenderu) |
| `skala-studie/scripts/breakup_mesher.gd` | Sražené hrany, deterministický šum | Inspirace sražení; kameny jsou samostatné kusy, ne souvislá mřížka (chceme spáry) |
| `materialy_v1.csv` id 5 | Masivní jeskynní vápenec, barva `#e0d1ad` | Výchozí tón; dlaždice VPMG `5-cave_limestone-v1.png` je už *zeď z kvádrů* — na 3D kameny by kreslila kameny na kamenech, proto nová bezešvá textura povrchu (Pillow) |
| Editor materiálů T-3 | 3D vzorky VPMG až později | Nenapojuju |

## Cíl

1. Data 8×8×8 ve tvaru ostrova: horní vrstvy skoro plné, dolů se zužuje. Temeno zůstane holý kámen (bez trávy).
2. Každá obnažená buňka (případně sloučená 2×1 „lavice“, když to bude vypadat líp) = jeden z ~4–6 deterministických procedurálních kvádrů se sraženými hranami. Jitter (rotace, posun, měřítko) z hashe polohy. Buňka bez souseda pod sebou: podlouhlý špičatý kámen. MultiMesh podle tvaru.
3. Vápenec world-space triplanár, bezešvá textura (3 varianty). Spáry jako tmavé mezery mezi menšími kameny; horní hrany světlejší, spodky tmavší.
4. C# testy determinismu rozložení; Godot test; snímky: isometrie, detail kamenů, srovnání s holými kostkami.

## Hypotézy

| Test | Očekávání |
|---|---|
| stejný seed dvakrát | stejný počet, tvary, transformace (bitově) |
| špičatý kámen | jen když pod buňkou není soused |
| zcela zahrabaná buňka | žádná instance |
| ostrov | nahoře víc buněk než dole, souvislé temeno |
| Godot | instance = počet obnažených buněk (po sloučení), snímky pod Xvfb |

## Rizika

- 8×8×8 (2 m) je malý ostrov — spíš vzorek boků než krajina. Stačí na koncept.
- Sražené C# kvádry nebudou tak organické jako ručně malovaný referenční obrázek ani jako GLB z Blenderu. Zaznamenám rozdíl po snímcích.
- Příliš velká mezera = rozpadlý ostrov; příliš malá = zase kostky. Měřítko kamenů nechám parametr.

## Výsledky

*(doplním po implementaci, včetně negativních nálezů.)*
