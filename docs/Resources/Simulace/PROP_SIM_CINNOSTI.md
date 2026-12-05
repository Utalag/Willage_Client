# PROP: sim-cinnosti — vykonání činností: pít, jíst, spát, procházet, zástupná práce, zjednodušený lov

Větev `sim-cinnosti` (ze `sim-rozhodovani` `109be2a`). Krok 6 z [plánu implementace jádra](PLAN_IMPLEMENTACE_JADRA.md); navazuje na [PROP sim-rozhodovani](PROP_SIM_ROZHODOVANI.md) (ten záměr **volí**, tento krok ho **vykonává**). Datum: 2026-12-05. Jan t1271u: „pokračuj“. Bez Godotu, bez NuGet, `Willage.Sim` bez reference na `Willage.Gen*`.

Lov: [PROP simulace vesnice](PROP_SIMULACE_VESNICE.md) (t1256 / t1257): plížení, honička, ulovení, nebo útěk kořisti; při dostižení **jen smrt, nebo útěk živá**, podrobný boj je samostatný blok později. Čísla (rychlosti, dosahy, šance, dávky) jsou **jen v JSON profilech**; kód je neobsahuje a testy používají vymyšlené druhy `test_*`.

## Cíl

1. **`CinnostiSystem`** vykonává záměr z `ZamerKomponenta`: pohybuje entitu po terénu, obnovuje potřeby, ukončuje činnost a nastavuje **`Hotovo`**, aby rozhodování zvolilo další.
2. **Katalog činností** (`KatalogCinnosti`): sedm činností s pevnými id: `pit`, `jist`, `spat`, `prochazet`, `zastupna_prace`, `utikat` (reakce na hrozbu), `lovit` (plížení → honička → dostižení) a hlavně **kontrola**, že každá činnost pojmenovaná v profilu **existuje** a má potřebné parametry (`provedeni`).
3. **Pohyb po terénu přes mezipaměť:** přímý krok k cíli rychlostí z profilu; průchodnost z `ITerenniPovrch.JePruchodne` (moře se nepřejde), v praxi nad `CacheTerenu`. Bez hledání cest.
4. **Potřeby přes události:** činnost nemění `PotrebyKomponenta` přímo, vydává `UdalostPotrebaUspokojena` (existuje od `sim-entity`), kterou zpracuje `PotrebySystem` v dalším tiku.
5. **Události výsledku:** činnost zanechá `UdalostCinnostDokoncena` (napil se, najedl se, vyspal se, …) a lov `UdalostLov` (dostižení: `Smrt` / `Unik`).
6. **Měření:** cena `CinnostiSystem` a celého tiku (potřeby + rozhodování + činnosti + prostor) při N = 200 a 1 000.

**Mimo rozsah (nepřidávat):** vnímání (`sim-vsimavost`), paměť a vztahy, stádovost, podrobný boj a životy, hledání cest a překážky mimo moře, spotřeba zdrojů (voda a jídlo jsou nevyčerpatelné), profily laně, vlka a zajíce s čísly (`sim-zver`), NPC rozvrh a práce (`sim-npc`), napojení na Godot.

## Rozhodnutí

Jan t1273u: „ok souhlas pro základní simulaci to stačí“ — schváleny první dva body (čas pohybu, nevyčerpatelné zdroje). Třetí bod (šance ulovit z hashe) zůstává **návrh, čeká na potvrzení**.

- **Čas pohybu (schváleno, t1273u):** rychlosti jsou v **metrech za reálnou sekundu** (krok = rychlost × `RealnyKrok`), ne za herní sekundu. Důvod: den je zrychlený 60× (1 reálná minuta = 1 herní hodina) a zvíře při 1,5 m/s herního času by přeběhlo scénu za pár sekund. **Potřeby a trvání činností** (obnova za hodinu, `trvaniS`) jdou v **herním čase** jako dosud (`HerniKrok`). Poměr tedy znamená: kráčí normálně, ale hlad a spánek běží rychle.
- **Zdroje nevyčerpatelné (schváleno pro základní simulaci, t1273u)** (voda, rostlina): kapacita a spotřeba přijdou později.
- **Šance ulovit (návrh, čeká na potvrzení)** je parametr profilu lovce (`pravdepodobnostUlovu`), výsledek z deterministického hashe (seed, tik, lovec, kořist), ne z `Random`.

