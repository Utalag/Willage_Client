# Surovina: Písek

> Schéma parametrů: [_PARAMETRY.md](_PARAMETRY.md). Stav: **návrh**, čeká na Jana.

Klíč a význam jsou z katalogu těžby T01. Křemenný písek (`kremenny_pisek`, id 218) je zvlášť a do první sady ho nedáváme.

## Parametry

| Parametr | Hodnota (návrh) |
|---|---|
| `Id` | `pisek` |
| `Nazev` | písek |
| `TypSuroviny` | `Nerost` |
| `KatalogSurovinaId` | 202 |
| `KatalogMaterialId` | písek / spraš / pískovec podle katalogu materiálů |
| `JednotkaMnozstvi` | návrh: `m3` nebo `kg` |
| `Kusovy` | `false` |
| `Skladovatelne` | ano |
| `Palivo` | ne |
| `placeable` (katalog) | `sand` |

## Vazby

- **Zdroj ve světě:** návrh — písčitý povrch, břeh, později pískovec po drcení. V aktuální rovině zdroj není.
- **Nářadí:** typ `ryc` (návrh), minimální třída `ruka` (sypké).
- **Použití ve stavbách:** malta a omítka (`dilna_zednicka`; v katalogu výroby: hašené vápno + `pisek` + `voda`). Výplň, cesty, sklo až s `kremenny_pisek` / sklářskou pecí — to je pozdější řetězec.
- **Použití v nářadí:** přímo typicky ne; jde do stavebních receptů.

## Otevřené otázky

1. Stačí v první verzi jeden `pisek`, a `kremenny_pisek` až ke sklu?
2. Má se písek dát sbírat bez kopání (příbřežní objekt / plocha), nebo až s terénem?
