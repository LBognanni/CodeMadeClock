# Click-Through

## Context

The clock is a transparent window, but today it catches every click inside its rectangle, including clicks on fully transparent pixels around a round clock face. The clock gets two click-through modes, and one of them is always active:

- **Empty areas** (default): clicks on transparent pixels go to whatever is behind the clock. Opaque pixels work as today (drag, context menu).
- **Everything**: every click goes to whatever is behind. The clock can only be reached from the tray.

Avalonia has no API for either, so this needs native code per platform, like the [window positions](always-on-bottom.md).

### What already exists

- **Tray:** `ClockTray.cs` builds the tray menu in code ("Show Clock", the three positions, Bigger, Smaller, Settings..., Exit). It is created in `MainWindow.axaml.cs`, which also hides the clock from the taskbar when `ClockTray.IsVisibleAsync()` says the icon is really shown.
- **Native code:** `src/CodeMade.Clock.App/Platform/` has `IWindowLayerService` with Windows, macOS, X11 and Null implementations, and a factory. Click-through follows the same pattern and shares the native setup with it (see [Shared native code](#shared-native-code)).
- **Wayland:** Avalonia 12.1.4 has no native Wayland backend, so on Wayland sessions the app runs through XWayland and the X11 code applies.

---

## Settings

Add to `src/CodeMade.ClockLib/ISettings.cs`:

```csharp
/// <summary>
/// Which clicks on the clock go through to the windows behind it. The settings file stores the number,
/// so the values must never change.
/// </summary>
public enum ClickThroughMode
{
    /// <summary>Clicks on transparent pixels go through (the default)</summary>
    EmptyAreas = 0,

    /// <summary>All clicks go through; the clock is only reachable from the tray</summary>
    Everything = 1,
}
```

- `ISettings` gets `ClickThroughMode ClickThrough { get; set; }`.
- `Settings.cs` loads and saves it like `ZPosition`: read the number, and fall back to `EmptyAreas` when it's missing or unknown. Add it to `SettingsData`.

The names avoid "Normal", which is already a window position.

## View model (`src/CodeMade.ClockLib/MainWindowViewModel.cs`)

- `ClickThroughMode ClickThrough` property, loaded from settings and added to the `WhenAnyChanges` that calls `UpdateSettings()`.
- `bool IsClickThroughEverything` for the menu check mark, raised when `ClickThrough` changes, and `ToggleClickThroughEverything()`.

## Menus

- **Context menu** (`MainWindow.axaml`): a "Click Through Everything" check item after the positions, before the separator. Turning it on is the last thing you can do with the context menu: from then on it can't be opened.
- **Tray menu** (`ClockTray.cs`): the same check item, after the positions. `ClockTray` gets a `ClickThroughEverything` property for the check mark and a `ToggleClickThroughEverything` action, like `Position`.
- **No tray, no Everything mode.** Without a visible tray icon, Everything mode would leave no way to reach the clock again. So:
  - The context menu item is hidden until `ClockTray.IsVisibleAsync()` returns true (bind its `IsVisible` to a window property set after the check).
  - If the saved mode is Everything and the tray turns out not to be visible, apply `EmptyAreas` for this session, without saving it, and log why. The next start with a working tray uses Everything again.

---

## Service

```
src/CodeMade.Clock.App/Platform/
  IClickThroughService.cs
  ClickThroughServiceFactory.cs
  NullClickThroughService.cs        ← does nothing
  AlphaMask.cs                      ← opaque-area computation, shared
  Windows/WindowsClickThroughService.cs
  MacOS/MacOsClickThroughService.cs
  Linux/X11ClickThroughService.cs
```

```csharp
internal interface IClickThroughService : IDisposable
{
    /// Switches between the two modes.
    void Apply(ClickThroughMode mode);

    /// Called with each new clock image, so Empty areas mode can follow the shape of the clock.
    void UpdateImage(SKBitmap image);
}
```

### MainWindow (`MainWindow.axaml.cs`)

- **`OnOpened`:** create the service with `ClickThroughServiceFactory.Create(this)`, after the window layer service, then `Apply` the saved mode and pass the current image.
- **`OnModelPropertyChanged`:**
  - `ClickThrough` → `Apply`, and update the tray check mark.
  - `Image` → `UpdateImage` with the new bitmap.

  `Image` is a `DisposableWrapper<SKBitmap>` that is replaced, and the old one disposed, on the next update. Read the bitmap synchronously in the handler and don't keep it.
- **`OnClosed`:** dispose the service.

### Mapping image pixels to window pixels

The image is drawn with `Stretch="Uniform"` into a window of `Width × Height` DIPs, so its pixels don't always match the window's device pixels exactly (rounding, and the height that is adjusted after rendering). `AlphaMask` works in image pixels. Each platform scales the result to window coordinates with the window's size in device pixels (`ClientSize × RenderScaling`) divided by the image size, keeping the `Uniform` centring.

---

## Shared native code

Each platform's layer service and click-through service need the same native setup. Move it out of the layer services into one place per platform, used by both:

- **Windows:** `Platform/Windows/User32.cs` with the `LibraryImport`s, and both services adding their own `Win32Properties.AddWndProcHookCallback`. Avalonia supports several hooks; never replace the window procedure with `SetWindowLongPtr(GWLP_WNDPROC)`.
- **macOS:** `Platform/MacOS/ObjC.cs` with `objc_msgSend` overloads and selectors, plus getting the `NSWindow` from `IMacOSTopLevelPlatformHandle.NSWindow` (already in `MacOsWindowLayerService`).
- **Linux:** `Platform/Linux/X11Display.cs` owning the `XOpenDisplay` connection, shared by both services.

---

## AlphaMask (`Platform/AlphaMask.cs`)

```csharp
internal sealed record AlphaMask(int Width, int Height, IReadOnlyList<PixelRect> Rects)
{
    public static AlphaMask From(SKBitmap bitmap, byte threshold = 10);
    public bool IsOpaqueAt(int x, int y);
}
```

- `From` scans each row for runs of pixels with alpha ≥ `threshold`, then merges runs that repeat on consecutive rows into taller rectangles.
- `IsOpaqueAt` looks the point up in the rectangles; out of bounds is `false`.
- A record compares `Rects` by reference, so override `Equals` and `GetHashCode` to compare the rectangles themselves. The services use it to skip updates when the opaque area hasn't changed.
- **Cost:** the image changes 4 times a second. A 300×300 scan is about 90,000 alpha reads, which is fine, but the platform calls (window region, input shape) should only happen when the mask actually changed, which for most skins is once a second, when the second hand moves.

Unit tests live in `CodeMade.Clock.App.Tests` (row runs, merging, threshold, out of bounds, equality).

---

## Platform implementations

Windows and Linux use a region: the operating system then decides exactly which clicks hit the clock, with no mouse tracking and no timer, and the region is only updated when the opaque area changes (about once a second). macOS has no per-pixel input region for a Metal-drawn window, so there the clock follows the mouse, driven by events rather than a timer.

Some of this rests on behaviour nobody has seen yet on a real machine. The [spikes](#spikes) settle those questions before the real implementation starts; the sections below say which spike each choice depends on.

### What Avalonia 12.1.4 does (checked by decompiling it)

- **Windows:** the clock's window is created with `WS_EX_NOREDIRECTIONBITMAP` and drawn through WinUI or DirectComposition. It is **not** `WS_EX_LAYERED`, so the legacy clock's free click-through (a per-pixel-alpha layered window, `UpdateLayeredWindow`) doesn't apply. Avalonia's own popups pass clicks through by returning `HTTRANSPARENT` from `WM_NCHITTEST`, which only works because they share their owner's thread: it can't pass clicks to other apps.
- **Linux:** Avalonia's own popups become click-through by setting an empty `ShapeInput` region (XFixes) on the window's outer XID, and on its child render window when one exists. The XID from `TryGetPlatformHandle()` is the outer one. `Avalonia.Desktop` has no Wayland backend, so Wayland sessions run through XWayland.
- **macOS:** Avalonia's native code uses tracking areas and `setIgnoresMouseEvents:` itself.
- **The app publishes with `PublishAot=true`:** all native calls must be `[LibraryImport]` or function pointers, and callbacks from native code must be `[UnmanagedCallersOnly]` (no `Marshal.GetFunctionPointerForDelegate`).

### Windows

**Empty areas: window region.**
- Build an `HRGN` from the mask rectangles scaled to physical window pixels (`ExtCreateRegion` with all rectangles at once) and call `SetWindowRgn(hwnd, region, redraw: false)`, only when the mask changed. Windows owns the region afterwards; don't delete it.
- Pixels outside the region are neither drawn nor clickable. That is fine: they are the transparent ones. A newly opaque pixel can be clipped for one frame until the region catches up.
- Rebuild the region on `ScalingChanged` (a new image follows anyway).
- Depends on spike **W3** (no flicker, works with On Desktop).

**Everything: layered + `WS_EX_TRANSPARENT`.**
- `WS_EX_TRANSPARENT` only makes a top-level window click-through when it is also `WS_EX_LAYERED`. The first time Everything is applied, add `WS_EX_LAYERED` and call `SetLayeredWindowAttributes(hwnd, 0, 255, LWA_ALPHA)`; then add or remove `WS_EX_TRANSPARENT` to switch the mode. An empty window region is not an option: it would hide the clock too.
- Depends on spike **W2**: whether a DirectComposition window still draws correctly once layered. If it doesn't, the spike also tries `Win32PlatformOptions.CompositionMode = [RedirectionSurface]`. If neither works, stop and decide (the [legacy approach](#legacy-approach) is the last resort).

**Not used:** `WM_NCHITTEST`/`HTTRANSPARENT` (same thread only), and following the mouse with `WS_EX_TRANSPARENT` (while clicks pass through, the window gets no mouse messages, so it would need a system-wide low-level mouse hook running on the UI thread, which lags everyone's cursor whenever the app stalls).

### macOS

Spike **M0** showed that clicks on transparent pixels do **not** pass through today, so Empty areas needs the code below.

**Empty areas: follow the mouse, event-driven.** Call `setIgnoresMouseEvents:` with "is the pixel under the cursor transparent?", only when the answer changes. The answer is re-checked on:

- **Avalonia `PointerMoved`** while the window accepts mouse events (spike **M2**: does it fire when the clock isn't the key window, the app is inactive, or the clock is On Desktop?).
- **NSEvent mouse monitors** while the window ignores mouse events, when Avalonia sees nothing: `addGlobalMonitorForEventsMatchingMask:` for mouse moved and dragged events (events going to other apps), paired with `addLocalMonitorForEventsMatchingMask:` (events going to this app's other windows). Apple documents that only key-event monitors need Accessibility permission; spike **M1** confirms there's no prompt for mouse-only monitors on macOS 14 and 15.
  - The monitors take an Objective-C block. Under AOT, build a global block literal by hand: `isa` = `_NSConcreteGlobalBlock` (via `dlsym`), `flags` = `1 << 28`, `invoke` = an `[UnmanagedCallersOnly]` function. About 40 lines, no runtime marshalling.
  - Keep the tokens they return and call `removeMonitor:` when switching to Everything and on Dispose.
- **Each new clock image** (`UpdateImage`): the second hand can move under a still cursor, and this also repairs any missed event.

Conversion: `[NSEvent mouseLocation]` and the window frame are both global points with the origin at the bottom left; flip y and scale by the window's `backingScaleFactor` to get image pixels.

While a mouse button is held (`[NSEvent pressedMouseButtons] != 0`), don't change anything, so a drag that crosses a transparent pixel keeps going.

**Fallback if the monitors don't deliver events (M1 fails):** a 30 ms `DispatcherTimer`, running only while the window ignores mouse events and the cursor is inside the window frame. When it sees the cursor leave the frame, it sets `setIgnoresMouseEvents: NO` and stops; Avalonia's pointer events catch the cursor coming back.

**Everything:** remove the monitors and `setIgnoresMouseEvents: YES`.

**Dispose:** remove the monitors and `setIgnoresMouseEvents: NO`.

**Not used:** swizzling `hitTest:` (returning `nil` drops the click instead of passing it on, and it changes every Avalonia window), `CGEventTap` (permission prompt), and `setAcceptsMouseMovedEvents:` (reportedly stops working when the window isn't focused).

### Linux (X11 and XWayland)

**Empty areas:** `XShapeCombineRectangles(display, xid, ShapeInput, 0, 0, rects, count, ShapeSet, Unsorted)` on the outer XID with the mask scaled to window pixels, only when the mask changed. Use `Unsorted` (0): the X server rejects rectangles that don't match a declared ordering such as `YXBanded`. The X server checks a parent's input shape before its children, so the outer window should be enough; spike **L1** confirms it, and if not, also shape the child render window found with `XQueryTree`, as Avalonia does for popups.

**Everything:** the same call with zero rectangles, so no part of the window takes input.

**Dispose:** `XShapeCombineMask(display, xid, ShapeInput, 0, 0, None, ShapeSet)` to give the window its full input area back.

Libraries: `libX11.so.6` (display, from `X11Display`) and `libXext.so.6` (shape). Constants: `ShapeInput = 2`, `ShapeSet = 0`, `Unsorted = 0`. `XRectangle` is `short x, y; ushort width, height`.

**Not used:** following the mouse. Switching between an empty and a full input shape is the same call as setting the real shape, so it saves nothing; and under XWayland, once the window ignores input, the app stops getting pointer positions and could never switch back.

### Other platforms

`NullClickThroughService`: does nothing, so the clock catches every click, as today.

### Legacy approach

The legacy WinForms clock was a per-pixel-alpha layered window, drawn with `UpdateLayeredWindow(..., ULW_ALPHA)`, which gives click-through on transparent pixels for free on Windows. Doing the same here would mean hiding the Avalonia `Image` on Windows and pushing each frame to the window ourselves, against Avalonia's own renderer, and handling size, DPI and position by hand. Only consider it if spikes W2 and W3 both fail.

---

## Spikes

Throwaway experiments to run on real machines before building the feature. They live on a `spike/click-through` branch that is never merged.

**Shape of every spike:**
- A hidden command-line option, `--spike <name>`, read in `Program.cs` and passed to `MainWindow`, which runs the experiment after `OnOpened`. Without the option the app behaves as normal.
- Each spike logs what it does and sees to the console (`Console.WriteLine`), prefixed `[spike]`.
- Hard-coded and minimal: no settings, no menus, no tests. A spike that needs the mask computes it inline from the current image.
- The result of each spike is written into this plan (replacing "depends on spike …") before the related milestone starts.

| Spike | OS | Needs code | Decides |
|---|---|---|---|
| M0 | macOS | No (v0.2.0 build) | Whether Empty areas needs any macOS code. **Done: it does.** |
| M1 | macOS | `--spike mac-monitors` | Event-driven design or timer fallback |
| M2 | macOS | `--spike mac-pointer` | Whether Avalonia's pointer events cover the "accepts events" half |
| M3 | macOS | `--spike mac-toggle` | Whether the event-driven design is good enough to ship |
| W1 | Windows | `--spike win-styles` | Confirms the window isn't layered |
| W2 | Windows | `--spike win-everything` | How Everything works, and whether the composition mode must change |
| W3 | Windows | `--spike win-region` | Whether the window region works without flicker |
| L1 | Linux | `--spike x11-shape` | Whether shaping the outer window is enough |

### macOS

**M0: does it already work?** No code: use the v0.2.0 build.
- Put a round skin over a Finder window or a desktop icon, then click on a transparent corner of the clock, and on the clock face.
- **Record:** which window gets each click, for each of the three window positions.
- **Decides:** if transparent corners already pass clicks through, Empty areas needs no macOS code; skip M2 and M3.
- **Result (2026-12-06):** the click does not pass through. Empty areas needs macOS code; M1–M3 go ahead.

**M1: mouse monitors without permission.** `--spike mac-monitors`
- Install a global and a local monitor for mouse moved and dragged events using the hand-built block, and log each event's location, plus a count every second.
- Run it on macOS 14 and 15 from the AOT-published `.app` (not from a terminal, which may already have permissions).
- **Record:**
  - whether any permission prompt appears, or System Settings lists the app under Accessibility or Input Monitoring;
  - whether events arrive while another app is active, while the clock's own app is active, and with the clock On Desktop;
  - whether the block works after AOT publishing.
- **Decides:** event-driven macOS design (pass) or the timer fallback (fail).

**M2: Avalonia pointer events when inactive.** `--spike mac-pointer`
- Log Avalonia `PointerMoved`, `PointerEntered` and `PointerExited` on the clock window.
- Move the mouse over the clock while another app is active, after clicking another app's window, and with the clock On Desktop.
- **Record:** which events arrive in each case.
- **Decides:** whether `PointerMoved` covers the "window accepts events" half, or the monitors must cover both halves.

**M3: full toggle prototype.** `--spike mac-toggle`
- The whole Empty areas logic in one file: pointer events, monitors (or the timer, if M1 failed), re-check on each image, no change while a button is held.
- Over a Finder window: move the mouse onto the clock face quickly and click straight away, 20 times; drag the clock across its transparent corner; right-click the face.
- **Record:**
  - how many of the 20 quick clicks went to the window behind instead of the clock;
  - whether drags and the context menu always work;
  - Activity Monitor's energy impact with the clock idle for a minute, compared with the v0.2.0 build.
- **Decides:** whether the event-driven design is good enough to ship.

### Windows

**W1: window styles.** `--spike win-styles`
- Log `GetWindowLongPtr(GWL_EXSTYLE)` as hex, and the composition mode Avalonia picked.
- **Record:** whether `WS_EX_LAYERED` (0x80000) and `WS_EX_NOREDIRECTIONBITMAP` (0x200000) are set. Decompiling says: not layered, no redirection bitmap.
- **Decides:** confirms the starting point for W2.

**W2: layered and transparent.** `--spike win-everything`
- After 5 seconds, add `WS_EX_LAYERED`, call `SetLayeredWindowAttributes(hwnd, 0, 255, LWA_ALPHA)`, then add `WS_EX_TRANSPARENT`. After 20 more seconds, remove `WS_EX_TRANSPARENT`.
- Run it twice: with Avalonia's default composition, and with `Win32PlatformOptions.CompositionMode = [RedirectionSurface]` set in `Program.cs`.
- **Record:**
  - whether the clock keeps drawing correctly once layered (transparent background, smooth edges, no black or white box, second hand still moving);
  - whether clicks pass through while transparent, and come back after.
- **Decides:** how Everything works on Windows, and whether the composition mode has to change. That would affect the whole app, so check the Settings and Preview windows too.

**W3: window region.** `--spike win-region`
- On each new image, compute the mask; when it changed, call `SetWindowRgn` with it.
- Use a round skin with a visible second hand. Run it with the clock in each window position, including On Desktop (its `WM_WINDOWPOSCHANGING` hook is active then).
- **Record:**
  - flicker or clipped hands as the second hand moves (screen-record at 60 fps and step through);
  - whether a click on a transparent corner reaches the window behind, and whether dragging and the context menu still work on the face;
  - whether the region stays right after dragging the clock between monitors with different scaling, and after Bigger and Smaller;
  - CPU use in Task Manager compared with the v0.2.0 build.
- **Decides:** the Empty areas design on Windows (pass), or a less frequent update / the [legacy approach](#legacy-approach) (fail).

### Linux

**L1: input shape.** `--spike x11-shape`
- On each new image, compute the mask; when it changed, set it as the `ShapeInput` of the outer XID. After 30 seconds, set an empty shape (Everything); after 20 more seconds, set the mask again.
- Run it under KWin on X11, KWin on Wayland (XWayland), GNOME on X11, and GNOME on Wayland.
- **Record:**
  - whether a click on a transparent corner reaches the window behind, and whether dragging and the context menu still work on the face;
  - whether all clicks pass through during the empty-shape phase, and work again after it;
  - `xwininfo -tree -id <xid>`: whether there is a child render window, and whether clicks over it follow the parent's shape.
- **Decides:** whether shaping the outer window is enough, or the child window needs it too.

### All platforms

After the platform spikes pass, leave the clock idle for a minute in Empty areas mode and compare CPU and energy with the v0.2.0 build (Task Manager, Activity Monitor's energy impact, `powertop`). A difference you can see means the mask is being recomputed or applied too often.

---

## Milestones

0. **Spikes.** M0 is done (clicks don't pass through on macOS). Next: W1–W3, M1–M3 and L1 on real machines. Write the results into this plan.
1. **Shared native code.** Move the interop out of the layer services into `User32.cs`, `ObjC.cs` and `X11Display.cs`. No behaviour change; build, tests, and On Desktop still working on Linux.
2. **Settings, view model, menus, AlphaMask.** Everything except native code, with `NullClickThroughService` on all platforms. Tests first:
   - settings load and save, unknown values fall back to `EmptyAreas`;
   - the view model toggle and check mark;
   - `ClockTrayTests` for the new item;
   - `AlphaMask` tests;
   - Everything not applied when there's no tray.
3. **Linux X11.** Following L1; testable here.
4. **Windows.** Following W1–W3.
5. **macOS.** Following M0–M3.

## Manual test checklist

For each platform:

- [ ] Empty areas: clicking a transparent corner of a round skin reaches the window or desktop behind; dragging and the right-click menu work on the clock face
- [ ] Empty areas: after resizing (Bigger, Smaller) and changing skin, the clickable area still matches the clock
- [ ] Empty areas: no flicker as the second hand moves (Windows especially)
- [ ] Empty areas (macOS): a drag that starts on the face and crosses a transparent pixel keeps going
- [ ] Everything: no click reaches the clock; the tray item turns it off again
- [ ] Everything with no tray (plain GNOME): the menu item isn't shown, and a saved Everything starts as Empty areas
- [ ] Both modes combined with each window position (Always on Top, Normal, On Desktop)
- [ ] The mode survives a restart
