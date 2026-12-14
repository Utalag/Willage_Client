## M05 Pohyb | ids=pohyb | v1=v1

### M05.S1 Účel

Modul `pohyb` říká, kde entita je a jak se přesouvá: poloha a směr těla, způsoby pohybu a jejich rychlosti, krok po terénu s kontrolou průchodnosti a útěk jako operace. Modul nehledá trasu; jde přímo k cíli s obcházením překážek. Modul nevybírá, kam a proč se jde; to dělá M06 `rozhodovani` a `cinnosti` nebo vstup hráče, `pohyb` záměr provádí. Rychlosti jsou v metrech za reálnou sekundu a individuální násobič pohyblivosti k je násobí u všech způsobů. Modul nevlastní plavání, šplhání, skoky ani manévrování; ty v první verzi nejsou.

### M05.S2 Vlastněné stavové klíče

Klíče jsou snake_case a globálně jedinečné v celém modelu; sjednocení pravidla pojmenování dělá CROSS (X2). Jediný zdroj pravdy pro sprint je klíč `movement_mode` s hodnotou Sprint v tomto modulu; M03 ho jen čte přes volání BeginSprint a EndSprint, viz DEV.05 v M03. Výška terénu pod entitou není klíčem modulu; nastavuje ji systém světa z terénu.

- KEY.pohyb.position_x | owner=pohyb | type=float | unit=m, vodorovna souradnice X | v1=v1 | src=kod
- KEY.pohyb.position_z | owner=pohyb | type=float | unit=m, vodorovna souradnice Z | v1=v1 | src=kod
- KEY.pohyb.heading | owner=pohyb | type=enum | unit=Heading8, 8 smeru po 45 stupnich, 0 je plus Z | v1=v1 | src=kod
- KEY.pohyb.movement_mode | owner=pohyb | type=enum | unit=MovementMode, Sneak az Crawl, zdroj pravdy pro sprint | v1=v1 | src=kod
- KEY.pohyb.move_target_x | owner=pohyb | type=float | unit=m, cilova souradnice X | v1=v1 | src=kod
- KEY.pohyb.move_target_z | owner=pohyb | type=float | unit=m, cilova souradnice Z | v1=v1 | src=kod

Definice druhu `SpeciesMovement`: skupina pohybu MovementGroup (štítek bez herní váhy), BaseMobility, rychlosti SneakSpeedMS, WalkSpeedMS a RunSpeedMS, násobiče SprintSpeedMult, TrotSpeedMult a CrawlSpeedMult a nabízené způsoby AvailableModes. Povolené způsoby a efektivní rychlost se dopočítávají a neukládají.

### M05.S3 Závislosti

- DEP.pohyb.identita | kind=req | via=read | uses=M01.OP.GetSpecies
- DEP.pohyb.anatomie | kind=req | via=read | uses=M02.OP.GetDimensions, M02.OP.GetSizeClass
- DEP.pohyb.potreby | kind=opt | via=read | uses=M03.OP.GetFatiguePenalty, M03.OP.GetFastestAllowedMovement, M03.OP.BeginSprint, M03.OP.EndSprint
- DEP.pohyb.atributy | kind=opt | via=read | uses=M02.OP.GetBonus
- DEP.pohyb.zdravi | kind=opt | via=read | uses=M12.OP.GetPainPenalty
- DEP.pohyb.inventar | kind=opt | via=read | uses=M17.OP.GetLoadModifier

Jedna řádka DEP.pohyb.potreby pokrývá čtení i volání operací; BeginSprint a EndSprint jsou volání operací vlastníka, ne přímý zápis. `pohyb` čte z `potreby` stupeň únavy a povolené způsoby a volá BeginSprint a EndSprint, z `atributy` surový bonus Síly a Obratnosti pro násobič k, ze `zdravi` později modifikátor zranění a z `inventar` později modifikátor nákladu. Bez `potreby` jsou povoleny všechny způsoby, bez `atributy` je k rovno 1. `vnimani` není závislost; způsob pohybu čte systém světa a předá ho M04 jako argument.

### M05.S4 Operace a události

