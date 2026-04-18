# 🧠 Muse 5967 Biofeedback & Analytics Platform

**Personal Meditation & Cognitive Performance Monitoring Application**

---

## Executive Summary

A Windows desktop application that transforms raw EEG + heart rate data from a Muse 5967 headband into actionable biofeedback and machine learning-ready datasets. This is a **data acquisition and analysis platform**, not a meditation app—though meditation is one use case.

**Key Differentiator:** Real-time sonification of heartbeat + adaptive soundscapes based on physiological state, combined with engineering-grade signal processing.

---

## 1. Product Vision

### 1.1 Problem Statement
- Muse 5967 headband collects rich EEG + HR data but lacks a flexible, analytics-focused acquisition framework
- Existing apps (Muse Direct) are meditation-centric, not data-science-centric
- No built-in support for real-time biofeedback loops (e.g., heartbeat sonification)
- Difficult to export clean, feature-engineered datasets for ML

### 1.2 Solution
A modular desktop application that:
1. **Acquires** raw EEG + PPG/HR from Muse 5967 in real-time
2. **Processes** signals (filtering, artefact detection, band power extraction)
3. **Visualises** multi-channel waveforms, spectrograms, and physiological metrics
4. **Provides biofeedback** via heartbeat audio + adaptive soundscapes
5. **Exports** AI-ready datasets (CSV, JSON, HDF5) with engineered features
6. **Integrates** with LSL for streaming to external tools (Python, ML frameworks)

### 1.3 Target Use Cases
- **Personal meditation practice** with real-time physiological feedback
- **Cognitive performance tracking** (focus, fatigue, recovery)
- **Research data collection** for EEG/HR analysis
- **Machine learning dataset generation** (labelled sessions for classification)
- **Biofeedback training** (learning to modulate heart rate/EEG states)

---

## 2. System Architecture

### 2.1 Component Overview

```
┌─────────────────────────────────────────────────────────────────┐
│                    Muse 5967 Biofeedback App                    │
├─────────────────────────────────────────────────────────────────┤
│                                                                   │
│  ┌──────────────┐    ┌──────────────────┐    ┌─────────────┐   │
│  │   Device     │ →  │  Data Acquisition│ →  │  Real-Time  │   │
│  │  Manager     │    │  (BLE → LSL)     │    │ Processing  │   │
│  └──────────────┘    └──────────────────┘    └─────────────┘   │
│         ↓                      ↓                      ↓          │
│  ┌──────────────┐    ┌──────────────────┐    ┌─────────────┐   │
│  │ Battery /    │    │  Data Storage    │    │ Analytics   │   │
│  │ Signal Qual. │    │  (SQLite)        │    │ Engine      │   │
│  └──────────────┘    └──────────────────┘    └─────────────┘   │
│         ↓                      ↓                      ↓          │
│  ┌──────────────────────────────────────────────────────────┐   │
│  │          Visualization Layer (WPF/XAML Charts)           │   │
│  │  - EEG Waveforms                                          │   │
│  │  - HR / Spectrogram                                       │   │
│  │  - Band Power                                             │   │
│  │  - Event Timeline                                         │   │
│  └──────────────────────────────────────────────────────────┘   │
│         ↓                      ↓                      ↓          │
│  ┌──────────────┐    ┌──────────────────┐    ┌─────────────┐   │
│  │ Biofeedback  │    │ Export Engine    │    │ LSL Bridge  │   │
│  │ (Audio)      │    │ (CSV/JSON/HDF5)  │    │ (Streaming) │   │
│  └──────────────┘    └──────────────────┘    └─────────────┘   │
│                                                                   │
└─────────────────────────────────────────────────────────────────┘
```

### 2.2 Technical Stack

| Layer | Technology |
|-------|-----------|
| **Device Communication** | BlueMuse.App (UWP) → LSLBridge → liblsl32.dll |
| **Data Processing** | C# + NumSharp / MathNet.Numerics |
| **Storage** | SQLite 3.x for session data |
| **Visualisation** | WPF / OxyPlot for charts |
| **Audio** | NAudio / System.Media for feedback |
| **Export** | CsvHelper, Newtonsoft.Json, HDF5 (SharpHDF5) |
| **Streaming** | LSL protocol (Lab Streaming Layer) |
| **UI Framework** | WPF MVVM (extend existing BlueMuse.App) |

### 2.3 Data Flow

