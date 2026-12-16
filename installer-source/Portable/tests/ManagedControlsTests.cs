using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using AxDATABUILDERAXLibLB;
using DATABUILDERAXLibLB;

internal static class ManagedControlsTests
{
    [STAThread]
    private static int Main()
    {
        try
        {
            Environment.SetEnvironmentVariable("ANODIZE_PLC_MODE", "Offline");
            OfflineConstructorsAndMode();
            Environment.SetEnvironmentVariable("ANODIZE_PLC_MODE", "Online");
            CompleteSnapshotAndDisconnect();
            CallbackReadsAreLive();
            TextFailureDisconnects();
            PollFailureIsOnUiThread();
            Form2DoesNotPoll();
            Console.WriteLine("PASS: 6 managed-control integration tests.");
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }

    private static void OfflineConstructorsAndMode()
    {
        using (var form = new Form1())
        {
            Assert(!(form.Comm is AxHost), "No ActiveX base class");
            Assert(!form.Comm.Active, "Constructor is disconnected");
            form.Comm.Peer = "127.0.0.1:1";
            try { form.Comm.Connect(); throw new Exception("Offline mode connected despite a Peer override."); }
            catch (COMException error) { Assert(error.Message.Contains("Offline mode selected"), "Offline mode must override Peer."); }
            ExpectCom(delegate { DBDevices unavailable = form.Devices.Devices; });
            Assert(!form.Comm.Active, "Offline startup remains disconnected");
        }
    }

    private static void CompleteSnapshotAndDisconnect()
    {
        using (var server = new FakePlc(false))
        using (var form = new Form1())
        {
            int callbacks = 0;
            int thread = Thread.CurrentThread.ManagedThreadId;
            DBDevices captured = null;
            form.Devices.AfterRead += delegate
            {
                Assert(Thread.CurrentThread.ManagedThreadId == thread, "Snapshot callback is UI thread");
                captured = form.Devices.Devices;
                Assert(captured.Count == 1932, "Complete map count");
                for (int index = 1; index <= captured.Count; index++) Assert(captured[index].IsValueReadValid, "Every device valid");
                callbacks++;
                form.Comm.Disconnect();
            };
            form.Comm.Peer = server.Peer;
            form.Comm.Connect();
            ExpectCom(delegate { DBDevices unavailable = form.Devices.Devices; });
            PumpUntil(delegate { return callbacks == 1; });
            PumpFor(450);
            Assert(callbacks == 1, "No publication after disconnect");
            Assert(captured[1].ValueRead == 7, "Immutable captured sample remains readable");
            ExpectCom(delegate { DBDevices unavailable = form.Devices.Devices; });
            Assert(server.Writes == 0, "Polling does not write");
        }
    }

    private static void PollFailureIsOnUiThread()
    {
        using (var server = new FakePlc(true))
        using (var form = new Form1())
        {
            int failures = 0;
            int callbacks = 0;
            int thread = Thread.CurrentThread.ManagedThreadId;
            form.Devices.AfterRead += delegate { callbacks++; };
            form.Comm.ConnectionFailed += delegate(object sender, PlcFailureEventArgs args)
            {
                Assert(Thread.CurrentThread.ManagedThreadId == thread, "Failure callback is UI thread");
                Assert(args.Error is COMException, "Compatible error contract");
                failures++;
            };
            form.Comm.Peer = server.Peer;
            form.Comm.Connect();
            PumpUntil(delegate { return failures == 1; });
            PumpFor(450);
            Assert(callbacks == 0 && failures == 1 && !form.Comm.Active, "Failed snapshot is not published or retried");
        }
    }

    private static void CallbackReadsAreLive()
    {
        using (var server = new FakePlc(false, 0))
        using (var form = new Form1())
        {
            int callbacks = 0;
            Exception callbackError = null;
            form.Devices.AfterRead += delegate
            {
                try
                {
                    int before = server.Commands;
                    Assert(form.Comm.ReadDevice(DBPlcDevice.DKV7KXYM_D, "1000") == 0,
                        "DM direct read returns live value");
                    string text = "unset";
                    form.Comm.ReadText(DBPlcDevice.DKV7KXYM_E, "1000", 2, ref text);
                    Assert(text == "", "EM text direct read returns live value");
                    Assert(form.Comm.ReadDevice(DBPlcDevice.DKV7KXYM_M, "9006") == 1,
                        "Control bits remain live reads");
                    Assert(server.Commands == before + 3, "Direct reads reach fake PLC during callback");
                }
                catch (Exception error) { callbackError = error; }
                finally { callbacks++; form.Comm.Disconnect(); }
            };
            form.Comm.Peer = server.Peer;
            form.Comm.Connect();
            PumpUntil(delegate { return callbacks == 1; });
            if (callbackError != null) throw callbackError;
        }
    }

    private static void Form2DoesNotPoll()
    {
        using (var server = new FakePlc(false))
        using (var form = new Form2())
        {
            form.Comm.Peer = server.Peer;
            form.Comm.Connect();
            PumpFor(450);
            Assert(server.Commands == 0, "Form2 does not poll or write on Connect");
            Assert(form.Comm.ReadDevice(DBPlcDevice.DKV7KXYM_D, "100") == 7, "Direct read works");
            Assert(server.Commands == 1 && server.Writes == 0, "Single direct read");
        }
    }

    private static void TextFailureDisconnects()
    {
        using (var server = new FakePlc(false, 256))
        using (var form = new Form1())
        {
            int failures = 0;
            int callbacks = 0;
            form.Comm.ConnectionFailed += delegate { failures++; };
            form.Devices.AfterRead += delegate
            {
                string text = "";
                ExpectCom(delegate { form.Comm.ReadText(DBPlcDevice.DKV7KXYM_E, "1000", 2, ref text); });
                callbacks++;
            };
            form.Comm.Peer = server.Peer;
            form.Comm.Connect();
            PumpUntil(delegate { return callbacks == 1; });
            Assert(failures == 1 && !form.Comm.Active, "Invalid PLC text must disconnect and report failure");
        }
    }

    private static void ExpectCom(Action action)
    {
        try { action(); } catch (COMException) { return; }
        throw new Exception("Expected COMException compatibility error");
    }
    private static void Assert(bool condition, string message) { if (!condition) throw new Exception(message); }
    private static void PumpUntil(Func<bool> condition)
    {
        Stopwatch clock = Stopwatch.StartNew();
        while (!condition() && clock.ElapsedMilliseconds < 5000) { Application.DoEvents(); Thread.Sleep(5); }
        Assert(condition(), "Timed out waiting for asynchronous result");
    }
    private static void PumpFor(int milliseconds)
    {
        Stopwatch clock = Stopwatch.StartNew();
        while (clock.ElapsedMilliseconds < milliseconds) { Application.DoEvents(); Thread.Sleep(5); }
    }

    private class TestForm : Form
    {
        internal readonly AxDBCommManager Comm = new AxDBCommManager();
        internal readonly AxDBDeviceManager Devices = new AxDBDeviceManager();
        internal TestForm() { Controls.Add(Comm); Controls.Add(Devices); }
    }
    private sealed class Form1 : TestForm { }
    private sealed class Form2 : TestForm { }

    private sealed class FakePlc : IDisposable
    {
        private readonly TcpListener listener;
        private readonly Thread worker;
        private readonly bool fail;
        private readonly int wordValue;
        private TcpClient accepted;
        internal int Commands;
        internal int Writes;
        internal string Peer { get; private set; }
        internal FakePlc(bool fail, int wordValue = 7)
        {
            this.fail = fail;
            this.wordValue = wordValue;
            listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            Peer = "127.0.0.1:" + ((IPEndPoint)listener.LocalEndpoint).Port;
            worker = new Thread(Run) { IsBackground = true };
            worker.Start();
        }
        private void Run()
        {
            try
            {
                accepted = listener.AcceptTcpClient();
                using (NetworkStream stream = accepted.GetStream())
                {
                    var line = new StringBuilder();
                    int next;
                    while ((next = stream.ReadByte()) >= 0)
                    {
                        if (next != 13) { line.Append((char)next); continue; }
                        string command = line.ToString(); line.Length = 0;
                        Interlocked.Increment(ref Commands);
                        if (command.StartsWith("W", StringComparison.Ordinal)) Interlocked.Increment(ref Writes);
                        string response;
                        if (fail) response = "E0";
                        else if (command.StartsWith("RDS ", StringComparison.Ordinal))
                        {
                            int count = Int32.Parse(command.Split(' ')[2]);
                            var parts = new string[count];
                            for (int index = 0; index < count; index++) parts[index] = wordValue.ToString();
                            response = String.Join(" ", parts);
                        }
                        else response = command.StartsWith("RD MR", StringComparison.Ordinal) ? "1" : wordValue.ToString();
                        byte[] bytes = Encoding.ASCII.GetBytes(response + "\r\n");
                        stream.Write(bytes, 0, bytes.Length);
                    }
                }
            }
            catch (IOException) { }
            catch (SocketException) { }
            catch (ObjectDisposedException) { }
        }
        public void Dispose()
        {
            listener.Stop();
            if (accepted != null) accepted.Close();
            worker.Join(2000);
        }
    }
}
