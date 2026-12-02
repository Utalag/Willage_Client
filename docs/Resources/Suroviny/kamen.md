# Surovina: Kámen

> Schéma parametrů: [_PARAMETRY.md](_PARAMETRY.md). Stav: **návrh**, čeká na Jana.

Základní stavební nerost. V katalogu těžby není klíč `kamen` — jsou tam `blok_horniny` (id 200, stavební kámen / kvádr, znovu položitelný) a `sterk` (id 201, štěrk / drcený kámen). Pro první sadu je tu jedna položka; rozdělení je otevřená otázka.

## Parametry

| Parametr | Hodnota (návrh) |
|---|---|
| `Id` | `kamen` |
| `Nazev` | kámen |
| `TypSuroviny` | `Nerost` |
| `KatalogSurovinaId` | — (příbuzné: 200 `blok_horniny`, 201 `sterk`) |
| `KatalogMaterialId` | podle horniny (žula, pískovec, vápenec, … v `materialy.csv`) |
| `JednotkaMnozstvi` | návrh: `m3` nebo `kg` |
| `Kusovy` | `false` v katalogu u obou příbuzných položek |
| `Skladovatelne` | ano |
| `Palivo` | ne |

## Vazby

- **Zdroj ve světě:** návrh — buňka terénu (kopání, odložené) nebo povrchový objekt (kameny nad terénem; studie `koncept-voxel-kameny` je zaparkovaná). V aktuální rovině zdroj není.
- **Nářadí:** typ `krumpac` (návrh). Minimální třída podle horniny z T01: měkké `kamen`, vápenec/pískovec `bronz`, žula/čedič `zelezo`.
- **Použití ve stavbách:** zdi, základy, sklad, cesty, později kamenné budovy. Vstupy navazujících receptů ve studii: stavební kámen jde do zděné stavby; štěrk do malty / výplně.
- **Použití v nářadí:** kamenná třída nástrojů (`nastroje.kamen` v T01) — hlavy nástrojů první úrovně nad `ruka`.
- **Zpracování:** drcení (`stoupa`, `mlyn`) dává štěrk / drť, až bude rozdělení položek.

## Otevřené otázky

1. Jedna položka `kamen`, nebo hned `blok_horniny` + `sterk`?
2. Povrchové kameny jako sběratelné objekty v první verzi bez kopání?
