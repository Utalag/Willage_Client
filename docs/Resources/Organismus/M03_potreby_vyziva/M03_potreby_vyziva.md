## M03 Potřeby a výživa | ids=potreby,vyziva | v1=v1

### M03.S1 Účel

Modul `potreby` drží uložené stavy potřeb: hlad, žízeň, body únavy se sprintovým zásobníkem, potřebu Bezpečí a slot Sociálního kontaktu. Modul `vyziva` převádí jídlo a pití na body hladu a žízně; příjem snižuje hlad a žízeň hned, bez zásobníku trávení. Potřeby mají stejnou mechaniku pro fyzické i mentální potřeby, únava se liší: ukládají se body, stupeň a postihy se dopočítávají. Modul nevlastní stres (ten vlastní M10), spánek jako samostatnou hodnotu, energii, výživu organismu, hydrataci ani teplo a hygienu; ty v první verzi nejsou. Potřeba Péče o tělo je rozhodnutá po v1 a v kódu zatím není; hygiena je její podpotřeba, ne samostatná potřeba.

### M03.S2 Vlastněné stavové klíče

Klíče jsou snake_case a globálně jedinečné v celém modelu; sjednocení pravidla pojmenování dělá CROSS (X2). Klíč `last_update_tick` si ponechává tento modul; kolize s M04 je vyřešena přejmenováním klíče M04 na `last_update_tick_vnimani`, viz DEV.09 v M04 a KEYFIX v CROSS. Klíče `is_night` a `is_sprinting` jsou v tomto modulu jen zrcadla posledně nahlášené hodnoty: jediný zdroj pravdy pro noc je M07 `rozvrh` a jediný zdroj pravdy pro sprint je `movement_mode` Sprint v M05; M03 ji přijímá událostí M07.EV.DayPartChanged a přes volání operace od M05 (sprint), viz DEV.05. Klíč `social_contact` vlastní modul jen u druhů, které slot mají (laň a vlk).

- KEY.potreby.hunger | owner=potreby | type=float | unit=body 0 az 100, vyssi je nalehavejsi | v1=v1 | src=kod
- KEY.potreby.thirst | owner=potreby | type=float | unit=body 0 az 100, vyssi je nalehavejsi | v1=v1 | src=kod
- KEY.potreby.fatigue_points | owner=potreby | type=float | unit=body unavy 0 a vice, soucet obycejnych a stinovych | v1=v1 | src=kod
- KEY.potreby.shadow_fatigue_points | owner=potreby | type=float | unit=body stinove unavy 0 a vice | v1=v1 | src=kod
- KEY.potreby.sprint_stamina | owner=potreby | type=float | unit=s sprintu 0 az SprintStaminaMax | v1=v1 | src=kod
- KEY.potreby.safety | owner=potreby | type=float | unit=body 0 az 100, vyssi je nalehavejsi, potreba Bezpeci | v1=v1 | src=kod
- KEY.potreby.social_contact | owner=potreby | type=float | unit=body 0 az 100, jen druhy se slotem | v1=v1 | src=kod
- KEY.potreby.activity_level | owner=potreby | type=float | unit=A 0 az 1 | v1=v1 | src=kod
- KEY.potreby.last_update_tick | owner=potreby | type=int | unit=tik, 10 Hz | v1=v1 | src=kod
- KEY.potreby.activity_kind | owner=potreby | type=enum | unit=ActivityKind, Rest az Sprint | v1=v1 | src=kod
- KEY.potreby.is_night | owner=potreby | type=bool | unit=zrcadlo hodnoty z M07 rozvrh, zdroj pravdy je rozvrh | v1=v1 | src=kod
- KEY.potreby.is_sprinting | owner=potreby | type=bool | unit=zrcadlo rezimu Sprint z M05, zdroj pravdy je movement_mode | v1=v1 | src=kod
- KEY.potreby.hunger_critical_hours | owner=potreby | type=float | unit=herni hodiny v pasmu Critical hladu | v1=v1 | src=kod
- KEY.potreby.thirst_critical_hours | owner=potreby | type=float | unit=herni hodiny v pasmu Critical zizne | v1=v1 | src=kod
- KEY.potreby.body_care | owner=potreby | type=float | unit=body 0 az 100, potreba Pece o telo, urovne 1 az 4 | v1=později | src=koncept
- KEY.potreby.warmth | owner=potreby | type=float | unit=body 0 az 100, potreba Teplo a chlad, rezervovana | v1=později | src=koncept

Modul `vyziva` v první verzi nevlastní žádnou hodnotu. Dopočtené hodnoty se neukládají: stupeň únavy, postihy z únavy, štítky hladu a žízně, naléhavost, nejrychlejší dovolený způsob pohybu a velikost sprintového zásobníku. Hygiena nemá vlastní klíč; je podpotřebou Péče o tělo (špína) a její hodnota se vede uvnitř potřeby Péče o tělo, až vznikne.

### M03.S3 Závislosti

