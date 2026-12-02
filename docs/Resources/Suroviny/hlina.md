# Surovina: Hlína

> Schéma parametrů: [_PARAMETRY.md](_PARAMETRY.md). Stav: **návrh**, čeká na Jana.

Klíč a význam jsou z katalogu těžby T01.

## Parametry

| Parametr | Hodnota (návrh) |
|---|---|
| `Id` | `hlina` |
| `Nazev` | hlína |
| `TypSuroviny` | `Nerost` |
| `KatalogSurovinaId` | 204 |
| `KatalogMaterialId` | zeminy / hlína v `materialy.csv` (až bude vazba) |
| `JednotkaMnozstvi` | návrh: `m3` nebo `kg` |
| `Kusovy` | `false` |
| `Skladovatelne` | ano |
| `Palivo` | ne |
| `placeable` (katalog) | `dirt` — lze znovu položit jako hlínu |

## Vazby

- **Zdroj ve světě:** návrh — svrchní vrstva terénu, rýč, třída nástroje `ruka`. V aktuální rovině (jedna zelená deska) zdroj není oddělený od „trávy“.
- **Nářadí:** typ `ryc` (návrh), minimální třída `ruka`.
- **Použití ve stavbách:** násyp, podlaha, hliněná stavba, záhon (vazba na [Rostliny](../Rostliny/_PARAMETRY.md) — zelenina a obiloviny potřebují záhon / půdu).
- **Použití ve výrobě:** není totéž co `jil`; hlína je spíš zemina než keramická surovina. Přesné recepty nejsou rozhodnuté.
- **Oddělení od jílu:** v katalogu zvlášť (`hlina` 204, `jil` 203). Držet oddělené.

## Otevřené otázky

1. Lze v první verzi brát hlínu z rovné plochy (odebrat „trávu“), nebo až s vrstvami terénu?
2. Je hlína nutný vstup záhonu, nebo záhon stačí jako stavba / úprava terénu bez spotřeby suroviny?
