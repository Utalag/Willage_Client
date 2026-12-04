# Společný blok: Živá bytost

Stav: **kostra**, obecné. Tento soubor je **sdílený blok parametrů**, ne herní skupina. Dědí ho [Postava](../Postava/_PARAMETRY.md), [NPC](../NPC/_PARAMETRY.md), [Živočichové](../Zivocichove/_PARAMETRY.md) a [Nestvůry](../Nestvury/_PARAMETRY.md) (Jan t1167). Rostliny tento blok nemají.

Druh může nastavit výchozí hodnoty (typická povaha vlka). Konkrétní bytost (postava, vesničan, jedinec zvířete) je může přepsat nebo doplnit vlastnostmi.

Základní stavy a povahové rysy mají stupnici **0–100** (t1178, [39](../ZDROJE.md)). Platí jako **sdílený základ pro všechny živé bytosti** (postava, NPC, živočich, nestvůra; t1180). Role a druh můžou používat jen podmnožinu (u zvěře typicky hlad, žízeň, únava, strach/stres). Význam krajů (co je 0 a co 100) a prahy „kritický“ **doplnit později** — sem čísla nedávám. Účinky a úplný seznam vlastností taky později.

Jak se z těchto dat skládá simulace, popisují [Moduly živé bytosti](Moduly_PARAMETRY.md): entita je sada zapojených modulů a jejich konfigurace (Jan 2026-12-03). Tento blok je datový základ, ne druhý katalog modulů.

## Parametry (návrh)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Hlad` | číslo | 0–100 | — | Potřeba jídla. Mění se jídlem ([Výživa](Vyziva_PARAMETRY.md)). |
| `Zizen` | číslo | 0–100 | — | Potřeba vody. |
| `Unava` | číslo | 0–100 | — | Únava; souvisí se spánkem / odpočinkem. |
| `Stres` | číslo | 0–100 | — | Tlak, neklid; u zvěře a nestvůr i **strach**. |
| `Stesti` | číslo | 0–100 | — | Celková pohoda. U zvěře nemusí být použité. |
| `Frustrace`, `Stud` | číslo | 0–100 | volitelné | Doplňkové stavy; nejsou povinné. |
| `Povaha` | enum / text | — | klidná, plašší, agresivní, … | Základní temperament bytosti. |
| `RysyPovahy` | seznam stupňů | 0–100 | svědomitost, pracovitost, agresivita, … | Jemnější kresba povahy. Hlavně u postavy / NPC; u zvířat stačí často `Povaha` a `Nebezpecnost`. Seznam rysů je otevřený. |
| `Vlohy` | seznam | — | — | Nadání k činnostem nebo atributům. Vazba na [Dovednosti](../Postava/Dovednosti_PARAMETRY.md) a [Atributy](../Postava/Atributy_PARAMETRY.md) (např. snazší růst dovednosti, sklon k atributu). |
| `Zrucnost` | stupeň / číslo? | — | návrh: odvozeno z [Obratnosti](../Postava/Atributy_PARAMETRY.md) | Šikovnost při práci rukama a jemných úkonech. **Návrh (t1169):** odvozuje se z atributu obratnost; zapadá mezi **odvozené hodnoty** z pěti atributů a tabulek ([Atributy](../Postava/Atributy_PARAMETRY.md)). Není to rozhodnutí, otázka zůstává otevřená. |
| `Statecnost` | stupeň / číslo? | — | — | Jak bytost snáší strach, boj a hrozbu. |
| `Vlastnosti` | seznam znaků | — | kladné i záporné | Pojmenované rysy s herním účinkem, viz níže. |

## Kladné a záporné vlastnosti (příklady, ne katalog)

Každá vlastnost má `Id`, název, znaménko (`kladna` / `zaporna`) a návrh účinku. Seznam je otevřený.

| `Id` | Znaménko | Návrh účinku |
|---|---|---|
| `pile` | kladná | rychlejší praxe dovednosti |
| `klid` | kladná | méně paniky, snazší práce se zvířaty |
| `lenost` | záporná | pomalejší práce a učení |
| `bojacnost` | záporná | dřív útěk, postih ke `Statecnost` |
| `tvrdohlavost` | záporná | hůř se nechává vést / ochočit |

