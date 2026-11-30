using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shell;
using Ellipse = System.Windows.Shapes.Ellipse;
using Line = System.Windows.Shapes.Line;
using Polyline = System.Windows.Shapes.Polyline;
using WpfPath = System.Windows.Shapes.Path;
using System.Windows.Threading;
using Forms = System.Windows.Forms;

namespace PromptOptimizerNative
{
    internal static class Win32
    {
        public const int GWL_EXSTYLE = -20;
        public const int WS_EX_NOACTIVATE = 0x08000000;
        public const int WS_EX_TOOLWINDOW = 0x00000080;
        public const int WM_MOUSEACTIVATE = 0x0021;
        public const int MA_NOACTIVATE = 3;
        public const int WM_HOTKEY = 0x0312;

        public const uint MOD_ALT = 0x0001;
        public const uint MOD_CONTROL = 0x0002;
        public const uint MOD_SHIFT = 0x0004;
        public const uint VK_O = 0x4F;

        public const ushort VK_BACK = 0x08;
        public const ushort VK_SHIFT = 0x10;
        public const ushort VK_CONTROL = 0x11;
        public const ushort VK_MENU = 0x12;
        public const ushort VK_END = 0x23;
        public const ushort VK_DELETE = 0x2E;
        public const ushort VK_A = 0x41;
        public const ushort VK_C = 0x43;
        public const ushort VK_U = 0x55;
        public const ushort VK_V = 0x56;
        public const ushort VK_LSHIFT = 0xA0;
        public const ushort VK_RSHIFT = 0xA1;
        public const ushort VK_LCONTROL = 0xA2;
        public const ushort VK_RCONTROL = 0xA3;
        public const ushort VK_LMENU = 0xA4;
        public const ushort VK_RMENU = 0xA5;

        public const uint INPUT_KEYBOARD = 1;
        public const uint KEYEVENTF_EXTENDEDKEY = 0x0001;
        public const uint KEYEVENTF_KEYUP = 0x0002;
        public const uint GA_ROOT = 2;
        public const int SW_RESTORE = 9;

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct INPUT
        {
            public uint type;
            public InputUnion U;
        }

        [StructLayout(LayoutKind.Explicit)]
        public struct InputUnion
        {
            [FieldOffset(0)]
            public KEYBDINPUT ki;
            [FieldOffset(0)]
            public MOUSEINPUT mi;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public uint mouseData;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct KEYBDINPUT
        {
            public ushort wVk;
            public ushort wScan;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [DllImport("user32.dll")]
        public static extern bool SetProcessDPIAware();

        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool BringWindowToTop(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        public static extern bool IsWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern IntPtr GetAncestor(IntPtr hWnd, uint gaFlags);

        [DllImport("user32.dll")]
        public static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool fAttach);

        [DllImport("kernel32.dll")]
        public static extern uint GetCurrentThreadId();

        [DllImport("user32.dll")]
        public static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        [DllImport("user32.dll")]
        public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

        [DllImport("user32.dll")]
        public static extern uint MapVirtualKey(uint uCode, uint uMapType);

        [DllImport("user32.dll")]
        public static extern uint GetClipboardSequenceNumber();

        [DllImport("dwmapi.dll")]
        public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [DllImport("gdi32.dll")]
        public static extern bool DeleteObject(IntPtr hObject);

        public static void ApplyRoundedChrome(IntPtr hwnd, bool dark)
        {
            if (hwnd == IntPtr.Zero) return;
            try
            {
                int darkVal = dark ? 1 : 0;
                DwmSetWindowAttribute(hwnd, 20, ref darkVal, sizeof(int)); // DWMWA_USE_IMMERSIVE_DARK_MODE
                int round = 2;
                DwmSetWindowAttribute(hwnd, 33, ref round, sizeof(int)); // DWMWA_WINDOW_CORNER_PREFERENCE = DWMWCP_ROUND
            }
            catch { }
        }

        public static string ReadWindowTitle(IntPtr hWnd)
        {
            StringBuilder sb = new StringBuilder(512);
            int len = GetWindowText(hWnd, sb, sb.Capacity);
            return len > 0 ? sb.ToString() : "";
        }

        public static double GetDpiScale()
        {
            try
            {
                using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
                {
                    return g.DpiX / 96.0;
                }
            }
            catch
            {
                return 1.0;
            }
        }

        public static IntPtr GetRootWindow(IntPtr hWnd)
        {
            if (hWnd == IntPtr.Zero) return IntPtr.Zero;
            IntPtr root = GetAncestor(hWnd, GA_ROOT);
            return root != IntPtr.Zero ? root : hWnd;
        }

        public static bool IsSameRootWindow(IntPtr a, IntPtr b)
        {
            if (a == IntPtr.Zero || b == IntPtr.Zero) return false;
            if (a == b) return true;
            return GetRootWindow(a) == GetRootWindow(b);
        }

        public static bool ForceForegroundWindow(IntPtr targetHwnd)
        {
            if (targetHwnd == IntPtr.Zero || !IsWindow(targetHwnd)) return false;
            targetHwnd = GetRootWindow(targetHwnd);

            if (IsIconic(targetHwnd))
            {
                ShowWindow(targetHwnd, SW_RESTORE);
            }
            if (IsSameRootWindow(GetForegroundWindow(), targetHwnd))
            {
                return true;
            }

            uint curThread = GetCurrentThreadId();
            IntPtr fgNow = GetForegroundWindow();
            uint fgPid;
            uint fgThread = fgNow != IntPtr.Zero ? GetWindowThreadProcessId(fgNow, out fgPid) : 0;
            uint targetPid;
            uint targetThread = GetWindowThreadProcessId(targetHwnd, out targetPid);

            bool attachedFg = false;
            bool attachedTarget = false;
            try
            {
                if (fgThread != 0 && fgThread != curThread)
                {
                    attachedFg = AttachThreadInput(curThread, fgThread, true);
                }
                if (targetThread != 0 && targetThread != curThread && targetThread != fgThread)
                {
                    attachedTarget = AttachThreadInput(curThread, targetThread, true);
                }
                BringWindowToTop(targetHwnd);
                SetForegroundWindow(targetHwnd);
            }
            catch { }
            finally
            {
                if (attachedTarget) AttachThreadInput(curThread, targetThread, false);
                if (attachedFg) AttachThreadInput(curThread, fgThread, false);
            }

            return IsSameRootWindow(GetForegroundWindow(), targetHwnd);
        }

        public static void ReleaseModifiers()
        {
            SendKey(VK_LMENU, true, false);
            SendKey(VK_RMENU, true, true);
            SendKey(VK_MENU, true, false);
            SendKey(VK_LSHIFT, true, false);
            SendKey(VK_RSHIFT, true, false);
            SendKey(VK_SHIFT, true, false);
            SendKey(VK_LCONTROL, true, false);
            SendKey(VK_RCONTROL, true, true);
            SendKey(VK_CONTROL, true, false);
        }

        public static void SendCtrlCombo(ushort keyVk)
        {
            SendCtrlCombo(keyVk, false);
        }

        public static void SendCtrlCombo(ushort keyVk, bool extended)
        {
            // Stepped keystrokes for Electron/Chromium/WebView2 renderers with minimal 8ms spacing
            SendKey(VK_CONTROL, false, false);
            Thread.Sleep(8);
            SendKey(keyVk, false, extended);
            Thread.Sleep(8);
            SendKey(keyVk, true, extended);
            Thread.Sleep(8);
            SendKey(VK_CONTROL, true, false);
        }

        public static void SendCtrlShiftCombo(ushort keyVk)
        {
            // Used for VS Code / Cursor / modern terminals where Ctrl+Shift+V invokes native terminal paste
            // and bypasses VS Code's pastePwsh (\x16) hijack on Windows PowerShell terminals.
            SendKey(VK_CONTROL, false, false);
            Thread.Sleep(8);
            SendKey(VK_SHIFT, false, false);
            Thread.Sleep(8);
            SendKey(keyVk, false, false);
            Thread.Sleep(8);
            SendKey(keyVk, true, false);
            Thread.Sleep(8);
            SendKey(VK_SHIFT, true, false);
            Thread.Sleep(8);
            SendKey(VK_CONTROL, true, false);
        }

        public static void SendSingleKey(ushort vk, bool extended)
        {
            INPUT[] arr = new INPUT[2];
            arr[0] = MakeKey(vk, false, extended);
            arr[1] = MakeKey(vk, true, extended);
            SendInput(2, arr, Marshal.SizeOf(typeof(INPUT)));
        }

        public static void SendRepeatedCtrlCombo(ushort vk, int count, bool extended)
        {
            if (count <= 0) return;
            const int batchSize = 6;
            int remaining = count;
            int cb = Marshal.SizeOf(typeof(INPUT));
            SendKey(VK_CONTROL, false, false);
            Thread.Sleep(8);
            try
            {
                while (remaining > 0)
                {
                    int n = remaining > batchSize ? batchSize : remaining;
                    INPUT[] arr = new INPUT[n * 2];
                    for (int i = 0; i < n; i++)
                    {
                        arr[i * 2] = MakeKey(vk, false, extended);
                        arr[i * 2 + 1] = MakeKey(vk, true, extended);
                    }
                    SendInput((uint)arr.Length, arr, cb);
                    remaining -= n;
                    if (remaining > 0)
                    {
                        Thread.Sleep(10);
                    }
                }
            }
            finally
            {
                Thread.Sleep(8);
                SendKey(VK_CONTROL, true, false);
            }
        }

        public static void SendRepeatedKey(ushort vk, int count, bool extended)
        {
            if (count <= 0) return;
            const int batchSize = 12;
            int remaining = count;
            int cb = Marshal.SizeOf(typeof(INPUT));
            while (remaining > 0)
            {
                int n = remaining > batchSize ? batchSize : remaining;
                INPUT[] arr = new INPUT[n * 2];
                for (int i = 0; i < n; i++)
                {
                    arr[i * 2] = MakeKey(vk, false, extended);
                    arr[i * 2 + 1] = MakeKey(vk, true, extended);
                }
                SendInput((uint)arr.Length, arr, cb);
                remaining -= n;
                if (remaining > 0)
                {
                    Thread.Sleep(4);
                }
            }
        }

        private static void SendKey(ushort vk, bool keyUp, bool extended)
        {
            INPUT[] arr = new INPUT[1];
            arr[0] = MakeKey(vk, keyUp, extended);
            SendInput(1, arr, Marshal.SizeOf(typeof(INPUT)));
        }

        private static INPUT MakeKey(ushort vk, bool keyUp, bool extended)
        {
            INPUT inp = new INPUT();
            inp.type = INPUT_KEYBOARD;
            inp.U.ki.wVk = vk;
            inp.U.ki.wScan = (ushort)MapVirtualKey(vk, 0);
            uint flags = keyUp ? KEYEVENTF_KEYUP : 0u;
            if (extended) flags |= KEYEVENTF_EXTENDEDKEY;
            inp.U.ki.dwFlags = flags;
            return inp;
        }
    }

    internal sealed class OptimizeResultDto
    {
        public string optimizedPrompt = "";
        public List<string> summary = new List<string>();
        public List<string> openQuestions = new List<string>();
        public List<string> matchedNudges = new List<string>();
        public string model = "";
        public int latencyMs = 0;
    }

    internal sealed class SavedPromptDto
    {
        public string id = "";
        public string title = "";
        public string category = "通用";
        public string content = "";
        public bool pinned = false;
        public int useCount = 0;
    }

    internal sealed class FocusSnapshot
    {
        public bool ShouldShow;
        public IntPtr TargetHwnd;
        public string ProcessName = "";
        public string WindowTitle = "";
        public bool IsTerminal;
        public double PhysX;
        public double PhysY;
        public bool AnchoredByInputRect;
    }

    internal static class StartupHelper
    {
        private static string ShortcutPath
        {
            get
            {
                string startup = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
                return Path.Combine(startup, "PromptOptimizer.lnk");
            }
        }

        public static bool IsEnabled()
        {
            return File.Exists(ShortcutPath);
        }

        public static bool SetEnabled(bool enable, string projectRoot)
        {
            string linkPath = ShortcutPath;
            if (!enable)
            {
                if (File.Exists(linkPath)) File.Delete(linkPath);
                return false;
            }

            string exePath = Assembly.GetExecutingAssembly().Location;
            Type shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType == null) return false;

