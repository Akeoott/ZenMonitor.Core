// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

namespace ZenMonitor.Core.Models.Telemetry;

/// <summary>
/// A snapshot of system-level information collected at a single point in time.
/// </summary>
/// <param name="KernelVersion">Operating system kernel version string.</param>
/// <param name="Hostname">System hostname.</param>
/// <param name="UptimeSeconds">System uptime in seconds.</param>
/// <param name="RunningTasks">Number of currently running tasks/processes.</param>
/// <param name="TotalTasks">Total number of tasks/processes on the system.</param>
public sealed record SystemSnapshot(
    string KernelVersion,
    string Hostname,
    double UptimeSeconds,
    int RunningTasks,
    int TotalTasks
)
{
    /// <summary>Gets an empty system snapshot with default values.</summary>
    public static SystemSnapshot Empty { get; } = new("", "", 0, 0, 0);
}
