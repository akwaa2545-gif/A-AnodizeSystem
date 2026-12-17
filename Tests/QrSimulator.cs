using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;

// Standalone simulation. The application entry point and the production dashboard are never run.
internal static class QrSimulator
{
    private const string Sample = "PSL,B2,0J,3E02N00671,TEPSLB20J157M358RKT2,A520B157M006AFNEWE,,,,100.00,20,,"
        + "14.00,14.00,14.00,14.00,14.00,14.00,14.00,14.00,14.00,14.00,14.00,14.00,14.00,14.00,14.00," + SampleValue + ",,,,,,,,,,,,,,";
#if KEEP_TIME
    private const string SampleValue = "10.00", Range = "E230-E231", FieldType = "Float";
    private const string ExpectedWords = "0 16672", Zeros = "0 0";
    private const string E230Write = "WRS EM230.U 2 ";
    private const string E230Read = "RDS EM230.U 2";
#else
    private const string SampleValue = "xx", Range = "E230-E240", FieldType = "Text";
    private const string ExpectedWords = "30840 0 0 0 0 0 0 0 0 0 0";
    private const string Zeros = "0 0 0 0 0 0 0 0 0 0 0";
    private const string E230Write = "WRS EM230.U 11 ";
    private const string E230Read = "RDS EM230.U 11";
#endif
    private enum Scenario { Match, Cleared, RejectWrite, Blocked, RejectRead }
    private const BindingFlags Members = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    private static string logDirectory;

    private static void Require(bool condition, string detail)
    {
        if (!condition) throw new InvalidOperationException(detail);
    }

    private static void SelfTest()
    {
        string[] fields = Sample.Split(',');
        Require(fields.Length == 42 && fields[27] == SampleValue, "Sample differs from the 42-field barcode.");
        foreach (Scenario scenario in Enum.GetValues(typeof(Scenario)))
        {
            var result = RunScan(Sample, scenario, null);
            Require(result.GateReads == Sample.Length + 2, "Expected a gate read on load and on every key including Enter.");
            Require(result.Sent == (scenario == Scenario.Blocked ? null : ExpectedWords), "Unexpected E230 words for " + scenario);
            Require(result.Reads == (scenario == Scenario.Blocked || scenario == Scenario.RejectWrite ? 0 : 1),
                "Unexpected readback count for " + scenario);
            if (scenario == Scenario.Match) Require(result.Received == ExpectedWords, "Readback should match the sample.");
            if (scenario == Scenario.Cleared) Require(result.Received == Zeros, "Readback should contain zeros.");
            if (scenario == Scenario.Blocked) Require(result.RecipeWrites == 0, "Blocked input still wrote recipe data.");
            Require(result.ErrorReply == (scenario == Scenario.RejectWrite || scenario == Scenario.RejectRead),
                "Unexpected simulated error for " + scenario);
            using (Form details = result.CreateDetails())
            {
                var table = (ListView)details.Controls["QrFields"];
                Require(table.Items.Count == 42 && table.Items[27].SubItems[1].Text == SampleValue &&
                    table.Items[27].SubItems[2].Text == Range && table.Items[27].SubItems[3].Text == FieldType,
                    "Incorrect simulated QR details.");
                Require(details.Text.Contains("SIMULATION"), "Test readback must be labeled as a simulation.");
                RequireNeutralSummary(details, 42);
                CheckTransfers(details, scenario, result);
                if (scenario == Scenario.Cleared)
                    Require(details.Controls["QrDetailsStatus"].Text.Contains("Readback mismatch"), "Missing mismatch warning.");
            }
            Console.WriteLine("PASS: " + scenario);
        }
#if KEEP_TIME
        foreach (string invalidValue in new[] { "", "xx", "-1", "NaN", "Infinity" })
#else
        foreach (string invalidValue in new[] { "ABCDEFGHIJKLMNOPQRSTUV" })
#endif
        {
            var invalid = RunScan(Sample.Replace("," + SampleValue + ",", "," + invalidValue + ","), Scenario.Match, null);
            Require(invalid.RecipeWrites == 0 && invalid.Reads == 0, "Invalid field 28 reached a PLC operation.");
            using (var details = invalid.CreateDetails()) RequireNeutralSummary(details, 42);
        }
        string[] skipped = Sample.Split(',');
        skipped[12] = "bad";
        var warning = RunScan(String.Join(",", skipped), Scenario.Match, null);
        using (var details = warning.CreateDetails())
        {
            RequireNeutralSummary(details, 42);
            Require(details.Controls["QrDetailsStatus"].Text.Contains("1 numeric field skipped") &&
                warning.Outcome().Contains("1 numeric field skipped"), "Skipped numeric value reported as complete.");
            Require(!Transfer(details, "E200-E201", "No transfer").Contains("EM200.U"), "Skipped value shows a transfer.");
        }
        using (var details = RunScan(Sample + ",EXTRA", Scenario.Match, null).CreateDetails())
        {
            RequireNeutralSummary(details, 43);
            Require(((ListView)details.Controls["QrFields"]).Items[42].SubItems[1].Text == "EXTRA", "Missing last field");
        }
#if KEEP_TIME
        var zero = RunScan(Sample.Replace(",10.00,", ",0,"), Scenario.Match, null);
        Require(zero.Sent == Zeros && zero.Received == Zeros && zero.Reads == 1, "Explicit zero was not accepted.");
        var fraction = RunScan(Sample.Replace(",10.00,", ",12.34,"), Scenario.Match, null);
        Require(fraction.Sent == "28836 16709" && fraction.Received == fraction.Sent &&
            SimulatorWindow.Words(fraction.Received).Contains("12.34"), "Incorrect low/high float words or display.");
#else
        var empty = RunScan(Sample.Replace(",xx,", ",,"), Scenario.Match, null);
        Require(empty.Sent == Zeros && empty.Received == Zeros, "Empty field did not clear E230-E240.");
#endif
        using (var details = RunScan(Sample.TrimEnd(',') + new string(',', 13), Scenario.Match, null).CreateDetails())
        {
            string cleared = Transfer(details, "E10-E20", "No readback");
            for (int i = 10; i <= 20; i++)
                Require(cleared.Contains("TX WR EM" + i + ".U 0 RX OK"), "Missing word in clear " + i);
            Require(!cleared.Contains("EM21.") && !cleared.Contains("EM9."), "Wrong words in clear group");
            Require(Transfer(details, "E21 ", "No readback").Contains("TX WR EM21.U 0"), "Unmapped clear lost");
            Require(!Transfer(details, Range, "No transfer").Contains("EM230."), "Invalid QR shows stale write.");
        }
        var log = new StringBuilder();
        foreach (string path in Directory.GetFiles(logDirectory, "QR-*.log")) log.Append(File.ReadAllText(path));
        string text = log.ToString();
        foreach (string expectedLine in new[] { "SCAN SIMULATION HostLink", "READBACK MATCH", "READBACK MISMATCH",
            "RX E1", "BLOCKED M9006=0", "REJECT field28", "TX " + E230Write + ExpectedWords })
            Require(text.Contains(expectedLine), "Missing simulated log entry " + expectedLine);
        Require(!text.Contains("SCAN APP"), "Simulation was labeled as a live scan.");
        Console.WriteLine("PASS: " + FieldType + " validation and simulation log. Loopback only.");
    }

