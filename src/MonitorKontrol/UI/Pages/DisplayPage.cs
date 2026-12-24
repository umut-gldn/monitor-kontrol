using System;
using System.Linq;
using System.Windows.Forms;
using MonitorKontrol.Monitors;
using MonitorKontrol.Services;
using MonitorKontrol.UI.Controls;
using MonitorKontrol.UI.Theming;
using MonitorKontrol.UI.Windows;

namespace MonitorKontrol.UI.Pages
{
    /// <summary>Brightness with its presets, contrast, volume and input.</summary>
    internal sealed class DisplayPage : FeaturePage
    {
        private const int ButtonStep = 5;
        private const int HeadingTop = 114;
        private const int HeadingHeight = 22;
        private const int HeadingRight = 208;

        // Further right than on the color page, because "Monitor volume" is long.
        private const int SliderLeft = 126;

        private readonly AppSettings settings;
        private readonly PopupOpener editPresets;
        private readonly MonitorFeature brightness = FeatureCatalog.Get(VcpCode.Brightness);
        private readonly MonitorFeature input = FeatureCatalog.Get(VcpCode.InputSource);
        private FieldPicker inputPicker;

        public DisplayPage(MonitorController controller, MonitorEditor editor, AppSettings settings, PopupOpener editPresets)
            : base(PageKind.Display, Texts.DisplayTab, controller, editor)
        {
            this.settings = settings;
            this.editPresets = editPresets;
            if (controller.IsSupported(brightness))
            {
                AddBrightness();
                if (controller.OtherBrightness.Count > 0) AddSharing();
            }
            foreach (var feature in FeatureCatalog.In(FeatureGroup.Display))
                if (feature != brightness && feature != input && controller.IsSupported(feature))
                    AddSliderRow(feature, Theme.Colors.SecondaryText, SliderLeft);

            if (controller.IsSupported(input))
            {
                NextTop += 11;
                inputPicker = AddChoice(input, ConfirmInput);
            }

            string missing = MissingFeatures.Describe(controller);
            if (missing == null) return;
            NextTop += inputPicker == null ? 14 : 2;
            AddText(missing, Fonts.Small, Theme.Colors.SecondaryText, ContentLeft, 0);
        }

        private void AddBrightness()
        {
            AddLine(new TextLine(brightness.Label, Fonts.Heading, Theme.Colors.Text), ContentLeft, HeadingTop, HeadingRight - ContentLeft, HeadingHeight);
            AddStepButton(Icons.Minus, Texts.Decrease, 214, -ButtonStep);
            AddStepButton(Icons.Plus, Texts.Increase, 296, ButtonStep);
            var value = new TextLine("", Fonts.Value, Theme.Colors.Text, TextFormatFlags.HorizontalCenter);
            KeepUpdated(() => value.Text = ValueOf(brightness).ToString());
            AddLine(value, 242, 109, 54, 32);

            Add(CreateSlider(brightness, SliderStyle.Large(Theme.Colors.Brightness)), ContentLeft, 149, ContentWidth, 36);

            const int gap = 8;
            int count = BrightnessPreset.All.Count, width = ContentWidth + gap;
            for (int i = 0; i < count; i++)
            {
                int left = ContentLeft + i * width / count, right = ContentLeft + (i + 1) * width / count - gap;
                Add(CreatePresetButton(BrightnessPreset.All[i]), left, 200, right - left, 30);
            }
            NextTop = 246;
        }

        // Says next to the heading which monitors the slider changes.
        private void AddSharing()
        {
            int labelWidth = (int)Math.Ceiling(TextLine.MeasureWidth(brightness.Label, Fonts.Heading) / Theme.Scale);
            int left = ContentLeft + labelWidth + 6, width = HeadingRight - left;
            string names = MonitorNames.Join(Controller.Monitors.Select(monitor => monitor.Name), text => TextLine.MeasureWidth(text, Fonts.Small) <= Theme.Px(width))
                ?? string.Format(Texts.MonitorCount, Controller.Monitors.Count);
            var sharedWith = new TextLine(names, Fonts.Small, Theme.Colors.SecondaryText) { Visible = settings.SharesBrightness };
            AddLine(sharedWith, left, HeadingTop + 1, width, HeadingHeight);
            sharedWith.BringToFront();

            string label = Controller.Monitors.Count == 2 ? Texts.ShareBetweenTwo : string.Format(Texts.ShareBetweenAll, Controller.Monitors.Count);
            var toggle = new ToggleSwitch(label, settings.SharesBrightness);
            toggle.Toggled += isOn =>
            {
                settings.SharesBrightness = isOn;
                Editor.SharesBrightness = isOn;
                sharedWith.Visible = isOn;
            };
            Add(toggle, ContentLeft, NextTop - 4, ContentWidth, 32);
            NextTop += 36;
        }

        private void AddStepButton(IconPainter icon, string name, int left, int step)
        {
            var button = new IconButton(icon, name) { IsQuiet = true };
            button.Click += (sender, e) => Editor.SetValue(brightness, ValueOf(brightness) + step);
            Add(button, left, 111, 28, 28);
        }

        private PresetButton CreatePresetButton(BrightnessPreset preset)
        {
            var button = new PresetButton();
            button.Click += (sender, e) => Editor.SetValue(brightness, settings.GetBrightness(preset));
            button.MouseClick += (sender, e) =>
            {
                if (e.Button == MouseButtons.Right) editPresets(button.ScreenArea, FindForm());
            };
            KeepUpdated(() =>
            {
                int saved = settings.GetBrightness(preset);
                button.Text = preset.Name;
                button.Value = saved;
                button.IsActive = saved == ValueOf(brightness);
            });
            SetHint(button, Texts.PresetHint);
            return button;
        }

        private void ConfirmInput(byte option)
        {
            string current = input.OptionName(Controller.CurrentOption(input));
            var popup = new ChangeInputPopup(current, input.OptionName(option), () => Editor.SetOption(input, option));
            popup.ShowOver(inputPicker.ScreenArea, FindForm());
        }
    }
}
