// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using ZenMonitor.Core.Models.Telemetry;

namespace ZenMonitor.Core.Abstractions.Telemetry;

/// <summary>
/// Placeholder interface for network monitoring.
/// Implementation is pending and currently returns empty stubs.
/// </summary>
public interface INetworkTel
{
    /// <summary>Updates all cached network metrics.</summary>
    void Update();

    /// <summary>
    /// Get the entire snapshot record of <see cref="INetworkTel"/>
    /// </summary>
    /// <returns><see cref="NetworkInfoSnapshot"/> and all its underlying data</returns>
    NetworkInfoSnapshot GetSnapshot();

    /// <summary>Returns the current total download speed in bytes per second.</summary>
    long GetDownloadSpeed();

    /// <summary>Returns the current total upload speed in bytes per second.</summary>
    long GetUploadSpeed();

    /// <summary>
    /// Returns information of all detected networks as an array.
    /// See the record `ConnectedNetworks`.
    /// </summary>
    ConnectedNetworks[] GetNetworks();
}
