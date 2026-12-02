# Druh: Smrk ztepilý (Picea abies)

Úroveň: **druh**. Rodič: [Smrk](../_PARAMETRY.md). Typický příklad C# `Jehlicnan` v konceptu vegetace.

## Identifikace

| Parametr | Hodnota |
|---|---|
| `Id` | `smrk_ztepily` |
| `Nazev` | Smrk ztepilý |
| `NazevLatinsky` | Picea abies |
| `KonceptCs` | `Jehlicnan` (dědí) |

## Dědí

`UzitkovaKategorie = strom`, produkt `drevo`, základ `PolomerKmeneM` 0,28, nářadí `sekera`, fáze a měřítko z říše (včetně většího měřítka solitéra).

## Přidává

Žádný přepis proti rodu u vizuálu. Stanoviště a vlhkost viz pěstování (lesnická podmnožina) níže.

## Příklad instance (koncept vegetace)

`Faze = Dospely`, `Meritko ≈ 1,1`, kácení sekerou → `drevo`. Rozmístění podle značky `strom` a polí `ShlukuJehlicnan` / `SoliteruJehlicnan`.


## Výživa

Jedlá část v první sadě není (hlavní produkt `drevo`). Výhonky nebo čaj z jehličí sem nedáváme. Schéma výživy: [Spolecne/Vyziva_PARAMETRY.md](../../../../../../Spolecne/Vyziva_PARAMETRY.md).

## Pěstování (lesnická podmnožina)

Schéma: [Spolecne/Pestovani_PARAMETRY.md](../../../../../../Spolecne/Pestovani_PARAMETRY.md). Zdroje: [ZDROJE.md](../../../../../../ZDROJE.md). Čísla výnosu m³/ha a sponu výsadby tu bez přímého zdroje nedávám.

| Parametr | Hodnota (přibližně) |
|---|---|
| `Zemina` | nejlépe vlhká písčitohlinitá až hlinitá, rovnoměrná vlhkost; snáší i těžší hlíny a písky, **pokud jsou vlhké**; na suchých chudých půdách zasychá [21]. Vazba `hlina` + vláha, ne suchý `pisek`. |
| `Uzivnost` | `nizka` až `stredni` (není náročný na horninu, rozhoduje vlhkost) [21] |
| `ZpusobMnozeni` | `vysev` nebo `sazenice` |
| `Zivotnost` | `drevina` |
| `Podnebi` | krátká, chladnější vegetační sezóna; teplo a suchý vzduch mu nesvědčí, v nižších polohách bývá zranitelnější [21] |
| `PotrebaVody` | `vysoka` a rovnoměrná; mělké kořeny, suché léto je limituje; nadbytek vláhy (i rašeliniště) snáší lépe než sucho [21] |
| `PotrebaSvetla` | v mládí snáší zástin, později světlomilnější [21] |
| `MrazuvzdornostC` | tuhé zimní mrazy dospělý porost obvykle neomezují; nebezpečnější jsou pozdní a podzimní mrazy na výhony a sníh / námraza [21] — číselný práh zdroj neuvádí |
| `SkudciChoroby` | zástupný seznam (kůrovci, václavka, …) — bez mechaniky |

