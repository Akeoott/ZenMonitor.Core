// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using Microsoft.Extensions.Logging;

using ZenMonitor.Core.Abstractions;
using ZenMonitor.Core.Models.Telemetry;
using ZenMonitor.Core.Services;

namespace ZenMonitor.Core.Windows.Services.Telemetry;

/// <summary>
/// Windows implementation of <see cref="IMemoryTelemetry"/>
/// </summary>
[SupportedOSPlatform("windows")]
public class MemoryTelemetry(ILogger<MemoryTelemetry> logger)
    : TelemetrySource<MemorySnapshot>(MemorySnapshot.Empty), IMemoryTelemetry
{
    /// <inheritdoc />
    protected override MemorySnapshot FetchSnapshot()
    {
        try
        {
            logger.LogTrace("Fetching all Memory info...");
            throw new NotImplementedException();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to fetch Memory info");
            return MemorySnapshot.Empty;
        }
    }
}
