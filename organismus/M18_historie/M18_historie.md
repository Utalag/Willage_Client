## M18 Historie | ids=historie | v1=pozdeji

### M18.S1 Účel

Modul M18 vlastní rodokmen a osobní historii jedince: rodiče, potomky, generaci, rod a smečku původu a objektivní záznam klíčových událostí života (narození a místo, zranění, uloveno nebo přežitý útok, povolání, vztahy, příčina smrti). KÓD NEEXISTUJE: žádný kód modulu historie není v main ani v MiniMaxu, podrobná pole rodokmenu jsou v docs nespecifikovaná. Modul nevlastní paměť jedince (M08), vztahy (M09), rozmnožování a dědičnost (M13), zdraví a příčinu smrti jako stav (M12) ani povolání (M15). Rozdíl od paměti je odsouhlasený: historie je to, co se objektivně stalo, a nezapomíná se; paměť je to, co si jedinec pamatuje, může zkreslit a zapomenout a odkazuje na záznamy historie. Historie je ve v1 celá odložená, specifikace je plná šablona na úrovni kontraktů se štítkem později.

### M18.S2 Vlastněné stavové klíče

- KEY.historie.generation | owner=historie | type=int | unit=generace 0 a vice | v1=pozdeji | src=doc
- KEY.historie.parent_a | owner=historie | type=ref | unit=odkaz na rodice nebo prazdne | v1=pozdeji | src=doc
- KEY.historie.parent_b | owner=historie | type=ref | unit=odkaz na rodice nebo prazdne | v1=pozdeji | src=doc
- KEY.historie.children | owner=historie | type=list | unit=seznam odkazu na potomky | v1=pozdeji | src=doc
- KEY.historie.origin_group | owner=historie | type=ref | unit=odkaz na rod nebo smecku puvodu | v1=pozdeji | src=doc
- KEY.historie.birth_place | owner=historie | type=ref | unit=odkaz na misto narozeni ve svete | v1=pozdeji | src=doc
- KEY.historie.life_events | owner=historie | type=list | unit=seznam zaznamu udalosti zivota | v1=pozdeji | src=doc
- KEY.historie.cause_of_death | owner=historie | type=string | unit=text priciny smrti nebo prazdne | v1=pozdeji | src=doc
- KEY.historie.occupation_record | owner=historie | type=string | unit=text povolani nebo prazdne | v1=pozdeji | src=doc

Poznámka: klíč generation je přesunut z M01 do M18 rozhodnutím t1300u (R-2026-12-05-16); vlastníkem je historie, ne identita (viz DEV.89). Klíče parent_a, parent_b, children, origin_group a birth_place jsou nové, protože docs rodokmen bez polí jen popisují. Klíč cause_of_death je záznam, ne stav zdraví: zdraví vlastní M12, historie jen zapisuje příčinu (viz DEV.98).

### M18.S3 Závislosti

- DEP.historie.identita | kind=req | via=read | uses=M01.OP.GetEntityId
- DEP.historie.rozmnozovani | kind=event | via=event | uses=M13.EV.Birth
- DEP.historie.socialni_vazby | kind=opt | via=read | uses=M09.OP.GetRelationship
- DEP.historie.zdravi | kind=event | via=event | uses=M12.EV.Death
- DEP.historie.povolani | kind=opt | via=read | uses=M15.OP.GetProfession

Poznámka: na paměť (M08) tento modul nezávisí, závislost vede opačně: M08 odkazuje na záznamy historie, historie paměť nečte. Tím se nevytváří cyklus M08 a M18. Vazba na povolání je jen čtení pro záznam povolání do události, ne závislost na rozhodování (viz DEV.93).

### M18.S4 Operace a události

