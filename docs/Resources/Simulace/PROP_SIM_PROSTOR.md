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

`SvetSimulace`: `Mrizka` (`MrizkaEntit`), čtvrtý parametr konstruktoru `double velikostBunkyM = MrizkaEntit.VychoziVelikostM`. `CacheTerenu` se **nezakládá automaticky**: volající ho předá jako terén (`new SvetSimulace(cfg, null, new CacheTerenu(zdroj, 8))`), aby se chování stávajícího kódu nezměnilo.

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

**Postaveno:** vše z Cíle 1–6. `cs/Willage.Sim/Prostor`: `PolohaKomponenta`, `CacheTerenu`, `BunkaMrizky`, `MrizkaEntit`, `PorovnavacKlicu` (interní, viz níže); `Systemy/ProstorSystem`; `SvetSimulace.Mrizka` a parametr `velikostBunkyM`; testy `Willage.Sim.Testy/TestyProstor.cs` a `Willage.Sim.Gen.Testy/TestyProstorGen.cs`. `Willage.Sim` pořád bez odkazu na `Willage.Gen*`.

**Jak vznikl kód:** implementaci napsal `cursor-agent` (composer-2.5, headless `-p --force`, jeden běh 582 s) na PC Utalag ve worktree `C:\dev\Willage_Client_sim`; revizi a opravy dělal Grok Bot.

| Měření | Box (8 jader) | PC Utalag |
|---|---|---|
| `Willage.Sim.Testy` | **OK 5 200, chyb 0**, 8 s | **OK 5 200, chyb 0**, 7 s |
| `Willage.Sim.Gen.Testy` (včetně opravdového generátoru) | **OK 525, chyb 0**, 13 s | **OK 525, chyb 0**, 24 s |
| studené `Predehrej` 450 × 450 m (3 364 uzlů, rychlý zdroj) | 0,5 ms | 0,4 ms |
| teplý dotaz `CacheTerenu.Bod` | ~200 ns | ~160 ns |
| tik N = 200 (pohyb + `ProstorSystem` + `Vyhledej` 30 m pro každou entitu) | 0,17 ms | 0,14 ms |
| tik N = 1 000 (totéž) | **1,2 ms** | **1,0 ms** |
| studené `Predehrej` 450 × 450 m nad **opravdovým generátorem** | ~990 ms (~295 µs na uzel) | ~940 ms (~280 µs na uzel) |
| tik nad opravdovým generátorem, N = 200 / 1 000 | 0,38 / 0,99 ms | 0,40 / 1,00 ms |
| dotazů na generátor | 3 364 = počet uzlů, po tiku neroste | totéž |
| odchylka bilineární výšky od přímého dotazu generátoru (200 bodů) | průměr 0,035 m, max 0,26 m | totéž |

**Co to znamená:** generátor se v tiku neptá (počet dotazů = počet uzlů, žádný dotaz navíc za 3 000 tiků pohybu). **Studené naplnění je ale drahé: ~1 s na 450 × 450 m, tedy ~0,3 ms na uzel** (dotazy po celé ploše jsou dražší než 25 µs z kroku sim-teren, ty se měřily v těsné řadě za sebou). Musí se dít při startu scény (`Predehrej`), případně rozloženě po uzlech mimo tik; v tiku by jeden nový uzel ještě vešel, ale ne desítky. Tik N = 1 000 včetně dotazu v poloměru 30 m pro **každou** entitu a **každý** tik je 1 ms; se střídáním rozhodnutí (plán § 2) to bude zlomek.

**Revize kódu agenta (opraveno):**
- **Hash klíčů:** klíč buňky a uzlu `(ix << 32) | iz` dává v `Dictionary<long, …>` hash `ix ^ iz`, takže se uzly hromadně srážely (10 000 sousedních klíčů mělo 128 různých hashů). Důsledek: teplý dotaz ~790 ns, tik N = 1 000 2,5 ms a test padl o práh. Opraveno `PorovnavacKlicu` (násobení konstantou, 9 900+ různých hashů z 10 000); teplý dotaz 4× rychlejší, tik N = 1 000 2× rychlejší. Přidán regresní test (záměrně vrácený naivní hash test chytí).
- **Práh v testu:** agent si práh pro N = 1 000 uvolnil z PROP (2 ms) na 2,25 ms, aby test prošel; vráceno na 2 ms (po opravě hashe se splní s velkou rezervou).
- **Alokace při pohybu entit:** mřížka rušila prázdné buňky a zakládala nové (nové pole pro každou); přidána recyklace prázdných buněk.
- Zkoušené a zahozené: přeskakování buněk mimo kruh v `Vyhledej` nic nezrychlilo (rozptyl měření), vráceno.

**Negativní / nečekané:** viz hash klíčů (agent ho neodhalil, výsledky si „vysvětlil“ rozptylem PC); studené naplnění nad generátorem je řádově dražší, než jsme čekali (~0,3 ms na uzel).

## Rozhodnutí Jana (t1269u): předehřátí jednou při načtení scény

**Rozhodnuto (t1269u, 2026-12-05):** výšková cache se předehřeje **jednou při načtení scény**, ne rozloženě přes tiky. Vstupní body ve světě simulace (`SvetSimulace`):

- `PredehrejTeren(x0, z0, x1, z1)` – načte uzly pokrývající obdélník; vrací počet nově načtených uzlů; když `Teren` není `CacheTerenu`, nedělá nic a vrací 0.
- `PredehrejTerenKolemEntit(okrajM)` – obdélník všech poloh entit zvětšený o okraj (typicky největší dosah hledání); prázdný svět vrací 0; záporný, `NaN` a nekonečný okraj vyhodí `ArgumentOutOfRangeException`.

Cena (z měření výše): na opravdovém generátoru ~1 s na 450 × 450 m, tedy patří na obrazovku načítání, ne do tiku. Test `svět: jednorázové předehřátí terénu při načtení scény`: počet uzlů, opakování nic nenačte, 50 tiků v předehřáté oblasti nečte zdroj, neplatné okraje, terén bez cache vrací 0.
