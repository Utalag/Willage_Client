# Organismus

Rozcestník oblasti Organismus: obecný model živého organismu složeného
z modulů M01 až M20 a simulace jeho chování. Organismus se drží zvlášť od GEO.
Specifikace, plány a diagramy leží v této složce, kód zůstává v `cs/`.
Pravidla úklidu jsou v [../docs/UKLID_REPA.md](../docs/UKLID_REPA.md),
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

Platí:

- [Organismus.md](Organismus.md): rozcestník modelu, tři skupiny dat a seznam
  modulů M01 až M20.
- [../ecss/DATOVY_MODEL_ECSS.md](../ecss/DATOVY_MODEL_ECSS.md): datový model
  ECSS od základních hodnot po dopočítané, oddělená katalogová a herní data,
  kostra podle modulů M01 až M20, první část identita a fyzické tělo
  s objektovou anatomií, zbytek osnova k postupnému definování. Dokument
  vlastní ECSS, moduly jsou konzumenti exportovaného herního balíčku.
- [KONCEPT_ORGANISMU.md](KONCEPT_ORGANISMU.md): průřezový koncept, přechody
  workflow a záznamy odchylek DEV.
- [ROZHODNUTI.md](ROZHODNUTI.md): Janova rozhodnutí.
- [ZASADY_API.md](ZASADY_API.md): závazné zásady API, včetně vyjmenovaného
  veřejného povrchu.
- [Spolecne.md](Spolecne.md) a [Principy_ze_simulace.md](Principy_ze_simulace.md):
  společné části a principy.
- Složky modulů `M01_identita` až `M20_chov` v této složce, každá s popisem
  oblasti a `CHECKLIST.md`.
- [diagramy](diagramy): Mermaid grafy workflow, generátor a kontrola shody.
  Generované `.mmd` se needitují ručně. Kontrola:
  `python3 organismus/diagramy/kontrola_shody.py`.

## Plány řezů M06

Plány leží v [M06_rozhodovani_cinnosti](M06_rozhodovani_cinnosti) vedle
specifikace modulu. Řezy 1 až 5 jsou dokončené a sloučené do `main`:

- Řez 3, krok workflow a strana jelena:
  [PLAN_M06_REZ3.md](M06_rozhodovani_cinnosti/PLAN_M06_REZ3.md), uzavřeno.
- Řez 4, lov osamělého vlka:
  [PLAN_M06_REZ4.md](M06_rozhodovani_cinnosti/PLAN_M06_REZ4.md), uzavřeno.
- Drobnosti po řezu 4B:
  [PLAN_M06_DROBNOSTI_4B.md](M06_rozhodovani_cinnosti/PLAN_M06_DROBNOSTI_4B.md), uzavřeno.
- Řez 5, krmení a mrtvola:
  [PLAN_M06_REZ5.md](M06_rozhodovani_cinnosti/PLAN_M06_REZ5.md),
  dokončeno a sloučeno do `main` commitem `f5a0167`, schváleno Janem 2026-12-14.

Plány po dokončených řezech zůstávají jako záznam rozhodnutí a auditu, nejsou
to pokyny k další práci. Další krok určuje Jan.

## Archiv a související

- [archiv/2026-12-05_organismus_revize.md](archiv/2026-12-05_organismus_revize.md):
  starší revize organismu, uzavřená.
- [../docs/Resources](../docs/Resources): herní obsah jako data, skupiny a vazby.
  Organismus je vlastní oblast, zbytek Resources není jeho součást. Odkazy
  specifikace do `docs/Resources/Spolecne/` a dalších oblastí zůstávají.
- [navrhy/koncept-uceni-a-predavani-znalosti.md](navrhy/koncept-uceni-a-predavani-znalosti.md):
  koncept učení a předávání znalostí, návrh bez rozhodnutí v repu.
