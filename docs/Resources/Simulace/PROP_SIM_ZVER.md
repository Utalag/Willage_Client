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
| `polomerHledaniM` (**zástupné vnímání**) | 40 | 35 | 40 |
| `polovicniVzdalenostM` | 10 | 8 | 15 |
| `hystereze` / `prahSpechu` / `prahPrilezitosti` / `prahZahozeni` | 0,04 / 0,7 / 0,12 / 0,06 | 0,04 / 0,7 / 0,12 / 0,06 | 0,03 / 0,9 / 0,2 / 0,1 |
| `reakceOhrozeni`, `vahaOhrozeni` | utikat, 10 | utikat, 14 | utikat, 12 (zatím bez blacklistu) |
| whitelist / blacklist | `lan` / `vlk_obecny`, `dravec` | – / `vlk_obecny`, `dravec` | – / – |
| rychlost chůze / běh / plížení (m/s) | 1,0 / 7,0 / 0,6 | 1,2 / 8,0 / 0,6 | 1,4 / 9,0 / 0,6 |
| `cinnosti` | procházet 0,1 (krátká); spát váha 0,4 (únava) | procházet 0,1 (krátká); spát váha 0,4 | procházet 0,3; spát váha 0,4 |
| `zajmy` | pít → `zdroj_vody` 2,8; jíst → `zdroj_jidla` 2,2 | totéž | pít → `zdroj_vody` 2,8; **lovit** (hlad) → `jelen_evropsky` 3,0, `zajic_polni` 2,0 |
| pít / jíst (obnova za h, dávka, dosah, hotovo pod) | 360, 6, 2,5, 3 / 120, 5, 2, 3 | totéž | pít jako laň; jíst není (vlk jí jen z úlovku) |
| spát (obnova za h, dávka, hotovo pod) | 12, 4, 8 | 12, 4, 8 | 12, 4, 8 |
| procházet, utíkat | poloměr 20, bezpečná 30 | 15, 25 | 30, 30 |
| lovit | – | – | `jednorazova` 60, dosah 1,2, `polomerM` (honička) 35, šance dostižení 0,5, pauza po neúspěchu 600 herních s (= 10 s reálně), stres kořisti po úniku 20 |

Odchylky od prvního návrhu (zjištěno při revizi): vnímání laně a zajíce 40 / 35 m místo 30 / 25 a bezpečná vzdálenost 30 / 25 m místo 40 / 45 (útěk musí končit uvnitř vnímání, jinak zvíře po konci útěku šlo zpět do dosahu vlka a kmitalo na hranici vnímání); honička vlka od 35 m místo 22 (z 22 m se bdělá kořist nikdy nedostihla); pauza po neúspěchu 600 herních s místo 36 (36 herních sekund je 0,6 s reálně, tedy žádná pauza).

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
| výběr kořisti | skóre kandidáta = hlad × hodnota × faktor vzdálenosti (číselně, tolerance); bližší kořist vyhraje při stejné hodnotě, laň z blízka vs zajíc z dálky podle vzorce; sytý vlk (hlad 15) z 8 m neloví, hlad 80 ve 40 m loví (prahem je vzorec: při hladu 20 a kořisti do ~8 m už `lovit` přebije procházku, ne pevné číslo) |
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

Hotovo na větvi `sim-zver` (2026-12-05). Kód a první testy napsal cursor-agent (composer-2.5) na PC Utalag, revidoval a opravil Grok Bot.

**Testy:** `Willage.Sim.Testy` **367 963 kontrol, 0 chyb** (box dva běhy, PC jeden běh), `Willage.Sim.Gen.Testy` **525 kontrol, 0 chyb** (box i PC). Build `-warnaserror`, 0 varování, prahy neuvolněny.

| měření (Release) | rozpočet | box | PC Utalag |
|---|---|---|---|
| celý tik N = 200 (smíšeně NPC, laně, zajíci, vlci, zdroje) | < 0,8 ms | 0,04 ms | 0,04 ms |
| celý tik N = 1 000 (smíšeně) | < 2,5 ms | 0,34–0,36 ms | 0,33 ms |
| scéna prototypu (3 NPC + 4 laně + zajíc + vlk), průměr přes den | < 0,5 ms | 0,0027 ms | 0,0024 ms |
| alokace: honička a útěk ustáleně (65 tiků, skutečné rozhodování i činnosti) | 0 B | 0 B | 0 B |
| alokace ve velké scéně | – | ≈ 97 B na událost (jen události) | ≈ 96 B na událost |

