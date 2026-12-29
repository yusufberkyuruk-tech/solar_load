"""Kanıt kuralları: sonuç, şimdiki kodun parmak izini taşımalı ve ölçülen hacim hesapla uyuşmalı."""
import hashlib, json, sys
from pathlib import Path

KOK = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(KOK / "src"))
import kurallar


def parmak_izi():
    h = hashlib.sha256()
    for ad in ("src/plaka.py", "src/kurallar.py", "parametreler.json"):
        h.update((KOK / ad).read_bytes().replace(b"\r\n", b"\n"))
    return h.hexdigest()


def sorunlar(s):
    if not s.get("tamam"):
        return ["NX hata verdi: " + " ".join(s.get("hatalar", ["ayrıntı yok"]))]
    b = []
    if s.get("parmak_izi") != parmak_izi():
        b.append("Sonuç eski bir koda ait. Kod ya da ölçü değişmiş; NX'te yeniden dene.")
    p = kurallar.oku()
    beklenen = kurallar.beklenen_hacim(p)
    if abs(s.get("olculen_hacim", 0) - beklenen) > p["hacim_payi"]["deger"] * beklenen:
        b.append(f"Hacim tutmuyor: NX {s.get('olculen_hacim')} mm3 ölçtü, beklenen {beklenen:.1f} mm3.")
    return b


def kanitli_mi(betik):
    yol = KOK / "kanit" / (Path(betik).stem + "_sonuc.json")
    return yol.exists() and not sorunlar(json.loads(yol.read_text(encoding="utf-8")))
