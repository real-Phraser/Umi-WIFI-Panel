using System;
using System.Windows.Forms;
using Microsoft.Win32;

namespace WifiActivityIndicator
{
    public static class Startup
    {
        private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string ValueName = "UmiWifiPanel";
        private const string LegacyValueName = "WifiActivityIndicator";

        public static void Apply(bool enabled)
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(RunKey, true))
                {
                    if (key == null) return;
                    if (key.GetValue(LegacyValueName) != null)
                        key.DeleteValue(LegacyValueName, false);

                    if (enabled)
                    {
                        string exe = Application.ExecutablePath;
                        key.SetValue(ValueName, "\"" + exe + "\"");
                    }
                    else
                    {
                        if (key.GetValue(ValueName) != null)
                            key.DeleteValue(ValueName, false);
                    }
                }
            }
            catch
            {
                // Startup registration is best-effort; app should still work.
            }
        }

        public static bool IsEnabled()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(RunKey, false))
                {
                    if (key == null) return false;
                    return key.GetValue(ValueName) != null || key.GetValue(LegacyValueName) != null;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
