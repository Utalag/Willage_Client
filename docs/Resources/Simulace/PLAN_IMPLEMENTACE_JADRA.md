# PLAN: implementace programového jádra simulace

Stav: **plán s odpověďmi Jana na pět otázek** (t1258, t1260u; po schválení [PROP](PROP_SIMULACE_VESNICE.md)). Větev `sim-plan` z `simulace-vesnice` `cb3c4a6`. V tomto kroku se **nepíše produkční kód** — jen tento dokument a návrh signatur. Testy ani Actions se teď nespouštějí.

Citace `[n]` odkazují na [ZDROJE.md](../ZDROJE.md). Id modulů odpovídají [katalogu](../Spolecne/Moduly_PARAMETRY.md) a [popisu tvora](../Spolecne/Tvor_PARAMETRY.md).

## Co už v C# je (konvence, na které plán navazuje)

Řešení v `cs/` je čisté **.NET 9** (`net9.0`, `Nullable`, `ImplicitUsings`, `Deterministic`), **bez Godotu a bez zbytečných NuGet balíčků**. Česká jména typů a členů, krátké soubory s jednou odpovědností, XML komentáře.

| Projekt | Účel |
|---|---|
| `cs/Willage.Gen` | Jádro generátoru (algoritmy, data). Na Godot neodkazuje. |
| `cs/Willage.Gen.Api` | Fasáda: rozhraní, DTO a tenké služby nad jádrem. Vstup `GeneratorSveta`. |
| `cs/Willage.Gen.Nastroje` | Konzolové nástroje (`dotnet run -c Release -- …`). |
| `cs/Willage.Gen.Testy` | Konzolový běžec **bez xUnit / NUnit**: třída `T` (`T.Je`, `T.Blizko`, `T.Sekce`), spuštění `dotnet run -c Release --project cs/Willage.Gen.Testy`, výběr sady `--jen=…`, kód 0 při `T.Chyb == 0`. |

Godot se napojuje **až nad fasádou**: `godot-prototyp/scripts/cs/Jadro/WillageJadro.cs` drží `GeneratorSveta`, práci řadí do `FrontaPrace` a v adaptérech převádí DTO na `Variant` / textury. Logika generátoru v Godotu není.

Dotazy na terén už má fasáda generátoru (`IDotazySveta.Bod`, `Sloupec`). V dokumentaci prostředí je myšlenka `ITeren` (`VyskaV`, `JeNaPlose`). Simulace z toho bere jen úzké čtení povrchu, ne typy `Willage.Gen`.

## Rozhodnutí Jana (t1260u, 2026-12-05)

1. **Profily druhů jsou JSON** čtené do C# záznamů (stejný vzor jako katalog materiálů).
2. **Samostatný projekt `Willage.Sim.Gen`** pro adaptér terénu. Do prototypu stačí **jednoduchý jednodruhový terén** (jeden materiál); GEO rozhraní se zvažuje (viz níže).
3. **Herní den trvá 24 minut** reálného času (1 reálná minuta = 1 herní hodina), tedy poměr **60 herních sekund na reálnou**. Je to výchozí hodnota, poměr zůstává **nastavitelný**.
4. **Velikost buňky prostorové mřížky** nemá být nezávislé číslo, ale vycházet z GEO (viz níže).
5. **Hráčova postava:** teď jen **rozhraní**; filtr viditelnosti se doplní později spolu s Godotem (doporučení plánu přijato).

### Zjištění v GEO (`Willage.Gen`, `Willage.Gen.Api`)

| Co | Hodnota a místo |
|---|---|
| buňka | 0,25 m (`GeologyGridConstants.CellEdgeMillimetres` = 250) |
| segment | 32 × 32 buněk = **8 m** (`CellsPerSegmentEdge`, `SegmentEdgeMillimetres`); jednotka výpočtu a ukládání |
| blok / sloupec | **128 m** = 512 buněk (`BlockM`, `ColumnM`); 16 × 16 segmentů |
| hrubé mapy eroze a klimatu | **32 m** (`ParametryEroze.KrokM`, `MapaDto.KrokM`), ne buňky |
| pravidlo velikostí | velikosti jsou v buňkách mocniny 2; blok se dělí na segmenty beze zbytku ([sjednocení 1.1](../../sjednoceni/01-principy-a-vstupy.md)) |
| rozhraní povrchu v jádru | `IGeologie.Povrch(x, y)`, `MaterialPovrchu(x, y)`, sloupec materiálů, mince E82, nitro sopky (široké, geologické) |
| rozhraní fasády | `IDotazySveta.Bod(SouradniceQ16)` → `BodDto` (výška v m, materiál povrchu, **moře**, klima), `Sloupec`, `Rez`, `Mapa`; vodorovně **Q16** (2⁻¹⁶ m), metry jen na hranici fasády |
| vláknovost | fasáda **není** vláknově bezpečná (volající řadí volání do fronty) |

