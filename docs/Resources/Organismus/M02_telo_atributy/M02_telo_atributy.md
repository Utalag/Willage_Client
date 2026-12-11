## M02 Anatomie a atributy | ids=anatomie,atributy | v1=v1

### M02.S1 Účel

Modul `anatomie` nese fyzickou stavbu těla: herní rozměry, reálnou hmotnost a dopočtenou velikostní třídu. Modul `atributy` nese šest základních atributů (zvířata jen čtyři) s hodnotou a dopočteným bonusem; výslednou hodnotu s postihy z únavy skládá fasáda entity, ne tento modul. Modul nevlastní nosnost (tu počítá M17 ze Síly), šířku těla (jen grafika), části těla ani růst; ty jsou mimo první verzi. Čísla z tohoto modulu čtou pohyb, vnímání, boj, inventář i potřeby.

### M02.S2 Vlastněné stavové klíče

Klíče jsou snake_case a globálně jedinečné v celém modelu; sjednocení pravidla pojmenování dělá CROSS (X2). `SizeClass` se neukládá, dopočítává se z herních rozměrů. Klíče atributů vlastní modul jen pro atributy, které sada druhu opravdu má; zvířecí modul klíče `charisma` a `appearance` nevlastní.

- KEY.anatomie.height_m | owner=anatomie | type=float | unit=m, herni vyska | v1=v1 | src=kod
- KEY.anatomie.length_m | owner=anatomie | type=float | unit=m, herni delka, u humanoidu hloubka tela | v1=v1 | src=kod
- KEY.anatomie.mass_kg | owner=anatomie | type=float | unit=kg, realna hmotnost | v1=v1 | src=kod
- KEY.atributy.strength | owner=atributy | type=int | unit=stupen 1 az 40, 0 jen inteligence | v1=v1 | src=kod
- KEY.atributy.dexterity | owner=atributy | type=int | unit=stupen 1 az 40 | v1=v1 | src=kod
- KEY.atributy.toughness | owner=atributy | type=int | unit=stupen 1 az 40 | v1=v1 | src=kod
- KEY.atributy.intelligence | owner=atributy | type=int | unit=stupen 0 az 40, 0 jen inteligence | v1=v1 | src=kod
- KEY.atributy.charisma | owner=atributy | type=int | unit=stupen 1 az 40, jen humanoidi | v1=v1 | src=kod
- KEY.atributy.appearance | owner=atributy | type=int | unit=stupen 1 az 40, jen humanoidi | v1=v1 | src=kod

Definice druhu: `SpeciesAnatomy` (herní HeightM a LengthM, reálné MassKgMin a MassKgMax, volitelné HeightMMin a HeightMMax, SizeClass jen dopočtená) a `SpeciesAttributes` (sada AttributeSet, výchozí hodnoty AttributeBaseline, volitelné Endurance). Bonus atributu se neukládá, počítá se z tabulky. Vytrvalost Endurance není atribut, nemá klíč ani položku v sadě.

### M02.S3 Závislosti

- DEP.anatomie.identita | kind=req | via=read | uses=M01.OP.GetAgeDays, M01.OP.GetSex
- DEP.atributy.identita | kind=req | via=read | uses=M01.OP.HasTag

`anatomie` čte z `identita` věk a pohlaví pro pozdější růst a dimorfismus. `atributy` čte štítky druhu pro sadu atributů. Žádné volitelné závislosti. `atributy` nesmí záviset na `potreby` (cyklus, protože `potreby` vyžadují `atributy`); postihy z únavy dosadí fasáda.

### M02.S4 Operace a události

- M02.OP.GetDimensions | in=nic | out=height_m;length_m;mass_kg jedince | pre=anatomie pritomna | err=bez anatomie chyba, entita bez tela nema rozmery | mutates=ne | v1=v1
- M02.OP.GetSizeClass | in=nic | out=SizeClass A0 az E, dopocet z hernich rozmeru | pre=rozmery kladne a konecne | err=neplatny rozmer | mutates=ne | v1=v1
- M02.OP.GetBaseline | in=AttributeId | out=zakladni hodnota atributu jedince | pre=atribut je v sade druhu | err=atribut mimo sadu, jasna ceska vyjimka | mutates=ne | v1=v1
- M02.OP.GetBonus | in=AttributeId | out=bonus z tabulky, neuklada se | pre=atribut je v sade druhu | err=atribut mimo sadu; stupen 33 az 40 odmítnut jako provizorium | mutates=ne | v1=v1
- M02.OP.GetEndurance | in=nic | out=vytrvalost, Endurance druhu nebo zakladni Odolnost jedince | pre=atributy pritomny | err=zadna | mutates=ne | v1=v1
- M02.OP.GetEffectiveAttributeBonus | in=AttributeId;fatiguePenalty | out=vysledny bonus, zakladni bonus minus postih, sklade fasada entity | pre=atribut je v sade druhu, postih 0 a vice | err=zaporny postih; inteligence ma podlahu bonus stupne 2 (minus 4) a tvorum s inteligenci 2 a mene se postih k inteligenci neaplikuje | mutates=ne | v1=v1

