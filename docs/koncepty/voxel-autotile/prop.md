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

Zaznamenáno 2026-11-30 (Europe/Prague). Větev `koncept-voxel-autotile`.

Testy: C# `--jen=AUTOTILE` 77/0, `--jen=VOXEL` 23/0, `--jen=KAMENY` 44/0. Godot `KonceptVoxelAutotileTest` 32/0 (Xvfb :99, llvmpipe). Ostrov seed 1: 123 viditelných stěn, 40 karet, **všech 16 masek** je na ostrově s dírami vidět.

Snímky: `01-iso-celek.png`, `02-detail-znaky.png`, `03-pred-odebranim.png`, `04-po-odebrani.png`. Atlas znaků: `godot-prototyp/nastroje/koncepty/voxel-autotile/glyphs/atlas-16.png`.

### Co vychází

- Pevná ortografická iso kamera (45° / 35,264°), zoom jen v rozsahu 2–8. Staví se jen +Y / +X / +Z. Temeno je teplé, pravý bok modrý, levý růžový.
- 4bit autotile sedí: umělá konfigurace všech 16 masek, plná kostka (střed temene 15, roh 3). Znaky X, O, T, L, U… jsou v detailu čitelné; červené značky jsou na hranách **bez** souseda (obrys, díra) a mezi spojenými stěnami stejného směru ne.
- Interaktivita: LMB odebírá, RMB přidá na vnější stranu stěny, R reset, H karty, kolečko zoom. Po odebrání 6 buněk se síť a masky změní (snímky 03→04).
- Determinismus sítě i masek platí.

### Negativa a opravy

- První `PrepoctiOkoli` bralo jen 6 stěnových sousedů. Odebrání (x,y,z) obnaží stěnu (x,y−1,z) a tím změní in-plane masku **hranového** souseda (x±1,y−1,z). Na ostrově to udělalo 2 neshody proti plnému přepočtu. Opraveno (6 + 12 hranových sousedů), přidaná regrese. V PROP nechávám jako nález.
- Karty pod spodkem jsou v síti (40 kusů, vrcholy až y ≈ −0,39 m), ale na snímcích skoro nejsou vidět — pravděpodobně vrstva 16 v `Texture2DArray` nebo hloubka / překrytí boky. Zástupce „krápníků“ tedy v konceptu existuje datově, ne vizuálně spolehlivě.
- Apostrof (maska 0) v DejaVu Sans Bold vypadá jako tlustá čárka / patka, ne jako typografické `'`.
- Varianta 8bit / 47 dlaždic není (záměrně, znaky by se pletly).
- Klik myší v Godot testu neověřuju (headless bez kurzoru); přepočet jde přes API `OdeberBunky`. Klik na hraně dvou stěn může trefit tu bližší — na ostrově to Jan uvidí sám.
- Mezi dlaždicemi je tenká spára (1 px rámeček glyphu), ne z-fighting. Na skutečné textuře bude potřeba bezšvý atlas.
