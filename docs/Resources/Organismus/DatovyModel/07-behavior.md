# 7. Behavior

Stav: **kostra**. Katalog: [sumData.md](../sumData.md) — Behavior jako výstupní vrstva (DecisionMaking zatím ne).

Behavior je **co jedinec dělá**. Není to Need, Emotion ani Relationship.
Hunting uspokojuje Hunger; Play uspokojuje Stimulation.

## Objekty

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `InstinctProfile` | Species | váhy položek `InstinctCatalog` (lov, úkryt, migrace, hnízdění, …) |
| `BehaviorState` | Instance | aktuální aktivita (`BehaviorCatalog` id), cíl (`TargetId` / místo), zbývající čas |
| `DecisionInput` | computed | Needs + Emotions + Mood + Relationships + Memory → výběr aktivity |

Algoritmus rozhodování se **nepíše**. Rozhraní: vstupy výše, výstup = id aktivity + cíl.

`Pozice` (`Vector3`, metry) patří instanci ve světě, ne druhu. Až bude napojení na Prostředí.

## Enum vs katalog

| | |
| --- | --- |
| Katalog | `BehaviorCatalog` (Eat, Drink, Hunt, Escape, Explore, Groom, …), `InstinctCatalog` |
| Enum | ne pro seznam činností |

Konfliktní jednání (ústup, souboj, …) jsou `ConflictResolution` v [05](05-social.md); Behavior je provede.

## Doplnit

- Priorita, když se potřeby bijí (zvíře ≠ NPC žebříček)
- Zjednodušená sada činností zvěře (t1180): potrava, voda, útěk, stádo, odpočinek, migrace
- Co je cíl aktivity (entita, bod, skupina)
