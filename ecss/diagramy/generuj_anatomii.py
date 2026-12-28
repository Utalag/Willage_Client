#!/usr/bin/env python3
"""Generuje Mermaid diagram anatomie a tabulku dopocetenych parametru.

Zdroj pravdy: ecss/katalog/*.json a ecss/model/model.json.
Vystup: anatomie.mmd a README.md vedle tohoto skriptu.
Rucne se vystupy neupravuji, po zmene katalogu spustit znovu:

    python3 ecss/diagramy/generuj_anatomii.py

Anatomie je po migraci N1 vnorena: objekty tela se skupinou
a variantou nesou entity uvnitr, pocet entity je na jeden objekt.
"""
import collections
import json
import pathlib

ROOT = pathlib.Path(__file__).resolve().parents[2]
OUT = pathlib.Path(__file__).resolve().parent
ENTITIES = ["clovek", "clovek_lidsky_strop", "vlk_obecny",
            "jelen_evropsky", "zajic_polni"]
DETAIL = ["clovek", "vlk_obecny"]
PAIRED_ENTITIES = {"oci", "usi"}
PAIRED_GROUPS = {"koncetina", "kridlo", "ploutev"}
SENSE_ENTITIES = {"oci", "usi", "usta"}


def load(entity_id):
    return json.loads((ROOT / "ecss" / "katalog" /
                       f"{entity_id}.json").read_text(encoding="utf-8"))


def carriers(objects):
    """Nositele funkci: objekty a entity s celkovym poctem v tele."""
    for obj in objects:
        yield obj["functions"], obj["count"]
        for entity in obj["entities"]:
            yield entity["functions"], obj["count"] * entity["count_per_object"]


def entity_total(objects, entity_type):
    return sum(obj["count"] * entity["count_per_object"]
               for obj in objects for entity in obj["entities"]
               if entity["type"] == entity_type)


def object_total(objects, group):
    return sum(obj["count"] for obj in objects if obj["group"] == group)


def compute(entity):
    anatomy = entity["anatomy"]
    objects = anatomy["objects"]
    raw = {r["metric_id"]: r["value"] for r in entity["raw_values"]}
    obs = {o["metric_id"]: o["value"] for o in entity["observations"]}
    by_function = collections.Counter()
    for functions, count in carriers(objects):
        for fn in functions:
            by_function[fn] += count
    grip_parts = sum(count for functions, count in carriers(objects)
                     if "uchop" in functions)
    grip_without_movement = sum(
        count for functions, count in carriers(objects)
        if "uchop" in functions and "pohyb" not in functions)
    # R2-17 a R2-27, shodne s EcssAnatomy.FreePartCount v jadru ECSS.
    free_parts = max(0, min(anatomy["grip_capable_part_count"],
                            grip_without_movement))
    body_length = max(raw.get("height_m", 0), raw.get("length_m", 0))
    sprint = obs.get("sprint_speed_ms")
    sprint_lengths = sprint / body_length if sprint and body_length else None
    laps = []
    if anatomy["grip_type"] != "zadny" and grip_parts == 0:
        laps.append("uchop bez nositele s funkci uchop")
    for entity_type in sorted(PAIRED_ENTITIES):
        count = entity_total(objects, entity_type)
        if count % 2:
            laps.append(f"lichy pocet parove entity {entity_type}: {count}")
    paired_objects = collections.Counter()
    for obj in objects:
        if obj["group"] in PAIRED_GROUPS:
            paired_objects[(obj["group"], obj["variant"])] += obj["count"]
    for (group, variant), count in sorted(paired_objects.items()):
        if count % 2:
            laps.append(f"lichy pocet paroveho objektu {group}/{variant}: {count}")
    heads = object_total(objects, "hlava")
    if heads and entity_total(objects, "usta") > heads:
        laps.append("vice ust nez hlav")
    if by_function.get("pohyb", 0) == 1 and sprint:
        laps.append("jediny nositel pohybu pri rychlosti po zemi")
    if sprint_lengths is not None and sprint_lengths > 30:
        laps.append(f"sprint {sprint_lengths:.1f} delek tela/s nad prah 30")
    if object_total(objects, "kridlo") and raw.get("mass_kg", 0) > 30:
        laps.append("kridla pri hmotnosti nad 30 kg")
    if not anatomy.get("no_trunk") and object_total(objects, "trup") == 0:
        laps.append("profil bez trupu")
    return {
        "records": len(objects),
        "objects_total": sum(obj["count"] for obj in objects),
        "entities_total": sum(obj["count"] * entity["count_per_object"]
                              for obj in objects for entity in obj["entities"]),
        "by_function": dict(by_function),
        "vital": sum(obj["count"] for obj in objects if obj["is_vital"]),
        "grip_parts": grip_parts,
        "free_parts": free_parts,
        "sense_organs": sum(entity_total(objects, t) for t in SENSE_ENTITIES),
        "mass_kg": raw.get("mass_kg"),
        "height_m": raw.get("height_m"),
        "length_m": raw.get("length_m"),
        "sprint_ms": sprint,
        "sprint_lengths": sprint_lengths,
        "laps": laps,
    }


