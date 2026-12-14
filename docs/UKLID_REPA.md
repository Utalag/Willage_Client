# Úklid repa Willage_Client

Stav: balíky A a B provedené na větvi `uklid-repa` z `main` `f5a0167`
(2026-12-14). Přesuny balíku B jsou lokální commity po složkách, viz sekce
Balík B níže. `docs/sjednoceni/` a `.cursor/` zůstávají na místě.
Kořenový rozcestník je [../README.md](../README.md), indexy oblastí jsou
[../geo/README.md](../geo/README.md) a [../organismus/README.md](../organismus/README.md).

## Stav větve uklid-repa-main

Série 15 commitů balíků A a B je převedená na `main` `f5a0167` (větev `uklid-repa-main`). Mazání logů, pyc souborů a přesuny jsou v ní provedené plným gitem, takže se na vzdálenou větev přenesou i smazání. Poznámky o snapshot pushi níže se týkají starší větve `uklid-repa`. Po převodu byly opravené relativní cesty ke `sdilene/` ve studiích (z `geo/studie/<studie>/` jsou o tři úrovně výš), cesty z `godot-prototyp/` na přesunuté studie a rozbité odkazy v `devlog/` a `docs/Resources/`.

## Janova rozhodnutí k úklidu

- GEO a Organismus určitě zvlášť.
- Společná data pro všechny projekty zvlášť, v `sdilene/`.
- Studie zachovat. Jsou hlavně záznam toho, jaké možnosti se zkoušely a co přinesly.
- README upravit jako rozcestník.
- Kód v `cs/` se kvůli úklidu nepřesouvá, jen se na něj odkazuje.

## Cílová struktura

```text
geo/
  README.md       rozcestník GEO: co platí, kde co je
  studie/         přesunuté studie, každá s README a záznamem výsledku
  navrhy/         návrhy bez rozhodnutí
  rozhodnuti/     závazné kapitoly a PROP s výsledkem
  archiv/         uzavřené studie, staré plány, cizí podklady
organismus/
  README.md       rozcestník Organismu
  specifikace, plány řezů a diagramy přesunuté z docs/Resources/Organismus
sdilene/          společná data všech projektů
cs/               kód, nepřesouvá se
godot-prototyp/   hra a prototyp
docs/             ostatní dokumentace, která nepatří GEO ani Organismu
```

## Pravidla, co patří kam

- **GEO** je generování světa: geologie, terén, voda, eroze, klima. Studie,
  návrhy, rozhodnutí a archiv GEO patří do `geo/`. Kód generátoru zůstává
  v `cs/Willage.Gen` a odkazuje se z `geo/README.md`.
- **Organismus** je model živého organismu a simulace chování. Specifikace,
  plány řezů a diagramy patří do `organismus/`. Kód zůstává
  v `cs/Willage.Organism` a odkazuje se z `organismus/README.md`.
  Debug harness do repa nepatří, drží se jen lokálně.
- **Společná data** v `sdilene/` jsou data, která používá více projektů nebo
  oblastí, například tabulky vlastností vody materiálů a hornin. Patří sem jen
  data se známým vlastníkem a čtenáři. Data jedné studie nebo jedné oblasti
  patří k ní, ne do `sdilene/`. Návrh společných dat se označuje jako návrh
  v názvu souboru, dokud ho Jan neschválí jako platná data.
- **Studie** je experiment a záznam zkoušených možností. Každá studie má mít
  v README nebo PROP zapsáno: co se zkoušelo, jaké možnosti se srovnávaly,
  co to přineslo včetně negativních výsledků a co platí dál, případně odkaz
  na rozhodnutí, které z ní vzešlo, nebo poznámku, že se cesta opustila a proč.
  Snímky zůstávají u studie jako doklad. Logy běhů do gitu nepatří.
- **Návrh** je text bez rozhodnutí. Patří do `navrhy/` příslušné oblasti.
  Jakmile Jan rozhodne, výsledek se zapíše do rozhodnutí oblasti a návrh se
  označí jako rozhodnutý nebo přesune do archivu.
- **Rozhodnutí** je to, co Jan schválil a co platí pro kód. U GEO je to dnes
  `docs/sjednoceni/`, u Organismu `ROZHODNUTI.md` a specifikace modulů.
  Do závazných míst patří jen odsouhlasené věci.
- **Archiv** je uzavřené a jen pro dohledání: dokončené plány, staré studie,
  cizí podklady. Archiv se nemaže, jen se označí jako uzavřený.
- **Plány řezů** po dokončení a sloučení do `main` dostanou hlavičku uzavřeno.
  Zůstávají jako záznam rozhodnutí a auditu.
- **Provozní soubory** do gitu nepatří: logy, `__pycache__/`, buildy, videa.
  Hlídá to `.gitignore`. Snímky studií a prototypu v gitu zůstávají, jsou to
  doklady výsledků, dokud Jan nerozhodne jinak.

## Balík A, provedeno

- Kořenový `README.md` přepsaný jako rozcestník podle skutečného stavu repa.
- `geo/README.md` a `organismus/README.md` jako indexy bez přesunů.
- `.gitignore` rozšířený o logy, Python cache a provozní výstupy.
  Logy a pyc soubory odstraněné z gitu, v historii zůstávají.
  Pozor: push přes konektor neumí mazání souborů, viz poznámka níže.
- Uzavřené plány řezů 3, 4 a drobností 4B označené hlavičkou uzavřeno,
  plán řezu 5 označený jako dokončený a sloučený do `main` `f5a0167`.
- Tento dokument s pravidly a návrhem balíku B.

### Mazání a push

