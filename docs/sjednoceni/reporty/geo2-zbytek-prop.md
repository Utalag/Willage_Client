# PROP: zbytek času bloku GEO2 mimo `GeoVrstvy.Hranice` (krok 1 ze schválených tří, Jan 1075u)

Větev `geo2-zbytek` (z `geo2-pomaly-blok` 8247236). Jen bitově shodné změny; algoritmus a výstup se nemění.

## Výchozí stav
Po E11 (viz `geo2-pomaly-blok-prop.md`) tráví blok seed 7 (1664,1728) ~68 % času sloupců v `Hranice` (čítač s hodinami), zbytek ~32 % je
mimo: `KontaktniPasmo.Nejblizsi` (2,2 M volání na blok), 3D šum `VNoise` (šířka pásma), `TvarE84Index.Vyber`, průchod chronologií, segmentace.
Rozklad čítači byl hrubý a `dotnet-trace` byl nečitelný.

## Postup
1. Profil `perf` (Linux, `DOTNET_PerfMapEnabled=1`, `DOTNET_EnableWriteXorExecute=0`, aby šly přeložit JIT symboly) na
   `--jen=GEO2POMALY --seed=7 --blok=1664,1728,0.5` → vlastní a inkluzivní podíly funkcí.
2. Pro každou kandidátní funkci: návrh bitově shodné úpravy (stejné pořadí operací), referenční implementace v testu, porovnání po bitech.
3. Ověření: otisky bloků (`EA7EE5D22E5DBA98`, `2F18B4AE92E6F18C`, `3C1D6022947DBDA1`), `--jen=GEO2` OK 228, celá sada OK 752,
   V8 seed 7 (1664,1728) a seed 100 (3904,1344) beze změny.
4. Měření před/po: box (`GEO2POMALY` součet času sloupců, V8 „GEO2 sloupce“), potvrzení na PC.

