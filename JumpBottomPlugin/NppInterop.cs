using System;
using System.Runtime.InteropServices;
using System.Text;

namespace JumpBottomPlugin
{
    [StructLayout(LayoutKind.Sequential)]
    public struct NppData
    {
        public IntPtr _nppHandle;
        public IntPtr _scintillaMainHandle;
        public IntPtr _scintillaSecondHandle;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct ShortcutKey
    {
        public byte _isCtrl;
        public byte _isAlt;
        public byte _isShift;
        public byte _key;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct FuncItem
    {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
        public string _itemName;
        public IntPtr _pFunc;
        public int _cmdID;
        public int _init2Check;
        public IntPtr _pShKey;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct SCNotification
    {
        public NMHDR nmhdr;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct NMHDR
    {
        public IntPtr hwndFrom;
        public UIntPtr idFrom;
        public uint code;
    }

    public enum NppMsg : uint
    {
        NPPMSG                    = 0x400 + 1000,
        NPPM_GETCURRENTSCINTILLA  = NPPMSG + 4,
        NPPN_FIRST                = 1000,
        NPPN_READY                = NPPN_FIRST + 1,
        NPPN_TBMODIFICATION       = NPPN_FIRST + 2,
        NPPN_SHUTDOWN             = NPPN_FIRST + 4,
    }

    public enum SciMsg : uint
    {
        SCI_GETLENGTH    = 2006,
        SCI_GOTOPOS      = 2025,
        SCI_SCROLLCARET  = 2169,
    }

    public static class Npp
    {
        [DllImport("user32", EntryPoint = "SendMessageW", CharSet = CharSet.Unicode)]
        public static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, int wParam, int lParam);

        [DllImport("user32", EntryPoint = "SendMessageW", CharSet = CharSet.Unicode)]
        public static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, int wParam, out int lParam);

        [DllImport("user32", EntryPoint = "MessageBoxW", CharSet = CharSet.Unicode)]
        public static extern int MessageBox(IntPtr hWnd, string text, string caption, uint type);

        public const uint MB_OK = 0x00000000;
    }

    public static class Sci
    {
        [DllImport("user32", EntryPoint = "SendMessageA")]
        public static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, int wParam, int lParam);

        [DllImport("user32", EntryPoint = "SendMessageA")]
        public static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, int wParam, IntPtr lParam);
    }
}
