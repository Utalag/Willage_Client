# GEO

Index oblasti GEO: generování světa, geologie, terén, voda, eroze a klima.
GEO se drží zvlášť od Organismu. Tento soubor je zatím jen index bez přesunů,
říká, kde co leží dnes a kam se to přesune při úklidu. Návrh přesunů je v
[../docs/UKLID_REPA.md](../docs/UKLID_REPA.md), kořenový rozcestník je
[../README.md](../README.md).

## Kód

Kód se nepřesouvá, zůstává v `cs/`:

- [../cs/Willage.Gen](../cs/Willage.Gen): generátor, složky Geologie, Geo2, Eroze,
  Klima, Voda, Planeta, Pipeline a další.
- [../cs/Willage.Gen.Api](../cs/Willage.Gen.Api): API generátoru.
- [../cs/Willage.Gen.Nastroje](../cs/Willage.Gen.Nastroje): offline nástroje.
- [../cs/Willage.Gen.Testy](../cs/Willage.Gen.Testy): testy, běh
  `dotnet run -c Release --project cs/Willage.Gen.Testy`.

## Studie

Studie jsou záznam toho, jaké možnosti se zkoušely a co přinesly. Zachovávají se,
včetně snímků a negativních výsledků. Dnes leží v kořeni repa, při úklidu se
přesunou do `geo/studie/`. Každá studie má vlastní README a zdroje v `ZDROJE.md`,
některé i PROP s cílem, hypotézou a výsledky.

| Studie | Co zkoumala | Stav a co platí |
| --- | --- | --- |
| [../blueprint-studie](../blueprint-studie) | Vkládání bloku jako blueprintu, tvar povrchu, pokračování vrstev podle sousedů, minerály v přesných počtech, voda a eroze. Největší studie, PROP v [../blueprint-studie/PROP.md](../blueprint-studie/PROP.md). | Aktivní zdroj směrů pro generování. Konkrétní platná rozhodnutí jsou v [../docs/sjednoceni](../docs/sjednoceni), souhrn výsledků studie k doplnění. |
| [../lozika-studie](../lozika-studie) | Generování podzemí: ore-v0, cave-v0 a gen-v3 jako zásobník ze serveru. | Podle README gen-v3 nahrazuje ore-v0 i cave-v0, ty zůstávají jako archiv a zdroj kódu. Nic z toho není schválené Janem ani zapojené v prototypu. |
| [../skala-studie](../skala-studie) | Vzhled skály místo otexturovaných kostiček: přístupy A kostky, B kostky s rozbitím, C Surface Nets, D hybrid podle komponent. | Srovnání přístupů v README studie. Který přístup platí dál, k doplnění. |
| [../trava-studie](../trava-studie) | Tráva a vegetace: shell texturing, jednotlivá stébla a trsy jako instance, vítr a rozhrnování od postavičky. | Srovnání technik A, A2, B a C v README studie. Která technika platí dál, k doplnění. |
| [../voda-studie](../voda-studie) | Voda jako skutečná data v buňkách, propustnost materiálů, přetékání, toky, rybníky a zdroje vody. | Simulace v `scripts/water_sim.gd` je čistá data bez vykreslování. Platné hodnoty vody jsou ve společných tabulkách v [../sdilene](../sdilene). |
| [../napojeni-studie](../napojeni-studie) | Napojování terénu louka, písek a voda: klasická mřížka s přechodem na hranách proti duální mřížce. | Srovnání obou přístupů v README studie. Který přístup platí dál, k doplnění. |
| [../tezba-studie](../tezba-studie) | Těžba a rozklad hornin, tvrdost, nástroje, suroviny, mineralogie a katalog materiálů. | Podle README návrh T01 až T03, čeká na Jana. Návrhy jsou v [../tezba-studie/navrhy](../tezba-studie/navrhy). |

## Rozhodnutí a závazný plán

- [../docs/sjednoceni](../docs/sjednoceni): závazný plán generování, kapitoly
  00 až 05 a reporty PROP v [../docs/sjednoceni/reporty](../docs/sjednoceni/reporty).
  Patří sem jen odsouhlasené věci. Při úklidu se rozhodne, zda se přesune do
  `geo/rozhodnuti/`, nebo zůstane a bude se na něj odkazovat.
- [../DENIK.md](../DENIK.md): deník směrů, použité a zamítnuté směry včetně GEO.
- [../devlog](../devlog): delší záznamy o generování, vodě a modelu světa.

## Návrhy

- [../navrhy](../navrhy): návrhy formátu bloku, katalogu materiálů, hornin a další.
- [../tezba-studie/navrhy](../tezba-studie/navrhy): návrhy těžby, část se překrývá
  s [../navrhy](../navrhy), při úklidu se duplicity sloučí do jednoho místa.

## Archiv a cizí podklady

- [../External data/V1](../External%20data/V1): celý cizí projekt včetně dokumentů
  o geologii. Není to součást hry, při úklidu se přejmenuje bez mezery a přesune
  do `geo/archiv/`.
- [../gemini/podzemi-konzultace](../gemini/podzemi-konzultace): konzultace k podzemí.

## Společná data

Tabulky vlastností vody materiálů a hornin, které používá více projektů, jsou
v [../sdilene](../sdilene). Nejsou to data jen pro GEO, proto zůstávají ve
společném místě. Pravidla jsou v [../docs/UKLID_REPA.md](../docs/UKLID_REPA.md).
