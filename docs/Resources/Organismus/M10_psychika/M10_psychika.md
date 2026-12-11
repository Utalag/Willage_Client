## M10 Psychika | ids=povaha_rysy,emoce_nalada,presvedceni | v1=partial

### M10.S1 Účel

Modul M10 vlastní psychiku jedince ve třech vrstvách, které se nesmí slít: povahu (dlouhodobé rysy), emoce (reakce na událost) a náladu se stresem (střednědobý stav), plus přesvědčení jako jednu osu. Rysy jen modifikují vyhodnocení, nejsou příkazy: agresivita není automaticky násilí a žádné pevné archetypy ani nové rysy typu Kleptomania bez prokázání nevznikají. Modul nevlastní potřeby (ty vlastní M03), nevlastní vzpomínky (ty vlastní M08), nevlastní vztahy (ty vlastní M09) ani rozhodnutí o činnosti (to vlastní M06). Nálada nenařizuje útěk, jen mění ochotu riskovat, komunikovat a hledat bezpečí.

### M10.S2 Vlastněné stavové klíče

- KEY.povaha_rysy.personality_acquired | owner=povaha_rysy | type=list | unit=položky AcquiredTraitDelta | v1=v1 | src=kod
- KEY.povaha_rysy.personality_temperament | owner=povaha_rysy | type=string | unit=štítek temperamentu snake_case nebo null | v1=v1 | src=kod
- KEY.emoce_nalada.emotion_states | owner=emoce_nalada | type=list | unit=položky EmotionalState | v1=pozdeji | src=kod
- KEY.emoce_nalada.mood_factors | owner=emoce_nalada | type=list | unit=položky MoodFactorInstance | v1=pozdeji | src=kod
- KEY.emoce_nalada.mood_state | owner=emoce_nalada | type=record | unit=stav nálady (Happiness minus 100 až 100, Stress 0 až 100, MoodType) | v1=pozdeji | src=kod
- KEY.emoce_nalada.emotions_last_update_tick | owner=emoce_nalada | type=int | unit=tik | v1=pozdeji | src=kod
- KEY.presvedceni.conviction | owner=presvedceni | type=float | unit=hodnota minus 100 až 100 | v1=pozdeji | src=kod

Vrozená část rysu (druh plus genetika) je definice druhu, ne stavový klíč instance, proto tu nemá KEY. MoodType je dopočítaný štítek z prahů, ne uložený zdroj pravdy. ConvictionBand je dopočítané pásmo z hodnoty conviction.

### M10.S3 Závislosti

- DEP.povaha_rysy.vnimani | kind=opt | via=read | uses=M04.OP.GetPerceivedEvents
- DEP.povaha_rysy.socialni_vazby | kind=event | via=event | uses=M09.EV.RelationshipChanged
- DEP.povaha_rysy.potreby | kind=event | via=event | uses=M03.EV.NeedUrgencyChanged
- DEP.povaha_rysy.pamet | kind=event | via=event | uses=M08.EV.TraitDeltaRecorded
- DEP.emoce_nalada.vnimani | kind=opt | via=read | uses=M04.OP.GetPerceivedEvents
- DEP.emoce_nalada.socialni_vazby | kind=event | via=event | uses=M09.EV.RelationshipChanged
- DEP.emoce_nalada.potreby | kind=event | via=event | uses=M03.EV.NeedUrgencyChanged
- DEP.presvedceni.pamet | kind=event | via=event | uses=M08.EV.MemoryRecorded

Závislosti na socialni_vazby, potreby a pamet jsou jen událostní, aby nevznikl cyklus M03 proti M10 a M08, M09, M10 (viz DEV.59 a OPEN.05). Čtení stavu vnímání je volitelné: bez vnímání emoce nevznikají z pozorování. Kadence: povaha_rysy pomalá úroveň, emoce_nalada zhruba po sekundě pro emoce a pomalá úroveň pro náladu (viz DEV.54), presvedceni jen na událost. Všechny kadence jsou pracovní hodnoty z kódu.

### M10.S4 Operace a události

