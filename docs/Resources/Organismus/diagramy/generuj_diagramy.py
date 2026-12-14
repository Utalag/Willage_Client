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
    "Score": ("Skóre utility<br/>priorita minus cena<br/>(vážený průměr složek), OPEN.15", "box"),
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


# Graf workflow strany jelena (rez 3B): stavy a prechody podle X8,
# tabulka prechodu v ActivityCatalog.WorkflowTransitions.
WORKFLOW_NODES = {
    "EscapeStart": ("ST.Escape.Start<br/>WF.Escape", "box"),
    "EscapeEvaluateThreat": ("ST.Escape.EvaluateThreat<br/>poloha hrozby z IWorldQuery", "box"),
    "EscapeChooseSafePoint": ("ST.Escape.ChooseSafePoint<br/>smer pryc od hrozby, MoveAway", "box"),
    "EscapeRunning": ("ST.Escape.Running<br/>drzeny utek, bezpecna vzdalenost 30 m", "box"),
    "EscapeSafeReached": ("ST.Escape.SafeReached<br/>navrat do M06", "round"),
    "RestStart": ("ST.Rest.Start<br/>WF.Rest", "box"),
    "RestFindPlace": ("ST.Rest.FindPlace<br/>presun k bodu odpocinku", "box"),
    "RestLieDown": ("ST.Rest.LieDown", "box"),
    "RestResting": ("ST.Rest.Resting<br/>ucinek Rest v hernich hodinach", "box"),
    "RestWakeUp": ("ST.Rest.WakeUp<br/>navrat do M06", "round"),
    "EatStart": ("ST.Eat.Start<br/>WF.Eat", "box"),
    "EatFindSource": ("ST.Eat.FindSource<br/>presun ke zdroji podle ResourceId", "box"),
    "EatChooseFood": ("ST.Eat.ChooseFood<br/>prevalidovani zdroje", "box"),
    "EatEating": ("ST.Eat.Eating<br/>ucinek v bodech za herni hodinu", "box"),
    "EatDone": ("ST.Eat.Done<br/>navrat do M06", "round"),
    "DrinkStart": ("ST.Drink.Start<br/>WF.Drink", "box"),
    "DrinkFindSource": ("ST.Drink.FindSource<br/>presun ke zdroji podle ResourceId", "box"),
    "DrinkCheckSafety": ("ST.Drink.CheckSafety<br/>prevalidovani zdroje", "box"),
    "DrinkDrinking": ("ST.Drink.Drinking<br/>ucinek v bodech za herni hodinu", "box"),
    "DrinkDone": ("ST.Drink.Done<br/>navrat do M06", "round"),
    "IdleStart": ("ST.Idle.Start<br/>WF.Idle", "box"),
    "IdleWaiting": ("ST.Idle.Waiting<br/>cekani na nove rozhodnuti", "round"),
}

