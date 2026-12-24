using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MonitorKontrol.Monitors;
using MonitorKontrol.Services;
using MonitorKontrol.UI.Controls;
using MonitorKontrol.UI.Pages;
using MonitorKontrol.UI.Theming;

namespace MonitorKontrol.UI.Windows
{
    internal sealed class MainWindow : RoundedForm
    {
        private const int WindowWidth = 340;
        private const int MinimumHeight = 392;
        private const int MaximumHeight = 440; // with every setting and a note below them
        private const int BottomPadding = 12;
        private const int BorderSpace = 3;
        private const int ScreenMargin = 12;
        private const int ContentLeft = 16;
        private const int ContentRight = 324;
        private const int HeaderTop = 14;
        private const int HeaderHeight = 32;
        private const int HeaderGap = 8;
        private const int DragAreaHeight = 52; // everything above the tabs
        private const int SizeButtonLeft = 260;
        private const int UndoRight = 252;

        private const int MouseReleaseCheckMs = 100;
        private const int TrayClickMs = 300;

        private readonly MonitorController controller;
        private readonly MonitorEditor editor;
        private readonly SettingsPageServices services;
        private readonly IUiDispatcher ui;
        private readonly WindowDragger dragger;
        private readonly ToolTip hints = new ToolTip();

        private IList<Page> pages = new Page[0];
        private PageKind selectedPage;
        private Control title;
        private IconButton undo;
        private Control firstFocus;
        private Point screenPoint; // a point on the screen the window is on
        private int deactivatedAtTick;
        private bool isRebuildPending;

        public MainWindow(MonitorController controller, MonitorEditor editor, SettingsPageServices services, IUiDispatcher ui, Icon icon)
        {
            this.controller = controller;
            this.editor = editor;
            this.services = services;
            this.ui = ui;
            Text = Texts.AppName;
            Icon = icon;
            KeyPreview = true;
            dragger = new WindowDragger(this);
            dragger.DragWith(this, point => point.Y < Theme.Px(DragAreaHeight));
            dragger.Dropped += OnDropped;

            controller.LayoutChanged += Rebuild;
            controller.ValuesChanged += RefreshPages;
            editor.HistoryChanged += () =>
            {
                UpdateHeader();
                RefreshPages();
            };
        }

        public event Action ClosedByUser = delegate { };

        /// <summary>The user was working in this window until now. Clicking the tray icon itself takes the focus away.</summary>
        public bool WasInFront => Visible && unchecked(Environment.TickCount - deactivatedAtTick) < TrayClickMs;

        /// <summary>The user can see the values here: the window is in use, or small and above all others.</summary>
        public bool IsInSight => Visible && (TopMost || ActiveForm != null);

        protected override Color BorderColor => Theme.Colors.WindowBorder;

        /// <summary>Opens the window or brings it to the front. It stays open until the user closes it.</summary>
        public void Open()
        {
            if (!Visible) screenPoint = FindSavedLocation() ?? Cursor.Position;
            if (!Visible) editor.Forget(); // changes made with the shortcut before opening
            Build();
            Show();
            TopMost = true; // brings it to the front even when another program is active
            TopMost = services.Settings.IsCompact; // the small window stays above the others
            Activate();
            firstFocus.Focus();
            controller.Refresh();
        }

        public void HideToTray()
        {
            ClosePopups();
            Hide();
            editor.Forget();
        }

        /// <summary>Call after the language, theme or shortcut changes.</summary>
        public void UpdateAppearance()
        {
            Text = Texts.AppName;
            Rebuild();
        }

