// Core Data Models for Muse 5967 Biofeedback Application
// File Location: /Models/
// Database: SQLite via Entity Framework Core

using System;
using System.Collections.Generic;

namespace MuseBiofeedback.Models
{
    /// <summary>
    /// Represents a complete meditation/analysis session.
    /// Each session corresponds to one database file (SQLite).
    /// </summary>
    public class Session
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        // Metadata
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public TimeSpan Duration => (EndTime ?? DateTime.UtcNow) - StartTime;

        // Device Info
        public string DeviceName { get; set; }
        public string DeviceMacAddress { get; set; }
        public string FirmwareVersion { get; set; }
        public string ModelName { get; set; } = "Muse 5967";

        // Session Configuration
        public string SessionLabel { get; set; }  // User-assigned name
        public string Notes { get; set; }

        // Aggregated Metrics (computed at end)
        public int TotalSamples { get; set; }
        public double DurationSeconds => (EndTime ?? DateTime.UtcNow - StartTime).TotalSeconds;
        public double AverageBPM { get; set; }
        public double MinBPM { get; set; }
        public double MaxBPM { get; set; }
        public int CalmTimeSeconds { get; set; }
        public int FocusTimeSeconds { get; set; }
        public int ElevatedTimeSeconds { get; set; }
        public double ArtefactPercent { get; set; }
        public double AverageSignalQuality { get; set; }

        // Relationships
        public List<EEGSample> EEGSamples { get; set; } = new();
        public List<HRSample> HRSamples { get; set; } = new();
        public List<MotionSample> MotionSamples { get; set; } = new();
        public List<Marker> Markers { get; set; } = new();
        public List<EpochFeatures> Features { get; set; } = new();
        public SessionAnalytics Analytics { get; set; }

