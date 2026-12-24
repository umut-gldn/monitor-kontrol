using System.Drawing;

namespace MonitorKontrol.UI.Controls
{
    /// <summary>The measures of a slider in design units, and the color of its filled part.</summary>
    internal sealed class SliderStyle
    {
        private SliderStyle()
        {
        }

        public Color Fill { get; private set; }
        public int TrackHeight { get; private set; }
        public int TrackRadius { get; private set; }

        /// <summary>The corners next to the handle.</summary>
        public int InnerRadius { get; private set; }

        public Size Handle { get; private set; }
        public int Gap { get; private set; }

        /// <summary>The area around the handle that can be dragged.</summary>
        public Size Grip { get; private set; }

        /// <summary>The line that shows the value before the last change.</summary>
        public Size Marker { get; private set; }

        public static SliderStyle Large(Color fill)
        {
            return new SliderStyle
            {
                Fill = fill,
                TrackHeight = 32,
                TrackRadius = 8,
                InnerRadius = 3,
                Handle = new Size(12, 44),
                Gap = 4,
                Grip = new Size(28, 44),
                Marker = new Size(2, 20)
            };
        }

        /// <summary>For the small window.</summary>
        public static SliderStyle Medium(Color fill)
        {
            return new SliderStyle
            {
                Fill = fill,
                TrackHeight = 28,
                TrackRadius = 8,
                InnerRadius = 3,
                Handle = new Size(12, 40),
                Gap = 4,
                Grip = new Size(28, 40),
                Marker = new Size(2, 18)
            };
        }

        public static SliderStyle Small(Color fill)
        {
            return new SliderStyle
            {
                Fill = fill,
                TrackHeight = 6,
                TrackRadius = 3,
                InnerRadius = 1,
                Handle = new Size(8, 20),
                Gap = 3,
                Grip = new Size(24, 32),
                Marker = new Size(2, 14)
            };
        }
    }
}
