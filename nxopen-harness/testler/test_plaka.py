import copy, json, tempfile, unittest
from pathlib import Path
from unittest import mock
import ortak
import NXOpen, kurallar, plaka


# Sabit örnek: kullanıcı parametreler.json içindeki ölçüyü değiştirince test kırılmasın.
ORNEK = kurallar.oku()
for ad, v in dict(uzunluk=120, genislik=80, kalinlik=10, delik_cap=9, kenar_payi=18, kenar_orani=2).items():
    ORNEK[ad].update(deger=v)


class Plaka(unittest.TestCase):
    def setUp(self):
        self.parca = NXOpen.SahteParca()
        NXOpen.OTURUM.Parts.Work = self.parca
        NXOpen.OTURUM.satirlar.clear()
        k = tempfile.TemporaryDirectory(); self.addCleanup(k.cleanup)   # kullanıcının src/ içindeki sonucuna dokunma
        self.klasor = Path(k.name)
        y = mock.patch.object(kurallar, "oku", lambda *_: copy.deepcopy(ORNEK)); y.start(); self.addCleanup(y.stop)

    def test_hacim_elle_hesapla_ayni(self):
        s = plaka.main(self.klasor)
        self.assertTrue(s["tamam"], s["hatalar"])
        # 120 x 80 x 10 plaka, dört adet 9 mm delik: 96000 - 2544.69
        self.assertAlmostEqual(s["olculen_hacim"], 93455.31, places=2)
        self.assertAlmostEqual(s["beklenen_hacim"], 93455.31, places=2)

    def test_delikler_dogru_yerde(self):
        self.assertEqual(sorted(kurallar.delik_merkezleri(ORNEK)), [(18, 18), (18, 62), (102, 18), (102, 62)])

    def test_butun_builderlar_kapanir(self):
        plaka.main(self.klasor)
        self.assertEqual(self.parca.acik, 0)

    def test_nx_hatasi_kullaniciya_yazilir(self):
        self.parca.kir = "lisans yok"
        s = plaka.main(self.klasor)
        self.assertFalse(s["tamam"])
        self.assertIn("lisans yok", NXOpen.OTURUM.satirlar[0])
        self.assertIn("lisans yok", json.loads((self.klasor / "plaka_sonuc.json").read_text(encoding="utf-8"))["hatalar"][0])


class Kurallar(unittest.TestCase):
    def boz(self, **k):
        p = copy.deepcopy(ORNEK)
        for ad, v in k.items(): p[ad]["deger"] = v
        return " ".join(kurallar.denetle(p))

    def test_ornek_temiz(self): self.assertEqual(self.boz(), "")
    def test_gercek_parametreler_temiz(self): self.assertEqual(kurallar.denetle(kurallar.oku()), [])
    def test_tam_sinirda_gecer(self): self.assertEqual(self.boz(kenar_payi=18, delik_cap=9), "")
    def test_kenara_yakin(self): self.assertIn("kenara çok yakın", self.boz(kenar_payi=17.9))
    def test_aralik_disi(self): self.assertIn("kalinlik", self.boz(kalinlik=0))
    def test_delikler_birbirine_yakin(self): self.assertIn("genislik yönünde", self.boz(genislik=50))

    def test_kaynaksiz_sinir(self):
        p = copy.deepcopy(ORNEK); p["kalinlik"]["kaynak"] = ""
        self.assertIn("kaynak yazılmamış", " ".join(kurallar.denetle(p)))
