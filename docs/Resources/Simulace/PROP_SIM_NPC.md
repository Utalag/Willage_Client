# PROP: sim-npc — vesničan z profilu, denní rozvrh podle herního času, vztahové seznamy

Větev `sim-npc` (ze `sim-cinnosti`). Krok 7 z [plánu implementace jádra](PLAN_IMPLEMENTACE_JADRA.md); navazuje na [PROP sim-cinnosti](PROP_SIM_CINNOSTI.md) (činnosti se vykonávají) a [PROP sim-rozhodovani](PROP_SIM_ROZHODOVANI.md) (záměr se volí z utility skóre). Datum: 2026-12-05. Zadání Jana t1273u (schválil pohyb v m/s reálného času a nevyčerpatelné zdroje pro základní simulaci). Bez Godotu, bez NuGet, `Willage.Sim` bez reference na `Willage.Gen*`. Specifikace NPC: [NPC](../NPC/_PARAMETRY.md) (potřeby, domov, lehký `Rozvrh`).

## Cíl

Ověřit, že **2–3 vesničané z jednoho profilu humanoida (JSON)** žijí z potřeb a z lehkého denního rámce: ráno a přes den **pracují** (zástupná práce), v poledne a večer **jedí**, v noci **spí**, **pijí**, když mají žízeň a zdroj, **jsou k sobě v klidu** (whitelist) a **před predátorem utíkají** (blacklist). Rozvrh je *rámec*, ne minutový plán: nepřebíjí akutní potřebu a ohrožení života.

Co krok přidává:
1. **Profil `clovek` (role `vesnican`)** v `cs/Willage.Sim/Data/profily/` (JSON kopírovaný do výstupu). Čísla jsou **provizorní návrh, čeká na potvrzení Jana** (stejně jako u testovacích profilů; skutečná čísla laně, vlka a zajíce přijdou v `sim-zver`).
2. **Pole `rozvrh` v profilu** a jeho použití při sestavení kandidátů.
3. **Továrna `ZalozeniNpc`**: založí vesničana ze jména, polohy a počátečních potřeb (identita, poloha, činnost s domovem, záměr, potřeby, povaha, seznamy jedince; zapíše do mřížky entit).
4. **Kontrola profilu:** činnost v `rozvrh` musí být v katalogu činností a zároveň v `cinnosti` nebo `zajmy` téhož profilu.
5. **Scéna vesnice** (testy): 3 vesničané, studna, pole, predátor; jeden herní den headless; měření celého tiku.

**Mimo rozsah:** hledání cest, domov jako cíl chůze (spí se tam, kde NPC právě je; návrh na pozdější krok), pracoviště jako místo, rodina, trh, paměť a vztahy, vnímání, vlastní profily laně, vlka a zajíce (`sim-zver`), napojení na Godot, AI textová vrstva.

## Rozhodnutí (návrhy, čekají na potvrzení Jana)

- **Rozvrh je vázaný na herní čas dne** (hodina = `(HerniSekundy mod 86 400) / 3 600`), ne na počasí (otevřená otázka 5 v [NPC](../NPC/_PARAMETRY.md)). Důvod: herní den je zrychlený a čas dne už simulace má.
- **Rozvrh jako bonus k skóre, ne jako tvrdý příkaz.** Úsek `{odHodina, doHodina, cinnost, bonus, potreba?, minPotreba?}` přičte `bonus` ke skóre již existujícího kandidáta téže činnosti (`cinnosti` nebo `zajmy`), když je hodina v úseku (úsek přes půlnoc: `odHodina` > `doHodina`) **a** zvolená potřeba je ≥ `minPotreba` (ospalý spí v noci, nenajedený jí v době jídla; spánek se hned po nasycení znovu nevybírá). Úsek sám kandidáta **nevytváří**.
- **Denní cíl** je činnost aktivního úseku rozvrhu (pomocná funkce `Rozvrh.AktivniCinnost(profil, hodina)` pro testy a pro pozdější UI); samostatná komponenta cíle se nezakládá.
- **Vztahové seznamy:** vesničané mají na whitelistu roli `vesnican` (klid mezi sebou), na blacklistu druh `vlk_obecny` a roli `dravec` (útěk). Ostatní jsou „bez zařazení“. Výjimky jedince zůstávají v `SeznamyKomponenta` (paměť a vztahy až později).
- **Práce je zástupná:** stojí na místě `trvaniS` herních sekund a znovu se zvolí; místo práce a cesta k němu až s hledáním cest.

## Návrh (C# v `Willage.Sim`)

