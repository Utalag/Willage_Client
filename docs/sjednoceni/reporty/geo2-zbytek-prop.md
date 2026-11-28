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
(doplní se)
