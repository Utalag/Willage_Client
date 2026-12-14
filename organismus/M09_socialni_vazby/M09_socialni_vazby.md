## M09 Sociální vazby | ids=socialni_vazby | v1=pozdeji

### M09.S1 Účel

Modul M09 vlastní vztahy mezi jedinci, členství ve skupinách, postavení ve skupině a konflikty. Vztah má tři složky: typ vazby, hodnocení třemi skóre a konflikt. Skupina je kontext, ne stav činnosti. Modul nevlastní emoce (ty vlastní M10), nevlastní vzpomínky (ty vlastní M08), nevlastní potřeby (ty vlastní M03) ani rozhodnutí o činnosti (to vlastní M06). Kód modulu neexistuje, proto je celá tato specifikace odvozena z docs M09 a z konceptu (src=doc nebo src=koncept nebo src=new) a žádný výrok tu nemá src=kod.

### M09.S2 Vlastněné stavové klíče

- KEY.socialni_vazby.relationships | owner=socialni_vazby | type=list | unit=položky RelationshipState, hrana A do B | v1=pozdeji | src=doc
- KEY.socialni_vazby.group_memberships | owner=socialni_vazby | type=list | unit=položky GroupMembership | v1=pozdeji | src=doc
- KEY.socialni_vazby.hierarchy_scores | owner=socialni_vazby | type=list | unit=položky HierarchyScores na skupinu | v1=pozdeji | src=doc
- KEY.socialni_vazby.conflicts | owner=socialni_vazby | type=list | unit=položky Conflict | v1=pozdeji | src=doc
- KEY.socialni_vazby.shared_alarm | owner=socialni_vazby | type=record | unit=SharedAlarm nebo null | v1=pozdeji | src=doc

Vztah je evidovaný oběma směry a hodnoty nemusí být symetrické (A do B se nerovná B do A). Skupina sama (Group) žije ve světě, ne uvnitř jedince; jedinec vlastní jen své členství. Soudržnost stáda (HerdCohesion) a nebezpečnost skupiny (GroupDanger) jsou dopočítané hodnoty, ne uložený stav (viz DEV.60).

### M09.S3 Závislosti

- DEP.socialni_vazby.identita | kind=req | via=read | uses=M01.OP.GetEntityId
- DEP.socialni_vazby.vnimani | kind=opt | via=read | uses=M04.OP.GetPerceived
- DEP.socialni_vazby.pamet | kind=event | via=event | uses=M08.EV.MemoryRecorded
- DEP.socialni_vazby.povaha_rysy | kind=event | via=event | uses=M10.EV.EmotionAdded
- DEP.socialni_vazby.emoce_nalada | kind=event | via=event | uses=M10.EV.FearRaised

Závislosti na pamet, povaha_rysy a emoce_nalada jsou jen událostní, aby nevznikl cyklus (viz DEV.50 a OPEN.05). Čtení stavu vnímání je volitelné: bez vnímání modul nevidí nové jedince a vztahy se nemění pozorováním. Identita je povinná, protože hrana vztahu potřebuje id zdroje i cíle.

### M09.S4 Operace a události

