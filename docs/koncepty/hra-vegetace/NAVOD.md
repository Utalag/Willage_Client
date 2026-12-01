# Návod: herní plocha a vegetace v Godotu

Tento návod je pro tebe, Jene. Scénu skládáš **sám v editoru**. Já připravil C# skripty a data; referenční scénu (`godot-prototyp/nastroje/koncepty/hra-vegetace/reference/`) nepoužívej jako „hotovou hru“ — je jen k ověření, že tyhle kroky opravdu fungují.

Godot 4.7.2 .NET, projekt `godot-prototyp`. Pracovní kopie: `C:\dev\Willage_Client`, větev `koncept-hra-vegetace`.

Pořadí: **1) plocha, 2) izometrická kamera, 3) vegetace**. Postava a vykreslovací vzdálenost přijdou jako další kapitoly.

## Než začneš

1. V PowerShellu:

```powershell
cd C:\dev\Willage_Client
git fetch origin
git switch koncept-hra-vegetace
git pull
cd godot-prototyp
dotnet build
```

2. Otevři projekt v Godotu (ne celý repozitář, ale složku `godot-prototyp`):

```powershell
& "C:\Users\krejc\OneDrive\Desktop\Godot_v4.7.2-stable_mono_win64\Godot_v4.7.2-stable_mono_win64.exe" --path .
```

Počkej, až Godot sestaví C# (spodní panel, Build). Když skripty v inspektoru „nejdou vybrat“, znovu `dotnet build` a v Godotu **Projekt / Project → Reload Current Project**.

V menu můžeš mít češtinu nebo angličtinu. U příkazů uvádím obojí.

---

## Krok 1 — Nová scéna a rovná plocha

Cíl: zelená rovina 256 × 256 m (dva bloky 128 m), jedna vrstva, žádné kopce.

1. **Scéna → Nová scéna** (Scene → New Scene). Zvol **3D scéna**.
2. Kořenový uzel (teď se jmenuje `Node3D`) přejmenuj na `HraVegetace` (dvojklik na název ve stromu vlevo, nebo v inspektoru nahoře).
3. Ulož scénu: **Scéna → Uložit** do
   `res://nastroje/koncepty/hra-vegetace/HraVegetace.tscn`
   (složku `hra-vegetace` klidně vytvoř; **nedávej** ji do podsložky `reference/`).
4. Přidej dítě kořene: pravý klik na `HraVegetace` → **Přidat dítě / Add Child Node** → vyhledej `WorldEnvironment`. Pojmenuj ho `Prostredi`.
   - V inspektoru u `Environment` klikni na **[prázdné] → New Environment**.
   - Uvnitř: **Background → Mode = Custom Color** (režim 1 / Color).
   - **Color** nastav na světle modrou, např. `#9ec7eb` (nebe, ať je od trávy poznat).
   - **Ambient Light → Source = Color**, barva bílá, **Energy = 1**.
5. Znovu dítě kořene: `DirectionalLight3D`, pojmenuj `Svetlo`.
   - V 3D pohledu ho můžeš natočit (šípy), nebo v inspektoru **Transform → Rotation** zhruba `-50, 45, 0`.
   - **Light → Energy = 0,7**. (Plocha je kreslená bez stínu, světlo je spíš „aby scéna nebyla prázdná“.)
6. Dítě kořene: `MeshInstance3D`, pojmenuj přesně **`Teren`** (tento název později použije vegetace).
7. U uzlu `Teren` v inspektoru najdi pole **Script**. Klikni na prázdný skript / šipku → **Načíst / Load** a vyber
   `res://scripts/cs/Koncepty/HraVegetace/TerenPlocha.cs`
8. Po připojení skriptu se v inspektoru objeví vlastnosti:
   - **Sirka M** = `256`
   - **Delka M** = `256`
   - **Vyska M** = `0`
   - **Barva** = zelená trávy `#569c40` (už je předvyplněná)
9. Transform uzlu `Teren` nech na **pozici (0, 0, 0)**, rotace 0, měřítko 1. Roh plochy je v počátku, plocha roste do +X a +Z.
10. Spusť **tuhle scénu**: **F6** (Run Current Scene), ne F5 (to by spustilo hlavní `main.tscn`).

**Jak poznáš, že to funguje:** ve 3D editoru (a po F6) vidíš velkou zelenou desku. Když v editoru přepneš pohled (horní lišta 3D, nebo klávesa k přepnutí kamery editoru) a oddálíš, deska je čtverec.

**Zkus změnit:** barvu trávy v inspektoru na žlutější; `SirkaM` na `128` a znovu F6 — deska musí být menší. Pak vrať 256, ať sedí další kroky.

---

## Krok 2 — Pevná izometrická kamera

Cíl: ortografická kamera pod úhlem 45° / 35,264°, jen zoom kolečkem (žádné volné otáčení).

1. Dítě kořene `HraVegetace`: prázdný `Node3D`, pojmenuj **`IsoKamera`**.
2. Připoj skript
   `res://scripts/cs/Koncepty/Voxel/IsoKamera.cs`
   (už existuje z předchozího konceptu; úhel je v něm zamčený).
