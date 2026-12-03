# Povolání postavy

Stav: **kostra**. Obecné, bez seznamu a bez čísel. Povolání z Dračího doupěte se **nepřebírají**; budou **upravená pro Willage** (Jan, 3. 12. 2026).

Povolání je něco jiného než [dovednost](Dovednosti_PARAMETRY.md). [Úroveň postavy](_PARAMETRY.md) dovoluje začít se učit **některá** povolání. Dovednosti se učí **doplňkově**, nad rámec povolání. Stejný princip platí i pro [NPC](../NPC/_PARAMETRY.md). Souhrn: [Principy postavy](../Principy/Postava_PRINCIPY.md).

## Parametry (návrh)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Id` | string | — | snake_case | Identifikátor povolání. Konkrétní hodnoty zatím nezavádíme. |
| `Nazev` | string | — | — | Zobrazovaný název. |
| `UrovenPostavyMin` | int? | úroveň postavy | ? | Od které úrovně postavy (NPC) se toto povolání smí začít učit. Prahy doplnit později. |
| `UrovenPovolani` | int? | — | od 0 / 1? | Případná úroveň v povolání, oddělená od úrovně dovednosti. Zda existuje, je otevřené. |

Co povolání přesně dává (přístup k receptům, výchozí dovednosti, oprávnění k oboru, …), **doplnit později**.

## Vazby

- ← [Postava](_PARAMETRY.md) / [NPC](../NPC/_PARAMETRY.md): kdo povolání umí nebo se ho učí; vstupní podmínka je `UrovenPostavy`.
- → [Dovednosti](Dovednosti_PARAMETRY.md): dovednosti se učí navíc, ne jako náhrada povolání.
- → [Učení](Dovednosti_PARAMETRY.md#učení): strop učitel − 5 platí i při předávání činnosti; zda se stejným pravidlem učí i povolání, je otevřené.
- → [Výrobky](../Vyrobky/_PARAMETRY.md), [Obchod](../Obchod/_PARAMETRY.md): později přístup k receptům a službám.

## Otevřené otázky

1. Jaký bude první seznam willageovských povolání?
2. Kolik povolání smí jedna postava (nebo NPC) držet najednou?
3. Co povolání dává oproti volně učeným dovednostem?
4. Učí se povolání stejným učením (strop −5), nebo jiným postupem?
5. Existuje `UrovenPovolani`, nebo stačí „má / nemá“ plus úroveň postavy?
