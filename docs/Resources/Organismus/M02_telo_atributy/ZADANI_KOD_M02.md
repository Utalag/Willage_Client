# Zadání kódu M02 — `anatomie`, `atributy` (pro cloud agenta)

Větev práce: `organismus-m02-anatomie-atributy` (z `origin/main` `d44026e`, s merge docs `organismus-m02-docs` `df66644`, který obsahuje hodnoty atributů `905221b`).
Zadání vychází z **horní části** [M02_telo_atributy.md](M02_telo_atributy.md) (Janova odsouhlasená rozhodnutí a opravený „Podrobný model“ v `df66644`), ze vzoru M01 v `cs/Willage.Organism` a z [AGENTS.md](../../../../AGENTS.md). Spodní historický model ber jen tam, kde ho horní část výslovně potvrzuje. Hodnoty 33–40 a čísla pěti tvorů viz níže (provizorium / testovací data).

Toto zadání **jen popiš a implementuj**. Cloud agenta nespouštěj znovu, do `main` nemergeuj, nepushuj na `main`. Žádné GitHub Actions ani CI.

## Cíl

Doplnit obecný model organismu o dva moduly M02:

- `anatomie` — první verze jen herní rozměry, reálná hmotnost a **dopočtená** `SizeClass`;
- `atributy` — základní hodnoty atributů, dopočtený bonus, výslednou hodnotu skládá **fasáda** (únava není závislostí modulu).

Výsledek musí jít složit s existující M01 `identita` přes `OrganismFacade` / `OrganismDefinition`, bez drátování na konkrétní druhy v produkčním kódu.

## Rozsah

### V rozsahu

- Typy a veřejná rozhraní modulů `anatomie` a `atributy` (vzor `IIdentity` / `IdentityModule` / `SpeciesIdentity`).
- Dopočet `SizeClass` z herních rozměrů u druhu i u jedince (stejné pravidlo).
- Tabulka bonusů pro stupně 0 a 1–32; stupeň 0 jen u inteligence (bonus −10).
- Validace škály včetně **provizorního odmítnutí hodnot 33–40**.
- Testovací data pěti referenčních tvorů v `ReferenceCreatures` (rozměry + atributy).
- Úprava `OrganismDefinition` / `ModuleIds` / `ModuleGraph` / `OrganismFacade` jen tam, kde je to nutné (povinné `atributy`, výsledná hodnota atributu přes fasádu, kontrola shody druhu).
- Aktualizace `cs/Willage.Organism/README.md` a XML komentářů. Drobná oprava M01: `Sex` a škála vzácnosti už nejsou „pracovní“ / „čeká na potvrzení“ (viz konec zadání).
- Úprava existujících testů, které dnes skládají entitu **jen s identitou**: `atributy` je odsouhlaseně povinný modul, takže helpery typu `FacadeTests.Build` a `OnlyIdentity` musí po novu doplnit i `atributy` (anatomie ne).

### Mimo rozsah

- Části těla (`AnatomyPart`, `AnatomyCatalog`), růst (`GrowthCurve`), genetika (`SizeDeviation`, `AttributeGenes`), dimorfismus, tuk, svaly, dosah, krok.
- Nosnost (`CarryCapacityKg`) — patří do M17; v M02 žádné pole ani výpočet.
- Šířka těla (`WidthM`) a stopa v buňkách — jen grafika, nejsou pole M02.
- Modul `potreby` (M03), ukládání do JSONu / `IEntityStore`, stárnutí, trénink atributů.
- Převod historického enumu `InteligenceDruhu` (`Low` / `Medium` / `High`) na číslo (v docs otevřené).
- Merge do `main`, GitHub Actions, NuGet, Godot, nové produktové rozhodování za Jana.

## Závazná rozhodnutí (Jan, dávka M02, 2026-12-06, a starší t1289u–t1319u)

