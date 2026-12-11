## M15 Povolání, dovednosti a znalosti | ids=povolani,dovednosti,znalosti_dialog | v1=partial

### M15.S1 Účel

Modul `povolani`, `dovednosti` a `znalosti_dialog` vlastní povolání postavy, její dovednosti s úrovní a zkušeností, vlohy, znalosti a kontext pro dialog. Modul je jen pro tvory s dostatečnou inteligencí, hlavně humanoidy. Modul nevlastní inventář, ten patří M17 `inventar`. Modul nevlastní crafting, ten je samostatný systém, M15 dodává jen dovednosti a znalosti. Modul nevlastní paměť, ta patří M08 `pamet`, a nevlastní vztahy, ty patří M09 `socialni_vazby`. Kód modulu neexistuje. Zdrojem jsou jen docs `main/docs/Resources/Organismus/M15_lidske_schopnosti/M15_lidske_schopnosti.md` a KONCEPT_ORGANISMU.md, to se tu uvádí výslovně podle zadání.

### M15.S2 Vlastněné stavové klíče

- KEY.povolani.profession_id | owner=povolani | type=string | unit=id povolani z katalogu | v1=v1 | src=doc
- KEY.povolani.workplace_id | owner=povolani | type=string | unit=id pracoviste nebo prazdne | v1=pozdeji | src=doc
- KEY.povolani.development_plan | owner=povolani | type=list | unit=seznam cilu rozvoje | v1=pozdeji | src=doc
- KEY.dovednosti.skill_levels | owner=dovednosti | type=list | unit=seznam dovednost a uroven | v1=v1 | src=doc
- KEY.dovednosti.skill_experience | owner=dovednosti | type=list | unit=seznam dovednost a zkusenost | v1=v1 | src=doc
- KEY.dovednosti.aptitudes | owner=dovednosti | type=list | unit=seznam vloh k cinnostem a atributum | v1=pozdeji | src=doc
- KEY.znalosti_dialog.knowledge_records | owner=znalosti_dialog | type=list | unit=seznam zaznamu znalosti | v1=pozdeji | src=doc
- KEY.znalosti_dialog.known_languages | owner=znalosti_dialog | type=list | unit=seznam jazyku | v1=pozdeji | src=doc
- KEY.znalosti_dialog.literacy | owner=znalosti_dialog | type=enum | unit=neumi cist, cte, pise | v1=pozdeji | src=doc
- KEY.znalosti_dialog.dialog_context | owner=znalosti_dialog | type=list | unit=vyber znalosti pro dialog | v1=pozdeji | src=doc

Klíč `skill_levels` je seznam dvojic dovednost a úroveň, klíč `skill_experience` je seznam dvojic dovednost a zkušenost, úroveň roste ze zkušenosti. Klíč `dialog_context` je výběr znalostí pro dialog, ne surová instance, podle odsouhlaseného rozhodnutí v docs M15. Inventář tu není, viz DEV.80.

### M15.S3 Závislosti

- DEP.povolani.identita | kind=req | via=read | uses=M01.OP.GetSpecies
- DEP.povolani.atributy | kind=opt | via=read | uses=M02.OP.GetBonus
- DEP.dovednosti.rozhodovani | kind=event | via=event | uses=M06.EV.IntentCompleted
- DEP.dovednosti.pamet | kind=opt | via=read | uses=M08.OP.Recall
- DEP.dovednosti.povaha_rysy | kind=opt | via=read | uses=M10.OP.GetEffective
- DEP.znalosti_dialog.pamet | kind=opt | via=read | uses=M08.OP.Recall
- DEP.znalosti_dialog.socialni_vazby | kind=opt | via=read | uses=M09.OP.GetRelationship

Závislosti podle docs M15: M2, M6, M8 a M10. Závislost `dovednosti` na `rozhodovani` je tu proto, že dovednosti se uplatní při výběru činnosti a při kontrole, zda postava činnost zvládne. Závislost `znalosti_dialog` na `pamet` je tu proto, že znalosti se čerpají z paměti, ale M15 paměť nevlastní. Závislost na `socialni_vazby` je tu proto, že dialog bere ohled na vztah k mluvčímu.

### M15.S4 Operace a události

