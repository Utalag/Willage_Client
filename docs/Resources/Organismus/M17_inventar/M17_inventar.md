## M17 Inventář | ids=inventar | v1=pozdeji

### M17.S1 Účel

Modul M17 vlastní nošení a inventář jedince: co jedinec nese, v jakých slotech, jakou celkovou zátěž, a komu předmět patří. KÓD NEEXISTUJE: žádný kód modulu inventar není v main ani v MiniMaxu, definice i instance jsou v docs nespecifikované. Modul nevlastní světové objekty ani jejich katalog (ty spravuje světový objektový a inventářový systém), nevlastní materiály a postupy získávání (Resources), nevlastní dovednosti a znalosti (M15) ani majetek jako ekonomický systém. Nosnost se počítá ze Síly v tomto modulu (R-2026-12-06-05 bod 6). Inventář je ve v1 celý odložený, specifikace je plná šablona na úrovni kontraktů se štítkem později.

### M17.S2 Vlastněné stavové klíče

- KEY.inventar.slots | owner=inventar | type=list | unit=seznam slotu s odkazem na objekt sveta | v1=pozdeji | src=new
- KEY.inventar.load_kg | owner=inventar | type=float | unit=kg | v1=pozdeji | src=new
- KEY.inventar.carrying_capacity_kg | owner=inventar | type=float | unit=kg | v1=pozdeji | src=doc
- KEY.inventar.slot_count | owner=inventar | type=int | unit=pocet slotu | v1=pozdeji | src=new
- KEY.inventar.owner_ref | owner=inventar | type=ref | unit=odkaz na vlastnika predmetu | v1=pozdeji | src=new
- KEY.inventar.equipped_weapon | owner=inventar | type=ref | unit=odkaz na objekt sveta nebo prazdne | v1=pozdeji | src=new
- KEY.inventar.equipped_armor | owner=inventar | type=ref | unit=odkaz na objekt sveta nebo prazdne | v1=pozdeji | src=new
- KEY.inventar.property_list | owner=inventar | type=list | unit=seznam vlastneneho majetku, jen inteligentni tvori | v1=pozdeji | src=doc

Poznámka: klíče slots, load_kg, slot_count, owner_ref, equipped_weapon a equipped_armor jsou nové, protože docs M17 definici ani instanci nespecifikují. Klíč carrying_capacity_kg je dopočet ze Síly (M02) podle R-2026-12-06-05 bodu 6. Klíč property_list pokrývá jen vlastnictví; dluhy nejsou v tomto modulu (viz OPEN.44). Objekty samotné vlastní svět, tento modul drží jen odkazy a počty (viz OPEN.43).

### M17.S3 Závislosti

- DEP.inventar.identita | kind=req | via=read | uses=M01.OP.GetEntityId
- DEP.inventar.atributy | kind=req | via=read | uses=M02.OP.GetEndurance
- DEP.inventar.dovednosti | kind=opt | via=read | uses=M15.OP.CanPerform

Poznámka: docs M17 uvádějí jen nosnost ze Síly (M2) a další závislosti neurčeny; závislost na dovednostech je nová a volitelná, protože použití předmětu může vyžadovat dovednost z M15. Závislost na rozhodování je událostní: M17 jen oznamuje plný inventář, nerozhoduje. Vztah k M05 a M11 je opačný, než uvádí soupis: M17 na nich nezávisí, M05 a M11 volitelně čtou M17 (viz DEV.92 a C25).

### M17.S4 Operace a události

- M17.OP.GetCarryingCapacity | in=entity | out=nosnost v kg | pre=modul pritomen;Sila znama | err=modul chybi;Sila neznama | mutates=ne | v1=pozdeji
- M17.OP.GetLoadModifier | in=zadny | out=nasobic rychlosti podle zateze vuci nosnosti, 1 pri prazdnem inventari | pre=nic | err=zadna | mutates=ne | v1=pozdeji
- M17.OP.GetLoad | in=entity | out=aktualni zatez v kg;pocet obsazenych slotu | pre=modul pritomen | err=modul chybi | mutates=ne | v1=pozdeji
- M17.OP.AddItem | in=entity;item_ref;amount | out=uspech;novy stav slotu | pre=volny slot;zatez po pridani <= nosnost | err=plny inventar;prekrocena nosnost;predmet neexistuje ve svete | mutates=ano | v1=pozdeji
- M17.OP.RemoveItem | in=entity;item_ref;amount | out=uspech;novy stav slotu | pre=predmet v inventari v dostatecnem mnozstvi | err=predmet chybi;nedostatecne mnozstvi | mutates=ano | v1=pozdeji
- M17.OP.TransferItem | in=from_entity;to_entity;item_ref;amount | out=uspech;novy stav obou inventaru | pre=predmet u odesilatele;prijemce ma volny slot a nosnost | err=predmet chybi;prijemce plny;prijemce prekrocil nosnost | mutates=ano | v1=pozdeji
- M17.OP.HasItem | in=entity;item_ref | out=ano nebo ne;mnozstvi | pre=modul pritomen | err=modul chybi | mutates=ne | v1=pozdeji
- M17.OP.CanUseItem | in=entity;item_ref | out=ano nebo ne;duvod | pre=predmet v inventari | err=predmet chybi;chybi dovednost;chybi vlastnictvi | mutates=ne | v1=pozdeji
- M17.EV.InventoryFull | producer=inventar | consumers=rozhodovani,svet | payload=entity;load_kg;carrying_capacity_kg | interrupts=none | v1=pozdeji
- M17.EV.ItemTransferred | producer=inventar | consumers=svet,rozhodovani | payload=from_entity;to_entity;item_ref;amount | interrupts=none | v1=pozdeji
- M17.EV.Overloaded | producer=inventar | consumers=pohyb,rozhodovani | payload=entity;load_kg;carrying_capacity_kg | interrupts=none | v1=pozdeji

