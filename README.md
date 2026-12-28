# Willage_Client

Klient a prototypy hry Willage (kawaii 3D hra, Godot 4.7.2 .NET, Compatibility renderer).
Server je samostatné repo `Utalag/Willage_Dev` (.NET 10), v tomto repu není.

Tento README je rozcestník. Říká, kde co leží, co platí a jak je repo
po úklidu zorganizované. Podrobný návrh úklidu a pravidla, co patří kam, jsou v
[docs/UKLID_REPA.md](docs/UKLID_REPA.md). Instrukce pro agenty jsou v [AGENTS.md](AGENTS.md).

## Hlavní oblasti: GEO, Organismus a ECSS

GEO, Organismus a ECSS jsou samostatné oblasti a drží se zvlášť. Společná data pro
všechny projekty mají vlastní místo.

### GEO

Generování světa: geologie, terén, voda, eroze, klima a studie, které ověřovaly
jednotlivé možnosti. Index oblasti je [geo/README.md](geo/README.md).

- Kód: [cs/Willage.Gen](cs/Willage.Gen), [cs/Willage.Gen.Api](cs/Willage.Gen.Api),
  [cs/Willage.Gen.Nastroje](cs/Willage.Gen.Nastroje), testy [cs/Willage.Gen.Testy](cs/Willage.Gen.Testy).
- Studie v [geo/studie](geo/studie): [blueprint-studie](geo/studie/blueprint-studie), [lozika-studie](geo/studie/lozika-studie),
  [skala-studie](geo/studie/skala-studie), [trava-studie](geo/studie/trava-studie), [voda-studie](geo/studie/voda-studie),
  [napojeni-studie](geo/studie/napojeni-studie), [tezba-studie](geo/studie/tezba-studie).
  Studie jsou záznam toho, jaké možnosti se zkoušely a co přinesly. Zachovávají se.
- Závazný plán generování: [docs/sjednoceni](docs/sjednoceni) včetně reportů PROP
  v [docs/sjednoceni/reporty](docs/sjednoceni/reporty). Do `docs/sjednoceni/` patří
  jen odsouhlasené věci.
- Návrhy bez rozhodnutí: [geo/navrhy](geo/navrhy).
- Archiv a cizí podklady: [geo/archiv](geo/archiv). Cizí projekt V1 není součást hry.

### Organismus

Obecný model živého organismu složeného z modulů M01 až M20 a jeho simulace
chování. Index oblasti je [organismus/README.md](organismus/README.md).

- Kód: [cs/Willage.Organism](cs/Willage.Organism), testy [cs/Willage.Organism.Tests](cs/Willage.Organism.Tests).
- Specifikace a moduly: [organismus](organismus),
  rozcestník [Organismus.md](organismus/Organismus.md),
  koncept [KONCEPT_ORGANISMU.md](organismus/KONCEPT_ORGANISMU.md),
  rozhodnutí [ROZHODNUTI.md](organismus/ROZHODNUTI.md),
  zásady API [ZASADY_API.md](organismus/ZASADY_API.md),
  diagramy [diagramy](organismus/diagramy).
- Plány řezů M06: [M06_rozhodovani_cinnosti](organismus/M06_rozhodovani_cinnosti).
  Řezy 1 až 5 jsou dokončené a sloučené do `main`, plány zůstávají jako záznam.
- Debug harness organismu do repa nepatří, drží se jen lokálně.

### ECSS

Samostatný projekt pro konfiguraci organismů: převodník, který hodnoty
organismu univerzálně oskóruje na škálách 0 až 1000 a transformuje je do
hodnot pro Willage nebo jiný systém. Index oblasti je
[ecss/README.md](ecss/README.md).

- Ucelený koncept: [ecss/KONCEPT_ECSS_UCELENY.md](ecss/KONCEPT_ECSS_UCELENY.md). Je to jediný zdroj pravdy koncepce [UK-08].
- Plán prvního řezu: [ecss/PLAN_ECSS_REZ1.md](ecss/PLAN_ECSS_REZ1.md).
  Fáze 1A je implementovaná: jádro převodníku v `cs/Willage.Ecss`,
  testy v `cs/Willage.Ecss.Tests`, model v `ecss/model/` a katalog
  pěti entit v `ecss/katalog/`. Fáze 1B je také implementovaná:
  adaptér do Organismu, evidované odchylky a generátor presetů do
  testovacího projektu Organismu a přehledu škál v
  `cs/Willage.Ecss.Willage`.

### Společná data

[sdilene](sdilene) drží data společná pro více projektů, dnes tabulky vlastností
vody materiálů a hornin (`materialy_voda.json`, `horniny_voda.json`,
`materialy_voda_navrh.json`). Pravidla pro společná data jsou v
[docs/UKLID_REPA.md](docs/UKLID_REPA.md). Herní obsah jako data popisuje
[docs/Resources](docs/Resources), zdroje a citace [docs/Resources/ZDROJE.md](docs/Resources/ZDROJE.md).

## Hra a prototyp

- [godot-prototyp](godot-prototyp): hlavní Godot prototyp ostrova, scény z uzlů
  viditelných v editoru a krátké skripty. Build: `dotnet build godot-prototyp/WillagePrototyp.csproj`.
- Videa (`*.mp4`) a buildy v repu nejsou kvůli velikosti.

## Dokumentace a záznamy

- [DENIK.md](DENIK.md): vývojový deník směrů, použité, zamítnuté a návrhy optimalizací.
- [TODO.md](TODO.md): otevřené úkoly.
- [devlog](devlog): vývojový deník v delší podobě, rozcestník [devlog/index.md](devlog/index.md).
- [kronika-a-predhistorie.md](kronika-a-predhistorie.md) a
  [teren-bloky-bunky.md](teren-bloky-bunky.md): historické a terénní poznámky v kořeni.
- [.cursor](.cursor): nastavení a skills nástroje Cursor, nejsou součástí hry.

## Cílová struktura úklidu

Úklid balíků A a B proběhl na větvi `uklid-repa`. Struktura:

- `geo/` pro studie, návrhy, rozhodnutí a archiv GEO, s rozcestníkem `geo/README.md`.
- `organismus/` pro specifikaci, plány a diagramy organismu, s rozcestníkem `organismus/README.md`.
- `ecss/` pro převodník konfigurace organismů, s rozcestníkem `ecss/README.md`.
- `sdilene/` pro společná data všech projektů, s pravidly v [docs/UKLID_REPA.md](docs/UKLID_REPA.md).
- Kód v `cs/` se nepřesouvá, jen se na něj odkazuje z rozcestníků oblastí.

Provedené přesuny a zbývající rozhodnutí popisuje
[docs/UKLID_REPA.md](docs/UKLID_REPA.md). `docs/sjednoceni/` zůstává na místě,
dokud Jan nerozhodne o přesunu do `geo/rozhodnuti/`.

## Pravidla stručně

- Produktová rozhodnutí dělá Jan. Jedna větev na krok, malé commity, větve se nemažou.
  Do `main` jen se souhlasem Jana. Žádné CI, vše se ověřuje lokálně.
- PROP před experimentem, výsledky včetně negativních zapsat do něj.
  Otisky a goldeny se nemění bez Janova souhlasu.
- Nový kód v C#, žádný monolit. Offline nástroje na assety smí být v Pythonu.
  Kód a názvy typů anglicky, popisy a XML dokumentace česky.
- Studie je záznam zkoušených možností: každá má mít zapsáno, co se zkoušelo,
  co přinesla a co platí dál. Podrobnosti v [docs/UKLID_REPA.md](docs/UKLID_REPA.md).
