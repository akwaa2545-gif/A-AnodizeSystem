using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;

// Exercise the actual managed application scanner against a loopback-only PLC.
internal static class ScannerField28Tests
{
    private const BindingFlags Members = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    private static Assembly application;
    private static readonly string LogRoot = Path.Combine(Path.GetTempPath(), "AnodizeQR-" + Guid.NewGuid().ToString("N"));
    private const string LogDirectoryKey = "Anodize.QrLogDirectory";
#if KEEP_TIME
    private const string SampleValue = "10.00";
    private const string WritePrefix = "WRS EM230.U 2 ";
    private const string SampleWrite = WritePrefix + "0 16672";
    private const string SampleLog = "WRITE E230 words=2 float=10";
    private const string Readback = "RDS EM230.U 2";
    private const string ZeroWords = "0 0"; // Change only the high word of 10.00.
    private const string ChangedWords = "1 16672"; // Change only the low word.
#else
    private const string SampleValue = "xx";
    private const string WritePrefix = "WRS EM230.U 11 ";
    private static readonly string SampleWrite = TextWrite("230", SampleValue);
    private const string SampleLog = "WRITE E230 words=11 text=\"xx\"";
    private const string Readback = "RDS EM230.U 11";
    private const string ZeroWords = "0 0 0 0 0 0 0 0 0 0 0";
    private const string ChangedWords = "30840 0 0 0 0 0 0 0 0 0 1"; // Stale E240 padding.
#endif
    private const string EscapingInput = "start\r\nforged\tend";
    private enum Scenario { Normal, KeyByKey, RejectWrite, ReadZeros, ReadChangedWord, RejectRead }
    private static int logPosition;

    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            if (args.Length != 1) throw new ArgumentException("Usage: ScannerField28Tests.exe app-directory");
            string directory = Path.GetFullPath(args[0]);
            Directory.CreateDirectory(LogRoot);
            AppDomain.CurrentDomain.SetData(LogDirectoryKey, LogRoot);
            AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs request)
            {
                string path = Path.Combine(directory, new AssemblyName(request.Name).Name + ".dll");
                return File.Exists(path) ? Assembly.LoadFrom(path) : null;
            };
            application = Assembly.LoadFrom(Path.Combine(directory, "WindowsApp1.exe"));
            RequireManagedDriver(directory);
            Environment.SetEnvironmentVariable("ANODIZE_PLC_MODE", "Online");
            string[] sample = AcceptedScans();
            RejectedScans();
            DiagnosticFailures(sample);
#if KEEP_TIME
            Console.WriteLine("PASS: Keep Time 10.00, 12.34 and zero write only E230-E231. Invalid values prevent writes and permit retry. Both word mismatches detected. Loopback only.");
#else
            Console.WriteLine("PASS: field28 xx/empty/21ASCII writes exactly11 words at E230; invalid22/nonASCII/control performs zero writes and permits retry; original writes, counts, gate and timeout preserved. Loopback only.");
