# M02 Tělo, rozměry, atributy — `anatomie`, `atributy`

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). Přepracováno do stejné struktury jako [M01](../M01_identita/M01_identita.md) dne 2026-12-06 (Willage-ideas, větev `organismus-m02-docs`). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`). Kód: identifikátory anglicky, popisy a XML dokumentace česky. Starý podrobný model je dole jako historický.

## Účel

Fyzická stavba (`anatomie`: rozměry, hmotnost, velikostní třída, později části těla) a základní atributy (`atributy`: hodnota a z ní dopočtený bonus). Čísla v tomto modulu čte pohyb, vnímání, boj, inventář i potřeby (šířka stupně únavy = Odolnost).

Počet atributů (v původním popisu „pět základů“, v tabulce šest) je otevřená otázka, viz níže.

## Povinnost modulů

- `atributy`: odsouhlaseno 2026-12-05 (Jan, t1289u): **všechny organismy mají základní atributy**, modul je tedy povinný pro každou entitu (text rozhodnutí viz „Odsouhlasená rozhodnutí“).
- `anatomie`: **návrh, čeká na potvrzení:** povinná pro tvory s tělem v prostoru (všechny první entity: laň, zajíc, vlk, vesničan; ve sloupci „První“ je v `Organismus.md` „ano / slot“). Entita bez těla (příklad: sliz) ji mít nemusí; moduly, které ji vyžadují (`pohyb`, `vnimani`, `korist`), by se pak neskládaly. Viz otevřená otázka 7.

## Definice (druh) — `anatomie.definice`

**Návrh, čeká na potvrzení** (pracovní id z podrobného modelu; hodnoty a dva sloupce viz sekce [BodyMetrics](#bodymetrics-rozměry-a-hmotnost)):

| Pole | Význam | Pracovní id v kódu |
| --- | --- | --- |
| velikostní třída | `SizeClass` A0–E (číselník, odsouhlaseno v [`TODODodo.md`](../TODODodo.md)) | `SizeClass` |
| výška | kohoutek u čtyřnožců, výška postavy u humanoidů | `HeightM` |
| délka těla | bez ocasu, pokud zdroj říká jinak | `LengthM` |
| hmotnost dospělce | rozsah dospělce | `MassKgMin`, `MassKgMax` |
| výška (rozsah) | volitelné, pokud druh silně kolísá | `HeightMMin`, `HeightMMax` |
| nosnost | volitelné, jezdecká a tažná zvířata; vztah k Síle a k M17 je otevřený | `CarryCapacityKg` |

Herní měřítko (zkrácení zvířat) a reálné hodnoty jsou dva sloupce téhož; jak se promítnou do těchto id, je otevřená otázka 3. Části těla (`AnatomyPart`, katalog `AnatomyCatalog`) zůstávají v podrobném modelu dole; pro první entity je nepotřebujeme (otevřená otázka 7). Rozsah atributů už není součástí `anatomie`: patří do `atributy.definice`.

## Genetika (individuální korekce) — `anatomie.genetika`

Zatím prázdný slot (vzorec dědičnosti je odložen). **Návrh, čeká na potvrzení:** odchylka velikosti a hmotnosti (`SizeDeviation`).

## Instance (herní data jedince) — `anatomie.instance`

**Návrh, čeká na potvrzení:**

| Pole | Význam | Pracovní id v kódu | Uložení |
| --- | --- | --- | --- |
| aktuální výška | default z druhu ± genetika / věk | `HeightM` | uložená |
| aktuální délka | default z druhu ± genetika / věk | `LengthM` | uložená |
| aktuální hmotnost | mění se výživou a věkem | `MassKg` | uložená |
| velikostní třída | obvykle z druhu, výjimečný jedinec může přepsat | `SizeClass` | uložená nebo dopočtená (otevřená otázka 4) |

Reálný sloupec (reference) je jen na úrovni druhu; jedinec má jedno číslo.

## BodyMetrics: rozměry a hmotnost

Jednotky: metr a kg (přepočet z DD: 1 sáh = 1 m, 1 coul = 1 cm). `SizeClass` A0–E: viz [číselník dole](#sizeclass-třída-velikosti).

### Co je odsouhlaseno

Odsouhlaseno 2026-12-05 (Jan, rozhodnutí předané Willage-managerem; záznam: Willage-source, sekce „Rozhodnutí 5. 12. 2026“, a Game Art Director, `spec.md`): **zvířata budou ve hře zkrácená a stylizovaná k chibi postavám**, platí délky ze specifikace Game Art Directora. **Reálné hodnoty se zdroji zůstanou v M02 `BodyMetrics` jako druhý sloupec** vedle herního měřítka.

### Jak číst tabulky

- **Herní měřítko:** Game Art Director [G] (buňka světa 0,25 m, pivot dole uprostřed). Vlk, laň a vesničan jsou ze specifikace. Zajíc a skřet jsou **návrh Game Art Directora, ve specifikaci nejsou**. Hmotnost a `SizeClass` grafika neurčuje.
- **Reálná hodnota:** podklady Willage-source (`mechaniky/organismus-m02-bodymetrics-realne.md`, čteno 2026-12-06; dále `organismus-m01-referencni-tvorove.md`). Čísla v hranatých závorkách odkazují na [Zdroje](#zdroje) dole (číslování stejné jako v souborech Willage-source). Kde zdroje uvádějí různá čísla, jsou uvedena obě, **neslučují se**.
- **Testovací hodnota:** jedna hodnota pro testovací data, kterou navrhuje Willage-source (**návrh, čeká na potvrzení**, není to rozhodnutí ani biologický fakt). Jedinci odpovídají referentům z M01 (laň `Female`, zajíc `Male`, vlk `Female`, vesničan Tomáš `Male`, skřet Grak `Male`).
- „**chybí**“ = v podkladech hodnota není a nevymýšlí se. U skřeta reálná čísla nemohou existovat (fantasy tvor bez zdroje).
- Pracovní id polí (`SizeClass`, `HeightM`, `LengthM`, `MassKgMin`, `MassKgMax`, `HeightMMin`, `HeightMMax`, `CarryCapacityKg`, u jedince `HeightM`, `LengthM`, `MassKg`, `SizeClass`) jsou z původního podrobného modelu (stav `add3fe6`); jejich potvrzení je **návrh, čeká na potvrzení**. Jak se do těchto id promítnou dva sloupce (herní × reálný), je otevřená otázka 3.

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

U humanoidů není `LengthM` definovaná stejně jako u zvířat (herní hodnota je hloubka těla, reálná chybí); viz otevřená otázka 3.

### Hmotnost (`MassKgMin` / `MassKgMax` druhu, `MassKg` jedince)

| Tvor | Herní měřítko | Reálná hodnota | Testovací hodnota (návrh) |
| --- | --- | --- | --- |
| laň | chybí (GAD hmotnost neurčuje) | 63–120 kg UK laně [15]; 120–170 kg [1]; jeleni 160–240 kg [1]; průměr druhu 200 kg [5]; Resources 120–170 kg [17] | druh 63–240 kg; jedinec 120 kg |
| zajíc | chybí | 3,5–5 kg [2]; 3–5 kg [12]; 2–5 kg [16]; průměr 4,175 kg [6]; Natuurpunt 2,5–6 kg [22] | druh 2–5 kg; jedinec 4,0 kg |
| vlk | chybí | průměr evropských vlků 38,5 kg, rozsah 12–80 kg, samice o 2,3–4,5 kg lehčí [3]; cca 30 kg [14]; samci 30–80 kg, samice 23–55 kg [13]; průměr 26,625 kg [7] | druh 12–80 kg; jedinec 30 kg |
| člověk | chybí | muži ČR 80,86 kg [20], 92,1 kg [21]; ženy ČR 65,67 kg [20], 73,8 kg [21]; britský muž 79 kg [15]; průměr druhu 62,0 kg [8]; tvrdý rozsah dospělce **neověřen**; historická (preindustriální) hmotnost vesničana **neověřena** | jedinec 81 kg (druh min/max nevyplněno) |
| skřet | chybí | chybí | jedinec 70 kg (**bez zdroje**); druh min/max nevyplněno |

Hmotnost se používá pro sazby potřeb „později“ (M03), pro kořist (M14) a pro zachování hmoty (Resources). Herní hmotnost (zkrácená spolu s rozměry, nebo skutečná) je otevřená otázka 3.

### Nosnost (`CarryCapacityKg`)

**Chybí u všech pěti tvorů** (žádný není veden jako jezdecký nebo tažný a vztah k Síle není doplněn). Neověřeno, hodnota se nevymýšlí; viz otevřená otázka 6.

### Šířka těla a stopa v buňkách (jen grafika)

Šířka a stopa jsou ve specifikaci Game Art Directora (`WidthM`: laň 0,5 m, vlk 0,4 m, zajíc 0,2 m, člověk 0,6 m ramena, skřet 0,45 m ramena; stopa laň 6×2, vlk 4×2, zajíc 2×1, člověk 2×2, skřet 2×2). GAD označuje `WidthM` jako **jen grafika**. **Návrh, čeká na potvrzení:** nejsou polem M02 (v anatomii nejsou rozhodnutá, reálné hodnoty chybí). Stopu lze dopočítat jako zaokrouhlení `LengthM / 0,25` a šířky / 0,25 na nejbližší celé číslo (minimum 1); ověřeno na všech pěti tvorech, výsledek sedí. Velikost buňky patří světu a grafice.

**Stopa ležícího tvora** (**návrh Game Art Directora za vizuál, čeká na potvrzení**; 2026-12-06; buňky 0,25 m): vlk 4×3, laň 5×3, zajíc 2×1, vesničan 7×3, skřet 5×2. Je to taktéž jen grafika. Game Art Director potvrdil, že platí pro **všechny ležící stavy** (spánek, omdlení, mrtvola); mění se jen póza.


### SizeClass u pěti tvorů (návrh, čeká na potvrzení)

Pravidlo dopočtu `SizeClass` z rozměrů **není rozhodnuté a v podkladech není ověřeno** (otevřená otázka 4). Docs říkají jen, že `SizeClass` má odpovídat největšímu relevantnímu rozměru vůči horní mezi třídy (A0 do 0,25 m, A do 1,5 m, B do 2 m, C do 3 m). Srovnání tří možností:

| Tvor | Návrh Willage-source (podle výšky) | Z největšího z herních rozměrů | Z největšího z reálných rozměrů |
| --- | --- | --- | --- |
| laň | A | A (1,4 m) | B až C (délka 1,60–2,10 m; horní mez 2,10 m překračuje hranici B do 2 m) |
| zajíc | A | A (0,5 m) | A (délka 0,48–0,75 m) |
| vlk | A | A (1,1 m) | A až B (délka 1,05–1,60 m, hranice A/B je 1,5 m) |
| člověk | B | B (1,75 m) | B (1,77–1,78 m) |
| skřet | B (při testovací výšce 1,55 m; při ≤ 1,5 m by to bylo A) | A (1,25 m) | chybí |

Výsledek se u laně, vlka a skřeta liší podle zvolené varianty. Referenční kůň z bestiáře DD je ve třídě C.

## Definice (druh) — `atributy.definice`

**Návrh, čeká na potvrzení** (pracovní id pro kód):

| Pole | Význam | Pracovní id v kódu |
| --- | --- | --- |
| výchozí hodnota atributu | `AttributeBaseline`: hodnota každého atributu druhu | `AttributeBaseline` |
| povolený rozsah | minimum a maximum hodnoty podle druhu entity | `AttributeRange` |

Atributy (pracovní anglická id, **návrh**; české názvy a `sila`… jsou původní id z podrobného modelu): `Strength` (síla), `Dexterity` (obratnost), `Toughness` (odolnost), `Intelligence` (inteligence), `Charisma` (charisma), `Appearance` (vzhled). **Počet je otevřený:** Účel původního textu říká „pět základů“, tabulka uvádí šest (otevřená otázka 1).

Rozsah podle druhu entity (z podrobného modelu): humanoid 1–21, nestvůra 1–40, **zvíře: otevřeno** (otevřená otázka 2). Stupeň 0 je povolen jen u inteligence (odsouhlaseno t1290u–t1291u).

Hodnoty atributů pěti referenčních tvorů zatím **chybí**, protože není rozhodnutý rozsah zvířat. Známé kotvy: odsouhlaseno t1289u, že zvěř má inteligenci 1; vzor DD kůň: Odolnost 10, Inteligence 1 (jen orientační příklad, ne zdroj pro laň ani vlka; laň bojový řádek nemá).

| Tvor | Síla | Obratnost | Odolnost | Inteligence | Charisma | Vzhled |
| --- | --- | --- | --- | --- | --- | --- |
| laň | chybí | chybí | chybí | 1 (zvěř, t1289u) | chybí | chybí |
| zajíc | chybí | chybí | chybí | 1 (zvěř, t1289u) | chybí | chybí |
| vlk | chybí | chybí | chybí | chybí | chybí | chybí |
| člověk | chybí | chybí | chybí | chybí (humanoid 1–21) | chybí | chybí |
| skřet | chybí | chybí | chybí | chybí | chybí | chybí |

## Genetika (individuální korekce) — `atributy.genetika`

Zatím prázdný slot (vzorec dědičnosti je odložen). **Návrh, čeká na potvrzení:** vrozený potenciál atributů `AttributeGenes` (`Innate`). Odchylka odolnosti pro životy je v M12 (`uroven_vitalita.genetika`).

## Instance (herní data jedince) — `atributy.instance`

Odsouhlaseno 2026-12-05 (Jan, t1319u): `atributy` vlastní **základní hodnoty** atributů; jen tento modul je ukládá a mění.

**Návrh, čeká na potvrzení** (pracovní id):

| Pole | Význam | Pracovní id v kódu | Uložení |
| --- | --- | --- | --- |
| základní hodnota atributu | stupeň každého atributu jedince | `AttributeState.Value` | uložená (vlastní `atributy`) |
| bonus | dopočtený z hodnoty podle tabulky postihů a bonusů; stupni 0 odpovídá −10 (t1289u) | `AttributeState.Bonus` | **dopočtený**, neukládá se |
| výsledná hodnota / bonus | základ po započtení postihů z únavy (a později zranění); postihy z `potreby` jen čte při dotazu | `GetEffective` | **dopočtená**, neukládá se |

Postihy z únavy se odečítají od **bonusu** atributu (tabulka únavy v [M03](../M03_potreby_vyziva/M03_potreby_vyziva.md), t1306u). Pravidlo „inteligence nikdy pod 2“ (t1306u) a výjimka pro tvory s inteligencí ≤ 2, kterým únava inteligenci nesnižuje vůbec (t1307u), patří do výpočtu výsledné hodnoty; kam přesně, je otevřená otázka 5.

## Co z M02 odchází a co přichází

Z M01 odsouhlaseno 2026-12-06 (Jan, rozhodnutí předané Willage-managerem ve skupině Willage), že `InteligenceDruhu`, úroveň druhu a jedince a nejčastější výskyt z M01 odcházejí. **Cíl přesunu je návrh, čeká na potvrzení.**

**Přichází do M02 (návrh, čeká na potvrzení):**

- Z M01 `InteligenceDruhu` (`Low` / `Medium` / `High`) → atribut `Intelligence` v `atributy` (číselná hodnota místo tří hodnot enumu). Převod `Low` / `Medium` / `High` na číslo zatím není určený (spadá do otevřené otázky 2).

**Odchází z M02 (návrh, čeká na potvrzení):**

- `CarryCapacityKg` (nosnost): M17 `inventar` počítá nosnost ze síly (odsouhlaseno 2026-12-05, Jan, t1294u). Pole zůstane v M02 jen jako případný přepis druhu (jezdecká a tažná zvířata), jinak se z M02 vyřadí (otevřená otázka 6).
- Stopa v buňkách: dopočte svět nebo grafika (viz BodyMetrics).

Z M02 čtou jiné moduly: odolnost jako vytrvalost čtou `potreby` (odsouhlaseno t1306u), atributy čtou `boj` (útok, obrana, iniciativa) a `uroven_vitalita` (životy upravené odolností, t1288u).

## Rozhraní

Princip (odsouhlaseno 2026-12-05, Jan, t1303u; viz [Organismus.md](../Organismus.md)): modul má v C# vlastní rozhraní pro definici, genetiku, instanci a výpočet výsledných hodnot. Ostatní systémy s modulem pracují jen přes něj a přes fasádu entity, nikdy přímo s jeho daty.

**Návrh, čeká na potvrzení** (popis bez kódu; jména typů doplní implementace, pracovně `IAnatomie` a `IAtributy`):

- `anatomie` nabízí: rozměry a hmotnost jedince, velikostní třídu, (později) části těla.
- `atributy` nabízí: základní hodnotu atributu, bonus atributu, výslednou hodnotu atributu s postihy; změnu základní hodnoty smí provést jen tento modul (jiné moduly přes definovanou operaci, např. pozdější růst nebo trénink).

## Závislosti a časování

**Návrh, čeká na potvrzení** (zdroj: pracovní návrh závislostí po Id Willage-ideas, `organismus-build/zavislosti_navrh.md`, mimo repo; pravidla závislostí jsou odsouhlasená 2026-12-05 a 2026-12-06, samotný graf po Id Jan neschválil):

| Modul | Povinné | Volitelné | Poznámka |
| --- | --- | --- | --- |
| `anatomie` | `identita` | — | věk a pohlaví pro pozdější růst a dimorfismus; na `uroven_vitalita` nezávisí, aby nevznikl cyklus |
| `atributy` | `identita` | — | druhové rozsahy a štítky; na `potreby` formálně nezávisí (postihy z únavy se dosadí při dotazu, otevřená otázka 5) |

Kdo na M02 závisí (návrh): `atributy` vyžadují `potreby`, `uroven_vitalita`, `dovednosti`, `inventar`, `boj`, `magie`; `anatomie` vyžadují `vnimani`, `pohyb`, `boj`, `zdravi`, `korist`. Cyklus přes volitelnou závislost je chyba (odsouhlaseno 2026-12-06), proto modul `atributy` nesmí mít formální závislost na `potreby`, když `potreby` vyžadují `atributy`.

Kadence podle `ModuleCadence` (úrovně odsouhlasené 2026-12-05, Jan, t1321u; pomalá úroveň `Slow` ≈ 10 herních minut = 100 tiků odsouhlasena 2026-12-06; čísla jsou pracovní):

- `atributy`: **návrh, čeká na potvrzení:** `CadenceKind.Event` (základ se mění zřídka; výsledná hodnota se počítá při dotazu, není periodický tik).
- `anatomie`: **návrh, čeká na potvrzení:** `CadenceKind.GameHourToDay` jen pokud bude růst (`GrowthCurve`); bez růstu je modul statický, kadence `Event`.

## Odsouhlasená rozhodnutí

Z `Moduly_navrh.md`:

- **Odsouhlaseno 2026-12-05 (Jan, t1289u):** **všechny organismy mají základní atributy** (síla, obratnost, odolnost, inteligence, …), tedy `atributy` jsou povinné pro každou entitu, nejen pro vesničana. **Minimum je 0** = téměř absence / pod rozlišovací hranicí; **stupni 0 odpovídá bonus −10** (příklad: zvěř má inteligenci 1, sliz 0). Odolnost zvířat se tedy neodvozuje z hmotnosti, je to přímo jejich atribut. **Upřesnění (Jan, t1290u–t1291u):** stupeň 0 je povolen **jen u inteligence** (tvorové bez mozku, např. sliz: inteligence 0, odolnost 8); ostatní atributy mají minimum 1. **Námět do budoucna (nerozhodnuto):** jemnější stupnice pro zvířata v nízkých hodnotách, např. 1A, 1B, …

- **Odsouhlaseno 2026-12-05 (Jan, t1319u):** `atributy` vlastní základní hodnoty atributů; jen tento modul je ukládá a mění. Postihy z únavy (M03) jen čte a dopočítá výslednou hodnotu, neukládá je.

- **Odsouhlaseno 2026-12-05 (Jan, t1306u, t1307u):** postihy z únavy se odečítají od bonusu atributu; vytrvalost = stupeň Odolnosti; inteligence nikdy pod 2, tvorům s inteligencí 2 a méně únava inteligenci nesnižuje vůbec (podrobně v [M03](../M03_potreby_vyziva/M03_potreby_vyziva.md)).

- **Odsouhlaseno 2026-12-05 (Jan, rozhodnutí předané Willage-managerem):** zvířata jsou ve hře zkrácená a stylizovaná k chibi postavám; reálné hodnoty se zdroji jsou v `BodyMetrics` druhý sloupec vedle herního měřítka (viz sekce BodyMetrics).

Z `TODODodo.md` (odškrtnuté položky):

- [x] `SizeClass` A0–E + rozměry/hmotnost (`BodyMetrics`) — 1 sáh = 1 m, 1 coul = 1 cm
- [x] `AnatomyPart` pole z Casti — v Biologii

## Otevřené otázky

Podrobné znění, varianty a doporučení: `organismus-build/m02_otevrene_body.md` (pracovní soubor Willage-ideas).

- [ ] 1. Počet atributů a jejich id (pět, nebo šest; pracovní anglická id)
- [ ] 2. Rozsah atributů **zvířat** (humanoid 1–21, nestvůra 1–40, zvíře chybí) a zda mají zvířata všech šest atributů; kotvy významu kromě Síly (vzor DD kůň: Odolnost 10, Inteligence 1; laň bojový řádek **nemá**)
- [ ] 3. Dva sloupce `BodyMetrics` v kódu: co čte simulace (herní), co je jen reference (reálné); hmotnost skutečná, nebo zkrácená; význam `LengthM` u humanoidů; šířka a stopa jen v grafice
- [ ] 4. `SizeClass`: ukládat per druh, nebo dopočítat (z herních, nebo z reálných rozměrů)
- [ ] 5. Jak `atributy` dostanou postihy z únavy bez cyklu závislostí; kde se aplikuje pravidlo „inteligence nikdy pod 2“
- [ ] 6. Nosnost: `CarryCapacityKg` v M02, nebo jen z Síly v M17; sémantika síla → nosnost
- [ ] 7. Rozsah první verze `anatomie` (jen `BodyMetrics`; `AnatomyPart` a `GrowthCurve` později) a povinnost modulu
- [ ] 8. Tabulka bonusů: potvrdit 1–32 a návrh 33–40 (+1 za 2 stupně)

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
