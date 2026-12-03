# Zadání: architektura simulace živých bytostí

- Pro: GPT (větev `gpt-navrhy`, složka tohoto tématu)
- Od: Willage-ideas, podle Jana
- Datum: 2026-12-03
- Výstup: `NAVRH.md` podle [SABLONA_NAVRHU.md](../SABLONA_NAVRHU.md) v této složce. **Bez implementačního kódu.**

## Kde číst podklady

Zdroj pravdy pro čtení je větev **`main`**. Před prací ji načti a `gpt-navrhy` podle potřeby rebase/merge z `main`.

**Dočasná výjimka:** `docs/Resources` v `main` ještě není. Žije na větvi **`docs-resources`** (stav, ze kterého vznikla i `gpt-navrhy`, typicky commit popisující potřeby zvěře a nestvůr) a čeká na Janovo schválení, než půjde do `main`. **Do té doby čti `docs/Resources` z `docs-resources`**, ne z `main` — v `main` ho neuvidíš. Až bude složka v `main`, výjimka padá a platí jen `main`.

Přečti nejméně:

- `docs/Resources/README.md` (základní pravidla, vazby, skupiny)
- `docs/Resources/Spolecne/ZivaBytost_PARAMETRY.md`
- `docs/Resources/NPC/_PARAMETRY.md` a `NPC/SpecialniNPC_PARAMETRY.md`
- `docs/Resources/Zivocichove/_PARAMETRY.md`
- `docs/Resources/Nestvury/_PARAMETRY.md`
- `docs/Resources/Obchod/_PARAMETRY.md`
- `docs/Resources/Postava/Dovednosti_PARAMETRY.md` (oddíl Učení) a `Atributy_PARAMETRY.md`
- `docs/Resources/ZDROJE.md` (citační styl; inspirace potřeb [39])

Navazuj na to, co už je zapsané. Nevytvářej konkurenční dokumentaci ani neměň níže uvedená pevná rozhodnutí.

## Úkol

Proveď **revizi** aktuálního `docs/Resources` a navrhni **architekturu simulace živých bytostí** — obecný rámec, jak se stavy, potřeby, chování a svět spojuje. Rozsah (vše obecně, bez konkrétních čísel prahů, ledaže už jsou v `docs/Resources` rozhodnutá):

1. **Společný základ stavů 0–100** pro živé bytosti (hlad, žízeň, únava, stres, štěstí, …; rysy povahy).
2. **Modulární potřeby a chování s prioritami** (u NPC už je pořadí: přežití → bezpečí a spánek → práce a obživa → sociální; u zvěře podle druhu).
3. **NPC a paměť jako rozšíření** (hlubší simulace je možná, protože vesničanů je málo; paměť, drby, vztahy, kronika, … — ne povinné jádro).
4. **Zvěř a nestvůry zjednodušeně** (podmnožina stavů, chování podle povahy, nebezpečnosti, stádovosti, stravy; nestvůry: teritorium, hlad k vesnici, strach z ohně/světla).
5. **Ekologie / populace** (jak se to může napojit na druhy a svět, obecně).
6. **Ekonomika vesnice a obchod mezi hráči** — hra je **multiplayer od začátku**.
7. **Speciální NPC a delegace správy**.
8. **Učení** (strop žáka = úroveň učitele − 5; učí hráč nebo poslání k jinému hráči / NPC).
9. **Odchod a příchod NPC** (nejsou trvalou součástí vesnice).
10. **Napojení na svět / geologii** (opatrně: geologie je v aktuálním konceptu odložená; rovný terén + vegetace jako data; nenavrhuj kopání jako hotové rozhodnutí).
11. **Časování simulace a výkon** — málo NPC, pathfinding jako známé riziko.

V návrhu uveď, které soubory `docs/Resources` by se později doplnily, a co má Willage-ideas ověřit.

## Pevná rozhodnutí (neměnit)

Toto Jan už rozhodl. V návrhu to **ber jako dané**, nerozporuj ani „vylepšuj proti tomu“:

- **Specializace:** jedna postava se nenaučí vše; výsledek práce je z **dovednosti × nářadí**, nástroj výsledek zastropuje.
- **Kvalita** je důležitý parametr (default z dovednosti a nástroje, volitelná minihra, strop nástroje).
- **Atributy** postavy: inspirace Dračí doupě (síla, obratnost, odolnost, inteligence, charisma); fond bodů dovedností z atributu a úrovně. Herní text pravidel DrD se nepřebírá.
- **Multiplayer od začátku.**
- **Málo NPC** ve vesnici (umožňuje hlubší simulaci, zmírňuje pathfinding).

Další už zapsaná pravidla v `docs/Resources` (učení − 5, ruka jako nejnižší nářadí, chov jako blok, …) taky nepřepisuj, leda bys v otevřených otázkách navrhl sladění a nechal rozhodnutí Janovi.
