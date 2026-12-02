# Skupina: Nářadí

Stav: **návrh**, pořád obecný. V herním kódu nástroje ještě nejsou.

**Pravidlo (Jan t1165):** nářadí je **potřebná součást výroby a kraftění**. Recept určuje **typ** nástroje a **minimální kvalitu**; bez splnění toho se výroba neprovede. Kvalita použitého kusu navíc výsledek **zastropuje** (vysoká dovednost se špatným nástrojem dá nejvýš průměr). Viz [Kvalita](../Spolecne/Kvalita_PARAMETRY.md) a [Výrobky](../Vyrobky/_PARAMETRY.md).

Třídy ze studie těžby (`ruka`, `kamen`, `bronz`, `zelezo`, `ocel`) se hodí jako materiál / minimum pro nerostné suroviny. Typy (sekera, krumpáč, motyka, kladivo, nůž, …) jsou návrh, ne katalog.

## Parametry definice (návrh)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Id` | string | — | snake_case | Např. `sekera`, `krumpac`, `kladivo`, `nuz`. |
| `Nazev` | string | — | — | Zobrazovaný název. |
| `Typ` | enum | — | typ nástroje | Co recept vyžaduje (sekera ≠ kladivo). |
| `Material` / `Trida` | enum | — | `ruka`, `kamen`, `drevo`, `bronz`, `zelezo`, `ocel`, … | Z čeho je kus; u těžby může být minimem, co vůbec jde získat. Vztah ke kvalitě je otázka. |
| `Kvalita` | viz [Kvalita](../Spolecne/Kvalita_PARAMETRY.md) | — | kus má vlastní kvalitu | Strop výsledku práce i výroby. |
| `Odolnost` / opotřebení | ? | — | návrh: používáním klesá `Kvalita` | Životnost kusu; oprava vrací kvalitu (kde, je otázka). |
| `VyrobenoZ` | seznam vazeb | — | suroviny, produkty rostlin, … | Z čeho se nástroj vyrobí. |
| `DovednostiObsluhy` | seznam id | — | — | Při kterých činnostech se počítá do vzorce a stropu. |
| `CileSberu` | seznam vazeb | — | — | Na co se používá ve světě (druh, surovina), vedle receptů. |
| `DosahM` | float | m | ? | Dosah použití. |
| Recept výroby | vazba | — | [Výrobky](../Vyrobky/_PARAMETRY.md) / dílna | Sám se vyrábí řemeslem; i tady platí typ + min. kvalita nářadí dílny. |

## Kvalita kusu a stupně (návrh)

Vedle materiálu má **každý kus** svou `Kvalita`.

| Stupeň (návrh navenek) | Význam pro strop výsledku |
|---|---|
| podprůměrná / špatná | strop pod průměrem nebo na něm |
| průměrná | strop ≈ průměr |
| vysoká | dovolí nadprůměr, pokud stačí dovednost |
| výjimečná | dovolí špičku; bez dovednosti se nevyužije |

Číselná škála je otázka u kvality. Opotřebení snižuje `Kvalita`, a tím i strop. Recept může vedle typu chtít i `KvalitaMin` — pod ní se kraft nepodaří, i kdyby typ seděl.

`ruka` je nouzový „nástroj“ s nízkým stropem. Jestli stačí u některých jednoduchých receptů, nebo výroba vždy chce pojmenovaný typ, je otázka. Pravidlo je, že výroba bez požadovaného nářadí nejde.

## Které dovednosti nástroj obsluhuje (návrh)

Příklady (ne rozhodnutí): `sekera` → `drevorubectvi` (případně stavitelství); `krumpac` / `ryc` → `tezba`; `motyka`, `srp` → `pestovani`; `kladivo` → řemesla / `stavitelstvi`; `nuz` → `reznictvi` / `vareni`.

## Vazby

- → [Výrobky](../Vyrobky/_PARAMETRY.md): recept vyžaduje typ + `KvalitaMin`; kvalita kusu je strop.
- → [Rostliny](../Rostliny/_PARAMETRY.md) / produkty: sekera → `drevo`, srp → zrno a vlákna, motyka → záhon.
- → [Suroviny](../Suroviny/_PARAMETRY.md): krumpáč / rýč; třída jako minimum (T01).
- → [Zivocichove](../Zivocichove/_PARAMETRY.md) / [Části](../Spolecne/Casti_PARAMETRY.md): nůž a řeznictví.
- → [Budovy](../Budovy/_PARAMETRY.md): dílna, výroba a oprava nářadí.
- → [Postava](../Postava/_PARAMETRY.md) / [Dovednosti](../Postava/Dovednosti_PARAMETRY.md): držený nástroj, `DovednostiObsluhy`.
- → [Kvalita](../Spolecne/Kvalita_PARAMETRY.md), [Obchod](../Obchod/_PARAMETRY.md).

## Příklad (návrh, ne rozhodnutí)

`sekera` z kamene nebo lepší kácí strom a dává `drevo`. Výroba železné sekery v dílně chce kladivo (typ) alespoň průměrné kvality; výslednou sekeru zastropuje kvalita toho kladiva (a dovednost kováře).

## Otevřené otázky

1. Převzít třídy `ruka` → `ocel` i pro rostliny, nebo u rostlin jen typ bez třídy kovu?
2. Může být nářadí zároveň zbraní, nebo jsou to vždy dvě položky?
3. Opotřebení a oprava: ano / ne, a kde se opravuje?
4. Je materiál (`kamen` … `ocel`) totéž co strop kvality, nebo dvě osy (z čeho je vs. jak je udělaný)?
5. Stačí u některých receptů `ruka`, nebo je pojmenovaný typ vždy povinný?
6. Je `KvalitaMin` u receptu tvrdá podmínka, nebo jen varování?
