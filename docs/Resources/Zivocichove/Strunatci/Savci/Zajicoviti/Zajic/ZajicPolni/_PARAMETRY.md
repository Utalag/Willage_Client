# Druh: Zajíc polní (Lepus europaeus)

Úroveň: **druh**. Rodič: [Zajíc](../_PARAMETRY.md). Stav: **stručný zjednodušený profil** (příklad pro prototyp simulace, t1253).

## Identifikace

| Parametr | Hodnota |
|---|---|
| `Id` | `zajic_polni` |
| `Nazev` | Zajíc polní |
| `NazevLatinsky` | *Lepus europaeus* |
| `Role` | `lovne` |

## Dědí

Čeleď: `TypMasa` = `zverina`, `DruhStravy` = `bylozravec`.

## Přidává (přibližně)

| Parametr | Hodnota (návrh / zdroj) |
|---|---|
| `NarocnostOchoceni` | `prakticky_nemozna` jako hospodářské zvíře (herní návrh; nejde o králíka domácího) |
| `OblastVyskytu` | otevřená krajina a okraje: pole, louky, meze, mladší porosty; lesu se spíš vyhýbá [54] |
| `Zdroje` | maso, kůže, kosti |
| `Povaha` | plašší; únik rychlým během |
| `Nebezpecnost` | `velmi_nizka` (kořist, ne hrozba) |
| `Inteligence` | `stredni` (herní návrh; ostrý postřeh) |
| `StadniChovani` | typicky samotář; při pastvě občas volné skupiny, ne stádo [54] |
| `DruhStravy` | `bylozravec`: tráva, byliny, mladé obilí, v zimě kůra a větvičky [54] |
| `HmotnostKg` | cca 3–5 kg [54] |
| `DelkaTelaM` | hlava a tělo řádově 0,55–0,75 m [54] |
| `BrezostDny` | cca 30–42 dní; více vrhů za rok, typicky několik mláďat [54] |
| `Aktivita` | soumrak a noc; ve dne většinou v loži [54] |

## Výživa jedlé části

### Maso — „game meat, rabbit, wild“, syrové [55]

USDA položka je divoký králík, ne *Lepus europaeus*. Bere se jako hrubý zástup zvěřiny zajícovitých, ne jako rozbor zajíce polního.

| Parametr | Hodnota (na 100 g) |
|---|---|
| `EnergieKJ` | 477 kJ (114 kcal) |
| `BilkovinyG` | 21,8 g |
| `TukyG` | 2,32 g |
| `SacharidyG` | 0 g |

## Části (návrh)

Bez řeznictví: `maso_neurcite`. Mistr: porce, kůže, kosti.
