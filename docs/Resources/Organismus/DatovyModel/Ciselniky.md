# Číselníky

Stav: **návrh k odsouhlasení**, ne hotové definice v kódu.
Pravidlo: [00-architektura.md](00-architektura.md). České hodnoty v Resources se tímto souborem neruší — sloupec Mapování je převod.

## Pevné enumy

### AnimalSex

| Hodnota | Význam |
| --- | --- |
| `Unknown` | nezjištěno |
| `Male` | samec |
| `Female` | samice |
| `Hermaphrodite` | hermafrodit |
| `Asexual` | bez pohlaví / nepohlavní jedinec |

### LifeStage

`Embryo`, `Newborn`, `Juvenile`, `Adolescent`, `Adult`, `Senior`, `Dead`.

Prahy věku podle druhu doplnit. `Dead` je fáze záznamu, ne samostatný systém mrtvol.

### ActivityPeriod

| Enum | Resources `Aktivita` |
| --- | --- |
| `Diurnal` | `denni` |
| `Nocturnal` | `nocni` |
| `Crepuscular` | `soumrakova` |
| `Cathemeral` | v Resources zatím není |

### DietType

| Enum | Resources `DruhStravy` |
| --- | --- |
| `Herbivore` | `bylozravec` |
| `Carnivore` | `masozravec` |
| `Omnivore` | `vsezravec` |
| `Insectivore` | doplnit do Resources, pokud bude potřeba |
| `Piscivore` | stejně |
| `Frugivore` | stejně |
| `Nectarivore` | stejně |

### SocialStructure

| Enum | Resources `StadniChovani` (přibližně) |
| --- | --- |
| `Solitary` | `samotar` |
| `Pair` | pár — doplnit |
| `Family` | rodina |
| `Pack` | `smecka` |
| `Herd` | `stadni` / stádo |
| `Flock` | `hejno` |
| `Colony` | kolonie |
| `Swarm` | `roj` |

`tlupa` z Resources nemá samostatnou hodnotu — dočasně `Family` nebo `Herd`; rozhodnutí v TODODodo.

### ReproductionType

`Sexual`, `Asexual`.

### ReproductionMode

`Oviparous` (vejcorodí), `Viviparous` (živorodí), `Ovoviviparous`.

### TamingDifficulty

| Enum | Resources |
| --- | --- |
| `AlreadyTame` | `uz_ochocen` |
| `Low` | `nizka` |
| `Medium` | `stredni` |
| `High` | `vysoka` |
| `PracticallyImpossible` | `prakticky_nemozna` |

### DangerLevel

`VeryLow`, `Low`, `Medium`, `High` ↔ `velmi_nizka` … `vysoka`. Mezistupně sjednotit s Resources.

### SpeciesIntelligence

`Low`, `Medium`, `High` ↔ `nizsi`, `stredni`, `vysoka`.
Není atribut jedince `inteligence`.

### EmotionCategory

Osm kategorií (enum): `Joy`, `Sadness`, `Fear`, `Anger`, `Surprise`, `Disgust`, `Affection`, `Calmness`.

### MoodType

Jen **dopočítaný** štítek: `Neutral`, `Happy`, `Excited`, `Calm`, `Tense`, `Stressed`, `Sad`, `Depressed`, `Apathetic`.
Neukládá se jako volba.

### RelationshipType

Dočasný enum: `Stranger`, `Acquaintance`, `Friend`, `CloseFriend`, `Mate`, `Family`, `Rival`, `Enemy`.
Míchá druh vazby a nepřátelství — rozdělit, viz TODODodo.

### ConflictPhase

`Initiation`, `Escalation`, `Confrontation`, `Resolution`, `DeEscalation`, `Aftermath`, `Closed`.

### ConflictResolution

`Withdrawal`, `Negotiation`, `Compromise`, `Intimidation`, `Submission`, `Combat`, `Mediation`, `Reconciliation`, `Separation`, `Expulsion`.

### ConflictCharacter

`Destructive`, `Constructive`, `Competitive`, `Survival`.

### VulnerabilityCode

