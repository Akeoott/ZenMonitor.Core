// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using System.Diagnostics.CodeAnalysis;

using ZenMonitor.Core.Abstractions;
using ZenMonitor.Core.Models.Telemetry;

namespace ZenMonitor.Core.Hosting.Services;

/// <summary>
/// No-op <see cref="IGpuTelemetry"/> implementation that returns all-zero / empty defaults.
/// Used as a fallback when the GPU vendor is unknown or detection fails.
/// </summary>
[ExcludeFromCodeCoverage]
public sealed class NullGpuTelemetry : IGpuTelemetry
{
    private readonly GpuSnapshot _emptySnapshot = new("", 0, 0, 0.0, 0.0, 0, "", 0.0);

    /// <summary>No-op update — does nothing.</summary>
    public void Update() { }

    /// <inheritdoc />
    public GpuSnapshot GetSnapshot() => _emptySnapshot;
}
