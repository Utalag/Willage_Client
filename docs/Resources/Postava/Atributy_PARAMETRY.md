# Atributy postavy

Stav: **kostra**. Inspirace [Dračí doupě](../ZDROJE.md) ([22](../ZDROJE.md), obecné principy [41](../ZDROJE.md)); herní text pravidel sem nepřebíráme. Rozsah, opravy a růst atributů **doplnit později**. Souhrn: [Principy postavy](../Principy/Postava_PRINCIPY.md).

## Seznam (návrh)

| Atribut | `Id` | Význam (jedním řádkem) |
|---|---|---|
| Síla | `sila` | Tělesná síla, těžká práce, nosnost. |
| Obratnost | `obratnost` | Pohyb, přesnost, jemná práce. **Návrh:** z ní se odvozuje `Zrucnost` živé bytosti (otevřené, viz [ZivaBytost](../Spolecne/ZivaBytost_PARAMETRY.md)). |
| Odolnost | `odolnost` | Výdrž, odolávání zátěži a nepohodě. |
| Inteligence | `inteligence` | Učení, znalosti, složitější postupy. |
| Charisma | `charisma` | Jednání s lidmi, smlouvání, služby. |

## Fondy bodů dovedností (dočasné pravidlo)

**Rozhodnuto (3. 12. 2026), dočasně** — dokud pravidlo nenahradíme lepším.

Každý z pěti atributů má **vlastní fond** bodů. Body z fondu jdou **jen do [dovedností](Dovednosti_PARAMETRY.md) pod tím atributem**. Vzorec je stejný jako dřív (t1162), ale počítá se **z hodnoty toho jednoho atributu**, ne z jednoho společného fondu:

- na **1. úrovni**: `fond(A) = 5 × hodnota(A)`
- na každé **sudé** úrovni postavy (2, 4, 6, …): `fond(A) += hodnota(A)`

```
fond(A) = hodnota(A) × (5 + floor(UrovenPostavy / 2))
```

Příklad (síla 3): fond síly na 1. úrovni → 15 bodů; na 2. → 18; na 4. → 21. Tyto body nelze dát do dovednosti pod jiný atribut.

Stejný princip platí i pro [NPC](../NPC/_PARAMETRY.md).

## Vazby

- ← [Postava](_PARAMETRY.md): nese atributy a `UrovenPostavy`.
- → [Dovednosti](Dovednosti_PARAMETRY.md): pět fondů; body jen do dovedností pod příslušným atributem.
- → [Povolání](Povolani_PARAMETRY.md): úroveň postavy (spolu s atributy) je předpoklad k učení povolání.
- → [Živá bytost](../Spolecne/ZivaBytost_PARAMETRY.md): návrh — `Zrucnost` z obratnosti (otevřené).
- Stejný princip fondů platí i pro [NPC](../NPC/_PARAMETRY.md).

## Doplnit později

1. Přesné významy a vedlejší účinky atributů (nosnost, životy, …).
2. Rozsah hodnot a případné opravy.
3. Jak postava získává úroveň a jak rostou atributy.
4. **Částečně rozhodnuto (3. 12. 2026):** fondy jsou **oddělené po atributech** (dočasné pravidlo). Otevřené: **mapování** konkrétních dovedností na atributy.
5. Přesný převod obratnost → `Zrucnost` (návrh: odvozeno, není rozhodnutí).
