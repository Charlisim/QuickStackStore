#!/usr/bin/env bash
# Linux build without Visual Studio. Needs the .NET SDK and a Valheim install with BepInEx.
# Usage: VALHEIM_INSTALL=/path/to/Valheim ./build.sh   -> out/<Assembly>/<Assembly>.dll
set -euo pipefail
cd "$(dirname "$0")"
for p in QuickStackStore/QuickStackStore; do
  echo "=== $p"
  dotnet build "$p.csproj" -c Release -v q --nologo 2>&1 | grep -E "error|warning CS|Error\(s\)|Warning\(s\)" | sort -u || true
done
