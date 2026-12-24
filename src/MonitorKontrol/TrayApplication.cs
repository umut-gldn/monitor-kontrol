using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Win32;
using MonitorKontrol.Monitors;
using MonitorKontrol.Services;
using MonitorKontrol.UI;
using MonitorKontrol.UI.Pages;
using MonitorKontrol.UI.Theming;
using MonitorKontrol.UI.Windows;

namespace MonitorKontrol
{
    /// <summary>Creates the parts of the app and connects them. Runs until the user picks Exit in the tray menu.</summary>
    internal sealed class TrayApplication : ApplicationContext
    {
        private const int ShortcutSteps = 20; // 5 at a time on a monitor that goes to 100, like the - and + buttons
        private const int DefaultMaximum = 100; // while no monitor is connected

        private readonly AppSettings settings = new AppSettings(new RegistrySettingsStore());
        private readonly IUiDispatcher ui = new FormsUiDispatcher();
        private readonly IWorkQueue queue;
        private readonly MonitorController controller;
        private readonly MonitorEditor editor;
        private readonly BrightnessSchedule schedule;
        private readonly ScheduledBrightness scheduledBrightness;
        private readonly IAutoStart autoStart = CreateAutoStart();
        private readonly ReportBuilder reportBuilder;
        private readonly HotkeyListener hotkeys;
        private readonly TrayIcon tray;
        private readonly MainWindow window;
        private readonly BrightnessToast toast = new BrightnessToast();

        public TrayApplication(ILog log)
        {
            LocalizedText.UseTurkish = settings.UseTurkish;
            Theme.Apply(settings.Theme);
            Theme.Scale = DisplayScaling.GetScale(Point.Empty);
            queue = new BackgroundWorkQueue(log);

            var session = new MonitorSession(new DdcMonitorProvider());
            controller = new MonitorController(session, queue, ui, log, settings.MonitorId);
            editor = new MonitorEditor(controller, () => Environment.TickCount) { SharesBrightness = settings.SharesBrightness };
            schedule = new BrightnessSchedule(settings, () => DateTime.Now);
            scheduledBrightness = new ScheduledBrightness(schedule, settings, controller, editor, ui);
            reportBuilder = new ReportBuilder(session, log, Application.ProductVersion);

            hotkeys = new HotkeyListener(log);
            hotkeys.Listen(settings.Shortcut);
            hotkeys.UpPressed += () => StepBrightness(1);
            hotkeys.DownPressed += () => StepBrightness(-1);

            tray = new TrayIcon(AppIcon.Load(SystemInformation.SmallIconSize), settings);
            tray.Clicked += ToggleWindow;
            tray.OpenChosen += OpenWindow;
            tray.PresetChosen += preset => ChangeBrightness(settings.GetBrightness(preset));
            tray.ExitChosen += ExitThread;

            var pageServices = new SettingsPageServices(settings, hotkeys, autoStart, EditPresets, ApplySettings, CreateReport);
            window = new MainWindow(controller, editor, pageServices, ui, AppIcon.Load(SystemInformation.IconSize));
            window.ClosedByUser += ShowTrayHintOnce;

            SystemEvents.DisplaySettingsChanged += OnDisplaySettingsChanged;
            SystemEvents.UserPreferenceChanged += OnWindowsPreferenceChanged;
            controller.Connect();
            scheduledBrightness.Start();
        }

        public void OpenWindow()
        {
            window.Open();
        }

        /// <summary>Can be called from any thread.</summary>
        public void RequestOpenWindow()
        {
            ui.Post(OpenWindow);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                SystemEvents.DisplaySettingsChanged -= OnDisplaySettingsChanged;
                SystemEvents.UserPreferenceChanged -= OnWindowsPreferenceChanged;
                tray.Dispose();
                hotkeys.Dispose();
                window.Dispose();
                toast.Dispose();
            }
            base.Dispose(disposing);
        }

        private static IAutoStart CreateAutoStart()
        {
            if (StorePackage.IsCurrent) return new StoreAutoStart();
            var autoStart = new RegistryAutoStart();
            autoStart.FollowMovedProgram();
            return autoStart;
        }

        private void ApplySettings()
        {
            LocalizedText.UseTurkish = settings.UseTurkish;
            hotkeys.Listen(settings.Shortcut);
            ApplyTheme();
        }

        private Form EditPresets(Rectangle anchor, Form owner)
        {
            controller.TryGetValue(VcpCode.Brightness, out var brightness);
            int maximum = brightness.Maximum > 0 ? brightness.Maximum : DefaultMaximum;
            var popup = new PresetsPopup(settings, schedule, autoStart, maximum);
            popup.LevelChanged += window.RefreshPages;
            popup.ScheduleChanged += scheduledBrightness.Check;
            popup.ShowNextTo(anchor, owner);
            return popup;
        }

        private void ApplyTheme()
        {
            Theme.Apply(settings.Theme);
            tray.UpdateLanguage();
            window.UpdateAppearance();
        }

        private void ToggleWindow()
        {
            if (window.WasInFront) window.HideToTray();
            else window.Open(); // also when it is open behind other windows
        }

        private void ShowTrayHintOnce()
        {
            if (settings.IsTrayHintShown) return;
            settings.IsTrayHintShown = true;
            tray.ShowStillRunningHint();
        }

        private void StepBrightness(int direction)
        {
            controller.TryGetValue(VcpCode.Brightness, out var brightness);
            ChangeBrightness(brightness.Current + direction * Math.Max(1, brightness.Maximum / ShortcutSteps));
        }

        private void ChangeBrightness(int value)
        {
            var feature = FeatureCatalog.Get(VcpCode.Brightness);
            if (!controller.TryGetValue(feature.Code, out _))
            {
                controller.Refresh(); // not connected yet, or the connection was lost
                return;
            }
            editor.SetValue(feature, value);
            controller.TryGetValue(feature.Code, out var changed);
            if (!window.IsInSight) toast.Display(changed, ActiveScreen().WorkingArea);
        }

        private Screen ActiveScreen()
        {
            string deviceName = controller.ActiveMonitor?.DeviceName;
            return Screen.AllScreens.FirstOrDefault(s => s.DeviceName == deviceName) ?? Screen.PrimaryScreen;
        }

        private void CreateReport(Action<string> onCreated)
        {
            string monitorName = controller.ActiveMonitor?.Name ?? "(none)";
            queue.Run(() =>
            {
                string report = reportBuilder.Build(monitorName);
                ui.Post(() => onCreated(report));
            });
        }

        // Windows raises this on its own thread.
        private void OnDisplaySettingsChanged(object sender, EventArgs e)
        {
            ui.Post(controller.OnDisplaySettingsChanged);
        }

        // Switching Windows between light and dark arrives as General, along with many unrelated changes.
        private void OnWindowsPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            if (e.Category != UserPreferenceCategory.General) return;
            ui.Post(() =>
            {
                var before = Theme.Colors;
                Theme.Apply(settings.Theme);
                if (Theme.Colors != before) ApplyTheme();
            });
        }
    }
}
