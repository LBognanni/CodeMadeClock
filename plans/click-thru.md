# Click-Through Functionality

## Context

The clock is a transparent overlay window. Currently all pointer events are captured by the window regardless of which pixels are transparent. We want two modes (always one of them is active — there is no "off"):

- **Normal mode** (default): clicks on zero-alpha pixels pass through to windows behind; opaque areas still receive input normally (drag, context menu work as today)
- **Full mode**: all clicks pass through everywhere — the window is purely visual

This requires platform-native input-region/hit-test APIs. Avalonia has no built-in abstraction for this.

---

## Architecture Overview

```
src/CodeMade.Clock.App/Platform/
  IClickThroughService.cs           ← interface
  ClickThroughServiceFactory.cs     ← runtime platform detection + construction
  AlphaMaskHelper.cs                ← shared bitmap→rectangle list utility
  Windows/WindowsClickThroughService.cs
  MacOS/MacOSClickThroughService.cs
  Linux/X11ClickThroughService.cs
  NullClickThroughService.cs        ← no-op fallback
```

---

## New Enum

Add `ClickThroughMode` to `src/CodeMade.ClockLib/ISettings.cs` (alongside `ZPositionType`):

```csharp
public enum ClickThroughMode { Normal, Full }
```

Default value: `Normal`.

---

## Settings Changes

**`src/CodeMade.ClockLib/ISettings.cs`** — add property:
```csharp
ClickThroughMode ClickThrough { get; set; }
```

**`src/CodeMade.ClockLib/Settings.cs`** — add field defaulting to `Normal`, load/save it, and add `ClickThroughMode` to `SettingsJsonContext`.

---

## ViewModel Changes (`src/CodeMade.ClockLib/MainWindowViewModel.cs`)

- Add `ClickThroughMode ClickThrough` property (backed by `_settings.ClickThrough`, with `RaiseAndSetIfChanged`)
- Add `ToggleFullClickThrough()` command — flips between `Normal` and `Full`
- Add `ClickThroughLabel` computed property → `"Full Click Through: On"` / `"Full Click Through: Off"` for the menu item header
- Wire `ClickThrough` into `UpdateSettings()` so the choice persists
- After `ForceUpdateImage()`, the `Image` property change already fires `PropertyChanged` — MainWindow subscribes to that to refresh the Normal-mode input region

---

## Service Interface

```csharp
public interface IClickThroughService : IDisposable
{
    // bitmap required for Normal mode (used to compute input region from alpha channel)
    void Apply(ClickThroughMode mode, nint windowHandle, SKBitmap? bitmap = null);
}
```

---

## MainWindow Integration (`MainWindow.axaml.cs`)

MainWindow owns the service in code-behind. `WhenAnyChanges` is protected on ViewModel, so MainWindow subscribes via `INotifyPropertyChanged.PropertyChanged` instead.

In `OnOpened`:
1. Instantiate service via `ClickThroughServiceFactory`; store as field
2. `nint handle = TryGetPlatformHandle()?.Handle ?? IntPtr.Zero`
3. Apply initial mode with current bitmap immediately
4. Subscribe to `_model.PropertyChanged`:
   - On `ClickThrough` change → `_service.Apply(mode, handle, currentBitmap)`
   - On `Image` change → if current mode is Normal, call `_service.Apply(Normal, handle, newBitmap)` to refresh the input region
5. Dispose service in `OnClosed`

---

## Platform Implementations

### Windows (`WindowsClickThroughService`)
P/Invoke: `user32.dll`

