using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

// Read-only gate for a library-free driver. It never loads KV COM+ or starts the application.
internal static class HostLinkReadProbe
{
    private const string OriginalHost = "192.168.251.1";
    private const int HostLinkPort = 8501;
    private const int TimeoutMs = 3000;

    [STAThread]
    private static int Main(string[] args)
    {
        string reportRoot = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "A-AnodizeSystem", "Diagnostics");
        string reportPath = Path.Combine(reportRoot, "HostLinkReadProbe-report.txt");
        bool noDialog = args != null && Array.IndexOf(args, "--no-dialog") >= 0;
        string message;
        int result;
        try
        {
            string host = SelectHost(args);
            int value = ReadStatus(host, HostLinkPort, TimeoutMs);
            message = "PASS: host-link read from " + host + ":" + HostLinkPort +
                " returned D91=" + value + ". No PLC write commands were sent.";
            result = 0;
        }
        catch (Exception error)
        {
            message = "FAIL: " + error.Message + Environment.NewLine +
                "This PLC/PC has not yet passed the library-free connection check.";
            result = 1;
        }
        try
        {
            Directory.CreateDirectory(reportRoot);
            File.WriteAllText(reportPath,
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) +
                Environment.NewLine + message + Environment.NewLine, Encoding.UTF8);
            message += Environment.NewLine + Environment.NewLine + "Report: " + reportPath;
        }
        catch (Exception error)
        {
            message += Environment.NewLine + "Could not save report: " + error.Message;
        }
        if (noDialog) Console.WriteLine(message);
        else MessageBox.Show(message, "A-Anodize host-link check", MessageBoxButtons.OK,
            result == 0 ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        return result;
    }

    internal static string SelectHost(string[] args)
    {
        if (args == null) throw new ArgumentNullException("args");
        if (args.Length == 0 || (args.Length == 1 && args[0] == "--no-dialog"))
            return OriginalHost;
        if (args.Length != 2 && !(args.Length == 3 && args[2] == "--no-dialog"))
            throw new ArgumentException("Usage: HostLinkReadProbe.exe [--host <IPv4>] [--no-dialog].");
        if (args[0] != "--host")
            throw new ArgumentException("Usage: HostLinkReadProbe.exe [--host <IPv4>] [--no-dialog].");
        IPAddress address;
        if (!IPAddress.TryParse(args[1], out address) || address.AddressFamily != AddressFamily.InterNetwork)
            throw new ArgumentException("Host must be a valid IPv4 address.");
        return address.ToString();
    }

    internal static int ReadStatus(string host, int port, int timeoutMs)
    {
        IPAddress address;
        if (!IPAddress.TryParse(host, out address) || address.AddressFamily != AddressFamily.InterNetwork)
            throw new ArgumentException("Host must be a valid IPv4 address.", "host");
        if (port < 1 || port > 65535 || timeoutMs < 1)
            throw new ArgumentOutOfRangeException("port", "Invalid port or timeout.");
        using (var client = new TcpClient())
        {
            IAsyncResult pending = client.BeginConnect(address, port, null, null);
            using (var wait = pending.AsyncWaitHandle)
                if (!wait.WaitOne(timeoutMs)) throw new IOException("PLC connection timed out.");
            client.EndConnect(pending);
            client.SendTimeout = timeoutMs;
            client.ReceiveTimeout = timeoutMs;
            using (NetworkStream stream = client.GetStream())
            {
                byte[] request = Encoding.ASCII.GetBytes("RD DM91.U\r");
                stream.Write(request, 0, request.Length);
                var response = new StringBuilder();
                while (response.Length < 16)
                {
                    int next = stream.ReadByte();
                    if (next < 0) throw new IOException("PLC closed the connection before replying.");
                    if (next == '\r')
                    {
                        if (stream.ReadByte() != '\n') throw new InvalidDataException("Invalid PLC response terminator.");
                        int value;
                        if (!Int32.TryParse(response.ToString(), NumberStyles.None,
                            CultureInfo.InvariantCulture, out value) || value > UInt16.MaxValue)
                            throw new InvalidDataException("PLC did not return a D91 word value.");
                        return value;
                    }
                    if (next < '0' || next > '9') throw new InvalidDataException("PLC rejected the D91 read.");
                    response.Append((char)next);
                }
                throw new InvalidDataException("PLC response was too long.");
            }
        }
    }
}
