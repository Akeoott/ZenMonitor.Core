// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using ZenMonitor.Core.Models.Telemetry;

namespace ZenMonitor.Core.Abstractions;

/// <summary>
/// Aggregates all system telemetry interfaces into a single entry point.
/// Each sub-interface is exposed as a property so consumers (and DI) can
/// access individual monitors or the whole system at once.
/// </summary>
public interface ITelemetryHub
{
    /// <summary>
    /// Runs Update() for every interface in ITelemetryHub in alphabetical order.
    /// </summary>
    void UpdateAll();

    /// <summary>Gets the combined snapshot of every telemetry service.</summary>
    /// <returns>A <see cref="TelemetrySnapshot"/> containing all service snapshots.</returns>
    TelemetrySnapshot GetSnapshot();

    /// <summary>Gets the CPU telemetry service.</summary>
    ICpuTelemetry Cpu { get; }

    /// <summary>Gets the Drive telemetry service.</summary>
    IDriveTelemetry Drive { get; }

    /// <summary>Gets the GPU telemetry service.</summary>
    IGpuTelemetry Gpu { get; }

    /// <summary>Gets the Memory telemetry service.</summary>
    IMemoryTelemetry Memory { get; }

    /// <summary>Gets the Network telemetry service.</summary>
    INetworkTelemetry Network { get; }

    /// <summary>Gets the Process telemetry service.</summary>
    IProcessTelemetry Process { get; }

    /// <summary>Gets the System telemetry service.</summary>
    ISystemTelemetry System { get; }
}

/// <summary>Contract shared by every telemetry service.</summary>
public interface ITelemetrySource<TSnapshot>
{
    /// <summary>Refreshes the cached snapshot.</summary>
    void Update();

    /// <summary>Returns the latest snapshot.</summary>
    TSnapshot GetSnapshot();
}

/// <summary>Provides CPU telemetry.</summary>
public interface ICpuTelemetry : ITelemetrySource<CpuSnapshot> { }

/// <summary>Provides drive telemetry.</summary>
public interface IDriveTelemetry : ITelemetrySource<DriveSnapshot> { }

/// <summary>Provides GPU telemetry.</summary>
public interface IGpuTelemetry : ITelemetrySource<GpuSnapshot> { }

/// <summary>Provides memory telemetry.</summary>
public interface IMemoryTelemetry : ITelemetrySource<MemorySnapshot> { }

/// <summary>Provides network telemetry.</summary>
public interface INetworkTelemetry : ITelemetrySource<NetworkSnapshot> { }

/// <summary>Provides process telemetry.</summary>
public interface IProcessTelemetry : ITelemetrySource<ProcessSnapshot> { }

/// <summary>Provides system telemetry.</summary>
public interface ISystemTelemetry : ITelemetrySource<SystemSnapshot> { }