- **Normal**: Subclass the window by installing a custom `WndProc` via `SetWindowLongPtr(hwnd, GWLP_WNDPROC, newWndProc)`. The custom `WndProc` intercepts `WM_NCHITTEST` — looks up the pixel alpha in the current bitmap at the hit-test point (converting screen coords to client coords via `ScreenToClient`); if alpha < threshold, returns `HTTRANSPARENT` (the OS forwards the click to the window behind). All other messages are forwarded to the original `WndProc`. The bitmap reference is updated whenever `Apply` is called with a new bitmap.
- **Full**: Set `WS_EX_TRANSPARENT` via `SetWindowLong(hwnd, GWL_EXSTYLE, style | WS_EX_TRANSPARENT)`. This makes the entire window pass-through for hit-testing. The subclassed `WndProc` remains installed but `WM_NCHITTEST` will not arrive while `WS_EX_TRANSPARENT` is set.
- **Normal ← Full**: Remove `WS_EX_TRANSPARENT` from the extended style. The `WndProc` subclass resumes handling `WM_NCHITTEST` with pixel-level checks.
- **Dispose**: Restore the original `WndProc` via `SetWindowLongPtr`.

> **Note**: The window already has `WS_EX_LAYERED` from Avalonia's `TransparencyLevelHint="Transparent"` — do not add or remove it. Only toggle `WS_EX_TRANSPARENT`.

### macOS (`MacOSClickThroughService`)
P/Invoke: `libobjc.dylib`

- **Normal**: ObjC runtime swizzle of `hitTest:` on the Avalonia root NSView. The target class is discovered at runtime by walking `[[nsWindow contentView] subviews]` to find the first Avalonia-created NSView (do not hardcode class names — Avalonia internal class names vary across versions). Use `class_getInstanceMethod` + `method_exchangeImplementations` to replace `hitTest:` with a C# function pointer (`[UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]`). The replacement reads the current bitmap's pixel alpha at the hit point (converting from window coordinates); returns `IntPtr.Zero` (`nil` — click falls to window below) if alpha < threshold, otherwise calls the original implementation via the swizzled selector.
- **Full**: Unswizzle (restore original `hitTest:`), then call `objc_msgSend(nsWindow, sel_registerName("setIgnoresMouseEvents:"), 1)`.
- **Normal ← Full**: `objc_msgSend(nsWindow, sel_registerName("setIgnoresMouseEvents:"), 0)`, re-apply swizzle.
- **Dispose**: Unswizzle if active; ensure `ignoresMouseEvents` is NO.

> **Getting NSWindow**: Avalonia's `TryGetPlatformHandle()` returns an `NSView` pointer on macOS (not `NSWindow`). Get the window via `objc_msgSend(nsView, sel_registerName("window"))`.

> **Coordinate mapping**: `hitTest:` receives a point in the superview's coordinate system. Convert to the view's own bounds, then scale by the backing scale factor (`[window backingScaleFactor]`) to get pixel coordinates into the bitmap.

> **Fallback if swizzle proves too brittle**: Install an `NSEvent` local monitor via `[NSEvent addLocalMonitorForEventsMatchingMask:handler:]` for mouse-down events. In the handler, check pixel alpha; if transparent, return `nil` from the monitor block (swallowing the event) and synthesize the click behind via `CGEventCreateMouseEvent` + `CGEventPost(kCGHIDEventTap, event)`. This avoids touching Avalonia internals but requires macOS Accessibility permissions.

### Linux X11 (`X11ClickThroughService`)
P/Invoke: `libX11.so.6`, `libXext.so.6`

- **Normal**: Compute a merged rectangle list from non-transparent pixels via `AlphaMaskHelper`. Call `XShapeCombineRectangles(display, window, ShapeInput, 0, 0, rects, nrects, ShapeSet, YXBanded)`. Update on bitmap change only.
- **Full**: `XShapeCombineRectangles` with zero rectangles for `ShapeInput` — no part of the window accepts input.

Window XID via `TryGetPlatformHandle()`. `Display*` obtained via `XOpenDisplay(null)`.

### Wayland — Not Supported