1. Šest atributů: Síla, Obratnost, Odolnost, Inteligence, Charisma, Vzhled. **Anglická pracovní id z docs** (návrh, v kódu je použij, nevymýšlej jiná): `Strength`, `Dexterity`, `Toughness`, `Intelligence`, `Charisma`, `Appearance`. Ne `Agility` ani `Constitution`.
2. Škála je 1 až 40 pro všechny druhy. Stupeň 0 je povolen **jen u inteligence** (t1290u–t1291u); stupni 0 odpovídá bonus −10 (t1289u). Zvířata mají jen čtyři atributy: Sílu, Obratnost, Odolnost, Inteligenci (Charisma a Vzhled **nemají** — nejsou implicitní nula, atribut v sadě není).
3. Výška a délka jsou **herní** hodnoty (reálné jen reference). Hmotnost je **reálná**. Šířka jen v grafice. `LengthM` u humanoidů je **hloubka těla**.
4. `SizeClass` (A0–E, číselník v docs) se **dopočítá** z herních `HeightM` a `LengthM`, ručně se neukládá (ani u druhu, ani u jedince).
5. Únava snižuje atributy **přes fasádu**, ne přímou závislostí `atributy` → `potreby`. `atributy` vlastní jen základní hodnoty a bonus z tabulky; postih z únavy se neukládá v M02. Postihy se odečítají od **bonusu**. Pravidla t1306u / t1307u (inteligence nikdy pod 2; tvorům s inteligencí ≤ 2 únava inteligenci nesnižuje) patří do výpočtu na fasádě, ne do modulu `atributy`.
6. Nosnost v M02 není (M17 ze Síly).
7. První verze `anatomie` má jen rozměry a `SizeClass`.
8. Tabulka bonusů je potvrzená pro 1 až 32. Hodnoty 33 až 40 jsou ve škále, ale bonus se pro ně **nenavrhuje**.
9. `atributy` jsou **povinné pro každou entitu** (t1289u), stejně jako `identita`. Povinnost `anatomie` Jan nepotvrdil: entita bez těla (příklad sliz) ji mít nemusí; v kódu `anatomie` **nepovinná**.
10. Jen modul `atributy` ukládá a mění základní hodnoty (t1319u). Zápis cizím modulem zakáže `ModuleSet.EnsureCanWrite` / `CanWrite` (vzor M01).

## Veřejné rozhraní, Id, vlastnictví, závislosti, kadence

Drž se vzoru M01. Identifikátory typů anglicky (`IAnatomy`, `IAttributes`, `AnatomyModule`, `AttributesModule`, `SpeciesAnatomy`, `SpeciesAttributes`, `AttributeId`, `SizeClass`). Id modulů z dokumentace zůstanou daty: `anatomie`, `atributy`. Veřejné rozhraní **musí** dědit z `IOrganismModule`.

### Id modulů

Doplň `ModuleIds.Anatomy = "anatomie"` a `ModuleIds.Attributes = "atributy"`.

`ModuleGraph.Validate` (tedy `OrganismDefinition.Load` i `OrganismFacade.Compose`) po kontrole `identita` odmítne sadu bez `atributy` novým kódem `ComposeError.MissingAttributes` (stejný styl jako `MissingIdentity`: české hlášení, `ModuleId` = `atributy`). Jiné kódy `ComposeError` znovu použij, nové přidávej jen když je to nutné.

### Sada atributů a hodnoty

- Enum `AttributeId`: `Strength`, `Dexterity`, `Toughness`, `Intelligence`, `Charisma`, `Appearance`.
- `SpeciesAttributes` nese **explicitní** sadu atributů druhu (`AttributeSet`) a výchozí hodnoty (`AttributeBaseline`). Sadu **neodvozuj** ze štítků (`humanoid` …) ani ze jména druhu — žádné `if (speciesId == "vlk_obecny")`. V datech jsou dvě odsouhlasené sady: čtyři atributy (zvíře) a šest (humanoid).
- `IAttributes` nabízí základní hodnotu a bonus každého atributu, který jedinec má; dotaz na atribut mimo sadu je chyba (jasná česká výjimka). Bonus se neukládá, počítá se z tabulky.
- Klíče `OwnedValues` ve stylu M01 (snake_case z anglických id), jen pro atributy, které sada opravdu má, např. `strength`, `dexterity`, `toughness`, `intelligence` a u šestice ještě `charisma`, `appearance`. Zvířecí modul tyto dva klíče nevlastní.

### Anatomie

