using System;
using System.Globalization;
using System.IO;
using System.Xml;

namespace Anodize.Plc
{
    internal sealed class PortableConfiguration
    {
        internal string Host = "192.168.251.1";
        internal int Port = 8501;
        internal int TimeoutMs = 1500;
        internal bool Online;

        internal static PortableConfiguration Load()
        {
            var config = new PortableConfiguration();
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "plc.config");
            if (File.Exists(path))
            {
                var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
                var document = new XmlDocument { XmlResolver = null };
                using (XmlReader reader = XmlReader.Create(path, settings)) document.Load(reader);
                XmlElement root = document.DocumentElement;
                if (root == null || root.Name != "plc") throw new FormatException("plc.config requires a plc element.");
                if (root.HasAttribute("host")) config.Host = root.GetAttribute("host");
                if (root.HasAttribute("port")) config.Port = Int32.Parse(root.GetAttribute("port"), CultureInfo.InvariantCulture);
                if (root.HasAttribute("timeoutMs")) config.TimeoutMs = Int32.Parse(root.GetAttribute("timeoutMs"), CultureInfo.InvariantCulture);
                if (root.HasAttribute("mode")) config.Online = ParseMode(root.GetAttribute("mode"));
            }
            string mode = Environment.GetEnvironmentVariable("ANODIZE_PLC_MODE");
            if (!String.IsNullOrEmpty(mode)) config.Online = ParseMode(mode);
            foreach (string argument in Environment.GetCommandLineArgs())
                if (String.Equals(argument, "--offline", StringComparison.OrdinalIgnoreCase)) config.Online = false;
            if (config.Port < 1 || config.Port > 65535 || config.TimeoutMs < 1 || config.TimeoutMs > 60000)
                throw new FormatException("PLC port or timeout is outside the supported range.");
            return config;
        }

        private static bool ParseMode(string mode)
        {
            if (String.Equals(mode, "Online", StringComparison.OrdinalIgnoreCase)) return true;
            if (String.Equals(mode, "Offline", StringComparison.OrdinalIgnoreCase)) return false;
            throw new FormatException("PLC mode must be Offline or Online.");
        }
    }
}