def fmt(value, digits=2):
    if value is None:
        return "neuvedeno"
    text = f"{value:.{digits}f}"
    if "." in text:
        text = text.rstrip("0").rstrip(".")
    return text.replace(".", ",")


def summary_lines(entity, stats):
    fn = stats["by_function"]
    return [
        f"objekty {stats['objects_total']} v {stats['records']} zaznamech, "
        f"entity celkem {stats['entities_total']}",
        f"pohyb {fn.get('pohyb', 0)}, uchop {fn.get('uchop', 0)}, "
        f"utok {fn.get('utok', 0)}, smysl {fn.get('smysl', 0)}, "
        f"obrana {fn.get('obrana', 0)}",
        f"vitalni objekty {stats['vital']}, smyslove organy {stats['sense_organs']}",
        f"volne casti {stats['free_parts']} (minimum podle R2-27)",
        f"sprint {fmt(stats['sprint_lengths'], 1)} delek tela/s, "
        f"lapsy: {'; '.join(stats['laps']) if stats['laps'] else 'zadne'}",
    ]


def build_mermaid(entities, stats):
    lines = [
        "%% Generovano nastrojem generuj_anatomii.py, rucne neupravovat.",
        "%% Zdroj pravdy: ecss/katalog/*.json a ecss/model/model.json.",
        "%% Hodnoty profilu jsou pracovni odhad (estimated, R2-18).",
        "flowchart TD",
        '    subgraph Model["Obecny model anatomie po migraci N1"]',
        '        Profile["AnatomyProfile<br/>grip_type, grip_capable_part_count<br/>vnorene objekty tela"]',
        '        Object["AnatomyObject<br/>group, variant, count, functions<br/>is_vital, defense_code"]',
        '        Entity["AnatomyEntity<br/>type, count_per_object, functions<br/>defense_code, variant"]',
        '        Free[("Dopoctene: volne casti<br/>minimum z deklarovaneho poctu<br/>a nositelu uchopu bez pohybu, R2-27")]',
        '        Laps{"Lapsy anatomie<br/>proti rozmerum"}',
        "        Profile --> Object",
        "        Object --> Entity",
        "        Object --> Free",
        "        Entity --> Free",
        "        Object --> Laps",
        "    end",
    ]
    for entity_id in DETAIL:
        entity, st = entities[entity_id], stats[entity_id]
        prefix = entity_id.split("_")[0].capitalize()
        anatomy = entity["anatomy"]
        lines.append(f'    subgraph {prefix}["{entity["name"]}"]')
        lines.append(
            f'        {prefix}Root(["{entity["name"]}<br/>uchop '
            f'{anatomy["grip_type"]}, deklarovano '
            f'{anatomy["grip_capable_part_count"]}<br/>'
            f'hmotnost {fmt(st["mass_kg"], 0)} kg, vyska '
            f'{fmt(st["height_m"])} m, delka {fmt(st["length_m"])} m"])')
        for obj in anatomy["objects"]:
            node = f"{prefix}_{obj['group']}_{obj['variant']}"
            functions = ", ".join(obj["functions"]) or "bez funkce"
            vital = ", vitalni" if obj["is_vital"] else ""
            lines.append(
                f'        {node}["{obj["group"]}/{obj["variant"]} x{obj["count"]}<br/>'
                f'{functions}{vital}<br/>obrana {obj["defense_code"]}"]')
            lines.append(f"        {prefix}Root --> {node}")
            for entity_in in obj["entities"]:
                enode = f"{node}_{entity_in['type']}"
                efunctions = ", ".join(entity_in["functions"]) or "bez funkce"
                total = obj["count"] * entity_in["count_per_object"]
                lines.append(
                    f'        {enode}["{entity_in["type"]} x{entity_in["count_per_object"]} '
                    f'na objekt, celkem {total}<br/>{efunctions}<br/>'
                    f'obrana {entity_in["defense_code"]}"]')
                lines.append(f"        {node} --> {enode}")
        summary = "<br/>".join(summary_lines(entity, st))
        lines.append(f'        {prefix}Sum[("Dopoctene parametry<br/>{summary}")]')
        lines.append(f"        {prefix}Root --> {prefix}Sum")
        lines.append("    end")
    lines.append('    subgraph Dopocty["Dopoctene parametry vsech entit"]')
    for entity_id in ENTITIES:
        entity, st = entities[entity_id], stats[entity_id]
        node = "Sum_" + entity_id
        summary = "<br/>".join(summary_lines(entity, st))
        lines.append(f'        {node}[("{entity["name"]}<br/>{summary}")]')
    lines.append("    end")
    lines.append("    Profile -.-> ClovekRoot")
    lines.append("    Profile -.-> VlkRoot")
    return "\n".join(lines) + "\n"