- `SpeciesAnatomy`: herní `HeightM`, herní `LengthM`, reálné `MassKgMin` / `MassKgMax` (volitelné, pokud druh rozsah nemá), volitelné `HeightMMin` / `HeightMMax`. `SizeClass` jen jako dopočtená vlastnost, ne konstruktorový vstup a ne úložiště.
- `IAnatomy` nabízí herní rozměry a reálnou hmotnost jedince (`HeightM`, `LengthM`, `MassKg`) a dopočtenou `SizeClass`. Žádné `WidthM`, žádné `CarryCapacityKg`.
- `OwnedValues` jedince: `height_m`, `length_m`, `mass_kg`. `SizeClass` se nevlastní (není uložená hodnota).

### Závislosti a kadence (návrh v docs; ber jako rozhodnutí v kódu, viz dole)

| Modul | Povinné | Volitelné | Kadence |
| --- | --- | --- | --- |
| `anatomie` | `identita` | — | `ModuleCadence.OnEvent` |
| `atributy` | `identita` | — | `ModuleCadence.OnEvent` |

`atributy` **nesmí** mít `potreby` v povinných ani volitelných závislostech (cyklus: `potreby` budou chtít `atributy`).

Statické `Descriptor` u obou modulů, jako má `IdentityModule.Descriptor`.

### `OrganismDefinition` a fasáda

Vzor M01: druh drží sdílený neměnný objekt, jedinec na něj odkazuje, `Compose` z definice hlídá `ReferenceEquals`.

- Rozšiř `Load` o povinné `SpeciesAttributes` a volitelné `SpeciesAnatomy` (null, když druh nemá tělo).
- V seznamech deklarací musí být `atributy`. Deklarace `anatomie` je právě tehdy, když je zadána `SpeciesAnatomy` (nesoulad = chyba, znovu použij existující kódy / jasnou `InvalidModule` nebo `ModuleMismatch`).
- `Compose` z definice: `IAttributes` ukazuje na tentýž `SpeciesAttributes`; je-li `anatomie` přítomná, `IAnatomy` ukazuje na tentýž `SpeciesAnatomy`. Shodu objektu druhu řeš jako u `IIdentity.Species` (klidně stejný `SpeciesMismatch` s jasným hlášením, nebo jeden nový kód, pokud by se tím hlášení kazilo).
- Na `OrganismFacade` přidej skládání výsledného atributu (název anglicky, XML česky), např. `GetEffectiveAttributeBonus(AttributeId, int fatiguePenalty = 0)` (případně i hodnotu, pokud to bez nejednoznačnosti jde). Bez `potreby` je výchozí postih 0, výsledný bonus = základní bonus. Postih se **předává argumentem** (testy ho zadají synteticky); fasáda v M02 **nevytváří** modul `potreby` ani na něj nenavazuje. Pravidla inteligence (t1306u, t1307u) aplikuj tady, ne v `AttributesModule`.

### Pravidlo `SizeClass` (návrh v docs; meze A0 až C z docs, D a E provizorium)

Vezmi **maximum** z herních `HeightM` a `LengthM` a zařaď ho vůči horní mezi třídy. Hodnota **přesně na mezi patří do nižší třídy**:

| Třída | Horní mez | Interval (po pravidle meze) |
| --- | --- | --- |
| `A0` | 0,25 m | 0 &lt; x ≤ 0,25 |
| `A` | 1,5 m | 0,25 &lt; x ≤ 1,5 |
| `B` | 2 m | 1,5 &lt; x ≤ 2 |
| `C` | 3 m | 2 &lt; x ≤ 3 |
| `D` | 20 m (**provizorium**, v docs chybí) | 3 &lt; x ≤ 20 |
| `E` | bez horní meze (**provizorium**) | x &gt; 20 |

Meze `A0`, `A`, `B` a `C` jsou v docs (M02, `Spolecne.md`: „C do 3 m“). Horní mez `D` (20 m) a třída `E` v docs nejsou, viz bod 4 v sekci „Otevřené / rozhodnutí v kódu“.

Jedna čistá funkce (např. `SizeClassRules.FromGameDimensions(heightM, lengthM)`), použitá u druhu i u jedince. Žádné ruční zadání třídy, žádné tvrdé větve podle druhu.

### Tabulka bonusů (1–32; 0 u inteligence)

Platí pro každý atribut stejně. Bonus se neukládá.

