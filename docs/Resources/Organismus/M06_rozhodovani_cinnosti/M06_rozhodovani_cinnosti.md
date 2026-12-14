## M06 Rozhodování a činnosti | ids=rozhodovani,cinnosti | v1=partial

Poznámka ke zdrojům: výroky z kódu MiniMax (commit ea02b90) jsou v S6 uvedeny nejdřív jako výroky s src=kod, se zdrojem (soubor a metoda) a porovnáním s konceptem (match nebo conflict). Teprve potom následuje upravená verze (src=koncept nebo src=new) a rozdíl je zapsán jako DEV. Závazné je pořadí autority ze zadání, sekce 3, a potvrzená rozhodnutí Jana ze sekce 4. Slovník je závazný ze sekce 4: záměr je volba činnosti v M06 (2. úroveň), workflow je detailní diagram činnosti s tabulkou přechodů, procedura je obecná podčinnost (3. úroveň), akce je druhové provedení podle anatomie (4. úroveň). Tento slovník přepisuje mapování workflow z konceptu z 11. 12. 2026, kde Procedura znamenala vykonatelný krok; rozpor je zapsán jako DEV.36. V celém souboru se nepoužívá pomlčka em-dash ani en-dash; rozsah se píše slovem až.

### M06.S1 Účel

Modul M06 vybírá, co jedinec dělá, a vybranou činnost provádí. Skládá se ze dvou částí se společným id modulu: rozhodovani vybírá záměr z potřeb, vnímání, preferencí a rozvrhu a kandidáty sestavuje samo (OPEN.64, rozhodnuto Janem 2026-12-11), a cinnosti záměr provádí krok za krokem, včetně pohybu k cíli, účinků na potřeby, útěku do bezpečné vzdálenosti a vyhodnocení honu. Modul vlastní stav běžícího záměru a běžícího workflow (BehaviorState), záznam rozhodnutí (trace) a pauzu po neúspěšném honu. Modul nevlastní potřeby (M03), vnímání (M04), pohyb (M05), preference a rozvrh (M07), paměť (M08), sociální vazby (M09), psychiku (M10), bojové vyhodnocení (M11), zdraví (M12), mrtvolu a kořist (M14) ani svět a jeho objekty (svet). Modul nezavádí modul motivace, univerzální správce zdrojů ani samostatný vykonávací engine.

### M06.S2 Vlastněné stavové klíče

Každý klíč má právě jednoho vlastníka. Klíče z kódu jsou zachovány beze změny názvu; nové klíče mají src=new. Klíč last_update_tick modul M06 nevlastní (vlastní ho potreby a vnimani, viz C02, řeší CROSS v X2); M06 čas sleduje klíčem last_decision_tick a action_started_tick. BehaviorState je stavová hodnota tvořená klíči current_action, current_target, score_at_selection, action_started_tick, planned_ticks, action_interruptible a workflow_step; samostatný klíč behavior_state se nezavádí, protože by duplikoval tyto klíče.

- KEY.rozhodovani.current_action | owner=rozhodovani | type=string | unit=id cinnosti z katalogu, prazdne kdyz zadny zamer | v1=v1 | src=kod
- KEY.rozhodovani.current_target | owner=rozhodovani | type=target | unit=typ;id;x;z v m, posledni znama poloha u entity | v1=v1 | src=kod
- KEY.rozhodovani.score_at_selection | owner=rozhodovani | type=float | unit=skore 0 az 1, ulozeno pri zvoleni | v1=v1 | src=kod
- KEY.rozhodovani.action_started_tick | owner=rozhodovani | type=long | unit=tik zvoleni zameru | v1=v1 | src=kod
- KEY.rozhodovani.planned_ticks | owner=rozhodovani | type=int | unit=tik, 0 je bez planovaneho konce | v1=v1 | src=kod
- KEY.rozhodovani.action_interruptible | owner=rozhodovani | type=bool | unit=ano nebo ne, zda lze zamer prerusit | v1=v1 | src=kod
- KEY.rozhodovani.deferred_action | owner=rozhodovani | type=string | unit=id cinnosti odlozeneho hlavniho zameru, prazdne kdyz zadny | v1=v1 | src=kod
- KEY.rozhodovani.deferred_target | owner=rozhodovani | type=target | unit=typ;id;x;z v m, cil odlozeneho zameru | v1=v1 | src=kod
- KEY.rozhodovani.deferred_score | owner=rozhodovani | type=float | unit=skore 0 az 1 odlozeneho zameru | v1=v1 | src=kod
- KEY.rozhodovani.last_decision_tick | owner=rozhodovani | type=long | unit=tik posledniho rozhodnuti | v1=v1 | src=kod
- KEY.rozhodovani.decision_trace | owner=rozhodovani | type=record | unit=zaznam rozhodnuti, posledni rozhodnuti a jeho duvody | v1=v1 | src=new
- KEY.rozhodovani.workflow_step | owner=rozhodovani | type=string | unit=id aktualniho kroku tabulky prechodu beziciho workflow | v1=v1 | src=new
- KEY.rozhodovani.current_workflow | owner=rozhodovani | type=string | unit=id beziciho workflow, napr WF.Hunt, prazdne kdyz zadne | v1=v1 | src=new
- KEY.cinnosti.action_outcome | owner=cinnosti | type=enum | unit=None, InProgress, Completed, Interrupted, Failed, Caught | v1=v1 | src=kod
- KEY.cinnosti.action_arrived | owner=cinnosti | type=bool | unit=ano nebo ne, zda jedinec dorazil k cili | v1=v1 | src=kod
- KEY.cinnosti.action_elapsed_ticks | owner=cinnosti | type=long | unit=tik, kolik tiku cinnost bezi | v1=v1 | src=kod
- KEY.cinnosti.hunt_pause_until_tick | owner=cinnosti | type=long | unit=tik, do kdy plati pauza po neuspechu honu | v1=v1 | src=kod
- KEY.cinnosti.chase_started_tick | owner=cinnosti | type=long | unit=tik zacatku honicky, minus 1 kdyz honicka nebezi | v1=v1 | src=kod

### M06.S3 Závislosti

Povinné závislosti: potreby pro rozhodovani, rozhodovani pro cinnosti. Volitelné závislosti: vnimani, pohyb, vyziva (M03, čtení potravních kandidátů přes M07), preference, rozvrh, pamet, psychika, socialni_vazby. Událostní závislosti: boj (M11, událost boje přeruší jakoukoli činnost), zdravi (M12, událost zranění), korist (M14, vznik mrtvoly). Chybí-li volitelná závislost, modul pracuje s menším kontextem: bez vnimani nevidí hrozby, bez pohybu se vzdálenost k cíli nepočítá (faktor 1, pracovní hodnota), bez preferencí a rozvrhu se váhy neuplatní. Kód MiniMax uvádí u rozhodovani jako volitelné i pamet a emoce_nalada; jejich rozhraní pro M06 definují M08.OP.GetRelevantMemories a M10.OP.GetEmotionState v S4 cílových modulů, doplněné při sjednocení v CROSS (X3).

- DEP.rozhodovani.potreby | kind=req | via=read | uses=M03.OP.GetUrgency
- DEP.rozhodovani.vnimani | kind=opt | via=read | uses=M04.OP.GetPerceived
- DEP.rozhodovani.pohyb | kind=opt | via=read | uses=M05.OP.GetPosition
- DEP.rozhodovani.preference | kind=opt | via=read | uses=M07.OP.GetActivityWeight
- DEP.rozhodovani.rozvrh | kind=opt | via=read | uses=M07.OP.IsAwake
- DEP.rozhodovani.pamet | kind=opt | via=read | uses=M08.OP.GetRelevantMemories
- DEP.rozhodovani.emoce_nalada | kind=opt | via=read | uses=M10.OP.GetEmotionState
- DEP.rozhodovani.socialni_vazby | kind=opt | via=read | uses=M09.OP.GetGroupContext
- DEP.rozhodovani.boj | kind=event | via=event | uses=M11.EV.CombatStarted,M11.EV.CombatEnded
- DEP.rozhodovani.zdravi | kind=event | via=event | uses=M12.EV.InjuryReceived
- DEP.rozhodovani.inventar | kind=event | via=event | uses=M17.EV.InventoryFull
- DEP.cinnosti.rozhodovani | kind=req | via=op | uses=M06.OP.SelectIntent,M06.OP.CompleteIntent,M06.OP.CancelIntent
- DEP.cinnosti.pohyb | kind=opt | via=op | uses=M05.OP.MoveToward,M05.OP.MoveAway,M05.OP.Stop
- DEP.cinnosti.potreby | kind=opt | via=op | uses=M03.OP.SatisfyNeed,M03.OP.Rest,M03.OP.ReportActivity
- DEP.cinnosti.vnimani | kind=opt | via=read | uses=M04.OP.GetPerceived
- DEP.cinnosti.korist | kind=event | via=event | uses=M14.EV.CarcassCreated
- DEP.cinnosti.zdravi | kind=event | via=event | uses=M12.EV.InjuryReceived

### M06.S4 Operace a události

Nejprve operace z kódu (src=kod, rozhraní IRozhodovani a ICinnosti), potom upravené a nové operace (src=koncept nebo src=new). Každá operace mění stav jen tehdy, když mutates=ano. Operace Evaluate nemění stav. Operace Decide, CompleteCurrent, CancelCurrent a Step mění stav. Události z M11 a M12 M06 pouze přijímá, nevyrábí je.

Operace z kódu:

