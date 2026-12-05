# 4. Psychologie

Stav: **kostra**. Katalog: [sumData.md](../sumData.md) — Personality, Emotional System, Mood System.

Vrstvy se nesmí slít: Personality (dlouhodobá) ≠ Emotion (událost) ≠ Mood (hodiny) ≠ Mental health (dny–týdny).

## Objekty

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `PersonalityGenes` | Genetics | `Innate` skóre rysů 0–100 |
| `PersonalityState` | Instance | `Acquired` + **computed** `Effective = clamp(Innate + Acquired)` |
| `EmotionalState` | Instance | `Type` nebo `CatalogId`, `Intensity` 0–100, `Duration`, `Trigger`, `SourceEntityId?` |
| `MoodState` | Instance | parametry (Happiness −100…100, Stress, …); blíží se k `M_target` |
| `MoodFactorInstance` | Instance | `FactorId`, `Value` −100…100, `Weight`, `Sensitivity`, `Duration`, `Trend` |
| `MentalHealthState` | Instance | slot (chronický stres, odolnost) — pole doplnit |

`MoodType` je **computed** štítek z prahů, ne volba hráče a ne uložený enum jako zdroj pravdy.

`M_target = Σ(F·W·S) / Σ(W·S)`. Dynamika: exponenciální přiblížení (sumData).

## Enum vs katalog

| | |
| --- | --- |
| Enum | `EmotionCategory` — 8 kategorií (Joy, Sadness, Fear, Anger, Surprise, Disgust, Affection, Calmness) |
| Katalog | `EmotionCatalog` (Grief, Jealousy, Curiosity, …), `PersonalityTraitCatalog`, `MoodFactorCatalog` |
| Computed enum | `MoodType` (Neutral, Happy, Excited, Calm, Tense, Stressed, Sad, Depressed, Apathetic) |

Osobnostní skóre nejsou enum (Sociability 0–100 je číslo; název rysu je katalog).

## Doplnit

- Vzorec `Effective`
- Které emoce má který druh (`—` = v abstrakci nepoužívat)
- MoodFactor definice (8 kategorií) jako data, ne vlastnosti třídy natvrdo
- Mapování `Stres` / `Stesti` z ZivaBytost → Mood / Mental health
