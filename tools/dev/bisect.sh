#!/bin/bash
# Find one mod that makes the game fail: halve the suspect list (one mod DLL name per line) until one is left, running
# run-test.ps1 each time with the extra mods in $EXTRA (e.g. MengxiLib.MelonLoader.dll) always enabled.
# CAUTION: it assumes a single culprit. A crash that only happens with a combination, or at random, sends it to a
# wrong answer: confirm the result by running the culprit alone, several times (DOTNET_GCgen0size=0x80000 helps).
# usage: EXTRA="MengxiLib.MelonLoader.dll" GAME='C:\Games\PvZF42-C' bash bisect.sh <suspects.txt>
here=$(cd "$(dirname "$0")" && pwd)
work=$(mktemp -d)
cp "$1" "$work/suspects.txt"
while [ "$(wc -l < "$work/suspects.txt")" -gt 1 ]; do
  n=$(wc -l < "$work/suspects.txt"); h=$(( (n + 1) / 2 ))
  head -$h "$work/suspects.txt" > "$work/half.txt"
  (for e in $EXTRA; do echo "$e"; done; cat "$work/half.txt") > "$work/list.txt"
  r=$(powershell.exe -NoProfile -ExecutionPolicy Bypass -File "$here/run-test.ps1" -ListFile "$(cygpath -w "$work/list.txt")" -Game "${GAME:-C:\\Games\\PvZF42-C}" | head -1)
  echo "first $h of $n: $r"
  case "$r" in
    MENU*|PLAYED*) tail -n +$((h + 1)) "$work/suspects.txt" > "$work/next.txt" ;;
    *) cp "$work/half.txt" "$work/next.txt" ;;
  esac
  mv "$work/next.txt" "$work/suspects.txt"
done
echo "culprit: $(cat "$work/suspects.txt")"
