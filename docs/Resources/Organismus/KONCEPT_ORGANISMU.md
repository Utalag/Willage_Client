# CROSS Průřezová specifikace organismu Willage (M01 až M20)

Tento dokument je sloučený hlavní koncepční a průřezový dokument specifikace organismu M01 až M20. Vznikl sloučením dvou nezávislých výstupů (Muse jako kostra, MiniMax M4 jako doplněk parametrů, pravidel a štítků v1) a nahrazuje dřívější KONCEPT_ORGANISMU.md. Definice modulů jsou v souborech M01_identita/M01_identita.md až M20_chov/M20_chov.md. Rozhodnutí Jana jsou jen tam, kde je to výslovně uvedeno (basis=jan, jan_decision=yes, nebo odkaz na sekci 4 zadání); všechna doporučení jsou návrhy s jan_decision=none.

Průřezový soubor ke specifikaci organismu. Sjednocuje dvacet modulových souborů M01.md až M20.md do jednoho koherentního celku podle zadání verze 11. 12. 2026. Pořadí autority je podle sekce 3 zadání: potvrzená rozhodnutí Jana (sekce 4) jsou závazná a neměnná, pak hlavní koncept, pak M06 souhrn a prechody.yaml, pak odsouhlasená rozhodnutí v docs modulů, pak kód v main, pak kód MiniMax, pak ostatní texty. Při rozporu vyhrává vyšší úroveň a rozpor je zapsán jako DEV nebo OPEN, nikdy není zamlčen.

Závazný slovník je ze sekce 4: záměr je volba činnosti v M06 (2. úroveň), workflow je detailní diagram činnosti s tabulkou přechodů, procedura je obecná podčinnost (3. úroveň), akce je druhové provedení podle anatomie (4. úroveň). Stav běžícího workflow je v BehaviorState v M06, samostatný vykonávací engine se nestaví. Žádný modul motivace, žádný univerzální správce zdrojů. Kompletní model je celý, výřez v1 je jen štítek (v1, později, částečně). V celém souboru se nepoužívá pomlčka em-dash ani en-dash, rozsah se píše slovem až.

Zdroje: moduly M01.md až M20.md ve stejné složce, vstupy v `vstupy-specifikace` (main commit 684d9bb, minimax-ea02b90 commit ea02b90, mimo-repo s prechody.yaml a situace.yaml). Lokální klon repa nebyl použit jako zdroj, protože je starší.

## X1 Slovník

Každý pojem je definován právě jednou. Pole not uvádí výslovný zákaz druhého významu. Anglický pojem pro záměr a provedení se používá jen v definici TERM a v OPEN.03; jinde v tomto souboru se nevyskytuje, výjimkou jsou citace názvů z kódu (ActionOption, ActionCandidate, ActionState) a stavové klíče z kódu (current_action, action_started_tick a další), které jsou doložené názvy z kódu, ne použití pojmu.

- TERM.Intent | cz=záměr | def=volba činnosti v M06, 2. úroveň; výsledek rozhodování ve vrstvách L1, L2 a L3 | not=záměr nikdy neznamená provedení činnosti ani 4. úroveň | src=sekce 4
- TERM.Workflow | cz=workflow | def=detailní diagram činnosti s tabulkou přechodů (kroky, větvení, přerušení, vstupy, výstupy); definice workflow žije v katalogu vedle činností a vlastní ji M06, stav běhu je v BehaviorState v M06 | not=workflow nikdy neznamená samostatný engine ani samostatný systém | src=sekce 4
- TERM.Procedure | cz=procedura | def=obecná podčinnost, 3. úroveň činnosti (například hledání, plížení, ošetření) | not=procedura nikdy neznamená definici s kroky (to je workflow) ani vykonatelný krok | src=sekce 4
- TERM.Action | cz=akce | def=druhové provedení činnosti podle anatomie, 4. úroveň (například trhání masa, pastva, lizání) | not=akce nikdy neznamená zvolený záměr ani činnost samotnou | src=sekce 4
- TERM.Need | cz=potřeba | def=uložená hodnota v M03, která roste a sytí se činností; katalog je otevřený, dělení končí tam, kde je činnost | not=potřeba nikdy neznamená činnost ani spouštěč bez hodnoty | src=koncept
- TERM.Drive | cz=drive | def=pud nebo instinkt, který spouští činnost bez uložené potřeby (například lov ze zábavy, nácvik lovu, rozmnožování jako pud) | not=drive nikdy neznamená potřebu s hodnotou v M03 ani váhu instinktu | src=koncept
- TERM.Activity | cz=činnost | def=to, co jedinec dělá; má 4 úrovně: potřeba, činnost, obecné podčinnosti, druhové provedení; záznam ACT je v X5 | not=činnost nikdy neznamená jen stav diagramu ani jen záměr | src=sekce 4
- TERM.Preset | cz=preset | def=konfigurace organismu (data vedle definic druhů), ne další úložiště hodnot; druh preset doplňuje nebo přepisuje podle sémantiky v OPEN.K15 | not=preset nikdy neznamená modul ani úložiště stavových hodnot | src=sekce 4
- TERM.Means | cz=prostředek | def=jeden ze čtyř typů: znalost, předmět s rolí, materiál, práce; každý typ má svého vlastníka, dostupnost je dotaz (existence a množství, dosažitelnost, vlastnictví, stav, kvalita, konkurence, riziko) | not=prostředek nikdy neznamená univerzální správce zdrojů (takový správce neexistuje) | src=sekce 4
- TERM.Admissibility | cz=přípustnost | def=tvrdá kontrola před hodnocením skóre: existence předmětu, dostupnost materiálu, stav těla, biologicky vyloučená potrava, platnost cíle, pauza po honu; nepřípustný kandidát je vyřazen bez ohledu na skóre | not=přípustnost nikdy neznamená měkkou bránu přes utilitu ani váhu | src=sekce 4
- TERM.Utility | cz=utilita | def=užitek, skóre kandidáta z pravidla priority upravené o cenu; řadí jen přípustné možnosti; měkká brána k vyšším potřebám jde jen přes utilitu | not=utilita nikdy neobejde tvrdou přípustnost | src=sekce 4
- TERM.Event | cz=událost | def=zpráva od výrobce k příjemcům s daty (payload); událost může přerušit činnost (interrupts=any) nebo jen informovat (interrupts=none); čtení cizího stavu se tam, kde to jde, nahrazuje událostí | not=událost nikdy neznamená přímý zápis do cizího stavu | src=sekce 4
- TERM.Candidate | cz=kandidát | def=činnost s cílem nabídnutá k rozhodnutí; sestavuje ho svět z dotazů WorldQuery, M06 ho jen hodnotí | not=kandidát nikdy nevzniká v M06 samotném | src=M06
- TERM.Target | cz=cíl | def=cíl činnosti typu Entita, Bod nebo Skupina; Idle má cíl None | not=cíl nikdy neznamená jen polohu ani jen entitu | src=souhrn bod 5
- TERM.Safety | cz=bezpečí | def=v M03 potřeba Bezpečí (KEY.potreby.safety, 0 až 100); v M04 RelationKind.Safety je whitelist v seznamech; v M10 safety je faktor nálady; významy se nesmí plést | not=bezpečí v M03 nikdy neznamená whitelist ani faktor nálady | src=C30
- TERM.BehaviorState | cz=BehaviorState | def=stav běžícího záměru a běžícího workflow v M06, tvořený klíči current_action, current_target, score_at_selection, action_started_tick, planned_ticks, action_interruptible, workflow_step a current_workflow | not=BehaviorState nikdy není samostatný klíč ani samostatný engine | src=sekce 4
- TERM.DecisionTrace | cz=záznam rozhodnutí | def=záznam jednoho rozhodnutí M06: kandidát, původ kandidáta, výsledek přípustnosti, důvod vyřazení a složky skóre; kontrakt je v X7 | not=záznam rozhodnutí nikdy není jen skóre bez důvodu vyřazení | src=sekce 4
- TERM.Cost | cz=cena | def=cena činnosti rovná se čas plus únava plus spotřebovaný materiál; učení i práce musí mít jasnou cenu | not=cena nikdy neznamená jen čas ani jen únavu | src=sekce 4
- TERM.Trigger | cz=spouštěč | def=důvod, proč vznikne kandidát činnosti; pole trigger u každé ACT má právě jednu hodnotu: need (kandidát vzniká z naléhavosti potřeby v poli need), event (kandidát vzniká událostí uvedenou v trigger_src), threshold (kandidát vzniká, když podmínka nad stavem v trigger_src platí, typicky všechny potřeby pod prahem naléhavosti nebo sezónní okno), command (kandidát vzniká příkazem zvenku: hráč, úkol, plán humanoida), parent (činnost není samostatný záměr, vzniká jen jako krok workflow nadřazené činnosti v trigger_src), fallback (Idle, jen když není žádný přípustný kandidát); síla kandidáta bez potřeby je OPEN.11, celé pravidlo je návrh OPEN.66 | not=spouštěč nikdy neznamená potřebu ani drive | src=koncept; pravidlo spoustecu je navrh (OPEN.66)
- TERM.Species | cz=druh | def=definice druhu (data): potřeby, sazby, smysly, rychlosti, váhy, workflow a presety; jedinec je instance druhu | not=druh nikdy neznamená jedince ani preset | src=M01
- TERM.Group | cz=skupina | def=kontext příslušnosti, ne stav; SocialContact a Reproduce jsou jen skupinové | not=skupina nikdy neznamená stav ani činnost následování stáda | src=sekce 4
- TERM.MeansAvailability | cz=dostupnost prostředků | def=dotaz, zda požadované prostředky činnosti existují a jsou dosažitelné; vlastníkem dotazu je M06 přes M06.OP.CheckMeansAvailability, vlastníky prostředků jsou jejich moduly | not=dostupnost nikdy neznamená centrální správu prostředků | src=C23

## X2 Registr klíčů a opravy kolizí

Pravidlo pojmenování klíčů: klíč je snake_case, globálně jedinečný v celém modelu, má právě jednoho vlastníka a owner v ID klíče se rovná id vlastníka (KEY.<id_modulu>.<nazev>). Klíč z kódu se zachovává beze změny názvu; kolize se řeší přejmenováním a zápisem KEYFIX. Klíč posledního tiku nese prefix svého modulu (memory_last_update_tick v M08, emotions_last_update_tick v M10); výjimkou je historický klíč last_update_tick, který si ponechává M03. Dopočtené hodnoty se neukládají jako klíče. Ověřeno strojově: 178 klíčů, všechny názvy jedinečné, žádný owner se neshoduje s jiným id.

- KEYFIX.01 | old=last_update_tick | new=last_update_tick_vnimani | module=M04 | reason=klíč last_update_tick vlastnily v kódu main potreby i vnimani, sestavení padá na DuplicateOwnedValue | refs=C02, DEV.09, M03.md, M04.md
- KEYFIX.02 | old=KEY.uroven_vitalita.age_days | new=KEY.identita.age_days | module=M12 | reason=vek vlastnily M01 i M12 (DOD.02); vlastnik je jen M01, M12 cte pres M01.OP.GetAgeDays | refs=DEV.121, M01.md, M12.md

Po KEYFIX.02 nemá žádný klíč víc vlastníků, ověřeno skriptem porovnani-check.py (DOD.02). Klíč hunt_pause_until_tick vlastní jen M06 cinnosti. Klíče care_state a last_care_tick z MiniMax M4 se do sloučené specifikace nepřebírají (M20 a M19 mají vlastní jednoznačné klíče), takže jejich kolize zde nevzniká. Klíče is_night a is_sprinting v M03 jsou jen zrcadla posledně nahlášené hodnoty, jediný zdroj pravdy je M07 rozvrh pro noc a M05 movement_mode Sprint pro sprint (C04, DEV.05). Klíč acquired_trait_deltas v M08 je jen evidence, výsledný rys smí měnit jen M10 (C03, RULE.M08.TraitDeltaEvidence).

## X3 Graf závislostí a cykly

Skupina M07 až M10 doporučila variantu A (události místo čtení stavu, kind=event v DEP). Tato specifikace se jí drží ve všech cyklech. Konečný DEP graf přes hrany req a opt je acyklický, ověřeno strojově nad opravenými moduly (82 hran req a opt a 27 hran event ve 109 záznamech DEP, 0 cyklů v req a opt; ověřeno skriptem porovnani-check.py 2026-12-11). Událostní hrany (kind=event) cykly netvoří, protože ModuleGraph do grafu závislostí počítá jen req a opt a událost není čtení stavu.

- CYC.01 | cycle=M08 pamet na M09 socialni_vazby na M08; M09 na M10 povaha_rysy a emoce_nalada na M09; M08 na M10 na M09 na M08 | variants=A události místo čtení; B orchestrace přes fasádu; C jednosměrné čtení; D vyjmutí volitelných hran | recommendation=doporučení: varianta A, události místo čtení, protože zachová kontext pro všechny čtenáře a nevytváří cyklus ani při přidání dalších modulů | status=resolved | where=DEP event v M08, M09 a M10; RULE.M08.EventOnlyDependencies; OPEN.05
- CYC.02 | cycle=M03 potreby na M10 emoce_nalada na M03 | variants=A události místo čtení; B orchestrace přes fasádu; C jednosměrné čtení; D vyjmutí volitelných hran | recommendation=doporučení: varianta A, strach jde událostí M10.EV.FearRaised a naléhavost událostí M03.EV.NeedUrgencyChanged | status=resolved | where=DEP.potreby.emoce_nalada je event, DEP.emoce_nalada.potreby je event; RULE.M10.FearToSafety; OPEN.05
- CYC.03 | cycle=M03 potreby na M07 rozvrh na M03 | variants=A události místo čtení; B orchestrace přes fasádu; C jednosměrné čtení; D vyjmutí volitelných hran | recommendation=doporučení: varianta A, noc jde událostí M07.EV.DayPartChanged, stupeň únavy zůstává čtením přes M03.OP.GetFatigueStage | status=resolved | where=DEP.potreby.rozvrh je event, DEP.rozvrh.potreby zůstává opt; DEV.104
- CYC.04 | cycle=M05 pohyb na M17 inventar na M06 rozhodovani na M05; M05 na M17 na M15 dovednosti na M06 na M05 | variants=A události místo čtení; B orchestrace přes fasádu; C jednosměrné čtení; D vyjmutí volitelných hran | recommendation=doporučení: varianta A, plný inventář a dokončený záměr jdou událostmi | status=resolved | where=DEP.rozhodovani.inventar je event (M17.EV.InventoryFull), DEP.dovednosti.rozhodovani je event (M06.EV.IntentCompleted); DEV.104
- CYC.05 | cycle=M13 rozmnozovani na M20 chov na M13 | variants=A události místo čtení; B orchestrace přes fasádu; C jednosměrné čtení; D vyjmutí volitelných hran | recommendation=doporučení: varianta A, narození jde událostmi oběma směry | status=resolved | where=DEP.chov.rozmnozovani je event (M13.EV.Birth), DEP.rozmnozovani.chov je event (M20.EV.BirthInCaptivity); DEV.104

Doporučená varianta A je v modulech provedena takto: M08 nečte stav M09 ani M10, změny vztahů a emoce přicházejí jen jako události M09.EV.RelationshipChanged a M10.EV.EmotionAdded. M09 nečte stav M08 ani M10, změny přicházejí jako M08.EV.MemoryRecorded a M10.EV.EmotionAdded a M10.EV.FearRaised. M10 nečte stav M03 ani M08 ani M09, změny přicházejí jako M03.EV.NeedUrgencyChanged, M08.EV.TraitDeltaRecorded, M08.EV.MemoryRecorded a M09.EV.RelationshipChanged. M03 nečte stav M10 ani M07, strach přichází jako M10.EV.FearRaised a noc jako M07.EV.DayPartChanged. Volitelné hrany, které cyklus vracely, byly převedeny na event nebo odstraněny (DEV.104). OPEN.05 zůstává v X11 jako otevřený bod, protože volba varianty je rozhodnutí Jana, i když je doporučená varianta v modulech provedena.

Závislosti v1: M06 v rozhodování odkazuje na M08.OP.GetRelevantMemories a M09.OP.GetGroupContext jen volitelně (kind=opt). Ve v1 M08 a M09 chybí (v1=pozdeji) a M06 pracuje s menším kontextem podle M06 S3, v1 cesta na těchto operacích nezávisí. Scénář v X9 je ve v1 nepoužívá. Štítky M08 a M09 zůstávají pozdeji (DEV.115).

## X4 Registr parametrů

Pravidla pro parametry: každý PAR má unit, default, range, status a src a code, pokud v kódu existuje. Status rozhodnuto vyžaduje src s odkazem na rozhodnutí (docs, souhrn, koncept). Status pracovni znamená pracovní hodnotu z kódu MiniMaxu, která nebyla rozhodnuta Janem a nesmí se vydávat za rozhodnutí. Status navrh znamená návrh z docs nebo z této specifikace. Jednotky jsou v SI a herních jednotkách (m, herni s, herni hodina, tik při 10 Hz, body 0 až 100). Rozsah se píše slovem až. Pracovní hodnoty se později potvrzují kalibrací po prvním scénáři a rozhodnutím Jana, do té doby zůstávají status=pracovni a jejich výchozí hodnota je hodnota z kódu.

Počet výskytů PRACOVNÍ HODNOTA v kódu MiniMaxu: 72 výskytů v 31 souborech pod minimax-ea02b90/cs (grep přes celý strom cs). Z toho 57 výskytů jsou číselné parametry a 15 výskytů jsou nečíselné poznámky (roz dělení závislostí bez rozlišení povinné a volitelné, tvar celých tříd, typ cíle, tvar účinku, prázdné genetické sloty, katalog emocí, hodnota výčtu). Pokryto PAR s code=: všech 57 číselných parametrů, po dopsání 9 chybějících PAR (DEV.105). Nečíselných 15 poznámek je pokryto záznamy DEP, RULE a OP, nikoli PAR, protože to nejsou parametry. Celkem je tedy pokryto 72 ze 72 výskytů.

Dopsané PAR (9): PAR.M11.genetic_attack_bonus a PAR.M11.genetic_defense_bonus (GeneticCombat AttackBonus a DefenseBonus), PAR.M08.genetic_capacity_bonus (GeneticMemory CapacityBonus), PAR.M10.conviction_active (SpeciesConviction IsActive), PAR.M10.cadence_emotions, PAR.M10.cadence_personality a PAR.M10.cadence_conviction (kadence vrstev M10), PAR.M07.cadence_preference a PAR.M07.cadence_rozvrh (kadence M07). Celkový počet PAR v modulech po doplnění je 209.

Pokrytí podle souborů kódu: Activities a Decision (M06) 14 výskytů, všechny pokryty PAR.M06; Combat (M11) 8 výskytů, z toho 2 nové PAR a zbytek RULE.M11 (tabulka bonusu útoku, párování zranitelnosti, presety) a DEP; Memory (M08) 15 výskytů, z toho 1 nový PAR a zbytek PAR.M08 a RULE.M08; Preferences a Schedule (M07) 12 výskytů, z toho 2 nové PAR kadence a zbytek PAR.M07 a RULE.M07; Psychology (M10) 23 výskytů, z toho 4 nové PAR a zbytek PAR.M10 a RULE.M10. Výčty a tvary (TargetType, ActivityEffect, FoodCandidate Other, EmotionCatalog) nejsou parametry a pokrývají je RULE.M06.TargetTypes, RULE.M06.EffectOnArrival, RULE.M07.EvaluateFood a katalog M10.

Sloučení 2026-12-11: z MiniMax M4 převzato 20 PAR s anglickým kódovým ID (src začíná MiniMax M4, code ověřen v ea02b90) a 16 RULE z kódu (src=kod, převzato z MiniMax M4). Celkem 229 PAR; 105 záznamů má code s cestou do souboru, všechny cesty a uvedené členy v ea02b90 existují. Pojmenování ID je návrh OPEN.68.

## X5 Katalog potřeb, činností a důsledků

Potřeby (NEED): definice nenaplnění, zdroj růstu, zdroj uspokojení, vlastník stavu, vazba na činnosti, platnost zvěř nebo humanoid nebo oba, štítek v1. Vzduch a vylučování jsou vědomě mimo rozsah (OPEN.K04) a jako potřeby se nevedou. Hygiena není samostatná potřeba, je podpotřebou Péče o tělo.

- NEED.Hunger | def=hlad 0 až 100, roste časem a aktivitou | growth=čas a aktivita podle RULE.M03.HungerGrowth | satisfaction=příjem potravy přes M03.OP.Eat a krmení z mrtvoly přes M14.OP.ConsumePart | owner=potreby | activities=ACT.Hunt,ACT.Eat,ACT.SeekFood,ACT.Feed | applies=oba | v1=v1
- NEED.Thirst | def=žízeň 0 až 100, roste časem a aktivitou | growth=čas a aktivita podle RULE.M03.ThirstGrowth | satisfaction=pití přes M03.OP.Drink | owner=potreby | activities=ACT.Drink,ACT.SeekWater | applies=oba | v1=v1
- NEED.Fatigue | def=únava v bodech, stupně Rested, Tired, Exhausted, FullyExhausted, Collapsed | growth=aktivita podle sazeb M03, sprint a běh | satisfaction=odpočinek a spánek podle RULE.M03.SleepRecovery | owner=potreby | activities=ACT.Rest,ACT.Sleep | applies=oba | v1=v1
- NEED.Safety | def=potřeba Bezpečí 0 až 100 | growth=hrozba, strach přes M10.EV.FearRaised, prohraný boj | satisfaction=dosažení bezpečné vzdálenosti nebo úkrytu | owner=potreby | activities=ACT.Escape,ACT.Hide,ACT.Fight | applies=oba | v1=v1
- NEED.SocialContact | def=potřeba sociálního kontaktu 0 až 100, jen druhy se slotem | growth=čas bez kontaktu, sazba otevřená v OPEN.58 | satisfaction=kontakt se členem skupiny | owner=potreby | activities=ACT.SocialContact | applies=oba | v1=pozdeji
- NEED.BodyCare | def=potřeba Péče o tělo 0 až 100, úrovně 1 Péče o tělo, 2 Groom, 3 Očista, Údržba, Ošetření, 4 Léčba zranění; hygiena je podpotřeba | growth=zranění a špína | satisfaction=Groom, Ošetření a Léčba podle WF.Groom | owner=potreby | activities=ACT.Groom,ACT.Treat | applies=oba | v1=pozdeji
- NEED.Warmth | def=potřeba Teplo a chlad 0 až 100, rezervovaná | growth=chlad a horko, zdroj otevřený | satisfaction=úkryt a oheň, zdroj otevřený | owner=potreby | activities=ACT.Hide | applies=oba | v1=pozdeji
- NEED.Reproduction | def=pud rozmnožování, hodnota roste časem a sytí ji páření, otevřeno v OPEN.K03 | growth=čas, otevřeno | satisfaction=páření | owner=rozmnozovani | activities=ACT.Reproduce | applies=oba | v1=pozdeji
- NEED.Stimuli | def=potřeba podnětů, hry a učení, otevřeno v OPEN.K02, dnes jen spouštěče bez potřeby | growth=otevřeno | satisfaction=hra a učení | owner=potreby | activities=ACT.Play,ACT.Learn,ACT.Explore | applies=oba | v1=pozdeji
- NEED.Movement | def=potřeba pohybu, otevřeno v OPEN.K05, zvíře v kleci | growth=otevřeno | satisfaction=pohyb a procházka | owner=potreby | activities=ACT.Explore,ACT.Migrate | applies=oba | v1=pozdeji

Činnosti (ACT): pole need (ID NEED nebo none s důvodem), workflow (ID WF), cost_time, cost_fatigue, cost_material, consequences (seznam CONS), admissibility (tvrdé podmínky), resources (znalost;předmět;materiál;práce, prázdné místo znamená zadny), tiers (úrovně 1 až 4 včetně podčinností), applies (zvěř, humanoid, oba), v1. Činnosti Search a Pursue jsou podčinnosti WF.Hunt a vedou se jako samostatné ACT, protože na ně odkazují ACTREF v M06 a M04. Treat je podčinnost Ošetření uvnitř WF.Groom a workflow má WF.Groom. Každá činnost má aspoň jeden důsledek a platnost.

Pravidlo spouštěčů (návrh, OPEN.66): každá ACT má pole trigger a trigger_src. Hodnoty: need, event, threshold, command, parent, fallback (definice v TERM.Trigger). Činnost s need=NEED.xxx má trigger=need. Činnost bez potřeby má need=none:důvod a jinou hodnotu trigger; bez platného spouštěče kandidát nevzniká. Činnost s trigger=parent nikdy není samostatný záměr v M06. Kandidáty sestavuje M06 (RULE.M06.CandidateAssembly).

- ACT.Hunt | need=NEED.Hunger | trigger=need | trigger_src=NEED.Hunger | workflow=WF.Hunt | cost_time=delka workflow | cost_fatigue=dle M03 sazeb, sprint a hon | cost_material=zadny | consequences=CONS.Fatigue,CONS.Injury,CONS.Corpse,CONS.LostPrey | admissibility=korist vnimana, druh je dravec, pauza po honu neplati, sprint a unava dovoluji hon | resources=znalost stopovani;zadny;zadny;prace lovu | tiers=1 Hunger; 2 Hunt; 3 hledani, stopovani, cihani, plizeni, vypad, stihani, dostizeni, boj, uloveni, vzdani; 4 dle druhu, smysly M04, rychlost M05, velikost M02 | applies=zver | v1=v1
- ACT.Eat | need=NEED.Hunger | trigger=need | trigger_src=NEED.Hunger | workflow=WF.Eat | cost_time=delka workflow | cost_fatigue=dle M03 sazeb | cost_material=spotrebovana potrava | consequences=CONS.Satiety,CONS.Hydration,CONS.Fatigue | admissibility=zdroj potravy existuje a je dosazitelny, dieta dovoluje potravu, cil je Bod | resources=znalost zdroje;zadny;potrava;prace pastvy | tiers=1 Hunger; 2 Eat; 3 najit zdroj, vybrat potravu, prijimat potravu; 4 pastva, okusovani, trhani masa | applies=oba | v1=castecne
- ACT.Drink | need=NEED.Thirst | trigger=need | trigger_src=NEED.Thirst | workflow=WF.Drink | cost_time=delka workflow | cost_fatigue=dle M03 sazeb | cost_material=spotrebovana voda | consequences=CONS.Hydration,CONS.Fatigue | admissibility=zdroj vody existuje a je dosazitelny, cil je Bod | resources=znalost zdroje;zadny;voda;piti | tiers=1 Thirst; 2 Drink; 3 najit zdroj, overit bezpecnost, pit; 4 lizani, srkani | applies=oba | v1=pozdeji
- ACT.Escape | need=NEED.Safety | trigger=need | trigger_src=NEED.Safety | workflow=WF.Escape | cost_time=delka uteku do bezpecne vzdalenosti | cost_fatigue=dle M03 sazeb, sprint | cost_material=zadny | consequences=CONS.Fatigue,CONS.SafetyReached | admissibility=M04.AwarenessPhase je Detected, bezpecny bod dosazitelny | resources=znalost smeru;zadny;zadny;utek | tiers=1 vrstva L1, Detected; 2 Escape; 3 vyhodnotit hrozbu, zvolit bod, utikat; 4 sprint, klickovani, ukryt, let | applies=oba | v1=v1
- ACT.Rest | need=NEED.Fatigue | trigger=need | trigger_src=NEED.Fatigue | workflow=WF.Rest | cost_time=delka odpocinku | cost_fatigue=snizuje unavu dle M03 | cost_material=zadny | consequences=CONS.RestoredStamina,CONS.RecoveredFatigue | admissibility=misto odpocinku dosazitelne nebo aktualni pozice, cil je Bod | resources=znalost mista;zadny;zadny;odpocinek | tiers=1 Fatigue; 2 Rest; 3 najit misto, ulehnout, odpocivat, probudit se; 4 leh, stoje, ukryt | applies=oba | v1=castecne
- ACT.Sleep | need=NEED.Fatigue | trigger=need | trigger_src=NEED.Fatigue | workflow=WF.Sleep | cost_time=delka spanku | cost_fatigue=snizuje unavu dle M03 | cost_material=zadny | consequences=CONS.RestoredStamina,CONS.RecoveredFatigue | admissibility=misto spanku dosazitelne, rozvrh dovoluje spanek | resources=znalost mista;zadny;zadny;spanek | tiers=1 Fatigue; 2 Sleep; 3 ulehnout, spat, probudit se; 4 poloha dle druhu | applies=oba | v1=pozdeji
- ACT.SeekFood | need=NEED.Hunger | trigger=need | trigger_src=NEED.Hunger | workflow=WF.SeekFood | cost_time=delka hledani | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.Fatigue,CONS.FoodFound | admissibility=druh hleda potravu, cil je Bod | resources=znalost oblasti;zadny;zadny;hledani | tiers=1 Hunger; 2 SeekFood; 3 hledat zdroj; 4 dle druhu | applies=oba | v1=pozdeji
- ACT.SeekWater | need=NEED.Thirst | trigger=need | trigger_src=NEED.Thirst | workflow=WF.SeekWater | cost_time=delka hledani | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.Fatigue,CONS.WaterFound | admissibility=druh hleda vodu, cil je Bod | resources=znalost oblasti;zadny;zadny;hledani | tiers=1 Thirst; 2 SeekWater; 3 hledat zdroj; 4 dle druhu | applies=oba | v1=pozdeji
- ACT.Explore | need=none:potreba podnetu v M03 neni | trigger=threshold | trigger_src=zadna potreba neni nad prahem naléhavosti a druh ma cinnost v katalogu | workflow=WF.Explore | cost_time=delka workflow | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.Fatigue,CONS.Knowledge | admissibility=oblast dosazitelna | resources=zvedavost;zadny;zadny;pruzkum | tiers=1 podnet, spoustec; 2 Explore; 3 zvolit smer, prochazet, zaznamenat; 4 dle druhu | applies=oba | v1=pozdeji
- ACT.Groom | need=NEED.BodyCare | trigger=need | trigger_src=NEED.BodyCare | workflow=WF.Groom | cost_time=delka workflow vcetne doby lecby | cost_fatigue=dle M03 sazeb | cost_material=spotrebovany material pri osetreni | consequences=CONS.Cleanliness,CONS.Healing,CONS.Fatigue | admissibility=potreba Pece o telo existuje, pri vaznem zraneni nejbezpecnejsi misto | resources=znalost pece;predmet pro peci;material pro osetreni;prace pece | tiers=1 BodyCare; 2 Groom; 3 Ocista, Udrzba, Osetreni; 4 Lecba zraneni pod Osetrenim dle anatomie | applies=oba | v1=pozdeji
- ACT.Treat | need=NEED.BodyCare | trigger=need | trigger_src=NEED.BodyCare | workflow=WF.Groom | cost_time=doba lecby | cost_fatigue=dle M03 sazeb | cost_material=spotrebovany material pri osetreni | consequences=CONS.Healing,CONS.Fatigue | admissibility=zraneni existuje, pri vaznem zraneni nejbezpecnejsi misto | resources=znalost lecby;predmet pro osetreni;material pro osetreni;prace lecby | tiers=1 BodyCare; 2 Groom; 3 Osetreni; 4 Lecba zraneni dle anatomie | applies=oba | v1=pozdeji
- ACT.Migrate | need=none:spousti sezona, ne hodnota | trigger=event | trigger_src=sezonni zmena ze sveta, viz OPEN.21 | workflow=WF.Migrate | cost_time=delka presunu | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.Fatigue,CONS.NewArea | admissibility=sezona vyzaduje presun, cil dosazitelny | resources=znalost trasy;zadny;zadny;presun | tiers=1 sezona; 2 Migrate; 3 zvolit cil, presouvat se, doplnovat potreby; 4 dle druhu | applies=oba | v1=pozdeji
- ACT.Play | need=none:potreba hry v M03 neni | trigger=threshold | trigger_src=potreby pod prahem naléhavosti a druh ma cinnost v katalogu | workflow=WF.Play | cost_time=delka workflow | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.Fatigue,CONS.Practice | admissibility=partner nebo prostor pro hru dosazitelny | resources=zadna;zadny;zadny;hra | tiers=1 hra, spoustec; 2 Play; 3 zvolit hru, hrat; 4 honicka, zapas, skoky | applies=oba | v1=pozdeji
- ACT.Learn | need=none:potreba uceni v M03 neni | trigger=threshold | trigger_src=u zvere potreby pod prahem; u humanoida take command z planu | workflow=WF.Learn | cost_time=delka workflow | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.Fatigue,CONS.Knowledge,CONS.Practice | admissibility=dovednost k nacviku existuje | resources=znalost dovednosti;zadny;zadny;nacvik | tiers=1 uceni, spoustec; 2 Learn; 3 vybrat dovednost, nacvicit, vyhodnotit; 4 dle druhu | applies=oba | v1=pozdeji
- ACT.Fight | need=none:boj je udalost, ne potreba | trigger=event | trigger_src=M11.EV.CombatStarted | workflow=WF.Fight | cost_time=delka boje | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.Injury,CONS.Fatigue,CONS.SafetyLoss | admissibility=udalost boje nastala, vyhodnocuje M11 | resources=znalost boje;zadny;zadny;boj | tiers=1 udalost napadeni; 2 Fight; 3 zareagovat, vyhodnotit, branit se nebo utect, dobojovat; 4 dle anatomie a M11 | applies=oba | v1=castecne
- ACT.SocialContact | need=NEED.SocialContact | trigger=need | trigger_src=NEED.SocialContact | workflow=WF.SocialContact | cost_time=delka workflow | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.SocialBond,CONS.Fatigue | admissibility=skupina je clen, jiny clen skupiny dosazitelny | resources=znalost clenu;zadny;zadny;kontakt | tiers=1 SocialContact; 2 SocialContact; 3 najit clena, priblizit se, navazat kontakt; 4 ocichavani, otirani, zvuky | applies=oba | v1=pozdeji
- ACT.Reproduce | need=none:patri do M13, potreba v M03 neni | trigger=threshold | trigger_src=pripravenost a sezonni okno z M13, jen ve skupine | workflow=WF.Reproduce | cost_time=delka workflow | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.Fatigue,CONS.Offspring | admissibility=skupina je clen, partner dosazitelny, podminky M13 splneny | resources=znalost partnera;zadny;zadny;pareni | tiers=1 M13; 2 Reproduce; 3 najit partnera, namluvy, pareni; 4 dle druhu | applies=oba | v1=pozdeji
- ACT.Search | need=none:podcinnost WF.Hunt | trigger=parent | trigger_src=WF.Hunt, krok workflow nadrazene cinnosti | workflow=WF.Hunt | cost_time=delka hledani | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.Fatigue,CONS.PreyFound | admissibility=korist hledana, smysly aktivni | resources=znalost oblasti;zadny;zadny;hledani | tiers=1 Hunger; 2 Hunt; 3 hledani; 4 dle druhu | applies=zver | v1=v1
- ACT.Pursue | need=none:podcinnost WF.Hunt | trigger=parent | trigger_src=WF.Hunt, krok workflow nadrazene cinnosti | workflow=WF.Hunt | cost_time=delka stihani | cost_fatigue=dle M03 sazeb, sprint | cost_material=zadny | consequences=CONS.Fatigue,CONS.CaughtOrLost | admissibility=korist utika a je vnimana | resources=znalost koristi;zadny;zadny;stihani | tiers=1 Hunger; 2 Hunt; 3 stihani, dostizeni; 4 dle druhu | applies=zver | v1=v1
- ACT.Feed | need=NEED.Hunger | trigger=need | trigger_src=NEED.Hunger | workflow=WF.Feed | cost_time=delka krmeni | cost_fatigue=dle M03 sazeb | cost_material=spotrebovana mrtvola | consequences=CONS.Satiety,CONS.Fatigue | admissibility=mrtvola existuje a je dosazitelna, dieta dovoluje korist | resources=znalost koristi;zadny;mrtvola;krmeni | tiers=1 Hunger; 2 Feed; 3 dojit k mrtvole, krmit se; 4 trhani masa dle druhu | applies=zver | v1=v1
- ACT.Idle | need=none:zadna potreba, zadny kandidat | trigger=fallback | trigger_src=zadny pripustny kandidat | workflow=WF.Idle | cost_time=do dalsiho rozhodnuti | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.Fatigue | admissibility=zadny kandidat neni pripustny | resources=zadna;zadny;zadny;cekani | tiers=1 zadna; 2 Idle; 3 cekat; 4 dle druhu | applies=oba | v1=v1
- ACT.Hide | need=NEED.Safety | trigger=need | trigger_src=NEED.Safety | workflow=WF.Hide | cost_time=delka ukryti | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.Fatigue,CONS.SafetyReached | admissibility=ukryt existuje a je dosazitelny | resources=znalost ukrytu;zadny;zadny;ukryti | tiers=1 Safety; 2 Hide; 3 najit ukryt, skryt se; 4 dle druhu | applies=oba | v1=pozdeji
- ACT.CastSpell | need=none:kouzleni je nastroj, ne potreba | trigger=command | trigger_src=prikaz hrace, ukol nebo plan humanoida | workflow=WF.CastSpell | cost_time=delka seslani | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.ManaSpent,CONS.Fatigue | admissibility=mana dostatecna podle M16.OP.CanCast, kouzlo zname | resources=znalost kouzla;zadny;zadny;seslani | tiers=1 nastroj; 2 CastSpell; 3 overit manu, seslat, ucinek; 4 dle druhu | applies=humanoid | v1=pozdeji
- ACT.Work | need=none:prace je prostredek, ne potreba | trigger=command | trigger_src=prikaz hrace, ukol nebo plan humanoida | workflow=WF.Work | cost_time=delka prace | cost_fatigue=dle M03 sazeb | cost_material=spotrebovany material | consequences=CONS.Product,CONS.Fatigue,CONS.Practice | admissibility=dovednost a nastroj dostupne, material dostupny | resources=znalost postupu;nastroj;material;prace | tiers=1 prostredek; 2 Work; 3 pripravit, provest, dokoncit; 4 dle povolani | applies=humanoid | v1=pozdeji
- ACT.Carry | need=none:prenaseni je prostredek | trigger=command | trigger_src=prikaz hrace, ukol nebo plan humanoida | workflow=WF.Carry | cost_time=delka prenaseni | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.Fatigue,CONS.Carried | admissibility=predmet existuje a je unosny, nosnost staci | resources=znalost cile;predmet;zadny;prenaseni | tiers=1 prostredek; 2 Carry; 3 vzit, nest, polozit; 4 dle druhu | applies=humanoid | v1=pozdeji
- ACT.Give | need=none:predani je prostredek | trigger=command | trigger_src=prikaz hrace, ukol nebo plan humanoida | workflow=WF.Give | cost_time=delka predani | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.SocialBond,CONS.Fatigue | admissibility=predmet ve vlastnictvi, prijemce dosazitelny | resources=znalost prijemce;predmet;zadny;predani | tiers=1 prostredek; 2 Give; 3 vybrat, predat; 4 dle druhu | applies=humanoid | v1=pozdeji
- ACT.Store | need=none:ulozeni je prostredek | trigger=command | trigger_src=prikaz hrace, ukol nebo plan humanoida | workflow=WF.Store | cost_time=delka ulozeni | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.Stored | admissibility=uloziste dosazitelne a ma misto | resources=znalost uloziste;predmet;zadny;ulozeni | tiers=1 prostredek; 2 Store; 3 dojit, ulozit; 4 dle druhu | applies=humanoid | v1=pozdeji
- ACT.Trade | need=none:obchod je prostredek | trigger=command | trigger_src=prikaz hrace, ukol nebo plan humanoida | workflow=WF.Trade | cost_time=delka obchodu | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.Traded,CONS.SocialBond | admissibility=partner dosazitelny, zbozi k dispozici | resources=znalost ceny;zbozi;zadny;obchod | tiers=1 prostredek; 2 Trade; 3 nabidnout, smluvit, predat; 4 dle druhu | applies=humanoid | v1=pozdeji
- ACT.Tame | need=none:ochoceni je zamer cloveka, ne potreba zvere | trigger=command | trigger_src=zamer cloveka, ukol nebo prikaz hrace | workflow=WF.Tame | cost_time=delka ochocovani | cost_fatigue=dle M03 sazeb | cost_material=spotrebovana potrava | consequences=CONS.Tamed,CONS.Fatigue | admissibility=zver dosazitelna, potrava k dispozici | resources=znalost druhu;potrava;zadny;ochocovani | tiers=1 zamer; 2 Tame; 3 priblizit, krmit, navazat vazbu; 4 dle druhu | applies=humanoid | v1=pozdeji
- ACT.Tend | need=none:pece je ukol chovu, ne potreba | trigger=command | trigger_src=ukol chovu | workflow=WF.Tend | cost_time=delka pece | cost_fatigue=dle M03 sazeb | cost_material=spotrebovane krmivo | consequences=CONS.Cared,CONS.Fatigue | admissibility=zver v chovu, ukol existuje | resources=znalost pece;krmivo;zadny;pece | tiers=1 zamer; 2 Tend; 3 dojit, nakrmit, ocistit; 4 dle druhu | applies=humanoid | v1=pozdeji
- ACT.CollectProduct | need=none:sber je ukol chovu, ne potreba | trigger=command | trigger_src=ukol chovu | workflow=WF.CollectProduct | cost_time=delka sberu | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.Collected,CONS.Fatigue | admissibility=produkt pripraven podle M20.EV.ProductReady | resources=znalost produktu;nastroj;zadny;sber | tiers=1 zamer; 2 CollectProduct; 3 dojit, sebrat, ulozit; 4 dle druhu | applies=humanoid | v1=pozdeji

