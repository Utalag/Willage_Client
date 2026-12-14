## M12 Úroveň, vitalita a zdraví | ids=uroven_vitalita,zdravi | v1=partial

### M12.S1 Účel

Modul `uroven_vitalita` a `zdravi` vlastní úroveň a zásobu životů, aktuální životy, fáze života, zranění po částech těla, bolest, krvácení, nemoci, hojení a příčinu smrti. Modul je jediný, kdo smí měnit životy a zdravotní stav jedince. Modul nevlastní potřeby, ty patří M03 `potreby`, a nevlastní bojové vyhodnocení, to patří M11 `boj`. Modul nevlastní stav těla po smrti ani potenciál částí druhu, ty patří M14 `korist`. Kód modulu neexistuje. Zdrojem jsou jen docs `main/docs/Resources/Organismus/M12_vitalita_zdravi/M12_vitalita_zdravi.md` a KONCEPT_ORGANISMU.md, to se tu uvádí výslovně podle zadání.

### M12.S2 Vlastněné stavové klíče

- KEY.uroven_vitalita.vitality_level | owner=uroven_vitalita | type=int | unit=uroven 1 az 100 | v1=v1 | src=doc
- KEY.uroven_vitalita.hit_points_max | owner=uroven_vitalita | type=int | unit=zivoty | v1=v1 | src=doc
- KEY.uroven_vitalita.hit_points_current | owner=uroven_vitalita | type=int | unit=zivoty | v1=v1 | src=doc
- KEY.uroven_vitalita.life_stage | owner=uroven_vitalita | type=enum | unit=Embryo, Newborn, Juvenile, Adolescent, Adult, Senior, Dead | v1=pozdeji | src=doc
- KEY.zdravi.injury_list | owner=zdravi | type=list | unit=seznam zraneni z katalogu InjuryCatalog | v1=pozdeji | src=doc
- KEY.zdravi.pain_level | owner=zdravi | type=float | unit=body 0 az 100 | v1=pozdeji | src=doc
- KEY.zdravi.bleeding_rate | owner=zdravi | type=float | unit=zivoty za herni hodinu | v1=pozdeji | src=doc
- KEY.zdravi.disease_state | owner=zdravi | type=string | unit=id nemoci z katalogu DiseaseCatalog nebo prazdne | v1=pozdeji | src=doc
- KEY.zdravi.healing_remaining_s | owner=zdravi | type=int | unit=herni s do doleceni | v1=pozdeji | src=doc
- KEY.zdravi.death_cause | owner=zdravi | type=enum | unit=hlad, zizen, zraneni, nemoc, stari, zadna | v1=v1 | src=doc
- KEY.zdravi.injury_severity | owner=zdravi | type=enum | unit=skrabnuti, lehke, hluboke, smrtelne | v1=pozdeji | src=new

Klíč `hit_points_current` klesá jen přes `M12.OP.ApplyDamage` a roste jen přes léčení v M12. Klíč `life_stage` je fáze záznamu, `Dead` je fáze záznamu, ne samostatný systém mrtvol, mrtvolu vytváří M14. Klíč `injury_severity` je nový, jeho stupnice je otevřená v OPEN.33. Žádný klíč tu neduplikuje klíče M03, stupeň únavy a `last_update_tick` patří M03 a M12 je nevlastní.

Věk jedince (age_days) vlastní jen M01 identita (KEY.identita.age_days). M12 ho čte přes M01.OP.GetAgeDays a fáze života z něj počítá (KEYFIX.02).

### M12.S3 Závislosti

- DEP.uroven_vitalita.identita | kind=req | via=read | uses=M01.OP.GetSpecies, M01.OP.GetAgeDays
- DEP.uroven_vitalita.anatomie | kind=opt | via=read | uses=M02.OP.GetDimensions
- DEP.uroven_vitalita.atributy | kind=opt | via=read | uses=M02.OP.GetEndurance
- DEP.zdravi.uroven_vitalita | kind=req | via=op | uses=M12.OP.ApplyDamage
- DEP.zdravi.boj | kind=event | via=event | uses=M11.EV.CombatHit
- DEP.zdravi.potreby | kind=event | via=event | uses=M03.EV.Collapsed

Závislosti podle docs M12: M1 a M2. Závislost `zdravi` na `uroven_vitalita` je povinná, protože zranění se odečítá od životů, které vlastní `uroven_vitalita`. Událost `M03.EV.Collapsed` vyrábí `potreby` ve stupni únavy Collapsed a M12 ji přijímá, viz DEV.73 a C24. Událost `M11.EV.CombatHit` nese zranění z boje do M12. Událost `M12.EV.Death` přijímá `korist`, která po smrti vytvoří mrtvolu.

