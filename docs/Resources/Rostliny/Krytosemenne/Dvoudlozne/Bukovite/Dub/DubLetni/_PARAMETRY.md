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

Žádný přepis proti rodu. Mesh a konkrétní výnos dřeva podle `Faze` / `Meritko` doplní data, až budou čísla.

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
