# M02 Tělo, rozměry, atributy — `anatomie`, `atributy`

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`).

## Účel

Fyzická stavba (`anatomie`) a pět základů s bonusem (`atributy`).

## Definice (druh) — `anatomie.definice`

velikost, výška, délka, hmotnost, části těla, rozsah atributů.

## Genetika (individuální korekce) — `anatomie.genetika`

Zatím prázdný slot (vzorec dědičnosti je odložen). Navržená korekce, čeká na potvrzení: vrozený potenciál atributů (`AttributeGenes`), odchylka velikosti.

## Instance (herní data jedince) — `anatomie.instance`

aktuální výška / hmotnost, aktuální atributy, bonus (computed).

## Rozhraní

Princip (odsouhlaseno 2026-12-05, Jan, t1303u; viz [Organismus.md](../Organismus.md)): modul má v C# vlastní rozhraní pro definici, genetiku, instanci a výpočet výsledných hodnot. Ostatní systémy s modulem pracují jen přes něj a přes fasádu entity, nikdy přímo s jeho daty.

Co modul nabízí ostatním (jen popis, bez kódu; **návrh, čeká na potvrzení**): efektivní atributy a jejich bonus, rozměry a hmotnost, velikostní třída, části těla.

## Závislosti

M1. **První:** `anatomie` ano; `atributy` ano pro všechny (Jan, t1289u).

## Odsouhlasená rozhodnutí

Z `Moduly_navrh.md`:

- **Odsouhlaseno 2026-12-05 (Jan, t1289u):** **všechny organismy mají základní atributy** (síla, obratnost, odolnost, inteligence, …), tedy `atributy` jsou povinné pro každou entitu, nejen pro vesničana. **Minimum je 0** = téměř absence / pod rozlišovací hranicí; **stupni 0 odpovídá bonus −10** (příklad: zvěř má inteligenci 1, sliz 0). Odolnost zvířat se tedy neodvozuje z hmotnosti, je to přímo jejich atribut. **Upřesnění (Jan, t1290u–t1291u):** stupeň 0 je povolen **jen u inteligence** (tvorové bez mozku, např. sliz: inteligence 0, odolnost 8); ostatní atributy mají minimum 1. **Námět do budoucna (nerozhodnuto):** jemnější stupnice pro zvířata v nízkých hodnotách, např. 1A, 1B, …

- **Odsouhlaseno 2026-12-05 (Jan, t1319u):** `atributy` vlastní základní hodnoty atributů; jen tento modul je ukládá a mění. Postihy z únavy (M03) jen čte a dopočítá výslednou hodnotu, neukládá je.

Z `TODODodo.md` (odškrtnuté položky):

- [x] `SizeClass` A0–E + rozměry/hmotnost (`BodyMetrics`) — 1 sáh = 1 m, 1 coul = 1 cm
- [x] `AnatomyPart` pole z Casti — v Biologii

## Návrhy čekající na potvrzení

Zatím žádné samostatné návrhy (viz „Chybějící parametry“ — také návrh, čeká na potvrzení).

## Chybějící parametry

**Návrh, čeká na potvrzení.** Parametry, které skutečný organismus potřebuje a které nejsou ani v Organismu, ani ve `Spolecne` (inspirace: biologie, etologie, DrD, RimWorld, Dwarf Fortress, Crusader Kings; názvy pracovní).

- `BodyFatPct` / `EnergyReservesKJ` (tuková zásoba) — nový; přežití hladovění, zimní zásoby, `MassKg` je dnes jen údaj.
- `MuscleMassPct`, `SkeletonStrength` — nový; odvozují sílu, nosnost a zranitelnost kostí.
- `CarryCapacityKg` ↔ Síla a `LoadKg` (aktuální zátěž) — nový stav zátěže; dnes je nosnost jen hrubé číslo druhu.
- `GrowthCurve` (výška a hmotnost podle věku) — nový; mládě, dospělec, senior nejsou stejná tělesná velikost.
- `SexualDimorphism` (rozdíl samec / samice) — nový; velikost, parohy, hmotnost podle pohlaví.
- `Reach` / `StrideLength` / `JumpHeight` — nový; dosah, délka kroku a výskok pro boj, útěk a překážky.

## Otevřené otázky

- rozsah atributů zvířat; dopočet `SizeClass`; sémantika síla → nosnost.
- [ ] Rozsah atributů **zvířat** (humanoid 1–21, nestvůra 1–40 — zvíře chybí)
- [ ] Kotvy významu atributů kromě Síly (vzor DD **kůň**: Odolnost 10, Inteligence 1). Laň bojový řádek **nemá**
- [ ] Pravidlo dopočtu `SizeClass` z výšky/délky; nosnost ↔ Síla
- [ ] Sémantika atributů (síla → nosnost) — mimo tabulku bonusů

## Podrobný model (přesunuto z Organismu.md)

Původní řádky `Organismus.md` @ `faaac03`: 288–300, 306, 315–331, 423–458, 465–466, 501–503, 506, 1533–1554, 1564, 1831–1909. Vlastnictví polí (`Owner`: Species / Genetics / Instance) je v tabulkách u každého pole.

### Biologie

Stav: **kostra** (tělo, atributy, HP). Fyziologie potravy/času: [Fyziologie — datový model](../M03_potreby_vyziva/M03_potreby_vyziva.md#fyziologie--čas-hlad-žízeň-trávení) — **návrh polí**.  
Katalog: [katalog níže](../Spolecne.md#katalog-parametrů) — Atributy, Fyziologie, Životy, Mana, Zranitelnost.

### Objekty a vlastnictví (výřez pro tento modul)

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `BodyMetrics` | Species (+ Instance přepis) | velikostní třída, výška, délka, hmotnost |
| `AttributeBaseline` | Species | výchozí hodnota atributů druhu (rozsah zvířat **doplnit**) |
| `AttributeGenes` | Genetics | vrozený potenciál (`Innate`) |
| `AttributeState` | Instance | aktuální hodnota; `Bonus` = **computed** z tabulky postihů |
| `AnatomyPart` | Species | položka `Casti` — viz níže + `AnatomyCatalog` |

#### AnatomyPart — pole z `Casti_PARAMETRY`

| Id | DataType | Description |
| --- | --- | --- |
| `Id` | String | snake_case (`maso`, `kuze`, `kosti`, …) |
| `Nazev` | String | zobrazovaný název |
| `TypCasti` | String / katalog | hrubé třídění |
| `DovednostOdhaleni` | List | kdo část vidí jako samostatnou položku |
| `UrovenMin` | Integer | min. úroveň identifikace; 0 → neurčitý kus |
| `DovednostZiskani` | List | kdo umí oddělit / sklidit |
| `VytaznostPct` | Float? | podíl hmoty; křivka podle úrovně |
| `UcinneLatky` | List | zástupný |
| `Efekty` | List | jako Výživa (`leceni` / `otrava` / `posileni`) |
| `Jed*` | Object? | toxicita části |
| `Kvalita` | — | při získání: vzorec Spolecne Kvalita |
| `Vyziva` | Reference? | jedlá část → schéma `FoodNutrition` |

### BodyMetrics — rozměry a hmotnost

Jednotky: **metr** a **kg**. Přepočet z DD: **1 sáh = 1 m**, **1 coul = 1 cm**.

`SizeClass` = obecné označení výšky / velikostní třídy (enum). Není náhradou za přesná čísla.

#### Species (výchozí / rozsah dospělce)

| Id | Name | DataType | Owner | Storage | Unit | Description |
| --- | --- | --- | --- | --- | --- | --- |
| `SizeClass` | Třída velikosti | Enum | Species | stored | `SizeClass` | A0…E; viz [Číselníky](../Spolecne.md#číselníky) |
| `HeightM` | Výška | Float | Species | stored | m | Typicky kohoutek / výška v kohoutku; u ptáků upřesnit |
| `LengthM` | Délka těla | Float | Species | stored | m | Bez ocasu, pokud zdroj říká jinak — poznamenat |
| `MassKgMin` / `MassKgMax` | Hmotnost | Float | Species | stored | kg | Rozsah dospělce, případně podle pohlaví |
| `HeightMMin` / `HeightMMax` | Výška (rozsah) | Float? | Species | stored | m | Volitelné, pokud druh silně kolísá |
| `CarryCapacityKg` | Nosnost | Float? | Species | stored | kg | U jezdeckých / tažných; vztah k Síle **doplnit** |

Mapování Resources: `HmotnostKg`, `VyskaKohoutkuM`, `DelkaTelaM`.

#### Instance (jedinec)

| Id | DataType | Storage | Description |
| --- | --- | --- | --- |
| `HeightM` | Float | stored | aktuální výška; default z druhu ± genetika / věk |
| `LengthM` | Float | stored | aktuální délka |
| `MassKg` | Float | stored | aktuální hmotnost (mění se výživou, věkem) |
| `SizeClass` | Enum | computed nebo stored | obvykle z druhu; výjimečný jedinec může přepsat |

`SizeClass` by měl odpovídat největšímu relevantnímu rozměru jedince vůči horní mezi třídy. Automatický výpočet z `HeightM`/`LengthM` — **doplnit pravidlo**.

### Čísla (uložená vs dopočet) (výřez pro tento modul)

| Parametr | Typ | Rozsah | Storage |
| --- | --- | --- | --- |
| Atribut hodnota | Integer | zvíře: doplnit; škála 1 = dítě, 21 = Herkules | stored |
| Atribut bonus | Integer | tabulka v katalogu | computed |
| Výška / délka | Float | m | stored |
| Hmotnost | Float | kg | stored |

### Doplnit (výřez pro tento modul)

- Strop atributů u zvířat; další kotvy kromě Síly (kůň: Odolnost 10, Inteligence 1)

- Automatický výpočet `SizeClass` z výšky/délky; nosnost ↔ Síla

#### SizeClass (třída velikosti)

Přepočet DD: **1 sáh = 1 m**, **1 coul = 1 cm**.

| Enum | Popis | Horní mez třídy (přibližně) |
| --- | --- | --- |
| `A0` | drobní tvorové do velikosti obyčejné krysy | 25 cm (25 coulů) |
| `A` | menší nebo stejně velký jako trpaslík | 1,5 m (1,5 sáhu) |
| `B` | větší než trpaslík, menší nebo stejný jako člověk | 2 m |
| `C` | větší než člověk, menší nebo stejný jako obr | 3 m |
| `D` | větší než obr, menší než drak | 20 m |
| `E` | stejný jako drak nebo větší | bez horní meze |

`SizeClass` je **obecné označení**. Přesné rozměry (`HeightM`, `LengthM`, `MassKg`) jsou čísla v [Biologie](#biologie).  
Referenční kůň z bestiáře: **C**.

### Katalogy (ne enumy) (výřez pro tento modul)

Nové položky se přidávají v datech.

| Katalog | Příklady | Poznámka |
| --- | --- | --- |
| `AnatomyCatalog` | Head, Torso, Heart, Limbs | strom, ne pevný seznam v kódu |

#### Atributy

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

##### Rozsah hodnoty podle druhu entity

| Druh entity | Default rozsah **hodnoty** |
| --- | --- |
| Humanoid (postava, NPC, …) | **1–21** |
| Nestvůra | **1–40** |
| Zvíře | **doplnit** |

Stejná významová škála napříč druhy — nestvůra může přesáhnout lidský strop.

##### Orientace škály (Síla — referenční)

| Hodnota | Reprezentace |
| --- | --- |
| **1** | malé dítě |
| **21** | Herkules (humanoidní strop default) |
| **~30** | drak (orientačně) |
| 40 | horní default nestvůr |

Ostatní atributy: stejný numerický rozsah; kotvy významu **doplnit**.

##### Tabulka postihů a bonusů (Bonus z hodnoty)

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
