> **DOKONČENO.** Řez 5 je dokončený a sloučený do `main` commitem `f5a0167`, schváleno Janem 2026-12-14 12:16. Tento plán zůstává jako záznam rozhodnutí a auditu, není to pokyn k další práci. Označeno při úklidu repa 2026-12-14, viz `docs/UKLID_REPA.md`.

# Plán řezu 5 M06: krmení (WF.Feed), mrtvola a konec dočasné pauzy po úlovku

**Opravná revize před 5A (14. 12. 2026, na pokyn Jana po zhodnocení plánu):** rozhodnutí R5-01 až R5-53 se nemění, jen se konzistentně promítají do kontraktů, fází a testů. Souhrn oprav je v sekci 23, podrobnosti na místech uvedených tam. **SCHVÁLENO Janem 2026-12-14 10:21** (rozhodnutí a schválení R5-49 A, R5-50 A včetně upřesnění S-03, R5-51 A, R5-52 a A, b A, c A, d A; R5-53 odloženo do zdravotního řezu; souhrn v 22.12). Pořadí prací: **5K, 5A, průběžný audit, 5B, 5C, závěrečný audit; merge jen s Janovým souhlasem** (plán samotný Jan 10:21 výslovně povolil mergnout do `main`). [HISTORIE:] Stav: **revidovaný návrh k schválení Janem** (revize 14. 12. 2026 po rozhodnutích Jana, sekce 0 a 18; druhá revize po kontrole 8ea2dcb, sekce 17; **čtvrtá revize: nový model hladu (žaludek, trávení, zásobník energie), rozhodnutí Jana 14. 12. 2026, sekce 0.6 a 20**; modely žaludku z revizí 2 a 3 jsou nahrazené). Plán leží na větvi
`m06-rez-5` (z `main` `c2feb9d`) jako první commit podle
workflow řezů (plán, pak kód, pak skeptický audit a opravy na téže větvi,
merge `--no-ff` jen se souhlasem Jana). Kód se nepíše, dokud Jan nepotvrdí otevřené návrhy v sekci 15 (otevřené R5-22 a nové R5-31 až R5-43; R5-20 a R5-27 až R5-30 jsou nahrazené novým modelem, sekce 15 a 20) nebo jejich doporučení; rozhodnuté body jsou v sekci 0. Nezávislá kontrola plánu je v sekci 16 (nálezy K-01 až K-14), kontrola revize `d8c0f10` v sekci 17 (nálezy N-01 až N-14).

Značení původu tvrzení (stejné jako v plánech řezů 3 a 4):

- **ROZHODNUTO**: rozhodnutí Jana se zdrojem, plán ho znovu neotevírá.
- **OVĚŘENO**: přečteno v repu nebo spuštěno na `main` `c2feb9d` 14. 12. 2026.
- **PRACOVNÍ**: pracovní hodnota ke kalibraci, není rozhodnutí.
- **NÁVRH**: návrh k rozhodnutí Jana, číslovaný R5-01 až R5-43 (sekce 15),
  s variantami, doporučením a zdůvodněním.
- **ODHAD**: číslo spočtené nebo odhadnuté při psaní plánu, ne změřené.
- **ODCHYLKA**: vědomý rozdíl proti specifikaci, zapisuje se jako DEV záznam
  v X12 `KONCEPT_ORGANISMU.md` v rámci řezu, ne tiše.

## 0. Revize plánu po rozhodnutích Jana z 14. 12. 2026

Zdroj všech položek níže: „Jan 14. 12. 2026“. Sekce 16 (kontrola plánu) popisuje stav před těmito rozhodnutími; číslování R5-01 až R5-15 se nemění, nové návrhy jsou R5-16 až R5-22.

### 0.1 Rozhodnuto (ROZHODNUTO, Jan 14. 12. 2026)

| Bod | Rozhodnutí | Kde v plánu |
|---|---|---|
| R5-15 C | Feed se **nedrží** proti dalším rozhodnutím (R5-10 A), ale jeho skóre se upraví tak, aby krmení u mrtvoly vydrželo do hladu 0 a skončilo `Sated`; útěk, vynucený odpočinek a silnější potřeba krmení přerušují | 5.6 (návrh úpravy a experiment) |
| R5-04 | Jak krmení snižuje hlad | A podle snědené hmoty a energie (kg za hodinu); **B body hladu za herní hodinu jako Eat a hmotu dopočítat** | **ROZHODNUTO Janem 14. 12. 2026: B.** Plán: `FeedEffectPointsPerGameHour`, hmota = body / `HungerPointsPerKg(E)` odvozené z RULE.M03.EatConversion (sekce 5.7); K-14 uzavřeno |
| R5-09 B | **Zásobník trávení se zavádí už v řezu 5** | 5.7, R5-16 až R5-21 |
| R5-08 A, R5-10 A | konec krmení při hladu 0; Feed se nedrží; ostatní R5-01 až R5-14 podle doporučení | 15 |
| Pach mrtvoly | Mrtvola má pachovou stopu, jejíž výstupní rádius **roste se stářím** mrtvoly (záměr); **v řezu 5 jen jako data** (svět, PAR, testy), použití pro hledání se odkládá | 5.8, R5-22, 8 |
| Hledání zdrojů | Zdroje se mají hledat touláním a smysly, M08 si pamatuje jen nalezená místa bez záruky, že tam zdroj příště bude. Dnešní `TryGetNearestResource` je vševědoucí zkratka; hledání a paměť se zavedou **až po řezu 6**, do té doby zkratka platí i pro mrtvolu v řezu 5 | 8, 11 |
| Výměna informací | Záměr: organismy ve skupině budou mít výsledek cílené výměny informací (kde je potrava, voda, co je nebezpečné); jde o záměrnou činnost mezi organismy, ne o automatické sdílení | 8 (jen záznam záměru) |

### 0.2 Co se v plánu změnilo

- **Skóre Feed** (R5-15 C): nový člen `ActivityDefinition.ContinuationCostFactor`, Feed 0, ostatní činnosti 1 (beze změny chování). Sekce 5.6.
- **Účinek krmení** (R5-04 B): `FeedEffectPointsPerGameHour` místo `FeedIntakeKgPerGameHour`; ubraná hmota se odvodí z bodů hladu a energie mrtvoly (`HungerPointsPerKg`), nový parametr pro vazbu není. Sekce 5.1, 6.1, 7.
- **Zásobník trávení** (R5-09 B): nová sekce 5.7, fáze 5B, nový konec `StomachFull`, dopad na `IVyziva`, `DecisionModule`, klíče stavu a API.
- **Pach mrtvoly**: `WorldResourceInfo.SmellOutputRadiusM` jako data, 3 řádky PAR M14, testy stubu. Organismus ho v řezu 5 nečte. Sekce 5.8.
- Drobné nálezy K-xx z kontroly plánu jsou zapracovány už v předchozí verzi (sekce 16.4); v této revizi doplněno: K-04 (postup Feed), K-05, K-06, K-08, K-09, K-11 platí beze změny.
- Odloženo (sekce 8): hledání zdrojů touláním a smysly s pamětí míst po řezu 6, výměna informací ve skupině jako záměr.

### 0.3 Experiment mimo repo (OVĚŘENO spuštěním 14. 12. 2026)

Prototyp v kopii `Willage.Organism` v `/tmp/exp5b` (mimo repo, plán ho nepřebírá jako kód): `StepFeed`, `IWorldCarcassAccess` ve stubu, zásobník ve `VyzivaModule`, `ContinuationCostFactor`, odstranění pauzy po úlovku. Reálná smyčka: každý tik `DecisionModule.Update` (kadenci řídí modul), `ActivitiesModule.StepActivity`, `PotrebyModule.Update`; konfigurace rozhodování Feed, Escape, Drink, Rest, Idle; mrtvola 60 kg, 502 kJ / 100 g, 30 bodů hladu za herní hodinu, voda ve světě 20 m.

| Případ | Výsledek |
|---|---|
| Skóre jako dnes (faktor 1), hlad 50, 40, 30 | Feed skončí přerušením (Idle) při hladu asi 25: tik 560, 350, 150; `Sated` nikdy. **Potvrzuje K-01.** |
| Faktor 0, hlad 40 a 30 | Feed vydrží do hladu 0, důvod `Sated`, tik 837 a 629 |
| Faktor 0, hlad 20 | Feed nezačne (Idle): práh startu zůstává (nový kandidát nemá slevu) |
| Faktor 0, hlad 100 a 50 | krmení se zastaví plným zásobníkem (27 600 kJ, tik asi 920), hlad zůstane nenulový (z 100 na asi 43), ne `Sated` |
| Žízeň 85 při startu | Drink vyhraje, Feed až po napití (tik 1940); při růstu žízně Feed v tiku 2970 vystřídá Drink (přerušení běžícího Feed silnější potřebou) |
| Únava 100 při startu | Rest vyhraje (vynucený odpočinek); přerušení **běžícího** Feed L2 není měřeno, odhad podle sdílené vrstvy L2 s Eat |
| Útěk v tiku 300 | Escape (`SafeDistanceReached`), po konci hrozby Feed pokračuje (tik 340) |
| Mrtvola 3 kg | `CarcassDepleted` v tiku 469, hlad 83,8 |
| Zásobník s prahem návratu 5 % kapacity | Feed a Idle se střídají po asi 80 tiků (blikání), proto hystereze v R5-18 |
| Stávající testy s prototypem | 1 526 OK, 5 chyb: 3 očekávané po odstranění pauzy (`HuntCatchTemporaryPause`, SCN.08 dvakrát), 2 v integračním testu 4B „NotifyEvent(Detected) držený lov“ (zpoždění 0 a 30), **příčina neověřena**, ověřit v 5A. Testy Eat a Drink beze změny |

Přepočet (z kódu): 100 bodů hladu = 13 kg masa = asi 65 200 kJ; plný zásobník 27 600 kJ = asi 42 bodů hladu.

### 0.4 Druhá revize po rozhodnutích Jana a po kontrole 8ea2dcb (14. 12. 2026)

Jan rozhodl o modelu žaludku (stupnice hladu 0 až 100 jednotná, žaludek 0 až 50, 1 bod žaludku = 2 body hladu, kapacita z dat druhu, energie potravy určuje kg na bod), o konci krmení (hlad 0, plný žaludek, vyčerpaná mrtvola; R5-24 A), o Eat přes žaludek (R5-19 B), o obecné brzdě lovu a krmení plným žaludkem (R5-25 A) a o pracovních kapacitách; DQ-1 se neposílá (sekce 3.1 body 15 až 20). Plán je přepsán v sekcích 5.4, 5.5, 5.7, 6.1, 6.3, 7.1, 9.2, 10.1, 10.3, 10.5, 11, 12 a 15; nová sekce 18 obsahuje srovnání modelu, experiment, dispozice nálezů N-01 až N-14 a nové otázky **R5-27 až R5-30** (rychlost trávení, faktor Eat, práh hystereze, `EatConversion`). Nové otázky nejsou schváleny, čekají na Jana.

### 0.5 Třetí revize: kontrola 32e4b01 a vyvážení energie (14. 12. 2026)

Kontrola 32e4b01 (sekce 17.6, nálezy M-01 až M-11) je zapracována v sekci 19. Jan požaduje, aby se energie srovnala (R5-30); sekce 15.2 obsahuje varianty A až E s tabulkami pro vlka, jelena, zajíce, člověka a skřeta a s dopadem na řez 3, M03 a převody; doporučení A čeká na rozhodnutí Jana. R5-20, R5-22, R5-27, R5-28 a R5-29 zůstávají otevřené beze změny.

### 0.6 Čtvrtá revize: nový model hladu (Jan 14. 12. 2026, druhé rozhodnutí)

Jan schválil nový model hladu: **žaludek** drží potravu v kg a kJ do kapacity druhu, **trávení** přesouvá kJ ze žaludku do **zásobníku energie těla**, zásobník ubývá denní potřebou druhu a **hlad 0 až 100 je signál z obou** (0 až 50 prázdnota žaludku, 50 až 100 úbytek zásobníku); smrt vyhladověním se nezavádí, vznikne jen příznak hladovění bez postihu. Rozhodnutí jsou v 3.1 body 21 až 27, podrobný rozbor, data druhů, vzorce, prototyp a dopad v **sekci 20**.

**Co model ruší:** převod 1 bod žaludku = 2 body hladu a plný žaludek = 100 bodů hladu (3.1 bod 15), invariant `hlad + 2 · žaludek = konst.`, doporučení a varianty A až E v R5-30 (15.2), identitu `C = E · T100 / 24` jako cíl vyvažování, trávení `g / 48` bodu žaludku za hodinu (R5-27) a klíče stavu R5-20 (jen žaludek). Texty 15.1, 15.2 a 18.2 zůstávají jako historie s označením NAHRAZENO.

**Co se v plánu přepsalo:** 3.1 a 3.2, 5.4, 5.5, 5.7, 6.1, 7.1 a 7.2, 8 (poznámka o postizích hladovění), 9.2 a 9.3, 10.1 až 10.3 a 10.5, 11 (DEV 6, 6a, 14 až 16), 12, 13, 15 (nové otázky **R5-31 až R5-43**, starší řádky označené) a nová sekce 20. Fáze: **5A** krmení a mrtvola beze změny převodu (EatConversion), **5B** žaludek, trávení a zásobník energie v modulu `vyziva` včetně Eat, **5C** scénáře a dokumentace.

**[HISTORIE, aditivní vzorec; aktuální stav 0.7 a 21] Co bylo OVĚŘENO (prototyp mimo repo, 20.3):** energie se zachovává (chyba účtu do 2e-10 kJ za 30 dní náhodného krmení u všech pěti druhů), časy hladu 50 a 100 sedí s analytickým výpočtem, krmení z hladu 100 skončí plným žaludkem při hladu asi 50 (ne hladem 0), z hladu 50 hladem 0, plný žaludek blokuje lov, bez hystereze se blikání vrací. Celá sada testů na kopii s upravenými daty: **1 chyba z 1 531** (kopie s explicitním `VyzivaModule`), **4 chyby** (model připojen ke všem referenčním potřebám). **ODHAD:** pracovní hodnoty druhů (20.2). **NEMĚŘENO:** chování v plné simulaci lovu a kritické pásmo hladu (20.3).

**[HISTORIE, rozhodnuto 0.7] Neschváleno za Jana:** matematický tvar signálu (aditivní), pracovní hodnoty kapacit, doby vyprázdnění a zásobníku, vlastník stavu, osud `hunger_time_multiplier` a další; jsou v R5-31 až R5-43.

### 0.7 Pátá revize: rozhodnutí Jana 14. 12. 2026 (09:13) po kontrole 9f72050

Jan rozhodl otázky R5-31 až R5-43 a nálezy P-02 až P-05 (3.1 body 28 až 35, sekce 15, podrobně **sekce 21**):

- **Hlad násobením (R5-32):** `H = (1 − S / C) · (50 + 50 · (1 − B / Bmax))`. Plný žaludek dává hlad 0 vždy, i při prázdném zásobníku; prázdný žaludek dává 50 až 100 podle zásobníku. Hladovějící vlk plným žaludkem hlad zažene, jen se vrátí dřív. Hlad 0 je teď totéž co plný žaludek. **[Aktualizace 09:57: deficit je `max(0, 1 − B / Bref)`, rezerva nemá horní strop, 22.10.]**
- **[NAHRAZENO 0.8, data D2] Býložravci D1 (P-03, R5-33, R5-35):** laň `b` 0,94 a `T` 12 h, zajíc `b` 0,09 a `T` 1 h; validace `f ≥ 1,5`.
- **Kritické pásmo hladu vypnuté pro druhy s žaludkem (R5-39, P-05):** celý postih pásma Critical včetně poloviční regenerace únavy ve spánku se v řezu 5 pro druhy s `vyziva` nepoužije; řeší se v řezu zdraví spolu s postihy hladovění.
- **Eat jí do sytosti jako Feed (R5-37 A):** `ContinuationCostFactor` 0 i pro Eat.
- **Nové v řezu 5: křivky odezvy** pro rozhodování (lineární, mocninná, logistická) jako data, výchozí lineární reprodukuje dnešní chování (fáze **5K**, 21.4).
- Ostatní (R5-31, R5-33 až R5-36, R5-38, R5-40 až R5-43, R5-22) podle doporučení; R5-20, R5-27 a R5-29 jsou nahrazené.

**OVĚŘENO prototypem (21.2 až 21.5):** krmení vlka z hladu 100 končí `Sated` při hladu 0 a plném žaludku (9,42 kg); laň s faktorem Eat 0 dojí do hladu 0; blikání nevzniká ani bez prahu obnovy, ale jen s lineární křivkou (s koncavní křivkou 5K vzniká, 21.3); výchozí křivka dává celou sadu 1 531 / 0 chyb; model s křivkami 1 529 / 2 chyby (2 hodnotové testy výživy, plánovaná úprava). Nové otázky **R5-44 až R5-47**.

### 0.8 Šestá revize: reálná data býložravců a rychlost žraní (Jan 14. 12. 2026, 09:46 a 09:50)

Po kontrole b61e2c7 (21.10) a nových datech Willage-source (`organismus-hlad-zaludek-realne.md` `9: laň `T` 12 h je chybně, na trávě 17 až 25 h; zajíc `T` neznámá, max. příjem 0,75 až 1,7krát základ, tuková rezerva asi 3 dny; doplnění rezervy týdny až měsíce) Jan rozhodl (3.1 body 34 až 39, sekce 15, podrobně **sekce 22**):

- **Data býložravců REÁLNÁ (D2):** laň `b` 0,94, `T` 21 h (citlivost 17 a 25 h), rezerva 5 dní; zajíc `b` 0,089, rezerva 3 dny, `T` pracovně odvozená z příjmu 1,6krát základ (`T = 24 · b / 1,6` = 1,335 h, **nízká spolehlivost**). `EnergyStoreDays` je datum druhu. Doplnění rezervy trvá týdny, **to je záměr**. D1 a cíl „5 dní“ jsou **nahrazené**, tvrdá validace `f ≥ 1,5` odpadá.
- **R5-44 až R5-47 podle doporučení** (R5-47 A: `StomachResumeFraction` 0,25 zůstává).
- **R5-48 (09:50): kontrola příjem proti výdeji jen jako varování v datech a příznak hladovění; žádná tvrdá kontrola.**
- **Rychlost žraní je datum druhu** (návrh jednotky kJ/h, validace rychlost > `C / T`; R5-50); laň, vlk a člověk se oproti dnešním testům nemění (hodnoty jsou ekvivalenty dnešních bodů za hodinu).
- **Krátké starty zajíce s nelineární křivkou:** návrh odvozeného prahu obnovy z dat druhu (R5-49).
- **Násobicí hlad skrývá pokles rezervy:** poznámka (5.7) a příznak `IsReserveDeclining` s testem (R5-48).
- **Směr pro řez se zdravím (09:50):** zásoby v řádu dnů, při 0 smrt, předtím příznaky podvýživy; jen poznámka v sekci 8, checklistech a ROZHODNUTI.md.

**OVĚŘENO prototypem (22.3 až 22.6):** laň na pastvě je v rovnováze (příjem 1,00 výdeje při `T` 17 a 21 h, 0,89 při 25 h s tichým poklesem rezervy na 61 % za 20 dní); zajíc s potřebami laně (izolace od únavy zajíce) 0,99 výdeje, hlad průměr 21, 0 krátkých startů při lineární křivce; s mocninnou křivkou 0,25 odvozený práh obnovy změní 157 krátkých startů na 0; **referenční potřeby zajíce ho přitom drží 70 až 76 % času v Rest a zajíc hladoví (příjem 0,61 výdeje) bez ohledu na rychlost žraní**, nová otázka R5-51. Nové otázky **R5-49 až R5-51**.

**Doplnění 09:57 a 09:59 (ROZHODNUTO Janem):** `EnergyStoreDays` je optimální (startovací) rezerva, ne strop; 0 = smrt; nad prahem obezity postihy ve zdravotním řezu; **horní strop rezervy nebude**; deficit rezervy ve vzorci hladu je zdola omezený nulou, v řezu 5 žádné postihy obezity. Optimum je **rozsah** (dolní a horní mez ve dnech potřeby) a startovací hodnota, vše datum druhu. **Otevřeno (nerozhodnuto, jen návrhy):** R5-52 (reference deficitu, startovací hodnota, rozsah v řezu 5, hlad nad horní mezí) a R5-53 (návrh Jana 10:06 až 10:11: rezerva ve dnech vzorcem z velikosti a Odolnosti). Měření v 22.10, nezávislá kontrola v 22.11 (nálezy S-01 až S-08).

### 0.9 Schválení plánu a rozhodnutí Jana 14. 12. 2026, 10:21

**SCHVÁLENO Janem 2026-12-14 10:21.** Rozhodnuto (3.1 body 43 až 47, sekce 15, souhrn 22.12): R5-49 A; R5-50 A včetně upřesnění S-03 (rychlost žraní povinná v kJ/h jako datum druhu, validace rychlost > `C / T`); R5-51 A; R5-52 a A, b A, c A, d A; **R5-53 odloženo do zdravotního řezu** včetně nesouladu velikostních tříd (Jan uvádí zajíc A0, vlk A, laň nebo jelen B, pravidla DrD jelen C; repo počítá zajíc A, laň A, třída F chybí). S-04 a S-06 zapsány jako upřesnění návrhu v souladu s rozhodnutím (22.12). Pořadí fází: **5K, 5A, průběžný audit, 5B, 5C, závěrečný audit**; merge jen s Janovým souhlasem.

### 0.10 Opravná revize před 5A (14. 12. 2026)

Na pokyn Jana po zhodnocení schváleného plánu: blokující opravy před 5A
(faktor pokračování až po přeznačení kandidáta na `Current`, graf vlka
s WF.Feed v 5A, jednotky příjmu podle R5-50, promítnutí R5-52), blokující
opravy před 5B zapsané už teď (vazba `potreby` a `vyziva`, členy
`IVyziva`), důležité a drobné opravy. Rozhodnutí Jana se nemění.
Podrobný souhrn po sekcích je v sekci 23 na konci plánu.

## 1. Kontext a zdroje pravdy

### 1.1 Kde řez 5 stojí v dráze řezů

OVĚŘENO: řezy 1, 2A, 2B, 3A, 3B, 4 (4A a 4B) a mini řez `m06-drobnosti-4B`
jsou v `main`. Dráha z plánu řezu 3 (sekce 7) a řezu 4 (sekce 1.1):
**řez 4 lov, řez 5 krmení a mrtvola, řez 6 přerušení bojem**. Řez 4 končí
úlovkem (`ActivityOutcome.Caught`, `CompletionReason.Caught`), hlad se
úlovkem nemění a DOČASNÁ pauza lovu po úlovku nahrazuje sytost (DEV.128).
Řez 5 dodá to, co úlovek má následovat: mrtvolu jako zdroj, krmení z ní,
pokles hladu krmením, převzetí mrtvoly jiným vlkem a konec dočasné pauzy.

Předávací seznam řezu 4 pro řez 5 (plán řezu 4, sekce 4.6 a 7, O4-04, O4-05):

1. ukončení Hunt s `Caught`, id kořisti v cíli záměru a v logu, poloha lovce v místě úlovku;
2. mrtvola, její hmotnost a čerstvost (M14), odstranění kořisti ze světa:
   dnes je to **předpoklad hranice** ve scénáři SCN.08 (stub světa kořist po
   úlovku odebere, `ActivitiesTests.Slice4B.cs` ř. 318 až 323);
3. kandidát Feed a provádění WF.Feed;
4. doba trvání mrtvoly OPEN.19 a převzetí jiným vlkem;
5. **povinně** odstranění dočasné pauzy po úlovku (DEV.128) se všemi pěti
   body z plánu řezu 4, sekce 4.6 (kód, M06 S5 a S6, DEV, test).

### 1.2 Zdroje pravdy

V pořadí závaznosti:

1. Rozhodnutí Jana (sekce 3.1) a pravidla `AGENTS.md`.
2. Specifikace: `KONCEPT_ORGANISMU.md` (X5 ACT.Feed, X6 INT.37, INT.44 až 46,
   X8 WF.Feed a TR.Hunt.52, X9 SCN.WD.11, X11 OPEN.19 a OPEN.38, X12 DEV.26,
   DEV.78, DEV.101, DEV.110, DEV.128), `M06_rozhodovani_cinnosti.md` (S5, S6
   WF.Feed, ACTREF.Feed, RULE.M06.FeedingAfterCatch), `M14_korist.md`
   (S2 klíče, S4 operace a události, S6 pravidla), `M03_potreby_vyziva.md`
   (M03.OP.Eat, RULE.M03.EatConversion, PAR.M03.daily_energy_need).
3. `ZASADY_API.md` (povrch 117 typů, sekce 4 služby světa).
4. Plány řezů 3 a 4 včetně stavů po auditech a `PLAN_M06_DROBNOSTI_4B.md`.
5. Kód na `main` `c2feb9d` (sekce 2). Kód prototypu MiniMax se neprochází,
   přebírají se jen principy z docs; každé `code=` míří do `cs/Willage.Organism`
   (rozhodnutí Jana 14. 12. 2026, t213u).

### 1.3 Zásada obecného modelu

ROZHODNUTO (Jan opakovaně, naposledy 12. 12. 2026): organismus je obecný
model, konkrétní tvor je konfigurace. Krmení je činnost ACT.Feed s WF.Feed,
mrtvola je zdroj světa s daty (hmota, energie), ne typ „jelen“. Vlk a jelen
jsou jen referenční testovací data v `ReferenceCreatures`.

## 2. Ověřený stav repa (main `c2feb9d`)

### 2.1 Baseline ověřená spuštěním (14. 12. 2026)

| Kontrola | Výsledek |
|---|---|
| `dotnet run -c Release --project cs/Willage.Organism.Tests` | **OK 1531, chyb 0** |
| tik 1 000 entit s rozhodnutím a krokem lovu | 0,624 ms (sink vypnutý), 0,616 ms (zapnutý); limit 2,5 ms |
| tik 1 000 entit s krokem Restu | 0,423 ms a 0,463 ms |
| alokace ustáleného tiku | 0 B (testy prošly) |
| `python3 docs/Resources/Organismus/diagramy/kontrola_shody.py` | exit 0: 18 přechodů grafu rozhodování, graf jelen 17 a vlk 33 přechodů, tabulka přechodů 50 řádků proti X8, 41 řádků PAR proti kódu |
| `kontrola_shody.py --self-test` | exit 0, odhaleno všech 14 záměrných neshod |
| `dotnet build cs/Willage.Organism -c Release --no-incremental` | jediné varování CS8509 (`Attributes/AttributeBonusTable.cs`) |
| počet veřejných typů (příkaz ze `ZASADY_API.md` 1.10) | 118 řádků, z toho `DecisionModule` dvakrát (partial), tedy **117 typů** |

### 2.2 Co pro krmení už existuje (OVĚŘENO čtením kódu)

- `ActivityCatalog`: definice Feed (potřeba Hunger, spouštěč Need,
  WF.Feed, `TargetKind.Point`, **bez** `ResourceKind`, cena 0,3/0,1/0,3);
  `StartStepFor("WF.Feed")` vrací `ST.Feed.Start`; `ActivityIds.Feed = "ACT.Feed"`.
- `DecisionModule.Assembly.cs` ř. 50 až 55: Feed se **výslovně přeskakuje**
  („Feed patří řezu 5“). Komentář `DecisionConfiguration.Default` říká totéž.
- `DecisionConfiguration.Default` = Hunt, Eat, Drink, Rest, Idle (bez Feed);
  `ReferenceCreatures.WolfDecision` = Hunt, Drink, Rest, Idle (bez Eat i Feed,
  komentář ř. 142 „Feed patří řezu 5“). `DecisionAssemblyTests.cs:156` testuje,
  že `Default` Feed neobsahuje.
- `ActivitiesModule.CompleteHuntCaught` (ř. 882 až 896): `TODO(řez 5)` a
  `Decision.SetHuntPauseUntil(tick + HuntPauseTicks)` i po úlovku, pak
  `NotifyEvent(WorkflowCompleted, Caught)`, které hned přepočítá záměr
  (`DecisionModule.cs` ř. 768 až 774).
- Test pojmenovaný k selhání: `ActivitiesTests.Slice4A.cs` ř. 821 až 849
  `HuntCatchTemporaryPause` (aserce „DOCASNE do rezu 5: po ulovku plati pauza
  lovu v trace jako HuntPaused“); dále SCN.08 v `ActivitiesTests.Slice4B.cs`
  ř. 389 až 400 (po úlovku Hunt `HuntPaused`).
- Dokumentace DEV.128: poznámka u `PAR.M06.hunt_pause_s` v M06 S5 (ř. 123),
  DEV.128 v X12, plán řezu 4 sekce 4.6 a 10 bod 8.
- Provádění Eat (`StepEatDrink`): přesun režimem `TravelMode`, dorazení
  v `ArrivalToleranceM`, převalidování zdroje podle `ResourceId` nejbližšího zdroje
  druhu, účinek `SatisfyNeed` v bodech za herní hodinu, konec při potřebě ≤ 0 nebo
  uplynutí `PlannedTicks`, ztráta zdroje přes `NotifyEvent(TargetLost)`; únava
  krmení `ActivityKind.Walk` s `FeedingActivityLevel` 0,3. Spotřeba zdroje ve světě
  **neexistuje** (odklad z plánu řezu 3, sekce 7).
- M03: `IVyziva.Eat(tick, energyKJPer100g, massKg, waterFraction)` převádí hmotu
  na body hladu podle RULE.M03.EatConversion (`VyzivaModule`); modul `vyziva`
  závisí jen na `potreby` (povinně) a `anatomie` (volitelně).
  `GetUrgency(Hunger)` = hlad / 100, spouštěč Need platí při naléhavosti > 0.
- Svět: `IWorldQuery` je jen pro čtení (`TryGetEntity`, `TryGetNearestResource`),
  `ResourceKind` = Food, Water; `WorldResourceInfo(ResourceId, X, Z, Available)`.
  Jedinou implementací je testovací `WorldQueryStub` (`RemoveEntity`, `AddResource`, `RemoveResource`).
- `ActivitiesModule`: závislosti povinně `rozhodovani`, volitelně `pohyb`,
  `potreby`, `vnimani`; konstruktor `(IDecision, IWorldQuery?, ActivitiesConfiguration?)`;
  `OwnedValues` = 5 klíčů (`action_outcome`, `action_arrived`, `action_elapsed_ticks`, `chase_started_tick`, `stalk_started_tick`).
- Kapacita kandidátů: `MaxRegularCandidates` = `DecisionTrace.MaxCandidates - 1` (15 běžných
  plus rezerva Idle). `AddRegular` při plné kapacitě zahodí kandidáta, jehož blok
  začíná až za koncem (ř. 519 až 547): činnost dál v pořadí konfigurace se při
  plném bufferu **nedostane do výběru**.

### 2.3 Co pro krmení chybí (jádro řezu 5)

- Mrtvola neexistuje v kódu ani ve světě; modul M14 `korist` nemá kód
  (M14.S1 to říká výslovně), M12 `zdravi` a smrt také ne.
- Svět nemá zápisový kontrakt: nikdo neumí odebrat hmotu zdroje ani ohlásit
  usmrcení kořisti.
- Kandidát Feed se nesestavuje a WF.Feed se neprovádí (padl by do `Fail`).
- Tabulka `WorkflowTransitions` nemá řádky TR.Feed.01 až 03; graf vlka je nemá.
- `CompletionReason` nemá důvody konce krmení.

### 2.4 Ověřené rozpory a mezery specifikace (k zápisu, ne k tiché opravě)

1. **Vlastník mrtvoly.** M14.S1 a S2: stav mrtvoly (`carcass_state`, `remaining_mass`,
   ...) vlastní modul `korist` každého organismu a vzniká na `M12.EV.Death`
   (INT.37, RULE.M14.CarcassCreatedOnDeath). V kódu není M12 ani M14 a krmící
   tvor je jiný organismus než mrtvý. Řešení je R5-02 a R5-03.
2. **Svět jen odpovídá na dotazy** (`ZASADY_API.md` sekce 4) proti krmení, které musí
   hmotu mrtvoly ubírat (RULE.M14.MassConservation, převzetí jiným vlkem). R5-02.
3. **Přehled chování X8:** TR.Prehled.21 vede Hunt → **Eat** (v1=později, „vlk jí
   až po lovu“), ST.Prehled.Feed neexistuje, zatímco X5 a X8 mají ACT.Feed
   a WF.Feed jako v1. Řez 5 jde podle ACT.Feed a WF.Feed; rozpor se zapíše
   jako ODCHYLKA (sekce 11) s návrhem opravy přehledu, přehled se tiše nemění.
4. **M14.S7** jmenuje krmení jako „Eat (krmení)“; X5 má samostatné ACT.Feed. Totéž,
   zapsat jako poznámku v DEV.
5. **Zásobník trávení.** R-2026-12-05-10 (Jan, t1287u): „zásobník trávení až
   s mrtvolou / kořistí (do té doby jídlo snižuje hlad okamžitě)“; stav
   „platí (první verze bez zásobníku trávení potvrzena i v R-2026-12-06-08)“;
   M03 spec: „bez zásobníku trávení“, `PAR.M03.stomach_capacity` „zásobník je
   odložen“. Řez 5 přináší mrtvolu, proto je to otevřená otázka R5-09.
   Přesné citace (kontrola plánu): `ROZHODNUTI.md` ř. 190 „Zásobník trávení až s mrtvolou / kořistí (do té doby jídlo snižuje hlad okamžitě).“; ř. 195 „platí (první verze bez zásobníku trávení potvrzena i v R-2026-12-06-08)“; ř. 421 (R-2026-12-06-08) „bez zásobníku trávení“; `M03_potreby_vyziva.md` ř. 5 „příjem snižuje hlad a žízeň hned, bez zásobníku trávení“; ř. 94 `PAR.M03.stomach_capacity` „zasobnik traveni je odlozen“; `ZADANI_KOD_M03.md` ř. 226 „zásobník trávení se nezavádí“. Rozpor je skutečný: R-2026-12-05-10 váže zásobník na příchod mrtvoly, pozdější potvrzení řeší jen první verzi M03. **Rozhodnuto Janem 14. 12. 2026 (R5-09 B): zásobník se zavádí v řezu 5**, rozpor je tím vyřešen; zbývá nerozhodnuté (R5-16 až R5-21), plán sekce 5.7.
6. **INT.37 „M06 zruší záměr na mrtvou entitu“.** Jiný lovec téže kořisti dnes
   pozná zmizení kořisti ze světa jako ztrátu vnímání (R4-09) a vzdá se
   s pauzou 3 000 tiků. Řez 5 to nemění (O5-03).

## 3. Rozhodnutí vlastníka

### 3.1 Rozhodnuté Janem: plán respektuje, znovu neotevírá

1. **Po úlovku následuje krmení, hlad klesá krmením, ne úlovkem; krmení je
   přerušitelné; mrtvola přetrvává jako zdroj a může ji převzít jiný vlk**
   (RULE.M06.FeedingAfterCatch, RULE.M14.FeedingFollowsCatch a
   RULE.M14.CarcassPersists se status=rozhodnuto; DEV.26, DEV.78, DEV.101,
   DEV.110; plán řezu 4 sekce 3.1 bod 8).
2. **Dočasná pauza po úlovku se v řezu 5 odstraňuje** (Jan 13. 12. 2026, plán
   řezu 4 sekce 3.1 bod 15 a 4.6; DEV.128 „podmínka odstranění je zavedení
   krmení WF.Feed v řezu 5“). Pauza po **vzdání** honu (3 000 tiků) zůstává beze
   změny. Zda pauzu nahradit něčím jiným, je R5-11.
3. **Pauza po vzdání 3 000 tiků**, strop stíhání 1 800 tiků jako pracovní
   hodnota (Jan 14. 12. 2026, t213u), ostatní parametry lovu beze změny.
4. **Jednotka účinku jídla a pití: body za herní hodinu** (Jan 12. 12. 2026,
   plán řezu 3); relevantní pro R5-04 variantu B.
5. **Příjem potravy snižuje hlad okamžitě** (R-2026-12-05-10, R-2026-12-06-08); zásobník trávení se podle Jana 14. 12. 2026 (R5-09 B) zavádí už v řezu 5, vztah zásobníku a hladu je otevřený (R5-16, doporučení: hlad klesá hned, zásobník je strop příjmu).
6. **Dieta a podmínka dravce se nekontrolují** (odklad z řezu 2, Jan
   12. 12. 2026); přípustnost ACT.Feed „dieta dovoluje kořist“ tedy zůstává
   odložená, Feed smí mít každý, komu ho dá konfigurace.
7. **Lov v1 je sight-only osamělý vlk, více nezávislých osamělých vlků je
   dovoleno** (OPEN.01 A, 11. 12. 2026). Sociální sdílení kořisti je po v1.
8. **L1 útěk ruší odložený záměr** (OPEN.14 B, 12. 12. 2026), L2 záměr odkládá.
9. Pravidla řezů: anglické identifikátory, česká XML dokumentace, české jen
   datové id a klíče PAR; žádné mrtvé klíče `OwnedValues`; 0 B alokací
   v ustáleném tiku včetně logu; tik 1 000 entit pod 2,5 ms; determinismus
   hashem logu; Mermaid graf generovaný a shodný s kódem; každý konfigurační
   parametr má řádek PAR s `code=` do `cs/Willage.Organism` (mini řez 4B,
   DEV.139); fingerprinty a goldeny jen se souhlasem Jana; workflow řezu
   (Jan 12. 12. 2026): plán, kód, nezávislý audit, merge `--no-ff` se souhlasem.

10. **R5-15 C** (Jan 14. 12. 2026): Feed se nedrží (R5-10 A), jeho skóre se upraví, aby krmení vydrželo do hladu 0 a skončilo `Sated` (R5-08 A); L1, L2 a silnější potřeba krmení přerušují.
11. **R5-04 B** (Jan 14. 12. 2026): krmení ubírá body hladu za herní hodinu jako Eat; mrtvola přesto ubývá.
12. **R5-09 B** (Jan 14. 12. 2026): zásobník trávení se zavádí v řezu 5.
13. **Pach mrtvoly roste se stářím** (Jan 14. 12. 2026, záměr); v řezu 5 jen jako data světa.
14. **Hledání zdrojů touláním a smysly s pamětí míst (M08) až po řezu 6** (Jan 14. 12. 2026); do té doby zůstává vševědoucí zkratka `TryGetNearestResource`, i pro mrtvolu.

15. **[NAHRAZENO bodem 21, Jan 14. 12. 2026]** **Stupnice hladu je 0 až 100 a jednotná pro všechny druhy; žaludek má normalizovanou stupnici 0 až 50** (Jan 14. 12. 2026). Skutečnou velikost (kapacitu v kJ) určuje konfigurace druhu. 1 bod žaludku = 2 body hladu, plný žaludek = 100 bodů hladu. Hlad se k obsahu žaludku nepočítá 1:1 a může růst i s prázdným žaludkem. Energie potravy určuje, kolik kg odpovídá bodu žaludku (ne nový parametr druhu). Nahrazuje varianty R5-23 (sekce 18.2).
16. **Krmení končí při hladu 0 (hlad nejde do mínusu), plným žaludkem nebo vyčerpanou mrtvolou** (Jan 14. 12. 2026, R5-24 A); R5-08 a R5-15 C včetně faktoru pokračování pro Feed platí.
17. **Stejný žaludek platí pro všechno jídlo, tedy i pro Eat** (převod 1 : 2 je nahrazen bodem 21) (Jan 14. 12. 2026, R5-19 B).
18. **Plný žaludek vyřadí lov i krmení obecným příznakem v katalogu** (Jan 14. 12. 2026, R5-25 A), ne vlčí výjimkou.
19. **Kapacity druhů jsou pracovní hodnoty (přepočteno bodem 27); DQ-1 na Willage-source se zatím neposílá** (Jan 14. 12. 2026).
20. **Obecné pravidlo (Jan 14. 12. 2026): vlk je jen vzorek.** Všechno platí obecně pro všechny druhy a odvozuje se z dat druhu; čísla se ukazují na vlkovi a na jednom býložravci (jelen).

21. **Nový model hladu (Jan 14. 12. 2026, druhé rozhodnutí): žaludek drží potravu v kg a kJ do kapacity druhu; jídlo (Feed i Eat) plní jen žaludek.** Nahrazuje převod 1 bod žaludku = 2 body hladu a varianty R5-30 A až E (už neplatí).
22. **Trávení přesouvá kJ ze žaludku do zásobníku energie těla.** Rychlost trávení nebo průtoku je údaj druhu; u býložravců rozhoduje průtok bachorem, ne objem.
23. **Zásobník energie ubývá denní potřebou druhu (`DailyEnergyNeedKJ`).** Kapacita zásobníku je údaj druhu, pracovně 5 dní denní potřeby, dokud nebudou data.
24. **[Tvar upřesněn bodem 28] Hlad 0 až 100 je signál z obou:** 0 až 50 tvoří prázdnota žaludku, 50 až 100 úbytek zásobníku energie. Prázdný žaludek a plný zásobník dává hlad 50, prázdný zásobník hlad 100. (Přesný matematický tvar je NÁVRH, R5-32.)
25. **Smrt vyhladověním se nezavádí.** Při prázdném zásobníku vznikne jen stav nebo příznak hladovění bez postihu. V řezu 6 nebo tam, kde vznikne zdraví, se MUSÍ dořešit postihy za hladovění (slabost, ztráta síly a rychlosti, úbytek zdraví) a případná smrt vyhladověním (sekce 8, 20.6; otevřený bod).
26. **Dál platí:** krmení končí hladem 0 (bez záporného), plným žaludkem nebo vyčerpanou mrtvolou; plný žaludek blokuje Hunt, Eat i Feed obecným příznakem; vše obecně z dat druhu, žádné vlčí konstanty; pach mrtvoly jen data; hledání a paměť zdrojů až po řezu 6.
27. **Podklad dat (Jan 14. 12. 2026):** reálná data Willage-source (`mechaniky/organismus-hlad-zaludek-realne.md`, výpočty `prace-hlad-zaludek/`); kapacitu žaludku navrhnout v kJ jako `DailyEnergyNeedKJ` krát počet dní druhu. Hodnoty zůstávají NÁVRH nebo PRACOVNÍ (20.2).

28. **Hlad násobením (Jan 14. 12. 2026, 09:13, R5-32):** `H = (1 − S / C) · (50 + 50 · (1 − B / Bmax))`. Plný žaludek = hlad 0 vždy (i s prázdným zásobníkem); prázdný žaludek = 50 až 100 podle zásobníku. Krmení končí hladem 0 (= plný žaludek), plným žaludkem nebo vyčerpanou mrtvolou. **[Aktualizace 09:57, bod 40: deficit `max(0, 1 − B / Bref)`, bez horního stropu rezervy.]**
29. **[NAHRAZENO bodem 34, Jan 14. 12. 2026 09:46] Data býložravců D1 (Jan, P-03, R5-33, R5-35):** laň `b` 0,94 a `T` 12 h, zajíc `b` 0,09 a `T` 1 h, PRACOVNÍ do odpovědi Willage-source; validace druhu `f = 24 · b / T ≥ 1,5` místo `T ≤ 24 · C / E`; Willage-source dostane dotaz na maximální trvalý příjem býložravců (DQ-2, 21.6).
30. **Kritické pásmo hladu je pro druhy se žaludkem (`vyziva`) v řezu 5 vypnuté (Jan, R5-39):** `RULE.M03.CriticalEffect` a celý postih kritického pásma (poloviční regenerace únavy ve spánku, +2 únavy za den po 14 dnech, čítač hodin v pásmu) se pro ně nepoužije; řeší se v řezu zdraví spolu s postihy hladovění. Druhy bez `vyziva` beze změny.
31. **Eat jí do sytosti jako Feed (Jan, R5-37 A):** `ContinuationCostFactor` 0 i pro Eat (dopad na řez 3 v 21.5).
32. **Křivky odezvy pro rozhodování jsou nové v řezu 5 (Jan):** obecné, jako data (bez konstant vlka), typy aspoň lineární, mocninná a logistická; parametry v datech činnosti nebo druhu; použití na naléhavost potřeby (`NeedStrength`), případně vzdálenost; výchozí křivka reprodukuje dnešní lineární chování (ověřit testem); determinismus a 0 alokací. Návrh v 21.4.
33. **[Doplněno body 34 až 39] Ostatní podle doporučení plánu (Jan):** R5-31 A, R5-33 A (s daty bodu 29), R5-34 A, R5-35 A (s daty bodu 29), R5-36 A, R5-38 A, R5-40 A, R5-41 A, R5-42 A (seed beze změny, s násobicím vzorcem sedí), R5-43 A, R5-22 A. R5-20, R5-27 a R5-29 jsou nahrazené (R5-31, R5-33, R5-38).
34. **Reálná data býložravců D2 (Jan 14. 12. 2026, 09:46; Willage-source `9):** laň `b` 0,94, `T` 21 h (citlivost 17 a 25 h uvést), rezerva 5 dní; zajíc `b` 0,089, rezerva 3 dny, `T` pracovně z příjmu 1,6krát základ (`T = 24 · b / 1,6`, nízká spolehlivost). **`EnergyStoreDays` je datum druhu** (vlk 5, člověk 5, skřet 5, laň 5, zajíc 3). Doplnění rezervy trvá týdny (laň 67 dní při `T` 21 h), to je záměr. D1 (bod 29) a cíl „doplnit za 5 dní“ jsou nahrazené; validace `f ≥ 1,5` odpadá.
35. **R5-44 až R5-47 podle doporučení (Jan 14. 12. 2026, 09:46):** v řezu 5 jedna křivka na sílu potřeby, seznam úvah později (R5-44 A); vzdálenost zůstává hyperbolou `HalfDistanceM` (R5-45 A); parametry křivky u činnosti v katalogu (R5-46 A); **`StomachResumeFraction` 0,25 zůstává** (R5-47 A; křivky 5K vracejí blikání, Q-02).
36. **R5-48 (Jan 14. 12. 2026, 09:50): příjem proti výdeji se kontroluje jen jako varování v datech a příznakem hladovění, ne tvrdou kontrolou.** Varování: `SpeciesNutrition` nabízí odvozené `IntakeFlowRatio = 24 · b / T` (`f`); `f < 1` znamená, že ani plný průtok nekryje výdej (příznak dat, ne výjimka). Příznak: `IsStarving` (`B = 0` a `S = 0`) a `IsReserveDeclining` (rezerva dlouhodobě klesá; podrobnosti 5.7 a 22.6). **Tvrdá kontrola `f ≥ 1,5` se nepoužívá** (reálná data by ji porušila).
37. **Rychlost žraní je datum druhu (Jan 14. 12. 2026, 09:46):** obecné, ne vlčí konstanta; jednotka a validace (návrh kJ/h, rychlost > `C / T`) jsou R5-50; hodnoty pro 5 druhů jsou PRACOVNÍ, vlk, laň a člověk jako ekvivalenty dnešních bodů za hodinu, takže se jejich chování ani testy nemění (22.4).
38. **Směr pro řez se zdravím (Jan 14. 12. 2026, 09:50; jen poznámka, v řezu 5 se neimplementuje):** energetické zásoby jsou v řádu dnů (datum druhu); při dosažení 0 organismus umírá; předtím příznaky podvýživy (postupné postihy). Řeší se později v řezu se zdravím (sekce 8, checklisty M12 a M06, ROZHODNUTI.md). Bod 25 (v řezu 5 smrt a postihy ne) platí beze změny.
39. **Krátké starty zajíce s nelineární křivkou (Jan 14. 12. 2026, 09:46):** návrh řešení z dat druhu a ověření prototypem jsou R5-49 (rozhodnutí patří Janovi), poznámka o skrytém poklesu rezervy a test jsou v 5.7.
40. **Rezerva bez stropu (Jan 14. 12. 2026, 09:57):** `EnergyStoreDays` je optimální (startovací) rezerva, ne strop; 0 = smrt (zdravotní řez); nad prahem obezity (datum druhu, zdravotní řez) postihy; **horní strop rezervy nebude**. V řezu 5: strop `Bmax` zrušen, deficit rezervy ve vzorci hladu omezen zdola nulou (nad optimem 0), žádné postihy obezity (22.10).
41. **Rozsah optima rezervy (Jan 14. 12. 2026, 09:59):** organismus má denní výdej (`DailyEnergyNeedKJ`) a optimální provozní energetickou kapacitu jako **rozsah** (dolní a horní mez optima ve dnech potřeby) a startovací hodnotu (data druhu); pod dolní mezí později podvýživa, nad horní obezita, 0 smrt, bez stropu. **Nic dalšího není rozhodnuto:** reference deficitu, způsob startovací hodnoty a rozsah v řezu 5 jsou R5-52 (návrhy a doporučení v 22.10).
42. **[NÁVRH Jana, NEROZHODNUTO do odkladu bodem 47] R5-53 (10:06 až 10:11):** rezerva ve dnech = (6 + bonus Odolnosti) · násobitel velikosti (A0 0,5; A 1; B 1,5; C 2; D 2,5; E 3; F 3,5), minimum 1 den; zajíc A0, vlk A, laň B (22.10.4).
43. **R5-49 A (Jan 14. 12. 2026, 10:21):** odvozený práh obnovy `max(StomachResumeFraction, MinMealHours · (v − r) / C)` oříznutý na 1, `MinMealHours` 0,25 h (PAR M06, PRACOVNÍ). Práh se týká jen Eat a Feed (upřesnění S-04).
44. **R5-50 A včetně upřesnění S-03 (Jan 14. 12. 2026, 10:21):** rychlost žraní je **povinné datum druhu** `SpeciesNutrition.IntakeRateKJPerHour` v kJ za herní hodinu pro každý druh s `vyziva`; validace rychlost > `C / T` (výjimka při sestavení), varování < 2 · `C / T`; body za hodinu z `ActivitiesConfiguration` zůstávají jen pro druhy bez `vyziva` a pro 5A. Upřesnění S-04: horní mez rychlosti je jen varování v datech (PRACOVNÍ návrh meze, 5.7).
45. **R5-51 A (Jan 14. 12. 2026, 10:21):** referenční potřeby zajíce se v řezu 5 nekalibrují; test zajíce je jen na modulu výživy; kalibrace patří do dat M03 (dotaz DQ-3).
46. **R5-52 a A, b A, c A, d A (Jan 14. 12. 2026, 10:21):** (a) deficit ve vzorci hladu se počítá od **dolní meze optima** (bez dat = startovací hodnota); (b) startovací hodnota je **samostatné datum** (dnešní `EnergyStoreDays`); (c) rozsah optima je v řezu 5 **jen data** (`EnergyStoreMinDays` čte hladový vzorec, `EnergyStoreMaxDays` jen datum a PAR M03), bez postihů; (d) nad horní mezí hlad neklesá, rezerva **roste bez brzdy** v řezu 5.
47. **R5-53 odloženo do zdravotního řezu (Jan 14. 12. 2026, 10:21):** vzorec rezervy ze velikosti a Odolnosti a **nesoulad velikostních tříd** (Jan uvádí zajíc A0, vlk A, laň nebo jelen B, pravidla DrD jelen C; repo počítá zajíc A, laň A, třída F chybí) se řeší až v zdravotním řezu; v řezu 5 se nic z toho nemění, rezerva je datum druhu.

### 3.2 Co rozhodnuto není

OPEN.19 (doba trvání mrtvoly) a OPEN.38 (kažení) mají `jan_decision=none`;
X11 doporučuje variantu A (pevná doba), hodnota je otevřená. Vlastník
mrtvoly, zápis do světa, převzetí a další body jsou v sekci 15 jako R5-02,
R5-03, R5-06, R5-07 a spol. **Stav po 14. 12. 2026 (10:21):** všechny otázky R5-01 až R5-53 jsou rozhodnuté nebo odložené do pozdějšího řezu (3.1 body 1 až 47, sekce 15, souhrn 22.12); **žádná otázka R5-xx nezůstává otevřená**. Dotaz DQ-3 na Willage-source (22.9) není rozhodnutí a na schválení nečeká. [HISTORIE 09:50:] R5-22 a R5-31 až R5-48 rozhodnuté, otevřené R5-49 až R5-51 a DQ-3. [HISTORIE 09:13:] R5-22 a R5-31 až R5-43 rozhodnuté, otevřené R5-44 až R5-47 a DQ-2. [HISTORIE:] Po rozhodnutích 14. 12. 2026 zůstávaly otevřené: průběh pachu mrtvoly (R5-22) a nové otázky **R5-31 až R5-43** k modelu hladu (vlastník stavu a klíče, tvar signálu, rychlost průtoku, kapacity žaludku a zásobníku, kg a kJ, faktor Eat, hystereze, osud `hunger_time_multiplier` a kritického pásma, výdej podle aktivity, druhy bez dat, seed ze `hunger:`). R5-16 až R5-21, R5-23, R5-24 (část o žaludku `H0 / 2`), R5-26, R5-27 a R5-30 jsou rozhodnuté nebo nahrazené (sekce 15). Dokud Jan nerozhodne, kód se nezačíná.

## 4. Cíl a rozsah

### 4.1 Cíl řezu

Lovec, který chytí kořist, ohlásí usmrcení světu, svět místo živé kořisti
vytvoří mrtvolu s hmotou a energií a přepočet v témže tiku mrtvolu vidí jako
zdroj pro Feed. Feed v přepočtu zpravidla zvítězí (u mrtvoly má při stejné
naléhavosti hladu nižší cenu než Hunt na další kořist, 5.2), není to ale
bezpodmínečné: silnější potřeba, útěk, vynucený odpočinek, plný žaludek
(5B) nebo hlad pod prahem startu mohou zvolit jinou činnost. Lovec se krmí,
hlad klesá krmením (jednotky příjmu podle fáze a druhu, 5.7 a 6.1), hmota
mrtvoly klesá o odpovídající díl,
krmení končí nasycením, vyčerpáním mrtvoly nebo přerušením a mrtvolu může
převzít jiný hladový tvor s Feed. Dočasná pauza po úlovku zmizí. Vše
čitelné z logu (TR.Feed.*, důvod konce) a deterministické.

### 4.2 V rozsahu

- Zápisový kontrakt světa pro usmrcení a krmení (R5-02, R5-03), rozšíření
  `ResourceKind` a `WorldResourceInfo`, stub světa.
- Vznik mrtvoly v kroku `ST.Hunt.ulovek` přes kontrakt (nahrazuje předpoklad
  hranice ve SCN.08).
- Kandidát Feed v sestavování (zrušení výjimky ř. 50 až 55), definice Feed
  s `ResourceKind.Carcass`.
- Provádění WF.Feed (sekce 6) a účinek na hlad: v 5A body za herní hodinu
  jako Eat (R5-04 B), v 5B u druhu s `vyziva` povinná rychlost žraní
  v kJ za herní hodinu (R5-50 A), u druhu bez `vyziva` dál body za herní
  hodinu; úprava skóre Feed (R5-15 C, sekce 5.6).
- Zásobník trávení (R5-09 B, sekce 5.7) a data pachu mrtvoly (sekce 5.8).
- Odstranění dočasné pauzy po úlovku se všemi náležitostmi DEV.128.
- Validace složení pro Feed a pro Hunt (R5-12).
- Řádky TR.Feed.01 až 03 v `WorkflowTransitions`, graf, `kontrola_shody.py`, PAR.
- Testy, scénáře SCN.10 a SCN.11, alokace a výkon, DEV záznamy, `ZASADY_API.md`.

### 4.3 Mimo rozsah

Sekce 8. Stručně: boj a přerušení bojem (řez 6), modul M14 `korist` a M12
smrt jako moduly organismu (podle R5-02), kažení a čerstvost (OPEN.38),
dieta, sociální sdílení a spory o mrtvolu, hledání zdrojů touláním a paměť míst, výměna informací ve skupině, použití pachu při hledání, produkční svět.

## 5. Kontrakty a nová API (návrh signatur podle doporučení R5)

Signatury platí pro doporučené varianty; při jiném rozhodnutí Jana se
sekce upraví před začátkem kódu.

### 5.1 Zápisová služba světa (R5-02 A, R5-03 A)

NÁVRH: nové veřejné rozhraní v `Decision/WorldQuery.cs` vedle `IWorldQuery`,
**není modul** (nedědí `IOrganismModule`), předává se **konstruktorem**
`ActivitiesModule` (ZASADY_API 4: služba držená po celý život modulu):

```csharp
/// <summary>Zápisová služba světa pro usmrcení kořisti a krmení z mrtvoly (řez 5). Není modul.</summary>
public interface IWorldCarcassAccess
{
    /// <summary>
    /// Lovec ohlásí usmrcení kořisti v kroku ST.Hunt.ulovek. Svět kořist jako živou
    /// entitu odebere a na jejím místě vytvoří mrtvolu (zdroj ResourceKind.Carcass).
    /// Vrací false, když entita už není živá kořist (jiný lovec byl rychlejší);
    /// pak se mrtvola nevytváří a carcass je default.
    /// </summary>
    bool TryReportKill(long tick, string preyEntityId, out WorldResourceInfo carcass);

    /// <summary>
    /// Odebere z mrtvoly nejvýše requestedKg hmoty a vrátí skutečně odebranou hmotu,
    /// 0 až requestedKg; 0, když mrtvola neexistuje, je vyčerpaná, expirovala
    /// nebo je nedostupná. Záporné, NaN a nekonečné requestedKg je chyba
    /// volajícího a odmítne se výjimkou; requestedKg 0 vrací 0 bez změny.
    /// Atomické vůči ostatním volajícím; pořadí volání je pořadí kroků simulace.
    /// </summary>
    double ConsumeCarcass(long tick, string carcassId, double requestedKg);
}
```

Rozšíření stávajících typů (bez nových typů):

- `ResourceKind` + `Carcass` **na konec výčtu** (Food = 0, Water = 1 beze změny).
- `WorldResourceInfo` + tři **nepoziční** vlastnosti `{ get; init; }` po vzoru
  `WorldEntityInfo.SpeedMS`: `RemainingMassKg`, `EnergyKJPer100g` a `SmellOutputRadiusM` (pach, jen data, sekce 5.8), výchozí 0,
  validace v `init` (konečné, ≥ 0, jinak `ArgumentOutOfRangeException`; platí i pro
  `with`). Poziční konstruktor a čtyřprvkový `Deconstruct` zůstávají, Food
  a Water je nevyužívají. Pozor: přidané vlastnosti vstupují do rovnosti
  `record struct`; stávající porovnání mají obě hodnoty 0, takže se nemění.
- `DecisionModule` konstruktor + volitelný parametr `IVyziva? nutrition = null`
  **na konec** (přípustnost podle žaludku, sekce 5.7); `ActivitiesModule`
  konstruktor + dva volitelné parametry **na konec**:
  `IWorldCarcassAccess? carcassAccess = null`, `IVyziva? nutrition = null`;
  stávající volání zůstanou platná. `OptionalDependencies` rozhodování
  i činností + `vyziva` (včetně `DescriptorFor` rozhodování a `Descriptor`
  činností, jinak by deklarace nesouhlasila s instancí). Graf modulů:
  `rozhodovani → vyziva → potreby` a `cinnosti → vyziva → potreby`,
  `vyziva` na `cinnosti` ani `rozhodovani` nezávisí, **cyklus nevzniká**
  (ověřit v 5A testem přes `OrganismFacade.Compose`). Zpětná čtecí hrana
  `potreby → vyziva` se do deklarace **nepíše**, je to pojmenovaná výjimka
  (5.4 a 5.7): `ModuleGraph` počítá do grafu i přítomné volitelné hrany,
  takže deklarovaná volitelná závislost `potreby` na `vyziva` spolu
  s povinnou `vyziva → potreby` by sestavení odmítla jako cyklus
  (OVĚŘENO čtením `ModuleGraph.Validate`).
- **Rozsah validace R5-12 (opravná revize, jednoznačně):** validuje se
  v konstruktoru `ActivitiesModule` (`ValidateCompleteness`, jediné místo,
  kde jsou známé obě konfigurace), a to zvlášť pro rozhodování a zvlášť
  pro provádění. (a) Je-li Hunt v konfiguraci rozhodování, musí v ní být
  i Feed. (b) Je-li Hunt v `ExecutedActivities`, musí v nich být i Feed.
  Obráceně Feed bez Hunt je dovolený (mrchožrout, SCN.11 vlk B). Samotné
  `DecisionModule` bez činností Hunt bez Feed dál sestaví (řez 2 se
  nemění), odmítne až sestavení s prováděním. (c) Prováděný Hunt vyžaduje
  `IWorldCarcassAccess` (ohlášení úlovku), prováděný Feed vyžaduje
  `IWorldQuery`, `IWorldCarcassAccess`, pohyb a `IVyziva`. `IVyziva` se
  pro Feed vyžaduje už v 5A, i když žaludek přijde až v 5B: krok Feed
  v 5A čte z ní data druhu (`DailyEnergyNeedKJ`) pro převod bodů na hmotu.
  (d) Shoda instancí platí už v 5A: `nutrition.Needs` musí být tatáž
  instance jako `Decision.Needs`, jinak by hlad klesal v jiném modulu,
  než ho krok a rozhodování čtou (K-06). (e) Je-li `IVyziva` předaná
  rozhodování nebo činnostem, musí být předaná oběma a tatáž instance;
  jen jedna strana by znamenala přípustnost podle žaludku bez příjmu do
  žaludku, nebo naopak. Všechny chyby jsou výjimka při konstrukci se
  srozumitelnou zprávou, ne selhání za běhu.
- **Data mrtvoly a její id (opravná revize):** hmotu a energii mrtvoly
  určuje svět z dat kořisti, ne lovec; kontrakt proto nese jen id kořisti
  a svět si hmotu a energii vezme ze svého záznamu entity (ve stubu
  z `AddEntity`, níže). Id mrtvoly přiděluje svět a musí být
  deterministické pro dané pořadí volání, protože `ResourceId` cíle
  vstupuje do trace a do hashe logu. Ve stubu je id
  `carcass:<id kořisti>:<pořadí úlovku téže kořisti od 1>`, takže opakovaný
  úlovek znovu přidané kořisti se stejným id dostane nové id mrtvoly a
  hash dvou běhů téhož scénáře je stejný. Produkční svět smí id volit
  jinak, ale stejně deterministicky; organismus id jen porovnává
  ordinálně a nikdy ho neparsuje.
- **Stub světa a jeho „teď“ (opravná revize):** `WorldQueryStub` dnes
  žádný tik nezná a `TryGetNearestResource` tik nenese, stáří pachu a
  expirace mrtvoly ale tik potřebují. Stub proto drží `CurrentTick`:
  nastaví ho každé volání s tikem (`TryReportKill`, `ConsumeCarcass`) a
  výslovné `SetTick(tick)` pro testy, které jen dotazují. Tik nesmí běžet
  zpět, jinak výjimka. Dotaz bez tiku použije poslední známý `CurrentTick`
  (na začátku 0). Stáří mrtvoly je `CurrentTick − tik vzniku`, pach se
  počítá z něj (5.8) a expirace se vyhodnocuje líně při dotazu, spotřebě
  i ohlášení úlovku: mrtvola s věkem ≥ doba trvání (parametr stubu,
  pracovně 28 800 tiků) se odstraní a dál neexistuje. Vyčerpaná mrtvola
  (hmota 0) naproti tomu zůstává do expirace dotazovatelná
  s `Available = false` a `RemainingMassKg = 0`, aby šel ověřit konec
  `CarcassDepleted`; sestavování ji vyřadí jako `MissingMeans`.
  `AddEntity` dostane volitelné `carcassMassKg` (pracovně 60) a
  `carcassEnergyKJPer100g` (pracovně 502), ze kterých `TryReportKill`
  mrtvolu vytvoří na poloze kořisti; `AddCarcass` pro přímé testy nese
  id, polohu, hmotu, energii a tik vzniku výslovně a duplicitní id
  odmítne. Počítadla volání stubu se rozšíří o úlovky a spotřeby.
- Proč ne rozšířit `IWorldQuery`: změnilo by kontrakt „svět jen odpovídá“ pro
  všechny čtenáře (rozhodování, vnímání) a donutilo každou implementaci
  dotazu implementovat zápis. Proč ne zápis přes `ActivityStepResult`: hlad by
  klesl dřív, než svět potvrdí hmotu, a dva krmící by mohli sníst víc, než
  mrtvola má (porušení RULE.M14.MassConservation). Detail R5-02.

### 5.2 Rozhodování: kandidát Feed

- `ActivityCatalog` Feed: `TargetKind.Point` + `ResourceKind.Carcass` (dnes bez
  zdroje). Cena 0,3/0,1/0,3 se nemění.
- `DecisionModule.Assembly.cs`: zrušit přeskočení Feed; Feed se sestaví stávající
  cestou zdroje (nejbližší `Carcass` od vlastní polohy, jen při splněném
  spouštěči, `Available`; jinak `MissingMeans`). Druhově specifické větvení `RemainingMassKg > 0` se do sestavování nepíše (obecný model): kontrakt světa říká, že vyčerpaná mrtvola má `Available = false` (kontrola plánu, K-08).
  Žádný nový důvod vyřazení. Feed **nepodléhá** `HuntPaused` ani `Fatigued`
  (ty platí jen pro Hunt).
- **Kapacita (nález z kódu, sekce 2.2):** při 15 a více vnímaných kořistech
  zaplní kandidáti Hunt celou kapacitu a Feed, je-li v konfiguraci za Hunt, se
  zahodí (zapíše se jen do počtu `droppedCandidates` v trace, kandidátem v trace není). Kontrakt řezu: v referenčních konfiguracích je **Feed před
  Hunt**; `DecisionConfiguration` pořadí nevynucuje, ale test se 16 vnímanými
  kořistmi a mrtvolou ověří, že Feed v trace je a zvítězí. Zvážit (bez
  rozhodnutí Jana jde o vnitřek) validaci „Feed před Hunt“ v konstruktoru
  konfigurace; doporučení: jen test a XML dokumentace, validace by měnila
  chování cizích konfigurací.
- **Skóre Feed proti Hunt (ODHAD):** skóre = s · h / (h + d) − cena / 3.
  Feed u mrtvoly (d ≈ 0 až 2 m): s − 0,233. Hunt na jinou kořist (d ≥ 0):
  nejvýše s − 0,333. Při stejné naléhavosti hladu Feed u mrtvoly vždy vede;
  test to ověří s druhou vnímanou kořistí na 60 m (náhrada stávající aserce SCN.08).
- Držení: Feed **není** držený záměr (R5-10 A, R5-15 C), běží stávající závazek a hystereze L3; aby krmení vydrželo do hladu 0, upravuje se jeho **skóre** (sekce 5.6), ne držení.

### 5.3 Výsledky a důvody

- `CompletionReason` + `Sated`, `CarcassDepleted` a `StomachFull` **na konec výčtu**
  (formát záznamu logu se nemění, jen hodnoty). Krok Eat dál končí bez důvodu
  (`None`), aby se nezměnily hashe řezu 3.
- `ActivityOutcome`: beze změny (Completed, Failed, Interrupted).
- `NotifyEvent`: `WorkflowCompleted` s důvodem `Sated`, `CarcassDepleted` nebo `StomachFull`
  zapíše `IntentCompleted` jako dnes `Caught` (důvod `StomachFull` stejně); povolení důvodů pro `WorkflowFailed`
  se nemění.

### 5.4 Klíče stavu a Export/Import

**Feed samotný nepřidává klíč činností.** Krmení používá `action_arrived`, `action_elapsed_ticks`, `action_outcome`; id mrtvoly je v `IntentTarget.ResourceId`, hmota, energie a pach se čtou ze světa každý krok. `ActivitiesState` se nemění. Stav mrtvoly je stav světa.

**Stav žaludku a zásobníku energie (R5-31 A, ROZHODNUTO Janem 14. 12. 2026):**
`VyzivaModule` dnes nevlastní žádnou hodnotu a nemá `ExportState`;
`potreby` ale **deklaruje své klíče v `OwnedValues`** a parametry
konstruktoru jsou jen počáteční hodnoty těchto klíčů (vzor
`PotrebyModule(..., hunger:, thirst:)`). Stav `DigestionState` (plánovaný
stav M03, `Moduly_navrh.md` ř. 88) proto drží `vyziva` a jeho klíče jsou
**uzavřený seznam šesti klíčů** v `OwnedValues` modulu `vyziva`, žádný
další skrytý stav trávení neexistuje:

| Klíč | Význam | Obnova |
|---|---|---|
| `stomach_kj` | obsah žaludku `S` v kJ, 0 až `C` | parametr konstruktoru, jinak seed ze `hunger:` |
| `stomach_kg` | obsah žaludku v kg (R5-36 A: stav drží kJ i kg) | parametr konstruktoru, jinak 0 |
| `energy_store_kj` | zásobník energie `B` v kJ, ≥ 0 bez horního stropu | parametr konstruktoru, jinak seed ze `hunger:` |
| `digestion_updated_tick` | tik, ke kterému jsou `S` a `B` dopočtené líným trávením | parametr konstruktoru, jinak `Needs.LastUpdateTick` |
| `energy_store_day_ago_kj` | hodnota `B` před 24 herními hodinami pro `IsReserveDeclining` (R5-48) | parametr konstruktoru, jinak rovna počátečnímu `B` |
| `energy_store_day_ago_tick` | tik vzorku předchozího řádku | parametr konstruktoru, jinak `digestion_updated_tick − 14 400` (24 herních hodin) |

`stomach_kg` **není mrtvý klíč** a nevypouští se: příjem se známou hmotou
(Feed a `IVyziva.Eat`) ho zvyšuje o skutečné kg, trávení ho snižuje
úměrně odebraným kJ (`kg · S_po / S_před`, při vyprázdnění žaludku na 0).
Příjem bez hmoty (`SatisfyNeed` z Eat, Food nemá hmotu v datech světa)
`stomach_kg` nemění, hmotu si nevymýšlí. Kapacita se dál řídí jen kJ
(R5-36 A). Obnova: parametry konstruktoru `VyzivaModule` na konci
(`stomachKJ`, `stomachKg`, `energyStoreKJ`, `digestionUpdatedTick`,
`energyStoreDayAgoKJ`, `energyStoreDayAgoTick`, všechny volitelné
nullable). Buď nejsou zadané žádné a stav se seeduje ze `hunger:`
(R5-42, okamžik seedu v 5.7), nebo je zadaná trojice `stomachKJ`,
`energyStoreKJ`, `digestionUpdatedTick` a ostatní smí chybět (výchozí
podle tabulky); částečná trojice je chyba konstrukce. Hodnoty se
validují (konečné, `stomach_kj` 0 až `C`, ostatní ≥ 0, tiky ≥ 0 a
`energy_store_day_ago_tick ≤ digestion_updated_tick`). `Descriptor`
modulu `vyziva` nese týchž šest klíčů jako instance, jinak by
`OrganismDefinition` a `ModuleGraph` viděly jiný stav než modul.
Důsledky: šest nových řádků KEY v M03 a v `V1.M03` (DEV), změna
`Descriptor` a kontroly `OrganismDefinition`, žádné mrtvé klíče. Nový
veřejný typ stavu se nezavádí (N-09): obnova jde parametry konstruktoru
jako u `potreby`, čtení přes `IVyziva` (5.5). Test: uložené hodnoty
šesti klíčů obnovené konstruktorem pokračují stejným žaludkem,
zásobníkem, kg i trávením; deklarace klíčů souhlasí s modulem; hodnota
`Hunger` po obnově shodná. **Alternativa B (R5-31) je zamítnutá:**
stav v `potreby` by do nich vnesl data výživy druhu.

Hodnota `KEY.potreby.hunger` zůstává v `potreby`, ale pro druh
s modulem `vyziva` je to **odvozená hodnota** synchronizovaná z `vyziva`
(vazba a synchronizační bod v 5.7); pro druh bez `vyziva` platí dnešní
růst hladu beze změny.

### 5.5 Povrch API (dopad na 117 veřejných typů)

| Změna | Typy |
|---|---|
| nové rozhraní `IWorldCarcassAccess` | **+1 → 118** |
| `ResourceKind.Carcass`, `CompletionReason.Sated`, `CarcassDepleted`, `StomachFull`, `RejectionReason.StomachFull` (návrh) | 0 (hodnoty výčtů) |
| `WorldResourceInfo.RemainingMassKg`, `.EnergyKJPer100g`, `.SmellOutputRadiusM` | 0 (členy) |
| `ActivityDefinition.ContinuationCostFactor`, `.RequiresStomachSpace` + volitelné parametry konstruktoru (R5-15 C, R5-25 A) | 0 (členy) |
| `ActivitiesConfiguration` + `FeedEffectPointsPerGameHour` | 0 (člen) |
| `DecisionParameters` + `StomachResumeFraction` (`DecisionTrace.cs`) | 0 (člen) |
| `ActivitiesModule` konstruktor + 2 volitelné parametry, `DecisionModule` konstruktor + 1 volitelný (`IVyziva`) | 0 (člen) |
| `IVyziva` (všechny nové členy patří do rozhraní, ne jen na třídu, ZASADY_API 1.3): čtecí metody s tikem `Hunger(tick)`, `StomachPoints(tick)` (0 až 50), `StomachFreePoints(tick)`, `StomachKJ(tick)`, `EnergyStoreKJ(tick)`, `EnergyStoreFraction(tick)` (`B / Bref`), `IsStarving(tick)`, `IsReserveDeclining(tick)`; bez tiku `EnergyStoreReferenceKJ` (`Bref`), `EnergyStoreStartKJ` (`E · d`), `HungerPointsPerKg(energyKJPer100g)` (body žaludku na kg, `e · 10 / (C / 50)`); `Eat` nově vrací přijatou energii v kJ; **bez nového `Ingest`** (příjem jde přes existující `Eat` a `SatisfyNeed`); `SpeciesNutrition` (existující) + `StomachEmptyingHours`, `EnergyStoreDays` (start), `EnergyStoreMinDays`, `EnergyStoreMaxDays` a `IntakeRateKJPerHour` (fakticky povinná pro druh s `vyziva`, vynucení v konstruktoru `VyzivaModule`, 7.1; `StomachCapacityKJ` už existuje, mění se jen hodnoty a pole se začne číst; R5-33 až R5-35, R5-50, R5-52); `VyzivaModule` nově drží `DigestionState`; `IVyziva.Eat` (existující) se mění na příjem do žaludku a vrací přijatou energii; `VyzivaModule` + volitelné parametry konstruktoru stavu a (R5-31 A) šest klíčů v `OwnedValues` (uzavřený seznam, 5.4); neveřejné `IHungerSource` (internal, 0 typů) | 0 typů; změna rozhraní s **jedinou implementací** `VyzivaModule` (N-09, OVĚŘENO grepem), jiné implementace neexistují |
| **5K:** `ResponseCurveKind` (výčet `Linear`, `Power`, `Logistic`), `ResponseCurve` (readonly struct, `Evaluate(double)`); `ActivityDefinition.NeedCurve` (volitelný parametr nebo `init`, výchozí lineární) | **+2 → 120** |
| `VyzivaModule` veřejné členy navíc oproti `IVyziva`: **žádné nové** (P-01; jen konstruktor, statický `Descriptor` a `DefaultCadence` jako dnes, ZASADY_API 1.3). Stav `DigestionState` je vnitřek modulu, čte se přes `IVyziva` výše; `EnergyStoreMaxKJ` se nezavádí (bez stropu rezervy); `SpeciesNutrition.IntakeRateKJPerHour` (R5-50), `SpeciesNutrition.IntakeFlowRatio` (odvozené, varování v datech), `SpeciesNutrition.EnergyStoreMinDays`, `SpeciesNutrition.EnergyStoreMaxDays` (R5-52 c A, horní mez jen datum) | 0 (členy) |
| `IActivities`, `IDecision`, `IPotreby` | beze změny |

Po řezu 5 je typů **120** (118 z 5A a 5B, +2 křivky odezvy 5K) a řádků ve `ZASADY_API.md` 1.10 **121** (grep počítá `DecisionModule` dvakrát, partial; N-08). `ZASADY_API.md`: sekce 1 (počet), 1.9 výčty, sekce 4 (zápisová služba světa, co se nedefinuje: obecná spotřeba Food/Water, rezervace zdroje, vlastnictví mrtvoly, kažení, použití pachu při hledání), změna `IVyziva`. Report větve vyjmenuje každou změnu povrchu.

### 5.6 Skóre Feed (R5-15 C, ROZHODNUTO Jan 14. 12. 2026; konkrétní vzorec je NÁVRH)

**Příčina (OVĚŘENO, K-01 a experiment 0.3):** skóre kandidáta je
`s · h / (h + d) − cena / 3`; cena Feed 0,3 / 0,1 / 0,3 dává u mrtvoly (d ≈ 0)
`s − 0,233`, tedy skóre 0 při hladu asi 24 a vyhraje Idle.

**Návrh úpravy:** skóre = priorita − `k · WeightedCost(...)`, kde `k` je
`ActivityDefinition.ContinuationCostFactor` **jen pro kandidáta s původem `Current`**
(běžící záměr); pro všechny ostatní kandidáty je `k = 1`. Výchozí hodnota člena je 1
(žádná činnost se nemění), **Feed a Eat mají 0** (PAR.M06.continuation_cost_factor, PRACOVNÍ;
R5-37 A). Cena je `WeightedCost` (vážený průměr složek), zápis `cena / 3`
v starších částech plánu platí jen při stejných vahách.

**Kde se faktor aplikuje (opravná revize před 5A, OVĚŘENO v kódu):**
faktor se **neaplikuje do cenových polí při sestavení kandidáta**. Běžící
Feed nebo Eat se totiž zpravidla sestaví jako čerstvý katalogový kandidát
s původem `Need` a plnou cenou (`BuildOption`) a na `Current` se přeznačí
až v `MarkExistingOrigins`; `ExistingIntentOption` se použije jen tehdy,
když se běžící záměr znovu nesestavil. Úprava cen v `ExistingIntentOption`
by proto hlavní cestu minula. Pořadí v `AssembleCandidates` je
`MarkExistingOrigins` a teprve potom `ScoreOptions`, takže faktor patří do
`ScoreOptions`, respektive do `ComputeScore`, kde už je původ konečný:
pro kandidáta s původem `Current` se definice činnosti dohledá lineárně
přes `_configuration.TryGetActivity(ActivityId, out var definition)`
(bez alokace, konfigurace je malé pole) a cena se násobí
`definition.ContinuationCostFactor`; pro ostatní původy a pro činnost
mimo konfiguraci je `k = 1`. Vynucení kandidáti L1 a L2 (původ `Forced`,
cesta `Evaluate`) faktor nikdy nedostanou. Cenová pole kandidáta
(`CostTime`, `CostFatigue`, `CostMaterial`) se nemění a nesou vždy
původní složky z katalogu.

**Sémantika trace a hash logu:** `TraceCandidate` nese **původní,
nesnížené složky ceny** z kandidáta a vedle nich výsledné `Score`, ve
kterém už je faktor započtený. Složky a skóre tedy u běžícího Feed nebo
Eat záměrně nesedí prostým odečtem ceny; rozdíl vysvětluje původ
`Current` a faktor definice. Do hashe logu vstupují obojí (složky i
skóre, `DecisionLog`), takže hash běžícího Feed a Eat se proti stavu bez
faktoru změní právě přes skóre, zatímco složky zůstanou bitově stejné.
Činnosti s faktorem 1 a všichni kandidáti mimo původ `Current` mají
skóre, trace i hash beze změny. Test 5A ověří obě cesty běžícího záměru:
znovu sestavený katalogový kandidát přeznačený na `Current` i kandidát
z `ExistingIntentOption`, plus čerstvý kandidát téže činnosti s plnou
cenou.

**`default(ActivityDefinition)`:** výchozí hodnota struktury obchází
konstruktor, takže nový člen by v ní byl 0, ne 1. Čtení faktoru proto
normalizuje: definice s prázdným `ActivityId` (tedy `default`) se čte
jako faktor 1 a stejně se normalizuje `NeedCurve` na lineární identitu
(9.0). Konstruktor navíc faktor validuje (konečné, 0 až 1). Totéž platí
pro definici vrácenou z `TryGetActivity` při neúspěchu: volající ji při
`false` nesmí použít bez normalizace.

Důsledky (OVĚŘENO experimentem 0.3, kromě označeného):

- nový Feed začíná jen při hladu nad asi 24 (nový kandidát cenu platí, práh startu beze změny), běžící Feed pokračuje až do hladu 0: přirozená hystereze startu a konce;
- krmení končí `Sated` v kroku Feed (hlad ≤ 0 po účinku tiku), ne přerušením rozhodováním;
- silnější potřeba (žízeň) běžící Feed přeruší (tik 2970), útěk ho přeruší a po útěku se Feed vrátí; vynucený Rest vyhraje (L2); přerušení běžícího Feed L2 uprostřed krmení **není měřeno** (ODHAD, vrstva je společná s Eat);
- ostatní činnosti mají `k = 1`, jejich skóre a hashe se nemění; testy Eat a Drink s prototypem beze změny (sekce 0.3);
- vedlejší účinek: běžící Feed je proti čerstvým kandidátům (jiný Hunt, Drink s nízkou žízní) zvýhodněn o `cena / 3`; hodnota 0 je nejjednodušší, jiné hodnoty (např. 0,5) nebyly měřeny.

### 5.7 Model hladu: žaludek (DigestionState), trávení a zásobník energie (Jan 14. 12. 2026, druhé rozhodnutí; nahrazuje model 1 : 2 z revizí 2 a 3)

**Rozhodnuto (Jan 14. 12. 2026, 3.1 body 21 až 27):** žaludek drží potravu v kg a kJ do kapacity druhu a jídlo (Feed i Eat) plní jen žaludek; trávení přesouvá kJ do zásobníku energie těla rychlostí daných druhem; zásobník ubývá denní potřebou `DailyEnergyNeedKJ`; hlad 0 až 100 je signál z obou; smrt vyhladověním se nezavádí. Stavba **na existujících prvcích** (sekce 20.1): žaludek je `DigestionState` modulu `vyziva` (plánovaný stav M03, `Moduly_navrh.md` ř. 88), kapacita je existující `SpeciesNutrition.StomachCapacityKJ`, příjem prochází existující `VyzivaModule.Eat` a švem `SatisfyNeed`. **Specifikace (OVĚŘENO čtením):** `ROZHODNUTI.md` ř. 190, 195, 421 (R-2026-12-05-10, R-2026-12-06-08, dávka M03), `ZADANI_KOD_M03.md` ř. 13, 32, 44, 63, 226 a 230 mluví o první verzi bez zásobníku trávení; nové rozhodnutí Jana je ruší pro řez 5 (DEV, sekce 11 a 20.1).

**Veličiny (vše datum druhu nebo stav, obecně, bez konstant vlka):** `E` = `DailyEnergyNeedKJ` (existuje), `e = E / 24` kJ/h; **`C` = `StomachCapacityKJ` (existuje jako nepoužité pole, mění se jeho hodnoty na `E · b`, R5-35)**; `T` = `StomachEmptyingHours` (nové volitelné pole `SpeciesNutrition`), průtok `r = C / T` kJ/h; `d` = `EnergyStoreDays` (nové pole, **startovací datum druhu**: vlk, člověk, skřet, laň 5, zajíc 3; 3.1 body 23 a 34) a rozsah optima podle R5-52 c A: `EnergyStoreMinDays` (dolní mez) a `EnergyStoreMaxDays` (horní mez), obě nová volitelná pole druhu. Reference deficitu je `Bref = E · EnergyStoreMinDays`; bez zadané dolní meze platí `EnergyStoreMinDays = EnergyStoreDays`, tedy `Bref = E · d` a dnešní čísla tabulek se nemění. Horní mez se v řezu 5 nikde nečte, je to jen datum a řádek PAR M03 (bez postihů obezity). Pojem `Bmax` jako strop rezervy po rozhodnutí 09:57 neexistuje; kde starší texty a tabulky píší `Bmax`, myslí se startovací rezerva `E · d`, ne horní hranice. Člen `EnergyStoreMaxKJ` se proto **nezavádí**: po zrušení stropu by neměl význam; místo něj `IVyziva` čte `EnergyStoreReferenceKJ` (tedy `Bref`) a `EnergyStoreStartKJ` (tedy `E · d`), viz 5.5 a 9.2. **Stav `DigestionState` (vyziva):** `S` (obsah žaludku v kJ a podle R5-36 v kg) a `B` (zásobník energie, kJ; **jediná nová stavová veličina** mimo plánované prvky, zdůvodnění v 20.1; nové jsou i pole, parametry a čtecí členy z 5.5 a 7.1).

**Dynamika (líná, po částech lineární, bez alokace):** trávení přesouvá ze `S` do `B` rychlostí `r`; zásobník ubývá `e`. **Bez horního stropu rezervy (Jan 09:57, bod 40):** je-li `S > 0`: `S` klesá o `r` a `B` se mění o `r − e` (roste, je-li `r > e`; strop `Bmax` není); je-li `S = 0`: `B` klesá o `e`; při `B = 0` a `S = 0` je neuhrazená potřeba a příznak hladovění. Segmenty se řeší při čtení a příjmu (vzor `AdvanceTo` v `potreby`).

**Hlad (ROZHODNUTO Jan 14. 12. 2026, R5-32 násobicí tvar a R5-52 a A):** `H = (1 − S / C) · (50 + 50 · max(0, 1 − B / Bref))`, kde `Bref = E · EnergyStoreMinDays` a bez dolní meze `Bref = E · EnergyStoreDays`. Plný žaludek dává hlad 0 vždy, i při prázdném zásobníku; prázdný žaludek dává 50 (rezerva na dolní mezi optima i nad ní, včetně nad horní mezí podle R5-52 d A) až 100 (prázdná rezerva). Prázdnota žaludku tedy škáluje naléhavost danou deficitem rezervy. **Bod žaludku** = `C / 50` kJ; jeden bod žaludku sníží hlad o `(50 + 50 · max(0, 1 − B / Bref)) / 50` bodu (1 při rezervě na referenci i nad ní, 2 při prázdné). [HISTORIE: aditivní NÁVRH a tvar s `Bmax` bez `max(0, ...)` jsou nahrazené.]

**Příjem (jediná cesta, jednotky podle fáze a druhu):** všechny cesty příjmu
končí ve společné vnitřní operaci `vyziva` „přidej do žaludku kJ (a kg),
nejvýše do volného místa“: (1) **existující `IVyziva.Eat(tick, energyKJPer100g, massKg, waterFraction)`**
(kJ = `massKg · 10 · energyKJPer100g`, voda jako dnes) se v 5B mění z „body
hladu přes denní potřebu“ na „kJ do žaludku“ a vrací přijatou energii;
**Feed volá `Eat` se skutečnými kg a energií mrtvoly** (`ConsumeCarcass`
nejdřív, pak `Eat` s ubranou hmotou); (2) **`PotrebyModule.SatisfyNeed(tick, Hunger, points)`**
(šev používaný `StepEatDrink` pro Eat) se pro druh s `vyziva` překládá na
přidání `points · C / 50` kJ do žaludku (Food nemá v datech světa hmotu ani
energii). Tím se **sjednotí `StepEatDrink`, `SatisfyNeed` a `Eat`** a
nevzniká žádná paralelní cesta; nový veřejný `Ingest` z revizí 2 a 3 odpadá.

Rychlost příjmu se řídí výslovně třemi režimy, které se nesmí míchat:

- **5A (mezistav bez žaludku):** Feed i Eat jedou v bodech za herní hodinu
  z `ActivitiesConfiguration` (`FeedEffectPointsPerGameHour`,
  `EatEffectPointsPerGameHour`) přes `SatisfyNeed`; hmota mrtvoly se
  dopočítá přes `HungerPointsPerKg = e · 10 · g / E` podle
  RULE.M03.EatConversion (9.1 bod 4). `IntakeRateKJPerHour` se v 5A nečte.
- **5B, druh s `vyziva`:** rychlost žraní je povinné datum druhu
  `SpeciesNutrition.IntakeRateKJPerHour` v kJ za herní hodinu (R5-50 A se
  S-03). Krok Feed: požadovaná energie
  `min(IntakeRateKJPerHour · Δ / 600, volné místo žaludku v kJ)`, z ní
  `kg = kJ / (e · 10)` pro energii mrtvoly `e` (při `e = 0` viz 6.1),
  `ConsumeCarcass(kg)` a `Eat(tick, e, skutečná hmota)`. Krok Eat: stejná
  rychlost v kJ za hodinu, přepočtená na body žaludku
  (`kJ / (C / 50)`) pro šev `SatisfyNeed`, omezená volným místem; krok Eat
  se tedy v 5B **mění** (čte rychlost druhu), věta „krok Eat beze změny“
  ze starších revizí neplatí. Body za hodinu z konfigurace se u druhu
  s `vyziva` pro příjem nečtou (osud jejich validace řeší 7.1).
- **5B, druh bez `vyziva`:** žaludek nemá, Eat i Feed jedou dál v bodech
  za herní hodinu z `ActivitiesConfiguration` přes legacy `SatisfyNeed`
  a hmota mrtvoly se dopočítá jako v 5A. Takový druh ale nesmí mít
  prováděný Feed bez `IVyziva` (validace R5-12, 5.1 a 9.2), takže režim
  bez `vyziva` se v praxi týká Eat; Feed bez `vyziva` validace odmítne.

**kg na bod žaludku** = `C / 50 / (e_potravy · 10)` (informativně
`HungerPointsPerKg(e) = e · 10 / (C / 50)` bodů žaludku na kg, jen 5B
s `vyziva`; v 5A platí převod přes EatConversion výše).

**Konce:** Feed: hlad 0 (`Sated`), mrtvola vyčerpána (`CarcassDepleted`), žaludek plný (`StomachFull`). Eat: hlad 0 (důvod None jako dnes), žaludek plný (`StomachFull`). **Důsledek násobicího tvaru (OVĚŘENO, 21.2):** hlad 0 = plný žaludek, takže `Sated` a `StomachFull` nastávají současně a platí `Sated` (pořadí kontrol); vlk z hladu 100 skončí `Sated` po 1 082 tikách a 9,42 kg masa (aditivní tvar končil `StomachFull` při hladu 48,7). Příznak `ActivityDefinition.RequiresStomachSpace` (Hunt, Eat, Feed): nový kandidát (původ Fresh nebo Deferred) vyžaduje volné místo ≥ `StomachResumeFraction · 50` bodů (R5-38), běžící záměr (původ `Current`) jen volné místo > 0; důvod vyřazení `RejectionReason.StomachFull` (návrh).

**Hladovění:** při `B = 0` a `S = 0` platí `IsStarving(tick)` (příznak, bez postihu); neuhrazená energie se jen eviduje. Směr pro řez se zdravím (Jan 14. 12. 2026, 09:50): zásoby v řádu dnů, při 0 smrt, předtím postupné příznaky podvýživy; v řezu 5 se neimplementuje (3.1 bod 38, sekce 8). **Postihy a smrt se v řezu 5 nezavádějí** (3.1 bod 25; otevřený bod pro řez 6 a M12, sekce 8 a 20.6). Pro druhy s `vyziva` je **kritické pásmo hladu vypnuté** (Jan 14. 12. 2026, R5-39, 3.1 bod 30): `RULE.M03.CriticalEffect` (poloviční regenerace únavy ve spánku, +2 únavy za den po 14 dnech) i čítač `hunger_critical_hours` (`TrackHungerCriticalHours`) se pro ně nepoužijí; P-05 tím odpadá. Druhy bez `vyziva` beze změny.

**Čísla:** data druhů, zdroje a rozdíl proti M03 v 20.2, výsledky prototypu v 20.3. Příklad (OVĚŘENO, 22.3): z plného žaludku a plného zásobníku vlk dosáhne hladu 50 za 64,8 h a hladu 100 za 184,8 h; laň (D2) za 22,6 h a 142,6 h; zajíc (rezerva 3 dny) za 2,1 h a **74,2 h**; člověk za 14,4 h a 134,4 h. Doplnění prázdné rezervy při stále plném žaludku trvá `d / (f − 1)` dní: laň 67 dní (`T` 21 h; 15 dní při 17 h; při 25 h nikdy, `f` 0,90), zajíc 5,0 dne, vlk 2,9, člověk 2,7.

**Rychlost žraní (R5-50 A včetně S-03, **ROZHODNUTO Janem 14. 12. 2026, 10:21**; Jan 14. 12. 2026, 3.1 bod 37):** žraní má rychlost **podle druhu**, jako datum druhu `SpeciesNutrition.IntakeRateKJPerHour` (kJ potravy za herní hodinu; **povinné pro každý druh s `vyziva`**, druh s `vyziva` bez rychlosti se odmítne při sestavení, S-03). Příjem za krok je `rychlost · Δt` oříznutý volným místem žaludku (kg se dopočítá z energie potravy: u masa 502 kJ/100 g je 26 406 kJ/h asi 5,3 kg/h). Rychlost se uplatní v `StepEatDrink` (jen Eat) a `StepFeed` místo globálních bodů za hodinu z `ActivitiesConfiguration` (ty zůstanou pro druhy bez `vyziva` a pro 5A); přesné tři režimy příjmu jsou výše v odstavci Příjem. **Validace (výjimka při sestavení):** rychlost > `C / T` (jinak by žaludek nešel naplnit nad průtok trávení); **varování v datech:** rychlost < 2 · `C / T`. Hodnoty 22.4. **Upřesnění S-04 (upřesnění návrhu v souladu s rozhodnutím):** horní mez rychlosti je jen **varování v datech**, nikdy výjimka (varování, když odvozený práh obnovy je větší než 0,9, R5-49; PRACOVNÍ, hodnota meze se kalibruje); odvozený práh obnovy se použije jen u Eat a Feed. **Upřesnění S-03 (přijato Janem 10:21):** pro druh s `vyziva` je rychlost povinná, nebo se validace počítá i z efektivní rychlosti (body za hodinu · `C` / 50); jinak by se vrátil problém sdíleného tempa (20 bodů za hodinu dá zajíci 114 kJ/h < jeho průtok 213 kJ/h).

**Skrytý pokles rezervy (R5-48; poznámka a příznak):** násobicí hlad je při plném žaludku vždy 0, i když zásobník klesá (laň při `T` 25 h má hlad v průměru 13, a přesto rezerva za 20 dní klesne na 61 %; laň po půstu při `T` 21 h má rezervu 45 % po 30 dnech a hlad průměr 13, OVĚŘENO 22.6). **Hlad tedy nesignalizuje dlouhodobý deficit.** Proto `IVyziva` vedle `IsStarving(tick)` čte `EnergyStoreFraction(tick)` definovanou jako `B / Bref`, tedy podíl vůči referenci deficitu (dolní mezi optima, bez dat vůči startovací rezervě); hodnota 1 znamená rezervu na dolní mezi optima, větší než 1 nad ní, bez horního stropu. Jmenovatel není `EnergyStoreMaxDays` ani start, když je dolní mez zadaná; test s dolní mezí odlišnou od startu to ověří a `IsReserveDeclining(tick)` (NÁVRH: `B` je menší než před 24 herními hodinami; do stavu přibudou `energy_store_day_ago_kj` a `energy_store_day_ago_tick` obnovené líně nejvýše jednou za 24 h; práh pokles > 0, PRACOVNÍ). Příznak v řezu 5 nic nemění (žádný postih); je podkladem pro řez se zdravím (sekce 8). **Test:** laň při `T` 25 h 20 dní na pastvě: příznak svítí a hlad zůstane pod 25; laň při `T` 21 h a 17 h z plného stavu: příznak nesvítí; po půstu rezerva roste a příznak nesvítí; data s `f < 1` dají varování.

**Vztah k `RULE.M03.EatConversion` a `hunger_time_multiplier`:** pro druhy s `vyziva` hlad neroste podle `g` ani neklesá podle `EatConversion`, plyne ze stavu `S` a `B`; 5A je mezistav bez žaludku (Feed přes `EatConversion`). Osud `hunger_time_multiplier` a `reference_hunger_hours` je R5-39.

**Vazba `potreby` a `vyziva` (opravná revize před 5B, OVĚŘENO v kódu):**
konstruktory na sebe nesmí čekat navzájem, proto je pořadí pevné:
nejdřív `PotrebyModule` (atributy, `hunger:`), potom `VyzivaModule`
(druh, `needs`, případný stav). Konstruktor `potreby` se nemění a
`vyziva` nezná. Konstruktor `VyzivaModule` se sám připojí jako zdroj
hladu: `needs` musí být `PotrebyModule`, jinak konstrukce selže
výjimkou (jiná implementace `IPotreby` by hlad nikdy nesynchronizovala
a chyba by byla tichá). Připojení je vnitřní (`internal` rozhraní
`IHungerSource` implementované `VyzivaModule` a `internal` metoda
`PotrebyModule`, 0 nových veřejných typů) a smí proběhnout jen jednou;
druhý `VyzivaModule` nad týmiž `potreby` selže. Tím je vazba hotová i
v rigech bez fasády, nejen přes `OrganismFacade.Compose`.

**Validace téže instance ve fasádě:** `OrganismFacade.Compose` už dnes
ověřuje `nutrition.Needs` proti modulu `potreby` v sadě a
`decision.Needs` stejně (OVĚŘENO). V 5B přibude: je-li v sadě `vyziva`,
musí být zdrojem hladu připojeným k `potreby` právě ona; je-li
`IVyziva` předaná rozhodování nebo činnostem (vnitřní přístup přes
konkrétní `DecisionModule` a `ActivitiesModule`), musí to být tatáž
instance jako `vyziva` v sadě. Neshoda je `ComposeException`
s `ComposeError.ModuleMismatch`, jako ostatní shody instancí.

**Okamžik seedu:** seed ze `hunger:` (R5-42) proběhne v konstruktoru
`VyzivaModule` při připojení, z hodnoty `potreby.Hunger` v tom okamžiku
a s `digestion_updated_tick = potreby.LastUpdateTick`. Proto se
`VyzivaModule` konstruuje hned po `potreby`, před prvním posunem času;
seed z hladu, který už mezitím legacy cestou vyrostl, by smíchal dva
modely. Je-li zadaný explicitní stav (5.4), seed se neprovádí; stav
s tikem starším než `potreby.LastUpdateTick` se při připojení líně
dopočte na `LastUpdateTick` a hlad se synchronizuje, stav s tikem
v budoucnosti konstrukce odmítne. Mapování seedu s `Bref`:
`hunger ≤ 50`: `B = Bref` a `S = C · (1 − hunger / 50)`;
`hunger > 50`: `S = 0` a `B = Bref · (1 − (hunger − 50) / 50)`, tedy
inverze vzorce hladu; bez dolní meze je `Bref` start a čísla se nemění.

**Synchronizační bod tiku a ke kterému tiku se hlad čte:** jediné místo,
kde se hlad v `potreby` mění časem, je `AdvanceTo(tick)` (volají ho
`Update`, `ReportActivity`, `SatisfyNeed` a ostatní operace s tikem,
OVĚŘENO). S připojeným zdrojem `AdvanceTo` přeskočí legacy růst hladu
i sledování kritického pásma a na konci nastaví
`_hunger = zdroj.Hunger(tick)`, čímž se trávení líně dopočte přesně
k tomuto tiku. Čtení bez tiku (`IPotreby.Hunger`, `GetUrgency`,
`HungerLevel`) vrací hodnotu synchronizovanou k `LastUpdateTick`, ne
k libovolnému „teď“; kdo rozhoduje v tiku `t`, musí před čtením posunout
potřeby na `t` (`Needs.Update(t)` nebo operace s tikem `t`), stejně
jako dnes u legacy růstu. Kdo potřebuje hlad přesně k tiku bez posunu
potřeb, čte `IVyziva.Hunger(tick)`. Příjem hlad synchronizuje hned:
`SatisfyNeed(tick, Hunger, points)` nejdřív `AdvanceTo(tick)`, pak
přidá body do žaludku (oříznuté volným místem, plný žaludek přijme 0
bez výjimky) a znovu nastaví `_hunger` ze zdroje k témuž tiku;
`IVyziva.Eat` po přidání do žaludku synchronizuje stejně, voda v jídle
jde dál přes `SatisfyNeed(Thirst)`. Kritické pásmo: při připojení se
čítače kritického hladu vynulují a s připojeným zdrojem se
`TrackHungerCriticalHours` ani `HungerSleepFactor` nepoužijí (R5-39),
`hunger_critical_hours` zůstává 0.

**Skrytá hrana jako výjimka:** deklarovaný graf modulů má hranu
`vyziva → potreby` (povinná) a hrany `rozhodovani → vyziva` a
`cinnosti → vyziva` (volitelné, 5.1). Zpětná čtecí hrana
`potreby → vyziva` v deklaraci **není a nesmí být**: `ModuleGraph`
počítá i přítomné volitelné hrany a sestavení by odmítl jako cyklus.
Je to vědomá výjimka z pravidla „závislost je deklarovaná“, zdůvodněná
tím, že hlad je odvozený signál a pořadí výpočtu neurčuje graf, ale
`AdvanceTo`. Výjimka se zapíše do XML dokumentace obou modulů, do
ZASADY_API a jako DEV záznam (sekce 11); test ověří, že sestava
s `potreby` a `vyziva` projde `Compose` bez cyklu a že hlad po posunu
času odpovídá žaludku a zásobníku, ne legacy růstu.

**Co zůstává otevřené:** kapacity, doby a zásobník jsou pracovní hodnoty;
rozhodnutí R5-31 až R5-43 jsou rozhodnutá (sekce 15).
### 5.8 Pach mrtvoly: pouze data v řezu 5 (Jan 14. 12. 2026)

**Rozhodnuto (záměr):** mrtvola má pachovou stopu, jejíž výstupní rádius roste se
stářím mrtvoly. **Rozhodnuto:** hledání zdrojů touláním a smysly s pamětí míst přijde až po
řezu 6, do té doby platí vševědoucí zkratka přes svět, i pro mrtvolu. Pach se proto
v řezu 5 **nepoužívá k hledání**.

**Ověřeno v kódu:** `IWorldQuery.TryGetNearestResource(kind, x, z, out info)` nemá dosah
vnímání ani pozorovatele; používá ho sestavování kandidátů
(`DecisionModule.Assembly.cs` ř. 297) a kroky Eat, Drink i Feed. M04 už má pravidlo
`StimulusRules.EffectiveSmellRadius = SmellInputRadiusM pozorovatele + SmellOutputRadiusM cíle`
(bez větru, M04-1 B) a `SpeciesPerception.SmellOutputRadiusM` (laň 10 m, vlk 10 m);
vlk má vstup čichu 120 m.

**Co řez 5 dělá (jen data):**

- `WorldResourceInfo.SmellOutputRadiusM` (`{ get; init; }`, konečné ≥ 0, výchozí 0; Food a Water 0).
- Svět (stub) drží tik vzniku mrtvoly a při dotazu vrátí `min(strop, počátek + růst · stáří v herních hodinách)`, kde stáří je `CurrentTick − tik vzniku` podle mechanismu „teď“ stubu z 5.1 (dotaz tik nenese); čistá aritmetika, bez alokace. Stáří žije ve světě, organismus ho nezná. Test růstu proto posouvá `SetTick`, ne čeká na kroky organismu.
- PAR M14 (`code=none`, žije ve světě; kontrola_shody je nekontroluje), PRACOVNÍ hodnoty, ne rozhodnutí: `PAR.M14.carcass_smell_start_m` 10 m (jako výstup pachu živé laně), `PAR.M14.carcass_smell_growth_m_per_game_hour` 5 m, `PAR.M14.carcass_smell_max_m` 150 m (strop za 28 herních hodin, před koncem doby trvání 48 h). Průběh růstu a hodnoty: R5-22.
- Organismus (rozhodování, činnosti) pole **nečte**; použití přijde s hledáním po řezu 6 (sekce 8). Pole není mrtvé v testech: stub ho plní a testy ověřují validaci a růst.
- Testy: validace `init` (NaN, nekonečno, záporné); stub vrací počátek při stáří 0, lineární růst a strop; Food a Water mají 0; **regresní test zkratky:** vlk najde Feed na mrtvolu daleko za jakýmkoli dosahem čichu (např. 500 m), protože hledání zkratkou je dočasně rozhodnuté. 0 B: stub čte pole bez alokace, organismus se nemění.

## 6. WF.Feed: stavy, přechody a sémantika

### 6.1 Tabulka přechodů (X8, beze změny id)

| Krok | Typ | Sémantika v řezu 5 | Přechod |
|---|---|---|---|
| ST.Feed.Start | start | vstup záměru; řetězí hned | TR.Feed.01 → GoToCarcass |
| ST.Feed.GoToCarcass | step | přesun `TravelMode` k mrtvole; dorazení v `ArrivalToleranceM`; při přesunu kontrola, že nějaká mrtvola existuje, při dorazení převalidování podle `ResourceId` (vzor Eat) | TR.Feed.02 → Feeding |
| ST.Feed.Feeding | step | každý tik s `delta > 0`, jednotky podle režimu z 5.7: **5A (bez žaludku):** `p = min(FeedEffectPointsPerGameHour · delta / 600, hlad)`, hmota `p / HungerPointsPerKg` s `HungerPointsPerKg = e · 10 · g / E` (EatConversion), `ConsumeCarcass` a teprve ze skutečně odebrané hmoty `Needs.SatisfyNeed` o `skutečná hmota · HungerPointsPerKg` bodů. **5B s `vyziva` (model 5.7, R5-50):** požadovaná energie `min(IntakeRateKJPerHour · delta / 600, volné místo žaludku v kJ)`; `kg = kJ / (e · 10)`; `ConsumeCarcass(kg)`; `Eat(tick, e, skutečná hmota)` (žaludek vzroste o energii snědené hmoty). `FeedEffectPointsPerGameHour` se v tomto režimu nečte. **5B bez `vyziva`:** jako 5A, ale prováděný Feed bez `IVyziva` validace R5-12 odmítá, takže režim je jen obrana kontraktu. Energie `e` z téhož dotazu `TryGetNearestResource`, který v tomto kroku prošel `SourceValid` (K-13); únava `ActivityKind.Walk` s `FeedingActivityLevel` | TR.Feed.03 → Done |
| ST.Feed.Done | end | `NotifyEvent(WorkflowCompleted)` s důvodem `Sated`, `CarcassDepleted` nebo `StomachFull` | návrat do M06 |

Konec v kroku Feeding, **v tomto pořadí** (první splněná podmínka):

1. hlad ≤ 0 po účinku tohoto tiku → TR.Feed.03, `Sated` (R5-08 A; díky R5-15 C dosažitelné, OVĚŘENO);
2. po spotřebě mrtvola už není `Available`, nebo její zbývající hmota je 0 → TR.Feed.03, `CarcassDepleted`; snědená část se započte (hmota i hlad). Platí i při **přesné rovnosti** požadované a zbývající hmoty: `ConsumeCarcass` vrátí celou zbývající hmotu, mrtvola se vyčerpá v témže kroku a konec je `CarcassDepleted`, ne další krok s nulovou spotřebou. Stejně když `ConsumeCarcass` vrátí méně, než krok požadoval, protože mrtvola mezitím došla;
3. (od fáze 5B) volné místo žaludku ≤ 0 → TR.Feed.03, `StomachFull` (R5-09 B). **Souběh hladu 0 a plného žaludku v témže tiku** je v násobicím tvaru pravidlo (hlad 0 = plný žaludek, R5-32): platí pořadí, tedy `Sated` (bod 1 před bodem 3); `StomachFull` zůstává pro žaludek předplněný jiným jídlem a jako pojistka (OVĚŘENO, 21.2). Test kontroluje `CompletionReason`, ne jen stav (M-05, M-08);
4. jinak krmení pokračuje.

Hmota a žaludek se vždy berou z téže skutečné snědené hmoty: svět odebere `kg`, žaludek přijme energii `kg · e · 10` kJ (test: součet snědeného vlky ≤ výchozí hmota, obsah žaludku vzrostl přesně o tuto energii).

Mrtvola zmizí **před dorazením** (doba trvání, jiný tvor ji dojedl) → ztráta
cíle `NotifyEvent(TargetLost)` jako u Eat (výstup TR.Prehled.20), bez TR.Feed.03.
Přerušení L1, L2 nebo jiným záměrem L3 jde stávající cestou rozhodování,
mrtvola zůstává (RULE.M14.CarcassPersists). Kolaps: jako Eat, bez pokroku
a bez spotřeby. `PlannedTicks` Feed = 0 (bez plánované délky).

Tiché smyčky nevznikají: Feeding je krokový stav, který se opakuje bez
přechodu; za jedno krmení se zapíší nejvýše 3 přechody a 1 událost konce.

### 6.2 Změna kroku ST.Hunt.ulovek (WF.Hunt)

Nové pořadí v `CompleteHuntCaught`: zastavit pohyb lovu; outcome `Caught`;
`carcassAccess.TryReportKill(tick, preyId, out _)` (výsledek `false` se
**neloguje žádným novým záznamem**: úlovek platí, `Caught` se zapíše jako
dnes a nepřítomnost mrtvoly je vidět v následujícím přepočtu jako
chybějící zdroj pro Feed; nový druh záznamu logu by měnil formát i hash
bez nové informace pro rozhodování); **bez**
`SetHuntPauseUntil`; komentář `TODO(řez 5)` smazat; `NotifyEvent(WorkflowCompleted, Caught)`.
Ohlášení musí proběhnout **před** `NotifyEvent`, protože ten hned přepočítá záměr
a mrtvola musí v tom přepočtu existovat (R5-03). Hlad se úlovkem dál nemění.
TR.Hunt.52 (uloveni → ulovek) a id kroků se nemění.

### 6.3 Vrstvy a hraniční stavy

- **L1 nad krmením:** útěk přeruší Feed, odložený záměr se ruší (OPEN.14 B);
  po útěku nové rozhodnutí, mrtvola dál existuje, Feed může znovu vyhrát.
- **L2 nad krmením:** vynucený Rest přeruší Feed a odloží ho (INT.11); po Restu
  se vrátí jako kandidát s původem Deferred, mrtvola se převaliduje.
- **L3:** Feed není držený; žízeň nebo jiná činnost ho může vystřídat přes
  závazek a hysterezi (krmení je přerušitelné, rozhodnuto).
- **Nehladový tvor** (hlad 0): Feed nemá splněný spouštěč, mrtvola zůstává
  (SCN.WD.11 „když vlk není hladový, krmení se nekoná“).
- **Dva krmící** (R5-07 A): oba mají Feed na tutéž mrtvolu, svět dělí hmotu
  v pořadí volání, součet snědeného ≤ výchozí hmota.
- **Dva lovci, jedna kořist ve stejném tiku:** první `TryReportKill` vytvoří mrtvolu. Druhý lovec úlovek nedostane: `StepHunt` čte `TryGetEntity` a úlovek hned ohlašuje bez mezikroku, takže druhý už kořist ve světě nevidí, vyhodnotí ji jako ztrátu a vzdá se podle R4-09 (OVĚŘENO čtením `ActivitiesModule.StepHunt` ř. 704 až 745; kontrola plánu, K-05). `false` z `TryReportKill` je jen obrana kontraktu a testuje se přímo na stubu; mrtvolu druhý vlk vidí jako zdroj Feed (pauza po vzdání krmení neblokuje).
- **Jiný lovec téže kořisti** ji ztratí ze světa a vzdá se podle R4-09
  s pauzou 3 000 tiků; krmení pauza neblokuje (O5-03).
- **Hunt bez krmení v konfiguraci:** bez pauzy by lovec zabíjel opakovaně, hlad
  by neklesal. Proto validace složení (R5-12 A).
- **Ohlášení usmrcení bez služby světa:** validace R5-12 to vylučuje při
  konstrukci; za běhu se neřeší.
- **Mrtvola s `EnergyKJPer100g` 0:** hmota ubývá, hlad ne; dovoleno (data světa),
  krmení skončí vyčerpáním. Test.

- **Plný zásobník (R5-25 A, R5-29):** kandidáty s `RequiresStomachSpace` (Hunt, Eat, Feed) vyřadí důvod `StomachFull`, dokud volné místo nedosáhne `StomachResumeFraction · 50` bodů; běžící záměr se vyřadí jen při volném místu 0. Hladový tvor s plným žaludkem zvolí jinou činnost (Idle, Drink, Rest). Rozlišení běžícího záměru **podle původu kandidáta (`CandidateOrigin.Current`), ne podle `validateTarget`**: v prototypu cesta čerstvých kandidátů Hunt volá `ExistingIntentOption` s `validateTarget = false`, takže rozlišení podle `validateTarget` nic neblokovalo (OVĚŘENO, N-04); čerstvý kandidát shodný s běžícím záměrem se později přeznačí na `Current`, proto se i jeho přípustnost musí posoudit jako běžící. Test.
- **Pach mrtvoly** nemění přípustnost ani výběr Feed (sekce 5.8): mrtvolu najde zkratka světa.

### 6.4 Determinismus, alokace a výkon

- Žádné `System.Random`, žádné LINQ ani řetězcové operace v kroku krmení;
  id mrtvoly je řetězec ze světa uložený v cíli záměru, porovnává se ordinálně.
- Ustálený krok Feeding (velká mrtvola, hlad vysoký): **0 B** se sinkem i bez
  něj přes sdílené `AllocationProbe.Measure` (mini řez 4B), test ověří, že měřený
  krok je opravdu `ST.Feed.Feeding` téhož záměru a hmota opravdu ubývá.
- Výkon: tik 1 000 krmících entit (rozhodnutí v kadenci a krok) pod 2,5 ms;
  stávající výkonové testy lovu a Restu beze změny limitu.
- Trávení líně, jen aritmetika nad dvěma čísly (obsah, tik); příjem do žaludku (`Eat`) bez alokací (ODHAD, ověřit 0 B v 5B).
- Stub světa: `ConsumeCarcass` a `TryGetNearestResource` bez alokací (indexovaný
  průchod, úprava položky na místě).

## 7. Konfigurace a PAR

### 7.1 Nové a změněné parametry

| Parametr | Kde | Typ | Výchozí | Validace | Původ |
|---|---|---|---|---|---|
| `FeedEffectPointsPerGameHour` | `ActivitiesConfiguration` (na konec konstruktoru) | double | 0 | konečné ≥ 0; > 0, když se Feed provádí **v režimu bodů za hodinu** (5A a druh bez `vyziva`); v 5B s `vyziva` se nečte a smí být 0 (viz níže) | R5-04 B; hodnota PRACOVNÍ |
| `ContinuationCostFactor` | `ActivityDefinition` (volitelný parametr konstruktoru) | double | 1 (Feed a Eat 0 v katalogu) | konečné, 0 až 1; `default(ActivityDefinition)` se při čtení normalizuje na 1 (5.6) | R5-15 C, R5-24 A, R5-37 A (Jan 14. 12. 2026) |
| `RequiresStomachSpace` | `ActivityDefinition` (volitelný parametr konstruktoru) | bool | false (Hunt, Eat, Feed true) | | R5-25 A (Jan 14. 12. 2026) |
| `NeedCurve` (`ResponseCurve`: `Kind`, `Exponent`, `Midpoint`, `Steepness`) | `ActivityDefinition` (5K, volitelný) | struct | lineární identita | `Power`: exponent konečný > 0; `Logistic`: střed 0 až 1, strmost konečná > 0 | Jan 14. 12. 2026 (3.1 bod 32), 21.4 |
| `StomachResumeFraction` | `DecisionParameters` (`DecisionTrace.cs`, OVĚŘENO) | double | 0,25 | konečné, 0 až 1 | R5-29, PRACOVNÍ |
| `StomachEmptyingHours` (`T`) | `SpeciesNutrition` (nový volitelný parametr konstruktoru na konci) | double | bez výchozí (datum druhu) | konečné > 0; **bez tvrdé kontroly `f`** (R5-48): odvozené `IntakeFlowRatio = 24 · b / T` jen jako varování v datech při `f < 1` | hodnoty 22.2: člověk a laň se zdrojem, vlk, zajíc, skřet PRACOVNÍ |
| `IntakeRateKJPerHour` | `SpeciesNutrition` (nový parametr konstruktoru na konci; **povinný pro druh s `vyziva`**, R5-50 A se S-03, Jan 10:21) | double | bez výchozí (datum druhu; druh s `vyziva` bez hodnoty je chyba sestavení; body za hodinu z konfigurace jen pro druhy bez `vyziva` a pro 5A) | konečné > 0 a **> `C / T`** (výjimka); varování < 2 · `C / T` | vlk 26 406, laň 10 152, člověk 3 156, skřet 2 736, zajíc 684 kJ/h (PRACOVNÍ, 22.4) |
| `MinMealHours` (R5-49) | `DecisionParameters` (`DecisionTrace.cs`) | double | 0,25 (PRACOVNÍ) | konečné ≥ 0; odvozený práh obnovy `max(StomachResumeFraction, MinMealHours · (v − r) / C)` oříznutý na 1 | R5-49 A (Jan 14. 12. 2026, 10:21); práh jen pro Eat a Feed (S-04) |
| `EnergyStoreDays` (`d`, startovací rezerva) | `SpeciesNutrition` (nový parametr na konci; fakticky povinný pro druh s `vyziva`, 7.1 níže) | double | bez výchozí (datum druhu: vlk, člověk, skřet, laň 5, zajíc 3) | konečné > 0 | Jan 14. 12. 2026 (bod 23, upřesněno bodem 34), R5-34, R5-52 b A |
| `EnergyStoreMinDays` (dolní mez optima) | `SpeciesNutrition` (nový volitelný parametr na konci) | double | bez výchozí; bez zadání platí `EnergyStoreDays` | konečné > 0 a ≤ `EnergyStoreMaxDays`, je-li zadaná; smí být nad i pod startem | R5-52 a A a c A (Jan 10:21); `Bref = E · EnergyStoreMinDays` |
| `EnergyStoreMaxDays` (horní mez optima) | `SpeciesNutrition` (nový volitelný parametr na konci) | double | bez výchozí | konečné > 0 a ≥ `EnergyStoreMinDays`, je-li zadaná; v řezu 5 se nikde nečte, jen datum a PAR M03 | R5-52 c A a d A (Jan 10:21); postihy obezity až zdravotní řez |
| `StomachCapacityKJ` | `SpeciesNutrition` (**existuje**, dosud nepoužité pole) | double | beze změny deklarace | beze změny | mění se hodnoty na `E · b` (20.2, R5-35) a pole se začne číst |

Řádky PAR (kontrola_shody je vyžaduje, jinak skript selže; parametr a řádek v jednom commitu; `default=` se bere z `codeval=`, N-11). Počet řádků PAR M06 se zvýší ze 41 na **49** (tři nové M06, N-07, čtyři pro křivku odezvy 5K, 21.4, a jeden `min_meal_hours` pro R5-49 A rozhodnuté 10:21; ODHAD: jak skript páruje `codeval` u výčtu a struktury, ověří 5K); tabulka přechodů z 50 na 53, graf vlka z 33 na 36, self-test z 14 na 15 mutací:

- nový: `PAR.M06.feed_effect_points_per_game_hour | unit=body hladu za herni hodinu | default=0 | range=0 az neomezene, nad 0 kdyz se Feed provadi | status=pracovni | src=Jan 2026-12-14 R5-04 (jako Eat); referencni vlk 30 je pracovni | code=ActivitiesConfiguration.cs:FeedEffectPointsPerGameHour`
- nový: `PAR.M06.continuation_cost_factor | unit=podil 0 az 1 | default=1 | codeval=1 | range=0 az 1 (Feed a Eat maji v katalogu 0, ostatni cinnosti 1) | status=rozhodnuto | src=Jan 2026-12-14 R5-15 C, R5-24 A, R5-37 A | code=ActivityDefinition.cs:ContinuationCostFactor`
- nový: `PAR.M06.stomach_resume_fraction | unit=podil 0 az 1 | default=0.25 | range=0 az 1 | status=pracovni | src=plan rezu 5 R5-29 | code=DecisionTrace.cs:StomachResumeFraction`
- nové (5K, 21.4): `PAR.M06.need_curve_kind` (default=Linear), `PAR.M06.need_curve_exponent` (default=1), `PAR.M06.need_curve_midpoint` (default=0.5), `PAR.M06.need_curve_steepness` (default=10); `unit=bez jednotky`, `status=pracovni`, `src=Jan 2026-12-14 krivky odezvy`, `code=ResponseCurve.cs:Kind`, `ResponseCurve.cs:Exponent`, `:Midpoint`, `:Steepness` (skript vyžaduje tvar `Soubor.cs:Člen` a najde výchozí hodnotu jako `parametr = hodnota` nebo `Člen { get; init; } = hodnota;`; výčet psát `default=Linear` s velkým L, skript rozlišuje velikost písmen, Q-04); výchozí křivka katalogu je lineární, ostatní hodnoty platí jen pro `Power` a `Logistic`.
- ~~`PAR.M03.stomach_flow_min_ratio`~~ **zrušeno** (R5-48: žádná tvrdá kontrola `f`). Nových řádků PAR M03 je **pět**: `PAR.M03.stomach_emptying_hours`, `PAR.M03.energy_store_days` (start, per druh, vlk 5, člověk 5, skřet 5, laň 5, zajíc 3), `PAR.M03.intake_rate_kj_per_hour` (per druh, 22.4), `PAR.M03.energy_store_min_days` a `PAR.M03.energy_store_max_days` (R5-52 c A, rozsah optima jen jako data), vše `status=pracovni`, `src=Jan 2026-12-14, Willage-source `9`. K tomu jeden upravený řádek `PAR.M03.stomach_capacity` níže, celkem tedy 5 nových a 1 upravený.
- nový M06 (R5-49 A, Jan 14. 12. 2026, 10:21): `PAR.M06.min_meal_hours | unit=herni hodina | default=0.25 | range=0 az neomezene | status=pracovni | src=plan rezu 5 R5-49 | code=DecisionTrace.cs:MinMealHours` (M06 pak 49 řádků místo 48).
- upravit: `PAR.M03.stomach_capacity` (ř. 94, **existující řádek zůstává**): nové hodnoty (20.2), `src` „zásobník trávení v řezu 5 M06, Jan 14. 12. 2026; kapacita = `DailyEnergyNeedKJ` krát dny druhu, Willage-source“, status pracovni; upravit věty v M03 ř. 5 a 28; přidat pět nových řádků M03 podle předchozího bodu a `RULE.M03.StomachEnergyStore` (žaludek, trávení, zásobník, signál hladu, bez smrti vyhladověním; pravidla 21 až 26 rozhodnuto, tvar signálu NÁVRH). `RULE.M03.EatConversion` se pro druhy s `vyziva` překonává (R5-39). **Ověřit na začátku 5B, zda `kontrola_shody.py` počítá řádky PAR M03** (ODHAD: počítá jen M06).
- upravit poznámku k `PAR.M06.hunt_pause_s` (ř. 123): pauza po úlovku **odstraněna v řezu 5** (DEV.128 vyřešeno), pauza platí jen po vzdání honu.
- `PAR.M06.feeding_activity_level`: src doplnit „platí i pro krmení z mrtvoly“.
- Rychlost trávení a kapacity jsou data druhu (`SpeciesNutrition`), ne globální PAR M06; globální násobek trávení (R5-27) odpadá.
- **Fakticky povinná pole `SpeciesNutrition` (opravná revize):** nová pole
  `StomachEmptyingHours`, `EnergyStoreDays` a `IntakeRateKJPerHour` jsou
  v konstruktoru `SpeciesNutrition` volitelná (nullable, na konci), aby
  se nerozbila stávající data druhů bez žaludku, ale pro druh s `vyziva`
  jsou povinná a **vynutí je konstruktor `VyzivaModule`**: chybí-li
  kterékoli z nich, konstrukce selže výjimkou se jménem chybějícího pole.
  Včetně `StomachEmptyingHours`: bez něj nejde spočítat průtok `r = C / T`
  ani validace rychlosti žraní. `EnergyStoreMinDays` a
  `EnergyStoreMaxDays` povinné nejsou (bez dolní meze platí start, horní
  mez je jen datum). `SpeciesNutrition` sám validuje každé zadané pole
  (konečné > 0, dolní mez ≤ horní mez); vztah rychlosti a průtoku
  (`IntakeRateKJPerHour > C / T`) validuje až `VyzivaModule`, protože
  teprve tam je jisté, že druh žaludek používá. `IntakeFlowRatio` je
  odvozené a při chybějícím `StomachEmptyingHours` vrací `null`, ne NaN.
  Test: druh bez každého z trojice polí zvlášť `VyzivaModule` odmítne,
  `SpeciesNutrition` bez nich dál vznikne.
- **Body za hodinu po 5B (opravná revize, technické rozhodnutí):**
  `EatEffectPointsPerGameHour` a `FeedEffectPointsPerGameHour` se u druhu
  s `vyziva` pro příjem nečtou (rychlost je `IntakeRateKJPerHour`), takže
  jejich validace „> 0, když se činnost provádí“ se v 5B uvolní: při
  přítomné `IVyziva` smí být 0 a konfigurace se neodmítne. Důvod: povinná
  mrtvá hodnota by nutila každý rig udržovat číslo, které nic nedělá, a
  sváděla by k závěru, že řídí příjem. Bez `IVyziva` (a v 5A) validace
  > 0 dál platí beze změny. Uvolnění se týká jen validace v
  `ActivitiesModule` při sestavení, protože teprve tam je známá přítomnost
  `vyziva`; samotná `ActivitiesConfiguration` dál validuje konečné ≥ 0.
  Řádky PAR obou parametrů zůstávají, mění se jen poznámka o rozsahu
  platnosti. Test: druh s `vyziva`, prováděný Eat i Feed a obě hodnoty 0
  projde; bez `vyziva` tytéž hodnoty odmítne.

PAR M14 (`M14_korist.md` S5, skript je nekontroluje, `code=none`, žijí ve světě): `carcass_lifetime_s` podle R5-06; **nové (pach, sekce 5.8, R5-22):** `carcass_smell_start_m` 10, `carcass_smell_growth_m_per_game_hour` 5, `carcass_smell_max_m` 150, vše `status=pracovni`, `src=Jan 2026-12-14 (pach roste se stářím, záměr); hodnoty plan rezu 5`; `freshness_start`, `spoilage_rate` beze změny (OPEN.38 odloženo). Testovací data mrtvoly (hmota, energie) nejsou PAR.

### 7.2 Pracovní hodnoty (ODHAD, ne rozhodnutí)

- `FeedEffectPointsPerGameHour` referenčního vlka **30 bodů žaludku za herní hodinu** (PRACOVNÍ, bez zdroje; jako Drink vlka, jelen Eat 20): plný žaludek se naplní za 1,67 h, při kapacitě 44 010 kJ a 502 kJ / 100 g je to asi 5,3 kg masa za hodinu (ODHAD výpočtem; prototyp: z prázdného žaludku vlk snědl 9,4 kg za 1 082 tiků, OVĚŘENO). Reálná rychlost žraní není v datech Willage-source (NEMĚŘENO).
- Energie masa mrtvoly ve stubu **502 kJ na 100 g** (zdroj: `ZADANI_KOD_M03.md` ř. 287, „1 kg zvěřiny 502 kJ / 100 g = 5 020 kJ“).
- Jedlá hmota mrtvoly referenčního jelena ve stubu **60 kg** (laň 63 až 240 kg v `ReferenceCreatures.DeerAnatomy`). Podíl jedlé hmoty je **vymyšlený**: `PAR.M14.yield_mass_fraction` má ve specifikaci `default=neurceno`, 60 kg je jen pracovní testovací hodnota.
- Přepočet podle nového modelu (OVĚŘENO, 20.2): bod žaludku vlka = 880 kJ = 0,175 kg masa (502 kJ / 100 g), 1 kg masa = 5,7 bodu žaludku; mrtvola 60 kg = 301 200 kJ = 6,8 plného žaludku vlka.
- Žaludek a zásobník (PRACOVNÍ, 20.2): `StomachCapacityKJ` = `E · b` s `b` vlk 2,7, laň 0,94, zajíc **0,089**, člověk a skřet 0,6; `StomachEmptyingHours` vlk 24, laň **21** (citlivost 17 a 25), zajíc **1,335** (odvozeno z příjmu 1,6krát základ, nízká spolehlivost), člověk a skřet 5 (data D2, Jan 14. 12. 2026, Willage-source `9); `EnergyStoreDays` vlk, člověk, skřet, laň 5, zajíc **3**; `IntakeRateKJPerHour` vlk 26 406, laň 10 152, člověk 3 156, skřet 2 736, zajíc 684 (PRACOVNÍ, 22.4); `StomachResumeFraction` 0,25 (OVĚŘENO bez krátkých startů, 20.3).
- Doba trvání mrtvoly ve stubu podle R5-06 (návrh 28 800 tiků = 48 herních hodin).

## 8. Výslovně odloženo

- **R5-53: vzorec rezervy ze velikosti a Odolnosti a nesoulad velikostních tříd (Jan 14. 12. 2026, 10:21, odloženo do zdravotního řezu):** vzorec `max(1, (6 + bonus Odolnosti) · m)` (22.10.4). Velikostní třídy se neshodují: Jan uvádí zajíc A0, vlk A, laň nebo jelen B, pravidla DrD jelen C; repo počítá z rozměrů zajíc A, laň A a třída F v kódu chybí. V řezu 5 se nic z toho nemění (rezerva je datum druhu).

- **Boj a přerušení bojem** (řez 6, M11): `ST.Hunt.boj`/`boj_vysl` dál jen řetězí,
  TR.Hunt.46 (kořist uteče živá), `CombatStarted` nad krmením, zranění a péče
  o tělo, obnova po boji (OPEN.07). Řez 5 nesmí měnit sémantiku kroků lovu
  před `ulovek`; `TryReportKill` v řezu 6 zůstane v kroku `ulovek` (po
  vyhraném boji), takže řez 6 ho jen přesune za výsledek M11.
- **POSTIHY ZA HLADOVĚNÍ A SMRT VYHLADOVĚNÍM (otevřený bod pro řez 6 a modul zdraví; Jan 14. 12. 2026):** **Směr (Jan 14. 12. 2026, 09:50):** energetické zásoby jsou v řádu dnů (datum druhu); při dosažení 0 organismus umírá; předtím příznaky podvýživy (postupné postihy); řeší se později v řezu se zdravím, v řezu 5 se nic neimplementuje. Podkladem jsou `IsStarving(tick)`, `EnergyStoreFraction(tick)` a `IsReserveDeclining(tick)`. **Prahy rezervy (Jan 14. 12. 2026, 09:55):** ve zdravotním řezu dostane každý druh v datech **prahy energetické rezervy**: pod prahem začíná podvýživa, nad prahem obezita. **Rezerva nemá horní strop (Jan 14. 12. 2026, 09:57):** `EnergyStoreDays` je optimální (startovací) rezerva, ne strop; nad prahem obezity (datum druhu) přijdou postihy ve zdravotním řezu; v řezu 5 žádné postihy obezity. **Rozsah (Jan 09:59):** optimum je rozsah (dolní a horní mez ve dnech potřeby, datum druhu) a startovací hodnota; pod dolní mezí podvýživa, nad horní obezita, 0 smrt (PLAN_M06_REZ5.md, 22.10, R5-52). V řezu 5 hladovění (prázdný zásobník energie i žaludek, `IsStarving`) **nemá žádný postih a smrt vyhladověním se nezavádí** (rozhodnuto Janem 14. 12. 2026). V **řezu 6 (boj, zranění) nebo tam, kde vznikne zdraví (M12 `zdravi`, kde už je příčina smrti `hlad` v `RULE.M12.DeathCause`)** se **MUSÍ dořešit**: postihy za hladovění (slabost, ztráta síly a rychlosti, úbytek zdraví), případná smrt vyhladověním a vztah k existujícímu `RULE.M03.CriticalEffect` (únava v kritickém pásmu hladu). Nic z toho se v řezu 5 nenavrhuje ani neimplementuje. Stejný bod je zapsán jako otevřený v M12 `CHECKLIST.md`, M06 `CHECKLIST.md` a v `ROZHODNUTI.md`, část Otevřené body (20.6).
- **Moduly M12 `zdravi` (smrt) a M14 `korist` v organismu** (podle R5-02):
  `CreateCarcass`, `ConsumePart`, `GetCarcassState` jako operace světa; přechod na
  modul je samostatný krok, kontrakt `IWorldCarcassAccess` ho nepředjímá.
- **Kažení a čerstvost** (OPEN.38, `TickDecay`, `CarcassSpoiled`, v1=později); pach jako data viz 5.8, jeho vliv na kažení ne.
- **Kalibrace kapacit žaludku a zásobníku a rychlosti trávení** podle skutečných dat (R5-33 až R5-35, data D2; další dotaz DQ-3 v 22.9), **výdej energie podle aktivity** (R5-40), **Kleiber a Nagy pro druhy bez dat** (R5-41), kg v žaludku (R5-36).
- **Dieta** u Feed i Eat (odklad Jana z řezu 2).
- **Sdílení, spory a hierarchie u mrtvoly, smečka** (OPEN.01, po v1); v1 jen
  nezávislí osamělí vlci bez výlučnosti (R5-07).
- **Hledání zdrojů touláním a smysly + paměť míst, po řezu 6, rozhodnuto Janem 14. 12. 2026.** Zdroje se mají hledat touláním a smysly (zrak, sluch, čich) a M08 si pamatuje jen nalezená místa, bez záruky, že tam zdroj příště bude. Dnešní `TryGetNearestResource` je vševědoucí zkratka, která **zůstává i pro mrtvolu v řezu 5** (Feed ji hledá jako Eat jídlo, OPEN.16 C). Navazují činnosti ACT.SeekFood a ACT.SeekWater s WF.SeekFood (v1=později; `M06_rozhodovani_cinnosti.md` ř. 247, 284, 380, `KONCEPT_ORGANISMU.md` ř. 98). Sem patří i **použití pachu mrtvoly při hledání** (efektivní dosah čichu `EffectiveSmellRadius`, mrchožrouti, vnímání mrtvoly jako podnět M04); v řezu 5 jsou k dispozici jen data pachu (5.8).
- **Výměna informací ve skupině (záměr, Jan 14. 12. 2026):** organismy ve skupině budou mít informace (kde je potrava, kde voda, co je nebezpečné) jako **výsledek cílené výměny**, tedy záměrné činnosti mezi organismy, ne automatického sdílení. Navazuje na paměť míst (M08) a sociální vazby (M09), patří k řezu hledání a paměti zdrojů po řezu 6. Zapsáno jen jako záměr, nic se nenavrhuje a řez 5 se ho nedotýká.
- **Spotřeba Food a Water ve světě** (Eat a Drink dál nespotřebovávají zdroj).
- **Rozklad na části a materiály** (`part_potential`, Resources).
- **Události `CarcassCreated`/`CarcassDepleted` jako veřejné události rozhodování**
  (INT.44, INT.45): mrtvola se pozná dotazem na zdroj v přepočtu, konec krmení
  nese `CompletionReason` (ODCHYLKA, sekce 11).
- **Kalibrace úspěšnosti lovu a délky krmení** (po řezu 6).
- **Zbytek M14 a ACT.Feed mimo řez 5 (opravná revize, výslovně):**
  `M14.OP.RemoveCarcass` se jako operace nezavádí; odstranění mrtvoly je
  vnitřní expirace světa po době trvání (5.1), vyčerpaná mrtvola zůstává
  do expirace dotazovatelná. `M14.OP.GetCarcassState` nahrazuje částečně
  `WorldResourceInfo` (id, poloha, `Available`, `RemainingMassKg`,
  `EnergyKJPer100g`, `SmellOutputRadiusM`); čerstvost, poškození a stav
  mrtvoly (`carcass_state`, `carcass_freshness`, `carcass_damage`) se
  nevedou. Klíče `KEY.korist.*` organismus nevlastní a žádný modul je
  nedeklaruje v `OwnedValues`, ekvivalenty drží svět. INT.46
  (`CarcassSpoiled`) se neprovádí: expirace není událost kažení, mrtvola
  jen zmizí jako zdroj a Feed skončí `TargetLost`, respektive další
  přepočet dá `MissingMeans`. Dosažitelnost mrtvoly z přípustnosti
  ACT.Feed („mrtvola existuje a je dosažitelná“) se nekontroluje nad
  existenci dostupného zdroje; terén a cesta se neověřují, stejně jako
  u Eat. Voda v mase se nevede: mrtvola nemá podíl vody, Feed volá
  `Eat` s `waterFraction = 0` a žízeň krmením neklesá, dokud svět datum
  nedodá. Drink žaludek obchází: pití snižuje žízeň legacy cestou,
  plný žaludek Drink neblokuje a `RequiresStomachSpace` Drink nemá.
  Cena materiálu ACT.Feed v katalogu je statická složka ceny, ne skutečně
  spotřebovaná hmota.
- **Obecné řešení kapacity kandidátů (opravná revize, výslovně odloženo):**
  řez 5 drží jen kontrakt „Feed před Hunt v referenčních konfiguracích“
  a test s 16 kořistmi (5.2). Obecné řešení (rezervace slotu pro
  činnosti se zdrojem, priorita činností při vytlačování, větší buffer
  trace) mění kapacitu trace, hash logu i pořadí vítězů a patří do
  samostatného kroku po řezu 5, ne do něj. Do té doby konfigurace
  s Hunt před Feed a mnoha kořistmi může Feed ztratit v zahozených
  kandidátech; je to známé omezení, ne tichá vada.
- **O4-10** (držené Escape a Rest v `NotifyEvent`) trvá.

## 9. Rozdělení a pořadí commitů

**Pořadí schválené Janem 2026-12-14 10:21: 5K, 5A, průběžný audit, 5B, 5C, závěrečný audit; merge jen s Janovým souhlasem.** NÁVRH R5-01: **jedna větev `m06-rez-5`** (workflow Jana 12. 12. 2026), uvnitř čtyři
fáze (5K, 5A, 5B, 5C), každá samostatně zelená. Audit je nezávislý a proběhne na téže větvi
po 5C (s mezi-auditem po 5A a volitelně po 5B, R5-01).

### 9.0 Fáze 5K: křivky odezvy (nové v řezu 5, Jan 14. 12. 2026; NÁVRH pořadí: před 5A)

Samostatná malá fáze, protože mění jen výpočet síly potřeby a s výchozí křivkou nemění chování (OVĚŘENO: celá sada 1 531 / 0, 21.4). Jde před 5A, aby 5A a 5B stavěly na hotovém `ComputeScore`.

1. `ResponseCurveKind`, `ResponseCurve` (`Evaluate` čistá funkce bez alokace), validace parametrů; `ActivityDefinition.NeedCurve` (výchozí lineární). **`default(ResponseCurve)` i `default(ActivityDefinition)` se normalizují na lineární identitu** (a faktor pokračování na 1, 5.6): výchozí hodnota struktury obchází konstruktor, takže `Kind` v ní je první hodnota výčtu a parametry jsou 0; `Evaluate` proto pro `default` vrací vstup beze změny a čtení `NeedCurve` z `default` definice dává identitu. Test 5K obě normalizace ověří, jinak by zapomenutá inicializace tiše změnila skóre.
2. `DecisionModule.TriggerMet`: `strength = Clamp(NeedCurve.Evaluate(urgency) · importance, 0, 1)`; spouštěč dál `urgency > 0` (křivka nemění přípustnost).
3. Čtyři řádky PAR M06 v témž commitu; `ZASADY_API.md` 1 a 1.9 (+2 typy).
4. Testy (21.4): identita výchozí křivky (celá sada a hash logu rozhodování beze změny), hodnoty křivek, monotonie a okraje, validace, 0 B, determinismus, trace ukazuje sílu po křivce.

### 9.1 Fáze 5A: kontrakty, jádro krmení, skóre, konec pauzy

1. `WorldQuery.cs`: `ResourceKind.Carcass`, vlastnosti `WorldResourceInfo` (včetně `SmellOutputRadiusM`, jen data),
   `IWorldCarcassAccess`; stub světa (`AddCarcass`, `TryReportKill`, `ConsumeCarcass`,
   stáří a pach mrtvoly, `CurrentTick` a `SetTick`, deterministické id mrtvoly, hmota a energie z dat kořisti v `AddEntity`, počítadla volání, doba trvání jako parametr stubu, 5.1); testy validace
   `init`, růstu pachu a stubu.
2. `ActivitiesConfiguration.FeedEffectPointsPerGameHour` + validace + řádek PAR v S5
   (ve stejném commitu, jinak `kontrola_shody.py` padá); `ActivityDefinition.ContinuationCostFactor` + řádek PAR, úprava `ComputeScore` (5.6) s testem, že ostatní činnosti mají skóre beze změny; **Eat v katalogu také 0** (R5-37 A) a úprava SCN.06 (vlastní definice Eat s faktorem 1, 21.5).
3. Katalog Feed s `Carcass`, sestavování Feed, test kapacity 16 kořistí.
4. `ActivitiesModule`: konstruktor, `OptionalDependencies` + `vyziva`, validace složení (R5-12), `StepFeed` podle sekce 6.1 **bez žaludku a bez nového převodu** (M-01): hlad klesá o body za hodinu přes `Needs.SatisfyNeed` jako Eat, hmota mrtvoly o `p / HungerPointsPerKg`, kde v 5A **`HungerPointsPerKg = e · 10 · g / E` podle stávajícího RULE.M03.EatConversion** (čistá funkce dat druhu a energie, `g` = `GetDailyGrowthAtAverageActivity`, `E` = `DailyEnergyNeedKJ`); konec jen `Sated` a `CarcassDepleted`; `ProgressFor` Feed (K-04: `1 − Hunger / 100` jako u Eat). Mezistav po 5A tak nemá žádný nový převod a neodporuje rozhodnutím: Eat a Feed jdou stejnou stávající cestou, žaludek i převod přes něj přicházejí **spolu ve fázi 5B**.
5. `CompletionReason.Sated`, `CarcassDepleted`.
6. **DEV.128:** `CompleteHuntCaught` bez pauzy, s `TryReportKill`; přepis testu
   `HuntCatchTemporaryPause` (sekce 10.3); M06 S5 poznámka, M06 S6 krok
   ulovek, DEV.128 doplnit o „vyřešeno v řezu 5, commit ...“ (záznam se nemaže).
7. Řádky TR.Feed.01 až 03 v `WorkflowTransitions` (tabulka 53 řádků) **a
   v témže kroku graf vlka s WF.Feed přes generátor** (`generuj_diagramy.py`,
   přegenerované `.mmd`, graf vlka 33 → 36 přechodů). Důvod přesunu z 5C
   (opravná revize před 5A, OVĚŘENO v `kontrola_shody.py`): kontrola
   vyžaduje rovnost tabulky přechodů katalogu a sjednocení grafů workflow
   (jelena a vlka) včetně směru a zároveň kroky grafů v kódu činností.
   Kdyby katalog měl TR.Feed.01 až 03 už v 5A a graf vlka až v 5C, byla by
   každá fáze mezi tím vůči kontrole červená. Každá fáze proto musí být
   samostatně zelená: 5A dodá katalog, `StepFeed` s kroky ST.Feed.* a graf
   vlka najednou. Nová mutace self-testu (chybějící TR.Feed.02) může
   zůstat v 5C, protože self-test běží nad hotovými daty a jeho rozšíření
   shodu nerozbije.
8. Úprava dotčených testů 4A a 4B a `ReferenceCreatures` (sekce 10.3), oprava harnessu kvůli 2 chybám integračního testu 4B (příčina nalezena kontrolou N-10: druhý `IntentSelected` Hunt v tiku úlovku, harness odstraní jelena až po kroku).

### 9.2 Fáze 5B: žaludek (DigestionState), trávení a zásobník energie v modulu `vyziva`, příjem přes `Eat` a `SatisfyNeed`, brzda lovu (Jan 14. 12. 2026, R5-19 B, R5-25 A)

Rozhodnutí o fázi (Eat přes žaludek, bod 3 od Jana): Eat jde přes žaludek **v 5B, ne dřív**, protože 5A (Feed, mrtvola, pauza) je samostatně smysluplný a testovatelný celek bez stavu žaludku. **Vlastník stavu: `vyziva`** (R5-31 A): data druhu už má (`SpeciesNutrition`), převádí jídlo (`Eat`) a je to modul, kterému Moduly_navrh.md přiřazuje `DigestionState`; `potreby` drží hlad jako signál a čtou ho z `vyziva`. Alternativa B (stav v `potreby`) by do `potreby` vnesla data výživy druhu.

1. **Existující `SpeciesNutrition`:** `StomachCapacityKJ` se začne číst (hodnoty podle 20.2), parametry `StomachEmptyingHours`, `EnergyStoreDays` (start), `EnergyStoreMinDays`, `EnergyStoreMaxDays` (R5-52 c A) a `IntakeRateKJPerHour` (**povinný pro druh s `vyziva`**, R5-50 A se S-03) na konec konstruktoru (validace: kladná; rychlost > `C / T`; dolní mez ≤ horní mez, jsou-li zadané; **bez tvrdé kontroly `f`**, jen varování v datech, R5-48, R5-50; fakticky povinná pole vynutí konstruktor `VyzivaModule`, 7.1); `ReferenceCreatures` nové hodnoty. Hlad se počítá s `Bref = E · EnergyStoreMinDays` (bez dolní meze start), `EnergyStoreFraction = B / Bref`, `EnergyStoreMaxKJ` se nezavádí (5.7).
2. **`VyzivaModule`:** `DigestionState` (žaludek `S` v kJ a kg, zásobník energie `B` v kJ, čas a vzorek rezervy před 24 h), líné po částech lineární trávení, čtecí členy **jen přes `IVyziva`** s tikem (`Hunger(tick)`, `StomachPoints(tick)`, `StomachFreePoints(tick)`, `StomachKJ(tick)`, `EnergyStoreKJ(tick)`, `EnergyStoreFraction(tick)`, `IsStarving(tick)`, `IsReserveDeclining(tick)`) a bez tiku (`EnergyStoreReferenceKJ`, `EnergyStoreStartKJ`, `HungerPointsPerKg`); žádný nový veřejný člen jen na třídě (ZASADY_API 1.3). Uzavřený seznam šesti klíčů v `OwnedValues` a v `Descriptor` (5.4, R5-31 A); obnova z parametrů konstruktoru, jinak seed ze `hunger:` při připojení (R5-42, 5.7); vynucení fakticky povinných polí druhu (7.1).
3. **Jednotný příjem:** `IVyziva.Eat` (existující) = příjem energie do žaludku, vrací přijatou energii (změna návratového typu, 0 nových typů); `SatisfyNeed(tick, Hunger, points)` pro druh s `vyziva` = příjem bodů do téhož žaludku. `StepEatDrink` se mění jen v rychlosti Eat u druhu s `vyziva` (kJ za hodinu z dat druhu místo bodů z konfigurace, bod 11), šev `SatisfyNeed` a tvar kroku zůstávají. Feed volá `Eat` se skutečnými kg. Testy modulu: příjem, strop, trávení v čase, účet energie, obnova ze stavu, přijatá energie z `Eat` a z `SatisfyNeed` souhlasí, `stomach_kg` po příjmu a trávení.
4. **Vazba `potreby` a `vyziva` podle 5.7:** konstruktor `VyzivaModule` se připojí jako `internal IHungerSource` k `PotrebyModule` (pořadí konstrukce, seed při připojení, jedno připojení, jiná implementace `IPotreby` odmítnuta); synchronizace hladu v `AdvanceTo(tick)` a po příjmu; čtení bez tiku je k `LastUpdateTick`; legacy růst hladu jen bez `vyziva`; `IPotreby` beze změny; fasáda ověří též instanci zdroje a shodu `IVyziva` v rozhodování a činnostech se sadou; skrytá hrana `potreby → vyziva` je pojmenovaná výjimka mimo deklarovaný graf (jinak cyklus v `ModuleGraph`).
5. `ActivityDefinition.RequiresStomachSpace` (Hunt, Eat, Feed), `CompletionReason.StomachFull`, `RejectionReason.StomachFull`, `DecisionParameters.StomachResumeFraction` + PAR, `DecisionModule` + volitelné `IVyziva` a `vyziva` v `OptionalDependencies` rozhodování i činností (5.1), přípustnost podle původu kandidáta (5.7, 6.3). Bez `IVyziva` v rozhodování příznak nikoho nevyřadí (druh bez žaludku).
6. `StepFeed` přechází z bodů za hodinu a `SatisfyNeed` s `EatConversion` (5A) na rychlost žraní druhu v kJ za hodinu (R5-50), `Eat` se skutečnou hmotou a energií a `HungerPointsPerKg = e · 10 / (C / 50)` bodů žaludku na kg; `FeedEffectPointsPerGameHour` se u druhu s `vyziva` přestane číst a jeho validace se uvolní (7.1). Konec `StomachFull`. Množství snězené hmoty se proti 5A mění (vlk 5,7 bodu žaludku na kg místo 7,70 bodu hladu podle EatConversion), je to viditelná odchylka, kterou potvrdí Jan v R5-39.
7. Validace složení podle R5-12 v rozsahu z 5.1. **Prováděný Eat
   `IVyziva` nevyžaduje a legacy cesta zůstává (opravná revize, technické
   rozhodnutí, ne produktové):** druh bez `vyziva` jí dál v bodech za
   hodinu přes `SatisfyNeed` (R5-39 legacy pro druhy bez `vyziva` je
   rozhodnuté Janem) a druh s `vyziva` jí přes žaludek. Důvod: vynucení
   `IVyziva` pro Eat by odporovalo R5-39, donutilo by všechny rigy Eat
   včetně SCN.07 přidat modul výživy a změnilo by trajektorie hladu
   druhů, které žaludek nemají, bez rozhodnutí Jana. Feed je jiný případ:
   je nový, R5-12 pro něj `IVyziva` vyžaduje a bez dat druhu nejde
   převést body na hmotu. Je-li ale `IVyziva` předaná rozhodování nebo
   činnostem, platí shoda instancí z 5.1 bodu (d) a (e) i pro Eat.
   SCN.07 a rigy Eat bez `vyziva` se proto v 5B nemění a znovu se ověří
   jen jako regrese; rigy Eat s `vyziva` ověří příjem přes žaludek.
8. Alokační a výkonový test s trávením (0 B, tik 1 000 entit); `ZASADY_API.md` pro `IVyziva`; **DEV a nové rozhodnutí v ROZHODNUTI.md (20.1).**
9. **Hlad násobením** (R5-32, 5.7) a **vypnutí kritického pásma pro druhy s `vyziva`** (R5-39): v `PotrebyModule` se `HungerSleepFactor` a `TrackHungerCriticalHours` použijí jen bez zdroje hladu z `vyziva`; testy: únava hladovějícího a sytého druhu s `vyziva` je stejná (ve spánku i bdění), `hunger_critical_hours` zůstává 0, druh bez `vyziva` beze změny (stávající testy Critical).
10. Úprava 2 hodnotových testů `NutritionTests` (ř. 26 a 32, „člověk 13150 kJ → cca −50 hlad“, „vlk 16300 kJ → −25 hlad“): `Eat` teď plní žaludek (21.5).
11. **Rychlost žraní podle druhu (R5-50):** `StepEatDrink` a `StepFeed` čtou `IntakeRateKJPerHour` z `SpeciesNutrition` druhu s `vyziva` (kJ na krok oříznuté volným místem, kg z energie potravy); konfigurace v bodech za hodinu zůstává pro druhy bez `vyziva` a pro 5A. Test: referenční vlk (30 bodů za hodinu), laň (20) a člověk (20) dají stejný příjem a stejné konce jako dnes (rychlost kJ/h = body · `C / 50`).
12. **Příznaky rezervy (R5-48):** `EnergyStoreFraction(tick)` (`B / Bref`), `IsReserveDeclining(tick)` a klíče `energy_store_day_ago_kj`, `energy_store_day_ago_tick` (5.7); test laně s `T` 25 h.
13. **Odvozený práh obnovy (R5-49 A, ROZHODNUTO Janem 14. 12. 2026, 10:21):** `DecisionModule` použije pro nový kandidát `RequiresStomachSpace` práh `max(StomachResumeFraction, MinMealHours · (v − r) / C)` z dat druhu; vlk, laň a člověk mají výsledek 0,25 (beze změny), zajíc 0,41.

### 9.3 Fáze 5C: scénáře, graf, dokumentace

1. SCN.10, SCN.11 a SCN.12 (sekce 10.2), integrační test se skutečným vnímáním lovce.
2. `kontrola_shody.py` pro WF.Feed (graf vlka s WF.Feed už dodala 5A, bod 7
   v 9.1) + nová mutace self-testu (chybějící řádek TR.Feed.02 v X8), tedy
   15 mutací. Grafy se v 5C jen znovu ověří, `.mmd` se ručně neupravují.
3. Alokační a výkonový test krmení.
4. DEV záznamy (sekce 11), `ZASADY_API.md`, M06 S6 WF.Feed (implementační
   poznámka), M14 S5 a S10 poznámka o vlastníku mrtvoly a pachu, M03 poznámky o zásobníku, README diagramů,
   sekce „Stav po auditu“ v tomto plánu.
5. **Dokumentace žaludku a zásobníku:** rozšíření `ZADANI_KOD_M03.md` (ř. 13, 32, 44, 63, 226, 230 a 287: nahrazení bodu „bez zásobníku trávení, bez Energy“ stavem `DigestionState` a zásobníkem), M03 (`PAR`, `RULE.M03.StomachEnergyStore`, klíče), nový záznam v `ROZHODNUTI.md` (rozhodnutí Jana 14. 12. 2026, navazuje na R-2026-12-05-10 a R-2026-12-06-08), `Moduly_navrh.md` ř. 88 (`DigestionState` zavedeno), M12 a M06 checklist, bod o postizích hladovění (20.6).

### 9.4 Pravidla práce na větvi

Klon `/workspace/audit-3a-clone`; malé commity; po každém commitu build
a testy; `kontrola_shody.py` a `--self-test` po každé změně katalogu, PAR nebo
grafu; fingerprinty a goldeny se nemění (v repu nejsou pevné hashe logu,
OVĚŘENO grepem, determinismus se ověřuje porovnáním dvou běhů); žádné
GitHub Actions; větev se pushuje, merge do `main` až po auditu a souhlasu Jana.

## 10. Testy a kritéria

### 10.1 Jednotkové testy 5A a 5B

- Kontrakt: `WorldResourceInfo` odmítne NaN, nekonečno a zápor v obou nových
  vlastnostech; `ResourceKind.Carcass` je poslední hodnota (Food 0, Water 1).
- Stub: `TryReportKill` odebere entitu a vytvoří mrtvolu na její poloze
  s hmotou a energií z dat kořisti a deterministickým id, podruhé vrátí
  false a žádný nový záznam logu nevznikne; `ConsumeCarcass` nikdy nevrátí
  víc než zbytek ani zápor, hmota se zachová (součet), přesná rovnost
  požadované a zbývající hmoty mrtvolu vyčerpá v témže kroku; záporné,
  NaN a nekonečné `requestedKg` odmítne výjimkou, 0 vrací 0; expirace na
  hranici doby trvání (věk rovný době trvání už neexistuje), vyčerpaná
  mrtvola do expirace dotazovatelná s `Available = false`; tik stubu
  zpět odmítnut.
- Konfigurace: `FeedEffectPointsPerGameHour` záporné, NaN, 0 při prováděném Feed
  odmítnuto; výchozí 0; `ContinuationCostFactor` mimo 0 až 1 odmítnut.
- Složení (R5-12, rozsah v 5.1): Feed prováděný bez `IWorldQuery`, bez
  `IWorldCarcassAccess`, bez `IVyziva`, bez pohybu odmítnut; Hunt bez Feed
  v konfiguraci rozhodování odmítnut a Hunt bez Feed v provádění odmítnut
  (zvlášť, se srozumitelnou zprávou); Feed bez Hunt dovolen; `nutrition.Needs`
  jiná instance než `Decision.Needs` odmítnuta už v 5A; `IVyziva` jen
  v rozhodování nebo jen v činnostech odmítnuta; graf modulů bez cyklu
  přes `OrganismFacade.Compose` včetně skryté hrany `potreby → vyziva`
  jako výjimky mimo deklaraci; druhý `VyzivaModule` nad týmiž `potreby`
  odmítnut; `VyzivaModule` nad jinou implementací `IPotreby` odmítnut;
  prováděný Eat bez `IVyziva` dovolen (legacy, 9.2 bod 7) a SCN.07 beze
  změny.
- Sestavování: Feed bez mrtvoly = `MissingMeans`; s mrtvolou s `RemainingMassKg` 0
  nebo `Available = false` = `MissingMeans`; hlad 0 = `TriggerNotMet`; Feed
  není `HuntPaused` ani `Fatigued`; 16 vnímaných kořistí a Feed před Hunt
  v konfiguraci: Feed v trace a vítězí.
- Krok Feed: TR.Feed.01, 02, 03 v logu v tomto pořadí; v 5A hlad klesá přesně podle snědené hmoty (`kg · HungerPointsPerKg` podle RULE.M03.EatConversion), v 5B stoupne obsah žaludku o energii snědené hmoty (5.7) a hmota mrtvoly klesne o totéž; konec
  `Sated` při hladu ≤ 0; konec `CarcassDepleted` u malé mrtvoly, snědená část
  započtena; mrtvola zmizí před dorazením = `TargetLost`; mrtvola s energií 0;
  kolaps bez spotřeby; opakovaný krok v témže tiku nespotřebuje dvakrát;
  dohánění tiků (delta > 1) spotřebuje úměrně; Export/Import uprostřed krmení.
- Vrstvy: L1 přeruší Feed, mrtvola zůstane, po útěku Feed znovu přípustný;
  L2 Feed odloží a po Restu se vrátí; žízeň vystřídá Feed přes L3.
- Úlovek (náhrada dočasného testu, sekce 10.3): po `Caught` vznikne mrtvola,
  hlad v tiku úlovku beze změny, **Hunt v trace není `HuntPaused`**
  (`HuntPauseUntilTick` zůstane −1), přepočet v témže tiku zvolí Feed na
  mrtvolu; po vzdání honu pauza 3 000 tiků trvá (regresní).
- Dva lovci, jedna kořist ve stejném tiku: jedna mrtvola, druhý lovec se vzdá (R4-09) a krmí se z téže mrtvoly; `TryReportKill` podruhé přímo na stubu vrací false.

- **Skóre Feed (R5-15 C):** v reálné smyčce (rozhodování každý tik, krok, potřeby) vlk s hladem 40 u mrtvoly skončí `Sated` při hladu 0 (ne Idle při hladu asi 25); s `ContinuationCostFactor` 1 skončí přerušením (regresní důkaz K-01); hlad 20 Feed nezačne; činnosti s faktorem 1 mají skóre i hash beze změny; žízeň a útěk běžící Feed přeruší, po útěku se Feed vrátí; Rest při vyčerpání vyhraje.
- **Vazba body a hmota (R5-04 B):** za tik se sníží hlad o `min(body za hodinu · Δ / 600, hlad)` a hmota mrtvoly o `body / HungerPointsPerKg(E)`; dva krmící snědí v součtu nejvýše výchozí hmotu; mrtvola s energií 0 hmota ubývá a hlad ne (dovoleno, krmení skončí vyčerpáním).
- **Žaludek, trávení a zásobník (5B):** (a) **účet energie** u všech pěti referenčních druhů při náhodném krmení 30 dní: počáteční obsah + příjem − konečný obsah − výdej `E / 24 · Δt` (mimo hladovění) = 0 do 1e-6 kJ, stavy v mezích; (b) **čas do hladu 50 a 100** z plného žaludku a zásobníku: `24 · b` h a `24 · b + 24 · d` h podle dat druhu (D2, 22.3: vlk 64,8 a 184,8 h, laň 22,6 a 142,6 h, zajíc 2,1 a 74,2 h při rezervě 3 dny, člověk 14,4 a 134,4 h); (c) **krmení z hladu 100, 75, 50 a 30** skončí `Sated` při hladu 0 a plném žaludku (násobicí tvar, 21.2; `StomachFull` jen při předplněném žaludku a vyčerpané mrtvole), ověřit `CompletionReason` v logu; (d) trávení: žaludek se vyprázdní za `T`, zásobník se při průtoku `r > e` doplňuje rychlostí `r − e` a při plném zásobníku žaludek ubývá jen o `e`; (e) `IsStarving` jen při `B = 0` a `S = 0`, bez jakéhokoli postihu (hodnoty ostatních potřeb a únavy beze změny); (f) `Eat` a `SatisfyNeed(Hunger)` přijmou do žaludku stejnou energii při stejných bodech; (g) `RequiresStomachSpace` vyřadí Hunt, Eat i Feed při volném místu pod prahem (nový kandidát) a jen při 0 (běžící záměr); test běžícího Feed, který projde tikem s volným místem pod prahem; (h) **blikání:** s lineární křivkou nevznikají krátké starty ani bez prahu (21.3), s koncavní křivkou (`Power` 0,25) bez prahu ano a s 0,25 ne (kontrola 9f72050 a b61e2c7, Q-02); test obou případů; (i) stav z konstruktoru a seed ze `hunger:` (20.4); (j) validace: kladnost, rychlost žraní > `C / T` (výjimka), `f < 1` jen varování v datech a **žádná tvrdá kontrola `f`** (R5-48, R5-50); doplnění prázdné rezervy po `d / (f − 1)` dnech (laň `T` 21 h 67,3 dne, zajíc 5,0, vlk 2,9, člověk 2,7; laň `T` 25 h nikdy); (j2) rychlost žraní: vlk 30, laň a člověk 20 bodů za hodinu dají stejný příjem jako kJ/h z 22.4; (j3) příznaky rezervy (5.7); (k) test všech pěti druhů bez vlčích konstant; (l) 0 B v ustáleném kroku s trávením.
- **Pach (data, 5.8):** viz sekce 5.8; organismus pach nečte, test zkratky (mrtvola 500 m daleko se pořád najde).

### 10.2 Scénáře 5C (SCN.12 v 5B)

- **SCN.10 vlk a jelen: úlovek, mrtvola, krmení.** Skutečné `DecisionModule`,
  `ActivitiesModule`, `MovementModule`, `PotrebyModule`, `VyzivaModule` vlka
  a `PerceptionModule` vlka, jelen jako v SCN.08. Očekávání: `Caught`, mrtvola
  na místě jelena, Feed bez prodlevy kadence, TR.Feed.01 až 03, hlad z 80 na 0
  krmením (ne úlovkem), hmota mrtvoly klesne přesně o snědené, konec `Sated`;
  po nasycení s druhým vnímaným jelenem Hunt nevzniká (skóre Hunt ≤ 0, práh proti Idle; samotný spouštěč je nesplněn jen při hladu přesně 0), ne kvůli pauze. Hash logů ze dvou běhů stejný.
- **K-01 vyřešeno rozhodnutím R5-15 C (sekce 5.6):** s upraveným skórem Feed krmení v běžící smyčce končí `Sated` při hladu 0. Podle násobicího tvaru (5.7, R5-32) končí krmení `Sated` při hladu 0 z libovolného počátečního hladu (vlk z 100: 1 082 tiků, 9,42 kg; OVĚŘENO, 21.2).
- **SCN.11 převzetí mrtvoly.** Vlk A se krmí, člověk z blacklistu (`clovek`,
  referenční data O4-13) ho vyžene útěkem; hladový vlk B (bez lovu) zvolí Feed na
  tutéž mrtvolu a dojí ji (`CarcassDepleted`); vlk A po útěku už mrtvolu nemá
  (`MissingMeans`). Druhá varianta: doba trvání mrtvoly vyprší dřív, než vlk B
  dorazí = `TargetLost`. Součet snědeného A + B = výchozí hmota.
- **SCN.12 žaludek a zásobník (5B).** Hladový vlk (hlad 100, žaludek i zásobník prázdné) a hladový jelen na pastvě se krmí z prázdného žaludku do plného žaludku a skončí `Sated` při hladu 0 (násobicí tvar, OVĚŘENO 21.2), stejně vlk a jelen s hladem 50; vyhladovělý vlk po hostině znovu dosáhne hladu 24 za 6 h (zásobník jen 34 %); vlk s plným žaludkem neloví (`StomachFull`), dokud trávení neuvolní `StomachResumeFraction` kapacity; po návratu volného místa se vrátí k mrtvolce. Samostatné případy: bez hladovění zásobník doplní krmení rychlostí `r − e`, žaludek předplněný z předchozího jídla ukončí krmení `StomachFull` před hladem 0, jelen s faktorem pokračování 1 bliká (OVĚŘENO 21.3), s 0 (R5-37 A) ne. Test příznaku `RequiresStomachSpace` musí mít práh lovu pod volným místem, jinak ho zastíní hlad (21.2).
- SCN.08 a SCN.09 dál procházejí (SCN.08 s upravenou koncovou asercí).

### 10.3 Dopad na existující testy (OVĚŘENO grepem, úplný seznam ověřit v 5A)

| Soubor | Místo | Změna |
|---|---|---|
| `ActivitiesTests.Slice4A.cs` | `HuntCatchTemporaryPause` ř. 821 až 849 | **musí selhat** po odstranění pauzy; přepsat na `HuntCatchCreatesCarcassNoPause` (sekce 10.1), komentář „DOCASNY“ pryč |
| `ActivitiesTests.Slice4A.cs` | `BuildWolf` ř. 34 až 75, `HuntActivities()` ř. 402, rig ř. 1063 | Feed v rozhodování (před Hunt) i provádění, stub jako `IWorldCarcassAccess`, `VyzivaModule` vlka, `FeedEffectPointsPerGameHour` |
| `ActivitiesTests.Slice4A.cs` | validační testy ř. 267 až 308 jen na úrovni `ActivitiesConfiguration`; ř. 312 až 324 tři záporné testy složení přes `Build` (Hunt bez světa, bez pohybu, bez vnímání) | ř. 267 až 308 nedotčeny; ř. 312 až 324 by s R5-12 A dál házely výjimku, ale z jiného důvodu (chybí Feed), tedy zůstaly **falešně zelené**: doplnit Feed do jejich konfigurací a ověřit text výjimky (K-03); každý změněný test vyjmenovat v reportu |
| `ActivitiesTests.Slice4A.cs` | ř. 890 (rig `wrong` s vlastní `DecisionConfiguration` s bodovým Hunt), ř. 935 (`HuntActivities()`), ř. 1040 až 1063 (rig se skutečným vnímáním a vlastní konfigurací rozhodování) | konfigurace rozhodování bez Feed by s R5-12 A nešla sestavit; doplnit Feed a `IWorldCarcassAccess` (doplněno kontrolou plánu, K-03) |
| `ActivitiesTests.Slice4B.cs` | ř. 59, 143, 217 a 233 (vlastní `ActivitiesConfiguration` s Hunt, HuntScene, export stropu přiblížení, výkonové rigy) | totéž (doplněno kontrolou plánu, K-03) |
| `ActivitiesTests.Slice4A.cs`, `ActivitiesTests.Audit4A.cs`, `ActivitiesTests.Slice4B.cs` | testy s výsledkem `Caught` (Slice4A ř. 618, 666, 687, 766, 886, 997; Audit4A ř. 101; Slice4B ř. 317) | po úlovku se v témže přepočtu zvolí Feed: zkontrolovat aserce o `GetCurrentIntent`, trace, logu a hashi po úlovku; hash determinismu ř. 997 se změní, v obou bězích stejně (doplněno kontrolou plánu, K-03) |
| `ActivitiesTests.Slice4A.cs`, `ActivitiesTests.Audit4A.cs` | ř. 395 (vlastnosti `WolfDecision`), Audit4A ř. 157 (`WolfDecision` s Detected) | přidání Feed do `WolfDecision` zvětší počet kandidátů v trace; zkontrolovat aserce počtu (doplněno kontrolou plánu, K-03) |
| `ActivitiesTests.Slice4B.cs` | `HuntScene` ř. 232 a 300 až 323 | odstranění jelena přes `RemoveEntity` nahradí `TryReportKill` stubu; jelen se přestane krokovat podle světa |
| `ActivitiesTests.Slice4B.cs` | SCN.08 ř. 389 až 400 | aserce „po úlovku HuntPaused“ nahradit „Hunt přípustný, vítězí Feed“ |
| `ActivitiesTests.Audit4A.cs` | ř. 101 (`Caught` a sprint) | ověřit, rig přes `BuildWolf` |
| `ReferenceCreatures.cs` | `WolfDecision` ř. 142 až 154 | + Feed před Hunt; `WolfNutrition` (16 300 kJ) i `WolfNutritionModule()` **už existují** (ř. 64 a 120, OVĚŘENO), chybí jen instance modulu v rigu a nová pole druhu v 5B |
| `DecisionAssemblyTests.cs` | ř. 128, 156 | definice Feed s `Carcass`; ř. 156 jen při R5-13 A |
| `ScenarioTests.Cost.cs`, `DecisionAssemblyTests.cs:152, 679` | `DecisionConfiguration.Default` | jen při R5-13 A: v trace přibude kandidát Feed (`MissingMeans`), aserce počtu a pořadí kandidátů zkontrolovat |
| `ScenarioTests.EventPaths.cs` | ř. 112 komentář „bez mrtvoly (řez 5)“ | jen text |
| výkonové a alokační testy lovu | `ActivitiesTests.Slice4B.cs` | rig se změní (Feed v konfiguraci), měření a limity beze změny |

**Ověřeno prototypem (sekce 0.3):** po odstranění pauzy a přidání Feed do prototypu selhaly 3 očekávané testy (`HuntCatchTemporaryPause`, SCN.08 dvakrát) a 2 aserce integračního testu 4B „NotifyEvent(Detected) držený lov neshodí ani znovu nezvolí“ (zpoždění 0 a 30); příčina druhých dvou **není ověřena** (podezření: po úlovku už není pauza a lovec zvolí jiný záměr), vyšetřit v 5A. Testy Eat, Drink, Rest a Escape prototyp neovlivnil. Změna `IVyziva` ve fázi 5B: doplnit každou testovací implementaci `IVyziva` (grep v 5B).

**[Aktualizace revize 5, OVĚŘENO 21.5:** s násobicím tvarem a D1 padají jen 2 hodnotové testy `NutritionTests` (ř. 26 a 32); tři testy „nasycení“ procházejí beze změny (plný žaludek = hlad 0); R5-37 A (Eat faktor 0) navíc mění SCN.06. Text níže je stav revize 4.**]** **Dopad nového modelu na řez 3 a na existující testy (OVĚŘENO během revize 4: celá sada na kopiích s upravenými daty, 20.5):** prováděný Eat je v `ActivitiesTests.cs` (1), `ActivitiesTests.Slice3B.cs` (4), `ActivitiesTests.Audit3B.cs` (1) a `ActivitiesTests.Slice4B.cs` (1), tedy 7 míst s `eatEffectPointsPerGameHour`; `StepEatDrink` se mění jen v rychlosti Eat u druhu s `vyziva` (kJ za hodinu z dat druhu, 5.7 a 9.2 bod 11), šev `SatisfyNeed(Hunger)` zůstává a mění se to, co udělá: příjem do žaludku místo přímého snížení hladu. Rígy Eat bez `vyziva` včetně SCN.07 se nemění (legacy cesta, 9.2 bod 7). **Trajektorie hladu při Eat se nemění, dokud žaludek není plný, jen při plném zásobníku** (v násobicím tvaru 1 bod žaludku sníží hlad o 1 až 2 body podle zásobníku, 5.7; při počátečním hladu nad 50 klesá hlad rychleji než dnes, kontrola b61e2c7, Q-05); liší se konec: žaludek plný při hladu asi 50 (z hladu 100) nebo hlad 0 při počátečním hladu do 50. Konkrétní dopady na testy: (1) **`NutritionTests.cs` ř. 32** (vlk 16 300 kJ → −25 hladu) selže (nově 18,5 bodu žaludku, tj. −18,5 hladu), test člověka (ř. 26) prochází jen shodou (strop plného žaludku), oba přepsat na vzorec z dat druhu; (2) tři testy používají `SatisfyNeed(Hunger, 100)` jako „nasycení“: `ScenarioTests.Audit2B.cs` ř. 147 a `ScenarioTests.EventPaths.cs` ř. 90 a 108; po zavedení žaludku nasytí jen žaludek (hlad zůstane nad 0), proto test nasytí stavem (seed nebo `SetState` pro testy); (3) ostatní testy bez změny. Pevné hashe logů nejsou, determinismus = dva běhy. **Dopad na M03 data:** `StomachCapacityKJ` nové hodnoty (zajíc 3,6krát menší než v M03, jelen 4,5krát větší, vlk 1,6krát, člověk 1,3krát, skřet 1,4krát; 20.2), pět nových polí druhu (`StomachEmptyingHours`, `EnergyStoreDays`, `EnergyStoreMinDays`, `EnergyStoreMaxDays`, `IntakeRateKJPerHour`), `hunger_time_multiplier` a `reference_hunger_hours` přestávají řídit hlad druhů s `vyziva` (R5-39). Pokud Jan potvrdí R5-37 (faktor pokračování 0 i pro Eat), změní se **chování Eat v běžící smyčce**: s faktorem 1 Eat bliká při hladu 30 a 50 (6 a 16 krátkých startů, OVĚŘENO 20.3), s faktorem 0 ne; scénáře jelena s reálnou smyčkou by se musely zkontrolovat, hashe se nemění.

Testy, které musí zůstat beze změny: SCN.01 až SCN.05, SCN.07 (SCN.06 se mění kvůli R5-37 A, 21.5), SCN.09 (kromě složení
rigu), všechny testy jelena, `ActivitiesTests.Audit3B.cs`.

### 10.4 Odhad rozsahu (ODHAD)

Zhruba 80 až 115 nových asercí včetně 5K (z 1 531 na asi 1 610 až 1 650; revize 6), 15 až 20 upravených testovacích míst (kontrola plánu, K-03: původně 8 až 12), 3 nové veřejné typy (1 v 5A, 2 v 5K), nové parametry `FeedEffectPointsPerGameHour`, `ContinuationCostFactor`, `RequiresStomachSpace`, `NeedCurve` (4 řádky PAR), `StomachResumeFraction` a `MinMealHours`, nové členy `IVyziva` podle 5.5 (8 čtecích metod s tikem, 3 bez tiku a změna návratového typu `Eat`), 5 nových polí `SpeciesNutrition` (`StomachEmptyingHours`, `EnergyStoreDays`, `EnergyStoreMinDays`, `EnergyStoreMaxDays`, `IntakeRateKJPerHour`) a odvozené `IntakeFlowRatio`, 6 klíčů stavu žaludku,
3 řádky přechodů, asi 8 nových řádků PAR M06 (včetně `min_meal_hours`, R5-49 A rozhodnuto 10:21) a 5 nových a 1 upravený řádek PAR M03 (a 3 řádky M14 mimo kontrolu), 23 nových DEV záznamů DEV.140 až DEV.162 a uzavření DEV.128 bez nového čísla (sekce 11).

### 10.5 Akceptační kritéria (definice hotovosti)

1. Všechny testy procházejí lokálně, včetně SCN.10, SCN.11, SCN.12 a upravených
   testů; report vyjmenuje každý změněný stávající test a důvod.
2. `TODO(řez 5)` v kódu není (`grep -rn "TODO(řez 5)" cs/` prázdné); po úlovku
   neplatí `HuntPaused`; DEV.128 je označený jako vyřešený, M06 S5 a S6 jsou
   aktualizované; pauza po vzdání honu dál 3 000 tiků.
3. Hlad klesá jen krmením: v tiku úlovku beze změny, při krmení podle režimu z 5.7 (5A body za herní hodinu podle `FeedEffectPointsPerGameHour`, 5B s `vyziva` rychlost žraní druhu v kJ za herní hodinu); hmota mrtvoly klesá o odpovídající díl;
   součet snědeného ≤ výchozí hmota.
4. Krmení u mrtvoly v reálné smyčce skončí `Sated` při hladu 0 (R5-15 C, R5-24 A), nebo `StomachFull` při plném žaludku, nebo `CarcassDepleted`; hlad nejde do mínusu; bez blikání Feed/Idle; žízeň, útěk a vynucený odpočinek krmení přeruší; skóre a hashe činností s faktorem 1 beze změny.
5. Mrtvola přetrvává po přerušení krmení a jiný tvor s Feed ji převezme.
6. Žaludek (`DigestionState`), trávení a zásobník energie podle sekce 5.7 platí stejně pro vlka (Feed) i jelena (Eat): příjem jde přes existující `Eat` a `SatisfyNeed` do jednoho žaludku, kapacita je `StomachCapacityKJ` druhu; hlad je signál z žaludku a zásobníku; účet energie souhlasí; `IsStarving` nemá postih; Hunt, Eat i Feed vyřazuje obecný příznak `RequiresStomachSpace`; stav se obnoví z parametrů konstruktoru; Eat podle R5-19 B ve fázi 5B.
7. `SmellOutputRadiusM` je ve světě (stub) a roste se stářím podle PAR; organismus ho nečte a hledání zdrojů zůstává zkratkou (regresní test).
8. Ustálený krok krmení (i s trávením) 0 B se sinkem i bez; tik 1 000 entit s krmením
   i s lovem pod 2,5 ms; stávající alokační testy 0 B.
9. `kontrola_shody.py` exit 0 (tabulka 53 řádků = 50 na main + 3, PAR 49 řádků = 41 na main + 8 nových (ODHAD, 21.4; včetně `min_meal_hours`, R5-49 A rozhodnuto 10:21), grafy podle
   generátoru), `--self-test` exit 0 s 15 mutacemi; `.mmd` se ručně neupravují.
10. Povrch 120 veřejných typů (grep ze `ZASADY_API.md` 1.10 pak vrátí 121 řádků, `DecisionModule` je dvakrát) odpovídá `ZASADY_API.md` včetně změny `IVyziva` bez nového typu pro stav žaludku (R5-31); jediné varování buildu CS8509.
11. DEV záznamy sekce 11 v X12 jako DEV.140 až DEV.162, DEV.128 uzavřen bez nového čísla a souhrnný řádek X12 aktualizovaný; plán má sekci stavu po auditu.
12. Žádný `System.Random` ani hod v krmení; determinismus hashem logu dvou běhů.
12a. **Křivky odezvy (5K):** výchozí lineární křivka dává bitově stejné skóre a hash logu rozhodování jako před 5K (celá sada zelená); mocninná a logistická křivka mají testované hodnoty, okraje 0 a 1 a validaci; `Evaluate` 0 B; žádná konstanta vlka v kódu.
12b. **Násobicí hlad a kritické pásmo:** plný žaludek = hlad 0 i při prázdném zásobníku; krmení končí `Sated` při plném žaludku; u druhů s `vyziva` hlad nad 90 nemá postih (únava stejná jako u sytého, čítač 0); seed `hunger:` dává stejný hlad (73 míst).
12c. **Rychlost žraní a data druhů (R5-50 A se S-03, bod 37 a 44):** každý druh s `vyziva` má rychlost (bez ní chyba sestavení); příjem podle `IntakeRateKJPerHour` druhu; vlk, laň a člověk beze změny proti dnešním bodům za hodinu (kromě konce Eat laně, který určuje nové `T` 21 h, 22.5); rychlost ≤ `C / T` odmítnuta; žádná vlčí konstanta v kódu.
12d. **Rezerva (R5-48):** `f < 1` dá varování v datech, ne výjimku; `IsReserveDeclining` svítí u laně s `T` 25 h na pastvě a nesvítí s `T` 21 a 17 h; hlad u laně s klesající rezervou zůstává pod 25 (test dokládá, proč příznak existuje).
12e. **Rezerva bez stropu (Jan 09:57, bod 40):** vlk s plným žaludkem trvale: po 20 dnech `B` o 554 200 kJ víc (780 %); vlk krmený jednou za 2 dny do plna: +114 100 kJ (240 %); laň T 17 h a 21 h po 20 dnech na pastvě 231 % a 130 % (příjem 1,33 a 1,07 výdeje); hlad při `B ≥ Bref` a prázdném žaludku 50; `EnergyStoreFraction` větší než 1; účet energie `S + B = start + příjem − výdej` do 1e-5 kJ; případný dnešní test »rezerva nepřeroste `Bmax`« se zruší.
13. Merge do `main` až po nezávislém auditu a souhlasu Jana.

## 11. Odchylky proti specifikaci (DEV k zápisu v řezu 5)


Čísla DEV jsou přiřazená opravnou revizí před 5A od **DEV.140** (poslední
existující záznam v X12 `KONCEPT_ORGANISMU.md` je DEV.139, OVĚŘENO).
Položka 5 je uzavření existujícího DEV.128, **není to nový záznam** a nové
číslo nedostává. Nových záznamů je 23, DEV.140 až DEV.162. Při zápisu do
X12 se aktualizuje i souhrnný řádek seznamu odchylek (dnes ř. 1114:
„plné záznamy DEV.01 až DEV.139“) na DEV.01 až DEV.162 s poznámkou
„DEV.140 až DEV.162 řez 5 M06, DEV.128 uzavřen v řezu 5“. Čísla se při
implementaci nemění; kdyby mezitím vznikl jiný záznam, posunou se všechna
a plán se opraví před zápisem, ne potichu v X12.
1. **DEV.140: Mrtvola jako zdroj světa** (R5-02): M14.S2 a S4 dávají stav mrtvoly modulu
   `korist` organismu a vznik na `M12.EV.Death`; řez 5 ji drží svět za
   `IWorldCarcassAccess`, `CreateCarcass` nahrazuje ohlášení usmrcení lovcem
   (`TryReportKill`), `ConsumePart` nahrazuje `ConsumeCarcass` bez částí těla.
2. **DEV.141: Zápisová služba světa** proti `ZASADY_API.md` 4 (svět jen odpovídá).
3. **DEV.142: Události M14** `CarcassCreated`/`CarcassDepleted` (INT.44, INT.45) nejsou
   události rozhodování; mrtvolu najde přepočet dotazem na zdroj, konec krmení
   nese `CompletionReason.Sated`/`CarcassDepleted` v `IntentCompleted`. Totéž INT.46 (`CarcassSpoiled`): expirace mrtvoly ve světě není událost kažení, mrtvola jen zmizí jako zdroj (sekce 8).
4. **DEV.143: Přehled chování X8** TR.Prehled.21 (Hunt → Eat, později) proti ACT.Feed
   a WF.Feed (v1): řez 5 jde podle WF.Feed; návrh doplnit ST.Prehled.Feed
   a přechod Hunt → Feed se předloží Janovi zvlášť.
5. **Uzavření DEV.128 (bez nového čísla):** pauza po úlovku odstraněna (stav záznamu, ne smazání).
6. **DEV.144: Zásobník trávení a energie zavedeny v řezu 5** (Jan 14. 12. 2026) proti M03 v1 „bez zásobníku trávení, bez Energy“ (`M03_potreby_vyziva.md` ř. 5, 28, 94, `ZADANI_KOD_M03.md` ř. 13, 44, 63, 226; R-2026-12-05-10, R-2026-12-06-08 a dávka M03 ř. 421 v `ROZHODNUTI.md`): **nové rozhodnutí** ruší tento bod. Stav `DigestionState` (plánovaný v `Moduly_navrh.md` ř. 88) drží `vyziva` (R5-31); hlad je signál z žaludku a zásobníku a nahrazuje pro druhy s `vyziva` růst podle `hunger_time_multiplier` a převod `RULE.M03.EatConversion` (R5-39); změna `IVyziva` (`Eat` plní žaludek) a `SatisfyNeed`; Eat prochází žaludkem (změna řezu 3, fáze 5B).
6a. **DEV.145: `IVyziva.Eat`, `SatisfyNeed` a `StepEatDrink` se sjednocují** (pokyn Jana, bez paralelních cest): všechny cesty končí v jedné vnitřní operaci `vyziva` (příjem do žaludku); veřejné `Ingest` se nezavádí. `Eat` mění návratový typ a sémantiku (energie do žaludku), M03 spec a `ZADANI_KOD_M03.md` ř. 230 se upraví.
7. **DEV.146: Převzetí bez výlučnosti** podle R5-07 (spec převzetí popisuje po přerušení prvního vlka, souběh neřeší).
8. **DEV.147: TR.Feed.03 a přerušení** (kontrola plánu, K-10): X8 má v podmínce TR.Feed.03 „nasycení nebo mrtvola spotřebována nebo přerušeno“; plán vede přerušení (L1, L2, L3) stávající cestou rozhodování (výstupní přechod TR.Prehled.20 a spol.), do `ST.Feed.Done` jde jen `Sated` a `CarcassDepleted`.
9. **DEV.148: `ConsumeCarcass` ořezává, `ConsumePart` hlásí chybu** (M14.OP.ConsumePart: „mass je vetsi nez zbytek“ je chyba): řez 5 vrací skutečně odebranou hmotu místo chyby (K-10).
10. **DEV.149: Jednotka příjmu** je v 5A body hladu za herní hodinu jako Eat a Drink (R5-04 B, Jan 14. 12. 2026) a v 5B u druhu s `vyziva` rychlost žraní v kJ za herní hodinu jako datum druhu (R5-50 A); původní K-14 (kg za hodinu) je tím uzavřeno. Tři režimy příjmu jsou v 5.7.

11. **DEV.150: Vševědoucí hledání zdroje** (`TryGetNearestResource` bez dosahu vnímání) proti principu hledání touláním a smysly s pamětí míst: zkratka zůstává i pro mrtvolu; hledání a paměť až po řezu 6 (Jan 14. 12. 2026), ACT.SeekFood a ACT.SeekWater jsou v1=později. Poznámka v DEV, ne oprava.
12. **DEV.151: Skóre Feed** s `ContinuationCostFactor` (R5-15 C): rozšíření vzorce skóre M06 o činnost-specifický faktor pokračování; doplnit poznámku k RULE.M06 skóre.
13. **DEV.152: Pach mrtvoly jako data světa** (Jan 14. 12. 2026): M14 pach jen navrhuje (`CarcassFreshness`, `SpoilageRate`, pach); řez 5 přidává růst výstupního rádia pachu se stářím jako pracovní PAR M14, bez použití v organismu.
14. **DEV.153: Zásobník energie těla jako nový prvek** (jediný, který neexistuje): nejde ho nahradit existujícími prvky (zdůvodnění 20.1); jméno a umístění R5-43. Plánované názvy `Energy`, `MaxEnergy` a `Nutrition` (TODODodo.md ř. 80: „až bude dlouhodobá výživa a hladovění“) se nepoužijí, protože `MaxEnergy − Energy` byl starý dopočet únavy, který je nahrazen (`Spolecne.md` ř. 382).
15. **DEV.154: Hladovění bez postihu a bez smrti** (Jan 14. 12. 2026) proti `RULE.M12.DeathCause` (příčina `hlad`) a `RULE.M03.CriticalEffect`: v řezu 5 jen příznak `IsStarving`; postihy a smrt otevřené pro řez 6 a M12 (8, 20.6). **Kritické pásmo hladu** (`RULE.M03.CriticalEffect` včetně poloviční regenerace únavy ve spánku a +2 únavy za den po 14 dnech, čítač `hunger_critical_hours`) je pro druhy s `vyziva` vypnuté (Jan 14. 12. 2026, R5-39); vrací se v řezu zdraví.
16. **DEV.155: `hunger_time_multiplier` (rozhodnuto) a `reference_hunger_hours`** přestávají určovat hlad druhů s `vyziva` (R5-39); zůstávají pro druhy bez `vyziva`.
17. **DEV.156: Křivky odezvy síly potřeby** (Jan 14. 12. 2026, 5K): rozšíření RULE.M06 skóre o `NeedCurve` (výchozí lineární = dnešní vzorec); doplnit poznámku k RULE.M06 skóre a k `NeedStrength` v trace.
18. **DEV.157: Eat končí sytostí** (R5-37 A, faktor 0): proti řezu 3 (Eat končil při hladu asi 20 a blikal Eat/Idle).
19. **DEV.158: Hlad jako součin žaludku a zásobníku** (R5-32): nové pravidlo M03 (návrh `RULE.M03.HungerSignal`) místo růstu hladu `g` pro druhy s `vyziva`.
20. **DEV.159: Rychlost žraní jako datum druhu** (Jan 14. 12. 2026, R5-50): místo globálních bodů za hodinu v `ActivitiesConfiguration` pro druhy s `vyziva`; M03 zadání (`ZADANI_KOD_M03.md`) a `PAR.M03` se doplní.
21. **DEV.160: Reálná data býložravců a rezerva podle druhu** (Jan 14. 12. 2026, bod 34): `EnergyStoreDays` není pro všechny 5; laň `T` 21 h, zajíc `T` 1,335 h (nízká spolehlivost); proti M03 hodnoty `b` a doby průchodu se mění (22.2).
22. **DEV.161: Hladovění rezervy bez hladu** (R5-48): násobicí hlad nesignalizuje pokles rezervy; doplňují se `IsReserveDeclining` a `EnergyStoreFraction` (5.7); postihy, příznaky podvýživy a smrt zůstávají na řezu se zdravím (3.1 bod 38).

23. **DEV.162: skrytá hrana `potreby → vyziva` mimo deklarovaný graf modulů** (opravná revize, 5.7): hlad druhu s `vyziva` je odvozený signál ze žaludku a zásobníku, `potreby` ho čtou přes vnitřní `IHungerSource`, ale závislost se nedeklaruje v `OptionalDependencies`, protože `ModuleGraph` počítá i volitelné hrany a sestavení by odmítl jako cyklus s povinnou hranou `vyziva → potreby`. Výjimka se zapíše do XML dokumentace obou modulů a do ZASADY_API.

## 12. Rizika (checklist auditu plánu)

| Riziko | Kde | Opatření |
|---|---|---|
| Cyklus závislostí přes `vyziva` | 5.1, 5.7 | deklarované hrany `rozhodovani → vyziva`, `cinnosti → vyziva`, `vyziva → potreby`; zpětná hrana `potreby → vyziva` se nedeklaruje (ModuleGraph by ji vzal jako cyklus), je to pojmenovaná výjimka; test přes Compose v 5A a 5B |
| Kapacita kandidátů: Feed vytlačený 15 kandidáty Hunt | 5.2 | Feed před Hunt v konfiguraci, test 16 kořistí |
| Hunt po úlovku na jinou kořist se podrží dřív, než vznikne mrtvola | 6.2, R5-03 | ohlášení usmrcení před `NotifyEvent`, test výběru Feed v tiku úlovku |
| Hlad sníží víc, než mrtvola dala (dva krmící) | 5.1 | `ConsumeCarcass` vrací skutečnou hmotu, hlad až z ní; test součtu |
| Jednotky: body za herní hodinu vs tiky, převod bodů na kg a kJ | 6.1, 7.2 | přepočet `delta / TicksPerGameHour` (600), `HungerPointsPerKg(e) = e · 10 / (C / 50)` podle žaludku (5.7); test přesné hodnoty (5,7 bodu žaludku na kg při 502 kJ / 100 g pro vlka) |
| Dvojí spotřeba v opakovaném kroku téhož tiku | 6.1 | stávající idempotence kroku; test |
| Rovnost `WorldResourceInfo` po přidání vlastností | 5.1 | výchozí 0; test, že Food a Water se porovnávají jako dřív |
| Podhodnocený dopad na testy | 10.3 | grep `ActivityIds.Hunt` (91 výskytů v 10 souborech), `DecisionConfiguration.Default` (7), `new ActivitiesModule(` (9) na začátku 5A, seznam do reportu |
| `kontrola_shody.py` padne na nový parametr bez PAR | 7.1 | parametr a řádek PAR v jednom commitu |
| Změna hashů a trace u testů s `Default` | R5-13 | doporučení ponechat `Default`; při A vyjmenovat změny |
| Feed nikdy nekončí, když hlad roste rychleji než příjem | 6.1 | validace > 0; 30 bodů za hodinu ≫ růst hladu 1,04 bodu za hodinu; konec i plným zásobníkem nebo vyčerpáním; test |
| Mrtvola s energií 0 nebo extrémní hmotou | 6.3 | validace `init`, test |
| Ztráta stavu mrtvoly při uložení | 5.4 | stav světa, mimo organismus; vyjmenovat v ZASADY_API |
| Skóre Feed s faktorem 0 zvýhodní běžící Feed proti čerstvým kandidátům | 5.6 | jen Feed má 0, ostatní 1; test skóre a trace; hodnoty mezi 0 a 1 neměřeny |
| Blikání Feed/Idle a Eat/Idle při plném žaludku | 5.7, R5-38 | **v novém modelu je hystereze nutná:** bez prahu vlk 1 080 startů a 1 067 krátkých za 120 h, jelen 1 932 a 1 925 za 48 h (žaludek při plném zásobníku ubývá jen o `e`); práh 0,05 odstraní krátké starty vlka, 0,25 vlka i jelena (OVĚŘENO, 20.3); hystereze podle původu kandidáta |
| Dva převody energie na hlad (EatConversion a žaludek) | 5.7, R5-39 | nový model nahrazuje převod pro druhy s `vyziva`; 5A používá EatConversion (mezistav), 5B přepne; množství snězené hmoty se změní, Jan potvrdí v R5-39; test, že `Eat` a `SatisfyNeed` dávají do žaludku stejnou energii |
| Změna `IVyziva` | 5.5 | jediná implementace `VyzivaModule` (OVĚŘENO, N-09); `ReferenceCreatures` a `OrganismDefinition` pokračují beze změny deklarací |
| `vyziva` začne držet `DigestionState` | 5.4, R5-31 | klíče v `OwnedValues`, obnova konstruktorem jako `potreby`, bez nového typu (N-09); hlad jako odvozená hodnota (čtená z `vyziva` přes interní `IHungerSource`, vazba mimo `ModuleGraph` jako pojmenovaná výjimka: test, že graf zůstává bez cyklu, seed proběhne při připojení a `Hunger` po obnově i po posunu času souhlasí) |
| Pach jako mrtvá data | 5.8 | zamýšleně jen data; stub ho plní, testy ověřují růst a strop; použití po řezu 6, jinak odstranit |
| Eat přes žaludek mění řez 3 | 5.7, 10.3 | až v 5B a jen u druhu s `vyziva`; `StepEatDrink` mění rychlost Eat na kJ za hodinu z dat druhu, šev `SatisfyNeed` zůstává; bez `vyziva` legacy cesta a SCN.07 beze změny (9.2 bod 7); 1 test hodnoty a 3 testy „nasycení“ se upraví (OVĚŘENO, 20.5); R5-37 (faktor Eat) mění konec Eat, rozhodnuto Janem |
| Řez 6 musí posunout vznik mrtvoly za boj | 8 | `TryReportKill` zůstává v `ulovek`, který je za `boj_vysl` |
| **[Přepsáno revizí 6: reálná data D2; pomalé doplnění rezervy je záměr (laň 67 dní, zajíc 5 dní), bez tvrdé validace (R5-48), 22.2]** Býložravci: průtok jen o 6 % nad výdejem (laň `r / e = 1,06`, zajíc 1,12) | 20.2, R5-33 | doplnění prázdného zásobníku trvá u laně 85 dní a u zajíce 42 dní (OVĚŘENO prototypem, 20.3); hlad zůstává kolem 50, dokud zásobník neroste; data o maximálním trvalém průtoku chybí (dotaz Willage-source po rozhodnutí Jana), validace `T ≤ 24 · C / E` |
| Dva zdroje hladu (stav `vyziva` a klíč `hunger` v `potreby`) | 5.4, R5-31 | klíč je odvozený a nikdy se nezapisuje zvenčí; `SatisfyNeed` jde do `vyziva`; test shody |
| Hladovění bez postihu se v řezu 6 zapomene | 8, 20.6 | otevřený bod zapsán v plánu, M12 a M06 checklistu a v ROZHODNUTI.md; audit řezu 6 ho musí zkontrolovat |
| Kritické pásmo hladu (`CriticalEffect`) v modelu s rezervou | R5-39 | **Revize 5:** pro druhy s `vyziva` vypnuto (Jan 14. 12. 2026); OVĚŘENO bez spánku (únava stejná jako u sytého), se spánkem NEMĚŘENO, test v 5B (9.2 bod 9) |
| Křivky odezvy změní skóre a hashe | 21.4 | výchozí lineární křivka: celá sada 1 531 / 0 (OVĚŘENO); test identity hashe logu v 5K |
| Příznak `RequiresStomachSpace` je v násobicím tvaru skoro vždy zastíněný hladem | 21.2, R5-47 | test příznaku s prahem lovu pod volným místem; jinak mrtvý kód bez testu |
| Referenční potřeby zajíce ho drží 70 až 76 % času v Rest, zajíc hladoví (příjem 0,61 výdeje) bez ohledu na rychlost žraní a `T` | 22.5, R5-51 | OVĚŘENO prototypem; s potřebami laně je příjem 0,99 výdeje; příčina v únavě zajíce (potřeby, ne výživa), ne v řezu 5; test zajíce v 5B jen na úrovni modulu výživy a krátkého běhu, ne 10denní pastva |
| Násobicí hlad skrývá pokles rezervy (hlad nízký, rezerva klesá) | 5.7, 22.6, R5-48 | `IsReserveDeclining` a `EnergyStoreFraction`, test laně s `T` 25 h; postihy až řez se zdravím |
| Odvozený práh obnovy (R5-49) mění práh jen zajíci; u vlka, laně a člověka vyjde 0,25 | 22.5 | OVĚŘENO výpočtem, zajíc OVĚŘENO během; při zamítnutí R5-49 zůstává fixní 0,25 a mocninná křivka 0,25 dává zajíci 157 krátkých startů za 10 dní |

## 13. Otevřené body (bez nutnosti rozhodnutí před kódem)

- **O5-01** Postup krmení (`GetProgress`): návrh `1 − Hunger / 100` jako u Eat (kontrola plánu, K-04: hlad na začátku záměru by vyžadoval nový stav); mimo log a hash, lze změnit bez dopadu.
- **O5-02** Revalidace mrtvoly při přesunu přes „nejbližší zdroj druhu“
  (vzor Eat) může při dvou mrtvolách blízko sebe hlásit falešnou ztrátu
  cíle; v řezu 5 přijatelné, dotaz podle id až s produkčním světem.
- **O5-03** Jiný lovec, kterému kořist usmrtil soused, se vzdá s pauzou
  3 000 tiků (R4-09, O4-04); krmení pauza neblokuje. Změna až s M12.
- **O5-04** Vnímání mrtvoly a mrchožrouti (jelen mrtvolu ignoruje, protože nemá Feed).
- **O5-05** Hmota a energie mrtvoly podle druhu a hmotnosti těla
  (`yield_mass_fraction`, Resources) jsou ve stubu pevné.
- **O5-06** Nalezení jiné mrtvoly se starším (větším) pachem: v řezu 5 se pach nepoužívá, otázka „nejbližší nebo nejlépe cítěná mrtvola“ patří k hledání po řezu 6.
- **O5-07** Umístění `StomachResumeFraction` (`DecisionParameters` v `DecisionTrace.cs`) a jméno `RejectionReason.StomachFull` ověřit při 5B.
- **O5-08** Přesný tvar signálu hladu a seed ze `hunger:` (R5-32, R5-42) se v 5B ověří na všech 73 místech s `hunger:` v testech.
- **O5-09** Nové datum druhů (`StomachEmptyingHours`, `EnergyStoreDays`) a změna hodnot `StomachCapacityKJ` jsou pracovní; po odpovědi Willage-source se mění jen data.

## 14. Stav po auditu

Doplní se po skeptickém auditu větve `m06-rez-5`.

## 15. Rozhodnutí Jana R5-01 až R5-53 (vše rozhodnuté nebo odložené 14. 12. 2026; nahrazené položky jsou označené)

Každá položka: varianty, doporučení, zdůvodnění a rozhodnutí Jana. Všechny položky R5-01 až R5-53 jsou rozhodnuté nebo odložené do pozdějšího řezu (R5-53), žádná nezůstává otevřená; texty variant zůstávají jako záznam důvodu.

| ID | Otázka | Varianty | Doporučení a zdůvodnění |
|---|---|---|---|
| R5-01 | Jak řez rozdělit | A jedna větev `m06-rez-5`, fáze 5A, 5B a 5C, jeden audit na konci; B totéž s mezi-auditem po 5A (a volitelně po 5B); C samostatné větve s mergem mezi | **ROZHODNUTO Janem 14. 12. 2026 podle doporučení.** **B**: workflow Jana je jedna větev na řez; mezi-audit po 5A chytí chyby kontraktu světa dřív, než na něm stojí scénáře, a nevyžaduje merge navíc |
| R5-02 | Kde žije mrtvola a jak se ubírá hmota | A svět za úzkým rozhraním `IWorldCarcassAccess` (+1 typ); B modul M14 `korist` v organismu už teď (potřebuje i M12 smrt a volání mezi organismy); C zápis přes `ActivityStepResult`, svět ho uplatní po kroku | **ROZHODNUTO Janem 14. 12. 2026 podle doporučení.** **A**: nejmenší povrch, hmota se ubere dřív, než klesne hlad (zachování hmoty i se dvěma krmícími); B je správný cíl, ale bez M12 a orchestrace mezi organismy je to velký krok navíc; C dovolí sníst víc, než mrtvola má |
| R5-03 | Kdo a kdy vytvoří mrtvolu | A lovec ohlásí usmrcení světu v kroku `ulovek` před přepočtem; B svět pozná `Caught` až po kroku a mrtvolu vytvoří sám | **ROZHODNUTO Janem 14. 12. 2026 podle doporučení.** **A**: při B přepočet v tiku úlovku mrtvolu ještě nevidí; vidí-li lovec jinou kořist, zvolí Hunt, který se po prvním kroku podrží, a krmení se odloží o celý další lov (bez pauzy reálné riziko) |
| R5-04 | Jak krmení snižuje hlad | A podle snědené hmoty a energie přes `IVyziva.Eat` (RULE.M03.EatConversion); B body hladu za herní hodinu jako Eat a hmotu dopočítat | **ROZHODNUTO Janem 14. 12. 2026: B** (původní doporučení A zamítnuto; hmota se dopočítá z bodů a energie, plán 5.7). Vazba na R5-23: varianta D by změnila převod bodů na hmotu |
| R5-05 | Rychlost krmení | `FeedEffectPointsPerGameHour` pracovně 30 bodů za herní hodinu (= 3,9 kg za hodinu, hlad 40 → 0 asi 800 tiků, hlad 80 → 0 asi 1 600 tiků); jiná hodnota | **ROZHODNUTO Janem 14. 12. 2026 podle doporučení.** **30 jako PRACOVNÍ** hodnota referenčního vlka, kalibrace po řezu 6; výchozí v kódu 0 (neprovádí se) po vzoru Eat a Drink; původní 5 kg/h zrušeno rozhodnutím R5-04 B |
| R5-06 | Doba trvání mrtvoly (OPEN.19) | A pevná doba v herních hodinách (X11 doporučení); B do snědení; C do snědení nebo rozkladu podle počasí | **ROZHODNUTO Janem 14. 12. 2026 podle doporučení.** **A**, hodnota jako parametr světa (stub), pracovně 48 herních hodin = 28 800 tiků; organismus jen správně reaguje na zmizení mrtvoly; kažení (OPEN.38) později |
| R5-07 | Převzetí jiným vlkem | A bez výlučnosti: kdo má Feed a hlad, krmí se, svět dělí hmotu v pořadí kroků; B výlučnost (zábor), druhý čeká; C převzetí až po odchodu prvního | **ROZHODNUTO Janem 14. 12. 2026 podle doporučení.** **A**: v1 má nezávislé osamělé vlky bez sociální osy (OPEN.01 A); výlučnost a spory jsou sociální chování po v1; A pokrývá převzetí po přerušení i souběh |
| R5-08 | Kdy krmení končí nasycením | A hlad ≤ 0 (jako Eat); B práh sytosti jako parametr | **ROZHODNUTO Janem 14. 12. 2026: A** (díky R5-15 C dosažitelné, ověřeno prototypem); krmení může skončit dřív plným zásobníkem (`StomachFull`) nebo vyčerpáním mrtvoly |
| R5-09 | Zásobník trávení s mrtvolou (R-2026-12-05-10) | A odložit; **B zavést zásobník** (`StomachCapacityKJ` existuje); C jen strop jednoho krmení kapacitou | **ROZHODNUTO Janem 14. 12. 2026: B.** Plán sekce 5.7, fáze 5B; podrobnosti nerozhodnuté v R5-16 až R5-21 |
| R5-10 | Držet Feed proti přepočtu L3 | **A nedržet**; B držet jako Hunt | **ROZHODNUTO Janem 14. 12. 2026: A** (spolu s R5-15 C: nedržet, ale upravit skóre; žízeň a silnější potřeba přerušují, ověřeno) |
| R5-11 | Náhrada pauzy po úlovku | A odstranit bez náhrady, sytost plyne z poklesu hladu; B krátká pauza lovu po krmení | **ROZHODNUTO Janem 14. 12. 2026 podle doporučení.** **A**: nízký hlad vypne Hunt i Feed přes skóre ≤ 0 (práh proti Idle; samotný spouštěč je nesplněn jen při hladu přesně 0, K-09), pauza by byla druhá, nesledovaná brzda; DEV.128 se uzavře čistě |
| R5-12 | Validace složení | A Hunt v konfiguraci rozhodování vyžaduje Feed a prováděný Hunt vyžaduje `IWorldCarcassAccess`, prováděný Feed vyžaduje svět, zápisovou službu, `IVyziva` (jejíž `Needs` je tatáž instance jako `Decision.Needs`, jinak by hlad klesal v jiném modulu, než ho krok čte; K-06) a pohyb; B jen Feed, Hunt bez Feed dovolit | **ROZHODNUTO Janem 14. 12. 2026 podle doporučení.** **A**: bez pauzy by lovec bez Feed zabíjel opakovaně a hlad by neklesal; chyba při konstrukci, ne za běhu (vzor řezů 3 a 4); cena je úprava rigů a validačních testů 4A (sekce 10.3) |
| R5-13 | Přidat Feed do `DecisionConfiguration.Default` | A přidat (Default obsahuje Hunt, s R5-12 A by s prováděním jinak neprošel); B nepřidat, Default zůstane jen pro rozhodování bez provádění lovu | **ROZHODNUTO Janem 14. 12. 2026 podle doporučení.** **B**: Default s prováděnými činnostmi dnes žádný test nesestavuje (OVĚŘENO: `new ActivitiesModule(` s konfigurací jen v rizích 4A, 4B a `ActivitiesTests.cs`); A mění trace testů s Default bez užitku. Doplnit XML dokumentaci, že Default s prováděným Hunt neprojde validací |
| R5-14 | Rozsah dokumentace spec v řezu 5 | A jen DEV záznamy a poznámky v M06, M14, X8 beze změny; B rovnou upravit X8 přehled (ST.Prehled.Feed) a M14 S2/S4 | **ROZHODNUTO Janem 14. 12. 2026 podle doporučení.** **A**: spec se nemění potichu (ZASADY_API 8); návrh úpravy X8 a M14 se předloží Janovi zvlášť po auditu |
| R5-15 (doplnil kontrolor) | Jak krmení končí a zda se Feed drží proti přepočtu L3 (K-01) | A nedržet, skóre beze změny; B držet jako Hunt; **C jiné skóre Feed** | **ROZHODNUTO Janem 14. 12. 2026: C** (Feed se nedrží, skóre se upraví, aby krmení vydrželo do hladu 0). Konkrétní úprava (`ContinuationCostFactor`, Feed 0, sekce 5.6) je NÁVRH ověřený experimentem; Jan potvrdí konkrétní vzorec a hodnotu 0 |
| R5-16 | Vztah zásobníku k hladu (k R5-09 B) | původně A hlad klesá hned a zásobník je strop příjmu; B hlad klesá postupně trávením; C prahový | **ROZHODNUTO Janem 14. 12. 2026** (viz R5-23): hlad klesá hned při požití, ale nepočítá se 1:1 vůči obsahu žaludku; 1 bod žaludku = 2 body hladu. Původní varianty jsou překonané. **NAHRAZENO novým modelem (Jan 14. 12. 2026, druhé rozhodnutí, 3.1 body 21 až 26):** hlad je signál ze žaludku a zásobníku energie, sekce 5.7. |
| R5-17 | Rychlost trávení | původní varianty A až C | **NAHRAZENO R5-33:** rychlost trávení je datum druhu (`StomachEmptyingHours`, průtok `r = C / T`), ne odvozená z růstu hladu. |
| R5-18 | Chování při plném žaludku | původně A konec `StomachFull` a práh obnovy 0,25, B bez hystereze, C pauza | **ČÁSTEČNĚ ROZHODNUTO (Jan 14. 12. 2026):** krmení končí také plným žaludkem (R5-24 A) a plný žaludek vyřadí Hunt, Eat a Feed (R5-25 A). **Práh nového kandidáta (hystereze) je nová otázka R5-29**; běžící záměr se vyřadí jen při volném místě 0, rozlišení podle `CandidateOrigin.Current` (N-04, ověřeno prototypem). |
| R5-19 | Dopad na Eat a jelena | původně A zásobník jen pro Feed; B zásobník i pro Eat | **ROZHODNUTO Janem 14. 12. 2026: B** (Eat jde přes žaludek, stejný převod pro všechno jídlo). Dopad na řez 3 (sekce 10.3): rigy prováděného Eat doplnit o `VyzivaModule`, trajektorie a hashe beze změny, **fáze 5B**. Faktor pokračování Eat je R5-28. |
| R5-20 | Vlastník a uložení stavu žaludku | původní A až C | **ROZHODNUTO Janem 14. 12. 2026 (09:13): nahrazeno R5-31 A.** **NAHRAZENO R5-31** (stav `DigestionState` s žaludkem i zásobníkem energie, klíče `stomach_kj`, `energy_store_kj`, `digestion_updated_tick`). Doporučení kontroly 32e4b01 (klíče v `OwnedValues`) zůstává základem. |
| R5-21 | Kapacity druhů | A potvrdit stávající `PAR.M03.stomach_capacity` jako pracovní; B jen vlka | **[NAHRAZENO přepočtem 20.2 a daty D2 22.2, kapacity níže už neplatí] ROZHODNUTO Janem 14. 12. 2026: kapacity jsou pracovní hodnoty** (laň 4 500, zajíc 800, vlk 27 600, člověk 6 000, skřet 5 000 kJ); skutečnou velikost určuje konfigurace druhu. DQ-1 na Willage-source se zatím neposílá. **PŘEPOČTENO (20.2):** kapacita `StomachCapacityKJ` = `E · b` (vlk 44 010, laň 20 250, zajíc 224, člověk 7 890, skřet 6 840 kJ), pracovní; viz R5-35. |
| R5-22 | Průběh a hodnoty pachu mrtvoly (jen data, Jan 14. 12. 2026) | A lineárně od počátku se stropem (10 m, +5 m za herní hodinu, strop 150 m); B lineárně bez stropu; C nasycení (rychlý růst, pak zpomalení); D prodleva (čerstvá nevoní, růst od hodiny X); hodnoty vždy PRACOVNÍ | **ROZHODNUTO Janem 14. 12. 2026 (09:13): A** (lineárně 10 m, +5 m za herní hodinu, strop 150 m; jen data). **A**: nejjednodušší, čistá aritmetika bez alokace, počátek jako živá laň (10 m), strop brání neomezenému dosahu; kažení (OPEN.38) může křivku později nahradit. Použití pachu při hledání se v řezu 5 neřeší (sekce 8) |
| R5-23 | Vztah hladu a žaludku při krmení | A až E | **NAHRAZENO (Jan 14. 12. 2026, druhé rozhodnutí):** model 1 bod žaludku = 2 body hladu platil jen do tohoto rozhodnutí; novým modelem je žaludek, trávení a zásobník energie (5.7, 20). Texty 15.1 a 18.2 jsou historie. |
| R5-24 | Pokračování a konec Feed při konci plným žaludkem | A `ContinuationCostFactor` 0 a konec při hladu 0; B k tomu síla potřeby běžícího Feed podle volného místa | **ROZHODNUTO Janem 14. 12. 2026: A.** Krmení končí hladem 0 (hlad nejde do mínusu), plným žaludkem nebo vyčerpanou mrtvolou; R5-08 a R5-15 C platí. **Věta o žaludku `H0 / 2` je nahrazena novým modelem:** `Sated` (hlad 0) vyžaduje plný žaludek i plný zásobník; z hladu nad 50 krmení končí `StomachFull` při hladu asi 50 (OVĚŘENO, 20.3). |
| R5-25 | Plný žaludek a Hunt, Eat, Feed | A obecný příznak v katalogu; B jen Feed; C krátká pauza | **ROZHODNUTO Janem 14. 12. 2026: A** (`ActivityDefinition.RequiresStomachSpace`, ne vlčí výjimka); ověřeno prototypem: žaludek 40 z 50 (volno 20 %) lov vyřadil, 20 z 50 ne (18.3). |
| R5-26 | Rychlost trávení jako násobek denního výdeje | A `m = 1`; B `m > 1`; C parametr druhu v kJ/h | **NAHRAZENO R5-27:** násobek se po novém převodu vztahuje k `T100`, ne k `DailyEnergyNeedKJ / 24` (vlk 679 kJ/h by byl `m = 2,36`). |
| R5-27 | Rychlost trávení `m` | A až C | **ROZHODNUTO Janem 14. 12. 2026 (09:13): nahrazeno R5-33 A s daty D1.** **NAHRAZENO R5-33:** násobek `m` a invariant `hlad + 2 · žaludek` odpadají; rychlost je datum druhu. |
| R5-28 | **Nová:** faktor pokračování pro Eat (`ContinuationCostFactor`) | A Eat 0 jako Feed; B Eat 1 (dnešní chování řezu 3) | **ROZHODNUTO Janem 14. 12. 2026 (09:13): jako R5-37 A.** **A**, ale mění chování řezu 3, proto potřebuje souhlas Jana: s faktorem 1 Eat končí při hladu asi 20 a bliká Eat/Idle (OVĚŘENO na základně bez žaludku, tedy existující chování řezu 3, žaludek nic nepřidává); s faktorem 0 jelen dojí do `Sated` při žaludku `H0 / 2` (OVĚŘENO). Jan rozhodl faktor jen pro Feed (R5-15 C). Dopad v 10.3, umístění v 5B. **AKTUALIZOVÁNO (nový model, 20.3, číslo R5-37):** s faktorem 1 Eat bliká při hladu 50 a 30 (6 a 16 krátkých startů, OVĚŘENO), s faktorem 0 jelen dojí do `Sated` (z hladu 50 a 30) nebo do plného žaludku (z hladu 100 a 75). Doporučení A trvá. |
| R5-29 | Práh nového kandidáta při plném žaludku | A až C | **ROZHODNUTO Janem 14. 12. 2026 (09:13): jako R5-38 A.** **PŘEČÍSLOVÁNO na R5-38** a přepočteno: hystereze je v novém modelu nutná (20.3). |
| R5-30 | Vyvážení energie (varianty A až E) | A až E | **NAHRAZENO novým modelem (Jan 14. 12. 2026): varianty A až E už neplatí.** Energii bilancuje zásobník energie a účet (žaludek + zásobník + spotřeba, OVĚŘENO, 20.3); tabulky v 15.2 jsou historie. |
| R5-31 | **Nová:** vlastník stavu (`S`, `B`) a cesta hladu k `potreby` (nahrazuje R5-20) | **A** `vyziva` vlastní `DigestionState` (klíče `stomach_kj`, `energy_store_kj`, `digestion_updated_tick` v `OwnedValues`), `potreby` čtou hlad přes interní `IHungerSource`; B `potreby` vlastní stav; C `vyziva` vlastní stav a hlad zapisuje do `potreby` | **ROZHODNUTO Janem 14. 12. 2026 (09:13): A.** **A**: `DigestionState` je podle `Moduly_navrh.md` stav M03 a patří k datům výživy (`SpeciesNutrition`, `Eat`) v `vyziva`; B by přinesla data výživy do `potreby` (a 73 míst s `hunger:` v testech); cena A: vazba mimo `ModuleGraph` (test cyklu) a odvozený klíč `hunger` (R5-42). Prototyp A OVĚŘEN. |
| R5-32 | **Nová:** tvar signálu hladu | **A** aditivní `H = 50 · (1 − S / C) + 50 · (1 − B / Bmax)`; B hierarchický (zásobník rozhoduje, žaludek jen když je zásobník plný); C vážený jiným poměrem | **ROZHODNUTO Janem 14. 12. 2026 (09:13): násobicí tvar** `H = (1 − S / C) · (50 + 50 · (1 − B / Bmax))` (nová varianta Jana, ne A ani B); plný žaludek = hlad 0 vždy. Přepočet 21.2. **A**: splňuje tři body Jana (50, 100, 0) a nechává krmení klesat hlad o 1 bod na bod žaludku; B by při plném žaludku a prázdném zásobníku dával 100 a krmení by hlad nesnížilo. Důsledek A: hlad 0 vyžaduje plný zásobník, z hladu nad 50 končí krmení `StomachFull`. **Kontrola 9f72050 (P-02):** bod Jana „prázdný zásobník = hlad 100“ platí v A jen při prázdném žaludku; plný žaludek a prázdný zásobník dává 50; Jan má výklad potvrdit výslovně. |
| R5-33 | **Nová:** rychlost trávení a průtoku (nahrazuje R5-27) | **A** `StomachEmptyingHours` jako datum druhu (průtok `r = C / T`) s validací `T ≤ 24 · C / E`; B průtok jako násobek výdeje `f = r / e` přímo; C jednotný globální násobek | [UPŘESNĚNO Janem 14. 12. 2026 (09:46), nahrazuje D1: validace `f ≥ 1,5` **odpadá** (R5-48), laň `T` 21 h (citlivost 17 a 25 h), zajíc `T` 1,335 h odvozeno z příjmu 1,6krát základ, nízká spolehlivost; 22.2.] **ROZHODNUTO Janem 14. 12. 2026 (09:13): A s daty D1 a validací `f = 24 · b / T ≥ 1,5`** (místo `T ≤ 24 · C / E`); laň `T` 12 h, zajíc 1 h; dotaz DQ-2 na Willage-source. **A**: lze doložit zdrojem tam, kde data jsou (člověk poločas žaludku 1,2 h a tenké střevo 4 h; laň bachor MRT 12 až 25 h, 17 h na zimní trávě); vlk 24 h a zajíc 1,5 h PRACOVNÍ (bez zdroje). **Riziko (OVĚŘENO):** u býložravců vychází `r / e` jen 1,06 (laň) a 1,12 (zajíc), takže prázdný zásobník se doplní za 85 a 42 dní; k tomu chybí data (maximální trvalý průtok), dotaz na Willage-source po rozhodnutí Jana. **Kontrola 9f72050 (P-03):** doba doplnění = `d / (f − 1)` dní při `f = r / e = 24 · b / T`; návrh varianty D (hodnoty uvnitř zdrojových rozsahů, `f` asi 2) a validace `f ≥ f_min` v 20.8. |
| R5-34 | **Nová:** kapacita zásobníku energie | **A** `EnergyStoreDays` = 5 dní pro všechny (pracovně, Jan); B druhově (vlk půst až týdny, člověk přežití 40 až 70 dní podle Willage-source); C zásobník jen pro hlad (5 dní) a tuk zvlášť později | **UPŘESNĚNO Janem 14. 12. 2026 (09:46): `EnergyStoreDays` je datum druhu** (vlk, člověk, skřet, laň 5, zajíc 3, podle tukové rezervy zajíce asi 3 dny); původní „5 dní pro všechny“ se mění. **ROZHODNUTO Janem 14. 12. 2026 (09:13): A** (5 dní). **A** pro řez 5: Jan určil 5 dní pracovně, pole druhu umožní později změnu jen dat. Zdrojová data ukazují řádově větší rezervu u vlka a člověka (půst 10 dní −7 až −8 % hmotnosti, přežití týdny), ale jde o přežití, ne o signál hladu. |
| R5-35 | **Nová:** hodnoty `StomachCapacityKJ` (existující pole) a rozdíl proti M03 | **A** `C = E · b` s `b`: vlk 2,7, laň 0,75, zajíc 0,07, člověk 0,6, skřet 0,6 (střed rozsahu Willage-source, PRACOVNÍ); B dolní hranice rozsahu; C ponechat M03 hodnoty | [UPŘESNĚNO 09:46, nahrazuje D1: laň `b` 0,94, zajíc `b` **0,089**, ostatní beze změny; 22.2.] **ROZHODNUTO Janem 14. 12. 2026 (09:13): A s D1 pro býložravce:** laň `b` 0,94, zajíc 0,09, ostatní podle A; PRACOVNÍ do DQ-2. **A**: nové hodnoty proti M03 (20.2): vlk 1,6krát, jelen 4,5krát větší, zajíc 3,6krát menší, člověk 1,3krát, skřet 1,4krát; pole i PAR `PAR.M03.stomach_capacity` zůstávají, mění se jen hodnoty a `src`. |
| R5-36 | **Nová:** kg a kJ v žaludku | **A** stav drží kJ i kg (kg informativní, tráví se úměrně), kapacita jen v kJ; B dvě kapacity (kJ a kg), plnost je větší z obou; C jen kJ | **ROZHODNUTO Janem 14. 12. 2026 (09:13): A.** **A**: Jan píše „v kg a kJ“, kapacita je v kJ podle Willage-source (objem a hmotnost u býložravců závisí na krmivu); B až s daty o objemu a nízkoenergetické potravě (bachor). Prototyp drží jen kJ (kg NEMĚŘENO). |
| R5-37 | **Nová** (dříve R5-28): faktor pokračování 0 i pro Eat | A Eat 0; B Eat 1 | **ROZHODNUTO Janem 14. 12. 2026 (09:13): A** (Eat jí do sytosti jako Feed; dopad 21.5). **A**, ale mění chování řezu 3 (potřebuje souhlas Jana); OVĚŘENO v novém modelu (20.3). |
| R5-38 | **Nová** (dříve R5-29): práh nového kandidáta při plném žaludku | **A** `StomachResumeFraction` 0,25 (PRACOVNÍ); B 0,05; C 0 | **ROZHODNUTO Janem 14. 12. 2026 (09:13): A** (0,25). Nově viz R5-47 (prah v násobicím modelu nic nemění, 21.3). **A**: bez prahu blikání (OVĚŘENO: vlk 1 067 krátkých startů za 120 h, jelen 1 925 za 48 h); 0,05 stačí vlkovi, 0,25 vlkovi i jelenovi. Nově nutná i při neutrálním trávení (žaludek při plném zásobníku ubývá jen o `e`). |
| R5-39 | **Nová:** osud `hunger_time_multiplier` (rozhodnuto), `reference_hunger_hours`, `RULE.M03.EatConversion` a `CriticalEffect` pro druhy s `vyziva` | **A** zůstanou jen pro druhy bez `vyziva` (legacy), pro druhy s `vyziva` hlad plyne z žaludku a zásobníku; `CriticalEffect` (od vstupu do Critical spánek ubírá jen polovinu únavy, ve druhém týdnu nic, po 14 dnech +2 únavy za den) beze změny; B zrušit; C vypnout `CriticalEffect` v řezu 5 | **ROZHODNUTO Janem 14. 12. 2026 (09:13): A pro legacy pole a navíc vypnout kritické pásmo** (`CriticalEffect` a celý postih včetně poloviční regenerace únavy ve spánku) pro druhy s `vyziva`; řeší řez zdraví s postihy hladovění. P-05 tím odpadá. **A**: mění nejméně hodnot M03 a splňuje „hladovění bez postihu“ jen v tom, co řez 5 přidává (existující kritické pásmo je rozhodnutá specifikace; s 5 dny zásobníku nastane Critical (hlad > 90) 96 h po vyprázdnění žaludku, od plné hostiny vlk po 160,8 h, laň 114,0 h, zajíc 97,7 h, člověk a skřet 110,4 h, tedy v 5. až 7. dni; **postih začíná hned vstupem** (poloviční úbytek únavy spánkem, `PotrebyModule.HungerSleepFactor`), +2 únavy za den až po 14 dnech; opraveno kontrolou 9f72050, P-04). Jan potvrdí; NEMĚŘENO. |
| R5-40 | **Nová:** výdej zásobníku podle aktivity | **A** konstantní `E / 24` (průměr, prototyp); B násobek podle `ActivityLevel` jako dnešní růst hladu v `potreby`; | **ROZHODNUTO Janem 14. 12. 2026 (09:13): A.** **A** pro řez 5 (jednoduché, ověřitelný účet); B později spolu s kalibrací; NEMĚŘENO. |
| R5-41 | **Nová:** druhy bez dat (Kleiber, Nagy) | **A** `DailyEnergyNeedKJ`, `b` a `T` povinné datum, žádný odhad v kódu; B odhad z hmotnosti (Kleiber `70 · M^0,75` kcal, Nagy 1999 `4,21 · M^0,772` kJ/den pro eutheria) jako výchozí | **ROZHODNUTO Janem 14. 12. 2026 (09:13): A.** **A** pro řez 5 (obecné, bez skrytých výchozích hodnot); B až s M02 hmotností a Willage-source (Nagy dává pro laň 35 108 a pro vlka 12 040 kJ/den, rozpor s M03, 20.2). |
| R5-42 | **Nová:** seed ze `hunger:` a obnova ze stavu | **A** `hunger ≤ 50`: zásobník plný a `S = C · (1 − H / 50)`; `hunger > 50`: žaludek prázdný a `B = Bmax · (1 − (H − 50) / 50)`; stav, je-li zadán, má přednost; B jen stav bez seedu (přepsat 73 míst) | **ROZHODNUTO Janem 14. 12. 2026 (09:13): A** (mapování beze změny sedí i s násobicím tvarem, OVĚŘENO celou sadou, 21.5). **A**: OVĚŘENO prototypem na celé sadě (1 530 z 1 531 testů beze změny, 20.5). |
| R5-43 | **Nová:** jméno a umístění zásobníku energie (jediný nový prvek) | **A** hodnota `energy_store_kj` uvnitř `DigestionState` modulu `vyziva`; B samostatná hodnota `Energy` nebo `Nutrition`; C v `potreby` | **ROZHODNUTO Janem 14. 12. 2026 (09:13): A.** **A**: žádný nový typ; názvy `Energy`, `MaxEnergy`, `Nutrition` jsou plánované v TODODodo.md ř. 80 a v `Spolecne.md` ř. 382 jsou spojené se starým dopočtem únavy, proto se nepoužijí (20.1). |
| R5-44 | **Nová (revize 5):** úvahy (considerations) jako seznam dat u činnosti (každá: vstup, křivka, součin skóre, vzor Infinite Axis Utility) | A v řezu 5 jen jedna křivka na sílu potřeby (`NeedCurve`), seznam úvah později; B seznam úvah už v řezu 5 (nový typ úvahy, výčet vstupů, přepis `ComputeScore` na součin úvah, kompenzace počtu úvah) | **ROZHODNUTO Janem 14. 12. 2026 (09:46): A.** **A**: B přepisuje jádro skóre (riziko pro hashe a 1 531 testů), přidá aspoň 2 až 3 typy a vyžaduje rozhodnout vstupy (vzdálenost, cena, cíl) a kompenzaci; A dává křivku hned a B lze postavit nad `ResponseCurve` beze změny dat. NEMĚŘENO (B). |
| R5-45 | **Nová (revize 5):** křivka pro vzdálenost | A ponechat `DistanceFactor = 1 / (1 + d / HalfDistanceM)` (už je to křivka, hyperbola); B `ResponseCurve` nad normovanou vzdáleností (potřebuje normu, např. dosah vnímání, který řeší až M08 po řezu 6); C volitelná `DistanceCurve` s výchozím chováním dnešní hyperboly | **ROZHODNUTO Janem 14. 12. 2026 (09:46): A.** **A** v řezu 5: dnešní faktor je spojitý a datový (`HalfDistanceM`), normu vzdálenosti dá až hledání a paměť míst (M08); C by přidala parametry bez použití. |
| R5-46 | **Nová (revize 5):** kde žijí parametry křivky | A činnost (katalog `ActivityDefinition`, stejné pro všechny druhy); B druh (`SpeciesNeeds` podle potřeby); C činnost s přepisem pro druh | **ROZHODNUTO Janem 14. 12. 2026 (09:46): A.** **A** v řezu 5 (jedno místo, katalog už je data činností, 0 nových typů nad 5K); C až bude potřeba odlišit druhy (vlk a laň), návrh s R5-44. |
| R5-47 | **Nová (revize 5):** práh obnovy `StomachResumeFraction` v násobicím modelu | A ponechat 0,25 (rozhodnuto R5-38 A); B zrušit parametr (při plném žaludku je hlad 0, spouštěč Hunt, Eat a Feed nevznikne; −1 PAR) | **ROZHODNUTO Janem 14. 12. 2026 (09:46): A** (ponechat `StomachResumeFraction` 0,25; doporučení kontroly Q-02 přijato). Autor: **B**, ale jde proti čerstvě rozhodnutému R5-38, proto Jan (**kontrola b61e2c7: doporučení B je neoprávněné, doporučuji A**, viz konec řádku): OVĚŘENO, že prahy 0, 0,05 a 0,25 dávají u vlka i laně (faktor 0) stejné starty a 0 krátkých (21.3); příznak `RequiresStomachSpace` zůstává (R5-25 A). Do rozhodnutí plán drží A. **Kontrola b61e2c7 (Q-02):** tvrzení „spouštěč nevznikne“ neplatí, spouštěč je `urgency > 0`; 0 krátkých startů platí jen pro lineární křivku. Se křivkou 5K `Power` 0,25 bez prahu: vlk 71 krátkých z 185 startů, laň 39 z 76, s prahem 0,25 žádný (spuštěno). Parametr je jeden řádek PAR a chrání obecně každou data kombinaci (křivka, cena, váhy); jeho zrušení by šlo, jen pokud Jan zakáže nelineární křivky u Feed a Eat. |
| R5-48 | **Nová (revize 6):** kontrola příjem proti výdeji v datech druhu | A tvrdá kontrola `f ≥ 1,5` (výjimka při sestavení); B jen varování v datech (`f < 1`) a příznaky hladovění (`IsStarving`, `IsReserveDeclining`), žádná tvrdá kontrola; C žádná kontrola | **ROZHODNUTO Janem 14. 12. 2026 (09:50): B** (podle doporučení). Tvrdá kontrola by reálná data porušila (laň `f` 1,07); násobicí hlad skrývá pokles rezervy, proto příznak (OVĚŘENO 22.6). |
| R5-49 | **Nová (revize 6):** krátké starty zajíce s nelineární křivkou (obecně, z dat druhu) | A odvozený práh obnovy `max(StomachResumeFraction, MinMealHours · (v − r) / C)` s `MinMealHours` 0,25 h (PAR M06, PRACOVNÍ); B ponechat fixní 0,25 a nepovažovat 100 tiků za krátký start u druhů s malým žaludkem; C minimální délka krmení (běžící Eat nesmí skončit dřív než po `T / 4`) | **ROZHODNUTO Janem 14. 12. 2026 (10:21): A.** **A**: OVĚŘENO prototypem (22.5): zajíc, `Power` 0,25, rychlost 684 kJ/h: fixní 0 479 startů z toho 367 krátkých, fixní 0,25 271 a 157, odvozený 0,41 **196 a 0**; `Power` 0,5 28 a 0; vlk, laň a člověk mají odvozený práh 0,25, tedy beze změny (výpočet). Při příliš vysoké rychlosti (1 200 kJ/h) práh vyjde 0,87 (hlad průměr 24, rezerva plná): varování v datech, když práh > 0,9. B skrývá chování v metrice, C by šlo proti krmení přerušenému žízní. Rozhodnuto Janem 10:21: A (nový PAR M06, +1 člen `DecisionParameters`). |
| R5-50 | **Nová (revize 6):** jednotka, validace a přednost rychlosti žraní podle druhu | A `IntakeRateKJPerHour` v kJ/h v `SpeciesNutrition`, validace rychlost > `C / T`, druh s `vyziva` má přednost před konfigurací; B kg/h (potřeba energie potravy při každém kroku, rychlost závisí na potravě); C zlomek žaludku za hodinu (bezrozměrné, `rychlost / C`) | **A**: stav a příjem jsou v kJ, kg se dopočítá z potravy (u masa 502 kJ/100 g); B závisí na druhu potravy (tráva proti masu), C skrývá kapacitu. Hodnoty: vlk 26 406 (30 bodů, 14,4krát `C / T`), laň 10 152 (20 bodů, 8,4krát), člověk 3 156 (20 bodů, 2,0krát), skřet 2 736, zajíc 684 (3,2krát; PRACOVNÍ); vlk, laň a člověk beze změny proti testům. **ROZHODNUTO Janem 14. 12. 2026 (10:21): A, včetně upřesnění S-03** (rychlost žraní povinná v kJ/h jako datum druhu, validace rychlost > `C / T`). |
| R5-51 | **Nová (revize 6):** referenční potřeby zajíce (únava) při pastvě | A řez 5 je nechá (hladovění zajíce je důsledek potřeb, ne výživy) a test zajíce je jen na modulu výživy; B kalibrovat potřeby zajíce (únava, Rest) v M03 před řezem 5; C reference zajíce bere potřeby laně | **A**: OVĚŘENO: s referenčními potřebami zajíc tráví 70 až 76 % času v Rest, příjem 0,61 výdeje při každé rychlosti žraní a každém `T` (rychlost 6 000 kJ/h dává 0,84); s potřebami laně 0,99. Kalibrace potřeb zajíce patří do dat M03 (dotaz DQ-3). **ROZHODNUTO Janem 14. 12. 2026 (10:21): A.** |
| R5-52 | **Nová (revize 6, Jan 09:57 a 09:59):** rozsah optima rezervy: reference deficitu, startovací hodnota, rozsah v řezu 5, hlad nad horní mezí | **(a) reference deficitu:** A dolní mez optima (bez dat = start); B startovací hodnota; C horní mez. **(b) start:** A samostatné datum (dnešní `EnergyStoreDays`); B střed rozsahu. **(c) rozsah v řezu 5:** A jen data (`EnergyStoreMinDays` čte hladový vzorec, `EnergyStoreMaxDays` jen datum a PAR M03), bez postihů; B kód i s příznaky pásma; C nic. **(d) hlad nad horní mezí:** A neklesá (rezerva roste bez omezení); B klesá (satiace rezervou) | **ROZHODNUTO jen:** rezerva bez stropu, deficit zdola nula, start je optimální rezerva, optimum je rozsah jako data druhu (Jan 09:57 a 09:59). **ROZHODNUTO Janem 14. 12. 2026 (10:21): a A, b A, c A, d A.** OVĚŘENO prototypem (22.10.2): a) deficit od dolní meze dává hlad 50 v celém optimu, od startu 50 až 100 už pod startem, od horní meze 75 hned při startovní rezervě (zvíře uprostřed optima by trvale hladovělo); pastva a návrat rezervy jsou ve všech třech stejné. b) střed rozsahu by vlku (2 až 10 dní) změnil rozhodnutých 5 dní na 6. c) minimální rozsah změn (+2 řádky PAR M03). d) bez stropu vlk +240 % za 20 dní (jednou za 2 dny do plna), laň T 17 h 231 %, zajíc 188 % za 10 dní; obezitu řeší zdravotní řez. |
| R5-53 | **Nová (revize 6, NÁVRH Jana 10:06 až 10:11):** rezerva ve dnech vzorcem z velikosti a Odolnosti | **A** vzorec `max(1, (6 + bonus Odolnosti) · m)` (m: A0 0,5 až F 3,5, krok 0,5) jako výchozí hodnota při vytváření druhu bez dat, reálné datum druhu má přednost; Odolnost jedince relativně k průměru druhu a min a max jako data druhu až ve zdravotním řezu; B vzorec jako jediný zdroj; C bez vzorce, vše datum druhu | **ODLOŽENO Janem 14. 12. 2026 (10:21) do zdravotního řezu** včetně nesouladu velikostních tříd (Jan: zajíc A0, vlk A, laň nebo jelen B, pravidla DrD jelen C; repo: zajíc A, laň A, F chybí). Doporučení kontroly bylo A. Výpočet 22.10.4: zajíc 3,0 (bonus 0; s Odolností z repa 6 / −2 jen 2,0), vlk 6,0 (odhad z tuku asi 10,8), laň 9,0 (třída podle Jana B; z rozměrů repa A = 6,0), člověk 9,0 (tuk asi 35 dní), skřet 5,0 (bonus −1) nebo 6,0. Nejvíc ujíždí člověk (faktor asi 4), vlk (−45 %) a konce stupnice (velké třídy, nejmenší); víc než lineární tvar to dělá šířka tříd (třída A pokrývá 40násobek hmotnosti; skutečná doba roste asi jako M^0,36, z literatury, neověřeno). Třída velikosti se v repu dopočítává z rozměrů a F tam není (zajíc vychází A, laň A). V řezu 5 mají všech 5 druhů data, vzorec nic nemění. |

### 15.1 R5-23: rozhodnutý model a srovnání s variantami recenzenta
> **NAHRAZENO (14. 12. 2026, druhé rozhodnutí Jana, sekce 0.6 a 20):** model 1 bod žaludku = 2 body hladu a varianty R5-30 A až E už neplatí; text zůstává jako historie větve.

**ROZHODNUTO Janem 14. 12. 2026.** Původní návrh variant A až E a jejich tabulky jsou v historii větve (commit `8ea2dcb`); zde zůstává jen rozhodnutý model a jeho vztah k nim. Obecné veličiny: `g` denní přírůstek hladu, `T100 = 2 400 / g` h, `C` kapacita žaludku v kJ (pracovní data druhu), `e` energie potravy (kJ na 100 g).

| Pravidlo | Vzorec | Vlk | Jelen (laň) |
|---|---|---|---|
| Stupnice | hlad 0 až 100, žaludek 0 až 50, 1 bod žaludku = 2 body hladu | totéž | totéž |
| Jeden bod hladu v kJ | `C / 100` | 276 kJ | 45 kJ |
| Jeden bod žaludku v kJ | `C / 50` | 552 kJ | 90 kJ |
| Potrava na bod hladu (kg) | `C / 100 / (e · 10)` | 0,055 kg masa (502 kJ / 100 g), tj. 18,2 bodu na kg | bez energie a hmoty v datech světa, kg se neurčují |
| Plný žaludek | 100 bodů hladu | 27 600 kJ = 5,5 kg masa | 4 500 kJ |
| Z hladu 100, 75, 50, 30 se hlad 0 dosáhne při žaludku | `H0 / 2` | 50, 37,5, 25, 15 (OVĚŘENO prototypem) | 50, 37,5, 25, 15 (OVĚŘENO) |
| Trávení při `m = 1` | `g / 48` bodu žaludku za hodinu | 0,52 bodu/h, plný za 96 h | 2,08 bodu/h, plný za 24 h |
| Růst hladu bez jídla | `g / 24` bodu za hodinu (beze změny) | 1,04/h | 4,17/h |

**Janův příklad** (hlad 75, prázdný žaludek, hlad 0 při žaludku 37,5 z 50, tedy ze 3/4) platí přesně a je OVĚŘEN prototypem pro vlka i jelena. Důsledek (jen dřívější návrat hladu) plyne z invariantu `hlad + 2 · žaludek = konst.` při `m = 1`: po jídle z 75 se hlad vrátí na 75 právě když je žaludek prázdný, za `T100 · 75 / 100` h (vlk 72 h, jelen 18 h; OVĚŘENO křivkou trávení). Poté hlad roste i s prázdným žaludkem.

**Vztah k variantám recenzenta:** model je **varianta D** (`μ = ρ = K100 / C`, plný žaludek = 100 bodů), použitá i pro Eat (R5-19 B), proto odpadá nekonzistence Eat × Feed z původní tabulky 2. S **A-ρ při `ρ = 1`** se shoduje v normalizovaných bodech (plný žaludek pokryje celou stupnici hladu, hlad 0 z libovolného `H0` z prázdného žaludku), liší se v kJ: A-ρ by odvodilo `C = K100` (vlk 65 200 kJ, jeden bod hladu `κ` = 652 kJ), Jan ponechává kapacitu jako datum druhu (vlk 27 600 kJ) a bod hladu je `C / 100` (276 kJ). Cena: energetická bilance není 1:1 (R5-30). N-01 a N-02 jsou tím vyřešeny (hlad 0 je dosažitelný z každého hladu a hlad se po jídle trvale nezasekne na 68).

### 15.2 R5-30: vyvážení energie (návrhy variant, rozhodnutí patří Janovi)
> **NAHRAZENO (14. 12. 2026, druhé rozhodnutí Jana, sekce 0.6 a 20):** model 1 bod žaludku = 2 body hladu a varianty R5-30 A až E už neplatí; text zůstává jako historie větve.

**Zadání Jana (14. 12. 2026):** nesoulad energie musí být srovnán, energie vybalancována tak, aby to sedělo. **Zachovávám závazná rozhodnutí:** hlad 0 až 100 jednotně, žaludek 0 až 50, 1 bod žaludku = 2 body hladu, plný žaludek = 100 bodů hladu, kapacita je datum druhu, krmení končí hladem 0, plným žaludkem nebo vyčerpanou mrtvolou, Eat přes žaludek, plný žaludek blokuje Hunt i Feed. Vše je odvozeno z dat druhu (`E` = `DailyEnergyNeedKJ`, `g` = denní přírůstek hladu, `T100 = 2 400 / g` h, `C` = `StomachCapacityKJ`), žádná konstanta vlka.

**Příčina nesouladu (OVĚŘENO výpočtem a prototypem):** plný žaludek = 100 bodů hladu = energie `K100 = E · T100 / 24`. Pokud `C ≠ K100`, platí `ρ = K100 / C ≠ 1` a Eat přes žaludek (`C / 100` kJ na bod) dává ρ-krát víc bodů hladu než RULE.M03.EatConversion (`κ = E / g` = `K100 / 100` kJ na bod). Tři veličiny jsou tedy svázané **jednou identitou `C = E · T100 / 24`**, přitom mají různý status v M03: `hunger_time_multiplier` (→ `T100`) je **rozhodnuto**, `daily_energy_need` (`E`) a `stomach_capacity` (`C`) jsou **návrh** (pracovní). Jedna z nich se odvodí, nebo se dvě přiblíží. Při splněné identitě platí (OVĚŘENO v tabulkách níže): **(1)** Eat a Ingest dávají tytéž body hladu (poměr 1,00 u všech pěti druhů, tedy se vyřeší i dva převody v `vyziva`, M-03, číselně; kód zůstává dvěma cestami), **(2)** plný žaludek se při `m = 1` vyprázdní za `T100`, přesně za dobu, na kterou jeho energie pokryje výdej, **(3)** trávení při `m = 1` (`C · g / 2 400` kJ/h) je rovno výdeji `E / 24`.

**Co znamenají kg:** sloupec „kg masa“ je energie plného žaludku při jediné hustotě energie v datech repa (maso, 502 kJ / 100 g); rostlinná potrava nemá v datech světa energii ani hmotu, takže u jelena, zajíce a ostatních je to jen ilustrace, ne fakt o žaludku. Skutečné velikosti žaludků neznáme, kapacity jsou pracovní.

**Varianta 0 (srovnání): bez vyvážení**, stav plánu 32e4b01 (prototyp `Exp7`):

| Druh | E (kJ/den) | C (kJ) | kg masa na plný žaludek | hlad 0 → 100 (h) | vyprázdnění plného žaludku (h) | energie žaludku pokryje výdej (h) | body hladu na kg masa | Eat ÷ Ingest |
|---|---|---|---|---|---|---|---|---|
| vlk | 16 300 | 27 600 | 5,50 | 96,0 | 96,0 | 40,6 | 18,2 | 0,42 |
| jelen (laň) | 27 000 | 4 500 | 0,90 | 24,0 | 24,0 | 4,0 | 111,6 | 0,17 |
| zajíc | 3 200 | 800 | 0,16 | 16,0 | 16,0 | 6,0 | 627,5 | 0,38 |
| člověk | 13 150 | 6 000 | 1,20 | 48,0 | 48,0 | 11,0 | 83,7 | 0,23 |
| skřet | 11 400 | 5 000 | 1,00 | 48,0 | 48,0 | 10,5 | 100,4 | 0,22 |

Vlk: 30 bodů hladu za hodinu = 1,65 kg masa za hodinu.

**Varianta A: kapacita se odvodí z energie** (`C = E · T100 / 24` = `K100`; hlad, `T100` a `E` beze změny).

| Druh | E (kJ/den) | C (kJ) | kg masa na plný žaludek | hlad 0 → 100 (h) | vyprázdnění plného žaludku (h) | energie žaludku pokryje výdej (h) | body hladu na kg masa | Eat ÷ Ingest |
|---|---|---|---|---|---|---|---|---|
| vlk | 16 300 | 65 200 | 12,99 | 96,0 | 96,0 | 96,0 | 7,7 | 1,00 |
| jelen (laň) | 27 000 | 27 000 | 5,38 | 24,0 | 24,0 | 24,0 | 18,6 | 1,00 |
| zajíc | 3 200 | 2 133 | 0,42 | 16,0 | 16,0 | 16,0 | 235,3 | 1,00 |
| člověk | 13 150 | 26 300 | 5,24 | 48,0 | 48,0 | 48,0 | 19,1 | 1,00 |
| skřet | 11 400 | 22 800 | 4,54 | 48,0 | 48,0 | 48,0 | 22,0 | 1,00 |

Vlk: 30 bodů/h = 3,90 kg masa za hodinu (jako před modelem žaludku, shodné s EatConversion), mrtvola 60 kg = 4,6 plných nasycení z hladu 100.

**Varianta B: doba hladu se odvodí z kapacity** (`T100 = 24 · C / E`, tedy `g = 100 · E / C`; `C` a `E` beze změny; mění rozhodnutý `hunger_time_multiplier`: vlk 0,847, jelen 0,083, zajíc 0,125, člověk 0,228, skřet 0,219).

| Druh | E (kJ/den) | C (kJ) | kg masa na plný žaludek | hlad 0 → 100 (h) | vyprázdnění plného žaludku (h) | energie žaludku pokryje výdej (h) | body hladu na kg masa | Eat ÷ Ingest |
|---|---|---|---|---|---|---|---|---|
| vlk | 16 300 | 27 600 | 5,50 | 40,6 | 40,6 | 40,6 | 18,2 | 1,00 |
| jelen (laň) | 27 000 | 4 500 | 0,90 | 4,0 | 4,0 | 4,0 | 111,6 | 1,00 |
| zajíc | 3 200 | 800 | 0,16 | 6,0 | 6,0 | 6,0 | 627,5 | 1,00 |
| člověk | 13 150 | 6 000 | 1,20 | 11,0 | 11,0 | 11,0 | 83,7 | 1,00 |
| skřet | 11 400 | 5 000 | 1,00 | 10,5 | 10,5 | 10,5 | 100,4 | 1,00 |

**Varianta C: denní energie se odvodí z kapacity** (`E = 24 · C / T100`; hlad a `C` beze změny).

| Druh | E (kJ/den) | C (kJ) | kg masa na plný žaludek | hlad 0 → 100 (h) | vyprázdnění plného žaludku (h) | energie žaludku pokryje výdej (h) | body hladu na kg masa | Eat ÷ Ingest |
|---|---|---|---|---|---|---|---|---|
| vlk | 6 900 | 27 600 | 5,50 | 96,0 | 96,0 | 96,0 | 18,2 | 1,00 |
| jelen (laň) | 4 500 | 4 500 | 0,90 | 24,0 | 24,0 | 24,0 | 111,6 | 1,00 |
| zajíc | 1 200 | 800 | 0,16 | 16,0 | 16,0 | 16,0 | 627,5 | 1,00 |
| člověk | 3 000 | 6 000 | 1,20 | 48,0 | 48,0 | 48,0 | 83,7 | 1,00 |
| skřet | 2 500 | 5 000 | 1,00 | 48,0 | 48,0 | 48,0 | 100,4 | 1,00 |

**Varianta D: přiblížení obou návrhových hodnot** (`K100' = √(K100 · C)`, tedy `C' = K100'` a `E' = 24 · C' / T100`; hlad a `T100` beze změny; geometrický průměr je mechanické pravidlo bez biologické opory, jde o kompromis).

| Druh | E (kJ/den) | C (kJ) | kg masa na plný žaludek | hlad 0 → 100 (h) | vyprázdnění plného žaludku (h) | energie žaludku pokryje výdej (h) | body hladu na kg masa | Eat ÷ Ingest |
|---|---|---|---|---|---|---|---|---|
| vlk | 10 605 | 42 421 | 8,45 | 96,0 | 96,0 | 96,0 | 11,8 | 1,00 |
| jelen (laň) | 11 023 | 11 023 | 2,20 | 24,0 | 24,0 | 24,0 | 45,5 | 1,00 |
| zajíc | 1 960 | 1 306 | 0,26 | 16,0 | 16,0 | 16,0 | 384,3 | 1,00 |
| člověk | 6 281 | 12 562 | 2,50 | 48,0 | 48,0 | 48,0 | 40,0 | 1,00 |
| skřet | 5 339 | 10 677 | 2,13 | 48,0 | 48,0 | 48,0 | 47,0 | 1,00 |

Vlk: 30 bodů/h = 2,54 kg masa za hodinu.

**Varianta E: energetická rezerva těla mimo žaludek** (zvažováno, nenavrhuji pro řez 5). Žaludek by nesl jen část energie a zbytek `K100 − C` by kryla rezerva (tuk, hmotnost), která se spotřebovává a doplňuje trávením. Nekoliduje se závaznými rozhodnutími, ale vyžaduje nový stav v M03 (rezerva v kJ, vazba na hmotnost a M12 vyhladovění), mění význam hladu (už by nebyl jen energetický deficit) a **neřeší** rozdíl dvou převodů ani poměr ρ, jen mu dává fyzický význam. Patří do pozdějšího řezu M03; do plánu se zapíše jako odložené.

**Dopady variant** (kde je OVĚŘENO, jde o běh celé sady `Willage.Organism.Tests` na kopii repa s upravenými referenčními daty, 14. 12. 2026):

| | 0 | A | B | C | D |
|---|---|---|---|---|---|
| Měněná data | nic | 5 hodnot `stomach_capacity` (návrh) | 5 hodnot `hunger_time_multiplier` (**rozhodnuto**) | 5 hodnot `daily_energy_need` (návrh) | 5 hodnot `stomach_capacity` i `daily_energy_need` (návrh) |
| Testy repa (OVĚŘENO) | 1 531 OK | **1 531 OK, 0 chyb** | 1 517 OK, 14 chyb (M03: sazby hladu po druzích, denní hlad, násobek času, kritická hladina, 2 Eat) | 1 529 OK, 2 chyby (Eat člověk 13 150 a vlk 16 300 kJ, pevné hodnoty v testu) | 1 529 OK, 2 chyby (stejné 2 Eat) |
| Scénáře a rigy řezu 3 | beze změny | beze změny (kapacitu nečte žádný test, grep OVĚŘEN i během) | scénáře projdou, ale hladové doby se mění (jelen 4,0 h z 0 na 100, start Feed či Eat při hladu asi 24 po asi 1 h; ODHAD z čísel, herní dopad NEMĚŘENO) | beze změny (`E` čte jen `VyzivaModule.Eat`) | beze změny |
| M03 spec | beze změny | PAR `stomach_capacity` (hodnoty, status, src), nové RULE `StomachCapacity` (`C = E · T100 / 24`); EatConversion beze změny | PAR `hunger_time_multiplier`, `reference_hunger_hours` (referenční člověk už by nebyl 48 h), kritické hodiny, tabulka sazeb | PAR `daily_energy_need`, tabulka dat | PAR obě, tabulka dat |
| EatConversion a dva převody (M-03) | liší se druhově (0,42 vlk až 0,17 jelen) | **totožné** (1,00) | totožné | totožné | totožné |
| Trávení při `m = 1` | vlk 287,5 kJ/h proti výdeji 679 | = výdej `E / 24` | = výdej | = výdej | = výdej |
| Dopad na Feed | vlk 1,65 kg/h | vlk 3,90 kg/h | 1,65 kg/h | 1,65 kg/h | 2,54 kg/h |
| Realismus dat | kapacity pracovní | kapacity velké (vlk 65 200 kJ, člověk 26 300 kJ; ODHAD, bez zdroje) | hlad extrémně rychlý u malých (jelen 4 h) | `E` člověka 3 000 a laně 4 500 kJ/den (ODHAD: pod obvyklým řádem pro tyto druhy, mimo data) | oba kompromisní |

**Doporučení (jedno): A**, neschváleno za Jana. **Proč:** (1) nemění rozhodnuté hodnoty ani řez 3 (OVĚŘENO: 0 chyb z 1 531), (2) mění jen `stomach_capacity`, který má status návrh a žádný test ho nečte, (3) ponechává `E` (nejblíže veličině, kterou lze doložit) a `T100` (rozhodnuto), (4) srovná Eat a Ingest na tytéž body hladu, takže přepnutí převodu v 5B (9.2 bod 3) nemění množství snězené hmoty, (5) trávení při `m = 1` pak přesně odpovídá výdeji (`E / 24`) a R5-27 A má přímý energetický význam. **Cena:** kapacity jsou velké a nepodložené (DQ-1 se neposílá), plný žaludek vlka je 13 kg masa. Pokud Jan důvěřuje kapacitám víc než `E`, je to **C** nebo kompromis **D**; B nedoporučuji (mění rozhodnuté a je nejdražší). **Implementace pravidla (obecně, bez konstant):** kapacita zůstává datem druhu v konfiguraci, ale u referenčních druhů ji test hlídá proti identitě (`|C − E · T100 / 24| / C < 1e-6`); u cizích druhů s jiným `C` je odchylka dovolená a poměr `ρ` zůstane druhově závislý (dokumentováno v DEV).

**Co se po rozhodnutí přepíše:** čísla v 5.7, 7.2, 15.1 a řádcích R5-17, R5-21, R5-27 (kJ/h), M03 podle tabulky dopadů, DEV 6 a 6a a případně PAR `stomach_capacity` v 7.1; kód se nezačíná.

## 16. Kontrola plánu (nezávislý skeptický recenzent, 14. 12. 2026)

*Poznámka k revizi: sekce 16 popisuje plán před rozhodnutími Jana z 14. 12. 2026 (sekce 0). Nález K-01 je vyřešen rozhodnutím R5-15 C, K-14 rozhodnutím R5-04 B; stanoviska k R5-04, R5-05, R5-08, R5-09, R5-10 níže jsou překonána sekcí 15.*

Kontroloval jsem plán na `m06-rez-5` HEAD `1a29f8c` nad `main` `c2feb9d`, klon `/workspace/audit-3a-clone`. Značení: **OVĚŘENO** = přečteno v kódu a docs nebo spuštěno, **TVRZENO** = převzato z plánu bez ověření, **NEOVĚŘENO** = nešlo ověřit.

### 16.1 Verdikt

Plán lze předložit Janovi **po provedených opravách této sekce** a s jedním novým rozhodnutím **R5-15** (nález K-01). Kód se nezačíná, dokud Jan R5-15 nerozhodne, protože bez něj jsou očekávání SCN.10 a akceptační kritérium 3 v reálné smyčce nesplnitelná.

### 16.2 Co sedí (OVĚŘENO)

- Baseline: `dotnet run -c Release --project cs/Willage.Organism.Tests` dal **OK 1531, chyb 0**; `kontrola_shody.py` a `--self-test` exit 0 (14 mutací); 118 řádků výčtu veřejných typů = 117 typů (`DecisionModule` dvakrát).
- Přechody TR.Feed.01 až 03 a stavy ST.Feed.* odpovídají X8 (`KONCEPT_ORGANISMU.md` ř. 614 až 620); v `WorkflowTransitions` ani v grafu vlka nejsou (graf vlka je jen WF.Hunt, 33 přechodů, takže doplnění Feed je změna generátoru, ne jen přegenerování).
- Test `HuntCatchTemporaryPause` je na `ActivitiesTests.Slice4A.cs` ř. 821 až 849, SCN.08 aserce `HuntPaused` na `ActivitiesTests.Slice4B.cs` ř. 389 až 400, předpoklad hranice (`RemoveEntity` po úlovku) ř. 318 až 323; `TODO(řez 5)` a `SetHuntPauseUntil` v `CompleteHuntCaught` ř. 887 až 891; přeskočení Feed v `DecisionModule.Assembly.cs` ř. 50 až 55.
- Kapacita: `MaxRegularCandidates` = 15; `AddRegular` při plném bufferu zahodí kandidáta, který by přišel za konec, takže Feed za Hunt při 15 a více kořistech vypadne z kandidátů; Feed před Hunt ho zachová. Skóre: cena Feed (0,3+0,1+0,3)/3 = 0,233, Hunt (0,5+0,5+0)/3 = 0,333, tedy Feed u mrtvoly vede, pokud není mrtvola výrazně dál než kořist.
- Riziko B u R5-03 je skutečné: Hunt se drží až od prvního kroku mimo Start (`IsHeldIntent`), takže bez mrtvoly v přepočtu tiku úlovku by se po úlovku mohl zvolit nový Hunt a krmení by se odložilo.
- Počty dopadu na testy: `ActivityIds.Hunt` 91 výskytů v 10 testovacích souborech, `DecisionConfiguration.Default` 7, `new ActivitiesModule(` 9 (všechno sedí).
- Předávací seznam řezu 4 (PLAN_M06_REZ4 4.6, 7, sekce 10 bod 8) je v plánu pokrytý včetně pěti náležitostí DEV.128; O4-04, O4-05, O4-10 jsou převzaty.
- Cyklus závislostí nevzniká: `vyziva` závisí na `potreby` (povinně) a `anatomie` (volitelně), na `cinnosti` ne. Nový typ `IWorldCarcassAccess` je nutný, pokud se drží zásada ZASADY_API sekce 4 „svět jen odpovídá“; alternativa je zápis přes `IWorldQuery`, která by tu zásadu porušila u všech čtenářů.
- Číselné vstupy z kódu: 16 300 kJ vlk (`ReferenceCreatures.WolfNutrition`), hlad 0 → 100 za 96 herních hodin (48 h krát `hungerMult` 2), 25 bodů za den, 600 tiků na herní hodinu, 28 800 tiků = 48 herních hodin.
- Citace rozporu R5-09 jsou v sekci 2.4 bod 5 doplněny přesně (řádky v `ROZHODNUTI.md`, M03, ZADANI_KOD_M03).

### 16.3 Nálezy

| ID | Závažnost | Stav | Nález a oprava |
|---|---|---|---|
| K-01 | **Vysoká** | OVĚŘENO experimentem | Krmení v běžící smyčce skončí **přerušením rozhodováním**, ne `Sated`. Feed není držený, takže každá kadence (1 s) přepočítá skóre; jakmile skóre Feed klesne na 0 (cena 0,233, tedy hlad asi 24 při vzdálenosti k mrtvole blízko nuly), vyhraje fallback Idle (práh proti Idle). Experiment: vlk s hladem 80 a zdrojem Eat (cena 0,2) s `Decision.Update` a `StepActivity` v každém tiku jedl jen do hladu 20 a pak se střídal Eat a Idle zhruba každých 330 tiků (`/tmp/exp5`, klon nedotčen). Stávající testy Eat to nevidí, protože volají jen `StepActivity`. Důsledek: SCN.10 („hlad z 80 na 0, konec `Sated`“), akceptační kritérium 3, R5-08 A a „1 140 tiků“ jsou v plánu nesplnitelné a `Sated` je mrtvá větev. Oprava v plánu: popsáno u SCN.10, kritéria 3, R5-08, R5-10 a nový návrh **R5-15**. Rozhodnutí neměním. Stejná vlastnost už dnes platí pro Eat u jelena (mimo rozsah řezu 5, jen poznámka). |
| K-02 | Střední | OVĚŘENO | Energie masa 550 kJ / 100 g byla **odhad bez zdroje**; repo má zdroj **502 kJ / 100 g** (`ZADANI_KOD_M03.md` ř. 287). Opraveno v 7.2, R5-05 a rizicích: 7,7 bodu/kg, 10,4 kg a asi 1 250 tiků místo 8,4, 9,5 a 1 140. Hodnoty 60 kg (podíl jedlé hmoty je vymyšlený, `yield_mass_fraction` je ve spec `neurceno`) a 5 kg/h jsou **vymyšlené pracovní hodnoty**, označeno. |
| K-03 | Střední | OVĚŘENO grepem a čtením | Dopad na testy je **podhodnocen**. Chyběly: rigy s vlastní konfigurací rozhodování (Slice4A ř. 890, 935, 1040 až 1063), Slice4B ř. 59, 143, 217, 233, šest testů s `Caught` ve Slice4A plus Audit4A ř. 101 a Slice4B ř. 317, `WolfDecision` v Audit4A ř. 157 a Slice4A ř. 395. Tři záporné testy složení (Slice4A ř. 312 až 324) by s R5-12 A zůstaly **falešně zelené** (výjimka z jiného důvodu). Testy ř. 267 až 308 jsou jen na úrovni konfigurace a nedotčené. Odhad 8 až 12 míst opraven na 15 až 20; tabulka 10.3 doplněna. |
| K-04 | Střední | OVĚŘENO | `ProgressFor` Feed „1 − hlad / hlad na začátku záměru“ potřebuje nový skrytý stav, ale plán říká „žádný nový klíč, `ActivitiesState` se nemění“ (ten má 8 členů a hlad na začátku v něm není). Opraveno na `1 − Hunger / 100` jako u Eat (9.1 bod 4, O5-01). |
| K-05 | Střední | OVĚŘENO čtením | Sekce 6.3 a test „dva lovci, jedna kořist ve stejném tiku“ tvrdily, že druhý lovec dostane `false` z `TryReportKill`. `StepHunt` čte `TryGetEntity` a úlovek hned ohlašuje, takže druhý lovec kořist už ve světě nevidí a vzdá se podle R4-09. Opraveno (6.3, 10.2). `false` se testuje přímo na stubu. |
| K-06 | Nízká až střední | OVĚŘENO | Chybí validace, že `IVyziva.Needs` je tatáž instance jako `Decision.Needs`; při jiné instanci by hlad klesal jinde, než ho čte krok, a krmení by běželo do vyčerpání mrtvoly. Doplněno do R5-12. |
| K-07 | Nízká | OVĚŘENO | `WolfNutrition` (16 300 kJ) i `WolfNutritionModule()` v `ReferenceCreatures.cs` **už existují** (ř. 64, 120); plán tvrdil „nová `WolfNutrition`“. Opraveno v 10.3 (chybí jen instance modulu v rigu). |
| K-08 | Nízká | OVĚŘENO | Kontrola `RemainingMassKg > 0` přímo v sestavování by byla druhově specifické větvení v obecném modelu. Doporučení: svět nastaví `Available = false` u vyčerpané mrtvoly (`SourceValid` i sestavování už `Available` čtou). Text 5.2 opraven; zda se tak rozhodne, je detail implementace. |
| K-09 | Nízká | OVĚŘENO | „Hlad 0 vypne spouštěč“ je nepřesné: `TriggerMet` je nesplněn jen při naléhavosti přesně 0, v dalším tiku hlad vyroste. Skutečná brzda je skóre ≤ 0 (práh proti Idle). Opraveno v R5-11 a SCN.10; závěr R5-11 A tím nezměněn. |
| K-10 | Nízká | OVĚŘENO | Další odchylky od specifikace do sekce 11: (a) X8 TR.Feed.03 obsahuje „přerušeno“, plán vede přerušení stávající cestou; (b) `M14.OP.ConsumePart` při nadměrné hmotě hlásí chybu, `ConsumeCarcass` ořezává; (c) `PAR.M14.carcass_lifetime_s` má jednotku „herní s“, plán mluví o hodinách a tikách (48 h = 172 800 herních s = 28 800 tiků), jednotku při zápisu PAR sjednotit. Nová DEV číslovat od DEV.140 a upravit řádek se seznamem DEV v X12 (ř. 1114). Doplněno (a), (b) jako položky 8 a 9. |
| K-11 | Nízká | OVĚŘENO | „Feed se tiše zahodí“: zahození se zapíše do počtu `droppedCandidates`, kandidátem v trace Feed není. Text 5.2 upřesněn. Při 15 kořistech stejně vypadne i Drink a Rest (stávající chování, mimo rozsah, Feed před Hunt to nemění). |
| K-12 | Info | OVĚŘENO čtením | Kontrola „kapacita 16 kandidátů, InlineArray“: Feed nepřidává pole do `TraceCandidate`, rovnost `DecisionTrace` z mini řezu 4B se Feed nedotýká. Export/Import uprostřed krmení: žádný nový klíč, hmota a energie jsou ve světě; test v plánu je dostačující, pokud ověří i pokračování po `ImportState` v témže kroku. |
| K-13 | Info | OVĚŘENO čtením | Krok Feeding čte energii z `TryGetNearestResource` (nejbližší mrtvola, ne podle id). Aby se hmota a energie nebraly ze dvou různých mrtvol, musí krok použít výsledek téhož dotazu, který prošel `SourceValid`. Doplněno do 6.1. |
| K-14 | Info | OVĚŘENO | Janovo rozhodnutí o jednotce „body za herní hodinu“ platí pro **Eat a Drink** (PLAN_M06_REZ3 ř. 356). R5-04 A zavádí pro Feed druhou jednotku (kg za herní hodinu), což není porušení, ale Jan by o tom měl vědět výslovně. |

NEOVĚŘENO: výkon a 0 B budoucího kódu krmení (kód neexistuje), rozšíření generátoru grafu na 36 přechodů, a stav varování buildu (jen test běh proběhl, výstup buildu jsem neinspektoval).

### 16.4 Provedené opravy v plánu

Opraveny jen faktické chyby a nejasnosti: sekce 7.2, R5-05, rizika (čísla a zdroj), 5.2 (zahození, `RemainingMassKg`), 6.1 (energie z jednoho dotazu), 6.3 a 10.2 (dva lovci), 9.1 a O5-01 (postup), 10.3 a 10.4 (dopad na testy), 10.2 a 10.5 (podmíněnost SCN.10 a kritéria 3), R5-08, R5-10, R5-11, R5-12 (poznámky), 2.4 bod 5 (přesné citace), sekce 11 (položky 8 až 10), hlavička a nadpis sekce 15. Přidán návrh R5-15. Zásadní doporučení R5-01 až R5-14 jsem nepřepsal.

### 16.5 Stanovisko k doporučením R5-01 až R5-15

| ID | Stanovisko | Důvod |
|---|---|---|
| R5-01 | Souhlas (B) | Jedna větev na řez podle workflow Jana, mezi-audit po 5A chytí chyby kontraktu světa dřív. |
| R5-02 | Souhlas (A) | Úzká zápisová služba je nejmenší povrch a drží zachování hmoty; typ je nutný při zachování zásady „svět jen odpovídá“. |
| R5-03 | Souhlas (A) | Riziko odložení krmení novým honem je ověřené (`IsHeldIntent`); Feed vede proti Hunt na jinou kořist. |
| R5-04 | Souhlas (A) s výhradou | Hmota a energie dávají smysl pro převzetí, ale Jan má výslovně potvrdit druhou jednotku kg za herní hodinu (K-14) a energii 502 kJ / 100 g (K-02). |
| R5-05 | Souhlas jako PRACOVNÍ | 5 kg/h je vymyšlená hodnota bez zdroje; přepočet opraven na asi 1 250 tiků (K-02). |
| R5-06 | Souhlas (A) | Pevná doba je doporučení X11; jednotku „herní s“ v PAR M14 sjednotit (K-10). |
| R5-07 | Souhlas (A) | V1 má osamělé vlky bez výlučnosti (OPEN.01 A); souběh řeší svět pořadím kroků. |
| R5-08 | Nesouhlas, dokud není R5-15 | Hlad ≤ 0 je při nedrženém Feed nedosažitelný, `Sated` by byla mrtvá větev (K-01). |
| R5-09 | Souhlas (A), ale rozhodnout musí Jan | Citace ukazují skutečný rozpor („až s mrtvolou“ proti „bez zásobníku“); žaludek vlka 27 600 kJ je asi 5,5 kg masa, hlad 80 → 0 chce 10,4 kg, takže zásobník by měl hmatatelný herní dopad. |
| R5-10 | Podmíněný souhlas | A platí jen při volbě A v R5-15; jinak držet Feed (K-01). |
| R5-11 | Souhlas (A) | Zdůvodnění opraveno: brzdou je skóre ≤ 0, ne spouštěč (K-09). |
| R5-12 | Souhlas (A) | Doplněna kontrola stejné instance `Needs` (K-06); počítat s úpravou 15 až 20 testovacích míst a třemi falešně zelenými testy (K-03). |
| R5-13 | Souhlas (B) | `Default` s prováděním nic nesestavuje, přidání Feed by jen měnilo trace. |
| R5-14 | Souhlas (A) | Spec se nemění potichu (ZASADY_API 8). |
| R5-15 | Nový, doporučení B | Viz K-01; rozhodnutí patří Janovi. |

## 17. Kontrola revize (d8c0f10)

Nezávislý skeptický recenzent, 14. 12. 2026, klon `/workspace/audit-3a-clone`, HEAD `d8c0f10` (větev `m06-rez-5`), srovnáno s předchozí verzí `046951e` (K-01 až K-14) a `main` `c2feb9d`. Značení: **OVĚŘENO** = přečteno v repu nebo změřeno vlastním během, **TVRZENO** = převzato od autora bez vlastního ověření, **NEOVĚŘENO** = nešlo ověřit. Experimenty jsem opakoval v kopii `/tmp/exp5c` (mimo repo, kopie autorova `/tmp/exp5b` s mými dodatky); prototyp není kód plánu.

### 17.1 Verdikt

**Spustit až po opravách a po rozhodnutí Jana o R5-23 až R5-26.** Základ plánu (zápisová služba světa, DEV.128, WF.Feed, zásobník) drží; dvě věci blokují start kódu: vztah hladu a žaludku (N-01, N-02, R5-23) a chybějící brzda lovu při plném žaludku (N-03, R5-25). Baseline: `dotnet run -c Release --project cs/Willage.Organism.Tests` na `d8c0f10` **OK 1531, chyb 0** (OVĚŘENO vlastním během); `kontrola_shody.py` exit 0, `--self-test` exit 0 (spuštěno po commitu, sekce 17.5). Build jsem neinspektoval (jen varování CS8509 podle plánu, TVRZENO).

### 17.2 Co sedí (OVĚŘENO)

- Rozhodnutí Jana 14. 12. 2026 plán respektuje v sekcích 0 a 3.1 (R5-15 C, R5-04 B, R5-09 B, pach jen data, hledání a výměna informací odloženy). Jediná textová chyba byla zastaralá řádka R5-04 v tabulce sekce 15 (doporučení A), opraveno (N-13).
- Přepočet vlka z kódu: `GetDailyGrowthAtAverageActivity(Hunger)` = 25, 1 kg při 502 kJ / 100 g = 5 020 kJ = **7,70 bodu**, 100 bodů = **12,99 kg** = 65 200 kJ, plný zásobník 27 600 kJ = **42,3 bodu** (`ReferenceCreatures.cs` ř. 64, `VyzivaModule.cs` ř. 41 až 44; spuštěno v `/tmp/exp5c`).
- Pach: `StimulusRules.EffectiveSmellRadius` (`StimulusRules.cs` ř. 26) a `SpeciesPerception.SmellOutputRadiusM` (`SpeciesPerception.cs` ř. 17, 75; `PerceptionModule.cs` ř. 105) existují; strop 150 m = 10 + 5 · 28 h (28 h < 48 h doba trvání) sedí; organismus pole nečte, regresní test 500 m dává smysl, protože `TryGetNearestResource` nemá dosah (N-12).
- Pevné hashe logů v testech nejsou (grep na `0x`, `expectedHash`, `GoldenHash` prázdný), determinismus se testuje porovnáním dvou běhů; faktor 1 u ostatních činností nemění jejich skóre (OVĚŘENO čtením `ComputeScore`).

### 17.3 Nálezy

| ID | Závažnost | Stav | Nález, důkaz a oprava |
|---|---|---|---|
| N-01 | **Vysoká** | OVĚŘENO (kód, spec, výpočet) | Kapacita zásobníku vlka (27 600 kJ) pokrývá jen 42,3 bodu stupnice hladu 100 (`ReferenceCreatures.cs` ř. 64; stupnice = 4 dny energie = 65 200 kJ). Z hladu nad 42 se jedním krmením hlad 0 a `Sated` nedosáhne, což plán v 5.7 přiznává, ale zároveň doporučuje R5-16 A, R5-17 B, R5-18 A, R5-21 A, které rozpor neřeší. Stejný rozpor mají všechny druhy (poměr stupnice ku kapacitě ρ: vlk 2,36, zajíc 2,67, člověk 4,38, skřet 4,56, jelen 6,0; plný žaludek 16,7 až 42,3 bodu). Spec významu hladu k žaludku nic neříká (M03 ř. 5, 94; `ROZHODNUTI.md` ř. 190, 195, 421). Řešení: nový návrh **R5-23** (sekce 15.1) s variantami A až E a poměrem ρ, obecně z dat druhu. |
| N-02 | **Vysoká** | OVĚŘENO měřením a výpočtem; číselný průběh ODHAD | Doporučení R5-17 B (rychlost trávení = `DailyEnergyNeedKJ / 24`) je neutrální: při okamžitém poklesu hladu platí `H + obsah / κ = konst.`, takže hlad nelze dlouhodobě snížit pod `100 − 100 / ρ`, ať je mrtvola jakkoli velká. Měřeno v `/tmp/exp5c` (hlad 100, mrtvola 5 000 kg, prototyp s hysterezí 25 %, 60 herních hodin): rychlost 679 kJ/h dá ustálený hlad **asi 68** (67,9 až 68,4), `Sated` nikdy; rychlost 2 300 kJ/h (3,4 násobek výdeje) kolísá mezi asi 3 a 28. Pozn.: absolutní hodnota 68 je zatížena chybou prototypu v N-04, závěr „pod asi 58 nikdy“ je výpočet. Konzistence s R5-04 B (trávení hlad neovlivňuje, jen uvolňuje místo) platí, ale pak trávení určuje jen to, jak často lze jíst; k čemu je trávení, je tedy otázka R5-23/R5-26. Oprava: R5-17 B označeno jako podmíněné, nový návrh **R5-26** (rychlost jako násobek výdeje `m`), dotaz DQ-1. |
| N-03 | Střední až vysoká | OVĚŘENO čtením | Plný žaludek brzdí jen Feed (plán 6.3, 5.7). Hunt má v `DecisionModule.Assembly.cs` ř. 329 až 337 jen `HuntPaused` a `Fatigued`; po odstranění pauzy po úlovku (R5-11 A, DEV.128) a při hladu po plném žaludku (vlk 57,7 při A) má Hunt skóre `0,577 − 0,333 > 0`, takže vlk s plným žaludkem zabíjí další kořist, kterou nemůže sníst (Feed je blokovaný). Tvrzení v R5-11 „nízký hlad vypne Hunt“ platí jen při hladu pod asi 33. Oprava: nový návrh **R5-25** (obecná brzda přes katalog, ne vlčí výjimka). |
| N-04 | Střední | OVĚŘENO měřením | Hystereze R5-18: blikání Feed/Idle při prahu 5 % **reprodukováno** (střídání po 70 až 80 tiků od tiku 920). Při prahu 25 % se v mém dosazení do prototypu (nový kandidát blokován při volném místě pod 25 %) **běžící Feed zastavil** při volném místě 24,6 % (tik asi 1 570), i když plán tvrdí „běžící Feed jen volné místo > 0“. Příčina není dohledána do kódu; hodnota příznaku `validateTarget` evidentně nerozlišuje běžící záměr. Oprava: R5-18 doplněno, že výjimka musí být podle `CandidateOrigin.Current` a mít test ve fázi 5B (běžící Feed projde tikem, kdy volné místo klesne pod práh). |
| N-05 | Střední | OVĚŘENO čtením (měření autora TVRZENO) | Vzorec: v kódu je `priority − WeightedCost` (vážený průměr, `ActivityDefinition.cs` ř. 218), `cena / 3` jen při stejných vahách. Změna **není jeden řádek**: `ComputeScore(in IntentCandidate)` nemá definici činnosti; prototyp přidal 3 řádky s lineárním `TryGetActivity` (bez alokace). Doporučeno nést faktor v cenových polích kandidáta s původem `Current` při sestavení (`ExistingIntentOption`), `ComputeScore` beze změny. Odložený Feed po L2 Restu (původ Deferred) platí plnou cenu: po Restu při hladu pod asi 24 nepokračuje (čtením, neměřeno). Hashe a determinismus: ostatní činnosti k = 1 mají skóre identické, prototyp: 1 526 z 1 531 testů prošlo, 5 chyb viz N-10. Opraveno v 5.6. Vzorec je obecný (žádná konstanta vlka). |
| N-06 | Střední | OVĚŘENO měřením (L2) a čtením (L1, L2), částečně neměřeno | Faktor 0 neblokuje nutné činnosti: L1 a L2 jsou vrstvy před skórem (`DecisionModule.cs` ř. 178 až 186, 224 až 262) a Feed není držený. **Měřeno v `/tmp/exp5c`:** po přidání únavy v tiku 300 (stupeň Collapsed, +80 až +800 bodů) přejde Feed v témže tiku na Rest, stejně pro faktor 0 i 1; při stupni Exhausted (+50) Feed pokračuje. Stupeň FullyExhausted přesně nezasažen (přeskok Exhausted → Collapsed mezi 50 a 80 body), spoléhá se na kód. Po vynuceném Restu se Feed za 12 000 tiků nevrátil (Rest běžel celou dobu, neanalyzováno). Vedlejší účinek faktoru 0: Feed vítězí nad Drink, dokud žízeň nepřeroste hlad (žízeň 90 při hladu 100: pití až po 920 tiků krmení; omezeno dobou krmení). Neměřeno: přerušení běžícího Feed žízní uprostřed krmení (autor: tik 2 970, TVRZENO). |
| N-07 | Nízká | OVĚŘENO | Počty: `kontrola_shody.py` na `main` a na větvi: **50** řádků tabulky přechodů, **41** řádků PAR. Plán píše 53 (= 50 + 3 řádky TR.Feed, správný cíl) a „PAR 42“ jen v předchozí verzi `046951e` (ř. 557 starého textu); `d8c0f10` má „PAR počet podle nových řádků“. Správně: po 3 nových řádcích PAR M06 **44** (45 při R5-17 A); graf vlka 33 + 3 = **36**; self-test 14 + 1 = **15** mutací. Opraveno v kritériu 9. |
| N-08 | Nízká | OVĚŘENO | `grep` ze `ZASADY_API.md` 1.10 dá 118 řádků, duplicita jen `DecisionModule` (partial), tedy **117 typů** na `main`. Po řezu 5 bude řádků 119 a typů 118; plán 5.5 počítá +1 (`IWorldCarcassAccess`), ale stav výživy může přidat další veřejný typ (N-09). Doplněno do kritéria 10. |
| N-09 | Střední | OVĚŘENO grepem a čtením | `IVyziva` má **jedinou implementaci** `VyzivaModule`; žádná testovací implementace neexistuje (`TestModule.cs` ř. 22 je jen komentář), dopad „každá testovací implementace“ je tedy nulový. Skutečný dopad je jinde: `VyzivaModule.OwnedValues` je prázdné a statický `Descriptor` bez klíčů, `OrganismDefinition.cs` ř. 122 a 151 porovnává deklaraci s modulem, `ReferenceCreatures.cs` ř. 189 a 193 `Descriptor` používají (následují automaticky). `ExportState` mají jen `DecisionModule` a `ActivitiesModule`; `potreby` ani `pohyb` ho nemají, stav se obnovuje parametry konstruktoru (vzor `PotrebyModule(..., hunger:, thirst:)`). Plánované „Export/Import `vyziva`“ proto buď přidá nový veřejný typ stavu (+1 typ, nezapočten v 5.5), nebo se použije vzor parametrů konstruktoru. Doporučení: konstruktorové parametry, bez nového typu; patří k R5-20. |
| N-10 | Nízká | OVĚŘENO měřením | 2 chyby integračního testu 4B (`ActivitiesTests.Slice4B.cs` ř. 485, zpoždění 0 a 30) **příčina nalezena:** `huntHeld` zůstane `true`, ale počet událostí `IntentSelected` s Hunt je **2 místo 1** (měřeno, zpoždění 0: tik 543, zpoždění 30: tik 569). Po úlovku už nebrání druhému lovu pauza a scénový harness (`HuntScene.Step`, ř. 315 až 322) odstraní jelena a nastaví `DeerAlive = false` až po kroku, takže v tiku úlovku přepočet znovu zvolí Hunt. Je to potvrzení rizika R5-03 (ohlášení usmrcení musí proběhnout před `NotifyEvent` a svět musí kořist odebrat ve stejném kroku) a důvod, proč musí fáze 5A upravit harness. Zbývá v 5A potvrdit, na jakou entitu se druhý Hunt zvolil (neměřeno). |
| N-11 | Nízká | OVĚŘENO čtením skriptu (nespuštěno) | Řádek `feed_continuation_cost_factor` s `default=0 pro Feed, 1 pro ostatni` by `kontrola_shody.py` odmítl (`default` se porovnává s kódem, `codeval=` ho přebije; `check_par` ř. 121 až 160). Řádek `feed_resume_stomach_fraction` měl `code=DecisionParameters.cs`, soubor neexistuje (`DecisionParameters` je v `DecisionTrace.cs` ř. 248). Opraveno v 7.1. |
| N-12 | Nízká | OVĚŘENO čtením | Pach: viz 17.2. Doplněno, že vstup čichu vlka 120 m uvedený v 5.8 je TVRZENO, nepřečetl jsem ho. Řádky PAR M14 jsou mimo kontrolu skriptu, `code=none`. |
| N-13 | Střední | OVĚŘENO | Úplnost a soulad bodů R5-16 až R5-22: (a) R5-04 v tabulce sekce 15 měla stále doporučení A, opraveno na ROZHODNUTO B; (b) R5-17 B závisí na N-02, R5-18 na N-04, R5-21 (kapacity jako data) je překonáno R5-23 (kapacita odvozená z ρ); (c) R5-19 A (Eat bez žaludku) znamená, že jelen jí jinak než vlk, což odporuje Janově požadavku obecnosti; (d) chyběla rozhodnutí: R5-23 (vztah hladu a žaludku), R5-24 (skóre při plném žaludku), R5-25 (brzda lovu), R5-26 (rychlost trávení), dotaz DQ-1; (e) R5-08 „konec při hladu 0“ je nově v rozporu se záměrem Jana „do plného žaludku“ (R5-23). Janovým rozhodnutím plán jinak neprotiřečí. |
| N-14 | Nízká | OVĚŘENO | Plán používá vlčí čísla jako konstanty (42 bodů, 7,70 b./kg, 679 kJ/h, 0,25, 2 300). Jsou správně jako příklad; vzorce jsou obecné (`κ = E / g`, `K100 = 100 κ`, `ρ = K100 / C`). Doplněna věta v 5.6 a 5.7 a tabulky vlk, jelen, zajíc v 15.1. |

NEOVĚŘENO: výkon a 0 B budoucího kódu, rozšíření generátoru grafu na 36 přechodů, přerušení běžícího Feed žízní uprostřed krmení (jen TVRZENO autorem), přesná příčina druhého Hunt v N-10, FullyExhausted přímo, skutečná velikost jedné porce a doba trávení druhů (DQ-1).

### 17.4 Dotaz pro Willage-source (DQ-1, nejde o rozhodnutí)

Bez vymýšlení faktů potřebujeme: (1) kolik organismu (vlk, jelen, zajíc, člověk) se vejde najednou, v kg nebo v násobcích denní potřeby; (2) jak dlouho se jídlo tráví a zda je rychlost větší než výdej; (3) zda stupnice hladu 100 (doba bez jídla) má odpovídat násobku obsahu žaludku (Janův nápad „dvojnásobek“) nebo energii celé stupnice. Do odpovědi se doplní `ρ` a `m` jako data druhu.

### 17.5 Provedené opravy v plánu

Zastaralé doporučení R5-04, číslo PAR 44 a grep 119 v kritériích, opis „jeden řádek v ComputeScore“ (5.6), kód řádků PAR (`codeval`, `DecisionTrace.cs`), hlavička a značení (R5-26, sekce 17), poznámky u R5-17 a R5-18, nové body R5-23 až R5-26 a sekce 15.1, tato sekce. Zásadní doporučení R5-01 až R5-22 jsem nepřepsal.

## 18. Revize 2 po rozhodnutích Jana (14. 12. 2026) a po kontrole 8ea2dcb

> **HISTORIE (model 1 : 2, nahrazen 14. 12. 2026, sekce 0.6 a 20):** experiment 18.3 a tabulky hladu a žaludku platí pro starý model; pro nový model platí 5.7 a 20.

Autor plánu (Willage-manager). Značení: **OVĚŘENO** = spuštěno nebo přečteno v repu tento den, **ODHAD** = výpočet nebo úsudek bez měření, **NEMĚŘENO** = nezkoušeno. Experimenty běžely v prototypu mimo repo (`/tmp/exp5d`, kopie `/tmp/exp5b` s mými úpravami `IVyziva`, `VyzivaModule`, katalogu činností, `DecisionModule` a `StepFeed`/Eat); prototyp **není kód plánu** a do repa se nedostal. Vlk je jen vzorek, čísla jsou na vlkovi a na jelenovi (laň).

### 18.1 Rozhodnutí Jana a kde jsou v plánu

| Rozhodnutí (Jan 14. 12. 2026) | Kde |
|---|---|
| Hlad 0 až 100 jednotně, žaludek 0 až 50, 1 bod žaludku = 2 body hladu, kapacita z dat druhu, hlad ne 1:1 vůči obsahu, energie potravy určuje kg na bod (R5-16, R5-23) | 3.1 (15), 5.7, 15.1, 18.2 |
| Krmení končí hladem 0, plným žaludkem nebo vyčerpanou mrtvolou; R5-24 A, R5-08 a R5-15 C platí | 3.1 (16), 5.7, 6.1 |
| Eat přes žaludek, R5-19 B | 3.1 (17), 9.2, 10.3, 18.4 |
| Plný žaludek vyřadí lov, Eat i Feed obecným příznakem, R5-25 A | 3.1 (18), 5.7, 6.3 |
| Kapacity pracovní (R5-21), DQ-1 se neposílá | 3.1 (19), 15 |
| Obecné pravidlo: vlk je jen vzorek | 3.1 (20), 5.7, 15.1 |

### 18.2 Model (shrnutí)
> **NAHRAZENO (14. 12. 2026, druhé rozhodnutí Jana, sekce 0.6 a 20):** model 1 bod žaludku = 2 body hladu a varianty R5-30 A až E už neplatí; text zůstává jako historie větve.

Vzorce a tabulka vlk × jelen jsou v 5.7 a 15.1. Jádro: `1 bod hladu = C / 100` kJ, `1 bod žaludku = C / 50` kJ, `kg na bod hladu = C / 100 / (e · 10)`, příjem `p ≤ min(hlad, 2 · volné místo)`, trávení `m · g / 48` bodu žaludku za hodinu (`m = 1`). Žádná konstanta vlka v pravidlech, vlk a jelen se liší jen daty druhu (`C`, `g`, `e`).

### 18.3 Experiment (prototyp mimo repo, 14. 12. 2026)

| Co | Výsledek | Stav |
|---|---|---|
| Feed vlka, mrtvola 100 kg, z hladu 100 / 75 / 50 / 30 z prázdného žaludku, `m = 1` | `Sated` při hladu 0 a žaludku **50 / 37,5 / 25 / 15**; snědeno 5,70 / 4,27 / 2,85 / 1,71 kg; 1 start, žádný krátký; `Sated` v tiku 2 079 / 1 562 / 1 044 / 629 (včetně dojití k mrtvole, 600 tiků = 1 herní hodina) | OVĚŘENO |
| Eat jelena (pastva) z hladu 100 / 75 / 50 / 30, faktor pokračování 0 | `Sated` při žaludku 50 / 37,5 / 25 / 15; 1 až 2 starty; tik 3 797 / 2 851 / 1 904 / 1 146 | OVĚŘENO |
| Eat jelena, faktor 1 (dnešní skóre) | končí při hladu asi 20 (žaludek 40 / 27,5 / 15,1 / 5), pak bliká Eat/Idle (4 / 8 / 13 / 31 startů za 6 000 tiků); **stejně i základna bez žaludku** (řez 3), žaludek tedy nic nepřidává ani neubírá | OVĚŘENO |
| Trávení bez potravy ze žaludku 50 a hladu 0, `m = 1` | vlk: hlad 12,5 / 25 / 50 / 100 za 12 / 24 / 48 / 96 h, žaludek 43,7 / 37,5 / 25 / 0; jelen totéž za 3 / 6 / 12 / 24 h; invariant `hlad + 2 · žaludek = 100` | OVĚŘENO |
| Blokování lovu, vlk hlad 80, jelen 60 m | žaludek 0 a 20 z 50: Hunt zvolen; **40 z 50 (volno 20 % pod prahem 25 %) a 50: Idle, kandidát Hunt nepřípustný** | OVĚŘENO |
| Blikání, vlk 1 000 kg mrtvoly 120 h | `m = 1`: 5 startů při prahu 0, 0,05 i 0,25 (žádné flapping); `m = 2`: totéž; `m = 0,5`: prah 0 dá **3 101 krátkých startů**, 0,05 žádný krátký (10 startů), 0,25 žádný (3 starty) | OVĚŘENO |
| Blikání, jelen Eat 48 h | `m = 0,5`: prah 0 dá 1 787 (faktor 1) a 1 995 (faktor 0) krátkých startů, prah 0,25 žádný; `m = 1` a faktor 0: 7 startů, žádný krátký | OVĚŘENO |
| Přerušení Feed | žízeň 85: nejdřív Drink, Feed až po napití (tik 1 940); útěk v tiku 300: Feed → Escape → Feed v tiku 340 a `Sated` v 2 167; únava (Rest): Feed nezačne | OVĚŘENO (návrat Feed po vynuceném Restu v delším okně NEMĚŘENO) |
| Běžící Feed projde tikem s volným místem pod prahem (N-04) | v prototypu po opravě rozlišení podle původu kandidáta ano (jeden start, žádný krátký) | OVĚŘENO v prototypu, v plánu test v 5B |
| 0 B v ustáleném kroku, 1 000 entit pod 2,5 ms, determinismus dvou běhů s trávením | NEMĚŘENO (prototyp neměřil), plán drží kritéria ve 10 | ODHAD |
| kg potravy jelena | pastva nemá v datech světa energii ani hmotu | NEMĚŘENO |
| Hodnoty `FeedEffectPointsPerGameHour` 30 a `EatEffectPointsPerGameHour` 20, kapacity | pracovní, bez zdroje | ODHAD |

### 18.4 Dopad Eat přes žaludek na řez 3 a fáze

Podrobně v 10.3. Shrnutí: Eat se zavádí **ve fázi 5B**, ne v 5A. 5A je samostatný celek (Feed, mrtvola, pauza) bez stavu žaludku a nemění žádné chování řezu 3. V 5B se do 7 rigů s prováděným Eat doplní `VyzivaModule` jelena; trajektorie hladu při Eat se nemění, dokud žaludek není plný, z prázdného žaludku a při `m = 1` se plný dosáhne nejdřív při hladu 0, takže scénáře jelena a determinismus zůstávají. Pevné hashe logů v testech nejsou (OVĚŘENO grepem, N-07 recenzenta). Jediná změna chování, kterou by plán navrhoval navíc, je faktor 0 pro Eat (R5-28), a ta čeká na Jana.

### 18.5 Dispozice nálezů kontroly (N-01 až N-14)

| ID | Dispozice |
|---|---|
| N-01, N-02 | Vyřešeno rozhodnutím Jana (varianta D, 15.1): hlad 0 je dosažitelný z každého hladu z prázdného žaludku, ověřeno (18.3). |
| N-03 | R5-25 A, příznak `RequiresStomachSpace` pro Hunt, Eat i Feed (5.7, 6.3), ověřeno v prototypu. |
| N-04 | Přijato: rozlišení podle `CandidateOrigin.Current`; chybu prototypu (rozlišení podle `validateTarget`) jsem reprodukoval (nic neblokovalo) a opravil; test v 5B (10.1). |
| N-05 | Přijato: faktor se nese v cenových polích kandidáta s původem `Current` při sestavení (`ExistingIntentOption`), `ComputeScore` beze změny (5.6 podle kontroly). Odložený Feed po Restu platí plnou cenu (jen čtením, NEMĚŘENO). |
| N-06 | Přijato: L1 a L2 jsou před skórem, faktor 0 je neblokuje; zkoušeno žízeň, útěk a únava (18.3); FullyExhausted přímo NEMĚŘENO. |
| N-07, N-08 | Přijato: PAR 44, přechody 53, graf vlka 36, self-test 15, typů 118 a řádků 119 (5.5, 7.1). |
| N-09 | Přijato částečně: žádný nový typ, stav obnovený parametry konstruktoru; klíče v `OwnedValues` podle M-04 (5.4, R5-20 otevřená); `IVyziva` má jedinou implementaci (5.5). |
| N-10 | Přijato jako oprava harnessu testu 4B ve fázi 5A (hlášení usmrcení před `NotifyEvent`, svět odebere kořist ve stejném kroku), beze změny rozsahu. |
| N-11 | Přijato: řádky PAR s `codeval=`, `DecisionParameters` v `DecisionTrace.cs` (7.1). |
| N-12 | Pach beze změny (jen data, regresní test dosahu 500 m); vstup čichu vlka 120 m zůstává TVRZENO. |
| N-13 | Rozpory (R5-19, R5-08, R5-21, chybějící R5-23 až R5-26) vyřešeny rozhodnutími Jana a přepsanými řádky sekce 15. |
| N-14 | Přijato: vzorce obecné, vlk a jelen jako příklady (5.7, 15.1). |

### 18.6 Nové otázky (R5-27 až R5-30, neschváleno za Jana)

Podrobně v tabulce sekce 15. Souhrn s doporučením:

| ID | Otázka | Doporučení |
|---|---|---|
| R5-27 | Rychlost trávení `m`: doporučení se **mění** (neutrální `g / 48` bodu žaludku za hodinu, vlk 287,5 kJ/h místo 679) | A `m = 1` bez parametru; parametr až s daty |
| R5-28 | Faktor pokračování 0 i pro Eat (mění chování řezu 3: Eat dnes končí při hladu asi 20) | A, po souhlasu Jana |
| R5-29 | Práh nového kandidáta při plném žaludku: při `m = 1` zbytečný, ale po jídle z hladu 100 posune start o asi 1 bod (25 místo 24) | A 0,25 pracovně (B 0,2 ODHAD) |
| R5-30 | Vyvážení energie (poměr `K100 / C` je druhově závislý, vlk 2,36 až jelen 6,0); rozšířeno požadavkem Jana 14. 12. 2026, varianty A až E v 15.2 | A (kapacita se odvodí z energie), neschváleno za Jana |

### 18.7 Co zůstává otevřené

DQ-1 (skutečné velikosti žaludku, rychlost trávení, vztah stupnice hladu k žaludku) se neposílá; kapacity a hodnoty `FeedEffectPointsPerGameHour` a `EatEffectPointsPerGameHour` jsou pracovní. Hledání zdrojů touláním a pamětí a výměna informací ve skupině zůstávají v sekci 8.


### 17.6 Kontrola 32e4b01

> **HISTORIE (model 1 : 2, nahrazen 14. 12. 2026, sekce 0.6 a 20):** čísla a doporučení této kontroly se týkají modelu 1 bod žaludku = 2 body hladu; dál platí jen nálezy o rozhodování (hystereze, faktor pokračování, počty).

Nezávislý skeptický recenzent, 14. 12. 2026, klon /workspace/audit-3a-clone, HEAD 32e4b01 (větev m06-rez-5), srovnáno s 8ea2dcb a main c2feb9d. Prototyp autora /tmp/exp5d jsem znovu spustil (výstupy níže), MiniMax kód jsem nečetl. Značení jako v 17.3.

#### Verdikt

**Spustit až po rozhodnutí Jana o otevřených otázkách; plán zatím není připravený ke schválení bez výhrad.** Věrnost rozhodnutí Jana je dobrá, model žaludku 0 až 50 je zapracován správně a čísla modelu sedí. Blokují tři věci: (1) dvě fáze 5A porušují rozhodnutí o Eat a žaludku, pokud se neupřesní (M-01); (2) R5-20 A' ruší deklarované klíče stavu bez rozhodnutí Jana a bez ověření pravidla vlastnictví (M-04); (3) R5-30 odhaluje skutečný důsledek (energetická bilance není 1:1 a liší se mezi druhy), který Jan má vidět jako rozhodnutí, ne jen jako DEV zápis (M-02).

#### Co sedí (OVĚŘENO)

- Přepočet modelu z dat ReferenceCreatures: vlk C 27 600 kJ, 1 bod hladu = 276 kJ, 1 bod žaludku = 552 kJ; jelen 45 kJ a 90 kJ. Vlk: 1 kg masa (5 020 kJ) = 18,2 bodu hladu, podle RULE.M03.EatConversion 7,70, poměr 2,36. Plný žaludek vlka 5,5 kg masa.
- Neutrální trávení g / 48 bodu žaludku za hodinu: vlk 0,521 bodu/h = 287,5 kJ/h, jelen 2,083 bodu/h = 187,5 kJ/h; plný žaludek se vyprázdní za T100 = 2 400 / g, tedy 96 h vlk a 24 h jelen. Běh /tmp/exp5d část C to potvrzuje (vlk hlad 12,5 / 25 / 50 / 100 za 12 / 24 / 48 / 96 h, žaludek 43,7 / 37,5 / 25 / 0; jelen totéž za 3 / 6 / 12 / 24 h).
- Část A a B prototypu: z prázdného žaludku skončí Feed vlka i Eat jelena (faktor 0) Sated při hladu 0 a žaludku 50 / 37,5 / 25 / 15 pro hlad 100 / 75 / 50 / 30. Janův příklad (hlad 0 při 3/4 žaludku z hladu 75) platí.
- Eat jelena s faktorem 1 končí při hladu asi 20 a bliká Eat/Idle stejně se žaludkem i bez něj (část B a G), takže žaludek sám chování řezu 3 nemění, dokud není plný.
- Rigy s prováděným Eat: 7 míst s eatEffectPointsPerGameHour (ActivitiesTests.cs 1, Slice3B 4, Audit3B 1, Slice4B 1). Pevné hashe logů v testech nejsou (grep prázdný).
- Počty: PAR 44, přechody 53, graf vlka 36, self-test 15 mutací, 118 typů (119 řádků grepu) jsou v plánu uvedeny správně (7.1, 10.5). Kontrola_shody.py po commitu viz konec sekce.
- Blokování lovu plným žaludkem (část D): žaludek 40 z 50 a 50 z 50 Hunt nepustí, 0 a 20 pustí. Blikání při m = 0,5 bez prahu (vlk 3 101, jelen 1 995 krátkých startů) a jeho odstranění prahem 0,25 se reprodukovalo.
- Rozhodnutí Jana jsou v 3.1 bodech 15 až 20 zapsána věrně a plán je neotevírá; R5-24 A, R5-19 B, R5-25 A a pracovní kapacity jsou označeny jako ROZHODNUTO.

#### Nálezy

| ID | Závažnost | Stav | Nález, důkaz a oprava |
|---|---|---|---|
| M-01 | **Vysoká** | OVĚŘENO čtením plánu | Fázování odporuje rozhodnutím. 9.1 bod 4: 5A provádí StepFeed **bez stavu žaludku**, ale s převodem HungerPointsPerKg = e · 10 / (C / 100), tedy s převodem, který bez žaludku nemá strop. 5A je podle 9.1 samostatně zelená a mezi-audit po 5A (R5-01 B) ji posuzuje, takže mezistav by měl Feed, který snižuje hlad 2,36krát rychleji na kg než EatConversion, a žádný žaludek, ačkoli Jan rozhodl žaludek už v řezu 5 (R5-09 B). Navíc 5A mění převod hmoty, aniž by to 9.1 označilo jako dočasné. Oprava návrhu (bez rozhodnutí za Jana): buď 5A použije pro hmotu převod EatConversion a žaludek i nový převod přijdou spolu v 5B, nebo 5A zahrne žaludek. Plán to musí říct výslovně; rozhodnutí o pořadí fází je vnitřní, ale mezistav nesmí odporovat rozhodnutí. |
| M-02 | **Vysoká** | OVĚŘENO výpočtem | R5-30 je správně, ale podceňuje rozsah. Převod „1 bod hladu = C / 100 kJ“ znamená, že poměr vůči RULE.M03.EatConversion je ρ = K100 / C a **liší se podle druhu**: vlk 2,36, zajíc 2,67, člověk 4,38, skřet 4,56, jelen (laň) 6,0 (kapacity pracovní). Plné jídlo zruší hlad 100, který odpovídá T100 hodinám výdeje, zatímco energie v žaludku pokryje jen C / (E / 24) hodin výdeje: vlk 27 600 / 679 = 40,6 h proti 96 h, jelen 4 500 / 1 125 = 4,0 h proti 24 h. Energetická bilance tedy není 1:1 a poměr není jednotný mezi druhy, přestože stupnice hladu a žaludku jednotné jsou. Jan rozhodl „hlad se nepočítá 1:1“, ale poměr závislý na druhu z pracovních kapacit z rozhodnutí přímo neplyne. Doporučení: předložit Janovi jako rozhodnutí (R5-30), ne jen DEV zápis; buď přijmout poměr podle pracovních kapacit, nebo kapacity odvodit z K100 (pak by poměr byl jednotný, což Jan zamítl ponecháním kapacity jako data druhu). |
| M-03 | Střední | OVĚŘENO čtením kódu | IVyziva.Eat zůstává a používá EatConversion, aktivity ho nepoužívají (StepEatDrink volá Decision.Needs.SatisfyNeed, ActivitiesModule.cs ř. 538). Vznikají dva převody jídla na hlad v jednom modulu vyziva: veřejné Eat (7,70 bodu na kg u vlka) a Ingest pro aktivity (18,2). Kdo zavolá Eat zvenčí (hostitel, testy M03), dostane jiný výsledek než organismus při jídle. Plán to uvádí v R5-30 A, ale nenavrhuje, jak se tomu vyhnout. Doporučení: v DEV zapsat a v XML dokumentaci IVyziva.Eat uvést, že aktivity používají Ingest; odstranění Eat (B) je změna povrchu a patří Janovi. |
| M-04 | Střední | OVĚŘENO čtením | R5-20 A' (stav žaludku v parametrech konstruktoru, bez klíčů) autor změnil bez přepočtu a bez rozhodnutí Jana, s odvoláním na N-09. N-09 doporučilo konstruktorové parametry místo nového veřejného typu, ale **ne zrušení klíčů**. PotrebyModule deklaruje klíče v OwnedValues a parametry konstruktoru jsou jen jejich počáteční hodnoty (PotrebyModule.cs ř. 70 až 88), takže vzor „jako potreby“ bez klíčů neplatí. Pravidlo řezů (3.1 bod 9) zakazuje mrtvé klíče, ne klíče vůbec; pravidlo vlastnictví (ROZHODNUTI.md ř. 157: každou hodnotu vlastní právě jeden modul) mluví o vlastnictví hodnot. Stav žaludku bez klíče není vidět v deklaraci modulu ani v kontrole ModuleGraph. Doporučení: klíče stomach_points a stomach_updated_tick deklarovat v OwnedValues a obnovovat parametry konstruktoru (žádný nový typ), nebo Jan výslovně schválí stav bez klíčů. Opraveno znění 5.4. |
| M-05 | Střední | OVĚŘENO čtením plánu | Chybí otázka k současnému hladu 0 a plnému žaludku. Při hladu 100 z prázdného žaludku nastanou oba konce v témže tiku; plán 6.1 dává přednost Sated (pořadí 1 před 3), prototyp to tak dělá (část A: hlad 0,0, žaludek 50,0). To je v pořádku, ale log a testy mají tento případ výslovně pokrýt (důvod Sated, ne StomachFull). Doplnit do testů 10.1, ne jako rozhodnutí. |
| M-06 | Nízká | OVĚŘENO | Počty a kritéria sedí (viz výše). Zastaralé zůstaly texty: hlavička a značení (R5-26), 3.2 (otevřené R5-16 až R5-21), 4.3 (zásobník pro Eat mimo rozsah, přitom R5-19 B), 7.2 (7,70 bodu na kg, 3,9 kg/h, 42 bodů, 4,6 vlka), 10.1 a rizika (EatConversion, 7,70), 10.2 (hlad do asi 42), 9.1 (příčina 4B neověřena), kritérium 10 (případný nový typ). Opraveno přímo v plánu. |
| M-07 | Nízká | OVĚŘENO výpočtem | Důsledek nového převodu pro hmotu: 30 bodů hladu za hodinu odpovídá asi 1,65 kg masa za hodinu (dřív 3,9), mrtvola 60 kg odpovídá asi 10,9 plným nasycením vlka z hladu 100 (dřív 4,6). Opraveno v 7.2. Není to chyba modelu, jen zastaralá čísla. |
| M-08 | Nízká | OVĚŘENO během prototypu | Prototyp počítá „konce plným žaludkem“ podle volného místa v tiku konce, takže konec Sated při současném plném žaludku (hlad 100) je započten jako plný žaludek (část A, H0 = 100: „plnym zaludkem 1“). Tvrzení plánu o Sated tím není vyvráceno, ale čísla prototypu o důvodech konce nelze brát jako důkaz důvodu. Test v repu má kontrolovat CompletionReason. |
| M-09 | Nízká | OVĚŘENO čtením | R5-28 (faktor 0 i pro Eat) mění chování řezu 3 a plán to správně označuje jako čekající na Jana. Doporučení A je rozumné kvůli jednotnosti s Feed, ale není nutné pro řez 5; pokud Jan nerozhodne, zůstává Eat s faktorem 1 a končí při hladu asi 20 (existující chování). |
| M-10 | Nízká | OVĚŘENO během prototypu | R5-29: při m = 1 hystereze nic nemění (5 startů při prahu 0, 0,05 i 0,25). Práh 0,25 posune start nového kandidáta na hlad 25, tedy asi o 1 bod nad práh skóre 24. Doporučení 0,25 jako pracovní je přijatelné; hodnota není rozhodnutí. |
| M-11 | Nízká | OVĚŘENO čtením | R5-27 A (m = 1 bez parametru) je konzistentní s modelem a invariantem hlad + 2 · žaludek. Doporučení je rozumné; m ≠ 1 zůstává otevřené bez dat (DQ-1 se neposílá). |

NEOVĚŘENO: 0 B a výkon budoucího kódu, návrat Feed po vynuceném Restu, chování při m < 1 mimo prototyp, skutečné kapacity druhů.

#### Otevřené otázky pro Jana po této kontrole

R5-20 (uložení stavu žaludku: klíče + konstruktor, nebo bez klíčů), R5-22 (pach), R5-27 (m), R5-28 (faktor Eat), R5-29 (práh), R5-30 (poměr vůči EatConversion, navíc závislý na druhu). Fázování 5A (M-01) je věc plánu, ne rozhodnutí Jana, ale musí být opraveno před startem kódu.

## 19. Revize 3: oprava po kontrole 32e4b01 a vyvážení energie (14. 12. 2026)
> **NAHRAZENO (14. 12. 2026, druhé rozhodnutí Jana, sekce 0.6 a 20):** model 1 bod žaludku = 2 body hladu a varianty R5-30 A až E už neplatí; text zůstává jako historie větve.

Autor plánu (Willage-manager). Značení jako v sekci 18. Prototypy mimo repo: `/tmp/v530` (celá sada testů na kopii repa s upravenými referenčními daty, varianty 0, A, B, C, D) a `/tmp/v530s` (prototyp `VyzivaModule` z `/tmp/exp5d` s výpisem `Exp7`: kapacita, kg na plný žaludek, doba hladu, doba vyprázdnění, krmení z hladu 100 a 50 do `Sated`, poměr převodu `Eat` a `Ingest`). Prototyp není kód plánu.

### 19.1 Dispozice nálezů M-01 až M-11

| ID | Dispozice |
|---|---|
| M-01 | **Opraveno, zvolena možnost „5A bez nového převodu“.** 5A převádí Feed podle stávajícího RULE.M03.EatConversion (`HungerPointsPerKg = e · 10 · g / E`, hlad přes `SatisfyNeed` jako Eat), žaludek i převod přes něj přicházejí spolu v 5B (9.1 bod 4, 9.2 bod 3, 6.1). **Zdůvodnění:** (a) mezistav po 5A nezavádí žádný nový převod a neodporuje rozhodnutím Jana (Eat i Feed jdou stejnou stávající cestou, žaludek není napůl); (b) Eat se mění až v 5B, takže 5A nemění nic z řezu 3; (c) při vyvážení podle R5-30 (A až D) jsou oba vzorce totožné (OVĚŘENO, poměr 1,00 u pěti druhů), takže přepnutí v 5B nemění množství snězené hmoty ani testy Feed z 5A; (d) alternativa „5A se žaludkem“ by do první fáze natlačila změnu Eat a rozhraní `IVyziva` a zhoršila izolaci mezi-auditu 5A. Cena: dočasný vzorec v 5A (testovaný) a test rovnosti obou vzorců v 5B. |
| M-02 | **Rozšířeno a rozpracováno:** R5-30 je rozhodnutí Jana s variantami A až E (15.2); poměr `K100 / C` je druhově závislý (vlk 2,36, zajíc 2,67, člověk 4,38, skřet 4,56, jelen 6,0), zdůvodněn přes identitu `C = E · T100 / 24`. |
| M-03 | **Opraveno:** DEV 6a v sekci 11, XML dokumentace `IVyziva.Eat` v 9.2 bod 1, test rovnosti `HungerPointsPerKg` a převodu `Eat`; odstranění `Eat` ponecháno Janovi. |
| M-04 | **R5-20 ponechána jako otevřená otázka s doporučením recenzenta** (klíče `stomach_points` a `stomach_updated_tick` v `OwnedValues`, obnova konstruktorem, bez nového typu): řádek R5-20, 5.4, 5.5, 12. Varianta bez klíčů jen s výslovným souhlasem Jana. |
| M-05 | **Opraveno:** test souběhu hladu 0 a plného žaludku (důvod `Sated`, kontrola `CompletionReason`) v 6.1 a 10.1. |
| M-06, M-07 | Opravy čísel provedl recenzent přímo v plánu; přepočet kg za hodinu (30 bodů/h = 1,65 kg/h při převodu přes žaludek, 3,90 kg/h při EatConversion) jsem ověřil prototypem, platí v obou režimech podle R5-30. |
| M-08 | **Opraveno:** test v repu kontroluje `CompletionReason`, čísla prototypu o důvodech konce nejsou důkaz (6.1). |
| M-09, M-10, M-11 | Beze změny: R5-28, R5-29 a R5-27 zůstávají otevřené a doporučení se neměnila. |

### 19.2 Experiment k R5-30 (OVĚŘENO spuštěním, 14. 12. 2026)

- **Kontrola hodnot:** vlk, jelen, zajíc, člověk, skřet (údaje v tabulkách 15.2). Při splněné identitě `C = E · T100 / 24` se **Eat a Ingest rovnají** (poměr 1,000 u všech pěti druhů ve variantách A, B, C, D; ve stavu bez vyvážení 0,42 vlk, 0,17 jelen, 0,38 zajíc, 0,23 člověk, 0,22 skřet) a **vyprázdnění plného žaludku se rovná době pokrytí výdeje** (vlk 96 h, jelen 24 h, zajíc 16 h, člověk 48 h, skřet 48 h; bez vyvážení 40,6, 4,0, 6,0, 11,0, 10,5 h).
- **Krmení z hladu 100 a 50** z prázdného žaludku končí ve všech variantách hladem 0 při žaludku 50 a 25 (OVĚŘENO pro 5 druhů × 5 variant), množství masa je `100 / (body hladu na kg)`: vlk ve stavu bez vyvážení 5,50 / 2,75 kg, A 12,99 / 6,49 kg, D 8,45 / 4,23 kg.
- **Sada testů repa** (kopie, upravená referenční data): 0 → 1 531 OK; A → 1 531 OK; B → 1 517 OK, 14 chyb (M03: sazby hladu, denní hlad, násobek času, kritická hladina, 2 Eat); C → 1 529 OK, 2 chyby; D → 1 529 OK, 2 chyby (2 Eat s pevnými hodnotami 13 150 a 16 300 kJ).
- **NEMĚŘENO:** herní dopad B a D na chování jelena, skutečné velikosti žaludků a energie rostlinné potravy (v datech světa nejsou), 0 B a výkon, vliv na SCN.12 po volbě.

### 19.3 Otevřené po této revizi

R5-20, R5-22, R5-27, R5-28, R5-29 beze změny, R5-30 čeká na výběr varianty (doporučení A). Kód se nezačíná.

## 20. Revize 4: nový model hladu (žaludek, trávení, zásobník energie), rozhodnutí Jana 14. 12. 2026

Zdroj: Jan 14. 12. 2026 (druhé rozhodnutí tohoto dne), data Willage-source `mechaniky/organismus-hlad-zaludek-realne.md` (čteno celé) a `prace-hlad-zaludek/` (`model.py`, `vystup.txt`). Značení: **OVĚŘENO** (spuštěno nebo přečteno 14. 12. 2026), **PRACOVNÍ** (pracovní hodnota ke kalibraci), **ODHAD**, **NEMĚŘENO**.

### 20.1 Co už existuje a jak se to použije (pokyn Jana: nestavět paralelně)

| Prvek v repu a docs | Cesta | Stav v main | Co přesně se mění |
|---|---|---|---|
| `SpeciesNutrition` (`DietType`, `DailyEnergyNeedKJ`, `DailyWaterNeedMl`, `StomachCapacityKJ`) | `cs/Willage.Organism/Nutrition/SpeciesNutrition.cs` | `StomachCapacityKJ` je „jen uložené pole“ (`ZADANI_KOD_M03.md` ř. 32), nikdo ho nečte | pole se **začne číst** jako kapacita žaludku; mění se jen hodnoty referenčních druhů (20.2); přibývají **dva volitelné parametry** druhu `StomachEmptyingHours` a `EnergyStoreDays` na konec konstruktoru; žádný nový typ pro energii druhu, `DailyEnergyNeedKJ` se použije jako výdej zásobníku |
| `PAR.M03.stomach_capacity` | `M03_potreby_vyziva.md` ř. 94 | status návrh, hodnoty 27 600, 4 500, 800, 6 000, 5 000 kJ | řádek **zůstává**, nové hodnoty (`E · b`), status pracovní, `src` Jan 14. 12. 2026 a Willage-source; přibývají dva řádky PAR (`stomach_emptying_hours`, `energy_store_days`) |
| `VyzivaModule.Eat`, `IVyziva` | `cs/Willage.Organism/Nutrition/VyzivaModule.cs` | kJ → body hladu přes `DailyEnergyNeedKJ` (`RULE.M03.EatConversion`, M03 ř. 113; `ZADANI_KOD_M03.md` ř. 230), hlad klesne hned | **jediná veřejná cesta příjmu zůstává `Eat`**: energie jde do žaludku (omezeně volným místem), vrací přijatou energii; voda a žízeň beze změny; Feed volá `Eat` se skutečnými kg a energií mrtvoly; veřejné `Ingest` z revizí 2 a 3 **odpadá** |
| `NeedsModule.SatisfyNeed(Hunger)` a `StepEatDrink` | `cs/Willage.Organism/Needs/PotrebyModule.cs`, `Activities/ActivitiesModule.cs` ř. 443 a 538 | Eat snižuje hlad o body za hodinu přes `SatisfyNeed` | `StepEatDrink` **beze změny**; `SatisfyNeed(Hunger)` pro druh s `vyziva` přidá body do téhož žaludku (`body · C / 50` kJ): sjednocení `StepEatDrink`, `SatisfyNeed` a `Eat` v jedné vnitřní operaci |
| `DigestionState` | `Moduly_navrh.md` ř. 88 („stav M03, až se zavede“), `ZADANI_KOD_M03.md` ř. 44 (mimo rozsah v1) | neexistuje | **zavádí se** jako stav modulu `vyziva`: žaludek (kJ, kg), čas, zásobník energie |
| Rozhodnutí „zásobník trávení až s mrtvolou“ | `ROZHODNUTI.md` ř. 187 (R-2026-12-05-10), ř. 195 (R-2026-12-06-08), ř. 421 (dávka M03: „bez zásobníku trávení“) | platí první verze bez zásobníku | **toto je ten okamžik** (mrtvola přichází v řezu 5); bod „bez zásobníku trávení, bez Energy“ **ruší nové rozhodnutí** (návrh zápisu níže), zapíše se v 5C |
| `Energy`, `MaxEnergy`, `Nutrition` | `TODODodo.md` ř. 79 až 80, `Spolecne.md` ř. 382, `Principy_ze_simulace.md` ř. 51 | jen plánované názvy „až bude dlouhodobá výživa a hladovění“; `MaxEnergy − Energy` byl starý dopočet únavy (nahrazen) | názvy se **nepoužijí** pro zásobník (kolize s únavou), hodnota `energy_store_kj` v `DigestionState` |
| `KEY.potreby.hunger`, `hunger_time_multiplier`, `reference_hunger_hours` | `Needs/SpeciesNeeds.cs`, `M03_potreby_vyziva.md` | hlad se integruje v čase, násobek je rozhodnutý | pro druh s `vyziva` je hlad odvozený signál (R5-31, R5-39); pro druh bez `vyziva` beze změny |

**Co opravdu nové je (jediná nová stavová veličina mimo plánované prvky; další nové kódové prvky jsou v 5.5 a 7.1 a v kontrole 9f72050, P-01): zásobník energie těla `B` (`energy_store_kj`).** Nejde ho nahradit existujícím prvkem, protože: (1) `StomachCapacityKJ` a `DigestionState` popisují žaludek, ne tělo; (2) `Hunger` je uložený bod 0 až 100 (nebo teď odvozený signál) a nenese kJ ani zachování energie, bez něj nejde odpovědět „kdy hlad dosáhne 100“ ani vyvážit energii (to Jan požadoval u R5-30); (3) `Energy` a `MaxEnergy` jsou plánované názvy spojené se starým modelem únavy; (4) únavové body a sprintový zásobník jsou jiné veličiny. Zásobník je proto **jedna hodnota v existujícím stavu `DigestionState`**, ne nový typ ani nový modul; kapacita je datum druhu (`EnergyStoreDays`), výdej existující `DailyEnergyNeedKJ`.

**Návrh zápisu nového rozhodnutí do `ROZHODNUTI.md` (zapíše se v 5C, formát jako okolní záznamy):** Datum 2026-12-14 (Jan, rozhodnutí v konverzaci o plánu řezu 5 M06). Co se rozhodlo: žaludek drží potravu v kg a kJ do kapacity druhu (`StomachCapacityKJ`), jídlo plní jen žaludek; trávení přesouvá kJ do zásobníku energie těla rychlostí daných druhem; zásobník ubývá `DailyEnergyNeedKJ`, kapacita pracovně 5 dní; hlad 0 až 100 je signál z obou (0 až 50 žaludek, 50 až 100 zásobník); smrt vyhladověním se nezavádí, vznikne jen příznak bez postihu (postihy a smrt otevřené pro řez 6 a zdraví). Čeho se týká: M03 (`vyziva`, `DigestionState`), M06 řez 5. Jak by se dalo vrátit: ponechat `StomachCapacityKJ` nepoužité a jídlo snižovat hlad přes `EatConversion`. Stav: platí. **Navazuje na** R-2026-12-05-10 a R-2026-12-06-08 a **ruší v nich bod „bez zásobníku trávení“**.

### 20.2 Data druhů: hodnoty se zdrojem a pracovní, rozdíl proti M03

**[HISTORIE pro laň a zajíce, revize 5; revize 6 viz 22.2:]** hodnoty laně (`b` 0,75, `T` 17) a zajíce (`b` 0,07, `T` 1,5) nahradila data D1 (21.2, 21.6).

Obecně: `C = E · b` (kJ), `Bmax = E · 5`, `e = E / 24`, `r = C / T`. **Zdroje:** rozsahy `b` ze Willage-source (`organismus-hlad-zaludek-realne.md` `4, vzorec NÁVRH: kapacita = denní potřeba × `BufferDays`): vlk 2,0 až 3,3 (střed 2,7), člověk 0,56 až 0,67, laň (bachor, stravitelná energie) 0,56 až 0,94, zajíc 0,055 až 0,09, skřet bez dat. Doby `T`: člověk poločas vyprázdnění žaludku 1,2 ± 0,3 h a tenké střevo 4,0 h (Read 1986, Nandhra 2023, spolehlivost vysoká); laň bachor MRT 12 až 25 h, 17,0 h na zimní trávě (Milne 1980, vysoká); vlk neznámá (pes 6,6 h sekundárně, první trus po 8 h, vše do 48 h); zajíc neznámá. Výsledné hodnoty:

| Druh | E (kJ/den) | b (rozsah zdroje) | C = E · b (kJ) | C v M03 (kJ) | nové ÷ M03 | kJ na bod žaludku | kg masa na plný žaludek (5 020 kJ/kg) |
|---|---|---|---|---|---|---|---|
| vlk | 16 300 | 2,70 (2,0 až 3,3) | 44 010 | 27 600 | 1,59krát | 880 | 8,77 |
| jelen (laň) | 27 000 | 0,75 (0,56 až 0,94) | 20 250 | 4 500 | 4,50krát | 405 | 4,03 |
| zajíc | 3 200 | 0,07 (0,055 až 0,09) | 224 | 800 | 0,28krát | 4 | 0,04 |
| člověk | 13 150 | 0,60 (0,56 až 0,67) | 7 890 | 6 000 | 1,31krát | 158 | 1,57 |
| skřet | 11 400 | 0,60 (bez dat, jako člověk) | 6 840 | 5 000 | 1,37krát | 137 | 1,36 |

Rozsahy proti M03 (OVĚŘENO výpočtem): vlk 1,18 až 1,95krát víc, laň 3,36 až 5,64krát víc, zajíc 0,22 až 0,36 (M03 je 2,8 až 4,5krát větší), člověk 1,23 až 1,47krát víc. kg masa jsou ilustrace (jediná hustota energie v datech repa je maso 502 kJ / 100 g; trávová potrava energii ani hmotu v datech světa nemá).

| Druh | T (h) | průtok r (kJ/h) | r ÷ e | Bmax = 5 · E (kJ) | hlad 50 po (z plného) | hlad 100 po | doplnění zásobníku 0 → plný při stále plném žaludku |
|---|---|---|---|---|---|---|---|
| vlk | 24,0 | 1 834 | 2,70 | 81 500 | 64,8 h | 184,8 h = 7,70 d | 2,9 d |
| jelen (laň) | 17,0 | 1 191 | 1,06 | 135 000 | 18,0 h | 138,0 h = 5,75 d | 85,0 d |
| zajíc | 1,5 | 149 | 1,12 | 16 000 | 1,7 h | 121,7 h = 5,07 d | 41,7 d |
| člověk | 5,0 | 1 578 | 2,88 | 65 750 | 14,4 h | 134,4 h = 5,60 d | 2,7 d |
| skřet | 5,0 | 1 368 | 2,88 | 57 000 | 14,4 h | 134,4 h = 5,60 d | 2,7 d |

**Stav hodnot:** se zdrojem (rozsah nebo hodnota): `E` (existující data M03, status návrh), rozsahy `b` všech druhů kromě skřeta, `T` člověka a laně. **Pracovní (bez zdroje nebo volba uvnitř rozsahu):** konkrétní `b` (střed rozsahu), `T` vlka (24 h, uvnitř 8 až 48 h), `T` zajíce (1,5 h, řádově doba pobytu v žaludku), `T` člověka (5 h = součet žaludku a tenkého střeva), skřet jako člověk, `EnergyStoreDays` 5 (určil Jan jako pracovní). **Poznámky k datům:** (1) u laně a zajíce určuje hlad podle Willage-source průtok, ne objem; v modelu to vyjadřuje `r` blízké `e`, což znamená, že zásobník se doplňuje velmi pomalu (R5-33); (2) hodnoty laně z bachoru (stravitelná energie 0,75 dne s MRT 21 h) dávají průtok pod výdejem, proto jsem pro `T` zvolil 17 h; (3) `E` z M03 (laň 27 000, zajíc 3 200 kJ/den) se liší od Nagy 1999 (laň 35 108, zajíc 2 541, vlk 12 040, člověk 25 920 kJ/den), rozpor nechávám v R5-41.

### 20.3 Prototyp mimo repo (OVĚŘENO spuštěním 14. 12. 2026)

**[HISTORIE, aditivní vzorec; aktuální výsledky násobicího vzorce v 21.2 a 21.3.]**

Prototyp: kopie `Willage.Organism` v `/tmp/m34/exp` (modul `vyziva` s `DigestionState`, líné po částech lineární trávení, `IHungerSource` v `potreby`, `StepFeed` s příjmem omezeným volným místem, příznak brzdy lovu) a čistá kopie `/tmp/m34/clean`; reálná smyčka (rozhodování každý tik, `StepActivity`, `Needs.Update`), mrtvola 100 kg při 502 kJ / 100 g, Feed 30 bodů/h, Eat 20 bodů/h.

| Případ | Výsledek |
|---|---|
| Hlad v čase bez jídla (plný žaludek a zásobník), pět druhů | hlad 50 po `24 · b` h a hlad 100 po `24 · b + 120` h přesně podle vzorce: vlk 64,8 a 184,8 h, laň 18,0 a 138,0 h, zajíc 1,7 a 121,7 h, člověk a skřet 14,4 a 134,4 h; příznak hladovění od času hladu 100 |
| Vlk, křivka bez jídla | 12 h: 9,3; 24 h: 18,5; 48 h: 37,0; 60 h: 46,3; 72 h: 53,0 (žaludek prázdný); 96 h: 63,0 |
| Laň, křivka bez jídla | 3 h: 8,3; 9 h: 25,0; 18 h: 50,0; 24 h: 52,5 |
| Zachování energie | počáteční obsah + příjem − konečný obsah − výdej = 0: největší chyba 2,0e-10 kJ za 30 dní náhodného krmení u všech pěti druhů; stavy vždy v mezích; neuhrazená energie se eviduje zvlášť (vlk 167 777 kJ, laň 603 698 kJ za 30 dní při průměrném krmení pod potřebou) |
| Vlk z hladu 100, jeden plný žaludek | hned po jídle hlad 50,0 (žaludek 50/50, zásobník 0 %); +6 h 58,2; +12 h 66,5; +24 h 83,0 (zásobník 34 %); +48 h 93,0 |
| Vlk z hladu 50 (zásobník plný), plný žaludek | hlad 0,0; +24 h 18,5; +48 h 37,0 |
| Feed vlka z mrtvoly 100 kg (smyčka) | z hladu 100: konec v tiku 1 082 (1,8 h) plným žaludkem při hladu 48,7, snědeno 9,42 kg; z 75: 23,7; z 50: konec `Sated` v tiku 1 034 při hladu 0, 9,0 kg; z 30: `Sated` v tiku 624, 5,4 kg; žádné krátké starty |
| Pastva laně (Eat, smyčka) | z hladu 100 a 75: konec plným žaludkem v tiku 1 766 při hladu 49,9 a 24,9; z hladu 50 a 30 s faktorem 0: `Sated` (tik 1 751, 1 054); **s faktorem 1: blikání** (z 50: 11 startů, 6 krátkých; z 30: 21 startů, 16 krátkých) |
| Blokování lovu | vlk s plným žaludkem 50/50 a 40/50 (volno 20 % pod prahem 25 %) neloví (Idle), 20/50 a 0/50 loví (Hunt); běžící záměr se vyřadí jen při volném místu 0 |
| Blikání (vlk, 1 000 kg mrtvola, 120 h) | bez prahu 1 080 startů z toho 1 067 krátkých; práh 0,05: 30 startů, 0 krátkých; práh 0,25: 11 startů, 0 krátkých; laň (Eat, 48 h): bez prahu 1 932 a 1 925 krátkých, práh 0,25: 9 a 0 |
| Doplnění zásobníku z 0 při stále plném žaludku | vlk 70,6 h (2,9 d), člověk a skřet 63,9 h (2,7 d), zajíc 1 000 h (41,7 d), laň 2 040 h (85,0 d) |
| Hlad 24 po plné hostině (plný žaludek i zásobník) | vlk 31,1 h, člověk a skřet 7,0 h, laň 8,7 h, zajíc 0,8 h |

**ODHAD (z výpočtu, nespuštěno ve smyčce):** vlk začne být přípustný k lovu (hlad asi 24) asi 31 h po plné hostině při plném zásobníku, tedy dřív než skutečné intervaly 2 až 9 dní mezi úlovky u Willage-source; úspěšnost lovu a výběr kořisti to ale určují jinak (R5-38, kalibrace po řezu 6). **NEMĚŘENO:** chování v plné simulaci lovu (četnost lovu, úspěšnost), kritické pásmo hladu a `CriticalEffect` (čítače kritických hodin se v prototypu aktualizují před synchronizací hladu), ukládání kg v žaludku, 0 B alokací a výkon tiku 1 000 entit s novým trávením, determinismus dvěma běhy, reálná rychlost žraní, reálné doby vyprázdnění vlka a zajíce.

### 20.4 Dopad na řez 3, M03 data a fáze

- **Fáze:** 5A beze změny převodu (Feed přes `EatConversion` a `SatisfyNeed`, mrtvola, pauza), 5B žaludek, trávení a zásobník v `vyziva` včetně Eat a brzdy lovu (9.2), 5C scénáře, graf a dokumentace včetně nového rozhodnutí v `ROZHODNUTI.md` (9.3).
- **Vlastník stavu (zdůvodnění):** `vyziva` (R5-31 A): `DigestionState` je podle `Moduly_navrh.md` stav M03 a `vyziva` už zná data výživy druhu a převod jídla; `potreby` drží hlad jako signál. Hlad pro druh s `vyziva` se čte z `vyziva` (`IHungerSource`, internal, 0 veřejných typů); vazba je mimo `ModuleGraph` (riziko v 12).
- **Seed (R5-42):** `hunger:` v konstruktoru `PotrebyModule` (73 míst v testech) se mapuje: `H ≤ 50`: zásobník plný, žaludek `C · (1 − H / 50)`; `H > 50`: žaludek prázdný, zásobník `Bmax · (1 − (H − 50) / 50)`.
- **Řez 3:** viz 10.3; trajektorie Eat se nemění do plného žaludku, mění se konec; testy: 1 hodnotový a 3 „nasycení“.
- **M03 data:** viz 20.1 a 20.2; nové hodnoty `StomachCapacityKJ` (rozdíly 20.2), dvě nová pole, `hunger_time_multiplier` a `reference_hunger_hours` nově jen legacy (R5-39).

### 20.5 Celá sada testů na kopii s upravenými daty (OVĚŘENO spuštěním 14. 12. 2026)

| Kopie | Co je upraveno | Výsledek |
|---|---|---|
| Čistý repozitář `ea3aeb2` + nový model, `VyzivaModule` s `DigestionState`, nová referenční data | explicitní `VyzivaModule` v testech (3 soubory, 4 místa) | **1 530 OK, 1 chyba z 1 531:** „vlk 16300 kJ → −25 hlad“ (`NutritionTests.cs` ř. 32); test člověka prochází jen shodou |
| Totéž + model automaticky připojen ke každému `PotrebyModule` s referenčním druhem (nejpřísnější případ) | všechny rigy s referenčními potřebami | **1 527 OK, 4 chyby:** vlk 16300 kJ a tři testy, které „nasycují“ přes `SatisfyNeed(Hunger, 100)` (`Audit2B` ř. 147, `EventPaths` ř. 90 a 108); 73 míst se `hunger:` beze změny |
| Prototyp aktivit (bez pauzy po úlovku, Feed, brzda lovu) + nový model | celá sada | 1 525 OK, 6 chyb = 5 očekávaných z 5A (3 testy pauzy, 2 integrační 4B, příčina neověřena) a 1 nová (vlk 16300 kJ); nový model nepřidal žádnou další chybu |

### 20.6 Postihy za hladovění: otevřený bod (Jan 14. 12. 2026)

V řezu 5 hladovění (prázdný zásobník energie, příznak `IsStarving`) **nemá postih** a smrt vyhladověním se nezavádí (rozhodnuto Janem 14. 12. 2026). V řezu 6 (boj, zranění) nebo tam, kde vznikne zdraví, se **MUSÍ dořešit** postihy za hladovění (slabost, ztráta síly a rychlosti, úbytek zdraví) a případná smrt vyhladověním, včetně vztahu k `RULE.M03.CriticalEffect` a `RULE.M12.DeathCause` (příčina `hlad`). **Zapsáno jako otevřený bod na těchto místech:** tento plán (sekce 8, 3.1 bod 25, DEV 15), `docs/Resources/Organismus/M12_vitalita_zdravi/CHECKLIST.md` (modul `zdravi`, kde vznikne zdraví), `docs/Resources/Organismus/M06_rozhodovani_cinnosti/CHECKLIST.md` (řez 6) a `docs/Resources/Organismus/ROZHODNUTI.md` (Otevřené body). Plán řezu 6 zatím neexistuje (`PLAN_M06_REZ6.md` není v repu); až vznikne, musí tento bod převzít do rozsahu.

### 20.7 Otázky k novému modelu

**Stav k revizi 5:** rozhodnuto Janem 14. 12. 2026 (09:13), sekce 21. [HISTORIE:] R5-31 až R5-43 jsou v sekci 15 (vlastník stavu, tvar signálu, rychlost průtoku, zásobník, kapacity žaludku, kg a kJ, faktor Eat, hystereze, osud `hunger_time_multiplier` a kritického pásma, výdej podle aktivity, druhy bez dat, seed, jméno zásobníku). Žádná není schválena za Jana.


### 20.8 Kontrola 9f72050 (nezávislý skeptický recenzent, 14. 12. 2026)

**Verdikt:** model odpovídá schválenému popisu a staví na existujících prvcích; čísla 20.2 a 20.3 jsem přepočítal analyticky a sedí. Před kódem 5B je ale nutné vyřešit býložravce (P-03) a výslovně potvrdit výklad signálu (P-02). Kód MiniMax prototypu jsem nečetl, prototypy autora jsem nespouštěl (ověřeno výpočtem a čtením repa).

**Co sedí (OVĚŘENO):** `StomachCapacityKJ` nikdo mimo `SpeciesNutrition.cs` nečte (grep `cs/`); `DigestionState` je v `Moduly_navrh.md` ř. 88 jen plánovaný název; `StepEatDrink` volá `SatisfyNeed` (`ActivitiesModule.cs` ř. 538); R-2026-12-05-10 (`ROZHODNUTI.md` ř. 187, text ř. 190) říká „zásobník trávení až s mrtvolou“; `Energy`, `MaxEnergy` v `TODODodo.md` ř. 80 jsou jen plánované. Přepočet: `C`, `r`, `r / e`, kJ na bod, kg na plný žaludek, rozsahy proti M03, hlad 50 po `24 · b` h, hlad 100 po `24 · b + 120` h, doplnění `Bmax / (r − e)` (vlk 2,94 d, laň 85,0 d, zajíc 41,7 d, člověk 2,66 d), vlk z hladu 100 po jednom plném žaludku +24 h hlad 83 (zásobník 34 %), +48 h 93; Feed vlka 30 bodů/h = 5,26 kg/h. Počty PAR 44, přechody 53, graf vlka 36, 15 mutací, 118 typů (119 řádků) jsou v 7.1 a 10.5 konzistentní. Staré sekce 15.1, 15.2, 18.2 a 19 mají štítek NAHRAZENO.

| ID | Závažnost | Stav | Nález a oprava |
|---|---|---|---|
| P-01 | Nízká | OVĚŘENO čtením | „Jediný opravdu nový prvek“ (5.7, 20.1) je nadsázka: nové jsou i `DigestionState` jako kód, klíče `stomach_kj` a `digestion_updated_tick`, pole `StomachEmptyingHours` a `EnergyStoreDays`, parametr `StomachResumeFraction`, `IHungerSource`, `IsStarving`, `RequiresStomachSpace`, `RejectionReason.StomachFull` a čtecí členy. Nic z toho ale nestaví paralelně k existujícímu kódu. Zásobník `B` je nutný: Jan ho výslovně schválil a bez něj nejde účet energie ani hlad 50 až 100. **Opraveno** formulací („jediná nová stavová veličina mimo plánované prvky“). Drobnost: 9.2 bod 2 dává `StomachKJ`, `EnergyStoreKJ`, `IsStarving` na `VyzivaModule`, 5.5 a 10.4 počítají jen 3 členy `IVyziva`; veřejné členy třídy jsou také povrch, report 5B je musí vyjmenovat. |
| P-02 | Střední | OVĚŘENO výpočtem | Aditivní `H` (R5-32 A) splňuje popis „0 až 50 žaludek, 50 až 100 zásobník“ čtený jako dvě složky a na trajektorii bez jídla je monotónní a shodná s postupným čtením (při plném zásobníku ubývá žaludek jen o `e`, takže se vyprázdní dřív, než ubývá zásobník). Rozpor vzniká jen u věty Jana „prázdný zásobník dává hlad 100“: v A platí jen při prázdném žaludku, plný žaludek a prázdný zásobník dává **50**; doslovné čtení je varianta B. Není to chyba plánu, ale výklad, který Jan musí potvrdit i s důsledkem: vlk z hladu 100 po plném žaludku hlad 50, za 24 h 83, pod hlad 50 se dostane asi po 3 plných žaludcích za 2,9 dne. **Doplněno** do R5-32. |
| P-03 | Vysoká | OVĚŘENO výpočtem | Býložravci: doba doplnění prázdného zásobníku je `d / (f − 1)` dní, `f = r / e = 24 · b / T`. Laň `f` 1,06 (85 d), zajíc 1,12 (42 d). Po jakémkoli deficitu (půst, ale i seed `hunger:` nad 50 v testech a scénářích) zůstane býložravec týdny nad hladem 50, Eat poběží skoro trvale (konec `StomachFull`, návrat po 25 % volna asi za 4,3 h u laně) a signál hladu ztratí informaci. To porušuje požadavek, aby model fungoval obecně pro všechny druhy. Příčina: `b` i `T` laně jsou ze zimní trávy, kdy příjem odpovídá jen údržbě; validace `T ≤ 24 · C / E` připouští `f` těsně nad 1. **Návrh opravy (data, ne struktura):** D1 hodnoty uvnitř zdrojových rozsahů: laň `b` 0,94 a `T` 12 h (obě hranice rozsahu Willage-source), `f` 1,88, doplnění 5,7 d, hlad 50 po 22,6 h; zajíc `b` 0,09 a `T` 1,0 h (PRACOVNÍ), `f` 2,16, doplnění 4,3 d. D2 `T = 24 · b / 2` (laň 9 h, zajíc 0,84 h), `f` 2, doplnění 5 d, u laně mimo zdroj. Obojí s validací `f ≥ f_min` (návrh `f_min` 1,5, doplnění nejvýš `2 · d` dní) místo `T ≤ 24 · C / E`. Dotaz na Willage-source: maximální trvalý příjem býložravců jako násobek údržby. Nerozhodnuto za Jana, **doplněn odkaz** do R5-33. |
| P-04 | Střední | OVĚŘENO čtením kódu | R5-39: „Critical ve 4. dni půstu“ a „únava po 14 dnech“ nesedí. Kód: Critical je `hunger > 90` (`PotrebyModule.cs` ř. 542), od vstupu spánek ubírá jen polovinu únavy (`HungerSleepFactor` ř. 326 až 330: prvních 8 celých dní 0,5, pak 0), +2 únavy za den po 14 dnech. V novém modelu Critical nastane 96 h po vyprázdnění žaludku, od plné hostiny vlk 160,8 h, laň 114,0 h, zajíc 97,7 h, člověk 110,4 h (5. až 7. den). Postih tedy začíná vstupem do Critical a s „hladovění bez postihu“ (3.1 bod 25) koliduje dřív, než plán tvrdil. **Opraveno** v R5-39; volba A nebo C zůstává Janovi. |
| P-05 | Střední | OVĚŘENO čtením kódu | Past pro 5B: `TrackHungerCriticalHours` interpoluje hodiny v Critical z `hungerRate` a `valueBefore` (`HoursSpentAboveCriticalThreshold` ř. 517 až 520), tedy z růstu hladu v `potreby`. U odvozeného hladu tento růst neplatí; čítač se musí počítat ze signálu `vyziva` a po synchronizaci hladu (prototyp měl pořadí obráceně, 20.3). Doplnit test do 5B: vstup do Critical v čase `24 · b + 96` h od plné hostiny. |
| P-06 | Nízká | OVĚŘENO čtením | Sekce 17.6 a 18 (experiment 18.3, model 1 : 2) neměly štítek a jejich čísla odporují 5.7. **Opraveno** štítkem HISTORIE. 10.3 „všechny testy jelena beze změny“ platí jen bez R5-37 A (faktor Eat 0 mění konec Eat); TVRZENO, neověřeno. |
| P-07 | Nízká | OVĚŘENO výpočtem | Zaokrouhlení: laň hlad 24 po plné hostině je analyticky 8,6 h (20.3 uvádí 8,7, zřejmě krok tiku); kJ na bod žaludku zajíce 4,48 (tabulka 4). Neopravováno. |

**Otázky R5-31 až R5-43:** žádná není rozhodnuta za Jana, doporučení jsou zdůvodněná. Chybí výslovně: (1) volba dat býložravců a validace `f_min` (P-03, patří k R5-33 a R5-35); (2) čítač Critical u odvozeného hladu (P-05, technické, rozhodne implementace bez Jana). R5-39 nově ukazuje, že varianta A ponechává postih od vstupu do Critical.


## 21. Revize 5: rozhodnutí Jana 14. 12. 2026 (09:13), násobicí hlad, data D1 a křivky odezvy

Výchozí stav: kontrola 9f72050 (c21de88, nálezy P-01 až P-07 v 20.8). Prototyp mimo repo v `/tmp/m34` (kopie repa, nic z něj se nekomituje). Kód MiniMax jsem nečetl.

### 21.1 Rozhodnutí a kde jsou v plánu

| Rozhodnutí Jana (14. 12. 2026, 09:13) | Kde v plánu |
|---|---|
| R5-32: hlad násobením | 3.1 bod 28, 5.7, 21.2 |
| P-03, R5-33, R5-35: býložravci D1, validace `f ≥ 1,5`, dotaz Willage-source | 3.1 bod 29, 7.1, 7.2, 9.2, 21.6 |
| R5-39, P-05: kritické pásmo vypnuté pro druhy s `vyziva` | 3.1 bod 30, 5.7, 9.2 bod 9, 11 DEV 15, 21.2 |
| R5-37: Eat faktor 0 | 3.1 bod 31, 7.1, 9.1, 11 DEV 18, 21.5 |
| Křivky odezvy nové v řezu 5 | 3.1 bod 32, 5.5, 7.1, 9.0 (5K), 10.5 bod 12a, 11 DEV 17, 21.4 |
| Ostatní podle doporučení | 3.1 bod 33, sekce 15 |

### 21.2 Násobicí hlad: přepočet (OVĚŘENO prototypem 14. 12. 2026)

**[Aktualizace revize 6: řádky zajíc (D1) a příklad laně v této sekci jsou nahrazené 22.3; laň s plným zásobníkem je beze změny, laň s prázdným zásobníkem a zajíc se změnily (D2). Vlk a člověk beze změny.]**

**Vlastnosti tvaru (OVĚŘENO výpočtem a během):** `H = (1 − S / C) · (50 + 50 · (1 − B / Bmax))`. Plný žaludek: `H = 0` při libovolném `B`. Prázdný žaludek: `H = 50 + 50 · (1 − B / Bmax)`. Při plném zásobníku je to stejný průběh jako v aditivním tvaru (časy z plné hostiny se nemění: hlad 50 po `24 · b` h, hlad 100 po `24 · b + 120` h). Liší se jen stav s prázdným zásobníkem a částečně plným žaludkem.

**Seed `hunger:` (R5-42 A, beze změny):** `H ≤ 50`: zásobník plný a `S = C · (1 − H / 50)`; `H > 50`: žaludek prázdný a `B = Bmax · (1 − (H − 50) / 50)`. V obou větvích násobicí tvar vrátí přesně `H` (jeden ze dvou činitelů je krajní). OVĚŘENO celou sadou (73 míst se `hunger:`, 21.5).

**Časy bez jídla po plném žaludku (OVĚŘENO, krok 30 tiků):**

| Druh | Zásobník | Hlad 24 | Hlad 50 | Hlad > 90 | Hlad 100 | Hlad za 6 / 12 / 24 / 48 h |
|---|---|---|---|---|---|---|
| vlk | plný | 31,1 h | 64,8 h | 160,8 h | 184,8 h | 4,6 / 9,3 / 18,5 / 37,0 |
| vlk | prázdný | 6,0 h | 13,2 h | 40,9 h | 64,8 h | 23,9 / 45,8 / 83,0 / 93,0 |
| laň (D1) | plný | 10,8 h | 22,6 h | 118,6 h | 142,6 h | 13,3 / 26,6 / 50,6 / 60,6 |
| laň (D1) | prázdný | 3,0 h | 6,2 h | 11,3 h | 22,6 h | 48,9 / 95,6 / 100 / 100 |
| zajíc (D1) | plný | 1,1 h | 2,2 h | 98,2 h | 122,2 h | 51,6 / 54,1 / 59,1 / 69,1 |
| zajíc (D1) | prázdný | 0,2 h | 0,6 h | 0,9 h | 2,2 h | 100 |
| člověk | plný | 7,0 h | 14,4 h | 110,4 h | 134,4 h | 20,8 / 41,7 / 54,0 / 64,0 |
| člověk | prázdný | 1,2 h | 2,6 h | 4,7 h | 14,4 h | 96,5 / 99,0 / 100 / 100 |

Analytická kontrola (OVĚŘENO): hlad 50 po `C / e` (vlk 64,8 h, laň 22,6 h, zajíc 2,2 h, člověk a skřet 14,4 h), hlad 100 po `C / e + 120` h; P-07 (laň hlad 24 = 8,6 h) platil pro staré `b` 0,75 a je bezpředmětný, s D1 je to 10,8 h. Hlad > 90 je jen hodnota pásma; postih je pro druhy s `vyziva` vypnutý (bod 30).

**Příklad vlk (Feed, mrtvola 100 kg, faktor 0, OVĚŘENO):** z hladu 100 skončí `Sated` po 1 082 tikách (1,8 h), snědeno 9,42 kg, hlad 0, žaludek plný (aditivní tvar: `StomachFull` při hladu 48,7); z hladu 75 stejně; z 50 po 1 034 tikách a 9,00 kg; z 30 po 624 tikách a 5,40 kg. Vyhladovělý vlk (zásobník 0) po jednom plném žaludku: hlad 24 za 6 h, 50 za 13,2 h, 83 za 24 h; zásobník přitom stoupne na 34 % a znovu klesá. Plné jídlo jednou za 24 h: hlad před jídlem 100, 83, 66, 48, 19, 19, 19 (dny 0 až 6), tedy návrat k normálu za 4 dny. Doplnění zásobníku z 0 při stále plném žaludku: 2,94 dne (`f` 2,70).

**Příklad laň (Eat, D1, faktor 0, OVĚŘENO):** z hladu 100 skončí Eat `Sated` po 1 902 tikách (3,2 h) při hladu 0 a plném žaludku; z 50 po 1 695 tikách, z 30 po 1 021 tikách; s faktorem 1 (dnešní řez 3) končí při hladu asi 20 a bliká (21.3). Po plném žaludku s plným zásobníkem hlad 24 za 10,8 h a 50 za 22,6 h; s prázdným zásobníkem hlad 24 za 3,0 h, 50 za 6,2 h a 100 za 22,6 h. Jedno plné jídlo denně ji z hladu 100 nedostane (0,94 dne energie na jídlo, hlad před jídlem stále 100); ze 100 se dostane jen častějším příjmem, doplnění zásobníku z 0 při stále plném žaludku 5,68 dne (`f` 1,88). Zajíc 4,31 dne (`f` 2,16), člověk 2,66 dne (`f` 2,88).

**Dopad na lov (práh 24, OVĚŘENO):** z plného zásobníku je vlk znovu lovem 31,1 h po hostině (beze změny proti aditivnímu tvaru). Z hladovění dřív tvar dával hlad asi 50 hned po hostině a lov blokoval jen plný žaludek; teď je hlad 0 a vlk loví až po 6 h (hlad 24 při 24 % volného žaludku). Blokování lovu (`RequiresStomachSpace`, R5-25 A): žaludek 0/50 a 20/50 lov dovolí, 40/50 a 50/50 ne; v násobicím tvaru ale hlad při volnu pod 24 % nedosáhne prahu lovu nikdy (`H ≤ volno · 100`), proto příznak působí jen jako pojistka. Test 5B musí příznak ověřit konfigurací, kde hlad prahu dosáhne (např. práh lovu nižší než volno), jinak test příznak nerozliší.

**Kritické pásmo vypnuté (OVĚŘENO bez spánku):** po 20 dnech bez jídla (hlad 100, `IsStarving`) má vlk, laň, zajíc i člověk stejnou únavu jako sytý jedinec (190,00), tedy bez +2 za den po 14 dnech; poloviční regenerace ve spánku je v prototypu vypnutá stejnou podmínkou, ale během se spánkem NEMĚŘENO (test v 5B, 9.2 bod 9).

**Účet energie (OVĚŘENO):** 30 dní náhodného krmení, chyba účtu do 2e-10 kJ u všech pěti druhů.

### 21.3 Blikání a hystereze (OVĚŘENO)

Dlouhý běh vlka (mrtvola 1 000 kg, 120 h): 8 až 9 startů Feed, **0 krátkých** (pod 100 tiků) pro práh obnovy 0, 0,05 i 0,25 a rychlosti trávení 0,5 až 2krát (**jen s lineární křivkou**, viz níže). Laň Eat (48 h): s faktorem 0 dvanáct (pro rychlost 0,5 osm) startů a **0 krátkých** pro práh 0 i 0,25; s faktorem 1 (řez 3) 50 až 63 startů a 13 až 23 krátkých, práh 0,25 pomáhá jen částečně. Přerušení žízní, útěkem a únavou fungují jako dřív.

Důvod: hlad 0 = plný žaludek a po konci jídla je skóre krmení pod Idle, dokud se žaludek nevyprázdní na hlad asi 24. **Oprava kontrolou b61e2c7 (Q-02):** spouštěč potřeby je v kódu `urgency > 0` (`DecisionModule.Assembly.cs` ř. 356 až 366), tedy platí už při hladu nad 0; krmení se nerozběhne jen proto, že skóre při nízké síle potřeby nepřekoná Idle. To závisí na datech (křivka, váhy, cena), ne na tvaru hladu. **Se stejnou prototypovou smyčkou a koncavní křivkou `Power` 0,25 na Feed nebo Eat (kontrola, spuštěno 14. 12. 2026):** bez prahu vlk 185 startů a 71 krátkých, laň 76 startů a 39 krátkých; s prahem 0,25 žádný krátký start (`Power` 0,5: vlk bez prahu 30 startů, 0 krátkých, laň 30 a 0, s 0,25 vlk 14 a laň 12). Hystereze tedy v násobicím tvaru účinek **má**, jakmile křivka 5K zvýší sílu potřeby při nízkém hladu; otázka R5-47.

### 21.4 Křivky odezvy (návrh pro 5K; prototyp OVĚŘEN)

**Princip** (inspirace jen principy: evaluátory CrystalAI, Infinite Axis Utility Davea Marka): vstup normovaný na 0 až 1 projde křivkou na 0 až 1 a výsledek vstupuje do skóre. V řezu 5 se křivka použije na **sílu potřeby**; vzdálenost zůstává dnešní hyperbolou (R5-45), seznam úvah jako data je R5-44.

**Typy (2 nové veřejné, 0 alokací):**
- `ResponseCurveKind`: `Linear` (výchozí, `y = x`), `Power` (`y = x^p`, `p > 0`), `Logistic` (`y = (σ(k · (x − m)) − σ(−k · m)) / (σ(k · (1 − m)) − σ(−k · m))`, normovaná tak, aby `y(0) = 0` a `y(1) = 1`; `m` 0 až 1, `k > 0`).
- `ResponseCurve` (readonly struct: `Kind`, `Exponent`, `Midpoint`, `Steepness`; `Evaluate(double x)` ořízne `x` na 0 až 1). Výchozí hodnota struktury je `Linear`, takže každá definice bez křivky se chová jako dnes.

**Kde žijí data (NÁVRH, R5-46 A):** `ActivityDefinition.NeedCurve` v katalogu činností; referenční katalog má všude lineární křivku (žádná konstanta vlka). PAR M06: `need_curve_kind`, `need_curve_exponent`, `need_curve_midpoint`, `need_curve_steepness` (7.1).

**Kde se použije:** `TriggerMet`: `strength = Clamp(NeedCurve.Evaluate(urgency) · importance, 0, 1)`; spouštěč beze změny (`urgency > 0`), takže křivka mění pořadí a skóre, ne přípustnost. Trace ukazuje `NeedStrength` po křivce.

**Hodnoty (OVĚŘENO, urgence 0; 0,1; 0,25; 0,5; 0,75; 0,9; 1):**

| Křivka | Výstup |
|---|---|
| `Linear` | 0; 0,100; 0,250; 0,500; 0,750; 0,900; 1 |
| `Power` p 2 | 0; 0,010; 0,062; 0,250; 0,562; 0,810; 1 |
| `Power` p 0,5 | 0; 0,316; 0,500; 0,707; 0,866; 0,949; 1 |
| `Logistic` m 0,5, k 10 | 0; 0,011; 0,070; 0,500; 0,930; 0,989; 1 |
| `Logistic` m 0,3, k 12 | 0; 0,058; 0,337; 0,915; 0,996; 0,999; 1 |

Příklad: vlk s hladem 24 má dnes sílu 0,24; s `Power` 2 by měl 0,058 (při malém hladu lov skoro nechce), s logistikou m 0,5 0,07. Jde jen o ukázku tvaru; referenční data zůstávají lineární.

**OVĚŘENO:** 100 000 vyhodnocení logistiky 0 B alokací; čistá funkce (`Math.Pow`, `Math.Exp`), determinismus jako u stávajícího skóre (stejné operace v témž pořadí). Celá sada s křivkou v kódu a výchozí lineární křivkou: **1 531 OK, 0 chyb** (kopie repa s jen křivkami).

**Testy 5K (NÁVRH, asi 15 až 20 asercí):** identita výchozí křivky (celá sada zelená, hash logu rozhodování referenčního scénáře beze změny); hodnoty tabulky pro `Power` a `Logistic` (tolerance 1e-9); okraje (0 → 0, 1 → 1, vstup mimo 0 až 1 se ořízne); monotonie; validace (exponent ≤ 0, NaN, střed mimo 0 až 1, strmost ≤ 0 vyhodí výjimku); 0 B při `SelectIntent` s nelineární křivkou; scénář, kde mocninná křivka změní pořadí dvou kandidátů (Eat proti Drink) a lineární ne.

**Dopad na počty:** typy 118 → **120** (grep 1.10: 121 řádků); PAR M06 +4 (ODHAD); přechody, graf vlka a mutace self-testu beze změny (53, 36, 15); DEV 17.

### 21.5 Dopad na existující testy (OVĚŘENO spuštěním celé sady na kopiích)

| Kopie | Obsah | Výsledek |
|---|---|---|
| repo + křivky (výchozí lineární) | jen 5K | **1 531 OK, 0 chyb** |
| repo + model (násobicí, D1, Critical vypnuté) + křivky, `VyzivaModule` jen tam, kde ho testy vytvářejí | 5B bez Feed | **1 529 OK, 2 chyby**: `NutritionTests` ř. 26 a 32 (hodnota `Eat` v bodech hladu; v modelu plní žaludek, úprava v 5B) |
| totéž, model připojen ke všem referenčním potřebám | horní mez dopadu | **1 529 OK, 2 chyby** (tytéž); 3 testy „nasycení“ (Audit2B ř. 147, EventPaths ř. 90 a 108), které aditivní tvar shodil, teď procházejí, protože plný žaludek dává hlad 0 |
| prototyp 5A + model + křivky, Eat faktor 1 | | 1 524 OK, 7 chyb: 2 výše, 5 známých a plánovaných v 5A (HuntPaused 3, integrace 4B 2) |
| totéž, **Eat faktor 0** (R5-37 A) | | 1 523 OK, 9 chyb: navíc 2 aserce SCN.06 (`ScenarioTests.Utility.cs` ř. 165: konkurent Drink už nepřekoná běžící Eat, protože Eat bez ceny pokračování má vyšší skóre) |

**Dopad R5-37 na řez 3:** Eat končí hladem 0 místo asi 20 a bez blikání; mění se SCN.06 (oprava: test hystereze použije vlastní definici Eat s faktorem 1, záměr testu je hystereze, ne Eat). Ostatní testy jelena prošly (P-06 tím OVĚŘENO pro tuto sadu). Hashe řezu 3 se nemění (žádný golden test nepadl). Testy kritického pásma (druhy bez `vyziva`) prošly beze změny.

### 21.6 Data býložravců D1 a dotaz pro Willage-source (DQ-2, nejde o rozhodnutí)

**[NAHRAZENO revizí 6: reálná data D2 (22.2); DQ-2 zodpovědělo Willage-source `9; D1 a validace `f ≥ 1,5` neplatí.]**

| Druh | `E` kJ/den | `b` | `C` kJ | `T` h | `f = 24 · b / T` | Doplnění zásobníku z 0 |
|---|---|---|---|---|---|---|
| laň | 27 000 | 0,94 | 25 380 | 12 | 1,88 | 5,68 dne (analyticky `5 / (f − 1)` = 5,7) |
| zajíc | 3 200 | 0,09 | 288 | 1 | 2,16 | 4,31 dne (4,3) |
| vlk | 16 300 | 2,7 | 44 010 | 24 | 2,70 | 2,94 dne |
| člověk | 13 150 | 0,6 | 7 890 | 5 | 2,88 | 2,66 dne |
| skřet | 11 400 | 0,6 | 6 840 | 5 | 2,88 | 2,66 dne |

Všechny druhy splní `f ≥ 1,5`. kJ na bod žaludku: laň 507,6, zajíc 5,76.

**Návrh textu DQ-2 (posílá koordinátor, ne plán):** „Pro model hladu v řezu 5 potřebujeme u býložravců (laň, zajíc) maximální trvalý příjem energie (kJ za den nebo násobek údržby), kterého zvíře dosáhne po půstu nebo v době dostatku, a k tomu dobu průchodu bachorem nebo trávicím traktem při takovém příjmu. Pracovně používáme laň kapacita 0,94 denní potřeby a 12 h, zajíc 0,09 a 1 h, tedy příjem 1,9krát a 2,2krát údržba. Prosíme o rozsahy se zdroji a o to, zda je takový příjem reálný.“

### 21.7 Dispozice nálezů P-01 až P-07

| ID | Dispozice |
|---|---|
| P-01 | Opraveno v 5.5: výčet veřejných členů `VyzivaModule` a `SpeciesNutrition` (bez nových typů v 5B). |
| P-02 | Uzavřeno rozhodnutím Jana: násobicí tvar (R5-32). |
| P-03 | Uzavřeno rozhodnutím Jana: D1 a `f ≥ 1,5`; ověřeno 21.6; DQ-2. |
| P-04 | Bezpředmětné pro druhy s `vyziva`: kritické pásmo je vypnuté (R5-39); časy vstupu do hladu > 90 s D1 v 21.2. |
| P-05 | Bezpředmětné: čítač `TrackHungerCriticalHours` se pro druhy s `vyziva` nepočítá (9.2 bod 9); test „čítač zůstává 0“. |
| P-06 | Ověřeno spuštěním: s R5-37 A padá jen SCN.06 (21.5), ostatní testy jelena prochází. |
| P-07 | Bezpředmětné: čísla laně a zajíce se změnila (D1); nové v 21.2 a 21.6. |

### 21.8 Počty po revizi 5 (plán)

| Položka | Main | Po řezu 5 |
|---|---|---|
| Veřejné typy | 117 | **120** (+1 5A, +2 5K) |
| Řádky grep `ZASADY_API.md` 1.10 | 118 | **121** |
| PAR M06 | 41 | **48** (ODHAD) |
| PAR M03 | | 1 upravený, 3 nové (2 trávení a zásobník, 1 `stomach_flow_min_ratio`) |
| Přechody X8 | 50 | 53 |
| Graf vlka | 33 | 36 |
| Mutace self-testu | 14 | 15 |
| Aserce | 1 531 | asi 1 630 až 1 680 (ODHAD) |
| Upravené stávající testy | | `NutritionTests` 2, SCN.06 1 blok, 5 plánovaných v 5A, rigy Eat podle 10.3 |

### 21.9 Nové otázky (R5-44 až R5-47, sekce 15; nic není rozhodnuto za Jana)

- **R5-44** úvahy jako seznam dat: doporučení A (v řezu 5 jen `NeedCurve`).
- **R5-45** křivka vzdálenosti: doporučení A (ponechat hyperbolu `HalfDistanceM`).
- **R5-46** kde žijí parametry křivky: doporučení A (činnost v katalogu).
- **R5-47** zrušit `StomachResumeFraction`: autor doporučoval B (s lineární křivkou bez účinku), **kontrola b61e2c7 doporučuje A** (s koncavní křivkou 5K blikání bez prahu vrací, 21.3, Q-02); plán drží A.



### 21.10 Kontrola b61e2c7 (nezávislý skeptický recenzent, 14. 12. 2026)

**Verdikt:** čísla a testy revize 5 jsem přepočítal nezávisle a sedí; plán je po opravách připravený ke schválení Janem před kódem, s jednou změnou doporučení (Q-02, R5-47). Kód MiniMax prototypu jsem nečetl.

**OVĚŘENO (vlastní přepočet v Pythonu a vlastní běh prototypu `/tmp/m34` na kopii):** tabulka časů 21.2 (vlk, laň D1, zajíc D1, člověk; plný i prázdný zásobník; hlad 24, 50, > 90, 100 a hlad za 6, 12, 24, 48 h) souhlasí s mým nezávislým modelem na 0,1 h (rozdíly 22,6 proti 22,5 h jsou krok tiku 30); doplnění zásobníku `d / (f − 1)` (vlk 2,94, laň 5,68, zajíc 4,31, člověk 2,66 dne); jídlo jednou za 24 h (vlk 100, 83, 66, 48, 19, 19, 19; laň, zajíc a člověk stále 100, protože jeden plný žaludek je 0,94 až 0,6 denní potřeby); Feed vlka z hladu 100 snědl analyticky 9,42 kg a 1,79 h (prototyp 1 082 tiků, rozdíl 7 tiků odpovídá dojití); laň Eat 1 902 tiků (prototyp, analyticky 3,15 h = 1 892 tiků). Spuštěno celou sadou: kopie jen s křivkami **1 531 OK, 0 chyb**; model s křivkami **1 529 OK, 2 chyby** (`NutritionTests` „člověk 13150 kJ“ a „vlk 16300 kJ“); prototyp 5A a model s Eat faktor 1 **1 524 OK, 7 chyb** (2 výše, 3 pauza, 2 integrace 4B). **TVRZENO, nespuštěno znovu:** varianta Eat faktor 0 (1 523 OK, 9 chyb se SCN.06; z výstupu autora `exp_full_eat0.out`), horní mez „model ke všem potřebám“. Obecnost: vzorce používají jen `E`, `C`, `T`, `d` a Janových 50 a 50; vlčí konstanty jsou jen data referenčních druhů. Počty 120 typů (117 + 1 + 2), 121 řádků grepu, PAR 48 (41 + 3 + 4; 47 při R5-47 B), přechody 53, graf 36, mutace 15 jsou konzistentní. Fáze 5K před 5A je rozumná: je nezávislá na krmení, s výchozí křivkou mění jen výpočet (celá sada zelená) a 5A, 5B tak staví na hotovém skóre. Blokování lovu je pojistka: z `H = (1 − S / C) · (50 + 50 · deficit) ≤ 100 · volno` plyne, že při volném místu pod prahem lovu hlad prahu nedosáhne (OVĚŘENO výpočtem).

| ID | Závažnost | Stav | Nález a oprava |
|---|---|---|---|
| Q-01 | Střední | OVĚŘENO čtením 10.1 | Test list 10.1 (b), (c), (h), (j) byl z revize 4: hlad 50 a 100 jelena 18 a 138 h a zajíce 1,7 a 121,7 h (po D1 22,6 a 142,6 h, 2,2 a 122,2 h), „krmení z hladu 100 skončí `StomachFull` při hladu 50“ (nově `Sated` při hladu 0), validace `T ≤ 24 · C / E` (nově `f ≥ 1,5`). Test podle starého textu by padal. **Opraveno.** |
| Q-02 | Vysoká | OVĚŘENO během | **R5-47 B (zrušit `StomachResumeFraction`) není oprávněné.** Zdůvodnění „při plném žaludku je hlad 0, spouštěč nevznikne“ neplatí: spouštěč potřeby je v kódu `urgency > 0` (`DecisionModule.Assembly.cs` ř. 356 až 366), krmení se po `Sated` nerozběhne jen proto, že skóre při nízké síle potřeby nepřekoná Idle. Měření „0 krátkých bez prahu“ platí jen pro lineární křivku. Moje měření stejnou smyčkou (kopie s `NeedCurve` na Feed a Eat, faktor 0): `Power` 0,25 bez prahu vlk 185 startů z toho 71 krátkých, laň 76 a 39; s prahem 0,25 oba 0 krátkých; `Power` 0,5 bez prahu vlk 30 startů a laň 30 (laň se vrací k Eat po 10 tikách Idle), 0 krátkých, s prahem 14 a 12. Křivky 5K tedy blikání vracejí, a to v téže revizi. **Doporučení změněno na A** (ponechat prah), jinak by 5K a R5-47 B byly vzájemně v rozporu. Opraveno ve 21.3, 21.9, R5-47, 0.7; rozhodnutí je Janovo. |
| Q-03 | Nízká | OVĚŘENO čtením | 10.3 tvrdilo „testy beze změny: SCN.01 až SCN.07“, ale R5-37 A mění SCN.06 (21.5). **Opraveno.** |
| Q-04 | Střední | OVĚŘENO čtením | 10.3 „1 bod žaludku = 1 bod hladu“ platí jen při plném zásobníku; v násobicím tvaru je to 1 až 2 body (5.7 to říká správně). Testy se seedem `hunger:` nad 50 mají hlad při Eat klesající rychleji než dnes; 21.5 to neposuzuje (testy prošly, ale jen proto, že hodnoty neasertují). **Opraveno** textem, doporučuji v 5B test trajektorie Eat z hladu 80 (očekávaný sklon 1,6 bodu na bod). |
| Q-05 | Nízká | OVĚŘENO čtením skriptu | Řádky PAR křivky měly `code=ResponseCurve.cs` bez členu; `kontrola_shody.py` vyžaduje `Soubor.cs:Člen` a nalezení výchozí hodnoty v kódu a porovnává velikost písmen (`Linear`, ne `linear`). Do PAR 5K patří 4 řádky se členy `Kind`, `Exponent`, `Midpoint`, `Steepness`. **Opraveno** v 7.1. `NeedCurve` a `RequiresStomachSpace` jsou parametry `ActivityDefinition`, ne `DecisionConfiguration`, takže skript vlastní řádek PAR nevyžaduje. |
| Q-06 | Nízká | TVRZENO | Determinismus křivek: `Math.Pow` a `Math.Exp` jsou čisté, v kódu už je `Math.Pow`, `Sin`, `Cos` (`MovementModule.cs` ř. 234, 268); shoda hashe dvou běhů na jednom stroji je zajištěna, shoda bit po bitu mezi platformami u `Exp` a `Pow` není zaručena (neměřeno; ZASADY_API požaduje jen shodu běhů na stejném vstupu). 0 B: změřeno jen `Evaluate` (100 000 volání), `SelectIntent` s nelineární křivkou NEMĚŘENO; test v 5K to musí pokrýt (12a už požaduje). |
| Q-07 | Nízká | OVĚŘENO | Člověk, laň a zajíc jedním plným žaludkem denně hlad 100 nezmění (jeden žaludek je 0,6 až 0,94 denní potřeby); to je důsledek dat D1 a Janova požadavku na žaludek menší než den, ne chyba. Kritické pásmo vypnuté: bez spánku OVĚŘENO (únava 190,00 jako u sytého), se spánkem NEMĚŘENO (plán to uvádí správně). |


## 22. Revize 6: reálná data býložravců, rychlost žraní a rezerva (rozhodnutí Jana 14. 12. 2026, 09:46 a 09:50)

Výchozí stav: kontrola b61e2c7 (902329e, sekce 21.10). Prototyp mimo repo v `/tmp/m34/exp` (kopie repa s modelem 5B, křivkami a Eat faktor 0; nic se z něj nekomituje). Kód MiniMax jsem nečetl. Zdroj dat: `willage-source/mechaniky/organismus-hlad-zaludek-realne.md` `9.

### 22.1 Rozhodnutí a kde jsou v plánu

| Rozhodnutí Jana | Kde |
|---|---|
| Data býložravců reálná (D2), `EnergyStoreDays` podle druhu, D1 a „5 dní“ nahrazeny | 3.1 bod 34, 5.7, 7.1, 7.2, 22.2, 22.3 |
| R5-44 až R5-47 podle doporučení (R5-47 A) | 3.1 bod 35, sekce 15 |
| R5-48: varování v datech a příznak, žádná tvrdá kontrola | 3.1 bod 36, 5.7, 7.1, 22.6 |
| Rychlost žraní podle druhu | 3.1 bod 37, 5.7, 7.1, 9.2 bod 11, R5-50, 22.4 |
| Směr pro řez se zdravím (zásoby v řádu dnů, 0 = smrt, předtím příznaky) | 3.1 bod 38, sekce 8, 20.6, checklisty M12 a M06, ROZHODNUTI.md |
| Krátké starty zajíce s křivkou | 3.1 bod 39, R5-49, 22.5 |

### 22.2 Data druhů D2 (nahrazuje tabulky 20.2 a 21.6; PRACOVNÍ, kde je uvedeno)

**[Aktualizace 09:57: sloupec »Doplnění z 0« je doba návratu na startovací hodnotu; rezerva pak roste dál bez stropu (22.10).]**

Obecně: `C = E · b`, `Bmax = E · d`, `e = E / 24`, `r = C / T`, `f = r / e = 24 · b / T`, doplnění prázdné rezervy `d / (f − 1)` dní.

| Druh | `E` kJ/den | `b` | `C` kJ | `T` h | `d` dní | `Bmax` kJ | `f` | Doplnění z 0 | kJ na bod žaludku |
|---|---|---|---|---|---|---|---|---|---|
| vlk | 16 300 | 2,70 | 44 010 | 24 | 5 | 81 500 | 2,70 | 2,94 dne | 880,2 |
| laň | 27 000 | 0,94 | 25 380 | **21** | 5 | 135 000 | **1,07** | **67,3 dne** | 507,6 |
| zajíc | 3 200 | **0,089** | 284,8 | **1,335** | **3** | 9 600 | 1,60 | 5,0 dne | 5,70 |
| člověk | 13 150 | 0,60 | 7 890 | 5 | 5 | 65 750 | 2,88 | 2,66 dne | 157,8 |
| skřet | 11 400 | 0,60 | 6 840 | 5 | 5 | 57 000 | 2,88 | 2,66 dne | 136,8 |

**Citlivost laně na `T` (OVĚŘENO prototypem, 22.6):** `T` 17 h: `f` 1,33, doplnění 15,3 dne; `T` 21 h: `f` 1,07, 67,3 dne; `T` 25 h: `f` 0,90, příjem plného průtoku nekryje výdej, rezerva se nedoplní nikdy.

**Zdroje a spolehlivost (Willage-source `9):** laň `b` 0,94 je horní kraj rozsahu 0,56 až 0,94 (pozdní jaro, nízká až střední; v zimě 0,56); `T` 21 h je střed 17 až 35 h na seně a trávě (Milne 1980, vysoká pro rozsah; 12 h platí jen pro pelety); rezerva laně 5 dní PRACOVNÍ (tuk v kg neznámý, ukládání trvá týdny až měsíce). Zajíc `b` 0,089 je horní kraj 0,056 až 0,089 (nízká); `T` žaludku zajíce **neznámá**, 1,335 h je **pracovně odvozené** z příjmu 1,6krát základ (`T = 24 · b / 1,6`; nízká spolehlivost); rezerva 3 dny odpovídá tuku 255,9 g (asi 9 600 kJ) v prosinci (Myrcha 1968, střední); příjem zajíce 1,6 až 1,7krát zimní příjem je nízká spolehlivost. Vlk, člověk a skřet beze změny (20.2). Rozdíl proti M03: laň `C` 25 380 proti 4 500 kJ, zajíc 285 proti 800 kJ.

### 22.3 Přepočet časů (OVĚŘENO prototypem, krok 30 tiků)

Beze změny proti 21.2: vlk a člověk (obě řádky). Laň s plným zásobníkem je beze změny (10,8 / 22,6 / 118,6 / 142,6 h; čas do hladu 50 a 100 je `C / e` a `C / e + 24 · d` a na `T` nezávisí). Nové:

| Druh | Zásobník | Hlad 24 | Hlad 50 | Hlad > 90 | Hlad 100 | Hlad za 6 / 12 / 24 / 48 h |
|---|---|---|---|---|---|---|
| laň (D2) | prázdný | 5,0 h | 10,6 h | 19,1 h | 22,6 h | 28,5 / 56,9 / 100 / 100 |
| zajíc (D2) | plný | 1,1 h | 2,1 h | 59,8 h | **74,2 h** | 52,7 / 56,8 / 65,2 / 81,9 |
| zajíc (D2) | prázdný | 0,3 h | 0,7 h | 1,2 h | 2,1 h | 100 |

Analyticky: zajíc hlad 100 po `C / e + 24 · 3` = 2,1 + 72 = 74,1 h (prototyp 74,2). Jeden plný žaludek denně hlad 100 nezmění u laně, zajíce ani člověka (žaludek je 0,09 až 0,94 denní potřeby). Účet energie u zajíce (30 dní náhodného krmení) chyba do 1e-12 kJ, u laně 6e-11 kJ.

### 22.4 Rychlost žraní podle druhu (R5-50; hodnoty PRACOVNÍ)

Jednotka (ROZHODNUTO R5-50 A, Jan 10:21): **kJ potravy za herní hodinu** (`SpeciesNutrition.IntakeRateKJPerHour`), v kJ jako stav žaludku. Příjem za krok `min(rychlost · Δt, volné místo)`; kg = kJ / (10 · energie potravy na 100 g). Validace: rychlost > `C / T` (jinak by žaludek nešel naplnit nad průtok trávení), varování < 2 · `C / T`.

| Druh | Rychlost kJ/h | Ekvivalent dnešních bodů za hodinu | `C / T` kJ/h | Násobek `C / T` | Poznámka |
|---|---|---|---|---|---|
| vlk | 26 406 | 30 bodů · 880,2 | 1 834 | 14,4 | asi 5,3 kg masa za hodinu, plný žaludek za 1,8 h (OVĚŘENO) |
| laň | 10 152 | 20 bodů · 507,6 | 1 209 | 8,4 | pastva |
| člověk | 3 156 | 20 bodů · 157,8 | 1 578 | 2,0 | na hranici varování |
| skřet | 2 736 | 20 bodů · 136,8 | 1 368 | 2,0 | jako člověk |
| zajíc | 684 | 120 bodů · 5,70 | 213 | 3,2 | PRACOVNÍ (zdroj chybí) |

Vlk, laň a člověk jsou **ekvivalenty dnešních testovacích hodnot**, příjem je tedy shodný. OVĚŘENO během: krmení vlka z hladu 100, 75, 50 a 30 skončí v tikách 1 082, 1 082, 1 034 a 624 (9,42; 9,42; 9,00; 5,40 kg), stejně jako v 21.2. **Laň se jedinou změnou liší: Eat z hladu 100 a 75 skončí v tiku 1 710 místo 1 902 (z 50 po 1 695 a z 30 po 1 021 beze změny)**; důvod je nové `T` 21 h místo 12 h (žaludek se během jídla vyprazdňuje pomaleji, plný je dřív), ne rychlost žraní. Člověk: 10denní pastva v 22.5 (rychlost 3 156 kJ/h, příjem 0,98 výdeje).

### 22.5 Pastva, hlad a krátké starty (OVĚŘENO prototypem, 10 dní = 144 000 tiků, pokud není uvedeno jinak)

**[Aktualizace 09:57: tabulky laně a zajíce níže počítají se stropem rezervy; bez stropu (rozhodnuto) platí 22.10.1: příjem laně 1,33 (T 17 h) a 1,07 (T 21 h), rezerva 231 % a 130 % po 20 dnech, zajíc příjem 1,26 a rezerva 188 % po 10 dnech, hlad zajíce 29,9. Počty startů a krátkých startů R5-49 jsou ve 22.11.]**

**Laň (rychlost 10 152 kJ/h, lineární křivka, prah 0,25, z plného stavu, 20 dní):**

| `T` | `f` | Starty (krátké) | Hlad průměr (max) | Rezerva po 20 dnech | Příjem / výdej |
|---|---|---|---|---|---|
| 17 h | 1,33 | 46 (0) | 13,6 (24) | 100 % | 1,00 |
| 21 h | 1,07 | 46 (0) | 13,6 (24) | 100 % | 1,00 |
| 25 h | 0,90 | 48 (0) | 13,2 (24) | **61 %** | **0,89** |

Čas laně za 10 dní (`T` 21 h): Eat 13 %, Rest 33 %, Drink 17 %, Idle 38 %; člověk: 33 startů, 0 krátkých, hlad 14, rezerva 100 %, příjem 0,98 výdeje.

**Laň po půstu (rezerva 0, žaludek plný, 30 dní pastvy):**

| `T` | Rezerva po 30 dnech | Hlad průměr | Příjem / výdej |
|---|---|---|---|
| 17 h | 100 % | 13,4 | 1,15 |
| 21 h | **45 %** | 13,0 | 1,07 |
| 25 h | **0 %** | 13,6 | 1,00 |

**Zajíc s potřebami laně** (izolace výživy od únavy zajíce; `T` 1,335 h, rezerva 3 dny, lineární křivka): rychlost 684 kJ/h: 140 startů, 0 krátkých, hlad průměr 21, rezerva 100 %, příjem 0,99 výdeje; rychlost 1 200 kJ/h: 165 startů, **37 krátkých** (jídlo trvá `φ · C / (v − r)` = 0,07 h, protože žaludek je malý a rychlost vysoká), hlad 16; rychlost 2 400 kJ/h: 13 krátkých.

**Zajíc s referenčními potřebami zajíce (R5-51):** 70 až 76 % času v Rest, příjem 0,61 výdeje při rychlosti 684 kJ/h, 0,74 při 1 200, 0,79 při 2 400 a 0,84 při 6 000; při `T` 0,8 h a 2 400 kJ/h 0,95. Bez Rest v konfiguraci nutí kolaps únavou odpočinek 89 % času. **Příčina je únava zajíce v potřebách, ne výživa.**

**R5-49: zajíc (potřeby laně, 684 kJ/h), start / krátké starty:**

| Křivka | Prah 0 | Prah 0,25 | Odvozený 0,41 |
|---|---|---|---|
| lineární | 140 / 0 | 140 / 0 | 142 / 0 |
| `Power` 0,5 | 212 / 28 | 201 / 28 | **187 / 0** |
| `Power` 0,25 | 479 / 367 | 271 / 157 | **196 / 0** |
| logistická (střed 0,3, strmost 12) | 168 / 0 | 168 / 0 | 175 / 4 |

Rychlost 1 200 kJ/h: odvozený práh vyjde 0,87 a dává 104 startů a 0 krátkých u všech křivek (hlad průměr 24, rezerva 100 %); fixní 0,25 dává u `Power` 0,25 191 krátkých startů. Odvozený práh: `φ = clamp(max(StomachResumeFraction, MinMealHours · (v − r) / C), 0, 1)` s `MinMealHours` 0,25 h (150 tiků). Výsledek pro ostatní druhy (výpočet z 22.4 a 22.2): vlk 0,14, laň 0,088, člověk 0,05, tedy ve všech případech 0,25 (beze změny). Hranice 100 tiků pro „krátký start“ je metrika prototypu; skutečné jídlo zajíce s malým žaludkem je přirozeně krátké, proto R5-49 B.

### 22.6 Skrytý pokles rezervy a příznak (OVĚŘENO)

**[Aktualizace 09:57: hodnoty rezervy po půstu T 17 h (100 %) a příjem 1,15 platí se stropem; bez stropu 196 % a 1,33 (VÝPOČET). Příznak `IsReserveDeclining` nesvítí ani bez stropu při T 17 a 21 h (OVĚŘENO, 22.11).]**

Tabulky 22.5: laň při `T` 25 h má hlad v průměru 13,2 a max 24, a přesto rezerva klesne za 20 dní na 61 %; laň po půstu (`T` 21 h) má za 30 dní hlad průměr 13,0, ale rezervu 45 %. **Násobicí hlad plného žaludku je 0 bez ohledu na zásobník, takže hlad pokles rezervy neukáže.** Proto `IsStarving` (`B = 0` a `S = 0`), `EnergyStoreFraction` a `IsReserveDeclining` (5.7); v řezu 5 bez postihu. Test: laň s `T` 25 h na pastvě 20 dní (příznak svítí, hlad pod 25), laň s `T` 21 a 17 h z plného stavu (příznak nesvítí), po půstu se rezerva zvyšuje (příznak nesvítí), data s `f < 1` dají varování (ne výjimku).

### 22.7 Celá sada testů (OVĚŘENO spuštěním na prototypu)

Prototyp 5A a model s křivkami a Eat faktor podle konfigurace prototypu (v textu autora »1«, rozhodnuto je 0, R5-37 A; kontrola S-06) a s daty D2: **1 524 OK, 7 chyb** (2 hodnotové testy `NutritionTests` a 5 plánovaných v 5A, tytéž jako v 21.5); data D2 tedy nemění počet ani druh chyb. **Kontrola 22.10.1: i bez stropu rezervy 1 524 OK / 7 chyb (tytéž).** Kopie jen s křivkami (1 531 / 0) a kopie s modelem a Eat faktor 0 nejsou s D2 znovu spuštěny (TVRZENO: D2 jsou data referenčních druhů laně a zajíce, které neovlivňují kopii jen s křivkami).

### 22.8 Počty po revizi 6 (plán)

| Položka | Main | Po řezu 5 |
|---|---|---|
| Veřejné typy | 117 | **120** (+1 5A, +2 5K), beze změny proti 21.8 |
| Řádky grep `ZASADY_API.md` 1.10 | 118 | **121** |
| PAR M06 | 41 | **49** (ODHAD; R5-49 A rozhodnuto 10:21: `min_meal_hours`) |
| PAR M03 | | 1 upravený, **5 nových** (`stomach_emptying_hours`, `energy_store_days`, `intake_rate_kj_per_hour`, `energy_store_min_days`, `energy_store_max_days`); `stomach_flow_min_ratio` zrušen |
| Přechody X8 | 50 | 53 |
| Graf vlka | 33 | 36 |
| Mutace self-testu | 14 | 15 |
| Aserce | 1 531 | asi 1 610 až 1 650 (ODHAD) |
| Veřejné členy (0 nových typů) | | `IntakeRateKJPerHour`, `IntakeFlowRatio`, `EnergyStoreFraction`, `IsReserveDeclining`, `MinMealHours` (R5-49 A), `EnergyStoreMinDays`, `EnergyStoreMaxDays` (R5-52 c A) |
| Rozsah rezervy (R5-52 a A, b A, c A, d A, ROZHODNUTO 10:21) | | M03 +2 řádky PAR (`energy_store_min_days`, `energy_store_max_days`, započtené v pěti nových výše) a 2 volitelná pole `SpeciesNutrition` (`EnergyStoreMinDays` čte hladový vzorec přes `Bref`, `EnergyStoreMaxDays` jen data); M06 beze změny (PAR 49), 0 nových typů |
| Rezerva bez stropu (09:57, ROZHODNUTO) | | 0 nových členů a typů; změna dynamiky v 5.7; +6 až 8 asercí (12e), součást odhadu 1 610 až 1 650 |

### 22.9 Otevřené otázky a dotaz Willage-source

- **[ROZHODNUTO Janem 14. 12. 2026, 10:21]** R5-49 A, R5-50 A (se S-03), R5-51 A. [HISTORIE:] otevřené otázky revize 6.
- **[ROZHODNUTO Janem 14. 12. 2026, 10:21]** R5-52 a A, b A, c A, d A; **R5-53 odloženo do zdravotního řezu**. [HISTORIE:] Jan 09:57 a 09:59 jsou ROZHODNUTÉ jen v rozsahu 22.10 (bez stropu, rozsah jako data), zbytek je návrh (22.10.2 až 22.10.5).
- **DQ-3 (návrh textu, posílá koordinátor):** „U zajíce potřebujeme (1) dobu průchodu potravy žaludkem nebo celým traktem a skutečný denní příjem energie v létě, (2) jak rychle zajíc jí (kg čerstvé potravy nebo kJ za hodinu při pastvě) a kolik času denně pase, (3) kolik času denně odpočívá a jak se mu s aktivitou mění únava. U laně rychlost žraní na pastvě (kg sušiny za hodinu) a velikost tukové rezervy v kJ. (4) Pro vlka, laň, zajíce a člověka: tuková rezerva v kJ a ve dnech potřeby, dolní mez optima (od které začíná podvýživa), horní mez (od které obezita) a sezónnost. Jde o pracovní hodnoty rychlosti žraní a potřeb zajíce v řezu 5.“


### 22.10 Rezerva bez stropu a rozsah optima (rozhodnutí Jana 09:57 a 09:59; R5-52; návrh Jana 10:06 až 10:11, R5-53)

**ROZHODNUTO (Jan 14. 12. 2026, 09:57):** `EnergyStoreDays` je **optimální (startovací) rezerva, ne strop**. 0 = smrt (řeší zdravotní řez). Nad prahem obezity (datum druhu, zdravotní řez) přijdou postihy. **Horní strop rezervy nebude.** Pro řez 5 z toho plyne: strop `Bmax` se **ruší**, deficit rezervy ve vzorci hladu je omezený zdola nulou (nad optimem 0), žádné postihy obezity v řezu 5.

**ROZHODNUTO (Jan 14. 12. 2026, 09:59):** organismus má denní energetický výdej (existující `DailyEnergyNeedKJ`) a **optimální provozní energetickou kapacitu jako ROZSAH** (dolní a horní mez optima rezervy ve dnech potřeby, datum druhu) a **startovací hodnotu**; pod dolní mezí později podvýživa, nad horní obezita, 0 smrt, bez stropu. **Nerozhodnuto** (jen návrhy): reference deficitu, způsob startovací hodnoty, rozsah v řezu 5 (R5-52) a vzorec pro výchozí hodnotu (R5-53).

**Co se mění v modelu (5.7, OVĚŘENO prototypem):** (1) **dynamika:** při `S > 0` trvá trávení vždy rychlostí `r` a `B` se mění o `r − e` bez horní hranice (dříve při `B = Bmax` klesalo `S` jen o `e`); při `S = 0` `B` klesá o `e`; při `B = 0` a `S = 0` příznak hladovění. (2) **hlad:** `H = (1 − S / C) · (50 + 50 · max(0, 1 − B / Bref))`, kde `Bref` je reference deficitu (R5-52 a; dnes `Bref = Bmax = E · EnergyStoreDays`, tedy se stejnými čísly jako dřív pro `B ≤ Bmax`). (3) `EnergyStoreFraction` může být větší než 1 (rozsah 0 až neomezeně). (4) Čtení ze seedu a `SetState` bez horního ořezu. Účet energie `S + B = start + příjem − výdej` platí (reziduum do 2e-6 kJ po 20 dnech).

#### 22.10.1 Dopad na prototyp (OVĚŘENO, /tmp/s6: kopie prototypu 5B s přepínačem stropu; žízeň zapnutá; 20 dní z plného stavu, lineární křivka, práh 0,25)

**Laň (rychlost 10 152 kJ/h):** se stropem je reprodukce 22.5 (OVĚŘENO shodou), bez stropu platí:

| `T` | Strop | Starty (krátké) | Hlad průměr (max) | Rezerva po 5 / 10 / 20 dnech | Příjem / výdej |
|---|---|---|---|---|---|
| 17 h | se stropem | 46 (0) | 13,6 (24) | 100 / 100 / 100 % | 1,00 |
| 17 h | **bez stropu** | 58 (1) | 13,7 (24) | **133 / 165 / 231 %** | **1,33** |
| 21 h | se stropem | 46 (0) | 13,6 (24) | 100 / 100 / 100 % | 1,00 |
| 21 h | **bez stropu** | 48 (0) | 13,5 (24) | **107 / 115 / 130 %** | **1,07** |
| 25 h | obojí | 48 (0 až 1) | 13,2 (24) | 90 / 80 / 61 % | 0,90 |

Příjem laně na pastvě je tedy `f · e` (1,33 a 1,07), ne `e`: rezerva roste o `(f − 1) · e` denně (analyticky T 17 h: +8 830 kJ/den = +6,5 % `Bmax`/den; T 21 h: +2 006 kJ/den = +1,5 %/den; shoda s měřením). **Hlad zůstává v pásmu 0 až 24** (max), příznak `IsReserveDeclining` nesvítí (T 17 a 21 h) a svítí 100 % času (T 25 h). **Laň po půstu (rezerva 0, plný žaludek, 30 dní; VÝPOČET, nespuštěno):** T 17 h 196 % (dřív 100 %), T 21 h 45 % a T 25 h 0 % beze změny.

**Zajíc s potřebami laně (684 kJ/h, `T` 1,335 h, lineární křivka, práh 0,25, 10 dní):** se stropem 140 startů (2 krátké), hlad 21,1 (max 47), příjem / výdej 1,00; **bez stropu 136 startů (0 krátkých), hlad 29,9 (max 50), rezerva 163 % po 5 a 188 % po 10 dnech, příjem / výdej 1,26.** Bez stropu se žaludek zajíce vyprazdňuje rychlostí `r` (ne `e`), je častěji prázdný a hlad je vyšší, ale nepřekročí 50 (deficit 0).

**Vlk (modul, žaludek plný při každém krmení, 20 dní; OVĚŘENO shodou s analytikou):**

| Krmení | Se stropem | **Bez stropu** (rezerva po 20 dnech) | Přírůstek |
|---|---|---|---|
| plný žaludek trvale | 100 % | **780 %** (10 dní: 440 %) | +554 200 kJ = `(r − e) · 480 h` |
| 1krát denně do plna | 100 % | **780 %** | +554 200 kJ |
| **1krát za 2 dny do plna** | 100 % | **240 %** (10 dní: 170 %) | **+114 100 kJ** = 10 · (44 010 − 32 600) |

Důsledek: bez stropu a bez snížení hladu nad optimem rezerva u druhů s `f > 1` roste, dokud je potrava (laň 1,5 až 6,5 %/den, zajíc asi 13 %/den v prvních 5 dnech, vlk při jídle jednou za 2 dny +7 %/den `Bmax`). Žádný postih v řezu 5 (rozhodnuto), obezitu řeší zdravotní řez (R5-52 d).

**Celá sada testů (OVĚŘENO):** prototyp 5A a model, strop vypnut: **1 524 OK, 7 chyb**, tytéž (2 hodnotové `NutritionTests` řádky 26 a 32, 5 plánovaných v 5A: SCN.08 dvakrát, DOČASNĚ do řezu 5, dvě integrační Detected); zrušení stropu tedy nemění počet ani druh chyb (žádný dnešní test na strop nespoléhá).

#### 22.10.2 R5-52 (a): od které hodnoty se počítá deficit (OVĚŘENO prototypem; meze jsou jen NÁVRH)

Pro ilustraci `L` = 0,4 · start (vlk 2 dny proti 5), `U` = 2 · start (10 dní). Hlad s prázdným žaludkem podle rezervy (platí pro všechny druhy, jde o poměr):

| Rezerva (% startu) | 100 | 70 | 40 | 20 | 10 | 0 |
|---|---|---|---|---|---|---|
| deficit od `L` (dolní mez) | 50 | 50 | 50 | 75 | 88 | 100 |
| deficit od startu | 50 | 65 | 80 | 90 | 95 | 100 |
| deficit od `U` (horní mez) | **75** | 82 | 90 | 95 | 98 | 100 |

Vlk po 4 dnech půstu, pak hostina do plna (hlad těsně před jídlem; rezerva): 1krát denně: od `L` 50, 50, 50 ...; od startu 63, 50, 50 ...; od `U` 82, 73, 64, 56, 50. **1krát za 2 dny:** od `L` stále 50; od startu 63, 56, 50; od `U` 82 až 60 ještě při rezervě 158 %. Laň po 3 dnech půstu (rezerva 59 %) a 10 dnech pastvy: hlad po půstu 50 (od `L`), 71 (od startu), 85 (od `U`), ale **pastva 12,6 až 15,7 %, hlad průměr 11,1 až 11,3 a návrat rezervy na start (T 17 h 6,4 dne, T 21 h 27,9 dne) jsou ve všech třech případech stejné**: reference mění jen výši hladu v deficitu, ne dlouhodobý příjem (ten omezuje žaludek). Od `U` je hlad 75 už při prázdném žaludku a startovací rezervě, tedy zvíře uprostřed optima by trvale „hladovělo“ proti Janovu pojetí rozsahu. Doba do hladu 100 (`C / e + 24 · start`) se nemění; hlad nad 90 u vlka (z plného stavu, `L` = 2 dny): 175,2 h místo 160,8 h.

#### 22.10.3 Návrhy mezí rozsahu optima pro dnešní druhy (jen NÁVRH, nic z toho není rozhodnuto ani zdrojové, kromě uvedených)

| Druh | Start (dnes) | Dolní mez `L` | Horní mez `U` | Zdroj a spolehlivost |
|---|---|---|---|---|
| vlk | 5 | neznámá (pracovně 2) | asi 10 až 11 | tuk ≥ 15 % hmotnosti (Kreeger 1997 přes P&C, Willage-source `1.4 a `9 bod 3, střední): 30 kg · 0,15 · asi 39 kJ/g = asi 175 500 kJ = asi 10,8 dne `E` (**můj výpočet, neověřeno**); dolní mez bez zdroje |
| laň | 5 (PRACOVNÍ) | neznámá | neznámá | tuk v kg neznámý (`9); nepřímo index tuku kolem ledvin 4,0 až 4,7 (+17 %, podzim až listopad); sezónní |
| zajíc | 3 | neznámá | neznámá | tuk v prosinci 255,9 g = 6,40 % = asi 3,0 dne (Myrcha 1968, střední); přes léto se spotřebovává (sezónní) |
| člověk | 5 | neznámá | neznámá | zdroj jen přežití 40 až 70 dní (smrt, ne optimum); tuk 15 % hmotnosti ≈ 35 dní potřeby (můj odhad, neověřeno) |
| skřet | 5 | neznámá | neznámá | bez zdroje, jako člověk |

Dotaz Willage-source: přidán k DQ-3 (22.9, bod 4).

#### 22.10.4 R5-53: rezerva ve dnech vzorcem (NÁVRH Jana 10:06 až 10:11; **ODLOŽENO Janem 14. 12. 2026, 10:21 do zdravotního řezu**, včetně nesouladu velikostních tříd)

**Vzorec Jana:** `dny = max(1, (6 + bonus Odolnosti) · m)`, násobitel velikosti `m`: A0 0,5; A 1; B 1,5; C 2; D 2,5; E 3; F 3,5 (krok 0,5). **Repo (OVĚŘENO čtením):** `SizeClass` má jen A0, A, B, C, D, E (**F v kódu není**), třídu **dopočítává** `SizeClassRules` z `max(výška, délka)` (mez 0,25; 1,5; 2; 3; 20 m provizorium), ručně se neukládá. Odolnost (`AttributeId.Toughness`) je stupeň 1 až 32, bonus z `AttributeBonusTable` (10 až 12 dává 0; 8 až 9 dává −1; 6 až 7 dává −2).

| Druh | Třída podle Jana / podle repa (rozměry) | Odolnost: stupeň / bonus (repo) | Vzorec s bonusem z repa | Vzorec s bonusem 0 | Dnešní data (start) | Reálný odhad |
|---|---|---|---|---|---|---|
| zajíc | A0 / **A** (0,35 × 0,5 m) | 6 / −2 | **2,0** | **3,0** | 3 | 3,0 (tuk v prosinci, střední) |
| vlk | A / A (0,8 × 1,1) | 10 / 0 | 6,0 | 6,0 | 5 | asi 10,8 (z tuku, neověřeno) |
| laň | B / **A** (1,1 × 1,4) | 12 / 0 | 9,0 (s třídou repa A: 6,0) | 9,0 | 5 (PRACOVNÍ) | neznámá |
| člověk | B / B (1,75 × 0,5) | 11 / 0 | 9,0 | 9,0 | 5 | týdny; tuk asi 35 dní při 15 % tuku (můj odhad) |
| skřet | A / A (1,25 × 0,4) | 8 / −1 | 5,0 | 6,0 | 5 | neznámá |

**Zjištění:** (1) **třída podle Jana neodpovídá třídě z rozměrů v repu:** zajíc vychází jako A (délka 0,5 m > 0,25), laň jako A (1,4 m ≤ 1,5); A0 pro zajíce a B pro laň vyžaduje změnu rozměrů nebo uložit třídu jako datum (dnes se neukládá), jinak vzorec dá zajíci 2,0 až 3,0 (s bonusem −2 jen 2 dny, o třetinu míň než zdroj) a laň 6,0 místo 9,0. (2) **Bonus 0 dává zajíci přesně 3 dny**, ale zajíc má v repu Odolnost 6 (bonus −2), takže s Odolností z repa vyjde 2,0; shoda s reálnými daty tedy platí jen při bonusu 0. (3) **Nejvíc vzorec ujíždí u člověka** (9 dní proti asi 35 dnům z tuku, faktor asi 4; lidé mají nadprůměrný podíl tuku, lineární násobitel velikosti to nezachytí) a u vlka (6 proti asi 10,8, o 45 % méně). (4) **Šířka tříd:** třída A pokrývá zajíce (2 až 5 kg) i vlka (12 až 80 kg) i laň (63 až 240 kg), tedy hmotnost v rozsahu asi 40násobku, ale dává stejný násobitel; skutečná doba kolísá s hmotností jako asi `M^0,36` (Lindstedt a Boyce 1985, vytrvalost v půstu; **z literatury, ne z Willage-source, neověřeno tady**): při kotvě zajíc 3,0 dne (3,5 kg) vychází vlk 30 kg asi 6,5 dne, laň 120 kg asi 10,7, člověk 81 kg asi 9,3, skřet 70 kg asi 8,8. Lineární vzorec s Janovými třídami tomu **zhruba odpovídá** pro vlka (6), laň (9) a člověka (9), **nejvíc ujíždí na koncích:** skřet (5 až 6 proti 8,8; Odolnost 8) a hlavně velké třídy (D, E, F: asi 15 až 21 dní proti asi 50 a více dnům z `M^0,36` pro 10 tun) a nejmenší (A0 s bonusem pod 0 klesne na minimum 1 den). Rozdíl proti alometrii tedy dělá víc **šířka a hrubost tříd** než lineární tvar. (5) `F` není v kódu (veřejný výčet; rozšíření výčtu je změna veřejného API).

#### 22.10.5 Otázky R5-52 a R5-53 (znění v sekci 15; **R5-52 a až d A rozhodnuto Janem 10:21, R5-53 odloženo do zdravotního řezu**)

**R5-52** (rozsah optima, reference deficitu; doporučení **a A** dolní mez `L` (bez dat `L` = start, takže dnešní tabulky platí beze změny), **b A** startovací hodnota jako samostatné datum (dnešní `EnergyStoreDays`; střed rozsahu by vlku změnil rozhodnutých 5 dní), **c A** v řezu 5 rozsah jen jako data: `EnergyStoreMinDays` čte hladový vzorec, `EnergyStoreMaxDays` jen datum a PAR M03 bez čtení v kódu, žádné postihy a příznaky pásma, **d A** hlad nad horní mezí neklesá, rezerva roste bez omezení (řeší zdravotní řez s obezitou)). **R5-53** (vzorec rezervy; doporučení **A**: vzorec jen jako výchozí hodnota při vytváření druhu bez dat, reálné datum druhu má přednost; Odolnost jedince relativně k průměru druhu a min a max jako data druhu až ve zdravotním řezu; v řezu 5 všech pět druhů data má, tedy vzorec nic nemění a stačí ho zapsat jako návrh). Doporučení k `F` a třídám: třídu nejdřív sladit s rozměry (zajíc 0,25 m a méně nebo datum), pak teprve vzorec.

### 22.11 Kontrola revize 6 (4c060e6): co je OVĚŘENO a co TVRZENO

Kontrola nad `ed67ed5` a `4c060e6` (od `902329e`). Kód MiniMax jsem nečetl. Prototyp: /tmp/s6 (kopie prototypu 5B autora, rozšířená o přepínač stropu a referenci deficitu; mimo repo, nic se z něj nekomituje).

| Tvrzení autora | Stav | Poznámka |
|---|---|---|
| `kontrola_shody.py` exit 0 | **OVĚŘENO** | na `4c060e6` i po mých úpravách (41 řádků PAR.M06 proti kódu; self-test OK) |
| Tabulka 22.2 (`C`, `Bmax`, `f`, doplnění, kJ na bod) | **OVĚŘENO přepočtem** | všech 5 řádků sedí (laň `f` 1,074, 67,3 dne; zajíc 1,600, 5,0 dne) |
| 22.3 časy hladu (laň prázdný, zajíc) | **OVĚŘENO analyticky** | např. zajíc hlad 100 po 2,136 + 72 = 74,1 h; laň prázdný 22,6 h |
| 22.4 rychlosti a násobky `C / T` | **OVĚŘENO přepočtem** | člověk 2,0 je přesně na hranici varování »rychlost < 2 · C / T« (varování nevzniká) |
| Laň Eat 1 710 místo 1 902 tiků | **OVĚŘENO analyticky** | `C / (v − r)` = 25 380 / 8 943 = 2,838 h = 1 703 tiků (+7 krok) |
| 22.5 laň se stropem (46 startů, 0 krátkých, hlad 13,6, max 24, 61 %) | **OVĚŘENO nezávisle** | mé spuštění: shoda (T 25 h 48 startů, 1 krátký proti 0) |
| 22.5 zajíc a R5-49 (140, 142, 187, 196, 271/157 ...) | **OVĚŘENO s tolerancí ±2 krátké starty** | pow 0,25 s prahem 0,41: můj běh 196 startů a 2 krátké (autor 0), logistická 6 (autor 4); jde o okrajovou metriku 100 tiků |
| Odvozený práh `max(0,25; MinMealHours · (v − r) / C)`: vlk 0,14, laň 0,088, člověk 0,05, zajíc 0,41, 0,87 | **OVĚŘENO přepočtem** | vzorec nemá žádnou konstantu zajíce; čte jen `v`, `r`, `C` z dat druhu |
| R5-49 účinný i bez stropu | **OVĚŘENO** | bez stropu zajíc `Power` 0,25: práh 0,25 dává 229 startů (40 krátkých), odvozený 0,41 205 startů (1 krátký); 1 200 kJ/h: 383 (256) proti 155 (2) |
| 1 524 OK / 7 chyb | **OVĚŘENO** | i se zrušeným stropem (22.10.1) |
| Příznak `IsReserveDeclining` (porovnání s hodnotou před 24 h) nebliká | **OVĚŘENO** | hodinové vzorkování, 20 dní: laň T 17 a 21 h 0 % času, T 25 h 100 %; zajíc 0 %; tolerance 0 stačí |
| 22.9 DQ-3 odeslat Willage-source | TVRZENO, odeslání patří koordinátorovi | text doplněn o rozsah rezervy (bod 4) |
| Počty 120 typů, PAR M06 48 (49 s R5-49), přechody 53, graf vlka 36, mutace 15, aserce 1 610 až 1 650 | **TVRZENO (plánované hodnoty, ne měřitelné před kódem)** | aritmetika sedí (41 + 7 = 48, 50 + 3 = 53, 33 + 3 = 36, 14 + 1 = 15); revize rozsahu rezervy přidá jen řádky PAR.M03 (kontrola_shody je nekontroluje) |

**Nálezy**

| Č. | Závažnost | Stav | Nález a oprava |
|---|---|---|---|
| S-01 | **Vysoká** | OVĚŘENO měřením | **Rozhodnutí 09:57 (bez stropu) zneplatňuje věty a tabulky 22.5 a 22.6 o příjmu 1,00 výdeje a rezervě 100 %** (laň T 17 a 21 h, zajíc, poznámka »laň po půstu T 17 h 100 %«). Nová čísla v 22.10.1; v 22.5 a 22.6 doplněna poznámka NAHRAZENO. Dynamika v 5.7 a hlad v 5.7, bodě 28 a 0.8 opraveny. |
| S-02 | Střední | OVĚŘENO čtením | Věta »V řezu 5 je rezerva shora omezená `EnergyStoreDays` (strop `Bmax`), takže obezita bude vyžadovat povolit rezervu nad strop« (poznámka Jana 09:55) je po 09:57 **chybná**; opravena v sekci 8, M12 `CHECKLIST.md`, M06 `CHECKLIST.md` a `ROZHODNUTI.md`. |
| S-03 | Střední | OVĚŘENO čtením a výpočtem | **Rychlost žraní R5-50 je »volitelný« parametr a plán neříká, co se stane bez ní:** při návratu k bodům za hodinu z `ActivitiesConfiguration` se vrací problém sdíleného tempa (20 bodů/h dá zajíci 114 kJ/h, což je méně než jeho průtok 213 kJ/h, takže žaludek nejde naplnit; laň a vlk to unesou). Návrh: pro druh s `vyziva` je rychlost povinná, nebo se validace »rychlost > `C / T`« počítá i z efektivní rychlosti (body · `C` / 50). Zapsáno do 7.1 jako upřesnění NÁVRHU (R5-50 zůstává otevřená). |
| S-04 | Střední | OVĚŘENO měřením | **Odvozený práh obnovy je degenerovaný při vysoké rychlosti:** u zajíce při 2 400 kJ/h vyjde `φ` 1,0 (zvíře začíná jídlo jen s prázdným žaludkem): hlad průměr 28 (max 50), 102 až 144 startů, 1 až 3 krátké. R5-49 už varuje při prahu > 0,9, to stačí; doporučuji doplnit, že práh se týká jen Eat a Feed (plán to nespecifikuje; u vlka je 0,14, tedy ve všech případech 0,25) a že validace dat má i horní mez rychlosti (varování v datech). |
| S-05 | Nízká | OVĚŘENO čtením | M06 `CHECKLIST.md`: vložená věta »Směr pro řez se zdravím« rozbila původní větu (»v řezu 6 ...« malým písmenem uprostřed). Opraveno, text zachován. |
| S-06 | Nízká | OVĚŘENO čtením | 22.7 uvádí »model s křivkami a Eat faktor 1«, ale rozhodnuto je Eat faktor 0 (R5-37 A, bod 28). Z textu nelze poznat, který běh to byl; věta v 22.7 upravena, autor potvrdí faktor. |
| S-07 | Střední | OVĚŘENO čtením | **Bez stropu roste rezerva neomezeně a hlad ji nebrzdí** (22.10.1: vlk 240 až 780 % za 20 dní, zajíc 188 % za 10 dní). Je to důsledek rozhodnutí Jana, ne chyba; do R5-52 d jako otevřená otázka (satiace rezervou nad horní mezí) s doporučením nechat zdravotnímu řezu. |
| S-08 | Střední | OVĚŘENO čtením repa | **Třídy velikosti podle Jana (zajíc A0, laň B) se liší od třídy z rozměrů v repu (A, A) a F v kódu není** (22.10.4, R5-53). Odloženo Janem 10:21 do zdravotního řezu. |

**Připravenost ke schválení Janem:** plán je konzistentní s rozhodnutími 09:46 až 09:59 (data D2, rychlost žraní jako datum druhu, R5-48 B, bez stropu rezervy). **[HISTORIE před 10:21:] před schválením zbývaly k rozhodnutí R5-49 (A), R5-50 (A, s upřesněním S-03), R5-51 (A) a nově R5-52 a R5-53. Jan je 10:21 rozhodl nebo odložil a plán schválil (22.12).** DEV: nic nového mimo 12e (test bez stropu) a změnu 5.7 (zrušená horní hranice `B`).

### 22.12 Schválení plánu a rozhodnutí Jana 14. 12. 2026, 10:21

**SCHVÁLENO Janem 2026-12-14 10:21.** Pořadí prací: **5K, 5A, průběžný audit, 5B, 5C, závěrečný audit; merge jen s Janovým souhlasem.** Jan 10:21 výslovně povolil nejdřív mergnout schválený plán do `main`.

| Otázka | Rozhodnutí Jana (10:21) | Důsledek v plánu |
|---|---|---|
| R5-49 | **A**: odvozený práh obnovy `max(StomachResumeFraction, MinMealHours · (v − r) / C)`, `MinMealHours` 0,25 h | PAR M06 49 řádků; 3.1 bod 43; 7.1; 9.2 bod 13 |
| R5-50 | **A včetně S-03**: rychlost žraní povinné datum druhu v kJ/h, validace rychlost > `C / T` | 3.1 bod 44; 5.7; 7.1; 9.2 bod 1 a 11; kritérium 12c |
| R5-51 | **A**: potřeby zajíce se v řezu 5 nekalibrují, test zajíce jen na modulu výživy | 3.1 bod 45; DQ-3 |
| R5-52 a | **A**: deficit se počítá od dolní meze optima (bez dat = start) | 3.1 bod 46; 5.7 (deficit `max(0, 1 − B / Bref)`, `Bref = E · EnergyStoreMinDays`) |
| R5-52 b | **A**: startovací hodnota je samostatné datum (dnešní `EnergyStoreDays`) | 3.1 bod 46 |
| R5-52 c | **A**: rozsah optima v řezu 5 jen data (`EnergyStoreMinDays`, `EnergyStoreMaxDays`), bez postihů | 3.1 bod 46; 22.8 (PAR M03 +2) |
| R5-52 d | **A**: nad horní mezí hlad neklesá, rezerva roste bez brzdy v řezu 5 | 3.1 bod 46; 22.10.1 |
| R5-53 | **odloženo do zdravotního řezu**, včetně nesouladu velikostních tříd | 3.1 bod 47; sekce 8 |

**Upřesnění návrhu v souladu s rozhodnutím (ne samostatná rozhodnutí Jana):**
- **S-04:** horní mez rychlosti žraní je jen varování v datech (nikdy výjimka; varování, když odvozený práh obnovy je větší než 0,9; PRACOVNÍ). Odvozený práh obnovy (R5-49 A) se použije jen u Eat a Feed (5.7, 7.1).
- **S-06:** faktor Eat je 0 (R5-37 A, 3.1 bod 31); věta 22.7 s „Eat faktor 1“ je jen popis prototypu autora.

**Kontrola otevřených otázek (OVĚŘENO čtením sekce 15, 3.1 a 3.2):** R5-01 až R5-14 jsou rozhodnuté (R5-04, R5-08, R5-09, R5-10 a R5-15 výslovně, ostatní „podle doporučení“, 0.1); R5-16 až R5-48 rozhodnuté nebo nahrazené; R5-49 až R5-52 rozhodnuté 10:21; R5-53 odloženo do zdravotního řezu. **Žádná otázka R5-xx nezůstává otevřená.** Zůstávají jen odklady do pozdějších řezů (postihy a smrt hladověním, podvýživa a obezita, R5-53 a velikostní třídy) a dotaz DQ-3 na Willage-source, který není rozhodnutí.

## 23. Opravná revize před 5A (14. 12. 2026, souhrn)

Revize vznikla na pokyn Jana po zhodnocení schváleného plánu. Rozhodnutí
R5-01 až R5-53 se nemění, jen se konzistentně promítají. Každá oprava byla
ověřena proti kódu na větvi `m06-rez-5`.

**Blokující před 5A:**

1. `ContinuationCostFactor` se aplikuje v `ScoreOptions`, respektive
   `ComputeScore`, až po `MarkExistingOrigins`, ne do cenových polí při
   sestavení (5.6, 9.1). Trace nese původní složky ceny a výsledné skóre
   s faktorem, hash logu se mění přes skóre.
2. Graf vlka s WF.Feed přes generátor je přesunutý z 5C do 5A (9.1 bod 7,
   9.3 bod 2), aby každá fáze byla zelená vůči `kontrola_shody.py`
   (rovnost katalogu a sjednocení grafů). Nová mutace self-testu zůstává
   v 5C.
3. Jednotky příjmu jsou sjednocené s R5-50 ve třech režimech: 5A body za
   hodinu, 5B s `vyziva` povinná rychlost žraní v kJ za hodinu, druh bez
   `vyziva` body za hodinu (4.1, 4.2, 5.7, 6.1). Rozpor s
   `FeedEffectPointsPerGameHour` a větou „krok Eat beze změny“ je pryč.
4. R5-52 je promítnuté do 5.5, 5.7, 7.1 a 9.2: `EnergyStoreMinDays` a
   `EnergyStoreMaxDays`, hlad s `Bref = E · EnergyStoreMinDays`,
   `EnergyStoreMaxKJ` se nezavádí, `EnergyStoreFraction = B / Bref`,
   nových řádků PAR M03 je 5 (22.8).

**Blokující před 5B, zapsané už v této revizi:**

5. Vazba `potreby` a `vyziva` bez cyklu konstruktorů: připojení
   v konstruktoru `VyzivaModule`, validace téže instance ve fasádě, seed
   při připojení, synchronizace hladu v `AdvanceTo(tick)`, čtení hladu
   k `LastUpdateTick`, `vyziva` v `OptionalDependencies` rozhodování
   i činností a skrytá hrana `potreby → vyziva` jako pojmenovaná výjimka
   mimo deklarovaný graf (5.1, 5.4, 5.7, 9.2).
6. Všechny nové členy patří do `IVyziva`, signatury čtení nesou tik,
   `StomachPoints(tick)` a `StomachFreePoints(tick)` jsou sjednocené
   v 5.5 a 9.2, na třídě `VyzivaModule` žádný nový veřejný člen navíc.

**Důležité:** prováděný Eat `IVyziva` nevyžaduje a legacy cesta zůstává
(technické rozhodnutí podle R5-39, 9.2 bod 7); stub světa má mechanismus
„teď“ přes `CurrentTick`, hmotu a energii mrtvoly bere z dat kořisti a id
mrtvoly je deterministické (5.1, 5.8, 6.1, 9.1); validace bodů za hodinu
se po 5B při přítomné `vyziva` uvolní (7.1); fakticky povinná pole
`SpeciesNutrition` vynutí konstruktor `VyzivaModule` včetně
`StomachEmptyingHours` (7.1); uzavřený seznam šesti klíčů stavu žaludku
včetně obnovy a `Descriptor`, `stomach_kg` zůstává jako živý klíč podle
R5-36 A (5.4); rozsah validace R5-12 je jednoznačný pro rozhodování
i provádění včetně shody instancí už v 5A (5.1, 10.1); DEV čísla jsou
přiřazená od DEV.140, uzavření DEV.128 není nový záznam a souhrnný řádek
X12 se aktualizuje (sekce 11); sekce 8 doplňuje vynechané části M14
a ACT.Feed (`RemoveCarcass` a expirace, `GetCarcassState`, klíče mrtvoly,
INT.46, dosažitelnost, voda v mase, Drink a žaludek) a odklad obecného
řešení kapacity kandidátů.

**Drobné:** 4.1 už netvrdí bezpodmínečně, že přepočet po úlovku zvolí
Feed; `default(ActivityDefinition)` a `default(ResponseCurve)` se
normalizují na faktor 1 a lineární identitu (5.6, 9.0); detekce
`CarcassDepleted` při přesné rovnosti hmoty, chování `ConsumeCarcass`
pro záporné a NaN `requestedKg` a nelogování `TryReportKill` false jsou
definované (5.1, 6.1, 6.2); nadpis sekce 15 a označení ROZHODNUTO
u R5-01 až R5-14, nahrazené kapacity R5-21, uspořádané body O5 v sekci
13, opravené zastaralé řádky 10.3 včetně existujícího `WolfNutrition`
a počty v 10.4.

**K potvrzení Janem:** nic z oprav nemění rozhodnutí R5-01 až R5-53.
Technická rozhodnutí revize (legacy Eat bez `IVyziva`, uvolnění validace
bodů za hodinu při přítomné `vyziva`, sémantika trace u faktoru
pokračování, deterministické id mrtvoly ve stubu) jsou zapsaná v plánu
s odůvodněním a Jan je může při auditu 5A přehodnotit, aniž by se měnil
rozsah řezu.


## 24. Nezávislý audit kódu 5K a 5A (14. 12. 2026, Willage-manager)

Audit nad `b48a9cb` (5K `cdbfe9d`, 5A `b48a9cb`), opravy na téže větvi v commitu ce02a1e.

**Ověřeno (OVĚŘENO během auditu):**

- Testy na `b48a9cb`: Organism 2 003 / 0, Gen 754 / 0, `kontrola_shody.py` OK (53 přechodů, graf vlka 36, PAR M06 47), self-test 14 / 14.
- 5K samostatně (`cdbfe9d`): 1 988 / 0 a commit nemění žádný existující test (jen `Program.cs` a nový `ResponseCurveTests.cs`). Všech 1 531 testů z `main` včetně hashů logu tedy prochází beze změny, lineární křivka zachovává dřívější chování.
- Skok 1 531 → 2 003: 5K přidává 457 asercí, z toho 412 pochází z jednoho cyklu monotonie (4 křivky × 103 asercí); 5A přidává čistě 15. Jde o počet asercí, ne o počet testů.
- PAR M06 47 = 41 + 4 (křivky) + 2 (`feed_effect_points_per_game_hour`, `continuation_cost_factor`). Na 49 se dostane až v 5B (`stomach_resume_fraction`, `min_meal_hours`), v souladu s 10.4 a 22.8.
- Rozhodnutí R5-01 až R5-53 se obsahově nezměnila (diff `08eaadf..65912b5`: u R5-01 až R5-14 jen štítek ROZHODNUTO, u R5-21 štítek NAHRAZENO).
- Produkční kód nemá konstanty vlka; faktor pokračování se aplikuje v `ComputeScore` po `MarkExistingOrigins`, trace nese původní složky ceny; Eat i Feed mají v katalogu faktor 0 (R5-37 A).

**Nálezy a opravy:**

| Id | Závažnost | Nález | Stav |
|---|---|---|---|
| A-01 | Vysoká | 5A nemělo žádný test chování `StepFeed`: pořadí TR.Feed.01 až 03, konec `Sated` a `CarcassDepleted`, vazba snědené hmoty a hladu, dva krmící, mrtvola s energií 0 (6.3 „Test.“), 16 kořistí (9.1 bod 3), faktor pokračování ve skóre (9.1 bod 2) | Opraveno: `ActivitiesTests.Slice5AAudit.cs` (vlk i býložravec) |
| A-02 | Střední | R5-12 (b) chyběla: prováděný Hunt bez prováděného Feed prošel, když Hunt nebyl v konfiguraci rozhodování | Opraveno ve `ValidateCompleteness` a testem (před opravou test padal) |
| A-03 | Nízká | `default(ActivityDefinition).ContinuationCostFactor` vracel 0, plán 5.6 a 9.0 bod 1 chtějí 1 a test | Opraveno a testem (před opravou test padal) |
| A-04 | Nízká | `NutritionConversion` byl nový veřejný typ mimo plán (5A plánuje jen `IWorldCarcassAccess`) | Změněno na `internal`, `ZASADY_API.md` 121 → 120 typů (ověřeno výčtem z kódu) |
| A-05 | Nízká, info | `EnergyStoreDays`, `EnergyStoreMinDays`, `EnergyStoreMaxDays` a 5 řádků PAR M03 jsou předsunuté z 5B; dva řádky odkazují na členy, které přijdou až v 5B (přiznáno jako DEV.163) | Ponecháno, jen data, kód je nečte |
| A-06 | Otázka | Druhý krmící, kterému mrtvolu dojí jiný tvor mezi jeho kroky, končí `TargetLost` (Failed) bez TR.Feed.03; 6.1 tento případ přesně neurčuje | **ROZHODNUTO Q1 A (11:15), opraveno v 5B** |
| A-07 | Otázka | Při `HungerPointsPerKg` ≤ 0 (mrtvola s energií 0) krok ubírá pevně 1 kg za krok bez ohledu na délku kroku (skrytá konstanta) | **ROZHODNUTO Q2 A (11:15), opraveno v 5B** |
| A-08 | Otázka | Technické rozhodnutí „legacy Eat bez `IVyziva`“ může od 5B kolidovat s R5-50 A a S-03 | **ROZHODNUTO Q3 A (11:15), opraveno v 5B** |

**Otázky pro Jana (s doporučením):**

- **Q1 (A-06): ROZHODNUTO Janem 14. 12. 2026, 11:15, varianta A.** Krmící končí `CarcassDepleted` s TR.Feed.03, když mrtvola s týmž id existuje s hmotou 0; `TargetLost` jen při zmizení nebo expiraci. Implementováno ve `StepFeed` a testem (vlk a býložravec).
- **Q2 (A-07): ROZHODNUTO Janem 14. 12. 2026, 11:15, varianta A.** Mrtvola s energií 0 není zdroj Feed (`EnergyKJPer100g > 0` ve stubu i při sestavování kandidátů); odstraněn hack 1 kg za krok. Test.
- **Q3 (A-08): ROZHODNUTO Janem 14. 12. 2026, 11:15, varianta A.** Legacy Eat v bodech za hodinu jen bez modulu `vyziva`; druh s `vyziva` musí mít `IVyziva` a povinnou `IntakeRateKJPerHour` (> C/T). Vynucuje `ValidateCompleteness` a shoda instancí v `OrganismFacade.Compose`.

**Verdikt:** po opravách lze pokračovat 5B. Q1 a Q2 se týkají jen hraničních případů 5A a 5B na ně nečeká; Q3 je potřeba rozhodnout před bodem 7 v 9.2 (validace složení v 5B).


## 25. Nezávislý audit kódu 5B (14. 12. 2026, Willage-manager)

Audit nad `4dc8db8`, opravy na téže větvi v commitu d947e8c. Rozhodnutí Q1 A, Q2 A a Q3 A (Jan 11:15) jsou výchozí stav.

**Ověřeno:**

- Na `4dc8db8`: Organism 2 029 / 0, kontrola_shody OK (PAR M06 49, 53 přechodů, vlk 36), self-test 14 / 14, 120 veřejných typů (5B nepřidává žádný, `IHungerSource` a `DigestionMath` jsou vnitřní).
- Násobicí hlad, deficit od dolní meze bez stropu rezervy, `Bref = E · EnergyStoreMinDays` a start `E · EnergyStoreDays` zvlášť, trávení rychlostí `C / T`, vypnuté kritické pásmo u druhů s `vyziva`, validace rychlosti > `C / T`, Q1 A a Q2 A: kód odpovídá 5.7 a 9.2 (teď i testy, sekce níže).
- Data druhů: laň `b` 0,94 a `T` 21 h, odvozený práh zajíc 0,413, vlk, laň a člověk 0,25. V produkčním kódu nejsou konstanty vlka.
- Srovnání s prototypem: vlk Feed z hladu 100 skončí `Sated` v tiku 1 075 se snědenými 9,42 kg; laň Eat z hladu 100 skončí v tiku 1 703. Plán uvádí 1 082 a 1 710 včetně 7 tiků přesunu, mrtvola i pastva jsou v testu 1 m od zvířete. Analyticky `C / (v − r)` = 1 075 a 1 703 tiků.
- Ustálený krok Feed s trávením alokuje 0 B. Jednorázová alokace při přechodu workflow je stejná jako u Eat před řezem 5.

**Nálezy a opravy:**

| Id | Závažnost | Nález | Stav |
|---|---|---|---|
| B-01 | Vysoká | Brzda žaludku posuzovala čerstvého kandidáta shodného s běžícím Eat nebo Feed podle prahu obnovy, protože na `Current` se přeznačí až v `MarkExistingOrigins` (past N-04 v 6.3). Rozjedené jídlo se proto přerušilo při volném místě pod 12,5 bodu. Byla to skutečná příčina „zjemnění“ SCN.07 (Eat bez TR.Eat.04) | Opraveno v `IsStomachBlocked` (běžící záměr podle shody s aktuálním záměrem). Test, který bez opravy padá |
| B-02 | Vysoká | 5B změnilo rig Eat (`Build`) tak, že každý Eat dostal `vyziva`, a oslabilo SCN.07, testy 3B, audit 3B a testy auditu 5A (meze „0 až 160“, „Sated nebo StomachFull“). Plán 9.2 bod 7 říká, že SCN.07 a rigy Eat bez `vyziva` se v 5B nemění | Rig vrácen, SCN.07, Slice3B a Audit3B obnoveny přesně ve znění z `f87fbad` a procházejí. Testy auditu 5A znovu přísné (energie žaludku přesně, účet energie na 1e-6 kJ, `Sated` a ne `StomachFull`). Odstraněna testovací data `DeerFastEat` a `DeerSlowEat` |
| B-03 | Střední | Pořadí konců: Feed i Eat kontrolovaly plný žaludek před hladem 0, plán 6.1 a 5.7 chtějí hlad 0 (Feed `Sated`, Eat důvod None) před `CarcassDepleted` a `StomachFull`. Zaokrouhlení navíc nechávalo po naplnění nepatrný hlad | Pořadí opraveno. Plnění oříznuté volným místem končí přesně na kapacitě (`SnapFull`) |
| B-04 | Střední | Q3 A nebyla úplná: druh s `vyziva` prošel s prováděným Eat bez `IVyziva`, když měl legacy rychlost > 0 | Doplněno ve `ValidateCompleteness` (`PotrebyModule.HasHungerSource`) a testem |
| B-05 | Střední | Odvozený práh R5-49 platil i pro Hunt a nebyl oříznutý na 1. S-04 ho omezuje na Eat a Feed | Opraveno. Test zajíc 0,41, Hunt 0,25, ořez 1 |
| B-06 | Nízká | Nové veřejné členy mimo plán: `VyzivaModule.AdvanceDigestionTo` (ZASADY 1.3) a sedm pomocných členů `SpeciesNutrition` | Změněno na vnitřní |
| B-07 | Nízká | 5B nemělo testy modelu, které 9.2 a 10.x požadují (vzorec, rezerva bez stropu, kritické pásmo, práh, Q3, srovnání s prototypem, alokace). Autor přidal čistě 4 aserce | Doplněno: `ActivitiesTests.Slice5BAudit.cs` |
| B-08 | Info | `IWorldQuery.TryGetResource` je nový člen veřejného rozhraní světa (kvůli Q1 A). Každá implementace světa ho musí doplnit | Zapsáno v `ZASADY_API.md`, viz Q4 |
| B-09 | Info | Eat přes šev `SatisfyNeed` plní žaludek jen v kJ, `stomach_kg` neroste (pastva nemá energii potravy). `PAR.M06.stomach_resume_fraction` a `min_meal_hours` jsou v `DecisionConfiguration`, plán psal `DecisionParameters` | Ponecháno |

**Otázka pro Jana:**

- **Q4 (B-08):** Má `TryGetResource` zůstat v `IWorldQuery`, nebo patří do `IWorldCarcassAccess`? Doporučení: přesunout do `IWorldCarcassAccess` (`GetCarcassState` podle M14). Dotaz světa by tak zůstal beze změny a nová povinnost by se týkala jen světů s mrtvolami. Lze provést v 5C, chování se nemění. **ROZHODNUTO (koordinátor k Q4, fáze 5C):** přesun na `IWorldCarcassAccess.TryGetCarcass`, z `IWorldQuery` pryč; DEV.165.

**Verdikt 5B:** po opravách lze pustit 5C.

### 25.1 Stav po auditu 5C (implementace)

| Id | Bod | Stav |
|---|---|---|
| 5C-Q4 | `TryGetCarcass` na `IWorldCarcassAccess` | hotovo |
| 5C-B09 | pastva bez `stomach_kg` | hotovo, DEV.166 |
| 5C-SCN | SCN.10, SCN.11, SCN.12, výkon Feed | hotovo v `ActivitiesTests.Slice5C.cs` |
| 5C-shoda | mutace self-test TR.Feed.02 | 15 mutací |


## 26. Závěrečný audit 5C a závěr řezu 5 (14. 12. 2026, Willage-manager)

Audit nad `5f1991c` (5C: `72ba2fc`, `e688ec0`, `5f1991c` nad `348e3a4`). Opravy v commitech bc489de (testy) a 562bdf8 (dokumentace).

**Ověřeno (vlastním během):**

- Na `5f1991c`: Organism 2 088 / 0, Gen 754 / 0, kontrola_shody OK (PAR M06 49, tabulka 53, graf jelena 17, vlka 36), self-test 15 / 15. DEV.165 a DEV.166 zapsané, SCN.10 až 12 existují.
- Feed 1 000 entit: 0,63 až 0,73 ms/tik (agent uváděl 0,51 až 0,59, liší se zatížením stroje), limit 2,5 ms, 0 B v ustáleném kroku.
- Q4: `TryGetCarcass` je jen na `IWorldCarcassAccess`, z `IWorldQuery` zmizel. Chování se nemění: Feed i Hunt už při sestavení vyžadují `IWorldCarcassAccess`, takže kontrola `is IWorldCarcassAccess` v `TryCompleteFeedDepleted` vždy projde. Žádný nový veřejný typ (120), ZASADY_API 1.4 a poznámka 5C sedí.
- Změna HuntScene ve Slice4B (vlk má `IVyziva` i v rozhodování, `feedEffectPointsPerGameHour: 0`) je legitimní a nic nemaskuje. S vrácenou verzí Slice4B z `348e3a4` projde celá sada (2 088 / 0) a aserce SCN.08 a SCN.09 se nezměnily. Rig teď odpovídá zapojení přes fasádu (stejná instance `IVyziva`, legacy rychlost se u druhu s `vyziva` nepoužije). `BuildWolf` jen dostal volitelné parametry (sdílený svět, poloha, konfigurace).
- SCN.11 s mrtvolou 9,5 kg chybu pořadí neskrývá. Kontrolní běh: s 9,5 kg vlk B skončí `CarcassDepleted` při hladu nad 1 (mrtvola dojde dřív, než se nasytí). S 60 kg stejný vlk skončí `Sated` při hladu 0 a zbytek mrtvoly zůstane. Účet energie (snědená hmota · 5 020 = Δ žaludku + Δ zásobníku + e · h) sedí na 1e-6 kJ.
- Obecnost: v produkčním kódu nejsou konstanty vlka ani laně. Testy pokrývají vlka (Feed) i laň (Eat, b 0,94, T 21 h). R5-49 až R5-52, Q1 až Q3 a vypnuté kritické pásmo kryjí testy auditu 5B. Hladovění nemá postih ani smrt, hlad je v rozmezí 0 až 100. MiniMax kód se nečetl.

**Nálezy a opravy:**

| Id | Závažnost | Nález | Stav |
|---|---|---|---|
| C-01 | Střední | Test SCN.12 „laň s faktorem 0 nebliká“ neměl ve světě pastvu: Eat nikdy nezačal a test procházel naprázdno | Doplněna pastva a přísná aserce (Eat běží bez nového startu až do hladu ≤ 5). Nový test s faktorem 1: 44 startů Eat (bliká), s faktorem 0 jeden start |
| C-02 | Střední | Chyběla druhá varianta SCN.11 (mrtvola vyprší dřív, než vlk B dorazí, `TargetLost`) | Doplněno: Feed skončí `Failed` s `TargetLost`, nic nesnědl |
| C-03 | Střední | SCN.12 kontroloval jen pásmo hladu 20 až 28. Chyběla rezerva 34 %, návrat k mrtvole po trávení a blikání s faktorem 1 | Doplněno přesně podle 21.2: vyhladovělý vlk s plným žaludkem má hlad 23,9 za 6 h, 50 za 13,2 h, 83,0 a rezervu 34,0 % za 24 h a 93,0 za 48 h (proti analytickému modelu na 1e-9). Vlk s plným žaludkem má Feed `StomachFull` a vrátí se k mrtvole přesně v tiku 3 600, kdy volné místo dosáhne prahu (25 % kapacity) |
| C-04 | Střední | Chyběla dokumentace 5C podle 9.3 body 4 a 5 a kritéria 11: DEV.140 až DEV.162 nebyly v X12, DEV.163 až DEV.166 ležely v X13 a chyběly záznam v `ROZHODNUTI.md`, úprava `ZADANI_KOD_M03.md`, `Moduly_navrh.md` ř. 88, pravidla M03 a poznámky M06 S6, M14 S10, M12 S10, README | Doplněno: DEV.140 až DEV.166 souvisle v X12 a souhrnné řádky, R-2026-12-14-01 (stav R-2026-12-05-10 a R-2026-12-06-08 upraven), poznámka v ZADANI_KOD_M03, `DigestionState` zavedeno, `RULE.M03.HungerSignal` a `RULE.M03.StomachEnergyStore`, poznámky M06, M14, M12, M03 CHECKLIST, README |
| C-05 | Nízká | SCN.11 kontroloval součet A + B s tolerancí 0,25 kg, což je u sdílené mrtvoly tautologie | Doplněn přesný test převzetí s účtem energie a protipříkladem 60 kg |
| C-06 | Nízká | Větev Eat s energií potravy > 0 (`IVyziva.Eat`, roste `stomach_kg`) nebyla testovaná, stub neuměl energii u Food | Stub má volitelnou energii u Food. Test ukazuje, že konec je stejný (tik 1 703, důvod None) a `stomach_kg` odpovídá kJ / 2 500 |
| C-07 | Info | DEV.166 platí jen pro pastvu bez energie ve světě. S energií pastva `stomach_kg` plní už dnes, takže levné doplnění pastvy je hotové a chybí jen data světa. Krok Eat se na zdroj ptá dvakrát (`SourceValid` a nové hledání), bez alokace | Ponecháno |
| C-08 | Info | Text 10.2 „předplněný žaludek ukončí krmení `StomachFull` před hladem 0“ pochází z aditivního tvaru. V násobicím tvaru nastanou plný žaludek a hlad 0 současně | Bez opravy kódu |

**Akceptační kritéria 10.5:** 1 až 12c splněna. Otevřený zůstává jen návrh X8 Hunt → Feed (DEV.143), který se podle plánu předkládá Janovi zvlášť a merge neblokuje.

**Verdikt:** větev `m06-rez-5` je po opravách připravená k `merge --no-ff` do `main`. Merge čeká na Janův souhlas.
