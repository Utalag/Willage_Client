#!/usr/bin/env python3
"""Kontrola shody Mermaid grafů M06 s X8 a kódem.

Ověří graf rozhodování i grafy workflow (jelen a vlk): každý přechod grafu
s id TR existuje v KONCEPT_ORGANISMU.md (X8) a jeho směr from/to odpovídá
uzlům grafu, stavy uzlů v X8 existují, tabulka přechodů v ActivityCatalog
odpovídá X8 i sjednocení grafů workflow (včetně směru každého přechodu),
kód obsahuje id přechodů, kroků, událostí a pojmů uvedených v grafech
(mimo komentáře) a vygenerované grafy odpovídají generátoru. Neshoda
znamená nehotový řez; skript končí kódem 1. Žádná výjimka: dokud v X8
chybí TR.Hunt.79/80, kontrola kvůli nim záměrně selhává.

Použití: python3 kontrola_shody.py [--self-test]
--self-test na kopiích dat ověří, že kontrola záměrnou neshodu v grafu
jelena i vlka, v katalogu, v X8 a v kódu činností skutečně odhalí.
"""

import re
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
KONCEPT = HERE.parent / "KONCEPT_ORGANISMU.md"
CODE_DIR = HERE.parents[3] / "cs" / "Willage.Organism" / "Decision"
ACTIVITIES_DIR = HERE.parents[3] / "cs" / "Willage.Organism" / "Activities"
GRAPH = HERE / "m06-kostra-rozhodovani.mmd"
WORKFLOW_GRAPHS = {
    "jelen": HERE / "m06-workflow-jelen.mmd",
    "vlk": HERE / "m06-workflow-vlk.mmd",
}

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
# Uzel workflow: obdélník, kulatý konec i kosočtverec rozhodovacího kroku.
NODE_RE = re.compile(r'^\s+(\w+)[\[\({]"(ST\.[\w.]+)', re.MULTILINE)
CATALOG_RE = re.compile(
    r'new\("(WF\.[\w]+)",\s*"(ST\.[\w.]+)",\s*"(ST\.[\w.]+)",\s*"(TR\.[\w.]+)"\)'
)
ST_RE = re.compile(r"^- (ST\.[\w.]+) \|", re.MULTILINE)


