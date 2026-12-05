# PROP: sim-rozhodovani — utility skóre potřeb, seznam zájmu, whitelist/blacklist, příležitost cestou, střídané přepočty

Větev `sim-rozhodovani` (ze `sim-prostor` `cc70ec2`). **Stav: hotovo (viz Výsledky).** Krok 5 z [plánu implementace jádra](PLAN_IMPLEMENTACE_JADRA.md); navazuje na [PROP sim-prostor](PROP_SIM_PROSTOR.md). Datum: 2026-12-05. Jan t1269u: výšková cache se předehřívá jednou při načtení scény (zapsáno v PROP sim-prostor). Bez Godotu, bez NuGet, `Willage.Sim` bez reference na `Willage.Gen`.

Význam parametrů je v dokumentaci, kód ho nepřepisuje: [všímavost – seznamy a seznam zájmu](../Spolecne/Vsimavost_PARAMETRY.md#seznamy), [živočichové](../Zivocichove/_PARAMETRY.md). Dokumentace záměrně **nemá čísla** (váhy, prahy, délka krátké věci). Proto kód **neobsahuje žádné číslo druhu**; všechna čísla jsou v JSON profilu. Testy používají **vymyšlené testovací druhy** (`test_*`) a hodnoty v `cs/Willage.Sim.Testy/Data/profily_test/`, ne profily laně, vlka a zajíce (ty přijdou v kroku `sim-zver` s čísly od Jana).

## Cíl

1. **Profily druhů z JSON** (`Willage.Sim.Profily`): `ProfilDruhu`, `KatalogProfilu`, načítání a kontrola. Rozhodování je **konfigurace profilu, ne strom v jádru**.
2. **Seznamy** (`Willage.Sim.Rozhodovani`): whitelist / blacklist ve dvou vrstvách (pravidlo druhu nebo role z profilu a výjimky pro konkrétní jedince v `SeznamyKomponenta`) → `Vztah` (`Bezpeci` / `Ohrozeni` / `Nezarazeny`).
3. **Záměr** (`ZamerKomponenta`): co entita právě chce a k čemu. **Oddělení záměru a vykonání:** tento krok jen volí a zapisuje záměr; vykonání (pít, jíst, honit) přijde v `sim-cinnosti`.
4. **Utility skóre** činností podle potřeb a **seznam zájmu** s prioritou *síla potřeby × hodnota cíle × faktor vzdálenosti* (Jan t1256; **vzorec schválen, Jan t1270u, 2026-12-05**; čísla v profilu).
5. **Příležitost cestou:** krátká věc se vyřídí, pokud hlavní cíl nespěchá; rozdělaný hlavní cíl si entita pamatuje a vrátí se k němu, nebo ho při změně priorit odloží či zahodí.
6. **`RozhodovaniSystem`**: přepočet **střídaně**, ne všech v jednom tiku (kruhově, s naléhavostí a stropem na tik). Entita označená `JeHracovaPostava` se nepřepočítává nikdy.
7. **Měření:** cena jednoho přepočtu, tik s N = 200 a 1 000 entitami (střídaně a pro srovnání všichni v každém tiku).

**Mimo rozsah (nepřidávat):** vnímání a ukazatel podezření (`sim-vsimavost`, kandidáti se tu berou podle poloměru hledání z mřížky), paměť posouvající jedince mezi seznamy (`sim-pamet`), pohyb a vykonání činností (`sim-cinnosti`), stádovost a nebezpečnost skupiny (`sim-stadovost`), profily laně, vlka a zajíce s čísly (`sim-zver`), cesty a hledání cesty.

## Návrh (C# v `Willage.Sim`)

### Profil druhu (`Willage.Sim.Profily`)

```csharp
public sealed record ProfilDruhu                         // záznam načtený z JSON, po načtení neměnný
{
    public required string Druh { get; init; }           // shoduje se s id v docs/Resources, např. "jelen_evropsky"; v testech "test_dravec"
    public double PolomerHledaniM { get; init; }          // dosah, ve kterém hledá cíle a hrozby v mřížce (později ho nahradí vnímání)
    public double PolovicniVzdalenostM { get; init; }     // vzdálenost, ve které faktor vzdálenosti klesne na 0,5
    public double Hystereze { get; init; }                // o kolik musí nový kandidát přebít současný záměr
    public double PrahSpechu { get; init; }               // skóre hlavního záměru ≥ práh → "spěchá", příležitost cestou se nebere
    public double PrahPrilezitosti { get; init; }         // minimální skóre krátké věci, aby se vyplatilo ji vzít
    public double PrahZahozeni { get; init; }             // odložený záměr s nižším skóre se zahodí
    public double KratkaVecMaxS { get; init; }            // délka "krátké věci" v herních sekundách (parametr, číslo doplní Jan)
    public string ReakceOhrozeni { get; init; } = "utikat"; // činnost, kterou vyvolá protějšek na blacklistu
    public double VahaOhrozeni { get; init; }             // skóre hrozby = VahaOhrozeni × faktor vzdálenosti
    public IReadOnlyList<string> Whitelist { get; init; } // druhy nebo role, na které reaguje klidem
    public IReadOnlyList<string> Blacklist { get; init; } // druhy nebo role, na které reaguje ohrožením
    public IReadOnlyList<PravidloCinnosti> Cinnosti { get; init; }   // činnosti bez cíle: odpočinek, spánek, procházení, zástupná práce
    public IReadOnlyList<PravidloZajmu> Zajmy { get; init; }         // seznam zájmu: čeho si všímá podle potřeby
}

public sealed record PravidloCinnosti(string Cinnost, DruhPotreby? Potreba, double Zaklad, double Vaha, bool Kratka);
// skóre = Zaklad + Vaha × SilaPotreby(potreba); bez potřeby jen Zaklad (zástupná práce má jen Zaklad > 0)

public sealed record PravidloZajmu(string Cinnost, DruhPotreby Potreba, string Cil, double Hodnota, bool Kratka);
// Cil = druh nebo role protějšku; skóre = SilaPotreby(potreba) × Hodnota × FaktorVzdalenosti(d)

public sealed class KatalogProfilu                       // slovník druh → profil, bez statického stavu
{
    public static KatalogProfilu Prazdny { get; }
    public ProfilDruhu? Najdi(string druh);
    public ProfilDruhu Vezmi(string druh);                // chybí → KeyNotFoundException s názvem druhu
    public int Pocet { get; }
    public static KatalogProfilu ZeJson(string json);                // jeden profil (objekt) nebo pole profilů
    public static KatalogProfilu ZeSlozky(string cesta);             // všechny *.json ve složce, seřazeno podle názvu souboru
}
```

JSON: názvy vlastností česky v `camelCase` (`druh`, `polomerHledaniM`, `cinnosti`, `zajmy`, `whitelist`, `blacklist`, …); potřeby jako text `hlad` / `zizen` / `unava` / `stres` (bez ohledu na velikost písmen). Čte `System.Text.Json` (součást .NET, ne NuGet). **Kontrola při načtení** (`InvalidDataException` s názvem druhu a polem): prázdný `druh`, duplicitní druh v katalogu, záporné nebo ne-konečné číslo, `polovicniVzdalenostM` ≤ 0, neznámá potřeba, prázdná činnost nebo cíl, neznámá vlastnost v JSON (překlep se nesmí tiše ignorovat), špatný typ pole (číslo místo textu, text místo pole, …; nic se tiše nenahrazuje výchozí hodnotou), nevalidní JSON (zabalený do `InvalidDataException`, u složky se jménem souboru). Chybějící volitelné pole = výchozí hodnota z C# záznamu.

### Seznamy a vztah (`Willage.Sim.Rozhodovani`)

```csharp
public enum Vztah { Nezarazeny, Bezpeci, Ohrozeni }

public struct SeznamyKomponenta : IKomponenta            // výjimky pro jedince (druhá vrstva); měnit přes ref
{
    public HashSet<EntitaId>? Whitelist;
    public HashSet<EntitaId>? Blacklist;
    public void PridejDoWhitelistu(EntitaId id);          // vytvoří množinu líně; id musí být platné
    public void PridejDoBlacklistu(EntitaId id);
}

public static class Seznamy
{
    // 1) výjimka jedince: blacklist jedince → Ohrozeni, jinak whitelist jedince → Bezpeci (blacklist vyhrává při shodě v téže vrstvě)
    // 2) jinak pravidlo druhu: Druh nebo Role protějšku v profil.Blacklist → Ohrozeni, jinak v profil.Whitelist → Bezpeci
    // 3) jinak Nezarazeny. Porovnání textu bez ohledu na velikost písmen (ordinal ignore case).
    public static Vztah VztahK(ProfilDruhu profil, SeznamyKomponenta? jedinci, EntitaId protejsek, IdentitaKomponenta identitaProtejsku);
}
```

Výjimka jedince tedy přebíjí pravidlo druhu (např. lovec má na whitelistu jednoho konkrétního vlka, přestože vlk jako druh je na blacklistu). `Nezarazeny` se tu chová jako běžný kandidát; **obezřetnost** (zrychlené plnění podezření) je věcí všímavosti (`sim-vsimavost`).

### Užitek (`Willage.Sim.Rozhodovani.Uzitek`, čisté funkce)

```csharp
public static class Uzitek
{
    public static double SilaPotreby(float potreba) => Math.Clamp(potreba / 100.0, 0, 1);              // 0–100 → 0–1
    public static double FaktorVzdalenosti(double vzdalenostM, double polovicniM) => 1.0 / (1.0 + vzdalenostM / polovicniM);   // 1 u nuly, 0,5 na polovicniM, klesá k 0
}
```

Obojí je **schváleno (Jan t1270u „potvrzuji“, 2026-12-05)**: lineární síla potřeby × hodnota cíle × hyperbolický faktor vzdálenosti, čísla v JSON profilech. Jde o dvě funkce na jednom místě, dají se vyměnit bez dotyku zbytku.

### Záměr a událost

```csharp
public struct ZamerKomponenta : IKomponenta               // měnit přes ref
{
    public string Cinnost;               // "" = žádný záměr
    public EntitaId Cil;                 // Zadna = činnost bez cíle
    public double Skore;                 // skóre při posledním přepočtu
    public double ZacatekHerniS;         // herní čas, kdy záměr začal
    public bool JePrilezitost;           // záměr je krátká věc vzatá cestou
    public bool Hotovo;                  // nastaví vykonavatel (sim-cinnosti) nebo test; vyvolá přepočet
    public bool Naleha;                  // kdokoli (vnímání později) nastaví; přepočet nejpozději v příštím průchodu
    public string OdlozenaCinnost;       // pamatovaný rozdělaný hlavní záměr ("" = nic)
    public EntitaId OdlozenyCil;
    public double OdlozeneSkore;
    public long PosledniPrepocetTik;
}

public sealed record UdalostZamerZmenen(Tick Kdy, EntitaId Entita, string Stara, string Nova, EntitaId Cil, ZduvodZmeny Zduvodneni)
    : Udalost(Kdy, Entita, Cil);
public enum ZduvodZmeny { Skore, Prilezitost, NavratKOdlozenemu, Hotovo, NeplatnyCil }
```

Událost se vydá **jen při změně** činnosti nebo cíle (ne při každém přepočtu), jde na sběrnici jako každá jiná (zdroj paměti později).

### Algoritmus přepočtu jedné entity (`HodnoceniZameru`, bez přístupu ke světu kromě předaných dat)

Vstup: profil, potřeby (chybí → všechny 0), **okolí** (kandidáti z mřížky v `PolomerHledaniM` bez sebe, každý jako `Soused(Id, Vztah, Druh, Role, VzdalenostM)`; vztah podle seznamů a vzdálenost se počítají **jednou na souseda**, ne jednou na pravidlo), aktuální `ZamerKomponenta`, herní čas. Výstup: nový stav `ZamerKomponenta` + zdůvodnění změny.

1. **Kandidáti.**
   - *Činnosti bez cíle:* každé `PravidloCinnosti` → kandidát se skóre `Zaklad + Vaha × SilaPotreby`.
   - *Zájem:* pro každého kandidáta z mřížky zjisti `Vztah`; `Bezpeci` se vynechá (whitelist = stálé bezpečí, ne cíl lovu), `Ohrozeni` nikdy není cílem zájmu. Pro každé `PravidloZajmu`, jehož `Cil` odpovídá druhu nebo roli protějšku: skóre `SilaPotreby × Hodnota × FaktorVzdalenosti(d)`. Z jednoho pravidla se bere **nejlepší** cíl.
   - *Hrozba:* je-li v dosahu aspoň jeden `Ohrozeni`, vznikne kandidát `ReakceOhrozeni` s cílem = **nejbližší** hrozba a skóre `VahaOhrozeni × FaktorVzdalenosti`.
   - Shoda skóre → deterministicky: pořadí v profilu (činnosti, pak zájmy, pak hrozba), u cílů nižší `EntitaId`. Kandidát se skóre ≤ 0 se nebere. Nic nevítězí → `Cinnost = ""`.
2. **Současný záměr se přepočítá** mezi kandidáty (stejná činnost a cíl); chybí-li (cíl už nedosažitelný, zrušená entita, potřeba klesla), jeho skóre je 0.
3. **Dokončení:** je-li `Hotovo` (nebo záměr je příležitost, která trvá déle než `KratkaVecMaxS`): jestli je odložený záměr platný (existuje cíl, přepočtené skóre ≥ `PrahZahozeni`), **vrátí se k němu** (`NavratKOdlozenemu`), jinak se vybere nejlepší kandidát (`Hotovo`).
4. **Příležitost cestou:** záměr není příležitost, **má rozdělaný hlavní záměr** (přepočtené skóre > 0; bez hlavního záměru není co odkládat, krátká věc je pak běžná volba), jeho skóre je < `PrahSpechu` (nespěchá) a existuje kandidát s `Kratka` a skóre ≥ `PrahPrilezitosti`, který není současným záměrem → hlavní záměr se uloží do odloženého, krátká věc se stane záměrem s `JePrilezitost` (`Prilezitost`). Spěchající hlavní cíl příležitost **neprojde**.
5. **Změna priorit:** nejlepší kandidát přebije současný záměr jen když `skore > soucasneSkore + Hystereze` (proti kmitání). Starý hlavní záměr se uloží do odloženého, pokud jeho přepočtené skóre ≥ `PrahZahozeni`, jinak se **zahodí** (`Skore`). Je-li současným záměrem příležitost a vyhraje cokoli (hrozba i lepší cíl), příležitost se **zahodí** (do odloženého se neukládá) a **odložený hlavní záměr zůstane**. Krátká věc, která vyhraje jako běžná volba, není příležitost (`JePrilezitost = false`).
6. **Neplatný cíl:** cíl záměru už neexistuje → bere se jako skóre 0 (viz bod 2) a změna má zdůvodnění `NeplatnyCil`.
7. Po přepočtu: `Naleha = false`, `Hotovo = false`, `PosledniPrepocetTik = tick`; událost jen při změně.

Odložený záměr je **jedno místo** (ne zásobník); to stačí pro „krátká věc cestou za hlavním cílem“ a je v rizicích níže.

### `RozhodovaniSystem : ISystem` a střídání

```csharp
public sealed record NastaveniRozhodovani
{
    public int PeriodaTiku { get; init; } = 10;         // každá entita se přepočte zhruba jednou za tolik tiků (10 tiků = 1 s při 10 Hz)
    public int MaxPrepoctuNaTik { get; init; }          // 0 = bez stropu; jinak tvrdý strop počtu přepočtů v jednom tiku
}
public sealed class RozhodovaniSystem(NastaveniRozhodovani? nastaveni = null) : ISystem
{
    public string Id => "rozhodovani";
    public long PrepoctuCelkem { get; }                 // pro testy a měření
    public int PrepoctuVPoslednimTiku { get; }
}
```

Průchod v jednom tiku:
1. Entity se `ZamerKomponenta`, bez `JeHracovaPostava`. Hráčova postava se **nepřepočítává nikdy**, ani při `Naleha`/`Hotovo`.
2. **Neplatný cíl:** jeden levný průchod (`Entity.Existuje(Cil)`) nastaví `Naleha` těm, jejichž cíl zanikl.
3. Nejdřív se přepočtou **naléhavé** (`Naleha` nebo `Hotovo`), v pořadí skladu; pak **kruhově** (kurzor, který se pamatuje mezi tiky) tolik entit, aby každá přišla na řadu zhruba jednou za `PeriodaTiku` (na tik `ceil(N / PeriodaTiku)` entit). Strop `MaxPrepoctuNaTik` platí pro obojí dohromady; naléhavé mají přednost, kruhové se přesunou na další tiky. Entita přepočtená v tomto tiku jako naléhavá se v kruhové části téhož tiku **nepočítá podruhé** (`PosledniPrepocetTik`).
4. Entita bez `PolohaKomponenta` nebo bez profilu v katalogu se přeskočí (není to chyba). Profil se hledá podle `IdentitaKomponenta.Druh`.
5. **Žádná alokace v ustáleném chodu:** opakovaně se používá jedna `List<EntitaId>` pro dotaz do mřížky a pracovní struktury; text činnosti se bere z profilu (stejná instance), neskládá se v tiku.
6. Determinismus: stejné vstupy a stejné `NastaveniRozhodovani` dají stejné záměry a stejné pořadí událostí.

`SvetSimulace` dostane `KatalogProfilu Profily` (nový nepovinný parametr konstruktoru `profily`, výchozí `KatalogProfilu.Prazdny`); systém ho čte ze světa.

### Soubory (krátké, česky, XML komentáře)

`Willage.Sim/Profily/`: `ProfilDruhu.cs`, `PravidloCinnosti.cs`, `PravidloZajmu.cs`, `KatalogProfilu.cs`, `NacitaniProfilu.cs` (JSON a kontrola). `Willage.Sim/Rozhodovani/`: `Vztah.cs`, `SeznamyKomponenta.cs`, `Seznamy.cs`, `Uzitek.cs`, `ZamerKomponenta.cs`, `UdalostZamerZmenen.cs`, `Soused.cs`, `KandidatZameru.cs`, `VysledekPrepocetu.cs`, `SestaveniKandidatu.cs`, `HodnoceniZameru.cs`, `NastaveniRozhodovani.cs`. `Willage.Sim/Systemy/RozhodovaniSystem.cs`. Testy: `TestyProfily.cs`, `TestyRozhodovani.cs`, `Data/profily_test/*.json` (kopírovat do výstupu, `--jen=PROFILY`, `--jen=ROZHODOVANI`).

## Testy (konzolový běžec, styl `T.Je`)

| Oblast | Co se ověří |
|---|---|
| profily | načtení objektu i pole; všechny pole se přenesou; potřeby bez ohledu na velikost písmen; výchozí hodnoty chybějících polí; každá kontrola (prázdný druh, duplicita, záporné, `NaN`/nekonečno nelze v JSON, `polovicniVzdalenostM` ≤ 0, neznámá potřeba, neznámá vlastnost, prázdná činnost/cíl, vadný JSON) vyhodí `InvalidDataException` s názvem druhu; `ZeSlozky` seřazeno podle názvu; testovací soubory ve složce se načtou |
| užitek | `SilaPotreby` 0/50/100 a ořez; `FaktorVzdalenosti` 1 v nule, 0,5 na polovičním, monotónně klesá |
| seznamy | blacklist jedince > whitelist jedince > blacklist druhu > whitelist druhu > nezařazený; shoda druhu přes roli; velikost písmen; blacklist vyhrává při shodě v téže vrstvě; výjimka jedince přebije pravidlo druhu |
| výběr činnosti | **při vysoké žízni a dostupném zdroji vyhraje pití nad zástupnou prací** (kritérium z plánu); bez zdroje v dosahu vyhraje zástupná práce; zdroj mimo `PolomerHledaniM` se nevidí; nízká žízeň → zástupná práce |
| priorita cíle | dva cíle téhož druhu: bližší vyhraje při stejné potřebě; vzdálenější s vyšší hodnotou vyhraje, když hodnota přebije faktor vzdálenosti; síla potřeby posouvá pořadí mezi hladem a žízní |
| seznamy v rozhodnutí | whitelistovaný protějšek se nestane cílem lovu; blacklistovaný vyvolá `ReakceOhrozeni` s cílem nejbližší hrozby; nezařazený je běžný kandidát; výjimka jedince změní rozhodnutí |
| příležitost cestou | nespěchající hlavní cíl + krátká věc v dosahu → krátká věc, hlavní odložen; po `Hotovo` návrat k hlavnímu; spěchající hlavní cíl příležitost nevezme; krátká věc po `KratkaVecMaxS` skončí sama; mezitím vyhraje hrozba → příležitost zahozena, odložený hlavní zůstane |
| změna priorit | hystereze: kandidát jen o málo lepší záměr nepřebije; o víc přebije; starý záměr s nízkým skóre se zahodí, s vyšším se odloží; neplatný cíl (zrušená entita) vyvolá přepočet a `NeplatnyCil` |
| události | `UdalostZamerZmenen` jen při změně, ne při každém přepočtu; správné `Stara`/`Nova`/`Cil`/zdůvodnění |
| střídání | **v jednom tiku neobslouží všechny**: N = 100, perioda 10 → po 1 tiku přepočteno ~10; po `PeriodaTiku` tiků každá právě jednou; `Naleha` a `Hotovo` předběhnou řadu; `MaxPrepoctuNaTik` se nepřekročí; kurzor se nezasekne při rušení entit |
| hráčova postava | `JeHracovaPostava` se nepřepočítá ani při `Naleha`/`Hotovo`/prázdném záměru; záměr zůstane beze změny |
| determinismus | dvě totožné scény po 200 tiků mají stejné záměry a stejnou posloupnost událostí |
| bez zbytečné práce | entita bez polohy nebo bez profilu se přeskočí bez výjimky; prázdný katalog nic nerozbije |
| závislosti | `Willage.Sim` dál neodkazuje na `Willage.Gen*` (existující test) |
| výkon | viz níže |

Testy se **nesmějí zesilovat tolerancemi do slabého stavu**: práh se v testu neuvolňuje, aby test prošel (viz Výkon).

## Výkon a rozpočet (odhad před kódem)

Jeden přepočet = dotaz v mřížce do poloměru (jednotky µs v kroku sim-prostor) + průchod kandidáty (~10–30 sousedů) × pár pravidel + výběr. **Odhad ≤ ~10 µs na přepočet.**

| Měření | Odhad | Práh v testu |
|---|---|---|
| jeden přepočet (průměr z 10 000, N = 1 000, v hustotě ~15 sousedů v dosahu) | ≤ 10 µs | < 20 µs |
| tik N = 200, `PeriodaTiku` 10 (ProstorSystem + RozhodovaniSystem) | ~0,3 ms | < 1 ms |
| tik N = 1 000, `PeriodaTiku` 10 | ~1 ms | < 2 ms |
| tik N = 1 000, `PeriodaTiku` 1 (všichni každý tik; jen pro srovnání) | ~10 ms | bez prahu, jen vypsat |
| alokace v ustáleném tiku (`GC.GetAllocatedBytesForCurrentThread`) | 0 B | ≤ 0 B v jádře přepočtu |

Pravidlo měření: tik se měří v Release, po zahřátí, nejlepší ze 3 × 1 000 tiků (jako v kroku sim-prostor). **Je-li měření 2× a víc horší než odhad, příčina se najde (profilování, počty dotazů, alokace, hash, kolize), neuvolňuje se práh a nepřisuzuje se „rozptylu“.** V kroku sim-prostor tak byla nalezena kolize hashů; ten postup platí i tady.

## Rizika a otevřené body

- **Jedno místo pro odložený záměr:** stačí pro „krátká věc cestou za hlavním cílem“; vnořené příležitosti (krátká věc během krátké věci) se neřetězí. Zásobník by přišel, kdyby ho scéna potřebovala.
- **Vzorec priority je schválený (Jan t1270u):** lineární síla potřeby × hodnota cíle × hyperbolický faktor vzdálenosti, čísla v profilu. Případná výměna = dvě funkce v `Uzitek`.
- **Kandidáti bez vnímání:** do `sim-vsimavost` vidí entita všechno v `PolomerHledaniM` (neviditelný plížící se vlk by byl vidět). Je to dočasné zjednodušení, nahradí ho průnik vstupů a výstupů.
- **Obezřetnost a paměť** (nezařazený, posun jedince mezi seznamy) tu nejsou; whitelist/blacklist jsou stabilní, jak určuje dokumentace.
- **Činnosti jsou jen řetězce z profilu:** jádro neví, co „pít“ je; to je cílem (rozhodování = konfigurace). Překlep v názvu činnosti odhalí až `sim-cinnosti`, proto se kontrola názvů činností z profilu přidá tam.
- **Profily druhů scény bez čísel:** laň, vlk a zajíc dostanou JSON v `sim-zver`; do té doby jen testovací druhy.
- **Hráčova postava:** systém ji přeskakuje; viditelnostní filtr přijde s Godotem, ne tady.

## Výsledky

Kód napsal `cursor-agent` (model `composer-2.5`, jeden headless běh, 8,1 min) na PC Utalag, revidoval a opravil Grok Bot. Testy: **box 5 293 + PC 5 294 kontrol, 0 chyb** (z toho profily 22, rozhodování 64; původní sady beze změny). Profily laně, vlka a zajíce záměrně nejsou (čísla od Jana, krok `sim-zver`); testy používají vymyšlené druhy `test_*`.

| Měření (Release, nejlepší z 3 × 1 000 tiků) | Odhad | Box | PC (Utalag) | Práh v testu |
|---|---|---|---|---|
| jeden přepočet (N = 1 000, průměr z 10 000) | ≤ 10 µs | 10,4 µs | 10,1 µs | < 20 µs |
| tik N = 200, `PeriodaTiku` 10 | ~0,3 ms | 0,067 ms | 0,072 ms | < 1 ms |
| tik N = 1 000, `PeriodaTiku` 10 | ~1 ms | 1,01 ms | 1,01 ms | < 2 ms |
| tik N = 1 000, `PeriodaTiku` 1 (všichni každý tik) | ~10 ms | 9,9 ms | 11,6 ms | bez prahu |
| alokace v ustáleném tiku | 0 B | 0 B | 0 B | ≤ 0 B |

Odhad N = 200 byl pesimistický (v řídké scéně je v dosahu málo sousedů). Při `PeriodaTiku` 10 vychází cena tiku ~1 ms na 1 000 entit, tedy čtvrtina rozpočtu 4 ms; všichni každý tik (10 ms) by rozpočet překročili, proto střídání. První měření agenta bylo 13–15 µs na přepočet a 1,3–1,5 ms na tik (méně než 2× nad odhadem, práh agent neuvolnil; příčinou byl vztah k sousedovi počítaný pro každé pravidlo znovu, viz níže).

**Revize kódu agenta (opraveno):**
- **Vztah k sousedovi se počítal pro každé pravidlo zvlášť** (průchod seznamů s porovnáním textů pro každého souseda × pravidlo + znovu pro hrozbu). Nově se vyhodnotí jednou na souseda (`Soused`), přepočet 15 → 10 µs, tik N = 1 000 1,46 → 1,01 ms.
- **Entita se v jednom tiku přepočítala dvakrát:** naléhavý přepočet vynuloval `Naleha`, takže ji hned znovu vzala kruhová část. Druhý průchod pak měnil záměr (např. okamžitě vrátil hlavní cíl po příležitosti). Opraveno přes `PosledniPrepocetTik`; test s mutací (bez opravy 2 a 3 přepočty místo 1 a 2).
- **Příležitost přepsala odložený hlavní záměr:** když příležitost přebil jiný než hrozbou lepší cíl, uložila se jako „odložená“ a hlavní záměr se ztratil (v PROP má zůstat). Příležitost se teď zahazuje a hlavní zůstává; test s mutací.
- **Krátká věc jako běžná volba se značila jako příležitost** (a po `KratkaVecMaxS` sama skončila); bez rozdělaného hlavního záměru se příležitost nebere vůbec.
- **Test hrozby při příležitosti byl prázdný** (`if (…) … else T.Je(true, …)`) a ještě v něm příležitost vypršela dřív než se zkontrolovala (tik = 6 herních sekund, `kratkaVecMaxS` 3). Přepsáno, tři další prázdné `T.Je(true, …)` nahrazeny kontrolou počtu přepočtů.
- **Načítání JSON mlčky ignorovalo špatné typy** (`reakceOhrozeni: 5`, `blacklist: "vlk"`, `kratka: "ano"`) a vadný JSON vyhazoval `JsonException`; teď `InvalidDataException` se jménem druhu a pole (a souboru). Společné čtení dokumentu pro `ZeJson` a `ZeSlozky`.
- `HodnoceniZameru.cs` (279 řádků, tři typy v jednom souboru) rozdělen na `SestaveniKandidatu`, `KandidatZameru`, `VysledekPrepocetu`, `Soused`.
- Změny agenta mimo rozsah, ponechány: `MericiCasuTiku.UkladaVzorky` (vypnutí ukládání vzorků pro měření alokací) a opakovaně použitý buffer v `MrizkaEntit.Odstran` (dřív nové pole při každém volání).

**Zbývá / poznámky:**
- Prahy a váhy v profilech jsou testovací; reálná čísla a vzorec priority čekají na Jana (viz rizika).
- Činnosti jsou řetězce z profilu; jejich existenci ověří `sim-cinnosti`.
- `PocetZpusobilnych` se počítá v každém tiku průchodem všech záměrů (~3 vyhledání na entitu, desítky µs při N = 1 000); při velkých N půjde cachovat.
