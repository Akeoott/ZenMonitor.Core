// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using CommandLine;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using Serilog;
using Serilog.Events;

using ZenMonitor.Core.Hosting;

namespace ZenMonitor.Core.Debug;

internal static class Program
{
    private const string LogTemplate = "[{Timestamp:HH:mm:ss.fff zzz}] [{Level:u3}] [{SourceContext}] {Message:lj}{NewLine}{Exception}";

    internal static int Main(string[] args)
    {
        var exitCode = 1;
        Parser.Default.ParseArguments<Options>(args)
            .WithParsed(opts => exitCode = RunOptions(opts));
        return exitCode;
    }

    private static int RunOptions(Options opts)
    {
        var logLevel = ParseLogLevel(opts.LogLevel);
        if (logLevel is null)
        {
            Console.Error.WriteLine($"Invalid log level: {opts.LogLevel}");
            return 1;
        }

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Is(logLevel.Value)
            .WriteTo.Console(outputTemplate: LogTemplate)
            .CreateLogger();

        try
        {
            var services = new ServiceCollection();
            services.AddLogging(builder =>
            {
                builder.ClearProviders();
                builder.AddSerilog(dispose: false);
            });
            services.AddZenMonitor();
            services.AddTransient<MethodExecutor>();

            using var serviceProvider = services.BuildServiceProvider();
            var executor = serviceProvider.GetRequiredService<MethodExecutor>();
            executor.Execute(opts);
            Log.Information("Application finished, bye bye!");
            return 0;
        }
        catch (ArgumentException ex)
        {
            Log.Error("{Message}", ex.Message);
            return 1;
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Application terminated unexpectedly");
            return 1;
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }

    private static LogEventLevel? ParseLogLevel(string? level) => level?.ToLowerInvariant() switch
    {
        "t" or "trace" => LogEventLevel.Verbose,
        "d" or "debug" => LogEventLevel.Debug,
        "i" or "info" or "information" => LogEventLevel.Information,
        "w" or "warn" or "warning" => LogEventLevel.Warning,
        "e" or "error" => LogEventLevel.Error,
        "f" or "fatal" => LogEventLevel.Fatal,
        null or "" => LogEventLevel.Debug,
        _ => null,
    };
}