Setting the input region on Wayland requires `wl_compositor_create_region`, which needs the `wl_compositor*` pointer. Avalonia does not expose this handle, and runtime reflection is not available (the app uses AOT compilation with IL trimming). There is no reliable way to obtain the compositor pointer without Avalonia cooperation.

**Fallback behaviour**: On Wayland sessions, the factory returns `NullClickThroughService`. The mode toggle still works in the UI and persists, but has no visible effect. Avalonia on Linux currently defaults to X11 via XWayland on most Wayland compositors when using `UsePlatformDetect()`, so most Linux users will get X11 support automatically.

If Avalonia is running on native Wayland (no XWayland), click-through is unavailable.

### Null fallback
No-op. Used when platform is unrecognised or Wayland.

---

## Platform Factory (`ClickThroughServiceFactory.cs`)

```
Windows                          → WindowsClickThroughService
macOS                            → MacOSClickThroughService
Linux + X11 handle available     → X11ClickThroughService
other / fallback                 → NullClickThroughService
```

Detection: check `RuntimeInformation.IsOSPlatform(...)`. On Linux, attempt to get the platform handle — if it's an X11 handle (non-zero), use `X11ClickThroughService`; otherwise fall back to `NullClickThroughService`.

---

## Context Menu (`MainWindow.axaml`)

Add a single item that shows and toggles Full mode:

```xml
<MenuItem Header="{Binding ClickThroughLabel}" Command="{Binding ToggleFullClickThrough}" />
```

`ClickThroughLabel` returns `"Full Click Through: On"` or `"Full Click Through: Off"`.

---

## Tray Icon (replaces global hotkey as escape from Full mode)

In Full mode the window's context menu is unreachable (all clicks pass through). A system tray / menu bar icon provides persistent access to all commands regardless of click-through state.

Add to **`src/CodeMade.Clock.App/App.axaml`** using Avalonia's built-in `TrayIcon`:

```xml
<TrayIcon.Icons>
  <TrayIcons>
    <TrayIcon Icon="/Assets/logo.png" ToolTipText="CodeMade Clock">
      <TrayIcon.Menu>
        <NativeMenu>
          <NativeMenuItem Header="Full Click Through: Off" />
          <NativeMenuItemSeparator />
          <NativeMenuItem Header="Always on Top" />
          <NativeMenuItem Header="Bigger" />
          <NativeMenuItem Header="Smaller" />
          <NativeMenuItemSeparator />
          <NativeMenuItem Header="Settings..." />
          <NativeMenuItem Header="Exit" />
        </NativeMenu>
      </TrayIcon.Menu>
    </TrayIcon>
  </TrayIcons>
</TrayIcon.Icons>
```

**Data binding on NativeMenu**: `NativeMenuItem` does not participate in the Avalonia visual tree, so `DataContext` is not inherited automatically. Wire commands and update headers in `App.axaml.cs` code-behind:
- After the `MainWindow` is created, grab a reference to the `MainWindowViewModel`
- Subscribe to the tray `NativeMenu.NeedsUpdate` event (or `Opening` event) to refresh `Header` text for the click-through item
- Set `Command` on each `NativeMenuItem` programmatically (e.g., `clickThroughItem.Command = new RelayCommand(() => model.ToggleFullClickThrough())`, or use the `Clicked` event directly)

> **Platform behaviour**: Windows → notification area; macOS → menu bar extra; Linux → depends on desktop environment (works on GNOME/KDE with appindicator support; may not appear on all Wayland compositors).

---

## Alpha Mask to Region Computation (`AlphaMaskHelper.cs`)

Static helper `AlphaMaskToRects(SKBitmap bmp, byte threshold = 10) → IReadOnlyList<(int x, int y, int w, int h)>`:
1. Scans rows, identifies runs of non-transparent pixels (RLE per row)
2. Merges vertically identical adjacent rows
3. Returns a compact rectangle list reused by X11 Normal-mode implementation

Also provide a direct pixel-alpha lookup for Windows and macOS (which do per-pixel hit-testing rather than region-based):

