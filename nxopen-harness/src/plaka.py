"""Dört delikli plaka. NX içinde kurar, hacmini NX'e ölçtürür, sonucu plaka_sonuc.json dosyasına yazar.

NX'te kanıtlanma durumu için kanit/ klasörüne bak.
"""
import hashlib, json, os, sys, traceback

import NXOpen
import NXOpen.Features
import NXOpen.GeometricUtilities

KLASOR = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, KLASOR)
import kurallar


def blok(parca, p):
    b = parca.Features.CreateBlockFeatureBuilder(NXOpen.Features.Feature.Null)
    try:
        b.SetOriginAndLengths(NXOpen.Point3d(0.0, 0.0, 0.0), str(p["uzunluk"]["deger"]), str(p["genislik"]["deger"]), str(p["kalinlik"]["deger"]))
        return b.CommitFeature().GetBodies()[0]
    finally:
        b.Destroy()


def delik(parca, govde, x, y, p):
    b = parca.Features.CreateCylinderBuilder(NXOpen.Features.Feature.Null)
    try:
        b.Origin = NXOpen.Point3d(float(x), float(y), 0.0)
        b.Direction = NXOpen.Vector3d(0.0, 0.0, 1.0)
        b.Diameter.RightHandSide = str(p["delik_cap"]["deger"])
        b.Height.RightHandSide = str(p["kalinlik"]["deger"])
        b.BooleanOption.Type = NXOpen.GeometricUtilities.BooleanOperation.BooleanType.Subtract
        b.BooleanOption.SetTargetBodies([govde])
        b.CommitFeature()
    finally:
        b.Destroy()


def hacim(parca, govde):
    birimler = [parca.UnitCollection.GetBase(ad) for ad in ("Area", "Volume", "Mass", "Length")]
    return float(parca.MeasureManager.NewMassProperties(birimler, 0.99, [govde]).Volume)


def parmak_izi():
    """Hangi kodun ve hangi ölçülerin denendiğini kanıta bağlar."""
    h = hashlib.sha256()
    for yol in (os.path.join(KLASOR, "plaka.py"), os.path.join(KLASOR, "kurallar.py"), os.path.join(os.path.dirname(KLASOR), "parametreler.json")):
        with open(yol, "rb") as f:
            h.update(f.read().replace(b"\r\n", b"\n"))
    return h.hexdigest()


def main(cikti=KLASOR):
    oturum = NXOpen.Session.GetSession()
    pencere = oturum.ListingWindow
    pencere.Open()
    p = kurallar.oku()
    sonuc = {"betik": "src/plaka.py", "parmak_izi": parmak_izi(), "tamam": False, "hatalar": kurallar.denetle(p)}
    if not sonuc["hatalar"]:
        try:
            parca = oturum.Parts.Work
            if parca is None:
                parca = oturum.Parts.NewDisplay(os.path.join(KLASOR, "plaka_deneme.prt"), NXOpen.Part.Units.Millimeters)
            govde = blok(parca, p)
            for x, y in kurallar.delik_merkezleri(p):
                delik(parca, govde, x, y, p)
            sonuc.update(olculen_hacim=hacim(parca, govde), beklenen_hacim=kurallar.beklenen_hacim(p), tamam=True)
        except Exception as e:
            sonuc["hatalar"].append("%s: %s" % (type(e).__name__, e))
            sonuc["iz"] = traceback.format_exc()
    with open(os.path.join(cikti, "plaka_sonuc.json"), "w", encoding="utf-8") as f:
        json.dump(sonuc, f, ensure_ascii=False, indent=1)
    pencere.WriteLine("Plaka kuruldu." if sonuc["tamam"] else "Plaka kurulamadı: " + " ".join(sonuc["hatalar"]))
    pencere.WriteLine("Sonuç dosyası: " + os.path.join(cikti, "plaka_sonuc.json"))
    return sonuc


if __name__ == "__main__":
    main()