| Stupeň | Bonus |
| --- | --- |
| 0 (jen inteligence) | −10 |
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
| 22 | +5 |
| 23–24 | +6 |
| 25–26 | +7 |
| 27–28 | +8 |
| 29–30 | +9 |
| 31–32 | +10 |

Stupně 21 i 22 dávají +5. Pro 33–40 tabulku **nedopočítávej** (starý návrh +11 až +14 je stažený).

## Validace

Neplatný vstup hodí výjimku už při vytvoření objektu (vzor `SpeciesIdentity` / `IdentityModule`): `ArgumentException` / `ArgumentOutOfRangeException`, hlášení česky, konkrétní.

- Rozměry a hmotnost: konečné číslo (`IsFinite`), ostře větší než 0. Je-li zadán rozsah min/max, musí `min ≤ max` a hodnota jedince (případně typická hodnota druhu) do něj musí padnout. Chybějící rozsah je v pořádku (člověk a skřet ho v testovacích datech nemají).
- Atribut: celé číslo. Mimo sadu druhu zakázán. U inteligence povoleno 0–32, u ostatních 1–32.
- **Provizorium (potvrdí Jan později):** hodnoty **33 až 40** validace **odmítne**, i když škála sahá do 40. Hlášení česky a srozumitelně, že stupeň 33–40 zatím není povolený, protože tabulka bonusů je potvrzená jen do 32. Stejně odmítni &lt; 0, &gt; 40 a nulu u jiného atributu než inteligence.
- `SizeClass` nelze do konstruktoru předat ani přepsat.
- Záporné / NaN / nekonečno, null kolekce, atribut mimo enum: chyba.

## Testovací data pěti tvorů (jen testy, ne produkční kód)

Doplň `cs/Willage.Organism.Tests/ReferenceCreatures.cs`. Identita M01 zůstává. Nová anatomie a atributy jsou **pracovní testovací data** (návrh z docs `905221b` / tabulek M02), ne závazné herní hodnoty — stejně jako dnešní komentář u identity. V `cs/Willage.Organism` žádné `if (jeLaň)`, žádné konstanty druhů.

**Herní** výška a délka (sloupec „Herní měřítko“; simulace čte tento sloupec). **Reálná** hmotnost jedince ze sloupce „Testovací hodnota“. `SizeClass` v tabulce je očekávaný výsledek dopočtu, nezadávej ho ručně.

| Tvor | SpeciesId | HeightM | LengthM | MassKg jedince | MassKgMin–Max druhu | SizeClass | Atributy (hodnota) |
| --- | --- | --- | --- | --- | --- | --- | --- |
| laň | `jelen_evropsky` | 1,1 | 1,4 | 120 | 63–240 | A (max 1,4) | Sil 14, Obr 15, Odo 12, Int 1 |
| zajíc | `zajic_polni` | 0,35 | 0,5 | 4,0 | 2–5 | A (max 0,5) | 3, 17, 6, 1 |
| vlk | `vlk_obecny` | 0,8 | 1,1 | 30 | 12–80 | A (max 1,1) | 12, 15, 10, 1 |
| člověk Tomáš | `clovek` | 1,75 | 0,5 (hloubka) | 81 | nevyplněno | B (max 1,75) | 11, 11, 11, 12, Cha 10, Vzh 10 |
| skřet Grak | `skret` | 1,25 | 0,4 (hloubka) | 70 | nevyplněno | A (max 1,25) | 9, 11, 8, 4, Cha 3, Vzh 3 |

Očekávané bonusy: laň +1, +2, 0, −5; zajíc −4, +3, −2, −5; vlk 0, +2, 0, −5; Tomáš všechny 0; Grak −1, 0, −1, −3, −4, −4.

`HeightMMin` / `HeightMMax` v testovacích datech **nevyplňuj**: čísla v závorkách u výšky v docs jsou reálné rozsahy, ale uložená výška je herní (viz otevřené otázky).

Podklady mimo repo (jen reference, do klienta je nekopíruj): `mechaniky/organismus-m02-bodymetrics-realne.md` (Willage-source) a `m02/bodymetrics-herni-meritko.md` (Game Art Director). Závazné pro kód jsou tabulky v M02 docs.

## Testy, které přidej

