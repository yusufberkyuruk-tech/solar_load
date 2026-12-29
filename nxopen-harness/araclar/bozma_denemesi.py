"""Testler işe yarıyor mu? Kodu bilerek bozar; her bozulmada denetim kırmızı olmalı.

Kullanım: python3 araclar/bozma_denemesi.py   (asıl dosyalara dokunmaz, kopyada çalışır)
"""
import shutil, subprocess, sys, tempfile
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

KOK = Path(__file__).resolve().parents[1]
BOZ = [
    ("src/kurallar.py", 'd["kenar_payi"] < d["kenar_orani"]', 'd["kenar_payi"] <= d["kenar_orani"]', "sınır eşitliği"),
    ("src/kurallar.py", "math.pi * p", "3 * p", "pi yanlış"),
    ("src/kurallar.py", "(u - k, k), ", "", "bir delik eksik"),
    ("src/kurallar.py", 'if not v.get("kaynak")', "if False", "kaynak sorulmuyor"),
    ("src/kurallar.py", "if not v[\"en_az\"] <= v[\"deger\"] <= v[\"en_cok\"]", "if False", "aralık bakılmıyor"),
    ("src/plaka.py", "BooleanType.Subtract", "BooleanType.Unite", "delik yerine dolgu"),
    ("src/plaka.py", 'b.Diameter.RightHandSide = str(p["delik_cap"]["deger"])', 'b.Diameter.RightHandSide = str(p["kalinlik"]["deger"])', "yanlış ölçü bağlanmış"),
    ("src/plaka.py", '"Plaka kurulamadı: " + " ".join(sonuc["hatalar"])', '"Plaka kurulamadı."', "hata nedeni gizli"),
    ("parametreler.json", '"deger": 9, ', '"deger": 11, ', "ölçü değişmiş"),
    ("araclar/nx_denetle.py", "d.attr not in taninan", "False", "uydurma ad geçiyor"),
    ("araclar/nx_denetle.py", "if kur > yik", "if False", "kapanmayan builder geçiyor"),
    ("araclar/kanit.py", 's.get("parmak_izi") != parmak_izi()', "False", "eski kanıt kabul"),
    ("araclar/kanit.py", "abs(s.get(\"olculen_hacim\", 0) - beklenen) >", "False and 0 >", "yanlış hacim kabul"),
    (".claude/hooks/koru.py", "sys.exit(2)", "sys.exit(0)", "koruma yalnız yazıyor, durdurmuyor"),
    (".claude/hooks/koru.py", r"(main|master)(\s|$)", r"(master)(\s|$)", "ana dal korunmuyor"),
    (".claude/hooks/bitir.py", "and not OLUMSUZ.search(cumle)", "", "dürüst cümle de engelleniyor"),
    (".claude/hooks/bitir.py", "if IDDIA.search(cumle)", "if False", "kanıtsız iddia geçiyor"),
]


def dene(b):
    dosya, eski, yeni, ad = b
    with tempfile.TemporaryDirectory() as k:
        kopya = Path(k) / "p"
        shutil.copytree(KOK, kopya, ignore=shutil.ignore_patterns("__pycache__"))
        y = kopya / dosya
        metin = y.read_text(encoding="utf-8")
        if metin.count(eski) != 1:
            return ad, "UYGULANAMADI"
        y.write_text(metin.replace(eski, yeni), encoding="utf-8")
        s = subprocess.run([sys.executable, "araclar/denetle.py"], cwd=kopya, capture_output=True)
        return ad, "yakalandı" if s.returncode else "KAÇTI"


if __name__ == "__main__":
    # Sağlam hâl kırmızıysa her bozulma "yakalandı" görünür ve sonuç hiçbir şey kanıtlamaz.
    if subprocess.run([sys.executable, str(KOK / "araclar/denetle.py")], cwd=KOK, capture_output=True).returncode:
        sys.exit("Önce denetim yeşil olmalı: python3 araclar/denetle.py")
    with ThreadPoolExecutor(4) as h:
        sonuc = list(h.map(dene, BOZ))
    for ad, s in sonuc:
        print(f"{s:13}{ad}")
    iyi = sum(s == "yakalandı" for _, s in sonuc)
    print(f"{iyi}/{len(sonuc)} bozulma yakalandı")
    sys.exit(iyi != len(sonuc))