3. V inspektoru nastav přesně:
   - **Zoom** = `200`  (celek celé 256 m plochy)
   - **Cil** = `128, 1, 128`  (střed plochy, kousek nad trávou)
   - **Zoom Minimum** = `25`
   - **Zoom Maximum** = `240`
   - **Vzdalenost Kamery** = `500`
   - **Daleko** (Far) = `1200`
4. Uzel `IsoKamera` nech na pozici (0, 0, 0). Skript si kameru (dítě `Kamera`) vytvoří sám při spuštění. V editoru ji ještě nevidíš — to je v pořádku.
5. F6.

**Jak poznáš, že to funguje:** po spuštění vidíš plochu **šikmo z rohu** (izometrie), ne zepředu. Kolečkem myši se přibližuješ a oddaluješ, ale plocha se **neotáčí**. Když zajedeš zoom na doraz, dál už se nehýbe.

**Zkus změnit:** `Zoom` na `60` a F6 — uvidíš jen výřez středu. Vrať `200`. `Cil` posuň na `40, 1, 40` — pohled pojede k rohu plochy.

Když po F6 vidíš černou obrazovku: `Daleko` je moc malé, nebo `Cil` je mimo plochu. Zkontroluj hodnoty z bodu 3.

---

## Krok 3 — Stromy a vegetace (MultiMesh)

Cíl: na ploše rostou listnáče, jehličnany, keře a květiny. Data se spočítají v C# ze seedu, vykreslení je MultiMesh (jeden typ = jeden draw call).

1. Dítě kořene: prázdný `Node3D`, pojmenuj **`Vegetace`**.
2. Připoj skript
   `res://scripts/cs/Koncepty/HraVegetace/VegetaceVrstva.cs`
3. V inspektoru:
   - **Teren Cesta** = `../Teren`  (relativa k uzlu Vegetace; když jsi `Teren` pojmenoval jinak, uprav)
   - **Seed** = `1`
   - **Viditelna** = zapnuto
4. Ve stromu scény ať je `Teren` **nad** `Vegetace` (pořadí sourozenců). Když je vegetace výš, při prvním snímku ještě nemusí existovat model terénu — skript si to umí opravit, ale pořadí `Teren` pak `Vegetace` je čistší.
5. F6. První spuštění může vteřinu trvat (skládání sítě).

**Jak poznáš, že to funguje:** na zelené desce jsou skupiny stromů (širší zelené koruny = listnáč, špičaté = jehličnan), nižší keře a růžové kvítky v záhonech. Při stejném seedu `1` je rozložení **vždy stejné**. Stromy nejsou nalepené na sebe.

**Zkus změnit:**

- `Seed` na `2` a F6 — les se přeskupí.
- Vrať seed `1` — musí vypadat jako poprvé.
- V 3D editoru po spuštění (nebo v běžící hře) zoom kolečkem k jednomu shluku.

Meshe jsou záměrně jednoduché (low-poly, „cute“), ne z Blenderu. V `godot-prototyp/assets/` leží `listnac.glb`, `jehlicnan.glb` a `ker.glb` — můžeš je později zkusit podstrčit místo procedurálních, ale teď to není potřeba (více materiálů na jeden `.glb` se s MultiMesh nesnáší dobře).

---

## Krok 4 — Postava a pohyb (zatím připravené v plánu)

Ještě není v návodu jako hotový skript k připojení. Až bude, přidáme:

- jednoduchou postavičku (kapsle / low-poly),
- WASD přepočítané do izometrických os (a/nebo klik na cíl),
- kolizi s kmeny,
- iso kamera pojede za postavou.

Data pohybu půjdou zase v C# odděleně od zobrazení. Do té doby scénu z kroků 1–3 neměň, jen si ji ulož.

## Krok 5 — Vykreslovací vzdálenost (zatím v plánu)

Až bude plocha ještě větší a přibude postava, vegetace se bude kreslit jen v okruhu kolem kamery (chunky, MultiMesh po čtvercích). Vzdálenost nastavíme podle toho, co je při **největším přiblížení** ještě v záběru iso kamery. Teď je 256 × 256 m a všechny rostliny se kreslí najednou — na tenhle koncept to stačí.

---

## Když něco nefunguje

| Problém | Co zkontrolovat |
|---|---|
| Skript nejde vybrat / je „nezkompilovaný“ | `dotnet build` ve `godot-prototyp`, reload projektu |
| Černá obrazovka po F6 | hodnoty kamery z kroku 2, spouštíš F6 (aktuální scéna) |
| Plocha je, stromy ne | název uzlu `Teren`, `Teren Cesta` = `../Teren`, seed, výstup v debuggeru |
| Plocha je bokem nebo ve vzduchu | transform `Teren` je (0,0,0), `VyskaM = 0` |
| F5 otevírá starou ostrovní scénu | to je `main.tscn`; na tuhle práci používej F6 |

C# testy dat (bez editoru):

```powershell
cd C:\dev\Willage_Client\cs\Willage.Gen.Testy
dotnet run -c Release -- --jen=HRAVEG
```
