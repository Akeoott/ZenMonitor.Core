// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using System.IO.Abstractions.TestingHelpers;

using Microsoft.Extensions.Logging;

using NSubstitute;

using Xunit;

using ZenMonitor.Core.Linux.Services.Telemetry;

namespace ZenMonitor.Core.Tests.Services.Linux.Telemetry;

[Trait("Platform", "Linux")]
[SupportedOSPlatform("linux")]
public class SystemTelemetryTests
{
    private readonly ILogger<SystemTelemetry> _mockLogger = Substitute.For<ILogger<SystemTelemetry>>();
    private readonly MockFileSystem _mockFileSystem = new();

    private SystemTelemetry CreateSystem() => new(_mockLogger, _mockFileSystem);

    [Fact]
    public void Expected_AllSystemInfo()
    {
        _mockFileSystem.AddFile("/proc/sys/kernel/osrelease", new MockFileData(TestData.OsRelease()));
        _mockFileSystem.AddFile("/proc/sys/kernel/hostname", new MockFileData(TestData.Hostname()));
        _mockFileSystem.AddFile("/proc/uptime", new MockFileData(TestData.Uptime()));
        _mockFileSystem.AddFile("/proc/loadavg", new MockFileData(TestData.LoadAvg()));

        var system = CreateSystem();
        system.Update();

        Assert.Equal("7.0.2-2-cachyos", system.GetSnapshot().KernelVersion);
        Assert.Equal("arch", system.GetSnapshot().Hostname);
        Assert.Equal(17125.98, system.GetSnapshot().UptimeSeconds);
        Assert.Equal(1, system.GetSnapshot().RunningTasks);
        Assert.Equal(2209, system.GetSnapshot().TotalTasks);
    }

    [Fact]
    public void Error_MissingOsrelease()
    {
        _mockFileSystem.AddFile("/proc/sys/kernel/hostname", new MockFileData(TestData.Hostname()));
        _mockFileSystem.AddFile("/proc/uptime", new MockFileData(TestData.Uptime()));
        _mockFileSystem.AddFile("/proc/loadavg", new MockFileData(TestData.LoadAvg()));

        var system = CreateSystem();
        system.Update();

        Assert.Equal("", system.GetSnapshot().KernelVersion);
        Assert.Equal("", system.GetSnapshot().Hostname);
        Assert.Equal(0, system.GetSnapshot().UptimeSeconds);
        Assert.Equal(0, system.GetSnapshot().RunningTasks);
        Assert.Equal(0, system.GetSnapshot().TotalTasks);
    }

    [Fact]
    public void Error_MissingUptime()
    {
        _mockFileSystem.AddFile("/proc/sys/kernel/osrelease", new MockFileData(TestData.OsRelease()));
        _mockFileSystem.AddFile("/proc/sys/kernel/hostname", new MockFileData(TestData.Hostname()));
        _mockFileSystem.AddFile("/proc/loadavg", new MockFileData(TestData.LoadAvg()));

        var system = CreateSystem();
        system.Update();

        Assert.Equal("", system.GetSnapshot().KernelVersion);
        Assert.Equal("", system.GetSnapshot().Hostname);
        Assert.Equal(0, system.GetSnapshot().UptimeSeconds);
        Assert.Equal(0, system.GetSnapshot().RunningTasks);
        Assert.Equal(0, system.GetSnapshot().TotalTasks);
    }

    [Fact]
    public void Error_MissingLoadavg()
    {
        _mockFileSystem.AddFile("/proc/sys/kernel/osrelease", new MockFileData(TestData.OsRelease()));
        _mockFileSystem.AddFile("/proc/sys/kernel/hostname", new MockFileData(TestData.Hostname()));
        _mockFileSystem.AddFile("/proc/uptime", new MockFileData(TestData.Uptime()));

        var system = CreateSystem();
        system.Update();

        Assert.Equal("", system.GetSnapshot().KernelVersion);
        Assert.Equal("", system.GetSnapshot().Hostname);
        Assert.Equal(0, system.GetSnapshot().UptimeSeconds);
        Assert.Equal(0, system.GetSnapshot().RunningTasks);
        Assert.Equal(0, system.GetSnapshot().TotalTasks);
    }
}
