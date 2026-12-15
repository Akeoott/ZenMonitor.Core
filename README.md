[![ZenMonitor.Core](https://raw.githubusercontent.com/Akeoott/ZenMonitor.Core/refs/heads/main/assets/images/ZenMonitor.Core.svg)](https://github.com/Akeoott/ZenMonitor.Core)

**[ZenMonitor on GitHub](https://github.com/Akeoott/ZenMonitor/) |
[ZenMonitor.Core on NuGet](https://www.nuget.org/packages/ZenMonitor.Core/)**

### A system monitor made to be tiny, native and fast

[![CodeFactor Grade](https://img.shields.io/codefactor/grade/github/Akeoott/ZenMonitor.Core?style=for-the-badge&logoSize=auto&labelColor=%231a1b1f)](https://www.codefactor.io/repository/github/akeoott/ZenMonitor.Core)
[![Code Coverage](https://img.shields.io/codecov/c/github/Akeoott/ZenMonitor.Core?style=for-the-badge&logoSize=auto&labelColor=%231d1b16)](https://codecov.io/gh/Akeoott/ZenMonitor.Core)
[![Nuget Version](https://img.shields.io/nuget/vpre/ZenMonitor.Core?style=for-the-badge&logo=nuget&label=ZenMonitor.Core&labelColor=%231a1b1f&color=%23a8c7ff)](https://www.nuget.org/packages/ZenMonitor.Core/)

### Core library for [ZenMonitor](https://github.com/Akeoott/ZenMonitor) system telemetry

## Usage

### Setup in your projects

**Add the dependencies to your project:**

```bash
dotnet package add ZenMonitor.Core
dotnet package add ZenMonitor.Core.Hosting
```

**Then add the dependencies to your service provider:**

```cs
using Microsoft.Extensions.DependencyInjection;
using ZenMonitor.Core.Hosting;

// Create a service provider, anything based on using DI works.
var services = new ServiceCollection();

// Then inject ZenMonitor
services.AddZenMonitor();

// You can also manually register the services you need.
// Skipping dependency injection is also possible but not recommended.
```

**`services.AddZenMonitor();` works like this:**

- It checks if the platform is supported.
- Checks if logging is available.
- Injects all required services related to the detected platform.
- Makes hardware specific injections and support checks.

It's there to do all the checking and injecting for you.
One line adds everything this lib has to offer.

> [!IMPORTANT]
> To optionally enable logging for the library,
> inject a logging service BEFORE injecting ZenMonitor.<br>
> Example:
>
> ```cs
> var services = new ServiceCollection();
>
> // Before adding ZenMonitor
> services.AddLogging(builder =>
> {
>     builder.ClearProviders();
>     builder.AddSerilog();
> });
>
> // Then add ZenMonitor
> services.AddZenMonitor();
> ```

### Accessing telemetry through one dependency

`ITelemetryHub` exposes every telemetry service behind a single dependency. Its default
implementation, `TelemetryHub`, lives in `ZenMonitor.Core` and is registered automatically
by `AddZenMonitor()`.

```cs
public sealed class Sampler(ITelemetryHub telemetry)
{
    public void Sample()
    {
        telemetry.UpdateAll();

        // All services at once
        TelemetrySnapshot all = telemetry.GetSnapshot();

        // Or a single subject
        var cpu = telemetry.Cpu.GetSnapshot();
    }
}
```

Because `TelemetryHub` is part of `ZenMonitor.Core`, it can also be constructed manually
when platform services are wired without the DI container.

### Using the debug tool

The debug tool located at `./tests/ZenMonitor.Core.Debug/ZenMonitor.Core.Debug.csproj` allows specifically dumping each telemetry service with differing log levels.

```bash
# Run the debug module with the help flag
dotnet run --project ./tests/ZenMonitor.Core.Debug/ZenMonitor.Core.Debug.csproj -- --help

# To select modules, choose between a select few options in the help display.
# The command below dumps gpu related information with the highest level of verbosity
dotnet run ... --dump gpu --verbosity verbose
```

This cli tool is mainly there to actually test if needed information is returned on a specific machine without errors.
It's a great aid to test if something works or not, independently from unit tests.

### Technical Details

- **License**: [LGPL-3.0](LICENSE.md)
- **Stack**: C# 100%, built using .NET 11.0.100
- **Platform Support**: Linux (Windows is currently WIP)
- **Nuget Dependencies**: All listed in [Directory.Packages.props](Directory.Packages.props)
- **AOT Compilation**: Fully Supported

## Core Data Models

User-facing records live in `ZenMonitor.Core.Models` and are shared across all platform libraries.
Platform-internal types (such as `CpuTimeTicks`) live in their respective platform project.

### Telemetry Records

| Record              | Fields                                                                                                           |
| ------------------- | ---------------------------------------------------------------------------------------------------------------- |
| `TelemetrySnapshot` | `Cpu`, `Drive`, `Gpu`, `Memory`, `Network`, `Process`, `System`                                                  |
| `CpuSnapshot`       | `Name`, `Speed`, `Usage`, `Temperature`, `PowerDraw`, `CoreSpeeds`, `CoreUsages`, `CoreTemperatures` |
| `DriveSnapshot`     | `Mounts`                                                                                                         |
| `GpuSnapshot`       | `Name`, `Usage`, `UsageMemory`, `MemoryUsed`, `MemoryTotal`, `Temperature`, `PowerState`, `PowerDraw`   |
| `MemorySnapshot`    | `Total`, `Free`, `Available`, `Used`, `Cached`, `SwapTotal`, `SwapFree`                                          |
| `NetworkSnapshot`   | `DownloadSpeed`, `UploadSpeed`, `Networks`                                                                       |
| `ProcessSnapshot`   | `TotalProcesses`, `Processes`                                                                                    |
| `SystemSnapshot`    | `KernelVersion`, `Hostname`, `UptimeSeconds`, `RunningTasks`, `TotalTasks`                                       |

### Controller Records

| Record          | Fields                                        |
| --------------- | --------------------------------------------- |
| `ProcessResult` | `ExitCode`, `StandardOutput`, `StandardError` |

<!-- Uncomment later once revision is done
---

## Contributing

Please read our [CONTRIBUTING.md](https://github.com/Akeoott/ZenMonitor.Core/blob/main/.github/CONTRIBUTING.md) and [Code of Conduct](https://github.com/Akeoott/ZenMonitor.Core/blob/main/.github/CODE_OF_CONDUCT.md)
for comunity guidelines, code style, commit conventions, and pull requests.
-->
