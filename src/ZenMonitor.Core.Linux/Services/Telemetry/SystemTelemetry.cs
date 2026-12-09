// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using System.IO.Abstractions;

using Microsoft.Extensions.Logging;

using ZenMonitor.Core.Abstractions;
using ZenMonitor.Core.Models.Telemetry;

namespace ZenMonitor.Core.Linux.Services.Telemetry;

/// <summary>
/// Linux implementation of <see cref="ISystemTelemetry"/> that reads system information
/// from <c>/proc/sys</c>, <c>/proc/uptime</c>, and <c>/proc/loadavg</c>.
/// </summary>
[SupportedOSPlatform("linux")]
public class SystemTelemetry(ILogger<SystemTelemetry> logger, IFileSystem fileSystem) : ISystemTelemetry
{
    private SystemSnapshot _snapshot = new("", "", 0, 0, 0);

    /// <inheritdoc />
    public void Update() => _snapshot = FetchSystemInfo();

    /// <inheritdoc />
    public SystemSnapshot GetSnapshot() => _snapshot;

    private SystemSnapshot FetchSystemInfo()
    {
        try
        {
            logger.LogTrace("Fetching all System info...");

            var kernel = fileSystem.File.ReadAllText("/proc/sys/kernel/osrelease").Trim();
            var hostname = fileSystem.File.ReadAllText("/proc/sys/kernel/hostname").Trim();

            var uptimeParts = fileSystem.File.ReadAllText("/proc/uptime").Trim().Split(' ');
            var uptime = double.Parse(uptimeParts[0]);

            var loadParts = fileSystem.File.ReadAllText("/proc/loadavg").Trim().Split(' ');

            var tasks = loadParts[3].Split('/');
            var running = int.Parse(tasks[0]);
            var total = int.Parse(tasks[1]);

            return new SystemSnapshot(
                kernel, hostname, uptime,
                running, total);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to fetch System info");
            return new SystemSnapshot("Error", "Error", 0, 0, 0);
        }
    }
}
