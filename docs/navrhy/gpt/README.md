# Návrhy od GPT

Tato složka je **jediné místo**, kam ChatGPT v repozitáři [Utalag/Willage_Client](https://github.com/Utalag/Willage_Client) zapisuje. Pravidla níže platí vždy. Zdroj pravdy je GitHub, ne konverzace.

## Větve a oprávnění

| Kdo | Co smí |
|---|---|
| **GPT** | Číst z **`main`**. Zapisovat **jen** do této složky (`docs/navrhy/gpt/`) a **jen** na větvi **`gpt-navrhy`**. |
| **Willage-ideas** | Hodnotí návrhy (`HODNOCENI.md`). Odsouhlasené Janem zapracovává do `docs/Resources` (větev `docs-resources`). |
| **Willage-backend** | Merge do `main` **jen po Janově souhlasu**. |
| **Jan** | Jediný, kdo smí označit věc jako **schváleno**. |

GPT **nikdy** necommitne do `main`, do jiných složek, ani do jiných větví. **Neřeší merge** do `main` ani do `docs-resources`.

### Čtení = `main`

Zdroj pravdy **pro čtení** je větev **`main`**. Před každou prací:

1. Načti aktuální `main` (`git fetch origin main`).
2. Ověř, že máš k dispozici aktuální obsah z `main`.
3. Větev `gpt-navrhy` podle potřeby **rebase nebo merge z `main`**, ať nezaostává. Konflikty mimo tuto složku nesahej (nejsou tvoje).

### Zápis = `gpt-navrhy`

Všechny commity jdou na `gpt-navrhy`. Žádné GitHub Actions. Malé commity s popisnou zprávou a prefixem **`gpt:`** (např. `gpt: návrh architektury simulace — první verze`).

**Když GPT nemůže pushnout na GitHub:** pošle soubor návrhu (`NAVRH.md`) Janovi. Willage-ideas ho na větev `gpt-navrhy` uloží **beze změn obsahu** do složky tématu, commitne se zprávou prefixu `gpt:` a v těle uvede: autor obsahu je ChatGPT, soubor nahrál Willage-ideas za Jana. Hodnocení (`HODNOCENI.md`) pak probíhá jako obvykle.

## Před každou prací

1. Načti aktuální `main`.
2. Přečti v `docs/Resources` alespoň [README.md](../../Resources/README.md), relevantní `_PARAMETRY.md` a [ZDROJE.md](../../Resources/ZDROJE.md).
3. Ověř, že oblast **už není vyřešená** nebo rozpracovaná. Nevytvářej **konkurenční dokumentaci** — navazuj na existující soubory, identifikátory a vazby.
4. Pokud téma už má podsložku, **uprav existující** `NAVRH.md`. Nezakládej druhý souběžný návrh stejného tématu.

## Stav rozhodnutí

V textu rozlišuj:

- **návrh** — tvůj text, není schválený;
- **k diskusi** / **otevřené** — potřebuje rozhodnutí;
- **schváleno** — smí zapsat **jen Jan** (nebo to po něm zaznamená Willage-ideas). GPT sám nic neschvaluje.

## Tvar návrhu

Jedno téma = jedna podsložka:

```
docs/navrhy/gpt/YYYY-MM-DD-tema/
  NAVRH.md          # návrh podle SABLONA_NAVRHU.md
  HODNOCENI.md      # píše jen Willage-ideas; GPT ho neupravuje a nemaže
  …přílohy          # volitelně
```

Použij [SABLONA_NAVRHU.md](SABLONA_NAVRHU.md). Návrh musí být **srozumitelný bez znalosti konverzace** (kontext, odkazy na `docs/Resources`, co je návrh a co otevřené).

Po hodnocení Willage-ideas **uprav svůj `NAVRH.md`** ve stejné složce. Nezakládej nový konkurenční dokument „v2“ vedle něj, pokud to hodnocení výslovně neřekne.

## Konvence (jako v `docs/Resources`)

- Délky v **metrech** (přípona `M` u identifikátorů, kde je to zvyk).
- Energie jídla: **kJ na 100 g** jedlé části.
- Identifikátory dat: **`snake_case`**. C# enumy později PascalCase — **zatím bez implementačního kódu**.
- Citace jen číselnými odkazy `[n]`, seznam zdrojů na konci návrhu (nebo odkaz na [ZDROJE.md](../../Resources/ZDROJE.md) se stejným číslem, pokud zdroj už existuje).
- Příklad v návrhu označ jako *návrh / příklad*, ne jako rozhodnutí.
- Víc parametrů, než se nakonec použije, je v pořádku, pokud je to vyznačené.

## Co sem nepatří

- Implementační kód (C#, GDScript, scény, testy).
- Úpravy `docs/Resources`, jiných složek, nebo `main`.
- Úpravy `HODNOCENI.md`.
- GitHub Actions, tajemství, personalizované údaje.

Otázky, které má rozhodnout Jan, piš do oddílu **Otevřené otázky pro Jana** v návrhu — neschvaluj je sám.
