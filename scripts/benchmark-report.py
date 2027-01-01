#!/usr/bin/env python3
"""Aggregate JSON benchmark runs without external dependencies."""
import collections
import json
import pathlib
import statistics
import sys


def format_value(value, digits=2):
    return "—" if value is None else f"{value:.{digits}f}"


def median(items, getter):
    values = [value for item in items if (value := getter(item)) is not None]
    return statistics.median(values) if values else None


def report(directory):
    groups = collections.defaultdict(list)
    for path in sorted(directory.glob("*.json")):
        data = json.loads(path.read_text())
        if data.get("schemaVersion") != 1:
            raise ValueError(f"Unknown schema: {path}")
        group = (data["npcCount"], data["engine"], data["configuration"],
                 data["vsync"], data["warmupSeconds"], data["requestedSeconds"],
                 data["width"], data["height"])
        groups[group].append(data)

    lines = ["# Terre Vive — résultats P6", "",
             "Médianes des indicateurs par exécution (pas de fusion des distributions).",
             "CPU : 100 % représente un cœur logique. RSS : mémoire résidente échantillonnée.",
             "Le mode headless exécute un nombre fixe de ticks sans limiter le débit ; ses TPS ne sont pas directement comparables aux TPS en jeu.",
             "", "| PNJ | Moteur | Build / VSync | Taille | Éch. / mesure (s) | Essais | FPS | TPS | Frame p95 / p99 (ms) | Tick moy. / p95 / p99 / max (ms) | CPU % | RSS max (Mio) | Cellules fin |",
             "|---:|---|---|---|---|---:|---:|---:|---|---|---:|---:|---:|"]
    for key, items in sorted(groups.items(), key=lambda entry: (entry[0][0], entry[0][1], str(entry[0][2:]))):
        count, engine, config, vsync, warmup, duration, width, height = key
        m = lambda getter: format_value(median(items, getter))
        frame = " / ".join(m(lambda row, k=k: row["frameLatency"][k]) for k in ("p95Milliseconds", "p99Milliseconds"))
        tick = " / ".join(m(lambda row, k=k: row["tickLatency"][k]) for k in ("meanMilliseconds", "p95Milliseconds", "p99Milliseconds", "maxMilliseconds"))
        sync = "—" if vsync is None else ("on" if vsync else "off")
        size = f"{width}×{height}" if width else "—"
        lines.append(f"| {count} | {engine} | {config} / {sync} | {size} | {warmup}/{duration} | {len(items)} | "
                     f"{m(lambda r: r['framesPerSecond'])} | {m(lambda r: r['ticksPerSecond'])} | {frame} | {tick} | "
                     f"{m(lambda r: r['cpuPercentOneCore'])} | {m(lambda r: r['peakSampledRssMiB'])} | "
                     f"{m(lambda r: r['generatedCellsEnd'])} |")
    lines.extend(["", "## Vérification de reproductibilité", "",
                  "Les empreintes de positions ne sont comparables qu'à graine, nombre de PNJ et compteur de ticks identiques.",
                  "Les runs en temps réel peuvent terminer à des ticks différents, notamment en surcharge."])
    signatures = collections.defaultdict(set)
    signatures_counts = collections.Counter()
    for items in groups.values():
        for row in items:
            key = (row["npcCount"], row["seed"], row["endTick"])
            signatures[key].add((row["positionSignature"], row["generatedCellsEnd"]))
            signatures_counts[key] += 1
    matched = [(key, len(values)) for key, values in signatures.items() if signatures_counts[key] > 1]
    if not matched:
        lines.append("- Aucun groupe au même tick final à comparer.")
    else:
        for (count, seed, tick), distinct in sorted(matched):
            lines.append(f"- {count} PNJ, graine {seed}, tick {tick} : {'identique' if distinct == 1 else 'DIVERGENCE'} (positions et nombre de cellules).")
    code = directory / "code-lines.txt"
    if code.exists():
        lines.extend(["", "## Volume de code spécifique", "", "```", code.read_text().strip(), "```",
                      "Les lignes C# des seuls adaptateurs sont comptées ; des aides de présentation communes ou spécifiques dans Application ne sont pas incluses. Ce n\u0027est pas une mesure de maintenabilité."])
    failures = directory / "failures.txt"
    if failures.exists():
        lines.extend(["", "## Échecs", "", "```", failures.read_text().strip(), "```"])
    lines.extend(["", "Les fichiers JSON et journaux bruts, ainsi que machine.txt, sont conservés à côté de ce rapport.",
                  "Un échec de mesure n'est pas assimilé à zéro FPS. Aucun moteur n'est sélectionné automatiquement."])
    (directory / "rapport.md").write_text("\n".join(lines) + "\n", encoding="utf-8")
    if not groups:
        return 1
    return 0


if __name__ == "__main__":
    sys.exit(report(pathlib.Path(sys.argv[1])))
