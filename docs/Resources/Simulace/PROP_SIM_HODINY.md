# PROP: sim-hodiny — simulační hodiny a měření tiku

Větev `sim-hodiny` (z `sim-plan` `08c0cdd`). Krok 1 z [plánu implementace jádra](PLAN_IMPLEMENTACE_JADRA.md), rozsah schválený v [PROP simulace vesnice](PROP_SIMULACE_VESNICE.md). Datum: 2026-12-05. Zadání Jana: t1260u. Bez Actions, bez cloud agentů, bez sloučení do `main`.

## Cíl

Založit projekty `cs/Willage.Sim` a `cs/Willage.Sim.Testy` (net9.0, bez Godotu, bez NuGet, bez reference na `Willage.Gen`) a dodat **jen infrastrukturu času**, ještě bez chování entit:

1. **Pevný simulační tik** 10 Hz, frekvence nastavitelná při vytvoření.
2. **Zrychlený herní den.** Výchozí den = **24 minut** reálného času (1 reálná minuta = 1 herní hodina), tedy **60 herních sekund na reálnou**. Poměr je **nastavitelný** i za běhu; mění jen budoucí tiky, už započtený herní čas se nikdy nehne zpět ani neskočí.
3. **Hodiny** (`Hodiny`): pořadí tiku, herní čas v sekundách, odvozený herní den a hodina dne.
4. **Svět simulace** (`SvetSimulace`): `Tik()` posune hodiny o jeden logický tik, zavolá registrované systémy (zatím žádné z produkce) a změří čas tiku.
5. **Měřič času tiku** (`MericiCasuTiku`): počet, průměr, medián, p95, maximum a podíl tiků nad prahem (výchozí 4 ms, strop z PROP).
6. **Akumulátor reálného času** (`AkumulatorTiku`): z uplynulého reálného času spočítá, kolik tiků se má provést (pevný krok, s horním limitem proti spirále zpoždění). Hostitel (CLI, později Godot fasáda) ho volá po snímku; jádro samo nespí a nečte hodiny.
7. **Konzolový běžec testů** `Willage.Sim.Testy` ve stylu `Willage.Gen.Testy` (`T.Je`, `T.Blizko`, `T.Sekce`, `dotnet run -c Release --project cs/Willage.Sim.Testy`, kód 0 při 0 chyb) včetně měření výkonu prázdného tiku.

## Návrh

Čas se počítá **po tikách**, ne z hodin stroje, aby byl průběh deterministický: stejné pořadí volání dá stejný herní čas (bit po bitu). Herní krok jednoho tiku je `PomerDne / FrekvenceHz` sekund. Herní čas se skládá z pevného základu a součinu `počet tiků od poslední změny poměru × krok`, takže nenarůstá chyba sčítání desítek tisíc `double` kroků.

| Typ | Úloha |
|---|---|
| `KonfiguraceHodin` | frekvence, poměr dne, délka dne (86 400 herních s), počáteční herní čas; validace; `ZDelkyDneVMinutach(24)` → poměr 60 |
| `Tick` | hodnota jednoho tiku: pořadí, herní čas po tiku, herní krok, reálný krok |
| `Hodiny` | stav času, `Dalsi()`, nastavení poměru, herní den a hodina |
| `ISystem` | `Id`, `Tik(SvetSimulace, Tick)`; zatím jen rozhraní a testovací systémy |
| `SvetSimulace` | hodiny, systémy, měřič, `Tik()` |
| `MericiCasuTiku`, `SouhrnMereni` | měření a statistika |
| `AkumulatorTiku` | reálné sekundy → počet tiků |

Odchylky od náčrtu v plánu (jen přesnost, ne změna směru): `Tick` nese reálný krok jako `double` sekundy (ne `TimeSpan`); `ISystem` leží v `Willage.Sim.Systemy` (složka `Systemy` z plánu), ne v `Entity`. Registr entit, sběrnice událostí a mřížka přijdou v dalších krocích, tady nejsou.

## Hypotézy / měření

