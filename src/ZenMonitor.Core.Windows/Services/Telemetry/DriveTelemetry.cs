// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using Microsoft.Extensions.Logging;

using ZenMonitor.Core.Abstractions;
using ZenMonitor.Core.Models.Telemetry;
using ZenMonitor.Core.Windows.Platform;

namespace ZenMonitor.Core.Windows.Services.Telemetry;

/// <summary>
/// Windows implementation of <see cref="IDriveTelemetry"/> that reads DriveTelemetry metrics
/// via native Win32 API calls through <see cref="IWindowsSystem"/>.
/// </summary>
[SupportedOSPlatform("windows")]
public class DriveTelemetry(ILogger<DriveTelemetry> logger) : IDriveTelemetry
{
    private DriveSnapshot _snapshot = new([]);

    /// <inheritdoc />
    public void Update() => _snapshot = FetchDriveInfo();

    /// <inheritdoc />
    public DriveSnapshot GetSnapshot() => _snapshot;

    private DriveSnapshot FetchDriveInfo()
    {
        try
        {
            logger.LogTrace("Fetching all Drive info...");
            throw new NotImplementedException();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to fetch Drive info");
            return new DriveSnapshot([]);
        }
    }
}