Nový soubor (např. `AnatomyTests.cs`, `AttributesTests.cs`), zapoj do `Program.cs`. Konkrétní případy:

1. Pět tvorů: herní rozměry, hmotnost, dopočtená `SizeClass`, sada atributů, hodnoty a bonusy přesně podle tabulky výše. Laň, zajíc a vlk **nemají** Charisma ani Appearance (dotaz i pokus o zadání selže). Tomáš a Grak mají všech šest.
2. Hranice `SizeClass`: 0,25 → A0; těsně nad 0,25 → A; 1,5 → A; těsně nad 1,5 → B; 2 → B; těsně nad 2 → C; 3 → C. Provizorium (test pojmenuj jako test provizoria, ne odsouhlaseného pravidla): těsně nad 3 → D; 20 → D; těsně nad 20 → E. Stejný výsledek z druhu i z jedince. Člověk 1,75 → B, skřet 1,25 → A.
3. Validace 33–40: 32 projde (bonus +10), 33, 40 i 41 u kteréhokoli atributu selže; hlášení zmiňuje provizorium / chybějící tabulku do 40. Inteligence 0 projde (bonus −10), síla 0 selže, inteligence −1 selže.
4. Zvíře bez Charisma/Appearance a humanoid s nimi (bod 1). Pokus dát lani Charisma nebo člověku vynechat Vzhled selže.
5. Pravidlo zápisu vlastníkem: `OwnerOf` klíčů atributů je `atributy`, klíčů rozměrů `anatomie`. `CanWrite` / `EnsureCanWrite` cizímu modulu (třeba zkušební `potreby`) zápis zakáže. `SizeClass` nemá vlastníka jako uložená hodnota.
6. Únava přes fasádu, ne závislost: `AttributesModule.RequiredDependencies` / `OptionalDependencies` neobsahuje `potreby`. Entita s `identita` + `atributy` (bez `potreby`) se složí; `GetEffectiveAttributeBonus` bez postihu = základní bonus. Se syntetickým postihem se výsledný bonus na fasádě sníží, modul `atributy` pořád vrací stejný základ a bonus z tabulky. Tvor s inteligencí ≤ 2: postih inteligenci nesníží. Tvor s vyšší inteligencí: platný postih se odečte; podlaha „inteligence nikdy pod 2“ viz rozhodnutí v kódu.
7. `anatomie` je volitelná: sliz (nebo jiná entita) s `identita` + `atributy` bez `anatomie` projde. Sada bez `atributy` selže na `MissingAttributes`. Sada bez `identita` dál selže na `MissingIdentity`.
8. `OrganismDefinition.Load` / `Compose`: shoda objektu druhu u atributů (a anatomie, je-li); `ModuleMismatch` při jiné kadenci nebo závislostech; druh s `anatomie` v deklaraci, ale bez `SpeciesAnatomy` (a naopak), selže.
9. Validace rozměrů: nula, záporno, NaN; hmotnost jedince mimo rozsah druhu.
10. Existující testy M01 a fasády zůstanou zelené po úpravě helperů o povinné `atributy`.

Žádná logika „jen pro tento testovací druh“ v produkčním kódu.

## Kritérium hotovo

- `dotnet run -c Release --project cs/Willage.Organism.Tests` je zelené.
- `dotnet run -c Release --project cs/Willage.Gen.Testy` je zelené (Organism nepoužívá, ale nesmí se nic rozbít; test G-4 `ZrusVse` je občas flaky — při jediném selhání spusť znovu, viz AGENTS.md).
- Testy pusť lokálně na VM. Žádné GitHub Actions ani CI.
- `cs/Willage.Organism/README.md` popisuje M02 (povinné `atributy`, volitelná `anatomie`, dopočtená `SizeClass`, fasáda, provizorium 33–40, testovací data).
- XML dokumentace česky, bez „TODO“ záplat a bez dočasných hacků.
- Práce jen na větvi `organismus-m02-anatomie-atributy`; nemergeuj, nepushuj na `main`.

## Povinná pravidla pro agenta