Události: žádné. Moduly jsou v první verzi po vytvoření neměnné; změna základu (trénink, růst) přijde později a půjde jen přes vlastníka. Důvod: rozměry a základní atributy se během hry v první verzi nemění.

### M02.S5 Parametry

- PAR.M02.skala_atributu | unit=stupen | default=1 | range=1 az 40, 0 jen inteligence | status=rozhodnuto | src=M02 docs, odsouhlaseno 2026-12-06 | code=cs/Willage.Organism/Attributes/AttributeBonusTable.cs, MaxConfirmedDegree
- PAR.M02.bonus_0_inteligence | unit=bonus | default=-10 | range=-10 | status=rozhodnuto | src=M02 docs, t1289u | code=cs/Willage.Organism/Attributes/AttributeBonusTable.cs, BonusFor
- PAR.M02.bonus_1 | unit=bonus | default=-5 | range=-5 | status=rozhodnuto | src=M02 docs, tabulka bonusu potvrzena pro 1 az 32 | code=cs/Willage.Organism/Attributes/AttributeBonusTable.cs, BonusFor
- PAR.M02.bonus_10_12 | unit=bonus | default=0 | range=0 | status=rozhodnuto | src=M02 docs, tabulka bonusu potvrzena pro 1 az 32 | code=cs/Willage.Organism/Attributes/AttributeBonusTable.cs, BonusFor
- PAR.M02.bonus_31_32 | unit=bonus | default=10 | range=10 | status=rozhodnuto | src=M02 docs, tabulka bonusu potvrzena pro 1 az 32 | code=cs/Willage.Organism/Attributes/AttributeBonusTable.cs, BonusFor
- PAR.M02.sizeclass_A0 | unit=m | default=0.25 | range=0 az 0.25 | status=rozhodnuto | src=M02 docs, ciselnik SizeClass | code=cs/Willage.Organism/Anatomy/SizeClassRules.cs, FromGameDimensions
- PAR.M02.sizeclass_A | unit=m | default=1.5 | range=0.25 az 1.5 | status=rozhodnuto | src=M02 docs, ciselnik SizeClass | code=cs/Willage.Organism/Anatomy/SizeClassRules.cs, FromGameDimensions
- PAR.M02.sizeclass_B | unit=m | default=2 | range=1.5 az 2 | status=rozhodnuto | src=M02 docs, ciselnik SizeClass | code=cs/Willage.Organism/Anatomy/SizeClassRules.cs, FromGameDimensions
- PAR.M02.sizeclass_C | unit=m | default=3 | range=2 az 3 | status=rozhodnuto | src=M02 docs, ciselnik SizeClass | code=cs/Willage.Organism/Anatomy/SizeClassRules.cs, FromGameDimensions
- PAR.M02.sizeclass_D | unit=m | default=20 | range=3 az 20 | status=pracovni | src=M02 docs meze D a E nemaji, provizorium v kodu | code=cs/Willage.Organism/Anatomy/SizeClassRules.cs, ProvisionalClassDUpperBoundM
- PAR.M02.rozmery_druhu | unit=m a kg | default=lan vyska 1.1, delka 1.4, hmotnost 120; zajic 0.35, 0.5, 4.0; vlk 0.8, 1.1, 30; clovek 1.75, 0.5, 81; skret 1.25, 0.4, 70 | range=vyska a delka herni, hmotnost realna | status=navrh | src=M02 docs, BodyMetrics, testovaci hodnoty | code=
- PAR.M02.atributy_druhu | unit=stupen | default=lan Sila 14, Obratnost 15, Odolnost 12, Inteligence 1; zajic 3, 17, 6, 1; vlk 12, 15, 10, 1; clovek 11, 11, 11, 12, Charisma 10, Vzhled 10; skret 9, 11, 8, 4, Charisma 3, Vzhled 3 | range=1 az 32, 0 jen inteligence | status=navrh | src=M02 docs, testovaci data, cekaji na potvrzeni | code=
- PAR.M02.endurance_druhu | unit=stupen | default=lan 13; vlk 18; zajic, clovek a skret nezadano, plati Odolnost | range=1 az 32 | status=pracovni | src=M03 docs, t17u bod 8, skala provizorne 1 az 32 | code=cs/Willage.Organism/Attributes/SpeciesAttributes.cs, Endurance
- PAR.M02.intelligence_min_degree | unit=stupeň | default=0 | range=0 až 32 | status=rozhodnuto | src=MiniMax M4 (kód M02 AttributeBonusTable) | code=Attributes/AttributeBonusTable.cs IntelligenceMinDegree
- PAR.M02.other_attributes_min_degree | unit=stupeň | default=1 | range=1 až 32 | status=rozhodnuto | src=MiniMax M4 (kód M02 AttributeBonusTable) | code=Attributes/AttributeBonusTable.cs OtherAttributesMinDegree
- PAR.M02.intelligence_floor_bonus | unit=bonus | default=-4 | range=-10 až 0 | status=rozhodnuto | src=MiniMax M4 (kód M02 AttributeBonusTable) | code=Attributes/AttributeBonusTable.cs IntelligenceFloorBonus
- PAR.M02.max_endurance | unit=stupeň | default=32 | range=1 až 32 | status=pracovni | src=MiniMax M4 (kód M02, provizorní horní mez) | code=Attributes/SpeciesAttributes.cs MaxEndurance
- PAR.M02.sizeclass_E | unit=m | default=20 | range=20 až nekonečno | status=pracovni | src=MiniMax M4 (kód M02, provizorium) | code=Anatomy/SizeClass.cs SizeClass.E

