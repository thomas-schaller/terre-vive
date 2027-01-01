#!/usr/bin/env bash
# Run from any directory; Linux, .NET SDK, Godot .NET and Python 3 required.
set -euo pipefail
cd "$(dirname "$0")/.."
root=$PWD
counts=${COUNTS:-"100 1000 5000 10000"}
repeats=${REPEATS:-1}
warmup=${WARMUP_SECONDS:-10}
duration=${DURATION_SECONDS:-30}
vsync=${VSYNC:-0}
configuration=${CONFIGURATION:-Debug}
godot=${GODOT_BIN:-godot}
headless=${RUN_HEADLESS:-1}
limit=${RUN_TIMEOUT_SECONDS:-900}
[[ "$repeats" =~ ^[1-9][0-9]*$ ]] || { echo "Invalid REPEATS" >&2; exit 2; }
[[ "$warmup" =~ ^[0-9]+$ && "$duration" =~ ^[1-9][0-9]*$ ]] || exit 2
[[ "$vsync" == 0 || "$vsync" == 1 ]] || exit 2
[[ "$headless" == 0 || "$headless" == 1 ]] || exit 2
[[ "$limit" =~ ^[1-9][0-9]*$ ]] || exit 2
for count in $counts; do
    [[ "$count" =~ ^(100|1000|5000|10000)$ ]] || { echo "Unknown scenario: $count" >&2; exit 2; }
done
if [[ "$configuration" == Release ]]; then
    [[ -n "${GODOT_RELEASE_EXE:-}" && -x "$GODOT_RELEASE_EXE" ]] ||
        { echo "Release comparison requires GODOT_RELEASE_EXE, exported from this commit." >&2; exit 2; }
    godot_command=("$(realpath "$GODOT_RELEASE_EXE")" --resolution 960x640)
elif [[ "$configuration" == Debug ]]; then
    command -v "$godot" >/dev/null || { echo "Set GODOT_BIN to your Godot .NET executable." >&2; exit 2; }
    godot_command=("$godot" --path "$root/src/TerreVive.Godot" --resolution 960x640)
else
    echo "Use Debug or Release." >&2; exit 2
fi
command -v python3 >/dev/null
command -v timeout >/dev/null
out=${1:-"benchmark-results/$(date +%Y%m%d-%H%M%S)"}
mkdir -p "$(dirname "$out")"
mkdir "$out"
out=$(realpath "$out")
{
    echo "commit: $(git rev-parse HEAD)"
    echo "configuration: $configuration"
    echo "counts: $counts; repeats: $repeats; warmup: $warmup; duration: $duration; vsync: $vsync"
    uname -a
    dotnet --info
    if command -v lscpu >/dev/null; then lscpu; fi
    if command -v free >/dev/null; then free -m; fi
    if command -v glxinfo >/dev/null; then glxinfo -B || true; fi
    if [[ "$configuration" == Debug ]]; then "$godot" --version; fi
} > "$out/machine.txt"

# Count tracked adapter sources only, not generated bin/obj or shared application code.
{
    for project in Godot MonoGame; do
        echo "TerreVive.$project (lignes C# suivies par Git)"
        git ls-files -z -- "src/TerreVive.$project/*.cs" | xargs -0 -r wc -l
    done
} > "$out/code-lines.txt"

dotnet build TerreVive.slnx -c "$configuration" > "$out/build.log" 2>&1 || { cat "$out/build.log"; exit 1; }
failed=0
run_one() {
    local mode=$1 count=$2 repeat=$3
    shift 3
    local prefix="$out/$mode-${count}-r${repeat}"
    echo "=== $mode : $count PNJ / essai $repeat ==="
    if env TERRE_VIVE_NPCS="$count" TERRE_VIVE_BENCHMARK_OUTPUT="$prefix.json" \
        TERRE_VIVE_BENCHMARK_WARMUP="$warmup" TERRE_VIVE_BENCHMARK_DURATION="$duration" \
        TERRE_VIVE_BENCHMARK_VSYNC="$vsync" timeout --kill-after=15s "$limit" "$@" > "$prefix.log" 2>&1 &&
        [[ -s "$prefix.json" ]]; then
        echo "OK: $prefix.json"
    else
        echo "ECHEC: $prefix.log" >&2
        echo "$mode $count $repeat : échec ou résultat manquant" >> "$out/failures.txt"
        failed=1
    fi
}
mono=(dotnet run --no-build -c "$configuration" --project src/TerreVive.MonoGame)
head=(dotnet run --no-build -c "$configuration" --project src/TerreVive.Benchmark)
for count in $counts; do
    for ((rep=1; rep<=repeats; rep++)); do
        if [[ "$headless" == 1 ]]; then run_one headless "$count" "$rep" "${head[@]}"; fi
        if ((rep % 2 == 1)); then
            run_one godot "$count" "$rep" "${godot_command[@]}"
            run_one monogame "$count" "$rep" "${mono[@]}"
        else
            run_one monogame "$count" "$rep" "${mono[@]}"
            run_one godot "$count" "$rep" "${godot_command[@]}"
        fi
    done
done
python3 scripts/benchmark-report.py "$out"
echo "Rapport : $out/rapport.md"
exit "$failed"
