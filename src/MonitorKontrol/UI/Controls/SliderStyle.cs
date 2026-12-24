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
                TrackHeight = 14,
                TrackRadius = 7,
                InnerRadius = 2,
                Handle = new Size(4, 28),
                Gap = 3,
                Grip = new Size(28, 36),
                Marker = new Size(2, 8)
            };
        }

        public static SliderStyle Small(Color fill)
        {
            return new SliderStyle
            {
                Fill = fill,
                TrackHeight = 4,
                TrackRadius = 2,
                InnerRadius = 1,
                Handle = new Size(4, 16),
                Gap = 2,
                Grip = new Size(24, 32),
                Marker = new Size(2, 10)
            };
        }
    }
}
