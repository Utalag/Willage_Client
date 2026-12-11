## M13 Rozmnožování | ids=rozmnozovani | v1=pozdeji

### M13.S1 Účel

Modul `rozmnozovani` vlastní páření, březost, porod a péči o mláďata a vzorec dědičnosti genetiky, který je zatím odložený. Modul nevlastní sociální párování, vztah partnera patří M09 `socialni_vazby`. Modul nevlastní potřebu rozmnožování, žádná taková potřeba neexistuje, viz DEV.76. Modul nevlastní hospodářský provoz chovu, ten patří M20 `chov`. Kód modulu neexistuje. Zdrojem jsou jen docs `main/docs/Resources/Organismus/M13_rozmnozovani/M13_rozmnozovani.md` a KONCEPT_ORGANISMU.md, to se tu uvádí výslovně podle zadání.

### M13.S2 Vlastněné stavové klíče

- KEY.rozmnozovani.reproduction_state | owner=rozmnozovani | type=enum | unit=neplodny, plodny, pareni, brezost, pece, neplodny_po_porodu | v1=pozdeji | src=doc
- KEY.rozmnozovani.partner_id | owner=rozmnozovani | type=string | unit=id partnera nebo prazdne | v1=pozdeji | src=doc
- KEY.rozmnozovani.is_pregnant | owner=rozmnozovani | type=bool | unit=ano nebo ne | v1=pozdeji | src=doc
- KEY.rozmnozovani.pregnancy_day | owner=rozmnozovani | type=int | unit=den brezosti od 1 | v1=pozdeji | src=doc
- KEY.rozmnozovani.fertility_state | owner=rozmnozovani | type=enum | unit=neplodny, plodny, ruje, mimo_sezonu | v1=pozdeji | src=doc
- KEY.rozmnozovani.offspring_ids | owner=rozmnozovani | type=list | unit=seznam id potomku v peci | v1=pozdeji | src=doc
- KEY.rozmnozovani.cycle_day | owner=rozmnozovani | type=int | unit=den cyklu od 1 | v1=pozdeji | src=doc

Klíč `partner_id` je jen odkaz na partnera, sociální vazba partnera žije v M09 a M13 ji nevlastní. Klíč `offspring_ids` sleduje potomky v péči, rodokmen patří M18 `historie`. Vzorec dědičnosti je odložený, proto tu není žádný klíč genetické korekce, viz DEV.77.

### M13.S3 Závislosti

- DEP.rozmnozovani.identita | kind=req | via=read | uses=M01.OP.GetSpecies, M01.OP.GetSex
- DEP.rozmnozovani.socialni_vazby | kind=opt | via=read | uses=M09.OP.GetGroupMembership
- DEP.rozmnozovani.uroven_vitalita | kind=opt | via=read | uses=M12.OP.GetHealth
- DEP.rozmnozovani.potreby | kind=opt | via=read | uses=M03.OP.GetUrgency
- DEP.rozmnozovani.povaha_rysy | kind=opt | via=read | uses=M10.OP.GetEffective
- DEP.rozmnozovani.chov | kind=event | via=event | uses=M20.EV.BirthInCaptivity

Závislosti podle docs M13: M1, M9 a M12. Volitelná závislost na `potreby` je tu proto, že březost mění hlad a únavu a M13 je jen čte, nikdy je nemění. Volitelná závislost na `povaha_rysy` je tu proto, že volba partnera může číst rysy, výběr partnera ale není rozhodnutý, viz OPEN.36. Závislost na `chov` je volitelná a jednosměrná, M13 jen vyhlašuje narození a M20 s ním pracuje ve svém provozu.

### M13.S4 Operace a události

- M13.OP.CanReproduce | in=zadny | out=ano nebo ne; duvod | pre=faze zivota je Adult; pohlavi a druh dovoluji pareni | err=zadny | mutates=ne | v1=pozdeji
- M13.OP.StartMating | in=partner_id | out=reproduction_state je pareni | pre=CanReproduce je ano; partner existuje a muze se parit | err=partner neexistuje; pareni neni mozne | mutates=ano | v1=pozdeji
- M13.OP.BeginPregnancy | in=partner_id | out=is_pregnant je ano; pregnancy_day je 1 | pre=pareni probehlo; mod je Viviparous nebo Ovoviviparous | err=mod neni zivorody | mutates=ano | v1=pozdeji
- M13.OP.BeginIncubation | in=zadny | out=sezeni na vejcich; den cyklu je 1 | pre=pareni probehlo; mod je Oviparous | err=mod neni vejcorody | mutates=ano | v1=pozdeji
- M13.OP.TickPregnancy | in=uplynuly herni cas | out=pregnancy_day; porod ano nebo ne | pre=is_pregnant je ano | err=zadny | mutates=ano | v1=pozdeji
- M13.OP.GiveBirth | in=zadny | out=seznam id potomku; reproduction_state je pece | pre=pregnancy_day dosahl BrezostDny | err=brezost nedobehla | mutates=ano | v1=pozdeji
- M13.OP.EndParentalCare | in=offspring_id | out=offspring_ids bez potomka | pre=potomek je v peci | err=potomek neni v peci | mutates=ano | v1=pozdeji
- M13.OP.GetFertility | in=zadny | out=fertility_state; plodnost podle veku | pre=zadny | err=zadny | mutates=ne | v1=pozdeji