Důsledky (CONS): co činnost přináší kromě výsledku a kterou potřebu zvedne. Pole raises=none znamená, že důsledek žádnou potřebu nezvedá, jen sytí nebo mění svět.

- CONS.Fatigue | brings=únava roste podle sazeb M03 | raises=NEED.Fatigue
- CONS.Injury | brings=zranění a bolest, vznik potřeby Péče o tělo | raises=NEED.BodyCare
- CONS.Corpse | brings=mrtvola jako zdroj krmení | raises=none
- CONS.LostPrey | brings=kořist ztracena, pauza po honu 600 s | raises=none
- CONS.Satiety | brings=hlad klesá, sytost | raises=none
- CONS.Hydration | brings=žízeň klesá | raises=none
- CONS.SafetyReached | brings=bezpečná vzdálenost dosažena, hrozba pominula | raises=none
- CONS.RestoredStamina | brings=sprintový zásobník obnoven | raises=none
- CONS.RecoveredFatigue | brings=únava klesá | raises=none
- CONS.FoodFound | brings=zdroj potravy nalezen | raises=none
- CONS.WaterFound | brings=zdroj vody nalezen | raises=none
- CONS.Knowledge | brings=znalost nebo dovednost získána | raises=none
- CONS.Cleanliness | brings=čistota, špína klesá | raises=none
- CONS.Healing | brings=zranění se hojí | raises=none
- CONS.NewArea | brings=nová oblast dosažena | raises=none
- CONS.Practice | brings=zkušenost a nácvik | raises=none
- CONS.SafetyLoss | brings=bezpečí klesá, hrozba trvá | raises=NEED.Safety
- CONS.SocialBond | brings=vazba posílena | raises=none
- CONS.Offspring | brings=potomek narozen | raises=none
- CONS.PreyFound | brings=kořist nalezena | raises=none
- CONS.CaughtOrLost | brings=kořist dostižena nebo ztracena | raises=none
- CONS.ManaSpent | brings=mana spotřebována | raises=none
- CONS.Product | brings=výrobek nebo surovina vznikla | raises=none
- CONS.Carried | brings=předmět přenesen | raises=none
- CONS.Stored | brings=předmět uložen | raises=none
- CONS.Traded | brings=zboží směněno | raises=none
- CONS.Tamed | brings=zvěř ochočena, vazba pán vytvořena | raises=none
- CONS.Cared | brings=zvěř ošetřena a nakrmena | raises=none
- CONS.Collected | brings=produkt sebrán | raises=none

Kontrola katalogu: každá potřeba má aspoň jednu činnost (NEED.Warmth má ACT.Hide, úkryt chrání i před chladem; NEED.Reproduction má ACT.Reproduce; NEED.Stimuli má ACT.Play, ACT.Learn a ACT.Explore; NEED.Movement má ACT.Explore a ACT.Migrate). Každá činnost má potřebu nebo need=none s důvodem (Migrate spouští sezóna, Skrývání Hide má NEED.Safety, Fight je událost, Explore, Play a Learn jsou spouštěče, Search a Pursue jsou podčinnosti WF.Hunt, Reproduce patří do M13, Idle nemá kandidáta, CastSpell, Work, Carry, Give, Store, Trade, Tame, Tend a CollectProduct jsou prostředky nebo úkoly). Každá činnost má aspoň jeden důsledek a platnost zvěř, humanoid nebo oba.

## X6 Události a pravidla přerušení

Katalog událostí jako pravidla INT: co událost přeruší, co se uloží, co se po přerušení stane. Obnova přerušené činnosti je OPEN.07: doporučení je obnova od přerušeného kroku, když krok nemá vedlejší účinek a svět se nezměnil, jinak od začátku činnosti, zrušit jen když cíl zmizel nebo činnost ztratila smysl. Boj je událost, která přeruší jakoukoli činnost nebo stav, i Rest a Escape. Samotné zranění útěk nespouští. Nejdřív přežít nebo vyhrát (dobojovat nebo utéct), pak léčit. Smrt přeruší vše a zruší záměry na mrtvou entitu. Kolaps přeruší vše, tvor se sám nehne. Ztráta cíle zruší záměr a M06 vybere znovu. Zdroj události vlastní výrobce uvedený v poli owner; nikdo jiný událost nevyrábí.

- INT.01 | event=M03.EV.Collapsed | interrupts=none | saves=body únavy | after=M12 převezme omdlení přes M12.OP.HandleCollapsed, činnosti se blokují | owner=potreby
- INT.02 | event=M03.EV.NeedUrgencyChanged | interrupts=none | saves=nic | after=M10 přepočte emoce a náladu | owner=potreby
- INT.03 | event=M04.EV.Perceived | interrupts=none | saves=nic | after=příjemci zaznamenají vnímanou entitu | owner=svet
- INT.04 | event=M04.EV.Alarm | interrupts=none | saves=nic | after=vnímání zvedne podezření, při Detected vrstva L1 přeruší činnost | owner=svet
- INT.05 | event=M06.EV.IntentSelected | interrupts=none | saves=nic, činnost běží dál | after=jen záznam, žádná změna běhu | owner=rozhodovani
- INT.06 | event=M06.EV.IntentInterrupted | interrupts=any | saves=odložený záměr (deferred_action, deferred_target, deferred_score) | after=přerušující činnost běží, pak obnova podle OPEN.07 nebo nové rozhodnutí | owner=rozhodovani
- INT.07 | event=M06.EV.IntentCompleted | interrupts=none | saves=nic, činnost běží dál | after=jen záznam, žádná změna běhu | owner=cinnosti
- INT.08 | event=M06.EV.HuntGivenUp | interrupts=none | saves=nic | after=pauza 600 s, Hunt je během pauzy nepřípustný | owner=cinnosti
- INT.09 | event=M06.EV.HuntPaused | interrupts=none | saves=nic | after=Hunt nepřípustný do until_tick | owner=cinnosti
- INT.10 | event=M06.EV.TargetLost | interrupts=none | saves=nic | after=záměr na ztracený cíl se ruší, M06 vybere znovu | owner=cinnosti
- INT.11 | event=M06.EV.ForcedRestTriggered | interrupts=any | saves=odložený záměr (deferred_action, deferred_target, deferred_score) | after=vynucený Rest do poklesu únavy pod práh, pak nové rozhodnutí | owner=rozhodovani
- INT.12 | event=M06.EV.DecisionRecorded | interrupts=none | saves=nic, činnost běží dál | after=jen záznam, žádná změna běhu | owner=rozhodovani
- INT.13 | event=M07.EV.DayPartChanged | interrupts=none | saves=nic | after=M03 aktualizuje zrcadlo is_night | owner=rozvrh
- INT.14 | event=M07.EV.SleepRegistered | interrupts=none | saves=nic | after=M03 přepočte únavu podle spánku | owner=rozvrh
- INT.15 | event=M07.EV.HabitStrengthened | interrupts=none | saves=nic | after=M06 přepočte váhy návyku | owner=preference
- INT.16 | event=M07.EV.FoodRejected | interrupts=none | saves=nic | after=M06 vyřadí odmítnuté jídlo z kandidátů | owner=preference
- INT.17 | event=M08.EV.MemoryRecorded | interrupts=none | saves=nic | after=příjemci mohou vzpomínku použít v rozhodování | owner=pamet
- INT.18 | event=M08.EV.MemoryForgotten | interrupts=none | saves=nic | after=M06 ztratí vzpomínku z hodnocení | owner=pamet
- INT.19 | event=M08.EV.LearnedResponseChanged | interrupts=none | saves=nic | after=M06 může navrhnout naučenou reakci | owner=pamet
- INT.20 | event=M08.EV.TraitDeltaRecorded | interrupts=none | saves=nic | after=M10 přepočte výsledný rys | owner=pamet
- INT.21 | event=M09.EV.RelationshipChanged | interrupts=none | saves=nic | after=M08 zaznamená vzpomínku, M06 přepočte kontext | owner=socialni_vazby
- INT.22 | event=M09.EV.BondCreated | interrupts=none | saves=nic | after=M19 a M06 zaznamenají novou vazbu | owner=socialni_vazby
- INT.23 | event=M09.EV.GroupJoined | interrupts=none | saves=nic | after=M06 může vybrat skupinové činnosti | owner=socialni_vazby
- INT.24 | event=M09.EV.GroupLeft | interrupts=none | saves=nic | after=M06 zruší skupinové kandidáty | owner=socialni_vazby
- INT.25 | event=M09.EV.ConflictStarted | interrupts=none | saves=nic | after=M06 může vybrat obranu nebo útěk | owner=socialni_vazby
- INT.26 | event=M09.EV.ConflictResolved | interrupts=none | saves=nic | after=M06 se vrátí k běžnému rozhodování | owner=socialni_vazby
- INT.27 | event=M09.EV.SharedAlarm | interrupts=any | saves=nic | after=příjemci vyhodnotí hrozbu, vrstva L1 může přerušit činnost | owner=socialni_vazby
- INT.28 | event=M10.EV.EmotionAdded | interrupts=none | saves=nic | after=M08 zaznamená vzpomínku, M06 přepočte násobiče | owner=emoce_nalada
- INT.29 | event=M10.EV.FearRaised | interrupts=none | saves=nic | after=M03 zvedne Safety přes M03.OP.RaiseSafety | owner=emoce_nalada
- INT.30 | event=M10.EV.MoodChanged | interrupts=none | saves=nic | after=M06 přepočte násobiče | owner=emoce_nalada
- INT.31 | event=M10.EV.StressThresholdCrossed | interrupts=none | saves=nic | after=M06 může vybrat odpočinek nebo útěk | owner=emoce_nalada
- INT.32 | event=M10.EV.ConvictionShifted | interrupts=none | saves=nic | after=M06 přepočte pásmo přesvědčení | owner=presvedceni
- INT.33 | event=M11.EV.CombatStarted | interrupts=any | saves=aktuální krok workflow, cíl a odložený záměr (workflow_step, current_target, deferred_action, deferred_target, deferred_score) | after=boj předá řízení M11, po M11.EV.CombatEnded nové rozhodnutí v M06 a obnova podle OPEN.07 | owner=boj
- INT.34 | event=M11.EV.CombatHit | interrupts=none | saves=nic | after=zdraví uplatní poškození přes M12.OP.ApplyDamage | owner=boj
- INT.35 | event=M11.EV.CombatEnded | interrupts=none | saves=nic, boj skončil | after=M06 rozhodne znovu, zraněný tvor jde do Péče o tělo | owner=boj
- INT.36 | event=M12.EV.InjuryReceived | interrupts=none | saves=nic | after=potřeba Péče o tělo roste, léčení až po boji | owner=zdravi
- INT.37 | event=M12.EV.Death | interrupts=any | saves=nic, entita končí | after=M14 vytvoří mrtvolu přes M14.OP.CreateCarcass, M18 zapíše úmrtí, M06 zruší záměr na mrtvou entitu | owner=zdravi
- INT.38 | event=M12.EV.Healed | interrupts=none | saves=nic | after=potřeba Péče o tělo klesá, tvor se může vrátit k rozhodování | owner=zdravi
- INT.39 | event=M12.EV.CollapsedReceived | interrupts=any | saves=nic | after=M06 zruší běžící záměr, tvor se sám nehne | owner=zdravi
- INT.40 | event=M13.EV.MatingStarted | interrupts=none | saves=nic | after=M09 zaznamená páření do vztahů | owner=rozmnozovani
- INT.41 | event=M13.EV.PregnancyStarted | interrupts=none | saves=nic | after=M03 a M05 přizpůsobí sazby a pohyb | owner=rozmnozovani
- INT.42 | event=M13.EV.Birth | interrupts=none | saves=nic | after=M09, M20 a M01 zaznamenají potomka | owner=rozmnozovani
- INT.43 | event=M13.EV.ParentalCareEnded | interrupts=none | saves=nic | after=M09 ukončí rodičovskou vazbu | owner=rozmnozovani
- INT.44 | event=M14.EV.CarcassCreated | interrupts=none | saves=nic | after=mrtvola je k dispozici ke krmení, M06 může vybrat Feed | owner=korist
- INT.45 | event=M14.EV.CarcassDepleted | interrupts=none | saves=nic | after=krmení končí, M06 vybere znovu | owner=korist
- INT.46 | event=M14.EV.CarcassSpoiled | interrupts=none | saves=nic | after=mrtvola není k jídlu, M06 vybere znovu | owner=korist
- INT.47 | event=M15.EV.SkillImproved | interrupts=none | saves=nic | after=M06 přepočte váhy dovednosti | owner=dovednosti
- INT.48 | event=M15.EV.KnowledgeGained | interrupts=none | saves=nic | after=M06 a M08 zaznamenají znalost | owner=znalosti_dialog
- INT.49 | event=M15.EV.ProfessionChanged | interrupts=none | saves=nic | after=M06 přepočte činnosti povolání | owner=povolani
- INT.50 | event=M16.EV.ManaDepleted | interrupts=none | saves=nic | after=M06 vyřadí kouzla z kandidátů, M11 přepočte boj | owner=magie
- INT.51 | event=M16.EV.SpellCast | interrupts=none | saves=nic | after=M11 uplatní účinek kouzla v boji, svět uplatní účinek | owner=magie
- INT.52 | event=M17.EV.InventoryFull | interrupts=none | saves=nic | after=M06 vyřadí činnosti sběru, svět zaznamená plnost | owner=inventar
- INT.53 | event=M17.EV.ItemTransferred | interrupts=none | saves=nic | after=svět a M06 zaznamenají přesun předmětu | owner=inventar
- INT.54 | event=M17.EV.Overloaded | interrupts=none | saves=nic | after=M05 zakáže sprint, M06 přepočte pohyb | owner=inventar
- INT.55 | event=M18.EV.HistoryRecordAdded | interrupts=none | saves=nic | after=M08 může odkazovat na záznam | owner=historie
- INT.56 | event=M18.EV.BirthRecorded | interrupts=none | saves=nic | after=M13 a svět zaznamenají narození | owner=historie
- INT.57 | event=M18.EV.DeathRecorded | interrupts=none | saves=nic | after=svět a M14 zaznamenají úmrtí | owner=historie
- INT.58 | event=M19.EV.TamingThresholdReached | interrupts=none | saves=nic | after=M09 vytvoří vazbu pán, M06 přepočte kontext | owner=ochoceni
- INT.59 | event=M19.EV.TamenessLost | interrupts=none | saves=nic | after=M09 zruší vazbu pán, M06 přepočte kontext | owner=ochoceni
- INT.60 | event=M20.EV.ProductReady | interrupts=none | saves=nic | after=svět a M17 zaznamenají hotový produkt | owner=chov
- INT.61 | event=M20.EV.CareNeeded | interrupts=none | saves=nic | after=M06 může vybrat péči, svět zaznamená úkol | owner=chov
- INT.62 | event=M20.EV.BirthInCaptivity | interrupts=none | saves=nic | after=M13 a M18 zaznamenají narození v chovu | owner=chov

Pravidlo pro přerušení vrstvou L1: když M04.AwarenessPhase je Detected, Escape přeruší jakoukoli činnost. Pravidlo pro přerušení vrstvou L2: když stupeň únavy dosáhne prahu z OPEN.02, vynucený Rest přeruší jakoukoli činnost kromě Escape. Pravidlo pro boj: M11.EV.CombatStarted přeruší jakoukoli činnost nebo stav včetně Rest a Escape, situační bonus nebo postih nese payload situational_modifier. Pravidlo pro smrt: M12.EV.Death přeruší vše a mrtvola vzniká jen přes M14.OP.CreateCarcass.

## X7 Záznam rozhodnutí

Kontrakt záznamu rozhodnutí (decision trace): M06 zapisuje jeden záznam při každém rozhodnutí ve vrstvách L1, L2 i L3 a při každém vyřazení kandidáta. Záznam žije v klíči KEY.rozhodovani.decision_trace, zapisuje ho M06.OP.RecordDecision a čte ho M06.OP.GetDecisionTrace. Odesílá se událostí M06.EV.DecisionRecorded do M08 pro pozdější učení. Retence a velikost jsou OPEN.61, do rozhodnutí zůstává poslední rozhodnutí a jeho důvody.

- RULEREF.RULE.M06.DecisionTrace | note=plny zaznam pravidla je v M06.S6, pole zaznamu jsou TRACEFIELD nize

- TRACEFIELD.tick | type=long | meaning=tik rozhodnutí
- TRACEFIELD.layer | type=enum | meaning=vrstva L1, L2 nebo L3
- TRACEFIELD.candidate | type=id | meaning=id činnosti a cíle kandidáta
- TRACEFIELD.candidate_origin | type=enum | meaning=svět, potřeba, událost nebo odložený záměr
- TRACEFIELD.admissibility | type=enum | meaning=přípustný nebo nepřípustný
- TRACEFIELD.rejection_reason | type=string | meaning=důvod vyřazení, prázdné když je kandidát přípustný
- TRACEFIELD.need_strength | type=float | meaning=síla potřeby 0 až 1
- TRACEFIELD.target_value | type=float | meaning=hodnota cíle
- TRACEFIELD.distance_factor | type=float | meaning=faktor vzdálenosti 1/(1+d/d½)
- TRACEFIELD.cost | type=string | meaning=cena ve tvaru čas;únava;materiál
- TRACEFIELD.weights | type=string | meaning=váhy z M07 podle činnosti a cíle
- TRACEFIELD.multipliers | type=string | meaning=násobiče: instinkt, bdělost, emoce
- TRACEFIELD.score | type=float | meaning=výsledné skóre
- TRACEFIELD.selected | type=bool | meaning=zda kandidát zvítězil

Kdy se zapisuje: při každém SelectIntent, při každém vynuceném výběru L1 a L2 a při každém vzdání honu (M06.EV.HuntGivenUp). Retence: poslední rozhodnutí je vždy k dispozici přes GetDecisionTrace, starší záznamy podle OPEN.61. Velikost: jeden záznam na rozhodnutí, pole jsou jen výše uvedená, žádné volné texty. Rozhraní čtení: M06.OP.GetDecisionTrace vrací poslední záznam nebo žádný, M08 čte záznam jen přes událost M06.EV.DecisionRecorded.

## X8 Workflow: stavy a přechody

Workflow je detailní diagram činnosti s tabulkou přechodů. Stav běžícího workflow je v BehaviorState v M06 (klíče current_workflow a workflow_step). Každý stav kromě end má výstup a každý end se vrací do M06. Přechody z přehledu chování (prechody.yaml) a z lovu (lov_v2) jsou převzaty doslova, včetně id přechodů z yaml. Přechody ze skupiny AnyActivity platí pro všechny její podstavy. Stavy Eat, Drink, SocialContact, Reproduce, Explore, Groom a Migrate dostaly explicitní návrat do M06 jako TR.Prehled.36 až TR.Prehled.42 podle skupinového přechodu o_Any_m06, aby každý stav měl výstup i bez znalosti dědičnosti. V1 štítky přechodů Escape a vynuceného Rest jsou opraveny podle rozhodnutí Jana z 11. 12. 2026 (DEV.32, DEV.106), yaml je má s v1=false. Stav vyr_end neměl v yaml výstup a dostal end s návratem do M06 (DEV.108). Podstavy skupiny stopovani (naslepo, cilene) a vedlejší účinek uceni_side neměly v yaml výstup a dostaly přechod podle přechodu skupiny (DEV.107). Stav groom_osetreni neměl výstup a dostal přechod do M06 podle doporučené varianty A z OPEN.08 (DEV.109). Podmínka přechodu e_ulov v yaml zmiňuje pokles hladu při ulovení, specifikace říká pokles hladu až krmením (DEV.110).

- WF.Carry | start=ST.Carry.Start | ends=ST.Carry.PutDown | states=4 | v1=pozdeji | src=prechody.yaml
- WF.CastSpell | start=ST.CastSpell.Start | ends=ST.CastSpell.Effect | states=4 | v1=pozdeji | src=prechody.yaml
- WF.CollectProduct | start=ST.CollectProduct.Start | ends=ST.CollectProduct.Store | states=4 | v1=pozdeji | src=prechody.yaml
- WF.Drink | start=ST.Drink.Start | ends=ST.Drink.Done | states=5 | v1=pozdeji | src=prechody.yaml
- WF.Eat | start=ST.Eat.Start | ends=ST.Eat.Done | states=5 | v1=pozdeji | src=prechody.yaml
- WF.Escape | start=ST.Escape.Start | ends=ST.Escape.SafeReached | states=5 | v1=v1 | src=prechody.yaml
- WF.Explore | start=ST.Explore.Start | ends=ST.Explore.Record | states=4 | v1=pozdeji | src=prechody.yaml
- WF.Feed | start=ST.Feed.Start | ends=ST.Feed.Done | states=4 | v1=v1 | src=prechody.yaml
- WF.Fight | start=ST.Fight.Start | ends=ST.Fight.Done | states=5 | v1=castecne | src=prechody.yaml
- WF.Give | start=ST.Give.Start | ends=ST.Give.HandOver | states=3 | v1=pozdeji | src=prechody.yaml
- WF.Groom | start=ST.Groom.Start | ends=ST.Groom.Done | states=6 | v1=pozdeji | src=prechody.yaml
- WF.Hide | start=ST.Hide.Start | ends=ST.Hide.Done | states=4 | v1=pozdeji | src=prechody.yaml
- WF.Hunt | start=ST.Hunt.hlad,ST.Hunt.zabava,ST.Hunt.uceni,ST.Hunt.vyr_start | ends=ST.Hunt.zvedavost,ST.Hunt.ulovek,ST.Hunt.vyr_end,ST.Hunt.bezpecna,ST.Hunt.m06,ST.Hunt.zranen_pece | states=46 | v1=v1 | src=prechody.yaml
- WF.Idle | start=ST.Idle.Start | ends=ST.Idle.Waiting | states=2 | v1=v1 | src=prechody.yaml
- WF.Learn | start=ST.Learn.Start | ends=ST.Learn.Done | states=5 | v1=pozdeji | src=prechody.yaml
- WF.Migrate | start=ST.Migrate.Start | ends=ST.Migrate.Arrived | states=5 | v1=pozdeji | src=prechody.yaml
- WF.Play | start=ST.Play.Start | ends=ST.Play.Done | states=4 | v1=pozdeji | src=prechody.yaml
- WF.Prehled | start=ST.Prehled.m06_decide | ends=none | states=19 | v1=v1 | src=prechody.yaml
- WF.Reproduce | start=ST.Reproduce.Start | ends=ST.Reproduce.Done | states=5 | v1=pozdeji | src=prechody.yaml
- WF.Rest | start=ST.Rest.Start | ends=ST.Rest.WakeUp | states=5 | v1=castecne | src=prechody.yaml
- WF.SeekFood | start=ST.SeekFood.Start | ends=ST.SeekFood.Found,ST.SeekFood.NotFound | states=4 | v1=pozdeji | src=prechody.yaml
- WF.SeekWater | start=ST.SeekWater.Start | ends=ST.SeekWater.Found,ST.SeekWater.NotFound | states=4 | v1=pozdeji | src=prechody.yaml
- WF.Sleep | start=ST.Sleep.Start | ends=ST.Sleep.WakeUp | states=4 | v1=pozdeji | src=prechody.yaml
- WF.SocialContact | start=ST.SocialContact.Start | ends=ST.SocialContact.Done | states=5 | v1=pozdeji | src=prechody.yaml
- WF.Store | start=ST.Store.Start | ends=ST.Store.Stored | states=3 | v1=pozdeji | src=prechody.yaml
- WF.Tame | start=ST.Tame.Start | ends=ST.Tame.Bond | states=4 | v1=pozdeji | src=prechody.yaml
- WF.Tend | start=ST.Tend.Start | ends=ST.Tend.Clean | states=4 | v1=pozdeji | src=prechody.yaml
- WF.Trade | start=ST.Trade.Start | ends=ST.Trade.HandOver | states=4 | v1=pozdeji | src=prechody.yaml
- WF.Work | start=ST.Work.Start | ends=ST.Work.Finish | states=4 | v1=pozdeji | src=prechody.yaml

