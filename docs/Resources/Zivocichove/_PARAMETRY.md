# Říše: Živočichové (Animalia)

Úroveň: **říše**. Stejné dědění jako u [Rostlin](../Rostliny/_PARAMETRY.md) (pravidlo v [../README.md](../README.md)): nižší taxon uvádí jen identitu, nové parametry a výslovné přepisy. Víc parametrů, než se nakonec použije, je záměr.

Jedlé části používají [Výživu](../Spolecne/Vyziva_PARAMETRY.md), kvalita [Kvalitu](../Spolecne/Kvalita_PARAMETRY.md), podčásti [Části](../Spolecne/Casti_PARAMETRY.md) (řezník, alchymista). Druh je typický [zdroj](../Spolecne/Zdroje_PARAMETRY.md): bourání a sběr částí jsou postupy, výstupy jdou do [katalogu materiálů](../Spolecne/Materialy_PARAMETRY.md). Druh i jedinec dědí blok [živá bytost](../Spolecne/ZivaBytost_PARAMETRY.md) (stavy 0–100, povaha, vlohy, zručnost, statečnost, vlastnosti). Simulace potřeb u zvěře je **zjednodušená** (t1180, viz níže): stejné [moduly](../Spolecne/Moduly_PARAMETRY.md) jako u ostatních živých bytostí, jiná konfigurace a hloubka (Jan 2026-12-03). Hospodářská zvířata navíc [Chov](../Spolecne/Chov_PARAMETRY.md) (jako pěstování u rostlin).

## Identifikace

| Parametr | Hodnota |
|---|---|
| `Id` | `zivocichove` |
| `Nazev` | Živočichové |
| `NazevLatinsky` | Animalia |

## Úrovně (složky)

Říše → **kmen** (ne oddělení) → třída → řád (jen údaj u čeledi, bez složky) → čeleď → rod → druh.

| Úroveň | Taxon | Složka |
|---|---|---|
| kmen | Strunatci (Chordata) | [Strunatci](Strunatci/_PARAMETRY.md) |
| třída | Savci (Mammalia) | [Savci](Strunatci/Savci/_PARAMETRY.md) |
| třída | Ptáci (Aves) | [Ptaci](Strunatci/Ptaci/_PARAMETRY.md) |
| kmen | Členovci (Arthropoda) | [Clenovci](Clenovci/_PARAMETRY.md) |

## Příklady druhů (mírná Evropa, vesnice)

| Druh | Latinsky | Čeleď | `Role` | Hlavní zdroje |
|---|---|---|---|---|
| [Tur domácí](Strunatci/Savci/Turoviti/Tur/TurDomaci/_PARAMETRY.md) | *Bos taurus* | Turovití | `hospodarske` | maso, mléko, kůže, kosti, rohy |
| [Ovce domácí](Strunatci/Savci/Turoviti/Ovce/OvceDomaci/_PARAMETRY.md) | *Ovis aries* | Turovití | `hospodarske` | maso, vlna, mléko, kůže |
| [Prase (*Sus scrofa*)](Strunatci/Savci/Prasatoviti/Prase/PraseDivoke/_PARAMETRY.md) | *Sus scrofa* | Prasatovití | `hospodarske`, `lovne` | maso, sádlo, kůže, kosti (domácí i divočák, jeden druh) |
| [Kur domácí](Strunatci/Ptaci/Bazantoviti/Kur/KurDomaci/_PARAMETRY.md) | *Gallus gallus* | Bažantovití | `hospodarske` | maso, vejce, peří |
| [Jelen evropský](Strunatci/Savci/Jelenoviti/Jelen/JelenEvropsky/_PARAMETRY.md) | *Cervus elaphus* | Jelenovití | `lovne` | maso, kůže, parohy, kosti |
| [Vlk obecný](Strunatci/Savci/Psoviti/Vlk/VlkObecny/_PARAMETRY.md) | *Canis lupus* | Psovití | `hrozba`, `lovne` | kůže, kosti (maso zřídka) |
| [Zajíc polní](Strunatci/Savci/Zajicoviti/Zajic/ZajicPolni/_PARAMETRY.md) | *Lepus europaeus* | Zajícovití | `lovne` | maso, kůže, kosti |

Člověk moudrý se sem jako druh zatím nedává (otázka, zda je hráčova postava taxon).

