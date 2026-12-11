## M19 Ochočení | ids=ochoceni | v1=pozdeji

### M19.S1 Účel

Modul M19 vlastní ochočení jedince: hranici ochočení druhu, postup ochočení a mizení ochočení bez péče. KÓD NEEXISTUJE: žádný kód modulu ochoceni není v main ani v MiniMaxu. Modul mají všechny organismy (i lidé), liší se jen hranicí: pes nízká, vlk a člověk velmi vysoká, bez mozku nedosažitelná. Modul nevlastní vztahy (M09), potřeby (M03), zdraví (M12) ani atributy (M02). Připoutání (Bond) není pole tohoto modulu: je to hrana v M09 typu „pán" s vysokou náklonností a důvěrou, kterou tento modul při dosažení hranice vytvoří. Dotaz „je ochočený" čte vazbu typu „pán" v M09. Ochočení je ve v1 celé odložené, specifikace je plná šablona na úrovni kontraktů se štítkem později.

### M19.S2 Vlastněné stavové klíče

- KEY.ochoceni.taming_difficulty | owner=ochoceni | type=enum | unit=AlreadyTame;Low;Medium;High;PracticallyImpossible | v1=pozdeji | src=doc
- KEY.ochoceni.taming_threshold | owner=ochoceni | type=float | unit=postup 0 az 100 | v1=pozdeji | src=doc
- KEY.ochoceni.taming_conditions | owner=ochoceni | type=string | unit=text podminek ochoceni | v1=pozdeji | src=doc
- KEY.ochoceni.taming_progress | owner=ochoceni | type=float | unit=postup 0 az 100 | v1=pozdeji | src=doc
- KEY.ochoceni.tameness_decay | owner=ochoceni | type=float | unit=postup za herni den bez pece | v1=pozdeji | src=doc
- KEY.ochoceni.tamer_ref | owner=ochoceni | type=ref | unit=odkaz na krotitele nebo prazdne | v1=pozdeji | src=new
- KEY.ochoceni.training_capacity | owner=ochoceni | type=int | unit=pocet prikazu | v1=pozdeji | src=new
- KEY.ochoceni.training_skills | owner=ochoceni | type=list | unit=seznam prikazu, napriklad nasleduj;hlidej;tahej | v1=pozdeji | src=new

Poznámka: klíče taming_difficulty, taming_threshold, taming_conditions, taming_progress a tameness_decay jsou odsouhlasené (t1296u až t1297u, t1322u). Klíč tameness_decay je v docs uveden jako Instance nebo definice druhu; specifikace ho vede jako instanci (aktuální rychlost mizení jedince) a rychlost v definici řeší parametr PAR.M19.tameness_decay_rate (viz DEV.95). Klíče tamer_ref, training_capacity a training_skills jsou nové návrhy z docs (TrainingSkills a TrainingCapacity). Původní pole IsTamed sem nepatří: ochočenost je hrana v M09, ne pole tohoto modulu.

### M19.S3 Závislosti

- DEP.ochoceni.identita | kind=req | via=read | uses=M01.OP.GetSpecies
- DEP.ochoceni.atributy | kind=opt | via=read | uses=M02.OP.GetBonus
- DEP.ochoceni.potreby | kind=opt | via=op | uses=M03.OP.SatisfyNeed
- DEP.ochoceni.zdravi | kind=opt | via=read | uses=M12.OP.GetHealth
- DEP.ochoceni.socialni_vazby | kind=opt | via=op | uses=M09.OP.CreateBond

Poznámka: docs M19 uvádějí závislosti M2, M3, M12 a vazbu na M9 bez rozlišení povinné a volitelné; rozdělení výše plyne z pravidla, že identita je povinná pro každou entitu (R-2026-12-06-02), a z toho, že M09 se používá jen událostí při dosažení hranice (viz DEV.85). Tento modul do M09 přímo nezapisuje, jen posílá událost; rozhraní M09 pro zápis zvenku neexistuje (C26, viz OPEN.48).

### M19.S4 Operace a události

- M19.OP.GetTamingProgress | in=entity | out=postup 0 az 100 | pre=modul pritomen | err=modul chybi | mutates=ne | v1=pozdeji
- M19.OP.GetTamingThreshold | in=entity | out=hranice 0 az 100 | pre=modul pritomen | err=modul chybi | mutates=ne | v1=pozdeji
- M19.OP.AddTamingProgress | in=entity;tamer;amount | out=novy postup;hranice dosazena ano nebo ne | pre=modul pritomen;amount >= 0 | err=modul chybi;zaporna castka | mutates=ano | v1=pozdeji
- M19.OP.ApplyTamenessDecay | in=entity;dt_days | out=novy postup | pre=modul pritomen | err=modul chybi | mutates=ano | v1=pozdeji
- M19.OP.IsTamed | in=entity | out=ano nebo ne | pre=modul pritomen;hrana v M09 citelna | err=modul chybi;M09 necitelna | mutates=ne | v1=pozdeji
- M19.OP.CreateBond | in=entity;tamer | out=zadost o vytvoreni hrany;uspech | pre=postup >= hranice;zadny pán zatim | err=hranice nedosazena;pán jiz existuje;M09 rozhrani chybi | mutates=ne | v1=pozdeji
- M19.EV.TamingThresholdReached | producer=ochoceni | consumers=socialni_vazby,rozhodovani | payload=tamed;tamer;bond_type=pan | interrupts=none | v1=pozdeji
- M19.EV.TamenessLost | producer=ochoceni | consumers=socialni_vazby,rozhodovani | payload=entity;former_master | interrupts=none | v1=pozdeji

