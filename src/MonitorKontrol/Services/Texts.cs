namespace MonitorKontrol.Services
{
    /// <summary>All texts shown to the user.</summary>
    public static class Texts
    {
        public static readonly LocalizedText AppName = new LocalizedText("Monitör Kontrol", "Monitor Control");

        public static readonly LocalizedText DisplayTab = new LocalizedText("Görüntü", "Display");
        public static readonly LocalizedText ColorTab = new LocalizedText("Renk", "Color");
        public static readonly LocalizedText SettingsTab = new LocalizedText("Ayarlar", "Settings");

        public static readonly LocalizedText Brightness = new LocalizedText("Parlaklık", "Brightness");
        public static readonly LocalizedText Contrast = new LocalizedText("Kontrast", "Contrast");
        public static readonly LocalizedText Volume = new LocalizedText("Monitör sesi", "Monitor volume");
        public static readonly LocalizedText Input = new LocalizedText("Giriş", "Input");
        public static readonly LocalizedText ColorTemperature = new LocalizedText("Renk sıcaklığı", "Color temperature");
        public static readonly LocalizedText PictureMode = new LocalizedText("Görüntü modu", "Picture mode");
        public static readonly LocalizedText Sharpness = new LocalizedText("Keskinlik", "Sharpness");
        public static readonly LocalizedText Red = new LocalizedText("Kırmızı", "Red");
        public static readonly LocalizedText Green = new LocalizedText("Yeşil", "Green");
        public static readonly LocalizedText Blue = new LocalizedText("Mavi", "Blue");
        public static readonly LocalizedText Option = new LocalizedText("Seçenek", "Option");

        public static readonly LocalizedText Day = new LocalizedText("Gündüz", "Day");
        public static readonly LocalizedText Evening = new LocalizedText("Akşam", "Evening");
        public static readonly LocalizedText Night = new LocalizedText("Gece", "Night");
        public static readonly LocalizedText Presets = new LocalizedText("Hazır parlaklıklar", "Brightness presets");
        public static readonly LocalizedText PresetHint = new LocalizedText(
            "Değerini değiştirmek için sağ tıkla",
            "Right-click to change its value");

        public static readonly LocalizedText FollowSchedule = new LocalizedText("Saati gelince kendiliğinden geç", "Switch at these times");
        public static readonly LocalizedText TimeOf = new LocalizedText("{0} saati", "{0} time");
        public static readonly LocalizedText ScheduleNeedsStart = new LocalizedText(
            "Bilgisayarı yeniden açınca da çalışması için Windows açılınca başlat'ı da aç.",
            "To keep this working after a restart, also turn on Start with Windows.");

        public static readonly LocalizedText Monitor = new LocalizedText("Monitör", "Monitor");
        public static readonly LocalizedText ShareBetweenTwo = new LocalizedText(
            "Parlaklığı iki monitörde de değiştir",
            "Change brightness on both monitors");
        public static readonly LocalizedText ShareBetweenAll = new LocalizedText(
            "Parlaklığı {0} monitörde de değiştir",
            "Change brightness on all {0} monitors");
        public static readonly LocalizedText MonitorCount = new LocalizedText("{0} monitör", "{0} monitors");
        public static readonly LocalizedText Searching = new LocalizedText("Monitör aranıyor…", "Looking for your monitor…");
        public static readonly LocalizedText NotResponding = new LocalizedText("Monitör cevap vermiyor", "Monitor isn't responding");
        public static readonly LocalizedText ExternalOnly = new LocalizedText(
            "Bu program harici monitörler içindir, laptopun kendi ekranında çalışmaz.",
            "This app is for external monitors. It doesn't work with a laptop's own screen.");
        public static readonly LocalizedText CheckDdc = new LocalizedText(
            "Monitör menüsünde DDC/CI açık mı bak.",
            "Check that DDC/CI is on in the monitor's menu.");
        public static readonly LocalizedText CheckCable = new LocalizedText(
            "Kabloyu doğrudan ekran kartına tak.",
            "Plug the cable straight into the graphics card.");
        public static readonly LocalizedText CheckOtherApps = new LocalizedText(
            "Üreticinin kendi monitör programı açıksa kapat.",
            "Close the manufacturer's own monitor app if it's open.");
        public static readonly LocalizedText TryAgain = new LocalizedText("Tekrar dene", "Try again");
        public static readonly LocalizedText MissingOne = new LocalizedText(
            "Bu monitör {0} ayarının bilgisayardan değiştirilmesine izin vermiyor.",
            "This monitor doesn't allow {0} to be changed from the computer.");
        public static readonly LocalizedText MissingSeveral = new LocalizedText(
            "Bu monitör {0} ayarlarının bilgisayardan değiştirilmesine izin vermiyor.",
            "This monitor doesn't allow {0} to be changed from the computer.");
        public static readonly LocalizedText MissingVolume = new LocalizedText("ses", "volume");
        public static readonly LocalizedText MissingInput = new LocalizedText("giriş", "input");
        public static readonly LocalizedText MissingColor = new LocalizedText("renk", "color");
        public static readonly LocalizedText ListEnd = new LocalizedText(" ve ", " or ");

        public static readonly LocalizedText Shortcut = new LocalizedText("Parlaklık tuşu", "Brightness keys");
        public static readonly LocalizedText ShortcutHint = new LocalizedText(
            "Hangi programda olursan ol bu tuşlarla parlaklığı artırıp azaltırsın.",
            "These keys turn the brightness up and down in any program.");
        public static readonly LocalizedText ShortcutOff = new LocalizedText("Kapalı", "Off");
        public static readonly LocalizedText ShortcutTaken = new LocalizedText(
            "Bu tuşlar başka bir programda kullanılıyor.",
            "Another program is using these keys.");
        public static readonly LocalizedText Language = new LocalizedText("Dil", "Language");
        public static readonly LocalizedText StartWithWindows = new LocalizedText("Windows açılınca başlat", "Start with Windows");
        public static readonly LocalizedText StartIsBlocked = new LocalizedText(
            "Windows'un Başlangıç ayarından aç",
            "Turn it on in Windows' Startup settings");
        public static readonly LocalizedText Version = new LocalizedText("Sürüm {0}", "Version {0}");
        public static readonly LocalizedText CopyReport = new LocalizedText("Raporu kopyala", "Copy report");
        public static readonly LocalizedText ReadingReport = new LocalizedText("Okunuyor…", "Reading…");
        public static readonly LocalizedText ReportCopied = new LocalizedText("Kopyalandı", "Copied");
        public static readonly LocalizedText ReportCopyFailed = new LocalizedText("Kopyalanamadı", "Couldn't copy");
        public static readonly LocalizedText ReportHint = new LocalizedText(
            "Rapor, monitörün desteklediği ayarları ve hata kaydını içerir.",
            "The report lists the settings your monitor supports and the error log.");

        public static readonly LocalizedText Theme = new LocalizedText("Tema", "Theme");
        public static readonly LocalizedText ThemeSameAsWindows = new LocalizedText("Windows ile aynı", "Same as Windows");
        public static readonly LocalizedText ThemeLight = new LocalizedText("Açık", "Light");
        public static readonly LocalizedText ThemeDark = new LocalizedText("Koyu", "Dark");

        public static readonly LocalizedText ChangeInput = new LocalizedText("Giriş değişsin mi?", "Change the input?");
        public static readonly LocalizedText ChangeInputWarning = new LocalizedText(
            "Seçtiğin girişte görüntü yoksa ekran kararır.",
            "The screen goes black if the input you pick has no signal.");
        public static readonly LocalizedText Change = new LocalizedText("Değiştir", "Change");
        public static readonly LocalizedText Cancel = new LocalizedText("Vazgeç", "Cancel");
        public static readonly LocalizedText Undo = new LocalizedText("Geri al", "Undo");
        public static readonly LocalizedText Shrink = new LocalizedText("Küçült: yalnızca parlaklık", "Shrink to brightness only");
        public static readonly LocalizedText MoveHint = new LocalizedText("Taşımak için basılı tut", "Hold to move");
        public static readonly LocalizedText Expand = new LocalizedText("Tüm ayarları göster", "Show all settings");
        public static readonly LocalizedText Increase = new LocalizedText("Parlaklığı artır", "Increase brightness");
        public static readonly LocalizedText Decrease = new LocalizedText("Parlaklığı azalt", "Decrease brightness");

        public static readonly LocalizedText Open = new LocalizedText("Aç", "Open");
        public static readonly LocalizedText Exit = new LocalizedText("Çıkış", "Exit");
        public static readonly LocalizedText CloseHint = new LocalizedText(
            "Kapat (arka planda çalışmaya devam eder)",
            "Close (keeps running in the background)");
        public static readonly LocalizedText StillRunning = new LocalizedText(
            "Arka planda çalışıyor. Açmak için saatin yanındaki monitör simgesine tıkla; görünmüyorsa ^ okuna bas.",
            "Still running. Click the monitor icon next to the clock to open it; if you don't see it, click the ^ arrow.");
    }
}