Operace `GiveBirth` vytvoří potomky jako nové entity, jejich identitu a moduly sestaví svět a M01, M13 jen předá genetický vstup, až bude vzorec dědičnosti rozhodnutý. Operace `CanReproduce` je jen dotaz, žádné rozhodnutí o partnerovi tu není, viz OPEN.36.

Události:

- M13.EV.MatingStarted | producer=rozmnozovani | consumers=socialni_vazby,rozhodovani | payload=entity;partner_id | interrupts=none | v1=pozdeji
- M13.EV.PregnancyStarted | producer=rozmnozovani | consumers=potreby,pohyb | payload=entity;partner_id;expected_birth_day | interrupts=none | v1=pozdeji
- M13.EV.Birth | producer=rozmnozovani | consumers=socialni_vazby,chov,identita | payload=mother;father;offspring_ids | interrupts=none | v1=pozdeji
- M13.EV.ParentalCareEnded | producer=rozmnozovani | consumers=socialni_vazby | payload=parent;offspring_id | interrupts=none | v1=pozdeji

Událost `PregnancyStarted` informuje `potreby` a `pohyb`, že březost mění hlad, únavu a pohyb, ale sama nic nemění. Žádná událost M13 nepřerušuje činnost.

### M13.S5 Parametry

- PAR.M13.gestation_days | unit=herni dny | default=neurceno | range=otevreno | status=navrh | src=doc | code=none
- PAR.M13.incubation_days | unit=herni dny | default=neurceno | range=otevreno | status=navrh | src=doc | code=none
- PAR.M13.litter_min | unit=mladata | default=1 | range=1 az 20 | status=navrh | src=doc | code=none
- PAR.M13.litter_max | unit=mladata | default=1 | range=1 az 20 | status=navrh | src=doc | code=none
- PAR.M13.maturity_age_days | unit=herni dny | default=neurceno | range=otevreno | status=navrh | src=doc | code=none
- PAR.M13.fertility_by_age | unit=body 0 az 100 | default=neurceno | range=0 az 100 | status=navrh | src=doc | code=none
- PAR.M13.mutation_rate | unit=pravdepodobnost | default=neurceno | range=0 az 1 | status=navrh | src=doc | code=none

Všechny parametry jsou druhové a zatím bez rozhodnutých hodnot, docs M13 je uvádějí jen jako pole v `ReproductionRules` (`BrezostDny`, `InkubaceDny`, `PocetMladat` min a max, věk dospělosti). Nic se nevymýšlí, hodnoty dodá definice druhu a kalibrace. Parametr `mutation_rate` patří k odloženému vzorci dědičnosti, viz DEV.77.

### M13.S6 Pravidla a vzorce

- RULE.M13.ReproductionOnlyInGroup | formula=rozmnozovani patri jen do skupiny: pareni vyzaduje partnera ze skupiny nebo ze sveta; samotarsky vlk ve v1 se nerozmnozuje | inputs=partner_id; clenstvi ve skupine | status=rozhodnuto | src=koncept
- RULE.M13.PartnerEligibility | formula=kdo smi byt partner (pohlavi, druh, pribuznost) je otevreno v OPEN.36; bez rozhodnuti plati jen to, ze partner musi byt stejny druh a opacne pohlavi u typu Sexual | inputs=pohlavi; druh; pribuznost | status=navrh | src=doc
- RULE.M13.ReproductionType | formula=typ je Sexual nebo Asexual; mod je Oviparous, Viviparous nebo Ovoviviparous; mod urcuje, zda je vysledkem brezost, nebo sezeni na vejcich | inputs=ReproductionType; ReproductionMode | status=rozhodnuto | src=doc
- RULE.M13.PregnancyLoad | formula=brezost meni pohyb, hlad a boj: snizuje vykon a zvysuje potrebu jidla; presne postihy jsou otevrene | inputs=pregnancy_day; BrezostDny | status=navrh | src=doc
- RULE.M13.BirthCreatesEntity | formula=potomek zacina ve fazi Embryo nebo Newborn podle modu; prahy fazi zivota jsou v M12 | inputs=ReproductionMode; PocetMladat | status=rozhodnuto | src=doc
- RULE.M13.ParentalCare | formula=rodicovska pece zavisi na rodici: mlade zavisi na rodici, mleko stoji energii; zda je pece potreba, stav, nebo cinnost, je otevreno v OPEN.37 | inputs=offspring_ids; vek potomka | status=navrh | src=doc
- RULE.M13.InheritanceDeferred | formula=vzorec dedicnosti je odlozeny; zadna geneticka korekce se nepocita a zadny potomek nededi korekce | inputs=zadny | status=rozhodnuto | src=doc
- RULE.M13.SeasonWindow | formula=sezonnost rije urcuje, kdy se zver pari; okno sezony je otevreno v OPEN.36 | inputs=rocni obdobi; druh | status=navrh | src=doc

