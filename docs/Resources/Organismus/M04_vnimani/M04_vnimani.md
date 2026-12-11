## M04 Vnímání | ids=vnimani | v1=v1

### M04.S1 Účel

Modul `vnimani` říká, co entita zjistí o okolí a jak snadno ji zjistí ostatní. Drží výstupy (pach, zvuk, viditelnost), vstupy (čich, sluch, zrak jako výseč), ukazatel podezření se třemi fázemi (klid, podezření, zjištěno), seznamy (whitelist, blacklist, seznam zájmu) a výjimky jedince. Podnět vznikne jen při překrytí výstupu jedné bytosti se vstupem druhé; smysly se vyhodnocují společně a rozhoduje nejsilnější podnět. Modul nepočítá prostorovou mřížku ani skupiny a sdílený poplach; to dělá systém světa. Vítr a světlo se v první verzi ignorují.

### M04.S2 Vlastněné stavové klíče

Klíče jsou snake_case a globálně jedinečné v celém modelu; sjednocení pravidla pojmenování dělá CROSS (X2). Klíč pro čas posledního přepočtu byl v kódu `last_update_tick` a kolidoval s klíčem M03; v této specifikaci se přejmenovává na `last_update_tick_vnimani`, viz DEV.09 (rozhodnuto Janem 2026-12-12, přejmenování je provedeno i v kódu). Dopočtené hodnoty se neukládají: fáze pozornosti, efektivní vstupy a výstupy a vnímané entity.

- KEY.vnimani.suspicion | owner=vnimani | type=float | unit=body 0 az 100 | v1=v1 | src=kod
- KEY.vnimani.is_active_sensing | owner=vnimani | type=bool | unit=aktivni vnimani ano nebo ne | v1=v1 | src=kod
- KEY.vnimani.last_update_tick_vnimani | owner=vnimani | type=int | unit=tik, 10 Hz, prejmenovano z last_update_tick kvuli kolizi s M03 | v1=v1 | src=new
- KEY.vnimani.whitelist_overrides | owner=vnimani | type=list | unit=seznam id entit, vyjimky jedince nad pravidly druhu | v1=v1 | src=kod
- KEY.vnimani.blacklist_overrides | owner=vnimani | type=list | unit=seznam id entit, vyjimky jedince nad pravidly druhu | v1=v1 | src=kod
- KEY.vnimani.interest_list | owner=vnimani | type=list | unit=seznam cilu TargetId, Priority, IsActive | v1=v1 | src=kod
- KEY.vnimani.suspicion_source | owner=vnimani | type=record | unit=SourceId;Sense;Direction, nejsilnejsi nedavny podnet | v1=v1 | src=kod

### M04.S3 Závislosti

- DEP.vnimani.identita | kind=req | via=read | uses=M01.OP.HasTag, M01.OP.GetSpecies, M01.OP.GetSex
- DEP.vnimani.anatomie | kind=req | via=read | uses=M02.OP.GetSizeClass

`vnimani` čte z `identita` druh, štítky a pohlaví pro pravidla seznamů a z `anatomie` velikost těla jako základ viditelnosti. Žádné volitelné závislosti. `pohyb` není závislost (zlom cyklu); režim pohybu, poloha a směr jdou jako argument výpočtu od systému světa. Výjimky seznamů posouvají M08 a M09 operacemi, bez zpětné závislosti.

### M04.S4 Operace a události

