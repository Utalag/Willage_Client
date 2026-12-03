# Rasy a druhy (definice)

Stav: **kostra**. Rozhodnutí Jana z 3. 12. 2026. Není to katalog ras ani implementace. Souhrn: [Principy postavy](../Principy/Postava_PRINCIPY.md).

**Definice** rasy nebo druhu je společná pro **hratelné rasy** i **nestvůry**: nese anatomii (například počet nohou a části těla) a rozsahy pěti základních atributů. Konkrétní bytost ve světě (postava, vesničan, jedinec nestvůry) je **instance** oddělená od této definice — skládá se z komponent, není to jeden objekt se vším najednou.

Seznam ras teď nezavádíme. **Člověk je jedna z hratelných ras, ne jediná.**

Anatomie se napojuje na společný blok [Části](../Spolecne/Casti_PARAMETRY.md): definice říká, z jakých částí tělo je (a kolik jich je, kde to dává smysl). Pravidla odhalení, výtěžnosti a receptů zůstávají u částí.

Taxonomie živočichů v [Živočichové](../Zivocichove/_PARAMETRY.md) zůstává. Definice rasy se na taxon **může** odkázat, ale nesplývá s čeledí ani s herní rolí hrozby v [Nestvůry](../Nestvury/_PARAMETRY.md).

Definice zároveň říká, **které moduly** ze [společného popisu tvora](../Spolecne/Tvor_PARAMETRY.md) a [katalogu modulů](../Spolecne/Moduly_PARAMETRY.md) druh nabízí. Základ může být **zvěř, nebo humanoid**. Ne každý druh má každý modul (ochočení jen pod prahem inteligence, přesvědčení typicky u inteligentních, …). Instance pak má jen ty moduly, které definice povolí.

Inspirace oddělení definice a instance, anatomie a volitelných částí: [42](../ZDROJE.md) (starší pokus *HeroesOfLegends_V2*). Přebíráme jen směr „má jen to, co platí“, ne jejich model ani čísla. Obecný výklad polí: [43](../ZDROJE.md).

## Parametry definice (návrh)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Id` | string | — | snake_case | Identifikátor rasy / druhu. Konkrétní hodnoty zatím nezavádíme. |
| `Nazev` | string | — | — | Zobrazovaný název. |
| `Hratelna` | bool | — | ? | Zda jí může být hráčova postava (a typicky i NPC). Člověk ano; další později. |
| `Taxon` | vazba? | — | volitelné | Odkaz na druh v [Živočichové](../Zivocichove/_PARAMETRY.md), pokud dává smysl. |
| `PocetNohou` | int? | — | ? | Příklad anatomie; další rozměry doplnit později. |
| `Casti` | seznam | — | viz [Části](../Spolecne/Casti_PARAMETRY.md) | Části těla této rasy / tohoto druhu (včetně počtu, kde to dává smysl). |
| `RozsahyAtributu` | mapa | stupeň | min–max u použitelných z pěti atributů | Typický rozsah **stupně** atributu u této definice. Čísla teď nezavádíme. Atribut, který se na druh nevztahuje (často charisma), se sem nepřipojuje. |
| `SkupinaPohybu` | enum | — | humanoid, zvěř, letec, vodní, … | Výchozí skupina pohybu druhu; určuje pohybové komponenty. Seznam otevřený. |
| `Moduly` | seznam id | — | viz [Moduly](../Spolecne/Moduly_PARAMETRY.md), [Popis tvora](../Spolecne/Tvor_PARAMETRY.md) | Které moduly druh nabízí (jádro živé bytosti, anatomie, atributy, životaschopnost / úroveň, boj, přesvědčení, ochočení, povolání, …). Co tu není, instance nemá. |

## Instance (nepatří do této definice)

Postava, NPC a konkrétní nestvůra nesou **odkaz na tuto definici** a své vlastní hodnoty jako **komponenty** ze [společného popisu](../Spolecne/Tvor_PARAMETRY.md) (jen ty, které definice povolí: stupeň a bonus atributů, úroveň, povolání, dovednosti, vitalita, útok a obrana, …). Sem se neslučují teritorium ani role hrozby — ty zůstávají u [Nestvůry](../Nestvury/_PARAMETRY.md).

## Vazby

- → [Části](../Spolecne/Casti_PARAMETRY.md): anatomie definice (jaké části, kolik jich je); výtěžnost a identifikace zůstávají u částí.
- → [Atributy](Atributy_PARAMETRY.md): rozsahy stupňů u definice; stupeň a bonus u instance.
- → [Postava](_PARAMETRY.md), [NPC](../NPC/_PARAMETRY.md): instance hratelné (nebo jiné) rasy.
- → [Nestvůry](../Nestvury/_PARAMETRY.md): stejná definice druhu; zde zůstává herní role hrozby / lovu.
- → [Živočichové](../Zivocichove/_PARAMETRY.md): volitelný odkaz na taxon.
- → [Moduly](../Spolecne/Moduly_PARAMETRY.md), [Popis tvora](../Spolecne/Tvor_PARAMETRY.md): katalog a skládání (P12–P15).
- → [Principy postavy](../Principy/Postava_PRINCIPY.md): souhrn rozhodnutí (P8, P9, P12–P15).

## Otevřené otázky

1. Jaký bude první seznam **hratelných ras**, a které definice jsou jen pro nestvůry?
2. Generuje se stupeň atributu jedince z rozsahu rasy **kostkami**, volbou, nebo jinak?
3. Ovlivňuje rasa fondy dovedností **jen přes stupeň** atributu, nebo má i další úpravy fondu?
4. Které anatomické údaje patří do definice vedle počtu nohou a seznamu částí (výška, hmotnost, …)?
5. Jak se fantastická rasa vztahuje k taxonomii v [Živočichové](../Zivocichove/_PARAMETRY.md) — vždycky odkaz na taxon, nebo někdy jen tahle definice?
6. Které **moduly** jsou u hratelné rasy povinné a které u nestvůry typicky chybí? Kdy je základ zvěř a kdy humanoid?