- M05.OP.GetAllowedModes | in=nic | out=seznam povolenych zpusobu podle stupne unavy a nabizenych zpusobu druhu | pre=nic | err=zadna, bez potreby jsou povoleny vsechny nabizene | mutates=ne | v1=v1
- M05.OP.GetEffectiveSpeed | in=mode | out=tabulkova rychlost zpusobu krat nasobic pohyblivosti k v m za s | pre=mode je MovementMode | err=neznamy zpusob | mutates=ne | v1=v1
- M05.OP.GetMobilityMultiplier | in=nic | out=k, nasobic pohyblivosti jedince 0.5 az 1.5 | pre=nic | err=zadna, bez atributu je k rovno 1 | mutates=ne | v1=v1
- M05.OP.SetMode | in=tick;mode | out=zpusob nastaven, nad strop unavy snizen na nejrychlejsi povoleny, nenabizeny nahrazen nejblizsim pomalejsim nabizenym | pre=mode je MovementMode | err=neznamy zpusob | mutates=ano | v1=v1
- M05.OP.MoveToward | in=target | out=cil pohybu nastaven na bod | pre=target ma konecne souradnice | err=nekonecne souradnice | mutates=ano | v1=v1
- M05.OP.MoveAway | in=from | out=utek nastaven od bodu | pre=from ma konecne souradnice | err=nekonecne souradnice | mutates=ano | v1=v1
- M05.OP.Stop | in=nic | out=cil pohybu zrusen, entita stoji | pre=nic | err=zadna | mutates=ano | v1=v1
- M05.OP.GetPosition | in=zadny | out=aktualni poloha x;z v m | pre=nic | err=zadna | mutates=ne | v1=v1
- M05.OP.SetPosition | in=x;z | out=poloha nastavena, jen system sveta pri zrozeni nebo prenosu | pre=souradnice konecne | err=nekonecne souradnice | mutates=ano | v1=v1
- M05.OP.Step | in=tick;terrain | out=jeden krok za kazdy tik od posledniho kroku, poloha a smer aktualizovany | pre=tik neklesa, teren zadan | err=tik zpet v case; chybejici teren | mutates=ano | v1=v1

Události: žádné. Pohyb žádnou událost nevydává; začátek a konec sprintu jsou volání operací M03, přerušení pohybu bojem přichází přes M06 z události boje M11. Důvod: krok běží každý tik a stav se mění jen operacemi.

### M05.S5 Parametry