- M09.OP.GetRelationship | in=targetId | out=RelationshipState nebo null | pre=cíl je platné id entity | err=neplatné id cíle | mutates=ne | v1=pozdeji
- M09.OP.SetRelationshipScores | in=targetId;affection;trust;fear | out=RelationshipState | pre=skóre jsou v rozsahu 0 až 100 | err=skóre mimo rozsah nebo neplatný cíl | mutates=ano | v1=pozdeji
- M09.OP.AddBondType | in=targetId;bondType | out=RelationshipState | pre=typ vazby je z katalogu typů | err=neplatný typ vazby | mutates=ano | v1=pozdeji
- M09.OP.RemoveBondType | in=targetId;bondType | out=RelationshipState | pre=typ vazby je na hraně | err=typ vazby na hraně není | mutates=ano | v1=pozdeji
- M09.OP.SetConflict | in=targetId;conflict;phase;intensity | out=RelationshipState | pre=konflikt je z katalogu, fáze je platná | err=neplatný konflikt nebo fáze | mutates=ano | v1=pozdeji
- M09.OP.GetGroupPresence | in=zadny | out=pocet clenu skupiny v dosahu vnimani a zda je jedinec ve skupine | pre=nic | err=zadna | mutates=ne | v1=pozdeji
- M09.OP.GetGroupContext | in=zadny | out=prislusnost ke skupine; clenove v dosahu; postaveni v hierarchii | pre=nic | err=zadna | mutates=ne | v1=pozdeji
- M09.OP.GetGroupMembership | in=groupId | out=GroupMembership nebo null | pre=skupina je platné id | err=neplatné id skupiny | mutates=ne | v1=pozdeji
- M09.OP.JoinGroup | in=groupId;role | out=GroupMembership | pre=skupina existuje ve světě | err=skupina neexistuje | mutates=ano | v1=pozdeji
- M09.OP.LeaveGroup | in=groupId | out=žádný | pre=jedinec je členem skupiny | err=jedinec není členem | mutates=ano | v1=pozdeji
- M09.OP.GetHierarchyScore | in=groupId;axis | out=skóre 0 až 100 nebo null | pre=osa je platná osa hierarchie | err=neplatná osa | mutates=ne | v1=pozdeji
- M09.OP.SetHierarchyScore | in=groupId;axis;value | out=žádný | pre=hodnota je v rozsahu 0 až 100 | err=hodnota mimo rozsah nebo neplatná osa | mutates=ano | v1=pozdeji
- M09.OP.CreateBond | in=targetId;bondType | out=RelationshipState | pre=typ vazby je pán a volající je M19 po dosažení hranice ochočení | err=volající není M19 nebo hranice nebyla dosažena | mutates=ano | v1=pozdeji
- M09.OP.RaiseSharedAlarm | in=threatId | out=SharedAlarm | pre=hrozba je vnímaná | err=hrozba není vnímaná | mutates=ano | v1=pozdeji
- M09.OP.GetGroupDanger | in=groupId | out=nebezpečnost skupiny 0 až 100 | pre=skupina je platné id | err=neplatné id skupiny | mutates=ne | v1=pozdeji
- M09.OP.EvaluateCohesion | in=groupId;radius | out=soudržnost skupiny 0 až 100 | pre=skupina je platné id; poloměr je kladný | err=neplatné id skupiny nebo poloměr | mutates=ne | v1=pozdeji
- M09.EV.RelationshipChanged | producer=socialni_vazby | consumers=pamet,rozhodovani | payload=targetId;affection;trust;fear | interrupts=none | v1=pozdeji
- M09.EV.BondCreated | producer=socialni_vazby | consumers=ochoceni,rozhodovani | payload=targetId;bondType | interrupts=none | v1=pozdeji
- M09.EV.GroupJoined | producer=socialni_vazby | consumers=rozhodovani | payload=groupId;role | interrupts=none | v1=pozdeji
- M09.EV.GroupLeft | producer=socialni_vazby | consumers=rozhodovani | payload=groupId | interrupts=none | v1=pozdeji
- M09.EV.ConflictStarted | producer=socialni_vazby | consumers=rozhodovani,pamet | payload=targetId;conflictType;cause | interrupts=none | v1=pozdeji
- M09.EV.ConflictResolved | producer=socialni_vazby | consumers=rozhodovani,pamet | payload=targetId;resolution | interrupts=none | v1=pozdeji
- M09.EV.SharedAlarm | producer=socialni_vazby | consumers=rozhodovani,vnimani | payload=threatId;sourceId | interrupts=any | v1=pozdeji

Událost SharedAlarm přerušuje činnost jen přes M06: poplach sám o sobě nic nepřikazuje, M06 ho vyhodnotí v první vrstvě, když je hrozba ve fázi Detected. Konflikt nevybírá vítěze, jednání řeší M06.

