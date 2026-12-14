#!/usr/bin/env python3
"""Kontrola shody Mermaid grafů M06 s X8 a kódem.

Ověří graf rozhodování i grafy workflow (jelen a vlk): každý přechod grafu
s id TR existuje v KONCEPT_ORGANISMU.md (X8) a jeho směr from/to odpovídá
uzlům grafu, stavy uzlů v X8 existují, tabulka přechodů v ActivityCatalog
odpovídá X8 i sjednocení grafů workflow (včetně směru každého přechodu),
kód obsahuje id přechodů, kroků, událostí a pojmů uvedených v grafech
(mimo komentáře) a vygenerované grafy odpovídají generátoru. Neshoda
znamená nehotový řez; skript končí kódem 1. Žádná výjimka: TR.Hunt.79/80
jsou od řezu 4B v X8 (DEV.131) a reálná data musí projít bez chyby.

Kontrola PAR (S5 M06): každý řádek PAR.M06.* má neprázdný code= ve tvaru
Soubor.cs:Člen (víc odkazů odděleno středníkem), který existuje v
cs/Willage.Organism; default= (nebo codeval=) souhlasí s výchozí hodnotou
v kódu; každý konfigurační parametr DecisionParameters, DecisionConfiguration
a ActivitiesConfiguration má řádek PAR. Řádek status=navrh smí mít code=-.

Použití: python3 kontrola_shody.py [--self-test]
--self-test na kopiích dat ověří, že kontrola záměrnou neshodu v grafu
jelena i vlka, v katalogu, v X8, v kódu činností a v řádcích PAR skutečně odhalí.
"""

import re
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
KONCEPT = HERE.parent / "KONCEPT_ORGANISMU.md"
CODE_DIR = HERE.parents[1] / "cs" / "Willage.Organism" / "Decision"
ACTIVITIES_DIR = HERE.parents[1] / "cs" / "Willage.Organism" / "Activities"
ORGANISM_DIR = HERE.parents[1] / "cs" / "Willage.Organism"
M06_DOC = HERE.parent / "M06_rozhodovani_cinnosti" / "M06_rozhodovani_cinnosti.md"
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
PAR_RE = re.compile(r"^- (PAR\.M06\.\w+) \| (.*)$", re.MULTILINE)
PAR_STATUSES = {"pracovni", "rozhodnuto", "navrh"}
# Třídy s konfigurací M06: soubor -> (způsob čtení parametrů, název typu).
PAR_CONFIG_SOURCES = {
    "DecisionTrace.cs": ("properties", "DecisionParameters"),
    "ActivityDefinition.cs": ("constructor", "DecisionConfiguration"),
    "ActivitiesConfiguration.cs": ("constructor", "ActivitiesConfiguration"),
}
# Parametry konstruktoru, které nejsou skalární konfigurační hodnotou (seznamy činností).
PAR_SKIPPED_PARAMS = {"activities", "executedActivities"}


def _par_normalize(value: str) -> str:
    """Sjednotí zápis výchozí hodnoty: číslo, enum bez typu, bool malými písmeny."""
    value = value.strip().replace("_", "")
    value = value.split(".")[-1] if re.match(r"^[A-Za-z]\w*\.\w+$", value) else value
    try:
        number = float(value)
        return repr(int(number)) if number == int(number) else repr(number)
    except ValueError:
        return value.lower() if value.lower() in ("true", "false") else value


def _par_code_default(text: str, member: str):
    """Výchozí hodnota členu v kódu: parametr konstruktoru, nebo inicializátor vlastnosti.

    Vlastnost init bez inicializátoru má výchozí hodnotu 0. Vrací None, když ji nejde zjistit.
    """
    parameter = member[0].lower() + member[1:]
    match = re.search(rf"\b{parameter}\s*=\s*([^,)\n]+?)\s*[,)\n]", text)
    if match:
        return match.group(1)
    match = re.search(rf"\b{member}\s*{{\s*get;\s*init;\s*}}\s*=\s*([^;]+);", text)
    if match:
        return match.group(1)
    if re.search(rf"\b{member}\s*{{\s*get;\s*init;\s*}}", text):
        return "0"
    return None


