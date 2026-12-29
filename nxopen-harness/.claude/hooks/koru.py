"""PreToolUse: geri alınamayan işleri, yapılmadan önce durdurur.

Neden var: kural metni unutulabilir; bu betik unutmaz. Güvenlik duvarı değildir, kaza önler.
"""
import json, re, sys

YASAK = [
    (r"\brm\s+(-\w+\s+|--\w+\s+)*(/|~|\.|\.\.|\*|\$HOME)/?(\s|;|&|$)", "Bu silme komutu bütün klasörü hedefliyor. Silinecek dosyayı adıyla yaz."),
    (r"\bgit\s+push\b.*(\s--force(?!-with-lease)\b|\s-f\b)", "Zorla gönderme geçmişi siler. Normal push kullan, çakışma varsa kullanıcıya sor."),
    (r"\bgit\s+push\b.*(\s|:)(main|master)(\s|$)", "Ana dala doğrudan gönderme yok. Kendi dalına gönder."),
    (r"\bgit\s+push\b.*(\s--delete\b|\s-d\b|\s:\S+)", "Uzak dal silinecek. Önce dalda başka yerde olmayan commit var mı listele, sonra kullanıcı silsin."),
    (r"\bgit\s+reset\s+--hard\b|\bgit\s+clean\s+-\w*f", "Kaydedilmemiş iş kaybolur. Önce commit et."),
    (r"(>|\btee\b|\bcp\b|\bmv\b|\bsed\s+-i)[^|;&]*\bkanit/", "Kanıt elle yazılmaz. NX sonucunu `python3 araclar/kanit_al.py <dosya>` ile al."),
]


def karar(girdi):
    """İzin varsa None, yoksa gerekçe döndürür."""
    arac, g = girdi.get("tool_name", ""), girdi.get("tool_input", {})
    if arac == "Bash":
        for kalip, neden in YASAK:
            if re.search(kalip, g.get("command", "")):
                return neden
    if arac in ("Write", "Edit") and re.search(r"(^|/)kanit/", g.get("file_path", "").replace("\\", "/")):
        return "Kanıt elle yazılmaz. NX sonucunu `python3 araclar/kanit_al.py <dosya>` ile al."
    return None


if __name__ == "__main__":
    neden = karar(json.load(sys.stdin))
    if neden:
        print("DURDURULDU: " + neden, file=sys.stderr)
        sys.exit(2)
