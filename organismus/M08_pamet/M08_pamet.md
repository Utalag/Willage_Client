## M08 Paměť | ids=pamet | v1=pozdeji

### M08.S1 Účel

Modul M08 vlastní vzpomínky jedince: krátkodobou a dlouhodobou paměť, zapomínání, naučené reakce a evidenci získaných změn rysů. Významné události a zkušenosti se tu ukládají, slabé časem mizí a silné zážitky mizí pomalu. Modul nevlastní rysy osobnosti (ty vlastní M10), nevlastní vztahy (ty vlastní M09), nevlastní emoce (ty vlastní M10) ani rozhodnutí o činnosti. Získané změny rysů tu jsou jen evidence; ořez na rozsah rysu a uložení výsledného rysu dělá M10.

### M08.S2 Vlastněné stavové klíče

- KEY.pamet.memory_short_term | owner=pamet | type=list | unit=položky MemoryRecord | v1=pozdeji | src=kod
- KEY.pamet.memory_long_term | owner=pamet | type=list | unit=položky MemoryRecord | v1=pozdeji | src=kod
- KEY.pamet.learned_responses | owner=pamet | type=list | unit=položky LearnedResponse | v1=pozdeji | src=kod
- KEY.pamet.acquired_trait_deltas | owner=pamet | type=list | unit=položky AcquiredTraitDelta, jen evidence | v1=pozdeji | src=kod
- KEY.pamet.memory_last_update_tick | owner=pamet | type=int | unit=tik | v1=pozdeji | src=kod

Název klíče memory_last_update_tick je prefixovaný podle modulu, stejně jako emotions_last_update_tick v M10. Jednotné pravidlo pojmenování: klíč posledního tiku nese prefix svého modulu.

### M08.S3 Závislosti

- DEP.pamet.atributy | kind=req | via=read | uses=M02.OP.GetEffectiveAttributeBonus
- DEP.pamet.vnimani | kind=opt | via=read | uses=M04.OP.GetPerceivedEvents
- DEP.pamet.socialni_vazby | kind=event | via=event | uses=M09.EV.RelationshipChanged
- DEP.pamet.emoce_nalada | kind=event | via=event | uses=M10.EV.EmotionAdded

Povinná závislost na atributy je z kódu: kapacitu upravuje inteligence (Jan, t1299u). Závislosti na socialni_vazby a emoce_nalada jsou jen událostní, ne čtení stavu, aby nevznikl cyklus (viz DEV.48 a OPEN.05). Kadence je pomalá úroveň (10 herních minut), kam patří zapomínání (Jan, t1321u, R-2026-12-06-03).

### M08.S4 Operace a události

- M08.OP.Remember | in=tick;MemoryRecord | out=žádný | pre=záznam má platný druh z katalogu a sílu 0 až 100 | err=neplatný druh nebo síla mimo rozsah | mutates=ano | v1=pozdeji
- M08.OP.Update | in=tick | out=žádný | pre=tik neběží zpět | err=tik běží zpět | mutates=ano | v1=pozdeji
- M08.OP.GetRelevantMemories | in=kandidat;cil | out=vzpominky podstatne pro hodnoceni kandidata, nejdriv nejsilnejsi | pre=nic | err=zadna | mutates=ne | v1=pozdeji
- M08.OP.Recall | in=kind;subjectId;sourceEntityId | out=seznam MemoryRecord, dlouhodobé pak krátkodobé | pre=kind je platné id | err=neplatné id druhu | mutates=ne | v1=pozdeji
- M08.OP.GetStrongest | in=kind;subjectId;sourceEntityId | out=MemoryRecord nebo null | pre=kind je platné id | err=neplatné id druhu | mutates=ne | v1=pozdeji
- M08.OP.FindPlace | in=kind;placeId | out=MemoryRecord nebo null | pre=kind je druh paměti místa | err=druh není paměť místa nebo prázdné id místa | mutates=ne | v1=pozdeji
- M08.OP.LearnResponse | in=tick;stimulusId;activityId | out=LearnedResponse | pre=podnět a činnost jsou platná id | err=neplatný podnět nebo činnost | mutates=ano | v1=pozdeji
- M08.OP.GetLearnedResponse | in=stimulusId | out=LearnedResponse nebo null | pre=podnět není prázdný | err=prázdný podnět | mutates=ne | v1=pozdeji
- M08.OP.AddTraitDelta | in=tick;traitId;delta;sourceKind | out=AcquiredTraitDelta | pre=rys je platné id; delta je v rozsahu minus 100 až 100 | err=neplatný rys nebo delta mimo rozsah | mutates=ano | v1=pozdeji
- M08.OP.GetTraitDelta | in=traitId | out=součet změn rysu bez ořezu | pre=rys je platné id | err=neplatný rys | mutates=ne | v1=pozdeji
- M08.EV.MemoryRecorded | producer=pamet | consumers=rozhodovani,povaha_rysy | payload=kind;subjectId;strength | interrupts=none | v1=pozdeji
- M08.EV.MemoryForgotten | producer=pamet | consumers=rozhodovani | payload=kind;subjectId | interrupts=none | v1=pozdeji
- M08.EV.LearnedResponseChanged | producer=pamet | consumers=rozhodovani | payload=stimulusId;activityId;strength | interrupts=none | v1=pozdeji
- M08.EV.TraitDeltaRecorded | producer=pamet | consumers=povaha_rysy | payload=traitId;delta;sourceKind | interrupts=none | v1=pozdeji

