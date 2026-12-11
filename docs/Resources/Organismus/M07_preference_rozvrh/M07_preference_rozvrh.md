## M07 Preference a rozvrh | ids=preference,rozvrh | v1=partial

### M07.S1 Účel

Modul M07 vlastní to, co jedinec upřednostňuje, a jeho denní rytmus. Preference se skládají ze tří vrstev (druh, genetika, zkušenost) a dávají rozhodování váhy, nikdy příkazy. Rozvrh určuje okna bdělosti, část dne a pravidla spánku a je jediným zdrojem pravdy pro to, zda je noc. Modul nevlastní potřeby ani výživu, nevlastní paměťové záznamy, nevlastní vztahy ani rozhodnutí o činnosti. Biologie má přednost před chutí: oblíbená, ale biologicky vyloučená potrava se nebere.

### M07.S2 Vlastněné stavové klíče

- KEY.preference.acquired_preferences | owner=preference | type=list | unit=položky PreferenceEntry | v1=v1 | src=kod
- KEY.preference.habit_state | owner=preference | type=list | unit=položky HabitEntry | v1=v1 | src=kod
- KEY.preference.home_site | owner=preference | type=record | unit=HomeSite nebo null | v1=pozdeji | src=kod
- KEY.rozvrh.schedule_hour | owner=rozvrh | type=float | unit=herní hodina 0 až 24 | v1=v1 | src=kod
- KEY.rozvrh.schedule_day_part | owner=rozvrh | type=enum | unit=Night, Dawn, Day, Dusk | v1=v1 | src=kod
- KEY.rozvrh.schedule_is_awake | owner=rozvrh | type=bool | unit=ano nebo ne | v1=v1 | src=kod
- KEY.rozvrh.sleeps_today | owner=rozvrh | type=int | unit=počet spánků za den | v1=v1 | src=kod
- KEY.rozvrh.last_sleep_game_hour | owner=rozvrh | type=float | unit=absolutní herní hodina nebo null | v1=v1 | src=kod

Klíč home_site je ve v1 později: samotářský vlk ve v1 domovské místo nepotřebuje, klíč existuje v kompletním modelu. Rozvrh nemá vlastní klíč posledního tiku v OwnedValues kódu, proto tu žádný takový klíč není.

### M07.S3 Závislosti

- DEP.preference.potreby | kind=opt | via=read | uses=M03.OP.GetUrgency
- DEP.preference.pamet | kind=opt | via=read | uses=M08.OP.Recall
- DEP.rozvrh.potreby | kind=opt | via=read | uses=M03.OP.GetFatigueStage

Žádná závislost na vyziva: viz DEV.42. Žádná závislost na vnimani: rozvrh čas dne nevnímá, dostává ho od simulace přes OP Update. Kadence: preference na událost, rozvrh pomalá úroveň (10 herních minut), obojí pracovní hodnota z kódu.

### M07.S4 Operace a události

- M07.OP.GetPreferenceValue | in=domain;targetId;featureId;context | out=efektivní hodnota preference | pre=domain je platné id z katalogu | err=neplatná doména | mutates=ne | v1=v1
- M07.OP.GetActivityWeight | in=activityId;targetId;context | out=násobič hodnoty činnosti 0 až 2 | pre=activityId je platné id činnosti | err=neplatné id činnosti | mutates=ne | v1=v1
- M07.OP.EvaluateFood | in=FoodCandidate;context | out=FoodAcceptance (acceptable;score;reason) | pre=kandidát je platný (toxicita 0 až 1) | err=neplatný kandidát | mutates=ne | v1=v1
- M07.OP.Learn | in=PreferenceEntry | out=žádný | pre=položka má zdroj Acquired | err=neplatná položka | mutates=ano | v1=v1
- M07.OP.SetHomeSite | in=HomeSite nebo null | out=žádný | pre=místo je platné nebo null | err=neplatné místo | mutates=ano | v1=pozdeji
- M07.OP.RecordHabit | in=kind;homeSiteId;startHour;endHour | out=HabitEntry | pre=kind je platné id návyku | err=neplatný druh návyku | mutates=ano | v1=v1
- M07.OP.GetHabit | in=kind | out=HabitEntry nebo null | pre=kind je platné id návyku | err=neplatný druh návyku | mutates=ne | v1=v1
- M07.OP.IsAwake | in=tick | out=ano nebo ne, zda je jedinec v okne bdelosti | pre=nic | err=zadna | mutates=ne | v1=v1
- M07.OP.IsAwakeAt | in=hour | out=ano nebo ne | pre=hodina 0 až 24 | err=hodina mimo rozsah | mutates=ne | v1=v1
- M07.OP.Update | in=tick;gameHour | out=žádný | pre=tik a herní hodina neběží zpět | err=tik nebo hodina běží zpět | mutates=ano | v1=v1
- M07.OP.CanSleep | in=tick | out=ano nebo ne | pre=tik neběží zpět | err=tik běží zpět | mutates=ne | v1=v1
- M07.OP.RegisterSleep | in=tick;hours | out=žádný | pre=tik neběží zpět; hours je kladné | err=tik běží zpět nebo hours není kladné | mutates=ano | v1=v1
- M07.OP.GetIdleActivityKind | in=tick | out=Walk nebo Rest | pre=tik neběží zpět | err=tik běží zpět | mutates=ne | v1=v1
- M07.EV.DayPartChanged | producer=rozvrh | consumers=potreby | payload=day_part;hour | interrupts=none | v1=v1
- M07.EV.SleepRegistered | producer=rozvrh | consumers=potreby | payload=tick;hours | interrupts=none | v1=v1
- M07.EV.HabitStrengthened | producer=preference | consumers=rozhodovani | payload=kind;strength | interrupts=none | v1=v1
- M07.EV.FoodRejected | producer=preference | consumers=rozhodovani,pamet | payload=foodId;reason | interrupts=none | v1=v1

