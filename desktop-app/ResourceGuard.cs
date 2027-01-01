using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using IOPath = System.IO.Path;

namespace DevOps2027Tracker
{
    public class HealthSnapshot
    {
        public double CpuPercent { get; set; }
        public double WorkingSetMB { get; set; }
        public double PrivateMemMB { get; set; }
        public int Threads { get; set; }
        public int Handles { get; set; }
        public bool Responding { get; set; }
        public int WslActive { get; set; }
        public long WslTotal { get; set; }
        public long WslTimeouts { get; set; }
        public long WslAvgMs { get; set; }
        public long GitTotal { get; set; }
        public long GitTimeouts { get; set; }
        public long GitAvgMs { get; set; }
        public int PtyRestarts { get; set; }
        public int PtyHung { get; set; }
        public bool PtyCircuitOpen { get; set; }
    }

    // Lightweight zero-polling-overhead runtime health, hung/failure counters & safe RAM trim (strict C# 5).
    public static class ResourceGuard
    {
        private static readonly object _lock = new object();
        private static double _lastCpuMs = -1;
        private static DateTime _lastSampleUtc = DateTime.MinValue;
        private static double _lastCpuPct = 0.0;

        private static int _wslActive = 0;
        private static long _wslTotal = 0;
        private static long _wslTimeouts = 0;
        private static long _wslTotalMs = 0;

        private static long _gitTotal = 0;
        private static long _gitTimeouts = 0;
        private static long _gitTotalMs = 0;

        private static int _ptyRestarts = 0;
        private static int _ptyHung = 0;
        private static bool _ptyCircuitOpen = false;

        public const int MaxConcurrentWslJobs = 3;
        public const int MaxSubprocessOutputBytes = 256 * 1024; // 256 KB cap per stdout/stderr stream

        private static readonly object _logLock = new object();
        private static bool _crashHooked = false;
        private static string _logDir = "";
        public static string LogDir { get { return _logDir; } }

        public static void InstallCrashLogger(Application app, string appDir)
        {
            if (_crashHooked) return;
            _crashHooked = true;
            _logDir = IOPath.Combine(appDir, "logs");
            try
            {
                if (!Directory.Exists(_logDir)) Directory.CreateDirectory(_logDir);
                PruneOldLogs();
            }
            catch { }

            AppDomain.CurrentDomain.UnhandledException += delegate(object s, UnhandledExceptionEventArgs e)
            {
                LogError("AppDomain", e.ExceptionObject as Exception, Convert.ToString(e.ExceptionObject));
            };
            TaskScheduler.UnobservedTaskException += delegate(object s, UnobservedTaskExceptionEventArgs e)
            {
                LogError("UnobservedTask", e.Exception, e.Exception != null ? e.Exception.Message : "");
                e.SetObserved();
            };
            if (app != null)
            {
                app.DispatcherUnhandledException += delegate(object s, DispatcherUnhandledExceptionEventArgs e)
                {
                    LogError("Dispatcher", e.Exception, e.Exception != null ? e.Exception.Message : "");
                    e.Handled = true;
                };
            }
        }

        public static void LogError(string source, Exception ex, string fallbackMsg)
        {
            try
            {
                if (string.IsNullOrEmpty(_logDir)) return;
                lock (_logLock)
                {
                    if (!Directory.Exists(_logDir)) Directory.CreateDirectory(_logDir);
                    string path = IOPath.Combine(_logDir, "app-" + DateTime.Today.ToString("yyyy-MM-dd") + ".log");
                    string entry = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "] [" + source + "] "
                        + (ex != null ? ex.ToString() : (fallbackMsg ?? "unknown")) + Environment.NewLine
                        + "------------------------------------------------------------" + Environment.NewLine;
                    File.AppendAllText(path, entry);
                }
            }
            catch { }
        }

