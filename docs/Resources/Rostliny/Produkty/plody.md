# Produkt: Plody

> Schéma: [_PARAMETRY.md](_PARAMETRY.md). Stav: **návrh**.

Obecný jedlý plod. Konkrétní jablka, bobule atd. mohou později být zvláštní `Id`, nebo jen vlastnost druhu rostliny.

## Parametry

| Parametr | Hodnota (návrh) |
|---|---|
| `Id` | `plody` |
| `Nazev` | plody |
| `JednotkaMnozstvi` | návrh: `kus` nebo `kg` |
| `Skladovatelne` | ano; trvanlivost není rozhodnutá |
| `Palivo` | ne |
| `ZdrojDruh` | podskupiny [Ovoce](../Ovoce/_PARAMETRY.md) a část [Kere](../Kere/_PARAMETRY.md) |
| `FazeMin` | typicky `Dospely` |

## Vazby

- **Zdroj:** sklizeň ovocného druhu nebo keře. Strom se typicky nekácí.
- **Nářadí:** návrh — ruce (`ruka`), případně žebřík u stromů (zařízení, ne nářadí).
- **Použití:** jídlo postavy a NPC; později kuchyně / spíž jako [Budovy](../../Budovy/_PARAMETRY.md).
- **Sázení:** část plodů může být sadba — není rozhodnuto (oddělit semeno?).

## Otevřené otázky

1. Obecné `plody`, nebo položka na druh (jablko, bobule)?
2. Spadá sklizená zelenina pod `plody`, nebo má vlastní produkt?