- M06.OP.EvaluateCandidates | in=tick;kandidati sestaveni v M06 | out=ohodnoceni_kandidati | pre=potreby aktualni, definice druhu nactena | err=neznama cinnost se preskakuje, zadny kandidat | mutates=ne | v1=v1
- M06.OP.SelectIntent | in=tick;kandidati sestaveni v M06 | out=vybrany zamer;trace | pre=kandidati ohodnoceni, zavazek a hystereze uplatneny | err=tik bezi zpet, zadny kandidat znamena zadna zmena | mutates=ano | v1=v1
- M06.OP.CompleteIntent | in=tick | out=obnoveni odlozeneho zameru nebo zadny zamer | pre=aktualni zamer existuje | err=tik bezi zpet | mutates=ano | v1=v1
- M06.OP.CancelIntent | in=tick | out=zadny zamer, odlozeny zamer se nevraci | pre=aktualni zamer existuje | err=tik bezi zpet | mutates=ano | v1=v1
- M06.OP.UpdateTarget | in=tick;novy cil | out=aktualizovany cil zameru | pre=aktualni zamer existuje, typ cile se nemeni | err=typ cile se zmenil | mutates=ano | v1=v1
- M06.OP.StepActivity | in=tick;teren | out=vysledek kroku;postup | pre=aktualni zamer existuje nebo zadny, pak nicnedelani | err=tik bezi zpet, neznama cinnost znamena Failed | mutates=ano | v1=v1
- M06.OP.EvaluateChase | in=tick;vzdalenost_m;rychlost_lovce;rychlost_koristi;zbyvajici_sprint_s | out=Continue nebo Caught nebo GiveUp | pre=honicka bezi | err=neplatna vzdalenost | mutates=ne | v1=v1
- M06.OP.ReportChaseCaught | in=tick | out=vysledek Caught, zamer zrusen | pre=honicka bezi | err=tik bezi zpet | mutates=ano | v1=v1
- M06.OP.ReportChaseFailed | in=tick | out=vysledek Failed, pauza nastavena | pre=honicka bezi | err=tik bezi zpet | mutates=ano | v1=v1
- M06.OP.IsHuntPaused | in=tick | out=ano nebo ne, zda plati pauza po honu | pre=zadny | err=zadny | mutates=ne | v1=v1
- M06.OP.GetProgress | in=tick | out=postup cinnosti nebo zadny, kdyz zadna nebezi | pre=zadny | err=zadny | mutates=ne | v1=v1

Upravené a nové operace (kontrola přípustnosti, tři vrstvy, cena, záznam rozhodnutí):

- M06.OP.CheckAdmissibility | in=kandidat;stav tela;prostredky | out=pripustny nebo nepripustny;duvod vyrazeni | pre=kandidat ma cinnost a cil | err=chybejici vstup znamena nepripustny | mutates=ne | v1=v1
- M06.OP.CheckLayers | in=tick;faze vnimani;stupen unavy | out=vrstva L1 nebo L2 nebo L3;vynuceny zamer nebo zadny | pre=vnimani a potreby aktualni | err=zadny | mutates=ne | v1=v1
- M06.OP.ComputeScore | in=kandidat;sila potreby;hodnota cile;vzdalenost;cena;vahy | out=skore;slozky skore | pre=kandidat je pripustny | err=nepripustny kandidat ma skore zadne | mutates=ne | v1=v1
- M06.OP.RecordDecision | in=tick;kandidati;vysledky pripustnosti;skore;vybrany zamer | out=zaznam rozhodnuti ulozen | pre=rozhodnuti probehlo | err=zadny | mutates=ano | v1=v1
- M06.OP.GetCurrentIntent | in=tick | out=aktualni zamer nebo zadny | pre=zadny | err=zadny | mutates=ne | v1=v1
- M06.OP.ApplyActivityEffect | in=tick;definice cinnosti | out=uspokojeni potreby nebo odpočinek uplatnen | pre=jedinec dorazil k cili | err=zadny | mutates=ano | v1=v1
- M06.OP.GetDecisionTrace | in=tick | out=zaznam rozhodnuti nebo zadny | pre=zadny | err=zadny | mutates=ne | v1=v1
- M06.OP.CheckMeansAvailability | in=cinnost;pozadovane prostredky | out=dostupne nebo nedostupne;chybejici prostredky | pre=pozadavky cinnosti zname | err=neznama cinnost znamena nedostupne | mutates=ne | v1=pozdeji

Události, které M06 vyrábí nebo přijímá. Událost boje M11.EV.CombatStarted a událost zranění M12.EV.InjuryReceived M06 nevyrábí, pouze je přijímá a přerušují jakoukoli činnost.

- M06.EV.IntentSelected | producer=rozhodovani | consumers=cinnosti | payload=activity_id;target;score;planned_ticks | interrupts=none | v1=v1
- M06.EV.IntentInterrupted | producer=rozhodovani | consumers=cinnosti | payload=activity_id;reason | interrupts=any | v1=v1
- M06.EV.IntentCompleted | producer=cinnosti | consumers=rozhodovani | payload=activity_id;outcome | interrupts=none | v1=v1
- M06.EV.HuntGivenUp | producer=cinnosti | consumers=rozhodovani | payload=reason;pause_until_tick | interrupts=none | v1=v1
- M06.EV.HuntPaused | producer=cinnosti | consumers=rozhodovani | payload=until_tick | interrupts=none | v1=v1
- M06.EV.TargetLost | producer=cinnosti | consumers=rozhodovani | payload=target_id;reason | interrupts=none | v1=v1
- M06.EV.ForcedRestTriggered | producer=rozhodovani | consumers=cinnosti | payload=fatigue_stage | interrupts=any | v1=v1
- M06.EV.DecisionRecorded | producer=rozhodovani | consumers=pamet | payload=trace_id;tick;activity_id | interrupts=none | v1=v1

### M06.S5 Parametry

Každý řádek PAR nese `code=` s odkazem na kód v `cs/Willage.Organism` ve tvaru `Soubor.cs:Člen` (víc odkazů se odděluje středníkem); kód z prototypu MiniMax se nepoužívá a řádky na něj neodkazují. Řádek bez implementace má status=navrh a `code=-`. Pole `default=` musí souhlasit s výchozí hodnotou v kódu, kterou `kontrola_shody.py` čte z konstruktoru nebo inicializátoru vlastnosti; liší-li se jednotka, uvádí se hodnota v kódu v poli `codeval=`. Řádek s `per=druh` je hodnota pro konkrétní druh (výchozí hodnota v kódu je jiná) a její shodu skript nekontroluje. Kontrola také hlídá, že každý konfigurační parametr v `DecisionParameters`, `DecisionConfiguration` a `ActivitiesConfiguration` má řádek PAR. Čísla rozhodnutá Janem mají status=rozhodnuto a src s odkazem na souhrn nebo docs; ostatní jsou status=pracovni a nikdo je nerozhodl. Složky ceny jednotlivých činností (cost_time, cost_fatigue, cost_material) jsou data katalogu činností X5 a `ActivityCatalog`, ne parametry PAR. Jednotky: pauza po honu je rozhodnutá v tikách (3 000 tiků, DEV.129); strop honu je rozhodnutý rozsahem 2 až 5 herních minut s pracovní výchozí hodnotou 3 minuty (180 herních s, v kódu 1 800 tiků při 10 Hz).