```
Muse 5967 (BLE)
    ↓
BlueMuse.App (UWP) [Bluetooth Manager]
    ↓
AppService (IPC)
    ↓
LSLBridge (Win32) [LSL Streams]
    ↓
Analysis App (receives via LSL)
    ↓
┌──────────────────────────┐
│ Signal Processing Module │ → Band Power, HR Detection
└──────────────────────────┘
    ↓
┌──────────────────────────┐
│ Analytics Module         │ → Calm Score, Focus, Fatigue
└──────────────────────────┘
    ↓
┌──────────────────────────┐
│ Biofeedback Engine       │ → Audio Feedback
└──────────────────────────┘
    ↓
┌──────────────────────────┐
│ Visualization            │ → Dashboard Display
└──────────────────────────┘
    ↓
┌──────────────────────────┐
│ Storage & Export         │ → CSV, JSON, HDF5
└──────────────────────────┘
```

---

## 3. Muse 5967 Data Specification

### 3.1 Supported Channels (Muse 5967)

| Channel | Type | Sample Rate | Notes |
|---------|------|-------------|-------|
| **EEG (4x)** | AF7, AF8, TP9, TP10 | 256 Hz | Frontal + temporal |
| **PPG** | Reflectance | 64 Hz | Heart rate extraction |
| **Accelerometer** | XYZ | 52 Hz | Motion artefact detection |
| **Gyroscope** | XYZ | 52 Hz | Head movement |
| **Battery** | Discrete | Poll rate | Status indicator |

### 3.2 Key Assumptions
- Muse 5967 streams via BLE (Bluetooth Low Energy)
- LSL (Lab Streaming Layer) provides standardized LSL stream format
- Timestamps are synchronized via BlueMuse high-accuracy clock
- PPG data is clean enough for beat detection (no external HR device needed)

### 3.3 Data Quality Expectations
- **EEG**: Typical impedance 10–50 kΩ per channel
- **PPG**: 30–200 BPM detection range
- **Dropout**: <5% over 30-min session (typical)
- **Latency**: <100 ms from sensor to visualization (network dependent)

---

## 4. Functional Requirements

### 4.1 Device Management

**FR-DM-01: Device Discovery & Connection**
- Auto-discover nearby Muse 5967 devices via Bluetooth
- Display device name, MAC address, battery level
- One-click connect/disconnect
- Status indicator (connected, searching, error)

**FR-DM-02: Signal Quality Monitoring**
- Per-channel impedance indicator (color-coded: green/yellow/red)
- Overall signal quality score (0–100%)
- Real-time update frequency: ≥1 Hz

**FR-DM-03: Battery Management**
- Display battery percentage
- Low battery warning (<20%)
- Alert on disconnect (implies battery depleted or BLE loss)

**FR-DM-04: Reconnection Handling**
- Auto-attempt reconnect on unexpected disconnect
- Max retry: 3 attempts with 5-second intervals
- Manual reconnect button

---

### 4.2 Data Acquisition

**FR-DA-01: Real-Time EEG Streaming**
- Receive 4-channel EEG at 256 Hz (1024 samples/sec total)
- No gaps >200 ms (detect dropouts)
- Timestamp each sample (high-resolution UTC or LSL clock)

**FR-DA-02: Heart Rate Extraction**
- Extract heart rate from PPG at 64 Hz
- Beat detection algorithm (threshold-based or ML-based)
- Output: BPM + beat interval list

**FR-DA-03: Motion Data**
- Capture accelerometer/gyroscope at 52 Hz
- Compute magnitude for artefact detection

**FR-DA-04: Session Recording**
- Auto-record all streams to local session database
- Metadata: start time, duration, device info, settings
- Session resumption on app crash/disconnect

---

### 4.3 Signal Processing

**FR-SP-01: EEG Filtering**
- Apply band-pass filter: 1–50 Hz (remove DC drift + high-frequency noise)
- Notch filter: 50/60 Hz (power line interference)
- Filter order: ≥4th (Butterworth or IIR)

**FR-SP-02: EEG Band Extraction**
- Compute power in frequency bands:
  - **Delta**: 1–4 Hz
  - **Theta**: 4–8 Hz
  - **Alpha**: 8–12 Hz
  - **Beta**: 12–30 Hz
- Update frequency: ≥1 Hz (sliding window, 4–5 second window)