- DEP.potreby.identita | kind=req | via=read | uses=M01.OP.GetSpecies, M01.OP.HasTag
- DEP.potreby.atributy | kind=req | via=read | uses=M02.OP.GetEndurance, M02.OP.GetBonus
- DEP.potreby.anatomie | kind=opt | via=read | uses=M02.OP.GetDimensions
- DEP.potreby.emoce_nalada | kind=event | via=event | uses=M10.EV.FearRaised
- DEP.potreby.socialni_vazby | kind=opt | via=read | uses=M09.OP.GetGroupPresence
- DEP.potreby.rozvrh | kind=event | via=event | uses=M07.EV.DayPartChanged
- DEP.vyziva.potreby | kind=req | via=op | uses=M03.OP.SatisfyNeed
- DEP.vyziva.anatomie | kind=opt | via=read | uses=M02.OP.GetDimensions

`potreby` čte z `atributy` vytrvalost a bonus Obratnosti, z `anatomie` hmotnost pro sazby později, z `emoce_nalada` strach pro růst Bezpečí přes událost M10.EV.FearRaised, ze `socialni_vazby` přítomnost ve skupině pro Sociální kontakt a z `rozvrh` příznak noci přes událost M07.EV.DayPartChanged. Aktivita, sprint a noc nejsou formální závislosti na `pohyb` ani na `cinnosti`; jdou operací od volajícího, což láme cyklus. `vyziva` vyžaduje `potreby` a příjem mění jen přes její operace. Volitelná hrana `potreby` na `emoce_nalada` je součástí cyklu z OPEN.05; v doporučené variantě A se strach předává událostí M10.EV.FearRaised místo čtení stavu, hrana je proto vedena jako událostní, ne jako čtení.

### M03.S4 Operace a události

- M03.OP.Update | in=tick | out=stav dopocitany na tik | pre=tik je vetsi nebo roven last_update_tick | err=tik zpet v case | mutates=ano | v1=v1
- M03.OP.ReportActivity | in=tick;kind;A;isNight | out=ulozena uroven cinnosti a druh cinnosti | pre=A 0 az 1, kind je ActivityKind | err=A mimo 0 az 1; tik zpet v case | mutates=ano | v1=v1
- M03.OP.SatisfyNeed | in=tick;need;points | out=potreba snizena o body, orez na 0 | pre=need je aktivni, points kladne | err=fatigue se takto nesnizuje; neaktivni potreba; zaporne body | mutates=ano | v1=v1
- M03.OP.AddFatigue | in=tick;points | out=body unavy pricteny | pre=points kladne | err=zaporne body | mutates=ano | v1=v1
- M03.OP.RaiseSafety | in=tick;points | out=Safety zvysena o body, orez na 100 | pre=points kladne | err=zaporne body | mutates=ano | v1=v1
- M03.OP.Rest | in=tick;hoursRested | out=unava snizena jako Sleep na polovicni dobu | pre=hoursRested 0 a vice | err=zaporne hodiny | mutates=ano | v1=v1
- M03.OP.Sleep | in=tick;hoursSlept | out=unava snizena podle plneho spanku | pre=hoursSlept 0 a vice | err=zaporne hodiny | mutates=ano | v1=v1
- M03.OP.BeginSprint | in=tick | out=true kdyz sprint zacal, false kdyz stupen neni Rested nebo je zasobnik prazdny | pre=nic | err=zadna, false neni chyba | mutates=ano | v1=v1
- M03.OP.EndSprint | in=tick | out=sprint ukoncen | pre=nic | err=zadna | mutates=ano | v1=v1
- M03.OP.GetUrgency | in=NeedId | out=nalehavost 0 az 1 | pre=need je aktivni | err=neaktivni potreba vraci 0 | mutates=ne | v1=v1
- M03.OP.GetFatigueStage | in=zadny | out=stupen unavy Rested, Tired, Exhausted, FullyExhausted nebo Collapsed | pre=nic | err=zadna | mutates=ne | v1=v1
- M03.OP.GetFatiguePenalty | in=AttributeId | out=kladny postih k bonusu podle stupne unavy | pre=nic | err=zadna, atribut mimo sadu vraci 0 | mutates=ne | v1=v1
- M03.OP.GetFastestAllowedMovement | in=nic | out=nejrychlejsi dovoleny zpusob pohybu podle stupne a zasobniku | pre=nic | err=zadna | mutates=ne | v1=v1
- M03.OP.GetDailyGrowth | in=NeedId | out=denni prirustek hladu nebo zizne pri prumerne aktivite | pre=need je Hunger nebo Thirst | err=jina potreba | mutates=ne | v1=v1
- M03.OP.Eat | in=tick;energyKJPer100g;massKg;waterFraction | out=hlad snizen podle energie, zizen snizena podle vody v potravě | pre=energyKJPer100g a massKg kladne, waterFraction 0 az 1 | err=zaporna energie nebo hmotnost; waterFraction mimo 0 az 1 | mutates=ano | v1=v1
- M03.OP.Drink | in=tick;volumeMl | out=zizen snizena podle objemu | pre=volumeMl 0 a vice | err=zaporny objem | mutates=ano | v1=v1