    private static void RequireNeutralSummary(Form details, int count)
    {
        string header = details.Controls["QrDetailsStatus"].Text;
        Require(header.StartsWith(count + " fields") && !header.Contains("Field 28") &&
            !header.Contains("E230") && !header.Contains(SampleValue) && !header.Contains("M9006"),
            "Fixed field or address in scan header: " + header);
        Require(((ComboBox)details.Controls["QrAddress"]).SelectedIndex == 0 &&
            ((ListView)details.Controls["QrFields"]).SelectedIndices.Count == 0, "Scan preselected an address.");
    }

    private static string Transfer(Form details, string address, string status)
    {
        var selector = details.Controls["QrAddress"] as ComboBox;
        var transfer = details.Controls["QrTransfer"] as TextBox;
        var label = details.Controls["QrTransferStatus"] as Label;
        Require(selector != null && transfer != null && transfer.ReadOnly && label != null,
            "Missing View QR transfer selector, read-only transcript or status.");
        int index = selector.FindString(address);
        Require(index >= 0, "Missing QR address " + address);
        selector.SelectedIndex = index;
        if (status != null)
        {
            Require(label.Text.IndexOf(status, StringComparison.OrdinalIgnoreCase) >= 0,
                address + " expected " + status + ", got " + label.Text);
            if (status == "MATCH")
                Require(label.Text.IndexOf("MISMATCH", StringComparison.OrdinalIgnoreCase) < 0, "False match.");
        }
        return System.Text.RegularExpressions.Regex.Replace(transfer.Text, @"\s+", " ");
    }