Poznámka: operace AddItem, RemoveItem a TransferItem mění jen odkazy a počty v tomto modulu; vznik a zánik objektu ve světě ani jeho vlastnosti neřeší, ty patří světovému objektovému systému. Rozhraní pro M05 a M11 (C25): M05 čte GetLoad a GetCarryingCapacity pro zákaz sprintu při velkém naložení (R-2026-12-06-16) a pro násobič rychlosti nákladem; M11 čte equipped_weapon a equipped_armor přes HasItem a GetLoad. Tato čtení jsou volitelná z jejich strany.

### M17.S5 Parametry

- PAR.M17.slot_count_zaklad | unit=pocet slotu | default=neuvedeno | range=0 az 100 | status=navrh | src=new | code=
- PAR.M17.capacity_per_strength | unit=kg za bod Sily | default=neuvedeno | range=0 az 100 | status=navrh | src=new | code=
- PAR.M17.overload_threshold | unit=pomer zateze k nosnosti | default=neuvedeno | range=0 az 2 | status=navrh | src=new | code=
- PAR.M17.max_stack | unit=pocet kusu na slot | default=neuvedeno | range=1 az 1000 | status=navrh | src=new | code=

Poznámka: žádná hodnota není rozhodnutá a žádný kód neexistuje, proto je každé code prázdné. Vzorec nosnosti ze Síly není v docs ani v zadání číselně dán, jen místo výpočtu (M17).

### M17.S6 Pravidla a vzorce

- RULE.M17.CarryingCapacity | formula=carrying_capacity_kg = Sila * capacity_per_strength | inputs=Sila;capacity_per_strength | status=navrh | src=doc
- RULE.M17.Load | formula=load_kg = soucet hmotnosti vsech predmetu ve slotech | inputs=slots;hmotnost predmetu ze sveta | status=navrh | src=new
- RULE.M17.CanAdd | formula=pridat lze, jen pokud volny slot existuje a load_kg + hmotnost <= carrying_capacity_kg | inputs=slots;load_kg;carrying_capacity_kg;hmotnost | status=navrh | src=new
- RULE.M17.Overloaded | formula=pretizeny = load_kg > carrying_capacity_kg * overload_threshold | inputs=load_kg;carrying_capacity_kg;overload_threshold | status=navrh | src=new
- RULE.M17.Transfer | formula=predani je atomicke: odebrani u odesilatele a pridani u prijemce probehnou obe, nebo zadne | inputs=from_entity;to_entity;item_ref;amount | status=navrh | src=new

Poznámka: pravidlo Transfer je atomické, aby předmět nemohl zmizet ani se zdvojit při předání mezi dvěma inventáři. Žádné pravidlo zde není převzato z kódu, protože kód neexistuje.

### M17.S7 Činnosti

- ACTREF.Carry | role=owner
- ACTREF.Give | role=owner
- ACTREF.Store | role=owner
- ACTREF.Trade | role=participant

Poznámka: plné záznamy ACT.Carry, ACT.Give, ACT.Store a ACT.Trade vytváří CROSS v X5. Carry vlastní tento modul ve smyslu stavu neseného nákladu; rozhodnutí o nošení patří M06. Trade je účastnická role: obchod patří ekonomice a dialogu (M15), inventář dodává jen stav vlastnictví a předání. Crafting je samostatný systém a není činností tohoto modulu.

### M17.S8 Interakce s ostatními moduly

| Kdo | Komu | Jak | Co |
| --- | --- | --- | --- |
| inventar | atributy | čte přes M17.OP.GetCarryingCapacity | Síla pro výpočet nosnosti |
| inventar | dovednosti | čte přes M17.OP.CanUseItem | dovednost potřebná k použití předmětu |
| inventar | svet | čte přes M17.OP.AddItem a M17.OP.HasItem | existence a hmotnost objektu, vlastnictví objektu |
| inventar | resources | čte přes M17.OP.AddItem | materiál jako předmět, šarže výsledku postupu |
| pohyb | inventar | čte přes M17.OP.GetLoad a M17.OP.GetCarryingCapacity | zátěž pro zákaz sprintu a násobič rychlosti |
| boj | inventar | čte přes M17.OP.HasItem | vybavená zbraň a zbroj |
| rozhodovani | inventar | čte přes M17.OP.HasItem a M17.OP.CanUseItem | přípustnost činností, které potřebují předmět |
| inventar | rozhodovani | posílá M17.EV.InventoryFull a M17.EV.Overloaded | plný inventář a přetížení jako podnět |
| korist | inventar | předává přes M17.OP.AddItem | výsledná šarže z kořisti patří do skladu nebo inventáře |