- M04.OP.Update | in=tick | out=podezreni dopocitane na tik podle uplynuleho casu | pre=tik je vetsi nebo roven last_update_tick_vnimani | err=tik zpet v case | mutates=ano | v1=v1
- M04.OP.AddSuspicion | in=tick;sourceId;sense;strength | out=podezreni zvyseno podle sily, vsimavosti a seznamu | pre=strength 0 az 1, sense je Vision, Hearing nebo Smell | err=strength mimo 0 az 1 | mutates=ano | v1=v1
- M04.OP.SetOngoingStimulus | in=tick;sourceId;sense;strength | out=trvajici podnet ulozen pro prubezne plneni | pre=strength 0 az 1 | err=strength mimo 0 az 1 | mutates=ano | v1=v1
- M04.OP.SetActiveSensing | in=tick;active | out=aktivni vnimani zapnuto nebo vypnuto | pre=nic | err=zadna | mutates=ano | v1=v1
- M04.OP.AddToWhitelist | in=tick;targetId | out=vyjimka jedince pridana na whitelist | pre=nic | err=zadna | mutates=ano | v1=v1
- M04.OP.AddToBlacklist | in=tick;targetId | out=vyjimka jedince pridana na blacklist | pre=nic | err=zadna | mutates=ano | v1=v1
- M04.OP.RemoveFromLists | in=tick;targetId | out=vyjimka jedince odebrana z obou seznamu | pre=nic | err=zadna | mutates=ano | v1=v1
- M04.OP.SetInterest | in=tick;entry | out=cil zajmu ulozen s prioritou a priznakem aktivni | pre=entry ma TargetId a Priority | err=chybejici TargetId | mutates=ano | v1=v1
- M04.OP.GetPerceivedEvents | in=od_tick | out=seznam udalosti vnimani od daneho tiku, Perceived a Alarm | pre=nic | err=zadna | mutates=ne | v1=pozdeji
- M04.OP.GetPerceived | in=nic | out=seznam vnimanych entit, id, sila, vztah | pre=nic | err=zadna | mutates=ne | v1=v1
- M04.OP.GetRelation | in=target | out=Safety, Threat nebo Unlisted podle seznamu | pre=target ma id druhu, stitek nebo id instance | err=zadna | mutates=ne | v1=v1
- M04.OP.GetEffectiveOutputs | in=activity | out=efektivni vystupy, zvuk, viditelnost, pach pro danou cinnost | pre=activity je PerceptionActivity | err=neznama cinnost | mutates=ne | v1=v1
- M04.OP.GetEffectiveInputs | in=nic | out=efektivni vstupy, cich, sluch, zrak | pre=nic | err=zadna | mutates=ne | v1=v1
- M04.OP.ReplacePerceived | in=perceived | out=seznam vnimanych entit nahrazen vysledkem systemu sveta | pre=nic | err=zadna | mutates=ano | v1=v1

- M04.EV.Perceived | producer=svet | consumers=pamet,emoce_nalada,socialni_vazby | payload=entityId;sense;strength;relation | interrupts=none | v1=v1
- M04.EV.Alarm | producer=svet | consumers=vnimani | payload=sourceId;sense;strength | interrupts=none | v1=v1

Událost Perceived vydává systém světa po překročení prahu podezření; modul dodává profil, stav a efektivní výstupy, ale událost sám nevydává. Událost Alarm je sdílený poplach od systému světa; modul ho jen přijme jako podnět přes M04.OP.AddSuspicion. Přerušení činnosti události vnímání nezpůsobují; přerušení řeší M06 z fáze Detected.

### M04.S5 Parametry

