// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using ZenMonitor.Core.Models.Controller;

namespace ZenMonitor.Core.Linux.Platform;

/// <summary>
/// Abstraction for platform specific system-level operations that need to be mockable in tests.
/// </summary>
[SupportedOSPlatform("linux")]
public interface ILinuxSystem
{
    /// <summary>Gets the current UTC date and time.</summary>
    DateTime UtcNow { get; }

    /// <summary>Gets the number of logical processors on the system.</summary>
    int ProcessorCount { get; }

    /// <summary>
    /// Runs an external process and captures its output, error, and exit code.
    /// </summary>
    /// <param name="fileName">The executable file name or path.</param>
    /// <param name="arguments">
    /// Command-line arguments to pass.<br/>
    /// NOTE: each arg has to be its own string.<br/>
    /// e.g. RunProcess("command", "--flag", "arg", "--other-flag")
    /// </param>
    /// <returns>A <see cref="ProcessResult"/> containing the captured results.</returns>
    ProcessResult RunProcess(string fileName, params string[] arguments);
}
