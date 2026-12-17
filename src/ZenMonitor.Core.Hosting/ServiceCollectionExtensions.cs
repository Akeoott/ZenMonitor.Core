// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using System.IO.Abstractions;
using System.Linq;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using ZenMonitor.Core.Abstractions;
using ZenMonitor.Core.Hosting.Registration;
using ZenMonitor.Core.Services;

namespace ZenMonitor.Core.Hosting;

/// <summary>
/// Extension methods for auto-detecting and registering the correct
/// platform-specific ZenMonitor services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <param name="services">The service collection to register with.</param>
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Detects the current OS and GPU vendor, then registers the appropriate
        /// hardware monitoring services into the DI container.
        /// </summary>
        public IServiceCollection AddZenMonitor()
        {
            services.AddSingleton<IFileSystem, FileSystem>();

            if (OperatingSystem.IsLinux())
            {
                LinuxRegistration.Register(services);
            }
            else if (OperatingSystem.IsWindows())
            {
                WindowsRegistration.Register(services);
            }
            else
            {
                throw new PlatformNotSupportedException("ZenMonitor only supports Linux and Windows.");
            }

            services.AddSingleton<ITelemetryHub, TelemetryHub>();
            return services;
        }
    }

    internal static bool HasLogging(IServiceCollection services)
        => services.Any(d => d.ServiceType == typeof(ILoggerFactory));
}