def collect_errors(inputs: dict) -> tuple[list, dict]:
    """Čistá kontrola nad texty vstupů; self-test ji volá na kopiích dat."""
    errors = []
    koncept = inputs["koncept"]
    graph = inputs["graph"]
    code = inputs["code"]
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

    # Grafy workflow (jelen + vlk): uzly nesou stav ST, hrany id TR z X8.
    # Sjednocení obou grafů se porovnává s tabulkou přechodů katalogu.
    workflow_nodes_all = {}
    graph_transitions = {}  # tr_id -> (from_step, to_step, nazev grafu)
    workflow_edge_counts = {}
    for name, workflow_graph in inputs["workflow_graphs"].items():
        workflow_nodes = dict(NODE_RE.findall(workflow_graph))
        if not workflow_nodes:
            errors.append(f"graf workflow {name} nema zadne uzly se stavem ST")
        for node, state in workflow_nodes.items():
            if state not in states:
                errors.append(f"uzel workflow {name} {node}: stav {state} v X8 neexistuje")
            previous = workflow_nodes_all.setdefault(node, state)
            if previous != state:
                errors.append(
                    f"uzel workflow {node} je ve vice grafech s ruznym stavem "
                    f"{previous} a {state}"
                )
        workflow_edges = EDGE_RE.findall(workflow_graph)
        workflow_edge_counts[name] = len(workflow_edges)
        for source, label, target in workflow_edges:
            match = re.match(r"(TR\.[\w.]+):", label)
            if not match:
                errors.append(
                    f"prechod workflow {name} {source} -> {target} nema id TR"
                )
                continue
            tr_id = match.group(1)
            expected = (workflow_nodes.get(source), workflow_nodes.get(target))
            if tr_id in graph_transitions:
                errors.append(
                    f"prechod {tr_id} je ve vice grafech workflow "
                    f"({graph_transitions[tr_id][2]} a {name})"
                )
            graph_transitions[tr_id] = (expected[0], expected[1], name)
            if tr_id not in transitions:
                errors.append(f"prechod workflow {name} {tr_id} v X8 neexistuje")
            elif transitions[tr_id] != expected:
                errors.append(
                    f"prechod workflow {name} {tr_id}: graf {expected[0]} -> {expected[1]}, "
                    f"X8 {transitions[tr_id][0]} -> {transitions[tr_id][1]}"
                )

    # Tabulka prechodu v ActivityCatalog musi odpovidat X8 i sjednoceni grafu.
    catalog_rows = CATALOG_RE.findall(inputs["catalog_code"])
    if not catalog_rows:
        errors.append("tabulka prechodu v ActivityCatalog se nenasla")
    catalog_transitions = {}
    for workflow_id, from_step, to_step, tr_id in catalog_rows:
        if tr_id in catalog_transitions:
            errors.append(f"radek tabulky {tr_id} je v katalogu vicekrat")
        catalog_transitions[tr_id] = (from_step, to_step)
        if tr_id not in transitions:
            errors.append(f"radek tabulky {tr_id} v X8 neexistuje")
        elif transitions[tr_id] != (from_step, to_step):
            errors.append(
                f"radek tabulky {tr_id}: kod {from_step} -> {to_step}, "
                f"X8 {transitions[tr_id][0]} -> {transitions[tr_id][1]}"
            )
        if not from_step.startswith("ST." + workflow_id.removeprefix("WF.") + "."):
            errors.append(f"radek tabulky {tr_id}: krok {from_step} nepatri do {workflow_id}")
        # Směr grafu proti katalogu přímo, ne jen přes X8: shoda platí
        # i pro přechod, který v X8 zatím chybí (TR.Hunt.79/80).
        graph_row = graph_transitions.get(tr_id)
        if graph_row is not None and graph_row[:2] != (from_step, to_step):
            errors.append(
                f"prechod {tr_id}: graf {graph_row[2]} {graph_row[0]} -> {graph_row[1]}, "
                f"tabulka {from_step} -> {to_step}"
            )
    if set(catalog_transitions) != set(graph_transitions):
        errors.append(
            "tabulka prechodu a sjednoceni grafu workflow se lisi: "
            f"jen v tabulce {sorted(set(catalog_transitions) - set(graph_transitions))}, "
            f"jen v grafech {sorted(set(graph_transitions) - set(catalog_transitions))}"
        )

    # Kroky workflow ze sjednocení grafů musí provádět kód činností.
    # Hledá se celý řetězcový literál, ne podřetězec delšího id.
    for state in sorted(set(workflow_nodes_all.values())):
        if f'"{state}"' not in inputs["activities_code"]:
            errors.append(f"krok {state} z grafu workflow neni v kodu cinnosti")

    # Vygenerované grafy nesmí být zastaralé vůči datům generátoru.
    if inputs["generated_graph"] != graph:
        errors.append("graf neodpovida generatoru, spust generuj_diagramy.py")
    for name, workflow_graph in inputs["workflow_graphs"].items():
        if inputs["generated_workflows"][name] != workflow_graph:
            errors.append(
                f"graf workflow {name} neodpovida generatoru, spust generuj_diagramy.py"
            )

    stats = {
        "edges": len(edges),
        "checked_tr": checked_tr,
        "workflow_edge_counts": workflow_edge_counts,
        "catalog_rows": len(catalog_rows),
    }
    return errors, stats


def load_inputs() -> dict:
    raw_code = "\n".join(p.read_text(encoding="utf-8") for p in sorted(CODE_DIR.glob("*.cs")))
    # Id a pojmy se hledají mimo komentáře, zmínka v komentáři shodu nedokazuje.
    code = "\n".join(
        line for line in raw_code.splitlines() if not line.lstrip().startswith("//")
    )
    activities_code = "\n".join(
        line
        for path in sorted(ACTIVITIES_DIR.glob("*.cs"))
        for line in path.read_text(encoding="utf-8").splitlines()
        if not line.lstrip().startswith("//")
    )
    sys.path.insert(0, str(HERE))
    import generuj_diagramy

    return {
        "koncept": KONCEPT.read_text(encoding="utf-8"),
        "graph": GRAPH.read_text(encoding="utf-8"),
        "workflow_graphs": {
            name: path.read_text(encoding="utf-8")
            for name, path in WORKFLOW_GRAPHS.items()
        },
        "catalog_code": (CODE_DIR / "ActivityCatalog.cs").read_text(encoding="utf-8"),
        "code": code,
        "activities_code": activities_code,
        "generated_graph": generuj_diagramy.render(),
        "generated_workflows": {
            "jelen": generuj_diagramy.render_workflow(),
            "vlk": generuj_diagramy.render_workflow_vlk(),
        },
    }


