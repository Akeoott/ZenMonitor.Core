// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using Microsoft.Extensions.Logging;

using ZenMonitor.Core.Abstractions;
using ZenMonitor.Core.Models.Telemetry;

namespace ZenMonitor.Core.Windows.Services.Telemetry;

/// <summary>
/// Windows implementation of <see cref="IMemoryTelemetry"/>
/// </summary>
[SupportedOSPlatform("windows")]
public class MemoryTelemetry(ILogger<MemoryTelemetry> logger) : IMemoryTelemetry
{
    private MemorySnapshot _snapshot = new(0, 0, 0, 0, 0, 0, 0);

    /// <inheritdoc />
    public void Update() => _snapshot = FetchMemoryInfo();

    /// <inheritdoc />
    public MemorySnapshot GetSnapshot() => _snapshot;

    private MemorySnapshot FetchMemoryInfo()
    {
        try
        {
            logger.LogTrace("Fetching all Memory info...");
            throw new NotImplementedException();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to fetch Memory info");
            return new MemorySnapshot(0, 0, 0, 0, 0, 0, 0);
        }
    }
}
