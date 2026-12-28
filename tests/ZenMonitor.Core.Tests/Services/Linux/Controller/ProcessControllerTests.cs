// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using System.Linq;

using NSubstitute;

using Xunit;

using ZenMonitor.Core.Linux.Platform;
using ZenMonitor.Core.Linux.Services.Controller;
using ZenMonitor.Core.Models.Controller;

namespace ZenMonitor.Core.Tests.Services.Linux.Controller;

[Trait("Platform", "Linux")]
[SupportedOSPlatform("linux")]
public class ProcessControllerTests
{
    private readonly ILinuxSystem _mockUtils = Substitute.For<ILinuxSystem>();

    private ProcessController CreateProcessController() => new(_mockUtils);

    [Fact]
    public void Expected_Run_DelegatesToUtils()
    {
        const string programName = "echo";
        var arguments = new[] { "hello", "world" };
        var expectedResult = new ProcessResult(0, "hello world", "");
        _mockUtils
            .RunProcess(programName, Arg.Is<string[]>(a => a.SequenceEqual(arguments)))
            .Returns(expectedResult);

        var controller = CreateProcessController();
        var result = controller.Run(programName, arguments);

        Assert.Same(expectedResult, result);
        _mockUtils.Received(1).RunProcess(programName, Arg.Is<string[]>(a => a.SequenceEqual(arguments)));
    }

    [Fact]
    public void Expected_TerminateByName_CallsPkill()
    {
        const string processName = "firefox";
        var expectedResult = new ProcessResult(0, "", "");
        _mockUtils
            .RunProcess("pkill", Arg.Is<string[]>(a => a.SequenceEqual(new[] { processName })))
            .Returns(expectedResult);

        var controller = CreateProcessController();
        var result = controller.Terminate(processName);

        Assert.Same(expectedResult, result);
        _mockUtils.Received(1).RunProcess("pkill", Arg.Is<string[]>(a => a.SequenceEqual(new[] { processName })));
    }

    [Fact]
    public void Expected_TerminateById_CallsKill()
    {
        const int processId = 1234;
        var expectedResult = new ProcessResult(0, "", "");
        _mockUtils
            .RunProcess("kill", Arg.Is<string[]>(a => a.SequenceEqual(new[] { processId.ToString() })))
            .Returns(expectedResult);

        var controller = CreateProcessController();
        var result = controller.Terminate(processId);

        Assert.Same(expectedResult, result);
        _mockUtils.Received(1).RunProcess("kill", Arg.Is<string[]>(a => a.SequenceEqual(new[] { processId.ToString() })));
    }

    [Fact]
    public void Expected_KillByName_CallsPkill9()
    {
        const string processName = "firefox";
        var expectedResult = new ProcessResult(0, "", "");
        _mockUtils
            .RunProcess("pkill", Arg.Is<string[]>(a => a.SequenceEqual(new[] { "-9", processName })))
            .Returns(expectedResult);

        var controller = CreateProcessController();
        var result = controller.Kill(processName);

        Assert.Same(expectedResult, result);
        _mockUtils.Received(1).RunProcess("pkill", Arg.Is<string[]>(a => a.SequenceEqual(new[] { "-9", processName })));
    }

    [Fact]
    public void Expected_KillById_CallsKill9()
    {
        const int processId = 1234;
        var expectedResult = new ProcessResult(0, "", "");
        _mockUtils
            .RunProcess("kill", Arg.Is<string[]>(a => a.SequenceEqual(new[] { "-9", processId.ToString() })))
            .Returns(expectedResult);

        var controller = CreateProcessController();
        var result = controller.Kill(processId);

        Assert.Same(expectedResult, result);
        _mockUtils.Received(1).RunProcess("kill", Arg.Is<string[]>(a => a.SequenceEqual(new[] { "-9", processId.ToString() })));
    }

    [Fact]
    public void Edge_RunWithMultipleArguments()
    {
        var arguments = new[] { "-la", "/tmp", "/var" };
        var expectedResult = new ProcessResult(0, "some output", "");
        _mockUtils
            .RunProcess("ls", Arg.Is<string[]>(a => a.SequenceEqual(arguments)))
            .Returns(expectedResult);

        var controller = CreateProcessController();
        var result = controller.Run("ls", arguments);

        Assert.Same(expectedResult, result);
        _mockUtils.Received(1).RunProcess("ls", Arg.Is<string[]>(a => a.SequenceEqual(arguments)));
    }

    [Fact]
    public void Error_Run_ProcessNotFound_ReturnsNonZeroExitCode()
    {
        var arguments = new[] { "/nonexistent" };
        var expectedResult = new ProcessResult(127, "", "command not found");
        _mockUtils
            .RunProcess("somecmd", Arg.Is<string[]>(a => a.SequenceEqual(arguments)))
            .Returns(expectedResult);

        var controller = CreateProcessController();
        var result = controller.Run("somecmd", arguments);

        Assert.Equal(127, result.ExitCode);
        Assert.Equal("command not found", result.StandardError);
        _mockUtils.Received(1).RunProcess("somecmd", Arg.Is<string[]>(a => a.SequenceEqual(arguments)));
    }
}