Skupina je kontext, ne stav, podle rozhodnutí Jana. Činnost Reproduce je jen skupinová, samotářský vlk ve v1 ji nemá. Rozmnožování není potřeba ani pud s hodnotou, viz DEV.76 a koncept otázka 3.

### M13.S7 Činnosti

- ACTREF.Reproduce | role=owner

Činnost Reproduce je skupinová a patří jen do skupiny. Plný záznam ACT.Reproduce s potřebou, workflow, cenou a důsledky píše CROSS do X5. Potřebu tu Reproduce nemá, protože rozmnožování není potřeba, jeho spouštěčem je sezóna, plodnost a přítomnost partnera, ne hodnota potřeby.

### M13.S8 Interakce s ostatními moduly

| Kdo | Komu | Jak | Co |
| --- | --- | --- | --- |
| rozmnozovani | socialni_vazby | událost M13.EV.MatingStarted a M13.EV.Birth | partnerství a rodičovství jako vazby |
| rozmnozovani | potreby | událost M13.EV.PregnancyStarted | březost mění hlad a únavu |
| rozmnozovani | pohyb | událost M13.EV.PregnancyStarted | březost mění pohyb |
| rozmnozovani | chov | událost M13.EV.Birth | narození pro hospodářský provoz |
| socialni_vazby | rozmnozovani | čtení vazby partnera | kdo je partner |
| uroven_vitalita | rozmnozovani | čtení fáze života | dospělost pro CanReproduce |
| rozhodovani | rozmnozovani | operace M13.OP.StartMating | zahájení páření ze záměru |

Žádný přímý zápis do cizího stavu. M13 nikdy nemění potřeby, pohyb ani vztahy, jen je informuje událostmi.

### M13.S9 Scénáře

Scénář vlk loví jelena M13 nepoužívá, vlk ve v1 je samotář a rozmnožování je později. Vlastní test modulu: vstup: vlčice ve fázi Adult, mod Viviparous, BrezostDny 63, partner vlk stejného druhu, CanReproduce je ano. Očekávaný výsledek: StartMating nastaví reproduction_state na pareni, BeginPregnancy nastaví is_pregnant na ano a pregnancy_day na 1, po 63 dnech GiveBirth vrátí seznam id potomků a reproduction_state je pece, vyhlásí se M13.EV.Birth.

### M13.S10 Otevřené body

- OPENREF.OPEN.01
- OPENREF.OPEN.K03
- OPENREF.OPEN.K16
- OPENREF.OPEN.36 | note=kdo smi byt partner a kdy je sezona rije; plny zaznam v CROSS
- OPENREF.OPEN.37 | note=rodicovska pece: potreba, stav, nebo cinnost; plny zaznam v CROSS

- DEVREF.DEV.76 | note=M13.S1 a M13.S6; plny zaznam v CROSS
- DEVREF.DEV.77 | note=M13.S2 a M13.S6; plny zaznam v CROSS

### M13.S11 Štítek v1

- V1.M13 | v1=later | items=zadne

Do v1 nepatří nic z M13. Vlk ve v1 je samotář a rozmnožování je jen skupinové. Celý modul je tu s plným kontraktem a štítkem později.

Štítky po položkách (návrh OPEN.67): každá položka modelu s vlastním štítkem v1.
- V1.M13.01 | item=KEY.rozmnozovani.reproduction_state | v1=pozdeji
- V1.M13.02 | item=KEY.rozmnozovani.partner_id | v1=pozdeji
- V1.M13.03 | item=KEY.rozmnozovani.is_pregnant | v1=pozdeji
- V1.M13.04 | item=KEY.rozmnozovani.pregnancy_day | v1=pozdeji
- V1.M13.05 | item=KEY.rozmnozovani.fertility_state | v1=pozdeji
- V1.M13.06 | item=KEY.rozmnozovani.offspring_ids | v1=pozdeji
- V1.M13.07 | item=KEY.rozmnozovani.cycle_day | v1=pozdeji
- V1.M13.08 | item=M13.OP.CanReproduce | v1=pozdeji
- V1.M13.09 | item=M13.OP.StartMating | v1=pozdeji
- V1.M13.10 | item=M13.OP.BeginPregnancy | v1=pozdeji
- V1.M13.11 | item=M13.OP.BeginIncubation | v1=pozdeji
- V1.M13.12 | item=M13.OP.TickPregnancy | v1=pozdeji
- V1.M13.13 | item=M13.OP.GiveBirth | v1=pozdeji
- V1.M13.14 | item=M13.OP.EndParentalCare | v1=pozdeji
- V1.M13.15 | item=M13.OP.GetFertility | v1=pozdeji
- V1.M13.16 | item=M13.EV.MatingStarted | v1=pozdeji
- V1.M13.17 | item=M13.EV.PregnancyStarted | v1=pozdeji
- V1.M13.18 | item=M13.EV.Birth | v1=pozdeji
- V1.M13.19 | item=M13.EV.ParentalCareEnded | v1=pozdeji
