# Always on Bottom ("on desktop")

## Context

A common request for the clock is to show it only on the desktop: behind every other window, the opposite of always on top. The clock gets three positions:

- **Always on top** (default, as today)
- **Normal**: an ordinary window, as when "Always on Top" is unticked today
- **On desktop**: the clock stays behind all other windows

This is the simple version. The clock is kept at the bottom of the window stack, but it is not attached to the desktop itself. So "Show desktop" (Win+D on Windows, and the same feature on some Linux desktops) hides it along with every other window. The tray icon and a new tray menu item bring it back.

Avalonia only offers `Topmost`, so keeping the window at the bottom needs a little native code per platform, like [click-through](click-thru.md).

---

## Settings

`ZPositionType` in `src/CodeMade.ClockLib/ISettings.cs` already has `AlwaysOnTop`, `Normal` and `AlwaysOnBottom`. Today the view model only writes the first two, so existing settings files need no migration.

- The settings file stores the enum as a number: `AlwaysOnTop` = 0, `Normal` = 1, `AlwaysOnBottom` = 2. Give the members these values explicitly so that reordering them can't change what old files mean.
- When loading, an unknown value falls back to `AlwaysOnTop`, the default.

## View model (`src/CodeMade.ClockLib/MainWindowViewModel.cs`)

- Replace the `AlwaysOnTop` bool with a `ZPositionType Position` property, loaded from and saved to `_settings.ZPosition` (replacing `AlwaysOnTop` in the `WhenAnyChanges` that calls `UpdateSettings()`).
- Replace `ToggleOnTop()` with `SetPosition(ZPositionType)`, plus `IsAlwaysOnTop`, `IsNormal` and `IsOnDesktop` bools for the menu check marks, raised whenever `Position` changes.

## Menus