#endif
            Console.WriteLine("PASS: QR input, gate, every Host Link write and reply, E230 readback match/mismatch, PLC rejection, missing log directory access and streamed keyboard input.");
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine("FAIL: " + error); return 1; }
    }

    private static void RequireManagedDriver(string directory)
    {
        Type form = application.GetType("WindowsApp1.Form2", true);
        Type driver = form.GetProperty("AxDBCommManager1", Members).PropertyType;
        FieldInfo contract = driver.GetField("LibraryFreeContract", BindingFlags.Public | BindingFlags.Static);
        string expected = Path.Combine(directory, "AxInterop.DATABUILDERAXLibLB.dll");
        Assert(contract != null && contract.IsLiteral && "ANODIZE_HOSTLINK_V1".Equals(contract.GetRawConstantValue())
            && String.Equals(driver.Assembly.Location, expected, StringComparison.OrdinalIgnoreCase),
            "Only the managed Library-free driver from the requested app folder may run this loopback test.");
    }

    private static string[] AcceptedScans()
    {
        string[] expectedOriginal = OriginalWrites();
        string payload = Payload(42, SampleValue, "");
        string[] sample = Scan(payload, 1, false);
        AssertAccepted(sample, SampleWrite, expectedOriginal);
        string fieldLog = "field28=\"" + SampleValue + "\"";
        string log = NextLog("fields=42", fieldLog, "raw=\"" + payload + "\"",
            "M9006=1", SampleLog, "COMPLETE", "READBACK MATCH");
        AssertTraffic(log, sample);
        Equal(sample, Scan(payload, 1, false, Scenario.KeyByKey), "Keyboard input differs from preloaded buffer");
        NextLog("raw=\"" + payload + "\"", fieldLog, "READBACK MATCH");
        foreach (string extra in new[] { "", "EXTRA-FIELD" })
        {
            Equal(sample, Scan(Payload(43, SampleValue, extra), 1, false), "Optional 43rd field changes no write");
            NextLog("fields=43", "READBACK MATCH");
        }
#if KEEP_TIME
        Equal(sample, Scan(Payload(42, "10", ""), 1, false, Scenario.KeyByKey),
            "Integer Keep Time must send the same words as 10.00");
        NextLog("field28=\"10\"", "TX " + SampleWrite, "READBACK MATCH E230-E231 expected=10 actual=10");
        AssertAccepted(Scan(Payload(42, "0", ""), 1, false), WritePrefix + ZeroWords, expectedOriginal);
        NextLog("field28=\"0\"", "TX " + WritePrefix + ZeroWords, "READBACK MATCH");
        AssertAccepted(Scan(Payload(43, "12.34", ""), 1, false), WritePrefix + "28836 16709", expectedOriginal);
        NextLog("field28=\"12.34\"", "WRITE E230 words=2 float=12.34", "RX 28836 16709", "READBACK MATCH");
#else
        AssertAccepted(Scan(Payload(42, "", ""), 1, false), TextWrite("230", ""), expectedOriginal);
        NextLog("field28=\"\"", "TX " + WritePrefix + ZeroWords, "READBACK MATCH");
        const string maximum = "ABCDEFGHIJKLMNOPQRSTU";
        AssertAccepted(Scan(Payload(43, maximum, ""), 1, false), TextWrite("230", maximum), expectedOriginal);
        NextLog("field28=\"" + maximum + "\"", "READBACK MATCH");
#endif
        return sample;
    }

    private static void RejectedScans()
    {
        foreach (int count in new[] { 41, 44 })
        {
            AssertRejected(Scan(Payload(count, SampleValue, ""), 1, false));
            NextLog("fields=" + count, "REJECT field_count");
        }
        Equal(new string[0], Scan(Payload(43, SampleValue, "EXTRA-FIELD"), 0, false), "M9006=0 must prevent every write");
        NextLog("BLOCKED M9006=0");
        string ignored = Payload(42, SampleValue, "");
        Equal(new string[0], Scan(ignored, 0, false, Scenario.KeyByKey), "Gate must reject streamed input");
        NextLog("BLOCKED M9006=0", "keyboard=\"" + ignored + "\"", "ignored_keys=" + ignored.Length);
        Equal(new string[0], Scan(null, 1, false), "Blank Enter must never clear a recipe");
        NextLog("REJECT empty_input");
        Equal(new string[0], Scan(ignored, 1, true), "Timeout must prevent every write");
        NextLog("TIMEOUT");
#if KEEP_TIME
        InterruptedThenRetry(ignored, ignored.LastIndexOf('.'));
        InterruptedThenRetry(ignored, ignored.Length); // Block only Enter.
        foreach (string invalid in new[] { "", " ", "xx", "10min", "-0.01", "NaN", "Infinity", "-Infinity",
            "1.2.3", "\u0e01", "10\t", "10\0", new string('9', 60), "0." + new string('0', 60) + "1", EscapingInput })
#else
        foreach (string invalid in new[] { "ABCDEFGHIJKLMNOPQRSTUV", "\u0e01", "\t", EscapingInput })
#endif
            InvalidThenRetry(invalid, OriginalWrites());
    }

    private static void DiagnosticFailures(string[] sample)
    {
        string payload = Payload(42, SampleValue, "");
        Equal(sample, Scan(payload, 1, false, Scenario.ReadZeros), "Readback mismatch changed writes");
        string mismatch = NextLog("RX " + ZeroWords, "READBACK MISMATCH");
        Assert(!mismatch.Contains("READBACK MATCH"), "Readback mismatch logged as match");
        Equal(sample, Scan(payload, 1, false, Scenario.ReadChangedWord), "One changed word altered writes");
        string changed = NextLog("RX " + ChangedWords, "READBACK MISMATCH");
        Assert(!changed.Contains("READBACK MATCH"), "Comparison ignored a single changed word");

        var throughE230 = new List<string>(sample);
        throughE230.RemoveAt(throughE230.Count - 1);
        Equal(throughE230.ToArray(), Scan(payload, 1, false, Scenario.RejectWrite), "Rejected write must stop immediately");
        string writeError = NextLog("TX " + SampleWrite, "RX E1", "ERROR");
        Assert(!writeError.Contains("COMPLETE"), "Rejected write logged as complete");
        Equal(sample, Scan(payload, 1, false, Scenario.RejectRead), "Rejected read must not replay any write");
        string readError = NextLog("TX " + Readback, "RX E1", "ERROR");
        Assert(!readError.Contains("READBACK MATCH"), "Failed read logged as match");

        string blocked = Path.Combine(LogRoot, "ordinary-file");
        File.WriteAllText(blocked, "not a directory");
        AppDomain.CurrentDomain.SetData(LogDirectoryKey, blocked);
        try { Equal(sample, Scan(payload, 1, false), "Log file error changed PLC traffic"); }
        finally { AppDomain.CurrentDomain.SetData(LogDirectoryKey, LogRoot); }
        Assert(NextLog().Length == 0, "Test failed to redirect QR output to an unusable location");
    }

    private static string NextLog(params string[] required)
    {
        string[] files = Directory.GetFiles(LogRoot, "QR-*.log");
        Assert(files.Length != 0, "Expected a QR-*.log file after scan");
        Array.Sort(files, StringComparer.Ordinal);
        var all = new StringBuilder();
        foreach (string file in files) all.Append(File.ReadAllText(file, Encoding.UTF8));
        string latest = all.ToString(logPosition, all.Length - logPosition);
        logPosition = all.Length;
        foreach (string token in required) Assert(latest.Contains(token), "Missing QR log token: " + token);
        return latest;
    }

    private static void AssertTraffic(string log, string[] writes)
    {
        int offset = 0;
        foreach (string command in writes)
        {
            int tx = log.IndexOf("TX " + command, offset, StringComparison.Ordinal);
            Assert(tx >= 0, "Missing or out-of-order Host Link log: " + command);
            int rx = log.IndexOf("RX OK", tx, StringComparison.Ordinal);
            Assert(rx > tx, "Missing Host Link confirmation: " + command);
            offset = rx + 5;
        }
        Assert(log.IndexOf("TX " + Readback, offset, StringComparison.Ordinal) >= 0,
            "Expected the E230 readback after the final handshake reply");
        Assert(log.Contains("RX " + SampleWrite.Substring(WritePrefix.Length)),
            "Missing exact readback response");
    }

    private static string Payload(int count, string field28, string extra)
    {
        string[] fields = new string[count];
        for (int i = 0; i < count; i++) fields[i] = "";
        string[] identity = { "PSL", "B2", "0J", "3E02N00671", "TEPSLB20J157M358RKT2", "A520B157M006AFNEWE" };
        Array.Copy(identity, fields, identity.Length);
        fields[9] = "100.00";
        fields[10] = "20";
        for (int i = 12; i <= 26; i++) fields[i] = "14.00";
        fields[27] = field28;
        if (count > 42) fields[42] = extra;
        return String.Join(",", fields);
    }

    private static string[] OriginalWrites()
    {
        var result = new List<string>();
        result.Add("WR MR56211 1");
        string[] addresses = { "10", "30", "50", "130", "70", "100" };
        string[] texts = { "PSL", "B2", "0J", "3E02N00671", "TEPSLB20J157M358RKT2", "A520B157M006AFNEWE" };
        for (int i = 0; i < addresses.Length; i++) result.Add(TextWrite(addresses[i], texts[i]));
        result.AddRange(new[] { "WR EM170.U 0", "WR EM171.U 17096", "WR EM172.U 0", "WR EM173.U 16800" });
        for (int i = 200; i <= 229; i++) result.Add("WR EM" + i + ".U " + (i % 2 == 0 ? "0" : "16736"));
        result.Add("WR MR56211 0");
        return result.ToArray();
    }

    private static string TextWrite(string address, string value)
    {
        int[] words = new int[11];
        for (int i = 0; i < value.Length; i++)
            words[i / 2] |= (int)value[i] << (i % 2 == 0 ? 8 : 0);
        var command = new StringBuilder("WRS EM" + address + ".U 11");
        foreach (int word in words) command.Append(' ').Append(word.ToString(CultureInfo.InvariantCulture));
        return command.ToString();
    }

    private static void AssertAccepted(string[] commands, string expectedWrite, string[] expectedOriginal)
    {
        var existing = new List<string>();
        int newWrites = 0;
        for (int i = 0; i < commands.Length; i++)
        {
            if (commands[i].StartsWith("WRS EM230.U ", StringComparison.Ordinal))
            {
                newWrites++;
                Assert(commands[i] == expectedWrite, "Unexpected field28 write " + commands[i] + ", expected " + expectedWrite);
                Assert(i > 0 && i < commands.Length - 1, "Field28 must be written inside M9003 handshake");
            }
            else existing.Add(commands[i]);
        }
        Assert(newWrites == 1, "Expected exactly one field28 write at E230; actual=" + newWrites);
        Equal(expectedOriginal, existing.ToArray(), "Original text/numeric writes changed or unintended adjacent writes added");
    }

    private static string[] Scan(string payload, int gate, bool timeout, Scenario scenario = Scenario.Normal)
    {
        using (var server = new FakePlc(gate, scenario))
        using (var form = (Form)Activator.CreateInstance(application.GetType("WindowsApp1.Form2", true)))
        {
            Type type = form.GetType();
            object communication = type.GetProperty("AxDBCommManager1", Members).GetValue(form, null);
            communication.GetType().GetProperty("Peer").SetValue(communication, server.Peer, null);
            FieldInfo buffer = type.GetField("burcode_readerbuff", Members);
            Assert(buffer != null, "Scanner buffer missing");
            try
            {
                communication.GetType().GetMethod("Connect").Invoke(communication, null);
                MethodInfo keyPress = type.GetMethod("Form1_KeyPress", Members);
                if (scenario == Scenario.KeyByKey)
                {
                    foreach (char key in payload)
                        keyPress.Invoke(form, new object[] { form, new KeyPressEventArgs(key) });
                    if (gate == 1) Assert((string)buffer.GetValue(form) == payload, "Keyboard buffer differs from scanned payload");
                    Assert(server.Writes.Length == 0, "Keyboard scan wrote before CR");
                }
                else buffer.SetValue(form, payload);
                if (timeout)
                {
                    type.GetMethod("Timer1_Tick", Members).Invoke(form, new object[] { form, EventArgs.Empty });
                    Assert((string)buffer.GetValue(form) == "", "Timeout must clear incomplete input");
                }
                else
                {
                    keyPress.Invoke(form, new object[] { form, new KeyPressEventArgs('\r') });
                    bool offline = form.Controls.Find("OfflineStatus", true).Length != 0;
                    bool failure = scenario == Scenario.RejectWrite || scenario == Scenario.RejectRead;
                    Assert(offline == failure, "Unexpected scanner Offline mode for " + scenario);
#if KEEP_TIME
                    if (gate == 0) Assert(String.IsNullOrEmpty((string)buffer.GetValue(form)), "Blocked scan left data for retry");
#else
                    if (gate == 0 && scenario != Scenario.KeyByKey) Assert((string)buffer.GetValue(form) == payload, "Gate changed buffer");
#endif
                    if (!failure && gate == 1 && payload != null)
                    {
                        Assert(String.IsNullOrEmpty((string)buffer.GetValue(form)), "Completed barcode still in modal scanner buffer");
                        var timer = (System.Windows.Forms.Timer)type.GetProperty("Timer1", Members).GetValue(form, null);
                        Assert(!timer.Enabled, "Closing the scanner must not restart its timeout");
                    }
                }
                int keyCount = scenario == Scenario.KeyByKey ? payload.Length + 1 : 1;
                Assert(server.GateReads == (timeout ? 0 : keyCount), "Expected one M9006 read per key");
                int count = (payload ?? "").Split(',').Length;
                bool valid = !timeout && gate == 1 && (count == 42 || count == 43);
                Assert(server.Readbacks == (valid && scenario != Scenario.RejectWrite ? 1 : 0),
                    "Unexpected number of E230 readbacks for " + scenario);
                return server.Writes;
            }
            finally { communication.GetType().GetMethod("Disconnect").Invoke(communication, null); }
        }
    }