# Řádky, které musí do X8 přibýt pro TR.Hunt.79/80 (R4-05, plán řezu 4
# sekce 5.2). Používají se jen v kopii dat self-testu, aby ověřil, že
# kontrola po doplnění X8 projde; skutečná kontrola žádnou výjimku nemá.
X8_DOPLNENI = (
    "- TR.Hunt.79 | from=ST.Hunt.vypad | cond=kořist utíká (SpeedMS nad prahem) "
    "a vzdálenost > LungeRangeM, výpad přechází ve stíhání "
    "[R4-05, plán řezu 4 sekce 5.2] | to=ST.Hunt.stihani | layer=none | "
    "event=none | v1=v1 | src=new\n"
    "- TR.Hunt.80 | from=ST.Hunt.vypad | cond=výpad vzdán: kořist "
    "nevnímaná/mimo svět, únava Tired nebo prázdný sprint, nebo uplynul "
    "HuntMaxChaseTicks [R4-05, plán řezu 4 sekce 5.2] | to=ST.Hunt.vzdani | "
    "layer=none | event=none | v1=v1 | src=new\n"
)


def _replace_once(text: str, old: str, new: str) -> str:
    if old not in text:
        raise ValueError(f"self-test: v kopii dat chybi {old!r}, data se zmenila")
    return text.replace(old, new, 1)


def _copy_inputs(inputs: dict) -> dict:
    copied = dict(inputs)
    copied["workflow_graphs"] = dict(inputs["workflow_graphs"])
    copied["generated_workflows"] = dict(inputs["generated_workflows"])
    return copied