- M15.OP.GetSkillLevel | in=skill_id | out=uroven dovednosti; vloha | pre=dovednost existuje v katalogu | err=dovednost neexistuje | mutates=ne | v1=v1
- M15.OP.AddExperience | in=skill_id;experience;cena | out=nova uroven dovednosti | pre=dovednost existuje; cena je zaplacena casem a unavou | err=dovednost neexistuje | mutates=ano | v1=v1
- M15.OP.CanPerform | in=activity;skill_id;required_level | out=ano nebo ne; chybejici uroven | pre=cinnost existuje; pozadavek existuje | err=zadny | mutates=ne | v1=v1
- M15.OP.SetProfession | in=profession_id | out=zadny | pre=povolani existuje v katalogu | err=povolani neexistuje | mutates=ano | v1=v1
- M15.OP.GetProfession | in=zadny | out=profession_id; rozsah dovednosti povolani | pre=zadny | err=zadny | mutates=ne | v1=v1
- M15.OP.GetKnowledge | in=topic | out=zaznam znalosti nebo prazdne | pre=zadny | err=zadny | mutates=ne | v1=pozdeji
- M15.OP.AddKnowledge | in=topic;record | out=id zaznamu | pre=zadny | err=zadny | mutates=ano | v1=pozdeji
- M15.OP.GetDialogContext | in=listener_id;topic | out=vyber znalosti pro dialog | pre=posluchac existuje | err=posluchac neexistuje | mutates=ne | v1=pozdeji
- M15.OP.GetAptitude | in=activity_id | out=vloha k cinnosti | pre=zadny | err=zadny | mutates=ne | v1=pozdeji

Operace `AddExperience` má cenu v čase a únavě, podle rozhodnutí Jana v sekci 4 zadání, učení i práce musí mít jasnou cenu. Operace `GetDialogContext` vrací výběr znalostí pro dialog, ne surovou instanci, a NPC nezná globální stav, podle odsouhlaseného rozhodnutí v docs M15.

Události:

- M15.EV.SkillImproved | producer=dovednosti | consumers=rozhodovani | payload=entity;skill_id;new_level | interrupts=none | v1=v1
- M15.EV.KnowledgeGained | producer=znalosti_dialog | consumers=rozhodovani,pamet | payload=entity;topic;record_id | interrupts=none | v1=pozdeji
- M15.EV.ProfessionChanged | producer=povolani | consumers=rozhodovani | payload=entity;profession_id | interrupts=none | v1=v1

Žádná událost M15 nepřerušuje činnost.

### M15.S5 Parametry

- PAR.M15.skill_level_max | unit=uroven | default=100 | range=0 az 100 | status=navrh | src=new | code=none
- PAR.M15.skill_experience_per_level | unit=zkusenost | default=neurceno | range=otevreno | status=navrh | src=new | code=none
- PAR.M15.learning_fatigue_cost | unit=body unavy za herni hodinu | default=neurceno | range=0 az 100 | status=navrh | src=new | code=none
- PAR.M15.aptitude_range | unit=body | default=neurceno | range=otevreno | status=navrh | src=doc | code=none

Škála dovedností 0 až 100 je návrh, docs M15 žádnou škálu neuvádějí a katalog dovedností je otevřený v OPEN.40. Cena učení v únavě je otevřená, ale musí existovat, protože učení musí mít jasnou cenu. Nic se nevymýšlí.

### M15.S6 Pravidla a vzorce

- RULE.M15.SkillCheck | formula=postava zvladne cinnost, kdyz uroven dovednosti je rovna nebo vetsi nez pozadovana uroven; nastroj muze uroven zastropovat | inputs=skill_level; required_level; nastroj | status=navrh | src=doc
- RULE.M15.ExperienceGain | formula=zkusenost roste provadenim cinnosti; uroven roste ze zkusenosti; uceni stoji cas a unavu; bez ceny by se tvor zacyklil v uceni jen proto, aby se ucil | inputs=provedena cinnost; cas; unava | status=rozhodnuto | src=koncept
- RULE.M15.AptitudeEffect | formula=vloha k cinnosti nebo atributu zvysuje rychlost uceni a vysledek; presny vliv je otevreny | inputs=aptitude; dovednost | status=navrh | src=doc
- RULE.M15.DialogContextSelection | formula=do reci jde vyber znalosti, ne surova instance; NPC nezna globalni stav; vyber bere ohled na vztah k posluchaci a na tema | inputs=knowledge_records; vztah; tema | status=rozhodnuto | src=doc
- RULE.M15.ProfessionScope | formula=povolani urcuje rozsah dovednosti postavy; vesnican ma jen povolani a zastupnou praci jako prvni verzi | inputs=profession_id | status=rozhodnuto | src=doc
- RULE.M15.SkillAsMeans | formula=dovednost je prostredek typu znalost; znalost vydrzi a roste ucenim; dovednost nevyrobi material, ktery v entite nebyl | inputs=dovednost; cinnost | status=rozhodnuto | src=koncept
- RULE.M15.WorkCost | formula=prace stoji cas a unavu a prinasi vyrobek nebo sluzbu; prace bez odpocinku snizuje vykon | inputs=cas; unava; prace | status=navrh | src=doc

Učení a práce jsou prostředek i potřeba zároveň podle konceptu, M15 vlastní dovednostní stranu, potřebu učení a práce vlastní M03, až bude rozhodnuto. Dovednosti postavy patří do M15, ne do Resources ani do M14.

### M15.S7 Činnosti

- ACTREF.Learn | role=owner
- ACTREF.Work | role=owner