### Rozhraní terénu (**schváleno Janem, t1262u, 2026-12-05**)

**Neslučovat se stávajícím GEO rozhraním, ale zabalit ho.** `ITerenniPovrch` zůstane v `Willage.Sim` jako úzké vlastní rozhraní, tvarem blízké `BodDto`, a adaptér `Willage.Sim.Gen` ho implementuje nad `IDotazySveta.Bod`.

Důvody:

- `IGeologie` je široké a geologické (sloupce po buňkách, mince, sopky) a leží v `Willage.Gen`. Zdědit ho by znamenalo referenci na jádro generátoru, což PROP (t1253) výslovně nechtěl.
- `IDotazySveta` už je správná hranice: bez Godotu, s DTO, a **Q16 se převádí jen tam**. Adaptér to dělá za nás; `Willage.Sim` počítá v metrech (`double`).
- Simulaci stačí povrch: **výška, průchodnost a moře** (pro pohyb a vodu). Materiál povrchu (`MaterialPovrchu`) zatím nepotřebuje; jednodruhový terén se řeší testovacím a jednoduchým provedením rozhraní.
- Tvar kopíruje GEO (výška v metrech, příznak moře), takže pozdější napojení je triviální a rozhraní nevznikne „znovu vymyšlené“.

Důsledek: v kroku `sim-teren` se z `BodDto` vezme `PovrchM` a `More`; `JePruchodne` je zpočátku `!More` (sklon později). Volání adaptéru nesmí běžet souběžně s generátorem (fronta jako u `WillageJadro`).

### Velikost buňky mřížky (**schváleno Janem, t1262u, 2026-12-05**)

Mřížka vychází ze **segmentu GEO: 8 m** (násobek segmentu, nastavitelné: 8, 16, 32 m; vždy dělí blok 128 m beze zbytku). Důvody: je to už existující jednotka výpočtu a ukládání terénu, sedí do bloku 128 m (16 buněk na stranu), je to mocnina 2 v buňkách a pozdější načítání terénu po segmentech půjde zarovnat s indexem entit. Menší než segment (např. po buňkách 0,25 m) by byl zbytečně jemný pro dotazy v rádiusu; větší násobky jsou záložní volba, pokud měření ukáže, že dotazy v rádiusu zpomalují tik. Konstanta se v `Willage.Sim` **zrcadlí jako parametr** (výchozí 8 m), ne referencí na `GeologyGridConstants`.

## 1. Struktura projektů

Nové projekty vedle stávajících, stejné `net9.0` a stejné zvyklosti:

| Projekt | Účel | Závislosti |
|---|---|---|
| `cs/Willage.Sim` | Simulační jádro (hodiny, svět, entity, systémy, události). | žádné (ani Godot, ani `Willage.Gen`) |
| `cs/Willage.Sim.Testy` | Konzolový běžec ve stylu `Willage.Gen.Testy` (`T`, `dotnet run -c Release --project cs/Willage.Sim.Testy`). | `Willage.Sim`; falešný terén, ne generátor |
| `cs/Willage.Sim.Gen` | **Tenký adaptér** terénu (potvrzeno t1260u): implementuje `ITerenniPovrch` nad `IDotazySveta.Bod` z `Willage.Gen.Api`, převod metry ↔ Q16 jen tady. | `Willage.Sim` + `Willage.Gen.Api` |

`Willage.Sim` na typy `Willage.Gen` **nenavazuje**. Testy jádra adaptér nepotřebují. Nástroje nebo pozdější scéna na ostrově ho zapojí až v kroku `sim-teren`.

