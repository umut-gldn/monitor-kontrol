# Microsoft Store listing: English

**Name**
Monitor Control Lite

**Images**
`screenshots/en-1.png` to `en-4.png`, and `logo-300.png` as the 1:1 app tile icon

**Privacy policy**
https://github.com/umut-gldn/monitor-kontrol/blob/main/PRIVACY.md

**Short description**
Change your monitor's brightness, contrast, volume and input from Windows, without reaching for its buttons.

**Description**
Tired of feeling for the tiny buttons behind your monitor? Monitor Control Lite puts its settings in a small window on your desktop.

Drag a slider to change brightness, contrast or volume. Switch between day, evening and night brightness in one click. Or press a shortcut and keep your eyes on your game, film or work.

You need an external monitor that supports DDC/CI, connected directly to your graphics card. Most monitors do, but some have it turned off in their own menu. The app shows only the settings your monitor supports. It doesn't work with built-in laptop screens.

Monitor Control Lite is free and open source. It has no ads or accounts, and it never goes online.

**Features**
- Brightness, contrast and monitor volume sliders
- Night, evening and day brightness in one click, with the levels you choose
- Undo for every change
- A small window with only the brightness, which stays above your other windows
- Light and dark theme
- Keyboard shortcut that works in any program
- Input, color temperature, sharpness and RGB, if your monitor supports them
- Night, evening and day brightness that come on by themselves at the times you choose
- Brightness for several monitors at once
- English and Turkish

**What's new in this version (3.3.0)**
Night, evening and day brightness can now come on by themselves at the times you choose. Turn it on under Settings, Brightness presets.
With several monitors, one switch lets you change the brightness on all of them at once.

**Search terms**
monitor brightness, brightness, ddc/ci, external monitor, contrast, display settings, dim screen

**Notes for certification**
This app controls external monitors through the Windows monitor configuration API (dxva2.dll). Without an external DDC/CI monitor, for example in a virtual machine, it shows "Monitor isn't responding". That is expected. The Settings tab still works.

**Why the app needs runFullTrust**
It is a .NET Framework desktop app. It uses the Win32 monitor configuration API and a system-wide keyboard shortcut.