WORKFLOW_EDGES = [
    ("EscapeStart", "EscapeEvaluateThreat", "hrozba Detected, vrstva L1", "TR.Escape.01"),
    ("EscapeEvaluateThreat", "EscapeChooseSafePoint", "smer od hrozby urcen", "TR.Escape.02"),
    ("EscapeChooseSafePoint", "EscapeRunning", "bezpecny bod zvolen", "TR.Escape.03"),
    ("EscapeRunning", "EscapeSafeReached", "bezpecna vzdalenost dosazena, hrozba mimo svet, nebo za dosahem videni", "TR.Escape.04"),
    ("RestStart", "RestFindPlace", "misto hledano", "TR.Rest.01"),
    ("RestFindPlace", "RestLieDown", "misto nalezeno nebo aktualni pozice", "TR.Rest.02"),
    ("RestLieDown", "RestResting", "tvor ulehl", "TR.Rest.03"),
    ("RestResting", "RestWakeUp", "unava klesla pod prah, nebo uplynuly planovane tiky", "TR.Rest.04"),
    ("EatStart", "EatFindSource", "zdroj hledan", "TR.Eat.01"),
    ("EatFindSource", "EatChooseFood", "zdroj nalezen, dorazeni v toleranci", "TR.Eat.02"),
    ("EatChooseFood", "EatEating", "potrava vybrana, zdroj prevalidovan", "TR.Eat.03"),
    ("EatEating", "EatDone", "hlad na 0, nebo uplynuly planovane tiky", "TR.Eat.04"),
    ("DrinkStart", "DrinkFindSource", "zdroj hledan", "TR.Drink.01"),
    ("DrinkFindSource", "DrinkCheckSafety", "zdroj nalezen, dorazeni v toleranci", "TR.Drink.02"),
    ("DrinkCheckSafety", "DrinkDrinking", "misto bezpecne, zdroj prevalidovan", "TR.Drink.03"),
    ("DrinkDrinking", "DrinkDone", "zizen na 0, nebo uplynuly planovane tiky", "TR.Drink.04"),
    ("IdleStart", "IdleWaiting", "cekani", "TR.Idle.01"),
]


# Graf workflow strany vlka (rez 4B): v1 kroky WF.Hunt a prechody tabulky
# katalogu vcetne TR.Hunt.79/80 (R4-05) a zpetnych hran tichych smycek
# TR.Hunt.40/73/64, ktere se v logu nezapisuji (plan rezu 4, sekce 5.1).
# Rozhodovaci kroky (type=decision v X8) jsou kosodverce, konce (type=end)
# kulate jako u grafu jelena, ostatni kroky obdelniky.
HUNT_NODES = {
    "HuntHlad": ("ST.Hunt.hlad<br/>WF.Hunt, vstup zameru", "box"),
    "HuntHledani": ("ST.Hunt.hledani<br/>stoji na miste, korist nevnimana", "box"),
    "HuntVnimana": ("ST.Hunt.vnimana<br/>korist vnimana?", "diamond"),
    "HuntHledaniKonec": ("ST.Hunt.hledani_konec<br/>uplynul SearchLimitTicks?", "diamond"),
    "HuntUtika": ("ST.Hunt.utika<br/>korist utika?", "diamond"),
    "HuntPlizeni": ("ST.Hunt.plizeni<br/>priblizeni, Walk a Sneak podle pasma", "box"),
    "HuntBlizko": ("ST.Hunt.blizko<br/>vzdalenost v dosahu vypadu?", "diamond"),
    "HuntVsimla": ("ST.Hunt.vsimla<br/>korist utika?", "diamond"),
    "HuntZtrata": ("ST.Hunt.ztrata<br/>vnimani, unava a strop plizeni", "diamond"),
    "HuntVypad": ("ST.Hunt.vypad<br/>sprint ke koristi, poradi kontrol R4-05", "box"),
    "HuntStihani": ("ST.Hunt.stihani<br/>sprint ke koristi", "box"),
    "HuntDosazeno": ("ST.Hunt.dosazeno<br/>vzdalenost v dosahu uloveni?", "diamond"),
    "HuntVzVnimani": ("ST.Hunt.vz_vnimani<br/>korist mimo vnimani?", "diamond"),
    "HuntUnava": ("ST.Hunt.unava<br/>unava Tired nebo prazdny sprint?", "diamond"),
    "HuntVzCas": ("ST.Hunt.vz_cas<br/>uplynul HuntMaxChaseTicks?", "diamond"),
    "HuntDostizeni": ("ST.Hunt.dostizeni<br/>retezi boj", "box"),
    "HuntBoj": ("ST.Hunt.boj<br/>rez 4 retezi vysledek, M11 az rez 6", "box"),
    "HuntBojVysl": ("ST.Hunt.boj_vysl<br/>vysledek boje, rez 4 vzdy uloveni", "diamond"),
    "HuntUloveni": ("ST.Hunt.uloveni<br/>korist mrtva", "box"),
    "HuntUlovek": ("ST.Hunt.ulovek<br/>NotifyEvent WorkflowCompleted, Caught", "round"),
    "HuntVzdani": ("ST.Hunt.vzdani<br/>pauza lovu pres SetHuntPauseUntil", "box"),
    "HuntPauza": ("ST.Hunt.pauza<br/>pauza bezi v rozhodovani", "box"),
    "HuntM06": ("ST.Hunt.m06<br/>NotifyEvent WorkflowFailed, navrat do M06", "round"),
}

