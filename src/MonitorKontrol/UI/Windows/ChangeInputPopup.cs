using System;
using System.Drawing;
using System.Windows.Forms;
using MonitorKontrol.Services;
using MonitorKontrol.UI.Controls;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Windows
{
    /// <summary>Asks before switching to an input that may have no picture.</summary>
    internal sealed class ChangeInputPopup : Popup
    {
        private const int BodyWidth = 308;
        private const int BodyHeight = 148;
        private const int ContentLeft = 12;
        private const int ContentWidth = 284;

        private readonly Action onConfirmed;

        public ChangeInputPopup(string currentInput, string newInput, Action onConfirmed)
        {
            this.onConfirmed = onConfirmed;
            AddText(Texts.ChangeInput, Fonts.Strong, Theme.Colors.Text, 12, 20);
            AddText($"{currentInput} → {newInput}", Fonts.Body, Theme.Colors.Text, 32, 20);
            AddText(Texts.ChangeInputWarning, Fonts.Small, Theme.Colors.SecondaryText, 56, 40);

            var cancel = AddButton(Texts.Cancel, 12, Close);
            var change = AddButton(Texts.Change, 158, Confirm);
            change.IsPrimary = true;
            ActiveControl = cancel;
        }

        /// <summary>Covers the picker it is about, keeping its bottom edge.</summary>
        public void ShowOver(Rectangle picker, Form owner)
        {
            int height = Theme.Px(BodyHeight);
            ShowOver(owner, new Rectangle(picker.Left, picker.Bottom - height, Theme.Px(BodyWidth), height));
        }

        private void AddText(string text, Font font, Color color, int top, int height)
        {
            var line = new TextLine(text, font, color) { Wraps = true, BackColor = Theme.Colors.Popup };
            line.Bounds = FlatControl.ToPixels(new Rectangle(ContentLeft, top, ContentWidth, height), Point.Empty);
            Controls.Add(line);
        }

        private FlatButton AddButton(string text, int left, Action onClick)
        {
            var button = new FlatButton { Text = text, IsOnPopup = true, BackColor = Theme.Colors.Popup };
            button.Place(new Rectangle(left, 100, 138, 36), Point.Empty);
            button.Click += (sender, e) => onClick();
            Controls.Add(button);
            return button;
        }

        private void Confirm()
        {
            Close();
            onConfirmed();
        }
    }
}
