# PROP: sim-zver — laň, zajíc a vlk z profilů; pastva, útěk, lov

Větev `sim-zver` (z `sim-npc`, 4e78041). Krok 8 z [plánu implementace jádra](PLAN_IMPLEMENTACE_JADRA.md); navazuje na [PROP sim-npc](PROP_SIM_NPC.md), [PROP sim-cinnosti](PROP_SIM_CINNOSTI.md) (lov, útěk, činnosti) a [PROP sim-rozhodovani](PROP_SIM_ROZHODOVANI.md) (utility skóre, závazek). Datum: 2026-12-05. Zadání Jana t1274u („pokračuj“; čísla NPC zůstávají provizorní). Bez Godotu, bez NuGet, `Willage.Sim` bez reference na `Willage.Gen*`.

## Cíl

Ověřit, že **zvěř používá stejné jádro jako NPC**: tři druhy se založí z JSON profilů a bez nového rozhodovacího kódu:
- **laň** a **zajíc** se **pasou** (jíst u nevyčerpatelného zdroje potravy), **pijí**, **odpočívají** (spát), bloumají a při **blízkém predátoru prchají**;
- **hladový vlk** si vybere kořist podle stávajícího vzorce priority (**síla potřeby × hodnota cíle × hyperbolický faktor vzdálenosti**), přikrade se, **honí ji** a po dostižení nastane právě jedno: **kořist zemře** (entita se zruší a vlkovi klesne hlad), nebo **uteče živá**. Najedený vlk kořist neloví.

Co krok přidává:
1. **Tři profily** v `cs/Willage.Sim/Data/profily/`: `jelen_evropsky` (role `lan`), `zajic_polni` (role `zver`), `vlk_obecny` (role `dravec`). Čísla jsou **návrh, čeká na potvrzení Jana** (viz tabulka níže).
2. **Továrna zvěře**: `ZalozZver(druh, role, zadani)`; sdílí kód s `ZalozNpc` (jedna soukromá společná metoda, žádná kopie).
3. **Scéna zvěře** v testech: voda, pastvina, lani, zajíc, vlk, vesničané; test dne, útěku, lovu, výběru kořisti a výkonu.

## Co už existuje a použije se (bez duplicit)

| potřeba kroku | už hotovo | změna |
|---|---|---|
| výběr kořisti podle priority | `SestaveniKandidatu` (`zajmy`: potřeba × hodnota × `FaktorVzdalenosti`) | žádná, jen data v profilu vlka (`zajmy`: `lovit` → cíl druhu) |
| lov (plížení, honička, dostižení, smrt / útěk, pauza po neúspěchu) | `LovitCinnost`, `FazeLovu`, `UdalostLov`, pole `provedeni.lovit` | žádná; hrozí-li díra, opraví se tam, ne v novém souboru |
| útěk | `UtikatCinnost`, `reakceOhrozeni`, `Vztah.Ohrozeni` z blacklistu | žádná |
| pastva, pití, odpočinek | `JistCinnost`, `PitCinnost`, `SpatCinnost` + nevyčerpatelné zdroje (t1273u) | žádná |
| závazek proti kmitání, hystereze | `HodnoceniZameru` (`SkoreZvoleni`) | žádná |
| rušení uloveného | `KeZruseni` → `RegistrEntit.Zrus` | ověřit testem (mřížka, cíle ostatních) |
| založení entity | `ZalozNpc` (roli napevno `vesnican`) | zobecnit na společnou metodu s rolí |

## Profily (návrh, čeká na potvrzení)

