#!/usr/bin/env python3
"""Kontrola shody Mermaid grafů M06 s X8 a kódem.

Ověří graf rozhodování i graf workflow strany jelena: každý přechod grafu
s id TR existuje v KONCEPT_ORGANISMU.md (X8) a jeho směr from/to odpovídá
uzlům grafu, stavy uzlů v X8 existují, tabulka přechodů v ActivityCatalog
odpovídá X8 i grafu workflow, kód obsahuje id přechodů, kroků, událostí
a pojmů uvedených v grafech (mimo komentáře) a vygenerované grafy
odpovídají generátoru. Neshoda znamená nehotový řez; skript končí kódem 1.

Použití: python3 kontrola_shody.py
"""

import re
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
KONCEPT = HERE.parent / "KONCEPT_ORGANISMU.md"
CODE_DIR = HERE.parents[3] / "cs" / "Willage.Organism" / "Decision"
ACTIVITIES_DIR = HERE.parents[3] / "cs" / "Willage.Organism" / "Activities"
GRAPH = HERE / "m06-kostra-rozhodovani.mmd"
WORKFLOW_GRAPH = HERE / "m06-workflow-jelen.mmd"

# Uzel grafu -> stav ST z X8 (uzly bez ST jsou spouštěč a odložený záměr).
NODE_STATES = {
    "m06_decide": "ST.Prehled.m06_decide",
    "Escape": "ST.Prehled.Escape",
    "Rest": "ST.Prehled.Rest",
    "AnyActivity": "ST.Prehled.AnyActivity",
    "Idle": "ST.Idle.Waiting",
}

EDGE_RE = re.compile(r'^\s+(\w+)\s+(?:-->|-\.->)\|"([^"]*)"\|\s+(\w+)\s*$', re.MULTILINE)
TR_RE = re.compile(r"^- (TR\.[\w.]+) \| from=(\S+) \| .*? \| to=(\S+) \|", re.MULTILINE)
NODE_RE = re.compile(r'^\s+(\w+)[\[\(]"(ST\.[\w.]+)', re.MULTILINE)
CATALOG_RE = re.compile(
    r'new\("(WF\.[\w]+)",\s*"(ST\.[\w.]+)",\s*"(ST\.[\w.]+)",\s*"(TR\.[\w.]+)"\)'
)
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
    # Graf workflow strany jelena: uzly nesou stav ST, hrany id TR z X8.
    workflow_graph = WORKFLOW_GRAPH.read_text(encoding="utf-8")
    workflow_nodes = dict(NODE_RE.findall(workflow_graph))
    if not workflow_nodes:
        errors.append("graf workflow nema zadne uzly se stavem ST")
    for node, state in workflow_nodes.items():
        if state not in states:
            errors.append(f"uzel workflow {node}: stav {state} v X8 neexistuje")
    workflow_edges = EDGE_RE.findall(workflow_graph)
    workflow_tr = set()
    for source, label, target in workflow_edges:
        match = re.match(r"(TR\.[\w.]+):", label)
        if not match:
            errors.append(f"prechod workflow {source} -> {target} nema id TR")
            continue
        tr_id = match.group(1)
        workflow_tr.add(tr_id)
        if tr_id not in transitions:
            errors.append(f"prechod workflow {tr_id} v X8 neexistuje")
            continue
        expected = (workflow_nodes.get(source), workflow_nodes.get(target))
        if transitions[tr_id] != expected:
            errors.append(
                f"prechod workflow {tr_id}: graf {expected[0]} -> {expected[1]}, "
                f"X8 {transitions[tr_id][0]} -> {transitions[tr_id][1]}"
            )

    # Tabulka prechodu v ActivityCatalog musi odpovidat X8 i grafu workflow.
    catalog_code = (CODE_DIR / "ActivityCatalog.cs").read_text(encoding="utf-8")
    catalog_rows = CATALOG_RE.findall(catalog_code)
    if not catalog_rows:
        errors.append("tabulka prechodu v ActivityCatalog se nenasla")
    catalog_tr = set()
    for workflow_id, from_step, to_step, tr_id in catalog_rows:
        catalog_tr.add(tr_id)
        if tr_id not in transitions:
            errors.append(f"radek tabulky {tr_id} v X8 neexistuje")
        elif transitions[tr_id] != (from_step, to_step):
            errors.append(
                f"radek tabulky {tr_id}: kod {from_step} -> {to_step}, "
                f"X8 {transitions[tr_id][0]} -> {transitions[tr_id][1]}"
            )
        if not from_step.startswith("ST." + workflow_id.removeprefix("WF.") + "."):
            errors.append(f"radek tabulky {tr_id}: krok {from_step} nepatri do {workflow_id}")
    if catalog_tr != workflow_tr:
        errors.append(
            f"tabulka prechodu a graf workflow se lisi: jen v tabulce {sorted(catalog_tr - workflow_tr)}, "
            f"jen v grafu {sorted(workflow_tr - catalog_tr)}"
        )

    # Kroky workflow z grafu musi provadet kod cinnosti.
    activities_code = "\n".join(
        line
        for path in sorted(ACTIVITIES_DIR.glob("*.cs"))
        for line in path.read_text(encoding="utf-8").splitlines()
        if not line.lstrip().startswith("//")
    )
    for state in sorted(set(workflow_nodes.values())):
        if state not in activities_code:
            errors.append(f"krok {state} z grafu workflow neni v kodu cinnosti")

    # Vygenerované grafy nesmí být zastaralé vůči datům generátoru.
    sys.path.insert(0, str(HERE))
    import generuj_diagramy

    if generuj_diagramy.render() != graph:
        errors.append("graf neodpovida generatoru, spust generuj_diagramy.py")
    if generuj_diagramy.render_workflow() != workflow_graph:
        errors.append("graf workflow neodpovida generatoru, spust generuj_diagramy.py")

    if errors:
        print("KONTROLA SHODY SELHALA:")
        for error in errors:
            print(" -", error)
        return 1
    print(
        f"kontrola shody OK: {len(edges)} prechodu grafu rozhodovani, {checked_tr} s id TR "
        f"overeno proti X8 a kodu; graf workflow {len(workflow_edges)} prechodu, "
        f"tabulka prechodu {len(catalog_rows)} radku proti X8, grafu a kodu cinnosti"
    )
    return 0


if __name__ == "__main__":
    sys.exit(main())
