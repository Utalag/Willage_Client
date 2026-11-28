# PROP GEO2: proč je blok (1664, 1728) na seedu 7 pomalý (Jan t1070u)

*Zapsáno před experimentem 2026-11-28 (Europe/Prague). Větev `geo2-pomaly-blok` z `geo2-v8-seedy` (03b0dd4). Měří se primárně na boxu (8 jader, relativní poměry stačí), absolutní časy případně na Janově PC.*

## Pozorování (z `geo2-v8-seedy-prop.md`, Janův PC, 24 vláken)
- seed 7, blok (1664, 1728): GEO2 sloupce 14,9 / 18,7 / 23,6 s (3 běhy) proti GEO1 ≈ 3,5 s; tentýž blok v seedu 49 = 3,1 s, v seedu 100 = 1,1 s.
- seed 100, blok (3904, 1344): 11,7 s (GEO1 2,9 s). Seed 7 (3904, 1344): 9,8 s. Seed 49 (3904, 1344): 3,5 s.
- Metrika „GEO2 sloupce“ = maximum přes vlákna součtu času `KontextBloku.Sloupec` (bez klasifikace V8); tedy buď je těžké všechno, nebo jedno vlákno dostalo drahé sloupce.
- Jiné bloky: 1–2 s. Zpomalení je tedy reprodukovatelné na (seed, blok), není to šum.

## Hypotézy
- **H1** Několik patologických sloupců (jeden nebo pár vláken dostane drahé sloupce) × celý blok je drahý.
- **H2** Cena sloupce roste s počtem nejistých oblastí / počtem volání `Bod` (`SloupecGeo2.VolaniBod`), protože `Nejisty` vzorkuje po h = t_det/2 a půlí hranice na ε = 2⁻¹⁰ m.
- **H3** Rekurze `Useky(c, i, …)` pro každý kontakt (prefix událostí < i se počítá znovu pro každý kontakt) zvyšuje cenu násobně u sloupců, kde kontakt (skarn) něco dělá.
- **H4** Něco jiného: `VrstvySloupce.Hranice` (alokace ~21 kB/volání, dřívější profil), geometrie kontaktní plochy, GC.

## Postup
1. Přečíst kód (`SloupecGeo2`, `KontextBloku`, kontakt, tvary E84) a určit horké cesty.
2. Diagnostika za příznakem (`--jen=GEO2POMALY --seed= --blok=`): na sloupec čas `Sloupec`, `VolaniBod`, počet běhů, počet událostí a nejistých úseků; alokované bajty vlákna (`GC.GetAllocatedBytesForCurrentThread`), počet volání `Hranice`. Výstup: rozdělení nákladů (jaký podíl času má top 1 % / 10 % sloupců), korelace s vlastnostmi sloupce.
3. Porovnat: pomalý blok (seed 7) × stejný blok seed 49/100 × rychlý blok seedu 7 (např. (512, 3072)) × (3904, 1344) seed 100.
4. Případně `dotnet-trace`/`dotnet-counters` na boxu.
5. Navrhnout opravu; pokud je malá a bitově shodná, implementovat a ověřit otisky/bitovou shodu proti současnému GEO2 výstupu na stejných blocích.

## Kritérium úspěchu
Příčina doložená čísly (podíl času na konkrétním rysu a sloupcích). Případná oprava: bitově shodný výstup a měřitelné zrychlení; každý experiment včetně negativního zapsán níže.

## Výsledky

### E1. Diagnostika po sloupcích (box, 8 vláken, krok 0,5 m = 256 × 256 sloupců; relativní poměry)
Nástroj `--jen=GEO2POMALY --seed= --blok=x,y,0.5 --csv=` (`TestyGeo2Pomaly`), čítače `Plati/Nejblizsi/Pred/Hranice` za ThreadStatic. Surová data po sloupcích: `/workspace/pomaly-out/*.csv` (na boxu, 4 MB na blok; do repa nejdou), souhrn v `geo2-pomaly-blok-data/souhrn-e1.csv`.

