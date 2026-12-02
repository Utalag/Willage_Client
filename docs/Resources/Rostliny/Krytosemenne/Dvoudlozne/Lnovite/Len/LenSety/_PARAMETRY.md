# Druh: Len setý (Linum usitatissimum)

Úroveň: **druh**. Rodič: [Len](../_PARAMETRY.md).

## Identifikace

| Parametr | Hodnota |
|---|---|
| `Id` | `len_sety` |
| `Nazev` | Len setý |
| `NazevLatinsky` | Linum usitatissimum |

## Dědí

`UzitkovaKategorie = technicka`, produkt `vlakna`, pěstování na záhonu / poli.

## Přidává

Zpracování po sklizni (máčení, vochlování) může být krok nebo budova — druh to zatím nepřepisuje; otázka zůstává u produktu `vlakna`. Vedlejší semeno / olej do první sady nepatří. V kódu konceptu druh není.


## Výživa jedlé části

Schéma: [Spolecne/Vyziva_PARAMETRY.md](../../../../../../Spolecne/Vyziva_PARAMETRY.md). Zdroje: [ZDROJE.md](../../../../../../ZDROJE.md).

Hlavní produkt druhu je `vlakna` (nejedlé jako jídlo). Jedlá část je **semeno**, v první sadě produktů jen jako vedlejší zmínka.

### Semeno — syrové [4]

| Parametr | Hodnota |
|---|---|
| `JedlaCast` | semeno |
| `StavUpravy` | `syrove` (celé semeno) |
| `EnergieKJ_100g` | 2234 |
| `EnergieKcal_100g` | 534 |
| `BilkovinyG_100g` | 18,29 |
| `TukyG_100g` | 42,16 |
| `SacharidyG_100g` | 28,88 |
| `VlakninaG_100g` | 27,3 |
| `JedPritomen` | ano (kyanogenní glykosidy) [6] |
| `JedLatka` | kyanogenní glykosidy (lněné semeno / linseed v posouzení EFSA) [6] |
| `JedZpusob` | kyanid se uvolní po poškození pletiva; u lnu je dostupnost nižší než u hořkých mandlí [6]. U mletého semene konzumovaného syrového je dostupnost HCN vyšší než u celých semen nebo po tepelné úpravě [9]. |
| `Kazivost` | `stredni` (návrh; vysoký podíl tuku, žluknutí) |
| `Efekty` | prázdné |

`vlakna` jako textilní produkt výživu nemá.

## Pěstování

Schéma: [Spolecne/Pestovani_PARAMETRY.md](../../../../../../Spolecne/Pestovani_PARAMETRY.md). Zdroje: [ZDROJE.md](../../../../../../ZDROJE.md). Údaje níž jsou především pro **přadný len** (hustý porost, vlákno); olejný len se seje řidčeji [16].

| Parametr | Hodnota (přibližně) |
|---|---|
| `Zemina` | jemná, nekohoutkovatá, vlhká příprava; spíš hlinitá než čistý písek [16] |
| `Uzivnost` | `stredni` (přadný len nesnáší přemíru dusíku — kvalita vlákna; návrh podle pěstitelské praxe, hlavní čísla jsou spon a výnos) |
| `RostlinNaM2` | přadný len 1 800–3 300 rostlin/m² [16] |
| `RozestupRadekM` | 0,06–0,15 [16] |
| `VysevekNaM2` | 80–110 kg/ha do řádků, až 150 kg/ha při ručním výsevu (přadný) [16]; olejný typicky nižší (17–90 kg/ha podle vláhy) [16] |
| `VynosKgM2` | semeno v chladném mírném pásu okolo 0,1 kg/m² (1 t/ha); stonky (sláma) až 0,6–0,7 kg/m² (6–7 t/ha) [15] |
| `ZpusobMnozeni` | `vysev` (hloubka cca 1,5–2 cm) [16] |
| `DnyDoSklizne` | nevětvené (přadné) typy 80–140 dní od výsevu; větvené 140–180 dní [15] |
| `Zivotnost` | `jednoleta` [15] |
| `Podnebi` | chladný mírný pás; hlavní oblasti přadného lnu zhruba 49–53° s. š. [15] |
| `TeplotaOptOd`–`TeplotaOptDo` | v Evropě uváděno 10–30 °C [16] |
| `MrazuvzdornostC` | vzcházející porost může zahubit okolo −6 °C (EcoCrop u semenáčků −6 až −11 °C) [15][16] |
| `PotrebaVody` | rovnoměrná vláha; 150–200 mm srážek rozložených v typických 3 měsících vegetace [16] |
| `PotrebaSvetla` | dlouhodenní rostlina [16]; `plne_slunce` |
| `DobaVysevu` | brzké jaro v mírném pásu |
| `DobaSklizne` | léto (vlákno kolem žluté zralosti) |
| `StridaniPlodin` | delší odstup v osevním postupu je obvyklý (přesný počet let tu bez silnějšího pramene neuvádím) |
| `SkudciChoroby` | zástupný seznam — bez mechaniky |

