# Společný blok: Výživa

Stav: **návrh schématu**. Tento soubor je **sdílený blok parametrů**, ne herní skupina. Použijí ho jedlé [produkty rostlin](../Rostliny/Produkty/_PARAMETRY.md), později pokrmy, krmivo i [živočichové](../Zivocichove/_PARAMETRY.md) (maso, mléko, …).

Hodnoty u konkrétních druhů jsou přibližné (půda, vlhkost a úprava se liší; zdrojové tabulky často popisují konkrétní typ, ve hře je taxon druh). Zdroje čísel jsou v [../ZDROJE.md](../ZDROJE.md), v textu značky `[n]`.

## Základna množství

**Kanonická jednotka je kJ na 100 g jedlé části** v uvedeném stavu úpravy (výchozí: syrové). Stejný základ používají tabulky složení potravin a evropské značení (energie i živiny na 100 g). Porce (kus, hrst, mísa) se ve hře můžou dopočítat z hmotnosti, ale do dat je nedáváme jako základ — velikost porce je různá.

Vedle kJ lze uvést i kcal ze stejného zdroje (informativně). Přepočet 1 kcal = 4,184 kJ; kanonická hodnota je ta v kJ ze zdroje, ne zpětný přepočet.

Sacharidy z USDA jsou „carbohydrate, by difference“ (včetně vlákniny, pokud zdroj vlákninu zvlášť uvádí).

## Parametry výživy

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `EnergieKJ_100g` | float | kJ / 100 g | ≥ 0 | Energie jedlé části. Povinné, pokud je položka jedlá. |
| `EnergieKcal_100g` | float? | kcal / 100 g | informativní | Stejný zdroj jako kJ. |
| `BilkovinyG_100g` | float? | g / 100 g | ≥ 0 | Bílkoviny. |
| `TukyG_100g` | float? | g / 100 g | ≥ 0 | Tuky. |
| `SacharidyG_100g` | float? | g / 100 g | ≥ 0 | Sacharidy (viz výše). |
| `VlakninaG_100g` | float? | g / 100 g | ≥ 0 | Vláknina, pokud zdroj uvádí. |
| `StavUpravy` | enum | — | `syrove` (výchozí), `varene`, `susene`, `vyluhovane`, `mlete` | Pro který stav hodnoty platí. Úprava může změnit energii i jedovatost. |
| `JedlaCast` | string | — | např. dužina, zrno, semeno, žalud | Co se jí; ne celá rostlina. |

## Jed (toxicita)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `JedPritomen` | bool | — | ne | Je v jedlé (nebo omylem jedlé) části známá toxická látka? |
| `JedLatka` | string? | — | — | Látka nebo skupina (amygdalin, třísloviny, kyanogenní glykosidy, …). |
| `JedDavka` | string? | podle zdroje | — | Jen údaj ze zdroje, včetně jednotky. **Nevymýšlet** herní smrtelnou dávku. |
| `JedZpusob` | text | — | — | Jak se jed uvolní nebo sníží: syrové / vařené / mletí / vyluhování. Úprava může jedovatost změnit. |
| `JedCast` | string? | — | — | Kde látka je (jádra / slupka / celé semeno). Dužina může být bezpečná a jádra ne. |

## Efekty (herní návrh)

Od skutečné toxicity a výživy se oddělují. Čísla z tabulek potravin **nejsou** herní buff.

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Efekty` | seznam | — | prázdné | Položky `{Typ, Trvani, Popis}`. |
| `Efekty[].Typ` | enum | — | `leceni`, `otrava`, `posileni` | Druh herního účinku. |
| `Efekty[].Trvani` | ? | herní čas | ? | Jak dlouho účinek trvá. Model času není rozhodnutý. |
| `Efekty[].Podminka` | string? | — | např. `syrove`, `varene` | Kdy se efekt uplatní. |

U příkladů druhů necháváme `Efekty` prázdné, dokud Jan neurčí herní pravidla. Toxicita v poli `Jed*` je fakt ze zdroje, ne automaticky efekt `otrava`.

## Trvanlivost a kazivost

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `TrvanlivostDni` | float? | den | ? | Orientační doba skladování v běžných podmínkách (sucho / chlad podle položky). Není z tabulky USDA; u příkladů je to hrubý návrh. |
| `Kazivost` | enum | — | `nizka`, `stredni`, `vysoka` | Jak rychle se položka kazí vůči jiným potravinám. |
| `Skladovani` | string? | — | — | Podmínka (suché zrno, chladný sklep, …). |

## Jak se blok připojuje

U druhu nebo produktu se vloží odkaz na tento soubor a vyplní se jen hodnoty (a přepisy podle `StavUpravy`). Více jedlých částí téhož druhu (dužina jablka vs jádra, vlákno lnu vs semeno) mají **oddělené** sady hodnot.

Živočichové později použijí stejná pole pro maso, mléko nebo vejce — nekopírovat schéma jinam.
