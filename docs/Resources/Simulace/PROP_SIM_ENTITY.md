# PROP: sim-entity — registr entit, komponenty, sběrnice událostí, potřeby

Větev `sim-entity` (z `sim-hodiny` `005e154`). Krok 2 z [plánu implementace jádra](PLAN_IMPLEMENTACE_JADRA.md); navazuje na [PROP sim-hodiny](PROP_SIM_HODINY.md). Datum: 2026-12-05. Bez Actions, bez cloud agentů, bez sloučení do `main`.

## Cíl

Do `cs/Willage.Sim` přidat **model entity jako sadu zapojených modulů** (lehký styl ECS, rozhodnutí plánu § 3) a jednoduchou sběrnici událostí. Pořád bez zvěře, pohybu a rozhodování.

1. `EntitaId` a **registr entit**: založení, zrušení (odstraní všechny komponenty), dotaz na existenci, počet, výčet živých entit. Identifikátor je stabilní a **se nepoužije znovu**.
2. **Sklady komponent**: typované úložiště datových struktur po entitách (řídké pole: hustá pole dat a id, swap-remove). Přidání, odebrání, test přítomnosti, přístup přes `ref`, hromadný průchod přes `Span`.
3. **Komponenty první vlny** (jen data, bez chování), podle katalogu modulů: `IdentitaKomponenta` (`identita`), `PotrebyKomponenta` (`potreby`, stupnice 0–100), `PovahaKomponenta` (`povaha_rysy`).
4. **Ruční založení entity** z komponent (profily druhů z JSON přijdou později, ne v tomto kroku).
5. **Sběrnice událostí** `SberniceUdalosti`: systémy vydávají události, ostatní je zpracují **v následujícím tiku** (stejné pořadí vydání, výsledek nezávisí na pořadí systémů).
6. **Systém potřeb** `PotrebySystem`: růst potřeb v čase (sazby jsou parametr, žádná čísla v kódu) a snížení potřeby z události `UdalostPotrebaUspokojena`. Slouží i jako zátěž pro měření času tiku s N entitami.
7. `SvetSimulace` dostane `Entity` (registr) a `Udalosti` (sběrnice); `Tik()` na začátku posune sběrnici.

## Návrh (C# v `Willage.Sim`, jmenné prostory podle složek)

**`Willage.Sim.Entity`** (`cs/Willage.Sim/Entity/`)

```csharp
public readonly record struct EntitaId(int Hodnota)         // platná id od 1; default = Zadna
{ public static readonly EntitaId Zadna; public bool JePlatne => Hodnota > 0; }

public interface IKomponenta { }                               // značka datového bloku

public sealed class SkladKomponent<T> where T : struct, IKomponenta
{
    public int Pocet { get; }
    public bool Ma(EntitaId id);
    public ref T Vezmi(EntitaId id);                          // chybí → KeyNotFoundException
    public bool Zkus(EntitaId id, out T data);
    public void Pridej(EntitaId id, in T data);               // už má → InvalidOperationException
    public void Nastav(EntitaId id, in T data);               // přidá nebo přepíše
    public bool Odeber(EntitaId id);                          // swap-remove, vrací zda existovala
    public ReadOnlySpan<EntitaId> Entity { get; }             // souběžně s Data, platné do příštího Pridej/Odeber
    public Span<T> Data { get; }
}

public sealed class RegistrEntit
{
    public int Pocet { get; }
    public EntitaId Zaloz();
    public bool Zrus(EntitaId id);                            // odstraní i všechny komponenty; vrací zda existovala
    public bool Existuje(EntitaId id);
    public ReadOnlySpan<EntitaId> Zive { get; }               // v pořadí založení, po Zrus se pořadí mění (swap-remove), ale je deterministické
    public SkladKomponent<T> Sklad<T>() where T : struct, IKomponenta;   // líně založený sklad
    public void Pridej<T>(EntitaId id, in T data) ...;        // entita musí existovat → jinak ArgumentException
    public bool Ma<T>(EntitaId id) ...; public ref T Vezmi<T>(EntitaId id) ...; public bool Odeber<T>(EntitaId id) ...;
    public IReadOnlyList<Type> Komponenty(EntitaId id);       // které moduly entita má (v pořadí založení skladů)
}

public static class ZalozeniEntity   // rozšíření: EntitaId ZalozRucne(this RegistrEntit r, IdentitaKomponenta identita, PotrebyKomponenta? potreby = null, PovahaKomponenta? povaha = null)
```

**`Willage.Sim.Entity.Komponenty`** (`cs/Willage.Sim/Entity/Komponenty/`)

