# Inventář parametrů Organismu

Export z Google tabulky ECSS prototyp (https://docs.google.com/spreadsheets/d/10j0hx3F79SX-jYb-T6ZS_WJwA2YsduYU87X956t7kDQ/edit), listy Parametry organismu a Parametry souhrn, datum exportu 2026-12-15. Tabulka zůstává pracovní, tento dokument je verzovaná kopie v repu. Strojově čitelná podoba se všemi sloupci je v [inventar-parametru.csv](inventar-parametru.csv).

Umístění v `ecss/` vedle uceleného konceptu a studie využití ECSS v Organismu: inventář vznikl z převodníku a studie, vlastní ho oblast ECSS, Organismus ho čte přes adaptér.

Celkem 104 skupin parametrů seskupených podle bloků M01 až M20, společných definic a návrhů studie ECSS. Každý řádek vyjmenovává konkrétní parametry, jednotku nebo typ, úroveň definice, zdroj hodnoty, stav a poznámku, co je, co chybí a co rozšířit.

Stav skupin: návrh 34, návrh/chybí 33, existuje 15, částečně 17, chybí 4, chybí/návrh 1.

Oproti exportu z tabulky je repo upravené podle stavu kódu (commit a3e2b5c): řádky Provenience a verze a Návrh 7 a 12 a body 5 a 10 souhrnu, stav dvou skupin návrh na částečně. Tabulku je potřeba srovnat s repem.

## Souhrn podle bloků

| Blok | Počet skupin | Stav v kódu | Co nejvíc chybí / rozšířit |
| --- | --- | --- | --- |
| M01 Identita | 2 | existuje částečně | EntityId, LifeStage, stárnutí, katalog štítků |
| M02 Tělo a atributy | 4 | existuje, anatomie částí chybí | části těla, úchop, růst/dimorfismus, genetika atributů |
| M03 Potřeby a výživa | 8 | existuje částečně | Péče o tělo, Teplo, sazby Safety/SocialContact, důsledky hladovění/obezity, kalibrace žaludku |
| M04 Vnímání | 3 | existuje | seznamy whitelist/blacklist, vítr/světlo, individuální dosahy, bezpečná vzdálenost vs zrak |
| M05 Pohyb | 3 | pozemní existuje | let a plavání, šplhání/skoky, modifikátory zranění a nákladu |
| M06 Rozhodování a činnosti | 9 | existuje částečně | slot v OrganismDefinition, činnosti později, prostředky úrovní 3-4, prahy nebezpečnosti, násobiče M07-M10, placeholder boj |
| M07 Preference a rozvrh | 4 | kód neexistuje, návrh | katalogy domén/návyků, druhová okna bdělosti, neofobie, averze po otravě |
| M08 Paměť | 2 | kód neexistuje, návrh | kapacity a zapomínání kalibrace, poloha místa, relevance pro M06 |
| M09 Sociální vazby | 2 | kód neexistuje | sociálnost druhu, role, vzorce soudržnosti, přírůstky a úbytek vztahů |
| M10 Psychika | 3 | kód neexistuje, návrh | seznam rysů, faktory nálady, převod rysů/emocí na M06, duševní zdraví |
| M11 Boj | 9 | kód neexistuje, návrh | anatomie, převod zbraní ECSS na čísla, katalog zranitelností, situační bonusy, hranice útěku |
| M12 Vitalita a zdraví | 5 | kód neexistuje, návrh | životy zvířat, katalog zranění/nemocí, závažnost, léčba, postihy podvýživy/obezity |
| M13 Rozmnožování | 2 | kód neexistuje, návrh | druhové hodnoty, sezóna, péče, postihy březosti, dědičnost |
| M14 Kořist | 2 | mrtvola ve světě částečně | kažení, LootProfile části těla, katalog materiálů |
| M15 Lidské schopnosti | 4 | kód neexistuje, návrh | katalog dovedností/povolání, škála a křivka růstu, ceny učení/práce, znalosti |
| M16 Magie | 3 | kód neexistuje, návrh | katalog kouzel, zdroj many, účinky, odolnost/přetížení pravidla |
| M17 Inventář | 4 | kód neexistuje, návrh | typy slotů dle anatomie, nosnost vzorec, držený nástroj, světové objekty |
| M18 Historie | 2 | kód neexistuje, návrh | detail záznamů, kapacita/retence, vazba na paměť |
| M19 Ochočení | 3 | kód neexistuje, návrh | převod DD, přírůstek za péči, definice péče, hodnoty hrany pán, výcvik |
| M20 Chov | 3 | kód neexistuje, návrh | hodnoty profilu, katalog produktů, úkoly péče, dědičnost/plemena |
| Společné | 15 | částečně | genetika a dědičnost, semeno jedince, presety a odchylky, anatomie, Inteligence/autonomie, provenience |
| Studie ECSS | 12 | návrhy | 12 návrhů co přidat do Organismu z převodníku seřazených podle přínosu |

## Nejdůležitější chybějící a rozšiřující body

1. Anatomie částí těla a úchop v ECSS i kódu - blokuje zbraně, zranění, nástroje, inventář
2. Plné generované presety druhů z katalogu místo ručních hodnot a sloty M06-M20 v OrganismDefinition
3. Generování jedince z indexu a rozsahů, semeno, genetika a dědičnost
4. Pohyb v prostředích let a plavání do M05/M06
5. Dílčí parametry Inteligence a autonomie pro rozhodování, náhled stupně Inteligence zvířat už dává 1 (Q4)
6. Katalogy: zranitelnosti, zranění, nemoci, dovednosti, povolání, kouzla, rysy, domény preferencí, role, produkty
7. Validace lapsů jako brána generování: výživa, bezpečná vzdálenost vs zrak, pořadí rychlostí
8. Kalibrace: hodnoty a kotvy ECSS pracovní, lapsy žaludku a bezpečné vzdálenosti, rozptyly 40-50 bodů
9. Moduly M07-M20 nemají kód, checklisty pole definice/genetiky/instance neodsouhlasené
10. Evidované odchylky a provenience; verze a otisk vstupů už nese výstup ECSS i hlavička generovaného presetu, v Organismu chybí debug výstup a provenience jedince

## M01 (2 skupin)

| Celek | Podcelek | Parametr / parametry | Jednotka / typ | Úroveň definice | Zdroj hodnoty | Stav | Co je, co chybí, co rozšířit |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Identita | Druh | přítomnost modulu identita (povinný); SpeciesId; Name; OrganismTags; Danger; LifespanDays; Rarity; TrophicLevel | bool; string snake_case; enum; dny; stupeň 1-4 | druh | katalog ECSS / konfigurace | existuje | Je v kódu. Chybí katalog štítků a mapování Resources Role, konečné hodnoty Danger. Rozšířit o štítky chovný/magický a taxonomii jen pokud bude potřeba (vědomě se neukládá). |
| Identita | Jedinec | name; sex; age_days; EntityId; LifeStage | string; enum; dny; id; enum fáze | jedinec/instance | konfigurace | částečně | Jméno, pohlaví, věk existují. Chybí EntityId v IIdentity, LifeStage, stárnutí a kontrola překročení LifespanDays. Genetická korekce identity je prázdný slot. |

## M02 (4 skupin)

| Celek | Podcelek | Parametr / parametry | Jednotka / typ | Úroveň definice | Zdroj hodnoty | Stav | Co je, co chybí, co rozšířit |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Anatomie | Druh a jedinec | přítomnost modulu; HeightM/LengthM; HeightMMin/Max; MassKgMin/Max; height_m; length_m; mass_kg; SizeClass | m; kg; enum A0-E | druh/jedinec | katalog ECSS / převodník / výpočet | existuje | Rozměry a hmotnost existují, SizeClass se počítá. Chybí typická hmotnost druhu, rozsah délky, šířka těla, růst a dimorfismus. |
| Anatomie | Části těla | části těla: typ, počet, funkce, vitalita, obrana; úchop (plný/částečný/zobák/chapadlo/chobot/žádný); počet částí schopných úchopu; volné části | struktura; enum; počet | druh/instance | katalog ECSS | chybí | Největší mezera anatomie. Potřebné pro zbraně, zranění, použitelnost nástrojů, inventář. Studie: anatomie částí těla do M02 jako podklad zdraví a boje, nejdřív v tabulce Anatomie a rozsahy, pak kód 1C. |
| Atributy | Druh a jedinec | přítomnost modulu (povinný); AttributeSet; strength, dexterity, toughness, intelligence, charisma, appearance (baseline druhu + hodnota jedince); Endurance | stupeň 1-32 (Inteligence 0-32) | druh/jedinec | převodník / konfigurace | existuje | Existuje vč. bonusové tabulky -10 až +10. Chybí genetické odchylky, trénink a růst. Stupně jsou jen náhled z ECSS, ne závazná škála; zvíře Inteligence výchoze 1, bez mozku 0, výjimka delfín 8. |
| Atributy | Odvozené | bonus atributu; efektivní bonus po postihu únavy; vytrvalost jedince; nosnost (počítá M17) | int | jedinec/instance | výpočet | částečně | Bonus a vytrvalost existují. Efektivní bonus skládá fasáda, není v IAttributes. |

## M03 (8 skupin)

| Celek | Podcelek | Parametr / parametry | Jednotka / typ | Úroveň definice | Zdroj hodnoty | Stav | Co je, co chybí, co rozšířit |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Potřeby | Profil druhu | aktivace, Importance, Sensitivity pro Hunger, Thirst, Fatigue, Safety, SocialContact | bool; double >=0 | druh | konfigurace | existuje | Existuje. Chybí potřeba Péče o tělo vč. hygieny (rozhodnutá po v1) a Teplo/chlad (rezervovaná). |
| Potřeby | Sazby | ReferenceHumanHunger/ThirstHours; hunger/thirstTimeMultiplier; BaseHunger/ThirstRate; ActivityHunger/ThirstRate | hodiny; násobek; body/h | druh | konfigurace / převodník / výpočet | částečně | Základní sazby existují. Rozdělení na základ a aktivitu čeká na rozhodnutí. |
| Potřeby | Únava a spánek | FatigueRates Rest/Walk/HeavyWork/Trot/Run/Sprint/MentalWork; NightWakeRate/Mult; FullSleepBaseHours; RestEffectFactor; SprintSecondsPerPoint; SprintRecoverySeconds | body/h; hodiny; s | druh | konfigurace / katalog ECSS | částečně | Většina existuje. MentalWork přesné číslo neodsouhlasené, hodiny spánku zvířat v datech chybí. |
| Potřeby | Pásma a stav | Hunger/ThirstLevelThresholds; Safety/SocialContact Growth/DecayRate; hunger, thirst, fatigue_points, shadow_fatigue_points, sprint_stamina, safety, social_contact, activity_level/kind, is_night, is_sprinting, last_update_tick, kritické hodiny/dny | body 0-100; tiky | druh/instance | konfigurace / výpočet | částečně | Stav a pásma existují. Chybí čísla růstu/úbytku Safety a SocialContact. |
| Potřeby | Odvozené | Hunger/ThirstLevel; FatigueStage; naléhavost; postih z únavy; SprintStaminaMax; FastestAllowedMovement | enum; 0-1; int | instance | výpočet | existuje | Existuje. |
| Výživa | Druh | přítomnost modulu vyziva; DietType; DailyEnergyNeedKJ; DailyWaterNeedMl; StomachCapacityKJ; EnergyStoreDays/MinDays/MaxDays; StomachEmptyingHours; IntakeRateKJPerHour | kJ/den; ml/den; kJ; dny; h; kJ/h | druh | katalog ECSS / převodník | existuje | Existuje. EnergyStoreMaxDays se v kódu nečte. Laps: kapacita žaludku pod denní potřebou u části druhů, doladit kalibraci. |
| Výživa | Stav a odvozené | stomach_kj/kg; energy_store_kj; digestion_updated_tick; vzorek rezervy před 24 h; Bref, start rezervy, průtok trávení; signál hladu; StomachPoints; IsStarving, IsReserveDeclining | kJ; kg; body 0-100; bool | instance/druh | výpočet | existuje | Existuje. Chybí důsledky hladovění a obezity (zdravotní řez), vzorec rezervy z velikosti a Odolnosti R5-53. |
| Výživa | Potrava a pití | energyKJPer100g; massKg; waterFraction; volumeMl | kJ/100g; kg; podíl; ml | prostředí | konfigurace | existuje | Existuje vč. převodu bez modulu vyziva. |

## M04 (3 skupin)

| Celek | Podcelek | Parametr / parametry | Jednotka / typ | Úroveň definice | Zdroj hodnoty | Stav | Co je, co chybí, co rozšířit |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Vnímání | Vstupy a výstupy druhu | VisionRangeM; VisionAngleDeg; Hearing/SmellInputRadiusM; Sound/SmellOutputRadiusM; VisibilityBase; PassiveAwarenessPercent; ActiveAwarenessBonusPercent | m; stupeň; násobek; % | druh | převodník / katalog ECSS / konfigurace | existuje | Existuje. VisibilityBase ruční, ne vzorec z anatomie. Laps: bezpečná vzdálenost útěku pod dosahem zraku, sladit herní poloměry s biologickou škálou. |
| Vnímání | Prahy a dynamika | Suspicious/Detected/DetectedReturn/SuspiciousReturnThreshold; Fill/DecayRatePerSecond; Blacklist/Unlisted/WhitelistListMultiplier; DefaultWhitelist/Blacklist | body 0-100; body/s; násobek; pravidla | druh | konfigurace | částečně | Prahy a dynamika existují. Seznamy druhů jsou návrh, referenční vlk má seznamy částečně prázdné. |
| Vnímání | Stav a podnět | suspicion; is_active_sensing; last_update_tick_vnimani; whitelist/blacklist_overrides; interest_list; suspicion_source; perceived; AwarenessPhase; RelationKind; vzdálenost, směr, kontext cíle, síla/smysl/zdroj podnětu | body; bool; seznamy; enum | instance/prostředí | výpočet / konfigurace | existuje | Existuje. Chybí směr ve suspicion_source, individuální korekce dosahů, vítr a světlo, násobiče činnosti per druh. |

## M05 (3 skupin)

| Celek | Podcelek | Parametr / parametry | Jednotka / typ | Úroveň definice | Zdroj hodnoty | Stav | Co je, co chybí, co rozšířit |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Pohyb | Druh | přítomnost modulu; MovementGroup; BaseMobility; Sneak/Walk/RunSpeedMS; Sprint/Trot/CrawlSpeedMult; AvailableModes | m/s; násobek; množina režimů | druh | katalog ECSS / převodník / konfigurace | částečně | Pozemní rychlosti existují. MovementGroup, BaseMobility, Crawl a AvailableModes jsou pracovní/návrh. |
| Pohyb | Prostředí pohybu | let: rychlost letu cruise/max; plavání: rychlost cruise/max; šplhání, skoky, manévrování; neaplikovatelné prostředí = prázdné, ne nula | m/s | druh | katalog ECSS | chybí | Chybí v kódu, MovementMode zná jen pozemní způsoby. ECSS má pozemní pohyb, let a plavání jako samostatné vlastnosti. Studie návrh 6: let a plavání do M05 a M06. |
| Pohyb | Stav a odvozené | position_x/z; heading; movement_mode; move_target; režim útěku; sprintová relace; HeadingDegrees; povolené režimy; stupeň pohyblivosti P/P_ref; násobič k; efektivní rychlost; krok za tik; průchodnost terénu; fleeHorizon | m; enum; násobek | instance/prostředí | výpočet / konfigurace | částečně | Existuje. Chybí výška terénu jako klíč, modifikátor zranění M12 a nákladu M17, hledání trasy. |

## M06 (9 skupin)

| Celek | Podcelek | Parametr / parametry | Jednotka / typ | Úroveň definice | Zdroj hodnoty | Stav | Co je, co chybí, co rozšířit |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Rozhodování | Konfigurace | sada činností; HalfDistanceM; cost_weight_time/fatigue/material; flee_safe_distance_m; flee_trigger_distance_m; treat_unlisted_as_threat; hunt_give_up_fatigue_stage; stomach_resume_fraction; min_meal_hours | m; váhy; bool; podíl; h | druh | konfigurace / převodník / katalog ECSS | existuje | Existuje, ale konfigurace M06 nemá slot v OrganismDefinition. Bezpečné vzdálenosti rozhodnuté: laň 30, zajíc 20, vlk 30, člověk 35, skřet 30 m. |
| Rozhodování | Parametry | decision_cadence_s; decision_phase_ticks; threat_urgency_floor; no_need_strength; commitment_ticks; max kandidátů 16; default_instinct_weight | s; tiky; 0-1 | druh/instance | konfigurace / katalog ECSS | částečně | Kromě váhy instinktu existuje. InstinctProfile není definovaný, násobič kandidáta pevně 1. |
| Katalog činností | Definice činnosti | ActivityId; Need; Trigger+TriggerSource; WorkflowId; TargetKind; Resource; TargetEntityKind; cost_time/fatigue/material; TargetValue; PlannedTicks; Interruptible; NeedCurve; ContinuationCostFactor; RequiresStomachSpace | id; enum; 0-1; tiky; bool | druh | konfigurace | existuje | Katalog v1: Hunt, Eat, Drink, Escape, Rest, Search, Pursue, Feed, Fight, Idle. Chybí prostředky v plném tvaru znalost/nástroj/materiál/práce a úrovně 3-4, spouštěče honu zábava/učení. |
| Katalog činností | Činnosti později | Sleep, SeekFood/Water, Explore, Groom, Treat, Migrate, Play, Learn, SocialContact, Reproduce, Hide vč. workflow, cen, důsledků CONS.*, přípustnosti | definice činnosti | druh | konfigurace | návrh | Ve specifikaci popsané, v katalogu kódu nejsou. |
| Činnosti | Konfigurace | ExecutedActivities; arrival_tolerance_m; eat/drink/feed_effect_points_per_game_hour; rest_complete_stage; feeding/moving_activity_level; travel/escape_mode | m; body/h; enum; 0-1 | druh | konfigurace / převodník / katalog ECSS | existuje | Existuje, kalibrace pracovní. Úrovně aktivity ostatních činností chybí. |
| Činnosti | Hon | hunt_pause_ticks; hunt_max_chase_ticks; search_limit_ticks; stalk_max_ticks; hunt_approach_max_ticks; stalk_sneak_distance_m; lunge_range_m; catch_range_m; prey_flee_speed_threshold_ms; režimy fází honu | tiky; m; m/s | druh | konfigurace / převodník | existuje | Existuje. Otevřené: hodiny plížení se při návratu do pásma nenulují, vztah vzdáleností k dosahu smyslů kořisti. |
| Činnosti | Hon: chybějící | prahy nebezpečnosti lovce a kořisti (3 pásma); výběr kořisti; treat_duration_s | prahy; pravidla; s | druh | katalog ECSS / konfigurace | chybí | OPEN.13, v1 nebezpečnost přeskakuje. |
| Rozhodování | Stav a vstupy | BehaviorState: current/deferred action, target, score, workflow/krok; trace kandidátů; ActivitiesState outcome/elapsed/chase/stalk/pause; vstupy M03/M04/M05; WorldQuery zdroje a entity; mrtvola | id; skóre; tiky; záznamy světa | instance/prostředí | výpočet | existuje | Existuje. Doba trvání mrtvoly OPEN.19 chybí, rozsah WorldQuery OPEN.16. |
| Rozhodování | Přípustnost a násobiče | dieta a přípustnost potravy; dostupnost prostředků; váha preference, nebdělost, vzpomínky, emoce, skupinový kontext; události boje/zranění/inventáře/mrtvoly | bool+důvod; násobiče; události | druh/jedinec | katalog ECSS / výpočet | návrh/chybí | Dieta/predátor kontroly odložené, násobiče M07-M10 pevně 1, placeholder boj řezu 6 neimplementovaný. |

## M07 (4 skupin)

| Celek | Podcelek | Parametr / parametry | Jednotka / typ | Úroveň definice | Zdroj hodnoty | Stav | Co je, co chybí, co rozšířit |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Preference | Definice a záznam | vrstvy druh/genetika/zkušenost a váhy; PreferenceEntry domain/target/feature/context/hodnota/zdroj/jistota; activity_weight_per_point/clamp | skóre; jistota 0-1; násobič | druh/jedinec | katalog ECSS / konfigurace | návrh | Kód M07 neexistuje. Chybí katalog domén (známá jen Social), rozsah hodnoty, druhová sada preferencí. |
| Preference | Potrava | toxicity_limit; dieta; hunger_overrides_preference_urgency; unknown_food_score; FoodCandidate vč. FoodKind, toxicita, známé/odmítnuté | podíl; enum; skóre | druh/prostředí | katalog ECSS / konfigurace | návrh | Dieta duplicitně vůči M03. Neofobie/neofilie OPEN.22, výčet FoodKind nevypsaný, naučené odmítnutí po otravě chybí. |
| Preference | Návyky a domov | HabitEntry kind/homeSite/start/end/repetitions/strength; repetitions_for_full_strength; home_site; elimination_distance_from_home_m; acquired_preferences, habit_state | hodiny; síla 0-1; m | jedinec/druh | katalog ECSS / konfigurace | návrh | Chybí katalog návyků, pole HomeSite, skupinové HomeSite. |
| Rozvrh | Druh a parametry | awake_windows; circadian profile; hranice daypart; sleeps_per_day/when_tired; sleep_duration_min/max_hours; hours_without_sleep_for_walk; inactive_value_factor; kadence | hodiny 0-24; počet; násobek | druh | katalog ECSS / konfigurace | návrh | Kód neexistuje. Druhová okna vlka/jelena otevřená, sezónní posun a měsíční světlo chybí. |

## M08 (2 skupin)

| Celek | Podcelek | Parametr / parametry | Jednotka / typ | Úroveň definice | Zdroj hodnoty | Stav | Co je, co chybí, co rozšířit |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Paměť | Definice druhu | short/long_term_capacity; decay per game hour; strong_memory_decay_factor; forgetting_threshold; long_term_promotion_strength; capacity_per_intelligence_bonus_point; genetic_capacity_bonus | počet; síla 0-100; násobič | druh/jedinec | převodník / konfigurace | návrh | Kód neexistuje, čísla pracovní OPEN.25. Genetický bonus nenapojený na ECSS rozsah. |
| Paměť | Záznamy | MemoryRecord kind/subject/source/strength/tick/místo; katalog druhů place_water/food/danger/shelter, attack, ally, injury; LearnedResponse; AcquiredTraitDelta; stav seznamů | id; síla 0-100; síla 0-1 | jedinec/instance | konfigurace / výpočet | návrh | Chybí pole polohy místa, relevance pro M06, zda vzpomínky na jedince, síla z emoce/vztahu. Evidence delta duplicitně v M10. |

## M09 (2 skupin)

| Celek | Podcelek | Parametr / parametry | Jednotka / typ | Úroveň definice | Zdroj hodnoty | Stav | Co je, co chybí, co rozšířit |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Sociální vazby | Definice druhu | sociálnost samotář/stádní/smečkový; typ a velikost skupiny; relationship/hierarchy/conflict score min-max; bond affection/trust threshold | enum; počet; skóre 0-100 | druh | katalog ECSS / konfigurace | chybí/návrh | Kód neexistuje. Sociální osa OPEN.01 chybí, prahy vazby nerozhodnuté. |
| Sociální vazby | Vztah a skupina | RelationshipState target/bondTypes/affection/trust/fear/conflict; katalog typů vazby; Conflict typ/fáze/intenzita/příčina; GroupMembership group/role; HierarchyScores; SharedAlarm; HerdCohesion; GroupDanger | skóre 0-100; id; m | jedinec/prostředí | konfigurace / výpočet | návrh | Chybí počáteční skóre, katalog rolí, vzorce soudržnosti a nebezpečnosti, přírůstky z interakcí, úbytek v čase. |

## M10 (3 skupin)

| Celek | Podcelek | Parametr / parametry | Jednotka / typ | Úroveň definice | Zdroj hodnoty | Stav | Co je, co chybí, co rozšířit |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Povaha a rysy | Definice druhu | katalog 12 rysů; vrozená hodnota rysu druhu; genetická korekce; trait_min/max; AcquiredTraitDelta; temperament; EventReactionProfile | 0-100; delta; štítek; váhy | druh/jedinec | katalog ECSS / převodník / konfigurace | návrh | Kód neexistuje. Seznam rysů nevypsaný, katalog temperamentů chybí, převod rysu na násobič M06 nedefinovaný. |
| Emoce a nálada | Definice a parametry | simulované kategorie emocí (8); emotion decay; EmotionalState; MoodFactorProfile/Instance; mood/stress rate; stress z nálady/strachu; prahy štítku nálady; stav mood Happiness/Stress | intenzita 0-100; -100 až 100 | druh/jedinec/instance | katalog ECSS / konfigurace | návrh | Chybí katalog faktorů nálady, napojení vstupů hlad/žízeň/bezpečí, síla emoce z události. |
| Přesvědčení a psychika | Parametry | conviction_active/default; hranice pásem; conviction; kadence; MentalHealthState, práh stresu, BreakdownType | -100 až 100; bool | druh/instance | katalog ECSS / konfigurace | návrh/chybí | Zda zvěř přesvědčení zapojuje OPEN.29, duševní zdraví jen slot OPEN.30. |

## M11 (9 skupin)

| Celek | Podcelek | Parametr / parametry | Jednotka / typ | Úroveň definice | Zdroj hodnoty | Stav | Co je, co chybí, co rozšířit |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Boj | Druhová definice | přítomnost modulu; combat_inclination (bojový duch); hranice útěku z morálky/zranění; id přirozené zbraně; DefaultArmorQuality | body 0-100; práh; id | druh | katalog ECSS / převodník | návrh/chybí | Kód M11 neexistuje, jen událost CombatStarted a činnost Fight v M06. Hranice útěku OPEN.32 chybí. |
| Zranitelnost | Profil a katalog | množina kódů A-P; násobič zranění per kód; příznak Plus; kódy dovolující Plus C,D,H,P; presety zvíře/humanoid | kódy; násobek; bool | druh | katalog ECSS / konfigurace | návrh | Katalog zranitelností a vazba typů poškození zbraní na kódy chybí. |
| Boj | Genetika a stav | Attack/DefenseBonus; combat_weapon/armor_quality/state/round/opponent_id/situational_modifier; source; outcome; damage_total | body; id; enum; int | jedinec/instance | převodník / konfigurace / výpočet | návrh | Situační hodnoty OPEN.31 chybí. |
| Boj | Pravidla kola | délka kola 1-2 herní s; proudy hodů; semeno hodu; bonusy překvapení a prostředí; únava z boje; vzorec statistického boje mimo dohled; tahový režim | s; body; seed | prostředí/instance | konfigurace / chybí | návrh/chybí | Vzorec mimo dohled a únava z boje chybí. |
| Boj | Čísla souboje | vstupy Síla/Obratnost a postihy únavy; strach/morálka; AttackNumber; Offense; DefenseNumber; iniciativa; hody k6; potenciální a výsledné zranění; kód útoku a Plus; zasažená část těla | body; kód; id části | jedinec/instance | převodník / výpočet | návrh | Vstupy atributů existují, zbytek návrh. Zasažená část těla vyžaduje anatomii. |
| Vrozené zbraně | Seznam a parametry | drápy, zuby, zobák, rohy, kopyta, ocas, žihadlo, chapadla, jed; část těla, typ, počet, funkce; typ poškození; dosah; rychlost útoku; síla skusu; útočné/obranné číslo a útočnost; omezení zraněním části | id; m; body/N | druh/instance | katalog ECSS / převodník | návrh/chybí | Koncept zbraní ZBR-01, ZBR-04. Převod z ECSS na čísla M11 chybí, anatomie chybí. |
| Vrozená obrana | Parametry | kůže, srst, krunýř; kvalita a obranné číslo | typy; body | druh | katalog ECSS / převodník | návrh/chybí | ZBR-05, vztah ke combat_armor_quality neurčen. |
| Nástroje jako zbraně | Katalog předmětu | id/typ nůž, meč, kopí, sekera, luk, prak, hůl, štít; typ úchopu; počet částí; hmotnost; délka/dosah; typ poškození; požadovaná Síla/Obratnost; minimální velikost; práh používání nástrojů; typ dovednosti; postih bez dovednosti; čísla zbraně; kvalita zbroje/štítu | kg; m; stupeň; skóre 0-1000; body | prostředí | konfigurace | návrh/chybí | Požadavky jako data ZBR-02, měkký práh dovednosti ZBR-03. Katalog hodnot a velikost postihu chybí. |
| Použitelnost nástroje | Profil tvora a výsledek | typy a počet úchopů; volné části; hmotnost, rozměry, SizeClass; dílčí parametry používání nástrojů a řešení problémů; úroveň dovednosti; znalost; použitelnost bool+postih; zvolená zbraň kola | počet; kg; m; skóre 0-1000 | druh/jedinec/instance | katalog ECSS / výpočet | návrh/chybí | Porovnání požadavků s profilem, ne seznam povolených druhů. Anatomie úchopu chybí, hmotnost a rozměry existují. |

## M12 (5 skupin)

| Celek | Podcelek | Parametr / parametry | Jednotka / typ | Úroveň definice | Zdroj hodnoty | Stav | Co je, co chybí, co rozšířit |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Zdraví | Moduly a životy | přítomnost uroven_vitalita a zdravi; vitality_level; hit_points_max/current; přírůstek za úroveň; bonusy Odolnosti a magie; životy zvířat z hmotnosti | úroveň 1-100; životy | druh/jedinec/instance | konfigurace / převodník / výpočet | návrh/chybí | Kód M12 neexistuje. Vzorec životů zvířat a bonusy chybí, zda úroveň i pro zvířata neurčeno. |
| Zdraví | Fáze života | life_stage Embryo až Dead; prahy věku fází; věk; LifespanDays | enum; dny | instance/druh | katalog ECSS / výpočet | návrh/chybí | Prahy fází chybí, stárnutí neběží. |
| Zdraví | Zranění a bolest | injury_list; id/typ zranění; část těla; severity; prahy závažnosti; ApplyDamage vstup; příspěvek k Péči o tělo; pain_level; postihy bolesti; bleeding_rate | enum; body 0-100; životy/h | instance/druh | konfigurace / výpočet / chybí | návrh/chybí | Katalog zranění, stupnice OPEN.33 a anatomie chybí. Zranění samo útěk nespouští. |
| Zdraví | Nemoci a léčení | disease_state a katalog nemocí; healing_remaining_s; doba léčby; metoda léčení; regenerace; vliv dovednosti ošetřujícího | id; herní s; životy/h | instance/druh | konfigurace / chybí | návrh/chybí | Katalog nemocí a doba léčby OPEN.34 chybí. |
| Zdraví | Kolaps, smrt, hladovění | omdlení Collapsed; doba do smrti bez pomoci; death_cause; mrtvý/živý; rezerva EnergyStoreDays/Min/Max; IsStarving; prahy/postihy podvýživy a obezity; smrt vyhladověním; vzorec rezervy | hodiny; enum; dny; kJ | instance/druh | katalog ECSS / výpočet / chybí | částečně | Rezerva a IsStarving existují v M03. Postihy, prahy a vzorec R5-53 chybí. |

## M13 (2 skupin)

| Celek | Podcelek | Parametr / parametry | Jednotka / typ | Úroveň definice | Zdroj hodnoty | Stav | Co je, co chybí, co rozšířit |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Rozmnožování | Druhová definice | přítomnost modulu; typ Sexual/Asexual; mód Oviparous/Viviparous/Ovoviviparous; gestation/incubation days; litter_min/max; maturity_age_days; fertility_by_age; sezóna říje; délka cyklu; rodičovská péče a cena mléka; neplodnost po porodu; doba páření; postihy březosti; pravidla partnera a skupiny | enum; dny; mláďata 1-20; body 0-100 | druh/jedinec | katalog ECSS / konfigurace | návrh/chybí | Kód neexistuje. Hodnoty, sezóna OPEN.36, péče OPEN.37 a postihy chybí. |
| Rozmnožování | Dědičnost a stav | vzorec dědičnosti; mutation_rate; genetický vstup potomka; reproduction/fertility_state; partner_id; is_pregnant; pregnancy/cycle_day; expected_birth_day; offspring_ids; počet potomků; počáteční fáze; vstupy pohlaví/věk/fáze/zdraví/rysy | pravděpodobnost; enum; dny; id | jedinec/instance | chybí / výpočet / konfigurace | návrh/chybí | Dědičnost odložená DEV.77, souvisí s generováním jedince z rozsahů a semene. |

## M14 (2 skupin)

| Celek | Podcelek | Parametr / parametry | Jednotka / typ | Úroveň definice | Zdroj hodnoty | Stav | Co je, co chybí, co rozšířit |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Kořist | Mrtvola | přítomnost modulu; carcass_id/entity/species; state; freshness; damage; created_tick; position; počáteční a zbývající hmota; energie kJ/100g; rádius pachu; příčina smrti | body 0-100; kg; m; tik | instance | výpočet / konfigurace | částečně | V kódu mrtvola jako zdroj světa: RemainingMassKg, energie, pach. Modul M14 neexistuje, vzorec počáteční hmoty chybí. |
| Kořist | Kažení a části | freshness_start; spoilage_rate; carcass_lifetime_s; práh zkažení; part_potential LootProfile; množství, kvalita, obtížnost, dovednost, nástroj, materiál části; strom rozkladu; yield_mass_fraction; odebraná a zbývající hmota částí; vliv dovednosti/nástroje | body/h; s; kg/kusy; podíl | druh/instance | katalog ECSS / konfigurace / chybí | návrh/chybí | OPEN.38 kažení a OPEN.39 obsah profilů chybí, katalog materiálů patří Resources. |

## M15 (4 skupin)

| Celek | Podcelek | Parametr / parametry | Jednotka / typ | Úroveň definice | Zdroj hodnoty | Stav | Co je, co chybí, co rozšířit |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Lidské schopnosti | Moduly a podmínka | přítomnost povolani, dovednosti, znalosti_dialog; práh inteligence | bool; stupeň/skóre | druh | konfigurace / chybí | chybí | Kód neexistuje, práh dostatečné inteligence nedefinovaný. Souvisí s dílčími parametry Inteligence a autonomií. |
| Povolání | Jedinec a katalog | profession_id; katalog povolání a rozsah dovedností; zastupná práce; workplace_id; development_plan | id; seznam | jedinec/prostředí | konfigurace | návrh/chybí | Katalog povolání chybí. |
| Dovednosti | Katalog a jedinec | katalog dovedností; skill_levels; skill_experience; skill_level_max; zkušenost na úroveň; přírůstek za činnost; cena učení/práce čas a únava; required_level; zastropování nástrojem | úroveň; zkušenost; body únavy | jedinec/prostředí | konfigurace / výpočet / chybí | návrh/chybí | OPEN.40 katalog a škála, křivka růstu a ceny chybí. |
| Vlohy a znalosti | Jedinec | aptitudes a rozsah a vliv; knowledge_records téma/id/obsah; known_languages; literacy; dialog_context; vztah k posluchači; paměť jako zdroj; rysy a bonusy; činnosti Learn/Work; recepty a inventář | seznamy; enum; id | jedinec/instance | převodník / konfigurace / výpočet | návrh/chybí | Tvar záznamu znalosti, katalog jazyků a záznamy činností chybí. Inteligence nepřiděluje znalosti. |

## M16 (3 skupin)

| Celek | Podcelek | Parametr / parametry | Jednotka / typ | Úroveň definice | Zdroj hodnoty | Stav | Co je, co chybí, co rozšířit |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Magie | Modul a zásoba | přítomnost modulu; závislosti; kadence; is_magical; mana_max_zaklad a jedince; tabulka many dle povolání/atributu; mana_default_zver; mana; počáteční mana; mana_source; mana_regen_zaklad a jedince | bool; mana 0-100; mana/h; enum | druh/jedinec/instance | konfigurace / výpočet / chybí | návrh/chybí | Kód neexistuje. OPEN.41/42 vlastník a tabulka, hodnoty zdroje many a počáteční mana chybí. ECSS pásmo 801-999 je prostor magie, ne mechanika. |
| Magie | Kouzla | spell_list; vrozená/výchozí kouzla; katalog kouzel id/název; cost_mana; cost_fatigue; doba seslání; materiál; cíl a dosah; účinek; požadovaná dovednost; práh únavy CanCast | mana; body únavy; čas; m | druh/jedinec/instance | konfigurace / chybí | návrh/chybí | Katalog kouzel a definice účinku chybí. |
| Magie | Odolnost a přetížení | magic_resistance_zaklad a jedince; magic_sensitivity; mana_burn; magic_corruption; magický talent genetiky | 0-1; body | druh/jedinec/instance | konfigurace / výpočet / chybí | návrh/chybí | Klíče bez pravidel uplatnění, vzniku a důsledků. |

## M17 (4 skupin)

| Celek | Podcelek | Parametr / parametry | Jednotka / typ | Úroveň definice | Zdroj hodnoty | Stav | Co je, co chybí, co rozšířit |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Inventář | Modul a sloty | přítomnost modulu; závislosti; kadence; slot_count_zaklad a jedince; slots item_ref+amount; max_stack; typ/role slotu | počet slotů 0-100; kusy 1-1000; enum | druh/jedinec/instance | konfigurace / výpočet / chybí | návrh/chybí | Kód neexistuje, jen volitelná závislost v M05. Typy slotů a vazba slotů na anatomii/úchop chybí. |
| Inventář | Nosnost | capacity_per_strength; carrying_capacity_kg; load_kg; obsazené sloty; overload_threshold; pravidlo nad nosnost; násobič rychlosti dle zátěže; práh zákazu sprintu | kg; poměr 0-2; násobič | druh/jedinec/instance | konfigurace / výpočet / chybí | návrh/chybí | Vzorec a křivka násobiče chybí, OPEN.50. |
| Inventář | Vybavení a vlastnictví | equipped_weapon/armor/tool; owner_ref; property_list; dluhy; práh inteligence pro majetek | odkazy; seznam | jedinec/instance | konfigurace / výpočet / chybí | návrh/chybí | Držený nástroj nemá klíč, dluhy mimo organismus, OPEN.44. |
| Inventář | Předmět | item_ref; hmotnost; amount; role prostředku; požadovaná dovednost; požadavky nástroje úchop/části/velikost/Síla/práh/dovednost; kvalita/opotřebení; cena Carry/Give/Store/Trade; události InventoryFull/Overloaded/ItemTransferred | kg; kusy; enum; čas/únava/materiál | prostředí/instance | konfigurace / výpočet / chybí | návrh/chybí | Objekty vlastní svět OPEN.43, typované prostředky OPEN.K08. |

## M18 (2 skupin)

| Celek | Podcelek | Parametr / parametry | Jednotka / typ | Úroveň definice | Zdroj hodnoty | Stav | Co je, co chybí, co rozšířit |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Historie | Modul a rodokmen | přítomnost modulu; závislosti; kadence; generation a generation_base; parent_a/b; children; origin_group; birth_place; čas narození | int; odkazy; čas | druh/jedinec | konfigurace / výpočet / chybí | návrh/chybí | Kód neexistuje. Role rodičů a udržování children neurčené. |
| Historie | Záznamy | life_events append-only; max_life_events; key_event_kinds; record_id, kind, time, place, detail, účastníci; oprávnění zápisu; cause_of_death; čas/místo smrti; occupation_record; odkaz paměti M08; události | počet 0-10000; id; čas | druh/instance | konfigurace / výpočet / chybí | návrh/chybí | OPEN.45 kapacita/retence, OPEN.46 vazba na paměť, detail per druh chybí. |

## M19 (3 skupin)

| Celek | Podcelek | Parametr / parametry | Jednotka / typ | Úroveň definice | Zdroj hodnoty | Stav | Co je, co chybí, co rozšířit |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Ochočení | Modul a obtížnost | přítomnost modulu; závislosti; kadence; taming_difficulty a mapa DD; taming_threshold druh/vlk/pes/jedinec; taming_conditions | enum; postup 0-100; text | druh/jedinec | konfigurace / chybí | návrh | Kód neexistuje. Převod DD Ochočenost OPEN.47, strukturované podmínky chybí. |
| Ochočení | Postup a rozpad | taming_progress; přírůstek za péči a křivka; co je péče a cena; vliv potřeb/zdraví; tamer_ref; tameness_decay_rate a jedince; čas poslední péče | postup 0-100; postup/den; čas | druh/instance | konfigurace / výpočet / chybí | návrh/chybí | Vzorec přírůstku a definice péče chybí, poslední péče se neukládá. |
| Ochočení | Vazba pán a výcvik | hrana pán v M09; náklonnost/důvěra při vzniku; zánik hrany; is_tamed; jeden pán; training_capacity; training_skills; domestikovatelnost ECSS; sociální parametry | skóre; bool; počet; seznam; skóre 0-1000 | jedinec/druh | výpočet / katalog ECSS / převodník | návrh/chybí | Hodnoty hrany a katalog příkazů chybí, E1-26 tvar domestikovatelnosti. |

## M20 (3 skupin)

| Celek | Podcelek | Parametr / parametry | Jednotka / typ | Úroveň definice | Zdroj hodnoty | Stav | Co je, co chybí, co rozšířit |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Chov | Modul a profil | přítomnost modulu; závislosti; kadence; husbandry_profile; značka chovný/zdomácnělý; feed_refs; feed_consumption; water_need_note; space_per_head; housing_building_ref; climate_note; days_to_adulthood | kg/den; m2/kus; dny; text | druh/instance | konfigurace | návrh | Kód neexistuje, hodnoty profilu bez čísel, jen zdomácnělé druhy. |
| Chov | Produkty a produkce | milk/egg/wool_yield; meat_note; katalog produktu id/jednotka/období/skladovatelnost; připravené množství; CollectProduct; production_condition_factor; production_by_condition | množství/den/období; faktor 0-1 | druh/instance/prostředí | konfigurace / výpočet / chybí | návrh/chybí | Jednotky, podmínky laktace/snášky a funkce faktoru chybí. |
| Chov | Péče a ostatní | care_tasks a splatnost; disease_hints; husbandry_state; březost/mláďata odkaz M13; BirthInCaptivity; dědičnost a plemena; domestikovatelnost a rozsahy ECSS; cena Tend/CollectProduct | seznam; enum; čas/únava/materiál | druh/instance | konfigurace / katalog ECSS / chybí | návrh/chybí | Struktura úkolů péče a hodnoty stavu chybí, dědičnost OPEN.49. |

## Společné (15 skupin)

| Celek | Podcelek | Parametr / parametry | Jednotka / typ | Úroveň definice | Zdroj hodnoty | Stav | Co je, co chybí, co rozšířit |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Tři skupiny dat | Definice, genetika, instance | OrganismDefinition druhu; OrganismGenetics jedince; OrganismInstance; konvence modul = část definice + genetická korekce + část instance; Id jedince; SpeciesId; OrganismTags a katalog | objekty; id; seznam | druh/jedinec/instance | konfigurace / výpočet / chybí | částečně | Definice existuje pro M01-M06, sloty M07-M20 chybí. Genetika je prázdný slot, samostatný typ instance a stabilní Id jedince chybí. |
| Skladba entity | Moduly a klíče | ModuleSet; ModuleDescriptor závislosti/klíče/kadence; IOrganismModule; povinná identita a atributy; Owner Species/Genetics/Instance; Storage stored/computed; klíč KEY.modul.nazev jeden vlastník | seznamy; enum; string | druh | konfigurace | částečně | Skladba a klíče v kódu existují, schéma Owner/Storage jen dokumentace. |
| Schéma parametru | Definice parametru | Id, Name, Category, DataType; Default/Min/Max/Unit; AllowedValues; IsSpeciesSpecific, IsInherited; Description; status rozhodnuto/pracovni/navrh a src | hodnoty; bool; enum | druh | konfigurace | návrh | PAR záznamy existují ve specifikaci, runtime struktura ne. Defaulty M16-M20 většinou neuvedeny. |
| Čas | Tik a kadence | pevný tik 10 Hz, škála 60; CadenceKind + interval/fáze; LastSimulationTime, SimulationVersion; herní čas, denní doba, sezóna | Hz; tiky; čas | prostředí/druh/instance | konfigurace / chybí | částečně | Tik a kadence existují. Čas jedince pro offline a LOD chybí. |
| Preset a odchylky | Generování | preset organismu; generovaný preset z ECSS jako jediná cesta; evidovaná odchylka entita/parametr/druh/hodnota/důvod/autor/datum/otisk; meze odchylek a práh schválení | data; záznam; hodnota | druh | převodník / konfigurace | návrh | Studie návrhy 1 a 4. Dnes úzký preset do testů, sémantika presetu OPEN.K15. |
| ECSS katalog | Entita a hodnota | katalogová entita id/jméno/typ/štítky/surové hodnoty; metrika hodnota+jednotka; provenience měřená/odhadnutá/smyšlená+zdroj; metodika/populace/pohlaví/věk/podmínky/nejistota | záznam; číslo+jednotka; enum | druh | katalog ECSS | návrh | V kódu ECSS 5 entit, hlavní katalog 21 entit návrh, Organismus katalog nečte. |
| ECSS převodník | Normalizace a agregace | definice metriky jednotka/směr/rozsah; kotvy surová hodnota-skóre; škála 0-1000 kotvy 400/700/800, 801-999 anomální, 1000 limit; váhy a agregace; pokrytí min 0,6; kategorie a pořadí; náhled stupňů 1-32 | skóre; váhy; poměr; stupeň | druh | převodník | návrh | 1A/1B implementované v ECSS, kalibrace pracovní. Inteligence člověka 430 celkový průměr, lidský strop stupeň 18. |
| Index a rozsah | Individualita | index jako průměr druhu; rozptyl v bodech skóre vč. přepisů; dolní/horní mez omezená 700/800; rozsahy hmotnosti/délky/výšky | skóre; body; kg/m | druh | katalog ECSS / převodník / výpočet | návrh | V kódu ECSS zapracované, rozptyly 40-50 pracovní odhady. Překryv rozsahů není laps, pořadí určuje index. |
| Generování jedince | Semeno a odchylky | semeno jedince; společný faktor; dílčí odchylky; vygenerované hodnoty do genetiky/instance; seznam parametrů s individualitou | číslo; faktor; body; seznam | jedinec/druh | konfigurace / výpočet / převodník | návrh | Studie návrh 2. V ECSS deterministicky podle semene, společný faktor 0,6 + dílčí 0,4 pracovní. V Organismu semeno a mapování chybí. |
| Genetika | Dědičnost | vzorec dědičnosti; mutation_rate; genetické korekce per modul | vzorec; pravděpodobnost; korekce | jedinec/druh | chybí | návrh/chybí | Odložené, prázdné sloty. |
| Inteligence a autonomie | Dílčí parametry | 10 dílčích parametrů: vnímání/pozornost, paměť, učení, řešení problémů, sociální komunikace, vztahy, hloubka uvažování, prostorové uvažování, plánování, používání nástrojů; souhrn; autonomie 7 úrovní reaktivní až reflexivní; instinkty vs schopnosti vs autonomie vs chování; kapacita vs znalosti vs dovednosti vs zkušenosti | skóre 0-1000; stupeň; úroveň | druh/jedinec | katalog ECSS / převodník | návrh | Studie návrh 7 a E1-28 až E1-33. Zvíře souhrn výchoze stupeň 1, bez mozku 0, delfín 8. Generovaný preset dává ne-humanoidům náhled Inteligence 1 (Q4, DegreePreview), jelen, vlk a zajíc mají 1 v EcssGeneratedPresets. Autonomie odvození vs parametr otevřené. |
| Vrstvy výkonu | Kapacita, rozvoj, aktuální | základní kapacita druhu; rozvinuté schopnosti věk/zkušenosti/učení; aktuální výkon únava/stres/zdraví | skóre/hodnoty | druh/jedinec/instance | katalog ECSS / výpočet | návrh | E1-33. Kapacita nepřiděluje znalosti. |
| Provenience a verze | Výstup | verze modelu, katalogu, adaptéru; otisk vstupů presetu; provenience v záznamu scénáře/jedince; verze definice druhu | verze; hash; metadata | druh/jedinec | převodník / katalog ECSS / konfigurace | částečně | Studie návrh 12. Částečně: výstup ECSS má verze modelu, katalogu, odchylek a adaptéru a otisk vstupů (EcssFingerprint, deviation_stale, --regeneruj) a nese je i hlavička generovaného presetu EcssGeneratedPresets v testech Organismu. V Organismu chybí debug výstup původu hodnot, provenience jedince a verze definice druhu. Záznam scénáře jen po rozhodnutí Jana, mění hashe a goldeny (studie 2.12). |
| Uložení a prostředí | Entita a svět | uložená entita moduly+data JSON/DB; IEntityStore; světové objekty, místa, budovy, skupiny jako odkazy; prostředky znalost/předmět/materiál/práce; cena činnosti čas+únava+materiál | záznam; rozhraní; odkazy; enum | instance/prostředí/druh | konfigurace / chybí | návrh/chybí | Světový objektový systém v Organismu chybí. |
| Rozhodování a validace | Přípustnost a lapsy | tvrdá přípustnost před skóre; záznam činnosti ACT; workflow v BehaviorState; události s payloadem; validace lapsů jednotky/rozsahy/provenience/poměry/pořadí/odchylky | bool+důvod; záznam; chyby/varování | instance/druh | konfigurace / převodník / výpočet | částečně | Studie návrh 3: validace jako brána generování a testů. |

## Studie ECSS (12 skupin)

| Celek | Podcelek | Parametr / parametry | Jednotka / typ | Úroveň definice | Zdroj hodnoty | Stav | Co je, co chybí, co rozšířit |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Návrh 1 | Presety druhů | plné generované presety místo ReferenceCreatures, OrganismDefinition M01-M05 | generovaná data | druh | převodník | návrh | Nejvyšší přínos. Dnes preset jen rychlosti, čich, náhled, rozsahy. Přepnutí testů samostatné rozhodnutí. |
| Návrh 2 | Jedinec z rozsahů | generování jedince z indexu a rozsahů do instance/genetiky M01, M02, později M13/M20, semeno v záznamu | hodnoty; seed | jedinec | převodník | návrh | Viz Společné generování jedince. |
| Návrh 3 | Validace lapsů | poměry výživy, bezpečná vzdálenost vs zrak, pořadí rychlostí, nebezpečnost vs štítky jako brána generování a testů | chyby/varování | druh | převodník | návrh |  |
| Návrh 4 | Odchylky | evidované odchylky na všechny parametry presetu jako jediný ruční doladění | záznam odchylky | druh | konfigurace | návrh |  |
| Návrh 5 | Anatomie | anatomie částí těla do M02 pro zdraví a boj, náhrada zástupného boje řezu 6 | struktura částí | druh | katalog ECSS | návrh |  |
| Návrh 6 | Pohyb v prostředích | let a plavání do M05 a M06 | m/s; režimy | druh | katalog ECSS | návrh |  |
| Návrh 7 | Inteligence a autonomie | dílčí parametry a autonomie jako vstupy M06, později M08/M10; náhled stupně zvířat 1 už hotový (Q4) | skóre; úroveň | druh/jedinec | katalog ECSS / převodník | návrh |  |
| Návrh 8 | Zbraně | vrozené zbraně a použitelnost nástrojů z požadavků M02, M11, M15, M17, ZBR | požadavky; profil | druh/prostředí | katalog ECSS / konfigurace | návrh |  |
| Návrh 9 | Zranitelnosti a bojový duch | zranitelnosti a bojový duch M06, M11, M12 | kódy; násobiče; body | druh | katalog ECSS | návrh |  |
| Návrh 10 | Domestikovatelnost | domestikovatelnost a sociální parametry M09, M19, M20 | hodnota; skóre | druh | katalog ECSS | návrh |  |
| Návrh 11 | Ekologie | kategorie, pořadí a potravní vztahy M01, M04, M14 | pásma; vztahy | druh | katalog ECSS / převodník | návrh |  |
| Návrh 12 | Provenience | provenience, verze a otisk v presetu a záznamu scénáře | metadata; hash | druh | převodník | částečně | Částečně, verze a otisk už nese výstup ECSS a hlavička presetu, viz Provenience a verze. Nepřidávat: závislost Organismu na ECSS, skóre jako runtime bonus, generování celé konfigurace M06, závazné stupně z náhledu, editor katalogu v Organismu. |