- M10.OP.GetInnate | in=traitId | out=vrozená hodnota rysu 0 až 100 | pre=druh rys zná | err=druh rys nezná | mutates=ne | v1=v1
- M10.OP.GetAcquired | in=traitId | out=součet získaných změn rysu | pre=druh rys zná | err=druh rys nezná | mutates=ne | v1=v1
- M10.OP.GetEmotionState | in=zadny | out=aktualni emoce vcetne strachu a nalada | pre=nic | err=zadna | mutates=ne | v1=pozdeji
- M10.OP.GetEffective | in=traitId | out=výsledný rys 0 až 100 | pre=druh rys zná | err=druh rys nezná | mutates=ne | v1=v1
- M10.OP.AddAcquired | in=tick;traitId;delta;sourceKind | out=AcquiredTraitDelta | pre=rys je známý; delta je v rozsahu minus 100 až 100 | err=neznámý rys nebo delta mimo rozsah | mutates=ano | v1=v1
- M10.OP.SetTemperament | in=temperament nebo null | out=žádný | pre=štítek je platné id nebo null | err=neplatný štítek | mutates=ano | v1=v1
- M10.OP.AddEmotion | in=tick;category;intensity;durationGameHours;trigger;sourceEntityId;emotionId | out=EmotionalState | pre=druh kategorii simuluje; intenzita 0 až 100 | err=druh kategorii nesimuluje nebo intenzita mimo rozsah | mutates=ano | v1=pozdeji
- M10.OP.SetMoodFactor | in=tick;factorId;value | out=žádný | pre=druh má faktor v profilu | err=druh faktor nemá | mutates=ano | v1=pozdeji
- M10.OP.RemoveMoodFactor | in=tick;factorId | out=ano nebo ne | pre=faktor je platné id | err=neplatný faktor | mutates=ano | v1=pozdeji
- M10.OP.GetMoodTarget | in=žádný | out=cílová nálada minus 100 až 100 | pre=žádný | err=žádný | mutates=ne | v1=pozdeji
- M10.OP.Update | in=tick | out=žádný | pre=tik neběží zpět | err=tik běží zpět | mutates=ano | v1=pozdeji
- M10.OP.ShiftConviction | in=tick;delta | out=žádný | pre=druh přesvědčení zapojuje | err=druh přesvědčení nezapojuje | mutates=ano | v1=pozdeji
- M10.OP.SetConviction | in=tick;value | out=žádný | pre=druh přesvědčení zapojuje; hodnota minus 100 až 100 | err=druh přesvědčení nezapojuje nebo hodnota mimo rozsah | mutates=ano | v1=pozdeji
- M10.OP.GetConvictionBand | in=value | out=pásmo přesvědčení | pre=hodnota minus 100 až 100 | err=hodnota mimo rozsah | mutates=ne | v1=pozdeji
- M10.EV.EmotionAdded | producer=emoce_nalada | consumers=pamet,rozhodovani,socialni_vazby | payload=category;intensity;trigger;sourceEntityId | interrupts=none | v1=pozdeji
- M10.EV.FearRaised | producer=emoce_nalada | consumers=potreby,pamet | payload=intensity;sourceEntityId | interrupts=none | v1=pozdeji
- M10.EV.MoodChanged | producer=emoce_nalada | consumers=rozhodovani | payload=happiness;stress;moodType | interrupts=none | v1=pozdeji
- M10.EV.StressThresholdCrossed | producer=emoce_nalada | consumers=rozhodovani | payload=stress;threshold | interrupts=none | v1=pozdeji
- M10.EV.ConvictionShifted | producer=presvedceni | consumers=rozhodovani | payload=value;band | interrupts=none | v1=pozdeji

Emoce nikdy nepřerušují činnost přímo. Strach se do potřeby Bezpečí dostává jen přes událost M10.EV.FearRaised, kterou čte M03; M10 do stavu M03 nezapisuje (viz DEV.55).

### M10.S5 Parametry

