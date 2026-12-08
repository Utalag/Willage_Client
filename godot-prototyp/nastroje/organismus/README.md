# Ladící scéna organismů (před M06)

Samostatná scéna pro vizuální ladění budoucí simulace bytostí. **Není napojená** na `Willage.Organism` ani na autoload jádra — pouze ukazuje tvar UI a vrstev nad pevnými vzorkovými daty.

## Umístění ve stromu projektu

Složka je pod `godot-prototyp/nastroje/organismus/`, stejně jako `nastroje/GeneratorSveta.tscn` a `nastroje/testy/*` — jde o nástrojovou / ladící scénu mimo hlavní `main.tscn`, bez změny běžné hry.

## Spuštění

Z kořene repozitáře (Godot 4.7.2 mono):

```bash
Godot_mono --path godot-prototyp res://nastroje/organismus/OrganismusLadiciScena.tscn
```

Headless kontrola načtení (když je Godot v PATH):

```bash
Godot_mono --headless --path godot-prototyp res://nastroje/organismus/OrganismusLadiciScena.tscn --quit-after 30
```

V editoru: **Projekt → Spustit** s touto scénou jako aktivní, nebo ji otevřít a stisknout F6 (aktuální scéna).

## Obsah scény

| Prvek | Popis |
|-------|--------|
| Bytosti | Kapsle: laň, zajíc, vlk, člověk, skřet, liška, sova, medvěd — odlišná barva a `Label3D`; každá nese jiný ze 8 směrů kompasu |
| Terén | Čtyři dílčí plochy (tráva, hlína, kámen, voda/bahno) |
| Kamera | Orbit, zoom kolečkem, posun WASD / tažením |
| Vrstvy | Zapínání v panelu vlevo nahoře |

### Debug vrstvy (vzorková data)

1. **Zrak** — průhledná výseč (kužel v ose těla / `VisionYawRad`)
2. **Sluch** — fialový kruh (`HearingRadius`)
3. **Čich** — hnědý kruh (`SmellRadius`)
4. **Pozornost** — kruh u nohou: Calm / Suspicious / Detected (zelená / oranžová / červená)
5. **Směr** — šipka podle `CompassHeading8` (8 směrů kompasu; ukázkový vzorek pokrývá všech 8)

## Konvence směru (stejná jako M05)

`CompassHeading8.North = 0` směřuje **+Z**; index roste po směru hodinových ručiček (pohled shora). Východ je +X, jih −Z, západ −X. Šipka, výseč zraku i `BodyYawRad` / `VisionYawRad` z toho vycházejí. Godot točí `Rotation.Y` proti směru hodin, proto je yaw = −úhel M05 (`HeadingToGodotYawRad`).

## Rozhraní pro napojení po M06

Soubor `OrganismDebugViewData.cs`:

- `CreatureDebugView`, `OrganismSenseDebugView` — struktury pro vykreslení
- `AttentionPhase`, `CompassHeading8` — výčty stavů
- `IOrganismDebugViewSource` — zdroj dat pro `OrganismusDebugOverlay.Refresh(...)`
- `HardcodedOrganismDebugSample` — dnešní pevná data (8 bytostí, záznam vnímání na každý ze 8 směrů kompasu)

Po modulu M06 stačí dodat implementaci `IOrganismDebugViewSource` (most z facade organismu), v kořeni scény nebo autoloadu volat `GetNode<OrganismusDebugOverlay>("DebugOverlay").Refresh(zdroj)` každý snímek nebo po změně stavu. Kód organismu do této složky netahat.

## Ovládání kamery

- **Kolečko** — přiblížení / oddálení  
- **Prostřední nebo pravé tlačítko + tažení** — orbit  
- **WASD / šipky** — posun středu zájmu  
