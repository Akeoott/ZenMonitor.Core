// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using System.IO;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

using ZenMonitor.Core.Abstractions;
using ZenMonitor.Core.Hosting.Services;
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
            services.AddSingleton<ILogger<MemoryTelemetry>>(NullLogger<MemoryTelemetry>.Instance);
            services.AddSingleton<ILogger<NetworkTelemetry>>(NullLogger<NetworkTelemetry>.Instance);
            services.AddSingleton<ILogger<ProcessTelemetry>>(NullLogger<ProcessTelemetry>.Instance);
            services.AddSingleton<ILogger<SystemTelemetry>>(NullLogger<SystemTelemetry>.Instance);

            services.AddSingleton<ILogger<AmdGpuTelemetry>>(NullLogger<AmdGpuTelemetry>.Instance);
            services.AddSingleton<ILogger<NvidiaGpuTelemetry>>(NullLogger<NvidiaGpuTelemetry>.Instance);
        }

        services.AddSingleton<ILinuxSystem, LinuxSystem>();

        services.AddSingleton<IProcessController, ProcessController>();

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
                _ => new NullGpuTelemetry()
            };
        });
    }

    private static GpuVendor DetectGpuVendor()
    {
        try
        {
            if (Directory.Exists("/proc/driver/nvidia") ||
                File.Exists("/usr/bin/nvidia-smi"))
            {
                return GpuVendor.Nvidia;
            }

            if (Directory.Exists("/sys/class/drm"))
            {
                var cards = Directory.GetDirectories("/sys/class/drm", "card*");
                foreach (var card in cards)
                {
                    var deviceDir = Path.Combine(card, "device");
                    if (!Directory.Exists(deviceDir))
                        continue;

                    var vendorFile = Path.Combine(deviceDir, "vendor");
                    if (!File.Exists(vendorFile))
                        continue;

                    var vendorId = File.ReadAllText(vendorFile).Trim();

                    return vendorId switch
                    {
                        "0x1002" => GpuVendor.Amd,
                        "0x10de" => GpuVendor.Nvidia,
                        _ => GpuVendor.Unknown
                    };
                }
            }
        }
        catch
        {
            // Ignore detection errors, fall back to NullGpuTelemetry
        }
        return GpuVendor.Unknown;
    }
}
