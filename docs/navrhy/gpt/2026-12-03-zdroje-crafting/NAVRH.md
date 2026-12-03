# Willage – návrh zdrojového managementu, zpracování a craftingu

**Typ dokumentu:** návrh cílové architektury  
**Stav:** pracovní návrh k posouzení  
**Rozsah:** zdroje, subzdroje, materiály, postupy získávání, dovednosti, skladové hospodářství a crafting  
**Vztah k předchozímu návrhu:** rozpracování oblasti zdrojového managementu a záznam závěrů rozhovoru po posledním vygenerovaném `NAVRH.md`.

---

## 1. Účel a hlavní princip

Cílem je vytvořit jednotný, datově řízený systém, ve kterém lze z přírodních i již zpracovaných zdrojů získávat materiály a další využitelné složky. Získání konkrétní složky může mít více postupů a může vyžadovat různé dovednosti, nástroje nebo podmínky.

**Základní princip: zdroj definuje, co z něj lze získat a jakými postupy; postup definuje požadavky; schopnosti entity rozhodují, které postupy může provést.**

Crafting je napojen přes katalog materiálů, ale není závislý na tom, zda hráč materiál získal vlastní činností. Materiál může koupit, vyrobit či zpracovat, získat jiným způsobem nebo obdržet. Pro crafting je rozhodující dostupnost a vlastnosti vstupního materiálu, nikoliv jeho cesta do skladu.

Tento dokument popisuje cílový návrh. Realizace se rozdělí do etap až podle širšího plánu projektu. Otevřené návrhy nejsou automaticky schválenými rozhodnutími.

## 2. Terminologie a datové objekty

### 2.1 Zdroj

**Zdroj** je objekt nebo výskyt ve světě, ze kterého lze získat jeden či více výstupů. Příklady: živočich, strom, rostlina, rudné ložisko, hornina, voda nebo již zpracovaný objekt, který lze dále rozebrat.

Zdroj má vlastní definici a může mít také individuální stav: množství, velikost, kvalitu, stáří, poškození, vyčerpanost nebo jiné relevantní vlastnosti. Konkrétní pole se mohou lišit podle kategorie zdroje.

Zdroj nemusí být vždy rozložitelný. Některé zdroje mohou poskytovat jediný výstup, jiné mohou mít složitou strukturu výstupů a postupů. Výjimky mají být výslovně podporované, nikoli řešené zvláštní logikou rozptýlenou po systému.

### 2.2 Subzdroj

**Subzdroj** je definovaný výstup, který lze získat ze zdroje. Pojem popisuje vztah a výsledek získávání, nikoliv nutně samostatný druh objektu v inventáři.

Příklady: z jelena maso, kůže, kosti, šlachy či srst; ze stromu dřevo, kůra, větve či pryskyřice; z rudy rudný materiál, hlušina a případné další minerální složky.

Pokud je subzdroj skladovatelný, obchodovatelný nebo použitelný v recepturách, odkazuje na společnou definici **materiálu**. Nemá vznikat druhý, duplicitní katalog materiálů.

### 2.3 Materiál

**Materiál** je jednotně definovaná surovina, polotovar nebo složka, kterou mohou používat sklad, obchod, zpracování a crafting.

Doporučené rozlišení:
- **definice materiálu** – co materiál obecně je a jaké má vlastnosti,
- **instance nebo šarže materiálu** – konkrétní množství s konkrétním původem, kvalitou a dalšími vlastnostmi.

Kůže získaná z různých živočichů může spadat pod společnou definici materiálu „kůže“, ale jednotlivé šarže mohou nést rozdílné vlastnosti a původ.

### 2.4 Postup získávání

**Postup** popisuje konkrétní způsob, jak ze zdroje získat jeden nebo více výstupů. Příklady: porážka a rozebrání zvířete, odborné zpracování kůže, řezání dřeva, těžba a úprava rudy nebo alchymistická extrakce zvláštní složky.

