#!/usr/bin/env bash
# Prints C# that prepares a play-mode test: simulated input (idle), player revived, time scale.
TS="${1:-1}"
echo "Sunny.Input.GameInput.Simulated = true; Sunny.Input.GameInput.SimMove = Vector2.zero; Sunny.Input.GameInput.SimJumpHeld = false; var __p = GameObject.Find(\"Player\"); __p.GetComponent<Sunny.Combat.PlayerHealth>().Revive(); Time.timeScale = ${TS}f;"