- PAR.M05.walk_speed | unit=m za s | default=lan 1.4; zajic 0.8; vlk 1.4; clovek 1.4; skret 1.3 | range=kladne | status=rozhodnuto | src=M05 docs, tabulka dat, rozhodnuto 2026-12-06 | code=cs/Willage.Organism/Movement/SpeciesMovement.cs, WalkSpeedMS
- PAR.M05.sneak_speed | unit=m za s | default=lan 0.6; zajic 0.5; vlk 0.6; clovek 0.6; skret 0.6 | range=kladne | status=rozhodnuto | src=M05 docs, tabulka dat, rozhodnuto 2026-12-06 | code=cs/Willage.Organism/Movement/SpeciesMovement.cs, SneakSpeedMS
- PAR.M05.run_speed | unit=m za s | default=lan 6.0; zajic 8.4; vlk 6.5; clovek 2.7; skret 2.5 | range=kladne | status=rozhodnuto | src=M05 docs, tabulka dat, beh je realny rad krat 0.6 | code=cs/Willage.Organism/Movement/SpeciesMovement.cs, RunSpeedMS
- PAR.M05.sprint_speed_mult | unit=nasobek behu | default=lan 1.55; zajic 1.43; vlk 1.6; clovek 1.7; skret 1.7 | range=vetsi nez 1 | status=rozhodnuto | src=M05 docs, tabulka dat, sprint vlka krat 1.6 | code=cs/Willage.Organism/Movement/SpeciesMovement.cs, SprintSpeedMult
- PAR.M05.trot_speed_mult | unit=nasobek chuze | default=lan 2.2; zajic 2.25; vlk 1.7; clovek 1.45; skret 1.4 | range=vetsi nez 1 | status=rozhodnuto | src=M05 docs, tabulka dat, rozhodnuto 2026-12-06 | code=cs/Willage.Organism/Movement/SpeciesMovement.cs, TrotSpeedMult
- PAR.M05.crawl_speed_mult | unit=nasobek plizeni | default=0.5 | range=kladne | status=pracovni | src=M05 docs, pracovni hodnota, plazeni je polovina plizeni | code=cs/Willage.Organism/Movement/SpeciesMovement.cs, CrawlSpeedMult
- PAR.M05.base_mobility | unit=stupen | default=lan 12; zajic 13; vlk 15; clovek 11; skret 9 | range=cele cislo | status=pracovni | src=M05 docs, pracovni hodnoty, zajic 13 potvrzen Janem 2026-12-07 | code=cs/Willage.Organism/Movement/SpeciesMovement.cs, BaseMobility
- PAR.M05.mobility_slope_divisor | unit=delitel | default=9 | range=kladne | status=pracovni | src=M05 docs, sklon asi 11 procent za bod bonusu, navrh Willage-source | code=cs/Willage.Organism/Movement/MobilityRules.cs, SlopeDivisor
- PAR.M05.mobility_clamp | unit=nasobek | default=0.5 az 1.5 | range=0.5 az 1.5 | status=pracovni | src=M05 docs, pracovni hodnoty, navrh Willage-source | code=cs/Willage.Organism/Movement/MobilityRules.cs, MinMultiplier a MaxMultiplier
- PAR.M05.movement_group | unit=stitek | default=lan zver; zajic zver; vlk zver; clovek humanoid; skret humanoid | range=katalog MovementGroupCatalog | status=navrh | src=M05 docs, skupina je stitek bez herni vahy | code=cs/Willage.Organism/Movement/SpeciesMovement.cs, MovementGroup
- PAR.M05.available_modes | unit=vyčet | default=lan Walk a Run; zajic Walk a Run; vlk Walk a Run; clovek Sneak, Walk, Trot, Run, Sprint a Crawl; skret Sneak, Walk, Trot, Run, Sprint a Crawl | range=podmnozina MovementMode | status=navrh | src=M05 docs, nabizene zpusoby, vlk chuze a beh, lan chuze a utek coz je Run | code=cs/Willage.Organism/Movement/SpeciesMovement.cs, AvailableModes
- PAR.M05.flee_horizon_m | unit=m | default=1000 | range=1 až 100000 | status=pracovni | src=MiniMax M4 (kód M05, pomocný horizont útěku) | code=Movement/MovementModule.cs fleeHorizon

### M05.S6 Pravidla a vzorce

- RULE.M05.MobilityK | formula=P je BaseMobility plus 2 krat bonus Sily plus bonus Obratnosti, b je bonus k P z tabulky M02 po orezu P na 1 az 32, b_ref je bonus k P prumerneho jedince druhu z typickych stupnu, k je clamp(1 plus (b minus b_ref) deleno 9, 0.5, 1.5) | inputs=BaseMobility;bonus Sily;bonus Obratnosti;typicke stupne druhu | status=rozhodnuto | src=doc
- RULE.M05.EffectiveSpeed | formula=efektivni rychlost zpusobu je tabulkova rychlost krat k, plizeni je SneakSpeedMS, chuze je WalkSpeedMS, poklus je WalkSpeedMS krat TrotSpeedMult, plazeni je SneakSpeedMS krat CrawlSpeedMult, beh je RunSpeedMS, sprint je RunSpeedMS krat SprintSpeedMult | inputs=mode;k;rychlosti druhu | status=rozhodnuto | src=doc
- RULE.M05.Step | formula=krok za tik je efektivni rychlost deleno 10, nikdy neprekroci zbyvajici vzdalenost k cili, kdyz cil neni pruchodny, zkusi se odchylky plus minus 45 stupnu a plus minus 90 stupnu, smer tela se zarovna na 8 smeru | inputs=efektivni rychlost;cil;teren | status=rozhodnuto | src=doc
- RULE.M05.AllowedModes | formula=Rested dovoluje vsechny nabizene zpusoby, Tired bez sprintu, Exhausted bez behu a sprintu a poklus smi, FullyExhausted jen plazeni, Collapsed zadny pohyb, sprint navic potrebuje nenulovy zasobnik v M03 | inputs=FatigueStage;sprint_stamina;AvailableModes | status=rozhodnuto | src=doc
- RULE.M05.Heading | formula=smer tela je jeden z 8 smeru po 45 stupnich, 0 je plus Z a index roste po smeru hodinovych rucicek pri pohledu shora | inputs=smer pohybu | status=rozhodnuto | src=doc
- RULE.M05.ModeOrder | formula=pořadí od nejpomalejšího: plazení, plížení, chůze, poklus, běh, sprint | inputs=způsob | status=rozhodnuto | src=kod, prevzato z MiniMax M4
- RULE.M05.Arrival | formula=po dosažení vzdálenosti menší než epsilon se cíl pohybu zruší; při útěku se cíl neukládá, jen se odhaduje směr | inputs=vzdálenost | status=rozhodnuto | src=kod, prevzato z MiniMax M4
- RULE.M05.SprintTransition | formula=přechod do sprintu volá M03.OP.BeginSprint a nevyjde-li, modul zůstane u běhu; přechod ze sprintu volá M03.OP.EndSprint | inputs=způsob | status=rozhodnuto | src=kod, prevzato z MiniMax M4
- RULE.M05.BinaryTerrain | formula=terén je binární průchodnost, rychlost neovlivňuje; vliv povrchu na rychlost je mimo v1 | inputs=terén | status=rozhodnuto | src=kod, prevzato z MiniMax M4
- RULE.M05.NoPathfinding | formula=modul neplánuje trasu, jde přímo k cíli a vyhýbá se jen lokální překážce | inputs=cíl | status=rozhodnuto | src=kod, prevzato z MiniMax M4