Zápis vzpomínky dělá jen M08.OP.Remember. Ostatní moduly si vzpomínky nevybírají přímým čtením stavu, ale přes OP Recall, GetStrongest a FindPlace.

### M08.S5 Parametry

- PAR.M08.short_term_capacity | unit=počet záznamů | default=8 | range=1 až neomezeno | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Memory/SpeciesMemory.cs ShortTermCapacity
- PAR.M08.long_term_capacity | unit=počet záznamů | default=24 | range=1 až neomezeno | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Memory/SpeciesMemory.cs LongTermCapacity
- PAR.M08.short_term_decay_per_game_hour | unit=síla za herní hodinu | default=20.0 | range=0 až neomezeno | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Memory/SpeciesMemory.cs ShortTermDecayPerGameHour
- PAR.M08.long_term_decay_per_game_hour | unit=síla za herní hodinu | default=2.0 | range=0 až neomezeno | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Memory/SpeciesMemory.cs LongTermDecayPerGameHour
- PAR.M08.strong_memory_decay_factor | unit=násobič 0 až 1 | default=0.25 | range=0 až 1 | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Memory/SpeciesMemory.cs StrongMemoryDecayFactor
- PAR.M08.forgetting_threshold | unit=síla 0 až 100 | default=5.0 | range=0 až 100 | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Memory/SpeciesMemory.cs ForgettingThreshold
- PAR.M08.long_term_promotion_strength | unit=síla 0 až 100 | default=80.0 | range=0 až 100 | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Memory/SpeciesMemory.cs LongTermPromotionStrength
- PAR.M08.capacity_per_intelligence_bonus_point | unit=počet záznamů za bod bonusu | default=1 | range=0 až neomezeno | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Memory/SpeciesMemory.cs CapacityPerIntelligenceBonusPoint
- PAR.M08.repetitions_for_full_strength | unit=opakování | default=5 | range=1 až neomezeno | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Memory/MemoryModule.cs RepetitionsForFullStrength
- PAR.M08.repetition_strength_bonus | unit=síla | default=10.0 | range=0 až 100 | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Memory/MemoryModule.cs RepetitionStrengthBonus
- PAR.M08.genetic_capacity_bonus | unit=pocet zaznamu | default=0 | range=neomezeno | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Memory/GeneticMemory.cs CapacityBonus

Rozhodnuté je jen to, že kapacita je z druhu upravená inteligencí a silné zážitky mizí pomalu (Jan, t1299u). Všechna čísla jsou pracovní z kódu MiniMaxu.

### M08.S6 Pravidla a vzorce

Výroky z kódu (src=kod, zdroj je uvedený soubor a metoda):

- RULE.M08.EffectiveCapacity | formula=efektivní kapacita = kapacita druhu plus korekce genetiky plus body za bonus inteligence, nejméně 1 záznam | inputs=SpeciesMemory; GeneticMemory; atributy | status=pracovni | src=kod
- RULE.M08.Remember | formula=opakování stejného klíče v dlouhodobé paměti záznam posílí; opakování v krátkodobé paměti záznam posílí a přesune do dlouhodobé; nový záznam se silou nad prahem jde rovnou do dlouhodobé; jinak jde do krátkodobé | inputs=MemoryRecord; LongTermPromotionStrength | status=pracovni | src=kod
- RULE.M08.Decay | formula=síla po čase = max(0, síla minus sazba úbytku krát násobič silného zážitku krát herní hodiny); záznam pod prahem zapomenutí se odstraní | inputs=MemoryRecord; gameHours; decayPerGameHour | status=pracovni | src=kod
- RULE.M08.Reinforce | formula=nová síla = max(stará síla, nová síla) plus bonus za opakování, ořezaná na 0 až 100 | inputs=stará síla; nová síla; RepetitionStrengthBonus | status=pracovni | src=kod
- RULE.M08.ShortTermOverflow | formula=při přetečení krátkodobé paměti se vyhodí nejstarší záznam | inputs=ShortTermCapacity | status=pracovni | src=kod
- RULE.M08.LongTermOverflow | formula=při přetečení dlouhodobé paměti se vyhodí nejslabší záznam, při shodě nejstarší | inputs=LongTermCapacity | status=pracovni | src=kod
- RULE.M08.LearnedResponseStrength | formula=síla naučené reakce = opakování děleno počtem opakování pro plnou sílu, ořezaná na 0 až 1; jiná činnost pro tentýž podnět reakci nahradí | inputs=stimulusId; activityId; repetitions | status=pracovni | src=kod
- RULE.M08.RecallOrder | formula=Recall vrací nejdřív dlouhodobé, pak krátkodobé záznamy; GetStrongest vrací nejsilnější, při shodě starší | inputs=kind; subjectId; sourceEntityId | status=pracovni | src=kod

