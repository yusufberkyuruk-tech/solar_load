"""Tasarım kuralları ve beklenen hacim. NX gerektirmez, bu yüzden her yerde test edilir."""
import json, math, os


def oku(klasor=None):
    yol = os.path.join(klasor or os.path.dirname(os.path.dirname(os.path.abspath(__file__))), "parametreler.json")
    with open(yol, encoding="utf-8") as f:
        return {ad: v for ad, v in json.load(f).items() if not ad.startswith("_")}


def denetle(p):
    """Hata cümlelerini döndürür. Liste boş değilse NX'te hiçbir şey kurulmaz."""
    hata = []
    for ad, v in p.items():
        if not v.get("kaynak"):
            hata.append("%s için kaynak yazılmamış." % ad)
        if not v["en_az"] <= v["deger"] <= v["en_cok"]:
            hata.append("%s = %s %s; %s ile %s arasında olmalı." % (ad, v["deger"], v["birim"], v["en_az"], v["en_cok"]))
    d = {ad: v["deger"] for ad, v in p.items()}
    if d["kenar_payi"] < d["kenar_orani"] * d["delik_cap"]:
        hata.append("Delik kenara çok yakın: %s mm. En az %s mm olmalı." % (d["kenar_payi"], d["kenar_orani"] * d["delik_cap"]))
    for ad in ("uzunluk", "genislik"):
        if d[ad] - 2 * d["kenar_payi"] < 2 * d["delik_cap"]:
            hata.append("%s yönünde delikler birbirine çok yakın." % ad)
    return hata


def delik_merkezleri(p):
    k, u, g = p["kenar_payi"]["deger"], p["uzunluk"]["deger"], p["genislik"]["deger"]
    return [(k, k), (u - k, k), (k, g - k), (u - k, g - k)]


def beklenen_hacim(p):
    alan = p["uzunluk"]["deger"] * p["genislik"]["deger"]
    delik = len(delik_merkezleri(p)) * math.pi * p["delik_cap"]["deger"] ** 2 / 4
    return (alan - delik) * p["kalinlik"]["deger"]
