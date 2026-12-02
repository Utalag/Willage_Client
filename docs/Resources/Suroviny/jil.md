# Surovina: Jíl

> Schéma parametrů: [_PARAMETRY.md](_PARAMETRY.md). Stav: **návrh**, čeká na Jana.

Klíč a význam jsou z katalogu těžby T01. Od `hlina` je oddělený.

## Parametry

| Parametr | Hodnota (návrh) |
|---|---|
| `Id` | `jil` |
| `Nazev` | jíl |
| `TypSuroviny` | `Nerost` |
| `KatalogSurovinaId` | 203 |
| `KatalogMaterialId` | ložiskový jíl (v `materialy.csv` id 12) a další jílovité horniny |
| `JednotkaMnozstvi` | návrh: `m3` nebo `kg` |
| `Kusovy` | `false` |
| `Skladovatelne` | ano |
| `Palivo` | ne |
| `placeable` (katalog) | `clay` |

## Vazby

- **Zdroj ve světě:** návrh — ložisko jílu v terénu, později i břeh. Nářadí třídy `ruka`. V aktuální rovině zdroj není.
- **Nářadí:** typ `ryc` (návrh), minimální třída `ruka`.
- **Použití ve stavbách / výrobě:** cihly (`cihelna`, operace `palit_cihly`), keramika (`pec_hrncirska`, `palit_keramiku`), později i příměs ve slínku / cementu (`pec_cement`). Identifikátory zařízení jsou ze `tezba-studie/navrhy/zarizeni.md`.
- **Souvislost s rostlinami:** květináč / keramika je pozdější výrobek, ne produkt rostliny.

## Otevřené otázky

1. Je jíl v první verzi potřeba (cihly, nádoby), nebo stačí dřevo a kámen?
2. Má ložiskový jíl (katalog materiálů, „jen ze serveru“ u gen-v3) jiný herní výnos než běžný jíl?
