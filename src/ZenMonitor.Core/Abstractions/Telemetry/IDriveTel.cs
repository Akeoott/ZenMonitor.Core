// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using ZenMonitor.Core.Models.Telemetry;

namespace ZenMonitor.Core.Abstractions.Telemetry;

/// <summary>
/// Provides storage device monitoring, including mount points,
/// capacity, and disk I/O usage.
/// </summary>
public interface IDriveTel
{
    /// <summary>Updates all cached drive metrics by reading from system files.</summary>
    void Update();

    /// <summary>
    /// Get the entire snapshot record of <see cref="IDriveTel"/>
    /// </summary>
    /// <returns><see cref="DriveInfoSnapshot"/> and all its underlying data</returns>
    DriveInfoSnapshot GetSnapshot();

    /// <summary>Returns information about all mounted filesystems.</summary>
    DriveMountInfo[] GetMountInfos();
}
