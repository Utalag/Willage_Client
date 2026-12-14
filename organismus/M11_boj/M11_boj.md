## M11 Boj | ids=boj | v1=partial

### M11.S1 Účel

Modul `boj` vlastní útok, obranu, iniciativu, zranitelnost a stav souboje jedince a vyhodnocuje jednotlivá kola boje. Boj je událost, která přeruší jakoukoli činnost nebo stav, i Rest a Escape, a modul ji vyhlašuje událostí. Modul nevlastní životy, zranění ani jejich závažnost, ty patří M12 `zdravi` a `uroven_vitalita`. Modul nevlastní rozhodnutí, kdy boj začít nebo kdy z něj utéct, to patří M06 `rozhodovani`. Modul nevlastní pohyb ani polohu, ty patří M05 `pohyb`. Kód modulu existuje v MiniMaxu (větev minimax-organismus-m11, commit ea02b90, složka `cs/Willage.Organism/Combat/`).

### M11.S2 Vlastněné stavové klíče

- KEY.boj.combat_weapon | owner=boj | type=string | unit=id zbrane nebo prirozene zbrane | v1=v1 | src=kod
- KEY.boj.combat_armor_quality | owner=boj | type=int | unit=body kvality zbroje 0 az 100 | v1=v1 | src=kod
- KEY.boj.combat_state | owner=boj | type=enum | unit=Idle, Engaged, Withdrawn | v1=v1 | src=kod
- KEY.boj.combat_round | owner=boj | type=int | unit=kolo boje od 1 | v1=v1 | src=new
- KEY.boj.combat_situational_modifier | owner=boj | type=int | unit=bonus nebo postih k hodum v kole | v1=pozdeji | src=new
- KEY.boj.combat_opponent_id | owner=boj | type=string | unit=id protivnika nebo prazdne | v1=v1 | src=new

Klíče `combat_weapon`, `combat_armor_quality` a `combat_state` jsou převzaty z kódu beze změny (`CombatModule.cs`, konstanty `WeaponKey`, `ArmorQualityKey`, `StateKey`). Klíč `combat_round` a `combat_opponent_id` kód nemá, modul je potřebuje, aby stav souboje šel uložit a obnovit a aby kolo boje mělo pořadí. Klíč `combat_situational_modifier` nese situační bonus nebo postih z rozhodnutí Jana v sekci 4 zadání, jeho hodnota je otevřená v OPEN.31.

### M11.S3 Závislosti

- DEP.boj.atributy | kind=req | via=read | uses=M02.OP.GetBaseline
- DEP.boj.anatomie | kind=opt | via=read | uses=M02.OP.GetDimensions
- DEP.boj.potreby | kind=opt | via=op | uses=M03.OP.AddFatigue
- DEP.boj.emoce_nalada | kind=opt | via=read | uses=M10.OP.GetEmotionState
- DEP.boj.zdravi | kind=opt | via=op | uses=M12.OP.ApplyDamage
- DEP.boj.magie | kind=event | via=event | uses=M16.EV.SpellCast
- DEP.boj.identita | kind=req | via=read | uses=M01.OP.GetSpecies

Povinná závislost na `atributy` je z kódu (`CombatModule.cs`, `RequiredDeps`). Volitelné závislosti na `anatomie`, `potreby` a `emoce_nalada` jsou z kódu (`CombatModule.cs`, `OptionalDeps`). Volitelná závislost na `zdravi` je z kódu (`CombatModule.cs`, `HealthModuleId`), modul M12 v kódu neexistuje a M11 ho v kódu nečte, viz DEV.71. Závislost na `identita` je povinná pro každou entitu podle Organismus.md a M11 ji potřebuje pro id protivníka. Událost `M11.EV.CombatStarted` přijímá `rozhodovani`, které na ni reaguje přerušením činnosti. M11 nevolá M06 ani žádný jiný modul přímo, jen vyhlašuje události a čte přes rozhraní, viz DEV.63.

### M11.S4 Operace a události

Operace z kódu (src=kod, `ICombat.cs` a `CombatModule.cs`):