Složky v `Willage.Sim` (návrh, zrcadlí jádro / pipeline u Gen): `Jadro`, `Entity`, `Systemy`, `Udalosti`, `Prostor`, `Profily`. Jmenné prostory `Willage.Sim`, `Willage.Sim.Jadro`, …

## 2. Jádro

Jádro je infrastruktura tiku, ne chování zvěře.

- **Hodiny.** Pevný simulační tik **10 Hz** s možností nastavení. Reálný čas tiku a **zrychlený herní den** jsou oddělené. Výchozí den trvá **24 min** reálného času (1 reálná minuta = 1 herní hodina, poměr 60), poměr je nastavitelný. Jedno volání `SvetSimulace.Tik()` posune herní čas o `1 / frekvence` sekund krát poměr dne, vždy o jeden logický tik.
- **Svět simulace.** Drží hodiny, registr entit, sklady komponent, sběrnici, prostorovou mřížku, frontu systémů a měření. Jedna instance = jedna scéna. Není vláknově bezpečná (jako `GeneratorSveta`); volající řadí tiky za sebou.
- **Registr entit.** `EntitaId` je stabilní identifikátor. Entita je **sada zapojených modulů** (které komponenty má) a odkaz na profil druhu / archetypu. Žádný „fat object“ se vším chováním.
- **Sběrnice událostí.** Systémy v tiku nevynucují změny u cizích entit přímo. Vydají `Udalost`; odběratelé (potřeby, paměť, činnosti, stádovost) je zpracují ve stejném nebo následujícím tiku podle pravidla kroku. Událost je vstup do paměti.
- **Prostorová mřížka.** Index nad terénem (sousedství, dotazy v rádiusu, limit události, přepočet skupin). Není to abstraktní svět. Velikost buňky vychází ze segmentu GEO (8 m, násobek nastavitelný; viz Rozhodnutí výše).
- **Plánovač rozhodnutí.** V jednom tiku se přepočítá jen podmnožina entit (kruhově nebo podle naléhavosti). Ostatní drží platný záměr.
- **Rozpočet a měření.** Každý tik zapíše průměr, medián, maximum a podíl tiků nad 4 ms (cíl z PROP: **2–4 ms** v průměru). Měření je v jádru od kroku `sim-hodiny`, ne až u plné scény.

Návrh vstupu tiku (ne kód k zkopírování do projektu v tomto kroku):

```csharp
namespace Willage.Sim.Jadro;

public sealed class SvetSimulace
{
    public Hodiny Hodiny { get; }
    public RegistrEntit Entity { get; }
    public SberniceUdalosti Udalosti { get; }
    public ITerenniPovrch Teren { get; }
    public MericiCasuTiku Merici { get; }

    public Tick Tik();
}

public sealed class Hodiny
{
    public double FrekvenceHz { get; init; } // výchozí 10
    public double PomerDne { get; set; }     // herní sekundy na reálnou sekundu; výchozí 60 (den = 24 min)
    public Tick Dalsi();
}

public readonly record struct Tick(long Poradi, double HerniSekundy, TimeSpan RealnyCasTiku);

public interface ITerenniPovrch
{
    double VyskaV(double x, double z);
    bool JePruchodne(double x, double z);
}
```

## 3. Model entity a přístup

**Rozhodnutí plánu: komponenty s daty a systémy** (lehký styl ECS), **bez ECS frameworku a bez NuGet**.

Entita je `EntitaId` plus uložené komponenty modulů. Chování je ve **systémech**, které v tiku (nebo ve střídání) procházejí jen relevantní entity. Profily druhů říkají, které komponenty se založí a s jakými výchozími hodnotami.

Proč ne objektové moduly (každá entita má seznam objektů s daty i chováním):

- Katalog už skládá tvora z **modulů a konfigurace**, ne z dědičné hierarchie. Systémy to kopírují přímo.
- První scéna je malá, strop k měření je řádově 100–200 entit (všímavost, cesty, skupiny). Hromadný průchod daty a prostorový index jsou tu přirozenější než zpráva „každé entitě, ať se rozhodne“.
- Janova zásada, že **kód není monolit**: nový modul = nová komponenta + systém + testy, jádro tiku se nemění. Objekt s balíkem modulů by snadno ztloustl.
- Střídání rozhodnutí, fronta cest a přepočet skupin jednou za vteřinu jsou úlohy plánovače světa, ne jednotlivé instance.

