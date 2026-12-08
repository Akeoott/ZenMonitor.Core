// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using System.Linq;

using Microsoft.Extensions.Logging;

using ZenMonitor.Core.Abstractions.Telemetry;
using ZenMonitor.Core.Linux.Utils;
using ZenMonitor.Core.Models.Telemetry;

namespace ZenMonitor.Core.Linux.Services.Telemetry;

/// <summary>
/// Linux implementation of <see cref="IGpuTel"/> for NVIDIA GPUs.
/// Reads metrics via the <c>nvidia-smi</c> CLI tool.
/// </summary>
[SupportedOSPlatform("linux")]
public class GpuTelNvidia(ILogger<GpuTelNvidia> logger, IUtilsLinux utils) : IGpuTel
{
    private GpuInfoSnapshot _snapshot = new("", 0, 0, 0.0, 0.0, 0, "", 0.0);

    /// <inheritdoc />
    public void Update() => _snapshot = FetchGpuInfo();

    /// <inheritdoc />
    public GpuInfoSnapshot GetSnapshot() => _snapshot;

    /// <inheritdoc />
    public string GetGpuName() => _snapshot.GpuName;

    /// <inheritdoc />
    public int GetUsageGpu() => _snapshot.UsageGpu;

    /// <inheritdoc />
    public int GetUsageMemory() => _snapshot.UsageMemory;

    /// <inheritdoc />
    public double GetMemoryUsed() => _snapshot.MemoryUsed;

    /// <inheritdoc />
    public double GetMemoryTotal() => _snapshot.MemoryTotal;

    /// <inheritdoc />
    public int GetTemperatureGpu() => _snapshot.TemperatureGpu;

    /// <inheritdoc />
    public string GetPowerState() => _snapshot.PowerState;

    /// <inheritdoc />
    public double GetPowerDraw() => _snapshot.PowerDraw;

    private GpuInfoSnapshot FetchGpuInfo()
    {
        logger.LogTrace("Fetching all GpuNvidia info...");

        try
        {
            const string nvidia = "nvidia-smi";
            const string nvidiaQuery = "--query-gpu=name,utilization.gpu,utilization.memory,memory.used,memory.total,temperature.gpu,pstate,power.draw";
            const string nvidiaFormat = "--format=csv,noheader,nounits";

            var result = utils.RunProcess(nvidia, nvidiaQuery, nvidiaFormat);

            var cvs = result.ExitCode != 0
                ? throw new InvalidOperationException($"nvidia-smi error code {result.ExitCode}: {result.StandardError}")
                : result.StandardOutput.Trim();

            string[] part = [.. cvs.Split(',').Select(p => p.Trim())];

            return new GpuInfoSnapshot(
                part[0],
                int.TryParse(part[1], out var usageGpu) ? usageGpu : 0,
                int.TryParse(part[2], out var usageMemory) ? usageMemory : 0,
                double.TryParse(part[3], out var memoryUsed) ? memoryUsed : 0.0,
                double.TryParse(part[4], out var memoryTotal) ? memoryTotal : 0.0,
                int.TryParse(part[5], out var temperatureGpu) ? temperatureGpu : 0,
                part[6],
                double.TryParse(part[7], out var powerDraw) ? powerDraw : 0.0);
        }
        catch (InvalidOperationException ex)
        {
            logger.LogError(ex, "{ExMessage}", ex.Message);
            return new GpuInfoSnapshot("", 0, 0, 0.0, 0.0, 0, "", 0.0);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "FetchGpuInfo failed unexpectedly.");
            return new GpuInfoSnapshot("", 0, 0, 0.0, 0.0, 0, "", 0.0);
        }
    }
}