### M12.S4 Operace a události

- M12.OP.GetHealth | in=zadny | out=aktualni a maximalni zivoty; faze zivota; seznam zraneni; uroven bolesti | pre=entita existuje | err=zadny | mutates=ne | v1=v1
- M12.OP.ApplyDamage | in=damage;attack_code;body_part;source | out=nove aktualni zivoty; zavaznost zraneni; zemrel ano nebo ne | pre=damage je 0 nebo vice; entita zije | err=entita je mrtva | mutates=ano | v1=v1
- M12.OP.AddInjury | in=injury_type;body_part;severity | out=id zraneni | pre=cast tela existuje v anatomii | err=neplatna cast tela | mutates=ano | v1=pozdeji
- M12.OP.RemoveInjury | in=injury_id | out=zadny | pre=zraneni existuje | err=zraneni neexistuje | mutates=ano | v1=pozdeji
- M12.OP.StartHealing | in=injury_id;method | out=doba_lecby v hernich s | pre=zraneni existuje; metoda je dostupna | err=zraneni neexistuje; metoda neni dostupna | mutates=ano | v1=pozdeji
- M12.OP.TickHealing | in=uplynuly herni cas | out=zbyvajici doba_lecby; doleceno ano nebo ne | pre=leceni bezi | err=zadny | mutates=ano | v1=pozdeji
- M12.OP.Die | in=cause | out=death_cause; udalost M12.EV.Death | pre=entita zije | err=entita je mrtva | mutates=ano | v1=v1
- M12.OP.HandleCollapsed | in=zadny | out=stav omdleni; cas do smrti bez pomoci | pre=prisla udalost M03.EV.Collapsed | err=zadny | mutates=ano | v1=pozdeji
- M12.OP.GetPainPenalty | in=zadny | out=postihy atributu z bolesti | pre=zadny | err=zadny | mutates=ne | v1=pozdeji

Operace `ApplyDamage` je jediná cesta, jak životy klesají z boje, a volá ji M11 po události `M11.EV.CombatHit` nebo svět po jiném zdroji zranění. Operace `Die` nastaví příčinu smrti a vyhlásí `M12.EV.Death`, smrt sama o sobě entitu neruší jako záznam, zrušení entity a vznik mrtvoly řeší M14 a svět. Operace `HandleCollapsed` je v plném modelu, ve v1 se jen blokují činnosti bez smrti, viz M03 docs bod 5 a DEV.73.

Události:

- M12.EV.InjuryReceived | producer=zdravi | consumers=potreby,rozhodovani | payload=entity;injury_id;severity;body_part | interrupts=none | v1=pozdeji
- M12.EV.Death | producer=zdravi | consumers=korist,rozhodovani | payload=entity;cause | interrupts=any | v1=v1
- M12.EV.Healed | producer=zdravi | consumers=potreby,rozhodovani | payload=entity;injury_id | interrupts=none | v1=pozdeji
- M12.EV.CollapsedReceived | producer=zdravi | consumers=rozhodovani | payload=entity;time_to_death_s | interrupts=any | v1=pozdeji

Událost `InjuryReceived` sama o sobě útěk nespouští, podle rozhodnutí Jana v sekci 4 zadání. Zranění zvedne potřebu Péče o tělo v M03 až přes tuto událost a přes závažnost, kterou určí M12. Událost `Death` přeruší činnosti mrtvé entity, ne činnosti ostatních.

### M12.S5 Parametry

- PAR.M12.hit_points_per_level | unit=zivoty za uroven | default=1 az 6 | range=1 az 6 | status=navrh | src=doc | code=none
- PAR.M12.doba_lecby | unit=herni s | default=neurceno | range=otevreno | status=navrh | src=koncept | code=none
- PAR.M12.collapsed_death_hours | unit=herni hodiny | default=1 az 6 | range=1 az 6 | status=navrh | src=doc | code=none
- PAR.M12.pain_penalty_light | unit=body postihu | default=0 | range=0 az 3 | status=navrh | src=new | code=none
- PAR.M12.bleeding_rate_default | unit=zivoty za herni hodinu | default=0 | range=0 az 100 | status=navrh | src=new | code=none
- PAR.M12.regeneration_rate | unit=zivoty za herni hodinu | default=0 | range=0 az 100 | status=navrh | src=new | code=none

Přírůstek životů 1 až 6 za úroveň je z docs M12, co přesně určuje číslo v pásmu (hod, tabulka nebo odolnost) je otevřené v docs a zůstává návrhem. Hodnota `doba_lecby` je otevřená podle konceptu a rozhodnutí Jana, proto má výchozí hodnotu neurčeno a řeší ji OPEN.34. Smrt do 1 až 6 hodin bez pomoci ve stupni Collapsed je z docs M03, hod je deterministický ze seedu, jeho přesné použití v plném modelu řeší OPEN.35.

