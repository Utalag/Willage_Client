# Produkt: Zrno

> Schéma: [_PARAMETRY.md](_PARAMETRY.md). Stav: **návrh**.

Sklizeň druhů se značkou `obilovina`. Výchozí produkt čeledi [Lipnicovité](../Krytosemenne/Jednodlozne/Lipnicovite/_PARAMETRY.md). V kódu obiloviny zatím nejsou.

## Parametry

| Parametr | Hodnota (návrh) |
|---|---|
| `Id` | `zrno` |
| `Nazev` | zrno |
| `JednotkaMnozstvi` | návrh: `kg` |
| `Skladovatelne` | ano (stodola) |
| `Palivo` | ne |
| `ZdrojDruh` | příklad: [pšenice setá](../Krytosemenne/Jednodlozne/Lipnicovite/Psenice/PseniceSeta/_PARAMETRY.md) |
| `FazeMin` | `Dospely` (zralé pole) |

## Vazby

- **Zdroj:** sklizeň pole druhu s `UzitkovaKategorie = obilovina`.
- **Nářadí:** návrh — `srp` nebo kosa; setí motykou / rukou.
- **Budovy:** stodola (sklad), později mlýn (název zařízení oddělit od `mlyn` ve studii těžby?).
- **Použití:** jídlo, osivo zpět na pole, později krmivo, pokud budou zvířata.
- **Prostředí / suroviny:** záhon může chtít `hlina` a zálivku `voda` — není rozhodnuto.


## Výživa

Příklad: zrno [pšenice seté](../Krytosemenne/Jednodlozne/Lipnicovite/Psenice/PseniceSeta/_PARAMETRY.md) 1368 kJ / 100 g suchého zrna [3]. Schéma: [Spolecne/Vyziva_PARAMETRY.md](../../Spolecne/Vyziva_PARAMETRY.md).

## Otevřené otázky

1. Jedno `zrno`, nebo pšenice / ječmen / žito zvlášť?
2. Kolik fází pole potřebuje nad `Sazenice` / `Mlady` / `Dospely`?