Konektor pro push posílá snímky vybraných souborů a neumí mazání. Smazání logů
a pyc souborů je proto v lokálním commitu na větvi `uklid-repa`, ale snapshot
push ho na vzdálenou větev nepřenese. Možnosti: Jan nebo druhý agent provede
mazání jinou cestou, například přímým push z plného klonu, nebo se mazání
odloží a v repu zůstanou jen pravidla `.gitignore`, která zastaví nové logy.
Do rozhodnutí platí, že vzdálené repo logy dál obsahuje.

## Balík B, provedeno lokálně

Jan 2026-12-14 nařídil v úklidu pokračovat. Přesuny jsou provedené lokálně
git mv, jeden commit na složku, s opravou relativních cest a záznamem
výsledku u každé studie. Kód v `cs/` se nepřesunul. `docs/sjednoceni/`
zůstává na místě a odkazuje se na něj, `.cursor/` také. Pozor: snapshot
push přes konektor přesuny a mazání nepřenese jako takové, na vzdálenou
větev se dostanou jen nové soubory na novém místě a staré místo zůstane.
Přesuny a mazání musí Jan nebo druhý agent provést přímým push z plného
klonu, jinak vzdálené repo obsahuje obě místa.

### Navržené přesuny

| Odkud | Kam | Poznámka |
| --- | --- | --- |
| `blueprint-studie/`, `lozika-studie/`, `skala-studie/`, `trava-studie/`, `voda-studie/`, `napojeni-studie/`, `tezba-studie/` | `geo/studie/` | Každá studie dostane do README záznam výsledku podle pravidel výše. Snímky jedou se studií. |
| `navrhy/` GEO návrhy a `tezba-studie/navrhy/` | `geo/navrhy/` | Duplicity `katalog-materialu.md` a `horniny-vlastnosti-tezba.md` sloučit do jednoho místa s poznámkou, která verze platila. Návrh učení organismu patří do `organismus/`, ne do GEO. |
| `docs/sjednoceni/` | `geo/rozhodnuti/` nebo nechat | Rozhodnutí Jana. Přesun mění 47 souborů s odkazy na starou cestu. |
| `External data/V1/` | `geo/archiv/external-data-v1/` | Přejmenování bez mezery, cizí podklad jasně oddělený od hry. |
| `gemini/podzemi-konzultace/` | `geo/archiv/` | Konzultace k podzemí patří ke GEO. |
| `docs/Resources/Organismus/` | `organismus/` | Specifikace, plány a diagramy. Zbytek `docs/Resources/` zůstává, není to Organismus. |
| `docs/navrhy/gpt/2026-12-05_organismus_revize.md` | `organismus/archiv/` | Stará revize organismu. |
| `sdilene/` | zůstává | Doplnit `sdilene/README.md` s vlastníkem a čtenáři tabulek. |

### Dopad na odkazy a skripty

Počty souborů, které dnes zmiňují starou cestu, zjištěné grepem 2026-12-14.
Jsou to horní odhady, část zmínek je v historických dokumentech, kde stará
cesta smí zůstat jako záznam.

- Studie: `blueprint-studie` 149 souborů, `voda-studie` 52, `lozika-studie` 27,
  `tezba-studie` 24, `trava-studie` 23, `napojeni-studie` 20, `skala-studie` 7.
- `docs/sjednoceni` 47 souborů, `sdilene` 47, `navrhy` 28, `devlog` 19,
  `docs/Resources/Organismus` 14, `gemini` 9, `External data` 1.
- Studie odkazují na společná data relativně, například `../sdilene/materialy_voda.json`.
  Po přesunu do `geo/studie/` se relativní cesta změní na `../../../sdilene/`,
  dotčené skripty a README se musí upravit v témže commitu jako přesun.
- Uvnitř studií a prototypu se používá `res://` cesty Godotu, ty přesun složky
  neovlivní, dokud se nemění vnitřní struktura projektu.
- Odkazy v `DENIK.md`, `devlog/` a reportech PROP jsou historický záznam.
  Nepřepisují se plošně, jen tam, kde slouží jako návod k dnešnímu stavu.

### Pořadí commitů balíku B

1. `sdilene/README.md` a pravidla společných dat, bez přesunu.
2. `organismus/`: přesun specifikace, plánů a diagramů, oprava odkazů
   v README a indexech, kontrola shody diagramů po přesunu.
3. Studie po jedné do `geo/studie/`, od největšího rizika odkazů po nejmenší:
   skala, napojeni, trava, tezba, lozika, voda, blueprint. U každé záznam
   výsledku do README a oprava relativních cest ke `sdilene/`.
4. Návrhy do `geo/navrhy/` a sloučení duplicit.
5. `External data` a `gemini` do `geo/archiv/`.
6. `docs/sjednoceni/` podle Janova rozhodnutí.
7. Závěrečná kontrola: grep starých cest, odkazy v README a indexech,
   testy organismu a generátoru, kontrola shody diagramů.

## Co zbývá rozhodnout Janovi

- Struktura `geo/`, `organismus/` a `sdilene/` podle tohoto návrhu, ano, nebo jiná.
- `docs/sjednoceni/` přesunout do `geo/rozhodnuti/`, nebo nechat a odkazovat.
- Mazání logů a pyc provést jinou cestou než snapshot push, nebo odložit.
- `.cursor/` v repu ponechat, nebo vyjmout.
- Snímky ponechat v gitu, nové zmenšovat, nebo přesunout do LFS či externího úložiště.
- `DENIK.md`, `TODO.md`, `kronika-a-predhistorie.md` a `teren-bloky-bunky.md`
  v kořeni ponechat, nebo přesunout do `docs/`.
- Větve: pravidlo větve nemazat platí dál, archivace tagem je samostatné rozhodnutí.
