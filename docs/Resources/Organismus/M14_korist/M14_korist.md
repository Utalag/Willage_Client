## M14 Kořist | ids=korist | v1=partial

### M14.S1 Účel

Modul `korist` vlastní stav těla po smrti (čerstvost, poškození) a potenciál částí druhu, tedy co z tvora zbude po smrti. Má ho každý organismus. Modul nevlastní katalog materiálů, postupy získávání, výtěžnost ani zachování hmoty, ty patří do samostatné oblasti Resources. Modul nevlastní dovednosti, ty patří M15 `dovednosti`. Modul nevlastní crafting, ten je samostatný systém. Modul nevlastní smrt samotnou, tu vlastní M12 `zdravi`. Kód modulu neexistuje. Zdrojem jsou jen docs `main/docs/Resources/Organismus/M14_korist/M14_korist.md` a KONCEPT_ORGANISMU.md, to se tu uvádí výslovně podle zadání.

### M14.S2 Vlastněné stavové klíče

- KEY.korist.carcass_state | owner=korist | type=enum | unit=cerstva, chladnouci, zkazena, vycerpana, zadna | v1=v1 | src=doc
- KEY.korist.carcass_freshness | owner=korist | type=float | unit=body 0 az 100 | v1=v1 | src=doc
- KEY.korist.carcass_damage | owner=korist | type=float | unit=body 0 az 100 | v1=v1 | src=doc
- KEY.korist.carcass_created_tick | owner=korist | type=int | unit=tik vytvoreni | v1=v1 | src=new
- KEY.korist.carcass_position | owner=korist | type=string | unit=pozice ve svete | v1=v1 | src=new
- KEY.korist.part_potential | owner=korist | type=list | unit=seznam id casti tela druhu s mnozstvim a kvalitou | v1=pozdeji | src=doc
- KEY.korist.remaining_mass | owner=korist | type=float | unit=kg zbyvajici hmoty | v1=v1 | src=new

Klíč `part_potential` je potenciál částí druhu z `LootProfile`, tedy seznam `AnatomyPart.Id` dostupných z těla. Klíč `remaining_mass` sleduje, kolik hmoty v mrtvole zbývá, a součet odebraných podčástí nikdy nepřesáhne výchozí množství. Klíč `carcass_freshness` klesá časem, rychlost kažení je otevřená v OPEN.38.

### M14.S3 Závislosti

- DEP.korist.anatomie | kind=req | via=read | uses=M02.OP.GetDimensions
- DEP.korist.uroven_vitalita | kind=opt | via=read | uses=M12.OP.GetHealth
- DEP.korist.zdravi | kind=event | via=event | uses=M12.EV.Death
- DEP.korist.potreby | kind=opt | via=read | uses=M03.OP.GetUrgency
- DEP.korist.dovednosti | kind=opt | via=read | uses=M15.OP.GetSkillLevel

Závislosti podle docs M14: M2, M3 a M12. Závislost na `zdravi` je událostní, smrt přichází událostí `M12.EV.Death` a M14 na ni vytvoří mrtvolu. Závislost na `potreby` je tu proto, že krmení z mrtvoly sytí hlad a M14 jen hlásí, kolik hmoty se snědlo. Závislost na `dovednosti` je tu proto, že dovednost ovlivní, co se z mrtvoly dokáže získat, ale materiál nevytvoří, jen zlepší využití.

### M14.S4 Operace a události

- M14.OP.CreateCarcass | in=entity;cause;position | out=carcass_state je cerstva; carcass_freshness je 100 | pre=prisla udalost M12.EV.Death | err=entita nezila | mutates=ano | v1=v1
- M14.OP.GetCarcassState | in=zadny | out=carcass_state; carcass_freshness; carcass_damage; remaining_mass | pre=mrtvola existuje | err=mrtvola neexistuje | mutates=ne | v1=v1
- M14.OP.GetPartPotential | in=zadny | out=seznam casti tela druhu s mnozstvim a kvalitou | pre=profil druhu existuje | err=profil neexistuje | mutates=ne | v1=pozdeji
- M14.OP.ConsumePart | in=part_id;mass | out=nove remaining_mass; carcass_state | pre=cast existuje v mrtvole; mass je vetsi nez 0 | err=cast neexistuje; mass je vetsi nez zbytek | mutates=ano | v1=v1
- M14.OP.TickDecay | in=uplynuly herni cas | out=nova carcass_freshness; carcass_state | pre=mrtvola existuje | err=zadny | mutates=ano | v1=pozdeji
- M14.OP.RemoveCarcass | in=zadny | out=carcass_state je zadna | pre=mrtvola je vycerpana nebo zkazena | err=mrtvola jeste ma hmotu a je cerstva | mutates=ano | v1=v1