- M11.OP.GetSnapshot | in=zadny | out=pet cisel souboje (utocne cislo, utocnost, obranne cislo, iniciativa, kvalita zbroje) | pre=zbran nastavena nebo prirozena zbran druhu | err=zadny | mutates=ne | v1=v1
- M11.OP.RollAttack | in=seed | out=hod utoku (utocne cislo az k6) | pre=snapshot aktualni | err=zadny | mutates=ne | v1=v1
- M11.OP.RollDefense | in=seed | out=hod obrany (obranne cislo az k6) | pre=snapshot aktualni | err=zadny | mutates=ne | v1=v1
- M11.OP.RollInitiative | in=seed | out=hod iniciativy (iniciativa az k6) | pre=snapshot aktualni | err=zadny | mutates=ne | v1=v1
- M11.OP.Attack | in=defender;attack_code;seed;requires_plus | out=AttackResolution (hody, obrana, potencialni zraneni, vysledne zraneni, zranitelnost, nasobic) | pre=oba bojovnici ve stavu Engaged | err=defender je null; neplatny kod utoku | mutates=ne | v1=v1
- M11.OP.Equip | in=weapon nebo null | out=zadny | pre=zbran existuje v datech | err=zadny | mutates=ano | v1=v1
- M11.OP.SetArmorQuality | in=armor_quality | out=zadny | pre=armor_quality je 0 nebo vice | err=armor_quality je zaporna | mutates=ano | v1=v1
- M11.OP.EnterCombat | in=zadny | out=zadny | pre=stav Idle nebo Withdrawn | err=zadny | mutates=ano | v1=v1
- M11.OP.Withdraw | in=zadny | out=zadny | pre=stav Engaged | err=zadny | mutates=ano | v1=v1

Nové operace (src=koncept nebo src=new), které kód nemá:

- M11.OP.StartCombat | in=attacker;defender;source;situational_modifier | out=stav Engaged u obou bojovniku | pre=oba jedinci existuji a nejsou mrtvi | err=utocnik nebo obrance neexistuje | mutates=ano | v1=v1
- M11.OP.ResolveRound | in=seed | out=vysledek kola (poradi z iniciativy, utoky obou stran, celkove zraneni) | pre=oba bojovnici ve stavu Engaged | err=souboj neni aktivni | mutates=ano | v1=v1
- M11.OP.EndCombat | in=outcome;winner;loser | out=stav Idle nebo Withdrawn u obou bojovniku | pre=souboj aktivni | err=souboj neni aktivni | mutates=ano | v1=v1
- M11.OP.ReportCombatFatigue | in=body_unavy | out=zadny | pre=potreby jsou v sade modulu | err=zadny | mutates=ne | v1=pozdeji
- M11.OP.GetVulnerability | in=attack_code | out=zranitelny ano nebo ne; nasobic | pre=profil zranitelnosti druhu existuje | err=neplatny kod utoku | mutates=ne | v1=v1

Operace `Attack` životy neodečítá, to je pravidlo z kódu (`ICombat.cs`, `Attack`) a zůstává. Odečet životů a záznam zranění dělá M12 přes `M12.OP.ApplyDamage` po události `M11.EV.CombatHit`. Operace `ReportCombatFatigue` volá `M03.OP.AddFatigue`, viz DEV.70 a C24.

Události:

- M11.EV.CombatStarted | producer=boj | consumers=rozhodovani,cinnosti | payload=attacker;defender;source;situational_modifier | interrupts=any | v1=v1
- M11.EV.CombatHit | producer=boj | consumers=zdravi | payload=attacker;defender;damage;attack_code;body_part | interrupts=none | v1=v1
- M11.EV.CombatEnded | producer=boj | consumers=rozhodovani,cinnosti,zdravi | payload=winner;loser;outcome;damage_total | interrupts=none | v1=v1

Událost `CombatStarted` je nová, kód ji nemá. Pole `source` říká, odkud boj přišel (výpad z lovu, napadení, obrana, událost světa). Pole `situational_modifier` nese situační bonus nebo postih, například překvapení spící nebo zaneprázdněné oběti. Přerušení `any` znamená, že boj přeruší jakoukoli činnost nebo stav, i Rest a Escape, podle rozhodnutí Jana v sekci 4 zadání. Obnova přerušené činnosti po boji je OPEN.07.

### M11.S5 Parametry

