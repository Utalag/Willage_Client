# Druh: Pšenice setá (Triticum aestivum)

Úroveň: **druh**. Rodič: [Pšenice](../_PARAMETRY.md).

## Identifikace

| Parametr | Hodnota |
|---|---|
| `Id` | `psenice_seta` |
| `Nazev` | Pšenice setá |
| `NazevLatinsky` | Triticum aestivum |

## Dědí

`UzitkovaKategorie = obilovina`, produkt `zrno`, pole, srp / kosa, osivo ze sklizně.

## Přidává

Výnos a spon viz pěstování níže. V kódu konceptu druh není. Zda pole potřebuje více stavů než `Sazenice` / `Mlady` / `Dospely` (zoráno, strniště), je otázka u produktu `zrno`.


## Výživa jedlé části

Schéma: [Spolecne/Vyziva_PARAMETRY.md](../../../../../../Spolecne/Vyziva_PARAMETRY.md). Zdroje: [ZDROJE.md](../../../../../../ZDROJE.md).

Zrno, položka USDA *Wheat, hard red winter* [3] (ozimá tvrdá červená pšenice, *T. aestivum* — nejbližší běžný záznam k pšenici seté; čísla se liší podle podmínek).

| Parametr | Hodnota |
|---|---|
| `JedlaCast` | zrno |
| `StavUpravy` | `syrove` (suché zrno) |
| `EnergieKJ_100g` | 1368 |
| `EnergieKcal_100g` | 327 |
| `BilkovinyG_100g` | 12,61 |
| `TukyG_100g` | 1,54 |
| `SacharidyG_100g` | 71,18 |
| `VlakninaG_100g` | 12,2 |
| `JedPritomen` | ne |
| `Kazivost` | `nizka` (návrh; suché zrno) |
| `Skladovani` | sucho |
| `TrvanlivostDni` | orientačně měsíce až roky v suchu (herní návrh) |
| `Efekty` | prázdné |

Mouka a chléb jsou až úpravy / recepty budov; mají jinou vodu a tedy jiné kJ na 100 g.

## Pěstování

Schéma: [Spolecne/Pestovani_PARAMETRY.md](../../../../../../Spolecne/Pestovani_PARAMETRY.md). Zdroje: [ZDROJE.md](../../../../../../ZDROJE.md).

Ozimý a jarní režim bereme jako dva kalendáře **téhož druhu**, ne jako odrůdy.

| Parametr | Hodnota (přibližně) |
|---|---|
| `Zemina` | široké spektrum půd; typicky hlinité až písčitohlinité (`hlina`, příměs `pisek`) — FAO zdůrazňuje rozmanitost stanovišť [11] |
| `Uzivnost` | `stredni` |
| `RostlinNaM2` | 50 až přes 500 rostlin/m²; nižší hustota v sušších oblastech [11] |
| `RozestupRadekM` | typicky 0,15–0,25 [11] |
| `VynosKgM2` | světový průměr (2009) okolo 0,3 kg/m² (3 t/ha) [11]; v mírné Evropě bývá vyšší — místní číslo tu bez dalšího zdroje nedávám |
| `ZpusobMnozeni` | `vysev` (hloubka kolem 5 cm) [11] |
| `DnyDoSklizne` | jarní výsev 100–170 dní; ozim 180–300 dní k zralosti [11] |
| `Zivotnost` | `jednoleta` |
| `Podnebi` | chladnější sezóna, velmi široký areál; ve střední a severní Evropě ozim i jař [11] |
| `MrazuvzdornostC` | některé ozimy v rané fázi až okolo −20 °C; po obrůstání a v květu mráz škodí klasu [11] |
| `DobaVysevu` | ozim na podzim, jař na jaře (nebo podle oblasti i na podzim) [11] |
| `DobaSklizne` | léto v mírném pásu |
| `PotrebaSvetla` | `plne_slunce`; část typů je citlivá na délku dne [11] |
| `StridaniPlodin` | vhodné střídat (návrh; souvislé pšenice po pšenici zdroj v [11] jako pravidlo nerozepisuje) |
| `SkudciChoroby` | zástupný seznam (rzi, fuzária, …) — bez mechaniky |