def _par_config_members(files: dict) -> set:
    """Všechny konfigurační členy M06 jako Soubor.cs:Člen (parametry konstruktorů a vlastnosti init)."""
    members = set()
    for file_name, (kind, type_name) in PAR_CONFIG_SOURCES.items():
        text = files.get(file_name, "")
        if kind == "properties":
            body = text[text.find(f"record {type_name}"):]
            for name in re.findall(r"public \w+ (\w+) {\s*get;\s*init;\s*}", body):
                members.add(f"{file_name}:{name}")
        else:
            match = re.search(rf"public {type_name}\(([^)]*)\)", text, re.DOTALL)
            if not match:
                continue
            for parameter in match.group(1).split(","):
                words = parameter.split("=")[0].split()
                if not words:
                    continue
                name = words[-1]
                if name in PAR_SKIPPED_PARAMS:
                    continue
                members.add(f"{file_name}:{name[0].upper()}{name[1:]}")
    return members


def check_par(par_doc: str, files: dict) -> list:
    """Řádky PAR.M06 v S5 proti kódu cs/Willage.Organism; vrací seznam chyb."""
    errors = []
    rows = PAR_RE.findall(par_doc)
    if not rows:
        return ["v S5 nejsou zadne radky PAR.M06"]
    seen = set()
    referenced = set()
    for par_id, rest in rows:
        if par_id in seen:
            errors.append(f"{par_id}: radek je v S5 vicekrat")
        seen.add(par_id)
        fields = {}
        for part in rest.split(" | "):
            key, _, value = part.partition("=")
            fields[key.strip()] = value.strip()
        if fields.get("status") not in PAR_STATUSES:
            errors.append(f"{par_id}: status {fields.get('status')!r} neni z {sorted(PAR_STATUSES)}")
        code = fields.get("code", "")
        if not code:
            errors.append(f"{par_id}: prazdne code=")
            continue
        if code == "-":
            if fields.get("status") != "navrh":
                errors.append(f"{par_id}: code=- smi mit jen status=navrh")
            continue
        expected = fields.get("codeval", fields.get("default", ""))
        for reference in code.split(";"):
            file_name, separator, member = reference.strip().partition(":")
            if not separator or not file_name.endswith(".cs") or not re.fullmatch(r"\w+", member):
                errors.append(f"{par_id}: code={reference!r} neni ve tvaru Soubor.cs:Clen")
                continue
            text = files.get(file_name)
            if text is None:
                errors.append(f"{par_id}: soubor {file_name} v cs/Willage.Organism neexistuje")
                continue
            if not re.search(rf"\b{member}\b", text):
                errors.append(f"{par_id}: identifikator {member} v {file_name} neexistuje")
                continue
            referenced.add(f"{file_name}:{member}")
            if "per" in fields:
                continue
            literal = _par_code_default(text, member)
            if literal is None:
                errors.append(f"{par_id}: vychozi hodnotu {member} v {file_name} nejde zjistit")
            elif _par_normalize(literal) != _par_normalize(expected):
                errors.append(
                    f"{par_id}: default {expected} neodpovida kodu {file_name}:{member} = {literal}"
                )
    for missing in sorted(_par_config_members(files) - referenced):
        errors.append(f"konfiguracni parametr {missing} nema radek PAR v S5")
    return errors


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
        # i pro přechod, který by v X8 chyběl.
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

    errors.extend(check_par(inputs["par_doc"], inputs["organism_files"]))

    stats = {
        "par_rows": len(PAR_RE.findall(inputs["par_doc"])),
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
    # Soubory modelu organismu bez komentářů; klíč je název souboru (názvy jsou v modelu jedinečné).
    organism_files = {}
    for path in sorted(ORGANISM_DIR.rglob("*.cs")):
        if {"bin", "obj"} & set(path.relative_to(ORGANISM_DIR).parts):
            continue
        organism_files[path.name] = "\n".join(
            line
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
        "par_doc": M06_DOC.read_text(encoding="utf-8"),
        "organism_files": organism_files,
        "generated_graph": generuj_diagramy.render(),
        "generated_workflows": {
            "jelen": generuj_diagramy.render_workflow(),
            "vlk": generuj_diagramy.render_workflow_vlk(),
        },
    }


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

    # Od řezu 4B (DEV.131) jsou TR.Hunt.79/80 v X8, reálná data musí projít
    # bez jediné chyby; dřívější tolerance chybějících řádků by kontrolu oslabila.
    real_errors, _ = collect_errors(inputs)
    if real_errors:
        failures.append(f"realna data: chyby {real_errors}")
        print("self-test SELHAL: realna data neprochazi")
        for error in real_errors:
            print(" -", error)
    else:
        print("self-test OK: realna data prochazi bez chyby (0 chyb)")

    # Základ pro mutace je kopie reálných dat; mutace musí neshodu odhalit.
    if real_errors:
        return 1
    base = _copy_inputs(inputs)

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

    def mutate_x8_missing_79(copied):
        # Audit 4B: řádek TR.Hunt.79 v X8 je od řezu 4B povinný (DEV.131).
        copied["koncept"] = re.sub(
            r"^- TR\.Hunt\.79 \|.*\n", "", copied["koncept"], count=1, flags=re.MULTILINE
        )
        if "- TR.Hunt.79 |" in copied["koncept"]:
            raise ValueError("self-test: radek TR.Hunt.79 v X8 se nepodarilo odebrat")

    def mutate_x8_missing_feed_02(copied):
        # Řez 5C: řádek TR.Feed.02 v X8 musí sedět s grafem WF.Feed.
        copied["koncept"] = re.sub(
            r"^- TR\.Feed\.02 \|.*\n", "", copied["koncept"], count=1, flags=re.MULTILINE
        )
        if "- TR.Feed.02 |" in copied["koncept"]:
            raise ValueError("self-test: radek TR.Feed.02 v X8 se nepodarilo odebrat")

    def mutate_activities(copied):
        copied["activities_code"] = copied["activities_code"].replace(
            "ST.Hunt.vypad", "ST.Hunt.vypadX"
        )

    def mutate_par_default(copied):
        # Řádek PAR s hodnotou, která už nesouhlasí s výchozí hodnotou v kódu.
        copied["par_doc"] = _replace_once(
            copied["par_doc"],
            "- PAR.M06.stalk_max_ticks | unit=tik | default=1200",
            "- PAR.M06.stalk_max_ticks | unit=tik | default=1300",
        )

    def mutate_par_missing_row(copied):
        # Chybí řádek PAR pro existující konfigurační parametr (catch_range_m).
        lines = copied["par_doc"].split("\n")
        kept = [line for line in lines if not line.startswith("- PAR.M06.catch_range_m |")]
        if len(kept) == len(lines):
            raise ValueError("self-test: v kopii dat chybi radek PAR.M06.catch_range_m, data se zmenila")
        copied["par_doc"] = "\n".join(kept)

    def mutate_par_unknown_identifier(copied):
        # Řádek PAR odkazuje na člen, který v souboru neexistuje.
        copied["par_doc"] = _replace_once(
            copied["par_doc"], "ActivitiesConfiguration.cs:CatchRangeM", "ActivitiesConfiguration.cs:CatchRangeXM"
        )

    def mutate_par_new_member(copied):
        # Nový konfigurační parametr v kódu bez řádku PAR.
        files = dict(copied["organism_files"])
        files["ActivitiesConfiguration.cs"] = _replace_once(
            files["ActivitiesConfiguration.cs"],
            "MovementMode huntChaseMode = MovementMode.Sprint)",
            "MovementMode huntChaseMode = MovementMode.Sprint, double novyParametrM = 7)",
        )
        copied["organism_files"] = files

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
        ("X8: chybi radek TR.Hunt.79", mutate_x8_missing_79, "TR.Hunt.79"),
        ("kod cinnosti: chybi krok ST.Hunt.vypad", mutate_activities, "ST.Hunt.vypad"),
        ("graf vlk: zastaraly vuci generatoru", mutate_stale_graph, "neodpovida generatoru"),
        ("PAR: chybi radek catch_range_m", mutate_par_missing_row, "ActivitiesConfiguration.cs:CatchRangeM nema radek PAR"),
        ("PAR: code= ukazuje na neexistujici clen", mutate_par_unknown_identifier, "CatchRangeXM"),
        ("PAR: novy konfiguracni parametr bez radku", mutate_par_new_member, "NovyParametrM nema radek PAR"),
        ("PAR: default stalk_max_ticks nesouhlasi s kodem", mutate_par_default, "PAR.M06.stalk_max_ticks"),
        ("X8: chybi radek TR.Feed.02", mutate_x8_missing_feed_02, "TR.Feed.02"),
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
        f"{stats['checked_tr']} s id TR overeno proti X8 a kodu; {stats['par_rows']} radku PAR "
        f"proti kodu; graf workflow "
        f"jelen {counts['jelen']} a vlk {counts['vlk']} prechodu, tabulka "
        f"prechodu {stats['catalog_rows']} radku proti X8, sjednoceni grafu "
        "a kodu cinnosti"
    )
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
