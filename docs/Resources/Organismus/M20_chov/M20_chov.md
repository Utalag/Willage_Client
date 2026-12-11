## M20 Chov | ids=chov | v1=pozdeji

### M20.S1 Účel

Modul M20 vlastní hospodářské vlastnosti zdomácnělého druhu: produkty zaživa (mléko, vlna, vejce), rozmnožování v zajetí, péči a podmínky chovu (krmivo, prostor, ustájení, klima). KÓD NEEXISTUJE: žádný kód modulu chov není v main ani v MiniMaxu. Modul mají jen zdomácnělé druhy: ochočený vlk není chovný, ovce ano. Modul nevlastní rozmnožování a dědičnost jako mechanismus (M13), potřeby a výživu (M03), zdraví (M12), ochočení jedince (M19) ani inventář (M17). Genetika a dědičnost jsou odložené, tento modul žádný dědičný model nevymýšlí. Chov je ve v1 celý odložený, specifikace je plná šablona na úrovni kontraktů se štítkem později.

### M20.S2 Vlastněné stavové klíče

- KEY.chov.husbandry_profile | owner=chov | type=ref | unit=odkaz na profil chovu druhu | v1=pozdeji | src=doc
- KEY.chov.feed_refs | owner=chov | type=list | unit=seznam odkazu na krmivo | v1=pozdeji | src=doc
- KEY.chov.feed_consumption | owner=chov | type=float | unit=kg za den | v1=pozdeji | src=doc
- KEY.chov.water_need_note | owner=chov | type=string | unit=text potreby vody | v1=pozdeji | src=doc
- KEY.chov.space_per_head_m2 | owner=chov | type=float | unit=m2 na kus | v1=pozdeji | src=doc
- KEY.chov.housing_building_ref | owner=chov | type=ref | unit=odkaz na budovu ustajeni nebo prazdne | v1=pozdeji | src=doc
- KEY.chov.days_to_adulthood | owner=chov | type=float | unit=dny | v1=pozdeji | src=doc
- KEY.chov.milk_yield | owner=chov | type=float | unit=mnozstvi za den | v1=pozdeji | src=doc
- KEY.chov.egg_yield | owner=chov | type=float | unit=mnozstvi za den | v1=pozdeji | src=doc
- KEY.chov.wool_yield | owner=chov | type=float | unit=mnozstvi za obdobi | v1=pozdeji | src=doc
- KEY.chov.meat_note | owner=chov | type=string | unit=text produkce masa | v1=pozdeji | src=doc
- KEY.chov.climate_note | owner=chov | type=string | unit=text podnebi a teploty | v1=pozdeji | src=doc
- KEY.chov.care_tasks | owner=chov | type=list | unit=seznam ukolu pece | v1=pozdeji | src=doc
- KEY.chov.disease_hints | owner=chov | type=list | unit=seznam napoved nemoci bez mechaniky | v1=pozdeji | src=doc
- KEY.chov.production_by_condition | owner=chov | type=float | unit=mnozstvi produktu za den podle stavu | v1=pozdeji | src=new
- KEY.chov.husbandry_state | owner=chov | type=enum | unit=stav chovu jedince | v1=pozdeji | src=doc

Poznámka: klíče feed_refs až disease_hints jsou převzaté z tabulky HusbandryProfile v docs M20. Klíč production_by_condition je nový návrh z docs (produkce podle výživy a zdraví): chov bez vazby na stav je statický. Klíč husbandry_state je stav chovu jedince z instance v docs. Březost a počet mláďat zde nejsou: žijí v ReproductionRules v M13 a tento modul je neduplikuje, jen odkazuje (viz DEV.96).

### M20.S3 Závislosti

- DEP.chov.identita | kind=req | via=read | uses=M01.OP.GetSpecies
- DEP.chov.atributy | kind=opt | via=read | uses=M02.OP.GetDimensions
- DEP.chov.potreby | kind=opt | via=read | uses=M03.OP.GetUrgency
- DEP.chov.zdravi | kind=opt | via=read | uses=M12.OP.GetHealth
- DEP.chov.ochoceni | kind=opt | via=read | uses=M19.OP.GetTamingProgress
- DEP.chov.rozmnozovani | kind=event | via=event | uses=M13.EV.Birth