**FR-SP-03: Artefact Detection**
- **Motion-based**: Accelerometer magnitude >2g → mark epoch as artefact
- **Amplitude-based**: EEG amplitude >100 µV → mark as artefact
- **Variance-based**: Sudden variance spike → flag for review

**FR-SP-04: Heart Rate Processing**
- Smooth BPM estimate (moving average, 10-second window)
- Detect HR trend (increasing/decreasing over last 30 seconds)
- Compute HRV (if beat intervals available)

---

### 4.4 Analytics Engine

**FR-AE-01: Real-Time Metrics (per epoch)**
- **EEG Metrics**: Band power, relative power, alpha/beta ratio
- **HR Metrics**: Current BPM, trend, time in calm zone
- **Quality Metrics**: Artefact %, usable data %

**FR-AE-02: Session-Level Analytics**
- Average band power per band
- Peak/min HR
- Total calm time
- Focus score (alpha/(alpha+beta)) averaged
- Fatigue trend (theta/beta ratio trend)

**FR-AE-03: State Classification (Non-Clinical)**
- **Calm State**: HR <70 BPM AND alpha power >20% AND motion <0.5g
- **Focused State**: Beta power >30% AND alpha <15% AND HR <80
- **Elevated State**: HR >90 OR motion >1g
- **Poor Signal**: >20% artefact or impedance >50 kΩ

**FR-AE-04: Feature Engineering**
- Per 1-second epoch, compute:
  - Band power (5 values)
  - Ratios (alpha/beta, theta/beta, theta/alpha)
  - Relative power (% of total)
  - HR, motion magnitude
  - Artefact flag, quality score
- Output: AI-ready feature vector

---

### 4.5 Biofeedback System (Core Differentiator)

**FR-BF-01: Heartbeat Sonification**
- Play short tone/click on each detected heartbeat
- Latency: <50 ms from beat detection to audio output
- Controls:
  - Enable/disable toggle
  - Volume slider (0–100%)
  - Sound type: Thump, Click, Pulse (tone)
- Visual indicator: Beat detection confidence

**FR-BF-02: Adaptive Soundscape**
- Background soundscape tracks (rain, forest, ocean, ambient, white/pink noise)
- Dynamic modulation based on:
  - **HR**: Low HR (calm) → softer, slower; high HR → brighter, faster
  - **HR Trend**: Decreasing → encourage (reward tones); increasing → alert
  - **Signal Quality**: Poor signal → fade feedback
- Crossfade between soundscapes (smooth transition, no clicks)
- Volume: Independent of heartbeat audio

**FR-BF-03: Feedback Sensitivity**
- Adjustable threshold for state transitions
- Parameter: "Sensitivity" slider (1–10, where 1 = minimal feedback, 10 = aggressive)

**FR-BF-04: Reward System**
- Play "reward tone" sequence when:
  - HR enters calm zone and remains stable for 10 seconds
  - Transition from elevated to calm state detected
  - Cumulative calm time milestone reached (5, 15, 30 mins)

---

### 4.6 Visualization

**FR-VZ-01: Live EEG Waveform**
- 4-channel multi-trace chart
- Time window: 10-second scrolling view (configurable)
- Y-axis: ±100 µV auto-scale
- Frequency: 60 FPS update minimum

**FR-VZ-02: Heart Rate Chart**
- BPM vs. time line chart
- 5-minute scrolling window
- Show current BPM, average, min/max for session
- Calm zone shaded (e.g., 50–70 BPM)

**FR-VZ-03: Band Power Chart**
- Stacked area chart or multi-line
- Shows delta, theta, alpha, beta power over time
- 5-minute window, 1-second resolution
- Color-coded per band

**FR-VZ-04: Spectrogram**
- Frequency vs. time heatmap (EEG)
- 0–50 Hz frequency range
- 2–5 second resolution
- Color intensity = power

**FR-VZ-05: Signal Quality Indicator**
- Per-channel impedance bars (green/yellow/red)
- Overall quality score (%)
- Artefact timeline (red markers for artefact epochs)

**FR-VZ-06: Event Timeline**
- Markers for key events (calm state, focus, elevated, artefact)
- Color-coded by state type
- Clickable to review segment

**FR-VZ-07: Statistics Panel**
- Real-time session stats:
  - Duration, current time
  - HR (current, avg, min, max)
  - Band power (current, avg)
  - Calm time (minutes)
  - Artefact % 
  - Signal quality %

---

### 4.7 Data Storage & Export