| seed, blok | součet času sloupců | volání `GeoVrstvy.Hranice` | z toho Pred (q′ kontaktu) | čas uvnitř Hranice | sloupců s chůzí kontaktu |
|---|---|---|---|---|---|
| 7, (1664,1728) **pomalý** | 45,1 s | 1 447 026 | 1 120 336 | 40,4 s (90 %) | 38 637 z 65 536 (59 %) |
| 100, (3904,1344) **pomalý** | 28,2 s | 806 924 | 602 393 | 23,3 s (83 %) | 20 982 (32 %) |
| 7, (3904,1344) | 21,1 s | 652 373 | 476 017 | 17,1 s (81 %) | 16 428 (25 %) |
| 49, (3904,1344) | 11,1 s | 227 986 | 132 179 | 6,7 s (60 %) | 5 059 (8 %) |
| 49, (1664,1728) | 10,6 s | 159 865 | 76 616 | 4,5 s (42 %) | 2 724 (4 %) |
| 7, (512,3072) rychlý | 5,2 s | 65 536 | 0 | 2,0 s (38 %) | 0 |
| 100, (1664,1728) rychlý | 5,7 s | 65 536 | 0 | 2,0 s (35 %) | 0 |

- **Čas ≈ počet volání `Hranice` × ~28 µs** (sedm bloků: 26–30 µs/volání). Počet bodových vyhodnocení `Bod` je naopak podobný (2,6–5,7 M), takže pomalost není v počtu vzorků/běhů.
- **Sloupce s chůzí skarnového kontaktu** (v dosahu R_max od plochy skarnu) stojí ~1,0–1,2 ms a ~0,8 MB alokací, ostatní 0,04–0,1 ms a ~20 kB. Medián času sloupce 0,795 ms (seed 7 pomalý) × 0,04 ms (rychlý).
- Seed 7 blok (1664,1728): kontakt zasahuje 59 % plochy bloku, seed 49 4 %, seed 100 0 %. Geologie seedu 7 (skarn kolem zvedaného karbonátu) tam skarnovou plochu má všude pod horou.

### E2. Mikro-měření a profil `GeoVrstvy.Hranice` (1 vlákno)
`--jen=GEO2HRBENCH`: 29,4 µs/volání, 22,5 kB/volání (seed 7), 29,9 µs a 22,6 kB (seed 100); z toho `VyskaW` ≈ 4 µs, `VyskaTvar` ≈ 4 µs, zbytek `VrstvySloupce.Hranice` ≈ 21 µs. `dotnet-trace` (sampling): `VrstvySloupce.Hranice` 68 %, z toho `Zastupci` ~50 % (vkládání do `Dictionary<int,…>` a růst `List`/`Dictionary` – alokace), `FNV-1a(string)` přes `Encoding.UTF8.GetBytes` na každé volání šumu (`HashSveta.U` ~330× na volání).

### E3. Příčina (shrnutí)
Kontaktní pásmo skarnu s `HostitelOkoli` volá v každém bodě v pásmu `Pred(q′)` = stav bodu v **jiném sloupci** q′ = π(q) + η·u. To je jedno volání `GeoVrstvy.Hranice` (celý zásobník vrstev sloupce, ~29 µs a 22 kB) na každé `Plati`; paměť na 4 sloupce se pokaždé míjí (q′ je pokaždé jiné) a navíc vytlačí vlastní sloupec (FIFO), takže se vlastní sloupec přepočítává (1,23 volání na `Pred`). Bloky a seedy, kde skarnová plocha zasahuje velkou část bloku (seed 7, (1664,1728): 59 %), tak mají 22 volání `Hranice` na sloupec místo 1 → 20–25× dražší sloupec.

Otisky výstupu GEO2 před jakoukoli změnou (krok 0,5 m; `OTISK` = FNV-1a přes bajty vzorků, XOR přes sloupce): seed 7 (1664,1728) `EA7EE5D22E5DBA98`; seed 100 (3904,1344) `2F18B4AE92E6F18C`; seed 49 (1664,1728) `3C1D6022947DBDA1`.

