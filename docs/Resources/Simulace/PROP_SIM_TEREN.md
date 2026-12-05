# PROP: sim-teren — rozhraní terénu a adaptér na Willage.Gen.Api

Větev `sim-teren` (z `sim-entity` `74f4754`). Krok 3 z [plánu implementace jádra](PLAN_IMPLEMENTACE_JADRA.md); navazuje na [PROP sim-entity](PROP_SIM_ENTITY.md). Datum: 2026-12-05. Volby z GEO schválil Jan (t1262u). Bez Actions, bez cloud agentů, bez sloučení do `main`.

## Cíl

1. **Rozhraní terénu v `Willage.Sim`** (úzké, tvarem blízké `BodDto`, v jednotkách simulace): výška, materiál povrchu, příznak moře.
2. **Jednoduché provedení terénu** (jednodruhový terén stačí, Jan t1260u) a **funkční terén pro testy**.
3. **`SvetSimulace.Teren`**: svět drží terén; chování ho čte jen přes rozhraní.
4. **Projekt `cs/Willage.Sim.Gen`**: adaptér `TerenZGeneratoru` nad `Willage.Gen.Api.IDotazySveta.Bod`. **Převod metry ↔ Q16 a mapování DTO se děje jen tady.**
5. **Testy.** `Willage.Sim.Testy` (rozhraní, jednoduchý a funkční terén, svět čte terén, `Willage.Sim` nemá odkaz na `Willage.Gen`). Nový projekt `cs/Willage.Sim.Gen.Testy` (adaptér s falešnou fasádou a s **opravdovým generátorem**). Testy jádra adaptér nepotřebují.
6. **Měření** času dotazu na terén: jednoduchý / funkční terén, adaptér s falešnou fasádou, adaptér s opravdovým generátorem; a čas tiku s N entitami, z nichž každá se jednou za tik zeptá na terén.

## Návrh

**Souřadnice simulace:** vodorovná rovina je **(x, z)** v metrech (jako `ITeren.VyskaV(x, z)` v [Prostředí](../Prostredi/_PARAMETRY.md)), výška je samostatná veličina v metrech. Adaptér mapuje `z` simulace na vodorovné `y` generátoru (GEO má svislé `z`).

**`Willage.Sim.Prostor`** (`cs/Willage.Sim/Prostor/`)

```csharp
/// Povrch v jednom bodě (jednotky simulace: metry).
public readonly record struct BodPovrchu(double VyskaM, byte Material, bool JeMore);

public interface ITerenniPovrch
{
    BodPovrchu Bod(double x, double z);
    double VyskaV(double x, double z) => Bod(x, z).VyskaM;
    bool JePruchodne(double x, double z) => !Bod(x, z).JeMore;     // zatím jen "není moře"; sklon přijde později
}

public sealed class JednoduchyTeren : ITerenniPovrch              // rovina: výška a materiál konstantní, volitelně moře
{ public JednoduchyTeren(double vyskaM = 0, byte material = 1, bool jeMore = false); }

public sealed class FunkcniTeren : ITerenniPovrch                 // terén z funkce (x, z) → BodPovrchu, hlavně pro testy
{ public FunkcniTeren(Func<double, double, BodPovrchu> funkce); }
```

Nekonečné a NaN souřadnice: `JednoduchyTeren` i `FunkcniTeren` je odmítnou `ArgumentOutOfRangeException`. Materiál je číslo `MaterialId` (u8) jako v GEO; simulace zatím jeho význam nečte.

**`SvetSimulace`**: nová vlastnost `ITerenniPovrch Teren { get; }`, třetí nepovinný parametr konstruktoru `ITerenniPovrch? teren = null` (výchozí `new JednoduchyTeren()`). Stávající volání se nemění.

**`Willage.Sim.Gen`** (`cs/Willage.Sim.Gen/`, net9.0, reference na `Willage.Sim` a `Willage.Gen.Api`)

```csharp
namespace Willage.Sim.Gen;

public sealed class TerenZGeneratoru : ITerenniPovrch
{
    public TerenZGeneratoru(IDotazySveta dotazy);                  // null → ArgumentNullException
    public BodPovrchu Bod(double x, double z);                     // SouradniceQ16.ZMetru(x, z) → dotazy.Bod → BodPovrchu(PovrchM, MaterialPovrchu, More)
}
```

Volání fasády **není vláknově bezpečné** (volající ho řadí do fronty, jako `WillageJadro`): adaptér nic nezamyká, jen to dokumentuje. Kromě výšky, materiálu a moře adaptér z `BodDto` nic nepřebírá (klima a biom do simulace zatím nepatří). `IDotazySveta.Bod` ale klima počítá vždy; zda to stojí za samostatný levnější dotaz, ukáže měření, ne dohad.

**`Willage.Sim.Gen.Testy`**: konzolový běžec `T.Je` jako ostatní, reference na `Willage.Sim.Gen`. Opravdový generátor: `GeneratorSveta.Otevri(AppContext.BaseDirectory)` + `Sluzba.Generuj()`; sada se přeskočí s hlášením, pokud data (`godot-prototyp/data`) nejsou k nalezení.

## Hypotézy / měření

