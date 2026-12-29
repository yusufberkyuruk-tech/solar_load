# Dersler

Her satır yaşanmış bir hatadır. Yeni hata olunca ekle; kod ile yakalanabiliyorsa kuralı koda taşı.
Altı ayda bir oku: model artık bu hatayı yapmıyorsa kontrolü kaldır.

| Ne oldu | Kural | Nerede uygulanıyor | Ne zaman kaldırılır |
|---|---|---|---|
| Ajan var olmayan NX adı yazdı, hata NX'te çıktı | Yalnız listedeki adlar | `araclar/nx_denetle.py` | NX belgesi ajana bağlanınca |
| Sayı iki dosyada farklı kaldı | Ölçü tek dosyada | `araclar/nx_denetle.py` | Kaldırma |
| "Tamam" dendi, NX'te denenmemişti | Kanıt basamağını söyle | `.claude/hooks/bitir.py` | Kaldırma |
| Eski koda ait sonuç yeni kodun kanıtı sanıldı | Sonuç parmak izi taşır | `araclar/kanit.py` | Kaldırma |
| Yeni oturum nerede kaldığını bilmedi | Durum dosyası her açılışta okunur | `.claude/hooks/basla.py` | Kaldırma |
| Testler zaten kırmızıyken bozma denemesi "hepsi yakalandı" dedi | Önce sağlam hâl yeşil mi bakılır | `araclar/bozma_denemesi.py` | Kaldırma |
| Test, NX'ten gelen sonuç dosyasını sildi | Testler yalnız geçici klasöre yazar | `testler/test_plaka.py` | Kaldırma |

## Denendi, vazgeçildi (yeniden önerme)
Buraya reddettiğin fikirleri nedeniyle yaz.
