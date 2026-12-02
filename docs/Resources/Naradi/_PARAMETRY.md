# Skupina: Nářadí

Stav: **kostra**. V herním kódu nástroje ještě nejsou. Třídy nástrojů ze studie těžby (`ruka`, `kamen`, `bronz`, `zelezo`, `ocel`, volitelně `trhaviny`) se sem hodí jako minimální třída pro nerostné suroviny. Typy nářadí (sekera, krumpáč, motyka, kladivo, srp) jsou návrh.

## Parametry definice (návrh)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Id` | string | — | snake_case | Stabilní identifikátor (`sekera`, `krumpac`, …). |
| `Nazev` | string | — | — | Zobrazovaný název. |
| `Trida` | enum | — | `ruka` … `ocel` | Třída z T01; určuje, co jde nástrojem získat. |
| `CileSberu` | seznam vazeb | — | — | Na co se nástroj používá (druh rostliny, produkt, surovina). |
| `DosahM` | float | m | ? | Dosah použití. |
| Recept | vazba | — | — | Z čeho se vyrobí ([produkty rostlin](../Rostliny/Produkty/_PARAMETRY.md), [Suroviny](../Suroviny/_PARAMETRY.md), [Budovy](../Budovy/_PARAMETRY.md)). |
| Životnost | ? | — | ? | Zda se nářadí opotřebuje. Není rozhodnuto. |


Nářadí **dědí** [kvalitu](../Spolecne/Kvalita_PARAMETRY.md). Kvalita konkrétního kusu je strop výsledku práce: s podprůměrnou sekerou nedá ani mistr dřevorubec víc než **průměrné** dřevo. Výroba nářadí sama používá stejný vzorec (dovednost řemesla × nástroje dílny; volitelná minihra může výsledek zvednout nad default).

## Kvalita kusu a stupně (návrh)

Vedle třídy materiálu (`ruka` … `ocel`, co vůbec jde nástrojem získat) má **každý kus** svou `Kvalita`.

| Stupeň (návrh navenek) | Význam pro strop výsledku |
|---|---|
| podprůměrná / špatná | strop pod průměrem nebo na něm |
| průměrná | strop ≈ průměr |
| vysoká | dovolí nadprůměr, pokud stačí dovednost a skóre |
| výjimečná | dovolí špičku; bez dovednosti se nevyužije |

Číselná škála 0–100 vs. jen stupně je otázka u kvality. Opotřebení snižuje `Kvalita` kusu, a tím i strop.

## Které dovednosti nástroj obsluhuje (návrh)

| Parametr | Typ | Význam |
|---|---|---|
| `DovednostiObsluhy` | seznam id dovedností | Při kterých činnostech se nástroj počítá do vzorce (a do stropu). |

Příklady (ne rozhodnutí): `sekera` → `drevorubectvi` (případně stavitelství); `krumpac` / `ryc` → `tezba`; `motyka`, `srp` → `pestovani`; `kladivo` → řemesla / `stavitelstvi`. Ruka (`ruka`) je nouzový nástroj s nízkým stropem — činnost jde zkusit, kvalita zůstane nízko.

## Vazby

- → [Rostliny](../Rostliny/_PARAMETRY.md) / produkty: sekera → `drevo`, srp nebo ruce → zrno a vlákna, motyka → záhon (zelenina, obiloviny).
- → [Suroviny](../Suroviny/_PARAMETRY.md): krumpáč / rýč → kámen, hlína, jíl, písek, rudy; třída nástroje z T01 jako minimum.
- → [Budovy](../Budovy/_PARAMETRY.md): kladivo a výroba nářadí v dílně.
- → [Postava](../Postava/_PARAMETRY.md) / [Dovednosti](../Postava/Dovednosti_PARAMETRY.md): držený nástroj, `DovednostiObsluhy`.
- → [Kvalita](../Spolecne/Kvalita_PARAMETRY.md): `Kvalita` kusu = strop výsledku.
- → [Obchod](../Obchod/_PARAMETRY.md): prodej a koupě nářadí.

## Příklad (návrh, ne rozhodnutí)

`sekera` třídy `kamen` nebo vyšší kácí `Listnac` / `Jehlicnan` a dává produkt `drevo`.

## Otevřené otázky

1. Převzít třídy `ruka` → `ocel` ze studie těžby i pro rostliny, nebo mít u rostlin jen typ nástroje bez třídy kovu?
2. Může být nářadí zároveň zbraní, nebo jsou to vždy dvě položky?
3. Opotřebení a oprava: ano / ne, a kde se opravuje?
4. Je třída materiálu (`kamen` … `ocel`) totéž co strop kvality, nebo dvě nezávislé osy (z čeho je nástroj vs. jak dobře je udělaný)?
