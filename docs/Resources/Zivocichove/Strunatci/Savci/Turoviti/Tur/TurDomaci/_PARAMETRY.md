# Druh: Tur domácí (Bos taurus)

Úroveň: **druh**. Rodič: [Tur](../_PARAMETRY.md).

## Identifikace

| Parametr | Hodnota |
|---|---|
| `Id` | `tur_domaci` |
| `Nazev` | Tur domácí |
| `NazevLatinsky` | *Bos taurus* |
| `Role` | `hospodarske` |

## Dědí

Parametry rodu, čeledi a říše (`TypMasa` = `hovezi`, `DruhStravy` = `bylozravec`).

## Přidává (přibližně)

| Parametr | Hodnota (návrh / zdroj) |
|---|---|
| `NarocnostOchoceni` | `uz_ochočen` — druh je domestikovaný; jde o výchovu telete, ne o krocení divočiny. |
| `PodminkyOchoceni` | stáj / výběh, krmení, pravidelný kontakt od mláděte |
| `OblastVyskytu` | chov v mírném pásu (louka, pastva, stáj); divoký předek sem jako výskyt nedáváme |
| `Zdroje` | maso, mléko, kůže, kosti, rohy, tuk |
| `Temperament` | typicky klidný; býk a kráva s teletem opatrněji (herní návrh) |
| `Nebezpecnost` | `nizka` až `stredni` |
| `Inteligence` | `stredni` (herní návrh) |
| `StadniChovani` | `stadni` |
| `DruhStravy` | `bylozravec`, přežvýkavec (tráva, seno, případně jádro) |
| `HmotnostKg` | dojnice řádově stovky kg; výchozí hodnota v posouzení krmiv EFSA **650 kg** (ne plemeno) [33] |
| `BrezostDny` | řádově 9 měsíců (asi 280 dní) — běžný chovatelský údaj, bez pojednání plemene |
| `ZivotnostRoky` | v chovu kratší než biologické maximum; přesné roky bez zdroje neuvádím |
| `Aktivita` | `denni` (s přežvykováním) |

## Výživa jedlé části

Schéma: [../../../../../../Spolecne/Vyziva_PARAMETRY.md](../../../../../../Spolecne/Vyziva_PARAMETRY.md). Zdroje: [../../../../../../ZDROJE.md](../../../../../../ZDROJE.md). USDA je zástupné řez / mléko, ne typ plemene.

### Maso — směs maloobchodních řezů, syrové [23]

| Parametr | Hodnota (na 100 g) |
|---|---|
| `EnergieKJ` | 902 kJ (215 kcal) |
| `BilkovinyG` | 20,0 g |
| `TukyG` | 14,4 g |
| `SacharidyG` | 0 g |

### Mléko — plnotučné, 3,25 % tuku [24]

| Parametr | Hodnota (na 100 g) |
|---|---|
| `EnergieKJ` | 254 kJ (61 kcal) |
| `BilkovinyG` | 3,15 g |
| `TukyG` | 3,25 g |
| `SacharidyG` | 4,8 g |

Položka USDA má přidaný vitamin D — jako hrubý zástup mléka skotu, ne jako herní „obohacení“.

## Části (návrh)

Viz [Casti](../../../../../../Spolecne/Casti_PARAMETRY.md) a [řezník](../../../../../../Postava/Dovednosti_PARAMETRY.md#příklad-řezník). Bez řeznictví: `maso_neurcite`. Mistr: kyčle, plec, žebra, vnitřnosti, kůže, kosti, tuk; mléko a rohy zvlášť jako zdroje.

## Chov

Schéma: [Chov](../../../../../../Spolecne/Chov_PARAMETRY.md). Zdroje: [ZDROJE](../../../../../../ZDROJE.md).

| Parametr | Hodnota (přibližně) |
|---|---|
| `Krmivo` | pastva, seno, případně jádro (`zrno`); voda |
| `SpotrebaKrmiva` | výchozí v posouzení krmiv: dojnice **20 kg sušiny/den** (650 kg živé hmotnosti) [33] — ne vesnická dávka, jen řád |
| `Ustajeni` | stáj / výběh, vazba na [Budovy](../../../../../../Budovy/_PARAMETRY.md) (`chlev` / stáj) |
| `ProstorNaKusM2` | konkrétní m² bez obecné směrnice neuvádím |
| `BrezostDny` | řádově 9 měsíců (asi 280 dní) |
| `DnyDoDospelosti` | první otelení typicky okolo 2 let — běžný chovatelský řád, bez plemene |
| `ProdukceMleka` | průměr v ČR kolem 1989/1994 řádově **4000 kg/krávu/rok**; širší střední Evropa tehdy cca 2000–5000 kg [36]. Ne dnešní vysokoužitkový strop. Denní průměr z toho hrubě ~10 l v laktaci (dopočet, ne samostatný zdroj). |
| `Podnebi` | mírný pás; s přístřeškem snáší zimu |
| `Pece` | krmení, napájení, dojení, podestýlka / hnůj |
| `ZdraviNemoci` | zástupně: zánět vemene, paraziti, kulhání — bez mechaniky |

