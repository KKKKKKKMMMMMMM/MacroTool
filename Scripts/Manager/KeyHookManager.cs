using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WPFHan
{
    public class KeyHookManager
    {
        public static KeyHookManager Instance { get; private set; } = new KeyHookManager();
        private KeyHookManager()
        {
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);
        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);
        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("user32.dll")]
        private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);
        private const int WH_KEYBOARD_LL = 13;
        private const int WM_KEYDOWN = 0x0100;

        private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);
        private IntPtr hookId = IntPtr.Zero;
        private LowLevelKeyboardProc proc;
        private Dictionary<Keys, MappingData> mappings = new Dictionary<Keys, MappingData>();

        public void Start()
        {
            if (hookId != IntPtr.Zero)
            {
                return;
            }

            proc = HookCallback;
            hookId = SetWindowsHookEx(WH_KEYBOARD_LL, proc, IntPtr.Zero, 0);
            if (hookId == IntPtr.Zero)
            {
                throw new Win32Exception(Marshal.GetLastWin32Error(), "SetWindowsHookEx failed");
            }
        }
        public void Stop()
        {
            if (hookId != IntPtr.Zero)
            {
                UnhookWindowsHookEx(hookId);
                hookId = IntPtr.Zero;
            }
            mappings.Clear();
        }

        private bool _enabled = false;
        public void Enable() => _enabled = true;
        public void Disable() => _enabled = false;

        public void RefreshKeySet(IEnumerable<MacroInfo> infos)
        {
            mappings.Clear();
            foreach(MacroInfo info in infos)
            {
                Action callback = null;
                switch (info.type)
                {
                    case MacroType.Copy:
                        callback = Copy;
                        break;
                    case MacroType.Paste:
                        callback = Paste;
                        break;
                    case MacroType.PasteText:
                        if (info.GetText != null)
                        {
                            callback = ()=> {
                                string str = info.GetText.Invoke();
                                Paste(str);
                            };
                        }
                        break;

                    case MacroType.Default:
                        callback = info.onPressKey;
                        break;
                }
                mappings[info.key] = new MappingData { action = callback, IgnoreEnabled = info.IgnoreEnabled };
            }
        }

        /*
        private void Init()
        {
            // 기본 매핑 예시
            Func<string> callback = default;

            MacroInfo[] infos = new MacroInfo[]
            {
                new MacroInfo(Keys.K, MacroType.Copy, callback),
                new MacroInfo(Keys.F, MacroType.Copy, null),
            };

            RefreshKeySet(infos);
        }
        */

        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && wParam == (IntPtr)WM_KEYDOWN)
            {
                int vkCode = Marshal.ReadInt32(lParam);
                Keys key = (Keys)vkCode;

                if (mappings.TryGetValue(key, out MappingData mapping))
                {
                    if (mapping.IgnoreEnabled || _enabled)
                    {
                        System.Windows.Application.Current.Dispatcher.BeginInvoke(mapping.action);
                        return (IntPtr)1;
                    }
                }
            }
            // 🔹 그 외의 키는 정상적으로 전달
            return CallNextHookEx(hookId, nCode, wParam, lParam);
        }

        private void Copy()
        {// 복사
            keybd_event(0x11, 0, 0, UIntPtr.Zero); // Ctrl down
            keybd_event(0x43, 0, 0, UIntPtr.Zero); // C down
            keybd_event(0x43, 0, 2, UIntPtr.Zero); // C up
            keybd_event(0x11, 0, 2, UIntPtr.Zero); // Ctrl up
        }
        private void Paste()
        {// 붙여넣기
            keybd_event(0x11, 0, 0, UIntPtr.Zero); // Ctrl down
            keybd_event(0x56, 0, 0, UIntPtr.Zero); // V down
            keybd_event(0x56, 0, 2, UIntPtr.Zero); // V up
            keybd_event(0x11, 0, 2, UIntPtr.Zero); // Ctrl up
        }
        private void Paste(string msg)
        {// 붙여넣기
            if (string.IsNullOrWhiteSpace(msg) == false)
            {
                Clipboard.SetText(msg);
                keybd_event(0x11, 0, 0, UIntPtr.Zero); // Ctrl down
                keybd_event(0x56, 0, 0, UIntPtr.Zero); // V down
                keybd_event(0x56, 0, 2, UIntPtr.Zero); // V up
                keybd_event(0x11, 0, 2, UIntPtr.Zero); // Ctrl up
            }
        }
    }

    public enum MacroType
    {
        Copy,
        Paste,
        PasteText,
        Default
    }
    public class MacroInfo
    {
        public Keys key;
        public MacroType type;
        public Func<string> GetText;
        public Action onPressKey;
        public bool IgnoreEnabled = false;

        public MacroInfo()
        {
            type = MacroType.Default;
        }
        public MacroInfo(Keys key, MacroType type, Func<string> func)
        {
            this.key = key;
            this.type = type;
            GetText = func;
        }
        public MacroInfo(Keys key, Action func)
        {
            this.key = key;
            this.type = MacroType.Default;
            onPressKey = func;
        }
    }

    public class MappingData
    {
        public Action action { get; set; }
        public bool IgnoreEnabled { get; set; }
    }
}