- PAR.M10.trait_min | unit=hodnota rysu | default=0.0 | range=0 až 100 | status=rozhodnuto | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Psychology/PersonalityRules.cs MinTrait
- PAR.M10.trait_max | unit=hodnota rysu | default=100.0 | range=0 až 100 | status=rozhodnuto | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Psychology/PersonalityRules.cs MaxTrait
- PAR.M10.emotion_intensity_decay_per_game_hour | unit=síla za herní hodinu | default=120.0 | range=0 až neomezeno | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Psychology/SpeciesEmotions.cs EmotionIntensityDecayPerGameHour
- PAR.M10.mood_rate_per_game_hour | unit=konstanta k za herní hodinu | default=0.5 | range=0 až neomezeno | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Psychology/SpeciesEmotions.cs MoodRatePerGameHour
- PAR.M10.stress_rate_per_game_hour | unit=konstanta k za herní hodinu | default=1.0 | range=0 až neomezeno | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Psychology/SpeciesEmotions.cs StressRatePerGameHour
- PAR.M10.stress_from_negative_mood | unit=podíl 0 až 1 | default=1.0 | range=0 až 1 | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Psychology/SpeciesEmotions.cs StressFromNegativeMood
- PAR.M10.stress_from_fear | unit=podíl 0 až 1 | default=0.5 | range=0 až 1 | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Psychology/SpeciesEmotions.cs StressFromFear
- PAR.M10.mood_stressed_threshold | unit=stres 0 až 100 | default=80.0 | range=0 až 100 | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Psychology/MoodRules.cs StressedThreshold
- PAR.M10.mood_tense_threshold | unit=stres 0 až 100 | default=50.0 | range=0 až 100 | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Psychology/MoodRules.cs TenseThreshold
- PAR.M10.mood_depressed_threshold | unit=štěstí minus 100 až 100 | default=-60.0 | range=minus 100 až 100 | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Psychology/MoodRules.cs DepressedThreshold
- PAR.M10.mood_sad_threshold | unit=štěstí minus 100 až 100 | default=-25.0 | range=minus 100 až 100 | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Psychology/MoodRules.cs SadThreshold
- PAR.M10.mood_apathetic_threshold | unit=štěstí minus 100 až 100 | default=-10.0 | range=minus 100 až 100 | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Psychology/MoodRules.cs ApatheticThreshold
- PAR.M10.mood_excited_threshold | unit=štěstí minus 100 až 100 | default=60.0 | range=minus 100 až 100 | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Psychology/MoodRules.cs ExcitedThreshold
- PAR.M10.mood_happy_threshold | unit=štěstí minus 100 až 100 | default=25.0 | range=minus 100 až 100 | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Psychology/MoodRules.cs HappyThreshold
- PAR.M10.conviction_default | unit=hodnota minus 100 až 100 | default=0.0 | range=minus 100 až 100 | status=navrh | src=doc | code=minimax-ea02b90/cs/Willage.Organism/Psychology/SpeciesConviction.cs DefaultConviction
- PAR.M10.conviction_band_lawful_evil_max | unit=hodnota | default=-61.0 | range=minus 100 až 100 | status=navrh | src=doc | code=minimax-ea02b90/cs/Willage.Organism/Psychology/ConvictionModule.cs GetBand
- PAR.M10.conviction_band_chaotic_evil_max | unit=hodnota | default=-21.0 | range=minus 100 až 100 | status=navrh | src=doc | code=minimax-ea02b90/cs/Willage.Organism/Psychology/ConvictionModule.cs GetBand
- PAR.M10.conviction_band_neutral_max | unit=hodnota | default=20.0 | range=minus 100 až 100 | status=navrh | src=doc | code=minimax-ea02b90/cs/Willage.Organism/Psychology/ConvictionModule.cs GetBand
- PAR.M10.conviction_band_chaotic_good_max | unit=hodnota | default=60.0 | range=minus 100 až 100 | status=navrh | src=doc | code=minimax-ea02b90/cs/Willage.Organism/Psychology/ConvictionModule.cs GetBand
- PAR.M10.conviction_active | unit=ano nebo ne | default=true | range=true;false | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Psychology/SpeciesConviction.cs IsActive
- PAR.M10.cadence_emotions | unit=s | default=1 | range=kladne | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Psychology/EmotionsModule.cs
- PAR.M10.cadence_personality | unit=herni minuta | default=10 | range=kladne | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Psychology/PersonalityModule.cs
- PAR.M10.cadence_conviction | unit=udalost | default=na udalost | range=na udalost | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Psychology/ConvictionModule.cs

Rozhodnutý je jen vzorec Effective = clamp(Innate plus Acquired) na rozsah rysu 0 až 100 (Jan, t1299u). Škála štěstí, prahy štítků nálady a výpočet stresu jsou pracovní (viz DEV.53 a DEV.54). Hranice pásem přesvědčení jsou z docs M10 (Spolecne Tvor, t1216), status navrh.
- PAR.M10.emotion_categories | unit=seznam | default=radost, smutek, strach, vztek, překvapení, odpor, náklonnost, klid | range=uzavřený výčet osmi hodnot | status=pracovni | src=MiniMax M4 (docs M10) | code=Psychology/EmotionCategory.cs EmotionCategory

