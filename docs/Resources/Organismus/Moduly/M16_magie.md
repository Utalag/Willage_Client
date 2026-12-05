# M16 Magie (odloženo) — `magie`

> Přesunuto z `Organismus.md` (stav `faaac03`) a `Moduly_navrh.md` dne 2026-12-05 (Willage-ideas). V „Odsouhlasená rozhodnutí“ je jen to, co Jan odsouhlasil (s datem a zprávou). Vše ostatní je označeno „návrh, čeká na potvrzení“. Jména typů jsou už obecná (`Organism*`).

## Účel

Magická zásoba, magické vlastnosti.

## Definice (druh) — `magie.definice`

`Magicke`, zdroj many.

## Genetika (individuální korekce) — `magie.genetika`

Zatím prázdný slot (vzorec dědičnosti je odložen). Navržená korekce, čeká na potvrzení: vrozený talent.

## Instance (herní data jedince) — `magie.instance`

aktuální `Mana`.

## Rozhraní

Princip (odsouhlaseno 2026-12-05, Jan, t1303u; viz [Organismus.md](../Organismus.md)): modul má v C# vlastní rozhraní pro definici, genetiku, instanci a výpočet výsledných hodnot. Ostatní systémy s modulem pracují jen přes něj a přes fasádu entity, nikdy přímo s jeho daty.

Co modul nabízí ostatním (jen popis, bez kódu; **návrh, čeká na potvrzení**): zatím nic (odloženo; rezervované `Id`).

## Závislosti

M1, M2 (atribut podle povolání), M11. **První:** ne.

## Odsouhlasená rozhodnutí

Z `Moduly_navrh.md`:

- **Odloženo 2026-12-05 (Jan, t1293u):** magie zatím stranou, je příliš komplexní; modul zůstává jen jako rezervované `Id`.

## Návrhy čekající na potvrzení

Zatím žádné samostatné návrhy (viz „Chybějící parametry“ — také návrh, čeká na potvrzení).

## Chybějící parametry

**Návrh, čeká na potvrzení.** Parametry, které skutečný organismus potřebuje a které nejsou ani v Organismu, ani ve `Spolecne` (inspirace: biologie, etologie, DrD, RimWorld, Dwarf Fortress, Crusader Kings; názvy pracovní).

- `ManaRegenRate` a `ManaSource` — nový; regenerace many je v Organismu „doplnit“.
- `SpellList` / `Spellbook` a `CastingFatigue` — nový; kouzla a cena kouzlení.
- `MagicResistance` / `MagicSensitivity` — nový; tvor vnímá a odolává magii (vazba na kódy C–P).
- `ManaBurn` / `MagicCorruption` — nový; riziko přetížení magií.

## Otevřené otázky

- zda je `magie` modul, nebo konfigurace `atributy` / `boj`; tabulka many.
- [ ] Mana u živočichů (default 0)

## Podrobný model (přesunuto z Organismu.md)

Původní řádky `Organismus.md` @ `faaac03`: 453–456, 464, 501–502, 511, 2178–2184. Vlastnictví polí (`Owner`: Species / Genetics / Instance) je v tabulkách u každého pole.

### Čísla (uložená vs dopočet) (výřez pro tento modul)

| Parametr | Typ | Rozsah | Storage |
| --- | --- | --- | --- |
| Mana | Float | tabulka později (u zvířat často 0) | stored |

### Doplnit (výřez pro tento modul)

- Mana u živočichů (default 0, pokud druh není magický)

#### Mana

Zásoba magické energie.

- Tabulka many **časem** — vázaná na **Inteligenci** nebo **Obratnost** podle **hlavního povolání** (mag vs. …).  
- Doplnit: které povolání → který atribut; regenerace; vztah k magickým: ano/ne.