Proč ne těžký ECS (generátory kódu, sdílené frameworky): v `cs/` se frameworky nezavádějí, když stačí vlastní krátké typy. Sklady komponent budou obyčejné C# třídy.

```csharp
namespace Willage.Sim.Entity;

public readonly record struct EntitaId(int Hodnota);

/// <summary>Značka datového bloku jednoho modulu (bez chování).</summary>
public interface IKomponenta { }

public interface ISkladKomponent<T> where T : struct, IKomponenta
{
    bool Ma(EntitaId id);
    ref T Vezmi(EntitaId id);
    void Pridej(EntitaId id, in T data);
    void Odeber(EntitaId id);
}

public interface ISystem
{
    string Id { get; }
    void Tik(SvetSimulace svet, Tick tick);
}

namespace Willage.Sim.Udalosti;

public abstract record Udalost(Tick Kdy, EntitaId? Zdroj, EntitaId? Cil);

public sealed class SberniceUdalosti
{
    public void Vydaj(Udalost u) { }
    public IReadOnlyList<Udalost> ZaAktualniTik() => Array.Empty<Udalost>();
}
```

`struct` u komponent je návrh kvůli uložení; kde bude odkaz (seznam vzpomínek), může být `class`. To se doladí v `sim-entity`, ne teď.

## 4. Moduly první vlny a jejich data

Každý modul z katalogu má **komponentu** (data) a typicky **systém** (chování). Hráčova postava dostane stejné komponenty vnímání, seznamů, pohybu a potřeb, ale **systém `rozhodovani` se u ní nespouští**. Viditelnost pro hráče čte jen to, co postava herně zjistila (entita pod prahem „zjištěno“ se nezobrazí, ani v deníku tiku jako viděná).

| Modul (katalog) | Data (návrh komponenty) | Systém |
|---|---|---|
| `casovani` | není u entity; hodiny jsou infrastruktura světa | `Hodiny` |
| `identita` | `Id`, druh, role, jméno, zda je hráčova postava | registr entit |
| `potreby` | stavy 0–100: hlad, žízeň, únava, stres / strach | růst a uspokojení z událostí |
| `povaha_rysy` | povaha, hrubé rysy z profilu | vstup do rozhodování a útěku |
| `rozhodovani` | aktuální záměr, naposledy počítané skóre, zda čeká na střídání | utility, střídání; **ne u hráče** |
| `cinnosti` | probíhající činnost (pastva, spánek, práce, lov, útěk, …) | vykonání záměru |
| `pohyb` | poloha, cíl, úsek cesty, blokace | krok po terénu, fronta a mezipaměť cest |
| `vnimani` | výstupy (pach, zvuk, viditelnost), vstupy (čich, sluch, výseč zraku), ukazatel podezření, pasivní / aktivní | překrytí, vítr, síla podle hloubky |
| seznamy (u `vnimani`) | whitelist, blacklist, seznam zájmu s prioritami (aktivní / neaktivní) | reakce; příležitost cestou |
| `pamet` | vztahy −100…+100 u potkaných, krátké vzpomínky | zápis z událostí, posun mezi seznamy |
| `socialni_vazby` / stádovost | dočasné `SkupinaId`, lokální bonus, členové v rádiusu | vznik a rozpad, nebezpečnost skupiny, poplach |
| lov (činnost, ne plný `boj`) | fáze (plížení, honička, dostižení), cíl kořisti | po dostižení jen **smrt, nebo útěk živá** |

Čísla rádiusů, prahů a vah do plánu nepatří; doplní se jako parametry profilu až v implementačních krocích, bez vymýšlení hodnot v tomto dokumentu.

## 5. Data druhů a archetypů

Zdroj pravdy pro význam parametrů zůstává v `docs/Resources` (živočichové, NPC, stádovost, všímavost). Kód nemá ty texty přepisovat do souběžného modelu.