```csharp
static bool IsOpaqueAt(SKBitmap bmp, int x, int y, byte threshold = 10)
```

This safely handles out-of-bounds coordinates (returns `false`).

---

## Files to Create

| File | Purpose |
|------|---------|
| `Platform/IClickThroughService.cs` | Interface |
| `Platform/ClickThroughServiceFactory.cs` | Runtime platform detection |
| `Platform/NullClickThroughService.cs` | No-op fallback |
| `Platform/AlphaMaskHelper.cs` | Shared bitmap→rect utility + pixel lookup |
| `Platform/Windows/WindowsClickThroughService.cs` | Win32 WndProc subclass |
| `Platform/MacOS/MacOSClickThroughService.cs` | ObjC runtime P/Invoke |
| `Platform/Linux/X11ClickThroughService.cs` | XShape P/Invoke |

## Files to Modify

| File | Change |
|------|--------|
| `src/CodeMade.ClockLib/ISettings.cs` | Add `ClickThroughMode` enum + `ClickThrough` property |
| `src/CodeMade.ClockLib/Settings.cs` | Load/save `ClickThrough`, update `SettingsJsonContext` |
| `src/CodeMade.ClockLib/MainWindowViewModel.cs` | Add `ClickThrough` property, `ToggleFullClickThrough()`, `ClickThroughLabel` |
| `src/CodeMade.Clock.App/MainWindow.axaml.cs` | Instantiate service, subscribe to PropertyChanged, wire mode + bitmap changes |
| `src/CodeMade.Clock.App/MainWindow.axaml` | Add Click Through menu item |
| `src/CodeMade.Clock.App/App.axaml` | Add `TrayIcon` with NativeMenu |
| `src/CodeMade.Clock.App/App.axaml.cs` | Wire tray menu commands/headers to ViewModel |

---

## Verification

1. **Normal mode (default)**: Left-click-drag on opaque clock face works. Clicking a transparent corner (of a round clock) passes through to the desktop or window behind. Right-click context menu works on opaque areas.
2. **Full mode**: No interaction possible with the clock window — all clicks land on whatever is behind. Tray icon remains accessible and shows "Full Click Through: On". Clicking "Full Click Through: On" in tray menu returns to Normal.
3. **Persistence**: Mode survives app restart.
4. **Cross-platform**: Manually test on Windows, macOS, and at least one Linux X11 session.

---

## Milestone 1 — Tray Icon

### What changes
Add a system tray / menu bar icon using Avalonia's built-in `TrayIcon` so the app is always reachable even when Full mode makes the window non-interactive.

**`src/CodeMade.Clock.App/App.axaml`**: add `TrayIcon.Icons` to the `Application` element with a `NativeMenu` mirroring the existing context menu (Always on Top, Bigger, Smaller, Settings…, Exit).

**`src/CodeMade.Clock.App/App.axaml.cs`**: after the MainWindow is created, grab the ViewModel reference. Wire each `NativeMenuItem`'s `Click` event or `Command` to the ViewModel/window methods. Use the `NativeMenu.Opening` event to refresh dynamic labels (like click-through state, if the item is present as a placeholder).

The Click Through item is a placeholder at this stage (not yet functional — no service exists yet).

### Testing strategy
- Launch the app on each platform and confirm the tray/menu-bar icon appears
- Confirm all existing menu items (Always on Top, Bigger, Smaller, Settings, Exit) work from the tray
- Confirm the window's own right-click context menu still works

### Done when
- Tray icon visible and functional on Windows, macOS, and Linux (at least one of X11/Wayland)
- No regression to existing context menu behaviour

---

## Milestone 2 — Generic Infrastructure & Settings

### What changes

**New enum** in `src/CodeMade.ClockLib/ISettings.cs`:
```csharp
public enum ClickThroughMode { Normal, Full }
```

