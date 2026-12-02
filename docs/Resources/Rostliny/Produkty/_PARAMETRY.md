# Produkty rostlin

Stav: **návrh**. Produkty vznikají sklizní nebo kácením rostlin. **Nejsou** položkami skupiny [Suroviny](../../Suroviny/_PARAMETRY.md).

## Parametry definice produktu

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Id` | string | — | `snake_case` | Stabilní identifikátor (`drevo`, `plody`, `zrno`, `vlakna`). |
| `Nazev` | string | — | — | Zobrazovaný název. |
| `JednotkaMnozstvi` | enum | — | návrh: `kus`, `kg` | Jak se počítá v inventáři a v receptu. |
| `Skladovatelne` | bool | — | ano | Zda vydrží ve skladu (trvanlivost plodů není rozhodnutá). |
| `Palivo` | bool | — | jen `drevo` v první sadě | Zda se dá spálit. |
| `ZdrojDruh` | seznam | — | `DruhVegetace` nebo Id druhu | Z které rostliny produkt padá. |
| `FazeMin` | `FazeRustu` | — | typicky `Dospely` | Od které fáze dává plný výnos. Sazenice typicky ne. |

## Vazby (společné)

- ← podskupina rostlin (výnos, fáze).
- ← [Nářadí](../../Naradi/_PARAMETRY.md): nástroj sklizně / kácení.
- → [Budovy](../../Budovy/_PARAMETRY.md): recept stavby nebo zpracování.
- → [Postava](../../Postava/_PARAMETRY.md) / [NPC](../../NPC/_PARAMETRY.md): inventář, jídlo, práce.
- → [Vybaveni](../../Vybaveni/_PARAMETRY.md) / [Naradi](../../Naradi/_PARAMETRY.md): vstupy (násada, tkanina).

## Položky první sady

| Id | Název | Soubor | Hlavní zdroj |
|---|---|---|---|
| `drevo` | dřevo | [drevo.md](drevo.md) | Stromy (`Listnac`, `Jehlicnan`) |
| `plody` | plody | [plody.md](plody.md) | Ovoce, část keřů |
| `zrno` | zrno | [zrno.md](zrno.md) | Obiloviny |
| `vlakna` | vlákna | [vlakna.md](vlakna.md) | Technické rostliny (len, konopí) |

## Otevřené otázky

1. Stačí čtyři obecné produkty, nebo dělit dřevo podle druhu (`drevo` z `Listnac` vs `Jehlicnan`), plody podle ovoce, vlákna na len a konopí?
2. Má zelenina vlastní produkt, nebo spadne pod `plody`?
3. Trvanlivost jídla (`plody`, `zrno`) v první verzi?