Postup může mít více vstupů a více výstupů. Může vytvářet vedlejší produkty, odpad a ztráty. Může také měnit stav nebo množství původního zdroje.

### 2.5 Podmínka

**Podmínka** určuje, za jakých okolností lze postup provést nebo jaký bude jeho výsledek. Může jít o:
- požadovanou dovednost a její minimální úroveň,
- potřebné nářadí nebo pracovní vybavení,
- pracoviště či zařízení,
- stav a vlastnosti zdroje,
- prostředí, teplotu, počasí nebo jiné okolnosti,
- dostupnost pomocníků či dalších vstupů,
- zvláštní znalost nebo objevený postup.

Podmínky je vhodné skládat z opakovaně použitelných pravidel, aby se stejná logika nemusela implementovat pro každý zdroj zvlášť.

### 2.6 Výsledek

Výsledek popisuje, co postup vytvoří: materiál a jeho množství, kvalitu, čistotu či účinnost, vlastnosti odvozené od původu, vedlejší produkty, odpad a ztráty nebo změnu původního zdroje. Výsledek nemusí být vždy materiál; postup může například změnit stav zdroje nebo odhalit další zdroj.

---

## 3. Vztahy mezi zdroji, postupy a materiály

Systém musí podporovat vztahy mnoho ku mnoha:

1. Jeden zdroj může poskytovat mnoho různých výstupů.
2. Jeden výstup může být získatelný z mnoha různých zdrojů.
3. Jeden výstup může mít více způsobů získání.
4. Jeden postup může vytvářet více výstupů současně.
5. Jeden materiál může vstupovat do více dalších postupů a receptur.

Zdroj proto nemá obsahovat jen pevný seznam „svých materiálů“. Má odkazovat na definice postupů, které určují podmínky a výstupy.

### 3.1 Společný materiál z různých zdrojů

Alchymistická esence může být získatelná například z určité rostliny, živočicha nebo minerálu. Všechny tyto postupy mohou vytvořit materiál `alchymisticka_esence`.

Výsledné šarže ale nemusejí být totožné. Mohou se lišit původem, čistotou, účinností, stabilitou nebo dalšími vlastnostmi.

Receptura může požadovat obecnou alchymistickou esenci. Jiná receptura může vyžadovat konkrétní původ nebo minimální vlastnost. Tím se zachová jednoduchost běžných receptur a současně možnost specializovaných výrobků.

### 3.2 Příklad: jelen

Ilustrační struktura, nikoliv definitivní katalog konkrétního druhu:
- základní postup může zpřístupnit maso a některé běžné části,
- odborný postup může umožnit šetrnější nebo úplnější zpracování kůže a dalších částí,
- specializovaný alchymistický postup může za určitých podmínek získat další specifickou složku či esenci.

Alchymista tedy nemá v definici své dovednosti pevný seznam všech zvířat. Definice zdroje nabízí alchymistický postup a ten požaduje odpovídající dovednost.

---

## 4. Dovednosti a dostupnost postupů

Dovednost entity nemá přímo obsahovat katalog všech zdrojů, které umí zpracovat. Takové řešení by vedlo k obousměrným závislostem: při přidání nového zdroje by bylo nutné upravovat definice dovedností.

Doporučený tok vyhodnocení:

1. Zdroj nabídne dostupné postupy.
2. Systém načte požadavky každého postupu.
3. Entita poskytne své dovednosti, úrovně, vybavení a další relevantní schopnosti.
4. Systém vyhodnotí, které postupy jsou dostupné.
5. Po výběru postupu se vyhodnotí kvalita provedení, výtěžnost a další výsledky.

### 4.1 Dostupnost versus kvalita

Je vhodné oddělit dvě otázky:

- **Dostupnost:** může entita postup vůbec provést?
- **Provedení:** jak dobře jej provede?

Minimální úroveň dovednosti nebo zvláštní znalost může odemykat postup. Vyšší úroveň může zlepšovat výsledek.

