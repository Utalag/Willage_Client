# PROP: herní koncept – plocha, vegetace (a postava / vzdálenost)

Větev `koncept-hra-vegetace` (2026-12-01). Jan 22:10: geologii necháme rozpracovanou, jdeme na hru; entita pro terén, jedna vrstva, zatím rovná plocha; objekty nad terénem; kopání a vrstvy pod terénem vynechat; začít stromy a vegetací. 22:11: přidat postavu se základním pohybem a omezenou vykreslovací vzdálenost. 22:12: Jan chce v Godotu věci dělat částečně sám — scénu mu neskládat celou, místo toho návod v editoru. 22:13: pořadí práce: 1) herní plocha + iso kamera, 2) vegetace, teprve potom 3) postava, 4) vykreslovací vzdálenost. První dva kroky jsou priorita.

Základ větve: `koncept-iso-barvy-vrstev` (`95c0cc0`), ne holý `main`. **Zdůvodnění:** `origin/main` je pořád `cd7bbe4`. Na větvi barev už je `IsoKamera` (ortho 45° / 35,264°, nastavitelný rozsah zoomu pro velkou plochu). Generátor a vzhled vrstev do tohoto konceptu nepatří; znovu použiju jen kameru a myšlenku oddělení dat od zobrazení.

Do `docs/sjednoceni/` nic nepatří.

## Co už existuje (znovu použiju)

| Kde | Co | Jak použiju |
|---|---|---|
| `IsoKamera` | Pevná ortho iso, omezený zoom jako vlastnost | Stejný úhel; rozsah zoomu pro plochu stovek metrů (konstanty 2–8 pro malé koncepty nechám) |
| `godot-prototyp/scripts/veg.gd` + `veg_render.gd` | Druhy (listnáč, jehličnan, keř, květiny…), determinismus ze seedu, MultiMesh, .glb z Blenderu | Jen inspirace a volitelně existující `assets/listnac.glb`, `jehlicnan.glb`, `ker.glb`. Nový C# model dat je zdroj pravdy, GDScript se nepřepisuje ani na něj nenavazuju. |
| Studie `trava-studie` (varianta C schválená 17. 11.) | Husté trsy MultiMesh, vítr, stopa | Pro tento koncept je to zbytečně těžké (hustá louka, shader). Trávu/květiny dám jako řídké objekty nad plochou, ne jako koberec. |
| `BarvyVrstev` id 1 | Zelená trávy `#569c40` | Výchozí barva rovné plochy (Jan může v editoru vyměnit za texturu) |
| Terénní entita v C# | **Není** | Nové `ITeren` + `TerenRovina` (jedna vrstva, konstantní výška), ať šla později nahradit generátorem |

Rostliny, cesty a stavby už v devlogu mají být samostatná vrstva nad terénem — tento koncept to drží.

## Cíl (rozsah této větve)

1. C# základ bez závislosti na Godotu: `ITeren` / `TerenRovina`, data vegetace (druh, pozice, měřítko, yaw, růstová fáze) a deterministické rozmístění ze seedu (rozptyl, shluky, minimální vzdálenosti).
2. Tenké C# skripty do Godotu, které Jan **sám připojí** podle návodu: rovná plocha, iso kamera, MultiMesh vegetace. Scénu mu celou neskládám. Referenční scéna jen v `…/reference/` — ověření, že návod funguje, a snímky.
3. Návod `docs/koncepty/hra-vegetace/NAVOD.md` v češtině pro začátečníka v Godot .NET, po krocích v pořadí: plocha → kamera → vegetace (pak postava, pak vzdálenost).
4. Priorita: kroky 1 a 2 dotáhnout (plocha + kamera + vegetace, testy, snímky). Postava (WASD v iso osách, klik na cíl, kolize s kmeny, kamera sleduje) a vykreslovací vzdálenost (chunky, vzdálenost z výseku při max. zoomu, měření FPS) — C# logika, pokud stihnu; jinak do Dalších kroků a do návodu jako pozdější kapitoly.

## Hypotézy

