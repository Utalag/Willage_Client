# Společný blok: Živá bytost

Stav: **kostra**, obecné. Tento soubor je **sdílený blok parametrů**, ne herní skupina. Dědí ho [Postava](../Postava/_PARAMETRY.md), [NPC](../NPC/_PARAMETRY.md), [Živočichové](../Zivocichove/_PARAMETRY.md) a [Nestvůry](../Nestvury/_PARAMETRY.md) (Jan t1167). Rostliny tento blok nemají.

Druh může nastavit výchozí hodnoty (typická povaha vlka). Konkrétní bytost (postava, vesničan, jedinec zvířete) je může přepsat nebo doplnit vlastnostmi.

Stupnice, přesné účinky a úplný seznam vlastností **doplnit později**.

## Parametry (návrh)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Hlad` | ? | — | sytý … hladový | Potřeba jídla. Klesá jídlem ([Výživa](Vyziva_PARAMETRY.md)). |
| Další potřeby | zástupný seznam | — | žízeň, spánek, únava, … | Zatím jen místo; detaily doplnit později. |
| `Povaha` | enum / text | — | klidná, plašší, agresivní, … | Základní temperament bytosti. |
| `Vlohy` | seznam | — | — | Nadání k činnostem nebo atributům. Vazba na [Dovednosti](../Postava/Dovednosti_PARAMETRY.md) a [Atributy](../Postava/Atributy_PARAMETRY.md) (např. snazší růst dovednosti, sklon k atributu). |
| `Zrucnost` | stupeň / číslo? | — | návrh: odvozeno z [Obratnosti](../Postava/Atributy_PARAMETRY.md) | Šikovnost při práci rukama a jemných úkonech. **Návrh (t1169):** odvozuje se z atributu obratnost; není to rozhodnutí, otázka zůstává otevřená. |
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

Povaha je celkový temperament, vlastnosti jsou jednotlivé rysy. Totéž nepsat dvakrát (plašší povaha a zvlášť „plachost“ jen tehdy, když má vlastnost jiný účinek).

## Sladění s parametry živočichů

- `Povaha` je totéž, co u druhů dříve stálo jako `Temperament`. U příkladů druhů se sloupec čte jako `Povaha`.
- `Inteligence` druhu (hrubost `nizsi` / `stredni` / `vysoka`) zůstává u [Živočichů](../Zivocichove/_PARAMETRY.md) jako typická vlastnost **druhu**, ne jako atribut postavy. Atribut `inteligence` u postavy / NPC je jiná věc ([Atributy](../Postava/Atributy_PARAMETRY.md)).
- `Nebezpecnost` a `StadniChovani` zůstávají u druhu (užití, stádo), nejsou tímto blokem.

## Vazby

- → [Výživa](Vyziva_PARAMETRY.md): jídlo snižuje `Hlad`.
- → [Dovednosti](../Postava/Dovednosti_PARAMETRY.md), [Atributy](../Postava/Atributy_PARAMETRY.md): `Vlohy`; `Zrucnost` návrhově z obratnosti.
- → [Zivocichove](../Zivocichove/_PARAMETRY.md): výchozí povaha a potřeby druhu; ochočení může brát povahu a vlastnosti.
- → [Postava](../Postava/_PARAMETRY.md), [NPC](../NPC/_PARAMETRY.md), [Nestvury](../Nestvury/_PARAMETRY.md): instance bytosti. U NPC vstupují dlouho neuspokojené potřeby a povaha do [odchodu z vesnice](../NPC/_PARAMETRY.md#příchod-a-odchod-t1175).

## Otevřené otázky

1. Stupnice hladu, zručnosti a statečnosti (slova, nebo číslo)?
2. `Zrucnost`: **návrh (t1169) — odvozeno z Obratnosti**, ale zůstává otevřené (přesný převod, zda jde přepsat vlohou / vlastností).
3. Které další potřeby vedle hladu opravdu budou (žízeň, spánek, …)?
4. Mají zvířata vlohy jen jako typ druhu, nebo i jedinec?
