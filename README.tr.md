<div align="center">

<img src="docs/icon/icon.svg" alt="" width="96">

# Monitör Kontrol

Monitörünün parlaklığını, kontrastını, sesini, girişini ve renklerini monitörün tuşlarına uzanmadan Windows'tan değiştir.

[![Microsoft Store'dan indir](https://img.shields.io/badge/Microsoft_Store%27dan_indir-FFB800?style=for-the-badge)](https://apps.microsoft.com/detail/9P0BBQ8W2LBB)

[![Sürüm](https://img.shields.io/github/v/release/umut-gldn/monitor-kontrol?label=s%C3%BCr%C3%BCm&color=3A3F48&style=flat-square&labelColor=23262C)](https://github.com/umut-gldn/monitor-kontrol/releases/latest)
[![Testler](https://img.shields.io/github/actions/workflow/status/umut-gldn/monitor-kontrol/build.yml?branch=main&label=testler&style=flat-square&labelColor=23262C)](https://github.com/umut-gldn/monitor-kontrol/actions/workflows/build.yml)
[![MIT lisansı](https://img.shields.io/badge/lisans-MIT-3A3F48?style=flat-square&labelColor=23262C)](LICENSE)

[Web sitesi](https://umut-gldn.github.io/monitor-kontrol/) · [English](README.md)

<img src="docs/screenshot.tr.png" alt="Monitör Kontrol" width="340">

</div>

- Microsoft Store'da, ya da kurulum istemeyen tek küçük `.exe` olarak
- **Ctrl+Alt+PgUp / PgDn** ile her programın içindeyken parlaklık değişir (başka tuşlar da seçebilirsin)
- Gece, Akşam ve Gündüz parlaklığı tek tıkla, değerlerini sen seçersin
- Her değişiklik geri alınabilir, kaydırıcılar yanlışlıkla oynamaz
- Yalnızca parlaklığı gösteren, diğer pencerelerin üstünde kalan küçük pencere
- Açık ve koyu tema
- Farklı ölçekli birden fazla monitör
- Türkçe ve İngilizce
- Veri toplamaz, internete bağlanmaz

## İndir

- **[Microsoft Store](https://apps.microsoft.com/detail/9P0BBQ8W2LBB)**: oradaki adı Monitor Control Lite. Windows kurar ve güncel tutar.
- **[MonitorKontrol.exe](https://github.com/umut-gldn/monitor-kontrol/releases/latest/download/MonitorKontrol.exe)**: kurulum istemiyorsan indirip aç. Henüz imzalı değil, bu yüzden Windows ilk açılışta bilinmeyen yayıncı uyarısı verebilir.

Eski sürümler [sürümler sayfasında](https://github.com/umut-gldn/monitor-kontrol/releases). Bu bir beta: şimdiye kadar Gigabyte G25F2, ASUS VG247Q1A ve Lenovo R25i-30 ile kullanıldı, seninkinde nasıl çalıştığını [bize yaz](https://github.com/umut-gldn/monitor-kontrol/issues).

## Güvenli mi?

Sözümüze güvenmen gerekmiyor, hepsini kendin kontrol edebilirsin:

| Neye bakmalı | Nerede |
|---|---|
| Kodu açık mı | Bu depoda, MIT lisansıyla |
| İndirdiğin `.exe` bu koddan mı çıktı | Her sürümü GitHub derler ve [doğrulayabileceğin bir kanıt imzalar](SECURITY.md#indirdiğin-dosyayı-kontrol-et) |
| İnternete bağlanıyor, yönetici izni istiyor ya da başkasının kodunu içeriyor mu | Hayır. [Testler](tests/MonitorKontrol.Tests/PrivacyTests.cs) her derlemede kontrol eder |
| Kod güvenlik açıklarına karşı taranıyor mu | Her değişiklikte ve her hafta, CodeQL ile |
| Ne saklıyor | Yalnızca ayarlarını ve bir kayıt dosyasını, [kendi bilgisayarında](PRIVACY.md) |

Microsoft Store sürümü diğer Store uygulamaları gibi güncellenir ve kaldırılır. `.exe` kullanıyorsan:

**Güncellemek için:** saatin yanındaki simgeden **Çıkış**'a bas, sonra yeni indirdiğin dosyayı aç. Ayarların kalır.

**Kaldırmak için:** programda **Windows açılınca başlat**'ı kapat, saatin yanındaki simgeden **Çıkış**'a bas ve `.exe`'yi sil. Ayarlarını ve kaydı da silmek istersen `%LOCALAPPDATA%\MonitorKontrol` klasörünü ve `HKEY_CURRENT_USER\Software\MonitorKontrol` kayıt anahtarını sil.

## Gerekenler

- Windows 10 sürüm 1607 veya üstü, Microsoft Store sürümü için 1809 veya üstü. Mac ve Linux'ta çalışmaz.
- DDC/CI destekleyen ve doğrudan ekran kartına bağlı harici bir monitör. Çoğu monitör destekler ama bazılarında kendi menüsünden kapalı gelir.
- Laptopun kendi ekranında çalışmaz.

Program yalnızca monitörünün desteklediğini bildirdiği ayarları gösterir.

## Çalışmıyorsa

Program monitörün cevap vermediğini söylüyorsa:

1. Monitörün kendi menüsünden DDC/CI'ı aç.
2. Kabloyu dock ya da çevirici kullanmadan doğrudan ekran kartına tak.
3. Üreticinin monitör programını kapat.

Düzelmezse **Ayarlar → Raporu kopyala**'ya bas ve metni yeni bir issue'ya yapıştır. Raporda monitörünün modeli, desteklediği ayarlar, Windows sürümün ve programın kaydı bulunur.

## Nasıl çalışıyor

Program, Windows'un monitör ayar arayüzünü kullanarak ekran kablosu üzerinden DDC/CI komutları gönderir.

| Klasör | Görevi |
|---|---|
| `Monitors` | Monitörle konuşur. DDC/CI, `IMonitor` arayüzünün arkasındadır; testler sahte monitör kullanır |
| `Services` | Ayarlar, kısayol, kayıt, rapor ve arka plan işleri |
| `UI` | Pencere, sekmeler ve kontroller. Monitöre doğrudan dokunmaz |

Monitörler komut başına yaklaşık 50 ms ister. Bu yüzden `MonitorController` işi arka plan kuyruğuna verir ve pencere hiç beklemez. Yeni bir ayar eklemek için `FeatureCatalog`'a yazman yeterli.

## Derleme

Windows'ta [.NET SDK](https://dotnet.microsoft.com/download) gerekir.

```
dotnet build -c Release
dotnet test
```

## Lisans

[MIT](LICENSE)
