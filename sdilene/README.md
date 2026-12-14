# Společná data

Data společná pro více projektů a oblastí Willage. GEO a Organismus se drží
zvlášť, společná data mají toto vlastní místo, aby je žádná oblast nevlastnila
a žádná si nedržela vlastní kopii hodnot. Pravidla úklidu a umístění jsou
v [../docs/UKLID_REPA.md](../docs/UKLID_REPA.md), rozcestník repa je
[../README.md](../README.md).

## Co sem patří

- Data, která čte více oblastí nebo projektů, například generátor, studie
  a prototyp současně.
- Jen data se známým vlastníkem a čtenáři. Data jedné studie nebo jedné
  oblasti patří k ní, ne sem.
- Návrh společných dat se označuje jako návrh v názvu souboru, dokud ho Jan
  neschválí jako platná data. Návrh nepřepisuje platnou tabulku.

## Tabulky

| Soubor | Co drží | Stav | Čtenáři |
| --- | --- | --- | --- |
| [materialy_voda.json](materialy_voda.json) | Vodní vlastnosti materiálů: propustnost, pórovitost, odpor povrchu, zadržená voda. Jediný zdroj hodnot, verze 4. | Platná tabulka. | Studie vody, ložiska a blueprintu v `geo/studie/`, prototyp přes vlastní kopii porovnávanou s touto tabulkou. |
| [horniny_voda.json](horniny_voda.json) | Rozšíření vodních vlastností pro nové horniny a minerály z blueprint-studie, verze 2. Původní tabulku nemění, kdo chce nové horniny, načte obě. | Platné rozšíření, hodnoty částečně odhad. | Blueprint-studie a generátor. |
| [materialy_voda_navrh.json](materialy_voda_navrh.json) | Návrh vodních vlastností z reálných hodnot hydraulické vodivosti a pórovitosti (E59). | Návrh, nepřijato, rozhodne Jan. Platné tabulky nepřepisuje. | Nikdo, dokud Jan nerozhodne. |

Vlastník tabulek je Jan, změny hodnot jsou produktové rozhodnutí. Kdo tabulku
mění, zapíše do jejího popisu `_popis`, co se změnilo a proč, a zvedne verzi.

## Cesty ze studií

Studie leží v `geo/studie/<nazev>-studie/`, společná data jsou o tři úrovně
výš: `../../../sdilene/materialy_voda.json`. Godot projekty studií načítají
tabulku relativně k vlastní složce projektu, Python nástroje relativně
k vlastnímu souboru. Nová studie, která společná data čte, sem doplní řádek
do tabulky čtenářů.
