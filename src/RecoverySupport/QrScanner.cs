using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using AxDATABUILDERAXLibLB;
using DATABUILDERAXLibLB;

namespace Anodize.Startup
{
    // Calls are scoped to the QR form only. Each original driver call still runs once.
    public static class QrScanner
    {
        private sealed class Input
        {
            internal readonly StringBuilder Keys = new StringBuilder();
            internal int Dropped;
            internal bool Ended;
            internal bool Truncated;
            internal QrScanLog Log;
        }

        private static readonly ConditionalWeakTable<Form, Input> Inputs = new ConditionalWeakTable<Form, Input>();

        public static int Gate(AxDBCommManager plc, DBPlcDevice kind, string number,
#if KEEP_TIME
            Form form, KeyPressEventArgs key, ref string buffer)
#else
            Form form, KeyPressEventArgs key, string buffer)
#endif
        {
            Input state = Inputs.GetOrCreateValue(form);
            bool enter = key.KeyChar == '\r';
            if (enter)
            {
                state.Log = Start(state, buffer);
                state.Log.Begin("M9006", "Read M9006");
#if LIBRARY_FREE
                plc.SetQrTrace(state.Log.Wire);
#endif
            }
            int gate = plc.ReadDevice(kind, number);
            if (!enter)
            {
                state.Ended = false;
                if (state.Keys.Length < 4096) state.Keys.Append(key.KeyChar);
                else state.Truncated = true;
                if (gate != 1)
                {
                    state.Dropped++;
                    QrMonitor.Preview(form, state.Keys.ToString());
                }
                return gate;
            }

            var log = state.Log;
            log.End(gate == 1 ? "Ready (1)" : "Blocked (" + gate + ")");
            log.Add("M9006=" + gate);
            if (gate != 1)
            {
                if (state.Dropped > 0) log.BlockedInput = state.Keys.ToString();
#if KEEP_TIME
                buffer = "";
#endif
                Finish(form, plc, "BLOCKED M9006=" + gate, "Scan blocked" +
                    (state.Truncated ? " | Preview truncated" : ""), true);
                Inputs.GetOrCreateValue(form).Ended = true;
                return gate;
            }
#if KEEP_TIME
            // ถ้า M9006 ปิดระหว่างสแกน จุดทศนิยมอาจหาย ทำให้ค่าเวลาเปลี่ยนไป
            if (state.Dropped > 0)
            {
                log.BlockedInput = state.Keys.ToString();
                buffer = "";
                Finish(form, plc, "REJECT interrupted_input", "Incomplete scan, please rescan" +
                    (state.Truncated ? " | Preview truncated" : ""), true);
                return 0;
            }
#endif
            if (String.IsNullOrEmpty(buffer))
            {
                // An empty Enter must not split a null buffer or clear any PLC words.
                Finish(form, plc, "REJECT empty_input", "Empty QR input", true);
                return 0;
            }
            if (log.FieldCount != 42 && log.FieldCount != 43)
                log.Add("REJECT field_count expected=42_or_43 legacy_clear=E1-E200");
            log.Operation = "scan processing";
            return gate;
        }

        private static QrScanLog Start(Input state, string buffer)
        {
            var log = new QrScanLog(buffer);
            if (state.Dropped > 0)
                log.Add("M9006 ignored_keys=" + state.Dropped + " keyboard=" + QrScanLog.Quote(state.Keys.ToString()) +
                    (state.Truncated ? " keyboard_truncated=true" : ""));
            return log;
        }

        public static void Timeout(Form form, string buffer)
        {
            if (String.IsNullOrEmpty(buffer)) return;
            var state = Inputs.GetOrCreateValue(form);
            Inputs.Remove(form);
            if (state.Ended) return;
            var log = Start(state, buffer);
            log.Add("TIMEOUT incomplete input discarded");
            log.Publish(form, "Timed out before Enter", true);
        }

