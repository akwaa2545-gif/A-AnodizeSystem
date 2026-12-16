using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Anodize.Startup;

internal static class OfflineStartupTests
{
    private static int failures;

    [STAThread]
    private static int Main()
    {
        RunTest("Connected startup preserves the form", ConnectedStartup);
        RunTest("COM connection failure opens offline without retries", FailedConnection);
        RunTest("Offline startup stops public and private timers", StopsTimers);
        RunTest("Cleanup COM failure remains visible", CleanupFailure);
        RunTest("Unexpected failure propagates", UnexpectedFailure);
        RunTest("Nested controls receive offline state", NestedControls);
        Console.WriteLine(failures == 0 ? "PASS: all 6 offline startup tests" : "FAIL: " + failures + " test(s)");
        return failures == 0 ? 0 : 1;
    }

    private static void ConnectedStartup()
    {
        using (TestForm form = new TestForm(false))
        {
            int connections = 0;
            int disconnections = 0;
            OfflineStartup.Run(form, delegate { connections++; }, delegate { disconnections++; });
            Equal(1, connections, "Connect count");
            Equal(0, disconnections, "Disconnect count");
            Equal("Anodize test", form.Text, "Connected title");
            True(form.Find("Button1").Enabled, "Button1 stays enabled");
            True(form.Find("Button2").Enabled, "Button2 stays enabled");
            Equal("READY", form.Find("TextBoxStatus1").Text, "Connected status unchanged");
            Equal(0, form.Controls.Find("OfflineStatus", true).Length, "No offline banner when connected");
            True(!OfflineStartup.IsOffline(form), "Connected form is not offline");
        }
    }

    private static void FailedConnection()
    {
        using (TestForm form = new TestForm(false))
        {
            int connections = 0;
            int disconnections = 0;
            OfflineStartup.Run(form,
                delegate { connections++; throw ConnectionError(); },
                delegate { disconnections++; });
            Equal(1, connections, "Failed connection is attempted only once");
            Equal(1, disconnections, "Failed connection is cleaned up once");
            AssertOffline(form);
        }
    }

    private static void StopsTimers()
    {
        using (TestForm form = new TestForm(false))
        {
            form.StartTimers();
            True(form.PublicTimer.Enabled && form.PrivateTimerEnabled, "Fixture timers started");
            OfflineStartup.Run(form, delegate { throw ConnectionError(); }, delegate { });
            True(!form.PublicTimer.Enabled, "Public polling timer stopped");
            True(!form.PrivateTimerEnabled, "Private polling timer stopped");
        }
    }

    private static void CleanupFailure()
    {
        using (TestForm form = new TestForm(false))
        {
            int cleanupAttempts = 0;
            OfflineStartup.Run(form, delegate { throw ConnectionError(); }, delegate
            {
                cleanupAttempts++;
                throw new COMException("cleanup test failure", unchecked((int)0x80004005));
            });
            Equal(1, cleanupAttempts, "Cleanup is attempted once");
            AssertOffline(form);
            Contains(form.Find("OfflineStatus").Text, "cleanup test failure", "Cleanup failure is displayed");
        }
    }

    private static void UnexpectedFailure()
    {
        using (TestForm form = new TestForm(false))
        {
            InvalidOperationException expected = new InvalidOperationException("programming error");
            Exception actual = null;
            try
            {
                OfflineStartup.Run(form, delegate { throw expected; }, delegate { });
            }
            catch (Exception error)
            {
                actual = error;
            }
            True(Object.ReferenceEquals(expected, actual), "Unexpected error propagates unchanged");
            True(!OfflineStartup.IsOffline(form), "Unexpected error is not disguised as offline");
        }
    }

    private static void NestedControls()
    {
        using (TestForm form = new TestForm(true))
        {
            OfflineStartup.Run(form, delegate { throw ConnectionError(); }, delegate { });
            AssertOffline(form);
        }
    }

    private static void AssertOffline(TestForm form)
    {
        True(OfflineStartup.IsOffline(form), "Form is offline");
        Contains(form.Text, "OFFLINE", "Title identifies offline mode");
        True(form.Find("Button1").Enabled, "Button1 remains available");
        True(!form.Find("Button2").Enabled, "Button2 is disabled offline");
        Equal("OFFLINE", form.Find("LabelMachineMode").Text, "Machine mode is not presented as live");
        for (int index = 1; index <= 6; index++)
            Equal("OFFLINE", form.Find("TextBoxStatus" + index).Text, "PLC status " + index);
        Control[] banners = form.Controls.Find("OfflineStatus", true);
        Equal(1, banners.Length, "One offline status control belongs to the form");
        Contains(banners[0].Text, "OFFLINE", "Offline status control explains its state");
    }

    private static COMException ConnectionError()
    {
        return new COMException("PLC connection test failure", unchecked((int)0x80004005));
    }

    private static void RunTest(string name, Action test)
    {
        try
        {
            test();
            Console.WriteLine("PASS: " + name);
        }
        catch (Exception error)
        {
            failures++;
            Console.WriteLine("FAIL: " + name + " - " + error);
        }
    }

    private static void True(bool condition, string description)
    {
        if (!condition) throw new Exception(description);
    }

    private static void Equal<T>(T expected, T actual, string description)
    {
        if (!Object.Equals(expected, actual))
            throw new Exception(description + ": expected " + expected + ", actual " + actual);
    }

    private static void Contains(string actual, string expected, string description)
    {
        True(actual != null && actual.IndexOf(expected, StringComparison.OrdinalIgnoreCase) >= 0,
            description + ": missing '" + expected + "' in '" + actual + "'");
    }

    private sealed class TestForm : Form
    {
        public readonly Timer PublicTimer = new Timer();
        private readonly Timer privateTimer = new Timer();

        public TestForm(bool nested)
        {
            Text = "Anodize test";
            Control parent = this;
            if (nested)
            {
                Panel panel = new Panel();
                Controls.Add(panel);
                parent = panel;
            }
            parent.Controls.Add(new Button { Name = "Button1", Text = "Open", Enabled = true });
            parent.Controls.Add(new Button { Name = "Button2", Text = "Start", Enabled = true });
            parent.Controls.Add(new Label { Name = "LabelMachineMode", Text = "MANUAL MODE" });
            for (int index = 1; index <= 6; index++)
                parent.Controls.Add(new TextBox { Name = "TextBoxStatus" + index, Text = "READY" });
        }

        public bool PrivateTimerEnabled { get { return privateTimer.Enabled; } }

        public void StartTimers()
        {
            PublicTimer.Start();
            privateTimer.Start();
        }

        public Control Find(string name)
        {
            Control[] controls = Controls.Find(name, true);
            Equal(1, controls.Length, "Control " + name + " exists exactly once");
            return controls[0];
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                PublicTimer.Dispose();
                privateTimer.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