- PAR.M06.decision_cadence_s | unit=s | default=1 | range=1 az 10 | status=pracovni | src=OPEN.17, kod | code=DecisionTrace.cs:DecisionCadenceSeconds
- PAR.M06.decision_phase_ticks | unit=tik | default=0 | range=0 az kadence v tikach minus 1 | status=pracovni | src=kod, rozlozeni rozhodnuti mezi entity | code=DecisionTrace.cs:Phase
- PAR.M06.threat_urgency_floor | unit=0 az 1 | default=0.5 | range=0 az 1 | status=pracovni | src=kod | code=DecisionTrace.cs:ThreatUrgencyFloor
- PAR.M06.no_need_strength | unit=0 az 1 | default=1.0 | range=0 az 1 | status=pracovni | src=kod, OPEN.11, DEV.28 | code=DecisionTrace.cs:NoNeedStrength
- PAR.M06.no_movement_distance_factor | unit=bezrozmerne | default=1.0 | range=1 az 1 | status=pracovni | src=kod | code=DecisionTrace.cs:NoMovementDistanceFactor
- PAR.M06.commitment_ticks | unit=tik | default=0 | range=0 az 1000 | status=pracovni | src=kod | code=DecisionTrace.cs:CommitmentTicks
- PAR.M06.default_instinct_weight | unit=bezrozmerne | default=1.0 | range=0 az 10 | status=navrh | src=prototyp, v Willage.Organism zatim neni (nasobic kandidata je pevne 1, vahy dodava az M07) | code=-
- PAR.M06.half_distance_m | unit=m | default=25 | range=1 az 500 | status=pracovni | src=kod; u vlka 100 m je rozhodnuti Jana A4-01 v konfiguraci druhu (ReferenceCreatures.WolfDecision v testovacim projektu), ne vychozi hodnota | code=ActivityDefinition.cs:HalfDistanceM
- PAR.M06.cost_weight_time | unit=bezrozmerne | default=1 | range=0 az neomezene | status=pracovni | src=kod, OPEN.15 | code=ActivityDefinition.cs:CostWeightTime
- PAR.M06.cost_weight_fatigue | unit=bezrozmerne | default=1 | range=0 az neomezene | status=pracovni | src=kod, OPEN.15 | code=ActivityDefinition.cs:CostWeightFatigue
- PAR.M06.cost_weight_material | unit=bezrozmerne | default=1 | range=0 az neomezene | status=pracovni | src=kod, OPEN.15 | code=ActivityDefinition.cs:CostWeightMaterial
- PAR.M06.flee_safe_distance_m | unit=m | default=30 | range=nad 0 | status=rozhodnuto | src=vychozi hodnota, rozhodnuti Jana 2026-12-10 a 2026-12-13; DecisionConfiguration a ActivitiesConfiguration musi mit stejnou hodnotu | code=ActivityDefinition.cs:FleeSafeDistanceM;ActivitiesConfiguration.cs:FleeSafeDistanceM
- PAR.M06.flee_trigger_distance_m | unit=m | default=25 | range=nad 0 az flee_safe_distance_m | status=pracovni | src=rozhodnuti Jana 2026-12-13 (prostorova hystereze L1), hodnota pracovni | code=ActivityDefinition.cs:FleeTriggerDistanceM
- PAR.M06.treat_unlisted_as_threat | unit=ano nebo ne | default=true | range=true, false | status=rozhodnuto | src=rozhodnuti Jana 2026-12-13 varianta 1a (u predatora false), DEV.135 | code=ActivityDefinition.cs:TreatUnlistedAsThreat
- PAR.M06.hunt_give_up_fatigue_stage | unit=stupen | default=Tired | range=Tired az Tired | status=rozhodnuto | src=M06 souhrn bod 1, DEV.135 | code=ActivityDefinition.cs:HuntGiveUpFatigueStage
- PAR.M06.arrival_tolerance_m | unit=m | default=1.0 | range=0 az 10 | status=pracovni | src=kod | code=ActivitiesConfiguration.cs:ArrivalToleranceM
- PAR.M06.eat_effect_points_per_game_hour | unit=body hladu za herni hodinu | default=0 | range=0 az neomezene, nad 0 kdyz se Eat provadi | status=pracovni | src=jednotka rozhodnuta Janem 2026-12-12, kalibrace pracovni; vychozi 0 znamena neprovadi se | code=ActivitiesConfiguration.cs:EatEffectPointsPerGameHour
- PAR.M06.drink_effect_points_per_game_hour | unit=body zizne za herni hodinu | default=0 | range=0 az neomezene, nad 0 kdyz se Drink provadi | status=pracovni | src=jednotka rozhodnuta Janem 2026-12-12, kalibrace pracovni; vychozi 0 znamena neprovadi se | code=ActivitiesConfiguration.cs:DrinkEffectPointsPerGameHour
- PAR.M06.feed_effect_points_per_game_hour | unit=body hladu za herni hodinu | default=0 | range=0 az neomezene, nad 0 kdyz se Feed provadi | status=pracovni | src=Jan 2026-12-14 R5-04 (jako Eat); referencni vlk 30 je pracovni | code=ActivitiesConfiguration.cs:FeedEffectPointsPerGameHour
- PAR.M06.continuation_cost_factor | unit=podil 0 az 1 | default=1 | codeval=1 | range=0 az 1 (Feed a Eat maji v katalogu 0, ostatni cinnosti 1) | status=rozhodnuto | src=Jan 2026-12-14 R5-15 C, R5-24 A, R5-37 A | code=ActivityDefinition.cs:ContinuationCostFactor
- PAR.M06.stomach_resume_fraction | unit=podil 0 az 1 | default=0.25 | range=0 az 1 | status=pracovni | src=plan rezu 5 R5-38 A | code=ActivityDefinition.cs:StomachResumeFraction
- PAR.M06.min_meal_hours | unit=herni hodina | default=0.25 | range=0 az neomezene | status=pracovni | src=plan rezu 5 R5-49 A, Jan 2026-12-14 | code=ActivityDefinition.cs:MinMealHours
- PAR.M06.rest_complete_stage | unit=stupen | default=Tired | range=Rested az Exhausted | status=rozhodnuto | src=rozhodnuti Jana 2026-12-12 (vychozi Tired), kod prijima Rested az Exhausted | code=ActivitiesConfiguration.cs:RestCompleteStage
- PAR.M06.feeding_activity_level | unit=0 az 1 | default=0.3 | range=0 az 1 | status=pracovni | src=kod, OPEN.18 | code=ActivitiesConfiguration.cs:FeedingActivityLevel
- PAR.M06.moving_activity_level | unit=0 az 1 | default=1.0 | range=0 az 1 | status=pracovni | src=kod, OPEN.18 | code=ActivitiesConfiguration.cs:MovingActivityLevel
- PAR.M06.travel_mode | unit=rezim pohybu | default=Walk | range=povolene rezimy | status=pracovni | src=kod | code=ActivitiesConfiguration.cs:TravelMode
- PAR.M06.escape_mode | unit=rezim pohybu | default=Run | range=povolene rezimy | status=pracovni | src=kod | code=ActivitiesConfiguration.cs:EscapeMode
- PAR.M06.hunt_pause_s | unit=tik | default=3000 | range=nad 0 | status=rozhodnuto | src=rozhodnuti Jana 2026-12-13, plan rezu 4 R4-03, DEV.129; klic zustava kvuli stabilite, jednotka je tik | code=ActivitiesConfiguration.cs:HuntPauseTicks

Poznámka řezu 5 k PAR.M06.hunt_pause_s: pauza po úlovku (krok ulovek) byla dočasná odchylka DEV.128 a v řezu 5A je odstraněná; po úlovku následuje WF.Feed. Pauza po vzdání honu zůstává (3 000 tiků, DEV.129).

- PAR.M06.hunt_max_chase_s | unit=herni s | default=180 | range=120 az 300 | status=pracovni | src=rozhodnuty je jen rozsah 2 az 5 minut (M06 souhrn bod 1); hodnota 180 s (1800 tiku) je pracovni, Jan 2026-12-14 | codeval=1800 | code=ActivitiesConfiguration.cs:HuntMaxChaseTicks
- PAR.M06.search_limit_ticks | unit=tik | default=300 | range=nad 0 | status=pracovni | src=OPEN.06 varianta A | code=ActivitiesConfiguration.cs:SearchLimitTicks
- PAR.M06.stalk_max_ticks | unit=tik | default=1200 | range=nad 0 | status=rozhodnuto | src=rozhodnuti Jana 2026-12-13, O4-12 | code=ActivitiesConfiguration.cs:StalkMaxTicks
- PAR.M06.hunt_approach_max_ticks | unit=tik | default=3600 | range=nejmene stalk_max_ticks | status=pracovni | src=strop rozhodnut Janem 2026-12-13 (A4-02), hodnota pracovni, DEV.138 | code=ActivitiesConfiguration.cs:HuntApproachMaxTicks
- PAR.M06.stalk_sneak_distance_m | unit=m | default=50 | range=nejmene lunge_range_m | status=rozhodnuto | src=rozhodnuti Jana 2026-12-13 | code=ActivitiesConfiguration.cs:StalkSneakDistanceM
- PAR.M06.lunge_range_m | unit=m | default=10 | range=catch_range_m az 10 | status=pracovni | src=OPEN.12 | code=ActivitiesConfiguration.cs:LungeRangeM
- PAR.M06.catch_range_m | unit=m | default=2 | range=nad 0 | status=pracovni | src=OPEN.12; nahrazuje catch_distance_m | code=ActivitiesConfiguration.cs:CatchRangeM
- PAR.M06.prey_flee_speed_threshold_ms | unit=m/s | default=2.0 | range=0 az neomezene | status=pracovni | src=O4-03 | code=ActivitiesConfiguration.cs:PreyFleeSpeedThresholdMS
- PAR.M06.hunt_approach_mode | unit=rezim pohybu | default=Walk | range=povolene rezimy | status=rozhodnuto | src=rozhodnuti Jana 2026-12-13 | code=ActivitiesConfiguration.cs:HuntApproachMode
- PAR.M06.hunt_stalk_mode | unit=rezim pohybu | default=Sneak | range=povolene rezimy | status=pracovni | src=plan rezu 4 | code=ActivitiesConfiguration.cs:HuntStalkMode
- PAR.M06.hunt_chase_mode | unit=rezim pohybu | default=Sprint | range=povolene rezimy | status=pracovni | src=plan rezu 4 | code=ActivitiesConfiguration.cs:HuntChaseMode
- PAR.M06.treat_duration_s | unit=herni s | default=neurceno | range=neurceno | status=navrh | src=seznam diagramu chovani, doba_lecby, v Willage.Organism zatim neni | code=-
- PAR.M06.flee_safe_distance_lan | unit=m | default=30 | range=30 az 30 | status=rozhodnuto | src=M06 souhrn bod 2 | per=druh | code=ActivitiesConfiguration.cs:FleeSafeDistanceM
- PAR.M06.flee_safe_distance_zajic | unit=m | default=20 | range=20 az 20 | status=rozhodnuto | src=M06 souhrn bod 2 | per=druh | code=ActivitiesConfiguration.cs:FleeSafeDistanceM
- PAR.M06.flee_safe_distance_vlk | unit=m | default=30 | range=30 az 30 | status=rozhodnuto | src=M06 souhrn bod 2 | per=druh | code=ActivitiesConfiguration.cs:FleeSafeDistanceM
- PAR.M06.flee_safe_distance_clovek | unit=m | default=35 | range=35 az 35 | status=rozhodnuto | src=M06 souhrn bod 2 | per=druh | code=ActivitiesConfiguration.cs:FleeSafeDistanceM
- PAR.M06.flee_safe_distance_skret | unit=m | default=30 | range=30 az 30 | status=rozhodnuto | src=M06 souhrn bod 2 | per=druh | code=ActivitiesConfiguration.cs:FleeSafeDistanceM
- PAR.M06.need_curve_kind | unit=bez jednotky | default=Linear | range=Linear, Power, Logistic | status=pracovni | src=Jan 2026-12-14 krivky odezvy | code=ResponseCurve.cs:Kind
- PAR.M06.need_curve_exponent | unit=bez jednotky | default=1 | range=nad 0 | status=pracovni | src=Jan 2026-12-14 krivky odezvy | code=ResponseCurve.cs:Exponent
- PAR.M06.need_curve_midpoint | unit=bez jednotky | default=0.5 | range=0 az 1 | status=pracovni | src=Jan 2026-12-14 krivky odezvy | code=ResponseCurve.cs:Midpoint
- PAR.M06.need_curve_steepness | unit=bez jednotky | default=10 | range=nad 0 | status=pracovni | src=Jan 2026-12-14 krivky odezvy | code=ResponseCurve.cs:Steepness

### M06.S6 Pravidla a vzorce

#### Výroky z kódu (src=kod) s porovnáním s konceptem

K1. Priorita = síla potřeby (lineární 0 až 1) krát hodnota cíle krát 1 / (1 + d / d½). Zdroj: RozhodovaniModule.Score a SpeciesDecision, vzorec schválený t1270u. Porovnání: match, vzorec je potvrzený beze změny v sekci 4 zadání.

K2. Síla potřeby se násobí důležitostí potřeby z profilu druhu (M03) a hodnota cíle se násobí váhou instinktu, váhou preferencí z M07 a činitelem nebdělosti z rozvrhu. Zdroj: RozhodovaniModule.Score. Porovnání: match s rozšířením, násobiče jsou v docs M06 (InstinctProfile, preference jen čtou, R-2026-12-05-10) a ve vzorci priority zůstávají jako součást hodnoty cíle.