- M03.EV.Collapsed | producer=potreby | consumers=uroven_vitalita,zdravi | payload=fatigue_points;endurance | interrupts=none | v1=později
- M03.EV.NeedUrgencyChanged | producer=potreby | consumers=emoce_nalada,povaha_rysy | payload=need;urgency;tick | interrupts=none | v1=pozdeji

Událost Collapsed vydává modul, když body únavy překročí čtyřnásobek vytrvalosti; omdlení a umírání řeší M12, v první verzi se jen blokují činnosti. Událost NeedUrgencyChanged vydává modul, když se naléhavost potřeby změní přes práh, aby ji M10 mohla číst událostí místo čtení stavu. Strach z M10 přichází událostí M10.EV.FearRaised.

### M03.S5 Parametry

- PAR.M03.reference_hunger_hours | unit=herni hodina | default=48 | range=kladne | status=rozhodnuto | src=M03 docs, t17u bod 1, referencni clovek | code=cs/Willage.Organism/Needs/ReferenceNeedRates.cs, ReferenceHumanHungerHours
- PAR.M03.reference_thirst_hours | unit=herni hodina | default=24 | range=kladne | status=rozhodnuto | src=M03 docs, t17u bod 1, referencni clovek | code=cs/Willage.Organism/Needs/ReferenceNeedRates.cs, ReferenceHumanThirstHours
- PAR.M03.hunger_time_multiplier | unit=nasobek casu | default=clovek 1.0; skret 1.0; lan 0.5; zajic 0.333; vlk 2.0 | range=vetsi nez 0 | status=rozhodnuto | src=M03 docs, t17u bod 1, tabulka sazeb | code=cs/Willage.Organism/Needs/SpeciesNeeds.cs, hungerTimeMultiplier
- PAR.M03.thirst_time_multiplier | unit=nasobek casu | default=1.0 u vsech peti druhu | range=vetsi nez 0 | status=rozhodnuto | src=M03 docs, t17u bod 2, zizen vlka 1.0 | code=cs/Willage.Organism/Needs/SpeciesNeeds.cs, thirstTimeMultiplier
- PAR.M03.activity_hunger_rate | unit=body za herni hodinu | default=0 | range=0 a vice | status=navrh | src=M03 docs, rozdeleni sazby ceka na Jana | code=cs/Willage.Organism/Needs/SpeciesNeeds.cs, ActivityHungerRate
- PAR.M03.activity_thirst_rate | unit=body za herni hodinu | default=0 | range=0 a vice | status=navrh | src=M03 docs, rozdeleni sazby ceka na Jana | code=cs/Willage.Organism/Needs/SpeciesNeeds.cs, ActivityThirstRate
- PAR.M03.fatigue_rate_walk | unit=body za herni hodinu | default=1 | range=0 a vice | status=rozhodnuto | src=M03 docs, t16u bod 3, D3 strana 77 | code=cs/Willage.Organism/Needs/FatigueRates.cs, DefaultD3
- PAR.M03.fatigue_rate_heavy_work | unit=body za herni hodinu | default=2 | range=1 az 3 | status=rozhodnuto | src=M03 docs, odsouhlaseno 2026-12-06, stred rozsahu D3 | code=cs/Willage.Organism/Needs/FatigueRates.cs, DefaultD3
- PAR.M03.fatigue_rate_run | unit=body za herni hodinu | default=30 | range=0 a vice | status=rozhodnuto | src=rozhodnuti Jana 2026-12-13 (0,5 bodu za realnou sekundu), dříve 60 z D3 strana 77 | code=cs/Willage.Organism/Needs/FatigueRates.cs, DefaultD3
- PAR.M03.fatigue_rate_sprint | unit=body za herni hodinu | default=60 | range=0 a vice | status=rozhodnuto | src=rozhodnuti Jana 2026-12-13 (1,0 bod za realnou sekundu), nepredany sprint v konstruktoru FatigueRates se rovna behu | code=cs/Willage.Organism/Needs/FatigueRates.cs, DefaultD3, ActivityKind.Sprint
- PAR.M03.fatigue_rate_trot | unit=body za herni hodinu | default=18 | range=0 a vice | status=rozhodnuto | src=M03 docs, D3 strana 77, 1 smena poklusu je 3 body | code=cs/Willage.Organism/Needs/FatigueRates.cs, DefaultD3
- PAR.M03.fatigue_rate_mental_work | unit=body za herni hodinu | default=neuvedeno | range=1 az 3 | status=navrh | src=M03 docs, D3 strana 77, presne cislo nema odsouhlaseni | code=cs/Willage.Organism/Needs/FatigueRates.cs, MentalWork
- PAR.M03.night_wake_rate | unit=body za herni hodinu | default=0.5 | range=0 a vice | status=rozhodnuto | src=M03 docs, odsouhlaseno 2026-12-06, bdeni v noci | code=cs/Willage.Organism/Needs/SpeciesNeeds.cs, NightWakeRate
- PAR.M03.night_wake_fatigue_mult | unit=nasobek | default=lan 0; zajic 0; vlk 0; clovek 1; skret 1 | range=0 az 1 | status=rozhodnuto | src=M03 docs, t16u bod 6, nasobek skreta je navrh | code=cs/Willage.Organism/Needs/SpeciesNeeds.cs, NightWakeFatigueMult
- PAR.M03.full_sleep_base_hours | unit=herni hodina | default=8 | range=kladne | status=rozhodnuto | src=M03 docs, t16u bod 14, D3 strana 78 | code=cs/Willage.Organism/Needs/SpeciesNeeds.cs, FullSleepBaseHours
- PAR.M03.rest_effect_factor | unit=podil | default=0.5 | range=0 az 1 | status=rozhodnuto | src=M03 docs, t16u bod 14, odpocinek bez spanku napul | code=cs/Willage.Organism/Needs/SpeciesNeeds.cs, RestEffectFactor
- PAR.M03.sprint_seconds_per_point | unit=s | default=2 | range=kladne | status=rozhodnuto | src=M03 docs, t17u bod 8, vzorec sprintu v datech | code=cs/Willage.Organism/Needs/SpeciesNeeds.cs, SprintSecondsPerPoint
- PAR.M03.sprint_recovery_seconds | unit=s | default=120 | range=kladne | status=rozhodnuto | src=M03 docs, t17u bod 8, plna obnova po 2 minutach klidu | code=cs/Willage.Organism/Needs/SpeciesNeeds.cs, SprintRecoverySeconds
- PAR.M03.level_thresholds | unit=body | default=10;30;50;70;90;100 | range=rostouci, posledni je 100 | status=rozhodnuto | src=M03 docs, t17u body 3 a 4, sest pasem | code=cs/Willage.Organism/Needs/SpeciesNeeds.cs, HungerLevelThresholds
- PAR.M03.safety_growth_rate | unit=body za herni hodinu | default=neuvedeno | range=0 a vice | status=navrh | src=M03 docs, cisla chybi | code=cs/Willage.Organism/Needs/SpeciesNeeds.cs, SafetyGrowthRate
- PAR.M03.safety_decay_rate | unit=body za herni hodinu | default=neuvedeno | range=0 a vice | status=navrh | src=M03 docs, cisla chybi | code=cs/Willage.Organism/Needs/SpeciesNeeds.cs, SafetyDecayRate
- PAR.M03.social_contact_growth_rate | unit=body za herni hodinu | default=neuvedeno | range=0 a vice | status=navrh | src=M03 docs, cisla chybi | code=cs/Willage.Organism/Needs/SpeciesNeeds.cs, SocialContactGrowthRate
- PAR.M03.daily_energy_need | unit=kJ za den | default=lan 27000; zajic 3200; vlk 16300; clovek 13150; skret 11400 | range=kladne | status=navrh | src=M03 docs, tabulka dat, navrh testovacich hodnot | code=cs/Willage.Organism/Nutrition/SpeciesNutrition.cs, DailyEnergyNeedKJ
- PAR.M03.daily_water_need_decided | unit=ml za den | default=lan 12000; zajic 1000; vlk 2400 | range=kladne | status=rozhodnuto | src=M03 docs, odsouhlaseno 2026-12-06 03:33, celkova voda | code=cs/Willage.Organism/Nutrition/SpeciesNutrition.cs, DailyWaterNeedMl
- PAR.M03.daily_water_need_proposal | unit=ml za den | default=clovek 2500; skret 2200 | range=kladne | status=navrh | src=M03 docs, navrh testovacich hodnot | code=cs/Willage.Organism/Nutrition/SpeciesNutrition.cs, DailyWaterNeedMl
- PAR.M03.stomach_capacity | unit=kJ | default=lan 4500; zajic 800; vlk 27600; clovek 6000; skret 5000 | range=kladne | status=pracovni | src=Jan 2026-12-14, Willage-source | code=cs/Willage.Organism/Nutrition/SpeciesNutrition.cs, StomachCapacityKJ
- PAR.M03.stomach_emptying_hours | unit=herni hodina | default=per druh, 20.2 | range=kladne | status=pracovni | src=Jan 2026-12-14, Willage-source | code=cs/Willage.Organism/Nutrition/SpeciesNutrition.cs, StomachEmptyingHours
- PAR.M03.energy_store_days | unit=den | default=vlk 5; clovek 5; skret 5; lan 5; zajic 3 | range=kladne | status=pracovni | src=Jan 2026-12-14, Willage-source, startovaci rezerva | code=cs/Willage.Organism/Nutrition/SpeciesNutrition.cs, EnergyStoreDays
- PAR.M03.intake_rate_kj_per_hour | unit=kJ za herni hodinu | default=per druh, 22.4 | range=kladne | status=pracovni | src=Jan 2026-12-14, Willage-source, R5-50 | code=cs/Willage.Organism/Nutrition/SpeciesNutrition.cs, IntakeRateKJPerHour
- PAR.M03.energy_store_min_days | unit=den | default=per druh, bez dat = energy_store_days | range=kladne | status=pracovni | src=Jan 2026-12-14, Willage-source, R5-52 c A | code=cs/Willage.Organism/Nutrition/SpeciesNutrition.cs, EnergyStoreMinDays
- PAR.M03.energy_store_max_days | unit=den | default=per druh | range=kladne | status=pracovni | src=Jan 2026-12-14, Willage-source, R5-52 c A, v rez 5 se v kodu necte | code=cs/Willage.Organism/Nutrition/SpeciesNutrition.cs, EnergyStoreMaxDays
- PAR.M03.diet_type | unit=vyčet | default=lan Herbivore; zajic Herbivore; vlk Carnivore; clovek Omnivore; skret Omnivore | range=Herbivore;Carnivore;Omnivore | status=navrh | src=M03 docs, druh stravy cloveka a skreta je navrh | code=cs/Willage.Organism/Nutrition/DietType.cs, DietType
- PAR.M03.fatigue_stage_rested_max_ratio | unit=násobek vytrvalosti | default=1 | range=0 až 10 | status=rozhodnuto | src=MiniMax M4 (M03 rozhodnutí t16u bod 4) | code=Needs/PotrebyModule.cs ComputeFatigueStage
- PAR.M03.fatigue_stage_tired_max_ratio | unit=násobek vytrvalosti | default=2 | range=0 až 10 | status=rozhodnuto | src=MiniMax M4 (M03 rozhodnutí t16u bod 4) | code=Needs/PotrebyModule.cs ComputeFatigueStage
- PAR.M03.fatigue_stage_exhausted_max_ratio | unit=násobek vytrvalosti | default=3 | range=0 až 10 | status=rozhodnuto | src=MiniMax M4 (M03 rozhodnutí t16u bod 4) | code=Needs/PotrebyModule.cs ComputeFatigueStage
- PAR.M03.fatigue_stage_fully_exhausted_max_ratio | unit=násobek vytrvalosti | default=4 | range=0 až 10 | status=rozhodnuto | src=MiniMax M4 (M03 rozhodnutí t16u bod 4) | code=Needs/PotrebyModule.cs ComputeFatigueStage
- PAR.M03.shadow_fatigue_idle_ticks | unit=tik | default=100 | range=1 až 6000 | status=rozhodnuto | src=MiniMax M4 (M03, pomalá úroveň 10 herních minut) | code=ModuleCadence.cs SlowIntervalTicks

