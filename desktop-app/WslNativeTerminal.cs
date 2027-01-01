using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;

namespace DevOps2027Tracker
{
    // Real embedded WSL2 bash PTY via Windows conhost.exe (zero external deps, strict C# 5).
    // Hardened against QuickEdit click-freezes, white static-host flashes, UI-thread blocking,
    // and improper SetParent/SetWindowLong ordering.
    public static class WslConhostSession
    {
        private const int GWL_STYLE = -16;
        private const int WS_CHILD = 0x40000000;
        private const int WS_VISIBLE = 0x10000000;
        private const int WS_CLIPSIBLINGS = 0x04000000;
        private const int WS_CAPTION = 0x00C00000;
        private const int WS_THICKFRAME = 0x00040000;
        private const int WS_MINIMIZEBOX = 0x00020000;
        private const int WS_MAXIMIZEBOX = 0x00010000;
        private const int WS_SYSMENU = 0x00080000;
        private const int WS_POPUP = unchecked((int)0x80000000);

        private const int SW_HIDE = 0;
        private const int SW_SHOW = 5;
        private const uint SWP_NOZORDER = 0x0004;
        private const uint SWP_NOACTIVATE = 0x0010;
        private const uint SWP_FRAMECHANGED = 0x0020;
        private const uint SWP_SHOWWINDOW = 0x0040;
        private const uint RDW_INVALIDATE = 0x0001;
        private const uint RDW_ALLCHILDREN = 0x0080;
        private const uint RDW_UPDATENOW = 0x0100;

        private const uint GENERIC_READ = 0x80000000;
        private const uint GENERIC_WRITE = 0x40000000;
        private const uint FILE_SHARE_READ = 0x00000001;
        private const uint FILE_SHARE_WRITE = 0x00000002;
        private const uint OPEN_EXISTING = 3;
        private const uint ENABLE_QUICK_EDIT_MODE = 0x0040;
        private const uint ENABLE_EXTENDED_FLAGS = 0x0080;
        private const uint LEFT_CTRL_PRESSED = 0x0008;
        private const ushort KEY_EVENT = 0x0001;

        private static readonly IntPtr INVALID_HANDLE = new IntPtr(-1);
        private static readonly object _lock = new object();

        private static IntPtr _consoleHwnd = IntPtr.Zero;
        private static IntPtr _attachedParent = IntPtr.Zero;
        private static int _lastW = 640;
        private static int _lastH = 380;
        private static int _launcherPid = 0;
        private static int _ownerPid = 0;
        private static bool _spawning = false;
        private static bool _quickEdit = false; // OFF by default so clicking NEVER freezes WSL2!
        private static bool _exitHooked = false;
        private static volatile bool _disposing = false;
        private static bool _watchdogStarted = false;
        private static ManualResetEventSlim _wakeWatchdog = new ManualResetEventSlim(false);
        private static bool _circuitOpen = false;
        private static Dispatcher _lastDisp = null;
        private static string _lastError = "";
        private static string _stateText = "Idle";

        public static string LastError { get { return _lastError; } }
        public static string StateText { get { return _stateText; } }
        public static bool QuickEditEnabled { get { return _quickEdit; } }
        public static bool IsAlive { get { return _consoleHwnd != IntPtr.Zero && IsWindow(_consoleHwnd); } }

