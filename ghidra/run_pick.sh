#!/bin/bash
# run_pick.sh <picksFile> <outFile> [budgetSec] [timeoutSec]
export JAVA_HOME=/downloads/tools/jdk25
export PATH=$JAVA_HOME/bin:$PATH
export MAXMEM=1100M
G=/downloads/tools/ghidra_12.2_PUBLIC/support/analyzeHeadless
LIST="$1"; OUT="$2"; BUDGET="${3:-70}"; TMO="${4:-108}"
# resume from leftovers if present
if [ -s "$LIST.todo" ]; then cp "$LIST.todo" "$LIST"; rm -f "$LIST.todo"; fi
PROJ=/tmp/ghproj_$$
mkdir -p "$PROJ"
timeout "$TMO" $G "$PROJ" proj \
  -import /downloads/sm21/extract/libil2cpp.so \
  -noanalysis -max-cpu 1 \
  -scriptPath /downloads/ghidra_scripts \
  -postScript DecompilePicks.java "$LIST" "$OUT" "$BUDGET" \
  -deleteProject 2>&1 | grep -E 'done=|ERROR' | tail -2
rm -rf "$PROJ"
if [ -s "$LIST.todo" ]; then echo "left: $(wc -l < "$LIST.todo")"; fi
