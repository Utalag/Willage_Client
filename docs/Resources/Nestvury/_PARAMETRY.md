# Skupina: Nestvůry

Stav: **kostra**. V kódu nejsou. Tahle skupina je **herní role** hrozby nebo lovu, ne taxonomie.

Skupina **dědí** [kvalitu](../Spolecne/Kvalita_PARAMETRY.md): výsledek práce je *f*(dovednosti, kvalita nářadí, herní skóre činnosti, volitelně kvalita vstupu); nástroj výsledek zastropuje.

Druh (vlk, …) patří do [Živočichové](../Zivocichove/_PARAMETRY.md) se značkou `Role` = `hrozba` a/nebo `lovne`. Zde zůstávají bojové parametry (životy, kořist), které do čeledi nepatří. Boj je v navrhovaném pořadí obsahu až na konci.

## Parametry definice (návrh)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Id` | string | — | snake_case | Stabilní identifikátor. |
| `Nazev` | string | — | — | Zobrazovaný název. |
| `Typ` | enum | — | zvíře / hrozba? | Rozlišení lovu a útoku. |
| `Zivoty` | ? | — | ? | Model boje není rozhodnutý. |
| `Odolnost` | vazba | — | — | Vůči typům poškození ze [Zbrane](../Zbrane/_PARAMETRY.md). |
| Kořist | seznam | — | ? | Co padne po lovu (produkty; kůže zatím nemá skupinu). |

## Vazby

- ← [Zbrane](../Zbrane/_PARAMETRY.md): poškození, dosah.
- → [Prostredi](../Prostredi/_PARAMETRY.md): výskyt (den/noc, později biom).
- → [Zivocichove](../Zivocichove/_PARAMETRY.md): taxonomický druh.
- → [Budovy](../Budovy/_PARAMETRY.md): obrana vesnice, až bude boj.

## Příklad (návrh, ne rozhodnutí)

Zatím bez konkrétního druhu — nejdřív je potřeba rozhodnutí, jestli první verze boj vůbec má.

## Otevřené otázky

1. Má první verze nestvůry a lov, nebo jen vesnici bez boje?
2. Jsou hospodářská zvířata tahle skupina, nebo zvlášť?
