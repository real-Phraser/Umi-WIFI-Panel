using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WifiActivityIndicator
{
    public sealed class HoverPopup : Form
    {
        private const int CornerRadius = 14;

        private readonly Label _title;
        private readonly Label _adapter;
        private readonly Label _down;
        private readonly Label _up;
        private readonly Label _totalDown;
        private readonly Label _totalUp;
        private readonly Timer _fadeTimer;
        private bool _fadingIn;
        private Color _surfaceColor = Color.FromArgb(40, 40, 44);
        private Color _borderColor = Color.FromArgb(70, 160, 160, 160);

        public HoverPopup()
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            DoubleBuffered = true;
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96F, 96F);
            ClientSize = new Size(340, 212);
            Padding = new Padding(24, 20, 24, 20);
            BackColor = _surfaceColor;

            SetStyle(ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw, true);

            _title = MakeLabel("Umi WIFI Panel", 11.5f, FontStyle.Bold);
            _adapter = MakeLabel("No active adapter", 8.5f, FontStyle.Regular);
            _down = MakeLabel("Download: -", 9.5f, FontStyle.Regular);
            _up = MakeLabel("Upload: -", 9.5f, FontStyle.Regular);
            _totalDown = MakeLabel("Total down: -", 9f, FontStyle.Regular);
            _totalUp = MakeLabel("Total up: -", 9f, FontStyle.Regular);

            var layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 8;
            layout.BackColor = Color.Transparent;
            layout.AutoSize = false;
            layout.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            layout.Margin = Padding.Empty;
            layout.Padding = Padding.Empty;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 16f)); // title
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 11f)); // adapter
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 6f));  // gap
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 14f)); // download
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 14f)); // upload
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 9f));  // gap
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 15f)); // total down
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 15f)); // total up
            layout.Controls.Add(_title, 0, 0);
            layout.Controls.Add(_adapter, 0, 1);
            layout.Controls.Add(_down, 0, 3);
            layout.Controls.Add(_up, 0, 4);
            layout.Controls.Add(_totalDown, 0, 6);
            layout.Controls.Add(_totalUp, 0, 7);

            Controls.Add(layout);

            _fadeTimer = new Timer();
            _fadeTimer.Interval = 15;
            _fadeTimer.Tick += (s, e) => OnFadeTick();

            UpdateRoundedRegion();
            PositionFixed();
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= 0x08000000; // WS_EX_NOACTIVATE
                cp.ExStyle |= 0x00000080; // WS_EX_TOOLWINDOW
                return cp;
            }
        }

        public void ApplyTheme(bool dark)
        {
            _surfaceColor = dark ? Color.FromArgb(40, 40, 44) : Color.FromArgb(250, 250, 250);
            _borderColor = dark ? Color.FromArgb(70, 160, 160, 160) : Color.FromArgb(60, 80, 80, 80);
            var fg = dark ? Color.FromArgb(245, 245, 245) : Color.FromArgb(28, 28, 28);
            var sub = dark ? Color.FromArgb(170, 170, 170) : Color.FromArgb(90, 90, 90);

            BackColor = _surfaceColor;
            ForeColor = fg;
            _title.ForeColor = fg;
            _adapter.ForeColor = sub;
            _down.ForeColor = fg;
            _up.ForeColor = fg;
            _totalDown.ForeColor = sub;
            _totalUp.ForeColor = sub;
            Invalidate();
        }

        public void UpdateData(NetworkSnapshot snap, AppSettings settings)
        {
            if (snap == null || settings == null) return;
            _adapter.Text = snap.Connected
                ? snap.AdapterName
                : (string.IsNullOrEmpty(snap.AdapterName) ? "Disconnected" : snap.AdapterName);
            _down.Text = "Download: " + FormatSpeed(snap.DownloadBytesPerSec, settings.Unit);
            _up.Text = "Upload: " + FormatSpeed(snap.UploadBytesPerSec, settings.Unit);
            _totalDown.Text = "Total down: " + FormatBytes(snap.TotalDownloadedBytes);
            _totalUp.Text = "Total up: " + FormatBytes(snap.TotalUploadedBytes);
        }

        public void ShowNearCursor()
        {
            if (!Visible)
            {
                Opacity = 0.0;
                Show();
            }

            PositionFixed();

            if (Opacity < 1.0)
            {
                _fadingIn = true;
                _fadeTimer.Start();
            }
        }

        public void HidePopup()
        {
            if (!Visible || _fadeTimer.Enabled && !_fadingIn) return;

            _fadingIn = false;
            _fadeTimer.Start();
        }

        public void HideImmediately()
        {
            _fadeTimer.Stop();
            Opacity = 0.0;
            if (Visible) Hide();
        }

        private void OnFadeTick()
        {
            const double step = 0.12;

            if (_fadingIn)
            {
                double next = Math.Min(1.0, Opacity + step);
                Opacity = next;
                if (next >= 1.0) _fadeTimer.Stop();
            }
            else
            {
                double next = Math.Max(0.0, Opacity - step);
                Opacity = next;
                if (next <= 0.0)
                {
                    _fadeTimer.Stop();
                    Hide();
                }
            }
        }

        private void PositionFixed()
        {
            // Keep the panel anchored to the bottom-right of the primary working area.
            var screen = Screen.PrimaryScreen.WorkingArea;
            int x = screen.Right - Width - 16;
            int y = screen.Bottom - Height - 16;
            Location = new Point(Math.Max(screen.Left + 8, x), Math.Max(screen.Top + 8, y));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _fadeTimer.Stop();
                _fadeTimer.Dispose();
            }
            base.Dispose(disposing);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateRoundedRegion();
        }

        private void UpdateRoundedRegion()
        {
            if (Width <= 0 || Height <= 0) return;
            using (var path = CreateRoundedPath(new RectangleF(0f, 0f, Width, Height), CornerRadius))
            {
                var previous = Region;
                Region = new Region(path);
                if (previous != null) previous.Dispose();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width < 2 || Height < 2) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            using (var path = CreateRoundedPath(new RectangleF(0f, 0f, Width, Height), CornerRadius))
            using (var brush = new SolidBrush(_surfaceColor))
            {
                e.Graphics.FillPath(brush, path);
            }

            // Draw the border centered on the rounded window edge. The outer half
            // of the stroke is clipped by the region, leaving a crisp 1px outline
            // while the anti-aliased inner half smooths the region's corners.
            using (var borderPath = CreateRoundedPath(
                new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f),
                CornerRadius))
            using (var pen = new Pen(_borderColor, 1f))
            {
                pen.Alignment = PenAlignment.Center;
                e.Graphics.DrawPath(pen, borderPath);
            }
        }

        private static GraphicsPath CreateRoundedPath(RectangleF rect, float radius)
        {
            var path = new GraphicsPath();
            float diameter = Math.Min(Math.Min(radius * 2f, rect.Width), rect.Height);
            if (diameter <= 0f)
            {
                path.AddRectangle(rect);
                path.CloseFigure();
                return path;
            }

            path.AddArc(rect.X, rect.Y, diameter, diameter, 180f, 90f);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270f, 90f);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0f, 90f);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90f, 90f);
            path.CloseFigure();
            return path;
        }

        private static Label MakeLabel(string text, float size, FontStyle style)
        {
            return new Label
            {
                Text = text,
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                UseMnemonic = false,
                Font = AppFonts.Create(size, style),
                Margin = Padding.Empty,
                BackColor = Color.Transparent
            };
        }

        public static string FormatSpeed(double bytesPerSec, SpeedUnit unit)
        {
            if (bytesPerSec < 0) bytesPerSec = 0;
            if (unit == SpeedUnit.KBs)
            {
                double kb = bytesPerSec / 1024.0;
                return kb.ToString(kb >= 100 ? "F0" : "F1") + " KB/s";
            }
            double mb = bytesPerSec / (1024.0 * 1024.0);
            if (mb >= 100) return mb.ToString("F0") + " MB/s";
            if (mb >= 10) return mb.ToString("F1") + " MB/s";
            return mb.ToString("F2") + " MB/s";
        }

        public static string FormatBytes(long bytes)
        {
            if (bytes < 0) bytes = 0;
            double b = bytes;
            string[] units = new string[] { "B", "KB", "MB", "GB", "TB" };
            int i = 0;
            while (b >= 1024 && i < units.Length - 1)
            {
                b /= 1024.0;
                i++;
            }
            string fmt = i == 0 ? "F0" : (b >= 100 ? "F0" : (b >= 10 ? "F1" : "F2"));
            return b.ToString(fmt) + " " + units[i];
        }
    }
}
