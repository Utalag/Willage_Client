# Produkt: Zrno

> Schéma: [_PARAMETRY.md](_PARAMETRY.md). Stav: **návrh**.

Sklizeň [obilovin](../Obiloviny/_PARAMETRY.md). V kódu obiloviny zatím nejsou.

## Parametry

| Parametr | Hodnota (návrh) |
|---|---|
| `Id` | `zrno` |
| `Nazev` | zrno |
| `JednotkaMnozstvi` | návrh: `kg` |
| `Skladovatelne` | ano (stodola) |
| `Palivo` | ne |
| `ZdrojDruh` | druhy podskupiny Obiloviny |
| `FazeMin` | `Dospely` (zralé pole) |

## Vazby

- **Zdroj:** sklizeň pole / záhonu obilovin.
- **Nářadí:** návrh — `srp` nebo kosy; setí motykou / rukou.
- **Budovy:** stodola (sklad), později mlýn (`mlyn` ve studii těžby je spíš na nerosty — nazývat jinak?).
- **Použití:** jídlo, osivo zpět na pole, později krmivo, pokud budou zvířata.
- **Prostředí / suroviny:** záhon může chtít `hlina` a zálivku `voda` — není rozhodnuto.

## Otevřené otázky

1. Jedno `zrno`, nebo pšenice / ječmen / žito zvlášť?
2. Kolik fází pole potřebuje nad `Sazenice` / `Mlady` / `Dospely`?