### M09.S5 Parametry

- PAR.M09.relationship_score_min | unit=skóre | default=0 | range=0 až 100 | status=navrh | src=doc | code=žádný
- PAR.M09.relationship_score_max | unit=skóre | default=100 | range=0 až 100 | status=navrh | src=doc | code=žádný
- PAR.M09.bond_affection_threshold | unit=skóre náklonnosti | default=70 | range=0 až 100 | status=navrh | src=new | code=žádný
- PAR.M09.bond_trust_threshold | unit=skóre důvěry | default=70 | range=0 až 100 | status=navrh | src=new | code=žádný
- PAR.M09.hierarchy_score_min | unit=skóre | default=0 | range=0 až 100 | status=navrh | src=doc | code=žádný
- PAR.M09.hierarchy_score_max | unit=skóre | default=100 | range=0 až 100 | status=navrh | src=doc | code=žádný
- PAR.M09.conflict_intensity_min | unit=intenzita | default=0 | range=0 až 100 | status=navrh | src=doc | code=žádný
- PAR.M09.conflict_intensity_max | unit=intenzita | default=100 | range=0 až 100 | status=navrh | src=doc | code=žádný

Rozhodnuté je jen to, že vztah má tři skóre (náklonnost, důvěra, strach) a postavení ve skupině je samostatná jedna osa (Jan, t1299u). Prahy vazby pán (70 a 70) jsou návrh, docs říkají jen vysoká náklonnost a důvěra bez čísel. Čísla poloměru soudržnosti a vzorce nebezpečnosti skupiny v docs chybí a jsou otevřená.

### M09.S6 Pravidla a vzorce

Všechny výroky jsou odvozené z docs a konceptu, žádný z kódu (kód M09 neexistuje):

- RULE.M09.RelationshipStructure | formula=vztah = typ vazby (více najednou: rodič, potomek, sourozenec, partner, člen smečky nebo stáda, známý, pán) plus hodnocení (náklonnost, důvěra, strach, každé 0 až 100) plus konflikt (žádný, rivalita, nepřátelství, otevřený konflikt), kombinovatelný s jakoukoli vazbou | inputs=targetId; bondType; scores; conflict | status=rozhodnuto | src=doc
- RULE.M09.BondMaster | formula=vazba typu pán vznikne jen voláním M09.OP.CreateBond z M19 po dosažení hranice ochočení; hrana má vysokou náklonnost a důvěru nad prahy PAR.M09.bond_affection_threshold a PAR.M09.bond_trust_threshold | inputs=M19 TamingProgress; prahy vazby | status=rozhodnuto | src=doc
- RULE.M09.HierarchyOneAxis | formula=postavení ve skupině je jedna osa na skupinu (rank 0 až 100); ostatní osy z docs (Authority, Dominance, Prestige, Power, Experience, Wealth) jsou později jako data, ne jako samostatné uložené osy ve v1 | inputs=groupId; rank | status=rozhodnuto | src=doc
- RULE.M09.GroupIsContext | formula=skupina je kontext, ne stav činnosti; členství nemění činnost přímo, jen dodává kontext rozhodování (kdo je člen, jaké je postavení, zda je poplach) | inputs=group_memberships; hierarchy_scores; shared_alarm | status=rozhodnuto | src=koncept
- RULE.M09.ConflictLifecycle | formula=konflikt prochází fázemi Initiation, Escalation, Confrontation, Resolution, DeEscalation, Aftermath, Closed; fáze Confrontation není povinná (ústup po výhružném signálu je možné řešení) | inputs=conflict; phase | status=navrh | src=doc
- RULE.M09.RelationshipScoresOnly | formula=interakce nemění nic jiného než stávající tři skóre a konflikt; žádná nová vztahová skóre interakce nevytváří | inputs=InteractionCatalog; scores | status=navrh | src=doc
- RULE.M09.FearIsNotEmotion | formula=strach vůči jedinci v M09 není totéž co emoce strach v M10; skóre strachu ve vztahu se mění zkušeností s jedincem, emoce strach vzniká z události a mizí časem | inputs=RelationshipState.fear; EmotionalState Fear | status=rozhodnuto | src=doc