**Rozhodnuto (t1260u): JSON.** Profily ve složce dat simulace (např. `cs/Willage.Sim/Data/profily/`, kopírované do výstupu testů jako u katalogu materiálů), čtené do C# záznamů. Id druhu se shodují s dokumentací (`jelen_evropsky` jako laň, `zajic_polni`, `vlk_obecny`, profil humanoida / NPC). Archetyp (`bylozravec`, `dravec`, `npc`) odkazuje na sadu modulů z katalogu; druh doplní výchozí stavy, seznamy a stádovost.

Proč JSON, ne jen konstanty v C#: katalog materiálů už takhle funguje, profily půjde ladit bez překladu celé knihovny a půjde je později porovnat s dokumentací. Čistě C# profily se nepoužijí.

V první vlně stačí čtyři profily scény (skupinka laní z `jelen_evropsky`, zajíc, vlk, 2–3 NPC). Dobytek a kur se nepřidávají. Hodnoty, které dokumentace ještě nemá jako číslo, v JSON zůstanou prázdné nebo jako slovní enum, dokud je Jan nedoplní.

## 6. Pořadí kroků

Každý krok má **vlastní větev** z předchozí (malé commity, do `main` až po schválení, sloučení přes Willage-backend). Testy jsou konzolový běžec `Willage.Sim.Testy` (`T.Je`, …), spuštění `dotnet run -c Release --project cs/Willage.Sim.Testy` (případně `--jen=…`). Měření času tiku je povinné už od kroku 1.

| Větev | Dodá se | Testy | Hotovo, když |
|---|---|---|---|
| `sim-hodiny` | Projekty `Willage.Sim` a `Willage.Sim.Testy`, hodiny 10 Hz s nastavením, zrychlený den (výchozí 24 min = poměr 60, nastavitelný), `SvetSimulace.Tik`, měření (průměr, medián, max, podíl nad 4 ms). Bez chování. | Tik posune herní čas podle frekvence a poměru; stejný počet tiků dá stejný herní čas; prázdný svět se změří. | Prázdný tik je hluboko pod 4 ms; hodiny jdou nastavit; měření se vypíše. |
| `sim-entity` | `EntitaId`, sklady komponent, založení entity z profilu (zatím i ručně), identita, potřeby 0–100, povaha. | Přidání a odebrání komponenty; potřeby se drží v rozsahu; dvě entity se nepletou. | Entita je sada modulů, ne souběžný objektový model. |
| `sim-teren` | `ITerenniPovrch`, falešný terén v testech, projekt `Willage.Sim.Gen` (adaptér na `IDotazySveta`). `Willage.Sim` pořád bez reference na Gen. | Falešný povrch vrací výšku a průchodnost; adaptér se zkouší jen jako volitelná sekce / nástroj, ne jako nutná závislost testů jádra. | Simulace čte terén jen přes rozhraní. |
| `sim-prostor` | Poloha na terénu, mřížka jako index, jednoduchý krok, fronta a mezipaměť cest, sběrnice událostí. | Entita dojde k cíli po průchodném terénu; při blokaci ustoupí nebo čeká; událost se doručí odběrateli; měření tiku s několika pohybujícími se entitami. | Pohyb a události běží na terénu; čas tiku je změřený. |
| `sim-rozhodovani` | Utility skóre, střídání rozhodnutí, oddělení záměru a vykonání. U entity označené jako hráčova postava se systém nespouští. | Při vysoké žízni a dostupném zdroji vyhraje pití nad zástupnou prací; hráčova postava záměr sama od sebe nezmění; střídání neobslouží všechny v jednom tiku. | Rozhodování je konfigurace profilu, ne strom v jádru. |
| `sim-cinnosti` | Činnosti pít, jíst, spát, procházet, zástupná práce; zjednodušený lov (plížení, honička, dostižení). Při dostižení jen smrt, nebo útěk živá. | Činnost zanechá událost (napil se, ulovil, unikl); po dostižení je právě jeden z výsledků smrt / útěk; plný souboj se nepočítá. | Lov má efekt bez bloku `boj`. |
| `sim-npc` | 2–3 NPC z profilu humanoida, potřeby, cíl, lehký rozvrh. | NPC přes herní den řeší hlad/žízeň, když je zdroj; měření tiku scény s NPC. | Malá vesnická část scény žije z potřeb. |
| `sim-zver` | Profily laně, zajíce a vlka; pastva, útěk, přiblížení hladového vlka. Bez dobytka. | Tři druhy se založí z profilů; hladový vlk jde za kořistí podle zájmu; měření. | Zvěř používá stejné jádro jako NPC. |
| `sim-pamet` | Vztahy a krátké vzpomínky z událostí; posun jedince mezi seznamy. | Událost založí vzpomínku a posune vztah; náklonnost / strach změní zařazení v seznamech. | Paměť je tenká a napojená na sběrnici. |
| `sim-vsimavost` | Vstupy a výstupy, překrytí, síla podle hloubky, vítr, podezření, tři seznamy, priority a příležitost cestou. Filtr viditelnosti hráče. | Bez překrytí není podnět; hlubší překrytí plní podezření víc; whitelist neplní podezření; neviděná entita není ve výstupu pro hráče. | Všímavost řídí reakce, ne druhý svět. |
| `sim-stadovost` | Skupinka 3–4 laní: řetěz přes whitelist a rádius, dva rádiusy, přepočet zhruba jednou za vteřinu, bonusy, nebezpečnost skupiny, sdílený poplach. | Kusy v rádiusu tvoří jednu skupinu; po vzdálení se skupina zruší nebo rozdělí; vlk zohlední nebezpečnost; poplach se přenese; přepočet není každý tik. | Stádovost v prototypu splňuje kritérium 7 z PROP. |

