# Říše: Rostliny (Plantae)

Úroveň: **říše**. Potomci dědí vše v tomto souboru a uvádějí jen přídavky a přepisy. Pravidlo dědění je v [../README.md](../README.md).

Stav: **návrh taxonomie**, čeká na Jana. Společné parametry instance, fází a rozmístění přebírají názvy z C# na větvi `koncept-hra-vegetace`:

- `cs/Willage.Koncepty/Hra/DruhVegetace.cs` — `DruhVegetace`, `FazeRustu`
- `cs/Willage.Koncepty/Hra/Rostlina.cs` — instance
- `cs/Willage.Koncepty/Hra/ParametryVegetace.cs` — hustoty a rozestupy
- `cs/Willage.Koncepty/Hra/VegetaceRozlozeni.cs` — jak se z parametrů losuje fáze a měřítko

`DruhVegetace` v C# (`Listnac`, `Jehlicnan`, `Ker`, `Kvetiny`) je **hrubý herní typ**, ne taxonomický druh. Mapování na příklady taxonů je níže.

**Produkty rostlin** (dřevo, plody, zrno, vlákna) nejsou položkami skupiny Suroviny. Žijí v [Produkty/](Produkty/_PARAMETRY.md) jako **prvotní členění**; cílově jsou to [materiály](../Spolecne/Materialy_PARAMETRY.md). Druh rostliny je typický [zdroj](../Spolecne/Zdroje_PARAMETRY.md) se sklizní, kácením a oddělením [částí](../Spolecne/Casti_PARAMETRY.md).

## Oddělení v této dokumentaci

| Oddělení | Složka | Příklad |
|---|---|---|
| Krytosemenné (Magnoliophyta) | [Krytosemenne](Krytosemenne/_PARAMETRY.md) | dub, jabloň, pšenice, zelí, len |
| Nahosemenné (Pinophyta) | [Nahosemenne](Nahosemenne/_PARAMETRY.md) | smrk |

## Příklady druhů (mírná Evropa, vesnice)

Cesta je říše → oddělení → třída → čeleď → rod → druh. Řád je uveden u čeledi, bez složky.

| Druh | Latinsky | Čeleď | `UzitkovaKategorie` | Produkt | C# typ |
|---|---|---|---|---|---|
| [Dub letní](Krytosemenne/Dvoudlozne/Bukovite/Dub/DubLetni/_PARAMETRY.md) | *Quercus robur* | Bukovité | `strom` | `drevo` | `Listnac` |
| [Jabloň domácí](Krytosemenne/Dvoudlozne/Ruzovite/Jablon/JablonDomaci/_PARAMETRY.md) | *Malus domestica* | Růžovité | `strom`, `ovoce` | `plody` (`drevo` při kácení) | — |
| [Brukev zelná](Krytosemenne/Dvoudlozne/Brukvovite/Brukev/BrukevZelna/_PARAMETRY.md) | *Brassica oleracea* | Brukvovité | `zelenina` | zatím `plody` (otázka) | — |
| [Len setý](Krytosemenne/Dvoudlozne/Lnovite/Len/LenSety/_PARAMETRY.md) | *Linum usitatissimum* | Lnovité | `technicka` | `vlakna` | — |
| [Pšenice setá](Krytosemenne/Jednodlozne/Lipnicovite/Psenice/PseniceSeta/_PARAMETRY.md) | *Triticum aestivum* | Lipnicovité | `obilovina` | `zrno` | — |
| [Smrk ztepilý](Nahosemenne/Jehlicnany/Borovicovite/Smrk/SmrkZtepily/_PARAMETRY.md) | *Picea abies* | Borovicovité | `strom` | `drevo` | `Jehlicnan` |

Keře (`Ker`) a květiny (`Kvetiny`) z C# zatím nemají taxon — chybí příklad čeledi (např. meruzalkovité u rybízu). Doplní se stejně, značka zůstane `ker` / `kvetina`.

## Identifikace této úrovně

| Parametr | Typ | Jednotka | Hodnota | Význam |
|---|---|---|---|---|
| `Id` | string | — | `rostliny` | Říše. |
| `Nazev` | string | — | Rostliny | — |
| `NazevLatinsky` | string | — | Plantae | — |