HUNT_EDGES = [
    ("HuntHlad", "HuntHledani", "vstup zameru lovu", "TR.Hunt.01"),
    ("HuntHledani", "HuntVnimana", "hledani bezi, vyhodnoceni vnimani", "TR.Hunt.05"),
    ("HuntVnimana", "HuntUtika", "korist vnimana", "TR.Hunt.06"),
    ("HuntVnimana", "HuntHledaniKonec", "korist nevnimana", "TR.Hunt.09"),
    ("HuntHledaniKonec", "HuntM06", "SearchLimitTicks uplynul, SearchTimeout bez pauzy", "TR.Hunt.74"),
    ("HuntHledaniKonec", "HuntHledani", "ticha smycka, v logu se nezapisuje", "TR.Hunt.73"),
    ("HuntUtika", "HuntStihani", "korist utika", "TR.Hunt.19"),
    ("HuntUtika", "HuntPlizeni", "korist neutika", "TR.Hunt.20"),
    ("HuntPlizeni", "HuntBlizko", "plizeni bezi, vyhodnoceni vzdalenosti", "TR.Hunt.34"),
    ("HuntBlizko", "HuntVypad", "vzdalenost v dosahu vypadu LungeRangeM", "TR.Hunt.35"),
    ("HuntBlizko", "HuntVsimla", "vzdalenost nad dosahem vypadu", "TR.Hunt.36"),
    ("HuntVsimla", "HuntStihani", "korist utika", "TR.Hunt.37"),
    ("HuntVsimla", "HuntZtrata", "korist neutika", "TR.Hunt.38"),
    ("HuntZtrata", "HuntVzdani", "korist nevnimana, unava Tired, nebo strop plizeni", "TR.Hunt.39"),
    ("HuntZtrata", "HuntPlizeni", "ticha smycka, v logu se nezapisuje", "TR.Hunt.40"),
    ("HuntVypad", "HuntBoj", "vzdalenost v dosahu uloveni CatchRangeM, prednost pred vzdanim", "TR.Hunt.41"),
    ("HuntVypad", "HuntStihani", "korist utika a je nad dosahem vypadu", "TR.Hunt.79"),
    ("HuntVypad", "HuntVzdani", "vnimani ztraceno, unava, nebo cas honu", "TR.Hunt.80"),
    ("HuntStihani", "HuntDosazeno", "stihani bezi, vyhodnoceni dosazeni", "TR.Hunt.56"),
    ("HuntDosazeno", "HuntDostizeni", "vzdalenost v dosahu uloveni CatchRangeM", "TR.Hunt.57"),
    ("HuntDosazeno", "HuntVzVnimani", "korist jeste nedosazena", "TR.Hunt.58"),
    ("HuntVzVnimani", "HuntVzdani", "korist nevnimana nebo mimo svet", "TR.Hunt.59"),
    ("HuntVzVnimani", "HuntUnava", "korist stale vnimana", "TR.Hunt.60"),
    ("HuntUnava", "HuntVzdani", "unava Tired nebo prazdny sprint", "TR.Hunt.61"),
    ("HuntUnava", "HuntVzCas", "unava pod prahem a sprint zbyva", "TR.Hunt.62"),
    ("HuntVzCas", "HuntVzdani", "HuntMaxChaseTicks uplynul", "TR.Hunt.63"),
    ("HuntVzCas", "HuntStihani", "ticha smycka, v logu se nezapisuje", "TR.Hunt.64"),
    ("HuntDostizeni", "HuntBoj", "korist dostizena", "TR.Hunt.43"),
    ("HuntBoj", "HuntBojVysl", "boj skoncil, rez 4 bez M11", "TR.Hunt.42"),
    ("HuntBojVysl", "HuntUloveni", "korist mrtva, vetev preziti az rez 6", "TR.Hunt.45"),
    ("HuntUloveni", "HuntUlovek", "vznika mrtvola, hlad klesa az krmenim", "TR.Hunt.52"),
    ("HuntVzdani", "HuntPauza", "hon vzdan, pauza lovu nastavena", "TR.Hunt.65"),
    ("HuntPauza", "HuntM06", "navrat do rozhodovani M06", "TR.Hunt.66"),
]