- PAR.M04.vision_range | unit=m | default=lan 40; zajic 35; vlk 150; clovek 125; skret 100 | range=kladne | status=rozhodnuto | src=M04 docs, tabulka dat, rozhodnuto 2026-12-06 | code=cs/Willage.Organism/Perception/SpeciesPerception.cs, VisionRangeM
- PAR.M04.vision_angle | unit=stupen | default=lan 310; zajic 340; vlk 250; clovek 200; skret 200 | range=0 az 360 | status=rozhodnuto | src=M04 docs, tabulka dat, rozhodnuto 2026-12-06 | code=cs/Willage.Organism/Perception/SpeciesPerception.cs, VisionAngleDeg
- PAR.M04.hearing_input_radius | unit=m | default=lan 15; zajic 20; vlk 25; clovek 8; skret 10 | range=kladne | status=rozhodnuto | src=M04 docs, tabulka dat, rozhodnuto 2026-12-06 | code=cs/Willage.Organism/Perception/SpeciesPerception.cs, HearingInputRadiusM
- PAR.M04.smell_input_radius | unit=m | default=lan 40; zajic 18; vlk 120; clovek 3; skret 4 | range=kladne | status=rozhodnuto | src=M04 docs, tabulka dat, rozhodnuto 2026-12-06 | code=cs/Willage.Organism/Perception/SpeciesPerception.cs, SmellInputRadiusM
- PAR.M04.sound_output_radius | unit=m | default=lan 6; zajic 2; vlk 3; clovek 8; skret 6 | range=kladne | status=rozhodnuto | src=M04 docs, tabulka dat, hodnota v klidu rovna chuzi | code=cs/Willage.Organism/Perception/SpeciesPerception.cs, SoundOutputRadiusM
- PAR.M04.smell_output_radius | unit=m | default=lan 10; zajic 3; vlk 10; clovek 8; skret 9 | range=kladne | status=rozhodnuto | src=M04 docs, tabulka dat, klid i beh stejny | code=cs/Willage.Organism/Perception/SpeciesPerception.cs, SmellOutputRadiusM
- PAR.M04.visibility_base | unit=nasobek | default=lan 1.0; zajic 0.3; vlk 0.8; clovek 1.0; skret 0.9 | range=kladne | status=rozhodnuto | src=M04 docs, tabulka dat, rucni hodnota druhu, ne vzorec | code=cs/Willage.Organism/Perception/SpeciesPerception.cs, VisibilityBase
- PAR.M04.passive_awareness | unit=procento | default=lan 25; zajic 45; vlk 30; clovek 15; skret 12 | range=0 az 100 | status=rozhodnuto | src=M04 docs, tabulka dat, rozhodnuto 2026-12-06 | code=cs/Willage.Organism/Perception/SpeciesPerception.cs, PassiveAwarenessPercent
- PAR.M04.active_awareness_bonus | unit=procentni bod | default=20 u vsech peti druhu | range=0 az 100 | status=rozhodnuto | src=M04 docs, tabulka dat, bonus bez zdroje, soucast schvaleneho navrhu | code=cs/Willage.Organism/Perception/SpeciesPerception.cs, ActiveAwarenessBonusPercent
- PAR.M04.suspicious_threshold | unit=body | default=30 | range=0 az 100 | status=rozhodnuto | src=M04 docs, tabulka dat, prahy podezreni | code=cs/Willage.Organism/Perception/SpeciesPerception.cs, SuspiciousThreshold
- PAR.M04.detected_threshold | unit=body | default=70 | range=0 az 100 | status=rozhodnuto | src=M04 docs, tabulka dat, prahy podezreni | code=cs/Willage.Organism/Perception/SpeciesPerception.cs, DetectedThreshold
- PAR.M04.detected_return_threshold | unit=body | default=50 | range=0 az 100 | status=rozhodnuto | src=M04 docs, tabulka dat, hystereze | code=cs/Willage.Organism/Perception/SpeciesPerception.cs, DetectedReturnThreshold
- PAR.M04.suspicious_return_threshold | unit=body | default=20 | range=0 az 100 | status=rozhodnuto | src=M04 docs, tabulka dat, hystereze | code=cs/Willage.Organism/Perception/SpeciesPerception.cs, SuspiciousReturnThreshold
- PAR.M04.fill_rate | unit=body za s | default=100 | range=kladne | status=rozhodnuto | src=M04 docs, tabulka dat, pri s rovno 1 | code=cs/Willage.Organism/Perception/SpeciesPerception.cs, FillRatePerSecond
- PAR.M04.decay_rate | unit=body za s | default=5 | range=0 a vice | status=rozhodnuto | src=M04 docs, tabulka dat, Zjisteno 70 az Klid za 14 s | code=cs/Willage.Organism/Perception/SpeciesPerception.cs, DecayRatePerSecond
- PAR.M04.list_multiplier_blacklist | unit=nasobek | default=2 | range=kladne | status=rozhodnuto | src=M04 docs, tabulka dat, t1256 | code=cs/Willage.Organism/Perception/SpeciesPerception.cs, BlacklistListMultiplier
- PAR.M04.list_multiplier_unlisted | unit=nasobek | default=1 | range=kladne | status=rozhodnuto | src=M04 docs, tabulka dat, t1256 | code=cs/Willage.Organism/Perception/SpeciesPerception.cs, UnlistedListMultiplier
- PAR.M04.list_multiplier_whitelist | unit=nasobek | default=0 | range=0 | status=rozhodnuto | src=M04 docs, tabulka dat, t1256 | code=cs/Willage.Organism/Perception/SpeciesPerception.cs, WhitelistListMultiplier
- PAR.M04.activity_multiplier_sound | unit=nasobek | default=stani 0.3; plizeni 0.4; chuze 1.0; poklus 1.6; beh 2.5; sprint 3.5 | range=kladne | status=rozhodnuto | src=M04 docs, tabulka dat, rozhodnuto 2026-12-06 | code=cs/Willage.Organism/Perception/PerceptionActivityMultipliers.cs, PerceptionActivityTables
- PAR.M04.activity_multiplier_visibility | unit=nasobek | default=stani 1.0; plizeni 0.5; chuze 1.0; poklus 1.1; beh 1.3; sprint 1.5 | range=kladne | status=rozhodnuto | src=M04 docs, tabulka dat, rozhodnuto 2026-12-06 | code=cs/Willage.Organism/Perception/PerceptionActivityMultipliers.cs, PerceptionActivityTables
- PAR.M04.default_whitelist | unit=pravidlo | default=lan jelen_evropsky; zajic nic; vlk nic; clovek clovek; skret nic | range=druh nebo stitek | status=navrh | src=M04 docs, tabulka dat, navrh podle simulace | code=cs/Willage.Organism/Perception/SpeciesPerception.cs, DefaultWhitelist
- PAR.M04.default_blacklist | unit=pravidlo | default=lan vlk_obecny a stitek dravec; zajic vlk_obecny a stitek dravec; vlk nic; clovek vlk_obecny a stitek dravec; skret nic | range=druh nebo stitek | status=navrh | src=M04 docs, tabulka dat, navrh podle simulace | code=cs/Willage.Organism/Perception/SpeciesPerception.cs, DefaultBlacklist