        private static void PruneOldLogs()
        {
            try
            {
                DateTime cutoff = DateTime.Today.AddDays(-14);
                string[] files = Directory.GetFiles(_logDir, "app-*.log");
                for (int i = 0; i < files.Length; i++)
                {
                    string name = IOPath.GetFileNameWithoutExtension(files[i]);
                    if (name.Length == 14 && name.StartsWith("app-"))
                    {
                        DateTime dt;
                        if (DateTime.TryParseExact(name.Substring(4), "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out dt))
                        {
                            if (dt < cutoff) { try { File.Delete(files[i]); } catch { } }
                        }
                    }
                }
            }
            catch { }
        }

        public static int LogFileCount()
        {
            try
            {
                if (string.IsNullOrEmpty(_logDir) || !Directory.Exists(_logDir)) return 0;
                return Directory.GetFiles(_logDir, "app-*.log").Length;
            }
            catch { return 0; }
        }

        public static bool HasActiveAlert()
        {
            lock (_lock) { if (_ptyCircuitOpen) return true; }
            return Interlocked.Read(ref _wslTimeouts) > 0 || Interlocked.Read(ref _gitTimeouts) > 0 || Interlocked.CompareExchange(ref _ptyHung, 0, 0) > 0;
        }

        [DllImport("psapi.dll")]
        private static extern bool EmptyWorkingSet(IntPtr hProcess);

        public static void WslJobEnter() { Interlocked.Increment(ref _wslActive); }
        public static void WslJobExit(long elapsedMs, bool timedOut)
        {
            Interlocked.Decrement(ref _wslActive);
            Interlocked.Increment(ref _wslTotal);
            Interlocked.Add(ref _wslTotalMs, elapsedMs);
            if (timedOut) Interlocked.Increment(ref _wslTimeouts);
        }

        public static void RecordGit(long elapsedMs, bool timedOut)
        {
            Interlocked.Increment(ref _gitTotal);
            Interlocked.Add(ref _gitTotalMs, elapsedMs);
            if (timedOut) Interlocked.Increment(ref _gitTimeouts);
        }

        public static void RecordPtyRestart() { Interlocked.Increment(ref _ptyRestarts); }
        public static void RecordPtyHung() { Interlocked.Increment(ref _ptyHung); }
        public static void SetPtyCircuitOpen(bool open) { lock (_lock) { _ptyCircuitOpen = open; } }

        public static HealthSnapshot Sample()
        {
            HealthSnapshot s = new HealthSnapshot();
            try
            {
                using (Process me = Process.GetCurrentProcess())
                {
                    me.Refresh();
                    double curCpuMs = me.TotalProcessorTime.TotalMilliseconds;
                    DateTime now = DateTime.UtcNow;
                    lock (_lock)
                    {
                        if (_lastCpuMs >= 0 && _lastSampleUtc != DateTime.MinValue)
                        {
                            double wallMs = (now - _lastSampleUtc).TotalMilliseconds;
                            if (wallMs >= 250.0)
                            {
                                double pct = ((curCpuMs - _lastCpuMs) / wallMs) / Math.Max(1, Environment.ProcessorCount) * 100.0;
                                if (pct < 0) pct = 0;
                                if (pct > 100) pct = 100;
                                _lastCpuPct = pct;
                                _lastCpuMs = curCpuMs;
                                _lastSampleUtc = now;
                            }
                        }
                        else
                        {
                            _lastCpuMs = curCpuMs;
                            _lastSampleUtc = now;
                        }
                        s.CpuPercent = Math.Round(_lastCpuPct, 2);
                        s.PtyCircuitOpen = _ptyCircuitOpen;
                    }
                    s.WorkingSetMB = Math.Round(me.WorkingSet64 / (1024.0 * 1024.0), 1);
                    s.PrivateMemMB = Math.Round(me.PrivateMemorySize64 / (1024.0 * 1024.0), 1);
                    s.Threads = me.Threads.Count;
                    s.Handles = me.HandleCount;
                    s.Responding = me.Responding;
                }
            }
            catch { }

            s.WslActive = Interlocked.CompareExchange(ref _wslActive, 0, 0);
            s.WslTotal = Interlocked.Read(ref _wslTotal);
            s.WslTimeouts = Interlocked.Read(ref _wslTimeouts);
            long wt = Interlocked.Read(ref _wslTotalMs);
            s.WslAvgMs = s.WslTotal > 0 ? (wt / s.WslTotal) : 0;

            s.GitTotal = Interlocked.Read(ref _gitTotal);
            s.GitTimeouts = Interlocked.Read(ref _gitTimeouts);
            long gt = Interlocked.Read(ref _gitTotalMs);
            s.GitAvgMs = s.GitTotal > 0 ? (gt / s.GitTotal) : 0;

            s.PtyRestarts = Interlocked.CompareExchange(ref _ptyRestarts, 0, 0);
            s.PtyHung = Interlocked.CompareExchange(ref _ptyHung, 0, 0);
            return s;
        }

        // Gentle memory trim — call on tray minimize or explicit user click (never in tight loops!)
        public static double TrimIdleMemory()
        {
            double before = 0;
            try
            {
                using (Process me = Process.GetCurrentProcess()) { before = me.WorkingSet64 / (1024.0 * 1024.0); }
                GC.Collect(2, GCCollectionMode.Optimized, false);
                GC.WaitForPendingFinalizers();
                using (Process me = Process.GetCurrentProcess()) { EmptyWorkingSet(me.Handle); }
                using (Process me = Process.GetCurrentProcess())
                {
                    double after = me.WorkingSet64 / (1024.0 * 1024.0);
                    return Math.Max(0, Math.Round(before - after, 1));
                }
            }
            catch { return 0; }
        }

        public static string FormatShortLine(HealthSnapshot s)
        {
            return "CPU " + s.CpuPercent.ToString("0.00") + "%  ·  RAM " + s.WorkingSetMB.ToString("0.0") + " MB  ·  "
                + s.Threads + " thr / " + s.Handles + " hdl  ·  WSL jobs " + s.WslActive + "/" + MaxConcurrentWslJobs
                + " (to:" + s.WslTimeouts + ")  ·  PTY rst:" + s.PtyRestarts + " hung:" + s.PtyHung
                + (s.PtyCircuitOpen ? " [CIRCUIT OPEN]" : "");
        }
    }
}