Činnost Learn (nácvik, učení) patří M15, protože učení rozvíjí dovednosti a znalosti. Činnost Work (práce) patří M15 pro humanoidy, protože práce je povolání postavy. Plné záznamy ACT.Learn a ACT.Work s potřebou, workflow, cenou a důsledky píše CROSS do X5. Crafting je samostatný systém, M15 pro něj dodává jen dovednosti a znalosti, ne recepty ani výrobu.

### M15.S8 Interakce s ostatními moduly

| Kdo | Komu | Jak | Co |
| --- | --- | --- | --- |
| dovednosti | rozhodovani | událost M15.EV.SkillImproved a operace M15.OP.CanPerform | dovednost pro výběr a kontrolu činnosti |
| dovednosti | korist | čtení dovednosti přes M15.OP.GetSkillLevel | co se z mrtvoly dokáže získat |
| znalosti_dialog | rozhodovani | událost M15.EV.KnowledgeGained | nová znalost pro rozhodování |
| znalosti_dialog | pamet | událost M15.EV.KnowledgeGained | znalost do paměti |
| povolani | rozhodovani | událost M15.EV.ProfessionChanged | změna povolání |
| rozhodovani | dovednosti | operace M15.OP.AddExperience | zkušenost z provedené činnosti |
| pamet | znalosti_dialog | čtení | znalosti z paměti pro dialog |
| socialni_vazby | znalosti_dialog | čtení vztahu | dialog podle vztahu k mluvčímu |

Žádný přímý zápis do cizího stavu. M15 nikdy nemění paměť ani vztahy, jen je čte a informuje událostmi. M15 nečte ani nemění inventář, ten patří M17.

### M15.S9 Scénáře

Scénář vlk loví jelena M15 nepoužívá, vlk ani jelen dovednosti nemají. Vlastní test modulu: vstup: vesničan má povolání lovec, dovednost Lov na úrovni 20, požadavek činnosti je úroveň 30, zkušenost za provedení je 5. Očekávaný výsledek: CanPerform vrátí ne a chybějící úroveň 10, po provedení činnosti s cenou v čase a únavě AddExperience zvýší zkušenost o 5 a vyhlásí se M15.EV.SkillImproved, až úroveň vzroste.

### M15.S10 Otevřené body

- OPENREF.OPEN.K02
- OPENREF.OPEN.K06
- OPENREF.OPEN.K08
- OPENREF.OPEN.40 | note=katalog dovednosti a skala urovni; plny zaznam v CROSS

- DEVREF.DEV.80 | note=M15.S1 a M15.S2; plny zaznam v CROSS

### M15.S11 Štítek v1

- V1.M15 | v1=partial | items=GetSkillLevel, AddExperience, CanPerform, SetProfession, GetProfession, SkillImproved, ProfessionChanged, profession_id, skill_levels, skill_experience, vesnican jen povolani a zastupna prace

Do v1 nepatří: znalosti a dialog (později, s dialogovým systémem), jazyky a gramotnost (později), vlohy a plán rozvoje (později), pracoviště a domov NPC (později, nejsou v modelu organismu).

Štítky po položkách (návrh OPEN.67): každá položka modelu s vlastním štítkem v1.
- V1.M15.01 | item=KEY.povolani.profession_id | v1=v1
- V1.M15.02 | item=KEY.povolani.workplace_id | v1=pozdeji
- V1.M15.03 | item=KEY.povolani.development_plan | v1=pozdeji
- V1.M15.04 | item=KEY.dovednosti.skill_levels | v1=v1
- V1.M15.05 | item=KEY.dovednosti.skill_experience | v1=v1
- V1.M15.06 | item=KEY.dovednosti.aptitudes | v1=pozdeji
- V1.M15.07 | item=KEY.znalosti_dialog.knowledge_records | v1=pozdeji
- V1.M15.08 | item=KEY.znalosti_dialog.known_languages | v1=pozdeji
- V1.M15.09 | item=KEY.znalosti_dialog.literacy | v1=pozdeji
- V1.M15.10 | item=KEY.znalosti_dialog.dialog_context | v1=pozdeji
- V1.M15.11 | item=M15.OP.GetSkillLevel | v1=v1
- V1.M15.12 | item=M15.OP.AddExperience | v1=v1
- V1.M15.13 | item=M15.OP.CanPerform | v1=v1
- V1.M15.14 | item=M15.OP.SetProfession | v1=v1
- V1.M15.15 | item=M15.OP.GetProfession | v1=v1
- V1.M15.16 | item=M15.OP.GetKnowledge | v1=pozdeji
- V1.M15.17 | item=M15.OP.AddKnowledge | v1=pozdeji
- V1.M15.18 | item=M15.OP.GetDialogContext | v1=pozdeji
- V1.M15.19 | item=M15.OP.GetAptitude | v1=pozdeji
- V1.M15.20 | item=M15.EV.SkillImproved | v1=v1
- V1.M15.21 | item=M15.EV.KnowledgeGained | v1=pozdeji
- V1.M15.22 | item=M15.EV.ProfessionChanged | v1=v1
