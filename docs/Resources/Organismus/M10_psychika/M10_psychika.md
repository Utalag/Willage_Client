# M10 Psychika — `povaha_rysy`, `emoce_nalada`, `presvedceni`

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`).

## Účel

Povaha, emoce, nálada, přesvědčení.

## Definice (druh) — `povaha_rysy.definice`

druhová povaha, profil emocí, `Conviction` výchozí.

## Genetika (individuální korekce) — `povaha_rysy.genetika`

Zatím prázdný slot (vzorec dědičnosti je odložen). Navržená korekce, čeká na potvrzení: `PersonalityGenes` (vrozené).

## Instance (herní data jedince) — `povaha_rysy.instance`

získané rysy, `EmotionalState`, `MoodState`, `Stres`, `Stesti`, `Conviction`.

## Rozhraní

Princip (odsouhlaseno 2026-12-05, Jan, t1303u; viz [Organismus.md](../Organismus.md)): modul má v C# vlastní rozhraní pro definici, genetiku, instanci a výpočet výsledných hodnot. Ostatní systémy s modulem pracují jen přes něj a přes fasádu entity, nikdy přímo s jeho daty.

Co modul nabízí ostatním (jen popis, bez kódu; **návrh, čeká na potvrzení**): efektivní rysy povahy, emoce, nálada, stres.

## Závislosti

M4, M9; volitelně M3 (čte potřeby, např. hlad; stres vlastní tento modul). **První:** slot (`povaha_rysy` hrubě). Pravidlo závislostí: [Organismus.md](../Organismus.md#závislosti-modulů) (t1317u).

## Odsouhlasená rozhodnutí

Z `Moduly_navrh.md`:

- **Odsouhlaseno 2026-12-05 (Jan, t1299u):** M10 — rys = vrozená část (genetika) + získaná část (zážitky), omezeno na rozsah rysu.
- **Odsouhlaseno 2026-12-05 (Jan, t1319u):** tento modul vlastní emoce (strach), náladu (stres) a rysy (bázlivost). Jen on je ukládá a mění; ostatní čtou přes rozhraní. Strach z vlka je emoce zde; potřeba `Bezpeci` z ní roste v M03, stres v M03 není.

Z `TODODodo.md` (odškrtnuté položky):

- [x] Mapování ZivaBytost (`Povaha`, `RysyPovahy`, `Vlastnosti`, `Vlohy`, `Statecnost`, `Stres`, `Stesti`, …) — pole v Psychologie
- [x] `EventReactionProfile` → emoce, `MoodFactorCatalog`, paměť, motivace
- [x] Nálada nemění akci přímo

Z `Principy_ze_simulace.md` (ověřeno v simulaci, schváleno):


Z tabulky „Kde je Organismus širší“ (stav jádra simulace):

| Oblast v Organismu | Stav v jádru |
|---|---|
| Paměť, vztahy, nálada, emoce, osobnost, konflikty, reprodukce, genetika | Připravují se kroky `sim-pamet`, `sim-vsimavost`, `sim-stadovost`; zbytek později |

## Návrhy čekající na potvrzení

Zatím žádné samostatné návrhy (viz „Chybějící parametry“ — také návrh, čeká na potvrzení).

## Chybějící parametry

**Návrh, čeká na potvrzení.** Parametry, které skutečný organismus potřebuje a které nejsou ani v Organismu, ani ve `Spolecne` (inspirace: biologie, etologie, DrD, RimWorld, Dwarf Fortress, Crusader Kings; názvy pracovní).

- `Morale` (bojová morálka, ochota držet pozici) — nový; v Organismu jen zmínka, rozhoduje o útěku z boje.
- `StressThreshold` / `BreakdownType` (zhroucení: útěk, agrese, apatie) — nový; RimWorld-styl mentální zlom, `MentalHealthState` je jen slot.
- `Traits` s pevnou sadou a opozicí (odvaha × plachost) — nový; osobnostní osy bez konkrétních rysů se těžko ladí.
- `Mourning` (doba a dopad smutku po ztrátě) — nový; `Grief` je v Organismu jen položka katalogu emocí.
- `Boredom` / `Stimulation` jako stavy — nový; zvědavost, hra, nuda u lidí a inteligentních druhů.
- `Addiction` (závislost) a `Craving` — nový; DF/RimWorld, v Organismu jen zmínka.
- `Beliefs` / `Values` (co je pro jedince důležité) — nový; základ konfliktů a rozhodnutí u lidí; `Conviction` je jedna osa.
- `MoodMemory` / `Thoughts` (seznam důvodů nálady s dobou) — nový; hráč má vidět, proč je nálada taková.

## Otevřené otázky

- `Effective = clamp(Innate + Acquired)`; škála `Stesti`; zda zvěř zapojuje `presvedceni`.
- [ ] Vzorec `Effective = clamp(Innate + Acquired)`
- [ ] Profil emocí / stavů druhu (podmnožina u zvěře)
- [ ] Sjednotit škálu `Stesti` (0–100) vs Happiness (−100…100)
- [ ] Pole `MentalHealthState`
- [ ] Mood faktory jako data (`MoodFactorCatalog`)
- [ ] Zda zvěř vždy zapojuje `Conviction`
- [ ] Tabulka reakcí pro jelen a vlk (predátor, potrava, narušení spánku)

## Podrobný model (přesunuto z Organismu.md)

Původní řádky `Organismus.md` @ `faaac03`: 802–851, 853, 1265–1290, 1292, 1456–1464, 1511–1524, 1549–1554, 1559–1560, 1569, 1574, 2545–2826. Vlastnictví polí (`Owner`: Species / Genetics / Instance) je v tabulkách u každého pole.

### Psychologie — datový model

Stav: **kostra**. Katalog: [katalog níže](../Spolecne.md#katalog-parametrů) — Personality, Emotional System, Mood System.

Vrstvy se nesmí slít: Personality (dlouhodobá) ≠ Emotion (událost) ≠ Mood (hodiny) ≠ Mental health (dny–týdny).

### Objekty

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `PersonalityGenes` | Genetics | `Innate` skóre rysů 0–100 (`RysyPovahy`) |
| `PersonalityState` | Instance | `Acquired` + **computed** `Effective = clamp(Innate + Acquired)` |
| `TemperamentLabel` | Species / Instance | `Povaha` — hrubý štítek (klidná, plašší, agresivní…); u zvěře často stačí |
| `TraitFlags` | Instance / Species | `Vlastnosti` — pojmenované znaky se znaménkem (`pile`, `bojacnost`…) z `TraitFlagCatalog` |
| `Aptitudes` | Genetics / Species | `Vlohy` — sklon k činnostem/atributům (u zvěře typicky jen druh) |
| `Courage` | Instance | `Statecnost` 0–100 — snášení strachu / hrozby |
| `DexterityDerived` | Instance | `Zrucnost` — **návrh:** computed z Obratnosti; u zvěře často nepoužito |
| `EmotionalState` | Instance | `Type` nebo `CatalogId`, `Intensity` 0–100, `Duration`, `Trigger`, `SourceEntityId?` |
| `MoodState` | Instance | `Happiness` (`Stesti`, −100…100 nebo 0–100 — **sjednotit**), `Stress` (`Stres`, u zvěře i strach) |
| `MoodFactorInstance` | Instance | `FactorId`, `Value` −100…100, `Weight`, `Sensitivity`, `Duration`, `Trend` |
| `OptionalAffects` | Instance | `Frustrace`, `Stud` — volitelné 0–100; u zvěře default vypnuto |
| `MentalHealthState` | Instance | slot (chronický stres, odolnost) — pole doplnit |
| `Conviction` | Instance | −100…+100; pásmo **computed** (`ConvictionBand`); zvěř default 0 |

`MoodType` je **computed** štítek z prahů, ne volba hráče a ne uložený enum jako zdroj pravdy.

`M_target = Σ(F·W·S) / Σ(W·S)`. Dynamika: exponenciální přiblížení (katalog).

Mapování Spolecne `ZivaBytost`: `Hlad`/`Zizen` → Fyziologie; `Unava` → computed; `Stres`/`Stesti` → Mood; `Povaha`/`RysyPovahy`/`Vlastnosti`/`Vlohy`/`Statecnost`/`Zrucnost` → tato sekce.

### Enum vs katalog

| | |
| --- | --- |
| Enum | `EmotionCategory` — 8 kategorií (Joy, Sadness, Fear, Anger, Surprise, Disgust, Affection, Calmness) |
| Enum | `ConvictionBand` — 5 pásem přesvědčení (viz Číselníky) |
| Katalog | `EmotionCatalog`, `PersonalityTraitCatalog` (= `RysyPovahy`), `TraitFlagCatalog` (= `Vlastnosti`), `MoodFactorCatalog`, `AptitudeCatalog` |
| Computed enum | `MoodType` |

Osobnostní skóre nejsou enum (Sociability 0–100 je číslo; název rysu je katalog).

### Doplnit

- Vzorec `Effective`
- Které emoce / stavy má který druh (`—` = nepoužívat)
- MoodFactor definice jako data
- Škála `Stesti`: 0–100 (ZivaBytost) vs Happiness −100…100 (Mood) — **sjednotit**
- Zda zvěř vždy zapojuje `Conviction`
- Vazba `EventReactionProfile` → `MoodFactorCatalog` → Mood — [Události](../M04_vnimani/M04_vnimani.md#události-a-reakce). Nové emoce a rysy se tím nepřidávají.

#### `EventReactionProfile`

Druh má výchozí reakci; jedinec ji mění osobností, pamětí, potřebami a sociálním kontextem.

`PredatorDetected` → vnímání → appraisal (nebezpečí, osobnost, zkušenost, smečka/stádo, hlad) → strach, mood faktor hrozby, vzpomínka místa, `SharedAlarm`, motivace útěk. Dva jeleni smí reagovat jinak (útěk, varování, držení u mláděte, odklad u známého vlka).

`EventReactionProfile` → existující `MoodFactorCatalog` → Mood. Nové emoce se nepřidávají.

Nálada **nenařizuje** útěk. Mění ochotu riskovat, komunikovat a hledat bezpečí. Útěk je `Action`.

Následky jedné události jsou pravidla do oblastí, ne kód uvnitř události: psychologie, sociální skóre, paměť (a tím preference), potřeby, pravděpodobnost akce.

#### Příklady (ne uzavřený seznam)

| Událost | Emoce | Nálada | Možné chování |
| --- | --- | --- | --- |
| Oblíbená potrava | radost | kladná | příjem |
| Nevhodná potrava | znechucení | záporná | odmítnutí |
| Narušení spánku | vztek / strach | záporná | přesun |
| Bezpečný úkryt | klid | kladná | odpočinek |
| Důvěryhodný jedinec | radost | kladná | přiblížení |
| Útok predátora | strach | záporná | útěk |
| Ztráta člena | smutek | dlouhodobě záporná | hledání, izolace |
| Pomoc hráče | náklonnost | kladná | další kontakt |
| Opakované ohrožení | strach | dlouhodobě záporná | vyhýbání místu nebo osobě |

#### EmotionCategory

Osm kategorií (enum): `Joy`, `Sadness`, `Fear`, `Anger`, `Surprise`, `Disgust`, `Affection`, `Calmness`.

#### MoodType

Jen **dopočítaný** štítek: `Neutral`, `Happy`, `Excited`, `Calm`, `Tense`, `Stressed`, `Sad`, `Depressed`, `Apathetic`.
Neukládá se jako volba.

#### ConvictionBand

Pásma z `Conviction` (−100…+100), hranice Spolecne Tvor (t1216):

| Enum | Rozsah |
| --- | --- |
| `LawfulEvil` (`zakonne_zly`) | −100 … −61 |
| `ChaoticEvil` (`zmatene_zly`) | −60 … −21 |
| `Neutral` (`neutralni`) | −20 … +20 |
| `ChaoticGood` (`zmatene_dobry`) | +21 … +60 |
| `LawfulGood` (`zakonne_dobry`) | +61 … +100 |

U zvěře výchozí Conviction **0**.

### Katalogy (ne enumy) (výřez pro tento modul)

Nové položky se přidávají v datech.

| Katalog | Příklady | Poznámka |
| --- | --- | --- |
| `EmotionCatalog` | Grief, Jealousy, Curiosity, Frustration | mimo 8 kategorií enumu; kategorie může být `EmotionCategory` |
| `PersonalityTraitCatalog` | Sociability, Aggression, Curiosity, Patience | hodnota 0–100 |
| `MoodFactorCatalog` | Physiological, Occupational, Social, … | faktory nálady; plní je `EventReactionProfile` |
| `TraitFlagCatalog` | `pile`, `klid`, `lenost`, `bojacnost`, `tvrdohlavost` | ZivaBytost `Vlastnosti` |

#### Personality System (Systém osobnosti)

Samostatný systém v `Psychology`: jak organismus reaguje, rozhoduje se, navazuje vztahy a chová se.
Společný pro lidi i zvířata; druh přidává specifické vlastnosti / váhy.  
**Atributy** (Síla, Inteligence…) ≠ **Personality** (Charakter) — atribut Inteligence je herní stat; Personality.Intelligence je sklon (vnímavost, učenlivost…).

Sběr: `Spolecne/ZivaBytost_PARAMETRY.md` (`Povaha`, `RysyPovahy`, `Vlastnosti`, `Statecnost`…).

##### Osm základních kategorií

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

##### Společný model skóre (0–100)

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

##### Rozšíření — člověk

| Kategorie | Rysy |
| --- | --- |
| Sociální | empatický, altruistický, sobecký, manipulativní |
| Morální | čestný, spravedlivý, loajální, bezohledný |
| Pracovní | pečlivý, líný, pracovitý, zodpovědný |
| Kognitivní | kreativní, analytický, zvídavý, impulzivní |
| Emoční | optimistický, pesimistický, trpělivý, náladový |
| Vůle | vytrvalý, disciplinovaný, nerozhodný, cílevědomý |
| Společenské | vůdčí, podřízený, soutěživý, spolupracující |

##### Rozšíření — zvířata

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

##### Vrozené vs. získané

Osobnost není úplně statická.

**Innate (vrozené):** genetický temperament, přirozená plachost, instinkty, přirozená agresivita / aktivita.  
**Acquired (získané):** odvaha ze zkušenosti, nedůvěra po traumatu, vyšší společenskost, návyky, tolerance k jiným — vliv prostředí, výchovy, vztahů, Memory/Learning.

U každého skóre lze později držet `Innate` + `Acquired` → **dopočítané** `Effective = clamp(Innate + Acquired)` (přesný vzorec doplnit).

#### Emotional System

Součást `Psychology` (ne Social). Propojuje potřeby, osobnost, vztahy, paměť a rozhodování — stejná situace, jiná reakce dvou entit.

##### Emotion ≠ Mood ≠ Mental Health ≠ Personality

| | Emotion | Mood | Mental Health | Personality |
| --- | --- | --- | --- | --- |
| Co | reakce na událost | střednědobý psychický stav | dlouhodobá psychická kondice | charakterové nastavení |
| Příklad | strach z vlka | napjatá nálada po hádce | chronický stres | přirozeně plachý |
| Tempo | Immediate | Short-term (hodiny) | Long-term (dny–týdny) | velmi dlouhodobé |

Detail nálady → [Mood System](#mood-system).  
Veselý člověk může být teď naštvaný; plachý jelen po zkušenosti odvážnější.

##### Osm kategorií (herní klasifikace)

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

##### Profil druhu (které emoce simulovat)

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

##### Parametry EmotionalState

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

##### Příklady triggerů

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

##### Tok mezi systémy

```
Perception → Memory + Personality
         → Emotional System (Intensity / Duration)
         → Motivation + DecisionMaking
         → Behavior
         → nové události / Memory
