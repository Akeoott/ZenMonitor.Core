// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using ZenMonitor.Core.Abstractions;

namespace ZenMonitor.Core.Services;

/// <summary>
/// Base class for telemetry services that cache their latest snapshot.
/// </summary>
/// <typeparam name="TSnapshot">The snapshot type produced by the telemetry service.</typeparam>
/// <remarks>
/// Initializes the source with the snapshot returned before the first update.
/// </remarks>
/// <param name="initialSnapshot">The initial snapshot.</param>
public abstract class TelemetrySource<TSnapshot>(TSnapshot initialSnapshot) : ITelemetrySource<TSnapshot>
{
    private TSnapshot _snapshot = initialSnapshot;

    /// <inheritdoc />
    public void Update() => _snapshot = FetchSnapshot();

    /// <inheritdoc />
    public TSnapshot GetSnapshot() => _snapshot;

    /// <summary>Fetches a fresh snapshot from the underlying source.</summary>
    /// <returns>The fetched snapshot.</returns>
    protected abstract TSnapshot FetchSnapshot();
}
