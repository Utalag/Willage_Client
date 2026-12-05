# Zdroje importovaných skills

Skills jsou ve formátu Agent Skills (`<name>/SKILL.md`, name = název složky). Obsah je zkopírovaný beze změn z veřejných repozitářů (všechny MIT, licence v `_licence/`). Aktualizace = ručně znovu zkopírovat z nového commitu.

| Zdroj | Commit | Licence | Co je zde |
|---|---|---|---|
| https://github.com/obra/superpowers | 22f0b463e7a5e579904dd6211a520321035526f7 | MIT | 14 skills z `skills/` (bez `diagnosing-superpowers`, ten slouží k hlášení issues do jejich repa): brainstorming, writing-plans, executing-plans, subagent-driven-development, test-driven-development, systematic-debugging, verification-before-completion, requesting/receiving-code-review, finishing-a-development-branch, using-git-worktrees, dispatching-parallel-agents, writing-skills, using-superpowers |
| https://github.com/EL4CTEO/godot-skills | 04c87d200adaf9bf4cb98eb64b2e7062ea8f386f | MIT | všech 27 `godot-*` skills (Godot 4.7, C#/.NET i GDScript, ověřeno na 4.7.2). Skripty `scripts/*.py` vyžadují Python 3.9+ a nastavenou proměnnou `GODOT_EXE` (cesta ke `Godot_mono`), pokud se engine nenajde sám |
| https://github.com/jame581/GodotPrompter | b24a33b742887c8001e9f7e35ce7db7c3f65a957 | MIT | výběr 4 skills, které `godot-*` nepokrývají do hloubky: state-machine, scene-organization, resource-pattern, godot-debugging |

Vlastní skills projektu: `willage-testy`, `willage-prop`.

Poznámky:
- `godot-core/scripts/api_lookup.py` při prvním použití stáhne (sparse git clone) dokumentační XML z oficiálního `godotengine/godot` v dané verzi. Nic jiného nestahuje.
- Superpowers `brainstorming` má volitelný vizuální doprovod (lokální server); logo se načítá z primeradiant.com a posílá verzi. Vypnutí: proměnná prostředí `SUPERPOWERS_DISABLE_TELEMETRY=1`.
- Superpowers jako plugin (s hooky) je alternativa: v Cursor chatu `/add-plugin superpowers`.