### M03.S6 Pravidla a vzorce

- RULE.M03.HungerGrowth | formula=dH/dt je BaseHungerRate plus ActivityHungerRate krat A, hodnota se orezava na 0 az 100, BaseHungerRate je 100 deleno (referencni hodiny krat nasobek casu) | inputs=BaseHungerRate;ActivityHungerRate;A | status=rozhodnuto | src=doc
- RULE.M03.ThirstGrowth | formula=dT/dt je BaseThirstRate plus ActivityThirstRate krat A, hodnota se orezava na 0 az 100 | inputs=BaseThirstRate;ActivityThirstRate;A | status=rozhodnuto | src=doc
- RULE.M03.FatigueStage | formula=stupen je FatiguePoints deleno vytrvalost, hodnota presne na hranici patri do nizsiho stupne, 0 az 1 je Rested, nad 1 az 2 Tired, nad 2 az 3 Exhausted, nad 3 az 4 FullyExhausted, nad 4 Collapsed | inputs=fatigue_points;vytrvalost | status=rozhodnuto | src=doc
- RULE.M03.Urgency | formula=hlad, zizen, Bezpeci a SocialContact maji nalehavost hodnota deleno 100, unava je min(1, FatiguePoints deleno (4 krat vytrvalost)), vysledek 0 az 1 | inputs=hunger;thirst;safety;social_contact;fatigue_points;vytrvalost | status=rozhodnuto | src=doc
- RULE.M03.FatiguePenalty | formula=postih k bonusu podle stupne: Rested 0, Tired Sila a Obratnost minus 1, Exhausted Sila a Obratnost minus 2 a Inteligence minus 2, FullyExhausted a Collapsed Sila a Obratnost minus 3, Inteligence minus 2 a Charisma minus 2 | inputs=FatigueStage;AttributeId | status=rozhodnuto | src=kod
- RULE.M03.SprintStaminaMax | formula=SprintStaminaMax je SprintSecondsPerPoint krat (vytrvalost plus bonus Obratnosti), obnova je SprintStaminaMax deleno SprintRecoverySeconds za sekundu klidu, pri vycerpani zasobniku se ubere 1 bod unavy | inputs=vytrvalost;bonus Obratnosti;SprintSecondsPerPoint;SprintRecoverySeconds | status=rozhodnuto | src=doc
- RULE.M03.SleepRecovery | formula=plny spanek trva FullSleepBaseHours minus polovina bonusu Odolnosti, zaokrouhleno nahoru, a odecte tolik bodu unavy, kolik je vytrvalost, polovicni spanek ma polovicni ucinek, Rest je Sleep na polovicni dobu | inputs=hoursSlept;bonus Odolnosti;vytrvalost | status=rozhodnuto | src=doc
- RULE.M03.ShadowFatigue | formula=body unavy z poklusu, behu, sprintu a psychicke prace se vedou zvlast jako stinove, po smene (10 hernich minut) bez teto cinnosti z nich zbude ctvrtina, zbyla ctvrtina prestane byt stinova, odpocinek ubira nejdriv stinove body | inputs=ActivityKind;shadow_fatigue_points | status=rozhodnuto | src=doc
- RULE.M03.CriticalEffect | formula=kazdy cely herni den v pasmu Critical zizne prida plus 10 bodu unavy a Rest i Sleep unavu neubiraji, hlad v prvnim tydnu v Critical ubira pri spanku jen polovinu, ve druhem tydnu nic, po dvou tydnech kazdy dalsi den prida plus 2 body unavy, citace se nuluji po opusteni pasma | inputs=hunger_critical_hours;thirst_critical_hours | status=rozhodnuto | src=doc
- RULE.M03.EatConversion | formula=energie sousta je massKg krat 1000 deleno 100 krat energyKJPer100g, body hladu jsou energie deleno DailyEnergyNeedKJ krat denni prirustek hladu, voda sousta je massKg krat 1000 krat waterFraction, body zizne jsou voda deleno DailyWaterNeedMl krat denni prirustek zizne | inputs=energyKJPer100g;massKg;waterFraction;DailyEnergyNeedKJ;DailyWaterNeedMl | status=rozhodnuto | src=doc
- RULE.M03.HungerSignal | formula=u druhu s modulem vyziva je hlad (1 minus S deleno C) krat (50 plus 50 krat max(0, 1 minus B deleno Bref)), S zaludek v kJ, C kapacita zaludku, B zasobnik energie, Bref je DailyEnergyNeedKJ krat EnergyStoreMinDays (bez dolni meze EnergyStoreDays); EatConversion a HungerGrowth plati jen pro druhy bez vyziva | inputs=stomach_kj;energy_store_kj;StomachCapacityKJ;EnergyStoreMinDays;EnergyStoreDays | status=rozhodnuto | src=Jan 2026-12-14, R5-32, R5-52, rez 5 M06 (DEV.158)
- RULE.M03.StomachEnergyStore | formula=jidlo plni jen zaludek do kapacity, zaludek se vyprazdnuje rychlosti C deleno StomachEmptyingHours do zasobniku energie, zasobnik ubyva DailyEnergyNeedKJ za den, nema strop a orezava se na 0, prijem pri jidle je IntakeRateKJPerHour (vetsi nez C deleno T), hladoveni je jen priznak IsStarving bez postihu | inputs=StomachEmptyingHours;IntakeRateKJPerHour;DailyEnergyNeedKJ | status=rozhodnuto | src=Jan 2026-12-14, R-2026-12-14-01, rez 5 M06 (DEV.144, DEV.154, DEV.159)
- RULE.M03.DrinkConversion | formula=body zizne jsou volumeMl deleno DailyWaterNeedMl krat denni prirustek zizne pri prumerne aktivite | inputs=volumeMl;DailyWaterNeedMl | status=rozhodnuto | src=doc
- RULE.M03.FastestAllowedMovement | formula=Rested je Sprint kdyz je zasobnik nenulovy jinak Run, Tired je Run, Exhausted je Trot, FullyExhausted je Crawl, Collapsed je None | inputs=FatigueStage;sprint_stamina | status=rozhodnuto | src=kod
- RULE.M03.FatigueGrowth | formula=za herní hodinu přibude RateFor(activity_kind); při Rest 0; v noci a mimo Rest se přičte nocni_bdele_sazba * nasobic_druhu | inputs=activity_kind;is_night | status=rozhodnuto | src=kod, prevzato z MiniMax M4
- RULE.M03.SprintToggle | formula=zapnutí vyžaduje stupeň Rested a zásobník > 0; při běhu se zásobník odčerpává reálnými sekundami; vyprázdnění ukončí sprint a přidá 1 bod stínové únavy; obnova jen při Rest rychlostí max / sprint_obnova_sekund | inputs=tik;activity_kind | status=rozhodnuto | src=kod, prevzato z MiniMax M4