Možné vlivy na výsledek:
- výtěžnost,
- množství ztrát,
- kvalita či čistota materiálu,
- čas potřebný k provedení,
- pravděpodobnost poškození zdroje nebo znehodnocení výstupu,
- množství a využitelnost vedlejších produktů.

Konkrétní vztahy a výpočty zatím nejsou stanoveny.

### 4.2 Nářadí a vybavení

Návrh navazuje na již stanovený princip Willage: výsledek práce vychází z kombinace dovednosti a nářadí; nářadí omezuje dosažitelnou kvalitu výsledku.

U postupů získávání může nářadí ovlivňovat také to, zda je postup vůbec proveditelný, jak dlouho trvá nebo jaká je jeho výtěžnost. Přesné rozdělení vlivů musí být sjednoceno se společným systémem kvality a pravidly dovednost × nářadí.

---

## 5. Získání materiálu a nezávislost craftingu

Crafting nesmí vyžadovat, aby hráč materiál sám získal nebo zpracoval.

Materiál může do dostupných zásob vstoupit různými cestami:
- **koupí** od obchodníka nebo jiného hráče,
- **vlastním získáním** – například sběrem, lovem, těžbou nebo průzkumem,
- **vlastním zpracováním** zdroje,
- **výrobou** z jiných materiálů,
- **získáním jiným herním způsobem** – například odměnou, darem nebo nálezem.

Pro crafting je podstatné, zda jsou požadované vstupy dostupné a zda jsou splněny výrobní podmínky. Původ materiálu může být důležitý jen tehdy, pokud ho výslovně vyžaduje receptura nebo jiná herní pravidla.

### 5.1 Oddělení odpovědností

| Systém | Odpovědnost |
|---|---|
| Katalog zdrojů | Definuje zdroje a jejich vlastnosti. |
| Katalog postupů | Definuje způsoby získávání a zpracování. |
| Vyhodnocení podmínek | Určuje, zda lze postup provést. |
| Dovednosti a vybavení | Poskytují schopnosti entity a její pracovní možnosti. |
| Skladové hospodářství | Eviduje dostupné materiály a jejich šarže. |
| Obchod | Umožňuje materiály získat směnou či nákupem. |
| Crafting | Spotřebovává materiály a vytváří předměty podle receptur. |

Systémy nemají přebírat odpovědnost jiných. Crafting nemá řešit, zda kůže pochází z lovu nebo z obchodu; sklad nemá rozhodovat, zda entita umí zvíře rozebrat.

---

## 6. Původ, vlastnosti a šarže materiálu

Jednotný materiálový katalog neznamená, že všechny kusy daného materiálu jsou stejné.

Doporučuji evidovat materiál jako definici a konkrétní zásobu jako šarži či instanci. Šarže může nést například:
- odkaz na definici materiálu,
- množství a měrnou jednotku,
- kvalitu,
- čistotu nebo účinnost,
- původní zdroj,
- použitý postup,
- čas získání či zpracování,
- stav, opotřebení nebo znehodnocení,
- další specifické vlastnosti.

Ne všechny materiály potřebují všechna pole. Vlastnosti musí být datově rozšiřitelné a relevantní pro konkrétní materiál.

### 6.1 Původ jako volitelná podmínka

Receptura může požadovat:
- libovolný materiál daného typu,
- materiál s minimální kvalitou,
- materiál s určitou vlastností,
- materiál z určité skupiny zdrojů,
- materiál získaný konkrétním postupem.

Původ tedy zůstává zachován, ale není automaticky podmínkou každého craftingu.

---

## 7. Více postupů, vedlejší produkty a návazné zpracování

Jeden výstup může mít více alternativních postupů. Ty mohou mít rozdílné požadavky a výsledky. Stejný typ materiálu může vzniknout jednoduchým postupem s nižší výtěžností, odborným postupem s lepší kvalitou nebo specializovaným postupem vyžadujícím vzácné vybavení či znalost.

