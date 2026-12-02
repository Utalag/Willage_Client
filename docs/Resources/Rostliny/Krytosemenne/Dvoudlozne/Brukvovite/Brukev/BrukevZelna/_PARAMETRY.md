# Druh: Brukev zelná (Brassica oleracea)

Úroveň: **druh**. Rodič: [Brukev](../_PARAMETRY.md).

Odrůdy neřešíme. Ve hře je to jeden druh (zelenina, typicky hlávka). Údaje výživy a pěstování bereme z pramenů o hlávkové brukvi / zelí jako zjednodušeného zástupce druhu, ne jako zvlášť vedenou odrůdu.

## Identifikace

| Parametr | Hodnota |
|---|---|
| `Id` | `brukev_zelna` |
| `Nazev` | Brukev zelná |
| `NazevLatinsky` | Brassica oleracea |

## Dědí

`UzitkovaKategorie = zelenina`, pěstování na záhonu, nářadí motyka / ruce.

## Přidává

Produkt sklizně není rozhodnutý (`plody`, nebo vlastní typ zeleniny). V kódu konceptu druh není. Fáze `Sazenice` → `Dospely` stačí, pokud záhon nepotřebuje více stavů.


## Výživa jedlé části

Schéma: [Spolecne/Vyziva_PARAMETRY.md](../../../../../../Spolecne/Vyziva_PARAMETRY.md). Zdroje: [ZDROJE.md](../../../../../../ZDROJE.md).

Hodnoty výživy z USDA *Cabbage, raw* [2] (hlávka); pro druh je bereme jako přibližného zástupce.

| Parametr | Hodnota |
|---|---|
| `JedlaCast` | hlávka (listy) |
| `StavUpravy` | `syrove` |
| `EnergieKJ_100g` | 103 |
| `EnergieKcal_100g` | 25 |
| `BilkovinyG_100g` | 1,28 |
| `TukyG_100g` | 0,10 |
| `SacharidyG_100g` | 5,8 |
| `VlakninaG_100g` | 2,5 |
| `JedPritomen` | ne jako jed v herním smyslu; brukvovité obsahují glukosinoláty (při velkém podílu syrové stravy se zmiňují goitrogenní účinky — do první sady jako `Jed*` nedáváme, běžná potravina) |
| `Kazivost` | `vysoka` až `stredni` (návrh; v chladném sklepě déle) |
| `TrvanlivostDni` | orientačně týdny v chladu (herní návrh) |
| `Efekty` | prázdné |

Vaření změní hmotnost (voda) a tím i kJ na 100 g; pro vařený stav by byla zvlášť sada hodnot, až ji budeme potřebovat.

## Pěstování

Schéma: [Spolecne/Pestovani_PARAMETRY.md](../../../../../../Spolecne/Pestovani_PARAMETRY.md). Zdroje: [ZDROJE.md](../../../../../../ZDROJE.md).

| Parametr | Hodnota (přibližně) |
|---|---|
| `Zemina` | propustná, úrodná, dobře drží vodu; vazba `hlina` (organická hmota), ne suchý samotný `pisek` [13] |
| `pH_opt_od`–`pH_opt_do` | 6,0–7,5 [12]; 6,5–7,5 [13] |
| `pH_min`–`pH_max` | 5–8,3 [12] |
| `Uzivnost` | `vysoka` (silný odběr živin) [13] |
| `RostlinNaM2` | 3–5 (30 000–50 000 ks/ha) [13] |
| `RozestupVRadkuM` × `RozestupRadekM` | 0,40–0,50 × 0,55–0,60 [13] |
| `VynosKgM2` | typicky 1,2–4,0 (12–40 t/ha [12]; při dobré péči kolem 4 kg/m² [14]; hybridy v optimu 4–6 kg/m² [13]) |
| `ZpusobMnozeni` | `vysev` na záhon, po 4–5 týdnech `sazenice` do pole [13] |
| `VysevekNaM2` | cca 300 g osiva na 1 ha výsadby [13] (semeník / klíčivost bez dalšího zdroje neuvádím) |
| `DnyDoSklizne` | 60–200 dní podle podmínek [12]; často 60–90 (nížina) až 80–110 nebo 200 (výše) [12]; po výsadbě kolem 90 dní k výnosu 4 kg/m² [14] |
| `Zivotnost` | `dvouleta`, pěstuje se jako jednoletá sklizeň hlávky [12] |
| `Podnebi` | chladnější mírný pás; optimum průměrné denní teploty 15–20 °C [13], EcoCrop 15–24 °C [12] |
| `TeplotaOptOd`–`TeplotaOptDo` | 15–24 °C [12] |
| `TeplotaMin`–`TeplotaMax` | 7–32 °C (absolutní mez EcoCrop) [12]; nad 25 °C se hlávka tvoří hůř [13] |
| `MrazuvzdornostC` | krátký mráz okolo −5 °C u odrostlejších rostlin [13] |
| `PotrebaVody` | pravidelná vláha; optimum srážek 500–1000 mm/rok [12]; evapotranspirace až 4 mm/den u zapojeného porostu [13] |
| `PotrebaSvetla` | návrh `plne_slunce` (zdroj vzdálenost neřeší) |
| `DobaVysevu` / `DobaSklizne` | výsev a výsadba podle sezóny mírného pásu (jaro / letní výsadba na podzimní sklizeň) — přesný kalendář bez místního zdroje neuvádím |
| `StridaniPlodin` | střídání s obilím, luštěninami aj.; ne pořád dokola brukvovité [13] |
| `VycerpaniPudy` | `vysoke` [13] |
| `SkudciChoroby` | zástupný seznam (nádorovitost brukvovitých, dřepčíci, …) — bez herní mechaniky |

