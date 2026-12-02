# Druh: Kur domácí (Gallus gallus)

Úroveň: **druh**. Rodič: [Kur](../_PARAMETRY.md).

Kur domácí patří k *Gallus gallus* (včetně kura bankivského jako divokého předka). Plemena neřešíme.

## Identifikace

| Parametr | Hodnota |
|---|---|
| `Id` | `kur_domaci` |
| `Nazev` | Kur domácí |
| `NazevLatinsky` | *Gallus gallus* |
| `Role` | `hospodarske` |

## Dědí

Čeleď / ptáci: `TypMasa` = `drubez`.

## Přidává (přibližně)

| Parametr | Hodnota (návrh / zdroj) |
|---|---|
| `NarocnostOchoceni` | `uz_ochočen` |
| `PodminkyOchoceni` | kurník, výběh, krmení od kuřete; hejno s kohoutem |
| `OblastVyskytu` | chov u domu / dvorka v mírném pásu |
| `Zdroje` | maso, vejce, peří, kosti |
| `Temperament` | hejnový, kohout ostražitější (návrh) |
| `Nebezpecnost` | `velmi_nizka` |
| `Inteligence` | `nizsi` (herní návrh) |
| `StadniChovani` | `hejno` |
| `DruhStravy` | `vsezravec` (zrno, hmyz, zbytky) |
| `HmotnostKg` | výchozí hodnota EFSA pro nosnici **2 kg** (ne plemeno, ne brojler) [33] |
| `InkubaceDny` | 21 dní — běžný chovatelský údaj |
| `Aktivita` | `denni` (hřadování v noci) |

Počet vajec je v bloku [Chovu](../../../../../../Spolecne/Chov_PARAMETRY.md) (ne průmyslová nosnice).

## Výživa jedlé části

USDA maso je **brojler** (s kůží) — zástup složení, ne tempo růstu vesnického kura.

### Maso s kůží, syrové [27]

| Parametr | Hodnota (na 100 g) |
|---|---|
| `EnergieKJ` | 900 kJ (215 kcal) |
| `BilkovinyG` | 18,6 g |
| `TukyG` | 15,1 g |
| `SacharidyG` | 0 g |

### Vejce, celé, syrové [28]

| Parametr | Hodnota (na 100 g) |
|---|---|
| `EnergieKJ` | 599 kJ (143 kcal) |
| `BilkovinyG` | 12,6 g |
| `TukyG` | 9,51 g |
| `SacharidyG` | 0,72 g |

## Části (návrh)

Bez řeznictví / zpracování: neurčité maso. Mistr: prsa, stehna, vnitřnosti, kosti, peří; vejce jako samostatný zdroj.

## Chov

Schéma: [Chov](../../../../../../Spolecne/Chov_PARAMETRY.md). Zdroje: [ZDROJE](../../../../../../ZDROJE.md).

| Parametr | Hodnota (přibližně) |
|---|---|
| `Krmivo` | `zrno`, zbytky, hmyz (výběh); voda |
| `SpotrebaKrmiva` | výchozí EFSA: nosnice 2 kg, **0,106 kg sušiny/den** (cca 0,12 kg krmiva „jak je“) [33] |
| `Ustajeni` | kurník + výběh, vazba na budovy |
| `ProstorNaKusM2` | legislativní minimum v EU pro alternativní systémy: nejvýš 9 ks/m² užitné plochy (cca **0,11 m²**/ks) [34]. Chovy pod 350 nosnic směrnice neřeší; vesnický výběh bývá volnější. |
| `InkubaceDny` | 21 dní |
| `DnyDoDospelosti` | do snůšky řádově měsíce (průmyslový údaj sem nedávám); bez evropského vesnického zdroje přesný týden neuvádím |
| `ProdukceVajec` | nezlepšené / kvočny často **40–60 vajec/rok** [38]; ne 300 vajec průmyslové nosnice |
| `Podnebi` | mírný pás; v noci kurník (mráz, predátor) |
| `Pece` | krmení, napájení, sběr vajec, podestýlka, ochrana před šelmou |
| `ZdraviNemoci` | zástupně: paraziti, kokcidióza, Newcastleská choroba — bez mechaniky |

