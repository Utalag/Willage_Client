# PROP: koncept autotile na voxelech (debug tileset ze znaků)

Větev `koncept-voxel-autotile` (z `koncept-voxel-kameny` `e6904cc`, 2026-11-30). Navazuje na Jan t1134u: hra bude mít **pevnou izometrickou kameru** s omezeným zoomem; místo 3D kamenů chce autotiling (connected textures). Nejdřív debug tileset ze znaků: „zkus to a tile set udělej z asi znaků. Například: X O ' a další znaky.“ Do `docs/sjednoceni/` nic nepatří.

## Co už existuje (znovu použiju)

| Kde | Co | Jak použiju |
|---|---|---|
| `Willage.Koncepty.VoxelSit` | Culled-face 8×8×8, buňka 0,25 m, pořadí rohů stěn | Tvar ostrova / díry; nová síť jen 3 viditelné směry, UV a maska navíc |
| `KamenRozlozeni.Ostrov` | Ostrov (temeno širší, dolů se zužuje) | Výchozí tvar + schody a díry, aby vyšlo víc masek 0–15 |
| `CameraRig` | Orbitální perspektiva | **Nepřeberu** — nová pevná ortografická iso kamera (úhel zamčený, jen zoom) |
| `voxel_triplanar` / kameny | World-space triplanár, 3D tvary | Nehodí se; nový shader bere `Texture2DArray` a id dlaždice z atributu vrcholu |

## Cíl

1. Data 8×8×8: ostrov, plus díry a schody, aby vzniklo hodně sousedských případů.
2. Pevná izometrická kamera (ortografická, klasický iso úhel ~35,264° / azimut 45°). Zoom v omezeném rozsahu. Stavím jen 3 stěny přivrácené ke kameře: **+Y** (temeno), **+X** a **+Z** (boky). Ostatní směry se kulí.
3. Autotile: pro každou viditelnou stěnu 4bitová maska (0–15) z in-plane ortogonálních sousedů, kteří mají taky obnaženou stěnu **stejného směru**. Bity v UV rámu stěny: 0 = +U, 1 = +V, 2 = −U, 3 = −V.
4. Debug tileset ze znaků: 16 dlaždic, každá jiný znak (`'` `>` `^` `7` `<` `O` `+` `T` `v` `L` `|` `J` `=` `U` `*` `X` — včetně Janových X, O, '). Na hranách **bez** souseda je malá značka (vizuální kontrola masky). V rohu číslo masky. Jiný odstín pozadí podle směru stěny (temeno / levý bok +Z / pravý bok +X). `Texture2DArray`, id dlaždice jako atribut vrcholu, shader vybere vrstvu.
5. Interaktivita: klik a klávesy přidávají / odebírají buňky. Po změně přepočítám masky jen u dotčené buňky a sousedů a přestavím síť.
6. Volitelně: pod spodkem buňky bez souseda dole karta otočená ke kameře (alfa znak, vyšší než buňka) — zástupce budoucích „krápníkových“ karet.
7. C# testy: všech 16 masek, přepočet sousedů po přidání/odebrání, determinismus. Godot test. Snímky: iso celek, detail, před/po odebrání buněk.

Varianta 8bit / 47 dlaždic (diagonály, blob) v tomto konceptu **nedělám**: 47 zřetelných znaků by debug tileset znepřehlednilo. 4bit / 16 musí fungovat; 47 lze doplnit později se skutečnou texturou.

## Hypotézy

| Test | Očekávání |
|---|---|
| každý bit 0–15 samostatně (umělá konfigurace) | `Maska4` vrátí přesně tu hodnotu |
| plná kostka, temeno | vnitřní +Y sousedí ze všech 4 stran → maska 15; hrana 1–2 bity; roh méně |
| přidání / odebrání buňky | změní se masky jen u dotčené buňky a ortogonálních sousedů, ne u vzdálené buňky |
| stejná data dvakrát | stejné masky i síť (bitově) |
| skryté stěny (−X, −Y, −Z, zakryté +X/+Y/+Z) | v síti nejsou |
| Godot | ortografická kamera, 16 glyphů čitelných, odstíny směrů, snímky pod Xvfb |

## Rizika

- Ortografické iso na llvmpipe může mít jemný z-fighting na styku stěn; trochu posunu stěny po normále.
- Znaky v defaultním fontu Pillow nemusí být stejně tlusté — důležité je, aby byly navzájem odlišné a číslo masky čitelné.
- 8×8×8 ostrov nemusí pokrýt všech 16 masek; všech 16 ověřím umělými konfiguracemi, ostrov je na pohled.
- Klik ve 3D na iso karto/stěny může být nepřesný u hran — zaznamenám, když to bude lagat.

## Výsledky

*(doplním po implementaci, včetně negativních nálezů.)*
