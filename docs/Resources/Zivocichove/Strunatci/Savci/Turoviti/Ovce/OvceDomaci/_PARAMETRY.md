# Druh: Ovce domácí (Ovis aries)

Úroveň: **druh**. Rodič: [Ovce](../_PARAMETRY.md).

## Identifikace

| Parametr | Hodnota |
|---|---|
| `Id` | `ovce_domaci` |
| `Nazev` | Ovce domácí |
| `NazevLatinsky` | *Ovis aries* |
| `Role` | `hospodarske` |

## Dědí

Parametry rodu a čeledi (`TypMasa` = `skopove`, `DruhStravy` = `bylozravec`).

## Přidává (přibližně)

| Parametr | Hodnota (návrh / zdroj) |
|---|---|
| `NarocnostOchoceni` | `uz_ochočen` |
| `PodminkyOchoceni` | stáj / košár, stádo, krmení od jehněte |
| `OblastVyskytu` | chov v mírném pásu (pastva, salaš) |
| `Zdroje` | maso, vlna, mléko, kůže, kosti |
| `Temperament` | plašší než tur, drží se stáda (herní návrh) |
| `Nebezpecnost` | `nizka` (beran v říji opatrněji) |
| `Inteligence` | `stredni` (herní návrh) |
| `StadniChovani` | `stadni` (silné stádní chování); nebezpečnost skupiny se **skoro nemění** (t1254, [stádovost](../../../../../_PARAMETRY.md#stádovost-a-nebezpečnost-skupiny)) |
| `DruhStravy` | `bylozravec`, přežvýkavec (tráva, seno) |
| `HmotnostKg` | výchozí hodnota EFSA pro ovci **60 kg** (ne plemeno) [33] |
| `BrezostDny` | řádově 5 měsíců (asi 150 dní) — běžný chovatelský údaj |
| `Aktivita` | `denni` |

## Výživa jedlé části

### Maso — směs maloobchodních řezů, syrové [25]

| Parametr | Hodnota (na 100 g) |
|---|---|
| `EnergieKJ` | 1020 kJ (243 kcal) |
| `BilkovinyG` | 17,5 g |
| `TukyG` | 18,7 g |
| `SacharidyG` | 0 g |

Mléko ovce sem číslem nedávám (USDA položka výše je kravské). Vlna není jedlá.

## Části (návrh)

Bez řeznictví: `maso_neurcite`. Mistr: porce masa, kůže, vlna (střih, ne bourání), kosti; mléko jako zdroj.

## Chov

Schéma: [Chov](../../../../../../Spolecne/Chov_PARAMETRY.md). Zdroje: [ZDROJE](../../../../../../ZDROJE.md).

| Parametr | Hodnota (přibližně) |
|---|---|
| `Krmivo` | pastva, seno; voda |
| `SpotrebaKrmiva` | výchozí EFSA: ovce 60 kg, **1,2 kg sušiny/den** [33] |
| `Ustajeni` | košár / stáj / pastva, vazba na budovy |
| `ProstorNaKusM2` | konkrétní m² bez zdroje neuvádím |
| `BrezostDny` | řádově 5 měsíců (asi 150 dní) |
| `DnyDoDospelosti` | řádově okolo roku — bez přesného zdroje neuvádím měsíce |
| `ProdukceVlny` | hrubá / směsná vlna typicky **1–3 kg** rouna za rok [37] (středomořské trojstranné chovy; česká masná ovce v podobném řádu, ne jemné merino) |
| `ProdukceMleka` | pokud se dojí: v [37] často **50–150 kg** za laktaci (středomořské chovy). U masné ovce mléko nemusí být užitek. |
| `Podnebi` | mírný pás, dobře na pastvě |
| `Pece` | krmení, napájení, střiž, případně dojení, ochrana před šelmou |
| `ZdraviNemoci` | zástupně: paraziti, kulhání, nákazy paznehtů — bez mechaniky |

