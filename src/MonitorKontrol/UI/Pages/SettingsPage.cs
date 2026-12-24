using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using MonitorKontrol.Services;
using MonitorKontrol.UI.Controls;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Pages
{
    /// <summary>Settings of the app itself.</summary>
    internal sealed class SettingsPage : Page
    {
        private const int ReportLeft = 134;
        private const int ReportHeight = 34;

        private static readonly IDictionary<ThemeChoice, LocalizedText> themeNames = new Dictionary<ThemeChoice, LocalizedText>
        {
            { ThemeChoice.SameAsWindows, Texts.ThemeSameAsWindows },
            { ThemeChoice.Light, Texts.ThemeLight },
            { ThemeChoice.Dark, Texts.ThemeDark }
        };

        private readonly SettingsPageServices services;
        private readonly FieldPicker presets;

        public SettingsPage(SettingsPageServices services) : base(PageKind.Settings, Texts.SettingsTab)
        {
            this.services = services;
            var settings = services.Settings;
            var shortcut = new FieldPicker(Texts.Shortcut, settings.Shortcut.Name, ShortcutOptions);
            SetHint(shortcut, Texts.ShortcutHint);
            AddPicker(shortcut);
            if (!services.Hotkeys.IsAvailable) AddText(Texts.ShortcutTaken, Fonts.Small, Theme.Colors.Error, ContentLeft, 8);
            presets = new FieldPicker(Texts.Presets, PresetValues(), services.EditPresets);
            AddPicker(presets);
            AddPicker(new FieldPicker(Texts.Language, LanguageName(settings.UseTurkish), LanguageOptions));
            AddPicker(new FieldPicker(Texts.Theme, themeNames[settings.Theme], ThemeOptions));

            var autoStart = new ToggleSwitch(Texts.StartWithWindows, services.AutoStart.IsEnabled);
            autoStart.Toggled += isOn => ChangeAutoStart(autoStart, isOn);
            Add(autoStart, ContentLeft, NextTop, ContentWidth, 36);
            NextTop += 44;

            var report = new FlatButton { Text = Texts.CopyReport };
            report.Click += (sender, e) => CopyReport(report);
            Add(report, ReportLeft, NextTop, ContentLeft + ContentWidth - ReportLeft, ReportHeight);

            string version = string.Format(Texts.Version, Application.ProductVersion);
            AddLine(new TextLine(version, Fonts.Small, Theme.Colors.SecondaryText), ContentLeft, NextTop, ReportLeft - ContentLeft - 8, ReportHeight);
            SetHint(report, Texts.ReportHint);
        }

        public override void RefreshValues()
        {
            presets.Text = PresetValues();
        }

        private void ChangeAutoStart(ToggleSwitch toggle, bool isOn)
        {
            services.AutoStart.IsEnabled = isOn;
            toggle.IsOn = services.AutoStart.IsEnabled;
            toggle.Text = toggle.IsOn == isOn ? Texts.StartWithWindows : Texts.StartIsBlocked;
        }

        private string PresetValues()
        {
            return string.Join(" · ", BrightnessPreset.All.Select(services.Settings.GetBrightness));
        }

        private static string LanguageName(bool turkish)
        {
            return turkish ? "Türkçe" : "English";
        }

        private IEnumerable<PickerOption> ShortcutOptions()
        {
            var current = services.Settings.Shortcut;
            return BrightnessShortcut.All.Select(shortcut => new PickerOption(shortcut.Name, shortcut == current, () =>
            {
                services.Settings.Shortcut = shortcut;
                services.ApplySettings();
            }));
        }

        private IEnumerable<PickerOption> LanguageOptions()
        {
            bool current = services.Settings.UseTurkish;
            return new[] { true, false }.Select(turkish => new PickerOption(LanguageName(turkish), turkish == current, () =>
            {
                services.Settings.UseTurkish = turkish;
                services.ApplySettings();
            }));
        }

        private IEnumerable<PickerOption> ThemeOptions()
        {
            var current = services.Settings.Theme;
            return themeNames.Select(theme => new PickerOption(theme.Value, theme.Key == current, () =>
            {
                services.Settings.Theme = theme.Key;
                services.ApplySettings();
            }));
        }

        private void CopyReport(Control button)
        {
            button.Text = Texts.ReadingReport;
            button.Enabled = false;
            services.CreateReport(report =>
            {
                string result = TryCopy(report) ? Texts.ReportCopied : Texts.ReportCopyFailed;
                if (button.IsDisposed) return; // the window was rebuilt while reading
                button.Text = result;
                button.Enabled = true;
            });
        }

        private static bool TryCopy(string text)
        {
            try
            {
                Clipboard.SetText(text);
                return true;
            }
            catch (ExternalException)
            {
                return false; // another program is holding the clipboard
            }
        }
    }
}
