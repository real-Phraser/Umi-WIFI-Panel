using System;
using System.Drawing;
using System.Windows.Forms;

namespace WifiActivityIndicator
{
    public sealed class TrayApp : ApplicationContext
    {
        private readonly NotifyIcon _notify;
        private readonly Timer _timer;
        private readonly Timer _iconHoverTimer;
        private readonly NetworkMonitor _monitor;
        private readonly HoverPopup _popup;
        private readonly ContextMenuStrip _menu;
        private readonly ToolStripMenuItem _startupItem;
        private readonly ToolStripMenuItem _ethernetItem;
        private AppSettings _settings;
        private NetworkSnapshot _snapshot;
        private IconRenderer.IconHandle _iconHandle;
        private string _lastIconKey;
        private Point _lastIconHoverPoint;
        private bool _darkTheme;
        private bool _disposed;

        public TrayApp()
        {
            _settings = AppSettings.Load();
            _monitor = new NetworkMonitor();
            _snapshot = new NetworkSnapshot();
            _darkTheme = Theme.IsDarkTheme();

            _popup = new HoverPopup();
            _popup.ApplyTheme(_darkTheme);

            _menu = new ContextMenuStrip();
            _menu.Font = AppFonts.Create(9f, FontStyle.Regular);
            var settingsItem = new ToolStripMenuItem("Settings...", null, (s, e) => OpenSettings());
            _startupItem = new ToolStripMenuItem("Start with Windows", null, (s, e) => ToggleStartup()) { Checked = _settings.StartWithWindows };
            _ethernetItem = new ToolStripMenuItem("Monitor Ethernet", null, (s, e) => ToggleEthernet()) { Checked = _settings.MonitorEthernet };
            var exitItem = new ToolStripMenuItem("Exit", null, (s, e) => ExitApp());
            _menu.Items.Add(settingsItem);
            _menu.Items.Add(new ToolStripSeparator());
            _menu.Items.Add(_startupItem);
            _menu.Items.Add(_ethernetItem);
            _menu.Items.Add(new ToolStripSeparator());
            _menu.Items.Add(exitItem);

            _notify = new NotifyIcon();
            _notify.Visible = true;
            _notify.Text = "Umi WIFI Panel";
            _notify.ContextMenuStrip = _menu;
            _notify.MouseMove += (s, e) => ShowPopupFromIcon();
            _notify.MouseClick += NotifyMouseClick;

            _iconHoverTimer = new Timer();
            _iconHoverTimer.Interval = 100;
            _iconHoverTimer.Tick += (s, e) => CheckIconHover();

            _timer = new Timer();
            _timer.Interval = Math.Max(250, _settings.UpdateIntervalMs);
            _timer.Tick += (s, e) => Tick();
            _timer.Start();

            // Apply startup setting in case exe moved.
            Startup.Apply(_settings.StartWithWindows);

            Tick();
        }

        private void Tick()
        {
            if (_disposed) return;
            try
            {
                _darkTheme = Theme.IsDarkTheme();
                _snapshot = _monitor.Update(_settings.MonitorEthernet);

                UpdateIconIfNeeded();

                if (_popup.Visible)
                {
                    _popup.ApplyTheme(_darkTheme);
                    _popup.UpdateData(_snapshot, _settings);
                }
            }
            catch
            {
                // Never let a timer tick crash the tray app.
            }
        }

        private void UpdateIconIfNeeded()
        {
            int level = IconRenderer.GetActivityLevel(_snapshot);
            string key = ( _snapshot.Connected ? "1" : "0") + "|" + level + "|" + (_darkTheme ? "d" : "l") + "|" + _settings.Style;
            if (string.Equals(key, _lastIconKey, StringComparison.Ordinal)) return;

            var newHandle = IconRenderer.CreateActivityIcon(_snapshot, _settings, _darkTheme);
            var old = _iconHandle;
            _iconHandle = newHandle;
            _notify.Icon = _iconHandle.Icon;
            _lastIconKey = key;
            if (old != null)
            {
                old.Dispose();
            }
        }

        private void ShowPopupFromIcon()
        {
            _lastIconHoverPoint = Cursor.Position;
            _popup.UpdateData(_snapshot, _settings);
            _popup.ApplyTheme(_darkTheme);
            _popup.ShowNearCursor();

            if (!_iconHoverTimer.Enabled) _iconHoverTimer.Start();
        }

        private void CheckIconHover()
        {
            if (_disposed || !_popup.Visible)
            {
                _iconHoverTimer.Stop();
                return;
            }

            // NotifyIcon does not expose its screen rectangle, so the last point
            // reported by MouseMove acts as the icon anchor. Allow for the icon's
            // full size plus a small margin before treating the cursor as gone.
            int radius = Math.Max(20, SystemInformation.SmallIconSize.Width + 8);
            Point cursor = Cursor.Position;
            int dx = cursor.X - _lastIconHoverPoint.X;
            int dy = cursor.Y - _lastIconHoverPoint.Y;
            if (dx * dx + dy * dy > radius * radius)
            {
                _iconHoverTimer.Stop();
                _popup.HidePopup();
            }
        }

        private void NotifyMouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ShowPopupFromIcon();
            }
        }

        private void OpenSettings()
        {
            using (var form = new SettingsForm(_settings, _darkTheme))
            {
                var result = form.ShowDialog();
                if (result == DialogResult.OK)
                {
                    _settings = form.Result;
                    _settings.Save();
                    _timer.Interval = Math.Max(250, _settings.UpdateIntervalMs);
                    _startupItem.Checked = _settings.StartWithWindows;
                    _ethernetItem.Checked = _settings.MonitorEthernet;
                    Startup.Apply(_settings.StartWithWindows);
                    Tick();
                }
            }
        }

        private void ToggleStartup()
        {
            _settings.StartWithWindows = !_settings.StartWithWindows;
            _startupItem.Checked = _settings.StartWithWindows;
            Startup.Apply(_settings.StartWithWindows);
            _settings.Save();
        }

        private void ToggleEthernet()
        {
            _settings.MonitorEthernet = !_settings.MonitorEthernet;
            _ethernetItem.Checked = _settings.MonitorEthernet;
            _settings.Save();
            Tick();
        }

        private void ExitApp()
        {
            if (_disposed) return;
            _disposed = true;
            _timer.Stop();
            _timer.Dispose();
            _iconHoverTimer.Stop();
            _iconHoverTimer.Dispose();
            _popup.HideImmediately();
            _popup.Dispose();
            _notify.Visible = false;
            _notify.Dispose();
            if (_iconHandle != null)
            {
                _iconHandle.Dispose();
                _iconHandle = null;
            }
            _menu.Dispose();
            ExitThread();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && !_disposed)
            {
                ExitApp();
            }
            base.Dispose(disposing);
        }
    }
}
