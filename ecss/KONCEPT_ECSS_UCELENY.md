# ECSS: ucelený koncept (jediný zdroj pravdy)

Stav: návrh sjednoceného konceptu z 2026-12-17, sestavený podle osnovy z hodnocení konceptu a podle rozhodnutí Jana z 2026-12-17 6:34 až 7:05. Dokument nahrazuje jako zdroj pravdy KONCEPT_ECSS.md a koncepční části dalších dokumentů (sekce 15). Nic v něm není rozhodnuté jen tím, že je to tu napsané. Rozhodnuté je jen to, co má záznam v registru rozhodnutí (sekce 10).

## ToDo: co zbývá definovat

Sestaveno 2026-12-17 podle požadavku Jana (09:06) z dokumentace organismus/ (moduly M01 až M20, jejich sekce S10, CHECKLIST, TODODodo.md) a z tohoto konceptu. Priority jsou NÁVRH. Položka, která už má otevřený bod, na něj odkazuje. Řádky zdrojů platí pro stav repa k tomuto dni.

| ID | Oblast/modul Organismu | Co chybí definovat | Zdroj | Vazba na koncept | Priorita (NÁVRH) | Stav |
| --- | --- | --- | --- | --- | --- | --- |
| TD-01 | společné, tabulky | Formát a umístění tabulek jako zdroje pro kód | koncept sekce 8.1 bod 5 | OT-08, OT-38, F1 | vysoká | rozhodnuto UK-48, UK-49 a UK-70: markdown tabulky = specifikace pro generování kódu; koncept smí používat CSV i JSON, hotový kód primárně čte malou lokální databázi jako zdroj pravdy |
| TD-02 | M02 atributy | Převod skóre ECSS na herní stupeň 1 až 32 (pravidlo mapování); škála je rozhodnutá | koncept sekce 5.2; organismus/M02_telo_atributy/M02_telo_atributy.md ř. 64 | UK-13, sekce 5.2, F1 | vysoká | otevřeno |
| TD-03 | M02 Inteligence | Převodní křivka IQ na herní stupeň; pravidlo, když IQ chybí nebo je zadané obojí | koncept sekce 3.2 a 3.2.1; kotvy [R, Jan 2026-12-17 13:08] | sekce 3.2.1, OT-30, OT-31, OT-33, K-16, F1 | vysoká | rozhodnuto: kotvy [UK-29], IQ nad strop [UK-30], chybějící IQ [UK-31] a převodní křivka, varianta (b) s člověkem 12 [UK-32] |
| TD-04 | M02 Inteligence zvířat | Mapování písmen A až Z na skóre Inteligence zvířat a tvar zápisu | koncept sekce 3.2, 3.2.1, sekce 11 | OT-13, OT-32, K-17, F1 | vysoká | základ skóre ECSS [R 13:11] a úsek 0 až 1000 [R 13:25, UK-24] rozhodnuty; písmeno jen porovnání [UK-23]; INT-N1 přijat [UK-25], rozdělení indexů [UK-26], výpočet písmene [UK-27]; kotvy IQ rozhodnuty [UK-29 až UK-31], OT-32 uzavřena; OT-13 uzavřen [UK-63] |
| TD-05 | M01 identita | Uzavřený katalog štítků, Danger a Rarity jako herní nastavení; HasTag na neznámý štítek vrací false | organismus/M01_identita/M01_identita.md ř. 23 a ř. 71 (OPEN.51, OPEN.53); TODODodo.md ř. 49 | OT-11, F3 | vysoká | rozhodnuto UK-52 až UK-54 |
| TD-06 | M02 genetika, vznik jedince | Genetická korekce je prázdný slot (SizeDeviation, AttributeGenes); vzorec dědičnosti odložený | organismus/M02_telo_atributy/M02_telo_atributy.md ř. 107 (OPEN.K16); organismus/M02_telo_atributy/ZADANI_KOD_M02.md ř. 32; TODODodo.md ř. 13 | OT-04, UK-09, K-9, F3 | vysoká | model dědičnosti rozhodnut [UK-64]; otevřené zůstává naplnění slotu v kódu (K-9) |
| TD-07 | jedinec a spawn | Tvar herních rozsahů a konstant v balíčku a seznam parametrů s individualitou | koncept sekce 5.2 a sekce 6 | OT-03, F3 | vysoká | tvar rozsahů rozhodnut [UK-50, UK-51]; otevřený zůstává seznam parametrů s individualitou |
| TD-08 | M02 rozměry | Typická hmotnost a rozsah délky nemají pole v Organismu | koncept sekce 7.1 (řádek M02 typická hmotnost a rozsah délky); cs/Willage.Ecss.Willage/AdapterTargets.cs ř. 103 až 105 | sekce 7.1, F3 | střední | otevřeno |
| TD-09 | M02 anatomie | Parametry entit, orgány, segmenty a vnitřní orgány trupu, šířka těla a podíly hmotnosti objektů; růst a dimorfismus | koncept sekce 3.2 ř. 99 a 100, sekce 8.4 ř. 427; organismus/M02_telo_atributy/ZADANI_KOD_M02.md ř. 32; OPEN.10 | A2, DM-D7, sekce 3.3, F7 | střední | otevřeno |
| TD-10 | M02 anatomie | Umístění chobotu | koncept sekce 3.3 a sekce 11 | OT-05, UK-66 | nízká | rozhodnuto [R, Jan 2026-12-27 23:20, UK-66]: entita hlavy |
| TD-11 | M03 potřeby | Sazby Safety, SocialContact a Péče o tělo bez čísel; rozdělení sazby hladu a žízně na Base a Activity | organismus/M03_potreby_vyziva/M03_potreby_vyziva.md ř. 88 až 90 a ř. 165 (OPEN.58); OPEN.57 | sekce 7.1, F5 | střední | otevřeno |
| TD-12 | M03 a M12 | Potřeby Péče o tělo a Teplo a chlad nejsou definované; důsledky hladovění (postihy, smrt) chybí | organismus/M03_potreby_vyziva/M03_potreby_vyziva.md ř. 25 a 26; organismus/M12_vitalita_zdravi/M12_vitalita_zdravi.md ř. 111 | sekce 3.2 a 7.1, F5 a F7 | střední | otevřeno |
| TD-13 | M04 vnímání | Výstupy zvuku a pachu bez zdroje; VisibilityBase je ruční hodnota; sektory očí a koeficienty světla; odvození seznamů | koncept sekce 7.1; organismus/M04_vnimani/M04_vnimani.md ř. 56 | K-4, K-6, H1, OBL-2, F4 | střední | otevřeno |
| TD-14 | M05 pohyb | Let a plavání, manévrování letce a vodního tvora, AvailableModes a BaseMobility (pracovní hodnoty) | koncept sekce 7.1; organismus/M05_pohyb/M05_pohyb.md ř. 54, 58 a 108 (OPEN.60) | OT-10, K-5, F6 | střední | otevřeno |
| TD-15 | M06 rozhodování | Prahy nebezpečnosti, profil instinktů a váha instinktu, násobiče z M07 až M10 (pevně 1), bojový duch; činnosti mimo v1 | organismus/M06_rozhodovani_cinnosti/M06_rozhodovani_cinnosti.md ř. 104 a 390 (OPEN.13) | sekce 7.1, F8 | střední | otevřeno |
| TD-16 | M06 řez 6 | Zástupný boj a přerušení činností: plán je návrh ke schválení, implementace odložená | organismus/M06_rozhodovani_cinnosti/PLAN_M06_REZ6.md ř. 3 a 8; CHECKLIST ř. 17 | F7 | nízká | otevřeno |
| TD-17 | M07 preference a rozvrh | Čísla vah a okna bdělosti pro vlka a jelena; sezónní posun, měsíční citlivost, naučené odmítnutí | organismus/M07_preference_rozvrh/M07_preference_rozvrh.md ř. 69 a 149 (OPEN.21 až OPEN.23) | sekce 7.2, F8 | nízká | otevřeno |
| TD-18 | M08 paměť | Kapacity a sazby zapomínání nepotvrzené; katalog druhů vzpomínek otevřený | organismus/M08_pamet/M08_pamet.md ř. 86 (OPEN.25) | sekce 7.2, F8 | nízká | otevřeno |
| TD-19 | M09 sociální vazby | Prahy vazby pán, čísla poloměrů, zapojení M09 do M06, signály komunikace prázdné | organismus/M09_socialni_vazby/M09_socialni_vazby.md ř. 66 (OPEN.K12, OPEN.26, OPEN.27); TODODodo.md ř. 128 | OBL-7, sekce 7.2, F8 | nízká | otevřeno |
| TD-20 | M10 psychika a charakterové vlastnosti | Sada parametrů chování a tabulka vah vlastností (18 vlastností jako pracovní odhad), konstanta k a kritické prahy, podmnožina vlastností podle druhu; které popisy jsou samostatné rysy, přesvědčení u zvěře, duševní zdraví | koncept sekce 3.2 ř. 124 a dál; organismus/M10_psychika/M10_psychika.md ř. 105 a 162 (OPEN.28 až OPEN.30) | OBL-6, sekce 3.2 [N], F8 | střední | otevřeno |
| TD-21 | intelekt | Autonomie: odvozená hodnota, nebo parametr | koncept sekce 3.2 a sekce 12 (R-13) | OBL-5, F8 | nízká | princip rozhodnut [R, Jan 2026-12-28 00:12, UK-71]: odvozená hodnota; pravidlo odvození zůstává NÁVRH |
| TD-22 | speciální schopnosti | Pořadí skládání modifikátorů a pravidlo konfliktu | koncept sekce 3.4 | OT-12 | střední | otevřeno |
| TD-23 | M11 boj | Číselný model zbraně a obrany, situační bonusy, hranice útěku z boje, základ iniciativy, vzorec zjednodušeného boje | organismus/M11_boj/M11_boj.md ř. 65, 96, 101 a 109 (OPEN.31, OPEN.32); TODODodo.md ř. 68 | A5, ZBR, F7 | střední | otevřeno |
| TD-24 | M12 zdraví a úroveň | Vstup velikosti do životů, bonus odolnosti, co určuje číslo 1 až 6, stupnice závažnosti zranění, doba léčby, postihy bolesti; zvířata bez úrovně podle hmotnosti (kandidát K-1) | organismus/M12_vitalita_zdravi/M12_vitalita_zdravi.md ř. 62, 68, 72 až 75 (OPEN.33, OPEN.34) | OT-06, K-1, F7 | vysoká | vstup velikosti rozhodnut [UK-55]; typická úroveň zvířat rozhodnuta [UK-57]; otevřené zůstávají závažnost zranění, léčba a bolest |
| TD-25 | M13 rozmnožování | Parametry březosti, inkubace a dospělosti bez hodnot; partner a sezóna; rodičovská péče | organismus/M13_rozmnozovani/M13_rozmnozovani.md ř. 5, 54 až 62 (OPEN.36, OPEN.37) | OT-04, sekce 7.2, F8 | nízká | otevřeno |
| TD-26 | M14 kořist | Životnost a kažení mrtvoly, profil kořisti podle druhů; mrtvolu dnes drží svět | organismus/M14_korist/M14_korist.md ř. 52, 55 a 96 (OPEN.38, OPEN.39) | sekce 7.2, F7 | nízká | otevřeno |
| TD-27 | M15 dovednosti | Katalog dovedností a škála úrovní, zkušenost na úroveň, vliv vlohy, cena učení | organismus/M15_lidske_schopnosti/M15_lidske_schopnosti.md ř. 59 až 69 (OPEN.40) | sekce 7.2, F8 | nízká | otevřeno |
| TD-28 | M16 magie | Zda a v jaké podobě magie do hry patří; tabulka many | organismus/M16_magie/M16_magie.md ř. 5 a 52 (OPEN.41, OPEN.42) | sekce 7.2, F8 | nízká | otevřeno |
| TD-29 | M17 inventář | Sloty podle anatomie, definice a instance modulu, hranice vůči světu, co z inventáře čtou M05 a M11 | organismus/M17_inventar/M17_inventar.md ř. 5 a 18 (OPEN.43, OPEN.50) | sekce 7.2, F7 | nízká | otevřeno |
| TD-30 | M18 historie | Kapacita a retence záznamů, stabilní EntityId | organismus/M18_historie/M18_historie.md ř. 5 (OPEN.45); koncept sekce 7.1 (M01 EntityId) | I5, sekce 7.2, F8 | nízká | otevřeno |
| TD-31 | M19 ochočení | Křivka postupu, převod obtížnosti, hodnoty hranic, rozhraní M09 pro zápis hrany | organismus/M19_ochoceni/M19_ochoceni.md ř. 50 (OPEN.47, OPEN.48) | sekce 7.2, F8 | nízká | otevřeno |
| TD-32 | M20 chov | Hodnoty profilu chovu bez čísel, katalog produktů, dědičnost a plemena | organismus/M20_chov/M20_chov.md ř. 63 (OPEN.49) | OT-04, sekce 7.2, F8 | nízká | otevřeno |
| TD-33 | prostředí a svět | Teplota, počasí a povrch jako vstup organismu; termoregulace | koncept sekce 3.2 ř. 122; TODODodo.md ř. 83 | sekce 3.2 [O] | nízká | otevřeno |
| TD-34 | M06 bezpečná vzdálenost | Kam přesunout flee_safe_distance_m z katalogu | koncept sekce 7.1 a sekce 11 | OT-02, UK-06, UK-65, F0 | střední | rozhodnuto [R, Jan 2026-12-27 23:08, UK-65]: konfigurace Organismu M06 |
| TD-35 | společné, moduly M06 až M20 | Pole definice, genetiky a instance nejsou odsouhlasená Janem | organismus/M06_rozhodovani_cinnosti/CHECKLIST.md ř. 7 a obdobně v CHECKLIST ostatních modulů M07 až M20 | sekce 8, T-MAT | střední | otevřeno |
| TD-36 | M01 identita, hrubé skupiny organismů a podskupiny pohybu | Seznam hrubých skupin, jejich výchozí typy, konstanty síly, poměry částí těla a koeficienty; podskupiny pohybu druhé úrovně (T-POHYB-ORG); volba varianty skládání A, B nebo C; způsob uložení u druhu a upřesnění RULE.M01.NoTaxonomy | organismus/M01_identita/M01_identita.md ř. 45 (RULE.M01.NoTaxonomy); koncept sekce 3.7, T-SKUPINA-ORG a T-POHYB-ORG | UK-15, OT-14, OT-15, K-10 | střední | skládání a uložení rozhodnuty [UK-33, UK-34]; zbývá seznam skupin, koeficienty a upřesnění RULE.M01.NoTaxonomy |
| TD-37 | M05 pohyb, manévrovatelnost ve vzduchu | Škála, vstupní veličiny a vzorec manévrovatelnosti, kotvy, hodnota při dočasném efektu, pole pro let v Organismu | organismus/KONCEPT_ORGANISMU.md ř. 788 (OPEN.60); organismus/M05_pohyb/M05_pohyb.md ř. 108; koncept sekce 3.8 | UK-16, OT-16, OT-10, K-11 | střední | otevřeno |
| TD-38 | M02 atributy, Odolnost | Výpočet a stanovení hodnot Odolnosti: složky, vzorec, kotvy, význam stupně 0, koeficient skupiny; vytrvalost Endurance druhu proti Odolnosti | organismus/M02_telo_atributy/M02_telo_atributy.md ř. 16, 54, 63 a 67; koncept sekce 3.9 | OT-17, OT-18, OT-19 | střední | škála [UK-36] a cesta výpočtu [UK-37] rozhodnuty; čeká na kotvy od Jana [UK-38] |
| TD-39 | M12 životy, velikost | Kostky životů podle velikostní třídy, hranice D, E a F, zapojení Odolnosti, úroveň zvířat | organismus/M12_vitalita_zdravi/M12_vitalita_zdravi.md ř. 61, 72 a 73; organismus/M02_telo_atributy/M02_telo_atributy.md ř. 48 až 52 a 60; koncept sekce 3.10 | OT-06, OT-20, OT-21, OT-22, K-12, K-13 | střední | Odolnost [UK-39], meze [UK-40], třída A [UK-41], ocas [UK-42] rozhodnuty; OT-06 uzavřen [UK-55]; typická úroveň zvířat rozhodnuta [UK-56, UK-57] |
| TD-40 | M05 pohyb, pohyblivost | Pohyblivost po zemi, v letu a při plavání: základ, váhy bonusů, převod na rychlost, dolní mez, vztah k BaseMobility | organismus/M05_pohyb/M05_pohyb.md ř. 18, 54 a 63; koncept sekce 3.11 | OT-23 až OT-29, K-15 | střední | rozhodnuto UK-43 až UK-47; rozsahy losování rozhodnuty [UK-61, UK-50, UK-51]; zbývá převod P na stupně (UK-47) a přepočet hodnot M05 na reálné rychlosti |

Celkem 40 položek. Seznam není úplný výčet všech OPEN bodů Organismu: procesní a pojmenovací body (například OPEN.03, OPEN.04) a body scénářů v TODODodo.md ř. 250 až 258 sem nepatří, protože nedefinují model.

## 0. Značení

- **[R]** rozhodnuto Janem, se záznamem v registru (sekce 10).
- **[N]** NÁVRH, čeká na Jana.
- **[O]** otevřené, bez doporučení nebo s několika variantami.
- **[P]** pracovní hodnota, tedy číslo nebo kalibrace, která platí do doladění.

Řady rozhodnutí mají jednoznačné předpony. Staré označení se uvádí jen v závorce.

| Předpona | Řada | Zdroj |
| --- | --- | --- |
| J15 | rozhodnutí Jana 2026-12-15 k řezu 1 (bez čísla v plánu) | PLAN_ECSS_REZ1 0.1 |
| P1 až P8 | posouzení plánu řezu 1 | PLAN_ECSS_REZ1 0.4 |
| E1-xx | návrhy a rozhodnutí řezu 1 | PLAN_ECSS_REZ1 0.5, 0.6, 13 |
| A1Q1 až A1Q6 | nálezy auditu 1A a 1B (dříve Q1 až Q6) | PLAN_ECSS_REZ1 0.7 |
| R2-xx | řez 2 | PLAN_ECSS_REZ2 0 |
| MIG-D1 až MIG-D7 | migrace vnořené anatomie (dříve D1 až D7) | PLAN_MIGRACE_N1_ANATOMIE 8 |
| DM-D1 až DM-D10 | datový model (dříve D1 až D10 v DATOVY_MODEL 7) | DATOVY_MODEL_ECSS 7 |
| H1 až H6, A1 až A10, I1 až I8 | hlava, anatomie, identita | DATOVY_MODEL_ECSS |
| OBL-1 až OBL-7 | oblasti a refaktor názvů (dříve N1 až N7) | DATOVY_MODEL_ECSS 2.11 |
| ZBR-01 až ZBR-06 | zbraně a boj | organismus/navrhy/koncept-zbrane-a-boj.md |
| UK-01 až UK-14 | rozhodnutí k uceleném konceptu 2026-12-17 | tento dokument, sekce 10 |
| OT-xx | otevřené body tohoto konceptu | sekce 11 |

Migrace vnořené anatomie se dál jmenuje „migrace N1“. Řada OBL nahrazuje dřívější N1 až N7, aby se nepletla s názvem migrace.

## 1. Cíle ECSS a kritéria splnění

Cíle podle Jana (2026-12-17) [R, UK-12]:

| Cíl | Znění | Kritérium splnění |
| --- | --- | --- |
| C1 | sestavit celkový model organismu | Každá oblast M01 až M20 má v tabulkách vrstvy, varianty a vlastníka hodnot. Hloubka se řídí konzumentem (sekce 3). |
| C2 | kategorizovat podle reálných hodnot | Každá vlastnost má metriky, kotvy, váhy, pásma a provenienci. Druh má index, rozsah a pokrytí. Kalibrace je ověřená proti prototypu (sekce 4). |
| C3 | převést do herních čísel | Každý herní parametr s katalogovým zdrojem má pravidlo převodu. Herní škála atributů je rozhodnutá (sekce 5). |
| C4 | definovat zbývající herní parametry | Matice herních parametrů M01 až M20 nemá řádek „chybí“ bez rozhodnutí. Každý řádek má konzumenta a zdroj (sekce 7). |

ECSS záměrně nereplikuje Organismus [R, UK-10]. Kde definuje něco jinak nebo lépe, je to kandidát na změnu Organismu (sekce 9), ne chyba. Rozpor je jen nekonzistence uvnitř konceptu (Jan, 2026-12-17).

## 2. Role, hranice a zásady

### 2.1 Role

- ECSS je samostatný projekt ve složce ecss/ pro konfiguraci organismů [R, J15].
- Je to katalog, indexace a převodník, ne modul simulace. Jádro ECSS nezná Organismus, adaptér zná obojí a Organismus nezná ECSS [R, KONCEPT 10, DATOVY_MODEL 0.2].
- Převodník dává výchozí hodnotu z logického základu, herní doladění je evidovaná odchylka [R, J15].
- Do hry se exportuje jen herní datový balíček druhu. Hra katalog za běhu nečte [R, DATOVY_MODEL 0.1].
- Jedince vytváří hra z herního balíčku (sekce 6) [R, UK-04, UK-09].

### 2.2 Zásady

1. Surová hodnota není skóre. Fyzika zůstává v přirozených jednotkách [R].
2. Každá metrika má vlastní normalizaci, kotvy a verzi modelu [R].
3. Skóre různých vlastností nejsou srovnatelná [R].
4. Souhrnná vlastnost se dopočítává z dílčích parametrů [R].
5. Neznámá hodnota není nula. Neaplikovatelné prostředí pohybu není ani nula, ani neznámá hodnota [R, P2].
6. Každá hodnota a kotva nese provenienci: měřená, odhadnutá, nebo smyšlená [R].
7. Profil druhu, jedinec a instance se drží odděleně. Stav jedince nepřepisuje kapacitu druhu [R].
8. Katalog a herní vrstva se nesmíchají. I převod 1:1 zakládá nový herní parametr [R, DATOVY_MODEL 0.1].
9. Herní balancování se nevrací do katalogu, je to evidovaná odchylka v převodu [R, DATOVY_MODEL 0.1]. Herní ladění bez biologického základu zůstává konfigurací Organismu [R, R2-03].
10. Generovaný balíček je jediná cesta hodnot druhu do hry. Ruční přepis mimo odchylky je zakázaný [R]. Přepnutí testů Organismu na generované presety je samostatné rozhodnutí Jana [R, R2-07].
11. Skóre se nestává runtime bonusem [R, DATOVY_MODEL 0.2].
12. Univerzální jádro ECSS nezná stupně. Herní škála atributů 1 až 32 s rezervou nahoru je rozhodnutá [R, UK-13]; stupně v jádru ECSS a v přehledu zůstávají náhled a převod na herní stupně dělá adaptér. Dřívější stav: stupně jen nezávazný náhled [E1-06, nahrazeno pro herní škálu UK-13].
13. Plnější model se navrhuje první, zjednodušení je pozdější vědomá volba přes presety [převzato ze souhrnu z 2026-12-17, ne samostatné rozhodnutí Jana].
14. Opakovaná logika má jeden sdílený modul (objekt těla, entita, orgán, schopnost, úchop, zbraň, obrana, pohybový efektor, preset, odchylka) [R, Jan 2026-12-16].
15. Před kódem vznikají tabulky a kód se z nich generuje nebo se proti nim testuje [R, UK-11]. Markdown tabulky slouží jako specifikace pro generování kódu, data se ukládají jako CSV, JSON nebo databáze [R, UK-49]; volba je rozhodnutá [R, Jan 2026-12-28 00:01, UK-70]: koncept smí používat CSV i JSON, hotový kód má adaptér a primárně čte malou lokální databázi jako zdroj pravdy.
16. Mechaniky pracují obecně z dat. Vlk, jelen a člověk jsou jen vzory.
17. Runtime Organismu: nulové alokace v ticku, rozpočet 2,5 ms při 1000 entitách, determinismus podle hashe logu, hlad na škále 0 až 100. Katalogová hloubka neznamená runtime hloubku [R, organismus].

## 3. Cíl C1: celkový model organismu

### 3.1 Vrstvy hodnot

| Vrstva | Obsah | Vlastník | Stav |
| --- | --- | --- | --- |
| katalogový model | vlastnosti, metriky, kotvy, váhy, pásma, slovníky anatomie | ECSS model.json | [R] mechanismus, [P] kalibrace |
| katalogový druh | surové hodnoty s proveniencí, rozsahy, štítky, anatomie, konstanty druhu | ECSS katalog | [R] tvar, [P] hodnoty |
| indexace | skóre, index, rozsah individuality, pokrytí, kategorie, lapsy | ECSS | [R] |
| převod | mapování na herní parametry, odchylky, pravidla převodu | adaptér ECSS | [R] princip, pravidla sekce 5 |
| herní balíček druhu | herní parametry, herní rozsahy a konstanty, anatomické řádky | generovaný výstup | [R] princip, [O] konečný formát |
| jedinec | výběr z rozsahů ze seedu, genetika | hra, OrganismGenetics | [R, UK-09] model, [O] provedení |
| instance | runtime stav modulů | Organismus | [R] |
| dopočty | efektivní hodnoty při čtení | moduly Organismu | [R] princip |

Data se dělí do čtyř skupin: herní, popisná, katalogová a pomocná [R, DATOVY_MODEL 0.1]. Popisná hodnota nesmí tiše řídit hru. Pomocná data (provenience, otisky, lapsy) nejsou obsahem tvora.

### 3.2 Oblasti

Každá oblast se definuje stejným vzorem: oblast, obsah, varianty, schopnosti a vlastnosti [R, Jan 2026-12-16]. Oblasti jsou anatomie, fyzické metriky, intelekt a Inteligence, sociální chování, osobnost, potřeby, speciální schopnosti, úroveň a životy, ochočování a identita (DATOVY_MODEL 2.11).

Hloubku oblasti určuje konzument [N]. Úroveň hloubky bez konzumenta zůstává popisná a nevyváží se.

| Oblast | Hloubka dnes | Konzument | Co chybí |
| --- | --- | --- | --- |
| anatomie | 7 skupin objektů, 24 typů entit, varianty [R, MIG-D4] | M02, M04, M05, M11, M12, M14, M17 | parametry entit, orgány, segmenty trupu (A2), podíly hmotnosti a šířka (DM-D7) |
| fyzické metriky | rozměry, rychlosti, výživa, spánek, životnost | M02, M03, M05 | let a plavání (DM-D9, OBL-4), růst a dimorfismus |
| Inteligence | 10 dílčích parametrů [R, J15]; herně myslící humanoidi 1 až 18, 19 až 32 smyšlené bytosti [R, UK-14]; zvířata herně vždy 1, pokud není definováno jinak, s klasifikačním postfixem A až Z [R, UK-14] | M06 až M10, M15 | mapování písmen na skóre uzavřeno [UK-63], tvor bez mozku 0 [R, Jan 2026-12-17 7:46], autonomie (OBL-5) |

Herní Inteligence a její zápis [R, UK-14]: Doplněno UK-25 (Jan 13:32): postfix A až Z mají všechny tvory, nejen zvířata, například člověk 12K (písmeno ze 7 indexů podle UK-26; 12 je stupeň průměrného člověka s IQ 100 podle UK-32, katalogový profil průměrného člověka má průměr indexů myšlení 105,7 a po UK-31 a UK-32 vychází 13K, viz tabulka v 3.2.1); písmena se rozkládají na škálu skóre 0 až 1000 (UK-24), viz 3.2.1.

Význam herní Inteligence [R, Jan 2026-12-17 7:41]: hodnota 1 až 32 vyjadřuje míru abstraktního myšlení lidského typu, podobně jako reprezentace IQ. Proto mají zvířata herně 1 a jejich kognitivní rozdíly nese klasifikační postfix A až Z, ne herní stupeň. Katalog může u druhu nést volitelnou hodnotu IQ jako reálný parametr [R, Jan 2026-12-17 7:44]. Herní stupeň 1 až 32 z ní určuje až převodní (transformační) vrstva, tedy adaptér, ne jádro ECSS [R]. Když IQ chybí, je IQ ekvivalent průměr indexů myšlení, průměr 100 = IQ 100 [R, Jan 2026-12-17 17:53, UK-31]. Když je zadané obojí, má přednost IQ a rozdíl se ohlásí. Převodní křivka IQ na stupeň je rozhodnutá jako varianta (b) s člověkem 12 [R, Jan 2026-12-17 17:54, UK-32].

| Skupina | Herní zápis | Výklad |
| --- | --- | --- |
| myslící humanoidní bytosti | stupeň 1 až 18, lidský strop 18 jako dosud [R, E1-15] | bez postfixu |
| smyšlené bytosti (draci, elfové a podobně) | stupeň 19 až 32 | |
| zvířata | vždy 1, pokud není definováno jinak, plus postfix A až Z podle indexu, například vlk 1F | [N] výklad: písmena vznikají rozdělením stejné škály skóre Inteligence na 26 tříd; mapování uzavřeno [UK-63] |
| tvor bez mozku (buněčný, nemyslící princip, např. masožravá rostlina, sliz) | 0 [R, Jan 2026-12-17 7:46] | vazba na E1-28: náhled dával 0 entitě se štítkem bez_mozku; herní škála Inteligence je tedy 0 až 32 |

Škála 1 až 32 platí pro atributy obecně, nejen pro Inteligenci [výklad manažera, Jan to může opravit].
| sociální chování | slovník sociálnosti [N] | M06, M09 | OBL-7 |
| osobnost | rysy, emoce, preference [N]; charakterové vlastnosti s vahami na parametry chování [N] | M06, M10 | OBL-6 |
| potřeby | převzato z M03 a M06 [R] | M03, M06 | Péče o tělo, Teplo a chlad, sazby Safety a SocialContact |
| speciální schopnosti | modifikátory hodnot [N] | podle cíle úpravy | pořadí skládání (OBL-3) |
| úroveň a životy | úroveň od 1, 1k6 za úroveň [R, Jan 2026-12-16] | M12 | bonus odolnosti, vstup velikosti (OT-06) |
| ochočování | mix parametrů [N] | M09, M19 | celé |
| identita | štítky, délka života, fáze | M01, M04, M06 | I1 až I8 |
| prostředí a svět | jen jako vstup modulů | M03, M04, M05 | teplota, počasí, povrch [O] |

Charakterové vlastnosti [N, směr od Jana 2026-12-17 7:53, zápis jako NÁVRH]: vlastnosti jako vzteklý, upřímný nebo tichý jsou vstup. Každá má sadu vah, které posouvají základní parametry chování (například agresivita, ochota riskovat, společenskost). Výpočet [N]: vlastnost má sílu 0 až 100, příspěvek k parametru = váha krát síla, výsledný parametr = základ druhu plus součet příspěvků, ořezaný na 0 až 100. Váhy jsou v tabulce vlastností, každá vlastnost tak splňuje pravidlo vede_k a protichůdné vlastnosti se vzájemně oslabí. Navazuje na Organismus M10 (rysy 0 až 100 jen modifikují vyhodnocení, RULE.M10.TraitsModifyOnly). Sada parametrů chování a tabulka vah se definují ve F8.

Převod vlastností do rozhodování [N, Jan souhlasil se zápisem jako NÁVRH 2026-12-17 8:03]:
- Pět rodin chování: EXPLORE (průzkum a sběr), CONFLICT (konflikt), COOPERATE (spolupráce), GUARD_CONTROL (kontrola a ochrana), WITHDRAW (stažení a regenerace). Jsou to rodiny činností M06, ke kterým se činnosti přiřadí, ne nová vrstva stavů vedle M06.
- Vlastnosti jen upravují užitek činnosti, nerozhodují samy (RULE.M10.TraitsModifyOnly). Základní užitek dávají potřeby a situace.
- Váhy jsou v jedné matici vlastnost krát rodina v rozsahu -1 až 1 (kladná zvedá, záporná tlumí), většina buněk je 0. V tabulce se zapisují celá čísla -100 až 100 (stejně jako škály 0 až 100 v Organismu), kód je dělí 100 [N, Jan 2026-12-17 8:09: zápis je v zásadě jedno].
- Počítá se s odchylkou od středu, průměrný jedinec nemá posun.
- Vzorec: S_cinnost = U(potřeby, situace) krát (1 + k krát součet w_i,rodina krát (v_i - 0,5)), ořez na platný rozsah; v_i je síla vlastnosti 0 až 1 (Organismus 0 až 100 vydělit 100), k je konstanta citlivosti.
- Kognitivní vlastnosti (logické myšlení, systematičnost) patří k Inteligenci a kapacitě (sekce 3.5), vztahové (žárlivost, cynismus) čtou kontext vztahů M09.
- Výchozí seznam vlastností a hodnoty vah od Jana (2026-12-17 7:58, 18 vlastností) jsou pracovní odhad, převedou se do tabulky vah ve F8.
- Relevantní vlastnosti druhu určuje identita [N, Jan 2026-12-17 8:03]: identita říká, co organismus je, a podle ní má každý druh jen podmnožinu vlastností (například zvíře odvaha, opatrnost, zvídavost, impulzivnost). Vlastnost mimo podmnožinu druh nemá a do vzorce nevstupuje.
- Kritická potřeba vyhrává [N, Jan 2026-12-17 8:06]: když je potřeba nad kritickým prahem (například hlad), vlastnosti její volbu nepřebijí. Když soupeří nekritické potřeby, vlastnosti rozhodují a tvoří individualitu jedince. Konstanta k a kritické prahy se nastaví tak, aby posun od vlastností nepřekonal kritickou potřebu.
- Dominance a submisivita [N, Jan 2026-12-17 8:06]: vlastnosti určují, zda jedinec ve střetu spíš zaútočí (CONFLICT) nebo se stáhne (WITHDRAW), a z nich se odvozuje sklon k dominanci nebo podřízenosti ve skupině (vazba na M09 sociální vazby).

### 3.2.1 Inteligence: kotvy IQ, převodní křivka a písmena zvířat [N]

Kotvy [R, Jan 2026-12-17 13:08]: "18 je IQ génia a 2 je skoro úroveň totální retardace, blížící se instinktivnímu chování."
- stupeň 18 = IQ génia;
- stupeň 2 = téměř hluboká (totální) mentální retardace, blízko instinktivnímu chování.

Konkrétní IQ kotev Jan neuvedl. Běžné klasifikace:
- Hluboká mentální retardace (MKN-10 F73) je IQ pod 20, těžká (F72) IQ 20 až 34, střední (F71) 35 až 49, lehká (F70) 50 až 69. Zdroj: WHO, MKN-10, kapitola V, https://icd.who.int/browse10/2019/en#/F70-F79.
- Wechslerovy testy: IQ 130 a více je velmi vysoké (very superior), 120 až 129 vysoké, 90 až 109 průměr. Stanford-Binet a starší klasifikace Terman označují génia nebo velmi nadané od IQ 140. Hranice 160 se používá pro mimořádně nadané. Zdroje: popis klasifikace Wechsler, https://en.wikipedia.org/wiki/IQ_classification.
- IQ má průměr 100 a směrodatnou odchylku 15.

Volba [R, Jan 2026-12-17 17:53, UK-29]: stupeň 2 = IQ 20 (hranice hluboké mentální retardace podle MKN-10), stupeň 18 = IQ 150 (střed pásma génia 140 až 160).

Převodní křivka: rozhodnuta varianta (b) s člověkem 12 [R, Jan 2026-12-17 17:54, UK-32]. Vzorec: IQ 100 a víc: stupeň = 12 + (IQ − 100) / 8,333; pod IQ 100: stupeň = 12 − (100 − IQ) / 8. Ostatní varianty níže zůstávají jen pro záznam. Stupeň se zaokrouhluje na celé číslo, poloviny nahoru.

- (a) Lineární přes obě kotvy: stupeň = 2 + (IQ - 20) × 16 / 130, tedy 1 stupeň = 8,125 IQ. Průměrný člověk IQ 100 vyjde 11,85, tedy 12. IQ 85 vyjde 10, IQ 115 vyjde 14, IQ 130 vyjde 16. S géniem IQ 140 by IQ 100 vyšlo 12,67 (13), s géniem IQ 160 by vyšlo 11,14 (11). S dolní kotvou IQ 25 by IQ 100 vyšlo 11,60 (12).
- (b) Lineární s průměrným člověkem IQ 100 na pevném stupni a kotvou 18 = IQ 150, dolní část po částech ke kotvě 2 = IQ 20.
  - Člověk na 12: nad 100 je 1 stupeň = 8,33 IQ, pod 100 je 1 stupeň = 8,0 IQ. Křivka je téměř stejná jako (a) a člověk 12 odpovídá ostatním atributům, kde je průměrný člověk 12 (Síla, oddíl 3.6), i Organismu (člověk Inteligence 12, M02 ř. 54).
  - Člověk na 10: nad 100 je 1 stupeň = 6,25 IQ, pod 100 je 1 stupeň = 10 IQ. Křivka má zlom u průměru a nad průměrem je strmější. IQ 160 by vyšlo 19,6, tedy 20, nad lidský strop 18 (UK-14).
- (c) Podle směrodatných odchylek, člověk IQ 100 na stupni 12.
  - 1 SD = 1,5 stupně (1 stupeň = 10 IQ): kotva 18 odpovídá IQ 160 a stupeň 2 by odpovídal IQ 0, takže dolní kotva nesedí.
  - 1 SD = 2 stupně (1 stupeň = 7,5 IQ): kotva 18 odpovídá IQ 145 a stupeň 2 IQ 25, obě kotvy sedí jen přibližně.
  - 1 SD = 1,846 stupně: odpovídá sklonu varianty (a).

| IQ | (a) kotvy 20 a 150 | (b) člověk 12 | (b) člověk 10 | (c) 1 SD = 1,5 st. | (c) 1 SD = 2 st. |
| --- | --- | --- | --- | --- | --- |
| 20 | 2 | 2 | 2 | 4 | 1 |
| 35 | 4 | 4 | 4 | 6 | 3 |
| 50 | 6 | 6 | 5 | 7 | 5 |
| 70 | 8 | 8 | 7 | 9 | 8 |
| 85 | 10 | 10 | 9 | 11 | 10 |
| 100 | 12 | 12 | 10 | 12 | 12 |
| 115 | 14 | 14 | 12 | 14 | 14 |
| 130 | 16 | 16 | 15 | 15 | 16 |
| 145 | 17 | 17 | 17 | 17 | 18 |
| 160 | 19 | 19 | 20 | 18 | 20 |

V tabulce jsou zaokrouhlené stupně. IQ 160 vychází ve variantách (a) a (b) s člověkem 12 na 19, tedy nad lidský strop 18. To odpovídá UK-14 jen tehdy, když se 19 až 32 bere jako pásmo nad lidským stropem; jinak se výsledek ořízne na 18. Rozhodnuto [R, Jan 2026-12-17 17:53, UK-30]: neořezává se, křivka pokračuje do 19 až 32; člověk s IQ 160 má stupeň 19 (doplňuje UK-14, pásmo 19 až 32 tak mají i výjimeční lidé, nejen smyšlené bytosti). Volba varianty křivky je rozhodnutá: varianta (b) s průměrným člověkem na stupni 12 [R, Jan 2026-12-17 17:54, UK-32].

Doporučení (přijato jako UK-32): varianta (b) s průměrným člověkem na stupni 12, případně (a), která dává skoro totéž. Důvody: člověk 12 je v souladu s ostatními atributy a s Organismem, obě Janovy kotvy jsou splněné přesně, sklon nad a pod průměrem se liší jen málo (8,33 proti 8,0 IQ na stupeň). Varianta (c) splní kotvy jen přibližně.

Stupně 0, 1 a 2:
- 0 = tvor bez mozku [R, Jan 2026-12-17 7:46].
- 1 = zvířata herně vždy, pokud není definováno jinak, s postfixem A až Z [R, UK-14]. Herní Inteligence vyjadřuje míru abstraktního myšlení lidského typu [R, Jan 2026-12-17 7:41].
- 2 = nejnižší lidská úroveň, blízko instinktivnímu chování [R, Jan 2026-12-17 13:08]. Pod IQ 20 by křivka pokračovala ke stupni 1, ale člověk pod tuto hranici spadá jen výjimečně.
- Míchání škál: herní stupeň zvířat 1 leží pod lidským stupněm 2, takže pořadí 0, 1, 2 dává smysl (bez mozku, zvíře, nejnižší člověk). Rozdíly mezi zvířaty ale herní stupeň nenese, nese je písmeno. Pokud by se písmeno přepočítalo na lidskou škálu, mohlo by vyjít srovnatelně se stupněm 2 nebo výš, a pak by zápis 1 s písmenem a lidský stupeň nebyly přímo porovnatelné. Uzavřeno [R, UK-23, UK-25]: písmeno je jen porovnání bez herního vlivu a nepřevádí se na herní stupeň; postfix mají všechny tvory (OT-32).
- Organismus má pravidlo, že výsledný bonus Inteligence neklesne pod bonus stupně 2 a tvorům s Inteligencí 2 a méně únava Inteligenci nesnižuje (RULE.M02.EffectiveBonus, organismus/M02_telo_atributy/M02_telo_atributy.md ř. 66). Stupeň 2 je tam tedy už dnes hranice.

Pravidlo, když IQ chybí nebo je zadané obojí (TD-03) [R, Jan 2026-12-17 17:53, UK-31]:
- Je zadané IQ: stupeň se spočte křivkou z IQ.
- IQ chybí a je zadaný stupeň: platí zadaný stupeň.
- IQ chybí a stupeň není zadaný: IQ ekvivalent = průměr indexů abstraktní uvažování, řešení problémů a plánování (průměr 100 = IQ 100), z něj stupeň křivkou [R, Jan 2026-12-17 17:53, UK-31]. Dřívější znění odvozovalo stupeň ze skóre 10 dílčích parametrů a je tím nahrazené. U zvířat bez zadaného IQ platí stupeň 1 (UK-26).
- Je zadané IQ i stupeň: přednost má IQ, rozdíl se ohlásí jako odchylka.
- Zvíře: herní stupeň 1 a písmeno z klasifikace, IQ se u zvířat nepoužije, pokud není definováno jinak (UK-14).

Zvířata s postfixem A až Z (TD-04, OT-13). Níže jsou původní varianty. OT-13 je uzavřený [R, Jan 2026-12-27 22:05, UK-63]: varianta (A), úsek 0 až 1000, šířka 38,46 [UK-24].
- (A) Pořadové třídy: skóre Inteligence z 10 dílčích parametrů se rozdělí na 26 stejně širokých tříd na úseku od 0 do skóre průměrného člověka 430. Šířka třídy je 430 / 26 = 16,54 bodu skóre. A je nejnižší, Z nejvyšší. Písmeno je klasifikace, nepřevádí se na herní stupeň.

Základ klasifikace [R, Jan 2026-12-17 13:11]: "V ECSS se znaky inteligence mapovaly na stupně 1 až 1000, toto skóre může být základem pro klasifikaci A až Z." Písmena A až Z se tedy odvozují ze skóre Inteligence ECSS (škála 0 až 1000, průměrný člověk 430). Úsek škály [R, Jan 2026-12-17 13:15, UK-22]: 26 tříd se rozloží na úsek 0 až 430 (po průměrného člověka), šířka třídy 430/26 = 16,54 bodu, tedy A = 0 až 16,5, B = 16,5 až 33,1 a tak dále, Z končí na 430. Platí tedy písmena z tabulky výše (vlk J, havran K, šimpanz P). Skóre nad 430 (zvíře nad průměrným člověkem) se ořízne na Z [NÁVRH]. Úsek 0 až 430 je nahrazen rozšířením podle UK-23 (Jan 13:24), viz níže.

INT-N1, postfix pro všechny tvory [návrh Jana 2026-12-17 13:19, přijat R, Jan 2026-12-17 13:32, UK-25]: "Přidat postfix všem inteligenčním stupňům, číslo určí IQ myšlení a písmeno ostatní parametry pod intelektem, takže některá zvířata můžou svým průměrem být lepší jak člověk, viz ECSS původní varianta. Ale pro intelektuální zařazení bude člověk vyhrávat."
- Zápis: stupeň plus písmeno u každého tvora, například člověk 12M, vlk 1J, havran 1K. Číslo je abstraktní myšlení lidského typu (význam z Jan 7:41 se nemění), písmeno souhrn ostatních kognitivních schopností.
- Vazba na ECSS: Inteligence má 10 dílčích indexů se stejnou vahou 0,1 (ecss/model/model.json): vnímání a pozornost, paměť, učení, řešení problémů, sociální komunikace, vztahy a vazby, abstraktní uvažování, prostorové uvažování, plánování, používání nástrojů. Návrh potřebuje rozdělit indexy na část pro číslo a část pro písmeno (OT-34). NÁVRH manažera: číslo z abstraktního uvažování, řešení problémů a plánování, písmeno ze zbylých sedmi.
- Dopad na rozhodnuté body: UK-14 dává postfix jen zvířatům, INT-N1 by ho rozšířil na všechny. UK-22 rozkládá písmena na 0 až 430 s ořezem nad 430 na Z; aby zvíře mohlo mít písmeno lepší než člověk, musel by úsek písmen sahat nad skóre člověka a člověk by měl písmeno uprostřed (OT-35). Přijetí INT-N1 tedy upravilo UK-14 (postfix u všech tvorů) a UK-22 (úsek nahrazen UK-24).
- Ukázka rozdělení podle OT-34 a) [Jan 2026-12-17 13:34 požádal o ukázku; rozdělení přijato R, Jan 2026-12-17 13:36 "Ale jinak jo, to by šlo.", UK-26]: číslo = průměr indexů abstraktní uvažování, řešení problémů a plánování, převedený na stupeň lineárně (IQ ekvivalent = průměr, původně stupeň = 2 + (IQ − 20) / 8,125; po UK-32 platí křivka (b)). Písmeno = průměr zbylých 7 indexů krát 4,3, rozdělený na 26 tříd po 38,46 (UK-24). Data člověk, vlk, jelen, zajíc z katalogu ecss/katalog (pracovní odhady ECSS); delfín a šimpanz jsou [odhad] manažera podle známých silných stránek (delfín sociální komunikace, prostorová orientace a echolokace; šimpanz paměť a nástroje).

| tvor | průměr myšlení | vypočtený stupeň | průměr ostatních 7 | skóre písmene | písmeno | zápis |
| --- | --- | --- | --- | --- | --- | --- |
| člověk | 105,7 | 12,7 (oprava po UK-32; dřív chybně 12,5) | 97,6 | 420 | K | 13K (oprava: 12,7 se zaokrouhlí na 13) |
| delfín [odhad] | 43,3 | 4,9 | 82,1 | 353 | J | 1J (vypočtený stupeň 5) |
| šimpanz [odhad] | 45,0 | 5,1 | 79,3 | 341 | I | 2I až 3I z IQ v katalogu 20 až 25 [odhad, R UK-27] (vypočtený stupeň z indexů 5 se nepoužije) |
| vlk | 24,3 | 2,5 | 42,1 | 181 | E | 1E |
| jelen | 10,0 | 0,8 | 29,6 | 127 | D | 1D |
| zajíc | 7,0 | 0,4 | 23,0 | 99 | C | 1C |

  Zjištění: člověk vychází K, ne L, protože ze 7 indexů vypadly jeho nejsilnější (řešení problémů, plánování). Delfín ani s velkorysým odhadem člověka nepředběhne, protože průměr 7 indexů stahuje dolů používání nástrojů (člověk 118, delfín 10). Aby zvíře mohlo mít vyšší písmeno, je potřeba buď nástroje přesunout do čísla, nebo počítat písmeno jinak než prostým průměrem (OT-36). Rozhodnuto [R, Jan 2026-12-17 13:39, UK-27]: používání nástrojů zůstává v písmenu a písmeno je prostý průměr 7 indexů; delfín J, člověk K. Vyšší písmeno než člověk tak mohou mít jen tvorové s celkově silnějšími neabstraktními schopnostmi. U zvířat platí podle UK-14 herní číslo 1, pokud není definováno jinak; vypočtený stupeň je jen orientační.
  Šimpanz [R, Jan 2026-12-17 13:36]: "Šimpanzovi bych já dal tak 2 až 3, ale to by už byl manuální update." Šimpanz tedy dostane herní číslo 2 až 3 ruční výjimkou ("definováno jinak" podle UK-14), přesná hodnota je otevřená. Vypočtený stupeň 5 z lineárního převodu je proti Janovu odhadu vysoký, takže výpočet čísla z indexů myšlení se pro zvířata nepoužije automaticky; zvířata mají 1 a výjimky se zadávají ručně.
  Upřesnění [R, Jan 2026-12-17 13:37 až 13:39, UK-27]: šimpanz nedostane ruční stupeň, ale volitelné IQ v katalogu 20 až 25 [odhad] (srovnání: dospělí šimpanzi ve fyzickém uvažování zhruba na úrovni dětí 2,5 roku, Herrmann a kol. 2007, Science; populární odhady IQ 20 až 25 bez pevného zdroje). Adaptér ho převede na stupeň podle křivky (b) [UK-32]: IQ 20 dá stupeň 2, IQ 25 dá 2,6, tedy po zaokrouhlení 3. Zápis tedy 2I až 3I podle IQ jedince (oprava: dřív uvedeno jen 2I).
  Krkavcovití [návrh Jana 2026-12-17 13:39 "Vrána nebo havran by taky mohli mít teoreticky 2", potvrzeno R, Jan 2026-12-17 13:46, UK-28]: havran a vrána mohou dostat volitelné IQ v katalogu kolem 20 [odhad], tedy stupeň 2 (zápis 2E u havrana podle tabulky výše). Opora: havrani plánují do budoucna srovnatelně s lidoopy (Kabadayi a Osvath 2017, Science), vrány novokaledonské vyrábějí nástroje. Platí pro havrana i vránu, IQ 20 [odhad], stupeň 2.
- Výhoda: zachytí zvířata s nadlidskými dílčími schopnostmi (prostorová paměť, smysly, sociální vazby) bez zvýšení herního stupně. Nevýhoda: písmeno přestává být čistě zvířecí klasifikace a pro hru je potřeba říct, co písmeno ovlivňuje (OT-35).
- Význam písmena [R, Jan 2026-12-17 13:23]: "Písmeno zatím nic ovlivňovat nebude, je to jen zatím porovnání se zvířetem, třeba delfínem, může mít vyšší písmeno, ale na lidské stupnici bude mnohem níž." Písmeno tedy zatím nemá herní účinek a slouží jen k porovnání. Zvíře (například delfín) smí mít vyšší písmeno než člověk a zároveň výrazně nižší číslo. Z toho plyne, že úsek písmen musí sahat nad skóre člověka (OT-35 a, b); varianta ponechat UK-22 jen pro zvířata tím odpadá.
- Rozšíření úseku [R, Jan 2026-12-17 13:24]: "Jo a ten rozsah se tedy musí rozšířit." Úsek písmen 0 až 430 z UK-22 se rozšiřuje nad skóre člověka, aby zvíře mohlo mít vyšší písmeno než člověk. Úsek je celá škála 0 až 1000, šířka třídy 38,46 bodu, průměrný člověk L [R, Jan 2026-12-17 13:25, UK-24]. Písmena v tabulce níže jsou přepočítaná na nový úsek.
- (B) Ekvivalent IQ: kognice zvířete se vyjádří jako lidské IQ nebo mentální věk podle literatury a převede křivkou na stupeň, ze kterého se odvodí písmeno. Nevýhoda: srovnání zvířecí kognice s lidským IQ je v literatuře sporné a míchá škály (viz výše).
- (C) Písmena podle pořadí druhů v žebříčku kognice, bez číselného skóre. Jednoduché, ale bez vazby na data.
Doporučení [NÁVRH]: varianta (A), protože vychází z dat katalogu a nemíchá lidskou a zvířecí škálu.

Příklad varianty (A). Skóre = průměr 10 dílčích indexů krát 4,3 (surová hodnota 100 = skóre 430). Vlk, zajíc a jelen jsou z katalogu (ecss/katalog/vlk_obecny.json, zajic_polni.json, jelen_evropsky.json, pracovní odhady ECSS). Ostatní druhy v katalogu nejsou, jejich indexy jsou [odhad] podle pořadí kognice známého z literatury (nástroje, sociální učení, řešení problémů), bez konkrétního zdroje.

| druh | průměr indexů | skóre | písmeno na úseku 0 až 1000 | poznámka |
| --- | --- | --- | --- | --- |
| slimák | 3 [odhad] | 13 | A (dříve A) | |
| ryba | 8 [odhad] | 34 | A (dříve C) | |
| slepice | 14 [odhad] | 60 | B (dříve D) | |
| zajíc | 18,2 | 78 | C (dříve E) | katalog |
| jelen | 23,7 | 102 | C (dříve G) | katalog |
| kráva | 24 [odhad] | 103 | C (dříve G) | |
| prase | 32 [odhad] | 138 | D (dříve I) | |
| vlk | 36,8 | 158 | E (dříve J) | katalog; koncept v 3.2 uvádí příklad vlk 1F, ten odpovídá jinému rozdělení |
| pes | 38 [odhad] | 163 | E (dříve J) | |
| havran | 40 [odhad] | 172 | E (dříve K) | |
| delfín | 48 [odhad] | 206 | F (dříve M) | |
| šimpanz | 60 [odhad] | 258 | G (dříve P) | |
| člověk průměrný | 100 | 430 | L ze všech 10 indexů; podle UK-26 se písmeno počítá ze 7 indexů, člověk K. Zápis 12K je starší ukázka stupně při IQ 100. Katalogový profil má průměr indexů myšlení 105,7, a ten je podle UK-31 IQ ekvivalent, takže po UK-32 vychází 13K | katalog clovek.json |

Písmeno = písmeno s pořadím floor(skóre / 38,46), A = 0, úsek 0 až 1000 [R, Jan 2026-12-17 13:25, UK-24]. V závorce jsou písmena ze zrušeného úseku 0 až 430 (šířka 16,54). Skóre v tabulce je ze všech 10 indexů; podle INT-N1 [R, UK-25] se písmeno bude počítat jen z indexů mimo myšlení (rozdělení OT-34), takže delfín může vyjít výš; tabulka se přepočítá po rozhodnutí OT-34. Příklad vlk 1F v 3.2 je jen ukázka zápisu, ne výsledek mapování.

Co o Inteligenci říká Organismus:
- M02: KEY.atributy.intelligence, stupeň 0 až 40, 0 jen inteligence (organismus/M02_telo_atributy/M02_telo_atributy.md ř. 17). Bonus stupně 0 je -10 jen u inteligence (ř. 44, RULE.M02.Bonus ř. 64).
- M02: výchozí Inteligence druhů laň 1, zajíc 1, vlk 1, člověk 12, skřet 4 (PAR.M02.atributy_druhu, ř. 54).
- M02: podlaha bonusu Inteligence na bonusu stupně 2 (ř. 37 a 66).
- M02 zadání kódu: převod historického enumu InteligenceDruhu (Low, Medium, High) na číslo je otevřený (organismus/M02_telo_atributy/ZADANI_KOD_M02.md ř. 36).
- M03: únava snižuje bonus Inteligence o 2 při Exhausted a výš (RULE.M03.FatiguePenalty, organismus/M03_potreby_vyziva/M03_potreby_vyziva.md ř. 113).
- M08: kapacita paměti se upravuje bonusem inteligence (RULE.M08.EffectiveCapacity, organismus/M08_pamet/M08_pamet.md ř. 65; závislost ř. 24 a 100).
- M15: modul je jen pro tvory s dostatečnou inteligencí, hlavně humanoidy (organismus/M15_lidske_schopnosti/M15_lidske_schopnosti.md ř. 5), čte bonus z M02 (ř. 25).
- M06, M07, M09, M10: přímou zmínku Inteligence nebo IQ jsem v jejich modulech nenašel. M19 ochočení čte bonusy z M02 (organismus/M19_ochoceni/M19_ochoceni.md ř. 23).
- IQ jako parametr Organismus nemá. Katalog ECSS může nést volitelnou hodnotu IQ [R, Jan 2026-12-17 7:44].

Kandidáti na změnu Organismu: K-16 (převod IQ na stupeň v adaptéru, pravidlo chybějícího IQ), K-17 (postfix A až Z u zvířecí Inteligence a jeho mapování). Jsou v sekci 9.

Otázky OT-30 až OT-33 jsou v sekci 11. TD-03 je rozhodnutý [UK-32], OT-13 je uzavřený [UK-63].

### 3.3 Anatomie

- Anatomie je objektová. Skupiny objektů jsou hlava, trup, koncetina, ocas, kridlo, ploutev a chapadlo, jako uzavřený výčet v datech modelu [R, MIG-D4]. V Organismu zůstávají klíči [R, R2-21].
- Uvnitř objektu jsou entity. Počet entity se udává na jeden objekt [R, MIG-D1].
- Varianty objektů a entit jsou uzavřený slovník. Neznámá varianta je chyba [R, MIG-D4].
- Trup je vitální a má obranu podle druhu [R, MIG-D5].
- Profil bez trupu je chyba, pokud není označený no_trunk [R, MIG-D7, UK-02]. Chybějící jiná vitální část je varování [R, R2-16b, UK-02].
- Funkce jsou pohyb, uchop, utok, smysl a obrana. Vitalita je samostatný příznak is_vital [R, R2-24].
- Typy úchopu jsou plny, castecny, zobak, chapadlo, chobot a zadny. Kódy obrany jsou kuze, srst, krunyr a zadna [R, R2-16, R2-23].
- Počet částí schopných úchopu se zadává jako strop validace: smí být nejvýš rovný součtu počtů částí s funkcí uchop, větší je chyba validace, menší je platný a není to varování. Volné části jsou min(deklarace, úchopové části bez pohybu) [R, R2-25, R2-27, UK-01].
- Klíče jsou bez diakritiky [R, R2-23].
- Rozšíření slovníku znamená novou verzi modelu. Stará verze se odmítne [R, MIG-D3].
- Chobot je entita hlavy [R, Jan 2026-12-27 23:20, UK-66], stejně jako parohy, rohy a zobák. Je to de facto nos s parametry podobnými chapadlu a s čichovým a dalším ústrojím. Ztráta hlavy znamená, že se hlava oddělí od zbytku těla a všechny entity na hlavě zůstávají součástí hlavy, pokud nejsou oddělené. Samotný chobot lze ztratit a hlava zůstane. Dříve otevřený bod OT-05 (DM-D3, H6, A9).

### 3.4 Schopnosti a modifikátory [N]

Speciální schopnost je sdílený modul se seznamem úprav. Úprava má cílový parametr, operaci (nasobeni, pricteni, prepsani), podmínky a prioritu. Dvě přepsání stejného parametru na stejné prioritě jsou chyba validace. Pořadí skládání (OBL-3, OT-12) je rozhodnuté [R, Jan 2026-12-27 22:03, UK-62]:

1. Vrstvy se skládají v pořadí: základ druhu, genetika jedince, odchylky, schopnosti, stav instance, podmínky situace.
2. Uvnitř vrstvy se nejdřív sčítá, potom násobí a nakonec přepisuje.
3. Shoda priorit se řadí podle ordinálního id, nikdy podle pořadí v souboru.
4. Ořez do mezí se dělá až na konci.
5. Při spawnu se složení zkompiluje do polí, takže tick nealokuje.

Rozdělení vrstev [R, Jan 2026-12-27 22:03, UK-62]: vrstvy 1 až 4 (základ druhu, genetika jedince, odchylky, schopnosti) dávají výchozí hodnotu instance v defaultním stavu. Nejsou zamčené navždy: schopnosti může jedinec během života získat nebo ztratit a evidované odchylky může změnit návrhář, ale samy se nemění každý tik. Vrstvy 5 a 6 (stav instance, podmínky situace) jsou dočasné efekty, které výchozí hodnotu upravují přičtením, násobením nebo přepisem.

### 3.5 Kapacita, znalost, dovednost, zkušenost

Instinkt, kognitivní kapacita, autonomie a chování se drží odděleně [R, KONCEPT 7 podle E1-29, ve stavu doporučení přijatého v textu konceptu]. NÁVRH vlastníků:

- kapacita a instinkt patří druhu (katalog),
- znalost patří jedinci, skupině a artefaktům,
- dovednost vzniká praxí,
- zkušenost patří historii,
- autonomie je odvozená [R, Jan 2026-12-28 00:12, UK-71]. Pravidlo odvození je NÁVRH, zapsaný se souhlasem Jana 2026-12-28 00:17, ne jako rozhodnutí: počítá se pro jedince; základ druhu dají jen dílčí parametry řešení problémů, plánování, učení a paměť, ne souhrnný stupeň Inteligence; zkušenost a vývoj jedince (věk) můžou základ posunout nahoru; výsledek se zařadí do jedné ze sedmi úrovní podle hranic, které jsou parametry k ladění; když vstup chybí, autonomie je neznámá a M06 jede základním modelem. Instinkt ani aktuální motivace autonomii nezvedají. Pořadí sedmi úrovní od reaktivní po reflexivní je součástí tohoto NÁVRHu.

Úroveň mění životy a vitalitu. Že by zlepšovala dovednosti, je zapsané u úrovně [R, Jan 2026-12-16], ale mechanika není definovaná [O].

### 3.6 Síla: samostatné návrhy [N]

Oddíl sbírá Janovy nápady, jak řešit sílu. Každý návrh je samostatný, žádný zatím není rozhodnutí a mohou se navzájem vylučovat nebo doplňovat. Výběr patří Janovi.

| ID | Návrh | Vstupy | Postup | Výstup (vede_k) | Stav |
| --- | --- | --- | --- | --- | --- |
| SIL-N1 | Síla ze svaloviny a rozložení do částí těla (Jan, 2026-12-17 9:25) | koeficient svaloviny na kg těla (podíl svalů na hmotnosti druhu), hmotnost jedince, reálný poměr síla na 1 kg svalu | 1. Z hmotnosti a koeficientu svaloviny vyjde hmotnost svalů. 2. Z reálných hodnot se odvodí, jaké síle odpovídá 1 kg svalu. 3. Vznikne celková síla tvora. 4. Celková síla se v poměrech rozdělí do končetin a hlavy (poměry podle anatomie, například podle funkcí pohyb, uchop, utok). | celková síla tvora a síla jednotlivých částí těla; z několika hodnot by se mohl dopočítat zbytek (Jan: možná) | návrh, otevřeno |
| SIL-N2 | Bonus síly ze součinu síly a výkonu svalů, čistý experiment (Jan, 2026-12-17 9:28) | koeficient síly svalů v N/kg, výkon svalstva těla na kg | 1. Vynásobit koeficient síly v N/kg výkonem svalstva na kg. 2. Výsledek použít jako bonus síly. 3. Z bonusu stanovit herní stupeň. Jan sám neví, jak to vyjde. | bonus síly a herní stupeň síly | experiment, otevřeno |
| SIL-N3 | Malá sada konstant podle typu tvora a typu svalstva (Jan, 2026-12-17 10:37) | typ těla a pohybu (například sprinter zajícovec, vytrvalý běžec psovitý, primát nebo dvounožec, letec), typ svalstva (délka vláken, síla N/kg, výkon W/kg), poměry rozdělení do částí těla | 1. Druh zadá jen hmotnost, podíl svalů a typ. 2. Z typu se převezmou konstanty svalstva a poměry částí. Úprava [N, Jan 2026-12-17 11:27, NÁVRH]: typ druh nezadává sám, převezme ho ze své hrubé skupiny organismu (T-SKUPINA-ORG, sekce 3.7); druh smí výchozí typ přepsat jen výjimkou s důvodem. 3. Dopočítá se celková síla podle SIL-N1 a síla částí těla. 4. Jiná hmotnost nebo podíl svalů jedince (slabý nebo obrovský vlk) se přepočítá automaticky. | celková síla tvora a síla částí těla pro libovolného jedince daného typu | návrh, otevřeno |

Poznámky k SIL-N1 [N, Willage-manager]: poměry rozdělení patří do tabulky anatomie (vrstva částí těla), aby návrh splnil pravidlo vede_k. Reálné poměry síla na kg svalu je potřeba doložit zdrojem (Willage-source). Převod celkové síly na herní stupeň se řídí UK-13 (škála 1 až 32) a definuje se ve F1. Genetika může posouvat koeficient svaloviny v rozsahu druhu (kap. 6).

Poznámky k SIL-N2 [N, Willage-manager]: součin N/kg a výkonu na kg nemá přímý fyzikální význam, proto ho brát jako bezrozměrný index po normalizaci (například vůči referenčnímu tvoru). Ověřit na kotvách (člověk, vlk, býložravec), jestli pořadí tvorů dává smysl, a teprve pak navázat převod na stupeň 1 až 32 (UK-13, F1). Může stát samostatně, nebo jako doplněk SIL-N1.

Poznámky k SIL-N3 [N, Willage-manager, NÁVRH]: tabulka typů naplněná hodnotami z příkladů k SIL-N2 a SIL-N1. Každý typ má zatím jen jeden vzorový druh, takže konstanty jsou pracovní a je potřeba je ověřit na dalších druzích stejného typu.

| typ (NÁVRH) | vzorový druh | síla N/kg svalu | výkon W/kg svalu | zadní končetiny | přední končetiny nebo křídla | trup a zbytek | stav hodnot |
| --- | --- | --- | --- | --- | --- | --- | --- |
| sprinter zajícovec | zajíc polní | 8 765 | 222 | 35,1 % | 20,0 % | 44,9 % (z toho hřbet 19,1 %) | síla a výkon doložené pro zajíce, poměry odhad z [R1, R2] |
| vytrvalý běžec psovitý | vlk obecný | 3 893 | 104 | 32,5 % | 32,6 % | 35,0 % (z toho hřbet 21,1 %) | náhrada chrt, odhad |
| primát nebo dvounožec | člověk | 3 143 | 164 | 55 % | 19 % | 26 % (hlava a trup) | odhad, viz příklad k SIL-N2 a [R3] |
| letec | havran polní | 2 329 | 350 | nohy 40,8 % | křídla 59,2 % | nezjištěno | náhrada krkavcovití, sojka, holub, odhad |

Druh by pak v katalogu měl hmotnost, podíl svalů a odkaz na typ. Úprava [N, Jan 2026-12-17 11:27, NÁVRH]: odkaz na typ se nahrazuje hrubou skupinou organismu, typ je výchozí hodnota skupiny; vlastní odkaz na typ má druh jen při výjimce. Typ svalstva podle délky vláken zatím není samostatně doložený: délka vláken je v příkladech jen nepřímo vidět v N/kg (zajíc krátká vlákna, vysoké N/kg).

Ilustrace automatického přepočtu [NÁVRH, hmotnosti jsou ilustrační, ne doložený rozsah vlka]: vlk se stejným typem a konstantami (44 % svalů, 3 893 N/kg, poměry podle typu psovitý).

| jedinec | hmotnost kg | celková síla kN | zadní končetiny kN | jedna zadní kN | jedna přední kN |
| --- | --- | --- | --- | --- | --- |
| slabý vlk | 30 | 51,39 | 16,68 | 8,34 | 8,38 |
| vlk z příkladu | 40 | 68,52 | 22,24 | 11,12 | 11,18 |
| obrovský vlk | 60 | 102,78 | 33,36 | 16,68 | 16,77 |
| slabý vlk, 40 % svalů | 30 | 46,72 | 15,16 | 7,58 | 7,62 |
| obrovský vlk, 50 % svalů | 60 | 116,79 | 37,91 | 18,95 | 19,06 |

Podíly svalů 40 % a 50 % jsou také jen ilustrační. Vazba na vznik jedince (kap. 6): hra ze seedu vybere hmotnost a podíl svalů z rozsahů druhu, případně podle genetiky, a síla celého tvora i částí těla se dopočítá z konstant typu bez dalších údajů.

SIL-N3 odpovídá zásadě tabulek před kódem (kap. 8, UK-11) a presetům (kap. 8.5): typ je pojmenovaný řádek tabulky, který se při tvorbě katalogu rozvine na hodnoty druhu. Presety jsou ale volitelné pozdější zjednodušení (F9) a model musí fungovat i bez nich, takže druh může mít i vlastní hodnoty. Úprava [N, Jan 2026-12-17 11:27, NÁVRH]: vlastní hodnoty druhu zůstávají možné jako výjimka, výchozí hodnoty ale dává skupina přes svůj typ.

Příklad k SIL-N2 [N, experiment, pracovní odhady]:

Volba ptáka: havran polní (Corvus frugilegus), protože Jan napsal "havran". Kde chybí druhová hodnota, je podle Janova potvrzení použita hodnota příbuzného tvora a náhrada je uvedena.

| tvor | hmotnost kg | podíl svalů | hmotnost svalů kg | síla N/kg svalu | výkon W/kg svalu | součin | index vůči člověku | ukázkový stupeň |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| zajíc polní | 3,4 [O1] | 46,5 % [O2, zajíc Lepus californicus] | 1,58 | 8 765 [O3] | 222 [O3] | 1 942 000 | 3,77 | 31 |
| člověk (reference) | 70 [O4] | 34,5 % [O5] | 24,2 | 3 143 [O6] | 164 [O7] | 515 000 | 1,00 | 16 |
| havran polní | 0,45 [O8] | 35,5 % [O9, sojka Aphelocoma coerulescens, jen pohybové svaly] | 0,16 | 2 329 [O10, O11, holub] | 350 [O10, krkavcovití] | 815 000 | 1,58 | 21 |
| vlk obecný | 40 [O12] | 44 % [O13, pes mimo chrta] | 17,6 | 3 893 [O14, chrt] | 104 [O14, chrt] | 405 000 | 0,79 | 13 |

Doplňkově výkon na kg těla (podíl svalů krát W/kg svalu): zajíc 103, člověk 57, havran 124, vlk 46 W/kg. Celková síla svalů (hmotnost svalů krát N/kg svalu): zajíc 13,9 kN, člověk 75,9 kN, havran 0,37 kN, vlk 68,5 kN.

Komentáře:

- Jak je spočítaná síla N/kg svalu: součet maximálních izometrických sil svalů dělený jejich hmotností. Síla svalu = fyziologický průřez krát specifické napětí 0,3 MPa (tak to počítají zdroje O3 a O14, u člověka O6 jsem použil stejné napětí). Protože síla na kg svalu = napětí / (hustota krát délka vláken), závisí hlavně na délce vláken a zpeření svalu. Zajíc má krátká vlákna (vážený průměr asi 5 cm), proto má nejvyšší N/kg; člověk a pes mají delší (asi 11 cm). U ptáka je to odhad: jeden prsní sval holuba 52 g při těle 556 g [O11], délka vláken 42 až 82 mm, vzat průměr asi 6,4 cm [O11], hustota svalu 1,056 g/cm3 [O15], střední napětí prsního svalu krkavcovitých při vzletu 157 kPa [O10].
- Zdroje:
  - [O1] Williams et al. 2007, Functional specialisation of the pelvic limb of the hare (Lepus europaeus), https://pmc.ncbi.nlm.nih.gov/articles/PMC2100287/ (svaly jedné pánevní končetiny 280 g = 8,2 % těla, z toho tělo asi 3,4 kg); rozsah 3 až 4 kg uvádí https://mammal.org.uk/british-mammals/brown-hare
  - [O2] Muchlinski et al. 2012, Muscle Mass Scaling in Primates, tab. II, Lepus californicus svaly 46,5 % těla (data Grand 1977), https://pinniped.net/muchlinski2012.pdf. Williams 2007 dává pro zajíce polního jen pohybové svaly: pánevní končetiny 16,3 %, hrudní 9,3 %, hřbetní 8,9 %, tedy asi 34,5 % bez ostatních svalů.
  - [O3] Williams et al. 2007, tamtéž, tab. 2 (síla a výkon svalů pánevní končetiny zajíce; výkon odhadnutý jako 0,1 krát síla krát rychlost). Vlastní součet přes 33 svalů: 8 765 N/kg a 222 W/kg.
  - [O4] referenční člověk 70 kg, ICRP Publication 23, https://www.icrp.org/publication.asp?id=ICRP+Publication+23
  - [O5] Janssen et al. 2000, Skeletal muscle mass and distribution in 468 men and women, https://pubmed.ncbi.nlm.nih.gov/10904038/ (muži 38,4 %, ženy 30,6 %; 34,5 % je jejich průměr, odhad pro průměrného člověka)
  - [O6] Ward et al. 2009, Are Current Measurements of Lower Extremity Muscle Architecture Accurate?, tab. 3, https://muscle.ucsd.edu/pubs/pdf/Ward_CORR_2009.pdf (28 svalů dolní končetiny, vlastní součet PCSA krát 0,3 MPa dělený hmotností)
  - [O7] Bozek, Wei, Yan et al. 2017, Chimpanzee super strength and human skeletal muscle evolution, PNAS, https://www.pnas.org/doi/10.1073/pnas.1619071114 (model lidského svalu, maximální dynamický výkon 163,8 W/kg)
  - [O8] BTO BirdFacts Rook, 452,3 g, https://www.bto.org/learn/about-birds/birdfacts/rook; rozsah 337 až 531 g: https://animaldiversity.org/accounts/Corvus_frugilegus/
  - [O9] Hartman 1961, Locomotor Mechanisms of Birds, Smithsonian Misc. Coll. 143, tab. 3 a 4, Aphelocoma coerulescens: svaly horní končetiny 21,02 %, dolní končetiny 14,50 %, https://bhl-open-data.s3.us-east-2.amazonaws.com/ocr/item-079637/item-079637.txt. Pro havrana polního: podklíčkový sval 2,4 % těla a 15,0 % hmotnosti prsního svalu, z toho prsní sval asi 16 % a letové svaly asi 18,4 % (svaly obou stran), zdroj Repin a kol., srovnávací analýza krkavcovitých, https://cyberleninka.ru/article/n/sravnitelnyy-ekologo-morfologicheskiy-analiz-letatelnogo-apparata-ptits-semeystva-vranovye-corvidae. Letové svaly tedy tvoří velkou část hmoty ptáka; u krkavcovitých k nim Hartman uvádí ještě svaly nohou 10 až 15 %.
  - [O10] Jackson a Dial 2011, Scaling of mechanical power output during burst escape flight in the Corvidae, J Exp Biol 214, https://journals.biologists.com/jeb/article/214/3/452/33507/Scaling-of-mechanical-power-output-during-burst (prsní sval v průměru 14,7 % těla; střední napětí 157 kPa; střední výkon sojky šedé 350 W/kg, maximum 471 W/kg)
  - [O11] Regional patterns of pectoralis fascicle strain in the pigeon, J Exp Biol 208, tab. 1, https://journals.biologists.com/jeb/article/208/4/771/9419/Regional-patterns-of-pectoralis-fascicle-strain-in (holub jako náhrada za havrana: prsní sval 52,0 g, tělo 556 g, délky vláken 82,3, 73,7, 56,1 a 42,3 mm)
  - [O12] IUCN Canid Specialist Group, Grey wolf, samec průměr 40 kg, https://canids.org/canids/grey-wolf/
  - [O13] Miller's Anatomy of the Dog, kap. The Muscular System, https://veteriankey.com/the-muscular-system/ (podle Gunn 1978 mají psi mimo chrta asi 44 % svalů, chrti 57 %)
  - [O14] Williams et al. 2008, Functional anatomy and muscle moment arms of the pelvic limb of an elite sprinting athlete: the racing greyhound, https://pmc.ncbi.nlm.nih.gov/articles/PMC2644771/ (vlastní součet přes 21 svalů pánevní končetiny: 3 893 N/kg a 104 W/kg, výkon odhadnutý stejně jako u zajíce)
  - [O15] Leonard et al. 2021, Anatomical and ontogenetic influences on muscle density, Sci Rep, https://pmc.ncbi.nlm.nih.gov/articles/PMC7822901/ (1,0558 g/cm3 pro dospělé svaly)
- Doložené přímo pro daný druh: hmotnost zajíce, havrana a vlka; síla a výkon svalů zajíce; podíl letových svalů havrana (dopočtený ze dvou doložených indexů). Náhrada příbuzným tvorem: podíl svalů zajíce (Lepus californicus), člověka (průměr mužů a žen), havrana (sojka Aphelocoma, jen pohybové svaly, bez svalů trupu a krku, tedy spíš dolní mez), vlka (pes); síla a výkon člověka (dolní končetina), vlka (chrt, pánevní končetina), havrana (výkon krkavcovitých, stavba prsního svalu holuba). Odhad: výkon u savců je modelový odhad, ne přímé měření, a u člověka je z jiného modelu než u zajíce a psa, takže hodnoty výkonu nejsou plně srovnatelné.
- Ukázkový stupeň [NÁVRH pro ilustraci, definice patří do F1]: stupeň = 16 + 8 krát log2(index), člověk = 16, každé zdvojnásobení indexu přidá 8 stupňů, výsledek zaokrouhlený a omezený na 1 až 32 (UK-13).
- Pořadí podle součinu: vlk 0,79, člověk 1,00, havran 1,58, zajíc 3,77. Jako absolutní síla to smysl nedává: havran (0,45 kg) by vyšel silnější než vlk (40 kg) a člověk, a zajíc nejsilnější. Jako síla na kg těla je pořadí uvěřitelnější (zajíc je známý silnými zadními běhy), ale vlk pod člověkem působí sporně.
- Co z toho plyne pro SIL-N2: součin N/kg krát W/kg neobsahuje hmotnost těla ani hmotnost svalů, takže neměří absolutní sílu, ale vlastnost svalové tkáně a její stavby (hlavně délku vláken). N/kg se mezi druhy liší asi 3,8krát a W/kg asi 3,4krát, takže rozdíly nedělá podíl svalů, ale stavba svalu. Když se index vztáhne na kg těla, výsledek je relativní ukazatel, ne síla tvora. Pro absolutní sílu je vhodnější SIL-N1 (hmotnost krát podíl svalů krát síla na kg svalu), SIL-N2 by mohl být nejvýš opravný koeficient. Citlivost: kdyby se u vlka vzal podíl svalů chrta 57 %, součin se nezmění, protože podíl svalů do něj nevstupuje.

Příklad k SIL-N1: rozdělení síly do částí těla [N, pracovní odhady]:

Celková síla podle SIL-N1 = hmotnost krát podíl svalů krát síla N/kg svalu, hodnoty z příkladu k SIL-N2. Rozdělení do částí je podle podílu svalové hmoty v dané oblasti a předpokládá stejnou sílu na kg svalu ve všech oblastech (zjednodušení). Síly jsou v kN, podíly ze svalové hmoty tvora.

| tvor | celková síla kN | zadní končetiny (podíl, síla, jedna) | přední končetiny nebo křídla (podíl, síla, jedna) | hlava | trup a zbytek (podíl, síla) |
| --- | --- | --- | --- | --- | --- |
| zajíc polní | 13,86 | 35,1 %, 4,86, jedna 2,43 [R1] | 20,0 %, 2,77, jedna 1,39 [R1] | nezjištěno, je ve zbytku | hřbetní svaly 19,1 %, 2,65; zbytek 25,8 %, 3,58 [R1, R2] |
| člověk | 75,90 | dolní končetiny 55 %, 41,75, jedna 20,87 [R3] | paže 19 %, 14,42, jedna 7,21 [R3] | nezjištěno, je v hlavě a trupu | hlava a trup 26 %, 19,73 [R3] |
| havran polní | 0,37 | nohy 40,8 %, 0,15, jedna 0,08 [R4] | křídla 59,2 %, 0,22, jedno 0,11 [R4] | nezjištěno | nezjištěno, pohybové svaly bez trupu a krku [R4] |
| vlk obecný | 68,52 | 32,5 %, 22,24, jedna 11,12 [R5] | 32,6 %, 22,36, jedna 11,18 [R5] | čelistní svaly asi 1,6 až 3,5 % svalů, asi 1,1 až 2,4 kN [R6, pes] | hřbet 21,1 %, 14,42; zbytek 13,9 %, 9,50 [R5] |

Komentáře:

- Zdroje poměrů:
  - [R1] Williams et al. 2007, zajíc polní, https://pmc.ncbi.nlm.nih.gov/articles/PMC2100287/ (obě pánevní končetiny 16,3 % těla, hrudní končetiny 9,3 %, hřbetní svaly 8,9 %). Podíly jsou vztažené k celkovému podílu svalů 46,5 % (Lepus californicus, Muchlinski 2012, [O2]).
  - [R2] zbytek zajíce 46,5 - 34,5 = 12,0 % těla, tedy 25,8 % svalů; obsahuje hlavu, krk, břišní a další svaly, které [R1] neuvádí.
  - [R3] ICRP Publication 89, odst. 590, https://psec.uchicago.edu/Simulation/icrpp89.pdf (dospělý člověk: hlava a trup 25 až 30 %, horní končetiny 18 až 20 %, dolní končetiny 55 % svalů, podle ICRP 1975). Hodnoty 19 % a 26 % jsou volba uvnitř doloženého rozsahu, aby součet dal 100 %.
  - [R4] Hartman 1961, tab. 3 a 4, sojka Aphelocoma coerulescens jako náhrada za havrana: svaly křídel a pletence 21,02 %, svaly nohou 14,50 % těla; podíly jsou z jejich součtu 35,52 %. Svaly trupu, krku a hlavy Hartman nevážil.
  - [R5] chrt jako náhrada za vlka: Williams et al., hrudní končetina chrta, https://pmc.ncbi.nlm.nih.gov/articles/PMC2644772/ (obě hrudní končetiny 18,6 % těla, pánevní 18,5 %, hřbet dalších 12 %, nepublikovaná data Rodgers); vztaženo k 57 % svalů u chrta (Gunn 1978 přes [O13]). Zbytek 7,9 % těla je 13,9 % svalů a obsahuje hlavu a krk.
  - [R6] čelistní svaly psa (náhrada za vlka): 147,7 g při těle 19,0 kg, https://pmc.ncbi.nlm.nih.gov/articles/PMC12594181/. Zdroj neuvádí, zda jde o jednu, nebo obě strany, proto rozsah 0,78 až 1,55 % těla, tedy asi 1,6 až 3,5 % svalů při 44 % svalů. Hlava vlka je tedy malá část svalů a v tabulce zůstává ve zbytku.
- Doložené a odhad: podíly oblastí jsou doložené, ale u zajíce, havrana a vlka vztažené k celkovému podílu svalů z jiného zdroje nebo příbuzného tvora, proto jsou výsledné procentní podíly odhad. U člověka je podíl dolních končetin doložený, paže a hlava s trupem jsou volba v rozsahu. Hmotnosti a síla na kg svalu jsou z příkladu k SIL-N2.
- Síla je zde součet maximálních izometrických sil svalů dané oblasti, ne užitečná síla na konci končetiny. Skutečná síla na tlapě, ruce nebo zobáku závisí na pákách (momentových ramenech svalů a kostí), které jsou vždy menší než 1, a na zapojení svalů. Pro herní sílu úderu nebo stisku by byl potřeba další převod.
- Poměry rozdělení patří do tabulky anatomie (vrstva částí těla) jako vede_k, jak už říkají Poznámky k SIL-N1. Pak by stačilo mít poměr pro typ těla, ne pro každý druh (viz SIL-N3).
- Ilustrační herní stupeň na část těla [NÁVRH pro ilustraci, definice patří do F1]: stejným převodem jako u SIL-N2 (stupeň = 16 + 8 krát log2(síla části / celková síla člověka)) vychází záporné stupně, například zajíc zadní končetiny asi -16, havran křídla asi -51, člověk dolní končetiny asi 9. Převod vztažený k celkové síle člověka se tedy na části těla a malé tvory nehodí a pro části je potřeba vlastní reference nebo jiná křivka.
- SIL-N2 jako opravný koeficient [N]: index SIL-N2 (vlk 0,79, člověk 1,00, havran 1,58, zajíc 3,77) by mohl násobit sílu části z SIL-N1 jako bonus za kvalitu svalstva. Protože index sám závisí na stavbě svalu, bylo by nutné ho nejdřív ověřit na více druzích.

Příklad: stupeň síly podle lidského rozsahu [N, NÁVRH, Jan 2026-12-17 10:43 až 10:47]:

Předchozí výklad v tomto místě (bonus ze SIL-N2, 1 stupeň = dvojnásobek síly, člověk 12+0) je nahrazen tímto blokem. Zápis stupeň+bonus zde znamená stupeň síly a bonus podle tabulky Dračího doupěte. Že je bonus odvozený z hodnoty stupně, je předpoklad Willage-managera, Jan to zatím výslovně nepotvrdil.

Janovy kotvy: průměrný člověk 12+0, kde 12 je střed základního rozsahu člověka; běžné maximum člověka 16; lidský extrém 18; škála 1 až 32 (UK-13); 1 je minimum a vše pod tím zůstává 1 (Jan 10:49); stupeň kolem 30 má drak (fiktivní tvor, jen kotva, nekalibruje se z reálných dat), 31 až 32 zůstává rezerva (Jan 10:50).

Rozptyl síly dospělých lidí (síla stisku ruky jako ukazatel):

| ukazatel | hodnota | poměr k průměru | zdroj |
| --- | --- | --- | --- |
| průměr mužů a žen, věk 30 | muži 51,6 kg, ženy 31,4 kg, průměr 41,5 kg | 1,00 | [L1], průměr pohlaví dopočten |
| průměrný muž / průměrná žena | 51,6 / 31,4 kg | 1,24 / 0,76 | [L1] |
| slabý dospělý, 10. percentil žen | 24 kg | 0,58 | [L1] |
| 5. percentil smíšené populace | 23,6 kg | 0,57 | [L1], dopočet z průměrů a SD za předpokladu normálního rozdělení |
| 95. percentil smíšené populace | 63,9 kg | 1,54 | [L1], dopočet stejně |
| 99. percentil smíšené populace | 71,3 kg | 1,72 | [L1], dopočet stejně |
| 90. percentil mužů | 64 kg | 1,54 | [L1] |
| elitní siloví sportovci, průměr (malý smíšený vzorek 8 osob) | 55,9 kg proti 36,8 kg u kontrol | 1,52 proti kontrolám | [L2] |
| elitní silový sportovec, maximum vzorku | 82 kg | 1,98 | [L2] |
| vzpěrači silového trojboje, průměr | 63 kg proti mediánu mužů 51 kg | 1,24 | [L3], [L1] |
| svalová hmota muži / ženy | 33,0 / 21,0 kg | 1,57 mezi pohlavími | [L4] |

Zdroje: [L1] Dodds et al. 2014, Grip Strength across the Life Course, PLoS ONE, tab. 2, https://journals.plos.org/plosone/article?id=10.1371/journal.pone.0113637 (věk 30: muži 10. percentil 38, 90. percentil 64 kg; ženy 10. percentil 24, 90. percentil 39 kg; SD 9,6 a 6,0 kg). [L2] Welsch a kol., Comparison of Brachial Artery Vasoreactivity in Elite Power Athletes and Age-Matched Controls, https://pmc.ncbi.nlm.nih.gov/articles/PMC3554649/. [L3] Comparison of grip strength between calisthenic athletes, power lifters, bodybuilders and boxers, 2022, https://www.journalofsports.com/pdf/2022/vol7issue2/PartE/7-2-118-676.pdf (8 vzpěračů). [L4] Janssen et al. 2000, https://pubmed.ncbi.nlm.nih.gov/10904038/ (jen průměr z abstraktu, rozptyl uvnitř pohlaví se nepodařilo načíst). Doložené jsou hodnoty ze zdrojů, dopočtené percentily smíšené populace jsou odhad. Rekordy v mrtvém tahu (510 kg, Guinness World Records, https://www.guinnessworldrecords.com/world-records/heaviest-deadlift) jsem nepoužil, protože chybí srovnatelný průměr běžné populace.

Křivka po částech [NÁVRH]:
- Jemná část, stupně 8 až 18: stupeň = 12 + 6,42 krát log2(síla / 75,9 kN). Jeden stupeň odpovídá násobku 1,114 síly, zdvojnásobení síly asi 6,4 stupně. Kalibrace: běžné maximum člověka = 1,54násobek průměru (95. percentil) padne na 16. Pak lidský extrém 18 odpovídá 1,91násobku, což je blízko nejsilnějšímu sportovci ve vzorku [L2] (1,98). Dolní konec základního rozsahu 8 odpovídá 0,65násobku, blízko slabému dospělému (10. percentil žen 0,58, 5. percentil 0,57). Základní rozsah člověka je tak 8 až 16 se středem 12.
- Hrubá část pod stupněm 8 a nad stupněm 18: jeden stupeň odpovídá dvojnásobku síly. Pod 8: stupeň = 8 - log2(0,65 krát 75,9 kN / síla). Nad 18: stupeň = 18 + log2(síla / (1,91 krát 75,9 kN)).
- Křivka je spojitá v bodech 8 a 18, výsledek se zaokrouhlí a ořízne na 1 až 32.
- Bonus podle Dračího doupěte [předpoklad]: 12 a 13 = 0, 14 a 15 = +1, 16 a 17 = +2, 18 a 19 = +3, a tak dále po dvou stupních; dolů 10 a 11 = -1, 8 a 9 = -2, 6 a 7 = -3. Poznámka (2026-12-17): tabulka bonusů Organismu v M02 (RULE.M02.Bonus) je posunutá o jeden stupeň: 10 až 12 = 0, 13 až 14 = +1, 15 až 16 = +2, 17 až 18 = +3, dolů 8 až 9 = -1, 6 až 7 = -2. Předpoklad z Dračího doupěte tedy tabulce M02 neodpovídá; pro hru platí M02, dokud Jan nerozhodne jinak.

Rozvržení stupňů 1 až 32 [NÁVRH] (síla je celková síla svalů podle SIL-N1):

| stupně | síla | část křivky | kdo tam zhruba padne |
| --- | --- | --- | --- |
| 1 | do 0,55 kN | hrubá, ořez | havran polní 0,37 kN a menší tvorové |
| 2 až 4 | 0,55 až 4,4 kN | hrubá | drobní tvorové, bez dat v příkladech |
| 5 až 7 | 4,4 až 34,9 kN | hrubá | zajíc polní 13,9 kN (stupeň 6) |
| 8 | 34,9 až 52,0 kN | začátek jemné, dolní konec základního rozsahu člověka | slabý dospělý člověk, ilustrační slabý vlk 30 kg (51,4 kN, stupeň 8) |
| 9 až 11 | 52,0 až 71,9 kN | jemná | vlk 40 kg (68,5 kN, stupeň 11) |
| 12 a 13 | 71,9 až 89,2 kN | jemná, průměr člověka | člověk 75,9 kN |
| 14 a 15 | 89,2 až 110,7 kN | jemná | ilustrační obrovský vlk 60 kg (102,8 kN, stupeň 15) |
| 16 a 17 | 110,7 až 137,4 kN | jemná, běžné maximum člověka 16 | silní lidé |
| 18 | 137,4 až 205,1 kN | konec jemné, lidský extrém | nejsilnější lidé |
| 19 až 24 | 205 kN až 13 100 kN | hrubá | velcí reální tvorové: kůň asi stupeň 20 až 21, slon asi 22 až 24 (hrubý odhad, viz níže) |
| 25 až 29 | 13 100 až 420 000 kN | hrubá | místo mezi největšími reálnými tvory a drakem |
| 30 | asi 420 000 až 840 000 kN | hrubá | drak (kotva, fiktivní) |
| 31 a 32 | nad asi 840 000 kN | hrubá, rezerva | rezerva nad drakem |

Velcí tvorové [hrubý odhad]: síla = hmotnost krát podíl svalů krát 3 143 N/kg (hodnota člověka). Kůň 500 kg (střed rozsahu 227 až 900 kg, https://animaldiversity.org/accounts/Equus_caballus/), svaly asi 42 % u neatletických plemen (https://veteriankey.com/muscle-physiology-responses-to-exercise-and-training/), tedy asi 660 kN, stupeň asi 20. Slon: samice slona indického 2 154 kg se svaly 43,06 % (Shoshani a kol., On the Dissection of a Female Asian Elephant, https://digitalcommons.wayne.edu/elephant/), asi 2 915 kN, stupeň asi 22; samec slona afrického průměr 6 000 kg (https://ielc.libguides.com/sdzg/factsheets/african_elephant/characteristics) se stejným podílem svalů jako náhradou, asi 8 120 kN, stupeň asi 24. Síla na kg svalu u velkých zvířat může být nižší kvůli delším vláknům, pak by stupně vyšly nižší. I tak zůstává mezi slonem a drakem asi 6 stupňů.

| tvor | celková síla kN | poměr k člověku | stupeň | bonus | zápis |
| --- | --- | --- | --- | --- | --- |
| člověk | 75,90 | 1,00 | 12 | 0 | 12+0 |
| vlk 40 kg | 68,52 | 0,90 | 11 | -1 | 11-1 |
| vlk 30 kg (ilustrační) | 51,39 | 0,68 | 8 | -2 | 8-2 |
| vlk 60 kg (ilustrační) | 102,78 | 1,35 | 15 | +1 | 15+1 |
| zajíc polní | 13,86 | 0,18 | 6 | -3 | 6-3 |
| havran polní | 0,37 | 0,005 | 1 (ořez) | -6 | 1-6 |
| kůň (hrubý odhad) | asi 660 | asi 8,7 | asi 20 | +4 | asi 20+4 |
| slon (hrubý odhad) | asi 2 900 až 8 100 | asi 38 až 107 | asi 22 až 24 | +5 až +6 | asi 22+5 až 24+6 |

Srovnání alternativ (Jan 10:48 pochybuje, že jedna stupnice sedne lidem i zvířatům) [NÁVRH]:
- (a) Jedna škála po částech s ořezem na 1 (hlavní varianta). Výhoda: jedno číslo pro všechny, lidé jsou jemně rozlišení (vlk 30 a 60 kg se liší o 7 stupňů), velcí tvorové a drak se vejdou. Nevýhoda: havran padá na 1 stejně jako všichni menší tvorové, takže se mezi sebou nerozliší; zajíc 6 je pod základním rozsahem člověka, což dává smysl absolutně, ale neříká nic o jeho síle na kg těla.
- (b) Lidská škála 1 až 18 pro humanoidy a zvířata zapsaná stejnou škálou s postfixem třídy velikosti, obdoba písmen A až Z u inteligence (UK-14). Výhoda: člověk a humanoidi mají rozsah podle Dračího doupěte, zvířata se porovnávají uvnitř své třídy. Nevýhoda: dvě pravidla a nutnost definovat třídy velikosti a jejich hranice; srovnání vlka s člověkem pak vyžaduje číst postfix.
- (c) Relativní síla na kg těla jako druhý údaj vedle absolutního stupně. Z celkových sil a hmotností: člověk 1 084 N/kg (1,00), vlk 1 713 N/kg (1,58), zajíc 4 076 N/kg (3,76), havran 819 N/kg (0,75). Výhoda: ukáže, že zajíc a vlk jsou na kg těla silnější než člověk, což absolutní stupeň skryje. Nevýhoda: druhý údaj navíc a u havrana ho snižuje, že síla je součet sil svalů včetně letových, ne síla na zobáku.

Komentáře:
- Výsledky dávají smysl absolutně: člověk 12, vlk 40 kg o něco slabší 11, slabý vlk 8, obrovský vlk 15, zajíc 6, havran 1, kůň a slon nad lidským extrémem, drak 30.
- Vlk 40 kg vychází těsně pod člověkem. Jeho herní převaha by musela přijít z jiných vlastností (zbraně, rychlost, výkon), nebo z relativní síly podle (c).
- Nejistoty: celkové síly tvorů jsou pracovní odhady z příkladů k SIL-N1 a SIL-N2; percentily smíšené populace jsou dopočet; volba 95. percentilu jako běžného maxima a stupně 8 jako dolního konce základního rozsahu je NÁVRH; hranice hrubé části pod 8 je symetrická volba; bonus je předpoklad.
- Kroll nebo trpaslík: jen ilustrace bez čísel, data o jejich síle nemáme. Pokud by šlo o humanoidy, patřili by do lidské části škály (b), kroll nad lidský extrém, trpaslík podle velikosti pod nebo kolem člověka.

Opravný koeficient síly [N, NÁVRH, Jan 2026-12-17 10:55 a 10:57]: každý tvor (druh) má vlastní opravný koeficient k v rozsahu 0,5 až 1,5, základ je 1,0. Koeficient upravuje základní konstantu typu z SIL-N3 (síla N/kg svalu) zvlášť pro daný tvor: síla N/kg tvora = k krát konstanta typu. Tvorové stejného typu tak sdílejí konstanty a liší se jen svým k. Protože konstanta vstupuje do celkové síly násobením, platí totéž jako stupeň = převod(k krát celková síla). k je v katalogu u druhu s výchozí hodnotou 1,0, takže tvor bez zadaného k se počítá beze změny. Rozdíly mezi jedinci téhož druhu dál dělá hmotnost a podíl svalů (kap. 6), ne k. Příklad použití (Jan, 10:57): tygr a lev mají stejný typ a podobné konstanty, malý rozdíl mezi nimi se doladí jejich k (hodnoty zatím nejsou určené). V jemné části škály (8 až 18) posune k = 1,5 výsledek asi o +4 stupně a k = 0,5 asi o -4 stupně (pod stupněm 8 už platí hrubá část), v hrubé části o +0,6 a -1 stupeň. Ladění je tedy citlivé hlavně u tvorů v lidském rozsahu.

| tvor | síla kN | k = 0,5 | k = 1,0 | k = 1,5 |
| --- | --- | --- | --- | --- |
| člověk | 75,9 | 8 | 12 | 16 |
| vlk 40 kg | 68,52 | 7 | 11 | 15 |
| zajíc polní | 13,86 | 5 | 6 | 7 |

### 3.7 Obratnost: samostatné návrhy [N]

Oddíl sbírá návrhy, jak se dostat k číslu Obratnosti (Jan, 2026-12-17 10:58 až 10:59). Každý návrh je samostatný, žádný není rozhodnutí a mohou se doplňovat. Výběr patří Janovi.

| ID | Návrh | Vstupy | Postup | Výstup (vede_k) | Stav |
| --- | --- | --- | --- | --- | --- |
| OBR-N1 | Složenina z měřitelných hodnot (NÁVRH) | reakční doba (ms), zrychlení (m/s2 nebo délky těla za s2), změna směru a obrat (čas obratu o 180°, poloměr obratu vůči délce těla, úhlová rychlost obratu), případně zručnost úchopu | 1. Každá složka se převede na index vůči průměrnému člověku (u reakční doby a času obratu člověk / tvor, u zrychlení a úhlové rychlosti tvor / člověk). 2. Indexy se sloučí váženým geometrickým průměrem. 3. Výsledný index se převede na stupeň křivkou. | index obratnosti a stupeň Obratnosti 1 až 32 | návrh, otevřeno |
| OBR-N2 | Typy pohybu a koeficient 0,5 až 1,5 na tvora (NÁVRH, obdoba SIL-N3 a opravného koeficientu síly) | typ pohybu (například skokan zajícovec, běžec psovitý, dvounožec, letec), konstanty složek typu, koeficient ko tvora 0,5 až 1,5 | 1. Typ dá konstanty složek. 2. Druh zadá typ a svůj koeficient ko (výchozí 1,0). Úprava [N, Jan 2026-12-17 11:27, NÁVRH]: typ druh nezadává, převezme ho ze své hrubé skupiny (T-SKUPINA-ORG); druh zadá jen ko a smí typ přepsat jen výjimkou s důvodem. 3. Index = ko krát index typu, pak převod na stupeň. | stupeň Obratnosti druhu z typu a koeficientu | návrh, otevřeno |
| OBR-N3 | Odvození z velikosti těla (NÁVRH) | hmotnost nebo délka těla, typ pohybu, koeficient | 1. Z velikosti se odvodí základní obratnost vůči tělu (menší tvor je vůči svému tělu obratnější, alometrie). 2. Úprava typem pohybu a koeficientem. 3. Převod na stupeň. | stupeň Obratnosti z velikosti | návrh, otevřeno |

Poznámky k OBR-N1 [N, Willage-manager]: váhy složek [NÁVRH]: reakce 0,3, zrychlení 0,3, změna směru a obrat 0,3, zručnost úchopu 0,1; bez dat o zručnosti se váhy ostatních složek přepočítají na součet 1 (po 1/3). Geometrický průměr, protože složky jsou poměry. Normalizace vůči průměrnému člověku = index 1,0 = stupeň 12.

Poznámky k OBR-N2 [N, Willage-manager]: koeficient ko by fungoval jako opravný koeficient síly k (0,5 až 1,5, základ 1,0). Typy pohybu mohou být stejné jako typy v SIL-N3, ale nemusí. Úprava [N, Jan 2026-12-17 11:27, NÁVRH]: typy jsou výchozí hodnoty hrubých skupin, společné pro sílu i obratnost, ne samostatná volba druhu.

Poznámky k OBR-N3 [N, Willage-manager]: zdroj pro alometrii obratu: Martin a Sherratt 2026 uvádějí, že manévrovatelnost (nejmenší poloměr obratu) musí být u větších zvířat nižší (https://link.springer.com/article/10.1007/s42991-026-00566-7). Konkrétní exponent zatím není doložený.

Poznámka k rozdělení hbitost a zručnost [N]: hbitost je obratnost celého těla, zručnost je manipulace. Dračí doupě je slučuje do jednoho atributu a Organismus má také jeden atribut Obratnost (M02). Rozdělení by bylo změnou Organismu, tedy kandidát, rozhodne Jan.

Příklad k OBR-N1 [N, pracovní odhady, PŘEKONANÝ přepočtem podle kotev níže]:

Kde chybí data, je podle Jana (11:04) použit kvalifikovaný odhad, označený [odhad] se stručným zdůvodněním. Zručnost úchopu není zahrnuta (žádná data), váhy ostatních tří složek jsou po 1/3. Index složky: u reakční doby a času změny směru člověk / tvor, u zrychlení tvor / člověk. Index obratnosti je geometrický průměr tří indexů.

| tvor | reakční doba ms (index) | zrychlení m/s2 (index) | čas změny směru s (index) | index obratnosti | stupeň | bonus M02 | bonus DrD [předpoklad] |
| --- | --- | --- | --- | --- | --- | --- | --- |
| zajíc polní | 150 (1,45) [odhad] | 7,0 (2,33) [A4, katalog, odhad]; králík východní až 8,36 [A5] | 0,25 (3,20) [A10, katalog, odhad]; obrat o 180° asi 0,40 s [A7] | 2,21 | 19 | +4 | +3 |
| člověk (reference) | 218 (1,00) [A1] | 3,0 (1,00) [A4, katalog, odhad]; elitní sprinteři asi 9,0 [A6] | 0,80 (1,00) [A10, katalog, odhad] | 1,00 | 12 | 0 | 0 |
| havran polní | 260 (0,84) [A3, holub, kos, medosavka] | 4,3 (1,43) [A8, špaček] | 0,30 (2,67) [odhad] | 1,47 | 18 | +3 | +3 |
| vlk obecný | 160 (1,36) [odhad] | 6,0 (2,00) [A4, katalog, odhad]; pes 14,3 ve fázi prvního odrazu [A9] | 0,40 (2,00) [A10, katalog, odhad] | 1,76 | 18 | +3 | +3 |

Zdůvodnění odhadů:
- Reakční doba zajíce 150 ms [odhad]: kořist, jejíž přežití závisí na rychlém útěku, menší tělo a kratší nervové dráhy než člověk; hodnota mezi úlekem ptáků (80 až 100 ms, [A3]) a lidskou reakcí (218 ms).
- Reakční doba vlka 160 ms [odhad]: šelma lovící pohyblivou kořist, podobně rychlá jako zajíc, o něco pomalejší kvůli většímu tělu.
- Čas změny směru havrana 0,30 s [odhad]: ptáci v letu mění směr rychle, hodnota mezi zajícem (0,25 s) a vlkem (0,40 s) z katalogu.

Lidská kalibrace reakční doby [A1] (Woods et al. 2015, vizuální jednoduchá reakční doba): věk 18 až 24 let průměr 217,9 ms, SD mezi osobami 19,5 ms. Dopočet za předpokladu normálního rozdělení: rychlý 5. percentil asi 186 ms (index 1,17), pomalý 95. percentil asi 250 ms (index 0,87). Elitní sprinteři: vizuální reakční doba 99,7 a 107,3 ms proti 130 a 145 ms u kontrol [A2], index asi 2,19 vůči 218 ms. Metody se liší, proto je index elitních sportovců jen orientační.

Křivka [NÁVRH]: stejný tvar po částech jako u síly, ale s kalibrací podle rozptylu reakční doby, protože rozptyl reakční doby je užší než rozptyl síly.
- Jemná část 8 až 18: stupeň = 12 + 17,41 krát log2(index). Jeden stupeň odpovídá násobku 1,041 indexu. Běžné maximum 16 odpovídá indexu 1,17 (rychlý 5. percentil), dolní konec 8 indexu 0,85.
- Nad 18 a pod 8: jeden stupeň odpovídá dvojnásobku indexu. Lidský extrém 18 odpovídá indexu asi 1,27; elitní sprinteři s indexem 2,19 vycházejí na stupeň asi 18,8, tedy blízko 18.
- Ořez 1 až 32, drak kolem 30 jako kotva beze změny.
- Kdyby se použila křivka síly (6,42 stupně na zdvojnásobení), lidské rozdíly v reakci by se smrskly: rychlý 5. percentil by měl jen asi 13,5 místo 16. Proto je pro obratnost vhodnější strmější jemná část. Logaritmus zůstává, mění se jen sklon.
- Výpočet stupňů: zajíc index 2,21 dává 18,8, tedy 19; havran 1,47 dává 18,2, tedy 18; vlk 1,76 dává 18,5, tedy 18; člověk 12.

Zdroje:
- [A1] Woods et al. 2015, Factors influencing the latency of simple reaction time, Front. Hum. Neurosci., https://pmc.ncbi.nlm.nih.gov/articles/PMC4374455/ (průměr 231 ms, po korekci zpoždění hardwaru 213 ms; tabulka podle věku).
- [A2] An appraisal of reaction time in elite sprinters and its comparison with age-matched controls, https://www.ijmrhs.com/medical-research/an-appraisal-of-reaction-time-in-elite-sprinters-and-its-comparison-with-agematched-controls.pdf
- [A3] Speedy revelations, PMC, https://pmc.ncbi.nlm.nih.gov/articles/PMC7062026/ (medosavky: latence vzletu 260 ms; citace: holub 250 ms při reakci na let vyplašeného druha, kos 300 ms na výstražný vizuální podnět; úlek špačka 80 ms). Náhrada za havrana polního.
- [A4] katalog ECSS, ecss/katalog/clovek.json, vlk_obecny.json, zajic_polni.json, metric acceleration_ms2: člověk 3,0, vlk 6,0, zajíc 7,0 m/s2, vše pracovní odhad prototypu.
- [A5] Only the Good Die Old? Ontogenetic Determinants of Locomotor Performance in Eastern Cottontail Rabbits, https://pmc.ncbi.nlm.nih.gov/articles/PMC8802217/ (nejvyšší zrychlení 8,36 m/s2; uvádí pro chrty a gepardy 6 až 12 m/s2). Náhrada za zajíce.
- [A6] Walker a kol., Kinematic Factors Associated With Start Performance in World-class Male Sprinters, https://eprints.leedsbeckett.ac.uk/id/eprint/7810/1/KinematicFactorsAssociatedWithStartPerformanceInWorldClassMaleAM-WALKER.pdf (první kontakt: přírůstek rychlosti 1,57 m/s za 0,175 s, tedy asi 9,0 m/s2, dopočet).
- [A7] Martin a Sherratt 2026, Mechanisms enabling cursorial hares to make abrupt turns, Mammalian Biology, https://link.springer.com/article/10.1007/s42991-026-00566-7 (nejkrajnější obrat asi 180° za asi 0,40 s; úhlová rychlost dopočtena asi 450°/s).
- [A8] Transition from leg to wing forces during take-off in birds, J Exp Biol 215, https://journals.biologists.com/jeb/article/215/23/4115/11277/Transition-from-leg-to-wing-forces-during-take-off (špaček 4,3, zebřička 4,4, hrdlička diamantová 3,4 m/s2). Náhrada za havrana, jiný druh ptáka.
- [A9] Rapid acceleration in dogs, J Exp Biol 212, https://journals.biologists.com/jeb/article/212/12/1930/34725/Rapid-acceleration-in-dogs-ground-forces-and-body (průměrné zrychlení během první oporové fáze zadní končetiny 14,3 m/s2). Náhrada za vlka, jiná metoda měření.
- [A10] katalog ECSS, metric direction_change_s: člověk 0,80 s, vlk 0,40 s, zajíc 0,25 s, pracovní odhad prototypu.

Komentáře:
- Výsledek: zajíc 19, vlk 18, havran 18, člověk 12. Pořadí zajíc nad vlkem a člověkem dává smysl. Havran na úrovni vlka je sporný: jeho reakce (latence vzletu) je pomalejší než lidská a zrychlení jen mírně vyšší, nahoru ho táhne odhadnutá změna směru.
- Všechna tři zvířata vycházejí na úroveň lidského extrému 18 nebo těsně nad ni. Důvod je strmý sklon jemné části, kalibrovaný jen podle reakční doby, a to, že zrychlení a změna směru z katalogu dávají indexy 2 až 3,2. Pokud má být obratnost zvířat rozlišena jemněji, je potřeba kalibrovat křivku podle rozptylu všech složek, ne jen reakce. Rozhodnutí patří do F1.
- Nejistoty: většina vstupů zvířat jsou odhady (katalog prototypu nebo kvalifikovaný odhad). Metody měření zrychlení se mezi studiemi liší (průměr za krok, špička, první odraz), proto jsou použity hodnoty katalogu se stejnou metodou a literatura jen pro srovnání.
- Nejhůř doložené složky: reakční doba zvířat (jen ptáci, latence vzletu), změna směru (katalogové odhady, doložený jen obrat zajíce) a zručnost úchopu (žádná data).
- Jen 2 až 3 čísla na typ plus koeficient (jako síla) by šlo použít: typ pohybu by nesl indexy tří složek a druh svůj koeficient ko (OBR-N2). Hodnoty typů by ale zatím stály na odhadech, dokud nebudou doložená data.
- Bonus: tabulka bonusů v M02 (RULE.M02.Bonus) se od předpokladu bonusu z Dračího doupěte liší posunem o jeden stupeň: M02 má 10 až 12 = 0, 13 až 14 = +1, 15 až 16 = +2, 17 až 18 = +3, 19 až 20 = +4; předpoklad DrD má 12 a 13 = 0, 14 a 15 = +1, 18 a 19 = +3. Proto jsou v tabulce oba bonusy. Pro hru platí tabulka M02, dokud Jan nerozhodne jinak.

Kotvy obratnosti [N, Jan 2026-12-17 11:09, kvalifikovaný odhad]

Jan odsouhlasil tyto kotvy jako kvalifikovaný odhad pořadí, ne jako výpočet.

| stupeň | tvorové | poznámka |
| --- | --- | --- |
| 1 až 4 | hlemýžď, mořská hvězda, lenochod, želva suchozemská | ořez dole na 1 |
| 5 až 6 | slon, hroch, kráva, prase | slon spíš 5 |
| 8 až 10 | neobratný nebo starší člověk, ovce, kachna na souši, medvěd hnědý | neobratný nebo starší člověk je dolní kraj lidského rozsahu; medvěd spíš 9 až 10 |
| 12 | průměrný člověk | reference |
| 16 | běžné maximum člověka | |
| 18 | lidský extrém | |
| nad 18 | kočka, veverka | |

Doplnění kotvy [Jan 2026-12-17 11:20]: kočka by mohla mít kolem 17 až 18. Bere se jako další kotva kočka 17 až 18, která nahrazuje pro kočku původní "nad 18". Původní řádek zůstává kvůli historii. Veverka zůstává nad 18.
| 30 | drak | stejná kotva jako u síly, 31 až 32 rezerva |

Mimo Janovy kotvy: návrh Willage-managera po zploštění křivky dával zajíce, vlka a psa cílově kolem 15 až 17. Není to Janovo rozhodnutí, ověření výpočtem je níže.

Přepočet podle kotev [N, pracovní odhady]:

Předchozí příklad k OBR-N1 výše (výsledky zajíc 19, vlk 18, havran 18) je překonaný: jeho křivka byla kalibrovaná jen podle rozptylu reakční doby a uváděla bonus DrD. Platí přepočet níže. Bonus je podle tabulky M02 (RULE.M02.Bonus), bonus DrD se už neuvádí.

Lidská kalibrace všech tří složek:
- Reakční doba: rychlý 5. percentil má index 1,17 [A1], doloženo, dopočet z průměru a SD.
- Zrychlení: rychlý 5. percentil index 1,35 [odhad]. Zdůvodnění: zrychlení závisí na síle, technice a tréninku, proto se mezi lidmi liší víc než reakční doba, ale méně než síla stisku (95. percentil 1,54, [L1]).
- Změna směru: rychlý 5. percentil index 1,30 [odhad]. Zdůvodnění: změna směru spojuje reakci, rovnováhu a zrychlení, rozptyl je o něco širší než u reakce.
- Složený index rychlého 5. percentilu: geometrický průměr 1,17, 1,35 a 1,30 je 1,27 [odhad]. Předpoklad je, že složky spolu kladně souvisejí (společná tělesná zdatnost). Kdyby byly nezávislé, složený rozptyl by byl užší a křivka strmější.

Křivka podle kotev [NÁVRH]:
- Jemná část 8 až 18: stupeň = 12 + 11,56 krát log2(index). Jeden stupeň odpovídá násobku 1,062 indexu. Běžné maximum 16 odpovídá indexu 1,27, lidský extrém 18 indexu 1,43, dolní konec 8 indexu 0,79. Sklon je mírnější než předchozích 17,41, protože rozptyl všech tří složek je širší než rozptyl samotné reakce.
- Nad 18: jeden stupeň odpovídá zdvojnásobení indexu, stejně jako u síly. Drak na stupni 30 by potřeboval index asi 5 900, tedy je to fiktivní kotva, ne výsledek složek.
- Pod 8: jeden stupeň odpovídá násobku 1,5 indexu [NÁVRH, úprava]. Se zdvojnásobením by lenochod a želva vyšly na 6, mimo kotvu 1 až 4. S násobkem 1,5 jsou na 4, na horním kraji kotvy. Krok je jemnější než zdvojnásobení, protože pomalí tvorové se od sebe liší o řády a zdvojnásobení by je stlačilo k sobě jen málo. Ořez dole na 1.
- Nula u obratnosti [R, Jan 2026-12-17 11:40, UK-17]: Obratnost má škálu 0 až 32. Stupeň 0 znamená prakticky nehybný objekt (například přisedlí tvorové: korál, houba, přisedlý mlž). Křivka dál ořezává dole na 1 pro vše, co se aspoň trochu pohybuje, takže hlemýžď a mořská hvězda zůstávají 1. Organismus připouští minimum 0 pro atributy jako téměř absenci (organismus/ROZHODNUTI.md ř. 179: "Minimum je 0 = téměř absence / pod rozlišovací hranicí"), ale tentýž řádek upřesňuje, že stupeň 0 je povolen jen u inteligence; obratnost 0 je proto s první větou v souladu, s upřesněním ne, a jde o kandidáta na změnu Organismu. Je to obdoba Inteligence, kde 0 znamená tvora bez mozku a škála je 0 až 32.
- Váhy složek zůstávají po 1/3. Změna vah na 0,2 / 0,3 / 0,5 nebo 0,5 / 0,25 / 0,25 posune zajíce, vlka, medvěda a ovci jen o desetiny stupně, takže váhy odchylky od kotev nevyřeší.

Kvalifikované odhady složek kotevních tvorů [odhad]. Člověk je reference: reakce 218 ms [A1], zrychlení 3,0 m/s2 a změna směru 0,80 s (katalog, odhad). Hodnoty zajíce, havrana a vlka jsou z předchozího příkladu. Pes je nahrazen vlkem.

| tvor | reakční doba ms | zrychlení m/s2 | změna směru s | zdůvodnění odhadu |
| --- | --- | --- | --- | --- |
| hlemýžď | 2000 | 0,01 | 30 | velmi pomalý pohyb v řádu mm/s, otočení trvá desítky sekund |
| mořská hvězda | 1500 | 0,005 | 40 | plazí se panožkami, ještě pomaleji než hlemýžď |
| lenochod | 600 | 0,3 | 5 | známý pomalým pohybem, reakce a pohyb několikanásobně pomalejší než člověk |
| želva suchozemská | 500 | 0,3 | 6 | pomalá chůze, těžký krunýř ztěžuje otáčení |
| slon | 350 | 1,5 | 2,5 | velké tělo, pomalejší reakce, rozjezd a otáčení |
| hroch | 350 | 1,5 | 2,5 | podobně těžké tělo jako slon, na souši neohrabaný |
| kráva | 300 | 2,0 | 2,0 | velké hospodářské zvíře, otáčí se pomaleji než člověk |
| prase | 280 | 2,5 | 1,5 | menší a pohyblivější než kráva, ale ne hbitý běžec |
| starší nebo neobratný člověk | 280 | 2,2 | 1,1 | s věkem se reakce i pohyb zpomalují, mírně pod průměrem |
| ovce | 250 | 3,5 | 1,0 | kořist, umí utíkat, ale není považována za hbitou |
| kachna na souši | 280 | 2,0 | 1,2 | kolébavá chůze na souši |
| medvěd hnědý | 220 | 4,0 | 0,9 | umí rychle vyrazit, reakce podobná člověku, otáčení těžkého těla o něco pomalejší |
| kočka | 120 | 8,0 | 0,20 | rychlé reflexy, skok a obrat, hbitější než pes |
| veverka | 120 | 7,0 | 0,15 | malé tělo, rychlé změny směru na stromech |

| tvor | index obratnosti | vypočtený stupeň | bonus M02 | kotva | rozdíl |
| --- | --- | --- | --- | --- | --- |
| hlemýžď | 0,021 | 1 (ořez, bez ořezu asi -1) | -5 | 1 až 4 | 0 |
| mořská hvězda | 0,017 | 1 (ořez, bez ořezu asi -1,5) | -5 | 1 až 4 | 0 |
| lenochod | 0,18 | 4 | -3 | 1 až 4 | 0 |
| želva suchozemská | 0,18 | 4 | -3 | 1 až 4 | 0 |
| slon | 0,46 | 7 | -2 | spíš 5 | +2 |
| hroch | 0,46 | 7 | -2 | 5 až 6 | +1 |
| kráva | 0,58 | 7 | -2 | 5 až 6 | +1 |
| prase | 0,70 | 8 | -1 | 5 až 6 | +2 |
| starší nebo neobratný člověk | 0,75 | 8 | -1 | 8 až 10 | 0 |
| ovce | 0,93 | 11 | 0 | 8 až 10 | +1 |
| kachna na souši | 0,70 | 8 | -1 | 8 až 10 | 0 |
| medvěd hnědý | 1,05 | 13 | +1 | 9 až 10 | +3 |
| člověk průměrný | 1,00 | 12 | 0 | 12 | 0 |
| zajíc polní | 2,21 | 19 | +4 | bez kotvy Jana; návrh 15 až 17 | +2 proti návrhu |
| havran polní | 1,47 | 18 | +3 | bez kotvy | |
| vlk obecný | 1,76 | 18 | +3 | bez kotvy Jana; návrh 15 až 17 | +1 proti návrhu |
| pes | 1,76 | 18 | +3 | bez kotvy Jana; návrh 15 až 17 | +1 proti návrhu |
| kočka | 2,69 | 19 | +4 | 17 až 18 (Jan 11:20; dříve nad 18) | +1 |
| veverka | 2,83 | 19 | +4 | nad 18 | 0 |

Rozdíl je vypočtený stupeň po zaokrouhlení minus nejbližší kraj kotvy, 0 znamená uvnitř kotvy.

Komentáře k přepočtu:
- Sedí: hlemýžď, mořská hvězda, lenochod, želva (díky kroku 1,5 pod stupněm 8), starší člověk, kachna na souši, průměrný člověk a veverka (19, tedy nad 18).
- Odchylky nahoru: slon 7 proti spíš 5, hroch a kráva 7 proti 5 až 6, prase 8 proti 5 až 6, ovce 11 proti 8 až 10, medvěd 13 proti 9 až 10. Medvěd vychází nad průměrným člověkem, protože jeho odhad zrychlení (4,0 m/s2) je vyšší než lidský a reakce podobná. Kotvy řadí velká a těžká zvířata níž, než odpovídá jejich absolutnímu zrychlení a reakci.
- Kočka s doplněnou kotvou 17 až 18 (Jan 11:20): absolutní varianta dává 19, tedy +1 nad kotvou. Kočka je tak nad lidským extrémem 18, i když kotva ji řadí na jeho úroveň nebo těsně pod něj.
- Zajíc, vlk a pes: návrh 15 až 17 se výpočtem nepotvrdil. Zploštění jemné části z 17,41 na 11,56 stupně na zdvojnásobení nestačí, protože indexy těchto tvorů (1,76 až 2,21) leží nad indexem lidského extrému 1,43, tedy už v části nad 18. Vycházejí na 18 až 19 a zajíc je na úrovni kočky a veverky, tedy nad lidským extrémem 18.
- Jedna křivka po částech na všechny kotvy nesedí. Aby zajíc s indexem 2,21 vyšel na 16, musela by být jemná část jen asi 3,5 stupně na zdvojnásobení. Pak by ale rychlý 5. percentil lidí (index 1,27) měl jen asi 13 místo 16. Lidská kalibrace a návrh 15 až 17 pro zajíce si odporují, pokud platí odhadnuté složky.
- Možná úprava [NÁVRH, k rozhodnutí Jana]: kotvy zřejmě hodnotí obratnost vůči velikosti těla nebo neohrabanost, ne absolutní výkon. Zrychlení a změnu směru by šlo měřit vůči délce těla (délky těla za s2, poloměr obratu v délkách těla), jak připouští OBR-N1. Velká zvířata by pak klesla a odchylky medvěda, slona, krávy a prasete by se zmenšily. Zajíc by ale vůči tělu zůstal vysoko, takže by to návrh 15 až 17 nevyřešilo. Druhá možnost je ponechat absolutní složky a kotvy velkých zvířat posunout. Data o délkách těla a poloměrech obratu těchto tvorů zatím nejsou, proto to není spočítané.

Varianta: složky vůči délce těla (NÁVRH)

Zkouška podle Jana (2026-12-17 11:17): zrychlení a doba změny směru se měří vůči délce těla. Původní absolutní varianta výše zůstává beze změny. Vše zde je NÁVRH, délky těla i složky jsou z velké části odhady.

Zvolená normalizace [NÁVRH]:
- Zrychlení: a / L, tedy délky těla za s2 (a je zrychlení v m/s2, L délka těla v m). Index složky = (a / L) tvora / (a / L) člověka.
- Změna směru: čas změny směru krát L, tedy čas na otočku násobený délkou těla. Index složky = (t krát L) člověka / (t krát L) tvora. Zdůvodnění: čas na otočku je tím lepší, čím je kratší, proto se délkou těla násobí, ne dělí. Menší tvor, který se otočí za stejný čas jako větší, je vůči svému tělu obratnější. Kdyby se čas dělil délkou, malý tvor by byl naopak znevýhodněn. Jiná možnost by byla normovat čas odmocninou z délky (dynamická podobnost, čas roste s odmocninou délky); lineární normalizace odpovídá zadání "vůči délce těla" a je jednodušší.
- Reakční doba zůstává absolutní: je to čas nervové odezvy a zpracování podnětu, ne dráha ani pohyb těla, takže ji délka těla přímo neměří. Navíc ji kotvy nehodnotí vůči velikosti.
- Délka těla: u čtyřnožců a ptáků délka hlavy a trupu bez ocasu, u člověka výška postavy (1,75 m podle katalogu ecss/katalog/clovek.json, height_m). Člověk jako reference má proto index 1,00 a stupeň 12. Katalogové length_m člověka 0,5 m je jiná veličina a nepoužívá se.
- Křivka je stejná jako v přepočtu podle kotev výše: jemná část 8 až 18 se sklonem 11,56 stupně na zdvojnásobení indexu, nad 18 jeden stupeň na zdvojnásobení, pod 8 jeden stupeň na násobek 1,5, ořez dole na 1. Nepřekalibrovávala se, protože člověk zůstává na indexu 1,00, takže běžné maximum 16 a extrém 18 platí dál. Váhy složek po 1/3.

Délky těla [odhad, pokud není uveden zdroj]: hlemýžď 0,08 m (natažené tělo hlemýždě zahradního), mořská hvězda 0,15 m (průměr přes ramena), lenochod 0,60 m, želva suchozemská 0,25 m (délka krunýře), slon 4,0 m (délka těla bez chobotu), hroch 3,5 m, kráva 2,4 m, prase 1,5 m, starší člověk 1,75 m (jako průměrný člověk), ovce 1,3 m, kachna 0,55 m, medvěd hnědý 2,0 m, člověk 1,75 m (katalog), zajíc 0,60 m (katalog zajic_polni.json: rozsah 0,5 až 0,7 m), havran 0,63 m, vlk 1,3 m (katalog vlk_obecny.json: rozsah 1,0 až 1,6 m), pes 1,0 m (střední pes; složky jsou převzaté od vlka), kočka 0,46 m, veverka 0,22 m (veverka obecná bez ocasu). Nejsou to měřené hodnoty, jen typické řády.

| tvor | délka těla m | složky: reakce ms (absolutně); zrychlení délek těla/s2; změna směru s krát m | index relativně | stupeň absolutně (současná varianta) | stupeň relativně | kotva | rozdíl absolutně | rozdíl relativně |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| hlemýžď | 0,08 | 2000; 0,12; 2,40 | 0,167 | 1 | 4 | 1 až 4 | 0 | 0 |
| mořská hvězda | 0,15 | 1500; 0,03; 6,00 | 0,087 | 1 | 3 | 1 až 4 | 0 | 0 |
| lenochod | 0,60 | 600; 0,50; 3,00 | 0,367 | 4 | 6 | 1 až 4 | 0 | +2 |
| želva suchozemská | 0,25 | 500; 1,20; 1,50 | 0,658 | 4 | 8 | 1 až 4 | 0 | +4 |
| slon | 4,0 | 350; 0,38; 10,00 | 0,267 | 7 | 5 | spíš 5 | +2 | 0 |
| hroch | 3,5 | 350; 0,43; 8,75 | 0,292 | 7 | 6 | 5 až 6 | +1 | 0 |
| kráva | 2,4 | 300; 0,83; 4,80 | 0,469 | 7 | 7 | 5 až 6 | +1 | +1 |
| prase | 1,5 | 280; 1,67; 2,25 | 0,778 | 8 | 8 | 5 až 6 | +2 | +2 |
| starší člověk | 1,75 | 280; 1,26; 1,93 | 0,746 | 8 | 8 | 8 až 10 | 0 | 0 |
| ovce | 1,3 | 250; 2,69; 1,30 | 1,138 | 11 | 14 | 8 až 10 | +1 | +4 |
| kachna na souši | 0,55 | 280; 3,64; 0,66 | 1,519 | 8 | 18 | 8 až 10 | 0 | +8 |
| medvěd hnědý | 2,0 | 220; 2,00; 1,80 | 0,965 | 13 | 11 | 9 až 10 | +3 | +1 |
| člověk průměrný | 1,75 | 218; 1,71; 1,40 | 1,000 | 12 | 12 | 12 | 0 | 0 |
| zajíc polní | 0,60 | 150; 11,67; 0,15 | 4,519 | 19 | 20 | návrh 15 až 17, ne kotva Jana | +2 | +3 |
| havran polní | 0,63 | 260; 6,83; 0,19 | 2,913 | 18 | 19 | bez kotvy |  |  |
| vlk obecný | 1,3 | 160; 4,62; 0,52 | 2,146 | 18 | 19 | návrh 15 až 17, ne kotva Jana | +1 | +2 |
| pes | 1,0 | 160; 6,00; 0,40 | 2,556 | 18 | 19 | návrh 15 až 17, ne kotva Jana | +1 | +2 |
| kočka | 0,46 | 120; 17,39; 0,09 | 6,546 | 19 | 20 | 17 až 18 (Jan 11:20; dříve nad 18) | +1 | +2 |
| veverka | 0,22 | 120; 31,82; 0,03 | 11,267 | 19 | 21 | nad 18 | 0 | 0 |

Rozdíl je stupeň po zaokrouhlení minus nejbližší kraj kotvy, 0 znamená uvnitř kotvy. U zajíce, vlka a psa je rozdíl proti návrhu 15 až 17, ne proti kotvě Jana. Součet absolutních odchylek od kotev a návrhů (bez havrana), s doplněnou kotvou kočky 17 až 18 (Jan 11:20): absolutní varianta 15, relativní varianta 31. Bez této kotvy by to bylo 14 a 29.

Zhodnocení [NÁVRH]:
- Zlepšilo se: velká těžká zvířata klesla. Slon 7 na 5 (kotva spíš 5), hroch 7 na 6 (kotva 5 až 6), medvěd 13 na 11 (kotva 9 až 10, stále o 1 nad). Kráva zůstala 7, prase 8, ta se nezlepšila. Člověk zůstal 12, starší člověk 8, veverka je dál nad 18.
- Zhoršilo se: normalizace odměňuje malé tělo bez ohledu na to, zda je tvor hbitý. Malí pomalí tvorové vyletěli nahoru: želva 4 na 8 (kotva 1 až 4), lenochod 4 na 6, kachna na souši 8 na 18 (kotva 8 až 10, odchylka +8), ovce 11 na 14. Hlemýžď a mořská hvězda stouply na 4 a 3, ještě v kotvě 1 až 4.
- Malá rychlá zvířata stoupla podle očekávání: veverka 19 na 21, havran 18 na 19, kočka 19 na 20. Proti doplněné kotvě kočky 17 až 18 (Jan 11:20) je absolutní varianta o 1 nad (19) a relativní o 2 nad (20), takže relativní varianta kočku zhoršila. Zajíc stoupl 19 na 20, tedy dál od návrhu 15 až 17. Vlk a pes stoupli na 19.
- Závěr: relativní varianta opravuje velké tvory, ale rozbíjí malé pomalé, a celkově sedí na kotvy hůř než absolutní (součet odchylek 31 proti 15, s kotvou kočky 17 až 18). Kotvy tedy neodpovídají čistě obratnosti vůči délce těla.
- Kombinace [NÁVRH]: index složky = absolutní index krát (relativní index / absolutní index) umocněno na w, tedy geometrický mix s váhou w relativní složky, zvlášť pro zrychlení a změnu směru. Pro w od 0 do 1 po 0,05 s kotvou kočky 17 až 18 nevychází žádná kombinace lépe než absolutní varianta (15). Nejblíž je w = 0,30 se součtem 15, kočka tam zůstává 19: slon 6, hroch 6, medvěd 12, kachna 10, ovce 12, lenochod 5, želva 5, zajíc 19, vlk a pes 18, veverka 20. Kombinace tedy velké tvory zlepší jen částečně a malé pomalé mírně zhorší, výrazně lepší shodu nedává. Pokud má zajíc zůstat na 15 až 17, samotná normalizace délkou to nevyřeší.
- Nejistoty: délky těla jsou odhady, složky tvorů jsou odhady z předchozí tabulky, pes má složky vlka. Volba délky člověka (výška 1,75 m) ovlivňuje všechny relativní indexy stejně přes referenci, ale poměr výšky člověka a délky těla čtyřnožce není jednoznačný.

Varianta C: absolutní složky krát koeficient typu (NÁVRH)

Podle Jana (2026-12-17 11:20 a 11:21): koeficient obratnosti podle skupiny organismu. Index varianty C = absolutní index obratnosti krát koeficient typu krát volitelný opravný koeficient tvora ko (0,5 až 1,5, základ 1,0, obdoba opravného koeficientu síly). Převod na stupeň je stejnou křivkou jako v přepočtu podle kotev. Koeficienty jsou kalibrované na kotvy včetně kočky 17 až 18 (Jan 11:20) a drží směr Jana (11:21): kočkovití vyšší než psovití, psovití vyšší než dobytek.

Které skupiny už existují:

| skupina nebo typ | kde je definovaná | hodnoty | poznámka |
| --- | --- | --- | --- |
| typy těla a pohybu SIL-N3 | koncept sekce 3.6, tabulka typů pod SIL-N3 | sprinter zajícovec, vytrvalý běžec psovitý, primát nebo dvounožec, letec | každý typ má zatím jeden vzorový druh; použito jako základ varianty C |
| typy pohybu OBR-N2 | koncept sekce 3.7, řádek OBR-N2 | skokan zajícovec, běžec psovitý, dvounožec, letec | stejné typy jako SIL-N3, jen jinak pojmenované |
| OrganismTags (dříve AnimalGroups) | organismus/M01_identita/M01_identita.md ř. 15; organismus/Spolecne.md ř. 20 a 21; startovní katalog otevřený OPEN.51, organismus/KONCEPT_ORGANISMU.md ř. 778 | návrh startu: prace, dravec, humanoid, lovna_zver, hrozba, samotar; v katalogu ECSS navíc makrosmatik | štítky podle role a chování, ne podle stavby těla; biologická taxonomie se podle RULE.M01.NoTaxonomy neukládá (M01 ř. 45) |
| MovementGroup | organismus/M05_pohyb/M05_pohyb.md ř. 18 a 57 | zver (laň, zajíc, vlk), humanoid (člověk, skřet) | štítek bez herní váhy, jen dvě hodnoty |
| SizeClass | organismus/M02_telo_atributy/M02_telo_atributy.md ř. 33 | A0 až E podle rozměrů | třída velikosti, ne typ stavby |
| skupiny objektů anatomie | koncept sekce 3.3; ecss/model/model.json, anatomy.object_groups | hlava, trup, koncetina, ocas, kridlo, ploutev, chapadlo | části těla, ne skupiny organismů |

Kočkovití, dobytek ani pomalí tvorové jako skupina nebo typ nikde nejsou. Psovití jsou jen jako typ "vytrvalý běžec psovitý" v SIL-N3 a OBR-N2. Proto jsou chybějící typy níže navrženy jako nové typy společné pro sílu i obratnost [NÁVRH]. Úroveň: typ stavby těla a pohybu, ne taxonomická čeleď, protože Organismus taxonomii neukládá a jeden typ má spojovat tvory s podobným pohybem (prase patří k dobytku, i když není skot).

Typy a koeficienty [NÁVRH]:

| typ | původ | tvorové z kotev | koeficient obratnosti | síla N/kg svalu | výkon W/kg svalu | zdůvodnění |
| --- | --- | --- | --- | --- | --- | --- |
| sprinter zajícovec | SIL-N3 | zajíc polní | 0,58 | 8 765 | 222 | z SIL-N3; absolutně vychází 19, návrh 15 až 17 vyžaduje snížení |
| vytrvalý běžec psovitý | SIL-N3 | vlk obecný, pes | 0,70 | 3 893 | 104 | z SIL-N3; absolutně 18, návrh 15 až 17; nižší než kočkovití podle Jana |
| primát nebo dvounožec | SIL-N3 | člověk, starší člověk | 1,00 | 3 143 | 164 | reference, člověk zůstává 12 |
| letec | SIL-N3 | havran polní, kachna na souši | 1,00 | 2 329 | 350 | z SIL-N3; kachna na souši absolutně 8 sedí, havran bez kotvy |
| kočkovití, přepadový skokan | nový [NÁVRH] | kočka | 0,74 | asi 3 900 [odhad] | asi 150 [odhad] | vyšší než psovití (0,70) podle Jana; kotva kočky 17 až 18 při absolutních 19. Síla: bez dat, odhad mezi psovitými a člověkem, blízko psovitých |
| kopytníci a dobytek | nový [NÁVRH] | kráva, prase, ovce | 0,58 | asi 3 000 [odhad] | asi 100 [odhad] | nízký podle Jana; kráva a prase sedí na 5 až 6, ovce vychází 7 místo 8 až 10. Síla: bez dat, odhad pod psovitými, vytrvalostní svalstvo |
| velcí tlustokožci | nový [NÁVRH] | slon, hroch | 0,52 | asi 2 500 [odhad] | asi 80 [odhad] | těžké tělo, kotvy spíš 5 a 5 až 6; odděleno od dobytka, protože stavba těla je jiná. Síla na kg svalu odhadnuta níž kvůli pomalým vláknům velkých zvířat, celková síla je dána hmotností |
| medvědovití, ploskochodci | nový [NÁVRH] | medvěd hnědý | 0,82 | asi 3 500 [odhad] | asi 110 [odhad] | absolutně 13, kotva 9 až 10. Síla: bez dat, odhad mezi člověkem a psovitými |
| pomalí tvorové (lenochod, želva) | nový [NÁVRH] | lenochod, želva suchozemská | 1,00 | neurčeno | neurčeno | absolutně 4, kotva 1 až 4, změna není potřeba. Síla: pro obratnost nepodstatná, bez odhadu |
| pomalí bezobratlí | nový [NÁVRH] | hlemýžď, mořská hvězda | 1,00 | neurčeno | neurčeno | absolutně 1 (ořez), kotva 1 až 4 |
| šplhavec | nový [NÁVRH] | veverka | 1,00 | neurčeno | neurčeno | absolutně 19, kotva nad 18, změna není potřeba |

Odhadované konstanty síly nových typů jsou jen řádové [odhad], bez zdroje, a je potřeba je doložit (Willage-source), než se použijí. Poměry částí těla nových typů nejsou navržené.

Výsledky všech tří variant:

| tvor | typ | koeficient typu | stupeň absolutně | stupeň relativně (délka těla) | stupeň varianty C | stupeň C s ko tvora | kotva | rozdíl absolutně | rozdíl relativně | rozdíl C |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| hlemýžď | pomalí bezobratlí | 1,00 | 1 | 4 | 1 | 1 | 1 až 4 | 0 | 0 | 0 |
| mořská hvězda | pomalí bezobratlí | 1,00 | 1 | 3 | 1 | 1 | 1 až 4 | 0 | 0 | 0 |
| lenochod | pomalí tvorové | 1,00 | 4 | 6 | 4 | 4 | 1 až 4 | 0 | +2 | 0 |
| želva suchozemská | pomalí tvorové | 1,00 | 4 | 8 | 4 | 4 | 1 až 4 | 0 | +4 | 0 |
| slon | velcí tlustokožci | 0,52 | 7 | 5 | 5 | 5 | spíš 5 | +2 | 0 | 0 |
| hroch | velcí tlustokožci | 0,52 | 7 | 6 | 5 | 5 | 5 až 6 | +1 | 0 | 0 |
| kráva | kopytníci a dobytek | 0,58 | 7 | 7 | 6 | 6 | 5 až 6 | +1 | +1 | 0 |
| prase | kopytníci a dobytek | 0,58 | 8 | 8 | 6 | 6 | 5 až 6 | +2 | +2 | 0 |
| starší člověk | primát nebo dvounožec | 1,00 | 8 | 8 | 8 | 8 | 8 až 10 | 0 | 0 | 0 |
| ovce | kopytníci a dobytek | 0,58 | 11 | 14 | 7 | 8 (ko 1,25) | 8 až 10 | +1 | +4 | -1 |
| kachna na souši | letec | 1,00 | 8 | 18 | 8 | 8 | 8 až 10 | 0 | +8 | 0 |
| medvěd hnědý | medvědovití, ploskochodci | 0,82 | 13 | 11 | 10 | 10 | 9 až 10 | +3 | +1 | 0 |
| člověk průměrný | primát nebo dvounožec | 1,00 | 12 | 12 | 12 | 12 | 12 | 0 | 0 | 0 |
| zajíc polní | sprinter zajícovec | 0,58 | 19 | 20 | 16 | 16 | návrh 15 až 17, ne kotva Jana | +2 | +3 | 0 |
| havran polní | letec | 1,00 | 18 | 19 | 18 | 18 | bez kotvy |  |  |  |
| vlk obecný | vytrvalý běžec psovitý | 0,70 | 18 | 19 | 15 | 15 | návrh 15 až 17, ne kotva Jana | +1 | +2 | 0 |
| pes | vytrvalý běžec psovitý | 0,70 | 18 | 19 | 15 | 15 | návrh 15 až 17, ne kotva Jana | +1 | +2 | 0 |
| kočka | kočkovití, přepadový skokan | 0,74 | 19 | 20 | 18 | 18 | 17 až 18 (Jan 11:20) | +1 | +2 | 0 |
| veverka | šplhavec | 1,00 | 19 | 21 | 19 | 19 | nad 18 | 0 | 0 | 0 |

Součet absolutních odchylek od kotev a návrhů (bez havrana): absolutní varianta 15, relativní varianta 31, varianta C bez ko tvora 1, varianta C s ko ovce 1,25 je 0. Rozdíl u ovce je jediná odchylka varianty C.

Porovnání a doporučení [NÁVRH]:
- Absolutní varianta: součet odchylek 15. Sedí u pomalých tvorů, staršího člověka, kachny a veverky. Velká zvířata vycházejí výš než kotvy (slon +2, medvěd +3), zajíc, vlk a pes jsou nad návrhem 15 až 17, kočka 19 je o 1 nad kotvou 17 až 18.
- Relativní varianta vůči délce těla: součet odchylek 31. Opraví slona, hrocha a medvěda, ale zvedne malé pomalé tvory (želva 8, kachna 18, ovce 14) a posune zajíce, kočku a veverku ještě výš.
- Varianta C: součet odchylek 1. Koeficient typu opraví právě to, co kotvy hodnotí jinak než absolutní složky, a nemění malé pomalé tvory. Pořadí podle Jana platí: kočkovití 0,74, psovití 0,70, dobytek 0,58. Člověk zůstává 12. Nevýhoda: koeficienty jsou kalibrované na tytéž kotvy, na kterých se hodnotí, a většina typů má jen jednoho nebo dva tvory, takže shoda je zčásti daná konstrukcí. Je potřeba ověřit na dalších druzích stejného typu.
- Ovce: v rámci dobytka ji jeden společný koeficient nedostane do 8 až 10, aniž by kráva nebo prase vypadly z 5 až 6. Řešení je opravný koeficient tvora ko 1,25 pro ovci (v rozsahu 0,5 až 1,5), pak ovce vychází 8. Druhá možnost je nechat ovci na 7.
- Doporučení [NÁVRH]: varianta C, tedy absolutní složky krát koeficient typu ze společné sady typů SIL-N3, doplněné o opravný koeficient tvora jen tam, kde se druh od typu liší (ovce). Relativní složky vůči délce těla nedoporučuji jako základ. Rozhodnutí patří Janovi.
- Nejistoty: složky tvorů jsou odhady, pes má složky vlka, koeficienty typů jsou kalibrace na odhady kotev, konstanty síly nových typů jsou řádové odhady bez zdroje.

Skupiny organismů a typ svalstva (NÁVRH; hrubé členění [R, Jan 2026-12-17 11:26])

Otázka Jana (11:23): navazuje typ svalstva na skupiny organismů? V konceptu nenavazuje: SIL-N3 (sekce 3.6) a OBR-N2 (sekce 3.7) mají jen typy těla a pohybu s příklady druhů, taxonomické ani skupinové pole nemají.

Ověření v Organismu a v katalogu ECSS (2026-12-17):

| co | kde | zjištění |
| --- | --- | --- |
| biologická taxonomie | organismus/M01_identita/M01_identita.md ř. 45, RULE.M01.NoTaxonomy; organismus/TODODodo.md ř. 46 | rozhodnuto neukládat říši, kmen, třídu, čeleď ani rod; stačí druh a OrganismTags |
| OrganismTags (dříve AnimalGroups) | cs/Willage.Organism/Identity/SpeciesIdentity.cs ř. 16 a 17; organismus/Spolecne.md ř. 20 a 21 | seznam herních štítků druhu; katalog štítků zatím není (OPEN.51, organismus/KONCEPT_ORGANISMU.md ř. 778). Štítky v katalogu ECSS: humanoid, lovna_zver, dravec, hrozba, samotar, makrosmatik. Jsou to role a chování, ne taxonomie |
| MovementGroup | cs/Willage.Organism/Movement/SpeciesMovement.cs ř. 9; organismus/M05_pohyb/M05_pohyb.md ř. 57 | skupina pohybu, štítek bez herní váhy; hodnoty zver a humanoid |
| group v katalogu ECSS | ecss/katalog/vlk_obecny.json ř. 433 a dál | skupina objektu anatomie (hlava, trup, koncetina), ne skupina organismu |
| group_id v model.json | ecss/model/model.json ř. 1785 a dál | skupina metrik (například body), ne skupina organismu |

Závěr ověření: žádné pole pro třídu, řád, čeleď, clade ani stavbu těla (body plan) v Organismu, jeho kódu, modelu ECSS ani katalogu ECSS není. Nejbližší jsou štítky OrganismTags a MovementGroup, ale nejsou hierarchické a nenesou typ svalstva.

T-SKUPINA-ORG: hrubé skupiny organismů [R, Jan 2026-12-17 11:26 pro samotné členění; obsah tabulky NÁVRH]

Rozhodnutí Jana [R, Jan 2026-12-17 11:26]: "Celou taxonomii ne, ale to nejhrubší členění by stačilo: ptáci, hlodavci, kočkovití, psovití atd." Druh nese jednu hrubou skupinu organismu, plná taxonomie se neukládá.

Tabulka má jednu plochou úroveň, bez nadřazené skupiny. Doplnění [N, Jan 2026-12-17 11:29, potvrzeno [R, Jan 2026-12-17 18:00, UK-34]: skupiny budou dvouúrovňové, druhá úroveň zahrnuje aspoň létavý a nelétavý. První úroveň zůstává hrubá skupina organismu, druhá úroveň je způsob pohybu (viz blok Dvě úrovně skupin níže). Tabulka níže je první úroveň (UK-34).

Základní koeficienty ze skupiny [N, Jan 2026-12-17 11:27, NÁVRH]: hrubá skupina má de facto určovat základní koeficienty, protože skladba těla je ve skupině podobná. Skupina nese základní konstanty síly (SIL-N3: síla N/kg a výkon W/kg svalu), koeficient obratnosti a poměry rozdělení do částí těla. Druh má jen opravný koeficient 0,5 až 1,5 (k u síly, ko u obratnosti) a velikost dělá hmotnost. Typy SIL-N3/OBR-N2 zůstávají jako výchozí hodnoty skupin, ne samostatná volba druhu.

Výhrada [N, Jan 2026-12-17 11:27, NÁVRH]: rozmanité skupiny (ptáci: pštros proti vrabci, hlodavci: kapybara proti myši) potřebují možnost, aby druh přepsal výchozí typ, například nelétavý pták. Přepis se zapisuje u druhu s důvodem a je výjimka, ne pravidlo.

| skupina organismu | výchozí typ SIL-N3/OBR-N2 | síla N/kg svalu | výkon W/kg svalu | poměry částí těla | koeficient obratnosti skupiny | vede_k | zdroj koeficientu | stav |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| ptáci | letec | 2 329 | 350 | nohy 40,8 %, křídla 59,2 % (SIL-N3, odhad) | 1,00 | typ síly a obratnosti, koeficient obratnosti | varianta C; kachna na souši používá stejnou skupinu | NÁVRH |
| hlodavci | šplhavec (nový typ) | neurčeno | neurčeno | neurčeno | 1,00 | typ síly a obratnosti, koeficient obratnosti | varianta C, veverka byla vedena jako šplhavec; veverka patří do hlodavců | NÁVRH |
| zajícovci | sprinter zajícovec | 8 765 | 222 | zadní 35,1 %, přední 20,0 %, trup 44,9 % (SIL-N3) | 0,58 | typ síly a obratnosti, koeficient obratnosti | varianta C | NÁVRH |
| kočkovití | kočkovití, přepadový skokan (nový typ) | asi 3 900 [odhad] | asi 150 [odhad] | neurčeno | 0,74 | typ síly a obratnosti, koeficient obratnosti | varianta C | NÁVRH |
| psovití | vytrvalý běžec psovitý | 3 893 | 104 | zadní 32,5 %, přední 32,6 %, trup 35,0 % (SIL-N3) | 0,70 | typ síly a obratnosti, koeficient obratnosti | varianta C | NÁVRH |
| medvědovití | medvědovití, ploskochodci (nový typ) | asi 3 500 [odhad] | asi 110 [odhad] | neurčeno | 0,82 | typ síly a obratnosti, koeficient obratnosti | varianta C | NÁVRH |
| kopytníci a dobytek | kopytníci a dobytek (nový typ) | asi 3 000 [odhad] | asi 100 [odhad] | neurčeno | 0,58 | typ síly a obratnosti, koeficient obratnosti | varianta C; ovce má opravný koeficient tvora 1,25 | NÁVRH |
| tlustokožci | velcí tlustokožci (nový typ) | asi 2 500 [odhad] | asi 80 [odhad] | neurčeno | 0,52 | typ síly a obratnosti, koeficient obratnosti | varianta C | NÁVRH |
| primáti a lidé | primát nebo dvounožec | 3 143 | 164 | zadní 55 %, přední 19 %, hlava a trup 26 % (SIL-N3, odhad) | 1,00 | typ síly a obratnosti, koeficient obratnosti | varianta C, reference člověk | NÁVRH |
| lenochodi | pomalí tvorové (nový typ) | neurčeno | neurčeno | neurčeno | 1,00 | typ síly a obratnosti, koeficient obratnosti | varianta C | NÁVRH |
| želvy | pomalí tvorové (nový typ) | neurčeno | neurčeno | neurčeno | 1,00 | typ síly a obratnosti, koeficient obratnosti | varianta C | NÁVRH |
| plazi (kromě želv) | neurčeno | neurčeno | neurčeno | neurčeno | 1,00 [odhad] | koeficient obratnosti; typ zatím neurčen | bez kotvy; odhad mezi pomalými tvory a běžnými běžci, ověřit | NÁVRH |
| obojživelníci | neurčeno | neurčeno | neurčeno | neurčeno | 1,00 [odhad] | koeficient obratnosti; typ zatím neurčen | bez kotvy; bez podkladu, ponecháno 1,00 | NÁVRH |
| ryby | neurčeno | neurčeno | neurčeno | neurčeno | 1,00 [odhad] | koeficient obratnosti; typ zatím neurčen | bez kotvy; bez podkladu, ponecháno 1,00 | NÁVRH |
| hmyz | neurčeno | neurčeno | neurčeno | neurčeno | 1,00 [odhad] | koeficient obratnosti; typ zatím neurčen | bez kotvy; bez podkladu, ponecháno 1,00 | NÁVRH |
| pomalí bezobratlí | pomalí bezobratlí (nový typ) | neurčeno | neurčeno | neurčeno | 1,00 | typ síly a obratnosti, koeficient obratnosti | varianta C; hlemýžď, mořská hvězda | NÁVRH |

Poznámky:
- Koeficienty převzaté z varianty C jsou kalibrované na kotvy. Odhad 1,00 u skupin bez kotvy znamená, že skupina zatím nic nemění.
- Lenochodi jsou uvedeni zvlášť, protože nepatří do žádné z Janových ukázkových skupin a mají vlastní kotvu.
- Způsob uložení hrubé skupiny rozhodnut [R, Jan 2026-12-17 18:00, UK-33]: vyhrazený štítek. Původní znění (OT-14): nové pole druhu, nebo vyhrazený štítek v OrganismTags. NÁVRH Willage-managera: vyhrazený štítek s předponou, například skupina_ptaci, skupina_hlodavci, v uzavřeném katalogu štítků (OT-11). Důvod: nepřidává nové pole do SpeciesIdentity a navazuje na stávající štítky. Nevýhoda: druh musí mít právě jeden takový štítek, což musí hlídat validace.
- Typ svalstva navazuje na skupinu přes výchozí typ SIL-N3 [N, Jan 2026-12-17 11:27, NÁVRH]: skupina určí typ, typ nese konstanty svalstva (N/kg, W/kg) a poměry částí těla. Hodnoty síly a poměrů v tabulce jsou převzaté z tabulky typů SIL-N3 (sekce 3.6) nebo z odhadů nových typů u varianty C; "neurčeno" znamená, že odhad zatím není.
- Kandidát na změnu Organismu: K-10 v sekci 9.

Dvě úrovně skupin a varianty skládání [N, Jan 2026-12-17 11:29, NÁVRH]

Podnět Jana [N, Jan 2026-12-17 11:29, NÁVRH]: "Ok, tak to dáme dvouúrovňové. Přidáme létaví, nelétaví. Buď to bude dvouúrovňové, nebo se vybere více možností a koeficienty se namíchají, zprůměrují, nebo některé přepíší." Druhá úroveň zahrnuje aspoň létavý a nelétavý.

Tři varianty skládání (vše NÁVRH):

| varianta | postup | výhody | nevýhody |
| --- | --- | --- | --- |
| A) dvě úrovně | druh má hrubou skupinu a podskupinu podle způsobu pohybu; podskupina přepíše jen sloupce, kterých se týká, zbytek se dědí z hrubé skupiny | původ hodnoty je čitelný: u každého sloupce je vidět, zda přišel ze skupiny, nebo z podskupiny; validace jednoduchá, právě jedna skupina a nejvýš jedna podskupina, povolené dvojice v tabulce; počet kombinací je počet skupin krát počet podskupin, ale ukládá se jen počet řádků obou tabulek | dvě tabulky a pravidlo dědění; podskupina musí mít určené, které sloupce přepisuje |
| B) více skupin, průměr | druh vybere více skupin a koeficienty se zprůměrují, případně váženým průměrem | plynulé mezistupně; žádné pravidlo přepisu | původ hodnoty se ztrácí, výsledek není hodnota žádné skupiny; váhy průměru jsou další parametr; validace musí hlídat povolené kombinace a váhy; počet kombinací roste se všemi podmnožinami skupin |
| C) více skupin, přepis podle priority | druh vybere více skupin a platí pravidlo přepisu podle pořadí priority | lze vyjádřit výjimky | pořadí priority je další pravidlo, které musí být jednoznačné; při shodné prioritě není jasné, co platí; původ hodnoty závisí na pořadí; validace složitější než u A; počet kombinací jako u B |

Doporučení [NÁVRH, Willage-manager]: varianta A. Je nejčitelnější, nejsnáz validovatelná a odpovídá Janově větě o dvou úrovních. Výhrada z 11:27 (druh smí přepsat výchozí typ) se v A řeší podskupinou, ne ručním přepisem typu. Rozhodnuto [R, Jan 2026-12-17 18:00, UK-34]: varianta A s výjimkou pro hybridy.

T-POHYB-ORG: podskupiny podle způsobu pohybu [NÁVRH]

Podskupiny platí napříč hrubými skupinami, pokud je dvojice povolená. Důvod: létavý pták i netopýr mají podobný způsob pohybu, takže jedna podskupina létavý stačí pro oba a nevzniká kopie pro každou skupinu. Nepovolené dvojice (například ryby a létavý) vyloučí sloupec platí pro skupiny. Podskupina je násobič koeficientu obratnosti skupiny, ne absolutní hodnota, aby si skupina zachovala svůj základ. Kde je "beze změny", sloupec se dědí ze skupiny.

| podskupina pohybu | násobič koeficientu obratnosti | konstanty síly SIL-N3 | poměry částí těla | platí pro skupiny | vede_k | stav |
| --- | --- | --- | --- | --- | --- | --- |
| létavý | 1,00 (na zemi beze změny) | beze změny | beze změny | ptáci, hmyz, létaví savci (netopýr, pokud bude mít skupinu); pro hybridy i kopytníci a dobytek (Pegas) | koeficient obratnosti na zemi; zapíná samostatnou manévrovatelnost ve vzduchu (sekce 3.8, UK-16) | NÁVRH |
| nelétavý běžec | 0,90 [odhad] | beze změny | křídla menší podíl, nohy větší [odhad, bez čísel] | ptáci | koeficient obratnosti, poměry částí těla | NÁVRH |
| plavec | 0,90 [odhad] | beze změny | beze změny | ryby, ptáci, savci žijící ve vodě | koeficient obratnosti | NÁVRH |
| hrabavý nebo podzemní | 0,80 [odhad] | beze změny | přední končetiny větší podíl [odhad, bez čísel] | hlodavci, hmyz | koeficient obratnosti, poměry částí těla | NÁVRH |
| šplhavý | 1,00 [odhad] | beze změny | beze změny | hlodavci, primáti a lidé, kočkovití | koeficient obratnosti | NÁVRH |
| pomalý | 0,70 [odhad] | beze změny | beze změny | pomalí bezobratlí, želvy, lenochodi | koeficient obratnosti; obratnost aspoň 1 | NÁVRH |
| přisedlý | neuplatní se | beze změny | beze změny | korál, houba, přisedlý mlž a jiní přisedlí tvorové | obratnost pevně 0, manévrovatelnost 0 | NÁVRH |

Násobiče kromě létavého jsou odhady bez kotev.

Rozdělení podskupiny [R, Jan 2026-12-17 11:41]: podskupina "přisedlý nebo pomalý" je rozdělena na "pomalý" a "přisedlý". Pomalý tvor (želva, lenochod, hlemýžď) se pohybuje, takže jeho obratnost zůstává aspoň 1 a násobič 0,70 [odhad] platí. Přisedlý tvor (korál, houba, přisedlý mlž) je prakticky nehybný objekt a má obratnost pevně 0 [R, Jan 2026-12-17 11:40, UK-17], násobič se u něj neuplatní a manévrovatelnost je 0 (nelétá).

Příklad na číslech [NÁVRH, pracovní odhady]:

Složky havrana jsou z dřívější tabulky (reakce 260 ms, zrychlení 4,3 m/s2, změna směru 0,30 s). Pštros a netopýr v kotvách nejsou, složky jsou [odhad]: pštros reakce 250 ms, zrychlení 5,0 m/s2, změna směru 0,80 s (velký běžec, rychlý v přímém běhu, otáčení velkého těla pomalejší); netopýr reakce 200 ms, zrychlení 4,0 m/s2, změna směru 0,25 s (obratný letec, podobně jako havran). Netopýr nemá v T-SKUPINA-ORG skupinu, proto je pro něj použit základ 1,00 jako u ptáků. Skupina ptáci má koeficient 1,00.

| tvor | skupina a podskupina | index absolutně | A: koeficient, stupeň | B: koeficient, stupeň | C: koeficient, stupeň |
| --- | --- | --- | --- | --- | --- |
| pštros | ptáci + nelétavý běžec | 1,133 | 0,90; 12 | 0,95; 13 | 0,90; 12 |
| havran | ptáci + létavý | 1,474 | 1,00; 18 | 1,00; 18 | 1,00; 18 |
| netopýr | základ 1,00 + létavý | 1,669 | 1,00; 18 | 1,00; 18 | 1,00; 18 |
| Pegas (hybrid kůň a pták) | A: kopytníci a dobytek + létavý; B a C: kopytníci a dobytek + ptáci | 1,011 [odhad] | 0,58; 7 | 0,79; 8 | ptáci přepíší: 1,00; 12; kopytníci přepíší: 0,58; 7 |

Postup: A koeficient skupiny krát násobič podskupiny; B prostý průměr koeficientu skupiny a násobiče podskupiny (u Pegase průměr koeficientů kopytníků a dobytka 0,58 a ptáků 1,00); C podskupina pohybu má vyšší prioritu a přepíše koeficient skupiny (u Pegase přepis mezi dvěma hrubými skupinami, výsledek závisí na pořadí). Výsledný index = index absolutně krát koeficient, stupeň stejnou křivkou jako v přepočtu podle kotev. Výsledný index = index absolutně krát koeficient, stupeň stejnou křivkou jako v přepočtu podle kotev.

Co příklad ukazuje: u létavých tvorů dávají všechny tři varianty totéž, protože létavý má násobič 1,00. Rozdíl je jen u pštrosa: A a C dají 0,90 a stupeň 12, průměr B dá 0,95 a stupeň 13. B tedy nelétavost uplatní jen zpola. Bez kotvy pro pštrosa nelze říct, který stupeň je správný. Příklad rozlišuje varianty jen málo, rozhoduje čitelnost a validace, proto doporučení A.

Pegas, smyšlený hybrid [N, Jan 2026-12-17 11:30, NÁVRH]: Pegas je kůň a pták v jednom. Složky obratnosti Pegas nemá doložené, proto [odhad]: reakce 250 ms, zrychlení 4,0 m/s2, změna směru 0,90 s (tělo koně, vzlet a obrat ve vzduchu pomalejší než u ptáka). Index absolutně 1,011, bez koeficientu stupeň 12. Kůň patří do skupiny kopytníci a dobytek s koeficientem 0,58, ptáci mají 1,00.

- A: kopytníci a dobytek + létavý dává 0,58 krát 1,00 = 0,58, stupeň 7. Podskupina létavý musí platit i pro kopytníky, proto je doplněná do sloupce platí pro skupiny. Výsledek je ale stejný jako u nelétavého koně: létavý má násobič 1,00, takže ptačí část hybrida se do koeficientu obratnosti nijak nepromítne. A tedy hybrida vyjádří jen jako koně s křídly.
- B: průměr kopytníků a dobytka 0,58 a ptáků 1,00 je 0,79, stupeň 8. Hybrid leží mezi koněm a ptákem, což odpovídá představě míšení.
- C: kopytníci a ptáci s pořadím přepisu. Pokud přepíší ptáci, vyjde 1,00 a stupeň 12; pokud přepíší kopytníci, vyjde 0,58 a stupeň 7. Výsledek je jeden z rodičů, ne hybrid, a závisí na pořadí.

Pegas a manévrovatelnost [R, Jan 2026-12-17 11:34, doplnění NÁVRH]: na zemi zůstává Pegas jako kůň (obratnost skupiny kopytníci a dobytek), ve vzduchu má vlastní manévrovatelnost jako létavý tvor (sekce 3.8). Tím odpadá potřeba míchat koeficienty obratnosti kvůli letu.

Zhodnocení hybridů [NÁVRH]: pro fiktivní hybridy je nejlepší B, protože jediná dá hodnotu mezi oběma skupinami bez dalšího pravidla. A hybrida bez úpravy nezvládne: potřebuje buď výjimku (druhá hrubá skupina u druhu), nebo novou hrubou skupinu pro hybridy. Druhá hrubá skupina pro každý hybrid by ale množila skupiny. C dá jednoho z rodičů podle pořadí, takže hybrida také nevystihne, pokud se pravidlo přepisu nerozšíří na míchání.

Upravené doporučení [NÁVRH, Willage-manager]: varianta A jako základ pro běžné druhy, protože je nejčitelnější a nejsnáz validovatelná. Pro fiktivní hybridy doplnit výjimku: druh smí mít druhou hrubou skupinu a koeficient se pak spočítá průměrem obou skupin jako v B, s volitelnou váhou (výchozí 0,5 a 0,5). Výjimka se zapisuje u druhu s důvodem. Validace: druhá skupina je povolená jen u druhu označeného jako hybrid. Rozhodnuto [R, Jan 2026-12-17 18:00, UK-34]: varianta A s výjimkou pro hybridy.

### 3.8 Manévrovatelnost ve vzduchu [N]

Rozhodnutí Jana [R, Jan 2026-12-17 11:34]: "Ve vzduchu je to manévrovatelnost a je to samostatná hodnota u létavých. Například kouzlem ji mohou na čas získat všichni." Manévrovatelnost ve vzduchu je samostatná hodnota u létavých tvorů, oddělená od Obratnosti na zemi. Kouzlem nebo efektem ji může dočasně získat kdokoli. Zapsáno v registru jako UK-16.

Škála: 0 až 32. Stupeň 0 znamená, že tvor nelétá [R, Jan 2026-12-17 11:40, UK-17]. Létající tvorové mají 1 až 32, s rezervou nahoru (UK-13).

Z čeho se odvodí u létavých [NÁVRH]:
- zatížení křídla (tíha dělená plochou křídla, N/m2): nižší zatížení znamená užší zatáčku a lepší manévrovatelnost;
- úhlová rychlost natočení nebo změny směru v letu (stupně za s): vyšší znamená rychlejší obrat;
- poměr stran křídla (rozpětí na druhou děleno plochou): dlouhá úzká křídla jsou úsporná při plachtění, krátká široká obratnější; jen doplňkově;
- minimální poloměr zatáčky: přímo měří manévrovatelnost, ale závisí na rychlosti a velikosti;
- poměr vztlaku nebo tahu k hmotnosti: schopnost vznosu a stoupání, spíš výkon než manévrovatelnost.

Dostupnost: katalog ECSS ani model nemají zatížení křídla, plochu křídla ani rozpětí jako metriky. Objekt kridlo v ecss/model/model.json (ř. 1971) nese jen varianty pernate, blanite_netopyri, hmyzi a klouzave (ecss/DATOVY_MODEL_ECSS.md ř. 1084, rozpětí popisně). Všechny hodnoty níže jsou proto [odhad] nebo náhrada podobným tvorem.

Vzorec [NÁVRH]: index manévrovatelnosti = odmocnina z [(zatížení křídla havrana / zatížení křídla tvora) krát (úhlová rychlost tvora / úhlová rychlost havrana)]. Havran je reference, index 1,00. Stupeň = 14 + 5 krát log2(index), ořez 1 až 32 pro létající tvory, 0 jen pro nelétající. Sklon 5 stupňů na zdvojnásobení je NÁVRH bez kalibrace na lidský rozptyl, protože člověk nelétá. Havran jako střed dostává 14.

Kotvy [NÁVRH]: kolibřík, vlaštovka a netopýr vysoko (kolem 18 až 20); havran střed (14); velký plachtící dravec nízko až středně (kolem 11); labuť nízko (kolem 6); pštros nelétá, stupeň 0 [R, Jan 2026-12-17 11:40]; drak vysoko, jako fiktivní kotva bez čísla.

| tvor | zatížení křídla N/m2 | úhlová rychlost změny směru stupně/s | index | stupeň | kotva NÁVRH |
| --- | --- | --- | --- | --- | --- |
| kolibřík | 30 [odhad] | 700 [odhad] | 1,93 | 19 | vysoko |
| vlaštovka | 20 [odhad] | 450 [odhad] | 1,90 | 19 | vysoko |
| netopýr | 12 [odhad] | 400 [odhad] | 2,31 | 20 | vysoko |
| havran (reference) | 40 [odhad] | 250 [odhad] | 1,00 | 14 | střed |
| velký dravec plachtící | 55 [odhad] | 150 [odhad] | 0,66 | 11 | nízko až středně |
| labuť | 110 [odhad] | 80 [odhad] | 0,34 | 6 | nízko |
| pštros | nelétá | nelétá | | 0 | nelétá |

Příklady sedí na kotvy NÁVRH, ale vstupy jsou odhady, takže jde jen o ukázku tvaru výpočtu, ne o kalibraci.

Tvor bez schopnosti letu [R, Jan 2026-12-17 11:40, UK-17]: manévrovatelnost je 0, což znamená nelétá. Po skončení dočasného efektu se hodnota vrátí na 0. Při dočasném efektu (kouzlo) rozhodnuto [R, Jan 2026-12-17 18:00, UK-35]: platí a), b) jen když to efekt výslovně uvádí. Původní varianty (OT-16):
- a) pevná hodnota z efektu: kouzlo nese svůj stupeň manévrovatelnosti, stejný pro všechny zasažené;
- b) odvození z Obratnosti a hmotnosti s postihem: stupeň = Obratnost na zemi minus postih, upravený podle hmotnosti (těžší tvor nižší).
NÁVRH: a) pro kouzla, která dávají let sama o sobě, protože efekt je pak stejný a čitelný; b) jen pokud má efekt zachovat rozdíly mezi tvory. U létavého tvora efekt manévrovatelnost jen mění, nenahrazuje.

Napojení na skupiny [NÁVRH]: podskupina létavý v T-POHYB-ORG zapíná manévrovatelnost, násobič obratnosti na zemi u ní zůstává 1,00. Pegas na zemi zůstává jako kůň (obratnost skupiny kopytníci a dobytek) a ve vzduchu má vlastní manévrovatelnost.

Napojení na Organismus: M05 pohyb má let a manévrování jen jako otevřený bod. OPEN.60 "manevrovani letce a vodniho tvora" (organismus/KONCEPT_ORGANISMU.md ř. 788, odkaz organismus/M05_pohyb/M05_pohyb.md ř. 108) doporučuje variantu A, tedy manévrování mimo první verzi. ZADANI_KOD_M05.md ř. 81 a cs/Willage.Organism/README.md ř. 86 uvádějí Maneuvering, plavání, šplhání a skoky mimo první verzi. Žádné pole pro let ani manévrovatelnost v M05 není. V konceptu je let a plavání vedené jako budoucí cíl (sekce 7.1, DM-D9, OT-10). Manévrovatelnost je proto kandidát na změnu Organismu K-11 (sekce 9) a položka TD-37.

### 3.9 Odolnost: výpočet a stanovení hodnot [N]

Oddíl sbírá návrhy, jak se dostat k číslu Odolnosti (Jan, 2026-12-17 11:42: "Tak a teď jsme na odolnost, výpočet a stanovení hodnot."). Postup je obdobný jako u síly (3.6) a obratnosti (3.7). Vše je NÁVRH, rozhodnutí patří Janovi.

Co Odolnost v Organismu je a co ovlivňuje:

| co | kde | zjištění |
| --- | --- | --- |
| klíč | organismus/M02_telo_atributy/M02_telo_atributy.md ř. 16, KEY.atributy.toughness; cs/Willage.Organism/Attributes/AttributeId.cs ř. 10 a 11 | Odolnost, stupeň; klíč uvádí 1 až 40 |
| rozsah | organismus/M02_telo_atributy/M02_telo_atributy.md ř. 54; organismus/ROZHODNUTI.md ř. 179 | atributy druhu 1 až 32. ROZHODNUTI ř. 179 říká nejprve: "Minimum je 0 = téměř absence / pod rozlišovací hranicí; stupni 0 odpovídá bonus −10 (příklad: zvěř má inteligenci 1, sliz 0)", a dále na témže řádku upřesňuje: "stupeň 0 je povolen jen u inteligence; ostatní atributy mají minimum 1". M02 ř. 43 a 57 a kód mají minimum ostatních atributů 1. Znění si tedy odporuje a je potřeba ho vyjasnit (OT-17) |
| bonus | organismus/M02_telo_atributy/M02_telo_atributy.md ř. 63, RULE.M02.Bonus | 10 až 12 = 0, 13 až 14 = +1, 15 až 16 = +2, 17 až 18 = +3, níž záporné |
| výchozí hodnoty | organismus/M02_telo_atributy/M02_telo_atributy.md ř. 54 | laň 12, zajíc 6, vlk 10, člověk 11, skřet 8; testovací data, čekají na potvrzení |
| původ | organismus/ROZHODNUTI.md ř. 179 | Odolnost zvířat se neodvozuje z hmotnosti, je to přímo jejich atribut |
| vytrvalost | organismus/M02_telo_atributy/M02_telo_atributy.md ř. 36, 55 a 67, RULE.M02.Endurance; cs/Willage.Organism/Attributes/AttributesModule.cs ř. 75 | vytrvalost je Endurance druhu, je-li zadáno, jinak základní Odolnost jedince; laň 13, vlk 18, zajíc, člověk a skřet nezadáno |
| únava | organismus/M03_potreby_vyziva/M03_potreby_vyziva.md ř. 111 a 112; organismus/ROZHODNUTI.md ř. 212 | jeden stupeň únavy = tolik bodů, kolik je vytrvalost; naléhavost únavy = body únavy / (4 krát vytrvalost) |
| sprint | organismus/M03_potreby_vyziva/M03_potreby_vyziva.md ř. 114, RULE.M03.SprintStaminaMax | zásobník sprintu = SprintSecondsPerPoint krát (vytrvalost + bonus Obratnosti) |
| spánek | organismus/M03_potreby_vyziva/M03_potreby_vyziva.md ř. 115, RULE.M03.SleepRecovery; cs/Willage.Organism/Needs/PotrebyModule.cs ř. 344 | plný spánek = 8 h minus polovina bonusu Odolnosti |
| životy | organismus/M12_vitalita_zdravi/M12_vitalita_zdravi.md ř. 72, RULE.M12.HitPointsMax; organismus/M02_telo_atributy/M02_telo_atributy.md ř. 88 | bonusy z Odolnosti nebo magie k životům, "doplnit", návrh |
| rezerva energie | organismus/M06_rozhodovani_cinnosti/PLAN_M06_REZ5.md ř. 332, R5-53 | rezerva ve dnech = (6 + bonus Odolnosti) krát násobitel velikosti, odloženo do zdravotního řezu |
| nemoci, jedy, chlad a teplo | organismus/M12_vitalita_zdravi/M12_vitalita_zdravi.md ř. 5, 16 a 130 | nemoci jsou slot "později"; vazba na Odolnost není definovaná. Jedinou "odolnost" jiného druhu je násobič zranitelnosti v M11 (organismus/M11_boj/M11_boj.md ř. 105), který je vlastnost obrany, ne atribut |

Co z toho plyne: Odolnost dnes vyjadřuje hlavně vytrvalost (únava, sprint, spánek) a schopnost snášet poškození (životy, rezerva energie). Odolnost vůči nemocem, jedům a teplotě zatím žádný modul nečte. Návrh proto staví na dvou složkách: vytrvalost a odolnost proti poškození.

| ID | Návrh | Vstupy | Postup | Výstup (vede_k) | Stav |
| --- | --- | --- | --- | --- | --- |
| ODO-N1 | Složený index z reálných hodnot (NÁVRH) | vytrvalost (doba nebo vzdálenost vytrvalého pohybu, VO2max), odolnost proti poškození (tloušťka kůže a srsti, ochrana těla, tolerance ztráty krve vůči hmotnosti), volitelně odolnost vůči nemocem, jedům a teplu | 1. Každá složka se převede na index vůči průměrnému člověku. 2. Indexy se sloučí geometrickým průměrem. 3. Index krát koeficient hrubé skupiny krát opravný koeficient tvora 0,5 až 1,5. 4. Převod na stupeň křivkou. | stupeň Odolnosti 1 až 32 | návrh, otevřeno |
| ODO-N2 | Z hmotnosti a stavby těla (NÁVRH) | hmotnost, tloušťka kůže, srsti nebo krunýře, stavba kostí, koeficient hrubé skupiny | 1. Z hmotnosti a stavby se odvodí základní odolnost. 2. Úprava koeficientem skupiny a opravným koeficientem tvora. 3. Převod na stupeň. | stupeň Odolnosti z velikosti a stavby | návrh, otevřeno |
| ODO-N3 | Dvě složky vytrvalost a houževnatost vedené odděleně (NÁVRH) | stejné jako ODO-N1, ale výsledek jsou dvě čísla | 1. Vytrvalost dá stupeň vytrvalosti, houževnatost stupeň odolnosti proti poškození. 2. Odolnost jako atribut je jejich sloučení, nebo Organismus použije vytrvalost zvlášť (Endurance druhu). | dvě složky a stupeň Odolnosti | návrh, otevřeno |

Srovnání:
- ODO-N1 odpovídá tomu, co Odolnost v Organismu ovlivňuje, a dá se kalibrovat na člověka. Nevýhoda: data o vytrvalosti a odolnosti proti poškození jsou pro většinu zvířat jen odhady.
- ODO-N2 je nejjednodušší a data o hmotnosti a stavbě jsou dostupnější. Nevýhoda: Organismus rozhodl, že se Odolnost zvířat z hmotnosti neodvozuje (ROZHODNUTI ř. 179), a vytrvalost by chyběla. Velikost má dělat rozdíly jedinců, ne základ druhu.
- ODO-N3 zachová rozdíl mezi vytrvalostí a houževnatostí, který Organismus už zná jako Endurance druhu. Nevýhoda: dvě čísla místo jednoho a víc dat.

Doporučení (přijato [R, Jan 2026-12-17 18:28, UK-37]): ODO-N1 jako základ, s možností později vést složky odděleně podle ODO-N3, pokud se ukáže, že vytrvalost a houževnatost se u druhů rozcházejí (vlk má vysokou vytrvalost, želva vysokou houževnatost). Koeficient hrubé skupiny z T-SKUPINA-ORG a opravný koeficient tvora 0,5 až 1,5 se použijí stejně jako u obratnosti. Hmotnost dělá rozdíly jedinců, ne základ druhu.

Škála [R, Jan 2026-12-17 18:28, UK-36]: 0 až 32. Návrh významu 0: tvor bez vlastní odolnosti, který se rozpadne nebo zanikne při malém poškození nebo zátěži (obdoba UK-17, kde 0 u obratnosti je prakticky nehybný objekt). Křivka by dál ořezávala na 1 pro živé tvory, kteří odolnost mají. Rozhodnuto (OT-17, UK-36). Člověk průměr 12, běžné maximum 16, lidský extrém 18. Křivka dělená jako u obratnosti: jemná část 8 až 18 se sklonem 11,56 stupně na zdvojnásobení indexu, nad 18 jeden stupeň na zdvojnásobení, pod 8 jeden stupeň na násobek 1,5, ořez dole na 1.

Příklad k ODO-N1 [NÁVRH, pracovní odhady]. Složky jsou indexy vůči člověku 1,00. Koeficient skupiny je zatím 1,00 u všech, protože kotvy odolnosti nejsou a kalibrace by byla kruhová. Opravný koeficient tvora 1,0.

| tvor | vytrvalost (index) | odolnost proti poškození (index) | index Odolnosti | stupeň | kotva NÁVRH | rozdíl |
| --- | --- | --- | --- | --- | --- | --- |
| člověk | 1,0 (reference) | 1,0 (reference) | 1,00 | 12 | 12 | 0 |
| vlk 40 kg | 2,0 [odhad]: psovití jsou vytrvalí běžci, vlk uběhne denně desítky km | 1,1 [odhad]: srst a stavba šelmy, o něco odolnější než člověk | 1,48 | 18 | 16 až 18 | 0 |
| zajíc | 0,6 [odhad]: sprinter, vytrvalost nízká | 0,6 [odhad]: lehké tělo, snadno zranitelné | 0,60 | 7 | 6 až 8 | 0 |
| havran | 1,3 [odhad]: pták vydrží dlouhý let | 0,5 [odhad]: lehké duté kosti, malé tělo | 0,81 | 8 | 7 až 9 | 0 |
| kráva | 1,2 [odhad]: vytrvalá chůze, ne běžec | 1,4 [odhad]: velké tělo, silná kůže | 1,30 | 16 | 14 až 16 | 0 |
| slon | 1,3 [odhad]: dlouhé přesuny, pomalý | 2,2 [odhad]: velmi silná kůže a velké tělo | 1,69 | 18 | 18 až 20 | 0 |
| medvěd hnědý | 1,3 [odhad]: vytrvalý, ale ne jako vlk | 1,6 [odhad]: silná kůže, tuk a velké tělo | 1,44 | 18 | 16 až 18 | 0 |
| želva suchozemská | 0,5 [odhad]: pomalá, malá vytrvalost pohybu | 2,0 [odhad]: krunýř | 1,00 | 12 | 12 až 14 | 0 |
| hlemýžď | 0,15 [odhad]: velmi pomalý pohyb | 0,5 [odhad]: ulita chrání, ale tělo je křehké | 0,27 | 5 | 3 až 5 | 0 |
| kočka | 0,8 [odhad]: spíš krátké výpady než vytrvalost | 0,8 [odhad]: lehké tělo, mrštné, ne odolné | 0,80 | 8 | 8 až 10 | 0 |

Kotvy jsou NÁVRH Willage-managera, ne kotvy Jana. Kotvy dodá Jan [R, Jan 2026-12-17 18:28, UK-38]; do té doby jsou tyto jen pracovní. Všichni tvorové v příkladu vycházejí uvnitř navržených kotev, ale složky i kotvy jsou odhady, takže shoda nic nedokazuje. Slon vychází 18, na dolním kraji kotvy 18 až 20, protože křivka nad 18 roste jen o jeden stupeň na zdvojnásobení indexu.

Kotvy Jana [R, Jan 2026-12-17 19:15, UK-58, UK-59]: člověk 12, hlemýžď 1, zajíc 7, vlk 40 kg 16, želva suchozemská 16, slon 18; strop 32 jen fantastičtí tvorové. Pracovní kotvy v tabulce výše tím přestávají platit. S rovnou váhou složek (geometrický průměr) vychází želva 12 místo 16, vlk 18 místo 16 a hlemýžď 5 místo 1. Rozhodnuto [R, Jan 2026-12-17 19:54, UK-60]: váha houževnatosti 2/3 a vytrvalosti 1/3 (vážený geometrický průměr), zbytek odchylky řeší koeficient skupiny. Želva vyjde 16, kráva 17, slon 18 a medvěd 18; vlk vyjde 17 (s odhadem vytrvalosti 1,7 [odhad] vyjde 16); hlemýžď vyjde 6 a na kotvu 1 ho stáhne koeficient skupiny plži.

Otevřené otázky (OT-17 až OT-19, OT-40) jsou v sekci 11. Položka TD-38 je v ToDo.

### 3.10 Životy podle velikosti [N]

Oddíl je samostatný za 3.9, protože životy jsou vlastní parametr M12 a velikost do nich vstupuje jako otevřený bod OT-06. Odolnost do nich vstupuje jen jako bonus, proto je oddíl vedle odolnosti, ne uvnitř ní.

Návrh Jana [N, Jan 2026-12-17 11:53, NÁVRH]: "Co zkusit životy navázat na velikost: A0 je 1k4 na úroveň, A 1k6, B 1k8, C 1k10, D 2k6, E 2k8, E 2k10." Poslední třídu Jan potvrdil jako F s kostkou 2k10 [N, Jan 2026-12-17 11:54].

T-ZIVOTY-VELIKOST [NÁVRH]:

| velikostní třída | hranice maxima z herní výšky a délky | kostka na úroveň | průměr kostky | vede_k | stav |
| --- | --- | --- | --- | --- | --- |
| A0 | do 0,25 m (M02), pro opravdu drobné tvory [R, Jan 2026-12-17 12:01] | 1k4 | 2,5 | KEY.uroven_vitalita.hit_points_max (M12) | NÁVRH |
| A | nad 0,25 do 1,5 m (M02) | 1k6 | 3,5 | KEY.uroven_vitalita.hit_points_max (M12) | NÁVRH |
| B | nad 1,5 do 2 m | 1k8 | 4,5 | KEY.uroven_vitalita.hit_points_max (M12) | NÁVRH |
| C | nad 2 do 3 m | 1k10 | 5,5 | KEY.uroven_vitalita.hit_points_max (M12) | NÁVRH |
| D | nad 3 do 10 m [R, Jan 2026-12-17 18:32, UK-40] | 2k6 | 7 | KEY.uroven_vitalita.hit_points_max (M12) | NÁVRH |
| E | nad 10 do 30 m [R, Jan 2026-12-17 18:32, UK-40] | 2k8 | 9 | KEY.uroven_vitalita.hit_points_max (M12) | NÁVRH |
| F | nad 30 m, nová třída [R, Jan 2026-12-17 18:32, UK-40] | 2k10 | 11 | KEY.uroven_vitalita.hit_points_max (M12) | NÁVRH |

Hranice tříd i kostky jsou herní parametry (PAR, ladění v konfiguraci Organismu podle R2-03), které lze později upravit bez změny modelu [R, Jan 2026-12-17 12:02].

Rozměr ptáků [R, Jan 2026-12-17 12:00, UK-20]: "U ptáků to je bez křídel." U ptáků a obecně létavců se pro velikostní třídu bere rozměr těla bez křídel, rozpětí se nezapočítává. Ocas: M02 říká jen, že length_m je herní délka, u humanoidů hloubka těla (organismus/M02_telo_atributy/M02_telo_atributy.md ř. 12), a zda se ocas počítá, neuvádí. Rozhodnuto [R, Jan 2026-12-17 18:32, UK-42]: ocas se počítá, tedy celková délka od zobáku po konec ocasu. Pozor: v sekci 3.7 byla pro obratnost použita délka hlavy a trupu bez ocasu, což je jiný účel.

Hranice A0 [R, Jan 2026-12-17 12:01]: "Ne, vrátíme to na limit 0,25, A0 budou fakt drobní tvorové." A0 je do 0,25 m, jak je v M02, a je pro opravdu drobné tvory. A je nad 0,25 do 1,5 m. Předchozí změna na 0,5 m [R, Jan 2026-12-17 11:56, UK-19] je zrušená a kandidát K-14 je stažený, Organismus se nemění.

Hranice: organismus/M02_telo_atributy/M02_telo_atributy.md ř. 48 až 51 (A0 0,25 m, A 1,5 m, B 2 m, C 3 m, rozhodnuto) a ř. 52 a 60 (D do 20 m a E nad 20 m, pracovní provizorium, docs meze D a E nemají). Pravidlo je v cs/Willage.Organism/Anatomy/SizeClassRules.cs: třída podle maxima z herní výšky a délky, hodnota přesně na mezi patří nižší třídě. Výčet SizeClass v cs/Willage.Organism/Anatomy/SizeClass.cs končí třídou E (obří, nad 20 m). Třída F proto v Organismu není a její zavedení je kandidát na změnu Organismu. Horní mez E a dolní mez F nejsou určené.

Vazba na Organismus:
- PAR.M12.hit_points_per_level (organismus/M12_vitalita_zdravi/M12_vitalita_zdravi.md ř. 61, návrh 1 až 6) by se nahradila kostkou podle třídy.
- RULE.M12.HitPointsMax (M12 ř. 72): součet přírůstků za úrovně, každý 1 až 6, plus bonusy z Odolnosti nebo magie (doplnit). Bonus Odolnosti tedy zatím není definovaný.
- Úroveň zvířat: KEY.uroven_vitalita.vitality_level je úroveň 1 až 100 (M12 ř. 9). RULE.M12.HitPointsAnimals (M12 ř. 73, návrh) říká, že zvířata bez úrovně mají životy podle hmotnosti. Koncept má rozhodnutí J16-2 (sekce 10): každý organismus má úroveň od 1, životy 1k6 za úroveň ze seedu, podlaha 1. Kandidát K-1 (sekce 9) vede úroveň od 1 pro každý organismus. Typická úroveň dospělého typical_adult_level je otevřená (sekce 7.2). Organismus tedy úroveň zvířat sám neurčuje, pravidlo je jen návrh.
- Kostka 1k6 pro třídu A odpovídá dnešnímu 1k6 za úroveň (J16-2). Ostatní třídy se od něj liší.

Kandidáti na změnu Organismu: K-12 (kostka životů podle velikostní třídy místo 1 až 6) a K-13 (třída F nad E, SizeClass končí E). K-14 (hranice A0) je stažený.

Jak přidat Odolnost, rozhodnuta varianta a) [R, Jan 2026-12-17 18:32, UK-39]:
- a) za každou úroveň: životy za úroveň = hod kostkou + bonus Odolnosti (RULE.M02.Bonus), nejméně 1 za úroveň;
- b) bonus jen jednou: životy = součet hodů kostkou + bonus Odolnosti, nejméně 1;
- c) násobek: životy = součet hodů kostkou krát koeficient podle Odolnosti.
Varianta a) roste s úrovní, takže rozdíl Odolnosti se s úrovní zvětšuje. Varianta b) je pevný posun. Varianta c) zachová poměr mezi třídami. Podlaha 1 za úroveň je z J16-2.

Příklad [NÁVRH, pracovní odhady]. Velikostní třída je dopočtena z herních rozměrů podle SizeClassRules.FromGameDimensions, rozměry jsou [odhad], pokud není uveden zdroj. Odolnost je stupeň z příkladu 3.9; kůň v 3.9 není, proto [odhad] 16 jako u krávy. Organismus typickou úroveň zvířat neurčuje, proto je ukázka na úrovni 1 a 3. Sloupec "s Odolností" používá variantu a), průměr z max(1, hod + bonus) přes všechny hody kostkou.

Člověk je třída B [R, Jan 2026-12-17 11:55]: "Člověk je B." Původní zápis člověka ve třídě A byl chyba v příkladu. Rozměry 1,75 a 0,5 m (M02 ř. 53) dávají maximum 1,75 m, což je nad mezí A 1,5 m a do 2 m, tedy B. Kontrola ostatních tvorů podle maxima z herní výšky a délky, s hranicí A0 0,25 m [R, Jan 2026-12-17 12:01]: vlk 1,1 m A, zajíc 0,5 m A, havran 0,46 m A, kočka 0,46 m A, kráva 2,4 m C, kůň 2,4 m C, medvěd 2,0 m B (přesně na mezi, patří nižší třídě), slon 4,0 m D, hlemýžď 0,08 m A0. U krávy, koně a medvěda jsou rozměry odhady, takže třída závisí na nich: medvěd by při délce nad 2 m přešel do C, kráva nebo kůň při maximu do 2 m do B. Havran: dřívější odhad 0,63 m byl nadhodnocený. Celková délka havrana polního (Corvus frugilegus) od zobáku po konec ocasu je asi 0,44 až 0,46 m [odhad podle běžně uváděného rozpětí druhu, bez ověřeného zdroje], tedy nad 0,25 m a do 1,5 m, takže havran je A. Rozměr ptáků se bere bez křídel [R, Jan 2026-12-17 12:00, UK-20].

| tvor | herní výška a délka m | třída | kostka | průměr bez Odolnosti, úroveň 1 | úroveň 3 | Odolnost (bonus) | s Odolností, úroveň 1 | úroveň 3 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| člověk | 1,75 a 0,5 (M02 ř. 53) | B [R, Jan 2026-12-17 11:55] | 1k8 | 4,5 | 13,5 | 12 (0) | 4,5 | 13,5 |
| vlk 40 kg | 0,8 a 1,1 (M02 ř. 53, vlk 30 kg) | A | 1k6 | 3,5 | 10,5 | 18 (+3) | 6,5 | 19,5 |
| zajíc | 0,35 a 0,5 (M02 ř. 53) | A | 1k6 | 3,5 | 10,5 | 7 (-2) | 2,0 | 6,0 |
| havran | 0,25 a 0,46 [odhad, celková délka zobák až ocas] | A | 1k6 | 3,5 | 10,5 | 8 (-1) | 2,67 | 8,0 |
| kočka | 0,25 a 0,46 [odhad] | A | 1k6 | 3,5 | 10,5 | 8 (-1) | 2,67 | 8,0 |
| kráva | 1,4 a 2,4 [odhad] | C | 1k10 | 5,5 | 16,5 | 16 (+2) | 7,5 | 22,5 |
| kůň | 1,6 a 2,4 [odhad] | C | 1k10 | 5,5 | 16,5 | 16 (+2) [odhad] | 7,5 | 22,5 |
| medvěd hnědý | 1,2 a 2,0 [odhad] | B | 1k8 | 4,5 | 13,5 | 18 (+3) | 7,5 | 22,5 |
| slon | 3,0 a 4,0 [odhad] | D | 2k6 | 7,0 | 21,0 | 18 (+3) | 10,0 | 30,0 |
| hlemýžď | 0,03 a 0,08 [odhad] | A0 | 1k4 | 2,5 | 7,5 | 5 (-3) | 1,0 | 3,0 |

Zřejmé problémy (bez rozhodnutí):
- S hranicí A0 0,25 m [R, Jan 2026-12-17 12:01] je v A0 jen hlemýžď. Zajíc, havran, kočka a vlk mají stejnou třídu A a stejnou kostku 1k6, protože třída A sahá od 0,25 do 1,5 m. Rozdíl mezi nimi udělá jen Odolnost, což je přijaté [R, Jan 2026-12-17 18:32, UK-41]. Člověk je ve třídě B [R, Jan 2026-12-17 11:55] spolu s medvědem.
- Havran: s celkovou délkou asi 0,44 až 0,46 m je v A. Velikost podle maxima z výšky a délky nezohledňuje hmotnost, takže lehký pták a těžší tvor stejné délky mají stejnou kostku.
- Medvěd vychází ve třídě B (délka 2,0 m je přesně na mezi, která patří nižší třídě), kráva a kůň v C. S Odolností má medvěd na úrovni 1 stejně jako kráva a kůň (7,5), bez Odolnosti méně (4,5 proti 5,5).
- Slon je ve třídě D. Vyřešeno [R, Jan 2026-12-17 18:32, UK-40]: D sahá jen do 10 m, tvor dlouhý 15 m je v E.
- Hranice D, E a F rozhodnuty (UK-40); v Organismu jsou dnes D do 20 m a E nad 20 m jako provizorium, změna je kandidát K-13.
- Záporný bonus Odolnosti může u malé kostky narazit na podlahu 1: hlemýžď má průměr 1,0, protože hody pod 1 se zvednou na 1. U třídy A s kostkou 1k6 se podlaha projeví méně.

Otevřené otázky OT-20 až OT-22 jsou v sekci 11, položka TD-39 v ToDo.

### 3.11 Pohyblivost [N]

Pravidlo [R, Jan 2026-12-17 12:08]: "Můžem zkusit dopočítat pohyblivost? Dám zatím všude paušálně hodnotu 10 a k tomu 2x bonus za sílu a 1x bonus za obratnost. U létání to bude naopak 2*obratnost a 1*síla."
- pohyblivost po zemi = 10 + 2 × bonus Síly + 1 × bonus Obratnosti;
- pohyblivost v letu = 10 + 2 × bonus Obratnosti + 1 × bonus Síly.

Doplněk [R, Jan 2026-12-17 12:09]: "Plavání zkusíme bonus za sílu a bonus za obratnost."
- pohyblivost při plavání = 10 + 1 × bonus Síly + 1 × bonus Obratnosti.

Bonusy jsou podle RULE.M02.Bonus (organismus/M02_telo_atributy/M02_telo_atributy.md ř. 63). Základ 10 je zatím paušální herní parametr (PAR, laditelný). Že je základ 10 stejný i pro plavání, je NÁVRH a otázka OT-24.

Co je pohyblivost v Organismu:
- Pohyblivost patří modulu M05 pohyb. Definice druhu SpeciesMovement má BaseMobility, rychlosti v m/s a MovementGroup (organismus/M05_pohyb/M05_pohyb.md ř. 18). MovementGroup je štítek bez herní váhy, hodnoty zver a humanoid (M05 ř. 57).
- BaseMobility je stupeň, pracovní hodnoty laň 12, zajíc 13, vlk 15, člověk 11, skřet 9 (PAR.M05.base_mobility, M05 ř. 54).
- RULE.M05.MobilityK (M05 ř. 63): P = BaseMobility + 2 × bonus Síly + bonus Obratnosti. Z P se vezme bonus podle tabulky M02 po ořezu P na 1 až 32, porovná se s bonusem průměrného jedince druhu a vznikne násobič k = clamp(1 + (b - b_ref) / 9, 0,5, 1,5). Kód: cs/Willage.Organism/Movement/MobilityRules.cs ř. 30 a 31 (ComputeP) a ř. 45 až 57 (ComputeMultiplier).
- Efektivní rychlost = tabulková rychlost způsobu krát k, v m/s (M05 ř. 34 a 64).
- Janův vzorec pro zemi je tedy stejný jako dnešní výpočet P, jen s paušálním základem 10 místo BaseMobility druhu. Nový vzorec by BaseMobility nahradil paušálem, nebo by ji ponechal jako základ druhu. To je kandidát K-15. Pohyblivost v letu a při plavání Organismus nemá, let a plavání jsou otevřené (OPEN.60, OT-10).
- Význam výsledku: dnešní P je mezistupeň pro násobič k. Janův výsledek je zatím číslo pohyblivosti, jeho převod na rychlost není určen (OT-25).

Let a manévrovatelnost: Jan řekl, že v letu se použije Obratnost. Manévrovatelnost ve vzduchu je samostatná hodnota létavých (UK-16) a je jen alternativa (OT-23). Tvor s manévrovatelností 0 nelétá (UK-17), takže pohyblivost v letu nemá.

Příklad [NÁVRH, pracovní odhady]. Síla je stupeň z oddílu 3.6, kde je uveden; jinak [odhad] podle křivky síly z celkové síly (hmotnost krát podíl svalů krát 3 143 N/kg). Obratnost je absolutní stupeň z oddílu 3.7; kůň, kachna ve vzduchu, vydra, tuleň a pstruh [odhad]. Sloupec plavání je vyplněn jen u tvorů, kteří plavou.

| tvor | Síla (bonus) | Obratnost (bonus) | po zemi | v letu | při plavání | poznámka |
| --- | --- | --- | --- | --- | --- | --- |
| člověk | 12 (0) | 12 (0) | 10 | | 10 | plave |
| vlk | 11 (0) | 18 (+3) | 13 | | 13 | plave |
| zajíc | 6 (-2) | 19 (+4) | 10 | | | plave jen výjimečně, neuvedeno |
| havran | 1 (-5) | 18 (+3) | 3 | 11 | | nelétavý pohyb po zemi slabý |
| kočka | 5 (-3) [odhad] | 19 (+4) | 8 | | | |
| kráva | 20 (+4) [odhad] | 7 (-2) | 16 | | 14 | plave |
| kůň | 20 (+4) | 10 (0) [odhad] | 18 | | 14 | plave |
| medvěd hnědý | 19 (+4) [odhad] | 13 (+1) | 19 | | 15 | plave |
| slon | 23 (+6) | 7 (-2) | 20 | | 14 | plave dobře |
| hlemýžď | 1 (-5) [odhad] | 1 (-5) | -5 | | | neplave |
| veverka | 1 (-5) [odhad] | 19 (+4) | 4 | | | plave jen výjimečně |
| kachna | 3 (-4) [odhad] | 8 (-1) na souši | 1 | 4 | 5 | létá i plave; Obratnost na souši |
| vlaštovka | 1 (-5) [odhad] | 19 (+4) [odhad, jako veverka a kočka nad 18] | 4 | 13 | | |
| vydra | 8 (-1) [odhad] | 16 (+2) [odhad] | 6 | | 11 | plavec |
| tuleň | 14 (+1) [odhad] | 12 (0) [odhad] | 12 | | 11 | plavec, na souši nemotorný |
| pstruh | 4 (-3) [odhad] | 17 (+3) [odhad] | | | 10 | jen voda |

Odůvodnění odhadů: Síla kočky, veverky, kachny a vlaštovky vychází z malé celkové síly malého těla (křivka síly v 3.6 dává malým tvorům nízký stupeň, havran má 1). Síla krávy a medvěda je odhad podle hmotnosti, podobně jako kůň asi 20 a slon 22 až 24 v 3.6. Obratnost koně 10 [odhad] je mezi krávou 7 a člověkem 12. Vydra je obratný plavec i na souši, tuleň je silný, ale na souši pomalý, pstruh je malý a ve vodě obratný.

Porovnání s reálnou rychlostí (pořadí, hrubě): reálně patří mezi nejrychlejší zajíc, kůň, vlk a kočka; slon a medvěd jsou rychlí na svou velikost, ale ne nejrychlejší; člověk je uprostřed; hlemýžď nejpomalejší. Výpočet dává pořadí po zemi: slon 20, medvěd 19, kůň 18, kráva 16, vlk 13, člověk a zajíc 10, kočka 8, vydra 6, veverka a vlaštovka 4, havran 3, kachna 1, hlemýžď -5.

Problémy (bez rozhodnutí):
- Slon (20) a medvěd (19) vycházejí nad zajícem (10) a kočkou (8). Dvojnásobný bonus Síly zvýhodňuje velké a silné tvory, protože Síla v 3.6 je absolutní celková síla. Zajíc má Sílu 6, tedy bonus -2, a jeho vysoká Obratnost to nevyrovná.
- Hlemýžď vychází -5, tedy pod nulou. Pohyblivost nemá stanovenou dolní mez. Přisedlí tvorové s Obratností 0 (UK-17) by vyšli ještě níž, pokud by se počítali.
- Malí hbití tvorové (veverka 4, havran 3, vlaštovka 4) vycházejí nízko kvůli nízké Síle.
- V letu je havran 11 a vlaštovka 13, kachna jen 4, protože její Obratnost je z pohybu na souši (8). Pro let by byla potřeba Obratnost v letu nebo manévrovatelnost.
- Při plavání vychází medvěd 15, slon, kráva a kůň 14, tedy nad vydrou a tuleněm (oba 11) a pstruhem (10). Kachna má 5. Součet bonusů bez váhy opět zvýhodňuje silné velké tvory a nezohledňuje přizpůsobení vodě.
- Výsledek není rychlost: bez převodu na m/s nelze říct, jak se promítne do pohybu.

Otevřené otázky OT-23 až OT-25 jsou v sekci 11, položka TD-40 v ToDo.

#### DOPORUČENÝ NÁVRH: rychlost z druhu, individualita přes pohyblivost [N]

Stav [Jan 2026-12-17 12:57]: "Zapiš to jako doporučený návrh, ale ještě nerozhodnutý. Jinak se mi to líbí." Aktualizace [R, Jan 2026-12-17 18:48, UK-47]: zvolena varianta A, pohyblivost jako rychlost, viz bod 6 níže; tabulka rychlostí a k z tohoto návrhu se používají dál. Otázky OT-26 až OT-29 jsou rozhodnuté: OT-26 [UK-45], OT-27 [UK-61], OT-28 [UK-44], OT-29 [UK-46].

Podnět [Jan 2026-12-17 12:22]: "Ok, ukaž, jak by to bylo podle tebe a jak se tam bude reflektovat individualita při sestavení jedince."

NÁVRH Willage-managera: pohyblivost používat jako v Organismu (RULE.M05.MobilityK, organismus/M05_pohyb/M05_pohyb.md ř. 63) jen relativně, k porovnání jedince s průměrem jeho druhu. Rychlost v m/s brát z tabulky druhu, zvlášť pro zemi, let a vodu. Jan 2026-12-06 17:33 už rozhodl, že pohyblivost je násobič k všech rychlostí jedince a tabulkové rychlosti zůstávají pro průměrného jedince (organismus/KONCEPT_ORGANISMU.md ř. 881, DEV.12). Tento NÁVRH to rozšiřuje na let a plavání a zachovává Janovy váhy z 12:08 a 12:09 pro let a plavání. Janovy vzorce výše zůstávají zapsané beze změny; porovnání obou přístupů je na Janovi.

1. Tabulka druhu T-RYCHLOST-DRUH [NÁVRH]

Struktura vychází ze SpeciesMovement (M05 ř. 18): SneakSpeedMS, WalkSpeedMS, RunSpeedMS, násobiče TrotSpeedMult, SprintSpeedMult a CrawlSpeedMult, AvailableModes, BaseMobility. Podle RULE.M05.EffectiveSpeed (M05 ř. 64) je poklus WalkSpeedMS krát TrotSpeedMult a sprint RunSpeedMS krát SprintSpeedMult. Nové sloupce [NÁVRH]: SwimSpeedMS (rychlost plavání) a FlySpeedMS (rychlost letu), oba v m/s, prázdné, když druh neplave nebo nelétá. To je rozšíření kandidáta K-15. Rychlosti letu a plavání Organismus nemá (OPEN.60).

Hodnoty v m/s. Člověk, vlk a zajíc jsou převzaté z Organismu (M05 ř. 48 až 52, herní hodnoty; běh je reálný řád krát 0,6, M05 ř. 50). Ostatní druhy v Organismu nejsou, jejich hodnoty jsou reálné údaje ze zdroje nebo [odhad] a násobení 0,6 na ně není použito. Sloupec sprint je u nich nejvyšší krátkodobá rychlost.

| druh | chůze | poklus nebo klus | běh | sprint | plavání | let | zdroj |
| --- | --- | --- | --- | --- | --- | --- | --- |
| člověk | 1,4 | 2,03 | 2,7 | 4,59 | 1,0 [odhad] | | Organismus M05 ř. 48 až 52 |
| vlk | 1,4 | 2,38 | 6,5 | 10,4 | 1,5 [odhad] | | Organismus M05 ř. 48 až 52 |
| zajíc | 0,8 | 1,8 | 8,4 | 12,0 | | | Organismus M05 ř. 48 až 52 |
| kočka | 1,0 [odhad] | 2,5 [odhad] | 6,0 [odhad] | 13,3 | | | sprint: egyptská mau až 48 km/h, Guinness World Records, https://www.guinnessworldrecords.com/world-records/411760-fastest-breed-of-domestic-cat |
| kůň | 1,6 | 4,0 | 8,0 [odhad] | 15,0 | 1,5 [odhad] | | chůze 1,4 až 1,8 m/s, klus 3,2 až 4,9 m/s, cval dostihových koní 9 až 17 m/s, https://www.edgepedia.org/horse-gait |
| slon | 1,5 [odhad] | | 4,0 [odhad] | 6,9 [odhad] | 2,0 [odhad] | | nejvyšší rychlost asi 25 km/h [odhad], zdroj neověřen |
| medvěd hnědý | 1,5 [odhad] | | 6,0 [odhad] | 15,3 | 2,0 [odhad] | | až 35 mph, tedy 55 km/h, PBS, https://www.pbs.org/wnet/nature/bears-of-the-last-frontier-brown-bear-fact-sheet/6522/ |
| havran | 0,5 [odhad] | | | | | 13,4 | cestovní let 25 až 35 mph, střed 30 mph, birdshow.blog (populární zdroj), https://birdshow.blog/how-fast-can-a-raven-fly |
| vlaštovka | | | | | | 11,0 [odhad] | zdroj se nepodařilo ověřit |
| kachna | 0,5 [odhad] | | | | 0,7 [odhad] | 24,6 | let při migraci 55 mph, Nevada Department of Wildlife, https://www.ndow.org/species/mallard/ |
| vydra | 1,0 [odhad] | | 4,0 [odhad] | | 4,0 | | plavání až 14,4 km/h, SeaWorld, https://seaworld.org/animals/all-about/otters/adaptations/ |
| pstruh | | | | | 0,84 (běžné), 8,0 (výpad) | | průměr 0,84 m/s, výpad pstruha duhového až 18 mph, https://www.troutresource.com/2022/01/30/how-fast-and-far-do-trout-swim/ (údaje pro pstruha duhového, ne hnědého) |
| hlemýžď | 0,01 [odhad] | | | | | | asi 1 cm/s [odhad] |

Poznámky k tabulce:
- Herní rychlosti Organismu jsou u běhu snížené na 0,6 reálného řádu. Reálný běh zajíce by byl asi 14 m/s, vlka asi 10,8 m/s. Jednotný převod je rozhodnutý [R, Jan 2026-12-17 18:41, UK-46]: rychlosti druhů jsou reálné, Organismus M05 (běh krát 0,6) se přepočítá na reálné rychlosti. Dokud ten přepočet v kódu není, srovnání mezi druhy z Organismu a druhy s reálnými údaji není přesné.
- Hlemýžď má rychlost z tabulky kladnou. Násobič k ji jen mění, takže výsledek nemůže být záporný, na rozdíl od hodnoty -5 v příkladu výše.

2. Vzorec jedince podle M05 [NÁVRH]

- Země: P = základ + 2 × bonus Síly + 1 × bonus Obratnosti. Základ je BaseMobility druhu (M05), nebo Janův paušál 10.
- Let (Janovy váhy z 12:08): P_let = základ + 2 × bonus Obratnosti + 1 × bonus Síly.
- Plavání (Janovy váhy z 12:09): P_plav = základ + 1 × bonus Síly + 1 × bonus Obratnosti.
- P se ořízne na 1 až 32. Tento ořez patří k původnímu návrhu. Rozhodnutá varianta A ho nahrazuje: P nemá horní mez 1 až 32, kachna v letu má 55 [R, Jan 2026-12-17 18:48, UK-47]. b je bonus k P podle tabulky M02. b_ref je bonus k P průměrného jedince druhu z typických stupňů druhu, spočtený stejnými váhami a stejným základem jako P daného prostředí. k = clamp(1 + (b - b_ref) / 9, 0,5, 1,5).
- Efektivní rychlost = rychlost druhu pro daný způsob a prostředí krát k. Pro let a plavání platí k s Janovými váhami a vlastním b_ref [R, Jan 2026-12-17 18:41, UK-45]. V příkladu níže mají havran a vydra k s Janovými váhami.
- Alternativa: jedno společné k ze zemních vah pro všechna prostředí.

Závislost na základu: tvrzení, že na základu při relativním srovnání nezáleží, platí jen přibližně. Kdyby byl bonus lineární funkcí P, posun základu by posunul P i P_ref stejně a rozdíl b - b_ref by se nezměnil. Tabulka M02 je ale schodovitá: pásmo 10 až 12 je široké tři stupně, ostatní dvě. Posun základu proto může změnit k o jeden stupeň bonusu, tedy o 1/9, asi 11 %. Příklad: vlk typicky Síla 11, Obratnost 18, jedinec Síla 8, Obratnost 19. Se základem 15 je k 1,000, se základem 10 je k 0,889. V okolí typických stupňů plus minus 4 se k mezi základy 10, 13 a 15 liší zhruba u 40 % kombinací (vlk země 33 z 81). Volba základu je tedy ladicí parametr i při relativním srovnání (OT-28). Průměrný jedinec má k = 1 při každém základu.

3. Individualita při sestavení jedince [NÁVRH]

Vznik jedince popisuje sekce 6, model ve třech krocích [R, UK-09]: 1. druh nese rozsahy a konstanty, 2. hra ze seedu vybere hodnoty z rozsahů (výběr je korelovaný), 3. genetika doladí jedince uvnitř rozsahu druhu. Stejný seed dá stejného jedince. Tvar rozsahů je rozhodnutý [R, UK-50, UK-51].

Postup [NÁVRH]:
- Balíček druhu nese typické stupně Síly a Obratnosti a jejich rozsah pro druh, rychlosti z T-RYCHLOST-DRUH a základ.
- Krok 2: ze seedu se vylosují Síla a Obratnost v rozsahu druhu. Korelace: silnější jedinec bývá i těžší, rychlost ale závisí spíš na poměru síly k hmotnosti, proto korelaci Síly a rychlosti neurčuji.
- Krok 3: genetika posune stupně uvnitř rozsahu.
- Z výsledných stupňů se spočte P, b, a k proti b_ref druhu. Rychlost jedince = rychlost druhu krát k.
- Rozsahy druhů pro Sílu a Obratnost zatím nejsou stanovené. Jedinci níže jsou ilustrační volby [odhad], ne výsledek losování. Jako vodítko: základní rozsah Síly člověka 8 až 16 odpovídá 0,65 až 1,54násobku průměrné síly (oddíl 3.6).

Typické stupně jsou z příkladu v 3.11. U vlka a zajíce je základ BaseMobility z M05 (15 a 13), u ostatních paušál 10.

| jedinec | prostředí | Síla (bonus) | Obratnost (bonus) | P | b | b_ref | k | rychlost druhu m/s | rychlost jedince m/s | km/h |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| vlk slabý | běh | 8 (-1) | 15 (+2) | 15 | +2 | +3 | 0,889 | 6,5 | 5,78 | 20,8 |
| vlk průměrný | běh | 11 (0) | 18 (+3) | 18 | +3 | +3 | 1,000 | 6,5 | 6,50 | 23,4 |
| vlk silný a hbitý | běh | 14 (+1) | 21 (+5) | 22 | +5 | +3 | 1,222 | 6,5 | 7,94 | 28,6 |
| zajíc slabý | běh | 4 (-3) | 16 (+2) | 9 | -1 | +1 | 0,778 | 8,4 | 6,53 | 23,5 |
| zajíc průměrný | běh | 6 (-2) | 19 (+4) | 13 | +1 | +1 | 1,000 | 8,4 | 8,40 | 30,2 |
| zajíc silný a hbitý | běh | 8 (-1) | 22 (+5) | 16 | +2 | +1 | 1,111 | 8,4 | 9,33 | 33,6 |
| kůň pomalejší | běh | 18 (+3) | 8 (-1) | 15 | +2 | +3 | 0,889 | 8,0 | 7,11 | 25,6 |
| kůň rychlejší | běh | 22 (+5) | 12 (0) | 20 | +4 | +3 | 1,111 | 8,0 | 8,89 | 32,0 |
| havran pomalejší | let | 1 (-5) | 15 (+2) | 9 | -1 | 0 | 0,889 | 13,4 | 11,91 | 42,9 |
| havran rychlejší | let | 2 (-4) | 21 (+5) | 16 | +2 | 0 | 1,222 | 13,4 | 16,38 | 59,0 |
| vydra pomalejší | plavání | 6 (-2) | 14 (+1) | 9 | -1 | 0 | 0,889 | 4,0 | 3,56 | 12,8 |
| vydra rychlejší | plavání | 10 (0) | 18 (+3) | 13 | +1 | 0 | 1,111 | 4,0 | 4,44 | 16,0 |

Kontrola P: vlk slabý 15 + 2 × (-1) + 2 = 15; zajíc silný 13 + 2 × (-1) + 5 = 16; havran rychlejší 10 + 2 × 5 + (-4) = 16; vydra pomalejší 10 + (-2) + 1 = 9.

Srovnání vah u letu a plavání: se zemními váhami by pomalejší havran měl k 1,000 a pomalejší vydra 0,778. Janovy váhy tedy výsledek mění.

Rozsah k v praxi: v okolí typických stupňů plus minus 4 vychází k u vlka, zajíce a koně 0,667 až 1,333, tedy asi plus minus 33 %. Rozdíl jednoho bodu bonusu je 1/9, asi 11 %. Běžní jedinci se tedy liší spíš o 10 až 20 %, krajní o třetinu. Přes celé rozpětí stupňů 1 až 32 by vlk bez ořezu měl k 0,111 až 1,778; ořez na 0,5 až 1,5 zasáhne jen velmi krajní jedince. Příklad z M05 (ř. 104): slabý vlk se Sílou 1 a Obratností 10 má k ořezané na 0,5. Poznámka: typické stupně zajíce v Organismu jsou Síla 3 a Obratnost 17 (organismus/ROZHODNUTI.md ř. 688), v konceptu 3.6 a 3.7 jsou 6 a 19. Zde jsou použity hodnoty konceptu.

4. Pořadí mezi druhy [NÁVRH]

Průměrný jedinec má k = 1, takže pořadí druhů určuje tabulka druhu. Běh: zajíc 8,4, kůň 8,0 [odhad], vlk 6,5, medvěd 6,0 [odhad], kočka 6,0 [odhad], slon 4,0 [odhad], člověk 2,7, hlemýžď 0,01 [odhad] m/s. Zajíc a kůň jsou rychlejší než slon, což odpovídá realitě. Hlemýžď je kladný a nejpomalejší. Srovnávat se mají stejné způsoby: sprint vlka 10,4 je pod sprintem zajíce 12,0. Kvůli různému měřítku herních a reálných hodnot (bod 1) je pořadí jen orientační.

5. Další vlivy na rychlost, které Organismus má (jen odkaz)

- Únava: RULE.M05.AllowedModes (M05 ř. 66) omezuje povolené způsoby podle stupně únavy z M03 (Tired bez sprintu, Exhausted bez běhu a sprintu, FullyExhausted jen plazení, Collapsed žádný pohyb). M05 ř. 23 a 29.
- Zranění: M12.OP.GetPainPenalty, postihy atributů z bolesti, v1 později (organismus/M12_vitalita_zdravi/M12_vitalita_zdravi.md ř. 46). M05 ho uvádí jako pozdější modifikátor zranění (M05 ř. 29).
- Zátěž: M17.OP.GetLoadModifier, násobič rychlosti podle zátěže vůči nosnosti, v1 později (organismus/M17_inventar/M17_inventar.md ř. 31).
- Věk: vliv věku na rychlost jsem v M05 nenašel.

6. Rozhodnutí: pohyblivost jako rychlost, varianta A [R, Jan 2026-12-17 18:48, UK-47]

Jan 18:41 v OT-25 odmítl doporučený návrh (rychlost z tabulky, P jen pro k) a zvolil "pohyblivost přímo jako rychlost", zároveň v OT-26 zvolil k s Janovými váhami. Volby si odporovaly, protože k patří k doporučenému návrhu. Čistě sčítací rychlost se rozbije u malých tvorů: bonus +3 přidá člověku asi 30 % rychlosti, vlkovi 12 %, hlemýžď by z 0,01 m/s vyskočil na 1,4 m/s. Jan 18:45 požádal o srovnání variant A a C a 18:48 zvolil A: "herně nám vyhovuje A, protože se to dá použít rovnou v godot pro pohyb. A převod na stupně se může dodělat."

Pravidlo:
- Pohyblivost P je rychlost v herních jednotkách, 1 P = 0,45 m/s (PAR, laditelné). Člověk běží P 10 = 4,5 m/s.
- Druh má P z reálné rychlosti (UK-46): po zemi jako BaseMobility (běh), pro let a plavání vlastní základ (UK-44). Ostatní způsoby (plížení, chůze, klus, sprint) se dopočtou násobiči druhu.
- Jedinec: P = P druhu × k, k = clamp(1 + (b − b_ref) / 9, 0,5, 1,5), b je bonus z vážených bonusů daného prostředí (země 2 × Síla + 1 × Obratnost, let 2 × Obratnost + 1 × Síla podle UK-43 a UK-45, plavání Síla + Obratnost).
- P nemá horní mez 1 až 32, kachna v letu má 55. Převod P na stupně 1 až 32 se doplní později (ToDo TD-40).
- Změna Organismu: BaseMobility v M05 se mění ze stupně 1 až 32 na rychlost (kandidát K-15) a herní běh krát 0,6 se nahradí reálnou rychlostí (UK-46).

P druhů z reálných rychlostí [NÁVRH, rychlosti z tabulky T-RYCHLOST-DRUH výše, u člověka, vlka a zajíce reálné hodnoty z M05 děleno 0,6]:

| druh | prostředí | reálná rychlost m/s | P druhu |
| --- | --- | --- | --- |
| člověk | běh | 4,5 | 10,0 |
| vlk | běh | 10,8 | 24,1 |
| zajíc | běh | 14,0 | 31,1 |
| kočka | běh | 6,0 [odhad] | 13,3 |
| kůň | běh | 8,0 [odhad] | 17,8 |
| slon | běh | 4,0 [odhad] | 8,9 |
| medvěd hnědý | běh | 6,0 [odhad] | 13,3 |
| hlemýžď | plazení | 0,01 [odhad] | 0,02 |
| havran | let | 13,4 | 29,8 |
| vlaštovka | let | 11,0 [odhad] | 24,4 |
| kachna | let | 24,6 | 54,7 |
| člověk | plavání | 1,0 [odhad] | 2,2 |
| vydra | plavání | 4,0 | 8,9 |
| pstruh | plavání | 0,84 | 1,9 |

Příklad jedince: silný vlk s k 1,11 má P 24,1 × 1,11 = 26,8, tedy 12,0 m/s.

7. Otázky OT-26 až OT-29 jsou v sekci 11 a jsou rozhodnuté: OT-26 [UK-45], OT-27 [UK-61], OT-28 [UK-44], OT-29 [UK-46].

KOST-N1, kostkový rozsah atributů [NÁVRH, Jan 2026-12-27 21:39 až 21:52, neuzavřeno]: šířku rozsahu atributu může určit kostka z uzavřeného seznamu 1k2, 1k4, 1k6, 1k8, 1k10, 2k6, 2k8, 2k10 a 3k6 (3k6 doplněno [Jan 2026-12-27 21:52]). Vzor je Dračí doupě, kde herní rasy měly min a max parametrů Síla, Obratnost a Odolnost dané hodem 1k6, 2k6 nebo 3k6; omezení na k6 a k10 tam plynulo z fyzické hry a zde neplatí. Hod se posune tak, aby jeho průměr padl na typický stupeň, min a max jsou krajní výsledky hodu. Jedna kostka dává rovnoměrné rozdělení, dvě a tři zvonovité. Rozsah je souměrný kolem typické hodnoty. Platí pro všechny atributy, každý atribut druhu nebo rasy může mít vlastní kostku [Jan 2026-12-27 21:51]. Záměr: téměř každá rasa má být hratelná; rozdílné rozsahy atributů tomu podle Jana nevadí. Jan připouští, že tento systém může být později opuštěn [Jan 2026-12-27 21:52]. Kostka je volitelná [R, Jan 2026-12-27 21:53]: když ji atribut nemá, platí zadané min, typická a max podle UK-50. Celý KOST-N1 zůstává NÁVRH.


### 3.12 Fyzické postihy mláďat podle stáří

Opravné postihy mláďat jsou jen fyzické [R, Jan 2026-12-28 02:10, UK-72]. Nezasahují kognitivní atributy, úroveň jedince ani zkušenost.

Mládě se bere od narození nebo vylíhnutí. Nejnižší stupeň je novorozenec [R, Jan 2026-12-28 02:18, UK-73]. Embryo do těchto stupňů nepatří.

Fyzické postihy mají 4 stupně, rozdělené do doby, než je jedinec dospělý [R, Jan 2026-12-28 02:10, UK-72]. Doba do dospělosti se mezi druhy liší, proto se u každého druhu rozdělí rovnoměrně na čtyři díly a stejně rovnoměrně se rozdělí opravné postihy [R, Jan 2026-12-28 02:18, UK-73].

Novorozenec začíná na 1/4 fyzických hodnot. Dřívější úvaha o 1/2 je tím nahrazená. Minimum výsledku je 1. Po narození jsou novorozenci ve skutečnosti velmi malí, to se vědomě ignoruje a hned platí 1/4 hodnot [R, Jan 2026-12-28 02:18, UK-73].

| Stupeň | Podíl fyzického atributu |
| --- | --- |
| 1, novorozenec | 1/4 |
| 2 | 7/16 |
| 3 | 5/8 |
| 4 | 13/16 |
| dospělý | 1 |

Mezistupně 7/16, 5/8 a 13/16 jsou rovnoměrný dopočet mezi 1/4 a 1 přes čtyři díly do dospělosti. Dospělý je až po čtvrtém dílu.

Zaokrouhlení je klasické: 4 a méně dolů, od 5 nahoru, na celé číslo [R, Jan 2026-12-28 02:20, UK-74]. Po vynásobení podílem se výsledek zaokrouhlí a potom se uplatní minimum 1.

| Dospělá hodnota | stupeň 1 | stupeň 2 | stupeň 3 | stupeň 4 | dospělý |
| --- | --- | --- | --- | --- | --- |
| 12 | 3 | 5 | 8 | 10 | 12 |
| 4 | 1 | 2 | 3 | 3 | 4 |
| 3 | 1 | 1 | 2 | 2 | 3 |
| 1 | 1 | 1 | 1 | 1 | 1 |

Otevřené: u spojitých fyzických vlastností, třeba rychlosti v m/s, by zaokrouhlení na celé číslo hodnotu zkreslilo. Zda se klasické zaokrouhlení vztahuje jen na herní stupně atributů, Jan neurčil.

Poznámky Jana z 2026-12-28 02:04, které k autonomii patří a nejsou tímto oddílem uzavřené:

- Plížení půjde taky do plánování. Výklad zůstává NÁVRH: plížení zůstane pevným krokem lovu a od stupně 5 ho smí použít i plán.
- Zdroje potravy a vody jsou dnes vševědoucí. Jan to označil za chybu: organismus je musí hledat, nemůže být vševědoucí.
- Starší texty si odporují s dřívějším návrhem autonomie a mají se srovnat. Srovnání zůstává NÁVRH, pravidlo odvození autonomie není uzavřené (UK-71).


## 4. Cíl C2: kategorizace podle reálných hodnot

### 4.1 Definováno

- Skóre 0 až 1000 se počítá kusově lineární normalizací mezi kotvami. Mimo krajní kotvy se ořízne [R].
- Kotvy: 400 průměrný člověk, 700 humanoidní extrém, 800 biologický specialista, 801 až 999 anomální, 1000 teoretická hranice [R, E1-01, jako pracovní konvence].
- Agregace váženým průměrem, minimální pokrytí 0,6 [R, E1-05].
- Strop skóre vlastnosti: humanoid 700, biologický profil 800, allow_anomaly 1000. Ořez se označuje [R, A1Q1].
- Kategorie jsou pásma v modelu, ne pořadí v katalogu [R]. Pásma jsou pracovní [P, E1-07].
- Index je průměr druhu a kolem něj je rozsah individuality v bodech skóre [R, J15, KONCEPT 11.1].
- Tvar rozdělení, korelace a šířky rozptylů jsou pracovní (trojúhelník, společný faktor 0,6, dílčí 0,4, 40 až 50 bodů) [P, E1-34, E1-35 doporučení].
- Překryv rozsahů dvou druhů není laps [N, E1-36].
- Pohyb po zemi, let a plavání jsou samostatné vlastnosti [R, E1-14].
- Inteligence má 10 dílčích parametrů, člověk 430, lidský strop stupeň 18 [R, E1-15, P5]. Zvíře má náhledový stupeň 1, tvor bez mozku 0, vyšší jen manuální výjimkou [R, E1-28 podle 0.6]. Navazuje UK-14: zvíře má herně vždy 1, pokud není definováno jinak, a klasifikace dostává postfix A až Z. Manuální výjimka z E1-28 je tedy „definováno jinak“. Tvor fungující na buněčném, nemyslícím principu (masožravá rostlina, sliz) má 0 [R, Jan 2026-12-17 7:46]; herní škála Inteligence je tedy 0 až 32.
- Prototyp v Google Tabulkách je nástroj ladění, ne zdroj pravdy. Jeho vzorce se ověří před převzetím čísel [R, P4].
- Herní škála atributů je 1 až 32, nahoru zůstává rezerva [R, UK-13]. Škála 1 až 32 platí pro atributy obecně, nejen pro Inteligenci [výklad manažera, Jan to může opravit]. DM-D10 (sjednocení na 1 až 32) je tím přijaté.
- Herní Inteligence: myslící humanoidi 1 až 18 (lidský strop 18), 19 až 32 smyšlené bytosti; zvířata herně vždy 1, pokud není definováno jinak, s postfixem A až Z pro klasifikaci [R, UK-14]. Mapování písmen je uzavřené [UK-63].

### 4.2 Slabá místa a NÁVRHy

| Místo | NÁVRH | Stav |
| --- | --- | --- |
| 1. kalibrace je pracovní, repo a export tabulky se liší ve 36 ze 72 hodnot (REZ2 F1.4) | zdrojem jsou tabulky v repu; rozdíly 36 ze 72 se srovnají jednou ve F1, kde Jan nerozhodne jinak, platí repo; prototyp je jen na ladění | [N] |
| 2. nelineární veličiny (hmotnost, prahy čichu) | logaritmická normalizace jen jako výslovná volba u metriky, se sloupcem normalizace (lin, nebo log); hmotnost a prahy čichu log | [N] |
| 3. hodnoty mimo krajní kotvy ztrácejí pořadí | ořez, surová hodnota a příznak ořezu se ukládají; když se ořezává víc druhů, je to signál k rozšíření kotev, ne ke změně vzorce | [N] |
| 4. fiktivní tvorové v pásmu 801 až 999 bez reálných kotev | odvození od reálného vzoru s násobkem, provenience smyšlená; do kalibrace kotev nevstupují | [N] |
| 5. provizorní skóre pod pokrytím 0,6 | jen do přehledu, ne do kategorie ani převodu | [N] |
| 6. stupně jen náhled | herní škála je rozhodnutá [R, UK-13]; převod skóre na stupně se definuje ve F1 | [N] |

## 5. Cíl C3: převod na herní čísla

### 5.1 Definováno

- Převod je jediná hranice mezi katalogem a hrou [R].
- Druhy převodu: identity (1:1, nový herní parametr), recalculated (přepočet jednotek), derived (dopočet z více hodnot), manual (ruční hodnota s důvodem) [R jako dokumentace, DATOVY_MODEL 0.4].
- Fyzika se přebírá ze surové hodnoty, skóre slouží ke kategorii a srovnání [R, KONCEPT 9].
- Odchylka nese entitu, cílový parametr, druh, hodnotu, důvod, autora, datum a otisk základu. Při změně základu se přepočítá nebo označí jako zastaralá [R, KONCEPT 9]. Meze odchylek: do 5 procentních bodů bez varování, 5 až 15 varování, nad 15 schválení Jana [R, E1-20].
- Generování je deterministické. Výstup nese verze modelu, katalogu a adaptéru a otisk vstupů [R].
- Při chybě validace --regeneruj nic nezapíše a skončí nenulovým kódem [R, R2-10].
- Konstanty adaptéru hlídá test a jejich změna zvyšuje AdapterVersion [R, R2-09].
- Anatomie jde do hry jako řádky s indexem nadřazeného řádku a počtem na objekt [R, MIG-D1].

### 5.2 Chybí

- **Převod skóre na herní stupně:** škála je 1 až 32 s rezervou nahoru [R, UK-13, OT-01 rozhodnutý], DM-D10 přijato. Samotné mapování skóre na stupeň se definuje ve F1 [N] a není zatím zapsané.

Použitelný převod stupně Síly [NÁVRH, zapsáno na pokyn Jana 2026-12-28 06:36: „tohle už je použitelné zapiš to“]. Není to uzavřené rozhodnutí a TD-02 zůstává otevřené, protože převod ostatních atributů zapsaný není.

Herní stupeň atributu se počítá z veličiny daného atributu. Skóre 0 až 1000 zůstává pro srovnání [Jan 2026-12-28 03:11]. Stupeň Síly se počítá z celkové síly podle SIL-N1 a konstanty svalů bere druh z typu své hrubé skupiny podle SIL-N3 [Jan 2026-12-28 03:16].

Postup:
1. Celková síla v N = hmotnost v kg krát podíl svalů krát síla na kg svalu krát násobek síly na kg svalu. Základ síly na kg svalu je konstanta typu. U člověka je to 3 143 N/kg.
2. Sílu vydělit koeficientem velikostní třídy: A0 0,5, A 0,75, B 1, C 2, D 3, E 4 [zkouška Jana 2026-12-28 04:32]. Koeficient F v této zkoušce nebyl.
3. Z výsledku v kN spočítat stupeň křivkou. Při 5 kN a méně je stupeň 1. Do 75,9 kN platí stupeň = 1 + 11 krát ln(x / 5) / ln(75,9 / 5). Nad 75,9 kN platí stupeň = 12 + 12 krát ln(x / 75,9) / ln(2 500 / 75,9). Kotva stupně 24 je 2 500 kN [zkouška Jana 2026-12-28 05:24].
4. Ke stupni přičíst opravu síly rasy z tabulky oprav pravidel: hobit -5, kudůk -3, trpaslík +1, elf -1, člověk 0, barbar +1, kroll +3. Oprava posouvá hotový stupeň, nenásobí sílu.
5. Zaokrouhlit klasicky, poloviny nahoru, a oříznout na 1 až 32.

Rozsahy v tomto zápisu: podíl svalů od 20 % do 60 %. Dolních 20 % je spodní mez, ne pevná hodnota, protože vycvičené maximum potřebuje vyšší podíl. Násobek síly na kg svalu je 0,5 až 1,5. Horní mez patří k tréninku, ne k běžné postavě. Tento násobek jedince není totéž co opravný koeficient druhu k v rozsahu 0,5 až 1,5 ze sekce 3.6.

Nízká síla trpaslíka vychází z menší hmotnosti, z nižšího podílu svalů, nebo z obojího [Jan 2026-12-28 06:28, „nejspíš“]. Při 20 % svalů a násobku 1 vyjde trpaslík o 55 kg na stupeň 11 a trpaslík o 100 kg na stupeň 13. Při 20 % svalů a násobku 0,5 vyjde 55 kg na stupeň 8 a 100 kg na stupeň 11, tedy celý běžný rozsah váhy 55 až 100 kg je uvnitř tabulky 7 až 12. Vycvičený trpaslík o 100 kg, 60 % svalů a násobku 1,5 vyjde na 19. Stejný trpaslík o 150 kg a 57 % svalů vyjde na 20, nad maximum 19. Vycvičený kroll o 300 kg, 57 % svalů a násobku 1,5 vyjde na 21.
- **Převod Inteligence:** humanoidi a smyšlené bytosti na stupeň 1 až 32 podle pásem UK-14; zvířata na 1 s postfixem A až Z, mapování písmen na skóre je uzavřené [UK-63]. Tvor bez mozku 0 [R, Jan 2026-12-17 7:46].
- **Pravidla převodu skóre na neatributové herní hodnoty:** například všímavost nebo dosahy po podmínkách. Vznikají v matici (sekce 7) s prvním konzumentem.
- **Herní rozsahy a konstanty pro spawn:** tvar je rozhodnutý [R, Jan 2026-12-17 19:05, UK-50]: min, typická hodnota a max, se způsobem výběru a korelační skupinou. Losování [UK-51].

### 5.3 Kdo a kdy určuje herní tvar

- Herní tvar parametru určuje první modul, který ho čte, ve chvíli, kdy vzniká jeho řez [R, UK-03]. Navrhuje ho autor řezu, schvaluje Jan.
- Katalog drží úplnou strukturu. Hra si bere fixní hodnotu, dílčí hodnoty, nebo strukturu [R, A7 princip].
- Na konci se herní balíček sjednotí, ale převod se nedělá až jako poslední fáze [R, UK-03].
- Pole, která tvar nese, ale export zatím nepřevádí (side, pair_index, order, orientation_deg, abilities, parameters), export odmítá chybou. Rozšíří se s prvním konzumentem [R, audit migrace N1].

## 6. Vznik jedince

Model ve třech krocích, všechny ve hře [R, UK-09, Jan 2026-12-17 6:50 a 6:53]:

1. **Druh:** herní balíček nese rozsahy a konstanty druhu, vzniklé převodem z katalogu.
2. **Jedinec:** hra ze seedu vybere hodnoty z rozsahů a konstant. Výběr je korelovaný [R, princip podle KONCEPT 5.1], tvar a váhy jsou pracovní [P].
3. **Genetika:** jemně doladí odlišnosti jedince uvnitř rozsahu druhu.

Pravidla [R]:

- Genetika dolaďuje uvnitř rozsahu druhu. Mimo rozsah je jen výslovná výjimka, například mutace, s důvodem. Hodnota mimo rozsah bez výjimky je laps.
- U potomka vzniká krok 2 z genů rodičů a rozsahy druhu ho ohraničí.
- Dědičnost u druhů s pářením ve hře [R, Jan 2026-12-27 23:00, UK-64]: u číselné hodnoty je základ potomka náhodný bod mezi výslednými hodnotami obou rodičů, přičte se individuální náhodná korekce (genetika jedince) a výsledek se prozatím ořízne na rozsah druhu. Výčtový typ se zdědí od jednoho z rodičů. Schopnost navíc, kterou má jeden rodič, potomek zdědí s pravděpodobností 50/50. Pokud má každý rodič jinou schopnost nad rámec druhu, každá z nich má 50 % šanci, že ji potomek zdědí [R, Jan 2026-12-27 23:03, UK-64]. Pokud mají stejnou schopnost navíc oba rodiče, jsou dva nezávislé pokusy o zdědění, jeden od každého rodiče, každý s 50 %; schopnost se nesčítá, jen je víc pokusů na její získání [R, Jan 2026-12-27 23:05, UK-64]. Jedinec, který nevznikl pářením ve hře, dostane základní hodnoty a nastavení druhu. Křížení různých druhů je odložené.
- Stejný seed dá stejného jedince.

V Organismu je genetika dnes prázdný slot. OrganismGenetics existuje jako tvar. SizeDeviation a AttributeGenes jsou v zadání M02 mimo rozsah první verze. Je to otevřený bod OPEN.K16 (organismus/M02_telo_atributy/M02_telo_atributy.md ř. 107, odkazy OPENREF.OPEN.K16 v M16, M18 a M20). Naplnění slotu je kandidát K-9 (sekce 9).

Otevřené:

- OT-03: tvar herních rozsahů a konstant v balíčku. Rozhodnuto [R, Jan 2026-12-17 19:05, UK-50].
- OT-04: model dědičnosti, tedy jak se z genů rodičů skládá krok 2 (souvisí s OPEN.49 v M13 a M20). Rozhodnuto [R, Jan 2026-12-27 23:00, UK-64].
- Seznam parametrů s individualitou [O, DATOVY_MODEL 4.3].

Veřejné API pro jedince a genetiku se mění jen po Janově rozhodnutí se zápisem v ZASADY_API [R, STUDIE 10 krok 5].

## 7. Cíl C4: matice herních parametrů

Matice je hlavní nástroj cíle C4. Každý herní parametr má jeden řádek. Zdroj nabývá hodnot: katalog přes převod, dopočet, konfigurace Organismu, nebo ruční ladění. Stav je [R], [N], nebo [O]. Dál uvedené řádky jsou výchozí naplnění z dnešních zdrojů. Kde zdroj nic neříká, je řádek otevřený. Konečná podoba matice je tabulka T-MAT (sekce 8).

### 7.1 M01 až M06

| Modul a parametr | Konzument | Zdroj | Pravidlo převodu | Stav | Povinnost |
| --- | --- | --- | --- | --- | --- |
| M01 SpeciesIdentity.LifespanDays | M01, M12 stárnutí | katalog lifespan_days | identity | [R] v adaptéru | volitelná, chybí = bez stárnutí [N, I4] |
| M01 OrganismTags | M04 seznamy, M06 | katalog tags | identity, uzavřený katalog štítků [N, I1] | [O] | volitelná |
| M01 Danger, Rarity | svět, spawn | konfigurace Organismu [N, I2] | žádný | [O] | podle I2 |
| M01 TrophicLevel | M14, ekologie | dopočet z diety s odchylkou [N, I3] | derived | [O] | volitelná |
| M01 LifeStage a prahy | M12, M06 | dopočet z věku a prahů druhu [N, I6] | derived | [O] | volitelná |
| M01 sex jedince | M13 | jedinec | žádný | [R] hodnota jedince | povinná, smí Unknown |
| M01 EntityId | M18, M09 | svět | žádný | [N, I5] | povinná |
| M02 SpeciesAnatomy.HeightM, LengthM | M02, M05 | katalog height_m, length_m | identity | [R] v adaptéru | povinná výška |
| M02 HeightMMin, HeightMMax, MassKgMin, MassKgMax | M02, spawn | katalog rozsahy | identity | [R] v adaptéru | volitelná |
| M02 typická hmotnost a rozsah délky | M02, M14 | katalog mass_kg, length_min_m, length_max_m | identity | [O] Organismus nemá pole (registr adaptéru) | otevřené |
| M02 anatomické řádky | M04, M05, M11, M12, M17 | katalog anatomy | MIG-D1 řádky | [R] tvar, žádný modul je nečte | volitelná dnes |
| M02 AttributeSet | M02 | konfigurace podle štítků | žádný | [R] | povinná |
| M02 AttributeBaseline | M03, M05, M11, M12, M17 | katalog skóre | stupeň 1 až 32 [R, UK-13]; mapování skóre na stupeň se definuje ve F1 | [N] | povinná |
| M02 Inteligence atributu | M06 až M10, M15 | katalog skóre Inteligence | humanoid 1 až 18, smyšlená bytost 19 až 32, zvíře 1 s postfixem A až Z [R, UK-14]; písmena uzavřena [UK-63]; bez mozku 0 [R, Jan 2026-12-17 7:46] | [R] pravidlo i mapování písmen | povinná |
| M02 Endurance druhu | M03 | konfigurace Organismu (laň 13, vlk 18) | žádný | [R] pravidlo, [P] hodnoty | volitelná |
| M02 SizeClass | M02, M04 | dopočet z rozměrů | derived | [R, OPEN.55] | dopočet |
| M02 genetika jedince | M02 | jedinec ze seedu (sekce 6) | výběr z rozsahu | [R] model, [O] provedení | volitelná |
| M03 SpeciesNutrition.DailyEnergyNeedKJ, DailyWaterNeedMl | M03 | katalog | identity | [R] v adaptéru | povinná |
| M03 StomachCapacityKJ, EnergyStoreDays, StomachEmptyingHours, IntakeRateKJPerHour | M03 | katalog | identity | [R] v adaptéru, [P] hodnoty | povinná |
| M03 SpeciesNeeds.FullSleepBaseHours | M03 | katalog sleep_hours | identity | [R] v adaptéru | volitelná |
| M03 profil potřeb (aktivace, Importance, Sensitivity) | M03, M06 | konfigurace Organismu | žádný | [R] | volitelná po potřebách |
| M03 sazby hladu a žízně, násobky času druhu | M03 | konfigurace Organismu | žádný | [R] vzorec, [P] násobky | povinná |
| M03 sazby Safety a SocialContact | M03 | otevřené (OPEN.58) | žádný | [O] | otevřené |
| M03 Péče o tělo, Teplo a chlad | M03, M12 | otevřené | žádný | [O] | volitelná |
| M03 rezerva energie z velikosti a Odolnosti | M03, M12 | dopočet (R5-53) | derived | [O] | otevřené |
| M04 VisionRangeM, VisionAngleDeg | M04 | katalog vision_range_m, visual_field_deg | identity | [R] v adaptéru | povinná |
| M04 HearingInputRadiusM, SmellInputRadiusM | M04 | katalog | identity | [R] v adaptéru | povinná |
| M04 PassiveAwarenessPercent | M04 | konfigurace Organismu (registr bez metriky) | žádný | [R] | povinná |
| M04 SoundOutputRadiusM, SmellOutputRadiusM | M04 | otevřené | žádný | [O] | povinná |
| M04 VisibilityBase | M04 | dnes ruční, kandidát dopočtu z velikosti a anatomie (K-6) | derived [N] | [O] | povinná |
| M04 sektory očí, binokulární úhel | M04 | katalog parametry entity oci | podle H1 | [O] | volitelná |
| M04 koeficienty světla a podmínek | M04 | katalog u orgánu [N, H4] | hodnoty OBL-2 | [O] | volitelná |
| M04 výchozí seznamy whitelist a blacklist | M04 | konfigurace nebo dopočet ze štítků a diety [N] | derived | [O] | volitelná |
| M05 WalkSpeedMS, RunSpeedMS | M05 | katalog | identity | [R] v adaptéru | povinná |
| M05 TrotSpeedMS, SprintSpeedMS | adaptér | katalog | mezivýsledek | [R] | mezivýsledek |
| M05 TrotSpeedMult, SprintSpeedMult | M05 | dopočet z rychlostí | derived | [R] v adaptéru | povinná |
| M05 MovementGroup | M05 | konfigurace, adaptér ho negeneruje | žádný | [R] | štítek |
| M05 let a plavání (Flight..., Swim...) | M05 | katalog, až model bude mít vlastnosti | identity | [O] budoucí cíl registru, DM-D9 | volitelná |
| M05 AvailableModes, BaseMobility | M05 | otevřené | žádný | [O] | otevřené |
| M06 FleeSafeDistanceM | M06, laps proti zraku | konfigurace Organismu M06 [R, Jan 2026-12-27 23:08, UK-65] | žádný | [R, UK-06] přesun z katalogu | povinná |
| M06 sada činností, váhy ceny, HalfDistanceM | M06 | konfigurace Organismu [N, E1-12] | žádný | [R] hodnoty v M06 | povinná |
| M06 parametry lovu a krmení | M06 | konfigurace Organismu | žádný | [R] | podle činnosti |
| M06 prahy nebezpečnosti | M06 | otevřené (OPEN.13) | žádný | [O] | otevřené |
| M06 profil instinktů, násobiče z M07 až M10 | M06 | otevřené | žádný | [O] | otevřené |
| M06 bojový duch | M06, M11 | katalog [N, E1-26] | otevřené | [O] | otevřené |

### 7.2 M07 až M20, známé potřeby

| Modul | Herní parametr nebo skupina | Zdroj podle dnešních podkladů | Stav |
| --- | --- | --- | --- |
| M07 | domény preferencí, okna bdělosti, neofobie | konfigurace, hodiny spánku z katalogu | [O] |
| M08 | kapacity paměti a zapomínání | dopočet z dílčích parametrů paměti a učení [N] | [O], čísla OPEN.25 pracovní |
| M09 | typy vazeb, přírůstky, skupina jako kontext | konfigurace, sociálnost z katalogu [N, OBL-7] | [O] |
| M10 | rysy, emoce, strop násobičů | konfigurace a katalog rysů [N, OBL-6] | [O] |
| M11 | zbraně vrozené a nástroje, typy poškození, zranitelnosti | anatomie a katalog [N, ZBR, E1-25], číselný model A5 | [O] |
| M12 | Level, HitPointsMax, HitPointsCurrent, Viability | úroveň jedince, 1k6 za úroveň ze seedu, bonus odolnosti [R, Jan 2026-12-16], vstup velikosti OT-06 | [R] pravidlo, [O] bonus |
| M12 | typical_adult_level | katalog druhu, převodník může navrhnout [N] | [O] |
| M12 | zranění po objektech, vitalita | anatomické řádky | [O] |
| M13 | partner, sezóna, dědičnost | konfigurace, OT-04 | [O] |
| M14 | profil kořisti | dopočet z anatomie a hmotnosti objektů [N, OPEN.39] | [O] |
| M15 | dovednosti, povolání, znalosti | konfigurace a katalog dovedností [N, OPEN.40] | [O] |
| M16 | magie | čeká na rozhodnutí Jana, zda patří do hry | [O] |
| M17 | nosnost, sloty podle anatomie | katalog carrying_capacity_kg a úchop | [O] |
| M18 | záznamy a retence | konfigurace [N, OPEN.45] | [O] |
| M19 | obtížnost ochočení | mix parametrů, domestikovatelnost [N, E1-26] | [O] |
| M20 | profil chovu, plemena | rozsahy druhu posunuté plemenem [N] | [O] |

Cíl C4 je splněný, až žádný řádek nemá zdroj [O] bez rozhodnutí.

## 8. Tabulky jako podklad kódu

Před každým kódem vzniknou tabulky. Ty reprezentují možnosti, návaznosti a seznamy (enumy) a kód se z nich skládá [R, UK-11, Jan 2026-12-17 6:55]. Tabulky se teď navrhují, nevyplňují.

### 8.1 Zásady

1. **Jedna tabulka, jeden zdroj** [N]. Každý údaj má právě jednu zdrojovou tabulku. Z ní se model.json, katalogové JSON a konstanty kódu generují, nebo se proti ní testují. Ruční druhá kopie je zakázaná.
2. **Vrstvené tabulky** [R, Jan 2026-12-17 6:57]. Každá vrstva hierarchie je samostatná tabulka. Každý řádek má sloupce pro další vrstvu:
   - (a) další_vrstva_ref: reference na tabulku další vrstvy, pokud je rozhodnutá,
   - (b) další_vrstva_navrh: návrhy možné další vrstvy, pokud rozhodnutá není,
   - (c) obojí současně: rozhodnutá část a návrhy rozšíření.
   Každý řádek má stav (rozhodnuto, NAVRH, otevrene) a zdroj rozhodnutí (ID z registru).
3. **Presety jsou volitelné pozdější zjednodušení** [R, Jan 2026-12-17 7:01 a 7:03]. Model i katalog musí fungovat bez nich a presety přijdou až v pozdější fázi (F9). Preset je pojmenovaný řádek, nebo vlastní tabulka presetů dané vrstvy, složený z hodnot podřízených vrstev. Odkazuje na tabulky vrstev a validátor ho kontroluje stejně jako ruční skladbu. Druh pak skládá anatomii z presetů a případných přepsání.
   - NÁVRH: preset je jen zkratka při tvorbě katalogu, ne nová úroveň modelu. V katalogu druhu se rozvine na běžnou skladbu s poznámkou, z jakého presetu vznikla.
   - OT-07: má se úprava presetu propsat i do druhů, které už z něj vznikly? Rozhodnuto [R, Jan 2026-12-27 23:36, UK-67]: ne. Preset je jen šablona, při tvorbě nahraje hodnoty do nové konfigurace nového druhu a ty se pak upraví libovolně.
   - Ohlášení rozdílu po úpravě presetu zůstává NÁVRH, Jan ho 2026-12-27 nepotvrdil.
4. **Diagramy z tabulek** [N]. Mermaid diagramy vrstev a vazeb se generují z tabulek skriptem a nikdy se needitují ručně. Neopakuje se tak problém pevně zapsaných seznamů v generuj_anatomii.py. Zvažovaná alternativa je YAML strom. NÁVRH manažera: nepoužít ho, protože se hůř edituje v tabulkovém editoru a hůř se porovnává po řádcích. Jan o tom nerozhodl.
5. **Formát a umístění:** markdown tabulky v konceptu jsou specifikace pro generování kódu [R, UK-49]. Data se ukládají odděleně jako CSV, JSON nebo databáze [R, UK-49]. Rozhodnuto [R, Jan 2026-12-28 00:01, UK-70]: při skládání konceptu smí být podklady v CSV i JSON; hotový kód má adaptér a primárně čte malou lokální databázi, která je jeho zdrojem pravdy. Data z CSV a JSON se do databáze přesunou a dál zůstanou jen jako koncepční data, nanejvýš záloha při ztrátě dat z databáze. Po dokončení databáze se do konceptu může zpětně uložit koncepční kopie databáze z pravé databáze. Google Tabulky slouží jen k ladění [R, UK-48].

6. **Každý blok vede k hodnotě** [R, Jan 2026-12-17 7:05]. Každý řádek tabulky vrstvy, každý blok anatomie i každý preset musí vést k nějaké hodnotě nebo vlastnosti. Každá tabulka vrstvy má sloupec vede_k (NÁVRH názvu) s odkazem na výsledné parametry nebo vlastnosti, ideálně na řádky T-MAT. Mezivrstva smí vést k hodnotě nepřímo přes podřízené vrstvy, ale cesta musí jít dohledat. Validátor hlásí dvě věci:
   - blok bez dopadu, tedy mrtvý řádek, ze kterého nevede cesta k žádné hodnotě,
   - parametr bez zdroje, tedy řádek T-MAT, ke kterému nevede žádný blok ani jiný zdroj.

### 8.2 Co už existuje a jak se to má k sobě

| Zdroj | Co drží | Role po zavedení tabulek [N] |
| --- | --- | --- |
| ecss/model/model.json | vlastnosti, metriky, kotvy, pásma, slovník anatomie | generovaný nebo testovaný proti T-ENUM a T-ANAT |
| ecss/katalog/*.json | druhy, surové hodnoty, anatomie | podklad konceptu a dnešní katalog. Struktura se validuje proti tabulkám vrstev. Podle UK-70 se data přesunou do lokální databáze, kterou hotový kód primárně čte jako zdroj pravdy; JSON pak zůstane jen koncepční data, nanejvýš záloha |
| ecss/odchylky/willage.json | evidované odchylky | zůstává; tvar podle T-ODCH |
| ecss/inventar-parametru.csv a INVENTAR_PARAMETRU.md | 104 skupin parametrů a jejich stav | výchozí podklad pro T-MAT; po převodu historie |
| ecss/export-tabulky/*.csv | export prototypu (15 listů) | snímek pro srovnání kalibrace, ne zdroj |
| Google Tabulky ECSS prototyp a Parametry Org (Jan) | kalibrace, vzorce, 337 řádků parametrů podle souhrnu | nástroj ladění; přístup k nim nemáme, obsah ověřit nejde |
| AdapterTargets.cs | registr cílů adaptéru | generovaný nebo testovaný proti T-MAT |
| ecss/diagramy/*.mmd, generuj_anatomii.py | diagramy a pevně zapsané seznamy | generované z tabulek, pevně zapsané seznamy zanikají |

### 8.3 Katalog navržených tabulek

| ID | Tabulka | Účel | Klíč | Hlavní sloupce | Vazby | Co z ní vznikne |
| --- | --- | --- | --- | --- | --- | --- |
| T-ENUM | uzavřené slovníky | všechny výčty: funkce, úchopy, obrany, štítky, druhy převodu, stavy, prostředí | slovnik + klic | slovnik, klic, popis_cs, stav, zdroj_rozhodnuti, platne_od_verze | cíl odkazů všech tabulek | validace klíčů, konstanty kódu, model.json |
| T-ANAT-* | vrstvy anatomie | skupiny, varianty objektů, entity, varianty entit, parametry entit, orgány (sekce 8.4) | podle vrstvy | viz 8.4 | T-ENUM, mezi sebou | slovník anatomie v model.json, validátor |
| T-PRESET-* | presety vrstev, volitelné, až F9 | rychlá tvorba (humanoidní noha, kopyto, hlavy) | preset_id | preset_id, vrstva, odkazy na řádky vrstev, prepsane hodnoty, stav | T-ANAT-* | rozvinutí do katalogu, test validátorem |
| T-VLAST | vlastnosti a metriky | metriky, jednotky, směr, kotvy, váhy | vlastnost + metrika | vlastnost, metrika, jednotka, smer, normalizace, kotvy, vaha, applies_to | T-PASMO | model.json properties, metrics |
| T-PASMO | škály a pásma | kategorie skóre, stropy, náhled stupňů | skala + od | skala, od, do, nazev, stav | T-VLAST | categories, test konstant |
| T-ZAVIS | návaznosti | parametr na parametr, modul na modul | zdroj + cil | zdroj_typ, zdroj_id, cil_typ, cil_id, druh_vazby (cte, dopocet, validuje), stav | T-MAT, T-VLAST | kontrola grafu závislostí, diagramy |
| T-LAPS | lapsová pravidla | pravidla souvislostí a jejich závažnost | pravidlo_id | pravidlo_id, vstupy, podminka, zavaznost (chyba, varovani), stav, zdroj | T-VLAST, T-ANAT | validátor, testy lapsů |
| T-ROZSAH | možnosti a rozsahy druhu | co se u druhu vybírá při spawnu: min, typická, max, způsob výběru, korelační skupina [R, UK-50] | parametr | parametr, min, typicka, max, typ_vyberu (rozsah, konstanta, varianta), korelacni_skupina, korelacni_faktor, mez_vyjimky, stav | T-MAT | herní rozsahy v balíčku, generátor jedince |
| T-MAT | matice herních parametrů | cíl C4 (sekce 7) | modul + parametr | modul, parametr, konzument, zdroj, pravidlo_prevodu, stav, povinnost, chybi_znamena | T-VLAST, T-ZAVIS | registr adaptéru, kontrola úplnosti |
| T-ODCH | odchylky | evidované herní odchylky | druh + parametr | druh, parametr, druh_odchylky, hodnota, duvod, autor, datum, otisk_zakladu | T-MAT | odchylky/willage.json |
| T-ROZH | registr rozhodnutí | sekce 10 | id | id, zneni, datum, zdroj, stav (plati, nahrazeno), nahrazeno_cim | cíl sloupce zdroj_rozhodnuti | tento dokument, kontrola odkazů |
| T-ORG | odchylky od Organismu | sekce 9 | id | id, organismus_dnes, ecss, zduvodneni, stav, dopad_api, propsani | T-ROZH | plán propsání |

### 8.4 Vzorový řetězec: anatomie

Vrstvy: skupina objektu, varianta objektu, entita, varianta entity, parametry entity, orgány. Řádky níže jsou ukázky z dnešního model.json a katalogu, nejsou úplné.

**T-ANAT-SKUPINA** (klíč skupina)

| skupina | povolene_entity_ref | dalsi_vrstva_ref | dalsi_vrstva_navrh | vede_k | stav | zdroj_rozhodnuti |
| --- | --- | --- | --- | --- | --- | --- |
| hlava | T-ANAT-ENTITA[skupina=hlava] | T-ANAT-VARIANTA-OBJ[skupina=hlava] |  | nepřímo přes entity: smysly M04, útok M11 | rozhodnuto | MIG-D4 |
| trup | T-ANAT-ENTITA[skupina=trup] | T-ANAT-VARIANTA-OBJ[skupina=trup] | segmenty trupu, vnitřní orgány (A2) | vitalita M12, obrana M11 | rozhodnuto + NAVRH | MIG-D4, MIG-D5 |
| koncetina | T-ANAT-ENTITA[skupina=koncetina] | T-ANAT-VARIANTA-OBJ[skupina=koncetina] |  | pohyb M05, útok M11, úchop M17 | rozhodnuto | MIG-D4 |

**T-ANAT-VARIANTA-OBJ** (klíč skupina + varianta)

| skupina | varianta | dalsi_vrstva_ref | dalsi_vrstva_navrh | vede_k | stav | zdroj_rozhodnuti |
| --- | --- | --- | --- | --- | --- | --- |
| koncetina | ruka |  | prsty, dlan jako výchozí entity varianty | úchop M17, M11 | rozhodnuto + NAVRH | MIG-D4 |
| koncetina | kopytova_noha |  | kopyta jako výchozí entita | pohyb M05, útok M11 | rozhodnuto + NAVRH | MIG-D4 |
| ocas | dlouhy |  |  | zatím nic (mrtvý řádek) | rozhodnuto | MIG-D4, MIG-D5 |

**T-ANAT-ENTITA** (klíč entita)

| entita | skupina | dalsi_vrstva_ref | dalsi_vrstva_navrh | vede_k | stav | zdroj_rozhodnuti |
| --- | --- | --- | --- | --- | --- | --- |
| oci | hlava | T-ANAT-VARIANTA-ENT[entita=oci] | T-ANAT-PARAM[entita=oci]: směr, zorný úhel, dosah, koeficienty světla (H1, H4) | M04 VisionRangeM, VisionAngleDeg | rozhodnuto + NAVRH | MIG-D4, H1 |
| usta | hlava |  | příjem potravy odvozený z úst (DM-D8) | M17 volné úchopy, M11 útok | rozhodnuto + NAVRH | MIG-D4 |
| parohy | hlava |  | pohlaví a sezóna (H6) | M11 útok a obrana | rozhodnuto + otevrene | MIG-D4 |

**T-ANAT-VARIANTA-ENT** (klíč entita + varianta)

| entita | varianta | dalsi_vrstva_ref | dalsi_vrstva_navrh | vede_k | stav | zdroj_rozhodnuti |
| --- | --- | --- | --- | --- | --- | --- |
| oci | predni |  | výchozí parametry varianty | zorné pole M04 | rozhodnuto + NAVRH | MIG-D4 |
| oci | bocni |  | výchozí parametry varianty | zorné pole M04 | rozhodnuto + NAVRH | MIG-D4 |
| usi | echolokacni |  | samostatný kanál (H3) | sluch M04 | rozhodnuto + otevrene | MIG-D4, H3 |

**T-ANAT-PARAM** (klíč entita + parametr), dnes jen návrh

| entita | parametr | jednotka | skupina_dat | konzument | dalsi_vrstva_navrh | vede_k | stav |
| --- | --- | --- | --- | --- | --- | --- | --- |
| oci | eye_direction_deg | deg | katalogová | M04 |  | M04 sektory očí | NAVRH |
| oci | eye_range_m | m | katalogová | M04 | koeficienty světla (OBL-2) | M04 VisionRangeM | NAVRH |

**T-ANAT-ORGAN** (vnitřní orgány trupu) je zatím jen návrh další vrstvy trupu (A2), bez řádků.

**Ukázka pravidla vede_k** (sloupec vede_k je v tabulkách výše; zde navíc cesta a presety):

| tabulka | řádek | vede_k | cesta |
| --- | --- | --- | --- |
| T-PRESET-HLAVA | hlava_dravce | funkce utok a smysl; síla kousnutí jako parametr vrozené zbraně [N, ZBR; podle E1-04 je síla skusu mimo první řez, jde o pozdější kandidát; řádek T-MAT M11 zatím otevřený] | nepřímo přes entity usta a zuby |
| T-ANAT-ENTITA | usta (vlk: uchop, utok) | M17 volné úchopy, M11 útok | přímo, funkce entity |
| T-ANAT-ENTITA | oci | M04 VisionRangeM, VisionAngleDeg | dnes přes katalogové metriky vision_range_m a visual_field_deg, s parametry entity přímo (H1) |
| T-ANAT-SKUPINA | trup | vitalita M12, obrana M11 | přímo is_vital a defense_code |
| T-ANAT-VARIANTA-OBJ | ocas dlouhy | zatím nic | mrtvý řádek, validátor ho ohlásí; NÁVRH: rovnováha nebo signalizace podle konzumenta, jinak popisný |

### 8.5 Presety (pozdější fáze, ne jádro)

Presety jsou volitelné a přijdou až po jádru tabulek a katalogu [R, Jan 2026-12-17 7:03]. Příklady budoucích presetů: humanoidní noha, kopyto, hlava ptáka, hlava dravce, hlava býložravce. Ukázka tvaru, bez vyplnění hodnot:

**T-PRESET-OKO** (klíč preset_id)

| preset_id | entita | varianta | count_per_object | parametry | stav |
| --- | --- | --- | --- | --- | --- |
| oci_predni_par | oci | predni | 2 | odkaz na T-ANAT-PARAM, například směr plus minus 35 a úhel 130 [P, příklad ze souhrnu] | NAVRH |
| oci_bocni_par | oci | bocni | 2 | například směr plus minus 70 a úhel 170 [P, příklad ze souhrnu] | NAVRH |

**T-PRESET-KONCETINA** (klíč preset_id)

| preset_id | skupina | varianta | functions | is_vital | entity | stav |
| --- | --- | --- | --- | --- | --- | --- |
| noha_humanoidni | koncetina | noha | pohyb, utok | false | návrh chodidlo | NAVRH |
| kopyto | koncetina | kopytova_noha | pohyb, utok | false | návrh kopyta | NAVRH |

**T-PRESET-HLAVA** (klíč preset_id): hlava_ptaka (zobak), hlava_dravce (usta s uchop a utok, zuby), hlava_bylozravce (usta, oci bocni, případně parohy). Řádky zatím bez hodnot, stav NAVRH.

Do té doby se anatomie druhu zapisuje přímo skladbou objektů a entit, jako dnes v katalogu.

### 8.6 Další oblasti se stejným vrstveným tvarem

| Oblast | Vrstvy |
| --- | --- |
| schopnosti a modifikátory | schopnost, úprava, cílový parametr, podmínka |
| orgány a smysly | orgán, varianta, parametr, koeficient podmínky |
| štítky | štítek, význam, konzumenti (I1) |
| potřeby | potřeba, podpotřeba, sazba, pásmo |
| činnosti | činnost, workflow, krok, cena |
| zbraně a obrana | nositel, zbraň, požadavek, útok, obrana (ZBR) |
| osobnost | rys, temperament, emoce, násobič (OBL-6) |
| sociální chování | sociálnost, vazba, role (OBL-7) |

### 8.7 Konvence pojmenování [N]

- Soubor: ecss/tabulky/T-<OBLAST>-<VRSTVA>.csv, velká písmena v ID, například T-ANAT-ENTITA.csv.
- Sloupce: snake_case bez diakritiky, česky pro řídicí sloupce (stav, zdroj_rozhodnuti, dalsi_vrstva_ref, dalsi_vrstva_navrh). Datové sloupce pojmenované stejně jako pole JSON (count_per_object, is_vital, defense_code).
- Klíče hodnot: snake_case bez diakritiky [R, R2-23].
- Reference: T-ID[sloupec=hodnota], například T-ANAT-ENTITA[skupina=hlava]. Generátor reference rozvine a test ověří, že cíl existuje.
- Stav: rozhodnuto, NAVRH, otevrene. Kombinace se zapisuje se znaménkem plus.
- vede_k: seznam odkazů na řádky T-MAT nebo T-VLAST ve tvaru T-MAT[modul=M04,parametr=VisionRangeM]; povinný sloupec každé tabulky vrstvy a presetu.
- Každá tabulka má hlavičku s verzí a test, že model.json a kód s ní souhlasí.

## 9. Vědomé odchylky od Organismu

ECSS záměrně nereplikuje Organismus [R, UK-10]. Lepší řešení se vedou jako kandidáti na změnu Organismu a propisují se jen po Janově rozhodnutí [R, UK-07].

| ID | Organismus dnes | ECSS | Zdůvodnění | Stav |
| --- | --- | --- | --- | --- |
| K-1 | M12: úroveň 1 až 100, zvířata bez úrovně mají životy podle hmotnosti (RULE.M12.HitPointsAnimals, návrh) | úroveň od 1 pro každý organismus, 1k6 za úroveň | jedno pravidlo pro zvěř, humanoida i fantastického tvora; velikost musí vstoupit jinak (OT-06) | kandidát |
| K-2 | M02: rozměry a hmotnost, části těla jen plánované | vnořené objekty a entity, řádky podle MIG-D1 | nese ztrátu části, úchop, zbraně a kořist | kandidát, typy už v Organismu jsou, žádný modul je nečte |
| K-3 | atributy ve stupních, klíče 1 až 40, bonus do 32 (OPEN.54) | herní škála 1 až 32 s rezervou nahoru [R, UK-13]; zvířecí Inteligence s postfixem A až Z [R, UK-14] | srovnatelná kategorizace, oddělení inteligence zvířat | kandidát, propsat jen po Janově rozhodnutí (UK-07) |
| K-4 | M04: jeden VisionAngleDeg a BinocularAngleDeg | sektory očí vůči ose hlavy | nesymetrie, ztráta oka, více hlav | kandidát, balíček může nést obojí (H1) |
| K-5 | M05: jen pozemní pohyb | tři prostředí pohybu | vydra, sova, ryba bez výjimek | kandidát po katalogu letu a plavání |
| K-6 | M04: VisibilityBase ruční | dopočet z velikosti a anatomie | méně ručního ladění | kandidát |
| K-7 | ruční ReferenceCreatures v testech | generované presety jako jediná cesta | jedna pravda | kandidát, přepnutí je samostatné rozhodnutí |
| K-8 | štítky volné, HasTag na neznámý vrací false | uzavřený katalog štítků (I1, OPEN.51) | překlep nevypne pravidlo | kandidát |
| K-9 | OrganismGenetics prázdný slot, SizeDeviation a AttributeGenes mimo v1 | jedinec ve třech krocích s genetikou (sekce 6) | individualita a dědičnost z dat | kandidát |
| K-10 | M01: RULE.M01.NoTaxonomy, biologická taxonomie se neukládá, stačí druh a OrganismTags | upřesnit na "plná taxonomie se neukládá, hrubá skupina ano"; druh nese jednu hrubou skupinu organismu [R, Jan 2026-12-17 11:26] | hrubé členění stačí pro výchozí typ a koeficienty, plná taxonomie není potřeba | kandidát, uložení štítkem [UK-33] |
| K-11 | M05: let a manévrování jen otevřený bod OPEN.60, Maneuvering mimo první verzi, žádné pole pro let | manévrovatelnost ve vzduchu jako samostatná hodnota létavých tvorů, oddělená od Obratnosti [R, Jan 2026-12-17 11:34, UK-16] | let ve hře potřebuje vlastní hodnotu, Obratnost na zemi ji nenahrazuje | kandidát, až katalog letu (OT-10) |
| K-12 | M12: PAR.M12.hit_points_per_level 1 až 6 (návrh), 1k6 za úroveň (J16-2) | kostka životů za úroveň podle velikostní třídy, A0 1k4 až F 2k10 [N, Jan 2026-12-17 11:53 a 11:54] | velikost vstoupí do životů přímo (OT-06) | kandidát |
| K-13 | M02: SizeClass A0 až E, E je poslední třída | nová třída F nad E pro největší tvory (například drak) [N, Jan 2026-12-17 11:54] | kostka 2k10 potřebuje vlastní třídu | kandidát; meze D do 10 m, E do 30 m, F nad 30 m [UK-40] |
| K-14 | M02: PAR.M02.sizeclass_A0 horní mez 0,25 m a SizeClassRules.FromGameDimensions s mezí 0,25 m | A0 do 0,5 m, A nad 0,5 do 1,5 m [R, Jan 2026-12-17 11:56] | malí tvorové jako zajíc a kočka dostanou kostku 1k4 | stažený [R, Jan 2026-12-17 12:01], hranice zůstává 0,25 m, bez změny Organismu |
| K-15 | M05: P = BaseMobility druhu + 2 × bonus Síly + bonus Obratnosti, z toho násobič rychlosti k (RULE.M05.MobilityK) | paušální základ 10 místo BaseMobility, navíc pohyblivost v letu a při plavání [R, Jan 2026-12-17 12:08 a 12:09] | jeden základ pro všechny druhy, rozdíly z bonusů; rozšíření [NÁVRH, 3.11]: nové sloupce SwimSpeedMS a FlySpeedMS v tabulce druhu T-RYCHLOST-DRUH, k pro let a plavání s vlastním b_ref; aktualizace [R, Jan 2026-12-17 18:41 a 18:48, UK-44 až UK-47]: BaseMobility pro zemi a vlastní základ pro let a plavání, BaseMobility se mění na rychlost P v jednotkách 0,45 m/s, jedinec P druhu × k, rychlosti reálné místo běhu krát 0,6 | kandidát |
| K-16 | M02: Inteligence jako stupeň, IQ Organismus nemá | volitelné IQ v katalogu [R, Jan 2026-12-17 7:44], převod IQ na stupeň v adaptéru podle křivky z 3.2.1 | herní stupeň z reálného IQ, jednotné pravidlo při chybějícím IQ | kandidát |
| K-17 | M02: zvířata mají Inteligenci 1 (laň, zajíc, vlk, M02 ř. 54), postfix není | postfix A až Z podle skóre Inteligence [R, UK-14], mapování uzavřeno [UK-63] | klasifikace kognice zvířat bez změny herního stupně | kandidát |

Postup propsání po Janově rozhodnutí:

1. Záznam v T-ORG se stavem přijato a ID rozhodnutí.
2. Plán řezu v Organismu na vlastní větvi z main, s dopadem na API (zápis v ZASADY_API), goldeny, fingerprinty a výkon.
3. Implementace, nezávislý skeptický audit, merge jen na Janovo slovo.
4. Fingerprinty a goldeny Organismu se mění jen s Janovým souhlasem.

## 10. Registr rozhodnutí

Jen rozhodnutí Jana. Návrhy jsou v sekci 11 a v příslušných řadách. Stav: platí, nahrazeno, upřesněno.

| ID | Znění | Datum | Zdroj | Stav |
| --- | --- | --- | --- | --- |
| J15-1 | ECSS je samostatný projekt ve složce ecss/ | 2026-12-15 | REZ1 0.1 | platí |
| J15-2 | převodník: univerzální skóre, transformace do hodnot hry, eliminace lapsů; výchozí hodnota z logického základu, herně jen drobnosti | 2026-12-15 | REZ1 0.1 | platí |
| J15-3 | do návrhu patří i již definované parametry Organismu | 2026-12-15 | REZ1 0.1 | platí |
| J15-4 | univerzálně bez závazného mapování na stupně, stupně jen náhled pro srovnání s Dračím doupětem | 2026-12-15 | REZ1 0.1, E1-06 | pro herní škálu nahrazeno UK-13; jádro ECSS dál bez stupňů |
| J15-5 | herní systém může vzniknout z ECSS pro humanoidy i zvířata | 2026-12-15 | REZ1 0.1, E1-13 odloženo | platí |
| E1-01 | kotvy 400, 700, 800, 801 až 999, 1000 jako pracovní konvence | 2026-12-15 | REZ1 0.5 | platí |
| E1-05 | vážený průměr, minimální pokrytí 0,6 | 2026-12-15 | REZ1 0.5 | platí |
| E1-10 | hlavní katalog 21 entit | 2026-12-15 | REZ1 0.1 | platí, časování R2-02 |
| E1-14 | země, let a plavání jako samostatné vlastnosti | 2026-12-15 | REZ1 0.1 | platí |
| E1-15 | Inteligence v 10 dílčích parametrech, člověk 430, lidský strop stupeň 18 | 2026-12-15 | REZ1 0.1 | platí |
| E1-16 až E1-22 | podle doporučení plánu (top zástupce Obratnosti před 1C, plavci před 1C, meze odchylek 5 a 15 bodů, náhled 1 až 32, id clovek_lidsky_strop) | 2026-12-15 | REZ1 0.5 | platí |
| E1-28 | zvíře náhledový stupeň 1, bez mozku 0, vyšší jen manuální výjimkou; nejdřív tabulka, potom kód | 2026-12-15 | REZ1 0.6 | platí |
| E1-06, E1-13 | závazná herní škála a herní systém odložené | 2026-12-15 | REZ1 13 | E1-06 nahrazeno UK-13, E1-13 odloženo |
| P1 až P8 | top zástupci a kotva 800, neaplikovatelnost jen u pohybu, presety bez změny povrchu, ověření vzorců prototypu, člověk na lidském stropu, pracovní specialisté, id clovek, zúžení 1A | 2026-12-15 | REZ1 0.4 | platí |
| A1Q1 až A1Q6 | nálezy auditu 1A a 1B (strop skóre, data čichu, generátor, náhled Inteligence, stupeň 0) | 2026-12-15 | REZ1 0.7 | platí |
| R2-01 až R2-13 | rozsah řezu 2 (mimo jiné R2-03 biologie do modelu, herní ladění v Organismu; R2-05 let a plavání po E1-17; R2-07 jen srovnávací test; R2-09 konstanty a AdapterVersion; R2-10 regenerace; R2-11 lapsy jako varování) | 2026-12-15 | REZ2 0 | platí |
| R2-14 | volitelný anatomický profil v Organismu, nové veřejné typy, goldeny beze změny | 2026-12-15 | REZ2 0.1 | platí, typ části nahrazen MIG-D1 |
| R2-15 | 12 typů částí plochého slovníku | 2026-12-15 | REZ2 0.1 | nahrazeno MIG-D4 |
| R2-16 | vitalita jako příznak, obrana jako kód | 2026-12-15 | REZ2 0.1 | platí |
| R2-16b | profil bez vitální části je varování | 2026-12-15 | REZ2 0.1 | upřesněno UK-02 (platí mimo trup) |
| R2-17 | volné části se odvozují | 2026-12-15 | REZ2 0.1 | platí, s R2-27 |
| R2-18 | anatomie rovnou jako pracovní odhad bez čekání na tabulku | 2026-12-15 | REZ2 0.1 | platí |
| R2-19, R2-20 | 2A a 2B na vlastních větvích | 2026-12-15 | REZ2 0.1 | odklon zapsaný v REZ2 (2B na téže větvi na Janův pokyn) |
| R2-21 | v Organismu jsou typ, funkce, úchop a obrana řetězcové klíče | 2026-12-15 | REZ2 0.1 | platí |
| R2-22 | k E1-23 jen poznámka o R2-18 | 2026-12-15 | REZ2 0.1 | platí |
| R2-23 | klíče bez diakritiky | 2026-12-15 | REZ2 0.1 | platí |
| R2-24 | vitalita samostatný příznak, funkce pohyb, uchop, utok, smysl, obrana | 2026-12-15 | REZ2 0.1 | platí |
| R2-25, R2-27 | počet úchopových částí v datech jako strop, volné části jako minimum | 2026-12-15 | REZ2 0.1 | platí, potvrzeno UK-01 |
| R2-26 | 2A se merguje celá | 2026-12-15 | REZ2 0.1 | platí |
| J16-1 | datový model po oblastech, katalog a herní data oddělená, i převod 1:1 je nový herní parametr | 2026-12-16 | DATOVY_MODEL 0.1 | platí |
| J16-2 | každý organismus má úroveň od 1, životy 1k6 za úroveň ze seedu, podlaha 1 | 2026-12-16 | DATOVY_MODEL 2.11 | platí |
| J16-3 | migrace N1 vnořeně v katalogu, herní fáze poslední v rámci N1 | 2026-12-16 | PLAN_MIGRACE úvod | platí pro N1, obecně UK-03 |
| MIG-D1 | řádky s nadřazeným objektem a počtem na objekt, povrch 122 typů | 2026-12-16 | PLAN_MIGRACE 8 | platí |
| MIG-D2 | vlastní větev, merge jen na Janovo slovo | 2026-12-16 | PLAN_MIGRACE 8 | platí |
| MIG-D3 | verze modelu a katalogu o řadu výš, stará verze se odmítne | 2026-12-16 | PLAN_MIGRACE 8 | platí |
| MIG-D4 | uzavřený slovník variant, neznámá varianta je chyba | 2026-12-16 | PLAN_MIGRACE 8 | platí |
| MIG-D5 | trup vitální s obranou podle druhu, pracovní ocasy | 2026-12-16 | PLAN_MIGRACE 8 | platí |
| MIG-D6 | starý plochý tvar se odmítne, bez duálního parseru | 2026-12-16 | PLAN_MIGRACE 8 | platí |
| MIG-D7 | profil bez trupu je chyba, výjimka no_trunk | 2026-12-16 | PLAN_MIGRACE 8 | platí, potvrzeno UK-02 |
| UK-01 | deklarovaný počet úchopu zůstává strop; DM-D5 a A10 zamítnuty | 2026-12-17 6:50 | Jan | platí |
| UK-02 | MIG-D7 pro trup (chyba), R2-16b pro ostatní vitální části (varování) | 2026-12-17 6:50 | Jan | platí |
| UK-03 | herní převod průběžně s prvním konzumentem, na konci sjednotit | 2026-12-17 6:50 | Jan | platí |
| UK-04 | jedinec vzniká ve hře ze seedu z rozsahů v herním balíčku | 2026-12-17 6:50 | Jan | platí |
| UK-05 | herní škálu atributů rozhodnout před definicí převodu; DM-D10 je jen kandidát | 2026-12-17 6:50 | Jan | splněno UK-13 |
| UK-06 | flee_safe_distance_m z katalogu do konfigurace Organismu nebo odchylek | 2026-12-17 6:50 | Jan | platí, způsob rozhodnut [R, Jan 2026-12-27 23:08, UK-65]: konfigurace Organismu M06 |
| UK-07 | lepší řešení ECSS jako kandidáti na změnu Organismu, propsat jen po rozhodnutí | 2026-12-17 6:50 | Jan | platí |
| UK-08 | ucelený koncept jako jediný zdroj pravdy | 2026-12-17 6:50 | Jan | platí |
| UK-09 | jedinec ve třech krocích (druh, výběr ze seedu, genetika), genetika uvnitř rozsahu, výjimka mutací, potomek z genů rodičů | 2026-12-17 6:50, 6:53 | Jan | platí |
| UK-10 | ECSS záměrně nereplikuje Organismus | 2026-12-17 6:34 | Jan | platí |
| UK-11 | před kódem tabulky možností, návazností a enumů; vrstvené tabulky; presety jako pozdější volitelné zjednodušení; každý blok vede k hodnotě (vede_k) | 2026-12-17 6:55 až 7:05 | Jan | platí, formát OT-08 |
| UK-12 | čtyři cíle ECSS | 2026-12-17 | Jan | platí |
| UK-13 | herní škála je 1 až 32, nahoru zůstává rezerva; DM-D10 přijato | 2026-12-17 7:35 až 7:37 | Jan | platí |
| UK-14 | Inteligence: myslící humanoidi herně 1 až 18 (lidský strop 18), 19 až 32 smyšlené bytosti (draci, elfové a podobně); zvířata herně vždy 1, pokud není definováno jinak, klasifikace stejnou stupnicí a index jako postfix A až Z | 2026-12-17 7:35 až 7:37 | Jan | platí; postfix rozšířen na všechny tvory UK-25, úsek písmen UK-24 |
| UK-15 | druh nese jednu hrubou skupinu organismu (ptáci, hlodavci, kočkovití, psovití atd.), plná taxonomie se neukládá | 2026-12-17 11:26 | Jan | platí; uložení štítkem skupina_ (UK-33) |
| UK-16 | manévrovatelnost ve vzduchu je samostatná hodnota u létavých tvorů, oddělená od Obratnosti na zemi; kouzlem nebo efektem ji může dočasně získat kdokoli | 2026-12-17 11:34 | Jan | platí |
| UK-17 | manévrovatelnost 0 znamená, že tvor nelétá; Obratnost má škálu 0 až 32, kde 0 je prakticky nehybný objekt (přisedlí tvorové: korál, houba, přisedlý mlž); křivka obratnosti dál ořezává na 1 pro vše, co se aspoň trochu pohybuje | 2026-12-17 11:40 | Jan | platí |
| UK-18 | podskupina "přisedlý nebo pomalý" v T-POHYB-ORG se dělí na "pomalý" (násobič 0,70, obratnost aspoň 1) a "přisedlý" (obratnost pevně 0, násobič se neuplatní, manévrovatelnost 0) | 2026-12-17 11:41 | Jan | platí |
| UK-19 | velikostní třída A0 je do 0,5 m (dosud M02 0,25 m), A nad 0,5 do 1,5 m | 2026-12-17 11:56 | Jan | zrušeno [R, Jan 2026-12-17 12:01], nahrazeno UK-21 |
| UK-74 | klasické zaokrouhlení fyzického postihu mláděte: 4 a méně dolů, od 5 nahoru, na celé číslo; potom minimum 1 | 2026-12-28 02:20 | Jan | platí |
| UK-73 | mládě se bere od narození nebo vylíhnutí, nejnižší stupeň je novorozenec; doba do dospělosti se u každého druhu rozdělí rovnoměrně a s ní rovnoměrně opravné postihy; novorozenec začíná na 1/4, minimum 1; malá velikost po narození se ignoruje | 2026-12-28 02:18 | Jan | platí, nahrazuje úvahu o 1/2 |
| UK-72 | opravné postihy mláďat jsou jen fyzické, nezávislé na úrovni a zkušenostech; fyzické postihy mají 4 stupně rozdělené do doby, než jsou dospělí | 2026-12-28 02:10 | Jan | platí |
| UK-71 | R-13 a): autonomie je odvozená hodnota, ne ručně zapsaný parametr. Pravidlo odvození zůstává NÁVRH | 2026-12-28 00:17 | Jan | platí, pravidlo neuzavřeno |
| UK-70 | OT-38: při skládání konceptu smí být podklady v CSV i JSON. Hotový kód má adaptér a primárně čte malou lokální databázi, která je jeho zdrojem pravdy, ne JSON a CSV. Data z CSV a JSON se do databáze přesunou a dál zůstanou jen jako koncepční data, která kód nepoužívá, nanejvýš pro případ ztráty dat z databáze. Po dokončení databáze se do konceptu může zpětně uložit koncepční kopie databáze z pravé databáze | 2026-12-28 00:01 | Jan | platí |
| UK-69 | OT-10 a): katalog letu a plavání se doplní před rozšířením M05, ne až spolu s M05 (DM-D9) | 2026-12-27 23:45 | Jan | platí |
| UK-68 | OT-09 a): DM-D1, DM-D2, DM-D6 a DM-D8 se formálně uzavírají jako naplněné MIG-D4 a R2-24 | 2026-12-27 23:44 | Jan | platí |
| UK-67 | OT-07 a): preset je jen šablona. Při tvorbě nahraje hodnoty do nové konfigurace nového druhu a ty se pak upraví libovolně. Pozdější úprava presetu už vytvořené druhy nemění. Preset nedefinuje druh, ale skladbu, například zadní nohy kopytnatce, malá křídla nebo blanitá křídla; kůň může být jen vzor pro nový druh | 2026-12-27 23:36 | Jan | platí |
| UK-66 | OT-05 b): chobot je entita hlavy, stejně jako parohy, rohy a zobák; je to de facto nos s parametry podobnými chapadlu a s čichovým a dalším ústrojím. Ztráta hlavy znamená, že se hlava oddělí od zbytku těla a všechny entity na hlavě zůstávají součástí hlavy, pokud nejsou oddělené. Samotný chobot lze ztratit a hlava zůstane | 2026-12-27 23:20 | Jan | platí |
| UK-65 | OT-02 a): flee_safe_distance_m se z katalogu přesune do konfigurace Organismu M06, ne do odchylky adaptéru; je to herní ladění bez biologického základu | 2026-12-27 23:08 | Jan | platí |
| UK-64 | OT-04: dědičnost u potomka druhů, které ve hře projdou pářením. Číselná hodnota: základ potomka je náhodný bod mezi výslednými hodnotami obou rodičů, na něj se přičte individuální náhodná korekce (genetika jedince) a výsledek se prozatím ořízne na rozsah druhu. Výčtový typ potomek zdědí od jednoho z rodičů. Schopnost navíc, kterou má jeden rodič, potomek zdědí s pravděpodobností 50/50. Pokud má každý rodič jinou schopnost nad rámec druhu, každá z nich má 50 % šanci, že ji potomek zdědí [R, Jan 2026-12-27 23:03, UK-64]. Pokud mají stejnou schopnost navíc oba rodiče, jsou dva nezávislé pokusy o zdědění, jeden od každého rodiče, každý s 50 %; schopnost se nesčítá, jen je víc pokusů na její získání [R, Jan 2026-12-27 23:05, UK-64]. U jedinců bez páření ve hře se použijí základní hodnoty a nastavení druhu. Křížení různých druhů je odložené |
| UK-63 | OT-13 uzavřen jako rozhodnutý dřívějšími rozhodnutími: písmena A až Z se odvozují ze skóre Inteligence ECSS, 26 stejně širokých tříd na úseku 0 až 1000 po 38,46 bodu (UK-24), písmeno z průměru 7 indexů mimo myšlení (UK-26, UK-27), písmeno jen porovnání bez herního účinku (UK-23); zastaralý návrh úseku 0 až 430 v řádku OT-13 nahrazen | 2026-12-27 22:05 | Jan | platí |
| UK-62 | OT-12: přijato pořadí skládání modifikátorů ze sekce 3.4 (vrstvy základ druhu, genetika jedince, odchylky, schopnosti, stav instance, podmínky situace; uvnitř vrstvy přičtení, násobení, přepis; shoda priorit podle ordinálního id; ořez až na konci; kompilace při spawnu). Vrstvy 1 až 4 tvoří výchozí hodnotu instance v defaultním stavu, vrstvy 5 a 6 jsou dočasné efekty | 2026-12-27 22:03 | Jan | platí |
| UK-61 | OT-27 a): Síla a Obratnost jedince se losují v rozsahu druhu zapsaném jako min, typická, max, šířka podle druhu, zvonovitě kolem typické hodnoty, korelace přes korelační skupinu (UK-50, UK-51) | 2026-12-27 21:39 | Jan | platí |
| UK-60 | výpočet Odolnosti používá vážený geometrický průměr s vahou houževnatosti 2/3 a vytrvalosti 1/3; zbytek odchylky (např. hlemýžď na kotvě 1) řeší koeficient skupiny (OT-40 b, upřesňuje UK-37) | 2026-12-17 19:54 | Jan | platí |
| UK-59 | strop škály Odolnosti 32 mají jen fantastičtí tvorové (drak a podobní); reálná zvířata končí kolem 20 | 2026-12-17 19:15 | Jan | platí |
| UK-58 | kotvy Odolnosti: člověk 12 (běžné maximum 16, extrém 18), hlemýžď 1, zajíc 7, vlk 40 kg 16, želva suchozemská 16, slon 18 (OT-19 b, plní UK-38) | 2026-12-17 19:15 | Jan | platí |
| UK-57 | úroveň dospělého zvířete se zapisuje u druhu jako rozsah v T-ROZSAH (min, typická, max) a jedinec se losuje podle UK-51 (OT-39 b) | 2026-12-17 19:12 | Jan | platí |
| UK-56 | úroveň dospělého zvířete se u druhu stanovuje ručně, neodvozuje se (z hmotnosti ani jinak); RULE.M12.HitPointsAnimals tím padá jako kandidát na změnu Organismu (OT-39) | 2026-12-17 19:12 | Jan | platí |
| UK-55 | OT-06 uzavřen: velikost vstupuje do životů kostkou za úroveň podle velikostní třídy (A0 1k4 až F 2k10) a k ní bonus Odolnosti podle UK-39 až UK-41; typická úroveň zvířat je samostatný bod OT-39 | 2026-12-17 19:10 | Jan | platí |
| UK-54 | štítek hrozba se neuvádí ručně, odvozuje se z účinné Nebezpečnosti (po přepisu herním nastavením); práh NÁVRH: od High výš; v katalogu je označen jako odvozený a ruční zápis u druhu je chyba načtení | 2026-12-17 19:09 | Jan | platí, práh otevřený |
| UK-53 | Nebezpečnost (Danger) a Vzácnost (Rarity) mají výchozí hodnotu u druhu, herní nastavení (balíček světa) ji může přepsat | 2026-12-17 19:09 | Jan | platí |
| UK-52 | všechny štítky druhu jsou z uzavřeného katalogu štítků; druh s neznámým štítkem se nenačte (dnes volné štítky zrušeny) | 2026-12-17 19:09 | Jan | platí |
| UK-51 | způsob losování určuje každý parametr v T-ROZSAH (typ_vyberu); u číselných parametrů je výchozí zvonovité rozdělení kolem typické hodnoty oříznuté na min a max, výčty se losují s váhami; korelační skupina posouvá související hodnoty stejným směrem | 2026-12-17 19:06 | Jan | platí |
| UK-50 | rozsah hodnoty druhu se zapisuje jako min, typická hodnota a max, se způsobem výběru a korelační skupinou (OT-03 a); průměr a rozptyl zamítnuto | 2026-12-17 19:05 | Jan | platí |
| UK-49 | markdown tabulky v konceptu jsou jen specifikace pro generování kódu; data se ukládají odděleně jako CSV, JSON nebo databáze, konkrétní volba je otevřená (OT-38) | 2026-12-17 18:56 | Jan | platí, upřesňuje UK-48; volbu rozhodl [R, Jan 2026-12-28 00:01, UK-70] |
| UK-48 | zdrojem pravdy pro tabulky jsou CSV v ecss/tabulky/, Google Tabulky slouží jen k ladění (OT-08 a) | 2026-12-17 18:54 | Jan | platí jen pro ladicí CSV, upřesněno UK-49 |
| UK-47 | pohyblivost P je přímo rychlost v herních jednotkách 1 P = 0,45 m/s (PAR), použitelná rovnou v Godotu pro pohyb; druh má P z reálné rychlosti, jedinec P = P druhu × k; převod P na stupně se doplní později (varianta A, řeší rozpor OT-25 b a OT-26 b) | 2026-12-17 18:48 | Jan | platí |
| UK-46 | rychlosti druhů jsou reálné, ne herní; Organismus M05 (běh krát 0,6) se přepočítá na reálné rychlosti (OT-29 b), kandidát na změnu Organismu K-15 | 2026-12-17 18:41 | Jan | platí |
| UK-45 | k pro let a plavání se počítá s Janovými váhami (let 2 × bonus Obratnosti + 1 × bonus Síly, plavání bonus Síly + bonus Obratnosti) a vlastním b_ref (OT-26 b) | 2026-12-17 18:41 | Jan | platí |
| UK-44 | základ P: po zemi BaseMobility druhu, pro let a plavání vlastní základ druhu (OT-24 b, OT-28 a) | 2026-12-17 18:41 | Jan | platí |
| UK-43 | pohyblivost v letu se počítá s Obratností, ne s manévrovatelností (OT-23 a) | 2026-12-17 18:41 | Jan | platí |
| UK-42 | u ptáků se pro velikostní třídu počítá celková délka od zobáku po konec ocasu (bez křídel podle UK-20) | 2026-12-17 18:32 | Jan | platí |
| UK-41 | třída A zůstává 0,25 až 1,5 m s kostkou 1k6; rozdíl mezi malými tvory (zajíc, havran, kočka, vlk) dělá Odolnost; třídy jsou PAR a lze je doladit (OT-22 a) | 2026-12-17 18:32 | Jan | platí |
| UK-40 | meze tříd: D nad 3 do 10 m, E nad 10 do 30 m, F nad 30 m; kandidát na změnu Organismu (provizorium D do 20 m, SizeClass končí E, K-13) (OT-21) | 2026-12-17 18:32 | Jan | platí |
| UK-39 | životy za úroveň = hod kostkou třídy + bonus Odolnosti (RULE.M02.Bonus), nejméně 1 za úroveň (OT-20 a) | 2026-12-17 18:32 | Jan | platí |
| UK-38 | kotvy Odolnosti určí Jan jako kvalifikovaný odhad; pracovní kotvy manažera v sekci 3.9 platí jen do jejich dodání (OT-19 b) | 2026-12-17 18:28 | Jan | splněno UK-58 |
| UK-37 | Odolnost se počítá jako složený index ODO-N1 (vytrvalost a odolnost proti poškození, geometrický průměr, koeficient skupiny a opravný koeficient tvora); později případně dvě složky podle ODO-N3 (OT-18) | 2026-12-17 18:28 | Jan | platí |
| UK-36 | Odolnost má škálu 0 až 32; 0 = tvor bez vlastní odolnosti, který zanikne při malém poškození nebo zátěži; živé tvory s odolností křivka ořezává na 1 (OT-17); kandidát na sjednocení rozporu v Organismu ROZHODNUTI ř. 179 | 2026-12-17 18:28 | Jan | platí |
| UK-35 | manévrovatelnost tvora bez letu při dočasném efektu: pevná hodnota z efektu; odvození z Obratnosti a hmotnosti s postihem jen když to efekt výslovně uvádí; po skončení efektu zpět 0 (OT-16) | 2026-12-17 18:00 | Jan | platí |
| UK-34 | skupiny jsou dvouúrovňové (hrubá skupina organismu a podskupina pohybu), podskupina přepíše jen své sloupce (varianta A); fiktivní hybrid (Pegas) smí mít druhou hrubou skupinu s průměrem koeficientů, výchozí váhy 0,5 a 0,5, jen u druhu označeného jako hybrid s důvodem (OT-15) | 2026-12-17 18:00 | Jan | platí |
| UK-33 | hrubá skupina se ukládá jako vyhrazený štítek s předponou skupina_ v OrganismTags v uzavřeném katalogu štítků, validace právě jednoho štítku skupiny; podskupina pohybu nejvýš jeden štítek pohyb_, povolená dvojice podle T-POHYB-ORG (OT-14) | 2026-12-17 18:00 | Jan | platí |
| UK-32 | převodní křivka IQ na stupeň je varianta (b): IQ 100 = stupeň 12 přesně, nad 100 je 1 stupeň = 8,33 IQ (do 150 = 18 a dál), pod 100 je 1 stupeň = 8,0 IQ (do 20 = 2); zaokrouhlení na celé, poloviny nahoru | 2026-12-17 17:54 | Jan | platí |
| UK-31 | IQ chybí: IQ ekvivalent se spočte lineárně z průměru indexů myšlení (abstraktní uvažování, řešení problémů, plánování), průměr 100 = IQ 100 (OT-33 a) | 2026-12-17 17:53 | Jan | platí |
| UK-30 | IQ nad 150 pokračuje křivkou nad lidský strop do stupňů 19 až 32, neořezává se na 18 (OT-31 a) | 2026-12-17 17:53 | Jan | platí |
| UK-29 | kotvy Inteligence: stupeň 18 = IQ 150, stupeň 2 = IQ 20 (OT-30) | 2026-12-17 17:53 | Jan | platí |
| UK-28 | havran a vrána mají v katalogu volitelné IQ 20 [odhad], herní stupeň 2 | 2026-12-17 13:39 a 13:46 | Jan | platí |
| UK-27 | písmeno Inteligence je prostý průměr 7 indexů včetně používání nástrojů (delfín J, člověk K); zvíře s vyšším myšlením se zadá volitelným IQ v katalogu, šimpanz IQ 20 až 25 [odhad], ne ručním stupněm | 2026-12-17 13:39 | Jan | platí |
| UK-26 | rozdělení indexů Inteligence: číslo z abstraktního uvažování, řešení problémů a plánování, písmeno z průměru zbylých 7 indexů (vnímání a pozornost, paměť, učení, sociální komunikace, vztahy a vazby, prostorové uvažování, používání nástrojů); zvířata mají číslo 1, výjimky přes IQ v katalogu (UK-27) | 2026-12-17 13:36 | Jan | platí, výpočet písmene UK-27 |
| UK-25 | INT-N1 přijat: postfix A až Z mají všechny tvory, číslo je myšlení lidského typu (IQ), písmeno ostatní kognitivní schopnosti; upravuje UK-14, kde postfix měla jen zvířata | 2026-12-17 13:19 a 13:32 | Jan | platí, rozdělení indexů UK-26 |
| UK-24 | písmena A až Z se rozkládají na celou škálu skóre Inteligence 0 až 1000, šířka třídy 38,46, průměrný člověk L | 2026-12-17 13:25 | Jan | platí |
| UK-23 | písmeno Inteligence zatím nemá herní účinek, slouží jen k porovnání; zvíře smí mít vyšší písmeno než člověk při nižším čísle; úsek písmen se proto rozšiřuje nad skóre člověka | 2026-12-17 13:23 a 13:24 | Jan | platí, úsek UK-24 |
| UK-22 | klasifikace zvířat A až Z se odvozuje ze skóre Inteligence ECSS (0 až 1000, průměrný člověk 430); 26 písmen se rozloží na úsek 0 až 430 | 2026-12-17 13:11 a 13:15 | Jan | základ ze skóre platí; úsek 0 až 430 nahrazen rozšířením podle UK-23 |
| UK-21 | hranice A0 se vrací na 0,25 m jako v M02, A nad 0,25 do 1,5 m; A0 je pro opravdu drobné tvory | 2026-12-17 12:01 | Jan | platí |
| UK-20 | u ptáků a obecně létavců se pro velikostní třídu bere rozměr těla bez křídel, rozpětí se nezapočítává | 2026-12-17 12:00 | Jan | platí |

Zpracované body bez samostatného rozhodnutí: H1 a H5 (směr zapsaný v DATOVY_MODEL), A1 a OBL-1 (provedené migrací N1). DM-D1, DM-D2, DM-D6 a DM-D8 jsou fakticky naplněné MIG-D4 a R2-24. Formálně jsou uzavřené [R, Jan 2026-12-27 23:44, UK-68].

## 11. Otevřené body

Body k rozhodnutí Jana, každý s NÁVRHem. Ostatní otevřené body řad (I3 až I8, A2 až A9, H2 až H4, OBL-2 až OBL-7, DM-D4, DM-D7, DM-D9, ZBR-01 až ZBR-06, E1-02 až E1-04, E1-07 až E1-09, E1-11, E1-12, E1-23 až E1-27, E1-29 až E1-36) zůstávají otevřené ve svých dokumentech a do T-ROZH se zapíšou jako otevrene.

| ID | Bod | Varianty | NÁVRH | Blokuje |
| --- | --- | --- | --- | --- |
| OT-01 | herní škála atributů | rozhodnuto UK-13: 1 až 32 s rezervou nahoru | | uzavřeno |
| OT-13 | mapování písmen A až Z na skóre Inteligence zvířat (úsek 0 až 1000 rozhodnut [R, Jan 2026-12-17 13:25, UK-24], stejně široké třídy šířky 38,46) | a) 26 stejně širokých tříd na zvoleném úseku škály skóre, b) třídy podle pásem skóre s hranicemi v tabulce, c) ekvivalent IQ zvířete převedený na stupeň, d) pořadí druhů bez skóre | uzavřeno [R, Jan 2026-12-27 22:05, UK-63]: a), varianta (A), úsek 0 až 1000, šířka 38,46 [UK-24]; písmeno z průměru 7 indexů [UK-26, UK-27], jen porovnání [UK-23]; tvar zápisu stupeň a písmeno, například 13K | F1, převod Inteligence |
| OT-02 | kam flee_safe_distance_m | a) konfigurace Organismu M06, b) odchylka adaptéru | rozhodnuto [R, Jan 2026-12-27 23:08, UK-65]: a), konfigurace Organismu M06; je to herní ladění bez biologického základu (R2-03) | F0 |
| OT-03 | tvar herních rozsahů a konstant | a) min, typická, max, způsob výběru a korelační skupina, b) průměr a rozptyl | rozhodnuto [R, Jan 2026-12-17 19:05, UK-50]: a); losování [R, Jan 2026-12-17 19:06, UK-51]: podle parametru, u čísel výchozí zvonovitě kolem typické, oříznuto na min a max | F3, spawn |
| OT-04 | dědičnost kroku 2 u potomka | a) střed mezi rodiči a odchylka, b) náhodně jeden z rodičů po parametrech | rozhodnuto [R, Jan 2026-12-27 23:00, UK-64]: základ potomka je náhodný bod mezi hodnotami rodičů plus individuální náhodná korekce, prozatím ořez rozsahem druhu; výčty od jednoho z rodičů; schopnost navíc jednoho rodiče 50/50; když má každý rodič jinou schopnost nad rámec druhu, každá má 50 % [R, Jan 2026-12-27 23:03]; stejná schopnost u obou rodičů znamená dva nezávislé pokusy po 50 %, bez sčítání [R, Jan 2026-12-27 23:05]; jen druhy s pářením ve hře; křížení různých druhů odloženo | F3, M13, M20 |
| OT-05 | chobot (dříve DM-D3, H6, A9) | a) varianta chapadla s úchopem chobot, b) entita hlavy | rozhodnuto [R, Jan 2026-12-27 23:20, UK-66]: b), entita hlavy; ztráta hlavy oddělí hlavu i s jejími entitami, pokud nejsou oddělené; samotný chobot lze ztratit a hlava zůstane | nový slovník |
| OT-06 | jak vstupuje velikost do životů | a) bonus nebo násobič podle velikostní třídy, b) jen typickou úrovní dospělého | uzavřeno [R, Jan 2026-12-17 19:10, UK-55]: a) ve formě kostky za úroveň podle velikostní třídy (A0 1k4 až F 2k10) s bonusem Odolnosti (UK-39 až UK-41); typická úroveň zvířat přesunuta do OT-39 | M12 |
| OT-07 | úprava presetu a existující druhy | a) nemění je, b) propíše se | rozhodnuto [R, Jan 2026-12-27 23:36, UK-67]: a), preset je jen šablona a nahraje hodnoty do nové konfigurace nového druhu; ohlášení rozdílu zůstává NÁVRH | F9 |
| OT-08 | formát a umístění tabulek | a) CSV v ecss/tabulky/ jako zdroj, Google Tabulky jen ladění, b) Google Tabulky jako zdroj s exportem | rozhodnuto [R, Jan 2026-12-17 18:54, UK-48]: a) | F1 |
| OT-09 | formální uzavření DM-D1, DM-D2, DM-D6, DM-D8 | a) uzavřít jako naplněné MIG-D4 a R2-24, b) nechat otevřené | rozhodnuto [R, Jan 2026-12-27 23:44, UK-68]: a), uzavřít jako naplněné MIG-D4 a R2-24 | registr |
| OT-10 | pořadí katalogu letu a plavání (DM-D9) | a) katalog před rozšířením M05, b) až s M05 | rozhodnuto [R, Jan 2026-12-27 23:45, UK-69]: a), katalog před rozšířením M05; R2-05 je splněné pořadím řezu 2 a E1-17 | F6 |
| OT-11 | štítky a herní nastavení (I1, I2) | a) uzavřený katalog štítků, Danger a Rarity herní nastavení, hrozba vypadne nebo se odvodí, b) dnešní volné štítky | rozhodnuto [R, Jan 2026-12-17 19:09, UK-52 až UK-54]: uzavřený katalog pro všechny štítky; Danger a Rarity výchozí u druhu s přepisem v herním nastavení; hrozba odvozená z Nebezpečnosti, práh NÁVRH od High | M04, M06 |
| OT-12 | pořadí skládání modifikátorů (OBL-3) | NÁVRH v sekci 3.4 | rozhodnuto [R, Jan 2026-12-27 22:03, UK-62]: přijmout 3.4; vrstvy 1 až 4 jsou výchozí stav instance, vrstvy 5 a 6 dočasné efekty | schopnosti |
| OT-14 | způsob uložení hrubé skupiny organismu (UK-15) | a) nové pole druhu, b) vyhrazený štítek OrganismTags | rozhodnuto [R, Jan 2026-12-17 18:00, UK-33]: b), štítek s předponou skupina_ v uzavřeném katalogu štítků, validace právě jednoho štítku skupiny; navíc nejvýš jeden štítek podskupiny pohybu pohyb_, povolená dvojice podle T-POHYB-ORG | K-10, T-SKUPINA-ORG |
| OT-15 | volba skládání dvou úrovní skupin | a) dvě úrovně, podskupina přepíše jen své sloupce, b) více skupin a průměr koeficientů, c) více skupin a přepis podle priority | rozhodnuto [R, Jan 2026-12-17 18:00, UK-34]: a), varianta A, pro fiktivní hybridy (Pegas) výjimka druhé hrubé skupiny s průměrem jako v B | T-SKUPINA-ORG, T-POHYB-ORG |
| OT-16 | manévrovatelnost při dočasném efektu u tvora bez letu (bez efektu má 0 = nelétá, UK-17) | a) pevná hodnota z efektu, b) odvození z Obratnosti a hmotnosti s postihem | rozhodnuto [R, Jan 2026-12-17 18:00, UK-35]: a) pevná hodnota z efektu; b) jen když to efekt výslovně uvádí | sekce 3.8, K-11 |
| OT-17 | co konkrétně znamená Odolnost 0 (NÁVRH: tvor bez vlastní odolnosti, zanikne při malém poškození nebo zátěži) | a) 0 až 32 s tímto významem, b) 1 až 32 bez nuly; souvisí s rozporem v ROZHODNUTI ř. 179 (minimum 0 pro všechny atributy proti upřesnění, že 0 je jen u inteligence) | rozhodnuto [R, Jan 2026-12-17 18:28, UK-36]: a) | sekce 3.9, TD-38 |
| OT-18 | volba cesty výpočtu Odolnosti | a) ODO-N1 složený index, b) ODO-N2 hmotnost a stavba těla, c) ODO-N3 dvě složky odděleně | rozhodnuto [R, Jan 2026-12-17 18:28, UK-37]: a), později případně ODO-N3 | sekce 3.9, TD-38 |
| OT-19 | kotvy Odolnosti | a) kotvy NÁVRH z příkladu v sekci 3.9, b) kotvy od Jana jako u obratnosti | rozhodnuto [R, Jan 2026-12-17 18:28, UK-38]: b); kotvy dodány [R, Jan 2026-12-17 19:15, UK-58, UK-59]; sladění výpočtu rozhodnuto [UK-60] | sekce 3.9, TD-38 |
| OT-20 | jak se k životům podle velikosti přidá Odolnost | a) bonus Odolnosti za každou úroveň, nejméně 1 za úroveň, b) bonus jen jednou, c) násobek podle Odolnosti | rozhodnuto [R, Jan 2026-12-17 18:32, UK-39]: a) | M12, sekce 3.10 |
| OT-21 | hranice tříd D, E a F | a) potvrdit provizorium D do 20 m a E nad 20 m a určit mez F, b) jiné meze | rozhodnuto [R, Jan 2026-12-17 18:32, UK-40]: D do 10 m, E do 30 m, F nad 30 m | M02, K-13 |
| OT-22 | s hranicí A0 0,25 m (Jan 12:01) je v A0 jen hlemýžď; zajíc, havran, kočka a vlk mají stejnou třídu A a kostku 1k6, protože A sahá od 0,25 do 1,5 m. Dále: počítá se u ptáků ocas (NÁVRH ano) | a) ponechat a rozdíl řešit Odolností, b) rozdělit třídu A, c) jiný vstup velikosti | rozhodnuto [R, Jan 2026-12-17 18:32, UK-41 a UK-42]: a) ponechat, rozdíl dělá Odolnost; ocas u ptáků se počítá | M12, OT-06 |
| OT-23 | pohyblivost v letu: Obratnost, nebo manévrovatelnost | a) Obratnost, jak řekl Jan (12:08), b) manévrovatelnost z 3.8 (UK-16) jako alternativa | rozhodnuto [R, Jan 2026-12-17 18:41, UK-43]: a) Obratnost | sekce 3.11 |
| OT-24 | základ 10 u plavání a letu | a) stejný základ 10 jako na zemi, b) vlastní základ pro let a plavání | rozhodnuto [R, Jan 2026-12-17 18:41, UK-44]: b) vlastní základ pro let a plavání | sekce 3.11 |
| OT-25 | význam výsledku pohyblivosti a převod na rychlost; dolní mez | a) stupeň jako P v M05 a z něj násobič k, b) přímo rychlost | rozhodnuto [R, Jan 2026-12-17 18:41, OT-25 b a [R, Jan 2026-12-17 18:48, UK-47]: pohyblivost je přímo rychlost (varianta A), jedinec P druhu × k, takže P nevychází záporně; převod na stupně později | M05, sekce 3.11 |
| OT-26 | k pro let a plavání | a) stejné k jako na zemi (zemní váhy), b) k s Janovými váhami (let 2O+1S, plavání S+O) a vlastním b_ref | rozhodnuto [R, Jan 2026-12-17 18:41, UK-45]: b) | sekce 3.11 |
| OT-27 | rozsah losování Síly a Obratnosti druhu ze seedu a korelace | a) rozsah kolem typických stupňů, šířka podle druhu, b) společná šířka pro všechny druhy | rozhodnuto [R, Jan 2026-12-27 21:39, UK-61]: a), Síla a Obratnost se losují podle UK-50 a UK-51 (min, typická, max podle druhu, zvonovitě kolem typické, korelační skupina); kostkový rozsah je samostatný NÁVRH KOST-N1 | sekce 3.11, sekce 6 |
| OT-28 | základ P při relativním srovnání | a) BaseMobility druhu jako dnes, b) paušál 10 | rozhodnuto [R, Jan 2026-12-17 18:41, UK-44]: a) BaseMobility druhu pro zemi | sekce 3.11 |
| OT-29 | měřítko rychlostí druhu | a) herní rychlosti jako v M05 (běh krát 0,6), b) reálné rychlosti | rozhodnuto [R, Jan 2026-12-17 18:41, UK-46]: b) reálné rychlosti, M05 přepočítat | sekce 3.11 |
| OT-30 | IQ hodnoty kotev Inteligence | stupeň 18: IQ 140, 150 nebo 160; stupeň 2: IQ 20 nebo 25 | rozhodnuto [R, Jan 2026-12-17 17:53, UK-29]: 150 a 20 | sekce 3.2.1 |
| OT-31 | IQ nad 160 a stupně nad 18 u lidí | a) pokračovat křivkou do 19 až 32, b) oříznout na lidský strop 18 | rozhodnuto [R, Jan 2026-12-17 17:53, UK-30]: a) pokračovat do 19 až 32 | sekce 3.2.1, UK-14 |
| OT-32 | vztah stupně 1 zvířat a písmene k lidské škále | a) písmeno je jen klasifikace uvnitř zvířat, b) písmeno odpovídá stupni na lidské škále | uzavřeno: a), písmeno je jen porovnání bez herního vlivu [R, UK-23, UK-25] | sekce 3.2.1, UK-14 |
| OT-33 | převod skóre 10 dílčích parametrů Inteligence na IQ, když IQ chybí | a) lineárně, skóre 430 = IQ 100, b) vlastní křivka | rozhodnuto [R, Jan 2026-12-17 17:53, UK-31]: a) lineárně z průměru 3 indexů myšlení, 100 = IQ 100 (po UK-26 číslo vzniká jen z indexů myšlení) | sekce 3.2.1, TD-03 |
| OT-34 | INT-N1: které z 10 dílčích indexů Inteligence tvoří číslo a které písmeno | rozhodnuto: číslo z abstraktního uvažování, řešení problémů a plánování, písmeno ze zbylých 7 [R, UK-26]; zařazení nástrojů může změnit OT-36 | uzavřeno | sekce 3.2.1 |
| OT-35 | INT-N1: úsek škály pro písmeno a co písmeno ve hře ovlivňuje | rozhodnuto: úsek 0 až 1000 [R, UK-24], vliv na hru zatím žádný, jen porovnání [R, UK-23] | uzavřeno | sekce 3.2.1 |
| OT-36 | INT-N1: jak počítat písmeno | rozhodnuto: prostý průměr 7 indexů včetně používání nástrojů [R, UK-27] | uzavřeno | sekce 3.2.1 |
| OT-37 | krkavcovití: volitelné IQ v katalogu pro stupeň 2 | rozhodnuto: havran a vrána IQ 20 [odhad], stupeň 2 [R, UK-28] | uzavřeno | sekce 3.2.1, UK-27 |
| OT-38 | formát uložení dat modelu | a) CSV, b) JSON, c) databáze | rozhodnuto [R, Jan 2026-12-28 00:01, UK-70]: při skládání konceptu smí být podklady v CSV i JSON; hotový kód má adaptér a primárně čte malou lokální databázi jako zdroj pravdy; CSV a JSON se do ní přesunou a zůstanou jen koncepční data, nanejvýš záloha při ztrátě dat z databáze; po dokončení databáze se do konceptu může zpětně uložit koncepční kopie z pravé databáze | sekce 8.1 bod 5, TD-01 |
| OT-39 | typická úroveň dospělého zvířete (Organismus ji neurčuje, RULE.M12.HitPointsAnimals je návrh) | a) pevná úroveň u druhu, b) rozsah úrovní v T-ROZSAH, c) odvození z hmotnosti | rozhodnuto: c) zamítnuto [R, Jan 2026-12-17 19:12, UK-56]; b) rozsah v T-ROZSAH, jedinec se losuje [R, Jan 2026-12-17 19:12, UK-57] | M12, K-1 |
| OT-40 | sladění výpočtu Odolnosti s kotvami UK-58 | a) rovná váha složek a rozdíly dorovnat koeficienty skupin a tvorů, b) váha houževnatosti 2/3 a vytrvalosti 1/3, zbytek koeficienty (NÁVRH) | rozhodnuto [R, Jan 2026-12-17 19:54, UK-60]: b) | sekce 3.9, UK-37 |

## 12. Vyřešení rozporů R-1 až R-14

| Rozpor | Vyřešení | Stav |
| --- | --- | --- |
| R-1 kde vzniká jedinec | jedinec ve hře, tři kroky | rozhodnuto UK-04, UK-09 |
| R-2 kdy herní export | průběžně s prvním konzumentem, na konci sjednotit | rozhodnuto UK-03 |
| R-3 herní hodnota v katalogu | flee_safe_distance_m z katalogu ven | rozhodnuto UK-06, způsob OT-02 |
| R-4 vitalita | trup chyba, ostatní vitální části varování | rozhodnuto UK-02 |
| R-5 úchop | deklarace zůstává strop | rozhodnuto UK-01 |
| R-6 škála atributů | rozhodnuto UK-13: 1 až 32 s rezervou, DM-D10 přijato | rozhodnuto |
| R-7 tabulka před kódem u anatomie | platí R2-18, původní podmínka je historie | rozhodnuto R2-18 |
| R-8 slovník částí | R2-15 nahrazeno MIG-D4 | rozhodnuto (registr) |
| R-9 let a plavání | OT-10 | rozhodnuto [R, Jan 2026-12-27 23:45, UK-69]: katalog před rozšířením M05 |
| R-10 kdy 21 entit | platí R2-02 (po E1-16, E1-17, E1-28); kalibrace podle P4 je předpoklad | rozhodnuto R2-02 a P4 |
| R-11 štítky | OT-11 | rozhodnuto UK-52 až UK-54 |
| R-12 chobot | sloučeno do OT-05 | rozhodnuto [R, Jan 2026-12-27 23:20, UK-66]: entita hlavy |
| R-13 autonomie | OBL-5 otevřené, koncept píše „navrženo odvozovat“ | princip rozhodnut [R, Jan 2026-12-28 00:12, UK-71]: a), odvozená hodnota; pravidlo odvození zůstává NÁVRH |
| R-14 kolize značení | předpony ze sekce 0 | vyřešeno tímto dokumentem |

## 13. Fáze řízené podle modulů a konzumentů

Každá fáze má stejný postup [R, UK-11 a workflow řezů]:

1. tabulky,
2. schválený plán na větvi z main,
3. kód s převodem pro prvního konzumenta (UK-03),
4. nezávislý skeptický audit,
5. merge jen na Janovo slovo.

| Fáze | Obsah | Tabulky před kódem | Konzument | Podmínky |
| --- | --- | --- | --- | --- |
| F0 | přijetí konceptu, registr, přesun flee_safe_distance_m, formální uzavření bodů | T-ROZH, T-ORG | dokumentace | OT-02, OT-08, OT-09 |
| F1 | tabulky jádra a generátory nebo testy proti model.json; definice převodu skóre na stupně 1 až 32 (UK-13), mapování písmen uzavřeno [UK-63] | T-ENUM, T-ANAT-*, T-VLAST, T-PASMO, T-LAPS, kostra T-MAT a T-ZAVIS | validátor, model.json | OT-08 |
| F2 | kalibrace v prototypu, ověření vzorců, rozšíření katalogu | T-VLAST, T-PASMO | přehled škál | P4, R2-02 |
| F3 | M01 a M02: identita, atributy, jedinec a genetika | T-ROZSAH, T-MAT M01 a M02 | M02, OrganismGenetics | OT-03, OT-04, I1 až I8, K-9 |
| F4 | M04: orgány a smysly, sektory očí, koeficienty světla | T-ANAT-PARAM, T-MAT M04 | M04 | H1 až H4, OBL-2, K-4 |
| F5 | M03: doplnění potřeb a výživy | T-MAT M03, T-LAPS výživy | M03 | OPEN.57, OPEN.58 |
| F6 | M05: let a plavání, vazba na pohybové objekty | T-VLAST letu a plavání, T-MAT M05 | M05 | OT-10, A4, K-5 |
| F7 | M12 zdraví, potom M11 boj, M14 kořist, M17 inventář | T-ANAT-ORGAN, zbraně, T-MAT M11 až M17 | M12, M11, M14, M17 | OT-06, A2, A5, ZBR |
| F8 | duševní část: M06 dodefinování, M07 až M10, M15, M09, M19, M13 a M20, M18; magie až po rozhodnutí Jana | tabulky osobnosti, sociálnosti, činností | moduly M06 až M20 | OBL-5 až OBL-7, OT-04 |
| F9 | presety pro rychlou tvorbu (volitelné) | T-PRESET-* | katalog | OT-07 |
| F10 | sjednocení herního balíčku, test počtu veřejných typů, přepnutí na generované presety | T-MAT úplná | Organismus | rozhodnutí Jana o K-7 |

Pořadí F4 až F7 se může změnit podle toho, který modul Jan otevře první. Pravidlo „tabulky, potom kód s prvním konzumentem“ platí vždy.

Před merge celého balíku ECSS do main proběhne jeden integrovaný audit celého rozdílu proti main [N, doporučení oponentury z 2026-12-17]. Audity po blocích ho nenahrazují. Merge jen na Janovo slovo.

## 14. Příklady ve tvaru katalogu

Výňatky odpovídají dnešnímu katalogu (ecss-katalog-2b-1). Pole evidence_status a source má v katalogu každý objekt i entita, ve výňatku jsou vynechaná. Vlk je dravec, jelen býložravec. Oba jsou jen vzory. Nejsou to cílový tvar po pozdějších rozhodnutích: štítek hrozba se podle UK-54 neuvádí ručně a odvozuje se z účinné Nebezpečnosti, a hrubá skupina se podle UK-33 ukládá jako právě jeden štítek skupina_. V dnešním katalogu je hrozba u vlka zapsaná ručně a štítek skupina_ chybí u vlka, jelena i člověka.

Vlk:

~~~json
{
  "id": "vlk_obecny",
  "entity_type": "real_species",
  "tags": ["dravec", "hrozba", "makrosmatik"],
  "movement_environments": ["ground"],
  "is_humanoid": false,
  "anatomy": {
    "grip_type": "castecny",
    "grip_capable_part_count": 1,
    "objects": [
      {"group": "trup", "variant": "standardni", "count": 1, "functions": ["obrana"], "is_vital": true, "defense_code": "srst", "entities": []},
      {"group": "hlava", "variant": "standardni", "count": 1, "functions": ["smysl"], "is_vital": true, "defense_code": "srst",
       "entities": [
         {"type": "oci", "count_per_object": 2, "functions": ["smysl"], "defense_code": "srst"},
         {"type": "usi", "count_per_object": 2, "functions": ["smysl"], "defense_code": "srst"},
         {"type": "usta", "count_per_object": 1, "functions": ["uchop", "utok"], "defense_code": "srst"}]},
      {"group": "koncetina", "variant": "noha", "count": 4, "functions": ["pohyb", "utok"], "is_vital": false, "defense_code": "srst", "entities": []},
      {"group": "ocas", "variant": "dlouhy", "count": 1, "functions": [], "is_vital": false, "defense_code": "srst", "entities": []}
    ]
  }
}
~~~

Surové hodnoty vlka [P]: mass_kg 30 (rozsah 25 až 55), height_m 0,8, daily_energy_kj 16300, stomach_capacity_kj 44010, vision_range_m 150, visual_field_deg 250. Volné části: min(1, úchopové části bez pohybu = ústa 1) = 1.

Jelen evropský, býložravec, rozdíly proti vlkovi:

~~~json
{
  "id": "jelen_evropsky",
  "tags": ["lovna_zver", "makrosmatik"],
  "anatomy": {
    "grip_type": "zadny",
    "grip_capable_part_count": 0,
    "objects": [
      {"group": "hlava", "variant": "standardni", "count": 1, "functions": ["smysl"], "is_vital": true, "defense_code": "srst",
       "entities": [
         {"type": "oci", "count_per_object": 2, "functions": ["smysl"], "defense_code": "srst"},
         {"type": "usi", "count_per_object": 2, "functions": ["smysl"], "defense_code": "srst"},
         {"type": "usta", "count_per_object": 1, "functions": ["smysl"], "defense_code": "srst"},
         {"type": "parohy", "count_per_object": 2, "functions": ["utok", "obrana"], "defense_code": "zadna"}]}
    ]
  }
}
~~~

Trup, čtyři končetiny noha a ocas dlouhy má jelen stejně jako vlk. Surové hodnoty [P]: mass_kg 120 (rozsah 120 až 300), daily_energy_kj 27000, vision_range_m 40, visual_field_deg 310. Známý laps: height_min_m 1,2 je nad typickou height_m 1,1.

Člověk (clovek, tags humanoid, is_humanoid true): grip_type plny, grip_capable_part_count 2, koncetina ruka 2 s funkcemi uchop a utok, koncetina noha 2 s funkcemi pohyb a utok, defense_code kuze. Volné části 2.

Nepovinná pole, která tvar nese a export zatím odmítá: u objektu side, pair_index, order a orientation_deg, u entity abilities a parameters. Nepovinné pole variant u entity se přenáší (EntityVariant v herním exportu). Bez trupu smí být jen profil označený no_trunk.

## 15. Dokumenty: zdroj pravdy, historie a přílohy

| Dokument | Role po přijetí konceptu | Co přechází sem |
| --- | --- | --- |
| KONCEPT_ECSS_UCELENY.md (tento) | jediný zdroj pravdy koncepce [R, UK-08] | |
| ecss/tabulky/ (po OT-08) | koncepční podklad tabulek modelu a vazeb, ne zdroj pravdy hotového kódu; ten je podle UK-70 lokální databáze | |
| KONCEPT_ECSS.md | historie | zásady, škály, Inteligence, zbraně, adaptér |
| DATOVY_MODEL_ECSS.md | příloha s podrobnými definicemi oblastí, dokud se nepřevedou do tabulek; potom historie | kostra, oblasti, anatomie, seznamy chybějícího |
| PLAN_ECSS_REZ1.md, PLAN_ECSS_REZ2.md, PLAN_MIGRACE_N1_ANATOMIE.md | historie a záznam postupu | rozhodnutí do registru |
| STUDIE_VYUZITI_V_ORGANISMU.md | příloha, zdroj návrhů rozšíření | seznam „co nepřidávat“ do zásad |
| INVENTAR_PARAMETRU.md, inventar-parametru.csv | příloha, podklad T-MAT; potom historie | |
| export-tabulky/ | snímek prototypu pro srovnání | |
| souhrnný plán z 2026-12-17 | vstup, ne zdroj pravdy | |
| organismus/navrhy/koncept-zbrane-a-boj.md, koncept-uceni-a-predavani-znalosti.md | přílohy s návrhy ZBR a učení | principy do sekce 3 |
| organismus/ZASADY_API.md | závazné pro Organismus, mimo ECSS | |
