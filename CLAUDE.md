# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

BlueMuse is a Windows application that streams data from Muse EEG headsets via LSL (Lab Streaming Layer). It supports Muse 2016, Muse 2, Muse S, and Smith Lowdown Focus glasses with EEG, PPG, accelerometer, gyroscope, and telemetry data.

## Architecture

The project consists of four main components:

**1. BlueMuse.App** ([BlueMuse.App/BlueMuse.App.csproj](BlueMuse.App/BlueMuse.App.csproj))
- UWP (Universal Windows Platform) app targeting Windows 10+ (min version 10.0.16299.0)
- Handles Bluetooth device discovery and management via [BluetoothManager.cs](BlueMuse.App/Bluetooth/BluetoothManager.cs)
- Provides UI for user interaction ([MainPage.xaml](BlueMuse.App/Pages/MainPage.xaml))
- Manages device data models in [MuseManagement](BlueMuse.App/MuseManagement/) (EEG, PPG, accelerometer, gyroscope, telemetry)
- Communicates with LSLBridge via AppService (IPC) through [AppServiceManager.cs](BlueMuse.App/AppService/AppServiceManager.cs)
- Persists user settings via [AppSettings.cs](BlueMuse.App/Settings/AppSettings.cs)

**2. LSLBridge** ([LSLBridge/LSLBridge.csproj](LSLBridge/LSLBridge.csproj))
- .NET Framework 4.6.1 Win32 desktop application
- Runs in unrestricted network environment to handle LSL streaming (UWP apps have network isolation restrictions)
- Receives commands from BlueMuse.App via AppService and controls LSL streams
- Contains LSL bindings in [LSL/LSL.cs](LSLBridge/LSL/LSL.cs) and stream management in [LSL/LSLStream.cs](LSLBridge/LSL/LSLStream.cs)
- Uses liblsl32.dll (Lab Streaming Layer native library)
- Embedded via Costura.Fody (see [LSLBridge.csproj](LSLBridge/LSLBridge.csproj))

**3. NativeHelpers** ([NativeHelpers/NativeHelpers.vcxproj](NativeHelpers/NativeHelpers.vcxproj))
- C++/CLI bridge for Windows APIs not available via .NET
- Compiled separately and included in both projects

**4. BlueMuse (Packaging)** ([BlueMuse/BlueMuse.wapproj](BlueMuse/BlueMuse.wapproj))
- Windows Application Packaging project for creating the AppxBundle
- Handles certificate signing and distribution

### Data Flow
1. User interacts with BlueMuse.App UI
2. BluetoothManager discovers and connects to Muse devices
3. Device data is modeled in MuseManagement classes and exposed via MainPageVM.cs
4. When user starts streaming, BlueMuse.App sends commands to LSLBridge via AppService
5. LSLBridge opens LSL streams and receives data from Muse devices
6. Settings (timestamp formats, channel types, enabled data streams) are persisted and transmitted via AppService

## Development Environment

### Prerequisites
- Visual Studio 2019 or later (Community edition sufficient)
- Windows 10 SDK (included with Visual Studio)
- UWP development tools
- .NET Framework 4.6.1 Developer Pack

### Building

**Debug Build**
```powershell
msbuild BlueMuse.sln /p:Configuration=Debug /p:Platform=x86
```

**Release Build**
```powershell
msbuild BlueMuse.sln /p:Configuration=Release /p:Platform=x86
```

**Build in Visual Studio**
- Open `BlueMuse.sln` in Visual Studio
- Select Configuration (Debug/Release) and Platform (x86/x64/ARM)
- Build > Build Solution (Ctrl+Shift+B)

### Supported Platforms
- **x86** (32-bit): Primary platform
- **x64** (64-bit): Supported
- **ARM**: For future device expansion
- **AnyCPU**: LSLBridge only

### Running the App

For **Debug** builds from Visual Studio:
1. Set BlueMuse.App as startup project (right-click > Set as Startup Project)
2. Press F5 or Debug > Start Debugging
3. The UWP app will deploy and launch; LSLBridge will be built separately

