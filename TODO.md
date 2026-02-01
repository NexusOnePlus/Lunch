# Lunch Launchpad - TODO

# Shortcuts:
# Cmd/Ctrl+Enter - Toggle todo box
# Alt+D - Mark as done (✔)
# Alt+C - Mark as cancelled (✘)
# Alt+S - Toggle start (enables timer)
# Cmd/Ctrl+Shift+A - Archive completed todos

# Symbols:
# ☐ Pending ✔ Done ✘ Cancelled

# Tags:
# @critical @high @low @today
# @est(2h) or @2h30m - Time estimates
# @started @done @lasted - Auto timekeeping

---

## Journey to v1.0.0-beta.1

### Core Functionality (DONE)
✔ App discovery from shell:AppsFolder @done(26-01-03 15:35)
✔ Icon extraction for Win32 apps @done(26-01-03 15:35)
✔ Icon extraction for UWP apps with AUMID prefix @critical @done(26-01-03 15:35)
✔ Basic pagination system @done(26-01-03 15:35)
✔ Launch Win32 apps @done(26-01-03 15:35)
✔ Launch UWP apps via explorer @done(26-01-03 15:35)
✔ ESC key to close @done(26-01-03 15:35)
✔ Maximized window (respects taskbar) @done(26-01-03 15:35)
✔ Semi-transparent background to show wallpaper @done(26-01-03 15:35)

### UI/UX Improvements
☐ Touchpad gestures for page navigation @critical @today
  ☐ Two-finger swipe left/right to change pages @est(3h)
  ☐ Smooth page transition animations @est(2h)
  ☐ Momentum/inertia scrolling @est(2h)
☐ Better page indicator design @today @est(1h)
  ☐ Dots instead of text "1/5"
  ☐ Animated dot transitions
  ☐ macOS-style dot indicators (filled = current)
☐ App icon hover effects @today @est(1h)
  ☐ Scale animation on hover
  ☐ Glow/shadow effect
  ☐ App name tooltip/label
☐ Smooth app launch animations @est(2h)
  ☐ Bounce/zoom effect when clicking
  ☐ Fade out launchpad when launching app
☐ Search bar implementation @high @est(4h)
  ☐ Top search box (like macOS)
  ☐ Filter apps as you type
  ☐ Highlight matching letters
  ☐ Focus on search with '/' or Cmd+F

### Layout & Organization
☐ Drag and drop to reorder apps @critical @est(6h)
  ☐ Detect drag start
  ☐ Show dragged item preview
  ☐ Drop target visualization
  ☐ Persist new layout to JSON
  ☐ Smooth rearrange animation
☐ Folders/Groups support @critical @est(8h)
  ☐ Create folder by dragging app onto another
  ☐ Folder icon with app icons inside
  ☐ Open folder animation (zoom in)
  ☐ Folder name editing
  ☐ Drag apps in/out of folders
  ☐ Nested folders support
☐ Custom page layouts @high @est(4h)
  ☐ Add/remove pages manually
  ☐ Empty page placeholder
  ☐ Page reordering
☐ Grid customization @est(2h)
  ☐ Adjustable columns/rows (5x4, 6x4, 7x5, etc.)
  ☐ Save grid preferences
  ☐ Dynamic grid based on screen resolution

### Visual Polish
☐ Background effects @high @est(3h)
  ☐ Blur effect on wallpaper (Windows Acrylic/Mica)
  ☐ Adjustable transparency level
  ☐ Dark/light mode support
  ☐ Custom background colors
☐ Icon rendering improvements @est(2h)
  ☐ Icon badges (for notifications)
  ☐ Icon shadows/depth
  ☐ Smooth icon loading (fade in)
  ☐ Placeholder icon while loading
☐ Animations & transitions @est(4h)
  ☐ Page flip animation
  ☐ App grid entrance animation
  ☐ Stagger icon appearance
  ☐ Smooth fade in/out

### Widgets & Extensions
☐ Widget support @est(8h)
  ☐ Clock widget
  ☐ Calendar widget
  ☐ Weather widget
  ☐ System info widget (CPU/RAM/Disk)
  ☐ Custom widget sizes (1x1, 2x2, 2x1, etc.)
  ☐ Drag and drop widgets onto grid
