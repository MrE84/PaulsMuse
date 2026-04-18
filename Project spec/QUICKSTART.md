# Quick Start Reference Card

**Muse 5967 Biofeedback Application**  
**Build Time**: ~60 hours (MVP)  
**Tech Stack**: WPF + SQLite + MathNet.Numerics + NAudio  

---

## 🎯 The Vision in 30 Seconds

Build a desktop app that:
1. **Reads** EEG (256 Hz) + heart rate (64 Hz) from Muse 5967 via BlueMuse's LSL streams
2. **Processes** signals: band-pass filter → FFT → band power (alpha, beta, theta, delta)
3. **Provides feedback**: heartbeat click + adaptive soundscapes
4. **Visualizes** waveforms, HR, band power, spectrogram in real-time
5. **Exports** AI-ready feature vectors (CSV, JSON, HDF5)
6. **Stores** all data in SQLite for session replay

---

## 📋 The Spec (TL;DR)

### What's Included
| Component | Status | Lines |
|-----------|--------|-------|
| Product Specification | ✅ Complete | 800+ |
| Data Models (C#) | ✅ Complete | 450+ |
| Architecture Docs | ✅ Complete | 550+ |
| Implementation Roadmap | ✅ Complete | 450+ |
| **TOTAL** | | **2,250+** |

### Core Features (MVP)
- ✅ Real-time EEG + HR visualization
- ✅ Band power computation (FFT-based)
- ✅ Heartbeat click audio (<100 ms latency)
- ✅ Session recording (SQLite)
- ✅ CSV export (features + raw)
- ✅ State classification (calm/focus/elevated)

### Phase 2+ Features
- 🔜 Adaptive soundscapes (rain, forest, ocean, etc.)
- 🔜 Session replay & comparison
- 🔜 Reward tone system
- 🔜 JSON/HDF5 export
- 🔜 Settings panel + logging

---

## 🏗️ Architecture at a Glance

```
Muse 5967
   ↓ (Bluetooth)
BlueMuse.App
   ↓ (LSL streams)
MuseBiofeedback.Desktop (YOUR APP)
   ├─ Services Layer
   │  ├─ LSL Client (read streams)
   │  ├─ Signal Processing (FFT, filtering)
   │  ├─ Analytics (band power, state)
   │  ├─ Biofeedback (audio)
   │  ├─ Session Manager (SQLite)
   │  └─ Export Engine (CSV/JSON/HDF5)
   │
   ├─ Data Layer
   │  └─ SQLite (Session, Samples, Features)
   │
   └─ UI Layer (WPF)
      ├─ Device Page (connect/battery/signal)
      ├─ Live Dashboard (EEG, HR, band power, spectrogram)
      ├─ Biofeedback Panel (audio controls)
      ├─ Session Review (history, replay)
      ├─ Export Page (CSV/JSON/HDF5)
      └─ Settings Page (filters, thresholds, audio)
```

---

## 🛠️ Tech Stack (Minimal)

```xml
<!-- Core -->
<PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" />

<!-- Signal Processing -->
<PackageReference Include="MathNet.Numerics" />

<!-- Audio -->
<PackageReference Include="NAudio" />

<!-- Charts -->
<PackageReference Include="OxyPlot.Wpf" />

<!-- Export -->
<PackageReference Include="CsvHelper" />
<PackageReference Include="Newtonsoft.Json" />

<!-- Logging -->
<PackageReference Include="Serilog" />

<!-- MVVM -->
<PackageReference Include="CommunityToolkit.Mvvm" />
```

---

## 📊 Data Models (Core 7)

```csharp
class Session           // One recording session
class EEGSample        // 256 Hz EEG samples (4 channels)
class HRSample         // ~1 Hz heart rate (from PPG)
class MotionSample     // 52 Hz accel + gyro
class EpochFeatures    // 1-sec engineered features (for ML)
class Marker           // User-added event labels
class SessionAnalytics // Session-level aggregates
```

See: `DATA_MODELS.cs`

---

## 🔄 Development Phases

### Phase 1 (Weeks 1-4): MVP
```
Week 1-2: Data layer + LSL client + basic UI
Week 3: Band power + beat detection
Week 4: Heartbeat click + export (CSV)
Result: Real-time EEG, HR, heartbeat feedback, CSV export
```

### Phase 2 (Weeks 5-7): Enhanced
```
Week 5: Adaptive soundscapes + artefact detection
Week 6: State classification + session review
Week 7: Settings + polish
Result: Full biofeedback + history management
```

### Phase 3 (Weeks 8-10): Analytics
```
Feature engineering per epoch
Session comparison + advanced dashboard
Logging + error handling
Result: AI-ready exports + production-ready
```

### Phase 4 (Weeks 11-12): Deploy
```
End-to-end testing + documentation
Installer + deployment
Result: Ready for use
```

---

## 🚀 Getting Started (15 Minutes)

### 1. Create Project
```bash
dotnet new wpf -n MuseBiofeedback.Desktop
cd MuseBiofeedback.Desktop
```

### 2. Add Dependencies
```bash
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package MathNet.Numerics
dotnet add package NAudio
dotnet add package OxyPlot.Wpf
dotnet add package CsvHelper
dotnet add package Newtonsoft.Json
dotnet add package Serilog
dotnet add package CommunityToolkit.Mvvm
```

### 3. Scaffold Models
Copy DATA_MODELS.cs to `Models/` folder

### 4. Create DbContext
```csharp
public class MuseDbContext : DbContext
{
    public DbSet<Session> Sessions { get; set; }
    public DbSet<EEGSample> EEGSamples { get; set; }
    public DbSet<HRSample> HRSamples { get; set; }
    public DbSet<MotionSample> MotionSamples { get; set; }
    public DbSet<EpochFeatures> Features { get; set; }
    public DbSet<Marker> Markers { get; set; }
    public DbSet<SessionAnalytics> Analytics { get; set; }
}
```

### 5. Init Database
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 6. Create LSL Client Service
```csharp
public class LSLClient : ILSLClient
{
    public event EventHandler<EEGSampleReceivedEventArgs> EEGSampleReceived;
    public event EventHandler<HRSampleReceivedEventArgs> HRSampleReceived;
    
    public async Task ConnectAsync(...) { /* Subscribe to LSL streams */ }
}
```

### 7. Build UI Shell
Create main window with 6 tabs (Device, Live, Biofeedback, Review, Export, Settings)

### 8. Test
Pair Muse 5967, start BlueMuse.App, verify LSL streams, run your app

---

## 📈 Key Metrics

| Metric | Target |
|--------|--------|
| Biofeedback latency | <100 ms |
| Chart update rate | ≥30 FPS |
| Memory (1-hour session) | <500 MB |
| Data loss | 0% |
| Setup time | <2 minutes |

---

## ⚠️ Common Pitfalls

### ❌ Don't
- Don't rebuild Bluetooth ↔ LSL pipeline (use BlueMuse)
- Don't use synchronous I/O (use async/await)
- Don't store large data in memory (use circular buffers)
- Don't forget to flush SQLite frequently (every ~1 sec)
- Don't skip error handling for LSL reconnects

### ✅ Do
- Do reuse BlueMuse's LSL streaming layer
- Do implement LSL client on separate thread
- Do use Entity Framework for database access
- Do implement Serilog for debugging
- Do test band power with scipy: `signal.welch(x, fs=256)`

---

## 🐛 Debugging Tips

### LSL Streams Not Found?
```bash
# Check BlueMuse is running
ps aux | grep BlueMuse

# Use LSL Monitor to verify streams
C:\lsl\bin\LSLViewer.exe
```

### Band Power Unreasonable?
```python
# Verify with scipy
from scipy import signal
f, Pxx = signal.welch(x, fs=256, nperseg=256)
alpha_idx = np.where((f >= 8) & (f <= 12))[0]
print(f"Alpha power: {np.sum(Pxx[alpha_idx]):.2f} µV²")
```

### Heartbeat Click Delayed?
- Use `PlayAsync()` (not blocking)
- Run audio on separate thread
- Use WAV format (no decoding)
- Verify latency: <50 ms (detection) + <50 ms (playback)

### Database Corrupted?
```bash
# Backup and reset
rm *.db *.db-wal *.db-shm
dotnet ef database update  # Recreate schema
```

---

## 📚 Documentation Files

```
Project spec/
├── README.md                         ← Start here
├── PRODUCT_SPEC.md                   ← Complete requirements
├── DATA_MODELS.cs                    ← C# models (copy this)
├── ARCHITECTURE.md                   ← System design
├── IMPLEMENTATION_CHECKLIST.md        ← Week-by-week plan
└── QUICKSTART.md                     ← This file
```

---

## 🎯 Success Criteria (First Build)

By end of Week 1, you should have:
- [ ] New WPF project created
- [ ] Data models compiled without errors
- [ ] SQLite database initialized
- [ ] LSL client connects to BlueMuse streams
- [ ] Basic UI shell with 6 tabs
- [ ] Live EEG chart updating
- [ ] Compile without warnings

By end of Week 4, you should have:
- [ ] Real-time EEG + HR visualization
- [ ] Band power computation working
- [ ] Heartbeat click <100 ms latency
- [ ] CSV export functional
- [ ] Session storage in SQLite

---

## 📞 Reference Commands

```bash
# Create project
dotnet new wpf -n MuseBiofeedback.Desktop

# Add NuGet
dotnet add package {PackageName}

# Database
dotnet ef migrations add {MigrationName}
dotnet ef database update
dotnet ef database update --revert  # Undo

# Build
dotnet build
dotnet run

# Test LSL
mono LSLViewer.exe  # Or: C:\lsl\bin\LSLViewer.exe
```

---

## 🤖 AI-Ready Export Format

```
timestamp,delta_power,theta_power,alpha_power,beta_power,
delta_rel,theta_rel,alpha_rel,beta_rel,
alpha_beta_ratio,theta_beta_ratio,theta_alpha_ratio,
bpm,bpm_trend,accel_magnitude,
signal_quality,is_artefact,state_label,user_label

2026-04-18T10:05:00.000,12.3,45.6,78.9,123.4,0.05,0.18,0.31,0.49,...
2026-04-18T10:05:01.000,13.1,46.2,79.3,124.1,0.05,0.18,0.31,0.49,...
```

Perfect for: `pd.read_csv()`, scikit-learn, TensorFlow

---

## ⏱️ Time Budget

| Task | Hours | Status |
|------|-------|--------|
| Project setup | 2 | ⏳ |
| Data layer | 4 | ⏳ |
| LSL client | 6 | ⏳ |
| Band power | 8 | ⏳ |
| UI charts | 6 | ⏳ |
| Heartbeat audio | 3 | ⏳ |
| Storage + export | 4 | ⏳ |
| Testing + docs | 6 | ⏳ |
| **TOTAL MVP** | **39** | ⏳ |

**Real-world**: 2-3 weeks full-time, 6-8 weeks part-time (10 hrs/week)

---

## 🎓 Learn More

- **Signal Processing**: https://numerics.mathdotnet.com/filtering.html
- **FFT Explained**: https://en.wikipedia.org/wiki/Fast_Fourier_transform
- **EEG Bands**: https://en.wikipedia.org/wiki/Electroencephalography#Frequency_bands
- **Heart Rate Variability**: https://en.wikipedia.org/wiki/Heart_rate_variability
- **Lab Streaming Layer**: https://github.com/sccn/labstreaminglayer

---

## 📄 License & Attribution

This specification and implementation guide is provided as-is for the BlueMuse project.  
Reuse and modification allowed with attribution.

**Created**: 2026-04-18  
**Version**: 1.0  
**Status**: ✅ Ready to Build

---

**Next Step**: Read `PRODUCT_SPEC.md` for detailed requirements, then start Phase 1 from `IMPLEMENTATION_CHECKLIST.md`

Good luck! 🚀