**FR-SE-01: Session Database**
- SQLite database: one file per session
- Schema:
  - **sessions** table: metadata (start, duration, device, settings)
  - **eeg_samples** table: timestamp, 4 EEG channels, impedance
  - **hr_samples** table: timestamp, BPM, beat interval
  - **motion_samples** table: timestamp, accel XYZ, gyro XYZ
  - **markers** table: timestamp, event type, label (user-added)
  - **features** table: epoch timestamp, all computed features
  - **analytics** table: session-level summaries
- Backup: Auto-save every 10 seconds

**FR-SE-02: CSV Export**
- Export options:
  - **Raw EEG**: timestamp, 4 channels (per-sample)
  - **HR Data**: timestamp, BPM, beat intervals
  - **Features**: timestamp, 20+ engineered features per epoch
  - **Session Summary**: aggregated metrics
- Format: Standard CSV, UTF-8, comma-delimited

**FR-SE-03: JSON Export**
- Structured hierarchical format:
  - Metadata (device, start time, duration, settings)
  - Raw samples (EEG, HR, motion)
  - Markers and events
  - Session analytics
- Useful for programmatic processing

**FR-SE-04: HDF5 Export** (Optional, future)
- Efficient binary format for large datasets
- Supports hierarchical structure + metadata
- Library: SharpHDF5 or h5py interop

**FR-SE-05: AI-Ready Dataset**
- Export per-epoch feature vectors:
  - One row = 1 second of data
  - Columns: [timestamp, band_power_5, ratios_3, HR, motion, quality, label]
  - Suitable for sklearn, TensorFlow input
  - Optional: append state labels (calm, focus, elevated)

---

### 4.8 External Integration

**FR-EI-01: LSL Streaming**
- Publish EEG, HR, motion as separate LSL streams (reuse BlueMuse infrastructure)
- Streams:
  - `Muse_5967_EEG` (4 channels, 256 Hz)
  - `Muse_5967_HR` (1 channel, 64 Hz)
  - `Muse_5967_Motion` (3 channels, 52 Hz)
- Other apps can subscribe via liblsl library

**FR-EI-02: Python Integration**
- Generate session CSV/JSON compatible with pandas, scipy
- Example: `df = pd.read_csv('session_features.csv')`
- Support scipy signal processing pipeline

**FR-EI-03: Export to External Tools**
- Save session summary to clipboard (copy state metrics)
- Generate quick summary text (for logging/notes)

---

## 5. Non-Functional Requirements

### 5.1 Performance

| Requirement | Target |
|-------------|--------|
| **Biofeedback latency** | <100 ms (beat detection → audio output) |
| **Chart update rate** | ≥30 FPS |
| **Data processing latency** | <500 ms (sample → features computed) |
| **Memory usage** | <500 MB (1 hour session) |
| **CPU usage** | <30% (single-threaded core) |
| **Storage** | ~10 MB per 1-hour session (raw + features) |

### 5.2 Reliability

| Requirement | Target |
|-------------|--------|
| **Uptime** | 99%+ (personal use) |
| **Data loss** | Zero during recording (flush to disk ≥1/sec) |
| **Dropout handling** | Auto-resume stream, backfill markers |
| **Crash recovery** | Auto-restore last session on restart |

### 5.3 Usability

| Requirement | Details |
|-------------|---------|
| **Setup time** | <2 min (pair device, start session) |
| **Intuitiveness** | Dashboard self-explanatory (colors, labels, help tooltips) |
| **Mobile readiness** | Desktop-first (WPF); mobile companion future |
| **Documentation** | User guide + API docs for integrations |

### 5.4 Extensibility

- Plugin architecture for custom metrics
- Configurable feedback rules
- Support additional sensors (chest HR strap, CO₂, etc.) in future

---

## 6. User Interface Design

### 6.1 Main Navigation

```
┌─ Main Window ──────────────────────────────────────┐
│                                                     │
│ Tabs: [Device] [Live] [Biofeedback] [Review] [Export] [Settings]
│                                                     │
│ ┌─────────────────────────────────────────────┐   │
│ │  Active Tab Content                         │   │
│ │  (dynamic based on selected tab)            │   │
│ └─────────────────────────────────────────────┘   │
│                                                     │
└─────────────────────────────────────────────────────┘
```

### 6.2 Tab Specifications

