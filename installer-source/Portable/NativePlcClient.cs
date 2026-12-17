using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace Anodize.Plc
{
    /// <summary>KV ASCII host-link operations. Calls never retry after an uncertain result.</summary>
    public sealed class NativePlcClient : IDisposable
    {
        private readonly object gate = new object();
        private readonly string host;
        private readonly int port;
        private readonly int timeoutMs;
        private NativeTransport transport;
        private bool disposed;

        public NativePlcClient(string host, int port, int timeoutMs)
        {
            transport = new NativeTransport(host, port, timeoutMs);
            this.host = host;
            this.port = port;
            this.timeoutMs = timeoutMs;
        }

        internal Action<string, string> Trace
        {
            set { lock (gate) { if (transport != null) transport.Trace = value; } }
        }

        public bool IsConnected
        {
            get { lock (gate) { return !disposed && transport != null && transport.IsConnected; } }
        }

        public void Connect()
        {
            lock (gate)
            {
                ThrowIfDisposed();
                if (transport == null) transport = new NativeTransport(host, port, timeoutMs);
                transport.Connect();
            }
        }

        public void Disconnect()
        {
            lock (gate)
            {
                NativeTransport previous = transport;
                transport = null;
                if (previous != null) previous.Dispose();
            }
        }

        public int ReadDevice(int kind, string no)
        {
            string address = Address(kind, ParseAddress(no));
            lock (gate)
            {
                string reply = Exchange("RD " + address);
                return ParseValue(reply, kind == 12 ? 1 : 65535);
            }
        }

        public void WriteDevice(int kind, string no, int value)
        {
            string address = Address(kind, ParseAddress(no));
            ValidateValue(value, kind == 12 ? 1 : 65535);
            lock (gate) { ExpectOk(Exchange("WR " + address + " " + Number(value))); }
        }

        public int[] ReadWords(int kind, int start, int count)
        {
            ValidateBatch(kind, start, count);
            lock (gate)
            {
                string reply = Exchange("RDS " + Address(kind, start) + " " + Number(count));
                string[] tokens = reply.Split(new char[] { ' ' }, StringSplitOptions.None);
                if (tokens.Length != count) throw InvalidReply(reply);
                var result = new int[count];
                for (int i = 0; i < count; i++) result[i] = ParseValue(tokens[i], 65535);
                return result;
            }
        }

        public void WriteWords(int kind, int start, int[] values)
        {
            if (values == null) throw new ArgumentNullException("values");
            // Snapshot the caller's data before validation and transmission.
            int[] snapshot = (int[])values.Clone();
            ValidateBatch(kind, start, snapshot.Length);
            var command = new StringBuilder("WRS " + Address(kind, start) + " " + Number(snapshot.Length));
            foreach (int value in snapshot)
            {
                ValidateValue(value, 65535);
                command.Append(' ').Append(Number(value));
            }
            lock (gate) { ExpectOk(Exchange(command.ToString())); }
        }

        public string ReadText(int kind, string no, int length)
        {
            ValidateTextRange(kind, length);
            int[] words = ReadWords(kind, ParseAddress(no), length);
            return DecodeTextWords(words);
        }

        internal static string DecodeTextWords(int[] words)
        {
            if (words == null) throw new ArgumentNullException("words");
            var result = new StringBuilder(words.Length * 2);
            foreach (int word in words)
            {
                int high = word >> 8;
                int low = word & 255;
                if (high == 0) break;
                result.Append(AsciiCharacter(high));
                if (low == 0) break;
                result.Append(AsciiCharacter(low));
            }
            return result.ToString();
        }

        public void WriteText(int kind, string no, int length, string value)
        {
            ValidateTextRange(kind, length);
            if (value == null) throw new ArgumentNullException("value");
            int start = ParseAddress(no);
            foreach (char character in value)
                if (character < 32 || character > 126)
                    throw new ArgumentException("Only verified printable ASCII text can be written to the PLC.", "value");
            int[] words = new int[length];
            int characters = Math.Min(value.Length, length * 2 - 1);
            for (int index = 0; index < characters; index++)
            {
                char character = value[index];
                int word = index / 2;
                if (index % 2 == 0) words[word] |= character << 8;
                else words[word] |= character;
            }
            WriteWords(kind, start, words);
        }

        private static char AsciiCharacter(int value)
        {
            if (value < 32 || value > 126)
                throw new InvalidDataException("PLC text contains an unverified character encoding.");
            return (char)value;
        }

        private static void ValidateTextRange(int kind, int length)
        {
            if (kind != 18 && kind != 31)
                throw new ArgumentException("Text requires a DM or EM word device.", "kind");
            if (length < 1 || length > 120)
                throw new ArgumentOutOfRangeException("length", "Verified text operations support 1 to 120 words.");
        }

        private string Exchange(string command)
        {
            ThrowIfDisposed();
            if (transport == null || !transport.IsConnected)
                throw new InvalidOperationException("PLC is disconnected. Connect explicitly before sending.");
            string reply = transport.Exchange(command);
            if (reply.StartsWith("E", StringComparison.Ordinal))
            {
                Disconnect();
                throw new IOException("PLC rejected the command: " + reply);
            }
            return reply;
        }

        private int ParseValue(string token, int maximum)
        {
            int value;
            if (token.Length == 0 || !Int32.TryParse(token, NumberStyles.None,
                CultureInfo.InvariantCulture, out value) || value > maximum)
                throw InvalidReply(token);
            return value;
        }

        private void ExpectOk(string reply)
        {
            if (reply != "OK") throw InvalidReply(reply);
        }

        private IOException InvalidReply(string reply)
        {
            Disconnect();
            return new IOException("Invalid PLC response: " + reply);
        }

        private static int ParseAddress(string no)
        {
            int value;
            if (String.IsNullOrEmpty(no) || !Int32.TryParse(no, NumberStyles.None,
                CultureInfo.InvariantCulture, out value))
                throw new ArgumentException("Device number must be nonnegative decimal digits.", "no");
            return value;
        }

        private static string Address(int kind, int number)
        {
            ValidateAddress(kind, number);
            if (kind == 18) return "DM" + Number(number) + ".U";
            if (kind == 31) return "EM" + Number(number) + ".U";
            if (kind == 12)
            {
                long relay = ((long)number / 16) * 100 + number % 16;
                return "MR" + relay.ToString(CultureInfo.InvariantCulture);
            }
            throw new ArgumentException("Only DM (18), EM (31), and MR (12) are supported.", "kind");
        }

        private static void ValidateBatch(int kind, int start, int count)
        {
            if (kind != 18 && kind != 31)
                throw new ArgumentException("Word batches support only DM (18) and EM (31).", "kind");
            if (count < 1 || count > 120)
                throw new ArgumentOutOfRangeException("count", "A batch must contain 1 to 120 valid word addresses.");
            ValidateAddress(kind, start);
            if ((long)start + count - 1 > 65534)
                throw new ArgumentOutOfRangeException("count", "Word batch extends beyond address 65534.");
        }

        private static void ValidateAddress(int kind, int number)
        {
            if (kind != 18 && kind != 31 && kind != 12)
                throw new ArgumentException("Only DM (18), EM (31), and MR (12) are supported.", "kind");
            int maximum = kind == 12 ? 63999 : 65534;
            if (number < 0 || number > maximum)
                throw new ArgumentOutOfRangeException("number", "Device address is outside the KV-7500 range.");
        }

        private static void ValidateValue(int value, int maximum)
        {
            if (value < 0 || value > maximum)
                throw new ArgumentOutOfRangeException("value", "Device value is outside the permitted unsigned range.");
        }

        private static string Number(int value) { return value.ToString(CultureInfo.InvariantCulture); }

        private void ThrowIfDisposed()
        {
            if (disposed) throw new ObjectDisposedException("NativePlcClient");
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
