#!/bin/bash
# Decompile one mod DLL into <out>/<name> as a C# project, resolving references from <refs>
# (the 4.0.5 game's BepInEx interop assemblies, BepInEx core and the mod libraries; see docs/HANDOFF.md).
# usage: decompile-one.sh <mod.dll> <out dir> <refs dir>      needs ilspycmd on PATH (dotnet tool install -g ilspycmd)
f="$1"; n=$(basename "$f" .dll); o="$2/$n"
[ -d "$o" ] && exit 0
ilspycmd -p -r "$3" -o "$o" "$f" >/dev/null 2>&1 || echo "FAILED $f"
