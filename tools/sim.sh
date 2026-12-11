#!/usr/bin/env bash
# Drive the game with simulated input:  tools/sim.sh move=1,0 hold=jump press=dash
#   move=x,y   hold=jump|none   press=jump|dash|pause|submit|back   off (back to real devices)
code="Sunny.Input.GameInput.Simulated = true;"
for a in "$@"; do
  case "$a" in
    off) code="Sunny.Input.GameInput.Simulated = false;";;
    move=*) v="${a#move=}"; code="$code Sunny.Input.GameInput.SimMove = new Vector2(${v%,*}f, ${v#*,}f);";;
    hold=jump) code="$code Sunny.Input.GameInput.SimJumpHeld = true;";;
    hold=none) code="$code Sunny.Input.GameInput.SimJumpHeld = false;";;
    press=*) code="$code Sunny.Input.GameInput.SimPress(\"${a#press=}\");";;
  esac
done
tools/eval.sh "$code return \"sim $*\";" 30
