# Muse 5967 Biofeedback Application - Project Specification

**Version**: 1.0  
**Created**: 2026-04-18  
**Status**: Ready for Implementation  
**Author**: AI Assistant (Claude Code)

---

## 📋 Document Overview

This folder contains the complete specification and implementation guide for the **Muse 5967 Biofeedback & Analytics Platform** — a desktop application for real-time EEG + heart rate monitoring, signal processing, and AI-ready data export.

### Quick Navigation

| Document | Purpose | Audience |
|----------|---------|----------|
| **PRODUCT_SPEC.md** | Complete functional and technical requirements | Product Owners, Stakeholders |
| **DATA_MODELS.cs** | Core C# data structures for database and business logic | Developers |
| **ARCHITECTURE.md** | System architecture, module organization, data flows | Architects, Developers |
| **IMPLEMENTATION_CHECKLIST.md** | Phase-by-phase development roadmap with time estimates | Project Managers, Developers |
| **README.md** | This file — navigation and project summary | Everyone |

---

## 🎯 Project Vision

Build a **data acquisition and analysis platform** (not just a meditation app) that:

1. **Acquires** raw EEG (4 channels @ 256 Hz) + PPG/HR + motion from Muse 5967
2. **Processes** signals in real-time: band-pass filtering, band power extraction, beat detection
3. **Provides biofeedback** via:
   - Heartbeat sonification (click/thump on each beat, <100 ms latency)
   - Adaptive soundscapes (rain, forest, ocean, etc. modulated by HR)
4. **Visualizes** live multi-channel waveforms, spectrograms, band power, HR trends
5. **Exports** AI-ready feature vectors (per-epoch: band power, ratios, HR, quality, labels)
6. **Stores** sessions persistently (SQLite) with full session replay

---

## 🏗️ High-Level Architecture

```
Muse 5967 (BLE) → BlueMuse.App (UWP) → LSLBridge (LSL) → MuseBiofeedback.Desktop
                                                              ├─ UI (WPF, Charts)
                                                              ├─ Signal Processing
                                                              ├─ Analytics
                                                              ├─ Biofeedback (Audio)
                                                              ├─ Database (SQLite)
                                                              └─ Export (CSV/JSON/HDF5)
```