**`ISettings`**: add `ClickThroughMode ClickThrough { get; set; }`

**`Settings.cs`**: load/save `ClickThrough` (default `Normal`), add `ClickThroughMode` to `SettingsJsonContext`.

**`MainWindowViewModel`**:
- Add `ClickThroughMode ClickThrough` property (backed by `_settings.ClickThrough`, using `RaiseAndSetIfChanged`)
- Add `ToggleFullClickThrough()` command
- Add `ClickThroughLabel` computed property (`"Full Click Through: On"` / `"Full Click Through: Off"`)
- Wire `ClickThrough` into `UpdateSettings()` for persistence (add to the existing `WhenAnyChanges` that calls `UpdateSettings`, or add a new one)

**New interface** `src/CodeMade.Clock.App/Platform/IClickThroughService.cs`:
```csharp
public interface IClickThroughService : IDisposable
{
    void Apply(ClickThroughMode mode, nint windowHandle, SKBitmap? bitmap = null);
}
```

**`NullClickThroughService`**: no-op implementation.

**`ClickThroughServiceFactory`**: always returns `NullClickThroughService` for now (extended in later milestones).

**`AlphaMaskHelper`** (`Platform/AlphaMaskHelper.cs`):
- `AlphaMaskToRects(SKBitmap, byte threshold=10) → IReadOnlyList<(int x, int y, int w, int h)>` — scans rows for non-transparent runs, merges vertically adjacent identical rows
- `IsOpaqueAt(SKBitmap, int x, int y, byte threshold=10) → bool` — single pixel lookup with bounds check

**`MainWindow.axaml.cs`** (`OnOpened`):
1. Instantiate service via factory; store as field
2. Get `nint handle = TryGetPlatformHandle()?.Handle ?? IntPtr.Zero`
3. Apply initial mode immediately
4. Subscribe to `_model.PropertyChanged`:
   - `"ClickThrough"` → `_service.Apply(mode, handle, currentBitmap)`
   - `"Image"` → if mode is Normal, call `_service.Apply(Normal, handle, newBitmap)`
5. Dispose service in `OnClosed`

**`MainWindow.axaml`**: add `<MenuItem Header="{Binding ClickThroughLabel}" Command="{Binding ToggleFullClickThrough}" />` to the context menu.

**`App.axaml` + `App.axaml.cs`**: update the tray menu's Click Through item — wire the command and refresh the header via `NativeMenu.Opening`.

### Testing strategy
- Toggle Click Through from both the window context menu and the tray — label updates correctly
- Restart the app — persisted mode is restored
- Actual click-through behaviour is NOT expected yet (NullClickThroughService is a no-op)

### Done when
- Mode toggles and persists across restarts
- `ClickThroughLabel` updates in both context menus
- No regressions

---

## Milestone 3 — Windows Platform

### What changes

**`Platform/Windows/WindowsClickThroughService.cs`** — P/Invoke against `user32.dll`:

- **Initialization (`Apply` first call)**: Subclass the window by calling `SetWindowLongPtr(hwnd, GWLP_WNDPROC, Marshal.GetFunctionPointerForDelegate(newWndProc))`. Store the original `WndProc` pointer for call-through. The delegate must be prevented from GC (store as a field).
- **Normal**: The subclassed `WndProc` intercepts `WM_NCHITTEST`. After calling the original `WndProc`, if the result is `HTCLIENT`, look up the bitmap pixel alpha at the hit point (convert screen→client via `ScreenToClient`, then scale by DPI). If alpha < threshold, return `HTTRANSPARENT` instead — the OS will forward the event to the window behind. Store a reference to the current `SKBitmap` for lookups (updated each time `Apply` is called with a new bitmap).
- **Full**: Add `WS_EX_TRANSPARENT` to the extended window style via `GetWindowLong`/`SetWindowLong(hwnd, GWL_EXSTYLE, ...)`. The entire window becomes input-transparent at the OS level. `WM_NCHITTEST` never arrives.
- **Normal ← Full**: Remove `WS_EX_TRANSPARENT` from extended style. `WM_NCHITTEST` resumes.
- **Dispose**: Restore the original `WndProc` via `SetWindowLongPtr`.

