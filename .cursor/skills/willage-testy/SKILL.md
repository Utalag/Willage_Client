---
name: willage-testy
description: Jak ve Willage_Client spustit C# testy a Godot headless testy a jak zacházet s otisky (goldeny). Použij před i po každé změně kódu v cs/ nebo godot-prototyp/ a při ověřování větve před sloučením.
---

# Willage – testy a otisky

## C# testy
```
dotnet run -c Release --project cs/Willage.Gen.Testy
dotnet run -c Release --project cs/Willage.Gen.Testy -- --jen=GEO2   # jen část
```
Plná sada musí skončit bez chyb. Test fronty G-4 `ZrusVse` je občas flaky (souběh): při **jediném** selhání spusť sadu znovu a poznamenej to do reportu; opakované selhání je skutečná chyba.

## Godot
Build: `dotnet build godot-prototyp/WillagePrototyp.csproj` (Godot spouští naposledy sestavenou assembly, takže nejdřív build).
Headless testy (`Godot_mono` = Godot 4.7.2 .NET):
```
Godot_mono --headless --path godot-prototyp res://nastroje/testy/JadroTest.tscn
Godot_mono --headless --path godot-prototyp res://nastroje/testy/NahledyTest.tscn
Godot_mono --headless --path godot-prototyp res://nastroje/testy/NahledyM4M6Test.tscn
```
Po změně scén nebo skriptů pusti všechny tři.

## Otisky (goldeny)
- Otisk je kontrolní součet výstupu generátoru pro dané seedy; chrání determinismus.
- Existující otisk se nesmí změnit bez výslovného souhlasu Jana. Když test hlásí rozdíl, nic nepřepisuj: zastav, popiš, co a proč se změnilo, a nech rozhodnout Jana.
- Nové otisky vznikají jen u nové funkce a Jan je schvaluje (seznam patří do PROP reportu).

## Před sloučením
Build + plná C# sada + tři Godot testy zelené, žádné GitHub Actions. Do `main` jen s Janovým souhlasem.
