# Skupina: Budovy

Stav: **návrh**, pořád obecný. V konceptu rovné plochy stavby ještě nejsou. Půdorys v metrech je rozhodnutí z objektové vrstvy (`docs/sjednoceni`, 1.12). Katalog pecí a dílen ze studie těžby (`tezba-studie/navrhy/zarizeni.md`) sem patří později, ne jako první sada.

**Kvalita** stavby dědí [společný blok](../Spolecne/Kvalita_PARAMETRY.md): výchozí výsledek je z poměru **dovednosti stavitele**, **nářadí** a **kvality materiálů**; volitelná minihra může výsledek zvednout nad default, nástroj zastropuje. Výstavba podléhá stejnému pravidlu jako jiná výroba: recept vyžaduje typ nářadí a minimální kvalitu ([Nářadí](../Naradi/_PARAMETRY.md)).

## Parametry definice (návrh)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Id` | string | — | snake_case | Stabilní identifikátor (`dum`, `sklad`, `dilna`, …). |
| `Nazev` | string | — | — | Zobrazovaný název. |
| `Ucel` | enum / značky | — | `bydleni`, `dilna`, `sklad`, `chlev`, `pec`, … | K čemu stavba slouží; může jich být víc. |
| `KapacitaOsob` | int | osoby | ? | Kolik osob tu může bydlet / pracovat naráz. |
| `PudorysM` | float × float | m | ? (dříve zmíněný domek 3,5 m) | Půdorys. |
| `VyskaM` | float | m | ? | Výška. |
| `PlochaM2` | float | m² | z půdorysu | Užitná / zastavěná plocha (návrh). |
| `DobaVystavby` | číslo | dny / práce | ? | Jak dlouho stavba trvá (kalendář, nebo práce postavy / NPC). Jednotka není rozhodnutá. |
| `Kvalita` | viz kvalita | — | vzorec | Kvalita dokončené stavby (a typicky i částí). |
| `Zatepleni` | stupeň / číslo? | — | návrh | Jak stavba drží teplo; souvisí s materiálem stěn a střechy. Mechanika později. |
| `Vytapeni` | vazba / typ | — | otevřený oheň, pec, žádné, … | Čím se topí; palivo typicky `drevo` (později uhlí). |
| `SkladKapacita` | ? | kg / ks / m³ | ? | Kolik lze uskladnit, pokud `Ucel` zahrnuje sklad. Počítá se s [šaržemi materiálů](../Spolecne/Materialy_PARAMETRY.md) (zatím množství + kvalita). Model jako u inventáře je otázka. |
| `Odolnost` / opotřebení | ? | — | — | Životnost; bez údržby kvalita a odolnost klesají. |
| `Udrzba` | ? | — | periodická práce | Co je potřeba k udržení kvality. |
| `VybaveniSeznam` | seznam vazeb | — | [Vybaveni](../Vybaveni/_PARAMETRY.md) | Vestavěné nebo umístěné vybavení (truhla, lůžko, stůl, …). |
| `Obyvatele` | seznam vazeb | — | [Postava](../Postava/_PARAMETRY.md), [NPC](../NPC/_PARAMETRY.md) | Kdo tu bydlí nebo má práci. |
| `DovednostiVystavby` | seznam id | — | typicky `stavitelstvi` | Požadované dovednosti ke stavbě (úroveň může odemykat lepší typy). |
| `NaradiVystavby` | seznam | — | typ + `KvalitaMin` | Povinné nářadí stavby (kladivo, pila, …). |
| Recept stavby | seznam (část, materiál, množství) | — | — | Vstupy; viz části níže. |
| Recepty výroby | seznam | — | — | Co budova jako dílna vyrábí. |
| `PraceNPC` | vazba | — | — | Typ práce NPC. |
| KatalogZarizeniId | string? | — | např. `dymacka`, `milir` | Volitelný odkaz do studie těžby. |

## Části stavby (návrh)