> **Important**: Avalonia sets `WS_EX_LAYERED` on the window for transparency — do not add or remove it. Only touch `WS_EX_TRANSPARENT`.

**`ClickThroughServiceFactory`**: return `WindowsClickThroughService` when `RuntimeInformation.IsOSPlatform(OSPlatform.Windows)`.

### P/Invoke declarations needed
```
SetWindowLongPtr(nint hWnd, int nIndex, nint dwNewLong)
GetWindowLong(nint hWnd, int nIndex)
SetWindowLong(nint hWnd, int nIndex, int dwNewLong)
CallWindowProc(nint lpPrevWndFunc, nint hWnd, uint msg, nint wParam, nint lParam)
ScreenToClient(nint hWnd, ref POINT lpPoint)
GetDpiForWindow(nint hWnd)  // for DPI scaling
```

### Testing strategy
- **Normal mode**: position a browser window under the clock corner; click the corner — click lands on browser, not clock. Drag and right-click still work on opaque areas.
- **Full mode**: click anywhere on clock — click passes through. Toggle back via tray icon — normal interaction restored.
- **Resize / skin change**: change clock size; confirm the hit region updates (corner still passes through after resize).

### Done when
Both modes work correctly on Windows 10+. Tray icon accessible in Full mode.

---

## Milestone 4 — macOS Platform

### What changes

**`Platform/MacOS/MacOSClickThroughService.cs`** — P/Invoke against `libobjc.dylib`:

- **Initialization**: Get the `NSWindow` from the platform handle. `TryGetPlatformHandle()` returns an `NSView` pointer on macOS. Get the window via `objc_msgSend(nsView, sel_registerName("window"))`. Walk the content view's subview hierarchy to find the Avalonia-created root NSView (the first subview of `contentView`). Cache its ObjC class pointer and the original `hitTest:` IMP.

- **Normal**: Use `class_getInstanceMethod` + `method_setImplementation` on the discovered NSView class to replace `hitTest:` with a C# `[UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]` function pointer. The replacement:
  1. Receives `(IntPtr self, IntPtr sel, NSPoint point)` where `point` is in the superview's coordinate system
  2. Converts to the view's own coordinate system via `objc_msgSend(self, sel_registerName("convertPoint:fromView:"), point, IntPtr.Zero)`
  3. Scales by `[window backingScaleFactor]` to get pixel coordinates
  4. Checks `AlphaMaskHelper.IsOpaqueAt(currentBitmap, px, py)`
  5. If transparent: returns `IntPtr.Zero` (nil — click passes through)
  6. If opaque: calls the original IMP via the saved function pointer

- **Full**: Restore the original `hitTest:` implementation (call `method_setImplementation` with the cached original IMP). Then `objc_msgSend(nsWindow, sel_registerName("setIgnoresMouseEvents:"), 1)`.

- **Normal ← Full**: `objc_msgSend(nsWindow, sel_registerName("setIgnoresMouseEvents:"), 0)`. Re-apply the custom `hitTest:`.

- **Dispose**: Restore original `hitTest:` if swizzled. Ensure `ignoresMouseEvents` is `NO`.

> **Why `method_setImplementation` over `method_exchangeImplementations`**: `setImplementation` returns the previous IMP, giving us a clean pointer to call the original. `exchangeImplementations` requires calling via the swizzled selector, which is error-prone with `UnmanagedCallersOnly` callbacks.

### P/Invoke declarations needed
```
objc_msgSend(nint receiver, nint selector, ...)  // multiple overloads for different signatures
sel_registerName(string name)
objc_getClass(string name)
class_getInstanceMethod(nint cls, nint sel)
method_setImplementation(nint method, nint imp)  // returns previous IMP
```

