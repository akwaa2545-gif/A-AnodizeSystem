using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Anodize.Plc;
using DATABUILDERAXLibLB;

[assembly: AssemblyVersion("1.0.0.0")]

namespace AxDATABUILDERAXLibLB
{
    public sealed class PlcFailureEventArgs : EventArgs
    {
        public Exception Error { get; private set; }
        public PlcFailureEventArgs(Exception error) { Error = error; }
    }

    public class AxDBTriggerManager : Control, ISupportInitialize
    {
        public void BeginInit() { }
        public void EndInit() { }
    }

    public class AxDBDeviceManager : Control, ISupportInitialize
    {
        private ManagedDevices snapshot;
        private AxDBCommManager communication;
        public event EventHandler AfterRead;
        public DBDevices Devices
        {
            get
            {
                if (snapshot == null || communication == null || !communication.Active)
                    throw new COMException("PLC values are unavailable while disconnected.");
                return snapshot.Capture();
            }
        }
        public void BeginInit() { }
        public void EndInit() { }
        internal void Bind(AxDBCommManager manager, int count)
        {
            communication = manager;
            snapshot = null;
        }
        internal void Publish(int[] values)
        {
            var replacement = new ManagedDevices(values.Length);
            replacement.Publish(values);
            snapshot = replacement;
            EventHandler handler = AfterRead;
            if (handler != null) handler(this, EventArgs.Empty);
        }
    }

    public class AxDBCommManager : Control, ISupportInitialize
    {
        public const string LibraryFreeContract = "ANODIZE_HOSTLINK_V1";
        private NativePlcClient client;
        private Form owner;
        private AxDBDeviceManager deviceManager;
        private DeviceAddress[] addresses;
        private System.Windows.Forms.Timer timer;
        private bool polling;
        private int generation;
        private string peer;
        public event EventHandler<PlcFailureEventArgs> ConnectionFailed;
        public string Peer { get { return peer; } set { if (Active) throw new InvalidOperationException("Disconnect before changing Peer."); peer = value; } }
        public bool Active { get { return client != null && client.IsConnected; } }
        public void BeginInit() { }
        public void EndInit() { }

        public void Connect()
        {
            if (IsDisposed) throw new ObjectDisposedException(GetType().Name);
            if (Active) return;
            try
            {
                bool simulation = Object.Equals(AppDomain.CurrentDomain.GetData("Anodize.QrSimulation"), true);
                if (simulation && (peer == null || !peer.StartsWith("127.0.0.1:", StringComparison.Ordinal)
                    || peer.LastIndexOf(':') != 9))
                    throw new InvalidOperationException("QR simulation requires a loopback peer.");
                PortableConfiguration config = simulation
                    ? new PortableConfiguration { Online = true }
                    : PortableConfiguration.Load();
                if (!config.Online) throw new COMException("Offline mode selected. Start in Online mode to connect to the PLC.");
                if (peer != null)
                {
                    int separator = peer.LastIndexOf(':');
                    if (separator < 1) throw new FormatException("Peer must be host:port.");
                    config.Host = peer.Substring(0, separator);
                    config.Port = Int32.Parse(peer.Substring(separator + 1), CultureInfo.InvariantCulture);
                }
                owner = FindForm();
                if (owner != null)
                {
                    if (owner.InvokeRequired) throw new InvalidOperationException("Connect must run on the form's UI thread.");
                    addresses = DeviceAddress.Load(owner.GetType().Name);
                    deviceManager = FindDeviceManager(owner);
                    if (deviceManager != null) deviceManager.Bind(this, addresses.Length);
                    IntPtr ensureHandle = owner.Handle;
                }
                var connecting = new NativePlcClient(config.Host, config.Port, config.TimeoutMs);
                try { connecting.Connect(); }
                catch { connecting.Disconnect(); throw; }
                client = connecting;
                generation++;
                if (owner != null && owner.GetType().Name == "Form1" && deviceManager != null)
                {
                    timer = new System.Windows.Forms.Timer { Interval = 200 };
                    timer.Tick += Poll;
                    timer.Start();
                }
            }
            catch (Exception error)
            {
                Disconnect();
                throw AsCommunicationError(error);
            }
        }

        public void Disconnect()
        {
            generation++;
            if (timer != null) { timer.Stop(); timer.Dispose(); timer = null; }
            NativePlcClient previous = client;
            client = null;
            polling = false;
            if (previous != null) previous.Disconnect();
        }

        // Scoped to the scanner's connection. Dashboard polling uses a different client.
        public void SetQrTrace(Action<string, string> trace)
        {
            if (client != null) client.Trace = trace;
        }

#if KEEP_TIME
        public void WriteKeepTime(int low, int high)
        {
            Execute(delegate(NativePlcClient current) { current.WriteWords(31, 230, new[] { low, high }); return 0; });
        }
#endif
        public int[] ReadQrWords()
        {
#if KEEP_TIME
            return Execute(delegate(NativePlcClient current) { return current.ReadWords(31, 230, 2); });
#else
            return Execute(delegate(NativePlcClient current) { return current.ReadWords(31, 230, 11); });
#endif
        }