- PAR.M11.combat_round_seconds | unit=herni s | default=1 az 2 | range=1 az 2 | status=rozhodnuto | src=docs M11 t1293u | code=none
- PAR.M11.initiative_base | unit=body bonusu | default=bonus obratnosti po unave | range=otevreno | status=pracovni | src=kod | code=Combat/CombatRules.cs CreateSnapshot
- PAR.M11.attack_dice_stream | unit=proud hodu | default=1 | range=1 az 3 | status=pracovni | src=kod | code=Combat/CombatModule.cs AttackStream
- PAR.M11.defense_dice_stream | unit=proud hodu | default=2 | range=1 az 3 | status=pracovni | src=kod | code=Combat/CombatModule.cs DefenseStream
- PAR.M11.initiative_dice_stream | unit=proud hodu | default=3 | range=1 az 3 | status=pracovni | src=kod | code=Combat/CombatModule.cs InitiativeStream
- PAR.M11.combat_inclination_range | unit=body 0 az 100 | default=0 | range=0 az 100 | status=pracovni | src=kod | code=Combat/SpeciesCombat.cs CombatInclination
- PAR.M11.surprise_bonus_sleeping | unit=body k hodu | default=0 | range=0 az 6 | status=navrh | src=new | code=none
- PAR.M11.surprise_bonus_busy | unit=body k hodu | default=0 | range=0 az 6 | status=navrh | src=new | code=none
- PAR.M11.armor_quality_default | unit=body | default=0 | range=0 az 100 | status=pracovni | src=kod | code=Combat/SpeciesCombat.cs DefaultArmorQuality
- PAR.M11.genetic_attack_bonus | unit=body | default=0 | range=neomezeno | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Combat/GeneticCombat.cs AttackBonus
- PAR.M11.genetic_defense_bonus | unit=body | default=0 | range=neomezeno | status=pracovni | src=kod | code=minimax-ea02b90/cs/Willage.Organism/Combat/GeneticCombat.cs DefenseBonus

Hodnoty proudů hodu 1, 2 a 3 jsou pracovní volba kódu, aby z téhož semene šly hodit různé hody. Rozsah bojovnosti 0 až 100 je pracovní volba kódu, docs M11 ji jako číslo neuvádějí. Parametry překvapení mají výchozí hodnotu 0 a jejich skutečná hodnota je otevřená v OPEN.31, nic se nevymýšlí.
- PAR.M11.vulnerability_plus_codes | unit=seznam kódů | default=C, D, H, P | range=uzavřený seznam | status=pracovni | src=MiniMax M4 (docs M11) | code=Combat/VulnerabilityEntry.cs AllowsPlus
- PAR.M11.vulnerability_default_multiplier | unit=násobek | default=1 | range=kladné číslo | status=pracovni | src=MiniMax M4 (docs M11, chybějící násobič znamená 1) | code=Combat/VulnerabilityEntry.cs EffectiveMultiplier

### M11.S6 Pravidla a vzorce

Výroky z kódu, každý se zdrojem a porovnáním s konceptem:

- RULE.M11.AttackNumber | formula=WeaponAttackNumber az B(ceil((Sila az Obratnost) / 2)) minus vetsi z postihu sily a obratnosti z unavy az AttackBonus z genetiky | inputs=zbran; stupne sily a obratnosti; postihy z unavy; genetika | status=pracovni | src=kod
- RULE.M11.Offense | formula=WeaponOffense az B(Sila) minus postih sily z unavy az AttackBonus z genetiky | inputs=zbran; bonus sily; postih sily z unavy; genetika | status=pracovni | src=kod
- RULE.M11.DefenseNumber | formula=B(Obratnost) minus postih obratnosti z unavy az WeaponDefenseNumber az DefenseBonus z genetiky | inputs=bonus obratnosti; postih obratnosti z unavy; zbran; genetika | status=pracovni | src=kod
- RULE.M11.InitiativeBase | formula=bonus obratnosti minus postih obratnosti z unavy | inputs=bonus obratnosti; postih obratnosti z unavy | status=pracovni | src=kod
- RULE.M11.AttackRoll | formula=AttackNumber az k6 | inputs=AttackNumber; seed; proud 1 | status=rozhodnuto | src=kod
- RULE.M11.DefenseRoll | formula=DefenseNumber az k6 | inputs=DefenseNumber; seed; proud 2 | status=rozhodnuto | src=kod
- RULE.M11.InitiativeRoll | formula=Initiative az k6 | inputs=Initiative; seed; proud 3 | status=rozhodnuto | src=kod
- RULE.M11.PotentialDamage | formula=AttackRoll minus DefenseRoll az Offense minus 2 krat ArmorQuality | inputs=hody utoku a obrany; utocnost; kvalita zbroje | status=rozhodnuto | src=kod
- RULE.M11.VulnerabilityApply | formula=ceil(zakladni poskozeni krat nasobic), pokud profil obsahuje kod a varianta Plus sedi, jinak 0 | inputs=zakladni poskozeni; kod utoku; requires_plus; profil zranitelnosti | status=pracovni | src=kod
- RULE.M11.CompareInitiative | formula=vyssi InitiativeRoll zacina; pri shode vyssi Obratnost, pak vyssi Sila, pak 0 | inputs=hody iniciativy; stupne obratnosti a sily | status=rozhodnuto | src=kod
- RULE.M11.DiceD6 | formula=deterministicky hod 1 az 6 ze semene a cisla proudu | inputs=seed; stream | status=rozhodnuto | src=kod