### M03.S7 Činnosti

Modul vlastní žádnou činnost; potřeby jsou spouštěče a zdroje, činnosti patří M06. Modul je účastníkem činností, které jeho hodnoty sytí nebo spotřebovávají. Plné záznamy ACT píše CROSS.

- ACTREF.Eat | role=participant
- ACTREF.Drink | role=participant
- ACTREF.Rest | role=participant
- ACTREF.Groom | role=participant
- ACTREF.Hunt | role=participant
- ACTREF.Escape | role=participant

### M03.S8 Interakce s ostatními moduly

| Kdo | Co čte z M03 / co volá | Přes jaké OP | Zápis do cizího stavu |
| --- | --- | --- | --- |
| rozhodovani (M06) | stav a naléhavost potřeb pro vzorec priority | M03.OP.GetUrgency, M03.OP.Update | žádný, jen čtení |
| preference (M07) | hlad a stav potřeb pro váhy | M03.OP.GetUrgency | žádný |
| pohyb (M05) | stupeň únavy, povolené způsoby, sprintový zásobník | M03.OP.GetFatiguePenalty, M03.OP.GetFastestAllowedMovement, M03.OP.BeginSprint, M03.OP.EndSprint | M05 volá BeginSprint a EndSprint, to je volání operace vlastníka, ne přímý zápis |
| boj (M11) | postihy z únavy | M03.OP.GetFatiguePenalty | žádný |
| uroven_vitalita (M12) | stupeň Collapsed | M03.EV.Collapsed | žádný, událost |
| emoce_nalada (M10) | hlad a žízeň z minulého kroku přes fasádu | M03.OP.GetUrgency | žádný |
| vyziva (M03) | hlad a žízeň mění jen přes SatisfyNeed | M03.OP.SatisfyNeed | volání operace vlastníka |

