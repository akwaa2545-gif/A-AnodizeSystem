using System;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using AxDATABUILDERAXLibLB;

namespace Anodize.Startup
{
    public static class OfflineStartup
    {
        public static string GetLogRoot()
        {
            string path = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "A-AnodizeSystem", "Data");
            System.IO.Directory.CreateDirectory(path);
            return path + System.IO.Path.DirectorySeparatorChar;
        }

        private static readonly ConditionalWeakTable<Form, object> OfflineForms =
            new ConditionalWeakTable<Form, object>();

        // Called on the existing STA UI thread, in place of the original Connect call.
        public static void Connect(AxDBCommManager communication, Form form)
        {
            if (communication == null) throw new ArgumentNullException("communication");
            communication.ConnectionFailed += delegate(object sender, PlcFailureEventArgs args)
            {
                Fail(form, args.Error);
            };
            Run(form, communication.Connect, communication.Disconnect);
        }

        public static void Fail(Form form, Exception error)
        {
            if (form == null || form.IsDisposed) return;
            if (form.InvokeRequired)
            {
                form.BeginInvoke(new Action(delegate { Fail(form, error); }));
                return;
            }
            if (IsOffline(form)) return;
            OfflineForms.GetValue(form, delegate { return new object(); });
            StopTimers(form);
            DisconnectControls(form);
            // A QR dialog has its own connection. Stop both forms after any failure
            // so partial recipes cannot continue on another session.
            foreach (Form other in Application.OpenForms)
            {
                if (other != form && (other.GetType().Name == "Form1" || other.GetType().Name == "Form2"))
                    Fail(other, error);
            }
            ShowOffline(form, error == null ? "PLC connection lost." : error.Message);
        }

        private static void DisconnectControls(Control parent)
        {
            AxDBCommManager communication = parent as AxDBCommManager;
            if (communication != null) communication.Disconnect();
            foreach (Control child in parent.Controls) DisconnectControls(child);
        }

        public static bool IsOffline(Form form)
        {
            object state;
            return form != null && OfflineForms.TryGetValue(form, out state);
        }

        public static void Run(Form form, Action connect, Action disconnect)
        {
            if (form == null) throw new ArgumentNullException("form");
            if (connect == null) throw new ArgumentNullException("connect");
            if (disconnect == null) throw new ArgumentNullException("disconnect");
            try
            {
                connect();
            }
            catch (COMException error)
            {
                // Set the guard before cleanup in case the ActiveX control raises a callback.
                OfflineForms.GetValue(form, delegate { return new object(); });
                StopTimers(form);
                string detail = error.Message + " (0x" + error.ErrorCode.ToString("X8") + ")";
                try { disconnect(); }
                catch (COMException cleanupError)
                {
                    detail += " / Disconnect: " + cleanupError.Message;
                }
                ShowOffline(form, detail);
            }
        }

        private static void StopTimers(Form form)
        {
            for (Type type = form.GetType(); type != null && type != typeof(Form); type = type.BaseType)
            {
                foreach (FieldInfo field in type.GetFields(BindingFlags.Instance |
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                {
                    Timer timer = field.GetValue(form) as Timer;
                    if (timer != null) timer.Stop();
                }
            }
        }

        private static void ShowOffline(Form form, string detail)
        {
            if (form.Controls.Find("OfflineStatus", true).Length != 0) return;
            string title = form.Text.Trim();
            form.Text = (title.Length == 0 ? "A-Anodize System" : title) + " - OFFLINE (PLC disconnected)";
            foreach (Control button in form.Controls.Find("Button2", true)) button.Enabled = false;
            if (form.GetType().Name == "Form2") DisableEntry(form);
            foreach (Control mode in form.Controls.Find("LabelMachineMode", true)) mode.Text = "OFFLINE";
            for (int index = 1; index <= 6; index++)
            {
                foreach (Control status in form.Controls.Find("TextBoxStatus" + index, true))
                {
                    status.Text = "OFFLINE";
                    status.BackColor = Color.LemonChiffon;
                    status.ForeColor = Color.Black;
                }
            }
            Label banner = new Label
            {
                Name = "OfflineStatus",
                Text = "OFFLINE - PLC disconnected. QR and machine operations are disabled. Restart to reconnect."
                    + Environment.NewLine + detail,
                AutoSize = false,
                Dock = DockStyle.Bottom,
                Height = Math.Max(48, form.Font.Height * 3 + 8),
                Padding = new Padding(8, 4, 8, 4),
                BackColor = Color.LemonChiffon,
                ForeColor = Color.Black,
                AccessibleName = "PLC connection status",
                UseMnemonic = false
            };
            // Reserve a footer row rather than covering the existing Settings / QR buttons.
            form.ClientSize = new Size(form.ClientSize.Width, form.ClientSize.Height + banner.Height);
            form.Controls.Add(banner);
            banner.BringToFront();
            ClearWaitCursor(form);
        }

        private static void ClearWaitCursor(Control control)
        {
            control.UseWaitCursor = false;
            foreach (Control child in control.Controls) ClearWaitCursor(child);
        }

        private static void DisableEntry(Control control)
        {
            foreach (Control child in control.Controls)
            {
                if (child is TextBoxBase || child is Button) child.Enabled = false;
                DisableEntry(child);
            }
        }
    }
}
