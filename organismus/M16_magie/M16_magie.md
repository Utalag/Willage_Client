## M16 Magie | ids=magie | v1=pozdeji

### M16.S1 Účel

Modul M16 vlastní magickou zásobu jedince (Mana), její regeneraci, seznam kouzel, cenu kouzlení a odolnost vůči magii. KÓD NEEXISTUJE: žádný kód modulu magie není v main ani v MiniMaxu, modul je odložený rozhodnutím Jana z 2026-12-05 (t1293u) a zůstává jen jako rezervované Id. Modul nevlastní boj (M11), atributy (M02), povolání a dovednosti (M15), potřeby (M03) ani inventář (M17). Kouzlo jako činnost se rozhoduje v M06 a provádí přes workflow činnosti; tento modul dodává jen stav many a cenu seslání. Magie je ve v1 celá odložená, specifikace je plná šablona na úrovni kontraktů se štítkem později.

### M16.S2 Vlastněné stavové klíče

- KEY.magie.mana | owner=magie | type=float | unit=mana 0 až 100 | v1=pozdeji | src=doc
- KEY.magie.mana_max | owner=magie | type=float | unit=mana | v1=pozdeji | src=doc
- KEY.magie.mana_source | owner=magie | type=enum | unit=zdroj many | v1=pozdeji | src=doc
- KEY.magie.is_magical | owner=magie | type=bool | unit=ano nebo ne | v1=pozdeji | src=new
- KEY.magie.mana_regen_rate | owner=magie | type=float | unit=mana za herni hodinu | v1=pozdeji | src=new
- KEY.magie.spell_list | owner=magie | type=list | unit=seznam kouzel | v1=pozdeji | src=new
- KEY.magie.casting_fatigue | owner=magie | type=float | unit=body unavy za seslani | v1=pozdeji | src=new
- KEY.magie.magic_resistance | owner=magie | type=float | unit=bezrozmerne 0 az 1 | v1=pozdeji | src=new
- KEY.magie.magic_sensitivity | owner=magie | type=float | unit=bezrozmerne 0 az 1 | v1=pozdeji | src=new
- KEY.magie.mana_burn | owner=magie | type=float | unit=body pretizeni | v1=pozdeji | src=new
- KEY.magie.magic_corruption | owner=magie | type=float | unit=body zkazeni | v1=pozdeji | src=new

Poznámka: klíč mana_max je dopočet z definice druhu upravený genetikou; tabulka many vázaná na Inteligenci nebo Obratnost podle hlavního povolání je návrh z docs M16, ne rozhodnutí (viz OPEN.42). Klíč is_magical je nový: z M01 příznak Magicke odchází (R-2026-12-06-04), kam přesně patří, není rozhodnuto (viz OPEN.41).

### M16.S3 Závislosti

- DEP.magie.identita | kind=req | via=read | uses=M01.OP.GetSpecies
- DEP.magie.atributy | kind=req | via=read | uses=M02.OP.GetBonus
- DEP.magie.povolani | kind=opt | via=read | uses=M15.OP.GetSkillLevel
- DEP.magie.potreby | kind=opt | via=op | uses=M03.OP.AddFatigue

Poznámka: docs M16 uvádějí závislosti M1, M2 a M11 bez rozlišení povinné a volitelné; rozdělení výše plyne z pravidla, že identita je povinná pro každou entitu (R-2026-12-06-02), a z toho, že boj jen přijímá událost seslání (viz DEV.81).

### M16.S4 Operace a události

- M16.OP.GetMana | in=entity | out=aktualni mana | pre=modul pritomen | err=modul chybi | mutates=ne | v1=pozdeji
- M16.OP.GetManaMax | in=entity | out=maximalni mana | pre=modul pritomen | err=modul chybi | mutates=ne | v1=pozdeji
- M16.OP.SpendMana | in=entity;amount | out=nova mana;uspech | pre=mana >= amount | err=nedostatek many | mutates=ano | v1=pozdeji
- M16.OP.RegenerateMana | in=entity;dt | out=nova mana | pre=modul pritomen | err=modul chybi | mutates=ano | v1=pozdeji
- M16.OP.CanCast | in=entity;spell | out=ano nebo ne;duvod | pre=kouzlo v seznamu | err=kouzlo nezname;nedostatek many;unava nad prahem | mutates=ne | v1=pozdeji
- M16.EV.ManaDepleted | producer=magie | consumers=rozhodovani,boj | payload=entity;mana | interrupts=none | v1=pozdeji
- M16.EV.SpellCast | producer=magie | consumers=boj,svet | payload=caster;spell;target;cost_mana;cost_fatigue | interrupts=none | v1=pozdeji

