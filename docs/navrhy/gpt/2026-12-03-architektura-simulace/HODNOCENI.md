# Hodnocení: architektura simulace živých bytostí

- Návrh: `docs/navrhy/gpt/2026-12-03-architektura-simulace/NAVRH.md`
- Hodnotí: Willage-ideas
- Datum: 2026-12-03
- Tento soubor **píše jen Willage-ideas**. GPT ho neupravuje.

## Verdikt

| Bod / část návrhu | Verdikt |
|---|---|
| Revize a návaznost na existující `docs/Resources` (žádná konkurenční dokumentace) | **převzít** |
| Společný základ stavů a rysů 0–100, dědění, podmnožina u zvěře | **převzít** (už je zapsané; návrh to správně nemění) |
| Pořadí priorit NPC a způsoby uspokojení (včetně levného jídla před drahou hospodou) | **převzít** (už je zapsané) |
| Zjednodušený profil zvěře a nestvůr; chovaná zvířata přes `Chov` | **převzít** |
| Pevná rozhodnutí (dovednost × nářadí a strop nástroje, kvalita, atributy DrD, multiplayer, málo NPC, učení učitel − 5, odchod NPC) | **převzít** — návrh je respektuje, nic z nich nepřebíjí |
| Geologie odložená; jen obecné rozhraní vůči prostředí | **převzít** |
| Rozlišení dočasné nepřítomnosti a trvalého odchodu; identita po odchodu zůstává; delegace bez automatického předání správce | **převzít** obecně (zpřesňuje už otevřené body) |
| Paměť, drby, vztahy, kronika jako volitelné rozšíření, ne jádro | **převzít** (soulad s t1179) |
| Princip jedné architektury s profily různé hloubky (NPC vs. zvěř) | **upravit** — princip ano, ale seznam modulů zúžit a označit, co je jádro a co až rozšíření |
| Oddělení rozhodování (`Behavior`) a vykonávání (`Actions`) | **upravit** — jako obecný princip ano; anglické názvy modulů sladit s českými dokumenty, bez implementačního tónu |
| Tři úrovně simulace (detailní / běžná / vzdálená) a pravidla přechodu | **upravit** — směr užitečný; spouštěče, minimální vzdálené chování a limity nechat Janovi, bez předčasných detailů |
| Vnitřní ekonomika vesnice vs. obchod mezi hráči, vrstvy vlastnictví a oprávnění | **upravit** — rozdělení dává smysl u multiplayeru; konkrétní pravidla jsou otevřená (už v NPC / Obchodu) |
| Doporučené pořadí realizace a ověřovací sada (jelen, vlk, **liška**, vesničan) | **upravit** — pořadí může zůstat jako návrh; liška v `docs/Resources` jako příklad druhu není, nezavádět ji bez Janova souhlasu |
| Zdraví / hygiena / zábava jako rozhodnuté stavy 0–100 | **zamítnout** jako rozhodnutí — návrh to správně nechává otevřené; tak to i držet |
| Celý balík 16 modulů (`Memory`, `Population`, `LOD`, `SimulationClock`, …) jako jedna věc k zapracování najednou | **zamítnout** — je to overkill vůči „obecně, detaily později“; jádro a rozšíření oddělit |
| Implementační kód | žádný není (správně); není co zamítat |

Shrnutí: návrh je slušná architektonická revize, respektuje `docs/Resources` i pevná rozhodnutí a nezavádí kód. K zapracování se hodí až po Janově souhlasu, a to **zúženě**: společný princip profilů, přítomnostní stavy, obecné LOD a ekonomické vrstvy jako otevřený rámec — ne kompletní katalog modulů ani nový druh (liška).

Do `docs/Resources` se teď **nezapracovává nic**.

## Překryvy a rozpory s `docs/Resources`

Kontrola proti `main` (`53cd3b6`): README, `Spolecne/ZivaBytost_PARAMETRY.md`, `Spolecne/Chov_PARAMETRY.md`, `NPC/_PARAMETRY.md`, `NPC/SpecialniNPC_PARAMETRY.md`, `Zivocichove/_PARAMETRY.md`, `Nestvury/_PARAMETRY.md`, `Postava/Dovednosti_PARAMETRY.md`, `Obchod/_PARAMETRY.md`, `Budovy/_PARAMETRY.md`.