```csharp
// Profily
public sealed record PravidloRozvrhu(string Cinnost, double OdHodina, double DoHodina, double Bonus,
                                      DruhPotreby? Potreba, double MinPotreba);
// ProfilDruhu: public IReadOnlyList<PravidloRozvrhu> Rozvrh { get; init; }
// JSON: "rozvrh": [{"cinnost":"spat","odHodina":22,"doHodina":6,"bonus":0.6,"potreba":"unava","minPotreba":20}, ...]
// kontrola: odHodina a doHodina v <0, 24>, odHodina != doHodina, bonus >= 0, minPotreba 0–100 (jen s potrebou),
//           neznámá vlastnost / špatný typ → InvalidDataException (jako u ostatních polí)

// Rozhodovani
public static class Rozvrh
{
    public static double HodinaDne(double herniSekundy);                         // 0 <= h < 24
    public static bool JeVUseku(PravidloRozvrhu u, double hodina);               // včetně přes půlnoc, od včetně, do vyjma
    public static string? AktivniCinnost(ProfilDruhu profil, double hodina, in PotrebyKomponenta potreby); // první aktivní úsek, jinak null
    public static double Bonus(ProfilDruhu profil, string cinnost, double hodina, in PotrebyKomponenta potreby); // součet aktivních úseků téže činnosti
}
// SestaveniKandidatu.Sestav(profil, potreby, okoli, kandidati, hodinaDne): kandidátům z cinnosti a zajmy přičte Rozvrh.Bonus; bez alokací.
// HodnoceniZameru.Prepocitej počítá hodinu z herniS, která už je v signatuře.

// Entity
public sealed record ZadaniNpc(string Jmeno, double X, double Z, PotrebyKomponenta Potreby, string Povaha = "klidná");
public static class ZalozeniNpc { public static EntitaId ZalozNpc(this SvetSimulace svet, string druh, ZadaniNpc zadani); }
```

`KatalogCinnosti.Over` doplní kontrolu `rozvrh`. Soubory krátké (≤ ~200 řádků), česká jména.

Profil `clovek` (provizorní hodnoty k ladění v testu): chůze 1,4 m/s, běh 4,2, plížení 0,8; `cinnosti`: zástupná práce (základ 0,2), spánek (potřeba únava, váha 0,8, není krátká), procházka (základ 0,1); `zajmy`: pít (žízeň, cíl `zdroj_vody`), jíst (hlad, cíl `zdroj_jidla`); rozvrh: práce 8–17 (bonus 0,5), jídlo 7–8, 12–13, 18–19 (bonus 0,5, `minPotreba` hladu 25), spánek 22–6 (bonus 0,6, `minPotreba` únavy 20); `provedeni`: pít 360 b/h, jíst 240 b/h, spát 12 b/h (osm hodin spánku stačí na 80 bodů), práce 1 800 s, procházka 25 m, útěk do 40 m.

## Testy (konzolový běžec, styl `T.Je`; žádná prázdná tvrzení `T.Je(true, …)`)

| Oblast | Co se ověří |
|---|---|
| profil `rozvrh` | načtení polí; každá kontrola (neznámá vlastnost, špatný typ, hodina mimo 0–24, `od == do`, záporný bonus, `minPotreba` mimo 0–100 nebo bez potřeby) → `InvalidDataException`; `Over`: činnost mimo katalog nebo mimo `cinnosti`/`zajmy` → chyba; skutečný profil `clovek` projde |
| rozvrh | `HodinaDne` (0, 3 600 → 1, 86 400 → 0, 90 000 → 1); `JeVUseku` včetně půlnoci a hran; `Bonus` s prahem potřeby a součtem; `AktivniCinnost` |
| kandidáti | bonus se přičte jen v úseku a jen při potřebě ≥ `minPotreba`; bez kandidáta téže činnosti úsek nic nepřidá; ve stejnou hodinu dá stejný vstup stejné skóre |
| továrna | `ZalozNpc` založí všechny komponenty a zapíše do mřížky; domov = poloha založení |
| seznamy | vesničan–vesničan = `Bezpeci`, vesničan–vlk (`vlk_obecny`) a role `dravec` = `Ohrozeni`, cizí druh = bez zařazení; vesničani se nikdy neutíkají navzájem |
| predátor | predátor v dosahu → záměr `utikat` s cílem predátor, NPC se od něj vzdaluje a dál než `bezpecnaVzdalenost` stojí |
| rozhodnutí v čase | stejný NPC ve 3:00 s únavou 50 volí `spat`, v 10:00 s tou samou únavou `zastupna_prace`; ve 12:15 s hladem 40 `jist` (cíl pole), v 15:00 ne; ve 3:00 s únavou 5 nespí |
| herní den | 3 vesničané, studna, pole, start 6:00, 14 400 tiků (24 min): každý aspoň jednou dokončil `spat`, `jist`, `pit` a `zastupna_prace` (`Splneno`); `spat` v noci (22–6), práce ve dne (8–17, s tolerancí na dokončení); potřeby nikdy mimo 0–100; stejný seed = stejná posloupnost událostí |
| hráč | postava s `JeHracovaPostava` se rozvrhem nehne |
| výkon | viz níže |

## Výkon a rozpočet (odhad před kódem)

Rozvrh přidá k přepočtu entity pár porovnání (profil má jednotky úseků): **odhad < 0,3 µs na přepočet**, tedy v rámci šumu (přepočet ~10 µs). Celý tik se vesničany a rozvrhem zůstává blízko hodnot z `sim-cinnosti`.

