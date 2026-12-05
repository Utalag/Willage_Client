# PROP: sim-prostor — poloha na terénu, prostorová mřížka a mezipaměť výšek

Větev `sim-prostor` (z `sim-teren` `ae13f89`). Krok 4 z [plánu implementace jádra](PLAN_IMPLEMENTACE_JADRA.md); navazuje na [PROP sim-teren](PROP_SIM_TEREN.md). Datum: 2026-12-05. Jan t1265u: **mezipaměť výšek v mřížce 8 m stačí**, levnější dotaz v `Willage.Gen.Api` se nedělá. Bez Actions, bez cloud agentů, bez sloučení do `main`.

## Cíl

Z kroku `sim-teren` plyne rozpočet: dotaz přes opravdový generátor stojí ~25 µs, v tiku se jich vejde jen ~150. Proto:

1. **`PolohaKomponenta`** (modul `pohyb`, jen poloha): `X`, `Z` (m, vodorovně) a `VyskaM` (výška terénu pod entitou).
2. **`CacheTerenu : ITerenniPovrch`** — obal nad libovolným zdrojem terénu. Drží `BodPovrchu` v **uzlech mřížky** (roh buňky, rozteč = velikost buňky, výchozí 8 m = segment GEO), uzel se ze zdroje načte **nejvýš jednou**, líně nebo hromadně (`Predehrej`). Dotaz mezi uzly: **výška bilineárně ze čtyř uzlů**, materiál a moře z nejbližšího uzlu. Zdroj se po zahřátí neptá.
3. **`MrizkaEntit`** — prostorový index entit s buňkou **8 / 16 / 32 m** (nastavitelná, vždy dělí blok 128 m): přesun a odebrání entity, dotaz na entity v poloměru. Slouží všímavosti, stádovosti i události v rádiusu v dalších krocích.
4. **`ProstorSystem : ISystem`** — v tiku nastaví `VyskaM` z terénu světa a zařadí polohu do mřížky; entity, které už nemají polohu (zrušené), z mřížky odstraní.
5. `SvetSimulace` dostane `Mrizka` (`MrizkaEntit`) a čtvrtý nepovinný parametr konstruktoru `velikostBunkyM`.
6. **Měření:** studené naplnění cache (uzly za sekundu, ms), teplý dotaz (ns), tik s N = 200 a 1 000 pohybujícími se entitami a dotazem na sousedy v poloměru, a totéž **nad opravdovým generátorem** (počet dotazů na generátor musí být nejvýš počet uzlů, ne počet entit × tiků).

## Návrh (C# v `Willage.Sim`, jmenný prostor `Willage.Sim.Prostor`)

```csharp
public struct PolohaKomponenta : IKomponenta                     // mutovatelná, měnit přes ref ze skladu
{
    public double X, Z, VyskaM;
    public PolohaKomponenta(double x, double z);                 // VyskaM = 0, dopočte ProstorSystem
}

public sealed class CacheTerenu : ITerenniPovrch
{
    public const double VychoziVelikostM = 8;
    public CacheTerenu(ITerenniPovrch zdroj, double velikostBunkyM = VychoziVelikostM);   // zdroj null → ArgumentNullException; velikost jen 8 / 16 / 32
    public double VelikostBunkyM { get; }
    public int PocetUzlu { get; }                                // už načtené uzly
    public long PocetDotazuNaZdroj { get; }                      // kolikrát se zeptal zdroje (= PocetUzlu, dokud se nevymaže)
    public int Predehrej(double x0, double z0, double x1, double z1);   // načte uzly pokrývající obdélník (včetně okrajových uzlů); vrací počet nově načtených
    public void Vymaz();                                         // zahodí uzly (pro pozdější změnu terénu)
    public BodPovrchu Bod(double x, double z);                   // bilineární výška; materiál a moře z nejbližšího uzlu; NaN / ∞ / mimo ±1e12 → ArgumentOutOfRangeException
}

public readonly record struct BunkaMrizky(int Ix, int Iz);       // Ix = floor(x / velikost), pro záporné souřadnice platí také

public sealed class MrizkaEntit
{
    public const double VychoziVelikostM = 8;
    public MrizkaEntit(double velikostBunkyM = VychoziVelikostM);          // jen 8 / 16 / 32, jinak ArgumentOutOfRangeException
    public double VelikostBunkyM { get; }
    public int Pocet { get; }                                    // entit v indexu
    public int PocetBunek { get; }                               // neprázdných buněk
    public bool Ma(EntitaId id);
    public BunkaMrizky BunkaV(double x, double z);
    public void Aktualizuj(EntitaId id, double x, double z);     // přidá, nebo přesune; při zůstání v buňce jen zapíše polohu; neplatné id / NaN / ∞ → výjimka
    public bool Odeber(EntitaId id);
    public int Odstran(Func<EntitaId, bool> predikat);           // odebere entity, pro které je predikát true; vrací počet
    public int Vyhledej(double x, double z, double polomerM, List<EntitaId> vysledek, EntitaId vynech = default);   // vymaže seznam, přidá entity ve vzdálenosti ≤ polomer; vrací počet; polomer < 0 / NaN → výjimka
}
```

**Pořadí výsledků je deterministické:** buňky se procházejí podle `Ix` vzestupně, uvnitř podle `Iz` vzestupně, uvnitř buňky v pořadí členů (odebrání přesunem posledního). Stejný průběh operací = stejné pořadí (test).

