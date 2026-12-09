// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using Microsoft.Extensions.Logging;

using ZenMonitor.Core.Abstractions;
using ZenMonitor.Core.Models.Telemetry;

namespace ZenMonitor.Core.Windows.Services.Telemetry;

/// <summary>
/// Windows implementation of <see cref="INetworkTelemetry"/> that gets all network related telemetry.
/// </summary>
[SupportedOSPlatform("windows")]
public class NetworkTelemetry(ILogger<NetworkTelemetry> logger) : INetworkTelemetry
{
    private NetworkSnapshot _snapshot = new(0, 0, []);

    /// <inheritdoc />
    public void Update() => _snapshot = FetchNetworkInfo();

    /// <inheritdoc />
    public NetworkSnapshot GetSnapshot() => _snapshot;

    private NetworkSnapshot FetchNetworkInfo()
    {
        logger.LogTrace("Fetching all Network info...");
        logger.LogInformation("Network has not been implemented yet for windows.");

        return new NetworkSnapshot(0, 0, []);
    }
}
