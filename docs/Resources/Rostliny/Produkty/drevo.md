# Produkt: Dřevo

> Schéma: [_PARAMETRY.md](_PARAMETRY.md). Stav: **návrh**. Není surovina.

V katalogu těžby je dřevo zmíněné jako vnější vstup (ne z hornin) u milíře a jako palivo. Herní `Id` `drevo` tady zavádíme nově.

## Parametry

| Parametr | Hodnota (návrh) |
|---|---|
| `Id` | `drevo` |
| `Nazev` | dřevo |
| `JednotkaMnozstvi` | návrh: `kus` nebo m³ |
| `Skladovatelne` | ano |
| `Palivo` | ano |
| `ZdrojDruh` | druhy se značkou `strom` — příklady: [dub letní](../Krytosemenne/Dvoudlozne/Bukovite/Dub/DubLetni/_PARAMETRY.md) (`Listnac`), [smrk ztepilý](../Nahosemenne/Jehlicnany/Borovicovite/Smrk/SmrkZtepily/_PARAMETRY.md) (`Jehlicnan`); výchozí produkt čeledí Bukovité a Borovicovité |
| `FazeMin` | `Mlady` malý výnos, `Dospely` plný; `Sazenice` typicky ne |

## Vazby

- **Zdroj:** kácení druhu se značkou `strom`. Výnos by měl růst s `Faze` a `Meritko` — čísla nejsou rozhodnutá.
- **Nářadí:** typ `sekera` (návrh). V kódu sekera není.
- **Stavby:** hlavní stavební vstup dřevěných budov a krovů, násady, palisáda.
- **Výroba nářadí:** násada (spolu s kamenem nebo kovem).
- **Zpracování:** milíř (`milir` ve studii těžby) → dřevěné uhlí (produkt nebo pozdější položka, ne surovina z horniny).
- **NPC:** práce dřevorubce, palivo v domácnosti.

## Otevřené otázky

1. Jedno `drevo`, nebo listnaté / jehličnaté zvlášť (bukovité vs borovicovité)?
2. Zůstane pařez / znovu růst, nebo strom po kácení zmizí (v objektové vrstvě sjednocení se ukládá jen změna vůči seedu)?
