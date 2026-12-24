using System;
using System.Drawing;
using System.Windows.Forms;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Controls
{
    /// <summary>
    /// A number the user changes by dragging or with the keyboard. Made so that settings are not changed by
    /// accident: a click without moving and the mouse wheel do nothing.
    /// </summary>
    internal abstract class ValueControl : FlatControl
    {
        private const int DragThreshold = 3;
        private const int LargeStepCount = 10;

        private int value;
        private bool isDragging;
        private bool hasChangedInThisDrag;
        private int pressedAtX;
        private int valueWhenPressed;

        protected ValueControl(string accessibleName, int maximum)
        {
            AccessibleName = accessibleName;
            AccessibleRole = AccessibleRole.Slider;
            Maximum = maximum;
        }

        /// <summary>The new value, and whether it belongs to the same drag as the previous one.</summary>
        public event Action<int, bool> ValueChangedByUser = delegate { };

        public int Maximum { get; }

        public int Value
        {
            get { return value; }
            set
            {
                int clamped = Clamp(value);
                if (clamped == this.value) return;
                this.value = clamped;
                AccessibilityNotifyClients(AccessibleEvents.ValueChange, -1);
                Invalidate();
            }
        }

        protected bool IsHeld { get; private set; }

        /// <summary>How many pixels lie between zero and the maximum.</summary>
        protected abstract float TravelWidth { get; }

        protected abstract bool CanDragFrom(Point location);

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left || !CanDragFrom(e.Location)) return;
            IsHeld = true;
            isDragging = false;
            hasChangedInThisDrag = false;
            pressedAtX = e.X;
            valueWhenPressed = value;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (e.Button != MouseButtons.Left) IsHeld = false; // let go while another window had the mouse
            if (!IsHeld) return;

            int distance = e.X - pressedAtX;
            if (!isDragging && Math.Abs(distance) < Theme.Px(DragThreshold)) return;
            isDragging = true;
            int moved = (int)Math.Round(valueWhenPressed + distance / TravelWidth * Maximum);
            if (ChangeByUser(moved, hasChangedInThisDrag)) hasChangedInThisDrag = true;
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            IsHeld = false;
            base.OnMouseUp(e);
        }

        protected override bool IsInputKey(Keys keyData)
        {
            return StepFor(keyData) != 0 || base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            int step = StepFor(e.KeyCode);
            if (step != 0) ChangeByUser(value + step, false);
        }

        private int StepFor(Keys key)
        {
            switch (key)
            {
                case Keys.Right:
                case Keys.Up:
                    return 1;
                case Keys.Left:
                case Keys.Down:
                    return -1;
                case Keys.PageUp:
                    return Math.Max(1, Maximum / LargeStepCount);
                case Keys.PageDown:
                    return -Math.Max(1, Maximum / LargeStepCount);
                default:
                    return 0;
            }
        }

        private bool ChangeByUser(int newValue, bool continuesDrag)
        {
            newValue = Clamp(newValue);
            if (newValue == value) return false;
            Value = newValue;
            ValueChangedByUser(newValue, continuesDrag);
            return true;
        }

        private int Clamp(int candidate)
        {
            return Math.Max(0, Math.Min(Maximum, candidate));
        }
    }
}
