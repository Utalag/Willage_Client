# Dovednosti

Stav: **předběžný náhled**, ne rozhodnutí. Čeká na Jana.

**Základní pravidlo** (viz [../README.md](../README.md)): hráči se mají **specializovat**. **Jedna postava se nemůže naučit všechny dovednosti** — musí si vybrat (návrh limitu: **body dovedností** a/nebo **maximum specializací**). Vyšší specializace odemyká **lepší recepty** a vyšší **výtěžnost** a umí organismus **rozdělit na části** (alchymista vidí kořen, list, květ, semeno, kůru, žlázu, krev, kosti, …). Výsledek (kvalita i výtěžnost) je funkce dovedností, kvality nářadí a [herního skóre](../Spolecne/Kvalita_PARAMETRY.md) činnosti. Podprůměrný nástroj výsledek **zastropuje** na průměr — vysoká dovednost se špatným nástrojem nestačí. Proto vzniká [obchod](../Obchod/_PARAMETRY.md) s výrobky, nástroji i službami. Zjednodušený realismus.

Kdokoli může zkusit kteroukoli činnost **i bez dovednosti**, jen s velmi nízkou šancí na úspěch a typicky nízkým výnosem i kvalitou. Stejný seznam platí pro [postavu](_PARAMETRY.md) i [NPC](../NPC/_PARAMETRY.md).

## Parametry (návrh)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Id` | string | — | snake_case | Např. `pestovani`, `drevorubectvi`. |
| `Uroven` | int? | — | od 0 (žádná) nahoru | Jak dobře to postava umí. Stupnice není rozhodnutá. Odemyká recepty od určité úrovně. |
| `Zkusenosti` | číslo? | — | 0 | Postup k další úrovni. |
| Růst | — | — | učením / používáním | Návrh: hlavně praxe, případně učitel NPC. Rychlost ani zapomínání nejsou rozhodnuté. |
| `OdemceneRecepty` | seznam vazeb | — | podle `Uroven` | Lepší recepty ([Výrobky](../Vyrobky/_PARAMETRY.md): lektvary, nápoje, jídlo, nářadí, stavby) jen od dané úrovně. |

## Skupiny činností (první náčrt)

| Skupina | Příklad dovedností | Typický výstup |
|---|---|---|
| Pěstování | setí, sklizeň, péče o záhon / sad | výnos a kvalita úrody |
| Dřevorubectví | kácení, zpracování dřeva | `drevo`, kvalita kusu |
| Těžba | kopání, rýžování | suroviny; později Mineralogie (určení) |
| Vaření | příprava jídla, nápoje | kvalita pokrmu / nápoje, výživa / efekty |
| Alchymie | oddělení částí organismu, lektvary | [části](../Spolecne/Casti_PARAMETRY.md) jako ingredience, [lektvary](../Vyrobky/Lektvary/_PARAMETRY.md) |
| Řemesla | kování, tkaní, hrnčířství, tesařina | nářadí, vybavení, výrobky |
| Stavitelství | stavba a oprava budov | kvalita stavby |
| Lov | stopařství, lov zvěře | kořist |
| Boj | zacházení se zbraní | až bude boj |

Seznam je záměrně hrubý. Poddovednosti zatím nezavádíme.

## Návrh vztahů

Bez dovednosti není šance nula, ale strop i výtěžnost zůstanou nízko.

```
uspech         ≈ f(dovednosti…, nastroj, SkoreCinnosti, podminky)   # základ > 0 i při úrovni 0
potencial      ≈ f(dovednosti…, SkoreCinnosti, KvalitaVstupu, podminky)
vytaznost      ≈ f(potencial, …)
KvalitaVysledek = min(potencial, stropNastroje)
```

- `stropNastroje` z kvality použitého nářadí: podprůměrný nástroj → **nejvýš průměrná** kvalita, i při vysoké dovednosti a vysokém skóre.
- Kvalitní výsledek chce **dovednost i nástroj** (a slušné herní skóre).
- V jedné akci může vstoupit **více dovedností** a **více nástrojů** (slučování je otázka).
- Přesný vzorec a váhy: [Kvalita](../Spolecne/Kvalita_PARAMETRY.md).
- Specializace **odhaluje části** druhu ([Casti](../Spolecne/Casti_PARAMETRY.md)) a **odemyká recepty** ([Vyrobky](../Vyrobky/_PARAMETRY.md)).
- Limit: postava si musí vybrat; nikdo neobsáhne všechny skupiny ve špičce (trh).

## Vazby

- → [Kvalita](../Spolecne/Kvalita_PARAMETRY.md): dovednosti a skóre jsou vstupy vzorce; nástroj je strop.
- → [Naradi](../Naradi/_PARAMETRY.md): typ, třída a kvalita nástroje; nástroj uvádí, které dovednosti obsluhuje.
- → [NPC](../NPC/_PARAMETRY.md): stejné dovednosti; služba (práce) se dá nabízet v [Obchodu](../Obchod/_PARAMETRY.md).
- → [Budovy](../Budovy/_PARAMETRY.md): dílna / pole jako místo praxe a odemčených receptů.
- → [Suroviny](../Suroviny/_PARAMETRY.md) a [produkty rostlin](../Rostliny/Produkty/_PARAMETRY.md): výtěžnost a kvalita.
- → [Části](../Spolecne/Casti_PARAMETRY.md): odhalení a zisk podčástí rostlin a živočichů.
- → [Výrobky](../Vyrobky/_PARAMETRY.md): odemčení receptu úrovní (`UrovenMin`).

## Otevřené otázky

1. Jedna dovednost na skupinu (pěstování), nebo hned jemnější (sázení / sklizeň)?
2. Stupnice úrovně (0–5, 0–100, pojmenované stupně)?
3. Jde bez správného nářadí vždy aspoň zkusit (`ruka`), nebo jsou činnosti s nástrojem jako podmínkou?
4. Limit: **body dovedností**, **maximum specializací**, nebo obojí? Zapomíná se nepoužívaná dovednost? (Jedna postava se nemá naučit všechno — to je pravidlo, ne otázka; otázka je jen tvar limitu.)
5. Učí NPC postavu, nebo jen společná praxe?
6. Je `alchymie` samostatná dovednost, nebo větev vaření / řemesla?