Změnu uložených hodnot smí provést jen tento modul; ostatní čtou přes rozhraní nebo volají operaci. Hodnota Safety má v tomto modulu vždy význam potřeby Bezpečí; stejné slovo má jiný význam jako RelationKind.Safety v M04 (whitelist) a jako faktor nálady safety v M10, viz S10.

### M03.S9 Scénáře

- SCNREF.SCN.WD.01 | role=start, vlk ma hlad nad prahem, hodnoty hladu a unavy se ctou pres M03.OP.GetUrgency
- SCNREF.SCN.WD.03 | role=rozhodnuti vlka, kandidati a skore ctou nalehavost hladu
- SCNREF.SCN.WD.14 | role=zraneni z boje, vznik potreby Pece o telo po v1
- SCNREF.SCN.WD.11 | role=krmeni, pokles hladu pres M03.OP.Eat a vznik mrtvoly
- SCNREF.SCN.WD.12 | role=dusledky, unava a vynuceny Rest, otevrena otazka prahu je OPEN.02
- SCNREF.SCN.WD.02 | role=strana jelena, jeho hlad, zizen a unava podle OPEN.09

Vlastní test: vstup je vlk s vytrvalostí 18, hladem 0 a žízní 0, činností Walk a A rovno 1 po 24 herních hodinách bez příjmu. Očekávaný výsledek: hlad je 25 bodů (24 hodin krát 100 děleno 96), žízeň je 100 bodů (24 hodin krát 100 děleno 24), únava je 24 bodů (chůze 1 bod za hodinu), stupeň je Tired (24 je nad 18 a do 36). Stejný úsek jedním velkým krokem Update dá stejný výsledek jako po malých krocích.

