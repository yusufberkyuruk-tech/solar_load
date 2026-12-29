# NXOpen için örnek harness

Yapay zekâ ajanı NX betiği yazarken hataları insandan önce yakalayan küçük bir düzen.
Örnek parça dört delikli bir plakadır; asıl konu parça değil, çevresindeki düzendir.

## Parçalar

| Görev | Dosya | Ne yapar |
|---|---|---|
| Rehber | `CLAUDE.md` | 60 satırı geçmeyen kurallar ve harita |
| Hafıza | `DURUM.json`, `docs/DERSLER.md` | Sıradaki iş, yaşanmış hatalar |
| Oturum açılışı | `.claude/hooks/basla.py` | Durumu her yeni oturuma okur |
| İşten önce | `.claude/hooks/koru.py` | Geri alınamayan komutu durdurur |
| Yazınca | `.claude/hooks/yazinca.py` | Uydurma NX adını, gömülü sayıyı, kapanmayan builder'ı söyler |
| Bitirirken | `.claude/hooks/bitir.py` | Test kırmızıysa ya da "NX'te çalışıyor" iddiası kanıtsızsa geri çevirir |
| Ayrı göz | `.claude/agents/denetci.md` | Yalnız okuyabilen denetçi ajan |
| Gerçek dünya | `src/plaka.py`, `araclar/kanit_al.py` | NX'in ölçtüğü hacmi, kodun parmak iziyle birlikte kanıta çevirir |
| Kendi sınavı | `testler/`, `araclar/bozma_denemesi.py` | Harness'ı bilerek 17 yerden bozar |

## Dene

```
python3 araclar/denetle.py
python3 araclar/bozma_denemesi.py
```

## Kendi projene taşı

1. Bu klasörün **içindekileri** kendi deponun köküne koy. Kancalar yalnız oturum bu klasörde açılınca çalışır.
2. Claude Code'u aç, çalışma alanına güven sorusunu onayla.
3. İlk mesaj: "CLAUDE.md dosyasını ve projemi oku. `src/plaka.py` yerine benim betiğimi koymak için plan çıkar, onayımı bekle."
4. `araclar/kanit.py` içindeki hacim ölçütünü kendi parçana uyanla değiştir: alan, en küçük yarıçap, G2 sapması.

Windows'ta `python3` komutu yoksa `.claude/settings.json` içinde `python` yaz.

## Kanıt durumu

- Sahte NX ile testler ve 17 bozma denemesi: geçti.
- Kancalar gerçek bir Claude Code oturumunda (2.1.358, Linux): dördü de çalıştı.
- **Gerçek NX: henüz denenmedi.** `kanit/` klasörü bu yüzden boş. NX adları belgeye dayanır.
- `koru.py` kazayı önler, güvenlik duvarı değildir; kararlı biri dolanabilir.