## Návrh (C# v `Willage.Sim`)

### Rozšíření profilu (`Willage.Sim.Profily`)

```csharp
public sealed record ProfilDruhu            // k existujícím polím přibude:
{
    public double RychlostChuzeMS { get; init; }        // m/s v reálném čase
    public double RychlostBehuMS { get; init; }
    public double RychlostPlizeniMS { get; init; }
    public IReadOnlyList<PravidloProvedeni> Provedeni { get; init; }   // parametry vykonání činností druhu
}

public sealed record PravidloProvedeni
{
    public required string Cinnost { get; init; }       // id z KatalogCinnosti
    public DruhPotreby? Potreba { get; init; }          // kterou potřebu činnost obnovuje (pit, jist, spat, lovit)
    public double ObnovaZaHodinu { get; init; }         // body stupnice 0–100 za herní hodinu (pit, jist, spat)
    public double Jednorazova { get; init; }            // body obnovy při úspěchu (lovit)
    public double DavkaBodu { get; init; } = 1;         // událost obnovy se vydá po nahromadění tolika bodů (méně alokací)
    public double DosahM { get; init; }                 // pit, jist: odkud lze; lovit: dosah dostižení
    public double HotovoKdyzPod { get; init; }          // pit, jist, spat: hotovo, když potřeba klesne pod tuto hodnotu
    public double TrvaniS { get; init; }                // zastupna_prace: herní sekundy do Hotovo (0 = nikdy samo)
    public double PolomerM { get; init; }               // prochazet: poloměr kolem domova; lovit: poloměr honičky (blíž = honička, dál = plížení)
    public double BezpecnaVzdalenostM { get; init; }    // utikat: od této vzdálenosti entita stojí (Hotovo nenastaví)
    public double PravdepodobnostUlovu { get; init; }   // lovit: 0–1
    public double PauzaPoNeuspechuS { get; init; }      // lovit: herní sekundy, po které lovec po úniku kořisti nelovi
    public double StresKoristiPoUniku { get; init; }    // lovit: o kolik stoupne stres uprchlé kořisti
}
```

JSON: pole `provedeni`, názvy `camelCase` česky, potřeba text jako dosud, **kontrola jako u ostatních polí profilu** (neznámá vlastnost, špatný typ, záporné nebo ne-konečné číslo → `InvalidDataException` s druhem a polem; nic se tiše nenahrazuje). Rychlosti jsou nezáporné; `pravdepodobnostUlovu` 0–1.

### Katalog činností a kontrola profilů (`Willage.Sim.Cinnosti`)

```csharp
public interface ICinnost
{
    string Id { get; }                                               // "pit", "jist", …
    string? ChybiVProvedeni(PravidloProvedeni? pravidlo, ProfilDruhu profil);   // null = v pořádku, jinak věta co chybí (např. „pit: chybí potreba a obnovaZaHodinu > 0“)
    void Proved(in KontextCinnosti k);                               // jeden tik jedné entity; bez alokací
}

public sealed class KatalogCinnosti
{
    public static KatalogCinnosti Vychozi();                         // sedm činností výše
    public ICinnost? Najdi(string id);
    public void Pridej(ICinnost cinnost);                            // duplicitní id → ArgumentException
    /// <summary>Každá činnost v cinnosti[], zajmy[] a reakceOhrozeni musí existovat a projít ChybiVProvedeni;
    /// vyhodí InvalidDataException se všemi nalezenými problémy najednou (druh, činnost, věta).</summary>
    public void Over(KatalogProfilu profily);
}
```

`ISystem` dostane výchozí metodu `void Priprav(SvetSimulace svet) { }`, kterou volá `SvetSimulace.Pridej` hned při registraci; `CinnostiSystem.Priprav` volá `Over(svet.Profily)`, takže chybný profil spadne **při sestavení scény**, ne v desátém tiku. Zbylé systémy beze změny.

### Komponenta a události

