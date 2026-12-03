# Společný blok: Popis tvora

Stav: **kostra**. Rozhodnutí Jana z 3. 12. 2026 (po fotkách z bestiáře). Není to katalog čísel, typů poškození ani konkrétních tvorů. Souhrn: [Principy postavy](../Principy/Postava_PRINCIPY.md) (P12, P13).

Nestvůra, NPC i hratelná postava se popisují **stejným katalogem parametrů**. Hratelná postava je totéž schéma, jen **podrobněji** a má **povolání**.

**Ne každý tvor má každé pole.** Katalog je sdílený; u konkrétního druhu (a u instance) je parametr buď **použitelný**, nebo se vůbec nepřipojuje. Tvor je složený z **komponent**: má jen ty, které se na něj vztahují — ne jeden objekt se všemi poli vyplněnými nulou.

Pravidla použitelnosti jsou obecná (například ochočení jen u tvorů pod prahem inteligence; práh doplnit později, **bez čísel**). Inspirace toho, že některé části definice mohou chybět, je ve [42](../ZDROJE.md); směr „má jen to, co platí“ bereme, ne jejich model ani čísla. Výklad polí z bestiáře je jen obecný, zdrojem [43](../ZDROJE.md) — tabulky, hesla a čísla sem nepatří.

Část hodnot patří **definici** rasy / druhu ([Rasy](../Postava/Rasy_PARAMETRY.md)), část **instanci** (konkrétní stupeň atributu, výbava, aktuální životy). Sdílené stavy a povaha zůstávají v [Živá bytost](ZivaBytost_PARAMETRY.md); tento blok je popis schopností a odvozených hodnot tvora.

## Katalog parametrů (návrh)

| Parametr | Typ | Odvození / vazba | Použitelnost (návrh pravidla) | Význam |
|---|---|---|---|---|
| `Id` / `Nazev` | string | — | vždy | Totožnost definice nebo instance. |
| `Rasa` | vazba | [Rasy](../Postava/Rasy_PARAMETRY.md) | vždy | Definice, od které instance bere anatomii, rozsahy a sadu použitelných komponent. |
| Atributy | pět základních | [Atributy](../Postava/Atributy_PARAMETRY.md): stupeň + bonus | základní sada je společná; konkrétní atribut se jako komponenta připojí, jen když u druhu dává smysl (typicky **charisma** jen u inteligentních bytostí) | Vstup do odvozených hodnot a fondů. |
| `Uroven` | int? | u postavy / NPC = `UrovenPostavy` | typicky u postavy a NPC; u nestvůry obdobná **úrovňová hodnota** druhu, pokud se životy z ní počítají | Vstup do vitality a fondů. |
| `Zivoty` / vitalita | odvozené | z úrovňové hodnoty a **odolnosti** (+ naše tabulka později, bez čísel) | typicky u všech živých; každý tvor má nějaké zdraví | Kolik zranění tvor snese. |
| `Utok` | odvozené | atributy (zblízka typicky **síla**, na dálku typicky **obratnost** — otevřené) + **zbraň** nebo **přirozená zbraň** (část těla, [Části](Casti_PARAMETRY.md)) | u toho, kdo může útočit; přirozená zbraň jen když anatomie takovou část má | Síla a způsob útoku. |
| `Obrana` | odvozené | atributy (typicky **obratnost**) + **zbroj** nebo přirozená ochrana (anatomie) | u toho, kdo se může bránit | Odolávání zásahu. Zbroj a přirozená kůže se typicky nesčítají, když tvor zbroj nosí (otevřené). |
| `Velikost` | kategorie | definice rasy; **naše** tabulka později | typicky u všech | Velikostní stupnice, stejný princip pro postavu i nestvůru. Značky a čísla cizích tabulek nepřebíráme. |
| `Bojovnost` / morálka | rys nebo odvozené | souvisí s `Agresivita`, `Statecnost` a povahou v [Živá bytost](ZivaBytost_PARAMETRY.md) | spíš u tvorů, kteří se neřídí plně rozmyslem; od prahu **inteligence** výš stačí inteligentní chování (práh později, bez čísel) | Sklon zaútočit, zkratkovitě jednat, nebo ustoupit. |
| `Zranitelnost` | seznam typů | naše typy poškození později; vazba na [Zbraně](../Zbrane/_PARAMETRY.md) | jen když má druh výjimky; jinak implicitně běžná zranitelnost | Čím tvoru lze ubírat životy, čemu odolává, čím je nezranitelný. |
| `SkupinaPohybu` | enum | humanoid, zvěř, letec, vodní, další později | typicky u všech, kdo se hýbou | Určuje, které pohybové komponenty dávají smysl a jak tvor utíká / pronásleduje. Seznam skupin není uzavřený. |
| `Pohyblivost` | číslo / odvozené | může souviset s **obratností** (otevřené) | podle skupiny pohybu | Rychlost a pohyb v boji i mimo něj. |
| `Vytrvalost` | odvozené | kandidát: z **odolnosti** | zejména útěk a pronásledování; zda u všech, nebo jen u některých skupin pohybu, je otevřené | Výdrž při zátěži, útěku a pronásledování. |
| `Manevrovani` | ? | — | **jen** letec nebo vodní (pohyb ve vzduchu / ve vodě) | Doplněk pohybu v jiném živlu než po zemi. |
| `Korist` | seznam | [Nestvůry](../Nestvury/_PARAMETRY.md) | typicky u hrozby / lovu; u postavy je inventář, ne kořist | Co po tvoru zbude. |
| `HodnotaZkusenosti` / výuková hodnota | ? | otevřené | ne u každého stejně | Míra užitečnosti při učení, nebo hodnota za porážku. Jak postava získává úroveň, zůstává otevřené; učení má už strop učitel − 5. |
| `Ochoceni` | stupeň / komponenta | [Chov](Chov_PARAMETRY.md) | **jen pod prahem inteligence**; inteligentní bytosti se neochočují. Práh doplnit později, bez čísel. Komponenta se nepřipojuje, není to pole s nulou. | Jak snadno (nebo zda vůbec) lze tvora zdomácnět. |
| `Povolani` | vazba | [Povolání](../Postava/Povolani_PARAMETRY.md) | **jen** hratelná postava a NPC | Willageovské povolání; u nestvůry typicky není. |
| `Dovednosti` a fondy | seznam | [Dovednosti](../Postava/Dovednosti_PARAMETRY.md), [Atributy](../Postava/Atributy_PARAMETRY.md) | typicky postava a NPC, u hráče podrobněji | Doplňková specializace; u jednoduché nestvůry často chybí. |

