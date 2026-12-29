"""NX'ten gelen sonuç dosyasını denetler, geçerse kanit/ içine koyar.

Kullanım: python3 araclar/kanit_al.py plaka_sonuc.json
"""
import json, sys
from pathlib import Path

from kanit import KOK, sorunlar

s = json.loads(Path(sys.argv[1]).read_text(encoding="utf-8"))
b = sorunlar(s)
if b:
    print("REDDEDİLDİ\n- " + "\n- ".join(b))
    sys.exit(1)
hedef = KOK / "kanit" / (Path(s["betik"]).stem + "_sonuc.json")
hedef.write_text(json.dumps(s, ensure_ascii=False, indent=1), encoding="utf-8")
print("KABUL: NX'te kanıtlandı ->", hedef.relative_to(KOK))
