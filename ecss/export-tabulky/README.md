# Export Google tabulky ECSS prototyp se vzorci (F0.1)

Zdroj: Google tabulka "ECSS prototyp", ID
`10j0hx3F79SX-jYb-T6ZS_WJwA2YsduYU87X956t7kDQ`
(https://docs.google.com/spreadsheets/d/10j0hx3F79SX-jYb-T6ZS_WJwA2YsduYU87X956t7kDQ/edit),
datum exportu 2026-12-15. Tabulka zůstává pracovní, tato složka je
verzovaná kopie v repu. Export vznikl přes připojené Google Tabulky
na Janův pokyn z 2026-12-15, ne dodáním souboru Janem, jak původně
psal plán řezu 2 v R2-06 a F0.1. Rozpor je zapsaný v plánu řezu 2
sekce 6, rozhodnutí R2-06 se tím zpětně nemění.

## Tvar exportu

Jeden CSV soubor na list, v pořadí listů tabulky. Buňky se vzorci
jsou zapsané jako vzorce (`valueRenderOption` FORMULA), ostatní
buňky jako hodnoty. Čísla jsou bez formátování zobrazení. Prázdné
řádky a sloupce na konci listu API nevrací, CSV proto končí
posledním neprázdným řádkem a řádky jsou doplněné na šířku
nejširšího vráceného řádku listu. Adresa buňky v CSV odpovídá
adrese v tabulce: řádek CSV je řádek listu, sloupec CSV je sloupec
listu. Vzorce používají středník jako oddělovač argumentů, jak je
vrací API.

| List | Soubor | Řádků v CSV | Sloupců v CSV | Buněk se vzorcem |
| --- | --- | ---: | ---: | ---: |
| Návod | [01-navod.csv](01-navod.csv) | 30 | 2 | 0 |
| Katalog | [02-katalog.csv](02-katalog.csv) | 24 | 49 | 0 |
| Kotvy a váhy | [03-kotvy-a-vahy.csv](03-kotvy-a-vahy.csv) | 78 | 18 | 0 |
| Transformace | [04-transformace.csv](04-transformace.csv) | 69 | 54 | 1580 |
| Willage hodnoty | [05-willage-hodnoty.csv](05-willage-hodnoty.csv) | 25 | 35 | 640 |
| Odchylky a validace | [06-odchylky-a-validace.csv](06-odchylky-a-validace.csv) | 22 | 12 | 36 |
| Rozšíření | [07-rozsireni.csv](07-rozsireni.csv) | 12 | 52 | 18 |
| Další zástupci | [08-dalsi-zastupci.csv](08-dalsi-zastupci.csv) | 14 | 49 | 0 |
| Top zástupci | [09-top-zastupci.csv](09-top-zastupci.csv) | 50 | 49 | 405 |
| Transformace další | [10-transformace-dalsi.csv](10-transformace-dalsi.csv) | 31 | 54 | 939 |
| Anatomie a rozsahy | [11-anatomie-a-rozsahy.csv](11-anatomie-a-rozsahy.csv) | 24 | 21 | 0 |
| Rozsahy indexu | [12-rozsahy-indexu.csv](12-rozsahy-indexu.csv) | 24 | 59 | 1140 |
| Rozsahy parametrů | [13-rozsahy-parametru.csv](13-rozsahy-parametru.csv) | 24 | 82 | 1600 |
| Parametry organismu | [14-parametry-organismu.csv](14-parametry-organismu.csv) | 105 | 9 | 0 |
| Parametry souhrn | [15-parametry-souhrn.csv](15-parametry-souhrn.csv) | 37 | 4 | 0 |

Celkem 15 listů a 6358 buněk se vzorcem. Počty jsou ověřené
zpětným čtením CSV po zápisu.

## Ověření P4

Kritérium je P4 z plánu řezu 1 sekce 0.4 a povinný krok sekce 15:
před převzetím čísel z prototypu ověřit, zda transformace používají
min, max nebo percentil přes katalog. Pokud ano, přestaví se na
fixní kotvy. Ověření prošlo všechny vzorce exportu, ne vzorek.
Funkce vyskytující se ve vzorcích jsou jen INDEX, MATCH, IF, LET,
COLUMNS, SUMPRODUCT, TRANSPOSE, MAX, MIN, IFERROR, COUNT, RANK,
ROUND, OR, AND, ABS, FILTER, COUNTIF, TEXTJOIN, NOT, MAP, LAMBDA
a COUNTBLANK. PERCENTILE, AVERAGE, MEDIAN, QUARTILE, STDEV, LARGE,
SMALL, MODE ani SUM se v žádném vzorci nevyskytují.

Verdikt: normalizace a agregace skóre stojí na fixních kotvách
z listu Kotvy a váhy, ne na rozložení katalogu. Přidání nebo
odebrání entity skóre ostatních entit neposune. P4 je splněné,
žádný vzorec se kvůli P4 přestavovat nemusí. Relativní vzorce
existují jen jako pořadí a validace, viz kategorie c), a do skóre
nevstupují.

