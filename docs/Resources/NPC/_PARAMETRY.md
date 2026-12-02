# Skupina: NPC

Stav: **kostra**. V kódu vesničané ještě nejsou. Směr: budovatelská vesnice (práce, potřeby, později obchod).

Skupina **dědí** [kvalitu](../Spolecne/Kvalita_PARAMETRY.md): výsledek práce je *f*(dovednosti, kvalita nářadí, herní skóre činnosti, volitelně kvalita vstupu); nástroj výsledek zastropuje.

NPC **není taxon**. Taxonomický druh (člověk) patří do [Živočichové](../Zivocichove/_PARAMETRY.md); zde je herní role (`Role = npc`), práce a potřeby.

## Parametry definice a instance (návrh)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Id` druhu | string | — | — | Typ vesničana nebo role. |
| `Nazev` | string | — | — | Jméno nebo typ. |
| `Prace` | vazba | — | — | Druh práce / budova. |
| Potřeby | seznam | — | jídlo, spánek, … | Co NPC spotřebovává (plody, zrno, voda, přístřešek). |
| Inventář | seznam | — | ? | Zda má vlastní inventář. |

## Vazby

- → [Budovy](../Budovy/_PARAMETRY.md): pracoviště a bydlení.
- ← [Rostliny/Produkty](../Rostliny/Produkty/_PARAMETRY.md): jídlo (`plody`, `zrno`).
- ← [Suroviny](../Suroviny/_PARAMETRY.md): `voda`; suroviny, které zpracovává v práci.
- → [Zivocichove](../Zivocichove/_PARAMETRY.md): druh, ke kterému se role váže.
- → [Dovednosti](../Postava/Dovednosti_PARAMETRY.md): stejné dovednosti jako postava; služba v obchodě.
- → [Postava](../Postava/_PARAMETRY.md): zadávání práce, později [obchod](../Obchod/_PARAMETRY.md).

## Příklad (návrh, ne rozhodnutí)

Dřevorubec má práci u stromů / skladu dřeva a potřebuje jídlo a spánek.

## Otevřené otázky

1. Jsou NPC jen pracovní síla, nebo mají i vlastní život (návštěvy, obchod, nálada)?
2. Jak se přidělují práce — ručně, nebo automaticky podle budov?
