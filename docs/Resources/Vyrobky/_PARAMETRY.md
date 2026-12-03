# Skupina: Výrobky

Stav: **kostra**. Zpracované předměty z receptu. Dnešní oddělení od suroviny z terénu a produktu rostliny (`drevo`, `plody`, `zrno`) je **prvotní členění**: výrobky patří do [jednotného katalogu materiálů](../Spolecne/Materialy_PARAMETRY.md) a soubory položek se zatím nestěhují (t1202). Sem patří mimo jiné **lektvary** a **nápoje**. Další větve (jídlo z kuchyně, kované zboží) se doplní stejně.

Recept je **postup** téhož modelu jako sklizeň a bourání ([Zdroje a postupy](../Spolecne/Zdroje_PARAMETRY.md)): podmínky (dovednost, nářadí, případně dílna), vstupy a výstupy jsou materiály. Recept je odemčený **úrovní dovednosti** a často i **typem vstupu**: určená [část](../Spolecne/Casti_PARAMETRY.md) odemyká lepší recept než neurčitý kus (řezník → vaření: z kyčle jde uvařit víc než z `maso_neurcite`). **Nářadí je potřebná součást výroby:** recept vyžaduje typ nástroje a minimální kvalitu; bez toho se výroba neprovede. Výchozí kvalita je z poměru dovedností a nářadí; volitelná minihra ji může zvednout nad default, **nástroj zastropuje**. Žádný druhý vzorec. Viz [Nářadí](../Naradi/_PARAMETRY.md) a [Kvalita](../Spolecne/Kvalita_PARAMETRY.md).

Crafting je **nezávislý na tom, kudy vstup do zásob přišel** (sběr, výroba, koupě, dar). Kdo neumí předchozí postup (třeba řeznictví), koupí určenou porci a vaří dál.

## Parametry receptu (návrh)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Id` | string | — | snake_case | Recept i typ výrobku. |
| `Nazev` | string | — | — | — |
| `Skupina` | enum | — | `lektvar`, `napoj`, … | Podsložka. |
| `Dovednost` | vazba | — | např. `alchymie`, `vareni` | Která dovednost recept odemyká. |
| `UrovenMin` | int | — | 0 = umí ho skoro každý (pořád s nízkou kvalitou) | Minimální úroveň dovednosti k odemčení. Lepší recepty = vyšší práh. |
| `Vstupy` | seznam | — | část organismu, surovina, produkt, `voda`, … | Ingredience + množství. Některé recepty berou jen určenou část (`kycle`), ne `maso_neurcite`. |
| `Nastroje` | seznam | — | typ + `KvalitaMin`, nebo `ruka` | Povinné nářadí. Některé recepty povolují `ruku` (nejnižší stupeň, velmi nízký strop — výsledek mizerný). Jiné chtějí pojmenovaný typ; bez něj výroba neproběhne. Kvalita kusu je strop. |
| `Budova` | vazba? | — | alchymistická dílna, kuchyně | Volitelně. |
| `Vystup` | vazba | — | vyráběná položka | — |
| `Efekty` | seznam | — | léčení, posílení, … | Herní účinek výrobku; může záviset na kvalitě. |

## Podskupiny

| Složka | Obsah |
|---|---|
| [Lektvary](Lektvary/_PARAMETRY.md) | přípravy s účinkem (léčení, protijed, …) z částí rostlin a živočichů |
| [Napoje](Napoje/_PARAMETRY.md) | nápoje (čaj, odvar, kvašené, …) — překryv s lektvary je otázka |

## Vazby

- ← [Dovednosti](../Postava/Dovednosti_PARAMETRY.md): odemčení receptu (postupu) úrovní; fond atributů viz [Zdroje](../Spolecne/Zdroje_PARAMETRY.md).
- ← [Části](../Spolecne/Casti_PARAMETRY.md): ingredience; identifikace na vstupu (řezník, alchymista) odemyká lepší recept než neurčitý kus — tentýž model postupů.
- ← [Suroviny](../Suroviny/_PARAMETRY.md), [produkty rostlin](../Rostliny/Produkty/_PARAMETRY.md): běžné vstupy (prvotní členění [katalogu materiálů](../Spolecne/Materialy_PARAMETRY.md)).
- ← [Naradi](../Naradi/_PARAMETRY.md), [Budovy](../Budovy/_PARAMETRY.md): typ a `KvalitaMin` jako podmínka receptu; kvalita kusu je strop; dílna jako místo.
- → [Kvalita](../Spolecne/Kvalita_PARAMETRY.md), [Výživa](../Spolecne/Vyziva_PARAMETRY.md) / efekty. Šarže výstupu zatím množství + kvalita.
- → [Obchod](../Obchod/_PARAMETRY.md): prodej výrobků a služeb vaření / alchymie.
- ↔ [Zdroje a postupy](../Spolecne/Zdroje_PARAMETRY.md): recept je postup, ne oddělený systém.

## Příklad: vaření z masa

Bez řeznictví je vstup `maso_neurcite` — základní recepty (návrh: jednoduchá pečeně, vývar). Z identifikovaných porcí (kyčle, plec, žebra, vnitřnosti, …) jdou **lepší recepty**, které neurčitý kus nepřijmou. Úroveň **vaření** recept odemyká a určuje kvalitu pokrmu; úroveň **řeznictví** (vlastní, koupená porce, nebo služba) rozhoduje, jestli ten vstup vůbec je. Podrobnosti: [Casti — Řezník](../Spolecne/Casti_PARAMETRY.md).

Jídlo zatím nemá vlastní podsložku; až přibude, postaví se stejně jako lektvary.

## Otevřené otázky

1. Jsou lektvary a nápoje dvě skupiny, nebo nápoj je typ lektvaru?
2. Jde recept „uhodnout“ bez odemčení (s velkým rizikem), nebo je zamčený natvrdo?
3. Smí kuchař do lepšího receptu dosadit neurčitý kus s trestem ke kvalitě, nebo je vstup tvrdá podmínka?
4. Které konkrétní recepty a činnosti povolují `ruku`?
