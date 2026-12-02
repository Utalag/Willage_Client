# Společný blok: Chov

Stav: **návrh schématu**. Sdílený blok parametrů pro **hospodářská** zvířata (značka `Role` obsahuje `hospodarske`). Druh ho **dědí** a vyplňuje hodnoty, stejně jako rostliny [Pěstování](Pestovani_PARAMETRY.md). Divoké druhy (jelen, vlk, divočák ve volnosti) blok typicky nemají; až po případném ochočení lze použít podmnožinu.

**Víc parametrů, než se nakonec ve hře použije, je záměr.**

Hodnoty u příkladů jsou přibližné, s citací `[n]` v [../ZDROJE.md](../ZDROJE.md). Nejsou to plemena ani dnešní průmyslový strop. Výnos ve hře dál násobí dovednost, nářadí, kvalita krmiva a péče — číslo zde je **orientační základ**.

Rozmnožování (březost, vrh) může být uvedeno i u druhu; v tomto bloku je chovný pohled (doba do dospělosti, užitkovost).

## Krmivo a spotřeba

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Krmivo` | seznam vazeb | — | seno, tráva / pastva, `zrno`, zbytky, voda | Co zvíře žere. Vazba na [produkty rostlin](../Rostliny/Produkty/_PARAMETRY.md), případně [Suroviny](../Suroviny/_PARAMETRY.md) `voda`. |
| `SpotrebaKrmiva` | číslo / text | kg sušiny / den, nebo volný popis | — | Orientační denní spotřeba. U příkladů výchozí hodnoty z posouzení krmiv (ne vesnická dávka). |
| `PotrebaVody` | text | — | — | Napájení; zatím bez přesných litrů, pokud není zdroj. |

## Prostor a ustájení

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `ProstorNaKusM2` | číslo / rozsah | m²/ks | — | Orientační plocha na kus (uvnitř, případně výběh zvlášť). U příkladů často **legislativní minimum**, ne ideál vesnice. |
| `Ustajeni` | vazba | — | [Budovy](../Budovy/_PARAMETRY.md) | Typ stavby: stáj, chlév, košár, kurník, výběh. `Ucel` budovy `chlev` / podobně. |

## Rozmnožování a růst

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `BrezostDny` / `InkubaceDny` | číslo | d | — | Březost nebo sezení na vejcích. |
| `PocetMladat` | rozsah | — | — | Vrh / snůška. |
| `DnyDoDospelosti` | rozsah | d / měsíc / rok | — | Do chovné nebo užitkové dospělosti (první otelení, snůška, porážka). Jednotku u druhu uvést. |

## Produkce

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `ProdukceMleka` | číslo? | kg nebo l / den nebo rok | — | Mléko, pokud druh dojí. Jednotku a období uvést. |
| `ProdukceVajec` | číslo? | ks / rok (nebo / den) | — | Nosnice. |
| `ProdukceVlny` | číslo? | kg / rok | — | Střih vlny. |
| `ProdukceMasa` | text | — | — | Maso je spíš jednorázový výnos při porážce (hmotnost druhu, řeznictví), ne denní produkce. |

## Podnebí, péče, zdraví

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Podnebi` | text | — | mírný pás | Vhodné podnebí. |
| `Teplota` | text / °C | — | — | Nároky na teplotu a přístřešek (mráz, přehřátí), pokud je zdroj; jinak volný popis. |
| `Pece` | text / seznam | — | krmení, napájení, dojení, hrabání chléva, střiž, sběr vajec | Pravidelná práce. Vazba na [Dovednosti](../Postava/Dovednosti_PARAMETRY.md) (návrh: pěstování / zvlášť chov — otázka). |
| `ZdraviNemoci` | seznam | — | zástupný | Typické choroby a paraziti, **bez herní mechaniky**. |

## Vazby

- ← [Živočichové](../Zivocichove/_PARAMETRY.md): hospodářský druh. Vyplněné příklady: tur domácí, ovce domácí, prase (domácí forma), kur domácí.
- → [Budovy](../Budovy/_PARAMETRY.md): ustájení.
- → [Produkty rostlin](../Rostliny/Produkty/_PARAMETRY.md), pastva / [Prostredi](../Prostredi/_PARAMETRY.md): krmivo.
- → [Výživa](Vyziva_PARAMETRY.md), [Kvalita](Kvalita_PARAMETRY.md), [Živá bytost](ZivaBytost_PARAMETRY.md) (`Hlad`).

## Otevřené otázky

1. Je chov samostatná dovednost, nebo větev pěstování / péče?
2. Počítat produkci mléka na den, nebo na laktaci / rok?
3. Stačí legislativní minima plochy jako herní základ, nebo chtít volnější vesnický spon bez čísla?
