# Implementation Checklist & Quick-Start Guide

## Pre-Development Setup

### Step 1: Environment Setup
- [ ] Visual Studio 2019+ (with C# workload)
- [ ] .NET 6.0 or 7.0 SDK installed
- [ ] SQLite 3.x (bundled with EF Core)
- [ ] Clone/pull latest BlueMuse codebase
- [ ] Test BlueMuse.App ↔ LSLBridge communication works
  - [ ] Pair Muse 5967 headband via Bluetooth
  - [ ] Open BlueMuse.App, verify device discovery
  - [ ] Start stream, verify LSL streams available
  - [ ] Confirm `Muse_5967_EEG`, `Muse_5967_PPG`, etc. streams visible in LSL monitor

### Step 2: Project Structure
- [ ] Create new WPF project: `MuseBiofeedback.Desktop`
- [ ] Add project reference to BlueMuse.App (for shared models if needed)
- [ ] Folder structure (per ARCHITECTURE.md):
  ```
  MuseBiofeedback.Desktop/
  ├── Views/
  ├── ViewModels/
  ├── Services/
  ├── Models/
  ├── Data/
  ├── Utilities/
  ├── Resources/
  └── MuseBiofeedback.Desktop.csproj
  ```

### Step 3: NuGet Packages
- [ ] `Microsoft.EntityFrameworkCore`
- [ ] `Microsoft.EntityFrameworkCore.Sqlite`
- [ ] `MathNet.Numerics`
- [ ] `NAudio`
- [ ] `OxyPlot.Wpf`
- [ ] `CsvHelper`
- [ ] `Newtonsoft.Json`
- [ ] `Serilog`
- [ ] `CommunityToolkit.Mvvm`

---

## Phase 1: MVP - Core Infrastructure (Weeks 1-2)

### 1.1 Data Layer
- [ ] Create `Models/` folder with all data models (copy from DATA_MODELS.cs)
- [ ] Create `Data/MuseDbContext.cs` (EF Core DbContext)
  ```csharp
  public class MuseDbContext : DbContext
  {
      public DbSet<Session> Sessions { get; set; }
      public DbSet<EEGSample> EEGSamples { get; set; }
      public DbSet<HRSample> HRSamples { get; set; }
      // ... other sets
  }
  ```
- [ ] Create initial EF Core migration
  ```bash
  dotnet ef migrations add Initial
  dotnet ef database update
  ```
- [ ] Create `Data/SessionRepository.cs` with CRUD methods
  - [ ] `CreateSessionAsync()`
  - [ ] `SaveSampleAsync()`
  - [ ] `GetSessionAsync()`
  - [ ] `GetAllSessionsAsync()`

### 1.2 LSL Client Service
- [ ] Create `Services/LSLClient.cs`
  - [ ] Connect to LSL streams from BlueMuse
  - [ ] Read EEG samples (256 Hz)
  - [ ] Read PPG samples (64 Hz)
  - [ ] Read motion samples (52 Hz)
  - [ ] Implement event handlers for UI subscription
  - [ ] Implement reconnection logic
  - [ ] Test: Verify streams are received in real-time

### 1.3 Basic UI Shell
- [ ] Create main window (XAML) with tab control
  - [ ] 6 tabs: Device, Live, Biofeedback, Review, Export, Settings
- [ ] Create `Views/DevicePageView.xaml` + `ViewModels/DevicePageVM.cs`
  - [ ] Display connection status
  - [ ] Device name, MAC, battery
  - [ ] [Connect] [Disconnect] buttons
  - [ ] Signal quality bars (basic)
  - [ ] Test: Verify UI updates when connecting/disconnecting

### 1.4 Basic Storage
- [ ] Create session when user clicks [Start Recording]
- [ ] Store incoming EEG/HR/motion samples to SQLite
- [ ] Implement periodic auto-save (every 1 sec)
- [ ] Test: Verify data persists to database

### 1.5 Basic Visualization
- [ ] Create `Views/LiveDashboardView.xaml` with OxyPlot charts
  - [ ] EEG waveform (scrolling)
  - [ ] HR chart (BPM over time)
  - [ ] Band power chart (placeholder)
- [ ] Bind to live data from LSLClient
- [ ] Test: Verify charts update in real-time

### 1.6 Band Power Computation
- [ ] Create `Services/SignalProcessingService.cs`
  - [ ] Implement band-pass filter (1-50 Hz)
  - [ ] Implement FFT (using MathNet.Numerics)
  - [ ] Compute band power: delta (1-4), theta (4-8), alpha (8-12), beta (12-30)
  - [ ] Apply to 1-sec sliding windows
- [ ] Subscribe in LiveDashboardVM
- [ ] Add band power chart to Live Dashboard
- [ ] Test: Verify band power values are reasonable (0-100 µV²)

### 1.7 Basic Heart Rate Detection
- [ ] Create beat detection from PPG
  - [ ] Simple threshold-based or R-peak detection
  - [ ] Output BPM estimate
- [ ] Display on HR chart
- [ ] Test: Verify BPM is 50-120 range, updates smoothly

### 1.8 Export (CSV)
- [ ] Create `Services/ExportService.cs`
  - [ ] Export raw EEG to CSV
  - [ ] Export HR data to CSV
  - [ ] Export basic features per epoch
- [ ] Add simple export button to UI
- [ ] Test: Verify CSV files are readable in Excel/pandas

---

## Phase 2: Biofeedback & Analytics (Weeks 3-4)

### 2.1 Heartbeat Audio
- [ ] Create `Services/BiofeedbackService.cs`
  - [ ] Use NAudio to play sounds
  - [ ] Implement heartbeat click/thump/pulse synthesis
  - [ ] Connect to beat detector (HR)
  - [ ] Latency <100 ms
- [ ] Create `Views/BiofeedbackPanelView.xaml`
  - [ ] Checkbox: Enable/disable
  - [ ] Sound type selector
  - [ ] Volume slider
- [ ] Test: Verify click plays on each heartbeat, latency <100 ms

### 2.2 Adaptive Soundscape
- [ ] Implement soundscape engine (rain, forest, ocean, ambient, white/pink noise)
  - [ ] Use pre-recorded audio files
  - [ ] OR: Procedural generation (e.g., white noise + filtering)
- [ ] Modulate soundscape intensity based on HR
  - [ ] Low HR → soft, slow
  - [ ] High HR → bright, fast
- [ ] Add soundscape selector to BiofeedbackPanelView
- [ ] Test: Verify soundscape changes intensity with HR

### 2.3 Artefact Detection
- [ ] Create `Utilities/SignalProcessing/ArtefactDetector.cs`
  - [ ] Motion-based: accel magnitude >2g → artefact
  - [ ] Amplitude-based: EEG >100 µV → artefact
  - [ ] Flag epochs as artefact
- [ ] Store artefact flag in SQLite
- [ ] Visualize on chart (red markers)
- [ ] Test: Verify artefacts detected when moving

### 2.4 State Classification
- [ ] Create state classes:
  - [ ] Calm: HR <70 && alpha >20%
  - [ ] Focus: beta >30% && alpha <15%
  - [ ] Elevated: HR >90 OR motion >1g
  - [ ] Poor Signal: >20% artefact
- [ ] Compute per epoch
- [ ] Track time in each state
- [ ] Display on UI (color-coded)
- [ ] Test: Verify states update correctly

### 2.5 Session Review
- [ ] Create `Views/SessionReviewView.xaml`
  - [ ] List all sessions
  - [ ] Select session, view all charts
  - [ ] Zoom/inspect time ranges
- [ ] Create `ViewModels/SessionReviewVM.cs`
- [ ] Test: Verify can replay any session

### 2.6 Enhanced Export (JSON + Features)
- [ ] Export per-epoch features (engineering-ready)
- [ ] Export session summary
- [ ] Export JSON format
- [ ] Test: Verify feature vectors are correct

---

## Phase 3: Polish & Advanced Features (Weeks 5-6)

### 3.1 Reward System
- [ ] Detect calm state milestones (5, 15, 30 min)
- [ ] Play reward tone sequence
- [ ] Update UI with achievement badges
- [ ] Test: Verify rewards trigger at correct times

### 3.2 Settings Persistence
- [ ] Create `Views/SettingsPageView.xaml`
- [ ] Store AppSettings to database
- [ ] Load on app startup
- [ ] Allow tuning of:
  - [ ] Filter parameters
  - [ ] Calm/focus/elevated thresholds
  - [ ] Audio device
  - [ ] Session folder
- [ ] Test: Verify settings persist across restarts

### 3.3 Error Handling & Logging
- [ ] Implement Serilog logging throughout
- [ ] Log to file + console
- [ ] Handle LSL disconnects gracefully
- [ ] Auto-reconnect on failure
- [ ] Display user-friendly error messages
- [ ] Test: Verify app recovers from LSL loss

### 3.4 UI/UX Polish
- [ ] Dark theme or customizable colors
- [ ] Status indicators (connected, recording, etc.)
- [ ] Help tooltips
- [ ] Settings validation
- [ ] Responsive layout
- [ ] Test: Verify UI is intuitive

### 3.5 Performance Optimization
- [ ] Profile memory usage
- [ ] Optimize hot paths (band power computation)
- [ ] Implement circular buffers for live data
- [ ] Parallel processing where appropriate
- [ ] Test: Verify <500 MB memory for 1-hour session

### 3.6 HDF5 Export (Optional)
- [ ] Implement HDF5 export using HDF5-CSharp
- [ ] Useful for large datasets / ML pipelines
- [ ] Test: Verify HDF5 files readable in Python

---

## Phase 4: Integration & Testing (Weeks 7-8)

### 4.1 Integration Testing
- [ ] Test full workflow:
  - [ ] Connect device
  - [ ] Record 5-minute session
  - [ ] Verify data in database
  - [ ] Export to CSV
  - [ ] Load in pandas / numpy
  - [ ] Verify features are sensible
- [ ] Test LSL streaming to external apps (optional)

### 4.2 User Acceptance Testing
- [ ] Biofeedback: Does heartbeat click sync with real pulse?
- [ ] Analytics: Do calm/focus scores match subjective state?
- [ ] Performance: Does app run smoothly for 1+ hours?
- [ ] Data Loss: Zero dropouts during recording?

### 4.3 Documentation
- [ ] User guide (how to use app)
- [ ] Developer guide (API docs)
- [ ] Troubleshooting guide
- [ ] API documentation for LSL export

### 4.4 Deployment
- [ ] Create installer (MSIX or standalone .exe)
- [ ] Test on clean Windows machine
- [ ] Verify BlueMuse co-exists without conflicts
- [ ] Package audio files, databases, etc.

---

## MVP Success Criteria

Must have:
- [ ] Real-time EEG + HR visualization
- [ ] Heartbeat audio feedback (<100 ms latency)
- [ ] Band power computation (alpha, beta, theta, delta)
- [ ] Session recording + storage
- [ ] CSV export (raw + features)
- [ ] State classification (calm/focus/elevated)
- [ ] UI is intuitive

Nice to have:
- [ ] Adaptive soundscape
- [ ] Session replay
- [ ] JSON export
- [ ] Settings panel

---

## Development Tips

### Testing LSL Streams
Use LSL Monitor (included with LSL SDK) to verify streams:
```bash
C:\path\to\lsl\Matlab\lslkit\bin\LSLViewer.exe
```
Look for streams like `Muse_5967_EEG`, `Muse_5967_PPG`.

### Testing Band Power
Use scipy in Python to verify your band power computations:
```python
from scipy import signal
import numpy as np

# Your computed band power
my_band_power = 45.2  # µV²

# Verify with scipy
x = np.random.randn(256)  # 1 sec of EEG
f, Pxx = signal.welch(x, fs=256, nperseg=256)
alpha_idx = np.where((f >= 8) & (f <= 12))[0]
scipy_alpha_power = np.sum(Pxx[alpha_idx])
```

### Debugging LSL Connection
If streams aren't appearing:
1. Verify BlueMuse.App is running and shows "Streaming" status
2. Check LSL Monitor for available streams
3. Verify LSLBridge.exe process is running (task manager)
4. Check AppData logs:
   - BlueMuse logs: `C:\Users\{User}\AppData\Local\Packages\...\LocalState\Logs\`
   - LSLBridge logs: `C:\Users\{User}\AppData\Local\Packages\...\LocalCache\Local\Logs\`

### Audio File Formats
Use WAV format for lowest latency. Store in:
```
MuseBiofeedback.Desktop/Resources/Sounds/
├── heartbeat_click.wav
├── heartbeat_thump.wav
├── heartbeat_pulse.wav
├── reward_tone.wav
├── rain.wav
├── forest.wav
├── ocean.wav
├── ambient.wav
├── white_noise.wav
└── pink_noise.wav
```

### Database Backup
SQLite database files are stored in `{SessionsFolder}/`. Back them up periodically:
```csharp
File.Copy(dbPath, backupPath);
```

---

## Time Estimates

| Component | Hours |
|-----------|-------|
| Data layer + EF Core | 4 |
| LSL client | 6 |
| Basic UI shell | 4 |
| Band power + signal processing | 8 |
| Heart rate detection | 4 |
| Heartbeat audio | 3 |
| Artefact detection | 4 |
| State classification | 2 |
| Session storage + export | 4 |
| Charts + visualization | 6 |
| Biofeedback (soundscape) | 4 |
| Settings + UI polish | 4 |
| Testing + documentation | 6 |
| **TOTAL (MVP)** | **59 hours** |

**Realistic timeline**: 2-3 weeks full-time, 6-8 weeks part-time (10 hrs/week).

---

## Troubleshooting Common Issues

### Issue: LSL streams not found
**Solution**: 
- Verify BlueMuse.App is running
- Check device is paired and streaming
- Restart LSLBridge

### Issue: Band power values are too high/low
**Solution**:
- Verify filter design (band-pass 1-50 Hz)
- Check FFT window function (Hann recommended)
- Verify sampling rate (256 Hz for EEG)

### Issue: Heartbeat click has high latency
**Solution**:
- Use `PlayAsync()` with `WaitHandle` instead of blocking
- Run audio playback on separate thread
- Use WAV format (no decoding overhead)

### Issue: Database grows too large
**Solution**:
- Compress old sessions (downsample + archive)
- Implement retention policy (delete >90 days old)
- Use HDF5 export for archival (more efficient)

### Issue: App crashes on app start
**Solution**:
- Clear SQLite WAL files: `rm *.db-wal`
- Check logs in AppData
- Verify .NET 6/7 SDK is installed

---

## Reference Documentation

- [Lab Streaming Layer (LSL)](https://github.com/sccn/labstreaminglayer)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [MathNet.Numerics](https://numerics.mathdotnet.com/)
- [NAudio](https://github.com/naudio/NAudio)
- [OxyPlot](https://oxyplot.github.io/)
- [Signal Processing (SciPy equivalent)](https://numerics.mathdotnet.com/filtering.html)

---

**Version**: 1.0  
**Last Updated**: 2026-04-18  
**Next Review**: After MVP completion
