// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using Microsoft.Extensions.Logging;

using Moq;

using Xunit;

using ZenMonitor.Core.Linux.Services.Telemetry;

namespace ZenMonitor.Core.Tests.Services.Linux.Telemetry;

[Trait("Platform", "Linux")]
[SupportedOSPlatform("linux")]
public class AmdGpuTelemetryTests
{
    private readonly Mock<ILogger<AmdGpuTelemetry>> _mockLogger = new();

    /// <summary>
    /// AmdGpuTelemetry is not implemented, so it must return empty strings and zeros.
    /// </summary>
    [Fact]
    public void Expected_ReturnsEmptySnapshot()
    {
        var gpu = new AmdGpuTelemetry(_mockLogger.Object);

        gpu.Update();

        Assert.Equal("", gpu.GetSnapshot().GpuName);
        Assert.Equal(0, gpu.GetSnapshot().GpuUsage);
        Assert.Equal(0, gpu.GetSnapshot().UsageMemory);
        Assert.Equal(0.0, gpu.GetSnapshot().MemoryUsed);
        Assert.Equal(0.0, gpu.GetSnapshot().MemoryTotal);
        Assert.Equal(0, gpu.GetSnapshot().GpuTemperature);
        Assert.Equal("", gpu.GetSnapshot().PowerState);
        Assert.Equal(0.0, gpu.GetSnapshot().PowerDraw);
    }

    [Fact]
    public void Expected_DoesNotThrow()
    {
        var gpu = new AmdGpuTelemetry(_mockLogger.Object);

        var exception = Record.Exception(gpu.Update);
        Assert.Null(exception);
    }
}
