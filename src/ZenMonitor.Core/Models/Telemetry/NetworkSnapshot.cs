// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using System.Collections.Immutable;

namespace ZenMonitor.Core.Models.Telemetry;

/// <summary>
/// Represents a connected network with its current transfer rates
/// and cumulative byte counters along with other details.
/// </summary>
/// <param name="Name">The detected network name (e.g. eth0, wlan0).</param>
/// <param name="DownloadSpeed">Current download speed in bytes per second.</param>
/// <param name="UploadSpeed">Current upload speed in bytes per second.</param>
/// <param name="TotalBytesDownloaded">Cumulative bytes received since boot.</param>
/// <param name="TotalBytesUploaded">Cumulative bytes transmitted since boot.</param>
/// <param name="IsUp"><c>true</c> if the detected network is administratively up.</param>
public sealed record NetworkAdapter(
    string Name,
    long DownloadSpeed,
    long UploadSpeed,
    long TotalBytesDownloaded,
    long TotalBytesUploaded,
    bool IsUp
);

/// <summary>
/// Snapshot of all network interface metrics at a point in time.
/// </summary>
/// <param name="DownloadSpeed">Aggregate download speed across all connected networks.</param>
/// <param name="UploadSpeed">Aggregate upload speed across all connected networks.</param>
/// <param name="Networks">Per-interface network metrics.</param>
public sealed record NetworkSnapshot(
    long DownloadSpeed,
    long UploadSpeed,
    ImmutableArray<NetworkAdapter> Networks
)
{
    /// <summary>Gets an empty network snapshot with zeroed metrics and no interfaces.</summary>
    public static NetworkSnapshot Empty { get; } = new(0, 0, []);
}
