# TODO List - CodeMade Clock

## Next up

- [ ] feat: Window Management - Click-through mode (see `click-thru.md`)
- [ ] feat: Window Management - Always on bottom: keep the clock behind other windows (see `always-on-bottom.md`)
- [ ] test: System Integration - Start at login: implemented, needs a run from a real AppImage, on Windows and on macOS
- [ ] chore: CI/CD - Build and test on pushes to `main` and on PRs (`release.yml` only runs on tags and other branches, and publishes a release each time)

## Known limitations

- [ ] feat: System Integration - Tray is only tested on KDE. Plain GNOME has no tray without the AppIndicator extension, so the clock shows no icon and stays in the taskbar. GNOME with AppIndicator may also hide the clock from the overview and Alt+Tab. Cinnamon needs `xapp-sn-watcher`, and if it doesn't report a tray host the clock stays in the taskbar alongside the icon. Windows and macOS have not been run yet.

## Later

- [ ] feat: Display - Date and day of week (timed layers and text only use the time of day)
- [ ] feat: Display - 12/24 hour user setting (currently per skin, via `Is24Hours`)
- [ ] feat: Display - Smooth/ticking seconds user setting (currently per skin, via `Smooth`)
- [ ] feat: Updates - Install updates from the app (currently only notifies and links to the release)
- [ ] feat: Skins - Search/filter, favorites and recent skins in settings
- [ ] feat: Developer - Hot-reload for skin development in main window (exists in preview)
- [ ] feat: System Integration - Wake from sleep detection (check whether the clock actually misbehaves first)
- [ ] chore: Code Quality - Add EditorConfig file
- [ ] chore: Dependencies - Add Dependabot configuration
- [ ] chore: Documentation - Create CHANGELOG.md (optional, release notes are generated from commits)
