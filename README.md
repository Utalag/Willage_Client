# Willage_Client

Klient a prototypy hry Willage (kawaii 3D hra, Godot 4.7.2 .NET, Compatibility renderer).
Server je samostatné repo `Utalag/Willage_Dev` (.NET 10), v tomto repu není.

Tento README je rozcestník. Říká, kde co leží dnes, co platí a kam se věci přesunou
při úklidu repa. Podrobný návrh úklidu a pravidla, co patří kam, jsou v
[docs/UKLID_REPA.md](docs/UKLID_REPA.md). Instrukce pro agenty jsou v [AGENTS.md](AGENTS.md).

## Dvě hlavní oblasti: GEO a Organismus

GEO a Organismus jsou dvě samostatné oblasti a drží se zvlášť. Společná data pro
všechny projekty mají vlastní místo.

### GEO

Generování světa: geologie, terén, voda, eroze, klima a studie, které ověřovaly
jednotlivé možnosti. Index oblasti je [geo/README.md](geo/README.md).

- Kód: [cs/Willage.Gen](cs/Willage.Gen), [cs/Willage.Gen.Api](cs/Willage.Gen.Api),
  [cs/Willage.Gen.Nastroje](cs/Willage.Gen.Nastroje), testy [cs/Willage.Gen.Testy](cs/Willage.Gen.Testy).
- Studie v kořeni repa: [blueprint-studie](blueprint-studie), [lozika-studie](lozika-studie),
  [skala-studie](skala-studie), [trava-studie](trava-studie), [voda-studie](voda-studie),
  [napojeni-studie](napojeni-studie), [tezba-studie](tezba-studie).
  Studie jsou záznam toho, jaké možnosti se zkoušely a co přinesly. Zachovávají se.
- Závazný plán generování: [docs/sjednoceni](docs/sjednoceni) včetně reportů PROP
  v [docs/sjednoceni/reporty](docs/sjednoceni/reporty). Do `docs/sjednoceni/` patří
  jen odsouhlasené věci.
- Návrhy bez rozhodnutí: [navrhy](navrhy) a [tezba-studie/navrhy](tezba-studie/navrhy).
- Cizí podklad: [External data/V1](External%20data/V1). Není to součást hry.

### Organismus

Obecný model živého organismu složeného z modulů M01 až M20 a jeho simulace
chování. Index oblasti je [organismus/README.md](organismus/README.md).

- Kód: [cs/Willage.Organism](cs/Willage.Organism), testy [cs/Willage.Organism.Tests](cs/Willage.Organism.Tests).
- Specifikace a moduly: [docs/Resources/Organismus](docs/Resources/Organismus),
  rozcestník [Organismus.md](docs/Resources/Organismus/Organismus.md),
  koncept [KONCEPT_ORGANISMU.md](docs/Resources/Organismus/KONCEPT_ORGANISMU.md),
  rozhodnutí [ROZHODNUTI.md](docs/Resources/Organismus/ROZHODNUTI.md),
  zásady API [ZASADY_API.md](docs/Resources/Organismus/ZASADY_API.md),
  diagramy [diagramy](docs/Resources/Organismus/diagramy).
- Plány řezů M06: [M06_rozhodovani_cinnosti](docs/Resources/Organismus/M06_rozhodovani_cinnosti).
  Řezy 1 až 5 jsou dokončené a sloučené do `main`, plány zůstávají jako záznam.
- Debug harness organismu do repa nepatří, drží se jen lokálně.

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
- [docs/navrhy](docs/navrhy): návrhy mimo GEO a Organismus.
- [gemini](gemini): konzultace, dnes [gemini/podzemi-konzultace](gemini/podzemi-konzultace).
- [.cursor](.cursor): nastavení a skills nástroje Cursor, nejsou součástí hry.

## Cílová struktura úklidu

Úklid probíhá po balících, přesuny zatím neproběhly. Cíl:

- `geo/` pro studie, návrhy, rozhodnutí a archiv GEO, s rozcestníkem `geo/README.md`.
- `organismus/` pro specifikaci, plány a diagramy organismu, s rozcestníkem `organismus/README.md`.
- `sdilene/` pro společná data všech projektů, s pravidly v [docs/UKLID_REPA.md](docs/UKLID_REPA.md).
- Kód v `cs/` se nepřesouvá, jen se na něj odkazuje z rozcestníků oblastí.

Návrh přesunů, jejich pořadí a dopad na odkazy popisuje
[docs/UKLID_REPA.md](docs/UKLID_REPA.md). Dokud Jan přesuny neschválí, platí
dnešní umístění popsané výše.

## Pravidla stručně

- Produktová rozhodnutí dělá Jan. Jedna větev na krok, malé commity, větve se nemažou.
  Do `main` jen se souhlasem Jana. Žádné CI, vše se ověřuje lokálně.
- PROP před experimentem, výsledky včetně negativních zapsat do něj.
  Otisky a goldeny se nemění bez Janova souhlasu.
- Nový kód v C#, žádný monolit. Offline nástroje na assety smí být v Pythonu.
  Kód a názvy typů anglicky, popisy a XML dokumentace česky.
- Studie je záznam zkoušených možností: každá má mít zapsáno, co se zkoušelo,
  co přinesla a co platí dál. Podrobnosti v [docs/UKLID_REPA.md](docs/UKLID_REPA.md).
