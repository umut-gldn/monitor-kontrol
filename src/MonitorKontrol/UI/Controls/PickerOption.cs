using System;

namespace MonitorKontrol.UI.Controls
{
    internal sealed class PickerOption
    {
        public PickerOption(string text, bool isSelected, Action select)
        {
            Text = text;
            IsSelected = isSelected;
            Select = select;
        }

        public string Text { get; }
        public bool IsSelected { get; }
        public Action Select { get; }
    }
}
