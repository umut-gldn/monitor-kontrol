using System.Drawing;

namespace MonitorKontrol.UI.Theming
{
    /// <summary>The colors of one theme.</summary>
    internal sealed class Palette
    {
        public static readonly Palette Dark = new Palette
        {
            Window = Hex(0x17191D),
            WindowBorder = Hex(0x343941),
            Surface = Hex(0x23262C),
            SurfaceHover = Hex(0x2F343C),
            SurfacePressed = Hex(0x1B1E23),
            SelectedTab = Hex(0x3A3F48),
            Track = Hex(0x3A3F48),
            Text = Hex(0xF2F4F7),
            PrimaryHover = Hex(0xD5D9E0),
            PrimaryPressed = Hex(0xB9BFC9),
            SecondaryText = Hex(0xA9B0BB),
            SwitchOutline = Hex(0x7F8896),
            Disabled = Hex(0x636B77),
            Brightness = Hex(0xFFC53D),
            BrightnessRest = Hex(0x3A3F48),
            OnBrightness = Hex(0x17191D),
            Error = Hex(0xFF9187),
            Popup = Hex(0x2A2E35),
            PopupBorder = Hex(0x4A505B),
            PopupHover = Hex(0x3A3F48),
            Red = Hex(0xFF7A70),
            Green = Hex(0x5CC98A),
            Blue = Hex(0x6FA8FF),
            HoverHaloOpacity = 0.16f,
            PressedHaloOpacity = 0.30f
        };

        public static readonly Palette Light = new Palette
        {
            Window = Hex(0xFAFBFC),
            WindowBorder = Hex(0xCDD2DA),
            Surface = Hex(0xECEEF2),
            SurfaceHover = Hex(0xE0E3E9),
            SurfacePressed = Hex(0xD1D6DE),
            SelectedTab = Hex(0xFFFFFF),
            Track = Hex(0xCDD2DA),
            Text = Hex(0x16181D),
            PrimaryHover = Hex(0x33373F),
            PrimaryPressed = Hex(0x4A505B),
            SecondaryText = Hex(0x3D434D),
            SwitchOutline = Hex(0x767E8B),
            Disabled = Hex(0x949BA6),
            Brightness = Hex(0xFFB800),
            BrightnessRest = Hex(0xE0E3E9),
            OnBrightness = Hex(0x16181D),
            Error = Hex(0xB3261E),
            Popup = Hex(0xFFFFFF),
            PopupBorder = Hex(0xCDD2DA),
            PopupHover = Hex(0xE0E3E9),
            Red = Hex(0xC93A30),
            Green = Hex(0x1F8350),
            Blue = Hex(0x2C66D4),
            HoverHaloOpacity = 0.12f,
            PressedHaloOpacity = 0.24f
        };

        private Palette()
        {
        }

        public Color Window { get; private set; }
        public Color WindowBorder { get; private set; }
        public Color Surface { get; private set; }
        public Color SurfaceHover { get; private set; }
        public Color SurfacePressed { get; private set; }
        public Color SelectedTab { get; private set; }
        public Color Track { get; private set; }

        /// <summary>Main text, slider handles, primary buttons and the keyboard focus ring.</summary>
        public Color Text { get; private set; }

        public Color PrimaryHover { get; private set; }
        public Color PrimaryPressed { get; private set; }
        public Color SecondaryText { get; private set; }
        public Color SwitchOutline { get; private set; }
        public Color Disabled { get; private set; }

        /// <summary>Only for the brightness slider, the small window and the brightness toast.</summary>
        public Color Brightness { get; private set; }

        /// <summary>The part of the small window that isn't filled.</summary>
        public Color BrightnessRest { get; private set; }

        /// <summary>Text and icons on the brightness color.</summary>
        public Color OnBrightness { get; private set; }

        public Color Error { get; private set; }
        public Color Popup { get; private set; }
        public Color PopupBorder { get; private set; }
        public Color PopupHover { get; private set; }
        public Color Red { get; private set; }
        public Color Green { get; private set; }
        public Color Blue { get; private set; }
        public float HoverHaloOpacity { get; private set; }
        public float PressedHaloOpacity { get; private set; }

        private static Color Hex(int rgb)
        {
            return Color.FromArgb(255, Color.FromArgb(rgb));
        }
    }
}