    private static void CheckTransfers(Form details, Scenario scenario, Result result)
    {
        string gate = Transfer(details, "M9006", null);
        Require(gate.Contains("TX RD MR56214") && gate.Contains(scenario == Scenario.Blocked ? "RX 0" : "RX 1") &&
            !gate.Contains("EM230.U"), "Incorrect M9006 gate transfer.");
        string status = scenario == Scenario.Match ? "MATCH" : scenario == Scenario.Cleared ? "MISMATCH" :
            scenario == Scenario.Blocked ? "No transfer" : "Failed";
        string text = Transfer(details, Range, status);
        Require(!text.Contains("MR56214") && !text.Contains("EM10.U"), "E230 shows an unrelated transfer.");
        if (scenario == Scenario.Blocked)
        {
            Require(!text.Contains("TX ") && !text.Contains("RX "), "Blocked scan retained E230 transfers.");
            string blocked = Transfer(details, "All addresses", null);
            Require(blocked.Contains("TX RD MR56214") && !blocked.Contains("EM230.U"), "Blocked scan shows E230 traffic.");
            return;
        }
        Require(text.Contains("TX " + E230Write + result.Sent), "Missing actual E230 write.");
        Require(text.Contains("TX " + E230Read) == (result.Reads > 0), "Incorrect E230 read request.");
        Require(text.Contains("RX E1") == result.ErrorReply, "Wrong E230 rejection response.");
        Require(text.Contains("RX OK") == (scenario != Scenario.RejectWrite), "Wrong E230 write acknowledgement.");
        if (result.Received != null)
            Require(text.Contains("RX " + result.Received), "Wrong E230 readback words.");
        else
            Require(!text.Contains("RX " + ExpectedWords) && !text.Contains("RX " + Zeros), "Failed transfer retained readback.");
        if (scenario != Scenario.Match) return;
        string part = Transfer(details, "E10-E20", "No readback");
        Require(part.Contains("TX WRS EM10.U 11 20563 19456") && part.Contains("RX OK") &&
            !part.Contains("EM230.U"), "Wrong E10 transfer or stale E230 data.");
        string number = Transfer(details, "E170-E171", "No readback");
        Require(number.Contains("TX WR EM170.U 0") && number.Contains("TX WR EM171.U 17096") &&
            !number.Contains("EM10.U"), "Expected both numeric words only.");
        string handshake = Transfer(details, "M9003", null);
        Require(handshake.Contains("TX WR MR56211 1") && handshake.Contains("TX WR MR56211 0") &&
            !handshake.Contains("EM17"), "Expected both M9003 writes only.");
        string all = Transfer(details, "All addresses", null);
        foreach (string command in new[] { "RD MR56214", "WR MR56211 1", "WRS EM10.U", "WR EM170.U",
            "WR EM171.U", E230Write + result.Sent, "WR MR56211 0", E230Read })
            Require(all.Contains("TX " + command), "All addresses missing " + command);
        Require(Transfer(details, Range, "MATCH") == text, "Reselecting E230 changed the transfer.");
    }

    private static readonly Dictionary<string, Assembly> Payload =
        new Dictionary<string, Assembly>(StringComparer.OrdinalIgnoreCase);
    private static Type scannerType, managerType, monitorType;

