#!/usr/bin/env python3
"""Generátor Mermaid grafů organismu (offline nástroj podle AGENTS.md).

Zdroj pravdy pro stavy a přechody je specifikace X8 (WF, ST, TR v
KONCEPT_ORGANISMU.md) a kód M06. Graf je pohled, ne zdroj; vygenerované
.mmd se ručně neupravují, oprava patří do dat níže a do zdroje pravdy.
Shodu grafu s X8 a kódem ověřuje kontrola_shody.py.

Použití: python3 generuj_diagramy.py
"""

from pathlib import Path

HERE = Path(__file__).resolve().parent

# Uzly grafu rozhodování po řezu 2: id uzlu -> (popisek, tvar).
# Uzly m06_decide, Escape, Rest a AnyActivity odpovídají stavům ST.Prehled z X8.
NODES = {
    "Trigger": ("Kadence cca 1 s, nebo událost<br/>Detected, boj, ztráta cíle,<br/>konec workflow (OPEN.17)", "round"),
    "m06_decide": ("M06 rozhodování<br/>vrstvy L1, L2, L3<br/>ST.Prehled.m06_decide", "diamond"),
    "Escape": ("Escape, vrstva L1<br/>WF.Escape<br/>ST.Prehled.Escape", "box"),
    "Rest": ("Rest, vrstva L2 vynucený<br/>WF.Rest<br/>ST.Prehled.Rest", "box"),
    "AnyActivity": ("Činnost vrstvy L3, utilita<br/>ST.Prehled.AnyActivity", "box"),
    "Idle": ("Idle, fallback<br/>WF.Idle, ST.Idle.Waiting", "box"),
    "Deferred": ("Odložený záměr po L2<br/>deferred_action, target, score<br/>INT.11", "round"),
    "Assembly": ("Sestavování kandidátů v M06<br/>katalog konfigurace, potřeby,<br/>spouštěče, vnímání, IWorldQuery<br/>OPEN.64, OPEN.66, EvaluateCandidates", "box"),
    "Admissibility": ("Přípustnost kandidátů<br/>UnknownActivity, TriggerNotMet,<br/>HuntPaused, MissingMeans, TargetInvalid", "box"),
    "Score": ("Skóre utility<br/>priorita minus odečtená cena<br/>s převodními vahami, OPEN.15", "box"),
    "Commitment": ("Závazek a hystereze<br/>CommitmentTicks, score_at_selection<br/>CommitmentHeld, remíza drží aktuální", "diamond"),
    "DeferredDropped": ("Odložený záměr zrušen<br/>útěk ho neukládá a ruší<br/>OPEN.14 varianta B", "round"),
}

# Přechody: (z uzlu, do uzlu, popisek, id TR z X8 nebo prázdné, čárkovaně).
# Id TR musí existovat v X8 a směr musí odpovídat záznamu TR (kontrola_shody.py).
EDGES = [
    ("Trigger", "m06_decide", "SelectIntent, důvod přepočtu v logu", "", False),
    ("m06_decide", "Escape", "L1: Detected a hrozba mimo whitelist", "TR.Prehled.11", False),
    ("AnyActivity", "Escape", "L1 přerušení, M06.EV.IntentInterrupted", "TR.Prehled.14", False),
    ("Rest", "Escape", "L1 přerušení odpočinku", "TR.Prehled.17", False),
    ("m06_decide", "Rest", "L2: FullyExhausted a výše, M06.EV.ForcedRestTriggered", "TR.Prehled.12", False),
    ("AnyActivity", "Rest", "L2 přerušení činnosti", "TR.Prehled.16", False),
    ("m06_decide", "Assembly", "L3: sestavování kandidátů, v L1 a L2 jen pro záznam s LayerOverride", "", False),
    ("Assembly", "Admissibility", "kandidáti včetně aktuálního a odloženého záměru", "", False),
    ("Admissibility", "Score", "přípustní kandidáti, faktor skutečné vzdálenosti", "", False),
    ("Score", "Commitment", "skóre po odečtu ceny", "", False),
    ("Commitment", "AnyActivity", "L3 vítěz se skóre větším než 0", "", False),
    ("Commitment", "Idle", "žádný přípustný kandidát s kladným skóre, NonPositiveScore", "", False),
    ("Escape", "m06_decide", "bezpečná vzdálenost, návrat do M06", "TR.Prehled.18", False),
    ("Rest", "m06_decide", "únava pod prahem, návrat do M06", "TR.Prehled.19", False),
    ("AnyActivity", "m06_decide", "hotovo, selhání, ztráta cíle", "TR.Prehled.20", False),
    ("AnyActivity", "Deferred", "L2 přerušení uloží záměr, INT.11", "", True),
    ("Deferred", "m06_decide", "obnova po L2 Restu jako kandidát Deferred", "", True),
    ("Escape", "DeferredDropped", "L1 útěk ruší odložený záměr, po útěku rozhoduje M06 znovu", "", True),
]


def render() -> str:
    lines = [
        "%% Generovano nastrojem generuj_diagramy.py, rucne neupravovat.",
        "%% Zdroj pravdy: KONCEPT_ORGANISMU.md X8 a kod cs/Willage.Organism/Decision.",
        "flowchart TD",
    ]
    for node_id, (label, shape) in NODES.items():
        if shape == "diamond":
            lines.append(f'    {node_id}{{"{label}"}}')
        elif shape == "round":
            lines.append(f'    {node_id}("{label}")')
        else:
            lines.append(f'    {node_id}["{label}"]')
    for source, target, label, transition_id, dashed in EDGES:
        text = f"{transition_id}: {label}" if transition_id else label
        arrow = "-.->" if dashed else "-->"
        lines.append(f'    {source} {arrow}|"{text}"| {target}')
    lines.append("    %% Kazde rozhodnuti zapisuje DecisionTrace a udalost M06.EV.DecisionRecorded.")
    return "\n".join(lines) + "\n"


def main() -> None:
    output = HERE / "m06-kostra-rozhodovani.mmd"
    output.write_text(render(), encoding="utf-8")
    print(f"zapsano {output.name}: {len(NODES)} uzlu, {len(EDGES)} prechodu")


if __name__ == "__main__":
    main()