### M10.S6 Pravidla a vzorce

Výroky z kódu (src=kod, zdroj je uvedený soubor a metoda):

- RULE.M10.EffectiveTrait | formula=výsledný rys = clamp(vrozená část plus získaná část, 0, 100); vrozená část = hodnota druhu plus korekce genetiky, ořezaná na 0 až 100 | inputs=SpeciesPersonality; PersonalityGenes; AcquiredTraitDelta | status=rozhodnuto | src=kod
- RULE.M10.MoodTarget | formula=cílová nálada = suma (hodnota faktoru krát váha krát citlivost) děleno suma (váha krát citlivost); bez faktorů s kladnou váhou je 0; výsledek minus 100 až 100 | inputs=MoodFactorInstance; MoodFactorProfile | status=navrh | src=kod
- RULE.M10.MoodApproach | formula=hodnota po čase = současná plus (cíl minus současná) krát (1 minus e na minus k krát herní hodiny) | inputs=current; target; ratePerGameHour; gameHours | status=navrh | src=kod
- RULE.M10.StressTarget | formula=cílový stres = clamp(záporná část cílové nálady krát StressFromNegativeMood plus síla strachu krát StressFromFear, 0, 100) | inputs=moodTarget; fearIntensity | status=pracovni | src=kod
- RULE.M10.MoodType | formula=stres nad 80 je Stressed, nad 50 Tense; štěstí pod minus 60 je Depressed, pod minus 25 Sad, pod minus 10 Apathetic; nad 60 Excited, nad 25 Happy; jinak kladné štěstí je Calm a nula a méně je Neutral | inputs=happiness; stress | status=pracovni | src=kod
- RULE.M10.EmotionMerge | formula=stejná emoce vůči stejnému původci se nesčítá jako nová položka: intenzita se sečte a ořeže na 0 až 100, trvání je delší z obou | inputs=EmotionalState; SourceEntityId | status=navrh | src=kod
- RULE.M10.EmotionDecay | formula=intenzita klesá o EmotionIntensityDecayPerGameHour za herní hodinu a trvání klesá o herní hodiny; při intenzitě 0 a méně nebo trvání 0 a méně emoce zmizí | inputs=EmotionalState; gameHours | status=pracovni | src=kod
- RULE.M10.ConvictionBand | formula=hodnota do minus 61 je LawfulEvil, do minus 21 ChaoticEvil, do 20 Neutral, do 60 ChaoticGood, jinak LawfulGood | inputs=conviction | status=navrh | src=kod

Porovnání s konceptem: vrstvy osobnost, emoce, nálada a duševní zdraví se nesmí slít (match, docs M10). Vzorec Effective a vlastnictví emocí, nálady a rysů jen tímto modulem odpovídají t1299u a t1319u (match). Škála štěstí, kadence nálady a výpočet stresu se liší (conflict, viz DEV.53 a DEV.54). Strach z M10 nezvedá Safety v M03, kód nemá napojení (conflict, viz DEV.55).

Upravená verze:

- RULE.M10.HappinessScale | formula=štěstí Happiness je minus 100 až 100 ve všech vrstvách; starší škála 0 až 100 ze ZivaBytost se nepoužívá | inputs=mood_state | status=navrh | src=new
- RULE.M10.MoodCadenceSplit | formula=emoce se přepočítávají zhruba po sekundě, nálada (Happiness a Stress) pomalou kadencí 10 herních minut; jeden modul má dvě kadence podle vrstvy | inputs=emotion_states; mood_state | status=navrh | src=new
- RULE.M10.FearToSafety | formula=strach se do potřeby Bezpečí dostává jen přes událost M10.EV.FearRaised; M03 událost přijme a sama zvedne potřebu Bezpečí; M10 do stavu M03 nezapisuje a strach sám o sobě není potřeba | inputs=EmotionalState Fear; M10.EV.FearRaised | status=navrh | src=new
- RULE.M10.TraitsModifyOnly | formula=rysy jen modifikují vyhodnocení v M06 a v EventReactionProfile; rys nikdy sám nevyvolá činnost a nevytváří pevný archetyp | inputs=GetEffective; M06 utility | status=rozhodnuto | src=koncept