```csharp
public struct CinnostKomponenta : IKomponenta       // stav vykonání; entita ji musí mít, jinak ji systém přeskočí
{
    public double DomovX, DomovZ;                    // střed procházky (nastaví se při založení)
    public double CilX, CilZ;                        // bod procházky
    public bool MaBodProchazky;
    public FazeLovu Faze;                            // Zadna, Plizeni, Honicka
    public double NelzeLovitDoS;                     // herní čas, do kdy lovec po neúspěchu nelovi
    public double NahromadenaObnova;                 // dosud nevydaná obnova potřeby (DavkaBodu)
    // + co agent potřebuje na rozpoznání změny záměru (např. odkaz na text činnosti a rozpoznaný ICinnost)
    public static CinnostKomponenta Pro(double domovX, double domovZ);
}
public enum FazeLovu : byte { Zadna, Plizeni, Honicka }
public enum VysledekCinnosti { Splneno, Blokovano, NeplatnyCil }
public enum VysledekLovu { Smrt, Unik }

public sealed record UdalostCinnostDokoncena(Tick Kdy, EntitaId Entita, string Cinnost, EntitaId CilCinnosti, VysledekCinnosti Vysledek) : Udalost(Kdy, Entita, CilCinnosti.JePlatne ? CilCinnosti : null);
public sealed record UdalostLov(Tick Kdy, EntitaId Lovec, EntitaId Koris, VysledekLovu Vysledek) : Udalost(Kdy, Lovec, Koris);
```

### Chování činností (jeden tik jedné entity)

Systém prochází entity s `ZamerKomponenta` + `PolohaKomponenta` + `CinnostKomponenta`, bez `JeHracovaPostava` (hráče řídí vstup, ne záměr), s profilem v katalogu. Neplatný cíl (zrušená entita) → `Hotovo`, událost `NeplatnyCil`. Rychlost se nikdy nepřekročí: krok = `rychlost × RealnyKrok`, nejvýš zbývající vzdálenost.

| Činnost | Chování |
|---|---|
| `pit`, `jist` | Cíl = zdroj. Mimo `DosahM` jde za ním rychlostí chůze. V dosahu obnovuje `Potreba` rychlostí `ObnovaZaHodinu × HerniKrok / 3600`; hromadí body a po `DavkaBodu` vydá `UdalostPotrebaUspokojena`. Hotovo, když potřeba klesne pod `HotovoKdyzPod` (čte se z `PotrebyKomponenta`, pamatuje i nevydané dávky); událost `Splneno`. |
| `spat` | Bez cíle, stojí, obnovuje `Potreba` stejně jako výše; Hotovo pod `HotovoKdyzPod`. |
| `prochazet` | Bod náhodně (deterministicky z hashe) do `PolomerM` od domova, jen na průchodném povrchu (neprůchodný bod → nový pokus, nejvýš 4 pokusy, pak `Blokovano` a Hotovo). Jde rychlostí chůze, na místě Hotovo (`Splneno`). |
| `zastupna_prace` | Stojí; po `TrvaniS` herních sekund od začátku záměru Hotovo (`Splneno`); `TrvaniS` 0 = nikdy samo. |
| `utikat` | Cíl = hrozba. Jde přímo **od** hrozby rychlostí běhu. Ve vzdálenosti ≥ `BezpecnaVzdalenostM` stojí (Hotovo nenastavuje, o dalším rozhodne přepočet záměru). Neprůchodný krok: zkusí odchylku o ±45°, ±90° (v tomto pořadí); nejde-li nic, stojí. |
| `lovit` | Cíl = kořist. Pauza po neúspěchu (`NelzeLovitDoS` > herní čas): lovec stojí. Vzdálenost > `PolomerM`: **plížení** (rychlost plížení), `Faze = Plizeni`. Mezi `DosahM` a `PolomerM`: **honička** (rychlost běhu), `Faze = Honicka`. Ve vzdálenosti ≤ `DosahM`: **dostižení**: hash(seed, tik, lovec, kořist) < `PravdepodobnostUlovu` → `Smrt`: kořist se **zruší** (po průchodu systému, ne uprostřed něj), lovec dostane `UdalostPotrebaUspokojena` o `Jednorazova` bodů `Potreba`; jinak `Unik`: kořist dostane `Naleha`, `UdalostPotrebaUspokojena` se **záporným** množstvím `StresKoristiPoUniku` (stres vzroste) a lovci se nastaví `NelzeLovitDoS = herní čas + PauzaPoNeuspechuS`. V obou případech `UdalostLov`, lovec `Hotovo` a `Faze = Zadna`. Plný souboj ani životy se nepočítají. |

