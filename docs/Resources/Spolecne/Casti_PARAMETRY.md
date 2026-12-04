# Společný blok: Části organismu

Stav: **kostra**. Druh rostliny i živočicha může mít seznam `Casti`. Specializace dovednosti **odhaluje a umožňuje získat** další podčásti, které bez ní hráč jako samostatné suroviny nevidí (zjednodušený realismus).

Bourání, sběr částí a alchymické oddělení jsou **postupy** téhož modelu jako sklizeň a recepty: zdroj (organismus) → podmínky (dovednost, nářadí) → výstupy do [katalogu materiálů](Materialy_PARAMETRY.md). Viz [Zdroje a postupy](Zdroje_PARAMETRY.md) (t1202). Tento soubor popisuje části organismu a příklady (řezník, alchymista), ne druhý systém pravidel.

**Obecné pravidlo:** úroveň příslušné dovednosti řídí (1) **výtěžnost v %**, (2) **míru identifikace** částí a (3) **přístup k navazujícím receptům** ([Výrobky](../Vyrobky/_PARAMETRY.md)) — tedy odemyká postupy a výstupy, nejen kvalitu. Bez dovednosti je výtěžnost nízká a výstup je **neurčitý kus**. S rostoucí úrovní stoupá podíl využité hmoty a části dostanou jména (a vlastní kvalitu). Mistr vytěží celek a části identifikuje. Stejný princip platí u řezníka, alchymisty i jinde.

Příklad alchymisty: u rostlin kořen, list, květ, semeno, kůra; u živočichů žláza, krev, kosti. Z nich vaří [lektvary a nápoje](../Vyrobky/_PARAMETRY.md). Příklad řezníka je níže.

Bez příslušné dovednosti část ve světě „fyzicky je“, ale neotevře se jako určená ingredience ani v popisu druhu — zbude jen neurčitý výstup (u masa `maso_neurcite`).

