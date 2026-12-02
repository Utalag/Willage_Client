# Druh: Prase / divočák (Sus scrofa)

Úroveň: **druh**. Rodič: [Prase](../_PARAMETRY.md).

Jeden taxon *Sus scrofa*: **divočák** ve volnosti a **prase domácí** (ochočená forma téhož druhu, ne odrůda). Kde se hodnoty liší, jsou dvě sloupce. Odrůdy / plemena neřešíme.

## Identifikace

| Parametr | Hodnota |
|---|---|
| `Id` | `prase_divoke` |
| `Nazev` | Prase (divočák / domácí) |
| `NazevLatinsky` | *Sus scrofa* |
| `Role` | `lovne` (divočák), `hospodarske` (domácí forma) |

## Dědí

Čeleď: `TypMasa` = `veprove`, `DruhStravy` = `vsezravec`.

## Přidává (přibližně)

| Parametr | Divočák | Domácí forma |
|---|---|---|
| `NarocnostOchoceni` | `vysoka` u dospělce; selata snáz (návrh) | `uz_ochočen` |
| `PodminkyOchoceni` | ohrada, krmení, mládě; dospělý kňour prakticky ne | chlív, krmení od selete |
| `OblastVyskytu` | lesy, křoviny, okraje polí, mírná Evropa [30] | chov u vesnice |
| `Zdroje` | maso, sádlo / tuk, kůže, kosti | totéž (mléko se běžně nebere) |
| `Temperament` | ostražitý, bachyně s selaty nebezpečná | klidnější v chovu (návrh) |
| `Nebezpecnost` | `vysoka` | `nizka` až `stredni` |
| `Inteligence` | `vysoka` (herní návrh, u hospodářských výrazná) | stejně |
| `StadniChovani` | `tlupa` bachyní se selaty; kňour často sám [30] | skupina v chovu |
| `DruhStravy` | `vsezravec`: kořeny, plody, semena, živočišná potrava, spad [30] | krmivo + zbytky, stále všežravec |
| `HmotnostKg` | stř. Evropa: kňour cca 75–100 kg (až 200), bachyně 60–80 (až 120) [30] | typicky větší než divočák; konkrétní jatečnou hmotnost bez plemene neuvádím |
| `BrezostDny` | okolo 115 dní; vrh často 4–6 selat, hlavně březen–květen [30] | stejný řád délky březosti |
| `ZivotnostRoky` | v přírodě max. cca 10–14, většina výrazně méně [30] | v chovu podle užitkovosti |
| `Aktivita` | spíš soumrak a noc | pružnější v chovu |

## Výživa jedlé části

### Maso — vepřová pečeně (bedra), syrová [26]

Zástupný řez (ne divočina zvlášť). Divočina bývá typicky sušší — bez samostatného USDA záznamu pro *Sus scrofa* ve volnosti číslo nepřepisuju.

| Parametr | Hodnota (na 100 g) |
|---|---|
| `EnergieKJ` | 828 kJ (198 kcal) |
| `BilkovinyG` | 19,7 g |
| `TukyG` | 12,6 g |
| `SacharidyG` | 0 g |

## Části (návrh)

Bez řeznictví: `maso_neurcite`. Mistr: porce, sádlo, kůže, kosti, vnitřnosti.

## Chov

Schéma: [Chov](../../../../../../Spolecne/Chov_PARAMETRY.md). Platí pro **domácí formu**; divočák ve volnosti blok typicky nemá.

| Parametr | Hodnota (přibližně, domácí forma) |
|---|---|
| `Krmivo` | zbytky, `zrno`, případně pastva; všežravec; voda |
| `SpotrebaKrmiva` | výchozí EFSA pro prase na výkrm (60 kg): **2,20 kg sušiny/den** [33] — řád spotřeby, ne hmotnost dospělého vesnického prasete |
| `Ustajeni` | chlív, vazba na budovy |
| `ProstorNaKusM2` | legislativní minimum EU: nad 110 kg **1,00 m²**/ks; prasnice 2,25 m²; kanec 6 m² [35]. Vesnický chlív může být volnější. |
| `BrezostDny` | okolo 115 dní; vrh často 4–6 selat [30] |
| `DnyDoDospelosti` | řádově 8–12 měsíců (návrh podle chovatelského řádu; u divočáka jinak, viz druh) |
| `ProdukceMasa` | jednorázově při porážce (ne denní užitek) |
| `Podnebi` | mírný pás; kance a selata chránit před mrazem přístřeškem (volný popis) |
| `Pece` | krmení, napájení, čistota chléva |
| `ZdraviNemoci` | zástupně: paraziti, červenka, mor prasat — bez mechaniky |