Poznámka: operace CanCast kontroluje tvrdou přípustnost (kouzlo známo, dost many, únava pod prahem vyčerpání podle R-2026-12-05-12: vyčerpaná nesesílá kouzla). Cena seslání je čas plus únava plus spotřebovaná mana (sekce 4 zadání: cena je čas plus únava plus spotřebovaný materiál; mana je zde spotřebovaný zdroj).

### M16.S5 Parametry

- PAR.M16.mana_max_zaklad | unit=mana | default=neuvedeno | range=0 az 100 | status=navrh | src=new | code=
- PAR.M16.mana_regen_zaklad | unit=mana za herni hodinu | default=neuvedeno | range=0 az 100 | status=navrh | src=new | code=
- PAR.M16.casting_fatigue_zaklad | unit=body unavy za seslani | default=neuvedeno | range=0 az 100 | status=navrh | src=new | code=
- PAR.M16.magic_resistance_zaklad | unit=bezrozmerne | default=neuvedeno | range=0 az 1 | status=navrh | src=new | code=
- PAR.M16.mana_default_zver | unit=mana | default=0 | range=0 az 0 | status=navrh | src=doc | code=

Poznámka: žádná hodnota není rozhodnutá a žádný kód neexistuje, proto je každé code prázdné. Default 0 u zvířat je návrh z docs M16, ne rozhodnutí Jana (viz DEV.94).

### M16.S6 Pravidla a vzorce

- RULE.M16.ManaRegen | formula=mana(t+dt) = min(mana_max, mana(t) + mana_regen_rate * dt) | inputs=mana;mana_max;mana_regen_rate;dt | status=navrh | src=new
- RULE.M16.SpendMana | formula=nova mana = mana - amount, jen pokud mana >= amount, jinak chyba | inputs=mana;amount | status=navrh | src=new
- RULE.M16.CanCast | formula=pristupne = kouzlo v spell_list a mana >= cost_mana a stupen unavy neni Vyczerpana ani horsi | inputs=spell_list;mana;cost_mana;stupen unavy | status=navrh | src=doc
- RULE.M16.ManaMaxByAttribute | formula=mana_max = tabulka many podle hlavniho povolani, vazana na Inteligenci nebo Obratnost | inputs=hlavni povolani;Inteligence;Obratnost | status=navrh | src=doc

Poznámka: pravidlo ManaMaxByAttribute je návrh z docs M16; které povolání vede na který atribut, není rozhodnuto (viz OPEN.42). Žádné pravidlo zde není převzato z kódu, protože kód neexistuje.

### M16.S7 Činnosti

- ACTREF.CastSpell | role=owner
- ACTREF.Learn | role=participant
- ACTREF.Treat | role=participant

Poznámka: plné záznamy ACT.CastSpell, ACT.Learn a ACT.Treat vytváří CROSS v X5. CastSpell vlastní tento modul ve smyslu stavu many a ceny; rozhodnutí o seslání patří M06 a provedení patří workflow činnosti. Treat je účastnická role: koncept uvádí kouzla jako nejvyšší stupeň léčení (LE4 Kouzla), ale léčení samotné patří M12 a M03. Learn je účastnická role: učení kouzla je učení s cenou podle sekce 4 zadání.

### M16.S8 Interakce s ostatními moduly

| Kdo | Komu | Jak | Co |
| --- | --- | --- | --- |
| magie | atributy | čte přes M16.OP.GetManaMax | Inteligence, Obratnost pro tabulku many |
| magie | povolani | čte přes M16.OP.GetManaMax | hlavní povolání pro volbu atributu tabulky |
| magie | potreby | volá M16.OP.SpendMana, únava se čte pro CanCast | cena kouzlení v únavě, práh vyčerpání |
| magie | boj | posílá M16.EV.SpellCast | seslání kouzla jako vstup boje |
| rozhodovani | magie | čte přes M16.OP.CanCast a M16.OP.GetMana | přípustnost seslání v L3 utilitě |
| boj | magie | přijímá M16.EV.SpellCast | účinek kouzla v boji |
| svet | magie | přijímá M16.EV.SpellCast | účinek kouzla mimo boj |