Stavba se skládá z částí. Každá má svůj materiál (vazba na [Suroviny](../Suroviny/_PARAMETRY.md) nebo [produkty rostlin](../Rostliny/Produkty/_PARAMETRY.md)) a může nést vlastní kvalitu. Seznam není uzavřený.

| Část | `Id` (návrh) | Typický materiál (příklad, ne rozhodnutí) |
|---|---|---|
| Základy | `zaklady` | `kamen`, `hlina` |
| Zdi | `zdi` | `drevo`, `hlina`, `kamen` |
| Podlaha | `podlaha` | `drevo`, `hlina`, `kamen` |
| Střecha | `strecha` | `drevo`, sláma (produkt rostlin — id později), `kamen` |
| Dveře | `dvere` | `drevo` |
| Okna | `okna` | `drevo` (sklo až později, pokud vůbec) |

U každé části (návrh): `Material`, množství, `Kvalita` (z materiálu a práce), případně podíl na `Zatepleni` a `Odolnost`.

Způsob stavby **není rozhodnutý** (Jan t1168). Obě varianty zůstávají ve hře jako možnosti, viz otevřené otázky.

## Vazby

- ← [Suroviny](../Suroviny/_PARAMETRY.md), [Rostliny/Produkty](../Rostliny/Produkty/_PARAMETRY.md): materiál částí a palivo (`kamen`, `drevo`, `hlina`, `pisek`, `voda`, …).
- ← [Dovednosti](../Postava/Dovednosti_PARAMETRY.md), [Nářadí](../Naradi/_PARAMETRY.md): stavba i provoz dílny (typ + min. kvalita, strop).
- ← [Kvalita](../Spolecne/Kvalita_PARAMETRY.md): stavba i části.
- ↔ [Vybaveni](../Vybaveni/_PARAMETRY.md): seznam vybavení v budově; výroba vybavení.
- ↔ [Postava](../Postava/_PARAMETRY.md) / [NPC](../NPC/_PARAMETRY.md): obyvatelé, stavba, práce. NPC může [odejít](../NPC/_PARAMETRY.md#příchod-a-odchod-t1175) a z `Obyvatele` zmizet (dům může zůstat prázdný).
- → [Výrobky](../Vyrobky/_PARAMETRY.md): dílna jako místo receptu.
- → [Zivocichove](../Zivocichove/_PARAMETRY.md) / [Chov](../Spolecne/Chov_PARAMETRY.md): chlév / kurník jako ustájení.
- → [Prostredi](../Prostredi/_PARAMETRY.md): kotva na terénu.

## Příklad (návrh, ne rozhodnutí)

Malý dům: účel `bydleni` + trochu `sklad`, kapacita pár osob, zdi a podlaha z `drevo` / `hlina`, střecha z `drevo` a slámy, dveře z `drevo`. Stavba chce `stavitelstvi` a kladivo (typ + min. kvalita). Kvalita domu bere dovednost, nářadí i kvalitu dřeva. Uvnitř lůžko a truhla ([Vybaveni](../Vybaveni/_PARAMETRY.md)); obyvatelé postava nebo NPC. Zateplení skromné, vytápění otevřeným ohněm / pecí na `drevo`. Bez údržby střecha a zdi chátrají.

## Otevřené otázky

1. První sada budov: jen sklad a přístřešek, nebo hned dílna, dům a pec?
2. **Způsob stavby — nerozhodnuto (t1168).** Dvě varianty (můžou i vedle sebe, není to teď volba jedné):
   - **Volné stavění** (po částech): hráč skládá základy, zdi, střechu, podlahu, dveře a okna postupně; každá část má svůj materiál a kvalitu.
   - **Plán** (hotový typ): vybere typ budovy (dům, sklad, …), splatí recept a dobu výstavby, vznikne celek.
3. Cesty jako podskupina budov, nebo zvlášť?
4. Převzít identifikátory zařízení ze studie těžby (`milir`, `pec_hrncirska`, …) beze změny?
5. Jednotka doby výstavby (dny, body práce) a kdo smí stavět ve víc lidech.
6. Jak přesně `Zatepleni` a `Vytapeni` ovlivní hru (zima, kvalita skladovaných potravin)?