For **Release** deployment:
1. Build > Publish BlueMuse (from the packaging project)
2. Run the generated `InstallBlueMuse.ps1` PowerShell script to install the certificate and app

### Testing Strategy

**Manual Testing** (no automated test suite currently)
- Test Bluetooth discovery by toggling devices on/off
- Test streaming with different device models (Muse 2016, Muse 2, Muse S, Smith Lowdown Focus)
- Verify each data stream type: EEG, PPG, accelerometer, gyroscope, telemetry
- Test AppService communication by monitoring Windows logs for errors
- Validate timestamp formats (BLUEMUSE, LSL_LOCAL_CLOCK_BLUEMUSE, LSL_LOCAL_CLOCK_NATIVE)
- Verify settings persistence across app restarts

**Debugging LSLBridge**
- LSLBridge logs are written to: `C:\Users\{Username}\AppData\Local\Packages\07220b98-ffa5-4000-9f7c-e168a00899a6...\LocalCache\Local\Logs\LSLBridge-Log-{Timestamp}.log`
- BlueMuse.App logs: `C:\Users\{Username}\AppData\Local\Packages\07220b98-ffa5-4000-9f7c-e168a00899a6...\LocalState\Logs\BlueMuse-Log-{Timestamp}.log`
- Logging is configured in [App.xaml.cs:34-41](BlueMuse.App/App.xaml.cs) using Serilog

## Key Files & Responsibilities

| File | Purpose |
|------|---------|
| [App.xaml.cs](BlueMuse.App/App.xaml.cs) | App lifecycle, logging setup, exception handling |
| [MainPage.xaml.cs](BlueMuse.App/Pages/MainPage.xaml.cs) | UI logic and event handlers |
| [MainPageVM.cs](BlueMuse.App/ViewModels/MainPageVM.cs) | ViewModel binding UI to Bluetooth/streaming state |
| [BluetoothManager.cs](BlueMuse.App/Bluetooth/BluetoothManager.cs) | Muse device discovery and BLE communication |
| [AppServiceManager.cs](BlueMuse.App/AppService/AppServiceManager.cs) | IPC layer for BlueMuse.App ↔ LSLBridge |
| [AppSettings.cs](BlueMuse.App/Settings/AppSettings.cs) | Settings persistence and management |
| [Muse.cs](BlueMuse.App/MuseManagement/Muse.cs) | Device data model and event aggregation |
| [MuseEEGSamples.cs](BlueMuse.App/MuseManagement/MuseEEGSamples.cs) | EEG packet handling |
| [MusePPGSamples.cs](BlueMuse.App/MuseManagement/MusePPGSamples.cs) | PPG (photoplethysmography) packet handling |
| [MuseAccelerometerSamples.cs](BlueMuse.App/MuseManagement/MuseAccelerometerSamples.cs) | Accelerometer packet handling |
| [MuseGyroscopeSamples.cs](BlueMuse.App/MuseManagement/MuseGyroscopeSamples.cs) | Gyroscope packet handling |
| [PacketConversion.cs](BlueMuse.App/Helpers/PacketConversion.cs) | Converts Muse BLE packets to sample data |
| [Timestamps.cs](BlueMuse.App/Helpers/Timestamps.cs) | Timestamp generation (multiple formats) |
| [LSL.cs](LSLBridge/LSL/LSL.cs) | LSL native library bindings |
| [LSLStream.cs](LSLBridge/LSL/LSLStream.cs) | LSL stream lifecycle management |
| [App.xaml.cs (LSLBridge)](LSLBridge/App.xaml.cs) | LSLBridge app startup and AppService message handling |

## Important Design Patterns

**1. Observable MVVM Pattern**
- [ObservableObject.cs](BlueMuse.App/Helpers/ObservableObject.cs) and [ObservableCollection.cs](BlueMuse.App/Helpers/ObservableCollection.cs) provide base classes for INotifyPropertyChanged
- Data flows from device models → ViewModel → XAML bindings

**2. AppService for UWP-to-Desktop IPC**
- BlueMuse.App (UWP) cannot access LSL network APIs due to sandbox restrictions
- AppServiceManager queues commands and sends them to LSLBridge when the connection is active
- See [AppService handler in LSLBridge/App.xaml.cs](LSLBridge/App.xaml.cs) for message receiving

