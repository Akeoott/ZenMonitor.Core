// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using Microsoft.Extensions.Logging;

using ZenMonitor.Core.Abstractions;
using ZenMonitor.Core.Models;
using ZenMonitor.Core.Models.Telemetry;
using ZenMonitor.Core.Services;

namespace ZenMonitor.Core.Windows.Services.Telemetry;

/// <summary>
/// Windows implementation of <see cref="IGpuTelemetry"/>.
/// Dispatches to vendor-specific readers based on the detected GPU vendor.
/// Currently no GPU telemetry is implemented on Windows, so an empty snapshot is returned.
/// </summary>
[SupportedOSPlatform("windows")]
public class GpuTelemetry(ILogger<GpuTelemetry> logger)
    : TelemetrySource<GpuSnapshot>(GpuSnapshot.Empty), IGpuTelemetry
{
    /// <inheritdoc />
    protected override GpuSnapshot FetchSnapshot()
    {
        var vendor = VendorDetection.Vendors.Gpu;
        if (vendor == Vendor.Nvidia)
        {
            return GetNvidia();
        }
        else
        {
            logger.LogWarning("GPU vendor {Vendor} is not supported on Windows.", vendor);
            return GpuSnapshot.Empty;
        }
    }

    private GpuSnapshot GetNvidia()
    {
        logger.LogWarning("NVIDIA GPU telemetry is not yet implemented on Windows.");
        return GpuSnapshot.Empty;
    }
}