Operace `CreateCarcass` je jediná cesta vzniku mrtvoly, viz DEV.78 a C27. Operace `ConsumePart` snižuje `remaining_mass` a je cestou, jak krmení po ulovení snižuje hlad: hlad klesá krmením, ne ulovením. Výtěžnost a kvalita šarže patří do Resources, M14 je nepočítá.

Události:

- M14.EV.CarcassCreated | producer=korist | consumers=rozhodovani,potreby | payload=carcass_id;species;position;mass | interrupts=none | v1=v1
- M14.EV.CarcassDepleted | producer=korist | consumers=rozhodovani | payload=carcass_id;reason | interrupts=none | v1=v1
- M14.EV.CarcassSpoiled | producer=korist | consumers=rozhodovani,potreby | payload=carcass_id;freshness | interrupts=none | v1=pozdeji

Událost `CarcassCreated` je nová, docs M14 vznik mrtvoly neměly. Mrtvola přetrvává jako zdroj, který může převzít jiný vlk, a krmení cílí na mrtvolu, ne na živou kořist. Žádná událost M14 nepřerušuje činnost.

### M14.S5 Parametry

- PAR.M14.freshness_start | unit=body 0 az 100 | default=100 | range=0 az 100 | status=navrh | src=doc | code=none
- PAR.M14.spoilage_rate | unit=body za herni hodinu | default=neurceno | range=0 az 100 | status=navrh | src=new | code=none
- PAR.M14.carcass_lifetime_s | unit=herni s | default=neurceno | range=otevreno | status=navrh | src=new | code=none
- PAR.M14.yield_mass_fraction | unit=podil 0 az 1 | default=neurceno | range=0 az 1 | status=navrh | src=doc | code=none

Počáteční čerstvost 100 je návrh, docs M14 konkrétní pole jen navrhují (`CarcassFreshness`, `SpoilageRate`, pach). Rychlost kažení a životnost mrtvoly jsou otevřené v OPEN.38. Parametr `yield_mass_fraction` je orientační využitelná hmota a patří do oblasti Resources, M14 ho jen přebírá jako vstup, nepočítá ho.

### M14.S6 Pravidla a vzorce

- RULE.M14.CarcassCreatedOnDeath | formula=smrt entity (udalost M12.EV.Death) vytvori mrtvolu pres M14.OP.CreateCarcass; mrtvola ma stav cerstva, cerstvost 100 a hmotu podle druhu a stavu tela | inputs=entity; cause; position; stav tela | status=rozhodnuto | src=new
- RULE.M14.FeedingFollowsCatch | formula=po uloveni nasleduje krmeni; hlad klesa krmenim, ne ulovenim; krmeni cili na mrtvolu pres M14.OP.ConsumePart | inputs=mrtvola; hlad lovce | status=rozhodnuto | src=koncept
- RULE.M14.CarcassPersists | formula=mrtvola pretrvava jako zdroj; kdyz je lovec vystridan nebo prerusen, zustane jen mrtvola a lovec zustane hladovy; mrtvolu muze prevzit a dojid jiny vlk | inputs=remaining_mass; carcass_state | status=rozhodnuto | src=koncept
- RULE.M14.FreshnessDecay | formula=cerstvost klesa casem podle spoilage_rate; kdyz cerstvost klesne na 0, je mrtvola zkazena; rychlost je otevrena v OPEN.38 | inputs=uplynuly herni cas; spoilage_rate | status=navrh | src=doc
- RULE.M14.PartPotentialFromAnatomy | formula=potencial casti druhu je seznam AnatomyPart.Id z tela; kazda polozka nese mnozstvi, kvalitu, obtiznost ziskani a pozadovanou dovednost | inputs=anatomie druhu; LootProfile | status=rozhodnuto | src=doc
- RULE.M14.MassConservation | formula=soucet podcasti je mensi nebo roven vychozimu mnozstvi; rozebirani nevytvari hmotu navic | inputs=remaining_mass; odebrana hmota | status=rozhodnuto | src=doc
- RULE.M14.SkillImprovesUse | formula=dovednost nevyrobi material, ktery v entite nebyl; jen zlepsi vyuziti, identifikaci a zachovani kvality | inputs=dovednost; nastroj; cast tela | status=rozhodnuto | src=doc
- RULE.M14.DecompositionTree | formula=rozklad jde po strome casti: jelen se rozklada na hlavu, trup, koncetiny, kuzi, organy a krev; vystup jednoho kroku je vstup dalsiho | inputs=strom casti druhu | status=rozhodnuto | src=doc

Rozklad (Decomposition) je obecný systém pravidel, ne jen řeznictví, a platí stejně pro zvíře, rostlinu, strom, nerost i nestvůru. Postupy bourání a sběru patří do Resources, M14 dodá jen potenciál a stav těla.

### M14.S7 Činnosti

- ACTREF.Eat | role=participant
- ACTREF.Hunt | role=participant