Žádný přímý zápis do cizího stavu: magie nikdy nezapisuje do stavu jiného modulu, únavu z kouzlení předává jako požadavek přes rozhraní potřeb (operaci AddFatigue vlastní M03, zde se jen volá).

### M16.S9 Scénáře

Žádný scénář SCN.WD modul nepoužívá: scénář vlk loví jelena je bez magie a magie je celá mimo v1. Důvod: vlk ani jelen nemají manu ani kouzla a první scénář magii nepotřebuje.

Vlastní test: vstup je entita s modulem magie, mana 10, mana_max 100, mana_regen_rate 5 za herní hodinu, kouzlo v seznamu s cenou 20 many. Očekávaný výsledek: CanCast vrátí ne s důvodem nedostatek many; po jedné herní hodině regenerace je mana 15; SpendMana s částkou 20 vrátí chybu nedostatek many a mana zůstane 15.

### M16.S10 Otevřené body

- OPENREF.OPEN.03 | topic=vyznam slova Action | reason=modul nepouziva pojem Action, ridi se slovnikem ze sekce 4 zadani (viz TERM.Action)
- OPENREF.OPEN.K08 | topic=prostredky jako typovane kontrakty | reason=kouzlo je znalost a mana je spotrebovavany zdroj, typ kontraktu neni rozhodnut
- OPENREF.OPEN.K09 | topic=stav beziciho workflow | reason=seslani kouzla je krok workflow v M06, samostatny engine se nestavi
- OPENREF.OPEN.K16 | topic=geneticka korekce odlozena | reason=genetika modulu je prazdny slot, vrozeny talent je jen navrh
- OPENREF.OPEN.41 | note=je magie modul, nebo konfigurace atributy nebo boj; plny zaznam v CROSS
- OPENREF.OPEN.42 | note=tabulka many a mana u zivocichu; plny zaznam v CROSS

Odchylky od docs a konceptu:
- DEVREF.DEV.81 | note=M16.S3; plny zaznam v CROSS
- DEVREF.DEV.82 | note=M16.S6; plny zaznam v CROSS
- DEVREF.DEV.90 | note=M16.S4; plny zaznam v CROSS
- DEVREF.DEV.94 | note=M16.S5; plny zaznam v CROSS
- DEVREF.DEV.99 | note=M16.S7; plny zaznam v CROSS

### M16.S11 Štítek v1

- V1.M16 | v1=pozdeji | items=zadne | reason=magie je odlozena rozhodnutim Jana z 2026-12-05 (t1293u), ve v1 neni ani mana ani kouzla ani odolnost vuci magii

Všechny klíče, operace, události, parametry a pravidla tohoto modulu mají v1=pozdeji. Kompletní model je výše celý, výřez v1 je prázdný.

Štítky po položkách (návrh OPEN.67): každá položka modelu s vlastním štítkem v1.
- V1.M16.01 | item=KEY.magie.mana | v1=pozdeji
- V1.M16.02 | item=KEY.magie.mana_max | v1=pozdeji
- V1.M16.03 | item=KEY.magie.mana_source | v1=pozdeji
- V1.M16.04 | item=KEY.magie.is_magical | v1=pozdeji
- V1.M16.05 | item=KEY.magie.mana_regen_rate | v1=pozdeji
- V1.M16.06 | item=KEY.magie.spell_list | v1=pozdeji
- V1.M16.07 | item=KEY.magie.casting_fatigue | v1=pozdeji
- V1.M16.08 | item=KEY.magie.magic_resistance | v1=pozdeji
- V1.M16.09 | item=KEY.magie.magic_sensitivity | v1=pozdeji
- V1.M16.10 | item=KEY.magie.mana_burn | v1=pozdeji
- V1.M16.11 | item=KEY.magie.magic_corruption | v1=pozdeji
- V1.M16.12 | item=M16.OP.GetMana | v1=pozdeji
- V1.M16.13 | item=M16.OP.GetManaMax | v1=pozdeji
- V1.M16.14 | item=M16.OP.SpendMana | v1=pozdeji
- V1.M16.15 | item=M16.OP.RegenerateMana | v1=pozdeji
- V1.M16.16 | item=M16.OP.CanCast | v1=pozdeji
- V1.M16.17 | item=M16.EV.ManaDepleted | v1=pozdeji
- V1.M16.18 | item=M16.EV.SpellCast | v1=pozdeji