- Context menu (`MainWindow.axaml`) and tray menu (`ClockTray.cs`): replace the "Always on Top" check item with three radio items in a group, "Always on Top", "Normal" and "On Desktop" (`ToggleType = Radio`), followed by a separator. A "Position" submenu would hide the most used setting one level down, so keep them at the top level.
- `ClockTray` gets a `Position` property in place of `AlwaysOnTop`, which sets the three check marks, and `ClockTrayActions.ToggleOnTop` becomes `SetPosition(ZPositionType)`.
- Tray menu: add **"Show Clock"** as the first item. It brings the clock back after "Show desktop" or from behind other windows, and then puts it back where it belongs (see [Bringing the clock back](#bringing-the-clock-back)). This matters for "Normal" too: when the tray icon is visible the clock is hidden from the taskbar, so the tray is the only way to find it.
- Clicking the tray icon itself does the same (`TrayIcon.Clicked`). On macOS a click opens the menu instead, which is fine because the clock is never hidden there.

---

## Service

```
src/CodeMade.Clock.App/Platform/
  IWindowLayerService.cs            ← interface
  WindowLayerServiceFactory.cs      ← picks the implementation for the platform
  Windows/WindowsWindowLayerService.cs
  MacOS/MacOsWindowLayerService.cs
  Linux/X11WindowLayerService.cs
  NullWindowLayerService.cs         ← Topmost only, for anything else
```

```csharp
public interface IWindowLayerService : IDisposable
{
    /// Puts the window on top of all other windows, among them, or behind them.
    void Apply(ZPositionType position);

    /// Shows the window after "Show desktop" hid it, then applies the current position again.
    void BringBack();
}
```

Each implementation is created with the `Window`, and gets its native handle from `TryGetPlatformHandle()` once the window has opened.

### MainWindow (`MainWindow.axaml.cs`)

- **Binding:** remove the `Topmost` binding from `MainWindow.axaml`. The service sets `Topmost` itself, because it has to clear it before going to the bottom.
- **`OnOpened`:** create the service, then call `Apply` with the current setting.
- **`OnModelPropertyChanged`:** call `Apply` again when `Position` changes.
- **Tray:** "Show Clock" and the tray icon click both call `BringBack()`.
- **`OnClosed`:** dispose the service.

---

## Platform implementations

### Windows

- **Always on top:** `Topmost = true`, as today. **Normal:** `Topmost = false`, as today.
- **On desktop:**
  - Set `Topmost = false`, then `SetWindowPos(hwnd, HWND_BOTTOM, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE)`.
  - Add a window procedure hook with `Win32Properties.AddWndProcHookCallback`. On `WM_WINDOWPOSCHANGING`, set `WINDOWPOS.hwndInsertAfter = HWND_BOTTOM` unless `SWP_NOZORDER` is set, so nothing can raise the clock.
  - In the same hook, answer `WM_MOUSEACTIVATE` with `MA_NOACTIVATE`, so clicking the clock doesn't bring it forward.
  - Check that dragging (`BeginMoveDrag`) and the context menu still work with `MA_NOACTIVATE`. If they don't, only skip activation and rely on the `WM_WINDOWPOSCHANGING` rule.
- Switching to another position removes the hook's rules first, then sets `Topmost`.

### macOS

- **On desktop:** set the `NSWindow` level to `CGWindowLevelForKey(kCGDesktopIconWindowLevelKey)` via `objc_msgSend(window, "setLevel:", level)`. Add `NSWindowCollectionBehaviorCanJoinAllSpaces | Stationary | IgnoresCycle` to `collectionBehavior`, so the clock shows on every Space, stays put during Mission Control and Show Desktop, and is skipped by Cmd+` window cycling.
- **Always on top / Normal:** restore the normal level and collection behaviour, then set `Topmost`.
- **Getting the window:** `TryGetPlatformHandle()` returns the `NSView`; get the window with `objc_msgSend(view, "window")` (see [click-through](click-thru.md)).
- Avalonia may set the window level itself when `Topmost` changes, so always set `Topmost` first and the level second.
- `BringBack()` only needs `Show()`: Show Desktop doesn't hide windows at the desktop icon level.

### Linux (X11, and XWayland on Wayland sessions)

- The app uses Avalonia's X11 backend (`UsePlatformDetect`), so the same code runs on Wayland sessions through XWayland.
- **On desktop:** set `Topmost = false` (Avalonia removes `_NET_WM_STATE_ABOVE`), then send the window manager an EWMH `_NET_WM_STATE` client message:
  - The window is the window's XID, `data.l` is `[1 /* add */, _NET_WM_STATE_BELOW, 0, 1 /* normal app */, 0]`.
  - Send it to the root window with `SubstructureRedirectMask | SubstructureNotifyMask`.
  - Use a `Display*` from `XOpenDisplay(null)`, kept for the service's lifetime. The XID is the same across connections.
- **Always on top / Normal:** send the same message with `0 /* remove */`, then set `Topmost`.
- Send the message after the window is mapped (`OnOpened`), and again in `BringBack()` in case the window manager dropped the state while hiding the window.

### Other platforms

`NullWindowLayerService` sets `Topmost` and does nothing else, so "On Desktop" there behaves like "Normal".

---

## Bringing the clock back

`BringBack()` shows and activates the clock, then calls `Apply` again. A "Normal" clock stays in front of other windows, which is what "Show Clock" should do; an "On Desktop" clock goes back to the bottom.

- **Windows:** `Show()` and `Activate()` end "Show desktop" mode, then `Apply` pushes the clock to the bottom. The other windows stay minimised, so the clock is visible on the desktop.
- **Linux:** `Show()` and `Activate()`, if the desktop's "Show desktop" minimised the clock, then send `_NET_WM_STATE_BELOW` again.
- **No tray** (plain GNOME): the clock stays in the taskbar there, and clicking it in the taskbar brings it back the same way. On Windows the tray is always available, so this isn't needed there.

---

## Tests

- **Unit tests** (`CodeMade.ClockLib.Tests`, written first):
  - `SetPosition` saves each of the three positions, and exactly one of `IsAlwaysOnTop`, `IsNormal` and `IsOnDesktop` is true.
  - Settings files with `ZPosition` 0, 1 and 2 load as `AlwaysOnTop`, `Normal` and `AlwaysOnBottom`; an unknown value loads as `AlwaysOnTop`.
- **`ClockTrayTests`:** setting `Position` checks exactly one of the three items; the menu has a "Show Clock" item that runs its action.
- **Native code:** manual testing only.

## Manual test checklist

For each platform: Windows, macOS, Linux KDE (tested here), Linux GNOME with AppIndicator, Cinnamon.

- [ ] On desktop: other windows cover the clock, and it stays covered after clicking it, dragging it, and opening its context menu
- [ ] On desktop: the clock comes back after a restart
- [ ] Switching between all three positions in any order takes effect straight away
- [ ] Normal: clicking the clock brings it in front of other windows, as today
- [ ] "Show desktop" (Win+D on Windows): note whether the clock stays or hides; if it hides, "Show Clock" and clicking the tray icon bring it back (behind other windows for On Desktop, in front for Normal)
- [ ] macOS: the clock shows on every Space and stays put in Mission Control
- [ ] An old settings file with "Always on Top" unticked opens with "Normal" checked
