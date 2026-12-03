# Společný blok: Materiály

Stav: **návrh schématu** (Jan t1202). Obecně; položky se zatím nestěhují z dosavadních složek.

**Rozhodnuto:** dnešní skupiny položek ([Suroviny](../Suroviny/_PARAMETRY.md), [produkty rostlin](../Rostliny/Produkty/_PARAMETRY.md), výstupy [částí](Casti_PARAMETRY.md), [Výrobky](../Vyrobky/_PARAMETRY.md) a podobně) byly **prvotní členění**. Počítá se se změnou na **jednotný katalog definic materiálů**, který nad nimi stojí a časem je nahradí.

Katalog popisuje cílový pohled. Konkrétní soubory položek **v tomto kroku nepřepisujeme** — zůstanou ve stávajících složkách, dokud nepřijde samostatný přechod. Nesmí vzniknout druhý souběžný seznam týchž `Id`.

Podklad: [ZDROJE.md](../ZDROJE.md) [40]. Pravidlo, kudy materiál vzniká, je v [Zdroje a postupy](Zdroje_PARAMETRY.md).

## Definice a šarže

**Definice materiálu** je typ: čím položka je (identifikátor, název, jednotka množství, zda je palivo, zda nese [výživu](Vyziva_PARAMETRY.md), …). Identifikátory zůstávají ve `snake_case`; kde už `Id` existuje (`drevo`, `pisek`, `ruda_med`, `maso_neurcite`, …), přebírá se.

Ve světě, v inventáři a ve skladu je **šarže** té definice. Zatím jen **jednoduchý základ: množství + kvalita**. Kvalita používá stávající [Kvalita](Kvalita_PARAMETRY.md), ne nový výpočet. Později je šarže **rozšiřitelná** (původ, postup, čistota, …), typicky s rostoucí dovedností. V prvním schématu recept původ nevyžaduje — crafting je na cestě materiálu do zásob **nezávislý**.

Stejná definice může pocházet z víc [zdrojů a postupů](Zdroje_PARAMETRY.md) (kůže z různých zvířat, esence z víc částí). Rozdíly mezi šaržemi, až přijdou rozšíření, ponese šarže, ne nová definice na každý zdroj.

## Přechod z dnešních skupin

| Dnešní místo (prvotní členění) | V katalogu |
|---|---|
| [Suroviny](../Suroviny/_PARAMETRY.md) (nerostné / anorganické) | definice materiálů; rudy jen obecně, výskyty **po geologii** |
| [Produkty rostlin](../Rostliny/Produkty/_PARAMETRY.md) (`drevo`, `plody`, `zrno`, `vlakna`) | definice materiálů ze zdrojového druhu rostliny |
| Výstupy [částí](Casti_PARAMETRY.md) (`maso_neurcite`, určené porce, kůže, kůra, …) | definice materiálů z postupu na organismu |
| [Výrobky](../Vyrobky/_PARAMETRY.md) (lektvary, nápoje, jídlo, …) | také materiály — lze je dál použít nebo, není-li výjimka, [rozložit](Zdroje_PARAMETRY.md#rozložitelnost) |

Rozdělení „surovina / produkt rostliny / část / výrobek“ může zůstat jako **značka nebo původ** u definice, ne jako oddělená pravidla. Fyzické sloučení složek je **další krok**.

Sklad počítá se šaržemi (množství + kvalita) v rámci `SkladKapacita` u [Budov](../Budovy/_PARAMETRY.md). Vrstvy vlastnictví a přesný model inventáře zůstávají otevřené.

## Vazby

- ← [Zdroje a postupy](Zdroje_PARAMETRY.md): kudy definice vzniká a jak se dál zpracuje.
- ← dnešní složky výše: dočasné místo zápisu položek.
- → [Kvalita](Kvalita_PARAMETRY.md), [Výživa](Vyziva_PARAMETRY.md): vlastnosti šarže / jedlé části.
- → [Obchod](../Obchod/_PARAMETRY.md), [Budovy](../Budovy/_PARAMETRY.md): směna a sklad.

## Otevřené otázky

1. Kdy a v jakém pořadí převést soubory položek do jedné složky katalogu (a co zbude jako značka skupiny)?
2. Jednotka množství v katalogu: sjednotit, nebo nechat podle typu (kg, l, kus)?
3. Jak daleko v dalším kroku rozšířit šarži (původ, postup) a které recepty to budou vyžadovat?
4. Inventář a vlastnictví šarží (osobní, rodinné, stavební, vesnické) — už otevřené u Obchodu / NPC.
