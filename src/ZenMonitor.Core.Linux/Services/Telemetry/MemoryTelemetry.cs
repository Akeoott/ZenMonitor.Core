// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using System.Collections.Generic;
using System.IO.Abstractions;
using System.Linq;

using Microsoft.Extensions.Logging;

using ZenMonitor.Core.Abstractions;
using ZenMonitor.Core.Models.Telemetry;

namespace ZenMonitor.Core.Linux.Services.Telemetry;

/// <summary>
/// Linux implementation of <see cref="IMemoryTelemetry"/> that reads memory metrics
/// from <c>/proc/meminfo</c>.
/// </summary>
[SupportedOSPlatform("linux")]
public class MemoryTelemetry(ILogger<MemoryTelemetry> logger, IFileSystem fileSystem) : IMemoryTelemetry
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

            var values = new Dictionary<string, double>(StringComparer.Ordinal);
            const double kbToGib = 1.0 / 1_048_576;

            foreach (var line in fileSystem.File.ReadLines("/proc/meminfo"))
            {
                var colon = line.IndexOf(':');
                if (colon < 0) continue;

                var key = line[..colon].Trim();
                if (key != "MemTotal" && key != "MemFree" && key != "MemAvailable" &&
                    key != "Cached" && key != "SwapTotal" && key != "SwapFree")
                {
                    continue;
                }

                var valuePart = line[(colon + 1)..].Trim();
                var space = valuePart.IndexOf(' ');
                var numberStr = space >= 0 ? valuePart[..space] : valuePart;

                if (double.TryParse(numberStr, out var kb))
                {
                    values[key] = Math.Round(kb * kbToGib, 2);
                }
                else
                {
                    throw new FormatException($"Could not parse '{key}' value '{numberStr}'");
                }
            }

            string[] required = ["MemTotal", "MemFree", "MemAvailable", "Cached", "SwapTotal", "SwapFree"];

            var missing = required.Where(k => !values.ContainsKey(k)).ToList();
            if (missing.Count > 0)
                throw new KeyNotFoundException(
                    $"Could not find the following keys in /proc/meminfo: {string.Join(", ", missing)}");

            return new MemorySnapshot(
                Total: values["MemTotal"],
                Free: values["MemFree"],
                Available: values["MemAvailable"],
                Used: Math.Round(values["MemTotal"] - values["MemAvailable"], 2),
                Cached: values["Cached"],
                SwapTotal: values["SwapTotal"],
                SwapFree: values["SwapFree"]);
        }
        catch (KeyNotFoundException ex)
        {
            logger.LogError(ex, "Fetched memory info is missing keys");
            return new MemorySnapshot(0, 0, 0, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to fetch memory info");
            return new MemorySnapshot(0, 0, 0, 0, 0, 0, 0);
        }
    }
}