    [STAThread]
    private static int Main(string[] args)
    {
        bool test = args.Length == 1 && args[0] == "--self-test";
        if (args.Length != 0 && !test) return 2;
        try
        {
            Environment.SetEnvironmentVariable("ANODIZE_PLC_MODE", "Offline");
            string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            Require(test || !String.IsNullOrEmpty(local), "Local application data unavailable.");
            logDirectory = test ? Path.Combine(Path.GetTempPath(), "QrSimulator-" + Guid.NewGuid().ToString("N"))
                : Path.Combine(local, "A-AnodizeSystem", "QR-Simulation");
            AppDomain.CurrentDomain.SetData("Anodize.QrLogDirectory", logDirectory);
            AppDomain.CurrentDomain.SetData("Anodize.QrSimulation", true);
            LoadScanner();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (test) SelfTest();
            else using (var window = new SimulatorWindow()) Application.Run(window);
            return 0;
        }
        catch (Exception error)
        {
            if (test) Console.Error.WriteLine("FAIL: " + error);
            else MessageBox.Show(error.GetBaseException().Message, "QR simulator", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
    }

    private static void LoadScanner()
    {
        var domain = AppDomain.CurrentDomain;
        domain.AssemblyResolve += delegate(object sender, ResolveEventArgs request)
        {
            Assembly value;
            return Payload.TryGetValue(request.Name, out value) ? value : null;
        };
        LoadEmbedded("Interop.DATABUILDERAXLibLB.dll");
        Assembly driver = LoadEmbedded("AxInterop.DATABUILDERAXLibLB.dll");
        monitorType = LoadEmbedded("OfflineStartup.dll").GetType("Anodize.Startup.QrMonitor", true);
        scannerType = LoadEmbedded("WindowsApp1.exe").GetType("WindowsApp1.Form2", true);
        managerType = driver.GetType("AxDATABUILDERAXLibLB.AxDBCommManager", true);
        FieldInfo contract = managerType.GetField("LibraryFreeContract", BindingFlags.Public | BindingFlags.Static);
        Require(contract != null && contract.IsLiteral && (string)contract.GetRawConstantValue() == "ANODIZE_HOSTLINK_V1" &&
            managerType.GetMethod("ReadQrWords") != null &&
            scannerType.GetProperty("AxDBCommManager1", Members).PropertyType == managerType &&
            !typeof(AxHost).IsAssignableFrom(managerType), "The embedded library-free scanner is required.");
    }

    private static Assembly LoadEmbedded(string file)
    {
        Require(!File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, file)),
            "Move the simulator EXE to a separate folder away from application files.");
        using (Stream source = Assembly.GetExecutingAssembly().GetManifestResourceStream(file))
        using (var buffer = new MemoryStream())
        {
            Require(source != null, "Embedded application component missing: " + file);
            source.CopyTo(buffer);
            Assembly value = Assembly.Load(buffer.ToArray());
            Require(value.GetName().Name == Path.GetFileNameWithoutExtension(file), "Incorrect assembly " + file);
            Payload.Add(value.FullName, value);
            return value;
        }
    }

    // A fresh scanner and a fresh local PLC are used for each run. Only the simulated peer can be selected.
    private static Result RunScan(string payload, Scenario scenario, Form owner)
    {
        using (var plc = new LoopbackPlc(scenario))
        using (var scanner = (Form)Activator.CreateInstance(scannerType))
        {
            object communication = scannerType.GetProperty("AxDBCommManager1", Members).GetValue(scanner, null);
            Require(communication.GetType() == managerType, "Unexpected scanner control.");
            PropertyInfo peer = managerType.GetProperty("Peer");
            peer.SetValue(communication, plc.Peer, null);
            Require((string)peer.GetValue(communication, null) == plc.Peer, "Failed to select loopback.");
            Control previewStatus = null;
            scanner.ControlAdded += delegate(object sender, ControlEventArgs added)
            {
                if (added.Control.Name == "QrPreviewStatus") previewStatus = added.Control;
            };
            try
            {
                // The driver permits this simulation flag only with a loopback peer. Leave normal mode offline.
                if (owner == null) SendKeysToScanner(scanner, payload);
                else payload = ShowScanner(scanner, owner);
            }
            finally
            {
                managerType.GetMethod("Disconnect").Invoke(communication, null);
            }
            Result result = plc.Finish(payload);
            result.Scan = previewStatus == null ? null : previewStatus.Tag;
            result.ScanWarning = previewStatus != null && previewStatus.ForeColor == Color.Firebrick;
            string summary = previewStatus == null ? "" : previewStatus.Text;
            result.Summary = summary.StartsWith("Scanning", StringComparison.Ordinal) ? "" : summary;
            return result;
        }
    }

    private static void SendKeysToScanner(Form scanner, string payload)
    {
        Require(!String.IsNullOrEmpty(payload) && payload.Length <= 2048 && payload.IndexOfAny(new[] { '\r', '\n', '\0' }) < 0,
            "Enter one QR line of up to 2,048 characters.");
        scannerType.GetMethod("Form2_Load", Members).Invoke(scanner, new object[] { scanner, EventArgs.Empty });
        Require(scanner.Controls.Find("OfflineStatus", true).Length == 0, "Could not connect to the simulated PLC.");
        MethodInfo keyPress = scannerType.GetMethod("Form1_KeyPress", Members);
        foreach (char key in payload + "\r")
        {
            keyPress.Invoke(scanner, new object[] { scanner, new KeyPressEventArgs(key) });
            if (scanner.IsDisposed || scanner.Controls.Find("OfflineStatus", true).Length != 0) break;
        }
    }

    private static string ShowScanner(Form scanner, Form owner)
    {
        scanner.Text = "SIMULATION ONLY   |   Scan a QR code and press Enter";
        scanner.StartPosition = FormStartPosition.CenterParent;
        string payload = "";
        Control preview = null;
        scanner.KeyPress += delegate(object sender, KeyPressEventArgs key)
        {
            if (preview == null) preview = scanner.Controls["QrPreview"];
            if (preview != null) payload = preview.Text;
        };
        scanner.ShowDialog(owner);
        return payload;
    }