```csharp
public readonly record struct IdentitaKomponenta(string Druh, string Role, string Jmeno, bool JeHracovaPostava) : IKomponenta
{ public static IdentitaKomponenta Vytvor(string druh, string role = "", string jmeno = "", bool jeHracovaPostava = false); }  // prázdný druh → ArgumentException

public enum DruhPotreby { Hlad, Zizen, Unava, Stres }

public struct PotrebyKomponenta : IKomponenta   // mutovatelná, mění se přes ref ze skladu
{
    public const float Min = 0f, Max = 100f;
    public float Hlad, Zizen, Unava, Stres { get; set; }      // vlastnosti, setter ořízne na 0–100; NaN → ArgumentOutOfRangeException; ±∞ se ořízne
    public float Hodnota(DruhPotreby d); public void Nastav(DruhPotreby d, float v); public void Zmen(DruhPotreby d, float delta);
    public static float Orez(float v);
}

public readonly record struct PovahaKomponenta(string Povaha, IReadOnlyDictionary<string, float> Rysy) : IKomponenta
{ public static PovahaKomponenta Vytvor(string povaha, IEnumerable<KeyValuePair<string, float>>? rysy = null);   // rysy oříznuté na 0–100, NaN → výjimka
  public float? Rys(string nazev); }                           // null = rys není zadán
```

Význam stupnice potřeb (**vyšší = naléhavější**, 0 = bez potřeby) odpovídá [živé bytosti](../Spolecne/ZivaBytost_PARAMETRY.md); u zvěře se použije podmnožina. `Povaha` a `RysyPovahy` podle téhož dokumentu (rysy 0–100, seznam rysů je otevřený, proto slovník).

**`Willage.Sim.Udalosti`** (`cs/Willage.Sim/Udalosti/`)

```csharp
public abstract record Udalost(Tick Kdy, EntitaId? Zdroj, EntitaId? Cil);
public sealed record UdalostPotrebaUspokojena(Tick Kdy, EntitaId Prijemce, DruhPotreby Druh, float Mnozstvi) : Udalost(Kdy, null, Prijemce);   // Prijemce = Cil základu

public sealed class SberniceUdalosti
{
    public void Vydej(Udalost udalost);                       // null → ArgumentNullException; čeká na příští tik
    public IReadOnlyList<Udalost> ProTentoTik { get; }        // události vydané v PŘEDCHOZÍM tiku, v pořadí vydání; platné do příštího Posun
    public int Cekajici { get; }                              // vydané a ještě nepředané
    public void Posun();                                      // čekající → ProTentoTik (předchozí se zahodí)
    public IEnumerable<T> Vyber<T>() where T : Udalost;       // z ProTentoTik
}
```

**`Willage.Sim.Systemy`**: `readonly record struct RustPotreb(float Hlad, float Zizen, float Unava, float Stres)` (body potřeby za **herní hodinu**) a `PotrebySystem : ISystem` (`Id` = `"potreby"`; konstruktor `PotrebySystem(RustPotreb rust)`). V tiku: **1.** zpracuje `UdalostPotrebaUspokojena` z `ProTentoTik` (cíl, který neexistuje nebo nemá potřeby, přeskočí; potřeba se sníží o `Mnozstvi`, ořez na 0–100), **2.** přičte `sazba × HerniKrok / 3600` všem entitám s `PotrebyKomponenta`.

`SvetSimulace`: nové vlastnosti `Entity` (`RegistrEntit`) a `Udalosti` (`SberniceUdalosti`), `Tik()` volá `Udalosti.Posun()` jako první krok.