Poznámka k C08: EvaluateFood je v kódu jediný tvrdý filtr přípustnosti. Plná kontrola přípustnosti kandidátů patří do M06, M07 jen posuzuje potravu.

### M07.S5 Parametry

- PAR.M07.activity_weight_per_point | unit=násobič na bod preference | default=0.01 | range=0 až 1 | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Preferences/PreferenceModule.cs ActivityWeightPerPoint
- PAR.M07.activity_weight_clamp_max | unit=násobič | default=2.0 | range=0 až 2 | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Preferences/PreferenceModule.cs GetActivityWeight
- PAR.M07.toxicity_limit | unit=podíl 0 až 1 | default=0.0 | range=0 až 1 | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Preferences/SpeciesPreferences.cs ToxicityLimit
- PAR.M07.hunger_overrides_preference_urgency | unit=naléhavost 0 až 1 | default=0.9 | range=0 až 1 | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Preferences/SpeciesPreferences.cs HungerOverridesPreferenceUrgency
- PAR.M07.unknown_food_score | unit=skóre preference | default=0.0 | range=neomezeno | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Preferences/SpeciesPreferences.cs UnknownFoodScore
- PAR.M07.habit_repetitions_for_full_strength | unit=opakování | default=5 | range=1 až neomezeno | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Preferences/SpeciesPreferences.cs HabitRepetitionsForFullStrength
- PAR.M07.daypart_night_end | unit=herní hodina | default=4 | range=0 až 24 | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Schedule/RozvrhModule.cs DayPartOf
- PAR.M07.daypart_dawn_end | unit=herní hodina | default=6 | range=0 až 24 | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Schedule/RozvrhModule.cs DayPartOf
- PAR.M07.daypart_day_end | unit=herní hodina | default=18 | range=0 až 24 | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Schedule/RozvrhModule.cs DayPartOf
- PAR.M07.daypart_dusk_end | unit=herní hodina | default=20 | range=0 až 24 | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Schedule/RozvrhModule.cs DayPartOf
- PAR.M07.sleeps_per_day | unit=počet spánků za den | default=1 | range=1 až neomezeno | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Schedule/SpeciesSchedule.cs SleepsPerDay
- PAR.M07.sleeps_per_day_when_tired | unit=počet spánků za den | default=2 | range=1 až neomezeno | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Schedule/SpeciesSchedule.cs SleepsPerDayWhenTired
- PAR.M07.hours_without_sleep_for_walk | unit=herní hodina | default=24 | range=kladné | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Schedule/SpeciesSchedule.cs HoursWithoutSleepForWalk
- PAR.M07.inactive_value_factor | unit=násobič 0 až 1 | default=0.5 | range=0 až 1 | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Schedule/SpeciesSchedule.cs InactiveValueFactor
- PAR.M07.cadence_preference | unit=udalost | default=na udalost | range=na udalost | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Preferences/PreferenceModule.cs
- PAR.M07.cadence_rozvrh | unit=herni minuta | default=10 | range=kladne | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Schedule/RozvrhModule.cs