    private sealed class Result
    {
        internal int GateReads, Reads, RecipeWrites;
        internal bool ErrorReply, Released, GateClosed, ScanWarning;
        internal string Raw, Sent, Received, Summary;
        internal object Scan;
        internal DateTime Time;

        internal Form CreateDetails()
        {
            string summary = String.IsNullOrEmpty(Summary) ? Outcome() : Summary;
            bool problem = Received == null || Sent != Received;
            var form = (Form)monitorType.GetMethod("CreateDetails").Invoke(null,
                new object[] { Raw, summary, problem, logDirectory, Time, Scan });
            form.Text = "SIMULATION ONLY   |   " + form.Text;
            form.Controls["QrTitle"].Text = "    SIMULATION ONLY     /     " + Time.ToString("yyyy-MM-dd     HH:mm:ss");
            return form;
        }
        internal readonly StringBuilder Transcript = new StringBuilder();

        internal string Outcome()
        {
            if (Scan != null && !String.IsNullOrEmpty(Summary)) return Summary;
            if (ErrorReply) return Reads > 0 ? "READ ERROR   /   PLC returned E1" : "WRITE ERROR   /   PLC returned E1";
            if (GateReads == 0) return "NO CONNECTION   /   Check simulation log";
            if (GateReads == 1) return "CANCELLED   /   No scan";
            if (GateClosed) return "BLOCKED   /   Scan gate closed";
            if (Received != null) return Sent == Received ? "Scan complete" : "Readback mismatch";
            if (Sent != null) return "INCOMPLETE   /   No readback";
            string[] fields = Raw.Split(',');
            if (RecipeWrites > 0 && fields.Length != 42 && fields.Length != 43)
                return "REJECTED   /   Expected 42 or 43 fields";
#if KEEP_TIME
            float value;
            if (fields.Length >= 28 && (!Single.TryParse(fields[27], NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out value) || Single.IsNaN(value) || Single.IsInfinity(value)))
                return "REJECTED   /   Invalid Keep Time";
#else
            if (fields.Length >= 28 && !IsValid(fields[27]))
                return "REJECTED   /   Invalid text field";
#endif
            return "INCOMPLETE   /   Check simulation log";
        }

#if !KEEP_TIME
        private static bool IsValid(string value)
        {
            if (value.Length > 21) return false;
            foreach (char c in value) if (c < 32 || c > 126) return false;
            return true;
        }
#endif
    }

    private sealed class LoopbackPlc : IDisposable
    {
        private readonly TcpListener listener = new TcpListener(IPAddress.Loopback, 0);
        private readonly Thread worker;
        private readonly Scenario scenario;
        private readonly Result result = new Result();
        private volatile TcpClient client;
        private volatile bool stopping;
        private Exception failure;
        internal readonly string Peer;

        internal LoopbackPlc(Scenario scenario)
        {
            this.scenario = scenario;
            result.GateClosed = scenario == Scenario.Blocked;
            listener.Start(1);
            var endpoint = (IPEndPoint)listener.LocalEndpoint;
            Require(endpoint.Address.Equals(IPAddress.Loopback) && endpoint.Port > 0, "Invalid simulator endpoint.");
            Peer = endpoint.ToString();
            worker = new Thread(Serve) { IsBackground = true };
            worker.Start();
        }

        private void Serve()
        {
            try
            {
                using (TcpClient connection = listener.AcceptTcpClient())
                {
                    client = connection;
                    listener.Stop();
                    if (stopping) return;
                    connection.NoDelay = true;
                    connection.SendTimeout = 2000;
                    using (NetworkStream socket = connection.GetStream())
                    {
                        var command = new StringBuilder();
                        int value;
                        while ((value = socket.ReadByte()) != -1)
                        {
                            if (value == '\r')
                            {
                                string reply = Respond(command.ToString());
                                byte[] response = Encoding.ASCII.GetBytes(reply + "\r\n");
                                socket.Write(response, 0, response.Length);
                                command.Length = 0;
                            }
                            else
                            {
                                Require(command.Length < 2048 && value >= 32 && value <= 126, "Invalid simulated request.");
                                command.Append((char)value);
                            }
                        }
                    }
                }
            }
            catch (Exception error)
            {
                if (!stopping || !(error is SocketException || error is IOException || error is ObjectDisposedException))
                    failure = error;
            }
        }