- ST.Prehled.m06_decide | type=decision | desc=Rozhodování činností (M06) vrstvy 1 → 2 → 3 | v1=v1
- ST.Prehled.AnyActivity | type=step | desc=Libovolná činnost zvěře (vrstva 3 , užitek: síla potřeby × hodnota cíle × 1/(1+d/d½)) | v1=v1
- ST.Prehled.Learn | type=step | desc=Learn , učení (nácvik) mimo matici; v lovu · detail: zatím nenakreslen | v1=pozdeji
- ST.Prehled.Play | type=step | desc=Play , zábava (hra) mimo minimální sadu · detail: zatím nenakreslen | v1=pozdeji
- ST.Prehled.Hunt | type=step | desc=Hunt , lovit vlk · detail: lov_v2.drawio | v1=v1
- ST.Prehled.Eat | type=step | desc=Eat , jíst / pást se laň, zajíc · detail: zatím nenakreslen | v1=pozdeji
- ST.Prehled.Drink | type=step | desc=Drink , pít laň, zajíc, vlk · detail: zatím nenakreslen | v1=pozdeji
- ST.Prehled.SocialContact | type=step | desc=SocialContact , sociální kontakt jen člen skupiny (M03 slot SocialContact) · detail: zatím | v1=pozdeji
- ST.Prehled.Reproduce | type=step | desc=Reproduce , rozmnožování jen ve skupině (M13) · detail: zatím nenakreslen | v1=pozdeji
- ST.Prehled.Explore | type=step | desc=Explore , prozkoumávat mimo minimální sadu · detail: zatím nenakreslen | v1=pozdeji
- ST.Prehled.Groom | type=step | desc=Groom , péče o tělo mimo minimální sadu · detail: zatím nenakreslen | v1=pozdeji
- ST.Prehled.Migrate | type=step | desc=Migrate , migrovat později (sezóny) · detail: zatím nenakreslen | v1=pozdeji
- ST.Prehled.Escape | type=step | desc=Escape , utéct všichni · vrstva 1 (přerušení) · detail: zatím nenakreslen | v1=pozdeji
- ST.Prehled.Rest | type=step | desc=Rest , odpočívat / spát všichni · vrstva 2 (vynucení) · detail: zatím nenakreslen | v1=pozdeji
- ST.Prehled.potreba_pece_o_telo | type=step | desc=Potřeba: Péče o tělo (důvod: léčení) po skončení boje / útěku · užitek podle vážnosti zran | v1=pozdeji
- ST.Prehled.groom_osetreni | type=step | desc=Groom , Ošetření nízká vážnost: letmo, až bude čas vysoká vážnost: po nalezení nejbezpečně | v1=pozdeji
- ST.Prehled.bezpecne_misto | type=step | desc=Hledání nejbezpečnějšího dostupného místa relativní , ne pevný práh cíl Bod: úkryt, HomeSi | v1=pozdeji
- ST.Prehled.napadeny | type=decision | desc=Napadený: bránit se / utéct? probere se (spící); modifikátory podle situace (překvapení) , | v1=pozdeji
- ST.Prehled.Fight | type=step | desc=Boj (Fight) obecný boj , událost z jakéhokoli stavu lov je jeden ze zdrojů (lov_v2: boj) | v1=pozdeji
- ST.Hunt.hlad | type=start | desc=Hlad | v1=v1
- ST.Hunt.zabava | type=start | desc=Zábava (hra) lov bez hladu | v1=pozdeji
- ST.Hunt.uceni | type=start | desc=Učení (nácvik) bez nutnosti úmrtí | v1=pozdeji
- ST.Hunt.uceni_side | type=step | desc=Učení při lovu mládě se učí i při lovu z hladu | v1=pozdeji
- ST.Hunt.hledani | type=step | desc=Hledání / toulání kořisti | v1=v1
- ST.Hunt.vnimana | type=decision | desc=Kořist vnímána? (zrak, sluch, čich najednou; rozhoduje nejsilnější podnět) | v1=v1
- ST.Hunt.poznana | type=decision | desc=Kořist poznána? | v1=pozdeji
- ST.Hunt.cilena | type=decision | desc=Cílená kořist? | v1=pozdeji
- ST.Hunt.vicestop | type=decision | desc=Více stop? | v1=pozdeji
- ST.Hunt.vybrat | type=step | desc=Vybrat nejlepší stopu podle vah | v1=pozdeji
- ST.Hunt.utika | type=decision | desc=Kořist utíká? | v1=v1
- ST.Hunt.pronasledovat | type=decision | desc=Pronásledovat? | v1=pozdeji
- ST.Hunt.stopovani | type=step | desc=Stopování | v1=pozdeji
- ST.Hunt.naslepo | type=step | desc=Stopování naslepo | v1=pozdeji
- ST.Hunt.cilene | type=step | desc=Cílené stopování | v1=pozdeji
- ST.Hunt.stopovat_dal | type=decision | desc=Stopovat dál? | v1=pozdeji
- ST.Hunt.cihani | type=step | desc=Číhání / pozorování | v1=pozdeji
- ST.Hunt.zvedavost | type=end | desc=Zvědavost → nové rozhodnutí | v1=pozdeji | returns=M06
- ST.Hunt.nebezpecnost | type=decision | desc=Nebezpečnost přijatelná? (ve v1 přeskočeno) | v1=pozdeji
- ST.Hunt.plizeni | type=step | desc=Plížení | v1=v1
- ST.Hunt.blizko | type=decision | desc=Dost blízko na výpad? | v1=v1
- ST.Hunt.vsimla | type=decision | desc=Kořist si všimla lovce? | v1=v1
- ST.Hunt.ztrata | type=decision | desc=Kořist zmizela? | v1=v1
- ST.Hunt.dobit | type=decision | desc=Dobít na místě? (otevřené) | v1=pozdeji
- ST.Hunt.vypad | type=step | desc=Výpad | v1=v1
- ST.Hunt.dostizeni | type=step | desc=Dostižení | v1=v1
- ST.Hunt.boj | type=step | desc=Boj (vlastní události) | v1=v1
- ST.Hunt.boj_vysl | type=decision | desc=Výsledek boje s kořistí? | v1=v1
- ST.Hunt.uloveni | type=step | desc=Ulovení (kořist mrtvá) | v1=v1
- ST.Hunt.ulovek | type=end | desc=Úlovek mrtvola · → krmení, zpracování, … | v1=v1 | returns=M06
- ST.Hunt.nebezp_hon | type=decision | desc=Nebezpečnost přijatelná? (hon; ve v1 přeskočeno) | v1=pozdeji
- ST.Hunt.stihani | type=step | desc=Stíhání | v1=v1
- ST.Hunt.dosazeno | type=decision | desc=Kořist dostižena? | v1=v1
- ST.Hunt.vz_vnimani | type=decision | desc=Vzdání 1: kořist mimo vnímání? | v1=v1
- ST.Hunt.unava | type=decision | desc=Vzdání 2: únava (Tired / prázdný sprint)? | v1=v1
- ST.Hunt.vz_cas | type=decision | desc=Vzdání 3: časová pojistka vypršela? | v1=v1
- ST.Hunt.vzdani | type=step | desc=Vzdání honu | v1=v1
- ST.Hunt.pauza | type=step | desc=Pauza 600 s | v1=v1
- ST.Hunt.vyr_start | type=start | desc=Během lovu: hluk, hrozba, zásah | v1=pozdeji
- ST.Hunt.vyruseni | type=decision | desc=Vyrušení? | v1=pozdeji
- ST.Hunt.vyr_end | type=end | desc=Lov pokračuje beze změny | v1=pozdeji | returns=M06
- ST.Hunt.utek | type=step | desc=Útěk | v1=pozdeji
- ST.Hunt.bezpecna | type=end | desc=Bezpečná vzdálenost | v1=pozdeji | returns=M06
- ST.Hunt.m06 | type=end | desc=Rozhodování M06 (nový výběr činnosti) | v1=v1 | returns=M06
- ST.Hunt.hledani_konec | type=decision | desc=Ukončit hledání? (dlouho nic nenalezeno) | v1=v1
- ST.Hunt.zranen_pece | type=end | desc=Po skončení boje: zraněn → péče (podle vážnosti zranění) → přehled: potreba_pece_o_telo | v1=pozdeji | returns=M06