Změna záměru uprostřed činnosti (přepočet rozhodování) vynuluje pracovní stav (`MaBodProchazky`, `Faze`, `NahromadenaObnova` se vydá jako poslední dávka). Rozhodování nově při `Hotovo` volí další záměr, jak je v `sim-rozhodovani`.

Pořadí systémů ve scéně (doporučené, popsané v XML): `PotrebySystem` → `RozhodovaniSystem` → `CinnostiSystem` → `ProstorSystem`. Výsledek nesmí záviset na tom, že je pořadí zvoleno jinak, jinak než ztrátou jednoho tiku zpoždění (události se doručují o tik později).

### Soubory (krátké, jedna odpovědnost, **nejvýš ~200 řádků na soubor**)

`Willage.Sim/Profily/` (`PravidloProvedeni.cs`, doplnění `ProfilDruhu.cs` a čtení JSON v `NacitaniProfilu*.cs`). `Willage.Sim/Cinnosti/`: `ICinnost.cs`, `KontextCinnosti.cs`, `KatalogCinnosti.cs`, `CinnostKomponenta.cs`, `FazeLovu.cs`, jedna třída na činnost (`PitCinnost.cs`, `JistCinnost.cs`, `SpatCinnost.cs`, `ProchazetCinnost.cs`, `ZastupnaPraceCinnost.cs`, `UtikatCinnost.cs`, `LovitCinnost.cs`; `pit` a `jist` smí sdílet základ `ObnovaZeZdroje`), `Nahoda.cs` (čistý hash), `KrokPoTerenu.cs` (pohyb s průchodností), `UdalostCinnostDokoncena.cs`, `UdalostLov.cs`. `Willage.Sim/Systemy/CinnostiSystem.cs`. Testy: `TestyCinnosti.cs` (+ případně `TestyCinnostiLov.cs`, `TestyCinnostiVykon.cs`), testovací JSON do `Data/profily_test/`.

## Testy (konzolový běžec, styl `T.Je`; žádná prázdná tvrzení typu `T.Je(true, …)`)

| Oblast | Co se ověří |
|---|---|
| profil `provedeni` | načtení všech polí; každá kontrola (neznámá vlastnost, špatný typ, záporné, šance mimo 0–1, neznámá potřeba) → `InvalidDataException` |
| katalog činností | osm id; duplicitní `Pridej`; `Over`: neznámá činnost v `cinnosti`, `zajmy` i `reakceOhrozeni` je chyba, chybějící `provedeni` u činnosti s parametry je chyba, **všechny problémy najednou**, správný profil projde; `SvetSimulace.Pridej(CinnostiSystem)` s chybným profilem vyhodí hned |
| pohyb | krok = rychlost × `RealnyKrok` (±1e-9), nepřekročí cíl, nikdy nevstoupí na moře; obchází (±45°, ±90°); zablokovaný stojí; výška terénu čtená přes `CacheTerenu` bez dotazů na zdroj v ustáleném tiku |
| pít a jíst | žíznivý jde ke zdroji, v dosahu pije; potřeba po události klesá rychlostí z profilu (±5 %); po `HotovoKdyzPod` je `Hotovo` a `UdalostCinnostDokoncena(Splneno)`; událost obnovy ne častěji než po `DavkaBodu`; zrušený zdroj → `NeplatnyCil` |
| spát, zástupná práce | spánek obnovuje `Unava` a skončí pod prahem; práce skončí po `TrvaniS` (a `TrvaniS` 0 nikdy samo) |
| procházet | body jen do `PolomerM`, jen na souši (v zátoce s mořem nikdy ve vodě), deterministické; blokace → `Blokovano` |
| utíkat | vzdaluje se od hrozby rychlostí běhu; od `BezpecnaVzdalenostM` stojí; hrozba zrušena → `NeplatnyCil` |
| lov | fáze plížení → honička podle vzdálenosti; dostižení: `PravdepodobnostUlovu` 1 → vždy `Smrt` (kořist zrušena, lovec dostane obnovu, `UdalostLov`), 0 → vždy `Unik` (kořist žije, stres roste, `Naleha`, pauza lovce, po pauze znovu); **právě jeden z výsledků** při každém dostižení; frekvence u 0,5 přes 2 000 pokusů v 0,45–0,55; determinismus (stejný seed = stejné výsledky) |
| integrace | jeden herní den (14 400 tiků) s `PotrebySystem` + `RozhodovaniSystem` + `CinnostiSystem` + `ProstorSystem`: entita žízní → jde pít → napije se → žízeň klesne pod práh → `zastupna_prace`/`prochazet`; potřeba za den nikdy nepřekročí 100 ani nespadne pod 0; stejný seed = stejná posloupnost událostí |
| hráčova postava | `JeHracovaPostava` se činností nepohne |
| systém | entita bez `CinnostKomponenta` nebo bez profilu se přeskočí bez výjimky |
| závislosti | `Willage.Sim` dál neodkazuje na `Willage.Gen*` (existující test) |
| výkon | viz níže |