K3. Reakce na hrozbu (RequiresThreat) projde, když je hrozba vnímána, síla podnětu je nad 0 a vztah není Safety; vztah Threat projde i bez fáze Detected. Zdroj: RozhodovaniModule.Score. Porovnání: conflict, porušuje vrstvu L1 (C09), opraveno v RULE.M06.ThreatResponseL1 a DEV.22.

K4. Kód nekontroluje přípustnost: kandidát projde, když je potřeba aktivní a naléhavost je nad 0. Jediný tvrdý filtr je EvaluateFood v M07. Zdroj: RozhodovaniModule.Score a Evaluate. Porovnání: conflict (C08), opraveno v RULE.M06.Admissibility a DEV.21.

K5. Kód nemá vrstvu L2 (vynucený Rest při vyčerpání); Decide je čistý užitek. Zdroj: RozhodovaniModule.Decide. Porovnání: conflict (C10), opraveno v RULE.M06.ThreeLayers a DEV.23.

K6. Závazek a hystereze: při zvolení se uloží skóre; nový záměr musí překonat skóre aktuálního; minimální doba závazku je CommitmentTicks; aktuální cíl zůstává kandidátem; nepřerušitelný záměr drží do plánovaného konce. Zdroj: RozhodovaniModule.Decide a ActionState.IsPlannedEndReached. Porovnání: match, ověřeno v simulaci.

K7. Odložený hlavní záměr: přerušený záměr se uloží a po krátké činnosti se vrátí, když je potřeba pořád naléhavá. Zdroj: RozhodovaniModule.Decide a CompleteCurrent, IsStillWanted. Porovnání: match; pro přerušení vrstvou L1 Escape platí od 2026-12-12 OPEN.14 varianta B, odložený záměr se neukládá a stávající se ruší.

K8. Činnost bez potřeby má sílu potřeby 1,0. Zdroj: RozhodovaniModule.Score, pracovní hodnota. Porovnání: conflict jako pracovní hodnota (C15), řešeno v PAR.M06.no_need_strength a OPEN.11, DEV.28.

K9. Bez modulu pohybu nebo bez polohy cíle je faktor vzdálenosti 1,0. Zdroj: RozhodovaniModule.DistanceFactor, pracovní hodnota. Porovnání: match jako pracovní hodnota, viz PAR.M06.no_movement_distance_factor.

K10. Hon se vzdává, když vzdálenost dosáhne poloměru vzdání, čas honu překročí limit, nebo lovec už nesprintuje a není rychlejší než kořist; dostižení je vzdálenost do CatchDistanceM. Zdroj: CinnostiModule.EvaluateChase. Porovnání: conflict (C11), pravidlo se liší od souhrnu bod 1 varianta A, opraveno v RULE.M06.HuntGiveUp a DEV.24.

K11. Pauza po honu se ruší až při provádění: Step zruší záměr Hunt s výsledkem Interrupted, když pauza platí; rozhodování ji nefiltruje. Zdroj: CinnostiModule.Step. Porovnání: conflict (C12), opraveno v RULE.M06.Admissibility a DEV.25.

K12. Hon končí jen výsledkem Caught; chybí boj, krmení, pokles hladu a mrtvola; plížení a honička nejsou oddělené kroky workflow. Zdroj: CinnostiModule.ReportChaseCaught a Finish. Porovnání: conflict (C13), opraveno ve workflow WF.Hunt a RULE.M06.FeedingAfterCatch, DEV.26.

K13. Stavové klíče M06 jsou deklarované v OwnedValues, ale nikdo je nečte ani nezapisuje; BehaviorState nejde uložit ani obnovit. Zdroj: RozhodovaniModule.Owned a CinnostiModule.Owned. Porovnání: conflict (C14), opraveno v S2 (klíče mají čtení a zápis přes OP v S4) a DEV.27.

K14. Cena (čas, únava, materiál) není v docs ani v kódu. Zdroj: celý Decision a Activities. Porovnání: conflict (C16), opraveno v RULE.M06.CostDefinition a DEV.29, způsob započtení ceny do skóre je OPEN.15.

K15. Položka pro následování stáda je v BehaviorCatalog a v matici souhrnu bod 3. Zdroj: BehaviorCatalog, položka follow_herd. Porovnání: conflict (C17), skupina je kontext, ne stav; opraveno v DEV.30, položka se nikde jinde v tomto souboru jako činnost neuvádí.

K16. Kód bere kandidáty zvenku jako ActionOption z dotazu na svět (WorldQuery). Rozhodnuto Janem 2026-12-11 (OPEN.64, varianta A): kandidáty sestavuje M06 z katalogu, potřeb, spouštěčů a vnímání a WorldQuery jen čte stav prostředí. Porovnání: mezera C23, viz RULE.M06.CandidateAssembly a DEV.34.

K17. Účinek činnosti se uplatní až po příchodu k cíli: SatisfyNeed snižuje potřebu, Rest a Sleep snižují únavu v herních hodinách. Zdroj: CinnostiModule.ApplyEffect a Step. Porovnání: match, částečně; krmení po úlovku v kódu chybí, viz RULE.M06.FeedingAfterCatch.

K18. Bezpečná vzdálenost útěku musí být menší než největší poloměr smyslů, jinak konstruktor odmítne definici druhu. Zdroj: CinnostiModule konstruktor. Porovnání: conflict (C38), souhrn porovnává proti dosahu zraku, opraveno v RULE.M06.FleeSafeDistance a DEV.37.

K19. Typ cíle je Entita, Bod nebo Skupina, plus None pro činnost bez cíle. Zdroj: TargetType a ActivityTarget. Porovnání: match, typ cíle je rozhodnutý v souhrnu bod 5; None je jen technická hodnota pro Idle.

K20. Zvolený záměr se v kódu jmenuje Action (ActionState, ActionCandidate, ActionOption) a kontrakt zní jedna Action. Zdroj: IRozhodovani a ActionState. Porovnání: conflict (C05), v závazném slovníku je akce až 4. úroveň, opraveno v DEV.31 a DEV.36; přejmenování v kódu a rozhraní je OPEN.03 (vlastní ho CROSS). (viz TERM.Action)

#### Upravená pravidla

- RULE.M06.Priority | formula=priorita = sila_potreby x hodnota_cile x 1/(1 + d/d½) | inputs=sila_potreby;hodnota_cile;vzdalenost_d;d½ | status=rozhodnuto | src=kod
- RULE.M06.PriorityWithCost | formula=skore = priorita upravena o cenu, zpusob zapocteni je OPEN.15 | inputs=priorita;cena_cas;cena_unava;cena_material | status=navrh | src=new
- RULE.M06.Admissibility | formula=kandidat je pripustny jen kdyz projde vsemi tvrdymi podminkami, jinak je vyrazen bez ohledu na skore | inputs=existence predmetu;dostupnost materialu;stav tela;dieta;platnost cile;pauza po honu | status=rozhodnuto | src=koncept
- RULE.M06.ThreeLayers | formula=L1 Escape pri Detected, jinak L2 vynuceny Rest pri vycerpani, jinak L3 uzitek | inputs=faze vnimani;stupen unavy;kandidati | status=rozhodnuto | src=koncept
- RULE.M06.CommitmentHysteresis | formula=novy zamer musi prekonat skore aktualniho a uplynout musi CommitmentTicks, jinak aktualni zamer drzi | inputs=aktualni skore;skore pri zvoleni;uplynuly tiky | status=rozhodnuto | src=kod
- RULE.M06.DeferredIntent | formula=hlavni zamer preruseny vrstvou L2 (vynuceny Rest) nebo bojem se ulozi a po kratke cinnosti se vrati, kdyz je potreba porad naléhavá; preruseni vrstvou L1 Escape zamer neuklada a stavajici odlozeny zamer rusi, po uteku rozhoduje M06 znovu (OPEN.14 varianta B, rozhodnuto Janem 2026-12-12) | inputs=odlozeny zamer;naléhavost potreby | status=navrh | src=kod
- RULE.M06.ThreatResponseL1 | formula=reakce na hrozbu jen kdyz M04.AwarenessPhase je Detected a hrozba je vnimana a neni na whitelistu | inputs=faze vnimani;vnimana hrozba;whitelist | status=rozhodnuto | src=koncept
- RULE.M06.HuntGiveUp | formula=hon se vzda pri prvnim z: ztrata z vnimani, unava Tired nebo prazdny sprint, cas nad HuntMaxChaseS; pak pauza 600 s | inputs=vnimani koristi;stupen unavy;sprint;doba honu | status=rozhodnuto | src=koncept
- RULE.M06.FleeSafeDistance | formula=bezpecna vzdalenost je mensi nez dosah zraku druhu a meri se z pohledu utikajiciho | inputs=bezpecna vzdalenost;dosah zraku | status=rozhodnuto | src=koncept
- RULE.M06.ChasePhysics | formula=dostizeni vyplyva z rychlosti a sprintoveho zasobniku, ne z nahody | inputs=rychlost lovce;rychlost koristi;zbyvajici sprint | status=rozhodnuto | src=doc
- RULE.M06.DecisionTrace | formula=zaznam rozhodnuti obsahuje kandidata, puvod kandidata, vysledek pripustnosti, duvod vyrazeni a slozky skore | inputs=kandidati;pripustnost;skore;vybrany zamer | status=rozhodnuto | src=koncept
- RULE.M06.FeedingAfterCatch | formula=po uloveni nasleduje krmeni, hlad klesa krmenim, ne ulovenim; krmeni lze prerusit a mrtvola zustava jako zdroj | inputs=ulovek;mrtvola;hlad | status=rozhodnuto | src=koncept
- RULE.M06.SensesTogether | formula=smysly se vyhodnocuji spolecne a rozhoduje nejsilnejsi podnet | inputs=zrak;sluch;cich | status=rozhodnuto | src=koncept
- RULE.M06.EffectOnArrival | formula=ucinek cinnosti se uplatni az po prichodu k cili, kazdy tik podle AmountPerSecond | inputs=dorazeni;ucinek;potreba | status=pracovni | src=kod
- RULE.M06.NoNeedStrength | formula=cinnost bez potreby ma silu 1,0, pracovni hodnota do rozhodnuti v OPEN.11 | inputs=cinnost bez potreby | status=pracovni | src=kod
- RULE.M06.TargetTypes | formula=cil cinnosti je Entita nebo Bod nebo Skupina, Idle ma cil None | inputs=cinnost;cil | status=rozhodnuto | src=koncept
- RULE.M06.CostDefinition | formula=cena = cas + unava + spotrebovany material | inputs=cas;unava;material | status=rozhodnuto | src=koncept
- RULE.M06.CandidateAssembly | formula=kandidaty sestavuje M06 z katalogu cinnosti druhu, z potreb a ze spoustecu (TERM.Trigger) a z vnimanych cilu z M04; stav prostredi (objekty, poloha, dostupnost prostredku) cte pres dotaz sveta WorldQuery; svet kandidaty nesestavuje ani nehodnoti; krok prostredku a workflow patri do M06 pres CheckAdmissibility a CheckMeansAvailability | inputs=katalog cinnosti;potreby;spoustece;vnimane cile;WorldQuery | status=rozhodnuto | src=rozhodnuto Janem 2026-12-11 (OPEN.64); puvodne new

