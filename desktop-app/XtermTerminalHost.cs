using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
#if HAS_WEBVIEW2
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
#endif

namespace DevOps2027Tracker
{
    // Kept in its own zero-dependency class so WebView2 assemblies aren't loaded before AssemblyResolve is registered!
    public static class VendorLoader
    {
        private static bool _installed = false;
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool SetDllDirectory(string lpPathName);

        public static void Install(string repoRoot)
        {
            if (_installed) return;
            _installed = true;
            string vendorDir = Path.Combine(repoRoot, "desktop-app", "vendor");
            if (Directory.Exists(vendorDir))
            {
                try { SetDllDirectory(vendorDir); } catch { }
            }
            AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs args)
            {
                try
                {
                    string name = new System.Reflection.AssemblyName(args.Name).Name + ".dll";
                    string candidate = Path.Combine(vendorDir, name);
                    if (File.Exists(candidate)) return System.Reflection.Assembly.LoadFrom(candidate);
                }
                catch { }
                return null;
            };
        }
    }

    // Hosts offline xterm.js inside Edge WebView2 backed by real Win32 ConPTY (WSL2 Ubuntu-24.04).
    // Automatically keeps one persistent terminal instance across tab switches & lab switches!
    // Falls back gracefully to WslConhostHost if built without desktop-app/vendor/ assets.
    public static class XtermTerminalHost
    {
        public static bool IsXtermActive
        {
            get
            {
#if HAS_WEBVIEW2
                return true;
#else
                return false;
#endif
            }
        }

        public static event Action<string> OnStateChanged;

        private static Dispatcher _uiDisp = null;

#if HAS_WEBVIEW2
        private static WebView2 _wv = null;
        private static bool _initStarted = false;
        private static bool _ready = false;
        private static bool _eventsHooked = false;
        private static string _pendingOut = "";
        private static readonly object _outLock = new object();

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool SetDllDirectory(string lpPathName);

        public static void InstallVendorResolver(string repoRoot) { VendorLoader.Install(repoRoot); }

        public static UIElement GetOrCreateElement(string repoRoot, Dispatcher disp, double height)
        {
            _uiDisp = disp;
            if (!_eventsHooked)
            {
                _eventsHooked = true;
                WslConPtySession.OnOutput += delegate(string chunk)
                {
                    if (_uiDisp == null) return;
                    if (!_ready)
                    {
                        lock (_outLock) { _pendingOut += chunk; if (_pendingOut.Length > 30000) _pendingOut = _pendingOut.Substring(_pendingOut.Length - 20000); }
                        return;
                    }
                    _uiDisp.BeginInvoke(new Action(delegate
                    {
                        try { if (_wv != null && _wv.CoreWebView2 != null) _wv.CoreWebView2.PostWebMessageAsString("O:" + chunk); } catch { }
                    }), DispatcherPriority.Background);
                };
                WslConPtySession.OnStateChanged += delegate(string st)
                {
                    Action<string> cb = OnStateChanged;
                    if (cb != null) cb(st);
                };
                if (Application.Current != null)
                {
                    Application.Current.Exit += delegate { WslConPtySession.Dispose(); };
                }
            }

            if (_wv == null)
            {
                _wv = new WebView2
                {
                    DefaultBackgroundColor = System.Drawing.Color.FromArgb(255, 4, 7, 15),
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    VerticalAlignment = VerticalAlignment.Stretch
                };
                if (!_initStarted)
                {
                    _initStarted = true;
                    InitWebViewAsync(repoRoot);
                }
            }
            else if (_wv.Parent is Border)
            {
                ((Border)_wv.Parent).Child = null;
            }
            else if (_wv.Parent is Panel)
            {
                ((Panel)_wv.Parent).Children.Remove(_wv);
            }

            _wv.Height = height;
            if (_ready && _wv.CoreWebView2 != null)
            {
                try { _wv.CoreWebView2.PostWebMessageAsString("F:"); } catch { }
            }
            return _wv;
        }

        private static async void InitWebViewAsync(string repoRoot)
        {
            try
            {
                string userDataDir = Path.Combine(repoRoot, "desktop-app", "vendor", "wv2-cache");
                if (!Directory.Exists(userDataDir)) Directory.CreateDirectory(userDataDir);
                CoreWebView2Environment env = await CoreWebView2Environment.CreateAsync(null, userDataDir);
                await _wv.EnsureCoreWebView2Async(env);

                string uiDir = Path.Combine(repoRoot, "desktop-app", "xterm-ui");
                string vendorDir = Path.Combine(repoRoot, "desktop-app", "vendor");
                _wv.CoreWebView2.SetVirtualHostNameToFolderMapping("md27.app", uiDir, CoreWebView2HostResourceAccessKind.Allow);
                _wv.CoreWebView2.SetVirtualHostNameToFolderMapping("md27.vendor", vendorDir, CoreWebView2HostResourceAccessKind.Allow);

                _wv.CoreWebView2.Settings.AreDevToolsEnabled = false;
                _wv.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
                _wv.CoreWebView2.Settings.IsStatusBarEnabled = false;
                _wv.CoreWebView2.Settings.IsZoomControlEnabled = false;

                _wv.CoreWebView2.WebMessageReceived += delegate(object s, CoreWebView2WebMessageReceivedEventArgs e)
                {
                    string msg = e.TryGetWebMessageAsString();
                    if (string.IsNullOrEmpty(msg)) return;
                    if (msg.StartsWith("I:"))
                    {
                        WslConPtySession.Write(msg.Substring(2));
                    }
                    else if (msg.StartsWith("R:"))
                    {
                        ParseResize(msg.Substring(2));
                    }
                    else if (msg.StartsWith("READY:"))
                    {
                        short c = 100, r = 28;
                        ParseDims(msg.Substring(6), out c, out r);
                        _ready = true;
                        WslConPtySession.EnsureStarted(c, r);
                        string flush;
                        lock (_outLock) { flush = _pendingOut; _pendingOut = ""; }
                        if (!string.IsNullOrEmpty(flush))
                        {
                            try { _wv.CoreWebView2.PostWebMessageAsString("O:" + flush); } catch { }
                        }
                    }
                    else if (msg.StartsWith("P:"))
                    {
                        PasteClipboard();
                    }
                };

                _wv.CoreWebView2.Navigate("https://md27.app/index.html");
            }
            catch (Exception ex)
            {
                Action<string> cb = OnStateChanged;
                if (cb != null) cb("WebView2 error: " + ex.Message);
                ResourceGuard.LogError("XtermWebView2", ex, ex.Message);
            }
        }

        private static void ParseDims(string raw, out short cols, out short rows)
        {
            cols = 100; rows = 28;
            string[] parts = (raw ?? "").Split(',');
            if (parts.Length >= 2)
            {
                short.TryParse(parts[0], out cols);
                short.TryParse(parts[1], out rows);
            }
        }

        private static void ParseResize(string raw)
        {
            short c, r;
            ParseDims(raw, out c, out r);
            WslConPtySession.Resize(c, r);
        }

        public static void SetHeight(double h)
        {
            if (_wv != null) _wv.Height = h;
        }

        public static void SendCommand(string cmd, bool pressEnter)
        {
            WslConPtySession.SendCommand(cmd, pressEnter);
            Focus();
        }

        public static void PasteClipboard()
        {
            try
            {
                if (Clipboard.ContainsText())
                {
                    string raw = Clipboard.GetText() ?? "";
                    string cleaned = raw.Replace("\r\n", "\r").Replace("\n", "\r").Trim('\r');
                    if (cleaned.Length > 0) WslConPtySession.Write(cleaned);
                }
            }
            catch { }
            Focus();
        }

        public static void SendCtrlC() { WslConPtySession.SendCtrlC(); Focus(); }
        public static void SendCtrlL() { WslConPtySession.SendCtrlL(); Focus(); }
        public static void Restart() { WslConPtySession.Restart(); Focus(); }
        public static void Focus()
        {
            try { if (_wv != null && _wv.CoreWebView2 != null) { _wv.Focus(); _wv.CoreWebView2.PostWebMessageAsString("F:"); } } catch { }
        }
#else
        public static void InstallVendorResolver(string repoRoot) { }
        public static UIElement GetOrCreateElement(string repoRoot, Dispatcher disp, double height) { return new WslConhostHost(disp) { Height = height }; }
        public static void SetHeight(double h) { }
        public static void SendCommand(string cmd, bool pressEnter) { WslConhostSession.SendTextAsync(cmd, pressEnter, _uiDisp); }
        public static void PasteClipboard()
        {
            try
            {
                if (Clipboard.ContainsText())
                {
                    string raw = (Clipboard.GetText() ?? "").Replace("\r\n", "\n").Replace("\r", "\n").Trim('\n');
                    if (raw.Length > 0) WslConhostSession.SendTextAsync(raw, false, _uiDisp);
                }
            }
            catch { }
        }
        public static void SendCtrlC() { WslConhostSession.SendCtrlC(_uiDisp); }
        public static void SendCtrlL() { WslConhostSession.SendCtrlL(_uiDisp); }
        public static void Restart() { WslConhostSession.RestartAsync(720, 420, _uiDisp); }
        public static void Focus() { WslConhostSession.Focus(); }
#endif
    }
}