Porovnání s konceptem: vzorce `AttackNumber`, `Offense`, `DefenseNumber`, hody k6, potenciální zranění, zranitelnost a porovnání iniciativy odpovídají docs M11 (match). Základ iniciativy je v docs M11 otevřená otázka, kód ho pracovně položil roven bonusu obratnosti po únavě (conflict, viz DEV.62). Odečet většího z postihů únavy u útočného čísla docs M11 neřeší, kód ho pracovně zavedl (conflict, viz DEV.69). Párování varianty Plus (položka s příznakem Plus jen proti útoku s požadavkem Plus a naopak) docs M11 neupřesňují, kód ho pracovně zavedl (conflict, viz DEV.66). Kód nemá událost boje, situační bonusy ani přerušení činností (conflict, viz DEV.63).

Upravená verze (src=koncept nebo src=new), která platí pro specifikaci:

- RULE.M11.CombatAsEvent | formula=zdroj boje (vypad z lovu, napadeni, obrana, udalost sveta) vyvola M11.EV.CombatStarted; M06 prerusi bezici cinnost nebo stav a preda rizeni M11; po M11.EV.CombatEnded se M06 rozhodne znovu | inputs=zdroj boje; bezici cinnost; stav entity | status=rozhodnuto | src=koncept
- RULE.M11.SituationalBonus | formula=hod utoku nebo obrany az situational_modifier; modifier zavisi na situaci (spici obet, zaneprazdnena obet, prekvapeni, vyhoda prostredi) a jeho hodnota je otevrena v OPEN.31 | inputs=situace obeti; situace utocnika; prostredi | status=navrh | src=koncept
- RULE.M11.RoundSequence | formula=kolo: 1. porovnani iniciativy, 2. utok prvniho, 3. utok druheho, 4. vyhodnoceni vysledku kola (vitezsvi, utek, pokracovani); kola bezi v samostatnem kroku simulace, 1 az 2 herni s na kolo | inputs=stavy obou bojovniku; seed | status=rozhodnuto | src=koncept
- RULE.M11.CombatEnd | formula=souboj konci, kdyz: vitezstvi (protivnik mrtev nebo ustoupil), utek (Withdraw nebo prohrany boj), nebo vzdani; vysledek nese M11.EV.CombatEnded; samotne zraneni souboj neukoncuje ani utek nespousti | inputs=vysledky kol; stav zdravi z M12; rozhodnuti M06 | status=rozhodnuto | src=koncept
- RULE.M11.FightOrFleeAfterCombat | formula=po skonceni boje plati nejdriv prezit nebo vyhrat (dobojovat nebo utect), pak lecit; leceni patri do M12 a do potreby Pece o telo v M03, ne do boje | inputs=vysledek boje; zavaznost zraneni z M12 | status=rozhodnuto | src=koncept
- RULE.M11.VulnerabilityCatalog | formula=kody A az P podle katalogu docs M11; chybi-li kod u entity, utok neublizi; nasobic pod 1 je castecna odolnost, nad 1 zvysena nachylnost, chybi-li cislo, je nasobic 1 | inputs=kod utoku; profil zranitelnosti druhu | status=rozhodnuto | src=kod
- RULE.M11.AnimalVulnerabilityPreset | formula=preset zvire: bez kodu A, zranitelne kodem B, G a H | inputs=druh zvirete | status=pracovni | src=kod
- RULE.M11.HumanoidVulnerabilityPreset | formula=preset humanoid: kody A, B, C, D, E, G, H, I, J, K, L, M, N, O, P, bez kodu F | inputs=druh humanoida | status=pracovni | src=kod

