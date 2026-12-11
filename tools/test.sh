#!/usr/bin/env bash
# Recompile scripts in the live Editor, then run the EditMode tests.
# Usage: tools/test.sh [test-name-filter]
cd "$(dirname "$0")/.."
P="D:/my projects/2d game jihad"
mkdir -p .superpowers
unity status --until-ready --project-path "$P" --timeout 300 > /dev/null 2>&1
for attempt in 1 2 3; do
  unity recompile --project-path "$P" --format json > .superpowers/recompile.json 2>/dev/null
  rc=$?
  [ $rc -ne 6 ] && break
  sleep 3; unity status --until-ready --project-path "$P" --timeout 300 > /dev/null 2>&1
done
if [ $rc -ne 0 ]; then
  python tools/report.py compile .superpowers/recompile.json
  echo "recompile failed ($rc)"; exit $rc
fi
unity status --until-ready --project-path "$P" --timeout 300 > /dev/null 2>&1
if [ -n "$1" ]; then F=(--filter "$1"); else F=(--filter Game.Tests.EditMode --filter-type Assembly); fi
unity command test run "${F[@]}" --project-path "$P" --caller plugin --skill unity-cli --format json --timeout 600 > .superpowers/tests.json 2>/dev/null
python tools/report.py tests .superpowers/tests.json
