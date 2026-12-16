using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;

internal static class LibraryFreeOnlineSimulationTests
{
    [STAThread]
    private static int Main()
    {
        Environment.SetEnvironmentVariable("ANODIZE_PLC_MODE", "Online");
        using (var server = new FakePlc())
        {
            Assembly app = Assembly.LoadFrom(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "WindowsApp1.exe"));
            using (var form = (Form)Activator.CreateInstance(app.GetType("WindowsApp1.Form1", true)))
            {
                object communication = form.GetType().GetProperty("AxDBCommManager1",
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).GetValue(form, null);
                object devices = form.GetType().GetProperty("AxDBDeviceManager1",
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).GetValue(form, null);
                int callbacks = 0;
                devices.GetType().GetEvent("AfterRead").AddEventHandler(devices,
                    new EventHandler(delegate { callbacks++; }));
                var afterRead = (Delegate)devices.GetType().GetField("AfterRead",
                    BindingFlags.Instance | BindingFlags.NonPublic).GetValue(devices);
                if (afterRead.GetInvocationList().Length != 2 ||
                    afterRead.GetInvocationList()[0].Method.Name != "AxDBDeviceManager1_AfterRead")
                    throw new Exception("The original dashboard callback is not subscribed.");
                communication.GetType().GetProperty("Peer").SetValue(communication, server.Peer, null);
                form.GetType().GetMethod("Form1_Load", BindingFlags.Instance |
                    BindingFlags.Public | BindingFlags.NonPublic).Invoke(form, new object[] { form, EventArgs.Empty });
                var clock = Stopwatch.StartNew();
                while (clock.ElapsedMilliseconds < 15000 && callbacks < 1 &&
                    form.Controls.Find("OfflineStatus", true).Length == 0)
                {
                    Application.DoEvents();
                    Thread.Sleep(10);
                }
                if (form.Controls.Find("OfflineStatus", true).Length != 0)
                    throw new Exception("Original app entered Offline mode in fake Online simulation: " +
                        form.Controls.Find("OfflineStatus", true)[0].Text);
                if (callbacks < 1) throw new Exception("Original app did not complete an Online callback; commands=" + server.Commands);
                if (!(bool)communication.GetType().GetProperty("Active").GetValue(communication, null))
                    throw new Exception("Original app disconnected from fake PLC.");
                Control[] mode = form.Controls.Find("LabelMachineMode", true);
                Control[] target = form.Controls.Find("TextBoxTargetV1", true);
                Control[] status = form.Controls.Find("TextBoxStatus1", true);
                if (mode.Length != 1 || mode[0].Text != "MES MODE" ||
                    target.Length != 1 || target[0].Text != "1.00" ||
                    status.Length != 1 || status[0].Text != "charge")
                    throw new Exception("Original dashboard handler did not update from the PLC snapshot.");
                Console.WriteLine("PASS: original Online screen completed a callback against a local fake host-link PLC; commands=" +
                    server.Commands + ", simulated writes=" + server.Writes + ". No real PLC contacted.");
            }
            if (server.Error != null) throw new Exception("Fake PLC failed", server.Error);
        }
        return 0;
    }

    private sealed class FakePlc : IDisposable
    {
        private readonly TcpListener listener;
        private readonly Thread thread;
        private TcpClient socket;
        private int commands;
        private int writes;
        internal int Commands { get { return Interlocked.CompareExchange(ref commands, 0, 0); } }
        internal int Writes { get { return Interlocked.CompareExchange(ref writes, 0, 0); } }
        internal Exception Error;
        internal string Peer { get; private set; }

        internal FakePlc()
        {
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
                socket = listener.AcceptTcpClient();
                using (NetworkStream stream = socket.GetStream())
                {
                    var command = new StringBuilder();
                    int next;
                    while ((next = stream.ReadByte()) >= 0)
                    {
                        if (next != 13) { command.Append((char)next); continue; }
                        string request = command.ToString();
                        command.Length = 0;
                        Interlocked.Increment(ref commands);
                        string answer = Reply(request);
                        byte[] bytes = Encoding.ASCII.GetBytes(answer + "\r\n");
                        stream.Write(bytes, 0, bytes.Length);
                    }
                }
            }
            catch (IOException) { }
            catch (SocketException) { }
            catch (ObjectDisposedException) { }
            catch (Exception error) { Error = error; }
        }

        private string Reply(string command)
        {
            if (command.StartsWith("W", StringComparison.Ordinal))
            {
                Interlocked.Increment(ref writes);
                return "OK";
            }
            if (command.StartsWith("RDS ", StringComparison.Ordinal))
            {
                string[] parts = command.Split(' ');
                int count = Int32.Parse(parts[2]);
                var values = new string[count];
                string device = parts[1];
                int start = Int32.Parse(device.Substring(2, device.IndexOf('.') - 2));
                for (int index = 0; index < count; index++)
                    values[index] = device.StartsWith("DM", StringComparison.Ordinal) && start + index == 91 ? "11" :
                        device.StartsWith("DM", StringComparison.Ordinal) && start + index == 1001 ? "16256" :
                        device.StartsWith("DM", StringComparison.Ordinal) && start + index == 20 ? "23091" : "0";
                return String.Join(" ", values);
            }
            if (command.StartsWith("RD ", StringComparison.Ordinal)) return "0";
            throw new InvalidDataException("Unexpected PLC command: " + command);
        }

        public void Dispose()
        {
            listener.Stop();
            if (socket != null) socket.Close();
            thread.Join(2000);
        }
    }
}