### a) Normalizace a agregace na fixních kotvách

Normalizace dílčí metriky je po částech lineární interpolace mezi
šesti fixními kotvami z listu Kotvy a váhy. Příklad Transformace
buňka D2 (skóre sila_tah_n první entity):

```text
=IF(INDEX(Katalog!$A:$AJ;MATCH($A2;Katalog!$A:$A;0);MATCH("sila_tah_n *";Katalog!$2:$2;0))="";"";LET(x;INDEX(Katalog!$A:$AJ;MATCH($A2;Katalog!$A:$A;0);MATCH("sila_tah_n *";Katalog!$2:$2;0));xs;'Kotvy a váhy'!$G$2:$L$2;ys;'Kotvy a váhy'!$M$2:$R$2;IF(x<=INDEX(xs;1);INDEX(ys;1);IF(x>=INDEX(xs;COLUMNS(xs));INDEX(ys;COLUMNS(xs));LET(i;MATCH(TRUE;INDEX(xs>=x;0);0);INDEX(ys;i-1)+(x-INDEX(xs;i-1))/(INDEX(xs;i)-INDEX(xs;i-1))*(INDEX(ys;i)-INDEX(ys;i-1)))))))
```

Kotvy pro sila_tah_n jsou na listu Kotvy a váhy řádek 2: surové
0, 200, 600, 2500, 6000, 12000 na skóre 0, 200, 400, 700, 800,
1000. Stejný tvar má 580 buněk listu Transformace, 551 buněk listu
Transformace další, 13 buněk listu Rozšíření a 141 buněk listu
Willage hodnoty, kde se interpoluje náhledový stupeň ze skóre přes
kotvy Kotvy a váhy B34:F34 a B35:F35. List Transformace další tedy
není samostatná transformace kvůli rozložení katalogu, používá
stejné fixní kotvy jako Transformace, jen pro další a top
zástupce. Tím je zodpovězená i poznámka plánu řezu 1 sekce 0.3,
že samostatná transformace dalších zástupců má smysl jen při
počítání z rozložení katalogu: z rozložení se nepočítá.

Agregace vlastnosti je vážený průměr dílčích skóre téže entity
s vahami z listu Kotvy a váhy, ne průměr přes katalog. Příklad
Transformace buňka S2 (vlastnost Síla):

```text
=IF(SUMPRODUCT((D2:E2<>"")*TRANSPOSE('Kotvy a váhy'!$E$2:$E$3))=0;"";SUMPRODUCT((D2:E2<>"")*D2:E2*TRANSPOSE('Kotvy a váhy'!$E$2:$E$3))/SUMPRODUCT((D2:E2<>"")*TRANSPOSE('Kotvy a váhy'!$E$2:$E$3)))
```

SUMPRODUCT se v agregacích používá jen uvnitř řádku entity a přes
váhy z listu Kotvy a váhy. COUNT počítá pokrytí uvnitř řádku
entity, například Transformace buňka AD2:

```text
=IF($A2="clovek";(COUNT(D2:O2)+COUNT(AP2:AY2)+COUNT(Q2:R2))/24;(COUNT(D2:O2)+COUNT(AP2:AY2))/22)
```

### b) MIN a MAX jako ořez jedné hodnoty

MIN se vyskytuje 886krát a MAX 900krát. Všech 886 výskytů MIN
a 886 z 900 výskytů MAX má jen skalární argumenty, tedy ořez
jedné hodnoty na strop nebo podlahu, ne statistiku přes katalog:

- Willage hodnoty, 141 buněk, například C2:
  `MIN(32;MAX(1;ROUND(...)))` ořezává náhledový stupeň na 1 až 32.
  Uvnitř je interpolace přes fixní kotvy, rozsah v argumentu MIN
  ani MAX není.
- Rozšíření, 5 buněk AY3:AY7, stejný ořez stupně 1 až 32,
  například AY3.
