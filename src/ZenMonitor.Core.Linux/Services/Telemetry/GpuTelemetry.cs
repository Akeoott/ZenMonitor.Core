// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using System.Linq;

using Microsoft.Extensions.Logging;

using ZenMonitor.Core.Abstractions;
using ZenMonitor.Core.Linux.Platform;
using ZenMonitor.Core.Models;
using ZenMonitor.Core.Models.Telemetry;
using ZenMonitor.Core.Services;

namespace ZenMonitor.Core.Linux.Services.Telemetry;

/// <summary>
/// Linux implementation of <see cref="IGpuTelemetry"/>.
/// Dispatches to vendor-specific readers based on the detected GPU vendor.
/// Currently only NVIDIA GPUs are supported, via the <c>nvidia-smi</c> CLI tool.
/// </summary>
[SupportedOSPlatform("linux")]
public class GpuTelemetry(ILogger<GpuTelemetry> logger, ILinuxSystem utils)
    : TelemetrySource<GpuSnapshot>(GpuSnapshot.Empty), IGpuTelemetry
{
    /// <inheritdoc />
    protected override GpuSnapshot FetchSnapshot()
    {
        var vendor = VendorDetection.Vendors.Gpu;
        if (vendor == Vendor.Nvidia)
            return GetNvidia();

        logger.LogWarning("GPU vendor {Vendor} is not supported on Linux.", vendor);
        return GpuSnapshot.Empty;
    }

    private GpuSnapshot GetNvidia()
    {
        logger.LogTrace("Fetching all Gpu info (Nvidia)...");

        try
        {
            const string nvidia = "nvidia-smi";
            const string nvidiaQuery = "--query-gpu=name,utilization.gpu,utilization.memory,memory.used,memory.total,temperature.gpu,pstate,power.draw";
            const string nvidiaFormat = "--format=csv,noheader,nounits";

            var result = utils.RunProcess(nvidia, nvidiaQuery, nvidiaFormat);

            var csv = result.ExitCode != 0
                ? throw new InvalidOperationException($"nvidia-smi error code {result.ExitCode}: {result.StandardError}")
                : result.StandardOutput.Trim();

            string[] parts = [.. csv.Split(',').Select(p => p.Trim())];

            return new GpuSnapshot(
                parts[0],
                int.TryParse(parts[1], out var usageGpu) ? usageGpu : 0,
                int.TryParse(parts[2], out var usageMemory) ? usageMemory : 0,
                double.TryParse(parts[3], out var memoryUsed) ? memoryUsed : 0.0,
                double.TryParse(parts[4], out var memoryTotal) ? memoryTotal : 0.0,
                int.TryParse(parts[5], out var temperatureGpu) ? temperatureGpu : 0,
                parts[6],
                double.TryParse(parts[7], out var powerDraw) ? powerDraw : 0.0);
        }
        catch (InvalidOperationException ex)
        {
            logger.LogError(ex, "nvidia-smi returned an error");
            return GpuSnapshot.Empty;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to fetch GPU info");
            return GpuSnapshot.Empty;
        }
    }
}