**`ClickThroughServiceFactory`**: return `MacOSClickThroughService` on macOS.

> **Fallback (if swizzle proves too brittle)**: Use `[NSEvent addLocalMonitorForEventsMatchingMask:handler:]` to intercept mouse-down events. Check pixel alpha; if transparent, return `nil` from the monitor block (swallows the event) and synthesize the click behind via `CGEventCreateMouseEvent` + `CGEventPost(kCGHIDEventTap, ...)`. Requires one-time Accessibility permission prompt. Risk of infinite event loops — must filter out synthetic events by checking `CGEventGetIntegerValueField(event, kCGEventSourceStateID)`.

### Testing strategy
Same as Windows milestone but on macOS. Confirm:
- Corner clicks pass through in Normal mode; opaque-area drag and right-click work
- Full mode: all clicks pass through; tray menu bar icon remains accessible
- App does NOT appear in the Dock (`ShowInDock=false` must still hold)

### Done when
Both modes work on macOS 14+. Menu bar icon accessible in Full mode.

---

## Milestone 5 — Linux X11

### What changes

**`Platform/Linux/X11ClickThroughService.cs`** — P/Invoke against `libX11.so.6` and `libXext.so.6`:

- **Normal**: `AlphaMaskHelper.AlphaMaskToRects` → convert to `XRectangle[]` → `XShapeCombineRectangles(display, xid, ShapeInput, 0, 0, rects, nrects, ShapeSet, YXBanded)`. Refresh on bitmap change.
- **Full**: `XShapeCombineRectangles` with zero rectangles for `ShapeInput`.
- **Normal ← Full**: Re-apply the rectangle-based input shape.
- **Dispose**: Reset the input shape to the full window (remove shape).

`Display*` obtained via `XOpenDisplay(null)`. XID from `TryGetPlatformHandle()?.Handle`.

### P/Invoke declarations needed
```
XOpenDisplay(string? display)
XCloseDisplay(nint display)
XShapeCombineRectangles(nint display, nint window, int kind, int xOff, int yOff, XRectangle[] rects, int count, int op, int ordering)
```

Plus the `XRectangle` struct (`short x, y, width, height`) and constants (`ShapeInput = 2`, `ShapeSet = 0`, `YXBanded = 3`).

**`ClickThroughServiceFactory`**: on Linux, attempt to get the platform handle. If non-zero, return `X11ClickThroughService`. Otherwise `NullClickThroughService`.

### Wayland note

Wayland is not supported for click-through (see Architecture section). Avalonia's `UsePlatformDetect()` typically falls back to X11 via XWayland on Wayland sessions. If the app is running on native Wayland (no X11 handle available), `NullClickThroughService` is used and click-through has no effect.

### Testing strategy
Test on an X11 session (GNOME/KDE on Xorg):
- Normal mode: transparent corners click through to windows behind
- Full mode: all clicks pass through; tray icon accessible
- Resize / skin change: region refreshes correctly

### Done when
Both modes work on a Linux X11 session.

---

## Shared Utility

`AlphaMaskHelper` lives in `src/CodeMade.Clock.App/Platform/AlphaMaskHelper.cs`:

**`AlphaMaskToRects(SKBitmap bmp, byte threshold = 10) → IReadOnlyList<(int x, int y, int w, int h)>`**
1. Scans each row for contiguous runs of pixels with alpha ≥ threshold
2. Merges vertically adjacent rows with identical run spans
3. Returns a compact rectangle list (used by X11 service)

**`IsOpaqueAt(SKBitmap bmp, int x, int y, byte threshold = 10) → bool`**
- Returns `false` if out of bounds
- Returns `true` if pixel alpha ≥ threshold
- Used by Windows (`WM_NCHITTEST`) and macOS (`hitTest:`) for per-pixel checks