Všechny hodnoty jsou pracovní z kódu MiniMaxu, žádná není rozhodnutá Janem. Čísla vah a okna bdělosti pro vlka a jelena jsou otevřená v docs M07.
- PAR.M07.default_awake_windows | unit=seznam oken | default=denní 6 až 20; noční 20 až 6; soumrakový 4 až 8 a 18 až 22; neustálý 0 až 24 | range=libovolná okna v rozsahu 0 až 24 | status=pracovni | src=MiniMax M4 (kód M07) | code=Schedule/CircadianProfile.cs ForPeriod
- PAR.M07.species_awake_windows | unit=seznam oken | default=neurceno | range=libovolná okna v rozsahu 0 až 24 | status=pracovni | src=MiniMax M4 (kód M07, okna bdělosti jsou otevřená otázka docs) | code=Schedule/CircadianProfile.cs AwakeWindows
- PAR.M07.sleep_duration_min_hours | unit=herní hodina | default=4 | range=0.1 až 24 | status=pracovni | src=MiniMax M4 (kód M07) | code=Preferences/SleepPreferences.cs SleepDurationMinHours
- PAR.M07.sleep_duration_max_hours | unit=herní hodina | default=10 | range=0.1 až 24 | status=pracovni | src=MiniMax M4 (kód M07) | code=Preferences/SleepPreferences.cs SleepDurationMaxHours
- PAR.M07.elimination_distance_from_home_m | unit=m | default=10 | range=0 až 1000 | status=pracovni | src=MiniMax M4 (kód M07) | code=Preferences/EliminationPreferences.cs PreferredDistanceFromHomeM
- PAR.M07.food_kind_other | unit=výčet | default=žádný druh ji nepřijme | range=uzavřený výčet | status=pracovni | src=MiniMax M4 (kód M07) | code=Preferences/FoodCandidate.cs FoodKind.Other

### M07.S6 Pravidla a vzorce

Výroky z kódu (src=kod, zdroj je uvedený soubor a metoda):

- RULE.M07.EffectivePreference | formula=součet hodnot vrstev druh, genetika, zkušenost krát váha nejvyšší platné vrstvy; získaná hodnota se násobí jistotou; 0 když nic neplatí | inputs=PreferenceEntry vrstvy; PreferenceContext | status=pracovni | src=kod
- RULE.M07.ActivityWeight | formula=násobič = 1 + hodnota preference krát 0.01, ořezaný na 0 až 2; při hodnotě 0 se zkusí cíl činnosti jako id činnosti | inputs=activityId; targetId; context | status=pracovni | src=kod
- RULE.M07.EvaluateFood | formula=1. strava druhu a toxicita rozhodnou o nepřijetí; 2. hlad nad prahem přebije chuť; 3. dříve odmítnuté jídlo se bez přebití hladu nebere; 4. neznámé jídlo dostane skóre UnknownFoodScore, známé efektivní preferenci; 5. při přebití hladu se záporné skóre zvedne na 0 | inputs=FoodCandidate; HungerOverridesPreferenceUrgency; ToxicityLimit | status=pracovni | src=kod
- RULE.M07.HabitStrength | formula=síla návyku = opakování děleno počtem opakování pro plnou sílu, ořezaná na 0 až 1; stejný druh, místo a okno se posiluje, jinak vznikne nový záznam | inputs=kind; homeSiteId; startHour; endHour | status=pracovni | src=kod
- RULE.M07.DayPart | formula=hodina pod 4 je Night, pod 6 Dawn, pod 18 Day, pod 20 Dusk, jinak Night | inputs=hodina 0 až 24 | status=pracovni | src=kod
- RULE.M07.CanSleep | formula=limit spánků za den je SleepsPerDay, při stupni únavy Tired a vyšším SleepsPerDayWhenTired; spát smí, dokud počet spánků dnes je pod limitem | inputs=FatigueStage z M03; sleeps_today | status=pracovni | src=kod
- RULE.M07.IdleActivity | formula=po HoursWithoutSleepForWalk hodinách bez spánku je nicnedělání Walk, jinak Rest | inputs=HoursSinceLastSleep | status=pracovni | src=kod

Porovnání s konceptem: vrstvy preferencí, přednost biologie před chutí, oddělení HabitState od preference a Sleep odlišné od Rest odpovídají docs M07 (match). Kód používá závislost na vyziva a anglický pojem pro akci pro zvolený záměr, což konceptu a sekci 4 zadání odporuje (conflict, viz DEV.42 a DEV.44). Kód nemá sezónní posun ani měsíční citlivost z návrhů docs M07 (mezera, viz OPEN.21).

