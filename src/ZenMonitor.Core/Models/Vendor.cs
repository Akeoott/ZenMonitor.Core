// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

namespace ZenMonitor.Core.Models;

/// <summary>
/// Known vendors for hardware-specific implementation selection.
/// </summary>
internal enum Vendor
{
    /// <summary>Vendor could not be detected or is unsupported.</summary>
    Unknown,

    /// <summary>Amd hardware.</summary>
    Amd,

    /// <summary>Nvidia hardware.</summary>
    Nvidia,

    /// <summary>Intel hardware.</summary>
    Intel,
}
