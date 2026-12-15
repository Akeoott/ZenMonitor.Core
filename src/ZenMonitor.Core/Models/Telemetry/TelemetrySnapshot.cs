// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

namespace ZenMonitor.Core.Models.Telemetry;

/// <summary>
/// A snapshot of every telemetry service collected at a single point in time.
/// </summary>
public sealed record TelemetrySnapshot(
    CpuSnapshot Cpu,
    DriveSnapshot Drive,
    GpuSnapshot Gpu,
    MemorySnapshot Memory,
    NetworkSnapshot Network,
    ProcessSnapshot Process,
    SystemSnapshot System
)
{
    /// <summary>Gets an empty combined telemetry snapshot.</summary>
    public static TelemetrySnapshot Empty { get; } = new(
        CpuSnapshot.Empty,
        DriveSnapshot.Empty,
        GpuSnapshot.Empty,
        MemorySnapshot.Empty,
        NetworkSnapshot.Empty,
        ProcessSnapshot.Empty,
        SystemSnapshot.Empty
    );
}