### M04.S6 Pravidla a vzorce

- RULE.M04.StimulusStrength | formula=s je 1 minus d deleno R_eff, ohraniceno na 0 az 1, pri d vetsim nebo rovnem R_eff je s rovno 0 | inputs=d;R_eff | status=rozhodnuto | src=doc
- RULE.M04.EffectiveVisionRadius | formula=R_eff pro zrak je VisionRange pozorovatele krat VisibilityBase cile krat nasobic viditelnosti cinnosti cile, cil musi lezet ve vyseci VisionAngleDeg kolem smeru tela, za zady je s zraku 0 | inputs=VisionRange;VisibilityBase;nasobic cinnosti;VisionAngleDeg | status=rozhodnuto | src=doc
- RULE.M04.EffectiveHearingRadius | formula=R_eff pro sluch je HearingInputRadius pozorovatele plus SoundOutputRadius cile krat nasobic zvuku cinnosti cile | inputs=HearingInputRadius;SoundOutputRadius;nasobic cinnosti | status=rozhodnuto | src=doc
- RULE.M04.EffectiveSmellRadius | formula=R_eff pro cich je SmellInputRadius pozorovatele plus SmellOutputRadius cile, pach se cinnosti v prvni verzi nemeni, vitr se ignoruje | inputs=SmellInputRadius;SmellOutputRadius | status=rozhodnuto | src=doc
- RULE.M04.SuspicionRate | formula=dS/dt je FillRate krat s krat (Passive plus Active pri aktivnim vnimani) deleno 100 krat L minus DecayRate, S je ohraniceno na 0 az 100, L je blacklist 2, nezarazeny 1, whitelist 0 | inputs=s;PassiveAwareness;ActiveAwarenessBonus;L;FillRate;DecayRate | status=rozhodnuto | src=doc
- RULE.M04.Phase | formula=z Calm na Suspicious pri S 30 a vice, ze Suspicious na Detected pri S 70 a vice, zpet Detected na Suspicious pod 50, Suspicious na Calm pod 20, na hranici se drzi vyssi faze, dokud hodnota neklesne pod prah navratu | inputs=suspicion | status=rozhodnuto | src=doc
- RULE.M04.StrongestStimulus | formula=zdroj podezreni je smysl a entita s nejsilnejsim s ze tri smyslu, smysly se vyhodnocuji spolecne | inputs=s zrak;sluch;cich | status=rozhodnuto | src=doc
- RULE.M04.Relation | formula=vztah je Safety kdyz je cil na whitelistu, Threat kdyz je na blacklistu, jinak Unlisted, vyjimka jedince prebiji pravidlo druhu, na stejne vrstve ma prednost blacklist pred whitelistem | inputs=whitelist;blacklist;cil | status=rozhodnuto | src=kod
- RULE.M04.VisionCone | formula=cíl je ve výseči, když |azimut - směr| <= úhel zraku / 2; 0 stupňů je +Z, azimut roste po směru hodinových ručiček | inputs=směr;azimut;úhel | status=rozhodnuto | src=kod, prevzato z MiniMax M4
- RULE.M04.SafeRelationNoFill | formula=u vztahu bezpečí je násobič plnění 0, podezření se neplní, klesá dál přirozeně | inputs=vztah | status=rozhodnuto | src=kod, prevzato z MiniMax M4

