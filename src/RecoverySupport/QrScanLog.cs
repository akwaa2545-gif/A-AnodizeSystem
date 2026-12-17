using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Anodize.Startup
{
    // Buffer one scan in memory. No disk operations between PLC requests.
    internal sealed class QrScanLog
    {
        private readonly StringBuilder lines = new StringBuilder();
        private readonly DateTimeOffset started = DateTimeOffset.Now;
        private readonly string id = Guid.NewGuid().ToString("N").Substring(0, 12);
        private readonly string raw;
        private readonly List<QrTransfer> transfers = new List<QrTransfer>();
        private string activeAddress, request, tx, rx;
        internal string BlockedInput;
        private static readonly object FileLock = new object();
        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
        internal readonly int FieldCount;
        internal int SkippedNumbers;
        internal string Operation = "M9006";
#if KEEP_TIME
#if LIBRARY_FREE
        internal uint SentBits;
#endif
#else
        internal string Sent;
#endif
        internal bool Released;

        internal QrScanLog(string value)
        {
            raw = value ?? "";
            string[] fields = raw.Split(',');
            FieldCount = raw.Length == 0 ? 0 : fields.Length;
#if LIBRARY_FREE
            const string edition = "HostLink";
#else
            const string edition = "Standard";
#endif
            string mode = IsSimulation ? "SIMULATION" : "APP";
            Add("SCAN " + mode + " " + edition + " fields=" + FieldCount +
                " field28=" + (FieldCount < 28 ? "(missing)" : Quote(fields[27])) + " raw=" + Quote(raw));
        }

        internal static bool IsSimulation
        {
            get { return Object.Equals(AppDomain.CurrentDomain.GetData("Anodize.QrSimulation"), true); }
        }

        internal static string Quote(string text)
        {
            var result = new StringBuilder("\"");
            foreach (char c in text ?? "")
            {
                if (c == '\\' || c == '"') result.Append('\\').Append(c);
                else if (Char.IsControl(c) || Char.GetUnicodeCategory(c) == UnicodeCategory.Format ||
                    Char.IsSurrogate(c) || c == '\u2028' || c == '\u2029')
                    result.Append("\\u").Append(((int)c).ToString("X4", Invariant));
                else result.Append(c);
            }
            return result.Append('"').ToString();
        }

        internal void Add(string line)
        {
            lines.Append(DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss.fff zzz", Invariant))
                .Append(" [").Append(id).Append("] ").AppendLine(line);
        }

        // Host Link validates each transport line as printable ASCII before notifying us.
        internal void Wire(string direction, string line)
        {
            if (direction == "TX") tx = line;
            if (direction == "RX") rx = line;
            Add(direction + " " + line);
        }

        // Pair the original driver call with only its own wire messages, even on failure.
        internal void Begin(string address, string call)
        {
            activeAddress = address;
            request = call;
            tx = rx = null;
        }

        internal void End(string outcome, bool failed = false)
        {
            if (activeAddress == null) return;
            transfers.Add(new QrTransfer(activeAddress, request, tx, rx, outcome, failed));
            activeAddress = null;
        }

        internal void Publish(Form form, string status, bool problem)
        {
            string root = null;
            try
            {
                root = AppDomain.CurrentDomain.GetData("Anodize.QrLogDirectory") as string;
                if (String.IsNullOrEmpty(root))
                {
                    string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                    if (String.IsNullOrEmpty(local)) throw new IOException("Local application data unavailable.");
                    root = Path.Combine(local, "A-AnodizeSystem", IsSimulation ? "QR-Simulation" : "QR-Logs");
                }
                string name = "QR-" + started.ToString("yyyy-MM-dd", Invariant) + ".log";
                lock (FileLock)
                {
                    Directory.CreateDirectory(root);
                    File.AppendAllText(Path.Combine(root, name), lines.ToString(), new UTF8Encoding(false));
                }
            }
            catch (Exception error)
            {
                Debug.WriteLine("Cannot save QR scan log: " + error.GetType().Name);
                status = "LOG FAILED | " + status;
                problem = true;
                root = null;
            }
            QrMonitor.PublishScan(form, BlockedInput ?? raw, status, problem, root, transfers.ToArray());
        }
    }
}
