// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

using ZenMonitor.Core.Abstractions;
using ZenMonitor.Core.Linux.Services.Controller;
using ZenMonitor.Core.Linux.Services.Telemetry;
using ZenMonitor.Core.Linux.Platform;

namespace ZenMonitor.Core.Hosting.Registration;

/// <summary>
/// Registers all Linux-specific ZenMonitor services.
/// </summary>
[SupportedOSPlatform("linux")]
internal static class LinuxRegistration
{
    internal static void Register(IServiceCollection services)
    {
        // If the consumer hasn't configured logging via AddLogging(), provide
        // null logger singletons so ILogger<T> constructor params don't crash
        // during DI resolution. When the consumer has configured logging, we
        // skip this block so their open-generic ILogger<T> resolver takes full effect.
        if (!ServiceCollectionExtensions.HasLogging(services))
        {
            services.AddSingleton<ILogger<LinuxSystem>>(NullLogger<LinuxSystem>.Instance);
            services.AddSingleton<ILogger<CpuTelemetry>>(NullLogger<CpuTelemetry>.Instance);
            services.AddSingleton<ILogger<DriveTelemetry>>(NullLogger<DriveTelemetry>.Instance);
            services.AddSingleton<ILogger<GpuTelemetry>>(NullLogger<GpuTelemetry>.Instance);
            services.AddSingleton<ILogger<MemoryTelemetry>>(NullLogger<MemoryTelemetry>.Instance);
            services.AddSingleton<ILogger<NetworkTelemetry>>(NullLogger<NetworkTelemetry>.Instance);
            services.AddSingleton<ILogger<ProcessTelemetry>>(NullLogger<ProcessTelemetry>.Instance);
            services.AddSingleton<ILogger<SystemTelemetry>>(NullLogger<SystemTelemetry>.Instance);
        }

        services.AddSingleton<ILinuxSystem, LinuxSystem>();

        services.AddSingleton<IProcessController, ProcessController>();

        services.AddSingleton<ICpuTelemetry, CpuTelemetry>();
        services.AddSingleton<IDriveTelemetry, DriveTelemetry>();
        services.AddSingleton<IGpuTelemetry, GpuTelemetry>();
        services.AddSingleton<IMemoryTelemetry, MemoryTelemetry>();
        services.AddSingleton<INetworkTelemetry, NetworkTelemetry>();
        services.AddSingleton<IProcessTelemetry, ProcessTelemetry>();
        services.AddSingleton<ISystemTelemetry, SystemTelemetry>();
    }
}
