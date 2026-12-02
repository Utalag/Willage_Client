# Skupina: Výrobky

Stav: **kostra**. Zpracované předměty z receptu — ne surovina z terénu a ne surový produkt rostliny (`drevo`, `plody`, `zrno`). Sem patří mimo jiné **lektvary** a **nápoje**. Další větve (jídlo z kuchyně, kované zboží) se doplní stejně.

Recept je odemčený **úrovní dovednosti**. Výsledná kvalita výrobku je stejný vzorec jako u všeho: *f*(dovednosti, kvalita nářadí, herní skóre, volitelně kvalita ingrediencí); **nástroj zastropuje** výsledek. Viz [Kvalita](../Spolecne/Kvalita_PARAMETRY.md).

## Parametry receptu (návrh)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Id` | string | — | snake_case | Recept i typ výrobku. |
| `Nazev` | string | — | — | — |
| `Skupina` | enum | — | `lektvar`, `napoj`, … | Podsložka. |
| `Dovednost` | vazba | — | např. `alchymie`, `vareni` | Která dovednost recept odemyká. |
| `UrovenMin` | int | — | 0 = umí ho skoro každý (pořád s nízkou kvalitou) | Minimální úroveň dovednosti k odemčení. Lepší recepty = vyšší práh. |
| `Vstupy` | seznam | — | část organismu, surovina, produkt, `voda`, … | Ingredience + množství. Části z [Casti](../Spolecne/Casti_PARAMETRY.md) vyžadují, aby je postava uměla získat. |
| `Nastroje` | seznam | — | kotlík, hmoždíř, … | Nářadí / vybavení dílny; jejich kvalita je strop. |
| `Budova` | vazba? | — | alchymistická dílna, kuchyně | Volitelně. |
| `Vystup` | vazba | — | vyráběná položka | — |
| `Efekty` | seznam | — | léčení, posílení, … | Herní účinek výrobku; může záviset na kvalitě. |

## Podskupiny

| Složka | Obsah |
|---|---|
| [Lektvary](Lektvary/_PARAMETRY.md) | přípravy s účinkem (léčení, protijed, …) z částí rostlin a živočichů |
| [Napoje](Napoje/_PARAMETRY.md) | nápoje (čaj, odvar, kvašené, …) — překryv s lektvary je otázka |

## Vazby

- ← [Dovednosti](../Postava/Dovednosti_PARAMETRY.md): odemčení receptu úrovní.
- ← [Části](../Spolecne/Casti_PARAMETRY.md): ingredience, které vidí specialista.
- ← [Suroviny](../Suroviny/_PARAMETRY.md), [produkty rostlin](../Rostliny/Produkty/_PARAMETRY.md): běžné vstupy.
- ← [Naradi](../Naradi/_PARAMETRY.md), [Budovy](../Budovy/_PARAMETRY.md): strop kvality a místo výroby.
- → [Kvalita](../Spolecne/Kvalita_PARAMETRY.md), [Výživa](../Spolecne/Vyziva_PARAMETRY.md) / efekty.
- → [Obchod](../Obchod/_PARAMETRY.md): prodej výrobků a služeb vaření / alchymie.

## Otevřené otázky

1. Jsou lektvary a nápoje dvě skupiny, nebo nápoj je typ lektvaru?
2. Jde recept „uhodnout“ bez odemčení (s velkým rizikem), nebo je zamčený natvrdo?