**`Willage.Sim.Systemy.ProstorSystem`** (`Id` = `"prostor"`): pro každou entitu s `PolohaKomponenta` zapíše `VyskaM = svet.Teren.VyskaV(X, Z)` a zavolá `svet.Mrizka.Aktualizuj(id, X, Z)`; potom, pokud `Mrizka.Pocet != Poloha.Pocet`, odstraní z mřížky entity bez polohy. Systém **neposouvá** entity (pohyb přijde v dalším kroku); v testech polohu mění pomocný systém.

`SvetSimulace`: `Mrizka` (`MrizkaEntit`), čtvrtý parametr konstruktoru `double velikostBunkyM = MrizkaEntit.VychoziVelikostM`. `CacheTerenu` se **nezakládá automaticky**: volající ho předá jako terén (`new SvetSimulace(cfg, null, new CacheTerenu(zdroj, 8))`), aby se chování nemění pro stávající kód.

**Aproximace (zdokumentovat v XML komentářích):** výška mezi uzly je lineární, tedy odchylka od skutečného povrchu je v řádu zakřivení terénu na 8 m; moře a materiál se berou z nejbližšího uzlu (chyba do půl buňky, 4 m). Pro rozhodování zvěře stačí; přesnější vzorek se dá dodat menší velikostí buňky cache nezávisle na mřížce entit.

## Hypotézy / měření

| Test | Očekávání |
|---|---|
| mřížka: buňka | `BunkaV` pro kladné i záporné souřadnice (`floor`), hranice buňky patří vyšší buňce; velikost jen 8 / 16 / 32, jinak výjimka (0, 24, 100, 128, NaN) |
| mřížka: index | přidání, přesun v buňce i do jiné, `Ma`, `Pocet`, `PocetBunek`, `Odeber` (druhé → false), `Odstran` s predikátem |
| mřížka: dotaz | výsledek = ruční výpočet vzdálenosti (brute force) pro 500 náhodných entit a 200 dotazů, pro velikosti buňky 8, 16, 32 i záporné souřadnice; `vynech`; poloměr 0; hranice poloměru je včetně; poloměr přes více buněk; prázdná mřížka |
| mřížka: determinismus | dva běhy se stejnými operacemi dají stejné pořadí výsledků |
| mřížka: neplatné vstupy | neplatné id, NaN, ∞, záporný poloměr → výjimka |
| cache: správnost | v uzlech přesně hodnota zdroje; pro lineární funkci terénu bilineární výška přesná (1e-9) kdekoli, i v záporných souřadnicích; materiál a moře z nejbližšího uzlu |
| cache: počet dotazů | N dotazů v jedné buňce zavolá zdroj nejvýš 4× (4 uzly); `PocetDotazuNaZdroj` = `PocetUzlu`; opakování nic nového; `Vymaz` vynuluje, další dotaz znovu čte zdroj |
| cache: `Predehrej` | načte právě uzly pokrývající obdélník včetně okrajových; druhé volání vrátí 0 |
| cache: nezávislost na velikosti | 8 / 16 / 32 m; jiné velikosti výjimka; zdroj null → výjimka; NaN / ∞ / mimo ±1e12 → výjimka |
| systém | `VyskaM` entit se dopočte z terénu; entita v mřížce po tiku; po `Zrus` entity zmizí z mřížky v dalším tiku; po `Odeber<Poloha>` také; změna polohy přemístí entitu v mřížce |
| svět | výchozí `Mrizka` má 8 m; parametr `velikostBunkyM` se uplatní; stávající konstruktory fungují |
| závislosti | `Willage.Sim` pořád bez odkazu na `Willage.Gen*` |
| výkon (Sim.Testy, funkční terén s počítadlem) | studené naplnění cache plochy 450 × 450 m, teplý dotaz `Bod` (ns), tik s N = 200 a 1 000 pohybujícími se entitami (+ `ProstorSystem` + dotaz `Vyhledej` o poloměru 30 m pro každou entitu): ms na tik; N = 200 průměr pod 1 ms, N = 1 000 pod 2 ms (volné stropy), čísla se vypisují; počet dotazů na zdroj ≤ počet uzlů |
| výkon (Sim.Gen.Testy, opravdový generátor) | cache nad `TerenZGeneratoru`: studené naplnění (ms, µs na uzel), pak tik s N = 200 a 1 000 pohybujícími se entitami: ms na tik; počet dotazů na generátor ≤ počet uzlů a nerůstá s počtem tiků; odchylka bilineární výšky od přímého dotazu generátoru ve 200 náhodných bodech (max a průměr, jen vypsat) |

## Rizika

- **Studené naplnění**: pokrytí 450 × 450 m je ~3 250 uzlů × ~25 µs ≈ 80 ms; jednorázově při startu scény (`Predehrej`) nebo rozloženě; nesmí se dít v tiku. Měření to ukáže.
- Entita opustí předehřátou oblast → líně se dočte po uzlech (jeden dotaz na uzel, nejvýš 4 za první vstup do nové buňky); v tiku je to zlomek rozpočtu, ale u rychlého hromadného pohybu do neznáma to může být špička (zaznamenat v měření max).
- Bilineární výška přeskakuje drobné útvary na 8 m (kameny, příkopy); tohle se kvůli rozhodování zvěře toleruje a nastavuje se velikostí buňky cache.
- Mřížka drží kopii polohy; zdrojem pravdy je `PolohaKomponenta`; rozdíl mezi nimi v jednom tiku je možný, než poběží `ProstorSystem` (zdokumentovat).
- Fasáda generátoru není vláknově bezpečná; cache žádné zámky nepřidává.

## Výsledky

*(Doplní se po implementaci a měření.)*