## Parametry definice (dědí každý druh, dokud je nepřepíše)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Id` | string | — | `snake_case` | Taxon. |
| `Nazev`, `NazevLatinsky` | string | — | — | — |
| `Role` | seznam značek | — | `npc`, `hospodarske`, `lovne`, `hrozba` | Herní užití, **ne** složka. Analogie k `UzitkovaKategorie`. |
| `TypMasa` | enum / string | — | `hovezi`, `skopove`, `veprove`, `drubez`, `zverina`, … | Typ masa pro vaření a výživu. |
| `NarocnostOchoceni` | enum | — | `uz_ochočen`, `nizka`, `stredni`, `vysoka`, `prakticky_nemozna` | Jak těžké je druh (nebo jedince z divočiny) ochočit. Herní návrh. |
| `PodminkyOchoceni` | text | — | — | Věk (typicky mládě), krmení, ohrada, čas, klid. U `uz_ochočen` jde o výchovu mláděte, ne o krocení divočiny. |
| `OblastVyskytu` | text / vazba | — | biom, podnebí | Divoký výskyt; u hospodářských místo chovu (stáj, výběh). Vazba na [Prostředí](../Prostredi/_PARAMETRY.md). |
| `Zdroje` | seznam | — | maso, kůže, vlna, mléko, vejce, kosti, rohy / parohy, tuk, peří, … | Co druh poskytne. Váže se na [Části](../Spolecne/Casti_PARAMETRY.md) a řeznictví: bez dovednosti často jen `maso_neurcite`. |
| `Povaha` | viz [živá bytost](../Spolecne/ZivaBytost_PARAMETRY.md) | — | klidná, plašší, agresivní, … | Dříve tu jako `Temperament` — stejný význam; u příkladů druhů se starší sloupec čte jako povaha. |
| `Nebezpecnost` | enum | — | `velmi_nizka` … `vysoka` | Riziko pro postavu / stádo. Zůstává u druhu, není v bloku živé bytosti. |
| `Inteligence` | enum | — | `nizsi`, `stredni`, `vysoka` | Typická hrubost **druhu**, ne atribut postavy. |
| `StadniChovani` | enum + parametr skupiny | — | `stadni`, `smečka`, `hejno`, `tlupa`, `samotar`, … | Sociální uspořádání. Nese i [nebezpečnost skupiny](#stádovost-a-nebezpečnost-skupiny) a dočasný stav skupiny podle rádiusu (t1254 / t1255). |
| `DruhStravy` | enum + text | — | `bylozravec`, `vsezravec`, `masozravec` | Typ potravy / krmiva. |
| `HmotnostKg` | rozsah | kg | dospělý, případně pohlaví | Přibližně, se zdrojem u druhu. |
| `VyskaKohoutkuM` / `DelkaTelaM` | rozsah | m | volitelné | — |
| `BrezostDny` / inkubace | číslo | d | — | Březost nebo doba sezení. |
| `PocetMladat` | rozsah | — | — | Vrh / snůška. |
| `ZivotnostRoky` | rozsah | r | — | Typicky v přírodě nebo v chovu, jak uvádí zdroj. |
| `Aktivita` | enum | — | `denni`, `nocni`, `soumrakova` | Kdy je zvíře aktivní. |
| `Pozice` | Vector3 | m | — | Instance ve světě je vždy **druh**. |

Druh vyplní hodnoty. Čeleď nebo rod může nastavit výchozí `TypMasa` / `DruhStravy`.

## Části, výživa, kvalita

Bez [řeznictví](../Postava/Dovednosti_PARAMETRY.md#příklad-řezník) vznikne jen neurčitý kus `maso_neurcite` a omezené množství; mistr vytěží celek a identifikuje porce (kyčle, plec, žebra, vnitřnosti, kůže, kosti, tuk). Alchymista vidí žlázu, krev, kosti jako ingredience lektvarů. Schéma: [Casti](../Spolecne/Casti_PARAMETRY.md).

Výživa jedlých částí (maso, mléko, vejce) je kJ / 100 g + makra, citace v [ZDROJE.md](../ZDROJE.md). USDA položka je typicky jeden řez nebo směs, ne „odrůda“ druhu.

Kvalita sklizně / chovu / bourání: default z dovednost × nářadí (nůž, …), volitelná minihra, nástroj zastropuje.

## Potřeby a chování (zjednodušeně, t1180)

Simulaci potřeb je potřeba do určité míry rozšířit i na **zvěř**. Základ stavů je stejný jako u [živé bytosti](../Spolecne/ZivaBytost_PARAMETRY.md) (0–100), ale u zvířat platí **zjednodušená verze**, bez hloubky vesničana. Čísla a prahy sem nedávám.

Typicky použité stavy: `Hlad`, `Zizen`, `Unava`, strach / `Stres`. Štěstí a volitelné stavy (frustrace, stud) u zvěře spíš ne.

**Pořadí priorit** závisí na **druhu** (ne stejném žebříčku jako u NPC). Chování vyplývá z `Povaha` (temperament), `Nebezpecnost`, `StadniChovani` a `DruhStravy`. Příklady činností (ne úplný seznam):

- hledání potravy a vody (podle stravy — pastva, lov, zbytky; voda ve světě);
- útěk (při strachu, hrozbě, podle povahy a stádovosti);
- odpočinek (vysoká únava, aktivita den/noc);
- migrace / přesun stáda (kde to druh dělá).

**Ochočená a chovaná** zvířata (`Role` obsahuje `hospodarske`, případně po ochočení) se vážou na blok [Chov](../Spolecne/Chov_PARAMETRY.md): krmivo, voda, ustájení, péče. Potřeby berou z téhož základu, ale uspokojení jde přes chov (žlab, výběh), ne volné hledání v krajině — pokud zvíře neuteče.

Druhy se značkou `hrozba` můžou totéž chování rozvést u [Nestvůr](../Nestvury/_PARAMETRY.md) (teritorium, hlad žene k vesnici, …).


## Stádovost a nebezpečnost skupiny

**Rozhodnuto (t1254 / t1255).** `StadniChovani` popisuje nejen typ uspořádání (stádo, smečka, hejno, tlupa, samotář), ale i to, jak se skupina chová jako celek.

### Vznik a zánik

**Rozhodnuto (t1255).** Skupina (stádo, smečka) je jen **dočasný stav**. Závisí na **rádiusu**, v němž se kusy pohybují. Když se kusy **příliš vzdálí** nebo **rozutečou**, skupina se **ruší**.

Stádovost **dočasně upravuje parametry** jednotlivých entit. **Bonus člena** závisí na tom, **kolik dalších členů má ve svém rádiusu**. Vlk **uprostřed smečky** má **největší bonusy**, protože ho podporuje víc sousedů; **nejvzdálenější** člen čerpá bonus třeba **jen od jednoho**, když ostatní nemá v rádiusu. Čísla rádiusu a bonusů sem nepatří.

### Nebezpečnost skupiny

**Rozhodnuto (t1254).** V určitých případech se **stádo nebo smečka chová jako jedna entita** se svou **nebezpečností**. Predátor podle ní zvažuje, jestli je skupina **bezpečná kořist**, nebo už **riziko, které ho odradí**.

Jak skupina nebezpečnost skládá, patří jako **parametr ke stádovosti** (podle druhu). U **vlků a dravců ve smečce** nebezpečnost **výrazně roste**, u **ovcí** se **skoro nemění**. `Nebezpecnost` jedince u druhu tím zůstává. Skupinová hodnota **vychází z lokálních bonusů členů** (t1255): v danou chvíli se bere, jak jsou kusy posílené tím, koho mají ve svém rádiusu, ne jen stálý údaj druhu. Čísla sem nepatří.

**Návrh, čeká na potvrzení** (tímhle zápisem není schválené pravidlo):

1. **Propojení.** Dva kusy, které se mají navzájem na [whitelistu](../Spolecne/Vsimavost_PARAMETRY.md#seznamy), jsou propojené, když jsou v **rádiusu soudržnosti**. Skupina je **řetěz propojených** (souvislá komponenta).
2. **Dva rádiusy:** menší pro **spojení**, větší pro **rozpad**, aby skupina neblikala. Skupina se může **rozdělit na menší**.
3. **Přepočet skupin** zhruba **jednou za vteřinu** přes **prostorovou mřížku**, ne každý tik. Přesný interval až později.
4. Bonus upravuje třeba **odvahu**, **vnímání** a **útok nebo obranu**. Míra se liší podle druhu přes stádovost.
5. Nebezpečnost skupiny je **součet nebezpečnosti členů po započtení jejich lokálního bonusu** krát **koeficient skupiny podle druhu**. Koeficienty a převod bonusu až po potvrzení, teď bez čísel.
6. Predátor tuto hodnotu **porovnává se svou silou**. **Ochota riskovat roste s hladem.** Napojení je na [seznam zájmu](../Spolecne/Vsimavost_PARAMETRY.md#seznam-zájmu) a jeho **priority**.
7. **Sdílený poplach:** když si jeden člen všimne nebezpečí, **upozorní ostatní ve skupině**. Vazba na [všímavost](../Spolecne/Vsimavost_PARAMETRY.md); dosah a zpoždění až později.

Do [první scény simulace vesnice](../Simulace/PROP_SIMULACE_VESNICE.md) to **nepatří** (je v ní jen jedna laň, ne stádo), pokud Jan neřekne jinak.

## Vazba na herní skupiny

- [NPC](../NPC/_PARAMETRY.md) / [Nestvůry](../Nestvury/_PARAMETRY.md): role na druhu, ne čeleď.
- Hospodářská zvířata nemají vlastní kořenovou skupinu: jsou druhy zde se značkou `hospodarske`.
- [Části](../Spolecne/Casti_PARAMETRY.md), [Výrobky](../Vyrobky/_PARAMETRY.md), [Nářadí](../Naradi/_PARAMETRY.md) (`nuz`), [Prostredi](../Prostredi/_PARAMETRY.md), [Obchod](../Obchod/_PARAMETRY.md).
- [Živá bytost](../Spolecne/ZivaBytost_PARAMETRY.md): stavy 0–100 (zjednodušená sada), povaha; typ druhu může nastavit výchozí, jedinec doplní vlastnosti.
- [Chov](../Spolecne/Chov_PARAMETRY.md): hospodářské druhy (krmivo, ustájení, produkce).
- [Moduly](../Spolecne/Moduly_PARAMETRY.md), [Popis tvora](../Spolecne/Tvor_PARAMETRY.md): profily zvěře (býložravec, dravec) a chovaného zvířete. Přesvědčení, pokud je zapojené, má výchozí hodnotu **0** (zda ho zvěř má vždy, je otevřené).
- [Všímavost](../Spolecne/Vsimavost_PARAMETRY.md#seznam-zájmu): predátor zvažuje nebezpečnost skupiny u kořisti (t1254); návrhy k prioritám a sdílenému poplachu.

## Otevřené otázky

1. Stačí značky `Role`, nebo mají hospodářská zvířata vlastní herní skupinu?
2. Je hráčova [postava](../Postava/_PARAMETRY.md) také druh *Homo sapiens*?
3. **Rozhodnuto (t1168):** chov je samostatný blok, jako pěstování u rostlin — [Chov](../Spolecne/Chov_PARAMETRY.md). Otevřené: je to i samostatná dovednost?
4. Stupnice ochočení, nebezpečnosti a inteligence — nechat slovní, nebo čísla?
5. *Sus scrofa*: jeden druh s domácí a divokou formou (jak je to tu), nebo dva záznamy?
6. **Potřeby zvěře (t1180):** jak hluboká má simulace být podle druhu (jelen vs. kur vs. vlk)? Stačí u všech stejná zjednodušená sada?
7. **Výkon:** kolik zvířat ve světě unese pathfinding a stavy (divoká stáda můžou být početnější než vesničané)?
8. **Rozhodnuto (t1254 / t1255):** stádo nebo smečka je dočasný stav podle rádiusu (při vzdálení nebo rozutekání se ruší); stádovost dočasně upravuje parametry entit, bonus člena podle počtu sousedů v rádiusu. V určitých případech se skupina chová jako jedna entita se svou nebezpečností (vychází z lokálních bonusů členů; u smečky dravců výrazně roste, u ovcí skoro ne). **Návrh, čeká na potvrzení:** propojení přes whitelist a rádius soudržnosti (souvislá komponenta); dva rádiusy proti blikání, skupina se může rozdělit; přepočet zhruba jednou za vteřinu přes mřížku; bonus k odvaze, vnímání a útoku nebo obraně; součet nebezpečnosti po lokálním bonusu krát koeficient druhu; predátor porovnává se svou silou, ochota riskovat roste s hladem a napojuje se na seznam zájmu; sdílený poplach ve skupině. Mimo první scénu simulace, pokud Jan neřekne jinak. Viz [výše](#stádovost-a-nebezpečnost-skupiny).
