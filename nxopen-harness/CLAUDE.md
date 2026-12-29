# NXOpen projesi: çalışma kuralları

Bu dosya haritadır, ansiklopedi değildir. 60 satırı geçmesin; ayrıntı `docs/` ve `bilgi/` içinde.
Kullanıcı makine mühendisidir, yazılımcı değildir. Türkçe, kısa ve terimsiz yaz.

## Nerede ne var
- `DURUM.json`: özellik listesi, sıradaki iş. Önce bunu oku.
- `parametreler.json`: bütün ölçüler ve sınırlar, kaynağıyla. Tek yer burası.
- `bilgi/nx_api.json`: kullanmana izin verilen NX adları ve kanıt durumu.
- `docs/DERSLER.md`: yapılmış hatalar ve onlardan doğan kurallar.
- `kanit/`: NX'ten gelen gerçek ölçüm sonuçları. Elle yazılmaz.

## Çalışma sırası
1. `DURUM.json` içinden tek bir özellik seç. Aynı anda ikinciye başlama.
2. İşin "bitti" tanımını yaz: hangi test, hangi NX ölçümü.
3. Kodu yaz. Sayıları koda gömme, `parametreler.json` içine koy.
4. `python3 araclar/denetle.py` yeşil olana kadar düzelt.
5. `denetci` ajanına incelet. Bulgularını düzelt ya da neden katılmadığını yaz.
6. `DURUM.json` ve gerekiyorsa `docs/DERSLER.md` dosyasını güncelle.

## Kanıt basamakları (kelimeleri böyle kullan)
- **yazıldı**: kod var, çalıştırılmadı.
- **testte geçti**: sahte NX ile denendi. Gerçek NX hakkında bir şey kanıtlamaz.
- **NX'te kanıtlandı**: `kanit/` içinde bu kodun parmak izini taşıyan sonuç var.
Son basamağa çıkmadan "NX'te çalışıyor" deme.

## Yapma
- NX adı uydurma. Listede yoksa belgeden bul, kaynağıyla ekle.
- Kaynağı olmayan eşik yazma. Bilmiyorsan sor.
- Aynı hatayı üçüncü yamada da çözemediysen dur; kök nedeni ve iki farklı yolu yaz.
- İstenmeyen özellik ekleme. Fikrin varsa numaralı öneri olarak sun.

## Teslim biçimi
Ne değişti (en çok 3 satır), kanıt basamağı, indirilecek dosyalar, NX'te yapılacak tek adım.