#### Odchylky od kódu a konceptu (DEV.21 až DEV.40)

- DEVREF.DEV.21 | note=M06.S6 K4 a M06.OP.CheckAdmissibility; plny zaznam v CROSS
- DEVREF.DEV.22 | note=M06.S6 K3 a RULE.M06.ThreatResponseL1; plny zaznam v CROSS
- DEVREF.DEV.23 | note=M06.S6 K5 a RULE.M06.ThreeLayers; plny zaznam v CROSS
- DEVREF.DEV.24 | note=M06.S6 K10 a RULE.M06.HuntGiveUp; plny zaznam v CROSS
- DEVREF.DEV.25 | note=M06.S6 K11 a RULE.M06.Admissibility; plny zaznam v CROSS
- DEVREF.DEV.26 | note=M06.S6 K12 a WF.Hunt; plny zaznam v CROSS
- DEVREF.DEV.27 | note=M06.S2 a M06.S4; plny zaznam v CROSS
- DEVREF.DEV.28 | note=PAR.M06.no_need_strength a OPEN.11; plny zaznam v CROSS
- DEVREF.DEV.29 | note=RULE.M06.CostDefinition a M06.OP.ComputeScore; plny zaznam v CROSS
- DEVREF.DEV.30 | note=M06.S7; plny zaznam v CROSS
- DEVREF.DEV.31 | note=M06.S6 K20; plny zaznam v CROSS
- DEVREF.DEV.32 | note=M06.S7 a M06.S11; plny zaznam v CROSS
- DEVREF.DEV.33 | note=M06.OP.RecordDecision a RULE.M06.DecisionTrace; plny zaznam v CROSS
- DEVREF.DEV.34 | note=RULE.M06.CandidateAssembly; plny zaznam v CROSS
- DEVREF.DEV.35 | note=M06.S7 WF seznam; plny zaznam v CROSS
- DEVREF.DEV.36 | note=uvod a slovnik; plny zaznam v CROSS
- DEVREF.DEV.37 | note=RULE.M06.FleeSafeDistance; plny zaznam v CROSS
- DEVREF.DEV.38 | note=M06.S6 K10; radek PAR.M06.hunt_give_up_radius_m odstranen, protoze kod polomer vzdani nema (v rezu 4 ho nahradila ztrata koristi); plny zaznam v CROSS
- DEVREF.DEV.39 | note=M06.S6 K10 a M06 docs; plny zaznam v CROSS
- DEVREF.DEV.40 | note=M06.S7 Sleep a Rest; plny zaznam v CROSS

#### Workflow: přehled

Stav běžícího workflow je v BehaviorState v M06 (klíče current_workflow a workflow_step). Samostatný vykonávací engine se nestaví. Každý workflow má vstupy z přehledu chování a výstupy jen zpět do M06, do Escape při přerušení vrstvou L1, nebo do Rest při přerušení vrstvou L2. Každý stav kromě end má výstup a každý end se vrací do M06; plné záznamy ST a TR píše CROSS do X8 z těchto seznamů.

WF.Hunt (Lov kořisti, z prechody.yaml lov_v2, v1 výřez): stavy hlad (start, v1), zabava (start, později), uceni (start, později), hledani (v1), vnimana (rozhodnutí, v1), poznana (později), cilena (později), vicestop (později), vybrat (později), utika (rozhodnutí, v1), pronasledovat (později), stopovani s naslepo a cilene (později), stopovat_dal (později), cihani (později), zvedavost (konec, později), nebezpecnost (později, ve v1 přeskočeno), plizeni (v1), blizko (rozhodnutí, v1), vsimla (rozhodnutí, v1), ztrata (rozhodnutí, v1), dobit (později), vypad (v1), dostizeni (v1), boj (v1), boj_vysl (rozhodnutí, v1), uloveni (v1), ulovek (konec, v1), nebezp_hon (později), stihani (v1), dosazeno (rozhodnutí, v1), vz_vnimani (rozhodnutí, v1), unava (rozhodnutí, v1), vz_cas (rozhodnutí, v1), vzdani (v1), pauza 600 s (v1), vyr_start a vyruseni (později), utek a bezpecna (později, v lovu nahrazeno odkazem na WF.Escape), m06 (výstup, v1), hledani_konec (rozhodnutí, v1), zranen_pece (výstup, později). Klíčové přechody ve v1: hlad do hledani, hledani do vnimana, vnimana zrak do utika a nevnimani do hledani_konec, utika do stihani nebo do plizeni, plizeni do blizko, blizko do vypad nebo do vsimla, vsimla do stihani nebo do ztrata, ztrata do vzdani nebo do plizeni, vypad do boj, boj do boj_vysl, boj_vysl do uloveni nebo do pauza, uloveni do ulovek, stihani do dosazeno, dosazeno do dostizeni nebo do vz_vnimani, vz_vnimani do vzdani nebo do unava, unava do vzdani nebo do vz_cas, vz_cas do vzdani nebo do stihani, vzdani do pauza, pauza do m06, hledani_konec do hledani nebo do m06. Krok ulovek v řezu 4 DOČASNĚ nasazuje pauzu lovu i po úlovku jako náhradu sytosti do řezu 5 (rozhodnutí Jana 2026-12-13, DEV.128); hlad úlovkem neklesá a po zavedení krmení se tato pauza odstraní.

WF.Escape (Útěk): stavy start Detected, vyhodnotit hrozbu a směr, zvolit bezpečný bod, utíkat, dosažena bezpečná vzdálenost (end, návrat do M06). Cíl je Bod, směr od hrozby krát bezpečná vzdálenost. Vrstva L1. Útěk ruší odložený záměr (OPEN.14, varianta B, rozhodnuto Janem 2026-12-12): přerušený záměr se neukládá a po skončení útěku rozhoduje M06 znovu.

WF.Rest (Odpočinek): stavy start, najít místo odpočinku, ulehnout, odpočívat nebo spát, probudit se (end, návrat do M06). Cíl je Bod, úkryt nebo HomeSite, jinak aktuální pozice. Vrstva L2 při vyčerpání, jinak L3.

WF.Eat (Jíst): stavy start, najít nebo dojít ke zdroji, vybrat potravu, přijímat potravu, nasycení nebo zdroj zmizel (end, návrat do M06). U vlka až po lovu jako krmení z mrtvoly, viz WF.Feed.

WF.Drink (Pít): stavy start, najít nebo dojít ke zdroji, ověřit bezpečnost místa, pít, nasycení nebo zdroj nedostupný (end, návrat do M06).

WF.Groom (Péče o tělo): stavy start (potřeba Péče o tělo), Očista, Údržba, Ošetření, Léčba zranění pod Ošetřením (4. úroveň), hledání nejbezpečnějšího místa při vysoké vážnosti zranění, dokončení (end, návrat do M06).

WF.SeekFood (Hledat potravu): stavy start, hledat zdroj, zdroj nalezen (end do WF.Eat) nebo nenalezen (end, návrat do M06).

WF.SeekWater (Hledat vodu): stavy start, hledat zdroj, zdroj nalezen (end do WF.Drink) nebo nenalezen (end, návrat do M06).

WF.Explore (Prozkoumávat): stavy start, zvolit směr nebo oblast, procházet, zaznamenat (end, návrat do M06).

WF.Play (Hra): stavy start, zvolit hru nebo partnera, hrát, ukončit (end, návrat do M06). Hra jako lov vede do WF.Hunt přes spouštěč zabava.

WF.Learn (Učení): stavy start, vybrat dovednost, nacvičit (pozorovat, zkoušet), vyhodnotit, ukončit (end, návrat do M06). Nácvik lovu vede do WF.Hunt přes spouštěč uceni.

WF.Migrate (Migrace): stavy start (sezóna), zvolit cíl přesunu, přesouvat se, doplňovat potřeby po cestě, dosažení cíle (end, návrat do M06).

WF.SocialContact (Sociální kontakt): stavy start (jen člen skupiny), najít člena skupiny, přiblížit se, navázat kontakt, ukončit (end, návrat do M06).

WF.Reproduce (Rozmnožování): stavy start (jen člen skupiny), najít partnera, námluvy, páření, ukončit (end, návrat do M06).

WF.Fight (Obecný boj): stavy start (událost napadení), probudit se nebo zareagovat, vyhodnotit situaci a modifikátory, bránit se nebo utéct, vést boj do konce, po skončení potřeba Péče o tělo (end, návrat do M06). Vlastníkem vyhodnocení boje je M11; M06 vlastní jen vstup z události a návrat po boji.

WF.Feed (Krmení po úlovku): stavy start (mrtvola existuje), dojít k mrtvole, krmit se, nasycení nebo mrtvola spotřebována nebo krmení přerušeno (end, návrat do M06).

Implementační poznámka řezu 5 (DEV.142, DEV.147, DEV.149): přechody TR.Feed.01 až 03, do konce vede jen `Sated` (hlad 0) a `CarcassDepleted` (hmota 0), `StomachFull` je pojistka; přerušení jde cestou rozhodování. Příjem je rychlost žraní druhu v kJ/h do žaludku (`IVyziva`), mrtvolu drží svět (`IWorldCarcassAccess.ConsumeCarcass`, `TryGetCarcass`). Feed, Eat a Hunt vyřazuje příznak `RequiresStomachSpace` podle volného místa v žaludku.

