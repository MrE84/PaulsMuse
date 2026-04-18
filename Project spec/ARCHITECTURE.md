# Architecture & Integration Guide

## System-Level Architecture

This application extends the existing BlueMuse infrastructure. Instead of creating a standalone app, we build on top of BlueMuse's LSL streaming layer.

```
┌──────────────────────────────────────────────────────────────────────────┐
│                          Muse 5967 Biofeedback App (NEW)                 │
├──────────────────────────────────────────────────────────────────────────┤
│                                                                            │
│  ┌─────────────────────────────────────────────────────────────────┐    │
│  │              MAIN APPLICATION LAYER (WPF Desktop)              │    │
│  ├─────────────────────────────────────────────────────────────────┤    │
│  │                                                                  │    │
│  │  ┌──────────────────┐  ┌──────────────────┐                   │    │
│  │  │ UI / XAML Views  │──│ ViewModel Layer  │                   │    │
│  │  └──────────────────┘  └──────────────────┘                   │    │
│  │           ↓                      ↓                              │    │
│  │  ┌──────────────────────────────────────────────────────────┐  │    │
│  │  │          Services & Business Logic                       │  │    │
│  │  │  - LSL Client (connects to BlueMuse streams)             │  │    │
│  │  │  - Session Manager (CRUD on SQLite)                      │  │    │
│  │  │  - Signal Processing Pipeline                            │  │    │
│  │  │  - Analytics Engine                                      │  │    │
│  │  │  - Biofeedback Engine (audio feedback)                   │  │    │
│  │  └──────────────────────────────────────────────────────────┘  │    │
│  │                          ↓                                       │    │
│  │  ┌────────────────────────────────────────────────────────────┐ │    │
│  │  │                   DATA ACCESS LAYER                        │ │    │
│  │  │  - SQLite Session Database                                │ │    │
│  │  │  - Entity Framework Core ORM                              │ │    │
│  │  │  - In-memory buffers (circular buffer for live data)      │ │    │
│  │  └────────────────────────────────────────────────────────────┘ │    │
│  │                                                                  │    │
│  └─────────────────────────────────────────────────────────────────┘    │
│                                                                            │
└────────────────────────────────────────────────┬───────────────────────────┘
                                                 │
                          ┌──────────────────────┴──────────────────────┐
                          │                                             │
                    ┌─────▼────────┐                            ┌──────▼─────┐
                    │ LSL Streams  │                            │   Export   │
                    │ (BlueMuse)   │                            │  (CSV/JSON)│
                    └──────────────┘                            └────────────┘
                          ↑
                          │
                    ┌─────┴───────────────────────┐
                    │                             │
           ┌────────▼──────────┐       ┌─────────▼──────┐
           │ BlueMuse.App      │       │  LSLBridge     │
           │ (UWP, Bluetooth)  │       │  (Win32, LSL)  │
           └────────┬──────────┘       └────────────────┘
                    │
                    │
           ┌────────▼───────────┐
           │  Muse 5967         │
           │  (BLE Headband)    │
           └────────────────────┘
```

## Module Organization

```
BlueMuse.sln
├── BlueMuse.App/                    (Existing: UWP Bluetooth frontend)
├── LSLBridge/                       (Existing: Win32 LSL streaming)
└── MuseBiofeedback.Desktop/         (NEW: Main application)
    ├── Views/                       (WPF XAML UI)
    │   ├── DevicePageView.xaml
    │   ├── LiveDashboardView.xaml
    │   ├── BiofeedbackPanelView.xaml
    │   ├── SessionReviewView.xaml
    │   ├── ExportPageView.xaml
    │   └── SettingsPageView.xaml
    │
    ├── ViewModels/                  (MVVM ViewModels)
    │   ├── DevicePageVM.cs
    │   ├── LiveDashboardVM.cs
    │   ├── BiofeedbackPanelVM.cs
    │   ├── SessionReviewVM.cs
    │   ├── ExportPageVM.cs
    │   └── SettingsPageVM.cs
    │
    ├── Services/                    (Business logic & external integrations)
    │   ├── LSLClient.cs             (Read streams from BlueMuse/LSLBridge)
    │   ├── SessionService.cs        (CRUD operations)
    │   ├── SignalProcessingService.cs
    │   ├── AnalyticsService.cs
    │   ├── BiofeedbackService.cs
    │   ├── ExportService.cs
    │   └── DeviceService.cs
    │
    ├── Models/                      (Data models)
    │   ├── Session.cs
    │   ├── EEGSample.cs
    │   ├── HRSample.cs
    │   ├── MotionSample.cs
    │   ├── EpochFeatures.cs
    │   ├── Marker.cs
    │   ├── SessionAnalytics.cs
    │   └── AppSettings.cs
    │
    ├── Data/                        (Database & ORM)
    │   ├── MuseDbContext.cs         (Entity Framework Core DbContext)
    │   ├── SessionRepository.cs
    │   └── Migrations/              (EF Core schema versions)
    │
    ├── Utilities/                   (Helpers)
    │   ├── SignalProcessing/
    │   │   ├── FilterDesign.cs      (Band-pass, notch filters)
    │   │   ├── FFTProcessor.cs      (Fourier transform)
    │   │   ├── BandPowerCalculator.cs
    │   │   ├── BeatDetector.cs      (PPG → BPM)
    │   │   └── ArtefactDetector.cs
    │   │
    │   ├── Audio/
    │   │   ├── AudioManager.cs      (NAudio wrapper)
    │   │   ├── HeartbeatSynthesizer.cs
    │   │   ├── SoundscapeEngine.cs
    │   │   └── Sounds/              (Audio files)
    │   │
    │   └── Converters/              (WPF value converters)
    │       ├── StateToColorConverter.cs
    │       └── BPMToRGBConverter.cs
    │
    ├── App.xaml                     (Main application)
    ├── App.xaml.cs
    └── MuseBiofeedback.Desktop.csproj
```