Poznámka: operace CreateBond nemění stav M09 přímo, jen vydává žádost a událost TamingThresholdReached; vytvoření hrany provádí M09, až bude mít rozhraní pro zápis zvenku (C26, OPEN.48). Operace IsTamed čte hranu typu „pán" v M09; dokud M09 takové čtení nenabízí, vrací chybu M09 nečitelná. Operace AddTamingProgress při dosažení hranice sama nevytváří hranu, jen vrátí, že hranice je dosažena, a volající vyvolá CreateBond.

### M19.S5 Parametry

- PAR.M19.taming_threshold_vlk | unit=postup 0 az 100 | default=neuvedeno | range=0 az 100 | status=navrh | src=new | code=
- PAR.M19.taming_threshold_pes | unit=postup 0 az 100 | default=neuvedeno | range=0 az 100 | status=navrh | src=new | code=
- PAR.M19.tameness_decay_rate | unit=postup za herni den bez pece | default=neuvedeno | range=0 az 100 | status=navrh | src=doc | code=
- PAR.M19.taming_difficulty_map | unit=mapa DD Ochočenost na enum | default=neuvedeno | range=AlreadyTame az PracticallyImpossible | status=navrh | src=doc | code=

Poznámka: žádná hodnota není rozhodnutá a žádný kód neexistuje, proto je každé code prázdné. Převod DD Ochočenost 7 na TamingDifficulty a křivka postupu jsou otevřené (viz OPEN.47). Hodnoty hranic pro vlka a psa nejsou v docs číselně dány, jen slovně (nízká, velmi vysoká).

### M19.S6 Pravidla a vzorce

- RULE.M19.ThresholdReached | formula=hranice dosazena = taming_progress >= taming_threshold | inputs=taming_progress;taming_threshold | status=rozhodnuto | src=doc
- RULE.M19.Decay | formula=taming_progress(t+dt) = max(0, taming_progress(t) - tameness_decay * dt) bez pece | inputs=taming_progress;tameness_decay;dt | status=rozhodnuto | src=doc
- RULE.M19.BondCreated | formula=pri dosazeni hranice vznikne hrana v M09 typu pan s vysokou naklonnosti a duverou | inputs=taming_progress;taming_threshold;tamer | status=rozhodnuto | src=doc
- RULE.M19.BondLost | formula=postup klesne na 0 bez pece, hrana pan zanika udalosti TamenessLost | inputs=taming_progress | status=navrh | src=new
- RULE.M19.DifficultyToThreshold | formula=taming_threshold se odvodi z taming_difficulty, presny prevod neni dan | inputs=taming_difficulty | status=navrh | src=doc

Poznámka: pravidla ThresholdReached, Decay a BondCreated jsou odsouhlasená (t1322u). Pravidlo BondLost je návrh: docs říkají jen, že ochočení bez péče mizí, ne kdy přesně hrana zaniká. Pravidlo DifficultyToThreshold je návrh: souvislost obtížnosti a hranice je v docs uvedena, převod není dán (viz OPEN.47).

### M19.S7 Činnosti

- ACTREF.Tame | role=owner
- ACTREF.SocialContact | role=participant

Poznámka: plné záznamy ACT.Tame a ACT.SocialContact vytváří CROSS v X5. Tame vlastní tento modul ve smyslu postupu a hranice; rozhodnutí o ochočování patří M06 a provedení patří workflow činnosti. SocialContact je účastnická role: ochočený jedinec má sociální vazbu na pána, ale sociální kontakt jako činnost patří M09 a M06. Pán je typ vazby v M09, ne činnost tohoto modulu.

### M19.S8 Interakce s ostatními moduly

