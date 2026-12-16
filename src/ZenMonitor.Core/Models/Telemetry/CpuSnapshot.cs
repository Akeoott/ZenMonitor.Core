// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using System.Collections.Immutable;

namespace ZenMonitor.Core.Models.Telemetry;

/// <summary>
/// Represents the measured clock speed of a single CPU core.
/// </summary>
/// <param name="Index">Zero-based core index.</param>
/// <param name="Speed">Core frequency in MHz.</param>
public sealed record CpuCoreSpeed(int Index, double Speed);

/// <summary>
/// Represents the CPU usage percentage of a single core.
/// </summary>
/// <param name="Index">Zero-based core index.</param>
/// <param name="Usage">Core usage percentage (0-100).</param>
public sealed record CpuCoreUsage(int Index, double Usage);

/// <summary>
/// Represents the temperature reading of a single CPU core.
/// </summary>
/// <param name="Index">Zero-based core index (or CCD index on AMD).</param>
/// <param name="Temperature">Core temperature in degrees Celsius.</param>
public sealed record CpuCoreTemperature(int Index, int Temperature);

/// <summary>
/// A snapshot of all CPU metrics collected at a single point in time.
/// </summary>
/// <param name="Name">CPU model name string.</param>
/// <param name="Speed">Overall CPU frequency in MHz.</param>
/// <param name="Usage">Overall CPU usage percentage.</param>
/// <param name="Temperature">Overall CPU temperature in degrees Celsius.</param>
/// <param name="PowerDraw">Current CPU package power draw in watts.</param>
/// <param name="CoreSpeeds">Per-core frequency measurements.</param>
/// <param name="CoreUsages">Per-core usage percentages.</param>
/// <param name="CoreTemperatures">Per-core or per-CCD temperature readings.</param>
public sealed record CpuSnapshot(
    string Name,
    double Speed,
    int Usage,
    int Temperature,
    double PowerDraw,
    ImmutableArray<CpuCoreSpeed> CoreSpeeds,
    ImmutableArray<CpuCoreUsage> CoreUsages,
    ImmutableArray<CpuCoreTemperature> CoreTemperatures
)
{
    /// <summary>Gets an empty CPU snapshot with default values.</summary>
    public static CpuSnapshot Empty { get; } = new("", 0, 0, 0, 0, [], [], []);
}
