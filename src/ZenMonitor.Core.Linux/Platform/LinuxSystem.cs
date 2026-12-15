// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

using ZenMonitor.Core.Models.Controller;

namespace ZenMonitor.Core.Linux.Platform;

/// <summary>
/// Provides platform specific system-level helper operations that are abstracted for testability.
/// </summary>
[SupportedOSPlatform("linux")]
public class LinuxSystem : ILinuxSystem
{
    /// <inheritdoc />
    [ExcludeFromCodeCoverage]
    public DateTime UtcNow => DateTime.UtcNow;

    /// <inheritdoc />
    [ExcludeFromCodeCoverage]
    public int ProcessorCount => Environment.ProcessorCount;

    /// <inheritdoc />
    public ProcessResult RunProcess(string fileName, params string[] arguments)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = fileName,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        foreach (var arg in arguments)
        {
            startInfo.ArgumentList.Add(arg);
        }

        using var process = new Process();
        process.StartInfo = startInfo;
        process.Start();

        var output = process.StandardOutput.ReadToEnd();
        var error = process.StandardError.ReadToEnd();
        process.WaitForExit();

        return new ProcessResult(process.ExitCode, output.Trim(), error.Trim());
    }
}