`A` … `P` (význam v sumData, sekce Zranitelnost). `CPlus`, `DPlus`, `HPlus`, `PPlus` jako příznak na položce, ne další písmeno.

### HungerLevel

Dopočítaný štítek z `Hunger.Value` (výpočty běží na floatu):

| Enum | Rozsah (návrh) |
| --- | --- |
| `Satiated` | 0–10 |
| `SlightlyHungry` | 11–30 |
| `Hungry` | 31–50 |
| `VeryHungry` | 51–70 |
| `Starving` | 71–90 |
| `Critical` | 91–100 |

### ThirstLevel

Stejná pásma jako HungerLevel: `Hydrated`, `SlightlyThirsty`, `Thirsty`, `VeryThirsty`, `Dehydrated`, `Critical`.

### DigestionStatus

Dopočítané: `Empty`, `Digesting`, `Full` — z `DigestiveLoad` / kapacity zásobníku.

### SizeClass (třída velikosti)

Přepočet DD: **1 sáh = 1 m**, **1 coul = 1 cm**.

| Enum | Popis | Horní mez třídy (přibližně) |
| --- | --- | --- |
| `A0` | drobní tvorové do velikosti obyčejné krysy | 25 cm (25 coulů) |
| `A` | menší nebo stejně velký jako trpaslík | 1,5 m (1,5 sáhu) |
| `B` | větší než trpaslík, menší nebo stejný jako člověk | 2 m |
| `C` | větší než člověk, menší nebo stejný jako obr | 3 m |
| `D` | větší než obr, menší než drak | 20 m |
| `E` | stejný jako drak nebo větší | bez horní meze |

`SizeClass` je **obecné označení**. Přesné rozměry (`HeightM`, `LengthM`, `MassKg`) jsou čísla v [02-biologie.md](02-biologie.md).  
Referenční kůň z bestiáře: **C**.

## Katalogy (ne enumy)

Nové položky se přidávají v datech.

| Katalog | Příklady | Poznámka |
| --- | --- | --- |
| `SpeciesCatalog` | `vlk_obecny`, `jelen_evropsky` | = `SpeciesDefinition`, ne enum druhů |
| `AnimalGroupCatalog` | `prace`, `dravec`, `humanoid`, `lovna_zver`, `hrozba` | základní herní skupiny; **nahrazuje uloženou biologickou taxonomii** |
| `RoleCatalog` | `npc`, `hospodarske`, `lovne`, `hrozba` | Resources; mapuje se na `AnimalGroupCatalog` |
| `NeedCatalog` | Hunger, Thirst, Sleep, Safety, Companionship | |
| `EmotionCatalog` | Grief, Jealousy, Curiosity, Frustration | mimo 8 kategorií enumu; kategorie může být `EmotionCategory` |
| `PersonalityTraitCatalog` | Sociability, Aggression, Curiosity, Patience | hodnota 0–100 |
| `BehaviorCatalog` | Eat, Drink, Hunt, Escape, Explore, Groom | |
| `InstinctCatalog` | Hunting, Hiding, Migration, Nesting | |
| `ConflictCauseCatalog` | ResourceScarcity, Fear, Dominance, Jealousy | |
| `AnatomyCatalog` | Head, Torso, Heart, Limbs | strom, ne pevný seznam v kódu |
| `DiseaseCatalog` | jednotlivé nemoci | prázdné, dokud nebude Health |
| `InjuryCatalog` | Fracture, Wound, Burn, Bite | |
| `CommunicationSignalCatalog` | WarningCall, MatingCall, ThreatDisplay | |
| `EnvironmentPreferenceCatalog` | Forest, Grassland, Mountain, Wetland, Village | výskyt; biomy nejsou enum |
| `MoodFactorCatalog` | Physiological, Occupational, Social, … | faktory nálady |
| `MemoryKindCatalog` | Attack, Food, Ally | neuzavřeno |

## Co zůstává číslo

Hlad a další potřeby 0–100, atributy, životy, intenzita emoce, skóre vztahu, Happiness −100…100, násobič zranitelnosti.