#if KEEP_TIME
    private static void InterruptedThenRetry(string payload, int droppedIndex)
    {
        using (var server = new FakePlc(1, blockedRead: droppedIndex + 1))
        using (var form = (Form)Activator.CreateInstance(application.GetType("WindowsApp1.Form2", true)))
        {
            var type = form.GetType();
            object plc = type.GetProperty("AxDBCommManager1", Members).GetValue(form, null);
            plc.GetType().GetProperty("Peer").SetValue(plc, server.Peer, null);
            var keyPress = type.GetMethod("Form1_KeyPress", Members);
            try
            {
                plc.GetType().GetMethod("Connect").Invoke(plc, null);
                for (int attempt = 0; attempt < 2; attempt++)
                {
                    foreach (char key in payload + "\r")
                        keyPress.Invoke(form, new object[] { form, new KeyPressEventArgs(key) });
                    if (attempt == 0)
                    {
                        Assert(server.Writes.Length == 0 && server.Readbacks == 0, "Interrupted scan wrote a partial value");
                        Assert(String.IsNullOrEmpty((string)type.GetField("burcode_readerbuff", Members).GetValue(form)),
                            "Interrupted scan remained buffered");
                        NextLog(droppedIndex == payload.Length ? "BLOCKED M9006=0" : "REJECT interrupted_input");
                    }
                }
                AssertAccepted(server.Writes, SampleWrite, OriginalWrites());
                Assert(server.Readbacks == 1, "Retry after dropped key must read only once");
                NextLog("READBACK MATCH", "COMPLETE");
            }
            finally { plc.GetType().GetMethod("Disconnect").Invoke(plc, null); }
        }
    }
