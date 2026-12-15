// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using Microsoft.Extensions.Logging;

using Moq;

using Xunit;

using ZenMonitor.Core.Linux.Platform;
using ZenMonitor.Core.Linux.Services.Telemetry;
using ZenMonitor.Core.Models;
using ZenMonitor.Core.Models.Controller;
using ZenMonitor.Core.Services;

namespace ZenMonitor.Core.Tests.Services.Linux.Telemetry;

[Trait("Platform", "Linux")]
[SupportedOSPlatform("linux")]
[Collection("VendorDetection")]
public class GpuTelemetryTests
{
    private readonly Mock<ILogger<GpuTelemetry>> _mockLogger = new();
    private readonly Mock<ILinuxSystem> _mockUtils = new();

    public GpuTelemetryTests()
    {
        VendorDetection.Vendors = (VendorDetection.Vendors.Cpu, Vendor.Nvidia);
    }

    [Fact]
    public void Expected_ReturnsParsedValues()
    {
        const string output = "GeForce RTX 4090, 12, 6, 1024, 24576, 72, P0, 450.00";
        _mockUtils
            .Setup(r => r.RunProcess("nvidia-smi", It.IsAny<string>(), It.IsAny<string>()))
            .Returns(new ProcessResult(0, output, string.Empty));

        var gpu = new GpuTelemetry(_mockLogger.Object, _mockUtils.Object);
        gpu.Update();

        Assert.Equal("GeForce RTX 4090", gpu.GetSnapshot().Name);
        Assert.Equal(12, gpu.GetSnapshot().Usage);
        Assert.Equal(6, gpu.GetSnapshot().UsageMemory);
        Assert.Equal(1024.0, gpu.GetSnapshot().MemoryUsed);
        Assert.Equal(24576.0, gpu.GetSnapshot().MemoryTotal);
        Assert.Equal(72, gpu.GetSnapshot().Temperature);
        Assert.Equal("P0", gpu.GetSnapshot().PowerState);
        Assert.Equal(450.00, gpu.GetSnapshot().PowerDraw);
    }

    [Fact]
    public void Expected_AmdVendor_ReturnsEmptySnapshot()
    {
        VendorDetection.Vendors = (VendorDetection.Vendors.Cpu, Vendor.Amd);

        var gpu = new GpuTelemetry(_mockLogger.Object, _mockUtils.Object);
        gpu.Update();

        Assert.Equal("", gpu.GetSnapshot().Name);
        Assert.Equal(0, gpu.GetSnapshot().Usage);
        Assert.Equal(0, gpu.GetSnapshot().UsageMemory);
        Assert.Equal(0.0, gpu.GetSnapshot().MemoryUsed);
        Assert.Equal(0.0, gpu.GetSnapshot().MemoryTotal);
        Assert.Equal(0, gpu.GetSnapshot().Temperature);
        Assert.Equal("", gpu.GetSnapshot().PowerState);
        Assert.Equal(0.0, gpu.GetSnapshot().PowerDraw);
    }

    [Fact]
    public void Error_NvidiaSmiFails_ReturnsEmptySnapshot()
    {
        _mockUtils
            .Setup(r => r.RunProcess("nvidia-smi", It.IsAny<string>(), It.IsAny<string>()))
            .Returns(new ProcessResult(1, string.Empty, "Failed to query GPU"));

        var gpu = new GpuTelemetry(_mockLogger.Object, _mockUtils.Object);
        gpu.Update();

        Assert.Equal("", gpu.GetSnapshot().Name);
        Assert.Equal(0, gpu.GetSnapshot().Usage);
        Assert.Equal(0, gpu.GetSnapshot().UsageMemory);
        Assert.Equal(0.0, gpu.GetSnapshot().MemoryUsed);
        Assert.Equal(0.0, gpu.GetSnapshot().MemoryTotal);
        Assert.Equal(0, gpu.GetSnapshot().Temperature);
        Assert.Equal("", gpu.GetSnapshot().PowerState);
        Assert.Equal(0.0, gpu.GetSnapshot().PowerDraw);
    }

    [Fact]
    public void Error_MalformedCsvOutput_ReturnsEmptySnapshot()
    {
        // nvidia-smi returns output with only 2 fields — part[7] access would throw IndexOutOfRangeException
        _mockUtils
            .Setup(r => r.RunProcess("nvidia-smi", It.IsAny<string>(), It.IsAny<string>()))
            .Returns(new ProcessResult(0, "NVIDIA GPU, 50", string.Empty));

        var gpu = new GpuTelemetry(_mockLogger.Object, _mockUtils.Object);
        gpu.Update();

        Assert.Equal("", gpu.GetSnapshot().Name);
        Assert.Equal(0, gpu.GetSnapshot().Usage);
        Assert.Equal(0, gpu.GetSnapshot().UsageMemory);
        Assert.Equal(0.0, gpu.GetSnapshot().MemoryUsed);
        Assert.Equal(0.0, gpu.GetSnapshot().MemoryTotal);
        Assert.Equal(0, gpu.GetSnapshot().Temperature);
        Assert.Equal("", gpu.GetSnapshot().PowerState);
        Assert.Equal(0.0, gpu.GetSnapshot().PowerDraw);
    }

    [Fact]
    public void Error_NoCsvOutput_ReturnsEmptySnapshot()
    {
        // nvidia-smi returns an empty string — hits the < 8 guard
        _mockUtils
            .Setup(r => r.RunProcess("nvidia-smi", It.IsAny<string>(), It.IsAny<string>()))
            .Returns(new ProcessResult(0, "", string.Empty));

        var gpu = new GpuTelemetry(_mockLogger.Object, _mockUtils.Object);
        gpu.Update();

        Assert.Equal("", gpu.GetSnapshot().Name);
        Assert.Equal(0, gpu.GetSnapshot().Usage);
        Assert.Equal(0, gpu.GetSnapshot().UsageMemory);
        Assert.Equal(0.0, gpu.GetSnapshot().MemoryUsed);
        Assert.Equal(0.0, gpu.GetSnapshot().MemoryTotal);
        Assert.Equal(0, gpu.GetSnapshot().Temperature);
        Assert.Equal("", gpu.GetSnapshot().PowerState);
        Assert.Equal(0.0, gpu.GetSnapshot().PowerDraw);
    }

    [Fact]
    public void Edge_UnparseableNumericFields_FallsBackToZero()
    {
        // 8 CSV fields but numeric fields are garbage — exercises TryParse fallback to 0
        _mockUtils
            .Setup(r => r.RunProcess("nvidia-smi", It.IsAny<string>(), It.IsAny<string>()))
            .Returns(new ProcessResult(0, "My GPU, abc, def, ghi, jkl, mno, P8, xyz", string.Empty));

        var gpu = new GpuTelemetry(_mockLogger.Object, _mockUtils.Object);
        gpu.Update();

        Assert.Equal("My GPU", gpu.GetSnapshot().Name);
        Assert.Equal(0, gpu.GetSnapshot().Usage);
        Assert.Equal(0, gpu.GetSnapshot().UsageMemory);
        Assert.Equal(0.0, gpu.GetSnapshot().MemoryUsed);
        Assert.Equal(0.0, gpu.GetSnapshot().MemoryTotal);
        Assert.Equal(0, gpu.GetSnapshot().Temperature);
        Assert.Equal("P8", gpu.GetSnapshot().PowerState);
        Assert.Equal(0.0, gpu.GetSnapshot().PowerDraw);
    }
}
