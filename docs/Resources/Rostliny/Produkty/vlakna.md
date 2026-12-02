# Produkt: Vlákna

> Schéma: [_PARAMETRY.md](_PARAMETRY.md). Stav: **návrh**. Není surovina.

Hlavní produkt druhů se značkou `technicka`. Výchozí produkt čeledi [Lnovité](../Krytosemenne/Dvoudlozne/Lnovite/_PARAMETRY.md). Konopí do lnovitých nepatří; až bude ve hře, bude mít vlastní čeleď a může sdílet tento produkt.

## Parametry

| Parametr | Hodnota (návrh) |
|---|---|
| `Id` | `vlakna` |
| `Nazev` | vlákna |
| `JednotkaMnozstvi` | návrh: `kg` |
| `Skladovatelne` | ano |
| `Palivo` | ne (nebo jen odpad — neřešit v první verzi) |
| `ZdrojDruh` | příklad: [len setý](../Krytosemenne/Dvoudlozne/Lnovite/Len/LenSety/_PARAMETRY.md) |
| `FazeMin` | `Dospely` |

## Vazby

- **Zdroj:** sklizeň technického druhu. U lnu historicky následuje máčení a vochlování — to by byla [Budova](../../Budovy/_PARAMETRY.md) nebo pracovní krok, ne nutně první verze.
- **Nářadí:** návrh — `srp` / ruce.
- **Použití:** [Vybaveni](../../Vybaveni/_PARAMETRY.md) (odev, batoh), provaz, plachtovina, později tětiva. Vstup receptů, ne nerostná surovina.
- **Vedlejší produkt:** semeno lnu (olej) — do první sady nedáváme.

## Otevřené otázky

1. Jedno `vlakna`, nebo `len` a později konopí jako samostatné produkty?
2. Je zpracování (máčení) povinný krok, nebo z dospělé rostliny padne rovnou `vlakna`?
