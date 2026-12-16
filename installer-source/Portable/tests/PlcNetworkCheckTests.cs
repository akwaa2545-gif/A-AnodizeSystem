using System;
using System.Net;
using System.Net.Sockets;

internal static class PlcNetworkCheckTests
{
    private static int Main()
    {
        if (PlcNetworkCheck.SelectHost(new string[0]) != "192.168.251.1")
            throw new Exception("The original endpoint must be the default.");
        if (PlcNetworkCheck.SelectHost(new[] { "--host", "10.249.166.12" }) != "10.249.166.12")
            throw new Exception("Explicit host selection failed.");
        try { PlcNetworkCheck.SelectHost(new[] { "--host", "bad\rWR DM1 1" }); }
        catch (ArgumentException) { goto valid; }
        throw new Exception("Invalid host was accepted.");
    valid:
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;
        if (PlcNetworkCheck.ProbeTcp("127.0.0.1", port, 1000) != "OPEN")
            throw new Exception("Open TCP port was not detected.");
        listener.Stop();
        string closed = PlcNetworkCheck.ProbeTcp("127.0.0.1", port, 1000);
        if (closed == "OPEN")
            throw new Exception("Closed TCP port was incorrectly reported OPEN.");
        if (!PlcNetworkCheck.Summary("CHECK FAILED: invalid host").Contains("invalid host"))
            throw new Exception("The dialog hid a diagnostic failure.");
        Console.WriteLine("PASS: read-only PLC network diagnostic tests.");
        return 0;
    }
}
