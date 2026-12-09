// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using System.Diagnostics.CodeAnalysis;

using ZenMonitor.Core.Abstractions;
using ZenMonitor.Core.Models.Telemetry;

namespace ZenMonitor.Core.Services;

/// <summary>
/// Default <see cref="ITelemetryHub"/> that groups every telemetry service
/// behind a single injectable dependency.
/// </summary>
[ExcludeFromCodeCoverage]
public sealed class TelemetryHub(
    ICpuTelemetry cpuTel,
    IDriveTelemetry driveTel,
    IGpuTelemetry gpuTel,
    IMemoryTelemetry memoryTel,
    INetworkTelemetry networkTel,
    IProcessTelemetry processTel,
    ISystemTelemetry systemTel) : ITelemetryHub
{
    /// <inheritdoc />
    public void UpdateAll()
    {
        Cpu.Update();
        Drive.Update();
        Gpu.Update();
        Memory.Update();
        Network.Update();
        Process.Update();
        System.Update();
    }

    /// <inheritdoc />
    public TelemetrySnapshot GetSnapshot() => new(
        Cpu.GetSnapshot(),
        Drive.GetSnapshot(),
        Gpu.GetSnapshot(),
        Memory.GetSnapshot(),
        Network.GetSnapshot(),
        Process.GetSnapshot(),
        System.GetSnapshot()
    );

    /// <inheritdoc />
    public ICpuTelemetry Cpu { get; } = cpuTel;

    /// <inheritdoc />
    public IDriveTelemetry Drive { get; } = driveTel;

    /// <inheritdoc />
    public IGpuTelemetry Gpu { get; } = gpuTel;

    /// <inheritdoc />
    public IMemoryTelemetry Memory { get; } = memoryTel;

    /// <inheritdoc />
    public INetworkTelemetry Network { get; } = networkTel;

    /// <inheritdoc />
    public IProcessTelemetry Process { get; } = processTel;

    /// <inheritdoc />
    public ISystemTelemetry System { get; } = systemTel;
}
