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

    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            if (args.Length != 1) throw new ArgumentException("Usage: ScannerField28Tests.exe app-directory");
            string directory = Path.GetFullPath(args[0]);
            Environment.SetEnvironmentVariable("ANODIZE_PLC_MODE", "Online");
            AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs request)
            {
                string path = Path.Combine(directory, new AssemblyName(request.Name).Name + ".dll");
                return File.Exists(path) ? Assembly.LoadFrom(path) : null;
            };
            application = Assembly.LoadFrom(Path.Combine(directory, "WindowsApp1.exe"));
            string[] expectedOriginal = OriginalWrites();
            string[] sample = Scan(Payload(42, "xx", ""), 1, false);
            AssertAccepted(sample, "xx", expectedOriginal);
            foreach (string extra in new[] { "", "EXTRA-FIELD" })
                Equal(sample, Scan(Payload(43, "xx", extra), 1, false), "Optional 43rd field changes no write");
            AssertAccepted(Scan(Payload(42, "", ""), 1, false), "", expectedOriginal);
            AssertAccepted(Scan(Payload(43, "ABCDEFGHIJKLMNOPQRSTU", ""), 1, false),
                "ABCDEFGHIJKLMNOPQRSTU", expectedOriginal);
            AssertRejected(Scan(Payload(41, "xx", ""), 1, false));
            AssertRejected(Scan(Payload(44, "xx", ""), 1, false));
            Equal(new string[0], Scan(Payload(43, "xx", "EXTRA-FIELD"), 0, false), "M9006=0 must prevent every write");
            Scan(Payload(42, "xx", ""), 1, true);
            foreach (string invalid in new[] { "ABCDEFGHIJKLMNOPQRSTUV", "\u0e01", "\t" })
                InvalidThenRetry(invalid, expectedOriginal);
            Console.WriteLine("PASS: field28 xx/empty/21ASCII writes exactly11 words at E230; invalid22/nonASCII/control performs zero writes and permits retry; original writes, counts, gate and timeout preserved. Loopback only.");
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine("FAIL: " + error); return 1; }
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

    private static void AssertAccepted(string[] commands, string text, string[] expectedOriginal)
    {
        var existing = new List<string>();
        int newWrites = 0;
        for (int i = 0; i < commands.Length; i++)
        {
            if (commands[i].StartsWith("WRS EM230.U ", StringComparison.Ordinal))
            {
                newWrites++;
                Assert(commands[i] == TextWrite("230", text), "Field28 text packing/padding or E230..E240 boundary differs: " + commands[i]);
                Assert(i > 0 && i < commands.Length - 1, "Field28 must be written inside M9003 handshake");
            }
            else existing.Add(commands[i]);
        }
        Assert(newWrites == 1, "Expected exactly one field28 WriteText at E230; actual=" + newWrites);
        Equal(expectedOriginal, existing.ToArray(), "Original text/numeric writes changed or unintended adjacent writes added");
    }

    private static string[] Scan(string payload, int gate, bool timeout)
    {
        using (var server = new FakePlc(gate))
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
                buffer.SetValue(form, payload);
                if (timeout)
                {
                    type.GetMethod("Timer1_Tick", Members).Invoke(form, new object[] { form, EventArgs.Empty });
                    Assert((string)buffer.GetValue(form) == "", "Timeout must clear incomplete input");
                }
                else
                {
                    type.GetMethod("Form1_KeyPress", Members).Invoke(form, new object[] { form, new KeyPressEventArgs('\r') });
                    Assert(form.Controls.Find("OfflineStatus", true).Length == 0, "Scanner entered Offline mode after an exception");
                    if (gate == 0) Assert((string)buffer.GetValue(form) == payload, "Gate changed buffer");
                }
                Assert(server.GateReads == (timeout ? 0 : 1), "Expected one M9006 read per CR");
                return server.Writes;
            }
            finally { communication.GetType().GetMethod("Disconnect").Invoke(communication, null); }
        }
    }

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
                Assert(!form.IsDisposed, "Invalid field28 must leave the scanner open for retry");
                Assert(label.Text != initialMessage && label.Text.Contains("28"), "Field28 validation message missing");
                Assert((string)buffer.GetValue(form) == "", "Invalid field28 must reset scanner buffer");
                var timer = (System.Windows.Forms.Timer)type.GetProperty("Timer1", Members).GetValue(form, null);
                Assert(timer.Enabled, "Invalid field28 must re-enable scanner timeout");
                Assert(server.GateReads == 1, "Invalid field28 should check M9006 once");
                buffer.SetValue(form, Payload(43, "xx", ""));
                keyPress.Invoke(form, new object[] { form, new KeyPressEventArgs('\r') });
                AssertAccepted(server.Writes, "xx", original);
                Assert(server.GateReads == 2, "Valid retry should check M9006 again");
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
        private readonly List<string> writes = new List<string>();
        private TcpClient socket;
        private volatile bool disposing;
        private Exception error;
        private int reads;
        internal string Peer { get; private set; }
        internal int GateReads { get { return Interlocked.CompareExchange(ref reads, 0, 0); } }
        internal string[] Writes { get { lock (writes) return writes.ToArray(); } }

        internal FakePlc(int gate)
        {
            this.gate = gate;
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
                Interlocked.Increment(ref reads);
                return gate.ToString(CultureInfo.InvariantCulture);
            }
            if (command.StartsWith("WR EM", StringComparison.Ordinal) || command.StartsWith("WRS EM", StringComparison.Ordinal) ||
                command == "WR MR56211 1" || command == "WR MR56211 0")
            {
                lock (writes) writes.Add(command);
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
