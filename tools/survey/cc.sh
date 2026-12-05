#!/bin/bash
# usage: cc.sh file method...  -> "CallerCount(n) signature" for each overload
f=$1; shift
for m in "$@"; do
  grep -n -B2 -P "^\tpublic unsafe [\w <>.,\[\]]* $m\(" "$f" | grep -oP "CallerCount\(\d+\)|public unsafe .*" | paste -sd' ' | sed 's/public unsafe /\n  /g' | sed 's/^/  /'
done
