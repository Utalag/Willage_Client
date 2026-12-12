#!/usr/bin/env python3
"""Kontrola shody Mermaid grafu rozhodování s X8 a kódem M06.

Ověří, že každý přechod grafu s id TR existuje v KONCEPT_ORGANISMU.md (X8)
a jeho směr from/to odpovídá uzlům grafu, že stavy ST.Prehled uzlů v X8
existují, že kód M06 obsahuje id přechodů, událostí a pojmů uvedených
v grafu (mimo komentáře) a že vygenerovaný graf odpovídá generátoru.
Neshoda znamená nehotový řez; skript končí s kódem 1.

Použití: python3 kontrola_shody.py
"""

import re
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
KONCEPT = HERE.parent / "KONCEPT_ORGANISMU.md"
CODE_DIR = HERE.parents[3] / "cs" / "Willage.Organism" / "Decision"
GRAPH = HERE / "m06-kostra-rozhodovani.mmd"

# Uzel grafu -> stav ST z X8 (uzly bez ST jsou spouštěč a odložený záměr).
NODE_STATES = {
    "m06_decide": "ST.Prehled.m06_decide",
    "Escape": "ST.Prehled.Escape",
    "Rest": "ST.Prehled.Rest",
    "AnyActivity": "ST.Prehled.AnyActivity",
    "Idle": "ST.Idle.Waiting",
}

EDGE_RE = re.compile(r'^\s+(\w+)\s+(?:-->|-\.->)\|"([^"]*)"\|\s+(\w+)\s*$', re.MULTILINE)
TR_RE = re.compile(r"^- (TR\.Prehled\.\d+) \| from=(\S+) \| .*? \| to=(\S+) \|", re.MULTILINE)
ST_RE = re.compile(r"^- (ST\.[\w.]+) \|", re.MULTILINE)


def main() -> int:
    errors = []
    koncept = KONCEPT.read_text(encoding="utf-8")
    graph = GRAPH.read_text(encoding="utf-8")
    raw_code = "\n".join(p.read_text(encoding="utf-8") for p in sorted(CODE_DIR.glob("*.cs")))
    # Id a pojmy se hledají mimo komentáře, zmínka v komentáři shodu nedokazuje.
    code = "\n".join(
        line for line in raw_code.splitlines() if not line.lstrip().startswith("//")
    )

    transitions = {m.group(1): (m.group(2), m.group(3)) for m in TR_RE.finditer(koncept)}
    states = set(ST_RE.findall(koncept))

    for node, state in NODE_STATES.items():
        if state not in states:
            errors.append(f"uzel {node}: stav {state} v X8 neexistuje")

    edges = EDGE_RE.findall(graph)
    if not edges:
        errors.append("graf nema zadne prechody")
    checked_tr = 0
    for source, label, target in edges:
        match = re.match(r"(TR\.Prehled\.\d+):", label)
        if not match:
            continue
        tr_id = match.group(1)
        checked_tr += 1
        if tr_id not in transitions:
            errors.append(f"prechod {tr_id} v X8 neexistuje")
            continue
        expected = (NODE_STATES.get(source), NODE_STATES.get(target))
        if transitions[tr_id] != expected:
            errors.append(
                f"prechod {tr_id}: graf {source} -> {target} ({expected[0]} -> {expected[1]}), "
                f"X8 {transitions[tr_id][0]} -> {transitions[tr_id][1]}"
            )
        if tr_id not in code:
            errors.append(f"prechod {tr_id} z grafu neni v kodu M06")

    for event_id in sorted(set(re.findall(r"M06\.EV\.\w+", graph))):
        if event_id not in code:
            errors.append(f"udalost {event_id} z grafu neni v kodu M06")
    for layer in ("Layer1Escape", "Layer2ForcedRest", "Layer3Utility"):
        if layer not in code:
            errors.append(f"vrstva {layer} neni v kodu M06")
    # Pojmy řezu 2 v grafu musí existovat i v kódu M06.
    for term in (
        "EvaluateCandidates", "IWorldQuery", "HuntPaused", "MissingMeans",
        "TargetInvalid", "TriggerNotMet", "UnknownActivity", "LayerOverride",
        "CommitmentHeld", "NonPositiveScore", "CommitmentTicks",
    ):
        if term not in graph:
            errors.append(f"pojem {term} chybi v grafu")
        if term not in code:
            errors.append(f"pojem {term} z grafu neni v kodu M06")
    # Vygenerovaný graf nesmí být zastaralý vůči datům generátoru.
    sys.path.insert(0, str(HERE))
    import generuj_diagramy

    if generuj_diagramy.render() != graph:
        errors.append("graf neodpovida generatoru, spust generuj_diagramy.py")

    if errors:
        print("KONTROLA SHODY SELHALA:")
        for error in errors:
            print(" -", error)
        return 1
    print(
        f"kontrola shody OK: {len(edges)} prechodu grafu, {checked_tr} s id TR overeno proti X8 a kodu"
    )
    return 0


if __name__ == "__main__":
    sys.exit(main())