## Data Flow Diagrams

### 1. Real-Time Data Acquisition Flow

```
Muse 5967 Device
    ↓ (BLE @ 256 Hz EEG, 64 Hz PPG, 52 Hz motion)
BlueMuse.App (Bluetooth Manager)
    ↓ (AppService IPC)
LSLBridge (LSL Streams)
    ↓ (LSL protocol, UDP)
MuseBiofeedback.Desktop (LSLClient)
    ↓ (Subscribe to 4 streams: EEG, PPG, Accel, Gyro)
Circular Buffer (in-memory, last 60 seconds)
    ↓
Real-Time Processing Thread
    ├─→ Band Power Calculator (1-sec window)
    ├─→ Beat Detector (PPG → BPM)
    ├─→ Artefact Detection
    └─→ State Classification
    ↓
Live Stats (updated ≥1 Hz)
    ├─→ UI Charts (EEG, HR, Band Power, Spectrogram)
    ├─→ Biofeedback Engine (heartbeat audio, soundscape)
    └─→ SQLite Storage (flush ≥1/sec)
```

### 2. Session Export Flow

```
Session (SQLite Database)
    ↓
SessionService (reads all samples)
    ├─→ EEGSamples → SignalProcessingService
    ├─→ HRSamples → AnalyticsService
    └─→ MotionSamples → FeatureExtractor
    ↓
Feature Engineering (per-epoch)
    ├─→ Band power + ratios
    ├─→ HR statistics
    ├─→ Signal quality
    └─→ State labels
    ↓
Export Engine
    ├─→ CSV (tabular, pandas-ready)
    ├─→ JSON (hierarchical)
    ├─→ HDF5 (binary, efficient)
    └─→ XLSX (Excel spreadsheet)
    ↓
User Downloads
```

## Key Service Interfaces

### LSLClient Service

```csharp
public interface ILSLClient
{
    Task ConnectAsync(string streamNameEEG, string streamNamePPG, string streamNameAccel, string streamNameGyro);
    Task DisconnectAsync();
    bool IsConnected { get; }

    // Subscribe to stream updates
    event EventHandler<EEGSampleReceivedEventArgs> EEGSampleReceived;
    event EventHandler<HRSampleReceivedEventArgs> HRSampleReceived;
    event EventHandler<MotionSampleReceivedEventArgs> MotionSampleReceived;
    event EventHandler<ConnectionErrorEventArgs> ConnectionError;

    // Device info
    Task<(string Name, string MAC, int Battery)> GetDeviceInfoAsync();
}
```

### Signal Processing Service

```csharp
public interface ISignalProcessingService
{
    // Filtering
    float[] ApplyBandPassFilter(float[] signal, float lowHz, float highHz, int order = 4);
    float[] ApplyNotchFilter(float[] signal, float centerHz, int order = 2);

    // Frequency domain
    FFTResult ComputeFFT(float[] signal, int samplingRateHz);
    float[] ComputeBandPower(float[] signal, (float Low, float High)[] bands, int samplingRateHz);

    // Beat detection (PPG)
    BeatDetectionResult DetectBeats(float[] ppgSignal, int samplingRateHz, float estimatedBPM);

    // Artefact detection
    bool IsArtefact(float[] eegSignal, float[] accelSignal, float amplitudeThresh, float motionThresh);
}
```

### Analytics Service

