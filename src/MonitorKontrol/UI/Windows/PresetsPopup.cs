using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MonitorKontrol.Services;
using MonitorKontrol.UI.Controls;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Windows
{
    /// <summary>
    /// Lets the user choose the brightness of each preset, and the times they come on by themselves. Changes are
    /// saved at once.
    /// </summary>
    internal sealed class PresetsPopup : Popup
    {
        private const int BodyWidth = 308;
        private const int ContentLeft = 12;
        private const int ContentRight = 296;
        private const int RowsTop = 40;
        private const int RowHeight = 36;
        private const int NameWidth = 58;
        private const int TimeWidth = 54;
        private const int TimeHeight = 26;
        private const int ColumnGap = 14;
        private const int ValueWidth = 28;
        private const int SwitchGap = 6;
        private const int SwitchHeight = 32;
        private const int BottomPadding = 8;

        private readonly AppSettings settings;
        private readonly BrightnessSchedule schedule;
        private readonly IAutoStart autoStart;
        private readonly int maximum;
        private Rectangle anchor;

        /// <param name="maximum">The highest brightness the monitor accepts.</param>
        public PresetsPopup(AppSettings settings, BrightnessSchedule schedule, IAutoStart autoStart, int maximum)
        {
            this.settings = settings;
            this.schedule = schedule;
            this.autoStart = autoStart;
            this.maximum = maximum;
        }

        /// <summary>A preset was given another value.</summary>
        public event Action LevelChanged = delegate { };

        /// <summary>The schedule was turned on or off, or a time was changed.</summary>
        public event Action ScheduleChanged = delegate { };

        /// <summary>Opens below the anchor, or above it when there is no room below.</summary>
        public void ShowNextTo(Rectangle anchor, Form owner)
        {
            this.anchor = anchor;
            ShowNextTo(owner, anchor, Build());
            FocusSwitch();
        }

        /// <returns>The size needed, in pixels.</returns>
        private Size Build()
        {
            foreach (var control in Controls.Cast<Control>().ToList()) control.Dispose();
            AddText(Texts.Presets, Fonts.Strong, TextFormatFlags.Left, new Rectangle(ContentLeft, 12, ContentRight - ContentLeft, 20));
            int top = RowsTop;
            foreach (var preset in BrightnessPreset.All)
            {
                AddRow(preset, top);
                top += RowHeight;
            }

            top += SwitchGap;
            var toggle = new ToggleSwitch(Texts.FollowSchedule, schedule.IsOn) { BackColor = Theme.Colors.Popup };
            toggle.Place(new Rectangle(ContentLeft, top, ContentRight - ContentLeft, SwitchHeight), Point.Empty);
            toggle.Toggled += isOn =>
            {
                schedule.IsOn = isOn;
                ScheduleChanged();
                BeginInvoke(new Action(Rebuild)); // the switch is still handling its click
            };
            Controls.Add(toggle);
            top += SwitchHeight;

            if (schedule.IsOn && !autoStart.IsEnabled) top = AddReminder(top);
            return new Size(Theme.Px(BodyWidth), Theme.Px(top + BottomPadding));
        }

        private void Rebuild()
        {
            if (IsDisposed) return;
            SuspendLayout();
            var size = Build();
            Bounds = AreaNextTo(anchor, size);
            ApplyBorder();
            ResumeLayout();
            FocusSwitch();
        }

        // Rather than the first time, which would look as if it was being changed.
        private void FocusSwitch()
        {
            Controls.OfType<ToggleSwitch>().Single().Focus();
        }

        private void AddRow(BrightnessPreset preset, int top)
        {
            int saved = Math.Min(maximum, settings.GetBrightness(preset)), lineTop = top + (RowHeight - 20) / 2;
            AddText(preset.Name, Fonts.Body, TextFormatFlags.Left, new Rectangle(ContentLeft, lineTop, NameWidth, 20));
            int sliderLeft = ContentLeft + NameWidth + ColumnGap;
            if (schedule.IsOn)
            {
                AddTime(preset, new Rectangle(ContentLeft + NameWidth, top + (RowHeight - TimeHeight) / 2, TimeWidth, TimeHeight));
                sliderLeft += TimeWidth;
            }

            var value = AddText(saved.ToString(), Fonts.Body, TextFormatFlags.Right, new Rectangle(ContentRight - ValueWidth, lineTop, ValueWidth, 20));
            var slider = new Slider(preset.Name, maximum, SliderStyle.Small(Theme.Colors.Brightness)) { Value = saved, BackColor = Theme.Colors.Popup };
            slider.Place(new Rectangle(sliderLeft, lineTop, ContentRight - ValueWidth - 10 - sliderLeft, 20), Point.Empty);
            slider.ValueChangedByUser += (chosen, continuesDrag) =>
            {
                settings.SetBrightness(preset, chosen);
                value.Text = chosen.ToString();
                LevelChanged();
            };
            Controls.Add(slider);
        }

        private void AddTime(BrightnessPreset preset, Rectangle area)
        {
            var field = new TimeField(string.Format(Texts.TimeOf, preset.Name), settings.GetTime(preset));
            field.Place(area, Point.Empty);
            field.TimeChanged += time =>
            {
                settings.SetTime(preset, time);
                ScheduleChanged();
            };
            Controls.Add(field);
        }

        private int AddReminder(int top)
        {
            string text = Texts.ScheduleNeedsStart;
            int width = ContentRight - ContentLeft;
            int height = (int)Math.Ceiling(TextLine.MeasureHeight(text, Fonts.Small, Theme.Px(width)) / Theme.Scale);
            var line = AddText(text, Fonts.Small, TextFormatFlags.Left, new Rectangle(ContentLeft, top, width, height));
            line.ForeColor = Theme.Colors.SecondaryText;
            line.Wraps = true;
            return top + height;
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
