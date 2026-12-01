// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

namespace ZenMonitor.Core.Models.Telemetry;

/// <summary>
/// Known GPU vendors for hardware-specific implementation selection.
/// </summary>
public enum GpuVendor
{
    /// <summary>GPU vendor could not be detected or is unsupported.</summary>
    Unknown,

    /// <summary>AMD graphics hardware.</summary>
    Amd,

    /// <summary>NVIDIA graphics hardware.</summary>
    Nvidia,

    /// <summary>
    /// Intel graphics hardware.
    /// <para>Note: Intel GPU detection is not yet implemented. This member is reserved for future use.</para>
    /// </summary>
    Intel,
}
