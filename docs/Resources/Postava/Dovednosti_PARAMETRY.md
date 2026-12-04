# Dovednosti

Stav: **předběžný náhled** seznamu činností; fondy a vztah k povolání jsou zapsané podle Jana (3. 12. 2026). Souhrn: [Principy postavy](../Principy/Postava_PRINCIPY.md).

**Základní pravidlo** (viz [../README.md](../README.md)): hráči se mají **specializovat**. **Jedna postava se nemůže naučit všechny dovednosti** — musí si vybrat. Limit je **přiřazování bodů do dovedností**.

**Dočasné pravidlo (3. 12. 2026):** každý [atribut](Atributy_PARAMETRY.md) má **vlastní fond** (na 1. úrovni **5 × hodnota atributu**, na každé sudé úrovni postavy **+ hodnota téhož atributu**). Body z fondu jdou **jen do dovedností pod tím atributem**. Součet `BodyPridelene` u dovedností jednoho atributu nesmí překročit jeho fond. **Zkušenosti** z všemožných činností (práce, výroba, učení, průzkum, boj, …) zvyšují hlavní úroveň. Při vzestupu se fond přepočítá **stejným pravidlem** u postavy i NPC: u hráčovy postavy body rozděluje **hráč**, u NPC **plán rozvoje** podle **zaměření**, které hráč zvolí (ne konkrétní body) — P15. Zapomínání a volný respec mimo vzestup úrovně zůstávají otevřené. Pravidlo platí, dokud ho nenahradíme lepším.

Dovednosti se učí **doplňkově**, nad rámec [povolání](Povolani_PARAMETRY.md). Povolání z DrD se nepřebírají.

