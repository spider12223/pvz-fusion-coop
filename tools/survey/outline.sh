#!/bin/bash
# usage: outline.sh file  -> prints class decl lines and top-level (1-tab) members, skipping native ptr fields
export LC_ALL=C.UTF-8
for f in "$@"; do
  echo "=== $f"
  grep -nP "^(public|internal)? ?(abstract |sealed |static )*(class|struct|enum|interface) |^\t(public|protected|internal|private)? ?[a-z ]*(class|struct|enum|interface) |^\t(public|protected|internal) " "$f" | grep -v "NativeFieldInfoPtr\|NativeMethodInfoPtr\|NativeClassPtr" | grep -vP "\(System.IntPtr pointer\)"
done
