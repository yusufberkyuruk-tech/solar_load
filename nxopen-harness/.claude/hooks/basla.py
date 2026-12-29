"""SessionStart: her oturum nerede kaldığını bilerek başlar.

Neden var: uzun sohbetler kapanınca bilgi kayboluyordu; yeni oturum işi yeniden keşfediyordu.
"""
import json, sys
from pathlib import Path

KOK = Path(__file__).resolve().parents[2]
sys.path.insert(0, str(KOK / "araclar"))
from kanit import kanitli_mi

durum = json.loads((KOK / "DURUM.json").read_text(encoding="utf-8"))
print("Proje durumu (DURUM.json):")
for o in durum["ozellikler"]:
    nx = "NX'te kanıtlandı" if kanitli_mi(o["dosya"]) else "NX kanıtı yok"
    print(f"- {o['ad']}: {'testte geçti' if o['testte_gecti'] else 'yapılacak'}, {nx}")
print("Sıradaki iş:", durum["siradaki"])
for s in durum["acik_sorular"]:
    print("Açık soru:", s)
