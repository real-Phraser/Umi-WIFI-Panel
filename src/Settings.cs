using System;
using System.IO;
using System.Text;
using System.Globalization;

namespace WifiActivityIndicator
{
    public enum SpeedUnit
    {
        KBs,
        MBs
    }

    public enum IconStyle
    {
        Bars,
        Arcs
    }

    public sealed class AppSettings
    {
        public SpeedUnit Unit { get; set; }
        public bool StartWithWindows { get; set; }
        public int UpdateIntervalMs { get; set; }
        public IconStyle Style { get; set; }
        public bool MonitorEthernet { get; set; }

        public AppSettings()
        {
            Unit = SpeedUnit.MBs;
            StartWithWindows = false;
            UpdateIntervalMs = 1000;
            Style = IconStyle.Arcs;
            MonitorEthernet = false;
        }

        private static string SettingsDir
        {
            get
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "UmiWifiPanel");
            }
        }

        private static string LegacySettingsDir
        {
            get
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WifiActivityIndicator");
            }
        }

        private static string SettingsPath
        {
            get { return Path.Combine(SettingsDir, "settings.cfg"); }
        }

        private static string LegacySettingsPath
        {
            get { return Path.Combine(LegacySettingsDir, "settings.cfg"); }
        }

        public static AppSettings Load()
        {
            var s = new AppSettings();
            try
            {
                string path = File.Exists(SettingsPath) ? SettingsPath : (File.Exists(LegacySettingsPath) ? LegacySettingsPath : null);
                if (path == null) return s;
                foreach (var raw in File.ReadAllLines(path))
                {
                    var line = raw.Trim();
                    if (line.Length == 0 || line.StartsWith("#")) continue;
                    var idx = line.IndexOf('=');
                    if (idx <= 0) continue;
                    var key = line.Substring(0, idx).Trim();
                    var val = line.Substring(idx + 1).Trim();
                    switch (key)
                    {
                        case "Unit":
                            SpeedUnit u;
                            if (Enum.TryParse(val, true, out u)) s.Unit = u;
                            break;
                        case "StartWithWindows":
                            bool b;
                            if (bool.TryParse(val, out b)) s.StartWithWindows = b;
                            break;
                        case "UpdateIntervalMs":
                            int ms;
                            if (int.TryParse(val, out ms)) s.UpdateIntervalMs = Clamp(ms, 250, 5000);
                            break;
                        case "Style":
                            IconStyle st;
                            if (Enum.TryParse(val, true, out st)) s.Style = st;
                            break;
                        case "MonitorEthernet":
                            bool me;
                            if (bool.TryParse(val, out me)) s.MonitorEthernet = me;
                            break;
                    }
                }
            }
            catch
            {
                // Ignore corrupted settings and use defaults.
            }
            return s;
        }

        public void Save()
        {
            try
            {
                Directory.CreateDirectory(SettingsDir);
                var sb = new StringBuilder();
                sb.AppendLine("# Umi WIFI Panel settings");
                sb.AppendLine("Unit=" + Unit);
                sb.AppendLine("StartWithWindows=" + StartWithWindows.ToString(CultureInfo.InvariantCulture).ToLowerInvariant());
                sb.AppendLine("UpdateIntervalMs=" + UpdateIntervalMs.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("Style=" + Style);
                sb.AppendLine("MonitorEthernet=" + MonitorEthernet.ToString(CultureInfo.InvariantCulture).ToLowerInvariant());
                File.WriteAllText(SettingsPath, sb.ToString(), Encoding.UTF8);
            }
            catch
            {
                // Saving settings should never crash the app.
            }
        }

        private static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
