# Organismus

Index oblasti Organismus: obecný model živého organismu složeného z modulů
M01 až M20 a simulace jeho chování. Organismus se drží zvlášť od GEO. Tento
soubor je zatím jen index bez přesunů, říká, kde co leží dnes a kam se to
přesune při úklidu. Návrh přesunů je v [../docs/UKLID_REPA.md](../docs/UKLID_REPA.md),
kořenový rozcestník je [../README.md](../README.md).

## Kód

Kód se nepřesouvá, zůstává v `cs/`:

- [../cs/Willage.Organism](../cs/Willage.Organism): model organismu, moduly,
  rozhodování, činnosti, potřeby, výživa, vnímání a pohyb.
- [../cs/Willage.Organism.Tests](../cs/Willage.Organism.Tests): testy a scénáře,
  běh `dotnet run -c Release --project cs/Willage.Organism.Tests`.
- Debug harness organismu do repa nepatří, drží se jen lokálně a není součástí
  veřejného API.

## Specifikace

Dnes leží v [../docs/Resources/Organismus](../docs/Resources/Organismus),
při úklidu se přesune do `organismus/`. Platí:

- [Organismus.md](../docs/Resources/Organismus/Organismus.md): rozcestník modelu,
  tři skupiny dat a seznam modulů M01 až M20.
- [KONCEPT_ORGANISMU.md](../docs/Resources/Organismus/KONCEPT_ORGANISMU.md):
  průřezový koncept, přechody workflow a záznamy odchylek DEV.
- [ROZHODNUTI.md](../docs/Resources/Organismus/ROZHODNUTI.md): Janova rozhodnutí.
- [ZASADY_API.md](../docs/Resources/Organismus/ZASADY_API.md): závazné zásady API,
  včetně vyjmenovaného veřejného povrchu.
- [Spolecne.md](../docs/Resources/Organismus/Spolecne.md) a
  [Principy_ze_simulace.md](../docs/Resources/Organismus/Principy_ze_simulace.md):
  společné části a principy.
- Složky modulů `M01_identita` až `M20_chov` ve stejné složce, každá s popisem
  oblasti a `CHECKLIST.md`.
- [diagramy](../docs/Resources/Organismus/diagramy): Mermaid grafy workflow,
  generátor a kontrola shody. Generované `.mmd` se needitují ručně.

## Plány řezů M06

Plány leží v [M06_rozhodovani_cinnosti](../docs/Resources/Organismus/M06_rozhodovani_cinnosti)
vedle specifikace modulu. Řezy 1 až 5 jsou dokončené a sloučené do `main`:

- Řez 3, krok workflow a strana jelena:
  [PLAN_M06_REZ3.md](../docs/Resources/Organismus/M06_rozhodovani_cinnosti/PLAN_M06_REZ3.md), uzavřeno.
- Řez 4, lov osamělého vlka:
  [PLAN_M06_REZ4.md](../docs/Resources/Organismus/M06_rozhodovani_cinnosti/PLAN_M06_REZ4.md), uzavřeno.
- Drobnosti po řezu 4B:
  [PLAN_M06_DROBNOSTI_4B.md](../docs/Resources/Organismus/M06_rozhodovani_cinnosti/PLAN_M06_DROBNOSTI_4B.md), uzavřeno.
- Řez 5, krmení a mrtvola:
  [PLAN_M06_REZ5.md](../docs/Resources/Organismus/M06_rozhodovani_cinnosti/PLAN_M06_REZ5.md),
  dokončeno a sloučeno do `main` commitem `f5a0167`, schváleno Janem 2026-12-14.

Plány po dokončených řezech zůstávají jako záznam rozhodnutí a auditu, nejsou
to pokyny k další práci. Další krok určuje Jan.

## Související

- [../docs/Resources](../docs/Resources): herní obsah jako data, skupiny a vazby.
  Organismus je jedna z oblastí, zbytek Resources není jeho součást.
- [../navrhy/koncept-uceni-a-predavani-znalosti.md](../navrhy/koncept-uceni-a-predavani-znalosti.md):
  koncept učení a předávání znalostí, návrh bez rozhodnutí v repu.
- [../docs/navrhy/gpt/2026-12-05_organismus_revize.md](../docs/navrhy/gpt/2026-12-05_organismus_revize.md):
  starší revize organismu, archiv.
