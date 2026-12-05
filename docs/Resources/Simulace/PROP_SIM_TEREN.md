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
| adaptér, falešná fasáda | přesný převod `x = 1984,375`, `z = 1990,625` → Q16 `(130 048 000 …)` zkontrolovat výpočtem; `z` simulace → `Y` fasády; výška, materiál, moře se přenesou; NaN / ∞ → výjimka bez zavolání fasády; `null` fasáda → výjimka |
| adaptér, opravdový generátor | `Bod` = přímé `Dotazy.Bod` (výška přesně, materiál, moře) ve 100 bodech; výška = `Geologie.Povrch` na středu buňky; opakované dotazy dávají stejný výsledek |
| výkon | jednoduchý / funkční terén ns na dotaz; adaptér s falešnou fasádou ns na dotaz (režie převodu); adaptér s opravdovým generátorem µs na dotaz; N = 200 a 1 000 entit s jedním dotazem na tik: ms na tik. Tvrdí se jen volný strop (jednoduchý terén: N = 200 pod 1 ms), čísla se vypisují |

## Rizika

- **Dotaz na opravdový generátor může být drahý** (počítá geologii i klima). Pokud vyjde nad rozpočtem tiku, řeší se v dalším kroku (mezipaměť výšek v mřížce 8 m, případně užší dotaz na straně Gen s povolením Willage-backend), ne tady.
- Generace světa v testu trvá sekundy a používá mezipaměť v dočasné složce; proto je sada oddělená od testů jádra.
- Název `z` v simulaci je vodorovná osa, v GEO svislá. Zdokumentováno v XML komentářích; test hlídá mapování `z → Y`.
- `Willage.Sim.Gen` smí odkazovat na Gen.Api, `Willage.Sim` ne; kontrola je v testech.

## Výsledky

*(Doplní se po implementaci a měření.)*
