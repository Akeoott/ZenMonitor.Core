// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using Microsoft.Extensions.Logging;

using ZenMonitor.Core.Abstractions;
using ZenMonitor.Core.Models.Telemetry;

namespace ZenMonitor.Core.Windows.Services.Telemetry;

/// <summary>
/// Windows implementation of <see cref="IGpuTelemetry"/> for NVIDIA GPUs.
/// </summary>
[SupportedOSPlatform("windows")]
public class NvidiaGpuTelemetry(ILogger<NvidiaGpuTelemetry> logger) : IGpuTelemetry
{
    private GpuSnapshot _snapshot = new("", 0, 0, 0.0, 0.0, 0, "", 0.0);

    /// <inheritdoc />
    public void Update() => _snapshot = FetchGpuInfo();

    /// <inheritdoc />
    public GpuSnapshot GetSnapshot() => _snapshot;

    private GpuSnapshot FetchGpuInfo()
    {
        try
        {
            logger.LogTrace("Fetching all Gpu info...");
            throw new NotImplementedException();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to fetch Gpu info");
            return new GpuSnapshot("", 0, 0, 0, 0, 0, "", 0);
        }
    }
}
