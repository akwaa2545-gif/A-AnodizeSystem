using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace Anodize.Branding
{
    // One shared icon for the UI thread; individual forms do not own it.
    internal static class AppLogo
    {
        private static readonly object Sync = new object();
        private static Icon icon;

        internal static void Apply(Form form)
        {
            lock (Sync)
            {
                if (icon == null)
                {
                    using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Anodize.AppIcon.ico"))
                    {
                        if (stream == null) throw new InvalidDataException("The application logo is missing.");
                        icon = new Icon(stream);
                    }
                    Application.ApplicationExit += Release;
                }
                form.Icon = icon;
            }
        }

        private static void Release(object sender, EventArgs args)
        {
            lock (Sync)
            {
                if (icon != null) { icon.Dispose(); icon = null; }
                Application.ApplicationExit -= Release;
            }
        }
    }
}
