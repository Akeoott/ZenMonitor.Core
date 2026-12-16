// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using System.Collections.Immutable;

namespace ZenMonitor.Core.Models.Telemetry;

/// <summary>
/// Represents information about a single mounted filesystem.
/// </summary>
/// <param name="Index">Zero-based index in the mount array.</param>
/// <param name="MountPoint">Path to the mount point (e.g. "/").</param>
/// <param name="DeviceName">Device name or path (e.g. "/dev/nvme0n1p2").</param>
/// <param name="FileSystem">Type of filesystem (e.g. "btrfs", "ext4", "ntfs").</param>
/// <param name="TotalBytes">Total capacity in bytes.</param>
/// <param name="AvailableBytes">Available free space in bytes.</param>
/// <param name="UsedBytes">Used space in bytes.</param>
/// <param name="IoUsage">Disk I/O usage percentage.</param>
public sealed record DriveMount(
    int Index,
    string MountPoint,
    string DeviceName,
    string FileSystem,
    long TotalBytes,
    long AvailableBytes,
    long UsedBytes,
    double IoUsage
);

/// <summary>
/// A snapshot of all mounted filesystem metrics collected at a single point in time.
/// </summary>
/// <param name="Mounts">Array of mounted drive information entries.</param>
public sealed record DriveSnapshot(
    ImmutableArray<DriveMount> Mounts
)
{
    /// <summary>Gets an empty drive snapshot with no mounts.</summary>
    public static DriveSnapshot Empty { get; } = new([]);
}
