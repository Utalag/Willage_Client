# Druh: Dub letní (Quercus robur)

Úroveň: **druh**. Rodič: [Dub](../_PARAMETRY.md). Instance ve světě je tento druh (ne čeleď).

## Identifikace

| Parametr | Hodnota |
|---|---|
| `Id` | `dub_letni` |
| `Nazev` | Dub letní |
| `NazevLatinsky` | Quercus robur |
| `KonceptCs` | `Listnac` (dědí, typický příklad listnáče v konceptu) |

## Dědí

Bukovité / dub: `UzitkovaKategorie = strom`, produkt `drevo`, nářadí `sekera`, základ `PolomerKmeneM` 0,35, fáze a měřítko z říše.

## Přidává

Žádný přepis proti rodu u vizuálu. Výnos dřeva a spon viz pěstování (lesnická podmnožina) níže.

## Příklad instance (koncept vegetace)

`Faze = Dospely`, `Meritko ≈ 1,1`, `YawRad` libovolné, `PolomerKmeneM ≈ 0,39`. Kácení sekerou → `drevo`.


## Výživa jedlé části

Schéma: [Spolecne/Vyziva_PARAMETRY.md](../../../../../../Spolecne/Vyziva_PARAMETRY.md). Zdroje: [ZDROJE.md](../../../../../../ZDROJE.md).

Hlavní produkt je `drevo` (nejedlé). Žalud je možná pozdější potravina / osivo; uvádíme ho jako příklad, kdy **úprava mění jedovatost**.

Hodnoty výživy jsou z USDA *Nuts, acorns, raw* [5] (rod *Quercus*, druh v tabulce není rozlišený — pro dub letní jen orientačně).

### Žalud syrový

| Parametr | Hodnota |
|---|---|
| `JedlaCast` | žalud (jádro) |
| `StavUpravy` | `syrove` |
| `EnergieKJ_100g` | 1619 |
| `EnergieKcal_100g` | 387 |
| `BilkovinyG_100g` | 6,15 |
| `TukyG_100g` | 23,86 |
| `SacharidyG_100g` | 40,75 |
| `JedPritomen` | ano |
| `JedLatka` | třísloviny / polyfenoly [10] |
| `JedZpusob` | syrový žalud je hořký a špatně stravitelný; tradičně se třísloviny snižují vyluhováním ve vodě nebo vařením [10]. Po úpravě (`vyluhovane` / `varene`) lze žalud jíst; zvlášť sada výživových čísel po úpravě zatím není. |
| `Kazivost` | `stredni` (návrh) |
| `Efekty` | prázdné (herní `otrava` u syrového žaludu je otázka, ne rozhodnutí) |

## Pěstování (lesnická podmnožina)

Schéma: [Spolecne/Pestovani_PARAMETRY.md](../../../../../../Spolecne/Pestovani_PARAMETRY.md). Zdroje: [ZDROJE.md](../../../../../../ZDROJE.md). Pole záhonu (výsevek na m² zeleniny) se tu nepoužívají.

| Parametr | Hodnota (přibližně) |
|---|---|
| `Zemina` | lužní ekotyp (hospodářsky hlavní): hlubší, vlhčí, úživná niva / fluvizem, hladina podzemní vody v dosahu kořenů [21]; vazba `hlina`, ne vysychavá mělká půda |
| `Uzivnost` | `stredni` až `vysoka` |
| `RostlinNaM2` | v dospělém českém lužním porostu asi 130–160 cílových dubů/ha (0,013–0,016 / m²) [20]; výsadba je hustší a probírá se (spon výsadby tu bez zdroje neuvádím) |
| `VynosM3Ha` | stojící zásoba lužního porostu (přes 100 let) v porovnávaných českých a chorvatských plochách 500–700 m³/ha [20] |
| `ZpusobMnozeni` | `vysev` (žalud) nebo `sazenice` |
| `DnyDoDospelosti` | mýtní věk v řádu desítek až přes 100 let (plochy ve [20] jsou přes 100 let) — přesnou obmýtní dobu bez dalšího zdroje neuvádím |
| `Zivotnost` | `drevina` |
| `Podnebi` | mírný pás; lužní stanoviště s vlhkostí [21] |
| `PotrebaVody` | `vysoka` u lužního ekotypu (voda v dosahu kořenů, snáší jarní záplavu) [21] |
| `PotrebaSvetla` | světlomilný, jen slabý zástin, k obnově potřebuje uvolnění [21] |
| `SkudciChoroby` | zástupný seznam — bez mechaniky |

