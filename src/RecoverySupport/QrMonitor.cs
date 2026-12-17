using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Anodize.Startup
{
    // Both forms run on the same UI thread. Never keep the dashboard or a closed scanner alive.
    public static class QrMonitor
    {
        [ThreadStatic] private static WeakReference dashboard;

        public static void AttachMain(Form main)
        {
            if (!Available(main)) return;
            try
            {
                dashboard = new WeakReference(main);
                if (main.Controls.ContainsKey("QrDetailsButton")) return;
                Control scan = main.Controls["Button2"];
                Control mode = main.Controls["LabelMachineMode"];
                if (scan == null || mode == null) return;
                int gap = Math.Max(5, scan.Height / 5);
                int left = scan.Right + gap;
                int width = Math.Max(scan.Width * 2 / 3, main.Font.Height * 6);
                int lines = Math.Max(scan.Height, main.Font.Height * 2);
                int x = left + width + gap;
                int remaining = mode.Left - x - gap;
                if (remaining <= 0) return;
                var view = new Button {
                    Name = "QrDetailsButton", Text = "View QR", Enabled = false,
                    Bounds = new Rectangle(left, scan.Top, width, scan.Height), UseVisualStyleBackColor = true
                };
                view.Click += OpenDetails;
                var raw = Caption("QrLastRaw", x, scan.Top, remaining, lines);
                main.Controls.AddRange(new Control[] { view, raw });
            }
            catch (Exception error) { Warn(error); }
        }

        public static void AttachScanner(Form scanner)
        {
            if (!Available(scanner)) return;
            try
            {
                if (scanner.Controls.ContainsKey("QrPreview"))
                {
                    scanner.Controls["QrPreview"].Text = "";
                    var prior = scanner.Controls["QrPreviewStatus"];
                    prior.Tag = null;
                    prior.ForeColor = SystemColors.ControlText;
                    prior.Text = "QR input";
                    return;
                }
                Control prompt = scanner.Controls["LabelForm2Ms"];
                if (prompt == null) return;
                int margin = Math.Max(8, scanner.Font.Height);
                int width = scanner.ClientSize.Width - 2 * margin;
                var status = Caption("QrPreviewStatus", margin, margin, width, scanner.Font.Height * 2);
                status.Text = "QR input";
                var preview = Caption("QrPreview", margin, status.Bottom, width, prompt.Top - status.Bottom - margin);
                preview.TextAlign = ContentAlignment.TopLeft;
                preview.BorderStyle = BorderStyle.FixedSingle;
                preview.Padding = new Padding(margin / 2);
                preview.BackColor = SystemColors.Window;
                status.Anchor = preview.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
                scanner.Controls.AddRange(new Control[] { status, preview });
            }
            catch (Exception error) { Warn(error); }
        }

        public static void Preview(Form scanner, string raw)
        {
            if (!Available(scanner)) return;
            try
            {
                Control preview = scanner.Controls["QrPreview"];
                if (preview == null) return;
                string text = raw ?? "";
                preview.Text = Visible(text);
                Control status = scanner.Controls["QrPreviewStatus"];
                status.Tag = null;
                status.ForeColor = SystemColors.ControlText;
                status.Text = "Scanning   |   " + Fields(text);
            }
            catch (Exception error) { Warn(error); }
        }

        public static void Publish(Form scanner, string raw, string status, bool problem, string logDirectory)
        {
            PublishScan(scanner, raw, status, problem, logDirectory, new QrTransfer[0]);
        }

        internal static void PublishScan(Form scanner, string raw, string status, bool problem, string logDirectory,
            QrTransfer[] transfers)
        {
            try
            {
                string text = raw ?? "";
                string summary = Fields(text) + "   |   " + Visible(status ?? "");
                Color color = problem ? Color.Firebrick : SystemColors.ControlText;
                string visible = Visible(text);
                var result = new Result(visible, summary, color, logDirectory, transfers);
                if (Available(scanner) && scanner.Controls.ContainsKey("QrPreview"))
                {
                    scanner.Controls["QrPreview"].Text = visible;
                    scanner.Controls["QrPreviewStatus"].Tag = result;
                    scanner.Controls["QrPreviewStatus"].Text = summary;
                    scanner.Controls["QrPreviewStatus"].ForeColor = color;
                }
                var main = dashboard == null ? null : dashboard.Target as Form;
                if (!Available(main)) return;
                var button = main.Controls["QrDetailsButton"] as Button;
                if (button == null) return;
                main.Controls["QrLastRaw"].Text = visible;
                button.Tag = result;
                button.Enabled = true;
            }
            catch (Exception error) { Warn(error); }
        }

        private static Label Caption(string name, int x, int y, int width, int height)
        {
            return new Label {
                Name = name, Bounds = new Rectangle(x, y, width, height),
                AutoSize = false, AutoEllipsis = true, UseMnemonic = false, TabStop = false,
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private static string Fields(string text)
        {
            int count = text.Length == 0 ? 0 : 1;
            foreach (char c in text) if (c == ',') count++;
            return count.ToString(Invariant) + (count == 1 ? " field" : " fields");
        }

        // Show invalid bytes and direction controls literally rather than truncating or reordering a scan.
        private static string Visible(string text)
        {
            StringBuilder output = null;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (Char.IsControl(c) || Char.GetUnicodeCategory(c) == UnicodeCategory.Format ||
                    c == '\u2028' || c == '\u2029')
                {
                    if (output == null) output = new StringBuilder(text.Substring(0, i));
                    output.Append("\\u").Append(((int)c).ToString("X4", CultureInfo.InvariantCulture));
                }
                else if (output != null) output.Append(c);
            }
            return output == null ? text : output.ToString();
        }

        private sealed class Result
        {
            internal readonly string Text, Summary, Directory;
            internal readonly Color Color;
            internal readonly DateTime Time;
            internal readonly QrTransfer[] Transfers;

            internal Result(string text, string summary, Color color, string directory, QrTransfer[] transfers,
                DateTime? time = null)
            {
                Text = text;
                Summary = summary;
                Color = color;
                Directory = directory;
                Time = time ?? DateTime.Now;
                Transfers = transfers;
            }
        }

        private static void OpenDetails(object sender, EventArgs args)
        {
            try
            {
                var button = (Button)sender;
                using (Form dialog = BuildDetails((Result)button.Tag))
                    dialog.ShowDialog(button.FindForm());
            }
            catch (Exception error) { Warn(error); }
        }

        // Use the same read-only details dialog in the standalone loopback simulator.
        public static Form CreateDetails(string raw, string summary, bool problem, string directory, DateTime time, object scan)
        {
            return BuildDetails(scan as Result ?? new Result(Visible(raw ?? ""), Visible(summary ?? ""),
                problem ? Color.Firebrick : SystemColors.ControlText, directory, new QrTransfer[0], time));
        }

        private static Form BuildDetails(Result result)
        {
            var dialog = new Form {
                Text = "Last QR scan   |   " + result.Time.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                Name = "QrDetails", StartPosition = FormStartPosition.CenterParent, ShowInTaskbar = false,
                ClientSize = new Size(810, 626), MinimumSize = new Size(705, 595),
                BackColor = Color.FromArgb(242, 246, 249), ForeColor = Color.FromArgb(27, 46, 66),
                Font = new Font("Segoe UI", 10)
            };
            var title = Caption("QrTitle", 0, 0, 810, 46);
            title.Text = "    Last QR scan      /      " + result.Time.ToString("yyyy-MM-dd     HH:mm:ss", CultureInfo.InvariantCulture);
            title.BackColor = Color.FromArgb(27, 46, 66);
            title.ForeColor = Color.White;
            title.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            title.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
            var status = Caption("QrDetailsStatus", 18, 55, 774, 36);
            status.Padding = new Padding(9, 0, 9, 0);
            status.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            status.BackColor = result.Color == Color.Firebrick ? Color.FromArgb(255, 232, 216) : Color.FromArgb(217, 241, 235);
            status.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            status.Text = result.Summary;
            status.ForeColor = result.Color == Color.Firebrick ? Color.FromArgb(147, 56, 18) : Color.FromArgb(0, 103, 88);
            var input = Caption("QrTextTitle", 18, 94, 774, 26);
            input.Text = "Scanned QR code";
            var text = new TextBox {
                Name = "QrFullText", AccessibleName = "Scanned QR code", ReadOnly = true, Multiline = true,
                ScrollBars = ScrollBars.Vertical, BackColor = SystemColors.Window,
                Bounds = new Rectangle(18, 120, 774, 66), Text = result.Text, ForeColor = dialog.ForeColor,
                Font = new Font("Consolas", 10.5f), BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            var table = FieldTable(result.Text);
            dialog.Shown += delegate { text.Select(0, 0); };
            var copy = DetailButton("QrCopy", "Copy QR", 18);
            copy.Enabled = result.Text.Length > 0;
            copy.Click += delegate {
                try { Clipboard.SetText(result.Text); copy.Text = "Copied"; }
                catch (Exception error) { Warn(error); copy.Text = "Copy failed"; }
            };
            var logs = DetailButton("QrOpenLogs", "Open logs", 138);
            logs.Enabled = !String.IsNullOrEmpty(result.Directory);
            logs.Click += delegate {
                try
                {
                    if (!Directory.Exists(result.Directory)) { logs.Text = "No log folder"; return; }
                    using (Process.Start(new ProcessStartInfo(result.Directory) { UseShellExecute = true })) { }
                }
                catch (Exception error) { Warn(error); logs.Text = "Cannot open"; }
            };
            var close = DetailButton("QrClose", "Close", 682);
            close.BackColor = Color.FromArgb(0, 103, 88);
            close.FlatStyle = FlatStyle.Flat;
            close.FlatAppearance.BorderSize = 0;
            close.ForeColor = Color.White;
            close.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            close.DialogResult = DialogResult.Cancel;
            dialog.CancelButton = close;
            dialog.Controls.AddRange(new Control[] { title, status, input, text, table, copy, logs, close });
            QrTransferView.Attach(dialog, table, result.Transfers);
            dialog.Disposed += delegate {
                title.Font.Dispose();
                status.Font.Dispose();
                text.Font.Dispose();
                dialog.Font.Dispose();
            };
            return dialog;
        }

        private static ListView FieldTable(string raw)
        {
            var table = new ListView {
                Name = "QrFields", AccessibleName = "Scanned fields and configured addresses",
                View = View.Details, FullRowSelect = true, MultiSelect = false, HideSelection = false,
                HeaderStyle = ColumnHeaderStyle.Nonclickable, Bounds = new Rectangle(18, 197, 774, 196),
                BorderStyle = BorderStyle.FixedSingle, ForeColor = Color.FromArgb(27, 46, 66),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            table.Columns.Add("Field", 75);
            table.Columns.Add("Scanned value", 400);
            table.Columns.Add("Mapped address", 162);
            table.Columns.Add("Type", 108);
            string[] fields = raw.Length == 0 ? new string[0] : raw.Split(',');
            for (int i = 0; i < fields.Length; i++)
            {
                int field = i + 1;
                string address = Address(field);
                string type = address == "-" ? "Unused" : WordCount(field) == 11 ? "Text" : "Number";
#if KEEP_TIME
                if (WordCount(field) == 2) type = "Float";
#endif
                var row = new ListViewItem(new[] { field.ToString(Invariant), fields[i] == "" ? "(empty)" : fields[i], address, type });
                if (field % 2 == 0) row.BackColor = Color.FromArgb(242, 246, 249);
                table.Items.Add(row);
            }
            table.Resize += delegate {
                // Windows can send a final resize after the native column collection is cleared.
                if (table.Disposing || table.IsDisposed || table.Columns.Count < 2) return;
                int width = Math.Max(190, table.ClientSize.Width - 350);
                if (table.Columns[1].Width != width) table.Columns[1].Width = width;
            };
            return table;
        }

        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
        // Each row mirrors one scanner field. Unmapped inputs remain visible in the table.
        private static readonly int[,] Ranges = {
            {10,11}, {30,11}, {50,11}, {130,11}, {70,11}, {100,11},
            {160,2}, {162,2}, {0,0}, {170,2}, {172,2}, {0,0},
            {200,2}, {202,2}, {204,2}, {206,2}, {208,2}, {210,2}, {212,2}, {214,2},
            {216,2}, {218,2}, {220,2}, {222,2}, {224,2}, {226,2}, {228,2},
#if KEEP_TIME
            {230,2}
#else
            {230,11}
#endif
        };

        // Configured ranges stay separate from observed transfers.
        internal static int FirstWord(int field)
        {
            return field < 1 || field > Ranges.GetLength(0) ? 0 : Ranges[field - 1, 0];
        }

        internal static int WordCount(int field)
        {
            return field < 1 || field > Ranges.GetLength(0) ? 0 : Ranges[field - 1, 1];
        }

        private static string Address(int field)
        {
            int start = FirstWord(field);
            if (start == 0) return "-";
            int end = start + WordCount(field) - 1;
            return "E" + start.ToString(Invariant) + "-E" + end.ToString(Invariant);
        }

        private static Button DetailButton(string name, string text, int x)
        {
            return new Button {
                Name = name, Text = text, Bounds = new Rectangle(x, 576, 110, 35), BackColor = Color.White,
                Anchor = AnchorStyles.Left | AnchorStyles.Bottom, UseVisualStyleBackColor = true
            };
        }

        private static bool Available(Form form)
        {
            return form != null && !form.IsDisposed && !form.Disposing && !form.InvokeRequired;
        }

        private static void Warn(Exception error)
        {
            Trace.TraceWarning("QR display unavailable: " + error.GetType().Name);
        }
    }
}
