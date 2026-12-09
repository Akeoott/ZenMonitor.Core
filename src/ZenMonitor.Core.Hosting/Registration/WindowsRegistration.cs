// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Win32;

using ZenMonitor.Core.Abstractions;
using ZenMonitor.Core.Hosting.Services;
using ZenMonitor.Core.Windows.Services.Telemetry;
using ZenMonitor.Core.Windows.Platform;

namespace ZenMonitor.Core.Hosting.Registration;

/// <summary>
/// Registers all Windows-specific ZenMonitor services.
/// </summary>
[SupportedOSPlatform("windows")]
internal static class WindowsRegistration
{
    internal static void Register(IServiceCollection services)
    {
        // If the consumer hasn't configured logging via AddLogging(), provide
        // null logger singletons so ILogger<T> constructor params don't crash
        // during DI resolution. When the consumer has configured logging, we
        // skip this block so their open-generic ILogger<T> resolver takes full effect.
        if (!ServiceCollectionExtensions.HasLogging(services))
        {
            services.AddSingleton<ILogger<CpuTelemetry>>(NullLogger<CpuTelemetry>.Instance);
            services.AddSingleton<ILogger<DriveTelemetry>>(NullLogger<DriveTelemetry>.Instance);
            services.AddSingleton<ILogger<MemoryTelemetry>>(NullLogger<MemoryTelemetry>.Instance);
            services.AddSingleton<ILogger<NetworkTelemetry>>(NullLogger<NetworkTelemetry>.Instance);
            services.AddSingleton<ILogger<ProcessTelemetry>>(NullLogger<ProcessTelemetry>.Instance);
            services.AddSingleton<ILogger<SystemTelemetry>>(NullLogger<SystemTelemetry>.Instance);

            services.AddSingleton<ILogger<NvidiaGpuTelemetry>>(NullLogger<NvidiaGpuTelemetry>.Instance);
            services.AddSingleton<ILogger<AmdGpuTelemetry>>(NullLogger<AmdGpuTelemetry>.Instance);
        }

        services.AddSingleton<IWindowsSystem, WindowsSystem>();
        services.AddSingleton<IWindowsCpuReader, WindowsSystem.WindowsCpuReader>();

        services.AddSingleton<ICpuTelemetry, CpuTelemetry>();
        services.AddSingleton<IDriveTelemetry, DriveTelemetry>();
        services.AddSingleton<IMemoryTelemetry, MemoryTelemetry>();
        services.AddSingleton<INetworkTelemetry, NetworkTelemetry>();
        services.AddSingleton<IProcessTelemetry, ProcessTelemetry>();
        services.AddSingleton<ISystemTelemetry, SystemTelemetry>();

        var vendor = DetectGpuVendor();

        services.AddSingleton<IGpuTelemetry>(serviceProvider =>
        {
            return vendor switch
            {
                GpuVendor.Nvidia => ActivatorUtilities.CreateInstance<NvidiaGpuTelemetry>(serviceProvider),
                GpuVendor.Amd => ActivatorUtilities.CreateInstance<AmdGpuTelemetry>(serviceProvider),
                _ => new NullGpuTelemetry(),
            };
        });
    }

    private static GpuVendor DetectGpuVendor()
    {
        try
        {
            const string gpuClass = @"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}";
            using var gpuKey = Registry.LocalMachine.OpenSubKey(gpuClass);
            if (gpuKey == null)
                return GpuVendor.Unknown;

            foreach (var subKeyName in gpuKey.GetSubKeyNames())
            {
                using var subKey = gpuKey.OpenSubKey(subKeyName);
                if (subKey == null)
                    continue;

                var provider = subKey.GetValue("ProviderName") as string;
                if (string.IsNullOrEmpty(provider))
                    continue;

                if (provider.Contains("NVIDIA", StringComparison.OrdinalIgnoreCase))
                    return GpuVendor.Nvidia;

                if (provider.Contains("AMD", StringComparison.OrdinalIgnoreCase) ||
                    provider.Contains("Advanced Micro Devices", StringComparison.OrdinalIgnoreCase))
                    return GpuVendor.Amd;
            }
        }
        catch
        {
            // Ignore detection errors, fall back to NullGpuTelemetry
        }
        return GpuVendor.Unknown;
    }
}