WF.Hide (Skrývání): stavy start, najít úkryt, skrýt se, hrozba pominula (end, návrat do M06).

WF.Sleep (Spánek): stavy start, ulehnout, spát, probudit se (end, návrat do M06). Ve v1 je spánek jen způsob snížení únavy uvnitř WF.Rest, samostatný WF.Sleep je později.

WF.Idle (Nicnedělání): stavy start, čekat (end, návrat do M06 při dalším rozhodnutí).
- RULE.M06.CombatInterrupts | formula=udalost M11.EV.CombatStarted prerusi jakoukoli cinnost nebo stav vcetne Rest a Escape; BehaviorState ulozi preruseny krok workflow; po M11.EV.CombatEnded rozhoduje M06 znovu; zpusob obnoveni je OPEN.07 | inputs=M11.EV.CombatStarted;M11.EV.CombatEnded;BehaviorState | status=rozhodnuto | src=sekce 4 zadani, potvrzeno Janem (boj je udalost)

### M06.S7 Činnosti

Každá činnost je zde uvedena jako ACTREF s úplnými poli pro budoucí záznam ACT v CROSS (X5). Plné záznamy ACT píše CROSS. Názvy činností jsou anglicky podle BehaviorCatalog; kde se jméno liší (Escape proti katalogovému flee), je katalogové id uvedeno v poznámce pod tabulkou. Činnosti Search a Pursue jsou podčinnosti workflow WF.Hunt (3. úroveň) a Treat je podčinnost workflow WF.Groom (3. úroveň); jsou zde uvedeny jako ACTREF, aby CROSS mohl rozhodnout, zda se stanou samostatnými ACT, nebo jen stavy ST ve workflow. Zdroje prostředků se píší ve tvaru znalost;předmět;materiál;práce, prázdné místo znamená zadny. Tiers uvádějí úrovně 1 až 4 včetně podčinností.

- ACTREF.Hunt | role=owner | need=NEED.Hunger | workflow=WF.Hunt | cost_time=delka workflow | cost_fatigue=dle M03 sazeb, sprint a hon | cost_material=zadny | consequences=CONS.Fatigue,CONS.Injury,CONS.Corpse,CONS.LostPrey | admissibility=korist vnimana, druh je dravec, pauza po honu neplati, sprint a unava dovoluji hon | resources=znalost stopovani;zadny;zadny;prace lovu | tiers=1 Hunger; 2 Hunt; 3 hledani, stopovani, cihani, plizeni, vypad, stihani, dostizeni, boj, uloveni, vzdani; 4 dle druhu, smysly M04, rychlost M05, velikost M02 | applies=zver | v1=v1
- ACTREF.Eat | role=owner | need=NEED.Hunger | workflow=WF.Eat | cost_time=delka workflow | cost_fatigue=dle M03 sazeb | cost_material=spotrebovana potrava | consequences=CONS.Satiety,CONS.Hydration,CONS.Fatigue | admissibility=zdroj potravy existuje a je dosazitelny, dieta dovoluje potravu, cil je Bod | resources=znalost zdroje;zadny;potrava;prace pastvy | tiers=1 Hunger; 2 Eat; 3 najit zdroj, vybrat potravu, prijimat potravu; 4 pastva, okusovani, trhani masa | applies=oba | v1=v1
- ACTREF.Drink | role=owner | need=NEED.Thirst | workflow=WF.Drink | cost_time=delka workflow | cost_fatigue=dle M03 sazeb | cost_material=spotrebovana voda | consequences=CONS.Hydration,CONS.Fatigue | admissibility=zdroj vody existuje a je dosazitelny, cil je Bod | resources=znalost zdroje;zadny;voda;piti | tiers=1 Thirst; 2 Drink; 3 najit zdroj, overit bezpecnost, pit; 4 lizani, srkani | applies=oba | v1=v1
- ACTREF.Escape | role=owner | need=NEED.Safety | workflow=WF.Escape | cost_time=delka uteku do bezpecne vzdalenosti | cost_fatigue=dle M03 sazeb, sprint | cost_material=zadny | consequences=CONS.Fatigue,CONS.SafetyReached | admissibility=M04.AwarenessPhase je Detected, bezpecny bod dosazitelny | resources=znalost smeru;zadny;zadny;utek | tiers=1 vrstva L1, Detected; 2 Escape; 3 vyhodnotit hrozbu, zvolit bod, utikat; 4 sprint, klickovani, ukryt, let | applies=oba | v1=v1
- ACTREF.Rest | role=owner | need=NEED.Fatigue | workflow=WF.Rest | cost_time=delka odpocinku | cost_fatigue=snizuje unavu dle M03 | cost_material=zadny | consequences=CONS.RestoredStamina,CONS.RecoveredFatigue | admissibility=misto odpocinku dosazitelne nebo aktualni pozice, cil je Bod | resources=znalost mista;zadny;zadny;odpocinek | tiers=1 Fatigue; 2 Rest; 3 najit misto, ulehnout, odpocivat, probudit se; 4 leh, stoje, ukryt | applies=oba | v1=v1
- ACTREF.Sleep | role=owner | need=NEED.Fatigue | workflow=WF.Sleep | cost_time=delka spanku | cost_fatigue=snizuje unavu dle M03 | cost_material=zadny | consequences=CONS.RestoredStamina,CONS.RecoveredFatigue | admissibility=misto spanku dosazitelne, rozvrh dovoluje spanek | resources=znalost mista;zadny;zadny;spanek | tiers=1 Fatigue; 2 Sleep; 3 ulehnout, spat, probudit se; 4 poloha dle druhu | applies=oba | v1=pozdeji
- ACTREF.SeekFood | role=owner | need=NEED.Hunger | workflow=WF.SeekFood | cost_time=delka hledani | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.Fatigue,CONS.FoodFound | admissibility=druh hleda potravu, cil je Bod | resources=znalost oblasti;zadny;zadny;hledani | tiers=1 Hunger; 2 SeekFood; 3 hledat zdroj; 4 dle druhu | applies=oba | v1=pozdeji
- ACTREF.SeekWater | role=owner | need=NEED.Thirst | workflow=WF.SeekWater | cost_time=delka hledani | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.Fatigue,CONS.WaterFound | admissibility=druh hleda vodu, cil je Bod | resources=znalost oblasti;zadny;zadny;hledani | tiers=1 Thirst; 2 SeekWater; 3 hledat zdroj; 4 dle druhu | applies=oba | v1=pozdeji
- ACTREF.Explore | role=owner | need=none, potreba podnetu v M03 neni | workflow=WF.Explore | cost_time=delka workflow | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.Fatigue,CONS.Knowledge | admissibility=oblast dosazitelna | resources=zvedavost;zadny;zadny;pruzkum | tiers=1 podnet, spoustec; 2 Explore; 3 zvolit smer, prochazet, zaznamenat; 4 dle druhu | applies=oba | v1=pozdeji
- ACTREF.Groom | role=owner | need=NEED.BodyCare | workflow=WF.Groom | cost_time=delka workflow vcetne doby lecby | cost_fatigue=dle M03 sazeb | cost_material=spotrebovany material pri osetreni | consequences=CONS.Cleanliness,CONS.Healing,CONS.Fatigue | admissibility=potreba Pece o telo existuje, pri vaznem zraneni nejbezpecnejsi misto | resources=znalost pece;predmet pro peci;material pro osetreni;prace pece | tiers=1 BodyCare; 2 Groom; 3 Ocista, Udrzba, Osetreni; 4 Lecba zraneni pod Osetrenim dle anatomie | applies=oba | v1=pozdeji
- ACTREF.Treat | role=owner | need=NEED.BodyCare | workflow=WF.Groom | cost_time=doba lecby | cost_fatigue=dle M03 sazeb | cost_material=spotrebovany material pri osetreni | consequences=CONS.Healing,CONS.Fatigue | admissibility=zraneni existuje, pri vaznem zraneni nejbezpecnejsi misto | resources=znalost lecby;predmet pro osetreni;material pro osetreni;prace lecby | tiers=1 BodyCare; 2 Groom; 3 Osetreni; 4 Lecba zraneni dle anatomie | applies=oba | v1=pozdeji
- ACTREF.Migrate | role=owner | need=none, spousti sezona, ne hodnota | workflow=WF.Migrate | cost_time=delka presunu | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.Fatigue,CONS.NewArea | admissibility=sezona vyzaduje presun, cil dosazitelny | resources=znalost trasy;zadny;zadny;presun | tiers=1 sezona; 2 Migrate; 3 zvolit cil, presouvat se, doplnovat potreby; 4 dle druhu | applies=oba | v1=pozdeji
- ACTREF.Play | role=owner | need=none, potreba hry v M03 neni | workflow=WF.Play | cost_time=delka workflow | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.Fatigue,CONS.Practice | admissibility=partner nebo prostor pro hru dosazitelny | resources=zadna;zadny;zadny;hra | tiers=1 hra, spoustec; 2 Play; 3 zvolit hru, hrat; 4 honicka, zapas, skoky | applies=oba | v1=pozdeji
- ACTREF.Learn | role=owner | need=none, potreba uceni v M03 neni | workflow=WF.Learn | cost_time=delka workflow | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.Fatigue,CONS.Knowledge,CONS.Practice | admissibility=dovednost k nacviku existuje | resources=znalost dovednosti;zadny;zadny;nacvik | tiers=1 uceni, spoustec; 2 Learn; 3 vybrat dovednost, nacvicit, vyhodnotit; 4 dle druhu | applies=oba | v1=pozdeji
- ACTREF.Fight | role=participant | need=none, boj je udalost, ne potreba | workflow=WF.Fight | cost_time=delka boje | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.Injury,CONS.Fatigue,CONS.SafetyLoss | admissibility=udalost boje nastala, vyhodnocuje M11 | resources=znalost boje;zadny;zadny;boj | tiers=1 udalost napadeni; 2 Fight; 3 zareagovat, vyhodnotit, branit se nebo utect, dobojovat; 4 dle anatomie a M11 | applies=oba | v1=castecne
- ACTREF.SocialContact | role=owner | need=NEED.SocialContact | workflow=WF.SocialContact | cost_time=delka workflow | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.SocialBond,CONS.Fatigue | admissibility=skupina je clen, jiny clen skupiny dosazitelny | resources=znalost clenu;zadny;zadny;kontakt | tiers=1 SocialContact; 2 SocialContact; 3 najit clena, priblizit se, navazat kontakt; 4 ocichavani, otirani, zvuky | applies=oba | v1=pozdeji
- ACTREF.Reproduce | role=owner | need=none, patri do M13, potreba v M03 neni | workflow=WF.Reproduce | cost_time=delka workflow | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.Fatigue,CONS.Offspring | admissibility=skupina je clen, partner dosazitelny, podminky M13 splneny | resources=znalost partnera;zadny;zadny;pareni | tiers=1 M13; 2 Reproduce; 3 najit partnera, namluvy, pareni; 4 dle druhu | applies=oba | v1=pozdeji
- ACTREF.Search | role=owner | need=none, podcinnost WF.Hunt | workflow=WF.Hunt | cost_time=delka hledani | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.Fatigue,CONS.PreyFound | admissibility=korist hledana, smysly aktivni | resources=znalost oblasti;zadny;zadny;hledani | tiers=1 Hunger; 2 Hunt; 3 hledani; 4 dle druhu | applies=zver | v1=v1
- ACTREF.Pursue | role=owner | need=none, podcinnost WF.Hunt | workflow=WF.Hunt | cost_time=delka stihani | cost_fatigue=dle M03 sazeb, sprint | cost_material=zadny | consequences=CONS.Fatigue,CONS.CaughtOrLost | admissibility=korist utika a je vnimana | resources=znalost koristi;zadny;zadny;stihani | tiers=1 Hunger; 2 Hunt; 3 stihani, dostizeni; 4 dle druhu | applies=zver | v1=v1
- ACTREF.Feed | role=owner | need=NEED.Hunger | workflow=WF.Feed | cost_time=delka krmeni | cost_fatigue=dle M03 sazeb | cost_material=spotrebovana mrtvola | consequences=CONS.Satiety,CONS.Fatigue | admissibility=mrtvola existuje a je dosazitelna, dieta dovoluje korist | resources=znalost koristi;zadny;mrtvola;krmeni | tiers=1 Hunger; 2 Feed; 3 dojit k mrtvole, krmit se; 4 trhani masa dle druhu | applies=zver | v1=v1
- ACTREF.Idle | role=owner | need=none, zadna potreba, zadny kandidat | workflow=WF.Idle | cost_time=do dalsiho rozhodnuti | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.Fatigue | admissibility=zadny kandidat neni pripustny | resources=zadna;zadny;zadny;cekani | tiers=1 zadna; 2 Idle; 3 cekat; 4 dle druhu | applies=oba | v1=v1
- ACTREF.Hide | role=owner | need=NEED.Safety | workflow=WF.Hide | cost_time=delka ukryti | cost_fatigue=dle M03 sazeb | cost_material=zadny | consequences=CONS.Fatigue,CONS.SafetyReached | admissibility=ukryt existuje a je dosazitelny | resources=znalost ukrytu;zadny;zadny;ukryti | tiers=1 Safety; 2 Hide; 3 najit ukryt, skryt se; 4 dle druhu | applies=oba | v1=pozdeji

