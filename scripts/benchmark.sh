#!/usr/bin/env bash
# Run from any directory; Linux, .NET SDK, MonoGame and Python 3 required.
set -euo pipefail
cd "$(dirname "$0")/.."
counts=${COUNTS:-"100 1000 5000 10000"}
repeats=${REPEATS:-1}
warmup=${WARMUP_SECONDS:-10}
duration=${DURATION_SECONDS:-30}
vsync=${VSYNC:-0}
configuration=${CONFIGURATION:-Debug}
headless=${RUN_HEADLESS:-1}
graphics=${RUN_GRAPHICS:-1}
limit=${RUN_TIMEOUT_SECONDS:-900}
[[ "$repeats" =~ ^[1-9][0-9]*$ ]] || { echo "Invalid REPEATS" >&2; exit 2; }
[[ "$warmup" =~ ^[0-9]+$ && "$duration" =~ ^[1-9][0-9]*$ ]] || exit 2
[[ "$vsync" == 0 || "$vsync" == 1 ]] || exit 2
[[ "$headless" == 0 || "$headless" == 1 ]] || exit 2
[[ "$graphics" == 0 || "$graphics" == 1 ]] || exit 2
[[ "$graphics" == 1 || "$headless" == 1 ]] || { echo "Enable at least one mode." >&2; exit 2; }
[[ "$limit" =~ ^[1-9][0-9]*$ ]] || exit 2
for count in $counts; do
    [[ "$count" =~ ^(100|1000|5000|10000)$ ]] || { echo "Unknown scenario: $count" >&2; exit 2; }
done
[[ "$configuration" == Debug || "$configuration" == Release ]] || { echo "Use Debug or Release." >&2; exit 2; }
command -v python3 >/dev/null
command -v timeout >/dev/null
out=${1:-"benchmark-results/$(date +%Y%m%d-%H%M%S)"}
mkdir -p "$(dirname "$out")"
mkdir "$out"
out=$(realpath "$out")
{
    echo "commit: $(git rev-parse HEAD)"
    echo "configuration: $configuration"
    echo "counts: $counts; repeats: $repeats; warmup: $warmup; duration: $duration; vsync: $vsync; graphics: $graphics; headless: $headless"
    uname -a
    dotnet --info
    if command -v lscpu >/dev/null; then lscpu; fi
    if command -v free >/dev/null; then free -m; fi
    if command -v glxinfo >/dev/null; then glxinfo -B || true; fi
} > "$out/machine.txt"

# Count tracked adapter sources only, not generated bin/obj or shared application code.
{
    for project in MonoGame; do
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
        if [[ "$graphics" == 1 ]]; then run_one monogame "$count" "$rep" "${mono[@]}"; fi
    done
done
python3 scripts/benchmark-report.py "$out"
echo "Rapport : $out/rapport.md"
exit "$failed"
