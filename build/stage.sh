#!/usr/bin/env bash
# Builds the pages and the DLLs and puts everything a user needs into one folder: what the branch "stable" holds.
#   build/stage.sh <output folder>
# Needs Node 22 and the .NET SDK 10; works on Windows (Git Bash), Linux and macOS.
set -euo pipefail

out="${1:?Usage: build/stage.sh <output folder>}"
mkdir -p "$out"
out="$(cd "$out" && pwd)"
if [ -n "$(ls -A "$out")" ]; then
  echo "The folder $out is not empty." >&2
  exit 1
fi

cd "$(dirname "$0")/.."

(cd ui && npm ci && npm run check && npm run build)

for year in 2025 2026 2027; do
  # Every button and every model test against the Revit API of this year
  dotnet build check -c Release -p:RevitVersion=$year
  dotnet build excel-export -c Release -p:RevitVersion=$year -p:DebugType=none
done

# The sources as they are committed, plus what was just built
git archive HEAD -- Families.tab Examples.tab examples.tests excel-export LICENSE README.md | tar -x -C "$out"
for dist in *.tab/*.panel/*.pushbutton/dist; do
  cp -R "$dist" "$out/$dist"
done
for year in 2025 2026 2027; do
  cp -R "excel-export/$year" "$out/excel-export/$year"
done
