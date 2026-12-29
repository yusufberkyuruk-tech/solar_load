"""Tek komutla bütün denetim. Geçerse kısa, kalırsa ayrıntılı yazar.

Kullanım: python3 araclar/denetle.py
"""
import subprocess, sys
from pathlib import Path

KOK = Path(__file__).resolve().parents[1]
betikler = [str(y) for y in sorted((KOK / "src").glob("*.py"))]
adimlar = [("NX betiği okuması", [sys.executable, str(KOK / "araclar/nx_denetle.py"), *betikler]),
           ("testler", [sys.executable, "-m", "unittest", "discover", "-s", str(KOK / "testler"), "-p", "test_*.py"])]
kalan = 0
for ad, komut in adimlar:
    s = subprocess.run(komut, capture_output=True, text=True, cwd=KOK)
    print(("GEÇTİ  " if s.returncode == 0 else "KALDI  ") + ad)
    if s.returncode:
        kalan += 1
        print("\n".join((s.stdout + s.stderr).splitlines()[-30:]))
sys.exit(1 if kalan else 0)