# WF.Feed (rez 5A): stejna tabulka prechodu jako v ActivityCatalog.
FEED_NODES = {
    "FeedStart": ("ST.Feed.Start<br/>WF.Feed", "box"),
    "FeedGoToCarcass": ("ST.Feed.GoToCarcass<br/>presun k mrtvole", "box"),
    "FeedFeeding": ("ST.Feed.Feeding<br/>ucinek a spotreba mrtvoly", "box"),
    "FeedDone": ("ST.Feed.Done<br/>navrat do M06", "round"),
}

FEED_EDGES = [
    ("FeedStart", "FeedGoToCarcass", "cesta k mrtvole", "TR.Feed.01"),
    ("FeedGoToCarcass", "FeedFeeding", "tvor u mrtvoly", "TR.Feed.02"),
    ("FeedFeeding", "FeedDone", "nasyceni nebo mrtvola spotrebovana", "TR.Feed.03"),
]


def _render_workflow(nodes, edges, note: str) -> str:
    lines = [
        "%% Generovano nastrojem generuj_diagramy.py, rucne neupravovat.",
        "%% Zdroj pravdy: KONCEPT_ORGANISMU.md X8 a tabulka prechodu v ActivityCatalog.",
        "flowchart TD",
    ]
    for node_id, (label, shape) in nodes.items():
        if shape == "diamond":
            lines.append(f'    {node_id}{{"{label}"}}')
        elif shape == "round":
            lines.append(f'    {node_id}("{label}")')
        else:
            lines.append(f'    {node_id}["{label}"]')
    for source, target, label, transition_id in edges:
        lines.append(f'    {source} -->|"{transition_id}: {label}"| {target}')
    lines.append(note)
    return "\n".join(lines) + "\n"


def render_workflow() -> str:
    return _render_workflow(
        WORKFLOW_NODES,
        WORKFLOW_EDGES,
        "    %% Dokonceni, selhani a ztrata cile jdou jen pres NotifyEvent do M06.",
    )


def render_workflow_vlk() -> str:
    nodes = {**HUNT_NODES, **FEED_NODES}
    edges = [*HUNT_EDGES, *FEED_EDGES]
    return _render_workflow(
        nodes,
        edges,
        "    %% Zpetne hrany tichych smycek TR.Hunt.40/73/64 se v logu nezapisuji (plan rezu 4, sekce 5.1).",
    )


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
    workflow = HERE / "m06-workflow-jelen.mmd"
    workflow.write_text(render_workflow(), encoding="utf-8")
    print(f"zapsano {workflow.name}: {len(WORKFLOW_NODES)} uzlu, {len(WORKFLOW_EDGES)} prechodu")
    vlk = HERE / "m06-workflow-vlk.mmd"
    vlk.write_text(render_workflow_vlk(), encoding="utf-8")
    print(f"zapsano {vlk.name}: {len(HUNT_NODES) + len(FEED_NODES)} uzlu, "
          f"{len(HUNT_EDGES) + len(FEED_EDGES)} prechodu")


if __name__ == "__main__":
    main()