Povaha je celkový temperament, `RysyPovahy` jsou její stupně (0–100), vlastnosti (`Vlastnosti`) jsou pojmenované znaky se znaménkem. Totéž nepsat dvakrát (plašší povaha a zvlášť „plachost“ jen tehdy, když má vlastnost jiný účinek).

Pořadí, v jakém bytost potřeby řeší, je u [NPC](../NPC/_PARAMETRY.md) rozepsané; u [živočichů](../Zivocichove/_PARAMETRY.md) a [nestvůr](../Nestvury/_PARAMETRY.md) platí zjednodušená verze podle druhu (t1180).

## Sladění s parametry živočichů

- `Povaha` je totéž, co u druhů dříve stálo jako `Temperament`. U příkladů druhů se sloupec čte jako `Povaha`.
- `Inteligence` druhu (hrubost `nizsi` / `stredni` / `vysoka`) zůstává u [Živočichů](../Zivocichove/_PARAMETRY.md) jako typická vlastnost **druhu**, ne jako atribut postavy. Atribut `inteligence` u postavy / NPC je jiná věc ([Atributy](../Postava/Atributy_PARAMETRY.md)).
- `Nebezpecnost` a `StadniChovani` zůstávají u druhu (užití, stádo), nejsou tímto blokem. Stádovost nese i [nebezpečnost skupiny](../Zivocichove/_PARAMETRY.md#stádovost-a-nebezpečnost-skupiny) (t1254).

## Vazby

- → [Výživa](Vyziva_PARAMETRY.md): jídlo mění `Hlad`; voda `Zizen`.
- → [Dovednosti](../Postava/Dovednosti_PARAMETRY.md), [Atributy](../Postava/Atributy_PARAMETRY.md): `Vlohy`; `Zrucnost` návrhově z obratnosti.
- → [Moduly](Moduly_PARAMETRY.md): stavy a rysy čtou a mění zapojené moduly (potřeby, rozhodování, …).
- → [Všímavost](Vsimavost_PARAMETRY.md): rozpis `vnimani`; stavy a povaha můžou postřeh později ovlivnit.
- → [Zivocichove](../Zivocichove/_PARAMETRY.md): výchozí povaha a potřeby druhu; ochočení může brát povahu a vlastnosti.
- → [Postava](../Postava/_PARAMETRY.md), [NPC](../NPC/_PARAMETRY.md), [Nestvury](../Nestvury/_PARAMETRY.md): instance bytosti. U NPC vstupují dlouho neuspokojené potřeby a povaha do [odchodu z vesnice](../NPC/_PARAMETRY.md#příchod-a-odchod-t1175).

## Otevřené otázky

1. **Částečně (t1178):** základní stavy a `RysyPovahy` mají stupnici **0–100**. Otevřené: význam krajů (0 vs. 100), prahy „kritický“, stupnice zručnosti a statečnosti, zda mají zvířata všechny stavy, nebo jen podmnožinu.
2. `Zrucnost`: **návrh (t1169) — odvozeno z Obratnosti**, ale zůstává otevřené (přesný převod, zda jde přepsat vlohou / vlastností). Obecně se ostatní hodnoty počítají z pěti atributů a tabulek ([Atributy](../Postava/Atributy_PARAMETRY.md)); tabulky a seznam veličin později.
3. **Částečně (t1178 / t1180):** základní sada je hlad, žízeň, únava, stres (strach), štěstí; volitelně frustrace a stud. Otevřené: zdraví jako samostatný stav, hygiena / zábava jako stav, nebo jen činnost v prioritách NPC.
4. Mají zvířata vlohy jen jako typ druhu, nebo i jedinec?
5. Jak se `RysyPovahy` slučují s `Povaha` a s `Vlastnostmi` (je povaha souhrn rysů, nebo samostatný štítek)?