Postup může zároveň vytvářet další výstupy. Systém by měl podporovat:
- více současných výstupů,
- vedlejší produkty,
- odpad,
- ztráty,
- částečné zpracování,
- zpracování v několika navazujících krocích,
- spotřebu nebo změnu původního zdroje.

To umožní výrobní řetězce, ve kterých se výstup jednoho postupu stává vstupem dalšího.

---

## 8. Doporučený konceptuální datový model

Následující model je návrh logických entit, nikoliv závazné technické schéma nebo implementační kód.

### 8.1 `SourceDefinition` – definice zdroje

Možná pole:
- `id`
- `name`
- `category`
- `properties`
- `available_processes`
- `source_state_rules`
- `exceptions` nebo příznaky zvláštního chování

Konkrétní výskyt zdroje ve světě může mít vlastní množství a stav.

### 8.2 `MaterialDefinition` – definice materiálu

Možná pole:
- `id`
- `name`
- `category`
- `base_properties`
- `supported_units`
- `stacking_rules`
- `tags`

### 8.3 `AcquisitionProcess` – postup získávání

Možná pole:
- `id`
- `name`
- `source_requirements`
- `skill_requirements`
- `tool_requirements`
- `workstation_requirements`
- `environment_requirements`
- `inputs`
- `outputs`
- `byproducts`
- `waste_and_losses`
- `time_cost`
- `result_rules`

### 8.4 `ProcessOutput` – definice výstupu postupu

Možná pole:
- `material_id` nebo jiný typ výsledku,
- množství nebo pravidlo výpočtu množství,
- pravidla kvality,
- vlastnosti odvozené od zdroje,
- podmínky, za kterých výstup vzniká.

### 8.5 `MaterialBatch` – konkrétní šarže materiálu

Možná pole:
- `material_id`
- `quantity`
- `quality`
- `properties`
- `origin_source_id`
- `process_id`
- `created_at` nebo herní čas získání
- případné stavové údaje

### 8.6 `CraftingRecipe` – receptura

Craftingová receptura odkazuje na požadované materiály, jejich množství a případné vlastnosti. Dále definuje výrobní dovednosti, nářadí, pracoviště, čas a pravidla výsledku.

Receptura nemá odkazovat na konkrétní zdroj, pokud původ není skutečně součástí požadavku. Standardně pracuje s materiály a jejich vlastnostmi.

---

## 9. Příklady výsledného fungování

### 9.1 Alchymista a esence

1. Zdroj – například konkrétní rostlina – nabízí běžné postupy sběru a zvláštní alchymistickou extrakci.
2. Běžný sběrač získá základní rostlinný materiál.
3. Entita s odpovídající alchymistickou dovedností může splnit podmínky extrakce.
4. Extrakce vytvoří materiál `alchymisticka_esence` s vlastnostmi odvozenými od zdroje a provedení.
5. Stejný materiál může vzniknout i z jiných zdrojů.
6. Craftingová receptura může požadovat obecnou esenci, případně určitý původ či vlastnosti.

### 9.2 Vesnice bez vlastní specializace

1. Vesnice potřebuje kožené vybavení.
2. Nemá obyvatele, který by uměl zpracovat surovou kůži.
3. Kůži nakoupí nebo získá již zpracovanou.
4. Její řemeslník ji použije v craftingu, pokud splňuje požadavky receptury.
5. Vesnice tedy nemusí interně zajišťovat každý krok výrobního řetězce.

### 9.3 Více cest k jednomu materiálu

1. Několik různých zdrojů nabízí postupy, jejichž výstupem je stejný materiál.
2. Každý postup má vlastní podmínky a výtěžnost.
3. Výsledné šarže sdílejí definici materiálu.
4. Jejich původ a případné rozdílné vlastnosti zůstávají zachovány.
5. Další systémy mohou materiál používat jednotně nebo podle vlastností filtrovat vhodné šarže.

---

## 10. Vazby na ostatní systémy Willage

