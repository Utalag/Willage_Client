# M14 Kořist — `korist`

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`).

## Účel

Co z tvora zbude po smrti (suroviny z částí těla, kvalita podle genetiky a stavu těla). Má ho každý organismus (Jan, t1296u–t1297u).

## Definice (druh) — `korist.definice`

`LootProfile` (druh).

## Genetika (individuální korekce) — `korist.genetika`

Zatím prázdný slot (vzorec dědičnosti je odložen). Navržená korekce, čeká na potvrzení: — (nebo kvalita kořisti).

## Instance (herní data jedince) — `korist.instance`

stav těla po smrti.

## Rozhraní

Princip (odsouhlaseno 2026-12-05, Jan, t1303u; viz [Organismus.md](../Organismus.md)): modul má v C# vlastní rozhraní pro definici, genetiku, instanci a výpočet výsledných hodnot. Ostatní systémy s modulem pracují jen přes něj a přes fasádu entity, nikdy přímo s jeho daty.

Co modul nabízí ostatním (jen popis, bez kódu; **návrh, čeká na potvrzení**): co po tvoru zbude: dostupné části těla, suroviny a jejich kvalita.

## Závislosti

M2, M3, M12. **První:** ne.

## Odsouhlasená rozhodnutí

Z `Moduly_navrh.md`:

- **Odsouhlaseno 2026-12-05 (Jan, t1296u–t1297u):** M14 se dělí na tři moduly:
  - **M14 `korist`** — co z tvora zbude po smrti (suroviny z částí těla, kvalita podle genetiky a stavu těla). Má každý organismus.

Z `TODODodo.md` (odškrtnuté položky):

- [x] `TamingProfile` / `LootProfile` (moduly `ochoceni` / `korist`) — pole navržena
- [x] Vazba Kvalita / Zdroje / šarže materiálu při získání části

Z `Principy_ze_simulace.md` (ověřeno v simulaci, schváleno):


Z tabulky „Kde je Organismus širší“ (stav jádra simulace):

| Oblast v Organismu | Stav v jádru |
|---|---|
| Kořist, mrtvola, `LootProfile`, vyčerpatelné zdroje | Smrt = zrušení entity; zdroje nevyčerpatelné |

## Návrhy čekající na potvrzení

Zatím žádné samostatné návrhy (viz „Chybějící parametry“ — také návrh, čeká na potvrzení).

## Chybějící parametry

**Návrh, čeká na potvrzení.** Parametry, které skutečný organismus potřebuje a které nejsou ani v Organismu, ani ve `Spolecne` (inspirace: biologie, etologie, DrD, RimWorld, Dwarf Fortress, Crusader Kings; názvy pracovní).

- `CarcassFreshness` / `SpoilageRate` těla — nový; kořist se kazí, pach láká další.
- `ButcheryYieldByCondition` (zdraví, tuk, věk) — nový; výtěžnost z instance, Harvesting má jen princip.

## Otevřené otázky

Žádné zapsané.

## Podrobný model (přesunuto z Organismu.md)

Původní řádky `Organismus.md` @ `faaac03`: 293–296, 310, 411–422, 1149–1166, 1168, 2827–2919. Vlastnictví polí (`Owner`: Species / Genetics / Instance) je v tabulkách u každého pole.

### Objekty a vlastnictví (výřez pro tento modul)

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `LootProfile` | Species | modul `korist` — co zbude po smrti / porážce |

#### LootProfile (modul `korist`)

Co po tvoru zbude — ne inventář postavy. Váže na `AnatomyPart` + postupy Spolecne Zdroje.

| Id | Owner | Description |
| --- | --- | --- |
| `PartIds` | Species | seznam `AnatomyPart.Id` dostupných z těla |
| `DefaultProcedureIds` | Species | postupy bourání / sběru (odkaz do Spolecne Zdroje, ne kopie) |
| `YieldMassFraction` | Species? | orientační využitelná hmota (řezník ~30 %…100 %) |

Výsledek postupu: **šarže** materiálu (`množství` + `Kvalita`) — viz [Kvalita při sklizni](#kvalita-při-získání-části).

#### Kvalita při získání části

Vzorec zůstává ve [Spolecne Kvalita](../../Spolecne/Kvalita_PARAMETRY.md) — sem jen vazba výsledku:

| Id | Kde | Význam |
| --- | --- | --- |
| `Kvalita` | šarže výstupu | aktuální kvalita instance |
| `KvalitaZaklad` | definice části / druhu | výchozí před vzorcem |
| `SkoreCinnosti` | jedna akce | volitelná minihra 0–100; bez ní default dovednost × nářadí |
| `KvalitaVysledek` | computed | `min(default + bonus(minihra), stropNastroje)` |

#### Zdroje / Materiály (hranice)

Organismus je **zdroj** postupů (bourání, sběr částí) dle [Zdroje_PARAMETRY](../../Spolecne/Zdroje_PARAMETRY.md).  
Výstup = **šarže** z [Materialy_PARAMETRY](../../Spolecne/Materialy_PARAMETRY.md): zatím `množství` + `Kvalita`.  
Postup = podmínky (dovednost, nářadí, místo) → výstupy; provádí modul `cinnosti`.  
[Pěstování](../../Spolecne/Pestovani_PARAMETRY.md) do modelu živočicha **nepatří**.

#### Harvesting & Butchery (Získávání a zpracování kořisti)

Součást `Resources & Crafting`. Platí obecně (zvíře, rostlina, strom, nerost, nestvůra, i rozebíraná výbava) — **Decomposition je obecný systém pravidel**, ne jen řeznictví.

Sběr: `Spolecne/Casti_PARAMETRY.md`, `Spolecne/Kvalita_PARAMETRY.md`, `Postava/Dovednosti_PARAMETRY.md`, `Naradi/_PARAMETRY.md`, taxony živočichů/rostlin.

##### Základní princip

| Role | Co dělá |
| --- | --- |
| Entita / druh | **Loot Profile** = potenciál materiálu (strom částí) |
| Instance | upraví množství/kvalitu (věk, pohlaví, zdraví, výživa, poškození, způsob smrti, stáří kořisti…) |
| Hráč | dovednost + nářadí (+ stanice) = co získá, jak hluboko rozloží, jak kvalitně zpracuje |

**Ne:** pevný loot table předmětů.  
**Ne:** tři různé enginy pro řezníka / koželuha / alchymistu — jeden systém, různé odbornosti.

##### Tři schopnosti (dovednostní osa)

| Schopnost | Význam |
| --- | --- |
| **Extraction** | co z entity dokáže získat |
| **Decomposition** | na jak jemné části umí surovinu rozložit |
| **Processing** | jak kvalitně dál zpracuje (výtěžnost, odpad, kvalita, vzácné komponenty) |

Dovednost **nevyrobí** materiál, který v entitě nebyl — jen zlepší využití, identifikaci a zachování kvality.

##### Hierarchie — Resource Decomposition Tree (příklad: jelen)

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

##### Loot Profile u druhu (ne pevný seznam itemů)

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

##### Zachování materiálu (ekonomika)

Ilustrace (herní, ne věda): stehno 12 kg → maso 7 + tuk 2 + kost 2 + ostatní 1.  
Součet podčástí ≤ výchozí množství. Rozebírání **nevytváří** hmotu navíc.

Dovednost ovlivní: využitelné %, odpad, zachování kvality, odhalení vzácných částí, rychlost — ne magické množení surovin.

##### Profese → dovednost (společný systém)

| Profese | Dovednost (sběr) | Co umožňuje |
| --- | --- | --- |
| Bez zkušeností | Basic Harvesting | základní části / `maso_neurcite` |
| Lovec | Hunting / Lov | lepší zachování kořisti, kvalitnější získání |
| Řezník | Butchery / Řeznictví | porce masa, identifikace |
| Koželuh | Tanning | kůže, useň |
| Kovář / materiál | Material Processing | kosti, rohy dle receptur |
| Alchymista | Alchemy / Alchymie | speciální biologické komponenty |

Požadavky činnosti: dovednost + nástroj (+ pracovní stanice). Kvalita: default z dovednost × nářadí; nástroj zastropuje (viz Kvalita).

##### Druh ≠ instance

Dva jeleni stejného druhu ≠ stejný výnos. Instance mění výsledek: věk/velikost, pohlaví, zdraví, výživa/kondice, poškození těla, způsob usmrcení, doba od získání, zkušenost hráče, nástroje.

##### Tři technické podsystémy

1. **Loot Definition** — co entita obsahuje (profil druhu + úpravy instance)  
2. **Harvesting** — co hráč dokáže získat (Extraction)  
3. **Processing** — další rozklad a zpracování (Decomposition + Processing)

##### Univerzální použití Decomposition

Stejná logika: rostliny (stonek → vlákna…), stromy (kmen → prkna…), nerosty (ruda → kovy…), nestvůry, výbava (zbroj → kov + kůže…).