### M02.S6 Pravidla a vzorce

- RULE.M02.Bonus | formula=bonus je tabulka stupne: 0 je minus 10 jen u inteligence, 1 je minus 5, 2 az 3 minus 4, 4 az 5 minus 3, 6 az 7 minus 2, 8 az 9 minus 1, 10 az 12 je 0, 13 az 14 je plus 1, 15 az 16 plus 2, 17 az 18 plus 3, 19 az 20 plus 4, 21 a 22 plus 5, 23 az 24 plus 6, 25 az 26 plus 7, 27 az 28 plus 8, 29 az 30 plus 9, 31 az 32 plus 10 | inputs=stupen atributu | status=rozhodnuto | src=doc
- RULE.M02.SizeClass | formula=trida je podle maxima z hernich HeightM a LengthM vuci horni mezi tridy, hodnota presne na mezi patri do nizsi tridy, meze A0 0.25, A 1.5, B 2, C 3, D 20 provizorium, nad 20 je E | inputs=height_m;length_m | status=rozhodnuto | src=doc
- RULE.M02.EffectiveBonus | formula=vysledny bonus je zakladni bonus minus postih z unavy, postih se odecita od bonusu ne od zakladu, inteligence nikdy pod bonus stupne 2 (minus 4), tvorum s inteligenci 2 a mene unava inteligenci nesnizuje vubec | inputs=bonus;postih;inteligence | status=rozhodnuto | src=doc
- RULE.M02.Endurance | formula=vytrvalost je Endurance druhu, je-li zadano, jinak zakladni Odolnost jedince, plati pro sirku stupne unavy, nalehavost i sprint | inputs=Endurance;Odolnost | status=rozhodnuto | src=doc

### M02.S7 Činnosti

Modul nevlastní žádnou činnost; anatomie rozhoduje o druhovém provedení činností na 4. úrovni (akce), proto je účastníkem těchto činností. Plné záznamy ACT píše CROSS.

- ACTREF.Fight | role=participant
- ACTREF.Hunt | role=participant
- ACTREF.Eat | role=participant
- ACTREF.Groom | role=participant
- ACTREF.Drink | role=participant
- ACTREF.Escape | role=participant

### M02.S8 Interakce s ostatními moduly

| Kdo | Co čte z M02 | Přes jaké OP | Zápis do M02 |
| --- | --- | --- | --- |
| potreby (M03) | vytrvalost a bonus Obratnosti pro šířku stupně únavy, naléhavost a sprint | M02.OP.GetEndurance, M02.OP.GetBonus | žádný |
| vnimani (M04) | velikost těla jako základ viditelnosti | M02.OP.GetSizeClass | žádný |
| pohyb (M05) | rozměry a hmotnost, bonus Síly a Obratnosti pro násobič pohyblivosti k | M02.OP.GetDimensions, M02.OP.GetBonus | žádný |
| boj (M11) | atributy pro útok, obranu a iniciativu | M02.OP.GetBaseline, M02.OP.GetBonus | žádný |
| uroven_vitalita (M12) | Odolnost pro životy | M02.OP.GetBaseline | žádný |
| inventar (M17) | Síla pro nosnost | M02.OP.GetBaseline | žádný |

Základní hodnoty atributů ukládá a mění jen modul `atributy`; jiné moduly je čtou přes rozhraní nebo přes fasádu. Postihy z únavy se v M02 neukládají, skládá je fasáda.

### M02.S9 Scénáře