```csharp
public interface IAnalyticsService
{
    EpochFeatures ComputeEpochFeatures(
        EEGSample[] eegSamples,
        HRSample[] hrSamples,
        MotionSample[] motionSamples,
        AppSettings settings
    );

    SessionAnalytics ComputeSessionAnalytics(
        List<EpochFeatures> features,
        Session session
    );

    string ClassifyState(EpochFeatures features);  // "calm", "focus", "elevated", "poor_signal"
}
```

### Biofeedback Service

```csharp
public interface IBiofeedbackService
{
    Task PlayHeartbeatAsync(string soundType, float volume);  // "click", "thump", "pulse"
    Task PlayRewardToneAsync(float volume);
    
    void SetSoundscape(string soundscapeName, float volume, bool adaptiveMode);
    void UpdateSoundscapeBasedOnHR(float bpm, float bpmTrend);
    
    Task StopAsync();
    bool IsPlaying { get; }
}
```

### Session Service

```csharp
public interface ISessionService
{
    Task<Session> CreateSessionAsync(string deviceName, string deviceMac, string firmwareVersion);
    Task<Session> GetSessionAsync(Guid sessionId);
    Task<List<Session>> GetAllSessionsAsync();
    Task UpdateSessionAsync(Session session);
    Task DeleteSessionAsync(Guid sessionId);
    
    Task AddEEGSampleAsync(Guid sessionId, EEGSample sample);
    Task AddHRSampleAsync(Guid sessionId, HRSample sample);
    Task AddMotionSampleAsync(Guid sessionId, MotionSample sample);
    Task AddMarkerAsync(Guid sessionId, Marker marker);
    Task AddEpochFeaturesAsync(Guid sessionId, EpochFeatures features);
    
    Task SaveSessionAsync(Guid sessionId);  // Flush to disk
}
```

## Threading Model

- **UI Thread**: WPF dispatcher thread, updates UI, handles user input
- **LSL Reader Thread**: Separate thread consuming LSL streams (non-blocking)
- **Processing Thread**: Real-time signal processing pipeline (runs ≥1 Hz, independent of LSL)
- **Storage Thread**: Periodic flush to SQLite (every 1 sec)
- **Audio Thread**: NAudio playback (priority thread, low latency)

**Synchronization**: Use thread-safe collections (ConcurrentQueue, ConcurrentDictionary) and async/await patterns.

## Database Schema (SQLite)

