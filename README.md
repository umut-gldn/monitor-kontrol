<div align="center">

<img src="docs/icon/icon.svg" alt="" width="96">

# Monitor Control

Change your monitor's brightness, contrast, volume, input and colors from Windows, without reaching for the buttons on the monitor.

[![Get it from Microsoft Store](https://img.shields.io/badge/Get_it_from_Microsoft_Store-FFB800?style=for-the-badge)](https://apps.microsoft.com/detail/9P0BBQ8W2LBB)

[![Version](https://img.shields.io/github/v/release/umut-gldn/monitor-kontrol?label=version&color=3A3F48&style=flat-square&labelColor=23262C)](https://github.com/umut-gldn/monitor-kontrol/releases/latest)
[![Tests](https://img.shields.io/github/actions/workflow/status/umut-gldn/monitor-kontrol/build.yml?branch=main&label=tests&style=flat-square&labelColor=23262C)](https://github.com/umut-gldn/monitor-kontrol/actions/workflows/build.yml)
[![MIT license](https://img.shields.io/badge/license-MIT-3A3F48?style=flat-square&labelColor=23262C)](LICENSE)

[Website](https://umut-gldn.github.io/monitor-kontrol/en/) · [Türkçe](README.tr.md)

<img src="docs/screenshot.png" alt="Monitor Control" width="340">

</div>

- In the Microsoft Store, or as one small `.exe` with nothing to install
- **Ctrl+Alt+PgUp / PgDn** changes the brightness from any program (you can pick other keys)
- Night, Evening and Day brightness in one click, with the levels you choose
- Undo for every change, and sliders that don't move by accident
- A small window with only the brightness, which stays above your other windows
- Light and dark theme
- Several monitors, with different display scaling
- English and Turkish
- Collects nothing and never goes online

## Download

- **[Microsoft Store](https://apps.microsoft.com/detail/9P0BBQ8W2LBB)**, where it is called Monitor Control Lite. Windows installs it and keeps it up to date.
- **[MonitorKontrol.exe](https://github.com/umut-gldn/monitor-kontrol/releases/latest/download/MonitorKontrol.exe)**, if you don't want to install anything. Download it and open it. It isn't code-signed yet, so Windows may warn about an unknown publisher the first time.

Older versions are on the [releases page](https://github.com/umut-gldn/monitor-kontrol/releases). This is a beta: so far it has been used with a Gigabyte G25F2, an ASUS VG247Q1A and a Lenovo R25i-30, so [tell us](https://github.com/umut-gldn/monitor-kontrol/issues) how it does on yours.

## Is it safe?

You shouldn't have to take our word for it:

| What to check | Where |
|---|---|
| The code is open | This repository, under the MIT license |
| The `.exe` comes from this code | GitHub builds every release and [signs a proof you can verify](SECURITY.md#check-a-download) |
| It never goes online, asks for administrator rights or includes third-party code | [Tests](tests/MonitorKontrol.Tests/PrivacyTests.cs) check this in every build |
| The code is scanned for security problems | On every change and every week, with CodeQL |
| What it stores | Only your settings and a log, [on your own computer](PRIVACY.md) |

The Microsoft Store version updates and uninstalls like any other Store app. For the `.exe`:

**To update it:** choose **Exit** from the icon next to the clock, then open the newly downloaded file. Your settings stay.

**To remove it:** turn off **Start with Windows** in the app, choose **Exit** from the icon next to the clock, and delete the `.exe`. To remove your settings and the log too, delete the `%LOCALAPPDATA%\MonitorKontrol` folder and the `HKEY_CURRENT_USER\Software\MonitorKontrol` registry key.

## Requirements

- Windows 10 version 1607 or later, or 1809 for the Microsoft Store version. It doesn't work on Mac or Linux.
- An external monitor that supports DDC/CI, connected directly to the graphics card. Most monitors do, but some have it turned off in their own menu.
- It doesn't work with a laptop's own screen.

The app shows only the settings your monitor says it supports.

## Something isn't working

If the app says your monitor isn't responding:

1. Turn on DDC/CI in the monitor's own menu.
2. Connect the cable straight to the graphics card, without a dock or adapter.
3. Close the manufacturer's monitor software.

If that doesn't help, choose **Settings → Copy report** and paste the report into a new issue. It contains your monitor's model and supported settings, your Windows version and the app's log.

## How it works

The app sends DDC/CI commands over the display cable, through the Windows monitor configuration API.

| Folder | What it does |
|---|---|
| `Monitors` | Talks to monitors. `IMonitor` hides DDC/CI, so tests use simulated monitors |
| `Services` | Settings, shortcut, log, report and background work |
| `UI` | Window, tabs and controls. Never talks to a monitor directly |

Monitors take about 50 ms per command, so `MonitorController` sends the work to a background queue and the window never waits. To support another setting, add it to `FeatureCatalog`.

## Build

You need the [.NET SDK](https://dotnet.microsoft.com/download) on Windows.

```
dotnet build -c Release
dotnet test
```

## License

[MIT](LICENSE)