#endif

    private static void InvalidThenRetry(string invalid, string[] original)
    {
        using (var server = new FakePlc(1))
        using (var form = (Form)Activator.CreateInstance(application.GetType("WindowsApp1.Form2", true)))
        {
            Type type = form.GetType();
            object communication = type.GetProperty("AxDBCommManager1", Members).GetValue(form, null);
            communication.GetType().GetProperty("Peer").SetValue(communication, server.Peer, null);
            FieldInfo buffer = type.GetField("burcode_readerbuff", Members);
            MethodInfo keyPress = type.GetMethod("Form1_KeyPress", Members);
            Label label = (Label)type.GetProperty("LabelForm2Ms", Members).GetValue(form, null);
            string initialMessage = label.Text;
            try
            {
                communication.GetType().GetMethod("Connect").Invoke(communication, null);
                buffer.SetValue(form, Payload(42, invalid, ""));
                keyPress.Invoke(form, new object[] { form, new KeyPressEventArgs('\r') });
                Equal(new string[0], server.Writes, "Invalid field28 must be rejected before every PLC write");
                Assert(server.Readbacks == 0, "Rejected text triggered a readback");
                string rejection = NextLog("REJECT field28");
                if (invalid == EscapingInput)
                {
                    string escaped = rejection.Replace("\\u000D", "\\r").Replace("\\u000d", "\\r")
                        .Replace("\\u000A", "\\n").Replace("\\u000a", "\\n").Replace("\\u0009", "\\t");
                    Assert(escaped.Contains(@"start\r\nforged\tend") && !escaped.Contains("\nforged")
                        && !escaped.Contains("start\r") && !escaped.Contains("forged\t"),
                        "The QR log must escape CR, LF and tab inside untrusted scan text");
                }
                Assert(!form.IsDisposed, "Invalid field28 must leave the scanner open for retry");
                Assert(label.Text != initialMessage && label.Text.Contains("28"), "Field28 validation message missing");
                Assert((string)buffer.GetValue(form) == "", "Invalid field28 must reset scanner buffer");
                var timer = (System.Windows.Forms.Timer)type.GetProperty("Timer1", Members).GetValue(form, null);
                Assert(timer.Enabled, "Invalid field28 must re-enable scanner timeout");
                Assert(server.GateReads == 1, "Invalid field28 should check M9006 once");
                buffer.SetValue(form, Payload(43, SampleValue, ""));
                keyPress.Invoke(form, new object[] { form, new KeyPressEventArgs('\r') });
                AssertAccepted(server.Writes, SampleWrite, original);
                Assert(server.GateReads == 2, "Valid retry should check M9006 again");
                Assert(server.Readbacks == 1, "Valid retry should read back once");
                NextLog("READBACK MATCH", "COMPLETE");
            }
            finally { communication.GetType().GetMethod("Disconnect").Invoke(communication, null); }
        }
    }

    private static void AssertRejected(string[] actual)
    {
        string[] expected = new string[200];
        for (int i = 0; i < expected.Length; i++) expected[i] = "WR EM" + (i + 1) + ".U 0";
        Equal(expected, actual, "Invalid field count must clear exactly E1..E200");
    }

    private static void Equal(string[] expected, string[] actual, string message)
    {
        Assert(expected.Length == actual.Length, message + ": expected=" + expected.Length + ", actual=" + actual.Length);
        for (int i = 0; i < expected.Length; i++) Assert(expected[i] == actual[i], message + " at " + i + ": " + actual[i]);
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private sealed class FakePlc : IDisposable
    {
        private readonly TcpListener listener;
        private readonly Thread thread;
        private readonly int gate;
        private readonly Scenario scenario;
        private string field28Words;
        private readonly List<string> writes = new List<string>();
        private TcpClient socket;
        private volatile bool disposing;
        private Exception error;
        private int reads;
        private int readbacks;
        internal string Peer { get; private set; }
        internal int GateReads { get { return Interlocked.CompareExchange(ref reads, 0, 0); } }
        internal int Readbacks { get { return Interlocked.CompareExchange(ref readbacks, 0, 0); } }
        internal string[] Writes { get { lock (writes) return writes.ToArray(); } }

        private readonly int blockedRead;
        internal FakePlc(int gate, Scenario scenario = Scenario.Normal, int blockedRead = -1)
        {
            this.blockedRead = blockedRead;
            this.gate = gate;
            this.scenario = scenario;
            listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            Peer = "127.0.0.1:" + ((IPEndPoint)listener.LocalEndpoint).Port;
            thread = new Thread(Run) { IsBackground = true };
            thread.Start();
        }

        private void Run()
        {
            try
            {
                using (TcpClient accepted = listener.AcceptTcpClient())
                {
                    socket = accepted;
                    accepted.ReceiveTimeout = 5000;
                    accepted.SendTimeout = 5000;
                    using (NetworkStream stream = accepted.GetStream())
                    {
                        var command = new StringBuilder();
                        int next;
                        while ((next = stream.ReadByte()) >= 0)
                        {
                            if (next != 13)
                            {
                                if (command.Length > 2048) throw new InvalidDataException("Oversized PLC command");
                                command.Append((char)next);
                                continue;
                            }
                            byte[] response = Encoding.ASCII.GetBytes(Reply(command.ToString()) + "\r\n");
                            command.Length = 0;
                            stream.Write(response, 0, response.Length);
                        }
                    }
                }
            }
            catch (Exception failure)
            {
                bool shutdown = failure is SocketException || failure is ObjectDisposedException ||
                    (failure is IOException && !(failure is InvalidDataException));
                if (!disposing || !shutdown) error = failure;
            }
        }

        private string Reply(string command)
        {
            if (command == "RD MR56214")
            {
                if (Interlocked.Increment(ref reads) == blockedRead) return "0";
                return gate.ToString(CultureInfo.InvariantCulture);
            }
            if (Readbacks > 0) throw new InvalidDataException("Additional command after readback: " + command);
            if (command == Readback)
            {
                if (field28Words == null || writes.Count == 0 || writes[writes.Count - 1] != "WR MR56211 0")
                    throw new InvalidDataException("Readback preceded E230 write or final handshake");
                Interlocked.Increment(ref readbacks);
                if (scenario == Scenario.RejectRead) return "E1";
                if (scenario == Scenario.ReadChangedWord) return ChangedWords;
                return scenario == Scenario.ReadZeros ? ZeroWords : field28Words;
            }
            if (command.StartsWith("WR EM", StringComparison.Ordinal) || command.StartsWith("WRS EM", StringComparison.Ordinal) ||
                command == "WR MR56211 1" || command == "WR MR56211 0")
            {
                lock (writes) writes.Add(command);
                if (command.StartsWith(WritePrefix, StringComparison.Ordinal))
                {
                    if (scenario == Scenario.RejectWrite) return "E1";
                    field28Words = command.Substring(WritePrefix.Length);
                }
                return "OK";
            }
            throw new InvalidDataException("Unexpected PLC command: " + command);
        }

        public void Dispose()
        {
            disposing = true;
            listener.Stop();
            if (socket != null) socket.Close();
            Assert(thread.Join(2000), "Fake PLC failed to stop within two seconds");
            if (error != null) throw new InvalidOperationException("Fake PLC failed", error);
        }
    }
}