Odchylky od náčrtu v plánu: pozicový parametr události se jmenuje `Prijemce`, ne `Cil` (C# nedovolí přepsat zděděnou vlastnost `Cil` typu `EntitaId?` parametrem `EntitaId`);  `ISkladKomponent<T>` je rovnou třída `SkladKomponent<T>` (jediné provedení, rozhraní nepotřebuje nikdo jiný); `ZaAktualniTik()` je `ProTentoTik` (události předchozího tiku, aby výsledek nezávisel na pořadí systémů). Komponenty používají `struct`, jen `Identita` a `Povaha` nesou odkaz (řetězec, slovník).

## Hypotézy / měření

| Test | Očekávání |
|---|---|
| registr | id od 1, unikátní, `Zrus` id nevrací znovu; `Existuje`, `Pocet`, `Zive`; zrušení neexistující entity → `false` |
| sklady | přidat / odebrat / `Ma`; `Vezmi` mění data v úložišti (ref); `Pridej` dvakrát → výjimka; `Nastav` přepíše; swap-remove neporuší ostatní entity; `Entity` a `Data` jsou souběžné |
| dvě entity se nepletou | různé komponenty u různých entit, změna jedné nezasáhne druhou |
| zrušení entity | odstraní komponenty ve všech skladech, ostatní entity zůstanou |
| entita = sada modulů | `Komponenty(id)` vrací přesně zapojené typy; entita bez potřeb nemá `PotrebyKomponenta` |
| potřeby | ořez 0–100 přes vlastnosti, `Nastav`, `Zmen`; NaN → výjimka; ±∞ se ořízne |
| povaha a identita | rysy ořezané na 0–100, `Rys` null pro chybějící; prázdný druh → výjimka |
| sběrnice | událost vydaná v tiku N je vidět v tiku N+1, ne v N; pořadí vydání se zachová; `Posun` zahodí předchozí; `Vyber<T>` filtruje typ |
| systém potřeb | růst o `sazba × krok / 3600`, ořez na 100; událost sníží potřebu v dalším tiku; událost pro zrušenou entitu se přeskočí |
| determinismus | dva světy se stejným vstupem dají stejné potřeby bit po bitu |
| výkon | `PotrebySystem` nad N = 100, 200, 1 000 a 5 000 entit: průměr a p95 ms na tik se vypíšou; pro N = 200 průměr hluboko pod 4 ms (volný strop 1 ms); založení 10 000 entit s komponentami a jejich zrušení proběhne bez chyby |

## Rizika

- `ref T` ze skladu a `Span` jsou platné jen do příštího `Pridej`/`Odeber`; platí pravidlo „nedržet přes změnu skladu“ (zdokumentováno v XML komentářích, testem ověřeno jen pro `Vezmi`).
- Mutovatelný `struct` s vlastnostmi: změna kopie se do skladu nepropíše; pracuje se přes `ref var`. Test to ukazuje.
- Čas v testech výkonu je citlivý na zátěž stroje: tvrdí se jen volný strop, přesná čísla se vypisují.
- Výchozí hodnoty potřeb a sazby jsou 0 / parametr; žádná čísla druhů se v kódu nevymýšlejí (patří do JSON profilů v kroku data druhů).

## Výsledky

**Postaveno:** vše z Cíle 1–7. Kód: `cs/Willage.Sim/Entity` (`EntitaId`, `IKomponenta`, `SkladKomponent<T>`, `RegistrEntit`, `ZalozeniEntity`, `Komponenty/`: `IdentitaKomponenta`, `PotrebyKomponenta`, `DruhPotreby`, `PovahaKomponenta`), `Udalosti/` (`Udalost`, `UdalostPotrebaUspokojena`, `SberniceUdalosti`), `Systemy/` (`RustPotreb`, `PotrebySystem`), `SvetSimulace` rozšířený o `Entity` a `Udalosti`. Testy: `TestyEntity.cs`, `TestyUdalosti.cs`, `TestyVykon.cs`. Žádná NuGet závislost, žádná reference na `Willage.Gen`.

| Měření | Výsledek |
|---|---|
| `dotnet build -c Release` | 0 varování, 0 chyb |
| `dotnet run -c Release --project cs/Willage.Sim.Testy` | **OK 191, chyb 0** (91 z kroku sim-hodiny + 100 nových), ~0,5 s |
| záměrná chyba v kódu (nepřepsaný index při swap-remove ve skladu; nevyprázdněná fronta sběrnice) | testy selžou / spadnou, tedy chytají skutečné chyby; zdroj vrácen |
| `PotrebySystem`, N = 100 | průměr **0,0031 ms** na tik, p95 0,0037, max 0,018 |
| N = 200 | průměr **0,0058 ms**, p95 0,0064, max 0,030 |
| N = 1 000 | průměr **0,028 ms**, p95 0,031, max 3,6 ms (ojedinělý výkyv, 0 % tiků nad 4 ms) |
| N = 5 000 | průměr **0,050 ms**, p95 0,052, max 3,4 ms, 0 % nad 4 ms |
| 10 000 entit × 3 komponenty | založení 5,0 ms, 1 000 000 čtení `Vezmi` 20 ms, zrušení všech 1,6 ms |

(Box, 8 jader, Release; každý tik navíc vydá a zpracuje jednu událost.) Strop 2–4 ms z PROP simulace vesnice se týká celé scény s všímavostí; model entit z něj bere zlomek procenta i při 5 000 entitách.

**Kde to běželo:** na boxu (.NET SDK 9.0.318, cíl net9.0). Spuštění přes cursor-agent na PC Utalag (machineId 99a58902) se nepodařilo: `cursor-agent` tam **není přihlášený** (`--list-models`: *Authentication required*; přihlášení musí udělat Jan) a vytvoření samostatného worktree `C:\dev\Willage_Client_sim` nebylo na jeho počítači schváleno. Na PC proběhl jen `git fetch` větve `sim-entity`; pracovní strom Jana se nezměnil. Testy na PC proto neběžely.

**Negativní / nečekané:** kolize názvu `Cil` u události (opraveno přejmenováním na `Prijemce`); testy prošly napoprvé, proto jsem ověřil záměrnou chybou, že jsou citlivé.