#### **Device Tab**
- **Left Panel:**
  - Device name, MAC address
  - Battery % (large text)
  - Connection status (Connected / Searching / Error)
  - [Connect] [Disconnect] buttons
  - Signal quality per electrode (4x impedance bars)
  - Muse tech info (firmware, serial, model)

- **Right Panel:**
  - Recent session list (start time, duration, artefact %)
  - Quick stats from last session
  - [Clear History] button

#### **Live Dashboard Tab** (Main View)
- **Top Row:**
  - EEG waveform chart (4 channels, 10 sec window)
  - Signal quality bars (4 electrodes)

- **Middle Row:**
  - Band power chart (delta/theta/alpha/beta stacked area)
  - Spectrogram (frequency heatmap)
  - HR chart (BPM vs. time)

- **Bottom Row:**
  - Event timeline (state markers)
  - Statistics panel: [Duration] [Avg HR] [Calm Time] [Artefact %] [Quality %]

- **Floating Panel:**
  - [Start Recording] [Pause] [Stop] buttons
  - Current time / elapsed time
  - Live calm/focus/elevated indicator

#### **Biofeedback Tab**
- **Heartbeat Sonification Section:**
  - Enable/disable toggle
  - Sound type selector (Thump / Click / Pulse)
  - Volume slider (0–100%)
  - Beat confidence meter (visual)

- **Soundscape Section:**
  - Soundscape selector (Radio, 6 options: Rain, Forest, Ocean, Ambient, White Noise, Pink Noise)
  - Adaptive modulation toggle
  - Intensity slider (manual override)
  - Volume slider

- **Feedback Rules Section:**
  - Sensitivity slider (1–10)
  - Checkboxes:
    - ☑ Enable reward tones
    - ☑ Enable HR trend alerts
    - ☑ Fade on poor signal

- **Preview:** Play sound button (test feedback)

#### **Session Review Tab**
- **Left Panel:**
  - Session list (sortable by date, duration, quality)
  - [Delete] button per session
  - Session info card (date, device, duration, stats)

- **Right Panel:**
  - Replay all charts from selected session
  - Zoom controls (select time range)
  - Export button (CSV / JSON)
  - Comparison mode (overlay 2 sessions)

#### **Export Tab**
- **Recent Sessions List:**
  - Checkbox multi-select

- **Export Options:**
  - ☑ Raw EEG
  - ☑ Heart Rate Data
  - ☑ Motion Data
  - ☑ Engineered Features
  - ☑ Session Summary
  - ☑ Markers & Events

- **Format Selector:**
  - Radio: CSV / JSON / HDF5

- **Destination:**
  - Folder picker
  - [Generate & Export] button
  - Progress bar + success message

#### **Settings Tab**
- **Signal Processing:**
  - Band-pass filter range (1–50 Hz, default)
  - Notch filter enable/disable
  - Epoch window duration (1–5 sec)

- **Analytics:**
  - Calm zone HR range (default 50–70 BPM)
  - Artefact threshold (default 20%)
  - Focus score formula (alpha/beta ratio threshold)

- **Audio:**
  - Master volume
  - Audio device selector
  - Test audio button

- **Storage:**
  - Session save location
  - Auto-backup interval
  - Retention policy (keep sessions x days)

- **Advanced:**
  - LSL streaming enable/disable
  - Logging level (Info / Debug)
  - [Export Logs] button

---

## 7. Data Structures

### 7.1 Core Models

#### **Session**
```csharp
class Session
{
    Guid Id { get; set; }
    DateTime StartTime { get; set; }
    DateTime? EndTime { get; set; }
    string DeviceName { get; set; }
    string DeviceMacAddress { get; set; }
    string FirmwareVersion { get; set; }
    
    // Aggregated metrics
    int TotalSamples { get; set; }
    double AverageBPM { get; set; }
    int CalmTimeSeconds { get; set; }
    double ArtefactPercent { get; set; }
    double AverageSignalQuality { get; set; }
    
    // Relationships
    List<EEGSample> EEGSamples { get; set; }
    List<HRSample> HRSamples { get; set; }
    List<MotionSample> MotionSamples { get; set; }
    List<Marker> Markers { get; set; }
    List<EpochFeatures> Features { get; set; }
    SessionAnalytics Analytics { get; set; }
}
```

#### **EEGSample**
```csharp
class EEGSample
{
    Guid Id { get; set; }
    Guid SessionId { get; set; }
    long TimestampUtcTicks { get; set; }
    float[] Channels { get; set; }  // [AF7, AF8, TP9, TP10]
    float[] Impedance { get; set; }  // ohms per channel
    bool IsArtefact { get; set; }
}
```

