using System;
using System.Collections;
using System.Reflection;

[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

namespace DATABUILDERAXLibLB
{
    public enum DBPlcDevice
    {
        DKV7KXYM_M = 12,
        DKV7KXYM_D = 18,
        DKV7KXYM_E = 31
    }

    public interface IDBDevice
    {
        int ValueRead { get; }
        bool IsValueReadValid { get; }
    }

    public interface DBDevice : IDBDevice { }

    public interface IDBDevices : IEnumerable
    {
        int Count { get; }
        DBDevice this[int lIdx] { get; }
    }

    public interface DBDevices : IDBDevices { }

    public interface IDBValueConverterEx
    {
        void WValueToFloat(int lValueL, int lValueH, out float fpValue);
        void FloatToWValue(float fValue, out int plValueL, out int plValueH);
    }

    public interface DBValueConverterEx : IDBValueConverterEx { }

    public sealed class DBValueConverterExClass : DBValueConverterEx
    {
        public void WValueToFloat(int lValueL, int lValueH, out float fpValue)
        {
            ValidateWord(lValueL, "lValueL");
            ValidateWord(lValueH, "lValueH");
            uint bits = (uint)lValueL | ((uint)lValueH << 16);
            fpValue = BitConverter.ToSingle(BitConverter.GetBytes(bits), 0);
        }

        public void FloatToWValue(float fValue, out int plValueL, out int plValueH)
        {
            uint bits = BitConverter.ToUInt32(BitConverter.GetBytes(fValue), 0);
            plValueL = (int)(bits & UInt16.MaxValue);
            plValueH = (int)(bits >> 16);
        }

        private static void ValidateWord(int value, string parameter)
        {
            if (value < 0 || value > UInt16.MaxValue)
                throw new ArgumentOutOfRangeException(parameter, "A word must be between 0 and 65535.");
        }
    }

    /// <summary>Publishes complete generations of one-based PLC device values.</summary>
    public sealed class ManagedDevices : DBDevices
    {
        private readonly int count;
        private volatile DeviceSnapshot current;

        public ManagedDevices(int count)
        {
            if (count < 0) throw new ArgumentOutOfRangeException("count");
            this.count = count;
            current = new DeviceSnapshot(new int[count], false);
        }

        public int Count { get { return count; } }

        public DBDevice this[int lIdx]
        {
            get { return current[lIdx]; }
        }

        /// <summary>Captures one fixed generation for a sequence of indexed reads.</summary>
        public DBDevices Capture()
        {
            return current;
        }

        public IEnumerator GetEnumerator()
        {
            return current.GetEnumerator();
        }

        public void Publish(int[] values)
        {
            if (values == null) throw new ArgumentNullException("values");
            if (values.Length != count)
                throw new ArgumentException("A publication must contain every configured device.", "values");
            int[] copy = (int[])values.Clone();
            for (int index = 0; index < copy.Length; index++)
            {
                if (copy[index] < 0 || copy[index] > UInt16.MaxValue)
                    throw new ArgumentOutOfRangeException("values", "Every value must be between 0 and 65535.");
            }
            // Build everything before the release write; readers retain immutable old generations.
            current = new DeviceSnapshot(copy, true);
        }

        private sealed class DeviceSnapshot : DBDevices
        {
            private readonly DBDevice[] items;

            public DeviceSnapshot(int[] values, bool valid)
            {
                items = new DBDevice[values.Length];
                for (int index = 0; index < values.Length; index++)
                    items[index] = new DeviceValue(values[index], valid);
            }

            public int Count { get { return items.Length; } }

            public DBDevice this[int lIdx]
            {
                get
                {
                    if (lIdx < 1 || lIdx > items.Length)
                        throw new ArgumentOutOfRangeException("lIdx", "Device indices are one-based.");
                    return items[lIdx - 1];
                }
            }

            public IEnumerator GetEnumerator()
            {
                return items.GetEnumerator();
            }
        }

        private sealed class DeviceValue : DBDevice
        {
            private readonly int value;
            private readonly bool valid;

            public DeviceValue(int value, bool valid)
            {
                this.value = value;
                this.valid = valid;
            }

            public bool IsValueReadValid { get { return valid; } }

            public int ValueRead
            {
                get
                {
                    if (!valid) throw new InvalidOperationException("No PLC snapshot has been received.");
                    return value;
                }
            }
        }
    }
}