☐ Web app shortcuts @est(3h)
  ☐ Add custom URL shortcuts
  ☐ Favicon as icon
  ☐ Open in default browser

### Settings & Preferences
☐ Settings window @high @est(6h)
  ☐ General settings (grid size, animations)
  ☐ Appearance (theme, transparency, blur)
  ☐ Hotkeys customization
  ☐ Apps blacklist/filter
  ☐ Auto-start on Windows login
☐ Hotkey configuration @critical @est(3h)
  ☐ Global hotkey to open Launchpad (Win+Space?)
  ☐ Custom keyboard shortcuts
  ☐ Disable conflicting shortcuts
☐ Multiple profiles @est(4h)
  ☐ Work/Personal/Gaming layouts
  ☐ Quick switch between profiles

### Performance & Optimization
☐ Lazy loading improvements @est(2h)
  ☐ Load only visible page icons
  ☐ Preload adjacent pages
  ☐ Unload far pages from memory
☐ Icon caching optimization @est(2h)
  ☐ Persistent disk cache
  ☐ Cache expiration/refresh
  ☐ Cache size limits
☐ Startup performance @est(2h)
  ☐ Faster initial load
  ☐ Background app scanning
  ☐ Incremental updates

### App Management
☐ Right-click context menu @high @est(3h)
  ☐ Open file location
  ☐ Pin to taskbar/desktop
  ☐ Uninstall app
  ☐ App properties
  ☐ Remove from launchpad
☐ App info panel @est(2h)
  ☐ App details (version, size, publisher)
  ☐ Recent usage stats
  ☐ Open with admin rights option
☐ Hidden apps management @est(2h)
  ☐ Show/hide specific apps
  ☐ System apps filter
  ☐ Duplicate apps detection

### Advanced Features
☐ Tags & categories @est(4h)
  ☐ Tag apps with custom labels
  ☐ Filter by category
  ☐ Auto-categorization
☐ Smart search @est(6h)
  ☐ Fuzzy matching
  ☐ Recent apps priority
  ☐ Usage frequency ranking
  ☐ Synonym support
☐ Launch statistics @est(3h)
  ☐ Track app launch frequency
  ☐ Most used apps section
  ☐ Recently launched apps
☐ Cloud sync @est(8h)
  ☐ Sync layout across devices
  ☐ Google Drive / OneDrive backup
  ☐ Export/import layout JSON

### Bug Fixes & Stability
☐ Handle missing app icons gracefully @today @est(1h)
☐ Fix icon extraction for legacy apps @est(2h)
☐ Handle app uninstall/updates @est(2h)
☐ Memory leak prevention @est(2h)
☐ Crash recovery @est(2h)
☐ Better error logging @est(1h)

### Platform Integration
☐ Windows 11 integration @est(4h)
  ☐ Snap layouts support
  ☐ Rounded corners (if desired)
  ☐ Windows 11 Mica material
☐ Taskbar icon @est(1h)
  ☐ System tray icon
  ☐ Quick actions menu
☐ File associations @est(2h)
  ☐ Open .lnk files
  ☐ Custom .lunch layout files

### Documentation & Distribution
☐ User documentation @est(4h)
  ☐ README.md
  ☐ Keyboard shortcuts guide
  ☐ FAQ
  ☐ Screenshot gallery
☐ Build & release @est(3h)
  ☐ Installer creation (WiX or Squirrel)
  ☐ Auto-updater
  ☐ Code signing
  ☐ GitHub releases

### Future Ideas (v2.0+)
☐ Multi-monitor support
☐ Virtual desktop integration
☐ Plugin system
☐ Custom themes/skins
☐ Live tiles (like Windows 10 Start)
☐ AI-powered app suggestions
☐ Voice control
☐ Mobile companion app

---

## Current Sprint (Week of 2026-01-03)
☐ Implement touchpad gestures @critical @today
☐ Improve page indicator UI @today
☐ Add drag & drop for app reordering @critical
☐ Create settings window skeleton @high

## Notes
- Icon extraction working perfectly with shell:AppsFolder\ prefix
- Total of 100 apps scanned successfully
- Performance is good, async icon loading works well
- Consider adding splash screen for first launch

## Known Issues
- None currently! 🎉

