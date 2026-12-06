# M02 Tělo, rozměry, atributy — `anatomie`, `atributy`

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). Přepracováno do stejné struktury jako [M01](../M01_identita/M01_identita.md) dne 2026-12-06 (Willage-ideas, větev `organismus-m02-docs`). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`). Kód: identifikátory anglicky, popisy a XML dokumentace česky. Starý podrobný model je dole jako historický.

## Účel

Fyzická stavba (`anatomie`: rozměry, hmotnost, velikostní třída, později části těla) a základní atributy (`atributy`: hodnota a z ní dopočtený bonus). Čísla v tomto modulu čte pohyb, vnímání, boj, inventář i potřeby (šířka stupně únavy = Odolnost).

Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M02): atributů je **šest** (Síla, Obratnost, Odolnost, Inteligence, Charisma, Vzhled), zvířata mají jen čtyři (Síla, Obratnost, Odolnost, Inteligence).

## Povinnost modulů

- `atributy`: odsouhlaseno 2026-12-05 (Jan, t1289u): **všechny organismy mají základní atributy**, modul je tedy povinný pro každou entitu (text rozhodnutí viz „Odsouhlasená rozhodnutí“).
- `anatomie`: **návrh, čeká na potvrzení:** povinná pro tvory s tělem v prostoru (všechny první entity: laň, zajíc, vlk, vesničan; ve sloupci „První“ je v `Organismus.md` „ano / slot“). Entita bez těla (příklad: sliz) ji mít nemusí; moduly, které ji vyžadují (`pohyb`, `vnimani`, `korist`), by se pak neskládaly. Rozsah první verze je odsouhlasen (viz níže), povinnost `anatomie` zůstává návrh.

## Definice (druh) — `anatomie.definice`

**Návrh, čeká na potvrzení** (pracovní id z podrobného modelu; hodnoty a dva sloupce viz sekce [BodyMetrics](#bodymetrics-rozměry-a-hmotnost)):

| Pole | Význam | Pracovní id v kódu |
| --- | --- | --- |
| velikostní třída | `SizeClass` A0–E (číselník, odsouhlaseno v [`TODODodo.md`](../TODODodo.md)); **dopočtená z herních rozměrů, neukládá se ručně** (odsouhlaseno 2026-12-06) | `SizeClass` |
| výška | herní hodnota (reálná jen reference); kohoutek u čtyřnožců, výška postavy u humanoidů | `HeightM` |
| délka těla | herní hodnota (reálná jen reference); u čtyřnožců bez ocasu, **u humanoidů hloubka těla** | `LengthM` |
| hmotnost dospělce | **reálná** hmotnost, rozsah dospělce | `MassKgMin`, `MassKgMax` |
| výška (rozsah) | volitelné, pokud druh silně kolísá | `HeightMMin`, `HeightMMax` |

Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M02): **výška a délka jsou herní hodnoty**, reálné hodnoty jsou jen reference (druhý sloupec v BodyMetrics). **Hmotnost je reálná.** Šířka je jen v grafice (není pole M02). `LengthM` u humanoidů je hloubka těla. **První verze `anatomie` má jen rozměry a `SizeClass`**, bez částí těla (`AnatomyPart`, katalog `AnatomyCatalog`) a bez růstu (`GrowthCurve`); obojí zůstává v podrobném modelu dole na později. Nosnost v M02 není (počítá ji M17 ze Síly). Pracovní id polí zůstávají návrh. Rozsah atributů už není součástí `anatomie`: patří do `atributy.definice`.

## Genetika (individuální korekce) — `anatomie.genetika`

Zatím prázdný slot (vzorec dědičnosti je odložen). **Návrh, čeká na potvrzení:** odchylka velikosti a hmotnosti (`SizeDeviation`).

## Instance (herní data jedince) — `anatomie.instance`

**Návrh, čeká na potvrzení:**

| Pole | Význam | Pracovní id v kódu | Uložení |
| --- | --- | --- | --- |
| aktuální výška | default z druhu ± genetika / věk | `HeightM` | uložená |
| aktuální délka | default z druhu ± genetika / věk | `LengthM` | uložená |
| aktuální hmotnost | mění se výživou a věkem | `MassKg` | uložená |
| velikostní třída | dopočtená z herních rozměrů jedince | `SizeClass` | **dopočtená** (odsouhlaseno 2026-12-06) |

Reálný sloupec (reference) je jen na úrovni druhu; jedinec má jedno číslo (herní výška a délka, reálná hmotnost).

## BodyMetrics: rozměry a hmotnost

Jednotky: metr a kg (přepočet z DD: 1 sáh = 1 m, 1 coul = 1 cm). `SizeClass` A0–E: viz [číselník dole](#sizeclass-třída-velikosti).

### Co je odsouhlaseno

Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M02): výška a délka jsou herní hodnoty, reálné jen jako reference; hmotnost je reálná; šířka jen v grafice; délka u humanoidů je hloubka těla; `SizeClass` se dopočítá z herních rozměrů.

Odsouhlaseno 2026-12-05 (Jan, rozhodnutí předané Willage-managerem; záznam: Willage-source, sekce „Rozhodnutí 5. 12. 2026“, a Game Art Director, `spec.md`): **zvířata budou ve hře zkrácená a stylizovaná k chibi postavám**, platí délky ze specifikace Game Art Directora. **Reálné hodnoty se zdroji zůstanou v M02 `BodyMetrics` jako druhý sloupec** vedle herního měřítka.

### Jak číst tabulky

- **Herní měřítko:** Game Art Director [G] (buňka světa 0,25 m, pivot dole uprostřed). Vlk, laň a vesničan jsou ze specifikace. Zajíc a skřet jsou **návrh Game Art Directora, ve specifikaci nejsou**. Hmotnost a `SizeClass` grafika neurčuje.
- **Reálná hodnota:** podklady Willage-source (`mechaniky/organismus-m02-bodymetrics-realne.md`, čteno 2026-12-06; dále `organismus-m01-referencni-tvorove.md`). Čísla v hranatých závorkách odkazují na [Zdroje](#zdroje) dole (číslování stejné jako v souborech Willage-source). Kde zdroje uvádějí různá čísla, jsou uvedena obě, **neslučují se**.
- **Testovací hodnota:** jedna hodnota pro testovací data, kterou navrhuje Willage-source (**návrh, čeká na potvrzení**, není to rozhodnutí ani biologický fakt). Jedinci odpovídají referentům z M01 (laň `Female`, zajíc `Male`, vlk `Female`, vesničan Tomáš `Male`, skřet Grak `Male`).
- „**chybí**“ = v podkladech hodnota není a nevymýšlí se. U skřeta reálná čísla nemohou existovat (fantasy tvor bez zdroje).
- Pracovní id polí (`SizeClass`, `HeightM`, `LengthM`, `MassKgMin`, `MassKgMax`, `HeightMMin`, `HeightMMax`, u jedince `HeightM`, `LengthM`, `MassKg`, `SizeClass`) jsou z původního podrobného modelu (stav `add3fe6`); jejich potvrzení je **návrh, čeká na potvrzení**. Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M02): simulace čte u výšky a délky **herní** sloupec, reálný je jen reference; u hmotnosti čte **reálnou** hodnotu.

### Výška (`HeightM`)

| Tvor (`SpeciesId`) | Herní měřítko [G] | Reálná hodnota | Testovací hodnota (návrh) |
| --- | --- | --- | --- |
| laň (`jelen_evropsky`, samice) | 1,1 m v kohoutku | 1,07–1,22 m laně [15]; skotské laně průměr 1,14 m [1]; celý druh 0,95–1,30 m [1]; Resources 1,0–1,3 m [17] | 1,14 m (druh min 0,95, max 1,30 m) |
| zajíc (`zajic_polni`) | 0,35 m v kohoutku (návrh GAD; o 5 cm nad realitou kvůli čitelnosti siluety) | 0,30 m (Natuurpunt [22]); Wikipedia, ADW, PTES a BDS kohoutek **neuvádějí**; **neověřeno**, jediný zdroj | 0,30 m (slabá opora) |
| vlk (`vlk_obecny`, samice) | 0,8 m v kohoutku | 0,80–0,85 m [3]; 0,65–0,80 m (střední Evropa) [14]; 0,60–0,90 m [13] (rozpor); Resources 0,65–0,80 m [17] | 0,72 m (střed [14]; druh min 0,60, max 0,90 m) |
| člověk (`clovek`, vesničan) | 1,75 m celková (chibi 2,5 hlavy) | muži ČR 1,786 m [20], 1,777 m [21]; ženy ČR 1,660 m [20], 1,644 m [21]; britský muž 1,77 m [15] | 1,78 m (muž), druh typicky muž 1,78 m / žena 1,66 m |
| skřet (`skret`, návrh druhu) | 1,25 m celková (chibi 2,5 hlavy; návrh GAD) | chybí | 1,55 m (**bez zdroje**, čistě herní návrh) |

### Délka těla (`LengthM`)

| Tvor | Herní měřítko [G] | Reálná hodnota | Testovací hodnota (návrh) |
| --- | --- | --- | --- |
| laň | 1,4 m | 1,60–2,10 m od čenichu k nasazení ocasu (ocas dalších 0,12–0,19 m); skotské laně průměr 1,80 m [1] | 1,80 m (bez ocasu) |
| zajíc | 0,5 m (návrh GAD) | hlava a tělo 0,55–0,65 m (ocas 0,075–0,14 m) [2]; 0,48–0,70 m [16]; celkem 0,60–0,75 m, zda s ocasem není jisté [12]; Resources 0,55–0,75 m [17] | 0,60 m (bez ocasu) |
| vlk | 1,1 m | 1,05–1,60 m [3]; 1,30–1,50 m (střední Evropa) [14]; celková s ocasem 1,00–1,30 m samci, 0,87–1,17 m samice [13] (jiná konvence, neslučuje se) | 1,40 m (střed [14], bez ocasu) |
| člověk | 0,5 m (hloubka těla; art spec) | chybí (u člověka se jako hlavní rozměr bere výška) | nevyplněno |
| skřet | 0,4 m (hloubka těla; návrh GAD) | chybí | nevyplněno |

Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M02): `LengthM` u humanoidů je **hloubka těla** (herní hodnota); reálná hodnota chybí a není potřeba.

### Hmotnost (`MassKgMin` / `MassKgMax` druhu, `MassKg` jedince)

| Tvor | Herní měřítko | Reálná hodnota | Testovací hodnota (návrh) |
| --- | --- | --- | --- |
| laň | = reálná (odsouhlaseno 2026-12-06) | 63–120 kg UK laně [15]; 120–170 kg [1]; jeleni 160–240 kg [1]; průměr druhu 200 kg [5]; Resources 120–170 kg [17] | druh 63–240 kg; jedinec 120 kg |
| zajíc | = reálná | 3,5–5 kg [2]; 3–5 kg [12]; 2–5 kg [16]; průměr 4,175 kg [6]; Natuurpunt 2,5–6 kg [22] | druh 2–5 kg; jedinec 4,0 kg |
| vlk | = reálná | průměr evropských vlků 38,5 kg, rozsah 12–80 kg, samice o 2,3–4,5 kg lehčí [3]; cca 30 kg [14]; samci 30–80 kg, samice 23–55 kg [13]; průměr 26,625 kg [7] | druh 12–80 kg; jedinec 30 kg |
| člověk | = reálná | muži ČR 80,86 kg [20], 92,1 kg [21]; ženy ČR 65,67 kg [20], 73,8 kg [21]; britský muž 79 kg [15]; průměr druhu 62,0 kg [8]; tvrdý rozsah dospělce **neověřen**; historická (preindustriální) hmotnost vesničana **neověřena** | jedinec 81 kg (druh min/max nevyplněno) |
| skřet | = reálná (žádná zatím není) | chybí | jedinec 70 kg (**bez zdroje**); druh min/max nevyplněno |

Hmotnost se používá pro sazby potřeb „později“ (M03), pro kořist (M14) a pro zachování hmoty (Resources). Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M02): hmotnost se **nezkracuje**, simulace používá reálnou hmotnost (jedinec: testovací hodnota, návrh).

### Nosnost (`CarryCapacityKg`)

Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M02): **nosnost není v M02.** Počítá se ze Síly v M17 `inventar` (viz také t1294u). `CarryCapacityKg` z M02 vypadává.

### Šířka těla a stopa v buňkách (jen grafika)

Šířka a stopa jsou ve specifikaci Game Art Directora (`WidthM`: laň 0,5 m, vlk 0,4 m, zajíc 0,2 m, člověk 0,6 m ramena, skřet 0,45 m ramena; stopa laň 6×2, vlk 4×2, zajíc 2×1, člověk 2×2, skřet 2×2). GAD označuje `WidthM` jako **jen grafika**. Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M02): šířka je jen v grafice, není polem M02. **Návrh, čeká na potvrzení:** stopa v buňkách také není polem M02. Stopu lze dopočítat jako zaokrouhlení `LengthM / 0,25` a šířky / 0,25 na nejbližší celé číslo (minimum 1); ověřeno na všech pěti tvorech, výsledek sedí. Velikost buňky patří světu a grafice.

**Stopa ležícího tvora** (**návrh Game Art Directora za vizuál, čeká na potvrzení**; 2026-12-06; buňky 0,25 m): vlk 4×3, laň 5×3, zajíc 2×1, vesničan 7×3, skřet 5×2. Je to taktéž jen grafika. Game Art Director potvrdil, že platí pro **všechny ležící stavy** (spánek, omdlení, mrtvola); mění se jen póza.


### SizeClass u pěti tvorů

Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M02): `SizeClass` se **dopočítá z herních rozměrů**, ručně se neukládá. Tím se ruší dřívější návrh Willage-source (třída podle výšky, zadaná ručně) i varianta z reálných rozměrů.

**Návrh, čeká na potvrzení (pravidlo dopočtu):** třída podle největšího z herních rozměrů `HeightM` a `LengthM` vůči horní mezi třídy z číselníku (A0 do 0,25 m, A do 1,5 m, B do 2 m, C do 3 m); hodnota přesně na mezi patří do nižší třídy. Výsledek pro herní rozměry výše:

| Tvor | Největší herní rozměr | `SizeClass` (dopočet) |
| --- | --- | --- |
| laň | 1,4 m (délka) | A |
| zajíc | 0,5 m (délka) | A |
| vlk | 1,1 m (délka; výška 0,8 m) | A |
| člověk | 1,75 m (výška) | B |
| skřet | 1,25 m (výška) | A |

Herní rozměry zajíce a skřeta jsou návrh Game Art Directora, jejich třída se tedy může změnit s nimi. Referenční kůň z bestiáře DD je ve třídě C (jen pro orientaci).

## Definice (druh) — `atributy.definice`

**Návrh, čeká na potvrzení** (pracovní id pro kód):

| Pole | Význam | Pracovní id v kódu |
| --- | --- | --- |
| výchozí hodnota atributu | `AttributeBaseline`: hodnota každého atributu druhu | `AttributeBaseline` |
| sada atributů | které atributy druh má (zvířata čtyři, humanoidi šest) | `AttributeSet` |

Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M02): atributů je **šest**: Síla, Obratnost, Odolnost, Inteligence, Charisma, Vzhled. **Zvířata mají jen čtyři:** Sílu, Obratnost, Odolnost a Inteligenci (Charisma a Vzhled nemají). Pracovní anglická id (**návrh**): `Strength`, `Dexterity`, `Toughness`, `Intelligence`, `Charisma`, `Appearance`; pracovní id `AttributeSet` výše je také návrh.

Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M02): **škála atributů je 1 až 40 pro všechny** (nahrazuje dřívější návrh humanoid 1–21, nestvůra 1–40). Stupeň 0 je povolen jen u inteligence (odsouhlaseno t1290u–t1291u).

Hodnoty atributů pěti referenčních tvorů: **návrh Willage-ideas 2026-12-06, čeká na potvrzení** (testovací data pro M02, škála 1 až 40, bonus z tabulky v závorce). Opora: DrD 1.6 jako inspirace (odsouhlaseno 2026-12-06) a reálná hmotnost z BodyMetrics; kde DrD hodnotu nemá, je to herní odhad a je tak označený.

| Tvor | Síla | Obratnost | Odolnost | Inteligence | Charisma | Vzhled |
| --- | --- | --- | --- | --- | --- | --- |
| laň | 14 (+1) odhad | 15 (+2) odhad | 12 (0) DrD jelen [PPJ-P s.145] | 1 (−5) t1289u | — (zvíře) | — (zvíře) |
| zajíc | 3 (−4) odhad | 17 (+3) odhad | 6 (−2) odhad | 1 (−5) t1289u | — (zvíře) | — (zvíře) |
| vlk | 12 (0) odhad | 15 (+2) odhad | 10 (0) DrD [PPJ-Z s.152] | 1 (−5) DrD [PPJ-Z s.152] | — (zvíře) | — (zvíře) |
| člověk (vesničan Tomáš) | 11 (0) | 11 (0) | 11 (0) | 12 (0) | 10 (0) | 10 (0) odhad |
| skřet (Grak) | 9 (−1) odhad | 11 (0) odhad | 8 (−1) DrD [PPJ-Z s.151] | 4 (−3) DrD | 3 (−4) DrD | 3 (−4) odhad, DrD „velmi nevzhlední“ |

Jak čísla vznikla:
- **Člověk:** středy rozsahů rasy člověk z DrD [PH s.26] (síla 6–16, obratnost 9–14, odolnost 9–14, inteligence 10–15, charisma 2–17), zaokrouhleno dolů na průměrného vesničana. Vzhled DrD nemá, 10 je průměr.
- **Síla zvířat:** odhad podle reálné hmotnosti a stavby vůči člověku 11 (laň 120 kg je silnější než člověk, vlk 30 kg je silný na svou váhu, zajíc 4 kg je velmi slabý). Kotvy ze staré škály (1 = malé dítě, 21 = Herkules) zůstávají jen orientační.
- **Obratnost zvířat:** odhad; v DrD je jen pohyblivost (vlk 17), která patří do M05, ne do atributu.
- **Inteligence 1** u zvěře je odsouhlasená (t1289u), u vlka ji uvádí i DrD. Tvorům s inteligencí ≤ 2 únava inteligenci nesnižuje (t1307u).
- **Skřet:** odolnost 8, inteligence 4 a charisma 3 jsou přímo z bestiáře DrD; síla a obratnost jsou odhad (DrD útočné číslo −1 ukazuje spíš slabšího bojovníka než člověk).

## Genetika (individuální korekce) — `atributy.genetika`

Zatím prázdný slot (vzorec dědičnosti je odložen). **Návrh, čeká na potvrzení:** vrozený potenciál atributů `AttributeGenes` (`Innate`). Odchylka odolnosti pro životy je v M12 (`uroven_vitalita.genetika`).

## Instance (herní data jedince) — `atributy.instance`

Odsouhlaseno 2026-12-05 (Jan, t1319u): `atributy` vlastní **základní hodnoty** atributů; jen tento modul je ukládá a mění.

**Návrh, čeká na potvrzení** (pracovní id):

| Pole | Význam | Pracovní id v kódu | Uložení |
| --- | --- | --- | --- |
| základní hodnota atributu | stupeň každého atributu jedince | `AttributeState.Value` | uložená (vlastní `atributy`) |
| bonus | dopočtený z hodnoty podle tabulky postihů a bonusů (potvrzená pro 1 až 32); stupni 0 odpovídá −10 (t1289u) | `AttributeState.Bonus` | **dopočtený**, neukládá se |
| výsledná hodnota / bonus | základ po započtení postihů z únavy (a později zranění); skládá ji fasáda entity (odsouhlaseno 2026-12-06) | `GetEffective` | **dopočtená**, neukládá se |

Postihy z únavy se odečítají od **bonusu** atributu (tabulka únavy v [M03](../M03_potreby_vyziva/M03_potreby_vyziva.md), t1306u). Pravidlo „inteligence nikdy pod 2“ (t1306u) a výjimka pro tvory s inteligencí ≤ 2, kterým únava inteligenci nesnižuje vůbec (t1307u), patří do výpočtu výsledné hodnoty. Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M02): **únava snižuje atributy přes fasádu entity, ne přímou závislostí** `atributy` na `potreby`; výslednou hodnotu skládá fasáda (základ a bonus z `atributy`, postih z `potreby`).

## Co z M02 odchází a co přichází

Z M01 odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage), že `InteligenceDruhu`, úroveň druhu a jedince a nejčastější výskyt z M01 odcházejí. **Cíl přesunu je návrh, čeká na potvrzení.**

**Přichází do M02 (návrh, čeká na potvrzení):**

- Z M01 `InteligenceDruhu` (`Low` / `Medium` / `High`) → atribut `Intelligence` v `atributy` (číselná hodnota místo tří hodnot enumu). Převod `Low` / `Medium` / `High` na číslo na škále 1 až 40 zatím není určený (návrh se doplní s hodnotami tvorů).

**Odchází z M02 (návrh, čeká na potvrzení):**

- `CarryCapacityKg` (nosnost): Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M02): v M02 není, počítá se ze Síly v M17 `inventar` (t1294u).
- Šířka těla (`WidthM`): jen grafika (Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M02)).
- Stopa v buňkách: dopočte svět nebo grafika (viz BodyMetrics).

Z M02 čtou jiné moduly: odolnost jako vytrvalost čtou `potreby` (odsouhlaseno t1306u; upraveno 2026-12-06, t17u, bod 8: zvířata mohou mít vlastní vytrvalost z DrD jako volitelné pole druhu, pracovní id `Endurance` návrh, doplní se z Odolnosti; podrobně v [M03](../M03_potreby_vyziva/M03_potreby_vyziva.md)), atributy čtou `boj` (útok, obrana, iniciativa) a `uroven_vitalita` (životy upravené odolností, t1288u).

## Rozhraní

Princip (odsouhlaseno 2026-12-05, Jan, t1303u; viz [Organismus.md](../Organismus.md)): modul má v C# vlastní rozhraní pro definici, genetiku, instanci a výpočet výsledných hodnot. Ostatní systémy s modulem pracují jen přes něj a přes fasádu entity, nikdy přímo s jeho daty.

**Návrh, čeká na potvrzení** (popis bez kódu; jména typů doplní implementace, pracovně `IAnatomie` a `IAtributy`):

- `anatomie` nabízí: herní rozměry a reálnou hmotnost jedince a dopočtenou velikostní třídu; části těla a růst až v dalších verzích.
- `atributy` nabízí: základní hodnotu atributu, bonus atributu, výslednou hodnotu atributu s postihy; změnu základní hodnoty smí provést jen tento modul (jiné moduly přes definovanou operaci, např. pozdější růst nebo trénink).

## Závislosti a časování

**Návrh, čeká na potvrzení** (zdroj: pracovní návrh závislostí po Id Willage-ideas, `organismus-build/zavislosti_navrh.md`, mimo repo; pravidla závislostí jsou odsouhlasená 2026-12-05 a 2026-12-06, samotný graf po Id Jan neschválil):

| Modul | Povinné | Volitelné | Poznámka |
| --- | --- | --- | --- |
| `anatomie` | `identita` | — | věk a pohlaví pro pozdější růst a dimorfismus; na `uroven_vitalita` nezávisí, aby nevznikl cyklus |
| `atributy` | `identita` | — | sada atributů podle štítků druhu; na `potreby` nezávisí, postihy z únavy dosadí fasáda (odsouhlaseno 2026-12-06) |

Kdo na M02 závisí (návrh): `atributy` vyžadují `potreby`, `uroven_vitalita`, `dovednosti`, `inventar`, `boj`, `magie`; `anatomie` vyžadují `vnimani`, `pohyb`, `boj`, `zdravi`, `korist`. Cyklus přes volitelnou závislost je chyba (odsouhlaseno 2026-12-06), proto modul `atributy` nesmí mít formální závislost na `potreby`, když `potreby` vyžadují `atributy`.

Kadence podle `ModuleCadence` (úrovně odsouhlasené 2026-12-05, Jan, t1321u; pomalá úroveň `Slow` ≈ 10 herních minut = 100 tiků odsouhlasena 2026-12-06; čísla jsou pracovní):

- `atributy`: **návrh, čeká na potvrzení:** `CadenceKind.Event` (základ se mění zřídka; výsledná hodnota se počítá při dotazu, není periodický tik).
- `anatomie`: **návrh, čeká na potvrzení:** první verze je bez růstu (odsouhlaseno 2026-12-06), modul je statický, kadence `Event`; `CadenceKind.GameHourToDay` až s `GrowthCurve`.

## Odsouhlasená rozhodnutí

- **Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M02):**
  1. Šest atributů: Síla, Obratnost, Odolnost, Inteligence, Charisma, Vzhled.
  2. Škála atributů je 1 až 40 (pro všechny druhy). Zvířata mají jen čtyři atributy: Sílu, Obratnost, Odolnost a Inteligenci.
  3. Výška a délka jsou herní hodnoty, reálné jen jako reference. Hmotnost je reálná, šířka jen v grafice. Délka u humanoidů je hloubka těla.
  4. `SizeClass` se dopočítá z herních rozměrů (neukládá se ručně).
  5. Únava snižuje atributy přes fasádu, ne přímou závislostí.
  6. Nosnost není v M02, počítá se ze Síly v M17.
  7. První verze anatomie má jen rozměry a `SizeClass`, bez částí těla a růstu.
  8. Tabulka bonusů je potvrzená pro stupně 1 až 32. Hodnoty 33 až 40 se teď nenavrhují.

Z `Moduly_navrh.md`:

- **Odsouhlaseno 2026-12-05 (Jan, t1289u):** **všechny organismy mají základní atributy** (síla, obratnost, odolnost, inteligence, …), tedy `atributy` jsou povinné pro každou entitu, nejen pro vesničana. **Minimum je 0** = téměř absence / pod rozlišovací hranicí; **stupni 0 odpovídá bonus −10** (příklad: zvěř má inteligenci 1, sliz 0). Odolnost zvířat se tedy neodvozuje z hmotnosti, je to přímo jejich atribut. **Upřesnění (Jan, t1290u–t1291u):** stupeň 0 je povolen **jen u inteligence** (tvorové bez mozku, např. sliz: inteligence 0, odolnost 8); ostatní atributy mají minimum 1. **Námět do budoucna (nerozhodnuto):** jemnější stupnice pro zvířata v nízkých hodnotách, např. 1A, 1B, …

- **Odsouhlaseno 2026-12-05 (Jan, t1319u):** `atributy` vlastní základní hodnoty atributů; jen tento modul je ukládá a mění. Postihy z únavy (M03) jen čte a dopočítá výslednou hodnotu, neukládá je.

- **Odsouhlaseno 2026-12-05 (Jan, t1306u, t1307u):** postihy z únavy se odečítají od bonusu atributu; vytrvalost = stupeň Odolnosti (u zvířat upraveno t17u, bod 8, viz M03); inteligence nikdy pod 2, tvorům s inteligencí 2 a méně únava inteligenci nesnižuje vůbec (podrobně v [M03](../M03_potreby_vyziva/M03_potreby_vyziva.md)).

- **Odsouhlaseno 2026-12-05 (Jan, rozhodnutí předané Willage-managerem):** zvířata jsou ve hře zkrácená a stylizovaná k chibi postavám; reálné hodnoty se zdroji jsou v `BodyMetrics` druhý sloupec vedle herního měřítka (viz sekce BodyMetrics).

Z `TODODodo.md` (odškrtnuté položky):

- [x] `SizeClass` A0–E + rozměry/hmotnost (`BodyMetrics`) — 1 sáh = 1 m, 1 coul = 1 cm
- [x] `AnatomyPart` pole z Casti — v Biologii

## Otevřené otázky

Body 1 až 8 dávky M02 Jan rozhodl 2026-12-06 (viz „Odsouhlasená rozhodnutí“). Zbývá:

- [ ] Bonus pro stupně 33 až 40 (škála sahá do 40, tabulka bonusů je potvrzená do 32; teď se nenavrhuje)
- [ ] Potvrdit hodnoty atributů pěti referenčních tvorů (návrh výše) a převod `InteligenceDruhu` na číslo
- [ ] Povinnost modulu `anatomie` (entita bez těla)
- [ ] Pravidlo dopočtu `SizeClass` (největší herní rozměr vůči horní mezi třídy, návrh výše)

## Chybějící parametry (historické, mimo první verzi)

**Návrh, čeká na potvrzení.** Parametry, které skutečný organismus potřebuje a které nejsou ani v Organismu, ani ve `Spolecne` (inspirace: biologie, etologie, DrD, RimWorld, Dwarf Fortress, Crusader Kings; názvy pracovní).

- `BodyFatPct` / `EnergyReservesKJ` (tuková zásoba) — nový; přežití hladovění, zimní zásoby, `MassKg` je dnes jen údaj.
- `MuscleMassPct`, `SkeletonStrength` — nový; odvozují sílu, nosnost a zranitelnost kostí.
- `CarryCapacityKg` ↔ Síla a `LoadKg` (aktuální zátěž) — nový stav zátěže; dnes je nosnost jen hrubé číslo druhu.
- `GrowthCurve` (výška a hmotnost podle věku) — nový; mládě, dospělec, senior nejsou stejná tělesná velikost.
- `SexualDimorphism` (rozdíl samec / samice) — nový; velikost, parohy, hmotnost podle pohlaví.
- `Reach` / `StrideLength` / `JumpHeight` — nový; dosah, délka kroku a výskok pro boj, útěk a překážky.

## Zdroje

Číslování shodné se soubory Willage-source `mechaniky/organismus-m01-referencni-tvorove.md` a `organismus-m02-bodymetrics-realne.md` (čteno 2026-12-05 a 2026-12-06, Europe/Prague); uvedeno jen to, co tabulky M02 používají. Wikipedia: licence CC BY-SA 4.0. Pro hru jen citace, texty se nepřebírají.

1. Wikipedia, *Red deer*, <https://en.wikipedia.org/wiki/Red_deer>
2. Wikipedia, *European hare*, <https://en.wikipedia.org/wiki/European_hare>
3. Wikipedia, *Wolf*, <https://en.wikipedia.org/wiki/Wolf>
5. AnAge / HAGR, *Cervus elaphus*, <https://genomics.senescence.info/species/entry.php?species=Cervus_elaphus> (průměrná hmotnost druhu 200 kg, bez rozdělení pohlaví; evropský jelen i wapiti)
6. AnAge / HAGR, *Lepus europaeus*, <https://genomics.senescence.info/species/entry.php?species=Lepus_europaeus>
7. AnAge / HAGR, *Canis lupus*, <https://genomics.senescence.info/species/entry.php?species=Canis_lupus>
8. AnAge / HAGR, *Homo sapiens*, <https://genomics.senescence.info/species/entry.php?species=Homo_sapiens>
12. Animal Diversity Web, *Lepus europaeus*, <https://animaldiversity.org/accounts/Lepus_europaeus/>
13. Animal Diversity Web, *Canis lupus*, <https://animaldiversity.org/accounts/Canis_lupus/> (kohoutek 0,60–0,90 m, celková délka s ocasem)
14. KORA, *Wolf (Canis lupus) — profile*, <https://www.kora.ch/en/species/wolf/profile> (střední Evropa)
15. The British Deer Society, *Red deer*, <https://bds.org.uk/information-advice/about-deer/deer-species/red-deer/> (laně 63–120 kg, kohoutek 1,07–1,22 m; průměrný britský muž 1,77 m / 79 kg)
16. People's Trust for Endangered Species, *Brown hare*, <https://ptes.org/get-informed/facts-figures/brown-hare/> (užší rozsah než Wikipedia a ADW, uvedeno zvlášť)
17. `Utalag/Willage_Client`, Resources, druhové listy `jelen_evropsky`, `zajic_polni`, `vlk_obecny` (`HmotnostKg`, `VyskaKohoutkuM`, `DelkaTelaM`; původní zdroje Vorstman / DBBW nebyly znovu ověřovány)
20. Kopecký, Kikalová, Charamza, *The secular trend in body height and weight in the adult population in the Czech republic*, Časopis lékařů českých, 2016, <https://pubmed.ncbi.nlm.nih.gov/27990830/> (měřeno 2013–2015: muži 178,58 cm a 80,86 kg, ženy 165,99 cm a 65,67 kg)
21. Cífková et al., *30-year trends in major cardiovascular risk factors in the Czech population, Czech MONICA and Czech post-MONICA, 1985–2016/17*, PLOS ONE 2020, <https://www.ncbi.nlm.nih.gov/pmc/articles/PMC7213700/> (2016/17, věk 25–64: muži 177,7 cm a 92,1 kg, ženy 164,4 cm a 73,8 kg)
22. Natuurpunt, *Europese haas*, <https://www.natuurpunt.be/soorten/zoogdieren/europese-haas> (schouderhoogte 30 cm, hmotnost 2,5–6 kg; popularizační list, jediný zdroj kohoutku zajíce)
G. Game Art Director, `bodymetrics-herni-meritko.md` (2026-12-06, označeno jako finální; zajíc a skřet jsou návrh GAD) a `spec.md`

## Podrobný model (přesunuto z Organismu.md)

Původní řádky `Organismus.md` @ `faaac03`: 288–300, 306, 315–331, 423–458, 465–466, 501–503, 506, 1533–1554, 1564, 1831–1909. Vlastnictví polí (`Owner`: Species / Genetics / Instance) je v tabulkách u každého pole.

### Biologie

Stav: **kostra** (tělo, atributy, HP). Fyziologie potravy/času: [Fyziologie — datový model](../M03_potreby_vyziva/M03_potreby_vyziva.md#fyziologie--čas-hlad-žízeň-trávení) — **návrh polí**.  
Katalog: [katalog níže](../Spolecne.md#katalog-parametrů) — Atributy, Fyziologie, Životy, Mana, Zranitelnost.

### Objekty a vlastnictví (výřez pro tento modul)

| Objekt | Owner | Obsah |
| --- | --- | --- |
| `BodyMetrics` | Species (+ Instance přepis) | velikostní třída, výška, délka, hmotnost |
| `AttributeBaseline` | Species | výchozí hodnota atributů druhu (škála 1 až 40, zvířata čtyři atributy; Jan, 2026-12-06) |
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
| `SizeClass` | Třída velikosti | Enum | Species | **computed** | `SizeClass` | A0…E; dopočet z herních rozměrů, ručně se neukládá (Jan, 2026-12-06); viz [Číselníky](../Spolecne.md#číselníky) |
| `HeightM` | Výška | Float | Species | stored | m | **herní** hodnota, reálná jen reference (Jan, 2026-12-06); kohoutek u čtyřnožců |
| `LengthM` | Délka těla | Float | Species | stored | m | **herní** hodnota (Jan, 2026-12-06); u čtyřnožců bez ocasu, u humanoidů hloubka těla |
| `MassKgMin` / `MassKgMax` | Hmotnost | Float | Species | stored | kg | **reálná** hmotnost (Jan, 2026-12-06); rozsah dospělce |
| `HeightMMin` / `HeightMMax` | Výška (rozsah) | Float? | Species | stored | m | Volitelné, pokud druh silně kolísá |

Mapování Resources: `HmotnostKg`, `VyskaKohoutkuM`, `DelkaTelaM`.

#### Instance (jedinec)

| Id | DataType | Storage | Description |
| --- | --- | --- | --- |
| `HeightM` | Float | stored | aktuální výška; default z druhu ± genetika / věk |
| `LengthM` | Float | stored | aktuální délka |
| `MassKg` | Float | stored | aktuální hmotnost (mění se výživou, věkem) |
| `SizeClass` | Enum | **computed** | dopočet z herních rozměrů jedince, ručně se nepřepisuje (Jan, 2026-12-06) |

`SizeClass` se dopočítá z herních rozměrů (Jan, 2026-12-06). Pravidlo (návrh, čeká na potvrzení): největší z `HeightM` a `LengthM` vůči horní mezi třídy, hodnota přesně na mezi patří do nižší třídy (viz sekce „SizeClass u pěti tvorů“ nahoře). Nosnost (`CarryCapacityKg`) v M02 není, počítá ji M17 ze Síly (Jan, 2026-12-06).

### Čísla (uložená vs dopočet) (výřez pro tento modul)

| Parametr | Typ | Rozsah | Storage |
| --- | --- | --- | --- |
| Atribut hodnota | Integer | 1 až 40 pro všechny druhy (0 jen u inteligence); zvířata jen Síla, Obratnost, Odolnost, Inteligence (Jan, 2026-12-06) | stored |
| Atribut bonus | Integer | tabulka v katalogu, potvrzená pro 1 až 32 (Jan, 2026-12-06) | computed |
| Výška / délka | Float | m, herní hodnota | stored |
| Hmotnost | Float | kg, reálná | stored |

### Doplnit (výřez pro tento modul)

- *(Historické, vyřešeno 2026-12-06 Janem: škála 1 až 40 pro všechny, zvířata čtyři atributy; `SizeClass` se dopočítá z herních rozměrů; nosnost počítá M17 ze Síly. Zbývá jen bonus pro 33 až 40, viz Otevřené otázky.)*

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

Odsouhlaseno (Jan, 2026-12-06): **škála 1 až 40 pro všechny druhy**; zvířata mají jen Sílu, Obratnost, Odolnost a Inteligenci; stupeň 0 jen u inteligence (t1290u–t1291u). Dřívější rozdělení humanoid 1–21, nestvůra 1–40, zvíře „doplnit“ je zrušené.

##### Orientace škály (Síla — referenční)

Kotvy jsou jen orientační (historické), nejsou rozhodnutím.

| Hodnota | Reprezentace |
| --- | --- |
| **1** | malé dítě |
| **21** | Herkules (historická kotva ze staré škály; strop 21 už neplatí) |
| **~30** | drak (orientačně) |
| 40 | horní mez škály pro všechny (2026-12-06) |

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
33–40: Odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage, dávka M02): tabulka je potvrzená jen pro 1 až 32, hodnoty 33 až 40 se teď **nenavrhují** (dřívější návrh +11 až +14 je stažen).

Poznámka: stupeň **21 i 22** dávají **+5** (přechod tabulek).
