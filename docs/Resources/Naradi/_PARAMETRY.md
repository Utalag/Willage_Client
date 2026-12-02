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

## Vazby

- → [Rostliny](../Rostliny/_PARAMETRY.md) / produkty: sekera → `drevo`, srp nebo ruce → zrno a vlákna, motyka → záhon (zelenina, obiloviny).
- → [Suroviny](../Suroviny/_PARAMETRY.md): krumpáč / rýč → kámen, hlína, jíl, písek, rudy; třída nástroje z T01 jako minimum.
- → [Budovy](../Budovy/_PARAMETRY.md): kladivo a výroba nářadí v dílně.
- → [Postava](../Postava/_PARAMETRY.md): držený nástroj.

## Příklad (návrh, ne rozhodnutí)

`sekera` třídy `kamen` nebo vyšší kácí `Listnac` / `Jehlicnan` a dává produkt `drevo`.

## Otevřené otázky

1. Převzít třídy `ruka` → `ocel` ze studie těžby i pro rostliny, nebo mít u rostlin jen typ nástroje bez třídy kovu?
2. Může být nářadí zároveň zbraní, nebo jsou to vždy dvě položky?
3. Opotřebení a oprava: ano / ne, a kde se opravuje?
