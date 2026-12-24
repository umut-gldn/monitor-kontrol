using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace MonitorKontrol.Services
{
    [Flags]
    public enum ShortcutModifiers
    {
        None = 0,
        Alt = 1,
        Control = 2,
        Shift = 4
    }

    /// <summary>A pair of system-wide keys that turn the brightness up and down.</summary>
    public sealed class BrightnessShortcut
    {
        private const ShortcutModifiers ControlAlt = ShortcutModifiers.Control | ShortcutModifiers.Alt;

        // The position in this list is what gets saved: add new ones at the end.
        public static readonly IList<BrightnessShortcut> All = new[]
        {
            new BrightnessShortcut(new LocalizedText("Ctrl+Alt+PgUp / PgDn"), ControlAlt, Keys.PageUp, Keys.PageDown),
            new BrightnessShortcut(new LocalizedText("Ctrl+Alt+↑ / ↓"), ControlAlt, Keys.Up, Keys.Down),
            new BrightnessShortcut(new LocalizedText("Ctrl+Shift+Alt+↑ / ↓"), ControlAlt | ShortcutModifiers.Shift, Keys.Up, Keys.Down),
            new BrightnessShortcut(new LocalizedText("Ctrl+Alt+Num + / −"), ControlAlt, Keys.Add, Keys.Subtract),
            new BrightnessShortcut(Texts.ShortcutOff, ShortcutModifiers.None, Keys.None, Keys.None)
        };

        private BrightnessShortcut(LocalizedText name, ShortcutModifiers modifiers, Keys up, Keys down)
        {
            Name = name;
            Modifiers = modifiers;
            Up = up;
            Down = down;
        }

        public LocalizedText Name { get; }
        public ShortcutModifiers Modifiers { get; }
        public Keys Up { get; }
        public Keys Down { get; }
        public bool IsOff => Up == Keys.None;
    }
}