| Kdo | Komu | Jak | Co |
| --- | --- | --- | --- |
| ochoceni | atributy | čte přes M19.OP.GetTamingThreshold | atributy pro odvození hranice druhu |
| ochoceni | potreby | čte přes M19.OP.AddTamingProgress | stav potřeb jako podmínka postupu |
| ochoceni | zdravi | přijímá M19.EV.TamenessLost | nemoc nebo zranění jako důvod ztráty ochočení |
| ochoceni | socialni_vazby | posílá M19.EV.TamingThresholdReached a M19.EV.TamenessLost | žádost o vytvoření a zánik hrany typu „pán" |
| ochoceni | rozhodovani | posílá M19.EV.TamingThresholdReached | dosažení hranice jako podnět pro rozhodování |
| socialni_vazby | ochoceni | čte přes M19.OP.IsTamed | dotaz, zda je jedinec ochočený, přes hranu „pán" |
| rozhodovani | ochoceni | čte přes M19.OP.GetTamingProgress | postup ochočení pro přípustnost činnosti Tame |

Žádný přímý zápis do cizího stavu: tento modul nikdy nezapisuje do stavu M09 přímo; hranu vytváří M09 na základě události TamingThresholdReached, až bude mít rozhraní pro zápis zvenku (C26). Strana M19 je definovaná výše v S4; chybějící strana M09 je OPEN.48.

### M19.S9 Scénáře

Žádný scénář SCN.WD modul nepoužívá: scénář vlk loví jelena je bez ochočování a ochočení je celé mimo v1. Důvod: divoký vlk se ve scénáři k hráči nepřidává a první scénář ochočení neřeší.

Vlastní test: vstup je vlk s hranicí 90, postupem 85 a krotitelem. Očekávaný výsledek: AddTamingProgress s částkou 10 vrátí nový postup 95 a hranice dosažena ano; CreateBond vrátí žádost o vytvoření hrany typu „pán" a událost TamingThresholdReached nese vlka a krotitele; po 10 herních dnech bez péče s tameness_decay 1 za den je postup 85 a hrana trvá.

### M19.S10 Otevřené body

- OPENREF.OPEN.01 | topic=socialni osa ve v1 | reason=ochoceni vytvari socialni hranu, ve v1 je vlk samotar a ochoceni mimo v1
- OPENREF.OPEN.05 | topic=lamani cyklu zavislosti M08, M09, M10 a M03 | reason=M19 zapisuje hranu do M09 udalosti, primy zapis mezi moduly je riziko podle konceptu
- OPENREF.OPEN.K12 | topic=jak se M09 zapojuje do M06 | reason=hrana pan ovlivnuje rozhodovani ochočeného jedince, predani kontextu neni rozhodnuto
- OPENREF.OPEN.47 | note=krivka TamingProgress a prevod DD Ochocenost na TamingDifficulty; plny zaznam v CROSS
- OPENREF.OPEN.48 | note=C26, rozhrani M09 pro zapis hrany zvenku neexistuje; plny zaznam v CROSS

Odchylky od docs a konceptu:
- DEVREF.DEV.85 | note=M19.S3; plny zaznam v CROSS
- DEVREF.DEV.86 | note=M19.S1; plny zaznam v CROSS
- DEVREF.DEV.95 | note=M19.S2; plny zaznam v CROSS

### M19.S11 Štítek v1

- V1.M19 | v1=pozdeji | items=zadne | reason=ochoceni je cele mimo v1, prvni scenar ochocovani nepotrebuje a rozhrani M09 pro zapis hrany neexistuje

Všechny klíče, operace, události, parametry a pravidla tohoto modulu mají v1=pozdeji. Kompletní model je výše celý, výřez v1 je prázdný.

Štítky po položkách (návrh OPEN.67): každá položka modelu s vlastním štítkem v1.
- V1.M19.01 | item=KEY.ochoceni.taming_difficulty | v1=pozdeji
- V1.M19.02 | item=KEY.ochoceni.taming_threshold | v1=pozdeji
- V1.M19.03 | item=KEY.ochoceni.taming_conditions | v1=pozdeji
- V1.M19.04 | item=KEY.ochoceni.taming_progress | v1=pozdeji
- V1.M19.05 | item=KEY.ochoceni.tameness_decay | v1=pozdeji
- V1.M19.06 | item=KEY.ochoceni.tamer_ref | v1=pozdeji
- V1.M19.07 | item=KEY.ochoceni.training_capacity | v1=pozdeji
- V1.M19.08 | item=KEY.ochoceni.training_skills | v1=pozdeji
- V1.M19.09 | item=M19.OP.GetTamingProgress | v1=pozdeji
- V1.M19.10 | item=M19.OP.GetTamingThreshold | v1=pozdeji
- V1.M19.11 | item=M19.OP.AddTamingProgress | v1=pozdeji
- V1.M19.12 | item=M19.OP.ApplyTamenessDecay | v1=pozdeji
- V1.M19.13 | item=M19.OP.IsTamed | v1=pozdeji
- V1.M19.14 | item=M19.OP.CreateBond | v1=pozdeji
- V1.M19.15 | item=M19.EV.TamingThresholdReached | v1=pozdeji
- V1.M19.16 | item=M19.EV.TamenessLost | v1=pozdeji
