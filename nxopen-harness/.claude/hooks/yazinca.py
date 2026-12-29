"""PostToolUse: bir NX betiği yazılır yazılmaz hatayı ve çözümünü ajana söyler.

Neden var: uydurma NX adı ancak NX'te, yani bir insan denediğinde ortaya çıkıyordu.
"""
import json, sys
from pathlib import Path

KOK = Path(__file__).resolve().parents[2]
sys.path.insert(0, str(KOK / "araclar"))
from nx_denetle import denetle

yol = Path(json.load(sys.stdin).get("tool_input", {}).get("file_path", ""))
if yol.suffix == ".py" and yol.exists() and (KOK / "src") in yol.resolve().parents:
    hatalar = denetle(yol)
    if hatalar:
        print(f"{yol.name} içinde {len(hatalar)} sorun var:\n- " + "\n- ".join(hatalar), file=sys.stderr)
        sys.exit(2)