        private string Respond(string command)
        {
            if (command == "RD MR56214")
            {
                result.GateReads++;
                return result.GateClosed ? "0" : "1";
            }
            string reply = "OK";
            if (command == E230Read)
            {
                Require(result.Released && result.Sent != null && result.Reads == 0, "Unexpected E230 readback order.");
                result.Reads++;
                if (scenario == Scenario.RejectRead) reply = "E1";
                else reply = result.Received = scenario == Scenario.Cleared ? Zeros : result.Sent;
            }
            else if (command != "WR MR56400 0" && command != "WR MR56400 1")
            {
                Require(command.StartsWith("WRS EM", StringComparison.Ordinal) || command.StartsWith("WR EM", StringComparison.Ordinal)
                    || command == "WR MR56211 1" || command == "WR MR56211 0", "Unexpected request: " + command);
#if KEEP_TIME
                if (System.Text.RegularExpressions.Regex.IsMatch(command, @"^WRS? EM(23\d|240)\."))
                    Require(command.StartsWith(E230Write, StringComparison.Ordinal) && command.Split(' ').Length == 5,
                        "Keep Time must write exactly two words starting at E230.");
#endif
                result.RecipeWrites++;
                if (command.StartsWith(E230Write, StringComparison.Ordinal))
                {
                    Require(result.Sent == null && !result.Released, "Duplicate or late E230 write.");
                    result.Sent = command.Substring(E230Write.Length);
                    if (scenario == Scenario.RejectWrite) reply = "E1";
                }
                if (command == "WR MR56211 0") result.Released = true;
            }
            result.ErrorReply |= reply == "E1";
            result.Transcript.Append("TX  ").Append(command.PadRight(46)).Append("    RX  ").AppendLine(reply);
            return reply;
        }

        internal Result Finish(string raw)
        {
            Require(worker.Join(2200), "Simulator did not finish after scanner disconnect.");
            if (failure != null) throw new InvalidOperationException("Simulation failed.", failure);
            result.Time = DateTime.Now;
            result.Raw = raw ?? "";
            if (result.GateReads > 0)
                result.Transcript.Insert(0, "TX  RD MR56214  x " + result.GateReads + " gate reads   RX  " +
                    (result.GateClosed ? "0" : "1") + Environment.NewLine);
            return result;
        }

        public void Dispose()
        {
            stopping = true;
            listener.Stop();
            TcpClient connection = client;
            if (connection != null) connection.Close();
            if (!worker.Join(2200)) throw new TimeoutException("Loopback server did not stop.");
        }
    }

    private sealed class SimulatorWindow : Form
    {
        private static readonly Color Ink = Color.FromArgb(27, 46, 66);
        private static readonly Color Teal = Color.FromArgb(0, 103, 88);
        private static readonly Color Alert = Color.FromArgb(147, 56, 18);
        private readonly TextBox input = new TextBox();
        private readonly ComboBox scenarios = new ComboBox();
        private Button run, openScanner, restore, details;
        private Result last;
        private Label field, outcome, sent, received;
        private readonly TextBox transcript = new TextBox();
        private readonly Font mono = new Font("Consolas", 10.5f);
        private readonly Font heading = new Font("Segoe UI", 15f, FontStyle.Bold);
        private readonly Font caption = new Font("Segoe UI", 10f, FontStyle.Bold);
        private const AnchorStyles Across = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;

        internal SimulatorWindow()
        {
            SuspendLayout();
#if KEEP_TIME
            Text = "A-Anodize   |   Keep Time (Float)   |   SIMULATION ONLY";
#else
            Text = "A-Anodize   |   QR simulator   |   SIMULATION ONLY";
#endif
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96, 96);
            ClientSize = new Size(930, 652);
            MinimumSize = new Size(935, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(242, 246, 249);
            ForeColor = Ink;
            Font = new Font("Segoe UI", 10);
            BuildHeader();
            BuildInput();
            BuildScenarioPicker();
            BuildOutput();
            scenarios.SelectedIndexChanged += delegate { ResetOutput(); };
            LoadSample();
            Shown += delegate { input.Focus(); input.SelectAll(); };
            ResumeLayout(true);
        }

        private void BuildHeader()
        {
            var title = AddText("    QR simulator     /     PLC transfers", 0, 0, 640, 62);
            title.BackColor = Ink;
            title.ForeColor = Color.White;
            title.Font = heading;
            title.Anchor = Across;
            var badge = AddText("SIMULATION ONLY    |    Local PLC", 640, 0, 290, 62);
            badge.BackColor = Color.FromArgb(196, 241, 229);
            badge.ForeColor = Ink;
            badge.TextAlign = ContentAlignment.MiddleCenter;
            badge.Font = caption;
            badge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        }