- Nejdřív prostuduj existující kód M01 a znovu ho použij (kontrakt, fasáda, `ComposeError`, testovací běžec `T`, styl validace).
- Identifikátory a testy anglicky; XML dokumentace, hlášení výjimek a README česky; Id modulů z docs (`anatomie`, `atributy`, `identita`) jsou data, nepřekládají se.
- net9.0, bez Godotu, bez NuGet v `Willage.Organism`.
- Žádné GitHub Actions ani CI; testy jen lokálně.
- Nemergeuj, nepushuj na `main`, pracuj jen na `organismus-m02-anatomie-atributy`.
- Žádná zalogovaná větev podle druhu, žádné magické konstanty pěti tvorů v produkčním kódu.
- Produktová rozhodnutí nevymýšlej; nejasnosti z docs zapiš do README jako otevřené a drž se sekce níže.

## Otevřené / rozhodnutí v kódu

V docs zůstává otevřené. V kódu z toho udělej jen tohle (a v README to pojmenuj):

1. **Pracovní id** polí a atributů (`HeightM`, `AttributeBaseline`, `Strength` … `Appearance`, klíče `strength` …) jsou v docs návrh. Použij je konzistentně s M01; nepřekládej je na `Agility` / `Constitution` ani na historická id `sila` / `obratnost` v názvech typů.
2. **Povinnost `anatomie`** není odsouhlasená → modul je volitelný. **Povinnost `atributy`** je odsouhlasená → `MissingAttributes` v grafu modulů.
3. **Závislost obou modulů na `identita`** a **kadence `Event`** jsou návrh → v této verzi platí (tabulka výše). Až Jan rozhodne jinak, změní se deklarace, ne rozhraní.
4. **Pravidlo `SizeClass`** je návrh → implementuj podle tabulky v docs (mez patří nižší třídě). V tabulce „SizeClass u pěti tvorů“ je u vlka text „1,1 m (výška i délka)“, přitom herní výška je 0,8 m a délka 1,1 m; v kódu ber `max(0,8; 1,1) = 1,1` → A (výsledek v tabulce sedí).
   **Mez `D` = 20 m a třída `E` nad 20 m jsou provizorium:** docs dávají meze jen pro A0, A, B a C. Implementuj je jako jednu pojmenovanou konstantu, v README je uveď jako otevřené (chybí hodnota v docs, čeká na Jana) a testy hranice 20 m označ jako testy provizoria. Pět referenčních tvorů se tím nemění (všichni jsou A nebo B).
5. **`HeightMMin` / `HeightMMax`:** v BodyMetrics jsou u tvorů reálné rozsahy, ale výška je herní. V testovacích datech je nevyplňuj, dokud docs nedají herní rozsah.
6. **Hodnoty atributů pěti tvorů** čekají na potvrzení → jen `ReferenceCreatures`, ne produkční kód.
7. **Bonus 33–40** čeká na Jana → validace hodnoty odmítne (provizorium, jasné české hlášení). Až bude tabulka, validace se povolí; nehádej +11 až +14.
8. **„Inteligence nikdy pod 2“** (t1306u) při odečtu od *bonusu*: v kódu clampuj výsledný bonus inteligence tak, aby neklesl pod bonus stupně 2 (−4), a tvorům se základní inteligencí ≤ 2 postih k inteligenci vůbec neaplikuj. Převod postihu zpět na stupeň (10–12 mají stejný bonus) v M02 nedělej. Kdyby M03 pravidlo upřesnilo, upraví se jen fasáda.
9. Katalog štítků, stárnutí, JSON a `IEntityStore` zůstávají otevřené jako v M01; neřeš je.
10. První verze modulů může být po vytvoření neměnná (jako `IdentityModule`). Mutace základu (trénink) přijde později a půjde jen přes vlastníka.

## Oprava zmínek v M01 (KontrolBot)

`Sex` i škála vzácnosti `Common` / `Uncommon` / `Rare` jsou **Odsouhlaseno 2026-12-06** (dávka M02). V `cs/Willage.Organism/README.md`, v XML u `Sex` a `SpeciesRarity` a v popiscích testů („pracovní enum“, „škála čeká na potvrzení“) tyto formulace přepiš: hodnoty jsou odsouhlasené, nejsou pracovní. `DangerLevel` tím neměň (konečné hodnoty v docs stále čekají). Potravní hladina 1–4 je taky odsouhlasená; pokud README u ní ještě píše „návrh škály“, oprav to stejně.