#### **HRSample**
```csharp
class HRSample
{
    Guid Id { get; set; }
    Guid SessionId { get; set; }
    long TimestampUtcTicks { get; set; }
    float BPM { get; set; }
    float[] BeatIntervals { get; set; }  // optional, milliseconds
    float SignalQuality { get; set; }
    bool IsValid { get; set; }
}
```

#### **MotionSample**
```csharp
class MotionSample
{
    Guid Id { get; set; }
    Guid SessionId { get; set; }
    long TimestampUtcTicks { get; set; }
    float[] Accelerometer { get; set; }  // [X, Y, Z] in g
    float[] Gyroscope { get; set; }      // [X, Y, Z] in deg/sec
    float AccelerometerMagnitude { get; set; }
}
```

#### **EpochFeatures**
```csharp
class EpochFeatures
{
    Guid Id { get; set; }
    Guid SessionId { get; set; }
    long EpochTimestampUtcTicks { get; set; }
    
    // Band power (µV²)
    float DeltaPower { get; set; }
    float ThetaPower { get; set; }
    float AlphaPower { get; set; }
    float BetaPower { get; set; }
    
    // Relative power (%)
    float DeltaRelative { get; set; }
    float ThetaRelative { get; set; }
    float AlphaRelative { get; set; }
    float BetaRelative { get; set; }
    
    // Ratios
    float AlphaBetaRatio { get; set; }
    float ThetaBetaRatio { get; set; }
    float ThetaAlphaRatio { get; set; }
    
    // HR + Motion
    float BPM { get; set; }
    float AccelerometerMagnitude { get; set; }
    
    // Quality
    float SignalQualityPercent { get; set; }
    bool IsArtefact { get; set; }
    
    // State (computed)
    string StateLabel { get; set; }  // "calm", "focus", "elevated", "poor_signal"
    
    // User-added label (for ML training)
    string UserLabel { get; set; }
}
```

#### **Marker**
```csharp
class Marker
{
    Guid Id { get; set; }
    Guid SessionId { get; set; }
    long TimestampUtcTicks { get; set; }
    string EventType { get; set; }  // "user_note", "state_change", "milestone"
    string Label { get; set; }       // user-defined text
    Dictionary<string, object> Metadata { get; set; }
}
```

#### **SessionAnalytics**
```csharp
class SessionAnalytics
{
    Guid SessionId { get; set; }
    
    // Duration
    int TotalDurationSeconds { get; set; }
    
    // EEG Band Statistics
    float AvgDeltaPower { get; set; }
    float AvgThetaPower { get; set; }
    float AvgAlphaPower { get; set; }
    float AvgBetaPower { get; set; }
    
    // HR Statistics
    float AvgBPM { get; set; }
    float MinBPM { get; set; }
    float MaxBPM { get; set; }
    float HRVariability { get; set; }
    
    // State Time
    int CalmTimeSeconds { get; set; }
    int FocusTimeSeconds { get; set; }
    int ElevatedTimeSeconds { get; set; }
    
    // Quality
    double ArtefactPercent { get; set; }
    double AverageSignalQuality { get; set; }
    
    // Trends
    float FatigueScore { get; set; }    // theta/beta ratio
    float FocusScore { get; set; }      // alpha/(alpha+beta)
    float RecoveryRate { get; set; }    // HR decrease rate during calm
}
```

---

## 8. Implementation Roadmap (MVP → Full)

### Phase 1: MVP (Weeks 1–4)
**Goal:** Proof-of-concept working biofeedback + data acquisition

- [ ] Integrate with BlueMuse LSL streams (read EEG + HR)
- [ ] Store sessions to SQLite
- [ ] Real-time EEG + HR visualization (OxyPlot charts)
- [ ] Band power computation (scipy/MathNet)
- [ ] Heartbeat audio feedback (NAudio)
- [ ] Basic export (CSV)
- [ ] Settings persistence

**Deliverable:** Working app showing live EEG, HR, heartbeat click, CSV export

### Phase 2: Enhanced Biofeedback (Weeks 5–7)
- [ ] Adaptive soundscape engine
- [ ] State classification (calm/focus/elevated)
- [ ] Reward tone system
- [ ] Sensitivity controls
- [ ] Artefact detection + visualization
- [ ] Signal quality per electrode

