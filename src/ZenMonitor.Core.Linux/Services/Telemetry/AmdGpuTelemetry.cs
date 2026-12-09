// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using Microsoft.Extensions.Logging;

using ZenMonitor.Core.Abstractions;
using ZenMonitor.Core.Models.Telemetry;

namespace ZenMonitor.Core.Linux.Services.Telemetry;

/// <summary>
/// Linux implementation of <see cref="IGpuTelemetry"/> for AMD GPUs.
/// Currently not implemented — returns default zeros.
/// </summary>
[SupportedOSPlatform("linux")]
public class AmdGpuTelemetry(ILogger<AmdGpuTelemetry> logger) : IGpuTelemetry
{
    private GpuSnapshot _snapshot = new("", 0, 0, 0.0, 0.0, 0, "", 0.0);

    /// <inheritdoc />
    public void Update() => _snapshot = FetchGpuInfo();

    /// <inheritdoc />
    public GpuSnapshot GetSnapshot() => _snapshot;

    /// <summary>
    /// AMD GPU implementation is pending. Currently returns a zeroed snapshot.
    /// TODO: Implement reading metrics from /sys/class/drm/card*/device/hwmon.
    /// </summary>
    private GpuSnapshot FetchGpuInfo()
    {
        logger.LogTrace("Fetching all GpuAmd info...");
        logger.LogWarning("AMD GPUs are currently not supported!");

        return new GpuSnapshot(
            "", 0, 0, 0.0, 0.0, 0, "", 0.0);
    }
}
