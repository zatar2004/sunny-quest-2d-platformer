#!/usr/bin/env bash
# Print recent Editor console entries (no stack traces). tools/console.sh [clear]
P="D:/my projects/2d game jihad"
if [ "$1" = "clear" ]; then unity command console clear --project-path "$P" >/dev/null 2>&1; exit 0; fi
unity command console get --project-path "$P" --format json 2>/dev/null | python -c "import sys,json
d=json.load(sys.stdin); e=d.get('entries') or (d.get('data') or {}).get('entries') or []
for i in e[-40:]: print(i.get('logType','')[:7].ljust(7), i.get('message','')[:400].replace('\n',' | '))
print('entries:',len(e))"