Klíčové opravy z revize se ověřují **mutací** (záměrné rozbití kódu musí shodit test); výsledek se zapíše do Výsledků.

## Výkon a rozpočet (odhad před kódem)

`CinnostiSystem` na entitu: pár vyhledání ve skladech (~20 ns), jeden dotaz na terén přes cache (~0,2 µs) při pohybu, krok vektoru. **Odhad ≤ 0,5 µs na pohybující se entitu a tik.**

| Měření | Odhad | Práh v testu |
|---|---|---|
| `CinnostiSystem` N = 1 000 (většina jde / prochází) | ~0,4 ms/tik | < 1 ms |
| `CinnostiSystem` N = 200 | ~0,08 ms/tik | < 0,25 ms |
| celý tik N = 1 000 (potřeby + rozhodování [perioda 10] + činnosti + prostor) | ~1,6 ms | < 2,5 ms |
| celý tik N = 200 | ~0,3 ms | < 0,8 ms |
| alokace v tiku bez událostí (chůze, bez dokončení) | 0 B | ≤ 0 B |
| alokace na jednu vydanou událost | ~100 B | vypsat |

Měří se v Release po zahřátí, nejlepší ze 3 × 1 000 tiků. **Neuvolňovat prahy.** Je-li měření 2× a víc horší než odhad, najdi příčinu (profilování, dotazy na zdroj terénu mimo cache, hash slovníků, alokace, vyhledání textu činnosti v každém tiku) a oprav ji; v tomto repu už to byla kolize hashů a opakované vyhodnocení vztahů.

## Rizika a otevřené body

- **Pohyb v reálném čase** (schváleno t1273u); jinak by se scéna ve 24minutovém dni nedala sledovat.
- **Jedna entita = jeden záměr = jedna činnost** (žádné souběžné činnosti, např. chůze s pitím); stačí pro prototyp.
- **Události obnovy alokují** (třída `record`); proto dávky (`DavkaBodu`). Bezalokační kanál událostí by byl zásah do `SberniceUdalosti`; zatím jen měříme.
- **Smrt kořisti** jen zruší entitu; skupina, vztahy, paměť a kronika (kdo koho ulovil) čekají na `sim-pamet`, `sim-stadovost`.
- **Činnosti jsou pevný katalog sedmi** v C#; nové činnosti znamenají novou třídu `ICinnost` (cíl: pravidla v JSON, chování v kódu).
- **Přímá cesta** bez hledání: u velké zátoky entita uvízne a po `Blokovano` hledá jinou činnost; hledání cest je samostatný krok.

## Výsledky

Kód napsal `cursor-agent` (model `composer-2.5`) na PC Utalag, revidoval a dokončil Grok Bot. Testy na boxu (Release, dva běhy po sobě): **5 670 + 525 kontrol, 0 chyb**. Prahy výkonu neuvolněny. Na PC Utalag se v tomto kroku netestovalo (Janovo PC bylo offline). Profily laně, vlka a zajíce záměrně nejsou (čísla od Jana, krok `sim-zver`); testy používají vymyšlené druhy `test_*`.

