---
name: nx-deneme
description: Bir betiği kullanıcının bilgisayarındaki gerçek NX'te denetip ölçüm sonucunu kanıta çevirir. Kullanıcı NX'te denemek istediğinde ya da sonuç dosyası gönderdiğinde kullan.
---
# NX denemesi

## Deneme iste
1. `python3 araclar/denetle.py` yeşil mi bak. Değilse deneme isteme; insanın zamanı pahalı.
2. Kullanıcıya yalnız şunu ver: indirilecek dosyalar ve çalıştırılacak tek satır:
   `"%UGII_BASE_DIR%\NXBIN\run_journal.exe" src\plaka.py`
   Klasör farklıysa NX içinden: Araçlar > Günlük > Oynat.
3. Betik `plaka_sonuc.json` üretir. Kullanıcı bu dosyayı sohbete eklesin.

## Sonucu al
1. `python3 araclar/kanit_al.py <gelen dosya>` çalıştır. Dosyayı elle düzeltme.
2. Kabul edildiyse `DURUM.json` güncelle, `bilgi/nx_api.json` içindeki adları `nx_denendi` yap.
3. Reddedildiyse gerekçeyi oku. NX hata verdiyse önce `docs/DERSLER.md` içine "ne oldu" yaz, sonra düzelt.