### M05.S7 Činnosti

Modul vlastní žádnou činnost; pohyb je provedení záměru, činnosti patří M06. Modul je účastníkem činností, které přesun vyžadují. Plné záznamy ACT píše CROSS.

- ACTREF.Escape | role=participant
- ACTREF.Hunt | role=participant
- ACTREF.Explore | role=participant
- ACTREF.Migrate | role=participant
- ACTREF.Play | role=participant

### M05.S8 Interakce s ostatními moduly

| Kdo | Co čte z M05 / co volá | Přes jaké OP | Zápis do cizího stavu |
| --- | --- | --- | --- |
| rozhodovani (M06) | polohu, směr, způsob, povolené způsoby a efektivní rychlost | M05.OP.GetEffectiveSpeed, M05.OP.GetAllowedModes | M06 zadává cíl a způsob přes M05.OP.MoveToward, M05.OP.MoveAway a M05.OP.SetMode, to je volání operace vlastníka, ne přímý zápis |
| cinnosti (M06) | aktuální způsob pohybu | M05.OP.GetEffectiveSpeed | zadává cíl a způsob jako M06 výše |
| vnimani (M04) | nic formálně; systém světa čte způsob a směr a předá je M04 jako argument | M05.OP.GetEffectiveSpeed | žádný |
| boj (M11) | polohu a efektivní rychlost pro dosah a útěk | M05.OP.GetEffectiveSpeed | žádný |
| potreby (M03) | začátek a konec sprintu | M05 volá M03.OP.BeginSprint a M03.OP.EndSprint | volání operace vlastníka |
| svet | polohu a směr pro prostorovou mřížku a překrytí smyslů, terén pro krok | M05.OP.Step | systém světa volá SetPosition jen při zrození nebo přenosu |

Krok nevolá `IPotreby.Update`; přepočet potřeb včetně zásobníku sprintu řídí volající. Úroveň činnosti A hlásí do M03 tentýž volající, který nastavuje způsob pohybu, ne `pohyb`.

### M05.S9 Scénáře

- SCNREF.SCN.WD.06 | role=priblizeni a plizeni, vlk jde k jelenovi zpusobem Sneak rychlosti 0.6 m za s krat k
- SCNREF.SCN.WD.08 | role=vetev B, jelen utika zpusobem Run, bezpecna vzdalenost 30 m
- SCNREF.SCN.WD.09 | role=vypad vlka, sprint 10.4 m za s u prumerneho vlka
- SCNREF.SCN.WD.10 | role=stihani, vlk sprintuje dokud ma zasobnik, pak zpomali na beh

