# Security

[Türkçe](#güvenlik)

## Report a security problem

Please don't open a public issue. On this repository's **Security** tab, choose **Report a vulnerability**. Only the maintainer can see it.

The latest release gets security fixes.

## What the app can do on your computer

- Sends display commands to your monitors
- Listens for the brightness shortcut you chose, and no other keys
- Saves your settings under `HKEY_CURRENT_USER\Software\MonitorKontrol`
- Writes a log to `%LOCALAPPDATA%\MonitorKontrol\log.txt`
- Adds itself to `HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run`, only if you turn on **Start with Windows**

In the Microsoft Store version, Windows keeps these files and settings in the app's own folder and removes them with the app. **Start with Windows** is listed under Startup apps there.

It doesn't go online, start other programs or ask for administrator rights, and it includes no third-party code. [PrivacyTests.cs](tests/MonitorKontrol.Tests/PrivacyTests.cs) checks this in every build, and a build that breaks one of these promises isn't released.

## Check a download

Every release is built by GitHub from the source code here, not on anyone's own computer. To confirm that with the [GitHub CLI](https://cli.github.com):

```
gh attestation verify MonitorKontrol.exe --repo umut-gldn/monitor-kontrol
```

Or compare the file's checksum with `SHA256SUMS.txt` on the release page, in PowerShell:

```
Get-FileHash MonitorKontrol.exe
```

The `.exe` isn't code-signed yet, so Windows may warn about an unknown publisher the first time you open it. Microsoft signs the Microsoft Store version.

---

# Güvenlik

## Güvenlik sorunu bildir

Lütfen herkese açık bir issue açma. Bu deponun **Security** sekmesinde **Report a vulnerability**'ye bas. Yazdığını yalnızca geliştirici görür.

Güvenlik düzeltmeleri en son sürüme yapılır.

## Program bilgisayarında neler yapabilir

- Monitörlerine ekran komutları gönderir
- Yalnızca seçtiğin parlaklık kısayolunu dinler, başka hiçbir tuşu dinlemez
- Ayarlarını `HKEY_CURRENT_USER\Software\MonitorKontrol` altına kaydeder
- `%LOCALAPPDATA%\MonitorKontrol\log.txt` dosyasına kayıt yazar
- Yalnızca **Windows açılınca başlat**'ı açarsan kendini `HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run` altına ekler

Microsoft Store sürümünde Windows bu dosya ve ayarları programın kendi klasöründe tutar, programla birlikte siler. **Windows açılınca başlat** orada Windows'un Başlangıç uygulamalarında görünür.

İnternete bağlanmaz, başka program çalıştırmaz, yönetici izni istemez ve başkasının kodunu içermez. [PrivacyTests.cs](tests/MonitorKontrol.Tests/PrivacyTests.cs) bunu her derlemede kontrol eder. Bu sözlerden birini bozan sürüm yayınlanmaz.

## İndirdiğin dosyayı kontrol et

Her sürümü birinin kendi bilgisayarı değil, GitHub buradaki koddan derler. Bunu [GitHub CLI](https://cli.github.com) ile doğrulayabilirsin:

```
gh attestation verify MonitorKontrol.exe --repo umut-gldn/monitor-kontrol
```

Ya da PowerShell'de dosyanın özetini sürüm sayfasındaki `SHA256SUMS.txt` ile karşılaştır:

```
Get-FileHash MonitorKontrol.exe
```

`.exe` henüz imzalı değil, bu yüzden Windows ilk açılışta bilinmeyen yayıncı uyarısı verebilir. Microsoft Store sürümünü Microsoft imzalar.
