## M01 Identita | ids=identita | v1=v1

### M01.S1 Účel

Modul `identita` říká, kdo jedinec je: jeho jméno, pohlaví a věk, a ke kterému druhu patří včetně herních štítků, nebezpečnosti, délky života, vzácnosti a potravní hladiny. Je povinný pro každou entitu; sada modulů bez něj se nesestaví a definice druhu bez něj se nenačte. Modul nevlastní tělo, atributy, potřeby ani chování; pouze poskytuje identifikační údaje, které ostatní moduly čtou přes rozhraní. Genetika je zatím prázdný slot, identita se nekoriguje.

### M01.S2 Vlastněné stavové klíče

Klíče jsou snake_case a globálně jedinečné v celém modelu; sjednocení pravidla pojmenování dělá CROSS (X2). Modul nemá žádný periodický přepočet, hodnoty se nastavují při vytvoření jedince.

- KEY.identita.name | owner=identita | type=string | unit=text, muze byt prazdne | v1=v1 | src=kod
- KEY.identita.sex | owner=identita | type=enum | unit=Sex, Unknown az Asexual | v1=v1 | src=kod
- KEY.identita.age_days | owner=identita | type=float | unit=den, 0 a vice | v1=v1 | src=kod

Definice druhu (sdílený neměnný objekt `SpeciesIdentity`) není stavový klíč instance; její pole jsou: Name (text), OrganismTags (seznam štítků), Danger (enum), LifespanDays (dny), Rarity (enum), TrophicLevel (1 až 4). Klíč druhu `SpeciesId` patří definici entity (`OrganismDefinition`), ne tomuto modulu.

### M01.S3 Závislosti

žádné. Modul `identita` je základ, na kterém stojí ostatní moduly; sám na žádném modulu nezávisí, nemá povinné ani volitelné závislosti ani závislosti na událostech.

### M01.S4 Operace a události

- M01.OP.HasTag | in=tag | out=bool | pre=druh nacten | err=neznamy stitek vraci false, neni chyba | mutates=ne | v1=v1
- M01.OP.GetName | in=nic | out=jmeno jedince, muze byt prazdne | pre=nic | err=zadna | mutates=ne | v1=v1
- M01.OP.GetSex | in=nic | out=Sex jedince | pre=nic | err=zadna | mutates=ne | v1=v1
- M01.OP.GetAgeDays | in=nic | out=vek ve dnech, 0 a vice | pre=nic | err=zadna | mutates=ne | v1=v1
- M01.OP.GetEntityId | in=zadny | out=id entity | pre=nic | err=zadna | mutates=ne | v1=v1
- M01.OP.GetSpecies | in=nic | out=definice druhu, Name;OrganismTags;Danger;LifespanDays;Rarity;TrophicLevel | pre=druh nacten | err=zadna | mutates=ne | v1=v1

Události: žádné. Modul je statický, věk se zatím nepočítá (stárnutí je mimo první krok) a žádnou událost nevydává ani nepřijímá. Důvod: identita se během života jedince nemění kromě věku, a ten zatím neběží.

### M01.S5 Parametry

- PAR.M01.trophic_level | unit=stupen | default=1 | range=1 az 4 | status=rozhodnuto | src=M01 docs, odsouhlaseno 2026-12-06 | code=cs/Willage.Organism/Identity/SpeciesIdentity.cs, MinTrophicLevel a MaxTrophicLevel
- PAR.M01.rarity_values | unit=vyčet | default=Common | range=Common;Uncommon;Rare | status=rozhodnuto | src=M01 docs, odsouhlaseno 2026-12-06 | code=cs/Willage.Organism/Identity/DangerLevel.cs, SpeciesRarity
- PAR.M01.sex_values | unit=vyčet | default=Unknown | range=Unknown;Male;Female;Hermaphrodite;Asexual | status=rozhodnuto | src=M01 docs, odsouhlaseno 2026-12-06 | code=cs/Willage.Organism/Identity/Sex.cs, Sex
- PAR.M01.danger_values | unit=vyčet | default=Medium | range=VeryLow;Low;Medium;High | status=navrh | src=M01 docs, konecne hodnoty cekaji na potvrzeni | code=cs/Willage.Organism/Identity/DangerLevel.cs, DangerLevel
- PAR.M01.lifespan_days | unit=den | default=dle druhu | range=kladne, konecne | status=navrh | src=M01 docs, typicka delka zivota druhu | code=cs/Willage.Organism/Identity/SpeciesIdentity.cs, LifespanDays

### M01.S6 Pravidla a vzorce

