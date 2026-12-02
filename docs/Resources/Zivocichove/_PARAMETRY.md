# Říše: Živočichové (Animalia)

Úroveň: **říše**. Kostra hierarchie, stejné dědění jako u [Rostlin](../Rostliny/_PARAMETRY.md) (pravidlo v [../README.md](../README.md)). Konkrétní čeledi a druhy zatím nedoplňujeme.

## Identifikace

| Parametr | Hodnota |
|---|---|
| `Id` | `zivocichove` |
| `Nazev` | Živočichové |
| `NazevLatinsky` | Animalia |

## Úrovně (složky)

Říše → **kmen** (ne oddělení) → třída → řád (jen údaj u čeledi, bez složky) → čeleď → rod → druh.

V kostře jsou jen kmeny a třídy, aby bylo vidět členění:

| Úroveň | Taxon | Složka |
|---|---|---|
| kmen | Strunatci (Chordata) | [Strunatci](Strunatci/_PARAMETRY.md) |
| třída | Savci (Mammalia) | [Savci](Strunatci/Savci/_PARAMETRY.md) |
| třída | Ptáci (Aves) | [Ptaci](Strunatci/Ptaci/_PARAMETRY.md) |
| kmen | Členovci (Arthropoda) | [Clenovci](Clenovci/_PARAMETRY.md) |

Příklad cesty, až přibude druh (složky řádu, čeledi, rodu a druhu se založí stejně jako u rostlin): člověk moudrý — Strunatci → Savci → (řád Primáti) → Hominidé → Homo → *Homo sapiens*.

## Parametry říše (návrh)

Nižší úroveň dědí a jen přidává nebo přepisuje.

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Id` | string | — | `snake_case` | Taxon. |
| `Nazev`, `NazevLatinsky` | string | — | — | — |
| `Role` | seznam značek | — | `npc`, `hospodarske`, `lovne`, `hrozba` | Herní užití, **ne** složka. Analogie k `UzitkovaKategorie` u rostlin. |
| `Pozice` | Vector3 | m | — | Instance ve světě je vždy **druh**. |

Jedlé produkty živočicha (maso, mléko, vejce) použijí stejný blok [Spolecne/Vyziva_PARAMETRY.md](../Spolecne/Vyziva_PARAMETRY.md) jako rostliny. Hodnoty se doplní, až budou druhy.

Druh má seznam `Casti`. Úroveň dovednosti řídí výtěžnost, identifikaci a navazující recepty. Bez [řeznictví](../Postava/Dovednosti_PARAMETRY.md#příklad-řezník) vznikne jen neurčitý kus `maso_neurcite` a omezené množství; mistr vytěží celé tělo a identifikuje kyčle, plec, žebra, vnitřnosti, kůži, kosti, tuk (každá se svou kvalitou). Alchymista navíc vidí žlázu, krev, kosti jako ingredience lektvarů. Schéma a tabulka: [Spolecne/Casti_PARAMETRY.md](../Spolecne/Casti_PARAMETRY.md).

## Vazba na herní skupiny

- [NPC](../NPC/_PARAMETRY.md) popisuje **roli** vesničana (práce, potřeby), ne čeleď. Druh (typicky člověk) žije v této taxonomii; `Role` obsahuje `npc`.
- [Nestvury](../Nestvury/_PARAMETRY.md) popisuje **roli** hrozby nebo lovu (`hrozba`, `lovne`). Taxon (vlk, …) sem patří jako druh, až ho doplníme.
- Hospodářská zvířata nemají vlastní kořenovou skupinu: jsou druhy zde se značkou `hospodarske`. To je návrh, viz otázky.
- [Části](../Spolecne/Casti_PARAMETRY.md) a [Výrobky](../Vyrobky/_PARAMETRY.md): řeznictví (maso a porce → vaření) a alchymie (žláza, krev, kosti → lektvary), jen s dovedností.

## Otevřené otázky

1. Stačí značky `Role`, nebo mají hospodářská zvířata vlastní herní skupinu vedle NPC a nestvůr?
2. Je hráčova [postava](../Postava/_PARAMETRY.md) také druh *Homo sapiens* v této říši, nebo jen herní ovládání?
3. Jaké druhy mírné Evropy doplnit jako první příklady (slepice, kráva, vlk, …)?

Skupina **dědí** [kvalitu](../Spolecne/Kvalita_PARAMETRY.md): výchozí výsledek je z poměru dovedností a nářadí; volitelná minihra ho může zvednout nad default, nástroj zastropuje.