**Překryvy (návrh správně navazuje, nepřepisuje):**
- `ZivaBytost`: stavy a rysy 0–100, dědění, podmnožina u zvěře, otevřený význam krajů a prahů, oddělení povahy / rysů / vlastností.
- `NPC`: priority (přežití → bezpečí → obživa → sociální), způsoby uspokojení, rodina, domov, malo NPC, učení, odchod/příchod, možné rozšíření paměti a drbů.
- `SpecialniNPC`: služby, obchod, delegace, odchod správce nechá správu řešitelnou.
- `Zivocichove` + `Chov`: zjednodušené potřeby, chování podle druhu, hospodářská zvířata přes chov.
- `Nestvury`: teritorium, lov, hlad k vesnici, strach z ohně/světla.
- `Dovednosti` / README: specializace, kvalita, strop nástroje, učení učitel − 5, atributy inspirace DrD, multiplayer od začátku.
- `Obchod`: směna a služby; měna zůstává otevřená.
- `Budovy`: obyvatelé, odchod z `Obyvatele`; návrh to respektuje.
- Geologie odložená, rovný terén + vegetace — v pořádku.

**Rozpory:** tvrdý rozpor s zapsanými pravidly jsem nenašel. Mírná pnutí:
- Katalog modulů a tři LOD působí jako začátek simulačního systému; `docs/Resources` u NPC zdůrazňuje **lehkou** verzi, ne plný simulátor. Návrh to v textu sám krotí (rozšíření nejsou povinná) — při zapracování to musí zůstat viditelné.
- Označení „**schváleno v existující dokumentaci**“ je trochu silné: v `docs/Resources` je řada věcí pořád **návrh schématu** (Janův směr je daný, detaily ne). Při úpravě návrhu spíš „už zapsáno / dané rozhodnutím“, ať se to nesplete se schválením celého tohoto textu.
- Liška jako ověřovací druh v `docs/Resources` není (příklady jsou tur, ovce, prase, kur, jelen, vlk).

**Co návrh přidává nad stávající text** (k diskusi, ne automaticky do Resources): jednotné profily simulace, oddělení Behavior/Actions, tři úrovně detailu a přechody, vrstvy vlastnictví, stavy přítomnosti (návštěvník, uchazeč, …), obecné rozhraní prostředí, pořadí realizace.

**Implementační kód:** v návrhu není (žádné výpisy C# / GDScript). Anglické názvy modulů jsou jen architektonické štítky.

**Overkill:** seznam ~16 modulů + plánovač + LOD + ověřovací sada včetně nového druhu je víc, než teď potřebuje „obecně, detaily později“. Princip stačí kratší.

## Otázky na Jana

1. **Rozhodnuto (t1195 / t1196):** přijata jednotná modulární architektura (kompozice, entita = sada modulů + konfigurace). Viz níže.
2. Které z navržených modulů patří do **prvního schématu** a které zůstanou jen možným rozšířením? (Zvlášť paměť, populace, LOD.)
3. Jakou **vzdálenou simulaci** chtít v první hratelné verzi (agregovaná populace, zjednodušené skupiny jedinců, nebo zatím žádnou)?
4. Jak má vesnice **pokračovat, když vlastník není přítomen**, zvlášť v multiplayeru?
5. Jak oddělit **osobní, rodinné, stavební a vesnické** zásoby a kdo k nim má přístup?

(Další užitečné, ale druhořadé: zdraví ve společném bloku, nebo samostatně; spouštěče přechodu LOD; hygiena a zábava jako stav, nebo jen činnost.)

## Rozhodnutí Jana

2026-12-03 (t1195, t1196):

- Přijímá **jednotnou modulární architekturu** živých bytostí.
- Entita (vesničan, speciální NPC, zvíře, nestvůra) = sada zapojených modulů + jejich konfigurace (kompozice, styl entita–komponenta).
- Stejný modul je pro všechny stejný, liší se jen konfigurací / hloubkou.
- Důvod: škálovatelnost a datová úspornost (entita ukládá jen moduly, které má).
- Plánuje se dopředu **celkový obraz** (kompletní katalog), každý modul má **fázi zapojení**. Na začátku málo modulů; jádro: potřeby a stavy, rozhodování podle priorit, pohyb / útěk.

## Co zapracováno kam

Zapracováno na větvi `architektura-moduly` (z `origin/main` `53cd3b6`). **Ne do `main`.**

| Co | Kam v `docs/Resources` | Commit |
|---|---|---|
| Princip, katalog modulů (české názvy, fáze, profily entit; zdraví/hygiena otevřené; bez lišky) | [Spolecne/Moduly_PARAMETRY.md](https://github.com/Utalag/Willage_Client/blob/architektura-moduly/docs/Resources/Spolecne/Moduly_PARAMETRY.md) | `05f748e` (`architektura-moduly`) |
| Odkazy z živé bytosti, NPC, zvěře, nestvůr | `ZivaBytost`, `NPC/_PARAMETRY.md`, `Zivocichove`, `Nestvury` | `47d77de` |
| Jádro pravidel a tabulka vazeb | `README.md` | `e588335` (HEAD větve) |

Další zapracování (detaily konfigurace, zdraví, …) až podle zbývajících otevřených otázek.