Upravená verze:

- RULE.M07.EvaluateFoodAdjusted | formula=stejné pořadí jako RULE.M07.EvaluateFood, ale typ stravy druhu se čte z vlastní definice druhu (SpeciesPreferences), ne z modulu vyziva; žádná závislost na vyziva nevzniká | inputs=FoodCandidate; definice druhu; naléhavost hladu z M03 | status=navrh | src=new
- RULE.M07.ActivityWeightAdjusted | formula=násobič z RULE.M07.ActivityWeight řadí jen přípustné kandidáty v M06; násobič nikdy neobejde tvrdou přípustnost (neexistující cíl, biologicky vyloučená potrava, stav těla) | inputs=activityId; targetId; výsledek kontroly přípustnosti z M06 | status=navrh | src=koncept
- RULE.M07.IsNight | formula=IsNight je pravda právě když DayPart je Night; jediný zdroj pravdy pro noc je rozvrh, M03 ho přijímá událostí M07.EV.DayPartChanged | inputs=schedule_day_part | status=navrh | src=new

Odchylky od kódu a konceptu:

- DEVREF.DEV.41 | note=M07.S6 RULE.M07.IsNight a M03 is_night; plny zaznam v CROSS
- DEVREF.DEV.42 | note=M07.S3 a RULE.M07.EvaluateFoodAdjusted; plny zaznam v CROSS
- DEVREF.DEV.43 | note=M07.S4 OP CanSleep a RegisterSleep; plny zaznam v CROSS
- DEVREF.DEV.44 | note=M07.S4 OP GetActivityWeight; plny zaznam v CROSS
- DEVREF.DEV.45 | note=M07.S4 OP EvaluateFood; plny zaznam v CROSS
- RULE.M07.OffWakeFactor | formula=mimo bdělost se hodnota činnosti násobí faktorem mimo bdělost; výjimkou je reakce na hrozbu, činnost sycící únavu a odpočinek | inputs=bdělost;činnost | status=pracovni | src=kod, prevzato z MiniMax M4
- RULE.M07.AwakeWindows | formula=jedinec je vzhůru, když hodina leží v některém okně bdělosti; bez oken nespí nikdy | inputs=okna;hodina | status=pracovni | src=kod, prevzato z MiniMax M4

### M07.S7 Činnosti

- ACTREF.Eat | role=participant
- ACTREF.Drink | role=participant
- ACTREF.Rest | role=participant
- ACTREF.Sleep | role=participant

M07 žádnou činnost nevlastní. U Eat a Drink rozhoduje o přípustnosti potravy (EvaluateFood), u Rest a Sleep dodává rytmus a pravidla spánku. Sleep je činnost s účinkem spánku, odlišná od Rest podle docs M07.

### M07.S8 Interakce s ostatními moduly

- preference čte naléhavost hladu z potreby přes M07.OP.EvaluateFood a M03.OP.GetUrgency, jen pro přebití chuti hladem.
- preference čte vzpomínky z pamet přes M08.OP.Recall, jen pro znalost jídla (známé, neznámé, dříve odmítnuté).
- rozvrh čte stupeň únavy z potreby přes M03.OP.GetFatigueStage, jen pro limit spánků.
- rozvrh posílá událost M07.EV.SleepRegistered do potreby, ta podle ní snižuje únavu.
- preference posílá událost M07.EV.FoodRejected do rozhodovani a pamet, ta si může odmítnutí zapamatovat.
- preference posílá událost M07.EV.HabitStrengthened do rozhodovani jako váhu, ne jako příkaz.
- Žádný modul nezapisuje přímo do stavu preference ani rozvrhu. Získané preference zapisuje jen M07.OP.Learn, a to na základě události nebo volání zvenku přes rozhraní.
- Jediný zdroj pravdy pro noc je rozvrh, viz DEV.41. M03 nesmí mít vlastní is_night.

### M07.S9 Scénáře

- SCNREF.SCN.WD.01 | note=start scénáře, vlk má hlad, rozvrh určuje část dne a bdělost
- SCNREF.SCN.WD.03 | note=rozhodnutí vlka, GetActivityWeight řadí přípustné kandidáty

