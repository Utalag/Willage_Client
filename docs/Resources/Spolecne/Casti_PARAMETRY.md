# Společný blok: Části organismu

Stav: **kostra**. Druh rostliny i živočicha může mít seznam `Casti`. Specializace dovednosti **odhaluje a umožňuje získat** další podčásti, které bez ní hráč jako samostatné suroviny nevidí (zjednodušený realismus).

Příklad: **alchymista** u rostlin vidí a odebírá kořen, list, květ, semeno, kůru; u živočichů žlázu, krev, kosti (a další). Z nich vaří [lektvary a nápoje](../Vyrobky/_PARAMETRY.md). Dřevorubec bere především dřevo, kuchař dužinu / maso, pěstitel zrno a hlávku. Stejný druh, jiná viditelná sada částí.

Bez příslušné dovednosti část ve světě „fyzicky je“, ale neotevře se jako ingredience ani v popisu druhu.

## Parametry části

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Id` | string | — | snake_case | Např. `koren`, `list`, `kvet`, `semeno`, `kura`, `duzina`, `drevo`, `zlaza`, `krev`, `kosti`, `maso`. |
| `Nazev` | string | — | — | Zobrazovaný název. |
| `TypCasti` | enum | — | viz `Id` | Hrubé třídění. Seznam není uzavřený. |
| `DovednostOdhaleni` | seznam id dovedností | — | prázdné = vidí ji každý | Kdo část vidí jako samostatnou položku. |
| `DovednostZiskani` | seznam id | — | typicky stejné, nebo přísnější | Kdo ji umí oddělit / sklidit. Bez dovednosti je šance velmi nízká (stejné pravidlo jako u jiných činností), výtěžnost a kvalita nízké. |
| `UcinneLatky` | seznam | — | zástupný | Účinné látky (návrh názvů, ne chemický katalog). |
| `Efekty` | seznam | — | jako ve [Výživě](Vyziva_PARAMETRY.md) | `leceni`, `otrava`, `posileni`, trvání — často až v receptu, část může nést výchozí. |
| `JedPritomen` / `JedLatka` / `JedZpusob` | viz výživa | — | — | Toxicita této části (jádro jablka vs dužina). |
| `Kvalita` | viz [Kvalita](Kvalita_PARAMETRY.md) | — | vzorec | Kvalita získané části: dovednost, nářadí, herní skóre, volitelně kvalita organismu; nástroj zastropuje. |
| `Vyziva` | odkaz | — | volitelné | Pokud je část jedlá, stejný blok výživy (kJ / 100 g). |

`Casti` patří **druhu** (dědí se po taxonomii, druh může seznam doplnit). Konkrétní látky u příkladů zatím nevyplňujeme, jen schéma.

## Vazby

- ← [Rostliny](../Rostliny/_PARAMETRY.md), [Živočichové](../Zivocichove/_PARAMETRY.md): seznam na druhu.
- ← [Dovednosti](../Postava/Dovednosti_PARAMETRY.md): odhalení a zisk (např. `alchymie`).
- → [Vyrobky](../Vyrobky/_PARAMETRY.md): ingredience receptů (lektvary, nápoje, …).
- → [Kvalita](Kvalita_PARAMETRY.md), [Výživa](Vyziva_PARAMETRY.md): vlastnosti části.
- → [Obchod](../Obchod/_PARAMETRY.md): vzácnější části jako zboží.

## Příklad (návrh, ne vyplněný katalog)

[Jabloň domácí](../Rostliny/Krytosemenne/Dvoudlozne/Ruzovite/Jablon/JablonDomaci/_PARAMETRY.md): `duzina` (vidí každý, jídlo), `semeno` / jádra (toxicita už je u výživy; alchymie je bere jako ingredienci), později třeba `kura` nebo `list` jen s `alchymie`.

## Otevřené otázky

1. Je `alchymie` samostatná dovednost, nebo větev vaření / řemesla?
2. Vidí specialista části už v terénu, nebo až při zpracování v dílně?
3. Mají se obecné produkty (`plody`, `drevo`, `zrno`) brát jako části s `DovednostOdhaleni` prázdné?