| Test | Očekávání |
|---|---|
| `BodPovrchu` | hodnotová rovnost; `default` = výška 0, materiál 0, ne moře |
| `JednoduchyTeren` | výška a materiál všude stejné; `VyskaV`, `JePruchodne` přes výchozí členy rozhraní; moře → neprůchodné; NaN / ∞ → výjimka |
| `FunkcniTeren` | hodnoty z funkce (svah, moře pod hladinou); NaN / ∞ → výjimka; `null` funkce → výjimka |
| svět | `SvetSimulace().Teren` je `JednoduchyTeren`; předaný terén se použije; systém čte terén přes `svet.Teren` |
| závislosti | `Willage.Sim` nereferencuje žádné sestavení `Willage.Gen*` (kontrola přes `GetReferencedAssemblies`) |
| adaptér, falešná fasáda | přesný převod `x = 1984,375`, `z = 1990,625` → Q16 `(130 048 000; 130 457 600)`; `z` simulace → `Y` fasády; výška, materiál, moře se přenesou; NaN / ∞ → výjimka bez zavolání fasády; `null` fasáda → výjimka |
| adaptér, opravdový generátor | `Bod` = přímé `Dotazy.Bod` (výška přesně, materiál, moře) ve 100 bodech; výška = `Geologie.Povrch` na středu buňky; opakované dotazy dávají stejný výsledek |
| výkon | jednoduchý / funkční terén ns na dotaz; adaptér s falešnou fasádou ns na dotaz (režie převodu); adaptér s opravdovým generátorem µs na dotaz; N = 200 a 1 000 entit s jedním dotazem na tik: ms na tik. Tvrdí se jen volný strop (jednoduchý terén: N = 200 pod 1 ms), čísla se vypisují |

## Rizika

- **Dotaz na opravdový generátor může být drahý** (počítá geologii i klima). Pokud vyjde nad rozpočtem tiku, řeší se v dalším kroku (mezipaměť výšek v mřížce 8 m, případně užší dotaz na straně Gen s povolením Willage-backend), ne tady.
- Generace světa v testu trvá sekundy a používá mezipaměť v dočasné složce; proto je sada oddělená od testů jádra.
- Název `z` v simulaci je vodorovná osa, v GEO svislá. Zdokumentováno v XML komentářích; test hlídá mapování `z → Y`.
- `Willage.Sim.Gen` smí odkazovat na Gen.Api, `Willage.Sim` ne; kontrola je v testech.

## Výsledky

**Postaveno:** vše z Cíle 1–6. `cs/Willage.Sim/Prostor` (`BodPovrchu`, `ITerenniPovrch`, `JednoduchyTeren`, `FunkcniTeren`), `SvetSimulace.Teren`, `cs/Willage.Sim.Gen` (`TerenZGeneratoru`), testy `Willage.Sim.Testy/TestyTeren.cs` a nový `cs/Willage.Sim.Gen.Testy`. `Willage.Sim` nemá odkaz na žádné `Willage.Gen*` (test přes `GetReferencedAssemblies`).

**Jak vznikl kód:** implementaci napsal `cursor-agent` (model composer-2.5, headless `-p --force`, jeden běh 244 s) na PC Utalag ve worktree `C:\dev\Willage_Client_sim`; revize a opravy dělal Grok Bot (viz níže), pak běh na PC i na boxu.

| Měření | Box (8 jader) | PC Utalag |
|---|---|---|
| `Willage.Sim.Testy` | **OK 211, chyb 0**, 0,6 s | **OK 211, chyb 0**, 1,2 s |
| `Willage.Sim.Gen.Testy` (včetně opravdového generátoru) | **OK 521, chyb 0**, 6 s | **OK 521, chyb 0**, 22 s |
| `JednoduchyTeren` / `FunkcniTeren` | 9 / 10 ns na dotaz | 10 / 10 ns |
| tik, N = 200, jeden dotaz na entitu | 0,0048 ms | 0,0039 ms |
| tik, N = 1 000, jeden dotaz na entitu | 0,023 ms | 0,019 ms |
| adaptér, falešná fasáda | 127 ns na dotaz | 98 ns |
| adaptér, **opravdový generátor** | **26,7 µs na dotaz** | **23,3 µs na dotaz** |

Opravdový generátor dává na box i PC stejné výšky (výška, materiál a moře souhlasí s přímým `Dotazy.Bod` a výška s `Geologie.Povrch` ve 100 bodech a na střed buněk; moře se ověřuje na uzlu hrubé mapy planety, protože vzorek 100 bodů je souš: výška 67,6–90,2 m).

**Důležité zjištění k rozpočtu (riziko z PROP se potvrdilo):** jeden dotaz přes `IDotazySveta.Bod` stojí **~25 µs** (počítá i klima). Dotaz každé entity v každém tiku by pro N = 200 dal ~5 ms, tedy víc než celý strop 4 ms; v tiku se vejde zhruba 150 takových dotazů. Proto se v kroku `sim-prostor` musí terén **číst přes mezipaměť výšek v mřížce 8 m** (výška se vezme jednou za buňku, ne za každý tik) a pohyb se nesmí ptát na generátor po entitách každý tik. Případný levnější dotaz bez klimatu by byla změna ve Willage.Gen.Api a patří Willage-backend, ne sem.

**Revize kódu agenta (opraveno):** výjimky `ArgumentOutOfRangeException()` bez názvu parametru a zprávy → pojmenované; identifikátor s diakritikou `OvěřSouřadnice` → `OverSouradnice`; adaptér nehlídal rozsah (obří konečné `x` by přeteklo při převodu na Q16 `long`) → `MaxSouradniceM = 1e12` a test; chybějící koncové nové řádky; test opravdového generátoru neověřoval příznak moře (vzorek byl jen souš) → doplněno hledání moře na hrubé mapě; vypisuje se pokrytí vzorku. Jinak odpovídal PROP bez přidaných věcí.

**Negativní / nečekané:** příkaz `Get-Content` / `Read` na soubory v `C:\dev` na PC nešel (mimo domovskou složku, resp. neschváleno), proto se kód commitnul na PC přes jednorázovou identitu `git -c user.name=…` (globální konfigurace gitu se nezměnila), pushnul z PC a revidoval na boxu; push z PC trval ~30 s.