Vlastní test: vstup je vlk v noci (hodina 22, DayPart Night), hlad s naléhavostí 0.95, kandidát na jídlo je maso s toxicitou 0.9 a limitem toxicity 0.0. Očekávaný výsledek je EvaluateFood vrátí nepřijatelné s důvodem toxicita, i když je hlad nad prahem, protože toxicita je tvrdá podmínka. Druhý vstup je stejný vlk, hlad s naléhavostí 0.5 a dříve odmítnuté maso s toxicitou 0. Očekávaný výsledek je nepřijatelné s důvodem dříve odmítnuté, protože hlad je pod prahem 0.9. Třetí vstup je stejný vlk, hlad s naléhavostí 0.95 a dříve odmítnuté maso s toxicitou 0. Očekávaný výsledek je přijatelné se skóre 0, protože hlad nad prahem přebíjí odmítnutí.

### M07.S10 Otevřené body

- OPENREF.OPEN.01 | note=sociální osa ve v1 ovlivňuje doménu Social v preferencích a HomeSite skupiny
- OPENREF.OPEN.02 | note=práh L2 vynuceného Restu používá stupeň únavy, který čte CanSleep
- OPENREF.OPEN.09 | note=jelen ve v1: zda má hlad a žízeň, které čte EvaluateFood
- OPENREF.OPEN.K11 | note=sociální osa ve v1, viz OPEN.01
- OPENREF.OPEN.K14 | note=rozlišení naučené preference, návyku a naučené reakce, viz OPEN.23
- OPENREF.OPEN.21 | note=sezónní posun aktivity a citlivost na měsíční světlo; plny zaznam v CROSS
- OPENREF.OPEN.22 | note=ochota zkusit neznámé jídlo, místo nebo osobu (Neophobia a Neophilia); plny zaznam v CROSS
- OPENREF.OPEN.23 | note=naučené odmítnutí po otravě (AversionLearning) a rozlišení naučené preference, návyku a naučené reakce; plny zaznam v CROSS

### M07.S11 Štítek v1

- V1.M07 | v1=partial | items=GetPreferenceValue, GetActivityWeight, EvaluateFood, Learn, RecordHabit, GetHabit, IsAwakeAt, Update, CanSleep, RegisterSleep, GetIdleActivityKind, schedule_hour, schedule_day_part, schedule_is_awake, sleeps_today, last_sleep_game_hour, acquired_preferences, habit_state

Ve v1 je rozvrh ano (hrubě) a preference jako slot s váhami pro rozhodování. Domovské místo (home_site, SetHomeSite) je později. Sezónní posun, měsíční citlivost a naučené odmítnutí po otravě jsou otevřené (OPEN.21, OPEN.22, OPEN.23).

Štítky po položkách (návrh OPEN.67): každá položka modelu s vlastním štítkem v1.
- V1.M07.01 | item=KEY.preference.acquired_preferences | v1=v1
- V1.M07.02 | item=KEY.preference.habit_state | v1=v1
- V1.M07.03 | item=KEY.preference.home_site | v1=pozdeji
- V1.M07.04 | item=KEY.rozvrh.schedule_hour | v1=v1
- V1.M07.05 | item=KEY.rozvrh.schedule_day_part | v1=v1
- V1.M07.06 | item=KEY.rozvrh.schedule_is_awake | v1=v1
- V1.M07.07 | item=KEY.rozvrh.sleeps_today | v1=v1
- V1.M07.08 | item=KEY.rozvrh.last_sleep_game_hour | v1=v1
- V1.M07.09 | item=M07.OP.GetPreferenceValue | v1=v1
- V1.M07.10 | item=M07.OP.GetActivityWeight | v1=v1
- V1.M07.11 | item=M07.OP.EvaluateFood | v1=v1
- V1.M07.12 | item=M07.OP.Learn | v1=v1
- V1.M07.13 | item=M07.OP.SetHomeSite | v1=pozdeji
- V1.M07.14 | item=M07.OP.RecordHabit | v1=v1
- V1.M07.15 | item=M07.OP.GetHabit | v1=v1
- V1.M07.16 | item=M07.OP.IsAwake | v1=v1
- V1.M07.17 | item=M07.OP.IsAwakeAt | v1=v1
- V1.M07.18 | item=M07.OP.Update | v1=v1
- V1.M07.19 | item=M07.OP.CanSleep | v1=v1
- V1.M07.20 | item=M07.OP.RegisterSleep | v1=v1
- V1.M07.21 | item=M07.OP.GetIdleActivityKind | v1=v1
- V1.M07.22 | item=M07.EV.DayPartChanged | v1=v1
- V1.M07.23 | item=M07.EV.SleepRegistered | v1=v1
- V1.M07.24 | item=M07.EV.HabitStrengthened | v1=v1
- V1.M07.25 | item=M07.EV.FoodRejected | v1=v1