Kritérium výkonu celé scény (2–3 NPC + 3–4 laně + zajíc + vlk, zrychlený den, průměr do 2–4 ms / tik při 10 Hz) se ověřuje průběžně od chvíle, kdy scéna existuje (`sim-npc` dál), a uzavře se po `sim-stadovost`.

## 7. Integrace do Godotu později

Teď se Godot **nepřipojuje**. Až po ověření headless jádra vznikne fasáda ve stejném duchu jako `WillageJadro`:

- tenká vrstva v `godot-prototyp/scripts/cs/` (ne logika v uzlech scény),
- čtení stavu a událostí z `Willage.Sim` přes rozhraní / DTO,
- adaptéry na vykreslení (poloha, animace, indikace),
- **filtr viditelnosti** hráče už je pravidlo jádra; Godot jen nezobrazí to, co jádro neuvolní,
- volání tiku na hlavním vlákně nebo přes frontu, pokud se tik bude počítat na pozadí (jádro samo vláknově bezpečné nebude).

Žádný projekt `Willage.Sim` ani `Willage.Sim.Testy` nesmí získat referenci na Godot.

## 8. Rizika a otevřené body k rozhodnutí s Janem

**Rizika** (stručně, navazují na PROP): hledání cest na terénu; přepočet skupin a všímavost jako zátěž; roztažení jednoduchého smrt/život do podrobného boje; tlustý adaptér na generátor; rozjezd tiku a činností při velkém zrychlení dne.

**Otázky z t1258 jsou rozhodnuté** (t1260u, viz Rozhodnutí na začátku): JSON profily, samostatný `Willage.Sim.Gen`, výchozí den 24 min (poměr 60), mřížka ze segmentu GEO, hráč jen rozhraní.

**Dvě volby odvozené z GEO schválil Jan (t1262u, 2026-12-05, „souhlas“):**

1. `ITerenniPovrch` zůstává vlastní úzké rozhraní tvarem blízké `BodDto`; adaptér v `Willage.Sim.Gen` ho zabalí nad `IDotazySveta.Bod`; `IGeologie` se nepoužije přímo.
2. Velikost buňky mřížky je 8 m = segment GEO, nastavitelná 8, 16 nebo 32 m.

Z plánu tedy nezůstává žádná otevřená otázka.

Čísla rádiusů, prahů a vah do plánu nepatří; doplní se jako parametry profilu až v implementačních krocích, bez vymýšlení hodnot v tomto dokumentu.

## 5. Data druhů a archetypů

Zdroj pravdy pro význam parametrů zůstává v `docs/Resources` (živočichové, NPC, stádovost, všímavost). Kód nemá ty texty přepisovat do souběžného modelu.

**Rozhodnuto (t1260u): JSON.** Profily ve složce dat simulace (např. `cs/Willage.Sim/Data/profily/`, kopírované do výstupu testů jako u katalogu materiálů), čtené do C# záznamů. Id druhu se shodují s dokumentací (`jelen_evropsky` jako laň, `zajic_polni`, `vlk_obecny`, profil humanoida / NPC). Archetyp (`bylozravec`, `dravec`, `npc`) odkazuje na sadu modulů z katalogu; druh doplní výchozí stavy, seznamy a stádovost.