### M03.S10 Otevřené body

- OPENREF.OPEN.57 | note=rozdeleni sazby hladu a zizne na Base a Activity; plny zaznam v CROSS
- OPENREF.OPEN.58 | note=sazby potreb bez cisel, Safety, SocialContact a Pece o telo; plny zaznam v CROSS
- OPENREF.OPEN.01 | topic=socialni osa ve v1, samotarsky vlk nebo zuzena osa, slot SocialContact tim ziska nebo ztrati vyznam, plny zaznam pise CROSS | refs=zadani sekce 5
- OPENREF.OPEN.02 | topic=prah vrstvy L2 vynuceny Rest, Collapsed nebo FullyExhausted, plny zaznam pise CROSS | refs=zadani sekce 5, priloha A C06
- OPENREF.OPEN.05 | topic=lamani cyklu zavislosti M08, M09, M10 a M03 proti M10, strach zvedne Safety, plny zaznam pise CROSS | refs=zadani sekce 5, priloha A C01
- OPENREF.OPEN.09 | topic=ma jelen ve v1 jen vnimani a utek, nebo i vlastni hlad, zizen a unavu, plny zaznam pise CROSS | refs=zadani sekce 5
- OPENREF.OPEN.K01 | topic=ma se Bezpeci clenit na podpotreby, nebo zustane jedna hodnota Safety, plny zaznam pise CROSS | refs=koncept sekce 8 otazka 1
- OPENREF.OPEN.K02 | topic=dostane Mysl sloty, hra, uceni a zvedavost jako potreby, plny zaznam pise CROSS | refs=koncept sekce 8 otazka 2
- OPENREF.OPEN.K04 | topic=vzduch a vylucovani, vedome vynechat, plny zaznam pise CROSS | refs=koncept sekce 8 otazka 4
- OPENREF.OPEN.K05 | topic=pohyb jako potreba, nebo jen prostredek, plny zaznam pise CROSS | refs=koncept sekce 8 otazka 5
- C30 poznamka: slovo Safety ma tri vyznamy. V tomto modulu je Safety vzdy potreba Bezpeci (KEY.potreby.safety, 0 az 100). V M04 je RelationKind.Safety whitelist v seznamech (klid, podezreni se neplni). V M10 je safety faktor nalady. Vyznamy se nesmi plest; operace RaiseSafety zvedne jen potrebu v M03.
- DEVREF.DEV.04 | note=M03.S2 a M03.S4; plny zaznam v CROSS
- DEVREF.DEV.05 | note=M03.S2, klice is_night a is_sprinting; plny zaznam v CROSS
- DEVREF.DEV.06 | note=M03.S5, PAR.M03.full_sleep_base_hours a PAR.M03.rest_effect_factor; plny zaznam v CROSS
- DEVREF.DEV.07 | note=M03.S6, RULE.M03.ShadowFatigue; plny zaznam v CROSS
- DEVREF.DEV.08 | note=M03.S6, RULE.M03.FatiguePenalty; plny zaznam v CROSS
- DEVREF.DEV.14 | note=M03.S5, PAR.M03.daily_water_need_decided; plny zaznam v CROSS

