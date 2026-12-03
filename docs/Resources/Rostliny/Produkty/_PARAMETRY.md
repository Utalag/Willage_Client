# Produkty rostlin

Stav: **návrh**. Produkty vznikají sklizní nebo kácením **druhu** rostliny (druh je [zdroj](../../Spolecne/Zdroje_PARAMETRY.md), sklizeň / kácení je postup). **Nejsou** položkami skupiny [Suroviny](../../Suroviny/_PARAMETRY.md) a nejsou taxony. Tahle složka je **prvotní členění**: položky časem spadnou do [jednotného katalogu materiálů](../../Spolecne/Materialy_PARAMETRY.md), soubory se zatím nestěhují (t1202).

Výchozí produkt může nastavit čeleď nebo rod; druh ho dědí, nebo přepíše. Zdroj je vždy taxonomický druh, ne užitková značka (značka jen napovídá, co čekat: `strom` → typicky `drevo`).

## Parametry definice produktu

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Id` | string | — | `snake_case` | Stabilní identifikátor (`drevo`, `plody`, `zrno`, `vlakna`). |
| `Nazev` | string | — | — | Zobrazovaný název. |
| `JednotkaMnozstvi` | enum | — | návrh: `kus`, `kg` | Jak se počítá v inventáři a v receptu. |
| `Skladovatelne` | bool | — | ano | Zda vydrží ve skladu (trvanlivost plodů není rozhodnutá). |
| `Palivo` | bool | — | jen `drevo` v první sadě | Zda se dá spálit. |
| `ZdrojDruh` | seznam taxonů | — | id druhu, nebo výchozí z čeledi/rodu | Z kterého druhu produkt padá. |
| `FazeMin` | `FazeRustu` | — | typicky `Dospely` | Od které fáze dává plný výnos. Sazenice typicky ne. |

## Vazby (společné)

- ← taxonomický druh (výnos, fáze) jako zdroj; čeleď/rod může dát výchozí hodnotu.
- ← [Nářadí](../../Naradi/_PARAMETRY.md) a dovednost: podmínky postupu sklizně / kácení; viz [Zdroje](../../Spolecne/Zdroje_PARAMETRY.md).
- → [Materiály](../../Spolecne/Materialy_PARAMETRY.md): definice v cílovém katalogu; šarže zatím množství + kvalita.
- → [Budovy](../../Budovy/_PARAMETRY.md): recept stavby nebo zpracování.
- → [Postava](../../Postava/_PARAMETRY.md) / [NPC](../../NPC/_PARAMETRY.md): inventář, jídlo, práce.
- → [Vybaveni](../../Vybaveni/_PARAMETRY.md) / [Naradi](../../Naradi/_PARAMETRY.md): vstupy (násada, tkanina).

## Položky první sady

| Id | Název | Soubor | Příklad zdroje |
|---|---|---|---|
| `drevo` | dřevo | [drevo.md](drevo.md) | [dub letní](../Krytosemenne/Dvoudlozne/Bukovite/Dub/DubLetni/_PARAMETRY.md), [smrk ztepilý](../Nahosemenne/Jehlicnany/Borovicovite/Smrk/SmrkZtepily/_PARAMETRY.md) |
| `plody` | plody | [plody.md](plody.md) | [jabloň domácí](../Krytosemenne/Dvoudlozne/Ruzovite/Jablon/JablonDomaci/_PARAMETRY.md) |
| `zrno` | zrno | [zrno.md](zrno.md) | [pšenice setá](../Krytosemenne/Jednodlozne/Lipnicovite/Psenice/PseniceSeta/_PARAMETRY.md) |
| `vlakna` | vlákna | [vlakna.md](vlakna.md) | [len setý](../Krytosemenne/Dvoudlozne/Lnovite/Len/LenSety/_PARAMETRY.md) |


## Výživa

Jedlé produkty (`plody`, `zrno`, později semeno, žalud) používají společný blok [Spolecne/Vyziva_PARAMETRY.md](../../Spolecne/Vyziva_PARAMETRY.md). Konkrétní kJ a živiny jsou u **druhu** (jedlá část), ne u obecného `Id` produktu — obecné `plody` nemají jednu energii. Zdroje: [ZDROJE.md](../../ZDROJE.md).

## Otevřené otázky

1. Stačí čtyři obecné produkty, nebo dělit dřevo podle druhu, plody podle ovoce, vlákna na len a konopí?
2. Má zelenina (brukev zelná) vlastní produkt, nebo spadne pod `plody`?
3. Trvanlivost jídla (`plody`, `zrno`) v první verzi?
