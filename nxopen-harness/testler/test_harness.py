"""Harness'ın kendi testi. Her kontrol iki kez sınanır: durdurması gerekeni durduruyor mu, geçmesi gerekeni geçiriyor mu?"""
import json, subprocess, sys, tempfile, unittest
from pathlib import Path
import ortak
import bitir, kanit, koru, kurallar, nx_denetle


class Koru(unittest.TestCase):
    def bash(self, k): return koru.karar({"tool_name": "Bash", "tool_input": {"command": k}})

    def test_durdurur(self):
        for k in ("rm -rf /", "rm -rf .", "rm -r -f *", "git push --force origin dal", "git push -f", "git push origin main", "git push origin HEAD:main",
                  "git push origin --delete v3", "git push origin :v3", "git reset --hard HEAD~2", "git clean -fd", "echo {} > kanit/x.json", "cp a.json kanit/a.json"):
            with self.subTest(k): self.assertIsNotNone(self.bash(k))

    def test_gecirir(self):
        for k in ("rm -rf build", "rm ./eski.txt", "git push -u origin claude/yeni-dal", "git push origin main-duzeltme", "git status", "cat kanit/plaka_sonuc.json",
                  "python3 araclar/kanit_al.py plaka_sonuc.json", "git log main"):
            with self.subTest(k): self.assertIsNone(self.bash(k))

    def test_kanit_elle_yazilmaz(self):
        y = lambda p: koru.karar({"tool_name": "Write", "tool_input": {"file_path": p}})
        self.assertIsNotNone(y("/proje/kanit/a.json")); self.assertIsNotNone(y("C:\\proje\\kanit\\a.json")); self.assertIsNone(y("/proje/araclar/kanit.py"))

    def test_gercek_cagri_2_ile_doner(self):
        def cagir(k):
            return subprocess.run([sys.executable, str(ortak.KOK / ".claude/hooks/koru.py")], input=json.dumps({"tool_name": "Bash", "tool_input": {"command": k}}), capture_output=True, text=True)
        r = cagir("rm -rf /"); self.assertEqual(r.returncode, 2); self.assertIn("DURDURULDU", r.stderr)
        self.assertEqual(cagir("ls").returncode, 0)


class NxDenetle(unittest.TestCase):
    def bak(self, govde):
        with tempfile.TemporaryDirectory() as k:
            y = Path(k) / "x.py"; y.write_text("import NXOpen\n" + govde, encoding="utf-8")
            return " ".join(nx_denetle.denetle(y))

    def test_uydurma_ad(self): self.assertIn("CreateMagicSurface", self.bak("p.Features.CreateMagicSurface()"))
    def test_gomulu_sayi(self): self.assertIn("12.5", self.bak("kalinlik = 12.5"))
    def test_kapanmayan_builder(self): self.assertIn("Destroy", self.bak("def f(p):\n    b = p.Features.CreateCylinderBuilder(None)\n    b.CommitFeature()"))
    def test_yutulan_hata(self): self.assertIn("sessizce", self.bak("try:\n    x()\nexcept Exception:\n    pass"))
    def test_yazim_hatasi(self): self.assertIn("yazım hatası", self.bak("def f(:"))
    def test_temiz_betik_gecer(self): self.assertEqual(nx_denetle.denetle(ortak.KOK / "src/plaka.py"), [])


class Kanit(unittest.TestCase):
    def iyi(self, **k):
        return {"betik": "src/plaka.py", "tamam": True, "hatalar": [], "parmak_izi": kanit.parmak_izi(), "olculen_hacim": kurallar.beklenen_hacim(kurallar.oku()), **k}

    def test_dogru_sonuc_kabul(self): self.assertEqual(kanit.sorunlar(self.iyi()), [])
    def test_eski_kod_red(self): self.assertIn("eski", " ".join(kanit.sorunlar(self.iyi(parmak_izi="baska"))))
    def test_yanlis_hacim_red(self): self.assertIn("Hacim", " ".join(kanit.sorunlar(self.iyi(olculen_hacim=96000))))
    def test_nx_hatasi_red(self): self.assertIn("lisans", " ".join(kanit.sorunlar({"tamam": False, "hatalar": ["lisans yok"]})))

    def test_iki_taraf_ayni_izi_hesaplar(self):
        import plaka
        self.assertEqual(plaka.parmak_izi(), kanit.parmak_izi())


class Bitir(unittest.TestCase):
    YOK = ["src/kaniti_olmayan.py"]

    def test_kanitsiz_iddia_yakalanir(self):
        for m in ("Plaka NX'te çalışıyor.", "Bitti. NX’te doğrulandı.", "Betik NX'te başarıyla çalıştı!"):
            with self.subTest(m): self.assertIsNotNone(bitir.kanitsiz_iddia(m, self.YOK))

    def test_durust_cumle_gecer(self):
        for m in ("Testte geçti, NX'te henüz denenmedi.", "NX'te denendi mi? Henüz değil.", "NX'te çalıştığı kanıtlanmadı.", "Dosyayı NX'te aç.", "NX'te çalıştı diyemem, kanıt yok."):
            with self.subTest(m): self.assertIsNone(bitir.kanitsiz_iddia(m, self.YOK))


class Belgeler(unittest.TestCase):
    def test_kural_dosyasi_kisa(self):
        self.assertLessEqual(len((ortak.KOK / "CLAUDE.md").read_text(encoding="utf-8").splitlines()), 60)

    def test_ayarlardaki_betikler_var(self):
        a = json.loads((ortak.KOK / ".claude/settings.json").read_text(encoding="utf-8"))
        yollar = [y for olay in a["hooks"].values() for g in olay for h in g["hooks"] for y in h["args"]]
        self.assertEqual(len(yollar), 4)
        for y in yollar: self.assertTrue(Path(y.replace("${CLAUDE_PROJECT_DIR}", str(ortak.KOK))).exists(), y)

    def test_belgedeki_yollar_var(self):
        import re
        for belge in ("CLAUDE.md", "docs/DERSLER.md"):
            for y in re.findall(r"`((?:docs|bilgi|araclar|\.claude|src|kanit)/[\w./-]*)`", (ortak.KOK / belge).read_text(encoding="utf-8")):
                self.assertTrue((ortak.KOK / y).exists(), f"{belge}: {y} yok")
