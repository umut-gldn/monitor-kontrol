using System;
using System.Drawing;
using System.Windows.Forms;

namespace MonitorKontrol.UI.Windows
{
    /// <summary>Moves a window without a title bar when the user drags one of the chosen controls.</summary>
    internal sealed class WindowDragger
    {
        private readonly Form window;
        private Point? grip; // the mouse position in the window while it is being moved
        private Point locationBefore;

        public WindowDragger(Form window)
        {
            this.window = window;
        }

        /// <summary>The window was moved and let go at this location.</summary>
        public event Action<Point> Dropped = delegate { };

        /// <param name="isHandle">Says which points of the control move the window. All of them if left out.</param>
        public void DragWith(Control control, Func<Point, bool> isHandle = null)
        {
            control.MouseDown += (sender, e) =>
            {
                if (e.Button == MouseButtons.Left && (isHandle == null || isHandle(e.Location))) Start();
            };
            control.MouseMove += (sender, e) =>
            {
                if (e.Button == MouseButtons.Left) Move();
                else Stop(window.Location); // let go while another window had the mouse
            };
            control.MouseUp += (sender, e) =>
            {
                if (grip is Point held) Stop(LocationFor(held));
            };
        }

        private void Start()
        {
            grip = window.PointToClient(Cursor.Position);
            locationBefore = window.Location;
        }

        private void Move()
        {
            if (grip is Point held) window.Location = LocationFor(held);
        }

        private void Stop(Point location)
        {
            if (grip == null) return;
            grip = null;
            if (location != locationBefore) Dropped(location); // otherwise it was only a click
        }

        private static Point LocationFor(Point grip)
        {
            return new Point(Cursor.Position.X - grip.X, Cursor.Position.Y - grip.Y);
        }
    }
}