### E4. Oprava A: `Fnv1a64` bez alokace (hash šumu), `Zastupci` bez slovníků
Příčiny nákladů uvnitř `Hranice` (E2): (a) `StableHash.Fnv1a64(string)` alokuje `byte[]` (`Encoding.UTF8.GetBytes`) při každém z ~330 volání `HashSveta.U` na sloupec; (b) `VrstvySloupce.Zastupci` stavěl na každé volání `OrderedMap` (List + Dictionary), `HashSet`, `Dictionary`, `ToList()` a řadil `List` (čtyřikrát na sloupec; růst slovníků = většina alokací).
Změna: ASCII řetězec se hashuje po znacích (jinak původní cesta `Fnv1a64Utf8`); `Zastupci` používá předpočtené tabulky pásma (id v pořadí prvního výskytu, hornina s posledním výskytem id, okraje smoothstepu), `stackalloc` a vkládací řazení stejného úplného uspořádání (váha sestupně, shoda → nižší id); stejné pořadí všech operací s `double`. Vzácná větev „součet vah ≤ 1e-12“ jde na původní implementaci (`ZastupciReference`).
Mikro-měření `Hranice` (1 vlákno): **29,4 µs / 22,5 kB → 24,2 µs / 14,9 kB (jen FNV) → 18,2 µs / 7,1 kB (+ Zastupci)**.
Bitová shoda: `Hranice` × `HraniceReference` na 1,2 M sloupcích (seed 7, 100, 49, 7 – 4 oblasti po 300 000 bodech): 0 rozdílů; otisky tří bloků GEO2 (E3) shodné.

### E5. Oprava B: předpočtená předpona hashe šumu (`HashSveta.Predpona`, `UP`)
`Mix(seed, účel, vrstva) = SplitMix(SplitMix(SplitMix(seed) ^ FNV(účel)) ^ vrstva)`: vnitřní část je pro daný účel konstantní. `SumHornin` si předpočítá předpony `V1_PRES` a `V1_THICK[_O1…5]` (zároveň odpadne skládání řetězců `{ucel}_O{o}` ve `Fbm`). 
`Hranice`: **→ 14,6–14,9 µs / 6,3 kB** (celkem −50 % času, −72 % alokací proti původním 29,4 µs / 22,5 kB).
Shoda: 60 000 porovnání `Pritomnost`/`MocnostN01` × původní řetězcová cesta (náhodné x, y, id, k) 0 rozdílů; FNV bez alokace × UTF-8 na 20 007 řetězcích (vč. ne-ASCII, emoji) 0 rozdílů.

### E6. Oprava C: LRU paměť 4 sloupců zásobníku (`ZasobnikVrstvySloupce`)
Původní FIFO vytlačilo vlastní sloupec bodu dalšími q′ → 1,23 volání `Hranice` na `Pred`. LRU drží vlastní sloupec: volání `Hranice` **1 447 026 → 1 185 731** (−18 %), na čase v běhu ale nic měřitelného (v rámci šumu sdíleného boxu). Ponecháno (bezpečné, čistá paměť, bitově shodné), ale **hlavní přínos mají A a B**.

### E7. Výsledek na boxu po opravách (krok 0,5 m, součet času sloupců, 8 vláken; box je sdílený, šum ~±10 %)
| seed, blok | před | po A | po A+C | po A+B+C | otisk shodný |
|---|---|---|---|---|---|
| 7, (1664,1728) | 45,1 s | 27,2 s | 26,5 s | **20,5 s** | ano `EA7EE5D22E5DBA98` |
| 100, (3904,1344) | 28,2 s | 17,2 s | 17,4 s | **14,6 s** | ano `2F18B4AE92E6F18C` |
| 49, (1664,1728) | 10,6 s | 8,9 s | – | **9,5 s** | ano `3C1D6022947DBDA1` |
Plné rozlišení (V8, krok 0,25 m, seed 7 blok (1664,1728), „GEO2 sloupce“ = max vlákno): **19,06 s (`geo2-v8-seedy`) → 11,53 s** (box, týž běh vedle sebe); V8 výsledek identický: 51 412 různých, zlepšení 105, dle kontraktu 45 425, tolerance 5 882, otevřené 0.
Testy: `--jen=GEO2` OK 228, chyb 0; celá sada `Willage.Gen.Testy` OK 752, chyb 0 (vč. golden hash GEO1).

