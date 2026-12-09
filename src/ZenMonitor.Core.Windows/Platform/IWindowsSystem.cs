// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using ZenMonitor.Core.Abstractions;
using ZenMonitor.Core.Windows.Models;

namespace ZenMonitor.Core.Windows.Platform;

/// <summary>
/// Abstractions for Windows-native system operations via Win32 API that need
/// to be mockable in tests.
/// </summary>
[SupportedOSPlatform("windows")]
public interface IWindowsSystem
{
    /// <summary>Gets the CPU telemetry service.</summary>
    IWindowsCpuReader Cpu { get; }
}

/// <summary>
/// Provides raw CPU telemetry values for the windows implementation of <see cref="ICpuTelemetry"/>.
/// </summary>
[SupportedOSPlatform("windows")]
public interface IWindowsCpuReader
{
    /// <summary>Returns the CPU processor model name.</summary>
    string GetProcessorName();

    /// <summary>Returns the number of logical processors.</summary>
    int GetProcessorCount();

    /// <summary>Returns the cpu processor frequency in MHz.</summary>
    int GetCpuFrequencyMHz();

    /// <summary>
    /// Returns the current total system idle/kernel/user tick counts.
    /// Kernel includes idle — subtract idle to get actual kernel time.
    /// </summary>
    CpuTimeTicks GetSystemTimes();

    /// <summary>
    /// Returns per-core idle/kernel/user tick counts for each logical processor.
    /// Kernel includes idle — subtract idle to get actual kernel time.
    /// </summary>
    CpuTimeTicks[] GetPerCoreTimes();

    /// <summary>Returns the current CPU temperature in degrees Celsius.</summary>
    int GetTemperature();

    /// <summary>Returns the current CPU package power draw in watts.</summary>
    double GetPowerDraw();
}
