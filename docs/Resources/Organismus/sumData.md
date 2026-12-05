# Entita — pracovní katalog (sumData)

Nezávislý sešit: sbírá z ostatních `_PARAMETRY.md`, zde skládá, kategorizuje a doplňuje.
Dopočítané parametry jsou označené **dopočítané** včetně logiky.

Zdroje (sběr): `Spolecne/ZivaBytost_PARAMETRY.md`, `Spolecne/Vyziva_PARAMETRY.md`, … — oficiální soubory se odtud nemění.

## Osnova

1. [Cílová architektura](#cílová-architektura)
2. [Entita](#entita)
   1. Identita (ID, Name, Druh, magické, Uroven, [Nejčastější výskyt](#identita--výskyt))
   2. [Atributy](#atributy) ← herní stats (Síla…); ≠ Personality
   3. [Needs System](#needs-system) ← univerzální registry potřeb + profily druhu
   4. [Fyziologie](#fyziologie) ← Biology.Physiology + [02-fyziologie.md](DatovyModel/02-fyziologie.md)
   5. [Životy](#životy) ← 1–6 za úroveň
   6. [Mana](#mana) ← později tabulka (Inteligence / Obratnost dle povolání)
   7. [Zranitelnost](#zranitelnost) ← typy útoků A–P × násobič poškození
   8. [Social Behavior](#social-behavior) ← Social
      - [Relationships](#relationships--vztahy) / [Hierarchy](#social-hierarchy--sociální-hierarchie) / [Groups](#groups--skupiny)
      - [Affection & Emotional Bonds](#affection--emotional-bonds-náklonnost-a-citové-vazby)
      - [Conflict System](#conflict-system)
   9. [Personality System](#personality-system-systém-osobnosti) ← Psychology.Personality
   10. [Emotional System](#emotional-system) ← Psychology.Emotions
   11. [Mood System](#mood-system) ← Mood Factors → M_target (+ Mental Health)
   12. [Harvesting & Butchery](#harvesting--butchery-získávání-a-zpracování-kořisti) ← Resources
   13. Biology.Reproduction / Health *(zatím ne)*
   14. Psychology.Memory / Learning / Motivation / DecisionMaking *(zatím ne)*
   15. Behavior — výstupní jednání *(zatím ne)*
3. [Co ještě neřešíme (vs Resources)](#co-ještě-neřešíme-vs-resources)
4. Formální model živočichů: [DatovyModel/00-architektura.md](DatovyModel/00-architektura.md) — otevřené body [TODODodo.md](TODODodo.md)

## Cílová architektura

### Organismus — vrstvy + Needs

**Needs System** = univerzální katalog a priority (co organismus *chce uspokojit*).  
Hodnoty/stav často žijí v Physiology / Health / Social / Psychology — Needs je nesjednocuje do jedné hromady čísel, ale řídí AI priority a profily druhu.

1. **Needs** — Basic / Safety / Social / Psychological / Extended / Species-Specific  
2. **Physiology / Health / Reproduction** (`Biology`) — tělesný stav  
3. **Social** — Relationships, Hierarchy, Groups, Communication, **Conflicts**, Cooperation  
4. **Psychology** — Personality → Emotions → Mood → Mental Health (+ Memory, Motivation, DecisionMaking)  
5. **Behavior** — co skutečně dělá (včetně průběhu konfliktu)

**Jeden Needs System ≠ jedna sada potřeb.** Druh, věk, pohlaví, zdraví, Personality, prostředí → které potřeby jsou aktivní a jakou mají Importance.  
**Need** ≠ Relationship ≠ Activity. **Conflict** ≠ Combat — konflikt je situace (příčina → fáze → řešení); boj je jedna z Resolution.

### Resources & Crafting — materiálový svět

Samostatná větev vedle organismu. Princip:

**Entita obsahuje materiál. Hráč (dovednost × nářadí) materiál získá, rozloží a zpracuje.**  
Loot není pevný seznam předmětů. Jeden společný systém pro řezníka, koželuha, alchymistu… — liší se odbornost (Extraction / Decomposition / Processing), ne jiný engine.

```
Simulation
├── Biology / Social / Psychology / Behavior   ← organismus (viz výše)
│
└── Resources
    ├── Loot
    │   ├── LootDefinitions
    │   ├── LootProfiles          ← potenciál druhu / instance
    │   ├── Extraction
    │   └── Harvesting
    ├── Materials
    │   ├── Organic
    │   ├── Mineral
    │   └── Synthetic
    ├── Decomposition             ← obecný strom, ne jen řeznictví
    │   ├── DecompositionRules
    │   ├── MaterialSeparation
    │   └── YieldCalculation
    └── Processing
        ├── Butchery
        ├── Tanning
        ├── Refining
        └── Alchemy

Skills (napojení)
├── Hunting
├── Butchery
├── Tanning
├── Alchemy
└── Crafting
```

Organismus (zkrácený strom — detail v sekcích níže):

```
Simulation (organismus)
├── Needs                    ← registry + NeedState + SpeciesNeedProfile
│   ├── Basic / Safety / Social / Psychological / Extended
│   └── SpeciesSpecific
├── Biology → Physiology, Health, Reproduction
├── Social → Relationships, Hierarchy, Groups, Communication, Conflicts, Cooperation
├── Psychology → Personality, Emotions, Mood, MentalHealth, Memory, Motivation, DecisionMaking
└── Behavior                 ← aktivity + průběh konfliktu (DecisionMaking)
```

Detail Needs:

```
Needs
├── NeedDefinition (katalog)
├── NeedState (instance organismu)
├── NeedProfile (druh / jedinec: Importance, Sensitivity, IsActive)
└── Categories → Basic, Safety, Social, Psychological, Extended, SpeciesSpecific
```

Detail Social:

```
Social
├── Relationships → RelationshipState, Types, Dynamics, Affection, Trust…
├── Hierarchy → Dominance, Authority, Prestige, Power, SocialRoles
├── Groups → Membership, GroupIdentity, GroupDynamics, Leadership
├── Communication
├── Conflicts → Detection, Causes, Types, Participants, Escalation, Resolution, Consequences, History
└── Cooperation
```
*(Social Needs jako kategorie Needs System — ne duplicitní podsystém.)*

Detail Psychology:

```
Psychology
├── Personality → Temperament, CharacterTraits, Instincts
├── Emotions → EmotionalState, Triggers, Decay, Responses
├── Mood → MoodFactors (data) → MoodCalculation → MoodState → MoodEffects
├── MentalHealth → chronický stres, odolnost, dlouhodobá pohoda…
├── Memory → Experiences, Associations, LearnedResponses
├── Motivation
└── DecisionMaking
```

### Oddělení typů (povinné)

| Typ | Příklad | Proměnlivost |
| --- | --- | --- |
| Personality | Plachost | dlouhodobá (vrozená ± získaná) |
| Mental Health | Chronický stres / dlouhodobá pohoda | dny–týdny+ |
| Mood | Špatná nálada po konfliktu | hodiny–dny |
| Emotion | Strach z vlka teď | krátkodobá (událost) |
| Need (fyziologická) | Hlad | průběžná |
| Need (sociální) | Společnost | průběžná |
| Relationship | Důvěra k jedinci X | středně–dlouhodobá |
| Memory | Špatná zkušenost s vlkem | dlouhodobá |
| Motivation | Touha utéct | krátkodobá |
| Behavior | Útěk | okamžité jednání |

Cyklus: Physiology + Social + Personality + Memory → **Emotion** → **Mood** (plynule k target) → Motivation / DecisionMaking → Behavior → nové události.

### Mapování Biology → tento sešit

| Strom | U nás | Stav |
| --- | --- | --- |
| Physiology.Hunger | Hlad | rozpracováno (+ Time/Digestion) |
| Physiology.Thirst | Žízeň (odděleně od Hydration) | rozpracováno |
| Physiology.Hydration | stav zavodnění | rozpracováno |
| Physiology.Digestion | zásobník + vstřebávání | návrh |
| Physiology.Sleep | Spanek | kostra prahů |
| Physiology.Energy | Energie (+ Unava, StavOrganismu) | rozpracováno |
| Physiology.Nutrition | VyzivaOrganismu | rozpracováno |
| Physiology.Metabolism | spotřeba E + sazby druhu | rozpracováno |
| Health.* | Životy (+ později) | téměř prázdné |
| Reproduction.* | — | ne |

### Mapování Social → tento sešit

| Strom | U nás | Stav |
| --- | --- | --- |
| Social (Needs kategorie) | Social Needs v Needs System | katalog |
| Social.Relationships | Source→Target, asymetrické skóre | rozpracováno |
| Social.Hierarchy | Authority / Dominance / Prestige / … | rozpracováno |
| Social.Groups | členství ve více skupinách + vlastní hierarchie | rozpracováno |
| Social.Communication | signály, řeč | ne |
| Social.Conflicts | Conflict System | rozpracováno |
| Social.Cooperation | spolupráce | ne |

### Mapování Psychology → tento sešit

| Strom | U nás | Stav |
| --- | --- | --- |
| Personality | společné skóre 0–100 + katalogy | katalog |
| Emotions | Emotional System (Intensity / Duration / Trigger) | katalog |
| Mood | Mood Factors → vážený M_target → MoodState (+ MoodType štítek) | katalog |
| MentalHealth | dlouhodobý psychický stav | princip / slot |
| Memory / Learning | — | ne |
| Motivation | krátkodobé cíle AI (≠ Mood.Motivation parametr) | ne |
| DecisionMaking | volba Behavior | ne |

### Mapování Resources → tento sešit / zdroje

| Strom | U nás / oficiální docs | Stav |
| --- | --- | --- |
| LootProfile / Casti | `Spolecne/Casti_PARAMETRY.md` + druh | sběr + rozšíření |
| Extraction / Harvesting | dovednost × nářadí → co jde získat | princip |
| Decomposition | Resource Decomposition Tree | princip |
| Processing | Butchery / Tanning / Alchemy / … | princip |
| Yield / Kvalita | výtěžnost %, `Kvalita_PARAMETRY`, zachování hmoty | částečně ve zdrojích |
| Skills | `Postava/Dovednosti_PARAMETRY.md` (lov, řeznictví, alchymie…) | sběr |

### Mapování Needs → tento sešit

| Kategorie | Stav |
| --- | --- |
| Needs System (celek) | rozpracováno (katalog + principy) |
| Basic → Physiology | Hlad/Žízeň/Energie/Spánek/Výživa ano; termo/dýchání/vylučování chybí |
| Safety | katalog |
| Social / Psychological / Extended / SpeciesSpecific | katalog |
| Priority gaps (6) | Sleep&Rest, Thermo, Pain, Autonomy, Stimulation, Reproduction |

Namespace (později): `Willage.Simulation.Needs.*`, `.Biology.*`, `.Social.*`, `.Psychology.*`, `.Behavior`, `.Resources.*`.

## Co ještě neřešíme (vs Resources)

Tento sešit = hlavně **organismus + sociální/psychická simulace + princip Harvesting**.  
Níže oblasti, které Resources už mají (nebo kostru), a sem ještě nepatří / jen zmínka.

### Herní skupiny — chybí jako celek
- **Suroviny** — katalog, hustota, palivo, těžba/nástroje, světový zdroj (`BunkaTerenu`, vodní těleso)
- **Rostliny** — taxonomie, `UzitkovaKategorie`, instance vegetace, `ParametryVegetace`, produkty ≠ suroviny
- **Živočichové** — taxonomie, `Role`, list druhu (`TypMasa`, ochočení, `Nebezpecnost`, denní aktivita…), zjednodušená AI zvěře (t1180)
- **Prostředí** — terén, iso kamera, den/noc, počasí, render distance, vodní tělesa
- **Postava** — pohyb, dosah, inventář/`Nosnost`, `UrovenPostavy`, sloty vybavení
- **Nářadí** — typ + `KvalitaMin`, opotřebení, `ruka`, obsluha dovedností
- **Vybavení** — sloty, batoh, šití
- **Budovy** — účel, části/materiál, obyvatelé, izolace, údržba, stanice, plán vs volná stavba
- **NPC** — `PrioritaPotreb`, peníze, rozvrh, rodina↔domov, učení, odchod/příchod, SpecialniNPC, trh
- **Nestvůry** — teritorium, nájezdy, `StrachZ`; Zranitelnost/Ochočení/Manévrování → [Zranitelnost](#zranitelnost) (částečně)
- **Zbraně** — poškození, dosah, kování; mapování na kódy A–P; rozsah boje otevřený
- **Výrobky** — recepty, `UrovenMin`, lektvary/nápoje, efekty
- **Obchod** — směna, cena (kvalita×vzácnost), měna, služby včetně učení

### Společné bloky — chybí / jen odkaz
- **Kvalita** — `Kvalita`/`KvalitaZaklad`/`SkoreCinnosti`; `default + minihra + strop`; lifecycle (sklizeň→výrobek→opotřebení→oprava); multi-skill/multi-tool; cena v Obchodu
- **Dovednosti** — katalog skupin, fond `atribut × (5 + floor(UrovenPostavy/2))`, zkouška bez dovednosti, **Učení** (strop = učitel−5, cena/doba, NPC)
- **Pěstování** — zemina/pH, spon, výnos, semena, klima, sezóny, les vs pole…
- **Chov** — krmivo, ustájení→Budovy, březost, produkce (mléko/vejce/vlna…)
- **Výživa (potravina)** — kJ/100 g, makra, `Jed*`, `Efekty`, trvanlivost/kazivost, `StavUpravy`, `JedlaCast`
- **Části** — plná tabulka (`DovednostOdhaleni`/`Ziskani`, `UrovenMin`, `VytaznostPct`…) — princip v Harvesting ano

### ZivaBytost / Postava — nesoulad nebo mezera
- **Vlohy**, **Zrucnost** (← obratnost), **Vlastnosti** (`pile`/`lenost`…), mapování `Povaha`/`RysyPovahy` ↔ Personality
- **Statecnost / Frustrace / Stud** jako uložené 0–100 ve ZivaBytost vs vrstvy Psychology — sladit
- **Únava** oficiálně uložená vs u nás **dopočítaná** — sladit
- **Stres / Štěstí** — jen směrování na Mood; chybí sémantika 0–100 a podmnožina u zvěře
- Semantic efekty atributů (síla→nosnost, odolnost→životy…) — máme jen bonusovou tabulku
- Strop atributů u **zvířat**; druhová `Inteligence` / `Nebezpecnost` / `StadniChovani` ↔ entity
- NPC **PrioritaPotreb** (přežití → bezpečí/spánek → práce → sociální) — katalog Needs bez pořadí

### Už v osnově jako „zatím ne“
Health (nemoci/bolest), Reproduction biologie, Memory/Learning/Motivation/DecisionMaking, Communication, Cooperation, Mental Health (detail), Mana tabulka, Needs gaps (termo, dýchání…).

## Entita

### Identita / výskyt

- ID
- Name
- Druh:
    - zvíře
    - humanoid
    - nestvůra
- magické:
    - ano
    - ne
- Uroven — úroveň entity (vstup do Životů a fondu dovedností u postavy)
- **NejčastějšíVyskyt** — kde se entita / druh typicky vyskytuje (biom, podnebí, den/noc, typ lokace: les, pastvina, jeskyně, vesnice…)  
  Sběr: `Zivocichove.OblastVyskytu`, `Prostredi`; u nestvůr i teritorium. Může být seznam + váhy (hlavní vs vzácný výskyt).

### Atributy

Herní stats (≠ Personality). Sběr: `Postava/Atributy_PARAMETRY.md`.

Každý atribut má:

| Pole | Význam |
| --- | --- |
| **Hodnota** (stupeň) | uložená hodnota atributu |
| **Bonus** | **dopočítané** z hodnoty podle tabulky postihů/bonusů (níže) |

| Atribut | Id |
| --- | --- |
| Síla | `sila` |
| Obratnost | `obratnost` |
| Odolnost | `odolnost` |
| Inteligence | `inteligence` |
| Charisma | `charisma` |
| Vzhled | `vzhled` |

*(Únava sem nepatří — ve Fyziologii jako dopočítaná.)*

#### Rozsah hodnoty podle druhu entity

| Druh entity | Default rozsah **hodnoty** |
| --- | --- |
| Humanoid (postava, NPC, …) | **1–21** |
| Nestvůra | **1–40** |
| Zvíře | **doplnit** |

Stejná významová škála napříč druhy — nestvůra může přesáhnout lidský strop.

#### Orientace škály (Síla — referenční)

| Hodnota | Reprezentace |
| --- | --- |
| **1** | malé dítě |
| **21** | Herkules (humanoidní strop default) |
| **~30** | drak (orientačně) |
| 40 | horní default nestvůr |

Ostatní atributy: stejný numerický rozsah; kotvy významu **doplnit**.

#### Tabulka postihů a bonusů (Bonus z hodnoty)

Inspirace DD — platí pro každý atribut stejně. Bonus se **neukládá**, počítá se z hodnoty.

**1–21 (humanoidní pásmo)**

| Stupeň vlastnosti | Postih nebo bonus |
| --- | --- |
| 1 | −5 |
| 2–3 | −4 |
| 4–5 | −3 |
| 6–7 | −2 |
| 8–9 | −1 |
| 10–12 | 0 |
| 13–14 | +1 |
| 15–16 | +2 |
| 17–18 | +3 |
| 19–20 | +4 |
| 21 | +5 |

**22+ (nad humanoidní strop — nestvůry / výjimečné)**

| Stupeň | Bonus |
| --- | --- |
| 22 | +5 |
| 23–24 | +6 |
| 25–26 | +7 |
| 27–28 | +8 |
| 29–30 | +9 |
| 31–32 | +10 |

Od 22 dál: krok **+1 bonus za 2 stupně** (sudé páry).  
33–40: **dopočítat stejným krokem** (návrh: 33–34 → +11 … 39–40 → +14), dokud nebude oficiální tabulka doplněna.

Poznámka: stupeň **21 i 22** dávají **+5** (přechod tabulek).

### Needs System

Univerzální systém potřeb pro lidi i zvířata. **Jeden systém, různé profily** — ne stejný seznam aktivních potřeb u všech entit.

`CurrentValue` = míra **nenaplnění** (0 = uspokojeno, 100 = kritické) — konzistentní s AI a s orientací Hladu.

#### Technický model

**NeedDefinition** (katalog): Id, Category, Priority, DecayRate, CriticalThreshold, RecoveryRate, IsSpeciesSpecific.  
**NeedState** (instance): NeedId, CurrentValue, Importance, Sensitivity, IsActive.  
**NeedProfile** (druh / jedinec): které potřeby jsou aktivní + váhy.

Ne každá položka katalogu = samostatná uložená veličina. Stav často žije jinde; Needs řídí prioritu a drive:

| Systém | Co typicky nese |
| --- | --- |
| Physiology | Hunger, Thirst, Sleep, Energy, Nutrition (+ později termo…) |
| Health | Health, Pain, Injury, Hygiene |
| Social | Companionship, Belonging, Acceptance (jako Need) |
| Psychology | Autonomy, Competence, Purpose, Curiosity |
| Behavior | Hunting, Foraging, Exploration, Play = **aktivity**, ne potřeby |
| Reproduction | Mating, Nesting, Parenting (stav + sociální vrstva) |

Love = Relationship; Intimacy = Need. Hunting uspokojuje Hunger.

#### Kategorie

##### Basic Needs (biologické přežití)

| Potřeba | EN | Stav u nás |
| --- | --- | --- |
| Hlad | Hunger | Fyziologie ✓ |
| Žízeň | Thirst | Fyziologie (kostra) |
| Energie | Energy | Fyziologie ✓ |
| Spánek | Sleep | Fyziologie (kostra) — **doplnit rytmus/regeneraci** |
| Výživa | Nutrition | Fyziologie ✓ |
| Termoregulace | Thermoregulation | **chybí** |
| Dýchání | Respiration | **chybí** |
| Vylučování | Excretion | **chybí** |
| Zdraví | Health | Health slot |
| Tělesná integrita | Bodily Integrity | Health / Pain — **chybí** |
| Hygiena | Hygiene | **chybí** |

##### Safety Needs

| Potřeba | EN |
| --- | --- |
| Osobní bezpečí | Personal Safety |
| Úkryt | Shelter |
| Ochrana před počasím | Weather Protection |
| Stabilita prostředí | Environmental Stability |
| Ochrana potomstva | Offspring Protection |
| Bezpečí skupiny | Group Security |
| Území | Territory |
| Bezpečné útočiště | Safe Haven |

##### Social Needs

Společnost, Sounáležitost, Přijetí, Komunikace, Přátelství*, Láska*, Rodina*, Intimita, Uznání, Spolupráce, Péče, Reprodukce.  
\*Přátelství/Láska/Rodina jako *potřeba budovat* vs. Relationship skóre k jedinci — nerozmělňovat.

##### Psychological Needs

Autonomie, Svoboda, Kompetence, Esteem, Purpose, Self-Actualization, Curiosity, Learning, Stimulation, Control, Privacy, Identity.  
U zvířat: autonomie ≈ možnost samostatného pohybu/rozhodování, ne lidská „osobní svoboda“.

##### Extended Needs

Entertainment, Play, Recreation, Exploration, Adventure, Creativity, Work Fulfillment, Aesthetics, Spirituality, Tradition, Competition, Ownership.

##### Species-Specific Needs

| Potřeba | EN | Příklad |
| --- | --- | --- |
| Migrace | Migration | sezónní přesuny |
| Hnízdění | Nesting | budování hnízda |
| Skrývání | Hiding | úkryt |
| Foraging / Hunting | | hledání potravy / lov *(aktivita ↔ drive)* |
| Grooming | Grooming | péče o srst |
| Scent Marking | | značkování |
| Social Contact | | kontakt se smečkou |
| Maternal Care | | péče o mláďata |
| Territorial Control | | kontrola území |
| Locomotion | | potřeba pohybu |
| Sensory Stimulation | | čichání, pozorování |

#### Priority gaps (doplnit přednostně)

1. **Sleep & Rest** — spánek, únava, regenerace, denní rytmus  
2. **Thermoregulation** — teplota, chlad/horko, ochrana před počasím  
3. **Pain & Discomfort** — bolest, nepohodlí, reakce na zranění  
4. **Autonomy** — svoboda pohybu, rozhodování, kontrola  
5. **Stimulation** — zvědavost, hra, objevování  
6. **Reproduction & Parenting** — partnerské, reprodukční, rodičovské potřeby  

#### Profily druhu (příklady aktivních oblastí)

| Druh | Důraz |
| --- | --- |
| Člověk | potrava, odpočinek, bezpečí, vztahy, autonomie, uznání, rozvoj |
| Vlk | potrava, voda, odpočinek, bezpečí smečky, vazby, teritorium, reprodukce |
| Jelen | potrava, voda, bezpečí, úkryt, pohyb, reprodukce, sezónní sociální kontakt |
| Rys | potrava, voda, odpočinek, bezpečí, teritorium, lov, reprodukce (samotář) |

### Fyziologie

Tělesný stav a metabolismus — **backing store** pro Basic Needs (Hlad, Žízeň, Energie, Spánek, Výživa…).  
Formální pole: [DatovyModel/02-fyziologie.md](DatovyModel/02-fyziologie.md).  
Sociální/psychologické potřeby → Needs + Social / Psychology. Emoce/nálada → Psychology.

**Oddělené systémy:** Hunger · Thirst · Digestion · Metabolism (Energy + Nutrition).  
Nejsou jedna proměnná — sytost ≠ výživa; energie ≠ hydratace.

#### Rozhodnutí (čas + trávení + druh)

| | |
| --- | --- |
| Herní čas | **1 herní den = 24 reálných minut** (`TimeScale = 60`) |
| Trávení | **jednoduchý** zásobník (bez orgánů) |
| Druhové sazby | **společný základ + druhové modifikátory** |
| Tick | podle herního Δt, ne FPS; offline dopočet ze stejného Δt |

| Reálný | Herní (×60) |
| --- | --- |
| 1 s | 1 min |
| 1 min | 1 h |
| 24 min | 1 den |

#### Orientace stupnic (0–100)

- Hlad, Žízeň, Spánek: **vyšší = větší deficit**
- Energie, VyzivaOrganismu, Hydration: **vyšší = lepší stav**
- Satiety, Appetite: pomocné signály (ne přesný opak Hladu)

#### Uložené veličiny (Instance)

| Skupina | Pole | Význam |
| --- | --- | --- |
| Time | `LastSimulationTime`, `SimulationVersion` | poslední přepočet jedince |
| Hunger | `Value`, `Appetite`, `Satiety`, `LastMealTime` | potřeba potravy + signály |
| Thirst | `Value`, `Hydration`, `LastDrinkTime` | potřeba vody + zavodnění |
| Digestion | `RemainingEnergyKJ`, `RemainingNutrients`, `RemainingWaterML`, `DigestiveLoad` | zásobník ke vstřebání |
| Energy / Nutrition | `Energy`, `Nutrition` (`VyzivaOrganismu`) | krátkodobá výkonnost / dlouhodobá výživa |
| Sleep | `Spanek` | deficit spánku (**kostra**) |

`VyzivaOrganismu` ≠ data jídla `Vyziva` (kJ/100 g ve zdroji).

#### Dopočítané

- MaxEnergie — `MaxEnergie = 50 + VyzivaOrganismu * 0.5`
- Unava — `Unava = MaxEnergie - Energie`
- StavOrganismu — z prahů Energie
- `HungerLevel` / `ThirstLevel` / `DigestionStatus` — enum štítky z čísel
- Energie po kroku: `Energie = min(Energie, MaxEnergie)`

#### Species — PhysiologyProfile (base × modifiers)

Sazby **za herní den** (trávení: podíl / herní hodinu). Druh neukládá duplicitně vše od nuly — bere BaseDefaults a násobiče/přepisy.

| Skupina | Příklady sazeb |
| --- | --- |
| Hunger | `BaseHungerRate`, `ActivityHungerRate`, `HungerRecoveryRate`, `CriticalHungerThreshold` |
| Thirst | `BaseWaterLoss`, `ActivityWaterLoss`, `WaterRequirement`, `HydrationRecoveryRate`, `CriticalThirstThreshold` |
| Digestion | `DigestionRate`, efficiency E/N/voda, `StomachCapacityKJ` |
| Metabolism | `BaseEnergyDrain`, `ActivityEnergyDrain` |

#### Proměnné modelu

| Značka | Význam |
| --- | --- |
| H | Hlad (`Hunger.Value`) |
| T | Žízeň (`Thirst.Value`) |
| W | Hydration / vodní bilance |
| E | Energie |
| N | VyzivaOrganismu |
| A | Aktivita (0–1) |
| H₀ | práh dlouhého hladu (návrh: 50) |
| R, r_d | zbývající složka zásobníku; rychlost trávení |

#### Vzorce (herní čas)

- hlad: `dH/dt = r_h + k_a · A`
- energie: `dE/dt = −r_e − k_e · A`
- výživa při dlouhém hladu: `dN/dt = −r_n · max(0, H − H₀)`
- ztráta vody: `W_loss = (r_w + k_w · A) · Δt`
- trávení složky: `D = min(R, R · r_d · Δt_hours)`, `Absorbed = D · Efficiency`
- Spánek: vlastní `r, k` — **doplnit**

Neplatí `E = 100 − H`.

#### Vztahy (slovně)

- Hlad / žízeň rostou s časem a aktivitou → hledání jídla / vody
- Příjem potravy → zásobník Digestion; **ne** okamžité E/N
- Vstřebávání → ↑ E, N, Hydration; úprava H / Satiety / Appetite
- Pití (+ voda z jídla) → ↑ Hydration, ↓ Thirst
- Aktivita → ↑ spotřeba E a vody, rychlejší růst H
- Dlouhý hlad → N klesá → nižší MaxEnergie a regenerace

#### Jídlo a voda (vazba)

- Data potraviny: `Spolecne/Vyziva_PARAMETRY.md` (EnergieKJ_100g, živiny, …)
- Příjem: přičíst kJ / živiny / ml vody do `DigestionState` (limit `StomachCapacityKJ`)
- Absorption tick plní Energy / Nutrition / Hydration podle efficiency
- Odpad z neabsorbovaného zbytku v 1. verzi nesimulujeme dál

#### Prahy — Hlad → HungerLevel

| Rozsah | Enum / stav | Důsledek (návrh) |
| --- | --- | --- |
| 0–10 | Satiated | Bonus k regeneraci |
| 11–30 | SlightlyHungry | Bez postihu |
| 31–50 | Hungry | Mírný pokles regenerace |
| 51–70 | VeryHungry | Snížení výdrže |
| 71–90 | Starving | Výrazné snížení výdrže |
| 91–100 | Critical | Ztráta energie, poškození zdraví |

#### Prahy — Žízeň → ThirstLevel

Stejná pásma jako Hlad.  
Popisky: Hydrated → SlightlyThirsty → Thirsty → VeryThirsty → Dehydrated → Critical.  
Důsledky: **doplnit** (odděleně od hladu).

#### Prahy — DigestionStatus

| Stav | Podmínka (návrh) |
| --- | --- |
| Empty | zásobník ≈ 0 |
| Digesting | 0 &lt; load &lt; kapacita |
| Full | u / nad `StomachCapacityKJ` |

#### Prahy — Energie → StavOrganismu

| Rozsah | Stav | Důsledek |
| --- | --- | --- |
| 80–100 | Optimální | Plná výkonnost |
| 50–79 | Unavená | Mírně snížená výdrž |
| 25–49 | Vyčerpaná | Omezení práce a pohybu |
| 1–24 | Kritická | Výrazně omezená aktivita |
| 0 | Kolaps | Neschopnost pokračovat v činnosti |

#### Prahy — VyzivaOrganismu

| Rozsah | Stav | Důsledek |
| --- | --- | --- |
| 80–100 | Dobrá | Plné MaxEnergie |
| 50–79 | Slabší | Nižší strop energie, pomalejší regenerace |
| 25–49 | Špatná | Výrazný strop + horší hojení |
| 0–24 | Kritická | Těžké omezení výkonu a zdraví |

#### Prahy — Spánek (kostra)

Stejná pásma jako Hlad.  
Popisky: Vyspání → … → Kritický spánkový deficit.  
Důsledky: **doplnit**. Stejný `WorldTime` jako ostatní fyziologie.

### Životy

Základní životy (HP) z úrovně.

| Pravidlo | Hodnota |
| --- | --- |
| Přírůstek za úroveň | **1–6** životů (hod / tabulka / odolnost — **doplnit**, co přesně určuje číslo v pásmu) |
| Celkem (návrh) | součet přírůstků za úrovně 1…Uroven *(± bonusy z Odolnosti / magie — doplnit)* |

Aktuální / maximální životy; vazba na Zranitelnost (odečet po útoku).  
Nestvůry mohou mít jiný strop / více úrovní — stejné pásmo 1–6 za „úroveň“ druhu, dokud neurčíme jinak.

### Mana

Zásoba magické energie.

- Tabulka many **časem** — vázaná na **Inteligenci** nebo **Obratnost** podle **hlavního povolání** (mag vs. …).  
- Doplnit: které povolání → který atribut; regenerace; vztah k magickým: ano/ne.

### Zranitelnost

Definuje, **jakými typy útoku** lze entitě (zejm. nestvůře) ubírat životy / škodit. Váže se na druhy poranění a zbraně/kouzla.  
Sběr: DD Bestiář; v Resources zatím `Nestvury.Odolnost` → Zbraně (nahradit / rozšířit tímto modelem).

#### Princip

- Entita má seznam kódů **Zranitelnost** (písmena A–P).
- Útok má typ (stejný kód). Chybí-li kód u entity → útok **neublíží** (nebo jen detekce u magie — viz C).
- Za písmenem může být **násobič** (typicky ½, 1, 2, …):  
  - &lt; 1 = částečná odolnost  
  - &gt; 1 = zvýšená náchylnost  
  - chybí číslo = násobič 1  
- Po úspěšném útoku: `odebraneZivoty = ceil(zakladniPoskozeni × násobič)`.
- Hráči **neříkat hned** na začátku boje, čím je nestvůra nezranitelná — poznají z reakcí.

Související parametry nestvůr / zvířat (DD + Resources):

| Parametr | Význam | Poznámka |
| --- | --- | --- |
| **Zranitelnost** | seznam `Kód` nebo `Kód×násobič` | tento blok |
| **Ochočení** / `NarocnostOchoceni` | obtížnost výcviku (jízda, let, …) | už v `Zivocichove` |
| **Manévrovací schopnost** | létající / vodní nestvůry | letecký souboj / boj ve vodě — **doplnit** |

#### Katalog typů útoku (kódy)

| Kód | Skupina | Co zahrnuje |
| --- | --- | --- |
| **A** | Zápas | pravidla zápasu / rvačky. **Nemají** nestvůry neschopné zápasu (např. zvířata). Kopnutí ≠ A → jde pod **B**. |
| **B** | Obyčejná zbraň | zbraň naplocho, útok beze zbraně (kop, pěst), pád z výšky, přirozené zbraně nestvůr (pařáty, drápy) |
| **C** | Kouzelná zbraň | magická zbraň. **C+** = kouzelná zbraň s očným démonem proti magickým tvorům. Bez zranitelnosti C neublíží ani démon proti typu (může jen detekovat). |
| **D** | Stříbrná zbraň | stříbro. **D+** = ušlechtilé kovy (zlato, stříbro, …) |
| **E** | Svěcená voda | |
| **F** | Vlčí mor | |
| **G** | Oheň / mráz / výbušniny | ohnivá hlína, rachejtle, hořící olej, mráz |
| **H** | Jed / kyselina / alchymie | jed, kyselina, lektvary, protijedy. **H+** = jen magické alchymistické lektvary |
| **I** | Kouzla I — hraničářská | léčebná / ochranná (údery varování/zloby/nenávisti, uzdravení, ošetření zranění, neutralizuj jed, odstraň únavu, …) |
| **J** | Kouzla II — útočná | barevné blesky, kulové/průrazné blesky, sršnec, temný úder, … |
| **K** | Kouzla III — oheň a mráz | oheň, ohnivý déšť, ledový/zmrzlý blesk, ohnivá koule, … |
| **L** | Kouzla IV — fyzická | metamorfóza, neviditelnost, hyperprostor, zabij, zmiz, zpomalení, … + **zvláštní dotykové útoky** nestvůr (upití úrovně, snížení atributu, ochromení, zkamenění, chronická únava / úbytek životů) |
| **M** | Kouzla V — psychická | hypnóza, spánek, sugesce, zmatek, zastrašení, … + **vzhled/mámivé útoky** (zpěv harpyje, řev, tanec víl, šok zombie, …) |
| **N** | Kouzla VI | např. bílá střela *(katalog kouzel doplnit)* |
| **O** | Podrobování | |
| **P** | Mentální útok | **P+** = nestvůra může mentální útok i **vyvolávat** |

#### Datový model (návrh)

```
ZranitelnostPolozka { Kod: A…P, Nasobic: float? }  // null ⇒ 1.0
Zranitelnost: seznam ZranitelnostPolozka

Utok { TypKodu, PoskozeniZaklad, … }
Efekt = ceil(PoskozeniZaklad * Nasobic)  pokud Kod ∈ Zranitelnost; jinak 0
```

Zbraně / kouzla / lektvary v datech nesou `TypKodu` (+ případně požadavek C+/D+/H+/P+).  
Humanoidi defaultně zranitelní širokou sadou (typicky A–B + relevantní magie) — **doplnit výchozí profil**.

#### Vazby

- → Životy (odečet HP)
- → Zbraně, Výrobky/lektvary, magie (zdroj TypKodu)
- → Nestvůry / Živočichové (profil druhu)
- → Conflict / Behavior (combat = Confrontation s Physical + magie)
- → Health / Pain (později typy poranění jemněji než jen HP)

### Social Behavior

Samostatný systém (`Social`): spolupracuje s Physiology a Psychology, není jejich součástí.
Výstupní jednání je `Behavior` (po DecisionMaking).
Příklad: hladový vlk vs. vazba ke smečce; rys nemusí hledat kontakt (nízká Sociability).

#### Oddělení vrstev (Social × Psychology)

| Věc | Systém | Význam |
| --- | --- | --- |
| **Needs** | Social | co *potřebuje* (drive) |
| **Relationships** | Social | *ke komu* jaký vztah (A→B) |
| **Hierarchy** | Social | *jaké postavení* ve skupině |
| **Groups** | Social | *kam patřím* |
| **Emotions** | Psychology | co právě *prožívá* |

#### Instance u entity (zatím)

- Cíl zájmu
- Domov: nora / stáj / salaš / dům
- Členství ve Groups (viz níže); typ života (samotář / smečka…) → GroupIdentity / profil druhu
- *(Agresivita → Personality.Aggression)*
- Directed vztahy: seznam RelationshipState (Source → Target)
- Hierarchy skóre per Group (ne jedno globální číslo)

#### Podsystémy Social

1. **Relationships** — individuální vazby  
2. **Hierarchy** — postavení a pravomoci  
3. **Groups** — rodiny, smečky, vesnice, …  
4. **Communication** — signály, řeč  
5. **Conflicts** — Conflict System (nejen fyzický boj)  
6. **Cooperation** — spolupráce  
7. **Reproduction (sociální vrstva)** — partnerské / rodičovské *chování*  
   *(biologické stavy v `Biology.Reproduction`; drive v Needs)*  

Sociální *potřeby* (Companionship…) → [Needs System](#needs-system) (kategorie Social), ne duplicitní podsystém.

#### Relationships — vztahy

Vztah dvou entit: evidovaný **obousměrně** (A→B i B→A), hodnoty **nemusí být symetrické** (A miluje B, B jen přátelství).

Vznikají, rostou, mění se, zanikají — ne pevně přidělené.

| Parametr | Význam | Dynamika (příklady) |
| --- | --- | --- |
| Affection | náklonnost | společné zážitky |
| Friendship | přátelství | čas spolu, podpora |
| Love | láska | dlouhodobá partnerská vazba |
| Trust | důvěra | dodržování slibů |
| Respect | respekt | uznání dovedností / činu |
| Fear | strach z druhého | hrozba, dominance |
| Loyalty | oddanost | věrnost vztahu / skupině |
| Attachment | citová vazba | bezpečí při přítomnosti |
| Rivalry | rivalita | soutěž |
| Hostility | nepřátelství | konflikt |

Datový model:

| Pole | Význam |
| --- | --- |
| SourceId / TargetId | kdo → ke komu |
| skóre výše | 0–100 (nebo −100…100 u Hostility/Rivalry dle potřeby) |
| Type | Stranger → Acquaintance → Friend → CloseFriend → RomanticPartner / Family / Rival / Enemy |

#### Social Hierarchy — sociální hierarchie

Postavení entity **vůči členům skupiny**. Ne jedna osa — více dimenzí najednou.

| Typ | EN | Příklad |
| --- | --- | --- |
| Autorita | Authority | starosta, vůdce |
| Dominance | Dominance | dominantní jedinec (smečka) |
| Prestiž | Prestige | uznávaný řemeslník |
| Moc | Power | vlivný člen komunity |
| Zkušenost | Experience | respektovaný veterán |
| Ekonomické postavení | Wealth | bohatý obchodník |
| Sociální role | Social Role | lovec, strážce, léčitel |

Stejný vesničan: vysoká Authority, nízké Wealth, vysoká Prestige, nízká fyzická Dominance.  
Zvířata: spíš Dominance, Experience, reprodukční postavení, přístup ke zdrojům.

Hierarchie je **vázaná na Group** (jiná role ve vesnici vs. v lovecké skupině).

#### Groups — skupiny

Členství oddělené od vztahu i hierarchie. Entita může být ve **více skupinách**; každá má vlastní Hierarchy / Leadership.

Příklady: rodina, přátelská skupina, pracovní skupina, lovecká smečka, vesnice, kmen, cech, armáda; u zvířat smečka / stádo / hejno / roj.

| Podsystém | Význam |
| --- | --- |
| Membership | kdo je člen |
| GroupIdentity | typ a cíle skupiny |
| GroupDynamics | vnitřní dynamika |
| Leadership | vedení (napojení na Hierarchy) |

Instance „Sociální chování“ (samotář / rodina / smečka…) = výchozí sklon druhu / GroupIdentity, ne náhrada Membership.

#### Spolupráce Relationships × Hierarchy × Groups

| Entita | Vztah k vůdci | Postavení (Hierarchy) |
| --- | --- | --- |
| Lovec A | Trust 90 | vysoký Respect |
| Lovec B | Trust 30 | nízký Respect |
| Řemeslník | Respect 95 | vysoká Prestige |
| Strážce | Loyalty 90 | vysoká Authority v obraně |

Relationships = jak jedinec vnímá ostatní. Hierarchy = pravomoci a možnosti ve skupině. Groups = sdílené cíle a příslušnost.

#### Affection & Emotional Bonds (Náklonnost a citové vazby)

Podoblast Relationships (+ emoce v Psychology). Detail kategorií a typů vazeb.

##### Kategorie náklonnosti

| Kategorie | EN | Význam | Vrstva |
| --- | --- | --- | --- |
| Náklonnost | Affection | Obecný pozitivní cit k jedinci | Relationship |
| Láska | Love | Hluboká citová vazba | Relationship (+ Emotion) |
| Přátelství | Friendship | Vzájemná pozitivní vazba | Relationship |
| Důvěra | Trust | Očekávání spolehlivosti | Relationship |
| Oddanost | Loyalty | Věrnost vztahu / skupině | Relationship |
| Empatie | Empathy | Vnímat stav druhého | Personality / schopnost |
| Soucit | Compassion | Motivace pomoci | Need / Emotion |
| Respekt | Respect | Uznání hodnoty druhého | Relationship |
| Žárlivost | Jealousy | Ohrožení důležitého vztahu | Emotion |
| Smutek ze ztráty | Grief | Ztráta blízkého | Emotion |
| Osamělost | Loneliness | Nedostatek žádoucích vazeb | Emotion (← Needs) |

##### Typy vztahu (kvalitativní)

| Typ | Význam |
| --- | --- |
| Friendship | důvěra, společnost, podpora |
| RomanticLove | blízkost, intimita, partnerství |
| FamilyBond | rodičovská / sourozenecká vazba |
| Attachment | připoutání; bezpečí při přítomnosti |

#### Conflict System

Samostatný systém v `Social.Conflicts`. Konflikt = situace mezi jedinci / ve skupině / mezi skupinami / mezi druhy / organismus↔prostředí / **vnitřní** konflikt motivací.  
Nemusí = fyzický boj — často soupeření, spor, psychologické napětí.

Conflict System **nerozhoduje vítěze sám** — vyhodnotí příčinu, účastníky, Personality, Relationships, Hierarchy, Needs, Fear/Motivation; jednání převezme Behavior / DecisionMaking.

##### Druhy (typ průběhu)

| Kategorie | EN | Příklad |
| --- | --- | --- |
| Fyzický | Physical | rvačka, útok, obrana |
| Verbální | Verbal | hádka, urážky |
| Psychologický | Psychological | zastrašování, manipulace |
| Sociální | Social | vyloučení, odmítnutí |
| Majetkový | Property | spor o vlastnictví |
| Územní | Territorial | boj o teritorium |
| Hierarchický | Hierarchical | spor o postavení |
| Ekonomický | Economic | zdroje, obchod |
| Partnerský | Relationship | žárlivost, rozchod |
| Rodinný | Family | generační spory |
| Skupinový | Group | mezi skupinami |
| Mezidruhový | Interspecies | predátor–kořist |

##### Příčiny (proč vznikl ≠ jak probíhá)

Resource Scarcity, Competition, Dominance, Jealousy, Fear, Distrust, Goal Conflict, Injustice, Territoriality, Revenge, Cultural Differences, …

##### Účastníci

| Typ | Příklad |
| --- | --- |
| Individual | dva lovci o kořist |
| Internal Group | dominance ve smečce |
| Intergroup | dvě vesnice o území |
| Interspecies | vlk × ovce |
| Internal | hlad vs. strach opustit úkryt |

##### Životní cyklus (fáze)

Initiation → Escalation → Confrontation → Resolution → De-escalation → Aftermath → Closed.  
Nemusí dojít k Confrontation (ústup po výhružném signálu).

##### Resolution (způsoby řešení)

Withdrawal, Negotiation, Compromise, Intimidation, Submission, Combat, Mediation, Reconciliation, Separation, Expulsion.

##### Character konfliktu

| | Význam |
| --- | --- |
| Destructive | ničí vztahy / zdraví / zdroje |
| Constructive | lepší rozhodnutí, nové pravidlo |
| Competitive | soutěž, růst schopností |
| Survival | konflikt o přežití |

##### Datový model (Conflict)

| Pole | Význam |
| --- | --- |
| Id | identifikátor |
| Type / Cause | typ průběhu / příčina |
| Phase | aktuální fáze |
| Participants | seznam Id |
| Intensity / Duration | síla a trvání |
| LocationId | volitelně místo |

Podsystémy: ConflictDetection, Causes, Types, Participants, Escalation, Resolution, Consequences, History.

##### Dopady (Aftermath) na jiné systémy

| Systém | Dopad |
| --- | --- |
| Relationships | ↓ Trust, Rivalry, Hostility |
| Emotions | vztek, strach, smutek |
| Mood | stres, frustrace |
| Personality | možné Acquired změny |
| Hierarchy | změna postavení |
| Groups | rozpad / vznik / vyhnání |
| Health | zranění, vyčerpání |
| Memory | vzpomínka na konflikt |
| Needs | ↑ Safety |
| Economy / Resources | ztráta majetku |

#### Společný základ sociálních potřeb

Druh čerpá podmnožinu podle profilu. Kategorie: Social / Reproduction / Individual.

| Kategorie | Potřeba | Člověk | Zvíře |
| --- | --- | --- | --- |
| Social | Společnost | ✓ | ✓ |
| Social | Sounáležitost | ✓ | ✓ |
| Social | Komunikace | ✓ | ✓ |
| Social | Sociální vazby | ✓ | ✓ |
| Social | Bezpečí skupiny | ✓ | ✓ |
| Social | Hierarchie | ✓ | ✓ |
| Social | Spolupráce | ✓ | ✓ |
| Social | Hra | ✓ | ✓ |
| Social | Uznání a respekt | ✓ | — |
| Reproduction | Páření | ✓ | ✓ |
| Reproduction | Péče o potomstvo | ✓ | ✓ |
| Individual | Soukromí / samostatnost | ✓ | ✓ |

#### Katalog — člověk (rozšíření)

| Potřeba | EN | Význam |
| --- | --- | --- |
| Společnost | Companionship | Být mezi lidmi |
| Sounáležitost | Belonging | Někam patřit |
| Bezpečí | Social Security | Ochrana a důvěra |
| Komunikace | Communication | Sdílení informací |
| Přijetí | Acceptance | Být přijímán |
| Vztahy | Relationships | Přátelství, partnerství, rodina |
| Uznání | Recognition | Ocenění a respekt |
| Status | Social Status | Postavení ve skupině |
| Spolupráce | Cooperation | Společné cíle |
| Péče | Caregiving | Poskytovat / přijímat péči |
| Intimita | Intimacy | Blízkost a důvěrné vztahy |
| Reprodukce | Reproduction | Partnerské a rodičovské potřeby |

#### Katalog — zvířata (rozšíření)

Odlišné podle druhu (společenská vs. samotářská). Společenská: vlci, koně, primáti… Samotářská: rysi, medvědi, tygři…

| Potřeba | EN | Význam |
| --- | --- | --- |
| Skupinová příslušnost | Group Belonging | Žít ve skupině |
| Sociální kontakt | Social Contact | Kontakt se stejným druhem |
| Vazba | Social Bonding | Dlouhodobé vztahy |
| Hierarchie | Social Hierarchy | Postavení ve skupině |
| Teritorialita | Territoriality | Ochrana území |
| Páření | Mating | Vyhledávání partnera |
| Rodičovská péče | Parental Care | Péče o potomstvo |
| Spolupráce | Cooperation | Lov, obrana, pohyb |
| Grooming | Grooming | Čištění / upevnění vztahů |
| Hra | Play | Sociální učení |
| Komunikace | Communication | Pachové, zvukové, vizuální signály |
| Samostatnost | Solitude | Individuální prostor |

#### Profil druhu (síla drive, 0–100)

Nedávat každému organismu všechny potřeby. Druh má profil: které sociální potřeby má a jak silně.
Hodnoty ilustrativní (ne věda).

| Vlastnost | Člověk | Vlk | Jelen | Rys |
| --- | --- | --- | --- | --- |
| Social drive | 90 | 90 | 75 | 15 |
| Group bonding | 90 | 95 | 80 | 10 |
| Hierarchy | 70 | 85 | 65 | 20 |
| Territoriality | 40 | 70 | 80 | 95 |
| Parental care | 90 | 90 | 85 | 80 |
| Cooperation | 95 | 90 | 65 | 10 |

Sběr výchozích temperamentů / stádního chování: `Spolecne/ZivaBytost_PARAMETRY.md`, `Zivocichove/_PARAMETRY.md`.

### Personality System (Systém osobnosti)

Samostatný systém v `Psychology`: jak organismus reaguje, rozhoduje se, navazuje vztahy a chová se.
Společný pro lidi i zvířata; druh přidává specifické vlastnosti / váhy.  
**Atributy** (Síla, Inteligence…) ≠ **Personality** (Charakter) — atribut Inteligence je herní stat; Personality.Intelligence je sklon (vnímavost, učenlivost…).

Sběr: `Spolecne/ZivaBytost_PARAMETRY.md` (`Povaha`, `RysyPovahy`, `Vlastnosti`, `Statecnost`…).

#### Osm základních kategorií

| Kategorie | EN | Příklady |
| --- | --- | --- |
| Temperament | Temperament | klidný, výbušný, nervózní, vyrovnaný |
| Sociální charakter | Sociability | společenský, samotářský, přátelský, nedůvěřivý |
| Emoční stabilita | Emotional Stability | stabilní, úzkostný, citlivý, odolný |
| Odvaha | Courage | odvážný, opatrný, bojácný, riskující |
| Inteligence (sklon) | Intelligence | vnímavý, učenlivý, zvídavý, chápavý |
| Aktivita | Activity | aktivní, líný, energický, vytrvalý |
| Agresivita | Aggression | mírný, dominantní, agresivní, teritoriální |
| Adaptabilita | Adaptability | přizpůsobivý, tvrdohlavý, flexibilní, konzervativní |

#### Společný model skóre (0–100)

Herní parametry, ne vědecká psychometrie. Druh určuje výchozí + které skóre vůbec používá.

| Vlastnost | Rozsah | Význam |
| --- | --- | --- |
| Sociability | 0–100 | Společenskost |
| Aggression | 0–100 | Agresivita |
| Curiosity | 0–100 | Zvědavost |
| Courage | 0–100 | Odvaha |
| Fearfulness | 0–100 | Bázlivost |
| Patience | 0–100 | Trpělivost |
| Activity | 0–100 | Aktivita |
| Adaptability | 0–100 | Přizpůsobivost |
| Intelligence | 0–100 | Kognitivní sklony |
| Empathy | 0–100 | Empatie |
| Dominance | 0–100 | Dominance |
| Loyalty | 0–100 | Loajalita (rys; ≠ Trust ve vztahu) |

#### Rozšíření — člověk

| Kategorie | Rysy |
| --- | --- |
| Sociální | empatický, altruistický, sobecký, manipulativní |
| Morální | čestný, spravedlivý, loajální, bezohledný |
| Pracovní | pečlivý, líný, pracovitý, zodpovědný |
| Kognitivní | kreativní, analytický, zvídavý, impulzivní |
| Emoční | optimistický, pesimistický, trpělivý, náladový |
| Vůle | vytrvalý, disciplinovaný, nerozhodný, cílevědomý |
| Společenské | vůdčí, podřízený, soutěživý, spolupracující |

#### Rozšíření — zvířata

Důraz na instinkty, temperament, sociální reakce.

| Kategorie | Rysy |
| --- | --- |
| Temperament | klidné, nervózní, živé |
| Sociální chování | společenské, samotářské, přátelské |
| Agresivita | agresivní, mírné, dominantní |
| Odvaha | odvážné, opatrné, plaché |
| Zvědavost | zvědavé, nedůvěřivé, ostražité |
| Aktivita | aktivní, líné, vytrvalé |
| Teritoriální chování | teritoriální, tolerantní |
| Mateřské chování | pečující, ochranářské, nezávislé |
| Učení | rychle / pomalu se učící |
| Lovecké chování | vytrvalé, trpělivé, impulzivní |

#### Vrozené vs. získané

Osobnost není úplně statická.

**Innate (vrozené):** genetický temperament, přirozená plachost, instinkty, přirozená agresivita / aktivita.  
**Acquired (získané):** odvaha ze zkušenosti, nedůvěra po traumatu, vyšší společenskost, návyky, tolerance k jiným — vliv prostředí, výchovy, vztahů, Memory/Learning.

U každého skóre lze později držet `Innate` + `Acquired` → **dopočítané** `Effective = clamp(Innate + Acquired)` (přesný vzorec doplnit).

### Emotional System

Součást `Psychology` (ne Social). Propojuje potřeby, osobnost, vztahy, paměť a rozhodování — stejná situace, jiná reakce dvou entit.

#### Emotion ≠ Mood ≠ Mental Health ≠ Personality

| | Emotion | Mood | Mental Health | Personality |
| --- | --- | --- | --- | --- |
| Co | reakce na událost | střednědobý psychický stav | dlouhodobá psychická kondice | charakterové nastavení |
| Příklad | strach z vlka | napjatá nálada po hádce | chronický stres | přirozeně plachý |
| Tempo | Immediate | Short-term (hodiny) | Long-term (dny–týdny) | velmi dlouhodobé |

Detail nálady → [Mood System](#mood-system).  
Veselý člověk může být teď naštvaný; plachý jelen po zkušenosti odvážnější.

#### Osm kategorií (herní klasifikace)

| Kategorie | EN | Emoce |
| --- | --- | --- |
| Radost | Happiness | radost, štěstí, nadšení, euforie |
| Smutek | Sadness | smutek, žal, zklamání, osamělost |
| Strach | Fear | strach, úzkost, panika, nejistota |
| Vztek | Anger | vztek, hněv, podráždění, frustrace |
| Překvapení | Surprise | úžas, překvapení, úlek |
| Odpor | Disgust | znechucení, odpor, averze |
| Náklonnost | Affection | láska, něha, vděčnost, soucit |
| Klid | Calmness | uvolnění, spokojenost, bezpečí, důvěra |

Doplňkové typy (model): Curiosity, Frustration, Grief, Jealousy, …

#### Profil druhu (které emoce simulovat)

Společný Emotional System; druh určuje sadu. `—` = v základní abstrakci nepoužívat (ne „zvíře to nemá“).

| Emoce | Člověk | Vlk | Jelen | Pes |
| --- | --- | --- | --- | --- |
| Radost | ✓ | ✓ | ✓ | ✓ |
| Strach | ✓ | ✓ | ✓ | ✓ |
| Vztek | ✓ | ✓ | ✓ | ✓ |
| Smutek | ✓ | ✓ | ✓ | ✓ |
| Náklonnost | ✓ | ✓ | ✓ | ✓ |
| Zvědavost | ✓ | ✓ | ✓ | ✓ |
| Žárlivost | ✓ | ✓ | kontext | ✓ |
| Vděčnost | ✓ | — | — | — |
| Stud | ✓ | — | — | — |
| Vina | ✓ | — | — | — |

#### Parametry EmotionalState

| Parametr | Rozsah | Význam |
| --- | --- | --- |
| Type | enum | Joy, Fear, Anger, … |
| Intensity | 0–100 | síla |
| Duration | čas | jak dlouho přetrvá |
| Trigger | událost / text | co vyvolalo |
| SourceEntityId | Id? | volitelně kým / čím |

Update: Duration a Intensity klesají s časem (decay); při Intensity≤0 nebo Duration≤0 emoce zmizí.  
Stejný Type + Source se sčítá / prodlužuje (ne nutně nová položka).

Emoce **vznikají z událostí**, ne z oddělených timerů „jen tak“.

#### Příklady triggerů

| Událost | Možná emoce |
| --- | --- |
| Získání potravy | Radost, uspokojení |
| Dlouhodobý hlad | Frustrace |
| Útok predátora | Strach |
| Ztráta partnera | Smutek / Grief |
| Setkání s přítelem | Radost |
| Zrada | Vztek + dopad na Trust |
| Narození potomka | Radost, náklonnost |
| Neznámé prostředí | Nejistota, zvědavost |
| Úspěšný lov | Uspokojení |
| Ohrožení potomka | Strach, agresivita (→ Behavior) |

Jedna událost může spustit více emocí najednou.

#### Tok mezi systémy

```
Perception → Memory + Personality
         → Emotional System (Intensity / Duration)
         → Motivation + DecisionMaking
         → Behavior
         → nové události / Memory
```

Physiology (hlad, energie…) a Social (Needs, Relationships) vstupují do Motivation / DecisionMaking spolu s emocemi.

#### Později

Emocionální konflikty, přechody mezi emocemi, silnější vliv Personality na decay/amplifikaci.

### Mood System

Samostatná vrstva `Psychology.Mood`. **Není seznam nálad** — je to dynamické vyhodnocení životních podmínek (**Mood Factors**).  
Nálada = výsledek součtu mnoha faktorů (krátké/dlouhé, zesilující/protichůdné). Štítky (Happy, Tense…) jsou jen **dopočítané** z výsledku.

#### Tři úrovně (bez kruhových závislostí)

| Vrstva | Co | Příklad |
| --- | --- | --- |
| **Input Factors** | objektivní podmínky | hlad, práce, počasí |
| **Mood** | výsledný psychický stav | spokojenost, podrážděnost |
| **Behavior Modifiers** | dopad na chování | ochota pracovat, komunikovat |

Špatná nálada může snížit pracovní motivaci — ale ta motivace **nesmí** znovu vstoupit jako nezávislý negativní Input Factor, pokud už je důsledkem Mood.

Zásada: **objektivní podmínka ≠ subjektivní hodnocení.** Déšť jednomu vadí, druhému ne — oddělit Value prostředí od Weight/Sensitivity jedince (MoodProfile).

#### Architektura Mood (datově řízené faktory)

```
Psychology / Mood
├── MoodFactors
│   ├── Physiological / Occupational / Social / Status
│   ├── Environmental / Material / Personal / Biological
├── MoodProfiles          ← váhy a citlivosti jedince / druhu
├── MoodSensitivity
├── MoodCalculation       ← M_target
├── MoodDynamics          ← přibližování v čase
├── MoodState
└── MoodEffects           → Behavior Modifiers
```

Objekty: `MoodFactorDefinition`, `MoodFactorInstance`, `MoodProfile`, `MoodState`, `MoodCalculator`, `MoodDynamics`.  
Nové faktory = data, ne změna jádra.

#### Osm kategorií Mood Factors

| Kategorie | EN | Faktory |
| --- | --- | --- |
| Fyziologické | Physiological | hlad, žízeň, energie, únava, bolest, zdraví |
| Pracovní | Occupational | vytížení, úspěch, neúspěch, monotónnost |
| Sociální | Social | přátelství, rodina, samota, konflikty, přijetí |
| Společenské | Status | postavení, uznání, respekt, diskriminace |
| Environmentální | Environmental | počasí, teplota, světlo, hluk, prostředí |
| Materiální | Material | jídlo, bydlení, majetek, bezpečí |
| Osobní | Personal | úspěchy, cíle, svoboda, rozvoj |
| Biologické | Biological | hormony, věk, reprodukce, zdravotní stav |

U zvířat jiné váhy: status u společenských druhů; teritorium/bezpečí i u samotářů.

#### Vlastnosti každého faktoru

| Pole | Význam |
| --- | --- |
| Value / Fᵢ | aktuální vliv (−100…+100), z podmínek |
| Weight / Wᵢ | důležitost pro organismus (profil) |
| Sensitivity / Sᵢ | citlivost jedince na faktor |
| Duration | jak dlouho působí |
| Trend | zlepšuje se / zhoršuje se |

Příklad: stejná těžká práce — A (pracovitost 90, citlivost na únavu 30, potřeba uznání 80) spokojený; B (40 / 85 / 35) vyčerpaný a frustrovaný.

#### Výpočet cílové nálady

Každý faktor → vliv Fᵢ ∈ [−100, +100]. Vážený průměr:

`M_target = Σ(Fᵢ · Wᵢ · Sᵢ) / Σ(Wᵢ · Sᵢ)`

Výsledek −100…+100. Faktory nemusí být lineární (mírná únava ≈ 0, extrémní únava silně negativní).

Ilustrace (stejné váhy): jídlo +80, práce +65, únava −45, počasí +35, přátelé +75, nízký status −40 → orientačně **M_target ≈ +38**.

#### MoodState a štítky

MoodState drží aktuální hodnoty (blíží se k targetu), ne pevný výčet nálad jako primární model.  
Volitelné dimenze / agregáty: Happiness (−100…100), Stress, Confidence, Motivation*, SocialSatisfaction, MentalStability (0–100).  
`CurrentMood` / MoodType = **dopočítané** z prahů (Neutral, Happy, Excited, Calm, Tense, Stressed, Sad, Depressed, Apathetic…) — pro UI a Behavior Modifiers.

\*Motivation zde = složka MoodState; Motivation AI systém je jiná vrstva (nesměšovat Input Factor ↔ důsledek).

#### Dynamika v čase

1. **Immediate** — Emotion  
2. **Short-term** — Mood (hodiny)  
3. **Long-term** — Mental Health (dny–týdny)

`M_{t+Δt} = M_t + (M_target − M_t) · (1 − e^{−k·Δt})`  
`k` moduluje Personality / MentalStability.

#### MoodEffects → Behavior

| Štítek (dopočítaný) | Dopad (návrh) |
| --- | --- |
| Happy | více komunikace / spolupráce |
| Excited | vyšší aktivita, zvědavost |
| Calm | stabilnější rozhodování |
| Tense | vyšší ostražitost |
| Stressed | horší rozhodování pod tlakem |
| Sad / Depressed / Apathetic | méně sociálna / motivace / iniciativy |

Filtr: Personality + druh (stres u zvěře → útěk/obrana).

#### Mental Health (slot)

Chronický stres, dlouhodobá úzkost, vyčerpání, odolnost, dlouhodobá pohoda.  
**Personality → Emotions → Mood → Mental Health** (vzájemné vlivy).

Sběr: `Stres`, `Stesti` z `ZivaBytost_PARAMETRY.md` → Mood / Mental Health (ne duplicitně ve Fyziologii).

### Harvesting & Butchery (Získávání a zpracování kořisti)

Součást `Resources & Crafting`. Platí obecně (zvíře, rostlina, strom, nerost, nestvůra, i rozebíraná výbava) — **Decomposition je obecný systém pravidel**, ne jen řeznictví.

Sběr: `Spolecne/Casti_PARAMETRY.md`, `Spolecne/Kvalita_PARAMETRY.md`, `Postava/Dovednosti_PARAMETRY.md`, `Naradi/_PARAMETRY.md`, taxony živočichů/rostlin.

#### Základní princip

| Role | Co dělá |
| --- | --- |
| Entita / druh | **Loot Profile** = potenciál materiálu (strom částí) |
| Instance | upraví množství/kvalitu (věk, pohlaví, zdraví, výživa, poškození, způsob smrti, stáří kořisti…) |
| Hráč | dovednost + nářadí (+ stanice) = co získá, jak hluboko rozloží, jak kvalitně zpracuje |

**Ne:** pevný loot table předmětů.  
**Ne:** tři různé enginy pro řezníka / koželuha / alchymistu — jeden systém, různé odbornosti.

#### Tři schopnosti (dovednostní osa)

| Schopnost | Význam |
| --- | --- |
| **Extraction** | co z entity dokáže získat |
| **Decomposition** | na jak jemné části umí surovinu rozložit |
| **Processing** | jak kvalitně dál zpracuje (výtěžnost, odpad, kvalita, vzácné komponenty) |

Dovednost **nevyrobí** materiál, který v entitě nebyl — jen zlepší využití, identifikaci a zachování kvality.

#### Hierarchie — Resource Decomposition Tree (příklad: jelen)

```
Jelen (kompletní kořist)
├── Hlava → parohy, lebka, zuby…
├── Trup → hřbet, žebra, orgány…
├── Přední končetiny → kosti, šlachy, maso…
├── Zadní končetiny → stehno → svalovina, tuk, šlachy, odřezky…
├── Kůže → kožešina / useň…
├── Vnitřní orgány → játra, srdce…
└── Krev → alchymie…
```

Výstup jednoho kroku = vstup dalšího.  
Nezkušený: celé stehno. Řezník: jednotlivé druhy masa. Koželuh: kůže. Alchymista: vzácné biologické komponenty.

#### Loot Profile u druhu (ne pevný seznam itemů)

Každá položka stromu:

| Parametr | Význam |
| --- | --- |
| MaterialId | identifikace materiálu / části |
| Quantity | dostupné množství (základ druhu) |
| Quality | kvalita |
| Condition | aktuální stav (instance) |
| ExtractionDifficulty | obtížnost získání |
| RequiredSkill | požadovaná dovednost (+ úroveň) |
| DecompositionProfile | možné další rozložení |

Příklad skupin: Body (Head, Torso, Legs…) / Biological (Skin, Blood, Organs, Bones) / Special (Antlers, Teeth, RareComponents).

#### Zachování materiálu (ekonomika)

Ilustrace (herní, ne věda): stehno 12 kg → maso 7 + tuk 2 + kost 2 + ostatní 1.  
Součet podčástí ≤ výchozí množství. Rozebírání **nevytváří** hmotu navíc.

Dovednost ovlivní: využitelné %, odpad, zachování kvality, odhalení vzácných částí, rychlost — ne magické množení surovin.

#### Profese → dovednost (společný systém)

| Profese | Dovednost (sběr) | Co umožňuje |
| --- | --- | --- |
| Bez zkušeností | Basic Harvesting | základní části / `maso_neurcite` |
| Lovec | Hunting / Lov | lepší zachování kořisti, kvalitnější získání |
| Řezník | Butchery / Řeznictví | porce masa, identifikace |
| Koželuh | Tanning | kůže, useň |
| Kovář / materiál | Material Processing | kosti, rohy dle receptur |
| Alchymista | Alchemy / Alchymie | speciální biologické komponenty |

Požadavky činnosti: dovednost + nástroj (+ pracovní stanice). Kvalita: default z dovednost × nářadí; nástroj zastropuje (viz Kvalita).

#### Druh ≠ instance

Dva jeleni stejného druhu ≠ stejný výnos. Instance mění výsledek: věk/velikost, pohlaví, zdraví, výživa/kondice, poškození těla, způsob usmrcení, doba od získání, zkušenost hráče, nástroje.

#### Tři technické podsystémy

1. **Loot Definition** — co entita obsahuje (profil druhu + úpravy instance)  
2. **Harvesting** — co hráč dokáže získat (Extraction)  
3. **Processing** — další rozklad a zpracování (Decomposition + Processing)

#### Univerzální použití Decomposition

Stejná logika: rostliny (stonek → vlákna…), stromy (kmen → prkna…), nerosty (ruda → kovy…), nestvůry, výbava (zbroj → kov + kůže…).