| Měření | Odhad | Práh v testu |
|---|---|---|
| celý tik N = 200 vesničanů (potřeby + rozhodování [perioda 10] + činnosti + prostor) | ~0,1 ms | < 0,8 ms |
| celý tik N = 1 000 | ~0,6 ms | < 2,5 ms |
| scéna 3 vesničanů, celý herní den | průměr < 0,05 ms | < 0,5 ms |
| alokace v tiku při chůzi bez událostí | 0 B | ≤ 0 B |

Měří se v Release po zahřátí, nejlepší ze 3 × 1 000 tiků. **Neuvolňovat prahy.** Je-li měření 2× a víc horší než odhad, najdi a oprav příčinu.

## Rizika a otevřené body

- **Čísla profilu jsou provizorní** (váhy, prahy, délky úseků); vyladí se až s Janem.
- **Spánek bez domova:** NPC spí tam, kde stojí. Cesta domů a pracoviště čekají na hledání cest (samostatný krok).
- **Rozvrh jako bonus** může při špatných číslech přebít nebo naopak zanedbat potřebu; test denního cyklu to hlídá, ladění vah je ruční.
- **Zdroje (studna, pole) jsou nevyčerpatelné** (schváleno t1273u).
- **Potřeby rostou globálně** (`RustPotreb` ve světě, ne po profilech); rychlosti růstu za druh přijdou, až budou čísla od Jana.

## Výsledky

Hotovo na větvi `sim-npc` (2026-12-05). Kód napsal cursor-agent (composer-2.5) na PC Utalag, revidoval a opravil Grok Bot.

**Testy:** `Willage.Sim.Testy` **92 154 kontrol, 0 chyb** (box dva běhy, PC jeden běh), `Willage.Sim.Gen.Testy` **525 kontrol, 0 chyb** (box i PC). Build `-warnaserror`, 0 varování. Prahy neuvolněny.

| měření (Release) | rozpočet | box | PC Utalag |
|---|---|---|---|
| celý tik N = 200 (s činnostmi, 300 entit) | < 0,8 ms | 0,09 ms | 0,09 ms |
| celý tik N = 1 000 (1 500 entit) | < 2,5 ms | 0,57 ms | 0,52 ms |
| scéna 3 vesničanů, herní den | < 0,5 ms | 0,002 ms | 0,0015 ms |
| alokace při chůzi (rozhodování i činnosti) | 0 B | 0 B | 0 B |
| alokace jedné události | – | ~84 B | ~84 B |

**Nálezy revize (opraveno):**
- Agent přidal zástupné profily zdrojů a vlka: odstraněny (vlk patří do `sim-zver`, zdroje profil nepotřebují).
- `doHodina` 24 (konec dne) se odmítala: povoleno, s testem.
- Slabé testy (triviální fragment chybové zprávy, `Pocet >= 1`, den ověřený jen přes `Any`, odečet základny u alokací) zpřísněny. Test dne teď vzorkuje stav každou sekundu: v noci spí aspoň polovinu času, ve dne nespí a pracuje aspoň polovinu, ≥ 2 jídla, ≥ 3 napití, ≥ 3 dokončené práce.
- **Kmitání záměru:** agent zakryl kmitání (pít/jíst/spát se přepínaly v po sobě jdoucích tikách) zvýšením `hotovoKdyzPod` na 22 a rychlým spánkem. Příčina: rozdělaná činnost, která sama snižuje svou potřebu, ztrácí skóre a přebije ji jiný kandidát dřív, než se dokončí. Oprava v kódu: `ZamerKomponenta.SkoreZvoleni`, přepnutí se porovnává s větším z aktuálního a zvoleného skóre (závazek), dokud záměr nestojí za zahození. Regresní test: změn záměru za herní den ≤ 45 (bez opravy 58–62, s opravou 31–34) a žádné přepnutí do 3 tiků po předchozím. Mutace „bez závazku“ test shodí.
- Mutace `Bonus` = 0 a rozbitý úsek přes půlnoc shodí 5 testů každá.
- Zkoušená a **neponechaná** oprava: vracení odloženého záměru jen když je konkurenceschopný. V konečném ladění se neprojevila, proto nezůstala. Hrozí-li dvojice událostí po každém `Hotovo`, vrátit se k ní.

**Odchylky čísel profilu od PROP (provizorní, čekají na Jana):** `hotovoKdyzPod` zpět na 3 / 3 / 8 (agent měl 22 / 22 / 15); `spat` váha 0,2 (agent 0,85) a obnova 12 za hodinu (agent 45), aby noc trvala hodiny a večerní zdřímnutí nepřebíjelo práci; sazby růstu potřeb ve scéně hlad 5, žízeň 7, únava 4 za herní hodinu (agent 18 / 24 / 14).

**Omezení:** potřeby rostou i během spánku (`RustPotreb` je globální), spánek proto musí obnovovat víc, než únava roste; spánek se přerušuje žízní kolem druhé až třetí hodiny ráno. NPC nemá domov ani pracoviště. Rozvrh je vázán na herní čas dne, ne na počasí (návrh, čeká na Jana).
