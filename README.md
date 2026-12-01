# Umi WIFI Panel

A lightweight Windows tray app that shows live network activity through Wi-Fi-style arcs or bars. Hovering or clicking the tray icon fades in a small panel with current speeds and session totals.

## Options

Right-click the tray icon and choose **Settings...**:

| Option | Description |
| --- | --- |
| **Speed unit** | Show speeds in KB/s or MB/s. |
| **Icon style** | Curved arcs (Android-style) or vertical bars. |
| **Update interval** | Refresh rate from 250 to 5000 ms. |
| **Also monitor Ethernet** | Include active Ethernet adapters, not just Wi-Fi. |
| **Start automatically with Windows** | Launch the app when you sign in. |

The tray menu also has quick toggles for **Start with Windows**, **Monitor Ethernet**, and **Exit**.

Settings are saved to `%AppData%\UmiWifiPanel\settings.cfg`.

## Build the EXE

Requirements: Windows 10/11 with .NET Framework 4.x.

From the project folder, run:

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

The script compiles all files in `src\` and creates:

```
dist\UmiWifiPanel.exe
```

It uses the built-in compiler at `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe` and embeds the icon and Rubik fonts from `assets\`.

## Run

Launch `dist\UmiWifiPanel.exe`. No administrator privileges are required.
