# GPT's Zoom to Cursor by X_Bean_X

## Version 1.3.4

Fixed weak automatic tilt and uneven mouse-wheel zoom after the game refreshes its input settings. Your camera options and key bindings stay the same.

[Download the Windows package](https://github.com/X-X-Bean-X-X/GPTsZoomToCursor/releases/tag/v1.3.4)

Click the Zoom to Cursor thumbnail in the upper-left toolbar to change any of the three camera options. The toolbar and the Options page use the same saved settings.

[Subscribe on Paradox Mods](https://mods.paradoxplaza.com/mods/165172/Windows)

## Settings

Open **Options > GPT's Zoom to Cursor**.

- **Enable mod** — on by default. Wheel zoom-in moves toward terrain/water beneath the cursor.
- **Zoom out from cursor** — off by default. Enable to anchor zoom-out to the cursor too.
- **Enable automatic camera tilt** — off by default. Smoothly tilts toward straight down while zooming in, reaching 90 degrees at the closest zoom. Zoom-out retraces the transition. Manual angle changes establish a new starting angle.

While enabled, the mod removes the native zoom-dependent minimum-angle restriction. Physical camera limits and terrain collision remain. Without zoom input, the mod does not drive the angle.

## Build

Windows, a licensed Cities: Skylines II installation and its official modding toolchain are required. Game/Unity assemblies are not redistributed here. Version 1.3.4 was built against game 1.7.0f1.

The official toolchain supplies `CSII_MANAGEDPATH`, `CSII_MODPOSTPROCESSORPATH`, and `CSII_UNITYMODPROJECTPATH`. Make these available in your PowerShell environment. Use a .NET Framework-compatible Roslyn `csc.exe` supporting C# 9 or later; pass its path as `-Compiler` or set `CSC_PATH`.

```powershell
.\Build.ps1 -Compiler 'C:\path\to\roslyn\csc.exe'
.\Test.ps1 -Compiler 'C:\path\to\roslyn\csc.exe'
```

Build output is under `build/package`. Build.ps1 runs the official ModPostProcessor; `-CompileOnly` skips post-processing and is not a ready-to-install build. No script installs, publishes or modifies a city.

## Verification and limits

Version 1.3.4 passed the official Windows post-processor, 1,608 geometry and camera checks, and five input history checks. The regression test replaces input processors inside an existing array and checks that reading the zoom input preserves their state. The previous code failed this test.

In a live 1.3.3 session, refreshing stale input references restored smooth automatic tilt. After the refresh, the predicted zoom matched the measured zoom within tolerance on all 2,058 sampled frames with active cursor correction. The 1.3.4 change automates that refresh. The live recovery test used the previous binary.

Normal gameplay camera and mouse-wheel use are the intended scope. Cursor targeting uses terrain/water, not individual rooftops. Menus, alternate cameras, legacy camera mode and Editor behavior have separate handling. Near-horizontal views, collisions and map boundaries can prevent exact cursor anchoring.

No Harmony or companion mod is required. The mod does not make network requests or write city data. Settings are saved through the game's settings API. Reflection is used to preserve native input smoothing and temporarily adjust camera behavior; see NativeInputPeek.cs and AutomaticTilt.cs.

The [release manifest](listing/manifest.json) lists the runtime file hashes. Debug symbols and test sources are excluded from the download.
