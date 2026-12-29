"""NX betiğini çalıştırmadan okur. Her bulgu, çözümünü de söyler: mesajı ajan okuyacak.

Kullanım: python3 araclar/nx_denetle.py src/plaka.py
"""
import ast, json, sys
from pathlib import Path

KOK = Path(__file__).resolve().parents[1]
SERBEST_SAYI = {0, 1, 0.99}


def denetle(yol):
    metin = Path(yol).read_text(encoding="utf-8")
    try:
        agac = ast.parse(metin)
    except SyntaxError as e:
        return [f"satır {e.lineno}: yazım hatası ({e.msg}). Önce bunu düzelt."]
    if "import NXOpen" not in metin:
        return []
    api = json.loads((KOK / "bilgi/nx_api.json").read_text(encoding="utf-8"))
    taninan, bulgu = set(api["belgede"]) | set(api["nx_denendi"]), []
    for d in ast.walk(agac):
        if isinstance(d, ast.Attribute) and d.attr[:1].isupper() and d.attr not in taninan:
            bulgu.append(f"satır {d.lineno}: `{d.attr}` bilinen NX adları arasında yok. Tahmin etme; NXOpen belgesinde bul, kaynağıyla bilgi/nx_api.json içine ekle.")
        if isinstance(d, ast.Constant) and type(d.value) in (int, float) and d.value not in SERBEST_SAYI:
            bulgu.append(f"satır {d.lineno}: {d.value} koda gömülmüş. parametreler.json içine birimi ve kaynağıyla taşı.")
        if isinstance(d, ast.ExceptHandler) and all(isinstance(x, ast.Pass) for x in d.body):
            bulgu.append(f"satır {d.lineno}: hata sessizce yutuluyor. Kullanıcıya görünen bir cümle yaz.")
        if isinstance(d, ast.FunctionDef):
            adlar = [x.attr for x in ast.walk(d) if isinstance(x, ast.Attribute)]
            kur, yik = sum(a.startswith("Create") and a.endswith("Builder") for a in adlar), adlar.count("Destroy")
            if kur > yik:
                bulgu.append(f"satır {d.lineno}: `{d.name}` içinde {kur} builder açılmış, {yik} kapatılmış. try/finally içinde Destroy() çağır.")
    return bulgu


if __name__ == "__main__":
    toplam = 0
    for y in sys.argv[1:]:
        for b in denetle(y):
            toplam += 1
            print(f"{y} {b}")
    sys.exit(1 if toplam else 0)