Poznámky k názvům: Escape má v BehaviorCatalog id flee; Flee a Escape je tatáž činnost. SeekFood a SeekWater jsou v katalogu jako hledání potravy a vody; Search a Pursue jsou jejich lovecké obdoby uvnitř WF.Hunt. Treat je podčinnost Ošetření uvnitř WF.Groom, ne samostatný workflow. Feed je krmení po úlovku, které je v presetu dravce samostatnou činností; ve v1 se používá jako krmení po ulovení, hlad klesá krmením, ne ulovením (viz S11 a RULE.M06.FeedingAfterCatch). Migrate nemá potřebu, protože ji spouští sezóna; Skrývání (Hide) je v konceptu činností potřeby Bezpečí a v přehledu chování chybělo (C31).

### M06.S8 Interakce s ostatními moduly

Žádný přímý zápis do cizího stavu. M06 jen čte cizí stav přes OP a volá cizí OP; cizí moduly čtou stav M06 přes M06.OP.GetCurrentIntent a M06.OP.GetProgress a přijímají události M06.EV. Tabulka uvádí směr, rozhraní a obsah.

| Kdo | Komu | Přes jaké OP nebo EV | Co se předává |
| --- | --- | --- | --- |
| rozhodovani | potreby | M03.OP.GetUrgency, čtení M03 klíčů | naléhavost potřeb, stupeň únavy, sprintový zásobník |
| rozhodovani | vnimani | M04.OP.GetPerceived, čtení fáze AwarenessPhase | vnímané entity, síla podnětu, fáze Detected |
| rozhodovani | pohyb | M05.OP.GetPosition | poloha jedince pro faktor vzdálenosti |
| rozhodovani | preference | M07.OP.GetActivityWeight | váha činnosti a cíle, návyky jen čtou |
| rozhodovani | rozvrh | M07.OP.IsAwake | okno bdělosti, činitel nebdělosti |
| rozhodovani | pamet | M08.OP.GetRelevantMemories | relevantní vzpomínky pro hodnocení cíle, později |
| rozhodovani | psychika | M10.OP.GetEmotionState | emoce a nálada jako násobiče, později |
| rozhodovani | socialni_vazby | M09.OP.GetGroupContext | příslušnost ke skupině, kontext pro SocialContact |
| boj | rozhodovani | M11.EV.CombatStarted | událost boje přeruší jakoukoli činnost |
| zdravi | rozhodovani | M12.EV.InjuryReceived | zranění, vážnost zranění pro Péči o tělo |
| cinnosti | rozhodovani | M06.OP.SelectIntent, M06.OP.CompleteIntent, M06.OP.CancelIntent | čtení a ukončení aktuálního záměru |
| cinnosti | pohyb | M05.OP.MoveToward, M05.OP.MoveAway, M05.OP.Stop | pohyb k cíli nebo od hrozby |
| cinnosti | potreby | M03.OP.SatisfyNeed, M03.OP.Rest, M03.OP.ReportActivity | uspokojení potřeby, odpočinek, hlášení aktivity |
| cinnosti | korist | M14.EV.CarcassCreated | vznik mrtvoly po ulovení, zdroj pro krmení |
| rozhodovani | pamet | M06.EV.DecisionRecorded | záznam rozhodnutí pro pozdější učení |
| cinnosti | rozhodovani | M06.EV.HuntGivenUp, M06.EV.TargetLost | vzdání honu, ztráta cíle, nastavení pauzy |

### M06.S9 Scénáře

Scénář vlk loví jelena je celý v CROSS X9 jako kroky SCN.WD.01 až SCN.WD.02; M06 ho používá jako svůj hlavní test. Odkazy:

- SCNREF.SCN.WD.01 (start: hlad vlka, jelen se pase)
- SCNREF.SCN.WD.03 (rozhodnutí vlka v M06, vrstvy L1 a L2 neplatí, L3 vybere Hunt)
- SCNREF.SCN.WD.04 (hledání, kořist není vnímána, smysly společně)
- SCNREF.SCN.WD.05 (kořist vnímána, vyhodnocení cíle bez rizika)
- SCNREF.SCN.WD.06 (přiblížení a plížení, fáze podezření jelena)
- SCNREF.SCN.WD.07 (větev A: ztráta kořisti při plížení, vzdání, pauza 600 s)
- SCNREF.SCN.WD.08 (větev B: jelen Detected, L1 Escape, útěk do 30 m)
- SCNREF.SCN.WD.09 (výpad, událost boje, kořist zabita nebo uteče živá)
- SCNREF.SCN.WD.10 (útěk živé kořisti do Stíhání, podmínky vzdání, Caught do Boje)
- SCNREF.SCN.WD.13 (boj z Rest, spící oběť, přerušení Rest)
- SCNREF.SCN.WD.14 (zranění z boje, nejdřív přežít, potom léčit, Péče o tělo)
- SCNREF.SCN.WD.11 (zpracování kořisti, krmení, pokles hladu, mrtvola)
- SCNREF.SCN.WD.12 (důsledky: únava, L2 vynucený Rest, návrat do M06)
- SCNREF.SCN.WD.02 (strana jelena, jeho klíče a OPEN.09)

Vlastní test M06 (vstup a očekávaný výsledek): vstup je vlk s naléhavostí hladu 0,8, jelen vnímán na 50 m, M04.AwarenessPhase vlka je Calm, M03.FatigueStage je Rested, pauza po honu neplatí, kandidáti jsou Hunt na jelena a Drink na vodu na 10 m. Očekávaný výsledek je, že L1 neplatí (žádná Detected), L2 neplatí (Rested), L3 ohodnotí kandidáty, přípustnost projde u obou, Hunt zvítězí podle skóre, záznam rozhodnutí obsahuje oba kandidáty, jejich složky skóre a důvod, proč Drink prohrál, a aktuální záměr je Hunt s cílem jelen. Když se pak jelen ztratí z vnímání při plížení, očekává se vzdání honu, pauza 600 s a záznam rozhodnutí, že Hunt je během pauzy nepřípustný.

### M06.S10 Otevřené body

Povinné OPEN s plnými záznamy: OPEN.01, OPEN.02, OPEN.06, OPEN.08, OPEN.09. Nové OPEN z rozsahu OPEN.11 až OPEN.20. Na OPEN.03 se odkazuje jen přes OPENREF (plný záznam píše CROSS), na OPEN.07 se odkazuje přes OPENREF (vlastní ho M11). Otevřené otázky K01 až K16 z konceptu §8 a povinné OPEN.04, OPEN.05 a OPEN.10 patří do CROSS X11, M06 se jich dotýká jen odkazem v poznámce níže.