Poznámka: docs M20 uvádějí závislosti M2, M3, M12 a M19 bez rozlišení povinné a volitelné; rozdělení výše plyne z pravidla, že identita je povinná pro každou entitu (R-2026-12-06-02). Závislost na ochočení je volitelná, protože zdomácnění druhu není totéž co ochočení jedince: chovný druh je zdomácnělý z definice, jednotlivec nemusí projít ochočením (viz DEV.87). Závislost na rozmnožování je událostní: chov rozmnožování neřídí, jen eviduje narození v zajetí.

### M20.S4 Operace a události

- M20.OP.GetHusbandryProfile | in=entity | out=profil chovu druhu | pre=modul pritomen;druh je chovny | err=modul chybi;druh neni chovny | mutates=ne | v1=pozdeji
- M20.OP.GetProductYield | in=entity;product | out=mnozstvi za den podle stavu | pre=modul pritomen;produkt v profilu | err=modul chybi;produkt neni v profilu | mutates=ne | v1=pozdeji
- M20.OP.CollectProduct | in=entity;product;amount | out=uspech;predano do inventare | pre=produkt pripraven;prijemce ma misto | err=produkt neni pripraven;prijemce plny | mutates=ano | v1=pozdeji
- M20.OP.GetCareTasks | in=entity | out=seznam ukolu pece | pre=modul pritomen | err=modul chybi | mutates=ne | v1=pozdeji
- M20.OP.GetFeedConsumption | in=entity | out=spotreba krmiva v kg za den | pre=modul pritomen | err=modul chybi | mutates=ne | v1=pozdeji
- M20.OP.GetSpacePerHead | in=entity | out=prostor v m2 na kus | pre=modul pritomen | err=modul chybi | mutates=ne | v1=pozdeji
- M20.EV.ProductReady | producer=chov | consumers=svet,inventar | payload=entity;product;amount | interrupts=none | v1=pozdeji
- M20.EV.CareNeeded | producer=chov | consumers=rozhodovani,svet | payload=entity;task | interrupts=none | v1=pozdeji
- M20.EV.BirthInCaptivity | producer=chov | consumers=rozmnozovani,historie | payload=mother;child;place | interrupts=none | v1=pozdeji

Poznámka: operace CollectProduct předává produkt do inventáře příjemce přes M17.OP.AddItem, sama inventář nemění. Operace GetProductYield čte stav výživy z M03 a zdraví z M12, ale jejich stav nemění. Narození v zajetí řídí M13; tento modul je jen eviduje událostí BirthInCaptivity.

### M20.S5 Parametry

- PAR.M20.feed_consumption_zaklad | unit=kg za den | default=neuvedeno | range=0 az 100 | status=navrh | src=doc | code=
- PAR.M20.space_per_head_zaklad | unit=m2 na kus | default=neuvedeno | range=0 az 1000 | status=navrh | src=doc | code=
- PAR.M20.days_to_adulthood_zaklad | unit=dny | default=neuvedeno | range=0 az 10000 | status=navrh | src=doc | code=
- PAR.M20.milk_yield_zaklad | unit=mnozstvi za den | default=neuvedeno | range=0 az 100 | status=navrh | src=doc | code=
- PAR.M20.egg_yield_zaklad | unit=mnozstvi za den | default=neuvedeno | range=0 az 100 | status=navrh | src=doc | code=
- PAR.M20.wool_yield_zaklad | unit=mnozstvi za obdobi | default=neuvedeno | range=0 az 100 | status=navrh | src=doc | code=
- PAR.M20.production_condition_factor | unit=bezrozmerne | default=neuvedeno | range=0 az 1 | status=navrh | src=new | code=

