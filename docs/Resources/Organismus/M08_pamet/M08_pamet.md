# M08 Paměť — `pamet`

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`).

## Účel

Významné události a zkušenosti; posun jedinců mezi seznamy.

## Definice (druh) — `pamet.definice`

kapacita, rychlost zapomínání.

## Genetika (individuální korekce) — `pamet.genetika`

Zatím prázdný slot (vzorec dědičnosti je odložen). Navržená korekce, čeká na potvrzení: korekce kapacity.

## Instance (herní data jedince) — `pamet.instance`

záznamy (`MemoryRecord`), `LearnedResponse`, `AcquiredTraitDelta`.

## Rozhraní

Princip (odsouhlaseno 2026-12-05, Jan, t1303u; viz [Organismus.md](../Organismus.md)): modul má v C# vlastní rozhraní pro definici, genetiku, instanci a výpočet výsledných hodnot. Ostatní systémy s modulem pracují jen přes něj a přes fasádu entity, nikdy přímo s jeho daty.

Co modul nabízí ostatním (jen popis, bez kódu; **návrh, čeká na potvrzení**): zápis a dotaz na vzpomínky (místa, události, jedinci); kapacita a zapomínání.

## Závislosti

M4, M9, M10. **První:** ne.

## Odsouhlasená rozhodnutí

Z `Moduly_navrh.md`:

- **Odsouhlaseno 2026-12-05 (Jan, t1299u):** M8 — krátkodobá a dlouhodobá paměť, kapacita z druhu upravená inteligencí, silné zážitky (strach, zranění) mizí pomalu; jako první paměť míst (voda, potrava, nebezpečí, úkryt).

Z `Principy_ze_simulace.md` (ověřeno v simulaci, schváleno):


Z tabulky „Kde je Organismus širší“ (stav jádra simulace):

| Oblast v Organismu | Stav v jádru |
|---|---|
| Paměť, vztahy, nálada, emoce, osobnost, konflikty, reprodukce, genetika | Připravují se kroky `sim-pamet`, `sim-vsimavost`, `sim-stadovost`; zbytek později |

## Návrhy čekající na potvrzení

**Návrh, čeká na potvrzení:**

- Doporučení (návrh): kruhový buffer s pevnou kapacitou (návrh 8 záznamů na jedince).  _(k položce: Tvar úložiště paměti: kruhový buffer pevné kapacity vs volný seznam (doplněno Wi…)_

## Chybějící parametry

**Návrh, čeká na potvrzení.** Parametry, které skutečný organismus potřebuje a které nejsou ani v Organismu, ani ve `Spolecne` (inspirace: biologie, etologie, DrD, RimWorld, Dwarf Fortress, Crusader Kings; názvy pracovní).

- `Forgetting` rozdělené na krátkodobou a dlouhodobou paměť — nový; Organismus má jedinou kapacitu a decay.
- `SpatialMemory` (kde je voda, potrava, nebezpečí, úkryt) — nový; zvěř se vrací na místa, `HomeSite` je jen jedno.
- `IndividualRecognition` (poznám tě po čase) — nový; vztahy a hněv ke konkrétnímu jedinci.
- `TraumaMemory` (silné vzpomínky ze strachu mizí pomalu) — nový; Organismus má jen zmínku „trauma“.
- `LearningRate` / `Teachability` — nový; učení zvířat a NPC se liší (tvrdohlavost, inteligence).
- `SocialLearning` (učení od druhých, matka → mládě) — nový; přenos návyků ve stádě.

## Otevřené otázky

- kapacita, tvar úložiště; zda `LearnedResponse` v první verzi.
- [ ] Decay vzpomínek
- [ ] Kapacita
- [ ] Tvar úložiště paměti: kruhový buffer pevné kapacity vs volný seznam (doplněno Willage-ideas)
  Doporučení (návrh): kruhový buffer s pevnou kapacitou (návrh 8 záznamů na jedince).
- [ ] `MemoryKindCatalog` — nechat otevřený
- [ ] Učení dovedností hráče (učitel − 5) sem nepatří
- [ ] Posun whitelist/blacklist přes paměť a vztahy

## Podrobný model (přesunuto z Organismu.md)

Původní řádky `Organismus.md` @ `faaac03`: 968–1001, 1003, 1549–1554, 1570. Vlastnictví polí (`Owner`: Species / Genetics / Instance) je v tabulkách u každého pole.

### Memory a Learning — datový model

Stav: **kostra**. V katalogu je oblast označená jako zatím ne.

Sem **nepatří** učení dovedností postavy (strop učitel − 5, fond bodů). To je meta-progression hráče / NPC v Resources.

Sem patří paměť zvířete a rysy získané zkušeností.

### Objekty

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `MemoryRecord` | Instance | co, kdy, `SourceEntityId?`, vazba na emoci / konflikt, síla vzpomínky |
| `AcquiredTraitDelta` | Instance | změna osobnostního rysu (viz [Psychologie](../M10_psychika/M10_psychika.md#psychologie--datový-model) `Acquired`) |
| `LearnedResponse` | Instance | podnět → preferovaná aktivita (katalog), vzniklá opakováním |

`PersonalityGenes` zůstávají ve genetice. Paměť je jen instance.

### Enum vs katalog

| | |
| --- | --- |
| Katalog | typ vzpomínky lze přidat do `MemoryKindCatalog` (útok, potrava, spojenec) — zatím neuzavírat jako enum |
| Číslo | síla / stáří vzpomínky |

Řetězec z katalogu: plachost (Personality) → vzpomínka na vlka (Memory) → strach (Emotion) → útěk (Behavior).

### Doplnit

- Zapomínání (decay síly)
- Zda mládě dědí `LearnedResponse` (ne — default jen genetika)
- Kapacita paměti
- Posun jedince mezi whitelist / blacklist přes paměť a náklonnost (Spolecne Všímavost)

### Katalogy (ne enumy) (výřez pro tento modul)

Nové položky se přidávají v datech.

| Katalog | Příklady | Poznámka |
| --- | --- | --- |
| `MemoryKindCatalog` | Attack, Food, Ally | neuzavřeno |