### Zdroje a prostředí

Geologie, terén, vegetace, voda a další systémy prostředí poskytují výskyty zdrojů. Zdrojový management má pracovat přes definice a rozhraní, nikoliv být pevně svázán s interní implementací geologického generátoru.

### Živé bytosti a dovednosti

Živá bytost poskytuje své dovednosti, schopnosti, vybavení a případně pracovní roli. Systém postupů vyhodnotí, co může provést. Tím se propojí zdrojové hospodářství s jednotnou modulární architekturou živých bytostí, aniž by katalog zdrojů musel znát konkrétní třídy NPC nebo druhy zvířat.

### Nářadí a kvalita

Postupy využívají společná pravidla dovednost × nářadí a společný systém kvality. Nesmí vzniknout druhý, konkurenční výpočet kvality pouze pro zpracování zdrojů.

### Sklad a ekonomika

Všechny cesty získání vedou do jednotného materiálového hospodářství. Sklad eviduje materiál a jeho šarže; obchod umožňuje převod vlastnictví či získání zásob. Crafting spotřebovává dostupné vstupy podle receptury.

### Crafting a výrobní řetězce

Crafting je spotřebitel materiálů, nikoliv jejich producent nebo správce původu. Samotné získávání a předzpracování materiálu je samostatná oblast postupů. Některé postupy zpracování mohou být součástí širších výrobních řetězců.

---

## 11. Rozhodnutí a závěry z rozhovoru

Tato část zachycuje výsledky rozhovoru následujícího po posledním vygenerovaném souboru `NAVRH.md`. Shrnuje dohodnuté principy; detaily, které nebyly výslovně rozhodnuty, zůstávají návrhem.

### 11.1 Rozložitelnost zdrojů

Uživatel stanovil, že každý materiál, zvíře a obdobný zdroj by měl být – kromě výjimek – rozložitelný na další materiály či složky podle dovedností entity.

Tím se otevírá prostor pro zpracování a crafting. Ne každý zdroj musí být rozložitelný a ne každý postup musí být dostupný každé entitě.

### 11.2 Crafting nezávislý na způsobu získání

Crafting není podmíněn tím, že hráč materiál sám získá nebo vyrobí. Hráč má mít více možností, jak vstupní materiál obstarat:
- koupit,
- vytvořit či zpracovat,
- získat jiným způsobem.

Crafting pracuje s dostupnými materiály a jejich vlastnostmi, nikoliv s povinnou historií jejich získání.

### 11.3 Individuální definice zdrojů a jejich postupů

Uživatel souhlasil s návrhem, že každý zdroj bude mít vlastní definici možných postupů a jejich výsledků. Nepoužije se pouze jeden univerzální seznam výstupů platný pro všechny zdroje.

Mechanismus vyhodnocování postupů může být společný, ale konkrétní postupy, výstupy a podmínky se definují u jednotlivých zdrojů.

### 11.4 Dovednosti zpřístupňují různé výstupy

Různé dovednosti mohou zpřístupňovat různé postupy a tím i další subzdroje. Příklad uživatele: základní zpracování zdroje může získat běžné materiály, zatímco alchymista dokáže získat navíc zvláštní složku, například esenci.

Dovednost proto nemá být jen číselným bonusem k výtěžnosti. Může být také podmínkou dostupnosti konkrétního postupu.

### 11.5 Strukturovaný katalog a vazby mnoho ku mnoha

Uživatel výslovně požaduje strukturovaný seznam zdrojů a subzdrojů včetně podmínek jejich získání.

Systém musí podporovat:
- více výstupů z jednoho zdroje,
- více různých zdrojů poskytujících stejný výstup,
- více způsobů získání stejného výstupu,
- různé podmínky a dovednosti pro jednotlivé postupy.

Výstup získaný z více zdrojů může sdílet stejnou definici materiálu. Rozdíly v původu či vlastnostech se zachovají v konkrétní šarži.

---

## 12. Otevřené otázky k dalšímu návrhu

