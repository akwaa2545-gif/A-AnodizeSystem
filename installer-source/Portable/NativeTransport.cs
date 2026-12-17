using System;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;
using System.Text;

namespace Anodize.Plc
{
    /// <summary>One serialized, non-retrying TCP session for KEYENCE ASCII commands.</summary>
    public sealed class NativeTransport : IDisposable
    {
        private const int MaximumResponseBytes = 65536;
        private readonly object gate = new object();
        private readonly string host;
        private readonly int port;
        private readonly int timeoutMs;
        private TcpClient client;
        private NetworkStream stream;
        private bool disposed;

        internal Action<string, string> Trace { get; set; }

        private void Observe(string direction, string line)
        {
            var observer = Trace;
            if (observer == null) return;
            try { observer(direction, line); }
            catch (Exception error) { Debug.WriteLine(error.GetType().Name); }
        }

        public NativeTransport(string host, int port, int timeoutMs)
        {
            if (String.IsNullOrWhiteSpace(host) || host != host.Trim())
                throw new ArgumentException("A DNS host name or IPv4 address is required.", "host");
            UriHostNameType hostType = Uri.CheckHostName(host);
            if (hostType != UriHostNameType.Dns && hostType != UriHostNameType.IPv4)
                throw new ArgumentException("Invalid DNS host name or IPv4 address.", "host");
            if (port < 1 || port > 65535)
                throw new ArgumentOutOfRangeException("port", "Port must be between 1 and 65535.");
            if (timeoutMs < 1)
                throw new ArgumentOutOfRangeException("timeoutMs", "Timeout must be positive.");
            this.host = host;
            this.port = port;
            this.timeoutMs = timeoutMs;
        }

        public bool IsConnected
        {
            get { lock (gate) { return !disposed && client != null && stream != null; } }
        }

        public void Connect()
        {
            lock (gate)
            {
                ThrowIfDisposed();
                if (client != null) return;
                var connecting = new TcpClient();
                try
                {
                    IAsyncResult pending = connecting.BeginConnect(host, port, null, null);
                    using (var waitHandle = pending.AsyncWaitHandle)
                    {
                        if (!waitHandle.WaitOne(timeoutMs))
                            throw new IOException("PLC connection timed out.");
                        connecting.EndConnect(pending);
                    }
                    connecting.NoDelay = true;
                    stream = connecting.GetStream();
                    client = connecting;
                }
                catch
                {
                    connecting.Close();
                    throw;
                }
            }
        }

        public string Exchange(string command)
        {
            ValidateCommand(command);
            lock (gate)
            {
                ThrowIfDisposed();
                if (client == null || stream == null)
                    throw new InvalidOperationException("PLC is disconnected. Connect explicitly before sending.");
                try
                {
                    Stopwatch elapsed = Stopwatch.StartNew();
                    byte[] request = Encoding.ASCII.GetBytes(command + "\r");
                    stream.WriteTimeout = RemainingTimeout(elapsed);
                    stream.Write(request, 0, request.Length);
                    Observe("TX", command);
                    string response = ReadResponse(elapsed);
                    Observe("RX", response);
                    return response;
                }
                catch
                {
                    // A failed write may already have executed at the PLC. Never replay it.
                    // Discard this socket so delayed or partial replies cannot enter another request.
                    Disconnect();
                    throw;
                }
            }
        }

        private string ReadResponse(Stopwatch elapsed)
        {
            var response = new StringBuilder();
            var buffer = new byte[4096];
            bool awaitingLf = false;
            while (true)
            {
                stream.ReadTimeout = RemainingTimeout(elapsed);
                int count = stream.Read(buffer, 0, buffer.Length);
                if (count == 0)
                    throw new IOException("PLC closed the connection before a complete response.");
                for (int index = 0; index < count; index++)
                {
                    int value = buffer[index];
                    if (awaitingLf)
                    {
                        // Consume both bytes even when TCP splits the terminator across packets.
                        if (value != '\n')
                            throw new IOException("PLC response is missing the CRLF terminator.");
                        if (index != count - 1)
                            throw new IOException("PLC returned unexpected data after its response.");
                        return response.ToString();
                    }
                    if (value == '\r') { awaitingLf = true; continue; }
                    if (value < 32 || value > 126)
                        throw new IOException("PLC returned invalid ASCII response data.");
                    if (response.Length >= MaximumResponseBytes)
                        throw new IOException("PLC response exceeds the 64 KiB limit.");
                    response.Append((char)value);
                }
            }
        }

        private int RemainingTimeout(Stopwatch elapsed)
        {
            long remaining = timeoutMs - elapsed.ElapsedMilliseconds;
            if (remaining <= 0) throw new IOException("PLC exchange timed out.");
            return (int)remaining;
        }

        private static void ValidateCommand(string command)
        {
            if (String.IsNullOrWhiteSpace(command))
                throw new ArgumentException("Command must not be empty.", "command");
            if (command.Length > MaximumResponseBytes)
                throw new ArgumentException("Command exceeds the 64 KiB limit.", "command");
            foreach (char value in command)
                if (value < 32 || value > 126)
                    throw new ArgumentException("Command must contain printable ASCII without CR or LF.", "command");
        }

        private void ThrowIfDisposed()
        {
            if (disposed) throw new ObjectDisposedException("NativeTransport");
        }

        private void Disconnect()
        {
            TcpClient previous = client;
            client = null;
            stream = null;
            if (previous != null) previous.Close();
        }

        public void Dispose()
        {
            lock (gate)
            {
                if (disposed) return;
                disposed = true;
                Disconnect();
            }
        }
    }
}
