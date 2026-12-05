# M09 Sociální vztahy — `socialni_vazby`

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`).

## Účel

Vztahy mezi jedinci, skupiny, stádo / smečka, konflikty.

## Definice (druh) — `socialni_vazby.definice`

`SocialStructure`, `InteractionProfile`.

## Genetika (individuální korekce) — `socialni_vazby.genetika`

Zatím prázdný slot (vzorec dědičnosti je odložen). Navržená korekce, čeká na potvrzení: korekce sklonů.

## Instance (herní data jedince) — `socialni_vazby.instance`

`RelationshipState`, `GroupMembership`, `HierarchyScores`.

## Rozhraní

Princip (odsouhlaseno 2026-12-05, Jan, t1303u; viz [Organismus.md](../Organismus.md)): modul má v C# vlastní rozhraní pro definici, genetiku, instanci a výpočet výsledných hodnot. Ostatní systémy s modulem pracují jen přes něj a přes fasádu entity, nikdy přímo s jeho daty.

Co modul nabízí ostatním (jen popis, bez kódu; **návrh, čeká na potvrzení**): vztahy k jiným jedincům (náklonnost, důvěra, strach), členství a postavení ve skupině, příbuznost.

## Závislosti

M1, M4, M8, M10. **První:** slot (stádo až později).

## Odsouhlasená rozhodnutí

Z `Moduly_navrh.md`:

- **Odsouhlaseno 2026-12-05 (Jan, t1299u):** M9 — vztah k jedinci má tři skóre: náklonnost, důvěra, strach; postavení ve skupině je samostatná jedna osa.
- **Odsouhlaseno 2026-12-05 (Jan, t1322u):** vztah = **typ vazby** (více najednou: rodič, potomek, sourozenec, partner, člen smečky/stáda, známý, pán) + **hodnocení** (tři skóre náklonnost, důvěra, strach; postavení ve skupině samostatná osa) + **konflikt** (žádný, rivalita, nepřátelství, otevřený konflikt), kombinovatelný s jakoukoli vazbou. `RelationshipType` se tím přepisuje. `Bond` z M19 je hrana v M09 typu „pán“ (vysoká náklonnost a důvěra); M19 při dosažení hranice tuto vazbu vytvoří.
- **Odsouhlaseno 2026-12-05 (Jan, t1319u):** tento modul vlastní náklonnost, důvěru a strach vůči jedinci. Jen on je ukládá a mění; ostatní čtou přes rozhraní. Strach vůči jedinci zde není totéž co emoce strach v M10.

Z `TODODodo.md` (odškrtnuté položky):

- [x] `HerdCohesion` / `GroupDanger` / `SharedAlarm` — objekty v Social (čísla práhů chybí)
- [x] `InteractionProfile` a kategorie `InteractionCatalog`

Z `Principy_ze_simulace.md` (ověřeno v simulaci, schváleno):


Z tabulky „Kde je Organismus širší“ (stav jádra simulace):

| Oblast v Organismu | Stav v jádru |
|---|---|
| Paměť, vztahy, nálada, emoce, osobnost, konflikty, reprodukce, genetika | Připravují se kroky `sim-pamet`, `sim-vsimavost`, `sim-stadovost`; zbytek později |

## Návrhy čekající na potvrzení

Zatím žádné samostatné návrhy mimo „Chybějící parametry“ (také návrh, čeká na potvrzení). (Starší doporučení „2–3 hodnoty (náklonnost, strach, hněv)“ je zrušené; platí tři skóre z t1299u / t1322u.)

## Chybějící parametry

**Návrh, čeká na potvrzení.** Parametry, které skutečný organismus potřebuje a které nejsou ani v Organismu, ani ve `Spolecne` (inspirace: biologie, etologie, DrD, RimWorld, Dwarf Fortress, Crusader Kings; názvy pracovní).

- `TerritorialAggression` a `TerritoryOverlapTolerance` — nový; vztah k cizím jedincům v teritoriu.
- `DominanceRank` (jedna osa) a `RankStability` — nový; zjednodušená hierarchie pro zvěř, Organismus má šest os.
- `HerdSize` rozsah (min, optimum, max) — nový; stádo pod minimum je nervózní, nad maximum se dělí.
- `SocialNeed` jako uložená hodnota (osamělost) — nový; u lidí i stádních druhů, dnes je potřeba jen v katalogu.
- `Reputation` (jak mě vidí skupina jako celek, ne jednotlivec) — nový; CK / DF-styl postavení; `Trust` už je skóre vztahu.
- `Kinship` (příbuznost, rodokmen) — nový; vazba na rodinu, partnera a dědičnost.
- `GroupMorale` — nový; sdílený strach a útěk celého stáda.

## Otevřené otázky

- kdy zapojit hierarchii; Friendship a Love (zda skóre, typ, nebo obojí). Typ vazby, tři skóre a konflikt jsou odsouhlasené (t1299u, t1322u).
- [ ] `tlupa` → `SocialStructure` (Family vs Herd)
- [x] Rozdělit `RelationshipType` (typ vazby zvlášť, rivalita / nepřátelství zvlášť) — **odsouhlaseno 2026-12-05 (Jan, t1322u):** typ vazby + hodnocení + konflikt, viz „Odsouhlasená rozhodnutí“.
- [ ] Friendship a Love: skóre, typ, nebo obojí
- [x] Kolik vztahových skóre na hranu v první verzi — odsouhlaseno 2026-12-05 (Jan, t1299u, t1322u): tři skóre náklonnost, důvěra, strach; postavení ve skupině je samostatná osa
- [ ] Které osy hierarchie platí u samotáře
- [ ] Signály komunikace (`CommunicationSignalCatalog`) — prázdné
- [ ] Čísla rádiusu soudržnosti a vzorec nebezpečnosti skupiny
- [ ] `ThreatSensitivity` nesplést s rysem strachu — ověřit na příkladu
- [ ] Konkrétní signály (varovný křik) nechat zavřené

## Podrobný model (přesunuto z Organismu.md)

Původní řádky `Organismus.md` @ `faaac03`: 227–230, 238, 854–896, 898, 1293–1318, 1320, 1414–1428, 1465–1481, 1549–1554, 1563, 1567, 1573, 2251–2473. Vlastnictví polí (`Owner`: Species / Genetics / Instance) je v tabulkách u každého pole.

### OrganismDefinition — identita druhu (výřez pro tento modul)

| Id | Name | DataType | Owner | Storage | Unit / Allowed | Description |
| --- | --- | --- | --- | --- | --- | --- |
| `SocialStructure` | Sociální uspořádání | Enum | Species | stored | `SocialStructure` | Výchozí; konkrétní smečka = Group |

### Social — datový model

Stav: **kostra**. Katalog: [katalog níže](../Spolecne.md#katalog-parametrů) — Relationships, Hierarchy, Groups, Conflict System.

Tři oddělené věci: vztah ke konkrétnímu jedinci ≠ postavení ve skupině ≠ členství.

### Objekty

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `RelationshipState` | Instance (hrana A→B) | `SourceId`, `TargetId`, skóre, `RelationshipType` |
| `Group` | svět (ne uvnitř jedince) | identita skupiny, typ |
| `GroupMembership` | Instance | `GroupId`, role |
| `HierarchyScores` | Instance × Group | Authority, Dominance, Prestige, Power, Experience, Wealth |
| `HerdCohesion` | svět / computed | dočasná skupina v rádiusu (Všímavost t1254–t1256); řetěz přes vzájemný whitelist |
| `GroupDanger` | computed | nebezpečnost skupiny z lokálních bonusů členů; predátor vs hlad |
| `SharedAlarm` | Group | sdílený poplach — jeden člen detekoval hrozbu |
| `Conflict` | svět | typ, příčina, fáze, účastníci, intenzita |

Vztah je evidovaný oběma směry; hodnoty **nemusí** být symetrické (A→B ≠ B→A).

Na hraně jsou odsouhlasená tři skóre (t1299u, t1322u): náklonnost, důvěra, strach. Starší katalog deseti os (Affection, Friendship, Love, Trust, Respect, Fear, Loyalty, Attachment, Rivalry, Hostility) zůstává historickým náčrtem, ne cílovým modelem první verze.

### Enum vs katalog

| | |
| --- | --- |
| Typ vazby (více najednou, t1322u) | rodič, potomek, sourozenec, partner, člen smečky/stáda, známý, pán |
| Konflikt na hraně (t1322u) | žádný, rivalita, nepřátelství, otevřený konflikt — kombinovatelný s jakoukoli vazbou |
| Původní enum `RelationshipType` | Stranger, Acquaintance, Friend, CloseFriend, Mate, Family, Rival, Enemy — **nahrazený** rozdělením typ / hodnocení / konflikt (t1322u) |
| Enum | `ConflictPhase`, `ConflictResolution`, `ConflictCharacter` (Destructive / Constructive / Competitive / Survival) |
| Katalog | `ConflictCauseCatalog`, `CommunicationSignalCatalog`, typ skupiny může začít jako enum `SocialStructure` a konkrétní skupina je instance |
| Číslo | skóre vztahu, hierarchie, `Intensity` konfliktu |

`Conflict` nevybírá vítěze. Jednání řeší [Behavior](../M06_rozhodovani_cinnosti/M06_rozhodovani_cinnosti.md#behavior--datový-model).

Sociální potřeby (Companionship, …) jsou `NeedCatalog`, ne kopie Relationship.

### Doplnit

- `RelationshipType` je rozdělený (t1322u): typ vazby, tři skóre, konflikt.
- Zda Friendship/Love jsou skóre, typ, nebo obojí — stále otevřené
- Hierarchie: které osy platí pro samotářský druh
- Communication zatím bez signálového modelu

### Interakce

Stav: **kostra**. Žádná nová vztahová skóre — interakce mění ta stávající.

#### `InteractionProfile`

| Id | Význam |
| --- | --- |
| `SocialInitiative` | ochota zahájit kontakt |
| `ApproachTolerance` | tolerance přiblížení |
| `PreferredDistance` | sociální vzdálenost |
| `TouchTolerance` | fyzický kontakt |
| `RecognitionAbility` | rozpoznání jedinců |
| `ThreatSensitivity` | citlivost na hrozbu — **není** kopie Fearfulness |
| `SocialResponsiveness` | odezva na sociální podnět |
| `CommunicationRange` | dosah |
| `CommunicationChannels` | zvuk, postoj, pach, dotyk |

Část na druhu, část na jedinci.

#### `InteractionCatalog`

Kategorie: sociální, fyzické, skupinové, potravní, reprodukční, komunikační, herní. Záznam: účastníci, podmínky, výsledek, následky jako událost.

Konkrétní volání (varovný křik jelena) se do katalogu signálů **zatím nevypisují** — jen kanály.

#### SocialStructure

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

`tlupa` z Resources nemá samostatnou hodnotu — dočasně `Family` nebo `Herd`; rozhodnutí v [TODODodo.md](../TODODodo.md).

#### RelationshipType

Odsouhlaseno 2026-12-05 (Jan, t1322u). Původní dočasný enum (Stranger, Acquaintance, Friend, CloseFriend, Mate, Family, Rival, Enemy) míchal typ vazby a valenci a je **nahrazený**. Vztah má tři složky, které se kombinují:

1. **Typ vazby** — jedinec může mít vůči druhému více typů najednou: rodič, potomek, sourozenec, partner, člen smečky/stáda, známý, pán.
2. **Hodnocení** — tři skóre: náklonnost, důvěra, strach. Postavení ve skupině je samostatná osa (t1299u).
3. **Konflikt** — žádný, rivalita, nepřátelství, otevřený konflikt; kombinovatelný s jakoukoli vazbou.

`Bond` z ochočení je hrana typu „pán“ s vysokou náklonností a důvěrou (vytváří ji M19 při dosažení hranice).

#### ConflictPhase

`Initiation`, `Escalation`, `Confrontation`, `Resolution`, `DeEscalation`, `Aftermath`, `Closed`.

#### ConflictResolution

`Withdrawal`, `Negotiation`, `Compromise`, `Intimidation`, `Submission`, `Combat`, `Mediation`, `Reconciliation`, `Separation`, `Expulsion`.

#### ConflictCharacter

`Destructive`, `Constructive`, `Competitive`, `Survival`.

### Katalogy (ne enumy) (výřez pro tento modul)

Nové položky se přidávají v datech.

| Katalog | Příklady | Poznámka |
| --- | --- | --- |
| `ConflictCauseCatalog` | ResourceScarcity, Fear, Dominance, Jealousy | |
| `CommunicationSignalCatalog` | WarningCall, MatingCall, ThreatDisplay | |
| `InteractionCatalog` | Approach, Groom, AlarmCall, … | kanály ano, konkrétní volání později |

#### Social Behavior

Samostatný systém (`Social`): spolupracuje s Physiology a Psychology, není jejich součástí.
Výstupní jednání je `Behavior` (po DecisionMaking).
Příklad: hladový vlk vs. vazba ke smečce; rys nemusí hledat kontakt (nízká Sociability).

##### Oddělení vrstev (Social × Psychology)

| Věc | Systém | Význam |
| --- | --- | --- |
| **Needs** | Social | co *potřebuje* (drive) |
| **Relationships** | Social | *ke komu* jaký vztah (A→B) |
| **Hierarchy** | Social | *jaké postavení* ve skupině |
| **Groups** | Social | *kam patřím* |
| **Emotions** | Psychology | co právě *prožívá* |

##### Instance u entity (zatím)

- Cíl zájmu
- Domov: nora / stáj / salaš / dům
- Členství ve Groups (viz níže); typ života (samotář / smečka…) → GroupIdentity / profil druhu
- *(Agresivita → Personality.Aggression)*
- Directed vztahy: seznam RelationshipState (Source → Target)
- Hierarchy skóre per Group (ne jedno globální číslo)

##### Podsystémy Social

1. **Relationships** — individuální vazby  
2. **Hierarchy** — postavení a pravomoci  
3. **Groups** — rodiny, smečky, vesnice, …  
4. **Communication** — signály, řeč  
5. **Conflicts** — Conflict System (nejen fyzický boj)  
6. **Cooperation** — spolupráce  
7. **Reproduction (sociální vrstva)** — partnerské / rodičovské *chování*  
   *(biologické stavy v `Biology.Reproduction`; drive v Needs)*  

Sociální *potřeby* (Companionship…) → [Needs System](../M03_potreby_vyziva/M03_potreby_vyziva.md#needs-system) (kategorie Social), ne duplicitní podsystém.

##### Relationships — vztahy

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

##### Social Hierarchy — sociální hierarchie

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

##### Groups — skupiny

Členství oddělené od vztahu i hierarchie. Entita může být ve **více skupinách**; každá má vlastní Hierarchy / Leadership.

Příklady: rodina, přátelská skupina, pracovní skupina, lovecká smečka, vesnice, kmen, cech, armáda; u zvířat smečka / stádo / hejno / roj.

| Podsystém | Význam |
| --- | --- |
| Membership | kdo je člen |
| GroupIdentity | typ a cíle skupiny |
| GroupDynamics | vnitřní dynamika |
| Leadership | vedení (napojení na Hierarchy) |

Instance „Sociální chování“ (samotář / rodina / smečka…) = výchozí sklon druhu / GroupIdentity, ne náhrada Membership.

##### Spolupráce Relationships × Hierarchy × Groups

| Entita | Vztah k vůdci | Postavení (Hierarchy) |
| --- | --- | --- |
| Lovec A | Trust 90 | vysoký Respect |
| Lovec B | Trust 30 | nízký Respect |
| Řemeslník | Respect 95 | vysoká Prestige |
| Strážce | Loyalty 90 | vysoká Authority v obraně |

Relationships = jak jedinec vnímá ostatní. Hierarchy = pravomoci a možnosti ve skupině. Groups = sdílené cíle a příslušnost.

##### Affection & Emotional Bonds (Náklonnost a citové vazby)

Podoblast Relationships (+ emoce v Psychology). Detail kategorií a typů vazeb.

###### Kategorie náklonnosti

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

###### Typy vztahu (kvalitativní)

| Typ | Význam |
| --- | --- |
| Friendship | důvěra, společnost, podpora |
| RomanticLove | blízkost, intimita, partnerství |
| FamilyBond | rodičovská / sourozenecká vazba |
| Attachment | připoutání; bezpečí při přítomnosti |

##### Conflict System

Samostatný systém v `Social.Conflicts`. Konflikt = situace mezi jedinci / ve skupině / mezi skupinami / mezi druhy / organismus↔prostředí / **vnitřní** konflikt motivací.  
Nemusí = fyzický boj — často soupeření, spor, psychologické napětí.

Conflict System **nerozhoduje vítěze sám** — vyhodnotí příčinu, účastníky, Personality, Relationships, Hierarchy, Needs, Fear/Motivation; jednání převezme Behavior / DecisionMaking.

###### Druhy (typ průběhu)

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

###### Příčiny (proč vznikl ≠ jak probíhá)

Resource Scarcity, Competition, Dominance, Jealousy, Fear, Distrust, Goal Conflict, Injustice, Territoriality, Revenge, Cultural Differences, …

###### Účastníci

| Typ | Příklad |
| --- | --- |
| Individual | dva lovci o kořist |
| Internal Group | dominance ve smečce |
| Intergroup | dvě vesnice o území |
| Interspecies | vlk × ovce |
| Internal | hlad vs. strach opustit úkryt |

###### Životní cyklus (fáze)

Initiation → Escalation → Confrontation → Resolution → De-escalation → Aftermath → Closed.  
Nemusí dojít k Confrontation (ústup po výhružném signálu).

###### Resolution (způsoby řešení)

Withdrawal, Negotiation, Compromise, Intimidation, Submission, Combat, Mediation, Reconciliation, Separation, Expulsion.

###### Character konfliktu

| | Význam |
| --- | --- |
| Destructive | ničí vztahy / zdraví / zdroje |
| Constructive | lepší rozhodnutí, nové pravidlo |
| Competitive | soutěž, růst schopností |
| Survival | konflikt o přežití |

###### Datový model (Conflict)

| Pole | Význam |
| --- | --- |
| Id | identifikátor |
| Type / Cause | typ průběhu / příčina |
| Phase | aktuální fáze |
| Participants | seznam Id |
| Intensity / Duration | síla a trvání |
| LocationId | volitelně místo |

Podsystémy: ConflictDetection, Causes, Types, Participants, Escalation, Resolution, Consequences, History.

###### Dopady (Aftermath) na jiné systémy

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
