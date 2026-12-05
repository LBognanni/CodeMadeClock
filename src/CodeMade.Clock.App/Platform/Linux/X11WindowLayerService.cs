using System;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Avalonia.Controls;
using CodeMade.ClockLib;

namespace CodeMade.Clock.App.Platform.Linux;

/// <summary>
/// On X11 (and XWayland), "On Desktop" asks the window manager to keep the window below all others,
/// with the EWMH <c>_NET_WM_STATE_BELOW</c> state.
/// </summary>
[SupportedOSPlatform("linux")]
internal sealed partial class X11WindowLayerService : WindowLayerService
{
    private const string LibX11 = "libX11.so.6";

    private const int ClientMessage = 33;
    private const nint SubstructureNotifyMask = 1 << 19;
    private const nint SubstructureRedirectMask = 1 << 20;

    private const nint NetWmStateRemove = 0;
    private const nint NetWmStateAdd = 1;
    private const nint SourceNormalApplication = 1;

    private readonly IntPtr _xid;
    private IntPtr _display;
    private readonly IntPtr _netWmState;
    private readonly IntPtr _netWmStateBelow;

    private X11WindowLayerService(Window window, IntPtr display, IntPtr xid) : base(window)
    {
        _display = display;
        _xid = xid;
        _netWmState = XInternAtom(display, "_NET_WM_STATE", 0);
        _netWmStateBelow = XInternAtom(display, "_NET_WM_STATE_BELOW", 0);
    }

    /// <summary>
    /// Opens a connection to the X server for the window with the given XID, or returns null if there is no X server.
    /// The XID is the same across connections.
    /// </summary>
    public static X11WindowLayerService? TryCreate(Window window, IntPtr xid)
    {
        var display = XOpenDisplay(IntPtr.Zero);
        return display == IntPtr.Zero ? null : new X11WindowLayerService(window, display, xid);
    }

    protected override void ApplyPosition(ZPositionType position)
    {
        if (position == ZPositionType.AlwaysOnBottom)
        {
            // Avalonia removes _NET_WM_STATE_ABOVE
            Window.Topmost = false;
            SetBelow(true);
        }
        else
        {
            SetBelow(false);
            Window.Topmost = position == ZPositionType.AlwaysOnTop;
        }
    }

    private void SetBelow(bool below)
    {
        if (_display == IntPtr.Zero)
            return;

        var message = new XClientMessageEvent
        {
            type = ClientMessage,
            send_event = 1,
            display = _display,
            window = _xid,
            message_type = _netWmState,
            format = 32,
            l0 = below ? NetWmStateAdd : NetWmStateRemove,
            l1 = _netWmStateBelow,
            l2 = 0,
            l3 = SourceNormalApplication,
            l4 = 0,
        };
        XSendEvent(_display, XDefaultRootWindow(_display), 0, SubstructureRedirectMask | SubstructureNotifyMask, ref message);
        XFlush(_display);
    }

    public override void Dispose()
    {
        if (_display == IntPtr.Zero)
            return;

        XCloseDisplay(_display);
        _display = IntPtr.Zero;
    }

    /// <summary>
    /// <c>XClientMessageEvent</c>, padded to the size of the <c>XEvent</c> union (24 longs)
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    private struct XClientMessageEvent
    {
        public int type;
        public nint serial;
        public int send_event;
        public IntPtr display;
        public IntPtr window;
        public IntPtr message_type;
        public int format;
        public nint l0, l1, l2, l3, l4;
        private nint _pad0, _pad1, _pad2, _pad3, _pad4, _pad5, _pad6, _pad7, _pad8, _pad9, _pad10, _pad11;
    }

    [LibraryImport(LibX11)]
    private static partial IntPtr XOpenDisplay(IntPtr displayName);

    [LibraryImport(LibX11)]
    private static partial int XCloseDisplay(IntPtr display);

    [LibraryImport(LibX11, StringMarshalling = StringMarshalling.Utf8)]
    private static partial IntPtr XInternAtom(IntPtr display, string atomName, int onlyIfExists);

    [LibraryImport(LibX11)]
    private static partial IntPtr XDefaultRootWindow(IntPtr display);

    [LibraryImport(LibX11)]
    private static partial int XSendEvent(IntPtr display, IntPtr window, int propagate, nint eventMask, ref XClientMessageEvent eventSend);

    [LibraryImport(LibX11)]
    private static partial int XFlush(IntPtr display);
}