```

Physiology (hlad, energie…) a Social (Needs, Relationships) vstupují do Motivation / DecisionMaking spolu s emocemi.

##### Později

Emocionální konflikty, přechody mezi emocemi, silnější vliv Personality na decay/amplifikaci.

#### Mood System

Samostatná vrstva `Psychology.Mood`. **Není seznam nálad** — je to dynamické vyhodnocení životních podmínek (**Mood Factors**).  
Nálada = výsledek součtu mnoha faktorů (krátké/dlouhé, zesilující/protichůdné). Štítky (Happy, Tense…) jsou jen **dopočítané** z výsledku.

##### Tři úrovně (bez kruhových závislostí)

| Vrstva | Co | Příklad |
| --- | --- | --- |
| **Input Factors** | objektivní podmínky | hlad, práce, počasí |
| **Mood** | výsledný psychický stav | spokojenost, podrážděnost |
| **Behavior Modifiers** | dopad na chování | ochota pracovat, komunikovat |

Špatná nálada může snížit pracovní motivaci — ale ta motivace **nesmí** znovu vstoupit jako nezávislý negativní Input Factor, pokud už je důsledkem Mood.

Zásada: **objektivní podmínka ≠ subjektivní hodnocení.** Déšť jednomu vadí, druhému ne — oddělit Value prostředí od Weight/Sensitivity jedince (MoodProfile).

##### Architektura Mood (datově řízené faktory)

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

##### Osm kategorií Mood Factors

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

##### Vlastnosti každého faktoru

| Pole | Význam |
| --- | --- |
| Value / Fᵢ | aktuální vliv (−100…+100), z podmínek |
| Weight / Wᵢ | důležitost pro organismus (profil) |
| Sensitivity / Sᵢ | citlivost jedince na faktor |
| Duration | jak dlouho působí |
| Trend | zlepšuje se / zhoršuje se |

Příklad: stejná těžká práce — A (pracovitost 90, citlivost na únavu 30, potřeba uznání 80) spokojený; B (40 / 85 / 35) vyčerpaný a frustrovaný.

##### Výpočet cílové nálady

Každý faktor → vliv Fᵢ ∈ [−100, +100]. Vážený průměr:

`M_target = Σ(Fᵢ · Wᵢ · Sᵢ) / Σ(Wᵢ · Sᵢ)`

Výsledek −100…+100. Faktory nemusí být lineární (mírná únava ≈ 0, extrémní únava silně negativní).

Ilustrace (stejné váhy): jídlo +80, práce +65, únava −45, počasí +35, přátelé +75, nízký status −40 → orientačně **M_target ≈ +38**.

##### MoodState a štítky

MoodState drží aktuální hodnoty (blíží se k targetu), ne pevný výčet nálad jako primární model.  
Volitelné dimenze / agregáty: Happiness (−100…100), Stress, Confidence, Motivation*, SocialSatisfaction, MentalStability (0–100).  
`CurrentMood` / MoodType = **dopočítané** z prahů (Neutral, Happy, Excited, Calm, Tense, Stressed, Sad, Depressed, Apathetic…) — pro UI a Behavior Modifiers.

\*Motivation zde = složka MoodState; Motivation AI systém je jiná vrstva (nesměšovat Input Factor ↔ důsledek).

##### Dynamika v čase

1. **Immediate** — Emotion  
2. **Short-term** — Mood (hodiny)  
3. **Long-term** — Mental Health (dny–týdny)

`M_{t+Δt} = M_t + (M_target − M_t) · (1 − e^{−k·Δt})`  
`k` moduluje Personality / MentalStability.

##### MoodEffects → Behavior

| Štítek (dopočítaný) | Dopad (návrh) |
| --- | --- |
| Happy | více komunikace / spolupráce |
| Excited | vyšší aktivita, zvědavost |
| Calm | stabilnější rozhodování |
| Tense | vyšší ostražitost |
| Stressed | horší rozhodování pod tlakem |
| Sad / Depressed / Apathetic | méně sociálna / motivace / iniciativy |

Filtr: Personality + druh (stres u zvěře → útěk/obrana).

##### Mental Health (slot)

Chronický stres, dlouhodobá úzkost, vyčerpání, odolnost, dlouhodobá pohoda.  
**Personality → Emotions → Mood → Mental Health** (vzájemné vlivy).

Sběr: `Stres`, `Stesti` z `ZivaBytost_PARAMETRY.md` → Mood / Mental Health (ne duplicitně ve Fyziologii).