Následující body nejsou tímto dokumentem definitivně rozhodnuty.

1. **Rozsah zdroje:** Jak obecně definovat zdroj a kdy má být výskyt zdroje samostatnou instancí oproti materiálu či objektu?
2. **Částečné zpracování:** Má být možné získat jen část dostupných výstupů a zdroj následně ponechat v částečně zpracovaném stavu?
3. **Ztráty a vedlejší produkty:** Jak podrobně simulovat výtěžnost, odpad a vedlejší produkty, aby systém zůstal datově ovladatelný a výkonný?
4. **Kvalita:** Které vlastnosti jsou společné pro všechny materiály a které jsou specifické pro určité kategorie?
5. **Původ:** Které informace o původu se musí zachovávat vždy a které jen u vybraných materiálů?
6. **Dovednostní prahy:** Jak rozlišit minimální znalost pro odemčení postupu od vlivu vyšší úrovně na kvalitu a výtěžnost?
7. **Nářadí a pracoviště:** Které požadavky určují dostupnost postupu a které pouze ovlivňují jeho výsledek?
8. **Receptury:** Jak přesně budou receptury vybírat mezi více šaržemi stejného materiálu a jak budou vyjadřovat požadavky na původ či vlastnosti?
9. **Jednotky a množství:** Jak sjednotit měrné jednotky, převody a evidenci materiálů napříč zdroji a craftingem?
10. **Výkon:** Jak vyhodnocovat dostupné postupy a zásoby tak, aby se katalog mohl rozšiřovat bez zbytečného prohledávání všech definic?

---

## 13. Doporučené další kroky návrhu

Před implementací doporučuji dokončit následující návrhové výstupy:

1. **Kanonický slovník:** uzavřít význam pojmů zdroj, subzdroj, materiál, postup, výsledek, šarže a receptura.
2. **Datový kontrakt zdroje:** určit povinná a volitelná pole definice zdroje.
3. **Datový kontrakt postupu:** popsat podmínky, vstupy, výstupy, vedlejší produkty, ztráty a pravidla výsledku.
4. **Datový kontrakt materiálu:** sjednotit vlastnosti materiálu a šarže.
5. **Napojení na dovednosti a nářadí:** sladit požadavky postupů s existujícím principem dovednost × nářadí a společnou kvalitou.
6. **Napojení na sklad a obchod:** určit, jak se evidují šarže a jak se převádí vlastnictví.
7. **Napojení na crafting:** určit způsob výběru vstupních materiálů a zacházení s jejich vlastnostmi.
8. **Referenční příklady:** zpracovat několik reprezentativních zdrojů – například strom, živočicha, rudné ložisko a alchymistický zdroj – a ověřit, že společný model pokryje jejich rozdílné chování.

Tyto kroky jsou návrhové pořadí, nikoliv závazný implementační harmonogram.

---

## 14. Shrnutí návrhu

Zdrojový management má být datově řízený a oddělený od craftingu. Každý zdroj definuje své možné postupy a výstupy. Postupy mají vlastní podmínky, zejména požadavky na dovednosti, nářadí a prostředí. Dovednosti mohou odemykat další způsoby zpracování a získávání specializovaných složek, nejen zvyšovat kvalitu výsledku.

Různé zdroje mohou poskytovat stejný materiál a jeden materiál může být získán více postupy. Jednotná definice materiálu se proto odděluje od konkrétní šarže, která uchovává množství, kvalitu, vlastnosti a případně původ.

Crafting spotřebovává dostupné materiály bez ohledu na to, zda je hráč koupil, sám získal nebo zpracoval. Tím vzniká prostor pro obchod, specializaci obyvatel, víceúrovňové zpracování a výrobní řetězce.

**Hlavní architektonické pravidlo:** zdroj nabízí postupy, postup stanovuje podmínky a výstupy, entita poskytuje schopnosti a vybavení, sklad eviduje získané materiály a crafting je používá.