Poznámka: žádná hodnota není rozhodnutá a žádný kód neexistuje, proto je každé code prázdné. Hodnoty profilu jsou v docs uvedeny bez čísel (typ a jednotka), jen s odkazem na zdroj Chov_PARAMETRY, který není ve vstupech (soubor ve vstupech chybí, viz závěrečná zpráva). Vyplnění profilu u referenčních chovných druhů (kůň, ovce, kur) je otevřená otázka v docs M20.

### M20.S6 Pravidla a vzorce

- RULE.M20.ProductionByCondition | formula=skutecna produkce = zakladni vynos * faktor stavu, faktor zavisi na vyzive a zdravi | inputs=zakladni vynos;stav vyzivy;stav zdravi | status=navrh | src=doc
- RULE.M20.OnlyDomesticated | formula=modul ma jen druh se znackou chovny, ochočený vlk neni chovny | inputs=znacka druhu | status=rozhodnuto | src=doc
- RULE.M20.CaptiveBreeding | formula=rozmnozovani v zajeti ridi M13, M20 eviduje jen podminky a narozeni | inputs=stav M13;podminky chovu | status=navrh | src=doc
- RULE.M20.CareCost | formula=pece stoji cas a unavu pecovatele, cena se pocita v M06, ne zde | inputs=care_tasks;cas;unava | status=navrh | src=new

Poznámka: pravidlo OnlyDomesticated je odsouhlasené (t1296u až t1297u). Pravidlo ProductionByCondition je návrh z docs (chov bez vazby na stav je statický). Pravidlo CareCost jen odkazuje na cenu ze sekce 4 zadání (čas plus únava plus spotřebovaný materiál); čísla ceny nejsou dána.

### M20.S7 Činnosti

- ACTREF.Tend | role=owner
- ACTREF.CollectProduct | role=owner
- ACTREF.Reproduce | role=participant

Poznámka: plné záznamy ACT.Tend, ACT.CollectProduct a ACT.Reproduce vytváří CROSS v X5. Tend vlastní tento modul ve smyslu seznamu úkolů péče; rozhodnutí o péči patří M06 a provedení patří workflow činnosti. CollectProduct vlastní tento modul ve smyslu připravenosti produktu; předání patří inventáři (M17). Reproduce je účastnická role: rozmnožování řídí M13, chov jen eviduje podmínky a narození v zajetí.

### M20.S8 Interakce s ostatními moduly

| Kdo | Komu | Jak | Co |
| --- | --- | --- | --- |
| chov | potreby | čte přes M20.OP.GetProductYield | stav výživy pro faktor produkce |
| chov | zdravi | čte přes M20.OP.GetProductYield | stav zdraví pro faktor produkce |
| chov | ochoceni | čte přes M20.OP.GetHusbandryProfile | zdomácnění druhu proti ochočení jedince |
| chov | rozmnozovani | posílá M20.EV.BirthInCaptivity | narození v zajetí jako událost |
| chov | inventar | předává přes M20.OP.CollectProduct | produkt do inventáře příjemce |
| chov | rozhodovani | posílá M20.EV.CareNeeded | úkol péče jako podnět pro rozhodování |
| chov | historie | posílá M20.EV.BirthInCaptivity | narození v zajetí pro záznam historie |
| rozmnozovani | chov | přijímá M20.EV.BirthInCaptivity | narození v zajetí, řízení zůstává v M13 |

Žádný přímý zápis do cizího stavu: chov nikdy nezapisuje do stavu M13, M03 ani M12, jen je čte; do inventáře předává jen operací CollectProduct přes rozhraní M17.

### M20.S9 Scénáře

Žádný scénář SCN.WD modul nepoužívá: scénář vlk loví jelena je bez chovu a chov je celý mimo v1. Důvod: vlk není chovný druh a první scénář produkty zaživa ani péči neřeší.

Vlastní test: vstup je ovce s profilem chovu, milk_yield základ 2 za den, faktor stavu 0,5 pro špatnou výživu. Očekávaný výsledek: GetProductYield vrátí 1 za den; CollectProduct s částkou 1 uspěje a událost ProductReady nese ovci, mléko a množství 1; vlk s voláním GetHusbandryProfile vrátí chybu druh není chovný.

