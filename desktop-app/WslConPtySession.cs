using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DevOps2027Tracker
{
    // Pure Win32 ConPTY (CreatePseudoConsole) engine spawning real WSL2 Ubuntu-24.04 bash (strict C# 5).
    // Zero polling CPU: uses blocking stream read + WaitForSingleObject auto-restart watchdog + circuit breaker!
    public static class WslConPtySession
    {
        private const uint EXTENDED_STARTUPINFO_PRESENT = 0x00080000;
        private const int PROC_THREAD_ATTRIBUTE_PSEUDOCONSOLE = 0x00020016;
        private const uint INFINITE = 0xFFFFFFFF;
        private static readonly IntPtr INVALID_HANDLE = new IntPtr(-1);

        [StructLayout(LayoutKind.Sequential)]
        private struct COORD { public short X; public short Y; }

        [StructLayout(LayoutKind.Sequential)]
        private struct SECURITY_ATTRIBUTES
        {
            public int nLength;
            public IntPtr lpSecurityDescriptor;
            public int bInheritHandle;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct STARTUPINFO
        {
            public int cb;
            public string lpReserved;
            public string lpDesktop;
            public string lpTitle;
            public int dwX;
            public int dwY;
            public int dwXSize;
            public int dwYSize;
            public int dwXCountChars;
            public int dwYCountChars;
            public int dwFillAttribute;
            public int dwFlags;
            public short wShowWindow;
            public short cbReserved2;
            public IntPtr lpReserved2;
            public IntPtr hStdInput;
            public IntPtr hStdOutput;
            public IntPtr hStdError;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct STARTUPINFOEX
        {
            public STARTUPINFO StartupInfo;
            public IntPtr lpAttributeList;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct PROCESS_INFORMATION
        {
            public IntPtr hProcess;
            public IntPtr hThread;
            public int dwProcessId;
            public int dwThreadId;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CreatePipe(out IntPtr hReadPipe, out IntPtr hWritePipe, ref SECURITY_ATTRIBUTES lpPipeAttributes, int nSize);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern int CreatePseudoConsole(COORD size, IntPtr hInput, IntPtr hOutput, uint dwFlags, out IntPtr phPC);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern int ResizePseudoConsole(IntPtr hPC, COORD size);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern void ClosePseudoConsole(IntPtr hPC);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool InitializeProcThreadAttributeList(IntPtr lpAttributeList, int dwAttributeCount, int dwFlags, ref IntPtr lpSize);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool UpdateProcThreadAttribute(IntPtr lpAttributeList, uint dwFlags, IntPtr Attribute, IntPtr lpValue, IntPtr cbSize, IntPtr lpPreviousValue, IntPtr lpReturnSize);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern void DeleteProcThreadAttributeList(IntPtr lpAttributeList);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool CreateProcessW(string lpApplicationName, StringBuilder lpCommandLine, IntPtr lpProcessAttributes, IntPtr lpThreadAttributes, bool bInheritHandles, uint dwCreationFlags, IntPtr lpEnvironment, string lpCurrentDirectory, ref STARTUPINFOEX lpStartupInfo, out PROCESS_INFORMATION lpProcessInformation);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool TerminateProcess(IntPtr hProcess, uint uExitCode);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern uint WaitForSingleObject(IntPtr hHandle, uint dwMilliseconds);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr hObject);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool ReadFile(IntPtr hFile, byte[] lpBuffer, uint nNumberOfBytesToRead, out uint lpNumberOfBytesRead, IntPtr lpOverlapped);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool WriteFile(IntPtr hFile, byte[] lpBuffer, uint nNumberOfBytesToWrite, out uint lpNumberOfBytesWritten, IntPtr lpOverlapped);

        private static readonly object _lock = new object();
        private static readonly object _writeLock = new object();

        private static IntPtr _hPC = IntPtr.Zero;
        private static IntPtr _hInWrite = IntPtr.Zero;
        private static IntPtr _hOutRead = IntPtr.Zero;
        private static IntPtr _hProc = IntPtr.Zero;
        private static int _pid = 0;
        private static short _cols = 100;
        private static short _rows = 28;
        private static volatile bool _disposing = false;
        private static volatile bool _manualRestart = false;
        private static bool _circuitOpen = false;
        private static bool _running = false;
        private static string _stateText = "Idle";
        private static List<DateTime> _recentExits = new List<DateTime>();
        private static Decoder _utf8Decoder = Encoding.UTF8.GetDecoder();

        public static bool IsRunning { get { lock (_lock) { return _running && _hPC != IntPtr.Zero; } } }
        public static bool CircuitOpen { get { lock (_lock) { return _circuitOpen; } } }
        public static string StateText { get { return _stateText; } }
        public static int Pid { get { return _pid; } }

        public static event Action<string> OnOutput;
        public static event Action<string> OnStateChanged;

        private static void EmitState(string txt)
        {
            _stateText = txt;
            Action<string> cb = OnStateChanged;
            if (cb != null) cb(txt);
        }

        private static void EmitOut(string txt)
        {
            if (string.IsNullOrEmpty(txt)) return;
            Action<string> cb = OnOutput;
            if (cb != null) cb(txt);
        }

        public static void EnsureStarted(short cols, short rows)
        {
            lock (_lock)
            {
                if (cols >= 20) _cols = cols;
                if (rows >= 5) _rows = rows;
                if (_running || _circuitOpen || _disposing) return;
                _running = true;
            }
            SpawnSession();
        }

        private static void SpawnSession()
        {
            IntPtr hInRead = IntPtr.Zero, hInWrite = IntPtr.Zero;
            IntPtr hOutRead = IntPtr.Zero, hOutWrite = IntPtr.Zero;
            IntPtr hPC = IntPtr.Zero;
            IntPtr attrList = IntPtr.Zero;
            PROCESS_INFORMATION pi = new PROCESS_INFORMATION();

            try
            {
                SECURITY_ATTRIBUTES sa = new SECURITY_ATTRIBUTES { nLength = Marshal.SizeOf(typeof(SECURITY_ATTRIBUTES)), bInheritHandle = 0 };
                if (!CreatePipe(out hInRead, out hInWrite, ref sa, 0) || !CreatePipe(out hOutRead, out hOutWrite, ref sa, 0))
                    throw new InvalidOperationException("CreatePipe failed: " + Marshal.GetLastWin32Error());

                COORD sz = new COORD { X = _cols, Y = _rows };
                int hr = CreatePseudoConsole(sz, hInRead, hOutWrite, 0, out hPC);
                if (hr != 0) throw new InvalidOperationException("CreatePseudoConsole failed: 0x" + hr.ToString("X"));

                // Close parent-side child pipe ends immediately so EOF propagates properly
                CloseHandle(hInRead); hInRead = IntPtr.Zero;
                CloseHandle(hOutWrite); hOutWrite = IntPtr.Zero;

                IntPtr attrSize = IntPtr.Zero;
                InitializeProcThreadAttributeList(IntPtr.Zero, 1, 0, ref attrSize);
                attrList = Marshal.AllocHGlobal(attrSize);
                if (!InitializeProcThreadAttributeList(attrList, 1, 0, ref attrSize))
                    throw new InvalidOperationException("InitializeProcThreadAttributeList failed: " + Marshal.GetLastWin32Error());

                if (!UpdateProcThreadAttribute(attrList, 0, (IntPtr)PROC_THREAD_ATTRIBUTE_PSEUDOCONSOLE, hPC, (IntPtr)IntPtr.Size, IntPtr.Zero, IntPtr.Zero))
                    throw new InvalidOperationException("UpdateProcThreadAttribute failed: " + Marshal.GetLastWin32Error());

                STARTUPINFOEX si = new STARTUPINFOEX();
                si.StartupInfo.cb = Marshal.SizeOf(typeof(STARTUPINFOEX));
                si.StartupInfo.dwFlags = 0x00000100; // STARTF_USESTDHANDLES with null std handles detaches from parent & binds cleanly to ConPTY!
                si.lpAttributeList = attrList;

                StringBuilder cmd = new StringBuilder("\"C:\\Windows\\System32\\wsl.exe\" -d Ubuntu-24.04 --cd ~");
                string cwd = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                if (!CreateProcessW(null, cmd, IntPtr.Zero, IntPtr.Zero, false, EXTENDED_STARTUPINFO_PRESENT, IntPtr.Zero, cwd, ref si, out pi))
                    throw new InvalidOperationException("CreateProcessW failed: " + Marshal.GetLastWin32Error());

                if (pi.hThread != IntPtr.Zero) CloseHandle(pi.hThread);
                DeleteProcThreadAttributeList(attrList);
                Marshal.FreeHGlobal(attrList); attrList = IntPtr.Zero;

                lock (_lock)
                {
                    _hPC = hPC;
                    _hInWrite = hInWrite;
                    _hOutRead = hOutRead;
                    _hProc = pi.hProcess;
                    _pid = pi.dwProcessId;
                    _utf8Decoder = Encoding.UTF8.GetDecoder();
                }

                EmitState("Connected (ConPTY)");

                // Capture session handles for clean exit-tracking
                IntPtr sOut = hOutRead;
                IntPtr sProc = pi.hProcess;
                int sPid = pi.dwProcessId;

                // Dedicated blocking reader thread (0% idle CPU, instant output delivery!)
                Thread reader = new Thread(delegate()
                {
                    byte[] buf = new byte[8192];
                    char[] cbuf = new char[8192];
                    Decoder dec = Encoding.UTF8.GetDecoder();
                    while (true)
                    {
                        uint read = 0;
                        bool ok = ReadFile(sOut, buf, (uint)buf.Length, out read, IntPtr.Zero);
                        if (!ok || read == 0) break;
                        int chars = dec.GetChars(buf, 0, (int)read, cbuf, 0);
                        if (chars > 0) EmitOut(new string(cbuf, 0, chars));
                    }
                });
                reader.IsBackground = true;
                reader.Name = "MD27_ConPTY_Reader_" + sPid;
                reader.Start();

                // Dedicated zero-CPU exit watcher (blocks inside kernel WaitForSingleObject!)
                Thread watcher = new Thread(delegate()
                {
                    WaitForSingleObject(sProc, INFINITE);
                    if (_disposing) return;

                    bool wasManual;
                    lock (_lock)
                    {
                        if (_pid != sPid) return; // already replaced by Restart
                        wasManual = _manualRestart;
                        _manualRestart = false;
                        CleanupCurrentLocked(false);
                    }
                    if (wasManual || _disposing) return;

                    // Circuit breaker: 5 exits within 30s -> pause cleanly!
                    DateTime now = DateTime.UtcNow;
                    int backoffMs = 250;
                    bool openCircuit = false;
                    lock (_lock)
                    {
                        _recentExits.RemoveAll(dt => (now - dt).TotalSeconds > 30.0);
                        if (_recentExits.Count >= 5)
                        {
                            _circuitOpen = true;
                            _running = false;
                            openCircuit = true;
                        }
                        else
                        {
                            backoffMs = _recentExits.Count == 0 ? 250 : (_recentExits.Count == 1 ? 1000 : (_recentExits.Count == 2 ? 2500 : 5000));
                            _recentExits.Add(now);
                        }
                    }

                    if (openCircuit)
                    {
                        ResourceGuard.SetPtyCircuitOpen(true);
                        EmitState("CIRCUIT OPEN: WSL2 exited 5x — click Restart");
                        EmitOut("\r\n\x1b[31m[CIRCUIT OPEN] WSL2 exited 5 times in 30s. Click 'Restart' to resume.\x1b[0m\r\n");
                        return;
                    }

                    ResourceGuard.RecordPtyRestart();
                    EmitState("WSL2 exited — restarting...");
                    EmitOut("\r\n\x1b[33m[WSL2 session ended — auto-restarting...]\x1b[0m\r\n");
                    Thread.Sleep(backoffMs);
                    if (!_disposing) SpawnSession();
                });
                watcher.IsBackground = true;
                watcher.Name = "MD27_ConPTY_Watch_" + sPid;
                watcher.Start();
            }
            catch (Exception ex)
            {
                if (attrList != IntPtr.Zero) { try { DeleteProcThreadAttributeList(attrList); Marshal.FreeHGlobal(attrList); } catch { } }
                if (hInRead != IntPtr.Zero) CloseHandle(hInRead);
                if (hInWrite != IntPtr.Zero) CloseHandle(hInWrite);
                if (hOutRead != IntPtr.Zero) CloseHandle(hOutRead);
                if (hOutWrite != IntPtr.Zero) CloseHandle(hOutWrite);
                if (hPC != IntPtr.Zero) ClosePseudoConsole(hPC);
                if (pi.hProcess != IntPtr.Zero) { try { TerminateProcess(pi.hProcess, 1); CloseHandle(pi.hProcess); } catch { } }
                lock (_lock) { _running = false; }
                EmitState("ERROR: " + ex.Message);
                EmitOut("\r\n\x1b[31m[ConPTY Error] " + ex.Message + "\x1b[0m\r\n");
            }
        }

        public static void Write(string data)
        {
            if (string.IsNullOrEmpty(data)) return;
            IntPtr hIn;
            lock (_lock) { hIn = _hInWrite; }
            if (hIn == IntPtr.Zero || hIn == INVALID_HANDLE) return;

            byte[] bytes = Encoding.UTF8.GetBytes(data);
            lock (_writeLock)
            {
                try
                {
                    uint written;
                    WriteFile(hIn, bytes, (uint)bytes.Length, out written, IntPtr.Zero);
                }
                catch { }
            }
        }

        public static void SendCommand(string cmd, bool pressEnter)
        {
            if (string.IsNullOrEmpty(cmd)) return;
            string norm = cmd.Replace("\r\n", "\r").Replace("\n", "\r");
            if (pressEnter) norm += "\r";
            Write(norm);
        }

        public static void SendCtrlC() { Write("\x03"); }
        public static void SendCtrlL() { Write("\x0C"); }

        public static void Resize(short cols, short rows)
        {
            if (cols < 20) cols = 20;
            if (rows < 5) rows = 5;
            lock (_lock)
            {
                if (_cols == cols && _rows == rows) return;
                _cols = cols;
                _rows = rows;
                if (_hPC != IntPtr.Zero)
                {
                    try { ResizePseudoConsole(_hPC, new COORD { X = cols, Y = rows }); } catch { }
                }
            }
        }

        public static void Restart()
        {
            lock (_lock)
            {
                _circuitOpen = false;
                _manualRestart = true;
                _running = true;
                ResourceGuard.SetPtyCircuitOpen(false);
                ResourceGuard.RecordPtyRestart();
                CleanupCurrentLocked(true);
            }
            EmitState("Restarting WSL2...");
            EmitOut("\r\n\x1b[36m[Restarting WSL2 ConPTY session...]\x1b[0m\r\n");
            Task.Run(delegate { SpawnSession(); });
        }

        private static void CleanupCurrentLocked(bool terminateProc)
        {
            IntPtr pc = _hPC; _hPC = IntPtr.Zero;
            IntPtr hw = _hInWrite; _hInWrite = IntPtr.Zero;
            IntPtr hr = _hOutRead; _hOutRead = IntPtr.Zero;
            IntPtr hp = _hProc; _hProc = IntPtr.Zero;
            _pid = 0;

            if (terminateProc && hp != IntPtr.Zero)
            {
                try { TerminateProcess(hp, 0); } catch { }
            }
            if (pc != IntPtr.Zero) { try { ClosePseudoConsole(pc); } catch { } }
            if (hw != IntPtr.Zero) { try { CloseHandle(hw); } catch { } }
            if (hr != IntPtr.Zero) { try { CloseHandle(hr); } catch { } }
            if (hp != IntPtr.Zero) { try { CloseHandle(hp); } catch { } }
        }

        public static void Dispose()
        {
            _disposing = true;
            lock (_lock)
            {
                _running = false;
                CleanupCurrentLocked(true);
            }
        }
    }
}
