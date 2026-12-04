# Atributy postavy

Stav: **kostra**. Inspirace [Dračí doupě](../ZDROJE.md) ([22](../ZDROJE.md), obecné principy [41](../ZDROJE.md)); složení stupně a bonusu a odvozené hodnoty jsou rozhodnutí z 3. 12. 2026, inspirace směru i [42](../ZDROJE.md). Herní text pravidel, tabulky a čísla sem nepřebíráme. Souhrn: [Principy postavy](../Principy/Postava_PRINCIPY.md).

## Seznam (návrh)

Základních atributů je **právě pět**. Další základní se nezavádějí; ostatní veličiny se z těchto pěti **dopočítávají** (viz níže).

| Atribut | `Id` | Význam (jedním řádkem) |
|---|---|---|
| Síla | `sila` | Tělesná síla, těžká práce, nosnost. |
| Obratnost | `obratnost` | Pohyb, přesnost, jemná práce. **Návrh:** z ní se odvozuje `Zrucnost` živé bytosti (otevřené, viz [ZivaBytost](../Spolecne/ZivaBytost_PARAMETRY.md)). |
| Odolnost | `odolnost` | Výdrž, odolávání zátěži a nepohodě. |
| Inteligence | `inteligence` | Učení, znalosti, složitější postupy. |
| Charisma | `charisma` | Jednání s lidmi, smlouvání, služby. |

## Složení atributu: stupeň a bonus

**Rozhodnuto (3. 12. 2026).** Každý ze pěti atributů se skládá ze **stupně** a **bonusu**.

- **Stupeň** je základní hodnota atributu u instance (postava, NPC, jiná bytost se stejným modelem). Typický **rozsah stupně** může nést [definice rasy / druhu](Rasy_PARAMETRY.md).
- **Bonus** je **tabulková hodnota odvozená od stupně**. Tabulka bude **naše**; zatím je tu jen zástupné místo, **bez čísel**.

Rozsahy stupňů a konkrétní tabulku bonusů doplnit později.

## Odvozené hodnoty

**Rozhodnuto (3. 12. 2026).** Všechny **ostatní** (odvozené) hodnoty se počítají z **pěti základních atributů** a **tabulek**. Tabulky jsou naše, navrhneme je později — sem patří jen místo v pravidlech, bez čísel.

Seznam odvozených veličin není uzavřený. Kandidáti (ne rozhodnutí): nosnost, rychlost, zručnost, **vitalita / životy**, **útok**, **obrana**, **pohyblivost**, **vytrvalost**. Přesný výčet a vzorce jsou v [Popisu tvora](../Spolecne/Tvor_PARAMETRY.md) a doplní se později.

## Fondy bodů dovedností (dočasné pravidlo)

**Rozhodnuto (3. 12. 2026), dočasně** — dokud pravidlo nenahradíme lepším.

Každý z pěti atributů má **vlastní fond** bodů. Body z fondu jdou **jen do [dovedností](Dovednosti_PARAMETRY.md) pod tím atributem**. Vzorec je stejný jako dřív (t1162), ale počítá se **z hodnoty toho jednoho atributu**, ne z jednoho společného fondu:

- na **1. úrovni**: `fond(A) = 5 × hodnota(A)`
- na každé **sudé** úrovni postavy (2, 4, 6, …): `fond(A) += hodnota(A)`

```
fond(A) = hodnota(A) × (5 + floor(UrovenPostavy / 2))
```

Příklad (síla ve stupni 3): fond síly na 1. úrovni → 15 bodů; na 2. → 18; na 4. → 21. Tyto body nelze dát do dovednosti pod jiný atribut. Zda je ve vzorci „hodnota“ právě **stupeň**, nebo něco jiného, je otevřené. Úroveň se získává **zkušenostmi za všemožné činnosti**; při vzestupu se fond **přepočítá** (u NPC **stejným pravidlem**) a u hráčovy postavy body do dovedností rozděluje **hráč**, u NPC plán rozvoje podle **zaměření** (P15).

Stejný princip platí i pro [NPC](../NPC/_PARAMETRY.md).

## Vazby

- ← [Postava](_PARAMETRY.md): nese atributy (stupeň a bonus) a `UrovenPostavy`.
- ← [Rasy](Rasy_PARAMETRY.md): definice rasy / druhu může určit rozsah stupňů; instance nese konkrétní stupeň a z něj bonus.
- → [Dovednosti](Dovednosti_PARAMETRY.md): pět fondů; body jen do dovedností pod příslušným atributem.
- → [Povolání](Povolani_PARAMETRY.md): úroveň postavy (spolu s atributy) je předpoklad k učení povolání.
- → [Popis tvora](../Spolecne/Tvor_PARAMETRY.md), [Moduly](../Spolecne/Moduly_PARAMETRY.md): odvozené hodnoty (životy z `uroven_vitalita` a odolnosti, útok, obrana, pohyb) z atributů a tabulek; použitelnost modulů podle druhu.
- → [Živá bytost](../Spolecne/ZivaBytost_PARAMETRY.md): návrh — `Zrucnost` z obratnosti (otevřené); zapadá mezi odvozené hodnoty.
- Stejný princip fondů platí i pro [NPC](../NPC/_PARAMETRY.md).

## Doplnit později

1. Přesné významy atributů a **seznam odvozených hodnot** (nosnost, životy, …) — bez čísel, dokud nebudou naše tabulky.
2. Rozsahy **stupňů** a **tabulka bonusů** (naše, později).
3. **Rozhodnuto (t1213 / t1216 / t1217):** úroveň se získává zkušenostmi za všemožné činnosti; při vzestupu se fond přepočítá **stejným pravidlem** u postavy i NPC, u hráče body rozděluje hráč, u NPC plán podle **zaměření**. Otevřené: váhy činností, seznam zaměření a jak **rostou atributy** (stupně).
4. **Částečně rozhodnuto (3. 12. 2026):** fondy jsou **oddělené po atributech** (dočasné pravidlo). Otevřené: **mapování** konkrétních dovedností na atributy; co ve vzorci fondu je **hodnota** (stupeň, nebo něco jiného); zda rasa fond ještě nějak upravuje.
5. Přesný převod obratnost → `Zrucnost` (návrh: odvozeno, není rozhodnutí).
