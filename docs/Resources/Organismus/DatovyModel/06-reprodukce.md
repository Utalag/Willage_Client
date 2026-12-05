# 6. Reprodukce

Stav: **kostra**. Biologické stavy sem. Sociální párování je vztah `Mate` v [05](05-social.md). Potřeba reprodukce je Need v [03](03-needs.md).

Hospodářský [Chov](../../Spolecne/Chov_PARAMETRY.md) (krmivo, ustájení, mléko, vlna) **sem nepatří** — jen odkaz. Sem patří páření, březost / inkubace, porod, rodičovství.

## Objekty

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `ReproductionRules` | Species | `ReproductionType`, `ReproductionMode`, délka březosti / inkubace, počet mláďat (rozsah), věk dospělosti |
| `ReproductionState` | Instance | `IsPregnant` nebo sezení, den cyklu, `PartnerId?`, péče o potomky (odkazy na `AnimalInstance.Id`) |

## Enum vs katalog

| | |
| --- | --- |
| Enum | `ReproductionType` (Sexual, Asexual), `ReproductionMode` (Oviparous, Viviparous, Ovoviviparous) |
| Číslo | `BrezostDny`, `PocetMladat` min/max, `AgeDays` prahy fází |
| Katalog | ne (druhové odchylky jsou čísla na `SpeciesDefinition`) |

`LifeStage` potomka začíná `Embryo` / `Newborn` podle módu — prahy v [01](01-identita-taxonomie.md).

## Doplnit

- Kdo může být `PartnerId` (pohlaví, druh, příbuznost)
- Rodičovská péče jako Need vs. stav
- Sezónnost říje
- Mapování na `BrezostDny` / `PocetMladat` v `Zivocichove`
