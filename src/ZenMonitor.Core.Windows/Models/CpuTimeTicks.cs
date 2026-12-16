// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

namespace ZenMonitor.Core.Windows.Models;

// Used internally.

/// <summary>
/// Represents a snapshot of processor time counters from the system.
/// </summary>
/// <param name="IdleTime">Total idle time in system ticks.</param>
/// <param name="KernelTime">Total kernel time in system ticks (includes idle time).</param>
/// <param name="UserTime">Total user time in system ticks.</param>
[SupportedOSPlatform("windows")]
public sealed record CpuTimeTicks(long IdleTime, long KernelTime, long UserTime);