Inteligence je jeden z pěti atributů a **řídí chování** (taktika, smečka, morálka, zda tvor používá výbavu) i použitelnost některých komponent výše. Není to zvlášť třetí „inteligence druhu“ vedle atributu — typická hodnota může být na definici jako rozsah stupně.

## Komponenty (skládání)

Instance tvora **má jen komponenty, které se na ni vztahují**. Definice rasy / druhu říká, které komponenty druh nabízí, a výchozí rozsahy.

Návrh povinného jádra (otevřené k zúžení): odkaz na definici, totožnost, použitelné základní atributy, vitalita, velikost, skupina pohybu. Vše ostatní je podle druhu a role (útok a obrana, zranitelnosti, vytrvalost, manévrování, kořist, ochočení, povolání, dovednosti, charisma, bojovnost, …).

To je stejný směr jako už rozhodnuté oddělení definice a instance (P8): ne jeden velký objekt se vším najednou.

## Vazby

- → [Rasy](../Postava/Rasy_PARAMETRY.md): definice určuje sadu komponent, anatomii a rozsahy.
- → [Atributy](../Postava/Atributy_PARAMETRY.md): pět základů; odvozené hodnoty (životy, útok, obrana, pohyblivost, vytrvalost) z atributů a tabulek.
- → [Části](Casti_PARAMETRY.md): přirozené zbraně a přirozená ochrana z anatomie.
- → [Postava](../Postava/_PARAMETRY.md), [NPC](../NPC/_PARAMETRY.md), [Nestvůry](../Nestvury/_PARAMETRY.md): instance téhož schématu, různá hloubka a sada komponent.
- → [Živá bytost](ZivaBytost_PARAMETRY.md): potřeby, povaha, statečnost; bojovnost / morálka na ně navazuje, ne je zdvojuje.
- → [Chov](Chov_PARAMETRY.md): komponenta ochočení, jen kde platí.
- → [Principy postavy](../Principy/Postava_PRINCIPY.md): P12, P13.

## Otevřené otázky

1. Které pole je opravdu **jádro** (vždy), a které jen typické?
2. Přesné **vzorce** vitality, útoku, obrany, pohyblivosti a vytrvalosti — naše tabulky později, bez cizích čísel.
3. Který atribut vstupuje do kterého útoku (síla zblízka, obratnost na dálku)?
4. Seznam **skupin pohybu** (humanoid, zvěř, letec, vodní, …) — má být kratší, nebo jemnější?
5. Platí **vytrvalost** u všech, nebo jen u některých skupin?
6. Kde přesně je **práh inteligence** pro ochočení, pro bojovnost a pro charisma? (doplnit později, teď bez čísel)
7. Stačí u směřování chování **povaha** z živé bytosti, nebo chceme zvlášť něco jako přesvědčení?
8. Je `HodnotaZkusenosti` způsob, jak postava **získává úroveň**, výuková hodnota při učení, nebo obojí?
9. Jaké **typy zranitelnosti** Willage zavede (vlastní seznam, ne kódy z cizích pravidel)?
10. Počítá se u zbroje a přirozené ochrany jen jeden strop, jak je navrženo?
