# Společný blok: Kvalita

Stav: **návrh schématu**. Kvalita je důležitý parametr **skoro u všeho**: suroviny, produkty rostlin, úroda, nářadí, vybavení, stavby, jídlo, živočichové (kořist, hospodářská zvířata), případně i práce NPC. Herní skupiny tenhle blok **dědí**; u položky se vyplní jen to, co dává smysl.

Stupnice ještě není rozhodnutá (viz otázky). V návrzích vzorců níže bereme kvalitu jako číslo (např. 0–100), aby šel zapsat strop; navenek můžou být stupně.

Jádro pravidla (specializace × nástroj) je v [../README.md](../README.md). Bez dobrého nástroje vysoká dovednost **neprotlačí** výsledek nad průměr. To platí u všeho, co má výsledek kvality nebo výtěžnosti.

## Parametry

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Kvalita` | číslo nebo stupeň | návrh A: 0–100; návrh B: stupně (nízká / podprůměrná / průměrná / vysoká / výjimečná) | výchozí „průměrná“ / střed škály | Aktuální kvalita instance (sklizeň, kus nářadí, šarže suroviny). |
| `KvalitaZaklad` | stejný typ | — | typ druhu nebo receptu | Výchozí kvalita definice, než se uplatní vzorec. |
| `SkoreCinnosti` | číslo? | návrh 0–100 | — | **Herní skóre** této jedné činnosti (viz níže). Vstup do vzorce, ne trvalá vlastnost předmětu. |

## Herní skóre činnosti (návrh)

`SkoreCinnosti` je **výkon hráče v této konkrétní akci**, ne úroveň dovednosti a ne kvalita nástroje.

- Návrh významu: jak dobře činnost tentokrát provedl — například výsledek minihry, přesnost provedení, včasnost zásahu. Rozsah v návrhu **0–100**.
- **Přesný význam není rozhodnutý** a je otázka pro Jana: je to minihra, automatický výsledek z ovládání, nebo něco jiného? Používá ho i NPC (náhodné / podle dovednosti), nebo jen hráč?

Dovednost říká, co postava *umí*. Herní skóre říká, jak *dopadla tahle jedna práce*. Špatné provedení může stáhnout i zkušeného, dobré provedení pomůže začátečníkovi — ale strop nástroje platí pořád.

## Návrh vzorce výsledné kvality

Výsledek platí **pro všechno**, co má kvalitu (sklizeň, výrobek, jídlo, stavba, vytěžená surovina, …).

Vstupy:

| Vstup | Poznámka |
|---|---|
| Použité **dovednosti** (může jich být **víc najednou**) | Např. pěstování + vaření, nebo tesařina + stavitelství. Jak se slučují (minimum, průměr, váhy), není rozhodnuté. |
| **Nářadí** (jeden nebo více nástrojů) | Typ, třída a především `Kvalita` nástroje. Opotřebení kvalitu nástroje snižuje. |
| **Herní skóre** činnosti | `SkoreCinnosti`, viz výše. |
| Volitelně **kvalita vstupního materiálu** | Osivo, surovina, dřevo, ruda, polotovar. |

Návrh tvaru (není kód, váhy nejsou rozhodnuté):

```
potencial    = f(dovednosti…, SkoreCinnosti, KvalitaVstupu?)
stropNastroje = g(KvalitaNastroje, …)     # podprůměrný nástroj → strop ≈ průměr
KvalitaVysledek = min(potencial, stropNastroje)
```

Důsledky:

- Vysoká dovednost + podprůměrný nebo špatný nástroj → **nejvýš průměrná** kvalita. Nástroj výsledek **zastropuje**. Nestačí umět, je potřeba i nástroj.
- Špičkový nástroj bez dovednosti (a bez slušného skóre) taky nestačí: `potencial` zůstane nízký. Kvalitní výsledek chce **dovednost i nástroj** (a rozumné provedení).
- Lepší recepty se odemykají úrovní dovednosti; nástroj bez dovednosti je neodemyká.
- Proto má smysl **obchod**: prodat výrobek, nástroj i službu (práci někoho, kdo to umí a má nářadí). Viz [Obchod](../Obchod/_PARAMETRY.md).

Výtěžnost (množství) používá stejné vstupy, ale strop nástroje ji může omezovat jinak než kvalitu — přesné rozdělení není rozhodnuté.

## Odkud se ještě bere kontext

Vzorec výše je jádro výpočtu. Následující zdroje můžou vstoupit do `potencial` (jako část podmínek nebo jako `KvalitaVstupu`), nejsou ale náhradou za dovednost, nástroj a skóre.

| Zdroj | Vazba | Význam |
|---|---|---|
| Zemina a stanoviště | [Pěstování](Pestovani_PARAMETRY.md), [Suroviny](../Suroviny/_PARAMETRY.md) | pH, úživnost, typ `hlina` / `jil` / `pisek`. |
| Podmínky vůči optimu | [Pěstování](Pestovani_PARAMETRY.md), [Prostredi](../Prostredi/_PARAMETRY.md) | Teplota, voda, světlo, podnebí. Odchylka od optima snižuje `potencial`. |
| Péče | [Postava](../Postava/_PARAMETRY.md), [NPC](../NPC/_PARAMETRY.md) | Průběžná práce, ne jednorázové skóre akce. |
| Budova | [Budovy](../Budovy/_PARAMETRY.md) | Pec, dílna, sklep — může se chovat jako další „nástroj“ se svým stropem (návrh). |

## Jak se kvalita šíří (vstupy → produkt)

- Sklizeň: `KvalitaVysledek` z dovedností, nářadí, skóre a podmínek; strop nástroje platí.
- Recept: totéž + volitelná kvalita vstupů. Jak moc nejhorší vstup stáhne výsledek, je otázka.
- Těžba: kvalita ložiska jako vstup + dovednost, nástroj, skóre.
- Nářadí a vybavení: kvalita při výrobě (stejný vzorec); dál klesá používáním a stoupá opravou.

## Co kvalita ovlivňuje

| Účinek | Poznámka |
|---|---|
| Výnos / výtěžnost | Vedle množství z dovednosti a skóre. |
| Výživa | Návrh: spíš účinnost jídla než přepis tabulky USDA. Otevřené. |
| Trvanlivost / kazivost | Lepší kvalita typicky vydrží déle. |
| Cena / hodnota směny | [Obchod](../Obchod/_PARAMETRY.md): cena z kvality a vzácnosti. |
| Odolnost a životnost nářadí | Kvalitnější nástroj se méně kazí; opotřebení snižuje jeho `Kvalita` a tím i strop, který dovolí. |
| Herní efekty | Léčení, otrava, posílení z [Výživy](Vyziva_PARAMETRY.md) můžou záviset na kvalitě. |

## Stárnutí a degradace

- Čas a špatné skladování snižují kvalitu potravin (`TrvanlivostDni`, `Kazivost`).
- Používání snižuje kvalitu nářadí, dokud se neopraví — a tím klesá strop dalších výrobků.
- Návrh: zkažené jídlo může přidat efekt `otrava`.
- Rychlost poklesu není rozhodnutá.

## Otevřené otázky

1. Stupnice kvality: spojité 0–100, diskrétní stupně, nebo stupně navenek a číslo uvnitř?
2. **Co přesně je herní skóre činnosti?** Minihra, výsledek ovládání, nebo něco jiného? Má ho i NPC? Je 0–100 vhodný rozsah?
3. Jak sloučit **více dovedností** a **více nástrojů** v jedné akci?
4. Má špatný vstup v receptu výsledek zprůměrovat, nebo ho přebije nejhorší kus?
5. Mění kvalita čísla výživy (kJ), nebo jen herní účinek a cenu?
6. Je kvalita viditelná hráči hned, nebo až po dovednosti?