def self_test() -> int:
    """Negativní test kontroly: záměrná neshoda v kopii dat musí selhat."""
    inputs = load_inputs()
    failures = []

    # Reálná data smí selhat nejvýše na chybějících TR.Hunt.79/80 v X8.
    real_errors, _ = collect_errors(inputs)
    unexpected = [
        e for e in real_errors if "TR.Hunt.79" not in e and "TR.Hunt.80" not in e
    ]
    if unexpected:
        failures.append(f"realna data: neocekavane chyby {unexpected}")
    else:
        print(
            "self-test OK: realna data selhavaji nejvyse na TR.Hunt.79/80 v X8 "
            f"({len(real_errors)} chyb)"
        )

    # Základ pro mutace: kopie X8 s doplněnými řádky 79/80 musí projít.
    base = _copy_inputs(inputs)
    if "TR.Hunt.79" not in base["koncept"]:
        base["koncept"] += X8_DOPLNENI
    base_errors, _ = collect_errors(base)
    if base_errors:
        failures.append(f"kopie s doplnenou X8 neprochazi: {base_errors}")
        print("self-test SELHAL: kopie s doplnenou X8 neprochazi")
        for error in base_errors:
            print(" -", error)
        return 1
    print("self-test OK: kopie s doplnenymi radky TR.Hunt.79/80 v X8 prochazi")

    def mutate_graph(name, old, new):
        def apply(copied):
            copied["workflow_graphs"][name] = _replace_once(
                copied["workflow_graphs"][name], old, new
            )
            # Generátor se posune stejně, aby neshodu musela chytit
            # kontrola proti X8/katalogu, ne kontrola zastaralosti grafu.
            copied["generated_workflows"][name] = copied["workflow_graphs"][name]

        return apply

    def mutate_catalog(old, new):
        def apply(copied):
            copied["catalog_code"] = _replace_once(copied["catalog_code"], old, new)

        return apply

    def mutate_x8_direction(copied):
        copied["koncept"] = re.sub(
            r"^(- TR\.Hunt\.40 \|.*? \| to=)ST\.Hunt\.plizeni( \|)",
            r"\g<1>ST.Hunt.vzdani\g<2>",
            copied["koncept"],
            count=1,
            flags=re.MULTILINE,
        )
        if "to=ST.Hunt.vzdani | layer=none | event=none | v1=v1 | src=e_zt_ne" not in copied["koncept"]:
            raise ValueError("self-test: radek TR.Hunt.40 v X8 se zmenil")

    def mutate_activities(copied):
        copied["activities_code"] = copied["activities_code"].replace(
            "ST.Hunt.vypad", "ST.Hunt.vypadX"
        )

    def mutate_stale_graph(copied):
        copied["workflow_graphs"]["vlk"] = _replace_once(
            copied["workflow_graphs"]["vlk"], "stoji na miste", "stoji jinde"
        )

    cases = [
        (
            "graf jelen: smer TR.Escape.04",
            mutate_graph("jelen", "| EscapeSafeReached", "| EscapeRunning"),
            "TR.Escape.04",
        ),
        (
            "graf vlk: smer TR.Hunt.35",
            mutate_graph("vlk", 'LungeRangeM"| HuntVypad', 'LungeRangeM"| HuntStihani'),
            "TR.Hunt.35",
        ),
        (
            "graf vlk: chybi ticha smycka TR.Hunt.64",
            mutate_graph(
                "vlk",
                '    HuntVzCas -->|"TR.Hunt.64: ticha smycka, v logu se nezapisuje"| HuntStihani\n',
                "",
            ),
            "TR.Hunt.64",
        ),
        (
            "graf jelen: neexistujici stav uzlu",
            mutate_graph("jelen", "ST.Escape.Running", "ST.Escape.Beh"),
            "ST.Escape.Beh",
        ),
        (
            "katalog: chybi radek TR.Rest.04",
            mutate_catalog(
                '        new("WF.Rest", "ST.Rest.Resting", "ST.Rest.WakeUp", "TR.Rest.04"),\n',
                "",
            ),
            "TR.Rest.04",
        ),
        (
            "katalog: smer TR.Hunt.79",
            mutate_catalog(
                'new("WF.Hunt", "ST.Hunt.vypad", "ST.Hunt.stihani", "TR.Hunt.79")',
                'new("WF.Hunt", "ST.Hunt.vypad", "ST.Hunt.vzdani", "TR.Hunt.79")',
            ),
            "TR.Hunt.79",
        ),
        ("X8: smer TR.Hunt.40", mutate_x8_direction, "TR.Hunt.40"),
        ("kod cinnosti: chybi krok ST.Hunt.vypad", mutate_activities, "ST.Hunt.vypad"),
        ("graf vlk: zastaraly vuci generatoru", mutate_stale_graph, "neodpovida generatoru"),
    ]
    for name, mutate, expected in cases:
        copied = _copy_inputs(base)
        try:
            mutate(copied)
        except ValueError as error:
            failures.append(str(error))
            print(f"self-test SELHAL: {name}: {error}")
            continue
        errors, _ = collect_errors(copied)
        if errors and any(expected in error for error in errors):
            print(f"self-test OK: {name} odhaleno ({len(errors)} chyb)")
        else:
            failures.append(name)
            print(f"self-test SELHAL: {name} neodhaleno, chyby: {errors}")

    if failures:
        print(f"SELF-TEST SELHAL: {len(failures)} pripadu")
        return 1
    print(f"self-test OK: vsech {len(cases)} zamernych neshod odhaleno")
    return 0


def main(argv: list) -> int:
    if argv == ["--self-test"]:
        return self_test()
    if argv:
        print("pouziti: python3 kontrola_shody.py [--self-test]")
        return 2
    errors, stats = collect_errors(load_inputs())
    if errors:
        print("KONTROLA SHODY SELHALA:")
        for error in errors:
            print(" -", error)
        return 1
    counts = stats["workflow_edge_counts"]
    print(
        f"kontrola shody OK: {stats['edges']} prechodu grafu rozhodovani, "
        f"{stats['checked_tr']} s id TR overeno proti X8 a kodu; graf workflow "
        f"jelen {counts['jelen']} a vlk {counts['vlk']} prechodu, tabulka "
        f"prechodu {stats['catalog_rows']} radku proti X8, sjednoceni grafu "
        "a kodu cinnosti"
    )
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
