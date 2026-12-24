using System;
using System.Drawing;
using System.Windows.Forms;
using MonitorKontrol.Services;
using MonitorKontrol.UI.Controls;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Windows
{
    /// <summary>Lets the user choose the brightness of each preset. Changes are saved at once.</summary>
    internal sealed class PresetsPopup : Popup
    {
        private const int BodyWidth = 308;
        private const int ContentLeft = 12;
        private const int ContentRight = 296;
        private const int RowsTop = 40;
        private const int RowHeight = 36;
        private const int SliderLeft = 86;
        private const int ValueWidth = 28;

        private readonly AppSettings settings;
        private readonly int maximum;

        /// <param name="maximum">The highest brightness the monitor accepts.</param>
        public PresetsPopup(AppSettings settings, int maximum)
        {
            this.settings = settings;
            this.maximum = maximum;
            AddText(Texts.Presets, Fonts.Strong, TextFormatFlags.Left, new Rectangle(ContentLeft, 12, ContentRight - ContentLeft, 20));
            for (int i = 0; i < BrightnessPreset.All.Count; i++) AddRow(BrightnessPreset.All[i], RowsTop + i * RowHeight);
        }

        /// <summary>A preset was given another value.</summary>
        public event Action Changed = delegate { };

        /// <summary>Opens below the anchor, or above it when there is no room below.</summary>
        public void ShowNextTo(Rectangle anchor, Form owner)
        {
            int height = Theme.Px(RowsTop + BrightnessPreset.All.Count * RowHeight + 8);
            ShowNextTo(owner, anchor, new Size(Theme.Px(BodyWidth), height));
        }

        private void AddRow(BrightnessPreset preset, int top)
        {
            int saved = Math.Min(maximum, settings.GetBrightness(preset)), lineTop = top + (RowHeight - 20) / 2;
            AddText(preset.Name, Fonts.Body, TextFormatFlags.Left, new Rectangle(ContentLeft, lineTop, SliderLeft - ContentLeft - 4, 20));
            var value = AddText(saved.ToString(), Fonts.Body, TextFormatFlags.Right, new Rectangle(ContentRight - ValueWidth, lineTop, ValueWidth, 20));

            var slider = new Slider(preset.Name, maximum, SliderStyle.Small(Theme.Colors.Brightness)) { Value = saved, BackColor = Theme.Colors.Popup };
            slider.Place(new Rectangle(SliderLeft, lineTop, ContentRight - ValueWidth - 10 - SliderLeft, 20), Point.Empty);
            slider.ValueChangedByUser += (chosen, continuesDrag) =>
            {
                settings.SetBrightness(preset, chosen);
                value.Text = chosen.ToString();
                Changed();
            };
            Controls.Add(slider);
        }

        private TextLine AddText(string text, Font font, TextFormatFlags alignment, Rectangle area)
        {
            var line = new TextLine(text, font, Theme.Colors.Text, alignment) { BackColor = Theme.Colors.Popup };
            line.Bounds = FlatControl.ToPixels(area, Point.Empty);
            Controls.Add(line);
            return line;
        }
    }
}
