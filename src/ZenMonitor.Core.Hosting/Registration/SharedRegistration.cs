// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using System.Diagnostics.CodeAnalysis;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

using ZenMonitor.Core.Abstractions;

using static System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes;

namespace ZenMonitor.Core.Hosting.Registration;

/// <summary>
/// Shared registration helpers used by every platform registration.
/// </summary>
internal static class SharedRegistration
{
    internal static void RegisterLoggingFallback(IServiceCollection services)
    {
        // Register null loggers when no logging is configured so ILogger<T> dependencies resolve.
        if (!ServiceCollectionExtensions.HasLogging(services))
            services.AddSingleton(typeof(ILogger<>), typeof(NullLogger<>));
    }

    internal static void RegisterTelemetry<
        [DynamicallyAccessedMembers(PublicConstructors)] TCpu,
        [DynamicallyAccessedMembers(PublicConstructors)] TDrive,
        [DynamicallyAccessedMembers(PublicConstructors)] TGpu,
        [DynamicallyAccessedMembers(PublicConstructors)] TMemory,
        [DynamicallyAccessedMembers(PublicConstructors)] TNetwork,
        [DynamicallyAccessedMembers(PublicConstructors)] TProcess,
        [DynamicallyAccessedMembers(PublicConstructors)] TSystem>(
        IServiceCollection services)
        where TCpu : class, ICpuTelemetry
        where TDrive : class, IDriveTelemetry
        where TGpu : class, IGpuTelemetry
        where TMemory : class, IMemoryTelemetry
        where TNetwork : class, INetworkTelemetry
        where TProcess : class, IProcessTelemetry
        where TSystem : class, ISystemTelemetry
    {
        services.AddSingleton<ICpuTelemetry, TCpu>();
        services.AddSingleton<IDriveTelemetry, TDrive>();
        services.AddSingleton<IGpuTelemetry, TGpu>();
        services.AddSingleton<IMemoryTelemetry, TMemory>();
        services.AddSingleton<INetworkTelemetry, TNetwork>();
        services.AddSingleton<IProcessTelemetry, TProcess>();
        services.AddSingleton<ISystemTelemetry, TSystem>();
    }
}