### M12.S6 Pravidla a vzorce

- RULE.M12.HitPointsMax | formula=soucet prirustku za urovne 1 az Uroven, kazdy prirustek 1 az 6, plus bonusy z Odolnosti nebo magie (doplnit) | inputs=uroven; prirustky za uroven; odolnost | status=navrh | src=doc
- RULE.M12.HitPointsAnimals | formula=zvirata bez urovne maji zivoty podle hmotnosti | inputs=hmotnost druhu | status=navrh | src=doc
- RULE.M12.SeverityFromDamage | formula=zavaznost zraneni z vysledneho zraneni a z casti tela; stupnice je otevrena v OPEN.33; skrabnuti se osetri lehce kdyz je cas, hluboka rana potrebuje bezpecne misto, cas a rychle osetreni | inputs=vysledne zraneni; cast tela; typ utoku | status=navrh | src=koncept
- RULE.M12.PainPenalty | formula=bolest zpusobuje postihy jako unava; presne postihy podle urovne bolesti jsou otevrene | inputs=pain_level | status=navrh | src=doc
- RULE.M12.HealingTime | formula=leceni trva dobu doba_lecby; doba zavisi na zavaznosti zraneni a na metode (provizorni obvaz, bylinky, masticky, kouzla); hodnota je otevrena v OPEN.34 | inputs=zavaznost zraneni; metoda leceni | status=navrh | src=koncept
- RULE.M12.CollapsedHandling | formula=potreby ve stupni Collapsed jen hlasi stupen a vysle udalost; omdleni a umirani resi M12; ve v1 se jen blokuji cinnosti, bez smrti | inputs=udalost M03.EV.Collapsed | status=rozhodnuto | src=doc
- RULE.M12.DeathCause | formula=pricina smrti je jedna z: hlad, zizen, zraneni, nemoc, stari; zapisuje se do death_cause a predava se udalosti M12.EV.Death | inputs=zdroj smrti | status=rozhodnuto | src=doc
- RULE.M12.LifeStageThresholds | formula=prahy faze zivota z AgeDays podle druhu; faze jsou Embryo, Newborn, Juvenile, Adolescent, Adult, Senior, Dead | inputs=age_days; prahy druhu | status=navrh | src=doc
- RULE.M12.SurviveFirstThenHeal | formula=nejdriv prezit nebo vyhrat (dobojovat nebo utect), pak lecit; leceni zacina az po skonceni boje | inputs=vysledek boje; zavaznost zraneni | status=rozhodnuto | src=koncept

Stupně únavy Rested, Tired, Exhausted, FullyExhausted a Collapsed vlastní M03, M12 je jen čte přes událost Collapsed a přes stupeň. Bolest je stav zdraví v M12, ne potřeba, podle konceptu. Hygiena není samostatná potřeba ani klíč M12, viz DEV.72.

### M12.S7 Činnosti

- ACTREF.Groom | role=participant
- ACTREF.Treat | role=owner

Činnost Groom (Péče o tělo) patří M03 jako potřeba a M06 jako činnost, M12 se jí účastní tím, že dodává zdravotní stav a léčení. Činnost Treat (Ošetření) je podčinnost Groomu na 3. úrovni, M12 vlastní její zdravotní část (záznam zranění, doba léčení, doléčení). Plné záznamy ACT.Groom a ACT.Treat s potřebou, workflow, cenou a důsledky píše CROSS do X5.

### M12.S8 Interakce s ostatními moduly

| Kdo | Komu | Jak | Co |
| --- | --- | --- | --- |
| zdravi | potreby | událost M12.EV.InjuryReceived | zranění zvedne potřebu Péče o tělo podle závažnosti |
| zdravi | rozhodovani | událost M12.EV.InjuryReceived a M12.EV.CollapsedReceived | zdravotní stav pro rozhodování |
| zdravi | korist | událost M12.EV.Death | smrt, vznik mrtvoly |
| boj | zdravi | událost M11.EV.CombatHit a operace M12.OP.ApplyDamage | zranění z boje |
| potreby | zdravi | událost M03.EV.Collapsed | stupeň Collapsed, omdlení a umírání |
| potreby | zdravi | operace M12.OP.StartHealing | léčení sytí potřebu Péče o tělo |
| anatomie | zdravi | čtení částí těla | zranění po částech těla |

Žádný přímý zápis do cizího stavu. M12 nevolá `AddFatigue`, únavu vlastní jen `potreby`, viz DEV.73.

### M12.S9 Scénáře

