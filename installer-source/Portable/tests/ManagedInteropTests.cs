using System;
using System.Collections;
using System.Threading;
using DATABUILDERAXLibLB;

internal static class ManagedInteropTests
{
    private static int passed;

    public static int Main()
    {
        try
        {
            Run("original converter differential vectors", ConverterVectors);
            Run("IEEE754 special values retain bits", SpecialFloatValues);
            Run("converter validates word bounds", ConverterBounds);
            Run("one-based bounds and unpublished values", CollectionBounds);
            Run("snapshot and input isolation", SnapshotIsolation);
            Run("invalid publication preserves previous generation", InvalidPublication);
            Run("concurrent readers see complete captured generations", ConcurrentPublication);
            Console.WriteLine("PASS: " + passed + " tests");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            return 1;
        }
    }

    private static void ConverterVectors()
    {
        CheckFloat(1f, 0, 16256);
        CheckFloat(-1f, 0, 49024);
        CheckFloat(123.456f, 59769, 17142);
        CheckFloat(0f, 0, 0);
        CheckFloat(Single.PositiveInfinity, 0, 32640);
    }

    private static void SpecialFloatValues()
    {
        CheckFloat(Single.NegativeInfinity, 0, 65408);
        CheckFloat(BitConverter.ToSingle(BitConverter.GetBytes(0x80000000u), 0), 0, 32768);
        CheckFloat(BitConverter.ToSingle(BitConverter.GetBytes(1u), 0), 1, 0);
        var converter = new DBValueConverterExClass();
        float nan;
        converter.WValueToFloat(1, 32704, out nan);
        True(Single.IsNaN(nan), "NaN pattern must remain NaN");
    }

    private static void CheckFloat(float expected, int expectedLow, int expectedHigh)
    {
        DBValueConverterEx converter = new DBValueConverterExClass();
        int low, high;
        converter.FloatToWValue(expected, out low, out high);
        Equal(expectedLow, low);
        Equal(expectedHigh, high);
        float actual;
        converter.WValueToFloat(low, high, out actual);
        Equal(BitConverter.ToInt32(BitConverter.GetBytes(expected), 0),
            BitConverter.ToInt32(BitConverter.GetBytes(actual), 0));
    }

    private static void ConverterBounds()
    {
        var converter = new DBValueConverterExClass();
        Throws<ArgumentOutOfRangeException>(delegate { float value; converter.WValueToFloat(-1, 0, out value); });
        Throws<ArgumentOutOfRangeException>(delegate { float value; converter.WValueToFloat(0, 65536, out value); });
    }

    private static void CollectionBounds()
    {
        Throws<ArgumentOutOfRangeException>(delegate { new ManagedDevices(-1); });
        DBDevices devices = new ManagedDevices(2);
        Equal(2, devices.Count);
        Throws<ArgumentOutOfRangeException>(delegate { DBDevice value = devices[0]; });
        Throws<ArgumentOutOfRangeException>(delegate { DBDevice value = devices[3]; });
        True(!devices[1].IsValueReadValid, "new collection must have no measured values");
        Throws<InvalidOperationException>(delegate { int value = devices[1].ValueRead; });
        new ManagedDevices(0).Publish(new int[0]);
    }

    private static void SnapshotIsolation()
    {
        var devices = new ManagedDevices(2);
        DBDevice unpublished = devices[1];
        int[] input = { 1, 65535 };
        devices.Publish(input);
        DBDevices first = devices.Capture();
        DBDevice held = devices[1];
        IEnumerator enumeration = devices.GetEnumerator();
        input[0] = 99;
        Equal(1, held.ValueRead);
        devices.Publish(new[] { 42, 43 });
        Equal(1, held.ValueRead);
        Equal(65535, first[2].ValueRead);
        Equal(42, devices[1].ValueRead);
        True(enumeration.MoveNext(), "captured enumeration must have first item");
        Equal(1, ((DBDevice)enumeration.Current).ValueRead);
        True(!unpublished.IsValueReadValid, "an old invalid wrapper must remain invalid");
        Throws<InvalidOperationException>(delegate { int value = unpublished.ValueRead; });
    }

    private static void InvalidPublication()
    {
        var devices = new ManagedDevices(2);
        devices.Publish(new[] { 12, 34 });
        Throws<ArgumentNullException>(delegate { devices.Publish(null); });
        Throws<ArgumentException>(delegate { devices.Publish(new[] { 1 }); });
        Throws<ArgumentOutOfRangeException>(delegate { devices.Publish(new[] { 10, -1 }); });
        Throws<ArgumentOutOfRangeException>(delegate { devices.Publish(new[] { 10, 65536 }); });
        Equal(12, devices[1].ValueRead);
        Equal(34, devices[2].ValueRead);
    }

    private static void ConcurrentPublication()
    {
        var devices = new ManagedDevices(32);
        devices.Publish(new int[32]);
        Exception writerError = null;
        using (var start = new ManualResetEvent(false))
        {
            var writer = new Thread(delegate()
            {
                try
                {
                    start.WaitOne();
                    for (int generation = 1; generation <= 2000; generation++)
                    {
                        var values = new int[32];
                        for (int index = 0; index < values.Length; index++) values[index] = generation;
                        devices.Publish(values);
                    }
                }
                catch (Exception error) { writerError = error; }
            });
            writer.Start();
            start.Set();
            try
            {
                for (int read = 0; read < 2000; read++)
                {
                    DBDevices captured = devices.Capture();
                    int generation = captured[1].ValueRead;
                    for (int index = 2; index <= captured.Count; index++)
                        Equal(generation, captured[index].ValueRead);
                }
            }
            finally { writer.Join(); }
        }
        if (writerError != null) throw new Exception("Publication thread failed", writerError);
        Equal(2000, devices[1].ValueRead);
    }

    private static void Run(string name, Action test)
    {
        test();
        passed++;
        Console.WriteLine("PASS " + name);
    }

    private static void Equal(int expected, int actual)
    {
        if (expected != actual) throw new Exception("Expected " + expected + ", actual " + actual);
    }

    private static void True(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }

    private static void Throws<T>(Action action) where T : Exception
    {
        try { action(); }
        catch (T) { return; }
        throw new Exception("Expected " + typeof(T).Name);
    }
}
