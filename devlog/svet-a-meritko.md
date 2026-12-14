# Svět a měřítko

Zpět na [osnovu](index.md).

Stav: hrubý svět + dlaždice + detail je **hypotéza** zkoušená v E49 a E50. Proporční měřítko, sekce, LOD a velikost bloku vesnice jsou **hypotézy**, Jan se ještě nerozhodl.

## Shrnutí

Jan 18:03 navrhl spojit hrubou simulaci světa (jako v Dwarf Fortress) s blueprint geologií po dlaždicích: jednou nahrubo spočítat terén, biomy, erozi a řeky, rozřezat je na dlaždice, podle biomu a výšky přiřadit typ a podmnožinu hornin a podrobné vrstvy, klíny, minerály a dutiny dopočítat až když je dlaždice potřeba. První dlaždice se spočítá celá, další se navazují na sousedy.

E49 to vyzkoušelo na světě 8 × 8 bloků. Hrubá fáze trvala asi 0,6 s, celý svět 15–17 s, švy povrchu 0,00, skok mocnosti na švu 0, validátor 64/64, běh je deterministický. Volná strana povrchu bere výšku z hrubého světa; v rohu má skutečný soused přednost. Švy vrstev byly horší (0,48), když se typ hory volil po dlaždicích, protože jádro vyzdvižené hory přes šev nenavazuje. Typ hory po masivech to snížil na 0,16.

E50 vzalo stejný svět a navzorkovalo každý blok v 64 × 64 × 256 buňkách (buňka 0,125 m, svět 512 × 512 × 256 = 67 milionů buněk). Blok ve studii zůstává 8 × 8 × 32 m, mění se jen hustota vzorků. Minerály a dutiny drží objem: cíl × (n/16)³. Hrubý svět je stejný jako v E49 (~0,55 s). Celé generování na boxu v GDScriptu na jednom vlákně trvalo 515 s, švy povrchu u jemných buněk 0,00. Čísla fází jsou na stránce [Výkon a mobil](vykon-a-mobil.md).

## Hypotézy (ne rozhodnutí)

- **Proporční svět** (Jan 18:35–18:53): výška kolem 3000 m (hora ~1000 m, podzemí ~2000 m), postava ~2 m (4 buňky po 0,5 m). Šířka hory se stejnou výškou a základnou ~2000 m (sklon ~45°).
- **Sekce a LOD** (návrh v tomtéž nápadu): blok dělit na kousky i do výšky i do šířky (např. 16³), počítat a ukládat jen kousky u povrchu, postavy a výkopů, jednolité kousky jako jedno číslo, zdálky jen hrubý povrch.
- **Blok vesnice 128 × 128 m** (256 × 256 buněk po 0,5 m), uvnitř kousky 32³; hora 1000 m ≈ 16 × 16 bloků (spíš na výpravy), ve vesnici kopce do ~100–200 m. Jan 18:58: líbí se, ale ještě se rozhodne. Velikost bloku v metrech je otevřená.
- **Svět výprav** (Jan 18:59): tentýž algoritmus (funkce + kousky na vyžádání), dost velký pro víc hráčů najednou. Stejné funkce = stejný terén pro všechny, ukládají se jen změny.

## E89 jednotky v kódu (2026-11-20 07:19)

Pokus E89 (větev `e89-jednotky`) našel, že prototyp dnes kreslí buňku 1 × 1 × 0,5 jednotky scény, zatímco geologie počítá buňku 0,5 × 0,5 × 0,5 m. Ve scéně je tedy terén vodorovně natažený dvakrát a svahy vypadají poloviční. Příznak `p89_meritko` ukáže ostrov v metrech: dva bloky jsou 16 m, ne 32 jednotek. Postava 1,75 m pak stojí vedle buněk 0,5 m. Snímky jsou v `blueprint-studie/shots/e89/`. Modul `jednotky.gd` drží metry, herní jednotky 0,25 m a hustotu vzorkování na jednom místě. Zatím ho nic nepoužívá.

## E94 scéna v metrech (2026-11-20 11:35)

Jan 20. 11. v 11:04 schválil návrhy z E89. Na větvi `e94-metry` je teď scéna v metrech výchozí: ostrov 2 × 2 bloky má 16 × 16 m a buňka 0,5 m je krychle. Stromy, domky, tráva a popisky se už nezúží, protože modely z Blenderu byly v metrech od začátku. Stromy jsou teď vysoké jako mladé stromy, 3,5–4 m. Domek má půdorys 3,5 m. Kamera, zoom a mlha počítají v metrech. Konstanty mřížky jsou na jednom místě (`jednotky.gd`) a převod litrů na m³ má jeden tvar. Výsledky hry se tím nezměnily ani v jednom bitu. Hora START je ale v bloku 8 m vysoká nejvýš asi 10 m nad loukou. Větší hory dají až E87 nebo E92. Snímky jsou v `blueprint-studie/shots/e94/snimky/`.

## Zdroje a snímky

- [`DENIK.md`](../DENIK.md) – A/2 E49, nápady 18:03 a 18:35–18:59; A/3 proporční svět
- [`blueprint-studie/PROP.md`](../geo/studie/blueprint-studie/PROP.md) – plán E49 a E50
- [`blueprint-studie/README.md`](../geo/studie/blueprint-studie/README.md)
- měření: [`blueprint-studie/shots/bench_svet8.txt`](../geo/studie/blueprint-studie/shots/bench_svet8.txt), [`bench_svet64.txt`](../geo/studie/blueprint-studie/shots/bench_svet64.txt)
- GIFy fází: `blueprint-studie/shots/49_svet_8x8_faze.gif`, `50_svet64_faze.gif`

![Svět 8 × 8 bloků](img/49_svet_8x8_iso.jpg)

*E49: malý svět 8 × 8 po hrubé fázi a detailu dlaždic (`blueprint-studie/shots/49_svet_8x8_iso.png`).*

![Typy dlaždic a biomy](img/49_svet_8x8_dlazdice.png)

*Typy dlaždic (a biomy) z E49 (`blueprint-studie/shots/49_svet_8x8_dlazdice.png`). Barvy typů jsou popsané v README studie.*

![E50 v hustším vzorkování](img/50_svet64_iso.jpg)

*E50: tentýž svět, bloky vzorkované v 64 × 64 × 256 buňkách (`blueprint-studie/shots/50_svet64_iso.png`).*
