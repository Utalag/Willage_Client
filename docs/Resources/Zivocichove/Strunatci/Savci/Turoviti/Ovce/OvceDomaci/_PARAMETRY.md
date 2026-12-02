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
| `StadniChovani` | `stadni` (silné stádní chování) |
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
