# 🎮 Zoom Out Mod - Among Us

A professional-grade **Zoom Out Mod** for **Among Us** using **Mira API 4.0** and **Toum 1.6.0**.

## ✨ Features

- ✅ **END Key Toggle**: Press `END` to zoom in/out instantly
- ✅ **Crew & Impostor Support**: Works for all roles
- ✅ **File-Based Security**: Only functions if DLL is properly installed
- ✅ **Smooth Zoom**: 3.5x (default) → 10x (zoomed out)
- ✅ **No External Connections**: Completely standalone
- ✅ **Mira API 4.0 Compatible**: Works with latest Mira framework
- ✅ **Toum 1.6.0 Tested**: Fully compatible with Toum client

## 📦 Installation

### Step 1: Download the DLL
- Download `ZoomOutMod.dll` from the releases

### Step 2: Locate Plugin Folder
Navigate to: `%APPDATA%\Roaming\Toum\plugins\`

### Step 3: Place DLL
Copy `ZoomOutMod.dll` into the `plugins` folder

### Step 4: Restart Toum
- Close and reopen Toum 1.6.0
- The mod will load automatically

## 🎮 How to Use

1. **Launch Among Us** (via Toum 1.6.0)
2. **Press END key** to toggle zoom
3. **Press END again** to return to normal zoom

## ⚙️ Configuration

To adjust zoom levels, edit these values in `ZoomOutMod.cs`:

```csharp
private float defaultZoom = 3.5f;   // Default zoom
private float zoomedOut = 10f;      // Zoomed out level
```

## 📋 Compatibility

| Component | Version | Status |
|-----------|---------|--------|
| Mira API | 4.0 | ✅ Supported |
| Toum | 1.6.0 | ✅ Supported |
| Among Us | Latest | ✅ Compatible |
| .NET | 6.0+ | ✅ Required |

**Version**: 1.0.0  
**Author**: chef457