        public static void RejectText(Form form, AxDBCommManager plc)
        {
#if KEEP_TIME
            Finish(form, plc, "REJECT field28 expected=nonnegative_decimal", "Invalid Keep Time", true);
#else
            Finish(form, plc, "REJECT field28 expected=0-21_printable_ASCII", "Invalid text field", true);
#endif
        }

#if KEEP_TIME
        private static bool TryKeepTime(string text, out float time)
        {
            time = 0;
            if (String.IsNullOrEmpty(text)) return false;
            bool nonzero = false;
            foreach (char c in text)
            {
                if (c == '.') continue;
                if (c < '0' || c > '9') return false;
                if (c != '0') nonzero = true;
            }
            // ปฏิเสธค่าที่เกินช่วง Float หรือเล็กจนถูกแปลงเป็นศูนย์
            return Single.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out time)
                && !Single.IsInfinity(time) && !Single.IsNaN(time) && (time != 0 || !nonzero);
        }

        public static bool ValidateKeepTime(string text)
        {
            float time;
            return TryKeepTime(text, out time);
        }

        public static void WriteKeepTime(AxDBCommManager plc, string text, Form form)
        {
            float time;
            if (!TryKeepTime(text, out time)) throw new FormatException("Invalid Keep Time");
            // HMI อ่าน Float 32 บิต เรียงคำต่ำที่ E230 และคำสูงที่ E231 เช่นเดียวกับ E228-E229
            uint bits = BitConverter.ToUInt32(BitConverter.GetBytes(time), 0);
            int low = (int)(bits & 65535), high = (int)(bits >> 16);
            var log = Inputs.GetOrCreateValue(form).Log;
            log.Operation = "WRITE E230";
            string call = "WRITE E230 words=2 float=" + time.ToString("R", CultureInfo.InvariantCulture);
            log.Add(call);
#if LIBRARY_FREE
            log.SentBits = bits;
            log.Begin("E230", call);
            plc.WriteKeepTime(low, high);
            log.End("Driver returned");
            log.Operation = "scan processing";
#else
            WriteDevice(plc, DBPlcDevice.DKV8K_EM, "230", low, form);
            WriteDevice(plc, DBPlcDevice.DKV8K_EM, "231", high, form);
#endif
        }
#endif

        public static bool NumericWarning(string message, Form form)
        {
            var log = Inputs.GetOrCreateValue(form).Log;
            if (log != null)
            {
                log.SkippedNumbers++;
                log.Add("SKIP numeric " + QrScanLog.Quote(message));
            }
            return !QrScanLog.IsSimulation;
        }

        public static void WriteText(AxDBCommManager plc, DBPlcDevice kind, string number,
            int words, string text, Form form)
        {
            var log = Inputs.GetOrCreateValue(form).Log;
            log.Operation = "WRITE E" + number;
            string call = log.Operation + " words=" + words + " text=" + QrScanLog.Quote(text);
            log.Add(call);
            log.Begin("E" + number, call);
            plc.WriteText(kind, number, words, text);
            log.End("Driver returned");
            log.Operation = "scan processing";
#if !KEEP_TIME
            if (number == "230") log.Sent = text;
#endif
#if !LIBRARY_FREE
            log.Add("DRIVER returned E" + number);
#endif
        }

        public static void WriteDevice(AxDBCommManager plc, DBPlcDevice kind, string number,
            int value, Form form)
        {
            var log = Inputs.GetOrCreateValue(form).Log;
            bool relay = (int)kind == 12;
            log.Operation = "WRITE " + (relay ? "M" : "E") + number;
            string call = log.Operation + " value=" + value;
            log.Add(call);
            log.Begin((relay ? "M" : "E") + number, call);
            plc.WriteDevice(kind, number, value);
            log.End("Driver returned");
            log.Operation = "scan processing";
#if !LIBRARY_FREE
            log.Add("DRIVER returned " + (relay ? "M" : "E") + number);
#endif
            if (relay && number == "9003" && value == 0)
            {
                log.Released = true;
#if LIBRARY_FREE
#if KEEP_TIME
                const string range = "E230-E231";
#else
                const string range = "E230-E240";
#endif
                log.Operation = "READBACK " + range;
                log.Begin("E230", "Read " + range);
                int[] actual = plc.ReadQrWords();
                CheckReadback(form, plc, log, actual);
#else
                Finish(form, plc, "COMPLETE driver_returned no_readback", "Driver returned   |   No readback", false);
#endif
            }
            else if (!relay && number == "200" && log.FieldCount != 42 && log.FieldCount != 43)
                Finish(form, plc, "CLEARED E1-E200", "Wrong field count   |   200 words cleared", true);
        }