Zjednodušené statistické vyhodnocení boje mimo dohled hráče je odsouhlasené v docs M11 (t1293u), jeho vzorec není v kódu ani v docs, proto tu nemá RULE a je otevřené v OPENREF.OPEN.31 jako součást situačních pravidel. Tahový režim s pauzou jako volba hráče se stejnými pravidly je odsouhlasený v docs M11, do v1 nepatří a má štítek později.
- RULE.M11.AttackHasNoSideEffects | formula=útok vrátí jen výsledek; modul sám životy neodečítá, nikoho nepřerušuje a nic nehlásí | inputs=útok | status=pracovni | src=kod, prevzato z MiniMax M4 | code=Combat/CombatModule.cs Attack | compare=conflict
- RULE.M11.DiceSeed | formula=semeno hodu se skládá z tiku a id jedince, aby byl boj opakovatelný | inputs=tik;id | status=navrh | src=kod, prevzato z MiniMax M4

### M11.S7 Činnosti

- ACTREF.Fight | role=owner

Boj je událost, ne činnost z užitku, podle konceptu a rozhodnutí Jana. Záznam ACT.Fight s potřebou, workflow, cenou a důsledky píše CROSS do X5. Workflow boje je detailní diagram činnosti s tabulkou přechodů podle slovníku ze sekce 4 zadání, jeho stavy a přechody píše CROSS do X8. M11 vlastní vyhodnocení kol boje uvnitř tohoto workflow, ne jeho řízení. Řízení (zahájení, přerušení, návrat do M06) patří M06 `rozhodovani` a `cinnosti`.

### M11.S8 Interakce s ostatními moduly

| Kdo | Komu | Jak | Co |
| --- | --- | --- | --- |
| boj | rozhodovani | událost M11.EV.CombatStarted | boj začal, přerušit činnost nebo stav |
| boj | rozhodovani | událost M11.EV.CombatEnded | boj skončil, rozhodnout znovu |
| boj | zdravi | událost M11.EV.CombatHit a operace M12.OP.ApplyDamage | zranění k odečtu životů a záznamu |
| boj | potreby | operace M03.OP.AddFatigue přes M11.OP.ReportCombatFatigue | únava z boje |
| rozhodovani | boj | operace M11.OP.StartCombat | zahájení boje ze záměru nebo z výpadu lovu |
| rozhodovani | boj | operace M11.OP.Withdraw | útěk z boje |
| atributy | boj | čtení přes M02.OP.GetBaseline | síla a obratnost pro čísla souboje |
| potreby | boj | čtení postihů z únavy | postihy síly a obratnosti do snapshotu |
| emoce_nalada | boj | čtení | strach a morálka, jen když je psychika v sadě |

Žádný přímý zápis do cizího stavu. M11 nevolá M06 ani nic jiného, viz DEV.63. Zranění z boje zvedne potřebu Péče o tělo v M03 až přes M12, který zranění vlastní a jeho závažnost určí, viz DEV.61.

### M11.S9 Scénáře

Scénář vlk loví jelena používá kroky SCN.WD.09 (výpad a událost boje), SCN.WD.13 (boj z Restu, spící oběť) a SCN.WD.14 (zranění z boje), plné záznamy píše CROSS do X9. Vlastní test modulu: vstup: vlk ve stavu Engaged proti jelenovi, snapshot vlka AttackNumber 5 a Offense 2, snapshot jelena DefenseNumber 3 a ArmorQuality 0, seed dá hod útoku 4 a hod obrany 2. Očekávaný výsledek: AttackRoll 9 je větší než DefenseRoll 5, potenciální zranění je 9 minus 5 plus 2 minus 0, tedy 6, a po zranitelnosti B s násobičem 1 je výsledné zranění 6, které M11 předá M12 a životy neodečte sám.

### M11.S10 Otevřené body

