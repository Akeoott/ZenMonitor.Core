// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using Microsoft.Extensions.Logging;

using ZenMonitor.Core.Abstractions;
using ZenMonitor.Core.Models.Telemetry;

namespace ZenMonitor.Core.Windows.Services.Telemetry;

/// <summary>
/// Windows implementation of <see cref="IProcessTelemetry"/> that provides process
/// monitoring capabilities. Currently, returns an empty snapshot as the
/// implementation is pending.
/// </summary>
[SupportedOSPlatform("windows")]
public class ProcessTelemetry(ILogger<ProcessTelemetry> logger) : IProcessTelemetry
{
    private ProcessSnapshot _snapshot = new(0, []);

    /// <inheritdoc />
    public void Update() => _snapshot = FetchProcessInfo();

    /// <inheritdoc />
    public ProcessSnapshot GetSnapshot() => _snapshot;

    private ProcessSnapshot FetchProcessInfo()
    {
        logger.LogWarning("IProcessTelemetry not implemented yet. Returning empty snapshot.");
        return new ProcessSnapshot(0, []);
    }
}