        // Tracking
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime? ModifiedAtUtc { get; set; }
        public bool IsRecording { get; set; } = false;
        public bool IsArchived { get; set; } = false;
    }

    /// <summary>
    /// Individual EEG sample from a single timestamp.
    /// Captured at 256 Hz (4 channels = 1024 samples/sec total).
    /// </summary>
    public class EEGSample
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid SessionId { get; set; }

        // Timestamp in UTC ticks for high-resolution timing
        public long TimestampUtcTicks { get; set; }

        // 4 channels: AF7, AF8, TP9, TP10 (in microvolts)
        public float Channel_AF7 { get; set; }
        public float Channel_AF8 { get; set; }
        public float Channel_TP9 { get; set; }
        public float Channel_TP10 { get; set; }

        // Electrode impedance (in ohms) - indicates contact quality
        public float Impedance_AF7 { get; set; }
        public float Impedance_AF8 { get; set; }
        public float Impedance_TP9 { get; set; }
        public float Impedance_TP10 { get; set; }

        // Quality flags
        public bool IsArtefact { get; set; } = false;
        public float SignalQualityPercent { get; set; } = 100f;  // 0-100%

        public DateTime TimestampUtc => new(TimestampUtcTicks, DateTimeKind.Utc);

        // Helper to get all channels as array
        public float[] GetChannels() => new[] { Channel_AF7, Channel_AF8, Channel_TP9, Channel_TP10 };
        public float[] GetImpedances() => new[] { Impedance_AF7, Impedance_AF8, Impedance_TP9, Impedance_TP10 };
    }

    /// <summary>
    /// Heart Rate sample derived from PPG (photoplethysmography).
    /// Updated at ~1 Hz (one BPM value per beat detection).
    /// </summary>
    public class HRSample
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid SessionId { get; set; }

        public long TimestampUtcTicks { get; set; }

        // Heart Rate (beats per minute)
        public float BPM { get; set; }

        // Heart Rate Variability (if available): beat-to-beat intervals in milliseconds
        public float[] BeatIntervals { get; set; }  // Optional: [interval1_ms, interval2_ms, ...]

        // Quality metrics
        public float SignalQualityPercent { get; set; } = 100f;  // 0-100%
        public bool IsValid { get; set; } = true;

        // HR Variability computed metrics (optional, computed on demand)
        public float? RMSSD { get; set; }  // Root Mean Square of Successive Differences
        public float? SDNN { get; set; }   // Standard Deviation of NN intervals

        // State classification (computed)
        public string StateLabel { get; set; }  // "calm", "elevated", "moderate"

        public DateTime TimestampUtc => new(TimestampUtcTicks, DateTimeKind.Utc);
    }

    /// <summary>
    /// Motion data (accelerometer + gyroscope) at 52 Hz.
    /// Used for artefact detection (sudden motion = noise).
    /// </summary>
    public class MotionSample
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid SessionId { get; set; }

        public long TimestampUtcTicks { get; set; }

        // Accelerometer (in g, 9.81 m/s²)
        public float AccelX { get; set; }
        public float AccelY { get; set; }
        public float AccelZ { get; set; }

        // Gyroscope (in degrees/second)
        public float GyroX { get; set; }
        public float GyroY { get; set; }
        public float GyroZ { get; set; }

        // Computed magnitude for artefact detection
        public float AccelerometerMagnitude { get; set; }
        public float GyroscopeMagnitude { get; set; }

        // Flags
        public bool IsMotionArtefact { get; set; } = false;

        public DateTime TimestampUtc => new(TimestampUtcTicks, DateTimeKind.Utc);
        public float[] GetAccel() => new[] { AccelX, AccelY, AccelZ };
        public float[] GetGyro() => new[] { GyroX, GyroY, GyroZ };
    }

    /// <summary>
    /// Per-epoch engineered features for machine learning.
    /// One row per ~1-second window of data.
    /// This is the "AI-ready" output.
    /// </summary>
    public class EpochFeatures
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid SessionId { get; set; }

        public long EpochTimestampUtcTicks { get; set; }
        public int EpochNumber { get; set; }  // 0-indexed

        // ===== EEG BAND POWER (µV²) =====
        public float DeltaPower { get; set; }    // 1-4 Hz
        public float ThetaPower { get; set; }    // 4-8 Hz
        public float AlphaPower { get; set; }    // 8-12 Hz
        public float BetaPower { get; set; }     // 12-30 Hz

        // ===== RELATIVE POWER (% of total) =====
        public float DeltaRelative { get; set; }
        public float ThetaRelative { get; set; }
        public float AlphaRelative { get; set; }
        public float BetaRelative { get; set; }

        // ===== RATIOS =====
        public float AlphaBetaRatio { get; set; }   // Alpha / Beta
        public float ThetaBetaRatio { get; set; }   // Theta / Beta (fatigue indicator)
        public float ThetaAlphaRatio { get; set; }  // Theta / Alpha

        // ===== HR & MOTION =====
        public float BPM { get; set; }
        public float BPMTrend { get; set; }  // Rate of change (BPM/sec)
        public float AccelerometerMagnitude { get; set; }

        // ===== QUALITY =====
        public float SignalQualityPercent { get; set; }  // 0-100%
        public bool IsArtefact { get; set; } = false;
        public int ArtefactCount { get; set; } = 0;  // Number of artefacts in epoch

        // ===== COMPUTED STATE =====
        public string StateLabel { get; set; }  // "calm", "focus", "elevated", "poor_signal"

        // ===== USER LABEL (for training data) =====
        public string UserLabel { get; set; }  // User-annotated label
        public string Notes { get; set; }

        public DateTime EpochTimestampUtc => new(EpochTimestampUtcTicks, DateTimeKind.Utc);

        // Helper to get feature vector as array (for ML algorithms)
        public float[] GetFeatureVector(includeMetadata: bool = false)
        {
            var features = new[]
            {
                DeltaPower, ThetaPower, AlphaPower, BetaPower,
                DeltaRelative, ThetaRelative, AlphaRelative, BetaRelative,
                AlphaBetaRatio, ThetaBetaRatio, ThetaAlphaRatio,
                BPM, BPMTrend, AccelerometerMagnitude,
                SignalQualityPercent,
                (float)(IsArtefact ? 1 : 0),
                (float)ArtefactCount
            };

            return features;
        }
    }

    /// <summary>
    /// User-defined markers or events during a session.
    /// Examples: "Distracted", "Relaxed", "Started breathing exercise", etc.
    /// </summary>
    public class Marker
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid SessionId { get; set; }

        public long TimestampUtcTicks { get; set; }

        // Event classification
        public string EventType { get; set; }  // "user_note", "state_change", "milestone", "breathing_start", etc.
        public string Label { get; set; }      // User-friendly text
        public string Description { get; set; }

        // Additional metadata (flexible)
        public Dictionary<string, object> Metadata { get; set; } = new();

        // Marker visibility
        public bool IsVisible { get; set; } = true;

        public DateTime TimestampUtc => new(TimestampUtcTicks, DateTimeKind.Utc);
    }

    /// <summary>
    /// Aggregated analytics for an entire session.
    /// Computed after session ends or on-demand.
    /// </summary>
    public class SessionAnalytics
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid SessionId { get; set; }

        // ===== DURATION =====
        public int TotalDurationSeconds { get; set; }

        // ===== EEG BAND STATISTICS =====
        public float AvgDeltaPower { get; set; }
        public float AvgThetaPower { get; set; }
        public float AvgAlphaPower { get; set; }
        public float AvgBetaPower { get; set; }

        public float MaxAlphaPower { get; set; }
        public float MinAlphaPower { get; set; }

        // Relative powers
        public float AvgDeltaRelative { get; set; }
        public float AvgThetaRelative { get; set; }
        public float AvgAlphaRelative { get; set; }
        public float AvgBetaRelative { get; set; }

        // ===== HR STATISTICS =====
        public float AvgBPM { get; set; }
        public float MinBPM { get; set; }
        public float MaxBPM { get; set; }
        public float StdDevBPM { get; set; }

        // Heart Rate Variability (if computed)
        public float AvgRMSSD { get; set; }
        public float AvgSDNN { get; set; }

        // ===== STATE TIME ALLOCATION =====
        public int CalmTimeSeconds { get; set; }
        public int FocusTimeSeconds { get; set; }
        public int ElevatedTimeSeconds { get; set; }
        public int PoorSignalTimeSeconds { get; set; }

        // ===== QUALITY METRICS =====
        public double ArtefactPercent { get; set; }
        public double AverageSignalQuality { get; set; }
        public int DropoutCount { get; set; }

        // ===== COMPUTED SCORES & TRENDS =====
        // Fatigue indicator (high theta/beta = fatigue)
        public float FatigueScore { get; set; }

        // Focus/attention indicator (high alpha/(alpha+beta) = relaxed; low = focused)
        public float FocusScore { get; set; }

        // Recovery rate (how quickly HR drops during calm)
        public float RecoveryRate { get; set; }

        // ===== TIMESTAMPS =====
        public DateTime ComputedAtUtc { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Settings/configuration for the session and app.
    /// Persisted to allow user preferences.
    /// </summary>
    public class AppSettings
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        // ===== SIGNAL PROCESSING =====
        public float BandPassLowHz { get; set; } = 1f;
        public float BandPassHighHz { get; set; } = 50f;
        public bool NotchFilter50Hz { get; set; } = true;
        public bool NotchFilter60Hz { get; set; } = false;
        public int FilterOrder { get; set; } = 4;

        // ===== EPOCH CONFIGURATION =====
        public float EpochDurationSeconds { get; set; } = 1f;
        public float EpochOverlapPercent { get; set; } = 0f;  // 0-50% overlap

        // ===== ANALYTICS =====
        public float CalmZoneMinBPM { get; set; } = 50f;
        public float CalmZoneMaxBPM { get; set; } = 70f;
        public float ArtefactThresholdPercent { get; set; } = 20f;
        public float MotionArtefactThresholdG { get; set; } = 2f;
        public float AmplitudeArtefactThresholdMicroVolts { get; set; } = 100f;

        // ===== BIOFEEDBACK =====
        public bool HeartbeatAudioEnabled { get; set; } = true;
        public string HeartbeatSoundType { get; set; } = "click";  // "click", "thump", "pulse"
        public float HeartbeatVolume { get; set; } = 0.5f;  // 0-1

        public bool SoundscapeEnabled { get; set; } = true;
        public string SelectedSoundscape { get; set; } = "forest";  // "rain", "forest", "ocean", "ambient", "white_noise", "pink_noise"
        public float SoundscapeVolume { get; set; } = 0.3f;
        public bool AdaptiveModeEnabled { get; set; } = true;

        public float BiofeedbackSensitivity { get; set; } = 5f;  // 1-10 scale
        public bool RewardTonesEnabled { get; set; } = true;

        // ===== STORAGE =====
        public string SessionsFolder { get; set; } = "C:\\Users\\MrE\\Documents\\MuseSessions";
        public int SessionRetentionDays { get; set; } = 90;
        public bool AutoBackupEnabled { get; set; } = true;

        // ===== LSL =====
        public bool LSLStreamingEnabled { get; set; } = true;

        // ===== LOGGING =====
        public string LogLevel { get; set; } = "Info";  // Info, Debug, Warning, Error
        public bool LogToFile { get; set; } = true;

        public DateTime ModifiedAtUtc { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Real-time statistics (updated during live session).
    /// Not persisted; computed on-the-fly for UI display.
    /// </summary>
    public class LiveSessionStats
    {
        public DateTime StartTime { get; set; }
        public int ElapsedSeconds => (int)(DateTime.UtcNow - StartTime).TotalSeconds;

        // Current values
        public float CurrentBPM { get; set; }
        public float[] CurrentBandPower { get; set; } = new float[4];  // Delta, Theta, Alpha, Beta
        public float CurrentSignalQuality { get; set; }

        // Aggregates
        public float AverageBPM { get; set; }
        public int CalmTimeSeconds { get; set; }
        public int FocusTimeSeconds { get; set; }
        public int ElevatedTimeSeconds { get; set; }
        public double ArtefactPercent { get; set; }

        // Current state
        public string CurrentState { get; set; }  // "calm", "focus", "elevated", "poor_signal"
        public long SampleCount { get; set; }
    }
}
