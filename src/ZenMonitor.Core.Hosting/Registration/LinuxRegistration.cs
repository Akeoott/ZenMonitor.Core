// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using Microsoft.Extensions.DependencyInjection;

using ZenMonitor.Core.Abstractions;
using ZenMonitor.Core.Linux.Platform;
using ZenMonitor.Core.Linux.Services.Controller;
using ZenMonitor.Core.Linux.Services.Telemetry;

namespace ZenMonitor.Core.Hosting.Registration;

/// <summary>
/// Registers all Linux-specific ZenMonitor services.
/// </summary>
[SupportedOSPlatform("linux")]
internal static class LinuxRegistration
{
    internal static void Register(IServiceCollection services)
    {
        SharedRegistration.RegisterLoggingFallback(services);

        services.AddSingleton<ILinuxSystem, LinuxSystem>();
        services.AddSingleton<IProcessController, ProcessController>();

        SharedRegistration.RegisterTelemetry<
            CpuTelemetry,
            DriveTelemetry,
            GpuTelemetry,
            MemoryTelemetry,
            NetworkTelemetry,
            ProcessTelemetry,
            SystemTelemetry>(services);
    }
}
