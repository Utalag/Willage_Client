# Druh: Brukev zelná (Brassica oleracea)

Úroveň: **druh**. Rodič: [Brukev](../_PARAMETRY.md).

Zelí, kapusta, kedluben nebo květák jsou **odrůdy (kultivary) téhož druhu**, ne samostatné taxony ve stromu složek. Herní název „zelí“ je typicky `Odruda` (např. hlávkové zelí, *var. capitata*).

## Identifikace

| Parametr | Hodnota |
|---|---|
| `Id` | `brukev_zelna` |
| `Nazev` | Brukev zelná |
| `NazevLatinsky` | Brassica oleracea |
| `Odruda` (příklad) | zelí hlávkové — návrh, ne rozhodnutí, že jde o první odrůdu |

## Dědí

`UzitkovaKategorie = zelenina`, pěstování na záhonu, nářadí motyka / ruce.

## Přidává

Produkt sklizně není rozhodnutý (`plody`, nebo vlastní typ zeleniny). V kódu konceptu druh není. Fáze `Sazenice` → `Dospely` stačí, pokud záhon nepotřebuje více stavů.


## Výživa jedlé části

Schéma: [Spolecne/Vyziva_PARAMETRY.md](../../../../../../Spolecne/Vyziva_PARAMETRY.md). Zdroje: [ZDROJE.md](../../../../../../ZDROJE.md).

Hodnoty jsou pro syrové hlávkové zelí (`Odruda` typicky *var. capitata*), položka USDA *Cabbage, raw* [2]. Jiné odrůdy téhož druhu (kedluben, květák) mají jiné číslo — zatím neevidujeme.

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