        public int ReadDevice(DBPlcDevice kind, string number)
        {
            return Execute(delegate(NativePlcClient current) { return current.ReadDevice((int)kind, number); });
        }
        public void WriteDevice(DBPlcDevice kind, string number, int value)
        {
            Execute(delegate(NativePlcClient current) { current.WriteDevice((int)kind, number, value); return 0; });
        }
        public void ReadText(DBPlcDevice kind, string number, int length, ref string text)
        {
            text = Execute(delegate(NativePlcClient current) { return current.ReadText((int)kind, number, length); });
        }
        public void WriteText(DBPlcDevice kind, string number, int length, string text)
        {
            Execute(delegate(NativePlcClient current) { current.WriteText((int)kind, number, length, text); return 0; });
        }

        private T Execute<T>(Func<NativePlcClient, T> action)
        {
            try
            {
                NativePlcClient current = client;
                if (current == null) throw new IOException("PLC is disconnected.");
                return action(current);
            }
            catch (Exception error)
            {
                COMException failure = AsCommunicationError(error);
                Fail(failure);
                throw failure;
            }
        }

        private void Poll(object sender, EventArgs args)
        {
            if (polling || !Active || owner == null || owner.IsDisposed) return;
            polling = true;
            int epoch = generation;
            NativePlcClient current = client;
            ThreadPool.QueueUserWorkItem(delegate
            {
                int[] values = null;
                Exception failure = null;
                try { values = ReadSnapshot(current); }
                catch (Exception error) { failure = AsCommunicationError(error); }
                Post(delegate
                {
                    if (epoch != generation || IsDisposed) return;
                    polling = false;
                    if (failure != null) { Fail(failure); return; }
                    deviceManager.Publish(values);
                });
            });
        }

        private int[] ReadSnapshot(NativePlcClient current)
        {
            var values = new int[addresses.Length];
            for (int index = 0; index < addresses.Length;)
            {
                DeviceAddress address = addresses[index];
                if (address.Kind == 12)
                {
                    values[index++] = current.ReadDevice(address.Kind, address.Number.ToString(CultureInfo.InvariantCulture));
                    continue;
                }
                int count = 1;
                while (count < 120 && index + count < addresses.Length &&
                    addresses[index + count].Kind == address.Kind && addresses[index + count].Number == address.Number + count) count++;
                int[] batch = current.ReadWords(address.Kind, address.Number, count);
                if (batch.Length != count) throw new IOException("Incomplete PLC device snapshot.");
                Array.Copy(batch, 0, values, index, count);
                index += count;
            }
            return values;
        }


        private void Fail(Exception error)
        {
            Disconnect();
            if (owner != null && owner.InvokeRequired) { Post(delegate { RaiseFailure(error); }); return; }
            RaiseFailure(error);
        }
        private void RaiseFailure(Exception error)
        {
            EventHandler<PlcFailureEventArgs> handler = ConnectionFailed;
            if (handler != null) handler(this, new PlcFailureEventArgs(error));
        }
        private void Post(Action action)
        {
            Form form = owner;
            if (form == null || form.IsDisposed || !form.IsHandleCreated) return;
            try { form.BeginInvoke(action); }
            catch (InvalidOperationException) { if (!form.IsDisposed && form.IsHandleCreated) throw; }
        }
        private static COMException AsCommunicationError(Exception error)
        {
            return error as COMException ?? new COMException("PLC communication failed: " + error.Message, error);
        }
        private static AxDBDeviceManager FindDeviceManager(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                AxDBDeviceManager found = child as AxDBDeviceManager ?? FindDeviceManager(child);
                if (found != null) return found;
            }
            return null;
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing) Disconnect();
            base.Dispose(disposing);
        }
    }

    internal sealed class DeviceAddress
    {
        internal readonly int Kind;
        internal readonly int Number;
        private DeviceAddress(int kind, int number) { Kind = kind; Number = number; }
        internal static DeviceAddress[] Load(string form)
        {
            var result = new List<DeviceAddress>();
            Stream stream = typeof(DeviceAddress).Assembly.GetManifestResourceStream("device-map.csv");
            if (stream == null) throw new InvalidDataException("The PLC device map is missing.");
            using (var reader = new StreamReader(stream))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] fields = line.Split(',');
                    if (fields.Length != 4) throw new InvalidDataException("Invalid PLC device map row.");
                    if (fields[0] != form) continue;
                    int index = Int32.Parse(fields[1], CultureInfo.InvariantCulture);
                    int kind = Int32.Parse(fields[2], CultureInfo.InvariantCulture);
                    int number = Int32.Parse(fields[3], CultureInfo.InvariantCulture);
                    if (index != result.Count + 1 || (kind != 12 && kind != 18 && kind != 31) || number < 0 || number > (kind == 12 ? 63999 : 65534))
                        throw new InvalidDataException("The PLC device map has an invalid address or ordering.");
                    result.Add(new DeviceAddress(kind, number));
                }
            }
            if (result.Count == 0) throw new InvalidDataException("No PLC device map exists for " + form + ".");
            return result.ToArray();
        }
    }
}
