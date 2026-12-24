using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MonitorKontrol.Services;
using MonitorKontrol.UI.Controls;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Windows
{
    /// <summary>The icon next to the clock and its menu.</summary>
    internal sealed class TrayIcon : IDisposable
    {
        private const int HintMs = 6000;

        private readonly NotifyIcon icon;
        private readonly AppSettings settings;

        public TrayIcon(Icon image, AppSettings settings)
        {
            this.settings = settings;
            icon = new NotifyIcon { Icon = image };
            icon.MouseUp += (sender, e) =>
            {
                if (e.Button == MouseButtons.Left) Clicked();
                if (e.Button == MouseButtons.Right) OpenMenu();
            };
            UpdateLanguage();
            icon.Visible = true;
        }

        public event Action Clicked = delegate { };
        public event Action OpenChosen = delegate { };
        public event Action<BrightnessPreset> PresetChosen = delegate { };
        public event Action ExitChosen = delegate { };

        public void UpdateLanguage()
        {
            icon.Text = Texts.AppName;
        }

        public void ShowStillRunningHint()
        {
            icon.ShowBalloonTip(HintMs, Texts.AppName, Texts.StillRunning, ToolTipIcon.Info);
        }

        public void Dispose()
        {
            icon.Visible = false; // otherwise Windows leaves a dead icon until the mouse passes over it
            icon.Dispose();
        }

        private void OpenMenu()
        {
            float windowScale = Theme.Scale;
            Theme.Scale = DisplayScaling.GetScale(Cursor.Position);
            var items = new List<PickerOption> { CreateItem(Texts.Open, OpenChosen) };
            foreach (var preset in BrightnessPreset.All)
                items.Add(CreateItem($"{preset.Name} {settings.GetBrightness(preset)}", () => PresetChosen(preset)));
            items.Add(CreateItem(Texts.Exit, ExitChosen));
            var menu = new OptionList(items);
            menu.FormClosed += (sender, e) => Theme.Scale = windowScale; // the main window may be on another screen
            menu.ShowAt(Cursor.Position);
        }

        private static PickerOption CreateItem(string text, Action onChosen)
        {
            return new PickerOption(text, false, onChosen);
        }
    }
}
