// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

namespace ZenMonitor.Core.Models.Telemetry;

/// <summary>
/// A snapshot of system memory metrics collected at a single point in time.
/// All values are in gibibytes (GiB).
/// </summary>
/// <param name="Total">Total physical memory in GiB.</param>
/// <param name="Free">Free (unused) physical memory in GiB.</param>
/// <param name="Available">Available memory including reclaimable cache in GiB.</param>
/// <param name="Used">Used physical memory (total - available) in GiB.</param>
/// <param name="Cached">Cached memory in GiB.</param>
/// <param name="SwapTotal">Total swap space in GiB.</param>
/// <param name="SwapFree">Free swap space in GiB.</param>
public sealed record MemorySnapshot(
    double Total,
    double Free,
    double Available,
    double Used,
    double Cached,
    double SwapTotal,
    double SwapFree
)
{
    /// <summary>Gets an empty memory snapshot with zeroed metrics.</summary>
    public static MemorySnapshot Empty { get; } = new(0, 0, 0, 0, 0, 0, 0);
}