Odchylky od kódu a konceptu:

- DEVREF.DEV.53 | note=M10.S5 PAR.M10.mood_depressed_threshold až PAR.M10.mood_happy_threshold a RULE.M10.HappinessScale; plny zaznam v CROSS
- DEVREF.DEV.54 | note=M10.S3 kadence a RULE.M10.MoodCadenceSplit; plny zaznam v CROSS
- DEVREF.DEV.55 | note=M10.S4 EV FearRaised a RULE.M10.FearToSafety; plny zaznam v CROSS
- DEVREF.DEV.56 | note=M10.S2 KEY.emoce_nalada.mood_factors a S8; plny zaznam v CROSS
- DEVREF.DEV.57 | note=M10.S2 KEY.povaha_rysy.personality_acquired a M08 KEY.pamet.acquired_trait_deltas; plny zaznam v CROSS
- DEVREF.DEV.58 | note=M10.S6 RULE.M10.TraitsModifyOnly; plny zaznam v CROSS
- DEVREF.DEV.59 | note=M10.S3 DEP.povaha_rysy.potreby, DEP.povaha_rysy.pamet, DEP.emoce_nalada.potreby a DEP.presvedceni.pamet; plny zaznam v CROSS
- RULE.M10.MoodLabel | formula=štítek: stres >= 80 Ve stresu; stres >= 50 Napjatý; štěstí <= -60 Depresivní; štěstí <= -25 Smutný; štěstí <= -10 Apatický; štěstí >= 60 Nadšený; štěstí >= 25 Šťastný; štěstí > 0 Klidný; jinak Neutrální | inputs=štěstí;stres | status=pracovni | src=kod, prevzato z MiniMax M4 | code=Psychology/MoodRules.cs GetMoodType | compare=conflict

### M10.S7 Činnosti

- ACTREF.Fight | role=participant
- ACTREF.Escape | role=participant
- ACTREF.Play | role=participant
- ACTREF.Learn | role=participant
- ACTREF.SocialContact | role=participant

M10 žádnou činnost nevlastní. U Fight a Escape dodává rysy odvahy a bázlivosti a emoci strach jako modifikátory vyhodnocení, u Play zvědavost, u Learn sklon k učení, u SocialContact společenskost. Rys nikdy činnost sám nevyvolá.

### M10.S8 Interakce s ostatními moduly

- povaha_rysy čte vnímané události z vnimani přes M04.OP.GetPerceivedEvents pro EventReactionProfile.
- povaha_rysy přijímá události M09.EV.RelationshipChanged, M03.EV.NeedUrgencyChanged a M08.EV.TraitDeltaRecorded; stav M09, M03 ani M08 nečte.
- emoce_nalada čte vnímané události z vnimani přes M04.OP.GetPerceivedEvents jako spouštěče emocí.
- emoce_nalada přijímá události M09.EV.RelationshipChanged a M03.EV.NeedUrgencyChanged; stav M09 ani M03 nečte.
- presvedceni přijímá událost M08.EV.MemoryRecorded; stav pamet nečte.
- emoce_nalada posílá události M10.EV.EmotionAdded do pamet, rozhodovani a socialni_vazby, M10.EV.FearRaised do potreby a pamet, M10.EV.MoodChanged a M10.EV.StressThresholdCrossed do rozhodovani.
- presvedceni posílá událost M10.EV.ConvictionShifted do rozhodovani.
- povaha_rysy je jediný modul, který smí měnit rysy; M08 posílá jen evidenci přes M08.EV.TraitDeltaRecorded.
- Faktor nálady safety se jmenuje přesně mood factor safety, viz DEV.56. Strach vůči jedinci v M09 není emoce strach v M10.

### M10.S9 Scénáře

- SCNREF.SCN.WD.03 | note=rozhodnutí vlka, rysy modifikují vyhodnocení kandidátů
- SCNREF.SCN.WD.06 | note=fáze podezření jelena, strach roste a M10 vysílá FearRaised
- SCNREF.WD10 | note=boj z jiného stavu, spící zvíře, strach a stres