Činnost Eat (krmení) patří M03 a M06, M14 se jí účastní tím, že dodává mrtvolu jako zdroj potravy. Činnost Hunt patří M06, M14 se jí účastní tím, že po ulovení vytvoří mrtvolu. Plné záznamy ACT.Eat a ACT.Hunt s potřebou, workflow, cenou a důsledky píše CROSS do X5.

### M14.S8 Interakce s ostatními moduly

| Kdo | Komu | Jak | Co |
| --- | --- | --- | --- |
| korist | rozhodovani | událost M14.EV.CarcassCreated | mrtvola je k dispozici ke krmení |
| korist | potreby | událost M14.EV.CarcassCreated a M14.EV.CarcassSpoiled | zdroj potravy a jeho stav |
| zdravi | korist | událost M12.EV.Death | smrt, vznik mrtvoly |
| potreby | korist | operace M14.OP.ConsumePart | krmení snižuje hlad |
| dovednosti | korist | čtení dovednosti | co se z mrtvoly dokáže získat |
| anatomie | korist | čtení částí těla | potenciál částí druhu |

Žádný přímý zápis do cizího stavu. M14 nikdy nemění hlad, ten mění jen `potreby` přes krmení.

### M14.S9 Scénáře

Scénář vlk loví jelena používá krok SCN.WD.11 (zpracování kořisti, krmení, pokles hladu, vznik mrtvoly, co když vlk není hladový), plný záznam píše CROSS do X9. Vlastní test modulu: vstup: jelen zemřel, M12 vyhlásí Death s příčinou zraneni, pozice je louka. Očekávaný výsledek: CreateCarcass vytvoří mrtvolu ve stavu cerstva s čerstvostí 100, vyhlásí se M14.EV.CarcassCreated, vlk sní přes ConsumePart 5 kg, remaining_mass klesne o 5 kg a hlad vlka klesne až krmením, ne ulovením. Když vlk krmení přeruší, mrtvola zůstane a jiný vlk ji může dojíst.

### M14.S10 Otevřené body

- Poznámka řezu 5 M06 (DEV.140, DEV.141, DEV.152): v řezu 5 drží mrtvolu svět, ne modul `korist` organismu; vznik ohlášením usmrcení (`TryReportKill`), spotřeba `ConsumeCarcass` bez částí těla, expirace jen zmizení zdroje. Pach mrtvoly je pracovní datum světa (`SmellOutputRadiusM` roste se stářím), organismus ho zatím nečte. Vlastník mrtvoly v organismu a části těla zůstávají otevřené.

- OPENREF.OPEN.07
- OPENREF.OPEN.09
- OPENREF.OPEN.38 | note=jak dlouho mrtvola vydrzi a jak rychle se kazi; plny zaznam v CROSS
- OPENREF.OPEN.39 | note=obsah profilu koristi pro jednotlive druhy (ktere casti a materialy); plny zaznam v CROSS

- DEVREF.DEV.78 | note=M14.S4 a M14.S6; plny zaznam v CROSS
- DEVREF.DEV.79 | note=M14.S1 a M14.S5; plny zaznam v CROSS

### M14.S11 Štítek v1

- V1.M14 | v1=partial | items=CreateCarcass, GetCarcassState, ConsumePart, CarcassCreated, CarcassDepleted, carcass_state, carcass_freshness, carcass_damage, remaining_mass, krmeni po uloveni, mrtvola jako zdroj k prevzeti

Do v1 nepatří: potenciál částí druhu s detailním profilem, kažení a životnost mrtvoly s rozhodnutými hodnotami (OPEN.38), rozklad na jemné části a zpracování (Resources, později).

Štítky po položkách (návrh OPEN.67): každá položka modelu s vlastním štítkem v1.
- V1.M14.01 | item=KEY.korist.carcass_state | v1=v1
- V1.M14.02 | item=KEY.korist.carcass_freshness | v1=v1
- V1.M14.03 | item=KEY.korist.carcass_damage | v1=v1
- V1.M14.04 | item=KEY.korist.carcass_created_tick | v1=v1
- V1.M14.05 | item=KEY.korist.carcass_position | v1=v1
- V1.M14.06 | item=KEY.korist.part_potential | v1=pozdeji
- V1.M14.07 | item=KEY.korist.remaining_mass | v1=v1
- V1.M14.08 | item=M14.OP.CreateCarcass | v1=v1
- V1.M14.09 | item=M14.OP.GetCarcassState | v1=v1
- V1.M14.10 | item=M14.OP.GetPartPotential | v1=pozdeji
- V1.M14.11 | item=M14.OP.ConsumePart | v1=v1
- V1.M14.12 | item=M14.OP.TickDecay | v1=pozdeji
- V1.M14.13 | item=M14.OP.RemoveCarcass | v1=v1
- V1.M14.14 | item=M14.EV.CarcassCreated | v1=v1
- V1.M14.15 | item=M14.EV.CarcassDepleted | v1=v1
- V1.M14.16 | item=M14.EV.CarcassSpoiled | v1=pozdeji