            object shell = Activator.CreateInstance(shellType);
            object shortcut = shellType.InvokeMember(
                "CreateShortcut",
                BindingFlags.InvokeMethod,
                null,
                shell,
                new object[] { linkPath }
            );
            Type scType = shortcut.GetType();
            scType.InvokeMember("TargetPath", BindingFlags.SetProperty, null, shortcut, new object[] { exePath });
            if (!string.IsNullOrEmpty(projectRoot))
            {
                scType.InvokeMember("Arguments", BindingFlags.SetProperty, null, shortcut, new object[] { "--project-root \"" + projectRoot + "\"" });
                scType.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, shortcut, new object[] { Path.GetDirectoryName(exePath) });
            }
            scType.InvokeMember("Description", BindingFlags.SetProperty, null, shortcut, new object[] { "口述提示词优化器 (Alt+O)" });
            scType.InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, null);
            return File.Exists(linkPath);
        }
    }

    internal static class BackendClient
    {
        public static string BaseUrl = "http://127.0.0.1:17890";
        private static readonly JavaScriptSerializer Json = new JavaScriptSerializer { MaxJsonLength = 8 * 1024 * 1024 };

        static BackendClient()
        {
            // Eliminate .NET TCP Nagle (up to 200ms) and Expect: 100-Continue delays on local HTTP calls
            ServicePointManager.UseNagleAlgorithm = false;
            ServicePointManager.Expect100Continue = false;
            ServicePointManager.DefaultConnectionLimit = 16;
        }

        public static bool CheckHealth()
        {
            try
            {
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(BaseUrl + "/api/health");
                req.Proxy = null;
                req.Method = "GET";
                req.Timeout = 1500;
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                {
                    return resp.StatusCode == HttpStatusCode.OK;
                }
            }
            catch
            {
                return false;
            }
        }

        private static string ResolveNodeExe()
        {
            string std = @"C:\Program Files\nodejs\node.exe";
            if (File.Exists(std)) return std;
            string pathEnv = Environment.GetEnvironmentVariable("PATH") ?? "";
            foreach (string dir in pathEnv.Split(';'))
            {
                if (string.IsNullOrWhiteSpace(dir)) continue;
                try
                {
                    string candidate = Path.Combine(dir.Trim(), "node.exe");
                    if (File.Exists(candidate)) return candidate;
                }
                catch { }
            }
            return "node";
        }

        public static void EnsureServerStarted(string projectRoot)
        {
            if (CheckHealth()) return;
            if (string.IsNullOrEmpty(projectRoot)) return;

            string serverScript = Path.Combine(projectRoot, "src", "server", "server.js");
            if (!File.Exists(serverScript)) return;

            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = ResolveNodeExe();
                psi.Arguments = "\"" + serverScript + "\"";
                psi.WorkingDirectory = projectRoot;
                psi.UseShellExecute = true;
                psi.WindowStyle = ProcessWindowStyle.Hidden;
                Process.Start(psi);

                for (int i = 0; i < 20; i++)
                {
                    Thread.Sleep(250);
                    if (CheckHealth()) return;
                }
            }
            catch
            {
                // Ignored; handled by UI feedback when Optimize is invoked
            }
        }

        public static void SyncSettingsIntoBridge()
        {
            try
            {
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(BaseUrl + "/api/settings");
                req.Proxy = null;
                req.Method = "GET";
                req.Timeout = 2000;
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                using (StreamReader reader = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                {
                    Dictionary<string, object> root = Json.Deserialize<Dictionary<string, object>>(reader.ReadToEnd());
                    if (root == null || !root.ContainsKey("settings")) return;
                    Dictionary<string, object> settings = root["settings"] as Dictionary<string, object>;
                    if (settings == null) return;

                    Dictionary<string, object> widget = settings.ContainsKey("widget") ? settings["widget"] as Dictionary<string, object> : null;
                    if (widget != null)
                    {
                        List<string> procs = ReadStringList(widget, "targetProcesses");
                        if (procs.Count > 0) InputBridge.UpdateTargetApps(procs);

                        List<string> terms = ReadStringList(widget, "terminalProcesses");
                        if (terms.Count > 0) InputBridge.UpdateTerminalApps(terms);

                        List<string> titles = ReadStringList(widget, "titleKeywords");
                        if (titles.Count > 0) InputBridge.UpdateTitleKeywords(titles);

                        if (widget.ContainsKey("theme") && widget["theme"] != null)
                        {
                            string themeId = Convert.ToString(widget["theme"]);
                            if (!string.IsNullOrWhiteSpace(themeId))
                            {
                                ThemeManager.InitialThemeId = themeId.Trim();
                                if (Application.Current != null)
                                {
                                    Application.Current.Dispatcher.BeginInvoke(new Action(delegate
                                    {
                                        ThemeManager.ApplyTheme(themeId.Trim(), false);
                                    }));
                                }
                            }
                        }
                    }

                    Dictionary<string, object> llm = settings.ContainsKey("llm") ? settings["llm"] as Dictionary<string, object> : null;
                    if (llm != null && llm.ContainsKey("defaultModel"))
                    {
                        InputBridge.DefaultModelId = Convert.ToString(llm["defaultModel"]) ?? "deepseek-v4.1-flash";
                    }
                }
            }
            catch
            {
                // Keep defaults if settings fetch fails
            }
        }

        private static OptimizeResultDto ParseOptimizeResult(Dictionary<string, object> resObj)
        {
            OptimizeResultDto dto = new OptimizeResultDto();
            if (resObj != null)
            {
                if (resObj.ContainsKey("optimizedPrompt")) dto.optimizedPrompt = Convert.ToString(resObj["optimizedPrompt"]);
                if (resObj.ContainsKey("model")) dto.model = Convert.ToString(resObj["model"]);
                if (resObj.ContainsKey("latencyMs")) dto.latencyMs = Convert.ToInt32(resObj["latencyMs"]);
                dto.summary = ReadStringList(resObj, "summary");
                dto.openQuestions = ReadStringList(resObj, "openQuestions");
                dto.matchedNudges = ReadStringList(resObj, "matchedNudges");
            }
            return dto;
        }

        public static OptimizeResultDto OptimizeStream(
            string rawText,
            string mode,
            string model,
            string targetApp,
            Action<string> onLivePrompt)
        {
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(BaseUrl + "/api/optimize/stream");
            req.Proxy = null;
            req.Method = "POST";
            req.ContentType = "application/json; charset=utf-8";
            req.Accept = "text/event-stream";
            req.Timeout = 50000;
            req.ReadWriteTimeout = 50000;

            Dictionary<string, object> payload = new Dictionary<string, object>();
            payload["rawText"] = rawText;
            payload["mode"] = mode;
            if (!string.IsNullOrEmpty(model)) payload["model"] = model;
            if (!string.IsNullOrEmpty(targetApp)) payload["targetApp"] = targetApp;

            byte[] bytes = Encoding.UTF8.GetBytes(Json.Serialize(payload));
            req.ContentLength = bytes.Length;
            using (Stream reqStream = req.GetRequestStream())
            {
                reqStream.Write(bytes, 0, bytes.Length);
            }

            using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
            using (Stream respStream = resp.GetResponseStream())
            using (StreamReader reader = new StreamReader(respStream, Encoding.UTF8, false, 256))
            {
                string currentEvent = "";
                string line;
                OptimizeResultDto finalDto = null;

                while ((line = reader.ReadLine()) != null)
                {
                    if (line.Length == 0)
                    {
                        currentEvent = "";
                        continue;
                    }
                    if (line.StartsWith("event:", StringComparison.Ordinal))
                    {
                        currentEvent = line.Substring(6).Trim();
                        continue;
                    }
                    if (line.StartsWith("data:", StringComparison.Ordinal))
                    {
                        string dataJson = line.Substring(5).Trim();
                        if (string.IsNullOrEmpty(dataJson)) continue;

                        Dictionary<string, object> evObj = Json.Deserialize<Dictionary<string, object>>(dataJson);
                        if (evObj == null) continue;

                        if (currentEvent == "progress")
                        {
                            if (onLivePrompt != null && evObj.ContainsKey("livePrompt") && evObj["livePrompt"] != null)
                            {
                                onLivePrompt(Convert.ToString(evObj["livePrompt"]));
                            }
                        }
                        else if (currentEvent == "done")
                        {
                            Dictionary<string, object> resObj = evObj.ContainsKey("result")
                                ? evObj["result"] as Dictionary<string, object>
                                : null;
                            finalDto = ParseOptimizeResult(resObj);
                        }
                        else if (currentEvent == "error")
                        {
                            string errMsg = evObj.ContainsKey("error") ? Convert.ToString(evObj["error"]) : "流式整理失败";
                            throw new Exception(errMsg);
                        }
                    }
                }

                if (finalDto != null) return finalDto;
            }

            return Optimize(rawText, mode, model, targetApp);
        }

        public static OptimizeResultDto Optimize(string rawText, string mode, string model, string targetApp)
        {
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(BaseUrl + "/api/optimize");
            req.Proxy = null;
            req.Method = "POST";
            req.ContentType = "application/json; charset=utf-8";
            req.Timeout = 50000;

            Dictionary<string, object> payload = new Dictionary<string, object>();
            payload["rawText"] = rawText;
            payload["mode"] = mode;
            if (!string.IsNullOrEmpty(model)) payload["model"] = model;
            if (!string.IsNullOrEmpty(targetApp)) payload["targetApp"] = targetApp;

            byte[] bytes = Encoding.UTF8.GetBytes(Json.Serialize(payload));
            req.ContentLength = bytes.Length;
            using (Stream reqStream = req.GetRequestStream())
            {
                reqStream.Write(bytes, 0, bytes.Length);
            }

            try
            {
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                using (StreamReader reader = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                {
                    string body = reader.ReadToEnd();
                    Dictionary<string, object> root = Json.Deserialize<Dictionary<string, object>>(body);
                    if (root == null || !root.ContainsKey("ok") || !(bool)root["ok"])
                    {
                        string errMsg = (root != null && root.ContainsKey("error")) ? Convert.ToString(root["error"]) : "未知服务端错误";
                        throw new Exception(errMsg);
                    }

                    Dictionary<string, object> resObj = root["result"] as Dictionary<string, object>;
                    return ParseOptimizeResult(resObj);
                }
            }
            catch (WebException wex)
            {
                if (wex.Response != null)
                {
                    using (StreamReader sr = new StreamReader(wex.Response.GetResponseStream(), Encoding.UTF8))
                    {
                        string errJson = sr.ReadToEnd();
                        try
                        {
                            Dictionary<string, object> errObj = Json.Deserialize<Dictionary<string, object>>(errJson);
                            if (errObj != null && errObj.ContainsKey("error"))
                                throw new Exception(Convert.ToString(errObj["error"]));
                        }
                        catch (Exception inner)
                        {
                            if (inner.Message != errJson) throw;
                        }
                        throw new Exception("HTTP 错误: " + errJson);
                    }
                }
                throw;
            }
        }

        private static List<string> ReadStringList(Dictionary<string, object> dict, string key)
        {
            List<string> list = new List<string>();
            if (!dict.ContainsKey(key) || dict[key] == null) return list;
            IEnumerable enumerable = dict[key] as IEnumerable;
            if (enumerable == null) return list;
            foreach (object item in enumerable)
            {
                if (item != null) list.Add(Convert.ToString(item));
            }
            return list;
        }

        private static Dictionary<string, object> SendJsonApi(string method, string pathAndQuery, Dictionary<string, object> payload)
        {
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(BaseUrl + pathAndQuery);
            req.Proxy = null;
            req.Method = method;
            req.Timeout = 10000;
            if (payload != null)
            {
                req.ContentType = "application/json; charset=utf-8";
                byte[] bytes = Encoding.UTF8.GetBytes(Json.Serialize(payload));
                req.ContentLength = bytes.Length;
                using (Stream reqStream = req.GetRequestStream())
                {
                    reqStream.Write(bytes, 0, bytes.Length);
                }
            }
            else if (method == "POST" || method == "PUT")
            {
                req.ContentLength = 0;
            }

            try
            {
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                using (StreamReader reader = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                {
                    string body = reader.ReadToEnd();
                    Dictionary<string, object> root = Json.Deserialize<Dictionary<string, object>>(body);
                    if (root == null || !root.ContainsKey("ok") || !(bool)root["ok"])
                    {
                        string errMsg = (root != null && root.ContainsKey("error")) ? Convert.ToString(root["error"]) : "服务端返回错误";
                        throw new Exception(errMsg);
                    }
                    return root;
                }
            }
            catch (WebException wex)
            {
                if (wex.Response != null)
                {
                    using (StreamReader sr = new StreamReader(wex.Response.GetResponseStream(), Encoding.UTF8))
                    {
                        string errJson = sr.ReadToEnd();
                        try
                        {
                            Dictionary<string, object> errObj = Json.Deserialize<Dictionary<string, object>>(errJson);
                            if (errObj != null && errObj.ContainsKey("error"))
                                throw new Exception(Convert.ToString(errObj["error"]));
                        }
                        catch (Exception inner)
                        {
                            if (inner.Message != errJson) throw;
                        }
                        throw new Exception("HTTP 错误: " + errJson);
                    }
                }
                throw;
            }
        }

        private static SavedPromptDto ParseSavedPrompt(Dictionary<string, object> d)
        {
            SavedPromptDto dto = new SavedPromptDto();
            if (d == null) return dto;
            if (d.ContainsKey("id") && d["id"] != null) dto.id = Convert.ToString(d["id"]);
            if (d.ContainsKey("title") && d["title"] != null) dto.title = Convert.ToString(d["title"]);
            if (d.ContainsKey("category") && d["category"] != null) dto.category = Convert.ToString(d["category"]);
            if (d.ContainsKey("content") && d["content"] != null) dto.content = Convert.ToString(d["content"]);
            if (d.ContainsKey("pinned") && d["pinned"] != null) dto.pinned = Convert.ToBoolean(d["pinned"]);
            if (d.ContainsKey("useCount") && d["useCount"] != null) dto.useCount = Convert.ToInt32(d["useCount"]);
            return dto;
        }

        public static List<SavedPromptDto> ListPrompts(string query)
        {
            string qs = string.IsNullOrWhiteSpace(query) ? "" : ("?q=" + Uri.EscapeDataString(query.Trim()));
            Dictionary<string, object> root = SendJsonApi("GET", "/api/prompts" + qs, null);
            List<SavedPromptDto> result = new List<SavedPromptDto>();
            if (root.ContainsKey("items") && root["items"] is IEnumerable)
            {
                foreach (object o in (IEnumerable)root["items"])
                {
                    Dictionary<string, object> d = o as Dictionary<string, object>;
                    if (d != null) result.Add(ParseSavedPrompt(d));
                }
            }
            return result;
        }

        public static SavedPromptDto CreatePrompt(string title, string category, string content, bool pinned)
        {
            Dictionary<string, object> payload = new Dictionary<string, object>();
            payload["title"] = title ?? "";
            payload["category"] = string.IsNullOrWhiteSpace(category) ? "通用" : category.Trim();
            payload["content"] = content ?? "";
            payload["pinned"] = pinned;
            Dictionary<string, object> root = SendJsonApi("POST", "/api/prompts", payload);
            return ParseSavedPrompt(root.ContainsKey("item") ? root["item"] as Dictionary<string, object> : null);
        }

        public static SavedPromptDto UpdatePrompt(string id, string title, string category, string content, bool pinned)
        {
            Dictionary<string, object> payload = new Dictionary<string, object>();
            payload["title"] = title ?? "";
            payload["category"] = string.IsNullOrWhiteSpace(category) ? "通用" : category.Trim();
            payload["content"] = content ?? "";
            payload["pinned"] = pinned;
            Dictionary<string, object> root = SendJsonApi("PUT", "/api/prompts/" + Uri.EscapeDataString(id), payload);
            return ParseSavedPrompt(root.ContainsKey("item") ? root["item"] as Dictionary<string, object> : null);
        }

        public static bool DeletePrompt(string id)
        {
            SendJsonApi("DELETE", "/api/prompts/" + Uri.EscapeDataString(id), null);
            return true;
        }

        public static void RecordPromptUse(string id)
        {
            if (string.IsNullOrEmpty(id)) return;
            try
            {
                SendJsonApi("POST", "/api/prompts/" + Uri.EscapeDataString(id) + "/use", null);
            }
            catch { }
        }

        public static void SaveWidgetTheme(string themeId)
        {
            if (string.IsNullOrWhiteSpace(themeId)) return;
            try
            {
                Dictionary<string, object> widgetObj = new Dictionary<string, object>();
                widgetObj["theme"] = themeId.Trim();
                Dictionary<string, object> payload = new Dictionary<string, object>();
                payload["widget"] = widgetObj;
                SendJsonApi("PUT", "/api/settings", payload);
            }
            catch { }
        }
    }

    internal static class InputBridge
    {
        public static volatile string DefaultModelId = "deepseek-v4.1-flash";

        private static readonly object LockObj = new object();

        public static HashSet<string> TargetApps = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "antigravity", "claude", "codex", "codex-app", "chatgpt", "dsh", "dsh-desktop", "deepseek", "deepseek harness",
            "code", "code - insiders", "cursor", "windsurf", "codebuddy", "codebuddy cn", "workbuddy", "trae", "zed",
            "windowsterminal", "openconsole", "powershell", "pwsh", "cmd", "conhost", "cncmd", "wezterm-gui", "alacritty", "mintty", "tabby", "hyper",
            "chrome", "msedge", "brave", "firefox", "arc", "electron"
        };

        public static HashSet<string> TerminalApps = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "windowsterminal", "openconsole", "powershell", "pwsh", "cmd", "conhost", "cncmd", "wezterm-gui", "alacritty", "mintty", "tabby", "hyper"
        };

        public static HashSet<string> BrowserApps = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "chrome", "msedge", "brave", "firefox", "arc"
        };

        public static List<string> TitleKeywords = new List<string>
        {
            "antigravity", "claude", "codex", "deepseek", "deepseek harness", "dsh", "chatgpt", "gemini", "aistudio", "ai studio",
            "copilot", "cursor", "codebuddy", "workbuddy", "kimi", "qwen", "通义", "豆包", "doubao", "grok", "perplexity", "poe", "提示词优化"
        };

        public static void UpdateTargetApps(IEnumerable<string> names)
        {
            lock (LockObj) { TargetApps = new HashSet<string>(names, StringComparer.OrdinalIgnoreCase); }
        }

        public static void UpdateTerminalApps(IEnumerable<string> names)
        {
            lock (LockObj) { TerminalApps = new HashSet<string>(names, StringComparer.OrdinalIgnoreCase); }
        }

        public static void UpdateTitleKeywords(IEnumerable<string> kws)
        {
            lock (LockObj) { TitleKeywords = new List<string>(kws); }
        }

        public static bool IsTerminalApp(string procName)
        {
            lock (LockObj) { return TerminalApps.Contains(procName); }
        }

        public static bool MatchesAiTarget(string procName, string windowTitle)
        {
            lock (LockObj)
            {
                bool inProcList = TargetApps.Contains(procName);
                bool isBrowser = BrowserApps.Contains(procName);

                if (isBrowser)
                {
                    // For browsers, match AI web app titles so unrelated tabs stay clean
                    return TitleContainsKeyword(windowTitle);
                }

                if (inProcList) return true;
                return TitleContainsKeyword(windowTitle);
            }
        }

        private static bool TitleContainsKeyword(string title)
        {
            if (string.IsNullOrEmpty(title)) return false;
            foreach (string kw in TitleKeywords)
            {
                if (!string.IsNullOrEmpty(kw) && title.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }
            return false;
        }

        internal static bool LooksLikePageUrl(string val)
        {
            if (string.IsNullOrWhiteSpace(val)) return false;
            string s = val.Trim();
            if (s.IndexOf('\n') >= 0 || s.IndexOf('\r') >= 0) return false;
            string[] schemes = new string[]
            {
                "vscode-file://",
                "vscode-webview://",
                "file://",
                "http://",
                "https://",
                "app://",
                "chrome://",
                "chrome-extension://",
                "edge://",
                "devtools://",
                "about:",
                "data:"
            };
            foreach (string scheme in schemes)
            {
                if (s.StartsWith(scheme, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        internal static bool LooksLikeInternalAppUrl(string val)
        {
            if (string.IsNullOrWhiteSpace(val)) return false;
            string s = val.Trim();
            if (s.IndexOf('\n') >= 0 || s.IndexOf('\r') >= 0) return false;
            string[] schemes = new string[]
            {
                "vscode-file://",
                "vscode-webview://",
                "chrome-extension://",
                "devtools://",
                "chrome://"
            };
            foreach (string scheme in schemes)
            {
                if (s.StartsWith(scheme, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        private static bool TryGetClipboardText(out string text)
        {
            text = null;
            for (int i = 0; i < 4; i++)
            {
                try
                {
                    if (System.Windows.Clipboard.ContainsText())
                    {
                        text = System.Windows.Clipboard.GetText();
                        return true;
                    }
                    return false;
                }
                catch
                {
                    Thread.Sleep(25);
                }
            }
            return false;
        }

        private static void TryClearClipboard()
        {
            for (int i = 0; i < 4; i++)
            {
                try
                {
                    System.Windows.Clipboard.Clear();
                    return;
                }
                catch
                {
                    Thread.Sleep(25);
                }
            }
        }

        public static bool SetClipboardTextOnSta(string text)
        {
            return TrySetClipboardText(text);
        }

        private static bool TrySetClipboardText(string text)
        {
            if (text == null) return false;
            for (int i = 0; i < 4; i++)
            {
                try
                {
                    System.Windows.Clipboard.SetText(text);
                    return true;
                }
                catch
                {
                    Thread.Sleep(20);
                }
            }
            return false;
        }

        internal static bool IsIntegratedTerminalElement(string className, string elementName, string automationId)
        {
            string cls = className ?? "";
            string name = elementName ?? "";
            string aid = automationId ?? "";

            // Universal across VS Code, Cursor, Antigravity, Windsurf, CodeBuddy, WorkBuddy, Trae, Hyper, Tabby (@xterm/xterm)
            if (cls.IndexOf("xterm", StringComparison.OrdinalIgnoreCase) >= 0 ||
                cls.IndexOf("terminal-textarea", StringComparison.OrdinalIgnoreCase) >= 0 ||
                aid.IndexOf("xterm", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }

            if ((name.StartsWith("Terminal ", StringComparison.OrdinalIgnoreCase) ||
                 name.StartsWith("终端 ", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(name, "Terminal input", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(name, "终端输入", StringComparison.OrdinalIgnoreCase)) &&
                cls.IndexOf("monaco", StringComparison.OrdinalIgnoreCase) < 0 &&
                cls.IndexOf("chat", StringComparison.OrdinalIgnoreCase) < 0)
            {
                return true;
            }

            return false;
        }

        public static string TryReadFocusedValueSafe()
        {
            bool unused;
            return TryReadFocusedValueSafe(out unused);
        }

        [HandleProcessCorruptedStateExceptions]
        [SecurityCritical]
        public static string TryReadFocusedValueSafe(out bool isIntegratedTerminal)
        {
            isIntegratedTerminal = false;
            // Never call TextPatternRange.GetText() here: UIAutomationCore.dll on Windows 11
            // can throw an uncatchable native AccessViolationException (0xc0000005) on empty
            // Electron/Chromium contenteditable fields.
            // Allow Edit / Document / Custom (Chromium rich contenteditable inputs in Antigravity,
            // Codex, WorkBuddy, and xterm-helper-textarea in VS Code's integrated terminal).
            try
            {
                AutomationElement focused = AutomationElement.FocusedElement;
                if (focused != null)
                {
                    string cls = "";
                    string name = "";
                    string aid = "";
                    try { cls = focused.Current.ClassName ?? ""; } catch { }
                    try { name = focused.Current.Name ?? ""; } catch { }
                    try { aid = focused.Current.AutomationId ?? ""; } catch { }

                    if (IsIntegratedTerminalElement(cls, name, aid))
                    {
                        isIntegratedTerminal = true;
                    }

                    ControlType ct = focused.Current.ControlType;
                    bool allowedType = (ct == ControlType.Edit || ct == ControlType.Document || ct == ControlType.Custom);
                    if (!allowedType)
                    {
                        return "";
                    }
                    if (focused.Current.IsPassword)
                    {
                        return "";
                    }

                    object vpObj;
                    if (focused.TryGetCurrentPattern(ValuePattern.Pattern, out vpObj))
                    {
                        ValuePattern vp = (ValuePattern)vpObj;
                        if (ct == ControlType.Edit && vp.Current.IsReadOnly)
                        {
                            return "";
                        }
                        string val = vp.Current.Value;
                        if (!string.IsNullOrWhiteSpace(val))
                        {
                            string trimmed = val.Trim();
                            if (LooksLikePageUrl(trimmed))
                            {
                                return "";
                            }
                            return trimmed;
                        }
                    }
                }
            }
            catch
            {
                // Safely absorb managed and corrupted-state UIA exceptions
            }
            return "";
        }

        private static string TryCopySelectionToClipboard(uint seqBefore, int maxPolls)
        {
            Win32.ReleaseModifiers();
            Thread.Sleep(12);
            Win32.SendCtrlCombo(Win32.VK_A);
            Thread.Sleep(30);
            Win32.SendCtrlCombo(Win32.VK_C);

            for (int i = 0; i < maxPolls; i++)
            {
                Thread.Sleep(10);
                if (Win32.GetClipboardSequenceNumber() != seqBefore)
                {
                    string txt;
                    if (TryGetClipboardText(out txt) && !string.IsNullOrWhiteSpace(txt))
                    {
                        return txt;
                    }
                }
            }
            return "";
        }

        private static bool WaitForTargetForeground(IntPtr targetHwnd, int maxWaitMs)
        {
            if (targetHwnd == IntPtr.Zero || !Win32.IsWindow(targetHwnd)) return false;
            if (Win32.IsSameRootWindow(Win32.GetForegroundWindow(), targetHwnd)) return true;

            int elapsed = 0;
            bool retried = false;
            while (elapsed < maxWaitMs)
            {
                Thread.Sleep(8);
                elapsed += 8;
                if (Win32.IsSameRootWindow(Win32.GetForegroundWindow(), targetHwnd))
                {
                    return true;
                }
                if (!retried && elapsed >= 48)
                {
                    retried = true;
                    Win32.ForceForegroundWindow(targetHwnd);
                }
            }
            return Win32.IsSameRootWindow(Win32.GetForegroundWindow(), targetHwnd);
        }

        public static string CaptureDraftFromTarget(IntPtr targetHwnd, bool isTerminal)
        {
            return CaptureDraftFromTarget(targetHwnd, isTerminal, "", false);
        }

        public static string CaptureDraftFromTarget(IntPtr targetHwnd, bool isTerminal, string preCapturedUia)
        {
            return CaptureDraftFromTarget(targetHwnd, isTerminal, preCapturedUia, false);
        }

        public static string CaptureDraftFromTarget(IntPtr targetHwnd, bool isTerminal, string preCapturedUia, bool uiaAlreadyProbed)
        {
            // 1. Return pre-captured UIA ValuePattern text immediately (works safely for both GUI inputs
            //    and VS Code's xterm-helper-textarea without sending any keystrokes!)
            if (!string.IsNullOrWhiteSpace(preCapturedUia) && !LooksLikePageUrl(preCapturedUia))
            {
                return preCapturedUia.Trim();
            }

            if (!uiaAlreadyProbed && !isTerminal)
            {
                bool detectedIntegratedTerm;
                string uiaVal = TryReadFocusedValueSafe(out detectedIntegratedTerm);
                if (!string.IsNullOrWhiteSpace(uiaVal))
                {
                    return uiaVal;
                }
                if (detectedIntegratedTerm)
                {
                    isTerminal = true;
                }
            }

            // 2. Terminal safety rule: NEVER send Ctrl+A or Ctrl+C (SIGINT!) into standalone or integrated terminals
            if (isTerminal)
            {
                return "";
            }

            // 3. GUI / Electron / Browser fallback: sequence-verified Ctrl+A, Ctrl+C -> restore clipboard
            string backupClipboard;
            bool hadText = TryGetClipboardText(out backupClipboard);
            TryClearClipboard();
            uint seqBefore = Win32.GetClipboardSequenceNumber();

            bool alreadyForeground = (targetHwnd != IntPtr.Zero && Win32.IsSameRootWindow(Win32.GetForegroundWindow(), targetHwnd));
            if (targetHwnd != IntPtr.Zero && !alreadyForeground)
            {
                Win32.ForceForegroundWindow(targetHwnd);
                if (!WaitForTargetForeground(targetHwnd, 120))
                {
                    if (hadText && backupClipboard != null) TrySetClipboardText(backupClipboard);
                    return "";
                }
                Thread.Sleep(20);
            }

            // Guard against sending Ctrl+A/Ctrl+C to a wrong foreground window
            if (targetHwnd != IntPtr.Zero && !Win32.IsSameRootWindow(Win32.GetForegroundWindow(), targetHwnd))
            {
                if (hadText && backupClipboard != null) TrySetClipboardText(backupClipboard);
                return "";
            }

            string captured = TryCopySelectionToClipboard(seqBefore, 18);

            if (hadText && backupClipboard != null)
            {
                TrySetClipboardText(backupClipboard);
            }

            string trimmed = (captured ?? "").Trim();
            if (LooksLikeInternalAppUrl(trimmed))
            {
                return "";
            }
            return trimmed;
        }

        internal static bool ShouldUseCtrlShiftPaste(string processName, bool isIntegratedTerminal)
        {
            if (isIntegratedTerminal) return true;
            if (string.IsNullOrWhiteSpace(processName)) return false;
            string p = processName.Trim().ToLowerInvariant();
            return p == "windowsterminal" || p == "wezterm-gui" || p == "alacritty" || p == "tabby" || p == "hyper";
        }

        internal static int CountDraftLines(string text)
        {
            if (string.IsNullOrEmpty(text)) return 1;
            int lines = 1;
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == '\n') lines++;
            }
            return lines;
        }

        internal static int EstimateClearWordCount(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return 12;
            int words = 0;
            bool inToken = false;
            for (int i = 0; i < text.Length; i++)
            {
                char ch = text[i];
                bool isSep = char.IsWhiteSpace(ch) || char.IsPunctuation(ch) || char.IsSymbol(ch);
                if (isSep)
                {
                    inToken = false;
                }
                else if (!inToken)
                {
                    inToken = true;
                    words++;
                }
            }
            return words > 0 ? words : 1;
        }

        private static void SendPasteShortcut(bool useCtrlShiftPaste)
        {
            if (useCtrlShiftPaste)
            {
                Win32.SendCtrlShiftCombo(Win32.VK_V);
            }
            else
            {
                Win32.SendCtrlCombo(Win32.VK_V);
            }
        }

        public static bool InsertPreparedClipboardIntoTarget(IntPtr targetHwnd)
        {
            return InsertPreparedClipboardIntoTarget(targetHwnd, false);
        }

        public static bool InsertPreparedClipboardIntoTarget(IntPtr targetHwnd, bool useCtrlShiftPaste)
        {
            if (targetHwnd == IntPtr.Zero) return false;
            if (!WaitForTargetForeground(targetHwnd, 200))
            {
                // Hard safety gate: NEVER paste into a different window (e.g. DeepSeek Harness vs Codex)
                return false;
            }
            Thread.Sleep(25);
            if (!Win32.IsSameRootWindow(Win32.GetForegroundWindow(), targetHwnd))
            {
                return false;
            }
            Win32.ReleaseModifiers();
            Thread.Sleep(10);
            SendPasteShortcut(useCtrlShiftPaste);
            return true;
        }

        public static void InsertPromptIntoTarget(IntPtr targetHwnd, bool isTerminal, string promptText)
        {
            if (string.IsNullOrEmpty(promptText)) return;
            TrySetClipboardText(promptText);
            if (targetHwnd == IntPtr.Zero) return;
            Win32.ForceForegroundWindow(targetHwnd);
            InsertPreparedClipboardIntoTarget(targetHwnd, isTerminal);
        }

        private static void ClearCliInputBuffer(int clearLengthHint, int draftLineCount, int draftWordCount)
        {
            // Fast, ConPTY-safe CLI clear that never floods OpenConsole.exe with 500+ Backspace events:
            // 1. End + Ctrl+U (not intercepted by VS Code) clears arbitrarily long lines (300..5000+ chars)
            //    in O(1) inside agy, Claude Code, Codex CLI, bash, zsh, and REPLs.
            //    Repeat across lines when the captured draft spans multiple lines.
            // 2. Paced Ctrl+Backspace (mapped by VS Code to \x17 / \b in cmd, and BackwardKillWord in PSReadLine)
            //    clears bare PowerShell/cmd buffers AND removes any ^U echoed by PowerShell/cmd.
            int lines = Math.Min(10, Math.Max(1, draftLineCount));
            for (int l = 0; l < lines; l++)
            {
                Win32.SendSingleKey(Win32.VK_END, true);
                Thread.Sleep(12);
                Win32.SendCtrlCombo(Win32.VK_U);
                Thread.Sleep(12);
                if (l < lines - 1)
                {
                    Win32.SendSingleKey(Win32.VK_BACK, false);
                    Thread.Sleep(12);
                }
            }

            int estWords = draftWordCount > 0 ? draftWordCount : Math.Max(12, clearLengthHint / 10);
            int wordClears = Math.Min(64, Math.Max(10, estWords + 8));
            Win32.SendRepeatedCtrlCombo(Win32.VK_BACK, wordClears, false);
            Thread.Sleep(12);
            Win32.SendRepeatedKey(Win32.VK_BACK, 10, false);
            Thread.Sleep(12);
            Win32.SendRepeatedCtrlCombo(Win32.VK_DELETE, 4, true);
            Thread.Sleep(65);
        }

        public static bool WriteBackPreparedClipboard(IntPtr targetHwnd, bool isTerminal, bool pasteOnly)
        {
            return WriteBackPreparedClipboard(targetHwnd, isTerminal, pasteOnly, 140, 1, 16, false);
        }

        public static bool WriteBackPreparedClipboard(IntPtr targetHwnd, bool isTerminal, bool pasteOnly, int clearLengthHint)
        {
            return WriteBackPreparedClipboard(targetHwnd, isTerminal, pasteOnly, clearLengthHint, 1, Math.Max(12, clearLengthHint / 10), false);
        }

        public static bool WriteBackPreparedClipboard(
            IntPtr targetHwnd,
            bool isTerminal,
            bool pasteOnly,
            int clearLengthHint,
            int draftLineCount,
            int draftWordCount,
            bool useCtrlShiftPaste)
        {
            if (targetHwnd == IntPtr.Zero) return false;
            if (!WaitForTargetForeground(targetHwnd, 220))
            {
                // Hard safety gate: abort keystrokes rather than overwriting another open AI app's input
                return false;
            }

            // Give Electron / WebView2 / WinUI / xterm inner editor ~25ms to settle focus after foreground activation
            Thread.Sleep(25);
            if (!Win32.IsSameRootWindow(Win32.GetForegroundWindow(), targetHwnd))
            {
                return false;
            }

            Win32.ReleaseModifiers();
            Thread.Sleep(10);

            if (pasteOnly)
            {
                SendPasteShortcut(useCtrlShiftPaste);
            }
            else if (isTerminal)
            {
                ClearCliInputBuffer(clearLengthHint, draftLineCount, draftWordCount);
                if (!Win32.IsSameRootWindow(Win32.GetForegroundWindow(), targetHwnd))
                {
                    return false;
                }
                SendPasteShortcut(useCtrlShiftPaste);
            }
            else
            {
                Win32.SendCtrlCombo(Win32.VK_A);
                Thread.Sleep(35);
                Win32.SendCtrlCombo(Win32.VK_V);
            }
            return true;
        }

        public static void WriteBackToTarget(IntPtr targetHwnd, bool isTerminal, string finalPrompt, bool pasteOnly)
        {
            if (string.IsNullOrEmpty(finalPrompt)) return;
            TrySetClipboardText(finalPrompt);
            if (targetHwnd == IntPtr.Zero) return;
            Win32.ForceForegroundWindow(targetHwnd);
            WriteBackPreparedClipboard(
                targetHwnd,
                isTerminal,
                pasteOnly,
                finalPrompt.Length,
                CountDraftLines(finalPrompt),
                EstimateClearWordCount(finalPrompt),
                isTerminal
            );
        }
    }

    internal sealed class ThemeSpec
    {
        public string Id;
        public string Name;
        public string Code;
        public SolidColorBrush TopBg;
        public SolidColorBrush PageBg;
        public SolidColorBrush CardBg;
        public SolidColorBrush WellBg;
        public SolidColorBrush CtrlBg;
        public SolidColorBrush CtrlHover;
        public SolidColorBrush CtrlInk;
        public SolidColorBrush Primary;
        public SolidColorBrush PrimaryHover;
        public SolidColorBrush Accent;
        public SolidColorBrush SoftWash;
        public SolidColorBrush Border;
        public SolidColorBrush BorderStrong;
        public SolidColorBrush Ink;
        public SolidColorBrush InkSub;
        public SolidColorBrush InkMuted;
        public SolidColorBrush PopupBg;
    }

    internal static class ThemeManager
    {
        public static volatile string InitialThemeId = "glacier";
        public static event Action<ThemeSpec> ThemeChanged;

        public static readonly SolidColorBrush PositiveBrush = FrozenRgb(5, 150, 105);   // #059669 Emerald
        public static readonly SolidColorBrush WarnBrush = FrozenRgb(217, 119, 6);       // #D97706 Amber
        public static readonly SolidColorBrush DangerBrush = FrozenRgb(220, 38, 38);     // #DC2626 Red

        public static readonly ThemeSpec[] Themes = new ThemeSpec[]
        {
            // #03 冰川微光
            MakeTheme("glacier", "冰川微光", "#03",
                "#F8FCFE", "#EEF6FA", "#FFFFFF", "#F5FAFD",
                "#E6F4FA", "#D2ECFA", "#075985",
                "#0284C7", "#0369A1", "#06B6D4", "#E0F2FE",
                "#D0E7F3", "#A4D1E8", "#0C2334", "#3F5F73", "#648396"),
            // #11 景德青花
            MakeTheme("porcelain", "景德青花", "#11",
                "#F5F8FC", "#F9FAFC", "#FFFFFF", "#FBFCFE",
                "#E8EFFA", "#D7E4F7", "#244180",
                "#2B4C9B", "#213C7E", "#4F73C7", "#EDF2FB",
                "#D7E2F2", "#B5C9E6", "#18284A", "#4F6285", "#7486A6"),
            // #12 雾霾蓝白
            MakeTheme("morandi", "雾霾蓝白", "#12",
                "#EEF3F8", "#F4F7FA", "#FFFFFF", "#F8FAFC",
                "#E5EDF5", "#D4E1EE", "#355373",
                "#557AA1", "#46688C", "#799EC4", "#ECF2F8",
                "#D6E1EC", "#B4C6D9", "#1F3042", "#55697D", "#788B9E"),
            // #14 靛染蓝布
            MakeTheme("indigo", "靛染蓝布", "#14",
                "#F1F4F9", "#F7F9FC", "#FFFFFF", "#FAFBFD",
                "#E6ECF5", "#D6E0EE", "#283D6B",
                "#2E477A", "#233863", "#5270AB", "#EBF0F8",
                "#D6DFEC", "#B3C3DC", "#17233D", "#4D5D7A", "#73829C"),
            // #17 薄荷海风
            MakeTheme("mint", "薄荷海风", "#17",
                "#E4F6FA", "#EEF9FB", "#FFFFFF", "#F6FCFD",
                "#DAF2F7", "#C2E9F2", "#0E6B82",
                "#0891B2", "#0E7490", "#22D3EE", "#E2F7FB",
                "#C4E8F0", "#95D5E4", "#0C2E38", "#416873", "#678D96"),
            // #19 极光冰蓝
            MakeTheme("arctic", "极光冰蓝", "#19",
                "#E2EFF8", "#EBF4FA", "#FFFFFF", "#F6FAFD",
                "#DCECF7", "#C7E1F3", "#075985",
                "#0369A1", "#075985", "#38BDF8", "#E2F2FC",
                "#C5DFEF", "#98C5E2", "#0B2538", "#43647A", "#6A899E")
        };

        public static ThemeSpec Current = Themes[0];

        public static ThemeSpec Find(string id)
        {
            if (!string.IsNullOrWhiteSpace(id))
            {
                string key = id.Trim();
                foreach (ThemeSpec t in Themes)
                {
                    if (string.Equals(t.Id, key, StringComparison.OrdinalIgnoreCase))
                    {
                        return t;
                    }
                }
            }
            return Themes[0];
        }

        public static void ApplyTheme(string id, bool persistToServer)
        {
            ThemeSpec spec = Find(id);
            Current = spec;
            InitialThemeId = spec.Id;

            if (Application.Current != null)
            {
                ResourceDictionary res = Application.Current.Resources;
                res["Theme.TopBg"] = spec.TopBg;
                res["Theme.PageBg"] = spec.PageBg;
                res["Theme.CardBg"] = spec.CardBg;
                res["Theme.WellBg"] = spec.WellBg;
                res["Theme.CtrlBg"] = spec.CtrlBg;
                res["Theme.CtrlHover"] = spec.CtrlHover;
                res["Theme.CtrlInk"] = spec.CtrlInk;
                res["Theme.Primary"] = spec.Primary;
                res["Theme.PrimaryHover"] = spec.PrimaryHover;
                res["Theme.Accent"] = spec.Accent;
                res["Theme.SoftWash"] = spec.SoftWash;
                res["Theme.Border"] = spec.Border;
                res["Theme.BorderStrong"] = spec.BorderStrong;
                res["Theme.Ink"] = spec.Ink;
                res["Theme.InkSub"] = spec.InkSub;
                res["Theme.InkMuted"] = spec.InkMuted;
                res["Theme.PopupBg"] = spec.PopupBg;
            }

            if (ThemeChanged != null)
            {
                ThemeChanged(spec);
            }

            if (persistToServer)
            {
                string toSave = spec.Id;
                ThreadPool.QueueUserWorkItem(delegate { BackendClient.SaveWidgetTheme(toSave); });
            }
        }

        private static ThemeSpec MakeTheme(
            string id, string name, string code,
            string topBg, string pageBg, string cardBg, string wellBg,
            string ctrlBg, string ctrlHover, string ctrlInk,
            string primary, string primaryHover, string accent, string softWash,
            string border, string borderStrong, string ink, string inkSub, string inkMuted)
        {
            ThemeSpec t = new ThemeSpec();
            t.Id = id;
            t.Name = name;
            t.Code = code;
            t.TopBg = FrozenHex(topBg);
            t.PageBg = FrozenHex(pageBg);
            t.CardBg = FrozenHex(cardBg);
            t.WellBg = FrozenHex(wellBg);
            t.CtrlBg = FrozenHex(ctrlBg);
            t.CtrlHover = FrozenHex(ctrlHover);
            t.CtrlInk = FrozenHex(ctrlInk);
            t.Primary = FrozenHex(primary);
            t.PrimaryHover = FrozenHex(primaryHover);
            t.Accent = FrozenHex(accent);
            t.SoftWash = FrozenHex(softWash);
            t.Border = FrozenHex(border);
            t.BorderStrong = FrozenHex(borderStrong);
            t.Ink = FrozenHex(ink);
            t.InkSub = FrozenHex(inkSub);
            t.InkMuted = FrozenHex(inkMuted);
            System.Windows.Media.Color c = t.CardBg.Color;
            SolidColorBrush pop = new SolidColorBrush(System.Windows.Media.Color.FromArgb(250, c.R, c.G, c.B));
            pop.Freeze();
            t.PopupBg = pop;
            return t;
        }

        private static SolidColorBrush FrozenRgb(byte r, byte g, byte b)
        {
            SolidColorBrush bsh = new SolidColorBrush(System.Windows.Media.Color.FromRgb(r, g, b));
            bsh.Freeze();
            return bsh;
        }

        private static SolidColorBrush FrozenHex(string hex)
        {
            string h = hex.TrimStart('#');
            byte r = Convert.ToByte(h.Substring(0, 2), 16);
            byte g = Convert.ToByte(h.Substring(2, 2), 16);
            byte b = Convert.ToByte(h.Substring(4, 2), 16);
            return FrozenRgb(r, g, b);
        }
    }

    internal sealed class QuickPromptsPopupWindow : Window
    {
        public event Action<SavedPromptDto> PromptSelected;
        public event Action<SavedPromptDto> PromptEditRequested;
        public event Action ManageRequested;
        public event Action MouseEnteredMenu;
        public event Action MouseLeftMenu;

        private readonly TextBlock _countLabel;
        private readonly StackPanel _listPanel;
        private List<SavedPromptDto> _lastPrompts = new List<SavedPromptDto>();
        private bool _lastLoading = false;
        private const double CardWidth = 292;
        private const double ShadowMargin = 10;

        public QuickPromptsPopupWindow()
        {
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = System.Windows.Media.Brushes.Transparent;
            Topmost = true;
            ShowInTaskbar = false;
            ResizeMode = ResizeMode.NoResize;
            SizeToContent = SizeToContent.WidthAndHeight;
            Focusable = false;
            Left = -3000;
            Top = -3000;

            Border outer = new Border
            {
                Padding = new Thickness(ShadowMargin),
                Background = System.Windows.Media.Brushes.Transparent
            };

            Border card = new Border
            {
                Width = CardWidth,
                CornerRadius = new CornerRadius(12),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(11, 10, 11, 9),
                Effect = new System.Windows.Media.Effects.DropShadowEffect
                {
                    BlurRadius = 18,
                    ShadowDepth = 4,
                    Opacity = 0.22,
                    Color = System.Windows.Media.Color.FromRgb(15, 23, 42)
                }
            };
            card.SetResourceReference(Border.BackgroundProperty, "Theme.PopupBg");
            card.SetResourceReference(Border.BorderBrushProperty, "Theme.BorderStrong");

            StackPanel root = new StackPanel();

            Border headerBorder = new Border
            {
                BorderThickness = new Thickness(0, 0, 0, 1),
                Padding = new Thickness(2, 0, 2, 8),
                Margin = new Thickness(0, 0, 0, 7)
            };
            headerBorder.SetResourceReference(Border.BorderBrushProperty, "Theme.Border");
            DockPanel header = new DockPanel();

            TextBlock manageLink = new TextBlock
            {
                Text = "管理 / 新建",
                FontFamily = new System.Windows.Media.FontFamily("Microsoft YaHei UI"),
                FontSize = 11.5,
                FontWeight = FontWeights.Medium,
                VerticalAlignment = VerticalAlignment.Center,
                Cursor = System.Windows.Input.Cursors.Hand
            };
            manageLink.SetResourceReference(TextBlock.ForegroundProperty, "Theme.Primary");
            manageLink.MouseEnter += delegate { manageLink.Foreground = ThemeManager.Current.PrimaryHover; };
            manageLink.MouseLeave += delegate { manageLink.SetResourceReference(TextBlock.ForegroundProperty, "Theme.Primary"); };
            manageLink.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
            {
                e.Handled = true;
                Hide();
                if (ManageRequested != null) ManageRequested();
            };
            DockPanel.SetDock(manageLink, Dock.Right);

            StackPanel titleLeft = new StackPanel
            {
                Orientation = System.Windows.Controls.Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center
            };
            Ellipse titleDot = new Ellipse
            {
                Width = 6,
                Height = 6,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 7, 0)
            };
            titleDot.SetResourceReference(Ellipse.FillProperty, "Theme.Primary");
            titleLeft.Children.Add(titleDot);

            TextBlock titleText = new TextBlock
            {
                Text = "常用提示词",
                FontFamily = new System.Windows.Media.FontFamily("Microsoft YaHei UI"),
                FontSize = 12,
                FontWeight = FontWeights.SemiBold,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 6, 0)
            };
            titleText.SetResourceReference(TextBlock.ForegroundProperty, "Theme.Ink");
            titleLeft.Children.Add(titleText);

            _countLabel = new TextBlock
            {
                Text = "0",
                FontFamily = new System.Windows.Media.FontFamily("Consolas"),
                FontSize = 11,
                VerticalAlignment = VerticalAlignment.Center
            };
            _countLabel.SetResourceReference(TextBlock.ForegroundProperty, "Theme.InkMuted");
            titleLeft.Children.Add(_countLabel);

            header.Children.Add(manageLink);
            header.Children.Add(titleLeft);
            headerBorder.Child = header;
            root.Children.Add(headerBorder);

            ScrollViewer scroller = new ScrollViewer
            {
                MaxHeight = 248,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto
            };
            _listPanel = new StackPanel();
            scroller.Content = _listPanel;
            root.Children.Add(scroller);

            card.Child = root;
            outer.Child = card;
            Content = outer;

            MouseEnter += delegate
            {
                if (MouseEnteredMenu != null) MouseEnteredMenu();
            };
            MouseLeave += delegate
            {
                if (MouseLeftMenu != null) MouseLeftMenu();
            };

            ThemeManager.ThemeChanged += delegate
            {
                RenderPrompts(_lastPrompts, _lastLoading);
            };
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            HwndSource source = (HwndSource)PresentationSource.FromVisual(this);
            if (source != null)
            {
                int exStyle = Win32.GetWindowLong(source.Handle, Win32.GWL_EXSTYLE);
                Win32.SetWindowLong(source.Handle, Win32.GWL_EXSTYLE, exStyle | Win32.WS_EX_NOACTIVATE | Win32.WS_EX_TOOLWINDOW);
                source.AddHook(WndProc);
            }
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == Win32.WM_MOUSEACTIVATE)
            {
                handled = true;
                return new IntPtr(Win32.MA_NOACTIVATE);
            }
            return IntPtr.Zero;
        }

        public void RenderPrompts(List<SavedPromptDto> prompts, bool loading)
        {
            _lastPrompts = prompts ?? new List<SavedPromptDto>();
            _lastLoading = loading;
            ThemeSpec th = ThemeManager.Current;

            _listPanel.Children.Clear();
            int count = _lastPrompts.Count;
            _countLabel.Text = count.ToString();

            if (loading && count == 0)
            {
                _listPanel.Children.Add(new TextBlock
                {
                    Text = "正在加载常用提示词...",
                    FontFamily = new System.Windows.Media.FontFamily("Microsoft YaHei UI"),
                    FontSize = 12,
                    Foreground = th.InkMuted,
                    Margin = new Thickness(4, 10, 4, 10)
                });
                return;
            }

            if (count == 0)
            {
                StackPanel emptyStack = new StackPanel { Margin = new Thickness(4, 8, 4, 8) };
                emptyStack.Children.Add(new TextBlock
                {
                    Text = "暂无常用提示词",
                    FontFamily = new System.Windows.Media.FontFamily("Microsoft YaHei UI"),
                    FontSize = 12,
                    Foreground = th.InkMuted,
                    Margin = new Thickness(0, 0, 0, 6)
                });
                Border addBtn = new Border
                {
                    Background = th.Primary,
                    CornerRadius = new CornerRadius(7),
                    Padding = new Thickness(11, 5, 11, 5),
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Left,
                    Cursor = System.Windows.Input.Cursors.Hand
                };
                addBtn.Child = new TextBlock
                {
                    Text = "+ 新建第一条常用词",
                    FontFamily = new System.Windows.Media.FontFamily("Microsoft YaHei UI"),
                    FontSize = 12,
                    Foreground = System.Windows.Media.Brushes.White
                };
                addBtn.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
                {
                    e.Handled = true;
                    Hide();
                    if (ManageRequested != null) ManageRequested();
                };
                emptyStack.Children.Add(addBtn);
                _listPanel.Children.Add(emptyStack);
                return;
            }

            foreach (SavedPromptDto item in _lastPrompts)
            {
                SavedPromptDto captured = item;
                Border row = new Border
                {
                    Background = th.WellBg,
                    BorderBrush = captured.pinned ? th.Primary : th.Border,
                    BorderThickness = captured.pinned ? new Thickness(2.5, 1, 1, 1) : new Thickness(1),
                    CornerRadius = new CornerRadius(8),
                    Padding = new Thickness(9, 7, 9, 7),
                    Margin = new Thickness(0, 0, 0, 5),
                    Cursor = System.Windows.Input.Cursors.Hand
                };

                DockPanel rowDock = new DockPanel { LastChildFill = true };

                Border editTag = new Border
                {
                    Background = System.Windows.Media.Brushes.Transparent,
                    CornerRadius = new CornerRadius(5),
                    Padding = new Thickness(6, 2, 6, 2),
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(6, 0, 0, 0),
                    Cursor = System.Windows.Input.Cursors.Hand
                };
                TextBlock editTxt = new TextBlock
                {
                    Text = "编辑",
                    FontFamily = new System.Windows.Media.FontFamily("Microsoft YaHei UI"),
                    FontSize = 11,
                    Foreground = th.InkMuted
                };
                editTag.Child = editTxt;
                editTag.MouseEnter += delegate
                {
                    editTag.Background = ThemeManager.Current.CtrlHover;
                    editTxt.Foreground = ThemeManager.Current.CtrlInk;
                };
                editTag.MouseLeave += delegate
                {
                    editTag.Background = System.Windows.Media.Brushes.Transparent;
                    editTxt.Foreground = ThemeManager.Current.InkMuted;
                };
                editTag.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
                {
                    e.Handled = true;
                    Hide();
                    if (PromptEditRequested != null) PromptEditRequested(captured);
                };
                DockPanel.SetDock(editTag, Dock.Right);
                rowDock.Children.Add(editTag);

                StackPanel textCol = new StackPanel();
                StackPanel topLine = new StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal };
                if (captured.pinned)
                {
                    topLine.Children.Add(new Ellipse
                    {
                        Width = 5,
                        Height = 5,
                        Fill = th.Primary,
                        VerticalAlignment = VerticalAlignment.Center,
                        Margin = new Thickness(0, 0, 5, 0)
                    });
                }
                topLine.Children.Add(new TextBlock
                {
                    Text = string.IsNullOrEmpty(captured.title) ? "未命名提示词" : captured.title,
                    FontFamily = new System.Windows.Media.FontFamily("Microsoft YaHei UI"),
                    FontSize = 12,
                    FontWeight = FontWeights.Medium,
                    Foreground = th.Ink,
                    TextTrimming = TextTrimming.CharacterEllipsis,
                    MaxWidth = 170,
                    Margin = new Thickness(0, 0, 6, 0)
                });
                topLine.Children.Add(new TextBlock
                {
                    Text = string.IsNullOrEmpty(captured.category) ? "通用" : captured.category,
                    FontFamily = new System.Windows.Media.FontFamily("Microsoft YaHei UI"),
                    FontSize = 10.5,
                    Foreground = th.InkMuted,
                    VerticalAlignment = VerticalAlignment.Center
                });

                string snippet = (captured.content ?? "").Replace("\r", " ").Replace("\n", " ").Trim();
                textCol.Children.Add(topLine);
                textCol.Children.Add(new TextBlock
                {
                    Text = snippet,
                    FontFamily = new System.Windows.Media.FontFamily("Microsoft YaHei UI"),
                    FontSize = 11,
                    Foreground = th.InkSub,
                    TextTrimming = TextTrimming.CharacterEllipsis,
                    TextWrapping = TextWrapping.NoWrap,
                    Margin = new Thickness(0, 2, 0, 0)
                });
                rowDock.Children.Add(textCol);

                row.Child = rowDock;
                row.MouseEnter += delegate { row.Background = ThemeManager.Current.SoftWash; };
                row.MouseLeave += delegate { row.Background = ThemeManager.Current.WellBg; };
                row.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
                {
                    e.Handled = true;
                    Hide();
                    if (PromptSelected != null) PromptSelected(captured);
                };

                _listPanel.Children.Add(row);
            }
        }

        public void ShowNearPill(double pillLeftDip, double pillTopDip, double pillWidthDip, double pillHeightDip)
        {
            double estWidth = CardWidth + ShadowMargin * 2;
            Measure(new System.Windows.Size(estWidth, 360));
            double estHeight = DesiredSize.Height;
            if (estHeight < 70 || double.IsNaN(estHeight)) estHeight = 160;

            double minX = SystemParameters.VirtualScreenLeft + 4;
            double maxX = SystemParameters.VirtualScreenLeft + SystemParameters.VirtualScreenWidth - estWidth - 4;
            double minY = SystemParameters.VirtualScreenTop + 4;
            double maxY = SystemParameters.VirtualScreenTop + SystemParameters.VirtualScreenHeight - estHeight - 4;

            // Right-align with floating pill, positioned directly above it (flips below if near top)
            double targetLeft = pillLeftDip + pillWidthDip - estWidth + ShadowMargin;
            double targetTop = pillTopDip - estHeight + ShadowMargin - 4;
            if (targetTop < minY)
            {
                targetTop = pillTopDip + pillHeightDip - ShadowMargin + 4;
            }

            if (targetLeft < minX) targetLeft = minX;
            if (targetLeft > maxX) targetLeft = maxX;
            if (targetTop < minY) targetTop = minY;
            if (targetTop > maxY) targetTop = maxY;

            Left = targetLeft;
            Top = targetTop;
            if (!IsVisible) Show();
        }
    }

    internal sealed class FloatingButtonWindow : Window
    {
        public event Action<IntPtr, string, bool> OptimizeClicked;
        public event Action<IntPtr, string, bool> HoverMenuRequested;
        public event Action HoverMenuLeaveStarted;
        public event Action HoverMenuForceClose;

        private IntPtr _currentTargetHwnd = IntPtr.Zero;
        private string _currentProcessName = "";
        private bool _currentIsTerminal = false;
        private readonly DispatcherTimer _hoverOpenTimer;
        private readonly DispatcherTimer _animTimer;
        public bool IsQuickMenuOpen = false;

        // Pet animation state (inspired by MIT rongzi5/dsh-whale-pet physics)
        private bool _isHovered = false;
        private double _phase = 0.0;
        private double _blinkClock = 0.0;
        private double _hoverMix = 0.0;
        private double _dragTilt = 0.0;
        private double _clickBounce = 0.0;
        private readonly TranslateTransform _petBob;
        private readonly RotateTransform _petTilt;
        private readonly ScaleTransform _petScale;
        private readonly RotateTransform _tailRotate;
        private readonly RotateTransform _finRotate;
        private readonly ScaleTransform _shadowScale;
        private readonly TranslateTransform _spoutFloat;
        private readonly Canvas _eyeOpen;
        private readonly WpfPath _eyeBlink;
        private readonly WpfPath _eyeHappy;
        private readonly Ellipse _blush;
        private readonly Canvas _spoutGroup;

        private System.Windows.Point _mouseDownScreenPt;
        private double _startLeft;
        private double _startTop;
        private bool _isMouseDown;
        private bool _isDragging;
        private readonly double _dpiScale;
        public double ManualOffsetX = 0;
        public double ManualOffsetY = 0;

        public FloatingButtonWindow()
        {
            _dpiScale = Win32.GetDpiScale();
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = System.Windows.Media.Brushes.Transparent;
            Topmost = true;
            ShowInTaskbar = false;
            ResizeMode = ResizeMode.NoResize;
            SizeToContent = SizeToContent.WidthAndHeight;
            Focusable = false;
            Left = -2000;
            Top = -2000;

            _hoverOpenTimer = new DispatcherTimer();
            _hoverOpenTimer.Interval = TimeSpan.FromMilliseconds(220);
            _hoverOpenTimer.Tick += delegate
            {
                _hoverOpenTimer.Stop();
                if (!_isMouseDown && !_isDragging && IsVisible && HoverMenuRequested != null)
                {
                    HoverMenuRequested(_currentTargetHwnd, _currentProcessName, _currentIsTerminal);
                }
            };

            // Root hit surface (alpha=1 invisible backdrop so hovering/clicking anywhere on pet never misses)
            Grid hitHost = new Grid
            {
                Width = 80,
                Height = 64,
                Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(1, 0, 0, 0)),
                Cursor = System.Windows.Input.Cursors.Hand
            };

            Canvas scene = new Canvas { Width = 124, Height = 96 };

            // Ground shadow (pulses inversely with swim bob)
            _shadowScale = new ScaleTransform(1.0, 1.0, 34, 4.2);
            Ellipse shadow = new Ellipse
            {
                Width = 68,
                Height = 8.4,
                Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(62, 8, 12, 26)),
                RenderTransform = _shadowScale
            };
            Canvas.SetLeft(shadow, 18);
            Canvas.SetTop(shadow, 84);
            scene.Children.Add(shadow);

            // Animated pet group
            Canvas petGroup = new Canvas { Width = 124, Height = 96 };
            _petScale = new ScaleTransform(1.0, 1.0, 58, 52);
            _petTilt = new RotateTransform(0.0, 58, 52);
            _petBob = new TranslateTransform(0.0, 0.0);
            TransformGroup petTf = new TransformGroup();
            petTf.Children.Add(_petScale);
            petTf.Children.Add(_petTilt);
            petTf.Children.Add(_petBob);
            petGroup.RenderTransform = petTf;

            // 1. Animated Whale Tail Fluke (seamless peduncle pivot at 84, 53)
            _tailRotate = new RotateTransform(0.0, 84, 53);
            LinearGradientBrush tailGrad = new LinearGradientBrush(
                System.Windows.Media.Color.FromRgb(84, 114, 255),
                System.Windows.Media.Color.FromRgb(58, 86, 232),
                75.0
            );
            WpfPath tailPath = new WpfPath
            {
                Data = Geometry.Parse("M 78,47 C 89,46 98,35 108,30 C 116,27 118,36 111,45 C 106,51 103,52 103,53 C 105,55 112,58 115,64 C 117,71 109,73 101,68 C 93,63 86,60 78,60 Z"),
                Fill = tailGrad,
                RenderTransform = _tailRotate
            };
            petGroup.Children.Add(tailPath);

            // 2. Cute Rounded Dorsal Fin
            WpfPath dorsalPath = new WpfPath
            {
                Data = Geometry.Parse("M 52,26 C 58,13 71,12 72,20 C 73,25 67,29 64,31 Z"),
                Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(72, 102, 248))
            };
            petGroup.Children.Add(dorsalPath);

            // 3. Plump Chubby Whale Body + Clipped White Belly & Forehead Sheen
            Geometry bodyGeom = Geometry.Parse("M 88,48 C 82,33 68,21 46,21 C 21,21 9,36 9,53 C 9,72 26,82 48,82 C 68,82 81,71 89,58 C 91,54 90,51 88,48 Z");
            Canvas bodyClip = new Canvas { Width = 124, Height = 96, Clip = bodyGeom };

            LinearGradientBrush bodyGrad = new LinearGradientBrush(
                System.Windows.Media.Color.FromRgb(96, 126, 255),
                System.Windows.Media.Color.FromRgb(64, 92, 240),
                90.0
            );
            bodyClip.Children.Add(new WpfPath { Data = bodyGeom, Fill = bodyGrad });

            // Creamy-white chubby belly
            bodyClip.Children.Add(new WpfPath
            {
                Data = Geometry.Parse("M 7,59 C 15,65 27,65 39,63 C 56,61 72,65 86,62 C 84,88 15,89 7,59 Z"),
                Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(250, 252, 255))
            });

            // Soft bottom bounce shade on belly
            Ellipse bellyShade = new Ellipse
            {
                Width = 62,
                Height = 12,
                Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(30, 77, 107, 254))
            };
            Canvas.SetLeft(bellyShade, 16);
            Canvas.SetTop(bellyShade, 75);
            bodyClip.Children.Add(bellyShade);

            // Subtle top highlight sheen on forehead
            Ellipse sheen = new Ellipse
            {
                Width = 34,
                Height = 8.5,
                Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(44, 255, 255, 255))
            };
            Canvas.SetLeft(sheen, 24);
            Canvas.SetTop(sheen, 23.5);
            bodyClip.Children.Add(sheen);

            petGroup.Children.Add(bodyClip);

            // Crisp outer contour rim
            petGroup.Children.Add(new WpfPath
            {
                Data = bodyGeom,
                Stroke = new SolidColorBrush(System.Windows.Media.Color.FromArgb(62, 20, 32, 92)),
                StrokeThickness = 1.3
            });

            // 4. Iconic DeepSeek Killer-Whale White Brow Patch
            Ellipse brow = new Ellipse
            {
                Width = 13,
                Height = 5.8,
                Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(245, 255, 255, 255)),
                RenderTransform = new RotateTransform(-12.0, 6.5, 2.9)
            };
            Canvas.SetLeft(brow, 36.0);
            Canvas.SetTop(brow, 36.6);
            petGroup.Children.Add(brow);

            // 5. Expressive Eyes (Open glossy / Periodic blink / Hover happy arc)
            _eyeOpen = new Canvas { Width = 124, Height = 96 };
            Ellipse eyeBase = new Ellipse
            {
                Width = 10.0,
                Height = 10.6,
                Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(22, 32, 76))
            };
            Canvas.SetLeft(eyeBase, 23.0);
            Canvas.SetTop(eyeBase, 44.5);
            Ellipse glintBig = new Ellipse { Width = 3.8, Height = 3.8, Fill = System.Windows.Media.Brushes.White };
            Canvas.SetLeft(glintBig, 25.2);
            Canvas.SetTop(glintBig, 46.3);
            Ellipse glintSmall = new Ellipse { Width = 1.9, Height = 1.9, Fill = System.Windows.Media.Brushes.White };
            Canvas.SetLeft(glintSmall, 29.2);
            Canvas.SetTop(glintSmall, 51.0);
            _eyeOpen.Children.Add(eyeBase);
            _eyeOpen.Children.Add(glintBig);
            _eyeOpen.Children.Add(glintSmall);
            petGroup.Children.Add(_eyeOpen);

            _eyeBlink = new WpfPath
            {
                Data = Geometry.Parse("M 23.2,50.2 C 26.2,53.4 30.8,53.4 33.4,50.2"),
                Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(22, 32, 76)),
                StrokeThickness = 2.6,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
                Visibility = Visibility.Collapsed
            };
            petGroup.Children.Add(_eyeBlink);

            _eyeHappy = new WpfPath
            {
                Data = Geometry.Parse("M 22.8,51.2 C 25.4,45.6 31.4,45.6 33.8,51.2"),
                Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(22, 32, 76)),
                StrokeThickness = 2.8,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
                Visibility = Visibility.Collapsed
            };
            petGroup.Children.Add(_eyeHappy);

            // 6. Rosy Cheek Blush
            _blush = new Ellipse
            {
                Width = 9.5,
                Height = 5.2,
                Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 138, 178)),
                Opacity = 0.40
            };
            Canvas.SetLeft(_blush, 32.0);
            Canvas.SetTop(_blush, 54.5);
            petGroup.Children.Add(_blush);

            // 7. Gentle Whale Smile
            petGroup.Children.Add(new WpfPath
            {
                Data = Geometry.Parse("M 11.5,60.0 C 17.0,64.8 24.5,64.5 29.0,61.2"),
                Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(46, 70, 186)),
                StrokeThickness = 2.0,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round
            });

            // 8. Animated Pectoral Flipper (pivot at 52, 62)
            _finRotate = new RotateTransform(0.0, 52, 62);
            WpfPath finPath = new WpfPath
            {
                Data = Geometry.Parse("M 47,60 C 56,58 65,65 64,72 C 62,78 50,75 45,67 C 44,63 45,61 47,60 Z"),
                Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(70, 100, 246)),
                Stroke = new SolidColorBrush(System.Windows.Media.Color.FromArgb(70, 24, 38, 112)),
                StrokeThickness = 1.2,
                RenderTransform = _finRotate
            };
            petGroup.Children.Add(finPath);

            // 9. Hover Water Spout & Floating Bubbles
            _spoutGroup = new Canvas { Width = 124, Height = 96, Opacity = 0.0 };
            _spoutFloat = new TranslateTransform(0.0, 0.0);
            _spoutGroup.RenderTransform = _spoutFloat;
            _spoutGroup.Children.Add(new WpfPath
            {
                Data = Geometry.Parse("M 42,20 C 41,12 35,8 29,10"),
                Stroke = new SolidColorBrush(System.Windows.Media.Color.FromArgb(225, 146, 212, 255)),
                StrokeThickness = 2.3,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round
            });
            _spoutGroup.Children.Add(new WpfPath
            {
                Data = Geometry.Parse("M 42,20 C 43,12 49,7 55,10"),
                Stroke = new SolidColorBrush(System.Windows.Media.Color.FromArgb(225, 146, 212, 255)),
                StrokeThickness = 2.3,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round
            });
            Ellipse bub1 = new Ellipse
            {
                Width = 5.5, Height = 5.5,
                Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(190, 182, 228, 255)),
                Stroke = new SolidColorBrush(System.Windows.Media.Color.FromArgb(235, 255, 255, 255)),
                StrokeThickness = 1.1
            };
            Canvas.SetLeft(bub1, 22.0); Canvas.SetTop(bub1, 4.5);
            Ellipse bub2 = new Ellipse
            {
                Width = 4.4, Height = 4.4,
                Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(190, 182, 228, 255)),
                Stroke = new SolidColorBrush(System.Windows.Media.Color.FromArgb(235, 255, 255, 255)),
                StrokeThickness = 1.1
            };
            Canvas.SetLeft(bub2, 56.0); Canvas.SetTop(bub2, 3.5);
            Ellipse bub3 = new Ellipse
            {
                Width = 3.6, Height = 3.6,
                Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(215, 210, 238, 255))
            };
            Canvas.SetLeft(bub3, 40.5); Canvas.SetTop(bub3, 2.5);
            _spoutGroup.Children.Add(bub1);
            _spoutGroup.Children.Add(bub2);
            _spoutGroup.Children.Add(bub3);
            petGroup.Children.Add(_spoutGroup);

            scene.Children.Add(petGroup);

            Viewbox vb = new Viewbox
            {
                Child = scene,
                Stretch = Stretch.Uniform,
                IsHitTestVisible = false
            };
            hitHost.Children.Add(vb);

            hitHost.MouseEnter += delegate
            {
                _isHovered = true;
                if (!_isMouseDown && !_isDragging)
                {
                    _hoverOpenTimer.Stop();
                    _hoverOpenTimer.Start();
                }
            };
            hitHost.MouseLeave += delegate
            {
                _isHovered = false;
                _hoverOpenTimer.Stop();
                if (HoverMenuLeaveStarted != null) HoverMenuLeaveStarted();
            };

            hitHost.MouseLeftButtonDown += OnPillMouseDown;
            hitHost.MouseMove += OnPillMouseMove;
            hitHost.MouseLeftButtonUp += OnPillMouseUp;

            Content = hitHost;

            // Smooth 30fps pet animation loop (automatically paused while hidden -> 0% idle CPU)
            _animTimer = new DispatcherTimer();
            _animTimer.Interval = TimeSpan.FromMilliseconds(33);
            _animTimer.Tick += OnPetAnimTick;

            IsVisibleChanged += delegate
            {
                if (IsVisible)
                {
                    _animTimer.Start();
                }
                else
                {
                    _animTimer.Stop();
                    _isHovered = false;
                }
            };
        }

        private void OnPetAnimTick(object sender, EventArgs e)
        {
            const double dt = 0.033;
            bool excited = _isHovered || IsQuickMenuOpen || _isDragging;
            double speedBoost = excited ? 2.05 : 1.0;

            _phase += dt * 2.2 * speedBoost;
            if (_phase > Math.PI * 200.0) _phase -= Math.PI * 200.0;

            double targetHover = excited ? 1.0 : 0.0;
            _hoverMix += (targetHover - _hoverMix) * 0.22;
            _dragTilt *= 0.84;
            _clickBounce *= 0.78;

            // Vertical swimming float + inverse shadow breath
            double bobY = Math.Sin(_phase * 1.15) * (2.2 + 0.9 * _hoverMix) - (2.0 * _hoverMix);
            _petBob.Y = bobY;

            double shScale = 1.0 - (bobY * 0.018);
            _shadowScale.ScaleX = shScale;
            _shadowScale.ScaleY = shScale;

            // Gentle pitch sway + drag velocity lean
            _petTilt.Angle = Math.Sin(_phase * 0.85) * (2.2 + 1.4 * _hoverMix) + _dragTilt;

            // Playful hover pop + click squish
            double scaleBase = 1.0 + 0.07 * _hoverMix;
            _petScale.ScaleX = scaleBase + _clickBounce * 0.08;
            _petScale.ScaleY = scaleBase - _clickBounce * 0.08;

            // Tail fluke wag & pectoral fin flap (phase-offset 0.6 rad per CFG)
            _tailRotate.Angle = Math.Sin(_phase * 1.6) * (7.0 + 6.5 * _hoverMix);
            _finRotate.Angle = Math.Sin(_phase * 1.6 + 0.6) * (8.5 + 7.5 * _hoverMix);

            // Periodic blink (interval 3.4s, duration 0.2s) vs happy arc on hover
            _blinkClock += dt;
            if (_blinkClock >= 3.6) _blinkClock = 0.0;
            bool isBlinking = (_blinkClock >= 3.4);

            if (excited)
            {
                _eyeOpen.Visibility = Visibility.Collapsed;
                _eyeBlink.Visibility = Visibility.Collapsed;
                _eyeHappy.Visibility = Visibility.Visible;
            }
            else if (isBlinking)
            {
                _eyeOpen.Visibility = Visibility.Collapsed;
                _eyeBlink.Visibility = Visibility.Visible;
                _eyeHappy.Visibility = Visibility.Collapsed;
            }
            else
            {
                _eyeOpen.Visibility = Visibility.Visible;
                _eyeBlink.Visibility = Visibility.Collapsed;
                _eyeHappy.Visibility = Visibility.Collapsed;
            }

            _blush.Opacity = 0.38 + 0.34 * _hoverMix;
            _spoutGroup.Opacity = _hoverMix;
            _spoutFloat.Y = -Math.Abs(Math.Sin(_phase * 1.8)) * 2.4 * _hoverMix;
        }

        public void CancelPendingHover()
        {
            _hoverOpenTimer.Stop();
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            HwndSource source = (HwndSource)PresentationSource.FromVisual(this);
            if (source != null)
            {
                int exStyle = Win32.GetWindowLong(source.Handle, Win32.GWL_EXSTYLE);
                Win32.SetWindowLong(source.Handle, Win32.GWL_EXSTYLE, exStyle | Win32.WS_EX_NOACTIVATE | Win32.WS_EX_TOOLWINDOW);
                source.AddHook(WndProc);
            }
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == Win32.WM_MOUSEACTIVATE)
            {
                handled = true;
                return new IntPtr(Win32.MA_NOACTIVATE);
            }
            return IntPtr.Zero;
        }

        private void OnPillMouseDown(object sender, MouseButtonEventArgs e)
        {
            _hoverOpenTimer.Stop();
            if (HoverMenuForceClose != null) HoverMenuForceClose();
            _isMouseDown = true;
            _isDragging = false;
            _clickBounce = 1.0;
            _mouseDownScreenPt = PointToScreen(e.GetPosition(this));
            _startLeft = Left;
            _startTop = Top;
            ((UIElement)sender).CaptureMouse();
            e.Handled = true;
        }

        private void OnPillMouseMove(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (!_isMouseDown) return;
            System.Windows.Point curScreen = PointToScreen(e.GetPosition(this));
            double dx = curScreen.X - _mouseDownScreenPt.X;
            double dy = curScreen.Y - _mouseDownScreenPt.Y;
            double dragThreshold = Math.Max(8.0, 7.0 * _dpiScale);
            if (!_isDragging && (Math.Abs(dx) > dragThreshold || Math.Abs(dy) > dragThreshold))
            {
                _isDragging = true;
            }
            if (_isDragging)
            {
                System.Windows.Point dipDelta = PhysicalDeltaToDip(dx, dy);
                Left = _startLeft + dipDelta.X;
                Top = _startTop + dipDelta.Y;
                ManualOffsetX += dipDelta.X;
                ManualOffsetY += dipDelta.Y;
                // Gentle pet tilt toward drag direction
                double tilt = Math.Max(-18.0, Math.Min(18.0, dipDelta.X * 1.1));
                _dragTilt = _dragTilt * 0.55 + tilt * 0.45;
                _mouseDownScreenPt = curScreen;
                _startLeft = Left;
                _startTop = Top;
            }
        }

        private void OnPillMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (!_isMouseDown) return;
            _isMouseDown = false;
            ((UIElement)sender).ReleaseMouseCapture();
            e.Handled = true;

            if (!_isDragging && OptimizeClicked != null)
            {
                OptimizeClicked(_currentTargetHwnd, _currentProcessName, _currentIsTerminal);
            }
        }

        public void UpdateAnchor(FocusSnapshot snap)
        {
            if (_isDragging) return;
            if (!snap.ShouldShow || snap.TargetHwnd == IntPtr.Zero)
            {
                if (IsQuickMenuOpen && _currentTargetHwnd != IntPtr.Zero && Win32.GetForegroundWindow() == _currentTargetHwnd)
                {
                    return;
                }
                _hoverOpenTimer.Stop();
                if (HoverMenuForceClose != null) HoverMenuForceClose();
                if (IsVisible) Hide();
                return;
            }

            bool targetChanged = (_currentTargetHwnd != snap.TargetHwnd);
            if (targetChanged)
            {
                _hoverOpenTimer.Stop();
                if (HoverMenuForceClose != null) HoverMenuForceClose();
                ManualOffsetX = 0;
                ManualOffsetY = 0;
            }
            else if (IsMouseOver || IsQuickMenuOpen)
            {
                // Keep pet steady while the user hovers or picks from the quick-prompts popover
                return;
            }

            _currentTargetHwnd = snap.TargetHwnd;
            _currentProcessName = snap.ProcessName;
            _currentIsTerminal = snap.IsTerminal;

            System.Windows.Point dipPt = PhysicalToDip(snap.PhysX, snap.PhysY);
            double targetLeft = dipPt.X + ManualOffsetX;
            double targetTop = dipPt.Y + ManualOffsetY;

            double minX = SystemParameters.VirtualScreenLeft + 6;
            double minY = SystemParameters.VirtualScreenTop + 6;
            double maxX = SystemParameters.VirtualScreenLeft + SystemParameters.VirtualScreenWidth - 88;
            double maxY = SystemParameters.VirtualScreenTop + SystemParameters.VirtualScreenHeight - 72;

            if (targetLeft < minX) targetLeft = minX;
            if (targetLeft > maxX) targetLeft = maxX;
            if (targetTop < minY) targetTop = minY;
            if (targetTop > maxY) targetTop = maxY;

            if (Math.Abs(Left - targetLeft) > 2 || double.IsNaN(Left)) Left = targetLeft;
            if (Math.Abs(Top - targetTop) > 2 || double.IsNaN(Top)) Top = targetTop;

            if (!IsVisible) Show();
        }

        private System.Windows.Point PhysicalToDip(double physX, double physY)
        {
            PresentationSource src = PresentationSource.FromVisual(this);
            if (src != null && src.CompositionTarget != null)
            {
                return src.CompositionTarget.TransformFromDevice.Transform(new System.Windows.Point(physX, physY));
            }
            return new System.Windows.Point(physX / _dpiScale, physY / _dpiScale);
        }

        private System.Windows.Point PhysicalDeltaToDip(double dx, double dy)
        {
            PresentationSource src = PresentationSource.FromVisual(this);
            if (src != null && src.CompositionTarget != null)
            {
                return src.CompositionTarget.TransformFromDevice.Transform(new System.Windows.Point(dx, dy));
            }
            return new System.Windows.Point(dx / _dpiScale, dy / _dpiScale);
        }
    }

    internal static class BrandVisuals
    {
        public static UIElement CreateBrandGlyph(double size)
        {
            Border frame = new Border
            {
                Width = size,
                Height = size,
                CornerRadius = new CornerRadius(Math.Round(size * 0.27)),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(2),
                VerticalAlignment = VerticalAlignment.Center
            };
            frame.SetResourceReference(Border.BackgroundProperty, "Theme.SoftWash");
            frame.SetResourceReference(Border.BorderBrushProperty, "Theme.Border");

            Canvas cv = new Canvas { Width = 124, Height = 96 };
            cv.Children.Add(new WpfPath
            {
                Data = Geometry.Parse("M 78,47 C 89,46 98,35 108,30 C 116,27 118,36 111,45 C 106,51 103,52 103,53 C 105,55 112,58 115,64 C 117,71 109,73 101,68 C 93,63 86,60 78,60 Z"),
                Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(64, 92, 240))
            });
            cv.Children.Add(new WpfPath
            {
                Data = Geometry.Parse("M 52,26 C 58,13 71,12 72,20 C 73,25 67,29 64,31 Z"),
                Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(72, 102, 248))
            });

            Geometry bodyGeom = Geometry.Parse("M 88,48 C 82,33 68,21 46,21 C 21,21 9,36 9,53 C 9,72 26,82 48,82 C 68,82 81,71 89,58 C 91,54 90,51 88,48 Z");
            Canvas bodyClip = new Canvas { Width = 124, Height = 96, Clip = bodyGeom };
            bodyClip.Children.Add(new WpfPath { Data = bodyGeom, Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(77, 107, 254)) });
            bodyClip.Children.Add(new WpfPath
            {
                Data = Geometry.Parse("M 7,59 C 15,65 27,65 39,63 C 56,61 72,65 86,62 C 84,88 15,89 7,59 Z"),
                Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(250, 252, 255))
            });
            cv.Children.Add(bodyClip);

            Ellipse brow = new Ellipse { Width = 13, Height = 5.8, Fill = System.Windows.Media.Brushes.White, RenderTransform = new RotateTransform(-12, 6.5, 2.9) };
            Canvas.SetLeft(brow, 36.0); Canvas.SetTop(brow, 36.6);
            cv.Children.Add(brow);

            Ellipse eye = new Ellipse { Width = 10.5, Height = 11.0, Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(22, 32, 76)) };
            Canvas.SetLeft(eye, 22.8); Canvas.SetTop(eye, 44.2);
            Ellipse glint = new Ellipse { Width = 4.0, Height = 4.0, Fill = System.Windows.Media.Brushes.White };
            Canvas.SetLeft(glint, 25.0); Canvas.SetTop(glint, 46.0);
            cv.Children.Add(eye);
            cv.Children.Add(glint);

            cv.Children.Add(new WpfPath
            {
                Data = Geometry.Parse("M 47,60 C 56,58 65,65 64,72 C 62,78 50,75 45,67 C 44,63 45,61 47,60 Z"),
                Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(70, 100, 246))
            });

            Viewbox vb = new Viewbox { Child = cv, Stretch = Stretch.Uniform };
            frame.Child = vb;
            return frame;
        }

        public static Bitmap CreateBrandBitmap(int px)
        {
            Bitmap bmp = new Bitmap(px, px, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(System.Drawing.Color.Transparent);

                int pad = Math.Max(1, px / 16);
                int w = px - pad * 2;
                int r = Math.Max(4, px / 4);
                using (System.Drawing.Drawing2D.GraphicsPath path = RoundedRect(new Rectangle(pad, pad, w, w), r))
                using (SolidBrush bg = new SolidBrush(System.Drawing.Color.FromArgb(255, 244, 249, 253)))
                using (System.Drawing.Pen border = new System.Drawing.Pen(System.Drawing.Color.FromArgb(255, 180, 212, 235), Math.Max(1.2f, px / 48f)))
                {
                    g.FillPath(bg, path);
                    g.DrawPath(border, path);
                }

                // Draw centered chubby Fat Whale mascot inside icon tile
                float sc = (px * 0.78f) / 112f;
                float ox = (px - 118f * sc) * 0.5f - 2f * sc;
                float oy = (px - 88f * sc) * 0.5f - 3f * sc;
                System.Drawing.Drawing2D.GraphicsState st = g.Save();
                g.TranslateTransform(ox, oy);
                g.ScaleTransform(sc, sc);

                // Tail
                using (System.Drawing.Drawing2D.GraphicsPath tail = new System.Drawing.Drawing2D.GraphicsPath())
                using (SolidBrush tailBrush = new SolidBrush(System.Drawing.Color.FromArgb(255, 64, 92, 240)))
                {
                    tail.AddBezier(78, 47, 89, 46, 98, 35, 108, 30);
                    tail.AddBezier(108, 30, 116, 27, 118, 36, 111, 45);
                    tail.AddBezier(111, 45, 106, 51, 103, 52, 103, 53);
                    tail.AddBezier(103, 53, 105, 55, 112, 58, 115, 64);
                    tail.AddBezier(115, 64, 117, 71, 109, 73, 101, 68);
                    tail.AddBezier(101, 68, 93, 63, 86, 60, 78, 60);
                    tail.CloseFigure();
                    g.FillPath(tailBrush, tail);
                }

                // Dorsal fin
                using (System.Drawing.Drawing2D.GraphicsPath dorsal = new System.Drawing.Drawing2D.GraphicsPath())
                using (SolidBrush dorsalBrush = new SolidBrush(System.Drawing.Color.FromArgb(255, 72, 102, 248)))
                {
                    dorsal.AddBezier(52, 26, 58, 13, 71, 12, 72, 20);
                    dorsal.AddBezier(72, 20, 73, 25, 67, 29, 64, 31);
                    dorsal.CloseFigure();
                    g.FillPath(dorsalBrush, dorsal);
                }

                // Body + clipped white belly
                using (System.Drawing.Drawing2D.GraphicsPath body = new System.Drawing.Drawing2D.GraphicsPath())
                {
                    body.AddBezier(88, 48, 82, 33, 68, 21, 46, 21);
                    body.AddBezier(46, 21, 21, 21, 9, 36, 9, 53);
                    body.AddBezier(9, 53, 9, 72, 26, 82, 48, 82);
                    body.AddBezier(48, 82, 68, 82, 81, 71, 89, 58);
                    body.AddBezier(89, 58, 91, 54, 90, 51, 88, 48);
                    body.CloseFigure();

                    using (System.Drawing.Drawing2D.LinearGradientBrush bodyGrad = new System.Drawing.Drawing2D.LinearGradientBrush(
                        new RectangleF(9, 21, 82, 62),
                        System.Drawing.Color.FromArgb(255, 96, 126, 255),
                        System.Drawing.Color.FromArgb(255, 64, 92, 240),
                        90f))
                    {
                        g.FillPath(bodyGrad, body);
                    }

                    System.Drawing.Drawing2D.GraphicsState clip = g.Save();
                    g.SetClip(body);
                    using (System.Drawing.Drawing2D.GraphicsPath belly = new System.Drawing.Drawing2D.GraphicsPath())
                    using (SolidBrush bellyBrush = new SolidBrush(System.Drawing.Color.FromArgb(255, 250, 252, 255)))
                    {
                        belly.AddBezier(7, 59, 15, 65, 27, 65, 39, 63);
                        belly.AddBezier(39, 63, 56, 61, 72, 65, 86, 62);
                        belly.AddBezier(86, 62, 84, 88, 15, 89, 7, 59);
                        belly.CloseFigure();
                        g.FillPath(bellyBrush, belly);
                    }
                    g.Restore(clip);
                }

                // White killer-whale brow patch
                System.Drawing.Drawing2D.GraphicsState browSt = g.Save();
                g.TranslateTransform(42.5f, 39.5f);
                g.RotateTransform(-12f);
                using (SolidBrush browBrush = new SolidBrush(System.Drawing.Color.FromArgb(245, 255, 255, 255)))
                {
                    g.FillEllipse(browBrush, -6.5f, -3.0f, 13.0f, 5.8f);
                }
                g.Restore(browSt);

                // Glossy eye + catchlight + blush
                using (SolidBrush eyeBrush = new SolidBrush(System.Drawing.Color.FromArgb(255, 22, 32, 76)))
                using (SolidBrush glintBrush = new SolidBrush(System.Drawing.Color.White))
                using (SolidBrush blushBrush = new SolidBrush(System.Drawing.Color.FromArgb(115, 255, 138, 178)))
                {
                    g.FillEllipse(eyeBrush, 23.0f, 44.5f, 10.5f, 11.0f);
                    g.FillEllipse(glintBrush, 25.2f, 46.3f, 4.0f, 4.0f);
                    g.FillEllipse(blushBrush, 32.0f, 54.5f, 9.5f, 5.2f);
                }

                // Side pectoral fin
                using (System.Drawing.Drawing2D.GraphicsPath fin = new System.Drawing.Drawing2D.GraphicsPath())
                using (SolidBrush finBrush = new SolidBrush(System.Drawing.Color.FromArgb(255, 70, 100, 246)))
                {
                    fin.AddBezier(47, 60, 56, 58, 65, 65, 64, 72);
                    fin.AddBezier(64, 72, 62, 78, 50, 75, 45, 67);
                    fin.AddBezier(45, 67, 44, 63, 45, 61, 47, 60);
                    fin.CloseFigure();
                    g.FillPath(finBrush, fin);
                }

                g.Restore(st);
            }
            return bmp;
        }

        public static Icon CreateTrayIcon()
        {
            using (Bitmap bmp = CreateBrandBitmap(32))
            {
                IntPtr hIcon = bmp.GetHicon();
                return Icon.FromHandle(hIcon);
            }
        }

        public static ImageSource CreateWindowIcon()
        {
            using (Bitmap bmp = CreateBrandBitmap(64))
            {
                IntPtr hBmp = bmp.GetHbitmap();
                try
                {
                    return Imaging.CreateBitmapSourceFromHBitmap(
                        hBmp,
                        IntPtr.Zero,
                        Int32Rect.Empty,
                        BitmapSizeOptions.FromEmptyOptions()
                    );
                }
                finally
                {
                    Win32.DeleteObject(hBmp);
                }
            }
        }

        private static System.Drawing.Drawing2D.GraphicsPath RoundedRect(Rectangle b, int r)
        {
            int d = r * 2;
            System.Drawing.Drawing2D.GraphicsPath p = new System.Drawing.Drawing2D.GraphicsPath();
            p.AddArc(b.X, b.Y, d, d, 180, 90);
            p.AddArc(b.Right - d, b.Y, d, d, 270, 90);
            p.AddArc(b.Right - d, b.Bottom - d, d, d, 0, 90);
            p.AddArc(b.X, b.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    internal sealed class PreviewWindow : Window
    {
        private IntPtr _targetHwnd;
        private string _targetProcess = "";
        private bool _isTerminal;
        private bool _useCtrlShiftPaste;
        private string _selectedMode = "standard";
        private string _selectedModel = "deepseek-v4.1-flash";

        private static readonly string[] ModelChoices = new string[]
        {
            "deepseek-v4.1-flash",
            "qwen3.8-flash",
            "qwen3.8-max",
            "deepseek-v4-pro",
            "glm-5.3"
        };

        private readonly TextBlock _targetBadge;
        private readonly Ellipse _statusDot;
        private readonly TextBlock _statusLabel;
        private string _lastStatusText = "就绪";
        private string _lastStatusTone = "ok";
        private readonly Ellipse _themeSwatchDot;
        private readonly TextBlock _themeBtnText;
        private readonly Popup _themePopup;
        private readonly Dictionary<string, TextBlock> _themeChecks = new Dictionary<string, TextBlock>();
        private readonly Border _optAccentBar;
        private readonly TextBox _rawBox;
        private readonly Border _rawContainer;
        private readonly TextBox _optBox;
        private readonly Border _summaryCard;
        private readonly TextBlock _summaryText;
        private readonly Border _questionsPanel;
        private readonly TextBlock _questionsText;
        private readonly TextBlock _modelBtnText;
        private readonly Popup _modelPopup;
        private readonly Dictionary<string, Button> _modeButtons = new Dictionary<string, Button>();
        private readonly Button _pasteOnlyBtn;
        private readonly Button _confirmBtn;
        private readonly Button _rerunBtn;

        // Saved Prompts drawer & inline editor
        private readonly Button _promptsToggleBtn;
        private readonly Border _promptsContainer;
        private readonly TextBox _promptSearchBox;
        private readonly StackPanel _promptsListPanel;
        private readonly Border _promptEditorPanel;
        private readonly TextBlock _promptEditorTitle;
        private readonly TextBox _promptTitleBox;
        private readonly TextBox _promptCategoryBox;
        private readonly TextBox _promptContentBox;
        private readonly Button _promptPinBtn;
        private bool _promptPinValue = false;
        private string _editingPromptId = "";
        private List<SavedPromptDto> _promptsCache = new List<SavedPromptDto>();

        private int _optRunSeq = 0;
        private int _capturedDraftLength = 0;
        private int _capturedDraftLines = 1;
        private int _capturedDraftWords = 12;
        public event Action<List<SavedPromptDto>> PromptsUpdated;
        public event Action<string> WriteBackFallbackNotice;

        public PreviewWindow()
        {
            Title = "大肥鱼整理台";
            Width = 780;
            Height = 650;
            MinWidth = 580;
            MinHeight = 490;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.CanResize;
            Topmost = true;
            SetResourceReference(Window.BackgroundProperty, "Theme.PageBg");
            SetResourceReference(Window.ForegroundProperty, "Theme.Ink");
            FontFamily = new System.Windows.Media.FontFamily("Microsoft YaHei UI");
            try { Icon = BrandVisuals.CreateWindowIcon(); } catch { }

            WindowChrome chrome = new WindowChrome();
            chrome.CaptionHeight = 48;
            chrome.ResizeBorderThickness = new Thickness(6);
            chrome.GlassFrameThickness = new Thickness(1);
            chrome.CornerRadius = new CornerRadius(14);
            WindowChrome.SetWindowChrome(this, chrome);

            Border outerFrame = new Border { BorderThickness = new Thickness(1) };
            outerFrame.SetResourceReference(Border.BackgroundProperty, "Theme.PageBg");
            outerFrame.SetResourceReference(Border.BorderBrushProperty, "Theme.BorderStrong");

            Grid shell = new Grid();
            shell.RowDefinitions.Add(new RowDefinition { Height = new GridLength(48) });
            shell.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            // --- Row 0: Integrated Light Blue-White Topbar with Theme Switcher ---
            Border titleBar = new Border
            {
                BorderThickness = new Thickness(0, 0, 0, 1),
                Padding = new Thickness(16, 0, 10, 0)
            };
            titleBar.SetResourceReference(Border.BackgroundProperty, "Theme.TopBg");
            titleBar.SetResourceReference(Border.BorderBrushProperty, "Theme.Border");

            DockPanel header = new DockPanel { LastChildFill = true };

            // Top-right: Theme Switcher pill + Live Status capsule + Close button
            StackPanel rightChrome = new StackPanel
            {
                Orientation = System.Windows.Controls.Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center
            };
            DockPanel.SetDock(rightChrome, Dock.Right);

            // Theme Switcher Button (6 curated blue-white themes)
            Button themeBtn = new Button
            {
                Height = 28,
                Padding = new Thickness(9, 0, 9, 0),
                BorderThickness = new Thickness(1),
                Margin = new Thickness(0, 0, 8, 0),
                Cursor = System.Windows.Input.Cursors.Hand,
                ToolTip = "随时切换 6 套蓝白风格主题"
            };
            themeBtn.SetResourceReference(Button.BackgroundProperty, "Theme.CardBg");
            themeBtn.SetResourceReference(Button.BorderBrushProperty, "Theme.Border");
            ApplyFlatButtonTemplate(themeBtn, 12);
            WindowChrome.SetIsHitTestVisibleInChrome(themeBtn, true);
            themeBtn.MouseEnter += delegate
            {
                themeBtn.Background = ThemeManager.Current.SoftWash;
                themeBtn.BorderBrush = ThemeManager.Current.BorderStrong;
            };
            themeBtn.MouseLeave += delegate
            {
                themeBtn.SetResourceReference(Button.BackgroundProperty, "Theme.CardBg");
                themeBtn.SetResourceReference(Button.BorderBrushProperty, "Theme.Border");
            };

            StackPanel themeBtnRow = new StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal };
            _themeSwatchDot = new Ellipse
            {
                Width = 8,
                Height = 8,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 6, 0)
            };
            _themeSwatchDot.SetResourceReference(Ellipse.FillProperty, "Theme.Primary");
            _themeBtnText = new TextBlock
            {
                Text = ThemeManager.Current.Name,
                FontSize = 11.5,
                FontWeight = FontWeights.Medium,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 5, 0)
            };
            _themeBtnText.SetResourceReference(TextBlock.ForegroundProperty, "Theme.Ink");
            Polyline themeChev = new Polyline
            {
                Points = new PointCollection { new System.Windows.Point(0, 0), new System.Windows.Point(3.5, 3.5), new System.Windows.Point(7, 0) },
                StrokeThickness = 1.3,
                StrokeLineJoin = PenLineJoin.Round,
                VerticalAlignment = VerticalAlignment.Center
            };
            themeChev.SetResourceReference(Polyline.StrokeProperty, "Theme.InkMuted");
            themeBtnRow.Children.Add(_themeSwatchDot);
            themeBtnRow.Children.Add(_themeBtnText);
            themeBtnRow.Children.Add(themeChev);
            themeBtn.Content = themeBtnRow;

            _themePopup = new Popup
            {
                PlacementTarget = themeBtn,
                Placement = PlacementMode.Bottom,
                VerticalOffset = 6,
                StaysOpen = false,
                AllowsTransparency = true
            };
            Border themePopCard = new Border
            {
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(11),
                Padding = new Thickness(6),
                MinWidth = 196,
                Effect = new System.Windows.Media.Effects.DropShadowEffect
                {
                    BlurRadius = 16,
                    ShadowDepth = 4,
                    Opacity = 0.18,
                    Color = System.Windows.Media.Color.FromRgb(15, 23, 42)
                }
            };
            themePopCard.SetResourceReference(Border.BackgroundProperty, "Theme.CardBg");
            themePopCard.SetResourceReference(Border.BorderBrushProperty, "Theme.BorderStrong");

            StackPanel themePopItems = new StackPanel();
            TextBlock popTitle = new TextBlock
            {
                Text = "切换蓝白风格（即时生效）",
                FontSize = 11,
                Margin = new Thickness(8, 3, 8, 6)
            };
            popTitle.SetResourceReference(TextBlock.ForegroundProperty, "Theme.InkMuted");
            themePopItems.Children.Add(popTitle);

            foreach (ThemeSpec tSpec in ThemeManager.Themes)
            {
                ThemeSpec captured = tSpec;
                Button itemBtn = new Button
                {
                    Height = 32,
                    Padding = new Thickness(8, 0, 8, 0),
                    HorizontalContentAlignment = System.Windows.HorizontalAlignment.Stretch,
                    Background = System.Windows.Media.Brushes.Transparent,
                    BorderThickness = new Thickness(0),
                    Cursor = System.Windows.Input.Cursors.Hand
                };
                ApplyFlatButtonTemplate(itemBtn, 7);

                DockPanel rowDp = new DockPanel { LastChildFill = true };
                TextBlock chk = new TextBlock
                {
                    Text = captured.Id == ThemeManager.Current.Id ? "✓" : "",
                    FontSize = 12,
                    FontWeight = FontWeights.Bold,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(6, 0, 0, 0)
                };
                chk.SetResourceReference(TextBlock.ForegroundProperty, "Theme.Primary");
                _themeChecks[captured.Id] = chk;
                DockPanel.SetDock(chk, Dock.Right);
                rowDp.Children.Add(chk);

                StackPanel leftItem = new StackPanel
                {
                    Orientation = System.Windows.Controls.Orientation.Horizontal,
                    VerticalAlignment = VerticalAlignment.Center
                };
                // 3-dot real palette preview
                Ellipse s1 = new Ellipse { Width = 9, Height = 9, Fill = captured.PageBg, Stroke = captured.BorderStrong, StrokeThickness = 0.8, Margin = new Thickness(0, 0, 3, 0) };
                Ellipse s2 = new Ellipse { Width = 9, Height = 9, Fill = captured.Primary, Margin = new Thickness(0, 0, 3, 0) };
                Ellipse s3 = new Ellipse { Width = 9, Height = 9, Fill = captured.Accent, Margin = new Thickness(0, 0, 8, 0) };
                TextBlock nameTxt = new TextBlock
                {
                    Text = captured.Code + " " + captured.Name,
                    FontSize = 12,
                    FontWeight = FontWeights.Medium,
                    VerticalAlignment = VerticalAlignment.Center
                };
                nameTxt.SetResourceReference(TextBlock.ForegroundProperty, "Theme.Ink");
                leftItem.Children.Add(s1);
                leftItem.Children.Add(s2);
                leftItem.Children.Add(s3);
                leftItem.Children.Add(nameTxt);
                rowDp.Children.Add(leftItem);
                itemBtn.Content = rowDp;

                itemBtn.MouseEnter += delegate { itemBtn.Background = ThemeManager.Current.SoftWash; };
                itemBtn.MouseLeave += delegate { itemBtn.Background = System.Windows.Media.Brushes.Transparent; };
                itemBtn.Click += delegate
                {
                    _themePopup.IsOpen = false;
                    ThemeManager.ApplyTheme(captured.Id, true);
                };
                themePopItems.Children.Add(itemBtn);
            }
            themePopCard.Child = themePopItems;
            _themePopup.Child = themePopCard;
            themeBtn.Click += delegate { _themePopup.IsOpen = !_themePopup.IsOpen; };

            Border statusPill = new Border
            {
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(9, 4, 9, 4),
                Margin = new Thickness(0, 0, 8, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            statusPill.SetResourceReference(Border.BackgroundProperty, "Theme.CardBg");
            statusPill.SetResourceReference(Border.BorderBrushProperty, "Theme.Border");
            StackPanel statusInner = new StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal };
            _statusDot = new Ellipse
            {
                Width = 6,
                Height = 6,
                Fill = ThemeManager.PositiveBrush,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 6, 0)
            };
            _statusLabel = new TextBlock
            {
                Text = "就绪",
                FontSize = 11.5,
                FontFamily = new System.Windows.Media.FontFamily("Consolas"),
                VerticalAlignment = VerticalAlignment.Center
            };
            _statusLabel.SetResourceReference(TextBlock.ForegroundProperty, "Theme.InkSub");
            statusInner.Children.Add(_statusDot);
            statusInner.Children.Add(_statusLabel);
            statusPill.Child = statusInner;

            Button closeBtn = MakeCloseButton();
            WindowChrome.SetIsHitTestVisibleInChrome(closeBtn, true);
            closeBtn.Click += delegate { CancelAndRestoreFocus(); };

            rightChrome.Children.Add(themeBtn);
            rightChrome.Children.Add(statusPill);
            rightChrome.Children.Add(closeBtn);
            header.Children.Add(rightChrome);

            // Top-left: Fat Whale emblem + title + target app capsule
            StackPanel titleRow = new StackPanel
            {
                Orientation = System.Windows.Controls.Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center
            };
            UIElement brandMark = BrandVisuals.CreateBrandGlyph(26);
            TextBlock title = new TextBlock
            {
                Text = "大肥鱼整理台",
                FontSize = 14,
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(9, 0, 9, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            title.SetResourceReference(TextBlock.ForegroundProperty, "Theme.Ink");
            Border targetChip = new Border
            {
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(8, 2.5, 9, 2.5),
                VerticalAlignment = VerticalAlignment.Center
            };
            targetChip.SetResourceReference(Border.BackgroundProperty, "Theme.SoftWash");
            targetChip.SetResourceReference(Border.BorderBrushProperty, "Theme.Border");
            StackPanel targetChipRow = new StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal };
            Ellipse chipDot = new Ellipse
            {
                Width = 5,
                Height = 5,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 6, 0)
            };
            chipDot.SetResourceReference(Ellipse.FillProperty, "Theme.Primary");
            _targetBadge = new TextBlock
            {
                Text = "独立预览",
                FontSize = 11.5,
                VerticalAlignment = VerticalAlignment.Center
            };
            _targetBadge.SetResourceReference(TextBlock.ForegroundProperty, "Theme.CtrlInk");
            targetChipRow.Children.Add(chipDot);
            targetChipRow.Children.Add(_targetBadge);
            targetChip.Child = targetChipRow;

            titleRow.Children.Add(brandMark);
            titleRow.Children.Add(title);
            titleRow.Children.Add(targetChip);
            header.Children.Add(titleRow);

            titleBar.Child = header;
            Grid.SetRow(titleBar, 0);
            shell.Children.Add(titleBar);

            // --- Row 1: Main Body ---
            Grid root = new Grid { Margin = new Thickness(20, 16, 20, 18) };
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // 0 Toolbar
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // 1 Saved Prompts drawer
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // 2 Raw box
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // 3 Opt box
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // 4 Summary + Questions
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // 5 Footer

            DockPanel toolbar = new DockPanel { Margin = new Thickness(0, 0, 0, 14) };

            // Left toolbar: segmented mode rail + model selector
            StackPanel leftTools = new StackPanel
            {
                Orientation = System.Windows.Controls.Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center
            };

            Border modeRail = new Border
            {
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(9),
                Padding = new Thickness(3),
                Margin = new Thickness(0, 0, 8, 0)
            };
            modeRail.SetResourceReference(Border.BackgroundProperty, "Theme.CardBg");
            modeRail.SetResourceReference(Border.BorderBrushProperty, "Theme.Border");
            StackPanel modeStack = new StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal };
            modeStack.Children.Add(MakeModeButton("light", "轻度"));
            modeStack.Children.Add(MakeModeButton("standard", "标准"));
            modeStack.Children.Add(MakeModeButton("deep", "深度"));
            modeRail.Child = modeStack;
            leftTools.Children.Add(modeRail);

            Button modelBtn = new Button
            {
                Height = 32,
                Padding = new Thickness(11, 0, 11, 0),
                BorderThickness = new Thickness(1),
                Cursor = System.Windows.Input.Cursors.Hand
            };
            modelBtn.SetResourceReference(Button.BackgroundProperty, "Theme.CardBg");
            modelBtn.SetResourceReference(Button.BorderBrushProperty, "Theme.Border");
            ApplyFlatButtonTemplate(modelBtn, 9);
            modelBtn.MouseEnter += delegate { modelBtn.BorderBrush = ThemeManager.Current.BorderStrong; };
            modelBtn.MouseLeave += delegate { modelBtn.SetResourceReference(Button.BorderBrushProperty, "Theme.Border"); };

            StackPanel modelBtnRow = new StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal };
            _modelBtnText = new TextBlock
            {
                Text = _selectedModel,
                FontFamily = new System.Windows.Media.FontFamily("Consolas"),
                FontSize = 12,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 8, 0)
            };
            _modelBtnText.SetResourceReference(TextBlock.ForegroundProperty, "Theme.InkSub");
            Polyline chevron = new Polyline
            {
                Points = new PointCollection { new System.Windows.Point(0, 0), new System.Windows.Point(4, 4), new System.Windows.Point(8, 0) },
                StrokeThickness = 1.4,
                StrokeLineJoin = PenLineJoin.Round,
                VerticalAlignment = VerticalAlignment.Center
            };
            chevron.SetResourceReference(Polyline.StrokeProperty, "Theme.InkMuted");
            modelBtnRow.Children.Add(_modelBtnText);
            modelBtnRow.Children.Add(chevron);
            modelBtn.Content = modelBtnRow;

            _modelPopup = new Popup
            {
                PlacementTarget = modelBtn,
                Placement = PlacementMode.Bottom,
                VerticalOffset = 5,
                StaysOpen = false,
                AllowsTransparency = true
            };
            Border popupCard = new Border
            {
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(5),
                MinWidth = 192,
                Effect = new System.Windows.Media.Effects.DropShadowEffect
                {
                    BlurRadius = 14,
                    ShadowDepth = 3,
                    Opacity = 0.16,
                    Color = System.Windows.Media.Color.FromRgb(15, 23, 42)
                }
            };
            popupCard.SetResourceReference(Border.BackgroundProperty, "Theme.CardBg");
            popupCard.SetResourceReference(Border.BorderBrushProperty, "Theme.BorderStrong");
            StackPanel popupItems = new StackPanel();
            foreach (string modelId in ModelChoices)
            {
                string capturedModel = modelId;
                Button optBtn = new Button
                {
                    Content = capturedModel,
                    Height = 30,
                    Padding = new Thickness(10, 0, 10, 0),
                    HorizontalContentAlignment = System.Windows.HorizontalAlignment.Left,
                    FontFamily = new System.Windows.Media.FontFamily("Consolas"),
                    FontSize = 12,
                    Background = System.Windows.Media.Brushes.Transparent,
                    BorderThickness = new Thickness(0),
                    Cursor = System.Windows.Input.Cursors.Hand
                };
                optBtn.SetResourceReference(Button.ForegroundProperty, "Theme.Ink");
                ApplyFlatButtonTemplate(optBtn, 7);
                optBtn.MouseEnter += delegate { optBtn.Background = ThemeManager.Current.SoftWash; };
                optBtn.MouseLeave += delegate { optBtn.Background = System.Windows.Media.Brushes.Transparent; };
                optBtn.Click += delegate
                {
                    _selectedModel = capturedModel;
                    _modelBtnText.Text = capturedModel;
                    _modelPopup.IsOpen = false;
                };
                popupItems.Children.Add(optBtn);
            }
            popupCard.Child = popupItems;
            _modelPopup.Child = popupCard;

            modelBtn.Click += delegate { _modelPopup.IsOpen = !_modelPopup.IsOpen; };
            leftTools.Children.Add(modelBtn);

            // Right toolbar: utility buttons
            StackPanel rightTools = new StackPanel
            {
                Orientation = System.Windows.Controls.Orientation.Horizontal,
                HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center
            };
            DockPanel.SetDock(rightTools, Dock.Right);

            _promptsToggleBtn = MakeStyledButton("常用词", false);
            _promptsToggleBtn.Margin = new Thickness(0, 0, 6, 0);
            _promptsToggleBtn.ToolTip = "展开或收起我的常用提示词库";
            _promptsToggleBtn.Click += delegate { TogglePromptsDrawer(); };
            rightTools.Children.Add(_promptsToggleBtn);

            _rerunBtn = MakeStyledButton("重新整理", false);
            _rerunBtn.Margin = new Thickness(0, 0, 6, 0);
            _rerunBtn.Click += delegate { RunOptimizationAsync(); };
            rightTools.Children.Add(_rerunBtn);

            Button pasteClipBtn = MakeStyledButton("导入剪贴板", false);
            pasteClipBtn.Margin = new Thickness(0, 0, 6, 0);
            pasteClipBtn.Click += delegate
            {
                try
                {
                    if (System.Windows.Clipboard.ContainsText())
                    {
                        string clip = System.Windows.Clipboard.GetText() ?? "";
                        if (!string.IsNullOrWhiteSpace(clip))
                        {
                            _rawBox.Text = clip.Trim();
                            _rawContainer.Visibility = Visibility.Visible;
                            RunOptimizationAsync();
                        }
                    }
                    else
                    {
                        SetStatus("剪贴板无文本", "warn");
                    }
                }
                catch { }
            };
            rightTools.Children.Add(pasteClipBtn);

            Button toggleRawBtn = MakeStyledButton("原文", false);
            toggleRawBtn.Click += delegate
            {
                _rawContainer.Visibility = _rawContainer.Visibility == Visibility.Visible
                    ? Visibility.Collapsed
                    : Visibility.Visible;
            };
            rightTools.Children.Add(toggleRawBtn);

            toolbar.Children.Add(rightTools);
            toolbar.Children.Add(leftTools);
            Grid.SetRow(toolbar, 0);
            root.Children.Add(toolbar);

            // --- Row 1: Saved Prompts Drawer ---
            _promptsContainer = new Border
            {
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(13),
                Margin = new Thickness(0, 0, 0, 12),
                Visibility = Visibility.Collapsed
            };
            _promptsContainer.SetResourceReference(Border.BackgroundProperty, "Theme.CardBg");
            _promptsContainer.SetResourceReference(Border.BorderBrushProperty, "Theme.BorderStrong");
            StackPanel promptsOuter = new StackPanel();

            DockPanel promptsHead = new DockPanel { Margin = new Thickness(0, 0, 0, 9) };
            StackPanel promptsHeadRight = new StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal };
            DockPanel.SetDock(promptsHeadRight, Dock.Right);

            Button newPromptBtn = MakeCompactButton("+ 新建", true);
            newPromptBtn.Margin = new Thickness(6, 0, 0, 0);
            newPromptBtn.Click += delegate { OpenPromptEditor(null, ""); };

            Button closePromptsBtn = MakeCompactButton("收起", false);
            closePromptsBtn.Margin = new Thickness(6, 0, 0, 0);
            closePromptsBtn.Click += delegate { SetPromptsDrawerVisible(false); };

            promptsHeadRight.Children.Add(newPromptBtn);
            promptsHeadRight.Children.Add(closePromptsBtn);
            promptsHead.Children.Add(promptsHeadRight);

            DockPanel searchWrap = new DockPanel();
            TextBlock searchLabel = new TextBlock
            {
                Text = "常用词",
                FontSize = 12,
                FontWeight = FontWeights.Medium,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 8, 0)
            };
            searchLabel.SetResourceReference(TextBlock.ForegroundProperty, "Theme.InkSub");
            DockPanel.SetDock(searchLabel, Dock.Left);
            _promptSearchBox = MakeDarkSingleLineBox(28);
            _promptSearchBox.ToolTip = "按标题、分类或正文过滤常用提示词";
            _promptSearchBox.TextChanged += delegate { RenderFilteredPrompts(); };
            searchWrap.Children.Add(searchLabel);
            searchWrap.Children.Add(WrapRoundedInput(_promptSearchBox, 7));
            promptsHead.Children.Add(searchWrap);
            promptsOuter.Children.Add(promptsHead);

            // Inline editor inside Saved Prompts Drawer
            _promptEditorPanel = new Border
            {
                BorderThickness = new Thickness(3, 1, 1, 1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(11, 9, 11, 9),
                Margin = new Thickness(0, 0, 0, 9),
                Visibility = Visibility.Collapsed
            };
            _promptEditorPanel.SetResourceReference(Border.BackgroundProperty, "Theme.SoftWash");
            _promptEditorPanel.SetResourceReference(Border.BorderBrushProperty, "Theme.Primary");
            StackPanel editorStack = new StackPanel();
            _promptEditorTitle = new TextBlock
            {
                Text = "新建常用提示词",
                FontSize = 11.5,
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(0, 0, 0, 7)
            };
            _promptEditorTitle.SetResourceReference(TextBlock.ForegroundProperty, "Theme.Primary");
            editorStack.Children.Add(_promptEditorTitle);

            Grid editorMetaRow = new Grid { Margin = new Thickness(0, 0, 0, 7) };
            editorMetaRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            editorMetaRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(8) });
            editorMetaRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(108) });
            editorMetaRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(8) });
            editorMetaRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _promptTitleBox = MakeDarkSingleLineBox(28);
            _promptTitleBox.ToolTip = "名称（留空自动取正文首行）";
            Border titleWrap = WrapRoundedInput(_promptTitleBox, 7);
            Grid.SetColumn(titleWrap, 0);
            editorMetaRow.Children.Add(titleWrap);

            _promptCategoryBox = MakeDarkSingleLineBox(28);
            _promptCategoryBox.Text = "通用";
            _promptCategoryBox.ToolTip = "自定义分类（如：排查 / 规划 / 评审）";
            Border catWrap = WrapRoundedInput(_promptCategoryBox, 7);
            Grid.SetColumn(catWrap, 2);
            editorMetaRow.Children.Add(catWrap);

            _promptPinBtn = MakeCompactButton("置顶", false);
            _promptPinBtn.Height = 28;
            _promptPinBtn.Click += delegate
            {
                _promptPinValue = !_promptPinValue;
                UpdatePinButtonVisual();
            };
            Grid.SetColumn(_promptPinBtn, 4);
            editorMetaRow.Children.Add(_promptPinBtn);
            editorStack.Children.Add(editorMetaRow);

            _promptContentBox = MakeDarkTextBox(64);
            _promptContentBox.MaxHeight = 110;
            _promptContentBox.FontSize = 12.5;
            Border contentWrap = WrapRoundedInput(_promptContentBox, 8);
            contentWrap.Margin = new Thickness(0, 0, 0, 7);
            editorStack.Children.Add(contentWrap);

            DockPanel editorFooter = new DockPanel();
            TextBlock editorHint = new TextBlock
            {
                Text = "标题留空自动取首行 · 右侧可自定义分类",
                FontSize = 11,
                VerticalAlignment = VerticalAlignment.Center
            };
            editorHint.SetResourceReference(TextBlock.ForegroundProperty, "Theme.InkMuted");
            StackPanel editorBtns = new StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal };
            DockPanel.SetDock(editorBtns, Dock.Right);
            Button cancelEditBtn = MakeCompactButton("取消", false);
            cancelEditBtn.Margin = new Thickness(0, 0, 6, 0);
            cancelEditBtn.Click += delegate { _promptEditorPanel.Visibility = Visibility.Collapsed; };
            Button savePromptBtn = MakeCompactButton("保存常用词", true);
            savePromptBtn.Click += delegate { SaveEditingPromptAsync(); };
            editorBtns.Children.Add(cancelEditBtn);
            editorBtns.Children.Add(savePromptBtn);
            editorFooter.Children.Add(editorBtns);
            editorFooter.Children.Add(editorHint);
            editorStack.Children.Add(editorFooter);

            _promptEditorPanel.Child = editorStack;
            promptsOuter.Children.Add(_promptEditorPanel);

            ScrollViewer promptsScroll = new ScrollViewer
            {
                MaxHeight = 165,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto
            };
            _promptsListPanel = new StackPanel();
            promptsScroll.Content = _promptsListPanel;
            promptsOuter.Children.Add(promptsScroll);

            _promptsContainer.Child = promptsOuter;
            Grid.SetRow(_promptsContainer, 1);
            root.Children.Add(_promptsContainer);

            // --- Row 2: Raw Input Card ---
            _rawContainer = new Border
            {
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(14, 12, 14, 12),
                Margin = new Thickness(0, 0, 0, 12),
                Visibility = Visibility.Collapsed
            };
            _rawContainer.SetResourceReference(Border.BackgroundProperty, "Theme.CardBg");
            _rawContainer.SetResourceReference(Border.BorderBrushProperty, "Theme.Border");
            StackPanel rawStack = new StackPanel();
            TextBlock rawLbl = new TextBlock
            {
                Text = "原始口述（输入或粘贴后点击「重新整理」）",
                FontSize = 12,
                Margin = new Thickness(0, 0, 0, 8)
            };
            rawLbl.SetResourceReference(TextBlock.ForegroundProperty, "Theme.InkSub");
            rawStack.Children.Add(rawLbl);
            _rawBox = MakeDarkTextBox(82);
            rawStack.Children.Add(WrapRoundedInput(_rawBox, 9));
            _rawContainer.Child = rawStack;
            Grid.SetRow(_rawContainer, 2);
            root.Children.Add(_rawContainer);

            // --- Row 3: Hero Result Card ---
            Border optCard = new Border
            {
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(16, 13, 16, 14),
                Margin = new Thickness(0, 0, 0, 12)
            };
            optCard.SetResourceReference(Border.BackgroundProperty, "Theme.CardBg");
            optCard.SetResourceReference(Border.BorderBrushProperty, "Theme.Border");
            DockPanel optDock = new DockPanel();
            DockPanel optHeadRow = new DockPanel { Margin = new Thickness(0, 0, 0, 10) };

            Button saveCurrentBtn = MakeCompactButton("存为常用", false);
            saveCurrentBtn.ToolTip = "将当前整理结果（或原始口述）保存到我的常用提示词库";
            saveCurrentBtn.Click += delegate { SaveCurrentAsPrompt(); };
            DockPanel.SetDock(saveCurrentBtn, Dock.Right);

            StackPanel optTitleLeft = new StackPanel
            {
                Orientation = System.Windows.Controls.Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center
            };
            _optAccentBar = new Border
            {
                Width = 3.5,
                Height = 14,
                CornerRadius = new CornerRadius(2),
                Margin = new Thickness(0, 0, 8, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            TextBlock optTitleTxt = new TextBlock
            {
                Text = "整理结果",
                FontSize = 13,
                FontWeight = FontWeights.SemiBold,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 8, 0)
            };
            optTitleTxt.SetResourceReference(TextBlock.ForegroundProperty, "Theme.Ink");
            TextBlock optSubTxt = new TextBlock
            {
                Text = "可直接微调 · 回填后自动保留在剪贴板",
                FontSize = 11.5,
                VerticalAlignment = VerticalAlignment.Center
            };
            optSubTxt.SetResourceReference(TextBlock.ForegroundProperty, "Theme.InkMuted");
            optTitleLeft.Children.Add(_optAccentBar);
            optTitleLeft.Children.Add(optTitleTxt);
            optTitleLeft.Children.Add(optSubTxt);

            optHeadRow.Children.Add(saveCurrentBtn);
            optHeadRow.Children.Add(optTitleLeft);
            DockPanel.SetDock(optHeadRow, Dock.Top);

            _optBox = MakeDarkTextBox(168);
            optDock.Children.Add(optHeadRow);
            optDock.Children.Add(WrapRoundedInput(_optBox, 10));
            optCard.Child = optDock;
            Grid.SetRow(optCard, 3);
            root.Children.Add(optCard);

            // --- Row 4: Summary + Open Questions ---
            StackPanel metaStack = new StackPanel { Margin = new Thickness(0, 0, 0, 12) };
            _summaryCard = new Border
            {
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(12, 8, 12, 8),
                Visibility = Visibility.Collapsed
            };
            _summaryCard.SetResourceReference(Border.BackgroundProperty, "Theme.CardBg");
            _summaryCard.SetResourceReference(Border.BorderBrushProperty, "Theme.Border");
            _summaryText = new TextBlock
            {
                FontSize = 12,
                TextWrapping = TextWrapping.Wrap,
                LineHeight = 19
            };
            _summaryText.SetResourceReference(TextBlock.ForegroundProperty, "Theme.InkSub");
            _summaryCard.Child = _summaryText;
            metaStack.Children.Add(_summaryCard);

            _questionsPanel = new Border
            {
                BorderThickness = new Thickness(3, 0, 0, 0),
                CornerRadius = new CornerRadius(9),
                Padding = new Thickness(12, 9, 12, 9),
                Margin = new Thickness(0, 8, 0, 0),
                Visibility = Visibility.Collapsed
            };
            _questionsPanel.SetResourceReference(Border.BackgroundProperty, "Theme.SoftWash");
            _questionsPanel.SetResourceReference(Border.BorderBrushProperty, "Theme.Primary");
            _questionsText = new TextBlock
            {
                FontSize = 12.5,
                TextWrapping = TextWrapping.Wrap,
                LineHeight = 19
            };
            _questionsText.SetResourceReference(TextBlock.ForegroundProperty, "Theme.Ink");
            _questionsPanel.Child = _questionsText;
            metaStack.Children.Add(_questionsPanel);

            Grid.SetRow(metaStack, 4);
            root.Children.Add(metaStack);

            // --- Row 5: Grounded Action Footer ---
            Border footerWrap = new Border
            {
                BorderThickness = new Thickness(0, 1, 0, 0),
                Padding = new Thickness(0, 12, 0, 0)
            };
            footerWrap.SetResourceReference(Border.BorderBrushProperty, "Theme.Border");
            DockPanel footer = new DockPanel();
            StackPanel leftBtns = new StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal };
            Button webBtn = MakeGhostButton("工作台");
            webBtn.Click += delegate
            {
                try { Process.Start(BackendClient.BaseUrl); } catch { }
            };
            Button copyOnlyBtn = MakeGhostButton("复制");
            copyOnlyBtn.Margin = new Thickness(6, 0, 0, 0);
            copyOnlyBtn.Click += delegate
            {
                try
                {
                    if (!string.IsNullOrEmpty(_optBox.Text))
                    {
                        System.Windows.Clipboard.SetText(_optBox.Text);
                        SetStatus("已复制", "ok");
                    }
                }
                catch { }
            };
            leftBtns.Children.Add(webBtn);
            leftBtns.Children.Add(copyOnlyBtn);

            StackPanel rightBtns = new StackPanel
            {
                Orientation = System.Windows.Controls.Orientation.Horizontal,
                HorizontalAlignment = System.Windows.HorizontalAlignment.Right
            };
            DockPanel.SetDock(rightBtns, Dock.Right);

            Button cancelBtn = MakeGhostButton("取消 (Esc)");
            cancelBtn.Margin = new Thickness(0, 0, 8, 0);
            cancelBtn.Click += delegate { CancelAndRestoreFocus(); };

            _pasteOnlyBtn = MakeStyledButton("仅粘贴", false);
            _pasteOnlyBtn.Margin = new Thickness(0, 0, 8, 0);
            _pasteOnlyBtn.ToolTip = "不执行全选，直接粘贴到当前光标处（适合 CodeBuddy / WorkBuddy 等多面板 IDE，Ctrl+Shift+Enter）";
            _pasteOnlyBtn.Click += delegate { ConfirmAndWriteBack(true); };

            _confirmBtn = MakeStyledButton("回填输入框 (Ctrl+Enter)", true);
            _confirmBtn.ToolTip = "全选替换目标输入框，同时保留在剪贴板（若焦点丢失可直接 Ctrl+V）";
            _confirmBtn.Click += delegate { ConfirmAndWriteBack(false); };

            rightBtns.Children.Add(cancelBtn);
            rightBtns.Children.Add(_pasteOnlyBtn);
            rightBtns.Children.Add(_confirmBtn);
            footer.Children.Add(rightBtns);
            footer.Children.Add(leftBtns);
            footerWrap.Child = footer;

            Grid.SetRow(footerWrap, 5);
            root.Children.Add(footerWrap);

            Grid.SetRow(root, 1);
            shell.Children.Add(root);
            outerFrame.Child = shell;
            Content = outerFrame;

            ThemeManager.ThemeChanged += OnThemeChanged;
            OnThemeChanged(ThemeManager.Current);

            PreviewKeyDown += OnWindowKeyDown;
            Closing += delegate(object s, System.ComponentModel.CancelEventArgs ce)
            {
                ce.Cancel = true;
                Hide();
            };
        }

        private void OnThemeChanged(ThemeSpec spec)
        {
            if (spec == null) return;
            _themeBtnText.Text = spec.Name;
            foreach (KeyValuePair<string, TextBlock> kv in _themeChecks)
            {
                kv.Value.Text = kv.Key == spec.Id ? "✓" : "";
            }
            _optAccentBar.Background = new LinearGradientBrush(spec.Primary.Color, spec.Accent.Color, 90.0);
            UpdateModeButtonStyles();
            UpdatePinButtonVisual();
            SetStatus(_lastStatusText, _lastStatusTone);
            if (_promptsContainer.Visibility == Visibility.Visible)
            {
                _promptsToggleBtn.BorderBrush = spec.Primary;
                _promptsToggleBtn.Foreground = spec.Primary;
                RenderFilteredPrompts();
            }
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            HwndSource src = (HwndSource)PresentationSource.FromVisual(this);
            if (src != null)
            {
                Win32.ApplyRoundedChrome(src.Handle, false);
            }
        }

        private void SetStatus(string text, string tone)
        {
            _lastStatusText = text;
            _lastStatusTone = tone;
            _statusLabel.Text = text;
            ThemeSpec th = ThemeManager.Current;
            if (tone == "ok")
            {
                _statusDot.Fill = ThemeManager.PositiveBrush;
                _statusLabel.Foreground = th.InkSub;
            }
            else if (tone == "busy")
            {
                _statusDot.Fill = th.Primary;
                _statusLabel.Foreground = th.Primary;
            }
            else if (tone == "warn")
            {
                _statusDot.Fill = ThemeManager.WarnBrush;
                _statusLabel.Foreground = ThemeManager.WarnBrush;
            }
            else if (tone == "err")
            {
                _statusDot.Fill = ThemeManager.DangerBrush;
                _statusLabel.Foreground = ThemeManager.DangerBrush;
            }
            else
            {
                _statusDot.Fill = th.InkMuted;
                _statusLabel.Foreground = th.InkMuted;
            }
        }

        private static Button MakeCloseButton()
        {
            Button btn = new Button
            {
                Width = 30,
                Height = 30,
                Background = System.Windows.Media.Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Cursor = System.Windows.Input.Cursors.Hand,
                ToolTip = "关闭 (Esc)"
            };
            ApplyFlatButtonTemplate(btn, 8);

            Canvas x = new Canvas { Width = 10, Height = 10 };
            Line l1 = new Line { X1 = 1, Y1 = 1, X2 = 9, Y2 = 9, StrokeThickness = 1.4, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round };
            Line l2 = new Line { X1 = 9, Y1 = 1, X2 = 1, Y2 = 9, StrokeThickness = 1.4, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round };
            l1.SetResourceReference(Line.StrokeProperty, "Theme.InkSub");
            l2.SetResourceReference(Line.StrokeProperty, "Theme.InkSub");
            x.Children.Add(l1);
            x.Children.Add(l2);
            btn.Content = x;

            btn.MouseEnter += delegate
            {
                btn.Background = ThemeManager.Current.CtrlBg;
                l1.Stroke = l2.Stroke = ThemeManager.Current.Ink;
            };
            btn.MouseLeave += delegate
            {
                btn.Background = System.Windows.Media.Brushes.Transparent;
                l1.SetResourceReference(Line.StrokeProperty, "Theme.InkSub");
                l2.SetResourceReference(Line.StrokeProperty, "Theme.InkSub");
            };
            return btn;
        }

        private Button MakeModeButton(string modeKey, string text)
        {
            Button btn = new Button
            {
                Content = text,
                Height = 25,
                Padding = new Thickness(12, 0, 12, 0),
                Cursor = System.Windows.Input.Cursors.Hand,
                FontSize = 12,
                FontWeight = FontWeights.Medium,
                BorderThickness = new Thickness(0),
                Background = System.Windows.Media.Brushes.Transparent
            };
            ApplyFlatButtonTemplate(btn, 6);
            btn.Click += delegate
            {
                _selectedMode = modeKey;
                UpdateModeButtonStyles();
                if (!string.IsNullOrWhiteSpace(_rawBox.Text))
                {
                    RunOptimizationAsync();
                }
            };
            _modeButtons[modeKey] = btn;
            return btn;
        }

        private void UpdateModeButtonStyles()
        {
            ThemeSpec th = ThemeManager.Current;
            foreach (KeyValuePair<string, Button> kv in _modeButtons)
            {
                bool active = kv.Key == _selectedMode;
                kv.Value.Background = active ? th.Primary : System.Windows.Media.Brushes.Transparent;
                kv.Value.Foreground = active ? System.Windows.Media.Brushes.White : th.InkSub;
            }
        }

        private static Border WrapRoundedInput(TextBox box, double radius)
        {
            Border wrap = new Border
            {
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(radius),
                Child = box
            };
            wrap.SetResourceReference(Border.BackgroundProperty, "Theme.WellBg");
            wrap.SetResourceReference(Border.BorderBrushProperty, "Theme.Border");
            box.GotKeyboardFocus += delegate { wrap.BorderBrush = ThemeManager.Current.Primary; };
            box.LostKeyboardFocus += delegate { wrap.SetResourceReference(Border.BorderBrushProperty, "Theme.Border"); };
            return wrap;
        }

        private static TextBox MakeDarkTextBox(double minHeight)
        {
            TextBox tb = new TextBox
            {
                MinHeight = minHeight,
                AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Background = System.Windows.Media.Brushes.Transparent,
                BorderThickness = new Thickness(0),
                FontSize = 13.5,
                Padding = new Thickness(11, 9, 11, 9)
            };
            tb.SetResourceReference(TextBox.ForegroundProperty, "Theme.Ink");
            tb.SetResourceReference(TextBox.CaretBrushProperty, "Theme.Primary");
            tb.SetResourceReference(TextBox.SelectionBrushProperty, "Theme.Primary");
            return tb;
        }

        private static TextBox MakeDarkSingleLineBox(double height)
        {
            TextBox tb = new TextBox
            {
                Height = height,
                AcceptsReturn = false,
                TextWrapping = TextWrapping.NoWrap,
                VerticalContentAlignment = VerticalAlignment.Center,
                Background = System.Windows.Media.Brushes.Transparent,
                BorderThickness = new Thickness(0),
                FontSize = 12,
                Padding = new Thickness(9, 0, 9, 0)
            };
            tb.SetResourceReference(TextBox.ForegroundProperty, "Theme.Ink");
            tb.SetResourceReference(TextBox.CaretBrushProperty, "Theme.Primary");
            tb.SetResourceReference(TextBox.SelectionBrushProperty, "Theme.Primary");
            return tb;
        }

        private static Button MakeCompactButton(string text, bool primary)
        {
            Button btn = new Button();
            btn.Content = text;
            btn.Height = 26;
            btn.Padding = new Thickness(10, 0, 10, 0);
            btn.HorizontalContentAlignment = System.Windows.HorizontalAlignment.Center;
            btn.Cursor = System.Windows.Input.Cursors.Hand;
            btn.FontSize = 11.5;
            btn.FontWeight = FontWeights.Medium;
            btn.BorderThickness = new Thickness(primary ? 0 : 1);
            if (primary)
            {
                btn.SetResourceReference(Button.BackgroundProperty, "Theme.Primary");
                btn.Foreground = System.Windows.Media.Brushes.White;
            }
            else
            {
                btn.SetResourceReference(Button.BackgroundProperty, "Theme.CtrlBg");
                btn.SetResourceReference(Button.ForegroundProperty, "Theme.CtrlInk");
                btn.SetResourceReference(Button.BorderBrushProperty, "Theme.Border");
            }
            ApplyFlatButtonTemplate(btn, 7);
            btn.MouseEnter += delegate
            {
                btn.Background = primary ? ThemeManager.Current.PrimaryHover : ThemeManager.Current.CtrlHover;
            };
            btn.MouseLeave += delegate
            {
                btn.SetResourceReference(Button.BackgroundProperty, primary ? "Theme.Primary" : "Theme.CtrlBg");
            };
            return btn;
        }

        private static Button MakeGhostButton(string text)
        {
            Button btn = new Button();
            btn.Content = text;
            btn.Height = 34;
            btn.Padding = new Thickness(11, 0, 11, 0);
            btn.HorizontalContentAlignment = System.Windows.HorizontalAlignment.Center;
            btn.Cursor = System.Windows.Input.Cursors.Hand;
            btn.FontSize = 12.5;
            btn.FontWeight = FontWeights.Medium;
            btn.BorderThickness = new Thickness(1);
            btn.Background = System.Windows.Media.Brushes.Transparent;
            btn.SetResourceReference(Button.ForegroundProperty, "Theme.InkSub");
            btn.BorderBrush = System.Windows.Media.Brushes.Transparent;
            ApplyFlatButtonTemplate(btn, 8);
            btn.MouseEnter += delegate
            {
                btn.Background = ThemeManager.Current.SoftWash;
                btn.Foreground = ThemeManager.Current.Ink;
            };
            btn.MouseLeave += delegate
            {
                btn.Background = System.Windows.Media.Brushes.Transparent;
                btn.SetResourceReference(Button.ForegroundProperty, "Theme.InkSub");
            };
            return btn;
        }

        private void UpdatePinButtonVisual()
        {
            _promptPinBtn.Content = _promptPinValue ? "已置顶" : "置顶";
            if (_promptPinValue)
            {
                _promptPinBtn.BorderBrush = ThemeManager.Current.Primary;
                _promptPinBtn.Foreground = ThemeManager.Current.Primary;
            }
            else
            {
                _promptPinBtn.SetResourceReference(Button.BorderBrushProperty, "Theme.Border");
                _promptPinBtn.SetResourceReference(Button.ForegroundProperty, "Theme.CtrlInk");
            }
        }

        private void TogglePromptsDrawer()
        {
            bool willShow = _promptsContainer.Visibility != Visibility.Visible;
            SetPromptsDrawerVisible(willShow);
        }

        private void SetPromptsDrawerVisible(bool visible)
        {
            _promptsContainer.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
            if (visible)
            {
                _promptsToggleBtn.BorderBrush = ThemeManager.Current.Primary;
                _promptsToggleBtn.Foreground = ThemeManager.Current.Primary;
                LoadPromptsAsync();
            }
            else
            {
                _promptsToggleBtn.SetResourceReference(Button.BorderBrushProperty, "Theme.Border");
                _promptsToggleBtn.SetResourceReference(Button.ForegroundProperty, "Theme.CtrlInk");
                _promptEditorPanel.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadPromptsAsync()
        {
            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    List<SavedPromptDto> list = BackendClient.ListPrompts("");
                    Dispatcher.BeginInvoke(new Action(delegate
                    {
                        _promptsCache = list ?? new List<SavedPromptDto>();
                        RenderFilteredPrompts();
                        if (PromptsUpdated != null) PromptsUpdated(_promptsCache);
                    }));
                }
                catch (Exception ex)
                {
                    Dispatcher.BeginInvoke(new Action(delegate
                    {
                        SetStatus("加载常用词失败: " + ex.Message, "err");
                    }));
                }
            });
        }

        private void RenderFilteredPrompts()
        {
            _promptsListPanel.Children.Clear();
            string q = (_promptSearchBox.Text ?? "").Trim();

            List<SavedPromptDto> filtered = new List<SavedPromptDto>();
            foreach (SavedPromptDto item in _promptsCache)
            {
                if (string.IsNullOrEmpty(q))
                {
                    filtered.Add(item);
                }
                else
                {
                    bool match =
                        (item.title != null && item.title.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0) ||
                        (item.category != null && item.category.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0) ||
                        (item.content != null && item.content.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0);
                    if (match) filtered.Add(item);
                }
            }

            ThemeSpec th = ThemeManager.Current;
            if (filtered.Count == 0)
            {
                _promptsListPanel.Children.Add(new TextBlock
                {
                    Text = string.IsNullOrEmpty(q) ? "暂无常用提示词，点击「+ 新建」或「存为常用」添加。" : "没有匹配的常用提示词",
                    FontSize = 12,
                    Foreground = th.InkMuted,
                    Margin = new Thickness(4, 8, 4, 8)
                });
                return;
            }

            foreach (SavedPromptDto item in filtered)
            {
                SavedPromptDto captured = item;
                Border row = new Border
                {
                    Background = th.WellBg,
                    BorderBrush = captured.pinned ? th.Primary : th.Border,
                    BorderThickness = captured.pinned ? new Thickness(2.5, 1, 1, 1) : new Thickness(1),
                    CornerRadius = new CornerRadius(9),
                    Padding = new Thickness(10, 8, 10, 8),
                    Margin = new Thickness(0, 0, 0, 6)
                };

                DockPanel rowDock = new DockPanel { LastChildFill = true };

                StackPanel rowBtns = new StackPanel
                {
                    Orientation = System.Windows.Controls.Orientation.Horizontal,
                    VerticalAlignment = VerticalAlignment.Center
                };
                DockPanel.SetDock(rowBtns, Dock.Right);

                Button useBtn = MakeCompactButton("填入", true);
                useBtn.Height = 24;
                useBtn.Margin = new Thickness(6, 0, 0, 0);
                useBtn.ToolTip = "载入到整理结果区，可直接编辑或按 Ctrl+Enter 回填至目标窗口";
                useBtn.Click += delegate { ApplySavedPrompt(captured, false); };

                Button rawBtn = MakeCompactButton("作原文", false);
                rawBtn.Height = 24;
                rawBtn.Margin = new Thickness(4, 0, 0, 0);
                rawBtn.ToolTip = "载入到原始口述区，方便补充口述或重新优化";
                rawBtn.Click += delegate { ApplySavedPrompt(captured, true); };

                Button editBtn = MakeCompactButton("编辑", false);
                editBtn.Height = 24;
                editBtn.Margin = new Thickness(4, 0, 0, 0);
                editBtn.Click += delegate { OpenPromptEditor(captured, ""); };

                Button delBtn = MakeCompactButton("删", false);
                delBtn.Height = 24;
                delBtn.Margin = new Thickness(4, 0, 0, 0);
                delBtn.Foreground = th.InkSub;
                delBtn.Click += delegate { DeleteSavedPromptAsync(captured); };

                rowBtns.Children.Add(useBtn);
                rowBtns.Children.Add(rawBtn);
                rowBtns.Children.Add(editBtn);
                rowBtns.Children.Add(delBtn);
                rowDock.Children.Add(rowBtns);

                StackPanel infoStack = new StackPanel { Cursor = System.Windows.Input.Cursors.Hand };
                infoStack.MouseLeftButtonUp += delegate { ApplySavedPrompt(captured, false); };

                StackPanel titleLine = new StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal };
                if (captured.pinned)
                {
                    titleLine.Children.Add(new Ellipse
                    {
                        Width = 5,
                        Height = 5,
                        Fill = th.Primary,
                        VerticalAlignment = VerticalAlignment.Center,
                        Margin = new Thickness(0, 0, 6, 0)
                    });
                }
                titleLine.Children.Add(new TextBlock
                {
                    Text = string.IsNullOrEmpty(captured.title) ? "未命名提示词" : captured.title,
                    FontSize = 12.5,
                    FontWeight = FontWeights.Medium,
                    Foreground = th.Ink,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, 0, 8, 0)
                });
                titleLine.Children.Add(new TextBlock
                {
                    Text = string.IsNullOrEmpty(captured.category) ? "通用" : captured.category,
                    FontSize = 11,
                    Foreground = th.InkMuted,
                    VerticalAlignment = VerticalAlignment.Center
                });

                string preview = (captured.content ?? "").Replace("\r", " ").Replace("\n", " ").Trim();
                TextBlock snippetBlock = new TextBlock
                {
                    Text = preview,
                    FontSize = 11.5,
                    Foreground = th.InkSub,
                    TextTrimming = TextTrimming.CharacterEllipsis,
                    TextWrapping = TextWrapping.NoWrap,
                    Margin = new Thickness(0, 2, 8, 0)
                };

                infoStack.Children.Add(titleLine);
                infoStack.Children.Add(snippetBlock);
                rowDock.Children.Add(infoStack);

                row.Child = rowDock;
                row.MouseEnter += delegate { row.Background = ThemeManager.Current.SoftWash; };
                row.MouseLeave += delegate { row.Background = ThemeManager.Current.WellBg; };
                _promptsListPanel.Children.Add(row);
            }
        }

        private void ApplySavedPrompt(SavedPromptDto item, bool intoRaw)
        {
            if (item == null) return;
            if (intoRaw)
            {
                _rawBox.Text = item.content ?? "";
                _rawContainer.Visibility = Visibility.Visible;
                SetPromptsDrawerVisible(false);
                SetStatus("已载入原文: " + item.title, "ok");
                _rawBox.Focus();
                _rawBox.CaretIndex = _rawBox.Text.Length;
            }
            else
            {
                _optBox.Text = item.content ?? "";
                SetPromptsDrawerVisible(false);
                SetStatus("已填入: " + item.title, "ok");
                _optBox.Focus();
                _optBox.CaretIndex = _optBox.Text.Length;
            }

            string id = item.id;
            ThreadPool.QueueUserWorkItem(delegate { BackendClient.RecordPromptUse(id); });
        }

        private void OpenPromptEditor(SavedPromptDto existing, string prefillContent)
        {
            if (_promptsContainer.Visibility != Visibility.Visible)
            {
                SetPromptsDrawerVisible(true);
            }
            if (existing != null)
            {
                _editingPromptId = existing.id ?? "";
                _promptEditorTitle.Text = "编辑常用提示词";
                _promptTitleBox.Text = existing.title ?? "";
                _promptCategoryBox.Text = string.IsNullOrEmpty(existing.category) ? "通用" : existing.category;
                _promptContentBox.Text = existing.content ?? "";
                _promptPinValue = existing.pinned;
            }
            else
            {
                _editingPromptId = "";
                _promptEditorTitle.Text = "新建常用提示词";
                _promptTitleBox.Text = "";
                _promptCategoryBox.Text = "通用";
                _promptContentBox.Text = prefillContent ?? "";
                _promptPinValue = false;
            }
            UpdatePinButtonVisual();
            _promptEditorPanel.Visibility = Visibility.Visible;
            _promptTitleBox.Focus();
        }

        private void SaveCurrentAsPrompt()
        {
            string text = (_optBox.Text ?? "").Trim();
            if (string.IsNullOrEmpty(text))
            {
                text = (_rawBox.Text ?? "").Trim();
            }
            if (string.IsNullOrEmpty(text))
            {
                SetStatus("暂无可保存的提示词内容", "warn");
                return;
            }
            OpenPromptEditor(null, text);
        }

        private void SaveEditingPromptAsync()
        {
            string title = (_promptTitleBox.Text ?? "").Trim();
            string category = (_promptCategoryBox.Text ?? "").Trim();
            if (string.IsNullOrEmpty(category)) category = "通用";
            string content = (_promptContentBox.Text ?? "").Trim();
            bool pinned = _promptPinValue;
            string editId = _editingPromptId;

            if (string.IsNullOrEmpty(content))
            {
                SetStatus("提示词内容不能为空", "warn");
                _promptContentBox.Focus();
                return;
            }

            SetStatus("正在保存常用词", "warn");
            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    SavedPromptDto saved = string.IsNullOrEmpty(editId)
                        ? BackendClient.CreatePrompt(title, category, content, pinned)
                        : BackendClient.UpdatePrompt(editId, title, category, content, pinned);
                    List<SavedPromptDto> list = BackendClient.ListPrompts("");
                    Dispatcher.BeginInvoke(new Action(delegate
                    {
                        _promptsCache = list ?? new List<SavedPromptDto>();
                        _promptEditorPanel.Visibility = Visibility.Collapsed;
                        _editingPromptId = "";
                        RenderFilteredPrompts();
                        if (PromptsUpdated != null) PromptsUpdated(_promptsCache);
                        SetStatus("已保存常用词: " + (saved != null ? saved.title : title), "ok");
                    }));
                }
                catch (Exception ex)
                {
                    Dispatcher.BeginInvoke(new Action(delegate
                    {
                        SetStatus("保存失败: " + ex.Message, "err");
                    }));
                }
            });
        }

        private void DeleteSavedPromptAsync(SavedPromptDto item)
        {
            if (item == null || string.IsNullOrEmpty(item.id)) return;
            string id = item.id;
            string title = item.title;
            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    BackendClient.DeletePrompt(id);
                    List<SavedPromptDto> list = BackendClient.ListPrompts("");
                    Dispatcher.BeginInvoke(new Action(delegate
                    {
                        _promptsCache = list ?? new List<SavedPromptDto>();
                        if (_editingPromptId == id)
                        {
                            _editingPromptId = "";
                            _promptEditorPanel.Visibility = Visibility.Collapsed;
                        }
                        RenderFilteredPrompts();
                        if (PromptsUpdated != null) PromptsUpdated(_promptsCache);
                        SetStatus("已删除: " + title, "muted");
                    }));
                }
                catch (Exception ex)
                {
                    Dispatcher.BeginInvoke(new Action(delegate
                    {
                        SetStatus("删除失败: " + ex.Message, "err");
                    }));
                }
            });
        }

        private static void ApplyFlatButtonTemplate(Button btn, double radius)
        {
            ControlTemplate tpl = new ControlTemplate(typeof(Button));
            FrameworkElementFactory border = new FrameworkElementFactory(typeof(Border));
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(radius));
            border.SetBinding(Border.BackgroundProperty, new System.Windows.Data.Binding("Background") { RelativeSource = System.Windows.Data.RelativeSource.TemplatedParent });
            border.SetBinding(Border.BorderBrushProperty, new System.Windows.Data.Binding("BorderBrush") { RelativeSource = System.Windows.Data.RelativeSource.TemplatedParent });
            border.SetBinding(Border.BorderThicknessProperty, new System.Windows.Data.Binding("BorderThickness") { RelativeSource = System.Windows.Data.RelativeSource.TemplatedParent });
            border.SetBinding(Border.PaddingProperty, new System.Windows.Data.Binding("Padding") { RelativeSource = System.Windows.Data.RelativeSource.TemplatedParent });

            FrameworkElementFactory presenter = new FrameworkElementFactory(typeof(ContentPresenter));
            presenter.SetBinding(ContentPresenter.HorizontalAlignmentProperty, new System.Windows.Data.Binding("HorizontalContentAlignment") { RelativeSource = System.Windows.Data.RelativeSource.TemplatedParent });
            presenter.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(presenter);
            tpl.VisualTree = border;
            btn.Template = tpl;
        }

        private static Button MakeStyledButton(string text, bool primary)
        {
            Button btn = new Button();
            btn.Content = text;
            btn.Height = primary ? 36 : 32;
            btn.Padding = new Thickness(primary ? 16 : 12, 0, primary ? 16 : 12, 0);
            btn.HorizontalContentAlignment = System.Windows.HorizontalAlignment.Center;
            btn.Cursor = System.Windows.Input.Cursors.Hand;
            btn.FontSize = 12.5;
            btn.FontWeight = primary ? FontWeights.SemiBold : FontWeights.Medium;
            btn.BorderThickness = new Thickness(primary ? 0 : 1);
            if (primary)
            {
                btn.SetResourceReference(Button.BackgroundProperty, "Theme.Primary");
                btn.Foreground = System.Windows.Media.Brushes.White;
            }
            else
            {
                btn.SetResourceReference(Button.BackgroundProperty, "Theme.CtrlBg");
                btn.SetResourceReference(Button.ForegroundProperty, "Theme.CtrlInk");
                btn.SetResourceReference(Button.BorderBrushProperty, "Theme.Border");
            }
            ApplyFlatButtonTemplate(btn, 9);
            btn.MouseEnter += delegate
            {
                btn.Background = primary ? ThemeManager.Current.PrimaryHover : ThemeManager.Current.CtrlHover;
            };
            btn.MouseLeave += delegate
            {
                btn.SetResourceReference(Button.BackgroundProperty, primary ? "Theme.Primary" : "Theme.CtrlBg");
            };
            return btn;
        }

        private void OnWindowKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                e.Handled = true;
                if (_promptEditorPanel.Visibility == Visibility.Visible)
                {
                    _promptEditorPanel.Visibility = Visibility.Collapsed;
                    return;
                }
                if (_promptsContainer.Visibility == Visibility.Visible)
                {
                    SetPromptsDrawerVisible(false);
                    return;
                }
                CancelAndRestoreFocus();
            }
            else if (e.Key == Key.Enter && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
            {
                e.Handled = true;
                if (_promptEditorPanel.Visibility == Visibility.Visible)
                {
                    SaveEditingPromptAsync();
                    return;
                }
                bool pasteOnly = (Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift;
                ConfirmAndWriteBack(pasteOnly);
            }
        }

        public void OpenSession(IntPtr targetHwnd, string processName, bool isTerminal, string capturedDraft)
        {
            OpenSession(targetHwnd, processName, isTerminal, capturedDraft, false, InputBridge.ShouldUseCtrlShiftPaste(processName, false));
        }

        public void OpenPromptForEdit(IntPtr targetHwnd, string processName, bool isTerminal, SavedPromptDto existing)
        {
            OpenPromptForEdit(targetHwnd, processName, isTerminal, existing, InputBridge.ShouldUseCtrlShiftPaste(processName, false));
        }

        public void OpenPromptForEdit(IntPtr targetHwnd, string processName, bool isTerminal, SavedPromptDto existing, bool useCtrlShiftPaste)
        {
            OpenSession(targetHwnd, processName, isTerminal, "", true, useCtrlShiftPaste);
            if (existing != null)
            {
                OpenPromptEditor(existing, "");
            }
        }

        public void OpenSession(IntPtr targetHwnd, string processName, bool isTerminal, string capturedDraft, bool openPromptsDrawer)
        {
            OpenSession(targetHwnd, processName, isTerminal, capturedDraft, openPromptsDrawer, InputBridge.ShouldUseCtrlShiftPaste(processName, false));
        }

        public void OpenSession(IntPtr targetHwnd, string processName, bool isTerminal, string capturedDraft, bool openPromptsDrawer, bool useCtrlShiftPaste)
        {
            _optRunSeq++;
            _targetHwnd = targetHwnd;
            _targetProcess = processName ?? "";
            _isTerminal = isTerminal;
            _useCtrlShiftPaste = useCtrlShiftPaste;
            _capturedDraftLength = string.IsNullOrEmpty(capturedDraft) ? 0 : capturedDraft.Length;
            _capturedDraftLines = InputBridge.CountDraftLines(capturedDraft);
            _capturedDraftWords = string.IsNullOrWhiteSpace(capturedDraft) ? 12 : InputBridge.EstimateClearWordCount(capturedDraft);

            if (string.IsNullOrEmpty(_targetProcess))
            {
                _targetBadge.Text = "独立预览";
            }
            else
            {
                _targetBadge.Text = isTerminal ? (_targetProcess + " · 终端 CLI") : _targetProcess;
            }

            _rawBox.Text = capturedDraft ?? "";
            _optBox.Text = "";
            _summaryText.Text = "";
            _summaryCard.Visibility = Visibility.Collapsed;
            _questionsPanel.Visibility = Visibility.Collapsed;
            _promptSearchBox.Text = "";
            SetPromptsDrawerVisible(openPromptsDrawer);

            Show();
            Activate();

            if (openPromptsDrawer)
            {
                _rawContainer.Visibility = Visibility.Collapsed;
                SetStatus("常用提示词库", "muted");
                _promptSearchBox.Focus();
            }
            else if (string.IsNullOrWhiteSpace(_rawBox.Text))
            {
                _rawContainer.Visibility = Visibility.Visible;
                SetStatus(isTerminal ? "终端模式" : "待输入", "muted");
                _rawBox.Focus();
            }
            else
            {
                _rawContainer.Visibility = Visibility.Collapsed;
                RunOptimizationAsync();
            }
        }

        private void RunOptimizationAsync()
        {
            string raw = (_rawBox.Text ?? "").Trim();
            if (string.IsNullOrEmpty(raw))
            {
                _rawContainer.Visibility = Visibility.Visible;
                SetStatus("请输入内容", "warn");
                _rawBox.Focus();
                return;
            }

            int runId = ++_optRunSeq;
            string mode = _selectedMode;
            string model = !string.IsNullOrEmpty(_selectedModel) ? _selectedModel : InputBridge.DefaultModelId;
            string appName = _targetProcess;

            _optBox.Text = "";
            _summaryCard.Visibility = Visibility.Collapsed;
            _questionsPanel.Visibility = Visibility.Collapsed;
            SetStatus("流式整理中...", "busy");
            _rerunBtn.IsEnabled = false;
            _pasteOnlyBtn.IsEnabled = false;
            _confirmBtn.IsEnabled = false;

            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    int lastUiPushTick = 0;
                    OptimizeResultDto res = BackendClient.OptimizeStream(
                        raw,
                        mode,
                        model,
                        appName,
                        delegate(string liveText)
                        {
                            int now = Environment.TickCount;
                            if (now - lastUiPushTick < 45) return;
                            lastUiPushTick = now;
                            string snapText = liveText ?? "";
                            Dispatcher.BeginInvoke(new Action(delegate
                            {
                                if (runId != _optRunSeq) return;
                                _optBox.Text = snapText;
                                _optBox.CaretIndex = _optBox.Text.Length;
                            }));
                        }
                    );

                    Dispatcher.BeginInvoke(new Action(delegate
                    {
                        if (runId != _optRunSeq) return;
                        _optBox.Text = res.optimizedPrompt ?? "";
                        List<string> lines = new List<string>();
                        foreach (string s in res.summary) lines.Add("• " + s);
                        if (res.matchedNudges != null && res.matchedNudges.Count > 0)
                        {
                            lines.Add("• 场景约束: " + string.Join("、", res.matchedNudges.ToArray()));
                        }
                        _summaryText.Text = string.Join("\n", lines.ToArray());
                        _summaryCard.Visibility = lines.Count > 0 ? Visibility.Visible : Visibility.Collapsed;

                        if (res.openQuestions != null && res.openQuestions.Count > 0)
                        {
                            List<string> qLines = new List<string>();
                            qLines.Add("待确认（可在上方编辑框直接补充）：");
                            foreach (string q in res.openQuestions) qLines.Add("  • " + q);
                            _questionsText.Text = string.Join("\n", qLines.ToArray());
                            _questionsPanel.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            _questionsPanel.Visibility = Visibility.Collapsed;
                        }

                        SetStatus(string.Format("{0:0.0}s · {1}", res.latencyMs / 1000.0, res.model), "ok");
                        _rerunBtn.IsEnabled = true;
                        _pasteOnlyBtn.IsEnabled = true;
                        _confirmBtn.IsEnabled = true;
                        _optBox.Focus();
                        _optBox.CaretIndex = _optBox.Text.Length;
                    }));
                }
                catch (Exception ex)
                {
                    Dispatcher.BeginInvoke(new Action(delegate
                    {
                        if (runId != _optRunSeq) return;
                        SetStatus("失败: " + ex.Message, "err");
                        _rawContainer.Visibility = Visibility.Visible;
                        _rerunBtn.IsEnabled = true;
                        _pasteOnlyBtn.IsEnabled = true;
                        _confirmBtn.IsEnabled = true;
                    }));
                }
            });
        }

        private void ConfirmAndWriteBack(bool pasteOnly)
        {
            string finalText = (_optBox.Text ?? "").Trim();
            if (string.IsNullOrEmpty(finalText))
            {
                Hide();
                return;
            }

            IntPtr hwnd = _targetHwnd;
            bool isTerm = _isTerminal;
            bool useCtrlShiftPaste = _useCtrlShiftPaste;
            string rawSnapshot = _rawBox.Text ?? "";
            int clearHint = Math.Max(_capturedDraftLength, rawSnapshot.Length);
            int draftLines = Math.Max(_capturedDraftLines, InputBridge.CountDraftLines(rawSnapshot));
            int draftWords = Math.Max(_capturedDraftWords, string.IsNullOrWhiteSpace(rawSnapshot) ? 12 : InputBridge.EstimateClearWordCount(rawSnapshot));
            string targetLabel = string.IsNullOrEmpty(_targetProcess) ? "目标窗口" : _targetProcess;

            // 1. Copy onto clipboard immediately on STA UI thread (zero-loss fallback)
            InputBridge.SetClipboardTextOnSta(finalText);
            OptimizerApp.SuppressTracker(isTerm ? 1600 : 900);

            // 2. Transfer foreground directly to targetHwnd BEFORE Hide() while this process still owns
            //    Windows foreground permission — prevents Windows from activating another open app in Z-order!
            if (hwnd != IntPtr.Zero)
            {
                Win32.ForceForegroundWindow(hwnd);
            }
            Hide();

            if (hwnd == IntPtr.Zero) return;

            // 3. Verify foreground and inject keystrokes off the UI thread so WPF never freezes
            ThreadPool.QueueUserWorkItem(delegate
            {
                bool ok = InputBridge.WriteBackPreparedClipboard(
                    hwnd,
                    isTerm,
                    pasteOnly,
                    clearHint,
                    draftLines,
                    draftWords,
                    useCtrlShiftPaste
                );
                if (!ok && WriteBackFallbackNotice != null)
                {
                    Dispatcher.BeginInvoke(new Action(delegate
                    {
                        WriteBackFallbackNotice("未能切回 " + targetLabel + "，优化结果已保存在剪贴板，可切回窗口按 " + (useCtrlShiftPaste ? "Ctrl+Shift+V" : "Ctrl+V") + " 粘贴。");
                    }));
                }
            });
        }

        private void CancelAndRestoreFocus()
        {
            IntPtr hwnd = _targetHwnd;
            OptimizerApp.SuppressTracker(400);
            if (hwnd != IntPtr.Zero)
            {
                Win32.ForceForegroundWindow(hwnd);
            }
            Hide();
        }
    }

    internal sealed class OptimizerApp : Application
    {
        private readonly string _projectRoot;
        private FloatingButtonWindow _floatingBtn;
        private QuickPromptsPopupWindow _quickPromptsWin;
        private PreviewWindow _previewWin;
        private DispatcherTimer _hoverCloseTimer;
        private Forms.NotifyIcon _trayIcon;
        private HwndSource _hotkeySink;
        private volatile bool _running = true;
        private volatile bool _floatingEnabled = true;
        private volatile bool _allAppsMode = false;
        private readonly uint _selfPid;
        private IntPtr _lastTargetHwnd = IntPtr.Zero;
        private string _lastTargetProcess = "";
        private bool _lastTargetIsTerminal = false;
        private IntPtr _hoverTargetHwnd = IntPtr.Zero;
        private string _hoverTargetProcess = "";
        private bool _hoverTargetIsTerminal = false;
        private bool _hoverTargetUseCtrlShiftPaste = false;
        private static volatile int _suppressTrackerUntilTick = 0;
        private IntPtr _cachedUiaHwnd = IntPtr.Zero;
        private Win32.RECT _cachedUiaWinRect;
        private double _cachedPhysX = 0;
        private double _cachedPhysY = 0;
        private bool _cachedHasInputRect = false;
        private int _lastUiaRectProbeTick = 0;

        public static void SuppressTracker(int durationMs)
        {
            _suppressTrackerUntilTick = Environment.TickCount + durationMs;
        }

        private List<SavedPromptDto> _cachedQuickPrompts = new List<SavedPromptDto>();
        private bool _quickPromptsLoaded = false;

        public OptimizerApp(string projectRoot)
        {
            _projectRoot = projectRoot;
            _selfPid = (uint)Process.GetCurrentProcess().Id;
            ShutdownMode = ShutdownMode.OnExplicitShutdown;
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Populate initial blue-white Theme resources BEFORE constructing any WPF windows
            ThemeManager.ApplyTheme(ThemeManager.InitialThemeId, false);

            DispatcherUnhandledException += delegate(object s, DispatcherUnhandledExceptionEventArgs args)
            {
                try
                {
                    string dataDir = Path.Combine(_projectRoot, "data");
                    Directory.CreateDirectory(dataDir);
                    File.AppendAllText(
                        Path.Combine(dataDir, "widget-error.log"),
                        string.Format("[{0}] UI exception: {1}\r\n", DateTime.Now.ToString("s"), args.Exception),
                        Encoding.UTF8
                    );
                }
                catch { }
                args.Handled = true;
            };

            ThreadPool.QueueUserWorkItem(delegate
            {
                BackendClient.EnsureServerStarted(_projectRoot);
                BackendClient.SyncSettingsIntoBridge();
                try
                {
                    List<SavedPromptDto> list = BackendClient.ListPrompts("");
                    Dispatcher.BeginInvoke(new Action(delegate
                    {
                        _cachedQuickPrompts = list ?? new List<SavedPromptDto>();
                        _quickPromptsLoaded = true;
                    }));
                }
                catch { }
            });

            _hoverCloseTimer = new DispatcherTimer();
            _hoverCloseTimer.Interval = TimeSpan.FromMilliseconds(260);
            _hoverCloseTimer.Tick += delegate
            {
                _hoverCloseTimer.Stop();
                if (!_floatingBtn.IsMouseOver && !_quickPromptsWin.IsMouseOver)
                {
                    HideQuickPromptsNow();
                }
            };

            _floatingBtn = new FloatingButtonWindow();
            _floatingBtn.OptimizeClicked += TriggerOptimizationFromTarget;
            _floatingBtn.HoverMenuRequested += ShowQuickPromptsForFloatingButton;
            _floatingBtn.HoverMenuLeaveStarted += ScheduleQuickMenuClose;
            _floatingBtn.HoverMenuForceClose += HideQuickPromptsNow;

            _quickPromptsWin = new QuickPromptsPopupWindow();
            _quickPromptsWin.MouseEnteredMenu += delegate { _hoverCloseTimer.Stop(); };
            _quickPromptsWin.MouseLeftMenu += ScheduleQuickMenuClose;
            _quickPromptsWin.PromptSelected += OnQuickPromptSelected;
            _quickPromptsWin.PromptEditRequested += delegate(SavedPromptDto item)
            {
                HideQuickPromptsNow();
                _floatingBtn.Hide();
                _previewWin.OpenPromptForEdit(_hoverTargetHwnd, _hoverTargetProcess, _hoverTargetIsTerminal, item, _hoverTargetUseCtrlShiftPaste);
            };
            _quickPromptsWin.ManageRequested += delegate
            {
                HideQuickPromptsNow();
                _floatingBtn.Hide();
                _previewWin.OpenSession(_hoverTargetHwnd, _hoverTargetProcess, _hoverTargetIsTerminal, "", true, _hoverTargetUseCtrlShiftPaste);
            };

            _previewWin = new PreviewWindow();
            _previewWin.PromptsUpdated += delegate(List<SavedPromptDto> list)
            {
                _cachedQuickPrompts = list ?? new List<SavedPromptDto>();
                _quickPromptsLoaded = true;
            };
            _previewWin.WriteBackFallbackNotice += delegate(string msg)
            {
                try
                {
                    if (_trayIcon != null && !string.IsNullOrEmpty(msg))
                    {
                        _trayIcon.ShowBalloonTip(2500, "提示词整理", msg, Forms.ToolTipIcon.Info);
                    }
                }
                catch { }
            };

            SetupTrayIcon();
            SetupGlobalHotkey();
            StartUiaTrackerThread();
        }

        private void ScheduleQuickMenuClose()
        {
            if (!_quickPromptsWin.IsVisible) return;
            _hoverCloseTimer.Stop();
            _hoverCloseTimer.Start();
        }

        private void HideQuickPromptsNow()
        {
            if (_hoverCloseTimer != null) _hoverCloseTimer.Stop();
            if (_quickPromptsWin != null && _quickPromptsWin.IsVisible)
            {
                _quickPromptsWin.Hide();
            }
            if (_floatingBtn != null)
            {
                _floatingBtn.IsQuickMenuOpen = false;
            }
        }

        private void ResolveLiveTarget(ref IntPtr targetHwnd, ref string processName, ref bool isTerminal)
        {
            // FloatingButtonWindow & QuickPromptsPopupWindow are WS_EX_NOACTIVATE, so GetForegroundWindow()
            // at the exact instant of click/hover is ALWAYS the live window the user is actively using
            // (eliminates stale 380ms polling lag when switching between e.g. DeepSeek Harness and Codex).
            IntPtr liveFg = Win32.GetRootWindow(Win32.GetForegroundWindow());
            if (liveFg != IntPtr.Zero && !Win32.IsIconic(liveFg) && Win32.IsWindowVisible(liveFg))
            {
                uint pid;
                Win32.GetWindowThreadProcessId(liveFg, out pid);
                if (pid != 0 && pid != _selfPid)
                {
                    string liveProc = ResolveProcessNameByPid(pid);
                    if (!string.IsNullOrEmpty(liveProc) &&
                        !string.Equals(liveProc, "explorer", StringComparison.OrdinalIgnoreCase))
                    {
                        targetHwnd = liveFg;
                        processName = liveProc;
                        isTerminal = InputBridge.IsTerminalApp(liveProc);
                        _lastTargetHwnd = liveFg;
                        _lastTargetProcess = liveProc;
                        _lastTargetIsTerminal = isTerminal;
                        return;
                    }
                }
            }

            if (targetHwnd != IntPtr.Zero)
            {
                targetHwnd = Win32.GetRootWindow(targetHwnd);
                if (string.IsNullOrEmpty(processName))
                {
                    processName = ResolveProcessName(targetHwnd);
                    isTerminal = InputBridge.IsTerminalApp(processName);
                }
            }
        }

        private void ShowQuickPromptsForFloatingButton(IntPtr targetHwnd, string processName, bool isTerminal)
        {
            if (_previewWin.IsVisible || !_floatingBtn.IsVisible) return;
            _hoverCloseTimer.Stop();
            ResolveLiveTarget(ref targetHwnd, ref processName, ref isTerminal);
            bool hoverIntegratedTerm = false;
            if (!isTerminal)
            {
                InputBridge.TryReadFocusedValueSafe(out hoverIntegratedTerm);
            }
            _hoverTargetHwnd = targetHwnd != IntPtr.Zero ? targetHwnd : _lastTargetHwnd;
            _hoverTargetProcess = !string.IsNullOrEmpty(processName) ? processName : _lastTargetProcess;
            _hoverTargetIsTerminal = targetHwnd != IntPtr.Zero ? (isTerminal || hoverIntegratedTerm) : _lastTargetIsTerminal;
            _hoverTargetUseCtrlShiftPaste = InputBridge.ShouldUseCtrlShiftPaste(_hoverTargetProcess, hoverIntegratedTerm);

            _quickPromptsWin.RenderPrompts(_cachedQuickPrompts, !_quickPromptsLoaded);
            double w = _floatingBtn.ActualWidth > 10 ? _floatingBtn.ActualWidth : 80;
            double h = _floatingBtn.ActualHeight > 10 ? _floatingBtn.ActualHeight : 64;
            _quickPromptsWin.ShowNearPill(_floatingBtn.Left, _floatingBtn.Top, w, h);
            _floatingBtn.IsQuickMenuOpen = true;

            // Silently refresh from local server so edits from Web UI or Antigravity side pane sync immediately
            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    List<SavedPromptDto> fresh = BackendClient.ListPrompts("");
                    Dispatcher.BeginInvoke(new Action(delegate
                    {
                        _cachedQuickPrompts = fresh ?? new List<SavedPromptDto>();
                        _quickPromptsLoaded = true;
                        if (_quickPromptsWin.IsVisible && _floatingBtn.IsVisible && !_previewWin.IsVisible)
                        {
                            _quickPromptsWin.RenderPrompts(_cachedQuickPrompts, false);
                            double pw = _floatingBtn.ActualWidth > 10 ? _floatingBtn.ActualWidth : 80;
                            double ph = _floatingBtn.ActualHeight > 10 ? _floatingBtn.ActualHeight : 64;
                            _quickPromptsWin.ShowNearPill(_floatingBtn.Left, _floatingBtn.Top, pw, ph);
                        }
                    }));
                }
                catch { }
            });
        }

        private void OnQuickPromptSelected(SavedPromptDto item)
        {
            HideQuickPromptsNow();
            if (item == null || string.IsNullOrWhiteSpace(item.content)) return;

            IntPtr hwnd = _hoverTargetHwnd != IntPtr.Zero ? _hoverTargetHwnd : _lastTargetHwnd;
            string proc = !string.IsNullOrEmpty(_hoverTargetProcess) ? _hoverTargetProcess : _lastTargetProcess;
            bool isTerm = _hoverTargetHwnd != IntPtr.Zero ? _hoverTargetIsTerminal : _lastTargetIsTerminal;
            bool useCtrlShiftPaste = _hoverTargetHwnd != IntPtr.Zero
                ? _hoverTargetUseCtrlShiftPaste
                : InputBridge.ShouldUseCtrlShiftPaste(proc, false);
            ResolveLiveTarget(ref hwnd, ref proc, ref isTerm);
            if (!useCtrlShiftPaste)
            {
                useCtrlShiftPaste = InputBridge.ShouldUseCtrlShiftPaste(proc, false);
            }

            string content = item.content;
            string id = item.id;

            InputBridge.SetClipboardTextOnSta(content);
            SuppressTracker(650);
            if (hwnd != IntPtr.Zero)
            {
                Win32.ForceForegroundWindow(hwnd);
            }

            ThreadPool.QueueUserWorkItem(delegate
            {
                InputBridge.InsertPreparedClipboardIntoTarget(hwnd, useCtrlShiftPaste);
                BackendClient.RecordPromptUse(id);
            });
        }

        private void TriggerOptimizationFromTarget(IntPtr targetHwnd, string processName, bool isTerminal)
        {
            ResolveLiveTarget(ref targetHwnd, ref processName, ref isTerminal);

            _floatingBtn.CancelPendingHover();
            HideQuickPromptsNow();
            SuppressTracker(650);

            // Read UIA ValuePattern & detect integrated terminal (xterm-helper-textarea) BEFORE hiding floating button
            string preCapturedUia = "";
            bool isIntegratedTerm = false;
            if (!isTerminal)
            {
                preCapturedUia = InputBridge.TryReadFocusedValueSafe(out isIntegratedTerm);
            }
            bool isCliMode = isTerminal || isIntegratedTerm;
            bool useCtrlShiftPaste = InputBridge.ShouldUseCtrlShiftPaste(processName, isIntegratedTerm);
            _floatingBtn.Hide();

            string draft = InputBridge.CaptureDraftFromTarget(targetHwnd, isCliMode, preCapturedUia, true);
            _previewWin.OpenSession(targetHwnd, processName, isCliMode, draft, false, useCtrlShiftPaste);
        }

        private void SetupTrayIcon()
        {
            _trayIcon = new Forms.NotifyIcon();
            _trayIcon.Text = "提示词整理 (Alt+O)";
            try { _trayIcon.Icon = BrandVisuals.CreateTrayIcon(); } catch { _trayIcon.Icon = SystemIcons.Application; }
            _trayIcon.Visible = true;

            Forms.ContextMenuStrip menu = new Forms.ContextMenuStrip();

            Forms.ToolStripMenuItem openNowItem = new Forms.ToolStripMenuItem("整理当前输入框 (Alt+O)");
            openNowItem.Click += delegate
            {
                Dispatcher.BeginInvoke(new Action(delegate
                {
                    IntPtr fg = Win32.GetForegroundWindow();
                    string proc = ResolveProcessName(fg);
                    if (string.IsNullOrEmpty(proc) || string.Equals(proc, "explorer", StringComparison.OrdinalIgnoreCase))
                    {
                        fg = _lastTargetHwnd;
                        proc = _lastTargetProcess;
                    }
                    TriggerOptimizationFromTarget(fg, proc, InputBridge.IsTerminalApp(proc));
                }));
            };
            menu.Items.Add(openNowItem);

            Forms.ToolStripMenuItem openPromptsItem = new Forms.ToolStripMenuItem("我的常用提示词库");
            openPromptsItem.Click += delegate
            {
                Dispatcher.BeginInvoke(new Action(delegate
                {
                    HideQuickPromptsNow();
                    _floatingBtn.Hide();
                    _previewWin.OpenSession(_lastTargetHwnd, _lastTargetProcess, _lastTargetIsTerminal, "", true);
                }));
            };
            menu.Items.Add(openPromptsItem);

            // Submenu: switch between the 6 curated blue-white themes anytime
            Forms.ToolStripMenuItem themeMenu = new Forms.ToolStripMenuItem("切换蓝白风格");
            Dictionary<string, Forms.ToolStripMenuItem> trayThemeItems = new Dictionary<string, Forms.ToolStripMenuItem>();
            foreach (ThemeSpec tSpec in ThemeManager.Themes)
            {
                ThemeSpec captured = tSpec;
                Forms.ToolStripMenuItem sub = new Forms.ToolStripMenuItem(captured.Code + " " + captured.Name);
                sub.Checked = string.Equals(captured.Id, ThemeManager.Current.Id, StringComparison.OrdinalIgnoreCase);
                sub.Click += delegate
                {
                    Dispatcher.BeginInvoke(new Action(delegate
                    {
                        ThemeManager.ApplyTheme(captured.Id, true);
                    }));
                };
                trayThemeItems[captured.Id] = sub;
                themeMenu.DropDownItems.Add(sub);
            }
            ThemeManager.ThemeChanged += delegate(ThemeSpec activeSpec)
            {
                foreach (KeyValuePair<string, Forms.ToolStripMenuItem> kv in trayThemeItems)
                {
                    kv.Value.Checked = (activeSpec != null && kv.Key == activeSpec.Id);
                }
            };
            menu.Items.Add(themeMenu);

            Forms.ToolStripMenuItem toggleFloatItem = new Forms.ToolStripMenuItem("显示输入框旁「大肥鱼」桌宠");
            toggleFloatItem.Checked = true;
            toggleFloatItem.CheckOnClick = true;
            toggleFloatItem.CheckedChanged += delegate
            {
                _floatingEnabled = toggleFloatItem.Checked;
                if (!_floatingEnabled)
                {
                    Dispatcher.BeginInvoke(new Action(delegate
                    {
                        HideQuickPromptsNow();
                        _floatingBtn.Hide();
                    }));
                }
            };
            menu.Items.Add(toggleFloatItem);

            Forms.ToolStripMenuItem scopeItem = new Forms.ToolStripMenuItem("在所有应用窗口显示（默认 AI 工具与 AI 网页）");
            scopeItem.Checked = false;
            scopeItem.CheckOnClick = true;
            scopeItem.CheckedChanged += delegate { _allAppsMode = scopeItem.Checked; };
            menu.Items.Add(scopeItem);

            Forms.ToolStripMenuItem autoStartItem = new Forms.ToolStripMenuItem("Windows 开机自动启动");
            autoStartItem.Checked = StartupHelper.IsEnabled();
            autoStartItem.CheckOnClick = true;
            autoStartItem.CheckedChanged += delegate
            {
                try
                {
                    autoStartItem.Checked = StartupHelper.SetEnabled(autoStartItem.Checked, _projectRoot);
                }
                catch { }
            };
            menu.Items.Add(autoStartItem);

            menu.Items.Add(new Forms.ToolStripSeparator());

            Forms.ToolStripMenuItem webConsoleItem = new Forms.ToolStripMenuItem("打开 Web 配置与历史草稿台");
            webConsoleItem.Click += delegate
            {
                try { Process.Start(BackendClient.BaseUrl); } catch { }
            };
            menu.Items.Add(webConsoleItem);

            Forms.ToolStripMenuItem quitItem = new Forms.ToolStripMenuItem("退出提示词优化器");
            quitItem.Click += delegate { CleanShutdown(); };
            menu.Items.Add(quitItem);

            _trayIcon.ContextMenuStrip = menu;
            _trayIcon.DoubleClick += delegate
            {
                Dispatcher.BeginInvoke(new Action(delegate
                {
                    _previewWin.OpenSession(IntPtr.Zero, "", false, "");
                }));
            };
        }

        private void SetupGlobalHotkey()
        {
            HwndSourceParameters p = new HwndSourceParameters("PromptOptHotkeySink");
            p.Width = 0;
            p.Height = 0;
            p.WindowStyle = 0;
            _hotkeySink = new HwndSource(p);
            _hotkeySink.AddHook(HotkeyWndProc);
            Win32.RegisterHotKey(_hotkeySink.Handle, 9001, Win32.MOD_ALT, Win32.VK_O);
        }

        private IntPtr HotkeyWndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == Win32.WM_HOTKEY && wParam.ToInt32() == 9001)
            {
                handled = true;
                IntPtr fg = Win32.GetForegroundWindow();
                uint pid;
                Win32.GetWindowThreadProcessId(fg, out pid);
                if (pid == _selfPid) return IntPtr.Zero;

                string proc = ResolveProcessName(fg);
                TriggerOptimizationFromTarget(fg, proc, InputBridge.IsTerminalApp(proc));
            }
            return IntPtr.Zero;
        }

        private void StartUiaTrackerThread()
        {
            Thread worker = new Thread(delegate()
            {
                while (_running)
                {
                    Thread.Sleep(160);
                    if (!_floatingEnabled) continue;
                    if (Environment.TickCount - _suppressTrackerUntilTick < 0) continue;

                    FocusSnapshot snap = ProbeForegroundInput();
                    Dispatcher.BeginInvoke(new Action(delegate
                    {
                        if (_previewWin.IsVisible || !_floatingEnabled)
                        {
                            HideQuickPromptsNow();
                            if (_floatingBtn.IsVisible) _floatingBtn.Hide();
                            return;
                        }
                        if (Environment.TickCount - _suppressTrackerUntilTick < 0) return;
                        _floatingBtn.UpdateAnchor(snap);
                    }));
                }
            });
            worker.IsBackground = true;
            worker.SetApartmentState(ApartmentState.MTA);
            worker.Start();
        }

        [HandleProcessCorruptedStateExceptions]
        [SecurityCritical]
        private FocusSnapshot ProbeForegroundInput()
        {
            FocusSnapshot snap = new FocusSnapshot();
            try
            {
                IntPtr fg = Win32.GetRootWindow(Win32.GetForegroundWindow());
                if (fg == IntPtr.Zero || Win32.IsIconic(fg) || !Win32.IsWindowVisible(fg))
                {
                    return snap;
                }

                uint pid;
                Win32.GetWindowThreadProcessId(fg, out pid);
                if (pid == 0 || pid == _selfPid)
                {
                    return snap;
                }

                string procName = ResolveProcessNameByPid(pid);
                if (string.IsNullOrEmpty(procName)) return snap;
                if (string.Equals(procName, "explorer", StringComparison.OrdinalIgnoreCase)) return snap;

                string winTitle = Win32.ReadWindowTitle(fg);
                if (!_allAppsMode && !InputBridge.MatchesAiTarget(procName, winTitle))
                {
                    return snap;
                }

                Win32.RECT winRect;
                if (!Win32.GetWindowRect(fg, out winRect)) return snap;
                int winW = winRect.Right - winRect.Left;
                int winH = winRect.Bottom - winRect.Top;
                if (winW < 260 || winH < 160) return snap;

                snap.ShouldShow = true;
                snap.TargetHwnd = fg;
                snap.ProcessName = procName;
                snap.WindowTitle = winTitle;
                snap.IsTerminal = InputBridge.IsTerminalApp(procName);

                _lastTargetHwnd = fg;
                _lastTargetProcess = procName;
                _lastTargetIsTerminal = snap.IsTerminal;

                snap.PhysX = winRect.Right - 118;
                snap.PhysY = winRect.Bottom - 118;

                if (!snap.IsTerminal)
                {
                    int nowTick = Environment.TickCount;
                    bool sameWindowGeom = (fg == _cachedUiaHwnd &&
                        winRect.Left == _cachedUiaWinRect.Left &&
                        winRect.Top == _cachedUiaWinRect.Top &&
                        winRect.Right == _cachedUiaWinRect.Right &&
                        winRect.Bottom == _cachedUiaWinRect.Bottom);

                    // Throttle cross-process UIA FocusedElement queries to once per ~900ms when window hasn't changed
                    if (sameWindowGeom && (nowTick - _lastUiaRectProbeTick) >= 0 && (nowTick - _lastUiaRectProbeTick) < 900)
                    {
                        if (_cachedHasInputRect)
                        {
                            snap.PhysX = _cachedPhysX;
                            snap.PhysY = _cachedPhysY;
                            snap.AnchoredByInputRect = true;
                        }
                        return snap;
                    }

                    _cachedUiaHwnd = fg;
                    _cachedUiaWinRect = winRect;
                    _lastUiaRectProbeTick = nowTick;
                    _cachedHasInputRect = false;

                    try
                    {
                        AutomationElement focused = AutomationElement.FocusedElement;
                        if (focused != null)
                        {
                            ControlType ct = focused.Current.ControlType;
                            bool likelyEditable = (ct == ControlType.Edit || ct == ControlType.Document || ct == ControlType.Custom);
                            if (likelyEditable)
                            {
                                Rect r = focused.Current.BoundingRectangle;
                                if (!r.IsEmpty && r.Width > 80 && r.Height > 18 && r.Height < winH * 0.55 &&
                                    r.Left >= winRect.Left - 10 && r.Right <= winRect.Right + 10)
                                {
                                    snap.PhysX = r.Right - 104;
                                    snap.PhysY = r.Top - 68;
                                    if (snap.PhysY < winRect.Top + 36)
                                    {
                                        snap.PhysY = r.Bottom - 64;
                                    }
                                    snap.AnchoredByInputRect = true;
                                    _cachedPhysX = snap.PhysX;
                                    _cachedPhysY = snap.PhysY;
                                    _cachedHasInputRect = true;
                                }
                            }
                        }
                    }
                    catch { }
                }
            }
            catch
            {
                snap.ShouldShow = false;
            }
            return snap;
        }

        private static string ResolveProcessName(IntPtr hwnd)
        {
            uint pid;
            Win32.GetWindowThreadProcessId(hwnd, out pid);
            return ResolveProcessNameByPid(pid);
        }

        private static string ResolveProcessNameByPid(uint pid)
        {
            if (pid == 0) return "";
            try
            {
                using (Process p = Process.GetProcessById((int)pid))
                {
                    return p.ProcessName ?? "";
                }
            }
            catch
            {
                return "";
            }
        }

        private void CleanShutdown()
        {
            _running = false;
            HideQuickPromptsNow();
            if (_hotkeySink != null)
            {
                Win32.UnregisterHotKey(_hotkeySink.Handle, 9001);
                _hotkeySink.Dispose();
            }
            if (_trayIcon != null)
            {
                _trayIcon.Visible = false;
                _trayIcon.Dispose();
            }
            Shutdown(0);
        }
    }

    internal static class Program
    {
        private static string ResolveProjectRoot(string[] args)
        {
            if (args != null)
            {
                for (int i = 0; i < args.Length - 1; i++)
                {
                    if (args[i] == "--project-root" && !string.IsNullOrWhiteSpace(args[i + 1]))
                    {
                        return Path.GetFullPath(args[i + 1]);
                    }
                }
            }

            string envRoot = Environment.GetEnvironmentVariable("PROMPT_OPTIMIZER_ROOT");
            if (!string.IsNullOrWhiteSpace(envRoot) && Directory.Exists(envRoot))
            {
                return Path.GetFullPath(envRoot);
            }

            string exeDir = AppDomain.CurrentDomain.BaseDirectory;
            string siblingRoot = Path.GetFullPath(Path.Combine(exeDir, ".."));
            if (File.Exists(Path.Combine(siblingRoot, "src", "server", "server.js")))
            {
                return siblingRoot;
            }

            string rootHint = Path.Combine(exeDir, "root.txt");
            if (File.Exists(rootHint))
            {
                string hinted = File.ReadAllText(rootHint, Encoding.UTF8).Trim();
                if (!string.IsNullOrWhiteSpace(hinted) && Directory.Exists(hinted))
                {
                    return hinted;
                }
            }

            string localRootHint = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "PromptOptimizer",
                "root.txt"
            );
            if (File.Exists(localRootHint))
            {
                string hinted = File.ReadAllText(localRootHint, Encoding.UTF8).Trim();
                if (!string.IsNullOrWhiteSpace(hinted) && Directory.Exists(hinted))
                {
                    return hinted;
                }
            }

            return siblingRoot;
        }

        [STAThread]
        public static int Main(string[] args)
        {
            string projectRoot = ResolveProjectRoot(args);

            try
            {
                try { Win32.SetProcessDPIAware(); } catch { }

                if (args != null && args.Length > 0 && args[0] == "--test-bridge")
                {
                    List<string> failures = new List<string>();
                    if (!InputBridge.LooksLikePageUrl("vscode-file://vscode-app/d:/123/CodeBuddy%20CN/resources/app/out/vs/code/electron-browser/workbench/workbench.html"))
                        failures.Add("Expected vscode-file:// URL to be rejected");
                    if (!InputBridge.LooksLikePageUrl("file:///D:/123/WorkBuddy/index.html"))
                        failures.Add("Expected file:// URL to be rejected");
                    if (!InputBridge.LooksLikePageUrl("https://chatgpt.com/c/123"))
                        failures.Add("Expected https:// URL to be rejected");
                    if (!InputBridge.LooksLikePageUrl("chrome://settings"))
                        failures.Add("Expected chrome:// URL to be rejected");
                    if (!InputBridge.LooksLikePageUrl("data:text/html,hi"))
                        failures.Add("Expected data: URL to be rejected");
                    if (!InputBridge.LooksLikeInternalAppUrl("vscode-file://vscode-app/workbench.html"))
                        failures.Add("Expected vscode-file:// internal URL to be rejected");
                    if (InputBridge.LooksLikeInternalAppUrl("https://api.example.com/v1"))
                        failures.Add("Public https:// URL should NOT be treated as internal app URL");
                    if (InputBridge.LooksLikePageUrl("帮我排查 https://api.example.com 登录接口超时，先别改代码"))
                        failures.Add("Normal prompt mentioning URL should NOT be rejected");
                    if (InputBridge.LooksLikePageUrl("https://example.com\n请分析这个接口返回结构"))
                        failures.Add("Multiline prompt starting with URL should NOT be rejected");

                    if (!InputBridge.MatchesAiTarget("CodeBuddy CN", "workbench"))
                        failures.Add("CodeBuddy CN should match");
                    if (!InputBridge.MatchesAiTarget("CodeBuddy", "main.ts"))
                        failures.Add("CodeBuddy should match");
                    if (!InputBridge.MatchesAiTarget("WorkBuddy", "工作空间"))
                        failures.Add("WorkBuddy should match");
                    if (!InputBridge.MatchesAiTarget("DeepSeek Harness", "新对话"))
                        failures.Add("DeepSeek Harness should match");
                    if (!InputBridge.MatchesAiTarget("ChatGPT", "New session"))
                        failures.Add("ChatGPT (Codex Desktop) should match");
                    if (!InputBridge.MatchesAiTarget("codex", "Workspace"))
                        failures.Add("codex should match");
                    if (!InputBridge.MatchesAiTarget("chrome", "WorkBuddy Web - Google Chrome"))
                        failures.Add("Browser with WorkBuddy title should match");
                    if (!InputBridge.MatchesAiTarget("chrome", "DeepSeek Harness Docs - Google Chrome"))
                        failures.Add("Browser with DeepSeek Harness title should match");
                    if (InputBridge.MatchesAiTarget("chrome", "新闻首页 - Google Chrome"))
                        failures.Add("Unrelated browser tab should NOT match");
                    if (ThemeManager.Themes.Length != 6)
                        failures.Add("Expected 6 blue-white themes");
                    foreach (string tid in new string[] { "glacier", "porcelain", "morandi", "indigo", "mint", "arctic" })
                    {
                        if (ThemeManager.Find(tid).Id != tid)
                            failures.Add("Theme not found: " + tid);
                    }

                    if (Win32.IsSameRootWindow(IntPtr.Zero, new IntPtr(100)))
                        failures.Add("Zero HWND must never match target");
                    if (Win32.IsSameRootWindow(new IntPtr(100), new IntPtr(200)))
                        failures.Add("Distinct root HWNDs (e.g. Codex vs DeepSeek Harness) must NOT match");
                    if (!Win32.IsSameRootWindow(new IntPtr(100), new IntPtr(100)))
                        failures.Add("Identical HWND must match");
                    if (InputBridge.WriteBackPreparedClipboard(new IntPtr(12345678), false, false))
                        failures.Add("WriteBackPreparedClipboard must abort when target HWND is not foreground");
                    if (!InputBridge.IsIntegratedTerminalElement("xterm-helper-textarea", "", ""))
                        failures.Add("VS Code xterm-helper-textarea must be recognized as integrated terminal");
                    if (!InputBridge.IsIntegratedTerminalElement("", "终端 1, powershell.exe", ""))
                        failures.Add("Chinese VS Code terminal prompt label must be recognized as integrated terminal");
                    if (InputBridge.IsIntegratedTerminalElement("monaco-mouse-cursor-text", "Chat Input", ""))
                        failures.Add("Normal Monaco/Chat input must NOT be misclassified as integrated terminal");
                    if (InputBridge.CaptureDraftFromTarget(IntPtr.Zero, true, "旧提示词草稿", true) != "旧提示词草稿")
                        failures.Add("Pre-captured xterm UIA draft must be preserved in CLI mode");
                    if (InputBridge.CaptureDraftFromTarget(IntPtr.Zero, true, "", true) != "")
                        failures.Add("Empty CLI draft must NOT fall back to Ctrl+C");
                    if (!InputBridge.ShouldUseCtrlShiftPaste("Code", true))
                        failures.Add("VS Code integrated terminal must use Ctrl+Shift+V to bypass pastePwsh");
                    if (InputBridge.ShouldUseCtrlShiftPaste("Code", false))
                        failures.Add("VS Code non-terminal editor/chat should keep Ctrl+V");
                    if (!InputBridge.ShouldUseCtrlShiftPaste("WindowsTerminal", false))
                        failures.Add("Windows Terminal should use Ctrl+Shift+V");
                    if (InputBridge.ShouldUseCtrlShiftPaste("cmd", false))
                        failures.Add("Classic cmd.exe should keep Ctrl+V");
                    if (InputBridge.CountDraftLines("line1\nline2\nline3\nline4") != 4)
                        failures.Add("CountDraftLines must count multiline prompts accurately");
                    if (InputBridge.EstimateClearWordCount("把当前流程拆成 Skill to Skill，然后按步骤执行。") < 4)
                        failures.Add("EstimateClearWordCount must count mixed Chinese/English segments");

                    if (failures.Count > 0)
                    {
                        Console.Error.WriteLine("BRIDGE-TEST FAIL: " + string.Join("; ", failures.ToArray()));
                        return 5;
                    }
                    Console.WriteLine("BRIDGE-TEST PASS (40 assertions)");
                    return 0;
                }

                if (args != null && args.Length > 0 && args[0] == "--self-test")
                {
                    BackendClient.EnsureServerStarted(projectRoot);
                    if (!BackendClient.CheckHealth())
                    {
                        Console.Error.WriteLine("SELF-TEST FAIL: Local optimizer server did not become healthy. root=" + projectRoot);
                        return 2;
                    }
                    Stopwatch sw = Stopwatch.StartNew();
                    long firstChunkMs = -1;
                    OptimizeResultDto dto = BackendClient.OptimizeStream(
                        "那个我想在安提格拉维蒂里面看下登录报错原因先别改代码",
                        "standard",
                        "",
                        "Antigravity",
                        delegate(string live)
                        {
                            if (firstChunkMs < 0 && !string.IsNullOrEmpty(live))
                            {
                                firstChunkMs = sw.ElapsedMilliseconds;
                            }
                        }
                    );
                    sw.Stop();
                    if (dto == null || string.IsNullOrWhiteSpace(dto.optimizedPrompt))
                    {
                        Console.Error.WriteLine("SELF-TEST FAIL: Empty optimizedPrompt returned.");
                        return 3;
                    }
                    Console.WriteLine(string.Format("SELF-TEST PASS | firstChunk={0}ms | total={1}ms | llm={2}ms | model={3}",
                        firstChunkMs, sw.ElapsedMilliseconds, dto.latencyMs, dto.model));
                    Console.WriteLine(dto.optimizedPrompt);
                    return 0;
                }

                if (args != null && args.Length > 0 && args[0] == "--enable-autostart")
                {
                    bool ok = StartupHelper.SetEnabled(true, projectRoot);
                    Console.WriteLine("AUTOSTART=" + ok);
                    return ok ? 0 : 4;
                }

                bool createdNew;
                using (Mutex mutex = new Mutex(true, "Local\\PromptOptimizerNativeSingleton_v1", out createdNew))
                {
                    if (!createdNew)
                    {
                        return 0;
                    }
                    OptimizerApp app = new OptimizerApp(projectRoot);
                    app.Run();
                }
                return 0;
            }
            catch (Exception ex)
            {
                try
                {
                    string dataDir = Path.Combine(projectRoot, "data");
                    Directory.CreateDirectory(dataDir);
                    File.AppendAllText(
                        Path.Combine(dataDir, "widget-error.log"),
                        string.Format("[{0}] {1}\r\n", DateTime.Now.ToString("s"), ex),
                        Encoding.UTF8
                    );
                }
                catch { }
                return 1;
            }
        }
    }
}