Vlastní test: vstup je jelen s rysem bázlivost (fearfulness) 80 a strachem s intenzitou 60 po vnímání vlka. Očekávaný výsledek je AddEmotion zapíše emoci Fear s intenzitou 60, FearRaised odejde do M03, nálada se posune k zápornému cíli a stres roste podle RULE.M10.StressTarget. Druhý vstup je tentýž jelen po 1 herní hodině bez nového podnětu s úbytkem intenzity 120.0 za hodinu. Očekávaný výsledek je intenzita strachu 0 a emoce zmizí, protože úbytek 120 za hodinu je větší než 60.

### M10.S10 Otevřené body

- OPENREF.OPEN.05 | note=lámání cyklů M08, M09, M10 a M03 proti M10, plný záznam je v M08.S10
- OPENREF.OPEN.09 | note=jelen ve v1, zda má hlad a žízeň, které vstupují do faktorů nálady
- OPENREF.OPEN.K02 | note=zda Mysl dostane sloty (hra, učení, zvědavost jako potřeba, nebo jen spouštěče)
- OPENREF.OPEN.K13 | note=ktere lidské osobnostní popisy mají být samostatné numerické rysy, viz OPEN.28
- OPENREF.OPEN.28 | note=ktere lidské osobnostní popisy v M10 mají být samostatné numerické rysy a které pouze interpretace kombinace skóre; plny zaznam v CROSS
- OPENREF.OPEN.29 | note=zda zvěř vždy zapojuje presvedceni; plny zaznam v CROSS
- OPENREF.OPEN.30 | note=pole MentalHealthState, práh stresu a typ zhroucení (StressThreshold a BreakdownType); plny zaznam v CROSS

### M10.S11 Štítek v1

- V1.M10 | v1=partial | items=GetInnate, GetAcquired, GetEffective, AddAcquired, SetTemperament, personality_acquired, personality_temperament

Ve v1 je povaha_rysy hrubě (dvanáct základních rysů 0 až 100, vzorec Effective, štítek temperamentu). Emoce, nálada, stres a přesvědčení jsou později: emoce_nalada je slot, presvedceni je u zvěře otevřené (OPEN.29). Duševní zdraví je jen slot (OPEN.30).

Štítky po položkách (návrh OPEN.67): každá položka modelu s vlastním štítkem v1.
- V1.M10.01 | item=KEY.povaha_rysy.personality_acquired | v1=v1
- V1.M10.02 | item=KEY.povaha_rysy.personality_temperament | v1=v1
- V1.M10.03 | item=KEY.emoce_nalada.emotion_states | v1=pozdeji
- V1.M10.04 | item=KEY.emoce_nalada.mood_factors | v1=pozdeji
- V1.M10.05 | item=KEY.emoce_nalada.mood_state | v1=pozdeji
- V1.M10.06 | item=KEY.emoce_nalada.emotions_last_update_tick | v1=pozdeji
- V1.M10.07 | item=KEY.presvedceni.conviction | v1=pozdeji
- V1.M10.08 | item=M10.OP.GetInnate | v1=v1
- V1.M10.09 | item=M10.OP.GetAcquired | v1=v1
- V1.M10.10 | item=M10.OP.GetEmotionState | v1=pozdeji
- V1.M10.11 | item=M10.OP.GetEffective | v1=v1
- V1.M10.12 | item=M10.OP.AddAcquired | v1=v1
- V1.M10.13 | item=M10.OP.SetTemperament | v1=v1
- V1.M10.14 | item=M10.OP.AddEmotion | v1=pozdeji
- V1.M10.15 | item=M10.OP.SetMoodFactor | v1=pozdeji
- V1.M10.16 | item=M10.OP.RemoveMoodFactor | v1=pozdeji
- V1.M10.17 | item=M10.OP.GetMoodTarget | v1=pozdeji
- V1.M10.18 | item=M10.OP.Update | v1=pozdeji
- V1.M10.19 | item=M10.OP.ShiftConviction | v1=pozdeji
- V1.M10.20 | item=M10.OP.SetConviction | v1=pozdeji
- V1.M10.21 | item=M10.OP.GetConvictionBand | v1=pozdeji
- V1.M10.22 | item=M10.EV.EmotionAdded | v1=pozdeji
- V1.M10.23 | item=M10.EV.FearRaised | v1=pozdeji
- V1.M10.24 | item=M10.EV.MoodChanged | v1=pozdeji
- V1.M10.25 | item=M10.EV.StressThresholdCrossed | v1=pozdeji
- V1.M10.26 | item=M10.EV.ConvictionShifted | v1=pozdeji