### M20.S10 Otevřené body

- OPENREF.OPEN.K06 | topic=ohodnoceni investice | reason=pece v chovu je investice, vyrobni akce ted a vynos pozdeji, budouci hodnota je pozdejsi planovaci vrstva
- OPENREF.OPEN.K15 | topic=presety, kde ziji a semantika | reason=kdo je chovny druh, resi preset, semantika presetu neni rozhodnuta
- OPENREF.OPEN.K16 | topic=geneticka korekce odlozena | reason=dedicnost v chovu je odlozena, vzorec dedicnosti patri M13
- OPENREF.OPEN.49 | note=genetika a dedicnost v chovu odlozene, kdy a jak se rozhodne dedicny model; plny zaznam v CROSS

Odchylky od docs a konceptu:
- DEVREF.DEV.87 | note=M20.S3; plny zaznam v CROSS
- DEVREF.DEV.91 | note=M20.S2; plny zaznam v CROSS
- DEVREF.DEV.96 | note=M20.S2; plny zaznam v CROSS
- DEVREF.DEV.100 | note=M20.S6; plny zaznam v CROSS

### M20.S11 Štítek v1

- V1.M20 | v1=pozdeji | items=zadne | reason=chov je cely mimo v1, prvni scenar chov nepotrebuje a hodnoty profilu nejsou vyplnene

Všechny klíče, operace, události, parametry a pravidla tohoto modulu mají v1=pozdeji. Kompletní model je výše celý, výřez v1 je prázdný.

Štítky po položkách (návrh OPEN.67): každá položka modelu s vlastním štítkem v1.
- V1.M20.01 | item=KEY.chov.husbandry_profile | v1=pozdeji
- V1.M20.02 | item=KEY.chov.feed_refs | v1=pozdeji
- V1.M20.03 | item=KEY.chov.feed_consumption | v1=pozdeji
- V1.M20.04 | item=KEY.chov.water_need_note | v1=pozdeji
- V1.M20.05 | item=KEY.chov.space_per_head_m2 | v1=pozdeji
- V1.M20.06 | item=KEY.chov.housing_building_ref | v1=pozdeji
- V1.M20.07 | item=KEY.chov.days_to_adulthood | v1=pozdeji
- V1.M20.08 | item=KEY.chov.milk_yield | v1=pozdeji
- V1.M20.09 | item=KEY.chov.egg_yield | v1=pozdeji
- V1.M20.10 | item=KEY.chov.wool_yield | v1=pozdeji
- V1.M20.11 | item=KEY.chov.meat_note | v1=pozdeji
- V1.M20.12 | item=KEY.chov.climate_note | v1=pozdeji
- V1.M20.13 | item=KEY.chov.care_tasks | v1=pozdeji
- V1.M20.14 | item=KEY.chov.disease_hints | v1=pozdeji
- V1.M20.15 | item=KEY.chov.production_by_condition | v1=pozdeji
- V1.M20.16 | item=KEY.chov.husbandry_state | v1=pozdeji
- V1.M20.17 | item=M20.OP.GetHusbandryProfile | v1=pozdeji
- V1.M20.18 | item=M20.OP.GetProductYield | v1=pozdeji
- V1.M20.19 | item=M20.OP.CollectProduct | v1=pozdeji
- V1.M20.20 | item=M20.OP.GetCareTasks | v1=pozdeji
- V1.M20.21 | item=M20.OP.GetFeedConsumption | v1=pozdeji
- V1.M20.22 | item=M20.OP.GetSpacePerHead | v1=pozdeji
- V1.M20.23 | item=M20.EV.ProductReady | v1=pozdeji
- V1.M20.24 | item=M20.EV.CareNeeded | v1=pozdeji
- V1.M20.25 | item=M20.EV.BirthInCaptivity | v1=pozdeji