        /// <summary>Updates the values on screen without building the window again.</summary>
        public void RefreshPages()
        {
            foreach (var page in pages) page.RefreshValues();
        }

        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            deactivatedAtTick = Environment.TickCount;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode != Keys.Escape) return;
            if (OwnedForms.Length > 0) ClosePopups();
            else CloseByUser();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.CloseReason != CloseReason.UserClosing) return;
            e.Cancel = true;
            CloseByUser();
        }

        private void CloseByUser()
        {
            HideToTray();
            ClosedByUser();
        }

        private void ClosePopups()
        {
            foreach (var popup in OwnedForms) popup.Close();
        }

        private void OnDropped(Point location)
        {
            var area = Screen.FromPoint(Cursor.Position).WorkingArea;
            screenPoint = WindowPlacement.KeepInside(area, Size, location);
            Location = screenPoint;
            services.Settings.WindowLocation = screenPoint;
            if (FindScale(area) != Theme.Scale) Rebuild();
        }

        private void SetCompact(bool compact)
        {
            // The right edge stays in place, so the mouse stays near the button that changes the size back.
            var location = FindSavedLocation() ?? Location;
            int left = location.X + (Theme.Px(WindowWidth) - Theme.Px(CompactPage.WindowSize.Width)) * (compact ? 1 : -1);
            services.Settings.WindowLocation = new Point(Math.Max(Screen.FromPoint(location).WorkingArea.Left, left), location.Y);
            services.Settings.IsCompact = compact;
            TopMost = compact;
            Rebuild();
        }

        private void Rebuild()
        {
            if (isRebuildPending) return;
            isRebuildPending = true;
            ui.Post(RebuildWhenIdle); // the control that caused this may still be handling its click
        }

        // Rebuilding while a mouse button is down would cut off a slider being dragged.
        private void RebuildWhenIdle()
        {
            if (MouseButtons != MouseButtons.None)
            {
                ui.PostDelayed(MouseReleaseCheckMs, RebuildWhenIdle);
                return;
            }
            isRebuildPending = false;
            if (Visible) Build(); // a hidden window is built when it opens
        }

        private void Build()
        {
            var area = Screen.FromPoint(screenPoint).WorkingArea;
            Theme.Scale = FindScale(area);

            SuspendLayout();
            foreach (var control in Controls.Cast<Control>().ToList()) control.Dispose();
            BackColor = services.Settings.IsCompact ? Theme.Colors.BrightnessRest : Theme.Colors.Window;
            if (services.Settings.IsCompact) BuildCompact();
            else BuildFull();
            Location = FindSavedLocation() is Point saved
                ? WindowPlacement.KeepInside(area, Size, saved)
                : WindowPlacement.InCorner(area, Size, Theme.Px(ScreenMargin));
            ApplyBorder();
            ResumeLayout();
            firstFocus.Focus();
        }

        /// <summary>The scale of the screen, or less on small screens so that nothing ends up off screen.</summary>
        private float FindScale(Rectangle workArea)
        {
            return Math.Min(DisplayScaling.GetScale(screenPoint), workArea.Height / (float)(MaximumHeight + 2 * ScreenMargin));
        }

        private Point? FindSavedLocation()
        {
            return WindowPlacement.FindSaved(services.Settings.WindowLocation, Screen.AllScreens.Select(screen => screen.WorkingArea));
        }

        private void BuildFull()
        {
            BuildHeader();
            BuildPages();
        }

        private void BuildCompact()
        {
            undo = null;
            ClientSize = new Size(Theme.Px(CompactPage.WindowSize.Width), Theme.Px(CompactPage.WindowSize.Height));
            var page = new CompactPage(controller, editor);
            page.Bar.ExpandClicked += () => SetCompact(false);
            page.Bar.CloseClicked += CloseByUser;
            dragger.DragWith(page.Bar, page.Bar.IsHandle);
            pages = new Page[] { page };
            firstFocus = page.Bar;
            Controls.Add(page);
        }

        private void BuildHeader()
        {
            undo = new IconButton(Icons.Undo, Texts.Undo) { Text = Texts.Undo };
            int undoWidth = undo.PreferredBodyWidth;
            undo.Place(new Rectangle(UndoRight - undoWidth, HeaderTop, undoWidth, HeaderHeight), Point.Empty);
            undo.Click += (sender, e) => editor.Undo();

            string name = controller.ActiveMonitor?.Name ?? Texts.AppName;
            if (controller.Monitors.Count > 1) title = new TitlePicker(Texts.Monitor, name, MonitorOptions);
            else
            {
                title = new TextLine(name, Fonts.Title, Theme.Colors.Text);
                dragger.DragWith(title);
            }

            Controls.Add(title);
            Controls.Add(undo);

            var shrink = new IconButton(Icons.Shrink, Texts.Shrink) { IsQuiet = true };
            shrink.Place(new Rectangle(SizeButtonLeft, HeaderTop, HeaderHeight, HeaderHeight), Point.Empty);
            shrink.Click += (sender, e) => SetCompact(true);
            hints.RemoveAll();
            hints.SetToolTip(shrink, Texts.Shrink);
            Controls.Add(shrink);

            var close = new IconButton(Icons.Close, Texts.CloseHint) { IsQuiet = true };
            close.Place(new Rectangle(ContentRight - 24, HeaderTop, HeaderHeight, HeaderHeight), Point.Empty);
            close.Click += (sender, e) => CloseByUser();
            Controls.Add(close);
            firstFocus = close; // not a slider, so a stray key press changes nothing
            UpdateHeader();
        }

        private void UpdateHeader()
        {
            if (undo == null) return; // not opened yet, or small
            undo.Visible = editor.CanUndo;

            int right = editor.CanUndo ? UndoRight - undo.PreferredBodyWidth : SizeButtonLeft;
            int available = right - HeaderGap - ContentLeft;
            if (title is TitlePicker picker)
                picker.Place(new Rectangle(ContentLeft, HeaderTop, Math.Min(available, picker.PreferredBodyWidth), HeaderHeight), Point.Empty);
            else
                title.Bounds = FlatControl.ToPixels(new Rectangle(ContentLeft, HeaderTop, available, HeaderHeight), Point.Empty);
        }

        private void BuildPages()
        {
            pages = CreatePages().ToList();
            int index = Math.Max(0, pages.ToList().FindIndex(page => page.Kind == selectedPage));

            var tabs = new TabStrip(pages.Select(page => page.Title).ToList(), index);
            tabs.Place(new Rectangle(ContentLeft, 56, ContentRight - ContentLeft, 36), Point.Empty);
            tabs.Selected += SelectPage;
            Controls.Add(tabs);

            // One height for all tabs, so the window doesn't jump when the user picks another one.
            int height = Math.Max(Theme.Px(MinimumHeight), pages.Max(page => page.ContentBottom) + Theme.Px(BottomPadding));
            ClientSize = new Size(Theme.Px(WindowWidth), height);
            foreach (var page in pages)
            {
                page.Height = height - page.Top - Theme.Px(BorderSpace);
                Controls.Add(page);
            }
            ShowPage(index);
        }

        private IEnumerable<Page> CreatePages()
        {
            bool isReady = controller.Status == ConnectionStatus.Ready;
            if (isReady) yield return new DisplayPage(controller, editor, services.Settings, services.EditPresets);
            else yield return new StatusPage(controller);

            if (isReady && FeatureCatalog.In(FeatureGroup.Color).Any(controller.IsSupported)) yield return new ColorPage(controller, editor);
            yield return new SettingsPage(services);
        }

        private void SelectPage(int index)
        {
            selectedPage = pages[index].Kind;
            ShowPage(index);
        }

        private void ShowPage(int index)
        {
            for (int i = 0; i < pages.Count; i++) pages[i].Visible = i == index;
        }

        private IEnumerable<PickerOption> MonitorOptions()
        {
            return controller.Monitors.Select((monitor, index) =>
                new PickerOption($"{index + 1}. {monitor.Name}", index == controller.ActiveIndex, () =>
                {
                    services.Settings.MonitorId = monitor.Id;
                    controller.SelectMonitor(index);
                }));
        }
    }
}