| Test | Očekávání |
|---|---|
| `TerenRovina` | konstantní výška na celé ploše, `JeNaPlose` uvnitř/vně, rozměry v metrech |
| stejný seed + stejný terén | stejný seznam rostlin (druh, pozice, měřítko, yaw, fáze) |
| jiný seed | jiné rozmístění |
| rozestupy | dva stromy (listnáč/jehličnan) ne blíž než min. vzdálenost kmene; keře a květiny mají vlastní minimum |
| shluky | část stromů je ve skupinách (ne čistě náhodný rozptyl po celé ploše) |
| všechny zadané druhy | v rozmístění jsou zastoupené |
| kamera (referenční scéna) | ortografická, 45° / 35,264°, zoom oříznutý |

## Rizika

- Existující `.glb` mají víc materiálů na jeden mesh — MultiMesh to nemá rád. Procedurální low-poly s vertex barvou je spolehlivější; .glb nechám jako volitelnou výměnu v návodu.
- Hustá tráva ze studie C je na velkou plochu drahá a mimo „objekty nad terénem“.
- Referenční scéna vs. návod se můžou rozejet, pokud skripty budou vyžadovat uzly, které návod nepopíše. Návod píšu podle toho, co skripty opravdu dělají, a ověřím ho sestavením reference.
- llvmpipe na boxu podhodnotí FPS.

## Výsledky

Priorita (kroky 1 a 2) je hotová. Scénu Jan skládá podle `NAVOD.md`. Referenční scéna a snímky ověřují, že návod sedí.

### Co vyšlo

- C# bez Godotu: `ITeren` + `TerenRovina` (výchozí 256 × 256 m, dvě pole 128 m, konstantní výška), `Rostlina` (druh, X/Y/Z, měřítko, yaw, fáze sazenice/mladý/dospělý), `VegetaceRozlozeni` (shluky stromů, solitéry, keře, záhony květin, min. vzdálenosti, determinismus ze seedu vlastním RNG).
- Tenké Godot skripty k připojení: `TerenPlocha.cs`, `VegetaceVrstva.cs` (MultiMesh, procedurální low-poly), znovu použitá `IsoKamera`.
- Návod v češtině: kroky 1 plocha, 2 kamera, 3 vegetace; 4 postava a 5 vzdálenost jen jako výhled.
- Seed 1 na 256 × 256 m: **920** rostlin — 81 listnáčů, 55 jehličnanů, 280 keřů, 504 květin.
- FPS referenční scény na boxu (llvmpipe): **Engine.FPS 49–74**. Smyčka `ProcessFrame` bez vsync zase nadsazuje (~700+), nepoužívat. 920 instancí ve 4 MultiMesh je lehké.
- Testy: C# `--jen=HRAVEG` 24/0, Godot `KonceptHraVegetaceTest` 14/0 (síť ve scéně = C# data).
- Snímky: `01-plocha-kamera.png`, `02-vegetace-celek.png`, `03-vegetace-detail.png`.

### Co čeká (Další kroky)

- Postava (kapsle/low-poly), WASD v iso osách, klik na cíl, kolize s kmeny, kamera za postavou — C# logika i kapitola 4 návodu.
- Vykreslovací vzdálenost (chunky, vzdálenost z výseku při max. zoomu, měření instancí) — kapitola 5, k tomu případně větší plocha.

### Negativní nálezy

- Plocha je jednolitá barva `#569c40`, bez textury trávy (v návodu je to ke změně v inspektoru).
- Procedurální koruny jsou osmistěny: z izometrie trochu „krystal / houba“, na překryvu korun jsou světlé švy (z-fight). Existující `.glb` (víc materiálů) do MultiMesh nepůjdou jen tak — v návodu jsou jako volitelná pozdější výměna.
- V celku 256 m jsou kvítky a keře drobné; shluky stromů jsou ale čitelné.
- Hustá louka ze studie trávy C sem nešla (mimo „objekty nad terénem“, na 256 m drahá).
- Postava a ořez vzdálenosti v této větvi ještě nejsou (záměrně až po ploše a vegetaci).
