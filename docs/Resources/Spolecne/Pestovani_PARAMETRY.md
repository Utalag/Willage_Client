# Společný blok: Pěstování

Stav: **návrh schématu**. Sdílený blok parametrů pro pěstované rostliny (záhon, pole, sad). Druh ho **dědí** a vyplňuje hodnoty; čeleď nebo rod může nastavit výchozí, druh přepíše. Lesní dřeviny (dub, smrk) používají **podmnožinu**: spon, výnos dřeva, podnebí, teploty, zemina, životnost — ne výsevek na záhon.

**Víc parametrů, než se nakonec ve hře použije, je záměr.** Lepší je mít údaje připravené.

Hodnoty u příkladů jsou přibližné, s citací `[n]` v [../ZDROJE.md](../ZDROJE.md). Rozsahy jsou záměrné (podmínky a způsob pěstování se liší). Vazba na [Suroviny](../Suroviny/_PARAMETRY.md) (`hlina`, `jil`, `pisek`) a na [Kvalita](Kvalita_PARAMETRY.md): odchylka od optima snižuje kvalitu a výnos.

Odrůdy neřešíme. Údaje platí pro **druh**.

## Zemina

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Zemina` | text + vazby | — | odkazy `hlina`, `jil`, `pisek` | Vhodná pěstitelská zemina (např. hlinitá, písčitohlinitá). Vazba na suroviny, ne nová položka. |
| `pH_opt_od`, `pH_opt_do` | float | — | typicky 5–8 | Optimální rozsah pH. |
| `pH_min`, `pH_max` | float? | — | širší než optimum | Absolutní mez, mimo ni druh špatně roste. |
| `Uzivnost` | enum | — | `nizka`, `stredni`, `vysoka` | Nároky na živiny / úživnost stanoviště. |

## Spon a hustota

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `RostlinNaM2` | float | 1/m² | — | Optimální hustota. U sadu a lesa často zlomky (přepočet z ks/ha). |
| `RozestupRadekM` | float? | m | — | Vzdálenost řádků. |
| `RozestupVRadkuM` | float? | m | — | Vzdálenost rostlin v řádku. |

## Výnos

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `VynosKgM2` | float? | kg/m² | — | Hmotnost sklizně na plochu (zrno, hlávka, plod, semeno, vlákno — uvést *co*). |
| `VynosKgNaRostlinu` | float? | kg/rostlinu | — | Tam, kde dává smysl (strom, hlávka). |
| `VynosM3Ha` | float? | m³/ha | — | Zásoba / výnos dřeva u lesních dřevin (stojící zásoba zralého porostu, ne roční přírůst, pokud zdroj neříká jinak). |

Výnos ve hře dál násobí dovednost, nářadí, kvalita půdy a odchylka od optima — viz [Kvalita](Kvalita_PARAMETRY.md) a [Dovednosti](../Postava/Dovednosti_PARAMETRY.md). Číslo zde je **orientační základ** ze zdroje, ne konečný herní výpočet.

## Semena

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `SemenNaRostlinu` | float? | ks | — | Kolik semen rostlina typicky dá (osivo). |
| `VysevekNaM2` | float? | ks/m² nebo kg/ha | — | Kolik se seje. Jednotku u druhu uvést. |
| `KlicivostPct` | float? | % | — | Klíčivost kvalitního osiva, pokud je zdroj. |

## Doba růstu a životnost

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `DnyDoSklizne` | rozsah | den | — | Od výsevu nebo výsadby do sklizně (u druhu uvést od čeho). Váže se na `FazeRustu` (`Sazenice` → `Dospely`). |
| `DnyDoDospelosti` | rozsah? | den / rok | — | U dřevin do plodnosti nebo mýtního věku (jednotku uvést). |
| `Zivotnost` | enum | — | `jednoleta`, `dvouleta`, `viceleta`, `drevina` | Botanická / pěstitelská životnost. Dvouletá zelenina se často pěstuje jako jednoletá sklizeň. |
| `ZpusobMnozeni` | enum/seznam | — | `vysev`, `sazenice`, `rizky` | Jak se zakládá. `rizky` zahrnuje i roubování / řízkování. |

## Podnebí a teplota

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Podnebi` | text | — | mírný pás, případně šířka | Optimální podnebí (ne nutně Köppen, pokud zdroj používá volný popis). |
| `TeplotaOptOd`, `TeplotaOptDo` | float | °C | — | Optimální teplota růstu. |
| `TeplotaMin`, `TeplotaMax` | float? | °C | — | Mez, mimo ni růst vázne nebo hyne. |
| `MrazuvzdornostC` | float? | °C | — | Přibližná odolnost vůči mrazu (u druhu uvést, v které fázi). |

## Voda, světlo, kalendář

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `PotrebaVody` | text / mm | mm za období, nebo `nizka`/`stredni`/`vysoka` | — | Srážky nebo závlaha za vegetaci, pokud zdroj uvádí. |
| `PotrebaSvetla` | enum | — | `plne_slunce`, `polostin`, `stin` | — |
| `DobaVysevu` | text | sezóna / měsíc | — | Kdy se seje nebo sází v mírném pásu. |
| `DobaSklizne` | text | sezóna / měsíc | — | Kdy se sklízí. |

## Půda v čase, choroby

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `StridaniPlodin` | text | — | — | Vhodní předplodiny / zákaz opakování. Zatím volný popis. |
| `VycerpaniPudy` | enum? | — | `nizke`, `stredni`, `vysoke` | Jak silně plodina bere živiny. Návrh, čísla z krmné dávky NPK sem nedáváme, dokud nebudou v datech. |
| `SkudciChoroby` | seznam | — | zástupný | Jména typických škůdců a chorob, **bez herní mechaniky**. |

## Otevřené otázky

1. Počítat výnos ve hře v kg/m², nebo u stromů spíš kg/strom a m³ dřeva?
2. Ozimá a jarní pšenice: dva režimy téhož druhu (různé `DnyDoSklizne`), nebo zjednodušit na jeden?
3. Sad vs. les: stačí jedna sada polí s jinými čísly, nebo příznak `Rezim` (`pole` / `sad` / `les`)?