Porovnání s konceptem: krátkodobá a dlouhodobá paměť, kapacita upravená inteligencí, pomalé mizení silných zážitků a paměť míst jako první (voda, potrava, nebezpečí, úkryt) odpovídají rozhodnutí t1299u (match). Tvar úložiště se liší od docs M08 (conflict, viz DEV.46). Získané změny rysů se liší ve vlastnictví (conflict, viz DEV.47). Závislosti na M09 a M10 v kódu by vytvořily cyklus (conflict, viz DEV.48).

Upravená verze:

- RULE.M08.TraitDeltaEvidence | formula=M08 ukládá AcquiredTraitDelta jen jako evidenci s vazbou na druh vzpomínky; součet a ořez na rozsah rysu dělá výhradně M10 podle vzorce Effective = clamp(Innate plus Acquired); M08 nikdy nemění výsledný rys | inputs=AcquiredTraitDelta; M10.OP.GetEffective | status=navrh | src=new
- RULE.M08.EventOnlyDependencies | formula=M08 nečte stav M09 ani M10; změny vztahů a emoce přicházejí jen jako události M09.EV.RelationshipChanged a M10.EV.EmotionAdded, na které M08 reaguje zápisem vzpomínky | inputs=M09.EV.RelationshipChanged; M10.EV.EmotionAdded | status=navrh | src=new

Odchylky od kódu a konceptu:

- DEVREF.DEV.46 | note=M08.S2 a RULE.M08.ShortTermOverflow a RULE.M08.LongTermOverflow; plny zaznam v CROSS
- DEVREF.DEV.47 | note=M08.S2 KEY.pamet.acquired_trait_deltas a RULE.M08.TraitDeltaEvidence; plny zaznam v CROSS
- DEVREF.DEV.48 | note=M08.S3 DEP.pamet.socialni_vazby a DEP.pamet.emoce_nalada; plny zaznam v CROSS
- RULE.M08.MemoryKindCatalog | formula=katalog druhů vzpomínek je otevřený; výchozí sada je place_water, place_food, place_danger, place_shelter, attack, ally, injury; druhy paměti místa jsou první čtyři | inputs=druh vzpomínky | status=pracovni | src=kod, prevzato z MiniMax M4 | code=Memory/MemoryKindCatalog.cs All;PlaceKinds | compare=match
- RULE.M08.RecordKey | formula=klíč záznamu je trojice druh, předmět a původce; dotaz s prázdným předmětem nebo prázdným původcem znamená libovolnou hodnotu | inputs=druh;id předmětu;id původce | status=pracovni | src=kod, prevzato z MiniMax M4 | code=Memory/MemoryRecord.cs SameKey;Matches | compare=match

### M08.S7 Činnosti

- ACTREF.Eat | role=participant
- ACTREF.Drink | role=participant
- ACTREF.Escape | role=participant
- ACTREF.Learn | role=participant

M08 žádnou činnost nevlastní. U Eat a Drink dodává paměť míst (FindPlace pro vodu a potravu), u Escape vzpomínku na nebezpečí, u Learn naučenou reakci na podnět. Naučená reakce je návrh činnosti, ne příkaz: rozhodování ji jen zohlední.

### M08.S8 Interakce s ostatními moduly

- pamet čte bonus inteligence z atributy přes M02.OP.GetEffectiveAttributeBonus pro efektivní kapacitu.
- pamet čte vnímané události z vnimani přes M04.OP.GetPerceivedEvents jako zdroj nových vzpomínek.
- pamet přijímá událost M09.EV.RelationshipChanged a zapisuje vzpomínku na změnu vztahu, stav M09 nečte.
- pamet přijímá událost M10.EV.EmotionAdded a zapisuje vzpomínku s vazbou na emoci, stav M10 nečte.
- pamet posílá události M08.EV.MemoryRecorded, M08.EV.MemoryForgotten a M08.EV.LearnedResponseChanged do rozhodovani.
- pamet posílá událost M08.EV.TraitDeltaRecorded do povaha_rysy, která jediná smí změnu rysu uplatnit.
- preference čte vzpomínky přes M08.OP.Recall pro znalost jídla. Žádný modul nezapisuje přímo do stavu pamet.

