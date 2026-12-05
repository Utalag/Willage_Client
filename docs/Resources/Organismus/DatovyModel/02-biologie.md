# 2. Biologie

Stav: **kostra** (tělo, atributy, HP). Fyziologie potravy/času: [02-fyziologie.md](02-fyziologie.md) — **návrh polí**.  
Katalog: [sumData.md](../sumData.md) — Atributy, Fyziologie, Životy, Mana, Zranitelnost.

## Objekty a vlastnictví

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `BodyMetrics` | Species (+ Instance přepis) | velikostní třída, výška, délka, hmotnost |
| `AttributeBaseline` | Species | výchozí hodnota atributů druhu (rozsah zvířat **doplnit**) |
| `AttributeGenes` | Genetics | vrozený potenciál (`Innate`) |
| `AttributeState` | Instance | aktuální hodnota; `Bonus` = **computed** z tabulky postihů |
| `AnimalTimeState` | Instance | viz [02-fyziologie](02-fyziologie.md) |
| `PhysiologyState` | Instance | Hunger / Thirst / Digestion / Energy / Nutrition / Sleep — detail v [02-fyziologie](02-fyziologie.md) |
| `PhysiologyProfile` | Species | BaseDefaults × SpeciesModifiers |
| `HealthState` | Instance | životy, zranění (katalog), později nemoci |
| `VulnerabilityProfile` | Species | seznam kódů A–P + násobič |
| `AnatomyPart` | Species | odkaz do `AnatomyCatalog` (strom částí, ne loot tabulka) |

`Unava` = **computed** z `MaxEnergie − Energie` (nesoulad s uloženou únavou v `ZivaBytost` → TODODodo).

## BodyMetrics — rozměry a hmotnost

Jednotky: **metr** a **kg**. Přepočet z DD: **1 sáh = 1 m**, **1 coul = 1 cm**.

`SizeClass` = obecné označení výšky / velikostní třídy (enum). Není náhradou za přesná čísla.

### Species (výchozí / rozsah dospělce)

| Id | Name | DataType | Owner | Storage | Unit | Description |
| --- | --- | --- | --- | --- | --- | --- |
| `SizeClass` | Třída velikosti | Enum | Species | stored | `SizeClass` | A0…E; viz [Ciselniky](Ciselniky.md) |
| `HeightM` | Výška | Float | Species | stored | m | Typicky kohoutek / výška v kohoutku; u ptáků upřesnit |
| `LengthM` | Délka těla | Float | Species | stored | m | Bez ocasu, pokud zdroj říká jinak — poznamenat |
| `MassKgMin` / `MassKgMax` | Hmotnost | Float | Species | stored | kg | Rozsah dospělce, případně podle pohlaví |
| `HeightMMin` / `HeightMMax` | Výška (rozsah) | Float? | Species | stored | m | Volitelné, pokud druh silně kolísá |
| `CarryCapacityKg` | Nosnost | Float? | Species | stored | kg | U jezdeckých / tažných; vztah k Síle **doplnit** |

Mapování Resources: `HmotnostKg`, `VyskaKohoutkuM`, `DelkaTelaM`.

### Instance (jedinec)

| Id | DataType | Storage | Description |
| --- | --- | --- | --- |
| `HeightM` | Float | stored | aktuální výška; default z druhu ± genetika / věk |
| `LengthM` | Float | stored | aktuální délka |
| `MassKg` | Float | stored | aktuální hmotnost (mění se výživou, věkem) |
| `SizeClass` | Enum | computed nebo stored | obvykle z druhu; výjimečný jedinec může přepsat |

`SizeClass` by měl odpovídat největšímu relevantnímu rozměru jedince vůči horní mezi třídy. Automatický výpočet z `HeightM`/`LengthM` — **doplnit pravidlo**.

## Čísla (uložená vs dopočet)

