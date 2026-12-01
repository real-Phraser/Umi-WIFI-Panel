using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace WifiActivityIndicator
{
    internal static class Program
    {
        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        [STAThread]
        private static void Main()
        {
            bool createdNew;
            using (var mutex = new Mutex(true, "UmiWifiPanel_SingleInstanceMutex", out createdNew))
            {
                if (!createdNew)
                {
                    return;
                }

                try { SetProcessDPIAware(); } catch { }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                try
                {
                    Application.Run(new TrayApp());
                }
                catch
                {
                    // Avoid crashing silently with no message in background app; best effort.
                }
            }
        }
    }
}
