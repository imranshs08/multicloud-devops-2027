using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Interop;

namespace DevOps2027Tracker
{
    // Real embedded WSL2 bash PTY via Windows conhost.exe (zero external deps, strict C# 5).
    // Supports EVERYTHING native WSL2 CLI supports: Tab completion, Ctrl+A/E/W/U/K/R/D/Z,
    // real SIGINT Ctrl+C, Ctrl+L, ANSI 256/truecolor, vim, nano, htop, less, sudo, ssh & history!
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
        private static int _launcherPid = 0;
        private static int _ownerPid = 0;
        private static bool _exitHooked = false;
        private static string _lastError = "";

        public static string LastError { get { return _lastError; } }
        public static bool IsAlive { get { return _consoleHwnd != IntPtr.Zero && IsWindow(_consoleHwnd); } }

        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll")] private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);
        [DllImport("user32.dll")] private static extern bool IsWindow(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);
        [DllImport("user32.dll", CharSet = CharSet.Auto)] private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);
        [DllImport("user32.dll")] private static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);
        [DllImport("user32.dll")] private static extern int GetWindowLong(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll")] private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
        [DllImport("user32.dll")] private static extern bool MoveWindow(IntPtr hWnd, int X, int Y, int nWidth, int nHeight, bool bRepaint);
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
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)] private static extern bool SetCurrentConsoleFontEx(IntPtr hConsoleOutput, bool bMaximumWindow, ref CONSOLE_FONT_INFOEX lpConsoleCurrentFontEx);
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
                ProcessStartInfo psi = new ProcessStartInfo(conhost, "wsl.exe -d Ubuntu-24.04 --cd ~")
                {
                    UseShellExecute = false,
                    WorkingDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
                };
                Process p = Process.Start(psi);
                if (p == null) { _lastError = "Failed to start conhost.exe"; return; }
                _launcherPid = p.Id;

                IntPtr found = IntPtr.Zero;
                uint foundPid = 0;
                for (int i = 0; i < 60 && found == IntPtr.Zero; i++)
                {
                    Thread.Sleep(60);
                    EnumWindows(delegate(IntPtr h, IntPtr lp)
                    {
                        if (before.Contains(h)) return true;
                        StringBuilder sb = new StringBuilder(128);
                        GetClassName(h, sb, 128);
                        if (sb.ToString() == "ConsoleWindowClass" && IsWindowVisible(h))
                        {
                            uint wp;
                            GetWindowThreadProcessId(h, out wp);
                            found = h;
                            foundPid = wp;
                            return false;
                        }
                        return true;
                    }, IntPtr.Zero);
                }

                if (found == IntPtr.Zero)
                {
                    _lastError = "Timed out waiting for WSL2 ConsoleWindowClass.";
                    KillLocked();
                    return;
                }

                _consoleHwnd = found;
                _ownerPid = (int)foundPid;

                // Strip caption/border/popup flags so it embeds seamlessly like a native panel
                int style = GetWindowLong(_consoleHwnd, GWL_STYLE);
                style = (style & ~(WS_CAPTION | WS_THICKFRAME | WS_MINIMIZEBOX | WS_MAXIMIZEBOX | WS_SYSMENU | WS_POPUP)) | WS_CHILD | WS_VISIBLE | WS_CLIPSIBLINGS;
                SetWindowLong(_consoleHwnd, GWL_STYLE, style);

                ApplyDarkThemeLocked();
            }
            catch (Exception ex)
            {
                _lastError = ex.Message;
                KillLocked();
            }
        }

        private static void ApplyDarkThemeLocked()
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
                            fi.FontFamily = 54; // FF_MODERN | FIXED_PITCH
                            fi.FontWeight = 400;
                            fi.FaceName = "Consolas";
                            SetCurrentConsoleFontEx(hOut, false, ref fi);

                            CONSOLE_SCREEN_BUFFER_INFOEX csbi = new CONSOLE_SCREEN_BUFFER_INFOEX();
                            csbi.cbSize = (uint)Marshal.SizeOf(typeof(CONSOLE_SCREEN_BUFFER_INFOEX));
                            if (GetConsoleScreenBufferInfoEx(hOut, ref csbi) && csbi.ColorTable != null && csbi.ColorTable.Length == 16)
                            {
                                // Match app's dark navy terminal theme + crisp One Dark ANSI palette
                                csbi.ColorTable[0] = Rgb(0x04, 0x07, 0x0F);  // Black / bg (#04070F)
                                csbi.ColorTable[1] = Rgb(0x1D, 0x4E, 0xD8);  // DarkBlue
                                csbi.ColorTable[2] = Rgb(0x10, 0xB9, 0x81);  // DarkGreen
                                csbi.ColorTable[3] = Rgb(0x0E, 0xA5, 0xE9);  // DarkCyan
                                csbi.ColorTable[4] = Rgb(0xEF, 0x44, 0x44);  // DarkRed
                                csbi.ColorTable[5] = Rgb(0x8B, 0x5C, 0xF6);  // DarkMagenta
                                csbi.ColorTable[6] = Rgb(0xF5, 0x9E, 0x0B);  // DarkYellow
                                csbi.ColorTable[7] = Rgb(0xCB, 0xD5, 0xE1);  // Gray / default fg
                                csbi.ColorTable[8] = Rgb(0x47, 0x55, 0x69);  // DarkGray
                                csbi.ColorTable[9] = Rgb(0x60, 0xA5, 0xFA);  // Blue
                                csbi.ColorTable[10] = Rgb(0x6E, 0xE7, 0xB7); // Green (#6EE7B7)
                                csbi.ColorTable[11] = Rgb(0x38, 0xBD, 0xF8); // Cyan (#38BDF8)
                                csbi.ColorTable[12] = Rgb(0xF8, 0x71, 0x71); // Red
                                csbi.ColorTable[13] = Rgb(0xA7, 0x8B, 0xFA); // Magenta
                                csbi.ColorTable[14] = Rgb(0xFB, 0xBF, 0x24); // Yellow
                                csbi.ColorTable[15] = Rgb(0xF8, 0xFA, 0xFC); // White
                                csbi.wAttributes = 0x000A; // fg=10 (#6EE7B7), bg=0 (#04070F)
                                csbi.srWindow.Right = (short)(csbi.srWindow.Right + 1);
                                csbi.srWindow.Bottom = (short)(csbi.srWindow.Bottom + 1);
                                SetConsoleScreenBufferInfoEx(hOut, ref csbi);
                            }
                        }
                        finally { CloseHandle(hOut); }
                    }

                    IntPtr hIn = CreateFileW("CONIN$", GENERIC_READ | GENERIC_WRITE, FILE_SHARE_READ | FILE_SHARE_WRITE, IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero);
                    if (hIn != INVALID_HANDLE && hIn != IntPtr.Zero)
                    {
                        try
                        {
                            uint mode;
                            if (GetConsoleMode(hIn, out mode))
                                SetConsoleMode(hIn, mode | ENABLE_QUICK_EDIT_MODE | ENABLE_EXTENDED_FLAGS);
                        }
                        finally { CloseHandle(hIn); }
                    }
                }
                finally { FreeConsole(); }
            }
            catch { }
        }

        public static void AttachTo(IntPtr parentHwnd, int width, int height)
        {
            lock (_lock)
            {
                if (!IsAlive) SpawnLocked();
                if (!IsAlive || parentHwnd == IntPtr.Zero) return;
                _attachedParent = parentHwnd;
                SetParent(_consoleHwnd, parentHwnd);
                ShowWindow(_consoleHwnd, SW_SHOW);
                MoveWindow(_consoleHwnd, 0, 0, Math.Max(40, width), Math.Max(40, height), true);
            }
        }

        public static void Resize(int width, int height)
        {
            lock (_lock)
            {
                if (!IsAlive || _attachedParent == IntPtr.Zero) return;
                MoveWindow(_consoleHwnd, 0, 0, Math.Max(40, width), Math.Max(40, height), true);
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

        public static void SendText(string text, bool pressEnter)
        {
            if (text == null) text = "";
            string normalized = text.Replace("\r\n", "\r").Replace("\n", "\r");
            if (pressEnter) normalized += "\r";
            if (normalized.Length == 0) return;

            lock (_lock)
            {
                if (!IsAlive || _ownerPid <= 0) return;
                try
                {
                    if (!AttachConsole((uint)_ownerPid)) return;
                    try
                    {
                        IntPtr hIn = CreateFileW("CONIN$", GENERIC_READ | GENERIC_WRITE, FILE_SHARE_READ | FILE_SHARE_WRITE, IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero);
                        if (hIn == INVALID_HANDLE || hIn == IntPtr.Zero) return;
                        try
                        {
                            List<INPUT_RECORD> batch = new List<INPUT_RECORD>(128);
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
                                if (batch.Count >= 64)
                                {
                                    uint written;
                                    WriteConsoleInputW(hIn, batch.ToArray(), (uint)batch.Count, out written);
                                    batch.Clear();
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
                catch { }
                SetFocus(_consoleHwnd);
            }
        }

        public static void SendCtrlC() { SendText("\x03", false); }
        public static void SendCtrlL() { SendText("\x0C", false); }

        public static void Restart(int width, int height)
        {
            lock (_lock)
            {
                IntPtr prevParent = _attachedParent;
                KillLocked();
                SpawnLocked();
                if (IsAlive && prevParent != IntPtr.Zero)
                {
                    _attachedParent = prevParent;
                    SetParent(_consoleHwnd, prevParent);
                    ShowWindow(_consoleHwnd, SW_SHOW);
                    MoveWindow(_consoleHwnd, 0, 0, Math.Max(40, width), Math.Max(40, height), true);
                    SetFocus(_consoleHwnd);
                }
            }
        }

        private static void KillLocked()
        {
            _attachedParent = IntPtr.Zero;
            _consoleHwnd = IntPtr.Zero;
            if (_ownerPid > 0)
            {
                try { Process.GetProcessById(_ownerPid).Kill(); } catch { }
                _ownerPid = 0;
            }
            if (_launcherPid > 0)
            {
                try { Process.GetProcessById(_launcherPid).Kill(); } catch { }
                _launcherPid = 0;
            }
        }

        public static void Dispose()
        {
            lock (_lock) { KillLocked(); }
        }
    }

    // Pure WPF HwndHost wrapping the persistent native WSL2 conhost.exe terminal.
    public class WslConhostHost : HwndHost
    {
        private const int WS_CHILD = 0x40000000;
        private const int WS_VISIBLE = 0x10000000;
        private const int WS_CLIPCHILDREN = 0x02000000;

        private IntPtr _containerHwnd = IntPtr.Zero;
        private int _lastW = 640;
        private int _lastH = 380;

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr CreateWindowExW(int dwExStyle, string lpClassName, string lpWindowName, int dwStyle, int x, int y, int nWidth, int nHeight, IntPtr hWndParent, IntPtr hMenu, IntPtr hInstance, IntPtr lpParam);
        [DllImport("user32.dll")] private static extern bool DestroyWindow(IntPtr hWnd);

        public int PixelWidth { get { return _lastW; } }
        public int PixelHeight { get { return _lastH; } }

        protected override HandleRef BuildWindowCore(HandleRef hwndParent)
        {
            _containerHwnd = CreateWindowExW(0, "static", "", WS_CHILD | WS_VISIBLE | WS_CLIPCHILDREN, 0, 0, _lastW, _lastH, hwndParent.Handle, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
            WslConhostSession.AttachTo(_containerHwnd, _lastW, _lastH);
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
            // Detach & hide (DO NOT kill WSL2!) so switching tabs/labs preserves live shell state!
            WslConhostSession.DetachFrom(hwnd.Handle);
            if (hwnd.Handle != IntPtr.Zero) DestroyWindow(hwnd.Handle);
            _containerHwnd = IntPtr.Zero;
        }
    }
}
