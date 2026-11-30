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

Zaznamenáno 2026-11-30 (Europe/Prague). Větev `koncept-voxel-kameny`.

Testy: C# `--jen=KAMENY` 44/0, `--jen=VOXEL` 23/0 (beze změny). Godot `KonceptVoxelKamenyTest` 12/0 (Xvfb :99, llvmpipe). Seed 1: 104 kameny, z toho 10 špičatých (jen y ≤ 2), 14 lavic 2×1. Počet instancí MultiMesh = C# `Rozloz`; druhé `Sestav()` je stejné.

Snímky: `01-ostrov-isometrie.png`, `02-detail-kameny.png`, `03-porovnani-kostky.png`.

### Co vychází

- Boky jsou nastohované sražené kvádry s mezerami, mírným jitterem a vápencovou texturou (vrstvený/lavicový na stranách, masivní na ±Y jako plocha vrstvy). World-space triplanár drží. Spodek má pár podlouhlých špičatých kamenů. Tráva, květy a liány tu nejsou; temeno je holý kámen.
- Srovnání s holými kostkami ze stejných dat ostrova je čitelné (snímek 03).
- Hypotézy o determinismu, špičkách, zahrabaných buňkách a tvaru ostrova (temeno širší než dno) platí, s úpravou pravidla špiček níže.

### Negativa a rozdíl proti malované referenci

- První pravidlo „špičatý, když pod buňkou není soused“ udělalo z ostrova lustr z krápníků (48 špiček z 106, i v y = 6) a schovalo boky, o které Jan žádal. Opraveno: špička jen pro y ≤ 2 (10 kusů). Nález nechávám v PROP, ve finálních snímcích už je oprava.
- Tvary jsou pořád zřetelně procedurální kvádry — mřížka 0,25 m je čitelná. Nejsou tak organické jako ručně malovaný referenční ostrov ani jako GLB z Blenderu (`skala-studie`).
- Spáry jsou tmavé mezery mezi menšími kusy (pozadí scény), ne malované praskliny. I po zvětšení měřítka na 0,94–1,02× buňka temeno trochu „drolí“ a některé mezery jsou širší než spára.
- 8×8×8 (2 m) je malý vzorek; půdorys ostrova je poměrně pravidelný kužel, ne krajina.
- Slučování je 2×1 (lavice), ne 2×2. 2×2 jsme nesrovnávali — na koncept stačilo 2×1.
- Temeno srovnávacích kostek je na snímku pořád velmi světlé; v šikmém pohledu splývají s pásy na bocích horní vrstvy.
- Procedurální textura (Pillow) je měkká a teplá šedá, ale čistší / „CG“ než ručně malovaný tileset.
- Na sražených hranách může triplanár dělat typický chevron (stejné omezení jako u konceptu textury).
