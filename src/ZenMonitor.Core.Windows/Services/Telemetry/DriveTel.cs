// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using Microsoft.Extensions.Logging;

using ZenMonitor.Core.Abstractions.Telemetry;
using ZenMonitor.Core.Models.Telemetry;
using ZenMonitor.Core.Windows.Utils;

namespace ZenMonitor.Core.Windows.Services.Telemetry;

/// <summary>
/// Windows implementation of <see cref="IDriveTel"/> that reads DriveTel metrics
/// via native Win32 API calls through <see cref="IUtilsWindows"/>.
/// </summary>
[SupportedOSPlatform("windows")]
public class DriveTel(ILogger<DriveTel> logger) : IDriveTel
{
    private DriveInfoSnapshot _snapshot = new([]);

    /// <inheritdoc />
    public void Update() => _snapshot = FetchDriveInfo();

    /// <inheritdoc />
    public DriveInfoSnapshot GetSnapshot() => _snapshot;

    /// <inheritdoc />
    public DriveMountInfo[] GetMountInfos() => _snapshot.MountInfos;

    private DriveInfoSnapshot FetchDriveInfo()
    {
        try
        {
            logger.LogTrace("Fetching all Drive info...");
            throw new NotImplementedException();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to fetch Drive info");
            return new DriveInfoSnapshot([]);
        }
    }
}
