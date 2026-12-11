"""Summarise Unity CLI output for tools/test.sh (compile errors or streamed test results)."""
import json
import sys


def compile_report(path):
    raw = open(path, encoding="utf-8").read()
    try:
        d = json.loads(raw)
    except ValueError:
        print(raw[:3000])
        return 1
    data = d.get("data") or {}
    errs = data.get("errors") or data.get("compileErrors") or d.get("errors") or []
    for e in errs:
        print("COMPILE:", e if isinstance(e, str) else json.dumps(e)[:500])
    return 1


def tests_report(path):
    passed = failed = 0
    for line in open(path, encoding="utf-8"):
        line = line.strip()
        if not line:
            continue
        try:
            o = json.loads(line)
        except ValueError:
            print(line[:400])
            continue
        if "fullName" in o:
            if o.get("status") == "Passed":
                passed += 1
            else:
                failed += 1
                print("FAIL", o["fullName"], "::", (o.get("message") or "").strip()[:600])
        elif o.get("success") is False:
            failed += 1
            print("ERROR", json.dumps(o)[:800])
    print(f"TESTS passed={passed} failed={failed}")
    return 1 if failed or passed == 0 else 0


if __name__ == "__main__":
    kind, path = sys.argv[1], sys.argv[2]
    sys.exit(compile_report(path) if kind == "compile" else tests_report(path))
