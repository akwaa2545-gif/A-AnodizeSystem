using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Anodize.Plc;

internal static class NativePlcClientTests
{
    public static int Main()
    {
        try
        {
            ReadWriteCommands();
            TextWordOrderAndTermination();
            TextWritePacking();
            RejectInvalidInput();
            RejectMalformedReply();
            RejectPlcError();
            Console.WriteLine("PASS: 6 protocol tests");
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }

    private static void ReadWriteCommands()
    {
        WithServer(new string[] {
            "RD DM10.U", "WR EM20.U 65535", "RD MR115", "WR MR200 1",
            "RDS DM30.U 3", "WRS EM40.U 2 1 65535"
        }, new string[] { "00042", "OK", "1", "OK", "00000 32768 65535", "OK" },
        delegate(NativePlcClient client)
        {
            Equal(42, client.ReadDevice(18, "10"));
            client.WriteDevice(31, "20", 65535);
            Equal(1, client.ReadDevice(12, "31"));
            client.WriteDevice(12, "32", 1);
            int[] words = client.ReadWords(18, 30, 3);
            Equal(3, words.Length);
            Equal(0, words[0]); Equal(32768, words[1]); Equal(65535, words[2]);
            client.WriteWords(31, 40, new int[] { 1, 65535 });
        });
        Console.WriteLine("PASS word commands and MR address mapping");
    }

    private static void TextWordOrderAndTermination()
    {
        WithServer(new string[] { "RDS DM20.U 2", "RDS EM10.U 2" },
            new string[] { "23091 0", "16706 17220" },
            delegate(NativePlcClient client)
            {
                Equal("Z3", client.ReadText(18, "20", 2));
                Equal("ABCD", client.ReadText(31, "10", 2));
            });
        Console.WriteLine("PASS text reads match vendor high-byte-first order");
    }

    private static void TextWritePacking()
    {
        WithServer(new string[] {
            "WRS EM10.U 3 16706 17152 0",
            "WRS EM30.U 2 16706 17152"
        }, new string[] { "OK", "OK" },
        delegate(NativePlcClient client)
        {
            client.WriteText(31, "10", 3, "ABC");
            client.WriteText(31, "30", 2, "ABCD");
            Throws<ArgumentException>(delegate { client.WriteText(31, "50", 2, "\u0e01"); });
            Throws<ArgumentException>(delegate { client.WriteText(31, "50", 2, "ABC\u0e01"); });
            Throws<ArgumentException>(delegate { client.WriteText(12, "50", 2, "ABC"); });
            Throws<ArgumentException>(delegate { client.ReadText(31, "50", 0); });
        });
        Console.WriteLine("PASS text writes encode ASCII and reject unsupported input before sending");
    }

    private static void RejectInvalidInput()
    {
        WithServer(new string[] { "RD DM0.U" }, new string[] { "0" },
        delegate(NativePlcClient client)
        {
            Throws<ArgumentException>(delegate { client.ReadDevice(18, "0\rWR DM1.U 1"); });
            Throws<ArgumentException>(delegate { client.ReadDevice(99, "0"); });
            Throws<ArgumentException>(delegate { client.ReadDevice(18, "-1"); });
            Throws<ArgumentException>(delegate { client.WriteDevice(18, "0", -1); });
            Throws<ArgumentException>(delegate { client.WriteDevice(18, "0", 65536); });
            Throws<ArgumentException>(delegate { client.WriteDevice(12, "0", 2); });
            Throws<ArgumentException>(delegate { client.ReadWords(18, 0, 121); });
            Throws<ArgumentException>(delegate { client.ReadWords(12, 0, 2); });
            Throws<ArgumentException>(delegate { client.ReadDevice(18, "65535"); });
            Throws<ArgumentException>(delegate { client.ReadDevice(31, "65535"); });
            Throws<ArgumentException>(delegate { client.ReadDevice(12, "64000"); });
            Throws<ArgumentException>(delegate { client.ReadWords(18, 65534, 2); });
            Throws<ArgumentException>(delegate { client.ReadWords(31, Int32.MaxValue, 2); });
            Throws<ArgumentException>(delegate { client.WriteWords(31, 65534, new int[] { 1, 2 }); });
            Equal(0, client.ReadDevice(18, "0"));
        });
        Console.WriteLine("PASS invalid arguments cause no network command");
    }

    private static void RejectMalformedReply()
    {
        WithServer(new string[] { "RDS EM0.U 2" }, new string[] { "1 65536" },
        delegate(NativePlcClient client)
        {
            Throws<IOException>(delegate { client.ReadWords(31, 0, 2); });
            Equal(false, client.IsConnected);
            Throws<InvalidOperationException>(delegate { client.ReadDevice(18, "0"); });
        });
        Console.WriteLine("PASS malformed reply disconnects");
    }

    private static void RejectPlcError()
    {
        WithServer(new string[] { "WR DM0.U 1" }, new string[] { "E1" },
        delegate(NativePlcClient client)
        {
            IOException error = Throws<IOException>(delegate { client.WriteDevice(18, "0", 1); });
            Equal(true, error.Message.Contains("E1"));
            Equal(false, client.IsConnected);
        });
        Console.WriteLine("PASS PLC error is surfaced without retry");
    }

    private static void WithServer(string[] commands, string[] replies, Action<NativePlcClient> test)
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        Exception serverError = null;
        var thread = new Thread(delegate()
        {
            try
            {
                using (TcpClient socket = listener.AcceptTcpClient())
                using (NetworkStream stream = socket.GetStream())
                {
                    stream.ReadTimeout = 3000;
                    for (int i = 0; i < commands.Length; i++)
                    {
                        Equal(commands[i], ReadCommand(stream));
                        byte[] bytes = Encoding.ASCII.GetBytes(replies[i] + "\r\n");
                        stream.Write(bytes, 0, bytes.Length);
                    }
                }
            }
            catch (Exception error) { serverError = error; }
        });
        thread.IsBackground = true;
        thread.Start();
        try
        {
            using (var client = new NativePlcClient("127.0.0.1", ((IPEndPoint)listener.LocalEndpoint).Port, 1000))
            {
                Equal(false, client.IsConnected);
                client.Connect();
                test(client);
            }
        }
        finally { listener.Stop(); if (!thread.Join(4000)) throw new Exception("Server did not finish"); }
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
        throw new IOException("EOF before command");
    }

    private static T Throws<T>(Action action) where T : Exception
    {
        try { action(); } catch (T error) { return error; }
        throw new Exception("Expected " + typeof(T).Name);
    }

    private static void Equal(object expected, object actual)
    {
        if (!Object.Equals(expected, actual)) throw new Exception("Expected " + expected + ", got " + actual);
    }
}
