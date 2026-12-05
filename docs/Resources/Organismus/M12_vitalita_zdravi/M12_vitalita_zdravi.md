# M12 Úroveň, vitalita a zdraví — `uroven_vitalita`, `zdravi`

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`).

## Účel

Úroveň / životaschopnost, životy, zranění, věk a fáze života.

## Definice (druh) — `uroven_vitalita.definice`

`UrovenDruhu` (z M1), prahy `LifeStage`.

## Genetika (individuální korekce) — `uroven_vitalita.genetika`

Zatím prázdný slot (vzorec dědičnosti je odložen). Navržená korekce, čeká na potvrzení: odchylka odolnosti.

## Instance (herní data jedince) — `uroven_vitalita.instance`

aktuální životy, zranění, `LifeStage`, nemoci (slot).

## Rozhraní

Princip (odsouhlaseno 2026-12-05, Jan, t1303u; viz [Organismus.md](../Organismus.md)): modul má v C# vlastní rozhraní pro definici, genetiku, instanci a výpočet výsledných hodnot. Ostatní systémy s modulem pracují jen přes něj a přes fasádu entity, nikdy přímo s jeho daty.

Co modul nabízí ostatním (jen popis, bez kódu; **návrh, čeká na potvrzení**): zásoba a aktuální životy, fáze života, zranění a bolest, příčina smrti.

## Závislosti

M1, M2. **První:** slot (smrt = zrušení entity).

## Odsouhlasená rozhodnutí

Z `Moduly_navrh.md`:

- **Odsouhlaseno 2026-12-05 (Jan, t1288u):** dva moduly — `uroven_vitalita` (úroveň, zásoba životů, fáze života) a `zdravi` (zranění po částech, krvácení, bolest, nemoci, hojení, příčina smrti; jen u složitějších tvorů). Životy: základ z DrD (1–6 za úroveň) upravený odolností z genetiky; zvířata bez úrovně podle hmotnosti. První entity: zabití = smrt, `zdravi` jen slot.
- **Odsouhlaseno 2026-12-05 (Jan, t1298u):** žádný samostatný modul. Teplo a chlad = potřeba v M3 (stejný mechanismus jako hlad; druh má rozsah snesitelných teplot, srst / oděv ho posouvá). Bolest = součást `zdravi` v M12 (zranění → bolest → postihy jako u únavy). Hygiena = potřeba v M3 (lidé silná, zvířata slabá). První entity nepotřebují nic z toho; jako první přijde teplo a chlad spolu s počasím a ročními obdobími.

Z `TODODodo.md` (odškrtnuté položky):

- [x] `MovementConfig` + `CombatSnapshot` + `VitalityLevel` 1:1 (ze Spolecne Tvor) — pole navržena

## Návrhy čekající na potvrzení

Zatím žádné samostatné návrhy (viz „Chybějící parametry“ — také návrh, čeká na potvrzení).

## Chybějící parametry

**Návrh, čeká na potvrzení.** Parametry, které skutečný organismus potřebuje a které nejsou ani v Organismu, ani ve `Spolecne` (inspirace: biologie, etologie, DrD, RimWorld, Dwarf Fortress, Crusader Kings; názvy pracovní).

- `Pain` (úroveň bolesti), `PainTolerance` — nový; bolest je v Organismu jen název.
- `Bleeding` (krvácení), `BloodVolume` — nový; smrt vykrvácením, rány.
- `InjuryByPart` (zranění po částech těla) a `InfectionRisk` — nový; hojení, zmrzačení, bez toho „životy“ jsou jedno číslo.
- `ImmuneStrength` / `DiseaseResistance` a `DiseaseState` (nemoc s průběhem, inkubace) — nový; `DiseaseCatalog` je prázdný.
- `RegenerationRate` (hojení podle výživy, spánku, věku) — nový; vazba na `Nutrition` a spánek.
- `AgeEffects` (síla, výdrž, plodnost, smysly podle věku) — nový; stárnutí mění parametry ostatních modulů.
- `DeathCause` (hlad, žízeň, zranění, nemoc, stáří) — nový; záznam pro události a kořist.
- `Hygiene` / `Infection` (špína, rány) — nový; hygiena je v Moduly otevřená, v Organismu jen název.

## Otevřené otázky

- vzorec životů (1–6 za úroveň vs životaschopnost); `zdravi` samostatně, nebo uvnitř `uroven_vitalita`.
- [ ] Prahy `LifeStage` z `AgeDays` podle druhu
- [ ] Co určuje hod v pásmu životů **1–6** za úroveň (vs životaschopnost)
- [ ] `LifeCycle` řídí `LifeStage` a důsledky (tělo, potřeby, postavení)
- [ ] Zdraví, bolest, termo, dýchání, vylučování, smrt — jen sloty

## Podrobný model (přesunuto z Organismu.md)

Původní řádky `Organismus.md` @ `faaac03`: 248–251, 254, 293–296, 304, 311, 453–456, 463, 501–502, 505, 1387–1392, 1549–1554, 1565–1566, 2166–2177. Vlastnictví polí (`Owner`: Species / Genetics / Instance) je v tabulkách u každého pole.

### OrganismIdentity — jedinec (výřez pro tento modul)

| Id | Name | DataType | Owner | Storage | Unit / Allowed | Description |
| --- | --- | --- | --- | --- | --- | --- |
| `LifeStage` | Životní fáze | Enum | Instance | stored | `LifeStage` | Nebo computed z `AgeDays` |

### Objekty a vlastnictví (výřez pro tento modul)

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `HealthState` | Instance | životy, zranění (katalog), později nemoci |
| `VitalityLevel` | Species / Instance | `uroven_vitalita` — životaschopnost = úroveň **1 : 1** (Spolecne Tvor) |

### Čísla (uložená vs dopočet) (výřez pro tento modul)

| Parametr | Typ | Rozsah | Storage |
| --- | --- | --- | --- |
| Životy / úroveň | Integer | **1–6** za úroveň; součet za úrovně | stored (přírůstek); max computed |

### Doplnit (výřez pro tento modul)

- Převod Životaschopnost 3 → životy 1–6 za úroveň

#### LifeStage

`Embryo`, `Newborn`, `Juvenile`, `Adolescent`, `Adult`, `Senior`, `Dead`.

Prahy věku podle druhu doplnit. `Dead` je fáze záznamu, ne samostatný systém mrtvol.

### Katalogy (ne enumy) (výřez pro tento modul)

Nové položky se přidávají v datech.

| Katalog | Příklady | Poznámka |
| --- | --- | --- |
| `DiseaseCatalog` | jednotlivé nemoci | prázdné, dokud nebude Health |
| `InjuryCatalog` | Fracture, Wound, Burn, Bite | |

#### Životy

Základní životy (HP) z úrovně.

| Pravidlo | Hodnota |
| --- | --- |
| Přírůstek za úroveň | **1–6** životů (hod / tabulka / odolnost — **doplnit**, co přesně určuje číslo v pásmu) |
| Celkem (návrh) | součet přírůstků za úrovně 1…Uroven *(± bonusy z Odolnosti / magie — doplnit)* |

Aktuální / maximální životy; vazba na Zranitelnost (odečet po útoku).  
Nestvůry mohou mít jiný strop / více úrovní — stejné pásmo 1–6 za „úroveň“ druhu, dokud neurčíme jinak.