#if LIBRARY_FREE
        private static void CheckReadback(Form form, AxDBCommManager plc, QrScanLog log, int[] actual)
        {
#if KEEP_TIME
            if (actual.Length != 2) throw new InvalidOperationException("Expected two Keep Time words.");
            uint bits = (uint)actual[0] | ((uint)actual[1] << 16);
            bool match = bits == log.SentBits;
            string result = match ? "MATCH" : "MISMATCH";
            string observed = BitConverter.ToSingle(BitConverter.GetBytes(bits), 0).ToString("R", CultureInfo.InvariantCulture);
            string expected = BitConverter.ToSingle(BitConverter.GetBytes(log.SentBits), 0).ToString("R", CultureInfo.InvariantCulture);
            string difference = (bits & 65535) != (log.SentBits & 65535) ? "E230" : "E231";
            log.End(result + "   |   Read " + observed + (match ? "" : "   |   First difference " + difference));
            log.Add("READBACK " + result + " E230-E231 expected=" + expected +
                " actual=" + observed + (match ? "" : " first_difference=" + difference));
#else
            bool match = log.Sent != null && actual.Length == 11;
            string text = log.Sent ?? "";
            int firstDifference = -1;
            var display = new StringBuilder();
            bool terminated = false;
            for (int i = 0; i < actual.Length; i++)
            {
                int expected = i * 2 < text.Length ? text[i * 2] << 8 : 0;
                if (i * 2 + 1 < text.Length) expected |= text[i * 2 + 1];
                if (actual[i] != expected)
                {
                    if (firstDifference == -1) firstDifference = 230 + i;
                    match = false;
                }
                for (int shift = 8; shift >= 0 && !terminated; shift -= 8)
                {
                    int value = (actual[i] >> shift) & 255;
                    if (value == 0) terminated = true;
                    else display.Append((char)value);
                }
            }
            string result = match ? "MATCH" : "MISMATCH";
            string observed = QrScanLog.Quote(display.ToString());
            log.End(result + "   |   Read " + (display.Length == 0 ? "(empty)" : observed) +
                (firstDifference < 0 ? "" : "   |   First difference E" + firstDifference));
            log.Add("READBACK " + result + " E230-E240 expected=" + QrScanLog.Quote(log.Sent) +
                " actual=" + observed + (firstDifference < 0 ? "" : " first_difference=E" + firstDifference));
#endif
            Finish(form, plc, "COMPLETE writes_and_readback", match ? "Scan complete" : "Readback mismatch", !match);
        }
#endif

        public static void Failed(Form form, AxDBCommManager plc, string buffer, Exception error)
        {
            var state = Inputs.GetOrCreateValue(form);
            var log = state.Log ?? Start(state, buffer);
            if (state.Log == null) log.Begin("M9006", "Read M9006");
            state.Log = log;
            string cause = error.GetBaseException().Message;
            log.End("Failed   |   " + QrScanLog.Quote(cause), true);
            string status = log.Released ? "Readback failed after writes" :
                log.Operation.StartsWith("WRITE ", StringComparison.Ordinal) ? "PLC write failed" : "Scan failed";
            Finish(form, plc, "ERROR " + log.Operation + " code=0x" + error.HResult.ToString("X8") +
                " message=" + QrScanLog.Quote(error.Message) + " cause=" + QrScanLog.Quote(cause),
                status, true);
        }

        private static void Finish(Form form, AxDBCommManager plc, string line, string status, bool problem)
        {
            var state = Inputs.GetOrCreateValue(form);
#if LIBRARY_FREE
            if (plc != null) plc.SetQrTrace(null);
#endif
            Inputs.Remove(form);
            if (state.Log == null) return;
            int skipped = state.Log.SkippedNumbers;
            if (skipped > 0)
            {
                string warning = skipped + (skipped == 1 ? " numeric field skipped" : " numeric fields skipped");
                status = problem ? warning + "   |   " + status : warning;
                problem = true;
            }
            if (state.Dropped > 0 && state.Log.BlockedInput == null)
            {
                status = "Ignored " + state.Dropped + " keys | " + status;
                problem = true;
            }
            state.Log.Add(line);
            state.Log.Publish(form, status, problem);
        }
    }
}