### M04.S7 Činnosti

Modul vlastní žádnou činnost; vnímání je vstup rozhodování a činnosti ho jen čtou. Modul je účastníkem činností, které na vnímání závisí. Plné záznamy ACT píše CROSS.

- ACTREF.Hunt | role=participant
- ACTREF.Escape | role=participant
- ACTREF.Search | role=participant
- ACTREF.Explore | role=participant

### M04.S8 Interakce s ostatními moduly

| Kdo | Co čte z M04 / co volá | Přes jaké OP | Zápis do cizího stavu |
| --- | --- | --- | --- |
| rozhodovani (M06) | vnímané entity s vztahem a silou, podezření a fázi | M04.OP.GetPerceived, M04.OP.GetRelation | žádný, jen čtení |
| pamet (M08) | událost Perceived při překročení prahu | M04.EV.Perceived | žádný, událost |
| emoce_nalada (M10) | fáze a podezření pro úlek | M04.EV.Perceived | žádný, událost |
| socialni_vazby (M09) | událost Perceived | M04.EV.Perceived | žádný, událost |
| pohyb (M05) | nic formálně; systém světa čte způsob pohybu a předá ho jako argument | M04.OP.GetEffectiveOutputs | žádný |
| svet | efektivní výstupy pro překrytí, přijímá poplach | M04.OP.GetEffectiveOutputs, M04.OP.AddSuspicion | systém světa volá AddSuspicion, to je volání operace vlastníka, ne přímý zápis |

Seznamy určují reakci, ne to, zda se vnímání počítá; vnímání běží u všech. Whitelist podezření neplní, nezařazený plní normálně, blacklist zrychleně.

### M04.S9 Scénáře

- SCNREF.SCN.WD.04 | role=hledani, korist neni vnimana, smysly spolecne, nejsilnejsi podnet
- SCNREF.SCN.WD.05 | role=korist vnimana, vyhodnoceni cile, vzdalenost, velikost a dostupnost, riziko ne
- SCNREF.SCN.WD.06 | role=priblizeni a plizeni, faze podezreni jelena klid, podezreni, Detected
- SCNREF.SCN.WD.07 | role=vetev A, korist pri plizeni zmizi z vnimani, vzdani a pauza 600 s
- SCNREF.SCN.WD.08 | role=vetev B, jelen dosahne Detected, L1 Escape prerusi Eat

Vlastní test: vstup je laň s pasivní všímavostí 25 procent, prahem Detected 70 a kráčející vlk ve vzdálenosti 33 m. Očekávaný výsledek: efektivní dosah čichu je 50 m (40 plus 10), síla čichového podnětu je 0,34 (1 minus 33 děleno 50), vlk je na blacklistu laně, takže L je 2 a podezření roste rychlostí 12 bodů za sekundu (100 krát 0,34 krát 25 děleno 100 krát 2 minus 5). Bez podnětu klesne podezření ze 70 pod 20 za 10 sekund poklesem 5 bodů za sekundu a fáze spadne do Calm až pod 20. Cíl za zády laně mimo výseč 310 stupňů není zrakem vidět, i když je v dosahu 40 m.

### M04.S10 Otevřené body

- OPENREF.OPEN.59 | note=vychozi whitelist lane je cely druh jelen_evropsky vcetne samce; plny zaznam v CROSS
- OPENREF.OPEN.01 | topic=socialni osa ve v1, vnimani ostatnich vlku a prislusnost ke skupine, plny zaznam pise CROSS | refs=zadani sekce 5
- OPENREF.OPEN.09 | topic=ma jelen ve v1 jen vnimani a utek, nebo i vlastni hlad, zizen a unavu, plny zaznam pise CROSS | refs=zadani sekce 5
- C30 poznamka: slovo Safety ma tri vyznamy. V tomto modulu je RelationKind.Safety whitelist v seznamech: cil na whitelistu je klid a podezreni se neplni. V M03 je Safety potreba Bezpeci (KEY.potreby.safety). V M10 je safety faktor nalady. Vyznamy se nesmi plest; M04.OP.GetRelation vraci Safety jen jako vztah podle seznamu, ne jako potrebu.
- DEVREF.DEV.09 | note=M04.S2, KEY.vnimani.last_update_tick_vnimani; plny zaznam v CROSS
- DEVREF.DEV.10 | note=M04.S6, RULE.M04.SuspicionRate; plny zaznam v CROSS
- DEVREF.DEV.11 | note=M04.S6, RULE.M04.Relation; plny zaznam v CROSS

