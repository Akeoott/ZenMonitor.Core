// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using Microsoft.Extensions.Logging;

using ZenMonitor.Core.Abstractions;
using ZenMonitor.Core.Models.Telemetry;

namespace ZenMonitor.Core.Windows.Services.Telemetry;

/// <summary>
/// Windows implementation of <see cref="ISystemTelemetry"/>
/// </summary>
[SupportedOSPlatform("windows")]
public class SystemTelemetry(ILogger<SystemTelemetry> logger) : ISystemTelemetry
{
    private SystemSnapshot _snapshot = new(
        "", "", 0, 0, 0);

    /// <inheritdoc />
    public void Update() => _snapshot = FetchSystemInfo();

    /// <inheritdoc />
    public SystemSnapshot GetSnapshot() => _snapshot;

    private SystemSnapshot FetchSystemInfo()
    {
        try
        {
            logger.LogTrace("Fetching all System info...");
            throw new NotImplementedException();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to fetch System info");
            return new SystemSnapshot("Error", "Error", 0, 0, 0);
        }
    }
}
