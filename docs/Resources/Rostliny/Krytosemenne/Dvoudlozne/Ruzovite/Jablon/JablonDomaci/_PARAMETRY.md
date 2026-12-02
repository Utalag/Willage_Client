# Druh: Jabloň domácí (Malus domestica)

Úroveň: **druh**. Rodič: [Jabloň](../_PARAMETRY.md).

## Identifikace

| Parametr | Hodnota |
|---|---|
| `Id` | `jablon_domaci` |
| `Nazev` | Jabloň domácí |
| `NazevLatinsky` | Malus domestica |

## Dědí

Rod jabloň: značky `strom` + `ovoce`, sklizeň `plody`, kácení `drevo`.

## Přidává

Konkrétní odrůdy (např. sezóna sklizně) jako pole `Odruda` — v první sadě neřešíme. Výnos a `PolomerKmeneM` zatím bez čísla (návrh: menší než dub).

V kódu konceptu tento druh není.


## Výživa jedlé části

Schéma: [Spolecne/Vyziva_PARAMETRY.md](../../../../../../Spolecne/Vyziva_PARAMETRY.md). Zdroje: [ZDROJE.md](../../../../../../ZDROJE.md).

### Dužina (plod, `plody`) — syrová se slupkou [1]

| Parametr | Hodnota |
|---|---|
| `JedlaCast` | dužina plodu (se slupkou, bez jádřince) |
| `StavUpravy` | `syrove` |
| `EnergieKJ_100g` | 218 |
| `EnergieKcal_100g` | 52 |
| `BilkovinyG_100g` | 0,26 |
| `TukyG_100g` | 0,17 |
| `SacharidyG_100g` | 13,81 |
| `VlakninaG_100g` | 2,4 |
| `JedPritomen` | ne (v dužině) [8] |
| `Kazivost` | `vysoka` (návrh) |
| `TrvanlivostDni` | orientačně týdny až měsíce v chladu (herní návrh, ne z USDA) |
| `Efekty` | prázdné (čeká na herní pravidla) |

### Jádra — ne hlavní produkt

| Parametr | Hodnota |
|---|---|
| `JedlaCast` | jádra (semena) |
| `JedPritomen` | ano |
| `JedLatka` | amygdalin (kyanogenní glykosid) [7][8] |
| `JedDavka` | v jádrech různých odrůd asi 1–4 mg amygdalinu na g jádra [7]; běžné snědení jablka s jádřincem se nehodnotí jako významné riziko [8] |
| `JedZpusob` | kyanid se uvolní po rozkousání / poškození pletiva [6]; dužina glykosidy neobsahuje [8] |
| `Efekty` | prázdné |

Tepelná úprava dužiny výživu mění hlavně ztrátou vody; jedovatost dužiny se tím nemění.