### E8. Zbývající náklad a proč to není konec
Po opravách je blok seed 7 (1664,1728) pořád ~2× dražší než rychlé bloky (kontaktní sloupce 93 % času): jedno volání `GeoVrstvy.Hranice` stojí ~13–15 µs, z toho `VyskaW` ≈ 3,9 µs, `VyskaTvar` ≈ 3,8 µs a `MapaHornin.Horniny` ≈ 1,7 µs (alokace 4,2 kB) – tj. výška terénu a mapa hornin v q′ se počítají pokaždé znovu pro celý sloupec, přestože `Pred` potřebuje jen materiál v jediné hloubce. Volání `Pred` je 1,12 M na blok (~29 na kontaktní sloupec), q′ je pokaždé jiné, takže paměť nepomůže bez změny algoritmu (viz návrhy).

### E9. Potvrzení na Janově PC (24 vláken, Windows, `C:\dev\Willage_Client`, worktree `wt-pomaly` = 62a360e vs. dosavadní build 03b0dd4; střídavě, týž stroj)
`--jen=GEO2V8 --seedy=… --blok=…` (krok 0,25 m, „GEO2 sloupce“ = max vlákno). Data: `geo2-pomaly-blok-data/pc-casy.csv`.
| seed, blok | GEO1 | GEO2 před | GEO2 po | zrychlení |
|---|---|---|---|---|
| 7, (1664,1728) běh 1 | 3,55 s | 17,48 s | **5,30 s** | 3,3× |
| 7, (1664,1728) běh 2 | 3,83 s | 23,37 s | **7,12 s** | 3,3× |
| 100, (3904,1344) | 4,41 s | 14,59 s | **5,79 s** | 2,5× |
Výsledek V8 je u všech šesti běhů bitově stejný (různých 51 412 / 547 628, zlepšení, dle kontraktu, tolerance, otevřené 0 beze změny). Poměr GEO2/GEO1 na PC klesl z 4,9–6,1× na 1,9–2,2× (seed 7) a z 3,3× na 1,7× (seed 100). Šum PC ±25 % (7,12 vs 5,30 s) zůstává.
Na PC je zrychlení větší než na boxu (3,3× vs 1,65×): alokace (~130 GB na blok před opravou) se s 24 vlákny a pracovní GC škálují hůř; oprava je z velké části odstranila (−72 %).

### E10. Negativní výsledky
- **LRU paměť sloupců** (E6): −18 % volání `Hranice`, na času bloku nic měřitelného (šum boxu ±10 %).
- **Nastavení GC** na boxu (8 vláken), `DOTNET_gcServer=1`, `DOTNET_GCgen0size=256 MB`, `DOTNET_gcConcurrent=0`, seed 7 (1664,1728), krok 0,5 m, součet času sloupců: 23,8 / 23,8 / 21,2 / 20,9 s proti 23,8 s bez nastavení → v rámci šumu, žádný přínos na boxu (na PC neověřeno).
- Medián času sloupce není „patologický“: žádné jednotlivé extrémní sloupce (nejdražších 0,1 % = 2–3 % času, max ~16–26 ms) → hypotéza H1 (pár patologických sloupců) se **nepotvrdila**; H3 (rekurze `Useky` na kontakt) se neměřila zvlášť, náklad je dominantně `Hranice`, ne rekurze. H2 (počet `Bod`) se nepotvrdila: `Bod` na blok 2,6–5,7 M u rychlých i pomalých.
- Surový profil `dotnet-trace` (sampling) byl na těchto datech špatně čitelný (vnitřní rámce zploštěné do `UNMANAGED_CODE_TIME`), proto se rozklad nákladů dělal čítači a mikro-měřením.