### M04.S11 Štítek v1

- V1.M04 | v1=v1 | items=KEY.vnimani.suspicion, KEY.vnimani.is_active_sensing, KEY.vnimani.last_update_tick_vnimani, KEY.vnimani.whitelist_overrides, KEY.vnimani.blacklist_overrides, KEY.vnimani.interest_list, KEY.vnimani.suspicion_source, M04.OP.Update, M04.OP.AddSuspicion, M04.OP.SetOngoingStimulus, M04.OP.SetActiveSensing, M04.OP.AddToWhitelist, M04.OP.AddToBlacklist, M04.OP.RemoveFromLists, M04.OP.SetInterest, M04.OP.GetPerceived, M04.OP.GetRelation, M04.OP.GetEffectiveOutputs, M04.OP.GetEffectiveInputs, M04.OP.ReplacePerceived, M04.EV.Perceived, M04.EV.Alarm, PAR.M04.vision_range, PAR.M04.vision_angle, PAR.M04.hearing_input_radius, PAR.M04.smell_input_radius, PAR.M04.sound_output_radius, PAR.M04.smell_output_radius, PAR.M04.visibility_base, PAR.M04.passive_awareness, PAR.M04.active_awareness_bonus, PAR.M04.suspicious_threshold, PAR.M04.detected_threshold, PAR.M04.detected_return_threshold, PAR.M04.suspicious_return_threshold, PAR.M04.fill_rate, PAR.M04.decay_rate, PAR.M04.list_multiplier_blacklist, PAR.M04.list_multiplier_unlisted, PAR.M04.list_multiplier_whitelist, PAR.M04.activity_multiplier_sound, PAR.M04.activity_multiplier_visibility, RULE.M04.StimulusStrength, RULE.M04.EffectiveVisionRadius, RULE.M04.EffectiveHearingRadius, RULE.M04.EffectiveSmellRadius, RULE.M04.SuspicionRate, RULE.M04.Phase, RULE.M04.StrongestStimulus, RULE.M04.Relation

Štítky po položkách (návrh OPEN.67): každá položka modelu s vlastním štítkem v1.
- V1.M04.01 | item=KEY.vnimani.suspicion | v1=v1
- V1.M04.02 | item=KEY.vnimani.is_active_sensing | v1=v1
- V1.M04.03 | item=KEY.vnimani.last_update_tick_vnimani | v1=v1
- V1.M04.04 | item=KEY.vnimani.whitelist_overrides | v1=v1
- V1.M04.05 | item=KEY.vnimani.blacklist_overrides | v1=v1
- V1.M04.06 | item=KEY.vnimani.interest_list | v1=v1
- V1.M04.07 | item=KEY.vnimani.suspicion_source | v1=v1
- V1.M04.08 | item=M04.OP.Update | v1=v1
- V1.M04.09 | item=M04.OP.AddSuspicion | v1=v1
- V1.M04.10 | item=M04.OP.SetOngoingStimulus | v1=v1
- V1.M04.11 | item=M04.OP.SetActiveSensing | v1=v1
- V1.M04.12 | item=M04.OP.AddToWhitelist | v1=v1
- V1.M04.13 | item=M04.OP.AddToBlacklist | v1=v1
- V1.M04.14 | item=M04.OP.RemoveFromLists | v1=v1
- V1.M04.15 | item=M04.OP.SetInterest | v1=v1
- V1.M04.16 | item=M04.OP.GetPerceivedEvents | v1=pozdeji
- V1.M04.17 | item=M04.OP.GetPerceived | v1=v1
- V1.M04.18 | item=M04.OP.GetRelation | v1=v1
- V1.M04.19 | item=M04.OP.GetEffectiveOutputs | v1=v1
- V1.M04.20 | item=M04.OP.GetEffectiveInputs | v1=v1
- V1.M04.21 | item=M04.OP.ReplacePerceived | v1=v1
- V1.M04.22 | item=M04.EV.Perceived | v1=v1
- V1.M04.23 | item=M04.EV.Alarm | v1=v1