def build_readme(entities, stats):
    rows = []
    for entity_id in ENTITIES:
        entity, st = entities[entity_id], stats[entity_id]
        fn = st["by_function"]
        anatomy = entity["anatomy"]
        rows.append(
            f"| {entity['name']} | {anatomy['grip_type']} | "
            f"{anatomy['grip_capable_part_count']} | {st['free_parts']} | "
            f"{st['objects_total']} ({st['records']}) | {st['entities_total']} | "
            f"{fn.get('pohyb', 0)} | "
            f"{fn.get('uchop', 0)} | {fn.get('utok', 0)} | "
            f"{fn.get('smysl', 0)} | {fn.get('obrana', 0)} | "
            f"{st['vital']} | {st['sense_organs']} | "
            f"{fmt(st['sprint_lengths'], 1)} | "
            f"{'; '.join(st['laps']) if st['laps'] else 'žádné'} |")
    return """# Diagramy ECSS

Ruční zdroje diagramů datového modelu ECSS, negenerují se:
[datovy-model-zavislosti.mmd](datovy-model-zavislosti.mmd),
[anatomie-objektova.mmd](anatomie-objektova.mmd),
[hlava.mmd](hlava.mmd) a
[anatomie-hloubka.mmd](anatomie-hloubka.mmd) a
[oblasti-datoveho-modelu.mmd](oblasti-datoveho-modelu.mmd), dokument je
[../DATOVY_MODEL_ECSS.md](../DATOVY_MODEL_ECSS.md). Diagram anatomie
do hloubky patří k sekci 2.10 datového modelu: oblasti těla, sdílené
moduly, dopočty a herní datový balíček podle potřeby hry. Diagram
oblastí patří k sekci 2.11: anatomie, fyzické metriky, intelekt
a inteligence, sociální chování, osobnost, převzaté potřeby
a speciální schopnosti jako modifikátory hodnot.

## Diagram anatomie

Mermaid diagram anatomie s dopočtenými parametry je v souboru
[anatomie.mmd](anatomie.mmd). Generuje ho nástroj
[generuj_anatomii.py](generuj_anatomii.py) z katalogu
`ecss/katalog/*.json` a modelu `ecss/model/model.json`, ručně se
výstupy neupravují:

    python3 ecss/diagramy/generuj_anatomii.py

Anatomie je po migraci N1 vnořená: objekty těla se skupinou
a variantou, například hlava, trup a končetina ve variantě ruka,
nesou entity uvnitř, například oči, uši a ústa v hlavě. Počet
entity je na jeden objekt, celkový počet v těle je dopočet, takže
hydra má oči dopočtem a ztráta hlavy odebere její entity. Profil
nese typ úchopu a deklarovaný počet částí schopných úchopu. Volné
části se neukládají, dopočítávají se jako minimum z deklarovaného
počtu a součtu nositelů úchopu bez funkce pohybu přes objekty
i entity podle R2-27, shodně s `EcssAnatomy.FreePartCount`
v jádru ECSS. Hodnoty profilů jsou pracovní odhad (`estimated`,
R2-18), trup a varianta ocasu jsou pracovní hodnoty podle D5
k doladění a jelení parohy jsou oprava dat z migrace N1.

## Dopočtené parametry

| Entita | Úchop | Deklarováno | Volné části | Objektů celkem (záznamů) | Entit celkem | Pohyb | Úchop | Útok | Smysl | Obrana | Vitální objekty | Smyslové orgány | Sprint délek těla/s | Lapsy |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---|
""" + "\n".join(rows) + """

Lapsy anatomie proti rozměrům se počítají podle pracovního pravidla
z plánu řezu 2 přesunutého na entity a objekty: úchop bez nositele
s funkcí uchop, lichý počet párové entity oci a usi nebo párového
objektu koncetina, kridlo a ploutev podle varianty, více úst než
hlav, jediný nositel pohybu při rychlosti po zemi, sprint nad
30 délek těla za sekundu, křídla při hmotnosti nad 30 kg a profil
bez trupu podle D7. Prahy jsou pracovní návrh, katalog žádný laps
nehlásí.
"""


def main():
    entities = {entity_id: load(entity_id) for entity_id in ENTITIES}
    stats = {entity_id: compute(entities[entity_id])
             for entity_id in ENTITIES}
    (OUT / "anatomie.mmd").write_text(
        build_mermaid(entities, stats), encoding="utf-8")
    (OUT / "README.md").write_text(
        build_readme(entities, stats), encoding="utf-8")
    for entity_id in ENTITIES:
        print(entity_id, stats[entity_id])


if __name__ == "__main__":
    main()