**3. Packet Deserialization**
- Muse devices send BLE packets with sensor data in binary format
- [PacketConversion.cs](BlueMuse.App/Helpers/PacketConversion.cs) deserializes these into usable samples
- Each sensor type (EEG, PPG, etc.) has its own sample class with timestamp and channel data

**4. Settings Serialization**
- [AppSettings.cs](BlueMuse.App/Settings/AppSettings.cs) uses DataContractSerializer (see [DataContractSerializerExtension.cs](BlueMuse.App/Helpers/DataContractSerializerExtension.cs))
- Settings are persisted to the UWP app's LocalFolder

## Command Line Interface

BlueMuse exposes a URI protocol (`bluemuse://`) for external control. Examples:
- Start streaming first connected device: `start bluemuse://start?streamfirst=true`
- Stop all streams: `start bluemuse://stop?stopall`
- Change timestamp format: `start bluemuse://setting?key=primary_timestamp_format!value=LSL_LOCAL_CLOCK_BLUEMUSE`

See [README.md:16-94](README.md#command-line-interface) for full protocol documentation.

## Common Tasks

**Adding a new sensor type**
1. Create a new sample class in [MuseManagement/](BlueMuse.App/MuseManagement/) (e.g., MuseNewSensorSamples.cs)
2. Add deserialization logic in [PacketConversion.cs](BlueMuse.App/Helpers/PacketConversion.cs)
3. Add property to [Muse.cs](BlueMuse.App/MuseManagement/Muse.cs) and raise events
4. Update MainPageVM to expose the new data
5. Update [MainPage.xaml](BlueMuse.App/Pages/MainPage.xaml) to display it
6. Add setting toggle in [AppSettings.cs](BlueMuse.App/Settings/AppSettings.cs) to enable/disable the sensor

**Changing timestamp format**
- Logic in [Timestamps.cs](BlueMuse.App/Helpers/Timestamps.cs)
- Settings key in [TimestampFormats.cs](BlueMuse.App/Misc/TimestampFormats.cs)
- Propagated to LSLBridge via AppService message in BluetoothManager or MainPageVM

**Debugging Bluetooth issues**
- Check logs in AppData (paths above)
- Muse class raises ConnectionStatusChanged events - subscribe in ViewModel to debug connection flow
- Bluetooth adapter can be toggled via system settings to reset the stack

## Dependencies & Versions

Key NuGet packages:
- **Microsoft.NETCore.UniversalWindowsPlatform** 6.2.13 (UWP APIs)
- **Serilog** 2.10.0 (logging)
- **Serilog.Sinks.File** 5.0.0 and **Serilog.Sinks.RollingFile** 3.3.0
- **Newtonsoft.Json** 13.0.1 (JSON serialization)
- **Costura.Fody** 5.7.0 (embeds dependencies in LSLBridge.exe)

Native:
- **liblsl32.dll** (Lab Streaming Layer SDK v1.11)
- **MSVCP90.dll**, **MSVCR90.dll** (C++ runtime dependencies, bundled)

## Constraints & Known Limitations

1. **32-bit primary platform**: liblsl32.dll is 32-bit only
2. **Windows 10+ only**: No earlier OS support due to UWP/API requirements
3. **Single Bluetooth radio**: Muse devices communicate over Bluetooth; multiple simultaneous connections may have performance issues on machines with weak antennas
4. **UWP sandbox**: BlueMuse.App cannot directly access network or LSL; must delegate to LSLBridge
5. **No automated tests**: Testing is manual (see Development Environment above)

## References

- **Lab Streaming Layer (LSL)**: https://github.com/sccn/labstreaminglayer
- **Muse EEG Specifications**: See device documentation from InteraXon
- **UWP with Desktop Components**: https://docs.microsoft.com/en-us/windows/uwp/porting/desktop-to-uwp-enhance
- **Install troubleshooting**: See [BlueMuse_Windows_PowerShell_Install.md](BlueMuse_Windows_PowerShell_Install.md)
