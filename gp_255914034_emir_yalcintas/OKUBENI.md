# Telefon Rehberi Basit Otomasyonu
Görsel Programlama Final Ödevi – Emir Yalçıntaş (255914034)

## Klasör yapısı
```
gp_255914034_emir_yalcintas/
├── TelefonRehberi.sln                  ← Visual Studio ile bunu aç
├── Rapor_255914034_Emir_Yalcintas.docx ← Rapor (ekran görüntülerini ekle → PDF olarak kaydet)
└── TelefonRehberi/
    ├── Form1.cs / Form1.Designer.cs    ← Form ve tüm CRUD kodları
    ├── Program.cs, App.config, Properties/
    └── bin/Debug/Rehber.accdb          ← Access veritabanı (Kisiler tablosu, 6 örnek kayıt)
```

## Çalıştırma
1. `TelefonRehberi.sln` dosyasını Visual Studio ile aç, **F5** ile çalıştır.
2. Bağlantı: `Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Application.StartupPath + "\\Rehber.accdb;"`

**"Microsoft.ACE.OLEDB.12.0 sağlayıcısı yerel makinede kayıtlı değil" hatası alırsan:**
- Proje → Özellikler → Derleme → **"32 bit tercih et"** kutusunun işaretini kaldır (Office 64 bit ise) ya da Platform hedefini **x86** yap (Office 32 bit ise).
- Bilgisayarda Office/Access yoksa "Microsoft Access Database Engine 2016 Redistributable" kurulmalı.

## Teslimden önce yapılacaklar
1. Uygulamayı çalıştırıp her işlemin ekran görüntüsünü al (Windows: `Win + Shift + S`).
2. Rapordaki sarı **[ EKRAN GÖRÜNTÜSÜ BURAYA ]** kutularını sil, yerine görüntüleri yapıştır.
3. Kapaktaki üniversite / fakülte adını doldur.
4. Word'de **Dosya → Farklı Kaydet → PDF** ile `Rapor_255914034_Emir_Yalcintas.pdf` oluştur, bu klasöre koy.
5. Klasörü `gp_255914034_emir_yalcintas.zip` olarak sıkıştır, Drive'a yükle; PDF çıktısını şeffaf dosyayla elden teslim et.
