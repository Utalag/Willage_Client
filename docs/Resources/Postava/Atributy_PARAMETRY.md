# Atributy postavy

Stav: **kostra**. Inspirace [Dračí doupě](../ZDROJE.md) (pět vlastností); herní text pravidel sem nepřebíráme. Detaily (rozsah, opravy, růst, napojení na skupiny dovedností) **doplnit později**.

## Seznam (návrh)

| Atribut | `Id` | Význam (jedním řádkem) |
|---|---|---|
| Síla | `sila` | Tělesná síla, těžká práce, nosnost. |
| Obratnost | `obratnost` | Pohyb, přesnost, jemná práce. **Návrh:** z ní se odvozuje `Zrucnost` živé bytosti (otevřené, viz [ZivaBytost](../Spolecne/ZivaBytost_PARAMETRY.md)). |
| Odolnost | `odolnost` | Výdrž, odolávání zátěži a nepohodě. |
| Inteligence | `inteligence` | Učení, znalosti, složitější postupy. |
| Charisma | `charisma` | Jednání s lidmi, smlouvání, služby. |

## Fond bodů dovedností (pravidlo)

Z atributů a **úrovně postavy** se počítá fond bodů, které hráč přiřazuje do [dovedností](Dovednosti_PARAMETRY.md) (Jan t1162):

- na **1. úrovni**: fond = **5 × atribut**
- na každé **sudé** úrovni (2, 4, 6, …): fond += **atribut**

```
fond = atribut × (5 + floor(UrovenPostavy / 2))
```

Který atribut do vzorce vstupuje (hlavní atribut skupiny, součet, průměr, jeden společný fond, nebo fondy po atributech), **doplnit později**.

Příklad (atribut 3): 1. úroveň → 15 bodů; 2. → 18; 4. → 21.

## Vazby

- ← [Postava](_PARAMETRY.md): nese atributy a `UrovenPostavy`.
- → [Dovednosti](Dovednosti_PARAMETRY.md): fond bodů k přiřazení.
- → [Živá bytost](../Spolecne/ZivaBytost_PARAMETRY.md): návrh — `Zrucnost` z obratnosti (otevřené).
- Stejný blok může platit i pro [NPC](../NPC/_PARAMETRY.md).

## Doplnit později

1. Přesné významy a vedlejší účinky atributů (nosnost, životy, …).
2. Rozsah hodnot a případné opravy.
3. Jak postava získává úroveň a jak rostou atributy.
4. Mapování atributů na skupiny dovedností; jeden fond, nebo oddělené.
5. Přesný převod obratnost → `Zrucnost` (návrh: odvozeno, není rozhodnutí).
