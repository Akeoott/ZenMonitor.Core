// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

namespace ZenMonitor.Core.Models.Telemetry;

/// <summary>
/// A snapshot of all GPU metrics collected at a single point in time.
/// </summary>
/// <param name="Name">GPU model name.</param>
/// <param name="Usage">GPU core utilization percentage (0-100).</param>
/// <param name="UsageMemory">GPU memory utilization percentage (0-100).</param>
/// <param name="MemoryUsed">GPU memory used in megabytes.</param>
/// <param name="MemoryTotal">Total GPU memory in megabytes.</param>
/// <param name="Temperature">GPU temperature in degrees Celsius.</param>
/// <param name="PowerState">GPU power state (e.g. P0, P2, P8).</param>
/// <param name="PowerDraw">Current GPU power draw in watts.</param>
public sealed record GpuSnapshot(
    string Name,
    int Usage,
    int UsageMemory,
    double MemoryUsed,
    double MemoryTotal,
    int Temperature,
    string PowerState,
    double PowerDraw
)
{
    /// <summary>Gets an empty GPU snapshot with default values.</summary>
    public static GpuSnapshot Empty { get; } = new("", 0, 0, 0.0, 0.0, 0, "", 0.0);
}
