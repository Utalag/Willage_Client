# Surovina: Měděná ruda

> Schéma parametrů: [_PARAMETRY.md](_PARAMETRY.md). Stav: **návrh**, čeká na Jana.

Klíč a význam jsou z katalogu těžby T01. Další rudy mimo první sadu viz [_PARAMETRY.md](_PARAMETRY.md).

## Parametry

| Parametr | Hodnota (návrh) |
|---|---|
| `Id` | `ruda_med` |
| `Nazev` | měděná ruda |
| `TypSuroviny` | `Ruda` |
| `KatalogSurovinaId` | 210 |
| `KatalogMaterialId` | měděná ruda (v `materialy.csv` id 8) |
| `JednotkaMnozstvi` | návrh: `kg` |
| `Kusovy` | `false` |
| `Skladovatelne` | ano |
| `Palivo` | ne |
| `score` (katalog) | 40 (vzácnost / hodnota ve studii, ne herní cena) |

## Vazby

- **Zdroj ve světě:** návrh — žíla nebo výchoz v terénu. V aktuální rovině zdroj není. Ve studii těžby se ruda z buňky uvolní těžbou; určení suroviny může chtít Mineralogii (otevřená otázka u skupiny).
- **Nářadí:** typ `krumpac` (návrh). Minimální třída u měděné rudy v katalogu materiálů: `bronz` (ve studii „nástroj bronz“). To je kruhová závislost pro první kov — otevřená otázka.
- **Použití ve výrobě:** tavení → měď (`kelimek` / `dymacka`, operace `tavit`). Měď a později bronz odemykají třídu nářadí `bronz` a jednoduché [zbraně](../Zbrane/_PARAMETRY.md).
- **Použití ve stavbách:** přímo jako ruda typicky ne; až kov do kování a výbavy.
- **Palivo tavení:** produkt rostlin `drevo` (později dřevěné uhlí z milíře), ne tato surovina.

## Otevřené otázky

1. Jak se získá první měď, když katalog u téhle rudy uvádí nástroj třídy `bronz`? Stačí na první výchoz `kamen`?
2. Taví se v první verzi, nebo stačí surová ruda jako předmět bez kovu?