        public static event Action<string> OnStateChanged;

        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll")] private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);
        [DllImport("user32.dll")] private static extern bool IsWindow(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern bool IsHungAppWindow(IntPtr hWnd);
        [DllImport("user32.dll", SetLastError = true)] private static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam, uint fuFlags, uint uTimeout, out IntPtr lpdwResult);
        [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);
        [DllImport("user32.dll", CharSet = CharSet.Auto)] private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);
        [DllImport("user32.dll", CharSet = CharSet.Auto)] private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);
        [DllImport("user32.dll")] private static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);
        [DllImport("user32.dll")] private static extern int GetWindowLong(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll")] private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
        [DllImport("user32.dll")] private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);
        [DllImport("user32.dll")] private static extern bool MoveWindow(IntPtr hWnd, int X, int Y, int nWidth, int nHeight, bool bRepaint);
        [DllImport("user32.dll")] private static extern bool RedrawWindow(IntPtr hWnd, IntPtr lprcUpdate, IntPtr hrgnUpdate, uint flags);
        [DllImport("user32.dll")] private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        [DllImport("user32.dll")] private static extern IntPtr SetFocus(IntPtr hWnd);

        [DllImport("kernel32.dll", SetLastError = true)] private static extern bool AttachConsole(uint dwProcessId);
        [DllImport("kernel32.dll", SetLastError = true)] private static extern bool FreeConsole();
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr CreateFileW(string lpFileName, uint dwDesiredAccess, uint dwShareMode, IntPtr lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, IntPtr hTemplateFile);
        [DllImport("kernel32.dll", SetLastError = true)] private static extern bool CloseHandle(IntPtr hObject);
        [DllImport("kernel32.dll", SetLastError = true)] private static extern bool GetConsoleMode(IntPtr hConsoleHandle, out uint lpMode);
        [DllImport("kernel32.dll", SetLastError = true)] private static extern bool SetConsoleMode(IntPtr hConsoleHandle, uint dwMode);
        [DllImport("kernel32.dll", SetLastError = true)] private static extern bool GetConsoleScreenBufferInfoEx(IntPtr hConsoleOutput, ref CONSOLE_SCREEN_BUFFER_INFOEX lpConsoleScreenBufferInfoEx);
        [DllImport("kernel32.dll", SetLastError = true)] private static extern bool SetConsoleScreenBufferInfoEx(IntPtr hConsoleOutput, ref CONSOLE_SCREEN_BUFFER_INFOEX lpConsoleScreenBufferInfoEx);
        [DllImport("kernel32.dll", SetLastError = true)] private static extern bool SetConsoleTextAttribute(IntPtr hConsoleOutput, ushort wAttributes);
        [DllImport("kernel32.dll", SetLastError = true)] private static extern bool FillConsoleOutputAttribute(IntPtr hConsoleOutput, ushort wAttribute, uint nLength, COORD dwWriteCoord, out uint lpNumberOfAttrsWritten);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)] private static extern bool SetCurrentConsoleFontEx(IntPtr hConsoleOutput, bool bMaximumWindow, ref CONSOLE_FONT_INFOEX lpConsoleCurrentFontEx);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)] private static extern bool GetCurrentConsoleFontEx(IntPtr hConsoleOutput, bool bMaximumWindow, ref CONSOLE_FONT_INFOEX lpConsoleCurrentFontEx);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)] private static extern bool WriteConsoleInputW(IntPtr hConsoleInput, INPUT_RECORD[] lpBuffer, uint nLength, out uint lpNumberOfEventsWritten);

        [StructLayout(LayoutKind.Sequential)]
        private struct COORD { public short X; public short Y; }

        [StructLayout(LayoutKind.Sequential)]
        private struct SMALL_RECT { public short Left; public short Top; public short Right; public short Bottom; }

        [StructLayout(LayoutKind.Sequential)]
        private struct CONSOLE_SCREEN_BUFFER_INFOEX
        {
            public uint cbSize;
            public COORD dwSize;
            public COORD dwCursorPosition;
            public ushort wAttributes;
            public SMALL_RECT srWindow;
            public COORD dwMaximumWindowSize;
            public ushort wPopupAttributes;
            public int bFullscreenSupported;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
            public uint[] ColorTable;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct CONSOLE_FONT_INFOEX
        {
            public uint cbSize;
            public uint nFont;
            public COORD dwFontSize;
            public int FontFamily;
            public int FontWeight;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string FaceName;
        }

        [StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode)]
        private struct INPUT_RECORD
        {
            [FieldOffset(0)] public ushort EventType;
            [FieldOffset(4)] public int bKeyDown;
            [FieldOffset(8)] public ushort wRepeatCount;
            [FieldOffset(10)] public ushort wVirtualKeyCode;
            [FieldOffset(12)] public ushort wVirtualScanCode;
            [FieldOffset(14)] public char UnicodeChar;
            [FieldOffset(16)] public uint dwControlKeyState;
        }

        private static uint Rgb(int r, int g, int b)
        {
            return (uint)(r | (g << 8) | (b << 16));
        }

        private static void SetState(string txt)
        {
            _stateText = txt;
            Action<string> cb = OnStateChanged;
            if (cb != null) cb(txt);
        }

        private static void HookExitOnce()
        {
            if (_exitHooked) return;
            _exitHooked = true;
            try
            {
                if (Application.Current != null)
                    Application.Current.Exit += delegate { Dispose(); };
            }
            catch { }
        }

        private static void EmbedIntoParentLocked(IntPtr parentHwnd, int width, int height, bool isInitialSpawn)
        {
            if (!IsAlive || parentHwnd == IntPtr.Zero) return;
            int w = Math.Max(40, width);
            int h = Math.Max(40, height);
            _lastW = w;
            _lastH = h;
            _attachedParent = parentHwnd;

            // Strict Win32 reparent order: SetParent FIRST, then style (no H-scroll), then SetWindowPos(FRAMECHANGED), then RedrawWindow!
            SetParent(_consoleHwnd, parentHwnd);
            int style = GetWindowLong(_consoleHwnd, GWL_STYLE);
            style = (style & ~(WS_CAPTION | WS_THICKFRAME | WS_MINIMIZEBOX | WS_MAXIMIZEBOX | WS_SYSMENU | WS_POPUP | 0x00100000)) | WS_CHILD | WS_VISIBLE | WS_CLIPSIBLINGS;
            SetWindowLong(_consoleHwnd, GWL_STYLE, style);
            SetWindowPos(_consoleHwnd, IntPtr.Zero, 0, 0, w, h, SWP_FRAMECHANGED | SWP_SHOWWINDOW | SWP_NOZORDER | SWP_NOACTIVATE);
            ApplyDarkThemeAndInputModeLocked(isInitialSpawn);
            RedrawWindow(_consoleHwnd, IntPtr.Zero, IntPtr.Zero, RDW_INVALIDATE | RDW_UPDATENOW | RDW_ALLCHILDREN);
        }

        private static void SpawnLocked()
        {
            HookExitOnce();
            _lastError = "";
            if (IsAlive) return;

            KillLocked();
            HashSet<IntPtr> before = new HashSet<IntPtr>();
            EnumWindows(delegate(IntPtr h, IntPtr lp) { before.Add(h); return true; }, IntPtr.Zero);

            try
            {
                string conhost = @"C:\Windows\System32\conhost.exe";
                string wslExe = @"C:\Windows\System32\wsl.exe";
                ProcessStartInfo psi = new ProcessStartInfo(conhost, "\"" + wslExe + "\" -d Ubuntu-24.04 --cd ~")
                {
                    UseShellExecute = false,
                    WorkingDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
                };
                Process p = Process.Start(psi);
                if (p == null)
                {
                    _lastError = "Failed to start conhost.exe";
                    SetState("ERROR: " + _lastError);
                    return;
                }
                _launcherPid = p.Id;

                IntPtr found = IntPtr.Zero;
                uint foundPid = 0;
                for (int i = 0; i < 240 && found == IntPtr.Zero; i++)
                {
                    Thread.Sleep(65);
                    if (_disposing) break;
                    EnumWindows(delegate(IntPtr h, IntPtr lp)
                    {
                        if (before.Contains(h)) return true;
                        StringBuilder sb = new StringBuilder(128);
                        GetClassName(h, sb, 128);
                        if (sb.ToString() != "ConsoleWindowClass") return true;
                        StringBuilder tb = new StringBuilder(256);
                        GetWindowText(h, tb, 256);
                        string title = tb.ToString() ?? "";
                        if (title.IndexOf("wslhost", StringComparison.OrdinalIgnoreCase) >= 0) return true;
                        if (!IsWindowVisible(h) && i < 15) return true; // prefer visible first
                        uint wp;
                        GetWindowThreadProcessId(h, out wp);
                        found = h;
                        foundPid = wp;
                        return false;
                    }, IntPtr.Zero);
                }

                if (found == IntPtr.Zero)
                {
                    _lastError = "Timed out waiting for WSL2 console window.";
                    SetState("ERROR: " + _lastError);
                    KillLocked();
                    return;
                }

                _consoleHwnd = found;
                _ownerPid = (int)foundPid;

                ApplyDarkThemeAndInputModeLocked(true);
                SetState("Connected");
            }
            catch (Exception ex)
            {
                _lastError = ex.Message;
                SetState("ERROR: " + _lastError);
                KillLocked();
            }
        }

        private static void ApplyDarkThemeAndInputModeLocked(bool fillBg)
        {
            if (_ownerPid <= 0) return;
            try
            {
                if (!AttachConsole((uint)_ownerPid)) return;
                try
                {
                    IntPtr hOut = CreateFileW("CONOUT$", GENERIC_READ | GENERIC_WRITE, FILE_SHARE_READ | FILE_SHARE_WRITE, IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero);
                    if (hOut != INVALID_HANDLE && hOut != IntPtr.Zero)
                    {
                        try
                        {
                            CONSOLE_FONT_INFOEX fi = new CONSOLE_FONT_INFOEX();
                            fi.cbSize = (uint)Marshal.SizeOf(typeof(CONSOLE_FONT_INFOEX));
                            fi.dwFontSize = new COORD { X = 0, Y = 15 };
                            fi.FontFamily = 54;
                            fi.FontWeight = 400;
                            fi.FaceName = "Consolas";
                            SetCurrentConsoleFontEx(hOut, false, ref fi);

                            CONSOLE_SCREEN_BUFFER_INFOEX csbi = new CONSOLE_SCREEN_BUFFER_INFOEX();
                            csbi.cbSize = (uint)Marshal.SizeOf(typeof(CONSOLE_SCREEN_BUFFER_INFOEX));
                            if (GetConsoleScreenBufferInfoEx(hOut, ref csbi) && csbi.ColorTable != null && csbi.ColorTable.Length == 16)
                            {
                                csbi.ColorTable[0] = Rgb(0x04, 0x07, 0x0F);  // #04070F bg
                                csbi.ColorTable[1] = Rgb(0x1D, 0x4E, 0xD8);
                                csbi.ColorTable[2] = Rgb(0x10, 0xB9, 0x81);
                                csbi.ColorTable[3] = Rgb(0x0E, 0xA5, 0xE9);
                                csbi.ColorTable[4] = Rgb(0xEF, 0x44, 0x44);
                                csbi.ColorTable[5] = Rgb(0x8B, 0x5C, 0xF6);
                                csbi.ColorTable[6] = Rgb(0xF5, 0x9E, 0x0B);
                                csbi.ColorTable[7] = Rgb(0xCB, 0xD5, 0xE1);
                                csbi.ColorTable[8] = Rgb(0x47, 0x55, 0x69);
                                csbi.ColorTable[9] = Rgb(0x60, 0xA5, 0xFA);
                                csbi.ColorTable[10] = Rgb(0x6E, 0xE7, 0xB7); // #6EE7B7 green
                                csbi.ColorTable[11] = Rgb(0x38, 0xBD, 0xF8); // #38BDF8 sky
                                csbi.ColorTable[12] = Rgb(0xF8, 0x71, 0x71);
                                csbi.ColorTable[13] = Rgb(0xA7, 0x8B, 0xFA);
                                csbi.ColorTable[14] = Rgb(0xFB, 0xBF, 0x24);
                                csbi.ColorTable[15] = Rgb(0xF8, 0xFA, 0xFC);
                                csbi.wAttributes = 0x000A;

                                // Match buffer width & viewport rows cleanly to actual embedded pixel size (eliminates smaller inner box!)
                                CONSOLE_FONT_INFOEX curF = new CONSOLE_FONT_INFOEX();
                                curF.cbSize = (uint)Marshal.SizeOf(typeof(CONSOLE_FONT_INFOEX));
                                short fw = 8, fh = 15;
                                if (GetCurrentConsoleFontEx(hOut, false, ref curF) && curF.dwFontSize.X > 0 && curF.dwFontSize.Y > 0)
                                {
                                    fw = curF.dwFontSize.X;
                                    fh = curF.dwFontSize.Y;
                                }
                                short fitCols = (short)Math.Max(40, Math.Min(300, (_lastW - 20) / fw));
                                short fitRows = (short)Math.Max(10, Math.Min(120, (_lastH - 4) / fh));
                                csbi.dwSize.X = fitCols;
                                if (csbi.dwSize.Y < fitRows) csbi.dwSize.Y = fitRows;
                                csbi.srWindow.Left = 0;
                                csbi.srWindow.Top = 0;
                                csbi.srWindow.Right = fitCols;
                                csbi.srWindow.Bottom = fitRows;
                                SetConsoleScreenBufferInfoEx(hOut, ref csbi);
                                if (fillBg)
                                {
                                    SetConsoleTextAttribute(hOut, 0x000A);
                                    uint filled;
                                    uint totalCells = (uint)(fitCols * Math.Min((int)csbi.dwSize.Y, fitRows + 5));
                                    FillConsoleOutputAttribute(hOut, 0x000A, totalCells, new COORD { X = 0, Y = 0 }, out filled);
                                }
                            }
                        }
                        finally { CloseHandle(hOut); }
                    }

                    ApplyQuickEditModeWhileAttachedLocked();
                }
                finally { FreeConsole(); }
            }
            catch { }
        }

        private static void ApplyQuickEditModeWhileAttachedLocked()
        {
            IntPtr hIn = CreateFileW("CONIN$", GENERIC_READ | GENERIC_WRITE, FILE_SHARE_READ | FILE_SHARE_WRITE, IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero);
            if (hIn == INVALID_HANDLE || hIn == IntPtr.Zero) return;
            try
            {
                uint mode;
                if (GetConsoleMode(hIn, out mode))
                {
                    mode |= ENABLE_EXTENDED_FLAGS;
                    if (_quickEdit) mode |= ENABLE_QUICK_EDIT_MODE;
                    else mode &= ~ENABLE_QUICK_EDIT_MODE; // Prevents click-freeze in classic conhost!
                    SetConsoleMode(hIn, mode);
                }
            }
            finally { CloseHandle(hIn); }
        }

        public static void SetQuickEdit(bool enabled)
        {
            lock (_lock)
            {
                _quickEdit = enabled;
                if (!IsAlive || _ownerPid <= 0) return;
                try
                {
                    if (!AttachConsole((uint)_ownerPid)) return;
                    try { ApplyQuickEditModeWhileAttachedLocked(); }
                    finally { FreeConsole(); }
                }
                catch { }
            }
            SetState(enabled ? "Select Mode ON (drag to copy)" : "Connected");
        }

        private static bool IsDeadLocked()
        {
            if (_consoleHwnd == IntPtr.Zero || !IsWindow(_consoleHwnd)) return true;
            if (_ownerPid > 0)
            {
                try { using (Process op = Process.GetProcessById(_ownerPid)) { if (op.HasExited) return true; } }
                catch { return true; }
            }
            return false;
        }

        private static bool IsHungConsole(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero || !IsWindow(hwnd)) return false;
            try
            {
                if (IsHungAppWindow(hwnd)) return true;
                IntPtr res;
                IntPtr ok = SendMessageTimeout(hwnd, 0x0000 /* WM_NULL */, IntPtr.Zero, IntPtr.Zero, 0x0002 /* SMTO_ABORTIFHUNG */, 1500, out res);
                return ok == IntPtr.Zero;
            }
            catch { return false; }
        }

        private static void EnsureWatchdogStarted()
        {
            lock (_lock)
            {
                if (_watchdogStarted) return;
                _watchdogStarted = true;
            }
            Task.Run(delegate
            {
                List<DateTime> recent = new List<DateTime>();
                int hungStrikes = 0;
                while (!_disposing)
                {
                    bool attached;
                    lock (_lock) { attached = (_attachedParent != IntPtr.Zero); }
                    // Adaptive sleep: 1500ms while Playground is mounted, 5000ms idle (0.00% CPU!)
                    _wakeWatchdog.Wait(attached ? 1500 : 5000);
                    _wakeWatchdog.Reset();
                    if (_disposing) break;

                    IntPtr target = IntPtr.Zero;
                    IntPtr curHwnd = IntPtr.Zero;
                    int w = 640, h = 380;
                    Dispatcher d = null;
                    bool needRestart = false;
                    bool deadNow = false;
                    lock (_lock)
                    {
                        if (_circuitOpen || _attachedParent == IntPtr.Zero || _spawning) continue;
                        deadNow = IsDeadLocked();
                        curHwnd = _consoleHwnd;
                        target = _attachedParent;
                        w = _lastW;
                        h = _lastH;
                        d = _lastDisp;
                    }

                    bool isHung = false;
                    if (!deadNow)
                    {
                        if (IsHungConsole(curHwnd))
                        {
                            hungStrikes++;
                            if (hungStrikes >= 3) { isHung = true; hungStrikes = 0; ResourceGuard.RecordPtyHung(); }
                        }
                        else hungStrikes = 0;
                    }
                    else hungStrikes = 0;

                    if (!deadNow && !isHung) continue;

                    lock (_lock)
                    {
                        if (_circuitOpen || _spawning || _attachedParent == IntPtr.Zero) continue;
                        _spawning = true;
                        needRestart = true;
                    }
                    if (!needRestart) continue;

                    // Circuit breaker & exponential backoff (5 restarts in 30s -> pause auto-restart cleanly!)
                    DateTime now = DateTime.UtcNow;
                    recent.RemoveAll(dt => (now - dt).TotalSeconds > 30.0);
                    if (recent.Count >= 5)
                    {
                        lock (_lock) { _circuitOpen = true; _spawning = false; }
                        ResourceGuard.SetPtyCircuitOpen(true);
                        SetState("CIRCUIT OPEN: WSL2 failed 5x — click Restart");
                        continue;
                    }
                    int backoffMs = recent.Count == 0 ? 250 : (recent.Count == 1 ? 1000 : (recent.Count == 2 ? 3000 : 6000));
                    recent.Add(now);
                    Thread.Sleep(backoffMs);

                    if (_disposing)
                    {
                        lock (_lock) { _spawning = false; }
                        break;
                    }

                    ResourceGuard.RecordPtyRestart();
                    SetState(isHung ? "WSL2 hung — auto-restarting..." : "WSL2 exited — auto-restarting...");
                    try
                    {
                        bool spawnedAlive = false;
                        lock (_lock)
                        {
                            if (!_disposing && _attachedParent != IntPtr.Zero)
                            {
                                target = _attachedParent;
                                w = _lastW;
                                h = _lastH;
                                SpawnLocked();
                                spawnedAlive = IsAlive;
                                if (spawnedAlive && target != IntPtr.Zero)
                                {
                                    if (d != null)
                                    {
                                        d.BeginInvoke(new Action(delegate
                                        {
                                            lock (_lock)
                                            {
                                                if (!_disposing && _attachedParent != IntPtr.Zero)
                                                {
                                                    EmbedIntoParentLocked(_attachedParent, _lastW, _lastH, true);
                                                    SetFocus(_consoleHwnd);
                                                }
                                            }
                                        }));
                                    }
                                    else
                                    {
                                        EmbedIntoParentLocked(target, w, h, true);
                                    }
                                }
                            }
                        }
                        if (spawnedAlive && !_disposing)
                        {
                            Thread.Sleep(220);
                            SendCtrlL(d);
                        }
                    }
                    finally
                    {
                        lock (_lock) { _spawning = false; }
                    }
                }
            });
        }

        public static void AttachTo(IntPtr parentHwnd, int width, int height, Dispatcher disp)
        {
            EnsureWatchdogStarted();
            _wakeWatchdog.Set();
            lock (_lock)
            {
                _lastW = Math.Max(40, width);
                _lastH = Math.Max(40, height);
                _attachedParent = parentHwnd;
                if (disp != null) _lastDisp = disp;

                if (!IsDeadLocked())
                {
                    EmbedIntoParentLocked(parentHwnd, _lastW, _lastH, false);
                    SetState("Connected");
                    return;
                }
                if (_spawning) return;
                _spawning = true;
            }

            SetState("Starting WSL2...");
            Task.Run(delegate
            {
                try
                {
                    lock (_lock)
                    {
                        SpawnLocked();
                        if (IsAlive && _attachedParent != IntPtr.Zero)
                        {
                            IntPtr target = _attachedParent;
                            int w = _lastW;
                            int h = _lastH;
                            if (disp != null)
                            {
                                disp.BeginInvoke(new Action(delegate
                                {
                                    lock (_lock) { EmbedIntoParentLocked(target, w, h, true); }
                                }));
                            }
                            else
                            {
                                EmbedIntoParentLocked(target, w, h, true);
                            }
                        }
                    }
                    if (IsAlive) { Thread.Sleep(180); SendCtrlL(disp); }
                }
                finally
                {
                    lock (_lock) { _spawning = false; }
                }
            });
        }

        public static void Resize(int width, int height)
        {
            lock (_lock)
            {
                _lastW = Math.Max(40, width);
                _lastH = Math.Max(40, height);
                if (!IsAlive || _attachedParent == IntPtr.Zero) return;
                MoveWindow(_consoleHwnd, 0, 0, _lastW, _lastH, true);
            }
        }

        public static void DetachFrom(IntPtr parentHwnd)
        {
            lock (_lock)
            {
                if (_attachedParent != parentHwnd) return;
                _attachedParent = IntPtr.Zero;
                if (IsAlive)
                {
                    ShowWindow(_consoleHwnd, SW_HIDE);
                    SetParent(_consoleHwnd, IntPtr.Zero);
                }
            }
        }

        public static void Focus()
        {
            lock (_lock)
            {
                if (IsAlive) SetFocus(_consoleHwnd);
            }
        }

        private static INPUT_RECORD MakeKey(char ch, ushort vk, uint ctrl, bool down)
        {
            INPUT_RECORD r = new INPUT_RECORD();
            r.EventType = KEY_EVENT;
            r.bKeyDown = down ? 1 : 0;
            r.wRepeatCount = 1;
            r.wVirtualKeyCode = vk;
            r.wVirtualScanCode = 0;
            r.UnicodeChar = ch;
            r.dwControlKeyState = ctrl;
            return r;
        }

        // Non-blocking background send with auto-respawn if the console had exited!
        public static void SendTextAsync(string text, bool pressEnter, Dispatcher disp)
        {
            if (text == null) text = "";
            string normalized = text.Replace("\r\n", "\r").Replace("\n", "\r");
            if (pressEnter) normalized += "\r";
            if (normalized.Length == 0) return;

            Task.Run(delegate
            {
                lock (_lock)
                {
                    if (!IsAlive)
                    {
                        SetState("Restarting WSL2...");
                        SpawnLocked();
                        if (IsAlive && _attachedParent != IntPtr.Zero)
                        {
                            IntPtr target = _attachedParent;
                            int w = _lastW;
                            int h = _lastH;
                            if (disp != null)
                            {
                                disp.BeginInvoke(new Action(delegate { lock (_lock) { EmbedIntoParentLocked(target, w, h, true); } }));
                            }
                            else
                            {
                                EmbedIntoParentLocked(target, w, h, true);
                            }
                        }
                        Thread.Sleep(500); // give bash prompt a moment on cold respawn
                    }
                    if (!IsAlive || _ownerPid <= 0) return;

                    // Temporarily turn off QuickEdit before sending so console isn't paused in Select Mode!
                    bool restoreQe = _quickEdit;
                    try
                    {
                        if (!AttachConsole((uint)_ownerPid)) return;
                        try
                        {
                            if (restoreQe)
                            {
                                _quickEdit = false;
                                ApplyQuickEditModeWhileAttachedLocked();
                            }
                            IntPtr hIn = CreateFileW("CONIN$", GENERIC_READ | GENERIC_WRITE, FILE_SHARE_READ | FILE_SHARE_WRITE, IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero);
                            if (hIn == INVALID_HANDLE || hIn == IntPtr.Zero) return;
                            try
                            {
                                List<INPUT_RECORD> batch = new List<INPUT_RECORD>(40);
                                for (int i = 0; i < normalized.Length; i++)
                                {
                                    char ch = normalized[i];
                                    ushort vk = 0;
                                    uint ctrl = 0;
                                    if (ch == '\r') vk = 0x0D;
                                    else if (ch == '\x03') { vk = 0x43; ctrl = LEFT_CTRL_PRESSED; }
                                    else if (ch == '\x0C') { vk = 0x4C; ctrl = LEFT_CTRL_PRESSED; }
                                    batch.Add(MakeKey(ch, vk, ctrl, true));
                                    batch.Add(MakeKey(ch, vk, ctrl, false));
                                    if (batch.Count >= 32)
                                    {
                                        uint written;
                                        WriteConsoleInputW(hIn, batch.ToArray(), (uint)batch.Count, out written);
                                        batch.Clear();
                                        Thread.Sleep(4);
                                    }
                                }
                                if (batch.Count > 0)
                                {
                                    uint written;
                                    WriteConsoleInputW(hIn, batch.ToArray(), (uint)batch.Count, out written);
                                }
                            }
                            finally { CloseHandle(hIn); }
                        }
                        finally { FreeConsole(); }
                    }
                    catch (Exception ex)
                    {
                        _lastError = ex.Message;
                        SetState("ERROR: " + _lastError);
                    }
                }
                if (disp != null)
                {
                    disp.BeginInvoke(new Action(delegate { Focus(); }));
                }
            });
        }

        public static void SendCtrlC(Dispatcher disp) { SendTextAsync("\x03", false, disp); }
        public static void SendCtrlL(Dispatcher disp) { SendTextAsync("\x0C", false, disp); }

        public static void RestartAsync(int width, int height, Dispatcher disp)
        {
            SetState("Restarting WSL2...");
            Task.Run(delegate
            {
                lock (_lock)
                {
                    if (_spawning) return;
                    _spawning = true;
                }
                try
                {
                    bool spawnedAlive = false;
                    lock (_lock)
                    {
                        _circuitOpen = false;
                        ResourceGuard.SetPtyCircuitOpen(false);
                        ResourceGuard.RecordPtyRestart();
                        _lastW = Math.Max(40, width);
                        _lastH = Math.Max(40, height);
                        if (disp != null) _lastDisp = disp;
                        IntPtr prevParent = _attachedParent;
                        KillLocked();
                        _attachedParent = prevParent;
                        SpawnLocked();
                        spawnedAlive = IsAlive;
                        if (spawnedAlive && prevParent != IntPtr.Zero)
                        {
                            int w = _lastW;
                            int h = _lastH;
                            if (disp != null)
                            {
                                disp.BeginInvoke(new Action(delegate
                                {
                                    lock (_lock)
                                    {
                                        EmbedIntoParentLocked(prevParent, w, h, true);
                                        SetFocus(_consoleHwnd);
                                    }
                                }));
                            }
                            else
                            {
                                EmbedIntoParentLocked(prevParent, w, h, true);
                            }
                        }
                    }
                    if (spawnedAlive) { Thread.Sleep(220); SendCtrlL(disp); }
                }
                finally
                {
                    lock (_lock) { _spawning = false; }
                }
            });
        }

        private static void KillLocked()
        {
            IntPtr oldHwnd = _consoleHwnd;
            _consoleHwnd = IntPtr.Zero;
            if (oldHwnd != IntPtr.Zero && IsWindow(oldHwnd))
            {
                try { ShowWindow(oldHwnd, SW_HIDE); SetParent(oldHwnd, IntPtr.Zero); } catch { }
            }
            if (_ownerPid > 0)
            {
                try { using (Process op = Process.GetProcessById(_ownerPid)) { op.Kill(); } } catch { }
                _ownerPid = 0;
            }
            if (_launcherPid > 0)
            {
                try { using (Process lp = Process.GetProcessById(_launcherPid)) { lp.Kill(); } } catch { }
                _launcherPid = 0;
            }
        }

        public static void Dispose()
        {
            _disposing = true;
            _wakeWatchdog.Set();
            lock (_lock)
            {
                _attachedParent = IntPtr.Zero;
                KillLocked();
            }
        }
    }

    // Pure WPF HwndHost using a custom dark-navy Win32 class (#04070F) — NEVER flashes white!
    public class WslConhostHost : HwndHost
    {
        private const int WS_CHILD = 0x40000000;
        private const int WS_VISIBLE = 0x10000000;
        private const int WS_CLIPCHILDREN = 0x02000000;
        private const string HOST_CLASS = "MD27DarkTermHost";

        private static bool _classRegistered = false;
        private static WndProcDelegate _wndProcKeepAlive = null;
        private static IntPtr _darkBrush = IntPtr.Zero;

        private IntPtr _containerHwnd = IntPtr.Zero;
        private int _lastW = 640;
        private int _lastH = 380;
        private Dispatcher _disp;

        private delegate IntPtr WndProcDelegate(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct WNDCLASSEXW
        {
            public uint cbSize;
            public uint style;
            public WndProcDelegate lpfnWndProc;
            public int cbClsExtra;
            public int cbWndExtra;
            public IntPtr hInstance;
            public IntPtr hIcon;
            public IntPtr hCursor;
            public IntPtr hbrBackground;
            public string lpszMenuName;
            public string lpszClassName;
            public IntPtr hIconSm;
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)] private static extern ushort RegisterClassExW(ref WNDCLASSEXW lpwcx);
        [DllImport("user32.dll")] private static extern IntPtr DefWindowProcW(IntPtr hWnd, uint uMsg, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr CreateWindowExW(int dwExStyle, string lpClassName, string lpWindowName, int dwStyle, int x, int y, int nWidth, int nHeight, IntPtr hWndParent, IntPtr hMenu, IntPtr hInstance, IntPtr lpParam);
        [DllImport("user32.dll")] private static extern bool DestroyWindow(IntPtr hWnd);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] private static extern IntPtr GetModuleHandleW(string lpModuleName);
        [DllImport("gdi32.dll")] private static extern IntPtr CreateSolidBrush(uint crColor);

        public int PixelWidth { get { return _lastW; } }
        public int PixelHeight { get { return _lastH; } }

        public WslConhostHost(Dispatcher disp)
        {
            _disp = disp;
        }

        private static void EnsureHostClass()
        {
            if (_classRegistered) return;
            _darkBrush = CreateSolidBrush(0x000F0704); // #04070F in COLORREF (0x00BBGGRR)
            _wndProcKeepAlive = new WndProcDelegate(DefWindowProcW);
            WNDCLASSEXW wc = new WNDCLASSEXW
            {
                cbSize = (uint)Marshal.SizeOf(typeof(WNDCLASSEXW)),
                lpfnWndProc = _wndProcKeepAlive,
                hInstance = GetModuleHandleW(null),
                hbrBackground = _darkBrush,
                lpszClassName = HOST_CLASS
            };
            RegisterClassExW(ref wc);
            _classRegistered = true;
        }

        protected override HandleRef BuildWindowCore(HandleRef hwndParent)
        {
            EnsureHostClass();
            _containerHwnd = CreateWindowExW(0, HOST_CLASS, "", WS_CHILD | WS_VISIBLE | WS_CLIPCHILDREN, 0, 0, _lastW, _lastH, hwndParent.Handle, IntPtr.Zero, GetModuleHandleW(null), IntPtr.Zero);
            WslConhostSession.AttachTo(_containerHwnd, _lastW, _lastH, _disp);
            return new HandleRef(this, _containerHwnd);
        }

        protected override void OnWindowPositionChanged(Rect rcBoundingBox)
        {
            base.OnWindowPositionChanged(rcBoundingBox);
            int w = Math.Max(40, (int)Math.Round(rcBoundingBox.Width));
            int h = Math.Max(40, (int)Math.Round(rcBoundingBox.Height));
            _lastW = w;
            _lastH = h;
            WslConhostSession.Resize(w, h);
        }

        protected override void DestroyWindowCore(HandleRef hwnd)
        {
            WslConhostSession.DetachFrom(hwnd.Handle);
            if (hwnd.Handle != IntPtr.Zero) DestroyWindow(hwnd.Handle);
            _containerHwnd = IntPtr.Zero;
        }
    }
}
