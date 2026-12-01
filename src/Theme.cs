using System;
using Microsoft.Win32;

namespace WifiActivityIndicator
{
    public static class Theme
    {
        public static bool IsDarkTheme()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    if (key != null)
                    {
                        object v = key.GetValue("SystemUsesLightTheme");
                        if (v == null) v = key.GetValue("AppsUseLightTheme");
                        if (v is int)
                        {
                            return ((int)v) == 0;
                        }
                    }
                }
            }
            catch
            {
                // Default to dark - common for tray.
            }
            return true;
        }
    }
}