- OPENREF.OPEN.01 | note=socialni osa ve v1, samotarsky vlk nebo zuzena osa; plny zaznam v CROSS
- OPENREF.OPEN.02 | note=prah vrstvy L2 vynuceneho Restu, Collapsed nebo FullyExhausted; plny zaznam v CROSS
- OPENREF.OPEN.06 | note=konec Hledani koristi; plny zaznam v CROSS
- OPENREF.OPEN.08 | note=mrtve konce Fight a Osetreni v prehledu chovani; plny zaznam v CROSS
- OPENREF.OPEN.09 | note=jelen ve v1, jen vnimani a utek, nebo i vlastni hlad, zizen a unava; plny zaznam v CROSS
- OPENREF.OPEN.11 | note=sila cinnosti bez potreby; plny zaznam v CROSS
- OPENREF.OPEN.12 | note=dosah vypadku a dostizeni koristi; plny zaznam v CROSS
- OPENREF.OPEN.13 | note=prahove hodnoty nebezpecnosti lovce, tri pasma; plny zaznam v CROSS
- OPENREF.OPEN.14 | note=odlozeny zamer po preruseni vrstvou L1 Escape, rozhodnuto Janem 2026-12-12 (varianta B, utek zamer rusi); plny zaznam v CROSS
- OPENREF.OPEN.15 | note=zpusob zapocteni ceny do skore uzitku; plny zaznam v CROSS
- OPENREF.OPEN.16 | note=rozsah a limit kandidatu ze sveta; plny zaznam v CROSS
- OPENREF.OPEN.17 | note=kadence rozhodovani a spoustace prepoctu; plny zaznam v CROSS
- OPENREF.OPEN.18 | note=uroven aktivity A a sazby unavy pro jednotlive cinnosti; plny zaznam v CROSS
- OPENREF.OPEN.19 | note=doba trvani mrtvoly a prevzeti krmeni jinym vlkem; plny zaznam v CROSS
- OPENREF.OPEN.20 | note=Idle jako cinnost, nebo jen absence zameru; plny zaznam v CROSS

- OPENREF.OPEN.03 | note=vyznam slova Action, premenovani v kodu, v rozhrani a v docs, plny zaznam pise CROSS (viz TERM.Action)
- OPENREF.OPEN.07 | note=pravidla obnoveni cinnosti po boji, vlastni ho M11, M06 se ridi jeho vysledkem

Poznámka k C07: tvrzení v KONCEPT_ORGANISMU.md, že pole prostredky je v prechody.yaml u 28 uzlů, je vůči vstupům nepravdivé. Ověřeno grepem: v mimo-repo/prechody.yaml ani v mimo-repo/situace.yaml není ani jeden výskyt slova prostredky (0 výskytů). Anotace prostředků existují jen v pracovní kopii mimo vstupy. Tento soubor proto žádné tvrzení konceptu o poli prostredky v prechody.yaml nepřebírá za ověřené; prostředky činností jsou zde uvedeny v poli resources u ACTREF v S7. Plný záznam RES.C07 píše CROSS do X10.

Poznámka k ostatním povinným OPEN: OPEN.04 (umístění specifikace v repu) a OPEN.05 (lámání cyklů závislostí) a OPEN.10 (anatomie, šest otázek) a OPEN.K01 až OPEN.K16 (otázky z konceptu §8) patří do CROSS X11; M06 se jich dotýká takto: OPEN.05 se týká M06 jen nepřímo, protože M06 nečte M08, M09 ani M10 povinně; OPEN.10 se týká 4. úrovně činností (akce podle anatomie) a M06 na jeho výsledek čeká; OPEN.K08 (typované kontrakty prostředků) a OPEN.K09 (stav workflow po v1) a OPEN.K10 (rozdíl záměr, workflow, procedura, akce) se týkají M06 přímo a CROSS je má převzít z tohoto souboru.

### M06.S11 Štítek v1

- V1.M06 | v1=partial | items=SelectIntent,EvaluateCandidates,CheckAdmissibility,CheckLayers,ComputeScore,RecordDecision,GetDecisionTrace,StepActivity,EvaluateChase,ReportChaseCaught,ReportChaseFailed,IsHuntPaused,GetProgress,CompleteIntent,CancelIntent,UpdateTarget,WF.Hunt vyrez,WF.Escape pro korist,WF.Rest vynuceny L2,WF.Idle,WF.Feed,ACTREF.Hunt,ACTREF.Escape,ACTREF.Rest,ACTREF.Search,ACTREF.Pursue,ACTREF.Idle,ACTREF.Fight castecne boj o korist,ACTREF.Feed,WF.Feed,DecisionTrace,ThreeLayers,HuntGiveUp varianta A,HuntPause 600 s,SensesTogether

Ve v1 patří: samotářský vlk (OPEN.01, rozhodnuto Janem 2026-12-11); jelen umí utéct, Escape je ve v1 potřeba pro kořist; posouzení nebezpečí při lovu je mimo v1; smysly se vyhodnocují společně a rozhoduje nejsilnější podnět; ztráta kořisti při plížení znamená vzdání s pauzou 600 s; výpad vede do Boje; výsledky ve v1 jsou kořist zabita, nebo kořist uteče živá; utíkající kořist vede do Stíhání; větev kořist není vnímána a Hledání patří do v1; konec Hledání je ve v1 návrat do M06 (OPEN.06); záznam rozhodnutí je ve v1; tři vrstvy L1, L2 a L3 platí ve v1, práh L2 je FullyExhausted (OPEN.02, rozhodnuto Janem 2026-12-11); vynucený Rest (L2) je ve v1, běžný Rest podle užitku je ve v1 (OPEN.09, rozhodnuto Janem 2026-12-11); boj o kořist uvnitř WF.Hunt je ve v1, obecný boj Fight mimo lov je později; hlad ve v1 klesá krmením z mrtvoly, ne ulovením; krmení je ve v1 součástí lovu přes WF.Feed a mrtvola přetrvává jako zdroj (doba trvání mrtvoly je OPEN.19).

Ve v1 dále: Eat a Drink (OPEN.09, rozhodnuto Janem 2026-12-11, jelen se pase, pije a odpočívá). Mimo v1 (později): Sleep jako samostatný workflow, SeekFood, SeekWater, Explore, Groom a Treat, Migrate, Play, Learn, SocialContact, Reproduce, Hide, obecný Fight mimo lov, hodnocení nebezpečnosti, stopování a číhání jako samostatné kroky, zábava a učení jako spouštěče lovu, Péče o tělo jako potřeba, hledání nejbezpečnějšího místa, zúžená sociální osa (OPEN.01), kontrola dostupnosti prostředků CheckMeansAvailability, budoucí hodnota jako plánovací vrstva. Nic z toho není odloženo mlčky; každá položka má štítek později a plný kontrakt v S6 nebo S7.

Štítky po položkách (návrh OPEN.67): každá položka modelu s vlastním štítkem v1.
- V1.M06.01 | item=KEY.rozhodovani.current_action | v1=v1
- V1.M06.02 | item=KEY.rozhodovani.current_target | v1=v1
- V1.M06.03 | item=KEY.rozhodovani.score_at_selection | v1=v1
- V1.M06.04 | item=KEY.rozhodovani.action_started_tick | v1=v1
- V1.M06.05 | item=KEY.rozhodovani.planned_ticks | v1=v1
- V1.M06.06 | item=KEY.rozhodovani.action_interruptible | v1=v1
- V1.M06.07 | item=KEY.rozhodovani.deferred_action | v1=v1
- V1.M06.08 | item=KEY.rozhodovani.deferred_target | v1=v1
- V1.M06.09 | item=KEY.rozhodovani.deferred_score | v1=v1
- V1.M06.10 | item=KEY.rozhodovani.last_decision_tick | v1=v1
- V1.M06.11 | item=KEY.rozhodovani.decision_trace | v1=v1
- V1.M06.12 | item=KEY.rozhodovani.workflow_step | v1=v1
- V1.M06.13 | item=KEY.rozhodovani.current_workflow | v1=v1
- V1.M06.14 | item=KEY.cinnosti.action_outcome | v1=v1
- V1.M06.15 | item=KEY.cinnosti.action_arrived | v1=v1
- V1.M06.16 | item=KEY.cinnosti.action_elapsed_ticks | v1=v1
- V1.M06.17 | item=KEY.cinnosti.hunt_pause_until_tick | v1=v1
- V1.M06.18 | item=KEY.cinnosti.chase_started_tick | v1=v1
- V1.M06.19 | item=M06.OP.EvaluateCandidates | v1=v1
- V1.M06.20 | item=M06.OP.SelectIntent | v1=v1
- V1.M06.21 | item=M06.OP.CompleteIntent | v1=v1
- V1.M06.22 | item=M06.OP.CancelIntent | v1=v1
- V1.M06.23 | item=M06.OP.UpdateTarget | v1=v1
- V1.M06.24 | item=M06.OP.StepActivity | v1=v1
- V1.M06.25 | item=M06.OP.EvaluateChase | v1=v1
- V1.M06.26 | item=M06.OP.ReportChaseCaught | v1=v1
- V1.M06.27 | item=M06.OP.ReportChaseFailed | v1=v1
- V1.M06.28 | item=M06.OP.IsHuntPaused | v1=v1
- V1.M06.29 | item=M06.OP.GetProgress | v1=v1
- V1.M06.30 | item=M06.OP.CheckAdmissibility | v1=v1
- V1.M06.31 | item=M06.OP.CheckLayers | v1=v1
- V1.M06.32 | item=M06.OP.ComputeScore | v1=v1
- V1.M06.33 | item=M06.OP.RecordDecision | v1=v1
- V1.M06.34 | item=M06.OP.GetCurrentIntent | v1=v1
- V1.M06.35 | item=M06.OP.ApplyActivityEffect | v1=v1
- V1.M06.36 | item=M06.OP.GetDecisionTrace | v1=v1
- V1.M06.37 | item=M06.OP.CheckMeansAvailability | v1=pozdeji
- V1.M06.38 | item=M06.EV.IntentSelected | v1=v1
- V1.M06.39 | item=M06.EV.IntentInterrupted | v1=v1
- V1.M06.40 | item=M06.EV.IntentCompleted | v1=v1
- V1.M06.41 | item=M06.EV.HuntGivenUp | v1=v1
- V1.M06.42 | item=M06.EV.HuntPaused | v1=v1
- V1.M06.43 | item=M06.EV.TargetLost | v1=v1
- V1.M06.44 | item=M06.EV.ForcedRestTriggered | v1=v1
- V1.M06.45 | item=M06.EV.DecisionRecorded | v1=v1
