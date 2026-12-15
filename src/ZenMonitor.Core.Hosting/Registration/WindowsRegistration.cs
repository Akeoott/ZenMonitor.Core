// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using Microsoft.Extensions.DependencyInjection;

using ZenMonitor.Core.Windows.Platform;
using ZenMonitor.Core.Windows.Services.Telemetry;

namespace ZenMonitor.Core.Hosting.Registration;

/// <summary>
/// Registers all Windows-specific ZenMonitor services.
/// </summary>
[SupportedOSPlatform("windows")]
internal static class WindowsRegistration
{
    internal static void Register(IServiceCollection services)
    {
        SharedRegistration.RegisterLoggingFallback(services);

        services.AddSingleton<IWindowsSystem, WindowsSystem>();
        services.AddSingleton<IWindowsCpuReader, WindowsSystem.WindowsCpuReader>();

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
