using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

namespace WifiActivityIndicator
{
    internal static class AppFonts
    {
        private static readonly PrivateFontCollection Collection = new PrivateFontCollection();
        private static readonly List<IntPtr> FontBuffers = new List<IntPtr>();
        private static readonly FontFamily Family;

        static AppFonts()
        {
            AddEmbeddedFont("UmiWifiPanel.Rubik-Regular.ttf");
            AddEmbeddedFont("UmiWifiPanel.Rubik-Bold.ttf");

            if (Collection.Families.Length == 0)
                throw new InvalidOperationException("Embedded Rubik fonts could not be loaded.");

            Family = Collection.Families[0];
        }

        private static void AddEmbeddedFont(string resourceName)
        {
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
            {
                if (stream == null)
                    throw new InvalidOperationException("Missing embedded font: " + resourceName);

                byte[] bytes = new byte[(int)stream.Length];
                int offset = 0;
                while (offset < bytes.Length)
                {
                    int read = stream.Read(bytes, offset, bytes.Length - offset);
                    if (read <= 0) throw new EndOfStreamException();
                    offset += read;
                }

                IntPtr memory = Marshal.AllocHGlobal(bytes.Length);
                Marshal.Copy(bytes, 0, memory, bytes.Length);
                FontBuffers.Add(memory); // Keep the native font data alive for the collection.
                Collection.AddMemoryFont(memory, bytes.Length);
            }
        }

        public static Font Create(float size, FontStyle style)
        {
            FontStyle supported = (style & FontStyle.Bold) == FontStyle.Bold
                ? FontStyle.Bold : FontStyle.Regular;
            return new Font(Family, size, supported, GraphicsUnit.Point);
        }
    }
}