Odchylky od docs a konceptu:

- DEVREF.DEV.49 | note=M09.S4 OP CreateBond; plny zaznam v CROSS
- DEVREF.DEV.50 | note=M09.S3 DEP.socialni_vazby.pamet a DEP.socialni_vazby.povaha_rysy a DEP.socialni_vazby.emoce_nalada; plny zaznam v CROSS
- DEVREF.DEV.51 | note=M09.S2 KEY.socialni_vazby.hierarchy_scores a RULE.M09.HierarchyOneAxis; plny zaznam v CROSS
- DEVREF.DEV.52 | note=M09.S6 RULE.M09.RelationshipStructure; plny zaznam v CROSS
- DEVREF.DEV.60 | note=M09.S2 HerdCohesion a GroupDanger; plny zaznam v CROSS

### M09.S7 Činnosti

- ACTREF.SocialContact | role=owner
- ACTREF.Reproduce | role=participant
- ACTREF.Fight | role=participant
- ACTREF.Escape | role=participant
- ACTREF.Play | role=participant

M09 vlastní jen činnost SocialContact (skupinová činnost, ve v1 později). U Reproduce dodává partnerské a rodičovské chování, u Fight a Escape sociální kontext (konflikt, poplach, členství), u Play sociální interakci. Následování stáda není činnost ani stav, skupina je kontext.

### M09.S8 Interakce s ostatními moduly

- socialni_vazby čte id entit z identita přes M01.OP.GetEntityId pro hrany vztahů.
- socialni_vazby čte vnímané jedince z vnimani přes M04.OP.GetPerceived pro vznik vztahů pozorováním.
- socialni_vazby přijímá událost M08.EV.MemoryRecorded a může podle ní upravit skóre vztahu, stav pamet nečte.
- socialni_vazby přijímá události M10.EV.EmotionAdded a M10.EV.FearRaised a může podle nich upravit skóre strachu ve vztahu, stav M10 nečte.
- socialni_vazby posílá události M09.EV.RelationshipChanged do pamet a rozhodovani, M09.EV.BondCreated do ochoceni a rozhodovani, M09.EV.SharedAlarm do rozhodovani a vnimani.
- ochoceni (M19) volá M09.OP.CreateBond po dosažení hranice ochočení, viz DEV.49. Žádný jiný modul nezapisuje do stavu socialni_vazby.
- Strach vůči jedinci v M09 není emoce strach v M10, viz RULE.M09.FearIsNotEmotion. Bezpečí jako potřeba M03, whitelist v M04 a faktor nálady safety v M10 jsou tři různé významy slova Safety, viz C30; M09 používá přesné názvy skóre (náklonnost, důvěra, strach), ne slovo Safety.

### M09.S9 Scénáře

- SCNREF.SCN.WD.03 | note=rozhodnutí vlka, vztahový kontext zatím ve v1 není
- SCNREF.SCN.WD.08 | note=útěk jelena, ve v1 bez společného útěku stáda

Vlastní test: vstup jsou dva vlci A a B, A nastaví vůči B skóre náklonnost 80, důvěra 75, strach 10 a typ vazby člen smečky. Očekávaný výsledek je GetRelationship vrátí tytéž hodnoty pro hranu A do B a GetRelationship na straně B vrátí null, dokud B hranu sám nevytvoří, protože hrany nejsou symetrické. Druhý vstup je M19 volá CreateBond pro vlka a člověka s typem pán po dosažení hranice. Očekávaný výsledek je hrana typu pán s náklonností a důvěrou nad prahy 70 a 70 a událost BondCreated.

### M09.S10 Otevřené body

