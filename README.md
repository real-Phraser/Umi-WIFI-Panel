<div align="left">

[ فارسی](README-FA.MD)

</div>


<div align="center">

<img src="UWP LOGO.png" width="96" alt="UWP LOGO.png"/>

# Umi WIFI Panel

[![Windows](https://img.shields.io/badge/Windows-0078d4?style-logo=gitpod)](https://gitpod.io/#https://github.com/amnezia-vpn/amnezia-client)

---

A lightweight utility for Windows 10 and 11 that displays real-time network activity in the System Tray. Hovering over the application icon displays a compact panel showing download and upload speeds, along with total data transferred during the current session.

---

<div align="left">

## Features

- Displays network activity in the System Tray using an Android-style Wi-Fi icon
- Displays network activity levels in four states based on traffic
- Supports two icon styles:
  - Curved Arcs (Android-style)
  - Vertical Bars
- Real-time download and upload speed monitoring
- Displays total downloaded and uploaded data during the current application session
- Displays the name of the active network adapter
- Supports Wi-Fi adapters, with an option to monitor Ethernet connections
- Displays the panel in the bottom-right corner of the primary display
- Automatically adapts the panel theme to the Windows light or dark theme
- Supports KB/s and MB/s speed units
- Adjustable update interval from 250 to 5000 milliseconds
- Option to launch automatically when Windows starts
- Saves user preferences
- Uses the Rubik font embedded directly into the application
- Custom Umi WIFI Panel application icon

## Application Settings

To access the settings:

1. Right-click the application icon in the System Tray.
2. Select **Settings...**.
3. Adjust the desired options and click OK.

Available settings:

| Option | Description |
|---|---|
| Speed unit | Select KB/s or MB/s |
| Icon style | Choose between Curved Arcs and Vertical Bars |
| Update interval | Set the refresh interval between 250 and 5000 milliseconds |
| Start with Windows | Launch the application automatically when Windows starts |
| Monitor Ethernet | Enable monitoring of Ethernet adapters |

## Traffic Calculation

Network information is retrieved from actual Windows network interface statistics.

- Download and upload speeds are calculated from the difference between received and sent byte counters across consecutive samples.
- Total download and upload data are calculated from the time the application starts.
- When the active adapter changes or reconnects, sampling starts again from a new baseline.
- Total traffic is session-based and resets when the application exits.
- The application icon indicates network activity, not Wi-Fi signal strength.

## Building from Source

### Requirements

- Windows 10 or Windows 11
- .NET Framework 4.x
- C# compiler included with .NET Framework

### Build the Application

Open PowerShell in the project root directory, where `build.ps1` is located, and run:

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

The executable will be generated at:

```text
dist\UmiWifiPanel.exe
```

The build script removes previously generated executable files from the `dist` directory before creating the new build.

### Application Icon and Font

- The application icon is loaded from `assets/umi-wifi.ico`.
- The Rubik font is embedded into the executable as an Embedded Resource using the font files in the `assets` directory.
- Installing Rubik separately on Windows is not required.

## Technologies and Dependencies

- C#
- Windows Forms
- .NET Framework 4.x
- System.Net.NetworkInformation
- Windows Registry for startup configuration
- GDI+ for icon and panel rendering

## Settings Storage

Application settings are stored at:

```text
%AppData%\UmiWifiPanel\settings.cfg
```

The Windows startup entry is registered at:

```text
HKCU\Software\Microsoft\Windows\CurrentVersion\Run
```

## License

This repository contains the application source code and the resources required to build it.

The Rubik font is subject to its original license and terms of use.