Scénář vlk loví jelena používá krok SCN.WD.14 (zranění z boje, závažnost, priorita nejdřív přežít a potom léčit, Léčba na úrovni 4), plný záznam píše CROSS do X9. Vlastní test modulu: vstup: vlk má hit_points_max 20 a hit_points_current 20, M11 předá ApplyDamage se zraněním 6, kódem B a částí těla noha. Očekávaný výsledek: hit_points_current je 14, zranění je zapsáno do injury_list se závažností podle OPEN.33, vyhlásí se M12.EV.InjuryReceived, potřeba Péče o tělo v M03 roste a útěk se nespustí.

### M12.S10 Otevřené body

- Hladovění (řez 5 M06, DEV.154, plán řezu 5 sekce 20.6): v řezu 5 jen příznak `IsStarving` bez postihu a bez smrti, kritické pásmo hladu je u druhů s `vyziva` vypnuté. Postihy, podvýživa a smrt vyhladověním (směr Jana 2026-12-14 09:50: při vyčerpání zásob smrt) patří do řezu zdraví.

- OPENREF.OPEN.02
- OPENREF.OPEN.07
- OPENREF.OPEN.08
- OPENREF.OPEN.K01
- OPENREF.OPEN.33 | note=stupnice zavaznosti zraneni (vaznost_zraneni); plny zaznam v CROSS
- OPENREF.OPEN.34 | note=hodnota doby lecby (doba_lecby) podle zavaznosti a metody; plny zaznam v CROSS
- OPENREF.OPEN.35 | note=smrt ve stupni Collapsed a krvaceni v plnem modelu; plny zaznam v CROSS

- DEVREF.DEV.72 | note=M12.S2 a M12.S6; plny zaznam v CROSS
- DEVREF.DEV.73 | note=M12.S3 a M12.S4; plny zaznam v CROSS
- DEVREF.DEV.74 | note=M12.S1; plny zaznam v CROSS
- DEVREF.DEV.75 | note=M12.S2; plny zaznam v CROSS

### M12.S11 Štítek v1

- V1.M12 | v1=partial | items=GetHealth, ApplyDamage, Die, Death, hit_points_max, hit_points_current, vitality_level, death_cause, smrt rovna se zruseni entity v prvnich entitach

Do v1 nepatří: zranění po částech těla, bolest, krvácení, nemoci, hojení a doba_lecby (později, s potřebou Péče o tělo), fáze života a prahy LifeStage (později), omdlení a umírání ve stupni Collapsed (ve v1 jen blokace činností bez smrti).

Štítky po položkách (návrh OPEN.67): každá položka modelu s vlastním štítkem v1.
- V1.M12.01 | item=KEY.uroven_vitalita.vitality_level | v1=v1
- V1.M12.02 | item=KEY.uroven_vitalita.hit_points_max | v1=v1
- V1.M12.03 | item=KEY.uroven_vitalita.hit_points_current | v1=v1
- V1.M12.04 | item=KEY.uroven_vitalita.life_stage | v1=pozdeji
- V1.M12.05 | item=KEY.zdravi.injury_list | v1=pozdeji
- V1.M12.06 | item=KEY.zdravi.pain_level | v1=pozdeji
- V1.M12.07 | item=KEY.zdravi.bleeding_rate | v1=pozdeji
- V1.M12.08 | item=KEY.zdravi.disease_state | v1=pozdeji
- V1.M12.09 | item=KEY.zdravi.healing_remaining_s | v1=pozdeji
- V1.M12.10 | item=KEY.zdravi.death_cause | v1=v1
- V1.M12.11 | item=KEY.zdravi.injury_severity | v1=pozdeji
- V1.M12.12 | item=M12.OP.GetHealth | v1=v1
- V1.M12.13 | item=M12.OP.ApplyDamage | v1=v1
- V1.M12.14 | item=M12.OP.AddInjury | v1=pozdeji
- V1.M12.15 | item=M12.OP.RemoveInjury | v1=pozdeji
- V1.M12.16 | item=M12.OP.StartHealing | v1=pozdeji
- V1.M12.17 | item=M12.OP.TickHealing | v1=pozdeji
- V1.M12.18 | item=M12.OP.Die | v1=v1
- V1.M12.19 | item=M12.OP.HandleCollapsed | v1=pozdeji
- V1.M12.20 | item=M12.OP.GetPainPenalty | v1=pozdeji
- V1.M12.21 | item=M12.EV.InjuryReceived | v1=pozdeji
- V1.M12.22 | item=M12.EV.Death | v1=v1
- V1.M12.23 | item=M12.EV.Healed | v1=pozdeji
- V1.M12.24 | item=M12.EV.CollapsedReceived | v1=pozdeji