### Phase 3: Analytics & Review (Weeks 8–10)
- [ ] Session database + session list view
- [ ] Historical session replay
- [ ] Feature engineering pipeline
- [ ] AI-ready feature export (per-epoch)
- [ ] Session comparison (overlay)
- [ ] Statistics dashboard

### Phase 4: Polish & Integration (Weeks 11–12)
- [ ] UI/UX refinement
- [ ] Error handling + logging
- [ ] Documentation (user guide, API)
- [ ] Optional: HDF5 export, advanced analytics

---

## 9. Success Metrics

| Metric | Target |
|--------|--------|
| **Biofeedback latency** | <100 ms |
| **Uptime** | 99%+ |
| **Data loss** | 0% |
| **Chart responsiveness** | ≥30 FPS |
| **Feature computation time** | <500 ms per epoch |
| **User satisfaction** | Intuitive onboarding, <2 min setup |

---

## 10. Open Questions & Assumptions

### Assumptions
- **Muse 5967 PPG quality** is sufficient for beat detection without external HR device
- **LSL infrastructure** (BlueMuse + LSLBridge) is stable and readily available
- **User wants desktop-first** (not mobile) application
- **Data privacy**: All data stays local (no cloud sync required for MVP)
- **Windows only** (not macOS/Linux at this stage)

### Open Questions
- [ ] Exact Muse 5967 PPG signal quality: Need specs or test data?
- [ ] Target HRV computation: Optional for MVP or required?
- [ ] Machine learning integration: Cloud-based (Azure/OpenAI) or local?
- [ ] Multi-device support: Support >1 Muse simultaneously?
- [ ] Mobile app: Companion for viewing historical data, or desktop-only?

---

## 11. Technical Debt & Future Work

### Short-Term Improvements
- Thread safety in data processing pipeline
- Unit tests for signal processing
- Integration tests (BlueMuse ↔ LSLBridge)
- Performance profiling & optimization

### Long-Term Expansion
- **Multi-sensor**: Chest HR strap, CO₂, temperature
- **AI models**: Fatigue classification, focus prediction
- **Cloud sync**: Session backup + analytics
- **Mobile app**: iOS/Android companion
- **Biofeedback modes**: VR, haptic feedback, advanced gamification

---

## 12. Glossary

| Term | Definition |
|------|-----------|
| **EEG** | Electroencephalogram (brain electrical activity) |
| **PPG** | Photoplethysmography (optical heart rate) |
| **HR** | Heart Rate (beats per minute) |
| **HRV** | Heart Rate Variability (beat-to-beat intervals) |
| **Band Power** | Power in frequency band (e.g., alpha: 8–12 Hz) |
| **LSL** | Lab Streaming Layer (standardized data streaming protocol) |
| **Artefact** | Noise or disturbance in signal (motion, electrode shift) |
| **Impedance** | Electrode-to-skin resistance (lower = better contact) |
| **Biofeedback** | Real-time physiological feedback to user |
| **Sonification** | Converting data to audio |
| **Epoch** | Fixed time window (typically 1–5 seconds) |
| **Feature** | Computed metric from raw signal (band power, ratio, etc.) |

---

## Appendix: Muse 5967 LSL Stream Schema

**Expected LSL streams from BlueMuse:**

```
Stream: Muse_5967_EEG
├─ Type: EEG
├─ Channel Count: 4
├─ Nominal Srate: 256
├─ Channel Labels: ["AF7", "AF8", "TP9", "TP10"]
└─ Unit: microvolts

Stream: Muse_5967_PPG
├─ Type: PPG
├─ Channel Count: 1
├─ Nominal Srate: 64
├─ Channel Labels: ["PPG"]
└─ Unit: raw (reflectance)

Stream: Muse_5967_Accelerometer
├─ Type: Accelerometer
├─ Channel Count: 3
├─ Nominal Srate: 52
├─ Channel Labels: ["X", "Y", "Z"]
└─ Unit: g

Stream: Muse_5967_Gyroscope
├─ Type: Gyroscope
├─ Channel Count: 3
├─ Nominal Srate: 52
├─ Channel Labels: ["X", "Y", "Z"]
└─ Unit: degrees/second
```

---

**Document Version:** 1.0  
**Last Updated:** 2026-04-18  
**Author:** AI Assistant (Claude Code)  
**Status:** Ready for Implementation