**Key Design Principle**: Extend existing BlueMuse infrastructure (don't rebuild). Reuse Bluetooth ↔ LSL pipeline. Focus on analytics, biofeedback, and data export layers.

---

## 📊 Data at a Glance

### Inputs (from Muse 5967)
- **EEG**: 4 channels (AF7, AF8, TP9, TP10) @ 256 Hz
- **PPG**: 1 channel @ 64 Hz (for heart rate extraction)
- **Motion**: Accelerometer + Gyroscope @ 52 Hz
- **Battery**: Discrete status updates

### Processing
- Band-pass filtering (1–50 Hz)
- Notch filtering (50/60 Hz power line)
- FFT → band power (delta, theta, alpha, beta)
- Beat detection (PPG → BPM)
- Artefact detection (motion + amplitude thresholds)
- State classification (calm, focus, elevated, poor signal)

### Outputs
- **Real-time UI**: EEG waveforms, HR chart, band power, spectrogram, quality indicators
- **Audio feedback**: Heartbeat click + adaptive soundscape
- **Storage**: SQLite session database
- **Export**:
  - CSV: Raw samples + engineered features (pandas-ready)
  - JSON: Hierarchical, human-readable
  - HDF5: Efficient binary (optional, future)

---

## 🛠️ Core Modules

### 1. **Data Layer** (SQLite + EF Core)
- Session management (CRUD)
- Sample storage: EEG, HR, motion (indexed for fast queries)
- Feature tables: per-epoch band power, ratios, state
- Analytics: session-level summaries
- Markers: user-defined events/labels

### 2. **LSL Client Service**
- Connects to BlueMuse's LSL streams
- Real-time sample reception (non-blocking)
- Reconnection logic
- Timestamp synchronization

### 3. **Signal Processing Service**
- Band-pass + notch filtering (MathNet.Numerics)
- FFT spectrum analysis
- Band power computation (1–50 Hz bands)
- Beat detection (threshold-based or peak detection)
- Artefact detection (motion + amplitude)

### 4. **Analytics Service**
- Per-epoch feature extraction:
  - Band power (5 values)
  - Relative power (% of total)
  - Ratios (alpha/beta, theta/beta, etc.)
  - HR, motion, quality
  - State label
- Session-level metrics (average, min/max, durations)

### 5. **Biofeedback Service** (NAudio)
- Heartbeat sonification: Play click/thump/pulse on beat detection
- Adaptive soundscape: Modulate intensity based on HR
- Reward tones: Milestones, state transitions
- Low-latency audio playback (<100 ms)

### 6. **Visualization** (WPF + OxyPlot)
- Real-time EEG waveform (scrolling)
- HR chart (BPM vs. time)
- Band power chart (stacked area or multi-line)
- Spectrogram (frequency heatmap)
- Signal quality bars (per electrode)
- Event timeline (state markers)
- Statistics panel (duration, HR stats, calm time, etc.)

### 7. **Export Service**
- CSV: Raw samples, engineered features, summaries
- JSON: Structured hierarchical format
- HDF5: Efficient binary (future)
- AI-ready feature vectors for ML pipelines

---

## 📈 Phased Roadmap

### Phase 1: MVP (Weeks 1–4)
**Goal**: Proof-of-concept with core biofeedback

- [x] Data models & SQLite schema
- [ ] LSL client (read EEG, PPG, motion)
- [ ] Basic UI shell (6 tabs)
- [ ] EEG + HR visualization
- [ ] Band power computation
- [ ] Beat detection
- [ ] Heartbeat click feedback
- [ ] Session storage + CSV export

**Deliverable**: Working app with real-time EEG, HR, heartbeat click, and basic export.

### Phase 2: Enhanced Biofeedback (Weeks 5–7)
- [ ] Adaptive soundscapes (6 types)
- [ ] State classification (calm/focus/elevated)
- [ ] Artefact detection + visualization
- [ ] Reward tone system
- [ ] Sensitivity controls
- [ ] Session replay / history

### Phase 3: Analytics & Polish (Weeks 8–10)
- [ ] Feature engineering per epoch
- [ ] AI-ready export (feature vectors)
- [ ] Session comparison (overlay)
- [ ] Advanced analytics dashboard
- [ ] Logging + error handling
- [ ] UI/UX refinement

### Phase 4: Integration & Deployment (Weeks 11–12)
- [ ] End-to-end testing
- [ ] HDF5 export (optional)
- [ ] Documentation
- [ ] Installer + deployment
- [ ] Performance optimization

---

## 🧠 Key Features

### Biofeedback (Core Differentiator)
- **Heartbeat Sonification**: Play sound on each detected beat (<100 ms latency)
- **Adaptive Soundscape**: Background music that modulates with physiological state
- **Reward System**: Play achievement tones for milestones (5/15/30 min calm)

### Analytics
- **Band Power**: Delta, theta, alpha, beta extracted via FFT
- **Ratios**: Alpha/beta (focus), theta/beta (fatigue)
- **State Classification**: Calm, focused, elevated, poor signal
- **HRV**: Heart rate variability (beat intervals, RMSSD, SDNN if available)

### Data Export
- **AI-Ready Features**: Per-epoch vectors for ML training
- **Multiple Formats**: CSV, JSON, HDF5
- **Session Comparison**: Overlay metrics across sessions
- **Session Replay**: Play back all charts from any past session

---

## 🚀 Getting Started

### Prerequisites
- Windows 10/11 (64-bit recommended)
- Visual Studio 2019+ with C# workload
- .NET 6.0 or 7.0 SDK
- Muse 5967 headband (paired with BlueMuse.App)
- BlueMuse infrastructure running (LSL streams available)

### Quick Start
1. **Read PRODUCT_SPEC.md** to understand requirements
2. **Review ARCHITECTURE.md** for system design
3. **Follow IMPLEMENTATION_CHECKLIST.md** for phase-by-phase dev plan
4. **Reference DATA_MODELS.cs** for database schema

### First Build
```bash
# Create new WPF project
dotnet new wpf -n MuseBiofeedback.Desktop

# Add NuGet packages
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package MathNet.Numerics
dotnet add package NAudio
dotnet add package OxyPlot.Wpf
dotnet add package CsvHelper
dotnet add package Newtonsoft.Json
dotnet add package Serilog

# Scaffold models (from DATA_MODELS.cs)
# Scaffold ViewModels (MVVM pattern)
# Create Services (LSL, SignalProcessing, etc.)
```

---

## 📊 Success Metrics

| Metric | Target | Notes |
|--------|--------|-------|
| **Biofeedback Latency** | <100 ms | Heartbeat click → audio output |
| **Chart Update Rate** | ≥30 FPS | Live visualization |
| **Data Processing** | <500 ms | Per-sample → features computed |
| **Memory Usage** | <500 MB | 1-hour session |
| **Data Loss** | 0% | Auto-flush ≥1/sec |
| **Uptime** | 99%+ | Stable 1+ hour sessions |
| **Usability** | <2 min setup | Intuitive dashboard |

---

## 🔧 Technology Stack

| Layer | Technology |
|-------|-----------|
| **UI** | WPF (Windows Presentation Foundation) |
| **Charting** | OxyPlot |
| **Database** | SQLite + Entity Framework Core 7.x |
| **Signal Processing** | MathNet.Numerics, NumSharp |
| **Audio** | NAudio 2.x |
| **LSL Streaming** | Lab Streaming Layer (via BlueMuse) |
| **Export** | CsvHelper, Newtonsoft.Json, HDF5-CSharp |
| **Logging** | Serilog 3.x |
| **MVVM** | MVVM Community Toolkit |

---

## 🎓 Learning Resources

### Signal Processing
- [MathNet.Numerics Filtering](https://numerics.mathdotnet.com/filtering.html)
- [FFT Basics](https://en.wikipedia.org/wiki/Fast_Fourier_transform)
- [EEG Band Power](https://en.wikipedia.org/wiki/Electroencephalography#Frequency_bands)

### Biofeedback & HRV
- [Heart Rate Variability](https://en.wikipedia.org/wiki/Heart_rate_variability)
- [Sonification (sound from data)](https://en.wikipedia.org/wiki/Sonification)
- [Biofeedback systems](https://en.wikipedia.org/wiki/Biofeedback)

### Lab Streaming Layer
- [LSL Documentation](https://github.com/sccn/labstreaminglayer)
- [LSL Data Format](https://github.com/sccn/labstreaminglayer/wiki/ProtocolSpecification)

### Machine Learning (future)
- [scikit-learn with EEG features](https://scikit-learn.org/)
- [TensorFlow/Keras classification](https://www.tensorflow.org/)

---

## 📝 Notes & Assumptions

### Assumptions
1. **Muse 5967 PPG quality** is sufficient for beat detection (no external HR device needed)
2. **BlueMuse infrastructure** is stable and accessible (LSL streams working)
3. **Windows desktop only** (not macOS/Linux for MVP)
4. **Single device per session** (multi-device future work)
5. **No cloud sync** (data stays local)
6. **No real-time AI** (analysis is post-hoc, feature export for offline ML)

### Open Questions
- [ ] What's the acceptable latency for biofeedback? (<100 ms? <50 ms?)
- [ ] Should app support multi-device streaming? (Multiple Muses simultaneously)
- [ ] Interest in cloud sync / mobile app companion?
- [ ] Real-time fatigue classification (ML model running live)?
- [ ] Integration with external tools (Python API, webhooks)?

---

## 🤝 Contributing

When implementing features:
1. Follow MVVM pattern (separate Views, ViewModels, Services)
2. Write async/await for I/O-bound operations
3. Use thread-safe collections for multi-threaded access
4. Document data schemas (comments in models)
5. Add unit tests for signal processing, analytics
6. Log at INFO level during normal operation, DEBUG for troubleshooting

---

## 📞 Support

### Troubleshooting
- **LSL streams not found**: Check BlueMuse.App is running, device is streaming
- **Band power unreasonable**: Verify filter design (1–50 Hz band-pass)
- **Heartbeat click has latency**: Use async playback, separate audio thread
- **Database grows too large**: Implement retention policy, archive old sessions

### Logs
- **Application**: `{SessionsFolder}/logs/app.log` (Serilog)
- **BlueMuse**: `C:\Users\{User}\AppData\Local\Packages\...\LocalState\Logs\`
- **LSLBridge**: `C:\Users\{User}\AppData\Local\Packages\...\LocalCache\Local\Logs\`

---

## 📅 Timeline & Milestones

| Milestone | Timeline | Status |
|-----------|----------|--------|
| Specification Complete | 2026-04-18 | ✅ Done |
| MVP (Phase 1) | Week 1-4 | ⏳ Not Started |
| Biofeedback Enhanced (Phase 2) | Week 5-7 | ⏳ Not Started |
| Analytics & Polish (Phase 3) | Week 8-10 | ⏳ Not Started |
| Deployment Ready (Phase 4) | Week 11-12 | ⏳ Not Started |

---

## 📄 File Manifest

```
Project spec/
├── README.md                        (This file)
├── PRODUCT_SPEC.md                  (14 sections, 50+ pages detailed requirements)
├── DATA_MODELS.cs                   (Complete C# entity models for database)
├── ARCHITECTURE.md                  (System design, module organization, data flows)
├── IMPLEMENTATION_CHECKLIST.md       (Phase-by-phase dev roadmap, 8 weeks)
└── [Additional resources as needed]
```

---

## 🎯 Success Criteria (MVP)

Must have:
- [ ] Real-time EEG visualization (4 channels, 10-sec window)
- [ ] Heart rate chart (BPM over time)
- [ ] Band power computation (alpha, beta, theta, delta)
- [ ] Heartbeat audio feedback (<100 ms latency)
- [ ] Session recording to SQLite
- [ ] CSV export (raw samples + features)
- [ ] State classification (calm/focus/elevated)
- [ ] Intuitive 6-tab UI

Won't have (Phase 2+):
- [ ] Adaptive soundscapes (Phase 2)
- [ ] Session replay (Phase 2)
- [ ] HDF5 export (Phase 3)
- [ ] Advanced analytics dashboards (Phase 3)
- [ ] Real-time ML classification (Future)
- [ ] Cloud sync (Future)

---

## 🚀 Ready to Build?

1. **Start with Phase 1** (IMPLEMENTATION_CHECKLIST.md)
2. **Reference DATA_MODELS.cs** for database schema
3. **Follow ARCHITECTURE.md** for module organization
4. **Consult PRODUCT_SPEC.md** for requirements clarity

---

**Document Version**: 1.0  
**Last Updated**: 2026-04-18  
**Author**: Claude Code (AI Assistant)  
**Status**: ✅ Ready for Implementation

For questions or clarifications, refer to specific sections above or the detailed documents.
