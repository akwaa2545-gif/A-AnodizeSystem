using System;
using System.IO;
using Anodize.Plc;

internal static class PortableConfigurationTests
{
    private static int Main()
    {
        string previous = Environment.GetEnvironmentVariable("ANODIZE_PLC_MODE");
        try
        {
            Environment.SetEnvironmentVariable("ANODIZE_PLC_MODE", null);
            string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "plc.config");
            if (File.Exists(configPath)) throw new Exception("Run this test without a plc.config beside it.");
            PortableConfiguration config = PortableConfiguration.Load();
            Assert(config.Host == "192.168.251.1", "Original PLC host must be default.");
            Assert(config.Port == 8501, "Host-link uses port 8501.");
            Assert(!config.Online, "Default must be safe Offline mode.");
            Environment.SetEnvironmentVariable("ANODIZE_PLC_MODE", "Online");
            Assert(PortableConfiguration.Load().Online, "Online launcher mode must be honored.");
            Console.WriteLine("PASS: original host-link endpoint and explicit modes.");
            return 0;
        }
        finally { Environment.SetEnvironmentVariable("ANODIZE_PLC_MODE", previous); }
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }
}
