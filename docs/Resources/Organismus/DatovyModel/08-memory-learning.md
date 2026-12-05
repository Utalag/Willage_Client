# 8. Memory a Learning

Stav: **kostra**. V sumData je oblast označená jako zatím ne.

Sem **nepatří** učení dovedností postavy (strop učitel − 5, fond bodů). To je meta-progression hráče / NPC v Resources.

Sem patří paměť zvířete a rysy získané zkušeností.

## Objekty

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `MemoryRecord` | Instance | co, kdy, `SourceEntityId?`, vazba na emoci / konflikt, síla vzpomínky |
| `AcquiredTraitDelta` | Instance | změna osobnostního rysu (viz [04](04-psychologie.md) `Acquired`) |
| `LearnedResponse` | Instance | podnět → preferovaná aktivita (katalog), vzniklá opakováním |

`PersonalityGenes` zůstávají ve genetice. Paměť je jen instance.

## Enum vs katalog

| | |
| --- | --- |
| Katalog | typ vzpomínky lze přidat do `MemoryKindCatalog` (útok, potrava, spojenec) — zatím neuzavírat jako enum |
| Číslo | síla / stáří vzpomínky |

Řetězec z katalogu: plachost (Personality) → vzpomínka na vlka (Memory) → strach (Emotion) → útěk (Behavior).

## Doplnit

- Zapomínání (decay síly)
- Zda mládě dědí `LearnedResponse` (ne — default jen genetika)
- Kapacita paměti
