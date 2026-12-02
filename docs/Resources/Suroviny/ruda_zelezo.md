# Surovina: Železná ruda

> Schéma parametrů: [_PARAMETRY.md](_PARAMETRY.md). Stav: **návrh**, čeká na Jana.

Klíč a význam jsou z katalogu těžby T01.

## Parametry

| Parametr | Hodnota (návrh) |
|---|---|
| `Id` | `ruda_zelezo` |
| `Nazev` | železná ruda |
| `TypSuroviny` | `Ruda` |
| `KatalogSurovinaId` | 211 |
| `KatalogMaterialId` | železná ruda (v `materialy.csv` id 9) |
| `JednotkaMnozstvi` | návrh: `kg` |
| `Kusovy` | `false` |
| `Skladovatelne` | ano |
| `Palivo` | ne |
| `score` (katalog) | 25 |

## Vazby

- **Zdroj ve světě:** návrh — žíla nebo výchoz v terénu. V aktuální rovině zdroj není.
- **Nářadí:** typ `krumpac` (návrh). Minimální třída v katalogu materiálů: `zelezo` (tvrdé). Stejný problém prvního nástroje jako u mědi — otevřená otázka.
- **Použití ve výrobě:** tavení s palivem → železo (`dymacka`, operace `tavit`). Další řetězec ve studii: kování, nauhličení / kalení (`kovarna`, `cementovat`) k oceli. To je až pozdější věk.
- **Použití v nářadí a zbraních:** třída `zelezo` a později `ocel`.
- **Palivo:** ve studii tavení železa s uhlím; v první verzi může stačit dřevěné uhlí z `drevo` (`milir`). Není rozhodnuto.

## Otevřené otázky

1. Je železo v první sadě potřeba, nebo stačí měď / bronz?
2. Titanomagnetit `ruda_fe_ti` (212) sloučit se železnou rudou, nebo nechat zvlášť až později?
