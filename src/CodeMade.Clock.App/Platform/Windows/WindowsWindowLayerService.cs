using System;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Avalonia.Controls;
using CodeMade.ClockLib;

namespace CodeMade.Clock.App.Platform.Windows;

/// <summary>
/// On Windows, "On Desktop" moves the window to the bottom of the z-order and keeps it there:
/// a window procedure hook stops anything from raising it, and clicking it doesn't activate it.
/// </summary>
[SupportedOSPlatform("windows")]
internal sealed partial class WindowsWindowLayerService : WindowLayerService
{
    private const uint WM_MOUSEACTIVATE = 0x0021;
    private const uint WM_WINDOWPOSCHANGING = 0x0046;
    private const int MA_NOACTIVATE = 3;

    private const uint SWP_NOSIZE = 0x0001;
    private const uint SWP_NOMOVE = 0x0002;
    private const uint SWP_NOZORDER = 0x0004;
    private const uint SWP_NOACTIVATE = 0x0010;

    private static readonly IntPtr HWND_BOTTOM = 1;

    private readonly IntPtr _hwnd;
    private readonly Win32Properties.CustomWndProcHookCallback _hook;
    private bool _keepAtBottom;

    public WindowsWindowLayerService(Window window, IntPtr hwnd) : base(window)
    {
        _hwnd = hwnd;
        // Kept in a field, so the delegate lives as long as the hook
        _hook = WndProcHook;
        Win32Properties.AddWndProcHookCallback(window, _hook);
    }

    protected override void ApplyPosition(ZPositionType position)
    {
        if (position == ZPositionType.AlwaysOnBottom)
        {
            Window.Topmost = false;
            _keepAtBottom = true;
            SetWindowPos(_hwnd, HWND_BOTTOM, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
        }
        else
        {
            _keepAtBottom = false;
            Window.Topmost = position == ZPositionType.AlwaysOnTop;
        }
    }

    private IntPtr WndProcHook(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (!_keepAtBottom)
            return IntPtr.Zero;

        switch (msg)
        {
            case WM_WINDOWPOSCHANGING:
                var windowPos = Marshal.PtrToStructure<WINDOWPOS>(lParam);
                if ((windowPos.flags & SWP_NOZORDER) == 0)
                {
                    windowPos.hwndInsertAfter = HWND_BOTTOM;
                    Marshal.StructureToPtr(windowPos, lParam, false);
                }
                // Let Avalonia and the default window procedure carry on with the changed position
                return IntPtr.Zero;

            case WM_MOUSEACTIVATE:
                handled = true;
                return MA_NOACTIVATE;

            default:
                return IntPtr.Zero;
        }
    }

    public override void Dispose()
    {
        _keepAtBottom = false;
        Win32Properties.RemoveWndProcHookCallback(Window, _hook);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct WINDOWPOS
    {
        public IntPtr hwnd;
        public IntPtr hwndInsertAfter;
        public int x;
        public int y;
        public int cx;
        public int cy;
        public uint flags;
    }

    [LibraryImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);
}
