# Produkt: Plody

> Schéma: [_PARAMETRY.md](_PARAMETRY.md). Stav: **návrh**.

Obecný jedlý plod. Konkrétní jablka, bobule atd. mohou později být zvláštní `Id`, nebo jen vlastnost druhu.

## Parametry

| Parametr | Hodnota (návrh) |
|---|---|
| `Id` | `plody` |
| `Nazev` | plody |
| `JednotkaMnozstvi` | návrh: `kus` nebo `kg` |
| `Skladovatelne` | ano; trvanlivost není rozhodnutá |
| `Palivo` | ne |
| `ZdrojDruh` | druhy se značkou `ovoce` — příklad: [jabloň domácí](../Krytosemenne/Dvoudlozne/Ruzovite/Jablon/JablonDomaci/_PARAMETRY.md); později i keře (zatím bez taxonu) |
| `FazeMin` | typicky `Dospely` |

## Vazby

- **Zdroj:** sklizeň druhu (strom typicky zůstává).
- **Nářadí:** návrh — ruce (`ruka`).
- **Použití:** jídlo postavy a NPC; později kuchyně / spíž jako [Budovy](../../Budovy/_PARAMETRY.md).
- **Sázení:** část plodů může být sadba — není rozhodnuto (oddělit semeno?).


## Výživa

Hodnoty nese druh, ne obecný produkt. Příklad: dužina [jabloně domácí](../Krytosemenne/Dvoudlozne/Ruzovite/Jablon/JablonDomaci/_PARAMETRY.md) 218 kJ / 100 g syrové se slupkou [1]. Schéma: [Spolecne/Vyziva_PARAMETRY.md](../../Spolecne/Vyziva_PARAMETRY.md).

## Otevřené otázky

1. Obecné `plody`, nebo položka na druh (jablko, bobule)?
2. Spadá sklizeň zeleniny (brukev zelná) pod `plody`, nebo má vlastní produkt?
