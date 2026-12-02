# Skupina: Vybavení

Stav: **kostra**. Oblečení, batoh a další nošené předměty, které nejsou nářadí ani zbraň.

Skupina **dědí** [kvalitu](../Spolecne/Kvalita_PARAMETRY.md): výsledek práce je *f*(dovednosti, kvalita nářadí, herní skóre činnosti, volitelně kvalita vstupu); nástroj výsledek zastropuje.

## Parametry definice (návrh)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Id` | string | — | snake_case | Stabilní identifikátor. |
| `Nazev` | string | — | — | Zobrazovaný název. |
| `Slot` | enum | — | ? (hlava, tělo, nohy, záda, …) | Kam se předmět navléká. |
| `BonusNosnosti` | ? | podle modelu inventáře | ? | Např. batoh. |
| Recept | vazba | — | — | Typicky vlákna, kůže (kůže zatím není skupina), později kovy. |

## Vazby

- → [Postava](../Postava/_PARAMETRY.md) a později [NPC](../NPC/_PARAMETRY.md): sloty.
- ← [Rostliny/Produkty](../Rostliny/Produkty/_PARAMETRY.md): `vlakna` (a později jiné produkty) jako vstup receptu.
- ← [Budovy](../Budovy/_PARAMETRY.md): dílna / krejčovství.

## Příklad (návrh, ne rozhodnutí)

Batoh ve slotu „záda“ zvětší nosnost; ušije se z `vlakna`.

## Otevřené otázky

1. Jaké sloty v první verzi stačí?
2. Patří sem i brnění, nebo až ke zbraním / boji?
