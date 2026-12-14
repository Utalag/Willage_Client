# Willage_Client – instrukce pro agenty

Komunikace s Janem česky, stručně. Produktová rozhodnutí dělá Jan. Report končí návrhem dalších kroků.

## Projekt
Willage je kawaii 3D hra v Godotu 4.7.2 .NET (mono). Klient je tento repozitář; server je `Utalag/Willage_Dev` (.NET 10), klient pinuje VPMG na konkrétní commit Dev.
- `cs/` – C# projekty net9.0: `Willage.Gen`, `Willage.Gen.Api`, `Willage.Gen.Nastroje`, `Willage.Gen.Testy`, `Willage.Organism` (model organismu), `Willage.Organism.Tests`
- `godot-prototyp/` – Godot projekt (scény z uzlů viditelných v editoru, krátké skripty)
- `geo/` – generování světa: `studie/` (záznam zkoušených možností a výsledků), `navrhy/`, `archiv/`; kód v `cs/Willage.Gen*`
- `organismus/` – specifikace, plány a diagramy organismu; kód v `cs/Willage.Organism`
- `sdilene/` – společná data všech projektů, pravidla v `sdilene/README.md`
- `docs/sjednoceni/` – závazný plán; `reporty/` obsahuje PROP (`*-prop.md`)
- `docs/Resources/` – herní obsah jako data, principy, `ZDROJE.md` s číslovanými citacemi [n]; organismus je zvlášť v `organismus/`
- `DENIK.md` (deník směrů), `TODO.md`

## Příkazy
- Build: `dotnet build godot-prototyp/WillagePrototyp.csproj`
- Testy C#: `dotnet run -c Release --project cs/Willage.Gen.Testy` (filtr: `-- --jen=GEO2`)
- Godot headless: `Godot_mono --headless --path godot-prototyp res://nastroje/testy/JadroTest.tscn` (a `NahledyTest`, `NahledyM4M6Test`)
- Testy organismu: `dotnet run -c Release --project cs/Willage.Organism.Tests`
- Test G-4 `ZrusVse` je občas flaky; při jediném selhání spusť znovu. Podrobnosti: skill `willage-testy`.

## Pravidla
- Žádné GitHub Actions ani CI, vše se ověřuje lokálně.
- Nejdřív prozkoumej existující kód a znovu ho použij.
- PROP před experimentem a výsledky (i negativní) zapsat do něj. Postup: skill `willage-prop`.
- Otisky a goldeny se nesmí změnit bez Janova souhlasu.
- Jedna větev na krok, malé commity, větve nemazat. Do `main` jen se souhlasem Jana.
- Do `docs/sjednoceni/` jen odsouhlasené věci.
- Nový kód v C#, žádný monolit. Offline nástroje na assety smí být v Pythonu.
- Tokeny nikdy nevypisovat ani neukládat do git configu.
- Kód (identifikátory, názvy typů a členů) je anglicky; popisy a XML dokumentace (`/// <summary>`) česky. Hlášení výjimek a uživatelské texty smí zůstat česky. Id modulů z dokumentace (`potreby`, `identita`) jsou data, nepřekládají se.
- Veřejné rozhraní modulu organismu (např. `IIdentity`) musí dědit z `IOrganismModule`; jen tak `OrganismFacade.Compose` pozná, že ho implementují dva moduly (`ComposeError.AmbiguousInterface`), a `Find<T>` nemůže být za běhu nejednoznačné.