Úroveň dovednosti řídí **výtěžnost (%)**, **míru identifikace částí** organismu, **odemčení [postupů](../Spolecne/Zdroje_PARAMETRY.md)** a **přístup k navazujícím receptům**. Seznam postupů není součástí definice dovednosti (nový zdroj katalog dovedností nemění). Příklad: [řezník](#příklad-řezník) a [alchymista](../Spolecne/Casti_PARAMETRY.md).

Výchozí výsledek (kvalita i množství) je z **poměru dovedností a nářadí**. [Herní skóre](../Spolecne/Kvalita_PARAMETRY.md) je **volitelná minihra**: bez ní platí ten default; úspěch v ní může výsledek nad default zvednout (návrh: bonus, nástroj pořád zastropuje). Podprůměrný nástroj výsledek **zastropuje** na průměr — vysoká dovednost se špatným nástrojem nestačí. Proto vzniká [obchod](../Obchod/_PARAMETRY.md) s výrobky, nástroji i službami. Zjednodušený realismus.

Kdokoli může zkusit kteroukoli činnost **i bez dovednosti**, jen s velmi nízkou šancí na úspěch a typicky nízkým výnosem i kvalitou. Stejný seznam platí pro [postavu](_PARAMETRY.md) i [NPC](../NPC/_PARAMETRY.md).

## Parametry (návrh)

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Id` | string | — | snake_case | Např. `pestovani`, `drevorubectvi`, `reznictvi`. |
| `Atribut` | vazba | — | síla / obratnost / odolnost / inteligence / charisma | Pod který atribut (a tedy který fond) dovednost patří. Konkrétní mapování **doplnit později**. |
| `BodyPridelene` | int | bod | 0 až fond daného atributu | Body **přiřazené** do této dovednosti. Součet u dovedností téhož atributu nesmí překročit [fond toho atributu](Atributy_PARAMETRY.md). |
| `Uroven` | int? | — | od 0 (žádná) nahoru | Úroveň **dovednosti** (ne postavy); z přidělených bodů. Přesný převod doplnit později. Řídí výtěžnost, identifikaci částí a odemčení receptů. |
| `Zkusenosti` | číslo? | — | 0 | Případný postup. Jak postava stoupá v úrovni, doplnit později. |
| Růst | — | — | praxe / [učení](#učení) / vzestup úrovně | Praxe, nebo předání od učitele (strop = úroveň učitele − 5, t1173). Při vzestupu hlavní úrovně se do dovedností rozdělují body z přepočítaného fondu (P15). Zapomínání a volný respec mimo vzestup zůstávají otevřené. |
| `OdemceneRecepty` | seznam vazeb | — | podle `Uroven` | Lepší recepty ([Výrobky](../Vyrobky/_PARAMETRY.md): lektvary, nápoje, jídlo, nářadí, stavby) jen od dané úrovně. Identifikovaná část odemyká navazující recepty, neurčitý kus ne. |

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
| Lov | stopařství, lov zvěře | kořist (ještě nebouraná) |
| Řeznictví | bourání, identifikace porcí | výtěžnost; `maso_neurcite` nebo určené části (kyčle, plec, …) |
| Boj | zacházení se zbraní | až bude boj |

Seznam je záměrně hrubý. Poddovednosti zatím nezavádíme. Každá dovednost bude patřit pod **jeden atribut**; přiřazení skupin k atributům tu ještě není.

## Návrh vztahů

Bez dovednosti není šance nula, ale strop i výtěžnost zůstanou nízko.

```
default           = f(dovednosti…, naradi, KvalitaVstupu?)   # bez minihry; už z poměru dovednost × nářadí
potencial         = default + bonus(SkoreCinnosti)         # jen když hráč minihrou jde; návrh
vytaznost         = f(Uroven, …)                           # % z těla / rostliny; minihra může přihodit
KvalitaVysledek   = min(potencial, stropNastroje)
```

- Bez minihry platí `default`. Minihra je volitelná a může výsledek **nad default zvednout**. Návrh: bonus přičtený k defaultu, **nástroj pořád zastropuje** (otevřené, viz [Kvalita](../Spolecne/Kvalita_PARAMETRY.md)).
- `stropNastroje`: podprůměrný nástroj → **nejvýš průměrná** kvalita, i při vysoké dovednosti.
- Kvalitní výsledek chce **dovednost i nástroj**.
- V jedné akci může vstoupit **více dovedností** a **více nástrojů** (slučování je otázka).
- **Úroveň dovednosti** obecně řídí: (1) výtěžnost v %, (2) jak jemně jsou části identifikované, (3) které navazující recepty jdou použít. Platí u řezníka, alchymisty i jinde.
- Limit: body se přiřazují do dovedností z **fondu příslušného atributu** (dočasně: `fond(A) = hodnota(A) × (5 + floor(UrovenPostavy / 2))`). Příklad: síla 3 → 15 / 18 / 21 bodů **ve fondu síly** na 1. / 2. / 4. úrovni. Jeden fond nestačí na všechno pod daným atributem a pět fondů nestačí na všechny činnosti (trh).
- Dovednosti jsou **doplněk** k [povolání](Povolani_PARAMETRY.md), ne jeho náhrada.

## Příklad: Řezník

Dovednost `reznictvi`, vazba na [části živočicha](../Spolecne/Casti_PARAMETRY.md). Čísla výtěžnosti jsou **návrh**, ne balans.

| Úroveň `reznictvi` | Výtěžnost (návrh) | Identifikace částí |
|---|---|---|
| 0 (bez dovednosti) | omezená (návrh: jen zlomek těla, např. ~30 %) | jen neurčitý kus `maso_neurcite` |
| rostoucí | vyšší % | postupně určené porce |
| mistr | **celé** tělo (návrh: ~100 % využitelné hmoty) | kyčle, plec, žebra, vnitřnosti, kůže, kosti, tuk — každá se svou kvalitou |

V [vaření](../Vyrobky/_PARAMETRY.md) jde z určené porce (např. kyčle) udělat **lepší recept** než z `maso_neurcite`. Bez řeznictví kuchař dostane jen neurčitý kus, a tím i slabší sadu receptů — i kdyby uměl vařit výborně.

## Učení

Návrh, Jan t1173 a t1174.

Hráč i NPC může někoho **naučit činnost** — předat zkušenost v konkrétní dovednosti (učení jiných NPC, nebo předávání hráčských zkušeností). **Základní NPC (vesničané) se taky musí dovzdělávat** (t1174). Platí strop:

```
stropZaka = UrovenUcitele − 5
```

Žák se touhle cestou nedostane výš než o **pět úrovní níž**, než má vyučující. Pravidlo je obecné (učitel může být postava i NPC, žák taky); detaily níže jsou otevřené.

| Parametr | Typ | Jednotka | Rozsah / výchozí | Význam |
|---|---|---|---|---|
| `Ucitel` | vazba | — | [Postava](_PARAMETRY.md) / [NPC](../NPC/_PARAMETRY.md) | Kdo učí. |
| `Zak` | vazba | — | postava / NPC (vesničan i [speciální](../NPC/SpecialniNPC_PARAMETRY.md)) | Kdo se učí. |
| `Dovednost` | vazba | — | `Id` této dovednosti | Která činnost se předává. |
| `StropUceni` | int | úroveň | `UrovenUcitele − 5` | Nejvyšší úroveň, na kterou lze žáka tímto učením dostat. |
| `DobaUceni` | ? | — | — | Jak dlouho učení trvá. Otevřené. |
| `CenaUceni` | ? | měna / naturálie / směna | — | Úplata nebo směna, když je učení [obchodovatelná služba](../Obchod/_PARAMETRY.md). |
| `ZpusobUceni` | enum | — | viz níže | Jak se žák k učiteli dostane. |

**Způsoby** (t1174), strop učitele − 5 platí u všech:

1. **Učení hráčem** — hráč vesničana (nebo někoho jiného) učí sám.
2. **Poslání k jinému hráči** nebo k **NPC** — žák jde do učení za úplatu nebo směnou ([Obchod](../Obchod/_PARAMETRY.md)).
3. Už dříve: učení jako služba speciálního NPC a návrh, že správce při delegaci učí svěřené vesničany.

U vesničanů i speciálních NPC je učení vazba na tento oddíl.

## Vazby

- → [Kvalita](../Spolecne/Kvalita_PARAMETRY.md): dovednosti a skóre jsou vstupy vzorce; nástroj je strop.
- → [Naradi](../Naradi/_PARAMETRY.md): typ, třída a kvalita nástroje; nástroj uvádí, které dovednosti obsluhuje.
- → [NPC](../NPC/_PARAMETRY.md) (vesničané i [speciální](../NPC/SpecialniNPC_PARAMETRY.md)): stejné dovednosti; dovzdělávání vesničanů (učení hráčem, nebo poslání jinam); učení jako služba / součást delegace.
- → [Učení](#učení): strop žáka = úroveň učitele − 5; způsoby a platba (t1173, t1174).
- → [Obchod](../Obchod/_PARAMETRY.md): učení jako obchodovatelná služba (úplata nebo směna, i mezi hráči).
- → [Budovy](../Budovy/_PARAMETRY.md): dílna / pole jako místo praxe a odemčených receptů.
- → [Suroviny](../Suroviny/_PARAMETRY.md) a [produkty rostlin](../Rostliny/Produkty/_PARAMETRY.md): výtěžnost a kvalita (prvotní členění [katalogu materiálů](../Spolecne/Materialy_PARAMETRY.md)).
- → [Části](../Spolecne/Casti_PARAMETRY.md): odhalení a zisk podčástí rostlin a živočichů.
- → [Výrobky](../Vyrobky/_PARAMETRY.md): odemčení receptu úrovní (`UrovenMin`) — zápisy téhož [modelu postupů](../Spolecne/Zdroje_PARAMETRY.md).
- → [Zdroje a postupy](../Spolecne/Zdroje_PARAMETRY.md): dovednost je podmínka postupu, ne katalog zdrojů.
- ← [Atributy](Atributy_PARAMETRY.md): pět fondů; dovednost čerpá jen fond svého atributu.
- ← [Povolání](Povolani_PARAMETRY.md): dovednosti se učí nad rámec povolání.

## Otevřené otázky

1. Jedna dovednost na skupinu (pěstování), nebo hned jemnější (sázení / sklizeň)?
2. Stupnice úrovně (0–5, 0–100, pojmenované stupně)?
3. Jde bez správného nářadí vždy aspoň zkusit (`ruka`), nebo jsou činnosti s nástrojem jako podmínkou?
4. **Rozhodnuto (t1161 / t1162, upřesněno 3. 12. 2026 / t1213, t1216, t1217):** limit jsou body do dovedností; fondy jsou **po atributech** (5 × hodnota atributu na 1. úrovni, + táž hodnota na každé sudé úrovni) a u NPC platí **stejné pravidlo**. Úroveň se získává **zkušenostmi za všemožné činnosti**; při vzestupu se fond přepočítá, u hráče body rozděluje **hráč**, u NPC **plán rozvoje** podle **zaměření** (hráč volí jen zaměření, ne body). Pravidlo fondů je **dočasné**. Otevřené: mapování dovedností na atributy, váhy činností, seznam zaměření a pravidlo rozdělení v rámci zaměření, růst atributů, **zapomínání** a volný **respec** mimo vzestup úrovně.
5. **Rozhodnuto (t1173 / t1174):** učení má strop `UrovenUcitele − 5`; vesničané se dovzdělávají — učí je hráč sám, nebo je pošle k jinému hráči / NPC za úplatu či směnu. Otevřené: jak dlouho učení trvá; zda žák potřebuje body z fondu; zda k učení stačí umět tu činnost, nebo je potřeba i dovednost učitele; platí stejné pravidlo, když se hráč učí od NPC; co žák během učení jinde dělá a zda je záruka návratu — viz i [NPC](../NPC/_PARAMETRY.md) a [Obchod](../Obchod/_PARAMETRY.md).
6. Je `alchymie` samostatná dovednost, nebo větev vaření / řemesla? Je `reznictvi` oddělené od lovu?
7. Konkrétní prahy úrovně a procenta výtěžnosti u řezníka (tabulka výše je jen náčrt).