- M18.OP.GetGeneration | in=entity | out=generace | pre=modul pritomen | err=modul chybi | mutates=ne | v1=pozdeji
- M18.OP.GetParents | in=entity | out=rodic A;rodic B | pre=modul pritomen | err=modul chybi | mutates=ne | v1=pozdeji
- M18.OP.GetChildren | in=entity | out=seznam potomku | pre=modul pritomen | err=modul chybi | mutates=ne | v1=pozdeji
- M18.OP.AddHistoryRecord | in=entity;kind;time;place;detail | out=id zaznamu | pre=modul pritomen;druh udalosti znamy | err=modul chybi;neznamy druh udalosti | mutates=ano | v1=pozdeji
- M18.OP.GetHistory | in=entity;kind_filter | out=seznam zaznamu | pre=modul pritomen | err=modul chybi | mutates=ne | v1=pozdeji
- M18.OP.GetCauseOfDeath | in=entity | out=pricina smrti nebo prazdne | pre=modul pritomen | err=modul chybi | mutates=ne | v1=pozdeji
- M18.EV.HistoryRecordAdded | producer=historie | consumers=pamet,svet | payload=entity;record_id;kind;time | interrupts=none | v1=pozdeji
- M18.EV.BirthRecorded | producer=historie | consumers=rozmnozovani,svet | payload=child;parent_a;parent_b;generation;place | interrupts=none | v1=pozdeji
- M18.EV.DeathRecorded | producer=historie | consumers=svet,korist | payload=entity;cause;time | interrupts=none | v1=pozdeji

Poznámka: operace AddHistoryRecord jen připojuje záznam, nikdy nemění ani nemaže starší záznamy; historie nezapomíná. Událost HistoryRecordAdded je jediný kanál, kterým se o novém záznamu dozví paměť (M08) a svět.

### M18.S5 Parametry

- PAR.M18.max_life_events | unit=pocet zaznamu | default=neuvedeno | range=0 az 10000 | status=navrh | src=new | code=
- PAR.M18.key_event_kinds | unit=seznam druhu udalosti | default=neuvedeno | range=narozeni;zraneni;uloveno;prezity utok;povolani;vztah;smrt | status=navrh | src=doc | code=
- PAR.M18.generation_base | unit=generace | default=0 | range=0 az 1000 | status=navrh | src=doc | code=

Poznámka: žádná hodnota není rozhodnutá a žádný kód neexistuje, proto je každé code prázdné. Kapacita záznamu není v docs dána a je otevřená (viz OPEN.45).

### M18.S6 Pravidla a vzorce

- RULE.M18.Generation | formula=generace potomka = max(generace rodice A, generace rodice B) + 1, bez rodicu 0 | inputs=generation rodice A;generation rodice B | status=navrh | src=new
- RULE.M18.AppendOnly | formula=novy zaznam se pripoji na konec life_events, stary zaznam se nemeni ani nemaze | inputs=life_events;novy zaznam | status=rozhodnuto | src=doc
- RULE.M18.ObjectiveRecord | formula=zaznam obsahuje cas, misto, druh a detail tak, jak se stalo, bez hodnoceni jedince | inputs=kind;time;place;detail | status=rozhodnuto | src=doc
- RULE.M18.MemoryReference | formula=pamet drzi jen id zaznamu historie, obsah cte z historie pres GetHistory | inputs=record_id | status=navrh | src=doc

Poznámka: pravidla AppendOnly a ObjectiveRecord jsou odsouhlasená v docs M18 (historie je objektivní a nezapomíná se). Pravidlo Generation je návrh: docs říkají jen, že Generation je celé číslo 0 a více, výpočet z rodičů není dán.

### M18.S7 Činnosti

- ACTREF.Reproduce | role=participant

Poznámka: modul nevlastní žádnou činnost. Jediná účastnická role je Reproduce: narození potomka je událost, kterou tento modul zapíše jako záznam (rodiče, generace, místo). Plný záznam ACT.Reproduce vytváří CROSS v X5. Zranění, přežitý útok ani smrt nejsou činnosti tohoto modulu, jen druhy záznamu.

### M18.S8 Interakce s ostatními moduly

| Kdo | Komu | Jak | Co |
| --- | --- | --- | --- |
| historie | rozmnozovani | přijímá M18.EV.BirthRecorded | vznik potomka, rodiče, generace |
| historie | socialni_vazby | čte přes M18.OP.GetParents | příbuzenství jako vazba pro rodokmen |
| historie | zdravi | přijímá M18.EV.DeathRecorded | příčina smrti jako záznam |
| historie | povolani | čte přes M18.OP.AddHistoryRecord | povolání pro záznam události |
| historie | pamet | posílá M18.EV.HistoryRecordAdded | nový záznam, na který paměť odkazuje |
| historie | svet | posílá M18.EV.BirthRecorded a M18.EV.DeathRecorded | narození a smrt jako události světa |
| historie | korist | posílá M18.EV.DeathRecorded | smrt jako vstup pro stav těla po smrti |
| pamet | historie | čte přes M18.OP.GetHistory | obsah záznamu podle id, paměť sama nic nepřepisuje |
| rozmnozovani | historie | volá M18.OP.AddHistoryRecord | zápis narození do historie |