Žádný přímý zápis do cizího stavu: inventář nikdy nezapisuje do stavu jiného modulu ani do světových objektů, jen drží odkazy a počty. Vlastnictví předmětu se mění jen operací TransferItem, která mění odkazy v obou inventářích najednou.

### M17.S9 Scénáře

Žádný scénář SCN.WD modul nepoužívá: scénář vlk loví jelena je bez inventáře a inventář je celý mimo v1. Důvod: vlk nese kořist až jako mrtvolu v M14, ne jako položku inventáře, a první scénář nošení neřeší.

Vlastní test: vstup je entita se Silou 10, capacity_per_strength 5 kg za bod Síly, nosnost 50 kg, prázdný inventář se 2 sloty, předmět o hmotnosti 30 kg. Očekávaný výsledek: AddItem uspěje, load_kg je 30; druhý stejný předmět vrátí chybu překročena nosnost a stav se nezmění; TransferItem na entitu s nosností 20 kg vrátí chybu příjemce překročil nosnost.

### M17.S10 Otevřené body

- OPENREF.OPEN.03 | topic=vyznam slova Action | reason=modul nepouziva pojem Action, ridi se slovnikem ze sekce 4 zadani (viz TERM.Action)
- OPENREF.OPEN.K08 | topic=prostredky jako typovane kontrakty | reason=predmet s roli je prostredkem, vlastnikem predmetu je svetovy system a odkazu tento modul
- OPENREF.OPEN.K15 | topic=presety, kde ziji a semantika | reason=kdo co nosi, resi preset druhu, semantika presetu neni rozhodnuta
- OPENREF.OPEN.43 | note=hranice mezi M17 a svetovym objektovym systemem; plny zaznam v CROSS
- OPENREF.OPEN.44 | note=majetek, vlastnictvi a dluhy, jen inteligentni tvori; plny zaznam v CROSS
- OPENREF.OPEN.50 | note=C25, co presne M05 a M11 z inventare ctou; plny zaznam v CROSS

Odchylky od docs a konceptu:
- DEVREF.DEV.83 | note=M17.S4; plny zaznam v CROSS
- DEVREF.DEV.88 | note=M17.S8; plny zaznam v CROSS
- DEVREF.DEV.92 | note=M17.S3; plny zaznam v CROSS
- DEVREF.DEV.97 | note=M17.S2; plny zaznam v CROSS

### M17.S11 Štítek v1

- V1.M17 | v1=pozdeji | items=zadne | reason=inventar je cely mimo v1, prvni scenar noseni nepotrebuje a docs definici ani instanci nespecifikuji

Všechny klíče, operace, události, parametry a pravidla tohoto modulu mají v1=pozdeji. Kompletní model je výše celý, výřez v1 je prázdný.

Štítky po položkách (návrh OPEN.67): každá položka modelu s vlastním štítkem v1.
- V1.M17.01 | item=KEY.inventar.slots | v1=pozdeji
- V1.M17.02 | item=KEY.inventar.load_kg | v1=pozdeji
- V1.M17.03 | item=KEY.inventar.carrying_capacity_kg | v1=pozdeji
- V1.M17.04 | item=KEY.inventar.slot_count | v1=pozdeji
- V1.M17.05 | item=KEY.inventar.owner_ref | v1=pozdeji
- V1.M17.06 | item=KEY.inventar.equipped_weapon | v1=pozdeji
- V1.M17.07 | item=KEY.inventar.equipped_armor | v1=pozdeji
- V1.M17.08 | item=KEY.inventar.property_list | v1=pozdeji
- V1.M17.09 | item=M17.OP.GetCarryingCapacity | v1=pozdeji
- V1.M17.10 | item=M17.OP.GetLoadModifier | v1=pozdeji
- V1.M17.11 | item=M17.OP.GetLoad | v1=pozdeji
- V1.M17.12 | item=M17.OP.AddItem | v1=pozdeji
- V1.M17.13 | item=M17.OP.RemoveItem | v1=pozdeji
- V1.M17.14 | item=M17.OP.TransferItem | v1=pozdeji
- V1.M17.15 | item=M17.OP.HasItem | v1=pozdeji
- V1.M17.16 | item=M17.OP.CanUseItem | v1=pozdeji
- V1.M17.17 | item=M17.EV.InventoryFull | v1=pozdeji
- V1.M17.18 | item=M17.EV.ItemTransferred | v1=pozdeji
- V1.M17.19 | item=M17.EV.Overloaded | v1=pozdeji