Vlastní test: vstup je průměrný vlk na souřadnicích 0 a 0 s cílem 104 m daleko, způsob Sprint, zásobník 40 s. Očekávaný výsledek: efektivní rychlost sprintu je 10,4 m za s (6,5 krát 1,6 krát k rovno 1), dráha celého sprintu je 416 m (40 s krát 10,4), krok za tik je 1,04 m a cíl 104 m je dosažen za 100 tiků. Jeden velký krok Step dá stejnou polohu jako stejný čas na mnoho malých kroků. Slabý vlk se Sílou 1 a Obratností 10 má P rovno 5, b rovno minus 3, b_ref rovno plus 3 a k je ořezáno na 0,5.

### M05.S10 Otevřené body

- OPENREF.OPEN.60 | note=manevrovani letce a vodniho tvora; plny zaznam v CROSS
- OPENREF.OPEN.02 | topic=prah vrstvy L2 vynuceny Rest, Collapsed nebo FullyExhausted, stupen Collapsed znamena zadny pohyb v M05, plny zaznam pise CROSS | refs=zadani sekce 5, priloha A C06
- OPENREF.OPEN.09 | topic=ma jelen ve v1 jen vnimani a utek, nebo i vlastni hlad, zizen a unavu, plny zaznam pise CROSS | refs=zadani sekce 5
- OPENREF.OPEN.K05 | topic=pohyb jako potreba, lokomoce v katalogu potreb, plny zaznam pise CROSS | refs=koncept sekce 8 otazka 5
- DEVREF.DEV.12 | note=M05.S1 a M05.S6, RULE.M05.MobilityK; plny zaznam v CROSS
- DEVREF.DEV.13 | note=M05.S6, RULE.M05.MobilityK; plny zaznam v CROSS
- DEVREF.DEV.15 | note=M05.S7; plny zaznam v CROSS

### M05.S11 Štítek v1

- V1.M05 | v1=v1 | items=KEY.pohyb.position_x, KEY.pohyb.position_z, KEY.pohyb.heading, KEY.pohyb.movement_mode, KEY.pohyb.move_target_x, KEY.pohyb.move_target_z, M05.OP.GetAllowedModes, M05.OP.GetEffectiveSpeed, M05.OP.GetMobilityMultiplier, M05.OP.SetMode, M05.OP.MoveToward, M05.OP.MoveAway, M05.OP.Stop, M05.OP.SetPosition, M05.OP.Step, PAR.M05.walk_speed, PAR.M05.sneak_speed, PAR.M05.run_speed, PAR.M05.sprint_speed_mult, PAR.M05.trot_speed_mult, PAR.M05.base_mobility, RULE.M05.MobilityK, RULE.M05.EffectiveSpeed, RULE.M05.Step, RULE.M05.AllowedModes, RULE.M05.Heading

Štítky po položkách (návrh OPEN.67): každá položka modelu s vlastním štítkem v1.
- V1.M05.01 | item=KEY.pohyb.position_x | v1=v1
- V1.M05.02 | item=KEY.pohyb.position_z | v1=v1
- V1.M05.03 | item=KEY.pohyb.heading | v1=v1
- V1.M05.04 | item=KEY.pohyb.movement_mode | v1=v1
- V1.M05.05 | item=KEY.pohyb.move_target_x | v1=v1
- V1.M05.06 | item=KEY.pohyb.move_target_z | v1=v1
- V1.M05.07 | item=M05.OP.GetAllowedModes | v1=v1
- V1.M05.08 | item=M05.OP.GetEffectiveSpeed | v1=v1
- V1.M05.09 | item=M05.OP.GetMobilityMultiplier | v1=v1
- V1.M05.10 | item=M05.OP.SetMode | v1=v1
- V1.M05.11 | item=M05.OP.MoveToward | v1=v1
- V1.M05.12 | item=M05.OP.MoveAway | v1=v1
- V1.M05.13 | item=M05.OP.Stop | v1=v1
- V1.M05.14 | item=M05.OP.GetPosition | v1=v1
- V1.M05.15 | item=M05.OP.SetPosition | v1=v1
- V1.M05.16 | item=M05.OP.Step | v1=v1