| pole | jelen_evropsky (laň) | zajic_polni | vlk_obecny |
|---|---|---|---|
| `polomerHledaniM` (**zástupné vnímání**) | 30 | 25 | 40 |
| `polovicniVzdalenostM` | 10 | 8 | 15 |
| `hystereze` / `prahSpechu` / `prahPrilezitosti` / `prahZahozeni` | 0,04 / 0,7 / 0,12 / 0,06 | 0,04 / 0,7 / 0,12 / 0,06 | 0,03 / 0,9 / 0,2 / 0,1 |
| `reakceOhrozeni`, `vahaOhrozeni` | utikat, 10 | utikat, 14 | utikat, 12 (zatím bez blacklistu) |
| whitelist / blacklist | `lan` / `vlk_obecny`, `dravec` | – / `vlk_obecny`, `dravec` | – / – |
| rychlost chůze / běh / plížení (m/s) | 1,0 / 7,0 / 0,6 | 1,2 / 8,0 / 0,6 | 1,4 / 9,0 / 0,6 |
| `cinnosti` | procházet 0,1 (krátká); spát váha 0,4 (únava) | procházet 0,1 (krátká); spát váha 0,4 | procházet 0,3; spát váha 0,4 |
| `zajmy` | pít → `zdroj_vody` 2,8; jíst → `zdroj_jidla` 2,2 | totéž | pít → `zdroj_vody` 2,8; **lovit** (hlad) → `jelen_evropsky` 3,0, `zajic_polni` 2,0 |
| pít / jíst (obnova za h, dávka, dosah, hotovo pod) | 360, 6, 2,5, 3 / 120, 5, 2, 3 | totéž | pít jako laň; jíst není (vlk jí jen z úlovku) |
| spát (obnova za h, dávka, hotovo pod) | 12, 4, 8 | 12, 4, 8 | 12, 4, 8 |
| procházet, utíkat | poloměr 20, bezpečná 40 | 15, 45 | 30, 40 |
| lovit | – | – | `jednorazova` 60, dosah 1,2, `polomerM` (honička) 22, šance dostižení 0,5, pauza po neúspěchu 36 s, stres kořisti po úniku 20 |

Poznámky: druhy jsou jména ze specifikací ([jelen evropský](../Zivocichove/Strunatci/Savci/Jelenoviti/Jelen/JelenEvropsky/_PARAMETRY.md), [zajíc polní](../Zivocichove/Strunatci/Savci/Zajicoviti/Zajic/ZajicPolni/_PARAMETRY.md), [vlk obecný](../Zivocichove/Strunatci/Savci/Psoviti/Vlk/VlkObecny/_PARAMETRY.md)); laň je role samice jelena, ne nový druh. Rychlosti jsou herní návrh (specifikace žádné nemají); vlk běží o 2 m/s rychleji než laň a o 1 m/s než zajíc, takže zajíc se dostihne jen z krátké vzdálenosti nebo v koutě. Vesničané mají `vlk_obecny` a `dravec` na blacklistu už z kroku `sim-npc`.

## Rozhodnutí a návrhy

- **Pastva je `jíst` u zdroje `zdroj_jidla`** (nevyčerpatelný, t1273u), samostatná činnost `pastva` se nezavádí. Odpočinek je `spát`.
- **Vnímání je jen poloměr** (`polomerHledaniM`): predátor v poloměru = `Vztah.Ohrozeni`, mimo něj neexistuje. **Zástupné**: chybí všímavost (`sim-vsimavost`), paměť (`sim-pamet`) a stádovost (`sim-stadovost`: laně se zatím neplaší navzájem jen kvůli whitelistu, neprchají společně, žádný sdílený poplach). V kódu a datech označit komentářem „ZÁSTUPNÉ do sim-vsimavost“.
- **Vlk reaguje na hlad jen vzorcem** (žádný příznak „lovec“): najedený vlk nedosáhne skóre procházky, hladový ano. Ověří test prahu hladu.
- **Šance dostižení 0,5 z hashe zůstává** ze `sim-cinnosti` (čeká na Janovo potvrzení, t1273u); lov jí tedy často selže a po pauze se opakuje.
- **Smrt** je zrušení entity; mrtvola, potrava z mrtvoly a rozklad nejsou (omezení). Hlad vlka klesne o `jednorazova` hned při dostižení.
- **Nevyčerpatelné zdroje**: pastvina a voda zůstávají; žádná konkurence o místo.

## Návrh (C#)