- OPENREF.OPEN.01 | note=sociální osa ve v1, poslední potvrzený stav je samotářský vlk
- OPENREF.OPEN.05 | note=lámání cyklů M08, M09, M10, plný záznam je v M08.S10
- OPENREF.OPEN.K11 | note=sociální osa ve v1, viz OPEN.01
- OPENREF.OPEN.K12 | note=jak se M09 zapojuje do M06, zda bude volitelnou závislostí
- OPENREF.OPEN.26 | note=zda Friendship a Love jsou skóre, typ vazby, nebo obojí; plny zaznam v CROSS
- OPENREF.OPEN.27 | note=ktere osy hierarchie platí u samotáře; plny zaznam v CROSS

### M09.S11 Štítek v1

- V1.M09 | v1=pozdeji | items=žádné ve v1; kompletní model mimo v1: relationships, group_memberships, hierarchy_scores, conflicts, shared_alarm, GetRelationship, SetRelationshipScores, AddBondType, RemoveBondType, SetConflict, GetGroupMembership, JoinGroup, LeaveGroup, GetHierarchyScore, SetHierarchyScore, CreateBond, RaiseSharedAlarm, GetGroupDanger, EvaluateCohesion

Modul M09 je ve v1 později (docs M09: První slot, stádo až později; poslední potvrzený stav je samotářský vlk, viz OPEN.01). Kompletní model je popsán celý, jen označený štítkem později.

Štítky po položkách (návrh OPEN.67): každá položka modelu s vlastním štítkem v1.
- V1.M09.01 | item=KEY.socialni_vazby.relationships | v1=pozdeji
- V1.M09.02 | item=KEY.socialni_vazby.group_memberships | v1=pozdeji
- V1.M09.03 | item=KEY.socialni_vazby.hierarchy_scores | v1=pozdeji
- V1.M09.04 | item=KEY.socialni_vazby.conflicts | v1=pozdeji
- V1.M09.05 | item=KEY.socialni_vazby.shared_alarm | v1=pozdeji
- V1.M09.06 | item=M09.OP.GetRelationship | v1=pozdeji
- V1.M09.07 | item=M09.OP.SetRelationshipScores | v1=pozdeji
- V1.M09.08 | item=M09.OP.AddBondType | v1=pozdeji
- V1.M09.09 | item=M09.OP.RemoveBondType | v1=pozdeji
- V1.M09.10 | item=M09.OP.SetConflict | v1=pozdeji
- V1.M09.11 | item=M09.OP.GetGroupPresence | v1=pozdeji
- V1.M09.12 | item=M09.OP.GetGroupContext | v1=pozdeji
- V1.M09.13 | item=M09.OP.GetGroupMembership | v1=pozdeji
- V1.M09.14 | item=M09.OP.JoinGroup | v1=pozdeji
- V1.M09.15 | item=M09.OP.LeaveGroup | v1=pozdeji
- V1.M09.16 | item=M09.OP.GetHierarchyScore | v1=pozdeji
- V1.M09.17 | item=M09.OP.SetHierarchyScore | v1=pozdeji
- V1.M09.18 | item=M09.OP.CreateBond | v1=pozdeji
- V1.M09.19 | item=M09.OP.RaiseSharedAlarm | v1=pozdeji
- V1.M09.20 | item=M09.OP.GetGroupDanger | v1=pozdeji
- V1.M09.21 | item=M09.OP.EvaluateCohesion | v1=pozdeji
- V1.M09.22 | item=M09.EV.RelationshipChanged | v1=pozdeji
- V1.M09.23 | item=M09.EV.BondCreated | v1=pozdeji
- V1.M09.24 | item=M09.EV.GroupJoined | v1=pozdeji
- V1.M09.25 | item=M09.EV.GroupLeft | v1=pozdeji
- V1.M09.26 | item=M09.EV.ConflictStarted | v1=pozdeji
- V1.M09.27 | item=M09.EV.ConflictResolved | v1=pozdeji
- V1.M09.28 | item=M09.EV.SharedAlarm | v1=pozdeji