**Nálezy revize (opraveno):**
- **Jádro: lovec přeskakoval mezi stejně dobrými cíli.** `SestaveniKandidatu` nechával za každý zájem jen nejlepší cíl; když aktuální cíl těsně předběhl jiný, ztratil skóre 0, závazek ani hystereze se na něj nevztahovaly a vlk měnil kořist v každém přepočtu (nikdy žádnou nehonil; v den s vlkem 1 054 změn záměru a 0 lovů). Oprava: aktuální cíl rozdělané činnosti zůstává kandidátem. Platí to i pro vesničany s více zdroji. Regresní test (dvě laně, vzdálenosti se prohazují) a mutace „bez opravy“ ho shodí; po opravě 4 smrti a 4 úniky za den, změn záměru nejvýš 48.
- **Jádro: odložený záměr se vracel po každém `Hotovo`,** i když ho nejlepší kandidát přebíjel o víc než hysterezi (dvojice přepnutí do 2–3 tiků). Oprava z kroku `sim-npc` (původně nenechaná, protože se tam neprojevila) se tu prokázala: bez ní padá kontrola „žádné přepnutí do 2 tiků“.
- **Kmitání na hranici vnímání:** bezpečná vzdálenost větší než vnímání (návrh PROP) dělala z útěku kmitání zvíře–voda–vlk. Profily upraveny (viz odchylky), test profilů hlídá bezpečná < vnímání. Profil vesničana (bezpečná 40 > vnímání 35) tuto podmínku porušuje; čísla NPC Jan nechal provizorní (t1274u), proto beze změny, viz omezení.
- Agent zkrátil den na 1 440 tiků (desetina dne), aby prošla mez změn záměru, a vlk ve „dni“ stál 280 m daleko, takže se v testu nikdy neloví. Dnes: celý den (14 400 tiků) ve dvou scénách (vlk daleko; vlk v pastvině), lov od začátku do konce s produkčními profily (dřív jen ručně nastavený záměr a uměle krátká vzdálenost 0,6 m), útěk do bezpečné vzdálenosti a návrat k pastvě, pauza po neúspěchu.
- Slabé kontroly (`hlad ≤ 20: žádné lovit nad prah 0,5`, „návrat k pastvě“ ověřený čistou funkcí bez scény) nahrazeny scénou; alokace se měří přes skutečné rozhodování (dřív jen činnosti s ručně nastavenými záměry); `System.Random` ve scéně výkonu nahrazen vlastním generátorem.
- Mutace, které test shodí: priorita bez vzdálenosti, hlad vlka po dostižení nesnížen, mrtvá kořist nezrušena, laň bez blacklistu, cíl lovu neudržen, odložený záměr bez kontroly.

**Návrh, čeká na potvrzení Jana:** všechna čísla profilů (rychlosti 1,0 / 7,0, 1,2 / 8,0, 1,4 / 9,0 m/s; vnímání; bezpečné vzdálenosti; hodnoty kořisti 3,0 a 2,0; `jednorazova` 60; pauza 600 herních s; šance dostižení 0,5 z hashe).

**Omezení:**
- Vnímání je jen poloměr (zástupné do `sim-vsimavost`): laň prchá i před sytým vlkem, plížení kořist neukryje, vlk se bdělé kořisti dostihne jen z krátké vzdálenosti nebo díky vyšší rychlosti (9 proti 7 a 8 m/s); žádná výdrž ani únava při honičce.
- Zvíře za bezpečnou hranicí stojí a čeká, dokud je vlk ve vnímání (nepije, nepase); bez paměti (`sim-pamet`) se k vodě nevrací oklikou.
- Žádná mrtvola ani potrava z ní, žádný příchod nové zvěře: vlk v pastvině za jeden herní den uloví 4 z 5 kořistí.
- Zvěř se pase a pije po malých dávkách (za den dohromady 71 jídel a 152 napití pěti kořistí, až 97 změn záměru na zvíře), protože skóre zájmu přebije procházku už při nízké potřebě; vyladí se s Janem.
- Stádovost, sdílený poplach a skupiny laní patří do `sim-stadovost`.
- Profil vesničana: bezpečná vzdálenost 40 m je větší než vnímání 35 m, takže NPC může na hranici vnímání před vlkem kmitat; opravit s čísly Jana.