- Rozsahy indexu, 220 buněk, například E3
  `=IF(C3="";"";MAX(0;C3-D3))` a F3
  `=IF(C3="";"";MIN(IF($A3="clovek";700;800);C3+D3))` ořezávají
  dolní a horní mez rozsahu indexu na 0 a na strop 700 pro člověka,
  jinak 800.
- Rozsahy parametrů, 520 buněk, například D3
  `=IF(C3="";"";MAX(0;C3-'Rozsahy indexu'!D3))` a E3
  `=IF(C3="";"";MIN(IF($A3="clovek";700;800);C3+'Rozsahy indexu'!D3))`,
  stejný ořez mezí rozsahu parametru.

Zbývajících 14 výskytů MAX je validace, kategorie c).

### c) Relativní vzorce: pořadí a validace

Tyto vzorce jsou ze své podstaty relativní vůči katalogu. P4
neporušují, protože neurčují skóre ani kotvy: pořadí se počítá
z hotových skóre a validace jen hlásí nálezy. Kdyby se z nich
někdy odvozovalo skóre, P4 by porušené bylo.

- Pořadí: Transformace buňky D48:P67, 260 buněk RANK, například
  D48 `=IF(S2="";"";RANK(S2;S$2:S$21))`. Blok je nadepsaný
  v řádku 46 "Pořadí entit na škále vlastnosti" a žádný vzorec
  mimo blok D48:P67 na něj neodkazuje, ověřeno hledáním odkazů
  v celém exportu. Do skóre nevstupuje.
- Překryv rozsahů: Rozsahy indexu, 220 buněk SUMPRODUCT ve
  sloupcích G, L, Q, V, AA, AF, AK, AP, AU, AZ a BE, například G3
  `=IF(E3="";"";SUMPRODUCT(--(E$3:E$22<>"");--(E$3:E$22<=F3);--(F$3:F$22>=E3))-1)`.
  Počítá, s kolika druhy se rozsah indexu překrývá. Je to
  diagnostika rozsahů, index ani meze nemění.
- Validace MAX přes katalog: Odchylky a validace buňka B11,
  2 výskyty MAX, například
  `MAX(FILTER(Transformace!S$2:AC$21;Transformace!$A$2:$A$21="clovek"))>700`
  kontroluje, zda průměrný člověk nepřekračuje strop 700.
  Buňky L2:L7, po 2 výskytech MAX, například L2 obsahuje
  `MAX(FILTER(INDEX('Willage hodnoty'!$A$2:$AK$21;0;MATCH($B2;'Willage hodnoty'!$1:$1;0));'Willage hodnoty'!$A$2:$A$21<>$A2))`
  a varuje, když hodnota po odchylce přeskočí všechny ostatní
  druhy na škále. Obě jsou jen varování validace.
- Ostatní validace počítají porušení pravidel přes katalog
  funkcemi COUNTIF, COUNTBLANK a SUMPRODUCT: Odchylky a validace
  buňky B10, B12:B16, B18:B20 a B22 a Transformace další buňky
  B24:B28, B30 a B31. Příklady: Odchylky a validace B12
  `=COUNTIF(Transformace!S$2:AC$21;">800")+COUNTIF(Transformace!AI$2:AJ$21;">800")`,
  Transformace další B31
  `=COUNTIF(AZ2:AZ20;"<"&'Kotvy a váhy'!$B$41)`. Prahy jsou fixní
  hodnoty 800 a minimální pokrytí z listu Kotvy a váhy B41,
  počítají se jen nálezy.

## Poznámky a rozpory

- Hlavní katalog v tabulce má 20 entit (list Katalog řádky 3 až 22)
  a člověk na lidském stropu v něm není, ačkoli plán řezu 1 P5
  a sekce 15 počítají s jeho doplněním a katalog v repu entitu
  `clovek_lidsky_strop` má. F1.3 a F1.4 s tím musí počítat, kotvy
  ani vzorce tím dotčené nejsou.
- Listy Parametry organismu a Parametry souhrn jsou v exportu celé,
  ačkoli už mají verzovanou podobu v `../INVENTAR_PARAMETRU.md`
  a `../inventar-parametru.csv`. Export F0.1 je kopie celé tabulky,
  inventář zůstává upravená podoba podle stavu kódu.
- Hodnoty v tabulce jsou pracovní odhady prototypu. Export je
  zdroj pro F1.3 a F1.4, ne důkaz, že jsou hodnoty doladěné.
  Kalibrace zůstává otevřená podle plánu řezu 1.