        private void BuildInput()
        {
            AddText("QR input", 24, 80, 100, 25).Font = caption;
            field = AddText("", 135, 80, 609, 25);
            field.Anchor = Across;
            restore = AddButton("Reset sample", 760, 73, 146, delegate { LoadSample(); });
            restore.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            input.Name = "SimulationInput";
            input.AccessibleName = "QR input";
            input.Multiline = true;
            input.MaxLength = 2048;
            input.ScrollBars = ScrollBars.Vertical;
            input.Font = mono;
            input.SetBounds(24, 116, 882, 78);
            input.Anchor = Across;
            input.TextChanged += delegate { DescribeInput(); ResetOutput(); };
            input.KeyDown += delegate(object sender, KeyEventArgs key)
            {
                if (key.KeyCode == Keys.Enter)
                {
                    key.SuppressKeyPress = true;
                    Run(false);
                }
            };
            Controls.Add(input);
        }

        private void BuildScenarioPicker()
        {
            AddText("Simulated PLC", 24, 205, 145, 30).Font = caption;
            scenarios.DropDownStyle = ComboBoxStyle.DropDownList;
            scenarios.SetBounds(169, 207, 382, 32);
            scenarios.Items.AddRange(new object[] { "Store and return the written words", "Return zeros after write",
                "Reject E230 write with E1", "Block QR input with M9006 = 0", "Reject E230 readback with E1" });
            scenarios.SelectedIndex = 0;
            scenarios.AccessibleName = "Simulated PLC behavior";
            scenarios.Anchor = Across;
            Controls.Add(scenarios);
            openScanner = AddButton("Open scanner", 569, 202, 163, delegate { Run(true); });
            run = AddButton("Run scan", 744, 202, 162, delegate { Run(false); });
            run.Anchor = openScanner.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            run.BackColor = Teal;
            run.ForeColor = Color.White;
            run.FlatStyle = FlatStyle.Flat;
            run.FlatAppearance.BorderSize = 0;
            run.Font = caption;
            AddText("Run scan tests the text above. Open scanner accepts a new scan in the actual QR window.", 24, 243, 874, 23);
        }

        private void BuildOutput()
        {
            outcome = AddText("Ready to test    /    Local loopback only", 24, 277, 882, 36);
            outcome.Font = caption;
            outcome.BackColor = Color.FromArgb(219, 230, 239);
            outcome.Padding = new Padding(10, 0, 0, 0);
            outcome.Anchor = Across;
            sent = AddText("Readback test   /   Sent       -", 28, 321, 874, 25);
            received = AddText("Readback test   /   Received   -", 28, 348, 874, 25);
            sent.Font = received.Font = mono;
            sent.Anchor = received.Anchor = Across;
            AddText("Host Link commands and replies", 24, 389, 370, 26).Font = caption;
            details = AddButton("View QR", 570, 380, 160, delegate {
                if (last == null) return;
                using (Form dialog = last.CreateDetails()) dialog.ShowDialog(this);
            });
            details.Enabled = false;
            details.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            var logs = AddButton("Simulation logs", 744, 380, 162, OpenLogs);
            logs.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            transcript.Multiline = true;
            transcript.ReadOnly = true;
            transcript.WordWrap = false;
            transcript.Font = mono;
            transcript.ScrollBars = ScrollBars.Both;
            transcript.BackColor = Color.White;
            transcript.ForeColor = Ink;
            transcript.AccessibleName = "Host Link commands and replies";
            transcript.SetBounds(24, 426, 882, 205);
            transcript.Anchor = Across | AnchorStyles.Bottom;
            Controls.Add(transcript);
        }

        private Label AddText(string text, int left, int top, int width, int height)
        {
            var label = new Label { Text = text, AutoEllipsis = true, UseMnemonic = false, TextAlign = ContentAlignment.MiddleLeft };
            label.SetBounds(left, top, width, height);
            Controls.Add(label);
            return label;
        }

        private Button AddButton(string text, int left, int top, int width, EventHandler click)
        {
            var button = new Button { Text = text, BackColor = Color.White };
            button.SetBounds(left, top, width, 36);
            button.Click += click;
            Controls.Add(button);
            return button;
        }

        private void LoadSample()
        {
            input.Text = Sample;
            input.Focus();
            input.SelectAll();
        }

