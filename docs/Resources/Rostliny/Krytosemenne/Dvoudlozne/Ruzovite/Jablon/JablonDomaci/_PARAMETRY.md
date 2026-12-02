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

Výnos, spon a `PolomerKmeneM` viz pěstování níže (kmen menší než u dubu — návrh). V kódu konceptu tento druh není. Odrůdy neřešíme.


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
| `JedDavka` | v jádrech různých vzorků jablek asi 1–4 mg amygdalinu na g jádra [7]; běžné snědení jablka s jádřincem se nehodnotí jako významné riziko [8] |
| `JedZpusob` | kyanid se uvolní po rozkousání / poškození pletiva [6]; dužina glykosidy neobsahuje [8] |
| `Efekty` | prázdné |

Tepelná úprava dužiny výživu mění hlavně ztrátou vody; jedovatost dužiny se tím nemění.

## Pěstování

Schéma: [Spolecne/Pestovani_PARAMETRY.md](../../../../../../Spolecne/Pestovani_PARAMETRY.md). Zdroje: [ZDROJE.md](../../../../../../ZDROJE.md). Sad; lesnická podmnožina tu není.

| Parametr | Hodnota (přibližně) |
|---|---|
| `Zemina` | propustná písčitohlinitá až hlinitá; ne zamokřená (`hlina` s podílem `pisek`, ne těžký mokréjící `jil`) [19] |
| `pH_opt_od`–`pH_opt_do` | 6–7 [19]; jinde 5,8–6,8 |
| `Uzivnost` | `stredni` |
| `RostlinNaM2` | intenzivní sad 0,30–0,45 (3 000–4 500 stromů/ha), spon řádku 3,00–3,25 m × 0,75–1,00 m v řádku [17]. Vesnický volnější spon zdroj tu nemá — návrh: řidší, bez čísla. |
| `VynosKgNaRostlinu` | v intenzivním sponu po zapojení cca 12–20 kg/strom podle hustoty [17] |
| `VynosKgM2` | z toho hrubě 3,5–6 kg/m² v hustém sponu (dopočet z [17], ne samostatný zdroj) |
| `ZpusobMnozeni` | typicky `sazenice` / `rizky` (roubování), ne výsev na plod |
| `DnyDoDospelosti` | první úroda brzy v intenzivním sponu (už v 1.–3. roce v tabulce [17]); plná plodnost později. U semenáčů / volnějšího sponu déle — bez dalšího zdroje neuvádím roky. |
| `Zivotnost` | `drevina` / `viceleta` |
| `Podnebi` | chladný mírný pás, zhruba 35–50° zeměpisné šířky, teplé dny a chladnější noci [18] |
| `PotrebaSvetla` | `plne_slunce` (alespoň většinu dne) [19] |
| `PotrebaVody` | pravidelná vláha, zvlášť u mladých stromů (v prvním roce řádově 1–2 palce / 3–5 galonů týdně v prameni [19]); nesnáší „mokré nohy“ [19] |
| `MrazuvzdornostC` | dřevo v mírném pásu zimovzdorné v širokém rozpětí; květy jsou citlivější — přesný práh tu bez zdroje na kvetení neuvádím [18] |
| `DobaSklizne` | typicky pozdní léto až podzim v mírném pásu (bez místního kalendáře) |
| `SkudciChoroby` | zástupný seznam (strupovitost, padlí, obaleči, …) — bez mechaniky |

## Části (návrh)

Schéma: [Spolecne/Casti_PARAMETRY.md](../../../../../../Spolecne/Casti_PARAMETRY.md). Konkrétní účinné látky kůry a listu nevyplňujeme.

| `Id` | Vidí / získá | Poznámka |
|---|---|---|
| `duzina` | každý | jedlá část, výživa výše; produkt `plody` |
| `semeno` | `alchymie` (jako ingredience); jádra jsou popsaná ve výživě | amygdalin [7][8]; bez alchymie nejsou samostatnou surovinou |
| `kura`, `list` | `alchymie` | kostra; vstupy [lektvarů / nápojů](../../../../../../Vyrobky/_PARAMETRY.md) |

