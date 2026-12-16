using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

// Network-only diagnosis. No PLC write command is constructed or sent here.
internal static class PlcNetworkCheck
{
    private const string OriginalHost = "192.168.251.1";
    private const int TimeoutMs = 3000;

    [STAThread]
    private static int Main(string[] args)
    {
        bool noDialog = args != null && Array.IndexOf(args, "--no-dialog") >= 0;
        string report;
        bool passed = false;
        try
        {
            string host = SelectHost(args);
            report = Run(host, out passed);
        }
        catch (Exception error) { report = "CHECK FAILED: " + error; }
        string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "A-AnodizeSystem", "Diagnostics", "PLCNetworkCheck-report.txt");
        bool saved = false;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, report, Encoding.UTF8);
            saved = true;
        }
        catch (Exception error) { report += Environment.NewLine + "Could not save report: " + error.Message; }
        if (noDialog) Console.WriteLine(report);
        else
        {
            string summary = Summary(report) + Environment.NewLine + Environment.NewLine +
                (saved ? "Report: " + path + Environment.NewLine : "") +
                "No PLC write commands were sent.";
            MessageBox.Show(summary, "A-Anodize PLC network check", MessageBoxButtons.OK,
                passed ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }
        return passed ? 0 : 1;
    }

    internal static string SelectHost(string[] args)
    {
        if (args == null) throw new ArgumentNullException("args");
        if (args.Length == 0 || (args.Length == 1 && args[0] == "--no-dialog")) return OriginalHost;
        if ((args.Length != 2 && !(args.Length == 3 && args[2] == "--no-dialog")) || args[0] != "--host")
            throw new ArgumentException("Usage: PlcNetworkCheck.exe [--host <IPv4>] [--no-dialog].");
        IPAddress address;
        if (!IPAddress.TryParse(args[1], out address) || address.AddressFamily != AddressFamily.InterNetwork)
            throw new ArgumentException("Host must be a valid IPv4 address.");
        return address.ToString();
    }

    internal static string ProbeTcp(string host, int port, int timeoutMs)
    {
        IPAddress address;
        if (!IPAddress.TryParse(host, out address) || address.AddressFamily != AddressFamily.InterNetwork)
            throw new ArgumentException("Host must be a valid IPv4 address.", "host");
        if (port < 1 || port > 65535 || timeoutMs < 1)
            throw new ArgumentOutOfRangeException("port", "Invalid port or timeout.");
        using (var client = new TcpClient())
        {
            try
            {
                IAsyncResult pending = client.BeginConnect(address, port, null, null);
                using (var wait = pending.AsyncWaitHandle)
                    if (!wait.WaitOne(timeoutMs)) return "TIMEOUT";
                client.EndConnect(pending);
                return "OPEN";
            }
            catch (SocketException error)
            {
                if (error.SocketErrorCode == SocketError.ConnectionRefused) return "REFUSED";
                if (error.SocketErrorCode == SocketError.TimedOut) return "TIMEOUT";
                return "SOCKET ERROR " + error.SocketErrorCode;
            }
        }
    }

    private static string Run(string host, out bool passed)
    {
        passed = false;
        var report = new StringBuilder();
        report.AppendLine("A-Anodize read-only PLC network check");
        report.AppendLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
        report.AppendLine("Original application PLC address: 192.168.251.1:8500");
        report.AppendLine("Checking host: " + host);
        report.AppendLine("Local IPv4 adapters:");
        NetworkInterface[] adapters;
        try { adapters = NetworkInterface.GetAllNetworkInterfaces(); }
        catch (Exception error)
        {
            report.AppendLine("  Adapter list unavailable: " + error.Message);
            adapters = new NetworkInterface[0];
        }
        foreach (NetworkInterface adapter in adapters)
        {
            try
            {
                if (adapter.OperationalStatus != OperationalStatus.Up) continue;
                foreach (UnicastIPAddressInformation address in adapter.GetIPProperties().UnicastAddresses)
                {
                    if (address.Address.AddressFamily != AddressFamily.InterNetwork || IPAddress.IsLoopback(address.Address))
                        continue;
                    report.AppendLine("  " + adapter.Name + " = " + address.Address +
                        " mask " + address.IPv4Mask);
                }
            }
            catch (Exception error) { report.AppendLine("  " + adapter.Name + " = unavailable: " + error.Message); }
        }
        string vendor = CheckPort(host, 8500);
        string hostLink = CheckPort(host, 8501);
        report.AppendLine("TCP 8500 (original KV COM+ endpoint): " + vendor);
        report.AppendLine("TCP 8501 (library-free host-link): " + hostLink);
        if (hostLink == "OPEN")
        {
            try
            {
                int value = HostLinkReadProbe.ReadStatus(host, 8501, TimeoutMs);
                report.AppendLine("D91 read: PASS (value " + value + ")");
                passed = true;
            }
            catch (Exception error) { report.AppendLine("D91 read: FAIL (" + error.Message + ")"); }
        }
        else report.AppendLine("D91 read: NOT ATTEMPTED (TCP 8501 was not open)");
        report.AppendLine("No PLC write commands were sent.");
        return report.ToString();
    }

    private static string CheckPort(string host, int port)
    {
        try { return ProbeTcp(host, port, TimeoutMs); }
        catch (Exception error) { return "CHECK ERROR (" + error.Message + ")"; }
    }

    internal static string Summary(string report)
    {
        string[] lines = report.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
        var summary = new StringBuilder();
        foreach (string line in lines)
            if (line.StartsWith("CHECK FAILED:", StringComparison.Ordinal) ||
                line.StartsWith("Could not save report:", StringComparison.Ordinal) ||
                line.StartsWith("Checking host:", StringComparison.Ordinal) ||
                line.StartsWith("  ", StringComparison.Ordinal) || line.StartsWith("TCP ", StringComparison.Ordinal) ||
                line.StartsWith("D91 read:", StringComparison.Ordinal)) summary.AppendLine(line);
        return summary.ToString();
    }
}
