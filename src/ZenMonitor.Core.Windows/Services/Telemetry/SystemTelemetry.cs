// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using Microsoft.Extensions.Logging;

using ZenMonitor.Core.Abstractions;
using ZenMonitor.Core.Models.Telemetry;
using ZenMonitor.Core.Services;

namespace ZenMonitor.Core.Windows.Services.Telemetry;

/// <summary>
/// Windows implementation of <see cref="ISystemTelemetry"/>
/// </summary>
[SupportedOSPlatform("windows")]
public class SystemTelemetry(ILogger<SystemTelemetry> logger)
    : TelemetrySource<SystemSnapshot>(SystemSnapshot.Empty), ISystemTelemetry
{
    /// <inheritdoc />
    protected override SystemSnapshot FetchSnapshot()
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