## Dodatek 2: další bitově shodné zrychlení `GeoVrstvy.Hranice` (návrh bodu 1; kroky 2–3 zůstávají jen návrhy)

**PROP (před měřením):** podle E8 je v jednom `Hranice` ~29 % výška terénu (dvakrát), ~12 % `MapaHornin.Horniny` a ~14 % alokací. Hypotézy: (S1) `VyskaW` a `VyskaTvar` sdílejí relief, šum masivu a sopky → jeden průchod, který vrátí obě výšky se stejným pořadím operací pro každou cestu; (S2) `Horniny` bez `OrderedMap`/LINQ; (S3) drobnosti (stackalloc menší, bez alokace `Podily`). Očekávání: `Hranice` z ~14 na ≤ 8–10 µs. Kritérium: reference (původní kód) × nový kód bitově (0 rozdílů), otisky bloků beze změny, `--jen=GEO2` OK 228, celá sada OK 752, výsledek V8 beze změny.

### E11. Výsledky (`Hranice` na boxu, 1 vlákno, oblast seed 7 (1700,1750), 100–200 tis. volání, `--jen=GEO2HRBENCH`)
| krok | commit | µs/volání | kB/volání |
|---|---|---|---|
| původně (E1) | – | 29,4 | 22,5 |
| po E4–E5 (FNV, zástupci, předpona hashe) | bdfeea0 | ~14,6 | 6,3 |
| S1 `SvetFn.VyskaPlnaATvar` (VyskaW + VyskaTvar v jednom průchodu) | 6272491 | 10,97 | ~6,3 |
| S2 `MapaHornin.Horniny` bez OrderedMap/LINQ (tabulka id→pozice, `Array.Sort`) | 618e667 | 9,54 | 2,8 |
| S3 stackalloc jen na potřebnou velikost, `Podily` bez alokace | 41ddafc | ~9,0 | 2,7 |
Celkem `Hranice` 29,4 → ~9,0 µs (3,3×), alokace 22,5 → 2,7 kB (−88 %).
**Bitová shoda:** `GeoVrstvy.Hranice` × `HraniceReference` (dvě samostatná volání původní cesty) 50 000 sloupců, `VyskaPlnaATvar` × `VyskaW`+`VyskaTvar` 200 000 bodů, `Horniny` × `HorninyReference` 200 000 bodů, `Hranice` × referenční zástupci 200 000 sloupců – všude 0 rozdílů. Otisky bloků (krok 0,5 m) beze změny: seed 7 (1664,1728) `EA7EE5D22E5DBA98`, seed 100 (3904,1344) `2F18B4AE92E6F18C`, seed 49 (1664,1728) `3C1D6022947DBDA1`. `--jen=GEO2` OK 228, celá sada OK 752, chyb 0. V8 výsledek (box i PC) beze změny: seed 7 (1664,1728) 51 412 různých, zlepšení 105, dle kontraktu 45 425, tolerance 5 882, otevřené 0; seed 100 (3904,1344) 547 628, 1 641 / 525 909 / 20 078, otevřené 0.
**Čas bloku na boxu** (`--jen=GEO2POMALY`, krok 0,5 m, součet času sloupců, 8 vláken, šum ±10 %): seed 7 (1664,1728) 20,5 → ~15,7 s (původně 45,1), seed 100 (3904,1344) 14,6 → 10,6 s, seed 49 (1664,1728) 9,5 → 7,8 s. V8 krok 0,25 m, seed 7: 11,53 → 6,40 s „GEO2 sloupce“ (GEO1 3,58 s, poměr 1,8×); seed 100: 5,70 s (GEO1 3,26 s, 1,75×).

