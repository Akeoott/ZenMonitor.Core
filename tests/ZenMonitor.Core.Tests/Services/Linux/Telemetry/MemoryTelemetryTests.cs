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
public class MemoryTelemetryTests
{
    private readonly ILogger<MemoryTelemetry> _mockLogger = Substitute.For<ILogger<MemoryTelemetry>>();
    private readonly MockFileSystem _mockFileSystem = new();

    private MemoryTelemetry CreateMemory() => new(_mockLogger, _mockFileSystem);

    private void AddStdMemInfo() =>
        _mockFileSystem.AddFile("/proc/meminfo", new MockFileData(TestData.MemInfo()));

    [Fact]
    public void Expected_AllMemoryMetrics()
    {
        AddStdMemInfo();

        var memory = CreateMemory();
        memory.Update();

        Assert.Equal(30.5, memory.GetSnapshot().Total);
        Assert.Equal(1.73, memory.GetSnapshot().Free);
        Assert.Equal(16.81, memory.GetSnapshot().Available);
        Assert.Equal(13.69, memory.GetSnapshot().Used);
        Assert.Equal(16.57, memory.GetSnapshot().Cached);
        Assert.Equal(30.5, memory.GetSnapshot().SwapTotal);
        Assert.Equal(30.5, memory.GetSnapshot().SwapFree);
    }

    [Fact]
    public void Error_MissingMeminfo()
    {
        var memory = CreateMemory();
        memory.Update();

        Assert.Equal(0, memory.GetSnapshot().Total);
        Assert.Equal(0, memory.GetSnapshot().Free);
        Assert.Equal(0, memory.GetSnapshot().Available);
        Assert.Equal(0, memory.GetSnapshot().Used);
        Assert.Equal(0, memory.GetSnapshot().Cached);
        Assert.Equal(0, memory.GetSnapshot().SwapTotal);
        Assert.Equal(0, memory.GetSnapshot().SwapFree);
    }

    [Fact]
    public void Error_MissingRequiredKeys()
    {
        // Provide meminfo but without Total
        _mockFileSystem.AddFile("/proc/meminfo", new MockFileData(
            "Free:       1813564 kB\n" +
            "Available:  17630756 kB\n" +
            "Cached:        17376204 kB\n" +
            "SwapTotal:     31985660 kB\n" +
            "SwapFree:      31985392 kB\n"
        ));

        var memory = CreateMemory();
        memory.Update();

        Assert.Equal(0, memory.GetSnapshot().Total);
        Assert.Equal(0, memory.GetSnapshot().Free);
        Assert.Equal(0, memory.GetSnapshot().Available);
        Assert.Equal(0, memory.GetSnapshot().Used);
        Assert.Equal(0, memory.GetSnapshot().Cached);
        Assert.Equal(0, memory.GetSnapshot().SwapTotal);
        Assert.Equal(0, memory.GetSnapshot().SwapFree);
    }

    [Fact]
    public void Error_UnparseableValue()
    {
        _mockFileSystem.AddFile("/proc/meminfo", new MockFileData(
            "Total:      notanumber kB\n" +
            "Free:       1813564 kB\n" +
            "Available:  17630756 kB\n" +
            "Cached:        17376204 kB\n" +
            "SwapTotal:     31985660 kB\n" +
            "SwapFree:      31985392 kB\n"
        ));

        var memory = CreateMemory();
        memory.Update();

        Assert.Equal(0, memory.GetSnapshot().Total);
    }
}