Žádný přímý zápis do cizího stavu: historie nikdy nezapisuje do paměti, vztahů ani zdraví; ostatní moduly zapisují do historie jen operací AddHistoryRecord a jen svůj vlastní druh události. Paměť nikdy nemění záznam historie, jen na něj odkazuje.

### M18.S9 Scénáře

Žádný scénář SCN.WD modul nepoužívá: scénář vlk loví jelena je bez rodokmenu a bez dlouhé historie a historie je celá mimo v1. Důvod: první scénář řeší jeden lov, ne život jedince ani rod.

Vlastní test: vstup je potomek s rodiči generace 2 a 3, bez záznamů. Očekávaný výsledek: GetGeneration vrátí 4; po AddHistoryRecord s druhem narozeni je v life_events jeden záznam a HistoryRecordAdded nese jeho id; opakované GetHistory vrátí stejný záznam beze změny; smazání záznamu není možné.

### M18.S10 Otevřené body

- OPENREF.OPEN.K14 | topic=naucena preference, navyk a naucena reakce v M07 a M08 | reason=historie je objektivni zaznam, navyk a preference patri M07 a M08, hranice se resi tam
- OPENREF.OPEN.K16 | topic=geneticka korekce odlozena | reason=rodokmen neni dedicny model, genetika je prazdny slot
- OPENREF.OPEN.45 | note=kapacita a retence zaznamu historie; plny zaznam v CROSS
- OPENREF.OPEN.46 | note=kdo zapisuje odkaz z pameti na historii a co se stane pri zapomenuti; plny zaznam v CROSS

Odchylky od docs a konceptu:
- DEVREF.DEV.84 | note=M18.S1; plny zaznam v CROSS
- DEVREF.DEV.89 | note=M18.S2; plny zaznam v CROSS
- DEVREF.DEV.93 | note=M18.S3; plny zaznam v CROSS
- DEVREF.DEV.98 | note=M18.S2; plny zaznam v CROSS

### M18.S11 Štítek v1

- V1.M18 | v1=pozdeji | items=zadne | reason=historie je cela mimo v1, prvni scenar rodokmen ani zaznam zivota nepotrebuje a podrobná pole nejsou specifikovana

Všechny klíče, operace, události, parametry a pravidla tohoto modulu mají v1=pozdeji. Kompletní model je výše celý, výřez v1 je prázdný.

Štítky po položkách (návrh OPEN.67): každá položka modelu s vlastním štítkem v1.
- V1.M18.01 | item=KEY.historie.generation | v1=pozdeji
- V1.M18.02 | item=KEY.historie.parent_a | v1=pozdeji
- V1.M18.03 | item=KEY.historie.parent_b | v1=pozdeji
- V1.M18.04 | item=KEY.historie.children | v1=pozdeji
- V1.M18.05 | item=KEY.historie.origin_group | v1=pozdeji
- V1.M18.06 | item=KEY.historie.birth_place | v1=pozdeji
- V1.M18.07 | item=KEY.historie.life_events | v1=pozdeji
- V1.M18.08 | item=KEY.historie.cause_of_death | v1=pozdeji
- V1.M18.09 | item=KEY.historie.occupation_record | v1=pozdeji
- V1.M18.10 | item=M18.OP.GetGeneration | v1=pozdeji
- V1.M18.11 | item=M18.OP.GetParents | v1=pozdeji
- V1.M18.12 | item=M18.OP.GetChildren | v1=pozdeji
- V1.M18.13 | item=M18.OP.AddHistoryRecord | v1=pozdeji
- V1.M18.14 | item=M18.OP.GetHistory | v1=pozdeji
- V1.M18.15 | item=M18.OP.GetCauseOfDeath | v1=pozdeji
- V1.M18.16 | item=M18.EV.HistoryRecordAdded | v1=pozdeji
- V1.M18.17 | item=M18.EV.BirthRecorded | v1=pozdeji
- V1.M18.18 | item=M18.EV.DeathRecorded | v1=pozdeji
