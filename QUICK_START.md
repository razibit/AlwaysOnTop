# Quick Start Guide - Always On Top Manager

## For End Users

### Download & Run
1. Download `AlwaysOnTop.exe` from the release package
2. Double-click to run (no installation needed)
3. If Windows SmartScreen appears, click "More info" → "Run anyway"

### Basic Usage (30 seconds)

**Step 1: Refresh Window List**
- Click "🔄 Refresh Windows" button
- You'll see all open windows listed

**Step 2: Select Windows**
- Check the boxes next to windows you want to keep on top
- Example: Check "Chrome - Google" and "Notepad"

**Step 3: Set Priorities**
- Enter priority numbers in the "Priority" column
  - **1** = Highest (stays on top of everything)
  - **2** = Below priority 1, above priority 3
  - **3+** = Lower priorities
- Example: Chrome = 1, Notepad = 2

**Step 4: Apply**
- Click "✓ Apply Always On Top"
- Your windows now stay on top in priority order!

### Visual Example

```
Before:                          After (with AlwaysOnTop):
┌─────────────┐                 ┌─────────────┐
│  Browser    │                 │  Notepad    │ ← Priority 1 (always visible)
│  (active)   │                 ├─────────────┤
└─────────────┘                 │  Browser    │ ← Priority 2 (below notepad)
┌─────────────┐                 ├─────────────┤
│  Notepad    │                 │  Other Apps │ ← Normal windows
│  (behind)   │                 └─────────────┘
└─────────────┘
```

### Tips & Tricks

✓ **Use Case: Keeping Notes Visible While Working**
- Priority 1: Notepad (your notes)
- Priority 2-3: Work applications
- Result: Notes always visible in corner

✓ **Use Case: Video on Top While Gaming**
- Priority 1: VLC Player (small window, corner)
- Priority 2+: Other apps
- Result: Watch video while playing

✓ **Use Case: Monitoring Dashboard**
- Priority 1: Resource Monitor
- Priority 2: Task Manager
- Result: Always see system stats

### Common Questions

**Q: Do I need to keep the app running?**
A: Yes, minimize it to taskbar. It runs in the background to maintain window order.

**Q: How do I remove always-on-top?**
A: Select the window, click "Remove Selected"

**Q: Can I change priorities later?**
A: Yes! Change the number and click "Apply" again.

**Q: What if two windows have the same priority?**
A: They'll both stay on top, but their order relative to each other is unpredictable.

---

## For Developers

### Build in 1 Command
```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

### Run from Source
```powershell
dotnet run
```

### Modify & Test
1. Edit `MainWindow.xaml` for UI changes
2. Edit `Services/WindowManager.cs` for logic changes
3. Press F5 in Visual Studio to debug

---

## For System Administrators

### Deploy Across Network
```powershell
# Copy to network share
Copy-Item AlwaysOnTop.exe \\fileserver\apps\

# Create shortcut on user desktops
$WshShell = New-Object -comObject WScript.Shell
$Shortcut = $WshShell.CreateShortcut("$env:USERPROFILE\Desktop\AlwaysOnTop.lnk")
$Shortcut.TargetPath = "\\fileserver\apps\AlwaysOnTop.exe"
$Shortcut.Save()
```

### Group Policy Deployment
1. Copy exe to `\\domain\SYSVOL\domain\scripts\`
2. Create GPO: User Configuration → Scripts → Logon
3. Add `AlwaysOnTop.exe` as startup script

### Security Whitelist
Add to antivirus exclusions:
- **File**: `AlwaysOnTop.exe`
- **Publisher**: (your code signing certificate)
- **SHA-256**: (hash of exe file)

### Command Line Options (Future)
```powershell
# Start minimized to tray
AlwaysOnTop.exe --minimized

# Apply saved profile
AlwaysOnTop.exe --profile "Work Setup"

# Run as service
AlwaysOnTop.exe --service
```

---

## Troubleshooting

### Issue: App won't start
**Solution**:
1. Check Windows version (requires Windows 10 1809+)
2. Run as Administrator if managing admin windows
3. Check antivirus hasn't blocked it

### Issue: Windows not staying on top
**Solution**:
1. Click "Refresh Windows" to reload
2. Ensure priority numbers are set (1, 2, 3...)
3. Check the window still exists (not closed)

### Issue: "Access Denied" errors
**Solution**:
- Right-click `AlwaysOnTop.exe` → "Run as administrator"
- Some protected windows require admin rights

### Issue: High CPU usage
**Solution**:
- Reduce number of managed windows (< 20 recommended)
- Check for misbehaving applications that constantly change focus

### Issue: Can't see my fullscreen game
**Solution**:
- Games in exclusive fullscreen mode cannot be overlaid
- Change game to "Borderless Windowed" mode in settings

---

## System Requirements

| Requirement | Minimum | Recommended |
|-------------|---------|-------------|
| OS | Windows 10 (1809) | Windows 11 |
| RAM | 100 MB | 200 MB |
| CPU | Any modern CPU | N/A |
| Disk Space | 80 MB | 100 MB |
| .NET Runtime | Not required (self-contained) | N/A |

---

## Keyboard Shortcuts (Planned)

| Shortcut | Action |
|----------|--------|
| Ctrl+R | Refresh window list |
| Ctrl+A | Apply always-on-top |
| Ctrl+X | Remove selected |
| Ctrl+Q | Quit application |
| F5 | Refresh window list |

---

## Advanced Usage

### Scenario: Multi-Monitor Setup
1. Identify windows on Monitor 1
2. Assign priorities 1-10
3. Identify windows on Monitor 2
4. Assign priorities 11-20

**Result**: Windows stay organized per monitor (mostly).

### Scenario: Streaming Setup
```
Priority 1: OBS Studio (overlay)
Priority 2: Chat window
Priority 3: Music player
Priority 4+: Games/content
```

### Scenario: Development Environment
```
Priority 1: Debugger watch window
Priority 2: Documentation browser
Priority 3: Code editor
Priority 4: Terminal/console
```

---

## Getting Help

- **Documentation**: See `README.md` for full details
- **Build Issues**: See `BUILD.md`
- **Technical Details**: See `TECHNICAL_DETAILS.md`
- **GitHub Issues**: (if project is published)

---

**Pro Tip**: Assign priorities in increments of 10 (10, 20, 30...) so you can insert windows between them later without renumbering everything!
