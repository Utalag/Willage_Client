# Speciální NPC

Stav: **návrh schématu**. Obecné, detaily doplnit později. **Víc parametrů, než se nakonec použije, je záměr.**

Patří do skupiny [NPC](_PARAMETRY.md) (`TypNpc = specialni`). Dědí totéž (živá bytost, kvalita práce z dovednosti × nářadí) jako běžný vesničan, ale vztah k hráči je jiný.

Hráč je na mapě **náhodně nalézá nebo jinak získává**. Ze začátku mohou **suplovat některé dovednosti hráče**: činnost provedou za něj, nebo jako službu, se **vlastní dovedností a nářadím** podle [vzorce kvality](../Spolecne/Kvalita_PARAMETRY.md). Zároveň trochu fungují jako **obchodníci**.

Později (Jan t1172) mohou **zabezpečovat určitý chod vesnice**: hráč nemusí dělat celý management sám, část jde na ně **delegovat**.

## Získání, podmínky a vztah

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `ZpusobZiskani` | enum / text | — | `nalez`, `ukol`, `najmuti`, … | Jak se k hráči dostane. Konkrétní cesty jsou otevřené. |
| `Podminky` | text / seznam | — | úkol, reputace, místo, … | Co musí platit, aby šel získat nebo najmout. |
| `Cena` / `Odmena` | číslo / barter / text | měna? | — | Co stojí služba, najmutí, nebo jednorázová odměna. Měna je otázka u [Obchodu](../Obchod/_PARAMETRY.md). |
| `Vztah` / `Vernost` | stupeň? | — | — | Nakolik drží s hráčem. Stupnice doplnit později. |
| `Zustane` | enum / pravidlo | — | zůstane, odejde, podmíněně | Jestli se usadí u hráče, nebo zase zmizí. |

## Služby a obchod

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `NabizeneDovednosti` | seznam vazeb | — | id dovednosti + úroveň | Co umí udělat za hráče (třeba řeznictví, kovářství, chov). Vazba na [Dovednosti](../Postava/Dovednosti_PARAMETRY.md). |
| `Naradi` | vazba | — | typ + kvalita | Čím službu provádí; strop výsledku platí stejně jako u hráče. |
| `SluzbaHracovi` | text / recept práce | — | činnost, ne jen prodej | Provede práci za hráče, nebo mu ji nabídne jako službu. |
| `UceniJakoSluzba` | vazba | — | viz [Učení](../Postava/Dovednosti_PARAMETRY.md#učení) | Může hráče nebo vesničany naučit svou dovednost; strop žáka = jeho úroveň − 5. |
| `ObchodniSortiment` | seznam vazeb | — | zboží, případně výkup | Trochu obchodník: co prodává a co vykupuje. Vazba na [Obchod](../Obchod/_PARAMETRY.md). |

Kvalita odvedené práce = default z jeho dovednosti a nářadí (volitelná minihra, je-li u služby ve hře; nástroj zastropuje). Špatné nářadí i u něj drží výsledek nízko.

## Delegace chodu vesnice (návrh, t1172)

Hráč může speciálnímu NPC **svěřit oblast** správy, aby nemusel řídit všechno sám. Jde o obecný rámec, ne o hotový manažerský systém.

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `OblastSpravy` / `SvereneUkoly` | seznam / vazba | — | chov, sklizeň, stavba, zásobování, obchod, … | Co má na starost. Vazba na činnosti, [Budovy](../Budovy/_PARAMETRY.md) a běžné [vesničany](_PARAMETRY.md). |
| `RozsahPravomoci` | enum / text | — | jen návrh, v limitu, plná správa | Co smí rozhodnout sám a co nechá hráči. Stupně doplnit později. |
| `Efektivita` | ? | — | z dovednosti (a nářadí) | Jak dobře svěřenou oblast zvládá; stejný smysl jako kvalita práce. |
| `Naklady` / `Odmena` | číslo / text | měna, naturálie | — | Co delegace stojí (mzda, podíl, strava, …), vedle ceny jednorázové služby. |
| `Priority` | seznam / pořadí | — | — | Čemu ve svěřené oblasti dá přednost (nejdřív hlad zvířat, pak oprava, …). |
| `SvereniVesnicane` | seznam vazeb | — | běžní NPC | Koho ve své oblasti vede nebo zaměstnává. |
| `SvereneBudovy` | seznam vazeb | — | [Budovy](../Budovy/_PARAMETRY.md) | Které stavby spravuje (chlév, pole u budovy, sklad, dílna, …). |
| `UceniSverenych` | ano / ne, vazba | — | [Učení](../Postava/Dovednosti_PARAMETRY.md#učení) | Návrh: ve svěřené oblasti může učit vesničany (stejný strop učitel − 5). |

Delegace je **volitelná**: hráč může dál řídit sám. Kolik oblastí unese jeden speciální NPC a jak se to střetne s jeho vlastními potřebami, doplnit později.

## Vazby

- ← [NPC](_PARAMETRY.md): typ, potřeby, dovednosti, peníze; není to oddělená skupina.
- → [Dovednosti](../Postava/Dovednosti_PARAMETRY.md) ([učení](../Postava/Dovednosti_PARAMETRY.md#učení)), [Nářadí](../Naradi/_PARAMETRY.md), [Kvalita](../Spolecne/Kvalita_PARAMETRY.md): služba za hráče, učení jako služba / součást delegace, efektivita správy.
- → [Obchod](../Obchod/_PARAMETRY.md): sortiment, cena služby, mzda.
- → [Postava](../Postava/_PARAMETRY.md): získání, zakázka, delegace.
- → běžní [vesničané](_PARAMETRY.md) a [Budovy](../Budovy/_PARAMETRY.md): svěřený chod vesnice.
- → [Zivocichove](../Zivocichove/_PARAMETRY.md) / [Chov](../Spolecne/Chov_PARAMETRY.md), [Rostliny](../Rostliny/_PARAMETRY.md): typické oblasti (chlév, pole), ne povinný výčet.

## Příklad (návrh, ne rozhodnutí)

Hráč na mapě narazí na člověka, který umí chov a řeznictví. Za poplatek mu poradí dobytek nebo bourá na určené porce (jeho nůž zastropuje kvalitu). Trochu prodá maso a kůži. Později mu hráč svěří chlév: stará se o krmení a základní péči, vede k tomu vesničana z rodiny u stáje, v rámci pravomocí nekupuje drahé zásoby, když na ně nejsou peníze.

## Otevřené otázky

1. Jak přesně se speciální NPC získávají (čistě náhodný nález, úkol, najmutí, kombinace)?
2. Lze je najmout **trvale**, nebo jen na čas / na zakázku? Co je přiměje odejít?
3. Slábne jejich význam, jak hráč roste ve vlastních dovednostech, nebo zůstanou užiteční správou vesnice?
4. Co všechno smí delegace pokrýt a co musí zůstat hráči? Potřebuje NPC na rozhodnutí souhlas?
5. Unese jeden speciální NPC víc oblastí, nebo je správa vždy jeden člověk — jedna oblast?
6. Jak se delegace snáší s potřebami a rozvrhem jeho samotného i svěřených vesničanů (když má hlad on nebo oni)?
7. Učení jako služba a učení svěřených: stejné otevřené body jako u [Učení](../Postava/Dovednosti_PARAMETRY.md#učení) (doba, cena, fond, dovednost učitele, učení hráče od NPC).