- OPENREF.OPEN.01
- OPENREF.OPEN.02
- OPENREF.OPEN.03
- OPENREF.OPEN.06
- OPENREF.OPEN.08
- OPENREF.OPEN.K09
- OPENREF.OPEN.07 | note=pravidla obnoveni cinnosti po boji; plny zaznam v CROSS
- OPENREF.OPEN.31 | note=hodnoty situacnich bonusu a postihu v boji (prekvapeni spici nebo zaneprazdnene obeti, vyhoda prostredi); plny zaznam v CROSS
- OPENREF.OPEN.32 | note=hranice uteku v boji (kdy bojovnik utece z moralky nebo ze zraneni); plny zaznam v CROSS

- DEVREF.DEV.61 | note=M11.S6 a M12.S4; plny zaznam v CROSS
- DEVREF.DEV.62 | note=M11.S5 a M11.S6; plny zaznam v CROSS
- DEVREF.DEV.63 | note=M11.S4; plny zaznam v CROSS
- DEVREF.DEV.64 | note=M11.S6; plny zaznam v CROSS
- DEVREF.DEV.65 | note=M11.S2 a M11.S4; plny zaznam v CROSS
- DEVREF.DEV.66 | note=M11.S6; plny zaznam v CROSS
- DEVREF.DEV.67 | note=M11.S6; plny zaznam v CROSS
- DEVREF.DEV.68 | note=M11.S7; plny zaznam v CROSS
- DEVREF.DEV.69 | note=M11.S6; plny zaznam v CROSS
- DEVREF.DEV.70 | note=M11.S4 a M11.S8; plny zaznam v CROSS
- DEVREF.DEV.71 | note=M11.S3; plny zaznam v CROSS

### M11.S11 Štítek v1

- V1.M11 | v1=partial | items=GetSnapshot, RollAttack, RollDefense, RollInitiative, Attack, Equip, SetArmorQuality, EnterCombat, Withdraw, StartCombat, ResolveRound, EndCombat, CombatStarted, CombatHit, CombatEnded, kola boje 1 az 2 herni s, hody k6, zranitelnost A az P, vypad z lovu do Boje, vysledky korist zabita nebo korist utece ziva

Do v1 nepatří: situační bonusy s rozhodnutými hodnotami (OPEN.31, jen kontrakt a výchozí 0), zjednodušené statistické vyhodnocení mimo dohled hráče (jen kontrakt, bez vzorce), tahový režim s pauzou jako volba hráče, hranice útěku z morálky (OPEN.32), únava z boje přes ReportCombatFatigue (později, až s M03).

Štítky po položkách (návrh OPEN.67): každá položka modelu s vlastním štítkem v1.
- V1.M11.01 | item=KEY.boj.combat_weapon | v1=v1
- V1.M11.02 | item=KEY.boj.combat_armor_quality | v1=v1
- V1.M11.03 | item=KEY.boj.combat_state | v1=v1
- V1.M11.04 | item=KEY.boj.combat_round | v1=v1
- V1.M11.05 | item=KEY.boj.combat_situational_modifier | v1=pozdeji
- V1.M11.06 | item=KEY.boj.combat_opponent_id | v1=v1
- V1.M11.07 | item=M11.OP.GetSnapshot | v1=v1
- V1.M11.08 | item=M11.OP.RollAttack | v1=v1
- V1.M11.09 | item=M11.OP.RollDefense | v1=v1
- V1.M11.10 | item=M11.OP.RollInitiative | v1=v1
- V1.M11.11 | item=M11.OP.Attack | v1=v1
- V1.M11.12 | item=M11.OP.Equip | v1=v1
- V1.M11.13 | item=M11.OP.SetArmorQuality | v1=v1
- V1.M11.14 | item=M11.OP.EnterCombat | v1=v1
- V1.M11.15 | item=M11.OP.Withdraw | v1=v1
- V1.M11.16 | item=M11.OP.StartCombat | v1=v1
- V1.M11.17 | item=M11.OP.ResolveRound | v1=v1
- V1.M11.18 | item=M11.OP.EndCombat | v1=v1
- V1.M11.19 | item=M11.OP.ReportCombatFatigue | v1=pozdeji
- V1.M11.20 | item=M11.OP.GetVulnerability | v1=v1
- V1.M11.21 | item=M11.EV.CombatStarted | v1=v1
- V1.M11.22 | item=M11.EV.CombatHit | v1=v1
- V1.M11.23 | item=M11.EV.CombatEnded | v1=v1
