using System;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Avalonia.Controls;
using Avalonia.Platform;
using CodeMade.ClockLib;

namespace CodeMade.Clock.App.Platform.MacOS;

/// <summary>
/// On macOS, "On Desktop" moves the NSWindow to the desktop icon level, on every Space,
/// so it stays put during Mission Control and Show Desktop and is skipped by Cmd+` window cycling.
/// </summary>
[SupportedOSPlatform("macos")]
internal sealed partial class MacOsWindowLayerService : WindowLayerService
{
    private const string ObjC = "/usr/lib/libobjc.dylib";
    private const string CoreGraphics = "/System/Library/Frameworks/CoreGraphics.framework/CoreGraphics";

    private const int kCGDesktopIconWindowLevelKey = 18;
    private const nint NSNormalWindowLevel = 0;

    private const nuint NSWindowCollectionBehaviorCanJoinAllSpaces = 1 << 0;
    private const nuint NSWindowCollectionBehaviorStationary = 1 << 4;
    private const nuint NSWindowCollectionBehaviorIgnoresCycle = 1 << 6;
    private const nuint OnDesktopBehavior =
        NSWindowCollectionBehaviorCanJoinAllSpaces | NSWindowCollectionBehaviorStationary | NSWindowCollectionBehaviorIgnoresCycle;

    private static readonly IntPtr SelWindow = sel_registerName("window");
    private static readonly IntPtr SelSetLevel = sel_registerName("setLevel:");
    private static readonly IntPtr SelCollectionBehavior = sel_registerName("collectionBehavior");
    private static readonly IntPtr SelSetCollectionBehavior = sel_registerName("setCollectionBehavior:");

    private readonly IntPtr _nsWindow;
    private nuint? _originalBehavior;

    private MacOsWindowLayerService(Window window, IntPtr nsWindow) : base(window)
    {
        _nsWindow = nsWindow;
    }

    /// <summary>
    /// Creates the service for the window's NSWindow, or returns null if there is none
    /// </summary>
    public static MacOsWindowLayerService? TryCreate(Window window, IPlatformHandle handle)
    {
        // The handle is the NSView; Avalonia also offers its window, otherwise ask the view for it
        var nsWindow = handle is IMacOSTopLevelPlatformHandle macHandle && macHandle.NSWindow != IntPtr.Zero
            ? macHandle.NSWindow
            : IntPtr_objc_msgSend(handle.Handle, SelWindow);

        return nsWindow == IntPtr.Zero ? null : new MacOsWindowLayerService(window, nsWindow);
    }

    protected override void ApplyPosition(ZPositionType position)
    {
        // Avalonia sets the window level itself when Topmost changes, so set Topmost first and the level second
        if (position == ZPositionType.AlwaysOnBottom)
        {
            Window.Topmost = false;
            Void_objc_msgSend(_nsWindow, SelSetLevel, CGWindowLevelForKey(kCGDesktopIconWindowLevelKey));
            _originalBehavior ??= UIntPtr_objc_msgSend(_nsWindow, SelCollectionBehavior);
            Void_objc_msgSend(_nsWindow, SelSetCollectionBehavior, _originalBehavior.Value | OnDesktopBehavior);
        }
        else
        {
            RestoreNormalLevel();
            Window.Topmost = position == ZPositionType.AlwaysOnTop;
        }
    }

    private void RestoreNormalLevel()
    {
        if (_originalBehavior is not { } behavior)
            return;

        Void_objc_msgSend(_nsWindow, SelSetLevel, NSNormalWindowLevel);
        Void_objc_msgSend(_nsWindow, SelSetCollectionBehavior, behavior);
        _originalBehavior = null;
    }

    [LibraryImport(ObjC, StringMarshalling = StringMarshalling.Utf8)]
    private static partial IntPtr sel_registerName(string name);

    [LibraryImport(ObjC, EntryPoint = "objc_msgSend")]
    private static partial IntPtr IntPtr_objc_msgSend(IntPtr receiver, IntPtr selector);

    [LibraryImport(ObjC, EntryPoint = "objc_msgSend")]
    private static partial nuint UIntPtr_objc_msgSend(IntPtr receiver, IntPtr selector);

    [LibraryImport(ObjC, EntryPoint = "objc_msgSend")]
    private static partial void Void_objc_msgSend(IntPtr receiver, IntPtr selector, nint argument);

    [LibraryImport(ObjC, EntryPoint = "objc_msgSend")]
    private static partial void Void_objc_msgSend(IntPtr receiver, IntPtr selector, nuint argument);

    [LibraryImport(CoreGraphics)]
    private static partial int CGWindowLevelForKey(int key);
}