### E12. PC (24 vláken; dočasný worktree `wt-mer` na 41ddafc, po měření odstraněn; `geo2-pomaly-blok-data/pc-casy.csv`)
| seed, blok | GEO1 | GEO2 (původní 03b0dd4) | GEO2 po E9 (62a360e) | GEO2 po E11 (41ddafc) |
|---|---|---|---|---|
| 7, (1664,1728) | 3,26 / 2,97 s | 17,48 / 23,37 s | 5,30 / 7,12 s | **3,70 / 3,59 s** |
| 100, (3904,1344) | 3,10 / 3,11 s | 14,59 s | 5,79 s | **3,69 / 3,60 s** |
Poměr GEO2/GEO1 na PC: seed 7 1,13× a 1,21× (před E11 1,9–2,2×, původně 4,9–6,1×), seed 100 1,19× a 1,16× (před 1,7×, původně 3,3×). GEO1 má v těchto bězích 3,0–3,3 s (dřívější 3,55–4,41 s měla vyšší šum PC). Porovnání se starým `wt-pomaly` se nedělalo (nepotřeba, Jan 1073u).

### E13. Co se dál nezrychlilo a proč (negativní / hranice bitové shody)
- Rozklad zbývajících ~9 µs na volání (box, 1 vlákno): výška terénu (Vahy + `VyskaPlnaATvar`) ~4,1 µs (z toho `Maska.K` ~1,0 µs, reliéf ~0,5, šum masivu ~0,5, dva `Smin` s `Log`/`Exp` ~0,45); `Horniny` ~0,7; zástupci×4 ~1,9; zbytek (sloučení, mince, výstup) ~1,0. Zbývá hlavně `Math.Cos` v periodickém šumu a `Log`/`Exp` – jejich náhrada (tabulka, SIMD, jiný přibližný tvar) by změnila bity, proto se nedělala.
- Mimo `Hranice` zůstává ~32 % času bloku (seed 7): `KontaktniPasmo.Nejblizsi` (2,2 M volání na blok) a `VNoise`; to je další kandidát (zatím neměřeno po složkách).
- Profil `dotnet-trace` znovu nečitelný (62 % „ZeroMemory“ bylo chybné přiřazení rámců; skutečně šlo o nulování stacku 3 kB, odstraněno v S3 – zisk ~0,5 µs, ne 60 %).

## Závěr
**Příčina:** v místech, kde skarnová kontaktní plocha zasahuje blok (seed 7, blok (1664,1728): 59 % sloupců; seed 100, (3904,1344): 32 %), `KontaktniPasmo.Plati` pro každý bod v pásmu vyhodnocuje „hostitele okolí“ v jiném sloupci q′, tj. celé `GeoVrstvy.Hranice` (výška terénu + mapa hornin + vrstvy, ~29 µs a 22,5 kB) – ~22 volání na sloupec místo 1. Čas bloku = počet volání × ~28 µs (7 bloků, 90 % času u nejhoršího). Proto je totéž místo rychlé v seedech, kde skarn není (seed 100 blok (1664,1728): 0 kontaktních sloupců), a pomalé tam, kde je.
**Oprava (bitově shodná):** levnější `Hranice` (bez alokací slovníků a bytových polí, předpočtená předpona hashe) → −50 % času a −72 % alokací na volání; LRU paměť. Box: 45,1 → 20,5 s součtu (2,2×), PC: 17–23 → 5,3–7,1 s (3,3×).
**Zbývá (návrhy, nic z toho není implementováno):**
1. Dál zlevnit `GeoVrstvy.Hranice` pro `Pred`: `VyskaW` + `VyskaTvar` (7,7 µs z ~14) a `MapaHornin.Horniny` (1,7 µs, 4,2 kB) – např. bez alokací (`OrderedMap`) v `Horniny`; bitová shoda ověřitelná stejným postupem.
2. Snížit počet `Pred`: ~29 na kontaktní sloupec, q′ je pokaždé jiné; kandidát je jemné vzorkování nejistých oblastí kontaktu (h = t_det/2) a půlení na ε – jen s bitovou kontrolou otisků.
3. Celkově stojí za zvážení, aby `ZasobnikVrstvySloupce` měl k dispozici jen materiál v jedné hloubce (bez celého zásobníku): změna kontraktu zásobníku, nutno schválit.
4. Totéž měření na dalších seedech a blocích s velkým kontaktem (sopky, švy) před smazáním GEO1.