- SCNREF.SCN.WD.01 | role=start, vlk a jelen maji rozmery a atributy druhu, vlk Sila 12 a Obratnost 15, lan Sila 14 a Obratnost 15
- SCNREF.SCN.WD.09 | role=boj, M11 cte atributy pres M02.OP.GetBonus

Vlastní test: vstup je vlk s herní výškou 0,8 m, délkou 1,1 m, hmotností 30 kg a atributy Síla 12, Obratnost 15, Odolnost 10, Inteligence 1. Očekávaný výsledek: `SizeClass` je A (maximum 1,1), bonusy jsou 0, plus 2, 0 a minus 5, dotaz na Charisma hodí výjimku (zvíře ji nemá), `GetEndurance` je 18 (Endurance druhu). Laň s výškou přesně 1,5 m a délkou 1,4 m má třídu A (mez patří nižší třídě).

### M02.S10 Otevřené body

- OPENREF.OPEN.10 | note=anatomie pro uroven 4, sest otazek z anatomie_pro_cinnosti.md cast 6 Sporne body pro Jana; plny zaznam v CROSS
- OPENREF.OPEN.54 | note=bonus pro stupne 33 az 40; plny zaznam v CROSS
- OPENREF.OPEN.55 | note=pravidlo dopoctu SizeClass; plny zaznam v CROSS
- OPENREF.OPEN.56 | note=povinnost modulu anatomie; plny zaznam v CROSS
- OPENREF.OPEN.03 | topic=vyznam slova Action, kod a docs M06 ho pouzivaji pro zvoleny zamer, koncept pro provedeni na 4. urovni, plny zaznam pise CROSS | refs=zadani sekce 5, priloha A C05 (viz TERM.Action)
- OPENREF.OPEN.K16 | topic=geneticka korekce anatomie a atributu (SizeDeviation, AttributeGenes), zatim prazdny slot, plny zaznam pise CROSS | refs=koncept sekce 8 otazka 16
- OPENREF.OPEN.K15 | topic=presety organismu, definice druhu a jejich hodnoty, plny zaznam pise CROSS | refs=koncept sekce 8 otazka 15
- DEVREF.DEV.01 | note=M02.S7 a M02.S1; plny zaznam v CROSS
- DEVREF.DEV.02 | note=M02.S5, PAR.M02.sizeclass_D; plny zaznam v CROSS
- DEVREF.DEV.03 | note=M02.S5, PAR.M02.skala_atributu; plny zaznam v CROSS

### M02.S11 Štítek v1

- V1.M02 | v1=v1 | items=KEY.anatomie.height_m, KEY.anatomie.length_m, KEY.anatomie.mass_kg, KEY.atributy.strength, KEY.atributy.dexterity, KEY.atributy.toughness, KEY.atributy.intelligence, KEY.atributy.charisma, KEY.atributy.appearance, M02.OP.GetDimensions, M02.OP.GetSizeClass, M02.OP.GetBaseline, M02.OP.GetBonus, M02.OP.GetEndurance, M02.OP.GetEffectiveAttributeBonus, PAR.M02.skala_atributu, PAR.M02.bonus_0_inteligence, PAR.M02.bonus_1, PAR.M02.bonus_10_12, PAR.M02.bonus_31_32, PAR.M02.sizeclass_A0, PAR.M02.sizeclass_A, PAR.M02.sizeclass_B, PAR.M02.sizeclass_C, RULE.M02.Bonus, RULE.M02.SizeClass, RULE.M02.EffectiveBonus, RULE.M02.Endurance

Štítky po položkách (návrh OPEN.67): každá položka modelu s vlastním štítkem v1.
- V1.M02.01 | item=KEY.anatomie.height_m | v1=v1
- V1.M02.02 | item=KEY.anatomie.length_m | v1=v1
- V1.M02.03 | item=KEY.anatomie.mass_kg | v1=v1
- V1.M02.04 | item=KEY.atributy.strength | v1=v1
- V1.M02.05 | item=KEY.atributy.dexterity | v1=v1
- V1.M02.06 | item=KEY.atributy.toughness | v1=v1
- V1.M02.07 | item=KEY.atributy.intelligence | v1=v1
- V1.M02.08 | item=KEY.atributy.charisma | v1=v1
- V1.M02.09 | item=KEY.atributy.appearance | v1=v1
- V1.M02.10 | item=M02.OP.GetDimensions | v1=v1
- V1.M02.11 | item=M02.OP.GetSizeClass | v1=v1
- V1.M02.12 | item=M02.OP.GetBaseline | v1=v1
- V1.M02.13 | item=M02.OP.GetBonus | v1=v1
- V1.M02.14 | item=M02.OP.GetEndurance | v1=v1
- V1.M02.15 | item=M02.OP.GetEffectiveAttributeBonus | v1=v1
