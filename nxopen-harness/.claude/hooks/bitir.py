"""Stop: test kırmızıyken ya da kanıtsız iddiayla "bitti" dedirtmez.

Neden var: "tamam" sözü ile gerçek durum arasındaki farkı insan buluyordu.
"""
import json, re, subprocess, sys
from pathlib import Path

KOK = Path(__file__).resolve().parents[2]
sys.path.insert(0, str(KOK / "araclar"))
from kanit import kanitli_mi

IDDIA = re.compile(r"NX['’]?(te|de)\b[^.\n]*\b(çalışıyor|çalıştı|doğrulandı|kanıtlandı|geçti|denendi)\b", re.I)
OLUMSUZ = re.compile(r"\b(değil|henüz|yok|olmadan|gerek\w*|sonra|denenmedi|kanıtlanmadı)\b", re.I)


def kanitsiz_iddia(mesaj, dosyalar):
    """NX'te çalıştığı söylenen ama kanıtı olmayan ilk cümleyi döndürür."""
    if all(kanitli_mi(d) for d in dosyalar):
        return None
    for cumle in re.split(r"(?<=[.!?])\s+|\n", mesaj):
        if IDDIA.search(cumle) and not OLUMSUZ.search(cumle) and not cumle.rstrip().endswith("?"):
            return cumle.strip()
    return None


if __name__ == "__main__":
    girdi = json.load(sys.stdin)
    sorun = []
    s = subprocess.run([sys.executable, str(KOK / "araclar/denetle.py")], capture_output=True, text=True, cwd=KOK)
    if s.returncode:
        sorun.append("Denetim kırmızı. Düzelt, sonra bitir:\n" + "\n".join((s.stdout + s.stderr).splitlines()[-25:]))
    durum = json.loads((KOK / "DURUM.json").read_text(encoding="utf-8"))
    cumle = kanitsiz_iddia(girdi.get("last_assistant_message") or "", [o["dosya"] for o in durum["ozellikler"]])
    if cumle:
        sorun.append(f"Kanıtsız iddia: \"{cumle}\". kanit/ içinde bu kodun sonucu yok. 'Testte geçti, NX'te henüz denenmedi' de.")
    if sorun and girdi.get("stop_hook_active"):      # bir kez geri çevrildi; sonsuz döngüye girme, insana haber ver
        print(json.dumps({"systemMessage": "DİKKAT, iş denetimden geçmeden bitti: " + " | ".join(sorun)}, ensure_ascii=False))
    elif sorun:
        print("\n".join(sorun), file=sys.stderr)
        sys.exit(2)
