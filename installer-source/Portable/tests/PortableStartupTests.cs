using System;
using System.Windows.Forms;
using Anodize.Startup;

class PortableStartupTests
{
    [STAThread] static int Main()
    {
        using (var form = new Form())
        {
            form.Text = "Test";
            var settings = new Button { Name = "Button1" };
            var qr = new Button { Name = "Button2" };
            form.Controls.Add(settings); form.Controls.Add(qr);
            OfflineStartup.Fail(form, new Exception("Cable removed"));
            int height = form.Height;
            OfflineStartup.Fail(form, new Exception("Repeated failure"));
            if (!OfflineStartup.IsOffline(form) || qr.Enabled || !settings.Enabled ||
                form.Controls.Find("OfflineStatus", true).Length != 1 || form.Height != height)
                throw new Exception("Offline failure must be idempotent and keep settings available.");
        }
        Console.WriteLine("PASS: portable startup failure is idempotent.");
        return 0;
    }
}
