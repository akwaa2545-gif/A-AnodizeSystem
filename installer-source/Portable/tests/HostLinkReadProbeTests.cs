using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

internal static class HostLinkReadProbeTests
{
    private static int Main()
    {
        if (HostLinkReadProbe.SelectHost(new string[0]) != "192.168.251.1")
            throw new Exception("The original PLC address must be the default.");
        if (HostLinkReadProbe.SelectHost(new[] { "--host", "10.249.166.12" }) != "10.249.166.12")
            throw new Exception("An explicit test PLC address was not selected.");
        ExpectInvalid(new[] { "--host", "10.249.166.12\rWR DM1 1" });
        ExpectInvalid(new[] { "--host", "not-an-ip" });
        ExpectInvalid(new[] { "--port", "8500" });

        using (var server = new ReadOnlyServer("00014\r\n"))
        {
            int value = HostLinkReadProbe.ReadStatus("127.0.0.1", server.Port, 2000);
            if (value != 14 || server.Command != "RD DM91.U\r")
                throw new Exception("The probe did not make exactly one read-only D91 request.");
        }
        using (var server = new ReadOnlyServer("E1\r\n"))
        {
            try { HostLinkReadProbe.ReadStatus("127.0.0.1", server.Port, 2000); }
            catch (InvalidDataException) { Console.WriteLine("PASS: library-free read-only probe tests"); return 0; }
            throw new Exception("PLC error reply was accepted as a status value.");
        }
    }

    private static void ExpectInvalid(string[] args)
    {
        try { HostLinkReadProbe.SelectHost(args); }
        catch (ArgumentException) { return; }
        throw new Exception("Invalid command line was accepted.");
    }

    private sealed class ReadOnlyServer : IDisposable
    {
        private readonly TcpListener listener;
        private readonly Thread worker;
        private readonly string response;
        internal string Command;
        internal int Port { get { return ((IPEndPoint)listener.LocalEndpoint).Port; } }

        internal ReadOnlyServer(string response)
        {
            this.response = response;
            listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            worker = new Thread(Serve) { IsBackground = true };
            worker.Start();
        }

        private void Serve()
        {
            try
            {
                using (TcpClient client = listener.AcceptTcpClient())
                using (NetworkStream stream = client.GetStream())
                {
                    var request = new StringBuilder();
                    int next;
                    while ((next = stream.ReadByte()) >= 0)
                    {
                        request.Append((char)next);
                        if (next == '\r') break;
                    }
                    Command = request.ToString();
                    byte[] reply = Encoding.ASCII.GetBytes(response);
                    stream.Write(reply, 0, reply.Length);
                }
            }
            catch (SocketException) { }
            catch (ObjectDisposedException) { }
        }

        public void Dispose()
        {
            listener.Stop();
            if (!worker.Join(3000)) throw new Exception("The fake PLC did not stop.");
        }
    }
}