Proč JSON, ne jen konstanty v C#: katalog materiálů už takhle funguje, profily půjde ladit bez překladu celé knihovny a půjde je později porovnat s dokumentací. Čistě C# profily se nepoužijí.

V první vlně stačí čtyři profily scény (skupinka laní z `jelen_evropsky`, zajíc, vlk, 2–3 NPC). Dobytek a kur se nepřidávají. Hodnoty, které dokumentace ještě nemá jako číslo, v JSON zůstanou prázdné nebo jako slovní enum, dokud je Jan nedoplní.

## 6. Pořadí kroků

Každý krok má **vlastní větev** z předchozí (malé commity, do `main` až po schválení, sloučení přes Willage-backend). Testy jsou konzolový běžec `Willage.Sim.Testy` (`T.Je`, …), spuštění `dotnet run -c Release --project cs/Willage.Sim.Testy` (případně `--jen=…`). Měření času tiku je povinné už od kroku 1.

| Větev | Dodá se | Testy | Hotovo, když |
|---|---|---|---|
| `sim-hodiny` | Projekty `Willage.Sim` a `Willage.Sim.Testy`, hodiny 10 Hz s nastavením, zrychlený den (výchozí 24 min = poměr 60, nastavitelný), `SvetSimulace.Tik`, měření (průměr, medián, max, podíl nad 4 ms). Bez chování. | Tik posune herní čas podle frekvence a poměru; stejný počet tiků dá stejný herní čas; prázdný svět se změří. | Prázdný tik je hluboko pod 4 ms; hodiny jdou nastavit; měření se vypíše. |
| `sim-entity` | `EntitaId`, sklady komponent, založení entity z profilu (zatím i ručně), identita, potřeby 0–100, povaha. | Přidání a odebrání komponenty; potřeby se drží v rozsahu; dvě entity se nepletou. | Entita je sada modulů, ne souběžný objektový model. |
| `sim-teren` | `ITerenniPovrch`, falešný terén v testech, projekt `Willage.Sim.Gen` (adaptér na `IDotazySveta`). `Willage.Sim` pořád bez reference na Gen. | Falešný povrch vrací výšku a průchodnost; adaptér se zkouší jen jako volitelná sekce / nástroj, ne jako nutná závislost testů jádra. | Simulace čte terén jen přes rozhraní. |
| `sim-prostor` | Poloha na terénu, mřížka jako index, jednoduchý krok, fronta a mezipaměť cest, sběrnice událostí. | Entita dojde k cíli po průchodném terénu; při blokaci ustoupí nebo čeká; událost se doručí odběrateli; měření tiku s několika pohybujícími se entitami. | Pohyb a události běží na terénu; čas tiku je změřený. |
| `sim-rozhodovani` | Utility skóre, střídání rozhodnutí, oddělení záměru a vykonání. U entity označené jako hráčova postava se systém nespouští. | Při vysoké žízni a dostupném zdroji vyhraje pití nad zástupnou prací; hráčova postava záměr sama od sebe nezmění; střídání neobslouží všechny v jednom tiku. | Rozhodování je konfigurace profilu, ne strom v jádru. |
| `sim-cinnosti` | Činnosti pít, jíst, spát, procházet, zástupná práce; zjednodušený lov (plížení, honička, dostižení). Při dostižení jen smrt, nebo útěk živá. | Činnost zanechá událost (napil se, ulovil, unikl); po dostižení je právě jeden z výsledků smrt / útěk; plný souboj se nepočítá. | Lov má efekt bez bloku `boj`. |
| `sim-npc` | 2–3 NPC z profilu humanoida, potřeby, cíl, lehký rozvrh. | NPC přes herní den řeší hlad/žízeň, když je zdroj; měření tiku scény s NPC. | Malá vesnická část scény žije z potřeb. |
| `sim-zver` | Profily laně, zajíce a vlka; pastva, útěk, přiblížení hladového vlka. Bez dobytka. | Tři druhy se založí z profilů; hladový vlk jde za kořistí podle zájmu; měření. | Zvěř používá stejné jádro jako NPC. |
| `sim-pamet` | Vztahy a krátké vzpomínky z událostí; posun jedince mezi seznamy. | Událost založí vzpomínku a posune vztah; náklonnost / strach změní zařazení v seznamech. | Paměť je tenká a napojená na sběrnici. |
| `sim-vsimavost` | Vstupy a výstupy, překrytí, síla podle hloubky, vítr, podezření, tři seznamy, priority a příležitost cestou. Filtr viditelnosti hráče. | Bez překrytí není podnět; hlubší překrytí plní podezření víc; whitelist neplní podezření; neviděná entita není ve výstupu pro hráče. | Všímavost řídí reakce, ne druhý svět. |
| `sim-stadovost` | Skupinka 3–4 laní: řetěz přes whitelist a rádius, dva rádiusy, přepočet zhruba jednou za vteřinu, bonusy, nebezpečnost skupiny, sdílený poplach. | Kusy v rádiusu tvoří jednu skupinu; po vzdálení se skupina zruší nebo rozdělí; vlk zohlední nebezpečnost; poplach se přenese; přepočet není každý tik. | Stádovost v prototypu splňuje kritérium 7 z PROP. |