### M08.S9 Scénáře

- SCNREF.SCN.WD.01 | note=start scénáře, vlk si pamatuje místo s vodou a potravou
- SCNREF.WD11 | note=zranění z boje, silný zážitek mizí pomalu

Vlastní test: vstup je jelen, který dvakrát za sebou zaznamená vzpomínku druhu place_danger na stejné místo se silou 50. Očekávaný výsledek je po prvním zápisu je záznam v krátkodobé paměti se silou 50, po druhém zápisu je záznam v dlouhodobé paměti se silou 60 (max 50 a 50 plus bonus 10). Druhý vstup je tatáž vzpomínka po 10 herních hodinách bez opakování s úbytkem dlouhodobé paměti 2.0 za hodinu. Očekávaný výsledek je síla 40, záznam zůstává, protože je nad prahem zapomenutí 5.0.

### M08.S10 Otevřené body

- OPENREF.OPEN.01 | note=sociální osa ve v1 ovlivňuje, zda se ukládají vzpomínky na jedince
- OPENREF.OPEN.02 | note=práh L2 nesouvisí s pamětí, jen s únavou
- OPENREF.OPEN.K14 | note=rozlišení naučené preference, návyku a naučené reakce, viz OPEN.23 a OPEN.24
- OPENREF.OPEN.05 | note=lámání cyklů závislostí M08, M09, M10 a M03 proti M10 (M03 volitelně čte emoce kvůli strachu, M10 volitelně čte potřeby); plny zaznam v CROSS
- OPENREF.OPEN.24 | note=zda naučená reakce LearnedResponse je ve v1; plny zaznam v CROSS
- OPENREF.OPEN.25 | note=potvrzení kapacit a sazeb zapomínání (krátkodobá 8, dlouhodobá 24, úbytky 20.0 a 2.0 za hodinu); plny zaznam v CROSS

### M08.S11 Štítek v1

- V1.M08 | v1=pozdeji | items=žádné ve v1; kompletní model mimo v1: memory_short_term, memory_long_term, learned_responses, acquired_trait_deltas, memory_last_update_tick, Remember, Recall, GetStrongest, FindPlace, LearnResponse, GetLearnedResponse, AddTraitDelta, GetTraitDelta

Modul M08 je ve v1 později (docs M08: První ne). První scénář vlk loví jelena paměť nepotřebuje. Kompletní model je popsán celý, jen označený štítkem později.

Štítky po položkách (návrh OPEN.67): každá položka modelu s vlastním štítkem v1.
- V1.M08.01 | item=KEY.pamet.memory_short_term | v1=pozdeji
- V1.M08.02 | item=KEY.pamet.memory_long_term | v1=pozdeji
- V1.M08.03 | item=KEY.pamet.learned_responses | v1=pozdeji
- V1.M08.04 | item=KEY.pamet.acquired_trait_deltas | v1=pozdeji
- V1.M08.05 | item=KEY.pamet.memory_last_update_tick | v1=pozdeji
- V1.M08.06 | item=M08.OP.Remember | v1=pozdeji
- V1.M08.07 | item=M08.OP.Update | v1=pozdeji
- V1.M08.08 | item=M08.OP.GetRelevantMemories | v1=pozdeji
- V1.M08.09 | item=M08.OP.Recall | v1=pozdeji
- V1.M08.10 | item=M08.OP.GetStrongest | v1=pozdeji
- V1.M08.11 | item=M08.OP.FindPlace | v1=pozdeji
- V1.M08.12 | item=M08.OP.LearnResponse | v1=pozdeji
- V1.M08.13 | item=M08.OP.GetLearnedResponse | v1=pozdeji
- V1.M08.14 | item=M08.OP.AddTraitDelta | v1=pozdeji
- V1.M08.15 | item=M08.OP.GetTraitDelta | v1=pozdeji
- V1.M08.16 | item=M08.EV.MemoryRecorded | v1=pozdeji
- V1.M08.17 | item=M08.EV.MemoryForgotten | v1=pozdeji
- V1.M08.18 | item=M08.EV.LearnedResponseChanged | v1=pozdeji
- V1.M08.19 | item=M08.EV.TraitDeltaRecorded | v1=pozdeji
