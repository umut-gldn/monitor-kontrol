using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MonitorKontrol.Monitors;
using MonitorKontrol.UI.Controls;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Pages
{
    /// <summary>Shows monitor settings and keeps them up to date.</summary>
    internal abstract class FeaturePage : Page
    {
        private const int RowHeight = 42;
        private const int SliderRight = 286;
        private const int ValueLeft = 296;
        private const int ValueWidth = 28;

        private readonly List<Action> refreshers = new List<Action>();

        protected FeaturePage(PageKind kind, string title, MonitorController controller, MonitorEditor editor) : base(kind, title)
        {
            Controller = controller;
            Editor = editor;
        }

        protected FeaturePage(PageKind kind, string title, MonitorController controller, MonitorEditor editor, Rectangle area) : base(kind, title, area)
        {
            Controller = controller;
            Editor = editor;
        }

        protected MonitorController Controller { get; }
        protected MonitorEditor Editor { get; }

        public override void RefreshValues()
        {
            foreach (var refresh in refreshers) refresh();
        }

        /// <summary>Runs now and whenever values change.</summary>
        protected void KeepUpdated(Action refresh)
        {
            refreshers.Add(refresh);
            refresh();
        }

        protected int ValueOf(MonitorFeature feature)
        {
            Controller.TryGetValue(feature.Code, out var value);
            return value.Current;
        }

        protected Slider CreateSlider(MonitorFeature feature, SliderStyle style, bool showsMarker = true)
        {
            Controller.TryGetValue(feature.Code, out var known);
            var slider = new Slider(feature.Label, known.Maximum, style);
            slider.ValueChangedByUser += (value, continuesDrag) => Editor.SetValue(feature, value, continuesDrag);
            KeepUpdated(() =>
            {
                slider.Value = ValueOf(feature);
                if (showsMarker) slider.Marker = Editor.PreviousValueOf(feature);
            });
            return slider;
        }

        /// <summary>Adds a row with the name, a small slider and the value.</summary>
        protected void AddSliderRow(MonitorFeature feature, Color fill, int sliderLeft)
        {
            int top = NextTop + (RowHeight - 20) / 2;
            AddLine(new TextLine(feature.Label, Fonts.Body, Theme.Colors.Text), ContentLeft, top, sliderLeft - ContentLeft - 4, 20);
            Add(CreateSlider(feature, SliderStyle.Small(fill)), sliderLeft, top, SliderRight - sliderLeft, 20);

            var value = new TextLine("", Fonts.Body, Theme.Colors.Text, TextFormatFlags.Right);
            KeepUpdated(() => value.Text = ValueOf(feature).ToString());
            AddLine(value, ValueLeft, top, ValueWidth, 20);
            NextTop += RowHeight;
        }

        protected FieldPicker AddChoice(MonitorFeature feature, Action<byte> onChosen)
        {
            var picker = new FieldPicker(feature.Label, "", () => OptionsFor(feature, onChosen));
            KeepUpdated(() => picker.Text = feature.OptionName(Controller.CurrentOption(feature)));
            AddPicker(picker);
            return picker;
        }

        private IEnumerable<PickerOption> OptionsFor(MonitorFeature feature, Action<byte> onChosen)
        {
            byte current = Controller.CurrentOption(feature);
            return Controller.OptionsFor(feature).Select(option => new PickerOption(feature.OptionName(option), option == current, () =>
            {
                if (option != current) onChosen(option);
            }));
        }
    }
}
