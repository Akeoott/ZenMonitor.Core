// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using ZenMonitor.Core.Models.Telemetry;

namespace ZenMonitor.Core.Abstractions.Telemetry;

/// <summary>
/// Provides process monitoring capabilities, including enumeration of
/// running processes and their resource usage.
/// </summary>
public interface IProcessTel
{
    /// <summary>Updates the internal process snapshot with the latest data from the system.</summary>
    void Update();

    /// <summary>
    /// Get the entire snapshot record of <see cref="IProcessTel"/>
    /// </summary>
    /// <returns><see cref="ProcessInfoSnapshot"/> and all its underlying data</returns>
    ProcessInfoSnapshot GetSnapshot();

    /// <summary>Returns the total number of processes detected during the last update.</summary>
    int GetTotalProcesses();

    /// <summary>Returns an array of <see cref="ProcessDetail"/> records representing the current process snapshot.</summary>
    ProcessDetail[] GetProcesses();
}