- RULE.M01.HasTag | formula=HasTag(tag) je pravda prave kdyz tag je v OrganismTags druhu, porovnani presne a case sensitive | inputs=tag;OrganismTags | status=rozhodnuto | src=kod
- RULE.M01.SpeciesIdFormat | formula=SpeciesId je snake_case, napr. vlk_obecny, a po zverejneni se nemeni, zobrazovany nazev se menit smi | inputs=SpeciesId | status=rozhodnuto | src=doc
- RULE.M01.AgeDaysValid | formula=AgeDays je konecne cislo 0 a vice, vek nad delku zivota druhu se zatim nekontroluje | inputs=age_days;LifespanDays | status=navrh | src=kod
- RULE.M01.NoTaxonomy | formula=biologicka taxonomie (rise, kmen, trida, celed, rod) se neuklada, staci druh a OrganismTags | inputs=nic | status=rozhodnuto | src=doc

### M01.S7 Činnosti

žádné. Modul `identita` nevlastní ani neprovádí žádnou činnost; identita je pouze kontext, který činnosti čtou (druh, štítky, pohlaví, věk).

### M01.S8 Interakce s ostatními moduly

| Kdo | Co čte z M01 | Přes jaké OP | Zápis do M01 |
| --- | --- | --- | --- |
| anatomie (M02) | druh a štítky, věk a pohlaví pro pozdější růst a dimorfismus | M01.OP.GetSpecies, M01.OP.GetAgeDays, M01.OP.GetSex | žádný |
| atributy (M02) | štítky druhu pro sadu atributů | M01.OP.HasTag | žádný |
| potreby (M03) | druh a štítky pro profil sazeb | M01.OP.GetSpecies, M01.OP.HasTag | žádný |
| vnimani (M04) | druh, štítky, pohlaví pro pravidla seznamů | M01.OP.HasTag, M01.OP.GetSpecies, M01.OP.GetSex | žádný |
| pohyb (M05) | druh pro definici pohybu | M01.OP.GetSpecies | žádný |
| svet | SpeciesId jedince pro odkaz na definici druhu | M01.OP.GetSpecies | žádný |

Žádný modul do stavu M01 nezapisuje; jméno, pohlaví a věk nastavuje jen vytvoření jedince.

### M01.S9 Scénáře

- SCNREF.SCN.WD.01 | role=start, vlk a jelen maji identitu druhu, pohlavi a vek, bez nich se entita nesestavi
- SCNREF.SCN.WD.03 | role=rozhodnuti vlka cte druh a stitky koristi pres M01.OP.HasTag

Vlastní test: vstup je definice druhu `vlk_obecny` se štítky `dravec` a `hrozba`, potravní hladina 3, a jedinec se jménem prázdným, pohlavím Female a věkem 700 dní. Očekávaný výsledek: `HasTag(dravec)` je pravda, `HasTag(lovna_zver)` je nepravda, `GetSex` je Female, `GetAgeDays` je 700. Druh s potravní hladinou 5 se nenačte (chyba rozsahu 1 až 4) a druh s duplicitním štítkem se nenačte.

### M01.S10 Otevřené body

- OPENREF.OPEN.51 | note=startovni katalog stitku OrganismTagCatalog; plny zaznam v CROSS
- OPENREF.OPEN.52 | note=mapovani Resources Role na OrganismTags; plny zaznam v CROSS
- OPENREF.OPEN.53 | note=konecne hodnoty DangerLevel a LifeStage; plny zaznam v CROSS
- OPENREF.OPEN.K15 | topic=presety organismu, kde ziji a jak dedi z definice druhu, plny zaznam pise CROSS | refs=koncept sekce 8 otazka 15
- OPENREF.OPEN.K16 | topic=geneticka korekce, zatim odlozena, genetika M01 je prazdny slot, plny zaznam pise CROSS | refs=koncept sekce 8 otazka 16
- OPENREF.OPEN.04 | topic=umisteni specifikace v repu, plny zaznam pise CROSS | refs=zadani sekce 5

### M01.S11 Štítek v1

- V1.M01 | v1=v1 | items=KEY.identita.name, KEY.identita.sex, KEY.identita.age_days, M01.OP.HasTag, M01.OP.GetName, M01.OP.GetSex, M01.OP.GetAgeDays, M01.OP.GetSpecies, PAR.M01.trophic_level, PAR.M01.rarity_values, PAR.M01.sex_values, RULE.M01.HasTag, RULE.M01.SpeciesIdFormat, RULE.M01.NoTaxonomy

Štítky po položkách (návrh OPEN.67): každá položka modelu s vlastním štítkem v1.
- V1.M01.01 | item=KEY.identita.name | v1=v1
- V1.M01.02 | item=KEY.identita.sex | v1=v1
- V1.M01.03 | item=KEY.identita.age_days | v1=v1
- V1.M01.04 | item=M01.OP.HasTag | v1=v1
- V1.M01.05 | item=M01.OP.GetName | v1=v1
- V1.M01.06 | item=M01.OP.GetSex | v1=v1
- V1.M01.07 | item=M01.OP.GetAgeDays | v1=v1
- V1.M01.08 | item=M01.OP.GetEntityId | v1=v1
- V1.M01.09 | item=M01.OP.GetSpecies | v1=v1