```sql
-- Sessions
CREATE TABLE Sessions (
    Id TEXT PRIMARY KEY,
    StartTime TEXT,
    EndTime TEXT,
    DeviceName TEXT,
    DeviceMacAddress TEXT,
    FirmwareVersion TEXT,
    SessionLabel TEXT,
    Notes TEXT,
    TotalSamples INTEGER,
    AverageBPM REAL,
    CalmTimeSeconds INTEGER,
    ArtefactPercent REAL,
    IsRecording BOOLEAN,
    CreatedAtUtc TEXT,
    ModifiedAtUtc TEXT
);

-- EEG Samples (indexed by SessionId, TimestampUtcTicks)
CREATE TABLE EEGSamples (
    Id TEXT PRIMARY KEY,
    SessionId TEXT,
    TimestampUtcTicks INTEGER,
    Channel_AF7 REAL, Channel_AF8 REAL, Channel_TP9 REAL, Channel_TP10 REAL,
    Impedance_AF7 REAL, Impedance_AF8 REAL, Impedance_TP9 REAL, Impedance_TP10 REAL,
    IsArtefact BOOLEAN,
    SignalQualityPercent REAL,
    FOREIGN KEY(SessionId) REFERENCES Sessions(Id)
);
CREATE INDEX IX_EEGSamples_SessionId_Timestamp ON EEGSamples(SessionId, TimestampUtcTicks);

-- HR Samples
CREATE TABLE HRSamples (
    Id TEXT PRIMARY KEY,
    SessionId TEXT,
    TimestampUtcTicks INTEGER,
    BPM REAL,
    BeatIntervals TEXT,  -- JSON array
    SignalQualityPercent REAL,
    IsValid BOOLEAN,
    StateLabel TEXT,
    FOREIGN KEY(SessionId) REFERENCES Sessions(Id)
);
CREATE INDEX IX_HRSamples_SessionId_Timestamp ON HRSamples(SessionId, TimestampUtcTicks);

-- Motion Samples
CREATE TABLE MotionSamples (
    Id TEXT PRIMARY KEY,
    SessionId TEXT,
    TimestampUtcTicks INTEGER,
    AccelX REAL, AccelY REAL, AccelZ REAL,
    GyroX REAL, GyroY REAL, GyroZ REAL,
    AccelerometerMagnitude REAL,
    IsMotionArtefact BOOLEAN,
    FOREIGN KEY(SessionId) REFERENCES Sessions(Id)
);

-- Epoch Features (AI-ready)
CREATE TABLE EpochFeatures (
    Id TEXT PRIMARY KEY,
    SessionId TEXT,
    EpochTimestampUtcTicks INTEGER,
    EpochNumber INTEGER,
    DeltaPower REAL, ThetaPower REAL, AlphaPower REAL, BetaPower REAL,
    DeltaRelative REAL, ThetaRelative REAL, AlphaRelative REAL, BetaRelative REAL,
    AlphaBetaRatio REAL, ThetaBetaRatio REAL, ThetaAlphaRatio REAL,
    BPM REAL, BPMTrend REAL, AccelerometerMagnitude REAL,
    SignalQualityPercent REAL,
    IsArtefact BOOLEAN,
    StateLabel TEXT,
    UserLabel TEXT,
    FOREIGN KEY(SessionId) REFERENCES Sessions(Id)
);
CREATE INDEX IX_EpochFeatures_SessionId_Epoch ON EpochFeatures(SessionId, EpochNumber);

-- Markers (user events)
CREATE TABLE Markers (
    Id TEXT PRIMARY KEY,
    SessionId TEXT,
    TimestampUtcTicks INTEGER,
    EventType TEXT,
    Label TEXT,
    Description TEXT,
    Metadata TEXT,  -- JSON
    IsVisible BOOLEAN,
    FOREIGN KEY(SessionId) REFERENCES Sessions(Id)
);

-- Analytics
CREATE TABLE SessionAnalytics (
    Id TEXT PRIMARY KEY,
    SessionId TEXT UNIQUE,
    TotalDurationSeconds INTEGER,
    AvgDeltaPower REAL, AvgThetaPower REAL, AvgAlphaPower REAL, AvgBetaPower REAL,
    AvgBPM REAL, MinBPM REAL, MaxBPM REAL,
    CalmTimeSeconds INTEGER, FocusTimeSeconds INTEGER, ElevatedTimeSeconds INTEGER,
    ArtefactPercent REAL, AverageSignalQuality REAL,
    FatigueScore REAL, FocusScore REAL,
    ComputedAtUtc TEXT,
    FOREIGN KEY(SessionId) REFERENCES Sessions(Id)
);

-- Settings
CREATE TABLE AppSettings (
    Id TEXT PRIMARY KEY,
    BandPassLowHz REAL, BandPassHighHz REAL,
    NotchFilter50Hz BOOLEAN, NotchFilter60Hz BOOLEAN,
    EpochDurationSeconds REAL,
    CalmZoneMinBPM REAL, CalmZoneMaxBPM REAL,
    HeartbeatAudioEnabled BOOLEAN,
    SoundscapeEnabled BOOLEAN, SelectedSoundscape TEXT,
    BiofeedbackSensitivity REAL,
    SessionsFolder TEXT,
    ModifiedAtUtc TEXT
);
```

## NuGet Dependencies

```xml
<ItemGroup>
    <!-- Core -->
    <PackageReference Include="Microsoft.NETCore.App" Version="latest" />
    
    <!-- Data -->
    <PackageReference Include="Microsoft.EntityFrameworkCore" Version="7.x" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="7.x" />
    
    <!-- LSL (Lab Streaming Layer) -->
    <PackageReference Include="LSL" Version="latest" />
    <!-- OR: Use BlueMuse's existing liblsl32.dll bindings -->
    
    <!-- Signal Processing -->
    <PackageReference Include="MathNet.Numerics" Version="5.x" />
    <PackageReference Include="NumSharp" Version="0.x" />
    
    <!-- Audio -->
    <PackageReference Include="NAudio" Version="2.x" />
    
    <!-- Charting (WPF) -->
    <PackageReference Include="OxyPlot.Core" Version="2.x" />
    <PackageReference Include="OxyPlot.Wpf" Version="2.x" />
    
    <!-- Export -->
    <PackageReference Include="CsvHelper" Version="30.x" />
    <PackageReference Include="Newtonsoft.Json" Version="13.x" />
    <PackageReference Include="HDF5-CSharp" Version="latest" />
    
    <!-- Logging -->
    <PackageReference Include="Serilog" Version="3.x" />
    <PackageReference Include="Serilog.Sinks.File" Version="5.x" />
    <PackageReference Include="Serilog.Extensions.Logging" Version="7.x" />
    
    <!-- MVVM -->
    <PackageReference Include="CommunityToolkit.Mvvm" Version="8.x" />
</ItemGroup>
```

---

This architecture prioritizes:
- **Modularity**: Each service has clear responsibility
- **Reusability**: Services can be swapped/mocked for testing
- **Performance**: Async/await for I/O, threading for processing
- **Extensibility**: New sensors, processors, export formats easily added
