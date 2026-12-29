import sys
from pathlib import Path

KOK = Path(__file__).resolve().parents[1]
for y in ("testler/sahte", "src", "araclar", ".claude/hooks"):
    sys.path.insert(0, str(KOK / y))
sys.dont_write_bytecode = True