```csharp
// Entity/ZalozeniNpc.cs (zobecnění, žádný nový soubor)
public static EntitaId ZalozZver(this SvetSimulace svet, string druh, string role, ZadaniNpc zadani);   // role: "lan" | "zver" | "dravec"
// ZalozNpc a ZalozZver volají společné ZalozZProfilu(druh, role, zadani); vlastnosti se nezdvojují.
```
Ostatní jsou data (JSON) a testy. Nový produkční kód jen tam, kde se při testech ukáže chyba jádra (oprava s regresním testem).

## Testy (`Willage.Sim.Testy`, `T.Je` styl, bez prázdných assertů, prahy se neuvolňují)

| oblast | co se ověří |
|---|---|
| profily | tři profily se načtou a projdou `KatalogCinnosti.Over`; lan a zajíc mají vlka na blacklistu; vlk loví jen druhy, které jsou v `zajmy` a nikdy vlastní druh; špatná hodnota v profilu → `InvalidDataException` (stávající testy zůstanou) |
| továrna | `ZalozZver`: identita (druh, role), poloha, činnost, záměr, potřeby, povaha, seznamy, mřížka; `ZalozNpc` se chová stejně jako dřív |
| útěk | laň s vlkem v poloměru → záměr `utikat`, vzdálenost roste až k bezpečné; vlk mimo poloměr → žádný útěk; po odchodu vlka se vrátí k pastvě |
| výběr kořisti | skóre kandidáta = hlad × hodnota × faktor vzdálenosti (číselně, tolerance); bližší kořist vyhraje při stejné hodnotě, laň z blízka vs zajíc z dálky podle vzorce; **hlad ≤ 20 → žádné `lovit`**, hlad 80 do 40 m → `lovit` |
| lov | s pevným seedem: honička končí smrtí (entita zrušena, hlad klesne o 60, `UdalostLov` Smrt, mřížka bez entity, cíl nikdo jiný nemá) nebo únikem (kořist žije, vlk má pauzu); vlk nelovícího se sytého druhu; cíl zrušený jinou událostí → bez výjimky |
| den | scéna (3 NPC, 4 laně, zajíc, vlk, voda, pastvina) 24 herních minut: zvěř jí a pije aspoň jednou, potřeby v 0–100, determinismus (stejný seed = stejné události i stavy), změn záměru za herní den na jedinec ≤ mez, žádné přepnutí do 3 tiků |
| výkon | celý tik N = 200 a N = 1 000 (smíšeně NPC, laně, zajíci, vlci, zdroje), scéna prototypu, alokace |

Kontrola mutací (musí shodit test): vzorec priority bez vzdálenosti; hlad vlka po dostižení nesnížen; mrtvá kořist nezrušena; blacklist vynechán.

## Rozpočet výkonu

| měření | rozpočet |
|---|---|
| celý tik N = 200 (smíšená scéna) | < 0,8 ms |
| celý tik N = 1 000 (smíšená scéna) | < 2,5 ms |
| scéna prototypu (3 NPC + 4 laně + zajíc + vlk), průměr přes den | < 0,5 ms |
| alokace v ustáleném stavu (chůze, útěk, honička, bez událostí) | 0 B (událost ≈ 84 B) |

Je-li měření 2× a víc horší než odhad, najít a opravit příčinu.

## Rizika a otevřené body

- **Čísla jsou provizorní** (rychlosti, poloměry, váhy, `jednorazova`); vyladí se s Janem. Rychlosti a výdrž (únava při honičce) chybí.
- **Zástupné vnímání** (poloměr bez překrytí, větru a plížení) a žádná stádovost; nahradí `sim-vsimavost`, `sim-pamet`, `sim-stadovost`.
- **Zajíc je rychlejší než zdá** v krátké honičce; chycení závisí na seedu (hash 0,5), test lovu proto používá pevný seed a ověřuje oba výsledky zvlášť.
- **Žádná mrtvola ani potrava z ní**, žádné smečky, teritorium je jen poloměr procházky.

## Výsledky

(doplní se po implementaci a měření)
