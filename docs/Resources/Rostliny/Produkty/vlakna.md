# Produkt: Vlákna

> Schéma: [_PARAMETRY.md](_PARAMETRY.md). Stav: **návrh**. Není surovina.

Hlavní produkt [technických rostlin](../TechnickeRostliny/_PARAMETRY.md) (len, konopí). Některé keře by mohly dávat hrubé vlákno — není rozhodnuto.

## Parametry

| Parametr | Hodnota (návrh) |
|---|---|
| `Id` | `vlakna` |
| `Nazev` | vlákna |
| `JednotkaMnozstvi` | návrh: `kg` |
| `Skladovatelne` | ano |
| `Palivo` | ne (nebo jen odpad — neřešit v první verzi) |
| `ZdrojDruh` | len, konopí (druhy ještě nemají C# enum) |
| `FazeMin` | `Dospely` |

## Vazby

- **Zdroj:** sklizeň technické rostliny. U lnu a konopí historicky následuje máčení a vochlování — to by byla [Budova](../../Budovy/_PARAMETRY.md) nebo pracovní krok, ne nutně první verze.
- **Nářadí:** návrh — `srp` / ruce.
- **Použití:** [Vybaveni](../../Vybaveni/_PARAMETRY.md) (odev, batoh), provaz, plachtovina, později tětiva. Vstup receptů, ne nerostná surovina.
- **Vedlejší produkt:** semeno lnu / konopí (olej) — do první sady nedáváme.

## Otevřené otázky

1. Jedno `vlakna`, nebo `len` a `konopi` jako samostatné produkty?
2. Je zpracování (máčení) povinný krok, nebo z dospělé rostliny padne rovnou `vlakna`?
