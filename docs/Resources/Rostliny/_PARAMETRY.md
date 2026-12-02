# Skupina: Rostliny

Stav: **podrobný návrh**, čeká na Jana. Společné parametry druhu, instance a rozmístění přebírají názvy z C# na větvi `koncept-hra-vegetace`:

- `cs/Willage.Koncepty/Hra/DruhVegetace.cs` — `DruhVegetace`, `FazeRustu`
- `cs/Willage.Koncepty/Hra/Rostlina.cs` — instance
- `cs/Willage.Koncepty/Hra/ParametryVegetace.cs` — hustoty a rozestupy
- `cs/Willage.Koncepty/Hra/VegetaceRozlozeni.cs` — jak se z parametrů losuje fáze a měřítko

V kódu jsou zatím čtyři druhy: `Listnac`, `Jehlicnan`, `Ker`, `Kvetiny`. Podskupiny zelenina, ovoce, obiloviny a technické rostliny v kódu nejsou — jsou tu jako místo pro data, až se druhy přidají.

**Produkty rostlin** (dřevo, plody, zrno, vlákna) nejsou suroviny. Žijí v [Produkty/](Produkty/_PARAMETRY.md).

## Podskupiny

Každá podskupina má vlastní `_PARAMETRY.md`: parametry navíc nad společnými, typické produkty a vazby na nářadí a budovy.

| Složka | Podskupina | Druhy už v kódu | Typické produkty |
|---|---|---|---|
| [Stromy](Stromy/_PARAMETRY.md) | stromy | `Listnac`, `Jehlicnan` | `drevo` |
| [Kere](Kere/_PARAMETRY.md) | keře | `Ker` | `plody`, výjimečně `vlakna` |
| [Zelenina](Zelenina/_PARAMETRY.md) | zelenina | — | jedlé části (zatím pod `plody`, nebo vlastní typ — otázka) |
| [Ovoce](Ovoce/_PARAMETRY.md) | ovoce | — | `plody` |
| [Obiloviny](Obiloviny/_PARAMETRY.md) | obiloviny | — | `zrno` |
| [Byliny](Byliny/_PARAMETRY.md) | byliny a květiny | `Kvetiny` | zatím spíš výzdoba; později koření / léčivka |
| [TechnickeRostliny](TechnickeRostliny/_PARAMETRY.md) | technické rostliny | — | `vlakna` (len, konopí) |

## Společné parametry definice druhu

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Druh` / `Id` | enum / string | — | v kódu enum `DruhVegetace` | Identifikátor druhu. Existující hodnoty: `Listnac = 1`, `Jehlicnan = 2`, `Ker = 3`, `Kvetiny = 4`. Nové druhy dostanou nové id. |
| `Podskupina` | enum | — | viz tabulka výše | Zařazení do podskupiny. V kódu zatím není, vyplývá z druhu. |
| `PolomerKmeneM` (základ) | float | m | viz podskupiny | Vodorovný poloměr kmene / kolize **před** měřítkem. V `Rostlina.PolomerKmeneM` je už po měřítku: základ × `Meritko`. |
| Produkty | seznam | — | — | Co druh dává při sklizni / kácení: `Id` produktu, výnos podle `Faze`, nářadí. |
| Mesh | odkaz | — | MultiMesh na druh | Zobrazení, ne herní data. V konceptu jeden draw call na druh. |

Časy růstu mezi fázemi v kódu **nejsou** — fáze se losuje při rozmístění a dál se nemění.

## Parametry instance (`Rostlina`)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Druh` | `DruhVegetace` | — | viz výše | Druh. |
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

Keř po výpočtu fáze ještě násobí měřítko 0,85–1,15. Květiny mají měřítko 0,70–1,20 bez tabulky stromu.

## Společné parametry rozmístění (`ParametryVegetace`)

Čísla platí na **celou plochu**, ne na buňku.

| Parametr | Typ | Jednotka | Výchozí v kódu | Význam |
|---|---|---|---|---|
| `Seed` | int | — | 1 | Seed deterministického `VegetaceRng` (splitmix32). |
| `OkrajM` | float | m | 4 | Pás od hrany plochy, kam se rostliny nedávají. |

Další pole (`MinVzdalenostStromM`, počty shluků, `Keru`, `Kvetin`, …) patří podskupinám, i když dnes leží v jedné třídě `ParametryVegetace`.

## Vazby skupiny

- → [Prostredi](../Prostredi/_PARAMETRY.md): umístění na `ITeren`.
- → [Produkty](Produkty/_PARAMETRY.md): výnos při sklizni / kácení.
- → [Naradi](../Naradi/_PARAMETRY.md): čím se sklízí nebo káce.
- → [Budovy](../Budovy/_PARAMETRY.md): zpracování produktů, skleník / stodola / milíř (návrh).
- → [Postava](../Postava/_PARAMETRY.md) / [NPC](../NPC/_PARAMETRY.md): práce a inventář.
- Záhon a zálivka: případně [Suroviny](../Suroviny/_PARAMETRY.md) `hlina`, `voda` — není rozhodnuto.

## Otevřené otázky

1. Mají ovocné stromy patřit do podskupiny Ovoce, do Stromů, nebo do Stromů s produktem `plody`?
2. Mají se fáze časem měnit (růst ve hře), nebo zůstat losované při výsadbě, jak je to teď?
3. Nové druhy jako další hodnoty `DruhVegetace`, nebo obecný datový `Id` mimo enum?
4. Úhly v datech v radiánech (`YawRad`), nebo ve stupních?
5. Je tráva rostlina (bylina), nebo jen barva / materiál prostředí?