## Parametry definice (dědí každý druh, dokud je nepřepíše)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Id` | string | — | `snake_case` | U konkrétního taxonu (druh: `dub_letni`). |
| `KonceptCs` | enum? | — | `DruhVegetace` nebo prázdné | Vazba na C# typ konceptu, pokud existuje. |
| `UzitkovaKategorie` | seznam značek | — | `strom`, `ker`, `zelenina`, `ovoce`, `obilovina`, `bylina`, `kvetina`, `technicka` | Herní užití, **ne** umístění ve stromu složek. Typicky se nastaví až u rodu nebo druhu. |
| `PolomerKmeneM` (základ) | float | m | nastaví rod/druh | Vodorovný poloměr kmene / kolize **před** měřítkem. V `Rostlina.PolomerKmeneM` je už po měřítku: základ × `Meritko`. |
| Produkty | seznam vazeb | — | viz [Produkty](Produkty/_PARAMETRY.md) | Co druh dává při sklizni / kácení. |
| Mesh | odkaz | — | MultiMesh na druh | Zobrazení, ne herní data. V konceptu jeden draw call na druh. |

Časy růstu mezi fázemi v kódu **nejsou** — fáze se losuje při rozmístění a dál se nemění.

## Parametry instance (`Rostlina`)

Platí pro vysazený **druh**.

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Druh` | odkaz na taxon / v kódu `DruhVegetace` | — | — | V datech odkaz na taxonomický druh; v současném C# enum. |
| `X`, `Y`, `Z` | float | m | na ploše `ITeren` | Pozice. `Y` je výška povrchu (`teren.VyskaV(x, z)`), v Godotu nahoru. |
| `Meritko` | float | — | podle fáze, viz níže | Velikost instance. |
| `YawRad` | float | rad | 0 … 2π | Natočení kolem svislé osy. |
| `Faze` | `FazeRustu` | — | `Sazenice = 0`, `Mlady = 1`, `Dospely = 2` | Hrubá fáze růstu; mění měřítko, později i mesh. |
| `PolomerKmeneM` | float | m | základ × `Meritko` | Spočtený poloměr kolize ve vodorovné rovině. |

### Měřítko podle fáze (už v `VegetaceRozlozeni`)

| Fáze | Pravděpodobnost při výsadbě | `Meritko` |
|---|---|---|
| `Sazenice` | 8 % (`u < 0,08`) | 0,35–0,50 |
| `Mlady` | 20 % (`u < 0,28`) | 0,60–0,80 |
| `Dospely` | 72 % | 0,90–1,20; solitérní dospělý strom 1,05–1,30 |

Keř po výpočtu fáze ještě násobí měřítko 0,85–1,15. Květiny mají měřítko 0,70–1,20 bez tabulky stromu. To jsou přepisy podle značky `ker` / `kvetina`, ne podle čeledi.

## Parametry rozmístění (`ParametryVegetace`)

Čísla platí na **celou plochu**, ne na buňku. Společná pole patří říši; další pole patří **užitkové značce**, ne čeledi.

| Parametr | Typ | Jednotka | Výchozí v kódu | Význam | Značka |
|---|---|---|---|---|---|
| `Seed` | int | — | 1 | Seed deterministického `VegetaceRng` (splitmix32). | všechny |
| `OkrajM` | float | m | 4 | Pás od hrany plochy, kam se rostliny nedávají. | všechny |
| `MinVzdalenostStromM` | float | m | 6,5 | Minimální vzdálenost mezi stromy. | `strom` |
| `ShlukuListnac` | int | — | 8 | Počet shluků listnáčů na ploše. | `strom` + C# `Listnac` |
| `ShlukuJehlicnan` | int | — | 6 | Počet shluků jehličnanů. | `strom` + C# `Jehlicnan` |
| `PolomerShlukuM` | float | m | 16 | Poloměr shluku stromů. Středy aspoň 1,6 × tohoto poloměru od sebe. | `strom` |
| `StromuVeShlukuOd`, `StromuVeShlukuDo` | int | — | 6–12 | Počet stromů v jednom shluku (včetně). | `strom` |
| `SoliteruListnac` | int | — | 10 | Solitéry listnáčů mimo shluky. | `strom` + `Listnac` |
| `SoliteruJehlicnan` | int | — | 8 | Solitéry jehličnanů. | `strom` + `Jehlicnan` |
| `MinVzdalenostKerM` | float | m | 2,4 | Minimální vzdálenost mezi keři. Keře se nesázejí přes kmeny (0,7 × tato vzdálenost). | `ker` |
| `Keru` | int | — | 280 | Cílový počet keřů na ploše. | `ker` |
| `MinVzdalenostKvetM` | float | m | 1,1 | Minimální vzdálenost mezi trsy. | `kvetina` |
| `Kvetin` | int | — | 520 | Cílový počet trsů na ploše. | `kvetina` |
| `SklukuKvetin` | int | — | 18 | Počet středů shluků. Název je z kódu včetně překlepu (chybí „h“ ve „Shluku“). | `kvetina` |
| `PolomerKvetinovehoSklukuM` | float | m | 8 | Poloměr shluku květin. | `kvetina` |

Zelenina, obiloviny a technické rostliny se typicky sejou na záhon / pole (ne ze seedu jako les). Parametry pole zatím nejsou v kódu.

## Vazby říše

- → [Prostredi](../Prostredi/_PARAMETRY.md): umístění na `ITeren`.
- → [Produkty](Produkty/_PARAMETRY.md): výnos při sklizni / kácení.
- → [Naradi](../Naradi/_PARAMETRY.md): čím se sklízí nebo káce.
- → [Budovy](../Budovy/_PARAMETRY.md): zpracování produktů, skleník / stodola / milíř (návrh).
- → [Postava](../Postava/_PARAMETRY.md) / [NPC](../NPC/_PARAMETRY.md): práce a inventář.
- Záhon a zálivka: případně [Suroviny](../Suroviny/_PARAMETRY.md) `hlina`, `voda` — není rozhodnuto.
- → [Části](../Spolecne/Casti_PARAMETRY.md): seznam `Casti` u druhu (kořen, list, květ, semeno, kůra, …). Specialista (např. alchymista) je vidí a získává; jdou do [výrobků](../Vyrobky/_PARAMETRY.md).


## Výživa

Pěstování (zemina, spon, výnos, semena, růst, podnebí, teploty, …) je ve sdíleném bloku [Spolecne/Pestovani_PARAMETRY.md](../Spolecne/Pestovani_PARAMETRY.md); druh ho dědí a vyplňuje hodnoty. Stromy v lese používají podmnožinu (spon, výnos dřeva, podnebí). Víc parametrů, než se nakonec použije, je záměr.

Kvalita druhu, sklizně i produktu dědí [Spolecne/Kvalita_PARAMETRY.md](../Spolecne/Kvalita_PARAMETRY.md) (půda a podmínky vůči optimu, péče, dovednost, nářadí).

Jedlé části druhů (dužina, zrno, semeno, žalud, …) používají sdílený blok [Spolecne/Vyziva_PARAMETRY.md](../Spolecne/Vyziva_PARAMETRY.md): energie v **kJ na 100 g jedlé části**, volitelně bílkoviny / tuky / sacharidy, jed (látka, dávka ze zdroje, způsob — syrové/vařené/mletí/vyluhování může jedovatost změnit), herní efekty a trvanlivost. Čísla a citace jsou u příkladů druhů a v [ZDROJE.md](../ZDROJE.md). Nejedlé produkty (`drevo`, `vlakna`) blok nemají.

Specializace dál dělí druh na `Casti` (kořen, list, květ, semeno, kůra, …): účinné látky / efekty, toxicita a kvalita části. Bez dovednosti část jako ingredience není vidět. Schéma: [Spolecne/Casti_PARAMETRY.md](../Spolecne/Casti_PARAMETRY.md).

## Otevřené otázky

1. Mají se fáze růstu ve hře měnit v čase, nebo zůstat losované při výsadbě, jak je to teď?
2. Nové druhy jako datové `Id` taxonu, a `DruhVegetace` jen jako hrubý typ / fallback?
3. Úhly v datech v radiánech (`YawRad`), nebo ve stupních?
4. Je tráva druh (bylina, lipnicovité), nebo jen barva / materiál prostředí?
5. Stačí obecné produkty, nebo je dělit podle druhu? Má zelenina vlastní produkt, nebo spadne pod `plody`?
6. Jaké čeledi doplnit pro `ker` a `kvetina`?
7. Které parametry pěstování se ve hře opravdu použijí, a které zůstanou jen v datech?