        private void ResetOutput()
        {
            details.Enabled = false;
            last = null;
            SetOutcome("Ready to test    /    Local loopback only", Ink);
            sent.Text = "Readback test   /   Sent       -";
            received.Text = "Readback test   /   Received   -";
            transcript.Clear();
        }

        private void DescribeInput()
        {
            string[] values = input.Text.TrimEnd('\r', '\n').Split(',');
            field.Text = (input.TextLength == 0 ? 0 : values.Length) + " fields";
            field.ForeColor = values.Length == 42 || values.Length == 43 ? Teal : Alert;
        }

#if !KEEP_TIME
        private static string Quote(string text)
        {
            return text.Length == 0 ? "(empty)" : "\"" + text.Replace("\r", "\\r").Replace("\n", "\\n") + "\"";
        }
#endif

        internal static string Words(string words)
        {
            if (words == null) return "-";
#if KEEP_TIME
            string[] tokens = words.Split(' ');
            Require(tokens.Length == 2, "Expected two Keep Time words.");
            uint low = UInt16.Parse(tokens[0], CultureInfo.InvariantCulture);
            uint high = UInt16.Parse(tokens[1], CultureInfo.InvariantCulture);
            float value = BitConverter.ToSingle(BitConverter.GetBytes(low | (high << 16)), 0);
            return ("Float " + value.ToString("R", CultureInfo.InvariantCulture)).PadRight(25) + "  " + words;
#else
            var decoded = new StringBuilder();
            foreach (string token in words.Split(' '))
            {
                int word = Int32.Parse(token, CultureInfo.InvariantCulture);
                if (word >> 8 == 0) break;
                decoded.Append((char)(word >> 8));
                if ((word & 255) == 0) break;
                decoded.Append((char)(word & 255));
            }
            return Quote(decoded.ToString()).PadRight(25) + "  " + words;
#endif
        }

        private void Run(bool interactive)
        {
            if (!run.Enabled) return;
            var mode = (Scenario)scenarios.SelectedIndex;
            SetBusy(true);
            ResetOutput();
            SetOutcome("Waiting for the simulated PLC...", Ink);
            if (interactive)
            {
                try { Complete(RunScan(null, mode, this), null); }
                catch (Exception error) { Complete(null, error); }
                return;
            }
            string payload = input.Text.TrimEnd('\r', '\n');
            var worker = new Thread(delegate()
            {
                Result result = null;
                Exception failure = null;
                try { result = RunScan(payload, mode, null); }
                catch (Exception error) { failure = error; }
                try { BeginInvoke(new Action(delegate { Complete(result, failure); })); }
                catch (InvalidOperationException) { if (!IsDisposed && !Disposing) throw; }
            }) { IsBackground = true };
            worker.SetApartmentState(ApartmentState.STA);
            worker.Start();
        }

        private void Complete(Result result, Exception error)
        {
            SetBusy(false);
            if (error != null)
            {
                SetOutcome("Simulation error    /    " + error.GetBaseException().Message, Alert);
                transcript.Text = error.GetBaseException().Message;
                return;
            }
            input.Text = result.Raw;
            last = result;
            details.Enabled = result.Raw.Length > 0;
            sent.Text = "Readback test   /   Sent       " + Words(result.Sent);
            received.Text = "Readback test   /   Received   " + Words(result.Received);
            SetOutcome(result.Outcome(), !result.ScanWarning && result.Received != null && result.Sent == result.Received ? Teal : Alert);
            transcript.Text = result.Transcript.ToString();
            transcript.SelectionStart = transcript.TextLength;
            transcript.ScrollToCaret();
            input.Focus();
            input.SelectAll();
        }

        private void SetOutcome(string text, Color color)
        {
            outcome.Text = text;
            outcome.ForeColor = color;
            outcome.BackColor = color == Alert ? Color.FromArgb(255, 232, 216) : Color.FromArgb(217, 241, 235);
        }

        private void SetBusy(bool busy)
        {
            run.Enabled = openScanner.Enabled = restore.Enabled = scenarios.Enabled = !busy;
            input.ReadOnly = busy;
        }

        private void OpenLogs(object sender, EventArgs args)
        {
            try
            {
                Directory.CreateDirectory(logDirectory);
                Process.Start(new ProcessStartInfo(logDirectory) { UseShellExecute = true });
            }
            catch (Exception error)
            {
                MessageBox.Show(this, error.Message, "Simulation logs", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing) { mono.Dispose(); heading.Dispose(); caption.Dispose(); }
        }
    }
}
