# M11 Boj a zranitelnost — `boj`

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`).

## Účel

Útok, obrana, iniciativa, zranění, zranitelnost.

## Definice (druh) — `boj.definice`

přirozená zbraň, `VulnerabilityCodes`, `CombatInclination`.

## Genetika (individuální korekce) — `boj.genetika`

Zatím prázdný slot (vzorec dědičnosti je odložen). Navržená korekce, čeká na potvrzení: korekce útoku / obrany.

## Instance (herní data jedince) — `boj.instance`

aktuální výbava (zbraň), stav souboje.

## Rozhraní

Princip (odsouhlaseno 2026-12-05, Jan, t1303u; viz [Organismus.md](../Organismus.md)): modul má v C# vlastní rozhraní pro definici, genetiku, instanci a výpočet výsledných hodnot. Ostatní systémy s modulem pracují jen přes něj a přes fasádu entity, nikdy přímo s jeho daty.

Co modul nabízí ostatním (jen popis, bez kódu; **návrh, čeká na potvrzení**): bojové hodnoty (útok, obrana, iniciativa), přirozená zbraň, zranitelnost; vyhodnocení souboje.

## Závislosti

M2 (atributy, části), M12 (životy). **První:** ne (lov zatím smrt / útěk). Pravidlo povinných / volitelných závislostí: [Organismus.md](../Organismus.md#závislosti-modulů) (t1317u). Příklad (odsouhlaseno): psychika je pro `boj` volitelná — bez ní boj nemá strach / útěk z morálky.

## Odsouhlasená rozhodnutí

Z `Moduly_navrh.md`:

- **Odsouhlaseno 2026-12-05 (Jan, t1293u):** boj v kolech (~1–2 s herního času), která běží sama v reálném čase (iniciativa, útok, obrana, zranění podle logiky DrD); zvěř bojuje stejnými pravidly (lov = boj, laň se může bránit / utéct, hranice útěku); mimo dohled hráče zjednodušené statistické vyhodnocení; tahový režim s pauzou později jako volba hráče se stejnými pravidly; první entity: lov zatím dostižení = smrt, kola boje v samostatném kroku simulace.

Z `TODODodo.md` (odškrtnuté položky):

- [x] `MovementConfig` + `CombatSnapshot` + `VitalityLevel` 1:1 (ze Spolecne Tvor) — pole navržena
- [x] Vzorec útočného čísla, útočnosti, obrany a zranění (tahový boj)
- [x] Útok, obrana i iniciativa: základ + hod **k6**, vyšší iniciativa začíná nebo volí akci
- [x] Shoda iniciativy: vyšší Obratnost, pak vyšší Síla

Z `Principy_ze_simulace.md` (ověřeno v simulaci, schváleno):


Z tabulky „Kde je Organismus širší“ (stav jádra simulace):

| Oblast v Organismu | Stav v jádru |
|---|---|
| Tahový boj (`CombatSnapshot`, hod k6) | Při dostižení jen smrt / útěk; podrobný boj je samostatný blok až později |

## Návrhy čekající na potvrzení

**Návrh, čeká na potvrzení:**

- Doporučení (návrh): u zvěře zatím jednoduchý výsledek lovu (dostižení = smrt nebo útěk), dokud nebude samostatný blok souboje.  _(k položce: Postupné zapojení boje do simulace)_

## Chybějící parametry

**Návrh, čeká na potvrzení.** Parametry, které skutečný organismus potřebuje a které nejsou ani v Organismu, ani ve `Spolecne` (inspirace: biologie, etologie, DrD, RimWorld, Dwarf Fortress, Crusader Kings; názvy pracovní).

- `AttackSpeed` / `Recovery` (doba mezi útoky) — nový; k6 po kolech nezná rychlost zbraně a těla.
- `ArmorCoverageByPart` (pancíř po částech těla) a `HitLocationWeights` — nový; zásah do hlavy × končetiny, vazba na `AnatomyPart`.
- `DamageTypes` skutečné (řezné, bodné, tupé, kousnutí) a `DamageResistance` — nový; Organismus má kódy A–P bez fyzikálního modelu.
- `Reach` / `Range` (dosah zbraně, kopí) — nový; vzdálenost boje.
- `FearOfInjury` / `FleeThresholdHp` (kdy zvíře uteče) — nový; hranice útěku v boji.
- `Stealth` / `Ambush` bonus — nový; útok ze zálohy, plížení.
- `ThreatDisplay` (výhružné chování před bojem) — nový; zvířata často blufují místo boje.

## Otevřené otázky

- základ iniciativy; tabulka zbraní; postupné zapojení boje do simulace. (Cílový bojový systém je odsouhlasený — t1293u, viz „Odsouhlasená rozhodnutí“.)
- [x] Cílový bojový systém — **odsouhlaseno 2026-12-05 (Jan, t1293u):** boj v kolech (~1–2 s herního času), která běží sama v reálném čase (iniciativa, útok, obrana, zranění podle logiky DrD); zvěř bojuje stejnými pravidly (lov = boj, laň se může bránit / utéct, hranice útěku); mimo dohled hráče zjednodušené statistické vyhodnocení; tahový režim s pauzou později jako volba hráče se stejnými pravidly. Viz „Odsouhlasená rozhodnutí“ výše.
- [ ] Postupné zapojení boje do simulace (kdy režim začíná, jak se kola zapojí do jádra): (doplněno Willage-ideas)
- [ ] Tabulka zbraní (útočné číslo, útočnost, obranné číslo) — dodá se zvlášť; zvíře použije stejná pole u tesáků / drápů / kopyt
- [ ] Z čeho je základ `Initiative` před hodem k6
- [ ] Čísla pohyblivosti / vytrvalosti; preset zranitelnosti „zvíře“
- [ ] Násobiče zranitelnosti pro stupně 33–40; násobič útoku vs bonus atributu nesplést

## Podrobný model (přesunuto z Organismu.md)

Původní řádky `Organismus.md` @ `faaac03`: 293–296, 305, 308, 341–396, 501–502, 504, 508–509, 1482–1485, 2185–2250. Vlastnictví polí (`Owner`: Species / Genetics / Instance) je v tabulkách u každého pole.

### Objekty a vlastnictví (výřez pro tento modul)

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `VulnerabilityProfile` | Species | seznam kódů A–P + násobič |
| `CombatSnapshot` | Species / Instance | modul `boj` (volitelný) — útok, obrana, zranitelnost |

#### CombatSnapshot (modul `boj`, volitelný)

Tahový boj. Pět čísel souboje: **útočné číslo**, **útočnost**, **obranné číslo**, **iniciativa**, **kvalita zbroje**. Životy dál z `VitalityLevel`. Zranitelnost A–P je násobič typu útoku, ne tato čísla.

Humanoid má **zbraň** (tabulku dodá Zbraně). Zvíře má místo zbraně **přirozenou zbraň** se stejnými poli: tesáky, drápy, kopyta, …

##### Zbraň nebo přirozená zbraň (uložené)

| Id | Význam |
| --- | --- |
| `WeaponAttackNumber` | útočné číslo zbraně |
| `WeaponOffense` | útočnost zbraně |
| `WeaponDefenseNumber` | obranné číslo zbraně |
| `NaturalWeaponPartId` | u zvířete část těla (`tesaky`, `drapy`, `kopyta`) |

##### Čísla bojovníka (dopočítané)

Bonus `B(stupeň)` je [tabulka postihů a bonusů](../M02_telo_atributy/M02_telo_atributy.md#tabulka-postihů-a-bonusů-bonus-z-hodnoty).

| Id | Vzorec |
| --- | --- |
| `AttackNumber` | `WeaponAttackNumber + B(ceil((Síla + Obratnost) / 2))` |
| `Offense` | `WeaponOffense + B(Síla)` |
| `DefenseNumber` | `B(Obratnost) + WeaponDefenseNumber` |
| `Initiative` | základ pořadí; z čeho se skládá **doplnit**. Do porovnání vstupuje až s hodem |
| `ArmorQuality` | kvalita zbroje; bez zbroje **0**. Odečítá se od zranění, není bonus atributu |

`ceil` = zaokrouhlení **nahoru**. Průměr síly a obratnosti se do útočného čísla nepřičítá sám: nejdřív se z něj vezme bonus z tabulky a přičte se ten.

##### Hod k6

Útok, obrana i iniciativa se v kole porovnávají až po hodu šestistěnnou kostkou. Čísla výše jsou základ hodu.

| Hod | Vzorec |
| --- | --- |
| `AttackRoll` | `AttackNumber + k6` |
| `DefenseRoll` | `DefenseNumber + k6` |
| `InitiativeRoll` | `Initiative + k6` |

Vyšší `InitiativeRoll` začíná, nebo si vybírá svou akci. Soupeři se porovnají navzájem. Při shodě rozhoduje vyšší **Obratnost**, a když je i ta stejná, vyšší **Síla**.

##### Zásah

Porovnává se hod, ne holé číslo.

- `AttackRoll` ≤ `DefenseRoll` → úspěšná obrana.
- `AttackRoll` > `DefenseRoll` → potenciální zranění  
  `AttackRoll − DefenseRoll + Offense − 2 × ArmorQuality`.
- Výsledek **> 0** je zranění o tuto hodnotu. Jinak jde stále o úspěšnou obranu.

| Id | Owner | Storage | Description |
| --- | --- | --- | --- |
| `VulnerabilityCodes` | Species | stored | seznam A–P (+ Plus příznaky); preset „zvíře“ = bez A |
| `CombatInclination` | Species | stored | bojovnost / sklon k boji (≠ Personality.Aggression, ale souvisí) |
| `HitPoints` | Instance | stored / max computed | životy z `VitalityLevel` × (1–6) + Odolnost |

### Doplnit (výřez pro tento modul)

- Laň / jelen: bojová reprezentace chybí (není druhý bestiářový řádek)

- Preset zranitelnosti „zvíře“ rozepsat na A–P
- Násobiče zranitelnosti nad 32

#### VulnerabilityCode

`A` … `P` (význam v katalogu, sekce Zranitelnost). `CPlus`, `DPlus`, `HPlus`, `PPlus` jako příznak na položce, ne další písmeno.

#### Zranitelnost

Definuje, **jakými typy útoku** lze entitě (zejm. nestvůře) ubírat životy / škodit. Váže se na druhy poranění a zbraně/kouzla.  
Sběr: DD Bestiář; v Resources zatím `Nestvury.Odolnost` → Zbraně (nahradit / rozšířit tímto modelem).

##### Princip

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

##### Katalog typů útoku (kódy)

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

##### Datový model (návrh)

```
ZranitelnostPolozka { Kod: A…P, Nasobic: float? }  // null ⇒ 1.0
Zranitelnost: seznam ZranitelnostPolozka

Utok { TypKodu, PoskozeniZaklad, … }
Efekt = ceil(PoskozeniZaklad * Nasobic)  pokud Kod ∈ Zranitelnost; jinak 0
```

Zbraně / kouzla / lektvary v datech nesou `TypKodu` (+ případně požadavek C+/D+/H+/P+).  
Humanoidi defaultně zranitelní širokou sadou (typicky A–B + relevantní magie) — **doplnit výchozí profil**.

##### Vazby

- → Životy (odečet HP)
- → Zbraně, Výrobky/lektvary, magie (zdroj TypKodu)
- → Nestvůry / Živočichové (profil druhu)
- → Conflict / Behavior (combat = Confrontation s Physical + magie)
- → Health / Pain (později typy poranění jemněji než jen HP)