| Parametr | Typ | Rozsah | Storage |
| --- | --- | --- | --- |
| Atribut hodnota | Integer | zvíře: doplnit; škála 1 = dítě, 21 = Herkules | stored |
| Atribut bonus | Integer | tabulka v sumData | computed |
| Hlad, Žízeň, Spánek | Float | 0–100, vyšší = deficit | stored |
| Hydration, Výživa, Energie | Float | 0–100 / strop MaxEnergie; vyšší = lepší | stored |
| Digestion Remaining* | Float | kJ / jednotky / ml | stored |
| `MaxEnergie` | Float | `50 + Vyziva * 0.5` | computed |
| Životy / úroveň | Integer | **1–6** za úroveň; součet za úrovně | stored (přírůstek); max computed |
| Mana | Float | tabulka později (u zvířat často 0) | stored |
| Výška / délka | Float | m | stored |
| Hmotnost | Float | kg | stored |

Vzorce: [02-fyziologie.md](02-fyziologie.md) + sumData. Spánek stále bez `r, k`.

## Enum vs katalog

| | |
| --- | --- |
| Enum | `VulnerabilityCode` A–P, `SizeClass` A0–E, `HungerLevel`, `ThirstLevel`, `DigestionStatus` (štítek) |
| Katalog | `AnatomyCatalog`, `InjuryCatalog`, `DiseaseCatalog` |
| Číslo | atributy, fyziologie, životy, rozměry, hmotnost |

## Referenční bestiář (Dračí doupě): kůň

Laň (ani jiný jelenovitý) v tomto výpisu **nemá** bojovou reprezentaci. Jediný zvířecí vzor je **kůň**.
Řádek z bestiáře je **podmnožina** našeho modelu: neřeší potřeby, emoce, vztahy, metabolismus ani strom částí. Ta data u koně doplníme později, neodhadem z tohoto řádku.

| Pole DD | Hodnota | Kam v našem modelu |
| --- | --- | --- |
| Životaschopnost | 3 | úroveň / životní fond druhu — vztah k „1–6 životů za úroveň“ **není** uzavřený |
| Útočné číslo | (0 + 4) = 4, kopyta | přirozená zbraň, zranitelnost **B** (ne zápas A) |
| Obranné číslo | (−2 + 1) = 3 | bojová obrana; vzorec **doplnit** |
| Odolnost | 10 | atribut `odolnost` (pásmo 10–12 → bonus 0) |
| Velikost | C | `SizeClass.C` — do 3 m (větší než člověk, ≤ obr) |
| Bojovnost | 3 | sklon k boji; vedle Personality.Aggression, není totéž |
| Zranitelnost | zvíře | preset, ne výčet A–P. Zvíře typicky **nemá A** (zápas); kopyta padají pod **B** |
| Pohyblivost | 18/zvěř | pohyb; kategorie „zvěř“ |
| Vytrvalost | 14/zvěř | výdrž pohybu; není fyziologická Energie |
| Inteligence | 1 | atribut / kotva: 1 = spodní okraj škály (malé dítě / zvířecí). Není `SpeciesIntelligence` enum |
| Poklady | nic | kořist až přes Harvesting, ne „poklad“ |
| Zkušenost | 30 | odměna za překonání; mimo simulaci organismu |
| Ochočenost | 7 | číslo DD; náš `TamingDifficulty` je enum — převod **doplnit** |

Z textu bestiáře (orientace, ne herní vzorec Willage): jezdecký, tažný i závodní kůň; pomalejší tahoun mívá vyšší životaschopnost; divoký kůň (mustang) se ochočuje hůř. Nosnost v DD: do 70 jednotek zátěže, deset takových nákladů ≈ 300 mn, strop téměř 1200 mn. Do našeho modelu nosnost vstoupí až se sémantikou Síly / Velikosti, ne jako opsaný přepočet.

## Doplnit

- Strop atributů u zvířat; další kotvy kromě Síly (kůň: Odolnost 10, Inteligence 1)
- Laň / jelen: bojová reprezentace chybí (není druhý bestiářový řádek)
- Převod Životaschopnost 3 → životy 1–6 za úroveň
- Automatický výpočet `SizeClass` z výšky/délky; nosnost ↔ Síla
- Pohyblivost, Vytrvalost, Bojovnost, Ochočenost 7 → `TamingDifficulty`
- Preset zranitelnosti „zvíře“ rozepsat na A–P
- Násobiče zranitelnosti nad 32
- Termoregulace, dýchání, vylučování, bolest
- Mana u živočichů (default 0, pokud druh není magický)
