# Principy ze simulace

Tento soubor zapisuje **ověřené, Janem schválené principy** z programového jádra `Willage.Sim` (větve `sim-hodiny` … `sim-zver`) do podkladu Organismus.

Organismus je **širší cílový datový model** a vznikl nezávisle na simulaci. Jádro je **starší a tenčí výřez**: pokrývá potřeby, rozhodování, pohyb, útěk a lov, zatím bez plné fyziologie, psychologie, sociálních vztahů ani boje. Sem patří jen to, co už v jádře běží a má smysl při sestavování entit (laň, zajíc, vlk, vesničan) i při pozdějším rozšiřování simulace podle tohoto modelu zachovat.

Každá položka je označená **ověřeno v simulaci (větev …)**. Odkazy míří na kód v `cs/Willage.Sim` a na PROP v `docs/Resources/Simulace/`. Čísla níže jsou naměřená, ne odhad.

Související: [Organismus.md](Organismus.md), plán jádra (`docs/Resources/Simulace/PLAN_IMPLEMENTACE_JADRA.md` na větvích `sim-*`, např. [sim-zver](https://github.com/Utalag/Willage_Client/blob/sim-zver/docs/Resources/Simulace/PLAN_IMPLEMENTACE_JADRA.md); do `main` zatím nepatří), [PROP simulace vesnice](../docs/Resources/Simulace/PROP_SIMULACE_VESNICE.md).

## Tvar dat a běh

- **ECS, datově orientované.** Entita je sada komponent (`struct`, mutace přes `ref`). Logika je v systémech (`ISystem.Tik`). Svět (`SvetSimulace`) jen skládá registry, hodiny, terén a sběrnici. **Ověřeno v simulaci (větev `sim-entity`).** Kód: `Entity/SkladKomponent.cs`, `Systemy/ISystem.cs`, `Jadro/SvetSimulace.cs`.
- **Kapacity a žádné alokace v ustáleném tiku.** Pracovní seznamy a buffery se znovu používají; text činnosti se bere z profilu, v tiku se neskládá. Chůze bez dokončení alokuje **0 B**. Alokace padá jen na vydanou událost (~80–84 B). **Ověřeno v simulaci (větve `sim-rozhodovani`, `sim-cinnosti`, `sim-npc`).**
- **Pevný tik 10 Hz**, nastavitelný. **Ověřeno v simulaci (větev `sim-hodiny`, rozhodnutí t1256).** `Jadro/KonfiguraceHodin.cs` (`VychoziFrekvenceHz = 10`).
- **Herní den 24 reálných minut** (1 reálná minuta = 1 herní hodina, poměr 60), poměr zůstává nastavitelný. **Ověřeno v simulaci (větev `sim-hodiny`, rozhodnutí t1260u).** `KonfiguraceHodin.VychoziDelkaDneMinut`.
- **Všechny entity se přepočítají v každém tiku** pevným krokem (deterministicky, bez `System.Random`; „náhoda“ je hash ze seedu, tiku a entit). Offline Δt / `LastSimulationTime` na instanci jádro zatím nemá. **To je stav ověřené simulace.** Cílový model (odsouhlaseno 2026-12-05, Jan, t1321u) ponechá pevný deterministický tik 10 Hz, ale každý modul má vlastní frekvenci (událost / každý tik / ~1 s / ~herní minuta / herní hodina–den); intervaly jsou pracovní čísla k ladění, pomalé výpočty se rozkládají mezi tiky. Viz [Organismus.md](Organismus.md#časování-modulů).

## Potřeby a rozhodování

- **Potřeby jsou uložené hodnoty 0–100**, vyšší = naléhavější (hlad, žízeň, únava, stres). Růst je **sazba za herní hodinu** × `HerniKrok / 3600`. **Ověřeno v simulaci (větev `sim-entity`).** `Entity/Komponenty/PotrebyKomponenta.cs`, `Systemy/PotrebySystem.cs`, `Systemy/RustPotreb.cs`. Škála 0–100 u únavy je **stav ověřené (staré) simulace**, ne cílový model: cíl ukládá body únavy a stupeň dopočítává ([M03](M03_potreby_vyziva/M03_potreby_vyziva.md), t1288u, t1292u, t1306u, t1307u).
- **Priorita (užitek) = síla potřeby (lineární, 0–1) × hodnota cíle × hyperbolický faktor vzdálenosti** `1 / (1 + d / d½)`, kde `d½` je `polovicniVzdalenostM` druhu. **Ověřeno v simulaci (větev `sim-rozhodovani`, schváleno t1270u).** `Rozhodovani/Uzitek.cs`, `Rozhodovani/SestaveniKandidatu.cs`, `Profily/PravidloZajmu.cs`.
- **Závazek a hystereze proti kmitání záměru.** Při zvolení se uloží `SkoreZvoleni`; záměr se drží, dokud vlastní skóre neklesne uspokojováním potřeby. Aktuální cíl zůstává kandidátem (aby se při stejném skóre nepřeskakovalo). Odložený hlavní záměr se po krátké činnosti vrací. **Ověřeno v simulaci (větev `sim-rozhodovani`; opravy ve `sim-npc` a `sim-zver`).** `Rozhodovani/ZamerKomponenta.cs`, `Rozhodovani/HodnoceniZameru.cs`.

## Prostor, terén, profily

- **Pohyb v metrech za reálnou sekundu** (chůze, běh, plížení v profilu druhu). **Ověřeno v simulaci (větve `sim-prostor`, `sim-cinnosti`).**
- **Prostorová mřížka 8 m**, shodná se segmentem GEO, nastavitelná na 8 / 16 / 32 m. **Ověřeno v simulaci (větev `sim-prostor`, rozhodnutí t1260u / t1269u).**
- **Výšková cache se předhřívá jednou** při přípravě scény (`PredehrejTeren`, `PredehrejTerenKolemEntit`). Studený dotaz na generátor je drahý (~25 µs); teplý jde z cache. **Ověřeno v simulaci (větev `sim-prostor`).** `Prostor/CacheTerenu.cs`, `Jadro/SvetSimulace.cs`.
- **Zdroje vody a potravy jsou v základní simulaci nevyčerpatelné.** **Ověřeno v simulaci (větev `sim-cinnosti`, potvrzeno t1273u).**
- **Profily druhů jsou JSON** čtené do neměnných C# záznamů (`ProfilDruhu`: hledání, prahy, rychlosti, činnosti, zájmy, provedení, rozvrh, seznamy). **Ověřeno v simulaci (větev `sim-rozhodovani`, rozhodnutí t1260u; entity ve `sim-npc` a `sim-zver`).** `Profily/ProfilDruhu.cs`, `cs/Willage.Sim/Data/profily/`.

## Vnímání, útěk, lov

- **Vnímání je zatím zástupný poloměr** (`polomerHledaniM`). Entita mimo něj pro rozhodování neexistuje; uvnitř platí whitelist / blacklist / seznam zájmu. Plné vstupy a výstupy (čich, sluch, zrak, vítr, podezření) čekají na krok `sim-vsimavost` podle [Všímavosti](../docs/Resources/Spolecne/Vsimavost_PARAMETRY.md). **Ověřeno v simulaci (větve `sim-rozhodovani`, `sim-zver`; čísla poloměrů u zvěře jsou návrh k potvrzení).**
- **Útěk a lov.** Útěk končí v bezpečné vzdálenosti uvnitř poloměru vnímání (jinak zvíře kmitá). Lov: plížení, honička, po dostižení právě jedno z **smrt, nebo útěk živá**; po neúspěchu pauza (`pauzaPoNeuspechuS`, u vlka 600 herních s). Šance dostižení je z hashe (u vlka 0,5, čeká na potvrzení). Mrtvola a kořist zatím nejsou — smrt ruší entitu, hlad lovce klesne hned. **Ověřeno v simulaci (větev `sim-cinnosti`, rozsah t1256 / t1257; produkční profily a opravy honičky ve `sim-zver`).** `Cinnosti/UtikatCinnost.cs`, `Cinnosti/LovitCinnost.cs`.

## Výkon

- **Rozpočet:** celý tik při N = 1 000 entit **pod 2,5 ms** (Release, po zahřátí). Je-li měření víc než 2× horší než odhad, hledá se příčina; práh se neuvolňuje.
- **Naměřeno:** `sim-cinnosti` ~0,55 ms; `sim-npc` ~0,52–0,57 ms; `sim-zver` **~0,34 ms** (box 0,34–0,36 ms, PC 0,33 ms). Alokace v ustáleném tiku bez událostí: 0 B.
- **Ověřeno v simulaci (větve `sim-prostor` … `sim-zver`).** Tabulky v příslušných PROP.

## Kde je Organismus širší (simulace by se rozšiřovala)

Tyto věci model popisuje a jádro je ještě nemá. Při sestavování entit podle Organismu se počítá s tím, že simulace je později doplní; nejsou to chyby modelu.

| Oblast v Organismu | Stav v jádru |
|---|---|
| Druhové sazby potřeb (základ × modifikátor) a růst podle aktivity \(r + k\cdot A\) | Jedna globální `RustPotreb` pro celý svět, bez závislosti na činnosti |
| Zásobník trávení, vstřebávání, `Energy` / `Nutrition` / `MaxEnergy` (únava v cílovém modelu: uložené body, dopočítaný stupeň — M03) | Jídlo hned snižuje uložený `Hlad`; únava v ověřené (staré) simulaci je uložené 0–100, ne dopočet z energie |
| `LastSimulationTime`, offline Δt, LOD; cílové časování modulů (t1321u) | Dnes všichni v každém tiku 10 Hz; cíl: stejný tik, různé frekvence modulů |
| Plné vnímání (rádiusy smyslů, fáze podezření, vítr) | Jen `polomerHledaniM` |
| Paměť, vztahy, nálada, emoce, osobnost, konflikty, reprodukce, genetika | Připravují se kroky `sim-pamet`, `sim-vsimavost`, `sim-stadovost`; zbytek později |
| Preference (vrstvy druh / genetika / zkušenost), cirkadiánní okna | Rozvrh NPC podle herní hodiny; zvěř zatím bez oken bdělosti |
| Tahový boj (`CombatSnapshot`, hod k6) | Při dostižení jen smrt / útěk; podrobný boj je samostatný blok až později |
| Kořist, mrtvola, `LootProfile`, vyčerpatelné zdroje | Smrt = zrušení entity; zdroje nevyčerpatelné |
| `HusbandryProfile`, hospodářská zvířata | Mimo prototyp (t1253) |