## Parametry části

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Id` | string | — | snake_case | Např. `koren`, `list`, `kvet`, `semeno`, `kura`, `duzina`, `drevo`, `zlaza`, `krev`, `kosti`, `maso`. |
| `Nazev` | string | — | — | Zobrazovaný název. |
| `TypCasti` | enum | — | viz `Id` | Hrubé třídění. Seznam není uzavřený. |
| `DovednostOdhaleni` | seznam id dovedností | — | prázdné = vidí ji každý | Kdo část vidí jako samostatnou položku. |
| `UrovenMin` | int | — | 0 | Minimální úroveň té dovednosti k identifikaci. 0 = neurčitý kus (`maso_neurcite`, obecné `plody`, …). |
| `DovednostZiskani` | seznam id | — | typicky stejné, nebo přísnější | Kdo ji umí oddělit / sklidit. |
| `VytaznostPct` | číslo? | % hmoty | podle úrovně | Podíl, který jde z organismu touhle částí získat; bez dovednosti je součet nízký. Konkrétní křivka je návrh. |
| `UcinneLatky` | seznam | — | zástupný | Účinné látky (návrh názvů, ne chemický katalog). |
| `Efekty` | seznam | — | jako ve [Výživě](Vyziva_PARAMETRY.md) | `leceni`, `otrava`, `posileni`, trvání — často až v receptu, část může nést výchozí. |
| `JedPritomen` / `JedLatka` / `JedZpusob` | viz výživa | — | — | Toxicita této části (jádro jablka vs dužina). |
| `Kvalita` | viz [Kvalita](Kvalita_PARAMETRY.md) | — | vzorec | Kvalita získané části: default z dovednost × nářadí (a organismu); volitelná minihra může zvednout nad default, nástroj zastropuje. |
| `Vyziva` | odkaz | — | volitelné | Pokud je část jedlá, stejný blok výživy (kJ / 100 g). |

`Casti` patří **druhu** (dědí se po taxonomii, druh může seznam doplnit). U hratelných ras a nestvůr je seznam částí (a počty, například nohou) součástí **definice** rasy / druhu — viz [Rasy](../Postava/Rasy_PARAMETRY.md). Pravidla odhalení, výtěžnosti a receptů zůstávají tady. Konkrétní látky u příkladů zatím nevyplňujeme, jen schéma.

## Vazby

- ← [Rostliny](../Rostliny/_PARAMETRY.md), [Živočichové](../Zivocichove/_PARAMETRY.md): seznam na druhu (zdroj).
- ← [Rasy](../Postava/Rasy_PARAMETRY.md): anatomie definice rasy / druhu (které části, kolik jich je).
- ← [Moduly](Moduly_PARAMETRY.md) (`anatomie`), [Popis tvora](Tvor_PARAMETRY.md): části jsou data anatomického modulu.
- ← [Dovednosti](../Postava/Dovednosti_PARAMETRY.md): odhalení a zisk (např. `alchymie`) — podmínky postupu; fond atributů viz [Zdroje](Zdroje_PARAMETRY.md).
- → [Vyrobky](../Vyrobky/_PARAMETRY.md): ingredience receptů (lektvary, nápoje, …) — navazující postupy ve stejném modelu.
- → [Materiály](Materialy_PARAMETRY.md): výstupy (neurčitý kus i určená část) jsou definice katalogu; šarže zatím množství + kvalita.
- → [Kvalita](Kvalita_PARAMETRY.md), [Výživa](Vyziva_PARAMETRY.md): vlastnosti části.
- → [Obchod](../Obchod/_PARAMETRY.md): vzácnější části jako zboží; kdo postup neumí, koupí výsledek.
- ↔ [Zdroje a postupy](Zdroje_PARAMETRY.md): tento soubor je zápis téhož modelu.

## Příklad: Řezník (živočichové)

Dovednost `reznictvi`. Čísla jsou **návrh**, ne balans. Vazba: [Živočichové](../Zivocichove/_PARAMETRY.md), [Dovednosti](../Postava/Dovednosti_PARAMETRY.md), navazující [vaření](../Vyrobky/_PARAMETRY.md).

| Úroveň `reznictvi` | Výtěžnost (návrh) | Identifikace |
|---|---|---|
| 0 (bez dovednosti) | omezená (návrh: ~30 % využitelné hmoty) | jen `maso_neurcite` — neurčitý kus, bez jména porce |
| rostoucí | vyšší % | postupně určené porce, každá se svou `Kvalita` |
| mistr | **celé** tělo (návrh: ~100 % využitelné hmoty) | `kycle` (kyčle), `plec` (plece), `zebra` (žebra), `vnitrnosti`, `kuze`, `kosti`, `tuk` |

Z `maso_neurcite` umí vaření jen základní recepty. Z určené porce (např. kyčle) jde odemknout **lepší recept**, který neurčitý kus nevezme. Kuchař bez přístupu k řezníkovi (vlastní dovednost, nebo služba / nákup) tedy z téže kořisti neuvaří totéž.

Minihra (herní skóre) je volitelná a může kvalitu nebo výtěžnost bourání **zvednout nad default** z řeznictví × nářadí; identifikace porcí zůstává především na úrovni dovednosti.

## Příklad: jabloň (alchymie)

[Jabloň domácí](../Rostliny/Krytosemenne/Dvoudlozne/Ruzovite/Jablon/JablonDomaci/_PARAMETRY.md): `duzina` (vidí každý, jídlo), `semeno` / jádra (toxicita už je u výživy; alchymie je bere jako ingredienci), později třeba `kura` nebo `list` jen s `alchymie`.

## Otevřené otázky

1. Je `alchymie` samostatná dovednost, nebo větev vaření / řemesla? Je `reznictvi` oddělené od lovu?
2. Vidí specialista části už v terénu, nebo až při zpracování v dílně?
3. Mají se obecné produkty (`plody`, `drevo`, `zrno`, `maso_neurcite`) brát jako části s nízkým `UrovenMin`, nebo jen jako výstupy postupů v [katalogu materiálů](Materialy_PARAMETRY.md)?
4. Konkrétní prahy úrovně a procenta výtěžnosti (tabulka řezníka je náčrt).
