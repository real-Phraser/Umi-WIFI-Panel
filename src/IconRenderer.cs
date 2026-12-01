using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace WifiActivityIndicator
{
    public static class IconRenderer
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool DestroyIcon(IntPtr handle);

        public sealed class IconHandle : IDisposable
        {
            public Icon Icon { get; private set; }
            private IntPtr _hIcon;

            public IconHandle(Icon icon, IntPtr hIcon)
            {
                Icon = icon;
                _hIcon = hIcon;
            }

            public void Dispose()
            {
                if (Icon != null)
                {
                    Icon.Dispose();
                    Icon = null;
                }
                if (_hIcon != IntPtr.Zero)
                {
                    DestroyIcon(_hIcon);
                    _hIcon = IntPtr.Zero;
                }
            }
        }

        public static IconHandle CreateActivityIcon(NetworkSnapshot snap, AppSettings settings, bool darkTheme)
        {
            int size = 32;
            using (var bmp = new Bitmap(size, size))
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                int level = GetActivityLevel(snap);
                Color active = darkTheme ? Color.FromArgb(245, 245, 245) : Color.FromArgb(32, 32, 32);
                // Keep inactive elements subdued so only the current activity level stands out.
                Color inactive = darkTheme ? Color.FromArgb(95, 230, 230, 230) : Color.FromArgb(80, 55, 55, 55);
                Color accent = GetAccent(level, darkTheme);

                if (settings.Style == IconStyle.Bars)
                {
                    DrawBars(g, size, level, active, inactive, accent, snap.Connected);
                }
                else
                {
                    DrawArcs(g, size, level, active, inactive, accent, snap.Connected);
                }

                if (!snap.Connected)
                {
                    DrawDisconnected(g, size, darkTheme);
                }

                IntPtr hIcon = bmp.GetHicon();
                Icon tmp = Icon.FromHandle(hIcon);
                Icon cloned = (Icon)tmp.Clone();
                tmp.Dispose();
                return new IconHandle(cloned, hIcon);
            }
        }

        public static int GetActivityLevel(NetworkSnapshot snap)
        {
            if (snap == null || !snap.Connected) return 0;
            double total = snap.DownloadBytesPerSec + snap.UploadBytesPerSec; // bytes/sec
            double kb = total / 1024.0;
            if (kb < 1.0) return 0;      // idle
            if (kb < 128.0) return 1;    // low
            if (kb < 1024.0) return 2;   // medium
            return 3;                    // high
        }

        private static Color GetAccent(int level, bool darkTheme)
        {
            if (level <= 0) return darkTheme ? Color.FromArgb(180, 180, 180) : Color.FromArgb(90, 90, 90);
            if (level == 1) return Color.FromArgb(120, 190, 255);
            if (level == 2) return Color.FromArgb(80, 210, 140);
            return Color.FromArgb(90, 235, 150);
        }

        private static void DrawArcs(Graphics g, int size, int level, Color active, Color inactive, Color accent, bool connected)
        {
            // Android-like Wi-Fi: dot + 3 arcs. We use them as activity bars.
            float cx = size / 2f;
            float cy = size * 0.78f;
            float[] radii = new float[] { 6f, 11f, 16f };
            float width = 3.2f;

            for (int i = 0; i < radii.Length; i++)
            {
                // Keep all three arcs visible whenever connected; activity only changes their accent.
                bool on = connected && level >= (i + 1);
                Color c = connected && on ? accent : inactive;
                using (var pen = new Pen(c, width))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    float r = radii[i];
                    var rect = new RectangleF(cx - r, cy - r, r * 2, r * 2);
                    g.DrawArc(pen, rect, 225, 90);
                }
            }

            // Dot
            bool dotOn = connected && level >= 1;
            using (var brush = new SolidBrush(connected && dotOn ? accent : inactive))
            {
                float d = 4.2f;
                g.FillEllipse(brush, cx - d / 2f, cy - d / 2f + 0.5f, d, d);
            }
        }

        private static void DrawBars(Graphics g, int size, int level, Color active, Color inactive, Color accent, bool connected)
        {
            // Alternative style: 4 vertical bars.
            int bars = 4;
            float totalWidth = 22f;
            float barWidth = 3.8f;
            float gap = (totalWidth - bars * barWidth) / (bars - 1);
            float startX = (size - totalWidth) / 2f;
            float baseY = 24f;
            for (int i = 0; i < bars; i++)
            {
                float h = 6f + i * 5f;
                float x = startX + i * (barWidth + gap);
                float y = baseY - h;
                bool on = connected && level >= i;
                Color c = on ? accent : inactive;
                using (var brush = new SolidBrush(c))
                {
                    var rect = new RectangleF(x, y, barWidth, h);
                    FillRoundedRect(g, brush, rect, 1.5f);
                }
            }
        }

        private static void FillRoundedRect(Graphics g, Brush brush, RectangleF rect, float radius)
        {
            using (var path = new GraphicsPath())
            {
                float d = radius * 2;
                path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                g.FillPath(brush, path);
            }
        }

        private static void DrawDisconnected(Graphics g, int size, bool darkTheme)
        {
            Color c = Color.FromArgb(220, 220, 80, 80);
            using (var pen = new Pen(c, 2f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                g.DrawLine(pen, 21, 7, 27, 13);
                g.DrawLine(pen, 27, 7, 21, 13);
            }
        }

        private static Color Lighten(Color color, float amount)
        {
            amount = Math.Max(0f, Math.Min(1f, amount));
            int r = color.R + (int)((255 - color.R) * amount);
            int g = color.G + (int)((255 - color.G) * amount);
            int b = color.B + (int)((255 - color.B) * amount);
            return Color.FromArgb(color.A, Math.Min(255, r), Math.Min(255, g), Math.Min(255, b));
        }
    }
}
