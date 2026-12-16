using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Anodize.Plc;

internal static class NativeTransportTests
{
    private static int passed;

    public static int Main()
    {
        try
        {
            Run("fragmented response", FragmentedResponse);
            Run("successive replies aligned", RepliesAligned);
            Run("reject injected and non-ASCII commands", InvalidCommands);
            Run("validate endpoint", InvalidEndpoints);
            Run("timeout disconnects without replay", TimeoutDisconnects);
            Run("oversized response disconnects", OversizedResponse);
            Run("EOF disconnects", EofDisconnects);
            Console.WriteLine("PASS: " + passed + " tests");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            return 1;
        }
    }

    private static void Run(string name, Action test)
    {
        test();
        passed++;
        Console.WriteLine("PASS " + name);
    }

    private static void FragmentedResponse()
    {
        WithServer(delegate(NetworkStream stream)
        {
            Equal("RD DM0.U", ReadCommand(stream));
            Send(stream, "00");
            Thread.Sleep(20);
            Send(stream, "123\r");
            Thread.Sleep(20);
            Send(stream, "\n");
        }, delegate(int port)
        {
            using (var transport = new NativeTransport("127.0.0.1", port, 1000))
            {
                True(!transport.IsConnected, "constructor must not connect");
                transport.Connect();
                Equal("00123", transport.Exchange("RD DM0.U"));
                True(transport.IsConnected, "successful exchange stays connected");
            }
        });
    }

    private static void RepliesAligned()
    {
        WithServer(delegate(NetworkStream stream)
        {
            Equal("RD DM0.U", ReadCommand(stream));
            Send(stream, "1\r\n");
            Equal("RD DM1.U", ReadCommand(stream));
            Send(stream, "2\r\n");
        }, delegate(int port)
        {
            using (var transport = new NativeTransport("127.0.0.1", port, 1000))
            {
                transport.Connect();
                Equal("1", transport.Exchange("RD DM0.U"));
                Equal("2", transport.Exchange("RD DM1.U"));
            }
        });
    }

    private static void InvalidCommands()
    {
        WithServer(delegate(NetworkStream stream)
        {
            Equal("RD DM0.U", ReadCommand(stream));
            Send(stream, "3\r\n");
        }, delegate(int port)
        {
            using (var transport = new NativeTransport("127.0.0.1", port, 1000))
            {
                transport.Connect();
                Throws<ArgumentException>(delegate { transport.Exchange("RD DM0\rWR DM1 9"); });
                Throws<ArgumentException>(delegate { transport.Exchange("RD DM0\n"); });
                Throws<ArgumentException>(delegate { transport.Exchange("RD \u00e9"); });
                Throws<ArgumentException>(delegate { transport.Exchange(""); });
                Equal("3", transport.Exchange("RD DM0.U"));
            }
        });
    }

    private static void InvalidEndpoints()
    {
        Throws<ArgumentException>(delegate { new NativeTransport(" ", 8500, 100); });
        Throws<ArgumentException>(delegate { new NativeTransport("a/b", 8500, 100); });
        Throws<ArgumentException>(delegate { new NativeTransport("127.0.0.1", 0, 100); });
        Throws<ArgumentException>(delegate { new NativeTransport("127.0.0.1", 65536, 100); });
        Throws<ArgumentException>(delegate { new NativeTransport("127.0.0.1", 8500, 0); });
    }

    private static void TimeoutDisconnects()
    {
        WithServer(delegate(NetworkStream stream)
        {
            Equal("WR DM0.U 1", ReadCommand(stream));
            Send(stream, "O");
            Thread.Sleep(250);
            Equal(-1, stream.ReadByte());
        }, delegate(int port)
        {
            using (var transport = new NativeTransport("127.0.0.1", port, 100))
            {
                transport.Connect();
                Throws<IOException>(delegate { transport.Exchange("WR DM0.U 1"); });
                True(!transport.IsConnected, "timeout must disconnect");
                Throws<InvalidOperationException>(delegate { transport.Exchange("RD DM0.U"); });
            }
        });
    }

    private static void OversizedResponse()
    {
        WithServer(delegate(NetworkStream stream)
        {
            ReadCommand(stream);
            Send(stream, new string('0', 65537));
        }, delegate(int port)
        {
            using (var transport = new NativeTransport("127.0.0.1", port, 2000))
            {
                transport.Connect();
                IOException error = Throws<IOException>(delegate { transport.Exchange("RD DM0.U"); });
                True(error.Message.Contains("64 KiB"), "oversize must fail for its size, not timeout");
                True(!transport.IsConnected, "oversize must disconnect");
            }
        });
    }

    private static void EofDisconnects()
    {
        WithServer(delegate(NetworkStream stream)
        {
            ReadCommand(stream);
            Send(stream, "partial");
        }, delegate(int port)
        {
            using (var transport = new NativeTransport("127.0.0.1", port, 1000))
            {
                transport.Connect();
                Throws<IOException>(delegate { transport.Exchange("RD DM0.U"); });
                True(!transport.IsConnected, "EOF must disconnect");
            }
        });
    }

    private static void WithServer(Action<NetworkStream> serve, Action<int> test)
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        Exception serverError = null;
        var thread = new Thread(delegate()
        {
            try
            {
                using (TcpClient client = listener.AcceptTcpClient())
                using (NetworkStream stream = client.GetStream())
                {
                    stream.ReadTimeout = 3000;
                    stream.WriteTimeout = 3000;
                    serve(stream);
                }
            }
            catch (Exception error) { serverError = error; }
        });
        thread.IsBackground = true;
        thread.Start();
        try { test(((IPEndPoint)listener.LocalEndpoint).Port); }
        finally
        {
            listener.Stop();
            if (!thread.Join(4000)) throw new Exception("Fake PLC thread did not finish");
        }
        if (serverError != null) throw new Exception("Fake PLC failed", serverError);
    }

    private static string ReadCommand(NetworkStream stream)
    {
        var result = new StringBuilder();
        int value;
        while ((value = stream.ReadByte()) != -1)
        {
            if (value == '\r') return result.ToString();
            result.Append((char)value);
        }
        throw new IOException("EOF before command terminator");
    }

    private static void Send(NetworkStream stream, string value)
    {
        byte[] bytes = Encoding.ASCII.GetBytes(value);
        stream.Write(bytes, 0, bytes.Length);
    }

    private static T Throws<T>(Action action) where T : Exception
    {
        try { action(); }
        catch (T error) { return error; }
        throw new Exception("Expected " + typeof(T).Name);
    }

    private static void True(bool value, string message)
    {
        if (!value) throw new Exception(message);
    }

    private static void Equal(object expected, object actual)
    {
        if (!Object.Equals(expected, actual))
            throw new Exception("Expected " + expected + ", got " + actual);
    }
}
