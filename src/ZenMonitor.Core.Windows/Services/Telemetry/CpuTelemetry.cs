// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using System.Collections.Immutable;
using System.Linq;

using Microsoft.Extensions.Logging;

using ZenMonitor.Core.Abstractions;
using ZenMonitor.Core.Models.Telemetry;
using ZenMonitor.Core.Services;
using ZenMonitor.Core.Windows.Models;
using ZenMonitor.Core.Windows.Platform;

namespace ZenMonitor.Core.Windows.Services.Telemetry;

/// <summary>
/// Windows implementation of <see cref="ICpuTelemetry"/> that reads CPU metrics
/// via native Win32 API calls through <see cref="IWindowsSystem"/>.
/// </summary>
[SupportedOSPlatform("windows")]
public class CpuTelemetry(ILogger<CpuTelemetry> logger, IWindowsSystem utils)
    : TelemetrySource<CpuSnapshot>(CpuSnapshot.Empty), ICpuTelemetry
{
    private CpuTimeTicks _previousTotalTicks = new(0, 0, 0);
    private CpuTimeTicks[] _previousCoreTicks = [];
    private bool _firstRead = true;

    /// <inheritdoc />
    protected override CpuSnapshot FetchSnapshot()
    {
        try
        {
            logger.LogTrace("Fetching all CPU info...");

            var (cpuName, coreSpeeds) = ReadCpuInfo();
            var (totalUsage, coreUsages) = ReadCpuUsages();
            var coreCount = coreSpeeds.Length;
            var (overallTemp, coreTemps) = ReadCpuTemps(coreCount);
            var powerDraw = ReadPowerDraw();

            var overallSpeed = coreSpeeds.Length > 0
                ? Math.Round(coreSpeeds.Average(s => s.Speed), 3)
                : 0;

            return new CpuSnapshot(
                cpuName,
                overallSpeed,
                totalUsage,
                overallTemp,
                powerDraw,
                coreSpeeds,
                coreUsages,
                coreTemps
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to fetch CPU info");
            return CpuSnapshot.Empty;
        }
    }

    #region CpuInfo
    private (string cpuName, ImmutableArray<CpuCoreSpeed> coreSpeeds) ReadCpuInfo()
    {
        var cpuName = utils.Cpu.GetProcessorName();
        var coreCount = utils.Cpu.GetProcessorCount();
        var baseMhz = utils.Cpu.GetCpuFrequencyMHz();

        var speeds = new CpuCoreSpeed[coreCount];
        for (var i = 0; i < coreCount; i++)
            speeds[i] = new CpuCoreSpeed(i, baseMhz);

        return (cpuName, ImmutableArray.Create(speeds));
    }
    #endregion

    #region CpuUsages
    private (int totalUsage, ImmutableArray<CpuCoreUsage> coreUsages) ReadCpuUsages()
    {
        var currentTotal = utils.Cpu.GetSystemTimes();
        var currentCore = utils.Cpu.GetPerCoreTimes();

        var totalUsage = 0;
        ImmutableArray<CpuCoreUsage> coreUsages;

        if (_firstRead)
        {
            _previousTotalTicks = currentTotal;
            _previousCoreTicks = currentCore;
            _firstRead = false;

            coreUsages = [.. currentCore.Select((_, i) => new CpuCoreUsage(i, 0))];
        }
        else
        {
            totalUsage = (int)Math.Round(ComputeUsage(currentTotal, _previousTotalTicks));

            var minLen = Math.Min(currentCore.Length, _previousCoreTicks.Length);
            var coreUsageArray = new CpuCoreUsage[currentCore.Length];

            for (var i = 0; i < currentCore.Length; i++)
            {
                var usage = i < minLen
                    ? ComputeUsage(currentCore[i], _previousCoreTicks[i])
                    : 0;
                coreUsageArray[i] = new CpuCoreUsage(i, (int)Math.Round(usage));
            }

            coreUsages = ImmutableArray.Create(coreUsageArray);

            _previousTotalTicks = currentTotal;
            _previousCoreTicks = currentCore;
        }

        return (totalUsage, coreUsages);
    }

    /// <summary>
    /// Computes CPU usage percentage from a delta between two tick snapshots.
    /// Total = kernel + user, idle = idle.
    /// usage = (total_delta - idle_delta) / total_delta * 100
    /// </summary>
    private static double ComputeUsage(CpuTimeTicks curr, CpuTimeTicks prev)
    {
        var totalCurr = curr.KernelTime + curr.UserTime;
        var totalPrev = prev.KernelTime + prev.UserTime;
        var diffTotal = totalCurr - totalPrev;

        if (diffTotal <= 0) return 0;

        var diffIdle = curr.IdleTime - prev.IdleTime;
        return (double)(diffTotal - diffIdle) / diffTotal * 100.0;
    }
    #endregion

    #region CpuTemps
    private (int overallTemp, ImmutableArray<CpuCoreTemperature> coreTemps) ReadCpuTemps(int coreCount)
    {
        var overall = utils.Cpu.GetTemperature(); // Windows only provides overall temp.

        var coreTemps = new CpuCoreTemperature[coreCount];
        for (var i = 0; i < coreCount; i++)
            coreTemps[i] = new CpuCoreTemperature(i, overall);

        return (overall, ImmutableArray.Create(coreTemps));
    }
    #endregion

    #region PowerDraw
    private double ReadPowerDraw()
    {
        try
        {
            return utils.Cpu.GetPowerDraw();
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to read CPU power draw");
            return 0.0;
        }
    }
    #endregion
}
