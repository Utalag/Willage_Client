# Společný blok: Zdroje a postupy

Stav: **návrh schématu** (Jan t1202). Obecně; kompletní seznamy postupů a datové kontrakty až později.

Hlavní pravidlo: **zdroj** ve světě nabízí **postupy**. Postup má **podmínky** (dovednost, nářadí, případně prostředí). Výstupy jsou **materiály** z [jednotného katalogu](Materialy_PARAMETRY.md).

Podklad: návrh GPT o zdrojích a craftingu, předal Jan — [ZDROJE.md](../ZDROJE.md) [40]. Text tady je vlastní, ne přepis toho návrhu.

## Zdroj

Zdroj je výskyt nebo objekt, ze kterého jde něco získat, nebo ho rozdělit. Typicky:

- druh rostliny nebo živočicha (sklizeň, kácení, bourání, sběr částí);
- později výskyt ve světě (vodní těleso, povrchový kámen, **rudné ložisko** — typ zdroje jen obecně, **dořešit po geologii**);
- už získaný nebo zpracovaný předmět / materiál, který lze dál rozebrat.

Taxonomie rostlin a živočichů se tím nemění: druh zůstává druhem. „Zdroj“ je herní pohled na to, co z něj postupy dávají.

## Postup

Postup je jeden způsob, jak ze zdroje nebo ze vstupních materiálů vzniknou výstupy. Stejný model platí pro sklizeň, kácení, bourání, oddělení alchymické složky, těžbu i **crafting / recept**.

[Části organismu](Casti_PARAMETRY.md) (řezník, alchymista) a [recepty ve Výrobcích](../Vyrobky/_PARAMETRY.md) **nejsou oddělené systémy** — jsou to zápisy téhož modelu. Nové postupy se přidávají sem v duchu, ne druhým katalogem pravidel.

Podmínky postupu (obecně):

- **dovednost** a minimální úroveň (bez ní postup není dostupný, nebo dá jen neurčitý / chudší výstup — podle zápisu postupu);
- **nářadí**: typ a minimální kvalita, nebo `ruka` tam, kde je to povolené;
- volitelně **prostředí** nebo místo (dílna, roční období, …) — bez podrobného katalogu podmínek v této verzi.

Dostupnost postupu a kvalita provedení jsou oddělené. Kvalita i výtěžnost se pořád berou z **dovednost × nářadí** (volitelná minihra může zvednout nad default, nástroj zastropuje) — [Kvalita](Kvalita_PARAMETRY.md). **Žádný druhý vzorec.**

Dovednost **odemyká postupy** (a tím konkrétní výstupy), nejen zlepšuje kvalitu. Body do dovedností jdou z fondu [atributů](../Postava/Atributy_PARAMETRY.md): na 1. úrovni **5 × atribut**, na každé sudé úrovni **+ atribut** (dočasné pravidlo; u [NPC](../NPC/_PARAMETRY.md) obdobně). Seznam postupů **není** součástí definice dovednosti — nový zdroj nemění katalog [dovedností](../Postava/Dovednosti_PARAMETRY.md).

Kdo postup neumí, může výsledek **koupit** nebo si ho nechat udělat ([Obchod](../Obchod/_PARAMETRY.md)). Crafting potom pracuje s materiálem v zásobě **bez ohledu na to, kudy do ní přišel** (sběr, výroba, koupě, dar, odměna).

Vztahy jsou **mnoho ku mnoha**: jeden zdroj má víc postupů a výstupů; jeden materiál může vzniknout z víc zdrojů a víc postupů.

Provedení postupu u živé bytosti patří k modulu **činnosti** (`cinnosti`) na větvi `architektura-moduly` (schopnosti entity, ne zvláštní typ bytosti). Soubor v `main` zatím není: [Moduly_PARAMETRY.md](https://github.com/Utalag/Willage_Client/blob/architektura-moduly/docs/Resources/Spolecne/Moduly_PARAMETRY.md).

## Rozložitelnost

**Rozhodnuto (t1202):** skoro každý zdroj je rozložitelný, až na výslovné výjimky. Seznam výjimek **doplnit později**. Rozložení je zase postup (podmínky, výstupy do katalogu materiálů).

## Rudy a ložiska

Jen obecně: ruda je položka katalogu materiálů, ložisko (nebo jiný výskyt ve světě) je typ zdroje. V aktuálním konceptu hry není kopání; konkrétní výskyty a postupy těžby **dořešit po geologii**. Identifikátory z první sady (`ruda_med`, `ruda_zelezo`, …) se tím neruší.

## Vazby

- → [Materiály](Materialy_PARAMETRY.md): definice výstupů a jednoduchá šarže.
- ↔ [Části](Casti_PARAMETRY.md), [Výrobky](../Vyrobky/_PARAMETRY.md): tentýž model (bourání, alchymie, recepty).
- ← [Dovednosti](../Postava/Dovednosti_PARAMETRY.md), [Nářadí](../Naradi/_PARAMETRY.md): podmínky; fond atributů.
- → [Kvalita](Kvalita_PARAMETRY.md): jediný vzorec výsledku.
- → [Obchod](../Obchod/_PARAMETRY.md): koupě a služby místo chybějícího postupu.
- ← [Rostliny](../Rostliny/_PARAMETRY.md), [Živočichové](../Zivocichove/_PARAMETRY.md), později výskyty v [Prostředí](../Prostredi/_PARAMETRY.md): typické zdroje.
- → [Budovy](../Budovy/_PARAMETRY.md): dílna jako místo, sklad jako místo šarží.

## Otevřené otázky

1. Které zdroje jsou **výjimkou** z rozložitelnosti?
2. Jak postupy souvisí s tím, že **úroveň postavy otevírá povolání** a dovednosti jdou nad rámec (i u NPC)? Fond je zapsaný; vztah k povoláním Jan ještě neurčil.
3. Jak daleko jít s podmínkami prostředí v první verzi (jen dílna / venku, nebo hned počasí a sezóna)?
4. Částečné zpracování a odpad — v prvním schématu vůbec, nebo jen poznámka na později?
