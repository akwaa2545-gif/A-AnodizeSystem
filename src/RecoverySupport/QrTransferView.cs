using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace Anodize.Startup
{
    // A snapshot of one driver operation. The viewer never retains a PLC connection.
    internal sealed class QrTransfer
    {
        internal readonly string Address, Request, Tx, Rx, Outcome;
        internal readonly bool Failed;

        internal QrTransfer(string address, string request, string tx, string rx, string outcome, bool failed)
        {
            Address = address;
            Request = request;
            Tx = tx;
            Rx = rx;
            Outcome = outcome;
            Failed = failed;
        }

        internal void AppendTo(StringBuilder text)
        {
            if (Tx == null)
            {
                text.Append("Call    ").AppendLine(Request);
#if LIBRARY_FREE
                text.AppendLine("        No recorded transmission");
#endif
                text.Append("Result  ").AppendLine(Outcome);
                return;
            }
            text.Append("TX  ").AppendLine(Tx);
            text.Append("RX  ").AppendLine(Rx ?? "(no reply)");
            if (Failed) text.AppendLine(Outcome);
        }
    }

    internal sealed class QrTransferView
    {
        private const string All = "All addresses";
        private const string Unused = "Unmapped field";
        private readonly QrTransfer[] items;
        private readonly ListView table;
        private readonly ComboBox selector;
        private readonly TextBox transcript;
        private readonly Label status;
        private readonly Dictionary<string, int> fields = new Dictionary<string, int>();
        private readonly Dictionary<string, string> ranges = new Dictionary<string, string>();
        private bool syncing;

        internal static void Attach(Form dialog, ListView table, QrTransfer[] items)
        {
            new QrTransferView(dialog, table, items);
        }

        private QrTransferView(Form dialog, ListView table, QrTransfer[] items)
        {
            this.table = table;
            this.items = items;
            const AnchorStyles pinned = AnchorStyles.Bottom | AnchorStyles.Left;
            const AnchorStyles stretch = pinned | AnchorStyles.Right;
            var label = new Label {
                Text = "PLC address", TextAlign = ContentAlignment.MiddleLeft,
                Bounds = new Rectangle(18, 402, 90, 30), Anchor = pinned
            };
            selector = new ComboBox {
                Name = "QrAddress", AccessibleName = "PLC address", DropDownStyle = ComboBoxStyle.DropDownList,
                Bounds = new Rectangle(110, 405, 218, 28), MaxDropDownItems = 13, Anchor = pinned
            };
            status = new Label {
                Name = "QrTransferStatus", TextAlign = ContentAlignment.MiddleRight, UseMnemonic = false,
                Bounds = new Rectangle(334, 402, 458, 30), Anchor = stretch, AutoEllipsis = true
            };
            transcript = new TextBox {
                Name = "QrTransfer", AccessibleName = "Last scan PLC commands and replies",
                ReadOnly = true, Multiline = true, ScrollBars = ScrollBars.Vertical, WordWrap = true,
                Font = new Font("Consolas", 10.5f), BackColor = Color.White, ForeColor = dialog.ForeColor,
                Bounds = new Rectangle(18, 438, 774, 105), Anchor = stretch, BorderStyle = BorderStyle.FixedSingle
            };
            var hint = new Label {
                Text = "Select a field or address.   TX = sent     RX = received     OK = write acknowledged",
                Bounds = new Rectangle(18, 545, 774, 24), Anchor = stretch, TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(65, 87, 104), AutoEllipsis = true
            };
#if !LIBRARY_FREE
            hint.Text = "Select a field or address.   Standard shows driver calls and results only.";
#endif
            dialog.Controls.AddRange(new Control[] { label, selector, status, transcript, hint });
            dialog.Disposed += delegate { transcript.Font.Dispose(); };
            Populate();
        }

        private void Populate()
        {
            selector.Items.Add(All);
            for (int i = 0; i < table.Items.Count; i++)
            {
                string address = table.Items[i].SubItems[2].Text;
                if (address == "-") continue;
                fields.Add(address, i);
                int start = QrMonitor.FirstWord(i + 1);
                for (int word = start; word < start + QrMonitor.WordCount(i + 1); word++)
                    ranges.Add("E" + word.ToString(CultureInfo.InvariantCulture), address);
                selector.Items.Add(address + "    /    Field " + (i + 1).ToString(CultureInfo.InvariantCulture));
            }
            selector.Items.Add("M9006    /    Scan gate");
            selector.Items.Add("M9003    /    Handshake");
            foreach (QrTransfer item in items)
            {
                string key = Group(item.Address);
                if (selector.FindString(key + "    /") < 0) selector.Items.Add(key + "    /    Other");
            }
            if (table.Items.Count > fields.Count) selector.Items.Add(Unused);
            selector.SelectedIndexChanged += delegate { FromSelector(); };
            table.SelectedIndexChanged += delegate { FromField(); };
            selector.SelectedIndex = 0;
        }

        // Include individual word clears as well as block writes and numeric pairs.
        private string Group(string address)
        {
            string range;
            return ranges.TryGetValue(address, out range) ? range : address;
        }

        private void FromSelector()
        {
            if (syncing || selector.SelectedIndex < 0) return;
            string key = (string)selector.SelectedItem;
            int split = key.IndexOf("    /", StringComparison.Ordinal);
            if (split > 0) key = key.Substring(0, split);
            syncing = true;
            try
            {
                table.SelectedIndices.Clear();
                int row;
                if (fields.TryGetValue(key, out row))
                {
                    table.Items[row].Selected = true;
                    if (table.IsHandleCreated) table.Items[row].EnsureVisible();
                }
                Show(key);
            }
            finally { syncing = false; }
        }

        private void FromField()
        {
            if (syncing || table.SelectedIndices.Count == 0) return;
            string key = table.SelectedItems[0].SubItems[2].Text;
            syncing = true;
            try
            {
                selector.SelectedIndex = key == "-" ? selector.FindStringExact(Unused) : selector.FindString(key + "    /");
                Show(key);
            }
            finally { syncing = false; }
        }

        private void Show(string key)
        {
            var lines = new StringBuilder();
            QrTransfer last = null;
            int count = 0;
            foreach (QrTransfer item in items)
            {
                if (key != All && key != Group(item.Address)) continue;
                item.AppendTo(lines);
                last = item;
                count++;
            }
            string label = last == null ? "No transfer" : last.Outcome;
            if (last != null && key == All)
                label = count + (count == 1 ? " operation recorded" : " operations recorded");
            else if (last != null && label == "Driver returned")
                label = (last.Rx == "OK" ? "Acknowledged" : "Driver returned") + "   |   No readback";
            status.Text = label;
            bool alert = last != null && (last.Failed || label.StartsWith("MISMATCH") || label.StartsWith("Blocked"));
            status.ForeColor = alert ? Color.Firebrick : Color.FromArgb(27, 70, 85);
            transcript.Text = last == null ? "No PLC operation recorded for this selection." : lines.ToString().TrimEnd('\r', '\n');
            transcript.Select(0, 0);
            transcript.ScrollToCaret();
        }
    }
}
