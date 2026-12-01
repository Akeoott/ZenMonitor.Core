// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using ZenMonitor.Core.Abstractions.Controller;

namespace ZenMonitor.Core.Abstractions;

/// <summary>
/// Aggregates all system controller interfaces into a single entry point.
/// Each sub-interface is exposed as a property so consumers (and DI) can
/// access individual controllers or the whole system at once.
/// </summary>
public interface IControllerAggregate
{
    /// <summary>Gets the Process controller service.</summary>
    IProcessCon ProcessCon { get; }
}
