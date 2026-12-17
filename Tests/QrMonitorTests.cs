using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using Anodize.Startup;

// Use the managed installer payload's real form layouts. Never show a form or call its Load handler.
internal static class QrMonitorTests
{
    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            Exception uiError = null;
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += delegate(object sender, System.Threading.ThreadExceptionEventArgs error)
            {
                if (uiError == null) uiError = error.Exception;
            };
            if (args.Length != 1) throw new ArgumentException("Supply the Library-free application directory.");
            string root = Path.GetFullPath(args[0]);
            Environment.SetEnvironmentVariable("ANODIZE_PLC_MODE", "Offline");
            AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs request)
            {
                string path = Path.Combine(root, new AssemblyName(request.Name).Name + ".dll");
                return File.Exists(path) ? Assembly.LoadFrom(path) : null;
            };
            Assembly app = Assembly.LoadFrom(Path.Combine(root, "WindowsApp1.exe"));
            using (var main = (Form)Activator.CreateInstance(app.GetType("WindowsApp1.Form1", true)))
            using (var scanner = (Form)Activator.CreateInstance(app.GetType("WindowsApp1.Form2", true)))
            {
                int original = main.Controls.Count;
                QrMonitor.AttachMain(main);
                QrMonitor.AttachMain(main);
                QrMonitor.AttachScanner(scanner);
                QrMonitor.AttachScanner(scanner);
                Check(main.Controls.Find("QrSummary", true).Length == 0, "Dashboard still shows diagnostic summary");
                Check(main.Controls.Count == original + 2, "Expected only View QR and the QR text");
                Button button = (Button)One(main, "QrDetailsButton");
                Label last = (Label)One(main, "QrLastRaw");
                Check(!button.Enabled && button.Text == "View QR", "View QR must wait for a scan");
                Check(last.Top == button.Top && last.Left >= button.Right && last.Height >= last.Font.Height * 2,
                    "Dashboard should use both lines for QR text");
                Check(!last.TabStop && !last.UseMnemonic && last.AutoEllipsis && !last.AutoSize,
                    "QR label must display literal text within its bounds");
                Control preview = One(scanner, "QrPreview");
                Control prompt = One(scanner, "LabelForm2Ms");
                Check(preview is Label && !preview.TabStop && !((Label)preview).UseMnemonic, "Preview can intercept input");
                Check(preview.Bottom <= prompt.Top, "Preview covers scanner prompt");
                Check(One(scanner, "QrPreviewStatus").Bottom <= preview.Top, "Preview status overlaps input");
                foreach (string name in new[] { "QrDetailsButton", "QrLastRaw" })
                {
                    Control control = One(main, name);
                    Check(control.Left >= One(main, "Button2").Right && control.Right <= One(main, "LabelMachineMode").Left,
                        name + " covers machine controls");
                    Check(control.Bottom <= main.ClientSize.Height, name + " clipped");
                }
                string[] fields = new string[42];
                fields[0] = "PSL&B2";
                fields[27] = "xx";
                string raw = String.Join(",", fields);
                QrMonitor.Preview(scanner, raw);
                Check(preview.Text == raw, "Live preview lost QR");
                CheckHeader(One(scanner, "QrPreviewStatus"), 42, "Scanning");
                QrMonitor.Publish(scanner, raw, "Readback mismatch", true, Path.GetTempPath());
                Check(last.Text == raw && button.Enabled, "Dashboard must show only the scan and enable View QR");
                Color failure;
                using (Form dialog = Details(button))
                {
                    Control status = One(dialog, "QrDetailsStatus");
                    CheckHeader(status, 42, "Readback mismatch");
                    failure = status.ForeColor;
                }
                CheckHeader(One(scanner, "QrPreviewStatus"), 42, "Readback mismatch");
                CheckAddressSelection(scanner, button, raw);
                QrMonitor.AttachScanner(scanner);
                Check(preview.Text == "" && One(scanner, "QrPreviewStatus").Text == "QR input" &&
                    One(scanner, "QrPreviewStatus").Tag == null && last.Text == raw && button.Enabled,
                    "Reopening the scanner must reset its own preview and preserve the dashboard result");
                QrMonitor.Preview(scanner, "bad\u0000\t\n\u202e");
                Check(preview.Text.IndexOf('\u0000') < 0 && preview.Text.IndexOf('\n') < 0 && preview.Text.IndexOf('\u202e') < 0,
                    "Control characters displayed literally");
                QrMonitor.Publish(scanner, "x", "Rejected", true, null);
                Check(last.Text == "x", "Rejected scan retained old dashboard data or displayed diagnostics");
                using (Form dialog = Details(button))
                    Check(One(dialog, "QrDetailsStatus").Text.Contains("Rejected"), "View QR lost rejection");
                QrMonitor.Publish(scanner, "PSL,B2", "Scan blocked", true, null);
                Check(last.Text == "PSL,B2", "Blocked scan must show only the scanned input");
                using (Form dialog = Details(button))
                    CheckHeader(One(dialog, "QrDetailsStatus"), 2, "Scan blocked");
                fields[27] = "";
                raw = String.Join(",", fields);
                QrMonitor.Publish(scanner, raw, "Scan complete", false, Path.GetTempPath());
                Check(last.Text == raw, "Blank field changed the displayed QR text");
                using (Form dialog = Details(button))
                {
                    Control status = One(dialog, "QrDetailsStatus");
                    CheckHeader(status, 42, "Scan complete");
                    Check(status.ForeColor != failure && ((ListView)One(dialog, "QrFields")).Items[27].SubItems[1].Text == "(empty)",
                        "View QR did not update blank field or status");
                }
                CheckLargerScans(scanner, button);
                fields[0] = new string('A', 1024);
#if KEEP_TIME
                fields[27] = "10.00";
#else
                fields[27] = "xx";
#endif
                raw = String.Join(",", fields);
                QrMonitor.Publish(scanner, raw, "Scan complete", false, Path.GetTempPath());
                scanner.Dispose();
                Check(last.Text == raw, "Raw scan lost after scanner closed");
                using (Form dialog = Details(button))
                {
                    CheckHeader(One(dialog, "QrDetailsStatus"), 42, "Scan complete");
                    TextBox text = (TextBox)One(dialog, "QrFullText");
                    Check(text.ReadOnly && text.Multiline && text.Text == raw, "Full QR missing from details");
                    var table = (ListView)One(dialog, "QrFields");
#if KEEP_TIME
                    Check(table.Items.Count == 42 && table.Items[27].SubItems[1].Text == "10.00" &&
                        table.Items[27].SubItems[2].Text == "E230-E231" &&
                        table.Items[27].SubItems[3].Text == "Float", "Keep Time mapping missing from details");
#else
                    Check(table.Items.Count == 42 && table.Items[27].SubItems[1].Text == "xx" &&
                        table.Items[27].SubItems[2].Text == "E230-E240", "Field 28 mapping missing from details");
#endif
                    Check(table.Items[26].SubItems[2].Text == "E228-E229" && table.Items[28].SubItems[2].Text == "-",
                        "Incorrect neighboring field addresses");
                    Check(table.Items[27].BackColor == table.Items[25].BackColor &&
                        table.Items[27].ForeColor == table.Items[25].ForeColor, "Field 28 still has a fixed highlight");
                    Check(One(dialog, "QrOpenLogs").Enabled && One(dialog, "QrCopy").Enabled, "Missing log or copy access");
                }
                main.Dispose();
                QrMonitor.Preview(scanner, null);
                QrMonitor.Publish(scanner, null, null, false, null);
                QrMonitor.AttachMain(null);
                QrMonitor.AttachScanner(null);
            }
            if (uiError != null) throw new InvalidOperationException("Unhandled UI event", uiError);
            Console.WriteLine("PASS: QR-only dashboard, preview, blocked and rejected scans, blank field, View QR status, mapping and lifetime. Offline only.");
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }

    private static void CheckHeader(Control header, int count, string outcome)
    {
        string text = header.Text;
        Check(text.Contains(count + " fields") && text.Contains(outcome), "Missing count or scan outcome: " + text);
        Check(!text.Contains("Field 28") && !text.Contains("E230") && !text.Contains("xx"),
            "Header still includes fixed field details: " + text);
    }

    // Displaying a larger scan must not imply that the PLC accepts extra fields.
    private static void CheckLargerScans(Form scanner, Button button)
    {
        foreach (int count in new[] { 43, 64 })
        {
            var fields = new string[count];
            fields[27] = "xx";
            fields[count - 1] = "LAST";
            string raw = String.Join(",", fields);
            QrMonitor.Preview(scanner, raw);
            CheckHeader(One(scanner, "QrPreviewStatus"), count, "Scanning");
            string outcome = count == 43 ? "Scan complete" : "Wrong field count";
            QrMonitor.Publish(scanner, raw, outcome, count != 43, null);
            using (Form dialog = Details(button))
            {
                CheckHeader(One(dialog, "QrDetailsStatus"), count, outcome);
                var table = (ListView)One(dialog, "QrFields");
                Check(table.Items.Count == count && table.Items[count - 1].SubItems[1].Text == "LAST",
                    "View QR truncated an additional field");
            }
        }
    }

    // Exercise the shipped helper without invoking the PLC driver or relying on a log file.
    private static void CheckAddressSelection(Form scanner, Button button, string raw)
    {
        Type transfer = typeof(QrMonitor).Assembly.GetType("Anodize.Startup.QrTransfer", true);
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        var snapshots = Array.CreateInstance(transfer, 3);
        snapshots.SetValue(Activator.CreateInstance(transfer, flags, null, new object[] {
            "E10", "WRITE E10 words=11", null, null, "Driver returned", false }, null), 0);
        snapshots.SetValue(Activator.CreateInstance(transfer, flags, null, new object[] {
            "E170", "WRITE E170 value=0", "WR EM170.U 0", "OK", "Driver returned", false }, null), 1);
        snapshots.SetValue(Activator.CreateInstance(transfer, flags, null, new object[] {
            "E171", "WRITE E171 value=17096", "WR EM171.U 17096", null, "Failed   |   Timeout", true }, null), 2);
        var publish = typeof(QrMonitor).GetMethod("PublishScan", BindingFlags.Static | BindingFlags.NonPublic);
        publish.Invoke(null, new object[] { scanner, raw, "LOG FAILED", true, null, snapshots });
        using (Form dialog = Details(button))
        {
            var fields = (ListView)One(dialog, "QrFields");
            var selector = (ComboBox)One(dialog, "QrAddress");
            var output = (TextBox)One(dialog, "QrTransfer");
            var status = One(dialog, "QrTransferStatus");
            Check(!One(dialog, "QrOpenLogs").Enabled && output.ReadOnly, "Missing log must leave transfer view usable");
            selector.SelectedIndex = selector.FindString("E170-E171");
            Check(selector.Text.StartsWith("E170-E171") && output.Text.Contains("RX  OK") &&
                output.Text.Contains("RX  (no reply)") && status.Text.Contains("Failed"), "Timeout hid a partial pair");
            IntPtr handle = fields.Handle;
            fields.Items[0].Selected = true;
            Check(selector.Text.StartsWith("E10-E20") && output.Text.Contains("WRITE E10") &&
                !output.Text.Contains("RX  OK") && status.Text.Contains("No readback"), "Driver result implies verification");
            fields.Items[8].Selected = true;
            Check(status.Text == "No transfer" && !output.Text.Contains("WRITE"), "Unused field retained a previous call");
            selector.SelectedIndex = 0;
            Check(output.Text.Contains("WRITE E10") && output.Text.Contains("EM171.U"), "All addresses missed a driver call");
            fields.Width += 55;
            Check(fields.Columns[1].Width == Math.Max(190, fields.ClientSize.Width - 350), "QR column did not resize");
            fields.Columns.Clear();
            fields.Width -= 55;
        }
    }

    private static Form Details(Button button)
    {
        MethodInfo build = typeof(QrMonitor).GetMethod("BuildDetails", BindingFlags.NonPublic | BindingFlags.Static);
        var dialog = (Form)build.Invoke(null, new[] { button.Tag });
        var fields = (ListView)One(dialog, "QrFields");
        Check(One(dialog, "QrAddress").Text == "All addresses" && fields.SelectedIndices.Count == 0,
            "View QR must start with all addresses and no preselected field");
        return dialog;
    }

    private static Control One(Control parent, string name)
    {
        Control[] controls = parent.Controls.Find(name, true);
        Check(controls.Length == 1, "Missing or duplicate " + name);
        return controls[0];
    }

    private static void Check(bool value, string message)
    {
        if (!value) throw new InvalidOperationException(message);
    }
}