Kritérium výkonu celé scény (2–3 NPC + 3–4 laně + zajíc + vlk, zrychlený den, průměr do 2–4 ms / tik při 10 Hz) se ověřuje průběžně od chvíle, kdy scéna existuje (`sim-npc` dál), a uzavře se po `sim-stadovost`.

## 7. Integrace do Godotu později

Teď se Godot **nepřipojuje**. Až po ověření headless jádra vznikne fasáda ve stejném duchu jako `WillageJadro`:

- tenká vrstva v `godot-prototyp/scripts/cs/` (ne logika v uzlech scény),
- čtení stavu a událostí z `Willage.Sim` přes rozhraní / DTO,
- adaptéry na vykreslení (poloha, animace, indikace),
- **filtr viditelnosti** hráče už je pravidlo jádra; Godot jen nezobrazí to, co jádro neuvolní,
- volání tiku na hlavním vlákně nebo přes frontu, pokud se tik bude počítat na pozadí (jádro samo vláknově bezpečné nebude).

Žádný projekt `Willage.Sim` ani `Willage.Sim.Testy` nesmí získat referenci na Godot.

## 8. Rizika a otevřené body k rozhodnutí s Janem

**Rizika** (stručně, navazují na PROP): hledání cest na terénu; přepočet skupin a všímavost jako zátěž; roztažení jednoduchého smrt/život do podrobného boje; tlustý adaptér na generátor; rozjezd tiku a činností při velkém zrychlení dne.

**Otázky z t1258 jsou rozhodnuté** (t1260u, viz Rozhodnutí na začátku): JSON profily, samostatný `Willage.Sim.Gen`, výchozí den 24 min (poměr 60), mřížka ze segmentu GEO, hráč jen rozhraní.

**K potvrzení Janem (odvozeno z GEO, mimo to, co výslovně řekl):**

1. `ITerenniPovrch` zůstává vlastní úzké rozhraní tvarem blízké `BodDto`, adaptér ho zabalí nad `IDotazySveta.Bod`; `IGeologie` se nepoužije přímo.
2. Výchozí velikost buňky mřížky 8 m = segment GEO (násobky 16 a 32 m jako záložní nastavení).

Čísla rádiusů, prahů, vah užitku a délky „krátké věci“ se neotevírají: doplní se jako parametry při implementaci.

## Vazby

- → [PROP simulace vesnice](PROP_SIMULACE_VESNICE.md) (schválený rozsah, kroky, kritéria)
- → [Moduly](../Spolecne/Moduly_PARAMETRY.md), [Popis tvora](../Spolecne/Tvor_PARAMETRY.md), [Všímavost](../Spolecne/Vsimavost_PARAMETRY.md), [Živočichové](../Zivocichove/_PARAMETRY.md#stádovost-a-nebezpečnost-skupiny)
- → `cs/Willage.Gen`, `cs/Willage.Gen.Api`, `cs/Willage.Gen.Testy`, Godot fasáda `godot-prototyp/scripts/cs/Jadro/WillageJadro.cs`
