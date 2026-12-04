# Skupina: Prostředí

Stav: **kostra**. Parametry, které už existují u rovné plochy a kamery, jsou opsané z kódu. Ostatní (den a noc, počasí, voda ve světě, vykreslovací vzdálenost) jsou návrh.

Skupina **dědí** [kvalitu](../Spolecne/Kvalita_PARAMETRY.md): výchozí výsledek je z poměru dovedností a nářadí; volitelná minihra ho může zvednout nad default, nástroj zastropuje.

Zdroj v kódu (větev `koncept-hra-vegetace`): `ITeren`, `TerenRovina`, `TerenPlocha`, `IsoKamera`.

## Parametry terénu (`ITeren` / `TerenRovina`)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `SirkaM` | float | m | výchozí 256 | Šířka plochy podél osy X. |
| `DelkaM` | float | m | výchozí 256 | Délka plochy podél osy Z. |
| `VyskaM` | float | m | výchozí 0 | Konstantní výška povrchu (Y v Godotu). |
| `X0`, `Z0` | float | m | výchozí 0 | Světový roh plochy (min X, min Z). |
| `BlokM` | const float | m | 128 | Velikost bloku v konceptu hry. Výchozí strana plochy = 2 bloky. |
| `Barva` | Color | — | `#569c40` | Barva povrchu v `TerenPlocha` (tráva, BarvyVrstev id 1). |

Rozhraní `ITeren` má `VyskaV(x, z)` a `JeNaPlose(x, z)`, aby šla rovina později nahradit generátorem.

## Parametry kamery (`IsoKamera`)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Azimut` | const float | rad | π/4 (45°) | Zamčený azimut. |
| `Vyskac` | const float | rad | ≈ 0,615 (35,264°) | Zamčená výška pohledu. |
| `Zoom` | float | velikost ortho | návod konceptu: 200 | Ortografický `Size`. |
| `ZoomMinimum`, `ZoomMaximum` | float | — | návod: 25–240 | Omezení kolečka. Konstanty ve třídě (2–8) jsou pro malé koncepty. |
| `Cil` | Vector3 | m | návod: (128, 1, 128) | Bod, na který kamera hledí. |
| `VzdalenostKamery` | float | m | výchozí 20 | Vzdálenost kamery od cíle. |
| `Daleko` | float | m | výchozí 80 | `Camera3D.Far`. U velké plochy se musí zvětšit. |

## Návrh (ještě není v kódu)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `VykreslovaciVzdalenostM` | float | m | ? | Vzdálenost, po kterou se kreslí objekty. Zmíněná jako další krok po vegetaci. |
| Den a noc | — | herní čas | ? | Cyklus světla. Počasí je dříve odložené. |
| Vodní těleso | odkaz | — | — | Zdroj suroviny `voda`; leží ve světě, ne v inventáři. |
| Vítr | směr a síla | — | — | Korekce rádiusu pachu ve [všímavosti](../Spolecne/Vsimavost_PARAMETRY.md): po směru rádius natahuje, proti větru ho zkracuje. Čísla později. |

## Vazby

- → [Rostliny](../Rostliny/_PARAMETRY.md): rozmístění na `ITeren`, okraj `OkrajM`.
- → [Suroviny](../Suroviny/_PARAMETRY.md): povrch a později buňky terénu jako zdroj kamene, hlíny, jílu, písku, rud; vodní těleso → `voda`.
- → [Budovy](../Budovy/_PARAMETRY.md): stavba jen na položeném terénu.
- → [Postava](../Postava/_PARAMETRY.md): pohyb po ploše, později sledování kamerou.
- → [Všímavost](../Spolecne/Vsimavost_PARAMETRY.md): vítr jako korekce pachu; světlo souvisí s viditelností.

## Příklad (návrh, ne rozhodnutí)

Rovina 256 × 256 m, `VyskaM = 0`, barva `#569c40`, kamera zoom 200 na střed (128, 1, 128) — tak, jak je v návodu konceptu vegetace.

## Otevřené otázky

1. Má vykreslovací vzdálenost záviset na postavě, na kameře, nebo na obojím (viz i otevřené E90 u ostrovního prototypu)?
2. Má se voda ve světě (potok, studna, hladina) popisovat tady, nebo stačí surovina `voda` a odkaz na studii vody?
3. Vrátí se počasí do první verze, nebo zůstane odložené? Pro [všímavost](../Spolecne/Vsimavost_PARAMETRY.md) stačí zatím jednoduchý vítr (směr a síla), nebo až spolu s širším počasím?
