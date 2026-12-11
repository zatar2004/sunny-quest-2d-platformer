#!/usr/bin/env bash
# Run a C# snippet in the live Editor: tools/eval.sh 'Code();' [timeoutSeconds]
P="D:/my projects/2d game jihad"
unity command script eval --code "$1" --timeout "${2:-120}" --project-path "$P" --caller plugin --skill unity-cli --format json 2>/dev/null | python -c "import sys,json
raw=sys.stdin.read()
try:
  d=json.loads(raw)
  print(json.dumps(d.get('data',d),ensure_ascii=False)[:3000]); e=d.get('errors')
  if e: print('ERRORS',json.dumps(e)[:2000])
except Exception: print(raw[:3000])"
