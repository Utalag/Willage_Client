# 5. Social

Stav: **kostra**. Katalog: [sumData.md](../sumData.md) — Relationships, Hierarchy, Groups, Conflict System.

Tři oddělené věci: vztah ke konkrétnímu jedinci ≠ postavení ve skupině ≠ členství.

## Objekty

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `RelationshipState` | Instance (hrana A→B) | `SourceId`, `TargetId`, skóre, `RelationshipType` |
| `Group` | svět (ne uvnitř jedince) | identita skupiny, typ |
| `GroupMembership` | Instance | `GroupId`, role |
| `HierarchyScores` | Instance × Group | Authority, Dominance, Prestige, Power, Experience, Wealth |
| `Conflict` | svět | typ, příčina, fáze, účastníci, intenzita |

Vztah je evidovaný oběma směry; hodnoty **nemusí** být symetrické (A→B ≠ B→A).

Skóre vztahu (0–100, návrh): Affection, Friendship, Love, Trust, Respect, Fear, Loyalty, Attachment, Rivalry, Hostility.

## Enum vs katalog

| | |
| --- | --- |
| Enum (dočasný) | `RelationshipType`: Stranger, Acquaintance, Friend, CloseFriend, Mate, Family, Rival, Enemy — **míchá typ a valenci**, rozdělit (TODODodo) |
| Enum | `ConflictPhase`, `ConflictResolution`, `ConflictCharacter` (Destructive / Constructive / Competitive / Survival) |
| Katalog | `ConflictCauseCatalog`, `CommunicationSignalCatalog`, typ skupiny může začít jako enum `SocialStructure` a konkrétní skupina je instance |
| Číslo | skóre vztahu, hierarchie, `Intensity` konfliktu |

`Conflict` nevybírá vítěze. Jednání řeší [07](07-behavior.md).

Sociální potřeby (Companionship, …) jsou `NeedCatalog`, ne kopie Relationship.

## Doplnit

- Rozdělit `RelationshipType` na druh vazby vs. nepřátelství
- Zda Friendship/Love jsou skóre, typ, nebo obojí
- Hierarchie: které osy platí pro samotářský druh
- Communication zatím bez signálového modelu