## Hypotézy
- Z1: `MaskaPevniny.Per` volá `fmod` (C# `%` na double) i tam, kde |d| < perioda (téměř vždy) → zkratka je bitově shodná (fmod vrací pro |d| < |p| přesně d).
- Z2: hledání nejbližšího bodu plochy (`PlochaVrstevAdaptivni.Nejblizsi`, `HledaniPlochy.Trojuhelnik`) a index útvarů (`IndexUtvaruE84.Kandidati`,
  `TvarE84Index.Vyber`) mají alokace nebo opakované výpočty, které jde odstranit bez změny výsledku.
- Z3: část času je v nižších úrovních JIT (Tier0 / instrumentované kódy); nastavení běhového prostředí (ne kód) to může zmenšit. Výsledek se nemění
  (JIT nesmršťuje násobení a sčítání do FMA), ale je to nastavení hostitele, ne knihovny → jen změřit a zapsat jako návrh.

## Kritérium
Úspěch = měřitelné zrychlení „GEO2 sloupce“ na boxu i PC při bitově stejném výstupu. Neúspěch se zapíše také (negativní výsledky).

## Výsledky

### Z0. Profil (`perf`, seed 7 (1664,1728), krok 0,5 m, 8 vláken; inkluzivní podíly vzorků celého běhu vč. kontextu)
`perf` s mapou JIT funguje (`dotnet-trace` ne): je třeba `DOTNET_EnableWriteXorExecute=0`, jinak jsou JIT rámce „memfd:doublemapper“.
Před úpravami: `MaskaPevniny.MSev` 14 % (z toho `fmod` 5,8 % – C# `%` na double v `Per`/`DoSevu`), `tanh` 2,1 %, GC (libcoreclr) ~12–13 %,
`Zastupci` 19–21 % (šum `OktavaP` + `MocnostN01` + hash `UP`/`SplitMix64`), `KontaktniPasmo.Nejblizsi` 5–6 % (`PlochaVrstevAdaptivni.Nejblizsi` +
`HledaniPlochy.Trojuhelnik`), `TvarE84Index.Vyber` ~5 %, `VNoise` (šířka pásma) ~1,6 %, samotný průchod chronologií a segmentace ~4 %.
Pozn.: velká část „zbytku 32 %“ z čítače byla ve skutečnosti `MSev`/GC/zástupci, které se volají i mimo `Hranice` (povrch a zásobník vlastního sloupce).

### Z1–Z3. Úpravy (vše bitově shodné)
| krok | commit | co | `Hranice` µs / kB (box, 1 vl.) |
|---|---|---|---|
| výchozí | 8247236 | – | ~9,0 / 2,7 |
| Z1 | c9f4196 | `MaskaPevniny.Per` a `DoSevu`: `fmod` jen pro \|d\| ≥ perioda (jinak vrací fmod přesně d, i −0 a NaN) | (povrch, kontext) |
| Z2 | 6396ca7 | `MapaHornin.HorninyDo` + vláknové pracovní seznamy pro horniny a zástupce, předalokované seznamy vrstev a výstupu | 7,9 / 1,0 |
| Z3 | 85f2c4c | `Zastupci`: při přítomnosti 0 se mocnost nepočítá (t·0 je ±0 nebo NaN a `Maxf(·, 0.0)` vrací vždy přesně +0.0) | 7,4 / 1,0 |

**Bitová shoda:** `--jen=GEO2ZBYTEK` (`Per` × `PerReference`, 2,4 M porovnání vč. ±0, NaN, ±∞, hraničních hodnot ±p, p±ulp: 0 rozdílů);
`--jen=GEO2HRBENCH` (`Hranice` × reference se starými zástupci 200 000 sloupců, `Horniny` × reference 200 000, `GeoVrstvy.Hranice` × reference 50 000: 0 rozdílů);
otisky bloků beze změny (`EA7EE5D22E5DBA98`, `2F18B4AE92E6F18C`, `3C1D6022947DBDA1`; při kroku 1,0 m `5C19F4DDB9DCA6C0`, `685158D069218548`);
`--jen=GEO2` OK 228, celá sada OK 752; V8 seed 7 (1664,1728) 51 412 / 105 / 45 425 / 5 882 / 0 a seed 100 (3904,1344) 547 628 / 1 641 / 525 909 / 20 078 / 0 beze změny.

**Čas (box):** box je sdílený (běží na něm cizí proces se 100 % jednoho jádra), proto A/B střídavě starý build (8247236) × nový,
krok 1,0 m, 4 vlákna, součet času sloupců:
| blok | 8247236 | po Z1–Z3 | změna |
|---|---|---|---|
| seed 7 (1664,1728), 3 běhy | 3,67 / 3,57 / 3,53 s | 2,83 / 2,92 / 2,83 s | −20 % |
| seed 100 (3904,1344), 2 běhy | 2,52 / 2,54 s | 1,91 / 1,83 s | −26 % |
(Z1 samotný: seed 7 3,56 → 3,02 s, −15 %.) V8 krok 0,25 m, „GEO2 sloupce“: seed 7 6,40 → 5,04 s (GEO1 3,31 s, poměr 1,52×), seed 100 5,70 → 4,35 s (GEO1 2,86 s, 1,52×).

### Z4. Negativní / nedělané
- **Nastavení JIT** (seed 7, krok 1,0 m, 4 vl.): `DOTNET_TieredCompilation=0` zrychlí kontext (1,17 → 0,87 s), ale zpomalí sloupce (2,7–3,0 → 3,5 s, chybí PGO);
  `DOTNET_TieredPGO=0` 3,15 s, `DOTNET_ReadyToRun=0` 3,02 s → beze změny nebo horší, nic se nenastavuje.
- `KontaktniPasmo.Nejblizsi` (~5 %): už má ořezání listů i trojúhelníků; přísnější ořez (vodorovná vzdálenost trojúhelníku) by mohl kvůli zaokrouhlení
  vynechat trojúhelník s d² těsně pod mezí → riziko změny bitů, nedělal jsem.
- `TvarE84Index.Vyber`/`IndexUtvaruE84.Kandidati` (~5 %): bez alokací, jen porovnání obálek; bez zjevné bitově shodné rezervy.
- `tanh`, `exp`, `log`, `Math.Cos` (periodický šum, maska, `Smin`): náhrada by změnila bity.
- Zbývá GC ~10 % (alokace v průchodu chronologií a segmentaci: `Vzorek[]`, seznamy běhů) – kandidát na další krok, zatím neměřeno po místech.