- TR.Prehled.01 | from=ST.Prehled.m06_decide | cond=M06 vybere učení (nácvik); potřeba v M03 není → otevreno | to=ST.Prehled.Learn | layer=L3 | event=none | v1=pozdeji | src=o_m06_Learn
- TR.Prehled.02 | from=ST.Prehled.m06_decide | cond=M06 vybere zábavu (hra); potřeba v M03 není → otevreno; mimo minimální sadu zvěře [M06 souhrn, bod 3 | to=ST.Prehled.Play | layer=L3 | event=none | v1=pozdeji | src=o_m06_Play
- TR.Prehled.03 | from=ST.Prehled.m06_decide | cond=M03.GetUrgency(Hunger) × hodnota cíle (kořist, Entita) × 1/(1+d/d½) je nejvyšší; jen vlk [M06 souhrn | to=ST.Prehled.Hunt | layer=L3 | event=none | v1=v1 | src=o_m06_Hunt
- TR.Prehled.04 | from=ST.Prehled.m06_decide | cond=M03.GetUrgency(Hunger) × hodnota cíle (zdroj potravy, Bod) × 1/(1+d/d½) je nejvyšší; laň, zajíc; vlk | to=ST.Prehled.Eat | layer=L3 | event=none | v1=pozdeji | src=o_m06_Eat
- TR.Prehled.05 | from=ST.Prehled.m06_decide | cond=M03.GetUrgency(Thirst) × hodnota cíle (zdroj vody, Bod) × 1/(1+d/d½) je nejvyšší; laň, zajíc, vlk | to=ST.Prehled.Drink | layer=L3 | event=none | v1=pozdeji | src=o_m06_Drink
- TR.Prehled.06 | from=ST.Prehled.m06_decide | cond=skupina = clen (příslušnost ke skupině) a M03.SocialContact (naléhavost) × hodnota cíle je nejvyšší; | to=ST.Prehled.SocialContact | layer=L3 | event=none | v1=pozdeji | src=o_m06_SocialContact
- TR.Prehled.07 | from=ST.Prehled.m06_decide | cond=skupina = clen a M06 užitek nejvyšší (rozmnožování, M13); jen člen skupiny [ROZHODNUTO Jan 2026-12-1 | to=ST.Prehled.Reproduce | layer=L3 | event=none | v1=pozdeji | src=o_m06_Reproduce
- TR.Prehled.08 | from=ST.Prehled.m06_decide | cond=M06 vybere prozkoumávání; mimo minimální sadu, potřeba otevreno | to=ST.Prehled.Explore | layer=L3 | event=none | v1=pozdeji | src=o_m06_Explore
- TR.Prehled.09 | from=ST.Prehled.m06_decide | cond=M06 vybere péči o tělo podle potřeby Péče o tělo (M03, plánováno po v1: roste časem, ze špíny a ze z | to=ST.Prehled.Groom | layer=L3 | event=none | v1=pozdeji | src=o_m06_Groom
- TR.Prehled.10 | from=ST.Prehled.m06_decide | cond=sezónní; bez systému sezóny v první verzi → otevreno; později [M06 souhrn, bod 3] | to=ST.Prehled.Migrate | layer=L3 | event=none | v1=pozdeji | src=o_m06_Migrate
- TR.Prehled.11 | from=ST.Prehled.m06_decide | cond=M04.AwarenessPhase = Detected (práh podezření 70, M04) → Escape přebije vše, i hlad a žízeň [M06 sou | to=ST.Prehled.Escape | layer=L1 | event=none | v1=v1 | src=o_m06_Escape
- TR.Prehled.12 | from=ST.Prehled.m06_decide | cond=M03.FatigueStage ≥ FullyExhausted (FullyExhausted nebo Collapsed; ne Tired) a není Detected → Rest p | to=ST.Prehled.Rest | layer=L2 | event=none | v1=v1 | src=o_m06_RestForced
- TR.Prehled.13 | from=ST.Prehled.m06_decide | cond=M03.GetUrgency(FatiguePoints) × hodnota cíle (místo odpočinku, Bod; HomeSite nebo aktuální pozice) × | to=ST.Prehled.Rest | layer=L3 | event=none | v1=pozdeji | src=o_m06_Rest
- TR.Prehled.14 | from=ST.Prehled.AnyActivity | cond=M04.AwarenessPhase = Detected během jakékoli činnosti → přerušení útěkem [M06 souhrn, bod 4, vrstva  | to=ST.Prehled.Escape | layer=L1 | event=none | v1=v1 | src=o_Any_Escape
- TR.Prehled.15 | from=ST.Prehled.Hunt | cond=výstup lov_v2: utek , vyrušení / M04 Detected, život ohrožující kořist/okolí nebo prohraný boj; samo | to=ST.Prehled.Escape | layer=L1 | event=none | v1=v1 | src=o_Hunt_Escape
- TR.Prehled.16 | from=ST.Prehled.AnyActivity | cond=M03.FatigueStage ≥ FullyExhausted (FullyExhausted nebo Collapsed) během jakékoli činnosti kromě Esca | to=ST.Prehled.Rest | layer=L2 | event=none | v1=v1 | src=o_Any_Rest
- TR.Prehled.17 | from=ST.Prehled.Rest | cond=M04.AwarenessPhase = Detected během odpočinku → útěk [M06 souhrn, bod 4, vrstva 1] | to=ST.Prehled.Escape | layer=L1 | event=none | v1=v1 | src=o_Rest_Escape
- TR.Prehled.18 | from=ST.Prehled.Escape | cond=útěk dosáhl bezpečné vzdálenosti (laň 30, zajíc 20, vlk 30, člověk 35, skřet 30 m; uvnitř poloměru v | to=ST.Prehled.m06_decide | layer=L3 | event=none | v1=v1 | src=o_Escape_m06
- TR.Prehled.19 | from=ST.Prehled.Rest | cond=M03.FatigueStage klesl pod vynucený stupeň a odpočinek skončil (potřeba uspokojena nebo cíl zmizel)  | to=ST.Prehled.m06_decide | layer=L3 | event=none | v1=v1 | src=o_Rest_m06
- TR.Prehled.20 | from=ST.Prehled.AnyActivity | cond=cíl zmizel / činnost hotová / skupina se rozpadla → rozhodování vybírá znovu (přepočet cca 1 s); Hun | to=ST.Prehled.m06_decide | layer=L3 | event=none | v1=v1 | src=o_Any_m06
- TR.Prehled.21 | from=ST.Prehled.Hunt | cond=výstup lov_v2: ulovek (mrtvola) a kořist je jídlo a druh má Eat (vlk jí až po lovu); zpracování úlov | to=ST.Prehled.Eat | layer=L3 | event=none | v1=pozdeji | src=o_Hunt_Eat
- TR.Prehled.22 | from=ST.Prehled.Play | cond=vybraná zábava je lov bez hladu (spouštěč zabava v lov_v2); jen dravec; otevreno | to=ST.Prehled.Hunt | layer=L3 | event=none | v1=pozdeji | src=o_Play_Hunt
- TR.Prehled.23 | from=ST.Prehled.Learn | cond=vybraný nácvik je lov (spouštěč uceni v lov_v2); otevreno | to=ST.Prehled.Hunt | layer=L3 | event=none | v1=pozdeji | src=o_Learn_Hunt
- TR.Prehled.24 | from=ST.Prehled.Hunt | cond=výstup lov_v2 zranen_pece (e_bv_lovec): boj skončil a lovec je zraněn → potřeba Péče o tělo (důvod:  | to=ST.Prehled.potreba_pece_o_telo | layer=L3 | event=none | v1=pozdeji | src=o_Hunt_pece
- TR.Prehled.25 | from=ST.Prehled.AnyActivity | cond=boj je událost, která může přijít z jakékoli činnosti (rám AnyActivity); podle situace se stanoví bo | to=ST.Prehled.napadeny | layer=none | event=M11.EV.CombatStarted | v1=pozdeji | src=o_Any_napadeni
- TR.Prehled.26 | from=ST.Prehled.Rest | cond=boj je událost i z Rest (rám AnyActivity pokrývá i Rest); spící napadený dává útočníkovi bonus za př | to=ST.Prehled.napadeny | layer=none | event=M11.EV.CombatStarted | v1=pozdeji | src=o_Rest_napadeni
- TR.Prehled.27 | from=ST.Prehled.Escape | cond=boj je událost i z Escape (rám AnyActivity pokrývá i Escape); podle situace bonusy/postihy (otevreno | to=ST.Prehled.napadeny | layer=none | event=M11.EV.CombatStarted | v1=pozdeji | src=o_Escape_napadeni
- TR.Prehled.28 | from=ST.Prehled.napadeny | cond=napadený se podle situace brání → Boj (Fight); mimo v1 [ROZHODNUTO Jan 2026-12-10] | to=ST.Prehled.Fight | layer=none | event=none | v1=pozdeji | src=o_nap_Fight
- TR.Prehled.29 | from=ST.Prehled.napadeny | cond=napadený se podle situace rozhodne utéct → Escape; mimo v1 [ROZHODNUTO Jan 2026-12-10] | to=ST.Prehled.Escape | layer=none | event=none | v1=pozdeji | src=o_nap_Escape
- TR.Prehled.30 | from=ST.Prehled.Fight | cond=výstup obecného Boje (Fight): boj skončil a tvor je zraněn → potřeba Péče o tělo (důvod: léčení); už | to=ST.Prehled.potreba_pece_o_telo | layer=L3 | event=none | v1=pozdeji | src=o_Any_pece
- TR.Prehled.31 | from=ST.Prehled.potreba_pece_o_telo | cond=vaznost_zraneni nízká (např. mělký škrábanec; stupnice a práh otevreno, navazuje na M12) → nízký uži | to=ST.Prehled.groom_osetreni | layer=L3 | event=none | v1=pozdeji | src=o_pece_osetreni
- TR.Prehled.32 | from=ST.Prehled.potreba_pece_o_telo | cond=vaznost_zraneni vysoká (např. hluboká rána; stupnice a práh otevreno, navazuje na M12) → vysoký užit | to=ST.Prehled.bezpecne_misto | layer=L3 | event=none | v1=pozdeji | src=o_osetr_misto
- TR.Prehled.33 | from=ST.Prehled.bezpecne_misto | cond=nejbezpečnější dostupné místo nalezeno (relativní volba, bez pevného prahu) → Groom , Ošetření; vyko | to=ST.Prehled.groom_osetreni | layer=L3 | event=none | v1=pozdeji | src=o_misto_osetreni
- TR.Prehled.34 | from=ST.Prehled.bezpecne_misto | cond=nejbezpečnější dostupné místo nalezeno (relativní volba, bez pevného prahu) → odpočinek (Rest) místo | to=ST.Prehled.Rest | layer=L3 | event=none | v1=pozdeji | src=o_misto_rest
- TR.Hunt.01 | from=ST.Hunt.hlad | cond=M03.Hunger vysoký (M03.HungerLevel / GetUrgency přes M06 vrstvy 3); spouští lov [ROZHODNUTO Jan 2026 | to=ST.Hunt.hledani | layer=L3 | event=none | v1=v1 | src=e_hlad
- TR.Hunt.02 | from=ST.Hunt.zabava | cond=zábava (hra) vybrána M06; potřeba není v M03 → otevreno | to=ST.Hunt.hledani | layer=L3 | event=none | v1=pozdeji | src=e_zabava
- TR.Hunt.03 | from=ST.Hunt.uceni | cond=učení (nácvik) vybráno M06; potřeba není v M03 → otevreno | to=ST.Hunt.hledani | layer=L3 | event=none | v1=pozdeji | src=e_uceni
- TR.Hunt.04 | from=ST.Hunt.hlad | cond=lovec je mládě (M02 věk/stádium → otevreno) a lov je z hladu | to=ST.Hunt.uceni_side | layer=none | event=none | v1=pozdeji | src=e_hlad_uc
- TR.Hunt.05 | from=ST.Hunt.hledani | cond=hledání kořisti běží; M04 vyhodnotí zrak, sluch a čich najednou (Jan 2026-12-10) | to=ST.Hunt.vnimana | layer=none | event=none | v1=v1 | src=e_hled_vnim
- TR.Hunt.06 | from=ST.Hunt.vnimana | cond=M04: kořist vnímána, nejsilnější podnět je zrak (viditelnost↔VisionRange/VisionAngleDeg; síla s = 1  | to=ST.Hunt.utika | layer=none | event=none | v1=v1 | src=e_vn_zrak
- TR.Hunt.07 | from=ST.Hunt.vnimana | cond=M04: nejsilnější podnět je zvuk (SoundOutputRadius↔HearingInputRadius) [Jan 2026-12-10] | to=ST.Hunt.poznana | layer=none | event=none | v1=pozdeji | src=e_vn_sluch
- TR.Hunt.08 | from=ST.Hunt.vnimana | cond=M04: nejsilnější podnět je pach (SmellOutputRadius↔SmellInputRadius) [Jan 2026-12-10] | to=ST.Hunt.poznana | layer=none | event=none | v1=pozdeji | src=e_vn_pach
- TR.Hunt.09 | from=ST.Hunt.vnimana | cond=M04: žádný smysl kořist nevnímá = nevnímá [ROZHODNUTO Jan 2026-12-10: větev „Kořist vnímána? → ne“ a | to=ST.Hunt.hledani_konec | layer=none | event=none | v1=v1 | src=e_vn_ne
- TR.Hunt.10 | from=ST.Hunt.poznana | cond=M04/M08: druh kořisti se nepodařilo vyhodnotit (pole otevreno) = neuspěje → stopuje naslepo | to=ST.Hunt.naslepo | layer=none | event=none | v1=pozdeji | src=e_poz_ne
- TR.Hunt.11 | from=ST.Hunt.poznana | cond=M04/M08: druh kořisti vyhodnocen = uspěje (pole otevreno) | to=ST.Hunt.cilena | layer=none | event=none | v1=pozdeji | src=e_poz_ano
- TR.Hunt.12 | from=ST.Hunt.cilena | cond=M06: lov míří na konkrétní kořist (pole otevreno) = má → stopy se nevyhodnocují | to=ST.Hunt.cilene | layer=none | event=none | v1=pozdeji | src=e_cil_ano
- TR.Hunt.13 | from=ST.Hunt.cilena | cond=M06: lov není cílený na konkrétní kořist = nemá | to=ST.Hunt.vicestop | layer=none | event=none | v1=pozdeji | src=e_cil_ne
- TR.Hunt.14 | from=ST.Hunt.vicestop | cond=M04: lovec vnímá více stop = má | to=ST.Hunt.vybrat | layer=none | event=none | v1=pozdeji | src=e_vic_ano
- TR.Hunt.15 | from=ST.Hunt.vicestop | cond=M04: lovec vnímá jedinou stopu = nemá více | to=ST.Hunt.cilene | layer=none | event=none | v1=pozdeji | src=e_vic_ne
- TR.Hunt.16 | from=ST.Hunt.vybrat | cond=vybrána stopa s nejvyšší vahou (váhy rozhodování M06 = otevreno) | to=ST.Hunt.cilene | layer=none | event=none | v1=pozdeji | src=e_vyb
- TR.Hunt.17 | from=ST.Hunt.utika | cond=M04.AwarenessPhase kořisti ≠ Detected (kořist lovce nezjistila) | to=ST.Hunt.nebezpecnost | layer=none | event=none | v1=pozdeji | src=e_utika_ne
- TR.Hunt.18 | from=ST.Hunt.utika | cond=M04.AwarenessPhase kořisti = Detected a kořist utíká (M05 MovementMode kořisti = běh/sprint) | to=ST.Hunt.pronasledovat | layer=none | event=none | v1=pozdeji | src=e_utika_ano
- TR.Hunt.19 | from=ST.Hunt.utika | cond=M04.AwarenessPhase kořisti = Detected a kořist utíká; ve v1 se „Pronásledovat?“ a hodnocení nebezpeč | to=ST.Hunt.stihani | layer=none | event=none | v1=v1 | src=e_v1_utika_stih
- TR.Hunt.20 | from=ST.Hunt.utika | cond=kořist nepozorována a neutíká; ve v1 se hodnocení nebezpečnosti přeskakuje [ROZHODNUTO Jan 2026-12-1 | to=ST.Hunt.plizeni | layer=none | event=none | v1=v1 | src=e_v1_utika_pliz
- TR.Hunt.21 | from=ST.Hunt.pronasledovat | cond=M06: lovec chce honit (užitek hon > ostatní, váhy otevreno) = chce | to=ST.Hunt.nebezp_hon | layer=none | event=none | v1=pozdeji | src=e_pron_ano
- TR.Hunt.22 | from=ST.Hunt.pronasledovat | cond=M06: lovec honit nechce = nechce → pokračuje stopováním | to=ST.Hunt.stopovani | layer=none | event=none | v1=pozdeji | src=e_pron_ne
- TR.Hunt.23 | from=ST.Hunt.stopovani | cond=kontrola času stopování a záměru (pole otevreno) | to=ST.Hunt.stopovat_dal | layer=none | event=none | v1=pozdeji | src=e_stop_dal
- TR.Hunt.24 | from=ST.Hunt.stopovat_dal | cond=čas stopování nevypršel a záměr trvá = má | to=ST.Hunt.stopovani | layer=none | event=none | v1=pozdeji | src=e_dal_ano
- TR.Hunt.25 | from=ST.Hunt.stopovat_dal | cond=čas stopování vypršel nebo záměr zanikl = nemá | to=ST.Hunt.vzdani | layer=none | event=none | v1=pozdeji | src=e_dal_ne
- TR.Hunt.26 | from=ST.Hunt.stopovani | cond=kořist nalezena; vyhodnotí se nebezpečnost lovu a boje (kořist, počet, zoufalství z hladu M03.Hunger | to=ST.Hunt.nebezpecnost | layer=none | event=none | v1=pozdeji | src=e_stop_neb
- TR.Hunt.27 | from=ST.Hunt.stopovani | cond=lovec se rozhodne vyčkávat a pozorovat (M06 = otevreno) | to=ST.Hunt.cihani | layer=none | event=none | v1=pozdeji | src=e_stop_cih
- TR.Hunt.28 | from=ST.Hunt.cihani | cond=M04: kořist se přiblížila do dosahu plížení (práh otevreno) = vnímá blízko | to=ST.Hunt.plizeni | layer=none | event=none | v1=pozdeji | src=e_cih_bl
- TR.Hunt.29 | from=ST.Hunt.cihani | cond=M06: podmínky pro lov se zlepšily (pole otevreno) | to=ST.Hunt.stopovat_dal | layer=none | event=none | v1=pozdeji | src=e_cih_lep
- TR.Hunt.30 | from=ST.Hunt.cihani | cond=M10/M06: zájem se změnil na zvědavost (pole otevreno) | to=ST.Hunt.zvedavost | layer=none | event=none | v1=pozdeji | src=e_cih_zv
- TR.Hunt.31 | from=ST.Hunt.nebezpecnost | cond=nebezpečnost kořisti ≤ práh „přijatelná“ lovce (nebezpečnost M14/M11, prahy otevreno) = přijatelná | to=ST.Hunt.plizeni | layer=none | event=none | v1=pozdeji | src=e_neb_ok
- TR.Hunt.32 | from=ST.Hunt.nebezpecnost | cond=nebezpečnost nad prahem „příliš nebezpečná“ (práh otevreno) | to=ST.Hunt.vzdani | layer=none | event=none | v1=pozdeji | src=e_neb_vzd
- TR.Hunt.33 | from=ST.Hunt.nebezpecnost | cond=nebezpečnost nad prahem „život ohrožující“ (práh otevreno) | to=ST.Hunt.utek | layer=L1 | event=none | v1=pozdeji | src=e_neb_utek
- TR.Hunt.34 | from=ST.Hunt.plizeni | cond=lovec se plíží (M05 MovementMode = Sneak) | to=ST.Hunt.blizko | layer=none | event=none | v1=v1 | src=e_pliz_bl
- TR.Hunt.35 | from=ST.Hunt.blizko | cond=vzdálenost ke kořisti ≤ dosah výpadu (pole/práh otevreno) = dost blízko | to=ST.Hunt.vypad | layer=none | event=none | v1=v1 | src=e_bl_ano
- TR.Hunt.36 | from=ST.Hunt.blizko | cond=vzdálenost ke kořisti > dosah výpadu = ne | to=ST.Hunt.vsimla | layer=none | event=none | v1=v1 | src=e_bl_ne
- TR.Hunt.37 | from=ST.Hunt.vsimla | cond=M04.AwarenessPhase kořisti = Detected = vnímá lovce → stíhání | to=ST.Hunt.stihani | layer=none | event=none | v1=v1 | src=e_vs_ano
- TR.Hunt.38 | from=ST.Hunt.vsimla | cond=M04.AwarenessPhase kořisti ≠ Detected = nevnímá lovce | to=ST.Hunt.ztrata | layer=none | event=none | v1=v1 | src=e_vs_ne
- TR.Hunt.39 | from=ST.Hunt.ztrata | cond=kořist mimo vnímání lovce (M04) při plížení = nevnímá → vzdání a pauza 600 s [Jan 2026-12-10] | to=ST.Hunt.vzdani | layer=none | event=none | v1=v1 | src=e_zt_ano
- TR.Hunt.40 | from=ST.Hunt.ztrata | cond=kořist stále ve vnímání lovce (M04) = vnímá → plížení pokračuje | to=ST.Hunt.plizeni | layer=none | event=none | v1=v1 | src=e_zt_ne
- TR.Hunt.41 | from=ST.Hunt.vypad | cond=výpad proveden (M05 MovementMode = Sprint, spotřeba M03.SprintStamina) → rovnou boj [Jan 2026-12-10] | to=ST.Hunt.boj | layer=none | event=none | v1=v1 | src=e_vyp
- TR.Hunt.42 | from=ST.Hunt.boj | cond=události boje (M11, pole otevreno) [Jan 2026-12-10: boj má vlastní události] | to=ST.Hunt.boj_vysl | layer=none | event=M11.EV.CombatEnded | v1=v1 | src=e_boj_vysl
- TR.Hunt.43 | from=ST.Hunt.dostizeni | cond=lovec dostihl kořist (vzdálenost ≤ dosah dostižení, otevreno) | to=ST.Hunt.boj | layer=none | event=none | v1=v1 | src=e_dost_boj
- TR.Hunt.44 | from=ST.Hunt.boj_vysl | cond=boj skončil (lovec vyhrál nebo boj jinak ukončen) a lovec je zraněn (M12, práh otevreno) → výstup zr | to=ST.Hunt.zranen_pece | layer=L3 | event=none | v1=pozdeji | src=e_bv_lovec
- TR.Hunt.45 | from=ST.Hunt.boj_vysl | cond=M12 vitalita kořisti = 0 (kořist mrtvá; smrt ruší entitu) = má | to=ST.Hunt.uloveni | layer=none | event=none | v1=v1 | src=e_bv_mrtva
- TR.Hunt.46 | from=ST.Hunt.boj_vysl | cond=kořist přežila a unikla (výsledek M11 = otevreno); neúspěch lovu → pauza (M06 docs) | to=ST.Hunt.pauza | layer=none | event=none | v1=v1 | src=e_bv_utece
- TR.Hunt.47 | from=ST.Hunt.boj_vysl | cond=M12 kořist zraněna, ale ne mrtvá = má zranění; mimo v1, otevřené [Jan 2026-12-10] | to=ST.Hunt.dobit | layer=none | event=none | v1=pozdeji | src=e_bv_zran
- TR.Hunt.48 | from=ST.Hunt.boj_vysl | cond=boj není rozhodnut a neskončil (výsledek M11 = otevreno) → boj pokračuje do konce; samo zranění boj  | to=ST.Hunt.boj | layer=none | event=none | v1=pozdeji | src=e_bv_pokracuje
- TR.Hunt.49 | from=ST.Hunt.boj_vysl | cond=lovec boj prohrál (výsledek M11 = otevreno) → Útěk; útěk z boje spouští prohraný boj nebo M04 Detect | to=ST.Hunt.utek | layer=none | event=none | v1=pozdeji | src=e_bv_prohral
- TR.Hunt.50 | from=ST.Hunt.dobit | cond=M06: lovec může a chce dobít zraněnou kořist (pole otevreno) = má | to=ST.Hunt.boj | layer=none | event=none | v1=pozdeji | src=e_db_ano
- TR.Hunt.51 | from=ST.Hunt.dobit | cond=M06: dobití nelze/nechce; zraněná kořist se vzdaluje → stíhání (nejde automaticky do Ulovení) | to=ST.Hunt.stihani | layer=none | event=none | v1=pozdeji | src=e_db_ne
- TR.Hunt.52 | from=ST.Hunt.uloveni | cond=kořist mrtvá, vzniká mrtvola, hlad klesá až krmením | to=ST.Hunt.ulovek | layer=none | event=none | v1=v1 | src=e_ulov
- TR.Hunt.53 | from=ST.Hunt.nebezp_hon | cond=nebezpečnost kořisti ≤ práh „přijatelná“ (práh otevreno) → pokračovat v honu | to=ST.Hunt.stihani | layer=none | event=none | v1=pozdeji | src=e_nh_ok
- TR.Hunt.54 | from=ST.Hunt.nebezp_hon | cond=nebezpečnost kořisti/okolí nad prahem „příliš nebezpečná“ (otevreno) → upustit | to=ST.Hunt.vzdani | layer=none | event=none | v1=pozdeji | src=e_nh_vzd
- TR.Hunt.55 | from=ST.Hunt.nebezp_hon | cond=nebezpečnost nad prahem „život ohrožující“ (otevreno) | to=ST.Hunt.utek | layer=L1 | event=none | v1=pozdeji | src=e_nh_utek
- TR.Hunt.56 | from=ST.Hunt.stihani | cond=lovec se pohybuje v honu (M05 MovementMode = Sprint/Run, spotřeba M03.SprintStamina) | to=ST.Hunt.dosazeno | layer=none | event=none | v1=v1 | src=e_stih_dos
- TR.Hunt.57 | from=ST.Hunt.dosazeno | cond=vzdálenost ke kořisti ≤ dosah dostižení (otevreno); fyzika M05 na přímé linii vždy skončí dostižením | to=ST.Hunt.dostizeni | layer=none | event=none | v1=v1 | src=e_ds_ano
- TR.Hunt.58 | from=ST.Hunt.dosazeno | cond=kořist ještě není dostižena = ne | to=ST.Hunt.vz_vnimani | layer=none | event=none | v1=v1 | src=e_ds_ne
- TR.Hunt.59 | from=ST.Hunt.vz_vnimani | cond=M04: kořist mimo vnímání lovce, porovnání jen s dosahem zraku | to=ST.Hunt.vzdani | layer=none | event=none | v1=v1 | src=e_v1_ano
- TR.Hunt.60 | from=ST.Hunt.vz_vnimani | cond=M04: kořist stále vnímána = vnímá | to=ST.Hunt.unava | layer=none | event=none | v1=v1 | src=e_v1_ne
- TR.Hunt.61 | from=ST.Hunt.unava | cond=M03.FatigueStage ≥ HuntGiveUpFatigueStage (návrh Tired) nebo M03.SprintStamina = 0 = má [M06 souhrn, | to=ST.Hunt.vzdani | layer=none | event=none | v1=v1 | src=e_v2_ano
- TR.Hunt.62 | from=ST.Hunt.unava | cond=M03.FatigueStage < Tired a M03.SprintStamina > 0 = nemá | to=ST.Hunt.vz_cas | layer=none | event=none | v1=v1 | src=e_v2_ne
- TR.Hunt.63 | from=ST.Hunt.vz_cas | cond=doba honu > HuntMaxChaseS (pracovní id; start 2, 5 herních minut, kalibrace) = vypršelo [M06 souhrn, | to=ST.Hunt.vzdani | layer=none | event=none | v1=v1 | src=e_v3_ano
- TR.Hunt.64 | from=ST.Hunt.vz_cas | cond=žádná ze tří podmínek vzdání nenastala → hon pokračuje | to=ST.Hunt.stihani | layer=none | event=none | v1=v1 | src=e_v3_ne
- TR.Hunt.65 | from=ST.Hunt.vzdani | cond=hon vzdán = neúspěch lovu → pauza (pauzaPoNeuspechuS) | to=ST.Hunt.pauza | layer=none | event=none | v1=v1 | src=e_vzd_pauza
- TR.Hunt.66 | from=ST.Hunt.pauza | cond=uplynulo 600 herních s [M06 docs: vlk pauzaPoNeuspechuS 600] → rozhoduje M06 | to=ST.Hunt.m06 | layer=L3 | event=none | v1=v1 | src=e_pauza_m06
- TR.Hunt.67 | from=ST.Hunt.vyr_start | cond=událost při lovu (M04.AwarenessPhase lovce = Detected hrozby, hluk, zásah) | to=ST.Hunt.vyruseni | layer=none | event=M04.EV.Alarm | v1=pozdeji | src=e_vs_in
- TR.Hunt.68 | from=ST.Hunt.vyruseni | cond=M04.AwarenessPhase = Detected hrozby (vrstva 1 M06: útěk přebíjí vše) | to=ST.Hunt.utek | layer=L1 | event=none | v1=pozdeji | src=e_vyr_ano
- TR.Hunt.69 | from=ST.Hunt.vyruseni | cond=hrozba nezjištěna / M04.AwarenessPhase ≠ Detected | to=ST.Hunt.vyr_end | layer=none | event=none | v1=pozdeji | src=e_vyr_ne
- TR.Hunt.70 | from=ST.Hunt.utek | cond=M05 útěk do bezpečného bodu (směr × bezpečná vzdálenost: laň 30, zajíc 20, vlk 30, člověk 35, skřet  | to=ST.Hunt.bezpecna | layer=L1 | event=none | v1=pozdeji | src=e_utek_bez
- TR.Hunt.71 | from=ST.Hunt.bezpecna | cond=dosažena bezpečná vzdálenost (uvnitř poloměru vnímání) → rozhoduje M06 [M06 docs] | to=ST.Hunt.m06 | layer=L3 | event=none | v1=pozdeji | src=e_bez_m06
- TR.Hunt.72 | from=ST.Hunt.zvedavost | cond=zájem se změnil na zvědavost → lov končí, rozhoduje M06 | to=ST.Hunt.m06 | layer=L3 | event=none | v1=pozdeji | src=e_zved_m06
- TR.Hunt.73 | from=ST.Hunt.hledani_konec | cond=hledání ještě netrvá dlouho (podmínka otevreno) → zpět do hledání a vnímání | to=ST.Hunt.hledani | layer=none | event=none | v1=v1 | src=e_hk_ne
- TR.Hunt.74 | from=ST.Hunt.hledani_konec | cond=hledání trvá dlouho a nic nenalezeno: podmínka otevreno (bez čísla) → zpět do Rozhodování M06 [ROZHO | to=ST.Hunt.m06 | layer=L3 | event=none | v1=v1 | src=e_hk_ano

Doplněné přechody bez slepých uliček:

- TR.Prehled.35 | from=ST.Prehled.groom_osetreni | cond=ošetření dokončeno, návrat do rozhodování | to=ST.Prehled.m06_decide | layer=L3 | event=none | v1=pozdeji | src=new
- TR.Prehled.36 | from=ST.Prehled.Eat | cond=činnost hotová, návrat do rozhodování podle skupinového přechodu o_Any_m06 | to=ST.Prehled.m06_decide | layer=L3 | event=none | v1=pozdeji | src=o_Any_m06
- TR.Prehled.37 | from=ST.Prehled.Drink | cond=činnost hotová, návrat do rozhodování podle skupinového přechodu o_Any_m06 | to=ST.Prehled.m06_decide | layer=L3 | event=none | v1=pozdeji | src=o_Any_m06
- TR.Prehled.38 | from=ST.Prehled.SocialContact | cond=činnost hotová, návrat do rozhodování podle skupinového přechodu o_Any_m06 | to=ST.Prehled.m06_decide | layer=L3 | event=none | v1=pozdeji | src=o_Any_m06
- TR.Prehled.39 | from=ST.Prehled.Reproduce | cond=činnost hotová, návrat do rozhodování podle skupinového přechodu o_Any_m06 | to=ST.Prehled.m06_decide | layer=L3 | event=none | v1=pozdeji | src=o_Any_m06
- TR.Prehled.40 | from=ST.Prehled.Explore | cond=činnost hotová, návrat do rozhodování podle skupinového přechodu o_Any_m06 | to=ST.Prehled.m06_decide | layer=L3 | event=none | v1=pozdeji | src=o_Any_m06
- TR.Prehled.41 | from=ST.Prehled.Groom | cond=činnost hotová, návrat do rozhodování podle skupinového přechodu o_Any_m06 | to=ST.Prehled.m06_decide | layer=L3 | event=none | v1=pozdeji | src=o_Any_m06
- TR.Prehled.42 | from=ST.Prehled.Migrate | cond=činnost hotová, návrat do rozhodování podle skupinového přechodu o_Any_m06 | to=ST.Prehled.m06_decide | layer=L3 | event=none | v1=pozdeji | src=o_Any_m06
- TR.Hunt.75 | from=ST.Hunt.vyr_end | cond=vyrušení pominulo, lov by pokračoval beze změny, obnova je OPEN.07, vrací se do rozhodování | to=ST.Hunt.m06 | layer=L3 | event=none | v1=pozdeji | src=new
- TR.Hunt.76 | from=ST.Hunt.naslepo | cond=stopování pokračuje, kontrola času a záměru | to=ST.Hunt.stopovat_dal | layer=none | event=none | v1=pozdeji | src=new
- TR.Hunt.77 | from=ST.Hunt.cilene | cond=stopování pokračuje, kontrola času a záměru | to=ST.Hunt.stopovat_dal | layer=none | event=none | v1=pozdeji | src=new
- TR.Hunt.78 | from=ST.Hunt.uceni_side | cond=vedlejší účinek učení při lovu zaznamenán, lov pokračuje hledáním | to=ST.Hunt.hledani | layer=none | event=none | v1=pozdeji | src=new

Workflow popsaná v M06 (stavy a přechody odvozené z popisů v M06 S6, každý stav kromě end má výstup, každý end se vrací do M06):

- ST.Escape.Start | type=start | desc=začátek útěku při Detected | v1=v1
- ST.Escape.EvaluateThreat | type=step | desc=vyhodnotit hrozbu a směr | v1=v1
- ST.Escape.ChooseSafePoint | type=step | desc=zvolit bezpečný bod | v1=v1
- ST.Escape.Running | type=step | desc=utíkat | v1=v1
- ST.Escape.SafeReached | type=end | desc=dosažena bezpečná vzdálenost | v1=v1 | returns=M06
- TR.Escape.01 | from=ST.Escape.Start | cond=hrozba Detected, vrstva L1 | to=ST.Escape.EvaluateThreat | layer=L1 | event=none | v1=v1
- TR.Escape.02 | from=ST.Escape.EvaluateThreat | cond=směr od hrozby určen | to=ST.Escape.ChooseSafePoint | layer=none | event=none | v1=v1
- TR.Escape.03 | from=ST.Escape.ChooseSafePoint | cond=bezpečný bod zvolen | to=ST.Escape.Running | layer=none | event=none | v1=v1
- TR.Escape.04 | from=ST.Escape.Running | cond=bezpečná vzdálenost dosažena | to=ST.Escape.SafeReached | layer=none | event=none | v1=v1

- ST.Rest.Start | type=start | desc=začátek odpočinku | v1=castecne
- ST.Rest.FindPlace | type=step | desc=najít místo odpočinku | v1=castecne
- ST.Rest.LieDown | type=step | desc=ulehnout | v1=castecne
- ST.Rest.Resting | type=step | desc=odpočívat nebo spát | v1=castecne
- ST.Rest.WakeUp | type=end | desc=probudit se | v1=castecne | returns=M06
- TR.Rest.01 | from=ST.Rest.Start | cond=místo hledáno | to=ST.Rest.FindPlace | layer=none | event=none | v1=castecne
- TR.Rest.02 | from=ST.Rest.FindPlace | cond=místo nalezeno nebo aktuální pozice | to=ST.Rest.LieDown | layer=none | event=none | v1=castecne
- TR.Rest.03 | from=ST.Rest.LieDown | cond=tvor ulehl | to=ST.Rest.Resting | layer=none | event=none | v1=castecne
- TR.Rest.04 | from=ST.Rest.Resting | cond=únava klesla pod práh | to=ST.Rest.WakeUp | layer=none | event=none | v1=castecne

- ST.Eat.Start | type=start | desc=začátek jídla | v1=pozdeji
- ST.Eat.FindSource | type=step | desc=najít nebo dojít ke zdroji | v1=pozdeji
- ST.Eat.ChooseFood | type=step | desc=vybrat potravu | v1=pozdeji
- ST.Eat.Eating | type=step | desc=přijímat potravu | v1=pozdeji
- ST.Eat.Done | type=end | desc=nasycení nebo zdroj zmizel | v1=pozdeji | returns=M06
- TR.Eat.01 | from=ST.Eat.Start | cond=zdroj hledán | to=ST.Eat.FindSource | layer=none | event=none | v1=pozdeji
- TR.Eat.02 | from=ST.Eat.FindSource | cond=zdroj nalezen | to=ST.Eat.ChooseFood | layer=none | event=none | v1=pozdeji
- TR.Eat.03 | from=ST.Eat.ChooseFood | cond=potrava vybrána | to=ST.Eat.Eating | layer=none | event=none | v1=pozdeji
- TR.Eat.04 | from=ST.Eat.Eating | cond=nasycení nebo zdroj zmizel | to=ST.Eat.Done | layer=none | event=none | v1=pozdeji

- ST.Drink.Start | type=start | desc=začátek pití | v1=pozdeji
- ST.Drink.FindSource | type=step | desc=najít nebo dojít ke zdroji | v1=pozdeji
- ST.Drink.CheckSafety | type=step | desc=ověřit bezpečnost místa | v1=pozdeji
- ST.Drink.Drinking | type=step | desc=pít | v1=pozdeji
- ST.Drink.Done | type=end | desc=nasycení nebo zdroj nedostupný | v1=pozdeji | returns=M06
- TR.Drink.01 | from=ST.Drink.Start | cond=zdroj hledán | to=ST.Drink.FindSource | layer=none | event=none | v1=pozdeji
- TR.Drink.02 | from=ST.Drink.FindSource | cond=zdroj nalezen | to=ST.Drink.CheckSafety | layer=none | event=none | v1=pozdeji
- TR.Drink.03 | from=ST.Drink.CheckSafety | cond=místo bezpečné | to=ST.Drink.Drinking | layer=none | event=none | v1=pozdeji
- TR.Drink.04 | from=ST.Drink.Drinking | cond=nasycení nebo zdroj nedostupný | to=ST.Drink.Done | layer=none | event=none | v1=pozdeji

- ST.Groom.Start | type=start | desc=potřeba Péče o tělo | v1=pozdeji
- ST.Groom.Cleanse | type=step | desc=Očista | v1=pozdeji
- ST.Groom.Maintain | type=step | desc=Údržba | v1=pozdeji
- ST.Groom.Treat | type=step | desc=Ošetření | v1=pozdeji
- ST.Groom.Heal | type=step | desc=Léčba zranění pod Ošetřením | v1=pozdeji
- ST.Groom.Done | type=end | desc=dokončení | v1=pozdeji | returns=M06
- TR.Groom.01 | from=ST.Groom.Start | cond=péče zahájena | to=ST.Groom.Cleanse | layer=none | event=none | v1=pozdeji
- TR.Groom.02 | from=ST.Groom.Cleanse | cond=očista hotova | to=ST.Groom.Maintain | layer=none | event=none | v1=pozdeji
- TR.Groom.03 | from=ST.Groom.Maintain | cond=údržba hotova | to=ST.Groom.Treat | layer=none | event=none | v1=pozdeji
- TR.Groom.04 | from=ST.Groom.Treat | cond=ošetření hotovo nebo zranění žádné | to=ST.Groom.Done | layer=none | event=none | v1=pozdeji
- TR.Groom.05 | from=ST.Groom.Treat | cond=zranění vyžaduje léčbu | to=ST.Groom.Heal | layer=none | event=none | v1=pozdeji
- TR.Groom.06 | from=ST.Groom.Heal | cond=léčba dokončena | to=ST.Groom.Done | layer=none | event=none | v1=pozdeji

- ST.SeekFood.Start | type=start | desc=začátek hledání potravy | v1=pozdeji
- ST.SeekFood.Searching | type=step | desc=hledat zdroj | v1=pozdeji
- ST.SeekFood.Found | type=end | desc=zdroj nalezen, návrat do M06 (M06 vybere Eat) | v1=pozdeji | returns=M06
- ST.SeekFood.NotFound | type=end | desc=zdroj nenalezen | v1=pozdeji | returns=M06
- TR.SeekFood.01 | from=ST.SeekFood.Start | cond=hledání zahájeno | to=ST.SeekFood.Searching | layer=none | event=none | v1=pozdeji
- TR.SeekFood.02 | from=ST.SeekFood.Searching | cond=zdroj nalezen | to=ST.SeekFood.Found | layer=none | event=none | v1=pozdeji
- TR.SeekFood.03 | from=ST.SeekFood.Searching | cond=zdroj nenalezen | to=ST.SeekFood.NotFound | layer=none | event=none | v1=pozdeji

- ST.SeekWater.Start | type=start | desc=začátek hledání vody | v1=pozdeji
- ST.SeekWater.Searching | type=step | desc=hledat zdroj | v1=pozdeji
- ST.SeekWater.Found | type=end | desc=zdroj nalezen, návrat do M06 (M06 vybere Drink) | v1=pozdeji | returns=M06
- ST.SeekWater.NotFound | type=end | desc=zdroj nenalezen | v1=pozdeji | returns=M06
- TR.SeekWater.01 | from=ST.SeekWater.Start | cond=hledání zahájeno | to=ST.SeekWater.Searching | layer=none | event=none | v1=pozdeji
- TR.SeekWater.02 | from=ST.SeekWater.Searching | cond=zdroj nalezen | to=ST.SeekWater.Found | layer=none | event=none | v1=pozdeji
- TR.SeekWater.03 | from=ST.SeekWater.Searching | cond=zdroj nenalezen | to=ST.SeekWater.NotFound | layer=none | event=none | v1=pozdeji

- ST.Explore.Start | type=start | desc=začátek prozkoumávání | v1=pozdeji
- ST.Explore.ChooseDirection | type=step | desc=zvolit směr nebo oblast | v1=pozdeji
- ST.Explore.Walking | type=step | desc=procházet | v1=pozdeji
- ST.Explore.Record | type=end | desc=zaznamenat | v1=pozdeji | returns=M06
- TR.Explore.01 | from=ST.Explore.Start | cond=směr volen | to=ST.Explore.ChooseDirection | layer=none | event=none | v1=pozdeji
- TR.Explore.02 | from=ST.Explore.ChooseDirection | cond=směr zvolen | to=ST.Explore.Walking | layer=none | event=none | v1=pozdeji
- TR.Explore.03 | from=ST.Explore.Walking | cond=oblast prozkoumána | to=ST.Explore.Record | layer=none | event=none | v1=pozdeji

- ST.Play.Start | type=start | desc=začátek hry | v1=pozdeji
- ST.Play.ChooseGame | type=step | desc=zvolit hru nebo partnera | v1=pozdeji
- ST.Play.Playing | type=step | desc=hrát | v1=pozdeji
- ST.Play.Done | type=end | desc=ukončit | v1=pozdeji | returns=M06
- TR.Play.01 | from=ST.Play.Start | cond=hra volena | to=ST.Play.ChooseGame | layer=none | event=none | v1=pozdeji
- TR.Play.02 | from=ST.Play.ChooseGame | cond=hra zvolena | to=ST.Play.Playing | layer=none | event=none | v1=pozdeji
- TR.Play.03 | from=ST.Play.Playing | cond=hra skončila | to=ST.Play.Done | layer=none | event=none | v1=pozdeji

- ST.Learn.Start | type=start | desc=začátek učení | v1=pozdeji
- ST.Learn.ChooseSkill | type=step | desc=vybrat dovednost | v1=pozdeji
- ST.Learn.Practice | type=step | desc=nacvičit, pozorovat a zkoušet | v1=pozdeji
- ST.Learn.Evaluate | type=step | desc=vyhodnotit | v1=pozdeji
- ST.Learn.Done | type=end | desc=ukončit | v1=pozdeji | returns=M06
- TR.Learn.01 | from=ST.Learn.Start | cond=dovednost volena | to=ST.Learn.ChooseSkill | layer=none | event=none | v1=pozdeji
- TR.Learn.02 | from=ST.Learn.ChooseSkill | cond=dovednost vybrána | to=ST.Learn.Practice | layer=none | event=none | v1=pozdeji
- TR.Learn.03 | from=ST.Learn.Practice | cond=nácvik hotov | to=ST.Learn.Evaluate | layer=none | event=none | v1=pozdeji
- TR.Learn.04 | from=ST.Learn.Evaluate | cond=vyhodnoceno | to=ST.Learn.Done | layer=none | event=none | v1=pozdeji

- ST.Migrate.Start | type=start | desc=sezóna vyžaduje přesun | v1=pozdeji
- ST.Migrate.ChooseTarget | type=step | desc=zvolit cíl přesunu | v1=pozdeji
- ST.Migrate.Travel | type=step | desc=přesouvat se | v1=pozdeji
- ST.Migrate.Refill | type=step | desc=doplňovat potřeby po cestě | v1=pozdeji
- ST.Migrate.Arrived | type=end | desc=dosažení cíle | v1=pozdeji | returns=M06
- TR.Migrate.01 | from=ST.Migrate.Start | cond=cíl volen | to=ST.Migrate.ChooseTarget | layer=none | event=none | v1=pozdeji
- TR.Migrate.02 | from=ST.Migrate.ChooseTarget | cond=cíl zvolen | to=ST.Migrate.Travel | layer=none | event=none | v1=pozdeji
- TR.Migrate.03 | from=ST.Migrate.Travel | cond=potřeby doplněny po cestě | to=ST.Migrate.Refill | layer=none | event=none | v1=pozdeji
- TR.Migrate.04 | from=ST.Migrate.Refill | cond=cesta pokračuje | to=ST.Migrate.Travel | layer=none | event=none | v1=pozdeji
- TR.Migrate.05 | from=ST.Migrate.Travel | cond=cíl dosažen | to=ST.Migrate.Arrived | layer=none | event=none | v1=pozdeji

- ST.SocialContact.Start | type=start | desc=jen člen skupiny | v1=pozdeji
- ST.SocialContact.FindMember | type=step | desc=najít člena skupiny | v1=pozdeji
- ST.SocialContact.Approach | type=step | desc=přiblížit se | v1=pozdeji
- ST.SocialContact.Contact | type=step | desc=navázat kontakt | v1=pozdeji
- ST.SocialContact.Done | type=end | desc=ukončit | v1=pozdeji | returns=M06
- TR.SocialContact.01 | from=ST.SocialContact.Start | cond=člen hledán | to=ST.SocialContact.FindMember | layer=none | event=none | v1=pozdeji
- TR.SocialContact.02 | from=ST.SocialContact.FindMember | cond=člen nalezen | to=ST.SocialContact.Approach | layer=none | event=none | v1=pozdeji
- TR.SocialContact.03 | from=ST.SocialContact.Approach | cond=tvor u člena | to=ST.SocialContact.Contact | layer=none | event=none | v1=pozdeji
- TR.SocialContact.04 | from=ST.SocialContact.Contact | cond=kontakt navázán | to=ST.SocialContact.Done | layer=none | event=none | v1=pozdeji

- ST.Reproduce.Start | type=start | desc=jen člen skupiny | v1=pozdeji
- ST.Reproduce.FindPartner | type=step | desc=najít partnera | v1=pozdeji
- ST.Reproduce.Courtship | type=step | desc=námluvy | v1=pozdeji
- ST.Reproduce.Mating | type=step | desc=páření | v1=pozdeji
- ST.Reproduce.Done | type=end | desc=ukončit | v1=pozdeji | returns=M06
- TR.Reproduce.01 | from=ST.Reproduce.Start | cond=partner hledán | to=ST.Reproduce.FindPartner | layer=none | event=none | v1=pozdeji
- TR.Reproduce.02 | from=ST.Reproduce.FindPartner | cond=partner nalezen | to=ST.Reproduce.Courtship | layer=none | event=none | v1=pozdeji
- TR.Reproduce.03 | from=ST.Reproduce.Courtship | cond=námluvy hotovy | to=ST.Reproduce.Mating | layer=none | event=none | v1=pozdeji
- TR.Reproduce.04 | from=ST.Reproduce.Mating | cond=páření hotovo | to=ST.Reproduce.Done | layer=none | event=none | v1=pozdeji

- ST.Fight.Start | type=start | desc=událost napadení | v1=castecne
- ST.Fight.React | type=step | desc=probudit se nebo zareagovat | v1=castecne
- ST.Fight.Evaluate | type=step | desc=vyhodnotit situaci a modifikátory | v1=castecne
- ST.Fight.Combat | type=step | desc=bránit se nebo utéct, vést boj do konce | v1=castecne
- ST.Fight.Done | type=end | desc=po skončení potřeba Péče o tělo | v1=castecne | returns=M06
- TR.Fight.01 | from=ST.Fight.Start | cond=reakce na napadení | to=ST.Fight.React | layer=none | event=none | v1=castecne
- TR.Fight.02 | from=ST.Fight.React | cond=situace vyhodnocena | to=ST.Fight.Evaluate | layer=none | event=none | v1=castecne
- TR.Fight.03 | from=ST.Fight.Evaluate | cond=boj veden | to=ST.Fight.Combat | layer=none | event=none | v1=castecne
- TR.Fight.04 | from=ST.Fight.Combat | cond=boj skončil | to=ST.Fight.Done | layer=none | event=none | v1=castecne

- ST.Feed.Start | type=start | desc=mrtvola existuje | v1=v1
- ST.Feed.GoToCarcass | type=step | desc=dojít k mrtvole | v1=v1
- ST.Feed.Feeding | type=step | desc=krmit se | v1=v1
- ST.Feed.Done | type=end | desc=nasycení nebo mrtvola spotřebována nebo krmení přerušeno | v1=v1 | returns=M06
- TR.Feed.01 | from=ST.Feed.Start | cond=cesta k mrtvole | to=ST.Feed.GoToCarcass | layer=none | event=none | v1=v1
- TR.Feed.02 | from=ST.Feed.GoToCarcass | cond=tvor u mrtvoly | to=ST.Feed.Feeding | layer=none | event=none | v1=v1
- TR.Feed.03 | from=ST.Feed.Feeding | cond=nasycení nebo mrtvola spotřebována nebo přerušeno | to=ST.Feed.Done | layer=none | event=none | v1=v1

- ST.Hide.Start | type=start | desc=začátek skrývání | v1=pozdeji
- ST.Hide.FindShelter | type=step | desc=najít úkryt | v1=pozdeji
- ST.Hide.Hidden | type=step | desc=skrýt se | v1=pozdeji
- ST.Hide.Done | type=end | desc=hrozba pominula | v1=pozdeji | returns=M06
- TR.Hide.01 | from=ST.Hide.Start | cond=úkryt hledán | to=ST.Hide.FindShelter | layer=none | event=none | v1=pozdeji
- TR.Hide.02 | from=ST.Hide.FindShelter | cond=úkryt nalezen | to=ST.Hide.Hidden | layer=none | event=none | v1=pozdeji
- TR.Hide.03 | from=ST.Hide.Hidden | cond=hrozba pominula | to=ST.Hide.Done | layer=none | event=none | v1=pozdeji

- ST.Sleep.Start | type=start | desc=začátek spánku | v1=pozdeji
- ST.Sleep.LieDown | type=step | desc=ulehnout | v1=pozdeji
- ST.Sleep.Sleeping | type=step | desc=spát | v1=pozdeji
- ST.Sleep.WakeUp | type=end | desc=probudit se | v1=pozdeji | returns=M06
- TR.Sleep.01 | from=ST.Sleep.Start | cond=místo spánku zvoleno | to=ST.Sleep.LieDown | layer=none | event=none | v1=pozdeji
- TR.Sleep.02 | from=ST.Sleep.LieDown | cond=tvor ulehl | to=ST.Sleep.Sleeping | layer=none | event=none | v1=pozdeji
- TR.Sleep.03 | from=ST.Sleep.Sleeping | cond=spánek skončil | to=ST.Sleep.WakeUp | layer=none | event=none | v1=pozdeji

- ST.Idle.Start | type=start | desc=žádný kandidát není přípustný | v1=v1
- ST.Idle.Waiting | type=end | desc=čekat do dalšího rozhodnutí | v1=v1 | returns=M06
- TR.Idle.01 | from=ST.Idle.Start | cond=čekání | to=ST.Idle.Waiting | layer=none | event=none | v1=v1

- ST.CastSpell.Start | type=start | desc=začátek seslání | v1=pozdeji
- ST.CastSpell.CheckMana | type=step | desc=ověřit manu | v1=pozdeji
- ST.CastSpell.Cast | type=step | desc=seslat | v1=pozdeji
- ST.CastSpell.Effect | type=end | desc=účinek | v1=pozdeji | returns=M06
- TR.CastSpell.01 | from=ST.CastSpell.Start | cond=mana ověřena | to=ST.CastSpell.CheckMana | layer=none | event=none | v1=pozdeji
- TR.CastSpell.02 | from=ST.CastSpell.CheckMana | cond=mana dostatečná | to=ST.CastSpell.Cast | layer=none | event=none | v1=pozdeji
- TR.CastSpell.03 | from=ST.CastSpell.Cast | cond=kouzlo sesláno | to=ST.CastSpell.Effect | layer=none | event=none | v1=pozdeji

- ST.Work.Start | type=start | desc=začátek práce | v1=pozdeji
- ST.Work.Prepare | type=step | desc=připravit | v1=pozdeji
- ST.Work.Perform | type=step | desc=provést | v1=pozdeji
- ST.Work.Finish | type=end | desc=dokončit | v1=pozdeji | returns=M06
- TR.Work.01 | from=ST.Work.Start | cond=příprava | to=ST.Work.Prepare | layer=none | event=none | v1=pozdeji
- TR.Work.02 | from=ST.Work.Prepare | cond=připraveno | to=ST.Work.Perform | layer=none | event=none | v1=pozdeji
- TR.Work.03 | from=ST.Work.Perform | cond=práce hotova | to=ST.Work.Finish | layer=none | event=none | v1=pozdeji

- ST.Carry.Start | type=start | desc=začátek přenášení | v1=pozdeji
- ST.Carry.Take | type=step | desc=vzít | v1=pozdeji
- ST.Carry.Carrying | type=step | desc=nést | v1=pozdeji
- ST.Carry.PutDown | type=end | desc=položit | v1=pozdeji | returns=M06
- TR.Carry.01 | from=ST.Carry.Start | cond=předmět vzat | to=ST.Carry.Take | layer=none | event=none | v1=pozdeji
- TR.Carry.02 | from=ST.Carry.Take | cond=předmět nesen | to=ST.Carry.Carrying | layer=none | event=none | v1=pozdeji
- TR.Carry.03 | from=ST.Carry.Carrying | cond=cíl dosažen | to=ST.Carry.PutDown | layer=none | event=none | v1=pozdeji

- ST.Give.Start | type=start | desc=začátek předání | v1=pozdeji
- ST.Give.ChooseItem | type=step | desc=vybrat předmět | v1=pozdeji
- ST.Give.HandOver | type=end | desc=předat | v1=pozdeji | returns=M06
- TR.Give.01 | from=ST.Give.Start | cond=předmět vybrán | to=ST.Give.ChooseItem | layer=none | event=none | v1=pozdeji
- TR.Give.02 | from=ST.Give.ChooseItem | cond=předmět předán | to=ST.Give.HandOver | layer=none | event=none | v1=pozdeji

- ST.Store.Start | type=start | desc=začátek uložení | v1=pozdeji
- ST.Store.GoToStorage | type=step | desc=dojít k úložišti | v1=pozdeji
- ST.Store.Stored | type=end | desc=uložit | v1=pozdeji | returns=M06
- TR.Store.01 | from=ST.Store.Start | cond=cesta k úložišti | to=ST.Store.GoToStorage | layer=none | event=none | v1=pozdeji
- TR.Store.02 | from=ST.Store.GoToStorage | cond=předmět uložen | to=ST.Store.Stored | layer=none | event=none | v1=pozdeji

- ST.Trade.Start | type=start | desc=začátek obchodu | v1=pozdeji
- ST.Trade.Offer | type=step | desc=nabídnout | v1=pozdeji
- ST.Trade.Agree | type=step | desc=smluvit | v1=pozdeji
- ST.Trade.HandOver | type=end | desc=předat | v1=pozdeji | returns=M06
- TR.Trade.01 | from=ST.Trade.Start | cond=nabídka podána | to=ST.Trade.Offer | layer=none | event=none | v1=pozdeji
- TR.Trade.02 | from=ST.Trade.Offer | cond=smluveno | to=ST.Trade.Agree | layer=none | event=none | v1=pozdeji
- TR.Trade.03 | from=ST.Trade.Agree | cond=zboží předáno | to=ST.Trade.HandOver | layer=none | event=none | v1=pozdeji

- ST.Tame.Start | type=start | desc=začátek ochočení | v1=pozdeji
- ST.Tame.Approach | type=step | desc=přiblížit se | v1=pozdeji
- ST.Tame.Feed | type=step | desc=krmit | v1=pozdeji
- ST.Tame.Bond | type=end | desc=navázat vazbu | v1=pozdeji | returns=M06
- TR.Tame.01 | from=ST.Tame.Start | cond=přiblížení | to=ST.Tame.Approach | layer=none | event=none | v1=pozdeji
- TR.Tame.02 | from=ST.Tame.Approach | cond=zvěř krmena | to=ST.Tame.Feed | layer=none | event=none | v1=pozdeji
- TR.Tame.03 | from=ST.Tame.Feed | cond=vazba navázána | to=ST.Tame.Bond | layer=none | event=none | v1=pozdeji

- ST.Tend.Start | type=start | desc=začátek péče | v1=pozdeji
- ST.Tend.GoToAnimal | type=step | desc=dojít ke zvířeti | v1=pozdeji
- ST.Tend.Feed | type=step | desc=nakrmit | v1=pozdeji
- ST.Tend.Clean | type=end | desc=očistit | v1=pozdeji | returns=M06
- TR.Tend.01 | from=ST.Tend.Start | cond=cesta ke zvířeti | to=ST.Tend.GoToAnimal | layer=none | event=none | v1=pozdeji
- TR.Tend.02 | from=ST.Tend.GoToAnimal | cond=zvíře nakrmeno | to=ST.Tend.Feed | layer=none | event=none | v1=pozdeji
- TR.Tend.03 | from=ST.Tend.Feed | cond=zvíře očištěno | to=ST.Tend.Clean | layer=none | event=none | v1=pozdeji

- ST.CollectProduct.Start | type=start | desc=začátek sběru | v1=pozdeji
- ST.CollectProduct.GoToAnimal | type=step | desc=dojít ke zvířeti | v1=pozdeji
- ST.CollectProduct.Collect | type=step | desc=sebrat | v1=pozdeji
- ST.CollectProduct.Store | type=end | desc=uložit | v1=pozdeji | returns=M06
- TR.CollectProduct.01 | from=ST.CollectProduct.Start | cond=cesta ke zvířeti | to=ST.CollectProduct.GoToAnimal | layer=none | event=none | v1=pozdeji
- TR.CollectProduct.02 | from=ST.CollectProduct.GoToAnimal | cond=produkt sebrán | to=ST.CollectProduct.Collect | layer=none | event=none | v1=pozdeji
- TR.CollectProduct.03 | from=ST.CollectProduct.Collect | cond=produkt uložen | to=ST.CollectProduct.Store | layer=none | event=none | v1=pozdeji

## X9 Scénář vlk loví jelena

Povinný scénář podle sekce 8 zadání. Každý krok má pole actor, at, tr, ops, reads, writes, events, trace, result a v1. Časy v poli at jdou striktně za sebou na jedné ilustrativní ose. Hodnota tr=none a events=none znamená, že krok nemá přechod nebo událost (krok 1 začíná ve stavu ST.Prehled.m06_decide). Krok 7 je alternativní větev A (kořist zmizí při plížení) a kroky 8 až 14 jsou větev B, která pokračuje útěkem jelena, bojem, stíháním, krmením, únavou, bojem z odpočinku a zraněním. Krok 2 je start jelena. Hodnoty klíčů jsou ilustrativní, ne rozhodnutá čísla, kromě bezpečné vzdálenosti 30 m a pauzy 600 s.

- SCN.WD.01 | actor=vlk | at=t0 | tr=none | ops=M03.OP.GetUrgency,M04.OP.GetPerceived | reads=KEY.potreby.hunger,KEY.potreby.fatigue_points,KEY.potreby.thirst | writes=KEY.potreby.hunger,KEY.potreby.fatigue_points | events=none | trace=start, hlad vlka 80 bodu, unava Rested, jelen se pase | result=vlk ma hlad nad prahem, jelen provadi Eat na louce, oba ve stavu ST.Prehled.m06_decide | v1=v1
- SCN.WD.02 | actor=jelen | at=t0 plus 0.5 s | tr=TR.Prehled.20 | ops=M03.OP.GetUrgency,M04.OP.GetPerceived,M06.OP.SelectIntent | reads=KEY.potreby.hunger,KEY.potreby.thirst,KEY.potreby.fatigue_points,KEY.vnimani.suspicion | writes=KEY.rozhodovani.current_action,KEY.rozhodovani.decision_trace | events=none | trace=strana jelena: jeho hlad, zizen a unava podle OPEN.09, doporuceni je varianta B, jelen se pase, pije a odpociva | result=jelen ma ve v1 vnimani a utek povinne a podle doporuceni i vlastni potreby, navrat do M06 | v1=castecne
- SCN.WD.03 | actor=vlk | at=t0 plus 1 s | tr=TR.Prehled.03 | ops=M06.OP.EvaluateCandidates,M06.OP.CheckAdmissibility,M06.OP.ComputeScore,M06.OP.SelectIntent,M06.OP.RecordDecision | reads=KEY.potreby.hunger,KEY.potreby.fatigue_points,KEY.vnimani.suspicion,KEY.potreby.safety | writes=KEY.rozhodovani.current_action,KEY.rozhodovani.current_target,KEY.rozhodovani.score_at_selection,KEY.rozhodovani.decision_trace,KEY.rozhodovani.current_workflow,KEY.rozhodovani.workflow_step | events=M06.EV.IntentSelected | trace=L1 neplati, zadna Detected; L2 neplati, Rested; L3: Hunt na jelena skore 0,72, Drink na vodu 0,31, Hunt vitezi, pripustnost prosla u obou | result=zamer je Hunt s cilem jelen, workflow je WF.Hunt, krok je ST.Hunt.hlad | v1=v1
- SCN.WD.04 | actor=vlk | at=t0 plus 10 s | tr=TR.Hunt.09 | ops=M04.OP.GetPerceived,M06.OP.StepActivity | reads=KEY.vnimani.suspicion,KEY.vnimani.is_active_sensing,KEY.potreby.hunger | writes=KEY.rozhodovani.workflow_step,KEY.potreby.fatigue_points | events=none | trace=hledani bezi, smysly spolecne, nejsilnejsi podnet zadny, korist neni vnimana | result=hledani konci podle OPEN.06, navrat do M06 pres TR.Hunt.74, ve v1 se hleda znovu nebo se vybere jina cinnost | v1=v1
- SCN.WD.05 | actor=vlk | at=t0 plus 30 s | tr=TR.Hunt.06 | ops=M04.OP.GetPerceived,M06.OP.EvaluateCandidates,M06.OP.ComputeScore | reads=KEY.vnimani.suspicion,KEY.pohyb.position_x,KEY.pohyb.position_z,KEY.potreby.hunger | writes=KEY.rozhodovani.current_target,KEY.rozhodovani.workflow_step | events=M04.EV.Perceived | trace=korist vnimana zrakem na 50 m, nejsilnejsi podnet je zrak, riziko se ve v1 nehodnoti | result=cil je jelen, vzdalenost 50 m, velikost a dostupnost vyhovuji, pokracuje se do ST.Hunt.utika | v1=v1
- SCN.WD.06 | actor=vlk | at=t0 plus 60 s | tr=TR.Hunt.20 | ops=M05.OP.MoveToward,M04.OP.GetPerceived,M06.OP.StepActivity | reads=KEY.vnimani.suspicion,KEY.pohyb.movement_mode,KEY.potreby.sprint_stamina | writes=KEY.pohyb.position_x,KEY.pohyb.position_z,KEY.vnimani.suspicion,KEY.rozhodovani.workflow_step | events=none | trace=vlk se plizi, jelen prochazi fazemi klid a podezreni, Detected zatim ne | result=vlk je ve stavu ST.Hunt.plizeni, jelen zatim neutika, pokracuje se pres TR.Hunt.34 do ST.Hunt.blizko | v1=v1
- SCN.WD.07 | actor=vlk | at=t0 plus 65 s | tr=TR.Hunt.39 | ops=M06.OP.StepActivity,M06.OP.ReportChaseFailed,M06.OP.IsHuntPaused,M06.OP.RecordDecision | reads=KEY.vnimani.suspicion,KEY.cinnosti.hunt_pause_until_tick | writes=KEY.cinnosti.hunt_pause_until_tick,KEY.rozhodovani.decision_trace,KEY.rozhodovani.current_action | events=M06.EV.HuntGivenUp,M06.EV.HuntPaused | trace=alternativni vetev A (misto kroku 8 az 14): korist pri plizeni zmizela z vnimani, hon se vzda, pauza 600 s, trace ukazuje Hunt nepripustny behem pauzy | result=vzdani honu, pauza 600 s do t0 plus 665 s, navrat do M06 pres TR.Hunt.66 | v1=v1
- SCN.WD.08 | actor=jelen | at=t0 plus 70 s | tr=TR.Prehled.14 | ops=M04.OP.GetPerceived,M06.OP.CheckLayers,M06.OP.SelectIntent,M05.OP.MoveAway | reads=KEY.vnimani.suspicion,KEY.potreby.safety,KEY.pohyb.position_x,KEY.pohyb.position_z | writes=KEY.rozhodovani.current_action,KEY.rozhodovani.current_target,KEY.rozhodovani.workflow_step,KEY.potreby.fatigue_points | events=M06.EV.IntentInterrupted | trace=vetev B: jelen dosahl Detected, L1 Escape prerusi Eat, trace ukazuje L1 a duvod preruseni | result=jelen utika do bezpecne vzdalenosti 30 m, navrat do M06 pres TR.Prehled.18 | v1=v1
- SCN.WD.09 | actor=vlk | at=t0 plus 80 s | tr=TR.Hunt.41 | ops=M11.OP.StartCombat,M11.OP.ResolveRound,M11.OP.EndCombat,M06.OP.StepActivity | reads=KEY.boj.combat_state,KEY.boj.combat_opponent_id,KEY.uroven_vitalita.hit_points_current | writes=KEY.boj.combat_state,KEY.boj.combat_round,KEY.uroven_vitalita.hit_points_current,KEY.rozhodovani.workflow_step | events=M11.EV.CombatStarted,M11.EV.CombatEnded | trace=vypad vede do boje, situacni bonus podle M11, vysledek je bud korist zabita, nebo korist utece ziva | result=boj skoncil, vysledek je bud ST.Hunt.uloveni pres TR.Hunt.45, nebo pauza pres TR.Hunt.46 | v1=v1
- SCN.WD.10 | actor=vlk | at=t0 plus 100 s | tr=TR.Hunt.19 | ops=M06.OP.EvaluateChase,M05.OP.MoveToward,M06.OP.StepActivity | reads=KEY.cinnosti.chase_started_tick,KEY.potreby.fatigue_points,KEY.potreby.sprint_stamina,KEY.vnimani.suspicion | writes=KEY.cinnosti.chase_started_tick,KEY.potreby.fatigue_points,KEY.potreby.sprint_stamina,KEY.rozhodovani.workflow_step | events=none | trace=utek zive koristi vede do Stihani, podminky vzdani jsou ztrata z vnimani, unava Tired nebo prazdny sprint, cas nad HuntMaxChaseS | result=Caught vede pres TR.Hunt.43 zpet do boje, vzdani vede pres TR.Hunt.59 do pauzy | v1=v1
- SCN.WD.11 | actor=vlk | at=t0 plus 120 s | tr=TR.Hunt.52 | ops=M14.OP.CreateCarcass,M14.OP.ConsumePart,M03.OP.Eat,M06.OP.ApplyActivityEffect | reads=KEY.korist.carcass_state,KEY.korist.remaining_mass,KEY.potreby.hunger | writes=KEY.korist.carcass_state,KEY.korist.remaining_mass,KEY.korist.carcass_freshness,KEY.potreby.hunger,KEY.rozhodovani.workflow_step | events=M12.EV.Death,M14.EV.CarcassCreated | trace=zpracovani koristi: krmeni, pokles hladu krmenim, vznik mrtvoly; kdyz vlk neni hladovy, mrtvola zustava a krmeni se nekona | result=hlad klesl krmenim, mrtvola pretrvava jako zdroj a muze ji prevzit jiny vlk, doba trvani je OPEN.19 | v1=v1
- SCN.WD.12 | actor=vlk | at=t0 plus 300 s | tr=TR.Prehled.16 | ops=M03.OP.AddFatigue,M06.OP.CheckLayers,M06.OP.RecordDecision | reads=KEY.potreby.fatigue_points,KEY.potreby.sprint_stamina | writes=KEY.potreby.fatigue_points,KEY.rozhodovani.current_action,KEY.rozhodovani.decision_trace | events=M06.EV.ForcedRestTriggered | trace=dusledky: unava po honu, L2 vynuceny Rest podle OPEN.02, navrat do M06 a nove rozhodnuti | result=vynuceny Rest do poklesu unavy pod prah, pak M06 vybere znovu | v1=v1
- SCN.WD.13 | actor=vlk | at=t0 plus 4000 s | tr=TR.Prehled.26 | ops=M11.OP.StartCombat,M06.OP.StepActivity | reads=KEY.boj.combat_state,KEY.potreby.fatigue_points | writes=KEY.boj.combat_state,KEY.rozhodovani.current_action,KEY.rozhodovani.workflow_step | events=M11.EV.CombatStarted | trace=pozdeji, po skonceni vynuceneho Restu: boj z jineho stavu: vlk napadne spici zvire, boj prerusi Rest, obet se brani nebo utika | result=Rest prerusen, rizeni preda M11, po boji nove rozhodnuti v M06 | v1=v1
- SCN.WD.14 | actor=vlk | at=t0 plus 4020 s | tr=TR.Prehled.30 | ops=M12.OP.AddInjury,M12.OP.ApplyDamage,M03.OP.RaiseSafety | reads=KEY.zdravi.injury_list,KEY.zdravi.injury_severity,KEY.potreby.body_care | writes=KEY.zdravi.injury_list,KEY.zdravi.injury_severity,KEY.potreby.body_care | events=M12.EV.InjuryReceived | trace=zraneni z boje, zavaznost podle OPEN.33, nejdriv prezit, potom lecit, vznik potreby Pece o telo | result=leceni je po v1, Lecba je uroven 4 pod Osetrenim ve WF.Groom, navrat do M06 pres TR.Prehled.35 | v1=pozdeji

## X10 Řešení známých konfliktů a mezer

Pro každé C01 až C38 z přílohy A zadání je záznam RES.Cnn. status=resolved znamená vyřešeno: basis=jan (opírá se o potvrzené rozhodnutí Jana ze sekce 4 zadání, jan_decision=yes) nebo basis=fakt (ověřený fakt ve vstupech, jan_decision=none). status=proposed znamená, že řešení je jen pracovní návrh této specifikace (basis=navrh, jan_decision=none) a Jan ho musí potvrdit. status=open znamená, že řešení je otevřený bod OPEN pro Jana.

- RES.C01 | status=proposed | basis=navrh | jan_decision=none | where=CYC.01,CYC.02,OPEN.05 | how=cykly M08, M09, M10 a M03 proti M10 jsou lámány variantou A (události místo čtení), DEP graf req a opt je acyklický
- RES.C02 | status=proposed | basis=navrh | jan_decision=none | where=KEYFIX.01,DEV.09 | how=klíč last_update_tick si ponechává M03, M04 používá last_update_tick_vnimani
- RES.C03 | status=proposed | basis=navrh | jan_decision=none | where=RULE.M08.TraitDeltaEvidence,RULE.M10.EffectiveTrait | how=M08 ukládá acquired_trait_deltas jen jako evidenci, rysy smí měnit jen M10
- RES.C04 | status=proposed | basis=navrh | jan_decision=none | where=DEV.05 | how=is_night má jediný zdroj pravdy v M07 rozvrh, is_sprinting v M05 movement_mode Sprint, M03 je jen zrcadlí
- RES.C05 | status=open | basis=otevreno | jan_decision=none | where=OPEN.03,TERM.Action | how=význam slova Action je sjednocen ve slovníku (akce je 4. úroveň), přejmenování v kódu, rozhraní a docs je rozhodnutí Jana v OPEN.03
- RES.C06 | status=open | basis=otevreno | jan_decision=none | where=OPEN.02 | how=práh L2 je otevřený, Collapsed nebo FullyExhausted, doporučení je FullyExhausted
- RES.C07 | status=resolved | basis=fakt | jan_decision=none | where=M06 S10 poznámka | how=tvrzení konceptu, že pole prostredky je v prechody.yaml u 28 uzlů, je vůči vstupům nepravdivé: grep potvrdil 0 výskytů v mimo-repo/prechody.yaml i v mimo-repo/situace.yaml; anotace prostředků existují jen v pracovní kopii mimo vstupy, která není zdrojem; prostředky činností jsou v poli resources u ACT v X5
- RES.C08 | status=resolved | basis=jan | jan_decision=yes | where=RULE.M06.Admissibility,DEV.21 | how=M06 kontroluje přípustnost před hodnocením skóre, jediný tvrdý filtr už není jen EvaluateFood
- RES.C09 | status=resolved | basis=jan | jan_decision=yes | where=RULE.M06.ThreatResponseL1,DEV.22 | how=reakce na hrozbu projde jen při fázi Detected z M04
- RES.C10 | status=resolved | basis=jan | jan_decision=yes | where=RULE.M06.ThreeLayers,DEV.23 | how=vrstva L2 vynucený Rest při vyčerpání je přidána, práh je OPEN.02
- RES.C11 | status=resolved | basis=jan | jan_decision=yes | where=RULE.M06.HuntGiveUp,DEV.24 | how=pravidlo vzdání honu je varianta A ze souhrnu bod 1: ztráta z vnímání, únava Tired nebo prázdný sprint, čas 2 až 5 herních minut, pauza 600 s
- RES.C12 | status=proposed | basis=navrh | jan_decision=none | where=RULE.M06.Admissibility,DEV.25 | how=pauza po honu je tvrdá podmínka přípustnosti v rozhodování, ne až při provádění
- RES.C13 | status=resolved | basis=jan | jan_decision=yes | where=WF.Hunt,RULE.M06.FeedingAfterCatch,RULE.M14.FeedingFollowsCatch,DEV.26 | how=hon pokračuje do boje, krmení, poklesu hladu a mrtvoly; plížení a honička jsou oddělené kroky workflow; hlad klesá krmením i ve v1
- RES.C14 | status=proposed | basis=navrh | jan_decision=none | where=DEV.27 | how=každý klíč M06 má čtení a zápis přes OP v S4 a BehaviorState jde uložit a obnovit
- RES.C15 | status=open | basis=otevreno | jan_decision=none | where=OPEN.11,PAR.M06.no_need_strength | how=činnost bez potřeby má pracovní sílu 1,0, správná hodnota je otevřená v OPEN.11
- RES.C16 | status=resolved | basis=jan | jan_decision=yes | where=RULE.M06.CostDefinition,DEV.29 | how=cena je čas plus únava plus spotřebovaný materiál a vstupuje do skóre; způsob započtení je OPEN.15
- RES.C17 | status=resolved | basis=jan | jan_decision=yes | where=DEV.30 | how=FollowHerd není stav ani činnost, skupina je kontext
- RES.C18 | status=resolved | basis=jan | jan_decision=yes | where=DEV.04 | how=NeedId je otevřený katalog včetně Péče o tělo, hygiena je podpotřeba Péče o tělo
- RES.C19 | status=proposed | basis=navrh | jan_decision=none | where=RULE.M07.EvaluateFoodAdjusted | how=M07 nemá závislost na vyziva, strava druhu se čte z vlastní definice druhu
- RES.C20 | status=proposed | basis=navrh | jan_decision=none | where=RULE.M10.FearToSafety,M10.EV.FearRaised | how=strach zvedá Safety jen přes událost M10.EV.FearRaised, M10 do stavu M03 nezapisuje
- RES.C21 | status=resolved | basis=jan | jan_decision=yes | where=RULE.M11.CombatAsEvent,M11.EV.CombatStarted | how=boj je událost z libovolného stavu, M11 volá M06 přes událost, situační bonusy nese payload, přerušení je any
- RES.C22 | status=open | basis=otevreno | jan_decision=none | where=OPEN.31,OPEN.33 | how=základ iniciativy je pracovní (PAR.M11.initiative_base), závažnost, typ a část těla nese M11.EV.CombatHit, stupnice závažnosti a situační bonusy jsou otevřené
- RES.C23 | status=proposed | basis=navrh | jan_decision=none | where=RULE.M06.CandidateAssembly,DEV.34,OPEN.64 | how=navrh: kandidaty sestavuje M06 z katalogu, potreb, spoustecu a vnimani a stav prostredi cte pres WorldQuery; krok prostredku a workflow patri do M06 pres CheckAdmissibility a CheckMeansAvailability; rozhodne Jan v OPEN.64
- RES.C24 | status=proposed | basis=navrh | jan_decision=none | where=M12.OP.HandleCollapsed,M03.OP.AddFatigue,DEP.boj.potreby | how=M12 existuje a řeší Collapsed, M11 volá M03.OP.AddFatigue přes DEP.boj.potreby
- RES.C25 | status=open | basis=otevreno | jan_decision=none | where=OPEN.50 | how=co přesně M05 a M11 z inventáře čtou, je otevřené; doporučení je jen celková zátěž a vybavená zbraň a zbroj
- RES.C26 | status=open | basis=otevreno | jan_decision=none | where=OPEN.48 | how=rozhraní M09 pro zápis hrany zvenku je otevřené; doporučení je operace AddEdge volaná z M19
- RES.C27 | status=proposed | basis=navrh | jan_decision=none | where=RULE.M14.CarcassCreatedOnDeath,RULE.M14.FeedingFollowsCatch,RULE.M14.CarcassPersists | how=mrtvola vzniká přes M14.OP.CreateCarcass při smrti a krmení z ní sytí hlad
- RES.C28 | status=resolved | basis=jan | jan_decision=yes | where=DEV.35 | how=definice workflow žijí v katalogu vedle činností a vlastní je M06, stav běhu je v BehaviorState
- RES.C29 | status=resolved | basis=jan | jan_decision=yes | where=RULE.M06.DecisionTrace,X7 | how=záznam rozhodnutí má kontrakt v X7: kandidát, původ, přípustnost, důvod vyřazení a složky skóre
- RES.C30 | status=proposed | basis=navrh | jan_decision=none | where=TERM.Safety,M03 S10 | how=slovo Safety má tři významy podle modulu: potřeba v M03, whitelist v M04, faktor nálady v M10
- RES.C31 | status=resolved | basis=jan | jan_decision=yes | where=DEV.32 | how=Escape je ve v1 pro kořist, vynucený Rest L2 je ve v1, boj o kořist v lovu je ve v1; Hide je činnost potřeby Bezpečí; Groom je spojen s Ošetřením přes WF.Groom
- RES.C32 | status=resolved | basis=fakt | jan_decision=none | where=CROSS | how=tato specifikace pokrývá M01 až M20 všechny, včetně M01, M02 a M16 až M20
- RES.C33 | status=proposed | basis=navrh | jan_decision=none | where=RULE.M10.HappinessScale,RULE.M10.MoodCadenceSplit,RULE.M10.StressTarget | how=škála štěstí je minus 100 až 100, nálada má pomalou kadenci 10 herních minut a emoce kadenci 1 s, výpočet stresu je pracovní
- RES.C34 | status=proposed | basis=navrh | jan_decision=none | where=X2,KEYFIX.01 | how=pravidlo pojmenování klíčů je v X2, klíč posledního tiku nese prefix modulu
- RES.C35 | status=open | basis=otevreno | jan_decision=none | where=OPEN.04 | how=CHECKLIST.md M01 až M05 v main jsou zastaralé, jejich aktualizace patří k umístění specifikace v repu v OPEN.04, soubory nejsou ve vstupech
- RES.C36 | status=proposed | basis=navrh | jan_decision=none | where=DEV.40 | how=ve v1 nemá spánek samostatnou hodnotu, je jen způsob snížení únavy uvnitř WF.Rest
- RES.C37 | status=proposed | basis=navrh | jan_decision=none | where=PAR.M08.short_term_capacity,RULE.M08.Remember | how=krátkodobá paměť má kapacitu 8 podle návrhu docs, dlouhodobá 24, přesun při opakování a síle nad prahem
- RES.C38 | status=proposed | basis=navrh | jan_decision=none | where=RULE.M06.FleeSafeDistance,DEV.37,DEV.114 | how=bezpečná vzdálenost se porovnává s dosahem zraku, ne s největším poloměrem smyslů; zástupný poloměr 40 m se nepoužívá

Navíc z přílohy A: katalog důsledků je v X5 (CONS), presety jsou v OPEN.K15, bezpečné místo jako dotaz je v OPEN.63, 4. úroveň podle anatomie je v OPEN.10.

## X11 Otevřené body

Všechny OPEN jako záznamová řádka. Každý má nejméně dvě varianty, dopady, doporučení označené slovem doporučení a jan_decision=none. Nic není vydáváno za rozhodnutí Jana.

- OPEN.51 | topic=startovni katalog stitku OrganismTagCatalog | variants=A: pevny startovni katalog (prace, dravec, humanoid, lovna_zver, hrozba, samotar); B: zadny pevny startovni katalog, stitky se pridavaji po druzich bez seznamu | recommendation=doporučení: varianta A, pevny startovni katalog usnadni pravidla seznamu a presety | status=navrh | impact=bez katalogu se stitky rozjedou a pravidla v M04 a presety je nenajdou | jan_decision=none | refs=M01 docs, otevrene otazky
- OPEN.52 | topic=mapovani Resources Role na OrganismTags | variants=A: mapovani 1:1, kazda role ma prave jeden stitek; B: role se mapuje na vice stitku (napr. hospodarske na prace a lovna_zver u prasete) | recommendation=doporučení: varianta B, role v Resources jsou hrubsi nez herni skupiny | status=navrh | impact=mapovani 1:1 by ztratilo druhy ve vice skupinach | jan_decision=none | refs=M01 docs, podrobny model
- OPEN.53 | topic=konecne hodnoty DangerLevel a LifeStage | variants=A: ponechat kodovy enum VeryLow, Low, Medium, High; B: sjednotit mezistupne s Resources (velmi_nizka az vysoka) a dopsat LifeStage | recommendation=doporučení: varianta B, sjednoceni s Resources odstrani dvojí škálu | status=navrh | impact=bez sjednoceni zustanou dva zdroje pro nebezpecnost druhu | jan_decision=none | refs=M01 docs, otevrene otazky
- OPEN.10 | topic=anatomie pro uroven 4, sest otazek z anatomie_pro_cinnosti.md cast 6 Sporne body pro Jana | variants=A: vazba cast na provedeni je pole ProvedeniCinnosti na polozce Casti, casti se zavedou hned a uroven 4 ceka na ne; B: Casti nese jen Varianta (kopyta, tlapy, ruce, prezvykavy, hlodavy, selma, vsezravec, sav, chlemtani, nabirani_rukou), katalog provedeni je v M06 a uroven 4 se zatim zapise jen jako stitek druhu; C: zuby se vynechaji, staci DietType a druh, a pachove zlazy se odlozi na pozdeji | recommendation=doporučení: varianta B, mene michani sklizne a chovani, a zuby i pachove zlazy se rozhodnou zvlast podle otazek 3 a 5 (zuby jen jak, pachove zlazy jen vlk) | status=navrh | impact=bez rozhodnuti nema uroven 4 datovy kontrakt a Groom, Eat, Drink, Hunt, Escape, Play a SocialContact zustanou bez druhoveho provedeni; zdroje pro zpusob piti a ocisty chybi, hodnoty jsou odhad | jan_decision=none | refs=mimo-repo anatomie_pro_cinnosti.md, casti 1 az 6, M02 rozhodnuti 2026-12-06 o odlozeni casti tela
- OPEN.54 | topic=bonus pro stupne 33 az 40 | variants=A: rozsirit tabulku o plus 11 az plus 14 podle stareho navrhu; B: validace stupne 33 az 40 dale odmítá, dokud Jan tabulku nepotvrdi | recommendation=doporučení: varianta B, zadrzet odmítnutí, tabulka je potvrzena jen do 32 | status=navrh | impact=rozsireni bez rozhodnuti by zavedlo nepotvrzene bonusy do vsech modulu, ktere bonus ctou | jan_decision=none | refs=M02 docs, ZADANI_KOD_M02 bod 7
- OPEN.55 | topic=pravidlo dopoctu SizeClass | variants=A: trida podle maxima z hernich HeightM a LengthM vuci horni mezi, mez patri nizsi tride (soucasny navrh); B: trida jen podle vysky; C: trida podle objemu nebo hmotnosti | recommendation=doporučení: varianta A, sedi na vsech peti tvorech a je v kodu | status=navrh | impact=jine pravidlo by zmenilo tridu cloveka a skreta a tim viditelnost v M04 | jan_decision=none | refs=M02 docs, sekce SizeClass u peti tvoru
- OPEN.56 | topic=povinnost modulu anatomie | variants=A: anatomie povinna pro kazdou entitu; B: anatomie volitelna, entita bez tela ji nemusi mit (sliz), moduly ktere ji vyzaduji se pak neskladaji | recommendation=doporučení: varianta B, stav v kodu, entita bez tela je legitimni | status=navrh | impact=povinna anatomie by vyloucila entity bez tela | jan_decision=none | refs=M02 docs, povinnost modulu
- OPEN.57 | topic=rozdeleni sazby hladu a zizne na Base a Activity | variants=A: Base je 100 deleno T a Activity je 0 v prvni verzi, vzorec Base plus Activity krat A zustava; B: rozdelit sazbu na zaklad a prirustek pri aktivite, napr. polovina zaklad a polovina pri A rovno 1 | recommendation=doporučení: varianta A do prvniho scenare, rozdeleni nema zadny zdroj | status=navrh | impact=varianta B by zmenila denni prirustky a prevod jidla na body hladu | jan_decision=none | refs=M03 docs, ZADANI_KOD_M03 bod 2
- OPEN.58 | topic=sazby potreb bez cisel, Safety, SocialContact a Pece o telo | variants=A: sazby zustanou neuvedene (null), zmena nastava jen operaci RaiseSafety a SatisfyNeed; B: zadan linearni rust a pokles s rozhodnutymi cisly pro kazdou potrebu | recommendation=doporučení: varianta A, cisla chybi ve vsech zdrojich a automaticky rust by se musel hadat | status=navrh | impact=bez sazeb se Bezpeci a SocialContact meni jen podnetem zvenku, Pec o telo jen zranenim a spinou | jan_decision=none | refs=M03 docs, tabulka dat, sazby chybi
- OPEN.59 | topic=vychozi whitelist lane je cely druh jelen_evropsky vcetne samce | variants=A: whitelist zustane cely druh jelen_evropsky; B: jemnejsi podminka pres pohlavi, jen samice a mladata jsou bezpeci, samec je nezarazeny | recommendation=doporučení: varianta B, samec jelena neni pro lan bezpecny clen skupiny stejne jako samice | status=navrh | impact=varianta A nechava samce v klidovem seznamu a lan se pred nim neplasi | jan_decision=none | refs=M04 docs, tabulka dat, poznamky k whitelistu
- OPEN.60 | topic=manevrovani letce a vodniho tvora | variants=A: Maneuvering zustane mimo prvni verzi, letci a vodni tvorove pouziji stejne zpusoby jako ostatni; B: zadan minimalni polomer otaceni a stoupani jako data druhu | recommendation=doporučení: varianta A, zadny z prvnich tvoru nelita ani neplave a manevrovani nema zadny zdroj | status=navrh | impact=varianta B by vyzadovala nova pole druhu a pravidla otaceni bez podkladu | jan_decision=none | refs=M05 docs, definice, Maneuvering
- OPEN.01 | topic=socialni osa ve v1, samotarsky vlk nebo zuzena osa | variants=A samotarsky vlk, zadna socialni osa ve v1; B zuzena osa, vnimani ostatnich vlku a prislusnost ke skupine, bez lovu ve smecce a spolecneho uteku | recommendation=doporučení: varianta A, samotarsky vlk, protoze prvni scenar je bez socialniho kontextu a zuzena osa nema definovane modifikatory | status=navrh | impact=A mensi rozsah v1 a zadne skupinove modifikatory; B vyzaduje definici modifikatoru uzitku a cilu a ovlivni M09 | jan_decision=none | refs=KONCEPT_ORGANISMU.md otazka 11, sekce 4
- OPEN.02 | topic=prah vrstvy L2 vynuceneho Restu, Collapsed nebo FullyExhausted | variants=A Collapsed, posledni stupen; B FullyExhausted, predposledni stupen | recommendation=doporučení: dvě doporučení se liší; Muse doporučuje variantu B, FullyExhausted (shoda s diagramy lovu), protože Collapsed znamená kolaps a tvor se už sám nehne, zatímco vynucený Rest má tvor ještě dojít sám; AI3 doporučuje variantu A, Collapsed (shoda se souhrnem M06), protože souhrn popisuje L2 jako poslední stupeň; obě jsou návrhy, rozhodne Jan | status=navrh | impact=A tvor pada az pri kolapsu a L2 se spousti pozde; B tvor odpociva drive a hon se muze prerusit odpocinkem | jan_decision=none | refs=M03 stupne Rested, Tired, Exhausted, FullyExhausted, Collapsed; M06 souhrn bod 4
- OPEN.06 | topic=konec Hledani koristi | variants=A navrat do M06 po uplynuti casu hledani; B navrat do M06, kdyz lovec usoudi, ze v oblasti korist neni, podle poctu prohledanych mist; C hledani pokracuje do vycerpani lovce a pak vynuceny Rest | recommendation=doporučení: varianta A, casovy limit hledani, protoze je jednoducha a meritelna ve scenari; hodnota limitu zustava otevrena | status=navrh | impact=A potrebuje jen parametr casu; B vyzaduje pocitani prohledanych mist; C meni L2 a muze lovce vycerpat hledanim | jan_decision=none | refs=prechody.yaml hledani_konec, sekce 8 bod 3
- OPEN.08 | topic=mrtve konce Fight a Osetreni v prehledu chovani | variants=A Fight i Osetreni dostanou vystup do M06 po skonceni boje nebo lecby; B Fight konci jen pres potrebu Pece o telo a Osetreni jen pres Groom, bez primeho navratu; C oba stavy se z prehledu odstrani a zustanou jen uvnitr workflow | recommendation=doporučení: varianta A, kazdy stav krome end ma vystup a kazdy end se vraci do M06, jak vyzaduje X8 | status=navrh | impact=A doplni prechody o_Any_pece a navrat z Fight; B ponecha mrtve konce a porusi X8; C zjednodusi prehled, ale skryje boj a lecbu z diagramu | jan_decision=none | refs=prechody.yaml Fight, groom_osetreni
- OPEN.09 | topic=jelen ve v1, jen vnimani a utek, nebo i vlastni hlad, zizen a unava | variants=A jelen ma ve v1 jen vnimani a utek, jeho potreby se neaktualizuji; B jelen ma ve v1 i hlad, zizen a unavu a pase se, pije a odpociva | recommendation=doporučení: varianta B, protoze scenar v sekci 8 bod 1 a 14 vyzaduje, aby se jelen pasal, a bez potreb nema Eat ani Rest duvod; vnimani a utek zustavaji povinne v obou variantach | status=navrh | impact=A jednodussi v1, ale jelen stoji nebo se pase bez duvodu; B vyzaduje M03 u jelena a jeho rozhodovani, ale scenar je vernejsi | jan_decision=none | refs=sekce 8 body 1 a 14, KONCEPT testovaci scenare
- OPEN.11 | topic=sila cinnosti bez potreby | variants=A zustane pracovni hodnota 1,0; B sila se odvozuje od vahy instinktu nebo drive; C cinnost bez potreby ma silu 0 a vznikne jen spoustecem nebo udalosti | recommendation=doporučení: varianta B, protoze instinkt a drive jsou presne ten duvod, proc cinnost bez potreby vznikne, a hodnota 1,0 je jen pracovni | status=navrh | impact=A zadna zmena, ale cinnosti bez potreby biji silne potreby; B vyzaduje definici drive v M03; C vyzaduje spoustec pro kazdou takovou cinnost | jan_decision=none | refs=PAR.M06.no_need_strength, C15
- OPEN.12 | topic=dosah vypadku a dostizeni koristi | variants=A jeden parametr catch_distance_m pro vypad i dostizeni; B dva parametry, dosah vypadku a dosah dostizeni zvlast | recommendation=doporučení: varianta B, protoze vypad je utok z plizeni a dostizeni je konec stihani a muze mit jinou vzdalenost | status=navrh | impact=A jednodussi, ale mene presny; B dva parametry ke kalibraci ve scenari | jan_decision=none | refs=PAR.M06.catch_distance_m, prechody.yaml blizko a dosazeno
- OPEN.13 | topic=prahove hodnoty nebezpecnosti lovce, tri pasma | variants=A jedno cislo nebezpecnosti s dvema prahy, prijatelna a prilis nebezpecna a zivot ohrozujici; B kvalitativni hodnoceni z M14 a M11 bez cisla, jen kategorie | recommendation=doporučení: varianta A, protoze tri pasma z diagramu potrebuji dva prahy a cislo se da kalibrovat | status=navrh | impact=A vyzaduje definici nebezpecnosti v M14; B staci kategorie, ale rozhodovani je mene presne | jan_decision=none | refs=prechody.yaml nebezpecnost a nebezp_hon, M14
- OPEN.14 | topic=odlozeny zamer po preruseni vrstvou L1 Escape | variants=A odlozeny zamer prezije utek a po navratu do M06 se obnovi; B utek odlozeny zamer rusi a rozhodovani vybere znovu; C odlozeny zamer prezije jen kratky utek do daneho casu | recommendation=doporučení: varianta B, protoze po uteku je situace nova a navrat ke staremu zameru muze byt nebezpecny | status=navrh | impact=A vyzaduje uchovani odlozeneho zameru pres Escape; B jednodussi a bezpecnejsi; C potrebuje parametr casu | jan_decision=none | refs=M06.OP.CompleteIntent, RULE.M06.DeferredIntent
- OPEN.15 | topic=zpusob zapocteni ceny do skore uzitku | variants=A cena se odecte od skore jako samostatny clen; B cena deli skore, drazsi cinnost ma nizsi skore; C cena je jen lexikograficka, pri stejnem skore vyhraje levnejsi | recommendation=doporučení: varianta A, odecet, protoze cena ma stejne jednotky jako uzitek po prevodu a je pruhledna pri ladeni | status=navrh | impact=A vyzaduje prevod casu, unavy a materialu na spolecne jednotky; B nepotrebuje prevod, ale meni tvar vzorce; C je jednoducha, ale cena nerozhoduje, jen rozlisuje remizu | jan_decision=none | refs=RULE.M06.PriorityWithCost, RULE.M06.CostDefinition
- OPEN.16 | topic=rozsah a limit vysledku dotazu WorldQuery pri sestavovani kandidatu v M06 | variants=A svet doda vsechny kandidaty v dosahu vnimani; B svet doda jen nejlepsich N kandidatu na cinnost podle vzdalenosti; C svet doda kandidaty jen na vyzadani podle aktivnich potreb | recommendation=doporučení: varianta C, protoze omezuje pocet hodnoceni a odpovida toku od potreby k dotazu | status=navrh | impact=A nejvice hodnoceni a nejvetsi zatez; B potrebuje parametr N; C vyzaduje, aby M06 reklo svetu, ktere potreby jsou aktivni | jan_decision=none | refs=RULE.M06.CandidateAssembly, KONCEPT vykonnostni odhad
- OPEN.17 | topic=kadence rozhodovani a spoustace prepoctu | variants=A pevna kadence cca 1 s; B kadence cca 1 s plus okamzity prepočet pri udalosti Detected, boji nebo ztrate cile; C jen udalostni prepočet bez pevne kadence | recommendation=doporučení: varianta B, protoze L1 musi reagovat hned a bezny vyber staci po sekunde | status=navrh | impact=A jednoducha, ale pomala reakce na hrozbu; B vyzaduje seznam udalosti pro prepočet; C setri vypocet, ale hrozi zastaraly zamer | jan_decision=none | refs=PAR.M06.decision_cadence_s, Organismus.md casovani
- OPEN.18 | topic=uroven aktivity A a sazby unavy pro jednotlive cinnosti | variants=A jedna uroven aktivity pro vsechny cinnosti; B uroven aktivity podle ActivityKind z M03; C uroven aktivity podle konkretni cinnosti v definici druhu | recommendation=doporučení: varianta C, protoze hon a pastva maji jinou narocnost a definice druhu je spravne misto | status=navrh | impact=A nejmene dat, ale hruba; B vyuzije M03 sazby; C nejvice dat, ale nejpresnejsi | jan_decision=none | refs=ActivityDefinition.ActivityLevel, M03 sazby
- OPEN.19 | topic=doba trvani mrtvoly a prevzeti krmeni jinym vlkem | variants=A mrtvola trva pevnou dobu v hernich hodinach; B mrtvola trva do spotrebovani, bez casu; C mrtvola trva do spotrebovani nebo do rozkladu podle pocasi | recommendation=doporučení: varianta A, pevna doba, protoze je jednoducha a da se kalibrovat; hodnota doby zustava otevrena | status=navrh | impact=A potrebuje parametr v M14; B jednoducha, ale mrtvola muze lezet navzdy; C nejvernejsi, ale vyzaduje pocasi | jan_decision=none | refs=RULE.M06.FeedingAfterCatch, M14
- OPEN.20 | topic=Idle jako cinnost, nebo jen absence zameru | variants=A Idle je cinnost v katalogu s workflow WF.Idle; B Idle neni cinnost a zadny zamer znamena jen cekani na dalsi rozhodnuti | recommendation=doporučení: varianta A, protoze pak ma kazdy stav jedince cinnost a trace muze zapsat i nicnedelani | status=navrh | impact=A Idle ma ACT a workflow; B mene zaznamu, ale zadny zamer nema trace | jan_decision=none | refs=ACTREF.Idle, BehaviorCatalog.Idle
- OPEN.21 | topic=sezónní posun aktivity a citlivost na měsíční světlo | variants=varianta A: sezóna jen mění okna bdělosti v CircadianProfile; varianta B: samostatný sezónní parametr SeasonalActivityShift mění i hodnotu činností | recommendation=doporučení: varianta A, sezóna patří do rozvrhu jako data oken, ne do užitku | status=navrh | impact=varianta A je malá změna dat, varianta B přidává nový parametr do rozhodování | jan_decision=none | refs=docs M07 Chybějící parametry
- OPEN.22 | topic=ochota zkusit neznámé jídlo, místo nebo osobu (Neophobia a Neophilia) | variants=varianta A: jeden rys v M10, který škáluje UnknownFoodScore; varianta B: samostatný parametr preference v M07 | recommendation=doporučení: varianta A, ochota zkoušet neznámé je rys jedince, ne preference | status=navrh | impact=varianta A váže M07 na M10 přes čtení rysu, varianta B drží vše v M07 | jan_decision=none | refs=docs M07 Chybějící parametry
- OPEN.23 | topic=naučené odmítnutí po otravě (AversionLearning) a rozlišení naučené preference, návyku a naučené reakce | variants=varianta A: odmítnutí je získaná preference zapsaná přes M07.OP.Learn po události z M08; varianta B: odmítnutí je jen záznam v M08 a EvaluateFood ho čte přes Recall; varianta C: odmítnutí je naučená reakce v M08 | recommendation=doporučení: varianta A, naučená preference patří do M07, paměť je jen zdroj události | status=navrh | impact=varianta A dává M07 jeden zápis, varianta B zdvojuje logiku v EvaluateFood, varianta C míchá preferenci s reakcí | jan_decision=none | refs=docs M07 Chybějící parametry, OPEN.K14
- OPEN.05 | topic=lámání cyklů závislostí M08, M09, M10 a M03 proti M10 (M03 volitelně čte emoce kvůli strachu, M10 volitelně čte potřeby) | variants=varianta A: události místo čtení, moduly si posílají jen události a stav cizího modulu nikdy nečtou; varianta B: orchestrace přes fasádu, fasáda entity volá moduly v pevném pořadí a předává jen hodnoty; varianta C: jednosměrné čtení, hrany jdou jen jedním směrem M08 do M09 do M10 a M03 do M10 se ruší; varianta D: vyjmutí volitelných hran, M03 nečte emoce a M10 nečte potřeby vůbec | recommendation=doporučení: varianta A, události místo čtení, protože zachová kontext pro všechny čtenáře a nevytváří cyklus ani při přidání dalších modulů | status=navrh | impact=varianta A vyžaduje události u každého čtení, varianta B přidává fasádu jako nového vlastníka pořadí, varianta C ztrácí část kontextu, varianta D ztrácí strach v M03 i potřeby v M10 | jan_decision=none | refs=C01, DEV.48, DEV.50, DEV.59, CYC.01, CYC.02, CYC.03, CYC.04, CYC.05
- OPEN.24 | topic=zda naučená reakce LearnedResponse je ve v1 | variants=varianta A: ano, naučené reakce jsou ve v1 jako návrh činnosti pro M06; varianta B: ne, ve v1 je jen paměť míst, naučené reakce jsou později | recommendation=doporučení: varianta B, první scénář vlk loví jelena naučené reakce nepotřebuje | status=navrh | impact=varianta A přidává do v1 další stav a pravidlo, varianta B nechává M08 ve v1 prázdný | jan_decision=none | refs=docs M08 Otevřené otázky
- OPEN.25 | topic=potvrzení kapacit a sazeb zapomínání (krátkodobá 8, dlouhodobá 24, úbytky 20.0 a 2.0 za hodinu) | variants=varianta A: čísla z kódu se ponechají jako pracovní a kalibrují se po prvním scénáři; varianta B: čísla se před kalibrací sníží, aby paměť byla kratší a chování čitelnější | recommendation=doporučení: varianta A, čísla jsou pracovní a ladění přijde po prvním scénáři podle rozhodnutí Jana | status=navrh | impact=varianta A nemění nic, varianta B mění chování bez měření | jan_decision=none | refs=PAR.M08.short_term_capacity, PAR.M08.long_term_capacity, PAR.M08.short_term_decay_per_game_hour, PAR.M08.long_term_decay_per_game_hour
- OPEN.26 | topic=zda Friendship a Love jsou skóre, typ vazby, nebo obojí | variants=varianta A: Friendship a Love jsou jen typy vazby vedle ostatních typů; varianta B: Friendship a Love jsou skóre 0 až 100 vedle tří rozhodnutých skóre; varianta C: obojí, typ vazby plus skóre | recommendation=doporučení: varianta A, tři skóre jsou rozhodnutá a Friendship s Love se vejdou do typů vazby | status=navrh | impact=varianta A nemění datový model, varianta B přidává dvě skóre na každou hranu, varianta C přidává typ i skóre | jan_decision=none | refs=docs M09 Otevřené otázky
- OPEN.27 | topic=ktere osy hierarchie platí u samotáře | variants=varianta A: u samotáře žádná osa neplatí, hierarchie je jen ve skupině; varianta B: u samotáře platí jen Dominance vůči cizím jedincům v teritoriu; varianta C: u samotáře platí Dominance a Experience jako osobní postavení bez skupiny | recommendation=doporučení: varianta A, hierarchie je vázaná na skupinu podle docs M09 | status=navrh | impact=varianta A nechává samotáře bez hierarchie, varianta B a C přidávají hierarchii mimo skupinu | jan_decision=none | refs=docs M09 Otevřené otázky
- OPEN.28 | topic=ktere lidské osobnostní popisy v M10 mají být samostatné numerické rysy a které pouze interpretace kombinace skóre | variants=varianta A: každý lidský popis z docs M10 je samostatný rys v katalogu; varianta B: jen dvanáct základních rysů je numerických, lidské popisy jsou interpretace kombinací; varianta C: lidské popisy jsou rysy jen u humanoidů, u zvěře se nepoužívají | recommendation=doporučení: varianta B, dvanáct základních rysů stačí a lidské popisy jsou interpretace, aby katalog nerostl bez prokázání | status=navrh | impact=varianta A zvětší katalog a ladění, varianta B drží katalog malý, varianta C dělí katalog podle druhu | jan_decision=none | refs=docs M10 Rozšíření člověk, OPEN.K13
- OPEN.29 | topic=zda zvěř vždy zapojuje presvedceni | variants=varianta A: ano, každá zvěř má Conviction s výchozí hodnotou 0 a pásmem Neutral; varianta B: ne, zvěř má presvedceni vypnuté (IsActive false) a Conviction je jen pro humanoidy; varianta C: zvěř má presvedceni zapnuté jen u druhů s hierarchií | recommendation=doporučení: varianta B, přesvědčení je lidská osa a u zvěře nemá herní význam | status=navrh | impact=varianta A přidává stav každé zvěři, varianta B nechává modul prázdný u zvěře, varianta C váže přesvědčení na M09 | jan_decision=none | refs=docs M10 Otevřené otázky
- OPEN.30 | topic=pole MentalHealthState, práh stresu a typ zhroucení (StressThreshold a BreakdownType) | variants=varianta A: duševní zdraví je jen slot bez pravidel do pozdější verze; varianta B: chronický stres nad prahem vyvolá zhroucení typu útěk, agrese nebo apatie; varianta C: duševní zdraví je jen dopočítané z dlouhodobého stresu, bez vlastního stavu | recommendation=doporučení: varianta A, duševní zdraví je dlouhodobá vrstva a pravidla zhroucení potřebují měření po prvním scénáři | status=navrh | impact=varianta A nic nemění, varianta B přidává nový stav a pravidla, varianta C přidává jen výpočet | jan_decision=none | refs=docs M10 Chybějící parametry
- OPEN.07 | topic=pravidla obnoveni cinnosti po boji | variants=od preruseneho kroku; od zacatku cinnosti; zrusit cinnost a vratit se do M06 | recommendation=doporučení: od přerušeného kroku, když krok nemá vedlejší účinek a svět se nezměnil, jinak od začátku činnosti, zrušit jen když cíl zmizel nebo činnost ztratila smysl | status=navrh | impact=obnova od kroku šetří čas a zachovává postup, obnova od začátku je jednodušší a bezpečnější, zrušení je nejjednodušší ale ztrácí vykonanou práci | jan_decision=none | refs=M11.EV.CombatEnded; OPEN.06
- OPEN.31 | topic=hodnoty situacnich bonusu a postihu v boji (prekvapeni spici nebo zaneprazdnene obeti, vyhoda prostredi) | variants=pevna tabulka bonusu podle situace; bonus odvozeny z rozdilu vnimani a stavu obeti; zadny bonus, jen iniciativa navic pro utocnika | recommendation=doporučení: pevná tabulka bonusů podle situace, protože je čitelná a laditelná po prvním scénáři | status=navrh | impact=tabulka dává předvídatelné chování, odvozený bonus je složitější na ladění, žádný bonus zjednodušuje boj ale ztrácí význam překvapení | jan_decision=none | refs=M11.EV.CombatStarted; PAR.M11.surprise_bonus_sleeping
- OPEN.32 | topic=hranice uteku v boji (kdy bojovnik utece z moralky nebo ze zraneni) | variants=pevny prah zivotu (FleeThresholdHp); prah podle strachu z M10; zadny prah, utek jen rozhodnutim M06 | recommendation=doporučení: práh podle strachu z M10 s pevnou zálohou z životů, protože spojuje psychiku a zdraví | status=navrh | impact=pevný práh je jednoduchý, práh ze strachu potřebuje M10, žádné pravidlo nechává útěk jen na M06 | jan_decision=none | refs=M11.OP.Withdraw; M10
- OPEN.33 | topic=stupnice zavaznosti zraneni (vaznost_zraneni) | variants=ctyri stupne (skrabnuti, lehke, hluboke, smrtelne); stupnice 0 az 100; zavaznost jen z casti tela a typu zraneni bez cisla | recommendation=doporučení: čtyři stupně, protože přímo říkají prioritu léčení podle rozhodnutí Jana | status=navrh | impact=čtyři stupně jsou čitelné pro rozhodování, stupnice 0 až 100 je jemnější ale potřebuje prahy, závažnost bez čísla ztrácí srovnání | jan_decision=none | refs=M12.OP.ApplyDamage; KEY.zdravi.injury_severity
- OPEN.34 | topic=hodnota doby lecby (doba_lecby) podle zavaznosti a metody | variants=pevna tabulka podle stupne a metody; doba odvozena ze zivotu a regenerace; doba jen z metody bez zavaznosti | recommendation=doporučení: pevná tabulka podle stupně a metody, protože léčení má jasnou cenu v čase | status=navrh | impact=tabulka je čitelná a laditelná, odvozená doba spojuje léčení s regenerací, doba jen z metody ignoruje závažnost | jan_decision=none | refs=PAR.M12.doba_lecby; M12.OP.StartHealing
- OPEN.35 | topic=smrt ve stupni Collapsed a krvaceni v plnem modelu | variants=smrt do 1 az 6 hodin bez pomoci s deterministickym hodem ze seedu; pevny cas do smrti podle druhu; zadna smrt, jen blokace cinnosti i v plnem modelu | recommendation=doporučení: smrt do 1 až 6 hodin bez pomoci s deterministickým hodem ze seedu, protože to říkají docs M03 | status=navrh | impact=hod ze seedu zachovává determinismus, pevný čas je jednodušší, žádná smrt ruší důsledek vyčerpání | jan_decision=none | refs=M12.OP.HandleCollapsed; PAR.M12.collapsed_death_hours
- OPEN.36 | topic=kdo smi byt partner a kdy je sezona rije | variants=partner jen stejny druh a opacne pohlavi bez omezeni pribuznosti; partner jen stejny druh, opacne pohlavi a mimo pribuzenstvo; partner podle vyberu (sila, zdravi, postaveni, vzhled) | recommendation=doporučení: partner jen stejný druh, opačné pohlaví a mimo příbuzenstvo, protože to je nejjednodušší pravidlo bez nového systému výběru | status=navrh | impact=jednoduché pravidlo je snadné na implementaci, výběr podle vlastností potřebuje M10 a M12, bez omezení příbuzenství hrozí degenerace | jan_decision=none | refs=M13.OP.CanReproduce; M13.OP.StartMating
- OPEN.37 | topic=rodicovska pece: potreba, stav, nebo cinnost | variants=pece je stav v M13; pece je cinnost Reproduce s workflow; pece je podpotreba v M03 | recommendation=doporučení: péče je stav v M13 s činností krmení mláďat, protože nepotřebuje novou potřebu | status=navrh | impact=stav je nejjednodušší, činnost dává workflow a cenu, podpotřeba v M03 rozšiřuje strom potřeb | jan_decision=none | refs=M13.OP.EndParentalCare; KEY.rozmnozovani.offspring_ids
- OPEN.38 | topic=jak dlouho mrtvola vydrzi a jak rychle se kazi | variants=pevna zivotnost v hernich hodinach podle druhu; kazeni jen podle teploty a prostredi; mrtvola vydrzi, dokud se nevycerpa, bez kazeni | recommendation=doporučení: pevná životnost v herních hodinách podle druhu s kažením podle teploty, protože spojuje čas a prostředí | status=navrh | impact=pevná životnost je čitelná, kažení podle prostředí potřebuje počasí, žádné kažení zjednodušuje hru ale ztrácí tlak na rychlé zpracování | jan_decision=none | refs=PAR.M14.spoilage_rate; PAR.M14.carcass_lifetime_s
- OPEN.39 | topic=obsah profilu koristi pro jednotlive druhy (ktere casti a materialy) | variants=profil jen ze stromu anatomie druhu; profil jako data na druhu s rucnim seznamem; profil generovany z anatomie a pravidel Resources | recommendation=doporučení: profil generovaný z anatomie a pravidel Resources, protože se nemusí ručně psát pro každý druh | status=navrh | impact=generovaný profil je udržovatelný, ruční seznam je přesný ale pracný, profil jen z anatomie neumí vzácné části | jan_decision=none | refs=M14.OP.GetPartPotential; KEY.korist.part_potential
- OPEN.40 | topic=katalog dovednosti a skala urovni | variants=katalog jako data s pevnym seznamem dovednosti; katalog jako otevreny seznam v datech druhu; zadny katalog, dovednosti jen z povolani | recommendation=doporučení: katalog jako otevřený seznam v datech, protože nové položky se přidávají v datech a druhy se liší | status=navrh | impact=otevřený katalog je rozšiřitelný, pevný seznam je přehledný ale nepružný, dovednosti jen z povolání neumí zvěř a výjimky | jan_decision=none | refs=M15.OP.GetSkillLevel; PAR.M15.skill_level_max
- OPEN.41 | topic=je magie modul, nebo konfigurace atributy nebo boj | variants=varianta A: samostatny modul magie; varianta B: konfigurace v M02 atributy; varianta C: konfigurace v M11 boj | recommendation=doporučení: varianta A, samostatny modul, protoze mana ma vlastni stav, regeneraci a cenu a patri jen nekterym druhum | status=navrh | impact=varianta A: novy modul a rozhrani; varianta B: mana je jen odvozena hodnota bez stavu; varianta C: magie je jen druh utoku bez zasob | jan_decision=none | refs=docs M16 otevrene otazky;C32
- OPEN.42 | topic=tabulka many a mana u zivocichu | variants=varianta A: default 0 u vsech nemagickych druhu; varianta B: tabulka many podle povolani vazana na Inteligenci nebo Obratnost; varianta C: mana jen u druhu s priznakem magicky, ostatni modul vubec nemaji | recommendation=doporučení: varianta C pro definici druhu a varianta A jako vychozi hodnota instance, tabulka many az s M15 | status=navrh | impact=varianta A: kazdy tvor nese manu 0; varianta B: vazba na povolani vyzaduje M15; varianta C: cisty model, ale priznak magicky musi mit vlastnika | jan_decision=none | refs=docs M16;R-2026-12-06-04;R-2026-12-06-05
- OPEN.43 | topic=hranice mezi M17 a svetovym objektovym systemem | variants=varianta A: M17 drzi jen odkazy a pocty, objekty vlastni svet; varianta B: M17 vlastni sloty i objekty v nich; varianta C: sklad a inventar jsou svetove kontejnery, M17 je jen pohled jedince | recommendation=doporučení: varianta A, protoze objekty spravuje svetovy objektovy a inventarovy system a M17 je organismus, ne svet | status=navrh | impact=varianta A: jasne vlastnictvi, M17 je lehky; varianta B: duplicita objektu mezi svetem a modulem; varianta C: inventar jedince neni modul | jan_decision=none | refs=koncept radek 171;koncept radek 366;C25
- OPEN.44 | topic=majetek, vlastnictvi a dluhy, jen inteligentni tvori | variants=varianta A: vlastnictvi i dluhy v M17; varianta B: vlastnictvi v M17, dluhy mimo organismus v ekonomice; varianta C: majetek cely mimo organismus, M17 jen nosi | recommendation=doporučení: varianta B, vlastnictvi patri k jedinci, dluh je vztah k veriteli a patri ekonomice nebo M09 | status=navrh | impact=varianta A: M17 resi ekonomiku; varianta B: jasna hranice, dluhy potrebuji vlastnika; varianta C: M17 ztraci rozsireni majetku z docs | jan_decision=none | refs=docs M17 odsouhlasena rozhodnuti
- OPEN.50 | topic=C25, co presne M05 a M11 z inventare ctou | variants=varianta A: M05 cte jen celkovou zatez, M11 jen vybavenou zbran a zbroj; varianta B: M05 cte i rozlozeni zateze, M11 cte cely inventar; varianta C: M05 a M11 ctou jen udalosti Overloaded a InventoryFull, ne stav | recommendation=doporučení: varianta A, staci pro zakaz sprintu a pro boj, cele cteni je zbytecne | status=navrh | impact=varianta A: male rozhrani; varianta B: vetsi vazba a cena cteni; varianta C: nejmensi vazba, ale boj nevi o zbrani | jan_decision=none | refs=C25;R-2026-12-06-16
- OPEN.45 | topic=kapacita a retence zaznamu historie | variants=varianta A: neomezeny zaznam vsech udalosti; varianta B: kruhovy buffer s prioritou klicovych udalosti; varianta C: jen rodokmen plus klicove udalosti, bezne udalosti se nezapisuji | recommendation=doporučení: varianta B, neomezeny zaznam neroste udrzitelne a jen rodokmen je malo | status=navrh | impact=varianta A: rust pameti bez omezeni; varianta B: nutny seznam klicovych druhu; varianta C: nejjednodussi, ale chybi detail zivota | jan_decision=none | refs=docs M18;OPENREF.OPEN.K14
- OPEN.46 | topic=kdo zapisuje odkaz z pameti na historii a co se stane pri zapomenuti | variants=varianta A: M08 drzi jen id zaznamu a obsah cte z historie; varianta B: M08 kopiruje obsah zaznamu do sve pameti; varianta C: M18 posila udalost a M08 si sama vybere, co si zapamatuje | recommendation=doporučení: varianta A, historie zustava jediny zdroj pravdy a pamet jen odkazuje | status=navrh | impact=varianta A: zapomenuti v M08 nemaze historii; varianta B: kopie se mohou rozjit; varianta C: M08 musi filtrovat udalosti | jan_decision=none | refs=docs M18 rozdil od pameti;C01
- OPEN.47 | topic=krivka TamingProgress a prevod DD Ochocenost na TamingDifficulty | variants=varianta A: linearni postup, kazda pece prida stejny dil; varianta B: krivka s klesajicim vynosem, blizko hranice postup zpomaluje; varianta C: prevod podle tabulky DD, krivka dana tabulkou | recommendation=doporučení: varianta B, klesajici vynos odpovida predstave narocneho ochoceni a zabranuje rychlemu dosazeni hranice | status=navrh | impact=varianta A: nejjednodussi, ale vlk se ochoci prilis snadno; varianta B: potrebuje krivku; varianta C: zavisi na tabulce DD, ktera neni ve vstupech | jan_decision=none | refs=docs M19 otevrene otazky;OPENREF.OPEN.K16
- OPEN.48 | topic=C26, rozhrani M09 pro zapis hrany zvenku neexistuje | variants=varianta A: M09 nabidne operaci AddEdge, kterou vola M19; varianta B: zapis pres fasadu entity, M09 jen overi; varianta C: M19 drzi zadost a M09 si ji prevezme udalosti | recommendation=doporučení: varianta A, prime rozhrani M09 s operaci AddEdge je nejcistsi a drzi vlastnictvi v M09 | status=navrh | impact=varianta A: M09 musi mit operaci pro zapis zvenku; varianta B: fasada musi znat pravidla M09; varianta C: zadost muze zustat nevyzvednuta | jan_decision=none | refs=C26;docs M19;koncept rizika primeho zapisu
- OPEN.49 | topic=genetika a dedicnost v chovu odlozene, kdy a jak se rozhodne dedicny model | variants=varianta A: dedicnost az s vzorcem M13, chov do te doby jen produkty a pece; varianta B: chov bez genetiky trvale, jen produkty a pece; varianta C: chov vyzaduje ochoceni jedince a dedicnost se resi v ramci chovu | recommendation=doporučení: varianta A, dedicnost patri M13 a chov na ni jen ceka, jinak by vznikl druhy model | status=navrh | impact=varianta A: chov je do M13 ne uplny; varianta B: chov nikdy neresil plemena; varianta C: michani ochoceni a dedicnosti do jednoho modulu | jan_decision=none | refs=docs M20;docs M13;OPENREF.OPEN.K16
- OPEN.03 | topic=vyznam slova Action, premenovani v kodu, v rozhrani a v docs | variants=A: prejmenovat ActionState, ActionCandidate a ActionOption na IntentState, IntentCandidate a IntentOption; B: ponechat nazvy v kodu a prejmenovat jen v docs a v rozhrani; C: zavest alias, stary nazev zustane jako zastaraly | recommendation=doporučení: varianta A, jednotne prejmenovani odstrani dvojznacnost vsude, kde se pojem pouziva | status=navrh | impact=A vyzaduje upravu kodu a testu; B necha dvojznacnost v kodu; C zdvojuje nazvy | jan_decision=none | refs=C05, TERM.Action, M06 S6 K20
- OPEN.04 | topic=umisteni specifikace v repu, slozka, rozdeleni po modulech, vztah k existujicim M0x.md, vetev | variants=A: slozka docs/Resources/Organismus/Specifikace s M01.md az M20.md a CROSS.md na vetvi specifikace; B: specifikace primo vedle existujicich M0x.md ve stejnych slozkach; C: samostatna slozka docs/Specifikace mimo Organismus | recommendation=doporučení: varianta A, jeden adresar drzi celou specifikaci pohromade a existujici docs zustanou nedotcene | status=navrh | impact=A vyzaduje novou slozku a vetev; B michá specifikaci s podklady; C oddeluje specifikaci od konceptu | jan_decision=none | refs=zadani sekce 5, C35
- OPEN.K01 | topic=ma se Bezpeci clenit na podpotreby, nebo zustane jedna hodnota Safety | variants=A: zustane jedna hodnota Safety; B: cleni se na hrozbu, ukryt, pocasi, teritorium a skupinove bezpeci | recommendation=doporučení: varianta A do prvniho scenare, jedna hodnota staci a deleni je budouci rozsireni | status=navrh | impact=A zadna zmena, deleni by vyzadovalo pet hodnot a pravidla jejich rustu | jan_decision=none | refs=koncept sekce 8 otazka 1, OPENREF.OPEN.K01 v M03
- OPEN.K02 | topic=dostane Mysl sloty, hra, uceni a zvedavost jako potreby | variants=A: vznikne potreba Podnety, Hra a Uceni jako sloty v M03; B: zustanou jen spoustece bez potreby; C: sloty vzniknou jen u humanoidu | recommendation=doporučení: varianta B do prvniho scenare, spoustece staci a sloty by potrebovaly sazby bez zdroje | status=navrh | impact=A vyzaduje nove hodnoty a sazby; B nic nemeni; C deli model podle druhu | jan_decision=none | refs=koncept sekce 8 otazka 2, NEED.Stimuli
- OPEN.K03 | topic=rozmnozovani jako pud, ma vzniknout hodnota | variants=A: vznikne hodnota, roste casem a syti ji pareni; B: zustane jen cinnost z M13 bez hnaci potreby | recommendation=doporučení: varianta B do prvniho scenare, rozmnozovani je cinnost a hodnota by potrebovala sazbu bez zdroje | status=navrh | impact=A vyzaduje novou hodnotu v M03 a sazbu; B nic nemeni | jan_decision=none | refs=koncept sekce 8 otazka 3, NEED.Reproduction
- OPEN.K04 | topic=vzduch a vylucovani, vedome vynechat | variants=A: vedome vynechat, na sousi nejsou potreba; B: zavest jako potreby s rozsahem jen pod vodou a v kouri | recommendation=doporučení: varianta A, na sousi je nepotrebujeme a rozsah je mimo prvni scenar | status=navrh | impact=A vzduch a vylucovani nejsou v modelu; B vyzaduje nove hodnoty a pravidla prostredi | jan_decision=none | refs=koncept sekce 8 otazka 4
- OPEN.K05 | topic=pohyb jako potreba, nebo jen prostredek | variants=A: pohyb je jen prostredek k ostatnim potrebam; B: vznikne potreba pohybu, zver v kleci ma potrebu se hybat | recommendation=doporučení: varianta A do prvniho scenare, pohyb je prostredek a potreba by potrebovala sazbu bez zdroje | status=navrh | impact=A nic nemeni; B vyzaduje novou hodnotu a sazbu | jan_decision=none | refs=koncept sekce 8 otazka 5, NEED.Movement
- OPEN.K06 | topic=ohodnoceni investice, jak rozhodovani oceni vyrobni akci s vynosem pozdeji | variants=A: investice se neoceni, uzitkova funkce zna jen okamzity prospech; B: investice dostane oznacene misto v modelu a oceni ji pozdejsi planovaci vrstva; C: investice se oceni slevou budouci hodnoty | recommendation=doporučení: varianta B, odpovida rozhodnuti Jana, budouci hodnota je az pozdejsi planovaci vrstva | status=navrh | impact=A vyrobni akce nevyhraji; B vyzaduje oznacene misto a planovaci vrstvu; C vyzaduje slevu bez zdroje | jan_decision=none | refs=koncept sekce 8 otazka 6, sekce 4
- OPEN.K07 | topic=verze cinnosti, nahrada, nebo alternativa | variants=A: lepsi verze starou nahradi; B: lepsi verze se prida vedle stare jako zaloha | recommendation=doporučení: varianta B, zaloha zachova stare chovani a umozni srovnani | status=navrh | impact=A stara verze zmizi; B katalog roste a rozhodovani musi volit verzi | jan_decision=none | refs=koncept sekce 8 otazka 7
- OPEN.K08 | topic=prostredky, jen koncepcni klasifikace, nebo typovane kontrakty | variants=A: ctyri typy zustanou jen koncepcni klasifikaci; B: stanou se typovanymi kontrakty v Resources a Spolecne | recommendation=doporučení: varianta B, typovane kontrakty umozni kontrolu pripustnosti a dostupnosti | status=navrh | impact=A prostredky zustanou jen v textu; B vyzaduje kontrakty a vlastniky | jan_decision=none | refs=koncept sekce 8 otazka 8, TERM.Means
- OPEN.K09 | topic=kde je ulozen a vykonavan stav beziciho workflow | variants=A: zustane v BehaviorState v M06 i pro vnorene retezce; B: pro pozdejsi vnorene vyrobni retezce humanoidu vznikne samostatny system workflow | recommendation=doporučení: varianta A pro v1, pro pozdejsi retezce zustava otazka otevrena | status=navrh | impact=A stav je na jednom miste; B vyzaduje novy system a migraci stavu | jan_decision=none | refs=koncept sekce 8 otazka 9, sekce 4, TERM.Workflow
- OPEN.K10 | topic=minimalni rozdil mezi zamerem, workflow, procedurou a akci v implementaci | variants=A: rozdil je jen v nazvech, implementace pouzije jeden typ s urovni; B: kazda uroven ma vlastni typ a rozhrani; C: zamer a workflow jsou typy, procedura a akce jsou jen data | recommendation=doporučení: varianta C, zamer a workflow potrebuji stav a rizeni, procedura a akce jsou data v katalogu | status=navrh | impact=A nejmene kodu, ale urovne se michaji; B nejvic typu; C deli rizeni a data | jan_decision=none | refs=koncept sekce 8 otazka 10, X1
- OPEN.K11 | topic=socialni osa ve v1, samotarsky vlk, nebo zuzena osa | variants=A: zustane samotarsky vlk; B: zuzena osa, vnimani ostatnich vlku a prislusnost ke skupine, bez lovu ve smecce a spolecneho uteku | recommendation=doporučení: varianta A, prvni scenar je bez socialniho kontextu a zuzena osa nema definovane modifikatory | status=navrh | impact=A mensi rozsah v1; B vyzaduje definici modifikatoru | jan_decision=none | refs=koncept sekce 8 otazka 11, OPEN.01
- OPEN.K12 | topic=jak se M09 zapojuje do M06 | variants=A: M09 je volitelna zavislost M06 pres M09.OP.GetGroupContext; B: M09 se zapojuje jen udalostmi, bez cteni; C: M09 se do M06 nezapojuje vubec | recommendation=doporučení: varianta A, volitelna zavislost drzi kontext a ve v1 chybi | status=navrh | impact=A M06 cte kontext, kdyz M09 existuje; B jen udalosti; C zadny kontext | jan_decision=none | refs=koncept sekce 8 otazka 12, DEP.rozhodovani.socialni_vazby
- OPEN.K13 | topic=ktere lidske osobnostni popisy v M10 maji byt samostatne numericke rysy a ktere pouze interpretace kombinace skore | variants=A: kazdy lidsky popis je samostatny rys; B: jen dvanact zakladnich rysu je numerickych, lidske popisy jsou interpretace kombinaci; C: lidske popisy jsou rysy jen u humanoidu | recommendation=doporučení: varianta B, dvanact zakladnich rysu staci a katalog neroste bez prokazani | status=navrh | impact=A katalog roste; B katalog zustava maly; C deli katalog podle druhu | jan_decision=none | refs=koncept sekce 8 otazka 13, OPEN.28
- OPEN.K14 | topic=jak rozlisit naucenou preferenci, navyk a naucenou reakci v M07 a M08 | variants=A: naucena preference je v M07, navyk je zaznam v M07, naucena reakce je v M08; B: vsechno je jen zaznam v M08 a M07 ho cte; C: preference a navyk jsou v M07, reakce je jen spoustec v M06 | recommendation=doporučení: varianta A, kazdy pojem ma sveho vlastnika a rozhrani | status=navrh | impact=A tri vlastnici a tri rozhrani; B jeden vlastnik, ale M07 cte pamet; C reakce nema vlastnika | jan_decision=none | refs=koncept sekce 8 otazka 14, OPEN.23
- OPEN.K15 | topic=presety, kde ziji, semantika, osy, verzovani | variants=A: presety ziji v datovych souborech vedle definic druhu, druh preset doplnuje vychozi hodnoty, osy zustanou dve, verzovani pres cislo verze definice; B: presety ziji v kodu, druh preset prepisuje, osy se rozsiri o vsezravce, verzovani neni | recommendation=doporučení: varianta A, data vedle druhu a doplnovani jsou udrzitelne a verzovani chrani existujici instance | status=navrh | impact=A vyzaduje soubory a cislo verze; B je jednodussi, ale krehci | jan_decision=none | refs=koncept sekce 8 otazka 15, TERM.Preset
- OPEN.K16 | topic=kdy a jak bude rozhodnuta geneticka korekce, ktera je nyni odlozena | variants=A: geneticka korekce se rozhodne s vzorcem dedicnosti v M13; B: geneticka korekce zustane odlozena a sloty zustanou prazdne; C: geneticka korekce se rozhodne po prvnim scenare kalibraci | recommendation=doporučení: varianta C, kalibrace po prvnim scenare da cisla z mereni, ne z odhadu | status=navrh | impact=A korekce ceka na M13; B sloty zustanou prazdne; C cisla prijdou z mereni | jan_decision=none | refs=koncept sekce 8 otazka 16, PAR.M08.genetic_capacity_bonus, PAR.M11.genetic_attack_bonus
- OPEN.61 | topic=retence a velikost zaznamu rozhodnuti | variants=A: zustane jen posledni rozhodnuti v KEY.rozhodovani.decision_trace; B: kruhovy buffer poslednich N rozhodnuti; C: uplna historie do M18 | recommendation=doporučení: varianta B, kruhovy buffer drzi historii pro ladeni a neroste bez omezeni, hodnota N zustava otevrena | status=navrh | impact=A nejmene pameti, ale zadna historie; B potrebuje parametr N; C nejvice pameti a vazbu na M18 | jan_decision=none | refs=X7, KEY.rozhodovani.decision_trace
- OPEN.62 | topic=plati pauza 600 s i po lovu ze zabavy a z uceni | variants=A: ano, stejna pauza 600 s i po lovu ze zabavy a z uceni; B: ne, lov ze zabavy a z uceni pauzu nema; C: kratsi pauza pro lov ze zabavy a z uceni | recommendation=doporučení: varianta A, korist se pouci i po lovu ze zabavy a pauza je stejna pro vsechny spoustace | status=navrh | impact=A jednoduche a stejne; B zabava a uceni mohou lovit bez prestavky; C potrebuje druhou hodnotu pauzy | jan_decision=none | refs=RULE.M06.HuntGiveUp, WF.Hunt spoustace zabava a uceni
- OPEN.63 | topic=kdo vlastni dotaz na bezpecne misto | variants=A: svet pres WorldQuery, M06 jen cte vysledek; B: M04 vnimani, bezpecne misto je vnimany ukryt; C: M06 rozhodovani, bezpecne misto je vypocet z polohy a hrozby | recommendation=doporučení: varianta A, svet vlastni objekty a ukryt je objekt sveta | status=navrh | impact=A M06 jen cte; B M04 musi znat ukryty; C M06 pocita s mapou sveta | jan_decision=none | refs=priloha A Plus, ST.Prehled.bezpecne_misto

- OPEN.64 | topic=kdo sestavuje kandidaty cinnosti pro M06 (rozdil Muse a MiniMax M4) | variants=A: M06 sestavuje kandidaty z katalogu cinnosti, potreb, spoustecu a vnimani a stav prostredi cte pres WorldQuery; B: svet sestavuje kandidaty pres WorldQuery a M06 je jen hodnoti (smer kodu ActionOption a puvodni Muse); C: svet doda seznam objektu v dosahu a M06 z nich sestavi kandidaty jen pro aktivni potreby | recommendation=doporučení: varianta A, cista odpovednost: M06 vlastni volbu a zaznam rozhodnuti (puvod kandidata), svet jen odpovida na dotazy o stavu prostredi | status=navrh | impact=A meni kod ActionOption z vstupu na vnitrni typ M06 a vyzaduje WorldQuery jako ctecí rozhrani; B nechava puvod kandidata mimo M06 a stopa rozhodnuti vi mene; C je mezistupen | jan_decision=none | refs=RULE.M06.CandidateAssembly,DEV.34,RES.C23,OPEN.16
- OPEN.65 | topic=vazba M10 a M03 bez cyklu (rozdil Muse a MiniMax M4) | variants=A: oba smery jen udalostmi, M10.EV.FearRaised do M03 a M03.EV.NeedUrgencyChanged do M10; B: M10 cte M03 volitelne a M03 dostava strach udalosti (MiniMax M4); C: M10 potreby vubec necte | recommendation=doporučení: varianta A, graf req a opt zustava acyklicky a oba moduly maji kontext | status=navrh | impact=A vyzaduje dve udalosti a jejich kadenci; B nechava cyklus M03 a M10 pri cteni; C ztraci vliv hladu na naladu | jan_decision=none | refs=CYC.02,OPEN.05,DEP.emoce_nalada.potreby,DEP.potreby.emoce_nalada
- OPEN.66 | topic=jednotne pravidlo spoustecu pro cinnosti bez potreby | variants=A: pole trigger s hodnotami need, event, threshold, command, parent, fallback a pole trigger_src u kazde ACT; B: ponechat kodovou silu 1,0 pro cinnost bez potreby bez spoustece; C: kazde cinnosti bez potreby pridat vlastni drive v M03 | recommendation=doporučení: varianta A, je jednoznacna, kontrolovatelna skriptem a nezavadi nove potreby; sila kandidata zustava OPEN.11 | status=navrh | impact=A meni katalog ACT a sestaveni kandidatu v M06; B nechava cinnosti bez potreby bit silne potreby; C rozsiruje model potreb bez zdroje | jan_decision=none | refs=TERM.Trigger,X5,OPEN.11,OPEN.K02
- OPEN.67 | topic=granularita stitku v1 | variants=A: stitky po polozkach V1.Mxx.nn u kazdeho KEY, OP a EV plus souhrnny radek V1.Mxx; B: jen souhrnny radek po modulech | recommendation=doporučení: varianta A, vyrez v1 je pak primo seznam ID a kontrola je strojova | status=navrh | impact=A vic radku, ale jednoznacny vyrez; B kratsi, ale nejasne hranice v modulech castecne ve v1 | jan_decision=none | refs=S11 vsech modulu,DOD.14
- OPEN.68 | topic=jazyk a tvar ID parametru a klicu | variants=A: anglicke snake_case nazvy podle kodu (PAR.M02.max_endurance); B: ceske nazvy podle docs (PAR.M02.vytrvalost_max) | recommendation=doporučení: varianta A, nazvy sedi s kodem a s klici, ceske vysvetleni zustava v poli src a v textu | status=navrh | impact=A vyzaduje prejmenovani ceskych nazvu z MiniMax M4 pri slucovani (provedeno); B by vyzadovala prejmenovani nazvu z kodu | jan_decision=none | refs=X4,DEV.127
- OPEN.69 | topic=poradi a idempotence doruceni udalosti pri lamani cyklu udalostmi | variants=A: kazdy modul si udalosti cte primo a zpracovava samostatne, poradi neni definovane; B: fasada organismu doruci udalosti v definovanem poradi a zajisti jedno zpracovani kazde udalosti; C: udalosti se radi podle tiku a id udalosti ve fronte bez fasady | recommendation=doporučení: varianta B, fasada s definovanym poradim; kazda udalost ma stabilni ID, zdroj, tik, ucastniky a typ, zpracovani musi byt idempotentni, aby se pri opakovani neuplatnil vedlejsi ucinek dvakrat | status=navrh | impact=A muze dat ruzne poradi a opakovane vedlejsi ucinky; B dava deterministicky model, ale vyzaduje poradi a idempotenci; C nepotrebuje fasadu, ale poradi musi resit kazdy prijemce | jan_decision=none | refs=OPEN.05,OPEN.65,CYC.01,X6

## X12 Odchylky od kódu a konceptu

DEV záznamy posbírané z modulů (DEV.01 až DEV.100) a vlastní odchylky a sjednocovací opravy z rozsahu DEV.101 až DEV.120.

- DEV.01 | where=M02.S7 a M02.S1 | from=koncept, mapovani z 11. 12.: procedura je vykonavatelny krok a akce je synonymum | to=zadani sekce 4: procedura je obecna podcinnost (3. uroven), akce je druhove provedeni podle anatomie (4. uroven) | reason=sekce 4 zadani je zavazna a nemenna a prepisuje mapovani z konceptu | authority=zadani sekce 4
- DEV.02 | where=M02.S5, PAR.M02.sizeclass_D | from=M02 docs: meze jen pro A0 az C | to=kod pridava horni mez D 20 m a tridu E nad 20 m jako provizorium | reason=bez meze D a E by nebylo mozno zaradit tvory nad 3 m | authority=kod, ZADANI_KOD_M02 bod 4
- DEV.03 | where=M02.S5, PAR.M02.skala_atributu | from=M02 docs: skala atributu je 1 az 40 | to=kod validace stupne 33 az 40 odmítá, protoze tabulka bonusu je potvrzena jen do 32 | reason=odmitnuti je provizorium do rozhodnuti Jana o bonusech 33 az 40 | authority=kod, ZADANI_KOD_M02 bod 7
- DEV.04 | where=M03.S2 a M03.S4 | from=kod: NeedId je uzavreny enum Hunger, Thirst, Fatigue, Safety, SocialContact | to=koncept chce otevreny katalog potreb vcetne Pece o telo, hygiena je podpotreba Pece o telo | reason=otevreny katalog je pozadavek konceptu, kod ho neumoznuje bez zmeny enumu | authority=koncept a priloha A C18
- DEV.05 | where=M03.S2, klice is_night a is_sprinting | from=kod: is_night a is_sprinting jsou ulozene v potreby | to=jediny zdroj pravdy pro noc je M07 rozvrh a pro sprint je movement_mode Sprint v M05, M03 hodnoty jen cte | reason=duplicitni zdroj pravdy, priloha A C04 | authority=zadani, koordinovane rozhodnuti C04
- DEV.06 | where=M03.S5, PAR.M03.full_sleep_base_hours a PAR.M03.rest_effect_factor | from=docs M03: definice jmenuje RestRecoveryRate a SleepRecoveryRate | to=kod pouziva FullSleepBaseHours (8) a RestEffectFactor (0.5), protoze D3 str. 78 jinou sazbu nedava | reason=pravidlo D3 je jen plny spanek odecte vytrvalost bodu a odpocinek bez spanku napul | authority=kod, ZADANI_KOD_M03 bod 18
- DEV.07 | where=M03.S6, RULE.M03.ShadowFatigue | from=docs M03: po smene bez cinnosti zbude ctvrtina stinovych bodu | to=kod rika, ze zbyla ctvrtina prestane byt stinova a odpocinek ubira nejdriv stinove body | reason=docs poradi a dalsi osud zbylych bodu neuvadeji | authority=kod, ZADANI_KOD_M03 krok 2
- DEV.08 | where=M03.S6, RULE.M03.FatiguePenalty | from=docs M03: stupen Collapsed ma jen omdleni, postihy neuvadi | to=kod ponechava postihy FullyExhausted i na Collapsed a FastestAllowedMovement je None | reason=stupen Collapsed neni lepsi nez predchozi, udalost a hod 1k6 patri M12 | authority=kod, ZADANI_KOD_M03 bod 8
- DEV.14 | where=M03.S5, PAR.M03.daily_water_need_decided | from=kod: ReferenceCreatures maji celkovou vodu lane 8000 ml a zajice 400 ml jako provizorium | to=docs M03: Jan odsouhlasil 2026-12-06 03:33 celkovou vodu lan 12000 ml, zajic 1000 ml a vlk 2400 ml | reason=docs jsou novejsi a vyssi autorita nez testovaci data v kodu | authority=M03 docs, tabulka dat
- DEV.09 | where=M04.S2, KEY.vnimani.last_update_tick_vnimani | from=kod: klic last_update_tick vlastni potreby i vnimani, sestaveni pada na DuplicateOwnedValue | to=specifikace prejmenovava klic M04 na last_update_tick_vnimani, M03 si last_update_tick ponechava | reason=koordinovane rozhodnuti C02, nazev klice musi byt globalne jedinecny | authority=zadani, koordinovane rozhodnuti C02, priloha A C02
- DEV.10 | where=M04.S6, RULE.M04.SuspicionRate | from=docs M04: kadence mluvi o hernim case | to=kod pocita sazby podezreni v realnych sekundach, 10 tiku je 1 s, stejne jako sprint v M03 a pohyb v M05 | reason=tabulka ma FillRate a DecayRate v bodech za sekundu a priklad 70 az klid za 14 s je v realnych sekundach | authority=kod, ZADANI_KOD_M04 bod 1
- DEV.11 | where=M04.S6, RULE.M04.Relation | from=docs M04: konflikt seznamu na stejne vrstve neni urcen | to=kod rika, ze vyjimka jedince prebiji druh a na stejne vrstve vyhrava blacklist | reason=bez pravidla prednosti by byl vztah neurceny | authority=kod, ZADANI_KOD_M04 bod 3
- DEV.12 | where=M05.S1 a M05.S6, RULE.M05.MobilityK | from=docs M05 bod M05-1 A: Mobility v prvni verzi neni a herni rychlosti se z atributu nepocitaji | to=rozhodnuti Jana 2026-12-06 17:33: pohyblivost se zavadi ted jako nasobic k vsech rychlosti jedince, tabulkove rychlosti zustavaji pro prumerneho jedince | reason=rozhodnuti Jana prepisuje puvodni vyklad M05-1 A a M05-2 | authority=M05 docs, rozhodnuti 2026-12-06 17:33
- DEV.13 | where=M05.S6, RULE.M05.MobilityK | from=kod puvodne: P mimo 1 az 32 mel hazet vyjimku | to=kod oreze P na 1 az 32 pred ctenim tabulky, bonusy 33 az 40 se nevymysleji | reason=potvrzeno Janem 2026-12-06 20:49, R-2026-12-06-29, variantou bylo rozsireni tabulky | authority=M05 docs, R-2026-12-06-29
- DEV.15 | where=M05.S7 | from=koncept, mapovani z 11. 12.: procedura je vykonavatelny krok | to=zadani sekce 4: procedura je obecna podcinnost (3. uroven), akce je druhove provedeni podle anatomie (4. uroven), pohyb provadi akce | reason=sekce 4 zadani je zavazna a nemenna a prepisuje mapovani z konceptu | authority=zadani sekce 4
- DEV.21 | where=M06.S6 K4 a M06.OP.CheckAdmissibility | from=kod nekontroluje pripustnost | to=kontrola pripustnosti pred hodnocenim skore | reason=sekce 4 zadani, tvrde podminky se nedaji obejit | authority=sekce 4, C08
- DEV.22 | where=M06.S6 K3 a RULE.M06.ThreatResponseL1 | from=kod pusti hrozbu i bez Detected pri Relation Threat | to=hrozba projde jen pri fazi Detected z M04 | reason=vrstva L1 plati jen pri Detected | authority=sekce 4, C09
- DEV.23 | where=M06.S6 K5 a RULE.M06.ThreeLayers | from=kod je cisty uzitek bez L2 | to=pridana vrstva L2 vynuceny Rest pri vycerpani | reason=tri vrstvy jsou rozhodnute v souhrnu bod 4 | authority=sekce 4, C10
- DEV.24 | where=M06.S6 K10 a RULE.M06.HuntGiveUp | from=kod vzda hon podle polomeru, casu a rychlosti | to=varianta A, ztrata z vnimani nebo unava Tired nebo prazdny sprint nebo cas 2 az 5 minut | reason=volba Jana v souhrnu bod 1 | authority=souhrn bod 1, C11
- DEV.25 | where=M06.S6 K11 a RULE.M06.Admissibility | from=kod rusi pauzu az pri provadeni | to=pauza po honu je tvrda podminka pripustnosti v rozhodovani | reason=Hunt nesmi byt vybran behem pauzy 600 s | authority=souhrn bod 1, C12
- DEV.26 | where=M06.S6 K12 a WF.Hunt | from=kod konci hon jen vysledkem Caught | to=hon pokracuje do boje, krmeni, poklesu hladu a mrtvoly | reason=rozhodnuti Jana o krmeni po uloveni a mrtvole jako zdroji | authority=sekce 4, C13
- DEV.27 | where=M06.S2 a M06.S4 | from=kod deklaruje klice, ale nikdo je necte ani nezapisuje | to=kazdy klic ma cteni a zapis pres OP v S4 a BehaviorState jde ulozit a obnovit | reason=stav musi byt citelny a ulozitelny, jinak nelze obnovit beh | authority=C14
- DEV.28 | where=PAR.M06.no_need_strength a OPEN.11 | from=kod dava cinnosti bez potreby silu 1,0 | to=hodnota zustava jen jako pracovni do rozhodnuti v OPEN.11 | reason=nikdo jeji spravnou hodnotu nerozhodl | authority=C15
- DEV.29 | where=RULE.M06.CostDefinition a M06.OP.ComputeScore | from=kod ani docs cenu neobsahuji | to=cena je cas plus unava plus spotrebovany material a vstupuje do skore | reason=rozhodnuti Jana z 11. 12. 2026 | authority=sekce 4, C16
- DEV.30 | where=M06.S7 | from=FollowHerd je v BehaviorCatalog a v matici souhrnu | to=FollowHerd neni stav ani cinnost, skupina je kontext | reason=rozhodnuti Jana z 10. 12. 2026 | authority=sekce 4, C17
- DEV.31 | where=M06.S6 K20 | from=kod a docs M06 pouzivaji Action pro zvoleny zamer | to=Action je az 4. uroven, zvoleny zamer se jmenuje zamer | reason=zavazny slovnik ze sekce 4 | authority=sekce 4, C05
- DEV.32 | where=M06.S7 a M06.S11 | from=prechody.yaml ma Escape, Rest a Fight s v1 false | to=Escape je ve v1 pro korist, vynuceny Rest L2 je ve v1, boj o korist v lovu je ve v1 | reason=prvni scenar vyzaduje utek koristi a boj v lovu | authority=sekce 4, C31
- DEV.33 | where=M06.OP.RecordDecision a RULE.M06.DecisionTrace | from=kod ma jen ActionCandidate se slozkami skore, bez duvodu vyrazeni | to=zaznam rozhodnuti ma kandidata, puvod, vysledek pripustnosti, duvod vyrazeni a slozky skore | reason=zaznam rozhodnuti je ve v1 rozhodnuty | authority=sekce 4, C29
- DEV.34 | where=RULE.M06.CandidateAssembly | from=kod bere ActionOption zvenku a krok prostredku a workflow nema vlastnika | to=kandidaty sestavuje M06 z katalogu, potreb, spoustecu a vnimani; WorldQuery jen cte stav prostredi; krok prostredku a workflow patri do M06 pres CheckAdmissibility a CheckMeansAvailability (navrh OPEN.64) | reason=kontrakt dostupnosti prostredku musi mit vlastnika | authority=C23
- DEV.35 | where=M06.S7 WF seznam | from=workflow jako datovy kontrakt nema vlastnika ani umisteni | to=definice workflow ziji v katalogu vedle cinnosti a vlastni je M06, stav behu je v BehaviorState | reason=sekce 4, stav behu je v BehaviorState v M06 | authority=C28
- DEV.36 | where=uvod a slovnik | from=koncept z 11. 12. mapuje Procedura jako vykonatelny krok | to=Procedura je obecna podcinnost 3. urovne a definice s kroky je workflow | reason=zavazny slovnik ze sekce 4 prepisuje mapovani z konceptu | authority=sekce 4
- DEV.37 | where=RULE.M06.FleeSafeDistance | from=kod porovnava bezpecnou vzdalenost s nejvetsim polomerem smyslu | to=bezpecna vzdalenost se porovnava s dosahem zraku | reason=volba Jana v souhrnu bod 2 | authority=souhrn bod 2, C38
- DEV.38 | where=M06.S6 K10 a PAR.M06.hunt_give_up_radius_m | from=kod pouziva polomer vzdani honu | to=polomer vzdani honu je nahrazen ztratou koristi z vnimani | reason=varianta A v souhrnu bod 1 polomer nepouziva | authority=souhrn bod 1, C11
- DEV.39 | where=M06.S6 K10 a M06 docs | from=simulace pouziva sanci dostizeni z hashe 0,5 u vlka | to=sance z hashe se nepouziva, dostizeni je fyzika z M05 a pravidlo vzdani | reason=fyzika dostizeni je rozhodnuta v R-2026-12-06-19 | authority=ROZHODNUTI.md, C11
- DEV.40 | where=M06.S7 Sleep a Rest | from=kod rozlisuje Sleep a Rest jako dva ucinky | to=ve v1 nema spanek samostatnou hodnotu, je jen zpusob snizeni unavy | reason=M03 ve v1 nema samostatnou hodnotu spanku | authority=C36
- DEV.41 | where=M07.S6 RULE.M07.IsNight a M03 is_night | from=kód main M03 má vlastní is_night a kód MiniMax rozvrh má vlastní IsNight | to=jediný zdroj pravdy pro noc je M07 rozvrh, M03 ho přijímá událostí M07.EV.DayPartChanged | reason=C04, dva zdroje pravdy pro tutéž skutečnost | authority=zadání sekce 4 a příloha A C04
- DEV.42 | where=M07.S3 a RULE.M07.EvaluateFoodAdjusted | from=kód MiniMax PreferenceModule má volitelnou závislost na vyziva a čte z ní typ stravy | to=typ stravy se čte z vlastní definice druhu, závislost na vyziva se ruší | reason=C19, M03 říká že preference na vyziva závislá být nemá | authority=zadání příloha A C19
- DEV.43 | where=M07.S4 OP CanSleep a RegisterSleep | from=kód rozvrh rozlišuje Sleep a Rest jako dva účinky, M03 v1 nemá samostatnou hodnotu spánku | to=Sleep zůstává činnost s účinkem spánku a počítadlem v rozvrhu, Rest zůstává činnost odpočinku; deficit spánku není samostatná hodnota potřeby v M03 v1, spánek snižuje únavu přes M03 | reason=C36, rozpor mezi rozvrhem a M03 v1 | authority=zadání příloha A C36
- DEV.44 | where=M07.S4 OP GetActivityWeight | from=kód a koncept používají anglický pojem pro akci pro zvolený záměr | to=výstup GetActivityWeight je násobič hodnoty činnosti pro záměr podle slovníku sekce 4, anglický pojem pro akci se pro záměr nepoužívá | reason=sekce 4 zadání, záměr je volba činnosti v M06, akce je druhové provedení 4. úrovně | authority=zadání sekce 4
- DEV.45 | where=M07.S4 OP EvaluateFood | from=kód M07 EvaluateFood je jediný tvrdý filtr přípustnosti v kódu | to=EvaluateFood zůstává tvrdým filtrem jen pro potravu, plná kontrola přípustnosti všech kandidátů patří do M06 | reason=C08, kód M06 přípustnost nekontroluje | authority=zadání příloha A C08
- DEV.46 | where=M08.S2 a RULE.M08.ShortTermOverflow a RULE.M08.LongTermOverflow | from=docs M08 navrhují kruhový buffer 8 záznamů na jedince | to=dva buffery pevné kapacity, krátkodobá 8 a dlouhodobá 24 záznamů, krátkodobá vyhazuje nejstarší, dlouhodobá nejslabší, přesun při opakování | reason=C37, kód MiniMaxu má dvě paměti s přesunem při opakování a docs mají jeden kruhový buffer | authority=zadání příloha A C37
- DEV.47 | where=M08.S2 KEY.pamet.acquired_trait_deltas a RULE.M08.TraitDeltaEvidence | from=kód MiniMaxu drží AcquiredTraitDelta v M08 a kód M10 drží personality_acquired | to=jediným vlastníkem a měničem rysů je M10, M08 drží jen evidenci změn s vazbou na vzpomínku | reason=C03, jen M10 smí ukládat a měnit rysy | authority=zadání příloha A C03
- DEV.48 | where=M08.S3 DEP.pamet.socialni_vazby a DEP.pamet.emoce_nalada | from=kód MiniMaxu deklaruje M09 a M10 jako volitelné závislosti ke čtení | to=závislosti jsou jen událostní (kind event), M08 stav M09 ani M10 nečte | reason=C01, čtení by uzavřelo cykly M08, M09, M10 a M03, cyklus je chyba sestavení | authority=zadání příloha A C01 a sekce 5 OPEN.05
- DEV.49 | where=M09.S4 OP CreateBond | from=docs M09 a M19 říkají že M19 při dosažení hranice vytvoří hranu v M09, ale rozhraní M09 pro zápis zvenku neexistuje | to=M19 volá M09.OP.CreateBond, zápis do stavu M09 dělá jen M09; M19 sama do stavu M09 nezapisuje | reason=C26, přímý zápis mezi moduly je riziko podle konceptu | authority=zadání příloha A C26
- DEV.50 | where=M09.S3 DEP.socialni_vazby.pamet a DEP.socialni_vazby.povaha_rysy a DEP.socialni_vazby.emoce_nalada | from=docs M09 uvádějí závislosti M8 a M10 bez rozdělení na čtení a události | to=závislosti na M08 a M10 jsou jen událostní (kind event), M09 jejich stav nečte | reason=C01, čtení by uzavřelo cykly M08, M09, M10 a M03 | authority=zadání příloha A C01 a sekce 5 OPEN.05
- DEV.51 | where=M09.S2 KEY.socialni_vazby.hierarchy_scores a RULE.M09.HierarchyOneAxis | from=docs M09 mají šest os hierarchie (Authority, Dominance, Prestige, Power, Experience, Wealth) | to=ve v1 je postavení jedna osa na skupinu, šest os je později jako data | reason=Jan rozhodl t1299u že postavení ve skupině je samostatná jedna osa | authority=docs M09 t1299u a zadání sekce 3
- DEV.52 | where=M09.S6 RULE.M09.RelationshipStructure | from=starší docs měly enum RelationshipType (Stranger, Acquaintance, Friend, CloseFriend, Mate, Family, Rival, Enemy) | to=enum je nahrazený rozdělením typ vazby plus hodnocení plus konflikt | reason=Jan rozhodl t1322u, starý enum míchal typ vazby a valenci | authority=docs M09 t1322u
- DEV.60 | where=M09.S2 HerdCohesion a GroupDanger | from=docs M09 uvádějí HerdCohesion jako svět nebo computed a GroupDanger jako computed bez vlastníka | to=HerdCohesion a GroupDanger jsou dopočítané dotazy přes M09.OP.GetGroupDanger a OP EvaluateCohesion, nevlastní je žádný modul jako stav; dočasná skupina v rádiusu vzniká ve světě | reason=potřeba určit vlastníka dopočítaných hodnot, žádný modul je jako stav neukládá | authority=zadání sekce 3 a docs M09
- DEV.53 | where=M10.S5 PAR.M10.mood_depressed_threshold až PAR.M10.mood_happy_threshold a RULE.M10.HappinessScale | from=docs M10 mají otevřené 0 až 100 (ZivaBytost Stesti) proti minus 100 až 100 (Mood), kód používá minus 100 až 100 | to=jednotná škála štěstí je minus 100 až 100, škála 0 až 100 se ruší | reason=C33, dvě škály pro tutéž hodnotu | authority=zadání příloha A C33
- DEV.54 | where=M10.S3 kadence a RULE.M10.MoodCadenceSplit | from=docs M10 mají náladu pomalu, kód má celý modul emoce_nalada 1 s | to=emoce 1 s, nálada pomalá úroveň 10 herních minut, dvě kadence v jednom modulu | reason=C33, nálada je střednědobý stav v hodinách, emoce je okamžitá reakce | authority=zadání příloha A C33
- DEV.55 | where=M10.S4 EV FearRaised a RULE.M10.FearToSafety | from=kód MiniMaxu nemá napojení strachu z M10 do Safety v M03 | to=M10 vysílá událost FearRaised, M03 ji přijímá a sama zvedá potřebu Bezpečí | reason=C20, strach z M10 má zvedat Safety v M03 podle t1319u a konceptu, ale přímý zápis mezi moduly je zakázaný | authority=zadání příloha A C20
- DEV.56 | where=M10.S2 KEY.emoce_nalada.mood_factors a S8 | from=slovo Safety má tři významy: potřeba M03, RelationKind.Safety whitelist M04 a faktor nálady safety M10 | to=v M10 se faktor jmenuje přesně mood factor safety a nikdy jen Safety; potřeba se jmenuje potřeba Bezpečí M03 a whitelist se jmenuje RelationKind.Safety M04 | reason=C30, záměna tří významů | authority=zadání příloha A C30
- DEV.57 | where=M10.S2 KEY.povaha_rysy.personality_acquired a M08 KEY.pamet.acquired_trait_deltas | from=kód MiniMaxu drží AcquiredTraitDelta v M08 i v M10 | to=jediným vlastníkem a měničem rysů je M10 (personality_acquired), M08 drží jen evidenci | reason=C03, jen M10 smí ukládat a měnit rysy | authority=zadání příloha A C03
- DEV.58 | where=M10.S6 RULE.M10.TraitsModifyOnly | from=koncept používá anglický pojem pro akci pro zvolený záměr v M06 | to=rysy modifikují vyhodnocení záměru podle slovníku sekce 4, anglický pojem pro akci se pro záměr nepoužívá | reason=sekce 4 zadání, záměr je volba činnosti v M06, akce je druhové provedení 4. úrovně | authority=zadání sekce 4
- DEV.59 | where=M10.S3 DEP.povaha_rysy.potreby, DEP.povaha_rysy.pamet, DEP.emoce_nalada.potreby a DEP.presvedceni.pamet | from=kód MiniMaxu deklaruje potreby a pamet jako volitelné závislosti ke čtení | to=závislosti jsou jen událostní (kind event), M10 stav M03 ani M08 nečte | reason=C01 a OPEN.05, čtení by uzavřelo cykly M03 proti M10 a M08, M09, M10 | authority=zadání příloha A C01 a sekce 5 OPEN.05
- DEV.61 | where=M11.S6 a M12.S4 | from=kod AttackResolution nese jen cislo zraneni, bez zavaznosti, typu a casti tela | to=M11 predava jen cislo zraneni, zavaznost, typ a cast tela urcuje M12 | reason=koncept a priloha A C22: AttackResolution nenese zavaznost, typ ani cast tela | authority=zadani priloha A C22
- DEV.62 | where=M11.S5 a M11.S6 | from=kod: zaklad iniciativy je pracovne bonus obratnosti po unave | to=zaklad zustava pracovni s PAR.M11.initiative_base a statusem pracovni | reason=docs M11 maji zaklad iniciativy jako otevrenou otazku, kod ho jen pracovne doplnil | authority=docs M11 a kod CombatRules.cs CreateSnapshot
- DEV.63 | where=M11.S4 | from=kod: M11 je samostatny resolver bez udalosti, nevola M06 ani nic jineho, chybi zdroj udalosti, situacni bonusy a preruseni | to=nove udalosti M11.EV.CombatStarted, M11.EV.CombatHit a M11.EV.CombatEnded; boj prerusi jakoukoli cinnost nebo stav | reason=rozhodnuti Jana v sekci 4 zadani: boj je udalost, ktera prerusi jakoukoli cinnost nebo stav | authority=zadani sekce 4 a priloha A C21
- DEV.64 | where=M11.S6 | from=docs M11: lov zatim dostizeni rovna se smrt, podrobny boj az pozdeji | to=ve v1 vede vypad do Boje s vlastnimi udalostmi; vysledky ve v1 jsou korist zabita, nebo korist utece ziva | reason=koncept chce Boj ve v1 a prvni scenar vlk lovi jelena pocita s bojem | authority=zadani sekce 4 a priloha A C21
- DEV.65 | where=M11.S2 a M11.S4 | from=kod: CombatState ma jen Idle, Engaged a Withdrawn, bez vitezstvi, prohry a smrti | to=vysledek souboje nese M11.EV.CombatEnded s polem outcome; smrt resi M12 udalosti M12.EV.Death | reason=kod nema vysledek souboje, koncept a scenar ho vyzaduji | authority=zadani sekce 8 a koncept
- DEV.66 | where=M11.S6 | from=kod: VulnerabilityProfile.Apply vraci 0, kdyz priznak Plus nesedi na obou stranach | to=pravidlo zustava pracovni s RULE.M11.VulnerabilityApply a statusem pracovni | reason=docs M11 parovani varianty Plus neurcuji, kod ho jen pracovne doplnil | authority=kod VulnerabilityProfile.cs Apply
- DEV.67 | where=M11.S6 | from=kod: presety Animal (B, G, H) a Humanoid (A az P bez F) jsou pracovni | to=presety zustavaji pracovni s RULE.M11.AnimalVulnerabilityPreset a RULE.M11.HumanoidVulnerabilityPreset | reason=docs M11 maji preset zvire jen jako bez A a humanoida jen jako doplnit vychozi profil | authority=docs M11 a kod VulnerabilityProfile.cs
- DEV.68 | where=M11.S7 | from=koncept z 11. 12.: mapovani workflow jako definice a procedura jako proveditelny krok | to=plati slovnik ze sekce 4 zadani: zamer je volba cinnosti v M06, workflow je detailni diagram cinnosti, procedura je obecna podcinnost, akce je druhove provedeni | reason=sekce 4 zadani je zavazna a prepise mapovani z konceptu z 11. 12. | authority=zadani sekce 4
- DEV.69 | where=M11.S6 | from=kod: u utocneho cisla se od slozeneho bonusu odecte vetsi z postihu sily a obratnosti z unavy | to=pravidlo zustava pracovni v RULE.M11.AttackNumber | reason=docs M11 postih z unavy u slozeneho bonusu neresi, kod ho jen pracovne doplnil | authority=kod CombatRules.cs CreateSnapshot
- DEV.70 | where=M11.S4 a M11.S8 | from=M03 docs: odkaz na operaci AddFatigue od M11 a M12; M11 operaci v kodu nevola a M12 neexistuje | to=M11 vola M03.OP.AddFatigue pres M11.OP.ReportCombatFatigue; M12 zadnou operaci AddFatigue nema | reason=unavu vlastni jen potreby a jen ten ji meni; M11 a M12 ji jen vyvolaji | authority=zadani priloha A C24 a Organismus.md t1319u
- DEV.71 | where=M11.S3 | from=priloha A C25: Id zdravi a inventar jsou volitelne zavislosti M05 a M11, moduly nemaji pole ani rozhrani | to=M11 si ponechava volitelnou zavislost jen na zdravi; inventar M11 v kodu nedeklaruje a nedeklaruje ho ani ted; rozhrani M12 a M17 teprve definuji M12 a M17 | reason=zdroj udalosti a rozhrani pro zdravi a inventar zatim neexistuji, M11 je nesmi predstirat | authority=zadani priloha A C25 a kod CombatModule.cs
- DEV.72 | where=M12.S2 a M12.S6 | from=docs M12: Hygiena je uvedena jako parametr a M03 a M12 ji stale maji jako potrebu | to=hygiena neni samostatna potreba ani klic M12; je podpotrebou Pece o telo (spina) | reason=rozhodnuti Jana v sekci 4 zadani a koncept: hygiena je zrusena jako samostatna potreba | authority=zadani sekce 4 a priloha A C18
- DEV.73 | where=M12.S3 a M12.S4 | from=M03 docs: M03 odkazuje na udalost Collapsed pro M12 a na operaci AddFatigue od M11 a M12 | to=udalost Collapsed vyrabi potreby (M03.EV.Collapsed) a M12 ji jen prijima; operaci AddFatigue nema ani M11 ani M12, unavu meni jen potreby | reason=M12 v kodu neexistuje a M11 operaci AddFatigue nevola; vlastnictvi unavy patri jen potreby | authority=zadani priloha A C24 a Organismus.md t1319u
- DEV.74 | where=M12.S1 | from=docs M12: otevrena otazka, zda je zdravi samostatne, nebo uvnitr uroven_vitalita | to=M12 zustava jeden modul se dvema Id (uroven_vitalita a zdravi); uroven_vitalita vlastni uroven a zivoty, zdravi vlastni zraneni, bolest, nemoci a hojeni; podrobne zdravi je jen u slozitejsich tvoru | reason=docs M12 t1288u: dva moduly, zdravi jen u slozitejsich tvoru | authority=docs M12
- DEV.75 | where=M12.S2 | from=docs M12: LifeStage obsahuje Dead jako fazi | to=Dead zustava jen fazi zaznamu; mrtvolu a stav tela po smrti vlastni M14 korist, smrt vyhlasuje M12.EV.Death | reason=mrtvola patri M14 podle rozhodnuti t1320u, M12 nesmi vlastnit stav tela po smrti | authority=docs M14 a Organismus.md t1320u
- DEV.76 | where=M13.S1 a M13.S6 | from=docs M13: Potreba reprodukce je Need v M03 | to=rozmnozovani neni potreba; M13 je jen cinnost bez hnaci hodnoty; zadny klic potreby tu neni | reason=koncept rika, ze rozmnozovani neni potreba a patri do M13, a koncept otazka 3 to nechava otevrene jako OPEN.K03 | authority=koncept a zadani sekce 4
- DEV.77 | where=M13.S2 a M13.S6 | from=docs M13: genetika je prazdny slot a vzorec dedicnosti je odlozeny | to=M13 nedefinuje zadny vzorec dedicnosti ani genetickou korekci; parametr mutation_rate je jen slot bez hodnoty | reason=vzorec dedicnosti je odlozeny podle docs M13 a koncept otazka 16 je otevrena jako OPEN.K16 | authority=docs M13 a koncept
- DEV.78 | where=M14.S4 a M14.S6 | from=docs M06: mrtvola a korist zatim nejsou; docs M14: vznik mrtvoly ani vazba na krmeni neexistuji | to=nova operace M14.OP.CreateCarcass a udalost M14.EV.CarcassCreated; po uloveni nasleduje krmeni, hlad klesa krmenim, mrtvola pretrvava jako zdroj | reason=rozhodnuti Jana: po uloveni nasleduje krmeni a mrtvola pretrvava jako zdroj, ktery muze prevzit jiny vlk | authority=zadani sekce 4 a priloha A C27
- DEV.79 | where=M14.S1 a M14.S5 | from=docs M14: text o vytiznosti, kvalite sarze a postupech ziskani zustava v M14 | to=vytiznost, kvalita sarze a postupy ziskani patri do oblasti Resources; M14 si necha jen stav tela po smrti a potencial casti druhu | reason=rozhodnuti Jana t1320u: katalog materialu, postupy ziskavani, vytiznost a zachovani hmoty patri do Resources | authority=docs M14 a Organismus.md t1320u
- DEV.80 | where=M15.S1 a M15.S2 | from=docs M15: otevrena otazka, kam patri inventar (modul, nebo mimo organismus) | to=inventar patri M17 inventar, ne M15; M15 vlastni jen povolani, dovednosti a znalosti | reason=inventar je samostatny modul M17 podle Organismus.md; M15 nesmi vlastnit vybaveni | authority=Organismus.md a zadani priloha A C25
- DEV.81 | where=M16.S3 | from=docs M16 zavislosti M1, M2, M11 bez rozliseni | to=identita req, atributy req, boj opt event | reason=pravidlo povinne identity a udalostni povaha boje | authority=R-2026-12-06-02
- DEV.82 | where=M16.S6 | from=koncept tvrdi prostredky v prechody.yaml u 28 uzlu | to=pro M16 se zadny prostredek neprebira, znalost kouzla a mana se definuji nove | reason=C07, v prechody.yaml neni zadny uzel magie | authority=sekce 3 zadani;C07
- DEV.90 | where=M16.S4 | from=docs M16 tabulka many vazana na povolani v definici druhu | to=vazba ctena pres M15 opt v GetManaMax | reason=povolani patri M15, definice druhu na nej nema primo zaviset | authority=Organismus.md vlastnictvi hodnot
- DEV.94 | where=M16.S5 | from=docs M16 mana u zivocichu default 0 | to=default 0 veden jako navrh se status navrh | reason=neni to rozhodnuti Jana, jen navrh v docs | authority=sekce 3 zadani uroven 7
- DEV.99 | where=M16.S7 | from=koncept z 11. 12. mapuje Workflow jako definici a Proceduru jako krok | to=slovnik ze sekce 4 zadani, workflow je diagram cinnosti | reason=sekce 4 je zavazna a prepisuje mapovani | authority=sekce 4 zadani
- DEV.83 | where=M17.S4 | from=docs M17 nosnost ze Sily jako nabidka bez operace | to=nosnost je operace M17.OP.GetCarryingCapacity, ktera cte Silu z M02 | reason=R-2026-12-06-05 bod 6, nosnost neni v M02 | authority=R-2026-12-06-05
- DEV.88 | where=M17.S8 | from=docs M15 inventar zustava ve Vybaveni a Postava | to=sloty a odkazy vlastni M17, Vybaveni a Postava jsou vnejsi systemy mimo organismus | reason=odsouhlaseno t1294u, samostatny modul M17 | authority=R-2026-12-05-18
- DEV.92 | where=M17.S3 | from=soupis hrany M05>M17 a M11>M17 jako volitelne zavislosti M05 a M11 | to=M17 na M05 a M11 nezavisi, M05 a M11 volitelne ctou M17 | reason=C25 rika, ze Id inventar je volitelna zavislost M05 a M11, smer je opacny | authority=C25
- DEV.97 | where=M17.S2 | from=docs M17 nespecifikuji sloty ani nosnost | to=sloty a hmotnostni nosnost jako dva oddelene limity | reason=bez obou limitu nelze napsat kontrakt AddItem | authority=new
- DEV.84 | where=M18.S1 | from=zadani ukolu, M18 je historie ve svete nebo rodu | to=docs, osobni historie jedince s rodokmenem | reason=docs maji vyssi autoritu nez text ukolu a jsou odsouhlasene t1295u | authority=docs M18;R-2026-12-05-18
- DEV.89 | where=M18.S2 | from=M01 puvodne drzela Generation | to=KEY.historie.generation, vlastnik historie | reason=presun t1300u | authority=R-2026-12-05-16
- DEV.93 | where=M18.S3 | from=docs M18 vazba na M15 povolani | to=opt cteni jen pro zaznam povolani do udalosti | reason=povolani neovlivnuje rozhodovani historie | authority=new
- DEV.98 | where=M18.S2 | from=docs M18 vazba na M12 pricina smrti | to=pricina smrti je zaznam historie zapisovany udalosti, ne cteni stavu M12 | reason=zdravi vlastni M12, historie jen zapisuje | authority=Organismus.md vlastnictvi hodnot
- DEV.85 | where=M19.S3 | from=docs M19 zavislosti M2, M3, M12 a vazba na M9 bez rozliseni | to=identita req, ostatni opt nebo event | reason=pravidlo povinne identity, M09 jen udalosti | authority=R-2026-12-06-02
- DEV.86 | where=M19.S1 | from=koncept z 11. 12. mapuje Workflow jako mechanismus propojeni modulu | to=slovnik ze sekce 4 zadani, stav beziciho workflow je v BehaviorState v M06 | reason=sekce 4 je zavazna | authority=sekce 4 zadani
- DEV.95 | where=M19.S2 | from=docs M19 TamenessDecay Instance nebo definice druhu | to=PAR.M19.tameness_decay_rate v definici a KEY.ochoceni.tameness_decay v instanci | reason=jedno pole nemuze byt na dvou mistech | authority=new
- DEV.87 | where=M20.S3 | from=docs M20 zavislost M19 zdomacneni | to=DEP.chov.ochoceni opt | reason=zdomacneni druhu neni totéz co ochoceni jedince, chovny druh je chovny z definice | authority=R-2026-12-05-18
- DEV.91 | where=M20.S2 | from=docs M20 WaterNeedNote litry az se sjednoti s Thirst | to=voda v chovu zustava poznamka, zizen necha M03 | reason=sjednoceni neni rozhodnuto | authority=new
- DEV.96 | where=M20.S2 | from=docs M20 BrezostDny a PocetMladat | to=v M20 se neduplikuji, jen odkaz na ReproductionRules v M13 | reason=jedna hodnota ma jednoho vlastnika | authority=Organismus.md vlastnictvi hodnot
- DEV.100 | where=M20.S6 | from=docs M20 rozmnozovani v zajeti jako soucast chovu | to=rozmnozovani ridi M13, M20 jen cte stav a eviduje podminky | reason=rozmnozovani patri M13 | authority=docs M13
- DEV.101 | where=M06 S7 a S11, ACTREF.Feed | from=hlad ve v1 klesa uz pri uloveni, zjednoduseni v1 | to=hlad klesa krmenim z mrtvoly, ne ulovenim, i ve v1, Feed je ve v1 | reason=sekce 8 krok 12 zadani a rozhodnuti Jana o krmeni po uloveni | authority=zadani sekce 4 a 8
- DEV.102 | where=DEP uses v M11 az M20 | from=uses odkazuje na vlastni OP nebo EV modulu, nebo na jmeno, ktere v cilovem modulu neexistuje | to=uses odkazuje na OP nebo EV ciloveho modulu, spatny smer je opraven nebo hrana presunuta | reason=odkazy do prazdna a spatny smer zavislosti | authority=zadani sekce 7, ukol 2
- DEV.103 | where=S4 modulu M01, M03, M04, M05, M07, M08, M09, M10 a M17 | from=operace a udalosti GetEntityId, GetFatigueStage, NeedUrgencyChanged, GetPerceivedEvents, GetPosition, IsAwake, DayPartChanged, GetRelevantMemories, GetGroupPresence, GetGroupContext, GetEmotionState a GetLoadModifier v cilovych modulech chybi | to=operace a udalosti dopsany jako chybejici definice, ne jako novy navrh | reason=DEP na ne odkazuje a bez nich by odkaz vedl do prazdna | authority=zadani ukol 2
- DEV.104 | where=DEP graf, CYC.02 az CYC.05 | from=hrany req a opt tvori cykly M03 proti M07, M05 proti M17 proti M06, M05 proti M17 proti M15 proti M06, M13 proti M20 a M03 proti M10 | to=hrany prevedeny na kind=event nebo presunuty na spravny smer | reason=ModuleGraph pocita do grafu i volitelne hrany a cyklus je chyba | authority=C01, OPEN.05 varianta A
- DEV.105 | where=S5 modulu M07, M08, M10 a M11 | from=9 ciselnych parametru z kodu MiniMaxu nema PAR s code | to=dopsano 9 PAR s code a status=pracovni | reason=kazda PRACOVNI HODNOTA musi mit PAR s code | authority=zadani sekce 6 S5
- DEV.106 | where=X8, prechody prehledu Escape a Rest | from=prechody.yaml ma Escape a vynuceny Rest s v1=false | to=v1=v1 pro prechody uteku a vynuceneho Restu a jejich navraty | reason=prvni scenar vyzaduje utek koristi a vynuceny Rest ve v1 | authority=sekce 4, DEV.32, C31
- DEV.107 | where=X8, TR.Hunt.76 az TR.Hunt.78 | from=stavy naslepo, cilene a uceni_side nemaji v prechody.yaml vystup | to=pridany prechody podle prechodu skupiny stopovani a podle pokracovani lovu | reason=kazdy stav krome end musi mit vystup | authority=zadani sekce 7.1 X8
- DEV.108 | where=X8, ST.Hunt.vyr_end a TR.Hunt.75 | from=stav vyr_end nema v prechody.yaml vystup, yaml rika lov pokracuje beze zmeny | to=vyr_end je end s navratem do M06, obnova je OPEN.07 | reason=kazdy stav krome end musi mit vystup, pokracovani beze zmeny neni prechod | authority=zadani sekce 7.1 X8
- DEV.109 | where=X8, TR.Prehled.35 | from=stav groom_osetreni nema v prehledu chovani vystup | to=pridan prechod do M06 po dokonceni osetreni | reason=doporucena varianta A z OPEN.08, kazdy stav krome end musi mit vystup | authority=OPEN.08
- DEV.110 | where=X8, TR.Hunt.52 | from=podminka e_ulov v prechody.yaml zminuje pokles hladu pri uloveni | to=podminka rika hlad klesa az krmenim | reason=rozhodnuti Jana o krmeni po uloveni | authority=zadani sekce 8 krok 12
- DEV.111 | where=M07, M08, M09 a M10, S9 | from=odkazy SCNREF bez casti SCN (WD01, WD02, WD05, WD07) | to=opraveno na SCNREF.SCN.WD.01, SCN.WD.03, SCN.WD.06 a SCN.WD.08 | reason=odkaz vedl na neexistujici ID | authority=zadani sekce 7
- DEV.112 | where=M13 hlavicka | from=stitky v1=later, ostatni moduly pouzivaji pozdeji | to=v1=pozdeji | reason=jednotny slovnik stitku v1 | authority=zadani sekce 6
- DEV.113 | where=M06 S3, DEP na psychiku | from=cil psychika neni id modulu M10 | to=DEP.rozhodovani.emoce_nalada | reason=id musi byt id z hlavicky modulu | authority=zadani sekce 6
- DEV.114 | where=X8, TR.Hunt.59 | from=podminka e_v1_ano v prechody.yaml uvadi zastupny polomer vlka 40 m | to=porovnani jen s dosahem zraku, zastupny polomer se nepouziva | reason=souhrn porovnava bezpecnou vzdalenost se zrakem | authority=C38, DEV.37
- DEV.115 | where=M08 a M09, stitky v1 | from=M06 odkazuje na M08.OP.GetRelevantMemories a M09.OP.GetGroupContext, M08 a M09 maji v1=pozdeji | to=stitky zustavaji pozdeji, v1 cesta M06 na techto operacich nezavisi, hrany jsou volitelne a ve v1 chybi | reason=M06 S3 pracuje s mensim kontextem, kdyz volitelna zavislost chybi | authority=zadani ukol 3, M06 S3
- DEV.116 | where=X11, OPEN.03, OPEN.04 a OPEN.K01 az OPEN.K16 | from=moduly maji jen OPENREF, plne zaznamy chybi | to=plne zaznamy dopsany v CROSS X11 | reason=kazdy OPEN musi mit varianty, doporuceni a jan_decision=none | authority=zadani sekce 5
- DEV.117 | where=X5, ACT.Search a ACT.Pursue | from=M06 vede Search a Pursue jako podcinnosti WF.Hunt | to=CROSS je vede jako samostatne ACT s need=none a duvodem | reason=ACTREF v M06 a M04 na ne odkazuji jako na cinnosti | authority=zadani ukol X5
- DEV.118 | where=X8, WF.CastSpell, WF.Work, WF.Carry, WF.Give, WF.Store, WF.Trade, WF.Tame, WF.Tend a WF.CollectProduct | from=M06 tyto workflow neuvadi | to=CROSS je definuje ze S7 ostatnich modulu | reason=kazda ACT potrebuje workflow | authority=zadani sekce 7.1 X5 a X8
- DEV.119 | where=M03 S2 a S3, DEP.potreby.rozvrh | from=M03 cetl noc pres DEP z rozvrhu | to=noc prichazi udalosti M07.EV.DayPartChanged | reason=lamani cyklu M03 proti M07, is_night je zrcadlo | authority=C01, OPEN.05 varianta A
- DEV.120 | where=X2, KEYFIX.01 | from=kolize klice last_update_tick ve dvou modulech | to=M04 pouziva last_update_tick_vnimani | reason=jedina nalezena kolize klicu, ostatni klice jsou jedinecne | authority=C02

- DEV.121 | where=M12.S2, KEY.identita.age_days | from=Muse: age_days vlastnil M01 i M12 | to=jediny vlastnik M01, M12 cte pres M01.OP.GetAgeDays | reason=DOD.02 jeden vlastnik klice | authority=zadani sekce 9 bod 2
- DEV.122 | where=X9 SCN.WD.01 az SCN.WD.14 | from=Muse: casy kroku nebyly monotonni (90 s, 70 s, 80 s) | to=kroky preusporadany, cas at striktne roste, odkazy SCN.WD v modulech premapovany | reason=scenar musi jit krok po kroku | authority=zadani sekce 8
- DEV.123 | where=RULE.M06.CandidateAssembly | from=Muse: kandidaty sestavuje svet | to=navrh: kandidaty sestavuje M06, WorldQuery jen cte stav prostredi | reason=vlastnik volby a zaznamu rozhodnuti ma byt M06 | authority=navrh, OPEN.64
- DEV.124 | where=X5 ACT, TERM.Trigger | from=Muse: need=none bez jednotneho pravidla | to=pole trigger a trigger_src u kazde ACT | reason=jednoznacny vznik kandidatu bez potreby | authority=navrh, OPEN.66
- DEV.125 | where=S10 modulu, X7 | from=Muse: OPEN a DEV zapsany v modulech i v CROSS, RULE.M06.DecisionTrace dvakrat | to=plny zaznam jen v CROSS (OPEN, DEV) nebo jen v M06 (RULE), jinde OPENREF, DEVREF, RULEREF | reason=kazde ID je definovane prave jednou | authority=zadani sekce 7
- DEV.126 | where=X10 RES | from=Muse: status resolved i u pracovnich navrhu | to=resolved jen s basis=jan nebo fakt, jinak proposed s jan_decision=none | reason=navrh se nesmi tvarit jako rozhodnuti Jana | authority=zadani sekce 10
- DEV.127 | where=S5 a S6 modulu M02, M03, M04, M05, M07, M08, M10, M11 | from=MiniMax M4: ceske nazvy PAR a RULE | to=prevzato s anglickym kodovym ID, src oznacen MiniMax M4, cesty code overeny v ea02b90 | reason=sjednoceni stylu ID (navrh OPEN.68) | authority=navrh, OPEN.68

## X13 Sebekontrola

(a) Kritéria hotovosti DOD.01 až DOD.14. Stav DOD.01 až DOD.10 je skutečný výstup skriptu porovnani-check.py check nad touto složkou s --code-dir minimax-ea02b90, spuštěno 2026-12-11 (návratový kód 0, 0 chyb formátu). Skript byl před během opraven ve dvou bodech parseru: literál none v polích tr, ops, reads, writes, events se nebere jako odkaz a řádky *REF se nepočítají jako duplicitní definice.

- DOD.01 | status=pass | evidence=skript: všechny nadpisy M01 až M20 S1 až S11 a X1 až X13
- DOD.02 | status=pass | evidence=skript: 177 klíčů, každý právě jeden vlastník; opraveno KEYFIX.02 (age_days jen M01)
- DOD.03 | status=pass | evidence=skript: graf req a opt acyklický (82 hran). S událostmi (--events) skript vypíše silně souvislé skupiny spojené jen událostmi: emoce_nalada, pamet, potreby, povaha_rysy, rozvrh, socialni_vazby; boj a zdravi; dovednosti, inventar, pohyb, rozhodovani; chov a rozmnozovani. To je podle návrhu OPEN.05 a OPEN.65 záměr (událost není čtení stavu), ne chyba
- DOD.04 | status=pass | evidence=skript: bez visících odkazů v DEP, TR, ST a SCN
- DOD.05 | status=pass | evidence=skript: 229 PAR, všechny s unit, default a status; 72 výskytů PRACOVNÍ HODNOTA v kódu, PAR s polem code 202 (z toho 105 s cestou do souboru)
- DOD.06 | status=pass | evidence=skript: 31 ACT se všemi poli; každá ACT má trigger (13 need, 9 command, 4 threshold, 2 event, 2 parent, 1 fallback)
- DOD.07 | status=pass | evidence=skript: 180 stavů bez slepých uliček, každý end vrací M06
- DOD.08 | status=pass | evidence=skript: 62 EV se všemi poli, pravidla INT v X6
- DOD.09 | status=pass | evidence=skript: čisté; řádky s citací názvů z kódu odkazují na TERM.Action
- DOD.10 | status=pass | evidence=skript: 14 kroků, všechna ID existují; časy kroků striktně rostou (ověřeno zvlášť)
- DOD.11 | status=na | evidence=ruční kontrola: OPEN, RES a nová pravidla mají štítky; 169 záznamů má status=rozhodnuto a nebyly všechny ověřeny jednotlivě proti zdroji
- DOD.12 | status=pass | evidence=85 OPEN (OPEN.01 až OPEN.69 a OPEN.K01 až OPEN.K16, čísla nejsou souvislá), všechny mají aspoň dvě varianty, doporučení, status=navrh a jan_decision=none (skript a vlastní kontrola)
- DOD.13 | status=na | evidence=ruční zkouška jen namátkou (M06.OP.SelectIntent, M03.OP.Eat, M11.OP.ResolveRound); úplná zkouška všech OP neproběhla
- DOD.14 | status=pass | evidence=výřez v1 je seznam ID: souhrn V1.Mxx a 440 štítků po položkách V1.Mxx.nn (návrh OPEN.67), bez nových pravidel

(b) Tabulka všech OPEN (id, téma, doporučení). Plné záznamy jsou v X11. Všechna doporučení jsou návrhy, jan_decision=none.

| id | téma | doporučení |
| --- | --- | --- |
| OPEN.01 | socialni osa ve v1, samotarsky vlk nebo zuzena osa | varianta A, samotarsky vlk, protoze prvni scenar je bez socialniho kontextu a zuzena osa nema definovane modif |
| OPEN.02 | prah vrstvy L2 vynuceneho Restu, Collapsed nebo FullyExhausted | dvě doporučení: Muse varianta B, FullyExhausted (diagramy lovu); AI3 varianta A, Collapsed (souhrn M06); rozhodne Jan |
| OPEN.03 | vyznam slova Action (viz TERM.Action), premenovani v kodu, v rozhrani a v docs | varianta A, jednotne prejmenovani odstrani dvojznacnost vsude, kde se pojem pouziva |
| OPEN.04 | umisteni specifikace v repu, slozka, rozdeleni po modulech, vztah k existujicim M0x.md, vetev | varianta A, jeden adresar drzi celou specifikaci pohromade a existujici docs zustanou nedotcene |
| OPEN.05 | lámání cyklů závislostí M08, M09, M10 a M03 proti M10 (M03 volitelně čte emoce kvůli strachu, M10 volitelně čte potřeby) | varianta A, události místo čtení, protože zachová kontext pro všechny čtenáře a nevytváří cyklus ani při přidá |
| OPEN.06 | konec Hledani koristi | varianta A, casovy limit hledani, protoze je jednoducha a meritelna ve scenari; hodnota limitu zustava otevren |
| OPEN.07 | pravidla obnoveni cinnosti po boji | od přerušeného kroku, když krok nemá vedlejší účinek a svět se nezměnil, jinak od začátku činnosti, zrušit jen |
| OPEN.08 | mrtve konce Fight a Osetreni v prehledu chovani | varianta A, kazdy stav krome end ma vystup a kazdy end se vraci do M06, jak vyzaduje X8 |
| OPEN.09 | jelen ve v1, jen vnimani a utek, nebo i vlastni hlad, zizen a unava | varianta B, protoze scenar v sekci 8 bod 1 a 14 vyzaduje, aby se jelen pasal, a bez potreb nema Eat ani Rest d |
| OPEN.10 | anatomie pro uroven 4, sest otazek z anatomie_pro_cinnosti.md cast 6 Sporne body pro Jana | varianta B, mene michani sklizne a chovani, a zuby i pachove zlazy se rozhodnou zvlast podle otazek 3 a 5 (zub |
| OPEN.11 | sila cinnosti bez potreby | varianta B, protoze instinkt a drive jsou presne ten duvod, proc cinnost bez potreby vznikne, a hodnota 1,0 je |
| OPEN.12 | dosah vypadku a dostizeni koristi | varianta B, protoze vypad je utok z plizeni a dostizeni je konec stihani a muze mit jinou vzdalenost |
| OPEN.13 | prahove hodnoty nebezpecnosti lovce, tri pasma | varianta A, protoze tri pasma z diagramu potrebuji dva prahy a cislo se da kalibrovat |
| OPEN.14 | odlozeny zamer po preruseni vrstvou L1 Escape | varianta B, protoze po uteku je situace nova a navrat ke staremu zameru muze byt nebezpecny |
| OPEN.15 | zpusob zapocteni ceny do skore uzitku | varianta A, odecet, protoze cena ma stejne jednotky jako uzitek po prevodu a je pruhledna pri ladeni |
| OPEN.16 | rozsah a limit vysledku dotazu WorldQuery pri sestavovani kandidatu v M06 | varianta C, protoze omezuje pocet hodnoceni a odpovida toku od potreby k dotazu |
| OPEN.17 | kadence rozhodovani a spoustace prepoctu | varianta B, protoze L1 musi reagovat hned a bezny vyber staci po sekunde |
| OPEN.18 | uroven aktivity A a sazby unavy pro jednotlive cinnosti | varianta C, protoze hon a pastva maji jinou narocnost a definice druhu je spravne misto |
| OPEN.19 | doba trvani mrtvoly a prevzeti krmeni jinym vlkem | varianta A, pevna doba, protoze je jednoducha a da se kalibrovat; hodnota doby zustava otevrena |
| OPEN.20 | Idle jako cinnost, nebo jen absence zameru | varianta A, protoze pak ma kazdy stav jedince cinnost a trace muze zapsat i nicnedelani |
| OPEN.21 | sezónní posun aktivity a citlivost na měsíční světlo | varianta A, sezóna patří do rozvrhu jako data oken, ne do užitku |
| OPEN.22 | ochota zkusit neznámé jídlo, místo nebo osobu (Neophobia a Neophilia) | varianta A, ochota zkoušet neznámé je rys jedince, ne preference |
| OPEN.23 | naučené odmítnutí po otravě (AversionLearning) a rozlišení naučené preference, návyku a naučené reakce | varianta A, naučená preference patří do M07, paměť je jen zdroj události |
| OPEN.24 | zda naučená reakce LearnedResponse je ve v1 | varianta B, první scénář vlk loví jelena naučené reakce nepotřebuje |
| OPEN.25 | potvrzení kapacit a sazeb zapomínání (krátkodobá 8, dlouhodobá 24, úbytky 20.0 a 2.0 za hodinu) | varianta A, čísla jsou pracovní a ladění přijde po prvním scénáři podle rozhodnutí Jana |
| OPEN.26 | zda Friendship a Love jsou skóre, typ vazby, nebo obojí | varianta A, tři skóre jsou rozhodnutá a Friendship s Love se vejdou do typů vazby |
| OPEN.27 | ktere osy hierarchie platí u samotáře | varianta A, hierarchie je vázaná na skupinu podle docs M09 |
| OPEN.28 | ktere lidské osobnostní popisy v M10 mají být samostatné numerické rysy a které pouze interpretace kombinace skóre | varianta B, dvanáct základních rysů stačí a lidské popisy jsou interpretace, aby katalog nerostl bez prokázání |
| OPEN.29 | zda zvěř vždy zapojuje presvedceni | varianta B, přesvědčení je lidská osa a u zvěře nemá herní význam |
| OPEN.30 | pole MentalHealthState, práh stresu a typ zhroucení (StressThreshold a BreakdownType) | varianta A, duševní zdraví je dlouhodobá vrstva a pravidla zhroucení potřebují měření po prvním scénáři |
| OPEN.31 | hodnoty situacnich bonusu a postihu v boji (prekvapeni spici nebo zaneprazdnene obeti, vyhoda prostredi) | pevná tabulka bonusů podle situace, protože je čitelná a laditelná po prvním scénáři |
| OPEN.32 | hranice uteku v boji (kdy bojovnik utece z moralky nebo ze zraneni) | práh podle strachu z M10 s pevnou zálohou z životů, protože spojuje psychiku a zdraví |
| OPEN.33 | stupnice zavaznosti zraneni (vaznost_zraneni) | čtyři stupně, protože přímo říkají prioritu léčení podle rozhodnutí Jana |
| OPEN.34 | hodnota doby lecby (doba_lecby) podle zavaznosti a metody | pevná tabulka podle stupně a metody, protože léčení má jasnou cenu v čase |
| OPEN.35 | smrt ve stupni Collapsed a krvaceni v plnem modelu | smrt do 1 až 6 hodin bez pomoci s deterministickým hodem ze seedu, protože to říkají docs M03 |
| OPEN.36 | kdo smi byt partner a kdy je sezona rije | partner jen stejný druh, opačné pohlaví a mimo příbuzenstvo, protože to je nejjednodušší pravidlo bez nového s |
| OPEN.37 | rodicovska pece: potreba, stav, nebo cinnost | péče je stav v M13 s činností krmení mláďat, protože nepotřebuje novou potřebu |
| OPEN.38 | jak dlouho mrtvola vydrzi a jak rychle se kazi | pevná životnost v herních hodinách podle druhu s kažením podle teploty, protože spojuje čas a prostředí |
| OPEN.39 | obsah profilu koristi pro jednotlive druhy (ktere casti a materialy) | profil generovaný z anatomie a pravidel Resources, protože se nemusí ručně psát pro každý druh |
| OPEN.40 | katalog dovednosti a skala urovni | katalog jako otevřený seznam v datech, protože nové položky se přidávají v datech a druhy se liší |
| OPEN.41 | je magie modul, nebo konfigurace atributy nebo boj | varianta A, samostatny modul, protoze mana ma vlastni stav, regeneraci a cenu a patri jen nekterym druhum |
| OPEN.42 | tabulka many a mana u zivocichu | varianta C pro definici druhu a varianta A jako vychozi hodnota instance, tabulka many az s M15 |
| OPEN.43 | hranice mezi M17 a svetovym objektovym systemem | varianta A, protoze objekty spravuje svetovy objektovy a inventarovy system a M17 je organismus, ne svet |
| OPEN.44 | majetek, vlastnictvi a dluhy, jen inteligentni tvori | varianta B, vlastnictvi patri k jedinci, dluh je vztah k veriteli a patri ekonomice nebo M09 |
| OPEN.45 | kapacita a retence zaznamu historie | varianta B, neomezeny zaznam neroste udrzitelne a jen rodokmen je malo |
| OPEN.46 | kdo zapisuje odkaz z pameti na historii a co se stane pri zapomenuti | varianta A, historie zustava jediny zdroj pravdy a pamet jen odkazuje |
| OPEN.47 | krivka TamingProgress a prevod DD Ochocenost na TamingDifficulty | varianta B, klesajici vynos odpovida predstave narocneho ochoceni a zabranuje rychlemu dosazeni hranice |
| OPEN.48 | C26, rozhrani M09 pro zapis hrany zvenku neexistuje | varianta A, prime rozhrani M09 s operaci AddEdge je nejcistsi a drzi vlastnictvi v M09 |
| OPEN.49 | genetika a dedicnost v chovu odlozene, kdy a jak se rozhodne dedicny model | varianta A, dedicnost patri M13 a chov na ni jen ceka, jinak by vznikl druhy model |
| OPEN.50 | C25, co presne M05 a M11 z inventare ctou | varianta A, staci pro zakaz sprintu a pro boj, cele cteni je zbytecne |
| OPEN.51 | startovni katalog stitku OrganismTagCatalog | varianta A, pevny startovni katalog usnadni pravidla seznamu a presety |
| OPEN.52 | mapovani Resources Role na OrganismTags | varianta B, role v Resources jsou hrubsi nez herni skupiny |
| OPEN.53 | konecne hodnoty DangerLevel a LifeStage | varianta B, sjednoceni s Resources odstrani dvojí škálu |
| OPEN.54 | bonus pro stupne 33 az 40 | varianta B, zadrzet odmítnutí, tabulka je potvrzena jen do 32 |
| OPEN.55 | pravidlo dopoctu SizeClass | varianta A, sedi na vsech peti tvorech a je v kodu |
| OPEN.56 | povinnost modulu anatomie | varianta B, stav v kodu, entita bez tela je legitimni |
| OPEN.57 | rozdeleni sazby hladu a zizne na Base a Activity | varianta A do prvniho scenare, rozdeleni nema zadny zdroj |
| OPEN.58 | sazby potreb bez cisel, Safety, SocialContact a Pece o telo | varianta A, cisla chybi ve vsech zdrojich a automaticky rust by se musel hadat |
| OPEN.59 | vychozi whitelist lane je cely druh jelen_evropsky vcetne samce | varianta B, samec jelena neni pro lan bezpecny clen skupiny stejne jako samice |
| OPEN.60 | manevrovani letce a vodniho tvora | varianta A, zadny z prvnich tvoru nelita ani neplave a manevrovani nema zadny zdroj |
| OPEN.61 | retence a velikost zaznamu rozhodnuti | varianta B, kruhovy buffer drzi historii pro ladeni a neroste bez omezeni, hodnota N zustava otevrena |
| OPEN.62 | plati pauza 600 s i po lovu ze zabavy a z uceni | varianta A, korist se pouci i po lovu ze zabavy a pauza je stejna pro vsechny spoustace |
| OPEN.63 | kdo vlastni dotaz na bezpecne misto | varianta A, svet vlastni objekty a ukryt je objekt sveta |
| OPEN.64 | kdo sestavuje kandidaty cinnosti pro M06 (rozdil Muse a MiniMax M4) | varianta A, cista odpovednost: M06 vlastni volbu a zaznam rozhodnuti (puvod kandidata), svet jen odpovida na d |
| OPEN.65 | vazba M10 a M03 bez cyklu (rozdil Muse a MiniMax M4) | varianta A, graf req a opt zustava acyklicky a oba moduly maji kontext |
| OPEN.66 | jednotne pravidlo spoustecu pro cinnosti bez potreby | varianta A, je jednoznacna, kontrolovatelna skriptem a nezavadi nove potreby; sila kandidata zustava OPEN.11 |
| OPEN.67 | granularita stitku v1 | varianta A, vyrez v1 je pak primo seznam ID a kontrola je strojova |
| OPEN.68 | jazyk a tvar ID parametru a klicu | varianta A, nazvy sedi s kodem a s klici, ceske vysvetleni zustava v poli src a v textu |
| OPEN.69 | poradi a idempotence doruceni udalosti pri lamani cyklu udalostmi | varianta B, fasada s definovanym poradim; stabilni ID udalosti, deterministicke poradi, idempotentni zpracovani |
| OPEN.K01 | ma se Bezpeci clenit na podpotreby, nebo zustane jedna hodnota Safety | varianta A do prvniho scenare, jedna hodnota staci a deleni je budouci rozsireni |
| OPEN.K02 | dostane Mysl sloty, hra, uceni a zvedavost jako potreby | varianta B do prvniho scenare, spoustece staci a sloty by potrebovaly sazby bez zdroje |
| OPEN.K03 | rozmnozovani jako pud, ma vzniknout hodnota | varianta B do prvniho scenare, rozmnozovani je cinnost a hodnota by potrebovala sazbu bez zdroje |
| OPEN.K04 | vzduch a vylucovani, vedome vynechat | varianta A, na sousi je nepotrebujeme a rozsah je mimo prvni scenar |
| OPEN.K05 | pohyb jako potreba, nebo jen prostredek | varianta A do prvniho scenare, pohyb je prostredek a potreba by potrebovala sazbu bez zdroje |
| OPEN.K06 | ohodnoceni investice, jak rozhodovani oceni vyrobni akci s vynosem pozdeji | varianta B, odpovida rozhodnuti Jana, budouci hodnota je az pozdejsi planovaci vrstva |
| OPEN.K07 | verze cinnosti, nahrada, nebo alternativa | varianta B, zaloha zachova stare chovani a umozni srovnani |
| OPEN.K08 | prostredky, jen koncepcni klasifikace, nebo typovane kontrakty | varianta B, typovane kontrakty umozni kontrolu pripustnosti a dostupnosti |
| OPEN.K09 | kde je ulozen a vykonavan stav beziciho workflow | varianta A pro v1, pro pozdejsi retezce zustava otazka otevrena |
| OPEN.K10 | minimalni rozdil mezi zamerem, workflow, procedurou a akci v implementaci | varianta C, zamer a workflow potrebuji stav a rizeni, procedura a akce jsou data v katalogu |
| OPEN.K11 | socialni osa ve v1, samotarsky vlk, nebo zuzena osa | varianta A, prvni scenar je bez socialniho kontextu a zuzena osa nema definovane modifikatory |
| OPEN.K12 | jak se M09 zapojuje do M06 | varianta A, volitelna zavislost drzi kontext a ve v1 chybi |
| OPEN.K13 | ktere lidske osobnostni popisy v M10 maji byt samostatne numericke rysy a ktere pouze interpretace kombinace skore | varianta B, dvanact zakladnich rysu staci a katalog neroste bez prokazani |
| OPEN.K14 | jak rozlisit naucenou preferenci, navyk a naucenou reakci v M07 a M08 | varianta A, kazdy pojem ma sveho vlastnika a rozhrani |
| OPEN.K15 | presety, kde ziji, semantika, osy, verzovani | varianta A, data vedle druhu a doplnovani jsou udrzitelne a verzovani chrani existujici instance |
| OPEN.K16 | kdy a jak bude rozhodnuta geneticka korekce, ktera je nyni odlozena | varianta C, kalibrace po prvnim scenare da cisla z mereni, ne z odhadu |

(c) Seznam odchylek: plné záznamy DEV.01 až DEV.127 jsou v X12 (DEV.01 až DEV.100 z modulů, DEV.101 až DEV.120 sjednocení v Muse, DEV.121 až DEV.127 sloučení 2026-12-11).

(d) Položky, které nebyly ověřeny, a proč:

- Hodnoty se status=rozhodnuto (169 záznamů) nebyly jednotlivě porovnány se zdrojem; převzaty z výstupů Muse a MiniMax M4.
- Převzatá pravidla z MiniMax M4 (16 RULE) byla ověřena proti kódu jen namátkou (VisionCone, DiceSeed, AwakeWindows, MoodLabel, MemoryKindCatalog).
- Štítky v1 po položkách vycházejí z polí v1 jednotlivých záznamů; se štítky MiniMax M4 se kvůli jiným ID neporovnávaly položku po položce.
- Kód M09 a M12 až M20 neexistuje: kontrakty těchto modulů jsou nové a neověřené proti kódu, jen proti docs a konceptu.
- Přesné hodnoty otevřených parametrů (limit hledání OPEN.06, doba mrtvoly OPEN.19, doba léčby OPEN.34, práh L2 OPEN.02) zůstávají otevřené.
- Výkonnostní odhady konceptu nejsou měření a nejsou použity jako čísla.
- Drawio diagramy nad rámec prechody.yaml nebyly ve vstupech.