| Test | Očekávání |
|---|---|
| výchozí konfigurace | 10 Hz, poměr 60, herní krok 6 s |
| 24min den | 14 400 tiků (24 reálných minut při 10 Hz) = 86 400 herních s, den 1, hodina 0 |
| 1 reálná minuta | 600 tiků = 3 600 herních s (jedna herní hodina) |
| jiná frekvence | 20 Hz dává stejný herní čas za reálnou sekundu (60 s), krok 3 s |
| změna poměru za běhu | započtený čas se nemění, další tiky mají nový krok |
| determinismus | dva světy, stejný počet tiků → stejný herní čas bit po bitu |
| validace | frekvence ≤ 0 / NaN / ∞ a poměr ≤ 0 / NaN → výjimka |
| akumulátor | zbytek se přenáší (0,25 s → 2 tiky, +0,05 s → 1 tik), limit tiků na volání zahodí zpoždění |
| měřič | průměr, medián (lichý / sudý počet), p95, maximum, podíl nad prahem na známých datech; reset |
| systémy | volají se v pořadí registrace, s hodnotou tiku; každý tik se změří |
| měření času | systém, který čeká aspoň 2 ms, se změří na ≥ 2 ms |
| výkon prázdného tiku | 100 000 tiků: průměr hluboko pod 4 ms (cíl PROP 2–4 ms je strop celé scény, ne tohoto kroku) |

## Rizika

- Měření času v testech je citlivé na zátěž stroje; proto se tvrdí jen **dolní** mez u měřeného zpoždění a **velmi volný** strop u prázdného tiku. Přesná čísla se jen vypisují.
- Chyba sčítání `double` — řešeno skládáním času po segmentech mezi změnami poměru.
- Limit tiků na volání akumulátoru zahazuje zpoždění (herní čas při propadu snímků zpomalí místo „dohánění“); je to záměr proti spirále zpoždění a bude se ladit až s hostitelem.
- Reference na `Willage.Gen` nesmí vzniknout ani omylem (adaptér je až krok `sim-teren`).

## Výsledky

**Postaveno:** vše z Cíle 1–7 (viz Návrh). Kód: `cs/Willage.Sim/Jadro` (`KonfiguraceHodin`, `Tick`, `Hodiny`, `SvetSimulace`, `MericiCasuTiku`, `SouhrnMereni`, `AkumulatorTiku`), `cs/Willage.Sim/Systemy/ISystem.cs`; testy `cs/Willage.Sim.Testy` (`Test.cs`, `TestyHodiny.cs`, `TestyMereni.cs`, `Program.cs`). Žádná NuGet závislost, žádná reference na `Willage.Gen`.

| Měření | Výsledek |
|---|---|
| `dotnet build -c Release` obou projektů | 0 varování, 0 chyb |
| `dotnet run -c Release --project cs/Willage.Sim.Testy` (3 běhy po sobě) | **OK 91, chyb 0**, každý běh ~0,1–0,2 s |
| sada `--jen=hodiny` | OK 47, chyb 0 |
| 24 reálných minut při 10 Hz | 14 400 tiků = 86 400 herních s (chyba ≤ 1e-6 s), den 1, hodina 0 |
| 1 reálná minuta | 600 tiků = 3 600 herních s |
| prázdný tik (100 000 tiků, Release, box 8 jader) | průměr, medián i p95 ≈ **0,0001 ms** (~0,35 µs včetně měření), max 0,016–0,035 ms, **0 % nad 4 ms** |
| pomalý systém (čeká ≥ 2 ms) | změřeno ≥ 2 ms (průměr, medián, max) |

Měření prázdného tiku je jen dolní hranice režie jádra (hodiny + měřič); strop 2–4 ms z PROP se bude ověřovat až s entitami (kroky `sim-entity` a dál, stejným měřičem).

**Kde to běželo:** na boxu (.NET SDK 9.0.318 a 10.0.402; cíl projektů net9.0). Spuštění přes cursor-agent na PC Utalag se nepodařilo: `cursor-agent` tam není na PATH a repo `C:\dev\Willage_Client` vlastní jiný Windows uživatel než ten, pod kterým běží příkazy (git: *dubious ownership*; obejít by šlo jen změnou globální konfigurace gitu, která není povolená). Na PC se nic neměnilo.

**Negativní / nečekané:** běh na PC (cursor-agent) nešel; chyba sčítání `double` u akumulátoru (0,25 − 0,2 + 0,05 < 0,1) se ukázala při návrhu testu a řeší ji tolerance 1e-9.
