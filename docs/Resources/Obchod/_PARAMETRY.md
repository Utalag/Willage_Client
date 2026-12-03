# Skupina: Obchod

Stav: **kostra**. V kódu není. Drží pohromadě [základní pravidlo](../README.md) specializace × nástroj: nikdo nedosáhne špičkové kvality ve všem, takže má smysl prodávat **výrobky**, **nástroje** a **služby** (práci specialisty, **učení**).

Cena se odvíjí od [kvality](../Spolecne/Kvalita_PARAMETRY.md) a vzácnosti. Měna a trh (hráč–hráč, NPC, vývěska) nejsou rozhodnuté. **Učení** je obchodovatelná služba: hráč může vesničana poslat do učení k jinému hráči za úplatu nebo směnou, nebo ho učit sám (t1174; pravidlo a strop v [Učení](../Postava/Dovednosti_PARAMETRY.md#učení)). Kdo neumí [postup](../Spolecne/Zdroje_PARAMETRY.md), koupí výsledek nebo službu; [crafting](../Vyrobky/_PARAMETRY.md) pak neřeší, kudy materiál do zásob přišel.

## Parametry (návrh)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Id` nabídky | string | — | — | Konkrétní nabídka nebo typ zboží. |
| `Typ` | enum | — | `vyrobek`, `nastroj`, `surovina`, `sluzba` | Co se směňuje. `surovina` / `vyrobek` tu zatím drží prvotní členění; cílově jde o [materiál](../Spolecne/Materialy_PARAMETRY.md). Služba = práce s danou [dovedností](../Postava/Dovednosti_PARAMETRY.md) (a typicky s nářadím poskytovatele), nebo **učení** (předání dovednosti žákovi, strop učitel − 5). |
| `Predmet` | vazba | — | — | Id položky (produkt, nářadí, surovina) nebo druh práce. |
| `Kvalita` | viz kvalita | — | z instance | Kvalita nabízeného kusu / slíbená kvalita služby (strop nástroje poskytovatele pořád platí). |
| `Vzacnost` | enum? | — | `bezna`, `vzacna`, … | Vedle kvality ovlivňuje cenu. Návrh. |
| `Cena` | ? | ? | *f*(kvalita, vzácnost, nabídka) | Jednotka měny není rozhodnutá. |

## Vazby

- ← [Kvalita](../Spolecne/Kvalita_PARAMETRY.md): cena a slíbená úroveň služby.
- ← [Suroviny](../Suroviny/_PARAMETRY.md), [produkty rostlin](../Rostliny/Produkty/_PARAMETRY.md), [Výrobky](../Vyrobky/_PARAMETRY.md), [části](../Spolecne/Casti_PARAMETRY.md), [Naradi](../Naradi/_PARAMETRY.md), [Vybaveni](../Vybaveni/_PARAMETRY.md): zboží.
- ← [Dovednosti](../Postava/Dovednosti_PARAMETRY.md): služba specialisty (např. bourání na určené porce); [učení](../Postava/Dovednosti_PARAMETRY.md#učení) jako služba (úplata nebo směna, i mezi hráči). Důvod trhu: body do dovedností nestačí na všechno.
- ← [Postava](../Postava/_PARAMETRY.md) / [NPC](../NPC/_PARAMETRY.md): prodávající a kupující. Běžní vesničané kupují podle peněz a prodávají přebytky; lze je poslat do učení jako předmět služby. [Speciální NPC](../NPC/SpecialniNPC_PARAMETRY.md) mají i sortiment a služby (později mzda za delegaci).

## Příklad (návrh, ne rozhodnutí)

Kovář s vysokou dovedností a kvalitním kladivem prodá nadprůměrnou sekeru. Dřevorubec bez takové sekery z ní kácením nedostane víc než průměrné dřevo, dokud si ji nekoupí nebo nenechá kácet specialistu.

Jiný hráč (návrh) přijme vesničana do učení kovářství za úplatu nebo směnu; strop je o pět úrovní pod učitelem. Po dobu učení je vesničan u něj, ne doma.

## Otevřené otázky

1. Měna (zlaťáky, barter, obojí)?
2. **Částečně (t1170 / t1171):** NPC se trhu účastní (nákup, prodej, služby, sortiment speciálních). Otevřené: vývěska, obchod jen s hráčem, nebo i mezi NPC?
3. Jak se do ceny promítne vzácnost oproti kvalitě?
4. Lze prodat slib služby dopředu (zakázka), nebo jen hotový výrobek?
5. **Učení mezi hráči (t1174):** jaká je **záruka / návrat** vesničana poslaného do učení k jinému hráči (povinnost vrátit, záloha, riziko že zůstane)? Co žák u cizího učitele mezitím dělá?