| Měření (Release, nejlepší z 3 × 1 000 tiků; dva běhy sady) | Odhad | Box | PC (Utalag) | Práh v testu |
|---|---|---|---|---|
| `CinnostiSystem` N = 200 (reprezentativní vesnice) | ~0,08 ms | 0,009 ms | — | < 0,25 ms |
| `CinnostiSystem` N = 1 000 | ~0,4 ms | 0,046 ms | — | < 1 ms |
| celý tik N = 200 (potřeby + rozhodování [perioda 10] + činnosti + prostor) | ~0,3 ms | 0,090 ms | — | < 0,8 ms |
| celý tik N = 1 000 | ~1,6 ms | 0,55 ms | — | < 2,5 ms |
| alokace v tiku bez událostí (chůze 500 entit, bez dokončení) | 0 B | 0 B (činnosti + potřeby) | — | ≤ 0 B |
| alokace na jednu vydanou událost | ~100 B | ~80–84 B | — | vypsat |

Odhad N = 1 000 byl pesimistický: `CinnostiSystem` je ~0,05 ms (osmina odhadu) a celý tik ~0,55 ms, stále hluboko pod stropem 4 ms. Ve vesnici se N obyvatel střídá v pití, jídle, spánku a práci a část se hýbe (u N = 1 000 se během měření pohnulo 745 z 1 500 entit včetně zdrojů). Chůze bez dokončení alokuje 0 B; alokace padá jen na události obnovy a dokončení (~84 B/událost v tiku vesnice, ~80 B v cíleném měření u zdroje).

**Revize kódu agenta (opraveno v dřívějších commitech větve, ověřeno testem):**
- **Čas záměru se po `Hotovo` neresetoval:** když rozhodování znovu zvolilo tutéž činnost (`zastupna_prace`), zůstal starý `ZacatekHerniS` a činnost se hotovila každý další tik. Nový běh teď počítá čas od nuly (`HodnoceniZameru`); test `RestartZameruPoHotovo` (18–22 dokončení za 220 tiků místo záplavy událostí).
- **Procházka po dokončení držela starý bod** (`MaBodProchazky` zůstalo true). `Dokonci` stav vynuluje a další běh vybere nový bod; test `ProchazkaMeziBody`.
- **Náhoda brala spodní bity hashe**, rozložení úhlu a šance nebylo rovnoměrné. Teď `(h >> 11) / 2^53`; test rozsahů a střední hodnoty (`NahodaRozsahy`).
- **V tiku se činnost a pravidlo hledaly textovým porovnáním.** Nově se rozpoznají jen při změně záměru a uloží do `CinnostKomponenta` (`Provedeni`, `Pravidlo`, `Profil`).
- **Katalog místo switche** v systému; výchozí katalog je po naplnění uzavřený, vlastní činnost jde přidat do otevřeného katalogu (test `VlastniCinnost`).

**Doplnění při dokončení kroku (tento commit):**
- **Poslední krok procházky** dřív činnost ukončil, aniž by entita došla na cíl (zůstala až o jeden krok zpátky). Teď se na průchodný cíl dosáhne a teprve pak je `Hotovo`.
- **Test integrace porovnával jen počet událostí**, ne posloupnost. Teď `SequenceEqual` (stejný seed = stejný záznam).
- **Zrušený zdroj a zrušená hrozba** kontrolují i událost `NeplatnyCil`, nejen `Hotovo`.
- **Dostižení:** u 2 000 pokusů je právě jedna `UdalostLov` (smrt, nebo únik), frekvence 0,5 zůstává v 0,45–0,55.
- **Měření alokace na událost** dřív bralo první tik chůze ke zdroji (žádná událost) a hlásilo nesmyslných ~24 B. Teď se měří u zdroje po zahřátí, když události opravdu vycházejí (~80 B).
- Kontrolní test špatného typu v `provedeni` (`obnovaZaHodinu` jako text).
- `TestyCinnosti.cs` (338 řádků) rozdělen na pomoc, profily, integraci a chování (soubory ≤ 182 řádků). V PROP byla překlepem „osm činností“ — v katalogu jich je sedm.

**Zbývá / poznámky:**
- Pohyb v **reálném čase** a nevyčerpatelné zdroje schválil Jan (t1273u, pro základní simulaci); šance ulovit z hashe čeká na potvrzení.
- U velké zátoky může entita na přímé cestě uvíznout: `Blokovano` se dnes nastaví, když procházka nenajde průchodný bod (4 pokusy). Uvíznutí uprostřed cesty k už vybranému bodu, ke zdroji nebo ke kořisti zatím činnost jen zastaví na místě; hledání cest je samostatný krok.
- Čísla laně, vlka a zajíce přijdou v `sim-zver`.
