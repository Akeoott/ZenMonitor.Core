// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using System.Linq;

using Microsoft.Extensions.Logging;

using Moq;

using Xunit;

using ZenMonitor.Core.Models.Telemetry;
using ZenMonitor.Core.Windows.Models;
using ZenMonitor.Core.Windows.Services.Telemetry;
using ZenMonitor.Core.Windows.Platform;

namespace ZenMonitor.Core.Tests.Services.Windows.Telemetry;

[Trait("Platform", "Windows")]
[SupportedOSPlatform("windows")]
public class CpuTelemetryTests
{
    private readonly Mock<ILogger<CpuTelemetry>> _mockLogger = new();
    private readonly Mock<IWindowsSystem> _mockUtils = new();

    private CpuTelemetry CreateCpu() => new(_mockLogger.Object, _mockUtils.Object);

    private void SetupStdCpuInfo(string name = "Test CPU", int coreCount = 2, int baseMhz = 3600)
    {
        _mockUtils.Setup(w => w.Cpu.GetProcessorName()).Returns(name);
        _mockUtils.Setup(w => w.Cpu.GetProcessorCount()).Returns(coreCount);
        _mockUtils.Setup(w => w.Cpu.GetCpuFrequencyMHz()).Returns(baseMhz);
    }

    private void SetupStdTicks(long idle = 1000, long kernel = 2000, long user = 3000, int cores = 2)
    {
        _mockUtils.Setup(w => w.Cpu.GetSystemTimes()).Returns(new CpuTimeTicks(idle, kernel, user));
        _mockUtils.Setup(w => w.Cpu.GetPerCoreTimes()).Returns(
            [.. Enumerable.Repeat(new CpuTimeTicks(100, 200, 300), cores)]);
    }

    [Fact]
    public void Expected_CpuNameAndSpeed()
    {
        SetupStdCpuInfo("AMD Ryzen 7 7800X3D 8-Core Processor", 8, 4200);
        SetupStdTicks(cores: 8);
        _mockUtils.Setup(w => w.Cpu.GetTemperature()).Returns(0);
        _mockUtils.Setup(w => w.Cpu.GetPowerDraw()).Returns(0);

        var cpu = CreateCpu();
        cpu.Update();

        Assert.Equal("AMD Ryzen 7 7800X3D 8-Core Processor", cpu.GetSnapshot().CpuName);
        Assert.Equal(4200, cpu.GetSnapshot().CpuSpeed);
    }

    [Fact]
    public void Expected_CpuUsageDelta()
    {
        SetupStdCpuInfo();
        _mockUtils.Setup(w => w.Cpu.GetTemperature()).Returns(0);
        _mockUtils.Setup(w => w.Cpu.GetPowerDraw()).Returns(0);

        // First snapshot: returns 0%
        SetupStdTicks();
        var cpu = CreateCpu();
        cpu.Update();

        Assert.Equal(0, cpu.GetSnapshot().CpuUsage);

        // Second snapshot: diffTotal = (2100+3100)-(2000+3000) = 200, diffIdle = 1100-1000 = 100, usage = (200-100)/200*100 = 50%
        SetupStdTicks(1100, 2100, 3100);
        cpu.Update();

        Assert.Equal(50, cpu.GetSnapshot().CpuUsage);
    }

    [Fact]
    public void Expected_CoreUsages()
    {
        SetupStdCpuInfo();
        _mockUtils.Setup(w => w.Cpu.GetTemperature()).Returns(0);
        _mockUtils.Setup(w => w.Cpu.GetPowerDraw()).Returns(0);

        // First snapshot: per-core ticks (idle: 100, kernel: 200, user: 300) each
        _mockUtils.Setup(w => w.Cpu.GetSystemTimes()).Returns(new CpuTimeTicks(1000, 2000, 3000));
        _mockUtils.Setup(w => w.Cpu.GetPerCoreTimes()).Returns([
            new CpuTimeTicks(100, 200, 300),
            new CpuTimeTicks(100, 200, 300)
        ]);
        var cpu = CreateCpu();
        cpu.Update();

        Assert.Equal([new CpuCoreUsage(0, 0), new CpuCoreUsage(1, 0)], cpu.GetSnapshot().CoreUsages);

        // Second snapshot: per-core ticks (idle: 110, kernel: 210, user: 310) each
        // diffTotal = (210+310)-(200+300) = 20, diffIdle = 110-100 = 10
        // usage = (20-10)/20*100 = 50%
        _mockUtils.Setup(w => w.Cpu.GetSystemTimes()).Returns(new CpuTimeTicks(1100, 2100, 3100));
        _mockUtils.Setup(w => w.Cpu.GetPerCoreTimes()).Returns([
            new CpuTimeTicks(110, 210, 310),
            new CpuTimeTicks(110, 210, 310)
        ]);
        cpu.Update();

        Assert.Equal([new CpuCoreUsage(0, 50), new CpuCoreUsage(1, 50)], cpu.GetSnapshot().CoreUsages);
    }

    [Fact]
    public void Expected_TemperatureAndPowerDraw()
    {
        SetupStdCpuInfo();
        SetupStdTicks();
        _mockUtils.Setup(w => w.Cpu.GetTemperature()).Returns(65);
        _mockUtils.Setup(w => w.Cpu.GetPowerDraw()).Returns(46.03);

        var cpu = CreateCpu();
        cpu.Update();

        Assert.Equal(65, cpu.GetSnapshot().CpuTemperature);
        Assert.Equal([new CpuCoreTemperature(0, 65), new CpuCoreTemperature(1, 65)], cpu.GetSnapshot().CoreTemperatures);
        Assert.Equal(46.03, cpu.GetSnapshot().PowerDraw);
    }

    [Fact]
    public void Edge_TemperatureZeroWhenNoSensor()
    {
        SetupStdCpuInfo();
        SetupStdTicks();
        _mockUtils.Setup(w => w.Cpu.GetTemperature()).Returns(0);
        _mockUtils.Setup(w => w.Cpu.GetPowerDraw()).Returns(0);

        var cpu = CreateCpu();
        cpu.Update();

        Assert.Equal(0, cpu.GetSnapshot().CpuTemperature);
        Assert.Equal([new CpuCoreTemperature(0, 0), new CpuCoreTemperature(1, 0)], cpu.GetSnapshot().CoreTemperatures);
    }

    [Fact]
    public void Error_ReturnsErrorSnapshotOnFailure()
    {
        _mockUtils.Setup(w => w.Cpu.GetProcessorName()).Throws<InvalidOperationException>();

        var cpu = CreateCpu();
        cpu.Update();

        Assert.Equal("Error", cpu.GetSnapshot().CpuName);
        Assert.Equal(0, cpu.GetSnapshot().CpuUsage);
        Assert.Equal(0, cpu.GetSnapshot().CpuTemperature);
        Assert.Equal(0, cpu.GetSnapshot().PowerDraw);
        Assert.Equal([], cpu.GetSnapshot().CoreSpeeds);
        Assert.Equal([], cpu.GetSnapshot().CoreUsages);
        Assert.Equal([], cpu.GetSnapshot().CoreTemperatures);
    }

    [Fact]
    public void Error_PowerDrawHandlesException()
    {
        SetupStdCpuInfo();
        SetupStdTicks();
        _mockUtils.Setup(w => w.Cpu.GetTemperature()).Returns(0);
        _mockUtils.Setup(w => w.Cpu.GetPowerDraw()).Throws<Exception>();

        var cpu = CreateCpu();
        cpu.Update();

        Assert.Equal(0, cpu.GetSnapshot().PowerDraw);
    }
}