### M03.S11 Štítek v1

- V1.M03 | v1=v1 | items=KEY.potreby.hunger, KEY.potreby.thirst, KEY.potreby.fatigue_points, KEY.potreby.shadow_fatigue_points, KEY.potreby.sprint_stamina, KEY.potreby.safety, KEY.potreby.social_contact, KEY.potreby.activity_level, KEY.potreby.last_update_tick, KEY.potreby.activity_kind, KEY.potreby.is_night, KEY.potreby.is_sprinting, KEY.potreby.hunger_critical_hours, KEY.potreby.thirst_critical_hours, M03.OP.Update, M03.OP.ReportActivity, M03.OP.SatisfyNeed, M03.OP.AddFatigue, M03.OP.RaiseSafety, M03.OP.Rest, M03.OP.Sleep, M03.OP.BeginSprint, M03.OP.EndSprint, M03.OP.GetUrgency, M03.OP.GetFatiguePenalty, M03.OP.GetFastestAllowedMovement, M03.OP.GetDailyGrowth, M03.OP.Eat, M03.OP.Drink, PAR.M03.reference_hunger_hours, PAR.M03.reference_thirst_hours, PAR.M03.hunger_time_multiplier, PAR.M03.thirst_time_multiplier, PAR.M03.fatigue_rate_walk, PAR.M03.fatigue_rate_heavy_work, PAR.M03.fatigue_rate_run, PAR.M03.fatigue_rate_trot, PAR.M03.night_wake_rate, PAR.M03.night_wake_fatigue_mult, PAR.M03.full_sleep_base_hours, PAR.M03.rest_effect_factor, PAR.M03.sprint_seconds_per_point, PAR.M03.sprint_recovery_seconds, PAR.M03.level_thresholds, RULE.M03.HungerGrowth, RULE.M03.ThirstGrowth, RULE.M03.FatigueStage, RULE.M03.Urgency, RULE.M03.FatiguePenalty, RULE.M03.SprintStaminaMax, RULE.M03.SleepRecovery, RULE.M03.ShadowFatigue, RULE.M03.CriticalEffect, RULE.M03.EatConversion, RULE.M03.DrinkConversion, RULE.M03.FastestAllowedMovement

Štítky po položkách (návrh OPEN.67): každá položka modelu s vlastním štítkem v1.
- V1.M03.01 | item=KEY.potreby.hunger | v1=v1
- V1.M03.02 | item=KEY.potreby.thirst | v1=v1
- V1.M03.03 | item=KEY.potreby.fatigue_points | v1=v1
- V1.M03.04 | item=KEY.potreby.shadow_fatigue_points | v1=v1
- V1.M03.05 | item=KEY.potreby.sprint_stamina | v1=v1
- V1.M03.06 | item=KEY.potreby.safety | v1=v1
- V1.M03.07 | item=KEY.potreby.social_contact | v1=v1
- V1.M03.08 | item=KEY.potreby.activity_level | v1=v1
- V1.M03.09 | item=KEY.potreby.last_update_tick | v1=v1
- V1.M03.10 | item=KEY.potreby.activity_kind | v1=v1
- V1.M03.11 | item=KEY.potreby.is_night | v1=v1
- V1.M03.12 | item=KEY.potreby.is_sprinting | v1=v1
- V1.M03.13 | item=KEY.potreby.hunger_critical_hours | v1=v1
- V1.M03.14 | item=KEY.potreby.thirst_critical_hours | v1=v1
- V1.M03.15 | item=KEY.potreby.body_care | v1=později
- V1.M03.16 | item=KEY.potreby.warmth | v1=později
- V1.M03.17 | item=M03.OP.Update | v1=v1
- V1.M03.18 | item=M03.OP.ReportActivity | v1=v1
- V1.M03.19 | item=M03.OP.SatisfyNeed | v1=v1
- V1.M03.20 | item=M03.OP.AddFatigue | v1=v1
- V1.M03.21 | item=M03.OP.RaiseSafety | v1=v1
- V1.M03.22 | item=M03.OP.Rest | v1=v1
- V1.M03.23 | item=M03.OP.Sleep | v1=v1
- V1.M03.24 | item=M03.OP.BeginSprint | v1=v1
- V1.M03.25 | item=M03.OP.EndSprint | v1=v1
- V1.M03.26 | item=M03.OP.GetUrgency | v1=v1
- V1.M03.27 | item=M03.OP.GetFatigueStage | v1=v1
- V1.M03.28 | item=M03.OP.GetFatiguePenalty | v1=v1
- V1.M03.29 | item=M03.OP.GetFastestAllowedMovement | v1=v1
- V1.M03.30 | item=M03.OP.GetDailyGrowth | v1=v1
- V1.M03.31 | item=M03.OP.Eat | v1=v1
- V1.M03.32 | item=M03.OP.Drink | v1=v1
- V1.M03.33 | item=M03.EV.Collapsed | v1=později
- V1.M03.34 | item=M03.EV.NeedUrgencyChanged | v1=pozdeji
